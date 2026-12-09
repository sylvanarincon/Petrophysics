"""Planta CPF-2 · vista general (sin balance de energía ni tabla de corrientes): toda la planta con variables y cargas."""
from core import Spec
from screens import (svg_open, header, kpi, tag, t, pipe, cpump, hx, htreater, atank, wemco, pipelegend, mean, daily_avg, agua_q)
import interf


def planta():
    sp = Spec()
    o = svg_open()
    o += header("PLANTA CPF-2 · VISTA GENERAL", "Crudo y agua en un solo diagrama · variables y cargas del periodo filtrado")
    sp.m("prod", "[Producción reportada BOPD]", lambda c: daily_avg(c["pc"], c["pc"]["Corriente"] == "Producción reportada"), "#,0")
    sp.m("aguafw", "[Agua FWKO BWPD]", lambda c: daily_avg(c["pa"], c["pa"]["Corriente"].str.startswith("Agua FWKO")), "#,0")
    sp.m("aguafl", "[Agua a flotación BWPD]", lambda c: daily_avg(c["pa"], c["pa"]["Corriente"] == "Agua total trenes"), "#,0")
    sp.m("natas", "[Natas skim BOPD]", lambda c: daily_avg(c["pc"], c["pc"]["Corriente"] == "Recuperación natas skim"), "#,0")
    sp.m("bswf", "[BSW fiscalizado %]", lambda c: mean(c["cc"]["BSW"]), "0.00")
    sp.c("bswf", "max", "bswf", 0.5)
    sp.m("pap", "[Puesta a punto h]", lambda c: mean(c["cc"]["Tiempo puesta a punto [h]"]), "0.0")
    sp.c("pap", "max", "pap", 12)
    agua_q(sp, "ga5", "ow", ["PISCINA 0005"], "0.0"); sp.c("ga5", "max", "ga5", 5)
    agua_q(sp, "ss5", "sst", ["PISCINA 0005"], "0.0"); sp.c("ss5", "max", "ss5", 5)
    agua_q(sp, "nt5", "ntu", ["PISCINA 0005"], "0.0"); sp.c("nt5", "max", "nt5", 50)
    kx = 560
    o += kpi(kx, 14, 196, "CRUDO PRODUCIDO", "prod", "BOPD")
    o += kpi(kx + 206, 14, 196, "AGUA SEPARADA FWKO", "aguafw", "BWPD")
    o += kpi(kx + 412, 14, 196, "AGUA A FLOTACIÓN", "aguafl", "BWPD")
    o += kpi(kx + 618, 14, 196, "BSW FISCALIZADO", "bswf", "%", "bswf")
    o += kpi(kx + 824, 14, 196, "G&amp;A INYECCIÓN", "ga5", "ppm", "ga5")

    def reb(key, eq, ref, fmt="0.0"):
        sp.m(key, f'CALCULATE ( [BSW rebose %], Reboses[Equipo] = "{eq}" )', lambda c, e=eq: mean(c["reb"].loc[c["reb"]["Equipo"] == e, "BSW"]), fmt)
        sp.c(key, "max", key, ref)

    # ============================================================ CRUDO (franja superior)
    o += f"<rect x='12' y='96' width='1576' height='384' rx='8' fill='rgb(255,255,255)' stroke='rgb(209,211,212)'/>" + t(26, 116, "DESHIDRATACIÓN DE CRUDO", "h")
    o += pipe([(40, 150), (40, 420)], "pr", False)
    o += f"<rect x='22' y='190' width='36' height='170' rx='3' fill='rgb(167,169,172)' stroke='rgb(88,89,91)'/>" + t(40, 378, "MANIF.", "s d", "middle", " style='font-size:9px'") + t(40, 390, "A / B", "s d", "middle", " style='font-size:9px'")
    for i in range(1, 6):
        y = 120 + (i - 1) * 70
        o += pipe([(58, y + 25), (100, y + 25)], "pr")
        o += atank(100, y, 120, 50, f"FWKO {i}")
        reb(f"bf{i}", f"REBOSE FWKO {i}", 25)
        o += pipe([(220, y + 20), (330, y + 20)], "pm")
        o += tag(226, y + 24, 74, "BSW %", f"bf{i}", "", f"bf{i}")
        o += pipe([(160, y + 50), (160, y + 60)], "pg", False)
    o += pipe([(330, 140), (330, 420)], "pm", False)
    o += t(105, 470, "Agua libre FWKO → franja de agua", "s d", "start", " style='font-size:10px'")
    # TK cabeza
    o += pipe([(330, 260), (380, 260)], "pm")
    o += interf.crude_tank(sp, 380, 150, 90, 150, "TK CABEZA 1", 32.7)
    reb("bt1", "REBOSE TK CABEZA 1", 8)
    o += tag(380, 306, 90, "BSW %", "bt1", "", "bt1")
    o += f"<path d='M380 360 Q425 344 470 360 L470 440 L380 440Z' fill='rgb(236,237,238)' stroke='rgb(167,169,172)' stroke-dasharray='4 3'/>" + t(425, 400, "TK CABEZA 2", "s b d", "middle", " style='font-size:10px'") + t(425, 414, "fuera de servicio", "s d", "middle", " style='font-size:9px'")
    # Houttuin + HE + natas
    o += pipe([(470, 200), (640, 200)], "pm") + cpump(500, 200, "Houttuin")
    o += hx(540, 200, 60, "HE ×10")
    sp.m("tin", 'CALCULATE ( AVERAGE ( tPerfilCrudo[Temperatura (°F)] ), Tanque[Tanque] = "TK CABEZA 1" )',
         lambda c: mean(c["pcr"].loc[c["pcr"]["Tanque"] == "TK CABEZA 1", "Temperatura (°F)"]) if "pcr" in c else None, "0")
    sp.c("tin", "min", "tin", 0, 0)
    o += tag(530, 236, 80, "T °F", "tin", "", "tin")
    o += pipe([(640, 300), (640, 200)], "pm", False)
    o += t(648, 296, "natas", "s d", "start", " style='font-size:10px'")
    # Tratadores (4 en línea, 2 fuera)
    o += pipe([(640, 200), (680, 200)], "pm")
    o += pipe([(680, 150), (680, 400)], "pm", False)
    trs = [("0001", 0, 0), ("0101", 1, 0), ("0201", 0, 1), ("0301", 1, 1), ("0401", 0, 2), ("0501", 1, 2)]
    for nm, col, row in trs:
        x, y = 700 + col * 104, 140 + row * 100
        o += pipe([(680, y + 13), (x, y + 13)], "pm", False)
        o += htreater(x, y, 94, 28, f"ET-{nm}")
        if nm in ("0401", "0501"):
            o += f"<rect x='{x-2}' y='{y-12}' width='98' height='80' fill='rgb(246,246,246)' fill-opacity='.8'/>" + t(x + 47, y + 32, "FUERA DE LÍNEA", "s b d", "middle", " style='font-size:10px'")
            continue
        reb(f"e{nm}", f"REBOSE TRATADOR ET {nm}", 1.5, "0.00")
        o += tag(x + 6, y + 34, 82, "BSW %", f"e{nm}", "", f"e{nm}")
    o += pipe([(910, 150), (910, 400)], "pk", False)
    o += pipe([(910, 260), (960, 260), (960, 140), (1260, 140)], "pk")
    # Almacenamiento
    for k, tk in enumerate(["TK-103", "TK-203", "TK-303"]):
        x = 980 + k * 98
        o += pipe([(x + 40, 140), (x + 40, 168)], "pk", False)
        o += interf.crude_tank(sp, x, 168, 80, 150, tk, 38.1, inside=True)
        key = "tk" + tk[3:]
        sp.m(key, f'CALCULATE ( [BSW fiscalizado %], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = "{tk}" )',
             lambda c, tt=tk: mean(c["cc"].loc[c["cc"]["Punto de muestra"] == tt, "BSW"]), "0.00")
        sp.c(key, "max", key, 0.5)
        o += tag(x - 4, 324, 88, "BSW lab %", key, "", key)
        kp = key + "p"
        sp.m(kp, f'CALCULATE ( [Puesta a punto h], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = "{tk}" )',
             lambda c, tt=tk: mean(c["cc"].loc[c["cc"]["Punto de muestra"] == tt, "Tiempo puesta a punto [h]"]), "0.0")
        sp.c(kp, "max", kp, 12)
        o += tag(x - 4, 362, 88, "Fiscal. h", kp, "", kp)
    o += pipe([(1020, 400), (1020, 440), (1560, 440)], "pk")
    o += f"<path d='M1556 430 L1576 440 L1556 450Z' fill='rgb(10,10,12)'/>"
    o += t(1560, 426, "→ ODL · cargadero", "s b", "end")
    o += tag(1300, 300, 130, "BSW fiscalizado (%)", "bswf", "", "bswf", True)
    o += tag(1440, 300, 130, "Fiscalización (h)", "pap", "", "pap", True)
    o += tag(1300, 200, 130, "Crudo (BOPD)", "prod", "", "prodc", True)
    sp.c("prodc", "min", "prod", 0, 0)
    o += tag(1440, 200, 130, "Natas skim (BOPD)", "natas", "", "natasc", True)
    sp.c("natasc", "min", "natas", 0, 0)
    o += t(1300, 180, "CARGAS Y CALIDAD DE SALIDA", "h")

    # ============================================================ AGUA (franja inferior)
    o += f"<rect x='12' y='492' width='1576' height='396' rx='8' fill='rgb(255,255,255)' stroke='rgb(209,211,212)'/>" + t(26, 512, "TRATAMIENTO DE AGUA", "h")
    o += pipe([(40, 540), (40, 860)], "pg", False)
    for i in range(1, 6):
        y = 530 + (i - 1) * 66
        sp.m(f"q{i}", f'CALCULATE ( AVERAGEX ( VALUES ( Produccion_Agua[Fecha] ), CALCULATE ( SUM ( Produccion_Agua[Valor] ) ) ), Produccion_Agua[Corriente] = "Agua FWKO {i}" )',
             lambda c, ii=i: daily_avg(c["pa"], c["pa"]["Corriente"] == f"Agua FWKO {ii}"), "#,0")
        agua_q(sp, f"ow{i}", "ow", [f"SALIDA AGUA FWKO {i}"], "#,0"); sp.c(f"ow{i}", "max", f"ow{i}", 400)
        o += f"<rect x='56' y='{y}' width='72' height='34' rx='4' fill='rgb(236,237,238)' stroke='rgb(88,89,91)'/>" + t(92, y + 21, f"FWKO {i}", "s b", "middle", " style='font-size:10px'")
        o += pipe([(128, y + 17), (230, y + 17)], "pg")
        o += tag(134, y - 2, 86, "O/W ppm", f"ow{i}", "", f"ow{i}")
    o += pipe([(230, 547), (230, 811)], "pg", False)
    o += pipe([(230, 680), (270, 680)], "pg") + cpump(258, 680, "Ruhrpumpen", True)
    for k in range(1, 5):
        x = 286 + (k - 1) * 74
        o += pipe([(270, 680), (x, 680)], "pg", False)
        o += interf.skim_tank(sp, x, 560, 60, 130, f"SKIM {k}")
        agua_q(sp, f"sk{k}", "ow", [f"SKIM {k}"], "0"); sp.c(f"sk{k}", "max", f"sk{k}", 150)
        o += tag(x - 6, 698, 72, "O/W ppm", f"sk{k}", "", f"sk{k}")
    o += pipe([(300, 760), (600, 760)], "pg") + cpump(560, 760, "Flowserve")
    o += tag(286, 776, 150, "Agua a flotación (BWPD)", "aguafl", "", "aguaflc")
    sp.c("aguaflc", "min", "aguafl", 0, 0)
    # DAF / trenes 15–23
    o += t(620, 530, "DAF / WEMCO · TRENES 15–23", "h")
    o += pipe([(600, 760), (600, 560), (620, 560)], "pg")
    for k, tr in enumerate(range(15, 24)):
        col, row = k % 3, k // 3
        x, y = 620 + col * 96, 545 + row * 104
        o += wemco(x, y, 86, 40, f"TREN {tr}")
        agua_q(sp, f"tr{tr}", "ow", [f"SALIDA TREN {tr}"], "0.0"); sp.c(f"tr{tr}", "max", f"tr{tr}", 30)
        o += tag(x, y + 46, 86, "O/W ppm", f"tr{tr}", "", f"tr{tr}")
    o += pipe([(910, 560), (910, 860)], "pw", False) + pipe([(910, 700), (940, 700)], "pw") + cpump(926, 690, "Griswold", True)
    # Filtros trenes 14–21
    o += t(950, 530, "FILTROS A/B/C", "h")
    for k, tr in enumerate(range(14, 22)):
        col, row = k % 2, k // 2
        x, y = 950 + col * 100, 545 + row * 80
        o += f"<rect x='{x}' y='{y}' width='92' height='26' rx='4' fill='rgb(30,40,200)' stroke='rgb(88,89,91)'/>" + t(x + 46, y + 17, f"F-{tr}", "s b", "middle", " style='font-size:10px;fill:rgb(255,255,255)'")
        agua_q(sp, f"nt{tr}", "ntu", [f"FILTRO {l} TREN {tr}" for l in "ABC"], "0.0"); sp.c(f"nt{tr}", "max", f"nt{tr}", 25)
        o += tag(x, y + 30, 92, "NTU", f"nt{tr}", "", f"nt{tr}")
    o += pipe([(1150, 700), (1190, 700)], "pw")
    # Piscinas
    o += t(1200, 530, "PISCINAS", "h")
    for y, pn in [(548, "PISCINA 0002"), (612, "PISCINA 0004")]:
        o += f"<path d='M1200 {y} L1330 {y} L1320 {y+40} L1210 {y+40}Z' fill='rgb(236,237,238)' stroke='rgb(167,169,172)' stroke-dasharray='4 3'/>" + t(1265, y + 18, pn, "s b d", "middle", " style='font-size:10px'") + t(1265, y + 32, "fuera de servicio", "s d", "middle", " style='font-size:9px'")
    o += pipe([(1190, 700), (1200, 700)], "pw")
    o += f"<path d='M1200 680 L1330 680 L1318 730 L1212 730Z' fill='url(#gp)' stroke='rgb(88,89,91)'/>" + t(1265, 702, "PISCINA 0005", "s b", "middle", " style='fill:rgb(255,255,255)'") + t(1265, 718, "INYECCIÓN", "s", "middle", " style='font-size:9px;fill:rgb(255,255,255)'")
    o += tag(1200, 740, 64, "G&amp;A ppm", "ga5", "", "ga5") + tag(1268, 740, 64, "SST ppm", "ss5", "", "ss5") + tag(1200, 780, 132, "Turbidez (NTU)", "nt5", "", "nt5")
    o += pipe([(1330, 705), (1560, 705)], "pw")
    o += f"<path d='M1556 695 L1576 705 L1556 715Z' fill='rgb(40,122,192)'/>" + t(1560, 690, "→ PADs 2·3·4·6·7", "s b", "end")
    o += t(1470, 760, "KPI inyección: G&amp;A ≤ 5 · SST ≤ 5 · NTU ≤ 50 ppm", "s d", "middle", " style='font-size:10px'")
    o += t(1470, 776, "KPI crudo: BSW ≤ 0,5 % · fiscalización ≤ 12 h", "s d", "middle", " style='font-size:10px'")
    o += pipelegend(1360, 820, [("pm", "Crudo en tratamiento"), ("pk", "Crudo tratado"), ("pg", "Agua aceitosa"), ("pw", "Agua tratada")], True)

    # ============================================================ INDICADORES DE AGUA POR ETAPA (franja dentro del diagrama)
    o += f"<rect x='12' y='898' width='1576' height='150' rx='8' fill='rgb(255,255,255)' stroke='rgb(209,211,212)'/>"
    o += t(26, 918, "INDICADORES DE AGUA POR ETAPA · O/W · SST · TURBIDEZ · pH", "h")
    o += t(1574, 918, "Ref. proceso O/W: FWKO ≤ 400 · skim ≤ 150 · trenes ≤ 30 · filtros ≤ 10 · piscina 0005 = KPI inyección (O/W 5 · SST 5 · NTU 50)", "s d", "end", " style='font-size:10px'")
    stages = [("ENTRADA FWKO", "ENTRADA FWKO", None, None, None), ("SALIDA FWKO", "FWKO", 400, None, None), ("SKIM TANKS", "SKIM TANKS", 150, None, None),
              ("ENTRADA TRENES", "ENTRADA TRENES", 150, None, None), ("SALIDA TRENES", "TRENES DE FLOTACIÓN", 30, None, None),
              ("FILTROS", "FILTROS", 10, None, 25), ("PISCINA 0005", ["PISCINA 0005"], 5, 5, 50)]
    cw = 1556 / len(stages)
    for i, (lab, grp, low, lsst, lntu) in enumerate(stages):
        x = 22 + i * cw
        o += f"<rect x='{x:.0f}' y='928' width='{cw-8:.0f}' height='112' rx='5' fill='rgb(246,246,246)' stroke='rgb(209,211,212)'/>"
        o += t(x + (cw - 8) / 2, 944, lab, "s b", "middle", " style='font-size:10px'")
        tw = (cw - 24) / 2
        for j, (var, vlab, lim, fmt) in enumerate([("ow", "O/W ppm", low, "#,0"), ("sst", "SST ppm", lsst, "0.0"), ("ntu", "NTU", lntu, "0.0"), ("ph", "pH", None, "0.0")]):
            k = f"st{var}{i}"
            agua_q(sp, k, var, grp, fmt)
            if lim:
                sp.c(k, "max", k, lim)
            elif var == "ph":
                sp.c(k, "range", k, 6, 9)
            else:
                sp.c(k, "max", k, 1e9)
            o += tag(x + 4 + (j % 2) * (tw + 8), 950 + (j // 2) * 44, tw, vlab, k, "", k)
    o = o.replace("viewBox='0 0 1600 900' width='1600' height='900'", "viewBox='0 0 1600 1056' width='1600' height='1056'", 1)
    o = o.replace("<rect width='1600' height='900'", "<rect width='1600' height='1056'", 1)
    o += "</svg>"
    return sp, o
