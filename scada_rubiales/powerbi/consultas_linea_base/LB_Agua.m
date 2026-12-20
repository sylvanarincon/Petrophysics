// G&A y SST por tren y etapa: línea base (2020 marzo, 2022 Alberta) + captura de la prueba (Calidad_Agua desde InicioPrueba)
let
    TrenesVertimiento = {"TREN 15"},   // trenes cuyo filtrado va a vertimiento (KPI G&A 1 ppm); el resto es inyección (5 ppm)
    Libro = Excel.Workbook(#"Archivo Linea Base", null, true),
    H = QuitarDummy(Table.PromoteHeaders(Libro{[Item = "hAguaTrenes", Kind = "Sheet"]}[Data], [PromoteAllScalars = true])),
    Num = (v) => if v = null then null else if v is number then v else try Number.From(Text.Replace(Text.From(v), ",", "."), "en-US") otherwise null,
    Fec = (v) => if v is date then v else if v is datetime then Date.From(v) else if v is number then Date.From(v) else try Date.From(v) otherwise null,
    HoraTxt = (v) => if v is time then Time.ToText(v, "HH:mm") else if v is datetime then DateTime.ToText(v, "HH:mm")
        else if v is number then Time.ToText(Time.From(v - Number.RoundDown(v)), "HH:mm") else if v = null then null else Text.Start(Text.Trim(Text.From(v)), 5),
    Etq = (e) => if e = "Entrada" then "1 Entrada DAF" else if e = "Salida" then "2 Salida DAF" else if e = "Filtros" then "3 Filtros" else null,
    Cols = {"Periodo", "Fecha", "Hora", "Tren", "Punto", "Etapa", "GYA_ppm", "SST_ppm"},
    Hist = Table.FromRecords(Table.TransformRows(H, each [Periodo = Text.From([Periodo]), Fecha = Fec([Fecha]), Hora = HoraTxt([Hora]), Tren = Text.From([Tren]),
        Punto = Text.From([Punto]), Etapa = Etq(Text.From([Etapa])), GYA_ppm = Num([GYA_ppm]), SST_ppm = Num([SST_ppm])]), Cols),
    // Punto de muestra de la Power App: "ENTRADA TREN 16", "SALIDA TREN 16", "FILTRO A TREN 16"
    // Periodo de cada fila del reporte: desde InicioPrueba = «Prueba <año>»; antes = periodo histórico (2020 marzo, 2022 Alberta, 2026…)
    PerVivo = (f) => if f >= InicioPrueba then "Prueba " & Text.From(Date.Year(f)) else if Date.Year(f) = 2022 then "2022 Alberta"
        else if Date.Year(f) = 2020 then "2020 marzo" else Text.From(Date.Year(f)),
    FechasHist = List.Buffer(List.Distinct(Hist[Fecha])),
    Vivo0 = try Table.Buffer(Calidad_Agua_Reporte) otherwise #table({"Fecha", "Hora", "Punto de muestra", "O/W [ppm]", "TSS [ppm]"}, {}),
    VivoF = Table.SelectRows(Vivo0, each Fec([Fecha]) <> null and not List.Contains(FechasHist, Fec([Fecha])) and [#"Punto de muestra"] <> null
        and Text.Contains(Text.Upper(Text.From([#"Punto de muestra"])), "TREN")),
    Parse = (p) => let u = Text.Upper(Text.Trim(Text.From(p))), n = Text.AfterDelimiter(u, "TREN "),
            tren = "TREN " & Text.PadStart(Text.Trim(n), 2, "0"),
            et = if Text.StartsWith(u, "ENTRADA") then "1 Entrada DAF" else if Text.StartsWith(u, "SALIDA") then "2 Salida DAF" else if Text.StartsWith(u, "FILTRO") then "3 Filtros" else null,
            pt = if Text.StartsWith(u, "FILTRO") then "Filtro " & Text.Middle(u, 7, 1) else if Text.StartsWith(u, "ENTRADA") then "Entrada" else if Text.StartsWith(u, "SALIDA") then "Salida" else null
        in [Tren = tren, Etapa = et, Punto = pt],
    Vivo = Table.FromRecords(Table.TransformRows(VivoF, each let p = Parse([#"Punto de muestra"]) in [Periodo = PerVivo(Fec([Fecha])),
        Fecha = Fec([Fecha]), Hora = HoraTxt([Hora]), Tren = p[Tren], Punto = p[Punto], Etapa = p[Etapa],
        GYA_ppm = Num(Record.FieldOrDefault(_, "O/W [ppm]")), SST_ppm = Num(Record.FieldOrDefault(_, "TSS [ppm]"))]), Cols),
    Todo = Table.SelectRows(Table.Combine({Hist, Vivo}), each [Etapa] <> null and [Fecha] <> null and ([GYA_ppm] <> null or [SST_ppm] <> null)),
    Uso = Table.AddColumn(Todo, "Uso", each if List.Contains(TrenesVertimiento, [Tren]) then "Vertimiento" else "Inyección", type text),
    K1 = Table.AddColumn(Uso, "KPI_GYA", each if [Uso] = "Vertimiento" then 1 else 5, type number),
    K2 = Table.AddColumn(K1, "KPI_SST", each 5, type number),
    C1 = Table.AddColumn(K2, "Cumple_GYA_pct", each if [GYA_ppm] = null then null else if [GYA_ppm] <= [KPI_GYA] then 100 else 0, type number),
    C2 = Table.AddColumn(C1, "Cumple_SST_pct", each if [SST_ppm] = null then null else if [SST_ppm] <= [KPI_SST] then 100 else 0, type number),
    Mes = Table.AddColumn(C2, "Mes", each Date.ToText([Fecha], "yyyy-MM"), type text),
    Tipos = Table.TransformColumnTypes(Mes, {{"Periodo", type text}, {"Fecha", type date}, {"Hora", type text}, {"Tren", type text}, {"Punto", type text},
        {"Etapa", type text}, {"GYA_ppm", type number}, {"SST_ppm", type number}})
in
    Tipos
