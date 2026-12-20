"""Agua 2026 · Piscina 0005 (inyección): G&A y NTU de Agua_2.xlsx → hoja hAguaPiscina de Linea_Base_Rubiales.xlsx.

Las columnas se toman de las fórmulas de la hoja «PROMEDOS ANALISTAS» (columnas verdes = G&A, azules = NTU), que apuntan a PARAMETROS:
  G&A analista 1 = PARAMETROS!D · G&A analista 2 = PARAMETROS!E · NTU analista 1 = PARAMETROS!ES · NTU analista 2 = PARAMETROS!ET
Cada lectura = promedio de los dos analistas (igual que las columnas de promedio de esa hoja). La fecha-hora sale de PARAMETROS!C.
Funciona aunque el .xlsx esté truncado (lee las partes comprimidas que sí llegaron).
Uso: python3 agua2026.py Agua_2.xlsx Linea_Base_Rubiales.xlsx"""
import sys, re, struct, zlib, datetime, zipfile
import openpyxl


def parts(path):
    """Partes del .xlsx; si el directorio central falta (archivo truncado) se leen las cabeceras locales."""
    try:
        z = zipfile.ZipFile(path)
        return {n: z.read(n) for n in z.namelist() if n.startswith("xl/") and n.endswith(".xml")}
    except zipfile.BadZipFile:
        d = open(path, "rb").read(); out = {}; i = 0
        while (i := d.find(b"PK\x03\x04", i)) >= 0:
            _, _, meth, _, _, _, cs, _, nl, el = struct.unpack("<HHHHHIIIHH", d[i + 4:i + 30])
            name = d[i + 30:i + 30 + nl].decode("utf-8", "replace"); s = i + 30 + nl + el
            if s + cs <= len(d):
                raw = d[s:s + cs]
                out[name] = zlib.decompress(raw, -15) if meth == 8 else raw
            i = s
        return out


def sheet_paths(p):
    wb = p["xl/workbook.xml"].decode(); rels = p["xl/_rels/workbook.xml.rels"].decode()
    tgt = dict(re.findall(r'Id="(rId\d+)"[^>]*Target="([^"]+)"', rels)) | {a: b for b, a in re.findall(r'Target="([^"]+)"[^>]*Id="(rId\d+)"', rels)}
    return {n.strip(): "xl/" + tgt[r].lstrip("/").replace("xl/", "") for n, r in re.findall(r'<sheet name="([^"]+)"[^>]*r:id="(rId\d+)"', wb)}


def cells(xml):
    for r, body in re.findall(r'<row r="(\d+)"[^>]*>(.*?)</row>', xml, flags=re.S):
        for col, attrs, inner in re.findall(r'<c r="([A-Z]+)\d+"([^>]*?)(?:/>|>(.*?)</c>)', body, flags=re.S):
            yield int(r), col, attrs, inner or ""


def main(src, dst):
    p = parts(src); sp = sheet_paths(p)
    prom = p[sp["PROMEDOS ANALISTAS"]].decode()
    refs = {}
    for _, col, _, inner in cells(prom):
        m = re.search(r"<f[^>]*>PARAMETROS!\$?([A-Z]+)\d+</f>", inner)
        if m and col in "CEGI":
            refs.setdefault(col, m.group(1))
    gya, ntu = [refs["C"], refs["G"]], [refs["E"], refs["I"]]
    print("G&A ←", gya, "· NTU ←", ntu)
    par = p[sp["PARAMETROS"]].decode()
    base = datetime.datetime(1899, 12, 30); rows = {}
    for r, col, attrs, inner in cells(par):
        if r < 11 or 't="s"' in attrs or 't="str"' in attrs:
            continue
        v = re.search(r"<v>([-\d.E]+)</v>", inner)
        if v:
            rows.setdefault(r, {})[col] = float(v.group(1))
    out = []
    for r, x in sorted(rows.items()):
        if "C" not in x:
            continue
        fh = base + datetime.timedelta(days=x["C"]); fh = (fh + datetime.timedelta(minutes=1)).replace(minute=0, second=0, microsecond=0)
        g = [x[c] for c in gya if c in x]; n = [x[c] for c in ntu if c in x]
        if (not g and not n) or fh.year != 2026:   # solo el año 2026 (las lecturas del 31/12/2025 quedarían como periodo «2025»)
            continue
        avg = lambda l: round(sum(l) / len(l), 3) if l else None
        out.append(["2026", fh, fh.replace(hour=0), fh.strftime("%H:%M"), "PISCINA 0005", "Inyección", avg(g), avg(n),
                    x.get(gya[0]), x.get(gya[1]), x.get(ntu[0]), x.get(ntu[1]), fh.strftime("%Y-%m"), 5, 50])
    wb = openpyxl.load_workbook(dst)
    if "hAguaPiscina" in wb.sheetnames:
        del wb["hAguaPiscina"]
    ws = wb.create_sheet("hAguaPiscina", index=wb.sheetnames.index("hAguaDiario") + 1)
    ws.append(["Periodo", "FechaHora", "Fecha", "Hora", "Punto", "Uso", "GYA_ppm", "NTU", "GYA_analista1", "GYA_analista2", "NTU_analista1", "NTU_analista2",
               "Mes", "KPI_GYA", "KPI_NTU"])
    for o in out:
        ws.append(o)
    for c in ("B", "C"):
        for cell in ws[c][1:]:
            cell.number_format = "yyyy-mm-dd hh:mm" if c == "B" else "yyyy-mm-dd"
    wb.save(dst)
    print("hAguaPiscina:", len(out), "lecturas ·", out[0][1], "→", out[-1][1])


if __name__ == "__main__":
    main(*sys.argv[1:3])
