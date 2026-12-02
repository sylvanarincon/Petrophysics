# SCADA · Prueba de campo Rubiales

Este kit agrega a `Tablero_Diario_Rubiales.pbix` dos pantallas de proceso tipo SCADA, una de **deshidratación de crudo** y otra de **tratamiento de agua**, con un tema oscuro de sala de control. Todo sale de las medidas y columnas que ya tiene tu modelo, así que no hay que cambiar las consultas ni el Excel.

| Carpeta | Contenido |
|---|---|
| `powerbi/Tema_SCADA_Rubiales.json` | Tema oscuro de sala de control con el rojo HPC como acento |
| `powerbi/Crear_medidas_SCADA.csx` | Script de Tabular Editor que crea las dos medidas en un solo paso |
| `powerbi/SCADA_Crudo_SVG.dax`, `SCADA_Agua_SVG.dax` | Las mismas medidas en texto, por si prefieres pegarlas a mano |
| `powerbi/captura_*.png` | Cómo se ven las pantallas con el promedio de la prueba |
| `vista_previa/` | Página interactiva para enseñarle a tu jefe (cambia de periodo y avanza día por día) |
| `generador/` | Código Python que genera la vista previa y el DAX desde una sola plantilla |

## Instalación (unos 15 minutos)

1. **Tema.** En Vista › Temas › Examinar temas, elige `Tema_SCADA_Rubiales.json`.
2. **Medidas.** Con el .pbix abierto, entra a Herramientas externas › Tabular Editor. Abre la pestaña *C# Script*, pega el contenido de `Crear_medidas_SCADA.csx`, ejecútalo con F5 y guarda con Ctrl+S.
   Esto crea `SCADA Crudo SVG` en `Calidad_Crudo` y `SCADA Agua SVG` en `Calidad_Agua`, dentro de la carpeta *SCADA* y con categoría **Image URL**.
   *Sin Tabular Editor:* crea una medida nueva, pega el contenido del .dax correspondiente y, en Herramientas de columna, pon Categoría de datos = URL de imagen.
3. **Páginas.** Crea una página nueva, `SCADA · Crudo`, de **1600 × 900** (Formato de página › Personalizado).
   - Inserta un objeto visual **Imagen** que ocupe toda la página. En Imagen › URL de imagen › **fx** › Valor del campo, elige `SCADA Crudo SVG`.
   - Arriba agrega un segmentador de `Calendario[Fecha]` y otro de `Calendario[Fase]`, iguales a los de tus otras páginas.
   - Repite los pasos para `SCADA · Agua` con `SCADA Agua SVG`.
4. Pon estas dos páginas **al principio** del informe. Son la vista general, y las 16 páginas que ya tienes quedan como detalle.

> Si el objeto Imagen no muestra la medida (pasa con algunas versiones antiguas de Desktop), usa una **Tabla** con solo esa medida. En Formato › Imagen, pon el alto en 900 y el ancho en 1600. El objeto personalizado *HTML Content* también funciona.

## Qué muestra cada pantalla

Las dos pantallas siguen los esquemas CPF2 ("Tratamiento crudo CPF2", "Tratamiento agua CPF2" y "Calentamiento de crudo") y los puntos de la hoja *Bombas de Inyección* del Playbook. Las tuberías usan la misma leyenda de color: rojo para BS&W > 80 %, vino para crudo en tratamiento, negro para crudo tratado < 0,5 %, gris para agua aceitosa y azul para agua tratada.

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
