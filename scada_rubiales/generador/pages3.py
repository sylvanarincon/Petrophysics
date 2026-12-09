"""Ampliaciones de las hojas 5, 6, 7, 8 y 10 ('Actualizaciones_power_bi'): se agregan debajo de lo existente
(páginas altas, se recorren con la rueda del ratón)."""
import json
import sections as S
from sections import M, C, lit, solid, vid, chart, gradient, Page, P, RED
from pages2 import PAGES, reflines, scatter, table, GREEN, AMBER
from scada_native_pages import kcard, section, row, note, stext, vcalc_table, in_filter
import native_scada as N
import native_scada as N

F = (C("Calendario", "Fecha"), "Fecha")
BSWL = (0.5, "KPI BSW 0,5 %", RED)


def measure_filter(measure, kind, value, salt):
    """Filtro de nivel visual sobre una medida (p. ej. días de stock ≤ 5)."""
    ent = S.MEAS_TABLE[measure]
    return {"filters": [{"name": "m" + vid(salt, measure)[:12], "field": M(measure), "type": "Advanced",
                         "filter": {"Version": 2, "From": [{"Name": "m", "Entity": ent, "Type": 0}],
                                    "Where": [{"Condition": {"Comparison": {"ComparisonKind": kind,
                                                                            "Left": {"Measure": {"Expression": {"SourceRef": {"Source": "m"}}, "Property": measure}},
                                                                            "Right": {"Literal": {"Value": f"{value}D"}}}}}]}}]}


def reopen(files, idx):
    pid, name, _ = PAGES[idx]
    pg = Page(files, pid, name)
    pg.z = 50000
    return pg


def resave(files, pg, height):
    pj = json.loads(files[P + f"{pg.pid}/page.json"])
    pj["height"] = int(height + 20)
    pj["displayOption"] = "FitToWidth"
    files[P + f"{pg.pid}/page.json"] = json.dumps(pj, ensure_ascii=False).encode()


def build(files, tpl):
    # ------------------------------------------------------------ 5 · puntos críticos por tanquear
    pg = reopen(files, 4)
    y = section(pg, 1090, "Puntos críticos por tanquear", "Solo los puntos con 5 días de stock en piso o menos (rojo ≤ 2 d: tanquear hoy · ámbar ≤ 5 d: programar)")
    y, _ = row(pg, y, [(chart("clusteredBarChart", "Crudo · puntos críticos (días de stock ≤ 5)", (C("Dim_Puntos", "Punto"), "Punto"), [(M("Días de stock piso exacto"), "Días")],
                              legend=False, sort=(M("Días de stock piso exacto"), "Ascending"), extra={"dataPoint": gradient(M("Días de stock piso exacto"), 2, 3.5, 5)}), "critc", 1,
                        measure_filter("Días de stock piso exacto", 4, 5, "c")),
                       (chart("clusteredBarChart", "Agua · puntos críticos (días de stock ≤ 5)", (C("Dim_Puntos_Agua", "Punto"), "Punto"), [(M("Días de stock piso exacto (agua)"), "Días")],
                              legend=False, sort=(M("Días de stock piso exacto (agua)"), "Ascending"), extra={"dataPoint": gradient(M("Días de stock piso exacto (agua)"), 2, 3.5, 5)}), "crita", 1,
                        measure_filter("Días de stock piso exacto (agua)", 4, 5, "a")),
                       (table("Galones a tanquear en puntos críticos · crudo", [(C("Dim_Puntos", "Punto"), "Punto"), (C("Dim_Puntos", "Producto"), "Producto"),
                                                                                  (M("Existencias piso gal"), "Piso gal"), (M("Días de stock piso exacto"), "Días"),
                                                                                  (M("Día próximo tanqueo"), "Próximo tanqueo")]), "critt", 1,
                        measure_filter("Días de stock piso exacto", 4, 5, "t"))], h=420)
    resave(files, pg, y)

    # ------------------------------------------------------------ 6 · SCADA de tanques + bullets
    rebuild_tanques(files, tpl)
    # ------------------------------------------------------------ 7 · SCADA de skims + residencia
    rebuild_skims(files, tpl)

    # ------------------------------------------------------------ 8 · detalle por etapa
    pg = reopen(files, 7)
    y = section(pg, 1090, "Detalle por etapa · tren por tren y skim por skim", "O/W de entrada y salida de cada equipo, ligado al producto y punto de inyección elegidos arriba")
    y, _ = row(pg, y, [(chart("clusteredColumnChart", "Trenes de flotación 15–23: O/W entrada vs salida (ppm)", (C("Dim_Muestras_Agua", "Equipo muestra"), "Tren"), [(M("O/W promedio ppm"), "O/W")],
                              series=(C("Dim_Muestras_Agua", "Posición"), "Posición"), labels=True, extra=reflines((5, "KPI iny 5", RED))), "trenes", 3,
                        in_filter("Dim_Muestras_Agua", "Grupo", ["ENTRADA TRENES", "TRENES DE FLOTACIÓN"])),
                       (chart("clusteredColumnChart", "Skim por skim: O/W de salida (ppm)", (C("Dim_Muestras_Agua", "Equipo muestra"), "Skim"), [(M("O/W promedio ppm"), "O/W")],
                              legend=False, labels=True), "skims", 2, in_filter("Dim_Muestras_Agua", "Grupo", ["SKIM TANKS"]))], h=360)
    y, _ = row(pg, y, [(chart("clusteredColumnChart", "Filtros A/B/C por tren: turbidez (NTU) · KPI 50", (C("Dim_Muestras_Agua", "Equipo muestra"), "Filtro"), [(M("NTU promedio"), "NTU")],
                              legend=False, extra=reflines((50, "KPI 50 NTU", RED))), "filt", 3, in_filter("Dim_Muestras_Agua", "Grupo", ["FILTROS"])),
                       (chart("clusteredColumnChart", "Química por punto de inyección (GPD) · elija producto arriba", (C("Dim_Sistemas_Agua", "Sistema"), "Punto"),
                              [(M("Consumo químico GPD (agua)"), "GPD")], series=(C("Dim_Sistemas_Agua", "Producto corto"), "Producto"), labels=False), "gpdp", 2)], h=360)
    resave(files, pg, y)

    # ------------------------------------------------------------ 10 · más gráficas (se conservan filtro vs %, ΔP antes/después y promedios)
    pg = reopen(files, 9)
    y = section(pg, 1090, "Eficiencia y química por tren · multivariable", "Los selectores Tren / Filtro / Lado de arriba filtran también estas gráficas")
    y, _ = row(pg, y, [(chart("clusteredColumnChart", "Eficiencia: recuperación de ΔP por tren · KPI ≥ 85 %", (C("Retrolavados", "Tren"), "Tren"), [(M("Recuperación ΔP %"), "Recuperación")],
                              legend=False, sort=(C("Retrolavados", "Tren"), "Ascending"), extra={"dataPoint": gradient(M("Recuperación ΔP %"), 0.75, 0.85, 0.95)}), "efi", 1),
                       (chart("clusteredColumnChart", "psi recuperados por galón de química, por tren", (C("Retrolavados", "Tren"), "Tren"), [(M("ΔP recuperado por galón"), "psi/gal")],
                              legend=False, sort=(C("Retrolavados", "Tren"), "Ascending"), colors=2), "psig", 1),
                       (chart("clusteredColumnChart", "Retrolavados y química de remojo por tren", (C("Retrolavados", "Tren"), "Tren"),
                              [(M("N° retrolavados"), "Retrolavados"), (M("Química remojo gal"), "Química gal")], sort=(C("Retrolavados", "Tren"), "Ascending")), "rq", 1)], h=340)
    y, _ = row(pg, y, [(scatter("Multivariable: ΔP antes (psi) vs ΔP recuperado (psi) por evento", (C("Retrolavados", "Evento"), "Evento"),
                                (M("ΔP antes promedio psi"), "ΔP antes"), (M("ΔP recuperado promedio psi"), "ΔP recuperado"), (M("Química remojo gal"), "Química gal")), "sc1", 1),
                       (scatter("Multivariable: química (gal) vs recuperación ΔP por evento", (C("Retrolavados", "Evento"), "Evento"),
                                (M("Química remojo gal"), "Química gal"), (M("Recuperación ΔP %"), "Recuperación"), (M("Remojo promedio min"), "Remojo min")), "sc2", 1),
                       (chart("lineChart", "Costo de química de retrolavado por día (USD)", F, [(M("Costo química USD"), "USD")], legend=False, labels=False), "costo", 1)], h=380)
    resave(files, pg, y)


# =============================================================================== hojas 6 y 7 rehechas
def wipe(files, pid):
    for k in [k for k in files if k.startswith(P + f"{pid}/visuals/")]:
        del files[k]


def bullet(measure, title, lim, warn, tanks, kind="max", dec=None):
    """Bullet nativo: una barra por tanque frente a la línea del KPI; rojo fuera, ámbar cerca, verde bien."""
    f = M(measure)
    if kind == "max":
        cases = [(N.cmp(1, f, N.L(lim)), RED), (N.cmp(1, f, N.L(warn)), AMBER)]
    else:
        cases = [(N.cmp(3, f, N.L(lim)), RED), (N.cmp(3, f, N.L(warn)), AMBER)]
    fill = {"expr": {"Conditional": {"Cases": [{"Condition": c, "Value": {"Literal": {"Value": f"'{col}'"}}} for c, col in cases],
                                      "DefaultValue": {"Literal": {"Value": f"'{GREEN}'"}}}}}
    v = chart("clusteredBarChart", title, (C("Tanque", "Tanque"), "Tanque"), [(f, measure)], legend=False, labels=True,
              extra=reflines((lim, f"KPI {lim}", RED), (warn, f"atención {warn}", AMBER)))
    v["objects"]["dataPoint"] = [{"properties": {"fill": solid(GREEN)}},
                                 {"properties": {"fill": {"solid": {"color": fill}}}, "selector": {"data": [{"dataViewWildcard": {"matchingOption": 1}}], "metadata": S.ref(f)}}]
    return v, in_filter("Tanque", "Tanque", tanks)


def rebuild_tanques(files, tpl):
    import pages2, screens5
    from scada_native_pages import diagram
    pid, name, _ = PAGES[5]
    wipe(files, pid)
    pg = Page(files, pid, name)
    y = pages2.setup(files, pg, "Perfiles de tanques · simulación SCADA", "TK cabeza 1, TK-103, 203 y 303: interfase en vivo, BSW tope / medio / fondo a su altura y resumen con alertas",
                     tpl, [(C("Hora", "Etiqueta"), "Hora del perfil (también filtra la simulación)", False)])
    cards, y = diagram(files, pg, "tanques", screens5.tanques, crop=660, y=y)
    st = ["TK-103", "TK-203", "TK-303"]
    y = section(pg, y + 10, "Resumen por tanque en bullets", "Barra = valor del tanque · línea roja = KPI · línea ámbar = atención (almacenamiento: BSW ≤ 0,5 %; TK cabeza en su propia fila, ref. ≤ 8 %)")
    B = []
    for m, lab, lim, warn in [("BSW Tope", "BSW tope %", 0.5, 0.4), ("BSW Medio", "BSW medio %", 0.5, 0.4), ("BSW Fondo", "BSW fondo %", 2.0, 1.0),
                              ("Emulsion Prom", "Emulsión %", 1.0, 0.5), ("Solidos Prom", "Sólidos %", 0.5, 0.3), ("Estratificacion pp", "Fondo − tope pp", 1.0, 0.5),
                              ("Colchon Agua ft", "Colchón de agua ft", 2.0, 1.5), ("Emulsion Tanque in", "Emulsión en interfase in", 12, 8)]:
        v, fl = bullet(m, f"{lab} · almacenamiento", lim, warn, st)
        B.append((v, "bu" + m[:10], 1, fl))
    y, _ = row(pg, y, B[:4], h=230)
    y, _ = row(pg, y, B[4:], h=230)
    cab = []
    for m, lab, lim, warn in [("BSW Tope", "TK cabeza 1 · BSW tope %", 8, 6), ("BSW Medio", "TK cabeza 1 · BSW medio %", 8, 6), ("BSW Fondo", "TK cabeza 1 · BSW fondo %", 25, 15),
                              ("Colchon Agua ft", "TK cabeza 1 · colchón ft", 2, 1.5)]:
        v, fl = bullet(m, lab, lim, warn, ["TK CABEZA 1"])
        cab.append((v, "bc" + m[:10], 1, fl))
    y, _ = row(pg, y, cab, h=150)
    y = note(pg, y, "Lectura de ingeniería (deshidratación y clarificación)",
             "• Fondo − tope alto con tope en rango: el tanque estratifica; prolongar reposo y drenar el colchón antes de fiscalizar.\n"
             "• BSW tope > 0,5 % con emulsión > 1 %: emulsión estable; revisar ppm real vs objetivo del rompedor (hoja 3) y temperatura de tratadores.\n"
             "• Colchón > 1,5 ft: drenar; reduce volumen útil y tiempo de residencia del crudo.\n"
             "• Alertas de drenaje 'drenando emulsión': cerrar drenaje, el agua drenada arrastra crudo (O/W alto hacia skims).", 120, "ing")
    y, _ = row(pg, y, [(chart("lineChart", "BSW tope, medio y fondo en el tiempo (%) · KPI 0,5 %", (C("tPerfilCrudo", "FechaHora"), "Fecha y hora"),
                              [(M("BSW Tope"), "Tope"), (M("BSW Medio"), "Medio"), (M("BSW Fondo"), "Fondo")], labels=False, colors=1, extra=reflines(BSWL)), "tmf", 1),
                       (chart("lineClusteredColumnComboChart", "Interfases en el tiempo: nivel (ft) vs colchón (ft) y emulsión (in)", (C("tInterfasesTanques", "FechaHora"), "Fecha y hora"),
                              [(M("Nivel total ft"), "Nivel ft")], y2=[(M("Colchon Agua ft"), "Colchón ft"), (M("Emulsion Tanque in"), "Emulsión in")], labels=False, colors=2), "itm", 1)], h=320)
    pg.save(height=int(y + 20))


def rebuild_skims(files, tpl):
    import pages2, screens5
    from scada_native_pages import diagram
    pid, name, _ = PAGES[6]
    wipe(files, pid)
    pg = Page(files, pid, name)
    y = pages2.setup(files, pg, "Skim tanks 1–4 · SCADA", "Espesor de nata, natas recuperadas, O/W entrada vs salida y cálculo del tiempo de residencia",
                     tpl, [(C("Hora", "Etiqueta"), "Hora del perfil (también filtra la simulación)", False)])
    cards, y = diagram(files, pg, "skims", screens5.skims, crop=600, y=y)
    sk = ["SKIM 1", "SKIM 2", "SKIM 3", "SKIM 4"]
    y = section(pg, y + 10, "Bullets por skim", "Barra = valor del skim · línea roja = límite · línea ámbar = atención")
    B = []
    for m, lab, lim, warn, kind in [("Nata Total in", "Espesor de nata in", 12, 8, "max"), ("Emulsion Skim in", "Emulsión in", 6, 4, "max"),
                                    ("% Emulsion en Nata", "% emulsión en nata", 0.6, 0.45, "max"), ("OW Salida Skim", "O/W salida ppm", 150, 120, "max"),
                                    ("Remocion OW %", "Remoción O/W", 0.5, 0.7, "min")]:
        v, fl = bullet(m, lab, lim, warn, sk, kind)
        B.append((v, "bu" + m[:10], 1, fl))
    y, _ = row(pg, y, B, h=240)
    y = section(pg, y, "Cálculo del tiempo de residencia por skim", "Agua útil (ft) × volumen útil / altura útil = agua en el skim (bbl) · caudal por skim = caudal a skims ÷ 4 · tR = agua ÷ caudal × 24 h (cálculo dentro de la tabla)")
    y, _ = row(pg, y, [(vcalc_table("Tiempo de residencia por skim",
                                    [(C("Tanque", "Tanque"), "Skim"), (M("Nivel total ft") if False else {"Aggregation": {"Expression": C("tInterfasesSkim", "Agua útil (ft)"), "Function": 1}}, "Agua útil ft"),
                                     ({"Aggregation": {"Expression": C("Tanque", "Volumen útil (bbl)"), "Function": 4}}, "Vol útil bbl"),
                                     ({"Aggregation": {"Expression": C("Tanque", "Altura útil (ft)"), "Function": 4}}, "Altura ft"),
                                     (M("Caudal agua skims BWPD"), "Caudal skims BWPD"), (M("Nata Total in"), "Nata in"), (M("Natas Recuperadas"), "Natas bbl/d")],
                                    [("Agua en skim bbl", "[Agua útil ft] * DIVIDE([Vol útil bbl], [Altura ft])"),
                                     ("Caudal por skim BWPD", "DIVIDE([Caudal skims BWPD], 4)"),
                                     ("tR h", "DIVIDE([Agua útil ft] * DIVIDE([Vol útil bbl], [Altura ft]) * 24, DIVIDE([Caudal skims BWPD], 4))")]), "tr", 3,
                        in_filter("Tanque", "Tanque", sk)),
                       (chart("lineClusteredColumnComboChart", "Natas recuperadas (bbl/d) vs tiempo de residencia (h)", F,
                              [(M("Natas Recuperadas"), "Natas bbl/d")], y2=[(M("Tiempo residencia skim h"), "tR h"), (M("Nata Total in"), "Nata in")], labels=False), "nat", 2)], h=300)
    y, _ = row(pg, y, [(chart("clusteredColumnChart", "O/W entrada vs salida por skim (ppm)", (C("Tanque", "Tanque"), "Skim"),
                              [(M("OW Entrada Skim"), "Entrada"), (M("OW Salida Skim"), "Salida")], extra=reflines((150, "Ref. salida 150", RED))), "es", 1,
                        in_filter("Tanque", "Tanque", sk)),
                       (chart("lineChart", "Skim: nata, aceite libre y emulsión en el tiempo (in)", (C("tInterfasesSkim", "FechaHora"), "Fecha y hora"),
                              [(M("Nata Total in"), "Nata"), (M("Aceite Libre Skim in"), "Aceite libre"), (M("Emulsion Skim in"), "Emulsión")], labels=False, colors=1), "nt", 1)], h=320)
    pg.save(height=int(y + 20))
