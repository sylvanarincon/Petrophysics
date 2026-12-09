"""Tablas nuevas de la Power App (tNivelesFWKO, tNivelesTratadores, tNovedades, Retrolavados[Producto remojo]).

Se agregan al final de cada página. Las tablas se crean en Power BI Desktop con las consultas de powerbi/consultas_nuevas;
mientras no existan, estos visuales muestran aviso de campo faltante y el resto del informe funciona igual."""
import json
import sections as S
from sections import C, lit, solid, chart, Page, P, RED
from pages2 import table, reflines, AMBER
from scada_native_pages import section, row, note, in_filter


def AGG(ent, col, fn=1):
    return {"Aggregation": {"Expression": {"Column": {"Expression": {"SourceRef": {"Entity": ent}}, "Property": col}}, "Function": fn}}


def wrap(v):
    v["objects"]["values"][0]["properties"]["wordWrap"] = lit("true")
    return v


def novedades(title, filt_vals=None, col="Area"):
    v = wrap(table(title, [(C("tNovedades", "Fecha"), "Fecha"), (C("tNovedades", "Hora"), "Hora"), (C("tNovedades", "Seccion"), "Sección"),
                           (C("tNovedades", "Novedad"), "Novedad"), (C("tNovedades", "Usuario"), "Registró")],
                   sort=(C("tNovedades", "Fecha"), "Descending")))
    return v, (in_filter("tNovedades", col, filt_vals) if filt_vals else None)


NIV = [("Nivel_total_mm", "Nivel total mm"), ("Int_crudo_emulsion_mm", "Int. crudo/emul. mm"), ("Int_emulsion_agua_mm", "Int. emul./agua mm"),
       ("Espesor_emulsion_mm", "Espesor emulsión mm"), ("Temperatura_F", "Temp. °F"), ("Caudal_entrada_BPD", "Caudal BPD"),
       ("Volumen_util_bbl", "Vol. útil bbl"), ("Tiempo_residencia_h", "t. residencia h")]


def niveles_table(ent, title):
    return table(title, [(C(ent, "Equipo"), "Equipo")] + [(AGG(ent, c), d) for c, d in NIV], sort=(C(ent, "Equipo"), "Ascending"))


def tr_chart(ent, title, lo=None, hi=None):
    ext = reflines(*([(lo, f"mín. {lo} h", RED)] if lo else []), *([(hi, f"máx. {hi} h", AMBER)] if hi else [])) if (lo or hi) else None
    return chart("clusteredBarChart", title, (C(ent, "Equipo"), "Equipo"), [(AGG(ent, "Tiempo_residencia_h"), "t. residencia h")],
                 legend=False, sort=(C(ent, "Equipo"), "Ascending"), extra=ext)


def trend(ent, col, title, unit):
    return chart("lineChart", title, (C(ent, "FechaHora"), "Fecha y hora"), [(AGG(ent, col), unit)], series=(C(ent, "Equipo"), "Equipo"), labels=False)


def append(files, pid, name, fn):
    pj = json.loads(files[P + f"{pid}/page.json"])
    pg = Page(files, pid, name)
    pg.z = 90000
    y = fn(pg, int(pj["height"]) + 10)
    pj["height"] = int(y + 20)
    pj["displayOption"] = "FitToWidth"
    files[P + f"{pid}/page.json"] = json.dumps(pj, ensure_ascii=False).encode()


def build(files):
    def crudo(pg, y):
        y = section(pg, y, "FWKO y tratadores · nivel, interfase, temperatura y tiempo de residencia",
                    "Captura Power Apps (tNivelesFWKO y tNivelesTratadores) · promedio del periodo · t. residencia = volumen útil ÷ caudal de entrada × 24 h")
        y, _ = row(pg, y, [(niveles_table("tNivelesFWKO", "FWKO 1–5 · niveles e interfases (mm)"), "nfw", 1),
                           (niveles_table("tNivelesTratadores", "Tratadores ET · niveles e interfases (mm)"), "ntr", 1)], h=300)
        y, _ = row(pg, y, [(tr_chart("tNivelesFWKO", "Tiempo de residencia por FWKO (h) · referencia 3–6 h", 3, 6), "trfw", 1),
                           (tr_chart("tNivelesTratadores", "Tiempo de residencia por tratador (h)"), "trtr", 1),
                           (trend("tNivelesFWKO", "Espesor_emulsion_mm", "Espesor de emulsión en FWKO (mm)", "mm"), "emfw", 1),
                           (trend("tNivelesTratadores", "Temperatura_F", "Temperatura de tratadores (°F)", "°F"), "tetr", 1)], h=300)
        v, f = novedades("Novedades de crudo (FWKO, tratadores, reboses, tanques, perfiles, interfases, drenajes)", ["Crudo"])
        y, _ = row(pg, y, [(v, "novc", 1, f)], h=300)
        return y

    def agua(pg, y):
        y = section(pg, y, "Novedades de agua", "Calidad de agua, retrolavados, perfiles e interfases de skim, O/W entrada vs salida")
        v, f = novedades("Novedades registradas en la Power App", ["Agua"])
        y, _ = row(pg, y, [(v, "nova", 1, f)], h=300)
        return y

    def retro(pg, y):
        y = section(pg, y, "Química de remojo por producto y novedades", "Producto remojo y lado del filtro se capturan en la Power App")
        v, f = novedades("Novedades de retrolavados", ["Retrolavados"], "Seccion")
        y, _ = row(pg, y, [(chart("clusteredBarChart", "Química de remojo por producto (gal)", (C("Retrolavados", "Producto remojo"), "Producto"),
                                  [(AGG("Retrolavados", "Química remojo [gal]", 0), "gal")], legend=False), "rprod", 1),
                           (chart("clusteredColumnChart", "Química de remojo por tren y producto (gal)", (C("Retrolavados", "Tren"), "Tren"),
                                  [(AGG("Retrolavados", "Química remojo [gal]", 0), "gal")], series=(C("Retrolavados", "Producto remojo"), "Producto"),
                                  labels=False, sort=(C("Retrolavados", "Tren"), "Ascending")), "rptren", 2),
                           (v, "novr", 2, f)], h=320)
        return y

    def inv(pg, y):
        y = section(pg, y, "Novedades de química y producción", "Niveles, bodega, PPM objetivo y producción")
        v, f = novedades("Novedades registradas en la Power App", ["Química y producción"])
        y, _ = row(pg, y, [(v, "novi", 1, f)], h=280)
        return y

    def todas(title):
        def fn(pg, y):
            y = section(pg, y, title, "Todas las secciones de la Power App (tNovedades) · la más reciente primero")
            v, f = novedades("Novedades del día por sección")
            y, _ = row(pg, y, [(v, "novt", 1, f)], h=340)
            return y
        return fn

    def reporte(pg, y):
        y = todas("Novedades del día registradas por los operadores")(pg, y)
        y, _ = row(pg, y, [(niveles_table("tNivelesFWKO", "FWKO · nivel, interfase, temperatura y t. residencia"), "rnfw", 1),
                           (niveles_table("tNivelesTratadores", "Tratadores · nivel, interfase, temperatura y t. residencia"), "rntr", 1)], h=280)
        return y

    def perfiles(pg, y):
        y = section(pg, y, "Novedades de tanques", "Tanques, perfil de crudo, interfases y drenajes")
        v, f = novedades("Novedades registradas en la Power App", ["Tanques", "Perfil crudo", "Interfases tanques", "Drenajes"], "Seccion")
        y, _ = row(pg, y, [(v, "novp", 1, f)], h=260)
        return y

    def skims(pg, y):
        y = section(pg, y, "Novedades de skim tanks", "Perfil, interfases y O/W entrada vs salida")
        v, f = novedades("Novedades registradas en la Power App", ["Perfil skim", "Interfases skim", "Skim entrada salida"], "Seccion")
        y, _ = row(pg, y, [(v, "novs", 1, f)], h=260)
        return y

    for pid, name, fn in [("rd00reportediario001", "Reporte diario", reporte), ("sc01planta0000000001", "SCADA planta", todas("Novedades de la planta")),
                          ("sc02crudo00000000001", "SCADA crudo", crudo), ("sc03agua000000000001", "SCADA agua", agua),
                          ("sc04retrolavados0001", "SCADA retro", retro), ("sc05inventario000001", "SCADA inventario", inv),
                          ("hx06perfilescrudo001", "Perfiles", perfiles), ("hx07skimtanks0000001", "Skim", skims)]:
        if P + f"{pid}/page.json" in files:
            append(files, pid, name, fn)
        else:
            print("falta página", pid)
