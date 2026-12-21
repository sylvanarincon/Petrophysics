"""Páginas gerenciales con gráficas nativas de Power BI (no necesitan medidas nuevas).
Se llama desde build_pbix.py con el diccionario de archivos del .pbix ya recoloreado."""
import json, os, copy, hashlib, csv

BG, PANEL, LINE, INK, DIM, RED = "#F4F4F4", "#FFFFFF", "#D1D3D4", "#231F20", "#6D6E71", "#CC0000"
PAL = ["#CC0000", "#231F20", "#A7A9AC", "#F2A900", "#7F0000", "#6D6E71", "#E06666", "#3C3C3C", "#B5B7BA", "#8C6D1F", "#F28B82", "#D1D3D4"]
SCHEMA_V = "https://developer.microsoft.com/json-schemas/fabric/item/report/definition/visualContainer/2.13.0/schema.json"
P = "Report/definition/pages/"

MEAS_TABLE = {}


def load_measures(path):
    with open(path, newline="", encoding="utf-8") as f:
        for r in csv.DictReader(f):
            MEAS_TABLE[r["Name"]] = r["TableName"]


def lit(v):
    return {"expr": {"Literal": {"Value": v}}}


def s(v):
    return lit("'" + v.replace("'", "''") + "'")


def solid(c):
    return {"solid": {"color": lit(f"'{c}'")}}


def M(name):
    return {"Measure": {"Expression": {"SourceRef": {"Entity": MEAS_TABLE[name]}}, "Property": name}}


def C(ent, col):
    return {"Column": {"Expression": {"SourceRef": {"Entity": ent}}, "Property": col}}


def ref(field):
    if "Aggregation" in field:
        a = field["Aggregation"]; c = a["Expression"]["Column"]
        fn = {0: "Sum", 1: "Avg", 3: "Min", 4: "Max", 5: "Count", 6: "Median"}[a["Function"]]
        return f'{fn}({c["Expression"]["SourceRef"]["Entity"]}.{c["Property"]})'
    k = "Measure" if "Measure" in field else "Column"
    return f'{field[k]["Expression"]["SourceRef"]["Entity"]}.{field[k]["Property"]}'


def proj(field, display=None, active=False):
    p = {"field": field, "queryRef": ref(field), "nativeQueryRef": display or ref(field).split(".")[-1]}
    if display:
        p["displayName"] = display
    if active:
        p["active"] = True
    return p


def vid(*k):
    return hashlib.md5("|".join(k).encode()).hexdigest()[:20]


def container(title, show_title=True):
    o = {"border": [{"properties": {"show": lit("true"), "color": solid(LINE), "radius": lit("8D")}}],
         "background": [{"properties": {"show": lit("true"), "color": solid(PANEL), "transparency": lit("0D")}}],
         "title": [{"properties": {"show": lit("true" if (show_title and title) else "false"), "text": s(title), "fontSize": lit("13D"),
                                   "bold": lit("true"), "fontColor": solid(INK)}}]}
    return o


class Page:
    def __init__(self, files, pid, display):
        self.files, self.pid, self.display, self.z = files, pid, display, 1000

    def add(self, vis, x, y, w, h, key, filt=None):
        self.z += 100
        v = {"$schema": SCHEMA_V, "name": vid(self.pid, key),
             "position": {"x": x, "y": y, "z": self.z, "height": h, "width": w, "tabOrder": self.z}, "visual": vis}
        if filt:
            v["filterConfig"] = filt
        self.files[P + f"{self.pid}/visuals/{v['name']}/visual.json"] = json.dumps(v, ensure_ascii=False).encode()
        return v["name"]

    def save(self, interactions=None, height=1080, bg_image=None):
        page = {"$schema": "https://developer.microsoft.com/json-schemas/fabric/item/report/definition/page/2.1.0/schema.json",
                "name": self.pid, "displayName": self.display, "displayOption": "FitToPage" if height == 1080 else "FitToWidth",
                "height": height, "width": 1920,
                "objects": {"background": [{"properties": {"color": solid(BG), "transparency": lit("0D")}}]}}
        if bg_image:
            page["objects"]["background"][0]["properties"].update(bg_image)
        if interactions:
            page["visualInteractions"] = [{"source": a, "target": b, "type": "NoFilter"} for a, b in interactions]
        self.files[P + f"{self.pid}/page.json"] = json.dumps(page, ensure_ascii=False).encode()


def axes(log=False, labels=True, legend=True):
    o = {"categoryAxis": [{"properties": {"fontSize": lit("11D"), "showAxisTitle": lit("false")}}],
         "valueAxis": [{"properties": {"fontSize": lit("11D"), "showAxisTitle": lit("false"), "gridlineShow": lit("true")}}],
         "legend": [{"properties": {"show": lit("true" if legend else "false"), "position": lit("'Top'"), "fontSize": lit("11D")}}]}
    if log:
        o["valueAxis"][0]["properties"]["axisScale"] = lit("'log'")
    if labels:
        o["labels"] = [{"properties": {"show": lit("true"), "fontSize": lit("10D")}}]
    return o


def series_colors(fields, start=0):
    return [{"properties": {"fill": solid(PAL[(start + i) % len(PAL)])}, "selector": {"metadata": ref(f)}} for i, f in enumerate(fields)]


SERIES_DATA = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "data")


def series_value_colors(col, start=0):
    """Color fijo (paleta Halliburton) para cada valor de la serie: no depende del tema."""
    c = col["Column"]; ent = c["Expression"]["SourceRef"]["Entity"]; prop = c["Property"]
    try:
        import pandas as pd
        vals = sorted(pd.read_csv(os.path.join(SERIES_DATA, ent + ".csv"))[prop].dropna().astype(str).unique().tolist())
    except Exception:
        vals = []
    out = [{"properties": {"fill": solid(PAL[start % len(PAL)])}}]
    for i, v in enumerate(vals[:40]):
        out.append({"properties": {"fill": solid(PAL[(start + i) % len(PAL)])},
                    "selector": {"data": [{"scopeId": {"Comparison": {"ComparisonKind": 0, "Left": col,
                                                                      "Right": {"Literal": {"Value": "'" + v.replace("'", "''") + "'"}}}}}]}})
    return out


def chart(vtype, title, cat, ys, y2=None, series=None, log=False, labels=True, legend=True, colors=0, sort=None, extra=None):
    qs = {"Category": {"projections": [proj(cat[0], cat[1], True)]},
          "Y": {"projections": [proj(f, d) for f, d in ys]}}
    if y2:
        qs["Y2"] = {"projections": [proj(f, d) for f, d in y2]}
    if series:
        qs["Series"] = {"projections": [proj(series[0], series[1])]}
    objs = axes(log, labels, legend)
    if not series:
        flds = [f for f, _ in ys] + [f for f, _ in (y2 or [])]
        objs["dataPoint"] = [{"properties": {"fill": solid(PAL[colors % len(PAL)])}}] + series_colors(flds, colors)
    else:
        objs["dataPoint"] = series_value_colors(series[0], colors)
    if vtype in ("lineChart", "lineClusteredColumnComboChart"):
        objs["lineStyles"] = [{"properties": {"strokeWidth": lit("3D"), "showMarker": lit("true")}}]
    if extra:
        objs.update(extra)
    q = {"queryState": qs}
    if sort:
        q["sortDefinition"] = {"sort": [{"field": sort[0], "direction": sort[1]}]}
    return {"visualType": vtype, "query": q, "objects": objs, "visualContainerObjects": container(title), "drillFilterOtherVisuals": True}


def gradient(field, lo, mid, hi, colors=("#CC0000", "#F2A900", "#2E8540")):
    return [{"properties": {"fill": {"solid": {"color": {"expr": {"FillRule": {"Input": field, "FillRule": {"linearGradient3": {
        "min": {"color": {"Literal": {"Value": f"'{colors[0]}'"}}, "value": {"Literal": {"Value": f"{lo}D"}}},
        "mid": {"color": {"Literal": {"Value": f"'{colors[1]}'"}}, "value": {"Literal": {"Value": f"{mid}D"}}},
        "max": {"color": {"Literal": {"Value": f"'{colors[2]}'"}}, "value": {"Literal": {"Value": f"{hi}D"}}},
        "nullColoringStrategy": {"strategy": {"Literal": {"Value": "'noColor'"}}}}}}}}}}},
        "selector": {"data": [{"dataViewWildcard": {"matchingOption": 1}}], "metadata": ref(field)}}]


def refline(value, label, color="#CC0000"):
    return {"y1AxisReferenceLine": [{"properties": {"show": lit("true"), "displayName": s(label), "value": lit(f"{value}D"),
                                                    "lineColor": solid(color), "style": lit("'dashed'"), "transparency": lit("0D")},
                                     "selector": {"id": "1"}}]}


ICONS = {"barrel": "barrel7624251434939235.png", "droplet": "droplet20719293212747025.svg", "droplets": "droplets8299966206047582.svg",
         "flask": "flask-round7235289940503434.svg", "tube": "test-tube-diagonal3493289865219392.svg", "clock": "clock17041762765028967.svg",
         "funnel": "funnel1798206448763876.svg", "container": "container2962327515046713.svg", "rotate": "rotate-ccw12497795518476484.svg",
         "check": "circle-check-big9382220397510588.svg", "gas": "gas-station5628131815768572.png", "waves": "waves-horizontal2953712021794316.svg",
         "trend": "trending-up-down7999506146818306.svg", "calendar": "calendar2241020685668722.svg", "thermo": "thermometer5684346013447872.svg"}


def card(measure, label, icon):
    f = M(measure)
    return {"visualType": "cardVisual", "query": {"queryState": {"Data": {"projections": [proj(f, label)]}}},
            "objects": {"layout": [{"properties": {"contentOrder": lit("'image_callout_referenceLabel'"), "calloutSize": lit("62D")}}],
                        "divider": [{"properties": {"show": lit("false")}, "selector": {"id": "default"}}],
                        "cardImage": [{"properties": {"show": lit("true"), "image": {"image": {
                            "name": s(icon), "url": {"expr": {"ResourcePackageItem": {"PackageName": "RegisteredResources", "PackageType": 1, "ItemName": ICONS[icon]}}},
                            "scaling": lit("'Fit'")}}}, "selector": {"id": "default"}}]},
            "visualContainerObjects": container(label, False), "drillFilterOtherVisuals": True}


def textbox(title, sub):
    return {"visualType": "textbox", "objects": {"general": [{"properties": {"paragraphs": [
        {"textRuns": [{"value": title, "textStyle": {"fontSize": "24pt", "fontWeight": "bold", "color": INK}}]},
        {"textRuns": [{"value": sub, "textStyle": {"fontSize": "12pt", "color": DIM}}]}]}}]},
        "visualContainerObjects": {"background": [{"properties": {"show": lit("false")}}], "border": [{"properties": {"show": lit("false")}}]},
        "drillFilterOtherVisuals": True}


def button(text, target, active, size=12):
    return {"visualType": "actionButton",
            "objects": {"icon": [{"properties": {"shapeType": lit("'blank'")}, "selector": {"id": "default"}}],
                        "outline": [{"properties": {"show": lit("false")}, "selector": {"id": "default"}}],
                        "fill": [{"properties": {"show": lit("true"), "fillColor": solid(RED if active else PANEL), "transparency": lit("0D")}, "selector": {"id": "default"}},
                                 {"properties": {"fillColor": solid("#7F0000")}, "selector": {"id": "hover"}}],
                        "text": [{"properties": {"show": lit("true"), "text": s(text), "fontColor": solid("#FFFFFF" if active else INK), "fontSize": lit(f"{size}D"), "bold": lit("true")}, "selector": {"id": "default"}},
                                 {"properties": {"fontColor": solid("#FFFFFF")}, "selector": {"id": "hover"}}]},
            "visualContainerObjects": {"visualLink": [{"properties": {"show": lit("true"), "type": lit("'PageNavigation'"), "navigationSection": s(target)}}],
                                       "border": [{"properties": {"show": lit("true"), "color": solid(LINE), "radius": lit("6D")}}]},
            "drillFilterOtherVisuals": True}


def navlabel(text, active, size=12):
    """Etiqueta visible del botón (cuadro de texto): rojo Halliburton si es la página actual."""
    return {"visualType": "textbox", "objects": {"general": [{"properties": {"paragraphs": [
        {"textRuns": [{"value": text, "textStyle": {"fontSize": f"{size}pt", "fontWeight": "bold", "color": "#FFFFFF" if active else INK}}],
         "horizontalTextAlignment": "center"}]}}]},
        "visualContainerObjects": {"background": [{"properties": {"show": lit("true"), "color": solid(RED if active else PANEL), "transparency": lit("0D")}}],
                                   "border": [{"properties": {"show": lit("true"), "color": solid(RED if active else LINE), "radius": lit("6D")}}],
                                   "padding": [{"properties": {"top": lit("6D"), "bottom": lit("0D"), "left": lit("2D"), "right": lit("2D")}}]},
        "drillFilterOtherVisuals": True}


def navbutton(target):
    """Botón transparente encima de la etiqueta: solo navega (relleno 100 % transparente en todos los estados)."""
    clear = lambda st, tr: {"properties": {"show": lit("true"), "fillColor": solid("#FFFFFF"), "transparency": lit(f"{tr}D")}, "selector": {"id": st}}
    return {"visualType": "actionButton",
            "objects": {"icon": [{"properties": {"shapeType": lit("'blank'"), "show": lit("false")}, "selector": {"id": "default"}}],
                        "outline": [{"properties": {"show": lit("false")}, "selector": {"id": "default"}}],
                        "text": [{"properties": {"show": lit("false")}, "selector": {"id": "default"}}],
                        "fill": [clear("default", 100), clear("hover", 85), clear("press", 70), clear("selected", 100), clear("disabled", 100)]},
            "visualContainerObjects": {"visualLink": [{"properties": {"show": lit("true"), "type": lit("'PageNavigation'"), "navigationSection": s(target)}}],
                                       "background": [{"properties": {"show": lit("false")}}], "border": [{"properties": {"show": lit("false")}}],
                                       "dropShadow": [{"properties": {"show": lit("false")}}]},
            "drillFilterOtherVisuals": True}


def clone(files, page, vname, mapping=None, title=None):
    v = json.loads(files[P + f"{page}/visuals/{vname}/visual.json"])
    vis = v["visual"]
    if mapping:
        txt = json.dumps(vis, ensure_ascii=False)
        for a, b in mapping:
            txt = txt.replace(a, b)
        vis = json.loads(txt)
    vis["visualContainerObjects"] = {**vis.get("visualContainerObjects", {}), **{k: v for k, v in container(title or "").items() if k != "title"}}
    if title:
        vis["visualContainerObjects"]["title"] = container(title)["title"]
    return vis


def find(files, page, pred):
    for k, b in files.items():
        if k.startswith(P + page + "/visuals/") and k.endswith("visual.json"):
            v = json.loads(b)
            if pred(v["visual"], json.dumps(v, ensure_ascii=False)):
                return k.split("/")[-2]
    raise KeyError(page)


SECTIONS = [("gx01crudo00000000001", "1 · Crudo"), ("gx02agua000000000001", "2 · Agua"), ("gx03retrolavados0001", "3 · Retrolavados"),
            ("gx04stockinventario1", "4 · Stock de inventarios"), ("gx05tanqueos00000001", "5 · Tanqueos"),
            ("gx06perfiles00000001", "6 · Perfiles y mapa de calor")]
NAV = [("Crudo", "gx01crudo00000000001"), ("Agua", "gx02agua000000000001"), ("Retrolavados", "gx03retrolavados0001"),
       ("Inventarios", "gx04stockinventario1"), ("Tanqueos", "gx05tanqueos00000001"), ("Perfiles", "gx06perfiles00000001"),
       ("SCADA planta", "sc00scadaplanta00001")]


SYNC = {"Calendario.Fecha": "SlFecha", "Calendario.Fase": "SlFase", "Hora_Dia.Etiqueta": "SlHora"}


def hour_filter(salt):
    """Solo se listan las horas que tienen lecturas en las fechas elegidas (horas «como se reporta»)."""
    return {"filters": [{"name": "fh" + vid(salt, "hora")[:12], "field": M("Lecturas en la hora"), "type": "Advanced",
                         "filter": {"Version": 2, "From": [{"Name": "m", "Entity": MEAS_TABLE.get("Lecturas en la hora", "Dim_Equipo"), "Type": 0}],
                                    "Where": [{"Condition": {"Comparison": {"ComparisonKind": 1, "Left": {"Measure": {"Expression": {"SourceRef": {"Source": "m"}},
                                                                                                                        "Property": "Lecturas en la hora"}},
                                                                            "Right": {"Literal": {"Value": "0L"}}}}}]}}]}


def header_slicer(pg, files, tpl, key, x, y, w, h, field=None, text=None):
    """Selector del encabezado: mismo grupo de sincronización en todas las hojas y sin selección guardada."""
    c = copy.deepcopy(tpl)
    pg.z += 100
    c["name"] = vid(pg.pid, key)
    c["position"] = {"x": x, "y": y, "z": pg.z, "height": h, "width": w, "tabOrder": pg.z}
    o = c["visual"]["objects"]
    o.pop("general", None)
    d = o.get("data", [{}])[0].get("properties", {})
    d.pop("startDate", None); d.pop("endDate", None)
    if field:
        ent, col = field
        c["visual"]["query"] = {"queryState": {"Values": {"projections": [proj(C(ent, col), col, True)]}}}
        o["header"][0]["properties"]["text"] = s(text)
        o["selection"] = [{"properties": {"singleSelect": lit("false"), "selectAllCheckboxEnabled": lit("true")}}]
        c["filterConfig"] = hour_filter(pg.pid)
    ref_ = c["visual"]["query"]["queryState"]["Values"]["projections"][0]["queryRef"]
    c["visual"]["syncGroup"] = {"groupName": SYNC[ref_], "fieldChanges": True, "filterChanges": True}
    files[P + f"{pg.pid}/visuals/{c['name']}/visual.json"] = json.dumps(c, ensure_ascii=False).encode()
    return c["name"]


def header(pg, files, title, sub, slicers):
    pg.add(textbox(title, sub), 20, 6, 860, 86, "titulo")
    step = 1880 // len(NAV)
    for i, (txt, target) in enumerate(NAV):
        x = 20 + i * step
        pg.add(navlabel(txt, target == pg.pid, 11 if len(NAV) > 10 else 12), x, 100, step - 6, 40, "navl" + str(i))
        pg.add(navbutton(target), x, 100, step - 6, 40, "nav" + str(i))
    return [header_slicer(pg, files, slicers["fecha"], "sfecha", 896, 10, 520, 82),
            header_slicer(pg, files, slicers["fase"], "shora", 1428, 10, 236, 82, ("Hora_Dia", "Etiqueta"), "Hora del reporte"),
            header_slicer(pg, files, slicers["fase"], "sfase", 1676, 10, 224, 82)]


def cards(pg, items, y=152, h=118):
    n = len(items); w = (1880 - (n - 1) * 12) // n
    for i, (m, lab, ic) in enumerate(items):
        pg.add(card(m, lab, ic), 20 + i * (w + 12), y, w, h, "card" + str(i))


def build(files, slicers):
    # ---------------------------------------------------------------- 1 · CRUDO
    pg = Page(files, *SECTIONS[0])
    header(pg, files, "Deshidratación de crudo", "Producción, calidad del crudo fiscalizado y dosificación de rompedor y antiespumante", slicers)
    cards(pg, [("Producción reportada BOPD", "Producción · BOPD", "barrel"), ("BSW fiscalizado %", "BSW fiscalizado · %", "droplet"),
               ("PPM rompedor global", "Rompedor global · ppm", "flask"), ("Rompedor directo GPD", "Rompedor · GPD", "tube"),
               ("Antiespumante GPD", "Antiespumante · GPD", "tube"), ("Puesta a punto h", "Puesta a punto · h", "clock")])
    g = find(files, "e2f3a4b5c6d7e8f9a0b1", lambda v, t: v["visualType"] == "gauge")
    pg.add(clone(files, "e2f3a4b5c6d7e8f9a0b1", g, title="BSW fiscalizado vs meta 0,5 %"), 20, 286, 440, 380, "gauge")
    pg.add(chart("lineChart", "BSW diario: salida de tratadores y fiscalizado (%)", (C("Calendario", "Fecha"), "Fecha"),
                 [(M("BSW salida tratadores %"), "Salida tratadores"), (M("BSW fiscalizado %"), "Fiscalizado")], labels=False,
                 extra=refline(0.5, "Meta 0,5 %")), 476, 286, 880, 380, "bswdia")
    pg.add(chart("clusteredColumnChart", "Perfil de deshidratación por etapa · BSW % (escala log)", (C("Etapas_Crudo", "Etapa"), "Etapa"),
                 [(M("BSW etapa %"), "BSW %")], log=True, legend=False, sort=(C("Etapas_Crudo", "Orden"), "Ascending"), colors=1), 1372, 286, 528, 380, "etapas")
    pg.add(chart("lineClusteredColumnComboChart", "Rompedor consumido (GPD) y ppm global vs objetivo", (C("Calendario", "Fecha"), "Fecha"),
                 [(M("Rompedor directo GPD"), "Rompedor GPD")], y2=[(M("PPM rompedor global"), "ppm real"), (M("PPM objetivo rompedor global"), "ppm objetivo")],
                 labels=False), 20, 682, 940, 378, "combo")
    pg.add(chart("clusteredBarChart", "ppm real vs objetivo por punto de inyección", (C("Dim_Sistemas", "Sistema"), "Punto"),
                 [(M("PPM real"), "ppm real"), (M("PPM objetivo promedio"), "ppm objetivo")], colors=0,
                 sort=(C("Dim_Sistemas", "Orden sistema"), "Ascending")), 976, 682, 924, 378, "ppmpunto")
    pg.save()

    # ---------------------------------------------------------------- 2 · AGUA
    pg = Page(files, *SECTIONS[1])
    header(pg, files, "Tratamiento de agua", "Caudales, remoción de aceite, cumplimiento en inyección y química por producto", slicers)
    cards(pg, [("Agua FWKO BWPD", "Agua FWKO · BWPD", "waves"), ("Agua a flotación BWPD", "A flotación · BWPD", "droplets"),
               ("Remoción O/W %", "Remoción O/W", "funnel"), ("Rompedor inverso GPD", "Rompedor inverso · GPD", "tube"),
               ("Coagulante GPD", "Coagulante · GPD", "flask"), ("Floculante GPD", "Floculante · GPD", "flask"), ("Clarificador GPD", "Clarificador · GPD", "flask")])
    A = "ag01resumenagua00001"
    for i, kw in enumerate(["Iny G&A valor", "Iny SST valor", "Iny turbidez valor"]):
        gname = find(files, A, lambda v, t, k=kw: v["visualType"] == "gauge" and k in t)
        vis = clone(files, A, gname)
        vis["visualContainerObjects"]["title"] = json.loads(files[P + f"{A}/visuals/{gname}/visual.json"])["visual"]["visualContainerObjects"]["title"]
        vis["visualContainerObjects"]["title"][0]["properties"]["fontColor"] = solid(INK)
        pg.add(vis, 20 + i * 312, 286, 300, 380, "gauge" + str(i))
    ow = find(files, A, lambda v, t: v["visualType"] == "clusteredColumnChart")
    vis = clone(files, A, ow, title="Remoción de aceite por etapa · O/W ppm (escala log)")
    vis.setdefault("objects", {}).setdefault("valueAxis", [{"properties": {}}])[0]["properties"]["axisScale"] = lit("'log'")
    vis["objects"]["labels"] = [{"properties": {"show": lit("true"), "fontSize": lit("10D")}}]
    vis["objects"]["dataPoint"] = [{"properties": {"fill": solid(PAL[0])}}]
    pg.add(vis, 960, 286, 940, 380, "ow")
    pg.add(chart("lineChart", "Calidad diaria: O/W salida FWKO y trenes (ppm) y NTU de filtros", (C("Calendario", "Fecha"), "Fecha"),
                 [(M("O/W salida FWKO ppm"), "O/W salida FWKO"), (M("O/W salida trenes ppm"), "O/W salida trenes"), (M("NTU salida filtros"), "NTU filtros")],
                 labels=False), 20, 682, 940, 378, "calidad")
    pg.add(chart("clusteredColumnChart", "Química real vs requerida por producto (GPD)", (C("Dim_Sistemas_Agua", "Producto corto"), "Producto"),
                 [(M("Consumo químico GPD (agua)"), "Real"), (M("Consumo requerido GPD (agua)"), "Requerida")], colors=1), 976, 682, 924, 378, "quimica")
    pg.save()

    # ---------------------------------------------------------------- 3 · RETROLAVADOS
    pg = Page(files, *SECTIONS[2])
    header(pg, files, "Retrolavados de filtros", "Frecuencia, recuperación de presión diferencial y química de remojo por tren y filtro", slicers)
    cards(pg, [("N° retrolavados", "Retrolavados", "rotate"), ("Recuperación ΔP %", "Recuperación ΔP", "check"),
               ("Carrera entre retrolavados h", "Carrera entre retros · h", "clock"), ("ΔP recuperado promedio psi", "ΔP recuperado · psi", "trend"),
               ("Química por retrolavado gal", "Química por retro · gal", "flask"), ("Remojo promedio min", "Remojo · min", "clock")])
    pg.add(chart("lineChart", "ΔP promedio antes y después del retrolavado vs setpoint (psi)", (C("Calendario", "Fecha"), "Fecha"),
                 [(M("ΔP antes promedio psi"), "ΔP antes"), (M("ΔP después promedio psi"), "ΔP después"), (M("Setpoint (línea)"), "Setpoint"),
                  (M("Lecho limpio (línea)"), "Lecho limpio")], labels=False, colors=1), 20, 286, 1240, 380, "dp")
    pg.add(chart("clusteredColumnChart", "Retrolavados por día", (C("Calendario", "Fecha"), "Fecha"), [(M("N° retrolavados"), "Retrolavados")],
                 legend=False), 1276, 286, 624, 380, "pordia")
    pg.add(chart("clusteredBarChart", "Recuperación de ΔP por filtro (rojo < 75 %, verde ≥ 85 %)", (C("Retrolavados", "Filtro"), "Filtro"),
                 [(M("Recuperación ΔP %"), "Recuperación")], legend=False, sort=(M("Recuperación ΔP %"), "Ascending"),
                 extra={"dataPoint": gradient(M("Recuperación ΔP %"), 0.75, 0.85, 0.95)}), 20, 682, 620, 378, "recfiltro")
    pg.add(chart("clusteredColumnChart", "ΔP antes vs después por tren (psi)", (C("Retrolavados", "Tren"), "Tren"),
                 [(M("ΔP antes promedio psi"), "Antes"), (M("ΔP después promedio psi"), "Después")], colors=1,
                 sort=(C("Retrolavados", "Tren"), "Ascending")), 656, 682, 620, 378, "dptren")
    pg.add(chart("clusteredColumnChart", "Carrera entre retrolavados (h) y química por retro (gal) por tren", (C("Retrolavados", "Tren"), "Tren"),
                 [(M("Carrera entre retrolavados h"), "Carrera h")], y2=None, colors=0, sort=(C("Retrolavados", "Tren"), "Ascending")), 1292, 682, 608, 186, "carrera")
    pg.add(chart("clusteredColumnChart", "", (C("Retrolavados", "Tren"), "Tren"), [(M("Química por retrolavado gal"), "Química gal")], colors=4,
                 sort=(C("Retrolavados", "Tren"), "Ascending")), 1292, 874, 608, 186, "quimretro")
    pg.save()

    # ---------------------------------------------------------------- 4 · STOCK DE INVENTARIOS
    pg = Page(files, *SECTIONS[3])
    header(pg, files, "Stock de inventarios de química", "Galones en piso y en bodega, y días de autonomía por punto de inyección", slicers)
    cards(pg, [("Piso rompedor gal", "Piso rompedor · gal", "container"), ("Bodega rompedor gal", "Bodega rompedor · gal", "barrel"),
               ("Piso antiespumante gal", "Piso antiespumante · gal", "container"), ("Bodega antiespumante gal", "Bodega antiespumante · gal", "barrel"),
               ("Menor días de stock piso", "Menor stock en piso · días", "calendar"), ("Puntos en alerta", "Puntos en alerta · crudo", "funnel"),
               ("Puntos en alerta (agua)", "Puntos en alerta · agua", "funnel")])
    pg.add(chart("clusteredBarChart", "Días de stock en piso · crudo (rojo ≤ 2 d, ámbar ≤ 5 d)", (C("Dim_Puntos", "Punto"), "Punto"),
                 [(M("Días de stock piso exacto"), "Días")], legend=False, sort=(M("Días de stock piso exacto"), "Ascending"),
                 extra={"dataPoint": gradient(M("Días de stock piso exacto"), 2, 5, 10)}), 20, 286, 760, 470, "diascrudo")
    pg.add(chart("clusteredBarChart", "Días de stock en piso · agua", (C("Dim_Puntos_Agua", "Punto"), "Punto"),
                 [(M("Días de stock piso exacto (agua)"), "Días")], legend=False, sort=(M("Días de stock piso exacto (agua)"), "Ascending"),
                 extra={"dataPoint": gradient(M("Días de stock piso exacto (agua)"), 2, 5, 10)}), 796, 286, 1104, 470, "diasagua")
    pg.add(chart("clusteredColumnChart", "Bodega · crudo (gal)", (C("Dim_Puntos", "Producto"), "Producto"), [(M("Existencias bodega gal"), "Bodega gal")],
                 legend=False, colors=2), 20, 772, 460, 288, "bodcrudo")
    pg.add(chart("clusteredColumnChart", "Bodega · agua (gal)", (C("Dim_Puntos_Agua", "Producto"), "Producto"), [(M("Existencias bodega gal (agua)"), "Bodega gal")],
                 legend=False, colors=4), 496, 772, 700, 288, "bodagua")
    pg.add(chart("lineChart", "Evolución del inventario en piso por producto · crudo (gal)", (C("Calendario", "Fecha"), "Fecha"),
                 [(M("Existencias piso gal"), "Piso gal")], series=(C("Dim_Puntos", "Producto"), "Producto"), labels=False), 1212, 772, 688, 288, "evol")
    pg.save()

    # ---------------------------------------------------------------- 5 · TANQUEOS
    pg = Page(files, *SECTIONS[4])
    header(pg, files, "Tanqueos de puntos de aplicación", "Galones tanqueados por semana y programa de tanqueo por punto (crudo y agua)", slicers)
    cards(pg, [("Galones tanqueados", "Tanqueado crudo · gal", "gas"), ("Galones tanqueados (agua)", "Tanqueado agua · gal", "gas"),
               ("Tanqueado mes gal", "Tanqueado del mes · crudo", "calendar"), ("Tanqueado mes gal (agua)", "Tanqueado del mes · agua", "calendar"),
               ("Puntos en alerta", "Por tanquear · crudo", "funnel"), ("Puntos en alerta (agua)", "Por tanquear · agua", "funnel")])
    INV = "f2a3b4c5d6e7f8a9b0c1"
    wk = find(files, INV, lambda v, t: v["visualType"] == "clusteredColumnChart" and "Galones tanqueados" in t)
    vis = clone(files, INV, wk, title="Galones tanqueados por semana · crudo")
    vis["objects"].pop("dataPoint", None)
    pg.add(vis, 20, 286, 940, 380, "semcrudo")
    AG = [('"Entity": "Dim_Puntos"', '"Entity": "Dim_Puntos_Agua"'), ("Dim_Puntos.", "Dim_Puntos_Agua."),
          ('"Entity": "Registro_Diario"', '"Entity": "Registro_Diario_Agua"'), ("Registro_Diario.", "Registro_Diario_Agua.")]
    vis = clone(files, INV, wk, mapping=AG + [('"Property": "Galones tanqueados"', '"Property": "Galones tanqueados (agua)"'),
                                              ("Registro_Diario_Agua.Galones tanqueados", "Registro_Diario_Agua.Galones tanqueados (agua)")],
                title="Galones tanqueados por semana · agua")
    vis["objects"].pop("dataPoint", None)
    pg.add(vis, 976, 286, 924, 380, "semagua")
    tb = find(files, INV, lambda v, t: v["visualType"] == "tableEx" and "Día próximo tanqueo" in t and "Dim_Puntos" in t and '"Punto"' in t)
    vis = clone(files, INV, tb, title="Programa de tanqueo · crudo (ordenado por días de stock)")
    pg.add(vis, 20, 682, 940, 378, "progcrudo")
    MEAS_AG = ["Existencias piso gal", "Dosis programada GPD", "Días de stock piso", "Consumo real GPD", "Estado piso", "Día próximo tanqueo", "Color estado piso"]
    mp = list(AG)
    for m in MEAS_AG:
        mp += [(f'"Property": "{m}"', f'"Property": "{m} (agua)"'), (f'Registro_Diario_Agua.{m}"', f'Registro_Diario_Agua.{m} (agua)"')]
    vis = clone(files, INV, tb, mapping=mp, title="Programa de tanqueo · agua (ordenado por días de stock)")
    pg.add(vis, 976, 682, 924, 378, "progagua")
    pg.save()

    # ---------------------------------------------------------------- 6 · PERFILES Y MAPA DE CALOR
    pg = Page(files, *SECTIONS[5])
    header(pg, files, "Perfiles de tanques y mapa de calor de BSW", "Interfases, BSW tope/medio/fondo, drenajes, perfil de los skim y BSW por punto del tren", slicers)
    cards(pg, [("BSW Tope", "BSW tope · %", "droplet"), ("BSW Medio", "BSW medio · %", "droplet"), ("BSW Fondo", "BSW fondo · %", "droplet"),
               ("Colchon Agua ft", "Colchón de agua · ft", "waves"), ("Emulsion Tanque in", "Emulsión en tanque · in", "funnel"),
               ("Nata Total in", "Nata en skim · in", "container"), ("Tiempo residencia skim h", "Residencia skim · h", "clock")])
    tanques = ["TK CABEZA 1", "TK-103", "TK-203", "TK-303"]
    filt = {"filters": [{"name": "ftanques", "field": C("Tanque", "Tanque"), "type": "Categorical", "filter": {"Version": 2,
            "From": [{"Name": "t", "Entity": "Tanque", "Type": 0}], "Where": [{"Condition": {"In": {"Expressions": [
                {"Column": {"Expression": {"SourceRef": {"Source": "t"}}, "Property": "Tanque"}}], "Values": [[{"Literal": {"Value": f"'{x}'"}}] for x in tanques]}}}]}}]}
    v = chart("clusteredColumnChart", "BSW por nivel de muestreo (%) · TK cabeza 1 y almacenamiento", (C("Tanque", "Tanque"), "Tanque"),
              [(M("BSW Tope"), "Tope"), (M("BSW Medio"), "Medio"), (M("BSW Fondo"), "Fondo")], colors=1, extra=refline(0.5, "Límite 0,5 %"))
    pg.add(v, 20, 286, 600, 380, "bswnivel")
    pg.files[P + f"{pg.pid}/visuals/{vid(pg.pid, 'bswnivel')}/visual.json"] = json.dumps(
        {**json.loads(pg.files[P + f"{pg.pid}/visuals/{vid(pg.pid, 'bswnivel')}/visual.json"]), "filterConfig": filt}, ensure_ascii=False).encode()
    PF = "pf01perfilescrudo001"
    for i, tk in enumerate(tanques):
        tv = find(files, PF, lambda vv, tt, k=tk: "SVG tanque crudo" in tt and f"'{k}'" in tt)
        raw = json.loads(files[P + f"{PF}/visuals/{tv}/visual.json"])
        vis = raw["visual"]
        vis["visualContainerObjects"]["title"] = container(f"{tk} · interfases")["title"]
        pg.z += 100
        nv = {"$schema": raw["$schema"], "name": vid(pg.pid, "svg" + tk), "position": {"x": 636 + i * 318, "y": 286, "z": pg.z, "height": 380, "width": 306, "tabOrder": pg.z},
              "visual": vis}
        if raw.get("filterConfig"):
            nv["filterConfig"] = raw["filterConfig"]
        pg.files[P + f"{pg.pid}/visuals/{nv['name']}/visual.json"] = json.dumps(nv, ensure_ascii=False).encode()
    hm = find(files, "b4c5d6e7f8a9b0c1d2e3", lambda vv, tt: vv["visualType"] == "pivotTable" and "Valor rebose" in tt)
    vis = clone(files, "b4c5d6e7f8a9b0c1d2e3", hm, title="Mapa de calor del BSW por punto y día (%) · verde ≤ 1, ámbar 6, rojo ≥ 25")
    bsw = M("BSW rebose %")
    vis["query"] = {"queryState": {"Rows": {"projections": [proj(C("Reboses", "Equipo"), "Punto", True)]},
                                   "Columns": {"projections": [proj(C("Calendario", "Fecha"), "Fecha", True)]},
                                   "Values": {"projections": [proj(bsw, "BSW %")]}}}
    vis["objects"]["values"] = [{"properties": {"fontSize": lit("10D")}},
        {"properties": {"backColor": {"solid": {"color": {"expr": {"FillRule": {"Input": bsw, "FillRule": {"linearGradient3": {
            "min": {"color": {"Literal": {"Value": "'#2E8540'"}}, "value": {"Literal": {"Value": "1D"}}},
            "mid": {"color": {"Literal": {"Value": "'#F2A900'"}}, "value": {"Literal": {"Value": "6D"}}},
            "max": {"color": {"Literal": {"Value": "'#CC0000'"}}, "value": {"Literal": {"Value": "25D"}}},
            "nullColoringStrategy": {"strategy": {"Literal": {"Value": "'noColor'"}}}}}}}}}},
          "fontColor": solid("#FFFFFF")}, "selector": {"data": [{"dataViewWildcard": {"matchingOption": 1}}], "metadata": ref(bsw)}}]
    vis["objects"].pop("columnWidth", None)
    pg.add(vis, 20, 682, 1140, 378, "heatmap")
    pg.add(clone(files, "pf02tendenciasdren01", find(files, "pf02tendenciasdren01", lambda vv, tt: vv["visualType"] == "lineClusteredColumnComboChart" and "Colchon" in tt),
                 title="Colchón de agua (ft) y agua drenada acumulada (bbl)"), 1176, 682, 724, 186, "colchon")
    pg.add(clone(files, "pf03perfilesskim0001", find(files, "pf03perfilesskim0001", lambda vv, tt: vv["visualType"] == "clusteredBarChart" and "OW Skim" in tt),
                 title="Perfil vertical de O/W en skim tanks por nivel (ppm)"), 1176, 874, 724, 186, "skim")
    pg.save()
    return [p for p, _ in SECTIONS]


def sync_slicer(pg, files, tpl, key, x, y, w, h, field, text, group, single=False):
    """Selector de lista desplegable sincronizado (mismo grupo en todas las filas de selectores de la hoja y entre hojas)."""
    c = copy.deepcopy(tpl)
    pg.z += 100
    c["name"] = vid(pg.pid, key)
    c["position"] = {"x": x, "y": y, "z": pg.z, "height": h, "width": w, "tabOrder": pg.z}
    o = c["visual"]["objects"]
    o.pop("general", None)
    ent, col = field
    c["visual"]["query"] = {"queryState": {"Values": {"projections": [proj(C(ent, col), col, True)]}}}
    o["header"][0]["properties"]["text"] = s(text)
    o["selection"] = [{"properties": {"singleSelect": lit("true" if single else "false"), "selectAllCheckboxEnabled": lit("false" if single else "true")}}]
    c.pop("filterConfig", None)
    c["visual"]["syncGroup"] = {"groupName": group, "fieldChanges": True, "filterChanges": True}
    files[P + f"{pg.pid}/visuals/{c['name']}/visual.json"] = json.dumps(c, ensure_ascii=False).encode()
    return c["name"]


# Selectores de equipo, periodo y variable de las hojas de histórico (sincronizados entre sí; no tocan las páginas de detalle)
EQUIPO_SLICERS = [(("Dim_Equipo", "Tipo"), "Tipo de equipo", "SlTipoHist"), (("Dim_Equipo", "Equipo"), "Equipo / punto", "SlEquipoHist")]
LB_SLICERS = [(("Dim_Periodo", "Periodo"), "Periodo", "SlPeriodo")] + EQUIPO_SLICERS + [(("Dim_Variable", "Variable"), "Variable", "SlVariable")]


def local_slicers(pg, files, tpl, y, extra, key, h=66):
    """Fila de selectores al inicio de una sección: Fecha y Hora (mismo grupo que el encabezado) + extra [((tabla, columna), texto, grupo)].
    Así cada sección tiene a la vista sus selectores sin subir al encabezado. Devuelve la y siguiente."""
    names = [header_slicer(pg, files, tpl["fecha"], key + "f", 20, y, 470, h),
             header_slicer(pg, files, tpl["fase"], key + "h", 502, y, 220, h, ("Hora_Dia", "Etiqueta"), "Hora del reporte")]
    if extra:
        x0 = 734; w = (1900 - x0 - 12 * (len(extra) - 1)) // len(extra)
        for i, (f, text, group) in enumerate(extra):
            names.append(sync_slicer(pg, files, tpl["fase"], f"{key}x{i}", x0 + i * (w + 12), y, w, h, f, text, group))
    return y + h + 12
