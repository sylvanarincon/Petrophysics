// Alertas de la prueba: cada día de prueba de cada punto y variable comparado con su histórico (LB_Bandas)
//   Nivel 3 Crítico  = fuera de KPI y peor que el histórico, o 3+ días seguidos peor que el histórico
//   Nivel 2 Alerta   = fuera de KPI, o peor que el histórico (> P90; < P10 en remoción)
//   Nivel 1 Similar  = dentro del rango histórico P10–P90
//   Nivel 0 Mejor    = mejor que el 90 % de los días históricos
// "Día histórico similar" = día del histórico con valor y cambio diario más parecidos; "Valor siguiente" = lo que pasó el día después en el histórico
let
    P = Table.SelectRows(LB_Diario, each [Fase] = "Prueba"),
    H = Table.SelectRows(LB_Diario, each [Fase] = "Histórico"),
    BR = let b = Table.Buffer(LB_Bandas) in Record.FromList(Table.ToRecords(b), b[Clave]),
    HG = Table.Group(H, {"Clave"}, {{"Serie", each Table.ToRecords(Table.Sort(Table.SelectColumns(_, {"Fecha", "Valor", "Periodo"}), {{"Fecha", Order.Ascending}}))}}),
    HR = Record.FromList(HG[Serie], HG[Clave]),
    PG = Table.Group(P, {"Clave"}, {{"Filas", each Table.ToRecords(Table.Sort(_, {{"Fecha", Order.Ascending}}))}}),
    F = (v, d) => if v = null then "" else Number.ToText(Number.Round(v, d), "0." & Text.Repeat("0", d), "es-CO"),
    Proc = (clave as text, filas as list) as list =>
        let
            b = Record.FieldOrDefault(BR, clave, null),
            hist = Record.FieldOrDefault(HR, clave, {}),
            hv = List.Transform(hist, each [Valor]),
            hd = List.Transform(List.Positions(hist), (k) => if k = 0 or Duration.Days(hist{k}[Fecha] - hist{k - 1}[Fecha]) > 3 then null else hist{k}[Valor] - hist{k - 1}[Valor]),
            mayor = b <> null and b[#"Mejor si"] = "Mayor",
            esc = if b = null or b[P90] = b[P10] then 1 else Number.Abs(b[P90] - b[P10]),
            out = List.Accumulate(List.Positions(filas), [racha = 0, res = {}], (st, i) =>
                let
                    r = filas{i},
                    v = r[Valor],
                    d = if i = 0 or Duration.Days(r[Fecha] - filas{i - 1}[Fecha]) > 3 then null else v - filas{i - 1}[Valor],
                    p10 = if b = null then null else b[P10],
                    p50 = if b = null then null else b[P50],
                    p90 = if b = null then null else b[P90],
                    peor = b <> null and (if mayor then v < p10 else v > p90),
                    mejor = b <> null and (if mayor then v > p90 else v < p10),
                    fuera = r[KPI] <> null and v > r[KPI],
                    racha = if peor then st[racha] + 1 else 0,
                    nivel = if (fuera and peor) or racha >= 3 then 3 else if fuera or peor then 2 else if mejor then 0 else 1,
                    estado = if b = null then "Sin histórico para comparar"
                        else if nivel = 3 then "Crítico: " & (if racha >= 3 then Text.From(racha) & " días seguidos peor que el histórico" else "fuera de KPI y peor que el histórico")
                        else if nivel = 2 then "Alerta: " & (if fuera then "fuera de KPI" else if mayor then "por debajo del P10 histórico" else "por encima del P90 histórico")
                        else if nivel = 0 then "Mejor que el histórico" else "Similar al histórico",
                    pct = if List.IsEmpty(hv) then null else 100 * List.Count(List.Select(hv, (x) => x <= v)) / List.Count(hv),
                    dist = List.Transform(List.Positions(hist), (k) => Number.Power((hv{k} - v) / esc, 2) + (if d = null or hd{k} = null then 0 else Number.Power((hd{k} - d) / esc, 2))),
                    kmin = if List.IsEmpty(dist) then null else List.PositionOf(dist, List.Min(dist)),
                    an = if kmin = null then null else hist{kmin},
                    sig = if kmin = null or kmin + 1 >= List.Count(hist) then null
                        else if Duration.Days(hist{kmin + 1}[Fecha] - an[Fecha]) > 3 then null else hist{kmin + 1},
                    rec = [Clave = clave, Area = r[Area], Grupo = r[Grupo], Punto = r[Punto], Variable = r[Variable], Periodo = r[Periodo], Fecha = r[Fecha],
                        Valor = v, #"Cambio diario" = d, KPI = r[KPI], P10 = p10, P50 = p50, P90 = p90, #"Percentil histórico" = pct,
                        Nivel = nivel, Estado = estado, Racha = racha,
                        #"Día histórico similar" = if an = null then null else an[Fecha], #"Periodo similar" = if an = null then null else an[Periodo],
                        #"Valor similar" = if an = null then null else an[Valor], #"Valor siguiente" = if sig = null then null else sig[Valor],
                        #"Comportamiento similar" = if an = null then null else
                            "Igual que " & Date.ToText(an[Fecha], "dd/MM/yyyy") & " (" & an[Periodo] & ", " & F(an[Valor], 2) & ")" &
                            (if sig = null then "" else "; al día siguiente pasó a " & F(sig[Valor], 2) &
                                (if (sig[Valor] > an[Valor]) <> mayor then " (empeoró)" else " (mejoró)"))]
                in
                    [racha = racha, res = st[res] & {rec}]),
            res = out[res]
        in
            res,
    Filas = List.Combine(List.Transform(Table.ToRecords(PG), each Proc([Clave], [Filas]))),
    Cols = {"Clave", "Area", "Grupo", "Punto", "Variable", "Periodo", "Fecha", "Valor", "Cambio diario", "KPI", "P10", "P50", "P90", "Percentil histórico",
        "Nivel", "Estado", "Racha", "Día histórico similar", "Periodo similar", "Valor similar", "Valor siguiente", "Comportamiento similar"},
    T = Table.FromRecords(Filas, Cols, MissingField.UseNull),
    Tipos = Table.TransformColumnTypes(T, {{"Clave", type text}, {"Area", type text}, {"Grupo", type text}, {"Punto", type text}, {"Variable", type text},
        {"Periodo", type text}, {"Fecha", type date}, {"Valor", type number}, {"Cambio diario", type number}, {"KPI", type number}, {"P10", type number},
        {"P50", type number}, {"P90", type number}, {"Percentil histórico", type number}, {"Nivel", Int64.Type}, {"Estado", type text}, {"Racha", Int64.Type},
        {"Día histórico similar", type date}, {"Periodo similar", type text}, {"Valor similar", type number}, {"Valor siguiente", type number},
        {"Comportamiento similar", type text}})
in
    Tipos
