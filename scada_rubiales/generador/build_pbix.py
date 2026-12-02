"""Genera Tablero_Diario_Rubiales_SCADA.pbix a partir del original:
- tema oscuro SCADA (reemplaza el tema registrado),
- remapeo de colores fijos en las 16 páginas para fondo oscuro,
- 4 páginas SCADA nuevas al inicio (tabla con la medida SVG + segmentadores sincronizados).
Uso: python3 build_pbix.py original.pbix tema.json salida.pbix
"""
import sys, os, json, zipfile, copy, re, hashlib
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import sections

SRC, THEME, OUT, MEASURES_CSV = sys.argv[1:5]
sections.load_measures(MEASURES_CSV)
zin = zipfile.ZipFile(SRC)
files = {i.filename: zin.read(i.filename) for i in zin.infolist()}
order = [i.filename for i in zin.infolist()]

BG, PANEL, PANEL2, LINE, INK, DIM, HEAD = "#14191F", "#1C222B", "#202731", "#2E3742", "#E6EBF1", "#C9D2DC", "#262E39"

# (color, contexto) -> nuevo color. Contexto = nombre de propiedad que aparece en la ruta.
RULES = [
    ("#FFFFFF", "background", PANEL), ("#FBF7F6", "background", BG), ("#D98880", "border", LINE),
    ("#6E1A1F", "title", DIM), ("#6E1A1F", "header", DIM), ("#6E1A1F", "calloutValue", INK), ("#6E1A1F", "labels", INK),
    ("#FFFFFF", "backColorSecondary", PANEL2), ("#FFFFFF", "columnHeaders", HEAD), ("#FFFFFF", "values", PANEL),
    ("#FFFFFF", "outlineColor", LINE), ("#FFFFFF", "FillRule", PANEL), ("#BDBDBD", "FillRule", "#3A4452"),
    ("#6E1A1F", "dataPoint", "#E07A5F"), ("#5F6368", "dataPoint", "#9AA6B4"), ("#C8C6C4", "dataPoint", "#6B7685"),
    ("#5F6368", "target", INK), ("#5F6368", "y1AxisReferenceLine", "#F2B62E"),
]
TEXT = {"#6E1A1F": INK, "#5F6368": "#9AA6B4"}
stats = {}


def remap(o, path):
    if isinstance(o, dict):
        for k, v in o.items():
            if k == "color" and isinstance(v, str) and v.startswith("#") and path and path[-1] == "textStyle":
                n = TEXT.get(v.upper())
                if n:
                    o[k] = n; stats["texto"] = stats.get("texto", 0) + 1
                continue
            if k == "Value" and isinstance(v, str) and re.fullmatch(r"'#[0-9A-Fa-f]{6}'", v):
                col = v.strip("'").upper()
                for c, ctx, new in RULES:
                    if c == col and any(ctx == p or (ctx in ("FillRule",) and p.startswith("linearGradient")) or ctx == p for p in path):
                        # columnHeaders: solo el fondo, no la letra
                        if ctx == "columnHeaders" and "backColor" not in path:
                            continue
                        if ctx == "values" and "backColor" not in path:
                            continue
                        o[k] = f"'{new}'"; stats[ctx] = stats.get(ctx, 0) + 1
                        break
                continue
            remap(v, path + [k])
    elif isinstance(o, list):
        for v in o:
            remap(v, path)


def dark_text_on_status(j):
    for entry in j.get("visual", {}).get("objects", {}).get("values", []):
        bc = entry.get("properties", {}).get("backColor", {})
        if '"Measure"' in json.dumps(bc) and "FillRule" not in json.dumps(bc):
            entry["properties"]["fontColor"] = {"solid": {"color": {"expr": {"Literal": {"Value": "'#14191F'"}}}}}
            stats["semáforo letra oscura"] = stats.get("semáforo letra oscura", 0) + 1


for name in order:
    if name.startswith("Report/definition/pages/") and (name.endswith("visual.json") or name.endswith("page.json")):
        j = json.loads(files[name].decode("utf-8-sig"))
        remap(j, [])
        dark_text_on_status(j)
        files[name] = json.dumps(j, ensure_ascii=False).encode("utf-8")

# Tema: se reemplaza el contenido del tema personalizado registrado (mismo nombre de archivo)
theme_path = "Report/StaticResources/RegisteredResources/HPC_Rojo_Corporativo.json"
files[theme_path] = open(THEME, "rb").read()

for name in order:
    if name.startswith("Report/StaticResources/RegisteredResources/") and name.endswith(".svg"):
        files[name] = files[name].replace(b'stroke="currentColor"', b'stroke="#E0A458"')

# --- Páginas SCADA
P = "Report/definition/pages/"
base_table = None
fecha_slicer = fase_slicer = None
for name in order:
    if not name.endswith("visual.json"):
        continue
    j = json.loads(files[name])
    s = json.dumps(j)
    if base_table is None and '"SVG tanque crudo"' in s and j["visual"]["visualType"] == "tableEx":
        base_table = j
    if "ag01resumenagua00001" in name and j["visual"]["visualType"] == "slicer":
        if '"Property": "Fecha"' in s:
            fecha_slicer = j
        if '"Property": "Fase"' in s:
            fase_slicer = j
assert base_table and fecha_slicer and fase_slicer


def vid(*k):
    return hashlib.md5("|".join(k).encode()).hexdigest()[:20]


def lit(v):
    return {"expr": {"Literal": {"Value": v}}}


SCADA = [("sc01scadacrudo000001", "SCADA · Crudo", "Calidad_Crudo", "SCADA Crudo SVG"),
         ("sc02scadaagua0000001", "SCADA · Agua", "Calidad_Agua", "SCADA Agua SVG"),
         ("sc03scadaretro000001", "SCADA · Retrolavados", "Retrolavados", "SCADA Retrolavados SVG"),
         ("sc04scadainvent00001", "SCADA · Inventario química", "Registro_Diario", "SCADA Inventario SVG")]
pages_json = json.loads(files[P + "pages.json"])
for pid, title, ent, meas in SCADA:
    page = {"$schema": "https://developer.microsoft.com/json-schemas/fabric/item/report/definition/page/2.1.0/schema.json",
            "name": pid, "displayName": title, "displayOption": "FitToPage", "height": 1080, "width": 1920,
            "objects": {"background": [{"properties": {"color": {"solid": {"color": lit(f"'{BG}'")}}, "transparency": lit("0D")}}]}}
    files[P + pid + "/page.json"] = json.dumps(page, ensure_ascii=False).encode()
    tb = copy.deepcopy(base_table)
    tb["name"] = vid(pid, "tabla")
    tb["position"] = {"x": 296, "y": 70, "z": 1000, "height": 1000, "width": 1620, "tabOrder": 1000}
    pr = tb["visual"]["query"]["queryState"]["Values"]["projections"][0]
    pr["field"] = {"Measure": {"Expression": {"SourceRef": {"Entity": ent}}, "Property": meas}}
    pr["queryRef"] = f"{ent}.{meas}"; pr["nativeQueryRef"] = meas; pr["displayName"] = " "
    ob = tb["visual"]["objects"]
    g = ob["grid"][0]["properties"]
    g["imageHeight"] = lit("900D"); g["imageWidth"] = lit("1600D"); g["outlineColor"] = {"solid": {"color": lit(f"'{BG}'")}}
    ob["columnHeaders"][0]["properties"]["fontColor"] = {"solid": {"color": lit(f"'{BG}'")}}
    ob["columnHeaders"][0]["properties"]["backColor"] = {"solid": {"color": lit(f"'{BG}'")}}
    ob["columnHeaders"][0]["properties"]["fontSize"] = lit("8D")
    ob["values"][0]["properties"] = {"backColor": {"solid": {"color": lit(f"'{BG}'")}}, "backColorSecondary": {"solid": {"color": lit(f"'{BG}'")}}}
    ob["columnWidth"] = [{"properties": {"value": lit("1605D")}, "selector": {"metadata": f"{ent}.{meas}"}}]
    vco = tb["visual"]["visualContainerObjects"]
    vco["border"][0]["properties"]["show"] = lit("false")
    vco["background"][0]["properties"]["color"] = {"solid": {"color": lit(f"'{BG}'")}}
    tb.pop("filterConfig", None)
    files[P + pid + f"/visuals/{tb['name']}/visual.json"] = json.dumps(tb, ensure_ascii=False).encode()
    # Encabezado
    tx = {"$schema": "https://developer.microsoft.com/json-schemas/fabric/item/report/definition/visualContainer/2.13.0/schema.json",
          "name": vid(pid, "titulo"), "position": {"x": 20, "y": 14, "z": 500, "height": 50, "width": 720, "tabOrder": 500},
          "visual": {"visualType": "textbox", "objects": {"general": [{"properties": {"paragraphs": [{"textRuns": [
              {"value": title.upper(), "textStyle": {"fontSize": "16pt", "fontWeight": "bold", "color": INK}},
              {"value": "  ·  pantalla de proceso", "textStyle": {"fontSize": "11pt", "color": "#9AA6B4"}}]}]}}]},
              "visualContainerObjects": {"background": [{"properties": {"show": lit("false")}}]}, "drillFilterOtherVisuals": True}}
    files[P + pid + f"/visuals/{tx['name']}/visual.json"] = json.dumps(tx, ensure_ascii=False).encode()
    # Segmentadores sincronizados (Fecha y Fase), columna izquierda
    for sl, y, h, tag in [(fecha_slicer, 80, 170, "fecha"), (fase_slicer, 266, 95, "fase")]:
        c = copy.deepcopy(sl)
        c["name"] = vid(pid, tag)
        c["position"] = {"x": 20, "y": y, "z": 2000 + y, "height": h, "width": 260, "tabOrder": 2000 + y}
        c["visual"]["objects"].pop("general", None)
        d = c["visual"]["objects"].get("data", [{}])[0].get("properties", {})
        d.pop("startDate", None); d.pop("endDate", None)
        remap(c, [])
        files[P + pid + f"/visuals/{c['name']}/visual.json"] = json.dumps(c, ensure_ascii=False).encode()
for pid, title, ent, meas in SCADA:
    navs = [("Crudo", "gx01crudo00000000001"), ("Agua", "gx02agua000000000001"), ("Retrolavados", "gx03retrolavados0001"),
            ("Inventarios", "gx04stockinventario1"), ("Tanqueos", "gx05tanqueos00000001")] + [(t.split("· ")[1].split(" ")[0] + " SCADA", p) for p, t, _, _ in SCADA]
    for i, (txt, target) in enumerate(navs[:5] + [("Siguiente SCADA", SCADA[(SCADA.index((pid, title, ent, meas)) + 1) % 4][0])]):
        v = {"$schema": sections.SCHEMA_V, "name": vid(pid, "nav" + str(i)),
             "position": {"x": 760 + i * 190, "y": 16, "z": 3000 + i, "height": 40, "width": 180, "tabOrder": 3000 + i},
             "visual": sections.button(txt, target, False)}
        files[P + pid + f"/visuals/{v['name']}/visual.json"] = json.dumps(v, ensure_ascii=False).encode()
new_sections = sections.build(files, {"fecha": fecha_slicer, "fase": fase_slicer})
scada_ids = [p[0] for p in SCADA]
pages_json["pageOrder"] = new_sections + scada_ids + [p for p in pages_json["pageOrder"] if p not in scada_ids + new_sections]
pages_json["activePageName"] = new_sections[0]
files[P + "pages.json"] = json.dumps(pages_json, ensure_ascii=False).encode()

# --- Content types sin SecurityBindings (Desktop lo regenera; se elimina al modificar el informe)
ct = files["[Content_Types].xml"].decode("utf-8-sig")
ct = ct.replace('<Override PartName="/SecurityBindings" ContentType="" />', "")
files["[Content_Types].xml"] = ("﻿" + ct).encode("utf-8")

new_names = [n for n in files if n not in order]
with zipfile.ZipFile(OUT, "w", zipfile.ZIP_DEFLATED) as z:
    for n in order + new_names:
        if n == "SecurityBindings":
            continue
        z.writestr(n, files[n])
print("remapeos:", stats)
print("entradas nuevas:", len(new_names))
