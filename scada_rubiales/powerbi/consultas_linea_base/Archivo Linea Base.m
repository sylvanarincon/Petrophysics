// Busca Linea_Base_Rubiales.xlsx en el mismo SharePoint del reporte diario (cualquier carpeta del sitio); si hay varios, el más reciente
let
    Source = SharePoint.Files("https://halliburton.sharepoint.com/sites/ReporteDiarioCampoRubiales", [ApiVersion = 15]),
    Coincidencias = Table.SelectRows(Source, each Text.Lower(Text.Trim([Name])) = "linea_base_rubiales.xlsx"),
    Ordenadas = Table.Sort(Coincidencias, {{"Date modified", Order.Descending}}),
    Archivo = if Table.IsEmpty(Ordenadas) then error "No se encontró 'Linea_Base_Rubiales.xlsx' en el SharePoint ReporteDiarioCampoRubiales. Súbalo a cualquier carpeta del sitio." else Ordenadas{0}[Content]
in
    Archivo
