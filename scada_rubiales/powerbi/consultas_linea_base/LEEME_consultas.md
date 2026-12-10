# Línea base en el Power BI: 2 páginas nuevas

El pbix ya trae las páginas **Línea base · Crudo** y **Línea base · Agua**, con botones en la barra de navegación.
Hasta crear las tablas de abajo, esas páginas muestran "campo faltante"; el resto del informe funciona igual.

## Pasos (una sola vez, en Power BI Desktop, sin instalar nada)

1. Copie `linea_base/Linea_Base_Rubiales.xlsx` a una carpeta fija del equipo (por ejemplo `C:\Rubiales\linea_base\`).
2. **Inicio › Transformar datos** (abre Power Query).
3. Para cada archivo `.m` de esta carpeta, en este orden:
   **Nueva fuente › Consulta en blanco**, luego **Editor avanzado**. Pegue el contenido completo y presione **Listo**.
   Después renombre la consulta con el nombre exacto del archivo, sin `.m`.
   1. `RutaLineaBase`: ponga entre comillas la ruta real del Excel.
   2. `InicioPrueba`: fecha desde la cual la captura de la Power App se muestra como "Prueba <año>". Viene con 1-ene-2027.
   3. `LB_Reboses`: usa además la consulta `Reboses` que ya existe.
   4. `LB_Agua`: usa además `Calidad_Agua`. Al inicio está la lista `TrenesVertimiento = {"TREN 15"}`; ajústela si cambian los trenes de vertimiento.
   5. `LB_AguaDiario`, `LB_Tanques`, `LB_Skim`, `LB_Quimica2020`, `LB_Resumen`.
4. **Cerrar y aplicar.**

Los nombres de tablas y columnas deben quedar exactamente así; los visuales ya están conectados a ellos.

## Cómo funciona la comparación

- `LB_Reboses` y `LB_Agua` juntan la historia (2020 marzo, 2022 Alberta, 2026) con lo que se capture en la Power App desde `InicioPrueba`.
- Lo capturado aparece en la columna **Periodo** como "Prueba 2027".
- Todas las gráficas usan Periodo como serie:
  - ámbar = 2020
  - gris = 2022 Alberta
  - negro = 2026
  - rojo = prueba 2027
- El selector **Mes del año** permite comparar el mismo mes en cada periodo.
- **Para ver la página funcionando antes de 2027:** cambie `InicioPrueba` a `#date(2026, 10, 1)` y actualice. La captura actual aparecerá como "Prueba 2026".

## Actualizar la línea base con datos nuevos (por ejemplo, Agua 2026)

En una terminal con Python, desde `linea_base/generador`:

```
python3 etl.py <carpeta_excel> <salida>
```

Reemplace el Excel y en Power BI presione **Actualizar**.
