import math
import pandas as pd
from core import Spec

W, H = 1600, 900

# ------------------------------------------------------------------ estilos
STYLE = (
    "<style>"
    "text{font-family:Segoe UI,Arial,sans-serif;fill:rgb(222,228,236)}"
    ".d{fill:rgb(138,150,166)}.s{font-size:11px}.m{font-size:13px}.b{font-weight:600}"
    ".l{font-size:16px;font-weight:600}.xl{font-size:24px;font-weight:700}.h{font-size:12px;font-weight:600;letter-spacing:1.5px;fill:rgb(138,150,166)}"
    ".eq{fill:rgb(36,44,56);stroke:rgb(120,134,152);stroke-width:1.5}"
    ".pn{fill:rgb(28,34,43);stroke:rgb(52,62,76);stroke-width:1}"
    ".po{stroke:rgb(170,105,40);stroke-width:6;fill:none}.pw{stroke:rgb(40,122,192);stroke-width:6;fill:none}"
    ".pq{stroke:rgb(120,134,152);stroke-width:1.5;fill:none;stroke-dasharray:3 3}"
    ".fl{stroke:rgb(255,255,255);stroke-opacity:.45;stroke-width:2;fill:none;stroke-dasharray:5 11;animation:f 1.1s linear infinite}"
    "@keyframes f{to{stroke-dashoffset:-16}}@keyframes k{50%{opacity:.2}}"
    ".fok{fill:rgb(46,164,94)}.fwarn{fill:rgb(242,182,46)}.falm{fill:rgb(230,60,56);animation:k 1s steps(1) infinite}.fnd{fill:rgb(96,106,120)}"
    ".sok{stroke:rgb(46,164,94)}.swarn{stroke:rgb(242,182,46)}.salm{stroke:rgb(230,60,56);animation:k 1s steps(1) infinite}.snd{stroke:rgb(96,106,120)}"
    ".tok{fill:rgb(98,206,140)}.twarn{fill:rgb(250,200,80)}.talm{fill:rgb(255,110,100)}.tnd{fill:rgb(138,150,166)}"
    "</style>"
)

DEFS = (
    "<defs>"
    "<linearGradient id='go' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(150,96,42)'/><stop offset='.62' stop-color='rgb(96,60,28)'/>"
    "<stop offset='.63' stop-color='rgb(36,92,150)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient>"
    "<linearGradient id='gt' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(36,44,56)'/><stop offset='.22' stop-color='rgb(36,44,56)'/>"
    "<stop offset='.23' stop-color='rgb(140,90,38)'/><stop offset='.84' stop-color='rgb(92,58,26)'/><stop offset='.85' stop-color='rgb(30,84,140)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient>"
    "<linearGradient id='gw' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(36,44,56)'/><stop offset='.2' stop-color='rgb(36,44,56)'/>"
    "<stop offset='.21' stop-color='rgb(120,100,60)'/><stop offset='.3' stop-color='rgb(120,100,60)'/><stop offset='.31' stop-color='rgb(40,110,170)'/><stop offset='1' stop-color='rgb(22,66,118)'/></linearGradient>"
    "<linearGradient id='gp' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(50,140,200)'/><stop offset='1' stop-color='rgb(24,74,126)'/></linearGradient>"
    "</defs>"
)


def svg_open():
    return (f"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 {W} {H}' width='{W}' height='{H}'>" + STYLE + DEFS +
            f"<rect width='{W}' height='{H}' fill='rgb(20,25,32)'/>")


# ------------------------------------------------------------------ primitivas
def t(x, y, s, cls="m", anchor="start", extra=""):
    a = "" if anchor == "start" else f" text-anchor='{anchor}'"
    return f"<text x='{x}' y='{y}' class='{cls}'{a}{extra}>{s}</text>"


def pipe(pts, kind="po", flow=True):
    d = "M" + " L".join(f"{x} {y}" for x, y in pts)
    s = f"<path d='{d}' class='{kind}'/>"
    if flow:
        s += f"<path d='{d}' class='fl'/>"
    return s


def pump(x, y, c, lab, val=None, below=True):
    """Bomba dosificadora sobre una línea en y (inyección desde arriba)."""
    s = f"<line x1='{x}' y1='{y-12}' x2='{x}' y2='{y}' class='pq'/>"
    s += f"<circle cx='{x}' cy='{y-22}' r='10' class='f{{{{c:{c}}}}}' stroke='rgb(20,25,32)' stroke-width='2'/>"
    s += f"<path d='M{x-4} {y-27} L{x+5} {y-22} L{x-4} {y-17}Z' fill='rgb(20,25,32)'/>"
    s += t(x, y - 36, lab, "s d", "middle")
    if val:
        s += t(x, y + 17 if below else y - 46, f"{{{{v:{val}}}}}", f"s b t{{{{c:{c}}}}}", "middle")
    return s


def tag(x, y, w, lab, val, unit, c, big=False):
    h = 40 if big else 34
    s = f"<rect x='{x}' y='{y}' width='{w}' height='{h}' rx='4' fill='rgb(26,32,41)' class='s{{{{c:{c}}}}}' stroke-width='2'/>"
    s += f"<circle cx='{x+w-9}' cy='{y+9}' r='4' class='f{{{{c:{c}}}}}'/>"
    s += t(x + 7, y + 13, lab, "s d")
    s += t(x + 7, y + h - 7, f"{{{{v:{val}}}}}<tspan class='s d'> {unit}</tspan>", "l" if not big else "l")
    return s


def kpi(x, y, w, lab, val, unit, c=None):
    s = f"<rect x='{x}' y='{y}' width='{w}' height='58' rx='6' class='pn'/>"
    if c:
        s += f"<rect x='{x}' y='{y}' width='5' height='58' rx='2' class='f{{{{c:{c}}}}}'/>"
    s += t(x + 14, y + 19, lab, "s d")
    s += t(x + 14, y + 47, f"{{{{v:{val}}}}}<tspan class='m d'> {unit}</tspan>", "xl")
    return s


def hvessel(x, y, w, h, name):
    return (f"<rect x='{x}' y='{y}' width='{w}' height='{h}' rx='{h//2}' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/>"
            + t(x + w / 2, y + h / 2 - 4, name, "m b", "middle"))


def vtank(x, y, w, h, name, grad="gt"):
    r = 10
    s = (f"<path d='M{x} {y+r} Q{x+w/2} {y-r} {x+w} {y+r} L{x+w} {y+h} L{x} {y+h}Z' fill='url(#{grad})' stroke='rgb(120,134,152)' stroke-width='1.5'/>")
    s += t(x + w / 2, y + r + 16, name, "m b", "middle")
    return s


def header(title, sub):
    s = f"<rect x='0' y='0' width='{W}' height='88' fill='rgb(26,31,40)'/><rect x='0' y='86' width='{W}' height='2' fill='rgb(164,38,44)'/>"
    s += t(24, 36, title, "l", extra=" style='font-size:20px;letter-spacing:.5px'")
    s += t(24, 62, sub, "m d")
    return s


def legend(x, y):
    s = ""
    for i, (c, l) in enumerate([("ok", "En rango / objetivo ±10 %"), ("warn", "Atención"), ("alm", "Alarma"), ("nd", "Sin dato")]):
        xx = x + i * 175
        s += f"<circle cx='{xx}' cy='{y}' r='6' class='f{c}'/>" + t(xx + 12, y + 4, l, "s d")
    return s


def logbars(x, y, w, h, title, items, unit, lo, hi, meta=None, metalabel=""):
    """items: [(label, valkey, numkey, clskey|None)]"""
    s = f"<rect x='{x}' y='{y}' width='{w}' height='{h}' rx='6' class='pn'/>" + t(x + 14, y + 22, title, "h")
    bx0, base = x + 60, y + h - 26
    ph = h - 70
    n = len(items)
    bw = (w - 80) / n
    for e in range(int(math.log10(lo)), int(math.log10(hi)) + 1):
        v = 10 ** e
        yy = base - ph * (math.log10(v) - math.log10(lo)) / (math.log10(hi) - math.log10(lo))
        s += f"<line x1='{bx0-6}' x2='{x+w-14}' y1='{yy:.0f}' y2='{yy:.0f}' stroke='rgb(52,62,76)'/>"
        s += t(bx0 - 10, yy + 4, f"{v:g}".replace(".", ","), "s d", "end")
    if meta:
        yy = base - ph * (math.log10(meta) - math.log10(lo)) / (math.log10(hi) - math.log10(lo))
        s += f"<line x1='{bx0-6}' x2='{x+w-14}' y1='{yy:.0f}' y2='{yy:.0f}' stroke='rgb(230,60,56)' stroke-dasharray='6 4'/>"
        s += t(x + w - 14, y + 22, "- - " + metalabel, "s talm", "end")
    for i, (lab, vk, nk, ck) in enumerate(items):
        cx = bx0 + i * bw + bw / 2
        fill = f"class='f{{{{c:{ck}}}}}'" if ck else "fill='rgb(70,120,170)'"
        s += (f"<g transform='translate({cx-bw*0.3:.0f},{base}) scale(1,-1)'><rect x='0' y='0' width='{bw*0.6:.0f}' height='{{{{n:{nk}}}}}' rx='3' {fill}/></g>")
        s += t(cx, base + 16, lab, "s d", "middle")
        s += f"<text x='{cx:.0f}' y='{base-6}' class='m b' text-anchor='middle' transform='translate(0,-{{{{n:{nk}}}}})'>{{{{v:{vk}}}}}</text>"
    return s


# ================================================================== MÉTRICAS
def daily_avg(df, mask):
    d = df[mask]
    if d.empty:
        return None
    return d.groupby("Fecha")["Valor"].sum().mean()


def mean(series):
    s = series.dropna()
    return None if s.empty else float(s.mean())


def ppm_py(df, sistema):
    d = df[(df["Sistema"] == sistema) & (df["Carga [BPD]"] > 0) & df["Consumo real [GPD]"].notna()]
    if d.empty:
        return None
    return d["Consumo real [GPD]"].sum() * 23810 / d["Carga [BPD]"].sum()


def obj_py(df, sistema):
    return mean(df.loc[df["Sistema"] == sistema, "PPM objetivo"])


def add_dose(sp, key, sistema, agua=False):
    tb, dim = ("hpa", "Dim_Sistemas_Agua") if agua else ("hp", "Dim_Sistemas")
    mr = "[PPM real (agua)]" if agua else "[PPM real]"
    mo = "[PPM objetivo promedio (agua)]" if agua else "[PPM objetivo promedio]"
    sp.m(key + "_r", f'CALCULATE ( {mr}, {dim}[Sistema] = "{sistema}" )', lambda c, s=sistema: ppm_py(c[tb], s),
         "0.00" if agua and "(RI)" in sistema else "0.0")
    sp.m(key + "_o", f'CALCULATE ( {mo}, {dim}[Sistema] = "{sistema}" )', lambda c, s=sistema: obj_py(c[tb], s), "0.0")
    sp.c(key, "dose", key + "_r", key + "_o")
    return key


def stock_py(c, punto):
    rd = c["rd"]
    d = rd[(rd["Punto"] == punto) & rd["Nivel actual [cm]"].notna()].sort_values("Fecha")
    if d.empty:
        return None
    row = d.iloc[-1]
    dosis = c["dimp"].set_index("Punto").loc[punto, "Dosis programada [GPD]"]
    return row["Nivel actual [cm]"] * row["Factor gal/cm"] / dosis


def agua_q(sp, key, var, puntos, fmt="#,0"):
    meas = {"ow": "[O/W promedio ppm]", "ntu": "[NTU promedio]", "sst": "[SST promedio ppm]", "ph": "[pH promedio]"}[var]
    col = {"ow": "O/W [ppm]", "ntu": "NTU", "sst": "TSS [ppm]", "ph": "pH"}[var]
    if isinstance(puntos, str):
        flt, pyf = f'Dim_Muestras_Agua[Grupo] = "{puntos}"', (lambda c, g=puntos: mean(c["ca"].loc[c["ca"]["Grupo"] == g, col]))
    else:
        lst = ", ".join(f'"{p}"' for p in puntos)
        flt = f"Dim_Muestras_Agua[Punto de muestra] IN {{ {lst} }}"
        pyf = lambda c, ps=tuple(puntos): mean(c["ca"].loc[c["ca"]["Punto de muestra"].isin(ps), col])
    return sp.m(key, f"CALCULATE ( {meas}, REMOVEFILTERS ( Dim_Muestras_Agua ), {flt} )", pyf, fmt)


# ================================================================== CRUDO
def crudo():
    sp = Spec()
    sp.m("prod", "[Producción reportada BOPD]", lambda c: daily_avg(c["pc"], c["pc"]["Corriente"] == "Producción reportada"), "#,0")
    sp.m("natas", "[Natas skim BOPD]", lambda c: daily_avg(c["pc"], c["pc"]["Corriente"] == "Recuperación natas skim"), "#,0")
    sp.m("aguafw", "[Agua FWKO BWPD]", lambda c: daily_avg(c["pa"], c["pa"]["Corriente"].str.startswith("Agua FWKO")), "#,0")
    sp.m("corte", "100 * DIVIDE ( [Agua FWKO BWPD], [Agua FWKO BWPD] + [Producción reportada BOPD] )",
         lambda c: (lambda a, p: 100 * a / (a + p) if a and p else None)(daily_avg(c["pa"], c["pa"]["Corriente"].str.startswith("Agua FWKO")), daily_avg(c["pc"], c["pc"]["Corriente"] == "Producción reportada")), "0.0")
    sp.m("ppmg", "[PPM rompedor global]", lambda c: ppm_py(c["hp"], "ESCENARIO GLOBAL ROMPEDOR EXP-EB-10079"), "0.0")
    sp.m("ppmgo", 'CALCULATE ( [PPM global objetivo], KEEPFILTERS ( LEFT ( Dim_Sistemas[Producto], 8 ) = "Rompedor" ) )',
         lambda c: obj_py(c["hp"], "ESCENARIO GLOBAL ROMPEDOR EXP-EB-10079"), "0.0")
    sp.c("ppmg", "dose", "ppmg", "ppmgo")
    sp.m("rdgpd", "[Rompedor directo GPD]", lambda c: (lambda d: None if d.empty else d.groupby("Fecha")["Consumo real [GPD]"].sum().mean())(
        c["hp"][(c["hp"]["Tipo"] == "Punto") & c["hp"]["Sistema"].isin(c["rd_sist"])]), "#,0.0")
    sp.m("bswf", "[BSW fiscalizado %]", lambda c: mean(c["cc"]["BSW"]), "0.00")
    sp.m("meta", "[Meta BSW %]", lambda c: 0.5, "0.0")
    sp.c("bswf", "max", "bswf", "meta")
    sp.m("pap", "[Puesta a punto h]", lambda c: mean(c["cc"]["Tiempo puesta a punto [h]"]), "0.0")
    sp.c("pap", "max", "pap", 12)

    # Referencias operativas propuestas (ajustables): BSW de salida por etapa
    REF = {"fw": 25.0, "tc": 8.0, "tr": 1.5}

    def reb(key, eq, ref):
        sp.m(key, f'CALCULATE ( [BSW rebose %], Reboses[Equipo] = "{eq}" )', lambda c, e=eq: mean(c["reb"].loc[c["reb"]["Equipo"] == e, "BSW"]), "0.0")
        sp.c(key, "max", key, ref)

    def grp(key, g, ref, fmt="0.0"):
        sp.m(key, f'CALCULATE ( [BSW rebose %], Reboses[Grupo] = "{g}" )', lambda c, gg=g: mean(c["reb"].loc[c["reb"]["Grupo"] == gg, "BSW"]), fmt)
        sp.c(key, "max", key, ref)

    grp("bfw", "FWKO", REF["fw"]); grp("btc", "TANQUES DE CABEZA", REF["tc"]); grp("btr", "TRATADORES", REF["tr"], "0.00")

    pumps, stocks, tanks = [], [], []

    def dose_pt(key, punto):
        add_dose(sp, key, punto)
        pumps.append(key)
        sk = key + "_st"
        sp.m(sk, f'CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = "{punto}" )', lambda c, p=punto: stock_py(c, p), "0.0")
        sp.c(sk, "min", sk, 5, 2)
        stocks.append(sk)

    o = svg_open()
    o += header("DESHIDRATACIÓN DE CRUDO", "Prueba de campo Rubiales · RD EXP-EB-10079 · AE MC MX 7-4533")
    kx = 560
    o += kpi(kx, 14, 196, "PRODUCCIÓN REPORTADA", "prod", "BOPD")
    o += kpi(kx + 206, 14, 196, "PPM ROMPEDOR GLOBAL", "ppmg", "ppm", "ppmg")
    o += kpi(kx + 412, 14, 196, "BSW FISCALIZADO", "bswf", "%", "bswf")
    o += kpi(kx + 618, 14, 196, "PUESTA A PUNTO", "pap", "h", "pap")
    o += kpi(kx + 824, 14, 196, "ROMPEDOR CONSUMIDO", "rdgpd", "GPD")

    # --- Entrada de pozos y manifold
    o += t(20, 112, "FWKO 1–5 · SEPARACIÓN PRIMARIA", "h")
    o += pipe([(14, 401), (100, 401)])
    o += t(14, 372, "POZOS", "s d") + t(14, 390, "{{v:prod}}", "m b")
    o += t(14, 424, "Corte agua", "s d") + t(14, 440, "{{v:corte}}<tspan class='s d'> %</tspan>", "m b")
    o += pipe([(100, 185), (100, 617)], flow=False)
    o += t(150, 134, "RD ppm", "s b d", "middle") + t(198, 134, "AE ppm", "s b d", "middle")
    ys = [185, 293, 401, 509, 617]
    for i, cy in enumerate(ys, 1):
        o += pipe([(100, cy), (230, cy)])
        dose_pt(f"rf{i}", f"ENTRADA FWKO {i}")
        dose_pt(f"af{i}", f"ENTRADA FWKO {i} (AE)")
        o += pump(150, cy, f"rf{i}", "", f"rf{i}_r")
        o += pump(198, cy, f"af{i}", "", f"af{i}_r")
        o += pipe([(320, cy + 30), (320, cy + 44)], "pw", False)
        o += hvessel(230, cy - 30, 180, 60, f"FWKO {i}")
        o += t(320, cy + 18, "agua ↓", "s d", "middle")
        reb(f"bf{i}", f"REBOSE FWKO {i}", REF["fw"])
        o += pipe([(410, cy - 8), (500, cy - 8)])
        o += tag(417, cy - 2, 76, "BSW sal.", f"bf{i}", "%", f"bf{i}")
    o += pipe([(500, 177), (500, 609)], flow=False)
    o += t(230, 676, "Agua libre → pantalla Tratamiento de agua", "s d")

    # --- Tanques de cabeza
    o += t(560, 112, "TANQUES DE CABEZA", "h")
    o += pipe([(500, 401), (540, 401)])
    o += pipe([(540, 235), (540, 505)], flow=False)
    for j, (y0, nm) in enumerate([(165, "TK CABEZA 1"), (435, "TK CABEZA 2")], 1):
        cy = y0 + 70
        o += pipe([(540, cy), (620, cy)])
        dose_pt(f"rt{j}", f"ENTRADA TANQUE DE CABEZA {j}")
        o += pump(580, cy, f"rt{j}", "RD", f"rt{j}_r")
        o += pipe([(730, y0 + 40), (770, y0 + 40)])
        o += vtank(620, y0, 110, 170, nm)
        reb(f"bt{j}", f"REBOSE TK CABEZA {j}", REF["tc"])
        o += tag(620, y0 + 178, 110, "BSW rebose", f"bt{j}", "%", f"bt{j}")
    o += pipe([(770, 205), (770, 770)], flow=False)

    # --- Recuperación skim
    o += pipe([(450, 770), (770, 770)])
    o += t(300, 758, "Natas recuperadas skim", "s d") + t(300, 776, "{{v:natas}}<tspan class='s d'> BOPD</tspan>", "m b")
    dose_pt("rsk", "RECUPERACION SKIM TANK")
    o += pump(640, 770, "rsk", "RD skim", "rsk_r")

    # --- Tratadores
    o += t(830, 112, "TRATADORES ELECTROSTÁTICOS", "h")
    o += pipe([(770, 340), (860, 340)])
    dose_pt("rtr", "ENTRADA TRATADORES")
    o += pump(815, 340, "rtr", "RD", "rtr_r")
    o += pipe([(860, 190), (860, 500)], flow=False)
    trs = ["0001", "0101", "0201", "0301", "0401", "0501"]
    for y0 in (170, 400):
        o += pipe([(860, y0 + 95), (1114, y0 + 95)])
        o += pipe([(918, y0 + 8), (1140, y0 + 8)])
    o += pipe([(1140, 176), (1140, 408)], flow=False)
    for k, nm in enumerate(trs):
        col, row = k % 3, k // 3
        x, y0 = 890 + col * 84, 170 + row * 230
        o += vtank(x, y0, 56, 120, "")
        o += t(x + 28, y0 - 8, f"ET-{nm}", "s b", "middle")
        o += f"<path d='M{x+22} {y0+42} l8 10 l-6 0 l8 12' stroke='rgb(250,210,90)' stroke-width='2' fill='none'/>"
        reb(f"e{nm}", f"REBOSE TRATADOR ET {nm}", REF["tr"])
        o += tag(x - 8, y0 + 128, 72, "BSW", f"e{nm}", "%", f"e{nm}")

    # --- Almacenamiento y fiscalización
    o += t(1210, 112, "ALMACENAMIENTO Y FISCALIZACIÓN", "h")
    dose_pt("ral", "ENTRADA ALMACENAMIENTO")
    o += pipe([(1140, 300), (1190, 300), (1190, 235), (1530, 235)])
    o += pump(1165, 300, "ral", "RD", "ral_r")
    for k, tk in enumerate(["TK-103", "TK-203", "TK-303"]):
        x = 1210 + k * 112
        o += pipe([(x + 45, 235), (x + 45, 267)], flow=False)
        o += pipe([(x + 45, 561), (x + 45, 595)], flow=False)
        o += vtank(x, 267, 92, 210, tk)
        key = "tk" + tk[3:]
        sp.m(key, f'CALCULATE ( [BSW fiscalizado %], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = "{tk}" )',
             lambda c, tt=tk: mean(c["cc"].loc[c["cc"]["Punto de muestra"] == tt, "BSW"]), "0.00")
        sp.c(key, "max", key, "meta")
        tanks.append(key)
        o += tag(x - 4, 487, 100, "BSW lab", key, "%", key)
        kp = key + "p"
        sp.m(kp, f'CALCULATE ( [Puesta a punto h], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = "{tk}" )',
             lambda c, tt=tk: mean(c["cc"].loc[c["cc"]["Punto de muestra"] == tt, "Tiempo puesta a punto [h]"]), "0.0")
        sp.c(kp, "max", kp, 12)
        o += tag(x - 4, 527, 100, "Puesta a punto", kp, "h", kp)
    o += pipe([(1255, 595), (1560, 595)])
    o += f"<path d='M1560 583 L1584 595 L1560 607Z' fill='rgb(170,105,40)'/>"
    o += t(1405, 627, "ENTREGA / FISCALIZADO", "h", "middle")
    o += tag(1305, 637, 200, "BSW fiscalizado · meta ≤ {{v:meta}} %", "bswf", "%", "bswf", True)

    # --- Panel inferior: perfil de deshidratación
    for k in ["corte", "bfw", "btc", "btr", "bswf"]:
        sp.n("n" + k, "logbar", k, 0.1, 100, 92)
    o += logbars(820, 700, 520, 186, "PERFIL DE DESHIDRATACIÓN · BSW % (ESCALA LOG)",
                 [("Entrada", "corte", "ncorte", None), ("Sal. FWKO", "bfw", "nbfw", "bfw"), ("TK cabeza", "btc", "nbtc", "btc"),
                  ("Tratadores", "btr", "nbtr", "btr"), ("Fiscalizado", "bswf", "nbswf", "bswf")], "%", 0.1, 100, 0.5, "meta 0,5 %")

    # --- Alarmas
    sp.n("al_p", "count", pumps); sp.n("al_s", "count", stocks); sp.n("al_t", "countalm", tanks)
    sp.n("al_b", "count", [f"bf{i}" for i in range(1, 6)] + ["bt1", "bt2"] + [f"e{n}" for n in trs])
    o += f"<rect x='1356' y='700' width='228' height='186' rx='6' class='pn'/>" + t(1370, 722, "RESUMEN DE ALARMAS", "h")
    for i, (k, lab) in enumerate([("al_p", f"Bombas fuera de ±10 % (de {len(pumps)})"), ("al_s", "Puntos con stock &lt; 5 d"),
                                  ("al_b", "Etapas con BSW alto"), ("al_t", "Tanques > meta BSW")]):
        yy = 754 + i * 34
        o += t(1370, yy, f"{{{{n:{k}}}}}", "l b talm") + t(1404, yy - 1, lab, "s d")
    o += legend(24, 880)
    o += t(24, 848, "Referencias de BSW por etapa (propuesta, ajustable): FWKO ≤ 25 % · TK cabeza ≤ 8 % · tratadores ≤ 1,5 % · fiscal ≤ 0,5 %", "s d")
    o += t(24, 864, "Bomba: verde = ppm real dentro de ±10 % del objetivo · amarillo = 10–25 % · rojo intermitente = > 25 %", "s d")
    o += "</svg>"
    return sp, o


# ================================================================== AGUA
def agua():
    sp = Spec()
    sp.m("aguafw", "[Agua FWKO BWPD]", lambda c: daily_avg(c["pa"], c["pa"]["Corriente"].str.startswith("Agua FWKO")), "#,0")
    sp.m("aguafl", "[Agua a flotación BWPD]", lambda c: daily_avg(c["pa"], c["pa"]["Corriente"] == "Agua total trenes"), "#,0")
    sp.m("ret_n", "[N° retrolavados]", lambda c: len(c["rt"]) if len(c["rt"]) else 0, "0")
    sp.m("ret_rec", "[Recuperación ΔP %]", lambda c: (lambda d: None if d.empty else float(((d["ΔP antes [psi]"] - d["ΔP después [psi]"]) / (d["ΔP antes [psi]"] - 3)).mean()))(
        c["rt"][c["rt"]["ΔP antes [psi]"].notna() & c["rt"]["ΔP después [psi]"].notna() & (c["rt"]["ΔP antes [psi]"] > 3)]), "0%")
    sp.c("ret_rec", "min", "ret_rec", 0.85, 0.75)
    sp.m("dp_sp", "[Setpoint retrolavado psi]", lambda c: 15.0, "0")
    sp.m("dp_a", "[ΔP antes promedio psi]", lambda c: mean(c["rt"]["ΔP antes [psi]"]), "0.0")
    sp.m("dp_d", "[ΔP después promedio psi]", lambda c: mean(c["rt"]["ΔP después [psi]"]), "0.0")
    sp.c("dp_d", "max", "dp_d", 6)

    pumps, alarms_q = [], []
    o = svg_open()
    o += header("TRATAMIENTO DE AGUA", "Prueba de campo Rubiales · RI 7-6148 · CO 7-4295 · FL 7-4240 · CL 7-3882")

    # remoción total
    agua_q(sp, "ow_in", "ow", "ENTRADA FWKO")
    agua_q(sp, "ow_fw", "ow", "FWKO")
    agua_q(sp, "ow_sk", "ow", "SKIM TANKS")
    agua_q(sp, "ow_tr", "ow", "TRENES DE FLOTACIÓN", "0.0")
    agua_q(sp, "ow_fi", "ow", "FILTROS", "0.0")
    agua_q(sp, "ow_pi", "ow", "PISCINAS", "0.0")
    sp.m("rem", "[Remoción O/W %]", lambda c: (lambda e, x: 1 - x / e if e and x is not None else None)(
        mean(c["ca"].loc[c["ca"]["Grupo"] == "FWKO", "O/W [ppm]"]), mean(c["ca"].loc[c["ca"]["Punto de muestra"] == "PISCINA 0005", "O/W [ppm]"])), "0.0%")
    sp.c("rem", "min", "rem", 0.98, 0.95)
    kx = 560
    o += kpi(kx, 14, 196, "AGUA FWKO", "aguafw", "BWPD")
    o += kpi(kx + 206, 14, 196, "AGUA A FLOTACIÓN", "aguafl", "BWPD")
    o += kpi(kx + 412, 14, 196, "REMOCIÓN O/W FWKO → INY.", "rem", "", "rem")
    o += kpi(kx + 618, 14, 196, "RETROLAVADOS", "ret_n", "eventos")
    o += kpi(kx + 824, 14, 196, "RECUPERACIÓN ΔP", "ret_rec", "", "ret_rec")

    # --- FWKO (agua)
    o += t(20, 118, "FWKO 1–5 · AGUA LIBRE", "h")
    o += t(56, 140, "RI ent.", "s b d", "middle") + t(300, 140, "RI sal.", "s b d", "middle")
    ys = [175, 270, 365, 460, 555]
    for i, y in enumerate(ys, 1):
        o += pipe([(14, y), (100, y)], "po")
        add_dose(sp, f"ri{i}", f"ENTRADA FWKO {i} (RI)", True); pumps.append(f"ri{i}")
        add_dose(sp, f"ro{i}", f"SALIDA FWKO {i} (RI)", True); pumps.append(f"ro{i}")
        o += pump(56, y, f"ri{i}", "", f"ri{i}_r")
        o += hvessel(100, y - 24, 150, 48, f"FWKO {i}")
        sp.m(f"q{i}", f'CALCULATE ( AVERAGEX ( VALUES ( Produccion_Agua[Fecha] ), CALCULATE ( SUM ( Produccion_Agua[Valor] ) ) ), Produccion_Agua[Corriente] = "Agua FWKO {i}" )',
             lambda c, ii=i: daily_avg(c["pa"], c["pa"]["Corriente"] == f"Agua FWKO {ii}"), "#,0")
        o += t(175, y + 16, "{{v:q%d}}<tspan class='d'> BWPD</tspan>" % i, "s", "middle")
        o += pipe([(250, y + 10), (390, y + 10)], "pw")
        o += pump(300, y + 10, f"ro{i}", "", f"ro{i}_r")
        agua_q(sp, f"ow{i}", "ow", [f"SALIDA AGUA FWKO {i}"])
        sp.c(f"ow{i}", "max", f"ow{i}", 400)
        alarms_q.append(f"ow{i}")
        o += tag(320, y - 30, 64, "O/W", f"ow{i}", "", f"ow{i}")
    o += pipe([(390, 185), (390, 565)], "pw", False)
    o += t(14, 600, "RI dosificado en ppm sobre agua (objetivo 0,06)", "s d")

    # --- Skim tanks
    o += t(420, 118, "SKIM TANKS", "h")
    o += pipe([(390, 300), (410, 300), (410, 200), (770, 200)], "pw")
    for k in range(1, 5):
        x = 430 + (k - 1) * 86
        o += pipe([(x + 34, 200), (x + 34, 232)], "pw", False)
        o += vtank(x, 232, 68, 150, f"SKIM {k}", "gw")
        agua_q(sp, f"sk{k}", "ow", [f"SKIM {k}"])
        sp.c(f"sk{k}", "max", f"sk{k}", 150)
        alarms_q.append(f"sk{k}")
        o += tag(x - 4, 390, 76, "O/W sal.", f"sk{k}", "", f"sk{k}")
        o += pipe([(x + 34, 424), (x + 34, 450)], "pw", False)
    o += pipe([(464, 450), (790, 450)], "pw")
    o += pipe([(790, 450), (790, 160), (830, 160)], "pw")

    # --- Trenes de flotación
    o += t(840, 118, "TRENES DE FLOTACIÓN 15–23 · CO / FL / CL", "h")
    o += pipe([(830, 160), (830, 560)], "pw", False)
    for k, tr in enumerate(range(15, 24)):
        col, row = k % 3, k // 3
        x, y = 850 + col * 104, 150 + row * 140
        o += pipe([(830, y + 30), (x, y + 30)], "pw", False)
        o += f"<rect x='{x}' y='{y}' width='86' height='60' rx='6' fill='url(#gp)' stroke='rgb(120,134,152)' stroke-width='1.5'/>"
        for b in range(5):
            o += f"<circle cx='{x+12+b*15}' cy='{y+50-(b%2)*6}' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/>"
        o += t(x + 43, y + 20, f"TREN {tr}", "s b", "middle")
        for j, (ab, nm) in enumerate([("CO", "co"), ("FL", "fl"), ("CL", "cl")]):
            key = f"{nm}{tr}"
            add_dose(sp, key, f"TREN {tr} ({ab})", True); pumps.append(key)
            cx = x + 18 + j * 25
            o += f"<circle cx='{cx}' cy='{y+34}' r='7' class='f{{{{c:{key}}}}}' stroke='rgb(20,25,32)' stroke-width='1.5'/>"
            o += t(cx, y + 37, ab[0], "s b", "middle", " style='font-size:8px;fill:rgb(20,25,32)'")
        agua_q(sp, f"tr{tr}", "ow", [f"SALIDA TREN {tr}"], "0.0")
        sp.c(f"tr{tr}", "max", f"tr{tr}", 30)
        alarms_q.append(f"tr{tr}")
        o += tag(x, y + 66, 86, "O/W salida", f"tr{tr}", "ppm", f"tr{tr}")
    o += pipe([(1160, 180), (1160, 520)], "pw", False)
    o += pipe([(1160, 330), (1190, 330)], "pw")

    # --- Filtros
    o += t(1196, 118, "FILTROS · TRENES 14–21", "h")
    o += pipe([(1190, 150), (1190, 560)], "pw", False)
    for k, tr in enumerate(range(14, 22)):
        col, row = k % 2, k // 2
        x, y = 1206 + col * 92, 140 + row * 104
        o += f"<rect x='{x}' y='{y}' width='80' height='44' rx='4' class='eq'/>"
        o += f"<path d='M{x+4} {y+30} h72' stroke='rgb(170,150,100)' stroke-width='8' stroke-opacity='.7'/>"
        o += t(x + 8, y + 17, f"F-{tr}", "s b")
        agua_q(sp, f"nt{tr}", "ntu", [f"FILTRO {l} TREN {tr}" for l in "ABC"], "0.0")
        sp.c(f"nt{tr}", "max", f"nt{tr}", 25)
        alarms_q.append(f"nt{tr}")
        dk = f"rc{tr}"
        sp.m(dk, f'CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = "TREN {tr}" )',
             lambda c, tt=tr: (lambda d: None if d.empty else float(((d["ΔP antes [psi]"] - d["ΔP después [psi]"]) / (d["ΔP antes [psi]"] - 3)).mean()))(
                 c["rt"][(c["rt"]["Tren"] == f"TREN {tt}") & c["rt"]["ΔP antes [psi]"].notna() & c["rt"]["ΔP después [psi]"].notna() & (c["rt"]["ΔP antes [psi]"] > 3)]), "0%")
        sp.c(dk, "min", dk, 0.85, 0.75)
        alarms_q.append(dk)
        o += f"<circle cx='{x+70}' cy='{y+12}' r='5' class='f{{{{c:{dk}}}}}'/>"
        o += t(x, y + 60, "NTU <tspan class='b t{{c:nt%d}}'>{{v:nt%d}}</tspan>" % (tr, tr), "s d")
        o += t(x, y + 75, "Rec. ΔP <tspan class='b t{{c:rc%d}}'>{{v:rc%d}}</tspan>" % (tr, tr), "s d")
    o += t(1206, 572, "● recuperación ΔP por retrolavado", "s d") + t(1206, 586, "verde ≥ 85 · ámbar 75–85 · rojo &lt; 75", "s d")
    o += pipe([(1390, 330), (1420, 330)], "pw")

    # --- Piscinas
    o += t(1428, 118, "PISCINAS", "h")
    o += pipe([(1420, 180), (1420, 520)], "pw", False)
    pools = [("PISCINA 0002", "Vertimiento", 150), ("PISCINA 0004", "Vertimiento", 300), ("PISCINA 0005", "Inyección", 450)]
    for pk, (pn, tipo, y) in enumerate(pools):
        x = 1436
        o += pipe([(1420, y + 30), (x, y + 30)], "pw", False)
        o += f"<path d='M{x} {y} L{x+150} {y} L{x+138} {y+56} L{x+12} {y+56}Z' fill='url(#gp)' stroke='rgb(120,134,152)' stroke-width='1.5'/>"
        o += t(x + 75, y + 22, pn.replace("PISCINA ", "PISCINA "), "s b", "middle") + t(x + 75, y + 38, tipo.upper(), "s", "middle", " style='font-size:9px'")
        b = f"p{pk}"
        agua_q(sp, b + "ow", "ow", [pn], "0.0")
        agua_q(sp, b + "ss", "sst", [pn], "0.0")
        if tipo == "Vertimiento":
            agua_q(sp, b + "ph", "ph", [pn], "0.0")
            sp.c(b + "ph", "range", b + "ph", 6, 9)
            sp.c(b + "ow", "max", b + "ow", 1); sp.c(b + "ss", "max", b + "ss", 5)
            third = (b + "ph", "pH", "")
        else:
            agua_q(sp, b + "nt", "ntu", [pn], "0.0")
            sp.c(b + "nt", "max", b + "nt", 50)
            sp.c(b + "ow", "max", b + "ow", 5); sp.c(b + "ss", "max", b + "ss", 15)
            third = (b + "nt", "NTU", "")
        alarms_q += [b + "ow", b + "ss", third[0]]
        for j, (k, lab) in enumerate([(b + "ow", "G&amp;A"), (b + "ss", "SST"), (third[0], third[1])]):
            xx = x + j * 52
            o += f"<rect x='{xx}' y='{y+62}' width='48' height='34' rx='4' fill='rgb(26,32,41)' class='s{{{{c:{k}}}}}' stroke-width='2'/>"
            o += t(xx + 24, y + 75, lab, "s d", "middle", " style='font-size:9px'") + t(xx + 24, y + 91, f"{{{{v:{k}}}}}", "m b", "middle")
    o += t(1428, 596, "Vert.: G&amp;A≤1 · SST≤5 · pH 6–9", "s d")
    o += t(1428, 612, "Iny.: G&amp;A≤5 · SST≤15 · NTU≤50", "s d")

    # --- Inferior: perfil O/W
    for k in ["ow_in", "ow_fw", "ow_sk", "ow_tr", "ow_fi", "ow_pi"]:
        sp.n("n" + k, "logbar", k, 0.1, 10000, 110)
    o += logbars(20, 640, 760, 230, "REMOCIÓN DE ACEITE EN AGUA · O/W ppm (ESCALA LOG)",
                 [("Entrada FWKO", "ow_in", "now_in", None), ("Salida FWKO", "ow_fw", "now_fw", None), ("Skim tanks", "ow_sk", "now_sk", None),
                  ("Salida trenes", "ow_tr", "now_tr", None), ("Filtros", "ow_fi", "now_fi", None), ("Piscinas", "ow_pi", "now_pi", None)],
                 "ppm", 0.1, 10000, 5, "límite inyección 5 ppm")
    # retrolavados
    o += f"<rect x='800' y='640' width='420' height='230' rx='6' class='pn'/>" + t(814, 662, "RETROLAVADOS DE FILTROS", "h")
    o += tag(814, 680, 125, "ΔP antes prom.", "dp_a", "psi", "dp_a_c")
    sp.m("dp_hi", "1.3 * [Setpoint retrolavado psi]", lambda c: 19.5, "0.0")
    sp.c("dp_a_c", "max", "dp_a", "dp_hi")
    o += tag(949, 680, 125, "ΔP después prom.", "dp_d", "psi", "dp_d")
    o += tag(1084, 680, 125, "Recuperación ΔP", "ret_rec", "", "ret_rec")
    # barra ΔP
    o += t(814, 750, "ΔP antes vs después (0–20 psi)", "s d")
    sp.n("bda", "logbar", "dp_a", 1, 20, 330); sp.n("bdd", "logbar", "dp_d", 1, 20, 330)
    o += f"<rect x='814' y='760' width='330' height='16' rx='3' fill='rgb(40,48,60)'/><rect x='814' y='760' width='{{{{n:bda}}}}' height='16' rx='3' fill='rgb(242,182,46)'/>"
    o += f"<rect x='814' y='782' width='330' height='16' rx='3' fill='rgb(40,48,60)'/><rect x='814' y='782' width='{{{{n:bdd}}}}' height='16' rx='3' fill='rgb(46,164,94)'/>"
    o += t(1152, 773, "antes", "s d") + t(1152, 795, "después", "s d")
    o += t(814, 830, "Escala log · setpoint de retrolavado {{v:dp_sp}} psi · lecho limpio 3 psi", "s d")

    sp.n("al_p", "count", pumps); sp.n("al_q", "count", alarms_q)
    o += f"<rect x='1240' y='640' width='344' height='230' rx='6' class='pn'/>" + t(1254, 662, "RESUMEN DE ALARMAS", "h")
    o += t(1254, 700, "{{n:al_p}}", "l b talm") + t(1290, 699, f"Bombas fuera de ±10 % (de {len(pumps)})", "s d")
    o += t(1254, 734, "{{n:al_q}}", "l b talm") + t(1290, 733, "Puntos de calidad en atención/alarma", "s d")
    o += t(1254, 768, "{{v:ret_n}}", "l b") + t(1290, 767, "Retrolavados en el periodo", "s d")
    o += t(1254, 800, "Ref. proceso (propuesta): FWKO O/W ≤ 400 · skim ≤ 150", "s d")
    o += t(1254, 816, "trenes ≤ 30 ppm · filtros ≤ 25 NTU", "s d")
    o += legend(24, 892)
    o += "</svg>"
    # 'rem' no se usa en plantilla
    return sp, o
