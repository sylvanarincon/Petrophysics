"""Medidas DAX de la línea base (las incorpora make_pbit.py y se registran en data/_measures.csv para validar referencias)."""
MEASURES = [
    ("LB_Diario", "LB Valor prueba", 'CALCULATE ( AVERAGE ( LB_Diario[Valor] ), LB_Diario[Fase] = "Prueba" )', "0.00"),
    ("LB_Diario", "LB Mediana histórica", 'CALCULATE ( MEDIAN ( LB_Diario[Valor] ), LB_Diario[Fase] = "Histórico" )', "0.00"),
    ("LB_Bandas", "LB P10", "MIN ( LB_Bandas[P10] )", "0.00"),
    ("LB_Bandas", "LB P50", "MIN ( LB_Bandas[P50] )", "0.00"),
    ("LB_Bandas", "LB P90", "MIN ( LB_Bandas[P90] )", "0.00"),
    ("LB_Bandas", "LB KPI", "MIN ( LB_Bandas[KPI] )", "0.00"),
    ("LB_Alertas", "Alertas críticas", "CALCULATE ( COUNTROWS ( LB_Alertas ), LB_Alertas[Nivel] = 3 ) + 0", "0"),
    ("LB_Alertas", "Alertas", "CALCULATE ( COUNTROWS ( LB_Alertas ), LB_Alertas[Nivel] = 2 ) + 0", "0"),
    ("LB_Alertas", "Días similares al histórico", "CALCULATE ( COUNTROWS ( LB_Alertas ), LB_Alertas[Nivel] = 1 ) + 0", "0"),
    ("LB_Alertas", "Días mejores que el histórico", "CALCULATE ( COUNTROWS ( LB_Alertas ), LB_Alertas[Nivel] = 0 ) + 0", "0"),
    ("LB_Alertas", "Puntos en alerta último día",
     "VAR _d = MAX ( LB_Alertas[Fecha] ) RETURN CALCULATE ( DISTINCTCOUNT ( LB_Alertas[Punto] ), LB_Alertas[Fecha] = _d, LB_Alertas[Nivel] >= 2 ) + 0", "0"),
    ("LB_Alertas", "Último día de prueba", "MAX ( LB_Alertas[Fecha] )", "dd/mm/yyyy"),
    ("LB_Alertas", "Color nivel alerta", 'SWITCH ( MAX ( LB_Alertas[Nivel] ), 3, "#F4B6B6", 2, "#FCE3B0", 0, "#CDEBD0", "#FFFFFF" )', None),
]
if __name__ == "__main__":
    import sys, csv
    p = sys.argv[1]
    rows = [r for r in csv.DictReader(open(p, encoding="utf-8")) if not r["TableName"].startswith("LB_")]
    flds = list(rows[0].keys())
    for t, n, e, f in MEASURES:
        r = {k: "" for k in flds}; r.update(TableName=t, Name=n, Expression=e, DisplayFolder="Línea base")
        rows.append(r)
    w = csv.DictWriter(open(p, "w", newline="", encoding="utf-8"), fieldnames=flds); w.writeheader(); w.writerows(rows)
    print(len(rows))
