import sys, json, os
import pandas as pd
from core import fill_py, build_dax
import screens, screens2, screens3, screens4, theme_hal

D, OUT = sys.argv[1], sys.argv[2]
os.environ["RUB_DATA"] = D
os.makedirs(OUT, exist_ok=True)
from gen_ctx import ctx
periods = [("prueba", "Prueba completa (01/10 – 05/11/2026)", "2026-10-01", "2026-11-05"),
           ("sem1", "Semana 1 de prueba (01–07/10)", "2026-10-01", "2026-10-07"),
           ("ult7", "Últimos 7 días (30/10 – 05/11)", "2026-10-30", "2026-11-05")]
for d in pd.date_range("2026-10-01", "2026-11-05"):
    s = d.strftime("%Y-%m-%d")
    periods.append((s, d.strftime("Día %d/%m/%Y"), s, s))

out = {}
for name, fn in [("crudo", screens.crudo), ("agua", screens.agua), ("retro", screens2.retro), ("inventario", screens2.inventario), ("planta", screens4.planta)]:
    sp, tpl = fn()
    tpl = theme_hal.apply(tpl)
    dax = build_dax(tpl, sp, f"SCADA {name.capitalize()} SVG")
    open(f"{OUT}/SCADA_{name.capitalize()}_SVG.dax", "w").write(dax)
    maps = {p[0]: fill_py(tpl, sp, ctx(p[2], p[3]), True) for p in periods}
    out[name] = {"tpl": tpl, "maps": maps}
    open(f"{OUT}/{name}_prueba.svg", "w").write(fill_py(tpl, sp, ctx("2026-10-01", "2026-11-05")))
    print(name, "plantilla", len(tpl), "DAX", len(dax))
json.dump({"periods": [(p[0], p[1]) for p in periods], "screens": out}, open(f"{OUT}/_proto_data.json", "w"), ensure_ascii=False, separators=(",", ":"))
