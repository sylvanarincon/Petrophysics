"""Maqueta (PNG/SVG) de las 5 secciones con datos reales de la fase Prueba, usando las posiciones del .pbix."""
import sys, json, zipfile, math
import pandas as pd
sys.path.insert(0, __import__("os").path.dirname(__file__))
import sections

D, PBIX, OUT = sys.argv[1:4]
L = lambda n: pd.read_csv(f"{D}/{n}.csv")
d0, d1 = "2026-10-01", "2026-11-18"
f = lambda df: df[(df["Fecha"] >= d0) & (df["Fecha"] <= d1)]
hp, hpa, reb, cc, ca, pa, pc, rt = [f(L(n)) for n in ["Historico_PPM", "Historico_PPM_Agua", "Reboses", "Calidad_Crudo", "Calidad_Agua", "Produccion_Agua", "Produccion_Crudo", "Retrolavados"]]
rd, rda, dp, dpa, bod, boda, ds = L("Registro_Diario"), L("Registro_Diario_Agua"), L("Dim_Puntos"), L("Dim_Puntos_Agua"), L("Bodega_Diaria"), L("Bodega_Diaria_Agua"), L("Dim_Sistemas")
dsa = L("Dim_Sistemas_Agua")
PAL = sections.PAL
mean = lambda s: float(s.dropna().mean()) if len(s.dropna()) else None


def fmt(v, dec=1):
    if v is None or (isinstance(v, float) and math.isnan(v)): return "—"
    s = f"{v:,.{dec}f}".replace(",", "X").replace(".", ",").replace("X", ".")
    return s


def ppm(df):
    df = df[(df["Carga [BPD]"] > 0) & df["Consumo real [GPD]"].notna()]
    return df["Consumo real [GPD]"].sum() * 23810 / df["Carga [BPD]"].sum() if len(df) else None


def daily(df, col="Valor"):
    return df.groupby("Fecha")[col].sum().mean() if len(df) else None


def stock(rdx, dim, punto):
    x = rdx[(rdx["Punto"] == punto) & rdx["Nivel actual [cm]"].notna() & (rdx["Fecha"] <= d1)].sort_values("Fecha")
    if x.empty: return None, None
    g = x.iloc[-1]["Nivel actual [cm]"] * x.iloc[-1]["Factor gal/cm"]
    return g, g / dim.set_index("Punto").loc[punto, "Dosis programada [GPD]"]


# ------------------------------------------------------------------ primitivas SVG
def esc(t): return str(t).replace("&", "&amp;").replace("<", "&lt;")


def frame(x, y, w, h, title):
    s = f"<rect x='{x}' y='{y}' width='{w}' height='{h}' rx='8' fill='#1C222B' stroke='#2E3742'/>"
    if title: s += f"<text x='{x+14}' y='{y+26}' fill='#E6EBF1' font-size='16' font-weight='700'>{esc(title)}</text>"
    return s


def area(x, y, w, h, title, legend=None):
    top = y + (40 if title else 14) + (24 if legend else 0)
    s = ""
    if legend:
        lx = x + 14
        for c, lab in legend:
            s += f"<rect x='{lx}' y='{top-30}' width='12' height='12' fill='{c}'/><text x='{lx+18}' y='{top-20}' fill='#C9D2DC' font-size='13'>{esc(lab)}</text>"
            lx += 30 + 8 * len(lab)
    return s, (x + 56, top, w - 76, y + h - 34 - top)


def vbar(x, y, w, h, title, cats, series, log=False, colors=None, labels=True, legend=True):
    leg = [(colors[i] if colors else PAL[i], n) for i, (n, _) in enumerate(series)] if legend and len(series) > 1 else None
    s0, (ax, ay, aw, ah) = area(x, y, w, h, title, leg)
    s = frame(x, y, w, h, title) + s0
    vals = [v for _, vs in series for v in vs if v is not None and v > 0]
    if not vals: return s + f"<text x='{x+w/2}' y='{y+h/2}' fill='#9AA6B4' text-anchor='middle'>(sin datos)</text>"
    hi = max(vals) * 1.15
    lo = min(vals) / 2 if log else 0
    sc = (lambda v: (math.log10(v) - math.log10(lo)) / (math.log10(hi) - math.log10(lo))) if log else (lambda v: v / hi)
    s += f"<line x1='{ax}' x2='{ax+aw}' y1='{ay+ah}' y2='{ay+ah}' stroke='#3A4452'/>"
    n, k = len(cats), len(series)
    gw = aw / n; bw = gw * 0.75 / k
    for i, c in enumerate(cats):
        for j, (_, vs) in enumerate(series):
            v = vs[i]
            if v is None or v <= 0: continue
            bh = max(1, ah * sc(v))
            bx = ax + i * gw + gw * 0.125 + j * bw
            col = colors[j] if colors and isinstance(colors[0], str) and len(colors) == k else (colors(v) if callable(colors) else PAL[j % len(PAL)])
            s += f"<rect x='{bx:.1f}' y='{ay+ah-bh:.1f}' width='{bw*0.92:.1f}' height='{bh:.1f}' fill='{col}'/>"
            if labels and n * k <= 24: s += f"<text x='{bx+bw/2:.1f}' y='{ay+ah-bh-5:.1f}' fill='#E6EBF1' font-size='12' text-anchor='middle'>{fmt(v, 1 if v < 100 else 0)}</text>"
        if n <= 30 and (n <= 12 or i % max(1, n // 12) == 0):
            s += f"<text x='{ax+i*gw+gw/2:.1f}' y='{ay+ah+18}' fill='#9AA6B4' font-size='12' text-anchor='middle'>{esc(str(c)[:16])}</text>"
    return s


def hbar(x, y, w, h, title, cats, series, colors=None, legend=True, lw=200, dec=1):
    leg = [(PAL[i], n) for i, (n, _) in enumerate(series)] if legend and len(series) > 1 else None
    s0, (ax, ay, aw, ah) = area(x, y, w, h, title, leg)
    ax += lw - 56; aw -= lw - 56
    s = frame(x, y, w, h, title) + s0
    vals = [v for _, vs in series for v in vs if v is not None]
    hi = max(vals) * 1.12 if vals else 1
    n, k = len(cats), len(series)
    gh = ah / n; bh = gh * 0.8 / k
    for i, c in enumerate(cats):
        s += f"<text x='{ax-8}' y='{ay+i*gh+gh/2+4:.1f}' fill='#C9D2DC' font-size='{11 if n > 20 else 12}' text-anchor='end'>{esc(str(c)[:30])}</text>"
        for j, (_, vs) in enumerate(series):
            v = vs[i]
            if v is None: continue
            bw = aw * min(v, hi) / hi
            col = colors(v) if callable(colors) else PAL[j % len(PAL)]
            by = ay + i * gh + gh * 0.1 + j * bh
            s += f"<rect x='{ax}' y='{by:.1f}' width='{bw:.1f}' height='{bh*0.9:.1f}' fill='{col}'/>"
            if gh > 11: s += f"<text x='{ax+bw+5:.1f}' y='{by+bh*0.7:.1f}' fill='#E6EBF1' font-size='11'>{fmt(v, dec)}</text>"
    return s


def lines(x, y, w, h, title, dates, series, refs=(), bars=None, y2=False):
    leg = [(PAL[i], n) for i, (n, _) in enumerate(series)] + ([("#4F9BD9", bars[0])] if bars else [])
    if bars: leg = [(PAL[0], bars[0])] + [(PAL[i + 1], n) for i, (n, _) in enumerate(series)]
    s0, (ax, ay, aw, ah) = area(x, y, w, h, title, leg)
    s = frame(x, y, w, h, title) + s0
    n = len(dates)
    if not n: return s
    if bars:
        bv = [v for v in bars[1] if v is not None]; bh_ = max(bv) * 1.15 if bv else 1
        for i, v in enumerate(bars[1]):
            if v is None: continue
            hh = ah * v / bh_
            s += f"<rect x='{ax+i*aw/n+1:.1f}' y='{ay+ah-hh:.1f}' width='{aw/n*0.75:.1f}' height='{hh:.1f}' fill='{PAL[0]}' fill-opacity='.8'/>"
    vals = [v for _, vs in series for v in vs if v is not None] + [r[0] for r in refs]
    hi = max(vals) * 1.15 if vals else 1
    for j, (_, vs) in enumerate(series):
        pts = [(ax + (i + .4) * aw / n, ay + ah - ah * v / hi) for i, v in enumerate(vs) if v is not None]
        col = PAL[(j + (1 if bars else 0)) % len(PAL)]
        if len(pts) > 1: s += "<polyline fill='none' stroke='" + col + "' stroke-width='3' points='" + " ".join(f"{a:.1f},{b:.1f}" for a, b in pts) + "'/>"
        for a, b in pts: s += f"<circle cx='{a:.1f}' cy='{b:.1f}' r='3' fill='{col}'/>"
    for v, lab in refs:
        yy = ay + ah - ah * v / hi
        s += f"<line x1='{ax}' x2='{ax+aw}' y1='{yy:.1f}' y2='{yy:.1f}' stroke='#E63C38' stroke-dasharray='8 5'/><text x='{ax+aw}' y='{yy-5:.1f}' fill='#E63C38' font-size='12' text-anchor='end'>{esc(lab)}</text>"
    for i in range(0, n, max(1, n // 8)):
        s += f"<text x='{ax+(i+.4)*aw/n:.1f}' y='{ay+ah+18}' fill='#9AA6B4' font-size='12' text-anchor='middle'>{dates[i][8:10]}/{dates[i][5:7]}</text>"
    s += f"<line x1='{ax}' x2='{ax+aw}' y1='{ay+ah}' y2='{ay+ah}' stroke='#3A4452'/>"
    return s


def gauge(x, y, w, h, title, v, target, mx, unit):
    s = frame(x, y, w, h, title)
    cx, cy, r = x + w / 2, y + h * 0.68, min(w * 0.38, h * 0.5)
    arc = lambda a0, a1, col, sw: f"<path d='M{cx+r*math.cos(math.pi*(1-a0)):.1f} {cy-r*math.sin(math.pi*(1-a0)):.1f} A{r} {r} 0 0 1 {cx+r*math.cos(math.pi*(1-a1)):.1f} {cy-r*math.sin(math.pi*(1-a1)):.1f}' stroke='{col}' stroke-width='{sw}' fill='none'/>"
    s += arc(0, 0.999, "#2E3742", 34)
    if v: s += arc(0, min(v / mx, 0.999), "#4F9BD9", 34)
    t = target / mx
    s += f"<line x1='{cx+(r-22)*math.cos(math.pi*(1-t)):.1f}' y1='{cy-(r-22)*math.sin(math.pi*(1-t)):.1f}' x2='{cx+(r+22)*math.cos(math.pi*(1-t)):.1f}' y2='{cy-(r+22)*math.sin(math.pi*(1-t)):.1f}' stroke='#E6EBF1' stroke-width='4'/>"
    s += f"<text x='{cx}' y='{cy-6}' fill='#E6EBF1' font-size='34' font-weight='700' text-anchor='middle'>{fmt(v, 2 if v and v < 10 else 1)}</text>"
    s += f"<text x='{cx}' y='{cy+22}' fill='#9AA6B4' font-size='14' text-anchor='middle'>{unit} · límite {fmt(target, 1)}</text>"
    return s


def card(x, y, w, h, label, v, dec=1, icon="●"):
    s = frame(x, y, w, h, "")
    s += f"<circle cx='{x+38}' cy='{y+h/2}' r='22' fill='none' stroke='#E0A458' stroke-width='3'/><text x='{x+38}' y='{y+h/2+7}' fill='#E0A458' font-size='20' text-anchor='middle'>{icon}</text>"
    s += f"<text x='{x+74}' y='{y+h/2+8}' fill='#E6EBF1' font-size='34' font-weight='700'>{fmt(v, dec)}</text>"
    s += f"<text x='{x+74}' y='{y+h/2+34}' fill='#9AA6B4' font-size='14'>{esc(label)}</text>"
    return s


def table(x, y, w, h, title, cols, rows, colorcol=None):
    s = frame(x, y, w, h, title)
    cw = (w - 28) / len(cols); ty = y + 44
    s += f"<rect x='{x+14}' y='{ty}' width='{w-28}' height='30' fill='#A4262C'/>"
    for i, c in enumerate(cols): s += f"<text x='{x+20+i*cw}' y='{ty+20}' fill='#fff' font-size='13' font-weight='700'>{esc(c)}</text>"
    for r, row in enumerate(rows[: int((h - 90) / 28)]):
        ry = ty + 32 + r * 28
        for i, v in enumerate(row):
            if colorcol is not None and i == colorcol[0]:
                s += f"<rect x='{x+14+i*cw}' y='{ry}' width='{cw-4}' height='25' fill='{colorcol[1](row)}'/>"
                s += f"<text x='{x+20+i*cw}' y='{ry+18}' fill='#14191F' font-size='13' font-weight='700'>{esc(v)}</text>"
            else:
                s += f"<text x='{x+20+i*cw}' y='{ry+18}' fill='#E6EBF1' font-size='13'>{esc(v)}</text>"
    return s


def header(pid, title, sub):
    s = f"<text x='20' y='48' fill='#E6EBF1' font-size='32' font-weight='700'>{esc(title)}</text><text x='20' y='80' fill='#9AA6B4' font-size='16'>{esc(sub)}</text>"
    for i, (t, target) in enumerate(sections.NAV):
        x = 20 + i * 166
        s += f"<rect x='{x}' y='100' width='158' height='40' rx='6' fill='{'#A4262C' if target == pid else '#1C222B'}' stroke='#2E3742'/><text x='{x+79}' y='126' fill='{'#FFFFFF' if target == pid else '#E6EBF1'}' font-size='14' font-weight='700' text-anchor='middle'>{t}</text>"
    for x, w, lab, val in [(1150, 470, "Fecha", "01/10/2026 – 18/11/2026"), (1640, 260, "Fase de la prueba", "Prueba")]:
        s += frame(x, 10, w, 82, "") + f"<text x='{x+14}' y='38' fill='#C9D2DC' font-size='14' font-weight='700'>{lab}</text><rect x='{x+14}' y='48' width='{w-28}' height='32' rx='4' fill='#14191F' stroke='#3A4452'/><text x='{x+24}' y='70' fill='#E6EBF1' font-size='14'>{val}</text>"
    return s


# ------------------------------------------------------------------ posiciones desde el .pbix
z = zipfile.ZipFile(PBIX)
POS = {}
for nm in z.namelist():
    if "/gx0" in nm and nm.endswith("visual.json"):
        j = json.loads(z.read(nm)); POS[(nm.split("/")[3], j["name"])] = j["position"]
pos = lambda pid, key: (lambda p: (p["x"], p["y"], p["width"], p["height"]))(POS[(pid, sections.vid(pid, key))])
cardpos = lambda pid, i: pos(pid, "card" + str(i))
dates = sorted(set(hp["Fecha"]) | set(reb["Fecha"]))
dates = [x for x in dates if x <= d1]
G = lambda v: "#E63C38" if v <= 2 else ("#F2B62E" if v <= 5 else "#2EA45E")
pages = {}

# 1 · CRUDO
pid = sections.SECTIONS[0][0]
rdpts = dp.loc[dp["Producto"].str.startswith("Rompedor"), "Punto"].tolist()
aepts = dp.loc[dp["Producto"].str.startswith("Antiesp"), "Punto"].tolist()
cvals = [(daily(pc[pc["Corriente"] == "Producción reportada"]), 0, "🛢"), (mean(cc["BSW"]), 2, "💧"),
         (ppm(hp[hp["Sistema"].str.startswith("ESCENARIO GLOBAL ROMPEDOR")]), 1, "⚗"),
         (daily(hp[hp["Sistema"].isin(rdpts)], "Consumo real [GPD]"), 1, "🧪"), (daily(hp[hp["Sistema"].isin(aepts)], "Consumo real [GPD]"), 1, "🧪"),
         (mean(cc["Tiempo puesta a punto [h]"]), 1, "⏱")]
labs = ["Producción · BOPD", "BSW fiscalizado · %", "Rompedor global · ppm", "Rompedor · GPD", "Antiespumante · GPD", "Puesta a punto · h"]
s = header(pid, "Deshidratación de crudo", "Producción, calidad del crudo fiscalizado y dosificación de rompedor y antiespumante")
for i, ((v, dec, ic), lab) in enumerate(zip(cvals, labs)): s += card(*cardpos(pid, i), lab, v, dec, ic)
s += gauge(*pos(pid, "gauge"), "BSW fiscalizado vs meta 0,5 %", mean(cc["BSW"]), 0.5, 1.0, "%")
tr = reb[reb["Grupo"] == "TRATADORES"].groupby("Fecha")["BSW"].mean(); fi = cc.groupby("Fecha")["BSW"].mean()
s += lines(*pos(pid, "bswdia"), "BSW diario: salida de tratadores y fiscalizado (%)", dates, [("Salida tratadores", [tr.get(d) for d in dates]), ("Fiscalizado", [fi.get(d) for d in dates])], refs=[(0.5, "Meta 0,5 %")])
et = [("FWKO", mean(reb.loc[reb["Grupo"] == "FWKO", "BSW"])), ("TK cabeza", mean(reb.loc[reb["Grupo"] == "TANQUES DE CABEZA", "BSW"])),
      ("Tratadores", mean(reb.loc[reb["Grupo"] == "TRATADORES", "BSW"])), ("Fiscalizado", mean(cc["BSW"]))]
s += vbar(*pos(pid, "etapas"), "Perfil de deshidratación por etapa · BSW % (escala log)", [a for a, _ in et], [("BSW", [b for _, b in et])], log=True, colors=[PAL[1]])
hd = [x for x in dates if x <= "2026-11-05"]
gl = hp[hp["Sistema"].str.startswith("ESCENARIO GLOBAL ROMPEDOR")].set_index("Fecha")
s += lines(*pos(pid, "combo"), "Rompedor consumido (GPD) y ppm global vs objetivo", hd,
           [("ppm real", [gl["PPM resultante"].get(d) for d in hd]), ("ppm objetivo", [gl["PPM objetivo"].get(d) for d in hd])],
           bars=("Rompedor GPD", [hp[(hp["Fecha"] == d) & hp["Sistema"].isin(rdpts)]["Consumo real [GPD]"].sum() for d in hd]))
pts = ds[ds["Tipo"] == "Punto"].sort_values("Orden sistema")["Sistema"].tolist()
s += hbar(*pos(pid, "ppmpunto"), "ppm real vs objetivo por punto de inyección", [p.replace("ENTRADA ", "").replace("TANQUE DE CABEZA", "TK CAB") for p in pts],
          [("ppm real", [ppm(hp[hp["Sistema"] == p]) for p in pts]), ("ppm objetivo", [mean(hp.loc[hp["Sistema"] == p, "PPM objetivo"]) for p in pts])], lw=220)
pages[pid] = s

# 2 · AGUA
pid = sections.SECTIONS[1][0]
prodsum = lambda pref: daily(hpa[hpa["Sistema"].str.contains(pref, regex=False) & (hpa["Tipo"] == "Punto")], "Consumo real [GPD]")
ow_fw = mean(ca.loc[ca["Grupo"] == "FWKO", "O/W [ppm]"]); ow_p5 = mean(ca.loc[ca["Punto de muestra"] == "PISCINA 0005", "O/W [ppm]"])
vals = [(daily(pa[pa["Corriente"].str.startswith("Agua FWKO")]), 0, "≈"), (daily(pa[pa["Corriente"] == "Agua total trenes"]), 0, "💧"),
        (100 * (1 - ow_p5 / ow_fw), 1, "⏬"), (prodsum("(RI)"), 1, "🧪"), (prodsum("(CO)"), 1, "⚗"), (prodsum("(FL)"), 1, "⚗"), (prodsum("(CL)"), 1, "⚗")]
labs = ["Agua FWKO · BWPD", "A flotación · BWPD", "Remoción O/W · %", "Rompedor inverso · GPD", "Coagulante · GPD", "Floculante · GPD", "Clarificador · GPD"]
s = header(pid, "Tratamiento de agua", "Caudales, remoción de aceite, cumplimiento en inyección y química por producto")
for i, ((v, dec, ic), lab) in enumerate(zip(vals, labs)): s += card(*cardpos(pid, i), lab, v, dec, ic)
iny = ca[ca["Tipo de agua"] == "Inyección"]
for i, (t, col, lim, mx) in enumerate([("Inyección · G&A (ppm)", "O/W [ppm]", 5, 10), ("Inyección · SST (ppm)", "TSS [ppm]", 15, 30), ("Inyección · turbidez (NTU)", "NTU", 50, 100)]):
    s += gauge(*pos(pid, "gauge" + str(i)), t, mean(iny[col]), lim, mx, "")
grp = ["ENTRADA FWKO", "FWKO", "SKIM TANKS", "ENTRADA TRENES", "TRENES DE FLOTACIÓN", "FILTROS", "PISCINAS"]
s += vbar(*pos(pid, "ow"), "Remoción de aceite por etapa · O/W ppm (escala log)", [g.title()[:14] for g in grp], [("O/W", [mean(ca.loc[ca["Grupo"] == g, "O/W [ppm]"]) for g in grp])], log=True)
dd = sorted(set(ca["Fecha"]))
q = lambda g, c: ca[ca["Grupo"] == g].groupby("Fecha")[c].mean()
a, b, c_ = q("FWKO", "O/W [ppm]"), q("TRENES DE FLOTACIÓN", "O/W [ppm]"), q("FILTROS", "NTU")
s += lines(*pos(pid, "calidad"), "Calidad diaria: O/W salida FWKO y trenes (ppm) y NTU de filtros", dd, [("O/W salida FWKO", [a.get(d) for d in dd]), ("O/W salida trenes", [b.get(d) for d in dd]), ("NTU filtros", [c_.get(d) for d in dd])])
pr = ["Rompedor Inverso", "Coagulante", "Floculante", "Clarificador"]
tag = {"Rompedor Inverso": "(RI)", "Coagulante": "(CO)", "Floculante": "(FL)", "Clarificador": "(CL)"}
s += vbar(*pos(pid, "quimica"), "Química real vs requerida por producto (GPD)", pr,
          [("Real", [prodsum(tag[p]) for p in pr]), ("Requerida", [daily(hpa[hpa["Sistema"].str.contains(tag[p], regex=False) & (hpa["Tipo"] == "Punto")], "Consumo requerido [GPD]") for p in pr])], colors=[PAL[1], PAL[2]])
pages[pid] = s

# 3 · RETROLAVADOS
pid = sections.SECTIONS[2][0]
ok = rt[rt["ΔP antes [psi]"] > 3]
rec = lambda d: float(((d["ΔP antes [psi]"] - d["ΔP después [psi]"]) / (d["ΔP antes [psi]"] - 3)).mean()) * 100 if len(d) else None
vals = [(len(rt), 0, "↺"), (rec(ok), 0, "✓"), (mean(rt["Horas desde anterior"]), 1, "⏱"), (mean(rt["ΔP recuperado [psi]"]), 1, "↘"),
        (mean(rt["Química remojo [gal]"]), 1, "⚗"), (mean(rt["Remojo [min]"]), 0, "⏱")]
labs = ["Retrolavados", "Recuperación ΔP · %", "Carrera entre retros · h", "ΔP recuperado · psi", "Química por retro · gal", "Remojo · min"]
s = header(pid, "Retrolavados de filtros", "Frecuencia, recuperación de presión diferencial y química de remojo por tren y filtro")
for i, ((v, dec, ic), lab) in enumerate(zip(vals, labs)): s += card(*cardpos(pid, i), lab, v, dec, ic)
rdd = sorted(set(rt["Fecha"]))
ga, gd = rt.groupby("Fecha")["ΔP antes [psi]"].mean(), rt.groupby("Fecha")["ΔP después [psi]"].mean()
s += lines(*pos(pid, "dp"), "ΔP promedio antes y después del retrolavado vs setpoint (psi)", rdd, [("ΔP antes", [ga.get(d) for d in rdd]), ("ΔP después", [gd.get(d) for d in rdd])], refs=[(15, "Setpoint 15 psi"), (3, "Lecho limpio 3 psi")])
cnt = rt.groupby("Fecha").size()
s += vbar(*pos(pid, "pordia"), "Retrolavados por día", [d[8:10] for d in rdd], [("N°", [cnt.get(d) for d in rdd])], labels=False)
fr = sorted(((rec(ok[ok["Filtro"] == fl]), fl) for fl in ok["Filtro"].unique()), key=lambda t: t[0])
s += hbar(*pos(pid, "recfiltro"), "Recuperación de ΔP por filtro (rojo < 75 %, verde ≥ 85 %)", [b for _, b in fr], [("Rec", [a for a, _ in fr])], colors=lambda v: "#E63C38" if v < 75 else ("#F2B62E" if v < 85 else "#2EA45E"), legend=False, lw=180, dec=0)
trs = sorted(rt["Tren"].unique())
s += vbar(*pos(pid, "dptren"), "ΔP antes vs después por tren (psi)", [t.replace("TREN ", "T") for t in trs], [("Antes", [mean(rt.loc[rt["Tren"] == t, "ΔP antes [psi]"]) for t in trs]), ("Después", [mean(rt.loc[rt["Tren"] == t, "ΔP después [psi]"]) for t in trs])], colors=[PAL[1], PAL[2]])
s += vbar(*pos(pid, "carrera"), "Carrera entre retrolavados (h) y química por retro (gal) por tren", [t.replace("TREN ", "T") for t in trs], [("Carrera h", [mean(rt.loc[rt["Tren"] == t, "Horas desde anterior"]) for t in trs])], legend=False)
s += vbar(*pos(pid, "quimretro"), "", [t.replace("TREN ", "T") for t in trs], [("Química gal", [mean(rt.loc[rt["Tren"] == t, "Química remojo [gal]"]) for t in trs])], colors=[PAL[4]], legend=False)
pages[pid] = s

# 4 · STOCK
pid = sections.SECTIONS[3][0]
sc = {p: stock(rd, dp, p) for p in dp["Punto"]}; sa = {p: stock(rda, dpa, p) for p in dpa["Punto"]}
lastb = lambda df, prod: (lambda x: float(x.sort_values("Fecha").iloc[-1]["Existencias bodega [gal]"]) if len(x) else None)(df[(df["Producto"] == prod) & (df["Fecha"] <= d1)])
pisoprod = lambda pref: sum(v[0] or 0 for p, v in sc.items() if p in dp.loc[dp["Producto"].str.startswith(pref), "Punto"].tolist())
vals = [(pisoprod("Rompedor"), 0, "▣"), (lastb(bod, "Rompedor EXP-EB-10079"), 0, "🛢"), (pisoprod("Antiesp"), 0, "▣"), (lastb(bod, "Antiespumante MC MX 7-4533"), 0, "🛢"),
        (min(v[1] for v in sc.values() if v[1]), 1, "📅"), (sum(1 for v in sc.values() if v[1] is not None and v[1] <= 5), 0, "⚠"), (sum(1 for v in sa.values() if v[1] is not None and v[1] <= 5), 0, "⚠")]
labs = ["Piso rompedor · gal", "Bodega rompedor · gal", "Piso antiespumante · gal", "Bodega antiespumante · gal", "Menor stock en piso · días", "Puntos en alerta · crudo", "Puntos en alerta · agua"]
s = header(pid, "Stock de inventarios de química", "Galones en piso y en bodega, y días de autonomía por punto de inyección")
for i, ((v, dec, ic), lab) in enumerate(zip(vals, labs)): s += card(*cardpos(pid, i), lab, v, dec, ic)
o = sorted(((v[1], p) for p, v in sc.items() if v[1] is not None))
s += hbar(*pos(pid, "diascrudo"), "Días de stock en piso · crudo (rojo ≤ 2 d, ámbar ≤ 5 d)", [p for _, p in o], [("Días", [a for a, _ in o])], colors=G, legend=False, lw=250)
o = sorted(((v[1], p) for p, v in sa.items() if v[1] is not None))
s += hbar(*pos(pid, "diasagua"), "Días de stock en piso · agua", [p for _, p in o], [("Días", [min(a, 999) for a, _ in o])], colors=G, legend=False, lw=200)
s += vbar(*pos(pid, "bodcrudo"), "Bodega · crudo (gal)", ["Rompedor", "Antiespumante"], [("gal", [lastb(bod, "Rompedor EXP-EB-10079"), lastb(bod, "Antiespumante MC MX 7-4533")])], colors=[PAL[2]], legend=False)
ap = ["Rompedor Inverso MC MX 7-6148", "Coagulante MC MX 7-4295", "Floculante MC MX 7-4240", "Clarificador MC MX 7-3882"]
s += vbar(*pos(pid, "bodagua"), "Bodega · agua (gal)", [a.split(" MC")[0] for a in ap], [("gal", [lastb(boda, a) for a in ap])], colors=[PAL[4]], legend=False)
ev = rd[(rd["Fecha"] >= d0) & (rd["Fecha"] <= d1)].copy(); ev["gal"] = ev["Nivel actual [cm]"] * ev["Factor gal/cm"]
ed = sorted(ev["Fecha"].unique()); gp = ev.groupby(["Fecha", "Producto"])["gal"].sum()
s += lines(*pos(pid, "evol"), "Evolución del inventario en piso por producto · crudo (gal)", ed, [(pr_.split(" ")[0], [gp.get((d, pr_)) for d in ed]) for pr_ in ["Rompedor EXP-EB-10079", "Antiespumante MC MX 7-4533"]])
pages[pid] = s

# 5 · TANQUEOS
pid = sections.SECTIONS[4][0]
r1, r2 = rd[(rd["Fecha"] >= d0) & (rd["Fecha"] <= d1)], rda[(rda["Fecha"] >= d0) & (rda["Fecha"] <= d1)]
vals = [(r1["Tanqueo [gal]"].sum(), 0, "⛽"), (r2["Tanqueo [gal]"].sum(), 0, "⛽"), (r1.loc[r1["Fecha"] >= "2026-11-01", "Tanqueo [gal]"].sum(), 0, "📅"),
        (r2.loc[r2["Fecha"] >= "2026-11-01", "Tanqueo [gal]"].sum(), 0, "📅"), vals_st := (sum(1 for v in sc.values() if v[1] is not None and v[1] <= 5), 0, "⚠"),
        (sum(1 for v in sa.values() if v[1] is not None and v[1] <= 5), 0, "⚠")]
labs = ["Tanqueado crudo · gal", "Tanqueado agua · gal", "Tanqueado del mes · crudo", "Tanqueado del mes · agua", "Por tanquear · crudo", "Por tanquear · agua"]
s = header(pid, "Tanqueos de puntos de aplicación", "Galones tanqueados por semana y programa de tanqueo por punto (crudo y agua)")
for i, ((v, dec, ic), lab) in enumerate(zip(vals, labs)): s += card(*cardpos(pid, i), lab, v, dec, ic)
for key, df, prods, title in [("semcrudo", r1, ["Rompedor EXP-EB-10079", "Antiespumante MC MX 7-4533"], "Galones tanqueados por semana · crudo"),
                              ("semagua", r2, ap, "Galones tanqueados por semana · agua")]:
    df = df.copy(); df["sem"] = pd.to_datetime(df["Fecha"]).dt.to_period("W-SUN").dt.start_time.dt.strftime("%d/%m")
    wk = sorted(df["sem"].unique(), key=lambda x: (x[3:], x[:2]))
    g = df.groupby(["sem", "Producto"])["Tanqueo [gal]"].sum()
    s += vbar(*pos(pid, key), title, wk, [(p.split(" ")[0] + (" " + p.split(" ")[1] if p.startswith("Rompedor I") else ""), [g.get((w, p)) or None for w in wk]) for p in prods])
for key, st, dim, title in [("progcrudo", sc, dp, "Programa de tanqueo · crudo (ordenado por días de stock)"), ("progagua", sa, dpa, "Programa de tanqueo · agua (ordenado por días de stock)")]:
    rows = []
    for p, (g, dd_) in sorted(st.items(), key=lambda kv: kv[1][1] if kv[1][1] is not None else 1e9):
        if dd_ is None: continue
        est = "Crítico - Tanquear" if dd_ <= 2 else ("Bajo - Programar" if dd_ <= 5 else "OK")
        prox = (pd.Timestamp(d1) + pd.Timedelta(days=max(0, int(dd_) - 2))).strftime("%a %d/%m")
        rows.append([p[:26], fmt(g, 0), fmt(dd_, 0), est, prox])
    s += table(*pos(pid, key), title, ["Punto", "Piso gal", "Días stock", "Alerta piso", "Próximo tanqueo"], rows,
               colorcol=(3, lambda r: "#F6D5D2" if r[3].startswith("Crít") else ("#FCEFC7" if r[3].startswith("Bajo") else "#D7EFDA")))
pages[pid] = s


# 6 · PERFILES Y MAPA DE CALOR
pid = sections.SECTIONS[5][0]
pcr_ = f(L("tPerfilCrudo")); itq_ = f(L("tInterfasesTanques")); isk_ = f(L("tInterfasesSkim")); psk_ = f(L("tPerfilSkim")); dren_ = f(L("tDrenajes"))
tks = ["TK CABEZA 1", "TK-103", "TK-203", "TK-303"]
nv = lambda tk, n: mean(pcr_.loc[(pcr_["Tanque"] == tk) & (pcr_["Nivel muestreo"] == n), "BSW (%)"])
vals = [(mean(pcr_.loc[pcr_["Nivel muestreo"] == "Tope", "BSW (%)"]), 2, "💧"), (mean(pcr_.loc[pcr_["Nivel muestreo"] == "Medio", "BSW (%)"]), 2, "💧"),
        (mean(pcr_.loc[pcr_["Nivel muestreo"] == "Fondo", "BSW (%)"]), 2, "💧"), (mean(itq_["Colchón de agua (ft)"]), 2, "≈"),
        (mean(itq_["Espesor emulsión (in)"]), 1, "⏬"), (mean(isk_["Nata total (in)"]), 1, "▣"), (None, 1, "⏱")]
labs = ["BSW tope · %", "BSW medio · %", "BSW fondo · %", "Colchón de agua · ft", "Emulsión en tanque · in", "Nata en skim · in", "Residencia skim · h"]
s = header(pid, "Perfiles de tanques y mapa de calor de BSW", "Interfases, BSW tope/medio/fondo, drenajes, perfil de los skim y BSW por punto del tren")
for i, ((v, dec, ic), lab) in enumerate(zip(vals, labs)): s += card(*cardpos(pid, i), lab, v, dec, ic)
s += vbar(*pos(pid, "bswnivel"), "BSW por nivel de muestreo (%) · TK cabeza 1 y almacenamiento", tks,
          [(n, [nv(tk, n) for tk in tks]) for n in ["Tope", "Medio", "Fondo"]], colors=[PAL[1], PAL[2], PAL[0]])
for tk in tks:
    x, y, w, h = pos(pid, "svg" + tk)
    s += frame(x, y, w, h, tk + " · interfases")
    r = itq_[itq_["Tanque"] == tk]
    H = 32.7 if "CABEZA" in tk else 38.1
    bx, by, bw, bh = x + 70, y + 70, 160, 250
    s += f"<path d='M{bx} {by+12} L{bx+40} {by-4} L{bx+bw-40} {by-4} L{bx+bw} {by+12}Z' fill='#E6E6E6' stroke='#6D6E71'/>"
    s += f"<rect x='{bx}' y='{by+12}' width='{bw}' height='{bh}' fill='#F4F4F4' stroke='#6D6E71'/>"
    if len(r):
        wv, ev, ov = mean(r["Colchón de agua (ft)"]), mean(r["Espesor emulsión (ft)"]), mean(r["Columna de crudo (ft)"])
        yb = by + 12 + bh
        for val, col, mn in [(wv, "#2868B4", 3), (ev, "#C4964A", 4), (ov, "#784E24", 0)]:
            hh = max(mn, bh * val / H); yb -= hh
            s += f"<rect x='{bx+1}' y='{yb:.1f}' width='{bw-2}' height='{hh:.1f}' fill='{col}'/>"
        s += f"<text x='{bx+bw/2}' y='{by+bh-34}' fill='#fff' font-size='13' font-weight='700' text-anchor='middle'>Nivel {fmt(mean(r['Nivel total (ft)']),1)} ft</text>"
        s += f"<text x='{bx+bw/2}' y='{by+bh-16}' fill='#FFE7B0' font-size='12' text-anchor='middle'>Emul. {fmt(mean(r['Espesor emulsión (in)']),0)} in · Agua {fmt(wv,1)} ft</text>"
    for j, n in enumerate(["Tope", "Medio", "Fondo"]):
        yy = by + 40 + j * 90
        s += f"<circle cx='{bx+bw+14}' cy='{yy}' r='6' fill='#fff' stroke='#231F20'/><text x='{bx+bw+26}' y='{yy+5}' fill='#231F20' font-size='13' font-weight='700'>{n[0]} {fmt(nv(tk, n), 2)} %</text>"
eqs = sorted(reb["Equipo"].unique(), key=lambda e: (0 if "FWKO" in e else 1 if "CABEZA" in e else 2, e))
dd_ = sorted(set(reb["Fecha"]))[-24:]
x, y, w, h = pos(pid, "heatmap"); s += frame(x, y, w, h, "Mapa de calor del BSW por punto y día (%) · verde ≤ 1, ámbar 6, rojo ≥ 25")
cw_ = (w - 190) / len(dd_); ch_ = (h - 70) / len(eqs)
def hc(v):
    if v is None or v != v: return "#F4F4F4"
    import math as _m
    t_ = max(0, min(1, (_m.log10(max(v, 1)) - 0) / _m.log10(25)))
    return "#2E8540" if t_ < 0.35 else ("#F2A900" if t_ < 0.75 else "#CC0000")
gb = reb.groupby(["Equipo", "Fecha"])["BSW"].mean()
for i_, e in enumerate(eqs):
    s += f"<text x='{x+176}' y='{y+58+i_*ch_+ch_/2:.1f}' fill='#231F20' font-size='11' text-anchor='end'>{e.replace('REBOSE ','')}</text>"
    for j_, dte in enumerate(dd_):
        v = gb.get((e, dte))
        s += f"<rect x='{x+182+j_*cw_:.1f}' y='{y+46+i_*ch_:.1f}' width='{cw_-1:.1f}' height='{ch_-1:.1f}' fill='{hc(v)}'/>"
        if v is not None and cw_ > 34: s += f"<text x='{x+182+j_*cw_+cw_/2:.1f}' y='{y+46+i_*ch_+ch_/2+4:.1f}' fill='#fff' font-size='9' text-anchor='middle'>{fmt(v,1)}</text>"
for j_, dte in enumerate(dd_):
    if j_ % 3 == 0: s += f"<text x='{x+182+j_*cw_+cw_/2:.1f}' y='{y+h-8}' fill='#6D6E71' font-size='10' text-anchor='middle'>{dte[8:10]}/{dte[5:7]}</text>"
dr = dren_.groupby("Fecha")["Agua drenada (bbl)"].sum().cumsum(); cd = itq_.groupby("Fecha")["Colchón de agua (ft)"].mean(); ddd = sorted(set(dr.index) | set(cd.index))
s += lines(*pos(pid, "colchon"), "Colchón de agua (ft) y agua drenada acumulada (bbl)", ddd, [("Colchón ft ×1000", [cd.get(d_) * 1000 if cd.get(d_) is not None else None for d_ in ddd])],
           bars=("Drenada acumulada bbl", [dr.get(d_) for d_ in ddd]))
sk = ["SKIM 1", "SKIM 2", "SKIM 3", "SKIM 4"]
s += hbar(*pos(pid, "skim"), "Perfil vertical de O/W en skim tanks por nivel (ppm)", ["Tope", "Medio", "Fondo"],
          [(k_, [mean(psk_.loc[(psk_["Skim"] == k_) & (psk_["Nivel muestreo"] == n), "O/W (ppm)"]) for n in ["Tope", "Medio", "Fondo"]]) for k_ in sk], lw=110, dec=0)
pages[pid] = s

for pid, body in pages.items():
    LIGHT = {"#14191F": "#F4F4F4", "#1C222B": "#FFFFFF", "#2E3742": "#D1D3D4", "#E6EBF1": "#231F20", "#9AA6B4": "#6D6E71", "#C9D2DC": "#3C3C3C",
             "#3A4452": "#D1D3D4", "#A4262C": "#CC0000", "#E0A458": "#CC0000", "#E63C38": "#CC0000", "#F2B62E": "#F2A900", "#2EA45E": "#2E8540",
             "#4F9BD9": "#CC0000", "#E07A5F": "#F2A900", "#B39DDB": "#4A90C2", "#6FC3C8": "#A7A9AC"}
    import re as _re
    body = _re.sub(r"#[0-9A-Fa-f]{6}", lambda mm: LIGHT.get(mm.group(0).upper(), mm.group(0)), body)
    body = body.replace("fill='#231F20' font-size='14' font-weight='700' text-anchor='middle'>", "fill='#231F20' font-size='14' font-weight='700' text-anchor='middle'>")
    open(f"{OUT}/maqueta_{pid}.svg", "w").write(f"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 1920 1080' width='1920' height='1080' font-family='Segoe UI,Arial,sans-serif'><rect width='1920' height='1080' fill='#F4F4F4'/>{body}</svg>")
print("ok", list(pages))
