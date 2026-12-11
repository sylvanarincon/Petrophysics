"""Formato del Excel de línea base: anchos de columna, fechas legibles, encabezado fijo y filtros (sin ####)."""
import sys, datetime, openpyxl
from openpyxl.styles import Font, PatternFill
wb = openpyxl.load_workbook(sys.argv[1])
for ws in wb:
    for c in ws[1]:
        c.font = Font(bold=True, color="FFFFFF"); c.fill = PatternFill("solid", fgColor="CC0000")
    ws.freeze_panes = "A2"; ws.auto_filter.ref = ws.dimensions
    for col in ws.iter_cols(min_row=1, max_row=min(ws.max_row, 400)):
        head = str(col[0].value or ""); w = len(head)
        for c in col[1:]:
            if isinstance(c.value, datetime.datetime):
                c.number_format = "yyyy-mm-dd" if (c.value.hour, c.value.minute) == (0, 0) and head in ("Fecha",) else "yyyy-mm-dd hh:mm"
                w = max(w, 16)
            elif isinstance(c.value, float):
                c.number_format = "0.000"; w = max(w, 8)
            elif c.value is not None:
                w = max(w, min(len(str(c.value)), 40))
        ws.column_dimensions[col[0].column_letter].width = w + 3
wb.save(sys.argv[2]); print("ok", [ws.title for ws in wb])
