// Datos dummy de la prueba de campo: filas del Excel de línea base con Periodo «Prueba …» (hojas hReboses, hAguaTrenes, hAguaPiscina, hTanquesPuntoAPunto).
// Sirven para ver la comparación histórico vs prueba antes de tener datos reales. En cuanto la Power App tenga la primera captura
// desde InicioPrueba (Reboses, Calidad_Agua o Calidad_Crudo), esta función las quita y quedan solo los datos reales.
let
    Cuenta = (t) => try Table.RowCount(Table.SelectRows(t, each try Date.From([Fecha]) >= InicioPrueba otherwise false)) otherwise 0,
    HayPrueba = Cuenta(Reboses_Reporte) + Cuenta(Calidad_Agua_Reporte) + Cuenta(Calidad_Crudo_Reporte) > 0,
    Quitar = (t as table) as table => if HayPrueba and List.Contains(Table.ColumnNames(t), "Periodo")
        then Table.SelectRows(t, each not Text.StartsWith(if [Periodo] = null then "" else Text.From([Periodo]), "Prueba")) else t
in
    Quitar
