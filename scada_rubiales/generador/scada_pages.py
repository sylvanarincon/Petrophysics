"""5 páginas SCADA (planta/balance, crudo, agua, retrolavados, inventario).
Cada una: diagrama de planta completa (medida SVG, no lo filtran los selectores de equipo) + selectores de equipo/tanque/punto
+ panel de análisis del equipo elegido con gráficas nativas."""
import copy, json
import sections as S
from sections import M, C, lit, s, solid, vid, chart, card, gradient, clone, find, Page, P, RED
from pages2 import slicer, reflines, scatter, GREEN, AMBER

SCADA_PAGES = [("sc01planta0000000001", "SCADA · Planta y balance", "SCADA planta"),
               ("sc02crudo00000000001", "SCADA · Deshidratación de crudo", "SCADA crudo"),
               ("sc03agua000000000001", "SCADA · Tratamiento de agua", "SCADA agua"),
               ("sc04retrolavados0001", "SCADA · Retrolavados", "SCADA retro"),
               ("sc05inventario000001", "SCADA · Inventario de química", "SCADA inventario")]
BSWL = (0.5, "KPI BSW 0,5 %", RED)
F = (C("Calendario", "Fecha"), "Fecha")


def in_filter(ent, col, values):
    return {"filters": [{"name": "f" + vid(ent, col)[:8], "field": C(ent, col), "type": "Categorical", "filter": {"Version": 2,
            "From": [{"Name": "t", "Entity": ent, "Type": 0}], "Where": [{"Condition": {"In": {"Expressions": [
                {"Column": {"Expression": {"SourceRef": {"Source": "t"}}, "Property": col}}], "Values": [[{"Literal": {"Value": f"'{v}'"}}] for v in values]}}}]}}]}


def svg_table(base, ent, meas, w, h):
    tb = copy.deepcopy(base["visual"])
    pr = tb["query"]["queryState"]["Values"]["projections"][0]
    pr["field"] = {"Measure": {"Expression": {"SourceRef": {"Entity": ent}}, "Property": meas}}
    pr["queryRef"] = f"{ent}.{meas}"; pr["nativeQueryRef"] = meas; pr["displayName"] = " "
    ob = tb["objects"]; g = ob["grid"][0]["properties"]
    iw = w - 24; ih = int(iw * 900 / 1600)
    g["imageHeight"] = lit(f"{ih}D"); g["imageWidth"] = lit(f"{iw}D"); g["outlineColor"] = solid("#FFFFFF")
    ob["columnHeaders"][0]["properties"].update({"fontColor": solid("#FFFFFF"), "backColor": solid("#FFFFFF"), "fontSize": lit("8D")})
    ob["values"][0]["properties"] = {"backColor": solid("#FFFFFF"), "backColorSecondary": solid("#FFFFFF")}
    ob["columnWidth"] = [{"properties": {"value": lit(f"{iw + 8}D")}, "selector": {"metadata": f"{ent}.{meas}"}}]
    tb["visualContainerObjects"]["border"][0]["properties"]["show"] = lit("false")
    return tb


def page(files, tpl, base, idx, title, sub, ent, meas, sliders, kpis, right, bottom):
    pid, name, _ = SCADA_PAGES[idx]
    pg = Page(files, pid, name)
    S.header(pg, files, title, sub, tpl)
    svg = pg.add(svg_table(base, ent, meas, 1124, 650), 20, 150, 1124, 650, "svg")
    X0, W = 1158, 742
    inter = []
    if sliders:
        w = (W - (len(sliders) - 1) * 10) // len(sliders)
        for i, (f, h, single, filt) in enumerate(sliders):
            n = pg.add(slicer(tpl["fase"], f, h, single), X0 + i * (w + 10), 150, w, 58, f"esl{i}", filt)
            # sin bloqueo: la medida SVG lee la selección para resaltar el equipo e ignora el filtro en sus valores
    yk = 218 if sliders else 150
    if kpis:
        w = (W - (len(kpis) - 1) * 8) // len(kpis)
        for i, (m, lab, ic) in enumerate(kpis):
            pg.add(card(m, lab, ic), X0 + i * (w + 8), yk, w, 84, f"ek{i}")
        yk += 94
    hh = (800 - yk - 10) // len(right)
    for i, (vis, key) in enumerate(right):
        pg.add(vis, X0, yk + i * (hh + 10), W, hh, key)
    w = (1880 - (len(bottom) - 1) * 14) // len(bottom)
    for i, (vis, key) in enumerate(bottom):
        pg.add(vis, 20 + i * (w + 14), 814, w, 254, key)
    pg.save(inter)
    return pid


def build(files, tpl, base):
    out = []
    # ---------------------------------------------------------------- PLANTA Y BALANCE
    out.append(page(files, tpl, base, 0, "SCADA · Planta CPF-2 y balance", "Corrientes, balance de materia y energía; abajo, tendencias de carga y calidad",
                    "Calidad_Crudo", "SCADA Balance SVG", [],
                    [("Producción reportada BOPD", "Crudo · BOPD", "barrel"), ("Agua FWKO BWPD", "Agua FWKO · BWPD", "waves"),
                     ("Agua a flotación BWPD", "A flotación · BWPD", "droplets"), ("Natas skim BOPD", "Natas · BOPD", "container")],
                    [(chart("lineClusteredColumnComboChart", "Carga diaria: agua FWKO y a flotación (BWPD) vs crudo (BOPD)", F,
                            [(M("Agua FWKO BWPD"), "Agua FWKO"), (M("Agua a flotación BWPD"), "A flotación")], y2=[(M("Producción reportada BOPD"), "Crudo BOPD")], labels=False), "carga"),
                     (chart("clusteredColumnChart", "BSW por etapa (%, log) · KPI 0,5 %", (C("Etapas_Crudo", "Etapa"), "Etapa"), [(M("BSW etapa %"), "BSW")],
                            log=True, legend=False, sort=(C("Etapas_Crudo", "Orden"), "Ascending"), colors=1, extra=reflines(BSWL)), "etapas")],
                    [(chart("clusteredColumnChart", "Remoción de O/W por etapa (ppm, log)", (C("Dim_Muestras_Agua", "Grupo"), "Etapa"), [(M("O/W promedio ppm"), "O/W")],
                            log=True, legend=False, sort=(C("Dim_Muestras_Agua", "Orden grupo"), "Ascending"), extra=reflines((5, "KPI iny 5", RED), (1, "KPI vert 1", AMBER))), "rem"),
                     (chart("lineChart", "BSW a lo largo del sistema (%) · KPI 0,5 %", F, [(M("Valor serie calidad crudo"), "BSW")], series=(C("Serie_Calidad_Crudo", "Serie"), "Etapa"),
                            labels=False, log=True, extra=reflines(BSWL)), "sist"),
                     (chart("lineChart", "Temperatura del crudo en almacenamiento (°F)", F, [(M("Average Temperatura"), "°F")], labels=False, legend=False), "temp")]))

    # ---------------------------------------------------------------- CRUDO
    tanks = ["TK CABEZA 1", "TK-103", "TK-203", "TK-303"]
    out.append(page(files, tpl, base, 1, "SCADA · Deshidratación de crudo", "Elija un tanque, un equipo (FWKO, TK cabeza, tratador) o un punto de inyección para ver su análisis",
                    "Calidad_Crudo", "SCADA Crudo SVG",
                    [(C("Tanque", "Tanque"), "Tanque", True, in_filter("Tanque", "Tanque", tanks)),
                     (C("Reboses", "Equipo"), "FWKO / TK cabeza / tratador", False, None),
                     (C("Dim_Sistemas", "Sistema"), "Punto de inyección", True, None)],
                    [("BSW fiscalizado %", "BSW lab · %", "droplet"), ("BSW cliente prom", "BSW cliente · %", "droplet"),
                     ("Puesta a punto h", "Fiscalización · h", "clock"), ("Emulsion Prom", "Emulsión · %", "funnel")],
                    [(chart("lineChart", "Perfil del tanque: BSW tope, medio y fondo (%) · KPI 0,5 %", (C("tPerfilCrudo", "FechaHora"), "Fecha y hora"),
                            [(M("BSW Tope"), "Tope"), (M("BSW Medio"), "Medio"), (M("BSW Fondo"), "Fondo")], labels=False, colors=1, extra=reflines(BSWL)), "perfil"),
                     (chart("lineClusteredColumnComboChart", "Interfases del tanque: nivel (ft) vs colchón de agua (ft) y emulsión (in)", (C("tInterfasesTanques", "FechaHora"), "Fecha y hora"),
                            [(M("Nivel total ft"), "Nivel ft")], y2=[(M("Colchon Agua ft"), "Colchón ft"), (M("Emulsion Tanque in"), "Emulsión in")], labels=False, colors=2), "interf")],
                    [(chart("lineChart", "BSW del equipo elegido por hora (%, log) · KPI 0,5 %", (C("Reboses", "FechaHora"), "Fecha y hora"), [(M("BSW rebose %"), "BSW")],
                            series=(C("Reboses", "Equipo"), "Equipo"), labels=False, log=True, extra=reflines(BSWL)), "bswh"),
                     (chart("lineClusteredColumnComboChart", "Fiscalización por recibo: llenado y puesta a punto (h) vs BSW lab (%)", (C("Calidad_Crudo", "Recibo"), "Recibo"),
                            [(M("Tiempo llenado h"), "Llenado h"), (M("Puesta a punto h"), "Fiscalización h")], y2=[(M("BSW fiscalizado %"), "BSW lab")], labels=False,
                            extra=reflines((12, "KPI 12 h", RED))), "recibo"),
                     (chart("lineClusteredColumnComboChart", "Punto de inyección: consumo (GPD) y ppm real vs objetivo", F, [(M("Consumo químico GPD"), "GPD")],
                            y2=[(M("PPM real"), "ppm real"), (M("PPM objetivo promedio"), "ppm objetivo")], labels=False, colors=2), "dosis")]))

    # ---------------------------------------------------------------- AGUA
    out.append(page(files, tpl, base, 2, "SCADA · Tratamiento de agua", "Elija un equipo de muestreo, un skim o un punto de inyección para ver su análisis",
                    "Calidad_Agua", "SCADA Agua SVG",
                    [(C("Dim_Muestras_Agua", "Equipo muestra"), "Equipo (FWKO, skim, tren, filtro, piscina)", False, None),
                     (C("Tanque", "Tanque"), "Skim tank", True, in_filter("Tanque", "Tanque", ["SKIM 1", "SKIM 2", "SKIM 3", "SKIM 4"])),
                     (C("Dim_Sistemas_Agua", "Sistema"), "Punto de inyección", True, None)],
                    [("O/W promedio ppm", "O/W · ppm", "droplet"), ("SST promedio ppm", "SST · ppm", "funnel"), ("NTU promedio", "NTU", "waves"), ("pH promedio", "pH", "flask")],
                    [(chart("lineChart", "O/W del equipo elegido: entrada vs salida (ppm)", F, [(M("O/W promedio ppm"), "O/W")], series=(C("Dim_Muestras_Agua", "Posición"), "Posición"),
                            labels=False, extra=reflines((5, "KPI iny 5", RED))), "owpos"),
                     (chart("lineChart", "Skim elegido: nata, aceite libre y emulsión (in)", (C("tInterfasesSkim", "FechaHora"), "Fecha y hora"),
                            [(M("Nata Total in"), "Nata"), (M("Aceite Libre Skim in"), "Aceite libre"), (M("Emulsion Skim in"), "Emulsión")], labels=False, colors=1), "skim")],
                    [(chart("lineChart", "O/W por hora en los puntos elegidos (ppm, log)", (C("Calidad_Agua", "FechaHora"), "Fecha y hora"), [(M("O/W promedio ppm"), "O/W")],
                            series=(C("Calidad_Agua", "Punto de muestra"), "Punto"), labels=False, log=True), "owh"),
                     (chart("lineChart", "SST (ppm) y NTU del equipo elegido · KPI SST 5 · NTU 50", F, [(M("SST promedio ppm"), "SST"), (M("NTU promedio"), "NTU")],
                            labels=False, extra=reflines((5, "KPI SST 5", RED), (50, "KPI NTU 50", AMBER))), "sstntu"),
                     (chart("lineChart", "Punto de inyección: ppm real vs referencia", F, [(M("PPM real (agua)"), "ppm real"), (M("PPM objetivo promedio (agua)"), "ppm referencia")],
                            labels=False, colors=0), "dosis")]))

    # ---------------------------------------------------------------- RETROLAVADOS
    out.append(page(files, tpl, base, 3, "SCADA · Retrolavados", "Elija tren o filtro para ver su ΔP, recuperación, química y remojo",
                    "Retrolavados", "SCADA Retrolavados SVG",
                    [(C("Retrolavados", "Tren"), "Tren", False, None), (C("Retrolavados", "Filtro"), "Filtro", False, None)],
                    [("N° retrolavados", "Retrolavados", "rotate"), ("Recuperación ΔP %", "Recuperación", "check"),
                     ("ΔP antes promedio psi", "ΔP antes · psi", "trend"), ("ΔP después promedio psi", "ΔP después · psi", "trend")],
                    [(chart("lineChart", "ΔP antes y después de cada retrolavado (psi)", (C("Retrolavados", "FechaHora"), "Fecha y hora"),
                            [(M("ΔP antes promedio psi"), "Antes"), (M("ΔP después promedio psi"), "Después")], labels=False,
                            extra=reflines((15, "Setpoint 15 psi", RED), (3, "Lecho limpio 3 psi", GREEN))), "dp"),
                     (chart("clusteredBarChart", "Recuperación de ΔP por filtro · KPI ≥ 85 %", (C("Retrolavados", "Filtro"), "Filtro"), [(M("Recuperación ΔP %"), "Recuperación")],
                            legend=False, sort=(M("Recuperación ΔP %"), "Ascending"), extra={"dataPoint": gradient(M("Recuperación ΔP %"), 0.75, 0.85, 0.95)}), "rec")],
                    [(chart("clusteredColumnChart", "Retrolavados por día", F, [(M("N° retrolavados"), "Retrolavados")], legend=False, labels=False), "dia"),
                     (chart("lineClusteredColumnComboChart", "Química por retrolavado (gal) y remojo (min)", F, [(M("Química por retrolavado gal"), "Química gal")],
                            y2=[(M("Remojo promedio min"), "Remojo min")], labels=False, colors=3), "quim"),
                     (scatter("Remojo (min) vs recuperación ΔP por evento (tamaño = química)", (C("Retrolavados", "Evento"), "Evento"),
                              (M("Remojo promedio min"), "Remojo min"), (M("Recuperación ΔP %"), "Recuperación"), (M("Química remojo gal"), "Química gal")), "disp")]))

    # ---------------------------------------------------------------- INVENTARIO
    out.append(page(files, tpl, base, 4, "SCADA · Inventario de química", "Elija un punto de aplicación para ver su stock, consumo inyectado y tanqueos",
                    "Registro_Diario", "SCADA Inventario SVG",
                    [(C("Dim_Puntos", "Punto"), "Punto (crudo)", True, None), (C("Dim_Puntos_Agua", "Punto"), "Punto (agua)", True, None)],
                    [("Existencias piso gal", "Piso · gal", "container"), ("Días de stock piso", "Días a dosis programada", "calendar"),
                     ("Días de stock piso a consumo real", "Días a consumo inyectado", "calendar"), ("Día próximo tanqueo", "Próximo tanqueo", "gas")],
                    [(chart("lineChart", "Existencias en piso del punto (gal)", F, [(M("Existencias piso gal"), "Crudo"), (M("Existencias piso gal (agua)"), "Agua")], labels=False), "exist"),
                     (chart("lineChart", "Consumo inyectado vs dosis programada (GPD)", F, [(M("Consumo promedio GPD"), "Inyectado crudo"), (M("Dosis programada GPD"), "Programado crudo"),
                                                                                        (M("Consumo promedio GPD (agua)"), "Inyectado agua"), (M("Dosis programada GPD (agua)"), "Programado agua")],
                            labels=False), "cons")],
                    [(chart("clusteredBarChart", "Días de stock a consumo inyectado · crudo", (C("Dim_Puntos", "Punto"), "Punto"), [(M("Días de stock piso a consumo real"), "Días")],
                            legend=False, sort=(M("Días de stock piso a consumo real"), "Ascending"), extra={"dataPoint": gradient(M("Días de stock piso a consumo real"), 2, 5, 10)}), "dcr"),
                     (chart("clusteredBarChart", "Días de stock a consumo inyectado · agua", (C("Dim_Puntos_Agua", "Punto"), "Punto"), [(M("Días de stock piso a consumo real (agua)"), "Días")],
                            legend=False, sort=(M("Días de stock piso a consumo real (agua)"), "Ascending"), extra={"dataPoint": gradient(M("Días de stock piso a consumo real (agua)"), 2, 5, 10)}), "dar"),
                     (clone(files, "f2a3b4c5d6e7f8a9b0c1", find(files, "f2a3b4c5d6e7f8a9b0c1", lambda v, t: v["visualType"] == "clusteredColumnChart" and "Galones tanqueados" in t),
                            title="Galones tanqueados por semana"), "sem")]))
    return out
