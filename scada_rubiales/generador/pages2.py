"""Páginas del informe según 'Mejoras en el pbix' (Word de la usuaria).
Todas usan medidas y columnas existentes del modelo, con líneas de KPI:
BSW fiscalizado ≤ 0,5 % · puesta a punto ≤ 12 h · vertimiento G&A ≤ 1 / SST ≤ 5 · inyección G&A ≤ 5 / SST ≤ 5 / NTU ≤ 50."""
import json, copy
import sections as S
from sections import (M, C, lit, s, solid, proj, ref, vid, container, chart, card, gradient, clone, find, textbox, button, Page, P, RED, INK, DIM, PAL)

PAGES = [("sc00scadaplanta00001", "1 · SCADA planta CPF-2", "SCADA"),
         ("hx02crudomulti000001", "2 · Crudo · Multivariable por punto", "Crudo"),
         ("hx03dosificacion0001", "3 · Crudo · Dosificación y proyección", "Dosificación"),
         ("hx04calidadcrudo0001", "4 · Crudo · Calidad y fiscalización", "Calidad crudo"),
         ("hx05inventarios00001", "5 · Inventarios y tanqueos", "Inventarios"),
         ("hx06perfilescrudo001", "6 · Perfiles de tanques", "Perfiles"),
         ("hx07skimtanks0000001", "7 · Skim tanks", "Skim"),
         ("hx08agua000000000001", "8 · Agua · Indicadores", "Agua"),
         ("hx09clarificacion001", "9 · Agua · Clarificación multivariable", "Clarificación"),
         ("hx10retrolavados0001", "10 · Retrolavados", "Retrolavados")]
S.NAV = [(short, pid) for pid, _, short in PAGES]

KPI_BSW, KPI_PAP = 0.5, 12
GREEN, AMBER = "#2E8540", "#F2A900"


def reflines(*items):
    """[(valor, etiqueta, color)] -> líneas rectas de KPI en el eje Y."""
    return {"y1AxisReferenceLine": [{"properties": {"show": lit("true"), "displayName": s(lab), "value": lit(f"{v}D"), "lineColor": solid(col),
                                                    "style": lit("'dashed'"), "transparency": lit("0D"), "dataLabelShow": lit("true")},
                                     "selector": {"id": str(i + 1)}} for i, (v, lab, col) in enumerate(items)]}


def slicer(tpl, field, header, single=False, mode="Dropdown"):
    v = copy.deepcopy(tpl)["visual"]
    v["query"] = {"queryState": {"Values": {"projections": [proj(field, None, True)]}}}
    v["objects"] = {"data": [{"properties": {"mode": lit(f"'{mode}'")}}],
                    "header": [{"properties": {"text": s(header), "bold": lit("true"), "textSize": lit("12D"), "fontColor": solid(INK)}}],
                    "items": [{"properties": {"textSize": lit("12D")}}],
                    "selection": [{"properties": {"singleSelect": lit("true" if single else "false"), "selectAllCheckboxEnabled": lit("false" if single else "true")}}]}
    v.pop("syncGroup", None)
    v["visualContainerObjects"] = {k: x for k, x in container("").items() if k != "title"}
    v["visualContainerObjects"]["title"] = [{"properties": {"show": lit("false")}}]
    return v


def table(title, cols, colors=(), sort=None):
    """cols: [(field, display)]; colors: [(field, medida de color)] -> semáforo en la celda."""
    vals = [{"properties": {"fontSize": lit("11D")}}]
    for f, cm in colors:
        vals.append({"properties": {"backColor": {"solid": {"color": {"expr": cm}}}, "fontColor": solid("#231F20")},
                     "selector": {"data": [{"dataViewWildcard": {"matchingOption": 1}}], "metadata": ref(f)}})
    q = {"queryState": {"Values": {"projections": [proj(f, d) for f, d in cols]}}}
    if sort:
        q["sortDefinition"] = {"sort": [{"field": sort[0], "direction": sort[1]}]}
    return {"visualType": "tableEx", "query": q,
            "objects": {"columnHeaders": [{"properties": {"bold": lit("true"), "fontSize": lit("11D"), "wordWrap": lit("true"),
                                                          "fontColor": solid("#FFFFFF"), "backColor": solid(RED), "alignment": lit("'Center'")}}],
                        "values": vals, "grid": [{"properties": {"textSize": lit("11D"), "rowPadding": lit("4D")}}],
                        "total": [{"properties": {"totals": lit("false")}}]},
            "visualContainerObjects": container(title), "drillFilterOtherVisuals": True}


def heat(field, lo, mid, hi, colors=(GREEN, AMBER, RED)):
    return {"backColor": {"solid": {"color": {"expr": {"FillRule": {"Input": field, "FillRule": {"linearGradient3": {
        "min": {"color": {"Literal": {"Value": f"'{colors[0]}'"}}, "value": {"Literal": {"Value": f"{lo}D"}}},
        "mid": {"color": {"Literal": {"Value": f"'{colors[1]}'"}}, "value": {"Literal": {"Value": f"{mid}D"}}},
        "max": {"color": {"Literal": {"Value": f"'{colors[2]}'"}}, "value": {"Literal": {"Value": f"{hi}D"}}},
        "nullColoringStrategy": {"strategy": {"Literal": {"Value": "'noColor'"}}}}}}}}}}, "fontColor": solid("#FFFFFF")}


def pivot(title, rows, cols, vals, heats=()):
    v = [{"properties": {"fontSize": lit("10D")}}]
    for f, (lo, mid, hi) in heats:
        v.append({"properties": heat(f, lo, mid, hi), "selector": {"data": [{"dataViewWildcard": {"matchingOption": 1}}], "metadata": ref(f)}})
    qs = {"Rows": {"projections": [proj(f, d, True) for f, d in rows]}, "Values": {"projections": [proj(f, d) for f, d in vals]}}
    if cols:
        qs["Columns"] = {"projections": [proj(f, d, True) for f, d in cols]}
    return {"visualType": "pivotTable", "query": {"queryState": qs},
            "objects": {"columnHeaders": [{"properties": {"bold": lit("true"), "fontColor": solid("#FFFFFF"), "backColor": solid(RED), "fontSize": lit("10D")}}],
                        "rowHeaders": [{"properties": {"fontSize": lit("10D")}}], "values": v,
                        "subTotals": [{"properties": {"rowSubtotals": lit("false"), "columnSubtotals": lit("false")}}],
                        "total": [{"properties": {"totals": lit("false")}}]},
            "visualContainerObjects": container(title), "drillFilterOtherVisuals": True}


def scatter(title, cat, x, y, size=None):
    qs = {"Category": {"projections": [proj(cat[0], cat[1], True)]}, "X": {"projections": [proj(x[0], x[1])]}, "Y": {"projections": [proj(y[0], y[1])]}}
    if size:
        qs["Size"] = {"projections": [proj(size[0], size[1])]}
    return {"visualType": "scatterChart", "query": {"queryState": qs},
            "objects": {"categoryAxis": [{"properties": {"showAxisTitle": lit("true"), "fontSize": lit("11D")}}],
                        "valueAxis": [{"properties": {"showAxisTitle": lit("true"), "fontSize": lit("11D")}}],
                        "dataPoint": [{"properties": {"fill": solid(RED)}}], "legend": [{"properties": {"show": lit("false")}}]},
            "visualContainerObjects": container(title), "drillFilterOtherVisuals": True}


def setup(files, pg, title, sub, tpl, extra=()):
    """Encabezado, navegación, Fecha/Fase y fila de segmentadores propios. Devuelve la y donde empieza el contenido."""
    S.header(pg, files, title, sub, tpl)
    if not extra:
        return 152
    w = (1880 - (len(extra) - 1) * 12) // len(extra)
    for i, (f, h, single) in enumerate(extra):
        pg.add(slicer(tpl["fase"], f, h, single), 20 + i * (w + 12), 150, w, 62, f"sl{i}")
    return 222


def cards(pg, items, y, h=104):
    S.cards(pg, items, y, h)
    return y + h + 14


def grid(y0, rows, y1=1068, gap=14):
    """Altos por fila proporcionales: rows = [peso, ...] -> [(y, h)]."""
    tot = sum(rows); avail = y1 - y0 - gap * (len(rows) - 1); out = []; y = y0
    for r in rows:
        h = int(avail * r / tot); out.append((y, h)); y += h + gap
    return out


def cols(widths, x0=20, x1=1900, gap=14):
    tot = sum(widths); avail = x1 - x0 - gap * (len(widths) - 1); out = []; x = x0
    for w in widths:
        ww = int(avail * w / tot); out.append((x, ww)); x += ww + gap
    return out


def build(files, tpl):
    F = (C("Calendario", "Fecha"), "Fecha")
    BSWL = (KPI_BSW, "KPI BSW 0,5 %", RED)

    # ------------------------------------------------------------ 2 · CRUDO MULTIVARIABLE POR PUNTO
    pid, name, _ = PAGES[1]; pg = Page(files, pid, name)
    y = setup(files, pg, "Deshidratación · multivariable por punto", "'Rebose' = muestra tomada a la salida (rebose) de cada FWKO, TK de cabeza y tratador · TK 103/203/303 = muestra del tanque de almacenamiento",
              tpl, [(C("Reboses", "Equipo"), "Punto de muestreo (salida/rebose del equipo)", False), (C("Variable_Rebose", "Variable"), "Variable", True),
                    (C("Serie_Calidad_Crudo", "Serie"), "Etapa / tanque (incluye TK 103/203/303)", False),
                    (C("Dim_Puntos_Muestra", "Punto de muestra"), "Tanque de almacenamiento", False)])
    y = cards(pg, [("Producción reportada BOPD", "Producción · BOPD", "barrel"), ("BSW salida FWKO %", "BSW salida FWKO · %", "droplet"),
                   ("BSW tanques de cabeza %", "BSW TK cabeza · %", "droplet"), ("BSW salida tratadores %", "BSW tratadores · %", "droplet"),
                   ("BSW fiscalizado %", "BSW fiscalizado · %", "check"), ("Puesta a punto h", "Fiscalización · h", "clock"),
                   ("Natas skim BOPD", "Natas skim · BOPD", "container")], y)
    (y1, h1), (y2, h2) = grid(y, [1, 1])
    (xa, wa), (xb, wb) = cols([3, 2])
    pg.add(chart("lineChart", "Variable seleccionada por punto en el tiempo (elija punto y variable arriba)", F,
                 [(M("Valor rebose"), "Valor")], series=(C("Reboses", "Equipo"), "Punto"), labels=False, legend=True), xa, y1, wa, h1, "multi")
    pg.add(chart("clusteredColumnChart", "BSW, emulsión y sólidos por punto (%)", (C("Reboses", "Equipo"), "Punto"),
                 [(M("BSW rebose %"), "BSW %"), (M("Emulsión rebose %"), "Emulsión %"), (M("Sólidos rebose %"), "Sólidos %")], colors=0, labels=False), xb, y1, wb, h1, "porpunto")
    (xa, wa), (xb, wb), (xc, wc) = cols([3, 2, 2])
    pg.add(chart("lineChart", "BSW a lo largo del sistema: FWKO, TK cabeza, tratadores y TK 103/203/303 (%) · línea = KPI 0,5 %", F,
                 [(M("Valor serie calidad crudo"), "BSW")], series=(C("Serie_Calidad_Crudo", "Serie"), "Etapa"), labels=False, log=True, extra=reflines(BSWL)), xa, y2, wa, h2, "sistema")
    pg.add(chart("clusteredColumnChart", "Perfil de deshidratación por etapa · BSW % (log)", (C("Etapas_Crudo", "Etapa"), "Etapa"),
                 [(M("BSW etapa %"), "BSW %")], log=True, legend=False, sort=(C("Etapas_Crudo", "Orden"), "Ascending"), colors=1, extra=reflines(BSWL)), xb, y2, wb, h2, "etapas")
    pg.add(chart("clusteredColumnChart", "TK 103/203/303: BSW laboratorio vs cliente (%)", (C("Dim_Puntos_Muestra", "Punto de muestra"), "Tanque"),
                 [(M("BSW fiscalizado %"), "Laboratorio"), (M("BSW cliente prom"), "Cliente")], colors=1, extra=reflines(BSWL)), xc, y2, wc, h2, "labcli")
    pg.save()

    # ------------------------------------------------------------ 3 · DOSIFICACIÓN Y PROYECCIÓN
    pid, name, _ = PAGES[2]; pg = Page(files, pid, name)
    y = setup(files, pg, "Tendencia de dosificación y proyección de química", "Carga vs ppm, consumo programado vs encontrado, requerido para BSW en rango y cobertura en días",
              tpl, [(C("Dim_Sistemas", "Producto"), "Producto", False), (C("Dim_Sistemas", "Sistema"), "Punto de aplicación", False)])
    y = cards(pg, [("Carga global BPD", "Carga · BPD", "barrel"), ("PPM global resultante", "ppm real", "flask"), ("PPM global objetivo", "ppm objetivo", "check"),
                   ("Consumo total GPD", "Consumo real · GPD", "tube"), ("Química requerida global GPD", "Requerido · GPD", "tube"),
                   ("Ajuste requerido GPD", "Ajuste · GPD", "trend"), ("Cumplimiento de dosis %", "Cumplimiento de dosis", "check")], y)
    (y1, h1), (y2, h2) = grid(y, [1, 1])
    (xa, wa), (xb, wb) = cols([1, 1])
    a3 = "a3b4c5d6e7f8a9b0c1d2"
    pg.add(clone(files, a3, find(files, a3, lambda v, t: v["visualType"] == "lineClusteredColumnComboChart"), title="Carga (BOPD) vs ppm real y ppm objetivo"), xa, y1, wa, h1, "bopdppm")
    pg.add(chart("clusteredColumnChart", "Consumo programado vs consumo encontrado por punto (GPD)", (C("Dim_Puntos", "Punto"), "Punto"),
                 [(M("Dosis programada GPD"), "Programado"), (M("Consumo promedio GPD"), "Encontrado (ingresado en campo)")], colors=1), xb, y1, wb, h1, "progenc")
    (xa, wa), (xb, wb), (xc, wc) = cols([2, 2, 3])
    pg.add(clone(files, a3, find(files, a3, lambda v, t: v["visualType"] == "clusteredColumnChart"), title="Consumo real vs requerido por punto (GPD)"), xa, y2, wa, h2, "realreq")
    pg.add(scatter("Respuesta a la dosis: ppm de rompedor vs BSW salida tratadores (un punto por día)", F,
                   (M("PPM rompedor global"), "ppm rompedor"), (M("BSW salida tratadores %"), "BSW salida tratadores %"), (M("Producción reportada BOPD"), "BOPD")), xb, y2, wb, h2, "dosis")
    f2 = "f2a3b4c5d6e7f8a9b0c1"
    pg.add(clone(files, f2, find(files, f2, lambda v, t: v["visualType"] == "tableEx" and "Química mínima requerida gal" in t),
                 title="Proyección: química requerida, mínima de 3 días y cobertura en días por producto"), xc, y2, wc, h2, "proy")
    pg.save()

    # ------------------------------------------------------------ 4 · CALIDAD Y FISCALIZACIÓN
    pid, name, _ = PAGES[3]; pg = Page(files, pid, name)
    y = setup(files, pg, "Calidad del crudo y fiscalización", "BSW lab vs cliente, emulsión, temperatura, viscosidad, BSW por hora y sistema, tiempos de fiscalización y mapa de calor",
              tpl, [(C("Reboses", "Equipo"), "Sistema / equipo (BSW por hora)", False),
                    (C("Serie_Calidad_Crudo", "Serie"), "Sistema / equipo / tanque de fiscalización (diario)", False),
                    (C("Dim_Puntos_Muestra", "Punto de muestra"), "Tanque de fiscalización", False)])
    (y1, h1), (y2, h2), (y3, h3) = grid(y, [1, 1, 1])
    (xa, wa), (xb, wb) = cols([1, 1])
    pg.add(chart("lineChart", "Multivariable: BSW laboratorio, BSW cliente y % emulsión (%) · KPI 0,5 %", F,
                 [(M("BSW fiscalizado %"), "BSW lab"), (M("BSW cliente prom"), "BSW cliente"), (M("Emulsion Prom"), "% emulsión")], labels=False, extra=reflines(BSWL)), xa, y1, wa, h1, "mvlab")
    pg.add(chart("lineClusteredColumnComboChart", "Temperatura (°F) y viscosidad", F, [(M("Average Viscosidad"), "Viscosidad")],
                 y2=[(M("Average Temperatura"), "Temperatura °F")], labels=False, colors=2), xb, y1, wb, h1, "tvisc")
    (xa, wa), (xm, wm), (xb, wb) = cols([1, 1, 1])
    pg.add(chart("lineChart", "BSW por hora y sistema (elija FWKO, TK cabeza o tratadores arriba) · escala log", (C("Reboses", "FechaHora"), "Fecha y hora"),
                 [(M("BSW rebose %"), "BSW %")], series=(C("Reboses", "Equipo"), "Equipo"), labels=False, log=True, extra=reflines(BSWL)), xa, y2, wa, h2, "bswhora")
    pg.add(chart("lineChart", "BSW diario por sistema y tanque de fiscalización TK 103/203/303 (%, log)", F, [(M("Valor serie calidad crudo"), "BSW")],
                 series=(C("Serie_Calidad_Crudo", "Serie"), "Sistema / tanque"), labels=False, log=True, extra=reflines(BSWL)), xm, y2, wm, h2, "bswserie")
    pg.add(chart("lineClusteredColumnComboChart", "Seguimiento de fiscalización por recibo: llenado y puesta a punto (h) vs BSW (%)", (C("Calidad_Crudo", "Recibo"), "Recibo"),
                 [(M("Tiempo llenado h"), "Llenado h"), (M("Puesta a punto h"), "Fiscalización h")], y2=[(M("BSW fiscalizado %"), "BSW %")], labels=False,
                 extra=reflines((KPI_PAP, "KPI 12 h", RED))), xb, y2, wb, h2, "fiscal")
    (xa, wa), (xb, wb) = cols([3, 2])
    bsw = M("BSW rebose %")
    pg.add(pivot("Mapa de calor del BSW por punto y día (%)", [(C("Reboses", "Equipo"), "Punto")], [(C("Calendario", "Fecha"), "Fecha")], [(bsw, "BSW %")],
                 heats=[(bsw, (1, 6, 25))]), xa, y3, wa, h3, "heat")
    pg.add(chart("lineClusteredColumnComboChart", "Química por producto (GPD) vs BSW salida FWKO, tratadores y fiscalizado (%)", F,
                 [(M("Rompedor directo GPD"), "Rompedor GPD"), (M("Antiespumante GPD"), "Antiespumante GPD")],
                 y2=[(M("BSW salida FWKO %"), "BSW sal. FWKO"), (M("BSW salida tratadores %"), "BSW tratadores"), (M("BSW fiscalizado %"), "BSW fiscalizado")], labels=False), xb, y3, wb, h3, "gpdbsw")
    pg.save()

    # ------------------------------------------------------------ 5 · INVENTARIOS Y TANQUEOS
    pid, name, _ = PAGES[4]; pg = Page(files, pid, name)
    y = setup(files, pg, "Inventarios y tanqueos", "Días de stock en piso y de inyección por punto, bodega, programa de tanqueo con alertas (vea también los totes en SCADA › Inventario)",
              tpl, [(C("Dim_Puntos", "Producto"), "Producto (crudo)", False), (C("Dim_Puntos_Agua", "Producto"), "Producto (agua)", False)])
    y = cards(pg, [("Piso rompedor gal", "Piso rompedor · gal", "container"), ("Bodega rompedor gal", "Bodega rompedor · gal", "barrel"),
                   ("Piso antiespumante gal", "Piso antiespumante · gal", "container"), ("Bodega antiespumante gal", "Bodega antiesp. · gal", "barrel"),
                   ("Menor días de stock piso", "Menor stock piso · d", "calendar"), ("Puntos en alerta", "Alertas crudo", "funnel"),
                   ("Puntos en alerta (agua)", "Alertas agua", "funnel")], y)
    (y1, h1), (y2, h2) = grid(y, [5, 4])
    (xa, wa), (xb, wb), (xc, wc) = cols([3, 4, 3])
    pg.add(chart("clusteredBarChart", "Días de stock en piso · crudo (rojo ≤ 2, ámbar ≤ 5)", (C("Dim_Puntos", "Punto"), "Punto"), [(M("Días de stock piso exacto"), "Días")],
                 legend=False, sort=(M("Días de stock piso exacto"), "Ascending"), extra={"dataPoint": gradient(M("Días de stock piso exacto"), 2, 5, 10)}), xa, y1, wa, h1, "dc")
    pg.add(chart("clusteredBarChart", "Días de stock en piso · agua", (C("Dim_Puntos_Agua", "Punto"), "Punto"), [(M("Días de stock piso exacto (agua)"), "Días")],
                 legend=False, sort=(M("Días de stock piso exacto (agua)"), "Ascending"), extra={"dataPoint": gradient(M("Días de stock piso exacto (agua)"), 2, 5, 10)}), xb, y1, wb, h1, "da")
    pg.add(chart("clusteredColumnChart", "Inyección por punto: programado vs inyectado (GPD)", (C("Dim_Puntos", "Punto"), "Punto"),
                 [(M("Dosis programada GPD"), "Programado"), (M("Consumo promedio GPD"), "Inyectado")], colors=1, labels=False), xc, y1, wc, h1, "iny")
    f2 = "f2a3b4c5d6e7f8a9b0c1"
    tb = find(files, f2, lambda v, t: v["visualType"] == "tableEx" and "Día próximo tanqueo" in t and '"Punto"' in t)
    (xa, wa), (xb, wb) = cols([3, 2])
    pg.add(clone(files, f2, tb, title="Programación de tanqueos · crudo (alerta por días de stock)"), xa, y2, wa, h2, "progc")
    pg.add(clone(files, f2, find(files, f2, lambda v, t: v["visualType"] == "clusteredColumnChart" and "Galones tanqueados" in t), title="Galones tanqueados por semana"), xb, y2, wb, h2, "sem")
    pg.save()

    # ------------------------------------------------------------ 6 · PERFILES DE TANQUES
    pid, name, _ = PAGES[5]; pg = Page(files, pid, name)
    y = setup(files, pg, "Perfiles de tanques · reposo y drenaje", "Elija fecha y hora del perfil: cada tanque muestra sus interfases y los puntos tope, medio y fondo",
              tpl, [(C("Hora", "Etiqueta"), "Hora del perfil", False), (C("Tanque", "Tanque"), "Tanque", False)])
    (y1, h1), (y2, h2) = grid(y, [5, 4])
    PF = "pf01perfilescrudo001"
    tanques = ["TK CABEZA 1", "TK-103", "TK-203", "TK-303"]
    for i, (tk, (x, w)) in enumerate(zip(tanques, cols([1, 1, 1, 1]))):
        tv = find(files, PF, lambda vv, tt, k=tk: "SVG tanque crudo" in tt and f"'{k}'" in tt)
        raw = json.loads(files[P + f"{PF}/visuals/{tv}/visual.json"])
        vis = raw["visual"]; vis["visualContainerObjects"]["title"] = container(f"{tk} · perfil e interfases")["title"]
        pg.z += 100
        nv = {"$schema": raw["$schema"], "name": vid(pid, "svg" + tk), "position": {"x": x, "y": y1, "z": pg.z, "height": int(h1 * 0.56), "width": w, "tabOrder": pg.z}, "visual": vis}
        if raw.get("filterConfig"):
            nv["filterConfig"] = raw["filterConfig"]
        files[P + f"{pid}/visuals/{nv['name']}/visual.json"] = json.dumps(nv, ensure_ascii=False).encode()
    ys = y1 + int(h1 * 0.56) + 10
    pg.add(table("Resumen por tanque", [(C("Tanque", "Tanque"), "Tanque"), (M("BSW Tope"), "BSW tope %"), (M("BSW Medio"), "BSW medio %"), (M("BSW Fondo"), "BSW fondo %"),
                                        (M("Emulsion Prom"), "Emulsión %"), (M("Solidos Prom"), "Sólidos %"), (M("Colchon Agua ft"), "Colchón ft"),
                                        (M("Emulsion Tanque in"), "Emulsión in"), (M("Reposo h"), "Reposo h"), (M("Estratificacion pp"), "Fondo − tope pp")]),
           20, ys, 1880, y1 + h1 - ys, "resumen")
    (xa, wa), (xb, wb) = cols([1, 1])
    pg.add(chart("lineChart", "BSW tope, medio y fondo en el tiempo (%) · KPI 0,5 %", (C("tPerfilCrudo", "FechaHora"), "Fecha y hora"),
                 [(M("BSW Tope"), "Tope"), (M("BSW Medio"), "Medio"), (M("BSW Fondo"), "Fondo")], labels=False, colors=1, extra=reflines(BSWL)), xa, y2, wa, h2, "tmf")
    pf2 = "pf02tendenciasdren01"
    pg.add(clone(files, pf2, find(files, pf2, lambda v, t: v["visualType"] == "lineClusteredColumnComboChart" and "Colchon" in t),
                 title="Colchón de agua (ft) vs agua drenada acumulada (bbl), hora a hora"), xb, y2, wb, h2, "colchon")
    pg.save()

    # ------------------------------------------------------------ 7 · SKIM TANKS
    pid, name, _ = PAGES[6]; pg = Page(files, pid, name)
    y = setup(files, pg, "Skim tanks 1–4 · perfiles, natas y residencia", "Perfil tope/medio/fondo, O/W entrada vs salida, espesor de nata vs natas recuperadas y tiempo de residencia",
              tpl, [(C("Hora", "Etiqueta"), "Hora del perfil", False), (C("Tanque", "Tanque"), "Skim", False)])
    y = cards(pg, [("Natas Recuperadas", "Natas recuperadas · bbl/d", "container"), ("Nata Total in", "Espesor de nata · in", "waves"),
                   ("OW Entrada Skim", "O/W entrada · ppm", "droplets"), ("OW Salida Skim", "O/W salida · ppm", "droplet"),
                   ("Remocion OW %", "Remoción O/W", "funnel"), ("Tiempo residencia skim h", "Residencia · h", "clock"), ("Dosis skim GPD", "RD skim · GPD", "tube")], y)
    (y1, h1), (y2, h2) = grid(y, [1, 1])
    P3 = "pf03perfilesskim0001"
    for i, (sk, (x, w)) in enumerate(zip(["SKIM 1", "SKIM 2", "SKIM 3", "SKIM 4"], cols([1, 1, 1, 1, 2])[:4])):
        tv = find(files, P3, lambda vv, tt, k=sk: "SVG tanque skim" in tt and f"'{k}'" in tt)
        raw = json.loads(files[P + f"{P3}/visuals/{tv}/visual.json"])
        vis = raw["visual"]; vis["visualContainerObjects"]["title"] = container(f"{sk} · interfases")["title"]
        pg.z += 100
        nv = {"$schema": raw["$schema"], "name": vid(pid, "svg" + sk), "position": {"x": x, "y": y1, "z": pg.z, "height": h1, "width": w, "tabOrder": pg.z}, "visual": vis}
        if raw.get("filterConfig"):
            nv["filterConfig"] = raw["filterConfig"]
        files[P + f"{pid}/visuals/{nv['name']}/visual.json"] = json.dumps(nv, ensure_ascii=False).encode()
    x5, w5 = cols([1, 1, 1, 1, 2])[4]
    pg.add(clone(files, P3, find(files, P3, lambda v, t: v["visualType"] == "clusteredBarChart" and "OW Skim" in t), title="Perfil vertical de O/W por nivel (ppm)"), x5, y1, w5, h1, "vert")
    (xa, wa), (xb, wb), (xc, wc) = cols([1, 1, 1])
    pg.add(clone(files, P3, find(files, P3, lambda v, t: v["visualType"] == "clusteredColumnChart" and "OW Entrada Skim" in t), title="O/W entrada vs salida por skim (ppm)"), xa, y2, wa, h2, "es")
    pg.add(clone(files, P3, find(files, P3, lambda v, t: v["visualType"] == "lineClusteredColumnComboChart"), title="Espesor de nata (in) vs natas recuperadas (bbl/d) en el tiempo"), xb, y2, wb, h2, "nata")
    pg.add(chart("lineClusteredColumnComboChart", "Natas recuperadas (bbl/d) vs tiempo de residencia (h) y RD skim (GPD)", F,
                 [(M("Natas Recuperadas"), "Natas bbl/d")], y2=[(M("Tiempo residencia skim h"), "Residencia h"), (M("Dosis skim GPD"), "RD skim GPD")], labels=False), xc, y2, wc, h2, "resid")
    pg.save()

    # ------------------------------------------------------------ 8 · AGUA INDICADORES
    pid, name, _ = PAGES[7]; pg = Page(files, pid, name)
    y = setup(files, pg, "Tratamiento de agua · indicadores contra KPI", "Piscina 0005 (0002 y 0004 fuera de servicio) · detalle por etapa: tren por tren y skim por skim, ligado a producto y punto de inyección",
              tpl, [(C("Dim_Muestras_Agua", "Grupo"), "Etapa", False), (C("Dim_Muestras_Agua", "Equipo muestra"), "Equipo (tren / skim / filtro)", False),
                    (C("Dim_Sistemas_Agua", "Producto corto"), "Producto", False), (C("Dim_Sistemas_Agua", "Sistema"), "Punto de inyección", False)])
    y = cards(pg, [("Agua FWKO BWPD", "Carga FWKO · BWPD", "waves"), ("Agua a flotación BWPD", "A flotación · BWPD", "droplets"),
                   ("Rompedor inverso GPD", "RI en línea · GPD", "tube"), ("Coagulante GPD", "Coagulante · GPD", "flask"), ("Floculante GPD", "Floculante · GPD", "flask"),
                   ("Clarificador GPD", "Clarificador · GPD", "flask"), ("N° retrolavados", "Retrolavados", "rotate")], y)
    (y1, h1), (y2, h2) = grid(y, [1, 1])
    (xa, wa), (xb, wb), (xc, wc) = cols([1, 1, 1])
    pg.add(chart("lineChart", "Piscina 0005 (inyección): grasas y aceites (ppm) · KPI ≤ 5", F,
                 [(M("Iny G&A valor"), "G&A inyección")], labels=False, legend=False, extra=reflines((5, "KPI iny 5 ppm", RED))), xa, y1, wa, h1, "ga")
    pg.add(chart("lineChart", "Piscina 0005 (inyección): sólidos suspendidos (ppm) · KPI ≤ 5", F,
                 [(M("Iny SST valor"), "SST inyección")], labels=False, legend=False, extra=reflines((5, "KPI 5 ppm", RED))), xb, y1, wb, h1, "sst")
    pg.add(chart("lineChart", "Piscina 0005 (inyección): turbidez (NTU) · KPI ≤ 50", F,
                 [(M("Iny turbidez valor"), "NTU inyección")], labels=False, legend=False, extra=reflines((50, "KPI 50 NTU", RED))), xc, y1, wc, h1, "ntu")
    (xa, wa), (xb, wb), (xc, wc) = cols([2, 2, 3])
    pg.add(chart("clusteredColumnChart", "Remoción de O/W: FWKO → skim → trenes → filtros → piscinas (ppm, log)", (C("Dim_Muestras_Agua", "Grupo"), "Etapa"),
                 [(M("O/W promedio ppm"), "O/W ppm")], log=True, legend=False, sort=(C("Dim_Muestras_Agua", "Orden grupo"), "Ascending"),
                 extra=reflines((5, "KPI iny 5", RED), (1, "KPI vert 1", AMBER))), xa, y2, wa, h2, "rem")
    pg.add(chart("clusteredColumnChart", "Química: ppm real vs referencia (objetivo) por producto", (C("Dim_Sistemas_Agua", "Producto corto"), "Producto"),
                 [(M("PPM real (agua)"), "ppm real"), (M("PPM objetivo promedio (agua)"), "ppm referencia")], colors=0), xb, y2, wb, h2, "ref")
    A = "ag01resumenagua00001"
    pg.add(clone(files, A, find(files, A, lambda v, t: v["visualType"] == "tableEx"), title="Alertas de cumplimiento por etapa frente al KPI"), xc, y2, wc, h2, "alertas")
    pg.save()

    # ------------------------------------------------------------ 9 · CLARIFICACIÓN MULTIVARIABLE
    pid, name, _ = PAGES[8]; pg = Page(files, pid, name)
    y = setup(files, pg, "Clarificación · multivariable", "Calidad por punto de aplicación, todos los puntos vs O/W, SST, NTU y pH, y producto químico vs punto",
              tpl, [(C("Variable_Agua", "Variable"), "Variable de calidad", True), (C("Dim_Muestras_Agua", "Grupo"), "Etapa", False),
                    (C("Var_X", "Variable"), "Eje X (dispersión)", True), (C("Var_Y", "Variable"), "Eje Y (dispersión)", True)])
    (y1, h1), (y2, h2) = grid(y, [1, 1])
    (xa, wa), (xb, wb) = cols([3, 2])
    pg.add(chart("clusteredColumnChart", "Variable seleccionada por punto de aplicación: entrada vs salida", (C("Dim_Muestras_Agua", "Equipo muestra"), "Punto"),
                 [(M("Valor variable agua"), "Valor")], series=(C("Dim_Muestras_Agua", "Posición"), "Posición"), labels=False), xa, y1, wa, h1, "porpunto")
    A4 = "ag04multivariable001"
    pg.add(clone(files, A4, find(files, A4, lambda v, t: v["visualType"] == "scatterChart"), title="Dispersión entre variables (elija ejes X e Y arriba)"), xb, y1, wb, h1, "disp")
    (xa, wa), (xb, wb), (xc, wc) = cols([3, 2, 2])
    ow, ss, nt, ph = M("O/W promedio ppm"), M("SST promedio ppm"), M("NTU promedio"), M("pH promedio")
    pg.add(pivot("Todos los puntos vs O/W, SST, NTU y pH (incluye piscinas)", [(C("Dim_Muestras_Agua", "Punto de muestra"), "Punto")], None,
                 [(ow, "O/W ppm"), (ss, "SST ppm"), (nt, "NTU"), (ph, "pH")], heats=[(ow, (5, 50, 500)), (ss, (5, 30, 150)), (nt, (15, 50, 200))]), xa, y2, wa, h2, "matriz")
    pg.add(chart("clusteredColumnChart", "Producto químico vs punto de aplicación (ppm)", (C("Dim_Sistemas_Agua", "Equipo"), "Punto"),
                 [(M("PPM real (agua)"), "ppm")], series=(C("Dim_Sistemas_Agua", "Producto corto"), "Producto"), labels=False), xb, y2, wb, h2, "prodpunto")
    pg.add(clone(files, A4, find(files, A4, lambda v, t: v["visualType"] == "lineClusteredColumnComboChart"), title="Rompedor inverso (GPD) vs O/W y SST en FWKO (ppm)"), xc, y2, wc, h2, "ri")
    pg.save()

    # ------------------------------------------------------------ 10 · RETROLAVADOS
    pid, name, _ = PAGES[9]; pg = Page(files, pid, name)
    y = setup(files, pg, "Retrolavados de filtros", "ΔP antes y después por tren, recuperación por filtro, retrolavados por día, química y tiempo de remojo (simulación en SCADA › Retrolavados)",
              tpl, [(C("Retrolavados", "Tren"), "Tren (datos del Excel: trenes 14–21)", False), (C("Retrolavados", "Filtro"), "Filtro", False),
                    (C("Retrolavados", "Lado"), "Lado A/B/C", False)])
    y = cards(pg, [("N° retrolavados", "Retrolavados", "rotate"), ("Recuperación ΔP %", "Recuperación ΔP", "check"), ("Retrolavados por día", "Retros por día", "clock"),
                   ("ΔP recuperado promedio psi", "ΔP recuperado · psi", "trend"), ("Química por retrolavado gal", "Química por retro · gal", "flask"),
                   ("Remojo promedio min", "Remojo · min", "clock"), ("ΔP recuperado por galón", "psi por galón", "funnel")], y)
    (y1, h1), (y2, h2) = grid(y, [1, 1])
    (xa, wa), (xb, wb), (xc, wc) = cols([3, 2, 2])
    pg.add(chart("lineChart", "ΔP promedio por día: antes vs después del retrolavado (psi)", F,
                 [(M("ΔP antes promedio psi"), "ΔP antes"), (M("ΔP después promedio psi"), "ΔP después")], labels=False,
                 extra=reflines((15, "Setpoint 15 psi", RED), (3, "Lecho limpio 3 psi", GREEN))), xa, y1, wa, h1, "dp")
    pg.add(chart("clusteredColumnChart", "ΔP antes y después por tren (psi)", (C("Retrolavados", "Tren"), "Tren"),
                 [(M("ΔP antes promedio psi"), "Antes"), (M("ΔP después promedio psi"), "Después")], sort=(C("Retrolavados", "Tren"), "Ascending")), xb, y1, wb, h1, "dptren")
    pg.add(chart("clusteredColumnChart", "Retrolavados por día", F, [(M("N° retrolavados"), "Retrolavados")], legend=False, labels=False), xc, y1, wc, h1, "dia")
    pg.add(chart("clusteredBarChart", "Filtros vs % recuperación de ΔP · KPI ≥ 85 %", (C("Retrolavados", "Filtro"), "Filtro"), [(M("Recuperación ΔP %"), "Recuperación")],
                 legend=False, sort=(M("Recuperación ΔP %"), "Ascending"), extra={"dataPoint": gradient(M("Recuperación ΔP %"), 0.75, 0.85, 0.95)}), xa, y2, wa, h2, "rec")
    pg.add(chart("clusteredColumnChart", "Química por retrolavado vs tren (gal)", (C("Retrolavados", "Tren"), "Tren"), [(M("Química por retrolavado gal"), "gal")],
                 legend=False, sort=(C("Retrolavados", "Tren"), "Ascending"), colors=3), xb, y2, wb, h2, "quim")
    pg.add(scatter("Multivariable por evento: remojo (min) vs recuperación ΔP (tamaño = química)", (C("Retrolavados", "Evento"), "Evento"),
                   (M("Remojo promedio min"), "Remojo min"), (M("Recuperación ΔP %"), "Recuperación ΔP"), (M("Química remojo gal"), "Química gal")), xc, y2, wc, h2, "remojo")
    pg.save()
    return [p for p, _, _ in PAGES[1:]]
