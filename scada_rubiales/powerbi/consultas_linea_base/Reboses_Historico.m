// Reboses del Excel de línea base (hReboses: 2022 Alberta y 2026) con los mismos nombres de la Power App,
// para que el SCADA muestre cualquier fecha. Si el Excel no está disponible devuelve una tabla vacía.
let
    Vacia = #table(type table [Fecha = date, Hora = time, Equipo = text, Grupo = text, BSW = number, #"Emulsión" = number, #"Sólidos" = number, #"% Agua" = number, FechaHora = datetime], {}),
    Leer = () => let
        Libro = Excel.Workbook(#"Archivo Linea Base", null, true),
        H = QuitarDummy(Table.PromoteHeaders(Libro{[Item = "hReboses", Kind = "Sheet"]}[Data], [PromoteAllScalars = true])),
        Num = (v) => if v = null then null else if v is number then v else try Number.From(Text.Replace(Text.From(v), ",", "."), "en-US") otherwise null,
        Fec = (v) => if v is date then v else if v is datetime then Date.From(v) else if v is number then Date.From(v) else try Date.From(v) otherwise null,
        Hor = (v) => if v is time then v else if v is datetime then DateTime.Time(v) else if v is number then Time.From(v - Number.RoundDown(v)) else if v = null then null else try Time.From(Text.Start(Text.Trim(Text.From(v)), 5)) otherwise null,
        // FWKO 1 → REBOSE FWKO 1 · TK CABEZA 1 → REBOSE TK CABEZA 1 · TRATADOR ET-0101 → REBOSE TRATADOR ET 0101
        Eq = (e) => let u = Text.Upper(Text.Trim(Text.From(e))) in "REBOSE " & Text.Replace(u, "ET-", "ET "),
        Gr = (g) => let u = Text.Upper(Text.Trim(Text.From(g))) in if u = "TK CABEZA" then "TANQUES DE CABEZA" else if u = "TRATADORES" then "TRATADORES" else u,
        Filas = Table.SelectRows(H, each Fec([Fecha]) <> null and [Equipo] <> null),
        T = Table.FromRecords(Table.TransformRows(Filas, each let f = Fec([Fecha]), h = Hor([Hora]) in [Fecha = f, Hora = h, Equipo = Eq([Equipo]), Grupo = Gr([Grupo]),
            BSW = Num([BSW_total_pct]), #"Emulsión" = Num([Emulsion_pct]), #"Sólidos" = Num([Solidos_pct]), #"% Agua" = Num([Agua_pct]),
            FechaHora = if h = null then DateTime.From(f) else f & h]))
    in Table.Buffer(Table.TransformColumnTypes(T, {{"Fecha", type date}, {"Hora", type time}, {"Equipo", type text}, {"Grupo", type text}, {"BSW", type number},
            {"Emulsión", type number}, {"Sólidos", type number}, {"% Agua", type number}, {"FechaHora", type datetime}})),
    Resultado = try Leer() otherwise Vacia
in
    Resultado
