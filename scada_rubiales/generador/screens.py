import math
import interf
import pandas as pd
from core import Spec

W, H = 1600, 900
STATIC = False   # True: versión de fondo para Power BI (sin paneles de gráficas internos)

# ------------------------------------------------------------------ estilos
STYLE = (
    "<style>"
    "text{font-family:Segoe UI,Arial,sans-serif;fill:rgb(222,228,236)}"
    ".d{fill:rgb(138,150,166)}.s{font-size:11px}.m{font-size:13px}.b{font-weight:600}"
    ".l{font-size:16px;font-weight:600}.xl{font-size:24px;font-weight:700}.h{font-size:12px;font-weight:600;letter-spacing:1.5px;fill:rgb(138,150,166)}"
    ".eq{fill:rgb(36,44,56);stroke:rgb(120,134,152);stroke-width:1.5}"
    ".pn{fill:rgb(28,34,43);stroke:rgb(52,62,76);stroke-width:1}"
    ".po{stroke:rgb(170,105,40);stroke-width:6;fill:none}.pw{stroke:rgb(40,122,192);stroke-width:6;fill:none}"
    ".pr{stroke:rgb(222,52,52);stroke-width:6;fill:none}.pm{stroke:rgb(150,32,66);stroke-width:6;fill:none}.pk{stroke:rgb(10,10,12);stroke-width:5;fill:none}.pu{stroke:rgb(150,160,172);stroke-width:9;fill:none}.pg{stroke:rgb(150,165,180);stroke-width:6;fill:none}"
    ".hot{fill:transparent;cursor:pointer}.hl{stroke:rgb(204,0,0);stroke-width:4;stroke-dasharray:10 5;fill:rgba(204,0,0,.07)}.nh{stroke:none}"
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
    s = (f"<path d='{d}' class='pu'/>" if kind == "pk" else "") + f"<path d='{d}' class='{kind}'/>"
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
            + t(x + w / 2, y + h / 2 - 4, name, "m b", "middle", " style='fill:rgb(255,255,255)'"))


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



def atank(x, y, w, h, name, grad="go", coil=True, sub=""):
    """Tanque atmosférico (FWKO / skim): techo cónico, escalera y serpentín."""
    r = 12
    s = f"<path d='M{x-3} {y+r} L{x+w/2:.0f} {y} L{x+w+3} {y+r}Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/>"
    s += f"<rect x='{x}' y='{y+r}' width='{w}' height='{h-r}' fill='url(#{grad})' stroke='rgb(120,134,152)' stroke-width='1.5'/>"
    if coil:
        a, b = x + w * 0.42, w * 0.45
        s += f"<path d='M{a:.0f} {y+r+4} h{b:.0f} v4 h-{b:.0f} v4 h{b:.0f}' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/>"
    s += f"<line x1='{x+3}' y1='{y+r+4}' x2='{x+w*0.35:.0f}' y2='{y+h}' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/>"
    s += t(x + w * 0.62, (y + h - 22) if coil else (y + h / 2 + 4), name, "m b", "middle", " style='fill:rgb(255,255,255)'")
    if sub:
        s += t(x + w * 0.62, y + h / 2 + 21, sub, "s", "middle", " style='font-size:9px'")
    return s


def cpump(x, y, label, above=False):
    """Bomba centrífuga de transferencia (estática)."""
    s = (f"<rect x='{x-17}' y='{y-6}' width='14' height='12' rx='2' fill='rgb(38,78,190)' stroke='rgb(150,170,230)'/>"
         f"<circle cx='{x+3}' cy='{y}' r='9' fill='rgb(38,78,190)' stroke='rgb(150,170,230)' stroke-width='1.5'/><circle cx='{x+3}' cy='{y}' r='3' fill='rgb(210,220,245)'/>")
    return s + t(x, y - 15 if above else y + 22, label, "s d", "middle", " style='font-size:10px'")


def hx(x, y, w, name):
    """Intercambiador de calor de tubo y coraza."""
    s = f"<rect x='{x}' y='{y-11}' width='{w}' height='22' rx='5' fill='rgb(150,220,235)' stroke='rgb(80,140,160)' stroke-width='1.5'/>"
    s += f"<rect x='{x-5}' y='{y-14}' width='6' height='28' fill='rgb(110,120,140)'/><rect x='{x+w-1}' y='{y-14}' width='6' height='28' fill='rgb(110,120,140)'/>"
    s += f"<line x1='{x+w*0.3:.0f}' y1='{y-11}' x2='{x+w*0.3:.0f}' y2='{y-18}' stroke='rgb(110,120,140)' stroke-width='4'/><line x1='{x+w*0.7:.0f}' y1='{y+11}' x2='{x+w*0.7:.0f}' y2='{y+18}' stroke='rgb(110,120,140)' stroke-width='4'/>"
    return s + t(x + w / 2, y + 34, name, "s d", "middle", " style='font-size:10px'")


def htreater(x, y, w, h, name):
    """Tratador electrostático horizontal con rejilla y aisladores."""
    s = f"<rect x='{x+w*0.3:.0f}' y='{y-12}' width='{w*0.4:.0f}' height='8' fill='rgb(120,124,132)'/>"
    s += f"<rect x='{x+w*0.18:.0f}' y='{y-5}' width='{w*0.64:.0f}' height='6' fill='rgb(240,220,40)'/>"
    s += f"<rect x='{x}' y='{y}' width='{w}' height='{h}' rx='{h//2}' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/>"
    return s + t(x + w / 2, y + h / 2 - 2, name, "s b", "middle", " style='fill:rgb(255,255,255)'")


def manifold(x, y, w, name):
    s = f"<rect x='{x}' y='{y}' width='{w}' height='7' rx='2' fill='rgb(150,160,172)'/>"
    for i in range(5):
        s += f"<rect x='{x+6+i*(w-12)/4:.0f}' y='{y+7}' width='7' height='5' fill='rgb(110,60,40)'/>"
    return s + t(x + 10, y - 5, name, "s b")


def wemco(x, y, w, h, name):
    s = ""
    for i in range(3):
        mx = x + 14 + i * (w - 28) / 2
        s += f"<rect x='{mx-5:.0f}' y='{y-10}' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='{mx:.0f}' y1='{y}' x2='{mx:.0f}' y2='{y+h-14}' stroke='rgb(180,200,220)' stroke-opacity='.5'/>"
    s += f"<rect x='{x}' y='{y}' width='{w}' height='{h}' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/>"
    for b in range(5):
        s += f"<circle cx='{x+10+b*(w-20)/4:.0f}' cy='{y+h-8-(b%2)*5}' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/>"
    return s + t(x + w / 2, y + 15, name, "s b", "middle")


def wemco_s(x, y, w, h, name, fs=9):
    """Celda DAF compacta (trenes 1–21)."""
    s = f"<rect x='{x}' y='{y}' width='{w}' height='{h}' rx='6' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='1.5'/>"
    for b in range(4):
        s += f"<circle cx='{x+8+b*(w-16)/3:.0f}' cy='{y+h-5}' r='2' fill='rgb(200,230,255)' fill-opacity='.6'/>"
    return s + t(x + w / 2, y + 12, name, "s b", "middle", f" style='font-size:{fs}px'")


def pipelegend(x, y, items, vertical=False):
    s = ""
    for i, (k, lab) in enumerate(items):
        xx, yy = (x, y + i * 18) if vertical else (x + i * 230, y)
        s += (f"<path d='M{xx} {yy} h26' class='pu'/>" if k == "pk" else "") + f"<path d='M{xx} {yy} h26' class='{k}'/>" + t(xx + 34, yy + 4, lab, "s d")
    return s


def sel(col, vals):
    vs = ", ".join(f'"{v}"' for v in vals)
    return f"( ISFILTERED ( {col} ) && NOT ISEMPTY ( FILTER ( VALUES ( {col} ), {col} IN {{ {vs} }} ) ) )"


def hot(sp, eq, conds, x, y, w, h):
    """Zona clicable/resaltable de un equipo. conds: [(columna, [valores])]."""
    k = "hs" + "".join(ch for ch in eq if ch.isalnum())
    if k not in sp.raw:
        sp.m(k, " || ".join(sel(col, v) for col, v in conds), lambda c: False, "0", wrap=False)
        sp.c("h" + k, "flag", k)
    return f"<rect class='hot {{{{c:h{k}}}}}' data-eq='{eq}' x='{x}' y='{y}' width='{w}' height='{h}' rx='8'/>"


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

    def remul(key, eq):
        sp.m(key, f'CALCULATE ( [Emulsión rebose %], Reboses[Equipo] = "{eq}" )', lambda c, e=eq: mean(c["reb"].loc[c["reb"]["Equipo"] == e, "Emulsión"]), "0.0")

    def offline(x, y, w, h, label="FUERA DE LÍNEA"):
        return (f"<rect x='{x}' y='{y}' width='{w}' height='{h}' fill='rgb(246,246,246)' fill-opacity='.78'/>"
                f"<rect x='{x+w/2-62:.0f}' y='{y+h/2-11:.0f}' width='124' height='22' rx='3' fill='rgb(109,110,113)'/>"
                + t(x + w / 2, y + h / 2 + 4, label, "s b", "middle", " style='fill:rgb(255,255,255);font-size:10px'"))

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

    # --- Manifolds 1A / 1B y FWKO (aplicación del ~80 % del rompedor)
    o += t(20, 112, "MANIFOLD Y FWKO 300-TK-0101/0301", "h") + t(20, 128, "5 FWKO · t. residencia 20–30 h", "s d")
    o += manifold(14, 158, 72, "MANIFOLD 1A") + manifold(14, 222, 72, "MANIFOLD 1B")
    o += pipe([(18, 170), (18, 218)], "pr")
    o += pipe([(86, 226), (100, 226)], "pr")
    o += t(14, 300, "POZOS", "s d") + t(14, 318, "{{v:prod}}", "m b") + t(14, 332, "BOPD", "s d")
    o += t(14, 362, "Corte agua", "s d") + t(14, 378, "{{v:corte}}<tspan class='s d'> %</tspan>", "m b")
    o += pipe([(100, 185), (100, 617)], "pr", False)
    o += t(140, 150, "RD", "s b d", "middle") + t(184, 150, "AE", "s b d", "middle")
    ys = [185, 293, 401, 509, 617]
    for i, cy in enumerate(ys, 1):
        o += pipe([(100, cy), (215, cy)], "pr")
        dose_pt(f"rf{i}", f"ENTRADA FWKO {i}")
        dose_pt(f"af{i}", f"ENTRADA FWKO {i} (AE)")
        o += pump(140, cy, f"rf{i}", "", f"rf{i}_r")
        o += pump(184, cy, f"af{i}", "", f"af{i}_r")
        o += pipe([(300, cy + 34), (300, cy + 46)], "pg", False)
        o += atank(215, cy - 34, 170, 68, f"FWKO {i}")
        o += t(300, cy + 30, "interfase: sin medición", "s", "middle", " style='font-size:9px;fill:rgb(255,255,255)'")
        reb(f"bf{i}", f"REBOSE FWKO {i}", REF["fw"])
        o += pipe([(385, cy - 6), (478, cy - 6)], "pm")
        o += tag(392, cy, 76, "BSW sal.", f"bf{i}", "%", f"bf{i}")
        remul(f"ef{i}", f"REBOSE FWKO {i}")
        o += t(430, cy + 46, "Emul. {{v:ef%d}} %%" % i, "s d", "middle", " style='font-size:10px'")
    o += pipe([(478, 179), (478, 611)], "pm", False)
    o += t(215, 678, "Agua libre → pantalla Tratamiento de agua", "s d")

    # --- Tanques de cabeza
    o += t(510, 112, "TK DE CABEZA 300-TK-0001", "h") + t(510, 128, "t. residencia 3–6 h", "s d")
    o += pipe([(478, 401), (510, 401)], "pm")
    o += pipe([(510, 235), (510, 505)], "pm", False)
    for j, (y0, nm) in enumerate([(165, "TK CABEZA 1"), (435, "TK CABEZA 2")], 1):
        cy = y0 + 70
        if j == 2:   # TK cabeza 2 apagado
            o += pipe([(510, cy), (590, cy)], "pm", False)
            o += f"<circle cx='550' cy='{cy-22}' r='10' fill='rgb(167,169,172)'/>" + t(550, cy - 36, "RD", "s d", "middle")
            o += f"<path d='M590 {y0+10} Q645 {y0-10} 700 {y0+10} L700 {y0+170} L590 {y0+170}Z' fill='rgb(236,237,238)' stroke='rgb(167,169,172)' stroke-width='1.5' stroke-dasharray='5 4'/>"
            o += t(645, y0 - 6, nm, "m b d", "middle") + offline(590, y0 + 10, 110, 160, "FUERA DE SERVICIO")
            continue
        o += pipe([(510, cy), (590, cy)], "pm")
        dose_pt(f"rt{j}", f"ENTRADA TANQUE DE CABEZA {j}")
        o += pump(550, cy, f"rt{j}", "RD", f"rt{j}_r")
        o += pipe([(700, y0 + 40), (730, y0 + 40)], "pm")
        o += interf.crude_tank(sp, 590, y0, 110, 170, nm, 32.7)
        reb(f"bt{j}", f"REBOSE TK CABEZA {j}", REF["tc"])
        o += tag(590, y0 + 178, 110, "BSW rebose", f"bt{j}", "%", f"bt{j}")
        remul(f"et{j}", f"REBOSE TK CABEZA {j}")
        o += t(645, y0 + 226, "Emulsión {{v:et%d}} %%" % j, "s d", "middle")
    o += pipe([(730, 205), (730, 475)], "pm", False)

    # --- Houttuin → RD tratadores → (recuperación skim) → intercambiador → tratadores
    o += t(760, 112, "CALENTAMIENTO Y TRATADORES ET", "h") + t(760, 128, "t. residencia 30–60 min", "s d")
    o += pipe([(730, 340), (905, 340)], "pm")
    o += cpump(752, 340, "Houttuin")
    dose_pt("rtr", "ENTRADA TRATADORES")
    o += pump(792, 340, "rtr", "RD", "rtr_r")
    o += hx(832, 340, 50, "HE-0002/0402")
    o += f"<path d='M866 286 V318' stroke='rgb(222,52,52)' stroke-width='2'/><path d='M861 312 L866 322 L871 312Z' fill='rgb(222,52,52)'/>" + t(872, 296, "vapor", "s d", "start", " style='font-size:10px'")
    # Skim tank y recuperación de natas (se une antes del intercambiador)
    o += pipe([(700, 730), (815, 730), (815, 340)], "pm")
    o += atank(560, 696, 140, 70, "SKIM", "gw", False, "400-TK-0101")
    dose_pt("rsk", "RECUPERACION SKIM TANK")
    o += pump(760, 730, "rsk", "RD skim", "rsk_r")
    o += t(420, 722, "Natas recuperadas", "s d") + t(420, 740, "{{v:natas}}<tspan class='s d'> BOPD</tspan>", "m b")
    o += pipe([(905, 187), (905, 407)], "pm", False)
    trs = ["0001", "0101", "0201", "0301", "0401", "0501"]
    OFF_TR = {"0401", "0501"}
    rows = [170, 280, 390]
    for y0 in rows:
        o += pipe([(905, y0 + 17), (1135, y0 + 17)], "pm", False)
        o += pipe([(1135, y0 + 17), (1160, y0 + 17)], "pk", False)
    o += pipe([(1160, 187), (1160, 407)], "pk", False)
    for k, nm in enumerate(trs):
        col, row = k % 2, k // 2
        x, y0 = 925 + col * 110, rows[row]
        o += htreater(x, y0, 100, 34, f"ET-{nm}")
        if nm in OFF_TR:
            o += offline(x - 4, y0 - 14, 108, 90)
            continue
        reb(f"e{nm}", f"REBOSE TRATADOR ET {nm}", REF["tr"])
        o += tag(x + 14, y0 + 40, 72, "BSW", f"e{nm}", "%", f"e{nm}")
        remul(f"m{nm}", f"REBOSE TRATADOR ET {nm}")
        o += t(x + 50, y0 + 88, "Emul. {{v:m%s}} %%" % nm, "s d", "middle", " style='font-size:10px'")

    # --- Crudo tratado → almacenamiento → estación de bombeo
    o += t(1210, 112, "ALMACENAMIENTO 300-TK-0103/0203", "h")
    o += t(1210, 150, "Crudo tratado (BS&amp;W &lt; 0,5 %) precalienta el FWKO", "s d") + t(1210, 166, "por el serpentín antes de llegar a almacenamiento.", "s d")
    dose_pt("ral", "ENTRADA ALMACENAMIENTO")
    o += pipe([(1160, 300), (1190, 300), (1190, 235), (1530, 235)], "pk")
    o += pump(1175, 300, "ral", "RD", "ral_r")
    for k, tk in enumerate(["TK-103", "TK-203", "TK-303"]):
        x = 1210 + k * 112
        o += pipe([(x + 45, 235), (x + 45, 267)], "pk", False)
        o += pipe([(x + 45, 437), (x + 45, 595)], "pk", False)
        o += interf.crude_tank(sp, x, 267, 92, 170, tk, 38.1, inside=True)
        key = "tk" + tk[3:]
        sp.m(key, f'CALCULATE ( [BSW fiscalizado %], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = "{tk}" )',
             lambda c, tt=tk: mean(c["cc"].loc[c["cc"]["Punto de muestra"] == tt, "BSW"]), "0.00")
        sp.c(key, "max", key, "meta")
        tanks.append(key)
        o += tag(x - 4, 445, 100, "BSW lab.", key, "%", key)
        kc = key + "c"
        sp.m(kc, f'CALCULATE ( [BSW cliente prom], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = "{tk}" )',
             lambda c, tt=tk: mean(c["cc"].loc[c["cc"]["Punto de muestra"] == tt, "BSW cliente"]), "0.00")
        sp.c(kc, "max", kc, "meta")
        o += tag(x - 4, 481, 100, "BSW cliente", kc, "%", kc)
        ke = key + "e"
        sp.m(ke, f'CALCULATE ( AVERAGE ( tPerfilCrudo[Emulsión (%)] ), Tanque[Tanque] = "{tk}" )',
             lambda c, tt=tk: mean(c["pcr"].loc[c["pcr"]["Tanque"] == tt, "Emulsión (%)"]) if "pcr" in c else None, "0.00")
        sp.c(ke, "min", ke, 0, 0)
        o += tag(x - 4, 517, 100, "Emulsión", ke, "%", ke)
        kp = key + "p"
        sp.m(kp, f'CALCULATE ( [Puesta a punto h], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = "{tk}" )',
             lambda c, tt=tk: mean(c["cc"].loc[c["cc"]["Punto de muestra"] == tt, "Tiempo puesta a punto [h]"]), "0.0")
        sp.c(kp, "max", kp, 12)
        o += tag(x - 4, 553, 100, "T. fiscalización", kp, "h", kp)
    o += pipe([(1255, 595), (1560, 595)], "pk")
    o += f"<path d='M1560 583 L1584 595 L1560 607Z' fill='rgb(10,10,12)' stroke='rgb(150,160,172)'/>"
    o += t(1580, 625, "→ ESTACIÓN DE BOMBEO RUBIALES", "h", "end")
    sp.m("temp", "[Average Temperatura]", lambda c: mean(c["cc"]["Temperatura"]), "0")
    o += tag(1210, 637, 86, "Temp. TK", "temp", "°F", "tempc")
    sp.c("tempc", "min", "temp", 0, 0)
    o += tag(1305, 637, 200, "BSW fiscalizado · meta ≤ {{v:meta}} %", "bswf", "%", "bswf", True)
    o += pipelegend(24, 812, [("pr", "Crudo BS&amp;W &gt; 80 % (manifold)"), ("pm", "Crudo en tratamiento"), ("pk", "Crudo tratado &lt; 0,5 %")])

    # --- Panel inferior: perfil de deshidratación
    for k in ["corte", "bfw", "btc", "btr", "bswf"]:
        sp.n("n" + k, "logbar", k, 0.1, 100, 92)
    if STATIC:
        sp.n("al_p", "count", pumps); sp.n("al_s", "count", stocks); sp.n("al_t", "countalm", tanks)
        sp.n("al_b", "count", [f"bf{i}" for i in range(1, 6)] + ["bt1"] + [f"e{n}" for n in trs if n not in OFF_TR])
    else:
      o += logbars(820, 700, 520, 186, "PERFIL DE DESHIDRATACIÓN · BSW % (ESCALA LOG)",
                   [("Entrada", "corte", "ncorte", None), ("Sal. FWKO", "bfw", "nbfw", "bfw"), ("TK cabeza", "btc", "nbtc", "btc"),
                    ("Tratadores", "btr", "nbtr", "btr"), ("Fiscalizado", "bswf", "nbswf", "bswf")], "%", 0.1, 100, 0.5, "meta 0,5 %")

      # --- Alarmas
      sp.n("al_p", "count", pumps); sp.n("al_s", "count", stocks); sp.n("al_t", "countalm", tanks)
      sp.n("al_b", "count", [f"bf{i}" for i in range(1, 6)] + ["bt1"] + [f"e{n}" for n in trs if n not in OFF_TR])
      o += f"<rect x='1356' y='700' width='228' height='186' rx='6' class='pn'/>" + t(1370, 722, "RESUMEN DE ALARMAS", "h")
      for i, (k, lab) in enumerate([("al_p", f"Bombas fuera de ±10 % (de {len(pumps)})"), ("al_s", "Puntos con stock &lt; 5 d"),
                                    ("al_b", "Etapas con BSW alto"), ("al_t", "Tanques > meta BSW")]):
          yy = 754 + i * 34
          o += t(1370, yy, f"{{{{n:{k}}}}}", "l b talm") + t(1404, yy - 1, lab, "s d")
    o += legend(24, 880)
    o += t(24, 848, "Ref. BSW por etapa (propuesta): FWKO ≤ 25 % · TK cabeza ≤ 8 % · tratadores ≤ 1,5 % · fiscal ≤ 0,5 % · t. residencia total ≈ 37 h", "s d")
    o += t(24, 864, "Bomba: verde = ppm real dentro de ±10 % del objetivo · amarillo = 10–25 % · rojo intermitente = > 25 %", "s d")
    # zonas clicables / resaltado del equipo elegido
    sp.rf = ["Tanque[Tanque]", "Reboses[Equipo]", "Dim_Sistemas[Sistema]"]
    H = ""
    for i, cy in enumerate(ys, 1):
        H += hot(sp, f"FWKO {i}", [("Reboses[Equipo]", [f"REBOSE FWKO {i}"]), ("Dim_Sistemas[Sistema]", [f"ENTRADA FWKO {i}", f"ENTRADA FWKO {i} (AE)"])], 106, cy - 46, 370, 98)
    for j, y0 in [(1, 165), (2, 435)]:
        H += hot(sp, f"TK CABEZA {j}", [("Tanque[Tanque]", [f"TK CABEZA {j}"]), ("Reboses[Equipo]", [f"REBOSE TK CABEZA {j}"]),
                                         ("Dim_Sistemas[Sistema]", [f"ENTRADA TANQUE DE CABEZA {j}"])], 530, y0 - 26, 182, 262)
    for k, nm in enumerate(trs):
        x, y0 = 925 + (k % 2) * 110, rows[k // 2]
        H += hot(sp, f"ET-{nm}", [("Reboses[Equipo]", [f"REBOSE TRATADOR ET {nm}"])], x - 8, y0 - 16, 116, 112)
    for k, tk in enumerate(["TK-103", "TK-203", "TK-303"]):
        H += hot(sp, tk, [("Tanque[Tanque]", [tk])], 1202 + k * 112, 258, 108, 334)
    o += H
    o += "</svg>"
    return sp, o


# ================================================================== AGUA
TRENES = list(range(1, 22))   # trenes DAF 1–21 (el Excel hoy trae datos de 14–23)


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

    # --- FWKO (agua libre) desde el manifold principal CPF-2
    o += t(20, 112, "MANIFOLD CPF-2 Y FWKO 300-TK-0101", "h") + t(20, 128, "Agua libre · t. residencia 3–6 h", "s d")
    o += t(56, 146, "RI ent.", "s b d", "middle") + t(300, 146, "RI sal.", "s b d", "middle")
    o += pipe([(14, 175), (14, 555)], "pr", False)
    ys = [180, 275, 370, 465, 560]
    for i, y in enumerate(ys, 1):
        o += pipe([(14, y), (100, y)], "pr")
        add_dose(sp, f"ri{i}", f"ENTRADA FWKO {i} (RI)", True); pumps.append(f"ri{i}")
        add_dose(sp, f"ro{i}", f"SALIDA FWKO {i} (RI)", True); pumps.append(f"ro{i}")
        o += pump(56, y, f"ri{i}", "", f"ri{i}_r")
        o += pipe([(250, y + 10), (390, y + 10)], "pg")
        o += atank(100, y - 30, 150, 60, f"FWKO {i}")
        sp.m(f"q{i}", f'CALCULATE ( AVERAGEX ( VALUES ( Produccion_Agua[Fecha] ), CALCULATE ( SUM ( Produccion_Agua[Valor] ) ) ), Produccion_Agua[Corriente] = "Agua FWKO {i}" )',
             lambda c, ii=i: daily_avg(c["pa"], c["pa"]["Corriente"] == f"Agua FWKO {ii}"), "#,0")
        o += t(193, y + 23, "{{v:q%d}}<tspan class='d'> BWPD</tspan>" % i, "s", "middle", " style='font-size:10px'")
        o += pump(300, y + 10, f"ro{i}", "", f"ro{i}_r")
        agua_q(sp, f"ow{i}", "ow", [f"SALIDA AGUA FWKO {i}"])
        sp.c(f"ow{i}", "max", f"ow{i}", 400)
        alarms_q.append(f"ow{i}")
        o += tag(320, y - 30, 64, "O/W", f"ow{i}", "", f"ow{i}")
    o += pipe([(390, 190), (390, 610)], "pg", False)
    o += pipe([(300, 610), (390, 610)], "pg")
    o += t(296, 614, "Agua TK cabeza 300-TK-0001", "s d", "end")
    o += t(14, 632, "RI = rompedor inverso, ppm sobre agua (objetivo 0,06)", "s d")

    # --- Ruhr Pumpen → Skim tanks 400-TK-0101 → Flowserve
    o += t(420, 112, "SKIM TANKS 400-TK-0101", "h") + t(420, 128, "t. residencia 3–6 h", "s d")
    o += pipe([(390, 200), (770, 200)], "pg")
    o += cpump(424, 200, "Ruhr Pumpen")
    for k in range(1, 5):
        x = 425 + (k - 1) * 78
        o += pipe([(x + 31, 200), (x + 31, 232)], "pg", False)
        o += pipe([(x + 31, 422), (x + 31, 450)], "pg", False)
        o += interf.skim_tank(sp, x, 232, 62, 150, f"SKIM {k}")
        agua_q(sp, f"sk{k}", "ow", [f"SKIM {k}"])
        sp.c(f"sk{k}", "max", f"sk{k}", 150)
        alarms_q.append(f"sk{k}")
        o += tag(x - 4, 390, 70, "O/W sal.", f"sk{k}", "", f"sk{k}")
    o += f"<rect x='745' y='232' width='30' height='60' fill='rgb(200,24,60)' stroke='rgb(240,120,140)'/><path d='M745 292 L760 308 L775 292Z' fill='rgb(200,24,60)'/>"
    o += t(759, 226, "Recup.", "s d", "middle") + t(759, 324, "natas → crudo", "s d", "middle", " style='font-size:10px'")
    o += pipe([(456, 450), (790, 450), (790, 160), (830, 160)], "pg")
    o += cpump(700, 450, "Flowserve")
    o += pipelegend(440, 520, [("pr", "Emulsión del manifold"), ("pg", "Agua aceitosa"), ("pw", "Agua tratada")], True)

    # --- Flotación WEMCO 400-PK-0101 (trenes 1–21)
    o += t(840, 112, "FLOTACIÓN WEMCO 400-PK-0101", "h") + t(840, 128, "Trenes 1–21 · CL + FL a la entrada · CO a la salida (t. res. 12 min)", "s d")
    o += pipe([(830, 160), (830, 600)], "pg", False)
    for k, tr in enumerate(TRENES):
        col, row = k % 4, k // 4
        x, y = 846 + col * 77, 142 + row * 80
        if col == 0:
            o += pipe([(830, y + 18), (x, y + 18)], "pg", False)
        o += wemco_s(x, y, 74, 36, f"TREN {tr}", 10)
        for (ab, nm, cx) in [("CL", "cl", x + 12), ("FL", "fl", x + 28), ("CO", "co", x + 62)]:
            key = f"{nm}{tr}"
            add_dose(sp, key, f"TREN {tr} ({ab})", True); pumps.append(key)
            o += f"<circle cx='{cx}' cy='{y+24}' r='6' class='f{{{{c:{key}}}}}' stroke='rgb(20,25,32)' stroke-width='1'/>"
            o += t(cx, y + 27, ab[:2], "s b", "middle", " style='font-size:6px;fill:rgb(20,25,32)'")
        agua_q(sp, f"tr{tr}", "ow", [f"SALIDA TREN {tr}"], "0.0")
        sp.c(f"tr{tr}", "max", f"tr{tr}", 30)
        alarms_q.append(f"tr{tr}")
        o += tag(x, y + 39, 74, "O/W sal.", f"tr{tr}", "", f"tr{tr}")
    o += pipe([(1160, 160), (1160, 600)], "pw", False)
    o += pipe([(1160, 330), (1190, 330)], "pw")
    o += cpump(1172, 330, "Griswold")

    # --- Filtros
    o += t(1206, 112, "FILTROS A/B/C", "h") + t(1206, 128, "Trenes 1–21 · NTU · rec. ΔP", "s d")
    o += pipe([(1190, 150), (1190, 600)], "pw", False)
    for k, tr in enumerate(TRENES):
        col, row = k % 3, k // 3
        x, y = 1204 + col * 62, 140 + row * 64
        o += f"<rect x='{x}' y='{y}' width='58' height='20' rx='4' class='eq'/>"
        o += f"<path d='M{x+3} {y+16} h52' stroke='rgb(170,150,100)' stroke-width='4' stroke-opacity='.7'/>"
        o += t(x + 5, y + 13, f"F-{tr}", "s b", "start", " style='font-size:10px'")
        agua_q(sp, f"nt{tr}", "ntu", [f"FILTRO {l} TREN {tr}" for l in "ABC"], "0.0")
        sp.c(f"nt{tr}", "max", f"nt{tr}", 25)
        alarms_q.append(f"nt{tr}")
        dk = f"rc{tr}"
        sp.m(dk, f'CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = "TREN {tr}" )',
             lambda c, tt=tr: (lambda d: None if d.empty else float(((d["ΔP antes [psi]"] - d["ΔP después [psi]"]) / (d["ΔP antes [psi]"] - 3)).mean()))(
                 c["rt"][(c["rt"]["Tren"] == f"TREN {tt}") & c["rt"]["ΔP antes [psi]"].notna() & c["rt"]["ΔP después [psi]"].notna() & (c["rt"]["ΔP antes [psi]"] > 3)]), "0%")
        sp.c(dk, "min", dk, 0.85, 0.75)
        alarms_q.append(dk)
        o += f"<circle cx='{x+50}' cy='{y+9}' r='4' class='f{{{{c:{dk}}}}}'/>"
        o += t(x, y + 36, "NTU <tspan class='b t{{c:nt%d}}'>{{v:nt%d}}</tspan>" % (tr, tr), "s d")
        o += t(x, y + 54, "ΔP <tspan class='b t{{c:rc%d}}'>{{v:rc%d}}</tspan>" % (tr, tr), "s d")
    o += t(1206, 600, "● rec. ΔP: verde ≥ 85 · ámbar 75–85 · rojo &lt; 75", "s d", "start", " style='font-size:10px'")
    o += pipe([(1394, 330), (1420, 330)], "pw")

    # --- Piscinas
    o += t(1436, 112, "PISCINAS", "h")
    o += pipe([(1420, 330), (1420, 480)], "pw", False)
    pools = [("PISCINA 0002", "Vertimiento", 150), ("PISCINA 0004", "Vertimiento", 300), ("PISCINA 0005", "Inyección", 450)]
    for pk, (pn, tipo, y) in enumerate(pools):
        x = 1436
        if pn != "PISCINA 0005":   # 0002 y 0004 inhabilitadas
            o += f"<path d='M{x} {y} L{x+150} {y} L{x+138} {y+56} L{x+12} {y+56}Z' fill='rgb(236,237,238)' stroke='rgb(167,169,172)' stroke-dasharray='5 4'/>"
            o += t(x + 75, y + 24, pn, "s b d", "middle") + t(x + 75, y + 44, "FUERA DE SERVICIO", "s d", "middle", " style='font-size:10px'")
            continue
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
            sp.c(b + "ow", "max", b + "ow", 5); sp.c(b + "ss", "max", b + "ss", 5)
            third = (b + "nt", "NTU", "")
        alarms_q += [b + "ow", b + "ss", third[0]]
        for j, (k, lab) in enumerate([(b + "ow", "G&amp;A"), (b + "ss", "SST"), (third[0], third[1])]):
            xx = x + j * 52
            o += f"<rect x='{xx}' y='{y+62}' width='48' height='34' rx='4' fill='rgb(26,32,41)' class='s{{{{c:{k}}}}}' stroke-width='2'/>"
            o += t(xx + 24, y + 75, lab, "s d", "middle", " style='font-size:9px'") + t(xx + 24, y + 91, f"{{{{v:{k}}}}}", "m b", "middle")
    o += pipe([(1511, 546), (1511, 590), (1560, 590)], "pw")
    o += f"<path d='M1560 580 L1584 590 L1560 600Z' fill='rgb(40,122,192)'/>"
    o += t(1500, 612, "Flowserve vert. → PAD DE INYECCIÓN", "s b", "end")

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
    sp.n("bda", "logbar", "dp_a", 1, 20, 280); sp.n("bdd", "logbar", "dp_d", 1, 20, 280)
    o += f"<rect x='814' y='760' width='280' height='16' rx='3' fill='rgb(40,48,60)'/><rect x='814' y='760' width='{{{{n:bda}}}}' height='16' rx='3' fill='rgb(242,182,46)'/>"
    o += f"<rect x='814' y='782' width='280' height='16' rx='3' fill='rgb(40,48,60)'/><rect x='814' y='782' width='{{{{n:bdd}}}}' height='16' rx='3' fill='rgb(46,164,94)'/>"
    o += t(1100, 773, "antes", "s d") + t(1100, 795, "después", "s d")
    o += "<rect x='1168' y='726' width='34' height='70' fill='rgb(30,40,200)' stroke='rgb(140,150,240)'/><path d='M1168 796 L1185 820 L1202 796Z' fill='rgb(30,40,200)'/>"
    o += t(1185, 840, "Decantador", "s d", "middle", " style='font-size:10px'")
    o += t(814, 830, "Setpoint {{v:dp_sp}} psi · lecho limpio 3 psi", "s d") + t(814, 846, "Agua de retrolavado → decantador → piscina de retrolavado", "s d")

    sp.n("al_p", "count", pumps); sp.n("al_q", "count", alarms_q)
    o += f"<rect x='1240' y='640' width='344' height='230' rx='6' class='pn'/>" + t(1254, 662, "RESUMEN DE ALARMAS", "h")
    o += t(1254, 700, "{{n:al_p}}", "l b talm") + t(1290, 699, f"Bombas fuera de ±10 % (de {len(pumps)})", "s d")
    o += t(1254, 734, "{{n:al_q}}", "l b talm") + t(1290, 733, "Puntos de calidad en atención/alarma", "s d")
    o += t(1254, 768, "{{v:ret_n}}", "l b") + t(1290, 767, "Retrolavados en el periodo", "s d")
    o += t(1254, 800, "Ref. proceso (propuesta): FWKO O/W ≤ 400 · skim ≤ 150", "s d")
    o += t(1254, 816, "trenes ≤ 30 ppm · filtros ≤ 25 NTU", "s d")
    o += t(1254, 840, "Vert.: G&amp;A ≤ 1 · SST ≤ 5 · pH 6–9", "s d") + t(1254, 856, "Iny.: G&amp;A ≤ 5 · SST ≤ 5 · NTU ≤ 50", "s d")
    o += legend(24, 892)
    # zonas clicables / resaltado del equipo elegido
    sp.rf = ["Dim_Muestras_Agua[Equipo muestra]", "Tanque[Tanque]", "Dim_Sistemas_Agua[Sistema]"]
    EQ = "Dim_Muestras_Agua[Equipo muestra]"
    H = ""
    for i, y in enumerate(ys, 1):
        H += hot(sp, f"FWKO {i}", [(EQ, [f"FWKO {i}"]), ("Dim_Sistemas_Agua[Sistema]", [f"ENTRADA FWKO {i} (RI)", f"SALIDA FWKO {i} (RI)"])], 36, y - 42, 352, 80)
    for k in range(1, 5):
        H += hot(sp, f"SKIM {k}", [(EQ, [f"SKIM {k}"]), ("Tanque[Tanque]", [f"SKIM {k}"])], 425 + (k - 1) * 78 - 6, 222, 74, 206)
    for k, tr in enumerate(TRENES):
        x, y = 846 + (k % 4) * 77, 142 + (k // 4) * 80
        H += hot(sp, f"TREN {tr}", [(EQ, [f"TREN {tr}"]), ("Dim_Sistemas_Agua[Sistema]", [f"TREN {tr} ({a})" for a in ("CO", "FL", "CL")])], x - 2, y - 2, 78, 78)
    for k, tr in enumerate(TRENES):
        x, y = 1204 + (k % 3) * 62, 140 + (k // 3) * 64
        H += hot(sp, f"FILTROS TREN {tr}", [(EQ, [f"FILTRO {l} TREN {tr}" for l in "ABC"])], x - 2, y - 2, 62, 62)
    for pn, tipo, y in pools:
        H += hot(sp, f"{pn} · {tipo}", [(EQ, [pn])], 1430, y - 6, 162, 108)
    o += H
    o += "</svg>"
    # 'rem' no se usa en plantilla
    return sp, o
