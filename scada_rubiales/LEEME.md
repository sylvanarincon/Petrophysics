# SCADA · Prueba de campo Rubiales

Este kit convierte `Tablero_Diario_Rubiales.pbix` en un tablero para gerencia y cliente. El informe queda en tres niveles:

1. **5 secciones gerenciales con gráficas nativas de Power BI**: Crudo, Agua, Retrolavados, Stock de inventarios y Tanqueos. **Funcionan apenas abres el archivo**, sin script, porque usan solo medidas que ya existen en tu modelo. Cada una trae tarjetas KPI con ícono, gráficas, botones para ir de una sección a otra y los segmentadores de Fecha y Fase. Abren filtradas en la fase *Prueba*.
2. **4 pantallas de proceso tipo SCADA** (Crudo, Agua, Retrolavados, Inventario). Necesitan el script de Tabular Editor.
3. **Tus 16 hojas de detalle**, en el mismo tema oscuro.

## ¿Está conectado al Excel?

Sí. El modelo lee **`Reporte Tratamiento Quimico Rubiales.xlsm`** (o .xlsx) desde el SharePoint **`halliburton.sharepoint.com/sites/ReporteDiarioCampoRubiales`**. Lo busca por nombre en todo el sitio y, si hay varios, toma el más reciente. Las hojas que usa son Histórico PPM, Producción, Datos1, Reboses, Calidad Agua, Retrolavados, Inventario General, Puntos, Bodega y niveles, además de las tablas de perfiles, interfases, skim y drenajes.

Para tener datos nuevos: guarda el Excel en ese SharePoint y pulsa **Inicio › Actualizar** en Power BI. Si pide credenciales, entra con tu **cuenta de la organización** (Halliburton). Es normal la primera vez, porque al modificar el .pbix se quitó el archivo interno *SecurityBindings*. En el Servicio de Power BI, configura la actualización programada con la misma cuenta.

| Archivo | Contenido |
|---|---|
| `powerbi/Tablero_Diario_Rubiales_SCADA.pbix` | El informe completo: 5 secciones, 4 pantallas SCADA y 16 hojas de detalle. **No se sube a GitHub** porque contiene los datos del modelo. |
| `maquetas/Seccion_*.png` | Cómo se ven las 5 secciones con los datos de la prueba. Es una maqueta: en Power BI las gráficas son las nativas. |
| `powerbi/Crear_medidas_SCADA.csx` | Script de Tabular Editor, solo para las 4 pantallas SCADA |
| `powerbi/SCADA_*_SVG.dax` | Las 4 medidas SCADA en texto, por si prefieres pegarlas a mano |
| `powerbi/Tema_SCADA_Rubiales.json` | El tema oscuro (ya viene aplicado en el .pbix) |
| `vista_previa/` | Página interactiva de las pantallas SCADA |
| `generador/` | Código Python que arma el .pbix, lo valida contra los esquemas oficiales de Microsoft y genera las maquetas |

## Uso

1. Guarda una copia de tu .pbix original y abre **`Tablero_Diario_Rubiales_SCADA.pbix`**. El informe abre en **1 · Crudo**. Los botones de arriba llevan a cada sección y a las pantallas SCADA.
2. *(Opcional, solo para las pantallas SCADA)* Abre Herramientas externas › **Tabular Editor**, pestaña *C# Script*. Pega `Crear_medidas_SCADA.csx`, ejecútalo con F5 y guarda con Ctrl+S. Sin este paso, las 4 páginas SCADA muestran un error y el resto funciona normal.

| Sección | Qué muestra |
|---|---|
| **1 · Crudo** | Tarjetas de producción, BSW fiscalizado, ppm global, rompedor y antiespumante (GPD) y puesta a punto. Medidor del BSW contra la meta de 0,5 %. BSW diario de tratadores y fiscalizado con la línea de meta. Perfil de BSW por etapa (escala log). Rompedor consumido contra ppm real y objetivo. ppm real contra objetivo en cada punto de inyección. |
| **2 · Agua** | Caudales FWKO y de flotación, remoción de O/W y química por producto. Medidores de G&A, SST y NTU en inyección contra sus límites. O/W por etapa (escala log). Calidad diaria. Química real contra requerida. |
| **3 · Retrolavados** | Número de retrolavados, recuperación de ΔP, carrera, ΔP recuperado, química y remojo. ΔP antes y después contra setpoint y lecho limpio. Retrolavados por día. Recuperación por filtro (semáforo de rojo a verde). ΔP, carrera y química por tren. |
| **4 · Stock de inventarios** | Galones en piso y bodega, menor stock y puntos en alerta. **Días de stock por punto** para crudo y agua, en barras ordenadas que van de rojo (≤ 2 d) a verde. Bodega por producto. Evolución del inventario en piso. |
| **5 · Tanqueos** | Galones tanqueados en el periodo y en el mes, y puntos por tanquear. Galones tanqueados por semana y producto para crudo y agua. **Programa de tanqueo** por punto, con el semáforo de alerta y la fecha del próximo tanqueo. |

> En las tablas con semáforo (OK, Bajo, Crítico), la letra pasa a oscura sobre la celda de color, así se leen sin correr el script.

## Pantallas SCADA: qué muestra cada una

Las pantallas siguen los esquemas CPF2 ("Tratamiento crudo CPF2", "Tratamiento agua CPF2" y "Calentamiento de crudo") y los puntos de la hoja *Bombas de Inyección* del Playbook. Las tuberías usan la misma leyenda de color: rojo para BS&W > 80 %, vino para crudo en tratamiento, negro para crudo tratado < 0,5 %, gris para agua aceitosa y azul para agua tratada.

**Crudo:** Manifold 1A → Manifold 1B → **RD + AE** en la entrada de cada FWKO 300-TK-0101/0301 (×5, t. res. 20–30 h, con serpentín) → **RD** en la entrada de los TK de cabeza 300-TK-0001 (t. res. 3–6 h) → bombas Houttuin → **RD tratadores**. Antes del intercambiador se une la **recuperación de natas del Skim 400-TK-0101**, con su propia bomba RD. Luego siguen el intercambiador HE-0002/0402, calentado con vapor de caldera, los tratadores electrostáticos ET (t. res. 30–60 min) y el crudo tratado, que precalienta el FWKO por el serpentín. Después vienen la **RD de entrada a almacenamiento**, los TK 300-TK-0103/0203/0303 y la estación de bombeo Rubiales. El tiempo de residencia total es de unos 37 h.
La barra inferior muestra el BSW en cada etapa, en escala log, contra la meta de 0,5 %. Al lado va el resumen de alarmas.

**Agua:** Manifold principal CPF-2 → **RI de entrada** en cada FWKO → agua libre más agua del TK de cabeza → **RI de salida** → bombas Ruhr Pumpen → Skim tanks 400-TK-0101 (recuperación de natas hacia crudo) → bombas Flowserve → **flotación WEMCO 400-PK-0101, trenes 15–23**. En la flotación, **CL (clarificador 7-3882) y FL (floculante/polímero)** entran a la entrada y **CO (coagulante)** a la salida, hacia el filtro. Después siguen las bombas Griswold → filtros A/B/C de los trenes 14–21 → piscinas de vertimiento 0002/0004 e inyección 0005 → Flowserve verticales → pad de inyección. El agua de retrolavado va al decantador y luego a la piscina de retrolavado.

> **Por confirmar:** en el Playbook el coagulante aparece junto al decantador, pero en el modelo el CO se dosifica en continuo sobre el caudal de cada tren (5 ppm). Por eso lo ubiqué a la salida del WEMCO, hacia el filtro. Si se inyecta en otro punto, se cambia en `generador/screens.py`. El Playbook también dice 1 TK de cabeza y 4 tratadores, pero el modelo trae datos de 2 TK de cabeza y 6 tratadores, y la pantalla muestra los que tienen datos.

### Reglas de color

| Elemento | Verde | Ámbar | Rojo intermitente |
|---|---|---|---|
| Bomba dosificadora (ppm real vs objetivo) | dentro de ±10 % | 10–25 % | > 25 % |
| Calidad contra límite (BSW, G&A, SST, NTU, puesta a punto) | ≤ 85 % del límite | 85–100 % | > límite |
| pH de vertimiento | 6–9 | — | fuera de rango |
| Recuperación de ΔP por retrolavado | ≥ 85 % | 75–85 % | < 75 % |
| Stock en piso | ≥ 5 d | 2–5 d | < 2 d |

**Referencias de proceso propuestas, para validar con operaciones:** BSW de salida de FWKO ≤ 25 %, de TK de cabeza ≤ 8 % y de tratadores ≤ 1,5 %; O/W de salida de FWKO ≤ 400 ppm, de skim ≤ 150 ppm y de trenes ≤ 30 ppm; NTU de filtros ≤ 25.
Para cambiarlas, edita los valores en `generador/screens.py` (diccionario `REF` y las llamadas `sp.c(...)`) y vuelve a correr el generador:
`python3 generador/gen.py <carpeta_csv_del_modelo> <carpeta_salida>`.

**Retrolavados:** la franja de arriba muestra el circuito: WEMCO → bombas Griswold → filtros → piscina de inyección. El retrolavado va con química de remojo → decantador → piscina de retrolavado → Moyno/sumidero. Debajo hay una matriz de los **24 filtros** (A/B/C de los trenes 14–21). Cada filtro tiene un medidor de ΔP antes (ámbar) y después (verde) contra el setpoint de 15 psi y el lecho limpio de 3 psi. El borde se colorea según la recuperación de ΔP (verde ≥ 85 %, ámbar 75–85 %, rojo < 75 %), y abajo van el NTU de salida y el número de retrolavados. Al final hay barras de carrera entre retrolavados y química de remojo por tren, más un resumen.

**Inventario de química:** un tote por cada uno de los **52 puntos de inyección**, agrupados por producto con el color de los esquemas (rompedor verde, rompedor inverso morado). El nivel del tote representa los días de stock en piso, en una escala de 0 a 15 días. El borde y el número se colorean con los umbrales del tablero (≥ 5 d verde, 2–5 d ámbar, < 2 d rojo). A la derecha van las existencias en bodega por producto.

## Lo que muestra la prueba (01/10 – 05/11/2026, promedio)

- **FWKO 3 subdosificado.** Recibe 10,0 ppm de rompedor contra un objetivo de 12 (−16 %) y 2,6 ppm de antiespumante contra 3. Su BSW de salida es 25,2 %, mientras que los otros cuatro van en 19,5–19,7 %. Le quedan 4,3 días de rompedor en piso. Hay que revisar la calibración de la bomba y verificar la línea de inyección.
- **FWKO 5 sobredosificado.** Recibe 14,1 ppm (+17 %) sin que el BSW mejore. Si se pasan unos 2 ppm de FWKO 5 a FWKO 3, el consumo global no cambia (hoy va en 21,6 ppm contra 21,5 de objetivo).
- **Recuperación del skim:** 47,4 ppm contra 40 de objetivo (+18 %).
- **TK-303:** su puesta a punto es de 12,3 h, por encima de la meta de 12 h, y su BSW de 0,46 % queda cerca de 0,5 %. TK-103 y TK-203 están en 10,3–10,4 h. El BSW fiscalizado es 0,42 %.
- **Agua:** la remoción de O/W es de 98,7 % (de 1.491 ppm a la entrada de los FWKO a 1,6 ppm en piscinas). Inyección cumple con margen: G&A 3,2/5, SST 9,0/15 y NTU 32/50. **En vertimiento el G&A va en 0,8 ppm con un límite de 1 ppm**, un margen de solo el 20 %.
- **Retrolavados:** hubo 114 eventos. El ΔP pasa de 15,3 a 4,4 psi y la recuperación está en 88–92 % en todos los trenes.

## Ideas para que las demás páginas se vean más visuales

1. Cambia los **medidores (gauges)** de Crudo · Resumen y Agua · Resumen por tarjetas KPI con una barra de límite. Los tres medidores de BSW iguales repiten el mismo dato.
2. En **Control de dosificación**, cambia las tablas por un gráfico de puntos *ppm real vs objetivo por punto*, con la diagonal y una banda de ±10 %. Así las bombas descalibradas se ven de inmediato.
3. En **Calidad por variable**, usa *small multiples* por punto de muestreo en lugar de una sola línea con 50 series.
4. En **Inventario**, agrega una barra horizontal de *días de stock* por punto, con colores 2/5 días, en lugar de la tabla.
5. En **Retrolavados**, haz un mapa de calor de tren × día con la recuperación de ΔP.

---
Nota: no pude abrir Power BI Desktop desde aquí. Las medidas se validaron contra el esquema del modelo (todas las medidas y columnas que usan existen) y la vista previa usa los mismos cálculos, pero haz la primera carga en una copia del .pbix.
