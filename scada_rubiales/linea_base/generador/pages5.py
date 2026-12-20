"""Histórico (2020, 2022 Alberta, 2026) + prueba de campo 2027: análisis por hoja del Excel de línea base y alertas de comportamiento.

Tablas (consultas M en powerbi/consultas_linea_base, incorporadas en la plantilla .pbit):
  LB_Reboses, LB_Agua, LB_Tanques  -> histórico + captura de la Power App desde InicioPrueba (Periodo = "Prueba <año>")
  LB_Skim, LB_AguaDiario, LB_Quimica2020, LB_Resumen -> hojas del Excel
  LB_Diario (valor diario por punto/variable), LB_Bandas (P10–P90 histórico por punto), LB_Alertas (cada día de prueba vs su histórico)
Medidas: hist/lb_measures.py."""
import sections as S
from sections import C, M, lit, solid, chart, Page, RED, textbox, navlabel, navbutton
from pages2 import table, slicer, reflines, scatter, pivot, AMBER, GREEN
from scada_native_pages import section, row, note, in_filter, not_blank, kcard
import native_scada as N

PAGES = [("lb01lineabasecrudo01", "Histórico y prueba · Crudo", "Hist. crudo"),
         ("lb02lineabaseagua001", "Histórico y prueba · Agua", "Hist. agua"),
         ("lb03tanquesskimquim1", "Histórico y prueba · Tanques, skims y química", "Hist. tanques"),
         ("lb04alertashistorico", "Alertas de comportamiento vs histórico", "Alertas hist.")]

PER_COL = {"2020 marzo": "#B8860B", "2022 Alberta": "#A7A9AC", "2026": "#231F20",
           "Prueba 2026": "#E06666", "Prueba 2027": "#CC0000", "Prueba 2028": "#7F0000"}
MED, AVG, SUM, MAX = 6, 1, 0, 4
TRENES = [f"TREN {i:02d}" for i in range(1, 22)]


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


def fc(*items):
    """Filtro de visual con varias condiciones: fc((tabla, columna, [valores]), ...)"""
    return N.filter_config(list(items), "lb" + "".join(i[1] for i in items))


_HTPL = {}


def header(pg, title, sub):
    """Mismo encabezado que el resto del informe: navegación + Fecha · Hora del reporte · Fase sincronizados."""
    S.header(pg, pg.files, title, sub, _HTPL)
    return 150


def slicer_row(pg, y, tpl, items, h=62):
    w = (1880 - (len(items) - 1) * 12) // len(items)
    names = []
    for i, (f, head, single) in enumerate(items):
        names.append(pg.add(slicer(tpl["fase"], f, head, single), 20 + i * (w + 12), y, w, h, f"lbs{i}"))
    return y + h + 12, names


LEYENDA = "Colores por periodo: ámbar 2020 · gris 2022 Alberta · negro 2026 · rojo prueba de campo (captura de la Power App desde el parámetro InicioPrueba)."
GRUPOS = [("FWKO", "FWKO 1–5", (25, "KPI 25 %", RED)), ("TK cabeza", "TK cabeza", (8, "KPI 8 %", RED)),
          ("Tratadores", "Tratadores ET", (1.5, "KPI 1,5 %", RED))]
DI, BA, AL = "LB_Diario", "LB_Bandas", "LB_Alertas"


def ov(title, flt, unit, key, w=1, kpis=()):
    """Mismo calendario para todos los periodos: valor diario sobre la fecha comparable (año 2000). Devuelve un ítem de row()."""
    v = pchart("lineChart", title, DI, (C(DI, "Fecha comparable"), "Fecha (día y mes)"), AG(DI, "Valor", AVG), unit, kpis)
    return (v, key, w, fc(*flt)) if flt else (v, key, w)


def build(files, tpl):
    _HTPL.update(tpl)
    ids = []
    R = "LB_Reboses"
    # ================================================================== 1 · CRUDO (hoja hReboses)
    pid, name, _ = PAGES[0]
    pg = Page(files, pid, name)
    y = header(pg, "Histórico y prueba · Deshidratación de crudo (hoja hReboses)",
               "BSW, agua libre, emulsión y sólidos del rebose de FWKO, TK cabeza y tratadores: 2022 Alberta, 2026 y prueba de campo")
    y, _ = slicer_row(pg, y, tpl, [(C(R, "Periodo"), "Periodo", False), (C(R, "Equipo"), "Equipo", False), (C(R, "Mes del año"), "Mes del año (1 = enero)", False)])
    y = note(pg, y, "Cómo leer esta página", LEYENDA + " Si la barra roja queda por debajo de la gris y la negra y su % dentro de KPI sube, la prueba mejora. "
             "Las alertas día a día están en la página «Alertas de comportamiento».", h=64, key="lbnota1")
    y = section(pg, y, "Histórico y prueba sobre el mismo calendario · BSW % diario",
                "Cada línea es un periodo puesto sobre el mismo día y mes: la prueba 2027 se compara con lo que pasó en esas mismas fechas en años anteriores")
    y, _ = row(pg, y, [ov(f"{lab} · BSW % diario (promedio de equipos)", [(DI, "Area", ["Crudo"]), (DI, "Grupo", [g]), (DI, "Variable", ["BSW %"])], "BSW %",
                          "ov" + g[:3], 1, [k]) for g, lab, k in GRUPOS], h=320)
    y = section(pg, y, "BSW de rebose por equipo · mediana (%)", "Mediana de todas las muestras del periodo · línea punteada = KPI")
    y, _ = row(pg, y, [(pchart("clusteredColumnChart", f"{lab} · mediana BSW %", R, (C(R, "Equipo"), "Equipo"), AG(R, "BSW_pct", MED), "BSW %", [k], labels=True),
                        "md" + g[:3], 1, in_filter(R, "Grupo", [g])) for g, lab, k in GRUPOS], h=340)
    y = section(pg, y, "% de muestras dentro del KPI", "100 = todas las muestras del periodo cumplen el KPI del equipo")
    y, _ = row(pg, y, [(pchart("clusteredColumnChart", f"{lab} · % dentro de KPI", R, (C(R, "Equipo"), "Equipo"), AG(R, "Cumple_pct", AVG), "% cumple", labels=True),
                        "ok" + g[:3], 1, in_filter(R, "Grupo", [g])) for g, lab, k in GRUPOS], h=300)
    y = section(pg, y, "Estacionalidad y hora de muestra", "Mediana por mes del año y por hora · ¿hay meses u horas del día con peor separación?")
    y, _ = row(pg, y, [(pchart("lineChart", f"{lab} · mediana BSW % por mes del año", R, (C(R, "Mes del año"), "Mes"), AG(R, "BSW_pct", MED), "BSW %", [k]),
                        "ms" + g[:3], 1, in_filter(R, "Grupo", [g])) for g, lab, k in GRUPOS], h=280)
    y, _ = row(pg, y, [(pchart("lineChart", f"{lab} · mediana BSW % por hora de muestra", R, (C(R, "Hora"), "Hora"), AG(R, "BSW_pct", MED), "BSW %", [k]),
                        "hr" + g[:3], 1, in_filter(R, "Grupo", [g])) for g, lab, k in GRUPOS], h=260)
    y = section(pg, y, "Composición del BSW y fracción de emulsión",
                "Agua libre = tiempo de residencia, interfase y temperatura · emulsión = lo que debe romper el químico")
    comp = []
    for g, lab, _ in GRUPOS:
        v = chart("columnChart", f"{lab} · composición promedio %", (C(R, "Periodo"), "Periodo"),
                  [(AG(R, "Agua_pct", AVG), "Agua libre"), (AG(R, "Emulsion_pct", AVG), "Emulsión"), (AG(R, "Solidos_pct", AVG), "Sólidos")], labels=True,
                  sort=(C(R, "Periodo"), "Ascending"))
        v["objects"]["dataPoint"] = [{"properties": {"fill": solid(c)}, "selector": {"metadata": S.ref(AG(R, f, AVG))}}
                                     for f, c in [("Agua_pct", "#A7A9AC"), ("Emulsion_pct", "#B8860B"), ("Solidos_pct", "#231F20")]]
        comp.append((v, "cp" + g[:3], 1, in_filter(R, "Grupo", [g])))
    y, _ = row(pg, y, comp, h=280)
    y, _ = row(pg, y, [(pchart("clusteredColumnChart", f"{lab} · emulsión como % del BSW", R, (C(R, "Equipo"), "Equipo"), AG(R, "Emulsion_de_BSW_pct", AVG), "% del BSW", labels=True),
                        "fe" + g[:3], 1, in_filter(R, "Grupo", [g])) for g, lab, _ in GRUPOS], h=280)
    LR = "LB_Resumen"
    y = section(pg, y, "Línea base numérica · hoja LineaBase", "P10, P50 y P90 de cada equipo y periodo")
    y, _ = row(pg, y, [(table("Línea base por equipo y periodo", [(C(LR, "Periodo"), "Periodo"), (C(LR, "Grupo"), "Grupo"), (C(LR, "Equipo"), "Equipo"), (C(LR, "Variable"), "Variable"),
                                                                 (AG(LR, "n", SUM), "n"), (AG(LR, "P10", SUM), "P10"), (AG(LR, "P50", SUM), "P50"), (AG(LR, "P90", SUM), "P90"),
                                                                 (AG(LR, "Max", SUM), "Máx"), (AG(LR, "Pct_cumple", SUM), "Fracción dentro de KPI")],
                              sort=(C(LR, "Equipo"), "Ascending")), "lbt", 1, not_blank(LR, "Equipo", "lbcr"))], h=380)
    pg.save(height=y + 20)
    ids.append(pid)

    # ================================================================== 2 · AGUA (hojas hAguaTrenes y hAguaDiario)
    A = "LB_Agua"
    pid, name, _ = PAGES[1]
    pg = Page(files, pid, name)
    y = header(pg, "Histórico y prueba · Tratamiento de agua (hojas hAguaTrenes y hAguaDiario)",
               "G&A y SST por tren y etapa (marzo 2020, 2022 Alberta) frente a la prueba de campo (Calidad_Agua de la Power App)")
    y, _ = slicer_row(pg, y, tpl, [(C(A, "Periodo"), "Periodo", False), (C(A, "Tren"), "Tren", False), (C(A, "Uso"), "Uso del agua", False)])
    y = note(pg, y, "Cómo leer esta página", LEYENDA + " Etapa 1 = entrada a flotación (DAF), 2 = salida DAF, 3 = salida de filtros. Tren 15 = vertimiento (KPI G&A 1 ppm); "
             "los demás = inyección (5 ppm). SST ≤ 5 ppm. Marzo 2020 solo tiene filtros.", h=64, key="lbnota2")
    LV = [(5, "KPI inyección 5", RED), (1, "KPI vertimiento 1", AMBER)]
    y = section(pg, y, "Remoción por etapa · mediana (ppm, escala log)", "Todas las muestras del periodo y de los trenes elegidos")
    y, _ = row(pg, y, [(pchart("clusteredColumnChart", "G&A por etapa · mediana ppm", A, (C(A, "Etapa"), "Etapa"), AG(A, "GYA_ppm", MED), "G&A ppm", LV, log=True, labels=True), "eg", 1),
                       (pchart("clusteredColumnChart", "SST por etapa · mediana ppm", A, (C(A, "Etapa"), "Etapa"), AG(A, "SST_ppm", MED), "SST ppm", [(5, "KPI 5", RED)], log=True, labels=True), "es", 1),
                       (pchart("clusteredColumnChart", "Remoción de G&A en flotación DAF por tren · mediana diaria %", DI, (C(DI, "Punto"), "Tren"), AG(DI, "Valor", MED), "% remoción", labels=True),
                        "rem", 1, fc((DI, "Variable", ["Remoción G&A DAF %"])))], h=340)
    FF = in_filter(A, "Etapa", ["3 Filtros"])
    y = section(pg, y, "Salida de filtros por tren", "Mediana y % de muestras dentro de KPI · solo etapa 3 Filtros")
    y, _ = row(pg, y, [(pchart("clusteredColumnChart", "G&A salida filtros · mediana ppm", A, (C(A, "Tren"), "Tren"), AG(A, "GYA_ppm", MED), "G&A ppm", LV, labels=True), "fg", 1, FF),
                       (pchart("clusteredColumnChart", "G&A · % de muestras dentro de KPI", A, (C(A, "Tren"), "Tren"), AG(A, "Cumple_GYA_pct", AVG), "% cumple", labels=True), "fgo", 1, FF),
                       (pchart("clusteredColumnChart", "SST salida filtros · mediana ppm", A, (C(A, "Tren"), "Tren"), AG(A, "SST_ppm", MED), "SST ppm", [(5, "KPI 5", RED)], labels=True), "fs", 1, FF),
                       (pchart("clusteredColumnChart", "SST · % de muestras dentro de KPI", A, (C(A, "Tren"), "Tren"), AG(A, "Cumple_SST_pct", AVG), "% cumple", labels=True), "fso", 1, FF)], h=310)
    FIL = [f"{t} · Filtros" for t in TRENES + ["TREN 15", "TREN 16", "TREN 17", "TREN 18"]]
    y = section(pg, y, "Histórico y prueba sobre el mismo calendario · salida de filtros de inyección",
                "Promedio diario de los trenes de inyección por día y mes · la prueba se compara con las mismas fechas de años anteriores")
    y, _ = row(pg, y, [ov("G&A salida filtros · inyección (ppm)", [(DI, "Variable", ["G&A ppm"]), (DI, "Grupo", ["Inyección"]), (DI, "Punto", FIL)], "G&A ppm", "ovg", 1, [(5, "KPI 5", RED)]),
                       ov("SST salida filtros · inyección (ppm)", [(DI, "Variable", ["SST ppm"]), (DI, "Grupo", ["Inyección"]), (DI, "Punto", FIL)], "SST ppm", "ovs", 1, [(5, "KPI 5", RED)])], h=300)
    PZ = lambda var: [(DI, "Area", ["Agua"]), (DI, "Punto", ["PISCINA 0005"]), (DI, "Variable", [var])]
    y = section(pg, y, "Piscina 0005 · agua de inyección: G&A y NTU (2022 Alberta, 2026 y prueba)",
                "2026 = promedio de los dos analistas (hoja PROMEDIOS ANALISTAS de Agua_2) · 2022 = hAguaDiario · prueba = Calidad_Agua de la Power App")
    y, _ = row(pg, y, [ov("Piscina 0005 · G&A diario (ppm)", PZ("G&A ppm"), "G&A ppm", "pzg", 1, [(5, "KPI 5", RED)]),
                       ov("Piscina 0005 · NTU diario", PZ("NTU"), "NTU", "pzn", 1, [(50, "KPI 50", RED)]),
                       ov("Piscina 0005 · SST diario (ppm)", PZ("SST ppm"), "SST ppm", "pzs", 1, [(5, "KPI 5", RED)])], h=300)
    y, _ = row(pg, y, [(pchart("clusteredColumnChart", "Piscina 0005 · G&A mediana diaria por periodo (ppm)", DI, (C(DI, "Periodo"), "Periodo"), AG(DI, "Valor", MED), "G&A ppm",
                               [(5, "KPI 5", RED)], labels=True), "pzgm", 1, fc(*PZ("G&A ppm"))),
                       (pchart("clusteredColumnChart", "Piscina 0005 · NTU mediana diaria por periodo", DI, (C(DI, "Periodo"), "Periodo"), AG(DI, "Valor", MED), "NTU",
                               [(50, "KPI 50", RED)], labels=True), "pznm", 1, fc(*PZ("NTU"))),
                       (pchart("lineChart", "Piscina 0005 · G&A por fecha (ppm)", DI, (C(DI, "Fecha"), "Fecha"), AG(DI, "Valor", AVG), "G&A ppm",
                               [(5, "KPI 5", RED)]), "pzgf", 1, fc(*PZ("G&A ppm"))),
                       (pchart("lineChart", "Piscina 0005 · NTU por fecha", DI, (C(DI, "Fecha"), "Fecha"), AG(DI, "Valor", AVG), "NTU",
                               [(50, "KPI 50", RED)]), "pznf", 1, fc(*PZ("NTU")))], h=300)
    y, _ = row(pg, y, [(pchart("lineChart", "G&A salida filtros por hora de muestra · mediana ppm", A, (C(A, "Hora"), "Hora"), AG(A, "GYA_ppm", MED), "G&A ppm", LV), "hg", 1, FF),
                       (pchart("lineChart", "SST salida filtros por hora de muestra · mediana ppm", A, (C(A, "Hora"), "Hora"), AG(A, "SST_ppm", MED), "SST ppm", [(5, "KPI 5", RED)]), "hs", 1, FF)], h=260)
    AD = "LB_AguaDiario"
    y = section(pg, y, "Agua diaria 2022 · hoja hAguaDiario", "Promedio diario del laboratorio · ¿la carga de agua explica la calidad?")
    y, _ = row(pg, y, [(chart("lineChart", "G&A promedio diario (ppm)", (C(AD, "Fecha"), "Fecha"), [(AG(AD, "GYA_inyeccion_ppm", AVG), "Inyección"), (AG(AD, "GYA_vertimiento_ppm", AVG), "Vertimiento")],
                              labels=False, extra=reflines((5, "KPI iny 5", RED), (1, "KPI vert 1", AMBER))), "dg", 1),
                       (chart("lineChart", "SST promedio diario (ppm)", (C(AD, "Fecha"), "Fecha"), [(AG(AD, "SST_inyeccion_ppm", AVG), "Inyección"), (AG(AD, "SST_vertimiento_ppm", AVG), "Vertimiento")],
                              labels=False, extra=reflines((5, "KPI 5", RED))), "ds", 1),
                       (scatter("Agua inyectada (bbl/d) vs G&A de inyección (ppm) · cada punto es un día", (C(AD, "Fecha"), "Fecha"),
                                (AG(AD, "Agua_inyectada_CPF2_bbl", SUM), "Agua inyectada bbl/d"), (AG(AD, "GYA_inyeccion_ppm", SUM), "G&A ppm")), "sc1", 1),
                       (scatter("Producción de crudo (bbl/d) vs SST de inyección (ppm) · cada punto es un día", (C(AD, "Fecha"), "Fecha"),
                                (AG(AD, "Produccion_crudo_bbl", SUM), "Crudo bbl/d"), (AG(AD, "SST_inyeccion_ppm", SUM), "SST ppm")), "sc2", 1)], h=300)
    y, _ = row(pg, y, [(chart("lineChart", "Agua inyectada CPF-2 (bbl/d)", (C(AD, "Fecha"), "Fecha"), [(AG(AD, "Agua_inyectada_CPF2_bbl", AVG), "bbl/d")], labels=False, legend=False, colors=1), "dv", 1),
                       (chart("lineChart", "Agua tratada CPF-1 línea 36\" y CPF-2 (bbl/d)", (C(AD, "Fecha"), "Fecha"),
                              [(AG(AD, "Agua_tratada_CPF1_L36_bbl", AVG), "CPF-1 L36"), (AG(AD, "Agua_tratada_CPF2_bbl", AVG), "CPF-2")], labels=False), "dt", 1),
                       (chart("lineChart", "Producción de crudo (bbl/d)", (C(AD, "Fecha"), "Fecha"), [(AG(AD, "Produccion_crudo_bbl", AVG), "bbl/d")], labels=False, legend=False, colors=5), "dp", 1)], h=260)
    LR = "LB_Resumen"
    y = section(pg, y, "Línea base numérica · hoja LineaBase", "P10, P50 y P90 por tren, etapa y periodo")
    y, _ = row(pg, y, [(table("Línea base por tren y etapa", [(C(LR, "Periodo"), "Periodo"), (C(LR, "Tren"), "Tren"), (C(LR, "Uso"), "Uso"), (C(LR, "Etapa"), "Etapa"),
                                                             (C(LR, "Variable"), "Variable"), (AG(LR, "n", SUM), "n"), (AG(LR, "P10", SUM), "P10"), (AG(LR, "P50", SUM), "P50"),
                                                             (AG(LR, "P90", SUM), "P90"), (AG(LR, "Pct_cumple", SUM), "Fracción dentro de KPI")],
                              sort=(C(LR, "Tren"), "Ascending")), "lba", 1, not_blank(LR, "Tren", "lbag"))], h=380)
    pg.save(height=y + 20)
    ids.append(pid)

    # ================================================================== 3 · TANQUES, SKIMS Y QUÍMICA
    T, SK, Q = "LB_Tanques", "LB_Skim", "LB_Quimica2020"
    pid, name, _ = PAGES[2]
    pg = Page(files, pid, name)
    y = header(pg, "Histórico y prueba · Tanques, skims y química (hojas hTanquesPuntoAPunto, hSkimNata y hQuimica2020)",
               "Puesta a punto y BSW fiscalizado (2022 y prueba) · BS&W de la nata de skims (2026) · dosis de química de referencia (marzo 2020)")
    y, _ = slicer_row(pg, y, tpl, [(C(T, "Periodo"), "Periodo de tanques", False), (C(T, "Tanque"), "Tanque", False), (C(SK, "Equipo"), "Skim tank", False)])
    y = section(pg, y, "Tanques de almacenamiento · puesta a punto", "KPI: drenado → a punto ≤ 12 h y BSW fiscalizado ≤ 0,5 % · en la prueba se usa «Tiempo puesta a punto» de Calidad_Crudo")
    y, _ = row(pg, y, [(pchart("clusteredColumnChart", "Horas de drenado a punto · mediana por tanque", T, (C(T, "Tanque"), "Tanque"), AG(T, "Horas_drenado_a_punto", MED), "h",
                               [(12, "KPI 12 h", RED)], labels=True), "th", 1),
                       (pchart("clusteredColumnChart", "BSW fiscalizado · mediana por tanque (%)", T, (C(T, "Tanque"), "Tanque"), AG(T, "BSW_fiscal_pct", MED), "BSW %",
                               [(0.5, "KPI 0,5 %", RED)], labels=True), "tb", 1),
                       (pchart("clusteredColumnChart", "% de fiscalizaciones que cumplen 12 h y 0,5 %", T, (C(T, "Tanque"), "Tanque"), AG(T, "Cumple_pct", AVG), "% cumple", labels=True), "tc", 1)], h=320)
    y, _ = row(pg, y, [(scatter("Horas de drenado a punto vs BSW fiscalizado · cada punto es una fiscalización", (C(T, "Evento"), "Fiscalización"),
                                (AG(T, "Horas_drenado_a_punto", SUM), "Horas drenado → a punto"), (AG(T, "BSW_fiscal_pct", SUM), "BSW fiscal %")), "ts1", 1),
                       (scatter("Temperatura vs horas de drenado a punto · ¿más caliente = más rápido?", (C(T, "Evento"), "Fiscalización"),
                                (AG(T, "Temperatura_F", SUM), "Temperatura °F"), (AG(T, "Horas_drenado_a_punto", SUM), "Horas drenado → a punto")), "ts2", 1),
                       (pchart("lineChart", "Horas de drenado a punto por fecha", T, (C(T, "Fecha"), "Fecha"), AG(T, "Horas_drenado_a_punto", AVG), "h", [(12, "KPI 12 h", RED)]), "tt", 1)], h=320)
    y, _ = row(pg, y, [(table("Fiscalizaciones (histórico y prueba)", [(C(T, "Periodo"), "Periodo"), (C(T, "Tanque"), "Tanque"), (C(T, "A_punto"), "A punto"),
                                                                       (AG(T, "Horas_drenado_a_punto", SUM), "h drenado→a punto"), (AG(T, "Horas_recibo_a_punto", SUM), "h recibo→a punto"),
                                                                       (AG(T, "BSW_fiscal_pct", SUM), "BSW fiscal %"), (AG(T, "Temperatura_F", SUM), "Temp. °F")],
                              sort=(C(T, "A_punto"), "Descending")), "ttb", 1)], h=320)
    y = section(pg, y, "Skim tanks · BS&W de la nata recuperada (2026)", "Menor BS&W = nata más limpia que vuelve al proceso · sin captura de nata en la Power App (solo histórico)")
    y, _ = row(pg, y, [(chart("lineChart", "BS&W de la nata por mes · mediana %", (C(SK, "Mes"), "Mes"), [(AG(SK, "BSW_total_pct", MED), "BS&W %")],
                              series=(C(SK, "Equipo"), "Skim"), labels=False, sort=(C(SK, "Mes"), "Ascending")), "sk1", 2),
                       (chart("clusteredColumnChart", "BS&W de la nata por skim · mediana %", (C(SK, "Equipo"), "Skim"), [(AG(SK, "BSW_total_pct", MED), "BS&W %")],
                              legend=False, colors=1), "sk2", 1)], h=300)
    v = chart("barChart", "Composición promedio de la nata por skim (%)", (C(SK, "Equipo"), "Skim"),
              [(AG(SK, "Agua_pct", AVG), "Agua"), (AG(SK, "Emulsion_pct", AVG), "Emulsión"), (AG(SK, "Solidos_pct", AVG), "Sólidos")], labels=True)
    v["objects"]["dataPoint"] = [{"properties": {"fill": solid(c)}, "selector": {"metadata": S.ref(AG(SK, f, AVG))}}
                                 for f, c in [("Agua_pct", "#A7A9AC"), ("Emulsion_pct", "#B8860B"), ("Solidos_pct", "#231F20")]]
    y, _ = row(pg, y, [(v, "sk3", 1),
                       (table("Mediciones de nata", [(C(SK, "Fecha"), "Fecha"), (C(SK, "Equipo"), "Skim"), (AG(SK, "Agua_pct", SUM), "Agua %"), (AG(SK, "Emulsion_pct", SUM), "Emulsión %"),
                                                     (AG(SK, "Solidos_pct", SUM), "Sólidos %"), (AG(SK, "BSW_total_pct", SUM), "BS&W %")], sort=(C(SK, "Fecha"), "Descending")), "sk4", 1)], h=300)
    y = section(pg, y, "Química de referencia · marzo 2020", "Dosis históricas por producto para normalizar los resultados de la prueba (ppm inyectado)")
    y, _ = row(pg, y, [(chart("clusteredBarChart", "GPD promedio por producto", (C(Q, "Producto"), "Producto"), [(AG(Q, "GPD", AVG), "GPD")], legend=False, colors=0), "q1", 1),
                       (chart("clusteredBarChart", "PPM promedio por producto", (C(Q, "Producto"), "Producto"), [(AG(Q, "PPM", AVG), "ppm")], legend=False, colors=3), "q2", 1),
                       (chart("lineChart", "PPM diario por producto · marzo 2020", (C(Q, "Fecha"), "Fecha"), [(AG(Q, "PPM", AVG), "ppm")], series=(C(Q, "Producto"), "Producto"),
                              labels=False, log=True), "q3", 2)], h=300)
    y, _ = row(pg, y, [(table("Química inyectada · marzo 2020 (promedio diario)", [(C(Q, "Producto"), "Producto"), (C(Q, "Nombre_reporte"), "Nombre en el reporte"), (C(Q, "Ubicacion"), "Ubicación"),
                                                                                  (AG(Q, "GPD", AVG), "GPD prom."), (AG(Q, "PPM", AVG), "ppm prom."), (AG(Q, "GPD", MAX), "GPD máx.")],
                              sort=(C(Q, "Producto"), "Ascending")), "q4", 1)], h=280)
    pg.save(height=y + 20)
    ids.append(pid)

    # ================================================================== 4 · ALERTAS
    pid, name, _ = PAGES[3]
    pg = Page(files, pid, name)
    y = header(pg, "Alertas de comportamiento · prueba de campo frente al histórico",
               "Cada día de prueba de cada punto se compara con todos sus días históricos (2020, 2022 Alberta, 2026) · se actualiza con cada captura de la Power App")
    y, sl = slicer_row(pg, y, tpl, [(C(BA, "Area"), "Área", False), (C(BA, "Punto"), "Punto (para la gráfica de tendencia)", True),
                                    (C(BA, "Variable"), "Variable (para la gráfica de tendencia)", True)])
    y = note(pg, y, "Cómo se calcula la alerta",
             "Rojo = crítico: fuera de KPI y peor que el 90 % de los días históricos, o 3 días seguidos peor que el histórico · Ámbar = alerta: fuera de KPI o peor que el P90 histórico · "
             "Gris = similar al histórico (entre P10 y P90) · Verde = mejor que el histórico. «Comportamiento similar» = día histórico con valor y cambio diario más parecidos, y lo que pasó al día siguiente.",
             h=70, key="lbnota4")
    y, cards = row(pg, y, [(kcard("Alertas críticas", "Días-punto críticos", ("max", 0.5, 0.1), 0), "c1", 1),
                           (kcard("Alertas", "Días-punto en alerta", ("max", 0.5, 0.1), 0), "c2", 1),
                           (kcard("Días similares al histórico", "Días-punto similares al histórico", None, 0), "c3", 1),
                           (kcard("Días mejores que el histórico", "Días-punto mejores que el histórico", None, 0), "c4", 1),
                           (kcard("Puntos en alerta último día", "Puntos en alerta el último día", ("max", 0.5, 0.1), 0), "c5", 1),
                           (kcard("Último día de prueba", "Último día de prueba capturado", None, 0), "c6", 1)], h=100)
    y = section(pg, y, "Tendencia del punto elegido frente a su banda histórica", "Rojo = valor diario de la prueba · P10, P50 y P90 = rango de los días históricos del mismo punto · KPI")
    tr = chart("lineChart", "Prueba vs banda histórica del punto y variable elegidos", (C(DI, "Fecha"), "Fecha"),
               [(M("LB Valor prueba"), "Prueba"), (M("LB P10"), "P10 histórico"), (M("LB P50"), "P50 histórico"), (M("LB P90"), "P90 histórico"), (M("LB KPI"), "KPI")], labels=False)
    tr["objects"]["dataPoint"] = [{"properties": {"fill": solid(c)}, "selector": {"metadata": S.ref(M(m))}}
                                  for m, c in [("LB Valor prueba", RED), ("LB P10", "#A7A9AC"), ("LB P50", "#6D6E71"), ("LB P90", "#A7A9AC"), ("LB KPI", "#231F20")]]
    y, trn = row(pg, y, [(tr, "trend", 3, fc((DI, "Fase", ["Prueba"]))),
                         ov("Mismo calendario: histórico y prueba del punto elegido", [], "valor", "ovp", 2)], h=340)
    y = section(pg, y, "Mapa de alertas por punto y día", "Nivel: 0 mejor · 1 similar · 2 alerta · 3 crítico (máximo de las variables del punto)")
    y, hm = row(pg, y, [(pivot("Nivel de alerta por punto y fecha", [(C(AL, "Punto"), "Punto")], [(C(AL, "Fecha"), "Fecha")], [(AG(AL, "Nivel", MAX), "Nivel")],
                               heats=[(AG(AL, "Nivel", MAX), (0, 1.5, 3))]), "heat", 1)], h=380)
    y = section(pg, y, "Detalle de alertas y comportamiento histórico similar", "Ordenado por fecha (más reciente primero) · color = nivel de alerta")
    cols = [(C(AL, "Fecha"), "Fecha"), (C(AL, "Punto"), "Punto"), (C(AL, "Variable"), "Variable"), (AG(AL, "Valor", SUM), "Valor"), (AG(AL, "P10", SUM), "P10 hist."),
            (AG(AL, "P50", SUM), "P50 hist."), (AG(AL, "P90", SUM), "P90 hist."), (AG(AL, "KPI", SUM), "KPI"), (AG(AL, "Percentil histórico", SUM), "Percentil hist."),
            (C(AL, "Estado"), "Estado"), (C(AL, "Comportamiento similar"), "Comportamiento histórico similar")]
    det = table("Alertas día a día", cols, colors=[(C(AL, "Estado"), M("Color nivel alerta"))], sort=(C(AL, "Fecha"), "Descending"))
    det["objects"]["values"][0]["properties"]["wordWrap"] = lit("true")
    y, dt = row(pg, y, [(det, "det", 1)], h=460)
    y = section(pg, y, "Línea base por punto (todos los días históricos)", "Base de comparación de las alertas: días, percentiles, media, desviación y % de días dentro de KPI")
    y, bt = row(pg, y, [(table("Bandas históricas por punto y variable", [(C(BA, "Area"), "Área"), (C(BA, "Punto"), "Punto"), (C(BA, "Variable"), "Variable"),
                                                                          (AG(BA, "Dias", SUM), "Días"), (AG(BA, "P10", SUM), "P10"), (AG(BA, "P25", SUM), "P25"), (AG(BA, "P50", SUM), "P50"),
                                                                          (AG(BA, "P75", SUM), "P75"), (AG(BA, "P90", SUM), "P90"), (AG(BA, "Media", SUM), "Media"),
                                                                          (AG(BA, "Desv", SUM), "Desv."), (AG(BA, "KPI", SUM), "KPI"), (AG(BA, "Pct_dias_KPI", SUM), "% días en KPI"),
                                                                          (C(BA, "Periodos"), "Periodos"), (C(BA, "Fecha peor dia"), "Peor día")],
                               sort=(C(BA, "Punto"), "Ascending")), "bands", 1)], h=440)
    # Punto y Variable solo filtran la tendencia; el resto de la página muestra todos los puntos (filtrado solo por Área)
    keep = set(trn)
    pg.save(interactions=[(a, b) for a in sl[1:] for b in cards + hm + dt + bt if b not in keep], height=y + 20)
    ids.append(pid)
    return ids
