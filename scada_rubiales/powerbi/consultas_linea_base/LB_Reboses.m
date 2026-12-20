// BSW de rebose: línea base (2022 Alberta, 2026) + captura de la prueba (tabla Reboses de la Power App desde InicioPrueba)
let
    Libro = Excel.Workbook(#"Archivo Linea Base", null, true),
    H = QuitarDummy(Table.PromoteHeaders(Libro{[Item = "hReboses", Kind = "Sheet"]}[Data], [PromoteAllScalars = true])),
    Num = (v) => if v = null then null else if v is number then v else try Number.From(Text.Replace(Text.From(v), ",", "."), "en-US") otherwise null,
    Fec = (v) => if v is date then v else if v is datetime then Date.From(v) else if v is number then Date.From(v) else try Date.From(v) otherwise null,
    HoraTxt = (v) => if v is time then Time.ToText(v, "HH:mm") else if v is datetime then DateTime.ToText(v, "HH:mm")
        else if v is number then Time.ToText(Time.From(v - Number.RoundDown(v)), "HH:mm") else if v = null then null else Text.Start(Text.Trim(Text.From(v)), 5),
    NomEq = (t) => if t = null then null else
        let u = Text.Upper(Text.Trim(Text.From(t))), s = Text.Replace(Text.Replace(u, "REBOSE ", ""), "TRATADOR ", "")
        in if Text.StartsWith(s, "ET ") then "ET-" & Text.Middle(s, 3) else s,
    Cols = {"Periodo", "Fecha", "Hora", "Equipo", "Agua_pct", "Emulsion_pct", "Solidos_pct", "BSW_pct"},
    Hist = Table.FromRecords(Table.TransformRows(H, each [Periodo = Text.From([Periodo]), Fecha = Fec([Fecha]), Hora = HoraTxt([Hora]), Equipo = NomEq([Equipo]),
        Agua_pct = Num([Agua_pct]), Emulsion_pct = Num([Emulsion_pct]), Solidos_pct = Num([Solidos_pct]), BSW_pct = Num([BSW_total_pct])]), Cols),
    // Periodo de cada fila del reporte: desde InicioPrueba = «Prueba <año>»; antes = periodo histórico (2020 marzo, 2022 Alberta, 2026…)
    PerVivo = (f) => if f >= InicioPrueba then "Prueba " & Text.From(Date.Year(f)) else if Date.Year(f) = 2022 then "2022 Alberta"
        else if Date.Year(f) = 2020 then "2020 marzo" else Text.From(Date.Year(f)),
    FechasHist = List.Buffer(List.Distinct(Hist[Fecha])),
    Vivo0 = try Table.Buffer(Reboses_Reporte) otherwise #table({"Fecha", "Hora", "Equipo", "BSW"}, {}),
    VivoF = Table.SelectRows(Vivo0, each Fec([Fecha]) <> null and not List.Contains(FechasHist, Fec([Fecha]))),
    Vivo = Table.FromRecords(Table.TransformRows(VivoF, each [Periodo = PerVivo(Fec([Fecha])), Fecha = Fec([Fecha]), Hora = HoraTxt([Hora]),
        Equipo = NomEq([Equipo]), Agua_pct = Num(Record.FieldOrDefault(_, "% Agua")), Emulsion_pct = Num(Record.FieldOrDefault(_, "Emulsión")),
        Solidos_pct = Num(Record.FieldOrDefault(_, "Sólidos")), BSW_pct = Num([BSW])]), Cols),
    Todo = Table.SelectRows(Table.Combine({Hist, Vivo}), each [BSW_pct] <> null and [Equipo] <> null and [Fecha] <> null),
    Orden = {"FWKO 1", "FWKO 2", "FWKO 3", "FWKO 4", "FWKO 5", "TK CABEZA 1", "TK CABEZA 2", "ET-0101", "ET-0201", "ET-0001", "ET-0301", "ET-0401", "ET-0501"},
    Grupo = Table.AddColumn(Todo, "Grupo", each if Text.StartsWith([Equipo], "FWKO") then "FWKO" else if Text.StartsWith([Equipo], "TK") then "TK cabeza"
        else if Text.StartsWith([Equipo], "ET") then "Tratadores" else "Otro", type text),
    Kpi = Table.AddColumn(Grupo, "KPI_pct", each if [Grupo] = "FWKO" then 25 else if [Grupo] = "TK cabeza" then 8 else 1.5, type number),
    // 100 = la muestra cumple el KPI, 0 = no cumple (el promedio da el % de cumplimiento)
    Cumple = Table.AddColumn(Kpi, "Cumple_pct", each if [BSW_pct] <= [KPI_pct] then 100 else 0, type number),
    Frac = Table.AddColumn(Cumple, "Emulsion_de_BSW_pct", each if [BSW_pct] > 0 and [Emulsion_pct] <> null then 100 * [Emulsion_pct] / [BSW_pct] else null, type number),
    Mes = Table.AddColumn(Frac, "Mes", each Date.ToText([Fecha], "yyyy-MM"), type text),
    MesAno = Table.AddColumn(Mes, "Mes del año", each Date.Month([Fecha]), Int64.Type),
    Ord = Table.AddColumn(MesAno, "Orden equipo", each List.PositionOf(Orden, [Equipo]) + 1, Int64.Type),
    Tipos = Table.TransformColumnTypes(Ord, {{"Periodo", type text}, {"Fecha", type date}, {"Hora", type text}, {"Equipo", type text},
        {"Agua_pct", type number}, {"Emulsion_pct", type number}, {"Solidos_pct", type number}, {"BSW_pct", type number}})
in
    Tipos
