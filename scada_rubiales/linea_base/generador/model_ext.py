"""Extensión del modelo para el SCADA histórico y el detalle por equipo.

- Hora_Dia (tabla calculada, 24 h): todas las tablas con hora se relacionan por su columna «Hora del día» (hora redondeada),
  así un solo selector de hora filtra crudo, agua, reboses, perfiles, interfases y la captura de FWKO/tratadores.
- Dim_Equipo (tabla calculada): un equipo = FWKO, tratador, tanque, skim, tren o piscina. Filtra todas las tablas del equipo
  y es el campo de la página de obtención de detalles «Detalle de equipo».
- LB_Alertas[Fecha] -> Calendario: las alertas de la prueba siguen al selector de fecha de cualquier página.
- Calendario arranca en la fecha más antigua del histórico de línea base (2020) para poder elegir cualquier día.
Lo usa make_pbit.py; to_schema() registra las tablas/columnas nuevas en data/_schema.csv para validar referencias."""

LB_HORA = ["LB_Reboses", "LB_Agua"]          # hora en texto «HH:mm»
LB_FECHA = ["LB_Reboses", "LB_Agua", "LB_Tanques", "LB_Diario", "LB_AguaDiario", "LB_Skim", "LB_Quimica2020"]
HORA_TABLES = ["Calidad_Agua", "Calidad_Crudo", "Reboses", "tNivelesFWKO", "tNivelesTratadores", "tInterfasesTanques", "tPerfilCrudo",
               "tInterfasesSkim", "tPerfilSkim"]

EQUIPOS = ([(f"FWKO {i}", "FWKO", "Crudo y agua") for i in range(1, 6)] +
           [(e, "Tratador", "Crudo") for e in ["ET-0001", "ET-0101", "ET-0201", "ET-0301", "ET-0401", "ET-0501"]] +
           [("TK CABEZA 1", "TK cabeza", "Crudo"), ("TK CABEZA 2", "TK cabeza", "Crudo")] +
           [(t, "TK almacenamiento", "Crudo") for t in ["TK-103", "TK-203", "TK-303", "TK-0002"]] +
           [(f"SKIM {i}", "Skim", "Agua") for i in range(1, 5)] +
           [(f"TREN {i}", "Tren", "Agua") for i in range(14, 24)] +
           [(p, "Piscina", "Agua") for p in ["PISCINA 0002", "PISCINA 0004", "PISCINA 0005"]])
TIPOS_CRUDO = ["FWKO", "Tratador", "TK cabeza", "TK almacenamiento"]
TIPOS_AGUA = ["FWKO", "Skim", "Tren", "Piscina"]

HORA_DIA_DAX = ('SELECTCOLUMNS ( GENERATESERIES ( 0, 23, 1 ), "Hora", TIME ( [Value], 0, 0 ), '
                '"Etiqueta", FORMAT ( [Value], "00" ) & ":00", "Orden", [Value] + 1 )')


def dim_equipo_dax():
    rows = ",\n        ".join('{ "%s", "%s", "%s", %d }' % (e, t, a, i + 1) for i, (e, t, a) in enumerate(EQUIPOS))
    return ('DATATABLE (\n    "Equipo", STRING, "Tipo", STRING, "Área", STRING, "Orden", INTEGER,\n    {\n        ' + rows + "\n    }\n)")


def hora_col(t):
    return (f"VAR _h = {t}[Hora]\nRETURN\n    IF ( ISBLANK ( _h ), BLANK (), "
            f"TIME ( MOD ( ROUND ( ( _h - INT ( _h ) ) * 24, 0 ), 24 ), 0, 0 ) )")


CALC_COLUMNS = [(t, "Hora del día", hora_col(t), "dateTime", "hh:nn") for t in HORA_TABLES] + [
    ("Reboses", "Equipo base",
     'VAR _b = SUBSTITUTE ( Reboses[Equipo], "REBOSE ", "" )\nRETURN\n    IF ( LEFT ( _b, 12 ) = "TRATADOR ET ", "ET-" & MID ( _b, 13, 10 ), _b )', "string", None),
    ("Dim_Muestras_Agua", "Equipo base",
     'VAR _e = Dim_Muestras_Agua[Equipo muestra]\nRETURN\n    IF ( LEFT ( _e, 7 ) = "FILTRO ", MID ( _e, 10, 20 ), _e )', "string", None)] + [
    (t, "Equipo base", f'VAR _p = {t}[Punto]\nVAR _i = SEARCH ( " · ", _p, 1, 0 )\nRETURN\n    IF ( _i > 0, LEFT ( _p, _i - 1 ), _p )', "string", None)
    for t in ("LB_Diario", "LB_Alertas", "LB_Bandas")] + [
    (t, "Hora del día", f'VAR _h = {t}[Hora]\nVAR _n = IFERROR ( VALUE ( LEFT ( _h, 2 ) ), BLANK () )\nVAR _m = IFERROR ( VALUE ( MID ( _h, 4, 2 ) ), 0 )\n'
     'RETURN\n    IF ( ISBLANK ( _n ), BLANK (), TIME ( MOD ( _n + IF ( _m >= 30, 1, 0 ), 24 ), 0, 0 ) )', "dateTime", "hh:nn")
    for t in LB_HORA]

_r = lambda a, b, c, d: (a, b, c, d)
RELATIONSHIPS = [_r(t, "Hora del día", "Hora_Dia", "Hora") for t in HORA_TABLES] + [
    _r("tNivelesFWKO", "Fecha", "Calendario", "Fecha"), _r("tNivelesTratadores", "Fecha", "Calendario", "Fecha"),
    _r("tNivelesFWKO", "Equipo", "Dim_Equipo", "Equipo"), _r("tNivelesTratadores", "Equipo", "Dim_Equipo", "Equipo"),
    _r("Tanque", "Tanque", "Dim_Equipo", "Equipo"), _r("Reboses", "Equipo base", "Dim_Equipo", "Equipo"),
    _r("Dim_Muestras_Agua", "Equipo base", "Dim_Equipo", "Equipo"), _r("LB_Diario", "Equipo base", "Dim_Equipo", "Equipo"),
    _r("LB_Alertas", "Fecha", "Calendario", "Fecha"), *[_r(t, "Fecha", "Calendario", "Fecha") for t in LB_FECHA],
    *[_r(t, "Hora del día", "Hora_Dia", "Hora") for t in LB_HORA], _r("LB_Alertas", "Equipo base", "Dim_Equipo", "Equipo"),
    _r("LB_Diario", "Periodo", "Dim_Periodo", "Periodo"), _r("LB_Alertas", "Periodo", "Dim_Periodo", "Periodo"),
    _r("LB_Diario", "Variable", "Dim_Variable", "Variable"), _r("LB_Alertas", "Variable", "Dim_Variable", "Variable"),
    _r("LB_Reboses", "Equipo", "Dim_Equipo", "Equipo"), _r("LB_Agua", "Tren", "Dim_Equipo", "Equipo"),
    _r("LB_Reboses", "Periodo", "Dim_Periodo", "Periodo"), _r("LB_Agua", "Periodo", "Dim_Periodo", "Periodo"),
    _r("LB_Tanques", "Tanque", "Dim_Equipo", "Equipo"), _r("LB_Tanques", "Periodo", "Dim_Periodo", "Periodo")]

CALENDARIO_OLD = "COALESCE ( MIN ( Reboses[Fecha] ), TODAY () ) ) )"
# Fase «Prueba» del calendario: desde el primer retrolavado o desde el primer día de prueba de la línea base (Periodo «Prueba …»), lo que ocurra primero
FASE_OLD = "VAR _InicioPrueba = COALESCE ( MIN ( Retrolavados[Fecha] ), DATE ( 2100, 1, 1 ) )"
FASE_NEW = ("VAR _InicioPrueba = MIN ( COALESCE ( MIN ( Retrolavados[Fecha] ), DATE ( 2100, 1, 1 ) ), "
            "COALESCE ( MINX ( FILTER ( LB_Diario, LB_Diario[Fase] = \"Prueba\" ), LB_Diario[Fecha] ), DATE ( 2100, 1, 1 ) ) )")
PERIODOS = [("2020 marzo", "Histórico"), ("2022 Alberta", "Histórico"), ("2026", "Histórico"), ("Prueba 2027", "Prueba")]


VARIABLES = [("BSW %", "Crudo"), ("Emulsión %", "Crudo"), ("Agua libre %", "Crudo"), ("BSW fiscal %", "Crudo"), ("Horas a punto h", "Crudo"), ("G&A ppm", "Agua"), ("SST ppm", "Agua"), ("NTU", "Agua"),
             ("Remoción G&A DAF %", "Agua")]


def dim_variable_dax():
    rows = ", ".join('{ "%s", "%s", %d }' % (v, a, i + 1) for i, (v, a) in enumerate(VARIABLES))
    return 'DATATABLE ( "Variable", STRING, "Área variable", STRING, "Orden", INTEGER, { ' + rows + " } )"


def dim_periodo_dax():
    rows = ", ".join('{ "%s", "%s", %d }' % (p, f, i + 1) for i, (p, f) in enumerate(PERIODOS))
    return 'DATATABLE ( "Periodo", STRING, "Tipo de periodo", STRING, "Orden", INTEGER, { ' + rows + " } )"
CALENDARIO_NEW = "MIN ( COALESCE ( MIN ( Reboses[Fecha] ), TODAY () ), COALESCE ( MIN ( LB_Diario[Fecha] ), TODAY () ) ) ) )"


def calc_tables():
    """Tablas calculadas nuevas en formato TMSL."""
    def ccol(name, dt, fmt=None, sort=None, summ="none"):
        o = {"name": name, "type": "calculatedTableColumn", "sourceColumn": f"[{name}]", "dataType": dt, "isNameInferred": True,
             "isDataTypeInferred": True, "summarizeBy": summ}
        if fmt: o["formatString"] = fmt
        if sort: o["sortByColumn"] = sort
        return o
    return [{"name": "Hora_Dia", "columns": [ccol("Hora", "dateTime", "hh:nn"), ccol("Etiqueta", "string", sort="Orden"), ccol("Orden", "int64")],
             "partitions": [{"name": "Hora_Dia", "mode": "import", "source": {"type": "calculated", "expression": HORA_DIA_DAX}}]},
            {"name": "Dim_Equipo", "columns": [ccol("Equipo", "string", sort="Orden"), ccol("Tipo", "string"), ccol("Área", "string"), ccol("Orden", "int64")],
             "partitions": [{"name": "Dim_Equipo", "mode": "import", "source": {"type": "calculated", "expression": dim_equipo_dax()}}]},
            {"name": "Dim_Periodo", "columns": [ccol("Periodo", "string", sort="Orden"), ccol("Tipo de periodo", "string"), ccol("Orden", "int64")],
             "partitions": [{"name": "Dim_Periodo", "mode": "import", "source": {"type": "calculated", "expression": dim_periodo_dax()}}]},
            {"name": "Dim_Variable", "columns": [ccol("Variable", "string", sort="Orden"), ccol("Área variable", "string"), ccol("Orden", "int64")],
             "partitions": [{"name": "Dim_Variable", "mode": "import", "source": {"type": "calculated", "expression": dim_variable_dax()}}]}]


def apply(model_tables, rels, new_id):
    """Agrega tablas, columnas calculadas, relaciones y amplía el calendario (modifica las listas en sitio)."""
    by = {t["name"]: t for t in model_tables}
    cal = by["Calendario"]["partitions"][0]["source"]
    assert CALENDARIO_OLD in cal["expression"], "expresión de Calendario cambió"
    cal["expression"] = cal["expression"].replace(CALENDARIO_OLD, CALENDARIO_NEW, 1)
    assert FASE_OLD in cal["expression"], "fase del Calendario cambió"
    cal["expression"] = cal["expression"].replace(FASE_OLD, FASE_NEW, 1)
    for t, n, e, dt, fmt in CALC_COLUMNS:
        o = {"name": n, "type": "calculated", "expression": e, "dataType": dt, "isDataTypeInferred": True, "summarizeBy": "none"}
        if fmt: o["formatString"] = fmt
        assert n not in {c["name"] for c in by[t]["columns"]}, (t, n)
        by[t]["columns"].append(o)
    new = calc_tables()
    model_tables += new
    by.update({t["name"]: t for t in new})
    for a, b, c, d in RELATIONSHIPS:
        for x, y in ((a, b), (c, d)):
            assert y in {col["name"] for col in by[x]["columns"]}, (x, y)
        rels.append({"name": new_id(), "fromTable": a, "fromColumn": b, "toTable": c, "toColumn": d})
    return new


def to_schema(path):
    """Registra las columnas nuevas en data/_schema.csv (validación de referencias de los visuales)."""
    import csv
    rows = list(csv.reader(open(path, encoding="utf-8")))
    have = {(r[0], r[1]) for r in rows}
    add = [(t, n, "x") for t, n, *_ in CALC_COLUMNS] + [("Hora_Dia", c, "x") for c in ("Hora", "Etiqueta", "Orden")] + \
          [("Dim_Equipo", c, "x") for c in ("Equipo", "Tipo", "Área", "Orden")] + \
          [("Dim_Periodo", c, "x") for c in ("Periodo", "Tipo de periodo", "Orden")] + \
          [("Dim_Variable", c, "x") for c in ("Variable", "Área variable", "Orden")] + [("LB_Diario", "Estado KPI", "x")]
    rows += [list(a) for a in add if a[:2] not in have]
    csv.writer(open(path, "w", newline="", encoding="utf-8")).writerows(rows)
