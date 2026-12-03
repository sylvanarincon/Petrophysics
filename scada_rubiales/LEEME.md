# Rubiales CPF-2 · Tablero de tratamiento químico (Halliburton)

El tablero usa la paleta corporativa de Halliburton: rojo `#CC0000`, negro `#231F20` y grises, sobre fondo claro y con estilo de simulador (HYSYS) en las pantallas de proceso. Viene en dos formatos:

| Archivo | Para qué |
|---|---|
| `Tablero_Rubiales.html` | Ábrelo con doble clic; funciona sin internet y sin Power BI. Trae las 6 secciones de gerencia (todavía con la organización anterior) y el SCADA de planta con selector de vista y de día. En cada vista SCADA **haces clic sobre un equipo del diagrama** (o lo eliges en la lista): se marca en rojo y abajo aparecen sus indicadores y gráficas con las líneas de KPI. |
| `powerbi/Tablero_Diario_Rubiales_SCADA.pbix` | El informe de Power BI: SCADA de planta, 9 páginas de gráficas según tu Word y tus 16 hojas originales. **No se sube a GitHub** porque contiene los datos del modelo. |
| `powerbi/Crear_medidas_SCADA.csx` | Script de Tabular Editor para la página SCADA: crea la tabla del selector de planta y las medidas SVG |
| `powerbi/Tema_Halliburton_Rubiales.json` | Tema corporativo (ya viene aplicado en el .pbix) |
| `powerbi/captura_SCADA_*.png`, `maquetas/Seccion_*.png` | Cómo se ve cada pantalla con los datos de la prueba |
| `generador/` | Código que arma todo y valida el .pbix contra los esquemas oficiales de Microsoft |

## Conexión de datos

El modelo lee `Reporte Tratamiento Quimico Rubiales.xlsm` desde el SharePoint `halliburton.sharepoint.com/sites/ReporteDiarioCampoRubiales` y toma el más reciente. Para ver datos nuevos, pulsa **Inicio › Actualizar** e inicia sesión con tu cuenta de Halliburton si te lo pide.

## Power BI: pasos

1. Abre `Tablero_Diario_Rubiales_SCADA.pbix`. Abre en *Crudo · Multivariable*; **las páginas de gráficas (2 a 10) funcionan solas**.
2. Para las **5 páginas SCADA**:
   - Abre Herramientas externas › Tabular Editor › C# Script.
   - Pega `Crear_medidas_SCADA.csx`, ejecútalo con F5 y guarda con Ctrl+S.
   - El script crea las medidas `SCADA Balance/Crudo/Agua/Retrolavados/Inventario SVG` y `Días de stock piso a consumo real` (crudo y agua).
   - En cada página SCADA, los selectores de equipo filtran el panel de análisis. El diagrama sigue mostrando la planta completa, pero **resalta con un recuadro rojo punteado el equipo elegido**: FWKO, TK de cabeza, tratador o tanque en crudo; FWKO, skim, tren, filtros o piscina en agua; tren en retrolavados; tote en inventario. En Power BI el equipo se elige con el selector, porque no se puede hacer clic dentro de la imagen.
3. Si algo no abre o se ve vacío, mándame una captura del mensaje.

## Páginas del informe (según "Mejoras en el pbix")

| Página | Qué trae | Segmentadores |
|---|---|---|
| SCADA · Planta y balance | Diagrama CPF-2 con balance de materia y energía; cargas de agua y crudo, BSW por etapa, remoción de O/W, temperatura | Fecha, fase |
| SCADA · Deshidratación de crudo | Diagrama de crudo (TK Cabeza 2 y ET-0401/0501 fuera de línea; emulsión, BSW lab/cliente y tiempo de fiscalización). **Eliges tanque, equipo o punto de inyección** y el panel muestra BSW lab/cliente, perfil tope/medio/fondo, interfases, BSW por hora, fiscalización por recibo y ppm del punto | Fecha, fase, tanque, FWKO/TK/tratador, punto de inyección |
| SCADA · Tratamiento de agua | Diagrama de agua. **Eliges equipo, skim o punto de inyección**: O/W entrada vs salida, nata/aceite/emulsión del skim, O/W por hora, SST y NTU con KPI, ppm vs referencia | Fecha, fase, equipo, skim, punto |
| SCADA · Retrolavados | Simulación de los 24 filtros. **Eliges tren o filtro**: ΔP de cada retrolavado con setpoint, recuperación por filtro, retrolavados por día, química y remojo | Fecha, fase, tren, filtro |
| SCADA · Inventario de química | Totes de los 52 puntos. **Eliges un punto**: piso, días a dosis programada y **a consumo inyectado**, próximo tanqueo, existencias y consumo en el tiempo | Fecha, fase, punto crudo, punto agua |
| 2 · Crudo · Multivariable por punto | Variable elegida (BSW, % agua, emulsión, sólidos) en cada FWKO, TK cabeza y tratador en el tiempo; BSW, emulsión y sólidos por punto; BSW a lo largo del sistema hasta 103/203/303; BSW de laboratorio vs cliente; tarjetas de producción | Fecha, fase, punto, variable, etapa/tanque |
| 3 · Crudo · Dosificación y proyección | BOPD vs ppm real y objetivo; **consumo programado vs encontrado** (lo que ingresan en campo); real vs requerido por punto; respuesta a la dosis (ppm vs BSW); **proyección**: química requerida, mínima de 3 días y cobertura en días | Fecha, fase, producto, punto |
| 4 · Crudo · Calidad y fiscalización | Multivariable BSW lab, BSW cliente y emulsión; temperatura y viscosidad; **BSW por hora y sistema** (se eligen FWKO, TK o tratadores, uno o todos); seguimiento de fiscalización por recibo (llenado, puesta a punto, BSW); **mapa de calor** del BSW por punto; GPD por producto vs BSW de FWKO, tratadores y fiscalizado | Fecha, fase, equipo, tanque |
| 5 · Inventarios y tanqueos | Días de stock en piso (crudo y agua), inyección programada vs inyectada por punto, programación de tanqueos con alerta y galones por semana | Fecha, fase, producto |
| 6 · Perfiles de tanques | Tanques con interfases y puntos tope/medio/fondo del perfil elegido; tabla resumen; BSW tope, medio y fondo en el tiempo; colchón vs agua drenada acumulada hora a hora | Fecha, fase, hora del perfil, tanque |
| 7 · Skim tanks | Interfases de los 4 skim, perfil vertical de O/W, O/W entrada vs salida, espesor de nata vs natas recuperadas, natas vs tiempo de residencia y RD skim | Fecha, fase, hora, skim |
| 8 · Agua · Indicadores | Cargas y químicos (RI, coagulante, floculante, clarificador, retrolavados); G&A, SST, NTU y pH en piscinas **con líneas de KPI**; remoción de O/W por etapa; ppm real vs referencia; alertas por etapa | Fecha, fase, etapa, producto |
| 9 · Agua · Clarificación multivariable | Variable elegida por punto (entrada vs salida); dispersión X/Y; matriz de todos los puntos vs O/W, SST, NTU y pH; producto vs punto de aplicación; RI vs O/W y SST | Fecha, fase, variable, etapa, ejes X/Y |
| 10 · Retrolavados | ΔP antes/después por día y por tren con setpoint y lecho limpio; retrolavados por día; filtros vs % recuperación; química por tren; remojo vs recuperación por evento (la simulación está en SCADA › Retrolavados) | Fecha, fase, tren, filtro |

Después siguen tus 16 hojas originales, con los colores de Halliburton.

## Líneas y alertas de KPI

| KPI | Valor | Dónde |
|---|---|---|
| BSW fiscalizado | ≤ 0,50 % | Línea en las gráficas de BSW (páginas 2, 4 y 6) y alertas del SCADA |
| Tiempo de fiscalización | ≤ 12 h | Línea en el seguimiento de fiscalización; alerta en el SCADA |
| Vertimiento: grasas y aceites / SST | ≤ 1,0 ppm / ≤ 5,0 ppm | Líneas en la página 8; alertas en SCADA agua |
| Inyección: grasas y aceites / SST / turbidez | ≤ 5,0 ppm / ≤ 5,0 ppm / ≤ 50 NTU | Líneas en la página 8; alertas en SCADA agua |

> ⚠️ En la tabla de KPIs del Excel, **el SST de inyección dice 15 ppm**. Las líneas y el SCADA ya usan 5,0 ppm, pero los medidores de tus hojas originales toman el valor del Excel: corrígelo allí a 5.

## Pendiente o con limitación

- **Interfase en los FWKO:** el Excel no tiene esa medición.

## Supuestos del balance

**Materia:**
- El agua de pozos se calcula como el agua libre de los FWKO más la que sale con el crudo hacia el TK de cabeza.
- La corriente 12 ("a otros paquetes / CPF-1") se obtiene por diferencia, porque solo se mide el agua de los trenes 15–23. Hoy es el **50 %** del agua.

**Energía:**
- Q = (m crudo · 0,45 + m agua · 1,0) · ΔT.
- ΔT va de la temperatura del TK de cabeza a la de almacenamiento.
- El vapor se calcula con λ = 880 BTU/lb.
- El crudo combustible se estima con una eficiencia de caldera del 80 % y 6,0 MMBTU/bbl.
- **Es una estimación:** no hay medición de vapor, combustible ni temperaturas en la entrada y salida de los HE. Los supuestos se cambian en `generador/screens3.py`.
