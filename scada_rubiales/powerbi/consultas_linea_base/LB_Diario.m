// Valor diario por punto y variable (histórico y prueba en formato largo). Base de las bandas y de las alertas.
let
    R = Table.SelectRows(LB_Reboses, each [BSW_pct] <> null),
    Prom = (l) => let x = List.RemoveNulls(l) in if List.IsEmpty(x) then null else List.Average(x),
    Med = (l) => let x = List.RemoveNulls(l) in if List.IsEmpty(x) then null else List.Median(x),
    GR = Table.Group(R, {"Periodo", "Fecha", "Equipo"}, {
        {"Grupo", each [Grupo]{0}, type text},
        {"BSW", each Med([BSW_pct]), type nullable number},
        {"Emul", each Prom([Emulsion_pct]), type nullable number},
        {"Agua", each Prom([Agua_pct]), type nullable number},
        {"KPI", each List.Max([KPI_pct]), type nullable number},
        {"n", each Table.RowCount(_), Int64.Type}}),
    CR = List.Combine(Table.TransformRows(GR, (r) => {
        [Area = "Crudo", Grupo = r[Grupo], Punto = r[Equipo], Variable = "BSW %", Periodo = r[Periodo], Fecha = r[Fecha], Valor = r[BSW], KPI = r[KPI], n = r[n]],
        [Area = "Crudo", Grupo = r[Grupo], Punto = r[Equipo], Variable = "Emulsión %", Periodo = r[Periodo], Fecha = r[Fecha], Valor = r[Emul], KPI = null, n = r[n]],
        [Area = "Crudo", Grupo = r[Grupo], Punto = r[Equipo], Variable = "Agua libre %", Periodo = r[Periodo], Fecha = r[Fecha], Valor = r[Agua], KPI = null, n = r[n]]})),
    A = Table.SelectRows(LB_Agua, each [Etapa] <> null),
    GA = Table.Group(A, {"Periodo", "Fecha", "Tren", "Etapa"}, {
        {"Uso", each [Uso]{0}, type text},
        {"GYA", each Med([GYA_ppm]), type nullable number},
        {"SST", each Med([SST_ppm]), type nullable number},
        {"KG", each List.Max([KPI_GYA]), type nullable number},
        {"n", each Table.RowCount(_), Int64.Type}}),
    Corto = (e) => if e = "1 Entrada DAF" then "Entrada DAF" else if e = "2 Salida DAF" then "Salida DAF" else "Filtros",
    AR = List.Combine(Table.TransformRows(GA, (r) => {
        [Area = "Agua", Grupo = r[Uso], Punto = r[Tren] & " · " & Corto(r[Etapa]), Variable = "G&A ppm", Periodo = r[Periodo], Fecha = r[Fecha], Valor = r[GYA],
         KPI = if r[Etapa] = "3 Filtros" then r[KG] else null, n = r[n]],
        [Area = "Agua", Grupo = r[Uso], Punto = r[Tren] & " · " & Corto(r[Etapa]), Variable = "SST ppm", Periodo = r[Periodo], Fecha = r[Fecha], Valor = r[SST],
         KPI = if r[Etapa] = "3 Filtros" then 5 else null, n = r[n]]})),
    // Remoción de G&A en flotación (DAF) por tren y día: 100 × (1 − salida / entrada)
    GT = Table.Group(GA, {"Periodo", "Fecha", "Tren"}, {
        {"Uso", each [Uso]{0}, type text},
        {"Ent", each List.Max(Table.SelectRows(_, each [Etapa] = "1 Entrada DAF")[GYA]), type nullable number},
        {"Sal", each List.Max(Table.SelectRows(_, each [Etapa] = "2 Salida DAF")[GYA]), type nullable number}}),
    RR = Table.TransformRows(GT, (r) => [Area = "Agua", Grupo = r[Uso], Punto = r[Tren] & " · DAF", Variable = "Remoción G&A DAF %", Periodo = r[Periodo], Fecha = r[Fecha],
        Valor = if r[Ent] <> null and r[Ent] > 0 and r[Sal] <> null then 100 * (1 - r[Sal] / r[Ent]) else null, KPI = null, n = 1]),
    // Piscina 0005 (inyección): G&A, NTU y SST diarios · 2022 Alberta (hAguaDiario), 2026 (hAguaPiscina) y reporte de la Power App (Calidad_Agua)
    PerP = (f) => if f >= InicioPrueba then "Prueba " & Text.From(Date.Year(f)) else if Date.Year(f) = 2022 then "2022 Alberta"
        else if Date.Year(f) = 2020 then "2020 marzo" else Text.From(Date.Year(f)),
    PH = try Table.SelectRows(Calidad_Agua_Historico, each [#"Punto de muestra"] = "PISCINA 0005")
        otherwise #table({"Fecha", "O/W [ppm]", "NTU", "TSS [ppm]"}, {}),
    FechasPH = List.Buffer(List.Distinct(PH[Fecha])),
    PV = try Table.SelectRows(Calidad_Agua_Reporte, each [#"Punto de muestra"] = "PISCINA 0005" and [Fecha] <> null and not List.Contains(FechasPH, [Fecha]))
        otherwise #table({"Fecha", "O/W [ppm]", "NTU", "TSS [ppm]"}, {}),
    PT = Table.SelectColumns(Table.Combine({PH, PV}), {"Fecha", "O/W [ppm]", "NTU", "TSS [ppm]"}, MissingField.UseNull),
    GP = Table.Group(PT, {"Fecha"}, {{"GYA", each Med([#"O/W [ppm]"]), type nullable number}, {"NTU", each Med([NTU]), type nullable number},
        {"SST", each Med([#"TSS [ppm]"]), type nullable number}, {"n", each Table.RowCount(_), Int64.Type}}),
    PR = List.Combine(Table.TransformRows(GP, (r) => {
        [Area = "Agua", Grupo = "Inyección", Punto = "PISCINA 0005", Variable = "G&A ppm", Periodo = PerP(r[Fecha]), Fecha = r[Fecha], Valor = r[GYA], KPI = 5, n = r[n]],
        [Area = "Agua", Grupo = "Inyección", Punto = "PISCINA 0005", Variable = "NTU", Periodo = PerP(r[Fecha]), Fecha = r[Fecha], Valor = r[NTU], KPI = 50, n = r[n]],
        [Area = "Agua", Grupo = "Inyección", Punto = "PISCINA 0005", Variable = "SST ppm", Periodo = PerP(r[Fecha]), Fecha = r[Fecha], Valor = r[SST], KPI = 5, n = r[n]]})),
    // Tanques de almacenamiento (TK-103/203/303): BSW fiscalizado (KPI 0,5 %) y horas de drenado a punto (KPI 12 h) por día
    T = try Table.SelectRows(LB_Tanques, each [Fecha] <> null and [Tanque] <> null) otherwise #table({"Periodo", "Fecha", "Tanque", "BSW_fiscal_pct", "Horas_drenado_a_punto"}, {}),
    GTK = Table.Group(T, {"Periodo", "Fecha", "Tanque"}, {{"BSW", each Med([BSW_fiscal_pct]), type nullable number},
        {"Hr", each Med([Horas_drenado_a_punto]), type nullable number}, {"n", each Table.RowCount(_), Int64.Type}}),
    TR = List.Combine(Table.TransformRows(GTK, (r) => {
        [Area = "Crudo", Grupo = "TK almacenamiento", Punto = r[Tanque], Variable = "BSW fiscal %", Periodo = r[Periodo], Fecha = r[Fecha], Valor = r[BSW], KPI = 0.5, n = r[n]],
        [Area = "Crudo", Grupo = "TK almacenamiento", Punto = r[Tanque], Variable = "Horas a punto h", Periodo = r[Periodo], Fecha = r[Fecha], Valor = r[Hr], KPI = 12, n = r[n]]})),
    Cols = {"Area", "Grupo", "Punto", "Variable", "Periodo", "Fecha", "Valor", "KPI", "n"},
    Todo = Table.SelectRows(Table.FromRecords(CR & AR & RR & PR & TR, Cols), each [Valor] <> null and [Fecha] <> null),
    Fase = Table.AddColumn(Todo, "Fase", each if Text.StartsWith([Periodo], "Prueba") then "Prueba" else "Histórico", type text),
    Clave = Table.AddColumn(Fase, "Clave", each [Area] & " | " & [Punto] & " | " & [Variable], type text),
    Mejor = Table.AddColumn(Clave, "Mejor si", each if Text.StartsWith([Variable], "Remoción") then "Mayor" else "Menor", type text),
    Mes = Table.AddColumn(Mejor, "Mes del año", each Date.Month([Fecha]), Int64.Type),
    // Misma fecha en un año común (2000) para superponer periodos sobre el calendario
    Comp = Table.AddColumn(Mes, "Fecha comparable", each #date(2000, Date.Month([Fecha]), Date.Day([Fecha])), type date),
    Dentro = Table.AddColumn(Comp, "Dentro_KPI_pct", each if [KPI] = null then null else if [Valor] <= [KPI] then 100 else 0, type nullable number),
    // Fuera de parámetros: el valor diario supera el KPI del punto (sirve para las alertas de 2022, 2026 y de la prueba)
    Estado = Table.AddColumn(Dentro, "Estado KPI", each if [KPI] = null then "Sin KPI" else if [Valor] <= [KPI] then "Dentro de KPI" else "Fuera de KPI", type text),
    Tipos = Table.TransformColumnTypes(Estado, {{"Area", type text}, {"Grupo", type text}, {"Punto", type text}, {"Variable", type text}, {"Periodo", type text},
        {"Fecha", type date}, {"Valor", type number}, {"KPI", type number}, {"n", Int64.Type}})
in
    Tipos
