// Calidad de agua del Excel de línea base con los puntos de la Power App:
// - trenes (hAguaTrenes: 2020 marzo y 2022 Alberta) → ENTRADA TREN n, SALIDA TREN n, FILTRO A/B/C TREN n
// - piscina 0005 de inyección: G&A y NTU 2026 (hAguaPiscina, promedio de analistas de Agua_2.xlsx) y G&A/SST diario 2022 Alberta (hAguaDiario)
// Si el Excel no está disponible devuelve una tabla vacía.
let
    Vacia = #table(type table [Fecha = date, Hora = time, #"Punto de muestra" = text, Grupo = text, #"Tipo de agua" = text, pH = number, #"O/W [ppm]" = number,
        NTU = number, #"TSS [ppm]" = number, #"Cumple pH" = text, #"Cumple G&A" = text, #"Cumple turbidez" = text, #"Cumple SST" = text, FechaHora = datetime], {}),
    Leer = () => let
        Libro = Excel.Workbook(#"Archivo Linea Base", null, true),
        H = QuitarDummy(Table.PromoteHeaders(Libro{[Item = "hAguaTrenes", Kind = "Sheet"]}[Data], [PromoteAllScalars = true])),
        Num = (v) => if v = null then null else if v is number then v else try Number.From(Text.Replace(Text.From(v), ",", "."), "en-US") otherwise null,
        Fec = (v) => if v is date then v else if v is datetime then Date.From(v) else if v is number then Date.From(v) else try Date.From(v) otherwise null,
        Hor = (v) => if v is time then v else if v is datetime then DateTime.Time(v) else if v is number then Time.From(v - Number.RoundDown(v)) else if v = null then null else try Time.From(Text.Start(Text.Trim(Text.From(v)), 5)) otherwise null,
        Pto = (p, tren) => let u = Text.Upper(Text.Trim(Text.From(p))), t = Text.Upper(Text.Trim(Text.From(tren))) in
            if u = "ENTRADA" then "ENTRADA " & t else if u = "SALIDA" then "SALIDA " & t else if Text.StartsWith(u, "FILTRO") then u & " " & t else null,
        Grp = (p) => let u = Text.Upper(Text.Trim(Text.From(p))) in if u = "ENTRADA" then "ENTRADA TRENES" else if u = "SALIDA" then "TRENES DE FLOTACIÓN" else "FILTROS",
        Cum = (v, k) => if v = null or k = null then null else if v <= k then "Cumple" else "No cumple",
        Filas = Table.SelectRows(H, each Fec([Fecha]) <> null and [Punto] <> null and [Tren] <> null),
        T = Table.FromRecords(Table.TransformRows(Filas, each let f = Fec([Fecha]), h = Hor([Hora]), g = Num([GYA_ppm]), s = Num([SST_ppm]) in
            [Fecha = f, Hora = h, #"Punto de muestra" = Pto([Punto], [Tren]), Grupo = Grp([Punto]), #"Tipo de agua" = "Proceso", pH = Num([pH]),
             #"O/W [ppm]" = g, NTU = null, #"TSS [ppm]" = s, #"Cumple pH" = null, #"Cumple G&A" = Cum(g, Num([KPI_GYA])), #"Cumple turbidez" = null,
             #"Cumple SST" = Cum(s, Num([KPI_SST])), FechaHora = if h = null then DateTime.From(f) else f & h])),
        Validas = Table.SelectRows(T, each [#"Punto de muestra"] <> null)
    in Table.Buffer(Table.TransformColumnTypes(Validas, {{"Fecha", type date}, {"Hora", type time}, {"Punto de muestra", type text}, {"Grupo", type text}, {"Tipo de agua", type text},
            {"pH", type number}, {"O/W [ppm]", type number}, {"NTU", type number}, {"TSS [ppm]", type number}, {"Cumple pH", type text}, {"Cumple G&A", type text},
            {"Cumple turbidez", type text}, {"Cumple SST", type text}, {"FechaHora", type datetime}})),
    Piscina = () => let
        Libro = Excel.Workbook(#"Archivo Linea Base", null, true),
        Num = (v) => if v = null then null else if v is number then v else try Number.From(Text.Replace(Text.From(v), ",", "."), "en-US") otherwise null,
        FH = (v) => if v is datetime then v else if v is date then DateTime.From(v) else if v is number then DateTime.From(v) else try DateTime.From(v) otherwise null,
        Cum = (v, k) => if v = null then null else if v <= k then "Cumple" else "No cumple",
        P = try QuitarDummy(Table.PromoteHeaders(Libro{[Item = "hAguaPiscina", Kind = "Sheet"]}[Data], [PromoteAllScalars = true])) otherwise #table({"FechaHora"}, {}),
        P1 = Table.FromRecords(Table.TransformRows(Table.SelectRows(P, each FH([FechaHora]) <> null), each let t = FH([FechaHora]), g = Num([GYA_ppm]), n = Num([NTU]) in
            [Fecha = DateTime.Date(t), Hora = DateTime.Time(t), #"Punto de muestra" = Text.From([Punto]), Grupo = "PISCINAS", #"Tipo de agua" = "Inyección", pH = null,
             #"O/W [ppm]" = g, NTU = n, #"TSS [ppm]" = null, #"Cumple pH" = null, #"Cumple G&A" = Cum(g, 5), #"Cumple turbidez" = Cum(n, 50), #"Cumple SST" = null,
             FechaHora = t]), Table.ColumnNames(Vacia)),
        D = try Table.PromoteHeaders(Libro{[Item = "hAguaDiario", Kind = "Sheet"]}[Data], [PromoteAllScalars = true]) otherwise #table({"Fecha"}, {}),
        D1 = Table.FromRecords(Table.TransformRows(Table.SelectRows(D, each FH([Fecha]) <> null and (Num([GYA_inyeccion_ppm]) <> null or Num([SST_inyeccion_ppm]) <> null)),
            each let f = DateTime.Date(FH([Fecha])), g = Num([GYA_inyeccion_ppm]), s = Num([SST_inyeccion_ppm]) in
            [Fecha = f, Hora = null, #"Punto de muestra" = "PISCINA 0005", Grupo = "PISCINAS", #"Tipo de agua" = "Inyección", pH = null, #"O/W [ppm]" = g, NTU = null,
             #"TSS [ppm]" = s, #"Cumple pH" = null, #"Cumple G&A" = Cum(g, 5), #"Cumple turbidez" = null, #"Cumple SST" = Cum(s, 5), FechaHora = DateTime.From(f)]),
            Table.ColumnNames(Vacia))
    in Table.Buffer(Table.TransformColumnTypes(Table.Combine({P1, D1}), {{"Fecha", type date}, {"Hora", type time}, {"Punto de muestra", type text},
            {"Grupo", type text}, {"Tipo de agua", type text}, {"pH", type number}, {"O/W [ppm]", type number}, {"NTU", type number}, {"TSS [ppm]", type number},
            {"Cumple pH", type text}, {"Cumple G&A", type text}, {"Cumple turbidez", type text}, {"Cumple SST", type text}, {"FechaHora", type datetime}})),
    Trenes = try Leer() otherwise Vacia,
    Piscinas = try Piscina() otherwise Vacia,
    Resultado = Table.Combine({Trenes, Piscinas})
in
    Resultado
