"""Archivos para crear las medidas SCADA sin Tabular Editor: vista TMDL y vista de consultas DAX de Power BI Desktop."""
import sys
P = sys.argv[1]
SVG = [("Calidad_Crudo", "SCADA Balance SVG", "SCADA_Balance_SVG.dax"), ("Calidad_Crudo", "SCADA Crudo SVG", "SCADA_Crudo_SVG.dax"),
       ("Calidad_Agua", "SCADA Agua SVG", "SCADA_Agua_SVG.dax"), ("Retrolavados", "SCADA Retrolavados SVG", "SCADA_Retro_SVG.dax"),
       ("Registro_Diario", "SCADA Inventario SVG", "SCADA_Inventario_SVG.dax")]
DIAS = [("Registro_Diario", "Días de stock piso a consumo real", "DIVIDE ( [Existencias piso gal], [Consumo promedio GPD] )"),
        ("Registro_Diario_Agua", "Días de stock piso a consumo real (agua)", "DIVIDE ( [Existencias piso gal (agua)], [Consumo promedio GPD (agua)] )")]
items = [(t, n, open(f"{P}/{f}", encoding="utf-8").read().strip(), "svg") for t, n, f in SVG] + [(t, n, e, "dias") for t, n, e in DIAS]

# --- Vista TMDL (crea las medidas con su categoría Image URL en un solo paso)
tm = ["createOrReplace", ""]
by = {}
for t, n, e, k in items:
    by.setdefault(t, []).append((n, e, k))
for t, ms in by.items():
    tm.append(f"\tref table {t}")
    tm.append("")
    for n, e, k in ms:
        body = "\n".join("\t\t\t\t" + ln for ln in e.splitlines() if not ln.lstrip().startswith("//"))
        tm.append(f"\t\tmeasure '{n}' = ```")
        tm.append(body)
        tm.append("\t\t\t\t```")
        if k == "svg":
            tm.append("\t\t\tdataCategory: ImageUrl")
            tm.append("\t\t\tdisplayFolder: SCADA")
        else:
            tm.append("\t\t\tformatString: 0.0")
            tm.append("\t\t\tdisplayFolder: Inventario")
        tm.append("")
open(f"{P}/Medidas_SCADA_vista_TMDL.tmdl", "w", encoding="utf-8").write("\n".join(tm) + "\n")

# --- Vista de consultas DAX (alternativa)
dq = ["// Vista de consultas DAX: pegue todo, pulse 'Actualizar modelo con los cambios' (Update model with changes).", "DEFINE"]
for t, n, e, k in items:
    body = "\n".join("\t\t" + ln for ln in e.splitlines() if not ln.lstrip().startswith("//"))
    dq.append(f"\tMEASURE '{t}'[{n}] =\n{body}")
dq.append("EVALUATE { 1 }")
open(f"{P}/Medidas_SCADA_vista_consultas_DAX.dax", "w", encoding="utf-8").write("\n".join(dq) + "\n")
print("ok")
