// Fiscalización de tanques de almacenamiento del Excel de línea base (hTanquesPuntoAPunto) en el formato de Calidad_Crudo.
// Tiempo puesta a punto = horas desde inicio de drenado hasta crudo a punto. Si el Excel no está disponible devuelve una tabla vacía.
let
    Vacia = #table(type table [Fecha = date, Hora = time, #"Punto de muestra" = text, BS = number, W = number, BSW = number, API = number, Temperatura = number,
        Viscosidad = number, #"Inicia recibo" = datetime, #"Cierra recibo" = datetime, #"Tiempo llenado [h]" = number, #"Punto del TK" = text, #"Horas drenado" = number,
        Estado = text, Fiscalizado = datetime, #"Tiempo puesta a punto [h]" = number, #"Cumple BSW" = text, #"Cumple puesta a punto" = text,
        #"Novedades Operativas" = text, Comentarios = text, #"BSW cliente" = number, FechaHora = datetime], {}),
    Leer = () => let
        Libro = Excel.Workbook(#"Archivo Linea Base", null, true),
        H = QuitarDummy(Table.PromoteHeaders(Libro{[Item = "hTanquesPuntoAPunto", Kind = "Sheet"]}[Data], [PromoteAllScalars = true])),
        Num = (v) => if v = null then null else if v is number then v else try Number.From(Text.Replace(Text.From(v), ",", "."), "en-US") otherwise null,
        FH = (v) => if v is datetime then v else if v is date then DateTime.From(v) else if v is number then DateTime.From(v) else try DateTime.From(v) otherwise null,
        Filas = Table.SelectRows(H, each FH([A_punto]) <> null and [Tanque] <> null),
        T = Table.FromRecords(Table.TransformRows(Filas, each let ap = FH([A_punto]), b = Num([BSW_fiscal_pct]), tp = Num([Horas_drenado_a_punto]) in
            [Fecha = DateTime.Date(ap), Hora = DateTime.Time(ap), #"Punto de muestra" = Text.Upper(Text.Trim(Text.From([Tanque]))), BS = null, W = null, BSW = b, API = null,
             Temperatura = Num([Temperatura_F]), Viscosidad = null, #"Inicia recibo" = FH([Inicio_recibo]), #"Cierra recibo" = FH([Inicio_drenado]),
             #"Tiempo llenado [h]" = null, #"Punto del TK" = null, #"Horas drenado" = tp, Estado = "Fiscalizado", Fiscalizado = ap, #"Tiempo puesta a punto [h]" = tp,
             #"Cumple BSW" = if b = null then null else if b <= 0.5 then "Cumple" else "No cumple",
             #"Cumple puesta a punto" = if tp = null then null else if tp <= 12 then "Cumple" else "No cumple",
             #"Novedades Operativas" = null, Comentarios = "Línea base " & Text.From([Periodo]), #"BSW cliente" = null, FechaHora = ap]))
    in Table.Buffer(Table.TransformColumnTypes(T, {{"Fecha", type date}, {"Hora", type time}, {"Punto de muestra", type text}, {"BS", type number}, {"W", type number}, {"BSW", type number},
            {"API", type number}, {"Temperatura", type number}, {"Viscosidad", type number}, {"Inicia recibo", type datetime}, {"Cierra recibo", type datetime},
            {"Tiempo llenado [h]", type number}, {"Punto del TK", type text}, {"Horas drenado", type number}, {"Estado", type text}, {"Fiscalizado", type datetime},
            {"Tiempo puesta a punto [h]", type number}, {"Cumple BSW", type text}, {"Cumple puesta a punto", type text}, {"Novedades Operativas", type text},
            {"Comentarios", type text}, {"BSW cliente", type number}, {"FechaHora", type datetime}})),
    Resultado = try Leer() otherwise Vacia
in
    Resultado
