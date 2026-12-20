let
    // ==== EDITAR UNA SOLA VEZ: volumen útil de cada equipo (bbl) para el tiempo de residencia ====
    Volumenes = [#"ET-0001" = null, #"ET-0101" = null, #"ET-0201" = null, #"ET-0301" = null, #"ET-0401" = null, #"ET-0501" = null],
    Libro = Excel.Workbook(#"Archivo Excel", null, true),
    Encontrada = Table.SelectRows(Libro, each [Item] = "tNivelesTratadores" and [Kind] = "Table"),
    // Si el Excel todavía no tiene la tabla, se devuelve vacía (no rompe la actualización)
    Cols = {"Fecha", "Hora", "FechaHora", "Equipo", "En_servicio", "Nivel_total_mm", "Int_crudo_emulsion_mm", "Int_emulsion_agua_mm",
            "Espesor_emulsion_mm", "Temperatura_F", "Caudal_entrada_BPD", "Usuario", "Registrado", "IdCaptura"},
    Fuente = if Table.IsEmpty(Encontrada) then #table(Cols, {}) else Encontrada{0}[Data],
    SinErrores = Table.ReplaceErrorValues(Fuente, List.Transform(Table.ColumnNames(Fuente), each {_, null})),
    Limpios = Table.TransformColumnNames(SinErrores, Text.Trim),
    Columnas = Table.SelectColumns(Limpios, Cols, MissingField.UseNull),
    ANumero = (v) => if v is number then v else if v is text then try Number.From(v) otherwise null else null,
    ATexto = (v) => let t = if v = null then "" else Text.Trim(Text.From(v)) in if t = "" then null else t,
    AMayus = (v) => let t = ATexto(v) in if t = null then null else Text.Upper(t),
    AHora = (v) => if v is time then v else if v is datetime then DateTime.Time(v) else if v is number then Time.From(v - Number.RoundDown(v)) else if v is text then try Time.From(v) otherwise null else null,
    AFechaHora = (v) => if v is datetime then v else if v is date then DateTime.From(v) else if v is number then DateTime.From(v) else if v is text then try DateTime.From(v) otherwise null else null,
    Validas = Table.SelectRows(Columnas, each [Fecha] is datetime or [Fecha] is date),
    Tipos = Table.TransformColumns(Validas, {
        {"Fecha", Date.From, type date},
        {"Hora", AHora, type nullable time},
        {"FechaHora", AFechaHora, type nullable datetime},
        {"Equipo", AMayus, type nullable text},
        {"En_servicio", ATexto, type nullable text},
        {"Nivel_total_mm", ANumero, type nullable number},
        {"Int_crudo_emulsion_mm", ANumero, type nullable number},
        {"Int_emulsion_agua_mm", ANumero, type nullable number},
        {"Espesor_emulsion_mm", ANumero, type nullable number},
        {"Temperatura_F", ANumero, type nullable number},
        {"Caudal_entrada_BPD", ANumero, type nullable number},
        {"Usuario", ATexto, type nullable text},
        {"Registrado", AFechaHora, type nullable datetime},
        {"IdCaptura", ATexto, type nullable text}}),
    // FechaHora vacía = Fecha + Hora
    ConFH = Table.ReplaceValue(Tipos, each [FechaHora], each if [FechaHora] <> null then [FechaHora] else if [Hora] = null then DateTime.From([Fecha]) else [Fecha] & [Hora], Replacer.ReplaceValue, {"FechaHora"}),
    // Espesor vacío = interfase crudo/emulsión − interfase emulsión/agua
    ConEspesor = Table.ReplaceValue(ConFH, each [Espesor_emulsion_mm], each if [Espesor_emulsion_mm] <> null then [Espesor_emulsion_mm]
        else if [Int_crudo_emulsion_mm] <> null and [Int_emulsion_agua_mm] <> null then [Int_crudo_emulsion_mm] - [Int_emulsion_agua_mm] else null, Replacer.ReplaceValue, {"Espesor_emulsion_mm"}),
    ConVol = Table.AddColumn(ConEspesor, "Volumen_util_bbl", each if [Equipo] = null then null else Record.FieldOrDefault(Volumenes, [Equipo], null), type nullable number),
    // Tiempo de residencia = volumen útil ÷ caudal de entrada × 24 h (solo con el equipo en servicio)
    ConTR = Table.AddColumn(ConVol, "Tiempo_residencia_h", each if [Volumen_util_bbl] = null or [Caudal_entrada_BPD] = null or [Caudal_entrada_BPD] <= 0
        or Text.Upper([En_servicio] ?? "SÍ") = "NO" then null else [Volumen_util_bbl] / [Caudal_entrada_BPD] * 24, type nullable number),
    // Table.ReplaceValue deja las columnas como "any" (Power BI las carga como texto y los promedios fallan): se fijan los tipos al final
    Final = Table.TransformColumnTypes(ConTR, {{"Fecha", type date}, {"Hora", type time}, {"FechaHora", type datetime}, {"Nivel_total_mm", type number},
        {"Int_crudo_emulsion_mm", type number}, {"Int_emulsion_agua_mm", type number}, {"Espesor_emulsion_mm", type number}, {"Temperatura_F", type number},
        {"Caudal_entrada_BPD", type number}, {"Volumen_util_bbl", type number}, {"Tiempo_residencia_h", type number}})
in
    Final
