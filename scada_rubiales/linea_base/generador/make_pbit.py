"""Plantilla .pbit con el modelo completo (consultas M, DAX, relaciones) + las consultas nuevas ya incorporadas.

Uso: python3 make_pbit.py <pbix_modelo_original> <pbix_informe> <dir_consultas_nuevas> <dir_consultas_linea_base> <xlsx_linea_base> <salida.pbit>
Power BI Desktop abre la plantilla, pide iniciar sesión en SharePoint, carga todas las tablas y se guarda como .pbix."""
import sys, json, re, uuid, zipfile, apsw, openpyxl
from pbixray import PBIXRay

SRC, REPORT, QN, QLB, XLSX, OUT = sys.argv[1:7]

db = PBIXRay(SRC)._metadata.source._db.conn
cur = lambda: db.cursor()


def rows(sql):
    c = cur(); it = c.execute(sql)
    try:
        names = [d[0] for d in c.getdescription()]
    except apsw.ExecutionCompleteError:
        return []
    return [dict(zip(names, x)) for x in it]


DT = {2: "string", 6: "int64", 8: "double", 9: "dateTime", 10: "decimal", 11: "boolean", 17: "binary", 19: "unknown", 20: "variant"}
SUMM = {2: "none", 3: "sum", 4: "min", 5: "max", 6: "count", 7: "average", 8: "distinctCount"}
CARD = {1: "one", 2: "many"}
CFB = {1: "oneDirection", 2: "bothDirections", 3: "automatic"}

ann = {}
for a in rows("select ObjectID, ObjectType, Name, Value from Annotation"):
    ann.setdefault((a["ObjectType"], a["ObjectID"]), []).append({"name": a["Name"], "value": a["Value"] or ""})
ext = {}
for e in rows("select ObjectID, ObjectType, Name, Type, Value from ExtendedProperty"):
    ext.setdefault((e["ObjectType"], e["ObjectID"]), []).append({"type": "json" if e["Type"] == 1 else "string", "name": e["Name"],
                                                                 "value": json.loads(e["Value"]) if e["Type"] == 1 else e["Value"]})
qgroups = {g["ID"]: g["Folder"] for g in rows("select * from QueryGroup")}
groupby = {r["RelatedColumnDetailsID"]: r["GroupingColumnID"] for r in rows("select * from GroupByColumn")}

tables = rows("select * from [Table] where Name not like 'H$%' and Name not like 'R$%' and Name not like 'U$%' order by ID")
tid = {t["ID"]: t["Name"] for t in tables}
allcols = rows("select * from [Column]")
cname = {c["ID"]: (c["ExplicitName"] or c["InferredName"]) for c in allcols}


def put(o, k, v):
    if v not in (None, "", 0, False):
        o[k] = v


def column(c):
    o = {"name": cname[c["ID"]]}
    dt = c["ExplicitDataType"] if c["ExplicitDataType"] not in (1, None) else c["InferredDataType"]
    if c["Type"] == 2:
        o["type"] = "calculated"; o["expression"] = c["Expression"]
        if c["ExplicitDataType"] in (1, None): o["isDataTypeInferred"] = True
    elif c["Type"] == 4:
        o["type"] = "calculatedTableColumn"; o["sourceColumn"] = c["SourceColumn"]
        o["isNameInferred"] = not c["ExplicitName"] or c["ExplicitName"] == c["InferredName"]
        if c["ExplicitDataType"] in (1, None): o["isDataTypeInferred"] = True
    else:
        o["sourceColumn"] = c["SourceColumn"]
    o["dataType"] = DT.get(dt, "string")
    put(o, "formatString", c["FormatString"]); put(o, "isHidden", bool(c["IsHidden"])); put(o, "isKey", bool(c["IsKey"]))
    put(o, "dataCategory", c["DataCategory"]); put(o, "displayFolder", c["DisplayFolder"]); put(o, "description", c["Description"])
    put(o, "lineageTag", c["LineageTag"])
    if c["SummarizeBy"] in SUMM: o["summarizeBy"] = SUMM[c["SummarizeBy"]]
    if c["SortByColumnID"]: o["sortByColumn"] = cname[c["SortByColumnID"]]
    if c["RelatedColumnDetailsID"] in groupby:
        o["relatedColumnDetails"] = {"groupByColumns": [{"groupingColumn": cname[groupby[c["RelatedColumnDetailsID"]]]}]}
    put(o, "extendedProperties", ext.get((4, c["ID"])))
    put(o, "annotations", ann.get((4, c["ID"])))
    return o


def mpart(name, expr, group="Origen"):
    p = {"name": name, "mode": "import", "source": {"type": "m", "expression": expr}}
    if group: p["queryGroup"] = group
    return p


model_tables = []
for t in tables:
    o = {"name": t["Name"]}
    put(o, "isHidden", bool(t["IsHidden"])); put(o, "description", t["Description"]); put(o, "dataCategory", t["DataCategory"]); put(o, "lineageTag", t["LineageTag"])
    o["columns"] = [column(c) for c in allcols if c["TableID"] == t["ID"] and c["Type"] != 3]
    parts = []
    for p in rows(f"select * from Partition where TableID = {t['ID']}"):
        if p["Type"] == 4:
            parts.append(mpart(p["Name"], p["QueryDefinition"], qgroups.get(p["QueryGroupID"])))
        elif p["Type"] == 2:
            parts.append({"name": p["Name"], "mode": "import", "source": {"type": "calculated", "expression": p["QueryDefinition"]}})
    o["partitions"] = parts
    ms = []
    for m in rows(f"select * from Measure where TableID = {t['ID']}"):
        mo = {"name": m["Name"], "expression": m["Expression"]}
        put(mo, "formatString", m["FormatString"]); put(mo, "displayFolder", m["DisplayFolder"]); put(mo, "description", m["Description"])
        put(mo, "isHidden", bool(m["IsHidden"])); put(mo, "lineageTag", m["LineageTag"]); put(mo, "annotations", ann.get((8, m["ID"])))
        ms.append(mo)
    if ms: o["measures"] = ms
    put(o, "annotations", ann.get((3, t["ID"])))
    model_tables.append(o)

rels = []
for r in rows("select * from Relationship"):
    o = {"name": r["Name"] or str(uuid.uuid4()), "fromTable": tid[r["FromTableID"]], "fromColumn": cname[r["FromColumnID"]],
         "toTable": tid[r["ToTableID"]], "toColumn": cname[r["ToColumnID"]]}
    if not r["IsActive"]: o["isActive"] = False
    if r["CrossFilteringBehavior"] == 2: o["crossFilteringBehavior"] = "bothDirections"
    if CARD.get(r["FromCardinality"], "many") != "many": o["fromCardinality"] = CARD[r["FromCardinality"]]
    if CARD.get(r["ToCardinality"], "one") != "one": o["toCardinality"] = CARD[r["ToCardinality"]]
    if r["JoinOnDateBehavior"] == 2: o["joinOnDateBehavior"] = "datePartOnly"
    if r["SecurityFilteringBehavior"] == 2: o["securityFilteringBehavior"] = "bothDirections"
    rels.append(o)

exprs = []
for e in rows("select * from Expression order by ID"):
    o = {"name": e["Name"], "kind": "m", "expression": e["Expression"]}
    put(o, "queryGroup", qgroups.get(e["QueryGroupID"])); put(o, "lineageTag", e["LineageTag"]); put(o, "annotations", ann.get((41, e["ID"])))
    exprs.append(o)

# ------------------------------------------------------------------ consultas nuevas
read = lambda d, n: open(f"{d}/{n}.m", encoding="utf-8").read()
mexpr = lambda txt: txt.strip()

nocom0 = lambda txt: "\n".join(l for l in txt.splitlines() if not l.lstrip().startswith("//")).strip()
exprs.append({"name": "RutaLineaBase", "kind": "m", "expression": nocom0(read(QLB, "RutaLineaBase")), "queryGroup": "Origen",
              "annotations": [{"name": "PBI_ResultType", "value": "Text"}]})
exprs.append({"name": "Archivo Linea Base", "kind": "m", "expression": mexpr(read(QLB, "Archivo Linea Base")), "queryGroup": "Origen",
              "annotations": [{"name": "PBI_ResultType", "value": "Binary"}]})
nocom = lambda txt: "\n".join(l for l in txt.splitlines() if not l.lstrip().startswith("//")).strip()
exprs.append({"name": "InicioPrueba", "kind": "m", "expression": nocom(read(QLB, "InicioPrueba")), "queryGroup": "Origen",
              "annotations": [{"name": "PBI_ResultType", "value": "Date"}]})
exprs.append({"name": "QuitarDummy", "kind": "m", "expression": mexpr(read(QLB, "QuitarDummy")), "queryGroup": "Origen",
              "annotations": [{"name": "PBI_ResultType", "value": "Function"}]})

T, D, TM, DTM, N, I = "string", "date", "time", "datetime", "double", "int64"


def col(name, kind):
    o = {"name": name, "sourceColumn": name, "dataType": {"date": "dateTime", "time": "dateTime", "datetime": "dateTime"}.get(kind, kind)}
    if kind in (D, TM, DTM):
        o["formatString"] = {"date": "Short Date", "time": "Long Time", "datetime": "General Date"}[kind]
        o["annotations"] = [{"name": "UnderlyingDateTimeDataType", "value": {"date": "Date", "time": "Time", "datetime": "DateTime"}[kind]}]
    elif kind in (N, I):
        o["summarizeBy"] = "sum" if kind == N else "none"
        o["annotations"] = [{"name": "SummarizationSetBy", "value": "Automatic"}]
    else:
        o["summarizeBy"] = "none"
    return o


def new_table(name, cols, expr):
    return {"name": name, "columns": [col(n, k) for n, k in cols], "partitions": [mpart(name, expr)],
            "annotations": [{"name": "PBI_ResultType", "value": "Table"}]}


NIV = [("Fecha", D), ("Hora", TM), ("FechaHora", DTM), ("Equipo", T), ("En_servicio", T), ("Nivel_total_mm", N), ("Int_crudo_emulsion_mm", N),
       ("Int_emulsion_agua_mm", N), ("Espesor_emulsion_mm", N), ("Temperatura_F", N), ("Caudal_entrada_BPD", N), ("Usuario", T),
       ("Registrado", DTM), ("IdCaptura", T), ("Volumen_util_bbl", N), ("Tiempo_residencia_h", N)]
new = [new_table("tNivelesFWKO", NIV, mexpr(read(QN, "tNivelesFWKO"))),
       new_table("tNivelesTratadores", NIV, mexpr(read(QN, "tNivelesTratadores"))),
       new_table("tNovedades", [("Fecha", D), ("Hora", T), ("Seccion", T), ("Novedad", T), ("Usuario", T), ("Registrado", DTM), ("IdCaptura", T), ("Area", T)],
                 mexpr(read(QN, "tNovedades"))),
       new_table("LB_Reboses", [("Periodo", T), ("Fecha", D), ("Hora", T), ("Equipo", T), ("Agua_pct", N), ("Emulsion_pct", N), ("Solidos_pct", N), ("BSW_pct", N),
                                ("Grupo", T), ("KPI_pct", N), ("Cumple_pct", N), ("Emulsion_de_BSW_pct", N), ("Mes", T), ("Mes del año", I), ("Orden equipo", I)],
                 mexpr(read(QLB, "LB_Reboses"))),
       new_table("LB_Agua", [("Periodo", T), ("Fecha", D), ("Hora", T), ("Tren", T), ("Punto", T), ("Etapa", T), ("GYA_ppm", N), ("SST_ppm", N), ("Uso", T),
                             ("KPI_GYA", N), ("KPI_SST", N), ("Cumple_GYA_pct", N), ("Cumple_SST_pct", N), ("Mes", T)], mexpr(read(QLB, "LB_Agua")))]

# tablas que leen una hoja de Linea_Base_Rubiales.xlsx: columnas = encabezados de la hoja, tipo según la consulta
wb = openpyxl.load_workbook(XLSX, read_only=True)
new += [new_table("LB_Tanques", [("Periodo", T), ("Tanque", T), ("Inicio_recibo", DTM), ("Inicio_drenado", DTM), ("A_punto", DTM), ("Fecha", D),
                                 ("Horas_drenado_a_punto", N), ("Horas_recibo_a_punto", N), ("Temperatura_F", N), ("BSW_fiscal_pct", N), ("Evento", T), ("Cumple_pct", N)],
                  mexpr(read(QLB, "LB_Tanques"))),
        new_table("LB_Diario", [("Area", T), ("Grupo", T), ("Punto", T), ("Variable", T), ("Periodo", T), ("Fecha", D), ("Valor", N), ("KPI", N), ("n", I),
                                ("Fase", T), ("Clave", T), ("Mejor si", T), ("Mes del año", I), ("Fecha comparable", D), ("Dentro_KPI_pct", N), ("Estado KPI", T)], mexpr(read(QLB, "LB_Diario"))),
        new_table("LB_Bandas", [("Clave", T), ("Area", T), ("Grupo", T), ("Punto", T), ("Variable", T), ("Mejor si", T), ("Dias", I), ("P10", N), ("P25", N), ("P50", N),
                                ("P75", N), ("P90", N), ("Media", N), ("Desv", N), ("Min", N), ("Max", N), ("KPI", N), ("Pct_dias_KPI", N), ("Periodos", T),
                                ("Fecha peor dia", D)], mexpr(read(QLB, "LB_Bandas"))),
        new_table("LB_Alertas", [("Clave", T), ("Area", T), ("Grupo", T), ("Punto", T), ("Variable", T), ("Periodo", T), ("Fecha", D), ("Valor", N), ("Cambio diario", N),
                                 ("KPI", N), ("P10", N), ("P50", N), ("P90", N), ("Percentil histórico", N), ("Nivel", I), ("Estado", T), ("Racha", I),
                                 ("Día histórico similar", D), ("Periodo similar", T), ("Valor similar", N), ("Valor siguiente", N), ("Comportamiento similar", T)],
                  mexpr(read(QLB, "LB_Alertas")))]
# medidas DAX de la línea base
sys.path.insert(0, __import__("os").path.dirname(__import__("os").path.abspath(__file__)))
from lb_measures import MEASURES
for t in new:
    ms = [{"name": n, "expression": e, **({"formatString": f} if f else {}), "displayFolder": "Línea base"} for tt, n, e, f in MEASURES if tt == t["name"]]
    if ms: t["measures"] = ms
# el valor de Mes del año no se suma
for t in new:
    for c in t["columns"]:
        if c["name"] in ("Mes del año", "Nivel", "Racha", "Dias", "n"): c["summarizeBy"] = "none"
rels += [{"name": str(uuid.uuid4()), "fromTable": "LB_Diario", "fromColumn": "Clave", "toTable": "LB_Bandas", "toColumn": "Clave"},
         {"name": str(uuid.uuid4()), "fromTable": "LB_Alertas", "fromColumn": "Clave", "toTable": "LB_Bandas", "toColumn": "Clave"}]
for name, sheet in [("LB_AguaDiario", "hAguaDiario"), ("LB_Skim", "hSkimNata"),
                    ("LB_Quimica2020", "hQuimica2020"), ("LB_Resumen", "LineaBase")]:
    txt = read(QLB, name)
    lst = lambda k: re.findall(r'"([^"]+)"', re.search(k + r" = \{([^}]*)\}", txt).group(1))
    texto, fechas, fh = lst("Texto"), lst("Fechas"), lst("FechasHora")
    heads = [h for h in next(wb[sheet].iter_rows(max_row=1, values_only=True)) if h is not None]
    new.append(new_table(name, [(h, T if h in texto else D if h in fechas else DTM if h in fh else N) for h in heads], mexpr(txt)))

# Retrolavados: consulta de reemplazo con Lado filtro y Producto remojo
for t in model_tables:
    if t["name"] == "Retrolavados":
        t["partitions"][0]["source"]["expression"] = mexpr(read(QN, "Retrolavados_reemplazo"))
        have = {c["name"] for c in t["columns"]}
        for n in ("Lado filtro", "Producto remojo"):
            if n not in have:
                t["columns"].append(col(n, T))
# Histórico en el mismo SCADA: la consulta original pasa a «<tabla>_Reporte» y la tabla = reporte + línea base (solo fechas que el reporte no tiene)
for name in ("Reboses", "Calidad_Agua", "Calidad_Crudo"):
    t = next(t for t in model_tables if t["name"] == name)
    part = t["partitions"][0]
    exprs.append({"name": name + "_Reporte", "kind": "m", "expression": part["source"]["expression"], "queryGroup": "Origen",
                  "annotations": [{"name": "PBI_ResultType", "value": "Table"}]})
    exprs.append({"name": name + "_Historico", "kind": "m", "expression": mexpr(read(QLB, name + "_Historico")), "queryGroup": "Origen",
                  "annotations": [{"name": "PBI_ResultType", "value": "Table"}]})
    part["source"]["expression"] = f"""let
    Reporte = {name}_Reporte,
    Historico = {name}_Historico,
    FechasReporte = List.Buffer(List.Distinct(Table.Column(Reporte, "Fecha"))),
    SoloNuevas = Table.SelectRows(Historico, each not List.Contains(FechasReporte, [Fecha])),
    Todo = Table.Combine({{Reporte, SoloNuevas}})
in
    Todo"""
model_tables += new
# SCADA histórico y detalle de equipo: Hora_Dia, Dim_Equipo, columnas «Hora del día», relaciones nuevas, calendario desde 2020
import model_ext
for t in model_ext.apply(model_tables, rels, lambda: str(uuid.uuid4())):
    ms = [{"name": n, "expression": e, **({"formatString": f} if f else {}), "displayFolder": "SCADA histórico"} for tt, n, e, f in MEASURES if tt == t["name"]]
    if ms: t["measures"] = ms

model_ann = [a for a in ann.get((1, 1), []) if a["name"] != "PBI_ProTooling"]
for a in model_ann:
    if a["name"] == "PBI_QueryOrder":
        order = json.loads(a["value"])
        order += [n for n in ["RutaLineaBase", "Archivo Linea Base", "InicioPrueba", "QuitarDummy"] + [f"{a}_{b}" for a in ("Reboses", "Calidad_Agua", "Calidad_Crudo") for b in ("Reporte", "Historico")] + [t["name"] for t in new] if n not in order]
        a["value"] = json.dumps(order, ensure_ascii=False)

mrow = rows("select * from Model")[0]
model = {"culture": mrow["Culture"] or "en-US", "dataAccessOptions": json.loads(mrow["DataAccessOptions"] or "{}"),
         "defaultPowerBIDataSourceVersion": "powerBI_V3", "sourceQueryCulture": mrow["SourceQueryCulture"] or "en-US",
         "tables": model_tables, "relationships": rels, "expressions": exprs,
         "queryGroups": [{"folder": f, "annotations": ann.get((51, i), [])} for i, f in qgroups.items()],
         "annotations": model_ann}
schema = {"name": str(uuid.uuid4()), "compatibilityLevel": 1567, "model": model}

# nombres de tablas y columnas únicos; cada partición M declara las columnas que entrega
names = [t["name"] for t in model_tables]
assert len(names) == len(set(names)), "tablas duplicadas"
for t in model_tables:
    cn = [c["name"] for c in t["columns"]]
    assert len(cn) == len(set(cn)), t["name"]
    for c in t["columns"]:
        if "sortByColumn" in c: assert c["sortByColumn"] in cn, (t["name"], c)

# ------------------------------------------------------------------ paquete .pbit
zin = zipfile.ZipFile(REPORT)
with zipfile.ZipFile(OUT, "w", zipfile.ZIP_DEFLATED) as z:
    for n in zin.namelist():
        if n in ("DataModel", "Connections", "SecurityBindings"):
            continue
        b = zin.read(n)
        if n == "[Content_Types].xml":
            s = b.decode("utf-8-sig")
            s = s.replace('<Override PartName="/DataModel" ContentType="" />', '<Override PartName="/DataModelSchema" ContentType="" />')
            s = s.replace('<Override PartName="/Connections" ContentType="" />', "")
            b = ("﻿" + s).encode("utf-8")
        z.writestr(n, b)
    z.writestr("DataModelSchema", json.dumps(schema, ensure_ascii=False, indent=2).encode("utf-16-le"))
print("tablas:", len(model_tables), "· nuevas:", len(new), "· relaciones:", len(rels), "· expresiones:", len(exprs),
      "· medidas:", sum(len(t.get("measures", [])) for t in model_tables))
