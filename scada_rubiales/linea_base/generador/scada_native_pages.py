"""Páginas SCADA 100 % nativas (sin medidas nuevas): diagrama como imagen + tarjetas en vivo con colores de KPI,
selectores y gráficas de análisis debajo del diagrama (página alta, se recorre con la rueda del ratón)."""
import os, re, json, tempfile
import sections as S
import native_scada as N
from sections import M, C, lit, s, solid, vid, chart, gradient, clone, find, textbox, Page, RED, INK, DIM, container
from pages2 import slicer, reflines, scatter, table, GREEN, AMBER
import screens, screens2, screens4, theme_hal, gen_ctx

K = 1880 / 1600
F = (C("Calendario", "Fecha"), "Fecha")
BSWL = (0.5, "KPI BSW 0,5 %", RED)
SCADA_PAGES = [("rd00reportediario001", "Reporte diario", "Reporte diario"),
               ("sc01planta0000000001", "SCADA · Planta CPF-2", "SCADA planta"),
               ("sc02crudo00000000001", "SCADA · Deshidratación de crudo", "SCADA crudo"),
               ("sc03agua000000000001", "SCADA · Tratamiento de agua", "SCADA agua"),
               ("sc04retrolavados0001", "SCADA · Retrolavados", "SCADA retro"),
               ("sc05inventario000001", "SCADA · Inventario de química", "SCADA inventario")]
screens.STATIC = True
TMP = tempfile.mkdtemp()
_CTX = {}


def ctx():
    if "c" not in _CTX:
        _CTX["c"] = gen_ctx.ctx("2026-10-01", "2026-11-05")
    return _CTX["c"]


def in_filter(ent, col, values):
    return N.filter_config([(ent, col, values)], ent + col)


def image_visual(name):
    return {"visualType": "image",
            "objects": {"general": [{"properties": {"imageUrl": {"expr": {"ResourcePackageItem": {"PackageName": "RegisteredResources", "PackageType": 1, "ItemName": name}}}}}],
                        "imageScaling": [{"properties": {"imageScalingType": lit("'Fit'")}}]},
            "visualContainerObjects": {"background": [{"properties": {"show": lit("false")}}], "border": [{"properties": {"show": lit("false")}}],
                                       "title": [{"properties": {"show": lit("false")}}], "dropShadow": [{"properties": {"show": lit("false")}}]},
            "drillFilterOtherVisuals": True}


def diagram(files, pg, key, fn, crop=900, min_fs=0, nzero=False, y=150, covers=(), cover_fn=None, tanks=True):
    """Dibuja el diagrama (imagen), sus tarjetas en vivo y las gráficas nativas que tapan los paneles internos.
    covers: [(x, y, w, h, visual, clave[, filtro])] en coordenadas del SVG (1600 de ancho)."""
    import interf
    n0 = len(interf.TANKS)
    sp, tpl = fn()
    tpl = theme_hal.apply(tpl)
    blank = "".join(f"<rect x='{c[0]}' y='{c[1]}' width='{c[2]}' height='{c[3]}' rx='6' fill='#FFFFFF'/>" for c in covers)
    covers = list(covers) + (cover_fn(sp, tpl) if cover_fn else []) + (tank_covers(interf.TANKS[n0:], key) if tanks else [])
    st, ov = N.convert(sp, tpl, ctx(), crop, min_fs, nzero)
    st = st.replace("</svg>", blank + "</svg>") if blank else st
    st = st.replace("viewBox='0 0 1600 900' width='1600' height='900'", f"viewBox='0 0 1600 {crop}' width='1600' height='{crop}'", 1)
    name = f"SCADA_{key}.png"
    png = N.render_png(st, 1600, crop, os.path.join(TMP, name), TMP)
    N.register_image(files, name, png)
    h = int(round(crop * K))
    pg.add(image_visual(name), 20, y, 1880, h, "img" + key)
    inside = lambda o: any(c[0] <= o["cx"] <= c[0] + c[2] and c[1] <= o["cy"] <= c[1] + c[3] for c in covers)
    names = []
    for i, c in enumerate(covers):
        names.append(pg.add(c[4], int(20 + c[0] * K), int(y + c[1] * K), int(c[2] * K), int(c[3] * K), f"{key}cv{c[5]}", c[6] if len(c) > 6 else None))
    cards = N.place_overlays(pg, sp, [o for o in ov if not inside(o)], ctx(), 20, y, K, key)
    return cards + names, y + h


def panel(title):
    """Fondo blanco con título (tapa un panel del diagrama)."""
    v = stext(title, "", 12)
    v["visualContainerObjects"] = {"background": [{"properties": {"show": lit("true"), "color": solid("#FFFFFF"), "transparency": lit("0D")}}],
                                   "border": [{"properties": {"show": lit("true"), "color": solid("#D1D3D4"), "radius": lit("6D")}}]}
    return v


def mini(measure, title, rule=None, dec=0, pt=16):
    v = kcard(measure, title, rule, dec, pt)
    v["visualContainerObjects"]["title"][0]["properties"]["fontSize"] = lit("11D")
    v["visualContainerObjects"]["title"][0]["properties"]["fontColor"] = solid(INK)
    v["visualContainerObjects"]["padding"] = [{"properties": {"top": lit("0D"), "bottom": lit("0D"), "left": lit("4D"), "right": lit("4D")}}]
    return v


def alarm_panel(x, y, w, h, title, items, key):
    """Panel 'RESUMEN DE ALARMAS' nativo: fondo + tarjetas 2 x n."""
    out = [(x, y, w, h, panel(title), key + "bg")]
    n = (len(items) + 1) // 2; cw = (w - 30) / 2; ch = (h - 40 - (n - 1) * 8) / n
    pt = int(max(18, min(30, (ch * K - 24) * 0.6)))      # número grande: legible aunque la página se ajuste al ancho
    for i, it in enumerate(items):
        it = (list(it) + [None, 0][len(it) - 2:])[:4]
        out.append((x + 10 + (i % 2) * (cw + 10), y + 32 + (i // 2) * (ch + 8), cw, ch, mini(*it, pt=pt), f"{key}{i}"))
    return out


def tote_chart(field, filters, color, salt):
    """Nivel del tote en vivo: columna 0–15 días llena con el color del producto (el semáforo va en el número de días)."""
    v = {"visualType": "clusteredColumnChart",
         "query": {"queryState": {"Y": {"projections": [{"field": field, "queryRef": N.qref(field), "nativeQueryRef": "Días"}]}}},
         "objects": {"valueAxis": [{"properties": {"show": lit("false"), "start": lit("0D"), "end": lit("15D"), "gridlineShow": lit("false")}}],
                     "categoryAxis": [{"properties": {"show": lit("false"), "innerPadding": lit("0D")}}],
                     "legend": [{"properties": {"show": lit("false")}}], "labels": [{"properties": {"show": lit("false")}}],
                     "dataPoint": [{"properties": {"fill": solid(color)}}, {"properties": {"fill": solid(color)}, "selector": {"metadata": N.qref(field)}}]},
         "visualContainerObjects": {"background": [{"properties": {"show": lit("false")}}], "border": [{"properties": {"show": lit("false")}}],
                                    "title": [{"properties": {"show": lit("false")}}], "dropShadow": [{"properties": {"show": lit("false")}}],
                                    "padding": [{"properties": {"top": lit("0D"), "bottom": lit("0D"), "left": lit("0D"), "right": lit("0D")}}]},
         "drillFilterOtherVisuals": True}
    return v


def live_stack(layers, H, tank, salt, labels=False):
    """Interfase del tanque en vivo: columna apilada 0–H ft (agua / emulsión / crudo) dentro del dibujo del tanque."""
    ys = [(AVG(ent, col), lab) for ent, col, lab, _ in layers]
    v = {"visualType": "columnChart",
         "query": {"queryState": {"Y": {"projections": [S.proj(f, d) for f, d in ys]}}},
         "objects": {"valueAxis": [{"properties": {"show": lit("false"), "start": lit("0D"), "end": lit(f"{H}D"), "gridlineShow": lit("false")}}],
                     "categoryAxis": [{"properties": {"show": lit("false"), "innerPadding": lit("0D")}}],
                     "legend": [{"properties": {"show": lit("false")}}],
                     "labels": [{"properties": {"show": lit("true" if labels else "false"), "fontSize": lit("7D"), "color": solid("#FFFFFF")}}],
                     "dataPoint": [{"properties": {"fill": solid(c)}, "selector": {"metadata": S.ref(f)}} for (f, _), (_, _, _, c) in zip(ys, layers)]},
         "visualContainerObjects": {"background": [{"properties": {"show": lit("true"), "color": solid("#ECEDEE"), "transparency": lit("0D")}}],
                                    "border": [{"properties": {"show": lit("false")}}], "title": [{"properties": {"show": lit("false")}}],
                                    "dropShadow": [{"properties": {"show": lit("false")}}],
                                    "padding": [{"properties": {"top": lit("0D"), "bottom": lit("0D"), "left": lit("0D"), "right": lit("0D")}}]},
         "drillFilterOtherVisuals": True}
    return v


def tank_label(field, title, dec, rule=None, color="#FFFFFF"):
    """Valor de interfase escrito dentro del tanque (texto blanco sobre el crudo)."""
    v = N.card(field, rule_color(field, rule) if rule else {"expr": {"Literal": {"Value": f"'{color}'"}}}, 8, dec)
    v["visualContainerObjects"]["title"] = [{"properties": {"show": lit("true"), "text": s(title), "fontSize": lit("7D"), "fontColor": solid(color),
                                                            "alignment": lit("'center'")}}]
    return v


def tank_covers(tanks, key):
    """Pone la interfase en vivo dentro de cada tanque dibujado (crudo y skim) + sus valores."""
    out = []
    TQ, SK = "tInterfasesTanques", "tInterfasesSkim"
    for i, (kind, name, x, y, w, h, r, H) in enumerate(tanks):
        if name in ("TK CABEZA 2",):
            continue
        filt = in_filter("Tanque", "Tanque", [name])
        bx, by, bw, bh = x + 2, y + r, w - 4, h - r - 1
        if kind == "crudo":
            lay = [(TQ, "Colchón de agua (ft)", "Agua ft", "#286EB4"), (TQ, "Espesor emulsión (ft)", "Emulsión ft", "#C49646"), (TQ, "Columna de crudo (ft)", "Crudo ft", "#784E24")]
            out.append((bx, by, bw, bh, live_stack(lay, H, name, key + str(i)), f"tk{i}", filt))
            lh = min(26, bh / 5)
            yy = by + bh * 0.38
            for j, (col, lab, dec, rule) in enumerate([("Nivel total (ft)", "Nivel ft", 1, None), ("Interfase emulsión / agua (ft)", "Interfase E/A ft", 2, None),
                                                      ("Espesor emulsión (in)", "Emulsión in", 0, ("max", 12, 8)), ("Colchón de agua (ft)", "Colchón ft", 2, ("max", 2, 1.5))]):
                out.append((bx + 2, yy + j * lh, bw - 4, lh, tank_label(AVG(TQ, col), lab, dec, rule), f"tl{i}{j}", filt))
        else:
            lay = [(SK, "Altura de lodos (ft)", "Lodos ft", "#6E6050"), (SK, "Agua útil (ft)", "Agua útil ft", "#286EB4")]
            out.append((bx, by, bw, bh, live_stack(lay, H, name, key + str(i)), f"tk{i}", filt))
            lh = min(24, bh / 5)
            yy = by + bh * 0.35
            for j, (col, lab, dec, rule) in enumerate([("Nata total (in)", "Nata in", 1, ("max", 12, 8)), ("Emulsión (in)", "Emul. in", 1, None), ("Altura de lodos (ft)", "Lodos ft", 1, ("max", 3, 2))]):
                out.append((bx + 1, yy + j * lh, bw - 2, lh, tank_label(AVG(SK, col), lab, dec, rule), f"tl{i}{j}", filt))
    return out


def tote_covers(sp, tpl):
    out = []
    for m in re.finditer(r"<g transform='translate\((\d+),(\d+)\) scale\(1,-1\)'><rect width='52' height='\{\{n:h(\w+)\}\}' fill='([^']+)'", tpl):
        x, yb, k, col = int(m.group(1)), int(m.group(2)), m.group(3), m.group(4)
        parsed = N.parse_dax(sp.raw[k][0])
        if not parsed:
            continue
        rgb = [int(v) for v in re.findall(r"\d+", col)]
        hexc = "#%02X%02X%02X" % tuple(rgb[:3])
        out.append((x - 2, yb - 52, 56, 54, tote_chart(parsed[0], None, hexc, k), "t" + k, N.filter_config(parsed[1], "t" + k)))
    return out


# ----------------------------------------------------------------------------- tarjetas KPI con color
def _cmp(kind, f, v):
    return N.cmp(kind, f, N.L(v))


def rule_color(field, rule):
    if not rule:
        return {"expr": {"Literal": {"Value": f"'{INK}'"}}}
    kind, lim = rule[0], rule[1]
    if kind == "max":
        warn = rule[2] if len(rule) > 2 else round(0.85 * lim, 4)
        cases = [(_cmp(1, field, lim), RED), (_cmp(1, field, warn), AMBER)]
    else:  # min
        warn = rule[2] if len(rule) > 2 else lim * 1.15
        cases = [(_cmp(3, field, lim), RED), (_cmp(3, field, warn), AMBER)]
    return {"expr": {"Conditional": {"Cases": [{"Condition": c, "Value": {"Literal": {"Value": f"'{col}'"}}} for c, col in cases],
                                      "DefaultValue": {"Literal": {"Value": f"'{GREEN}'"}}}}}


def kcard(measure, title, rule=None, dec=1, pt=22):
    """Tarjeta nativa con título y color de semáforo frente al KPI (rule = ('max', límite[, ámbar]) o ('min', ...))."""
    f = M(measure) if isinstance(measure, str) else measure
    v = N.card(f, rule_color(f, rule), pt, dec)
    v["visualContainerObjects"] = container(title)
    v["visualContainerObjects"]["title"][0]["properties"]["fontSize"] = lit("11D")
    v["visualContainerObjects"]["title"][0]["properties"]["fontColor"] = solid(DIM)
    if rule:
        col = rule_color(f, rule)
        v["visualContainerObjects"]["border"] = [{"properties": {"show": lit("true"), "color": {"solid": {"color": col}}, "radius": lit("6D"), "width": lit("3D")}}]
    return v


def stext(title, sub="", size=15):
    paras = [{"textRuns": [{"value": title, "textStyle": {"fontSize": f"{size}pt", "fontWeight": "bold", "color": INK}}]}]
    for line in sub.split("\n") if sub else []:
        paras.append({"textRuns": [{"value": line, "textStyle": {"fontSize": "11pt", "color": DIM}}]})
    return {"visualType": "textbox", "objects": {"general": [{"properties": {"paragraphs": paras}}]},
            "visualContainerObjects": {"background": [{"properties": {"show": lit("false")}}], "border": [{"properties": {"show": lit("false")}}]},
            "drillFilterOtherVisuals": True}


def section(pg, y, title, sub=""):
    pg.add(stext(title.upper(), sub, 14), 20, y, 1880, 56 if sub else 40, "sec" + re.sub(r"\W", "", title)[:20])
    return y + (62 if sub else 46)


def row(pg, y, items, h=320, gap=14):
    """items = [(visual, key, peso[, filtro])]"""
    tot = sum(i[2] for i in items); avail = 1880 - gap * (len(items) - 1); x = 20; names = []
    for it in items:
        w = int(avail * it[2] / tot)
        names.append(pg.add(it[0], x, y, w, h, it[1], it[3] if len(it) > 3 else None))
        x += w + gap
    return y + h + gap, names


def slicers(pg, y, items, h=62):
    out = []
    w = (1880 - (len(items) - 1) * 12) // len(items)
    for i, it in enumerate(items):
        f, head, single = it[:3]
        out.append(pg.add(slicer(TPL["fase"], f, head, single), 20 + i * (w + 12), y, w, h, f"esl{i}", it[3] if len(it) > 3 else None))
    return y + h + 12, out


def note(pg, y, title, text, h=70, key=None):
    pg.add(stext(title, text, 12), 20, y, 1880, h, key or ("nota" + re.sub(r"\W", "", title)[:16]))
    return y + h + 10


def vcalc_table(title, cols, calcs):
    """Tabla con cálculos visuales (DAX en la propia tabla, no crea medidas en el modelo)."""
    v = table(title, cols)
    pr = v["query"]["queryState"]["Values"]["projections"]
    for name, expr in calcs:
        pr.append({"field": {"NativeVisualCalculation": {"Language": "dax", "Expression": expr, "Name": name}}, "queryRef": name, "nativeQueryRef": name, "displayName": name})
    return v


def not_blank(ent, col, salt):
    return {"filters": [{"name": "nb" + vid(salt, col)[:10], "field": C(ent, col), "type": "Advanced",
                         "filter": {"Version": 2, "From": [{"Name": "t", "Entity": ent, "Type": 0}],
                                    "Where": [{"Condition": {"Not": {"Expression": {"In": {"Expressions": [{"Column": {"Expression": {"SourceRef": {"Source": "t"}}, "Property": col}}],
                                                                                          "Values": [[{"Literal": {"Value": "null"}}], [{"Literal": {"Value": "''"}}]]}}}}}]}}]}


def AVG(ent, col):
    return {"Aggregation": {"Expression": C(ent, col), "Function": 1}}


def stacked(title, cat, ys, colors, filt_vals=None):
    v = chart("columnChart", title, cat, ys, labels=True)
    v["objects"]["dataPoint"] = [{"properties": {"fill": solid(c)}, "selector": {"metadata": S.ref(f)}} for (f, _), c in zip(ys, colors)]
    return v


CRUDE_TANKS = ["TK CABEZA 1", "TK CABEZA 2", "TK-103", "TK-203", "TK-303"]
SKIMS = ["SKIM 1", "SKIM 2", "SKIM 3", "SKIM 4"]


def interfaces_section(pg, y, tag):
    """Interfases en vivo: perfil apilado de cada tanque (crudo / emulsión / colchón) + tarjetas con alerta."""
    y = section(pg, y, "Interfases de tanques · crudo", "Columna de crudo, emulsión y colchón de agua por tanque (última medición del periodo) · tarjetas: colchón ≤ 1,5 ft, emulsión ≤ 8 in")
    tq = "tInterfasesTanques"; sk = "tInterfasesSkim"
    y, _ = row(pg, y, [(stacked("Perfil de interfases por tanque (ft): crudo · emulsión · colchón", (C("Tanque", "Tanque"), "Tanque"),
                                [(AVG(tq, "Colchón de agua (ft)"), "Colchón agua ft"), (AVG(tq, "Espesor emulsión (ft)"), "Emulsión ft"), (AVG(tq, "Columna de crudo (ft)"), "Crudo ft")],
                                ["#A7A9AC", "#F2A900", "#231F20"]), tag + "itk", 3, in_filter("Tanque", "Tanque", CRUDE_TANKS)),
                       (stacked("Skim tanks (ft): lodos · agua útil", (C("Tanque", "Tanque"), "Skim"),
                                [(AVG(sk, "Altura de lodos (ft)"), "Lodos ft"), (AVG(sk, "Agua útil (ft)"), "Agua útil ft")], ["#6D6E71", "#D1D3D4"]), tag + "isk", 2,
                        in_filter("Tanque", "Tanque", SKIMS)),
                       (chart("clusteredColumnChart", "Skims: nata, aceite libre y emulsión (in)", (C("Tanque", "Tanque"), "Skim"),
                              [(AVG(sk, "Nata total (in)"), "Nata in"), (AVG(sk, "Aceite libre (in)"), "Aceite libre in"), (AVG(sk, "Emulsión (in)"), "Emulsión in")]), tag + "isn", 2,
                        in_filter("Tanque", "Tanque", SKIMS))], h=300)
    items = []
    for tk in ["TK CABEZA 1", "TK-103", "TK-203", "TK-303"]:
        items.append((kcard("Colchon Agua ft", f"{tk} · colchón ft", ("max", 1.5, 1.0), 2, 18), tag + "c" + tk, 1, in_filter("Tanque", "Tanque", [tk])))
        items.append((kcard("Emulsion Tanque in", f"{tk} · emulsión in", ("max", 8, 6), 1, 18), tag + "e" + tk, 1, in_filter("Tanque", "Tanque", [tk])))
    y, n1 = row(pg, y, items, h=84, gap=8)
    items = [(kcard("Nata Total in", f"{s_} · nata in", ("max", 12, 8), 1, 18), tag + "n" + s_, 1, in_filter("Tanque", "Tanque", [s_])) for s_ in SKIMS]
    items += [(kcard("Tiempo residencia skim h", f"{s_} · tR h", ("min", 3, 3.5), 1, 18), tag + "r" + s_, 1, in_filter("Tanque", "Tanque", [s_])) for s_ in SKIMS]
    y, n2 = row(pg, y, items, h=84, gap=8)
    return y, n1 + n2


STAGES = [("Entrada FWKO", ["ENTRADA FWKO"], None), ("Salida FWKO", ["FWKO"], 400), ("Skim tanks", ["SKIM TANKS"], 150),
          ("Entrada trenes", ["ENTRADA TRENES"], 150), ("Salida trenes", ["TRENES DE FLOTACIÓN"], 30), ("Filtros", ["FILTROS"], 10)]


def water_bullets(pg, y, tag):
    """Indicadores de agua por etapa (O/W, SST, NTU, pH) con alerta, más la piscina 0005 frente al KPI de inyección."""
    y = section(pg, y, "Tratamiento de agua · indicadores por etapa", "O/W, SST, turbidez y pH de cada etapa · referencia de proceso: FWKO ≤ 400, skim ≤ 150, trenes ≤ 30, filtros ≤ 10 ppm · piscina 0005 = KPI de inyección")
    names = []
    for var, lab, dec in [("O/W promedio ppm", "O/W ppm", 0), ("SST promedio ppm", "SST ppm", 1), ("NTU promedio", "NTU", 1), ("pH promedio", "pH", 1)]:
        items = []
        for st, grp, lim in STAGES:
            rule = ("max", lim) if (lim and var == "O/W promedio ppm") else (("max", 25, 20) if (var == "NTU promedio" and st == "Filtros") else None)
            items.append((kcard(var, f"{st} · {lab}", rule, dec, 18), f"{tag}{var[:3]}{st}", 1, in_filter("Dim_Muestras_Agua", "Grupo", grp)))
        prule = {"O/W promedio ppm": ("max", 5, 4), "SST promedio ppm": ("max", 5, 4), "NTU promedio": ("max", 50, 40), "pH promedio": None}[var]
        items.append((kcard(var, f"Piscina 0005 · {lab}", prule, dec, 18), f"{tag}{var[:3]}p5", 1, in_filter("Dim_Muestras_Agua", "Punto de muestra", ["PISCINA 0005"])))
        y, n = row(pg, y, items, h=80, gap=8)
        names += n
    y, n = row(pg, y, [(kcard("Iny G&A valor", "Piscina 0005 · G&A · KPI ≤ 5", ("max", 5, 4), 1, 20), tag + "ga", 1),
                       (kcard("Iny SST valor", "Piscina 0005 · SST · KPI ≤ 5", ("max", 5, 4), 1, 20), tag + "ss", 1),
                       (kcard("Iny turbidez valor", "Piscina 0005 · turbidez · KPI ≤ 50", ("max", 50, 40), 1, 20), tag + "nt", 1),
                       (kcard("Remocion OW %", "Remoción O/W en skims", None, 1, 20), tag + "rm", 1),
                       (kcard("Agua a flotación BWPD", "Agua a flotación · BWPD", None, 0, 20), tag + "af", 1)], h=84, gap=8)
    return y, names + n


TPL = {}


def crudo_covers():
    """Gráficas nativas que tapan los paneles internos del diagrama de crudo (perfil de BSW y resumen de alarmas)."""
    return ([
        (820, 700, 520, 186, chart("clusteredColumnChart", "Perfil de deshidratación · BSW % por etapa (escala log)", (C("Etapas_Crudo", "Etapa"), "Etapa"), [(M("BSW etapa %"), "BSW")],
                                   log=True, legend=False, sort=(C("Etapas_Crudo", "Orden"), "Ascending"), colors=1, extra=reflines(BSWL)), "perf")] +
        alarm_panel(1356, 700, 228, 186, "RESUMEN DE ALARMAS", [("Puntos en alerta", "Puntos con stock bajo", ("max", 0.5, 0.1)), ("Tanques Fondo Fuera Limite", "Tanques fondo > límite", ("max", 0.5, 0.1)),
                                                                ("Alertas Drenaje", "Drenando emulsión", ("max", 0.5, 0.1)), ("BSW fiscalizado %", "BSW fiscalizado %", ("max", 0.5, 0.4), 2)], "al"))


def agua_covers():
    """Gráficas nativas que tapan los paneles internos del diagrama de agua (remoción, retrolavados y alarmas)."""
    return ([
        (20, 640, 760, 230, chart("clusteredColumnChart", "Remoción de aceite en agua · O/W ppm por etapa (escala log)", (C("Dim_Muestras_Agua", "Grupo"), "Etapa"),
                                  [(M("O/W promedio ppm"), "O/W")], log=True, legend=False, sort=(C("Dim_Muestras_Agua", "Orden grupo"), "Ascending"),
                                  extra=reflines((5, "Límite inyección 5 ppm", RED))), "rem"),
        (800, 640, 420, 230, chart("clusteredBarChart", "Retrolavados de filtros · ΔP antes vs después (psi)", (C("Retrolavados", "Tren"), "Tren"),
                                   [(M("ΔP antes promedio psi"), "Antes"), (M("ΔP después promedio psi"), "Después")], labels=False, colors=3,
                                   sort=(C("Retrolavados", "Tren"), "Ascending")), "retp")] +
        alarm_panel(1240, 640, 344, 230, "RESUMEN DE ALARMAS", [("Puntos en alerta (agua)", "Puntos con stock bajo", ("max", 0.5, 0.1)), ("Iny G&A valor", "G&A piscina 0005", ("max", 5, 4), 1),
                                                                ("Iny SST valor", "SST piscina 0005", ("max", 5, 4), 1), ("Iny turbidez valor", "NTU piscina 0005", ("max", 50, 40), 1),
                                                                ("N° retrolavados", "Retrolavados", None), ("Recuperación ΔP %", "Recuperación ΔP", ("min", 0.85, 0.9), 2)], "al"))


def finish(pg, height, slicer_names, card_names):
    pg.save([(a, b) for a in slicer_names for b in card_names], height=max(1080, int(height + 20)))
    import pages6
    pages6.isolate(pg.files, pg.pid)


def build(files, tpl):
    TPL.update(tpl)
    out = []

    # =========================================================== REPORTE DIARIO
    pid, name, _ = SCADA_PAGES[0]
    pg = Page(files, pid, name)
    S.header(pg, files, "Reporte diario · CPF-2 Rubiales", "Elija el día en el selector de fecha (un solo día). Planta, química inyectada, producción y observaciones", tpl)
    y = 150
    y, _ = row(pg, y, [(kcard("Producción reportada BOPD", "Crudo producido · BOPD", None, 0), "p1", 1), (kcard("Agua FWKO BWPD", "Agua separada FWKO · BWPD", None, 0), "p2", 1),
                       (kcard("Agua a flotación BWPD", "Agua a flotación · BWPD", None, 0), "p3", 1), (kcard("Natas skim BOPD", "Natas recuperadas · BOPD", None, 0), "p4", 1),
                       (kcard("BSW fiscalizado %", "BSW fiscalizado · KPI ≤ 0,5 %", ("max", 0.5, 0.4), 2), "p5", 1), (kcard("Puesta a punto h", "Fiscalización · KPI ≤ 12 h", ("max", 12, 10)), "p6", 1),
                       (kcard("Iny G&A valor", "G&A inyección · KPI ≤ 5", ("max", 5, 4)), "p7", 1), (kcard("Iny SST valor", "SST inyección · KPI ≤ 5", ("max", 5, 4)), "p8", 1)], h=104)
    cards_rd, y = diagram(files, pg, "rd_planta", screens4.planta, y=y, crop=1056)
    y = section(pg, y + 10, "Química inyectada en todos los puntos de aplicación", "Crudo y agua · por producto · GPD inyectado y ppm real frente al objetivo")
    y, _ = row(pg, y, [(table("Crudo · química por punto", [(C("Dim_Sistemas", "Producto"), "Producto"), (C("Dim_Sistemas", "Sistema"), "Punto"),
                                                            (M("Consumo químico GPD"), "GPD"), (M("PPM real"), "ppm real"), (M("PPM objetivo promedio"), "ppm objetivo"),
                                                            (M("Desviación PPM %"), "Desv. %")], colors=[(M("Desviación PPM %"), M("Color estado química"))] if "Color estado química" in S.MEAS_TABLE else ()), "tq1", 1),
                       (table("Agua · química por punto", [(C("Dim_Sistemas_Agua", "Producto corto"), "Producto"), (C("Dim_Sistemas_Agua", "Sistema"), "Punto"),
                                                           (M("Consumo químico GPD (agua)"), "GPD"), (M("PPM real (agua)"), "ppm real"), (M("PPM objetivo promedio (agua)"), "ppm objetivo"),
                                                           (M("Desviación PPM % (agua)"), "Desv. %")]), "tq2", 1)], h=460)
    y, _ = row(pg, y, [(chart("clusteredColumnChart", "Crudo · GPD por producto", (C("Dim_Sistemas", "Producto"), "Producto"), [(M("Consumo químico GPD"), "GPD")], legend=False), "gq1", 1),
                       (chart("clusteredColumnChart", "Agua · GPD por producto", (C("Dim_Sistemas_Agua", "Producto corto"), "Producto"), [(M("Consumo químico GPD (agua)"), "GPD")], legend=False, colors=2), "gq2", 1),
                       (chart("clusteredColumnChart", "BSW por etapa del día (%, log) · KPI 0,5 %", (C("Etapas_Crudo", "Etapa"), "Etapa"), [(M("BSW etapa %"), "BSW")], log=True, legend=False,
                              sort=(C("Etapas_Crudo", "Orden"), "Ascending"), colors=1, extra=reflines(BSWL)), "gq3", 1),
                       (chart("clusteredColumnChart", "O/W por etapa del día (ppm, log) · KPI iny 5", (C("Dim_Muestras_Agua", "Grupo"), "Etapa"), [(M("O/W promedio ppm"), "O/W")], log=True,
                              legend=False, sort=(C("Dim_Muestras_Agua", "Orden grupo"), "Ascending"), extra=reflines((5, "KPI iny 5", RED))), "gq4", 1)], h=300)
    y = section(pg, y, "Novedades operativas del día", "Lo que se registró en el Excel (Calidad_Crudo › Novedades operativas y comentarios; interfases › observaciones) para la fecha elegida")
    y, _ = row(pg, y, [(table("Novedades operativas registradas", [(C("Calidad_Crudo", "Fecha"), "Fecha"), (C("Calidad_Crudo", "Novedades Operativas"), "Novedad operativa"),
                                                                   (C("Calidad_Crudo", "Comentarios"), "Comentarios")]), "nov", 3, not_blank("Calidad_Crudo", "Novedades Operativas", "nov")),
                       (table("Observaciones de interfases y perfiles", [(C("tInterfasesTanques", "Tanque"), "Tanque"), (C("tInterfasesTanques", "Observaciones"), "Observación")]), "obsx", 2,
                        not_blank("tInterfasesTanques", "Observaciones", "obsx"))], h=300)
    finish(pg, y, [], cards_rd)
    out.append(pid)

    # =========================================================== PLANTA
    pid, name, _ = SCADA_PAGES[1]
    pg = Page(files, pid, name)
    S.header(pg, files, "SCADA · Planta CPF-2", "Crudo y agua en un solo diagrama · cada número es una tarjeta en vivo: verde en rango, ámbar atención, rojo fuera de KPI", tpl)
    cards, y = diagram(files, pg, "planta", screens4.planta, crop=1056)
    import pages6, model_ext
    y, _ = pages6.selector(pg, y + 10, None, "pl")
    y = section(pg, y + 10, "Tendencias de carga y calidad", "Filtre por fecha en el encabezado")
    y, _ = row(pg, y, [(chart("lineClusteredColumnComboChart", "Carga diaria: agua FWKO y a flotación (BWPD) vs crudo (BOPD)", F,
                              [(M("Agua FWKO BWPD"), "Agua FWKO"), (M("Agua a flotación BWPD"), "A flotación")], y2=[(M("Producción reportada BOPD"), "Crudo BOPD")], labels=False), "carga", 3),
                       (chart("clusteredColumnChart", "BSW por etapa (%, log) · KPI 0,5 %", (C("Etapas_Crudo", "Etapa"), "Etapa"), [(M("BSW etapa %"), "BSW")],
                              log=True, legend=False, sort=(C("Etapas_Crudo", "Orden"), "Ascending"), colors=1, extra=reflines(BSWL)), "etapas", 2)])
    y, _ = row(pg, y, [(chart("clusteredColumnChart", "Remoción de O/W por etapa (ppm, log)", (C("Dim_Muestras_Agua", "Grupo"), "Etapa"), [(M("O/W promedio ppm"), "O/W")],
                              log=True, legend=False, sort=(C("Dim_Muestras_Agua", "Orden grupo"), "Ascending"), extra=reflines((5, "KPI iny 5", RED), (1, "KPI vert 1", AMBER))), "rem", 1),
                       (chart("lineChart", "BSW a lo largo del sistema (%) · KPI 0,5 %", F, [(M("Valor serie calidad crudo"), "BSW")], series=(C("Serie_Calidad_Crudo", "Serie"), "Etapa"),
                              labels=False, log=True, extra=reflines(BSWL)), "sist", 1),
                       (chart("lineChart", "Temperatura del crudo en almacenamiento (°F)", F, [(M("Average Temperatura"), "°F")], labels=False, legend=False), "temp", 1)])
    finish(pg, y, [], cards)
    out.append(pid)

    # =========================================================== CRUDO
    pid, name, _ = SCADA_PAGES[2]
    pg = Page(files, pid, name)
    S.header(pg, files, "SCADA · Deshidratación de crudo", "Valores en vivo sobre el diagrama · debajo: alertas, tiempos de residencia y análisis por equipo, tanque y punto de inyección", tpl)
    cards, y = diagram(files, pg, "crudo", screens.crudo, covers=crudo_covers())
    import pages6, model_ext
    y, _ = pages6.selector(pg, y + 10, model_ext.TIPOS_CRUDO, "cr")
    y = section(pg, y + 10, "Alertas de BSW contra KPI", "FWKO → TK cabeza 1: rojo > 25 % (no debe entrar a TK cabeza), ámbar > 20 % · TK cabeza ≤ 8 % · tratadores ≤ 1,5 % · fiscalizado ≤ 0,5 %")
    fw = []
    for i in range(1, 6):
        fw.append((kcard("BSW rebose %", f"FWKO {i} → TK cabeza 1 · BSW %", ("max", 25, 20)), f"fw{i}", 1, in_filter("Reboses", "Equipo", [f"REBOSE FWKO {i}"])))
    y, fwn = row(pg, y, fw, h=96)
    y, sysn = row(pg, y, [(kcard("BSW salida FWKO %", "Sistema · salida FWKO %", ("max", 25, 20)), "s1", 1), (kcard("BSW tanques de cabeza %", "TK cabeza · %", ("max", 8, 6)), "s2", 1),
                          (kcard("BSW salida tratadores %", "Salida tratadores · %", ("max", 1.5, 1.0), 2), "s3", 1), (kcard("BSW fiscalizado %", "Fiscalizado · KPI 0,5 %", ("max", 0.5, 0.4), 2), "s4", 1),
                          (kcard("Puesta a punto h", "Fiscalización · KPI 12 h", ("max", 12, 10)), "s5", 1), (kcard("Emulsion Prom", "Emulsión almacenamiento · %", ("max", 0.5, 0.4), 2), "s6", 1)], h=96)
    y = section(pg, y, "Tiempos de residencia", "TK cabeza: columna de crudo (nivel − colchón) × volumen útil / altura ÷ producción · almacenamiento: llenado + fiscalización. "
                                               "FWKO y tratadores: el Excel no trae nivel de interfase ni volumen; agregue esas columnas para calcularlos")
    y, resn = row(pg, y, [(vcalc_table("Residencia por tanque (cálculo en la tabla)",
                                        [(C("Tanque", "Tanque"), "Tanque"), (M("Nivel total ft"), "Nivel ft"), (M("Colchon Agua ft"), "Colchón ft"),
                                         ({"Aggregation": {"Expression": C("Tanque", "Volumen útil (bbl)"), "Function": 4}}, "Vol útil bbl"),
                                         ({"Aggregation": {"Expression": C("Tanque", "Altura útil (ft)"), "Function": 4}}, "Altura ft"),
                                         (M("Producción reportada BOPD"), "BOPD"), (M("Tiempo llenado h"), "Llenado h"), (M("Puesta a punto h"), "Fiscalización h")],
                                        [("Crudo en tanque bbl", "([Nivel ft] - [Colchón ft]) * DIVIDE([Vol útil bbl], [Altura ft])"),
                                         ("tR a carga actual h", "DIVIDE(([Nivel ft] - [Colchón ft]) * DIVIDE([Vol útil bbl], [Altura ft]) * 24, [BOPD])"),
                                         ("tR almacenamiento h", "[Llenado h] + [Fiscalización h]")]), "tres", 3,
                           in_filter("Tanque", "Tanque", ["TK CABEZA 1", "TK-103", "TK-203", "TK-303"])),
                          (chart("clusteredColumnChart", "Fiscalización por tanque: llenado y puesta a punto (h) · KPI 12 h", (C("Tanque", "Tanque"), "Tanque"),
                                 [(M("Tiempo llenado h"), "Llenado h"), (M("Puesta a punto h"), "Fiscalización h")], extra=reflines((12, "KPI 12 h", RED))), "tfis", 2,
                           in_filter("Tanque", "Tanque", ["TK-103", "TK-203", "TK-303"])),
                          (kcard("Tiempo residencia skim h", "Skim tanks · tR h (natas)", None), "tskim", 1)], h=230)
    y = note(pg, y, "Interfase de los FWKO", "Sin medición en el Excel (las hojas de interfases solo traen TK cabeza, almacenamiento y skims). "
             "Para el bullet de interfase (mm) por FWKO agregue en 'tInterfasesTanques' filas FWKO 1–5 con 'Interfase emulsión / agua' y su volumen en la hoja Tanque: "
             "este tablero los toma sin cambios.", 70)
    y = section(pg, y, "Análisis por equipo, tanque y punto de inyección", "Los selectores filtran solo las gráficas de abajo (el diagrama siempre muestra la planta completa)")
    y, sl = slicers(pg, y, [(C("Reboses", "Equipo"), "Equipo: FWKO 1–5, TK cabeza, tratadores", False),
                            (C("Tanque", "Tanque"), "Tanque: TK cabeza 1, TK-103/203/303", False, in_filter("Tanque", "Tanque", ["TK CABEZA 1", "TK-103", "TK-203", "TK-303"])),
                            (C("Serie_Calidad_Crudo", "Serie"), "Etapa / tanque de almacenamiento", False),
                            (C("Dim_Sistemas", "Sistema"), "Punto de inyección", False), (C("Dim_Sistemas", "Producto"), "Producto", False)])
    y, _ = row(pg, y, [(chart("lineChart", "BSW del equipo elegido por hora (%, log) · KPI 0,5 %", (C("Reboses", "FechaHora"), "Fecha y hora"), [(M("BSW rebose %"), "BSW")],
                              series=(C("Reboses", "Equipo"), "Equipo"), labels=False, log=True, extra=reflines(BSWL, (25, "Máx. entrada TK cabeza 25 %", AMBER))), "bswh", 3),
                       (chart("clusteredColumnChart", "BSW y emulsión por equipo (%)", (C("Reboses", "Equipo"), "Equipo"),
                              [(M("BSW rebose %"), "BSW %"), (M("Emulsión rebose %"), "Emulsión %")], labels=False, extra=reflines((25, "Máx. FWKO 25 %", AMBER))), "bsweq", 2)])
    y, _ = row(pg, y, [(chart("lineChart", "BSW a lo largo del sistema: FWKO, TK cabeza, tratadores y TK 103/203/303 (%) · KPI 0,5 %", F,
                              [(M("Valor serie calidad crudo"), "BSW")], series=(C("Serie_Calidad_Crudo", "Serie"), "Etapa"), labels=False, log=True, extra=reflines(BSWL)), "sist", 1),
                       (chart("lineChart", "Perfil del tanque: BSW tope, medio y fondo (%) · KPI 0,5 %", (C("tPerfilCrudo", "FechaHora"), "Fecha y hora"),
                              [(M("BSW Tope"), "Tope"), (M("BSW Medio"), "Medio"), (M("BSW Fondo"), "Fondo")], labels=False, colors=1, extra=reflines(BSWL)), "perfil", 1),
                       (chart("lineClusteredColumnComboChart", "Interfases del tanque: nivel (ft) vs colchón (ft) y emulsión (in)", (C("tInterfasesTanques", "FechaHora"), "Fecha y hora"),
                              [(M("Nivel total ft"), "Nivel ft")], y2=[(M("Colchon Agua ft"), "Colchón ft"), (M("Emulsion Tanque in"), "Emulsión in")], labels=False, colors=2), "interf", 1)])
    y, _ = row(pg, y, [(chart("lineClusteredColumnComboChart", "Punto de inyección: consumo (GPD) y ppm real vs objetivo", F, [(M("Consumo químico GPD"), "GPD")],
                              y2=[(M("PPM real"), "ppm real"), (M("PPM objetivo promedio"), "ppm objetivo")], labels=False, colors=2), "dosis", 1),
                       (chart("clusteredColumnChart", "Producto aplicado por punto (ppm real vs objetivo)", (C("Dim_Sistemas", "Sistema"), "Punto"),
                              [(M("PPM real"), "ppm real"), (M("PPM objetivo promedio"), "ppm objetivo")], labels=False, colors=1), "prodp", 1),
                       (chart("lineClusteredColumnComboChart", "Fiscalización por recibo: llenado y puesta a punto (h) vs BSW lab (%)", (C("Calidad_Crudo", "Recibo"), "Recibo"),
                              [(M("Tiempo llenado h"), "Llenado h"), (M("Puesta a punto h"), "Fiscalización h")], y2=[(M("BSW fiscalizado %"), "BSW lab")], labels=False,
                              extra=reflines((12, "KPI 12 h", RED))), "recibo", 1)])
    finish(pg, y, sl, cards + fwn + sysn + resn)
    out.append(pid)

    # =========================================================== AGUA
    pid, name, _ = SCADA_PAGES[3]
    pg = Page(files, pid, name)
    S.header(pg, files, "SCADA · Tratamiento de agua", "FWKO → skim → flotación → filtros → piscina 0005 (0002 y 0004 fuera de servicio) · KPI inyección G&A ≤ 5, SST ≤ 5, NTU ≤ 50", tpl)
    cards, y = diagram(files, pg, "agua", screens.agua, covers=agua_covers())
    import pages6, model_ext
    y, _ = pages6.selector(pg, y + 10, model_ext.TIPOS_AGUA, "ag")
    y = section(pg, y + 10, "KPI de inyección (piscina 0005) y remoción", "Rojo fuera de KPI · ámbar ≥ 80 % del límite")
    y, kn = row(pg, y, [(kcard("Iny G&A valor", "G&A inyección · ≤ 5 ppm", ("max", 5, 4)), "k1", 1), (kcard("Iny SST valor", "SST inyección · ≤ 5 ppm", ("max", 5, 4)), "k2", 1),
                        (kcard("Iny turbidez valor", "Turbidez inyección · ≤ 50 NTU", ("max", 50, 40)), "k3", 1), (kcard("O/W promedio ppm", "O/W promedio · ppm", None), "k4", 1),
                        (kcard("Remocion OW %", "Remoción O/W skim · %", None), "k5", 1)], h=96)
    y = section(pg, y, "Análisis por equipo, punto de aplicación y producto", "Los selectores filtran solo las gráficas (no el diagrama)")
    y, sl = slicers(pg, y, [(C("Dim_Muestras_Agua", "Equipo muestra"), "Equipo: FWKO, skim, tren, filtro, piscina", False),
                            (C("Tanque", "Tanque"), "Skim tank", False, in_filter("Tanque", "Tanque", ["SKIM 1", "SKIM 2", "SKIM 3", "SKIM 4"])),
                            (C("Dim_Sistemas_Agua", "Sistema"), "Punto de aplicación", False), (C("Dim_Sistemas_Agua", "Producto corto"), "Tipo de producto", False)])
    y, _ = row(pg, y, [(chart("clusteredColumnChart", "Tren por tren: O/W entrada vs salida (ppm)", (C("Dim_Muestras_Agua", "Equipo muestra"), "Equipo"), [(M("O/W promedio ppm"), "O/W")],
                              series=(C("Dim_Muestras_Agua", "Posición"), "Posición"), labels=False, extra=reflines((5, "KPI iny 5", RED))), "tren", 3,
                        in_filter("Dim_Muestras_Agua", "Grupo", ["ENTRADA TRENES", "TRENES DE FLOTACIÓN"])),
                       (chart("clusteredColumnChart", "Skim por skim: O/W (ppm)", (C("Dim_Muestras_Agua", "Equipo muestra"), "Skim"), [(M("O/W promedio ppm"), "O/W")],
                              series=(C("Dim_Muestras_Agua", "Posición"), "Posición"), labels=False), "skimow", 2,
                        in_filter("Dim_Muestras_Agua", "Grupo", ["SKIM TANKS", "FWKO"]))])
    y, _ = row(pg, y, [(chart("lineChart", "O/W del equipo elegido: entrada vs salida (ppm)", F, [(M("O/W promedio ppm"), "O/W")], series=(C("Dim_Muestras_Agua", "Posición"), "Posición"),
                              labels=False, extra=reflines((5, "KPI iny 5", RED))), "owpos", 1),
                       (chart("lineChart", "Skim elegido: nata, aceite libre y emulsión (in)", (C("tInterfasesSkim", "FechaHora"), "Fecha y hora"),
                              [(M("Nata Total in"), "Nata"), (M("Aceite Libre Skim in"), "Aceite libre"), (M("Emulsion Skim in"), "Emulsión")], labels=False, colors=1), "skim", 1),
                       (chart("lineChart", "Piscina 0005: SST (ppm) y NTU · KPI SST 5 · NTU 50", F, [(M("Iny SST valor"), "SST"), (M("Iny turbidez valor"), "NTU"), (M("Iny G&A valor"), "G&A")],
                              labels=False, extra=reflines((5, "KPI 5 ppm", RED), (50, "KPI NTU 50", AMBER))), "pisc", 1)])
    y, _ = row(pg, y, [(chart("clusteredColumnChart", "Producto vs punto de aplicación: ppm real vs referencia", (C("Dim_Sistemas_Agua", "Sistema"), "Punto"),
                              [(M("PPM real (agua)"), "ppm real"), (M("PPM objetivo promedio (agua)"), "ppm referencia")], labels=False), "prodp", 3),
                       (chart("lineChart", "Punto / producto elegido: ppm real vs referencia", F, [(M("PPM real (agua)"), "ppm real"), (M("PPM objetivo promedio (agua)"), "ppm referencia")],
                              labels=False), "dosis", 2)])
    y = section(pg, y, "Química consumida en retrolavados y proyección", "Consumo de remojo por día y por tren; proyección = galones por retrolavado × retrolavados por día (cálculo en la tabla)")
    y, rn = row(pg, y, [(kcard("Química remojo gal", "Química de remojo · gal (periodo)", None, 0), "r1", 1), (kcard("Química por retrolavado gal", "Por retrolavado · gal", None), "r2", 1),
                        (kcard("Retrolavados por día", "Retrolavados por día", None), "r3", 1), (kcard("Costo química USD", "Costo química · USD", None, 0), "r4", 1)], h=96)
    y, _ = row(pg, y, [(chart("clusteredColumnChart", "Química de remojo por día (gal)", F, [(M("Química remojo gal"), "gal")], legend=False, labels=False, colors=3), "rq1", 3),
                       (vcalc_table("Proyección de química de retrolavado por tren",
                                    [(C("Retrolavados", "Tren"), "Tren"), (M("Química remojo gal"), "Consumido gal"), (M("Química por retrolavado gal"), "gal/retro"),
                                     (M("Retrolavados por día"), "Retros/día")],
                                    [("Proyección gal/día", "[gal/retro] * [Retros/día]"), ("Proyección 7 d gal", "[gal/retro] * [Retros/día] * 7"),
                                     ("Proyección 30 d gal", "[gal/retro] * [Retros/día] * 30")]), "rq2", 3)])
    finish(pg, y, sl, cards + kn + rn)
    out.append(pid)

    # =========================================================== RETROLAVADOS
    pid, name, _ = SCADA_PAGES[4]
    pg = Page(files, pid, name)
    S.header(pg, files, "SCADA · Retrolavados", "Filtros A/B/C de los trenes 1–21 (el Excel trae datos de los trenes 14–21; los demás muestran —) · eficiencia y química", tpl)
    cards, y = diagram(files, pg, "retro", screens2.retro, min_fs=10, nzero=True, covers=[
        (20, 684, 560, 200, chart("clusteredColumnChart", "Eficiencia: recuperación de ΔP por tren (%) · KPI ≥ 85 %", (C("Retrolavados", "Tren"), "Tren"),
                                  [(M("Recuperación ΔP %"), "Recuperación")], legend=False, sort=(C("Retrolavados", "Tren"), "Ascending"),
                                  extra={"dataPoint": gradient(M("Recuperación ΔP %"), 0.75, 0.85, 0.95)}), "efi"),
        (596, 684, 560, 200, chart("clusteredColumnChart", "Química de remojo por retrolavado (gal) por tren", (C("Retrolavados", "Tren"), "Tren"),
                                   [(M("Química por retrolavado gal"), "gal")], legend=False, sort=(C("Retrolavados", "Tren"), "Ascending"), colors=1), "qui")] +
        alarm_panel(1172, 664, 408, 200, "RESUMEN", [("Filtros retrolavados", "Filtros retrolavados", None), ("Química remojo gal", "Galones de remojo", None),
                                                     ("ΔP recuperado por galón", "psi por galón", None, 2), ("ΔP antes promedio psi", "ΔP antes (psi)", ("max", 15, 13), 1),
                                                     ("ΔP después promedio psi", "ΔP después (psi)", ("max", 5, 4), 1), ("Recuperación ΔP %", "Recuperación ΔP", ("min", 0.85, 0.9), 2)], "al"))
    y = section(pg, y + 10, "Análisis por tren y filtro", "Los selectores filtran solo las gráficas")
    y, sl = slicers(pg, y, [(C("Retrolavados", "Tren"), "Tren", False), (C("Retrolavados", "Filtro"), "Filtro", False), (C("Retrolavados", "Lado"), "Lado (A/B/C)", False)])
    y, _ = row(pg, y, [(chart("clusteredColumnChart", "Eficiencia: recuperación de ΔP por tren · KPI ≥ 85 %", (C("Retrolavados", "Tren"), "Tren"), [(M("Recuperación ΔP %"), "Recuperación")],
                              legend=False, sort=(C("Retrolavados", "Tren"), "Ascending"), extra={"dataPoint": gradient(M("Recuperación ΔP %"), 0.75, 0.85, 0.95)}), "efi", 1),
                       (chart("clusteredColumnChart", "Eficiencia química: psi recuperados por galón por tren", (C("Retrolavados", "Tren"), "Tren"), [(M("ΔP recuperado por galón"), "psi/gal")],
                              legend=False, sort=(C("Retrolavados", "Tren"), "Ascending"), colors=2), "pg", 1),
                       (chart("lineChart", "ΔP antes y después de cada retrolavado (psi)", (C("Retrolavados", "FechaHora"), "Fecha y hora"),
                              [(M("ΔP antes promedio psi"), "Antes"), (M("ΔP después promedio psi"), "Después")], labels=False,
                              extra=reflines((15, "Setpoint 15 psi", RED), (3, "Lecho limpio 3 psi", GREEN))), "dp", 1)])
    y, _ = row(pg, y, [(chart("clusteredBarChart", "Recuperación de ΔP por filtro · KPI ≥ 85 %", (C("Retrolavados", "Filtro"), "Filtro"), [(M("Recuperación ΔP %"), "Recuperación")],
                              legend=False, sort=(M("Recuperación ΔP %"), "Ascending"), extra={"dataPoint": gradient(M("Recuperación ΔP %"), 0.75, 0.85, 0.95)}), "rec", 1),
                       (chart("lineClusteredColumnComboChart", "Química por retrolavado (gal) y remojo (min)", F, [(M("Química por retrolavado gal"), "Química gal")],
                              y2=[(M("Remojo promedio min"), "Remojo min")], labels=False, colors=3), "quim", 1),
                       (scatter("Remojo (min) vs recuperación ΔP por evento (tamaño = química)", (C("Retrolavados", "Evento"), "Evento"),
                                (M("Remojo promedio min"), "Remojo min"), (M("Recuperación ΔP %"), "Recuperación"), (M("Química remojo gal"), "Química gal")), "disp", 1)], h=380)
    finish(pg, y, sl, cards)
    out.append(pid)

    # =========================================================== INVENTARIO
    pid, name, _ = SCADA_PAGES[5]
    pg = Page(files, pid, name)
    S.header(pg, files, "SCADA · Inventario de química", "Un tote por punto: días de stock a dosis programada y galones en piso (verde ≥ 5 d · ámbar 2–5 d · rojo < 2 d)", tpl)
    cards, y = diagram(files, pg, "inventario", screens2.inventario, nzero=True, cover_fn=tote_covers, covers=[
        (560, 14, 196, 58, mini("Puntos en alerta", "PUNTOS EN ALERTA · CRUDO", ("max", 0.5, 0.1), 0, 20), "alc"),
        (766, 14, 196, 58, mini("Puntos en alerta (agua)", "PUNTOS EN ALERTA · AGUA", ("max", 0.5, 0.1), 0, 20), "ala"),
        (972, 14, 196, 58, mini("Menor días de stock piso", "MENOR STOCK EN PISO (d)", ("min", 2, 5), 0, 20), "mnd"),
        (1000, 440, 580, 205, chart("clusteredBarChart", "Bodega · existencias por producto · crudo (gal)", (C("Dim_Puntos", "Producto"), "Producto"),
                                    [(M("Existencias bodega gal"), "gal")], legend=False, colors=1), "bodc"),
        (1000, 655, 580, 205, chart("clusteredBarChart", "Bodega · existencias por producto · agua (gal)", (C("Dim_Puntos_Agua", "Producto"), "Producto"),
                                    [(M("Existencias bodega gal (agua)"), "gal")], legend=False, colors=5), "boda")])
    y = section(pg, y + 10, "Análisis por punto de aplicación", "Los selectores filtran solo las gráficas")
    y, sl = slicers(pg, y, [(C("Dim_Puntos", "Punto"), "Punto (crudo)", False), (C("Dim_Puntos", "Producto"), "Producto (crudo)", False),
                            (C("Dim_Puntos_Agua", "Punto"), "Punto (agua)", False), (C("Dim_Puntos_Agua", "Producto"), "Producto (agua)", False)])
    y, _ = row(pg, y, [(chart("lineChart", "Existencias en piso (gal)", F, [(M("Existencias piso gal"), "Crudo"), (M("Existencias piso gal (agua)"), "Agua")], labels=False), "exist", 1),
                       (chart("lineChart", "Consumo inyectado vs dosis programada (GPD)", F, [(M("Consumo promedio GPD"), "Inyectado crudo"), (M("Dosis programada GPD"), "Programado crudo"),
                                                                                          (M("Consumo promedio GPD (agua)"), "Inyectado agua"), (M("Dosis programada GPD (agua)"), "Programado agua")],
                              labels=False), "cons", 1)])
    y, _ = row(pg, y, [(chart("clusteredBarChart", "Proyección de alertas · días de stock en piso · crudo (rojo ≤ 2, ámbar ≤ 5)", (C("Dim_Puntos", "Punto"), "Punto"),
                              [(M("Días de stock piso exacto"), "Días")], legend=False, sort=(M("Días de stock piso exacto"), "Ascending"),
                              extra={"dataPoint": gradient(M("Días de stock piso exacto"), 2, 5, 10)}), "pac", 1),
                       (chart("clusteredBarChart", "Proyección de alertas · días de stock en piso · agua (rojo ≤ 2, ámbar ≤ 5)", (C("Dim_Puntos_Agua", "Punto"), "Punto"),
                              [(M("Días de stock piso exacto (agua)"), "Días")], legend=False, sort=(M("Días de stock piso exacto (agua)"), "Ascending"),
                              extra={"dataPoint": gradient(M("Días de stock piso exacto (agua)"), 2, 5, 10)}), "paa", 1)], h=560)
    y, _ = row(pg, y, [(vcalc_table("Días de stock a consumo inyectado · crudo (cálculo en la tabla)", [(C("Dim_Puntos", "Punto"), "Punto"), (M("Existencias piso gal"), "Piso gal"),
                                    (M("Consumo promedio GPD"), "Inyectado GPD"), (M("Días de stock piso exacto"), "Días a dosis prog.")],
                                    [("Días a consumo real", "DIVIDE([Piso gal], [Inyectado GPD])")]), "dcr", 1),
                       (vcalc_table("Días de stock a consumo inyectado · agua (cálculo en la tabla)", [(C("Dim_Puntos_Agua", "Punto"), "Punto"), (M("Existencias piso gal (agua)"), "Piso gal"),
                                    (M("Consumo promedio GPD (agua)"), "Inyectado GPD"), (M("Días de stock piso exacto (agua)"), "Días a dosis prog.")],
                                    [("Días a consumo real", "DIVIDE([Piso gal], [Inyectado GPD])")]), "dar", 1),
                       (clone(files, "f2a3b4c5d6e7f8a9b0c1", find(files, "f2a3b4c5d6e7f8a9b0c1", lambda v, t: v["visualType"] == "clusteredColumnChart" and "Galones tanqueados" in t),
                              title="Galones tanqueados por semana"), "sem", 1)], h=420)
    finish(pg, y, sl, cards)
    out.append(pid)
    return out
