# Rubiales CPF-2 · Tablero de tratamiento químico (Halliburton)

El tablero usa la paleta corporativa de Halliburton: rojo `#CC0000`, negro `#231F20` y grises, sobre fondo claro y con estilo de simulador (HYSYS) en las pantallas de proceso.

> **Novedad:** todo el .pbix funciona **sin instalar nada** (ni Tabular Editor ni medidas nuevas). Las pantallas SCADA ahora son nativas: el diagrama es una imagen y cada número encima es una tarjeta de Power BI en vivo, con color verde / ámbar / rojo según el KPI.

| Archivo | Para qué |
|---|---|
| `powerbi/Tablero_Diario_Rubiales_SCADA_con_consultas.pbit` | **El archivo que se abre.** Plantilla con todo el modelo (consultas, histórico, medidas) y el informe: Reporte diario, pantallas SCADA, SCADA histórico, 3 hojas de detalle por equipo, línea base y tus hojas originales. Al abrirla se guarda como `.pbix`. |
| `Tablero_Rubiales.html` | Vista previa sin Power BI (doble clic). Permite hacer clic sobre un equipo del diagrama. |
| `powerbi/Tema_Halliburton_Rubiales.json` | Tema corporativo (ya viene aplicado en el .pbix) |
| `powerbi/opcional_medidas_svg/` | Versión anterior con medidas SVG (requiere Tabular Editor). **Ya no hace falta.** |
| `maquetas/` | Cómo se ve cada pantalla y la distribución de las páginas nuevas |
| `generador/` | Código que arma todo y valida el .pbix contra los esquemas oficiales de Microsoft |

## Conexión de datos

El modelo lee `Reporte Tratamiento Quimico Rubiales.xlsm` desde el SharePoint `halliburton.sharepoint.com/sites/ReporteDiarioCampoRubiales` y toma el más reciente. Para ver datos nuevos, pulsa **Inicio › Actualizar** e inicia sesión con tu cuenta de Halliburton si te lo pide.

## Power BI: pasos

1. Abre `Tablero_Diario_Rubiales_SCADA_con_consultas.pbit` (no un .pbix viejo). Confirma la ruta del Excel de línea base, inicia sesión y luego **Archivo › Guardar como** `.pbix`.
   - Arriba de cada hoja: **Fecha · Hora del reporte · Fase**, sincronizados en todas las hojas. Detalle en `powerbi/consultas_linea_base/LEEME_consultas.md`.
2. Si pide credenciales, inicia sesión con tu cuenta de Halliburton y pulsa **Inicio › Actualizar**.
3. Las páginas SCADA y algunas hojas son **altas**: baja con la rueda del ratón para ver alertas, tiempos de residencia y gráficas.
4. Si algo no abre o se ve vacío, mándame una captura del mensaje.

## Colores

- Gráficas, tema y **botones de navegación** usan rojo, negro, grises y ámbar de Halliburton (verde solo para "en rango").
- Los botones de navegación ahora son **transparentes** sobre las etiquetas rojo/blanco; ya no salen como bloques azules.
- En los diagramas SCADA el agua **sigue en azul**, como estaba.
- Los colores de cada serie quedan fijos en cada gráfica, así que se ven igual aunque Power BI no cargue el tema.

## Cómo funcionan las pantallas SCADA

- El diagrama es una imagen fija de la planta. **Cada número encima es una tarjeta en vivo** con su filtro de equipo:
  - **verde**: en rango;
  - **ámbar**: cerca del límite (≥ 85 % del KPI, o entre ±10 y ±25 % del objetivo en las bombas);
  - **rojo**: fuera de KPI.
- Las tarjetas responden a la **fecha y la fase** del encabezado.
- Los paneles internos de antes (perfil de deshidratación, remoción de O/W, retrolavados, eficiencia, resumen de alarmas, bodega y alertas de inventario) siguen en su lugar, ahora como gráficas y tarjetas nativas en vivo.
- Los selectores de equipo, tanque, punto de inyección y producto están **debajo del diagrama**. Solo filtran las gráficas de análisis, porque el diagrama siempre muestra la planta completa.
- **Interfase en vivo dentro de cada tanque** dibujado (TK cabeza 1, TK-103/203/303 y skims 1–4), en Reporte diario, Planta, Crudo, Perfiles y Skims:
  - Crudo: columna apilada 0–altura del tanque con colchón de agua, emulsión y crudo, más nivel, interfase E/A, emulsión y colchón.
  - Skims: lodos y agua útil, más nata, emulsión y lodos.
  - Los FWKO y tratadores no tienen nivel de interfase en el Excel, así que no la muestran.
- **Indicadores de agua por etapa dentro del diagrama** de Planta y Reporte diario: franja inferior con O/W, SST, NTU y pH en vivo y semáforo, desde entrada FWKO hasta piscina 0005.
- En Power BI no se puede hacer clic dentro de la imagen para elegir un equipo; eso solo funciona en la vista HTML.

## Páginas del informe

| Página | Qué trae |
|---|---|
| **Reporte diario** (nueva) | La interfase de los tanques y los indicadores de agua por etapa salen **dentro del diagrama SCADA**. Las **novedades operativas** se toman del Excel (Calidad_Crudo › Novedades operativas y comentarios; observaciones de interfases). |
| ↳ detalle | Elige un día en la fecha. Trae:<ul><li>Tarjetas de producción de crudo, agua FWKO, agua a flotación y natas, más los KPI de BSW, fiscalización, G&A y SST.</li><li>La planta completa con valores en vivo.</li><li>Tablas de química inyectada en **todos los puntos de crudo y agua** (producto, punto, GPD, ppm real, ppm objetivo y desviación), con GPD por producto.</li><li>BSW y O/W por etapa del día.</li><li>Un cuadro de **observaciones** para escribir en Desktop y las observaciones registradas en el Excel.</li></ul> |
| SCADA · Planta CPF-2 | Trenes DAF y filtros **1–21**. Planta completa en un solo diagrama, sin balance de energía ni tabla de corrientes. Muestra FWKO 1–5, TK cabeza, Houttuin, HE, tratadores, TK 103/203/303, skims, trenes DAF 15–23, filtros y piscina 0005, con cargas y variables instantáneas. Debajo: tendencias de carga, BSW y O/W. |
| SCADA · Deshidratación de crudo | Diagrama en vivo y debajo:<ul><li>**Alertas FWKO → TK cabeza 1**: rojo si el BSW de salida del FWKO pasa de 25 % (no debe entrar a TK cabeza), ámbar si pasa de 20 %.</li><li>Alertas del sistema: salida FWKO, TK cabeza ≤ 8 %, tratadores ≤ 1,5 %, fiscalizado ≤ 0,5 %, fiscalización ≤ 12 h.</li><li>**Tiempos de residencia**: TK cabeza y almacenamiento (llenado + fiscalización), con skims en tarjeta.</li><li>Selectores: equipo (FWKO 1–5, TK cabeza, tratadores), tanque (TK cabeza 1, TK-103/203/303), etapa/tanque, punto de inyección y producto.</li><li>Gráficas: BSW por hora, BSW y emulsión por equipo, sistema, perfil, interfases, dosis por punto, producto por punto y fiscalización por recibo.</li></ul> |
| SCADA · Tratamiento de agua | **Trenes DAF 1–21** (con dosis CL/FL/CO por tren) y **filtros de los trenes 1–21** (NTU y recuperación de ΔP). Sistema completo FWKO → skim → flotación → filtros → **piscina 0005**; las piscinas 0002 y 0004 aparecen fuera de servicio. Debajo:<ul><li>KPI de inyección con alerta: G&A ≤ 5, SST ≤ 5, NTU ≤ 50.</li><li>Selectores: equipo, skim, punto de aplicación y **tipo de producto**.</li><li>Gráficas tren por tren y skim por skim, piscina 0005 y producto vs punto.</li><li>Sección de **química consumida en retrolavados**, con tabla de proyección a 1, 7 y 30 días por tren.</li></ul> |
| SCADA · Retrolavados | Matriz de los **trenes 1–21** (filtros A/B/C). El Excel solo trae datos de los trenes 14–21; los demás muestran —. Debajo:<ul><li>Selectores de tren, filtro y lado.</li><li>**Eficiencia**: recuperación de ΔP por tren, psi por galón y ΔP antes/después.</li><li>Recuperación por filtro, química y remojo, y dispersión por evento.</li></ul> |
| SCADA · Inventario de química | Como antes: **cada tote se llena según su nivel** (columna en vivo 0–15 días; rojo < 2 d, ámbar < 5 d, color del producto si está bien), tarjetas de puntos en alerta y bodega por producto. Debajo, la **proyección de alertas** (días de stock por punto con semáforo) y la tabla de días a consumo inyectado. |
| 2 · Crudo · Multivariable | "Rebose" = **muestra tomada a la salida** de cada FWKO, TK cabeza y tratador. Se agregó el selector de **tanque de almacenamiento** (TK 103/203/303). |
| 4 · Calidad y fiscalización | Nuevo selector **sistema / equipo / tanque de fiscalización**, que incluye TK 103/203/303, con su gráfica de BSW diario. |
| 5 · Inventarios y tanqueos | Nueva sección abajo: **puntos críticos por tanquear** (≤ 5 días) de crudo y agua, y tabla de galones y próximo tanqueo. |
| 6 · Perfiles de tanques | Rehecha como **SCADA de TK cabeza 1, TK-103, 203 y 303**:<ul><li>Cada tanque con su interfase en vivo y BSW tope, medio y fondo marcados a su altura.</li><li>Resumen por tanque con semáforo: emulsión, sólidos, fondo–tope, reposo, colchón, emulsión en interfase y drenaje.</li><li>Debajo, **todas las medidas de resumen como bullets** (barra = valor, línea roja = KPI, ámbar = atención).</li><li>Una lectura de ingeniería de deshidratación y clarificación, y tendencias.</li></ul> |
| 7 · Skim tanks | Rehecha como **SCADA de skims 1–4**:<ul><li>Lodos y agua útil en vivo dentro de cada skim.</li><li>Nata, emulsión, aceite libre, % emulsión en nata, O/W de entrada y salida, remoción y tR por skim, con semáforo.</li><li>Franja de tiempo de residencia y recuperación: caudal, **natas recuperadas**, tR del sistema y rompedor.</li><li>Bullets por skim.</li><li>**Tabla de cálculo del tiempo de residencia** (agua útil × volumen / altura ÷ caudal por skim × 24) y natas vs tR.</li></ul> |
| 8 · Agua · Indicadores | Solo **piscina 0005** (inyección). Nuevos selectores de equipo y punto de inyección. Debajo: **tren por tren**, **skim por skim**, filtros por tren y química por punto y producto. |
| 10 · Retrolavados | Trenes 1–21 en el SCADA; en esta hoja, los trenes del Excel (14–21). **Se conservan** filtro vs %, ΔP antes/después y promedios. Se agregaron:<ul><li>Selector de lado.</li><li>Eficiencia por tren, psi/galón, retrolavados y química por tren y costo por día.</li><li>Dos dispersiones multivariable que responden a los selectores de tren, filtro y lado.</li></ul> |

Las páginas 3 (dosificación) y 9 (clarificación) no cambian. Después siguen tus 16 hojas originales, con los colores de Halliburton.

## Líneas y alertas de KPI

| KPI | Valor | Dónde |
|---|---|---|
| BSW fiscalizado | ≤ 0,50 % | Línea en las gráficas de BSW (páginas 2, 4 y 6) y alertas del SCADA |
| Tiempo de fiscalización | ≤ 12 h | Línea en el seguimiento de fiscalización; alerta en el SCADA |
| Vertimiento: grasas y aceites / SST | ≤ 1,0 ppm / ≤ 5,0 ppm | Línea de referencia en la remoción de O/W (las piscinas de vertimiento 0002 y 0004 están fuera de servicio) |
| Inyección: grasas y aceites / SST / turbidez | ≤ 5,0 ppm / ≤ 5,0 ppm / ≤ 50 NTU | Líneas en la página 8; alertas en SCADA agua |

> ⚠️ En la tabla de KPIs del Excel, **el SST de inyección dice 15 ppm**. Las líneas y el SCADA ya usan 5,0 ppm, pero los medidores de tus hojas originales toman el valor del Excel: corrígelo allí a 5.

## Ajustes de esta versión

- **Trenes 1–21** en los diagramas de Planta, Reporte diario y Agua. Los trenes sin datos en el Excel muestran la tarjeta vacía hasta que se registren (el Excel trae hoy salida de trenes 15–23 y filtros 14–21; los trenes 22 y 23 no se dibujan).
- **Alarmas más grandes**: el número de cada tarjeta del resumen de alarmas va a 18–30 pt según el espacio, con título de 11 pt.
- **Totes de inventario** llenos con el **color del producto** (nunca azul); el semáforo de días sigue en el número. Clarificador pasa a color café.

## Tablas nuevas de la Power App

`tNivelesFWKO`, `tNivelesTratadores`, `tNovedades` y las columnas `Lado filtro` / `Producto remojo` de Retrolavados ya están conectadas en las páginas (al final de cada una). Para activarlas hay que crear las consultas una vez en Power BI Desktop: ver `powerbi/consultas_nuevas/LEEME_consultas.md`.

## Pendiente o con limitación

- **Interfase de los FWKO y tratadores:** el Excel no trae nivel de interfase ni volumen de estos equipos, así que no se puede calcular su tiempo de residencia ni su bullet de interfase (mm). Si se agregan filas FWKO 1–5 en la hoja de interfases y su volumen en la hoja Tanque, el tablero los toma.
- **Tiempo de residencia global:** hoy se suma lo medible (TK cabeza + almacenamiento); falta la parte de FWKO y tratadores por lo anterior.
- **Stock del químico de retrolavado:** el Excel no tiene ese producto en la bodega. Se muestran el consumo y la proyección; si se agrega a la bodega, aparece su stock.
- **Selector de tanque con FWKO:** la tabla Tanque del modelo no tiene los FWKO. Por eso los FWKO se eligen en el selector "Equipo".
- **Tiempos de residencia, proyección y días a consumo real:** se calculan con cálculos visuales dentro de la tabla, sin medidas nuevas. Requieren un Power BI Desktop reciente. Si tu versión no los muestra, actualiza Power BI Desktop.
- **Retrolavados de los trenes 1–13:** no hay registros en el Excel.

## Línea base histórica (antes de la prueba 2027)

- `linea_base/`: tablero HTML, Excel `Linea_Base_Rubiales.xlsx` (2020, 2022 Alberta, 2026) y el ETL que lo genera.
- En el pbix: páginas **Línea base · Crudo** y **Línea base · Agua**.
  - Comparan cada periodo contra la captura de la prueba ("Prueba 2027").
  - Las tablas se crean con `powerbi/consultas_linea_base/` (ver su LEEME).
