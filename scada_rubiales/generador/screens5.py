"""SCADA de tanques (hoja 6) y de skim tanks (hoja 7): dibujo grande de cada tanque con su interfase en vivo,
puntos de muestreo tope / medio / fondo y etiquetas con alerta frente al KPI."""
from core import Spec
from screens import svg_open, tag, t, pipe
import interf

W, H = 1600, 600


def _open(title, sub):
    o = svg_open().replace("viewBox='0 0 1600 900' width='1600' height='900'", f"viewBox='0 0 {W} {H}' width='{W}' height='{H}'", 1)
    o = o.replace("<rect width='1600' height='900'", f"<rect width='{W}' height='{H}'", 1)
    o += t(20, 30, title, "h") + t(20, 48, sub, "s d")
    return o


def _m(sp, key, meas, tk, fmt, rule=None):
    sp.m(key, f'CALCULATE ( [{meas}], Tanque[Tanque] = "{tk}" )', lambda c: None, fmt)
    if rule:
        sp.c(key, rule[0], key, *rule[1:])
    else:
        sp.c(key, "min", key, 0, 0)


def tanques():
    global H
    H = 660
    sp = Spec()
    o = _open("SIMULACIÓN DE TANQUES · PERFIL, INTERFASES Y PUNTOS DE MUESTREO",
              "Interfase en vivo dentro de cada tanque (agua / emulsión / crudo) · BSW tope, medio y fondo a su altura · rojo fuera de KPI, ámbar atención")
    tanks = [("TK CABEZA 1", 32.7, 8.0, "Cabeza · KPI BSW ≤ 8 %"), ("TK-103", 38.1, 0.5, "Almacenamiento · KPI BSW ≤ 0,5 %"),
             ("TK-203", 38.1, 0.5, "Almacenamiento · KPI BSW ≤ 0,5 %"), ("TK-303", 38.1, 0.5, "Almacenamiento · KPI BSW ≤ 0,5 %")]
    cw = 395
    for i, (tk, Hft, lim, sub) in enumerate(tanks):
        x0 = 14 + i * cw
        o += f"<rect x='{x0}' y='62' width='{cw-10}' height='{H-72}' rx='8' fill='rgb(255,255,255)' stroke='rgb(209,211,212)'/>"
        o += t(x0 + 12, 82, sub, "s d")
        tx, ty, tw, th = x0 + 20, 110, 150, 400
        o += interf.crude_tank(sp, tx, ty, tw, th, tk, Hft)
        k = "".join(ch for ch in tk if ch.isalnum())
        # puntos de muestreo a su altura
        for j, (lab, meas, frac, l) in enumerate([("BSW tope", "BSW Tope", 0.22, lim), ("BSW medio", "BSW Medio", 0.52, lim), ("BSW fondo", "BSW Fondo", 0.82, lim * 4)]):
            yy = ty + th * frac
            key = f"b{j}{k}"
            _m(sp, key, meas, tk, "0.00", ("max", l))
            o += f"<circle cx='{tx+tw}' cy='{yy:.0f}' r='5' fill='rgb(204,0,0)'/>" + f"<line x1='{tx+tw}' y1='{yy:.0f}' x2='{tx+tw+22}' y2='{yy:.0f}' stroke='rgb(88,89,91)' stroke-dasharray='3 2'/>"
            o += tag(tx + tw + 22, yy - 20, 170, lab + " %", key, "%", key, True)
        # resumen del tanque (todas las medidas del 'Resumen por tanque'), bajo el tanque
        rows = [("Emulsión %", "Emulsion Prom", "0.00", ("max", 1.0)), ("Sólidos %", "Solidos Prom", "0.00", ("max", 0.5)),
                ("Fondo − tope pp", "Estratificacion pp", "0.00", ("max", 1.0)), ("Reposo h", "Reposo h", "0.0", None),
                ("Colchón de agua ft", "Colchon Agua ft", "0.00", ("max", 2.0)), ("Emulsión interfase in", "Emulsion Tanque in", "0", ("max", 12))]
        for j, (lab, meas, fmt, rule) in enumerate(rows):
            key = f"r{j}{k}"
            _m(sp, key, meas, tk, fmt, rule)
            o += tag(x0 + 10 + (j % 3) * 124, ty + th + 44 + (j // 3) * 44, 118, lab, key, "", key)
        # drenaje
        o += pipe([(tx + tw / 2, ty + th), (tx + tw / 2, ty + th + 22), (tx + tw + 20, ty + th + 22)], "pw")
        _m(sp, f"dr{k}", "Alertas Drenaje", tk, "0", ("max", 0.5))
        o += tag(tx + tw + 22, ty + th + 4, 170, "Drenando emulsión (alertas)", f"dr{k}", "", f"dr{k}")
    o += "</svg>"
    return sp, o


def skims():
    global H
    H = 600
    sp = Spec()
    o = _open("SCADA SKIM TANKS 1–4 · NATA, NATAS RECUPERADAS Y TIEMPO DE RESIDENCIA",
              "Interfase en vivo dentro de cada skim (lodos / agua útil) · nata, emulsión y aceite libre en pulgadas · O/W de entrada y salida")
    o += pipe([(20, 96), (1580, 96)], "pg") + t(24, 88, "Agua de FWKO → skims (Ruhrpumpen)", "s d")
    sp.m("qsk", "[Caudal agua skims BWPD]", lambda c: None, "#,0"); sp.c("qsk", "min", "qsk", 0, 0)
    sp.m("nat", "[Natas Recuperadas]", lambda c: None, "#,0"); sp.c("nat", "min", "nat", 0, 0)
    sp.m("trs", "[Tiempo residencia skim h]", lambda c: None, "0.0"); sp.c("trs", "min", "trs", 4, 3)
    sp.m("rds", "[Dosis skim GPD]", lambda c: None, "0.0"); sp.c("rds", "min", "rds", 0, 0)
    cw = 395
    for i in range(4):
        sk = f"SKIM {i+1}"; k = f"S{i+1}"
        x0 = 14 + i * cw
        o += f"<rect x='{x0}' y='108' width='{cw-10}' height='400' rx='8' fill='rgb(255,255,255)' stroke='rgb(209,211,212)'/>"
        o += pipe([(x0 + 95, 96), (x0 + 95, 128)], "pg")
        tx, ty, tw, th = x0 + 20, 130, 150, 360
        o += interf.skim_tank(sp, tx, ty, tw, th, sk)
        o += f"<rect x='{tx+tw-2}' y='{ty+40}' width='20' height='8' fill='rgb(196,150,70)'/>" + t(tx + tw + 4, ty + 36, "natas →", "s d", "start", " style='font-size:9px'")
        rows = [("Nata in", "Nata Total in", "0.0", ("max", 12, )), ("Emulsión in", "Emulsion Skim in", "0.0", ("max", 6)),
                ("Aceite libre in", "Aceite Libre Skim in", "0.0", None), ("% emulsión en nata", "% Emulsion en Nata", "0%", ("max", 0.6)),
                ("O/W entrada ppm", "OW Entrada Skim", "#,0", None), ("O/W salida ppm", "OW Salida Skim", "#,0", ("max", 150)),
                ("Remoción O/W", "Remocion OW %", "0%", ("min", 0.7, 0.5)), ("tR skim h", "Tiempo residencia skim h", "0.0", ("min", 4, 3))]
        for j, (lab, meas, fmt, rule) in enumerate(rows):
            key = f"q{j}{k}"
            _m(sp, key, meas, sk, fmt, rule)
            o += tag(tx + tw + 24, ty + 6 + j * 44, 170, lab, key, "", key)
    # cálculo de residencia
    o += f"<rect x='14' y='518' width='1572' height='74' rx='8' fill='rgb(255,255,255)' stroke='rgb(209,211,212)'/>"
    o += t(28, 538, "TIEMPO DE RESIDENCIA Y RECUPERACIÓN", "h")
    o += tag(28, 548, 190, "Caudal de agua a skims (BWPD)", "qsk", "", "qsk") + tag(228, 548, 190, "Natas recuperadas (bbl/d)", "nat", "", "nat")
    o += tag(428, 548, 190, "tR sistema de skims (h)", "trs", "", "trs") + tag(628, 548, 190, "Rompedor en skim (GPD)", "rds", "", "rds")
    o += t(840, 562, "tR = volumen útil de los 4 skims (4 × 10.000 bbl) ÷ caudal de agua × 24 h · referencia 3–6 h", "s d")
    o += t(840, 580, "Nata > 12 in o % emulsión en nata > 60 %: revisar dosis de rompedor inverso y frecuencia de desnatado", "s d")
    o += "</svg>"
    return sp, o
