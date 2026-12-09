"""Tanques con interfases medidas (tInterfasesTanques / tInterfasesSkim)."""


def t(*a, **k):
    import screens
    return screens.t(*a, **k)


def mean(x):
    import screens
    return screens.mean(x)

TANKS = []   # (tipo, nombre, x, y, w, h, r, H): para poner la interfase en vivo encima en Power BI
OIL, EMU, WAT, SLU = "rgb(120,78,36)", "rgb(196,150,70)", "rgb(40,110,180)", "rgb(110,96,80)"


def _m(sp, key, table, col, filt_col, name, fmt, ctxkey, pycol):
    sp.m(key, f"CALCULATE ( AVERAGE ( {table}[{col}] ), Tanque[Tanque] = \"{name}\" )",
         lambda c, n=name, k=ctxkey, pc=pycol, fc=filt_col: mean(c[k].loc[c[k][fc] == n, pc]) if k in c else None, fmt)


def _shell(x, y, w, h):
    r = 10
    return (f"<path d='M{x} {y+r} Q{x+w/2} {y-r} {x+w} {y+r} L{x+w} {y+h} L{x} {y+h}Z' fill='rgb(236,237,238)' stroke='rgb(88,89,91)' stroke-width='1.5'/>", r)


def _stack(x, base, w, layers):
    """layers: [(numkey, color)] de abajo hacia arriba, con alturas en tokens."""
    s = f"<g transform='translate({x},{base}) scale(1,-1)'>"
    close = ""
    for nk, col in layers:
        s += f"<rect width='{w}' height='{{{{n:{nk}}}}}' fill='{col}'/><g transform='translate(0,{{{{n:{nk}}}}})'>"
        close += "</g>"
    return s + close + "</g>"


def crude_tank(sp, x, y, w, h, name, H, inside=False):
    """Tanque de crudo (TK cabeza / almacenamiento): agua, emulsión y crudo a escala."""
    k = "i" + "".join(ch for ch in name if ch.isalnum())
    T = "tInterfasesTanques"
    _m(sp, k + "w", T, "Colchón de agua (ft)", "Tanque", name, "0.0", "itq", "Colchón de agua (ft)")
    _m(sp, k + "e", T, "Espesor emulsión (in)", "Tanque", name, "0", "itq", "Espesor emulsión (in)")
    _m(sp, k + "o", T, "Columna de crudo (ft)", "Tanque", name, "0.0", "itq", "Columna de crudo (ft)")
    _m(sp, k + "n", T, "Nivel total (ft)", "Tanque", name, "0.0", "itq", "Nivel total (ft)")
    s, r = _shell(x, y, w, h)
    TANKS.append(("crudo", name, x, y, w, h, r, H))
    hb = h - r - 3
    sp.n(k + "hw", "linbar", k + "w", H, hb, 2)
    sp.n(k + "he", "linbar", k + "e", H * 12, hb, 3)
    sp.n(k + "ho", "linbar", k + "o", H, hb)
    s += _stack(x + 2, y + h - 1, w - 4, [(k + "hw", WAT), (k + "he", EMU), (k + "ho", OIL)])
    s += t(x + w / 2, y + 24 if inside else y - 6, name, "m b", "middle")
    s += t(x + w / 2, y + h - 46, "Nivel {{v:%sn}} ft" % k, "s b", "middle", " style='fill:rgb(255,255,255)'")
    s += t(x + w / 2, y + h - 32, "Emul. {{v:%se}} in" % k, "s", "middle", " style='fill:rgb(255,236,190)'")
    s += t(x + w / 2, y + h - 18, "Agua {{v:%sw}} ft" % k, "s", "middle", " style='fill:rgb(205,228,250)'")
    return s


def skim_tank(sp, x, y, w, h, name, H=30.9):
    """Skim tank: lodos, agua, emulsión y aceite (la nata se marca con su espesor en pulgadas)."""
    k = "k" + "".join(ch for ch in name if ch.isalnum())
    T = "tInterfasesSkim"
    _m(sp, k + "l", T, "Altura de lodos (ft)", "Skim", name, "0.0", "isk", "Altura de lodos (ft)")
    _m(sp, k + "a", T, "Agua útil (ft)", "Skim", name, "0.0", "isk", "Agua útil (ft)")
    _m(sp, k + "e", T, "Emulsión (in)", "Skim", name, "0.0", "isk", "Emulsión (in)")
    _m(sp, k + "o", T, "Aceite libre (in)", "Skim", name, "0.0", "isk", "Aceite libre (in)")
    s, r = _shell(x, y, w, h)
    TANKS.append(("skim", name, x, y, w, h, r, H))
    hb = h - r - 3
    sp.n(k + "hl", "linbar", k + "l", H, hb, 2)
    sp.n(k + "ha", "linbar", k + "a", H, hb)
    sp.n(k + "he", "linbar", k + "e", H * 12, hb, 3)
    sp.n(k + "ho", "linbar", k + "o", H * 12, hb, 3)
    s += _stack(x + 2, y + h - 1, w - 4, [(k + "hl", SLU), (k + "ha", WAT), (k + "he", EMU), (k + "ho", OIL)])
    s += t(x + w / 2, y + r + 16, name, "s b", "middle")
    s += t(x + w / 2, y + h - 44, "Aceite {{v:%so}}\"" % k, "s", "middle", " style='font-size:10px;fill:rgb(255,236,190)'")
    s += t(x + w / 2, y + h - 31, "Emul. {{v:%se}}\"" % k, "s", "middle", " style='font-size:10px;fill:rgb(255,236,190)'")
    s += t(x + w / 2, y + h - 18, "Lodos {{v:%sl}} ft" % k, "s", "middle", " style='font-size:10px;fill:rgb(255,255,255)'")
    return s
