# Histórico + prueba de campo + alertas en el Power BI

## Abrir

1. Copie `linea_base/Linea_Base_Rubiales.xlsx` a **`C:\Rubiales\Linea_Base_Rubiales.xlsx`**.
   Si usa otra carpeta, cambie después el parámetro `RutaLineaBase` en Transformar datos.
2. Doble clic en `powerbi/Tablero_Diario_Rubiales_SCADA_con_consultas.pbit`. Espere a que carguen todas las tablas.
3. **Archivo › Guardar como** `Tablero_Diario_Rubiales_SCADA.pbix`.

El Excel de línea base se lee desde su computador, sin SharePoint ni credenciales.
Los datos de la prueba siguen saliendo del Excel de la Power App (consulta `Archivo Excel`).

## Páginas nuevas (al final, y en la barra de navegación)

| Página | Hoja del Excel | Qué compara |
|---|---|---|
| Histórico y prueba · Crudo | hReboses, LineaBase | BSW, agua libre, emulsión y sólidos por FWKO, TK cabeza y tratador; mismo calendario; % en KPI; mes y hora |
| Histórico y prueba · Agua | hAguaTrenes, hAguaDiario, LineaBase | G&A y SST por etapa y tren, remoción DAF, filtros, mismo calendario, carga de agua vs calidad |
| Histórico y prueba · Tanques, skims y química | hTanquesPuntoAPunto, hSkimNata, hQuimica2020 | Puesta a punto y BSW fiscal (histórico y prueba), nata de skims, dosis 2020 |
| Alertas de comportamiento | todas | Cada día de prueba de cada punto frente a su histórico, con el día histórico más parecido |

## Tablas (consultas)

- `LB_Reboses`, `LB_Agua`, `LB_Tanques`: histórico + captura de la Power App desde `InicioPrueba` (Periodo = "Prueba 2027").
  Las fuentes de la Power App son `Reboses`, `Calidad_Agua` y `Calidad_Crudo` (fiscalizados).
- `LB_Diario`: valor diario por punto y variable (BSW, emulsión, agua libre, G&A, SST, remoción DAF).
- `LB_Bandas`: por punto y variable, con todos los días históricos.
  Incluye P10, P25, P50, P75, P90, media, desviación, % de días en KPI y el peor día.
- `LB_Alertas`: cada día de prueba frente a su banda. Los niveles son:
  - **3 Crítico:** fuera de KPI y peor que el histórico, o 3 días seguidos peor que el histórico.
  - **2 Alerta:** fuera de KPI, o por encima del P90 (por debajo del P10 en remoción).
  - **1 Similar:** dentro de P10–P90.
  - **0 Mejor:** mejor que el 90 % de los días históricos.

  También trae el **día histórico más parecido** (por valor y cambio diario) y lo que pasó al día siguiente.

## Parámetros

- `RutaLineaBase`: ruta del Excel de línea base.
- `InicioPrueba`: 1-ene-2027. Para ver las alertas funcionando con datos actuales, póngalo en 1-oct-2026.
- En `LB_Agua`, la lista `TrenesVertimiento = {"TREN 15"}` define los trenes de vertimiento.

## Pegar a mano en un .pbix existente (opcional)

**Transformar datos › Nueva fuente › Consulta en blanco › Editor avanzado.** Pegue cada `.m` con su mismo nombre, en este orden:

1. `RutaLineaBase`
2. `Archivo Linea Base`
3. `InicioPrueba`
4. `LB_Reboses`
5. `LB_Agua`
6. `LB_Tanques`
7. `LB_AguaDiario`
8. `LB_Skim`
9. `LB_Quimica2020`
10. `LB_Resumen`
11. `LB_Diario`
12. `LB_Bandas`
13. `LB_Alertas`

Las medidas están en `generador/lb_measures.py` y las relaciones son `LB_Diario[Clave]` y `LB_Alertas[Clave]` → `LB_Bandas[Clave]`.
Con la plantilla .pbit esto ya viene hecho.

## SCADA con cualquier fecha y hora · histórico completo · detalle por equipo (ya incluido en la plantilla .pbit)

**Abra solo el `.pbit`** (`Tablero_Diario_Rubiales_SCADA_con_consultas.pbit`). El `.pbix` anterior no tiene las tablas nuevas y por eso mostraba «Error fetching data».

**Encabezado igual en todas las hojas**: *Fecha* (rango o un solo día) · *Hora del reporte* · *Fase*.
- Los tres están sincronizados: lo que elija en una hoja se aplica a todas (mismos datos en todas las hojas).
- Ninguno trae una selección guardada: al abrir se ve todo el periodo; elija el día o el rango.
- *Hora del reporte* solo lista las horas que tienen lecturas en las fechas elegidas (como se reporta: 02, 08, 14 y 20 h en reboses; la hora de captura en la Power App).

**Periodos 2020 · 2022 · 2026 en las hojas «Histórico y prueba»**
- 2020 marzo y 2022 Alberta salen del Excel de línea base; 2026 de la hoja hReboses (crudo) y del reporte de la Power App antes de `InicioPrueba` (agua oct–nov 2026 y fiscalizaciones). Desde `InicioPrueba` los datos se marcan como «Prueba <año>».
- Agua 2026 · piscina 0005 (inyección): hoja hAguaPiscina del Excel de línea base, 1547 lecturas del 31/12/2025 al 21/11/2026.
  Sale de la hoja PROMEDIOS ANALISTAS de Agua_2.xlsx: G&A (columnas verdes = PARAMETROS D y E) y NTU (columnas azules = PARAMETROS ES y ET);
  cada lectura es el promedio de los dos analistas. La genera `linea_base/generador/agua2026.py Agua_2.xlsx Linea_Base_Rubiales.xlsx`.
  Entra a Calidad_Agua (punto PISCINA 0005, fechas que la Power App no tiene) y a LB_Diario (variables G&A ppm, NTU, SST ppm) → bandas, alertas,
  detalle de la piscina y la sección «Piscina 0005» de la hoja «Histórico y prueba · Agua». 2022 Alberta usa G&A/SST de inyección de hAguaDiario.
- SST de piscinas 2026 (hoja SST de Agua_2): el archivo llegó cortado y esa hoja no viene dentro; cuando llegue completo se agrega a hAguaPiscina (columna SST).
- Estas hojas también tienen el encabezado Fecha · Hora del reporte · Fase (LB_* relacionadas con Calendario y Hora_Dia).
- Se eliminaron las hojas originales desde «Crudo · Resumen» hasta «Retrolavados · Dosis y eficiencia».

**El histórico va dentro del mismo SCADA** (consultas `*_Historico.m`):
- `Reboses` = Power App + hoja `hReboses` (2022 Alberta y 2026). `Calidad_Agua` = Power App + `hAguaTrenes` (2020 y 2022). `Calidad_Crudo` = Power App + `hTanquesPuntoAPunto`.
- Las filas del Excel de línea base solo se agregan en las fechas que la Power App no tiene (no se duplican).
- La consulta original de cada tabla quedó como `Reboses_Reporte`, `Calidad_Agua_Reporte` y `Calidad_Crudo_Reporte` (las usan LB_Reboses, LB_Agua y LB_Tanques).
- Si el Excel de línea base no está en la ruta del parámetro, esas consultas devuelven tabla vacía y el resto actualiza igual.

**Página «SCADA histórico · Sistema completo»** (*SCADA hist.* en la barra): alerta frente al histórico, tarjetas KPI, diagrama de planta, diagrama de crudo y diagrama de agua con sus gráficas internas, gráficas por hora y por día, mapa del sistema frente a la banda P10–P90 y tabla de alertas con el día histórico similar.

**Gráficas de un equipo** (obtención de detalles): en SCADA planta, crudo, agua o histórico, clic en el equipo de la tabla «Equipos» y pulse el botón rojo **Ver gráficas de …**. El botón abre la hoja que corresponde:
- **Detalle FWKO y tratador**: interfases, espesor de emulsión y temperatura (Power App), BSW/emulsión/agua libre de salida y O/W del agua del FWKO.
- **Detalle de tanque** (TK cabeza, TK-103/203/303): nivel, colchón, emulsión, perfil tope/medio/fondo, recibos y fiscalización.
- **Detalle de agua · skim, tren y piscina**: O/W, SST, NTU y pH por punto de muestra; interfases del skim.
- En todas: hora por hora del día elegido, día por día del rango, lecturas, histórico 2020 · 2022 · 2026 del equipo y sus alertas. También funciona con clic derecho > *Obtener detalles*.

**Cambios del modelo** (`generador/model_ext.py`)
- `Hora_Dia` (24 h) relacionada con la columna «Hora del día» de cada tabla con hora; medida «Lecturas en la hora» para el selector.
- `Dim_Equipo` relacionada con tNivelesFWKO, tNivelesTratadores, Tanque, Reboses y Dim_Muestras_Agua («Equipo base»), y con LB_Diario y LB_Alertas por su columna «Equipo base» (TREN 15 · Filtros → TREN 15).
- tNivelesFWKO y tNivelesTratadores fijan el tipo de sus columnas al final (antes Power BI las cargaba como texto y los promedios fallaban).
- El Calendario empieza en la fecha más antigua de la línea base (2020).

**Alertas por correo:** Power BI no envía correos desde una página.
- En el servicio de Power BI, ancle la tarjeta «Alertas críticas vs hist.» de la página SCADA histórico a un panel y use *Administrar alertas* (avisa cuando sea > 0).
- Si quiere el texto completo del mensaje, cree un flujo de Power Automate con el desencadenador de alertas de datos de Power BI.
