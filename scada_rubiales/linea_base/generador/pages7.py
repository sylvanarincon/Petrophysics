"""Una sola hoja de histórico y prueba para agua y crudo (reemplaza las 4 hojas «Histórico y prueba» y «Alertas de comportamiento»).

Mismos selectores para todo: Fecha · Hora · Fase (encabezado sincronizado), Periodo (Dim_Periodo), Área, Grupo, Punto y Variable (LB_Bandas,
que filtra a la vez LB_Diario y LB_Alertas). Alertas:
  - días de 2022 Alberta y 2026 con datos fuera de KPI (LB_Diario[Estado KPI])
  - días de la prueba de campo fuera de KPI y frente a la banda histórica (LB_Alertas), con el día histórico de comportamiento similar."""
import sections as S
from sections import C, M, lit, solid, chart
from pages2 import table, slicer, reflines, pivot
from scada_native_pages import section, row, note, kcard
import pages5 as P5
from pages5 import AG, MED, AVG, SUM, MAX, DI, BA, AL, pchart, ov, fc, header, LEYENDA, RED, AMBER

PAGE = ("lb05aguaycrudo000001", "Histórico y prueba · Agua y crudo", "Hist. y prueba")
PAGES = [PAGE]
DP = "Dim_Periodo"
FIL = [f"TREN {t} · Filtros" for t in (16, 17, 18)]


def build(files, tpl):
    P5._HTPL.update(tpl)
    pid, name, _ = PAGE
    pg = S.Page(files, pid, name)
    y = header(pg, "Histórico y prueba · Agua y crudo (2020, 2022 Alberta, 2026 y prueba de campo)",
               "Valor diario de cada punto frente a su KPI y a su banda histórica · alertas de los días fuera de parámetros en 2022, 2026 y en la prueba")
    y = S.local_slicers(pg, files, tpl, y, S.LB_SLICERS, "ups")
    y = note(pg, y, "Cómo leer esta hoja",
             LEYENDA + " Fecha, hora y fase del encabezado, y Periodo, Área, Grupo, Punto y Variable filtran TODA la hoja (agua y crudo). "
             "Fuera de KPI = el valor diario del punto supera su KPI (BSW FWKO 25 %, TK cabeza 8 %, tratadores 1,5 %; G&A filtros inyección 5 ppm, vertimiento 1 ppm; "
             "SST 5 ppm; NTU 50; BSW fiscalizado 0,5 %; drenado a punto 12 h). Los datos de enero 2027 son DUMMY hasta que se capture la prueba real en la Power App: en ese momento desaparecen solos.",
             h=78, key="upnota")
    y, cards = row(pg, y, [(kcard("Días fuera de KPI 2022", "Días con datos fuera de KPI · 2022 Alberta", None, 0), "k1", 1),
                           (kcard("Días fuera de KPI 2026", "Días con datos fuera de KPI · 2026", None, 0), "k2", 1),
                           (kcard("Días fuera de KPI prueba", "Días con datos fuera de KPI · prueba", ("max", 0.5, 0.1), 0), "k3", 1),
                           (kcard("% dentro de KPI", "% de días-punto dentro de KPI", ("min", 90, 75), 1), "k4", 1),
                           (kcard("Alertas críticas", "Alertas críticas de la prueba vs histórico", ("max", 0.5, 0.1), 0), "k5", 1),
                           (kcard("Alertas", "Alertas de la prueba vs histórico", ("max", 0.5, 0.1), 0), "k6", 1),
                           (kcard("Último día de prueba", "Último día de prueba", None, 0), "k7", 1)], h=100)

    # ------------------------------------------------------------ 1 · alertas: ¿cuándo hubo datos fuera de parámetros?
    y = section(pg, y, "Alertas · días con datos fuera de parámetros (2022 Alberta, 2026 y prueba)",
                "Cada barra = número de puntos fuera de KPI ese día · haga clic en una barra para filtrar la tabla y las gráficas")
    fk = M("Puntos fuera de KPI")
    y, _ = row(pg, y, [(pchart("clusteredColumnChart", f"{lab} · puntos fuera de KPI por día", DI, (C(DI, "Fecha"), "Fecha"), fk, "Puntos fuera de KPI"),
                        "fk" + k, w_, fc((DI, col, per)))
                       for lab, col, per, k, w_ in [("2022 Alberta", "Periodo", ["2022 Alberta"], "22", 2), ("2026", "Periodo", ["2026"], "26", 3),
                                                    ("Prueba de campo", "Fase", ["Prueba"], "pr", 2)]], h=280)
    y, mat = row(pg, y, [(pivot("Días fuera de KPI por punto y periodo", [(C(DI, "Area"), "Área"), (C(DI, "Punto"), "Punto"), (C(DI, "Variable"), "Variable")],
                                [(C(DI, "Periodo"), "Periodo")], [(M("Días con datos fuera de KPI"), "Días fuera de KPI")],
                                heats=[(M("Días con datos fuera de KPI"), (0, 3, 15))]), "fkmat", 2),
                         (table("Días fuera de parámetros · detalle", [(C(DI, "Fecha"), "Fecha"), (C(DI, "Periodo"), "Periodo"), (C(DI, "Area"), "Área"),
                                                                       (C(DI, "Punto"), "Punto"), (C(DI, "Variable"), "Variable"), (AG(DI, "Valor", AVG), "Valor del día"),
                                                                       (AG(DI, "KPI", MAX), "KPI")],
                                colors=[(AG(DI, "Valor", AVG), M("Color fuera de KPI"))], sort=(C(DI, "Fecha"), "Descending")),
                          "fktab", 3, fc((DI, "Estado KPI", ["Fuera de KPI"])))], h=420)

    # ------------------------------------------------------------ 2 · crudo
    y = S.local_slicers(pg, files, tpl, y, S.LB_SLICERS, "us2")
    y = section(pg, y, "Crudo · BSW diario en el mismo calendario", "Cada línea es un periodo sobre el mismo día y mes · línea punteada = KPI")
    y, _ = row(pg, y, [ov(f"{lab} · BSW % diario", [(DI, "Area", ["Crudo"]), (DI, "Grupo", [g]), (DI, "Variable", ["BSW %"])], "BSW %", "uc" + g[:3], 1, [k])
                       for g, lab, k in P5.GRUPOS], h=300)
    y, _ = row(pg, y, [(pchart("clusteredColumnChart", f"{lab} · BSW mediana diaria por equipo", DI, (C(DI, "Punto"), "Equipo"), AG(DI, "Valor", MED), "BSW %", [k], labels=True),
                        "um" + g[:3], 1, fc((DI, "Area", ["Crudo"]), (DI, "Grupo", [g]), (DI, "Variable", ["BSW %"]))) for g, lab, k in P5.GRUPOS], h=300)
    TKF = lambda v: [(DI, "Grupo", ["TK almacenamiento"]), (DI, "Variable", [v])]
    y = section(pg, y, "Crudo · tanques de almacenamiento TK-103 · 203 · 303 (fiscalización)",
                "BSW fiscalizado (KPI ≤ 0,5 %) y horas de drenado a punto (KPI ≤ 12 h) · 2022 Alberta, 2026 (Power App) y prueba")
    y, _ = row(pg, y, [ov("TK almacenamiento · BSW fiscalizado % diario", TKF("BSW fiscal %"), "BSW %", "utkb", 1, [(0.5, "KPI 0,5 %", RED)]),
                       ov("TK almacenamiento · horas de drenado a punto", TKF("Horas a punto h"), "h", "utkh", 1, [(12, "KPI 12 h", RED)]),
                       (pchart("clusteredColumnChart", "BSW fiscalizado · mediana por tanque y periodo (%)", DI, (C(DI, "Punto"), "Tanque"), AG(DI, "Valor", MED), "BSW %",
                               [(0.5, "KPI 0,5 %", RED)], labels=True), "utkm", 1, fc(*TKF("BSW fiscal %"))),
                       (pchart("clusteredColumnChart", "Horas a punto · mediana por tanque y periodo (h)", DI, (C(DI, "Punto"), "Tanque"), AG(DI, "Valor", MED), "h",
                               [(12, "KPI 12 h", RED)], labels=True), "utkn", 1, fc(*TKF("Horas a punto h")))], h=300)

    # ------------------------------------------------------------ 3 · agua
    y = S.local_slicers(pg, files, tpl, y, S.LB_SLICERS, "us3")
    y = section(pg, y, "Agua · salida de filtros y piscina 0005 en el mismo calendario",
                "Trenes de inyección (16–18) y piscina 0005 · G&A, SST y NTU diarios · línea punteada = KPI")
    PZ = lambda v: [(DI, "Area", ["Agua"]), (DI, "Punto", ["PISCINA 0005"]), (DI, "Variable", [v])]
    y, _ = row(pg, y, [ov("Filtros inyección · G&A (ppm)", [(DI, "Variable", ["G&A ppm"]), (DI, "Punto", FIL)], "G&A ppm", "ufg", 1, [(5, "KPI 5", RED)]),
                       ov("Filtros inyección · SST (ppm)", [(DI, "Variable", ["SST ppm"]), (DI, "Punto", FIL)], "SST ppm", "ufs", 1, [(5, "KPI 5", RED)]),
                       ov("Piscina 0005 · G&A (ppm)", PZ("G&A ppm"), "G&A ppm", "upg", 1, [(5, "KPI 5", RED)]),
                       ov("Piscina 0005 · NTU", PZ("NTU"), "NTU", "upn", 1, [(50, "KPI 50", RED)])], h=300)
    y, _ = row(pg, y, [(pchart("clusteredColumnChart", "G&A salida de filtros · mediana diaria por tren (ppm)", DI, (C(DI, "Punto"), "Tren"), AG(DI, "Valor", MED), "G&A ppm",
                               [(5, "KPI inyección 5", RED), (1, "KPI vertimiento 1", AMBER)], labels=True),
                        "uag", 2, fc((DI, "Area", ["Agua"]), (DI, "Variable", ["G&A ppm"]), (DI, "Punto", FIL + ["TREN 15 · Filtros"]))),
                       (pchart("clusteredColumnChart", "Piscina 0005 · mediana diaria por periodo", DI, (C(DI, "Variable"), "Variable"), AG(DI, "Valor", MED), "valor",
                               labels=True), "uap", 1, fc((DI, "Punto", ["PISCINA 0005"]), (DI, "Variable", ["G&A ppm", "NTU"]))),
                       (pchart("clusteredColumnChart", "Remoción de G&A en flotación DAF por tren · mediana %", DI, (C(DI, "Punto"), "Tren"), AG(DI, "Valor", MED), "% remoción",
                               labels=True), "uar", 2, fc((DI, "Variable", ["Remoción G&A DAF %"])))], h=300)

    # ------------------------------------------------------------ 3b · por hora del día
    y = S.local_slicers(pg, files, tpl, y, S.LB_SLICERS, "us4")
    y = section(pg, y, "Por hora del día · histórico y prueba",
                "Mediana de cada hora del reporte por periodo · elija equipo, fecha u hora arriba para ver un punto en detalle")
    RB, AGU, CA = "LB_Reboses", "LB_Agua", "Calidad_Agua"
    HR = lambda e: (C(e, "Hora"), "Hora")
    FF = fc((AGU, "Etapa", ["3 Filtros"]))
    y, _ = row(pg, y, [(pchart("lineChart", "BSW de rebose por hora · mediana % (FWKO, TK cabeza, tratadores)", RB, HR(RB), AG(RB, "BSW_pct", MED), "BSW %"), "uhb", 1),
                       (pchart("lineChart", "G&A salida de filtros por hora · mediana ppm", AGU, HR(AGU), AG(AGU, "GYA_ppm", MED), "G&A ppm", [(5, "KPI 5", RED)]), "uhg", 1, FF),
                       (pchart("lineChart", "SST salida de filtros por hora · mediana ppm", AGU, HR(AGU), AG(AGU, "SST_ppm", MED), "SST ppm", [(5, "KPI 5", RED)]), "uhs", 1, FF),
                       (chart("lineChart", "Piscina 0005 por hora · G&A (ppm) y NTU", (C(CA, "Hora del día"), "Hora"), [(AG(CA, "O/W [ppm]", AVG), "G&A ppm"), (AG(CA, "NTU", AVG), "NTU")],
                              labels=False, extra=reflines((5, "KPI G&A 5", RED), (50, "KPI NTU 50", AMBER))), "uhp", 1, fc((CA, "Punto de muestra", ["PISCINA 0005"])))], h=300)

    # ------------------------------------------------------------ 4 · prueba frente al histórico
    y = S.local_slicers(pg, files, tpl, y, S.LB_SLICERS, "us5")
    y = section(pg, y, "Prueba de campo frente al histórico · alertas y comportamiento similar",
                "Elija un Punto y una Variable arriba para ver su tendencia frente a la banda histórica (P10–P90) · multivariable = todas las variables del punto")
    tr = chart("lineChart", "Prueba vs banda histórica del punto y variable elegidos", (C(DI, "Fecha"), "Fecha"),
               [(M("LB Valor prueba"), "Prueba"), (M("LB P10"), "P10 histórico"), (M("LB P50"), "P50 histórico"), (M("LB P90"), "P90 histórico"), (M("LB KPI"), "KPI")], labels=False)
    tr["objects"]["dataPoint"] = [{"properties": {"fill": solid(c)}, "selector": {"metadata": S.ref(M(m))}}
                                  for m, c in [("LB Valor prueba", RED), ("LB P10", "#A7A9AC"), ("LB P50", "#6D6E71"), ("LB P90", "#A7A9AC"), ("LB KPI", "#231F20")]]
    mv = chart("lineChart", "Multivariable del punto elegido · todas sus variables por fecha", (C(DI, "Fecha"), "Fecha"), [(AG(DI, "Valor", AVG), "Valor")],
               series=(C(DI, "Variable"), "Variable"), labels=False)
    y, _ = row(pg, y, [(tr, "utr", 1, fc((DI, "Fase", ["Prueba"]))), (mv, "umv", 1)], h=320)
    y, _ = row(pg, y, [(pivot("Nivel de alerta por punto y día de prueba (0 mejor · 1 similar · 2 alerta · 3 crítico)", [(C(AL, "Area"), "Área"), (C(AL, "Punto"), "Punto")],
                              [(C(AL, "Fecha"), "Fecha")], [(AG(AL, "Nivel", MAX), "Nivel")], heats=[(AG(AL, "Nivel", MAX), (0, 1.5, 3))]), "uheat", 1)], h=380)
    cols = [(C(AL, "Fecha"), "Fecha"), (C(AL, "Area"), "Área"), (C(AL, "Punto"), "Punto"), (C(AL, "Variable"), "Variable"), (AG(AL, "Valor", SUM), "Valor"),
            (AG(AL, "P10", SUM), "P10 hist."), (AG(AL, "P50", SUM), "P50 hist."), (AG(AL, "P90", SUM), "P90 hist."), (AG(AL, "KPI", SUM), "KPI"),
            (C(AL, "Estado"), "Estado"), (C(AL, "Comportamiento similar"), "Día histórico similar y qué pasó después")]
    det = table("Alertas de la prueba día a día", cols, colors=[(C(AL, "Estado"), M("Color nivel alerta"))], sort=(C(AL, "Fecha"), "Descending"))
    det["objects"]["values"][0]["properties"]["wordWrap"] = lit("true")
    y, _ = row(pg, y, [(det, "udet", 1)], h=440)
    pg.save(height=y + 20)
    return [pid]
