// Tabular Editor (2 o 3) · Archivo > Abrir > Desde DB (con Power BI Desktop abierto) · pestaña C# Script · Ejecutar (F5) · Guardar (Ctrl+S)
// Crea o reemplaza las medidas SCADA en la carpeta 'SCADA' con categoría de datos Image URL.
void Crear(string tabla, string nombre, string dax) {
    var t = Model.Tables[tabla];
    if (t.Measures.Contains(nombre)) t.Measures[nombre].Delete();
    var m = t.AddMeasure(nombre, dax, "SCADA");
    m.DataCategory = "ImageUrl";
}
Crear("Calidad_Crudo", "SCADA Crudo SVG", @"// SCADA Crudo SVG · generado automáticamente. Data category = Image URL.
// Usa solo medidas y columnas que ya existen en Tablero_Diario_Rubiales.
VAR _prod = [Producción reportada BOPD]
VAR _natas = [Natas skim BOPD]
VAR _corte = 100 * DIVIDE ( [Agua FWKO BWPD], [Agua FWKO BWPD] + [Producción reportada BOPD] )
VAR _ppmg = [PPM rompedor global]
VAR _ppmgo = CALCULATE ( [PPM global objetivo], KEEPFILTERS ( LEFT ( Dim_Sistemas[Producto], 8 ) = ""Rompedor"" ) )
VAR _rdgpd = [Rompedor directo GPD]
VAR _bswf = [BSW fiscalizado %]
VAR _meta = [Meta BSW %]
VAR _pap = [Puesta a punto h]
VAR _bfw = CALCULATE ( [BSW rebose %], Reboses[Grupo] = ""FWKO"" )
VAR _btc = CALCULATE ( [BSW rebose %], Reboses[Grupo] = ""TANQUES DE CABEZA"" )
VAR _btr = CALCULATE ( [BSW rebose %], Reboses[Grupo] = ""TRATADORES"" )
VAR _rf1_r = CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 1"" )
VAR _rf1_o = CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 1"" )
VAR _rf1_st = CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 1"" )
VAR _af1_r = CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 1 (AE)"" )
VAR _af1_o = CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 1 (AE)"" )
VAR _af1_st = CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 1 (AE)"" )
VAR _bf1 = CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE FWKO 1"" )
VAR _rf2_r = CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 2"" )
VAR _rf2_o = CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 2"" )
VAR _rf2_st = CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 2"" )
VAR _af2_r = CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 2 (AE)"" )
VAR _af2_o = CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 2 (AE)"" )
VAR _af2_st = CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 2 (AE)"" )
VAR _bf2 = CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE FWKO 2"" )
VAR _rf3_r = CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 3"" )
VAR _rf3_o = CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 3"" )
VAR _rf3_st = CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 3"" )
VAR _af3_r = CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 3 (AE)"" )
VAR _af3_o = CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 3 (AE)"" )
VAR _af3_st = CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 3 (AE)"" )
VAR _bf3 = CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE FWKO 3"" )
VAR _rf4_r = CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 4"" )
VAR _rf4_o = CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 4"" )
VAR _rf4_st = CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 4"" )
VAR _af4_r = CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 4 (AE)"" )
VAR _af4_o = CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 4 (AE)"" )
VAR _af4_st = CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 4 (AE)"" )
VAR _bf4 = CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE FWKO 4"" )
VAR _rf5_r = CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 5"" )
VAR _rf5_o = CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 5"" )
VAR _rf5_st = CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 5"" )
VAR _af5_r = CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 5 (AE)"" )
VAR _af5_o = CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 5 (AE)"" )
VAR _af5_st = CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 5 (AE)"" )
VAR _bf5 = CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE FWKO 5"" )
VAR _rt1_r = CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA TANQUE DE CABEZA 1"" )
VAR _rt1_o = CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA TANQUE DE CABEZA 1"" )
VAR _rt1_st = CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA TANQUE DE CABEZA 1"" )
VAR _bt1 = CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE TK CABEZA 1"" )
VAR _rt2_r = CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA TANQUE DE CABEZA 2"" )
VAR _rt2_o = CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA TANQUE DE CABEZA 2"" )
VAR _rt2_st = CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA TANQUE DE CABEZA 2"" )
VAR _bt2 = CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE TK CABEZA 2"" )
VAR _rtr_r = CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA TRATADORES"" )
VAR _rtr_o = CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA TRATADORES"" )
VAR _rtr_st = CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA TRATADORES"" )
VAR _rsk_r = CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""RECUPERACION SKIM TANK"" )
VAR _rsk_o = CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""RECUPERACION SKIM TANK"" )
VAR _rsk_st = CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""RECUPERACION SKIM TANK"" )
VAR _e0001 = CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE TRATADOR ET 0001"" )
VAR _e0101 = CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE TRATADOR ET 0101"" )
VAR _e0201 = CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE TRATADOR ET 0201"" )
VAR _e0301 = CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE TRATADOR ET 0301"" )
VAR _e0401 = CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE TRATADOR ET 0401"" )
VAR _e0501 = CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE TRATADOR ET 0501"" )
VAR _ral_r = CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA ALMACENAMIENTO"" )
VAR _ral_o = CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA ALMACENAMIENTO"" )
VAR _ral_st = CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA ALMACENAMIENTO"" )
VAR _tk103 = CALCULATE ( [BSW fiscalizado %], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = ""TK-103"" )
VAR _tk103p = CALCULATE ( [Puesta a punto h], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = ""TK-103"" )
VAR _tk203 = CALCULATE ( [BSW fiscalizado %], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = ""TK-203"" )
VAR _tk203p = CALCULATE ( [Puesta a punto h], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = ""TK-203"" )
VAR _tk303 = CALCULATE ( [BSW fiscalizado %], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = ""TK-303"" )
VAR _tk303p = CALCULATE ( [Puesta a punto h], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = ""TK-303"" )
VAR _temp = [Average Temperatura]
VAR _c_af1 = IF ( ISBLANK ( _af1_r ) || ISBLANK ( _af1_o ) || _af1_o = 0, ""nd"", VAR d = ABS ( _af1_r - _af1_o ) / _af1_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_af1_st = IF ( ISBLANK ( _af1_st ), ""nd"", IF ( _af1_st >= 5, ""ok"", IF ( _af1_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_af2 = IF ( ISBLANK ( _af2_r ) || ISBLANK ( _af2_o ) || _af2_o = 0, ""nd"", VAR d = ABS ( _af2_r - _af2_o ) / _af2_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_af2_st = IF ( ISBLANK ( _af2_st ), ""nd"", IF ( _af2_st >= 5, ""ok"", IF ( _af2_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_af3 = IF ( ISBLANK ( _af3_r ) || ISBLANK ( _af3_o ) || _af3_o = 0, ""nd"", VAR d = ABS ( _af3_r - _af3_o ) / _af3_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_af3_st = IF ( ISBLANK ( _af3_st ), ""nd"", IF ( _af3_st >= 5, ""ok"", IF ( _af3_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_af4 = IF ( ISBLANK ( _af4_r ) || ISBLANK ( _af4_o ) || _af4_o = 0, ""nd"", VAR d = ABS ( _af4_r - _af4_o ) / _af4_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_af4_st = IF ( ISBLANK ( _af4_st ), ""nd"", IF ( _af4_st >= 5, ""ok"", IF ( _af4_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_af5 = IF ( ISBLANK ( _af5_r ) || ISBLANK ( _af5_o ) || _af5_o = 0, ""nd"", VAR d = ABS ( _af5_r - _af5_o ) / _af5_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_af5_st = IF ( ISBLANK ( _af5_st ), ""nd"", IF ( _af5_st >= 5, ""ok"", IF ( _af5_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_bf1 = IF ( ISBLANK ( _bf1 ) || ISBLANK ( 25.0 ), ""nd"", IF ( _bf1 <= 0.85 * 25.0, ""ok"", IF ( _bf1 <= 25.0, ""warn"", ""alm"" ) ) )
VAR _c_bf2 = IF ( ISBLANK ( _bf2 ) || ISBLANK ( 25.0 ), ""nd"", IF ( _bf2 <= 0.85 * 25.0, ""ok"", IF ( _bf2 <= 25.0, ""warn"", ""alm"" ) ) )
VAR _c_bf3 = IF ( ISBLANK ( _bf3 ) || ISBLANK ( 25.0 ), ""nd"", IF ( _bf3 <= 0.85 * 25.0, ""ok"", IF ( _bf3 <= 25.0, ""warn"", ""alm"" ) ) )
VAR _c_bf4 = IF ( ISBLANK ( _bf4 ) || ISBLANK ( 25.0 ), ""nd"", IF ( _bf4 <= 0.85 * 25.0, ""ok"", IF ( _bf4 <= 25.0, ""warn"", ""alm"" ) ) )
VAR _c_bf5 = IF ( ISBLANK ( _bf5 ) || ISBLANK ( 25.0 ), ""nd"", IF ( _bf5 <= 0.85 * 25.0, ""ok"", IF ( _bf5 <= 25.0, ""warn"", ""alm"" ) ) )
VAR _c_bfw = IF ( ISBLANK ( _bfw ) || ISBLANK ( 25.0 ), ""nd"", IF ( _bfw <= 0.85 * 25.0, ""ok"", IF ( _bfw <= 25.0, ""warn"", ""alm"" ) ) )
VAR _c_bswf = IF ( ISBLANK ( _bswf ) || ISBLANK ( _meta ), ""nd"", IF ( _bswf <= 0.85 * _meta, ""ok"", IF ( _bswf <= _meta, ""warn"", ""alm"" ) ) )
VAR _c_bt1 = IF ( ISBLANK ( _bt1 ) || ISBLANK ( 8.0 ), ""nd"", IF ( _bt1 <= 0.85 * 8.0, ""ok"", IF ( _bt1 <= 8.0, ""warn"", ""alm"" ) ) )
VAR _c_bt2 = IF ( ISBLANK ( _bt2 ) || ISBLANK ( 8.0 ), ""nd"", IF ( _bt2 <= 0.85 * 8.0, ""ok"", IF ( _bt2 <= 8.0, ""warn"", ""alm"" ) ) )
VAR _c_btc = IF ( ISBLANK ( _btc ) || ISBLANK ( 8.0 ), ""nd"", IF ( _btc <= 0.85 * 8.0, ""ok"", IF ( _btc <= 8.0, ""warn"", ""alm"" ) ) )
VAR _c_btr = IF ( ISBLANK ( _btr ) || ISBLANK ( 1.5 ), ""nd"", IF ( _btr <= 0.85 * 1.5, ""ok"", IF ( _btr <= 1.5, ""warn"", ""alm"" ) ) )
VAR _c_e0001 = IF ( ISBLANK ( _e0001 ) || ISBLANK ( 1.5 ), ""nd"", IF ( _e0001 <= 0.85 * 1.5, ""ok"", IF ( _e0001 <= 1.5, ""warn"", ""alm"" ) ) )
VAR _c_e0101 = IF ( ISBLANK ( _e0101 ) || ISBLANK ( 1.5 ), ""nd"", IF ( _e0101 <= 0.85 * 1.5, ""ok"", IF ( _e0101 <= 1.5, ""warn"", ""alm"" ) ) )
VAR _c_e0201 = IF ( ISBLANK ( _e0201 ) || ISBLANK ( 1.5 ), ""nd"", IF ( _e0201 <= 0.85 * 1.5, ""ok"", IF ( _e0201 <= 1.5, ""warn"", ""alm"" ) ) )
VAR _c_e0301 = IF ( ISBLANK ( _e0301 ) || ISBLANK ( 1.5 ), ""nd"", IF ( _e0301 <= 0.85 * 1.5, ""ok"", IF ( _e0301 <= 1.5, ""warn"", ""alm"" ) ) )
VAR _c_e0401 = IF ( ISBLANK ( _e0401 ) || ISBLANK ( 1.5 ), ""nd"", IF ( _e0401 <= 0.85 * 1.5, ""ok"", IF ( _e0401 <= 1.5, ""warn"", ""alm"" ) ) )
VAR _c_e0501 = IF ( ISBLANK ( _e0501 ) || ISBLANK ( 1.5 ), ""nd"", IF ( _e0501 <= 0.85 * 1.5, ""ok"", IF ( _e0501 <= 1.5, ""warn"", ""alm"" ) ) )
VAR _c_pap = IF ( ISBLANK ( _pap ) || ISBLANK ( 12 ), ""nd"", IF ( _pap <= 0.85 * 12, ""ok"", IF ( _pap <= 12, ""warn"", ""alm"" ) ) )
VAR _c_ppmg = IF ( ISBLANK ( _ppmg ) || ISBLANK ( _ppmgo ) || _ppmgo = 0, ""nd"", VAR d = ABS ( _ppmg - _ppmgo ) / _ppmgo RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ral = IF ( ISBLANK ( _ral_r ) || ISBLANK ( _ral_o ) || _ral_o = 0, ""nd"", VAR d = ABS ( _ral_r - _ral_o ) / _ral_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ral_st = IF ( ISBLANK ( _ral_st ), ""nd"", IF ( _ral_st >= 5, ""ok"", IF ( _ral_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rf1 = IF ( ISBLANK ( _rf1_r ) || ISBLANK ( _rf1_o ) || _rf1_o = 0, ""nd"", VAR d = ABS ( _rf1_r - _rf1_o ) / _rf1_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rf1_st = IF ( ISBLANK ( _rf1_st ), ""nd"", IF ( _rf1_st >= 5, ""ok"", IF ( _rf1_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rf2 = IF ( ISBLANK ( _rf2_r ) || ISBLANK ( _rf2_o ) || _rf2_o = 0, ""nd"", VAR d = ABS ( _rf2_r - _rf2_o ) / _rf2_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rf2_st = IF ( ISBLANK ( _rf2_st ), ""nd"", IF ( _rf2_st >= 5, ""ok"", IF ( _rf2_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rf3 = IF ( ISBLANK ( _rf3_r ) || ISBLANK ( _rf3_o ) || _rf3_o = 0, ""nd"", VAR d = ABS ( _rf3_r - _rf3_o ) / _rf3_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rf3_st = IF ( ISBLANK ( _rf3_st ), ""nd"", IF ( _rf3_st >= 5, ""ok"", IF ( _rf3_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rf4 = IF ( ISBLANK ( _rf4_r ) || ISBLANK ( _rf4_o ) || _rf4_o = 0, ""nd"", VAR d = ABS ( _rf4_r - _rf4_o ) / _rf4_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rf4_st = IF ( ISBLANK ( _rf4_st ), ""nd"", IF ( _rf4_st >= 5, ""ok"", IF ( _rf4_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rf5 = IF ( ISBLANK ( _rf5_r ) || ISBLANK ( _rf5_o ) || _rf5_o = 0, ""nd"", VAR d = ABS ( _rf5_r - _rf5_o ) / _rf5_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rf5_st = IF ( ISBLANK ( _rf5_st ), ""nd"", IF ( _rf5_st >= 5, ""ok"", IF ( _rf5_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rsk = IF ( ISBLANK ( _rsk_r ) || ISBLANK ( _rsk_o ) || _rsk_o = 0, ""nd"", VAR d = ABS ( _rsk_r - _rsk_o ) / _rsk_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rsk_st = IF ( ISBLANK ( _rsk_st ), ""nd"", IF ( _rsk_st >= 5, ""ok"", IF ( _rsk_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rt1 = IF ( ISBLANK ( _rt1_r ) || ISBLANK ( _rt1_o ) || _rt1_o = 0, ""nd"", VAR d = ABS ( _rt1_r - _rt1_o ) / _rt1_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rt1_st = IF ( ISBLANK ( _rt1_st ), ""nd"", IF ( _rt1_st >= 5, ""ok"", IF ( _rt1_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rt2 = IF ( ISBLANK ( _rt2_r ) || ISBLANK ( _rt2_o ) || _rt2_o = 0, ""nd"", VAR d = ABS ( _rt2_r - _rt2_o ) / _rt2_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rt2_st = IF ( ISBLANK ( _rt2_st ), ""nd"", IF ( _rt2_st >= 5, ""ok"", IF ( _rt2_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rtr = IF ( ISBLANK ( _rtr_r ) || ISBLANK ( _rtr_o ) || _rtr_o = 0, ""nd"", VAR d = ABS ( _rtr_r - _rtr_o ) / _rtr_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rtr_st = IF ( ISBLANK ( _rtr_st ), ""nd"", IF ( _rtr_st >= 5, ""ok"", IF ( _rtr_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_tempc = IF ( ISBLANK ( _temp ), ""nd"", IF ( _temp >= 0, ""ok"", IF ( _temp >= 0, ""warn"", ""alm"" ) ) )
VAR _c_tk103 = IF ( ISBLANK ( _tk103 ) || ISBLANK ( _meta ), ""nd"", IF ( _tk103 <= 0.85 * _meta, ""ok"", IF ( _tk103 <= _meta, ""warn"", ""alm"" ) ) )
VAR _c_tk103p = IF ( ISBLANK ( _tk103p ) || ISBLANK ( 12 ), ""nd"", IF ( _tk103p <= 0.85 * 12, ""ok"", IF ( _tk103p <= 12, ""warn"", ""alm"" ) ) )
VAR _c_tk203 = IF ( ISBLANK ( _tk203 ) || ISBLANK ( _meta ), ""nd"", IF ( _tk203 <= 0.85 * _meta, ""ok"", IF ( _tk203 <= _meta, ""warn"", ""alm"" ) ) )
VAR _c_tk203p = IF ( ISBLANK ( _tk203p ) || ISBLANK ( 12 ), ""nd"", IF ( _tk203p <= 0.85 * 12, ""ok"", IF ( _tk203p <= 12, ""warn"", ""alm"" ) ) )
VAR _c_tk303 = IF ( ISBLANK ( _tk303 ) || ISBLANK ( _meta ), ""nd"", IF ( _tk303 <= 0.85 * _meta, ""ok"", IF ( _tk303 <= _meta, ""warn"", ""alm"" ) ) )
VAR _c_tk303p = IF ( ISBLANK ( _tk303p ) || ISBLANK ( 12 ), ""nd"", IF ( _tk303p <= 0.85 * 12, ""ok"", IF ( _tk303p <= 12, ""warn"", ""alm"" ) ) )
VAR _n_ncorte = IF ( ISBLANK ( _corte ) || _corte <= 0, 0, ROUND ( 92 * ( LOG10 ( MAX ( MIN ( _corte, 100 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 100 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_nbfw = IF ( ISBLANK ( _bfw ) || _bfw <= 0, 0, ROUND ( 92 * ( LOG10 ( MAX ( MIN ( _bfw, 100 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 100 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_nbtc = IF ( ISBLANK ( _btc ) || _btc <= 0, 0, ROUND ( 92 * ( LOG10 ( MAX ( MIN ( _btc, 100 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 100 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_nbtr = IF ( ISBLANK ( _btr ) || _btr <= 0, 0, ROUND ( 92 * ( LOG10 ( MAX ( MIN ( _btr, 100 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 100 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_nbswf = IF ( ISBLANK ( _bswf ) || _bswf <= 0, 0, ROUND ( 92 * ( LOG10 ( MAX ( MIN ( _bswf, 100 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 100 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_al_p = IF ( _c_rf1 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af1 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf2 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af2 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf3 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af3 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf4 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af4 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf5 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af5 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rt1 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rt2 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rtr IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rsk IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ral IN { ""warn"", ""alm"" }, 1, 0 )
VAR _n_al_s = IF ( _c_rf1_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af1_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf2_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af2_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf3_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af3_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf4_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af4_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf5_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af5_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rt1_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rt2_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rtr_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rsk_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ral_st IN { ""warn"", ""alm"" }, 1, 0 )
VAR _n_al_b = IF ( _c_bf1 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_bf2 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_bf3 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_bf4 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_bf5 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_bt1 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_bt2 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_e0001 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_e0101 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_e0201 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_e0301 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_e0401 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_e0501 IN { ""warn"", ""alm"" }, 1, 0 )
VAR _n_al_t = IF ( _c_tk103 = ""alm"", 1, 0 ) + IF ( _c_tk203 = ""alm"", 1, 0 ) + IF ( _c_tk303 = ""alm"", 1, 0 )
VAR _t_prod = IF ( ISBLANK ( _prod ), ""—"", FORMAT ( _prod, ""#,0"" ) )
VAR _t_ppmg = IF ( ISBLANK ( _ppmg ), ""—"", FORMAT ( _ppmg, ""0.0"" ) )
VAR _t_bswf = IF ( ISBLANK ( _bswf ), ""—"", FORMAT ( _bswf, ""0.00"" ) )
VAR _t_pap = IF ( ISBLANK ( _pap ), ""—"", FORMAT ( _pap, ""0.0"" ) )
VAR _t_rdgpd = IF ( ISBLANK ( _rdgpd ), ""—"", FORMAT ( _rdgpd, ""#,0.0"" ) )
VAR _t_corte = IF ( ISBLANK ( _corte ), ""—"", FORMAT ( _corte, ""0.0"" ) )
VAR _t_rf1_r = IF ( ISBLANK ( _rf1_r ), ""—"", FORMAT ( _rf1_r, ""0.0"" ) )
VAR _t_af1_r = IF ( ISBLANK ( _af1_r ), ""—"", FORMAT ( _af1_r, ""0.0"" ) )
VAR _t_bf1 = IF ( ISBLANK ( _bf1 ), ""—"", FORMAT ( _bf1, ""0.0"" ) )
VAR _t_rf2_r = IF ( ISBLANK ( _rf2_r ), ""—"", FORMAT ( _rf2_r, ""0.0"" ) )
VAR _t_af2_r = IF ( ISBLANK ( _af2_r ), ""—"", FORMAT ( _af2_r, ""0.0"" ) )
VAR _t_bf2 = IF ( ISBLANK ( _bf2 ), ""—"", FORMAT ( _bf2, ""0.0"" ) )
VAR _t_rf3_r = IF ( ISBLANK ( _rf3_r ), ""—"", FORMAT ( _rf3_r, ""0.0"" ) )
VAR _t_af3_r = IF ( ISBLANK ( _af3_r ), ""—"", FORMAT ( _af3_r, ""0.0"" ) )
VAR _t_bf3 = IF ( ISBLANK ( _bf3 ), ""—"", FORMAT ( _bf3, ""0.0"" ) )
VAR _t_rf4_r = IF ( ISBLANK ( _rf4_r ), ""—"", FORMAT ( _rf4_r, ""0.0"" ) )
VAR _t_af4_r = IF ( ISBLANK ( _af4_r ), ""—"", FORMAT ( _af4_r, ""0.0"" ) )
VAR _t_bf4 = IF ( ISBLANK ( _bf4 ), ""—"", FORMAT ( _bf4, ""0.0"" ) )
VAR _t_rf5_r = IF ( ISBLANK ( _rf5_r ), ""—"", FORMAT ( _rf5_r, ""0.0"" ) )
VAR _t_af5_r = IF ( ISBLANK ( _af5_r ), ""—"", FORMAT ( _af5_r, ""0.0"" ) )
VAR _t_bf5 = IF ( ISBLANK ( _bf5 ), ""—"", FORMAT ( _bf5, ""0.0"" ) )
VAR _t_rt1_r = IF ( ISBLANK ( _rt1_r ), ""—"", FORMAT ( _rt1_r, ""0.0"" ) )
VAR _t_bt1 = IF ( ISBLANK ( _bt1 ), ""—"", FORMAT ( _bt1, ""0.0"" ) )
VAR _t_rt2_r = IF ( ISBLANK ( _rt2_r ), ""—"", FORMAT ( _rt2_r, ""0.0"" ) )
VAR _t_bt2 = IF ( ISBLANK ( _bt2 ), ""—"", FORMAT ( _bt2, ""0.0"" ) )
VAR _t_rtr_r = IF ( ISBLANK ( _rtr_r ), ""—"", FORMAT ( _rtr_r, ""0.0"" ) )
VAR _t_rsk_r = IF ( ISBLANK ( _rsk_r ), ""—"", FORMAT ( _rsk_r, ""0.0"" ) )
VAR _t_natas = IF ( ISBLANK ( _natas ), ""—"", FORMAT ( _natas, ""#,0"" ) )
VAR _t_e0001 = IF ( ISBLANK ( _e0001 ), ""—"", FORMAT ( _e0001, ""0.0"" ) )
VAR _t_e0101 = IF ( ISBLANK ( _e0101 ), ""—"", FORMAT ( _e0101, ""0.0"" ) )
VAR _t_e0201 = IF ( ISBLANK ( _e0201 ), ""—"", FORMAT ( _e0201, ""0.0"" ) )
VAR _t_e0301 = IF ( ISBLANK ( _e0301 ), ""—"", FORMAT ( _e0301, ""0.0"" ) )
VAR _t_e0401 = IF ( ISBLANK ( _e0401 ), ""—"", FORMAT ( _e0401, ""0.0"" ) )
VAR _t_e0501 = IF ( ISBLANK ( _e0501 ), ""—"", FORMAT ( _e0501, ""0.0"" ) )
VAR _t_ral_r = IF ( ISBLANK ( _ral_r ), ""—"", FORMAT ( _ral_r, ""0.0"" ) )
VAR _t_tk103 = IF ( ISBLANK ( _tk103 ), ""—"", FORMAT ( _tk103, ""0.00"" ) )
VAR _t_tk103p = IF ( ISBLANK ( _tk103p ), ""—"", FORMAT ( _tk103p, ""0.0"" ) )
VAR _t_tk203 = IF ( ISBLANK ( _tk203 ), ""—"", FORMAT ( _tk203, ""0.00"" ) )
VAR _t_tk203p = IF ( ISBLANK ( _tk203p ), ""—"", FORMAT ( _tk203p, ""0.0"" ) )
VAR _t_tk303 = IF ( ISBLANK ( _tk303 ), ""—"", FORMAT ( _tk303, ""0.00"" ) )
VAR _t_tk303p = IF ( ISBLANK ( _tk303p ), ""—"", FORMAT ( _tk303p, ""0.0"" ) )
VAR _t_temp = IF ( ISBLANK ( _temp ), ""—"", FORMAT ( _temp, ""0"" ) )
VAR _t_meta = IF ( ISBLANK ( _meta ), ""—"", FORMAT ( _meta, ""0.0"" ) )
VAR _t_bfw = IF ( ISBLANK ( _bfw ), ""—"", FORMAT ( _bfw, ""0.0"" ) )
VAR _t_btc = IF ( ISBLANK ( _btc ), ""—"", FORMAT ( _btc, ""0.0"" ) )
VAR _t_btr = IF ( ISBLANK ( _btr ), ""—"", FORMAT ( _btr, ""0.00"" ) )
VAR _s0 =
    ""<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 1600 900' width='1600' height='900'><style>text{font-family:Segoe UI,Arial,sans-serif;fill:rgb(222,228,236)}.d{fill:rgb(138,150,166)}.s{font-size:11px}.m{font-size:13px}.b{font-weight:600}.l{font-size:16px;font-weight:600}.xl{font-size:24px;font-weight:700}.h{font-size:12px;font-weight:600;letter-spacing:1.5px;fill:rgb(138,150,166)}.eq{fill:rgb(36,44,56);stroke:rgb(120,134,152);stroke-width:1.5}.pn{fill:rgb(28,34,43);stroke:rgb(52,62,76);stroke-width:1}.po{stroke:rgb(170,105,40);stroke-width:6;fill:none}.pw{stroke:rgb(40,122,192);stroke-width:6;fill:none}.pr{stroke:rgb(222,52,52);stroke-width:6;fill:none}.pm{stroke:rgb(150,32,66);stroke-width:6;fill:none}.pk{stroke:rgb(10,10,12);stroke-width:5;fill:none}.pu{stroke:rgb(150,160,172);stroke-width:9;fill:none}.pg{stroke:rgb(150,165,180);stroke-width:6;fill:none}.pq{stroke:rgb(120,134,152);stroke-width:1.5;fill:none;stroke-dasharray:3 3}.fl{stroke:rgb(255,255,255);stroke-opacity:.45;stroke-width:2;fill:none;stroke-dasharray:5 11;animation:f 1.1s linear infinite}@keyframes f{to{stroke-dashoffset:-16}}@keyframes k{50%{opacity:.2}}.fok{fill:rgb(46,164,94)}.fwarn{fill:rgb(242,182,46)}.falm{fill:rgb(230,60,56);animation:k 1s steps(1) infinite}.fnd{fill:rgb(96,106,120)}.sok{stroke:rgb(46,164,94)}.swarn{stroke:rgb(242,182,46)}.salm{stroke:rgb(230,60,56);animation:k 1s steps(1) infinite}.snd{stroke:rgb(96,106,120)}.tok{fill:rgb(98,206,140)}.twarn{fill:rgb(250,200,80)}.talm{fill:rgb(255,110,100)}.tnd{fill:rgb(138,150,166)}</style><defs><linearGradient id='go' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(150,96,42)'/><stop offset='.62' stop-color='rgb(96,60,28)'/><stop offset='.63' stop-color='rgb(36,92,150)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient><linearGradient id='gt' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(36,44,56)'/><stop offset='.22' stop-color='rgb(36,44,56)'/><stop offset='.23' stop-color='rgb(140,90,38)'/><stop offset='.84' stop-color='rgb(92,58,26)'/><stop offset='.85' stop-color='rgb(30,84,140)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient><linearGradient id='gw' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(36,44,56)'/><stop offset='.2' stop-color='rgb(36,44,56)'/><stop offset='.21' stop-color='rgb(120,100,60)'/><stop offset='.3' stop-color='rgb(120,100,60)'/><stop offset='.31' stop-color='rgb(40,110,170)'/><stop offset='1' stop-color='rgb(22,66,118)'/></linearGradient><linearGradient id='gp' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(50,140,200)'/><stop offset='1' stop-color='rgb(24,74,126)'/></linearGradient></defs><rect width='1600' height='900' fill='rgb(20,25,32)'/><rect x='0' y='0' width='1600' height='88' fill='rgb(26,31,40)'/><rect x='0' y='86' width='1600' height='2' fill='rgb(164,38,44)'/><text x='24' y='36' class='l' style='font-size:20px;letter-spacing:.5px'>DESHIDRATACIÓN DE CRUDO</text><text x='24' y='62' class='m d'>Prueba de campo Rubiales · RD EXP-EB-10079 · AE MC MX 7-4533</text><rect x='560' y='14' width='196' height='58' rx='6' class='pn'/><text x='574' y='33' class='s d'>PRODUCCIÓN REPORTADA</text><text x='574' y='61' class='xl'>""
    & _t_prod
    & ""<tspan class='m d'> BOPD</tspan></text><rect x='766' y='14' width='196' height='58' rx='6' class='pn'/><rect x='766' y='14' width='5' height='58' rx='2' class='f""
    & _c_ppmg
    & ""'/><text x='780' y='33' class='s d'>PPM ROMPEDOR GLOBAL</text><text x='780' y='61' class='xl'>""
    & _t_ppmg
    & ""<tspan class='m d'> ppm</tspan></text><rect x='972' y='14' width='196' height='58' rx='6' class='pn'/><rect x='972' y='14' width='5' height='58' rx='2' class='f""
    & _c_bswf
    & ""'/><text x='986' y='33' class='s d'>BSW FISCALIZADO</text><text x='986' y='61' class='xl'>""
    & _t_bswf
    & ""<tspan class='m d'> %</tspan></text><rect x='1178' y='14' width='196' height='58' rx='6' class='pn'/><rect x='1178' y='14' width='5' height='58' rx='2' class='f""
    & _c_pap
    & ""'/><text x='1192' y='33' class='s d'>PUESTA A PUNTO</text><text x='1192' y='61' class='xl'>""
    & _t_pap
    & ""<tspan class='m d'> h</tspan></text><rect x='1384' y='14' width='196' height='58' rx='6' class='pn'/><text x='1398' y='33' class='s d'>ROMPEDOR CONSUMIDO</text><text x='1398' y='61' class='xl'>""
    & _t_rdgpd
    & ""<tspan class='m d'> GPD</tspan></text><text x='20' y='112' class='h'>MANIFOLD Y FWKO 300-TK-0101/0301</text><text x='20' y='128' class='s d'>5 FWKO · t. residencia 20–30 h</text><rect x='14' y='158' width='72' height='7' rx='2' fill='rgb(150,160,172)'/><rect x='20' y='165' width='7' height='5' fill='rgb(110,60,40)'/><rect x='35' y='165' width='7' height='5' fill='rgb(110,60,40)'/><rect x='50' y='165' width='7' height='5' fill='rgb(110,60,40)'/><rect x='65' y='165' width='7' height='5' fill='rgb(110,60,40)'/><rect x='80' y='165' width='7' height='5' fill='rgb(110,60,40)'/><text x='24' y='153' class='s b'>MANIFOLD 1A</text><rect x='14' y='222' width='72' height='7' rx='2' fill='rgb(150,160,172)'/><rect x='20' y='229' width='7' height='5' fill='rgb(110,60,40)'/><rect x='35' y='229' width='7' height='5' fill='rgb(110,60,40)'/><rect x='50' y='229' width='7' height='5' fill='rgb(110,60,40)'/><rect x='65' y='229' width='7' height='5' fill='rgb(110,60,40)'/><rect x='80' y='229' width='7' height='5' fill='rgb(110,60,40)'/><text x='24' y='217' class='s b'>MANIFOLD 1B</text><path d='M18 170 L18 218' class='pr'/><path d='M18 170 L18 218' class='fl'/><path d='M86 226 L100 226' class='pr'/><path d='M86 226 L100 226' class='fl'/><text x='14' y='300' class='s d'>POZOS</text><text x='14' y='318' class='m b'>""
    & _t_prod
    & ""</text><text x='14' y='332' class='s d'>BOPD</text><text x='14' y='362' class='s d'>Corte agua</text><text x='14' y='378' class='m b'>""
    & _t_corte
    & ""<tspan class='s d'> %</tspan></text><path d='M100 185 L100 617' class='pr'/><text x='140' y='150' class='s b d' text-anchor='middle'>RD</text><text x='184' y='150' class='s b d' text-anchor='middle'>AE</text><path d='M100 185 L215 185' class='pr'/><path d='M100 185 L215 185' class='fl'/><line x1='140' y1='173' x2='140' y2='185' class='pq'/><circle cx='140' cy='163' r='10' class='f""
    & _c_rf1
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M136 158 L145 163 L136 168Z' fill='rgb(20,25,32)'/><text x='140' y='149' class='s d' text-anchor='middle'></text><text x='140' y='202' class='s b t""
    & _c_rf1
    & ""' text-anchor='middle'>""
    & _t_rf1_r
    & ""</text><line x1='184' y1='173' x2='184' y2='185' class='pq'/><circle cx='184' cy='163' r='10' class='f""
    & _c_af1
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M180 158 L189 163 L180 168Z' fill='rgb(20,25,32)'/><text x='184' y='149' class='s d' text-anchor='middle'></text><text x='184' y='202' class='s b t""
    & _c_af1
    & ""' text-anchor='middle'>""
    & _t_af1_r
    & ""</text><path d='M300 219 L300 231' class='pg'/><path d='M212 163 L300 151 L388 163Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/><rect x='215' y='163' width='170' height='56' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><path d='M286 167 h76 v4 h-76 v4 h76' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='218' y1='167' x2='274' y2='219' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/><text x='320.4' y='197' class='m b' text-anchor='middle'>FWKO 1</text><path d='M385 179 L478 179' class='pm'/><path d='M385 179 L478 179' class='fl'/><rect x='392' y='185' width='76' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_bf1
    & ""' stroke-width='2'/><circle cx='459' cy='194' r='4' class='f""
    & _c_bf1
    & ""'/><text x='399' y='198' class='s d'>BSW sal.</text><text x='399' y='212' class='l'>""
    & _t_bf1
    & ""<tspan class='s d'> %</tspan></text><path d='M100 293 L215 293' class='pr'/><path d='M100 293 L215 293' class='fl'/><line x1='140' y1='281' x2='140' y2='293' class='pq'/><circle cx='140' cy='271' r='10' class='f""
    & _c_rf2
VAR _s1 =
    ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M136 266 L145 271 L136 276Z' fill='rgb(20,25,32)'/><text x='140' y='257' class='s d' text-anchor='middle'></text><text x='140' y='310' class='s b t""
    & _c_rf2
    & ""' text-anchor='middle'>""
    & _t_rf2_r
    & ""</text><line x1='184' y1='281' x2='184' y2='293' class='pq'/><circle cx='184' cy='271' r='10' class='f""
    & _c_af2
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M180 266 L189 271 L180 276Z' fill='rgb(20,25,32)'/><text x='184' y='257' class='s d' text-anchor='middle'></text><text x='184' y='310' class='s b t""
    & _c_af2
    & ""' text-anchor='middle'>""
    & _t_af2_r
    & ""</text><path d='M300 327 L300 339' class='pg'/><path d='M212 271 L300 259 L388 271Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/><rect x='215' y='271' width='170' height='56' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><path d='M286 275 h76 v4 h-76 v4 h76' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='218' y1='275' x2='274' y2='327' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/><text x='320.4' y='305' class='m b' text-anchor='middle'>FWKO 2</text><path d='M385 287 L478 287' class='pm'/><path d='M385 287 L478 287' class='fl'/><rect x='392' y='293' width='76' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_bf2
    & ""' stroke-width='2'/><circle cx='459' cy='302' r='4' class='f""
    & _c_bf2
    & ""'/><text x='399' y='306' class='s d'>BSW sal.</text><text x='399' y='320' class='l'>""
    & _t_bf2
    & ""<tspan class='s d'> %</tspan></text><path d='M100 401 L215 401' class='pr'/><path d='M100 401 L215 401' class='fl'/><line x1='140' y1='389' x2='140' y2='401' class='pq'/><circle cx='140' cy='379' r='10' class='f""
    & _c_rf3
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M136 374 L145 379 L136 384Z' fill='rgb(20,25,32)'/><text x='140' y='365' class='s d' text-anchor='middle'></text><text x='140' y='418' class='s b t""
    & _c_rf3
    & ""' text-anchor='middle'>""
    & _t_rf3_r
    & ""</text><line x1='184' y1='389' x2='184' y2='401' class='pq'/><circle cx='184' cy='379' r='10' class='f""
    & _c_af3
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M180 374 L189 379 L180 384Z' fill='rgb(20,25,32)'/><text x='184' y='365' class='s d' text-anchor='middle'></text><text x='184' y='418' class='s b t""
    & _c_af3
    & ""' text-anchor='middle'>""
    & _t_af3_r
    & ""</text><path d='M300 435 L300 447' class='pg'/><path d='M212 379 L300 367 L388 379Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/><rect x='215' y='379' width='170' height='56' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><path d='M286 383 h76 v4 h-76 v4 h76' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='218' y1='383' x2='274' y2='435' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/><text x='320.4' y='413' class='m b' text-anchor='middle'>FWKO 3</text><path d='M385 395 L478 395' class='pm'/><path d='M385 395 L478 395' class='fl'/><rect x='392' y='401' width='76' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_bf3
    & ""' stroke-width='2'/><circle cx='459' cy='410' r='4' class='f""
    & _c_bf3
    & ""'/><text x='399' y='414' class='s d'>BSW sal.</text><text x='399' y='428' class='l'>""
    & _t_bf3
    & ""<tspan class='s d'> %</tspan></text><path d='M100 509 L215 509' class='pr'/><path d='M100 509 L215 509' class='fl'/><line x1='140' y1='497' x2='140' y2='509' class='pq'/><circle cx='140' cy='487' r='10' class='f""
    & _c_rf4
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M136 482 L145 487 L136 492Z' fill='rgb(20,25,32)'/><text x='140' y='473' class='s d' text-anchor='middle'></text><text x='140' y='526' class='s b t""
    & _c_rf4
    & ""' text-anchor='middle'>""
    & _t_rf4_r
VAR _s2 =
    ""</text><line x1='184' y1='497' x2='184' y2='509' class='pq'/><circle cx='184' cy='487' r='10' class='f""
    & _c_af4
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M180 482 L189 487 L180 492Z' fill='rgb(20,25,32)'/><text x='184' y='473' class='s d' text-anchor='middle'></text><text x='184' y='526' class='s b t""
    & _c_af4
    & ""' text-anchor='middle'>""
    & _t_af4_r
    & ""</text><path d='M300 543 L300 555' class='pg'/><path d='M212 487 L300 475 L388 487Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/><rect x='215' y='487' width='170' height='56' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><path d='M286 491 h76 v4 h-76 v4 h76' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='218' y1='491' x2='274' y2='543' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/><text x='320.4' y='521' class='m b' text-anchor='middle'>FWKO 4</text><path d='M385 503 L478 503' class='pm'/><path d='M385 503 L478 503' class='fl'/><rect x='392' y='509' width='76' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_bf4
    & ""' stroke-width='2'/><circle cx='459' cy='518' r='4' class='f""
    & _c_bf4
    & ""'/><text x='399' y='522' class='s d'>BSW sal.</text><text x='399' y='536' class='l'>""
    & _t_bf4
    & ""<tspan class='s d'> %</tspan></text><path d='M100 617 L215 617' class='pr'/><path d='M100 617 L215 617' class='fl'/><line x1='140' y1='605' x2='140' y2='617' class='pq'/><circle cx='140' cy='595' r='10' class='f""
    & _c_rf5
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M136 590 L145 595 L136 600Z' fill='rgb(20,25,32)'/><text x='140' y='581' class='s d' text-anchor='middle'></text><text x='140' y='634' class='s b t""
    & _c_rf5
    & ""' text-anchor='middle'>""
    & _t_rf5_r
    & ""</text><line x1='184' y1='605' x2='184' y2='617' class='pq'/><circle cx='184' cy='595' r='10' class='f""
    & _c_af5
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M180 590 L189 595 L180 600Z' fill='rgb(20,25,32)'/><text x='184' y='581' class='s d' text-anchor='middle'></text><text x='184' y='634' class='s b t""
    & _c_af5
    & ""' text-anchor='middle'>""
    & _t_af5_r
    & ""</text><path d='M300 651 L300 663' class='pg'/><path d='M212 595 L300 583 L388 595Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/><rect x='215' y='595' width='170' height='56' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><path d='M286 599 h76 v4 h-76 v4 h76' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='218' y1='599' x2='274' y2='651' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/><text x='320.4' y='629' class='m b' text-anchor='middle'>FWKO 5</text><path d='M385 611 L478 611' class='pm'/><path d='M385 611 L478 611' class='fl'/><rect x='392' y='617' width='76' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_bf5
    & ""' stroke-width='2'/><circle cx='459' cy='626' r='4' class='f""
    & _c_bf5
    & ""'/><text x='399' y='630' class='s d'>BSW sal.</text><text x='399' y='644' class='l'>""
    & _t_bf5
    & ""<tspan class='s d'> %</tspan></text><path d='M478 179 L478 611' class='pm'/><text x='215' y='678' class='s d'>Agua libre → pantalla Tratamiento de agua</text><text x='510' y='112' class='h'>TK DE CABEZA 300-TK-0001</text><text x='510' y='128' class='s d'>t. residencia 3–6 h</text><path d='M478 401 L510 401' class='pm'/><path d='M478 401 L510 401' class='fl'/><path d='M510 235 L510 505' class='pm'/><path d='M510 235 L590 235' class='pm'/><path d='M510 235 L590 235' class='fl'/><line x1='550' y1='223' x2='550' y2='235' class='pq'/><circle cx='550' cy='213' r='10' class='f""
    & _c_rt1
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M546 208 L555 213 L546 218Z' fill='rgb(20,25,32)'/><text x='550' y='199' class='s d' text-anchor='middle'>RD</text><text x='550' y='252' class='s b t""
    & _c_rt1
    & ""' text-anchor='middle'>""
    & _t_rt1_r
    & ""</text><path d='M700 205 L730 205' class='pm'/><path d='M700 205 L730 205' class='fl'/><path d='M590 175 Q645.0 155 700 175 L700 335 L590 335Z' fill='url(#gt)' stroke='rgb(120,134,152)' stroke-width='1.5'/><text x='645.0' y='191' class='m b' text-anchor='middle'>TK CABEZA 1</text><rect x='590' y='343' width='110' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_bt1
    & ""' stroke-width='2'/><circle cx='691' cy='352' r='4' class='f""
    & _c_bt1
VAR _s3 =
    ""'/><text x='597' y='356' class='s d'>BSW rebose</text><text x='597' y='370' class='l'>""
    & _t_bt1
    & ""<tspan class='s d'> %</tspan></text><path d='M510 505 L590 505' class='pm'/><path d='M510 505 L590 505' class='fl'/><line x1='550' y1='493' x2='550' y2='505' class='pq'/><circle cx='550' cy='483' r='10' class='f""
    & _c_rt2
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M546 478 L555 483 L546 488Z' fill='rgb(20,25,32)'/><text x='550' y='469' class='s d' text-anchor='middle'>RD</text><text x='550' y='522' class='s b t""
    & _c_rt2
    & ""' text-anchor='middle'>""
    & _t_rt2_r
    & ""</text><path d='M700 475 L730 475' class='pm'/><path d='M700 475 L730 475' class='fl'/><path d='M590 445 Q645.0 425 700 445 L700 605 L590 605Z' fill='url(#gt)' stroke='rgb(120,134,152)' stroke-width='1.5'/><text x='645.0' y='461' class='m b' text-anchor='middle'>TK CABEZA 2</text><rect x='590' y='613' width='110' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_bt2
    & ""' stroke-width='2'/><circle cx='691' cy='622' r='4' class='f""
    & _c_bt2
    & ""'/><text x='597' y='626' class='s d'>BSW rebose</text><text x='597' y='640' class='l'>""
    & _t_bt2
    & ""<tspan class='s d'> %</tspan></text><path d='M730 205 L730 475' class='pm'/><text x='760' y='112' class='h'>CALENTAMIENTO Y TRATADORES ET</text><text x='760' y='128' class='s d'>t. residencia 30–60 min</text><path d='M730 340 L905 340' class='pm'/><path d='M730 340 L905 340' class='fl'/><rect x='735' y='334' width='14' height='12' rx='2' fill='rgb(38,78,190)' stroke='rgb(150,170,230)'/><circle cx='755' cy='340' r='9' fill='rgb(38,78,190)' stroke='rgb(150,170,230)' stroke-width='1.5'/><circle cx='755' cy='340' r='3' fill='rgb(210,220,245)'/><text x='752' y='362' class='s d' text-anchor='middle' style='font-size:10px'>Houttuin</text><line x1='792' y1='328' x2='792' y2='340' class='pq'/><circle cx='792' cy='318' r='10' class='f""
    & _c_rtr
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M788 313 L797 318 L788 323Z' fill='rgb(20,25,32)'/><text x='792' y='304' class='s d' text-anchor='middle'>RD</text><text x='792' y='357' class='s b t""
    & _c_rtr
    & ""' text-anchor='middle'>""
    & _t_rtr_r
    & ""</text><rect x='832' y='329' width='50' height='22' rx='5' fill='rgb(150,220,235)' stroke='rgb(80,140,160)' stroke-width='1.5'/><rect x='827' y='326' width='6' height='28' fill='rgb(110,120,140)'/><rect x='881' y='326' width='6' height='28' fill='rgb(110,120,140)'/><line x1='847' y1='329' x2='847' y2='322' stroke='rgb(110,120,140)' stroke-width='4'/><line x1='867' y1='351' x2='867' y2='358' stroke='rgb(110,120,140)' stroke-width='4'/><text x='857.0' y='374' class='s d' text-anchor='middle' style='font-size:10px'>HE-0002/0402</text><path d='M866 286 V318' stroke='rgb(222,52,52)' stroke-width='2'/><path d='M861 312 L866 322 L871 312Z' fill='rgb(222,52,52)'/><text x='872' y='296' class='s d' style='font-size:10px'>vapor</text><path d='M700 730 L815 730 L815 340' class='pm'/><path d='M700 730 L815 730 L815 340' class='fl'/><path d='M557 708 L630 696 L703 708Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/><rect x='560' y='708' width='140' height='58' fill='url(#gw)' stroke='rgb(120,134,152)' stroke-width='1.5'/><line x1='563' y1='712' x2='609' y2='766' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/><text x='646.8' y='735.0' class='m b' text-anchor='middle'>SKIM</text><text x='646.8' y='752.0' class='s' text-anchor='middle' style='font-size:9px'>400-TK-0101</text><line x1='760' y1='718' x2='760' y2='730' class='pq'/><circle cx='760' cy='708' r='10' class='f""
    & _c_rsk
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M756 703 L765 708 L756 713Z' fill='rgb(20,25,32)'/><text x='760' y='694' class='s d' text-anchor='middle'>RD skim</text><text x='760' y='747' class='s b t""
    & _c_rsk
    & ""' text-anchor='middle'>""
    & _t_rsk_r
    & ""</text><text x='420' y='722' class='s d'>Natas recuperadas</text><text x='420' y='740' class='m b'>""
    & _t_natas
    & ""<tspan class='s d'> BOPD</tspan></text><path d='M905 187 L905 407' class='pm'/><path d='M905 187 L1135 187' class='pm'/><path d='M1135 187 L1160 187' class='pu'/><path d='M1135 187 L1160 187' class='pk'/><path d='M905 297 L1135 297' class='pm'/><path d='M1135 297 L1160 297' class='pu'/><path d='M1135 297 L1160 297' class='pk'/><path d='M905 407 L1135 407' class='pm'/><path d='M1135 407 L1160 407' class='pu'/><path d='M1135 407 L1160 407' class='pk'/><path d='M1160 187 L1160 407' class='pu'/><path d='M1160 187 L1160 407' class='pk'/><rect x='955' y='158' width='40' height='8' fill='rgb(120,124,132)'/><rect x='943' y='165' width='64' height='6' fill='rgb(240,220,40)'/><rect x='925' y='170' width='100' height='34' rx='17' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><text x='975.0' y='185.0' class='s b' text-anchor='middle'>ET-0001</text><rect x='939' y='210' width='72' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_e0001
    & ""' stroke-width='2'/><circle cx='1002' cy='219' r='4' class='f""
    & _c_e0001
    & ""'/><text x='946' y='223' class='s d'>BSW</text><text x='946' y='237' class='l'>""
    & _t_e0001
    & ""<tspan class='s d'> %</tspan></text><rect x='1065' y='158' width='40' height='8' fill='rgb(120,124,132)'/><rect x='1053' y='165' width='64' height='6' fill='rgb(240,220,40)'/><rect x='1035' y='170' width='100' height='34' rx='17' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><text x='1085.0' y='185.0' class='s b' text-anchor='middle'>ET-0101</text><rect x='1049' y='210' width='72' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_e0101
    & ""' stroke-width='2'/><circle cx='1112' cy='219' r='4' class='f""
    & _c_e0101
    & ""'/><text x='1056' y='223' class='s d'>BSW</text><text x='1056' y='237' class='l'>""
    & _t_e0101
VAR _s4 =
    ""<tspan class='s d'> %</tspan></text><rect x='955' y='268' width='40' height='8' fill='rgb(120,124,132)'/><rect x='943' y='275' width='64' height='6' fill='rgb(240,220,40)'/><rect x='925' y='280' width='100' height='34' rx='17' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><text x='975.0' y='295.0' class='s b' text-anchor='middle'>ET-0201</text><rect x='939' y='320' width='72' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_e0201
    & ""' stroke-width='2'/><circle cx='1002' cy='329' r='4' class='f""
    & _c_e0201
    & ""'/><text x='946' y='333' class='s d'>BSW</text><text x='946' y='347' class='l'>""
    & _t_e0201
    & ""<tspan class='s d'> %</tspan></text><rect x='1065' y='268' width='40' height='8' fill='rgb(120,124,132)'/><rect x='1053' y='275' width='64' height='6' fill='rgb(240,220,40)'/><rect x='1035' y='280' width='100' height='34' rx='17' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><text x='1085.0' y='295.0' class='s b' text-anchor='middle'>ET-0301</text><rect x='1049' y='320' width='72' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_e0301
    & ""' stroke-width='2'/><circle cx='1112' cy='329' r='4' class='f""
    & _c_e0301
    & ""'/><text x='1056' y='333' class='s d'>BSW</text><text x='1056' y='347' class='l'>""
    & _t_e0301
    & ""<tspan class='s d'> %</tspan></text><rect x='955' y='378' width='40' height='8' fill='rgb(120,124,132)'/><rect x='943' y='385' width='64' height='6' fill='rgb(240,220,40)'/><rect x='925' y='390' width='100' height='34' rx='17' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><text x='975.0' y='405.0' class='s b' text-anchor='middle'>ET-0401</text><rect x='939' y='430' width='72' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_e0401
    & ""' stroke-width='2'/><circle cx='1002' cy='439' r='4' class='f""
    & _c_e0401
    & ""'/><text x='946' y='443' class='s d'>BSW</text><text x='946' y='457' class='l'>""
    & _t_e0401
    & ""<tspan class='s d'> %</tspan></text><rect x='1065' y='378' width='40' height='8' fill='rgb(120,124,132)'/><rect x='1053' y='385' width='64' height='6' fill='rgb(240,220,40)'/><rect x='1035' y='390' width='100' height='34' rx='17' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><text x='1085.0' y='405.0' class='s b' text-anchor='middle'>ET-0501</text><rect x='1049' y='430' width='72' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_e0501
    & ""' stroke-width='2'/><circle cx='1112' cy='439' r='4' class='f""
    & _c_e0501
    & ""'/><text x='1056' y='443' class='s d'>BSW</text><text x='1056' y='457' class='l'>""
    & _t_e0501
    & ""<tspan class='s d'> %</tspan></text><text x='1210' y='112' class='h'>ALMACENAMIENTO 300-TK-0103/0203</text><text x='1210' y='150' class='s d'>Crudo tratado (BS&amp;W &lt; 0,5 %) precalienta el FWKO</text><text x='1210' y='166' class='s d'>por el serpentín antes de llegar a almacenamiento.</text><path d='M1160 300 L1190 300 L1190 235 L1530 235' class='pu'/><path d='M1160 300 L1190 300 L1190 235 L1530 235' class='pk'/><path d='M1160 300 L1190 300 L1190 235 L1530 235' class='fl'/><line x1='1175' y1='288' x2='1175' y2='300' class='pq'/><circle cx='1175' cy='278' r='10' class='f""
    & _c_ral
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M1171 273 L1180 278 L1171 283Z' fill='rgb(20,25,32)'/><text x='1175' y='264' class='s d' text-anchor='middle'>RD</text><text x='1175' y='317' class='s b t""
    & _c_ral
    & ""' text-anchor='middle'>""
    & _t_ral_r
    & ""</text><path d='M1255 235 L1255 267' class='pu'/><path d='M1255 235 L1255 267' class='pk'/><path d='M1255 561 L1255 595' class='pu'/><path d='M1255 561 L1255 595' class='pk'/><path d='M1210 277 Q1256.0 257 1302 277 L1302 477 L1210 477Z' fill='url(#gt)' stroke='rgb(120,134,152)' stroke-width='1.5'/><text x='1256.0' y='293' class='m b' text-anchor='middle'>TK-103</text><rect x='1206' y='487' width='100' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tk103
    & ""' stroke-width='2'/><circle cx='1297' cy='496' r='4' class='f""
    & _c_tk103
    & ""'/><text x='1213' y='500' class='s d'>BSW lab</text><text x='1213' y='514' class='l'>""
    & _t_tk103
    & ""<tspan class='s d'> %</tspan></text><rect x='1206' y='527' width='100' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tk103p
    & ""' stroke-width='2'/><circle cx='1297' cy='536' r='4' class='f""
    & _c_tk103p
VAR _s5 =
    ""'/><text x='1213' y='540' class='s d'>Puesta a punto</text><text x='1213' y='554' class='l'>""
    & _t_tk103p
    & ""<tspan class='s d'> h</tspan></text><path d='M1367 235 L1367 267' class='pu'/><path d='M1367 235 L1367 267' class='pk'/><path d='M1367 561 L1367 595' class='pu'/><path d='M1367 561 L1367 595' class='pk'/><path d='M1322 277 Q1368.0 257 1414 277 L1414 477 L1322 477Z' fill='url(#gt)' stroke='rgb(120,134,152)' stroke-width='1.5'/><text x='1368.0' y='293' class='m b' text-anchor='middle'>TK-203</text><rect x='1318' y='487' width='100' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tk203
    & ""' stroke-width='2'/><circle cx='1409' cy='496' r='4' class='f""
    & _c_tk203
    & ""'/><text x='1325' y='500' class='s d'>BSW lab</text><text x='1325' y='514' class='l'>""
    & _t_tk203
    & ""<tspan class='s d'> %</tspan></text><rect x='1318' y='527' width='100' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tk203p
    & ""' stroke-width='2'/><circle cx='1409' cy='536' r='4' class='f""
    & _c_tk203p
    & ""'/><text x='1325' y='540' class='s d'>Puesta a punto</text><text x='1325' y='554' class='l'>""
    & _t_tk203p
    & ""<tspan class='s d'> h</tspan></text><path d='M1479 235 L1479 267' class='pu'/><path d='M1479 235 L1479 267' class='pk'/><path d='M1479 561 L1479 595' class='pu'/><path d='M1479 561 L1479 595' class='pk'/><path d='M1434 277 Q1480.0 257 1526 277 L1526 477 L1434 477Z' fill='url(#gt)' stroke='rgb(120,134,152)' stroke-width='1.5'/><text x='1480.0' y='293' class='m b' text-anchor='middle'>TK-303</text><rect x='1430' y='487' width='100' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tk303
    & ""' stroke-width='2'/><circle cx='1521' cy='496' r='4' class='f""
    & _c_tk303
    & ""'/><text x='1437' y='500' class='s d'>BSW lab</text><text x='1437' y='514' class='l'>""
    & _t_tk303
    & ""<tspan class='s d'> %</tspan></text><rect x='1430' y='527' width='100' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tk303p
    & ""' stroke-width='2'/><circle cx='1521' cy='536' r='4' class='f""
    & _c_tk303p
    & ""'/><text x='1437' y='540' class='s d'>Puesta a punto</text><text x='1437' y='554' class='l'>""
    & _t_tk303p
    & ""<tspan class='s d'> h</tspan></text><path d='M1255 595 L1560 595' class='pu'/><path d='M1255 595 L1560 595' class='pk'/><path d='M1255 595 L1560 595' class='fl'/><path d='M1560 583 L1584 595 L1560 607Z' fill='rgb(10,10,12)' stroke='rgb(150,160,172)'/><text x='1580' y='625' class='h' text-anchor='end'>→ ESTACIÓN DE BOMBEO RUBIALES</text><rect x='1210' y='637' width='86' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tempc
    & ""' stroke-width='2'/><circle cx='1287' cy='646' r='4' class='f""
    & _c_tempc
    & ""'/><text x='1217' y='650' class='s d'>Temp. TK</text><text x='1217' y='664' class='l'>""
    & _t_temp
    & ""<tspan class='s d'> °F</tspan></text><rect x='1305' y='637' width='200' height='40' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_bswf
    & ""' stroke-width='2'/><circle cx='1496' cy='646' r='4' class='f""
    & _c_bswf
    & ""'/><text x='1312' y='650' class='s d'>BSW fiscalizado · meta ≤ ""
    & _t_meta
    & "" %</text><text x='1312' y='670' class='l'>""
    & _t_bswf
VAR _s6 =
    ""<tspan class='s d'> %</tspan></text><path d='M24 812 h26' class='pr'/><text x='58' y='816' class='s d'>Crudo BS&amp;W &gt; 80 % (manifold)</text><path d='M254 812 h26' class='pm'/><text x='288' y='816' class='s d'>Crudo en tratamiento</text><path d='M484 812 h26' class='pu'/><path d='M484 812 h26' class='pk'/><text x='518' y='816' class='s d'>Crudo tratado &lt; 0,5 %</text><rect x='820' y='700' width='520' height='186' rx='6' class='pn'/><text x='834' y='722' class='h'>PERFIL DE DESHIDRATACIÓN · BSW % (ESCALA LOG)</text><line x1='874' x2='1326' y1='860' y2='860' stroke='rgb(52,62,76)'/><text x='870' y='864.0' class='s d' text-anchor='end'>0,1</text><line x1='874' x2='1326' y1='821' y2='821' stroke='rgb(52,62,76)'/><text x='870' y='825.3333333333334' class='s d' text-anchor='end'>1</text><line x1='874' x2='1326' y1='783' y2='783' stroke='rgb(52,62,76)'/><text x='870' y='786.6666666666666' class='s d' text-anchor='end'>10</text><line x1='874' x2='1326' y1='744' y2='744' stroke='rgb(52,62,76)'/><text x='870' y='748.0' class='s d' text-anchor='end'>100</text><line x1='874' x2='1326' y1='833' y2='833' stroke='rgb(230,60,56)' stroke-dasharray='6 4'/><text x='1326' y='722' class='s talm' text-anchor='end'>- - meta 0,5 %</text><g transform='translate(898,860) scale(1,-1)'><rect x='0' y='0' width='53' height='""
    & FORMAT ( _n_ncorte, ""0"" )
    & ""' rx='3' fill='rgb(70,120,170)'/></g><text x='924.0' y='876' class='s d' text-anchor='middle'>Entrada</text><text x='924' y='854' class='m b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_ncorte, ""0"" )
    & "")'>""
    & _t_corte
    & ""</text><g transform='translate(986,860) scale(1,-1)'><rect x='0' y='0' width='53' height='""
    & FORMAT ( _n_nbfw, ""0"" )
    & ""' rx='3' class='f""
    & _c_bfw
    & ""'/></g><text x='1012.0' y='876' class='s d' text-anchor='middle'>Sal. FWKO</text><text x='1012' y='854' class='m b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nbfw, ""0"" )
    & "")'>""
    & _t_bfw
    & ""</text><g transform='translate(1074,860) scale(1,-1)'><rect x='0' y='0' width='53' height='""
    & FORMAT ( _n_nbtc, ""0"" )
    & ""' rx='3' class='f""
    & _c_btc
    & ""'/></g><text x='1100.0' y='876' class='s d' text-anchor='middle'>TK cabeza</text><text x='1100' y='854' class='m b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nbtc, ""0"" )
    & "")'>""
    & _t_btc
    & ""</text><g transform='translate(1162,860) scale(1,-1)'><rect x='0' y='0' width='53' height='""
    & FORMAT ( _n_nbtr, ""0"" )
    & ""' rx='3' class='f""
    & _c_btr
    & ""'/></g><text x='1188.0' y='876' class='s d' text-anchor='middle'>Tratadores</text><text x='1188' y='854' class='m b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nbtr, ""0"" )
    & "")'>""
    & _t_btr
    & ""</text><g transform='translate(1250,860) scale(1,-1)'><rect x='0' y='0' width='53' height='""
    & FORMAT ( _n_nbswf, ""0"" )
    & ""' rx='3' class='f""
    & _c_bswf
    & ""'/></g><text x='1276.0' y='876' class='s d' text-anchor='middle'>Fiscalizado</text><text x='1276' y='854' class='m b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nbswf, ""0"" )
    & "")'>""
    & _t_bswf
    & ""</text><rect x='1356' y='700' width='228' height='186' rx='6' class='pn'/><text x='1370' y='722' class='h'>RESUMEN DE ALARMAS</text><text x='1370' y='754' class='l b talm'>""
    & FORMAT ( _n_al_p, ""0"" )
VAR _s7 =
    ""</text><text x='1404' y='753' class='s d'>Bombas fuera de ±10 % (de 15)</text><text x='1370' y='788' class='l b talm'>""
    & FORMAT ( _n_al_s, ""0"" )
    & ""</text><text x='1404' y='787' class='s d'>Puntos con stock &lt; 5 d</text><text x='1370' y='822' class='l b talm'>""
    & FORMAT ( _n_al_b, ""0"" )
    & ""</text><text x='1404' y='821' class='s d'>Etapas con BSW alto</text><text x='1370' y='856' class='l b talm'>""
    & FORMAT ( _n_al_t, ""0"" )
    & ""</text><text x='1404' y='855' class='s d'>Tanques > meta BSW</text><circle cx='24' cy='880' r='6' class='fok'/><text x='36' y='884' class='s d'>En rango / objetivo ±10 %</text><circle cx='199' cy='880' r='6' class='fwarn'/><text x='211' y='884' class='s d'>Atención</text><circle cx='374' cy='880' r='6' class='falm'/><text x='386' y='884' class='s d'>Alarma</text><circle cx='549' cy='880' r='6' class='fnd'/><text x='561' y='884' class='s d'>Sin dato</text><text x='24' y='848' class='s d'>Ref. BSW por etapa (propuesta): FWKO ≤ 25 % · TK cabeza ≤ 8 % · tratadores ≤ 1,5 % · fiscal ≤ 0,5 % · t. residencia total ≈ 37 h</text><text x='24' y='864' class='s d'>Bomba: verde = ppm real dentro de ±10 % del objetivo · amarillo = 10–25 % · rojo intermitente = > 25 %</text></svg>""
VAR _svg = _s0 & _s1 & _s2 & _s3 & _s4 & _s5 & _s6 & _s7
RETURN
    ""data:image/svg+xml;utf8,"" & SUBSTITUTE ( SUBSTITUTE ( _svg, ""%"", ""%25"" ), ""#"", ""%23"" )");
Crear("Calidad_Agua", "SCADA Agua SVG", @"// SCADA Agua SVG · generado automáticamente. Data category = Image URL.
// Usa solo medidas y columnas que ya existen en Tablero_Diario_Rubiales.
VAR _aguafw = [Agua FWKO BWPD]
VAR _aguafl = [Agua a flotación BWPD]
VAR _ret_n = [N° retrolavados]
VAR _ret_rec = [Recuperación ΔP %]
VAR _dp_sp = [Setpoint retrolavado psi]
VAR _dp_a = [ΔP antes promedio psi]
VAR _dp_d = [ΔP después promedio psi]
VAR _ow_in = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""ENTRADA FWKO"" )
VAR _ow_fw = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""FWKO"" )
VAR _ow_sk = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""SKIM TANKS"" )
VAR _ow_tr = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""TRENES DE FLOTACIÓN"" )
VAR _ow_fi = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""FILTROS"" )
VAR _ow_pi = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""PISCINAS"" )
VAR _rem = [Remoción O/W %]
VAR _ri1_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 1 (RI)"" )
VAR _ri1_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 1 (RI)"" )
VAR _ro1_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 1 (RI)"" )
VAR _ro1_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 1 (RI)"" )
VAR _q1 = CALCULATE ( AVERAGEX ( VALUES ( Produccion_Agua[Fecha] ), CALCULATE ( SUM ( Produccion_Agua[Valor] ) ) ), Produccion_Agua[Corriente] = ""Agua FWKO 1"" )
VAR _ow1 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA AGUA FWKO 1"" } )
VAR _ri2_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 2 (RI)"" )
VAR _ri2_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 2 (RI)"" )
VAR _ro2_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 2 (RI)"" )
VAR _ro2_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 2 (RI)"" )
VAR _q2 = CALCULATE ( AVERAGEX ( VALUES ( Produccion_Agua[Fecha] ), CALCULATE ( SUM ( Produccion_Agua[Valor] ) ) ), Produccion_Agua[Corriente] = ""Agua FWKO 2"" )
VAR _ow2 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA AGUA FWKO 2"" } )
VAR _ri3_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 3 (RI)"" )
VAR _ri3_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 3 (RI)"" )
VAR _ro3_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 3 (RI)"" )
VAR _ro3_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 3 (RI)"" )
VAR _q3 = CALCULATE ( AVERAGEX ( VALUES ( Produccion_Agua[Fecha] ), CALCULATE ( SUM ( Produccion_Agua[Valor] ) ) ), Produccion_Agua[Corriente] = ""Agua FWKO 3"" )
VAR _ow3 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA AGUA FWKO 3"" } )
VAR _ri4_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 4 (RI)"" )
VAR _ri4_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 4 (RI)"" )
VAR _ro4_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 4 (RI)"" )
VAR _ro4_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 4 (RI)"" )
VAR _q4 = CALCULATE ( AVERAGEX ( VALUES ( Produccion_Agua[Fecha] ), CALCULATE ( SUM ( Produccion_Agua[Valor] ) ) ), Produccion_Agua[Corriente] = ""Agua FWKO 4"" )
VAR _ow4 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA AGUA FWKO 4"" } )
VAR _ri5_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 5 (RI)"" )
VAR _ri5_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 5 (RI)"" )
VAR _ro5_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 5 (RI)"" )
VAR _ro5_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 5 (RI)"" )
VAR _q5 = CALCULATE ( AVERAGEX ( VALUES ( Produccion_Agua[Fecha] ), CALCULATE ( SUM ( Produccion_Agua[Valor] ) ) ), Produccion_Agua[Corriente] = ""Agua FWKO 5"" )
VAR _ow5 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA AGUA FWKO 5"" } )
VAR _sk1 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SKIM 1"" } )
VAR _sk2 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SKIM 2"" } )
VAR _sk3 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SKIM 3"" } )
VAR _sk4 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SKIM 4"" } )
VAR _cl15_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 15 (CL)"" )
VAR _cl15_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 15 (CL)"" )
VAR _fl15_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 15 (FL)"" )
VAR _fl15_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 15 (FL)"" )
VAR _co15_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 15 (CO)"" )
VAR _co15_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 15 (CO)"" )
VAR _tr15 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 15"" } )
VAR _cl16_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 16 (CL)"" )
VAR _cl16_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 16 (CL)"" )
VAR _fl16_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 16 (FL)"" )
VAR _fl16_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 16 (FL)"" )
VAR _co16_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 16 (CO)"" )
VAR _co16_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 16 (CO)"" )
VAR _tr16 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 16"" } )
VAR _cl17_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 17 (CL)"" )
VAR _cl17_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 17 (CL)"" )
VAR _fl17_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 17 (FL)"" )
VAR _fl17_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 17 (FL)"" )
VAR _co17_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 17 (CO)"" )
VAR _co17_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 17 (CO)"" )
VAR _tr17 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 17"" } )
VAR _cl18_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 18 (CL)"" )
VAR _cl18_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 18 (CL)"" )
VAR _fl18_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 18 (FL)"" )
VAR _fl18_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 18 (FL)"" )
VAR _co18_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 18 (CO)"" )
VAR _co18_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 18 (CO)"" )
VAR _tr18 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 18"" } )
VAR _cl19_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 19 (CL)"" )
VAR _cl19_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 19 (CL)"" )
VAR _fl19_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 19 (FL)"" )
VAR _fl19_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 19 (FL)"" )
VAR _co19_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 19 (CO)"" )
VAR _co19_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 19 (CO)"" )
VAR _tr19 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 19"" } )
VAR _cl20_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 20 (CL)"" )
VAR _cl20_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 20 (CL)"" )
VAR _fl20_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 20 (FL)"" )
VAR _fl20_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 20 (FL)"" )
VAR _co20_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 20 (CO)"" )
VAR _co20_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 20 (CO)"" )
VAR _tr20 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 20"" } )
VAR _cl21_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 21 (CL)"" )
VAR _cl21_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 21 (CL)"" )
VAR _fl21_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 21 (FL)"" )
VAR _fl21_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 21 (FL)"" )
VAR _co21_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 21 (CO)"" )
VAR _co21_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 21 (CO)"" )
VAR _tr21 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 21"" } )
VAR _cl22_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 22 (CL)"" )
VAR _cl22_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 22 (CL)"" )
VAR _fl22_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 22 (FL)"" )
VAR _fl22_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 22 (FL)"" )
VAR _co22_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 22 (CO)"" )
VAR _co22_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 22 (CO)"" )
VAR _tr22 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 22"" } )
VAR _cl23_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 23 (CL)"" )
VAR _cl23_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 23 (CL)"" )
VAR _fl23_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 23 (FL)"" )
VAR _fl23_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 23 (FL)"" )
VAR _co23_r = CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 23 (CO)"" )
VAR _co23_o = CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 23 (CO)"" )
VAR _tr23 = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 23"" } )
VAR _nt14 = CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 14"", ""FILTRO B TREN 14"", ""FILTRO C TREN 14"" } )
VAR _rc14 = CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 14"" )
VAR _nt15 = CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 15"", ""FILTRO B TREN 15"", ""FILTRO C TREN 15"" } )
VAR _rc15 = CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 15"" )
VAR _nt16 = CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 16"", ""FILTRO B TREN 16"", ""FILTRO C TREN 16"" } )
VAR _rc16 = CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 16"" )
VAR _nt17 = CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 17"", ""FILTRO B TREN 17"", ""FILTRO C TREN 17"" } )
VAR _rc17 = CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 17"" )
VAR _nt18 = CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 18"", ""FILTRO B TREN 18"", ""FILTRO C TREN 18"" } )
VAR _rc18 = CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 18"" )
VAR _nt19 = CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 19"", ""FILTRO B TREN 19"", ""FILTRO C TREN 19"" } )
VAR _rc19 = CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 19"" )
VAR _nt20 = CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 20"", ""FILTRO B TREN 20"", ""FILTRO C TREN 20"" } )
VAR _rc20 = CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 20"" )
VAR _nt21 = CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 21"", ""FILTRO B TREN 21"", ""FILTRO C TREN 21"" } )
VAR _rc21 = CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 21"" )
VAR _p0ow = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0002"" } )
VAR _p0ss = CALCULATE ( [SST promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0002"" } )
VAR _p0ph = CALCULATE ( [pH promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0002"" } )
VAR _p1ow = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0004"" } )
VAR _p1ss = CALCULATE ( [SST promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0004"" } )
VAR _p1ph = CALCULATE ( [pH promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0004"" } )
VAR _p2ow = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0005"" } )
VAR _p2ss = CALCULATE ( [SST promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0005"" } )
VAR _p2nt = CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0005"" } )
VAR _dp_hi = 1.3 * [Setpoint retrolavado psi]
VAR _c_cl15 = IF ( ISBLANK ( _cl15_r ) || ISBLANK ( _cl15_o ) || _cl15_o = 0, ""nd"", VAR d = ABS ( _cl15_r - _cl15_o ) / _cl15_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl16 = IF ( ISBLANK ( _cl16_r ) || ISBLANK ( _cl16_o ) || _cl16_o = 0, ""nd"", VAR d = ABS ( _cl16_r - _cl16_o ) / _cl16_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl17 = IF ( ISBLANK ( _cl17_r ) || ISBLANK ( _cl17_o ) || _cl17_o = 0, ""nd"", VAR d = ABS ( _cl17_r - _cl17_o ) / _cl17_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl18 = IF ( ISBLANK ( _cl18_r ) || ISBLANK ( _cl18_o ) || _cl18_o = 0, ""nd"", VAR d = ABS ( _cl18_r - _cl18_o ) / _cl18_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl19 = IF ( ISBLANK ( _cl19_r ) || ISBLANK ( _cl19_o ) || _cl19_o = 0, ""nd"", VAR d = ABS ( _cl19_r - _cl19_o ) / _cl19_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl20 = IF ( ISBLANK ( _cl20_r ) || ISBLANK ( _cl20_o ) || _cl20_o = 0, ""nd"", VAR d = ABS ( _cl20_r - _cl20_o ) / _cl20_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl21 = IF ( ISBLANK ( _cl21_r ) || ISBLANK ( _cl21_o ) || _cl21_o = 0, ""nd"", VAR d = ABS ( _cl21_r - _cl21_o ) / _cl21_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl22 = IF ( ISBLANK ( _cl22_r ) || ISBLANK ( _cl22_o ) || _cl22_o = 0, ""nd"", VAR d = ABS ( _cl22_r - _cl22_o ) / _cl22_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl23 = IF ( ISBLANK ( _cl23_r ) || ISBLANK ( _cl23_o ) || _cl23_o = 0, ""nd"", VAR d = ABS ( _cl23_r - _cl23_o ) / _cl23_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co15 = IF ( ISBLANK ( _co15_r ) || ISBLANK ( _co15_o ) || _co15_o = 0, ""nd"", VAR d = ABS ( _co15_r - _co15_o ) / _co15_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co16 = IF ( ISBLANK ( _co16_r ) || ISBLANK ( _co16_o ) || _co16_o = 0, ""nd"", VAR d = ABS ( _co16_r - _co16_o ) / _co16_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co17 = IF ( ISBLANK ( _co17_r ) || ISBLANK ( _co17_o ) || _co17_o = 0, ""nd"", VAR d = ABS ( _co17_r - _co17_o ) / _co17_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co18 = IF ( ISBLANK ( _co18_r ) || ISBLANK ( _co18_o ) || _co18_o = 0, ""nd"", VAR d = ABS ( _co18_r - _co18_o ) / _co18_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co19 = IF ( ISBLANK ( _co19_r ) || ISBLANK ( _co19_o ) || _co19_o = 0, ""nd"", VAR d = ABS ( _co19_r - _co19_o ) / _co19_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co20 = IF ( ISBLANK ( _co20_r ) || ISBLANK ( _co20_o ) || _co20_o = 0, ""nd"", VAR d = ABS ( _co20_r - _co20_o ) / _co20_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co21 = IF ( ISBLANK ( _co21_r ) || ISBLANK ( _co21_o ) || _co21_o = 0, ""nd"", VAR d = ABS ( _co21_r - _co21_o ) / _co21_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co22 = IF ( ISBLANK ( _co22_r ) || ISBLANK ( _co22_o ) || _co22_o = 0, ""nd"", VAR d = ABS ( _co22_r - _co22_o ) / _co22_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co23 = IF ( ISBLANK ( _co23_r ) || ISBLANK ( _co23_o ) || _co23_o = 0, ""nd"", VAR d = ABS ( _co23_r - _co23_o ) / _co23_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_dp_a_c = IF ( ISBLANK ( _dp_a ) || ISBLANK ( _dp_hi ), ""nd"", IF ( _dp_a <= 0.85 * _dp_hi, ""ok"", IF ( _dp_a <= _dp_hi, ""warn"", ""alm"" ) ) )
VAR _c_dp_d = IF ( ISBLANK ( _dp_d ) || ISBLANK ( 6 ), ""nd"", IF ( _dp_d <= 0.85 * 6, ""ok"", IF ( _dp_d <= 6, ""warn"", ""alm"" ) ) )
VAR _c_fl15 = IF ( ISBLANK ( _fl15_r ) || ISBLANK ( _fl15_o ) || _fl15_o = 0, ""nd"", VAR d = ABS ( _fl15_r - _fl15_o ) / _fl15_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl16 = IF ( ISBLANK ( _fl16_r ) || ISBLANK ( _fl16_o ) || _fl16_o = 0, ""nd"", VAR d = ABS ( _fl16_r - _fl16_o ) / _fl16_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl17 = IF ( ISBLANK ( _fl17_r ) || ISBLANK ( _fl17_o ) || _fl17_o = 0, ""nd"", VAR d = ABS ( _fl17_r - _fl17_o ) / _fl17_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl18 = IF ( ISBLANK ( _fl18_r ) || ISBLANK ( _fl18_o ) || _fl18_o = 0, ""nd"", VAR d = ABS ( _fl18_r - _fl18_o ) / _fl18_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl19 = IF ( ISBLANK ( _fl19_r ) || ISBLANK ( _fl19_o ) || _fl19_o = 0, ""nd"", VAR d = ABS ( _fl19_r - _fl19_o ) / _fl19_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl20 = IF ( ISBLANK ( _fl20_r ) || ISBLANK ( _fl20_o ) || _fl20_o = 0, ""nd"", VAR d = ABS ( _fl20_r - _fl20_o ) / _fl20_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl21 = IF ( ISBLANK ( _fl21_r ) || ISBLANK ( _fl21_o ) || _fl21_o = 0, ""nd"", VAR d = ABS ( _fl21_r - _fl21_o ) / _fl21_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl22 = IF ( ISBLANK ( _fl22_r ) || ISBLANK ( _fl22_o ) || _fl22_o = 0, ""nd"", VAR d = ABS ( _fl22_r - _fl22_o ) / _fl22_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl23 = IF ( ISBLANK ( _fl23_r ) || ISBLANK ( _fl23_o ) || _fl23_o = 0, ""nd"", VAR d = ABS ( _fl23_r - _fl23_o ) / _fl23_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_nt14 = IF ( ISBLANK ( _nt14 ) || ISBLANK ( 25 ), ""nd"", IF ( _nt14 <= 0.85 * 25, ""ok"", IF ( _nt14 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_nt15 = IF ( ISBLANK ( _nt15 ) || ISBLANK ( 25 ), ""nd"", IF ( _nt15 <= 0.85 * 25, ""ok"", IF ( _nt15 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_nt16 = IF ( ISBLANK ( _nt16 ) || ISBLANK ( 25 ), ""nd"", IF ( _nt16 <= 0.85 * 25, ""ok"", IF ( _nt16 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_nt17 = IF ( ISBLANK ( _nt17 ) || ISBLANK ( 25 ), ""nd"", IF ( _nt17 <= 0.85 * 25, ""ok"", IF ( _nt17 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_nt18 = IF ( ISBLANK ( _nt18 ) || ISBLANK ( 25 ), ""nd"", IF ( _nt18 <= 0.85 * 25, ""ok"", IF ( _nt18 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_nt19 = IF ( ISBLANK ( _nt19 ) || ISBLANK ( 25 ), ""nd"", IF ( _nt19 <= 0.85 * 25, ""ok"", IF ( _nt19 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_nt20 = IF ( ISBLANK ( _nt20 ) || ISBLANK ( 25 ), ""nd"", IF ( _nt20 <= 0.85 * 25, ""ok"", IF ( _nt20 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_nt21 = IF ( ISBLANK ( _nt21 ) || ISBLANK ( 25 ), ""nd"", IF ( _nt21 <= 0.85 * 25, ""ok"", IF ( _nt21 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_ow1 = IF ( ISBLANK ( _ow1 ) || ISBLANK ( 400 ), ""nd"", IF ( _ow1 <= 0.85 * 400, ""ok"", IF ( _ow1 <= 400, ""warn"", ""alm"" ) ) )
VAR _c_ow2 = IF ( ISBLANK ( _ow2 ) || ISBLANK ( 400 ), ""nd"", IF ( _ow2 <= 0.85 * 400, ""ok"", IF ( _ow2 <= 400, ""warn"", ""alm"" ) ) )
VAR _c_ow3 = IF ( ISBLANK ( _ow3 ) || ISBLANK ( 400 ), ""nd"", IF ( _ow3 <= 0.85 * 400, ""ok"", IF ( _ow3 <= 400, ""warn"", ""alm"" ) ) )
VAR _c_ow4 = IF ( ISBLANK ( _ow4 ) || ISBLANK ( 400 ), ""nd"", IF ( _ow4 <= 0.85 * 400, ""ok"", IF ( _ow4 <= 400, ""warn"", ""alm"" ) ) )
VAR _c_ow5 = IF ( ISBLANK ( _ow5 ) || ISBLANK ( 400 ), ""nd"", IF ( _ow5 <= 0.85 * 400, ""ok"", IF ( _ow5 <= 400, ""warn"", ""alm"" ) ) )
VAR _c_p0ow = IF ( ISBLANK ( _p0ow ) || ISBLANK ( 1 ), ""nd"", IF ( _p0ow <= 0.85 * 1, ""ok"", IF ( _p0ow <= 1, ""warn"", ""alm"" ) ) )
VAR _c_p0ph = IF ( ISBLANK ( _p0ph ), ""nd"", IF ( _p0ph >= 6 && _p0ph <= 9, ""ok"", ""alm"" ) )
VAR _c_p0ss = IF ( ISBLANK ( _p0ss ) || ISBLANK ( 5 ), ""nd"", IF ( _p0ss <= 0.85 * 5, ""ok"", IF ( _p0ss <= 5, ""warn"", ""alm"" ) ) )
VAR _c_p1ow = IF ( ISBLANK ( _p1ow ) || ISBLANK ( 1 ), ""nd"", IF ( _p1ow <= 0.85 * 1, ""ok"", IF ( _p1ow <= 1, ""warn"", ""alm"" ) ) )
VAR _c_p1ph = IF ( ISBLANK ( _p1ph ), ""nd"", IF ( _p1ph >= 6 && _p1ph <= 9, ""ok"", ""alm"" ) )
VAR _c_p1ss = IF ( ISBLANK ( _p1ss ) || ISBLANK ( 5 ), ""nd"", IF ( _p1ss <= 0.85 * 5, ""ok"", IF ( _p1ss <= 5, ""warn"", ""alm"" ) ) )
VAR _c_p2nt = IF ( ISBLANK ( _p2nt ) || ISBLANK ( 50 ), ""nd"", IF ( _p2nt <= 0.85 * 50, ""ok"", IF ( _p2nt <= 50, ""warn"", ""alm"" ) ) )
VAR _c_p2ow = IF ( ISBLANK ( _p2ow ) || ISBLANK ( 5 ), ""nd"", IF ( _p2ow <= 0.85 * 5, ""ok"", IF ( _p2ow <= 5, ""warn"", ""alm"" ) ) )
VAR _c_p2ss = IF ( ISBLANK ( _p2ss ) || ISBLANK ( 15 ), ""nd"", IF ( _p2ss <= 0.85 * 15, ""ok"", IF ( _p2ss <= 15, ""warn"", ""alm"" ) ) )
VAR _c_rc14 = IF ( ISBLANK ( _rc14 ), ""nd"", IF ( _rc14 >= 0.85, ""ok"", IF ( _rc14 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rc15 = IF ( ISBLANK ( _rc15 ), ""nd"", IF ( _rc15 >= 0.85, ""ok"", IF ( _rc15 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rc16 = IF ( ISBLANK ( _rc16 ), ""nd"", IF ( _rc16 >= 0.85, ""ok"", IF ( _rc16 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rc17 = IF ( ISBLANK ( _rc17 ), ""nd"", IF ( _rc17 >= 0.85, ""ok"", IF ( _rc17 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rc18 = IF ( ISBLANK ( _rc18 ), ""nd"", IF ( _rc18 >= 0.85, ""ok"", IF ( _rc18 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rc19 = IF ( ISBLANK ( _rc19 ), ""nd"", IF ( _rc19 >= 0.85, ""ok"", IF ( _rc19 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rc20 = IF ( ISBLANK ( _rc20 ), ""nd"", IF ( _rc20 >= 0.85, ""ok"", IF ( _rc20 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rc21 = IF ( ISBLANK ( _rc21 ), ""nd"", IF ( _rc21 >= 0.85, ""ok"", IF ( _rc21 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rem = IF ( ISBLANK ( _rem ), ""nd"", IF ( _rem >= 0.98, ""ok"", IF ( _rem >= 0.95, ""warn"", ""alm"" ) ) )
VAR _c_ret_rec = IF ( ISBLANK ( _ret_rec ), ""nd"", IF ( _ret_rec >= 0.85, ""ok"", IF ( _ret_rec >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_ri1 = IF ( ISBLANK ( _ri1_r ) || ISBLANK ( _ri1_o ) || _ri1_o = 0, ""nd"", VAR d = ABS ( _ri1_r - _ri1_o ) / _ri1_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ri2 = IF ( ISBLANK ( _ri2_r ) || ISBLANK ( _ri2_o ) || _ri2_o = 0, ""nd"", VAR d = ABS ( _ri2_r - _ri2_o ) / _ri2_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ri3 = IF ( ISBLANK ( _ri3_r ) || ISBLANK ( _ri3_o ) || _ri3_o = 0, ""nd"", VAR d = ABS ( _ri3_r - _ri3_o ) / _ri3_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ri4 = IF ( ISBLANK ( _ri4_r ) || ISBLANK ( _ri4_o ) || _ri4_o = 0, ""nd"", VAR d = ABS ( _ri4_r - _ri4_o ) / _ri4_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ri5 = IF ( ISBLANK ( _ri5_r ) || ISBLANK ( _ri5_o ) || _ri5_o = 0, ""nd"", VAR d = ABS ( _ri5_r - _ri5_o ) / _ri5_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ro1 = IF ( ISBLANK ( _ro1_r ) || ISBLANK ( _ro1_o ) || _ro1_o = 0, ""nd"", VAR d = ABS ( _ro1_r - _ro1_o ) / _ro1_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ro2 = IF ( ISBLANK ( _ro2_r ) || ISBLANK ( _ro2_o ) || _ro2_o = 0, ""nd"", VAR d = ABS ( _ro2_r - _ro2_o ) / _ro2_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ro3 = IF ( ISBLANK ( _ro3_r ) || ISBLANK ( _ro3_o ) || _ro3_o = 0, ""nd"", VAR d = ABS ( _ro3_r - _ro3_o ) / _ro3_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ro4 = IF ( ISBLANK ( _ro4_r ) || ISBLANK ( _ro4_o ) || _ro4_o = 0, ""nd"", VAR d = ABS ( _ro4_r - _ro4_o ) / _ro4_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ro5 = IF ( ISBLANK ( _ro5_r ) || ISBLANK ( _ro5_o ) || _ro5_o = 0, ""nd"", VAR d = ABS ( _ro5_r - _ro5_o ) / _ro5_o RETURN IF ( d <= 0.10, ""ok"", IF ( d <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_sk1 = IF ( ISBLANK ( _sk1 ) || ISBLANK ( 150 ), ""nd"", IF ( _sk1 <= 0.85 * 150, ""ok"", IF ( _sk1 <= 150, ""warn"", ""alm"" ) ) )
VAR _c_sk2 = IF ( ISBLANK ( _sk2 ) || ISBLANK ( 150 ), ""nd"", IF ( _sk2 <= 0.85 * 150, ""ok"", IF ( _sk2 <= 150, ""warn"", ""alm"" ) ) )
VAR _c_sk3 = IF ( ISBLANK ( _sk3 ) || ISBLANK ( 150 ), ""nd"", IF ( _sk3 <= 0.85 * 150, ""ok"", IF ( _sk3 <= 150, ""warn"", ""alm"" ) ) )
VAR _c_sk4 = IF ( ISBLANK ( _sk4 ) || ISBLANK ( 150 ), ""nd"", IF ( _sk4 <= 0.85 * 150, ""ok"", IF ( _sk4 <= 150, ""warn"", ""alm"" ) ) )
VAR _c_tr15 = IF ( ISBLANK ( _tr15 ) || ISBLANK ( 30 ), ""nd"", IF ( _tr15 <= 0.85 * 30, ""ok"", IF ( _tr15 <= 30, ""warn"", ""alm"" ) ) )
VAR _c_tr16 = IF ( ISBLANK ( _tr16 ) || ISBLANK ( 30 ), ""nd"", IF ( _tr16 <= 0.85 * 30, ""ok"", IF ( _tr16 <= 30, ""warn"", ""alm"" ) ) )
VAR _c_tr17 = IF ( ISBLANK ( _tr17 ) || ISBLANK ( 30 ), ""nd"", IF ( _tr17 <= 0.85 * 30, ""ok"", IF ( _tr17 <= 30, ""warn"", ""alm"" ) ) )
VAR _c_tr18 = IF ( ISBLANK ( _tr18 ) || ISBLANK ( 30 ), ""nd"", IF ( _tr18 <= 0.85 * 30, ""ok"", IF ( _tr18 <= 30, ""warn"", ""alm"" ) ) )
VAR _c_tr19 = IF ( ISBLANK ( _tr19 ) || ISBLANK ( 30 ), ""nd"", IF ( _tr19 <= 0.85 * 30, ""ok"", IF ( _tr19 <= 30, ""warn"", ""alm"" ) ) )
VAR _c_tr20 = IF ( ISBLANK ( _tr20 ) || ISBLANK ( 30 ), ""nd"", IF ( _tr20 <= 0.85 * 30, ""ok"", IF ( _tr20 <= 30, ""warn"", ""alm"" ) ) )
VAR _c_tr21 = IF ( ISBLANK ( _tr21 ) || ISBLANK ( 30 ), ""nd"", IF ( _tr21 <= 0.85 * 30, ""ok"", IF ( _tr21 <= 30, ""warn"", ""alm"" ) ) )
VAR _c_tr22 = IF ( ISBLANK ( _tr22 ) || ISBLANK ( 30 ), ""nd"", IF ( _tr22 <= 0.85 * 30, ""ok"", IF ( _tr22 <= 30, ""warn"", ""alm"" ) ) )
VAR _c_tr23 = IF ( ISBLANK ( _tr23 ) || ISBLANK ( 30 ), ""nd"", IF ( _tr23 <= 0.85 * 30, ""ok"", IF ( _tr23 <= 30, ""warn"", ""alm"" ) ) )
VAR _n_now_in = IF ( ISBLANK ( _ow_in ) || _ow_in <= 0, 0, ROUND ( 110 * ( LOG10 ( MAX ( MIN ( _ow_in, 10000 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 10000 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_now_fw = IF ( ISBLANK ( _ow_fw ) || _ow_fw <= 0, 0, ROUND ( 110 * ( LOG10 ( MAX ( MIN ( _ow_fw, 10000 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 10000 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_now_sk = IF ( ISBLANK ( _ow_sk ) || _ow_sk <= 0, 0, ROUND ( 110 * ( LOG10 ( MAX ( MIN ( _ow_sk, 10000 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 10000 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_now_tr = IF ( ISBLANK ( _ow_tr ) || _ow_tr <= 0, 0, ROUND ( 110 * ( LOG10 ( MAX ( MIN ( _ow_tr, 10000 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 10000 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_now_fi = IF ( ISBLANK ( _ow_fi ) || _ow_fi <= 0, 0, ROUND ( 110 * ( LOG10 ( MAX ( MIN ( _ow_fi, 10000 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 10000 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_now_pi = IF ( ISBLANK ( _ow_pi ) || _ow_pi <= 0, 0, ROUND ( 110 * ( LOG10 ( MAX ( MIN ( _ow_pi, 10000 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 10000 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_bda = IF ( ISBLANK ( _dp_a ) || _dp_a <= 0, 0, ROUND ( 280 * ( LOG10 ( MAX ( MIN ( _dp_a, 20 ), 1 ) ) - LOG10 ( 1 ) ) / ( LOG10 ( 20 ) - LOG10 ( 1 ) ), 0 ) )
VAR _n_bdd = IF ( ISBLANK ( _dp_d ) || _dp_d <= 0, 0, ROUND ( 280 * ( LOG10 ( MAX ( MIN ( _dp_d, 20 ), 1 ) ) - LOG10 ( 1 ) ) / ( LOG10 ( 20 ) - LOG10 ( 1 ) ), 0 ) )
VAR _n_al_p = IF ( _c_ri1 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ro1 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ri2 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ro2 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ri3 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ro3 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ri4 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ro4 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ri5 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ro5 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_cl15 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_fl15 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_co15 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_cl16 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_fl16 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_co16 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_cl17 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_fl17 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_co17 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_cl18 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_fl18 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_co18 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_cl19 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_fl19 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_co19 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_cl20 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_fl20 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_co20 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_cl21 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_fl21 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_co21 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_cl22 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_fl22 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_co22 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_cl23 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_fl23 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_co23 IN { ""warn"", ""alm"" }, 1, 0 )
VAR _n_al_q = IF ( _c_ow1 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ow2 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ow3 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ow4 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ow5 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sk1 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sk2 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sk3 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sk4 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_tr15 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_tr16 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_tr17 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_tr18 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_tr19 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_tr20 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_tr21 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_tr22 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_tr23 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_nt14 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rc14 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_nt15 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rc15 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_nt16 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rc16 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_nt17 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rc17 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_nt18 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rc18 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_nt19 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rc19 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_nt20 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rc20 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_nt21 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rc21 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_p0ow IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_p0ss IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_p0ph IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_p1ow IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_p1ss IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_p1ph IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_p2ow IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_p2ss IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_p2nt IN { ""warn"", ""alm"" }, 1, 0 )
VAR _t_aguafw = IF ( ISBLANK ( _aguafw ), ""—"", FORMAT ( _aguafw, ""#,0"" ) )
VAR _t_aguafl = IF ( ISBLANK ( _aguafl ), ""—"", FORMAT ( _aguafl, ""#,0"" ) )
VAR _t_rem = IF ( ISBLANK ( _rem ), ""—"", FORMAT ( _rem, ""0.0 %"" ) )
VAR _t_ret_n = IF ( ISBLANK ( _ret_n ), ""—"", FORMAT ( _ret_n, ""0"" ) )
VAR _t_ret_rec = IF ( ISBLANK ( _ret_rec ), ""—"", FORMAT ( _ret_rec, ""0 %"" ) )
VAR _t_ri1_r = IF ( ISBLANK ( _ri1_r ), ""—"", FORMAT ( _ri1_r, ""0.00"" ) )
VAR _t_q1 = IF ( ISBLANK ( _q1 ), ""—"", FORMAT ( _q1, ""#,0"" ) )
VAR _t_ro1_r = IF ( ISBLANK ( _ro1_r ), ""—"", FORMAT ( _ro1_r, ""0.00"" ) )
VAR _t_ow1 = IF ( ISBLANK ( _ow1 ), ""—"", FORMAT ( _ow1, ""#,0"" ) )
VAR _t_ri2_r = IF ( ISBLANK ( _ri2_r ), ""—"", FORMAT ( _ri2_r, ""0.00"" ) )
VAR _t_q2 = IF ( ISBLANK ( _q2 ), ""—"", FORMAT ( _q2, ""#,0"" ) )
VAR _t_ro2_r = IF ( ISBLANK ( _ro2_r ), ""—"", FORMAT ( _ro2_r, ""0.00"" ) )
VAR _t_ow2 = IF ( ISBLANK ( _ow2 ), ""—"", FORMAT ( _ow2, ""#,0"" ) )
VAR _t_ri3_r = IF ( ISBLANK ( _ri3_r ), ""—"", FORMAT ( _ri3_r, ""0.00"" ) )
VAR _t_q3 = IF ( ISBLANK ( _q3 ), ""—"", FORMAT ( _q3, ""#,0"" ) )
VAR _t_ro3_r = IF ( ISBLANK ( _ro3_r ), ""—"", FORMAT ( _ro3_r, ""0.00"" ) )
VAR _t_ow3 = IF ( ISBLANK ( _ow3 ), ""—"", FORMAT ( _ow3, ""#,0"" ) )
VAR _t_ri4_r = IF ( ISBLANK ( _ri4_r ), ""—"", FORMAT ( _ri4_r, ""0.00"" ) )
VAR _t_q4 = IF ( ISBLANK ( _q4 ), ""—"", FORMAT ( _q4, ""#,0"" ) )
VAR _t_ro4_r = IF ( ISBLANK ( _ro4_r ), ""—"", FORMAT ( _ro4_r, ""0.00"" ) )
VAR _t_ow4 = IF ( ISBLANK ( _ow4 ), ""—"", FORMAT ( _ow4, ""#,0"" ) )
VAR _t_ri5_r = IF ( ISBLANK ( _ri5_r ), ""—"", FORMAT ( _ri5_r, ""0.00"" ) )
VAR _t_q5 = IF ( ISBLANK ( _q5 ), ""—"", FORMAT ( _q5, ""#,0"" ) )
VAR _t_ro5_r = IF ( ISBLANK ( _ro5_r ), ""—"", FORMAT ( _ro5_r, ""0.00"" ) )
VAR _t_ow5 = IF ( ISBLANK ( _ow5 ), ""—"", FORMAT ( _ow5, ""#,0"" ) )
VAR _t_sk1 = IF ( ISBLANK ( _sk1 ), ""—"", FORMAT ( _sk1, ""#,0"" ) )
VAR _t_sk2 = IF ( ISBLANK ( _sk2 ), ""—"", FORMAT ( _sk2, ""#,0"" ) )
VAR _t_sk3 = IF ( ISBLANK ( _sk3 ), ""—"", FORMAT ( _sk3, ""#,0"" ) )
VAR _t_sk4 = IF ( ISBLANK ( _sk4 ), ""—"", FORMAT ( _sk4, ""#,0"" ) )
VAR _t_tr15 = IF ( ISBLANK ( _tr15 ), ""—"", FORMAT ( _tr15, ""0.0"" ) )
VAR _t_tr16 = IF ( ISBLANK ( _tr16 ), ""—"", FORMAT ( _tr16, ""0.0"" ) )
VAR _t_tr17 = IF ( ISBLANK ( _tr17 ), ""—"", FORMAT ( _tr17, ""0.0"" ) )
VAR _t_tr18 = IF ( ISBLANK ( _tr18 ), ""—"", FORMAT ( _tr18, ""0.0"" ) )
VAR _t_tr19 = IF ( ISBLANK ( _tr19 ), ""—"", FORMAT ( _tr19, ""0.0"" ) )
VAR _t_tr20 = IF ( ISBLANK ( _tr20 ), ""—"", FORMAT ( _tr20, ""0.0"" ) )
VAR _t_tr21 = IF ( ISBLANK ( _tr21 ), ""—"", FORMAT ( _tr21, ""0.0"" ) )
VAR _t_tr22 = IF ( ISBLANK ( _tr22 ), ""—"", FORMAT ( _tr22, ""0.0"" ) )
VAR _t_tr23 = IF ( ISBLANK ( _tr23 ), ""—"", FORMAT ( _tr23, ""0.0"" ) )
VAR _t_nt14 = IF ( ISBLANK ( _nt14 ), ""—"", FORMAT ( _nt14, ""0.0"" ) )
VAR _t_rc14 = IF ( ISBLANK ( _rc14 ), ""—"", FORMAT ( _rc14, ""0 %"" ) )
VAR _t_nt15 = IF ( ISBLANK ( _nt15 ), ""—"", FORMAT ( _nt15, ""0.0"" ) )
VAR _t_rc15 = IF ( ISBLANK ( _rc15 ), ""—"", FORMAT ( _rc15, ""0 %"" ) )
VAR _t_nt16 = IF ( ISBLANK ( _nt16 ), ""—"", FORMAT ( _nt16, ""0.0"" ) )
VAR _t_rc16 = IF ( ISBLANK ( _rc16 ), ""—"", FORMAT ( _rc16, ""0 %"" ) )
VAR _t_nt17 = IF ( ISBLANK ( _nt17 ), ""—"", FORMAT ( _nt17, ""0.0"" ) )
VAR _t_rc17 = IF ( ISBLANK ( _rc17 ), ""—"", FORMAT ( _rc17, ""0 %"" ) )
VAR _t_nt18 = IF ( ISBLANK ( _nt18 ), ""—"", FORMAT ( _nt18, ""0.0"" ) )
VAR _t_rc18 = IF ( ISBLANK ( _rc18 ), ""—"", FORMAT ( _rc18, ""0 %"" ) )
VAR _t_nt19 = IF ( ISBLANK ( _nt19 ), ""—"", FORMAT ( _nt19, ""0.0"" ) )
VAR _t_rc19 = IF ( ISBLANK ( _rc19 ), ""—"", FORMAT ( _rc19, ""0 %"" ) )
VAR _t_nt20 = IF ( ISBLANK ( _nt20 ), ""—"", FORMAT ( _nt20, ""0.0"" ) )
VAR _t_rc20 = IF ( ISBLANK ( _rc20 ), ""—"", FORMAT ( _rc20, ""0 %"" ) )
VAR _t_nt21 = IF ( ISBLANK ( _nt21 ), ""—"", FORMAT ( _nt21, ""0.0"" ) )
VAR _t_rc21 = IF ( ISBLANK ( _rc21 ), ""—"", FORMAT ( _rc21, ""0 %"" ) )
VAR _t_p0ow = IF ( ISBLANK ( _p0ow ), ""—"", FORMAT ( _p0ow, ""0.0"" ) )
VAR _t_p0ss = IF ( ISBLANK ( _p0ss ), ""—"", FORMAT ( _p0ss, ""0.0"" ) )
VAR _t_p0ph = IF ( ISBLANK ( _p0ph ), ""—"", FORMAT ( _p0ph, ""0.0"" ) )
VAR _t_p1ow = IF ( ISBLANK ( _p1ow ), ""—"", FORMAT ( _p1ow, ""0.0"" ) )
VAR _t_p1ss = IF ( ISBLANK ( _p1ss ), ""—"", FORMAT ( _p1ss, ""0.0"" ) )
VAR _t_p1ph = IF ( ISBLANK ( _p1ph ), ""—"", FORMAT ( _p1ph, ""0.0"" ) )
VAR _t_p2ow = IF ( ISBLANK ( _p2ow ), ""—"", FORMAT ( _p2ow, ""0.0"" ) )
VAR _t_p2ss = IF ( ISBLANK ( _p2ss ), ""—"", FORMAT ( _p2ss, ""0.0"" ) )
VAR _t_p2nt = IF ( ISBLANK ( _p2nt ), ""—"", FORMAT ( _p2nt, ""0.0"" ) )
VAR _t_ow_in = IF ( ISBLANK ( _ow_in ), ""—"", FORMAT ( _ow_in, ""#,0"" ) )
VAR _t_ow_fw = IF ( ISBLANK ( _ow_fw ), ""—"", FORMAT ( _ow_fw, ""#,0"" ) )
VAR _t_ow_sk = IF ( ISBLANK ( _ow_sk ), ""—"", FORMAT ( _ow_sk, ""#,0"" ) )
VAR _t_ow_tr = IF ( ISBLANK ( _ow_tr ), ""—"", FORMAT ( _ow_tr, ""0.0"" ) )
VAR _t_ow_fi = IF ( ISBLANK ( _ow_fi ), ""—"", FORMAT ( _ow_fi, ""0.0"" ) )
VAR _t_ow_pi = IF ( ISBLANK ( _ow_pi ), ""—"", FORMAT ( _ow_pi, ""0.0"" ) )
VAR _t_dp_a = IF ( ISBLANK ( _dp_a ), ""—"", FORMAT ( _dp_a, ""0.0"" ) )
VAR _t_dp_d = IF ( ISBLANK ( _dp_d ), ""—"", FORMAT ( _dp_d, ""0.0"" ) )
VAR _t_dp_sp = IF ( ISBLANK ( _dp_sp ), ""—"", FORMAT ( _dp_sp, ""0"" ) )
VAR _s0 =
    ""<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 1600 900' width='1600' height='900'><style>text{font-family:Segoe UI,Arial,sans-serif;fill:rgb(222,228,236)}.d{fill:rgb(138,150,166)}.s{font-size:11px}.m{font-size:13px}.b{font-weight:600}.l{font-size:16px;font-weight:600}.xl{font-size:24px;font-weight:700}.h{font-size:12px;font-weight:600;letter-spacing:1.5px;fill:rgb(138,150,166)}.eq{fill:rgb(36,44,56);stroke:rgb(120,134,152);stroke-width:1.5}.pn{fill:rgb(28,34,43);stroke:rgb(52,62,76);stroke-width:1}.po{stroke:rgb(170,105,40);stroke-width:6;fill:none}.pw{stroke:rgb(40,122,192);stroke-width:6;fill:none}.pr{stroke:rgb(222,52,52);stroke-width:6;fill:none}.pm{stroke:rgb(150,32,66);stroke-width:6;fill:none}.pk{stroke:rgb(10,10,12);stroke-width:5;fill:none}.pu{stroke:rgb(150,160,172);stroke-width:9;fill:none}.pg{stroke:rgb(150,165,180);stroke-width:6;fill:none}.pq{stroke:rgb(120,134,152);stroke-width:1.5;fill:none;stroke-dasharray:3 3}.fl{stroke:rgb(255,255,255);stroke-opacity:.45;stroke-width:2;fill:none;stroke-dasharray:5 11;animation:f 1.1s linear infinite}@keyframes f{to{stroke-dashoffset:-16}}@keyframes k{50%{opacity:.2}}.fok{fill:rgb(46,164,94)}.fwarn{fill:rgb(242,182,46)}.falm{fill:rgb(230,60,56);animation:k 1s steps(1) infinite}.fnd{fill:rgb(96,106,120)}.sok{stroke:rgb(46,164,94)}.swarn{stroke:rgb(242,182,46)}.salm{stroke:rgb(230,60,56);animation:k 1s steps(1) infinite}.snd{stroke:rgb(96,106,120)}.tok{fill:rgb(98,206,140)}.twarn{fill:rgb(250,200,80)}.talm{fill:rgb(255,110,100)}.tnd{fill:rgb(138,150,166)}</style><defs><linearGradient id='go' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(150,96,42)'/><stop offset='.62' stop-color='rgb(96,60,28)'/><stop offset='.63' stop-color='rgb(36,92,150)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient><linearGradient id='gt' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(36,44,56)'/><stop offset='.22' stop-color='rgb(36,44,56)'/><stop offset='.23' stop-color='rgb(140,90,38)'/><stop offset='.84' stop-color='rgb(92,58,26)'/><stop offset='.85' stop-color='rgb(30,84,140)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient><linearGradient id='gw' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(36,44,56)'/><stop offset='.2' stop-color='rgb(36,44,56)'/><stop offset='.21' stop-color='rgb(120,100,60)'/><stop offset='.3' stop-color='rgb(120,100,60)'/><stop offset='.31' stop-color='rgb(40,110,170)'/><stop offset='1' stop-color='rgb(22,66,118)'/></linearGradient><linearGradient id='gp' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(50,140,200)'/><stop offset='1' stop-color='rgb(24,74,126)'/></linearGradient></defs><rect width='1600' height='900' fill='rgb(20,25,32)'/><rect x='0' y='0' width='1600' height='88' fill='rgb(26,31,40)'/><rect x='0' y='86' width='1600' height='2' fill='rgb(164,38,44)'/><text x='24' y='36' class='l' style='font-size:20px;letter-spacing:.5px'>TRATAMIENTO DE AGUA</text><text x='24' y='62' class='m d'>Prueba de campo Rubiales · RI 7-6148 · CO 7-4295 · FL 7-4240 · CL 7-3882</text><rect x='560' y='14' width='196' height='58' rx='6' class='pn'/><text x='574' y='33' class='s d'>AGUA FWKO</text><text x='574' y='61' class='xl'>""
    & _t_aguafw
    & ""<tspan class='m d'> BWPD</tspan></text><rect x='766' y='14' width='196' height='58' rx='6' class='pn'/><text x='780' y='33' class='s d'>AGUA A FLOTACIÓN</text><text x='780' y='61' class='xl'>""
    & _t_aguafl
    & ""<tspan class='m d'> BWPD</tspan></text><rect x='972' y='14' width='196' height='58' rx='6' class='pn'/><rect x='972' y='14' width='5' height='58' rx='2' class='f""
    & _c_rem
    & ""'/><text x='986' y='33' class='s d'>REMOCIÓN O/W FWKO → INY.</text><text x='986' y='61' class='xl'>""
    & _t_rem
    & ""<tspan class='m d'> </tspan></text><rect x='1178' y='14' width='196' height='58' rx='6' class='pn'/><text x='1192' y='33' class='s d'>RETROLAVADOS</text><text x='1192' y='61' class='xl'>""
    & _t_ret_n
    & ""<tspan class='m d'> eventos</tspan></text><rect x='1384' y='14' width='196' height='58' rx='6' class='pn'/><rect x='1384' y='14' width='5' height='58' rx='2' class='f""
    & _c_ret_rec
    & ""'/><text x='1398' y='33' class='s d'>RECUPERACIÓN ΔP</text><text x='1398' y='61' class='xl'>""
    & _t_ret_rec
    & ""<tspan class='m d'> </tspan></text><text x='20' y='112' class='h'>MANIFOLD CPF-2 Y FWKO 300-TK-0101</text><text x='20' y='128' class='s d'>Agua libre · t. residencia 3–6 h</text><text x='56' y='146' class='s b d' text-anchor='middle'>RI ent.</text><text x='300' y='146' class='s b d' text-anchor='middle'>RI sal.</text><path d='M14 175 L14 555' class='pr'/><path d='M14 180 L100 180' class='pr'/><path d='M14 180 L100 180' class='fl'/><line x1='56' y1='168' x2='56' y2='180' class='pq'/><circle cx='56' cy='158' r='10' class='f""
    & _c_ri1
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M52 153 L61 158 L52 163Z' fill='rgb(20,25,32)'/><text x='56' y='144' class='s d' text-anchor='middle'></text><text x='56' y='197' class='s b t""
    & _c_ri1
    & ""' text-anchor='middle'>""
    & _t_ri1_r
    & ""</text><path d='M250 190 L390 190' class='pg'/><path d='M250 190 L390 190' class='fl'/><path d='M97 162 L175 150 L253 162Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/><rect x='100' y='162' width='150' height='48' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><path d='M163 166 h68 v4 h-68 v4 h68' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='103' y1='166' x2='152' y2='210' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/><text x='193.0' y='188' class='m b' text-anchor='middle'>FWKO 1</text><text x='193' y='203' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_q1
    & ""<tspan class='d'> BWPD</tspan></text><line x1='300' y1='178' x2='300' y2='190' class='pq'/><circle cx='300' cy='168' r='10' class='f""
    & _c_ro1
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M296 163 L305 168 L296 173Z' fill='rgb(20,25,32)'/><text x='300' y='154' class='s d' text-anchor='middle'></text><text x='300' y='207' class='s b t""
    & _c_ro1
    & ""' text-anchor='middle'>""
    & _t_ro1_r
    & ""</text><rect x='320' y='150' width='64' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_ow1
    & ""' stroke-width='2'/><circle cx='375' cy='159' r='4' class='f""
    & _c_ow1
    & ""'/><text x='327' y='163' class='s d'>O/W</text><text x='327' y='177' class='l'>""
    & _t_ow1
    & ""<tspan class='s d'> </tspan></text><path d='M14 275 L100 275' class='pr'/><path d='M14 275 L100 275' class='fl'/><line x1='56' y1='263' x2='56' y2='275' class='pq'/><circle cx='56' cy='253' r='10' class='f""
    & _c_ri2
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M52 248 L61 253 L52 258Z' fill='rgb(20,25,32)'/><text x='56' y='239' class='s d' text-anchor='middle'></text><text x='56' y='292' class='s b t""
    & _c_ri2
    & ""' text-anchor='middle'>""
    & _t_ri2_r
VAR _s1 =
    ""</text><path d='M250 285 L390 285' class='pg'/><path d='M250 285 L390 285' class='fl'/><path d='M97 257 L175 245 L253 257Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/><rect x='100' y='257' width='150' height='48' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><path d='M163 261 h68 v4 h-68 v4 h68' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='103' y1='261' x2='152' y2='305' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/><text x='193.0' y='283' class='m b' text-anchor='middle'>FWKO 2</text><text x='193' y='298' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_q2
    & ""<tspan class='d'> BWPD</tspan></text><line x1='300' y1='273' x2='300' y2='285' class='pq'/><circle cx='300' cy='263' r='10' class='f""
    & _c_ro2
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M296 258 L305 263 L296 268Z' fill='rgb(20,25,32)'/><text x='300' y='249' class='s d' text-anchor='middle'></text><text x='300' y='302' class='s b t""
    & _c_ro2
    & ""' text-anchor='middle'>""
    & _t_ro2_r
    & ""</text><rect x='320' y='245' width='64' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_ow2
    & ""' stroke-width='2'/><circle cx='375' cy='254' r='4' class='f""
    & _c_ow2
    & ""'/><text x='327' y='258' class='s d'>O/W</text><text x='327' y='272' class='l'>""
    & _t_ow2
    & ""<tspan class='s d'> </tspan></text><path d='M14 370 L100 370' class='pr'/><path d='M14 370 L100 370' class='fl'/><line x1='56' y1='358' x2='56' y2='370' class='pq'/><circle cx='56' cy='348' r='10' class='f""
    & _c_ri3
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M52 343 L61 348 L52 353Z' fill='rgb(20,25,32)'/><text x='56' y='334' class='s d' text-anchor='middle'></text><text x='56' y='387' class='s b t""
    & _c_ri3
    & ""' text-anchor='middle'>""
    & _t_ri3_r
    & ""</text><path d='M250 380 L390 380' class='pg'/><path d='M250 380 L390 380' class='fl'/><path d='M97 352 L175 340 L253 352Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/><rect x='100' y='352' width='150' height='48' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><path d='M163 356 h68 v4 h-68 v4 h68' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='103' y1='356' x2='152' y2='400' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/><text x='193.0' y='378' class='m b' text-anchor='middle'>FWKO 3</text><text x='193' y='393' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_q3
    & ""<tspan class='d'> BWPD</tspan></text><line x1='300' y1='368' x2='300' y2='380' class='pq'/><circle cx='300' cy='358' r='10' class='f""
    & _c_ro3
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M296 353 L305 358 L296 363Z' fill='rgb(20,25,32)'/><text x='300' y='344' class='s d' text-anchor='middle'></text><text x='300' y='397' class='s b t""
    & _c_ro3
    & ""' text-anchor='middle'>""
    & _t_ro3_r
    & ""</text><rect x='320' y='340' width='64' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_ow3
    & ""' stroke-width='2'/><circle cx='375' cy='349' r='4' class='f""
    & _c_ow3
    & ""'/><text x='327' y='353' class='s d'>O/W</text><text x='327' y='367' class='l'>""
    & _t_ow3
    & ""<tspan class='s d'> </tspan></text><path d='M14 465 L100 465' class='pr'/><path d='M14 465 L100 465' class='fl'/><line x1='56' y1='453' x2='56' y2='465' class='pq'/><circle cx='56' cy='443' r='10' class='f""
    & _c_ri4
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M52 438 L61 443 L52 448Z' fill='rgb(20,25,32)'/><text x='56' y='429' class='s d' text-anchor='middle'></text><text x='56' y='482' class='s b t""
    & _c_ri4
    & ""' text-anchor='middle'>""
    & _t_ri4_r
VAR _s2 =
    ""</text><path d='M250 475 L390 475' class='pg'/><path d='M250 475 L390 475' class='fl'/><path d='M97 447 L175 435 L253 447Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/><rect x='100' y='447' width='150' height='48' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><path d='M163 451 h68 v4 h-68 v4 h68' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='103' y1='451' x2='152' y2='495' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/><text x='193.0' y='473' class='m b' text-anchor='middle'>FWKO 4</text><text x='193' y='488' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_q4
    & ""<tspan class='d'> BWPD</tspan></text><line x1='300' y1='463' x2='300' y2='475' class='pq'/><circle cx='300' cy='453' r='10' class='f""
    & _c_ro4
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M296 448 L305 453 L296 458Z' fill='rgb(20,25,32)'/><text x='300' y='439' class='s d' text-anchor='middle'></text><text x='300' y='492' class='s b t""
    & _c_ro4
    & ""' text-anchor='middle'>""
    & _t_ro4_r
    & ""</text><rect x='320' y='435' width='64' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_ow4
    & ""' stroke-width='2'/><circle cx='375' cy='444' r='4' class='f""
    & _c_ow4
    & ""'/><text x='327' y='448' class='s d'>O/W</text><text x='327' y='462' class='l'>""
    & _t_ow4
    & ""<tspan class='s d'> </tspan></text><path d='M14 560 L100 560' class='pr'/><path d='M14 560 L100 560' class='fl'/><line x1='56' y1='548' x2='56' y2='560' class='pq'/><circle cx='56' cy='538' r='10' class='f""
    & _c_ri5
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M52 533 L61 538 L52 543Z' fill='rgb(20,25,32)'/><text x='56' y='524' class='s d' text-anchor='middle'></text><text x='56' y='577' class='s b t""
    & _c_ri5
    & ""' text-anchor='middle'>""
    & _t_ri5_r
    & ""</text><path d='M250 570 L390 570' class='pg'/><path d='M250 570 L390 570' class='fl'/><path d='M97 542 L175 530 L253 542Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/><rect x='100' y='542' width='150' height='48' fill='url(#go)' stroke='rgb(120,134,152)' stroke-width='1.5'/><path d='M163 546 h68 v4 h-68 v4 h68' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='103' y1='546' x2='152' y2='590' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/><text x='193.0' y='568' class='m b' text-anchor='middle'>FWKO 5</text><text x='193' y='583' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_q5
    & ""<tspan class='d'> BWPD</tspan></text><line x1='300' y1='558' x2='300' y2='570' class='pq'/><circle cx='300' cy='548' r='10' class='f""
    & _c_ro5
    & ""' stroke='rgb(20,25,32)' stroke-width='2'/><path d='M296 543 L305 548 L296 553Z' fill='rgb(20,25,32)'/><text x='300' y='534' class='s d' text-anchor='middle'></text><text x='300' y='587' class='s b t""
    & _c_ro5
    & ""' text-anchor='middle'>""
    & _t_ro5_r
    & ""</text><rect x='320' y='530' width='64' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_ow5
    & ""' stroke-width='2'/><circle cx='375' cy='539' r='4' class='f""
    & _c_ow5
    & ""'/><text x='327' y='543' class='s d'>O/W</text><text x='327' y='557' class='l'>""
    & _t_ow5
    & ""<tspan class='s d'> </tspan></text><path d='M390 190 L390 610' class='pg'/><path d='M300 610 L390 610' class='pg'/><path d='M300 610 L390 610' class='fl'/><text x='296' y='614' class='s d' text-anchor='end'>Agua TK cabeza 300-TK-0001</text><text x='14' y='632' class='s d'>RI = rompedor inverso, ppm sobre agua (objetivo 0,06)</text><text x='420' y='112' class='h'>SKIM TANKS 400-TK-0101</text><text x='420' y='128' class='s d'>t. residencia 3–6 h</text><path d='M390 200 L770 200' class='pg'/><path d='M390 200 L770 200' class='fl'/><rect x='407' y='194' width='14' height='12' rx='2' fill='rgb(38,78,190)' stroke='rgb(150,170,230)'/><circle cx='427' cy='200' r='9' fill='rgb(38,78,190)' stroke='rgb(150,170,230)' stroke-width='1.5'/><circle cx='427' cy='200' r='3' fill='rgb(210,220,245)'/><text x='424' y='222' class='s d' text-anchor='middle' style='font-size:10px'>Ruhr Pumpen</text><path d='M456 200 L456 232' class='pg'/><path d='M456 422 L456 450' class='pg'/><path d='M422 244 L456 232 L490 244Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/><rect x='425' y='244' width='62' height='138' fill='url(#gw)' stroke='rgb(120,134,152)' stroke-width='1.5'/><line x1='428' y1='248' x2='447' y2='382' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/><text x='463.44' y='311.0' class='m b' text-anchor='middle'>SKIM 1</text><rect x='421' y='390' width='70' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_sk1
    & ""' stroke-width='2'/><circle cx='482' cy='399' r='4' class='f""
    & _c_sk1
    & ""'/><text x='428' y='403' class='s d'>O/W sal.</text><text x='428' y='417' class='l'>""
    & _t_sk1
VAR _s3 =
    ""<tspan class='s d'> </tspan></text><path d='M534 200 L534 232' class='pg'/><path d='M534 422 L534 450' class='pg'/><path d='M500 244 L534 232 L568 244Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/><rect x='503' y='244' width='62' height='138' fill='url(#gw)' stroke='rgb(120,134,152)' stroke-width='1.5'/><line x1='506' y1='248' x2='525' y2='382' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/><text x='541.44' y='311.0' class='m b' text-anchor='middle'>SKIM 2</text><rect x='499' y='390' width='70' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_sk2
    & ""' stroke-width='2'/><circle cx='560' cy='399' r='4' class='f""
    & _c_sk2
    & ""'/><text x='506' y='403' class='s d'>O/W sal.</text><text x='506' y='417' class='l'>""
    & _t_sk2
    & ""<tspan class='s d'> </tspan></text><path d='M612 200 L612 232' class='pg'/><path d='M612 422 L612 450' class='pg'/><path d='M578 244 L612 232 L646 244Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/><rect x='581' y='244' width='62' height='138' fill='url(#gw)' stroke='rgb(120,134,152)' stroke-width='1.5'/><line x1='584' y1='248' x2='603' y2='382' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/><text x='619.44' y='311.0' class='m b' text-anchor='middle'>SKIM 3</text><rect x='577' y='390' width='70' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_sk3
    & ""' stroke-width='2'/><circle cx='638' cy='399' r='4' class='f""
    & _c_sk3
    & ""'/><text x='584' y='403' class='s d'>O/W sal.</text><text x='584' y='417' class='l'>""
    & _t_sk3
    & ""<tspan class='s d'> </tspan></text><path d='M690 200 L690 232' class='pg'/><path d='M690 422 L690 450' class='pg'/><path d='M656 244 L690 232 L724 244Z' fill='rgb(150,160,172)' stroke='rgb(120,134,152)'/><rect x='659' y='244' width='62' height='138' fill='url(#gw)' stroke='rgb(120,134,152)' stroke-width='1.5'/><line x1='662' y1='248' x2='681' y2='382' stroke='rgb(40,44,52)' stroke-width='3' stroke-dasharray='2 2'/><text x='697.44' y='311.0' class='m b' text-anchor='middle'>SKIM 4</text><rect x='655' y='390' width='70' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_sk4
    & ""' stroke-width='2'/><circle cx='716' cy='399' r='4' class='f""
    & _c_sk4
    & ""'/><text x='662' y='403' class='s d'>O/W sal.</text><text x='662' y='417' class='l'>""
    & _t_sk4
    & ""<tspan class='s d'> </tspan></text><rect x='745' y='232' width='30' height='60' fill='rgb(200,24,60)' stroke='rgb(240,120,140)'/><path d='M745 292 L760 308 L775 292Z' fill='rgb(200,24,60)'/><text x='759' y='226' class='s d' text-anchor='middle'>Recup.</text><text x='759' y='324' class='s d' text-anchor='middle' style='font-size:10px'>natas → crudo</text><path d='M456 450 L790 450 L790 160 L830 160' class='pg'/><path d='M456 450 L790 450 L790 160 L830 160' class='fl'/><rect x='683' y='444' width='14' height='12' rx='2' fill='rgb(38,78,190)' stroke='rgb(150,170,230)'/><circle cx='703' cy='450' r='9' fill='rgb(38,78,190)' stroke='rgb(150,170,230)' stroke-width='1.5'/><circle cx='703' cy='450' r='3' fill='rgb(210,220,245)'/><text x='700' y='472' class='s d' text-anchor='middle' style='font-size:10px'>Flowserve</text><path d='M440 520 h26' class='pr'/><text x='474' y='524' class='s d'>Emulsión del manifold</text><path d='M440 538 h26' class='pg'/><text x='474' y='542' class='s d'>Agua aceitosa</text><path d='M440 556 h26' class='pw'/><text x='474' y='560' class='s d'>Agua tratada</text><text x='840' y='112' class='h'>FLOTACIÓN WEMCO 400-PK-0101</text><text x='840' y='128' class='s d'>Trenes 15–23 · CL + FL a la entrada · CO a la salida (t. res. 12 min)</text><path d='M830 160 L830 560' class='pg'/><path d='M830 188 L850 188' class='pg'/><rect x='859' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='864' y1='158' x2='864' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='888' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='893' y1='158' x2='893' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='917' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='922' y1='158' x2='922' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='850' y='158' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='860' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='876' cy='205' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='893' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='910' cy='205' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='926' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='893.0' y='173' class='s b' text-anchor='middle'>TREN 15</text><circle cx='864' cy='192' r='7' class='f""
    & _c_cl15
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='864' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CL</text><circle cx='882' cy='192' r='7' class='f""
    & _c_fl15
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='882' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>FL</text><circle cx='922' cy='192' r='7' class='f""
    & _c_co15
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='922' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CO</text><rect x='850' y='224' width='86' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tr15
    & ""' stroke-width='2'/><circle cx='927' cy='233' r='4' class='f""
    & _c_tr15
    & ""'/><text x='857' y='237' class='s d'>O/W salida</text><text x='857' y='251' class='l'>""
    & _t_tr15
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 188 L954 188' class='pg'/><rect x='963' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='968' y1='158' x2='968' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='992' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='997' y1='158' x2='997' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1021' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1026' y1='158' x2='1026' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='954' y='158' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='964' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='980' cy='205' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='997' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1014' cy='205' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1030' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='997.0' y='173' class='s b' text-anchor='middle'>TREN 16</text><circle cx='968' cy='192' r='7' class='f""
    & _c_cl16
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='968' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CL</text><circle cx='986' cy='192' r='7' class='f""
    & _c_fl16
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='986' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>FL</text><circle cx='1026' cy='192' r='7' class='f""
    & _c_co16
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='1026' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CO</text><rect x='954' y='224' width='86' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tr16
    & ""' stroke-width='2'/><circle cx='1031' cy='233' r='4' class='f""
    & _c_tr16
VAR _s4 =
    ""'/><text x='961' y='237' class='s d'>O/W salida</text><text x='961' y='251' class='l'>""
    & _t_tr16
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 188 L1058 188' class='pg'/><rect x='1067' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1072' y1='158' x2='1072' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1096' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1101' y1='158' x2='1101' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1125' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1130' y1='158' x2='1130' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1058' y='158' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='1068' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1084' cy='205' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1101' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1118' cy='205' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1134' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='1101.0' y='173' class='s b' text-anchor='middle'>TREN 17</text><circle cx='1072' cy='192' r='7' class='f""
    & _c_cl17
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='1072' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CL</text><circle cx='1090' cy='192' r='7' class='f""
    & _c_fl17
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='1090' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>FL</text><circle cx='1130' cy='192' r='7' class='f""
    & _c_co17
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='1130' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CO</text><rect x='1058' y='224' width='86' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tr17
    & ""' stroke-width='2'/><circle cx='1135' cy='233' r='4' class='f""
    & _c_tr17
    & ""'/><text x='1065' y='237' class='s d'>O/W salida</text><text x='1065' y='251' class='l'>""
    & _t_tr17
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 328 L850 328' class='pg'/><rect x='859' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='864' y1='298' x2='864' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='888' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='893' y1='298' x2='893' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='917' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='922' y1='298' x2='922' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='850' y='298' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='860' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='876' cy='345' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='893' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='910' cy='345' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='926' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='893.0' y='313' class='s b' text-anchor='middle'>TREN 18</text><circle cx='864' cy='332' r='7' class='f""
    & _c_cl18
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='864' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CL</text><circle cx='882' cy='332' r='7' class='f""
    & _c_fl18
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='882' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>FL</text><circle cx='922' cy='332' r='7' class='f""
    & _c_co18
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='922' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CO</text><rect x='850' y='364' width='86' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tr18
    & ""' stroke-width='2'/><circle cx='927' cy='373' r='4' class='f""
    & _c_tr18
    & ""'/><text x='857' y='377' class='s d'>O/W salida</text><text x='857' y='391' class='l'>""
    & _t_tr18
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 328 L954 328' class='pg'/><rect x='963' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='968' y1='298' x2='968' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='992' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='997' y1='298' x2='997' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1021' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1026' y1='298' x2='1026' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='954' y='298' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='964' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='980' cy='345' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='997' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1014' cy='345' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1030' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='997.0' y='313' class='s b' text-anchor='middle'>TREN 19</text><circle cx='968' cy='332' r='7' class='f""
    & _c_cl19
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='968' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CL</text><circle cx='986' cy='332' r='7' class='f""
    & _c_fl19
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='986' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>FL</text><circle cx='1026' cy='332' r='7' class='f""
    & _c_co19
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='1026' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CO</text><rect x='954' y='364' width='86' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tr19
    & ""' stroke-width='2'/><circle cx='1031' cy='373' r='4' class='f""
    & _c_tr19
    & ""'/><text x='961' y='377' class='s d'>O/W salida</text><text x='961' y='391' class='l'>""
    & _t_tr19
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 328 L1058 328' class='pg'/><rect x='1067' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1072' y1='298' x2='1072' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1096' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1101' y1='298' x2='1101' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1125' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1130' y1='298' x2='1130' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1058' y='298' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='1068' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1084' cy='345' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1101' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1118' cy='345' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1134' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='1101.0' y='313' class='s b' text-anchor='middle'>TREN 20</text><circle cx='1072' cy='332' r='7' class='f""
    & _c_cl20
VAR _s5 =
    ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='1072' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CL</text><circle cx='1090' cy='332' r='7' class='f""
    & _c_fl20
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='1090' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>FL</text><circle cx='1130' cy='332' r='7' class='f""
    & _c_co20
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='1130' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CO</text><rect x='1058' y='364' width='86' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tr20
    & ""' stroke-width='2'/><circle cx='1135' cy='373' r='4' class='f""
    & _c_tr20
    & ""'/><text x='1065' y='377' class='s d'>O/W salida</text><text x='1065' y='391' class='l'>""
    & _t_tr20
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 468 L850 468' class='pg'/><rect x='859' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='864' y1='438' x2='864' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='888' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='893' y1='438' x2='893' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='917' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='922' y1='438' x2='922' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='850' y='438' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='860' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='876' cy='485' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='893' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='910' cy='485' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='926' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='893.0' y='453' class='s b' text-anchor='middle'>TREN 21</text><circle cx='864' cy='472' r='7' class='f""
    & _c_cl21
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='864' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CL</text><circle cx='882' cy='472' r='7' class='f""
    & _c_fl21
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='882' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>FL</text><circle cx='922' cy='472' r='7' class='f""
    & _c_co21
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='922' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CO</text><rect x='850' y='504' width='86' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tr21
    & ""' stroke-width='2'/><circle cx='927' cy='513' r='4' class='f""
    & _c_tr21
    & ""'/><text x='857' y='517' class='s d'>O/W salida</text><text x='857' y='531' class='l'>""
    & _t_tr21
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 468 L954 468' class='pg'/><rect x='963' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='968' y1='438' x2='968' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='992' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='997' y1='438' x2='997' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1021' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1026' y1='438' x2='1026' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='954' y='438' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='964' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='980' cy='485' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='997' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1014' cy='485' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1030' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='997.0' y='453' class='s b' text-anchor='middle'>TREN 22</text><circle cx='968' cy='472' r='7' class='f""
    & _c_cl22
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='968' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CL</text><circle cx='986' cy='472' r='7' class='f""
    & _c_fl22
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='986' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>FL</text><circle cx='1026' cy='472' r='7' class='f""
    & _c_co22
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='1026' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CO</text><rect x='954' y='504' width='86' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tr22
    & ""' stroke-width='2'/><circle cx='1031' cy='513' r='4' class='f""
    & _c_tr22
    & ""'/><text x='961' y='517' class='s d'>O/W salida</text><text x='961' y='531' class='l'>""
    & _t_tr22
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 468 L1058 468' class='pg'/><rect x='1067' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1072' y1='438' x2='1072' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1096' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1101' y1='438' x2='1101' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1125' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1130' y1='438' x2='1130' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1058' y='438' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='1068' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1084' cy='485' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1101' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1118' cy='485' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1134' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='1101.0' y='453' class='s b' text-anchor='middle'>TREN 23</text><circle cx='1072' cy='472' r='7' class='f""
    & _c_cl23
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='1072' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CL</text><circle cx='1090' cy='472' r='7' class='f""
    & _c_fl23
    & ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='1090' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>FL</text><circle cx='1130' cy='472' r='7' class='f""
    & _c_co23
VAR _s6 =
    ""' stroke='rgb(20,25,32)' stroke-width='1.5'/><text x='1130' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(20,25,32)'>CO</text><rect x='1058' y='504' width='86' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_tr23
    & ""' stroke-width='2'/><circle cx='1135' cy='513' r='4' class='f""
    & _c_tr23
    & ""'/><text x='1065' y='517' class='s d'>O/W salida</text><text x='1065' y='531' class='l'>""
    & _t_tr23
    & ""<tspan class='s d'> ppm</tspan></text><path d='M1160 188 L1160 528' class='pw'/><path d='M1160 330 L1190 330' class='pw'/><path d='M1160 330 L1190 330' class='fl'/><rect x='1155' y='324' width='14' height='12' rx='2' fill='rgb(38,78,190)' stroke='rgb(150,170,230)'/><circle cx='1175' cy='330' r='9' fill='rgb(38,78,190)' stroke='rgb(150,170,230)' stroke-width='1.5'/><circle cx='1175' cy='330' r='3' fill='rgb(210,220,245)'/><text x='1172' y='352' class='s d' text-anchor='middle' style='font-size:10px'>Griswold</text><text x='1206' y='112' class='h'>FILTROS A/B/C</text><text x='1206' y='128' class='s d'>Trenes 14–21</text><path d='M1190 150 L1190 560' class='pw'/><rect x='1206' y='140' width='80' height='44' rx='4' class='eq'/><path d='M1210 170 h72' stroke='rgb(170,150,100)' stroke-width='8' stroke-opacity='.7'/><text x='1214' y='157' class='s b'>F-14</text><circle cx='1276' cy='152' r='5' class='f""
    & _c_rc14
    & ""'/><text x='1206' y='200' class='s d'>NTU <tspan class='b t""
    & _c_nt14
    & ""'>""
    & _t_nt14
    & ""</tspan></text><text x='1206' y='215' class='s d'>Rec. ΔP <tspan class='b t""
    & _c_rc14
    & ""'>""
    & _t_rc14
    & ""</tspan></text><rect x='1298' y='140' width='80' height='44' rx='4' class='eq'/><path d='M1302 170 h72' stroke='rgb(170,150,100)' stroke-width='8' stroke-opacity='.7'/><text x='1306' y='157' class='s b'>F-15</text><circle cx='1368' cy='152' r='5' class='f""
    & _c_rc15
    & ""'/><text x='1298' y='200' class='s d'>NTU <tspan class='b t""
    & _c_nt15
    & ""'>""
    & _t_nt15
    & ""</tspan></text><text x='1298' y='215' class='s d'>Rec. ΔP <tspan class='b t""
    & _c_rc15
    & ""'>""
    & _t_rc15
    & ""</tspan></text><rect x='1206' y='244' width='80' height='44' rx='4' class='eq'/><path d='M1210 274 h72' stroke='rgb(170,150,100)' stroke-width='8' stroke-opacity='.7'/><text x='1214' y='261' class='s b'>F-16</text><circle cx='1276' cy='256' r='5' class='f""
    & _c_rc16
    & ""'/><text x='1206' y='304' class='s d'>NTU <tspan class='b t""
    & _c_nt16
    & ""'>""
    & _t_nt16
    & ""</tspan></text><text x='1206' y='319' class='s d'>Rec. ΔP <tspan class='b t""
    & _c_rc16
    & ""'>""
    & _t_rc16
    & ""</tspan></text><rect x='1298' y='244' width='80' height='44' rx='4' class='eq'/><path d='M1302 274 h72' stroke='rgb(170,150,100)' stroke-width='8' stroke-opacity='.7'/><text x='1306' y='261' class='s b'>F-17</text><circle cx='1368' cy='256' r='5' class='f""
    & _c_rc17
    & ""'/><text x='1298' y='304' class='s d'>NTU <tspan class='b t""
    & _c_nt17
VAR _s7 =
    ""'>""
    & _t_nt17
    & ""</tspan></text><text x='1298' y='319' class='s d'>Rec. ΔP <tspan class='b t""
    & _c_rc17
    & ""'>""
    & _t_rc17
    & ""</tspan></text><rect x='1206' y='348' width='80' height='44' rx='4' class='eq'/><path d='M1210 378 h72' stroke='rgb(170,150,100)' stroke-width='8' stroke-opacity='.7'/><text x='1214' y='365' class='s b'>F-18</text><circle cx='1276' cy='360' r='5' class='f""
    & _c_rc18
    & ""'/><text x='1206' y='408' class='s d'>NTU <tspan class='b t""
    & _c_nt18
    & ""'>""
    & _t_nt18
    & ""</tspan></text><text x='1206' y='423' class='s d'>Rec. ΔP <tspan class='b t""
    & _c_rc18
    & ""'>""
    & _t_rc18
    & ""</tspan></text><rect x='1298' y='348' width='80' height='44' rx='4' class='eq'/><path d='M1302 378 h72' stroke='rgb(170,150,100)' stroke-width='8' stroke-opacity='.7'/><text x='1306' y='365' class='s b'>F-19</text><circle cx='1368' cy='360' r='5' class='f""
    & _c_rc19
    & ""'/><text x='1298' y='408' class='s d'>NTU <tspan class='b t""
    & _c_nt19
    & ""'>""
    & _t_nt19
    & ""</tspan></text><text x='1298' y='423' class='s d'>Rec. ΔP <tspan class='b t""
    & _c_rc19
    & ""'>""
    & _t_rc19
    & ""</tspan></text><rect x='1206' y='452' width='80' height='44' rx='4' class='eq'/><path d='M1210 482 h72' stroke='rgb(170,150,100)' stroke-width='8' stroke-opacity='.7'/><text x='1214' y='469' class='s b'>F-20</text><circle cx='1276' cy='464' r='5' class='f""
    & _c_rc20
    & ""'/><text x='1206' y='512' class='s d'>NTU <tspan class='b t""
    & _c_nt20
    & ""'>""
    & _t_nt20
    & ""</tspan></text><text x='1206' y='527' class='s d'>Rec. ΔP <tspan class='b t""
    & _c_rc20
    & ""'>""
    & _t_rc20
    & ""</tspan></text><rect x='1298' y='452' width='80' height='44' rx='4' class='eq'/><path d='M1302 482 h72' stroke='rgb(170,150,100)' stroke-width='8' stroke-opacity='.7'/><text x='1306' y='469' class='s b'>F-21</text><circle cx='1368' cy='464' r='5' class='f""
    & _c_rc21
    & ""'/><text x='1298' y='512' class='s d'>NTU <tspan class='b t""
    & _c_nt21
VAR _s8 =
    ""'>""
    & _t_nt21
    & ""</tspan></text><text x='1298' y='527' class='s d'>Rec. ΔP <tspan class='b t""
    & _c_rc21
    & ""'>""
    & _t_rc21
    & ""</tspan></text><text x='1206' y='572' class='s d'>● recuperación ΔP por retrolavado</text><text x='1206' y='586' class='s d'>verde ≥ 85 · ámbar 75–85 · rojo &lt; 75</text><path d='M1390 330 L1420 330' class='pw'/><path d='M1390 330 L1420 330' class='fl'/><text x='1436' y='112' class='h'>PISCINAS</text><path d='M1420 180 L1420 520' class='pw'/><path d='M1420 180 L1436 180' class='pw'/><path d='M1436 150 L1586 150 L1574 206 L1448 206Z' fill='url(#gp)' stroke='rgb(120,134,152)' stroke-width='1.5'/><text x='1511' y='172' class='s b' text-anchor='middle'>PISCINA 0002</text><text x='1511' y='188' class='s' text-anchor='middle' style='font-size:9px'>VERTIMIENTO</text><rect x='1436' y='212' width='48' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_p0ow
    & ""' stroke-width='2'/><text x='1460' y='225' class='s d' text-anchor='middle' style='font-size:9px'>G&amp;A</text><text x='1460' y='241' class='m b' text-anchor='middle'>""
    & _t_p0ow
    & ""</text><rect x='1488' y='212' width='48' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_p0ss
    & ""' stroke-width='2'/><text x='1512' y='225' class='s d' text-anchor='middle' style='font-size:9px'>SST</text><text x='1512' y='241' class='m b' text-anchor='middle'>""
    & _t_p0ss
    & ""</text><rect x='1540' y='212' width='48' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_p0ph
    & ""' stroke-width='2'/><text x='1564' y='225' class='s d' text-anchor='middle' style='font-size:9px'>pH</text><text x='1564' y='241' class='m b' text-anchor='middle'>""
    & _t_p0ph
    & ""</text><path d='M1420 330 L1436 330' class='pw'/><path d='M1436 300 L1586 300 L1574 356 L1448 356Z' fill='url(#gp)' stroke='rgb(120,134,152)' stroke-width='1.5'/><text x='1511' y='322' class='s b' text-anchor='middle'>PISCINA 0004</text><text x='1511' y='338' class='s' text-anchor='middle' style='font-size:9px'>VERTIMIENTO</text><rect x='1436' y='362' width='48' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_p1ow
    & ""' stroke-width='2'/><text x='1460' y='375' class='s d' text-anchor='middle' style='font-size:9px'>G&amp;A</text><text x='1460' y='391' class='m b' text-anchor='middle'>""
    & _t_p1ow
    & ""</text><rect x='1488' y='362' width='48' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_p1ss
    & ""' stroke-width='2'/><text x='1512' y='375' class='s d' text-anchor='middle' style='font-size:9px'>SST</text><text x='1512' y='391' class='m b' text-anchor='middle'>""
    & _t_p1ss
    & ""</text><rect x='1540' y='362' width='48' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_p1ph
    & ""' stroke-width='2'/><text x='1564' y='375' class='s d' text-anchor='middle' style='font-size:9px'>pH</text><text x='1564' y='391' class='m b' text-anchor='middle'>""
    & _t_p1ph
    & ""</text><path d='M1420 480 L1436 480' class='pw'/><path d='M1436 450 L1586 450 L1574 506 L1448 506Z' fill='url(#gp)' stroke='rgb(120,134,152)' stroke-width='1.5'/><text x='1511' y='472' class='s b' text-anchor='middle'>PISCINA 0005</text><text x='1511' y='488' class='s' text-anchor='middle' style='font-size:9px'>INYECCIÓN</text><rect x='1436' y='512' width='48' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_p2ow
    & ""' stroke-width='2'/><text x='1460' y='525' class='s d' text-anchor='middle' style='font-size:9px'>G&amp;A</text><text x='1460' y='541' class='m b' text-anchor='middle'>""
    & _t_p2ow
    & ""</text><rect x='1488' y='512' width='48' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_p2ss
    & ""' stroke-width='2'/><text x='1512' y='525' class='s d' text-anchor='middle' style='font-size:9px'>SST</text><text x='1512' y='541' class='m b' text-anchor='middle'>""
    & _t_p2ss
    & ""</text><rect x='1540' y='512' width='48' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_p2nt
VAR _s9 =
    ""' stroke-width='2'/><text x='1564' y='525' class='s d' text-anchor='middle' style='font-size:9px'>NTU</text><text x='1564' y='541' class='m b' text-anchor='middle'>""
    & _t_p2nt
    & ""</text><path d='M1511 546 L1511 590 L1560 590' class='pw'/><path d='M1511 546 L1511 590 L1560 590' class='fl'/><path d='M1560 580 L1584 590 L1560 600Z' fill='rgb(40,122,192)'/><text x='1500' y='612' class='s b' text-anchor='end'>Flowserve vert. → PAD DE INYECCIÓN</text><rect x='20' y='640' width='760' height='230' rx='6' class='pn'/><text x='34' y='662' class='h'>REMOCIÓN DE ACEITE EN AGUA · O/W ppm (ESCALA LOG)</text><line x1='74' x2='766' y1='844' y2='844' stroke='rgb(52,62,76)'/><text x='70' y='848.0' class='s d' text-anchor='end'>0,1</text><line x1='74' x2='766' y1='812' y2='812' stroke='rgb(52,62,76)'/><text x='70' y='816.0' class='s d' text-anchor='end'>1</text><line x1='74' x2='766' y1='780' y2='780' stroke='rgb(52,62,76)'/><text x='70' y='784.0' class='s d' text-anchor='end'>10</text><line x1='74' x2='766' y1='748' y2='748' stroke='rgb(52,62,76)'/><text x='70' y='752.0' class='s d' text-anchor='end'>100</text><line x1='74' x2='766' y1='716' y2='716' stroke='rgb(52,62,76)'/><text x='70' y='720.0' class='s d' text-anchor='end'>1000</text><line x1='74' x2='766' y1='684' y2='684' stroke='rgb(52,62,76)'/><text x='70' y='688.0' class='s d' text-anchor='end'>10000</text><line x1='74' x2='766' y1='790' y2='790' stroke='rgb(230,60,56)' stroke-dasharray='6 4'/><text x='766' y='662' class='s talm' text-anchor='end'>- - límite inyección 5 ppm</text><g transform='translate(103,844) scale(1,-1)'><rect x='0' y='0' width='68' height='""
    & FORMAT ( _n_now_in, ""0"" )
    & ""' rx='3' fill='rgb(70,120,170)'/></g><text x='136.66666666666666' y='860' class='s d' text-anchor='middle'>Entrada FWKO</text><text x='137' y='838' class='m b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_now_in, ""0"" )
    & "")'>""
    & _t_ow_in
    & ""</text><g transform='translate(216,844) scale(1,-1)'><rect x='0' y='0' width='68' height='""
    & FORMAT ( _n_now_fw, ""0"" )
    & ""' rx='3' fill='rgb(70,120,170)'/></g><text x='249.99999999999997' y='860' class='s d' text-anchor='middle'>Salida FWKO</text><text x='250' y='838' class='m b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_now_fw, ""0"" )
    & "")'>""
    & _t_ow_fw
    & ""</text><g transform='translate(329,844) scale(1,-1)'><rect x='0' y='0' width='68' height='""
    & FORMAT ( _n_now_sk, ""0"" )
    & ""' rx='3' fill='rgb(70,120,170)'/></g><text x='363.3333333333333' y='860' class='s d' text-anchor='middle'>Skim tanks</text><text x='363' y='838' class='m b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_now_sk, ""0"" )
    & "")'>""
    & _t_ow_sk
    & ""</text><g transform='translate(443,844) scale(1,-1)'><rect x='0' y='0' width='68' height='""
    & FORMAT ( _n_now_tr, ""0"" )
    & ""' rx='3' fill='rgb(70,120,170)'/></g><text x='476.6666666666667' y='860' class='s d' text-anchor='middle'>Salida trenes</text><text x='477' y='838' class='m b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_now_tr, ""0"" )
    & "")'>""
    & _t_ow_tr
    & ""</text><g transform='translate(556,844) scale(1,-1)'><rect x='0' y='0' width='68' height='""
    & FORMAT ( _n_now_fi, ""0"" )
    & ""' rx='3' fill='rgb(70,120,170)'/></g><text x='589.9999999999999' y='860' class='s d' text-anchor='middle'>Filtros</text><text x='590' y='838' class='m b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_now_fi, ""0"" )
    & "")'>""
    & _t_ow_fi
    & ""</text><g transform='translate(669,844) scale(1,-1)'><rect x='0' y='0' width='68' height='""
    & FORMAT ( _n_now_pi, ""0"" )
    & ""' rx='3' fill='rgb(70,120,170)'/></g><text x='703.3333333333333' y='860' class='s d' text-anchor='middle'>Piscinas</text><text x='703' y='838' class='m b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_now_pi, ""0"" )
    & "")'>""
    & _t_ow_pi
    & ""</text><rect x='800' y='640' width='420' height='230' rx='6' class='pn'/><text x='814' y='662' class='h'>RETROLAVADOS DE FILTROS</text><rect x='814' y='680' width='125' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_dp_a_c
VAR _s10 =
    ""' stroke-width='2'/><circle cx='930' cy='689' r='4' class='f""
    & _c_dp_a_c
    & ""'/><text x='821' y='693' class='s d'>ΔP antes prom.</text><text x='821' y='707' class='l'>""
    & _t_dp_a
    & ""<tspan class='s d'> psi</tspan></text><rect x='949' y='680' width='125' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_dp_d
    & ""' stroke-width='2'/><circle cx='1065' cy='689' r='4' class='f""
    & _c_dp_d
    & ""'/><text x='956' y='693' class='s d'>ΔP después prom.</text><text x='956' y='707' class='l'>""
    & _t_dp_d
    & ""<tspan class='s d'> psi</tspan></text><rect x='1084' y='680' width='125' height='34' rx='4' fill='rgb(26,32,41)' class='s""
    & _c_ret_rec
    & ""' stroke-width='2'/><circle cx='1200' cy='689' r='4' class='f""
    & _c_ret_rec
    & ""'/><text x='1091' y='693' class='s d'>Recuperación ΔP</text><text x='1091' y='707' class='l'>""
    & _t_ret_rec
    & ""<tspan class='s d'> </tspan></text><text x='814' y='750' class='s d'>ΔP antes vs después (0–20 psi)</text><rect x='814' y='760' width='280' height='16' rx='3' fill='rgb(40,48,60)'/><rect x='814' y='760' width='""
    & FORMAT ( _n_bda, ""0"" )
    & ""' height='16' rx='3' fill='rgb(242,182,46)'/><rect x='814' y='782' width='280' height='16' rx='3' fill='rgb(40,48,60)'/><rect x='814' y='782' width='""
    & FORMAT ( _n_bdd, ""0"" )
    & ""' height='16' rx='3' fill='rgb(46,164,94)'/><text x='1100' y='773' class='s d'>antes</text><text x='1100' y='795' class='s d'>después</text><rect x='1168' y='726' width='34' height='70' fill='rgb(30,40,200)' stroke='rgb(140,150,240)'/><path d='M1168 796 L1185 820 L1202 796Z' fill='rgb(30,40,200)'/><text x='1185' y='840' class='s d' text-anchor='middle' style='font-size:10px'>Decantador</text><text x='814' y='830' class='s d'>Setpoint ""
    & _t_dp_sp
    & "" psi · lecho limpio 3 psi</text><text x='814' y='846' class='s d'>Agua de retrolavado → decantador → piscina de retrolavado</text><rect x='1240' y='640' width='344' height='230' rx='6' class='pn'/><text x='1254' y='662' class='h'>RESUMEN DE ALARMAS</text><text x='1254' y='700' class='l b talm'>""
    & FORMAT ( _n_al_p, ""0"" )
    & ""</text><text x='1290' y='699' class='s d'>Bombas fuera de ±10 % (de 37)</text><text x='1254' y='734' class='l b talm'>""
    & FORMAT ( _n_al_q, ""0"" )
    & ""</text><text x='1290' y='733' class='s d'>Puntos de calidad en atención/alarma</text><text x='1254' y='768' class='l b'>""
    & _t_ret_n
    & ""</text><text x='1290' y='767' class='s d'>Retrolavados en el periodo</text><text x='1254' y='800' class='s d'>Ref. proceso (propuesta): FWKO O/W ≤ 400 · skim ≤ 150</text><text x='1254' y='816' class='s d'>trenes ≤ 30 ppm · filtros ≤ 25 NTU</text><text x='1254' y='840' class='s d'>Vert.: G&amp;A ≤ 1 · SST ≤ 5 · pH 6–9</text><text x='1254' y='856' class='s d'>Iny.: G&amp;A ≤ 5 · SST ≤ 15 · NTU ≤ 50</text><circle cx='24' cy='892' r='6' class='fok'/><text x='36' y='896' class='s d'>En rango / objetivo ±10 %</text><circle cx='199' cy='892' r='6' class='fwarn'/><text x='211' y='896' class='s d'>Atención</text><circle cx='374' cy='892' r='6' class='falm'/><text x='386' y='896' class='s d'>Alarma</text><circle cx='549' cy='892' r='6' class='fnd'/><text x='561' y='896' class='s d'>Sin dato</text></svg>""
VAR _svg = _s0 & _s1 & _s2 & _s3 & _s4 & _s5 & _s6 & _s7 & _s8 & _s9 & _s10
RETURN
    ""data:image/svg+xml;utf8,"" & SUBSTITUTE ( SUBSTITUTE ( _svg, ""%"", ""%25"" ), ""#"", ""%23"" )");
