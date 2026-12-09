"""Ampliaciones de las hojas 5, 6, 7, 8 y 10 ('Actualizaciones_power_bi'): se agregan debajo de lo existente
(páginas altas, se recorren con la rueda del ratón)."""
import json
import sections as S
from sections import M, C, lit, solid, vid, chart, gradient, Page, P, RED
from pages2 import PAGES, reflines, scatter, table, GREEN, AMBER
from scada_native_pages import kcard, section, row, note, stext, vcalc_table, in_filter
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


def build(files):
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

    # ------------------------------------------------------------ 6 · simulación de tanques (bullets con alertas)
    pg = reopen(files, 5)
    y = section(pg, 1090, "Simulación de tanques · indicadores con alerta", "Cada tarjeta: verde en rango · ámbar atención · rojo fuera de KPI (BSW ≤ 0,5 % en almacenamiento; TK cabeza ≤ 8 %)")
    tanks = [("TK CABEZA 1", 8, 6), ("TK-103", 0.5, 0.4), ("TK-203", 0.5, 0.4), ("TK-303", 0.5, 0.4)]
    w = (1880 - 3 * 14) // 4
    for i, (tk, lim, warn) in enumerate(tanks):
        x = 20 + i * (w + 14)
        pg.add(stext(tk, "", 16), x, y, w, 34, f"tk{i}")
        items = [("BSW Tope", "BSW tope %", ("max", lim, warn), 2), ("BSW Medio", "BSW medio %", ("max", lim, warn), 2), ("BSW Fondo", "BSW fondo %", ("max", lim * 4, lim * 2), 2),
                 ("Emulsion Prom", "Emulsión %", ("max", 1.0, 0.5), 2), ("Colchon Agua ft", "Colchón de agua ft", ("max", 2.0, 1.5), 2), ("Emulsion Tanque in", "Emulsión in", ("max", 12, 8), 1),
                 ("Reposo h", "Reposo h", None, 1), ("Estratificacion pp", "Fondo − tope pp", ("max", 1.0, 0.5), 2)]
        cw = (w - 10) // 2
        for j, (m, lab, rule, dec) in enumerate(items):
            pg.add(kcard(m, lab, rule, dec, 18), x + (j % 2) * (cw + 10), y + 40 + (j // 2) * 92, cw, 84, f"b{i}{j}", in_filter("Tanque", "Tanque", [tk]))
    y += 40 + 4 * 92 + 10
    y = note(pg, y, "Lectura de ingeniería (deshidratación)",
             "• Fondo − tope alto con tope en rango: el tanque estratifica; prolongar reposo y drenar el colchón antes de fiscalizar.\n"
             "• BSW tope > 0,5 % con emulsión > 1 %: emulsión estable; revisar dosis de rompedor (ppm real vs objetivo en Dosificación) y temperatura de tratadores.\n"
             "• Colchón > 1,5 ft: drenar; un colchón alto reduce el volumen útil y el tiempo de residencia del crudo.\n"
             "• Emulsión en interfase creciendo entre perfiles: posible sobredosis o sólidos; contrastar con sólidos % y con el BSW de salida de tratadores.", 120, "ing")
    resave(files, pg, y)

    # ------------------------------------------------------------ 7 · SCADA de skims
    pg = reopen(files, 6)
    y = section(pg, 1090, "SCADA skim tanks · nata, natas recuperadas y tiempo de residencia", "Una columna por skim · rojo/ámbar según espesor de nata y O/W de salida")
    w = (1880 - 3 * 14) // 4
    for i in range(4):
        sk = f"SKIM {i + 1}"; x = 20 + i * (w + 14)
        pg.add(stext(sk, "", 16), x, y, w, 34, f"sk{i}")
        items = [("Nata Total in", "Espesor de nata · in", ("max", 12, 8), 1), ("Emulsion Skim in", "Emulsión · in", ("max", 6, 4), 1),
                 ("% Emulsion en Nata", "% emulsión en nata", ("max", 0.6, 0.45), 2), ("Tiempo residencia skim h", "Tiempo de residencia · h", ("min", 3, 3.5), 1),
                 ("OW Entrada Skim", "O/W entrada · ppm", None, 0), ("OW Salida Skim", "O/W salida · ppm", ("max", 150, 120), 0)]
        cw = (w - 10) // 2
        for j, (m, lab, rule, dec) in enumerate(items):
            pg.add(kcard(m, lab, rule, dec, 18), x + (j % 2) * (cw + 10), y + 40 + (j // 2) * 92, cw, 84, f"k{i}{j}", in_filter("Tanque", "Tanque", [sk]))
    y += 40 + 3 * 92 + 10
    y, _ = row(pg, y, [(kcard("Natas Recuperadas", "Natas recuperadas (todos los skims) · bbl/d", None, 0, 24), "nr", 1),
                       (kcard("Remocion OW %", "Remoción O/W en skims · %", ("min", 0.5, 0.7), 1, 24), "rm", 1),
                       (kcard("Dosis skim GPD", "Rompedor en skim · GPD", None, 1, 24), "ds", 1)], h=96)
    y, _ = row(pg, y, [(chart("clusteredColumnChart", "Espesor de nata y emulsión por skim (in)", (C("Tanque", "Tanque"), "Skim"), [(M("Nata Total in"), "Nata in"), (M("Emulsion Skim in"), "Emulsión in")],
                              labels=True), "natask", 1, in_filter("Tanque", "Tanque", ["SKIM 1", "SKIM 2", "SKIM 3", "SKIM 4"])),
                       (chart("clusteredColumnChart", "Tiempo de residencia por skim (h) · referencia 3–6 h", (C("Tanque", "Tanque"), "Skim"), [(M("Tiempo residencia skim h"), "tR h")],
                              legend=False, extra=reflines((3, "Mín. 3 h", AMBER), (6, "6 h", GREEN))), "trsk", 1, in_filter("Tanque", "Tanque", ["SKIM 1", "SKIM 2", "SKIM 3", "SKIM 4"]))], h=340)
    resave(files, pg, y)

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
