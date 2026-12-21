"""SCADA histórico (todo el sistema de crudo y agua en el día y la hora que se elija, frente al histórico, con alertas)
y página de obtención de detalles «Detalle de equipo» (gráficas por hora y por fecha del equipo elegido en el SCADA).

Modelo: model_ext.py (Hora_Dia, Dim_Equipo, columnas «Hora del día», LB_Alertas -> Calendario). Medidas: lb_measures.py."""
import copy, json
import sections as S
from sections import C, M, lit, s, solid, chart, Page, RED, INK, DIM, P, vid, container
from pages2 import table, slicer, reflines, AMBER, GREEN
from scada_native_pages import section, row, note, in_filter, kcard, diagram, stext, TPL, crudo_covers, agua_covers
import screens
import pages5
from pages5 import AG, AVG, SUM, MAX, pchart, ov, DI, BA, AL
import model_ext
import screens4
from lb_measures import PAGINAS_DETALLE as model_ext_PAG

HIST = ("hs01scadahistorico01", "SCADA histórico · Sistema completo", "SCADA hist.")
PAGES = [HIST]                      # en la navegación; las páginas de detalle se abren con el botón o con clic derecho > Obtener detalles
DETALLES = [("dt01fwkotratador0001", model_ext_PAG["fwko"], ["FWKO", "Tratador"]),
            ("dt02tanque0000000001", model_ext_PAG["tanque"], ["TK cabeza", "TK almacenamiento"]),
            ("dt03agua000000000001", model_ext_PAG["agua"], ["Skim", "Tren", "Piscina"])]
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


def drill_button(text_on, text_off, target=None):
    """Botón de obtención de detalles. Sin destino fijo, la página sale de la medida «Página detalle equipo»
    (FWKO/tratador, tanque o agua, según el tipo del equipo elegido) y el texto dice qué equipo se va a abrir."""
    st = lambda sid, props: {"properties": props, "selector": {"id": sid}}
    dest = s(target) if target else {"expr": M("Página detalle equipo")}
    txt = s(text_on) if target else {"expr": M("Texto botón detalle")}
    return {"visualType": "actionButton",
            "objects": {"icon": [st("default", {"shapeType": lit("'blank'"), "show": lit("false")})],
                        "outline": [st("default", {"show": lit("false")})],
                        "fill": [st("default", {"show": lit("true"), "fillColor": solid(RED), "transparency": lit("0D")}),
                                 st("hover", {"fillColor": solid("#7F0000")}), st("disabled", {"fillColor": solid("#E6E7E8")})],
                        "text": [st("default", {"show": lit("true"), "text": txt, "fontColor": solid("#FFFFFF"), "fontSize": lit("14D"), "bold": lit("true")}),
                                 st("disabled", {"text": s(text_off), "fontColor": solid("#6D6E71")})]},
            "visualContainerObjects": {"visualLink": [{"properties": {"show": lit("true"), "type": lit("'Drillthrough'"), "drillthroughSection": dest}}],
                                       "background": [{"properties": {"show": lit("false")}}], "border": [{"properties": {"show": lit("false")}}],
                                       "dropShadow": [{"properties": {"show": lit("false")}}]},
            "drillFilterOtherVisuals": True}


def back_button():
    v = drill_button("◂ Volver", "◂ Volver", target="x")
    v["objects"]["fill"][0]["properties"]["fillColor"] = solid(INK)
    v["visualContainerObjects"]["visualLink"] = [{"properties": {"show": lit("true"), "type": lit("'Back'")}}]
    return v


def selector(pg, y, tipos, tag):
    """Tabla de equipos + botón: clic en un equipo (FWKO, tratador, tanque, skim, tren, piscina) y el botón abre
    la página de gráficas de ese tipo de equipo con las fechas y horas elegidas. La tabla no filtra el resto de la página."""
    y = section(pg, y, "Ver la gráfica de un equipo",
                "1) Clic en el equipo de la tabla  2) pulse el botón rojo «Ver gráficas de …»  · también: clic derecho sobre el equipo > Obtener detalles")
    cols = [(C(EQ, "Equipo"), "Equipo"), (C(EQ, "Tipo"), "Tipo"), (M("Eq estado"), "Alerta vs histórico"), (M("BSW rebose %"), "BSW salida %"),
            (M("O/W promedio ppm"), "O/W ppm"), (M("Eq espesor emulsión mm"), "Emulsión mm"), (M("Eq temperatura °F"), "Temp °F"), (M("Colchon Agua ft"), "Colchón ft")]
    t = table("Equipos de la planta (clic para elegir)", cols, sort=(C(EQ, "Orden"), "Ascending"))
    t["objects"]["values"].append({"properties": {"fontColor": {"solid": {"color": {"expr": M("Eq color alerta")}}}},
                                   "selector": {"data": [{"dataViewWildcard": {"matchingOption": 1}}], "metadata": S.ref(M("Eq estado"))}})
    flt = in_filter(EQ, "Tipo", tipos) if tipos else None
    tn = pg.add(t, 20, y, 1440, 300, tag + "eqtab", flt)
    bn = pg.add(drill_button("", "Elija un equipo en la tabla"), 1480, y, 420, 90, tag + "eqbtn")
    pg.add(stext("Qué abre el botón", "FWKO o tratador → interfases, emulsión, temperatura y BSW de salida · tanque → nivel, colchón, perfil tope/medio/fondo y fiscalización · "
                 "skim, tren o piscina → O/W, SST, NTU. Siempre hora por hora del día elegido, día por día del rango y su histórico 2020 · 2022 · 2026 con alertas.", 12),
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


def alerts_table(title, cols_extra=True):
    cols = [(C(AL, "Fecha"), "Fecha")] + ([(C(AL, "Area"), "Área"), (C(AL, "Punto"), "Punto")] if cols_extra else []) + [
        (C(AL, "Variable"), "Variable"), (AG(AL, "Valor", SUM), "Valor"), (AG(AL, "P10", SUM), "P10 hist."), (AG(AL, "P90", SUM), "P90 hist."),
        (AG(AL, "KPI", SUM), "KPI"), (AG(AL, "Racha", MAX), "Días seguidos"), (C(AL, "Estado"), "Estado"), (C(AL, "Comportamiento similar"), "Se comportó igual que…")]
    det = table(title, cols, colors=[(C(AL, "Estado"), M("Color nivel alerta"))], sort=(C(AL, "Fecha"), "Descending"))
    det["objects"]["values"][0]["properties"]["wordWrap"] = lit("true")
    return det


HOURS_NOTE = ("Las horas del selector «Hora del reporte» son las que tienen lecturas en las fechas elegidas (como se reporta: 02, 08, 14, 20 h en reboses; "
              "las de la Power App en FWKO/tratadores). Elija un día y una o varias horas: diagrama, tarjetas y gráficas muestran ese momento.")


# ----------------------------------------------------------------------------- página SCADA histórico
def build_hist(files):
    pid, name, _ = HIST
    pg = Page(files, pid, name)
    S.header(pg, files, "SCADA histórico · sistema completo", "Planta, crudo y agua con los datos de la fecha, rango y hora que elija arriba (histórico 2020 · 2022 · 2026 y prueba) · alertas frente al histórico", TPL)
    y = 152
    y, ban = row(pg, y, [(banner("Mensaje alerta histórica", "Color mensaje alerta", "Alerta · prueba frente al histórico en las fechas elegidas"), "ban", 1)], h=104)
    y, kc = row(pg, y, [(kcard("BSW salida FWKO %", "BSW salida FWKO · ≤ 25 %", ("max", 25, 20)), "k1", 1),
                        (kcard("BSW tanques de cabeza %", "TK cabeza · ≤ 8 %", ("max", 8, 6)), "k2", 1),
                        (kcard("BSW salida tratadores %", "Salida tratadores · ≤ 1,5 %", ("max", 1.5, 1.0), 2), "k3", 1),
                        (kcard("BSW fiscalizado %", "BSW fiscalizado · ≤ 0,5 %", ("max", 0.5, 0.4), 2), "k4", 1),
                        (kcard("Puesta a punto h", "Fiscalización · ≤ 12 h", ("max", 12, 10)), "k5", 1),
                        (kcard("O/W promedio ppm", "O/W promedio · ppm", None), "k6", 1),
                        (kcard("Iny G&A valor", "G&A inyección · ≤ 5", ("max", 5, 4), 1), "k7", 1),
                        (kcard("Alertas críticas", "Alertas críticas vs hist.", ("max", 0.5, 0.1), 0), "k8", 1)], h=92)
    y = note(pg, y, "Cómo usarla", HOURS_NOTE, 62)
    y = section(pg, y, "Planta CPF-2 · crudo y agua", "Cada número es el valor de las fechas y horas elegidas: verde en rango, ámbar atención, rojo fuera de KPI")
    c1, y = diagram(files, pg, "hplanta", screens4.planta, y=y, crop=1056)
    y, _ = selector(pg, y + 10, None, "hs")
    y = section(pg, y, "Deshidratación de crudo · FWKO → TK cabeza → tratadores → TK 103/203/303", "Mismo SCADA de crudo con los datos de las fechas y horas elegidas")
    c2, y = diagram(files, pg, "hcrudo", screens.crudo, y=y, covers=crudo_covers())
    y = section(pg, y + 10, "Tratamiento de agua · FWKO → skim → flotación → filtros → piscinas", "Mismo SCADA de agua con los datos de las fechas y horas elegidas")
    c3, y = diagram(files, pg, "hagua", screens.agua, y=y, covers=agua_covers())

    y += 10
    y = S.local_slicers(pg, files, TPL, y, S.EQUIPO_SLICERS, "hsh")
    y = section(pg, y, "Comportamiento por hora del reporte (fechas elegidas)",
                "Eje = hora del reporte · con un solo día elegido se ve cómo se comportó la planta durante ese día")
    y, _ = row(pg, y, [(hour_chart("lineChart", "BSW de rebose por hora (%, log) · FWKO, TK cabeza y tratadores", [(M("BSW rebose %"), "BSW")],
                                   series=(C("Reboses", "Equipo base"), "Equipo"), log=True, extra=reflines(BSWL, (25, "Máx. FWKO 25 %", AMBER))), "hbsw", 1),
                       (hour_chart("lineChart", "O/W por etapa y hora (ppm, log) · KPI inyección 5", [(M("O/W promedio ppm"), "O/W")],
                                   series=(C("Dim_Muestras_Agua", "Grupo"), "Etapa"), log=True, extra=reflines((5, "KPI iny 5", RED))), "how", 1)], h=320)
    y, _ = row(pg, y, [(hour_chart("lineChart", "FWKO y tratadores por hora: espesor de emulsión (mm) · Power App", [(M("Eq espesor emulsión mm"), "Emulsión mm")],
                                   series=(C(EQ, "Equipo"), "Equipo")), "hemu", 1),
                       (hour_chart("lineChart", "Tanques por hora: colchón de agua (ft) · máx. 1,5 ft", [(M("Colchon Agua ft"), "Colchón ft")],
                                   series=(C("Tanque", "Tanque"), "Tanque"), extra=reflines((1.5, "Máx. 1,5 ft", RED))), "hcol", 1),
                       (hour_chart("lineChart", "Perfil de TK por hora: BSW tope, medio y fondo (%)", [(M("BSW Tope"), "Tope"), (M("BSW Medio"), "Medio"), (M("BSW Fondo"), "Fondo")],
                                   extra=reflines(BSWL), colors=1), "hper", 1)], h=320)
    y = S.local_slicers(pg, files, TPL, y, S.EQUIPO_SLICERS, "hsd")
    y = section(pg, y, "Día por día · rango de fechas elegido", "Tendencia diaria de todo el sistema")
    y, _ = row(pg, y, [(day_chart("lineChart", "BSW a lo largo del sistema por día (%, log) · KPI 0,5 %", [(M("Valor serie calidad crudo"), "BSW")],
                                  series=(C("Serie_Calidad_Crudo", "Serie"), "Etapa"), log=True, extra=reflines(BSWL)), "dbsw", 1),
                       (day_chart("lineChart", "O/W por etapa y día (ppm, log)", [(M("O/W promedio ppm"), "O/W")], series=(C("Dim_Muestras_Agua", "Grupo"), "Etapa"),
                                  log=True, extra=reflines((5, "KPI iny 5", RED), (1, "KPI vert 1", AMBER))), "dow", 1)], h=320)

    y = S.local_slicers(pg, files, TPL, y, S.LB_SLICERS, "hsb")
    y = section(pg, y, "Sistema completo frente al histórico",
                "Valor promedio de cada punto en las fechas elegidas · rojo crítico (fuera de KPI y peor que el P90 histórico) · ámbar alerta · blanco similar (P10–P90) · verde mejor")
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
    y, _ = row(pg, y, [(mx, "mapa", 1), (bt, "banda", 1)], h=440)
    y = S.local_slicers(pg, files, TPL, y, S.LB_SLICERS, "hsa")
    y = section(pg, y, "Alertas de la prueba y comportamiento histórico similar",
                "Se generan solas con cada captura: punto fuera del rango histórico o del KPI → nivel, racha de días y el día histórico más parecido con lo que pasó al día siguiente")
    y, _ = row(pg, y, [(alerts_table("Alertas día a día en las fechas elegidas (más reciente primero)"), "alertas", 1)], h=380)
    pg.save(height=y + 20)
    isolate(files, pid)
    return pid


# ----------------------------------------------------------------------------- páginas de detalle (obtención de detalles)
def _fwko(pg, y):
    y, _ = row(pg, y, [(kcard("Eq espesor emulsión mm", "Espesor emulsión · mm", None, 0), "c1", 1),
                       (kcard("Eq interfase crudo-emulsión mm", "Interfase crudo/emulsión · mm", None, 0), "c2", 1),
                       (kcard("Eq interfase emulsión-agua mm", "Interfase emulsión/agua · mm", None, 0), "c3", 1),
                       (kcard("Eq temperatura °F", "Temperatura · °F", None, 1), "c4", 1),
                       (kcard("Eq tiempo residencia h", "Tiempo de residencia · h", None, 1), "c5", 1),
                       (kcard("BSW rebose %", "BSW salida · % (FWKO ≤ 25)", ("max", 25, 20), 2), "c6", 1),
                       (kcard("Emulsión rebose %", "Emulsión salida · %", None, 2), "c7", 1),
                       (kcard("O/W promedio ppm", "O/W agua del FWKO · ppm", None, 0), "c8", 1)], h=92)
    y = section(pg, y, "Durante el día · por hora del reporte", "Elija un solo día arriba para ver el equipo hora por hora (con varios días se promedian por hora)")
    y, _ = row(pg, y, [(hour_chart("lineChart", "Interfases (mm): nivel total, crudo/emulsión y emulsión/agua · Power App",
                                   [(M("Eq nivel total mm"), "Nivel total"), (M("Eq interfase crudo-emulsión mm"), "Crudo/emulsión"), (M("Eq interfase emulsión-agua mm"), "Emulsión/agua")]), "h1", 1),
                       (hour_chart("lineClusteredColumnComboChart", "Espesor de emulsión (mm) y temperatura (°F)", [(M("Eq espesor emulsión mm"), "Emulsión mm")],
                                   y2=[(M("Eq temperatura °F"), "Temperatura °F")], colors=3), "h2", 1),
                       (hour_chart("lineChart", "Crudo de salida (rebose): BSW, emulsión y agua libre (%)",
                                   [(M("BSW rebose %"), "BSW %"), (M("Emulsión rebose %"), "Emulsión %"), (M("% Agua rebose %"), "Agua libre %")],
                                   extra=reflines((25, "Máx. FWKO 25 %", AMBER), BSWL)), "h3", 1),
                       (hour_chart("lineChart", "Agua del FWKO: O/W entrada vs salida (ppm, log)", [(M("O/W promedio ppm"), "O/W")],
                                   series=(C("Dim_Muestras_Agua", "Posición"), "Posición"), log=True), "h4", 1)], h=320)
    y = section(pg, y, "Día por día · rango de fechas elegido", "Tendencia diaria del equipo")
    y, _ = row(pg, y, [(day_chart("lineChart", "Interfases y espesor de emulsión (mm) por día",
                                  [(M("Eq interfase crudo-emulsión mm"), "Crudo/emulsión"), (M("Eq interfase emulsión-agua mm"), "Emulsión/agua"), (M("Eq espesor emulsión mm"), "Espesor")]), "d1", 1),
                       (day_chart("lineChart", "Temperatura (°F) por día", [(M("Eq temperatura °F"), "°F")], colors=3), "d2", 1),
                       (day_chart("lineChart", "BSW y emulsión de salida por día (%)", [(M("BSW rebose %"), "BSW %"), (M("Emulsión rebose %"), "Emulsión %")],
                                  extra=reflines((25, "Máx. FWKO 25 %", AMBER), BSWL)), "d3", 1),
                       (day_chart("lineChart", "O/W del agua por día (ppm, log)", [(M("O/W promedio ppm"), "O/W")], series=(C("Dim_Muestras_Agua", "Posición"), "Posición"), log=True), "d4", 1)], h=320)
    y, _ = row(pg, y, [(table("Lecturas del equipo (fecha y hora)", [(FECHA[0], "Fecha"), (HORA[0], "Hora"), (M("Eq nivel total mm"), "Nivel mm"),
                                                                    (M("Eq interfase crudo-emulsión mm"), "Crudo/emul. mm"), (M("Eq interfase emulsión-agua mm"), "Emul./agua mm"),
                                                                    (M("Eq espesor emulsión mm"), "Emulsión mm"), (M("Eq temperatura °F"), "Temp °F"),
                                                                    (M("BSW rebose %"), "BSW %"), (M("Emulsión rebose %"), "Emulsión %"), (M("O/W promedio ppm"), "O/W ppm")],
                              sort=(FECHA[0], "Descending")), "lect", 1)], h=320)
    return y


def _tanque(pg, y):
    y, _ = row(pg, y, [(kcard("Nivel total ft", "Nivel total · ft", None, 1), "c1", 1),
                       (kcard("Colchon Agua ft", "Colchón de agua · ft (≤ 1,5)", ("max", 1.5, 1.0), 2), "c2", 1),
                       (kcard("Emulsion Tanque in", "Emulsión · in", None, 1), "c3", 1),
                       (kcard("BSW Tope", "BSW tope · %", ("max", 0.5, 0.4), 2), "c4", 1),
                       (kcard("BSW Fondo", "BSW fondo · %", None, 2), "c5", 1),
                       (kcard("BSW fiscalizado %", "BSW fiscalizado · ≤ 0,5 %", ("max", 0.5, 0.4), 2), "c6", 1),
                       (kcard("Puesta a punto h", "Fiscalización · ≤ 12 h", ("max", 12, 10), 1), "c7", 1),
                       (kcard("BSW rebose %", "BSW rebose TK cabeza · %", ("max", 8, 6), 2), "c8", 1)], h=92)
    y = section(pg, y, "Durante el día · por hora del reporte", "Elija un solo día arriba para ver el tanque hora por hora")
    y, _ = row(pg, y, [(hour_chart("lineClusteredColumnComboChart", "Interfases: nivel (ft) vs colchón (ft) y emulsión (in)", [(M("Nivel total ft"), "Nivel ft")],
                                   y2=[(M("Colchon Agua ft"), "Colchón ft"), (M("Emulsion Tanque in"), "Emulsión in")], colors=2), "h1", 1),
                       (hour_chart("lineChart", "Perfil del tanque: BSW tope, medio y fondo (%)", [(M("BSW Tope"), "Tope"), (M("BSW Medio"), "Medio"), (M("BSW Fondo"), "Fondo")],
                                   extra=reflines(BSWL), colors=1), "h2", 1),
                       (hour_chart("lineChart", "BSW del crudo (laboratorio) y rebose TK cabeza (%)", [(M("Average BSW"), "BSW lab"), (M("BSW rebose %"), "BSW rebose")],
                                   extra=reflines(BSWL)), "h3", 1)], h=320)
    y = section(pg, y, "Día por día · rango de fechas elegido", "Tendencia diaria del tanque y su fiscalización")
    y, _ = row(pg, y, [(day_chart("lineChart", "Colchón (ft) y emulsión (in) por día", [(M("Colchon Agua ft"), "Colchón ft"), (M("Emulsion Tanque in"), "Emulsión in")],
                                  colors=2, extra=reflines((1.5, "Máx. 1,5 ft", RED))), "d1", 1),
                       (day_chart("lineChart", "BSW tope / medio / fondo por día (%)", [(M("BSW Tope"), "Tope"), (M("BSW Medio"), "Medio"), (M("BSW Fondo"), "Fondo")],
                                  extra=reflines(BSWL), colors=1), "d2", 1),
                       (day_chart("clusteredColumnChart", "Fiscalización por día: llenado y puesta a punto (h) · KPI 12 h", [(M("Tiempo llenado h"), "Llenado h"),
                                  (M("Puesta a punto h"), "Puesta a punto h")], extra=reflines((12, "KPI 12 h", RED))), "d3", 1),
                       (day_chart("lineClusteredColumnComboChart", "BSW fiscalizado (%) y temperatura (°F) por día", [(M("BSW fiscalizado %"), "BSW %")], y2=[(M("Average Temperatura"), "°F")],
                                  extra=reflines(BSWL)), "d4", 1)], h=320)
    y, _ = row(pg, y, [(table("Recibos y fiscalización del tanque", [(C("Calidad_Crudo", "Recibo"), "Recibo"), (C("Calidad_Crudo", "Inicia recibo"), "Inicia recibo"),
                                                                     (C("Calidad_Crudo", "Fiscalizado"), "A punto"), (M("Tiempo llenado h"), "Llenado h"),
                                                                     (M("Puesta a punto h"), "Puesta a punto h"), (M("BSW fiscalizado %"), "BSW %"), (M("Average Temperatura"), "Temp °F")],
                              sort=(C("Calidad_Crudo", "Fiscalizado"), "Descending")), "rec", 1),
                       (table("Lecturas de interfases y perfil (fecha y hora)", [(FECHA[0], "Fecha"), (HORA[0], "Hora"), (M("Nivel total ft"), "Nivel ft"),
                                                                                 (M("Colchon Agua ft"), "Colchón ft"), (M("Emulsion Tanque in"), "Emulsión in"),
                                                                                 (M("BSW Tope"), "Tope %"), (M("BSW Medio"), "Medio %"), (M("BSW Fondo"), "Fondo %")],
                              sort=(FECHA[0], "Descending")), "lect", 1)], h=320)
    return y


def _agua(pg, y):
    y, _ = row(pg, y, [(kcard("O/W promedio ppm", "O/W · ppm", None, 1), "c1", 1),
                       (kcard("SST promedio ppm", "SST · ppm", None, 1), "c2", 1),
                       (kcard("NTU promedio", "Turbidez · NTU", None, 1), "c3", 1),
                       (kcard("pH promedio", "pH", None, 2), "c4", 1),
                       (kcard("Iny G&A valor", "G&A inyección · ≤ 5", ("max", 5, 4), 1), "c5", 1),
                       (kcard("Iny SST valor", "SST inyección · ≤ 5", ("max", 5, 4), 1), "c6", 1),
                       (kcard("Emulsion Skim in", "Skim: emulsión · in", None, 1), "c7", 1),
                       (kcard("Tiempo residencia skim h", "Skim: tR · h", None, 1), "c8", 1)], h=92)
    y = section(pg, y, "Durante el día · por hora del reporte", "Elija un solo día arriba para ver el equipo hora por hora")
    y, _ = row(pg, y, [(hour_chart("lineChart", "O/W por punto de muestra (ppm, log) · KPI iny 5 · vert 1", [(M("O/W promedio ppm"), "O/W")],
                                   series=(C("Dim_Muestras_Agua", "Punto de muestra"), "Punto"), log=True, extra=reflines((5, "KPI iny 5", RED), (1, "KPI vert 1", AMBER))), "h1", 1),
                       (hour_chart("lineChart", "SST por punto de muestra (ppm) · KPI 5", [(M("SST promedio ppm"), "SST")],
                                   series=(C("Dim_Muestras_Agua", "Punto de muestra"), "Punto"), extra=reflines((5, "KPI 5", RED))), "h2", 1),
                       (hour_chart("lineClusteredColumnComboChart", "Turbidez (NTU) y pH", [(M("NTU promedio"), "NTU")], y2=[(M("pH promedio"), "pH")], colors=2), "h3", 1)], h=320)
    y = section(pg, y, "Día por día · rango de fechas elegido", "Tendencia diaria del equipo")
    y, _ = row(pg, y, [(day_chart("lineChart", "O/W entrada vs salida por día (ppm, log)", [(M("O/W promedio ppm"), "O/W")], series=(C("Dim_Muestras_Agua", "Posición"), "Posición"),
                                  log=True, extra=reflines((5, "KPI iny 5", RED))), "d1", 1),
                       (day_chart("lineChart", "SST por día (ppm) · KPI 5", [(M("SST promedio ppm"), "SST")], series=(C("Dim_Muestras_Agua", "Posición"), "Posición"),
                                  extra=reflines((5, "KPI 5", RED))), "d2", 1),
                       (day_chart("lineChart", "Skim: aceite libre y emulsión (in) por día", [(M("Aceite Libre Skim in"), "Aceite libre in"), (M("Emulsion Skim in"), "Emulsión in")],
                                  colors=2), "d3", 1)], h=320)
    y, _ = row(pg, y, [(table("Lecturas del equipo (fecha, hora y punto)", [(FECHA[0], "Fecha"), (HORA[0], "Hora"), (C("Dim_Muestras_Agua", "Punto de muestra"), "Punto"),
                                                                          (M("O/W promedio ppm"), "O/W ppm"), (M("SST promedio ppm"), "SST ppm"), (M("NTU promedio"), "NTU"),
                                                                          (M("pH promedio"), "pH")], sort=(FECHA[0], "Descending")), "lect", 1)], h=320)
    return y


def build_detail(files, pid, name, tipos, body):
    pg = Page(files, pid, name)
    S.header(pg, files, name, "Gráficas del equipo elegido con las fechas y horas de arriba · cambie de equipo en «Equipo» o vuelva al SCADA", TPL)
    y = 152
    pg.add(back_button(), 20, y, 200, 92, "volver")
    pg.add(slicer(TPL["fase"], C(EQ, "Equipo"), "Equipo", True), 232, y, 300, 92, "seleq", in_filter(EQ, "Tipo", tipos))
    pg.add(banner("Título detalle equipo", "Color mensaje alerta", "Equipo y fechas"), 544, y, 520, 92, "tit")
    pg.add(banner("Eq mensaje alerta", "Eq color alerta", "Alerta del equipo frente a su histórico"), 1076, y, 824, 92, "alert")
    y = body(pg, y + 92 + 14)
    y = section(pg, y, "Histórico del equipo · 2020 · 2022 Alberta · 2026 · prueba",
                "No depende del selector de fecha: muestra todos los periodos del equipo sobre el mismo calendario · elija la variable")
    y, _ = slicer_line(pg, y, [(C(DI, "Variable"), "Variable del histórico", True, 1)], h=66, key="dtv")
    y, _ = row(pg, y, [ov("Mismo calendario: el equipo en cada periodo", [], "valor", "ovd", 3),
                       (table("Banda histórica del equipo", [(C(BA, "Variable"), "Variable"), (M("Eq LB P10"), "P10"), (M("Eq LB P50"), "P50"), (M("Eq LB P90"), "P90"),
                                                             (M("Eq LB KPI"), "KPI"), (M("Eq LB prueba"), "Prueba (prom.)")], sort=(C(BA, "Variable"), "Ascending")), "band", 2)], h=340)
    y, _ = row(pg, y, [(alerts_table("Alertas del equipo en las fechas elegidas", False), "alq", 1)], h=300)
    page = {"$schema": "https://developer.microsoft.com/json-schemas/fabric/item/report/definition/page/2.1.0/schema.json",
            "name": pid, "displayName": name, "displayOption": "FitToWidth", "height": y + 20, "width": 1920,
            "objects": {"background": [{"properties": {"color": solid(S.BG), "transparency": lit("0D")}}]},
            "filterConfig": {"filters": [{"name": "dtEquipo", "field": C(EQ, "Equipo"), "type": "Categorical", "howCreated": "Drillthrough"},
                                         dict(in_filter(EQ, "Tipo", tipos)["filters"][0], name="tipo" + pid[:8])]},
            "pageBinding": {"name": "bind" + pid[:12], "type": "Drillthrough", "referenceScope": "Default",
                            "parameters": [{"name": "par" + pid[:12], "boundFilter": "dtEquipo", "fieldExpr": C(EQ, "Equipo")}]}}
    files[P + f"{pid}/page.json"] = json.dumps(page, ensure_ascii=False).encode()
    return pid


def build(files, tpl):
    TPL.update(tpl)
    ids = [build_hist(files)]
    for (pid, name, tipos), body in zip(DETALLES, (_fwko, _tanque, _agua)):
        ids.append(build_detail(files, pid, name, tipos, body))
    return ids
