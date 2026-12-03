# Motor común: una plantilla SVG con tokens que se resuelve (a) en Python para el prototipo
# y (b) en DAX para Power BI.  Tokens: {{v:key}} texto formateado, {{c:key}} clase de estado,
# {{n:key}} número entero (geometría).
import re, math

TOKEN = re.compile(r"\{\{([vcn]):([A-Za-z0-9_]+)\}\}")


class Spec:
    def __init__(self):
        self.raw = {}      # key -> (dax_expr, pyfunc(ctx), fmt)
        self.cls = {}      # key -> (rule, args)
        self.num = {}      # key -> (rule, args)
        self.order = []
        self.rf = []          # columnas de selección que el diagrama ignora (el diagrama siempre muestra la planta)
        self.nowrap = set()

    # ---------- registro ----------
    def m(self, key, dax, py, fmt="0.0", wrap=True):
        assert key not in self.raw, key
        if not wrap:
            self.nowrap.add(key)
        self.raw[key] = (dax, py, fmt)
        self.order.append(key)
        return key

    def c(self, key, rule, *args):
        self.cls[key] = (rule, args)
        return key

    def n(self, key, rule, *args):
        self.num[key] = (rule, args)
        return key


# ---------- formato ----------
def fmt_py(v, fmt):
    if v is None or (isinstance(v, float) and math.isnan(v)):
        return "—"
    pct = fmt.endswith("%")
    f = fmt.rstrip("%")
    if pct:
        v = v * 100
    dec = len(f.split(".")[1]) if "." in f else 0
    s = f"{v:,.{dec}f}" if f.startswith("#,") else f"{v:.{dec}f}"
    s = s.replace(",", "X").replace(".", ",").replace("X", ".")
    return s + (" %" if pct else "")


def fmt_dax(fmt):
    if fmt.endswith("%"):
        return fmt[:-1] + " %"
    return fmt


# ---------- reglas de estado (Python) ----------
def isnum(v):
    return v is not None and not (isinstance(v, float) and math.isnan(v))


def rule_py(rule, args, val):
    if rule == "dose":                      # real, objetivo
        r, o = val(args[0]), val(args[1])
        if not isnum(r) or not isnum(o) or o == 0:
            return "nd"
        d = abs(r - o) / o
        return "ok" if d <= 0.10 else ("warn" if d <= 0.25 else "alm")
    if rule == "max":                       # valor, límite (número o key)
        v = val(args[0]); lim = args[1] if isinstance(args[1], (int, float)) else val(args[1])
        if not isnum(v) or not isnum(lim):
            return "nd"
        return "ok" if v <= 0.85 * lim else ("warn" if v <= lim else "alm")
    if rule == "min":                       # valor, ok>=a, warn>=b
        v = val(args[0])
        if not isnum(v):
            return "nd"
        return "ok" if v >= args[1] else ("warn" if v >= args[2] else "alm")
    if rule == "flag":                      # selección del usuario -> resaltado
        return "hl" if val(args[0]) else "nh"
    if rule == "range":                     # valor, lo, hi
        v = val(args[0])
        if not isnum(v):
            return "nd"
        return "ok" if args[1] <= v <= args[2] else "alm"
    raise ValueError(rule)


def num_py(rule, args, val, cls):
    if rule == "logbar":                    # key, lo, hi, px
        v = val(args[0]); lo, hi, px = args[1:]
        if not isnum(v) or v <= 0:
            return 0
        f = (math.log10(max(min(v, hi), lo)) - math.log10(lo)) / (math.log10(hi) - math.log10(lo))
        return int(round(px * f))
    if rule == "linbar":                    # key, hi, px[, mínimo px si hay dato]
        v = val(args[0])
        if not isnum(v) or v <= 0:
            return 0
        n = int(round(args[2] * min(v, args[1]) / args[1]))
        return max(n, args[3]) if len(args) > 3 else n
    if rule == "count":                     # lista de class-keys
        return sum(1 for k in args[0] if cls(k) == "alm") + sum(1 for k in args[0] if cls(k) == "warn")
    if rule == "countalm":
        return sum(1 for k in args[0] if cls(k) == "alm")
    raise ValueError(rule)


# ---------- reglas de estado (DAX) ----------
def V(key):
    return "_" + key


def rule_dax(rule, args):
    if rule == "dose":
        r, o = V(args[0]), V(args[1])
        return (f'IF ( ISBLANK ( {r} ) || ISBLANK ( {o} ) || {o} = 0, "nd", '
                f'VAR {r}_dv = ABS ( {r} - {o} ) / {o} RETURN IF ( {r}_dv <= 0.10, "ok", IF ( {r}_dv <= 0.25, "warn", "alm" ) ) )')
    if rule == "max":
        v = V(args[0]); lim = str(args[1]) if isinstance(args[1], (int, float)) else V(args[1])
        return (f'IF ( ISBLANK ( {v} ) || ISBLANK ( {lim} ), "nd", '
                f'IF ( {v} <= 0.85 * {lim}, "ok", IF ( {v} <= {lim}, "warn", "alm" ) ) )')
    if rule == "min":
        v = V(args[0])
        return f'IF ( ISBLANK ( {v} ), "nd", IF ( {v} >= {args[1]}, "ok", IF ( {v} >= {args[2]}, "warn", "alm" ) ) )'
    if rule == "flag":
        return f'IF ( {V(args[0])}, "hl", "nh" )'
    if rule == "range":
        v = V(args[0])
        return f'IF ( ISBLANK ( {v} ), "nd", IF ( {v} >= {args[1]} && {v} <= {args[2]}, "ok", "alm" ) )'
    raise ValueError(rule)


def num_dax(rule, args):
    if rule == "logbar":
        v = V(args[0]); lo, hi, px = args[1:]
        return (f'IF ( ISBLANK ( {v} ) || {v} <= 0, 0, ROUND ( {px} * ( LOG10 ( MAX ( MIN ( {v}, {hi} ), {lo} ) ) - LOG10 ( {lo} ) ) '
                f'/ ( LOG10 ( {hi} ) - LOG10 ( {lo} ) ), 0 ) )')
    if rule == "linbar":
        v = V(args[0])
        core = f"ROUND ( {args[2]} * MIN ( {v}, {args[1]} ) / {args[1]}, 0 )"
        if len(args) > 3:
            core = f"MAX ( {core}, {args[3]} )"
        return f"IF ( ISBLANK ( {v} ) || {v} <= 0, 0, {core} )"
    if rule == "count":
        return " + ".join(f'IF ( _c_{k} IN {{ "warn", "alm" }}, 1, 0 )' for k in args[0])
    if rule == "countalm":
        return " + ".join(f'IF ( _c_{k} = "alm", 1, 0 )' for k in args[0])
    raise ValueError(rule)


# ---------- resolución ----------
def fill_py(tpl, spec, ctx, as_map=False):
    cache = {}

    def val(k):
        if k not in cache:
            try:
                cache[k] = spec.raw[k][1](ctx)
            except Exception:
                cache[k] = None
        return cache[k]

    ccache = {}

    def cls(k):
        if k not in ccache:
            rule, args = spec.cls[k]
            ccache[k] = rule_py(rule, args, val)
        return ccache[k]

    def rep(mo):
        kind, k = mo.group(1), mo.group(2)
        if kind == "v":
            return fmt_py(val(k), spec.raw[k][2])
        if kind == "c":
            return cls(k)
        rule, args = spec.num[k]
        return str(num_py(rule, args, val, cls))

    if as_map:
        return {mo.group(0): rep(mo) for mo in TOKEN.finditer(tpl)}
    return TOKEN.sub(rep, tpl)


def build_dax(tpl, spec, name):
    used_v, used_c, used_n = [], [], []
    for kind, k in TOKEN.findall(tpl):
        tgt = {"v": used_v, "c": used_c, "n": used_n}[kind]
        if k not in tgt:
            tgt.append(k)
    # dependencias
    need_raw, need_cls = set(used_v), set(used_c)
    for k in used_n:
        rule, args = spec.num[k]
        if rule in ("logbar", "linbar"):
            need_raw.add(args[0])
        else:
            need_cls.update(args[0])
    for k in list(need_cls):
        rule, args = spec.cls[k]
        for a in args:
            if isinstance(a, str) and a in spec.raw:
                need_raw.add(a)
    lines = [f"// {name} · generado automáticamente. Data category = Image URL.",
             "// Usa solo medidas y columnas que ya existen en Tablero_Diario_Rubiales."]
    for k in spec.order:
        if True:  # se emiten todas: las derivadas pueden depender de cualquier base
            expr = spec.raw[k][0]
            if spec.rf and k not in spec.nowrap:
                expr = f"CALCULATE ( {expr}, " + ", ".join(f"REMOVEFILTERS ( {col} )" for col in spec.rf) + " )"
            lines.append(f"VAR {V(k)} = {expr}")
    for k in sorted(need_cls):
        lines.append(f"VAR _c_{k} = {rule_dax(*spec.cls[k])}")
    for k in used_n:
        lines.append(f"VAR _n_{k} = {num_dax(*spec.num[k])}")
    for k in used_v:
        lines.append(f'VAR _t_{k} = IF ( ISBLANK ( {V(k)} ), "—", FORMAT ( {V(k)}, "{fmt_dax(spec.raw[k][2])}" ) )')

    # Plantilla -> concatenación (en bloques para no anidar demasiado)
    parts, pos = [], 0
    for mo in TOKEN.finditer(tpl):
        if mo.start() > pos:
            parts.append('"' + tpl[pos:mo.start()].replace('"', '""') + '"')
        kind, k = mo.group(1), mo.group(2)
        parts.append({"v": f"_t_{k}", "c": f"_c_{k}", "n": f'FORMAT ( _n_{k}, "0" )'}[kind])
        pos = mo.end()
    if pos < len(tpl):
        parts.append('"' + tpl[pos:].replace('"', '""') + '"')
    chunks = [parts[i:i + 40] for i in range(0, len(parts), 40)]
    for i, ch in enumerate(chunks):
        lines.append(f"VAR _s{i} =\n    " + "\n    & ".join(ch))
    lines.append("VAR _svg = " + " & ".join(f"_s{i}" for i in range(len(chunks))))
    lines.append('RETURN\n    "data:image/svg+xml;utf8," & SUBSTITUTE ( SUBSTITUTE ( _svg, "%", "%25" ), "#", "%23" )')
    return "\n".join(lines)
