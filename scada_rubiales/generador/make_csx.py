import sys
P = sys.argv[1]
MEAS = [("Calidad_Crudo", "SCADA Balance SVG", "SCADA_Balance_SVG.dax"), ("Calidad_Crudo", "SCADA Crudo SVG", "SCADA_Crudo_SVG.dax"),
        ("Calidad_Agua", "SCADA Agua SVG", "SCADA_Agua_SVG.dax"), ("Retrolavados", "SCADA Retrolavados SVG", "SCADA_Retro_SVG.dax"),
        ("Registro_Diario", "SCADA Inventario SVG", "SCADA_Inventario_SVG.dax")]
VISTAS = ["1 · Planta CPF-2 y balance", "2 · Crudo", "3 · Agua", "4 · Retrolavados", "5 · Inventario de química"]
L = ["// Tabular Editor 2 o 3 · Herramientas externas > Tabular Editor (con el .pbix abierto)",
     "// Pestaña C# Script > pegar todo > Ejecutar (F5) > Guardar (Ctrl+S). Se puede ejecutar varias veces.",
     "// Crea: tabla 'Vista SCADA' (segmentador de planta), 5 medidas SVG y la medida 'SCADA Planta SVG' que muestra la vista elegida.",
     "void Crear(string tabla, string nombre, string dax) {",
     "    var t = Model.Tables[tabla];",
     "    if (t.Measures.Contains(nombre)) t.Measures[nombre].Delete();",
     "    var m = t.AddMeasure(nombre, dax, \"SCADA\");",
     "    m.DataCategory = \"ImageUrl\";",
     "}",
     'if (Model.Tables.Contains("Vista SCADA")) Model.Tables["Vista SCADA"].Delete();',
     'Model.AddCalculatedTable("Vista SCADA", @"DATATABLE ( ""Vista"", STRING, { ' + ", ".join('{ ""%s"" }' % v for v in VISTAS) + ' } )");']
for tabla, nombre, f in MEAS:
    L.append(f'Crear("{tabla}", "{nombre}", @"' + open(f"{P}/{f}").read().replace('"', '""') + '");')
sw = ('VAR v = SELECTEDVALUE ( \'Vista SCADA\'[Vista], "1" )\nRETURN\n    SWITCH ( LEFT ( v, 1 ), "1", [SCADA Balance SVG], "2", [SCADA Crudo SVG], '
      '"3", [SCADA Agua SVG], "4", [SCADA Retrolavados SVG], "5", [SCADA Inventario SVG] )')
L.append('Crear("Calidad_Crudo", "SCADA Planta SVG", @"' + sw.replace('"', '""') + '");')
L.append('Info("Listo: tabla Vista SCADA y 6 medidas SCADA creadas. Guarde con Ctrl+S y vuelva a Power BI.");')
open(f"{P}/Crear_medidas_SCADA.csx", "w").write("\n".join(L) + "\n")
