import sys, json, os
import pandas as pd
from core import fill_py, build_dax
import screens, screens2, screens3, theme_hal

D, OUT = sys.argv[1], sys.argv[2]
os.makedirs(OUT, exist_ok=True)
L = lambda n: pd.read_csv(f"{D}/{n}.csv")
T = {k: L(k) for k in ["Historico_PPM", "Historico_PPM_Agua", "Reboses", "Calidad_Crudo", "Calidad_Agua", "Produccion_Agua",
                        "Produccion_Crudo", "Retrolavados", "Registro_Diario", "Dim_Puntos",
                        "Registro_Diario_Agua", "Dim_Puntos_Agua", "Bodega_Diaria", "Bodega_Diaria_Agua",
                        "tInterfasesTanques", "tInterfasesSkim", "tPerfilCrudo", "Calidad_Crudo"]}
rd_sist = T["Dim_Puntos"].loc[T["Dim_Puntos"]["Producto"].str.startswith("Rompedor"), "Punto"].tolist()

def ctx(d0, d1):
    f = lambda df: df[(df["Fecha"] >= d0) & (df["Fecha"] <= d1)]
    return dict(hp=f(T["Historico_PPM"]), hpa=f(T["Historico_PPM_Agua"]), reb=f(T["Reboses"]), cc=f(T["Calidad_Crudo"]),
                ca=f(T["Calidad_Agua"]), pa=f(T["Produccion_Agua"]), pc=f(T["Produccion_Crudo"]), rt=f(T["Retrolavados"]),
                rd=T["Registro_Diario"][T["Registro_Diario"]["Fecha"] <= d1], dimp=T["Dim_Puntos"], rd_sist=rd_sist,
                rda=T["Registro_Diario_Agua"][T["Registro_Diario_Agua"]["Fecha"] <= d1], dimpa=T["Dim_Puntos_Agua"],
                bod=T["Bodega_Diaria"][T["Bodega_Diaria"]["Fecha"] <= d1], boda=T["Bodega_Diaria_Agua"][T["Bodega_Diaria_Agua"]["Fecha"] <= d1],
                itq=f(T["tInterfasesTanques"]), isk=f(T["tInterfasesSkim"]), pcr=f(T["tPerfilCrudo"]))

periods = [("prueba", "Prueba completa (01/10 – 05/11/2026)", "2026-10-01", "2026-11-05"),
           ("sem1", "Semana 1 de prueba (01–07/10)", "2026-10-01", "2026-10-07"),
           ("ult7", "Últimos 7 días (30/10 – 05/11)", "2026-10-30", "2026-11-05")]
for d in pd.date_range("2026-10-01", "2026-11-05"):
    s = d.strftime("%Y-%m-%d")
    periods.append((s, d.strftime("Día %d/%m/%Y"), s, s))

out = {}
for name, fn in [("crudo", screens.crudo), ("agua", screens.agua), ("retro", screens2.retro), ("inventario", screens2.inventario), ("balance", screens3.balance)]:
    sp, tpl = fn()
    tpl = theme_hal.apply(tpl)
    dax = build_dax(tpl, sp, f"SCADA {name.capitalize()} SVG")
    open(f"{OUT}/SCADA_{name.capitalize()}_SVG.dax", "w").write(dax)
    maps = {p[0]: fill_py(tpl, sp, ctx(p[2], p[3]), True) for p in periods}
    out[name] = {"tpl": tpl, "maps": maps}
    open(f"{OUT}/{name}_prueba.svg", "w").write(fill_py(tpl, sp, ctx("2026-10-01", "2026-11-05")))
    print(name, "plantilla", len(tpl), "DAX", len(dax))
json.dump({"periods": [(p[0], p[1]) for p in periods], "screens": out}, open(f"{OUT}/_proto_data.json", "w"), ensure_ascii=False, separators=(",", ":"))
