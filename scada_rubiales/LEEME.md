# Rubiales CPF-2 · Tablero de tratamiento químico (Halliburton)

El tablero usa la paleta corporativa de Halliburton: rojo `#CC0000`, negro `#231F20` y grises, sobre fondo claro y con estilo de simulador (HYSYS) en las pantallas de proceso. Viene en dos formatos:

| Archivo | Para qué |
|---|---|
| `Tablero_Rubiales.html` | Ábrelo con doble clic. Funciona sin internet y sin Power BI. Trae las 6 secciones de gerencia y el SCADA de planta con selector de vista y de día. |
| `powerbi/Tablero_Diario_Rubiales_SCADA.pbix` | El informe de Power BI: 6 secciones con gráficas nativas, la página **SCADA · Planta CPF-2** y tus 16 hojas de detalle. **No se sube a GitHub** porque contiene los datos del modelo. |
| `powerbi/Crear_medidas_SCADA.csx` | Script de Tabular Editor para la página SCADA: crea la tabla del selector de planta y las medidas SVG |
| `powerbi/Tema_Halliburton_Rubiales.json` | Tema corporativo (ya viene aplicado en el .pbix) |
| `powerbi/captura_SCADA_*.png`, `maquetas/Seccion_*.png` | Cómo se ve cada pantalla con los datos de la prueba |
| `generador/` | Código que arma todo y valida el .pbix contra los esquemas oficiales de Microsoft |

## Conexión de datos

El modelo lee `Reporte Tratamiento Quimico Rubiales.xlsm` desde el SharePoint `halliburton.sharepoint.com/sites/ReporteDiarioCampoRubiales` y toma el más reciente. Para ver datos nuevos, pulsa **Inicio › Actualizar** e inicia sesión con tu cuenta de Halliburton si te lo pide.

## Power BI: pasos

1. Abre `Tablero_Diario_Rubiales_SCADA.pbix`. Las secciones **1 a 6 funcionan solas**.
2. Para la página **SCADA · Planta CPF-2**:
   - Abre Herramientas externas › Tabular Editor › C# Script.
   - Pega `Crear_medidas_SCADA.csx`, ejecútalo con F5 y guarda con Ctrl+S.
   - El script crea la tabla `Vista SCADA`, que alimenta el segmentador **Vista de planta**, y las medidas `SCADA Balance/Crudo/Agua/Retrolavados/Inventario SVG` y `SCADA Planta SVG`.
3. Si algo no abre o se ve vacío, mándame una captura del mensaje.

## Lo que pedían las notas y en qué quedó

| Nota (pendientes_Software) | Estado |
|---|---|
| Colores corporativos Halliburton | ✅ Tema, 16 hojas, 6 secciones, SCADA y HTML |
| Agregar interfase en los tanques | ✅ Las vistas SCADA y la sección de Perfiles muestran agua, emulsión y crudo **a escala** con lo medido en TK cabeza 1/2, TK-103/203/303 y Skim 1–4 (en los skim también lodos y aceite libre) |
| Agregar interfase en los FWKO | ⚠️ El Excel **no tiene medición de interfase en los FWKO**. Los tanques dicen "interfase: sin medición". Si agregan una hoja o tabla con esa lectura, la conecto. |
| SCADA con segmentador para ver la planta | ✅ Segmentador "Vista de planta": Planta CPF-2 y balance, Crudo, Agua, Retrolavados, Inventario (en Power BI se activa con el script) |
| Diseño según el esquema CPF-2 | ✅ Manifold A/B, FWKO A–E, TK cabeza, Houttuin, HE, calderas, tratadores ET, TK 0103/0203/0303, ODL/cargadero, Ruhrpumpen, skim, Flowserve, DAF/WEMCO, Griswold, filtros, piscinas y PAD |
| Balance de materia y energía con la carga (tipo HYSYS) | ✅ Pantalla "Planta CPF-2" con 13 corrientes numeradas, tabla de corrientes y balance de calor de los HE (ver supuestos abajo) |
| Crudo: BSW a lo largo del sistema, producción en tarjetas, multivariable | ✅ Sección 1, más las hojas *Crudo · Multivariable* y *Crudo · Calidad* que ya tenías |
| Tendencia de dosificación: carga vs ppm objetivo, real vs requerido por punto | ✅ Sección 1 (combo y ppm por punto), más *Crudo · Tendencia de dosificación* |
| Mapa de calor del BSW en cada punto | ✅ Sección 6: puntos (FWKO, TK cabeza, tratadores) por día |
| Inventario: días de stock en piso y en bodega, tanqueos, programa con alertas | ✅ Secciones 4 y 5, y vista SCADA de inventario |
| Perfiles: quitar TK cabeza 2, BSW tope/medio/fondo, colchón vs agua drenada | ✅ Sección 6 (sin TK cabeza 2) |
| Skim: perfil por nivel, O/W, natas | ✅ Sección 6 y hoja *Perfiles · Skim tanks* |
| Agua: tarjetas de carga y químicos, NTU/O/W/TSS/pH en piscinas, remoción O/W, alertas contra KPI | ✅ Sección 2 y vista SCADA de agua |
| Retrolavados: ΔP antes/después, por día, química por tren, recuperación por filtro | ✅ Sección 3 y vista SCADA de retrolavados |
| "Agregar a todas las gráficas el KPI" | Parcial: tienen línea de meta los gráficos de BSW, ΔP, días de stock y recuperación. Falta revisar una por una las 16 hojas. |
| Seleccionar tratadores o FWKO específicos | Ya lo permiten las hojas de detalle con sus segmentadores. En las secciones se puede filtrar haciendo clic en la gráfica. |
| Creación de forms, módulo Phase Separation, otros campos | Fuera de este tablero |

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
