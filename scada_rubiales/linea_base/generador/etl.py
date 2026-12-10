"""Línea base Rubiales CPF-2: convierte los Excel históricos (2020, 2022 Alberta, 2026) en tablas largas limpias."""
import sys, datetime as dt, warnings
import openpyxl, pandas as pd, numpy as np

warnings.filterwarnings("ignore")
IN, OUT = sys.argv[1], sys.argv[2]


def rows(f, sh):
    ws = openpyxl.load_workbook(f"{IN}/{f}.xlsx", read_only=True, data_only=True)[sh]
    return [tuple(r) for r in ws.iter_rows(values_only=True)]


def num(v):
    if isinstance(v, str) and v.strip().upper() in ("T", "TR", "TRAZA", "TRAZAS"):
        return 0.0                      # traza (< 0,05 %): se toma como 0
    if isinstance(v, bool):
        return None
    if isinstance(v, (int, float)) and np.isfinite(v):
        return float(v)
    return None


def flag(v):
    if isinstance(v, str):
        t = v.strip().upper()
        return {"OFF": "Fuera de servicio", "NR": "No reportado", "RTL": "Retrolavado", "-": "Sin muestra", "T": "Traza", "TR": "Traza"}.get(t, t)
    return None


def hora(v):
    if isinstance(v, dt.datetime):
        return v.time()
    if isinstance(v, dt.time):
        return v
    if isinstance(v, (int, float)):
        return (dt.datetime(1900, 1, 1) + dt.timedelta(days=float(v) % 1)).time()
    return None


EQ = ["FWKO 1", "FWKO 2", "FWKO 3", "FWKO 4", "FWKO 5", "TK CABEZA 1", "TK CABEZA 2",
      "TRATADOR ET-0101", "TRATADOR ET-0201", "TRATADOR ET-0001", "TRATADOR ET-0301", "TRATADOR ET-0401", "TRATADOR ET-0501"]
GRUPO = lambda e: "FWKO" if e.startswith("FWKO") else ("TK cabeza" if e.startswith("TK") else "Tratadores")
KPI_BSW = {"FWKO": 25.0, "TK cabeza": 8.0, "Tratadores": 1.5}     # % rebose · FWKO = alerta de entrada a TK cabeza


def reboses_row(out, periodo, fuente, fh, r, starts):
    for e, s in zip(EQ, starts):
        a, em, so, to = (r[s + k] if s + k < len(r) else None for k in range(4))
        vals = [num(x) for x in (a, em, so, to)]
        est = next((flag(x) for x in (a, em, so, to) if flag(x) and flag(x) != "Traza"), None)
        if all(v is None for v in vals) and est in (None, "Sin muestra"):
            continue
        if vals[3] is None and any(v is not None for v in vals[:3]):
            vals[3] = sum(v or 0 for v in vals[:3])
        out.append(dict(Periodo=periodo, Fuente=fuente, FechaHora=fh, Fecha=fh.date(), Hora=fh.strftime("%H:%M"), Equipo=e, Grupo=GRUPO(e),
                        Agua_pct=vals[0], Emulsion_pct=vals[1], Solidos_pct=vals[2], BSW_total_pct=vals[3], Estado=est or "Medido"))


# ------------------------------------------------------------------ crudo: reboses
reb = []
fecha = None
for r in rows("alberta_lab", "SEGUIMIENTO CRUDO")[7:]:
    if isinstance(r[1], dt.datetime):
        fecha = r[1].date()
    h = hora(r[2])
    if fecha is None or h is None:
        continue
    reboses_row(reb, "2022 Alberta", "Seguimiento Laboratorio Ecopetrol Alberta", dt.datetime.combine(fecha, h), r, [3 + 5 * k for k in range(13)])
for r in rows("crudo", "PARAMETROS TTO")[17:]:
    if isinstance(r[3], dt.datetime):
        reboses_row(reb, "2026", "Seguimiento Crudo 2026", r[3], r, [4 + 4 * k for k in range(13)])
reb = pd.DataFrame(reb)
reb["KPI_pct"] = reb["Grupo"].map(KPI_BSW)
reb["Cumple"] = np.where(reb["BSW_total_pct"].isna(), None, np.where(reb["BSW_total_pct"] <= reb["KPI_pct"], "Sí", "No"))
reb["Frac_emulsion"] = np.where(reb["BSW_total_pct"] > 0, reb["Emulsion_pct"] / reb["BSW_total_pct"], np.nan)
reb["Mes"] = pd.to_datetime(reb["Fecha"]).dt.strftime("%Y-%m")

# ------------------------------------------------------------------ crudo: skim tanks (BS&W de la nata recuperada) 2026
SK = ["SKIM 1", "SKIM 2", "SKIM 3", "SKIM 4", "TK-0002 RELEVO"]
sk = []
for r in rows("crudo", "BASE DE DATOS SKIM")[15:]:
    if not isinstance(r[1], dt.datetime):
        continue
    h = hora(r[2]) or dt.time(0, 0)
    fh = dt.datetime.combine(r[1].date(), h)
    for e, s in zip(SK, [4 + 5 * k for k in range(5)]):
        v = [num(r[s + k]) if s + k < len(r) else None for k in range(5)]
        if all(x is None for x in v):
            continue
        if v[3] is None:
            v[3] = sum(x or 0 for x in v[:3])
        sk.append(dict(Periodo="2026", FechaHora=fh, Fecha=fh.date(), Equipo=e, Agua_pct=v[0], Emulsion_pct=v[1], Solidos_pct=v[2], BSW_total_pct=v[3], Gotas=v[4]))
sk = pd.DataFrame(sk)
if len(sk):
    sk["Mes"] = pd.to_datetime(sk["Fecha"]).dt.strftime("%Y-%m")

# ------------------------------------------------------------------ agua 2022: trenes 15–18 (entrada, salida, filtros) cada hora de muestra
LAY = [("Entrada", "GYA_ppm"), ("Entrada", "SST_ppm"), ("Salida", "GYA_ppm"), ("Salida", "SST_ppm"),
       ("Filtro A", "pH"), ("Filtro A", "GYA_ppm"), ("Filtro A", "SST_ppm"), ("Filtro B", "pH"), ("Filtro B", "GYA_ppm"), ("Filtro B", "SST_ppm"),
       ("Filtro C", "pH"), ("Filtro C", "GYA_ppm"), ("Filtro C", "SST_ppm")]
ag = []
fecha = None
for r in rows("alberta_lab", "SEGUIMIENTO AGUA")[5:]:
    if isinstance(r[0], dt.datetime):
        fecha = r[0].date()
    h = hora(r[1])
    if fecha is None or h is None:
        continue
    fh = dt.datetime.combine(fecha, h)
    for k, tren in enumerate([15, 16, 17, 18]):
        rec = {}
        for j, (pt, var) in enumerate(LAY):
            c = 2 + 13 * k + j
            v = num(r[c]) if c < len(r) else None
            rec.setdefault(pt, {})[var] = v
            if v is None and c < len(r) and flag(r[c]):
                rec[pt]["Estado"] = flag(r[c])
        for pt, d in rec.items():
            if all(d.get(x) is None for x in ("GYA_ppm", "SST_ppm", "pH")):
                continue
            ag.append(dict(Periodo="2022 Alberta", FechaHora=fh, Fecha=fecha, Hora=fh.strftime("%H:%M"), Tren=f"TREN {tren}",
                           Uso="Vertimiento" if tren == 15 else "Inyección", Punto=pt, Etapa="Filtros" if pt.startswith("Filtro") else pt,
                           GYA_ppm=d.get("GYA_ppm"), SST_ppm=d.get("SST_ppm"), pH=d.get("pH")))

# marzo 2020 (reportes diarios): filtros de trenes 15–18, G&A y SST
for sh in openpyxl.load_workbook(f"{IN}/alberta_lab.xlsx", read_only=True).sheetnames[4:]:
    R = rows("alberta_lab", sh)
    f = next((v for v in R[1] if isinstance(v, dt.datetime)), None)
    if not f:
        continue
    for var, r0 in (("GYA_ppm", 25), ("SST_ppm", 36)):
        for r in R[r0:r0 + 6]:
            h = hora(r[3])
            if h is None:
                continue
            for k, tren in enumerate([15, 16, 17, 18]):
                for j, lado in enumerate("ABC"):
                    v = num(r[4 + 3 * k + j])
                    if v is None:
                        continue
                    ag.append(dict(Periodo="2020 marzo", FechaHora=dt.datetime.combine(f.date(), h), Fecha=f.date(), Hora=h.strftime("%H:%M"),
                                   Tren=f"TREN {tren}", Uso="Vertimiento" if tren == 15 else "Inyección", Punto=f"Filtro {lado}", Etapa="Filtros",
                                   **{var: v}))
ag = pd.DataFrame(ag)
ag = ag.groupby([c for c in ["Periodo", "FechaHora", "Fecha", "Hora", "Tren", "Uso", "Punto", "Etapa"]], as_index=False, dropna=False).agg(
    {"GYA_ppm": "first", "SST_ppm": "first", "pH": "first"})
ag["Mes"] = pd.to_datetime(ag["Fecha"]).dt.strftime("%Y-%m")
LIM = {"Vertimiento": (1.0, 5.0), "Inyección": (5.0, 5.0)}   # G&A, SST ppm (KPI de la prueba)
ag["KPI_GYA"] = ag["Uso"].map(lambda u: LIM[u][0])
ag["KPI_SST"] = ag["Uso"].map(lambda u: LIM[u][1])

# ------------------------------------------------------------------ agua 2022: volúmenes diarios
vol = []
for r in rows("alberta_lab", "PROMEDIO AGUA")[6:]:
    if isinstance(r[0], dt.datetime):
        vol.append(dict(Periodo="2022 Alberta", Fecha=r[0].date(), Agua_inyectada_CPF2_bbl=num(r[29]), Agua_tratada_CPF1_L36_bbl=num(r[30]),
                        Agua_tratada_CPF2_bbl=num(r[31]), Produccion_crudo_bbl=num(r[32]),
                        GYA_vertimiento_ppm=num(r[25]), SST_vertimiento_ppm=num(r[26]), GYA_inyeccion_ppm=num(r[27]), SST_inyeccion_ppm=num(r[28])))
vol = pd.DataFrame(vol)

# ------------------------------------------------------------------ tanques: puesta a punto 2022
tk = []
for r in rows("alberta_lab", "TANQUES")[9:]:
    if isinstance(r[2], str) and isinstance(r[3], dt.datetime):
        ini, dren, ap = r[3], r[4], r[5]
        tk.append(dict(Periodo="2022 Alberta", Tanque=r[2].strip().upper().replace("300-TK-", "TK-"),
                       Inicio_recibo=ini, Inicio_drenado=dren, A_punto=ap, Fecha=(ap or ini).date(),
                       Horas_drenado_a_punto=((ap - dren).total_seconds() / 3600) if isinstance(ap, dt.datetime) and isinstance(dren, dt.datetime) else None, Horas_recibo_a_punto=((ap - ini).total_seconds() / 3600) if isinstance(ap, dt.datetime) else None,
                       Temperatura_F=num(r[7]), BSW_fiscal_pct=num(r[8])))
tk = pd.DataFrame(tk)
tk.loc[(tk["Horas_drenado_a_punto"] < 0) | (tk["Horas_drenado_a_punto"] > 72), "Horas_drenado_a_punto"] = np.nan

# ------------------------------------------------------------------ química 2020 (reportes diarios de marzo)
# Mismo producto con dos nombres en los reportes (misma ubicación y dosis)
PROD = {"DIRECTO PT 13472": "ROMPEDOR DIRECTO", "COAGU. 3415W": "COAGULANTE", "CARTAFIX NTC": "ROMPEDOR INVERSO"}
qm = []
for sh in openpyxl.load_workbook(f"{IN}/alberta_lab.xlsx", read_only=True).sheetnames[4:]:
    R = rows("alberta_lab", sh)
    f = next((v for v in R[1] if isinstance(v, dt.datetime)), None)
    if not f:
        continue
    for r in R[11:19]:
        if isinstance(r[4], str) and num(r[8]) is not None:
            qm.append(dict(Periodo="2020 marzo", Fecha=f.date(), Producto=PROD.get(r[4].strip().upper(), r[4].strip().upper()), Nombre_reporte=r[4].strip(), Ubicacion=(r[6] or "").strip(), GPD=num(r[8]), PPM=num(r[9])))
qm = pd.DataFrame(qm)


# ------------------------------------------------------------------ línea base (percentiles) para comparar con la prueba 2027
def stats(df, keys, col, kpi=None, sentido="max"):
    g = df.dropna(subset=[col]).groupby(keys)[col]
    out = g.agg(n="count", Media="mean", P10=lambda s: s.quantile(.1), P50="median", P90=lambda s: s.quantile(.9), Max="max").reset_index()
    if kpi is not None:
        k = df.dropna(subset=[col]).assign(_ok=lambda d: (d[col] <= (d[kpi] if isinstance(kpi, str) else kpi)) if sentido == "max" else (d[col] >= kpi))
        out = out.merge(k.groupby(keys)["_ok"].mean().rename("Pct_cumple").reset_index(), on=keys)
    out.insert(len(keys), "Variable", col)
    return out


lb = [stats(reb, ["Periodo", "Grupo", "Equipo"], "BSW_total_pct", "KPI_pct"),
      stats(reb, ["Periodo", "Grupo", "Equipo"], "Emulsion_pct"),
      stats(reb, ["Periodo", "Grupo", "Equipo"], "Agua_pct"),
      stats(ag, ["Periodo", "Uso", "Tren", "Etapa"], "GYA_ppm", "KPI_GYA"),
      stats(ag, ["Periodo", "Uso", "Tren", "Etapa"], "SST_ppm", "KPI_SST")]
if len(sk):
    lb.append(stats(sk.assign(Grupo="Skim"), ["Periodo", "Grupo", "Equipo"], "BSW_total_pct"))
if len(tk):
    lb.append(stats(tk.assign(Grupo="Almacenamiento"), ["Periodo", "Grupo", "Tanque"], "Horas_drenado_a_punto", 12.0))
    lb.append(stats(tk.assign(Grupo="Almacenamiento"), ["Periodo", "Grupo", "Tanque"], "BSW_fiscal_pct", 0.5))
lb = pd.concat(lb, ignore_index=True)

tables = {"hReboses": reb, "hSkimNata": sk, "hAguaTrenes": ag, "hAguaDiario": vol, "hTanquesPuntoAPunto": tk, "hQuimica2020": qm, "LineaBase": lb}
with pd.ExcelWriter(f"{OUT}/Linea_Base_Rubiales.xlsx", engine="openpyxl") as xw:
    for n, d in tables.items():
        d.to_excel(xw, sheet_name=n, index=False)
for n, d in tables.items():
    d.to_csv(f"{OUT}/{n}.csv", index=False)
    print(n, d.shape, (d["Periodo"].value_counts().to_dict() if "Periodo" in d else ""))
