"""Planta CPF-2: diagrama de flujo tipo HYSYS con balance de materia y energía calculado con la carga del periodo."""
from core import Spec
from screens import svg_open, header, kpi, t, pipe, cpump, hx, htreater, atank, legend, mean, daily_avg
import interf

# Supuestos del balance de energía (editables aquí y en el DAX generado)
CP_OIL, CP_W, LAMBDA, EFF, LHV = 0.45, 1.0, 880.0, 0.80, 6.0   # BTU/lb°F, BTU/lb°F, BTU/lb vapor, eficiencia caldera, MMBTU/bbl crudo


def P(c):
    """Valores base en Python (equivalentes a las medidas del modelo)."""
    if "_bal" in c:
        return c["_bal"]
    pc, pa, reb, cc, ca, pcr = c["pc"], c["pa"], c["reb"], c["cc"], c["ca"], c.get("pcr")
    v = {}
    v["prod"] = daily_avg(pc, pc["Corriente"] == "Producción reportada")
    v["natas"] = daily_avg(pc, pc["Corriente"] == "Recuperación natas skim")
    v["aguafw"] = daily_avg(pa, pa["Corriente"].str.startswith("Agua FWKO"))
    v["aguafl"] = daily_avg(pa, pa["Corriente"] == "Agua total trenes")
    g = lambda k: mean(reb.loc[reb["Grupo"] == k, "BSW"])
    v["bfw"], v["btc"], v["btr"] = g("FWKO"), g("TANQUES DE CABEZA"), g("TRATADORES")
    v["bswf"] = mean(cc["BSW"])
    q = lambda grp: mean(ca.loc[ca["Grupo"] == grp, "O/W [ppm]"])
    v["owfw"], v["owsk"], v["owtr"], v["owpi"] = q("FWKO"), q("SKIM TANKS"), q("TRENES DE FLOTACIÓN"), q("PISCINAS")
    v["api"] = mean(cc["API"])
    v["tout"] = mean(cc["Temperatura"])
    v["tin"] = mean(pcr.loc[pcr["Tanque"].isin(["TK CABEZA 1", "TK CABEZA 2"]), "Temperatura (°F)"]) if pcr is not None else None
    c["_bal"] = v
    return v


def ok(*xs):
    return all(x is not None for x in xs)


def balance():
    sp = Spec()
    # ----------------------------------------------------------- variables base (medidas existentes)
    base = [("prod", "[Producción reportada BOPD]"), ("natas", "[Natas skim BOPD]"), ("aguafw", "[Agua FWKO BWPD]"),
            ("aguafl", "[Agua a flotación BWPD]"), ("bfw", 'CALCULATE ( [BSW rebose %], Reboses[Grupo] = "FWKO" )'),
            ("btc", 'CALCULATE ( [BSW rebose %], Reboses[Grupo] = "TANQUES DE CABEZA" )'),
            ("btr", 'CALCULATE ( [BSW rebose %], Reboses[Grupo] = "TRATADORES" )'), ("bswf", "[BSW fiscalizado %]"),
            ("owfw", 'CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = "FWKO" )'),
            ("owsk", 'CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = "SKIM TANKS" )'),
            ("owtr", 'CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = "TRENES DE FLOTACIÓN" )'),
            ("owpi", 'CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = "PISCINAS" )'),
            ("api", "[Average API]"), ("tout", "[Average Temperatura]"),
            ("tin", 'CALCULATE ( AVERAGE ( tPerfilCrudo[Temperatura (°F)] ), Tanque[Tanque] IN { "TK CABEZA 1", "TK CABEZA 2" } )')]
    fm = {"prod": "#,0", "natas": "#,0", "aguafw": "#,0", "aguafl": "#,0", "api": "0.0", "tout": "0", "tin": "0",
          "owfw": "#,0", "owsk": "#,0", "owtr": "0.0", "owpi": "0.0"}
    for k, dax in base:
        sp.m(k, dax, lambda c, kk=k: P(c)[kk], fm.get(k, "0.00"))

    # ----------------------------------------------------------- corrientes derivadas
    def wcut(o, b):                       # agua que acompaña al crudo con BSW b (%)
        return o * b / (100 - b) if ok(o, b) else None

    def d(key, dax, fn, fmt="#,0"):
        sp.m(key, dax, lambda c, f=fn: (lambda v: f(v))(P(c)) if True else None, fmt)

    def safe(fn):
        def g(v):
            try:
                return fn(v)
            except TypeError:
                return None
        return g

    d("w2", "_prod * _bfw / ( 100 - _bfw )", safe(lambda v: wcut(v["prod"], v["bfw"])))
    d("w4", "_prod * _btc / ( 100 - _btc )", safe(lambda v: wcut(v["prod"], v["btc"])))
    d("o7", "_prod + _natas", safe(lambda v: v["prod"] + v["natas"]))
    d("w8", "_o7 * _btr / ( 100 - _btr )", safe(lambda v: wcut(v["prod"] + v["natas"], v["btr"])))
    d("w10", "_prod * _bswf / ( 100 - _bswf )", safe(lambda v: wcut(v["prod"], v["bswf"])))
    d("w5", "_w2 - _w4", safe(lambda v: wcut(v["prod"], v["bfw"]) - wcut(v["prod"], v["btc"])))
    d("w9", "_w4 - _w8", safe(lambda v: wcut(v["prod"], v["btc"]) - wcut(v["prod"] + v["natas"], v["btr"])))
    d("o3", "_aguafw * _owfw / 1000000", safe(lambda v: v["aguafw"] * v["owfw"] / 1e6))
    d("o1", "_prod + _o3", safe(lambda v: v["prod"] + v["aguafw"] * v["owfw"] / 1e6))
    d("w1", "_aguafw + _w2", safe(lambda v: v["aguafw"] + wcut(v["prod"], v["bfw"])))
    d("q1", "_o1 + _w1", safe(lambda v: v["prod"] + v["aguafw"] * v["owfw"] / 1e6 + v["aguafw"] + wcut(v["prod"], v["bfw"])))
    d("bsw1", "100 * DIVIDE ( _w1, _q1 )", safe(lambda v: 100 * (v["aguafw"] + wcut(v["prod"], v["bfw"])) /
                                                 (v["prod"] + v["aguafw"] * v["owfw"] / 1e6 + v["aguafw"] + wcut(v["prod"], v["bfw"]))), "0.0")
    d("wsk", "_aguafw + _w5 + _w9", safe(lambda v: v["aguafw"] + (wcut(v["prod"], v["bfw"]) - wcut(v["prod"], v["btc"])) +
                                          (wcut(v["prod"], v["btc"]) - wcut(v["prod"] + v["natas"], v["btr"]))))
    d("w12", "_wsk - _aguafl", safe(lambda v: v["aguafw"] + wcut(v["prod"], v["bfw"]) - wcut(v["prod"] + v["natas"], v["btr"]) - v["aguafl"]))
    d("p12", "100 * DIVIDE ( _w12, _wsk )", safe(lambda v: 100 * (v["aguafw"] + wcut(v["prod"], v["bfw"]) - wcut(v["prod"] + v["natas"], v["btr"]) - v["aguafl"]) /
                                                 (v["aguafw"] + wcut(v["prod"], v["bfw"]) - wcut(v["prod"] + v["natas"], v["btr"]))), "0.0")
    d("o11", "_aguafl * _owsk / 1000000", safe(lambda v: v["aguafl"] * v["owsk"] / 1e6), "#,0.0")
    d("o13", "_aguafl * _owpi / 1000000", safe(lambda v: v["aguafl"] * v["owpi"] / 1e6), "#,0.0")
    d("dnat", "_natas - _o3", safe(lambda v: v["natas"] - v["aguafw"] * v["owfw"] / 1e6))
    # energía
    d("sg", "141.5 / ( 131.5 + _api )", safe(lambda v: 141.5 / (131.5 + v["api"])), "0.000")
    d("dt", "_tout - _tin", safe(lambda v: v["tout"] - v["tin"]), "0.0")
    d("qo", f"_o7 * 350 * _sg * {CP_OIL} * _dt / 1000000", safe(lambda v: (v["prod"] + v["natas"]) * 350 * 141.5 / (131.5 + v["api"]) * CP_OIL * (v["tout"] - v["tin"]) / 1e6), "#,0")
    d("qw", f"_w4 * 350 * {CP_W} * _dt / 1000000", safe(lambda v: wcut(v["prod"], v["btc"]) * 350 * CP_W * (v["tout"] - v["tin"]) / 1e6), "#,0")
    d("qt", "_qo + _qw", safe(lambda v: ((v["prod"] + v["natas"]) * 350 * 141.5 / (131.5 + v["api"]) * CP_OIL + wcut(v["prod"], v["btc"]) * 350 * CP_W) * (v["tout"] - v["tin"]) / 1e6), "#,0")
    d("qh", "_qt / 24", safe(lambda v: ((v["prod"] + v["natas"]) * 350 * 141.5 / (131.5 + v["api"]) * CP_OIL + wcut(v["prod"], v["btc"]) * 350 * CP_W) * (v["tout"] - v["tin"]) / 1e6 / 24), "0.0")
    d("vap", f"_qt * 1000000 / {LAMBDA} / 1000", safe(lambda v: ((v["prod"] + v["natas"]) * 350 * 141.5 / (131.5 + v["api"]) * CP_OIL + wcut(v["prod"], v["btc"]) * 350 * CP_W) * (v["tout"] - v["tin"]) / LAMBDA / 1e3), "#,0")
    d("fuel", f"_qt / ( {EFF} * {LHV} )", safe(lambda v: ((v["prod"] + v["natas"]) * 350 * 141.5 / (131.5 + v["api"]) * CP_OIL + wcut(v["prod"], v["btc"]) * 350 * CP_W) * (v["tout"] - v["tin"]) / 1e6 / (EFF * LHV)), "#,0")
    sp.c("bswf", "max", "bswf", 0.5)

    # ----------------------------------------------------------- dibujo
    o = svg_open()
    o += header("PLANTA CPF-2 · BALANCE DE MATERIA Y ENERGÍA", "Corrientes calculadas con la carga del periodo filtrado · esquema CPF-2 Rubiales")
    kx = 560
    o += kpi(kx, 14, 196, "CARGA DE POZOS", "q1", "bbl/d")
    o += kpi(kx + 206, 14, 196, "CORTE DE AGUA", "bsw1", "%")
    o += kpi(kx + 412, 14, 196, "CALOR A INTERCAMBIADORES", "qh", "MMBTU/h")
    o += kpi(kx + 618, 14, 196, "VAPOR ESTIMADO", "vap", "klb/d")
    o += kpi(kx + 824, 14, 196, "BSW FISCALIZADO", "bswf", "%", "bswf")

    def sid(x, y, n):      # etiqueta de corriente estilo HYSYS
        return (f"<rect x='{x-11}' y='{y-10}' width='22' height='18' rx='3' fill='rgb(255,255,255)' stroke='rgb(35,31,32)'/>"
                + t(x, y + 4, str(n), "s b", "middle"))

    o += f"<rect x='20' y='100' width='1090' height='428' rx='6' class='pn'/>" + t(34, 122, "DIAGRAMA DE FLUJO (PFD)", "h")
    # Pozos y manifolds
    o += f"<rect x='34' y='226' width='70' height='60' rx='4' fill='rgb(236,237,238)' stroke='rgb(88,89,91)'/>" + t(69, 250, "POZOS", "s b", "middle") + t(69, 264, "troncales", "s d", "middle", " style='font-size:9px'") + t(69, 276, "2·4·7·9·10", "s d", "middle", " style='font-size:9px'")
    o += f"<rect x='124' y='206' width='34' height='100' rx='3' fill='rgb(167,169,172)' stroke='rgb(88,89,91)'/>" + t(141, 322, "MANIF. A/B", "s d", "middle", " style='font-size:10px'")
    o += pipe([(104, 256), (124, 256)], "pr") + pipe([(158, 256), (205, 256)], "pr") + sid(182, 240, 1)
    # FWKO
    o += atank(205, 196, 120, 110, "FWKO A–E")
    o += t(274, 336, "×5 · 20–30 h", "s d", "start")
    o += f"<circle cx='190' cy='226' r='7' fill='rgb(46,133,64)'/>" + t(190, 213, "RD+AE", "s d", "middle", " style='font-size:9px'")
    # TK cabeza
    o += pipe([(325, 226), (390, 226)], "pm") + sid(357, 212, 2)
    o += interf.crude_tank(sp, 390, 170, 86, 140, "TK CABEZA 1", 32.7).replace("TK CABEZA 1</text>", "TK CABEZA 1/2</text>")
    # Houttuin, HE, calderas
    o += pipe([(476, 226), (585, 226)], "pm") + sid(500, 212, 4) + cpump(530, 226, "Houttuin")
    o += pipe([(568, 300), (568, 226)], "pm") + sid(568, 286, 6)
    o += hx(585, 226, 70, "HE ×10")
    o += f"<rect x='590' y='128' width='60' height='40' rx='4' fill='rgb(236,237,238)' stroke='rgb(88,89,91)'/>" + t(620, 146, "CALDERAS", "s b", "middle", " style='font-size:9px'") + t(620, 160, "1–4", "s d", "middle", " style='font-size:9px'")
    o += "<path d='M620 168 V208' stroke='rgb(204,0,0)' stroke-width='2' stroke-dasharray='5 3'/><path d='M615 202 L620 212 L625 202Z' fill='rgb(204,0,0)'/>"
    o += t(632, 192, "Q = {{v:qt}} MMBTU/d", "s b", "start", " style='fill:rgb(204,0,0)'")
    # Tratadores
    o += pipe([(660, 226), (720, 226)], "pm") + sid(690, 212, 7)
    o += htreater(720, 209, 120, 34, "ET ×6")
    o += t(780, 262, "0001…0501 · 30–60 min", "s d", "middle", " style='font-size:10px'")
    # Almacenamiento y destinos
    o += pipe([(840, 226), (895, 226)], "pk") + sid(868, 212, 8)
    o += interf.crude_tank(sp, 895, 160, 86, 150, "TK-103", 38.1).replace("TK-103</text>", "TK-0103/0203/0303</text>")
    o += pipe([(981, 240), (1090, 240)], "pk") + sid(1010, 226, 10)
    o += t(1092, 214, "ODL · Cargadero", "s b", "end") + t(1092, 264, "TK-730 → calderas", "s d", "end", " style='font-size:10px'")
    # Agua
    o += pipe([(265, 306), (265, 420), (300, 420)], "pg") + sid(265, 380, 3)
    o += cpump(318, 420, "Ruhrpumpen")
    o += pipe([(433, 310), (433, 360)], "pg") + sid(445, 340, 5)
    o += pipe([(780, 243), (780, 300), (700, 300), (700, 360), (480, 360)], "pg") + sid(740, 300, 9)
    o += pipe([(336, 420), (390, 420)], "pg")
    o += interf.skim_tank(sp, 390, 360, 90, 140, "SKIM 1").replace(">SKIM 1</text>", ">SKIM 1–4</text>")
    o += pipe([(480, 470), (580, 470)], "pg") + cpump(520, 470, "Flowserve") + sid(555, 456, 11)
    o += pipe([(480, 390), (560, 390), (560, 300), (568, 300)], "pm", False)
    o += t(552, 345, "natas", "s d", "end", " style='font-size:10px'")
    o += pipe([(450, 500), (450, 518), (300, 518)], "pg") + sid(400, 518, 12) + t(296, 522, "otros paquetes / CPF-1", "s d", "end", " style='font-size:10px'")
    o += f"<rect x='580' y='440' width='120' height='60' rx='8' fill='url(#gp)' stroke='rgb(88,89,91)'/>" + t(640, 466, "DAF / WEMCO", "s b", "middle", " style='fill:rgb(255,255,255)'") + t(640, 482, "trenes · CL·FL·CO", "s", "middle", " style='font-size:9px;fill:rgb(255,255,255)'")
    o += pipe([(700, 470), (760, 470)], "pw") + cpump(732, 470, "Griswold")
    o += f"<rect x='760' y='438' width='60' height='64' rx='6' fill='rgb(30,40,200)' stroke='rgb(88,89,91)'/>" + t(790, 474, "FILTROS", "s b", "middle", " style='font-size:10px;fill:rgb(255,255,255)'")
    o += pipe([(820, 470), (880, 470)], "pw")
    o += f"<path d='M880 450 L1000 450 L990 490 L890 490Z' fill='url(#gp)' stroke='rgb(88,89,91)'/>" + t(940, 474, "PISCINA INY.", "s b", "middle", " style='font-size:10px;fill:rgb(255,255,255)'")
    o += pipe([(1000, 470), (1090, 470)], "pw") + sid(1040, 456, 13) + t(1092, 500, "PADs 2·3·4·6·7", "s b", "end")
    o += pipe([(790, 502), (790, 516), (860, 516)], "pg", False) + t(866, 520, "retrolavado → decantadores", "s d", "start", " style='font-size:10px'")

    # Panel de energía y cierres
    o += f"<rect x='1124' y='100' width='456' height='428' rx='6' class='pn'/>" + t(1138, 122, "BALANCE DE ENERGÍA · INTERCAMBIADORES HE", "h")
    rows = [("T entrada (TK cabeza)", "{{v:tin}} °F"), ("T salida (almacenamiento)", "{{v:tout}} °F"), ("ΔT de calentamiento", "{{v:dt}} °F"),
            ("API / gravedad específica", "{{v:api}} / {{v:sg}}"), ("Calor al crudo", "{{v:qo}} MMBTU/d"), ("Calor al agua", "{{v:qw}} MMBTU/d"),
            ("Calor total", "{{v:qt}} MMBTU/d ({{v:qh}}/h)"), ("Vapor requerido", "{{v:vap}} klb/d"), ("Crudo combustible estimado", "{{v:fuel}} bbl/d")]
    for i, (a, b) in enumerate(rows):
        y = 150 + i * 24
        o += t(1138, y, a, "s d") + t(1566, y, b, "m b", "end")
    o += t(1138, 376, f"Supuestos: Cp crudo {CP_OIL} y agua {CP_W} BTU/lb°F · 350 lb/bbl·SG", "s d", "start", " style='font-size:10px'")
    o += t(1138, 390, f"λ vapor {LAMBDA:.0f} BTU/lb · eficiencia caldera {EFF:.0%} · crudo {LHV} MMBTU/bbl", "s d", "start", " style='font-size:10px'")
    o += "<line x1='1138' x2='1566' y1='404' y2='404' stroke='rgb(209,211,212)'/>" + t(1138, 424, "CIERRES DEL BALANCE", "h")
    o += t(1138, 448, "Agua a otros paquetes / CPF-1 (12)", "s d") + t(1566, 448, "{{v:w12}} bbl/d · {{v:p12}} %", "m b", "end")
    o += t(1138, 472, "Aceite en agua libre FWKO (3)", "s d") + t(1566, 472, "{{v:o3}} bbl/d", "m b", "end")
    o += t(1138, 496, "Natas recuperadas − aceite en agua", "s d") + t(1566, 496, "{{v:dnat}} bbl/d", "m b", "end")
    o += t(1138, 518, "(recuperaciones de plantas y fluidos externos)", "s d", "start", " style='font-size:10px'")

    # Tabla de corrientes (Workbook HYSYS)
    o += f"<rect x='20' y='540' width='1560' height='346' rx='6' class='pn'/>" + t(34, 562, "TABLA DE CORRIENTES · BALANCE DE MATERIA", "h")
    cols = [("Nº", 40), ("Corriente", 230), ("Desde → hacia", 330), ("Crudo bbl/d", 130), ("Agua bbl/d", 130), ("BSW %", 90), ("O/W ppm", 100), ("T °F", 80), ("Nota", 330)]
    x = 34
    xs = []
    for name, w in cols:
        xs.append(x); x += w
    o += f"<rect x='30' y='572' width='1540' height='24' fill='rgb(204,0,0)'/>"
    for (name, w), xx in zip(cols, xs):
        o += t(xx + 4, 589, name, "s b", "start", " style='fill:rgb(255,255,255)'")
    S = [(1, "Fluido de pozos", "Pozos → manifold A/B → FWKO", "o1", "w1", "bsw1", None, None, "agua = libre FWKO + arrastre al TK cabeza"),
         (2, "Crudo de FWKO", "FWKO A–E → TK cabeza", "prod", "w2", "bfw", None, None, "BSW de rebose FWKO"),
         (3, "Agua libre FWKO", "FWKO → Ruhrpumpen → skim", "o3", "aguafw", None, "owfw", None, "aceite = agua × O/W"),
         (4, "Crudo TK cabeza", "TK cabeza → Houttuin → HE", "prod", "w4", "btc", None, "tin", ""),
         (5, "Drenaje TK cabeza", "TK cabeza → skim", None, "w5", None, None, None, "por diferencia (2 − 4)"),
         (6, "Natas recuperadas", "Skim → carga tratadores", "natas", None, None, None, None, "recirculación interna"),
         (7, "Carga tratadores", "HE → tratadores ET", "o7", "w4", "btc", None, "tout", "calentada con vapor"),
         (8, "Crudo tratado", "Tratadores → TK almacenamiento", "o7", "w8", "btr", None, "tout", "BSW de rebose tratadores"),
         (9, "Agua de tratadores", "Tratadores → skim", None, "w9", None, None, None, "por diferencia (7 − 8)"),
         (10, "Crudo fiscalizado", "TK 0103/0203/0303 → ODL", "prod", "w10", "bswf", None, "tout", "BSW de laboratorio"),
         (11, "Agua a flotación", "Skim → Flowserve → DAF", "o11", "aguafl", None, "owsk", None, "medida (agua total trenes)"),
         (12, "Agua a otros paquetes", "Skim → paquetes / CPF-1", None, "w12", None, None, None, "por diferencia"),
         (13, "Agua a inyección", "Piscina → PADs", "o13", "aguafl", None, "owpi", None, "O/W de piscinas")]
    for r, row in enumerate(S):
        y = 614 + r * 20.5
        if r % 2 == 0:
            o += f"<rect x='30' y='{y-14:.0f}' width='1540' height='20' fill='rgb(244,244,244)'/>"
        vals = [str(row[0]), row[1], row[2]] + [("{{v:%s}}" % k) if k else "—" for k in row[3:8]] + [row[8]]
        for i, (v, xx) in enumerate(zip(vals, xs)):
            cls = "s b" if i in (0, 3, 4) else "s"
            o += t(xx + 4, y, v, cls, "start", " style='font-size:12px'" if i < 8 else " style='font-size:11px;fill:rgb(109,110,113)'")
    o += "</svg>"
    return sp, o
