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
sc = pd.read_csv(f"{D}/_schema.csv"); sc = sc[~sc.TableName.str.startswith("LB_")]
rows = []
for n, t in out.items():
    t.to_csv(f"{D}/{n}.csv", index=False)
    for c in t.columns:
        k = t[c].dtype
        rows.append((n, c, "datetime64[ns]" if "datetime" in str(k) else "Float64" if k.kind == "f" else "Int64" if k.kind in "iu" else "string"))
    print(n, len(t))
pd.concat([sc, pd.DataFrame(rows, columns=sc.columns)]).to_csv(f"{D}/_schema.csv", index=False)
