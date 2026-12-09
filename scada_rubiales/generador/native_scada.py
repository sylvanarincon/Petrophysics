"""SCADA nativo para Power BI (sin medidas nuevas en el modelo).
- El diagrama se guarda como imagen PNG de fondo, sin números.
- Cada número del diagrama se reemplaza por una tarjeta nativa con la medida existente + filtro del equipo.
- El color de la tarjeta sigue el KPI con reglas fijas (verde / ámbar / rojo)."""
import re, json, os, subprocess
import core
import sections as S
from sections import lit, solid, C, vid

RENDER_JS = os.path.join(os.path.dirname(os.path.abspath(__file__)), "render_png.js")
FSZ = {"xl": 24, "l": 16, "m": 13, "s": 11, "h": 12}
GREEN, AMBER, RED, INKC = "#2E8540", "#B07800", "#CC0000", "#231F20"
TXT = re.compile(r"<text ([^>]*)>(.*?)</text>", re.S)
ATTR = re.compile(r"([\w:-]+)='([^']*)'")
LOG = []


def split_top(s):
    out, depth, cur, q = [], 0, "", False
    for ch in s:
        if ch == '"':
            q = not q
        if not q:
            if ch in "({":
                depth += 1
            elif ch in ")}":
                depth -= 1
            elif ch == "," and depth == 0:
                out.append(cur); cur = ""; continue
        cur += ch
    out.append(cur)
    return [x.strip() for x in out]


def parse_dax(e):
    """DAX de la plantilla -> campo + filtros. None si no se puede expresar con una tarjeta nativa."""
    e = e.strip().replace("AVERAGEX ( VALUES ( Produccion_Agua[Fecha] ), CALCULATE ( SUM ( Produccion_Agua[Valor] ) ) )", "[Agua FWKO BWPD]")
    m = re.fullmatch(r"\[([^\]]+)\]", e)
    if m:
        return ({"Measure": {"Expression": {"SourceRef": {"Entity": S.MEAS_TABLE[m.group(1)]}}, "Property": m.group(1)}}, []) if m.group(1) in S.MEAS_TABLE else None
    m = re.fullmatch(r"CALCULATE \( (.*) \)", e, re.S)
    if not m:
        return None
    args = split_top(m.group(1))
    first, rest = args[0], args[1:]
    fm = re.fullmatch(r"\[([^\]]+)\]", first)
    if fm:
        if fm.group(1) not in S.MEAS_TABLE:
            return None
        field = {"Measure": {"Expression": {"SourceRef": {"Entity": S.MEAS_TABLE[fm.group(1)]}}, "Property": fm.group(1)}}
    else:
        am = re.fullmatch(r"(AVERAGE|SUM) \( ([A-Za-z_]+)\[([^\]]+)\] \)", first)
        if not am:
            return None
        field = {"Aggregation": {"Expression": C(am.group(2), am.group(3)), "Function": 1 if am.group(1) == "AVERAGE" else 0}}
    filters = []
    for f in rest:
        if f.startswith("REMOVEFILTERS"):
            continue
        q = re.fullmatch(r'([A-Za-z_]+)\[([^\]]+)\] = "([^"]*)"', f)
        if q:
            filters.append((q.group(1), q.group(2), [q.group(3)])); continue
        q = re.fullmatch(r'([A-Za-z_]+)\[([^\]]+)\] IN \{ (.*) \}', f)
        if q:
            filters.append((q.group(1), q.group(2), re.findall(r'"([^"]*)"', q.group(3)))); continue
        return None
    return field, filters


def qref(field):
    if "Measure" in field:
        return f'{field["Measure"]["Expression"]["SourceRef"]["Entity"]}.{field["Measure"]["Property"]}'
    a = field["Aggregation"]; c = a["Expression"]["Column"]
    return f'{"Avg" if a["Function"] == 1 else "Sum"}({c["Expression"]["SourceRef"]["Entity"]}.{c["Property"]})'


def filter_config(filters, salt):
    out = []
    for i, (t, c, vals) in enumerate(filters):
        out.append({"name": "f" + vid(salt, str(i))[:12], "field": C(t, c), "type": "Categorical",
                    "filter": {"Version": 2, "From": [{"Name": "t", "Entity": t, "Type": 0}],
                               "Where": [{"Condition": {"In": {"Expressions": [{"Column": {"Expression": {"SourceRef": {"Source": "t"}}, "Property": c}}],
                                                               "Values": [[{"Literal": {"Value": "'" + v.replace("'", "''") + "'"}}] for v in vals]}}}]}})
    return {"filters": out} if out else None


def L(v):
    return {"Literal": {"Value": f"{v}D"}}


def cmp(kind, left, right):
    return {"Comparison": {"ComparisonKind": kind, "Left": left, "Right": right}}


def color_expr(spec, key, field, ctx):
    """Regla de color del KPI asociada al valor (si la hay)."""
    rule = None
    for ck, (r, args) in spec.cls.items():
        if args and args[0] == key and r in ("max", "min", "range", "dose"):
            rule = (r, args); break
    if not rule:
        return {"expr": {"Literal": {"Value": f"'{INKC}'"}}}
    r, args = rule
    cases = []
    if r == "max":
        lim = args[1]
        if not isinstance(lim, (int, float)):
            try:
                lim = float(spec.raw[lim][1](ctx))
            except Exception:
                return {"expr": {"Literal": {"Value": f"'{INKC}'"}}}
        cases = [(cmp(1, field, L(lim)), RED), (cmp(1, field, L(round(0.85 * lim, 4))), AMBER)]
    elif r == "min":
        cases = [(cmp(3, field, L(args[2])), RED), (cmp(3, field, L(args[1])), AMBER)]
    elif r == "range":
        cases = [(cmp(3, field, L(args[1])), RED), (cmp(1, field, L(args[2])), RED)]
    elif r == "dose":
        agua = "(agua)" in json.dumps(field)
        dev = {"Measure": {"Expression": {"SourceRef": {"Entity": "Historico_PPM_Agua" if agua else "Historico_PPM"}},
                           "Property": "Desviación PPM % (agua)" if agua else "Desviación PPM %"}}
        cases = [(cmp(1, dev, L(0.25)), RED), (cmp(3, dev, L(-0.25)), RED), (cmp(1, dev, L(0.10)), AMBER), (cmp(3, dev, L(-0.10)), AMBER)]
    return {"expr": {"Conditional": {"Cases": [{"Condition": c, "Value": {"Literal": {"Value": f"'{col}'"}}} for c, col in cases],
                                      "DefaultValue": {"Literal": {"Value": f"'{GREEN}'"}}}}}


def decimals(fmt):
    f = fmt.rstrip("%").strip()
    return len(f.split(".")[1]) if "." in f else 0


def card(field, color, pt, dec):
    return {"visualType": "card", "query": {"queryState": {"Values": {"projections": [{"field": field, "queryRef": qref(field), "nativeQueryRef": qref(field)}]}}},
            "objects": {"labels": [{"properties": {"fontSize": lit(f"{pt}D"), "color": {"solid": {"color": color}}, "labelDisplayUnits": lit("1D"),
                                                   "labelPrecision": lit(f"{dec}D")}}],
                        "categoryLabels": [{"properties": {"show": lit("false")}}]},
            "visualContainerObjects": {"background": [{"properties": {"show": lit("false")}}], "border": [{"properties": {"show": lit("false")}}],
                                       "title": [{"properties": {"show": lit("false")}}], "dropShadow": [{"properties": {"show": lit("false")}}],
                                       "padding": [{"properties": {"top": lit("0D"), "bottom": lit("0D"), "left": lit("0D"), "right": lit("0D")}}]},
            "drillFilterOtherVisuals": True}


def convert(spec, tpl, ctx, crop_h, min_fs=0, nzero=False):
    """Devuelve (svg_estático, [overlays]) donde overlay = dict(x, y, w, h, fs, key)."""
    sample = core.fill_py(tpl, spec, ctx, as_map=True)
    overlays = []

    def fix_text(mo):
        attrs_s, content = mo.group(1), mo.group(2)
        if "{{v:" not in content:
            return mo.group(0)
        attrs = dict(ATTR.findall(attrs_s))
        try:
            x, y = float(attrs["x"]), float(attrs["y"])
        except (KeyError, ValueError):
            return mo.group(0)
        st = attrs.get("style", "")
        fm = re.search(r"font-size:(\d+)px", st)
        cls = attrs.get("class", "").split()
        fs = int(fm.group(1)) if fm else next((FSZ[c] for c in ["xl", "l", "m", "s", "h"] if c in cls), 13)
        if fs < min_fs:
            return ""
        bold = any(c in cls for c in ("b", "l", "xl", "h"))
        cw = fs * (0.6 if bold else 0.56)
        content = re.sub(r"\{\{v:(\w+)\}\}", lambda m: m.group(0) if (m.group(1) in spec.raw and parse_dax(spec.raw[m.group(1)][0])) else "—", content)
        if "{{v:" not in content:
            return f"<text {attrs_s}>{content}</text>"
        marked = re.sub(r"\{\{v:(\w+)\}\}", lambda m: "\x01" + m.group(1) + "\x01", content)
        plain = re.sub(r"<[^>]+>", "", marked)
        parts = plain.split("\x01")
        txt, pos = "", []
        for i, p in enumerate(parts):
            if i % 2 == 1:
                smp = sample.get("{{v:%s}}" % p, "—")
                smp = smp if smp not in ("—", "") else "00,0"
                pos.append((p, len(txt), len(smp)))
                txt += smp
            else:
                txt += re.sub(r"&\w+;", "x", p)
        total = len(txt) * cw
        anchor = attrs.get("text-anchor", "start")
        x0 = x if anchor == "start" else (x - total / 2 if anchor == "middle" else x - total)
        for key, off, n in pos:
            if y <= crop_h:
                overlays.append({"key": key, "cx": x0 + (off + n / 2) * cw, "cy": y - fs * 0.36, "w": max(n, 3) * cw + 10, "fs": fs})
        hidden = re.sub(r"\{\{v:(\w+)\}\}", lambda m: "<tspan fill-opacity='0'>%s</tspan>" % ((sample.get(m.group(0), "00,0") if sample.get(m.group(0), "—") != "—" else "00,0")), content)
        return f"<text {attrs_s}>{hidden}</text>"

    st = TXT.sub(fix_text, tpl)
    st = re.sub(r"<rect class='hot[^>]*/>", "", st)
    st = re.sub(r"\{\{c:\w+\}\}", "nd", st)
    st = re.sub(r"\{\{n:\w+\}\}", lambda m: "0" if nzero else sample.get(m.group(0), "0"), st)
    return st, overlays


def render_png(svg_text, w, h, path, tmpdir):
    sp = os.path.join(tmpdir, os.path.basename(path) + ".svg")
    open(sp, "w", encoding="utf-8").write(svg_text)
    subprocess.run(["node", RENDER_JS, sp, path, str(w), str(h)], check=True)
    return open(path, "rb").read()


def register_image(files, name, data):
    files[f"Report/StaticResources/RegisteredResources/{name}"] = data
    rj = json.loads(files["Report/definition/report.json"])
    for pk in rj["resourcePackages"]:
        if pk["name"] == "RegisteredResources" and not any(it["name"] == name for it in pk["items"]):
            pk["items"].append({"name": name, "path": name, "type": "Image"})
    files["Report/definition/report.json"] = json.dumps(rj, ensure_ascii=False).encode()


def background(name):
    return {"image": {"image": {"name": lit(f"'{name}'"), "url": {"expr": {"ResourcePackageItem": {"PackageName": "RegisteredResources", "PackageType": 1, "ItemName": name}}},
                                "scaling": lit("'Fit'")}}, "transparency": lit("0D")}


def place_overlays(pg, spec, overlays, ctx, ox, oy, k, prefix):
    """Agrega las tarjetas sobre el diagrama. Devuelve los nombres de las tarjetas."""
    names = []
    for i, ov in enumerate(overlays):
        raw = spec.raw.get(ov["key"])
        if not raw:
            continue
        parsed = parse_dax(raw[0])
        if not parsed:
            LOG.append(f"{prefix}: sin tarjeta para {ov['key']} ({raw[0][:60]})")
            continue
        field, filters = parsed
        pt = max(7, round(ov["fs"] * k * 0.75))
        w = ov["w"] * k + 8
        h = ov["fs"] * k * 1.9 + 6
        x = ox + ov["cx"] * k - w / 2
        y = oy + ov["cy"] * k - h / 2
        vis = card(field, color_expr(spec, ov["key"], field, ctx), pt, decimals(raw[2]))
        n = pg.add(vis, int(round(x)), int(round(y)), int(round(w)), int(round(h)), f"{prefix}ov{i}", filter_config(filters, f"{prefix}{i}"))
        names.append(n)
    return names
