"""Medidas DAX de la línea base (las incorpora make_pbit.py y se registran en data/_measures.csv para validar referencias)."""
MEASURES = [
    ("LB_Diario", "LB Valor prueba", 'CALCULATE ( AVERAGE ( LB_Diario[Valor] ), LB_Diario[Fase] = "Prueba" )', "0.00"),
    ("LB_Diario", "LB Mediana histórica", 'CALCULATE ( MEDIAN ( LB_Diario[Valor] ), LB_Diario[Fase] = "Histórico" )', "0.00"),
    ("LB_Bandas", "LB P10", "CALCULATE ( MIN ( LB_Bandas[P10] ), TREATAS ( VALUES ( LB_Diario[Clave] ), LB_Bandas[Clave] ) )", "0.00"),
    ("LB_Bandas", "LB P50", "CALCULATE ( MIN ( LB_Bandas[P50] ), TREATAS ( VALUES ( LB_Diario[Clave] ), LB_Bandas[Clave] ) )", "0.00"),
    ("LB_Bandas", "LB P90", "CALCULATE ( MIN ( LB_Bandas[P90] ), TREATAS ( VALUES ( LB_Diario[Clave] ), LB_Bandas[Clave] ) )", "0.00"),
    ("LB_Bandas", "LB KPI", "CALCULATE ( MIN ( LB_Bandas[KPI] ), TREATAS ( VALUES ( LB_Diario[Clave] ), LB_Bandas[Clave] ) )", "0.00"),
    ("LB_Alertas", "Alertas críticas", "CALCULATE ( COUNTROWS ( LB_Alertas ), LB_Alertas[Nivel] = 3 ) + 0", "0"),
    ("LB_Alertas", "Alertas", "CALCULATE ( COUNTROWS ( LB_Alertas ), LB_Alertas[Nivel] = 2 ) + 0", "0"),
    ("LB_Alertas", "Días similares al histórico", "CALCULATE ( COUNTROWS ( LB_Alertas ), LB_Alertas[Nivel] = 1 ) + 0", "0"),
    ("LB_Alertas", "Días mejores que el histórico", "CALCULATE ( COUNTROWS ( LB_Alertas ), LB_Alertas[Nivel] = 0 ) + 0", "0"),
    ("LB_Alertas", "Puntos en alerta último día",
     "VAR _d = MAX ( LB_Alertas[Fecha] ) RETURN CALCULATE ( DISTINCTCOUNT ( LB_Alertas[Punto] ), LB_Alertas[Fecha] = _d, LB_Alertas[Nivel] >= 2 ) + 0", "0"),
    ("LB_Alertas", "Último día de prueba", "MAX ( LB_Alertas[Fecha] )", "dd/mm/yyyy"),
    ("LB_Alertas", "Color nivel alerta", 'SWITCH ( MAX ( LB_Alertas[Nivel] ), 3, "#F4B6B6", 2, "#FCE3B0", 0, "#CDEBD0", "#FFFFFF" )', None),
]
# ---------------------------------------------------------------- SCADA histórico y detalle de equipo (model_ext.py)
_COLOR = """VAR _v = [LB valor día]
VAR _p10 = MIN ( LB_Bandas[P10] )
VAR _p90 = MIN ( LB_Bandas[P90] )
VAR _k = MIN ( LB_Bandas[KPI] )
VAR _mayor = MIN ( LB_Bandas[Mejor si] ) = "Mayor"
VAR _peor = IF ( _mayor, _v < _p10, _v > _p90 )
VAR _mejor = IF ( _mayor, _v > _p90, _v < _p10 )
VAR _fuera = NOT ISBLANK ( _k ) && _v > _k
RETURN
    IF ( ISBLANK ( _v ), BLANK (),
        IF ( _fuera && _peor, {c3}, IF ( _fuera || _peor, {c2}, IF ( _mejor, {c0}, {c1} ) ) ) )"""
_MSG = """VAR _n = COUNTROWS ( LB_Alertas )
VAR _c = CALCULATE ( COUNTROWS ( LB_Alertas ), LB_Alertas[Nivel] = 3 ) + 0
VAR _a = CALCULATE ( COUNTROWS ( LB_Alertas ), LB_Alertas[Nivel] = 2 ) + 0
VAR _top =
    TOPN ( 2, FILTER ( LB_Alertas, LB_Alertas[Nivel] >= 2 ), LB_Alertas[Nivel], DESC, LB_Alertas[Fecha], DESC, LB_Alertas[Clave], ASC )
VAR _txt =
    CONCATENATEX ( _top,
        FORMAT ( LB_Alertas[Fecha], "dd/mm/yyyy" ) & " · " & LB_Alertas[Punto] & " · " & LB_Alertas[Variable] & " = "
            & FORMAT ( LB_Alertas[Valor], "0.00" ) & " → " & LB_Alertas[Estado] & ". " & COALESCE ( LB_Alertas[Comportamiento similar], "" ),
        "   |   ", LB_Alertas[Nivel], DESC )
RETURN
    IF ( ISBLANK ( _n ),
        "Sin datos de prueba en las fechas elegidas · elija días de la prueba para compararlos con el histórico",
        IF ( _c + _a = 0,
            "✔ Sin alertas: los " & _n & " valores de prueba de estas fechas están dentro del rango histórico o mejor",
            "⚠ " & _c & " críticas y " & _a & " alertas fuera del rango histórico · " & _txt ) )"""
_EQ = lambda col: f"COALESCE ( AVERAGE ( tNivelesFWKO[{col}] ), AVERAGE ( tNivelesTratadores[{col}] ) )"
_EQB = lambda col: f"CALCULATE ( MIN ( LB_Bandas[{col}] ), TREATAS ( VALUES ( Dim_Equipo[Equipo] ), LB_Bandas[Equipo base] ) )"
PAGINAS_DETALLE = {"fwko": "Detalle FWKO y tratador", "tanque": "Detalle de tanque", "agua": "Detalle de agua · skim, tren y piscina"}
MEASURES += [
    ("LB_Diario", "LB valor día", "CALCULATE ( AVERAGE ( LB_Diario[Valor] ), TREATAS ( VALUES ( Calendario[Fecha] ), LB_Diario[Fecha] ) )", "0.00"),
    ("LB_Diario", "Color LB día", _COLOR.format(c3='"#F4B6B6"', c2='"#FCE3B0"', c0='"#CDEBD0"', c1='"#FFFFFF"'), None),
    ("LB_Diario", "Estado LB día", _COLOR.format(c3='"Crítico"', c2='"Alerta"', c0='"Mejor que el histórico"', c1='"Similar al histórico"'), None),
    ("LB_Alertas", "Mensaje alerta histórica", _MSG, None),
    ("LB_Alertas", "Color mensaje alerta",
     "VAR _c = CALCULATE ( COUNTROWS ( LB_Alertas ), LB_Alertas[Nivel] = 3 ) + 0\n"
     "VAR _a = CALCULATE ( COUNTROWS ( LB_Alertas ), LB_Alertas[Nivel] = 2 ) + 0\n"
     'RETURN IF ( ISBLANK ( COUNTROWS ( LB_Alertas ) ), "#6D6E71", IF ( _c > 0, "#CC0000", IF ( _a > 0, "#B26B00", "#2E8540" ) ) )', None),
    ("Dim_Equipo", "Equipo seleccionado", 'SELECTEDVALUE ( Dim_Equipo[Equipo], "Varios equipos (use el selector o la obtención de detalles)" )', None),
    ("Dim_Equipo", "Título detalle equipo",
     '"Detalle de " & [Equipo seleccionado] & IF ( HASONEVALUE ( Dim_Equipo[Equipo] ), " · " & SELECTEDVALUE ( Dim_Equipo[Tipo] ) ) & " · "\n'
     '    & FORMAT ( MIN ( Calendario[Fecha] ), "dd/mm/yyyy" ) & IF ( MIN ( Calendario[Fecha] ) <> MAX ( Calendario[Fecha] ), " a " & FORMAT ( MAX ( Calendario[Fecha] ), "dd/mm/yyyy" ) )', None),
    ("Dim_Equipo", "Eq nivel total mm", _EQ("Nivel_total_mm"), "0"),
    ("Dim_Equipo", "Eq interfase crudo-emulsión mm", _EQ("Int_crudo_emulsion_mm"), "0"),
    ("Dim_Equipo", "Eq interfase emulsión-agua mm", _EQ("Int_emulsion_agua_mm"), "0"),
    ("Dim_Equipo", "Eq espesor emulsión mm", _EQ("Espesor_emulsion_mm"), "0"),
    ("Dim_Equipo", "Eq temperatura °F", _EQ("Temperatura_F"), "0.0"),
    ("Dim_Equipo", "Eq tiempo residencia h", _EQ("Tiempo_residencia_h"), "0.0"),
    ("Dim_Equipo", "Eq caudal entrada BPD", _EQ("Caudal_entrada_BPD"), "#,0"),
    ("Dim_Equipo", "Eq LB P10", _EQB("P10"), "0.00"),
    ("Dim_Equipo", "Eq LB P50", _EQB("P50"), "0.00"),
    ("Dim_Equipo", "Eq LB P90", _EQB("P90"), "0.00"),
    ("Dim_Equipo", "Eq LB KPI", _EQB("KPI"), "0.00"),
    ("Dim_Equipo", "Eq LB prueba", 'CALCULATE ( AVERAGE ( LB_Diario[Valor] ), LB_Diario[Fase] = "Prueba", TREATAS ( VALUES ( LB_Bandas[Variable] ), LB_Diario[Variable] ) )', "0.00"),
    ("Dim_Equipo", "Eq alertas",
     "CALCULATE ( COUNTROWS ( LB_Alertas ), TREATAS ( VALUES ( Dim_Equipo[Equipo] ), LB_Alertas[Equipo base] ), LB_Alertas[Nivel] >= 2 ) + 0", "0"),
    ("Dim_Equipo", "Eq estado",
     'VAR _a = [Eq alertas]\nRETURN IF ( _a > 0, "⚠ " & _a & " alertas vs histórico", "✔ sin alertas" )', None),
    ("Dim_Equipo", "Eq mensaje alerta", "CALCULATE ( [Mensaje alerta histórica], TREATAS ( VALUES ( Dim_Equipo[Equipo] ), LB_Alertas[Equipo base] ) )", None),
    ("Dim_Equipo", "Eq color alerta", "CALCULATE ( [Color mensaje alerta], TREATAS ( VALUES ( Dim_Equipo[Equipo] ), LB_Alertas[Equipo base] ) )", None),
    ("Hora_Dia", "Lecturas en la hora",
     "VAR _n = COUNTROWS ( Reboses ) + COUNTROWS ( Calidad_Agua ) + COUNTROWS ( Calidad_Crudo ) + COUNTROWS ( tNivelesFWKO ) + COUNTROWS ( tNivelesTratadores )\n"
     "    + COUNTROWS ( tInterfasesTanques ) + COUNTROWS ( tPerfilCrudo ) + COUNTROWS ( tInterfasesSkim ) + COUNTROWS ( tPerfilSkim )\n    + COUNTROWS ( LB_Reboses ) + COUNTROWS ( LB_Agua )\nRETURN IF ( _n > 0, _n )", "0"),
    ("Dim_Equipo", "Página detalle equipo",
     'VAR _t = SELECTEDVALUE ( Dim_Equipo[Tipo] )\nRETURN\n    SWITCH ( TRUE (),\n'
     '        _t IN { "FWKO", "Tratador" }, "%s",\n        _t IN { "TK cabeza", "TK almacenamiento" }, "%s",\n'
     '        _t IN { "Skim", "Tren", "Piscina" }, "%s",\n        BLANK () )' % (PAGINAS_DETALLE["fwko"], PAGINAS_DETALLE["tanque"], PAGINAS_DETALLE["agua"]), None),
    ("Dim_Equipo", "Texto botón detalle",
     'VAR _e = SELECTEDVALUE ( Dim_Equipo[Equipo] )\nRETURN IF ( ISBLANK ( _e ), "Elija un equipo", "Ver gráficas de " & _e & "  ▸" )', None),
    # ------------------------------------------------------------ hoja única «Histórico y prueba · Agua y crudo»: días fuera de parámetros
    ("LB_Diario", "Puntos fuera de KPI", 'CALCULATE ( COUNTROWS ( LB_Diario ), LB_Diario[Estado KPI] = "Fuera de KPI" )', "0"),
    ("LB_Diario", "Días con datos fuera de KPI",
     'COUNTROWS ( FILTER ( VALUES ( LB_Diario[Fecha] ), CALCULATE ( COUNTROWS ( LB_Diario ), LB_Diario[Estado KPI] = "Fuera de KPI" ) > 0 ) ) + 0', "0"),
    ("LB_Diario", "Días fuera de KPI 2022", 'CALCULATE ( [Días con datos fuera de KPI], LB_Diario[Periodo] = "2022 Alberta" )', "0"),
    ("LB_Diario", "Días fuera de KPI 2026", 'CALCULATE ( [Días con datos fuera de KPI], LB_Diario[Periodo] = "2026" )', "0"),
    ("LB_Diario", "Días fuera de KPI prueba", 'CALCULATE ( [Días con datos fuera de KPI], LB_Diario[Fase] = "Prueba" )', "0"),
    ("LB_Diario", "% dentro de KPI", "AVERAGE ( LB_Diario[Dentro_KPI_pct] )", "0.0"),
    ("LB_Diario", "Color fuera de KPI", 'IF ( CALCULATE ( COUNTROWS ( LB_Diario ), LB_Diario[Estado KPI] = "Fuera de KPI" ) > 0, "#F4B6B6", "#FFFFFF" )', None),
]

if __name__ == "__main__":
    import sys, csv
    p = sys.argv[1]
    rows = [r for r in csv.DictReader(open(p, encoding="utf-8")) if r["Name"] not in {m[1] for m in MEASURES}]
    flds = list(rows[0].keys())
    for t, n, e, f in MEASURES:
        r = {k: "" for k in flds}; r.update(TableName=t, Name=n, Expression=e, DisplayFolder="Línea base")
        rows.append(r)
    w = csv.DictWriter(open(p, "w", newline="", encoding="utf-8"), fieldnames=flds); w.writeheader(); w.writerows(rows)
    print(len(rows))
