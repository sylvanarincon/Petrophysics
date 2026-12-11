// Línea base por punto y variable con TODOS los días históricos (2020, 2022 Alberta, 2026): percentiles, media, desviación y % de días dentro de KPI
let
    H = Table.SelectRows(LB_Diario, each [Fase] = "Histórico"),
    Pct = (l as list, p as number) => let s = List.Sort(List.RemoveNulls(l)), n = List.Count(s), pos = p * (n - 1), lo = Number.RoundDown(pos), hi = Number.RoundUp(pos)
        in if n = 0 then null else s{lo} + (s{hi} - s{lo}) * (pos - lo),
    G = Table.Group(H, {"Clave"}, {
        {"Area", each [Area]{0}, type text},
        {"Grupo", each [Grupo]{0}, type text},
        {"Punto", each [Punto]{0}, type text},
        {"Variable", each [Variable]{0}, type text},
        {"Mejor si", each [#"Mejor si"]{0}, type text},
        {"Dias", each Table.RowCount(_), Int64.Type},
        {"P10", each Pct([Valor], 0.1), type number},
        {"P25", each Pct([Valor], 0.25), type number},
        {"P50", each Pct([Valor], 0.5), type number},
        {"P75", each Pct([Valor], 0.75), type number},
        {"P90", each Pct([Valor], 0.9), type number},
        {"Media", each List.Average([Valor]), type number},
        {"Desv", each if List.Count([Valor]) < 2 then null else List.StandardDeviation([Valor]), type nullable number},
        {"Min", each List.Min([Valor]), type number},
        {"Max", each List.Max([Valor]), type number},
        {"KPI", each List.Max([KPI]), type nullable number},
        {"Pct_dias_KPI", each let k = List.RemoveNulls([Dentro_KPI_pct]) in if List.IsEmpty(k) then null else List.Average(k), type nullable number},
        {"Periodos", each Text.Combine(List.Sort(List.Distinct([Periodo])), ", "), type text},
        {"Fecha peor dia", each let t = Table.Sort(_, {{"Valor", if [#"Mejor si"]{0} = "Mayor" then Order.Ascending else Order.Descending}}) in t{0}[Fecha], type date}})
in
    G
