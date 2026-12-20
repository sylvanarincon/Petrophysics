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
# Tema base sin azules: si Power BI no carga el tema personalizado, igual quedan colores Halliburton
import theme_hal
_hal = json.loads(open(THEME, "rb").read())
for name in order:
    if name.startswith("Report/StaticResources/SharedResources/BaseThemes/") and name.endswith(".json"):
        bt = json.loads(files[name].decode("utf-8-sig"))
        if "dataColors" in bt:
            bt["dataColors"] = _hal["dataColors"]
        txt = json.dumps(bt, ensure_ascii=False)
        def _hx(m):
            rgb = "rgb(%d,%d,%d)" % tuple(int(m.group(0)[i:i + 2], 16) for i in (1, 3, 5))
            new = theme_hal._no_blue(re.match(r".*", rgb))
            if new == rgb:
                return m.group(0)
            return "#%02X%02X%02X" % tuple(int(v) for v in re.findall(r"\d+", new))
        files[name] = re.sub(r"#[0-9A-Fa-f]{6}\b", _hx, txt).encode("utf-8")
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

# ------------------------------------------------------------ SCADA: 5 páginas con selectores y panel de análisis
import scada_native_pages as scada_pages
import pages5
import pages6
import pages7
sections.NAV = [(short, p) for p, _, short in scada_pages.SCADA_PAGES] + [(short, p) for p, _, short in pages6.PAGES] + [(short, p) for p, _, short in pages7.PAGES] + [(short, p) for p, _, short in pages2.PAGES[1:]]
scada_ids = scada_pages.build(files, {"fecha": fecha_slicer, "fase": fase_slicer})
new_sections = pages2.build(files, {"fecha": fecha_slicer, "fase": fase_slicer})
import pages3
pages3.build(files, {"fecha": fecha_slicer, "fase": fase_slicer})
import pages4
pages4.build(files)
# Las 4 hojas de línea base (pages5) se reemplazan por una sola hoja de agua y crudo (pages7); pages5 queda como librería de gráficas
lb_ids = pages7.build(files, {"fecha": fecha_slicer, "fase": fase_slicer})
h_ids = pages6.build(files, {"fecha": fecha_slicer, "fase": fase_slicer})
# Fecha, hora y fase iguales en todas las hojas: mismo grupo de sincronización y sin selección guardada
# (así todas las hojas muestran los mismos datos y cualquier fecha del histórico o de la prueba se puede elegir)
SYNC = {"Calendario.Fecha": "SlFecha", "Calendario.Fase": "SlFase", "Hora_Dia.Etiqueta": "SlHora"}
nsync = 0
for name in list(files):
    if not (name.startswith(P) and name.endswith("visual.json")):
        continue
    j = json.loads(files[name]); v = j.get("visual", {})
    if v.get("visualType") != "slicer":
        continue
    try:
        ref = v["query"]["queryState"]["Values"]["projections"][0]["queryRef"]
    except (KeyError, IndexError):
        continue
    if ref not in SYNC:
        continue
    v.get("objects", {}).pop("general", None)
    for d in v.get("objects", {}).get("data", []):
        d.get("properties", {}).pop("startDate", None); d.get("properties", {}).pop("endDate", None)
    v["syncGroup"] = {"groupName": SYNC[ref], "fieldChanges": True, "filterChanges": True}
    files[name] = json.dumps(j, ensure_ascii=False).encode()
    nsync += 1
print("selectores sincronizados:", nsync)
pages_json = json.loads(files[P + "pages.json"])
# Se eliminan las hojas originales («Crudo · Resumen» en adelante): su contenido ya está en las pantallas SCADA y en las hojas 2–10
BORRAR = ["e2f3a4b5c6d7e8f9a0b1", "d1e2f3a4b5c6d7e8f9a0", "a3b4c5d6e7f8a9b0c1d2", "b4c5d6e7f8a9b0c1d2e3", "f2a3b4c5d6e7f8a9b0c1", "a1b2c3d4e5f6a7b8c9d0",
          "pf01perfilescrudo001", "pf02tendenciasdren01", "pf03perfilesskim0001", "ag01resumenagua00001", "ag02dosificacion0001", "ag03calidadvariable1",
          "ag04multivariable001", "rt01resumenretro0001", "rt02diferencialpres1", "rt03dosiseficiencia1"]
for n in list(files):
    if any(n.startswith(P + b + "/") for b in BORRAR):
        del files[n]
order = [n for n in order if n in files]
pages_json["pageOrder"] = [p for p in pages_json["pageOrder"] if p not in BORRAR]
refs = [n for n in files if n.startswith(P) and any(b.encode() in files[n] for b in BORRAR)]
print("hojas eliminadas:", len(BORRAR), "· referencias que quedan:", refs)
nuevas = scada_ids + h_ids[:1] + lb_ids + new_sections + h_ids[1:]
pages_json["pageOrder"] = nuevas + [p for p in pages_json["pageOrder"] if p not in nuevas]
pages_json["activePageName"] = scada_ids[0]
files[P + "pages.json"] = json.dumps(pages_json, ensure_ascii=False).encode()

ct = files["[Content_Types].xml"].decode("utf-8-sig")
files["[Content_Types].xml"] = ("﻿" + ct.replace('<Override PartName="/SecurityBindings" ContentType="" />', "")).encode("utf-8")
new_names = [n for n in files if n not in order]
with zipfile.ZipFile(OUT, "w", zipfile.ZIP_DEFLATED) as z:
    for n in order + new_names:
        if n != "SecurityBindings":
            z.writestr(n, files[n])
print("cambios de color:", stats["colores"], "· entradas nuevas:", len(new_names))
