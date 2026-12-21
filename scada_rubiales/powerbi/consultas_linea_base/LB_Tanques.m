// Puesta a punto de tanques: histórico 2022 (Alberta) + fiscalizaciones de la prueba (Calidad_Crudo con Estado = Fiscalizado desde InicioPrueba)
// En la prueba se usa "Tiempo puesta a punto [h]" (cierre de recibo → fiscalizado) como equivalente de drenado → a punto.
let
    Libro = Excel.Workbook(#"Archivo Linea Base", null, true),
    H = QuitarDummy(Table.PromoteHeaders(Libro{[Item = "hTanquesPuntoAPunto", Kind = "Sheet"]}[Data], [PromoteAllScalars = true])),
    Num = (v) => if v = null then null else if v is number then v else try Number.From(Text.Replace(Text.From(v), ",", "."), "en-US") otherwise null,
    Fec = (v) => if v is date then v else if v is datetime then Date.From(v) else if v is number then Date.From(v) else try Date.From(v) otherwise null,
    FH = (v) => if v is datetime then v else if v is date then DateTime.From(v) else if v is number then DateTime.From(v) else try DateTime.From(v) otherwise null,
    Cols = {"Periodo", "Tanque", "Inicio_recibo", "Inicio_drenado", "A_punto", "Fecha", "Horas_drenado_a_punto", "Horas_recibo_a_punto", "Temperatura_F", "BSW_fiscal_pct"},
    Hist = Table.FromRecords(Table.TransformRows(H, each [Periodo = Text.From([Periodo]), Tanque = Text.From([Tanque]), Inicio_recibo = FH([Inicio_recibo]),
        Inicio_drenado = FH([Inicio_drenado]), A_punto = FH([A_punto]), Fecha = Fec([Fecha]), Horas_drenado_a_punto = Num([Horas_drenado_a_punto]),
        Horas_recibo_a_punto = Num([Horas_recibo_a_punto]), Temperatura_F = Num([Temperatura_F]), BSW_fiscal_pct = Num([BSW_fiscal_pct])]), Cols),
    // Periodo de cada fila del reporte: desde InicioPrueba = «Prueba <año>»; antes = periodo histórico (2020 marzo, 2022 Alberta, 2026…)
    PerVivo = (f) => if f >= InicioPrueba then "Prueba " & Text.From(Date.Year(f)) else if Date.Year(f) = 2022 then "2022 Alberta"
        else if Date.Year(f) = 2020 then "2020 marzo" else Text.From(Date.Year(f)),
    FechasHist = List.Buffer(List.Distinct(Hist[Fecha])),
    Vivo0 = try Table.Buffer(Calidad_Crudo_Reporte) otherwise #table({"Fecha", "Punto de muestra", "Estado"}, {}),
    VivoF = Table.SelectRows(Vivo0, each Fec([Fecha]) <> null and not List.Contains(FechasHist, Fec([Fecha])) and Record.FieldOrDefault(_, "Estado") = "Fiscalizado"),
    Vivo = Table.FromRecords(Table.TransformRows(VivoF, each [Periodo = PerVivo(Fec([Fecha])), Tanque = Text.From([#"Punto de muestra"]),
        Inicio_recibo = FH(Record.FieldOrDefault(_, "Inicia recibo")), Inicio_drenado = FH(Record.FieldOrDefault(_, "Cierra recibo")),
        A_punto = FH(Record.FieldOrDefault(_, "Fiscalizado")), Fecha = Fec([Fecha]), Horas_drenado_a_punto = Num(Record.FieldOrDefault(_, "Tiempo puesta a punto [h]")),
        Horas_recibo_a_punto = let a = FH(Record.FieldOrDefault(_, "Inicia recibo")), b = FH(Record.FieldOrDefault(_, "Fiscalizado")) in if a = null or b = null then null else Duration.TotalHours(b - a),
        Temperatura_F = Num(Record.FieldOrDefault(_, "Temperatura")), BSW_fiscal_pct = Num(Record.FieldOrDefault(_, "BSW"))]), Cols),
    // Mismo nombre que Dim_Equipo: «TK 103», «TK-0103», «tk103» → «TK-103» (TK-103/203/303); el resto queda en mayúsculas
    NomTK = (t) => if t = null then null else let u = Text.Upper(Text.Trim(Text.From(t))), d = Text.Select(u, {"0".."9"}),
            n = if d = "" then null else Number.From(d) in if Text.StartsWith(u, "TK") and List.Contains({103, 203, 303}, n) then "TK-" & Text.From(n) else u,
    Todo = Table.TransformColumns(Table.Combine({Hist, Vivo}), {{"Tanque", NomTK, type text}}),
    Evento = Table.AddColumn(Todo, "Evento", each [Tanque] & " · " & (if [A_punto] = null then Date.ToText([Fecha], "dd/MM/yyyy") else DateTime.ToText([A_punto], "dd/MM/yyyy HH:mm")), type text),
    Cumple = Table.AddColumn(Evento, "Cumple_pct", each if [Horas_drenado_a_punto] = null or [BSW_fiscal_pct] = null then null
        else if [Horas_drenado_a_punto] <= 12 and [BSW_fiscal_pct] <= 0.5 then 100 else 0, type number),
    Tipos = Table.TransformColumnTypes(Cumple, {{"Periodo", type text}, {"Tanque", type text}, {"Inicio_recibo", type datetime}, {"Inicio_drenado", type datetime},
        {"A_punto", type datetime}, {"Fecha", type date}, {"Horas_drenado_a_punto", type number}, {"Horas_recibo_a_punto", type number},
        {"Temperatura_F", type number}, {"BSW_fiscal_pct", type number}})
in
    Tipos
