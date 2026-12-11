"""Réplica en Python de LB_Bandas + LB_Alertas (consultas M) para revisar la lógica. Simulación: oct–nov 2026 hace de 'prueba'."""
import sys, pandas as pd, numpy as np
d = pd.read_csv(sys.argv[1], parse_dates=["Fecha"])
corte = pd.Timestamp(sys.argv[2])
d["Fase"] = np.where(d.Fecha >= corte, "Prueba", "Histórico")
H, P = d[d.Fase == "Histórico"], d[d.Fase == "Prueba"]
def pct(v, p):
    s = np.sort(v); n = len(s); pos = p * (n - 1); lo, hi = int(np.floor(pos)), int(np.ceil(pos)); return s[lo] + (s[hi] - s[lo]) * (pos - lo)
B = {k: dict(P10=pct(g.Valor.values, .1), P50=pct(g.Valor.values, .5), P90=pct(g.Valor.values, .9), mayor=g["Mejor si"].iloc[0] == "Mayor") for k, g in H.groupby("Clave")}
out = []
for k, f in P.sort_values("Fecha").groupby("Clave"):
    b = B.get(k); h = H[H.Clave == k].sort_values("Fecha"); hv = h.Valor.values; hf = h.Fecha.values
    hd = [None] + [hv[i] - hv[i-1] if (hf[i] - hf[i-1]) / np.timedelta64(1, "D") <= 3 else None for i in range(1, len(hv))]
    esc = 1 if b is None or b["P90"] == b["P10"] else abs(b["P90"] - b["P10"]); racha = 0; fr = f.reset_index(drop=True)
    for i, r in fr.iterrows():
        v = r.Valor; dd = None if i == 0 or (r.Fecha - fr.Fecha[i-1]).days > 3 else v - fr.Valor[i-1]
        peor = b is not None and (v < b["P10"] if b["mayor"] else v > b["P90"]); mejor = b is not None and (v > b["P90"] if b["mayor"] else v < b["P10"])
        fuera = pd.notna(r.KPI) and v > r.KPI; racha = racha + 1 if peor else 0
        nivel = 3 if (fuera and peor) or racha >= 3 else 2 if (fuera or peor) else 0 if mejor else 1
        dist = [((hv[j] - v) / esc) ** 2 + (0 if dd is None or hd[j] is None else ((hd[j] - dd) / esc) ** 2) for j in range(len(hv))]
        j = int(np.argmin(dist)) if dist else None
        sig = hv[j + 1] if j is not None and j + 1 < len(hv) and (hf[j + 1] - hf[j]) / np.timedelta64(1, "D") <= 3 else None
        out.append(dict(Fecha=r.Fecha.date(), Punto=r.Punto, Variable=r.Variable, Valor=round(v, 2), P10=b and round(b["P10"], 2), P90=b and round(b["P90"], 2),
                        KPI=r.KPI, Nivel=nivel, Racha=racha, Similar=None if j is None else f"{pd.Timestamp(hf[j]).date()} ({h.Periodo.values[j]}, {hv[j]:.2f})",
                        Siguiente=None if sig is None else round(sig, 2)))
o = pd.DataFrame(out)
print(o.Nivel.value_counts().sort_index().rename({0: "mejor", 1: "similar", 2: "alerta", 3: "crítico"}))
print(o[o.Variable == "BSW %"].groupby("Punto").Nivel.agg(["mean", "max", "count"]).round(2))
print(o[(o.Punto == "TK CABEZA 1") & (o.Variable == "BSW %")].tail(8).to_string())
