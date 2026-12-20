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

## SCADA histórico y Detalle de equipo (ya incluidos en la plantilla .pbit)

**Página «SCADA histórico · Sistema completo»** (botón *SCADA hist.* en la barra de navegación)
- Es el mismo diagrama de la planta (crudo y agua). Las tarjetas muestran el día y la hora que se elijan.
- Selectores: fecha (rango o un solo día), año, mes, día, hora del reporte y fase.
- Recuadro de alerta con el mensaje automático. Ejemplo: «⚠ 1 crítica y 2 alertas · 05/03/2027 · TK CABEZA 1 · BSW % = 0,90 → Crítico… Igual que 19/10/2022 (2022 Alberta, 0,88); al día siguiente pasó a 1,10 (empeoró)».
- Mapa del sistema: punto × variable, coloreado frente a la banda histórica P10–P90 y el KPI.
- Tendencia del punto elegido frente a la banda, tabla de alertas y gráficas por hora del reporte.

**Página «Detalle de equipo»** (obtención de detalles)
- Cómo abrirla: en SCADA planta, crudo, agua o histórico, haga clic en un equipo de la tabla «Equipos» y pulse **Ver gráfica del equipo**. También funciona con clic derecho > *Obtener detalles* > *Detalle de equipo*.
- Muestra el equipo hora por hora (si elige un solo día) y día por día en el rango:
  - interfases, emulsión y temperatura (Power App);
  - BSW de salida;
  - O/W, SST y NTU del agua;
  - nivel, colchón y perfil del tanque;
  - su histórico de 2020, 2022 y 2026 con sus alertas.

**Cambios del modelo** (`generador/model_ext.py`)
- `Hora_Dia`: tabla calculada de 24 h. Todas las tablas con hora tienen una columna calculada «Hora del día» (hora redondeada) relacionada con ella. Así, el selector de hora filtra todo.
- `Dim_Equipo`: tabla calculada con los FWKO, tratadores, tanques, skims, trenes y piscinas. Se relaciona con:
  - tNivelesFWKO, tNivelesTratadores, Tanque, LB_Diario y LB_Alertas;
  - Reboses, por la columna calculada «Equipo base» (REBOSE FWKO 1 → FWKO 1);
  - Dim_Muestras_Agua, por «Equipo base» (FILTRO A TREN 15 → TREN 15).
- Otras relaciones nuevas:
  - `tNivelesFWKO` y `tNivelesTratadores` → Calendario;
  - `LB_Alertas[Fecha]` → Calendario: las alertas siguen al selector de fecha.
- El Calendario empieza en la fecha más antigua de la línea base (2020).

**Alertas por correo:** Power BI no envía correos desde una página.
- En el servicio de Power BI, ancle la tarjeta «Días-punto críticos» de la página SCADA histórico a un panel y use *Administrar alertas* (avisa cuando sea > 0).
- Si quiere el texto completo del mensaje, cree un flujo de Power Automate con el desencadenador de alertas de datos de Power BI.
