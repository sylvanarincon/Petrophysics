let
    Libro = Excel.Workbook(#"Archivo Excel", null, true),
    Encontrada = Table.SelectRows(Libro, each [Item] = "tNovedades" and [Kind] = "Table"),
    // Si el Excel todavía no tiene la tabla, se devuelve vacía (no rompe la actualización)
    Cols = {"Fecha", "Hora", "Seccion", "Novedad", "Usuario", "Registrado", "IdCaptura"},
    Fuente = if Table.IsEmpty(Encontrada) then #table(Cols, {}) else Encontrada{0}[Data],
    SinErrores = Table.ReplaceErrorValues(Fuente, List.Transform(Table.ColumnNames(Fuente), each {_, null})),
    Limpios = Table.TransformColumnNames(SinErrores, Text.Trim),
    Columnas = Table.SelectColumns(Limpios, Cols, MissingField.UseNull),
    ATexto = (v) => let t = if v = null then "" else Text.Trim(Text.From(v)) in if t = "" then null else t,
    AHoraTxt = (v) => if v is time then Time.ToText(v, "HH:mm") else if v is datetime then DateTime.ToText(v, "HH:mm") else if v is number then Time.ToText(Time.From(v - Number.RoundDown(v)), "HH:mm") else ATexto(v),
    AFechaHora = (v) => if v is datetime then v else if v is date then DateTime.From(v) else if v is number then DateTime.From(v) else if v is text then try DateTime.From(v) otherwise null else null,
    Validas = Table.SelectRows(Columnas, each ([Fecha] is datetime or [Fecha] is date) and [Novedad] <> null and Text.Trim(Text.From([Novedad])) <> ""),
    Tipos = Table.TransformColumns(Validas, {
        {"Fecha", Date.From, type date},
        {"Hora", AHoraTxt, type nullable text},
        {"Seccion", ATexto, type nullable text},
        {"Novedad", ATexto, type nullable text},
        {"Usuario", ATexto, type nullable text},
        {"Registrado", AFechaHora, type nullable datetime},
        {"IdCaptura", ATexto, type nullable text}}),
    // Área del tablero a la que pertenece cada sección (para filtrar por página)
    Area = Table.AddColumn(Tipos, "Area", each
        if List.Contains({"Reboses", "FWKO", "Tratadores", "Tanques", "Perfil crudo", "Interfases tanques", "Drenajes"}, [Seccion]) then "Crudo"
        else if List.Contains({"Calidad agua", "Retrolavados", "Perfil skim", "Interfases skim", "Skim entrada salida"}, [Seccion]) then "Agua"
        else if List.Contains({"Niveles", "Bodega", "PPM objetivo", "Producción"}, [Seccion]) then "Química y producción" else "Otras", type text)
in
    Area
