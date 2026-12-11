# Línea base y consultas nuevas en el Power BI

## Opción A (recomendada): plantilla con todo incorporado

`powerbi/Tablero_Diario_Rubiales_SCADA_con_consultas.pbit` trae el informe completo y las consultas nuevas ya cargadas en Power Query:

- `tNivelesFWKO`, `tNivelesTratadores`, `tNovedades` y Retrolavados con Lado filtro y Producto remojo.
- `LB_Reboses`, `LB_Agua`, `LB_AguaDiario`, `LB_Tanques`, `LB_Skim`, `LB_Quimica2020`, `LB_Resumen`.
- Los parámetros `Archivo Linea Base` e `InicioPrueba`.

Pasos:

1. Suba `linea_base/Linea_Base_Rubiales.xlsx` a cualquier carpeta del SharePoint **ReporteDiarioCampoRubiales**, el mismo sitio del Excel del reporte diario. La consulta lo busca por nombre.
2. Doble clic en el `.pbit`. Power BI pide iniciar sesión en SharePoint (cuenta de la organización) y carga todas las tablas.
3. **Archivo › Guardar como** `Tablero_Diario_Rubiales_SCADA.pbix`. Desde ahí se usa como siempre.

Si alguna tabla de la Power App todavía no existe en el Excel (por ejemplo `tNivelesFWKO`), la consulta devuelve la tabla vacía y no falla.

## Opción B: pegar las consultas a mano en el .pbix

Use esta opción si prefiere conservar el .pbix actual.

1. Abra **Transformar datos**.
2. Para cada archivo `.m`, en este orden: **Nueva fuente › Consulta en blanco › Editor avanzado**. Pegue el contenido y renombre la consulta con el nombre del archivo, sin `.m`.
   1. `Archivo Linea Base`
   2. `InicioPrueba`
   3. `LB_Reboses`
   4. `LB_Agua`
   5. `LB_AguaDiario`
   6. `LB_Tanques`
   7. `LB_Skim`
   8. `LB_Quimica2020`
   9. `LB_Resumen`
3. Repita lo mismo con los `.m` de `consultas_nuevas`.
4. **Cerrar y aplicar.**

## Cómo funciona la comparación

- `LB_Reboses` y `LB_Agua` juntan la historia (2020 marzo, 2022 Alberta, 2026) con lo capturado en la Power App desde `InicioPrueba` (1-ene-2027). Lo capturado aparece en Periodo como "Prueba 2027".
- Colores por periodo: ámbar = 2020, gris = 2022 Alberta, negro = 2026, rojo = prueba.
- El selector **Mes del año** compara el mismo mes en cada periodo.
- **Para ver la página funcionando antes de 2027:** en Transformar datos › `InicioPrueba` ponga 1-oct-2026 y actualice.
- En `LB_Agua`, la lista `TrenesVertimiento = {"TREN 15"}` define qué trenes van a vertimiento (KPI G&A 1 ppm).
- En `tNivelesFWKO` y `tNivelesTratadores` faltan los volúmenes útiles (bbl): editar el registro `Volumenes` al inicio de cada consulta.

## Regenerar

```
python3 generador/make_pbit.py <pbix_con_modelo> <pbix_informe> powerbi/consultas_nuevas powerbi/consultas_linea_base linea_base/Linea_Base_Rubiales.xlsx salida.pbit
```
