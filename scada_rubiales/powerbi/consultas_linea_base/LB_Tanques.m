// Puesta a punto de tanques 2022: horas de drenado a punto, BSW fiscalizado y temperatura
let
    Libro = Excel.Workbook(File.Contents(RutaLineaBase), null, true),
    H = Table.PromoteHeaders(Libro{[Item = "hTanquesPuntoAPunto", Kind = "Sheet"]}[Data], [PromoteAllScalars = true]),
    Num = (v) => if v = null then null else if v is number then v else try Number.From(Text.Replace(Text.From(v), ",", "."), "en-US") otherwise null,
    Fec = (v) => if v is date then v else if v is datetime then Date.From(v) else if v is number then Date.From(v) else try Date.From(v) otherwise null,
    FH = (v) => if v is datetime then v else if v is date then DateTime.From(v) else if v is number then DateTime.From(v) else try DateTime.From(v) otherwise null,
    Txt = (v) => if v = null then null else Text.Trim(Text.From(v)),
    Texto = {"Periodo", "Tanque"}, Fechas = {"Fecha"}, FechasHora = {"Inicio_recibo", "Inicio_drenado", "A_punto"},
    Conv = Table.TransformColumns(H, List.Transform(Table.ColumnNames(H), (c) =>
        if List.Contains(Texto, c) then {c, Txt, type nullable text}
        else if List.Contains(Fechas, c) then {c, Fec, type nullable date}
        else if List.Contains(FechasHora, c) then {c, FH, type nullable datetime}
        else {c, Num, type nullable number}))
in
    Conv
