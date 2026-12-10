"""Tablero HTML de línea base (2020 · 2022 Alberta · 2026) para comparar con la prueba de campo 2027."""
import sys, json
import pandas as pd, numpy as np

D, OUT = sys.argv[1], sys.argv[2]
reb = pd.read_csv(f"{D}/hReboses.csv", parse_dates=["FechaHora"])
sk = pd.read_csv(f"{D}/hSkimNata.csv", parse_dates=["FechaHora"])
ag = pd.read_csv(f"{D}/hAguaTrenes.csv", parse_dates=["FechaHora"])
vol = pd.read_csv(f"{D}/hAguaDiario.csv")
tk = pd.read_csv(f"{D}/hTanquesPuntoAPunto.csv")
qm = pd.read_csv(f"{D}/hQuimica2020.csv")
lb = pd.read_csv(f"{D}/LineaBase.csv")

r2 = lambda v: None if v is None or (isinstance(v, float) and not np.isfinite(v)) else round(float(v), 3)
EQ = ["FWKO 1", "FWKO 2", "FWKO 3", "FWKO 4", "FWKO 5", "TK CABEZA 1", "TK CABEZA 2",
      "TRATADOR ET-0001", "TRATADOR ET-0101", "TRATADOR ET-0201", "TRATADOR ET-0301", "TRATADOR ET-0401", "TRATADOR ET-0501"]
KPI = {"FWKO": 25, "TK cabeza": 8, "Tratadores": 1.5}

# ---- crudo
bands = []
for (per, eq), g in reb.dropna(subset=["BSW_total_pct"]).groupby(["Periodo", "Equipo"]):
    s = g["BSW_total_pct"]
    bands.append(dict(p=per, e=eq, g=g["Grupo"].iloc[0], n=int(len(s)), p10=r2(s.quantile(.1)), p50=r2(s.median()), p90=r2(s.quantile(.9)),
                      ok=r2((s <= g["KPI_pct"]).mean()), ag=r2(g["Agua_pct"].mean()), em=r2(g["Emulsion_pct"].mean()), so=r2(g["Solidos_pct"].mean())))
daily = (reb.dropna(subset=["BSW_total_pct"]).assign(F=lambda d: d["FechaHora"].dt.strftime("%Y-%m-%d"))
         .groupby(["Periodo", "Equipo", "F"])["BSW_total_pct"].median().reset_index())
dser = {f"{p}|{e}": [[f, r2(v)] for f, v in zip(g["F"], g["BSW_total_pct"])] for (p, e), g in daily.groupby(["Periodo", "Equipo"])}
hourly = (reb.dropna(subset=["BSW_total_pct"]).groupby(["Periodo", "Grupo", "Hora"])["BSW_total_pct"].median().reset_index())
hser = {f"{p}|{gr}": [[h, r2(v)] for h, v in zip(g["Hora"], g["BSW_total_pct"])] for (p, gr), g in hourly.groupby(["Periodo", "Grupo"])}
monthly = (reb.dropna(subset=["BSW_total_pct"]).query("Periodo == '2026'").groupby(["Grupo", "Mes"])
           .agg(p50=("BSW_total_pct", "median"), ok=("Cumple", lambda s: (s == "Sí").mean()), fe=("Frac_emulsion", "mean")).reset_index())
mser = {gr: [[m, r2(a), r2(b), r2(c)] for m, a, b, c in zip(g["Mes"], g["p50"], g["ok"], g["fe"])] for gr, g in monthly.groupby("Grupo")}
skm = sk.groupby(["Equipo", "Mes"])["BSW_total_pct"].median().reset_index()
sser = {e: [[m, r2(v)] for m, v in zip(g["Mes"], g["BSW_total_pct"])] for e, g in skm.groupby("Equipo")}
tanks = [dict(t=r.Tanque, f=str(r.Fecha), h=r2(r.Horas_drenado_a_punto), hr=r2(r.Horas_recibo_a_punto), T=r2(r.Temperatura_F), b=r2(r.BSW_fiscal_pct))
         for r in tk.itertuples() if pd.notna(r.BSW_fiscal_pct)]

# ---- agua
prof = []
for (per, tren, uso, et), g in ag.groupby(["Periodo", "Tren", "Uso", "Etapa"]):
    prof.append(dict(p=per, t=tren, u=uso, e=et, gya=r2(g["GYA_ppm"].median()), sst=r2(g["SST_ppm"].median()),
                     ogya=r2((g["GYA_ppm"].dropna() <= g["KPI_GYA"].iloc[0]).mean()) if g["GYA_ppm"].notna().any() else None,
                     osst=r2((g["SST_ppm"].dropna() <= g["KPI_SST"].iloc[0]).mean()) if g["SST_ppm"].notna().any() else None,
                     n=int(g["GYA_ppm"].notna().sum())))
vols = vol.sort_values("Fecha").to_dict("records")
vols = [{k: (r2(v) if isinstance(v, (int, float)) else v) for k, v in r.items()} for r in vols]
qmt = (qm.groupby(["Producto", "Ubicacion"]).agg(GPD=("GPD", "mean"), PPM=("PPM", "mean"), dias=("Fecha", "nunique")).reset_index()
       .round(1).to_dict("records"))
lbt = lb.copy()
lbt["Elemento"] = lbt["Equipo"].fillna(lbt["Tren"].fillna("") + " " + lbt["Etapa"].fillna("")).fillna(lbt["Tanque"])
lbt.loc[lbt["Tanque"].notna(), "Elemento"] = lbt["Tanque"]
lbt["Area"] = np.where(lbt["Variable"].isin(["GYA_ppm", "SST_ppm"]), "Agua", "Crudo")
lbt = lbt[["Area", "Periodo", "Elemento", "Variable", "n", "Media", "P10", "P50", "P90", "Max", "Pct_cumple"]].round(3)
lbrows = json.loads(lbt.to_json(orient="records"))

data = dict(bands=bands, dser=dser, hser=hser, mser=mser, sser=sser, tanks=tanks, prof=prof, vols=vols, qm=qmt, lb=lbrows, EQ=EQ, KPI=KPI,
            rng=dict(r22=[str(reb.query("Periodo=='2022 Alberta'")["Fecha"].min()), str(reb.query("Periodo=='2022 Alberta'")["Fecha"].max())],
                     r26=[str(reb.query("Periodo=='2026'")["Fecha"].min()), str(reb.query("Periodo=='2026'")["Fecha"].max())],
                     a22=[str(ag.query("Periodo=='2022 Alberta'")["Fecha"].min()), str(ag.query("Periodo=='2022 Alberta'")["Fecha"].max())]))
js = json.dumps(data, ensure_ascii=False, separators=(",", ":"), allow_nan=False).replace("</", "<\\/")
html = open(sys.argv[3], encoding="utf-8").read().replace("/*__DATA__*/", js)
open(OUT, "w", encoding="utf-8").write(html)
print(len(html))
