"""Paneles de análisis por equipo para el HTML (datos diarios de la fase Prueba)."""
import math
import pandas as pd


def _c(v, d=2):
    if v is None or (isinstance(v, float) and math.isnan(v)):
        return None
    return round(float(v), d)


def daily(df, col, dates, how="mean"):
    if df is None or df.empty:
        return [None] * len(dates)
    g = df.groupby("Fecha")[col]
    g = g.mean() if how == "mean" else g.sum()
    return [_c(g.get(d)) for d in dates]


def M(s):
    s = s.dropna()
    return None if s.empty else _c(s.mean())


def ppm_series(hp, sistema, dates):
    d = hp[(hp["Sistema"] == sistema) & (hp["Carga [BPD]"] > 0)]
    real = d.set_index("Fecha")["PPM resultante"]; obj = d.set_index("Fecha")["PPM objetivo"]
    return [_c(real.get(x)) for x in dates], [_c(obj.get(x)) for x in dates]


def ch(t, x, series, kpi=(), typ="line", log=False):
    return {"t": t, "type": typ, "x": x, "s": [{"n": n, "v": v} for n, v in series], "kpi": [list(k) for k in kpi], "log": log}


def st_max(v, lim):
    if v is None:
        return "nd"
    return "ok" if v <= 0.85 * lim else ("warn" if v <= lim else "alm")


def build(T, d0="2026-10-01", d1="2026-11-18"):
    f = lambda df: df[(df["Fecha"] >= d0) & (df["Fecha"] <= d1)].copy()
    hp, hpa, reb, cc, ca, pa, pc, rt = [f(T[k]) for k in ["Historico_PPM", "Historico_PPM_Agua", "Reboses", "Calidad_Crudo", "Calidad_Agua", "Produccion_Agua", "Produccion_Crudo", "Retrolavados"]]
    pcr, itq, isk, psk, ses = [f(T[k]) for k in ["tPerfilCrudo", "tInterfasesTanques", "tInterfasesSkim", "tPerfilSkim", "tSkimES"]]
    rd, rda, dp, dpa = f(T["Registro_Diario"]), f(T["Registro_Diario_Agua"]), T["Dim_Puntos"], T["Dim_Puntos_Agua"]
    D = sorted(set(reb["Fecha"]) | set(hp["Fecha"]) | set(ca["Fecha"]))
    out = {}

    # ----------------------------------------------------------------- CRUDO
    cr = {}
    for i in range(1, 6):
        r = reb[reb["Equipo"] == f"REBOSE FWKO {i}"]
        rr, ro = ppm_series(hp, f"ENTRADA FWKO {i}", D); ar, ao = ppm_series(hp, f"ENTRADA FWKO {i} (AE)", D)
        b = M(r["BSW"])
        cr[f"FWKO {i}"] = {"kpis": [["BSW salida", b, "%", st_max(b, 25)], ["Emulsión", M(r["Emulsión"]), "%", "ok"], ["Sólidos", M(r["Sólidos"]), "%", "ok"],
                                    ["RD real / obj.", f"{_c(M(pd.Series(rr)),1)} / {_c(M(pd.Series(ro)),1)}", "ppm", "ok"]],
                           "charts": [ch("BSW, emulsión y sólidos a la salida (%)", D, [("BSW", daily(r, "BSW", D)), ("Emulsión", daily(r, "Emulsión", D)), ("Sólidos", daily(r, "Sólidos", D))]),
                                      ch("Rompedor directo: ppm real vs objetivo", D, [("ppm real", rr), ("ppm objetivo", ro)]),
                                      ch("Antiespumante: ppm real vs objetivo", D, [("ppm real", ar), ("ppm objetivo", ao)])]}
    r = reb[reb["Equipo"] == "REBOSE TK CABEZA 1"]; p = pcr[pcr["Tanque"] == "TK CABEZA 1"]; it = itq[itq["Tanque"] == "TK CABEZA 1"]
    rr, ro = ppm_series(hp, "ENTRADA TANQUE DE CABEZA 1", D)
    lvl = lambda n: daily(p[p["Nivel muestreo"] == n], "BSW (%)", D)
    cr["TK CABEZA 1"] = {"kpis": [["BSW rebose", M(r["BSW"]), "%", st_max(M(r["BSW"]), 8)], ["Emulsión", M(r["Emulsión"]), "%", "ok"],
                                  ["Colchón de agua", M(it["Colchón de agua (ft)"]), "ft", "ok"], ["Emulsión en tanque", M(it["Espesor emulsión (in)"]), "in", "ok"]],
                         "charts": [ch("BSW de rebose (%)", D, [("BSW", daily(r, "BSW", D)), ("Emulsión", daily(r, "Emulsión", D))]),
                                    ch("Perfil: BSW tope, medio y fondo (%)", D, [("Tope", lvl("Tope")), ("Medio", lvl("Medio")), ("Fondo", lvl("Fondo"))], [(0.5, "KPI 0,5 %")]),
                                    ch("Interfases: colchón de agua (ft) y emulsión (in)", D, [("Colchón ft", daily(it, "Colchón de agua (ft)", D)), ("Emulsión in", daily(it, "Espesor emulsión (in)", D))]),
                                    ch("Rompedor: ppm real vs objetivo", D, [("ppm real", rr), ("ppm objetivo", ro)])]}
    cr["TK CABEZA 2"] = {"off": "TK Cabeza 2 fuera de servicio"}
    tr, tro = ppm_series(hp, "ENTRADA TRATADORES", D)
    for nm in ["0001", "0101", "0201", "0301"]:
        r = reb[reb["Equipo"] == f"REBOSE TRATADOR ET {nm}"]; b = M(r["BSW"])
        cr[f"ET-{nm}"] = {"kpis": [["BSW salida", b, "%", st_max(b, 1.5)], ["Emulsión", M(r["Emulsión"]), "%", "ok"], ["Sólidos", M(r["Sólidos"]), "%", "ok"],
                                   ["RD tratadores", _c(M(pd.Series(tr)), 1), "ppm", "ok"]],
                          "charts": [ch("BSW, emulsión y sólidos a la salida (%)", D, [("BSW", daily(r, "BSW", D)), ("Emulsión", daily(r, "Emulsión", D)), ("Sólidos", daily(r, "Sólidos", D))], [(0.5, "KPI fiscal 0,5 %")]),
                                     ch("BSW por hora (%)", list(r.sort_values("FechaHora")["FechaHora"].str[5:16]), [("BSW", [_c(x) for x in r.sort_values("FechaHora")["BSW"]])]),
                                     ch("Rompedor a tratadores: ppm real vs objetivo", D, [("ppm real", tr), ("ppm objetivo", tro)])]}
    for nm in ["0401", "0501"]:
        cr[f"ET-{nm}"] = {"off": f"Tratador ET-{nm} fuera de línea"}
    for tk in ["TK-103", "TK-203", "TK-303"]:
        c = cc[cc["Punto de muestra"] == tk].sort_values("Fecha"); p = pcr[pcr["Tanque"] == tk]; it = itq[itq["Tanque"] == tk]
        rec = list(c["Fecha"].astype(str).str[5:10])
        lvl = lambda n, p=p: daily(p[p["Nivel muestreo"] == n], "BSW (%)", D)
        b, bc, pp = M(c["BSW"]), M(c["BSW cliente"]), M(c["Tiempo puesta a punto [h]"])
        cr[tk] = {"kpis": [["BSW laboratorio", b, "%", st_max(b, 0.5)], ["BSW cliente", bc, "%", st_max(bc, 0.5)], ["Emulsión", M(p["Emulsión (%)"]), "%", "ok"],
                           ["T. fiscalización", pp, "h", st_max(pp, 12)], ["Llenado", M(c["Tiempo llenado [h]"]), "h", "ok"], ["Drenado", M(c["Horas drenado"]), "h", "ok"]],
                  "charts": [ch("Fiscalización por recibo: BSW laboratorio vs cliente (%)", rec, [("BSW lab", [_c(x) for x in c["BSW"]]), ("BSW cliente", [_c(x) for x in c["BSW cliente"]])], [(0.5, "KPI 0,5 %")]),
                             ch("Tiempos por recibo: llenado y puesta a punto (h)", rec, [("Llenado", [_c(x, 1) for x in c["Tiempo llenado [h]"]]), ("Fiscalización", [_c(x, 1) for x in c["Tiempo puesta a punto [h]"]])], [(12, "KPI 12 h")], "bar"),
                             ch("Perfil: BSW tope, medio y fondo (%)", D, [("Tope", lvl("Tope")), ("Medio", lvl("Medio")), ("Fondo", lvl("Fondo"))], [(0.5, "KPI 0,5 %")]),
                             ch("Interfases: colchón de agua (ft) y emulsión (in)", D, [("Colchón ft", daily(it, "Colchón de agua (ft)", D)), ("Emulsión in", daily(it, "Espesor emulsión (in)", D))])]}
    out["crudo"] = cr

    # ----------------------------------------------------------------- AGUA
    ag = {}
    q = lambda pts, col: daily(ca[ca["Punto de muestra"].isin(pts)], col, D)
    for i in range(1, 6):
        e, s_ = f"ENTRADA AGUA FWKO {i}", f"SALIDA AGUA FWKO {i}"
        ri, rio = ppm_series(hpa, f"ENTRADA FWKO {i} (RI)", D); ro, roo = ppm_series(hpa, f"SALIDA FWKO {i} (RI)", D)
        w = pa[pa["Corriente"] == f"Agua FWKO {i}"]
        ag[f"FWKO {i}"] = {"kpis": [["O/W entrada", M(ca.loc[ca["Punto de muestra"] == e, "O/W [ppm]"]), "ppm", "ok"], ["O/W salida", M(ca.loc[ca["Punto de muestra"] == s_, "O/W [ppm]"]), "ppm", "ok"],
                                    ["Agua", M(w["Valor"]), "BWPD", "ok"], ["RI ent. / sal.", f"{_c(M(pd.Series(ri)),3)} / {_c(M(pd.Series(ro)),3)}", "ppm", "ok"]],
                           "charts": [ch("O/W entrada vs salida (ppm)", D, [("Entrada", q([e], "O/W [ppm]")), ("Salida", q([s_], "O/W [ppm]"))]),
                                      ch("SST entrada vs salida (ppm)", D, [("Entrada", q([e], "TSS [ppm]")), ("Salida", q([s_], "TSS [ppm]"))]),
                                      ch("Rompedor inverso: ppm real entrada y salida vs objetivo", D, [("Entrada", ri), ("Salida", ro), ("Objetivo", rio)]),
                                      ch("Agua separada (BWPD)", D, [("BWPD", daily(w, "Valor", D))], (), "bar")]}
    for k in range(1, 5):
        sk = f"SKIM {k}"; i2 = isk[isk["Skim"] == sk]; p2 = psk[psk["Skim"] == sk]; s2 = ses[ses["Skim"] == sk]
        lv = lambda n, p2=p2: daily(p2[p2["Nivel muestreo"] == n], "O/W (ppm)", D)
        ag[sk] = {"kpis": [["O/W salida", M(ca.loc[ca["Punto de muestra"] == sk, "O/W [ppm]"]), "ppm", st_max(M(ca.loc[ca["Punto de muestra"] == sk, "O/W [ppm]"]), 150)],
                           ["Nata", M(i2["Nata total (in)"]), "in", "ok"], ["Aceite libre", M(i2["Aceite libre (in)"]), "in", "ok"], ["Lodos", M(i2["Altura de lodos (ft)"]), "ft", "ok"]],
                  "charts": [ch("O/W entrada vs salida (ppm)", D, [("Entrada", daily(s2, "O/W entrada (ppm)", D)), ("Salida", daily(s2, "O/W salida (ppm)", D))]),
                             ch("Perfil vertical de O/W: tope, medio, fondo (ppm)", D, [("Tope", lv("Tope")), ("Medio", lv("Medio")), ("Fondo", lv("Fondo"))], (), "line", True),
                             ch("Nata: aceite libre, emulsión y total (in)", D, [("Aceite", daily(i2, "Aceite libre (in)", D)), ("Emulsión", daily(i2, "Emulsión (in)", D)), ("Nata total", daily(i2, "Nata total (in)", D))])]}
    for tr_ in range(15, 24):
        e, s_ = f"ENTRADA TREN {tr_}", f"SALIDA TREN {tr_}"
        ser = {}
        for ab in ["CO", "FL", "CL"]:
            ser[ab] = ppm_series(hpa, f"TREN {tr_} ({ab})", D)
        ow = M(ca.loc[ca["Punto de muestra"] == s_, "O/W [ppm]"])
        ag[f"TREN {tr_}"] = {"kpis": [["O/W salida", ow, "ppm", st_max(ow, 30)], ["SST salida", M(ca.loc[ca["Punto de muestra"] == s_, "TSS [ppm]"]), "ppm", "ok"],
                                      ["NTU salida", M(ca.loc[ca["Punto de muestra"] == s_, "NTU"]), "NTU", "ok"]],
                             "charts": [ch("O/W a la salida del tren (ppm)", D, [("Salida", q([s_], "O/W [ppm]")), ("Entrada", q([e], "O/W [ppm]"))]),
                                        ch("SST y NTU a la salida", D, [("SST ppm", q([s_], "TSS [ppm]")), ("NTU", q([s_], "NTU"))]),
                                        ch("Química: ppm real (CO, FL, CL)", D, [("Coagulante", ser["CO"][0]), ("Floculante", ser["FL"][0]), ("Clarificador", ser["CL"][0])]),
                                        ch("Referencias: ppm objetivo (CO, FL, CL)", D, [("Coagulante", ser["CO"][1]), ("Floculante", ser["FL"][1]), ("Clarificador", ser["CL"][1])])]}
    for tr_ in range(14, 22):
        pts = [f"FILTRO {l} TREN {tr_}" for l in "ABC"]; r = rt[rt["Tren"] == f"TREN {tr_}"].sort_values("FechaHora")
        ag[f"FILTROS TREN {tr_}"] = {"kpis": [["NTU salida", M(ca.loc[ca["Punto de muestra"].isin(pts), "NTU"]), "NTU", "ok"], ["Retrolavados", len(r), "", "ok"],
                                              ["ΔP antes", M(r["ΔP antes [psi]"]), "psi", "ok"], ["ΔP después", M(r["ΔP después [psi]"]), "psi", "ok"]],
                                     "charts": [ch("NTU de salida por filtro", D, [(p_[7], q([p_], "NTU")) for p_ in pts]),
                                                ch("ΔP antes y después de cada retrolavado (psi)", list(r["FechaHora"].str[5:16]), [("Antes", [_c(x) for x in r["ΔP antes [psi]"]]), ("Después", [_c(x) for x in r["ΔP después [psi]"]])],
                                                   [(15, "Setpoint 15"), (3, "Lecho limpio 3")])]}
    for pn, tipo in [("PISCINA 0002", "Vertimiento"), ("PISCINA 0004", "Vertimiento"), ("PISCINA 0005", "Inyección")]:
        lim = {"ga": 1 if tipo == "Vertimiento" else 5, "sst": 5}
        g_, s3 = M(ca.loc[ca["Punto de muestra"] == pn, "O/W [ppm]"]), M(ca.loc[ca["Punto de muestra"] == pn, "TSS [ppm]"])
        kp = [["Grasas y aceites", g_, "ppm", st_max(g_, lim["ga"])], ["SST", s3, "ppm", st_max(s3, 5)]]
        charts = [ch(f"Grasas y aceites (ppm) · KPI ≤ {lim['ga']}", D, [("G&A", q([pn], "O/W [ppm]"))], [(lim["ga"], f"KPI {lim['ga']} ppm")]),
                  ch("SST (ppm) · KPI ≤ 5", D, [("SST", q([pn], "TSS [ppm]"))], [(5, "KPI 5 ppm")])]
        if tipo == "Inyección":
            n_ = M(ca.loc[ca["Punto de muestra"] == pn, "NTU"]); kp.append(["Turbidez", n_, "NTU", st_max(n_, 50)])
            charts.append(ch("Turbidez (NTU) · KPI ≤ 50", D, [("NTU", q([pn], "NTU"))], [(50, "KPI 50 NTU")]))
        else:
            ph = M(ca.loc[ca["Punto de muestra"] == pn, "pH"]); kp.append(["pH", ph, "", "ok" if ph and 6 <= ph <= 9 else "alm"])
            charts.append(ch("pH · rango 6–9", D, [("pH", q([pn], "pH"))], [(6, "pH 6"), (9, "pH 9")]))
        ag[f"{pn} · {tipo}"] = {"kpis": kp, "charts": charts}
    out["agua"] = ag

    # ----------------------------------------------------------------- RETROLAVADOS
    re_ = {}
    def rec(d):
        d = d[d["ΔP antes [psi]"] > 3]
        return None if d.empty else _c(100 * ((d["ΔP antes [psi]"] - d["ΔP después [psi]"]) / (d["ΔP antes [psi]"] - 3)).mean(), 0)
    for tr_ in ["Todos"] + [f"TREN {i}" for i in range(14, 22)]:
        r = (rt if tr_ == "Todos" else rt[rt["Tren"] == tr_]).sort_values("FechaHora")
        fil = sorted(r["Filtro"].unique())
        cnt = r.groupby("Fecha").size()
        rv = rec(r)
        re_[tr_] = {"kpis": [["Retrolavados", len(r), "", "ok"], ["Recuperación ΔP", rv, "%", "ok" if rv and rv >= 85 else ("warn" if rv and rv >= 75 else "alm")],
                             ["Química por retro", M(r["Química remojo [gal]"]), "gal", "ok"], ["Remojo", M(r["Remojo [min]"]), "min", "ok"]],
                    "charts": [ch("ΔP antes y después de cada retrolavado (psi)", list(r["FechaHora"].str[5:16]), [("Antes", [_c(x) for x in r["ΔP antes [psi]"]]), ("Después", [_c(x) for x in r["ΔP después [psi]"]])],
                                  [(15, "Setpoint 15"), (3, "Lecho limpio 3")]),
                               ch("Recuperación de ΔP por filtro (%) · KPI ≥ 85", [x.replace("FILTRO ", "").replace("TREN ", "T") for x in fil], [("Recuperación", [rec(r[r["Filtro"] == x]) for x in fil])], [(85, "KPI 85 %")], "bar"),
                               ch("Retrolavados por día", D, [("N°", [int(cnt.get(x, 0)) for x in D])], (), "bar"),
                               ch("Química (gal) y remojo (min) por retrolavado", list(r["FechaHora"].str[5:16]), [("Química gal", [_c(x, 1) for x in r["Química remojo [gal]"]]), ("Remojo min", [_c(x, 0) for x in r["Remojo [min]"]])])]}
    out["retro"] = re_

    # ----------------------------------------------------------------- INVENTARIO
    inv = {}
    for reg, dim, sufijo in [(rd, dp, ""), (rda, dpa, " (agua)")]:
        for pt in dim["Punto"]:
            r = reg[reg["Punto"] == pt].sort_values("Fecha")
            if r.empty:
                continue
            r = r.assign(gal=r["Nivel actual [cm]"] * r["Factor gal/cm"])
            dosis = float(dim.set_index("Punto").loc[pt, "Dosis programada [GPD]"])
            cons = M(r["Consumo [GPD]"]); g = _c(r["gal"].dropna().iloc[-1]) if r["gal"].notna().any() else None
            dprog = _c(g / dosis, 1) if g is not None and dosis else None
            dreal = _c(g / cons, 1) if g is not None and cons else None
            st = lambda d: "nd" if d is None else ("ok" if d >= 5 else ("warn" if d >= 2 else "alm"))
            inv[pt + sufijo] = {"kpis": [["En piso", g, "gal", "ok"], ["Días a dosis programada", dprog, "d", st(dprog)], ["Días a consumo inyectado", dreal, "d", st(dreal)],
                                         ["Consumo inyectado / programado", f"{_c(cons,1)} / {_c(dosis,1)}", "GPD", "ok"]],
                                "charts": [ch("Existencias en piso (gal)", D, [("Piso gal", daily(r, "gal", D))]),
                                           ch("Consumo inyectado vs dosis programada (GPD)", D, [("Inyectado", daily(r, "Consumo [GPD]", D)), ("Programado", [dosis] * len(D))]),
                                           ch("Tanqueos (gal)", D, [("Tanqueo", daily(r, "Tanqueo [gal]", D, "sum"))], (), "bar")]}
    out["inventario"] = inv

    # ----------------------------------------------------------------- PLANTA / BALANCE
    w = pa[pa["Corriente"].str.startswith("Agua FWKO")]; fl = pa[pa["Corriente"] == "Agua total trenes"]
    pr = pc[pc["Corriente"] == "Producción reportada"]; na = pc[pc["Corriente"] == "Recuperación natas skim"]
    g = lambda grp: daily(reb[reb["Grupo"] == grp], "BSW", D)
    out["balance"] = {"Planta CPF-2": {"kpis": [["Crudo", M(pr.groupby("Fecha")["Valor"].sum()), "BOPD", "ok"], ["Agua FWKO", M(w.groupby("Fecha")["Valor"].sum()), "BWPD", "ok"],
                                                ["A flotación", M(fl.groupby("Fecha")["Valor"].sum()), "BWPD", "ok"], ["Natas", M(na.groupby("Fecha")["Valor"].sum()), "BOPD", "ok"]],
                                       "charts": [ch("Carga de agua: FWKO vs flotación (BWPD)", D, [("Agua FWKO", daily(w, "Valor", D, "sum")), ("A flotación", daily(fl, "Valor", D, "sum"))]),
                                                  ch("Crudo producido (BOPD) y natas recuperadas", D, [("Crudo", daily(pr, "Valor", D, "sum")), ("Natas", daily(na, "Valor", D, "sum"))]),
                                                  ch("BSW por etapa (%, log) · KPI 0,5 %", D, [("FWKO", g("FWKO")), ("TK cabeza", g("TANQUES DE CABEZA")), ("Tratadores", g("TRATADORES")),
                                                                                                ("Fiscalizado", daily(cc, "BSW", D))], [(0.5, "KPI 0,5 %")], "line", True)]}}
    return out
