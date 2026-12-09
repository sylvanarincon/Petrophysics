# Conectar las tablas nuevas de la Power App al tablero

Tablas del documento "Tablas para el Power BI · Captura Rubiales": `tNivelesFWKO`, `tNivelesTratadores` y `tNovedades`, más las columnas nuevas de Retrolavados (`Lado filtro`, `Producto remojo`).

El tablero (`Tablero_Diario_Rubiales_SCADA.pbix`) ya trae los visuales conectados a estas tablas. Hasta que hagas estos pasos, esos visuales muestran un aviso de campo faltante; el resto del informe funciona igual. Se hace **una sola vez**, en Power BI Desktop, sin instalar nada.

## 1. Crear las tres consultas

1. Abre el pbix y ve a **Inicio › Transformar datos**.
2. **Nuevo origen › Consulta en blanco** › **Editor avanzado**.
3. Borra lo que aparezca, pega todo el contenido de `tNivelesFWKO.m` y da **Listo**.
4. Cambia el nombre de la consulta a exactamente **tNivelesFWKO**.
5. Repite con `tNivelesTratadores.m` (nombre **tNivelesTratadores**) y `tNovedades.m` (nombre **tNovedades**).

Las consultas usan el mismo parámetro `Archivo Excel` que el resto del tablero. Si el Excel todavía no tiene alguna tabla, la consulta devuelve una tabla vacía y la actualización no falla.

## 2. Volumen útil de FWKO y tratadores

La primera línea de `tNivelesFWKO` y `tNivelesTratadores` es:

```
Volumenes = [#"FWKO 1" = null, #"FWKO 2" = null, ...],
```

Cambia cada `null` por el volumen útil del equipo en bbl (por ejemplo `#"FWKO 1" = 9500`). Con eso se calcula `Tiempo_residencia_h` = volumen útil ÷ `Caudal_entrada_BPD` × 24 (vacío si el equipo está fuera de servicio o sin caudal).

## 3. Columnas nuevas de Retrolavados

Abre la consulta **Retrolavados** › **Editor avanzado**, reemplaza todo por el contenido de `Retrolavados_reemplazo.m` y da **Listo**. Agrega `Lado filtro` y `Producto remojo`; si la app trae el lado, se usa ese; si no, se toma del nombre del filtro como antes.

## 4. Relaciones con la fecha

**Cerrar y aplicar**. Luego, en **Vista de modelo**, arrastra `Calendario[Fecha]` sobre:

- `tNivelesFWKO[Fecha]`
- `tNivelesTratadores[Fecha]`
- `tNovedades[Fecha]`

Cardinalidad uno a varios, dirección de filtro única. Así el filtro de fecha del encabezado también filtra estas tablas.

## 5. Guardar y publicar

Guarda el pbix y publícalo. Las tablas se llenan con **Datos › Actualizar todo** en el .xlsm (Retrolavados con el botón **Importar Power Apps** de la hoja Registro) y luego con la actualización del Power BI.

## Dónde aparece cada tabla

| Página | Qué se agregó (al final de la página) |
|---|---|
| Reporte diario | Novedades del día de todas las secciones; resumen de FWKO y tratadores |
| SCADA planta | Novedades de todas las secciones |
| SCADA crudo | Tablas de nivel, interfases, espesor, temperatura, caudal y tiempo de residencia de FWKO 1–5 y tratadores ET; tiempo de residencia por equipo (referencia FWKO 3–6 h); espesor de emulsión de FWKO y temperatura de tratadores en el tiempo; novedades de crudo |
| SCADA agua | Novedades de agua |
| SCADA retro | Química de remojo por producto y por tren; novedades de retrolavados |
| SCADA inventario | Novedades de química y producción |
| 6 · Perfiles | Novedades de tanques, perfil, interfases y drenajes |
| 7 · Skim tanks | Novedades de perfil, interfases y O/W de skims |

Cada sección de la app se asigna a un área: Crudo (Reboses, FWKO, Tratadores, Tanques, Perfil crudo, Interfases tanques, Drenajes), Agua (Calidad agua, Retrolavados, Perfil skim, Interfases skim, Skim entrada salida) y Química y producción (Niveles, Bodega, PPM objetivo, Producción).
