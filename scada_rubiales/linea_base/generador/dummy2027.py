"""Datos DUMMY de la prueba de campo (1 a 10 de enero de 2027) en el Excel de línea base, para ver la comparación histórico vs prueba.

Agrega filas con Periodo «Prueba 2027» y Fuente «DUMMY» a hReboses, hAguaTrenes, hAguaPiscina y hTanquesPuntoAPunto.
Los valores salen de la mediana histórica de cada equipo (2026 para crudo y piscina, 2022 Alberta para trenes) con ruido,
más unos eventos fuera de parámetros a propósito para que se vean las alertas:
  - FWKO 3: BSW 28–33 % del 4 al 6 de enero (fuera de KPI 25 % y 3 días seguidos peor que el histórico → crítico)
  - ET-0101: BSW 2,2 % el 8 de enero (fuera de KPI 1,5 %)
  - TK CABEZA 1: BSW 9,5 % el 9 de enero (fuera de KPI 8 %)
  - TREN 16 filtros: G&A 7–9 ppm del 5 al 7 de enero (fuera de KPI 5 ppm)
  - Piscina 0005: G&A 6,5 ppm el 3 de enero y NTU 65 el 9 de enero
  - TK-203: 13 h de drenado a punto el 7 de enero (fuera de 12 h)
Los días 1 a 3 los FWKO y tratadores quedan algo mejor que el histórico; la salida de filtros y la piscina quedan dentro de KPI salvo los eventos.
En Power BI, la función QuitarDummy los quita sola cuando la Power App tenga la primera captura real desde InicioPrueba.
Es idempotente: borra las filas «Prueba …» anteriores antes de escribir. Uso: python3 dummy2027.py Linea_Base_Rubiales.xlsx"""
import sys, random, datetime as dt, statistics as st
import openpyxl

PER = "Prueba 2027"
DIAS = [dt.datetime(2027, 1, d) for d in range(1, 11)]
rnd = random.Random(2027)


def tabla(ws):
    filas = list(ws.iter_rows(values_only=True))
    return list(filas[0]), [list(r) for r in filas[1:]]


def reescribir(ws, cab, filas):
    ws.delete_rows(2, ws.max_row)
    for f in filas:
        ws.append(f)


def mediana(vals, defecto):
    v = [x for x in vals if isinstance(x, (int, float))]
    return st.median(v) if v else defecto


def ruido(m, rel=0.18, lo=0.0):
    return max(lo, round(m * (1 + rnd.gauss(0, rel)), 3))


def main(path):
    wb = openpyxl.load_workbook(path)

    # ------------------------------------------------------------ crudo: hReboses
    ws = wb["hReboses"]; cab, filas = tabla(ws); i = {c: k for k, c in enumerate(cab)}
    filas = [f for f in filas if not str(f[i["Periodo"]] or "").startswith("Prueba")]
    eqs = {"FWKO": [f"FWKO {n}" for n in range(1, 6)], "TK cabeza": ["TK CABEZA 1"],
           "Tratadores": ["TRATADOR ET-0001", "TRATADOR ET-0101", "TRATADOR ET-0301", "TRATADOR ET-0401"]}
    kpi = {"FWKO": 25, "TK cabeza": 8, "Tratadores": 1.5}
    nuevas = []
    for g, lista in eqs.items():
        for e in lista:
            hist = [f for f in filas if f[i["Equipo"]] == e and f[i["Periodo"]] == "2026"]
            m = mediana([f[i["BSW_total_pct"]] for f in hist], kpi[g] / 2)
            fe = mediana([f[i["Emulsion_pct"]] / f[i["BSW_total_pct"]] for f in hist
                          if isinstance(f[i["Emulsion_pct"]], (int, float)) and isinstance(f[i["BSW_total_pct"]], (int, float)) and f[i["BSW_total_pct"]] > 0], 0.3)
            for d in DIAS:
                for h in (2, 8, 14, 20):
                    b = ruido(m * (0.75 if d.day <= 3 else 1.0))
                    if e == "FWKO 3" and 4 <= d.day <= 6: b = round(rnd.uniform(28, 33), 1)
                    if e == "TRATADOR ET-0101" and d.day == 8: b = 2.2
                    if e == "TK CABEZA 1" and d.day == 9: b = 9.5
                    em = round(b * fe, 2); so = round(b * 0.02, 2); ag = round(b - em - so, 2)
                    fh = d.replace(hour=h)
                    nuevas.append({"Periodo": PER, "Fuente": "DUMMY prueba de campo", "FechaHora": fh, "Fecha": d, "Hora": f"{h:02d}:00",
                                   "Equipo": e, "Grupo": g, "Agua_pct": ag, "Emulsion_pct": em, "Solidos_pct": so, "BSW_total_pct": b,
                                   "Estado": "Medido", "KPI_pct": kpi[g], "Cumple": "Sí" if b <= kpi[g] else "No",
                                   "Frac_emulsion": round(em / b, 4) if b else None, "Mes": "2027-01"})
    reescribir(ws, cab, filas + [[n.get(c) for c in cab] for n in nuevas])
    print("hReboses:", len(nuevas), "filas dummy")

    # ------------------------------------------------------------ agua: hAguaTrenes
    ws = wb["hAguaTrenes"]; cab, filas = tabla(ws); i = {c: k for k, c in enumerate(cab)}
    filas = [f for f in filas if not str(f[i["Periodo"]] or "").startswith("Prueba")]
    nuevas = []
    for tren, uso in [("TREN 15", "Vertimiento"), ("TREN 16", "Inyección"), ("TREN 17", "Inyección"), ("TREN 18", "Inyección")]:
        kg = 1 if uso == "Vertimiento" else 5
        for punto, etapa in [("Entrada", "Entrada"), ("Salida", "Salida"), ("Filtro A", "Filtros"), ("Filtro B", "Filtros"), ("Filtro C", "Filtros")]:
            hist = [f for f in filas if f[i["Tren"]] == tren and f[i["Punto"]] == punto and f[i["Periodo"]] == "2022 Alberta"]
            mg = mediana([f[i["GYA_ppm"]] for f in hist], kg); ms = mediana([f[i["SST_ppm"]] for f in hist], 3)
            for d in DIAS:
                for h in (0, 8, 15):
                    if etapa == "Filtros":   # la prueba deja la salida de filtros dentro de KPI (mejor que el histórico), salvo el evento del TREN 16
                        g = ruido(min(mg * 0.7, kg * 0.7), 0.2); s = ruido(min(ms * 0.7, 3.5), 0.2)
                    else:
                        g = ruido(mg * 0.8, 0.25); s = ruido(ms * 0.8, 0.25)
                    if tren == "TREN 16" and etapa == "Filtros" and 5 <= d.day <= 7: g = round(rnd.uniform(7, 9), 2)
                    fh = d.replace(hour=h)
                    nuevas.append({"Periodo": PER, "FechaHora": fh, "Fecha": d, "Hora": f"{h:02d}:00", "Tren": tren, "Uso": uso, "Punto": punto,
                                   "Etapa": etapa, "GYA_ppm": g, "SST_ppm": s, "pH": None, "Mes": "2027-01", "KPI_GYA": kg, "KPI_SST": 5})
    reescribir(ws, cab, filas + [[n.get(c) for c in cab] for n in nuevas])
    print("hAguaTrenes:", len(nuevas), "filas dummy")

    # ------------------------------------------------------------ agua: hAguaPiscina (sin las lecturas del 31/12/2025)
    ws = wb["hAguaPiscina"]; cab, filas = tabla(ws); i = {c: k for k, c in enumerate(cab)}
    filas = [f for f in filas if not str(f[i["Periodo"]] or "").startswith("Prueba") and f[i["FechaHora"]].year != 2025]
    mg = mediana([f[i["GYA_ppm"]] for f in filas], 4); mn = mediana([f[i["NTU"]] for f in filas], 25)
    nuevas = []
    for d in DIAS:
        for h in (2, 5, 8, 11, 14, 17, 20, 23):
            g = ruido(min(mg * 0.5, 4.0), 0.15); n = ruido(mn * 0.9, 0.2)
            if d.day == 3: g = round(rnd.uniform(6.2, 6.8), 2)
            if d.day == 9: n = round(rnd.uniform(62, 68), 1)
            fh = d.replace(hour=h)
            nuevas.append({"Periodo": PER, "FechaHora": fh, "Fecha": d, "Hora": f"{h:02d}:00", "Punto": "PISCINA 0005", "Uso": "Inyección",
                           "GYA_ppm": g, "NTU": n, "GYA_analista1": g, "GYA_analista2": g, "NTU_analista1": n, "NTU_analista2": n,
                           "Mes": "2027-01", "KPI_GYA": 5, "KPI_NTU": 50})
    reescribir(ws, cab, filas + [[n.get(c) for c in cab] for n in nuevas])
    print("hAguaPiscina:", len(nuevas), "filas dummy")

    # ------------------------------------------------------------ crudo fiscal: hTanquesPuntoAPunto
    ws = wb["hTanquesPuntoAPunto"]; cab, filas = tabla(ws); i = {c: k for k, c in enumerate(cab)}
    filas = [f for f in filas if not str(f[i["Periodo"]] or "").startswith("Prueba")]
    nuevas = []
    for k, (tk, dia) in enumerate([("TK-203", 1), ("TK-103", 3), ("TK-303", 5), ("TK-203", 7), ("TK-103", 9)]):
        ir = DIAS[dia - 1].replace(hour=6); idr = ir + dt.timedelta(hours=12)
        hd = 13.0 if dia == 7 else round(rnd.uniform(6, 9), 1)
        ap = idr + dt.timedelta(hours=hd)
        nuevas.append({"Periodo": PER, "Tanque": tk, "Inicio_recibo": ir, "Inicio_drenado": idr, "A_punto": ap, "Fecha": ap.replace(hour=0, minute=0, second=0, microsecond=0),
                       "Horas_drenado_a_punto": hd, "Horas_recibo_a_punto": round(hd + 12, 1), "Temperatura_F": round(rnd.uniform(178, 186), 1),
                       "BSW_fiscal_pct": round(rnd.uniform(0.30, 0.45), 3)})
    reescribir(ws, cab, filas + [[n.get(c) for c in cab] for n in nuevas])
    print("hTanquesPuntoAPunto:", len(nuevas), "filas dummy")
    wb.save(path)


if __name__ == "__main__":
    main(sys.argv[1])
