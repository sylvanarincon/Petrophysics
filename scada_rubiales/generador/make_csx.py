import sys
P = sys.argv[1]
MEAS = [("Calidad_Crudo", "SCADA Crudo SVG", "SCADA_Crudo_SVG.dax"), ("Calidad_Agua", "SCADA Agua SVG", "SCADA_Agua_SVG.dax"),
        ("Retrolavados", "SCADA Retrolavados SVG", "SCADA_Retro_SVG.dax"), ("Registro_Diario", "SCADA Inventario SVG", "SCADA_Inventario_SVG.dax")]
COL = {"#D7EFDA": "#1F5135", "#FCEFC7": "#5C4A12", "#F6D5D2": "#6B2424", "#E8EEF7": "#23344A", "#FBE3CF": "#5A3A1E",
       "#EEEEEE": "#2E3742", "#86C493": "#2EA45E", "#EBC55A": "#F2B62E", "#E39A93": "#E63C38"}
L = ["// Tabular Editor 2 o 3 · Herramientas externas > Tabular Editor (con el .pbix abierto)",
     "// Pestaña C# Script > pegar > Ejecutar (F5) > Guardar (Ctrl+S). Se puede ejecutar varias veces.",
     "// 1) Crea/reemplaza las 4 medidas SCADA (carpeta 'SCADA', categoría Image URL).",
     "// 2) Ajusta los colores de las medidas de semáforo y de los tanques SVG para el tema oscuro.",
     "using System.Text.RegularExpressions;",
     "void Crear(string tabla, string nombre, string dax) {",
     "    var t = Model.Tables[tabla];",
     "    if (t.Measures.Contains(nombre)) t.Measures[nombre].Delete();",
     "    var m = t.AddMeasure(nombre, dax, \"SCADA\");",
     "    m.DataCategory = \"ImageUrl\";",
     "}"]
for tabla, nombre, f in MEAS:
    L.append(f'Crear("{tabla}", "{nombre}", @"' + open(f"{P}/{f}").read().replace('"', '""') + '");')
L.append("var colores = new Dictionary<string, string> {")
L.append(",\n".join(f'    {{ "{k}", "{v}" }}' for k, v in COL.items()))
L.append("};")
L.append('''int cambiadas = 0;
foreach (var m in Model.AllMeasures.ToList()) {
    if (m.DisplayFolder == "SCADA") continue;
    var e = m.Expression;
    foreach (var kv in colores) e = Regex.Replace(e, Regex.Escape(kv.Key), kv.Value, RegexOptions.IgnoreCase);
    if (m.Name == "SVG tanque crudo" || m.Name == "SVG tanque skim") {
        e = e.Replace("fill='rgb(33,33,33)'", "fill='rgb(222,228,236)'");
        e = e.Replace("fill='rgb(60,60,60)'", "fill='rgb(200,208,218)'");
        e = e.Replace("fill='rgb(120,120,120)'", "fill='rgb(150,160,172)'");
        e = e.Replace("points='70,32 100,12 210,12 240,32' fill='white'", "points='70,32 100,12 210,12 240,32' fill='rgb(150,160,172)'");
        e = Regex.Replace(e, "fill='white'/>\\"(\\\\s*)VAR Borde", "fill='rgb(36,44,56)'/>\\"$1VAR Borde");
    }
    if (e != m.Expression) { m.Expression = e; cambiadas++; }
}
Info("Medidas SCADA creadas: 4 · medidas de color ajustadas al tema oscuro: " + cambiadas);''')
open(f"{P}/Crear_medidas_SCADA.csx", "w").write("\n".join(L) + "\n")
# versión manual de las medidas de color
