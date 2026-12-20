"""SCADA histórico (todo el sistema de crudo y agua en el día y la hora que se elija, frente al histórico, con alertas)
y página de obtención de detalles «Detalle de equipo» (gráficas por hora y por fecha del equipo elegido en el SCADA).

Modelo: model_ext.py (Hora_Dia, Dim_Equipo, columnas «Hora del día», LB_Alertas -> Calendario). Medidas: lb_measures.py."""
import copy, json
import sections as S
from sections import C, M, lit, s, solid, chart, Page, RED, INK, DIM, P, vid, container
from pages2 import table, slicer, reflines, AMBER, GREEN
from scada_native_pages import section, row, note, in_filter, kcard, diagram, stext, TPL
import pages5
from pages5 import AG, AVG, SUM, MAX, pchart, ov, DI, BA, AL
import model_ext
import screens4

HIST = ("hs01scadahistorico01", "SCADA histórico · Sistema completo", "SCADA hist.")
DETALLE = ("dt01detalleequipo001", "Detalle de equipo", "Detalle equipo")
PAGES = [HIST]                      # en la navegación; el detalle se abre desde el botón o con clic derecho > Obtener detalles
EQ, HD, CAL = "Dim_Equipo", "Hora_Dia", "Calendario"
HORA = (C(HD, "Etiqueta"), "Hora")
FECHA = (C(CAL, "Fecha"), "Fecha")
SORT_H = (C(HD, "Orden"), "Ascending")
BSWL = (0.5, "KPI BSW 0,5 %", RED)
_ISOLATE = {}


# ----------------------------------------------------------------------------- piezas
def range_slicer(pg, x, y, w, h, key, header="Fecha (rango o un solo día)"):
    """Selector de fecha tipo «Entre» (mismo formato que el del encabezado), sin fechas fijas."""
    c = copy.deepcopy(TPL["fecha"])
    pg.z += 100
    c["name"] = vid(pg.pid, key)
    c["position"] = {"x": x, "y": y, "z": pg.z, "height": h, "width": w, "tabOrder": pg.z}
    c["visual"]["objects"].pop("general", None)
    d = c["visual"]["objects"].get("data", [{}])[0].get("properties", {})
    d.pop("startDate", None); d.pop("endDate", None)
    c["visual"]["objects"]["header"] = [{"properties": {"text": s(header), "bold": lit("true"), "textSize": lit("12D"), "fontColor": solid(INK)}}]
    c["visual"].pop("syncGroup", None)
    pg.files[P + f"{pg.pid}/visuals/{c['name']}/visual.json"] = json.dumps(c, ensure_ascii=False).encode()
    return c["name"]


def slicer_line(pg, y, items, h=66, x0=20, x1=1900, gap=12, key="hs"):
    """items: [(campo, encabezado, selección única, ancho relativo[, filtro])]"""
    tot = sum(it[3] for it in items)
    avail = x1 - x0 - gap * (len(items) - 1)
    x, names = x0, []
    for i, it in enumerate(items):
        w = int(avail * it[3] / tot)
        if it[0] == "RANGO":
            names.append(range_slicer(pg, x, y, w, h, f"{key}{i}", it[1]))
        else:
            names.append(pg.add(slicer(TPL["fase"], it[0], it[1], it[2]), x, y, w, h, f"{key}{i}", it[4] if len(it) > 4 else None))
        x += w + gap
    return y + h + 12, names


def banner(measure, color_measure, title):
    """Mensaje de alerta en texto grande y con el color del nivel (tabla de una celda: el texto se ajusta)."""
    v = table(title, [(M(measure), title)])
    v["objects"]["columnHeaders"] = [{"properties": {"show": lit("false")}}]
    v["objects"]["values"] = [{"properties": {"fontSize": lit("15D"), "wordWrap": lit("true"), "fontColor": {"solid": {"color": {"expr": M(color_measure)}}},
                                              "backColor": solid("#FFFFFF")}},
                              {"properties": {"fontColor": {"solid": {"color": {"expr": M(color_measure)}}}},
                               "selector": {"data": [{"dataViewWildcard": {"matchingOption": 1}}], "metadata": S.ref(M(measure))}}]
    v["objects"]["grid"] = [{"properties": {"textSize": lit("15D"), "rowPadding": lit("8D"), "gridHorizontal": lit("false"), "gridVertical": lit("false")}}]
    v["visualContainerObjects"]["title"][0]["properties"]["fontColor"] = solid(DIM)
    return v


def drill_button(text_on, text_off):
    """Botón de obtención de detalles: se activa al elegir un equipo (fila de la tabla o punto de una gráfica con Equipo)."""
    st = lambda sid, props: {"properties": props, "selector": {"id": sid}}
    return {"visualType": "actionButton",
            "objects": {"icon": [st("default", {"shapeType": lit("'rightArrow'"), "show": lit("true"), "lineColor": solid("#FFFFFF")}),
                                 st("disabled", {"lineColor": solid("#6D6E71")})],
                        "outline": [st("default", {"show": lit("false")})],
                        "fill": [st("default", {"show": lit("true"), "fillColor": solid(RED), "transparency": lit("0D")}),
                                 st("hover", {"fillColor": solid("#7F0000")}), st("disabled", {"fillColor": solid("#E6E7E8")})],
                        "text": [st("default", {"show": lit("true"), "text": s(text_on), "fontColor": solid("#FFFFFF"), "fontSize": lit("14D"), "bold": lit("true")}),
                                 st("disabled", {"text": s(text_off), "fontColor": solid("#6D6E71")})]},
            "visualContainerObjects": {"visualLink": [{"properties": {"show": lit("true"), "type": lit("'Drillthrough'"), "drillthroughSection": s(DETALLE[0])}}],
                                       "background": [{"properties": {"show": lit("false")}}], "border": [{"properties": {"show": lit("false")}}],
                                       "dropShadow": [{"properties": {"show": lit("false")}}]},
            "drillFilterOtherVisuals": True}


def back_button():
    v = drill_button("◂ Volver al SCADA", "◂ Volver")
    v["objects"]["icon"] = [{"properties": {"shapeType": lit("'leftArrow'"), "show": lit("false")}, "selector": {"id": "default"}}]
    v["objects"]["fill"][0]["properties"]["fillColor"] = solid(INK)
    v["visualContainerObjects"]["visualLink"] = [{"properties": {"show": lit("true"), "type": lit("'Back'")}}]
    return v


def selector(pg, y, tipos, tag):
    """Tabla de equipos + botón «Ver gráfica»: clic en un equipo (FWKO, tratador, tanque, skim, tren…) y el botón abre
    sus gráficas por hora y por fecha. La tabla no filtra el diagrama (queda aislada)."""
    y = section(pg, y, "Equipos · ver la gráfica de un equipo",
                "1) Haga clic en el equipo de la tabla (FWKO, tratador, tanque, skim, tren)  2) pulse «Ver gráfica del equipo»  · también: clic derecho sobre el equipo > Obtener detalles > Detalle de equipo")
    cols = [(C(EQ, "Equipo"), "Equipo"), (C(EQ, "Tipo"), "Tipo"), (M("Eq estado"), "Alerta vs histórico"), (M("BSW rebose %"), "BSW salida %"),
            (M("O/W promedio ppm"), "O/W ppm"), (M("Eq espesor emulsión mm"), "Emulsión mm"), (M("Eq temperatura °F"), "Temp °F"), (M("Colchon Agua ft"), "Colchón ft")]
    t = table("Equipos de la planta (clic para elegir)", cols, sort=(C(EQ, "Orden"), "Ascending"))
    t["objects"]["values"].append({"properties": {"fontColor": {"solid": {"color": {"expr": M("Eq color alerta")}}}},
                                   "selector": {"data": [{"dataViewWildcard": {"matchingOption": 1}}], "metadata": S.ref(M("Eq estado"))}})
    flt = in_filter(EQ, "Tipo", tipos) if tipos else None
    tn = pg.add(t, 20, y, 1440, 300, tag + "eqtab", flt)
    bn = pg.add(drill_button("Ver gráfica del equipo", "Elija un equipo en la tabla"), 1480, y, 420, 90, tag + "eqbtn")
    pg.add(stext("Qué muestra la gráfica", "Comportamiento del equipo hora por hora en el día elegido y día por día en el rango de fechas: "
                 "interfases y temperatura (Power App), BSW de salida, O/W y SST del agua, perfil del tanque, y su histórico 2020 · 2022 · 2026 con alertas.", 12),
           1480, y + 100, 420, 200, tag + "eqtxt")
    _ISOLATE.setdefault(pg.pid, []).append(tn)
    return y + 300 + 14, [tn, bn]


def isolate(files, pid):
    """La tabla de equipos no filtra el resto de la página (solo sirve para elegir el equipo del botón)."""
    src = _ISOLATE.get(pid)
    if not src:
        return
    key = P + f"{pid}/page.json"
    page = json.loads(files[key])
    vis = {n.split("/")[-2] for n in files if n.startswith(P + f"{pid}/visuals/") and n.endswith("visual.json")}
    inter = page.get("visualInteractions", [])
    have = {(i["source"], i["target"]) for i in inter}
    inter += [{"source": a, "target": b, "type": "NoFilter"} for a in src for b in sorted(vis) if b != a and (a, b) not in have]
    page["visualInteractions"] = inter
    files[key] = json.dumps(page, ensure_ascii=False).encode()


def hour_chart(vtype, title, ys, series=None, y2=None, log=False, extra=None, colors=0):
    return chart(vtype, title, HORA, ys, y2=y2, series=series, labels=False, log=log, sort=SORT_H, extra=extra, colors=colors)


def day_chart(vtype, title, ys, series=None, y2=None, log=False, extra=None, colors=0):
    return chart(vtype, title, FECHA, ys, y2=y2, series=series, labels=False, log=log, extra=extra, colors=colors)


# ----------------------------------------------------------------------------- páginas
def build(files, tpl):
    TPL.update(tpl)
    ids = []

    # ================================================================== SCADA HISTÓRICO
    pid, name, _ = HIST
    pg = Page(files, pid, name)
    y = pages5.header(pg, "SCADA histórico · crudo y agua en el día y la hora que elija",
                      "Mismo SCADA de la planta con los datos del día elegido (2022 Alberta, 2026 o prueba) · alertas cuando la prueba sale del rango histórico y el día histórico en que el sistema se comportó igual")
    y, sl = slicer_line(pg, y, [("RANGO", "Fecha (rango; un solo día = misma fecha inicial y final)", False, 3), (C(CAL, "Año"), "Año", False, 1),
                                (C(CAL, "Mes"), "Mes", False, 1.4), (C(CAL, "Día"), "Día del mes", False, 1), (C(HD, "Etiqueta"), "Hora del reporte", False, 1.2),
                                (C(CAL, "Fase"), "Fase", False, 1.2)], h=70)
    y, ban = row(pg, y, [(banner("Mensaje alerta histórica", "Color mensaje alerta", "Alerta · prueba frente al histórico en las fechas elegidas"), "ban", 1)], h=110)
    y, kc = row(pg, y, [(kcard("Alertas críticas", "Días-punto críticos", ("max", 0.5, 0.1), 0), "k1", 1),
                        (kcard("Alertas", "Días-punto en alerta", ("max", 0.5, 0.1), 0), "k2", 1),
                        (kcard("Días similares al histórico", "Similares al histórico", None, 0), "k3", 1),
                        (kcard("Días mejores que el histórico", "Mejores que el histórico", None, 0), "k4", 1),
                        (kcard("BSW fiscalizado %", "BSW fiscalizado · KPI 0,5 %", ("max", 0.5, 0.4), 2), "k5", 1),
                        (kcard("Iny G&A valor", "G&A inyección · KPI 5 ppm", ("max", 5, 4), 1), "k6", 1)], h=92)
    cards, y = diagram(files, pg, "hist", screens4.planta, y=y, crop=1056)
    y, _ = selector(pg, y + 10, None, "hs")

    y = section(pg, y, "Sistema completo frente al histórico · fechas elegidas",
                "Valor promedio de cada punto en las fechas elegidas · color: rojo crítico (fuera de KPI y peor que el P90 histórico) · ámbar alerta · blanco similar (P10–P90) · verde mejor")
    y, sl2 = slicer_line(pg, y, [(C(BA, "Area"), "Área", False, 1), (C(BA, "Grupo"), "Grupo", False, 1), (C(BA, "Punto"), "Punto", False, 1.4),
                                 (C(BA, "Variable"), "Variable", False, 1.2)], h=66, key="hsl")
    mx = {"visualType": "pivotTable",
          "query": {"queryState": {"Rows": {"projections": [S.proj(C(BA, "Grupo"), "Grupo", True), S.proj(C(BA, "Punto"), "Punto", True)]},
                                   "Columns": {"projections": [S.proj(C(BA, "Variable"), "Variable", True)]},
                                   "Values": {"projections": [S.proj(M("LB valor día"), "Valor")]}}},
          "objects": {"columnHeaders": [{"properties": {"bold": lit("true"), "fontColor": solid("#FFFFFF"), "backColor": solid(RED), "fontSize": lit("10D"), "wordWrap": lit("true")}}],
                      "rowHeaders": [{"properties": {"fontSize": lit("11D")}}],
                      "values": [{"properties": {"fontSize": lit("11D")}},
                                 {"properties": {"backColor": {"solid": {"color": {"expr": M("Color LB día")}}}},
                                  "selector": {"data": [{"dataViewWildcard": {"matchingOption": 1}}], "metadata": S.ref(M("LB valor día"))}}],
                      "subTotals": [{"properties": {"rowSubtotals": lit("false"), "columnSubtotals": lit("false")}}],
                      "total": [{"properties": {"totals": lit("false")}}]},
          "visualContainerObjects": container("Mapa del sistema: valor de cada punto y variable (color = estado frente al histórico)"), "drillFilterOtherVisuals": True}
    bt = table("Punto por punto: valor de las fechas elegidas vs banda histórica",
               [(C(BA, "Area"), "Área"), (C(BA, "Punto"), "Punto"), (C(BA, "Variable"), "Variable"), (M("LB valor día"), "Valor"), (M("LB P10"), "P10 hist."),
                (M("LB P50"), "P50 hist."), (M("LB P90"), "P90 hist."), (M("LB KPI"), "KPI"), (M("Estado LB día"), "Estado")],
               colors=[(M("Estado LB día"), M("Color LB día"))], sort=(C(BA, "Punto"), "Ascending"))
    y, lbv = row(pg, y, [(mx, "mapa", 1), (bt, "banda", 1)], h=440)
    tr = day_chart("lineChart", "Tendencia del punto y variable elegidos frente a su banda histórica (elija un Punto y una Variable)",
                   [(M("LB valor día"), "Valor del día"), (M("LB P10"), "P10 histórico"), (M("LB P50"), "P50 histórico"), (M("LB P90"), "P90 histórico"), (M("LB KPI"), "KPI")])
    tr["objects"]["dataPoint"] = [{"properties": {"fill": solid(c)}, "selector": {"metadata": S.ref(M(m))}}
                                  for m, c in [("LB valor día", RED), ("LB P10", "#A7A9AC"), ("LB P50", "#6D6E71"), ("LB P90", "#A7A9AC"), ("LB KPI", "#231F20")]]
    y, lbt = row(pg, y, [(tr, "trend", 3), ov("Mismo calendario: el punto elegido en 2020, 2022, 2026 y la prueba", [], "valor", "ovh", 2)], h=340)

    y = section(pg, y, "Alertas de la prueba en las fechas elegidas y comportamiento histórico similar",
                "Se generan solas con cada captura de la Power App: punto fuera del rango histórico o del KPI → nivel, racha de días y el día histórico más parecido con lo que pasó al día siguiente")
    cols = [(C(AL, "Fecha"), "Fecha"), (C(AL, "Area"), "Área"), (C(AL, "Punto"), "Punto"), (C(AL, "Variable"), "Variable"), (AG(AL, "Valor", SUM), "Valor"),
            (AG(AL, "P10", SUM), "P10 hist."), (AG(AL, "P90", SUM), "P90 hist."), (AG(AL, "KPI", SUM), "KPI"), (AG(AL, "Racha", MAX), "Días seguidos"),
            (C(AL, "Estado"), "Estado"), (C(AL, "Comportamiento similar"), "Se comportó igual que…")]
    det = table("Alertas día a día (más reciente primero)", cols, colors=[(C(AL, "Estado"), M("Color nivel alerta"))], sort=(C(AL, "Fecha"), "Descending"))
    det["objects"]["values"][0]["properties"]["wordWrap"] = lit("true")
    y, alt = row(pg, y, [(det, "alertas", 1)], h=380)

    y = section(pg, y, "Comportamiento por hora del reporte (fechas elegidas)",
                "Eje = hora del reporte (00:00 … 23:00) · con un solo día elegido se ve cómo se comportó la planta durante ese día")
    y, _ = row(pg, y, [(hour_chart("lineChart", "BSW de rebose por hora (%, log) · FWKO, TK cabeza y tratadores", [(M("BSW rebose %"), "BSW")],
                                   series=(C("Reboses", "Equipo base"), "Equipo"), log=True, extra=reflines(BSWL, (25, "Máx. FWKO 25 %", AMBER))), "hbsw", 1),
                       (hour_chart("lineChart", "O/W por etapa y hora (ppm, log) · KPI inyección 5", [(M("O/W promedio ppm"), "O/W")],
                                   series=(C("Dim_Muestras_Agua", "Grupo"), "Etapa"), log=True, extra=reflines((5, "KPI iny 5", RED))), "how", 1)], h=320)
    y, _ = row(pg, y, [(hour_chart("lineChart", "FWKO y tratadores por hora: espesor de emulsión (mm) · Power App", [(M("Eq espesor emulsión mm"), "Emulsión mm")],
                                   series=(C(EQ, "Equipo"), "Equipo")), "hemu", 1),
                       (hour_chart("lineChart", "Tanques por hora: colchón de agua (ft) · KPI 1,5 ft", [(M("Colchon Agua ft"), "Colchón ft")],
                                   series=(C("Tanque", "Tanque"), "Tanque"), extra=reflines((1.5, "Máx. 1,5 ft", RED))), "hcol", 1),
                       (hour_chart("lineChart", "Perfil de TK por hora: BSW tope, medio y fondo (%)", [(M("BSW Tope"), "Tope"), (M("BSW Medio"), "Medio"), (M("BSW Fondo"), "Fondo")],
                                   extra=reflines(BSWL), colors=1), "hper", 1)], h=320)
    pg.save(interactions=[(a, b) for a in sl2 for b in cards + kc + ban + alt], height=y + 20)
    isolate(files, pid)
    ids.append(pid)

    # ================================================================== DETALLE DE EQUIPO (obtención de detalles)
    pid, name, _ = DETALLE
    pg = Page(files, pid, name)
    pg.add(stext("Detalle de equipo", "Se abre desde el SCADA (tabla de equipos > «Ver gráfica del equipo», o clic derecho sobre un equipo > Obtener detalles). "
                 "También puede elegir el equipo aquí mismo.", 22), 20, 6, 1400, 86, "titulo")
    pg.add(back_button(), 1640, 20, 260, 60, "volver")
    y, sl = slicer_line(pg, 100, [(C(EQ, "Equipo"), "Equipo", True, 1.2, None), ("RANGO", "Fecha (rango; un solo día = misma fecha inicial y final)", False, 2.6),
                                  (C(HD, "Etiqueta"), "Hora del reporte", False, 1), (C(CAL, "Fase"), "Fase", False, 1)], h=70, key="dts")
    y, _ = row(pg, y, [(banner("Título detalle equipo", "Color mensaje alerta", "Equipo y fechas"), "tit", 2),
                       (banner("Eq mensaje alerta", "Eq color alerta", "Alerta del equipo frente a su histórico"), "alert", 3)], h=110)
    y, _ = row(pg, y, [(kcard("Eq espesor emulsión mm", "Emulsión FWKO / tratador · mm", None, 0), "c1", 1),
                       (kcard("Eq interfase emulsión-agua mm", "Interfase emulsión/agua · mm", None, 0), "c2", 1),
                       (kcard("Eq temperatura °F", "Temperatura · °F", None, 1), "c3", 1),
                       (kcard("Eq tiempo residencia h", "Tiempo de residencia · h", ("min", 3, 4), 1), "c4", 1),
                       (kcard("BSW rebose %", "BSW salida · % (FWKO ≤ 25)", ("max", 25, 20), 2), "c5", 1),
                       (kcard("O/W promedio ppm", "O/W agua · ppm", None, 0), "c6", 1),
                       (kcard("Colchon Agua ft", "Colchón TK · ft (≤ 1,5)", ("max", 1.5, 1.0), 2), "c7", 1),
                       (kcard("Eq alertas", "Alertas vs histórico", ("max", 0.5, 0.1), 0), "c8", 1)], h=92)

    y = section(pg, y, "Durante el día · por hora del reporte",
                "Elija un solo día en la fecha para ver cómo se comportó el equipo hora por hora (con varios días se promedian por hora)")
    y, _ = row(pg, y, [(hour_chart("lineChart", "Interfases FWKO / tratador (mm): nivel total, crudo/emulsión, emulsión/agua",
                                   [(M("Eq nivel total mm"), "Nivel total"), (M("Eq interfase crudo-emulsión mm"), "Crudo/emulsión"), (M("Eq interfase emulsión-agua mm"), "Emulsión/agua")]), "h1", 1),
                       (hour_chart("lineClusteredColumnComboChart", "Espesor de emulsión (mm) y temperatura (°F)", [(M("Eq espesor emulsión mm"), "Emulsión mm")],
                                   y2=[(M("Eq temperatura °F"), "Temperatura °F")], colors=3), "h2", 1),
                       (hour_chart("lineChart", "BSW y emulsión de salida (%) · rebose del equipo", [(M("BSW rebose %"), "BSW %"), (M("Emulsión rebose %"), "Emulsión %")],
                                   extra=reflines((25, "Máx. FWKO 25 %", AMBER), BSWL)), "h3", 1)], h=320)
    y, _ = row(pg, y, [(hour_chart("lineChart", "Agua del equipo: O/W entrada vs salida (ppm, log)", [(M("O/W promedio ppm"), "O/W")],
                                   series=(C("Dim_Muestras_Agua", "Posición"), "Posición"), log=True, extra=reflines((5, "KPI iny 5", RED))), "h4", 1),
                       (hour_chart("lineChart", "Agua del equipo: SST (ppm) y turbidez (NTU)", [(M("SST promedio ppm"), "SST ppm"), (M("NTU promedio"), "NTU")], colors=2), "h5", 1),
                       (hour_chart("lineClusteredColumnComboChart", "Tanque: nivel (ft) vs colchón (ft) y emulsión (in)", [(M("Nivel total ft"), "Nivel ft")],
                                   y2=[(M("Colchon Agua ft"), "Colchón ft"), (M("Emulsion Tanque in"), "Emulsión in")], colors=2), "h6", 1),
                       (hour_chart("lineChart", "Perfil del tanque: BSW tope, medio y fondo (%)", [(M("BSW Tope"), "Tope"), (M("BSW Medio"), "Medio"), (M("BSW Fondo"), "Fondo")],
                                   extra=reflines(BSWL), colors=1), "h7", 1)], h=320)

    y = section(pg, y, "Día por día · rango de fechas elegido", "Tendencia diaria del equipo en las fechas del selector")
    y, _ = row(pg, y, [(day_chart("lineChart", "Interfases FWKO / tratador (mm) por día",
                                  [(M("Eq interfase crudo-emulsión mm"), "Crudo/emulsión"), (M("Eq interfase emulsión-agua mm"), "Emulsión/agua"), (M("Eq espesor emulsión mm"), "Espesor")]), "d1", 1),
                       (day_chart("lineChart", "BSW de salida por día (%) · KPI", [(M("BSW rebose %"), "BSW %"), (M("Emulsión rebose %"), "Emulsión %")],
                                  extra=reflines((25, "Máx. FWKO 25 %", AMBER), BSWL)), "d2", 1),
                       (day_chart("lineChart", "O/W del agua por día (ppm, log)", [(M("O/W promedio ppm"), "O/W")], series=(C("Dim_Muestras_Agua", "Posición"), "Posición"),
                                  log=True, extra=reflines((5, "KPI iny 5", RED))), "d3", 1),
                       (day_chart("lineChart", "Tanque por día: colchón (ft) y emulsión (in)", [(M("Colchon Agua ft"), "Colchón ft"), (M("Emulsion Tanque in"), "Emulsión in")],
                                  colors=2), "d4", 1)], h=320)
    y, _ = row(pg, y, [(table("Lecturas del equipo (fecha y hora)", [(FECHA[0], "Fecha"), (HORA[0], "Hora"), (M("Eq nivel total mm"), "Nivel mm"),
                                                                    (M("Eq interfase crudo-emulsión mm"), "Crudo/emul. mm"), (M("Eq interfase emulsión-agua mm"), "Emul./agua mm"),
                                                                    (M("Eq espesor emulsión mm"), "Emulsión mm"), (M("Eq temperatura °F"), "Temp °F"),
                                                                    (M("BSW rebose %"), "BSW %"), (M("O/W promedio ppm"), "O/W ppm"), (M("Colchon Agua ft"), "Colchón ft")],
                              sort=(FECHA[0], "Descending")), "lect", 1)], h=320)

    y = section(pg, y, "Histórico del equipo · 2020 · 2022 Alberta · 2026 · prueba",
                "El histórico no depende del selector de fecha: siempre muestra todos los periodos del equipo · elija la variable")
    y, slv = slicer_line(pg, y, [(C(DI, "Variable"), "Variable del histórico (BSW %, emulsión %, agua libre %…)", True, 1)], h=66, key="dtv")
    y, _ = row(pg, y, [ov("Mismo calendario: el equipo en cada periodo", [], "valor", "ovd", 3),
                       (table("Banda histórica del equipo", [(C(BA, "Variable"), "Variable"), (M("Eq LB P10"), "P10"), (M("Eq LB P50"), "P50"), (M("Eq LB P90"), "P90"),
                                                             (M("Eq LB KPI"), "KPI"), (M("Eq LB prueba"), "Prueba (prom.)")], sort=(C(BA, "Variable"), "Ascending")), "band", 2)], h=340)
    cols = [(C(AL, "Fecha"), "Fecha"), (C(AL, "Variable"), "Variable"), (AG(AL, "Valor", SUM), "Valor"), (AG(AL, "P10", SUM), "P10"), (AG(AL, "P90", SUM), "P90"),
            (C(AL, "Estado"), "Estado"), (C(AL, "Comportamiento similar"), "Se comportó igual que…")]
    det = table("Alertas del equipo en las fechas elegidas", cols, colors=[(C(AL, "Estado"), M("Color nivel alerta"))], sort=(C(AL, "Fecha"), "Descending"))
    det["objects"]["values"][0]["properties"]["wordWrap"] = lit("true")
    y, _ = row(pg, y, [(det, "alq", 1)], h=300)

    page = {"$schema": "https://developer.microsoft.com/json-schemas/fabric/item/report/definition/page/2.1.0/schema.json",
            "name": pid, "displayName": name, "displayOption": "FitToWidth", "height": y + 20, "width": 1920,
            "objects": {"background": [{"properties": {"color": solid(S.BG), "transparency": lit("0D")}}]},
            "filterConfig": {"filters": [{"name": "dtEquipo", "field": C(EQ, "Equipo"), "type": "Categorical", "howCreated": "Drillthrough"}]},
            "pageBinding": {"name": "bindDetalleEquipo", "type": "Drillthrough", "referenceScope": "Default",
                            "parameters": [{"name": "parEquipo", "boundFilter": "dtEquipo", "fieldExpr": C(EQ, "Equipo")}]}}
    files[P + f"{pid}/page.json"] = json.dumps(page, ensure_ascii=False).encode()
    ids.append(pid)
    return ids
