import sys
P = sys.argv[1]
MEAS = [("Calidad_Crudo", "SCADA Balance SVG", "SCADA_Balance_SVG.dax"), ("Calidad_Crudo", "SCADA Crudo SVG", "SCADA_Crudo_SVG.dax"),
        ("Calidad_Agua", "SCADA Agua SVG", "SCADA_Agua_SVG.dax"), ("Retrolavados", "SCADA Retrolavados SVG", "SCADA_Retro_SVG.dax"),
        ("Registro_Diario", "SCADA Inventario SVG", "SCADA_Inventario_SVG.dax")]
VISTAS = ["1 · Planta CPF-2 y balance", "2 · Crudo", "3 · Agua", "4 · Retrolavados", "5 · Inventario de química"]
L = ["// Tabular Editor 2 o 3 · Herramientas externas > Tabular Editor (con el .pbix abierto)",
     "// Pestaña C# Script > pegar todo > Ejecutar (F5) > Guardar (Ctrl+S). Se puede ejecutar varias veces.",
     "// Crea las 5 medidas SVG de las páginas SCADA y las medidas de días de stock al consumo inyectado.",
     "void Crear(string tabla, string nombre, string dax) {",
     "    var t = Model.Tables[tabla];",
     "    if (t.Measures.Contains(nombre)) t.Measures[nombre].Delete();",
     "    var m = t.AddMeasure(nombre, dax, \"SCADA\");",
     "    m.DataCategory = \"ImageUrl\";",
     "}",
     'if (Model.Tables.Contains("Vista SCADA")) Model.Tables["Vista SCADA"].Delete();',
     'void Simple(string tabla, string nombre, string dax, string formato) {',
     '    var t = Model.Tables[tabla];',
     '    if (t.Measures.Contains(nombre)) t.Measures[nombre].Delete();',
     '    var m = t.AddMeasure(nombre, dax, "Inventario");',
     '    m.FormatString = formato;',
     '}',
     'Simple("Registro_Diario", "Días de stock piso a consumo real", "DIVIDE ( [Existencias piso gal], [Consumo promedio GPD] )", "0.0");',
     'Simple("Registro_Diario_Agua", "Días de stock piso a consumo real (agua)", "DIVIDE ( [Existencias piso gal (agua)], [Consumo promedio GPD (agua)] )", "0.0");']
for tabla, nombre, f in MEAS:
    L.append(f'Crear("{tabla}", "{nombre}", @"' + open(f"{P}/{f}").read().replace('"', '""') + '");')
L.append('if (Model.Tables["Calidad_Crudo"].Measures.Contains("SCADA Planta SVG")) Model.Tables["Calidad_Crudo"].Measures["SCADA Planta SVG"].Delete();')
L.append('Info("Listo: 5 medidas SCADA y 2 de días de stock a consumo real creadas. Guarde con Ctrl+S y vuelva a Power BI.");')
open(f"{P}/Crear_medidas_SCADA.csx", "w").write("\n".join(L) + "\n")
