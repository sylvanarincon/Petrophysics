from core import Spec
from screens import (hot, svg_open, header, kpi, tag, t, pipe, cpump, wemco, legend, pipelegend, mean, daily_avg, agua_q)


def _rec(d):
    d = d[d["ΔP antes [psi]"].notna() & d["ΔP después [psi]"].notna() & (d["ΔP antes [psi]"] > 3)]
    return None if d.empty else float(((d["ΔP antes [psi]"] - d["ΔP después [psi]"]) / (d["ΔP antes [psi]"] - 3)).mean())


def vbars(x, y, w, h, title, items, hi, px, unit):
    """items: [(label, valkey, numkey, clskey|None)] barras verticales lineales."""
    s = f"<rect x='{x}' y='{y}' width='{w}' height='{h}' rx='6' class='pn'/>" + t(x + 14, y + 22, title, "h")
    base = y + h - 24
    bw = (w - 40) / len(items)
    s += f"<line x1='{x+14}' x2='{x+w-14}' y1='{base}' y2='{base}' stroke='rgb(52,62,76)'/>"
    for i, (lab, vk, nk, ck) in enumerate(items):
        cx = x + 20 + i * bw + bw / 2
        fill = f"class='f{{{{c:{ck}}}}}'" if ck else "fill='rgb(70,130,190)'"
        s += f"<g transform='translate({cx-bw*0.3:.0f},{base}) scale(1,-1)'><rect width='{bw*0.6:.0f}' height='{{{{n:{nk}}}}}' rx='2' {fill}/></g>"
        s += t(cx, base + 15, lab, "s d", "middle", " style='font-size:10px'")
        s += f"<text x='{cx:.0f}' y='{base-5}' class='s b' text-anchor='middle' transform='translate(0,-{{{{n:{nk}}}}})'>{{{{v:{vk}}}}}</text>"
    return s


# ================================================================== RETROLAVADOS
def retro():
    sp = Spec()
    rt = lambda c: c["rt"]
    sp.m("ret_n", "[N° retrolavados]", lambda c: len(c["rt"]), "0")
    sp.m("ret_rec", "[Recuperación ΔP %]", lambda c: _rec(c["rt"]), "0%")
    sp.c("ret_rec", "min", "ret_rec", 0.85, 0.75)
    sp.m("carr", "[Carrera entre retrolavados h]", lambda c: mean(c["rt"]["Horas desde anterior"]), "0.0")
    sp.m("qpr", "[Química por retrolavado gal]", lambda c: mean(c["rt"]["Química remojo [gal]"]), "0.0")
    sp.m("remo", "[Remojo promedio min]", lambda c: mean(c["rt"]["Remojo [min]"]), "0")
    sp.m("qtot", "[Química remojo gal]", lambda c: float(c["rt"]["Química remojo [gal]"].sum()) if len(c["rt"]) else None, "#,0")
    sp.m("dpg", "[ΔP recuperado por galón]", lambda c: (lambda q: float(c["rt"]["ΔP recuperado [psi]"].sum()) / q if q else None)(c["rt"]["Química remojo [gal]"].sum()), "0.00")
    sp.m("frt", "[Filtros retrolavados]", lambda c: c["rt"]["Filtro"].nunique() if len(c["rt"]) else None, "0")
    sp.m("dp_sp", "[Setpoint retrolavado psi]", lambda c: 15.0, "0")
    sp.m("dp_a", "[ΔP antes promedio psi]", lambda c: mean(c["rt"]["ΔP antes [psi]"]), "0.0")
    sp.m("dp_d", "[ΔP después promedio psi]", lambda c: mean(c["rt"]["ΔP después [psi]"]), "0.0")

    o = svg_open()
    o += header("RETROLAVADOS DE FILTROS", "Prueba de campo Rubiales · filtros A/B/C trenes 14–21 · química de remojo")
    kx = 560
    o += kpi(kx, 14, 196, "RETROLAVADOS", "ret_n", "eventos")
    o += kpi(kx + 206, 14, 196, "RECUPERACIÓN ΔP", "ret_rec", "", "ret_rec")
    o += kpi(kx + 412, 14, 196, "CARRERA ENTRE RETROS", "carr", "h")
    o += kpi(kx + 618, 14, 196, "QUÍMICA POR RETRO", "qpr", "gal")
    o += kpi(kx + 824, 14, 196, "REMOJO PROMEDIO", "remo", "min")

    # --- Circuito (franja superior), según esquema Tratamiento agua CPF2
    o += f"<rect x='20' y='100' width='1560' height='120' rx='6' class='pn'/>" + t(34, 120, "CIRCUITO DE FILTRACIÓN Y RETROLAVADO", "h")
    o += pipe([(150, 170), (560, 170)], "pg")
    o += wemco(40, 145, 110, 48, "WEMCO 400-PK-0101")
    o += cpump(250, 170, "Griswold")
    o += pipe([(560, 170), (900, 170)], "pw")
    o += f"<rect x='480' y='138' width='80' height='64' rx='6' fill='rgb(30,40,200)' stroke='rgb(140,150,240)' stroke-width='1.5'/>" + t(520, 175, "FILTROS", "s b", "middle")
    o += f"<rect x='900' y='150' width='140' height='40' fill='rgb(40,44,52)' stroke='rgb(120,134,152)'/>" + t(970, 175, "PISCINA INYECCIÓN", "s b", "middle")
    o += t(370, 140, "Agua flotada", "s d", "middle")
    # química de remojo y retrolavado
    o += f"<rect x='380' y='178' width='26' height='26' rx='2' fill='rgb(140,90,220)' stroke='rgb(200,170,250)'/>" + t(393, 214, "Química remojo", "s d", "middle", " style='font-size:10px'")
    o += f"<path d='M406 191 H480' stroke='rgb(200,170,250)' stroke-width='2' stroke-dasharray='4 3'/>"
    o += pipe([(560, 190), (640, 190), (640, 205), (1130, 205)], "pg")
    o += f"<rect x='1130' y='130' width='30' height='70' fill='rgb(30,40,200)' stroke='rgb(140,150,240)'/><path d='M1130 200 L1145 214 L1160 200Z' fill='rgb(30,40,200)'/>" + t(1122, 150, "Decantador", "s d", "end")
    o += pipe([(1160, 205), (1300, 205)], "pg")
    o += f"<rect x='1300' y='170' width='120' height='40' fill='rgb(40,44,52)' stroke='rgb(120,134,152)'/>" + t(1360, 194, "PISCINA RETROLAV.", "s b", "middle")
    o += pipe([(1420, 190), (1560, 190)], "pg")
    o += t(1490, 178, "Moyno → sumidero", "s d", "middle", " style='font-size:10px'")
    o += t(700, 198, "agua de retrolavado", "s d", "start", " style='font-size:10px'")
    o += t(1566, 120, "Setpoint de retrolavado {{v:dp_sp}} psi · lecho limpio 3 psi", "s d", "end")

    # --- Matriz de filtros 8 trenes × A/B/C
    o += t(20, 248, "FILTROS · ΔP ANTES (ÁMBAR) Y DESPUÉS (VERDE) DEL RETROLAVADO · BORDE = RECUPERACIÓN DE ΔP", "h")
    gh = 100  # alto del medidor
    filt_cls = []
    for i, tr in enumerate(range(14, 22)):
        x0 = 20 + i * 195
        o += f"<rect x='{x0}' y='260' width='188' height='370' rx='6' class='pn'/>"
        o += t(x0 + 12, 282, f"TREN {tr}", "m b")
        sp.m(f"n{tr}", f'CALCULATE ( [N° retrolavados], Retrolavados[Tren] = "TREN {tr}" )',
             lambda c, tt=tr: int((c["rt"]["Tren"] == f"TREN {tt}").sum()), "0")
        o += t(x0 + 176, 282, "{{v:n%d}} retros" % tr, "s d", "end")
        for j, L in enumerate("ABC"):
            fx = x0 + 12 + j * 60
            fid = f"{L}{tr}"
            fil = f"FILTRO {L} TREN {tr}"
            sel = lambda c, f=fil: c["rt"][c["rt"]["Filtro"] == f]
            sp.m(f"r{fid}", f'CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = "{fil}" )', lambda c, s=sel: _rec(s(c)), "0%")
            sp.c(f"r{fid}", "min", f"r{fid}", 0.85, 0.75)
            filt_cls.append(f"r{fid}")
            sp.m(f"a{fid}", f'CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = "{fil}" )', lambda c, s=sel: mean(s(c)["ΔP antes [psi]"]), "0.0")
            sp.m(f"d{fid}", f'CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = "{fil}" )', lambda c, s=sel: mean(s(c)["ΔP después [psi]"]), "0.0")
            sp.m(f"k{fid}", f'CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = "{fil}" )', lambda c, s=sel: len(s(c)), "0")
            agua_q(sp, f"t{fid}", "ntu", [fil], "0")
            sp.c(f"t{fid}", "max", f"t{fid}", 25)
            sp.n(f"ha{fid}", "linbar", f"a{fid}", 20, gh)
            sp.n(f"hd{fid}", "linbar", f"d{fid}", 20, gh)
            # vaso del filtro
            y0 = 296
            o += f"<rect x='{fx}' y='{y0}' width='48' height='{gh+40}' rx='8' fill='rgb(26,40,110)' class='s{{{{c:r{fid}}}}}' stroke-width='3'/>"
            o += t(fx + 24, y0 + 15, f"F-{L}", "s b", "middle")
            base = y0 + 22 + gh
            o += f"<rect x='{fx+10}' y='{y0+22}' width='28' height='{gh}' fill='rgb(18,24,40)'/>"
            o += f"<g transform='translate({fx+10},{base}) scale(1,-1)'><rect width='28' height='{{{{n:ha{fid}}}}}' fill='rgb(242,182,46)' fill-opacity='.85'/><rect x='7' width='14' height='{{{{n:hd{fid}}}}}' fill='rgb(46,164,94)'/></g>"
            ysp = base - gh * 15 / 20
            o += f"<line x1='{fx+6}' x2='{fx+42}' y1='{ysp:.0f}' y2='{ysp:.0f}' stroke='rgb(230,60,56)' stroke-dasharray='3 2'/>"
            ylc = base - gh * 3 / 20
            o += f"<line x1='{fx+6}' x2='{fx+42}' y1='{ylc:.0f}' y2='{ylc:.0f}' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/>"
            o += f"<rect x='{fx+8}' y='{y0+gh+40}' width='6' height='10' fill='rgb(26,40,110)'/><rect x='{fx+34}' y='{y0+gh+40}' width='6' height='10' fill='rgb(26,40,110)'/>"
            ty = y0 + gh + 66
            o += t(fx + 24, ty, "{{v:r%s}}" % fid, "m b t{{c:r%s}}" % fid, "middle")
            o += t(fx + 24, ty + 16, "{{v:a%s}}→{{v:d%s}}" % (fid, fid), "s", "middle", " style='font-size:10px'")
            o += t(fx + 24, ty + 31, "NTU <tspan class='t{{c:t%s}}'>{{v:t%s}}</tspan>" % (fid, fid), "s d", "middle", " style='font-size:10px'")
            o += t(fx + 24, ty + 46, "n = {{v:k%s}}" % fid, "s d", "middle", " style='font-size:10px'")
    o += t(20, 646, "Medidor: escala 0–20 psi · línea roja = setpoint · línea gris = lecho limpio · texto = recuperación de ΔP, ΔP antes→después (psi), NTU de salida y número de retrolavados", "s d")

    # --- Paneles inferiores
    car_items, q_items = [], []
    for tr in range(14, 22):
        sp.m(f"c{tr}", f'CALCULATE ( [Carrera entre retrolavados h], Retrolavados[Tren] = "TREN {tr}" )',
             lambda c, tt=tr: mean(c["rt"].loc[c["rt"]["Tren"] == f"TREN {tt}", "Horas desde anterior"]), "0")
        sp.n(f"nc{tr}", "linbar", f"c{tr}", 120, 120)
        car_items.append((f"T{tr}", f"c{tr}", f"nc{tr}", None))
        sp.m(f"q{tr}", f'CALCULATE ( [Química por retrolavado gal], Retrolavados[Tren] = "TREN {tr}" )',
             lambda c, tt=tr: mean(c["rt"].loc[c["rt"]["Tren"] == f"TREN {tt}", "Química remojo [gal]"]), "0.0")
        sp.n(f"nq{tr}", "linbar", f"q{tr}", 20, 120)
        q_items.append((f"T{tr}", f"q{tr}", f"nq{tr}", None))
    o += vbars(20, 664, 560, 200, "CARRERA ENTRE RETROLAVADOS POR TREN (h)", car_items, 120, 120, "h")
    o += vbars(596, 664, 560, 200, "QUÍMICA DE REMOJO POR RETROLAVADO (gal)", q_items, 20, 120, "gal")
    sp.n("al_f", "count", filt_cls)
    o += f"<rect x='1172' y='664' width='408' height='200' rx='6' class='pn'/>" + t(1186, 686, "RESUMEN", "h")
    rows = [("{{n:al_f}}", "l b talm", "Filtros con recuperación &lt; 85 % (de 24)"), ("{{v:frt}}", "l b", "Filtros retrolavados en el periodo"),
            ("{{v:qtot}}", "l b", "Galones de química de remojo"), ("{{v:dpg}}", "l b", "psi recuperados por galón"),
            ("{{v:dp_a}} → {{v:dp_d}}", "l b", "ΔP promedio antes → después (psi)")]
    for i, (v, cl, lab) in enumerate(rows):
        yy = 716 + i * 30
        o += t(1186, yy, v, cl) + t(1320, yy - 1, lab, "s d")
    o += legend(24, 886)
    sp.rf = ["Retrolavados[Tren]", "Retrolavados[Filtro]"]
    for i, tr in enumerate(range(14, 22)):
        o += hot(sp, f"TREN {tr}", [("Retrolavados[Tren]", [f"TREN {tr}"]), ("Retrolavados[Filtro]", [f"FILTRO {l} TREN {tr}" for l in "ABC"])], 20 + i * 195, 260, 188, 370)
    o += "</svg>"
    return sp, o


# ================================================================== INVENTARIO
PROD = {"RD": ("Rompedor directo EXP-EB-10079", "Rompedor EXP-EB-10079", "rgb(70,170,90)", False),
        "AE": ("Antiespumante MC MX 7-4533", "Antiespumante MC MX 7-4533", "rgb(60,180,170)", False),
        "RI": ("Rompedor inverso MC MX 7-6148", "Rompedor Inverso MC MX 7-6148", "rgb(150,95,225)", True),
        "CO": ("Coagulante MC MX 7-4295", "Coagulante MC MX 7-4295", "rgb(230,130,50)", True),
        "FL": ("Floculante MC MX 7-4240", "Floculante MC MX 7-4240", "rgb(225,195,60)", True),
        "CL": ("Clarificador MC MX 7-3882", "Clarificador MC MX 7-3882", "rgb(70,170,220)", True)}


def stock_any(c, punto, agua):
    rd = c["rda"] if agua else c["rd"]
    dim = c["dimpa"] if agua else c["dimp"]
    d = rd[(rd["Punto"] == punto) & rd["Nivel actual [cm]"].notna()].sort_values("Fecha")
    if d.empty:
        return None, None
    row = d.iloc[-1]
    gal = row["Nivel actual [cm]"] * row["Factor gal/cm"]
    return gal, gal / dim.set_index("Punto").loc[punto, "Dosis programada [GPD]"]


def tote(x, y, liquid, key, label):
    """IBC (tote) con nivel = días de stock (escala 0–15 d)."""
    s = f"<rect x='{x}' y='{y}' width='60' height='56' rx='3' fill='rgb(24,30,38)' class='s{{{{c:{key}}}}}' stroke-width='2.5'/>"
    s += f"<g transform='translate({x+4},{y+53}) scale(1,-1)'><rect width='52' height='{{{{n:h{key}}}}}' fill='{liquid}' fill-opacity='.85'/></g>"
    for k in (1, 2, 3):
        s += f"<line x1='{x+k*15}' y1='{y}' x2='{x+k*15}' y2='{y+56}' stroke='rgb(150,160,172)' stroke-opacity='.45'/>"
    for k in (1, 2):
        s += f"<line x1='{x}' y1='{y+k*19}' x2='{x+60}' y2='{y+k*19}' stroke='rgb(150,160,172)' stroke-opacity='.45'/>"
    s += f"<rect x='{x+22}' y='{y-6}' width='16' height='6' fill='rgb(150,160,172)'/>"
    s += f"<rect x='{x+2}' y='{y+56}' width='8' height='5' fill='rgb(120,134,152)'/><rect x='{x+50}' y='{y+56}' width='8' height='5' fill='rgb(120,134,152)'/>"
    s += t(x + 30, y + 76, label, "s b", "middle", " style='font-size:10px'")
    s += t(x + 30, y + 92, "{{v:%s}}<tspan class='d'> d</tspan>" % key, "m b t{{c:%s}}" % key, "middle")
    s += t(x + 30, y + 106, "{{v:g%s}} gal" % key, "s d", "middle", " style='font-size:10px'")
    return s


def inventario():
    sp = Spec()
    o = svg_open()
    o += header("INVENTARIO DE QUÍMICA EN PISO", "Un tote por punto de inyección · nivel = días de stock (0–15 d)")
    keys_c, keys_a = [], []
    HOTS = []

    def point(code, punto, label, x, y):
        _, _, color, agua = PROD[code]
        k = "s" + "".join(ch for ch in punto if ch.isalnum())[:22] + code
        if agua:
            sp.m(k, f'CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = "{punto}" )', lambda c, p=punto: stock_any(c, p, True)[1], "0.0")
            sp.m("g" + k, f'CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = "{punto}" )', lambda c, p=punto: stock_any(c, p, True)[0], "#,0")
        else:
            sp.m(k, f'CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = "{punto}" )', lambda c, p=punto: stock_any(c, p, False)[1], "0.0")
            sp.m("g" + k, f'CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = "{punto}" )', lambda c, p=punto: stock_any(c, p, False)[0], "#,0")
        sp.c(k, "min", k, 5, 2)
        sp.n("h" + k, "linbar", k, 15, 50)
        HOTS.append((punto + (" (agua)" if agua else ""), "Dim_Puntos_Agua[Punto]" if agua else "Dim_Puntos[Punto]", punto, x, y))
        (keys_a if agua else keys_c).append(k)
        return tote(x, y, color, k, label)

    def rowtitle(x, y, code):
        return f"<rect x='{x}' y='{y-10}' width='10' height='10' fill='{PROD[code][2]}'/>" + t(x + 16, y, PROD[code][0].upper(), "h")

    cw = 104
    # Fila 1: rompedor directo (10 puntos)
    rd_pts = [("ENTRADA FWKO %d" % i, "FWKO %d" % i) for i in range(1, 6)] + [
        ("ENTRADA TANQUE DE CABEZA 1", "TK CAB 1"), ("ENTRADA TANQUE DE CABEZA 2", "TK CAB 2"),
        ("ENTRADA TRATADORES", "TRATAD."), ("RECUPERACION SKIM TANK", "SKIM"), ("ENTRADA ALMACENAMIENTO", "ALMAC.")]
    o += rowtitle(24, 116, "RD")
    for i, (p, lab) in enumerate(rd_pts):
        o += point("RD", p, lab, 40 + i * cw, 130)
    # Fila 2: antiespumante (5) + RI (10)
    o += rowtitle(24, 270, "AE") + rowtitle(24 + 5 * cw, 270, "RI")
    for i in range(1, 6):
        o += point("AE", f"ENTRADA FWKO {i} (AE)", f"FWKO {i}", 40 + (i - 1) * cw, 288)
    for i in range(1, 6):
        o += point("RI", f"ENTRADA FWKO {i} (RI)", f"ENT FWKO {i}", 40 + (4 + i) * cw, 288)
        o += point("RI", f"SALIDA FWKO {i} (RI)", f"SAL FWKO {i}", 40 + (9 + i) * cw, 288)
    # Filas 3–5: CO / FL / CL por tren
    for r, code in enumerate(["CO", "FL", "CL"]):
        yy = 428 + r * 146
        o += rowtitle(24, yy, code)
        for k, tr in enumerate(range(15, 24)):
            o += point(code, f"TREN {tr} ({code})", f"TREN {tr}", 40 + k * cw, yy + 14)

    # KPIs
    sp.n("al_c", "count", keys_c); sp.n("al_a", "count", keys_a); sp.n("cr_c", "countalm", keys_c + keys_a)
    for x, lab, k, cls in [(560, "PUNTOS EN ALERTA · CRUDO", "al_c", "twarn"), (766, "PUNTOS EN ALERTA · AGUA", "al_a", "twarn"), (972, "PUNTOS CRÍTICOS (&lt; 2 d)", "cr_c", "talm")]:
        o += f"<rect x='{x}' y='14' width='196' height='58' rx='6' class='pn'/>" + t(x + 14, 33, lab, "s d") + t(x + 14, 61, "{{n:%s}}<tspan class='m d'> de %s</tspan>" % (k, len(keys_c) if k == "al_c" else (len(keys_a) if k == "al_a" else len(keys_c + keys_a))), "xl " + cls)
    sp.m("bod_rd", 'CALCULATE ( [Existencias bodega gal], Dim_Puntos[Producto] = "Rompedor EXP-EB-10079" )',
         lambda c: (lambda d: None if d.empty else float(d.sort_values("Fecha").iloc[-1]["Existencias bodega [gal]"]))(c["bod"][c["bod"]["Producto"] == "Rompedor EXP-EB-10079"]), "#,0")
    o += kpi(1178, 14, 196, "BODEGA ROMPEDOR", "bod_rd", "gal")
    sp.m("bod_ae", 'CALCULATE ( [Existencias bodega gal], Dim_Puntos[Producto] = "Antiespumante MC MX 7-4533" )',
         lambda c: (lambda d: None if d.empty else float(d.sort_values("Fecha").iloc[-1]["Existencias bodega [gal]"]))(c["bod"][c["bod"]["Producto"] == "Antiespumante MC MX 7-4533"]), "#,0")
    o += kpi(1384, 14, 196, "BODEGA ANTIESPUMANTE", "bod_ae", "gal")

    # Panel bodega por producto (agua)
    o += f"<rect x='1000' y='440' width='580' height='420' rx='6' class='pn'/>" + t(1014, 462, "BODEGA · EXISTENCIAS POR PRODUCTO (gal)", "h")
    for i, code in enumerate(["RD", "AE", "RI", "CO", "FL", "CL"]):
        name, prod, color, agua = PROD[code]
        k = "b" + code
        if agua:
            sp.m(k, f'CALCULATE ( [Existencias bodega gal (agua)], Dim_Puntos_Agua[Producto] = "{prod}" )',
                 lambda c, p=prod: (lambda d: None if d.empty else float(d.sort_values("Fecha").iloc[-1]["Existencias bodega [gal]"]))(c["boda"][c["boda"]["Producto"] == p]), "#,0")
        else:
            sp.m(k, f'CALCULATE ( [Existencias bodega gal], Dim_Puntos[Producto] = "{prod}" )',
                 lambda c, p=prod: (lambda d: None if d.empty else float(d.sort_values("Fecha").iloc[-1]["Existencias bodega [gal]"]))(c["bod"][c["bod"]["Producto"] == p]), "#,0")
        sp.n("n" + k, "linbar", k, 4000, 330)
        yy = 492 + i * 58
        o += t(1014, yy, name, "s")
        o += f"<rect x='1014' y='{yy+8}' width='330' height='18' rx='3' fill='rgb(40,48,60)'/><rect x='1014' y='{yy+8}' width='{{{{n:n{k}}}}}' height='18' rx='3' fill='{color}'/>"
        o += t(1356, yy + 22, "{{v:%s}}<tspan class='s d'> gal</tspan>" % k, "m b")
    o += t(1014, 846, "Escala 0–4.000 gal · tanqueo programado cuando el piso baja de 5 días", "s d")
    o += legend(24, 886)
    o += t(640, 890, "Borde y número: verde ≥ 5 días · ámbar 2–5 días · rojo &lt; 2 días (umbrales del tablero actual)", "s d")
    sp.rf = ["Dim_Puntos[Punto]", "Dim_Puntos_Agua[Punto]"]
    for eqn, col, punto, x, y in HOTS:
        o += hot(sp, eqn, [(col, [punto])], x - 8, y - 12, 76, 124)
    o += "</svg>"
    return sp, o
