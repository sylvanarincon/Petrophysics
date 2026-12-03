"""Genera Tablero_Diario_Rubiales_SCADA.pbix (versión Halliburton) a partir del .pbix original.
- Tema corporativo Halliburton (claro) en lugar del tema HPC.
- Colores fijos de las 16 hojas pasados a la paleta Halliburton.
- 6 secciones gerenciales con gráficas nativas (funcionan sin script).
- 1 página SCADA · Planta CPF-2 con segmentador de vista (requiere el script de Tabular Editor).
Uso: python3 build_pbix.py original.pbix tema.json salida.pbix medidas.csv
"""
import sys, os, json, zipfile, copy, re, hashlib
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import sections
import pages2

SRC, THEME, OUT, MEASURES_CSV = sys.argv[1:5]
sections.load_measures(MEASURES_CSV)
zin = zipfile.ZipFile(SRC)
files = {i.filename: zin.read(i.filename) for i in zin.infolist()}
order = [i.filename for i in zin.infolist()]
P = "Report/definition/pages/"
BG = "#F4F4F4"

# Paleta HPC -> Halliburton (rojo #CC0000, negro #231F20, grises)
HEX = {"#A4262C": "#CC0000", "#6E1A1F": "#231F20", "#D98880": "#D1D3D4", "#FBF7F6": "#F4F4F4", "#E8B4B0": "#F2B8B8",
       "#B5541C": "#F2A900", "#B8860B": "#6D6E71", "#C0504D": "#CC0000", "#5F6368": "#6D6E71"}
stats = {"colores": 0}


def recolor(txt):
    def rep(m):
        n = HEX.get(m.group(0).upper())
        if n:
            stats["colores"] += 1
            return n
        return m.group(0)
    return re.sub(r"#[0-9A-Fa-f]{6}", rep, txt)


for name in order:
    if name.startswith(P) and name.endswith(".json"):
        files[name] = recolor(files[name].decode("utf-8-sig")).encode("utf-8")
files["Report/StaticResources/RegisteredResources/HPC_Rojo_Corporativo.json"] = open(THEME, "rb").read()
for name in order:
    if name.startswith("Report/StaticResources/RegisteredResources/") and name.endswith(".svg"):
        files[name] = files[name].replace(b'stroke="currentColor"', b'stroke="#CC0000"')

fecha_slicer = fase_slicer = base_table = None
for name in order:
    if not name.endswith("visual.json"):
        continue
    j = json.loads(files[name]); s = json.dumps(j)
    if base_table is None and '"SVG tanque crudo"' in s and j["visual"]["visualType"] == "tableEx":
        base_table = j
    if "ag01resumenagua00001" in name and j["visual"]["visualType"] == "slicer":
        if '"Property": "Fecha"' in s:
            fecha_slicer = j
        if '"Property": "Fase"' in s:
            fase_slicer = j
assert base_table and fecha_slicer and fase_slicer
lit, solid, vid = sections.lit, sections.solid, sections.vid

# ------------------------------------------------------------ SCADA · Planta CPF-2 (una página con segmentador de vista)
pid, title = "sc00scadaplanta00001", "1 · SCADA planta CPF-2"
pg = sections.Page(files, pid, title)
pg.add(sections.textbox("SCADA · Planta CPF-2", "Elija la vista: planta y balance de materia y energía, crudo, agua, retrolavados o inventario"), 20, 6, 1100, 86, "titulo")
for i, (txt, target) in enumerate(sections.NAV):
    pg.add(sections.button(txt, target, target == pid), 20 + i * 166, 100, 158, 40, "nav" + str(i))
for sl, y, h, key in [(fecha_slicer, 152, 150, "sfecha"), (fase_slicer, 316, 90, "sfase")]:
    c = copy.deepcopy(sl); pg.z += 100
    c["name"] = vid(pid, key)
    c["position"] = {"x": 20, "y": y, "z": pg.z, "height": h, "width": 250, "tabOrder": pg.z}
    c["visual"]["objects"].pop("general", None)
    d = c["visual"]["objects"].get("data", [{}])[0].get("properties", {}); d.pop("startDate", None); d.pop("endDate", None)
    files[P + f"{pid}/visuals/{c['name']}/visual.json"] = json.dumps(c, ensure_ascii=False).encode()
# segmentador de vista (tabla 'Vista SCADA' creada por el script de Tabular Editor)
c = copy.deepcopy(fase_slicer); pg.z += 100
c["name"] = vid(pid, "svista")
c["position"] = {"x": 20, "y": 420, "z": pg.z, "height": 300, "width": 250, "tabOrder": pg.z}
vf = {"Column": {"Expression": {"SourceRef": {"Entity": "Vista SCADA"}}, "Property": "Vista"}}
c["visual"]["query"] = {"queryState": {"Values": {"projections": [{"field": vf, "queryRef": "Vista SCADA.Vista", "nativeQueryRef": "Vista", "active": True}]}}}
c["visual"]["objects"] = {"data": [{"properties": {"mode": lit("'Basic'")}}],
                          "header": [{"properties": {"text": lit("'Vista de planta'"), "bold": lit("true"), "textSize": lit("14D"), "fontColor": solid("#231F20")}}],
                          "items": [{"properties": {"textSize": lit("13D")}}],
                          "selection": [{"properties": {"singleSelect": lit("true"), "strictSingleSelect": lit("true")}}]}
c["visual"].pop("syncGroup", None)
files[P + f"{pid}/visuals/{c['name']}/visual.json"] = json.dumps(c, ensure_ascii=False).encode()
tb = copy.deepcopy(base_table)
tb["name"] = vid(pid, "tabla")
pg.z += 100
tb["position"] = {"x": 286, "y": 152, "z": pg.z, "height": 920, "width": 1628, "tabOrder": pg.z}
ent, meas = "Calidad_Crudo", "SCADA Planta SVG"
pr = tb["visual"]["query"]["queryState"]["Values"]["projections"][0]
pr["field"] = {"Measure": {"Expression": {"SourceRef": {"Entity": ent}}, "Property": meas}}
pr["queryRef"] = f"{ent}.{meas}"; pr["nativeQueryRef"] = meas; pr["displayName"] = " "
ob = tb["visual"]["objects"]
g = ob["grid"][0]["properties"]
g["imageHeight"] = lit("880D"); g["imageWidth"] = lit("1565D"); g["outlineColor"] = solid("#FFFFFF")
ob["columnHeaders"][0]["properties"].update({"fontColor": solid("#FFFFFF"), "backColor": solid("#FFFFFF"), "fontSize": lit("8D")})
ob["values"][0]["properties"] = {"backColor": solid("#FFFFFF"), "backColorSecondary": solid("#FFFFFF")}
ob["columnWidth"] = [{"properties": {"value": lit("1575D")}, "selector": {"metadata": f"{ent}.{meas}"}}]
tb["visual"]["visualContainerObjects"]["border"][0]["properties"]["show"] = lit("false")
tb.pop("filterConfig", None)
files[P + f"{pid}/visuals/{tb['name']}/visual.json"] = json.dumps(tb, ensure_ascii=False).encode()
pg.save()

new_sections = pages2.build(files, {"fecha": fecha_slicer, "fase": fase_slicer})
pages_json = json.loads(files[P + "pages.json"])
nuevas = [pid] + new_sections
pages_json["pageOrder"] = nuevas + [p for p in pages_json["pageOrder"] if p not in nuevas]
pages_json["activePageName"] = new_sections[0]
files[P + "pages.json"] = json.dumps(pages_json, ensure_ascii=False).encode()

ct = files["[Content_Types].xml"].decode("utf-8-sig")
files["[Content_Types].xml"] = ("﻿" + ct.replace('<Override PartName="/SecurityBindings" ContentType="" />', "")).encode("utf-8")
new_names = [n for n in files if n not in order]
with zipfile.ZipFile(OUT, "w", zipfile.ZIP_DEFLATED) as z:
    for n in order + new_names:
        if n != "SecurityBindings":
            z.writestr(n, files[n])
print("cambios de color:", stats["colores"], "· entradas nuevas:", len(new_names))
