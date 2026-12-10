"""Línea base histórica (2020, 2022 Alberta, 2026) frente a la prueba de campo 2027.

Tablas LB_* creadas en Power BI Desktop con powerbi/consultas_linea_base/*.m (leen Linea_Base_Rubiales.xlsx y
agregan la captura de la Power App desde el parámetro InicioPrueba como periodo "Prueba <año>").
No usan medidas nuevas: solo agregaciones nativas (mediana, promedio) con Periodo como serie."""
import json
import sections as S
from sections import C, lit, solid, chart, Page, P, RED, INK, textbox, navlabel, navbutton
from pages2 import table, slicer, reflines, AMBER
from scada_native_pages import section, row, note, in_filter, not_blank

PAGES = [("lb01lineabasecrudo01", "Línea base · Crudo", "Línea base crudo"),
         ("lb02lineabaseagua001", "Línea base · Agua", "Línea base agua")]

PER_COL = {"2020 marzo": "#B8860B", "2022 Alberta": "#A7A9AC", "2026": "#231F20",
           "Prueba 2026": "#E06666", "Prueba 2027": "#CC0000", "Prueba 2028": "#7F0000"}
MED, AVG = 6, 1


def AG(ent, col, fn):
    return {"Aggregation": {"Expression": C(ent, col), "Function": fn}}


def per_colors(ent):
    col = C(ent, "Periodo")
    out = [{"properties": {"fill": solid("#6D6E71")}}]
    for v, c in PER_COL.items():
        out.append({"properties": {"fill": solid(c)}, "selector": {"data": [{"scopeId": {"Comparison": {"ComparisonKind": 0, "Left": col,
                                                                                                         "Right": {"Literal": {"Value": f"'{v}'"}}}}}]}})
    return out


def pchart(vtype, title, ent, cat, val, unit, kpis=(), log=False, labels=False, sort=None):
    v = chart(vtype, title, cat, [(val, unit)], series=(C(ent, "Periodo"), "Periodo"), log=log, labels=labels,
              sort=sort or (cat[0], "Ascending"), extra=reflines(*kpis) if kpis else None)
    v["objects"]["dataPoint"] = per_colors(ent)
    return v


def header(pg, title, sub, tpl):
    pg.add(textbox(title, sub), 20, 6, 1880, 86, "titulo")
    nav = S.NAV
    step = 1880 // len(nav)
    for i, (txt, target) in enumerate(nav):
        x = 20 + i * step
        pg.add(navlabel(txt, target == pg.pid, 11 if len(nav) > 10 else 12), x, 100, step - 6, 40, "navl" + str(i))
        pg.add(navbutton(target), x, 100, step - 6, 40, "nav" + str(i))
    return 150


def slicer_row(pg, y, tpl, items, h=62):
    w = (1880 - (len(items) - 1) * 12) // len(items)
    for i, (f, head, single) in enumerate(items):
        pg.add(slicer(tpl["fase"], f, head, single), 20 + i * (w + 12), y, w, h, f"lbs{i}")
    return y + h + 12


GRUPOS = [("FWKO", "FWKO 1–5", (25, "KPI 25 %", RED)), ("TK cabeza", "TK cabeza", (8, "KPI 8 %", RED)),
          ("Tratadores", "Tratadores ET", (1.5, "KPI 1,5 %", RED))]


def build(files, tpl):
    ids = []
    R = "LB_Reboses"
    # ================================================================== CRUDO
    pid, name, _ = PAGES[0]
    pg = Page(files, pid, name)
    y = header(pg, "Línea base · Deshidratación de crudo",
               "BSW de rebose antes de la prueba (2022 Alberta, 2026) frente a la prueba de campo (serie roja «Prueba 2027», captura de la Power App)", tpl)
    y = slicer_row(pg, y, tpl, [(C(R, "Periodo"), "Periodo", False), (C(R, "Equipo"), "Equipo", False), (C(R, "Mes del año"), "Mes del año (1 = enero)", False)])
    y = note(pg, y, "Cómo leer esta página",
             "Cada color es un periodo: ámbar 2020 · gris 2022 Alberta · negro 2026 · rojo prueba 2027. Si la barra roja queda por debajo de la gris y la negra, y el % dentro de KPI sube, "
             "la prueba mejora frente a la línea base. Compare el mismo mes del año con el selector para descontar estacionalidad.", h=64, key="lbnota1")
    y = section(pg, y, "BSW de rebose por equipo · mediana (%)", "Mediana de todas las muestras del periodo · línea punteada = KPI")
    y, _ = row(pg, y, [(pchart("clusteredColumnChart", f"{lab} · mediana BSW %", R, (C(R, "Equipo"), "Equipo"), AG(R, "BSW_pct", MED), "BSW %", [k], labels=True),
                        "md" + g[:3], 1, in_filter(R, "Grupo", [g])) for g, lab, k in GRUPOS], h=360)
    y = section(pg, y, "% de muestras dentro del KPI", "100 = todas las muestras del periodo cumplen el KPI del equipo")
    y, _ = row(pg, y, [(pchart("clusteredColumnChart", f"{lab} · % dentro de KPI", R, (C(R, "Equipo"), "Equipo"), AG(R, "Cumple_pct", AVG), "% cumple", labels=True),
                        "ok" + g[:3], 1, in_filter(R, "Grupo", [g])) for g, lab, k in GRUPOS], h=320)
    y = section(pg, y, "Comportamiento en el tiempo y por hora", "Mismo mes del año en cada periodo · mediana por hora de muestra")
    y, _ = row(pg, y, [(pchart("lineChart", f"{lab} · mediana BSW % por mes del año", R, (C(R, "Mes del año"), "Mes"), AG(R, "BSW_pct", MED), "BSW %", [k]),
                        "ms" + g[:3], 1, in_filter(R, "Grupo", [g])) for g, lab, k in GRUPOS], h=300)
    y, _ = row(pg, y, [(pchart("lineChart", f"{lab} · mediana BSW % por hora de muestra", R, (C(R, "Hora"), "Hora"), AG(R, "BSW_pct", MED), "BSW %", [k]),
                        "hr" + g[:3], 1, in_filter(R, "Grupo", [g])) for g, lab, k in GRUPOS], h=280)
    y = section(pg, y, "Composición del BSW: agua libre, emulsión y sólidos (%)",
                "Promedio por periodo · la emulsión es la que rompe el químico; el agua libre depende de tiempo de residencia, interfase y temperatura")
    comp = []
    for g, lab, _ in GRUPOS:
        v = chart("columnChart", f"{lab} · composición promedio %", (C(R, "Periodo"), "Periodo"),
                  [(AG(R, "Agua_pct", AVG), "Agua libre"), (AG(R, "Emulsion_pct", AVG), "Emulsión"), (AG(R, "Solidos_pct", AVG), "Sólidos")], labels=True,
                  sort=(C(R, "Periodo"), "Ascending"))
        v["objects"]["dataPoint"] = [{"properties": {"fill": solid(c)}, "selector": {"metadata": S.ref(AG(R, f, AVG))}}
                                     for f, c in [("Agua_pct", "#A7A9AC"), ("Emulsion_pct", "#B8860B"), ("Solidos_pct", "#231F20")]]
        comp.append((v, "cp" + g[:3], 1, in_filter(R, "Grupo", [g])))
    y, _ = row(pg, y, comp, h=300)
    y = section(pg, y, "Tanques de almacenamiento (2022) y skim tanks (2026)", "Puesta a punto: KPI ≤ 12 h y BSW fiscalizado ≤ 0,5 %")
    T = "LB_Tanques"
    y, _ = row(pg, y, [(table("Puesta a punto por fiscalización · 2022", [(C(T, "Tanque"), "Tanque"), (C(T, "Fecha"), "Fecha"),
                                                                        (AG(T, "Horas_drenado_a_punto", 0), "h drenado→a punto"), (AG(T, "Horas_recibo_a_punto", 0), "h recibo→a punto"),
                                                                        (AG(T, "BSW_fiscal_pct", 0), "BSW fiscal %"), (AG(T, "Temperatura_F", 0), "Temp. °F")],
                              sort=(C(T, "Fecha"), "Ascending")), "tq", 3),
                       (chart("clusteredColumnChart", "Horas de drenado a punto · promedio por tanque (KPI 12 h)", (C(T, "Tanque"), "Tanque"),
                              [(AG(T, "Horas_drenado_a_punto", AVG), "h")], legend=False, colors=5, extra=reflines((12, "KPI 12 h", RED))), "tqh", 2),
                       (chart("lineChart", "Skim tanks 2026 · mediana BS&W de la nata por mes (%)", (C("LB_Skim", "Mes"), "Mes"),
                              [(AG("LB_Skim", "BSW_total_pct", MED), "BS&W %")], series=(C("LB_Skim", "Equipo"), "Skim"), labels=False,
                              sort=(C("LB_Skim", "Mes"), "Ascending")), "sk", 3)], h=340)
    y = section(pg, y, "Tabla de línea base · crudo", "P10, P50 y P90 de cada equipo y periodo · referencia numérica para el informe de la prueba")
    LR = "LB_Resumen"
    y, _ = row(pg, y, [(table("Línea base por equipo", [(C(LR, "Periodo"), "Periodo"), (C(LR, "Grupo"), "Grupo"), (C(LR, "Equipo"), "Equipo"), (C(LR, "Variable"), "Variable"),
                                                       (AG(LR, "n", 0), "n"), (AG(LR, "P10", 0), "P10"), (AG(LR, "P50", 0), "P50"), (AG(LR, "P90", 0), "P90"),
                                                       (AG(LR, "Max", 0), "Máx"), (AG(LR, "Pct_cumple", 0), "Fracción dentro de KPI")],
                              sort=(C(LR, "Equipo"), "Ascending")), "lbt", 1, not_blank(LR, "Equipo", "lbcr"))], h=420)
    pg.save(height=y + 20)
    ids.append(pid)

    # ================================================================== AGUA
    A = "LB_Agua"
    pid, name, _ = PAGES[1]
    pg = Page(files, pid, name)
    y = header(pg, "Línea base · Tratamiento de agua",
               "G&A y SST por tren y etapa antes de la prueba (marzo 2020, 2022 Alberta) frente a la prueba de campo (Calidad_Agua de la Power App)", tpl)
    y = slicer_row(pg, y, tpl, [(C(A, "Periodo"), "Periodo", False), (C(A, "Tren"), "Tren", False), (C(A, "Uso"), "Uso del agua", False)])
    y = note(pg, y, "Cómo leer esta página",
             "Etapa 1 = entrada a flotación (DAF), 2 = salida DAF, 3 = salida de filtros. La caída entre 1 y 2 mide coagulante y floculante; entre 2 y 3, filtros y retrolavados. "
             "Tren 15 va a vertimiento (KPI G&A 1 ppm); los demás a inyección (KPI 5 ppm). SST ≤ 5 ppm. Marzo 2020 solo tiene datos de filtros.", h=64, key="lbnota2")
    y = section(pg, y, "Remoción por etapa · mediana (ppm, escala log)", "Todas las muestras del periodo y de los trenes elegidos")
    LV = [(5, "KPI inyección 5", RED), (1, "KPI vertimiento 1", AMBER)]
    y, _ = row(pg, y, [(pchart("clusteredColumnChart", "G&A por etapa · mediana ppm", A, (C(A, "Etapa"), "Etapa"), AG(A, "GYA_ppm", MED), "G&A ppm", LV, log=True, labels=True), "eg", 1),
                       (pchart("clusteredColumnChart", "SST por etapa · mediana ppm", A, (C(A, "Etapa"), "Etapa"), AG(A, "SST_ppm", MED), "SST ppm", [(5, "KPI 5", RED)], log=True, labels=True), "es", 1)], h=360)
    y = section(pg, y, "Salida de filtros por tren", "Mediana y % de muestras dentro de KPI · solo etapa 3 Filtros")
    FF = in_filter(A, "Etapa", ["3 Filtros"])
    y, _ = row(pg, y, [(pchart("clusteredColumnChart", "G&A salida filtros · mediana ppm", A, (C(A, "Tren"), "Tren"), AG(A, "GYA_ppm", MED), "G&A ppm", LV, labels=True), "fg", 1, FF),
                       (pchart("clusteredColumnChart", "G&A · % de muestras dentro de KPI", A, (C(A, "Tren"), "Tren"), AG(A, "Cumple_GYA_pct", AVG), "% cumple", labels=True), "fgo", 1, FF),
                       (pchart("clusteredColumnChart", "SST salida filtros · mediana ppm", A, (C(A, "Tren"), "Tren"), AG(A, "SST_ppm", MED), "SST ppm", [(5, "KPI 5", RED)], labels=True), "fs", 1, FF),
                       (pchart("clusteredColumnChart", "SST · % de muestras dentro de KPI", A, (C(A, "Tren"), "Tren"), AG(A, "Cumple_SST_pct", AVG), "% cumple", labels=True), "fso", 1, FF)], h=330)
    y, _ = row(pg, y, [(pchart("lineChart", "G&A salida filtros por hora de muestra · mediana ppm", A, (C(A, "Hora"), "Hora"), AG(A, "GYA_ppm", MED), "G&A ppm", LV), "hg", 1, FF),
                       (pchart("lineChart", "SST salida filtros por hora de muestra · mediana ppm", A, (C(A, "Hora"), "Hora"), AG(A, "SST_ppm", MED), "SST ppm", [(5, "KPI 5", RED)]), "hs", 1, FF)], h=280)
    AD = "LB_AguaDiario"
    y = section(pg, y, "Agua diaria 2022 (Alberta)", "Promedio diario del reporte de laboratorio · volúmenes en gráficas separadas")
    y, _ = row(pg, y, [(chart("lineChart", "G&A promedio diario (ppm)", (C(AD, "Fecha"), "Fecha"), [(AG(AD, "GYA_inyeccion_ppm", AVG), "Inyección"), (AG(AD, "GYA_vertimiento_ppm", AVG), "Vertimiento")],
                              labels=False, extra=reflines((5, "KPI iny 5", RED), (1, "KPI vert 1", AMBER))), "dg", 1),
                       (chart("lineChart", "SST promedio diario (ppm)", (C(AD, "Fecha"), "Fecha"), [(AG(AD, "SST_inyeccion_ppm", AVG), "Inyección"), (AG(AD, "SST_vertimiento_ppm", AVG), "Vertimiento")],
                              labels=False, extra=reflines((5, "KPI 5", RED))), "ds", 1),
                       (chart("lineChart", "Agua inyectada CPF-2 (bbl/d)", (C(AD, "Fecha"), "Fecha"), [(AG(AD, "Agua_inyectada_CPF2_bbl", AVG), "bbl/d")], labels=False, legend=False, colors=1), "dv", 1),
                       (chart("lineChart", "Producción de crudo (bbl/d)", (C(AD, "Fecha"), "Fecha"), [(AG(AD, "Produccion_crudo_bbl", AVG), "bbl/d")], labels=False, legend=False, colors=5), "dp", 1)], h=280)
    Q = "LB_Quimica2020"
    y = section(pg, y, "Química de referencia (marzo 2020) y tabla de línea base de agua", "Dosis históricas para normalizar los resultados de la prueba por ppm inyectado")
    y, _ = row(pg, y, [(table("Química inyectada · marzo 2020 (promedio diario)", [(C(Q, "Producto"), "Producto"), (C(Q, "Ubicacion"), "Ubicación"),
                                                                                  (AG(Q, "GPD", AVG), "GPD prom."), (AG(Q, "PPM", AVG), "ppm prom.")],
                              sort=(C(Q, "Producto"), "Ascending")), "qm", 2),
                       (table("Línea base por tren y etapa", [(C(LR, "Periodo"), "Periodo"), (C(LR, "Tren"), "Tren"), (C(LR, "Uso"), "Uso"), (C(LR, "Etapa"), "Etapa"),
                                                             (C(LR, "Variable"), "Variable"), (AG(LR, "n", 0), "n"), (AG(LR, "P10", 0), "P10"), (AG(LR, "P50", 0), "P50"),
                                                             (AG(LR, "P90", 0), "P90"), (AG(LR, "Pct_cumple", 0), "Fracción dentro de KPI")],
                              sort=(C(LR, "Tren"), "Ascending")), "lba", 3, not_blank(LR, "Tren", "lbag"))], h=420)
    pg.save(height=y + 20)
    ids.append(pid)
    return ids
