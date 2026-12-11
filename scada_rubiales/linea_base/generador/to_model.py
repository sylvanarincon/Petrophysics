"""Genera data/LB_*.csv (mismas columnas que las consultas M) y agrega su esquema a _schema.csv."""
import sys, pandas as pd, numpy as np
H, D = sys.argv[1], sys.argv[2]
def eq(t):
    t = str(t).upper().replace("REBOSE ", "").replace("TRATADOR ", "")
    return "ET-" + t[3:] if t.startswith("ET ") else t
ORD = ["FWKO 1","FWKO 2","FWKO 3","FWKO 4","FWKO 5","TK CABEZA 1","TK CABEZA 2","ET-0101","ET-0201","ET-0001","ET-0301","ET-0401","ET-0501"]
r = pd.read_csv(f"{H}/hReboses.csv")
r = pd.DataFrame({"Periodo": r.Periodo, "Fecha": pd.to_datetime(r.Fecha), "Hora": r.Hora.astype(str).str[:5], "Equipo": r.Equipo.map(eq),
                  "Agua_pct": r.Agua_pct, "Emulsion_pct": r.Emulsion_pct, "Solidos_pct": r.Solidos_pct, "BSW_pct": r.BSW_total_pct}).dropna(subset=["BSW_pct"])
r["Grupo"] = np.where(r.Equipo.str.startswith("FWKO"), "FWKO", np.where(r.Equipo.str.startswith("TK"), "TK cabeza", "Tratadores"))
r["KPI_pct"] = r.Grupo.map({"FWKO": 25, "TK cabeza": 8, "Tratadores": 1.5})
r["Cumple_pct"] = np.where(r.BSW_pct <= r.KPI_pct, 100, 0)
r["Emulsion_de_BSW_pct"] = np.where(r.BSW_pct > 0, 100 * r.Emulsion_pct / r.BSW_pct, np.nan)
r["Mes"] = r.Fecha.dt.strftime("%Y-%m"); r["Mes del año"] = r.Fecha.dt.month; r["Orden equipo"] = r.Equipo.map(lambda e: ORD.index(e) + 1 if e in ORD else 0)
a = pd.read_csv(f"{H}/hAguaTrenes.csv")
a = pd.DataFrame({"Periodo": a.Periodo, "Fecha": pd.to_datetime(a.Fecha), "Hora": a.Hora.astype(str).str[:5], "Tren": a.Tren, "Punto": a.Punto,
                  "Etapa": a.Etapa.map({"Entrada": "1 Entrada DAF", "Salida": "2 Salida DAF", "Filtros": "3 Filtros"}), "GYA_ppm": a.GYA_ppm, "SST_ppm": a.SST_ppm})
a["Uso"] = np.where(a.Tren == "TREN 15", "Vertimiento", "Inyección"); a["KPI_GYA"] = np.where(a.Uso == "Vertimiento", 1, 5); a["KPI_SST"] = 5
a["Cumple_GYA_pct"] = np.where(a.GYA_ppm.isna(), np.nan, np.where(a.GYA_ppm <= a.KPI_GYA, 100, 0))
a["Cumple_SST_pct"] = np.where(a.SST_ppm.isna(), np.nan, np.where(a.SST_ppm <= a.KPI_SST, 100, 0)); a["Mes"] = a.Fecha.dt.strftime("%Y-%m")
out = {"LB_Reboses": r, "LB_Agua": a}
for name, src, dates in [("LB_AguaDiario", "hAguaDiario", ["Fecha"]), ("LB_Tanques", "hTanquesPuntoAPunto", ["Fecha", "Inicio_recibo", "Inicio_drenado", "A_punto"]),
                         ("LB_Skim", "hSkimNata", ["Fecha", "FechaHora"]), ("LB_Quimica2020", "hQuimica2020", ["Fecha"]), ("LB_Resumen", "LineaBase", [])]:
    t = pd.read_csv(f"{H}/{src}.csv")
    for c in dates: t[c] = pd.to_datetime(t[c])
    out[name] = t
# ---- LB_Diario / LB_Bandas / LB_Alertas (misma lógica que las consultas M; aquí solo histórico)
g = r.groupby(["Periodo", "Fecha", "Equipo"]).agg(Grupo=("Grupo", "first"), BSW=("BSW_pct", "median"), Emul=("Emulsion_pct", "mean"),
                                                 Agua=("Agua_pct", "mean"), KPI=("KPI_pct", "max"), n=("BSW_pct", "size")).reset_index()
L = []
for var, col, k in [("BSW %", "BSW", True), ("Emulsión %", "Emul", False), ("Agua libre %", "Agua", False)]:
    L.append(pd.DataFrame({"Area": "Crudo", "Grupo": g.Grupo, "Punto": g.Equipo, "Variable": var, "Periodo": g.Periodo, "Fecha": g.Fecha,
                           "Valor": g[col], "KPI": g.KPI if k else np.nan, "n": g.n}))
ga = a.groupby(["Periodo", "Fecha", "Tren", "Etapa"]).agg(Uso=("Uso", "first"), GYA=("GYA_ppm", "median"), SST=("SST_ppm", "median"),
                                                         KG=("KPI_GYA", "max"), n=("Uso", "size")).reset_index()
corto = ga.Etapa.map({"1 Entrada DAF": "Entrada DAF", "2 Salida DAF": "Salida DAF", "3 Filtros": "Filtros"})
fil = ga.Etapa == "3 Filtros"
L.append(pd.DataFrame({"Area": "Agua", "Grupo": ga.Uso, "Punto": ga.Tren + " · " + corto, "Variable": "G&A ppm", "Periodo": ga.Periodo, "Fecha": ga.Fecha,
                       "Valor": ga.GYA, "KPI": np.where(fil, ga.KG, np.nan), "n": ga.n}))
L.append(pd.DataFrame({"Area": "Agua", "Grupo": ga.Uso, "Punto": ga.Tren + " · " + corto, "Variable": "SST ppm", "Periodo": ga.Periodo, "Fecha": ga.Fecha,
                       "Valor": ga.SST, "KPI": np.where(fil, 5.0, np.nan), "n": ga.n}))
pv = ga.pivot_table(index=["Periodo", "Fecha", "Tren"], columns="Etapa", values="GYA", aggfunc="max").reset_index()
us = ga.groupby(["Periodo", "Fecha", "Tren"]).Uso.first().reset_index()
pv = pv.merge(us, on=["Periodo", "Fecha", "Tren"])
if "1 Entrada DAF" in pv and "2 Salida DAF" in pv:
    rem = np.where(pv["1 Entrada DAF"] > 0, 100 * (1 - pv["2 Salida DAF"] / pv["1 Entrada DAF"]), np.nan)
    L.append(pd.DataFrame({"Area": "Agua", "Grupo": pv.Uso, "Punto": pv.Tren + " · DAF", "Variable": "Remoción G&A DAF %", "Periodo": pv.Periodo,
                           "Fecha": pv.Fecha, "Valor": rem, "KPI": np.nan, "n": 1}))
d = pd.concat(L).dropna(subset=["Valor"])
d["Fase"] = np.where(d.Periodo.str.startswith("Prueba"), "Prueba", "Histórico")
d["Clave"] = d.Area + " | " + d.Punto + " | " + d.Variable
d["Mejor si"] = np.where(d.Variable.str.startswith("Remoción"), "Mayor", "Menor")
d["Mes del año"] = d.Fecha.dt.month
d["Fecha comparable"] = pd.to_datetime("2000-" + d.Fecha.dt.strftime("%m-%d"))
d["Dentro_KPI_pct"] = np.where(d.KPI.isna(), np.nan, np.where(d.Valor <= d.KPI, 100.0, 0.0))
out["LB_Diario"] = d
h = d[d.Fase == "Histórico"]
def band(x):
    v = x.Valor; k = x.Dentro_KPI_pct.dropna(); mayor = x["Mejor si"].iloc[0] == "Mayor"
    return pd.Series({"Area": x.Area.iloc[0], "Grupo": x.Grupo.iloc[0], "Punto": x.Punto.iloc[0], "Variable": x.Variable.iloc[0], "Mejor si": x["Mejor si"].iloc[0],
                      "Dias": len(v), "P10": v.quantile(.1), "P25": v.quantile(.25), "P50": v.quantile(.5), "P75": v.quantile(.75), "P90": v.quantile(.9),
                      "Media": v.mean(), "Desv": v.std(), "Min": v.min(), "Max": v.max(), "KPI": x.KPI.max(), "Pct_dias_KPI": k.mean() if len(k) else np.nan,
                      "Periodos": ", ".join(sorted(x.Periodo.unique())), "Fecha peor dia": x.loc[v.idxmin() if mayor else v.idxmax(), "Fecha"]})
b = h.reset_index(drop=True).groupby("Clave").apply(band, include_groups=False).reset_index()
out["LB_Bandas"] = b
cols = ["Clave", "Area", "Grupo", "Punto", "Variable", "Periodo", "Fecha", "Valor", "Cambio diario", "KPI", "P10", "P50", "P90", "Percentil histórico", "Nivel",
        "Estado", "Racha", "Día histórico similar", "Periodo similar", "Valor similar", "Valor siguiente", "Comportamiento similar"]
al = pd.DataFrame({c: pd.Series(dtype="datetime64[ns]" if c in ("Fecha", "Día histórico similar") else "Int64" if c in ("Nivel", "Racha")
                                else "float64" if c in ("Valor", "Cambio diario", "KPI", "P10", "P50", "P90", "Percentil histórico", "Valor similar", "Valor siguiente")
                                else "string") for c in cols})
out["LB_Alertas"] = al
t = out["LB_Tanques"]
t["Evento"] = t.Tanque + " · " + pd.to_datetime(t.A_punto).dt.strftime("%d/%m/%Y %H:%M")
t["Cumple_pct"] = np.where((t.Horas_drenado_a_punto <= 12) & (t.BSW_fiscal_pct <= .5), 100.0, 0.0)
for n_, t_ in out.items():
    print(n_, len(t_))
sc = pd.read_csv(f"{D}/_schema.csv"); sc = sc[~sc.TableName.str.startswith("LB_")]
rows = []
for n, t in out.items():
    t.to_csv(f"{D}/{n}.csv", index=False)
    for c in t.columns:
        k = t[c].dtype
        rows.append((n, c, "datetime64[ns]" if "datetime" in str(k) else "Float64" if k.kind == "f" else "Int64" if (k.kind in "iu" or str(k) == "Int64") else "string"))
    print(n, len(t))
pd.concat([sc, pd.DataFrame(rows, columns=sc.columns)]).to_csv(f"{D}/_schema.csv", index=False)
