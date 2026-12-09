let
    Libro = Excel.Workbook(#"Archivo Excel", null, true),
    Hoja = Libro{[Item = "Retrolavados", Kind = "Sheet"]}[Data],
    // Celdas con error de Excel (#DIV/0!, #N/A...) se leen como vacías
    SinErrores = (t as table) as table => Table.ReplaceErrorValues(t, List.Transform(Table.ColumnNames(t), each {_, null})),
    Normalizar = (v) => if v = null then "" else Text.Lower(Text.Remove(Text.From(v), {" ", "#(lf)", "#(cr)", "#(tab)", Character.FromNumber(160)})),
    ANumero = (v) => if v is number then v else null,
    ATexto = (v) => let t = if v = null then "" else Text.Trim(Text.From(v)) in if t = "" then null else t,
    // La hora llega como hora, fecha-hora (1900-01-01 hh:mm) o fracción de día
    AHora = (v) => if v is time then v else if v is datetime then DateTime.Time(v) else if v is number then Time.From(v - Number.RoundDown(v)) else null,
    AFechaHora = (v) => if v is datetime then v else if v is date then DateTime.From(v) else if v is number then DateTime.From(v) else null,
    Encabezados = Table.PromoteHeaders(SinErrores(Hoja), [PromoteAllScalars = true]),
    Limpios = Table.TransformColumnNames(Encabezados, Text.Trim),
    Columnas = Table.SelectColumns(Limpios, {"Fecha", "Hora inicio", "Filtro", "Tren", "Tiempo [min]", "ΔP antes [psi]", "ΔP después [psi]", "ΔP recuperado [psi]", "Química remojo [gal]", "Remojo [min]", "Lado filtro", "Producto remojo"}, MissingField.UseNull),
    ConFecha = Table.SelectRows(Columnas, each [Fecha] is datetime or [Fecha] is date),
    Tipos = Table.TransformColumns(ConFecha, {
        {"Fecha", Date.From, type date},
        {"Hora inicio", AHora, type nullable time},
        {"Filtro", ATexto, type nullable text},
        {"Tren", ATexto, type nullable text},
        {"Tiempo [min]", ANumero, type nullable number},
        {"ΔP antes [psi]", ANumero, type nullable number},
        {"ΔP después [psi]", ANumero, type nullable number},
        {"ΔP recuperado [psi]", ANumero, type nullable number},
        {"Química remojo [gal]", ANumero, type nullable number},
        {"Remojo [min]", ANumero, type nullable number},
        {"Lado filtro", ATexto, type nullable text},
        {"Producto remojo", ATexto, type nullable text}}),
    ConFechaHora = Table.AddColumn(Tipos, "FechaHora", each if [Hora inicio] = null then DateTime.From([Fecha]) else [Fecha] & [Hora inicio], type datetime),
    // Lado del filtro (A/B/C) y nombre del evento (para el dispersograma)
    ConLado = Table.AddColumn(ConFechaHora, "Lado", each if [Lado filtro] <> null then "Filtro " & Text.Upper([Lado filtro]) else if [Filtro] = null then null else "Filtro " & Text.Start(Text.Trim(Text.AfterDelimiter(Text.Upper([Filtro]), "FILTRO")), 1), type nullable text),
    ConEvento = Table.AddColumn(ConLado, "Evento", each (if [Filtro] = null then "" else [Filtro]) & " · " & DateTime.ToText([FechaHora], "dd/MM/yyyy HH:mm"), type text),
    Buf = Table.Buffer(ConEvento),
    // Carrera: horas desde el retrolavado anterior del mismo filtro
    Resultado = Table.AddColumn(Buf, "Horas desde anterior", (x) =>
        let prev = List.Max(Table.SelectRows(Buf, each [Filtro] = x[Filtro] and [FechaHora] < x[FechaHora])[FechaHora])
        in if prev = null then null else Duration.TotalHours(x[FechaHora] - prev), type nullable number)
in
    Resultado