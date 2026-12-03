// Tabular Editor 2 o 3 · Herramientas externas > Tabular Editor (con el .pbix abierto)
// Pestaña C# Script > pegar todo > Ejecutar (F5) > Guardar (Ctrl+S). Se puede ejecutar varias veces.
// Crea las 5 medidas SVG de las páginas SCADA y las medidas de días de stock al consumo inyectado.
void Crear(string tabla, string nombre, string dax) {
    var t = Model.Tables[tabla];
    if (t.Measures.Contains(nombre)) t.Measures[nombre].Delete();
    var m = t.AddMeasure(nombre, dax, "SCADA");
    m.DataCategory = "ImageUrl";
}
if (Model.Tables.Contains("Vista SCADA")) Model.Tables["Vista SCADA"].Delete();
void Simple(string tabla, string nombre, string dax, string formato) {
    var t = Model.Tables[tabla];
    if (t.Measures.Contains(nombre)) t.Measures[nombre].Delete();
    var m = t.AddMeasure(nombre, dax, "Inventario");
    m.FormatString = formato;
}
Simple("Registro_Diario", "Días de stock piso a consumo real", "DIVIDE ( [Existencias piso gal], [Consumo promedio GPD] )", "0.0");
Simple("Registro_Diario_Agua", "Días de stock piso a consumo real (agua)", "DIVIDE ( [Existencias piso gal (agua)], [Consumo promedio GPD (agua)] )", "0.0");
Crear("Calidad_Crudo", "SCADA Balance SVG", @"// SCADA Balance SVG · generado automáticamente. Data category = Image URL.
// Usa solo medidas y columnas que ya existen en Tablero_Diario_Rubiales.
VAR _prod = [Producción reportada BOPD]
VAR _natas = [Natas skim BOPD]
VAR _aguafw = [Agua FWKO BWPD]
VAR _aguafl = [Agua a flotación BWPD]
VAR _bfw = CALCULATE ( [BSW rebose %], Reboses[Grupo] = ""FWKO"" )
VAR _btc = CALCULATE ( [BSW rebose %], Reboses[Grupo] = ""TANQUES DE CABEZA"" )
VAR _btr = CALCULATE ( [BSW rebose %], Reboses[Grupo] = ""TRATADORES"" )
VAR _bswf = [BSW fiscalizado %]
VAR _owfw = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""FWKO"" )
VAR _owsk = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""SKIM TANKS"" )
VAR _owtr = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""TRENES DE FLOTACIÓN"" )
VAR _owpi = CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""PISCINAS"" )
VAR _api = [Average API]
VAR _tout = [Average Temperatura]
VAR _tin = CALCULATE ( AVERAGE ( tPerfilCrudo[Temperatura (°F)] ), Tanque[Tanque] IN { ""TK CABEZA 1"", ""TK CABEZA 2"" } )
VAR _w2 = _prod * _bfw / ( 100 - _bfw )
VAR _w4 = _prod * _btc / ( 100 - _btc )
VAR _o7 = _prod + _natas
VAR _w8 = _o7 * _btr / ( 100 - _btr )
VAR _w10 = _prod * _bswf / ( 100 - _bswf )
VAR _w5 = _w2 - _w4
VAR _w9 = _w4 - _w8
VAR _o3 = _aguafw * _owfw / 1000000
VAR _o1 = _prod + _o3
VAR _w1 = _aguafw + _w2
VAR _q1 = _o1 + _w1
VAR _bsw1 = 100 * DIVIDE ( _w1, _q1 )
VAR _wsk = _aguafw + _w5 + _w9
VAR _w12 = _wsk - _aguafl
VAR _p12 = 100 * DIVIDE ( _w12, _wsk )
VAR _o11 = _aguafl * _owsk / 1000000
VAR _o13 = _aguafl * _owpi / 1000000
VAR _dnat = _natas - _o3
VAR _sg = 141.5 / ( 131.5 + _api )
VAR _dt = _tout - _tin
VAR _qo = _o7 * 350 * _sg * 0.45 * _dt / 1000000
VAR _qw = _w4 * 350 * 1.0 * _dt / 1000000
VAR _qt = _qo + _qw
VAR _qh = _qt / 24
VAR _vap = _qt * 1000000 / 880.0 / 1000
VAR _fuel = _qt / ( 0.8 * 6.0 )
VAR _iTKCABEZA1w = CALCULATE ( AVERAGE ( tInterfasesTanques[Colchón de agua (ft)] ), Tanque[Tanque] = ""TK CABEZA 1"" )
VAR _iTKCABEZA1e = CALCULATE ( AVERAGE ( tInterfasesTanques[Espesor emulsión (in)] ), Tanque[Tanque] = ""TK CABEZA 1"" )
VAR _iTKCABEZA1o = CALCULATE ( AVERAGE ( tInterfasesTanques[Columna de crudo (ft)] ), Tanque[Tanque] = ""TK CABEZA 1"" )
VAR _iTKCABEZA1n = CALCULATE ( AVERAGE ( tInterfasesTanques[Nivel total (ft)] ), Tanque[Tanque] = ""TK CABEZA 1"" )
VAR _iTK103w = CALCULATE ( AVERAGE ( tInterfasesTanques[Colchón de agua (ft)] ), Tanque[Tanque] = ""TK-103"" )
VAR _iTK103e = CALCULATE ( AVERAGE ( tInterfasesTanques[Espesor emulsión (in)] ), Tanque[Tanque] = ""TK-103"" )
VAR _iTK103o = CALCULATE ( AVERAGE ( tInterfasesTanques[Columna de crudo (ft)] ), Tanque[Tanque] = ""TK-103"" )
VAR _iTK103n = CALCULATE ( AVERAGE ( tInterfasesTanques[Nivel total (ft)] ), Tanque[Tanque] = ""TK-103"" )
VAR _kSKIM1l = CALCULATE ( AVERAGE ( tInterfasesSkim[Altura de lodos (ft)] ), Tanque[Tanque] = ""SKIM 1"" )
VAR _kSKIM1a = CALCULATE ( AVERAGE ( tInterfasesSkim[Agua útil (ft)] ), Tanque[Tanque] = ""SKIM 1"" )
VAR _kSKIM1e = CALCULATE ( AVERAGE ( tInterfasesSkim[Emulsión (in)] ), Tanque[Tanque] = ""SKIM 1"" )
VAR _kSKIM1o = CALCULATE ( AVERAGE ( tInterfasesSkim[Aceite libre (in)] ), Tanque[Tanque] = ""SKIM 1"" )
VAR _c_bswf = IF ( ISBLANK ( _bswf ) || ISBLANK ( 0.5 ), ""nd"", IF ( _bswf <= 0.85 * 0.5, ""ok"", IF ( _bswf <= 0.5, ""warn"", ""alm"" ) ) )
VAR _n_iTKCABEZA1hw = IF ( ISBLANK ( _iTKCABEZA1w ) || _iTKCABEZA1w <= 0, 0, MAX ( ROUND ( 127 * MIN ( _iTKCABEZA1w, 32.7 ) / 32.7, 0 ), 2 ) )
VAR _n_iTKCABEZA1he = IF ( ISBLANK ( _iTKCABEZA1e ) || _iTKCABEZA1e <= 0, 0, MAX ( ROUND ( 127 * MIN ( _iTKCABEZA1e, 392.40000000000003 ) / 392.40000000000003, 0 ), 3 ) )
VAR _n_iTKCABEZA1ho = IF ( ISBLANK ( _iTKCABEZA1o ) || _iTKCABEZA1o <= 0, 0, ROUND ( 127 * MIN ( _iTKCABEZA1o, 32.7 ) / 32.7, 0 ) )
VAR _n_iTK103hw = IF ( ISBLANK ( _iTK103w ) || _iTK103w <= 0, 0, MAX ( ROUND ( 137 * MIN ( _iTK103w, 38.1 ) / 38.1, 0 ), 2 ) )
VAR _n_iTK103he = IF ( ISBLANK ( _iTK103e ) || _iTK103e <= 0, 0, MAX ( ROUND ( 137 * MIN ( _iTK103e, 457.20000000000005 ) / 457.20000000000005, 0 ), 3 ) )
VAR _n_iTK103ho = IF ( ISBLANK ( _iTK103o ) || _iTK103o <= 0, 0, ROUND ( 137 * MIN ( _iTK103o, 38.1 ) / 38.1, 0 ) )
VAR _n_kSKIM1hl = IF ( ISBLANK ( _kSKIM1l ) || _kSKIM1l <= 0, 0, MAX ( ROUND ( 127 * MIN ( _kSKIM1l, 30.9 ) / 30.9, 0 ), 2 ) )
VAR _n_kSKIM1ha = IF ( ISBLANK ( _kSKIM1a ) || _kSKIM1a <= 0, 0, ROUND ( 127 * MIN ( _kSKIM1a, 30.9 ) / 30.9, 0 ) )
VAR _n_kSKIM1he = IF ( ISBLANK ( _kSKIM1e ) || _kSKIM1e <= 0, 0, MAX ( ROUND ( 127 * MIN ( _kSKIM1e, 370.79999999999995 ) / 370.79999999999995, 0 ), 3 ) )
VAR _n_kSKIM1ho = IF ( ISBLANK ( _kSKIM1o ) || _kSKIM1o <= 0, 0, MAX ( ROUND ( 127 * MIN ( _kSKIM1o, 370.79999999999995 ) / 370.79999999999995, 0 ), 3 ) )
VAR _t_q1 = IF ( ISBLANK ( _q1 ), ""—"", FORMAT ( _q1, ""#,0"" ) )
VAR _t_bsw1 = IF ( ISBLANK ( _bsw1 ), ""—"", FORMAT ( _bsw1, ""0.0"" ) )
VAR _t_qh = IF ( ISBLANK ( _qh ), ""—"", FORMAT ( _qh, ""0.0"" ) )
VAR _t_vap = IF ( ISBLANK ( _vap ), ""—"", FORMAT ( _vap, ""#,0"" ) )
VAR _t_bswf = IF ( ISBLANK ( _bswf ), ""—"", FORMAT ( _bswf, ""0.00"" ) )
VAR _t_iTKCABEZA1n = IF ( ISBLANK ( _iTKCABEZA1n ), ""—"", FORMAT ( _iTKCABEZA1n, ""0.0"" ) )
VAR _t_iTKCABEZA1e = IF ( ISBLANK ( _iTKCABEZA1e ), ""—"", FORMAT ( _iTKCABEZA1e, ""0"" ) )
VAR _t_iTKCABEZA1w = IF ( ISBLANK ( _iTKCABEZA1w ), ""—"", FORMAT ( _iTKCABEZA1w, ""0.0"" ) )
VAR _t_qt = IF ( ISBLANK ( _qt ), ""—"", FORMAT ( _qt, ""#,0"" ) )
VAR _t_iTK103n = IF ( ISBLANK ( _iTK103n ), ""—"", FORMAT ( _iTK103n, ""0.0"" ) )
VAR _t_iTK103e = IF ( ISBLANK ( _iTK103e ), ""—"", FORMAT ( _iTK103e, ""0"" ) )
VAR _t_iTK103w = IF ( ISBLANK ( _iTK103w ), ""—"", FORMAT ( _iTK103w, ""0.0"" ) )
VAR _t_kSKIM1o = IF ( ISBLANK ( _kSKIM1o ), ""—"", FORMAT ( _kSKIM1o, ""0.0"" ) )
VAR _t_kSKIM1e = IF ( ISBLANK ( _kSKIM1e ), ""—"", FORMAT ( _kSKIM1e, ""0.0"" ) )
VAR _t_kSKIM1l = IF ( ISBLANK ( _kSKIM1l ), ""—"", FORMAT ( _kSKIM1l, ""0.0"" ) )
VAR _t_tin = IF ( ISBLANK ( _tin ), ""—"", FORMAT ( _tin, ""0"" ) )
VAR _t_tout = IF ( ISBLANK ( _tout ), ""—"", FORMAT ( _tout, ""0"" ) )
VAR _t_dt = IF ( ISBLANK ( _dt ), ""—"", FORMAT ( _dt, ""0.0"" ) )
VAR _t_api = IF ( ISBLANK ( _api ), ""—"", FORMAT ( _api, ""0.0"" ) )
VAR _t_sg = IF ( ISBLANK ( _sg ), ""—"", FORMAT ( _sg, ""0.000"" ) )
VAR _t_qo = IF ( ISBLANK ( _qo ), ""—"", FORMAT ( _qo, ""#,0"" ) )
VAR _t_qw = IF ( ISBLANK ( _qw ), ""—"", FORMAT ( _qw, ""#,0"" ) )
VAR _t_fuel = IF ( ISBLANK ( _fuel ), ""—"", FORMAT ( _fuel, ""#,0"" ) )
VAR _t_w12 = IF ( ISBLANK ( _w12 ), ""—"", FORMAT ( _w12, ""#,0"" ) )
VAR _t_p12 = IF ( ISBLANK ( _p12 ), ""—"", FORMAT ( _p12, ""0.0"" ) )
VAR _t_o3 = IF ( ISBLANK ( _o3 ), ""—"", FORMAT ( _o3, ""#,0"" ) )
VAR _t_dnat = IF ( ISBLANK ( _dnat ), ""—"", FORMAT ( _dnat, ""#,0"" ) )
VAR _t_o1 = IF ( ISBLANK ( _o1 ), ""—"", FORMAT ( _o1, ""#,0"" ) )
VAR _t_w1 = IF ( ISBLANK ( _w1 ), ""—"", FORMAT ( _w1, ""#,0"" ) )
VAR _t_prod = IF ( ISBLANK ( _prod ), ""—"", FORMAT ( _prod, ""#,0"" ) )
VAR _t_w2 = IF ( ISBLANK ( _w2 ), ""—"", FORMAT ( _w2, ""#,0"" ) )
VAR _t_bfw = IF ( ISBLANK ( _bfw ), ""—"", FORMAT ( _bfw, ""0.00"" ) )
VAR _t_aguafw = IF ( ISBLANK ( _aguafw ), ""—"", FORMAT ( _aguafw, ""#,0"" ) )
VAR _t_owfw = IF ( ISBLANK ( _owfw ), ""—"", FORMAT ( _owfw, ""#,0"" ) )
VAR _t_w4 = IF ( ISBLANK ( _w4 ), ""—"", FORMAT ( _w4, ""#,0"" ) )
VAR _t_btc = IF ( ISBLANK ( _btc ), ""—"", FORMAT ( _btc, ""0.00"" ) )
VAR _t_w5 = IF ( ISBLANK ( _w5 ), ""—"", FORMAT ( _w5, ""#,0"" ) )
VAR _t_natas = IF ( ISBLANK ( _natas ), ""—"", FORMAT ( _natas, ""#,0"" ) )
VAR _t_o7 = IF ( ISBLANK ( _o7 ), ""—"", FORMAT ( _o7, ""#,0"" ) )
VAR _t_w8 = IF ( ISBLANK ( _w8 ), ""—"", FORMAT ( _w8, ""#,0"" ) )
VAR _t_btr = IF ( ISBLANK ( _btr ), ""—"", FORMAT ( _btr, ""0.00"" ) )
VAR _t_w9 = IF ( ISBLANK ( _w9 ), ""—"", FORMAT ( _w9, ""#,0"" ) )
VAR _t_w10 = IF ( ISBLANK ( _w10 ), ""—"", FORMAT ( _w10, ""#,0"" ) )
VAR _t_o11 = IF ( ISBLANK ( _o11 ), ""—"", FORMAT ( _o11, ""#,0.0"" ) )
VAR _t_aguafl = IF ( ISBLANK ( _aguafl ), ""—"", FORMAT ( _aguafl, ""#,0"" ) )
VAR _t_owsk = IF ( ISBLANK ( _owsk ), ""—"", FORMAT ( _owsk, ""#,0"" ) )
VAR _t_o13 = IF ( ISBLANK ( _o13 ), ""—"", FORMAT ( _o13, ""#,0.0"" ) )
VAR _t_owpi = IF ( ISBLANK ( _owpi ), ""—"", FORMAT ( _owpi, ""0.0"" ) )
VAR _s0 =
    ""<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 1600 900' width='1600' height='900'><style>text{font-family:Segoe UI,Arial,sans-serif;fill:rgb(35,31,32)}.d{fill:rgb(109,110,113)}.s{font-size:11px}.m{font-size:13px}.b{font-weight:600}.l{font-size:16px;font-weight:600}.xl{font-size:24px;font-weight:700}.h{font-size:12px;font-weight:600;letter-spacing:1.5px;fill:rgb(109,110,113)}.eq{fill:rgb(236,237,238);stroke:rgb(88,89,91);stroke-width:1.5}.pn{fill:rgb(255,255,255);stroke:rgb(209,211,212);stroke-width:1}.po{stroke:rgb(170,105,40);stroke-width:6;fill:none}.pw{stroke:rgb(40,122,192);stroke-width:6;fill:none}.pr{stroke:rgb(222,52,52);stroke-width:6;fill:none}.pm{stroke:rgb(150,32,66);stroke-width:6;fill:none}.pk{stroke:rgb(10,10,12);stroke-width:5;fill:none}.pu{stroke:rgb(167,169,172);stroke-width:9;fill:none}.pg{stroke:rgb(140,150,160);stroke-width:6;fill:none}.hot{fill:transparent;cursor:pointer}.hl{stroke:rgb(204,0,0);stroke-width:4;stroke-dasharray:10 5;fill:rgba(204,0,0,.07)}.nh{stroke:none}.pq{stroke:rgb(88,89,91);stroke-width:1.5;fill:none;stroke-dasharray:3 3}.fl{stroke:rgb(255,255,255);stroke-opacity:.8;stroke-width:2;fill:none;stroke-dasharray:5 11;animation:f 1.1s linear infinite}@keyframes f{to{stroke-dashoffset:-16}}@keyframes k{50%{opacity:.2}}.fok{fill:rgb(46,133,64)}.fwarn{fill:rgb(242,169,0)}.falm{fill:rgb(204,0,0);animation:k 1s steps(1) infinite}.fnd{fill:rgb(167,169,172)}.sok{stroke:rgb(46,133,64)}.swarn{stroke:rgb(242,169,0)}.salm{stroke:rgb(204,0,0);animation:k 1s steps(1) infinite}.snd{stroke:rgb(167,169,172)}.tok{fill:rgb(30,120,60)}.twarn{fill:rgb(176,120,0)}.talm{fill:rgb(204,0,0)}.tnd{fill:rgb(109,110,113)}</style><defs><linearGradient id='go' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(150,96,42)'/><stop offset='.62' stop-color='rgb(96,60,28)'/><stop offset='.63' stop-color='rgb(36,92,150)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient><linearGradient id='gt' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(236,237,238)'/><stop offset='.22' stop-color='rgb(236,237,238)'/><stop offset='.23' stop-color='rgb(140,90,38)'/><stop offset='.84' stop-color='rgb(92,58,26)'/><stop offset='.85' stop-color='rgb(30,84,140)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient><linearGradient id='gw' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(236,237,238)'/><stop offset='.2' stop-color='rgb(236,237,238)'/><stop offset='.21' stop-color='rgb(120,100,60)'/><stop offset='.3' stop-color='rgb(120,100,60)'/><stop offset='.31' stop-color='rgb(40,110,170)'/><stop offset='1' stop-color='rgb(22,66,118)'/></linearGradient><linearGradient id='gp' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(50,140,200)'/><stop offset='1' stop-color='rgb(24,74,126)'/></linearGradient></defs><rect width='1600' height='900' fill='rgb(246,246,246)'/><rect x='0' y='0' width='1600' height='88' fill='rgb(255,255,255)'/><rect x='0' y='86' width='1600' height='2' fill='rgb(204,0,0)'/><text x='24' y='36' class='l' style='font-size:20px;letter-spacing:.5px'>PLANTA CPF-2 · BALANCE DE MATERIA Y ENERGÍA</text><text x='24' y='62' class='m d'>Corrientes calculadas con la carga del periodo filtrado · esquema CPF-2 Rubiales</text><rect x='560' y='14' width='196' height='58' rx='6' class='pn'/><text x='574' y='33' class='s d'>CARGA DE POZOS</text><text x='574' y='61' class='xl'>""
    & _t_q1
    & ""<tspan class='m d'> bbl/d</tspan></text><rect x='766' y='14' width='196' height='58' rx='6' class='pn'/><text x='780' y='33' class='s d'>CORTE DE AGUA</text><text x='780' y='61' class='xl'>""
    & _t_bsw1
    & ""<tspan class='m d'> %</tspan></text><rect x='972' y='14' width='196' height='58' rx='6' class='pn'/><text x='986' y='33' class='s d'>CALOR A INTERCAMBIADORES</text><text x='986' y='61' class='xl'>""
    & _t_qh
    & ""<tspan class='m d'> MMBTU/h</tspan></text><rect x='1178' y='14' width='196' height='58' rx='6' class='pn'/><text x='1192' y='33' class='s d'>VAPOR ESTIMADO</text><text x='1192' y='61' class='xl'>""
    & _t_vap
    & ""<tspan class='m d'> klb/d</tspan></text><rect x='1384' y='14' width='196' height='58' rx='6' class='pn'/><rect x='1384' y='14' width='5' height='58' rx='2' class='f""
    & _c_bswf
    & ""'/><text x='1398' y='33' class='s d'>BSW FISCALIZADO</text><text x='1398' y='61' class='xl'>""
    & _t_bswf
    & ""<tspan class='m d'> %</tspan></text><rect x='20' y='100' width='1090' height='428' rx='6' class='pn'/><text x='34' y='122' class='h'>DIAGRAMA DE FLUJO (PFD)</text><rect x='34' y='226' width='70' height='60' rx='4' fill='rgb(236,237,238)' stroke='rgb(88,89,91)'/><text x='69' y='250' class='s b' text-anchor='middle'>POZOS</text><text x='69' y='264' class='s d' text-anchor='middle' style='font-size:9px'>troncales</text><text x='69' y='276' class='s d' text-anchor='middle' style='font-size:9px'>2·4·7·9·10</text><rect x='124' y='206' width='34' height='100' rx='3' fill='rgb(167,169,172)' stroke='rgb(88,89,91)'/><text x='141' y='322' class='s d' text-anchor='middle' style='font-size:10px'>MANIF. A/B</text><path d='M104 256 L124 256' class='pr'/><path d='M104 256 L124 256' class='fl'/><path d='M158 256 L205 256' class='pr'/><path d='M158 256 L205 256' class='fl'/><rect x='171' y='230' width='22' height='18' rx='3' fill='rgb(255,255,255)' stroke='rgb(35,31,32)'/><text x='182' y='244' class='s b' text-anchor='middle'>1</text><path d='M202 208 L265 196 L328 208Z' fill='rgb(167,169,172)' stroke='rgb(88,89,91)'/><rect x='205' y='208' width='120' height='98' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><path d='M255 212 h54 v4 h-54 v4 h54' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='208' y1='212' x2='247' y2='306' stroke='rgb(236,237,238)' stroke-width='3' stroke-dasharray='2 2'/><text x='279.4' y='284' class='m b' text-anchor='middle' style='fill:rgb(255,255,255)'>FWKO A–E</text><text x='274' y='336' class='s d'>×5 · 20–30 h</text><circle cx='190' cy='226' r='7' fill='rgb(46,133,64)'/><text x='190' y='213' class='s d' text-anchor='middle' style='font-size:9px'>RD+AE</text><path d='M325 226 L390 226' class='pm'/><path d='M325 226 L390 226' class='fl'/><rect x='346' y='202' width='22' height='18' rx='3' fill='rgb(255,255,255)' stroke='rgb(35,31,32)'/><text x='357' y='216' class='s b' text-anchor='middle'>2</text><path d='M390 180 Q433.0 160 476 180 L476 310 L390 310Z' fill='rgb(236,237,238)' stroke='rgb(88,89,91)' stroke-width='1.5'/><g transform='translate(392,309) scale(1,-1)'><rect width='82' height='""
    & FORMAT ( _n_iTKCABEZA1hw, ""0"" )
    & ""' fill='rgb(40,110,180)'/><g transform='translate(0,""
    & FORMAT ( _n_iTKCABEZA1hw, ""0"" )
    & "")'><rect width='82' height='""
    & FORMAT ( _n_iTKCABEZA1he, ""0"" )
    & ""' fill='rgb(196,150,70)'/><g transform='translate(0,""
    & FORMAT ( _n_iTKCABEZA1he, ""0"" )
    & "")'><rect width='82' height='""
    & FORMAT ( _n_iTKCABEZA1ho, ""0"" )
    & ""' fill='rgb(120,78,36)'/><g transform='translate(0,""
    & FORMAT ( _n_iTKCABEZA1ho, ""0"" )
    & "")'></g></g></g></g><text x='433.0' y='164' class='m b' text-anchor='middle'>TK CABEZA 1/2</text><text x='433.0' y='264' class='s b' text-anchor='middle' style='fill:rgb(255,255,255)'>Nivel ""
    & _t_iTKCABEZA1n
    & "" ft</text><text x='433.0' y='278' class='s' text-anchor='middle' style='fill:rgb(255,236,190)'>Emul. ""
    & _t_iTKCABEZA1e
    & "" in</text><text x='433.0' y='292' class='s' text-anchor='middle' style='fill:rgb(205,228,250)'>Agua ""
    & _t_iTKCABEZA1w
    & "" ft</text><path d='M476 226 L585 226' class='pm'/><path d='M476 226 L585 226' class='fl'/><rect x='489' y='202' width='22' height='18' rx='3' fill='rgb(255,255,255)' stroke='rgb(35,31,32)'/><text x='500' y='216' class='s b' text-anchor='middle'>4</text><rect x='513' y='220' width='14' height='12' rx='2' fill='rgb(38,78,190)' stroke='rgb(150,170,230)'/><circle cx='533' cy='226' r='9' fill='rgb(38,78,190)' stroke='rgb(150,170,230)' stroke-width='1.5'/><circle cx='533' cy='226' r='3' fill='rgb(210,220,245)'/><text x='530' y='248' class='s d' text-anchor='middle' style='font-size:10px'>Houttuin</text><path d='M568 300 L568 226' class='pm'/><path d='M568 300 L568 226' class='fl'/><rect x='557' y='276' width='22' height='18' rx='3' fill='rgb(255,255,255)' stroke='rgb(35,31,32)'/><text x='568' y='290' class='s b' text-anchor='middle'>6</text><rect x='585' y='215' width='70' height='22' rx='5' fill='rgb(150,220,235)' stroke='rgb(80,140,160)' stroke-width='1.5'/><rect x='580' y='212' width='6' height='28' fill='rgb(120,122,125)'/><rect x='654' y='212' width='6' height='28' fill='rgb(120,122,125)'/><line x1='606' y1='215' x2='606' y2='208' stroke='rgb(120,122,125)' stroke-width='4'/><line x1='634' y1='237' x2='634' y2='244' stroke='rgb(120,122,125)' stroke-width='4'/><text x='620.0' y='260' class='s d' text-anchor='middle' style='font-size:10px'>HE ×10</text><rect x='590' y='128' width='60' height='40' rx='4' fill='rgb(236,237,238)' stroke='rgb(88,89,91)'/><text x='620' y='146' class='s b' text-anchor='middle' style='font-size:9px'>CALDERAS</text><text x='620' y='160' class='s d' text-anchor='middle' style='font-size:9px'>1–4</text><path d='M620 168 V208' stroke='rgb(204,0,0)' stroke-width='2' stroke-dasharray='5 3'/><path d='M615 202 L620 212 L625 202Z' fill='rgb(204,0,0)'/><text x='632' y='192' class='s b' style='fill:rgb(204,0,0)'>Q = ""
    & _t_qt
    & "" MMBTU/d</text><path d='M660 226 L720 226' class='pm'/><path d='M660 226 L720 226' class='fl'/><rect x='679' y='202' width='22' height='18' rx='3' fill='rgb(255,255,255)' stroke='rgb(35,31,32)'/><text x='690' y='216' class='s b' text-anchor='middle'>7</text><rect x='756' y='197' width='48' height='8' fill='rgb(120,122,125)'/><rect x='742' y='204' width='77' height='6' fill='rgb(240,220,40)'/><rect x='720' y='209' width='120' height='34' rx='17' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><text x='780.0' y='224.0' class='s b' text-anchor='middle' style='fill:rgb(255,255,255)'>ET ×6</text><text x='780' y='262' class='s d' text-anchor='middle' style='font-size:10px'>0001…0501 · 30–60 min</text><path d='M840 226 L895 226' class='pu'/><path d='M840 226 L895 226' class='pk'/><path d='M840 226 L895 226' class='fl'/><rect x='857' y='202' width='22' height='18' rx='3' fill='rgb(255,255,255)' stroke='rgb(35,31,32)'/><text x='868' y='216' class='s b' text-anchor='middle'>8</text><path d='M895 170 Q938.0 150 981 170 L981 310 L895 310Z' fill='rgb(236,237,238)' stroke='rgb(88,89,91)' stroke-width='1.5'/><g transform='translate(897,309) scale(1,-1)'><rect width='82' height='""
    & FORMAT ( _n_iTK103hw, ""0"" )
    & ""' fill='rgb(40,110,180)'/><g transform='translate(0,""
    & FORMAT ( _n_iTK103hw, ""0"" )
    & "")'><rect width='82' height='""
    & FORMAT ( _n_iTK103he, ""0"" )
    & ""' fill='rgb(196,150,70)'/><g transform='translate(0,""
    & FORMAT ( _n_iTK103he, ""0"" )
VAR _s1 =
    "")'><rect width='82' height='""
    & FORMAT ( _n_iTK103ho, ""0"" )
    & ""' fill='rgb(120,78,36)'/><g transform='translate(0,""
    & FORMAT ( _n_iTK103ho, ""0"" )
    & "")'></g></g></g></g><text x='938.0' y='154' class='m b' text-anchor='middle'>TK-0103/0203/0303</text><text x='938.0' y='264' class='s b' text-anchor='middle' style='fill:rgb(255,255,255)'>Nivel ""
    & _t_iTK103n
    & "" ft</text><text x='938.0' y='278' class='s' text-anchor='middle' style='fill:rgb(255,236,190)'>Emul. ""
    & _t_iTK103e
    & "" in</text><text x='938.0' y='292' class='s' text-anchor='middle' style='fill:rgb(205,228,250)'>Agua ""
    & _t_iTK103w
    & "" ft</text><path d='M981 240 L1090 240' class='pu'/><path d='M981 240 L1090 240' class='pk'/><path d='M981 240 L1090 240' class='fl'/><rect x='999' y='216' width='22' height='18' rx='3' fill='rgb(255,255,255)' stroke='rgb(35,31,32)'/><text x='1010' y='230' class='s b' text-anchor='middle'>10</text><text x='1092' y='214' class='s b' text-anchor='end'>ODL · Cargadero</text><text x='1092' y='264' class='s d' text-anchor='end' style='font-size:10px'>TK-730 → calderas</text><path d='M265 306 L265 420 L300 420' class='pg'/><path d='M265 306 L265 420 L300 420' class='fl'/><rect x='254' y='370' width='22' height='18' rx='3' fill='rgb(255,255,255)' stroke='rgb(35,31,32)'/><text x='265' y='384' class='s b' text-anchor='middle'>3</text><rect x='301' y='414' width='14' height='12' rx='2' fill='rgb(38,78,190)' stroke='rgb(150,170,230)'/><circle cx='321' cy='420' r='9' fill='rgb(38,78,190)' stroke='rgb(150,170,230)' stroke-width='1.5'/><circle cx='321' cy='420' r='3' fill='rgb(210,220,245)'/><text x='318' y='442' class='s d' text-anchor='middle' style='font-size:10px'>Ruhrpumpen</text><path d='M433 310 L433 360' class='pg'/><path d='M433 310 L433 360' class='fl'/><rect x='434' y='330' width='22' height='18' rx='3' fill='rgb(255,255,255)' stroke='rgb(35,31,32)'/><text x='445' y='344' class='s b' text-anchor='middle'>5</text><path d='M780 243 L780 300 L700 300 L700 360 L480 360' class='pg'/><path d='M780 243 L780 300 L700 300 L700 360 L480 360' class='fl'/><rect x='729' y='290' width='22' height='18' rx='3' fill='rgb(255,255,255)' stroke='rgb(35,31,32)'/><text x='740' y='304' class='s b' text-anchor='middle'>9</text><path d='M336 420 L390 420' class='pg'/><path d='M336 420 L390 420' class='fl'/><path d='M390 370 Q435.0 350 480 370 L480 500 L390 500Z' fill='rgb(236,237,238)' stroke='rgb(88,89,91)' stroke-width='1.5'/><g transform='translate(392,499) scale(1,-1)'><rect width='86' height='""
    & FORMAT ( _n_kSKIM1hl, ""0"" )
    & ""' fill='rgb(110,96,80)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM1hl, ""0"" )
    & "")'><rect width='86' height='""
    & FORMAT ( _n_kSKIM1ha, ""0"" )
    & ""' fill='rgb(40,110,180)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM1ha, ""0"" )
    & "")'><rect width='86' height='""
    & FORMAT ( _n_kSKIM1he, ""0"" )
    & ""' fill='rgb(196,150,70)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM1he, ""0"" )
    & "")'><rect width='86' height='""
    & FORMAT ( _n_kSKIM1ho, ""0"" )
    & ""' fill='rgb(120,78,36)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM1ho, ""0"" )
    & "")'></g></g></g></g></g><text x='435.0' y='386' class='s b' text-anchor='middle'>SKIM 1–4</text><text x='435.0' y='456' class='s' text-anchor='middle' style='font-size:10px;fill:rgb(255,236,190)'>Aceite ""
    & _t_kSKIM1o
    & """"""</text><text x='435.0' y='469' class='s' text-anchor='middle' style='font-size:10px;fill:rgb(255,236,190)'>Emul. ""
    & _t_kSKIM1e
    & """"""</text><text x='435.0' y='482' class='s' text-anchor='middle' style='font-size:10px;fill:rgb(255,255,255)'>Lodos ""
    & _t_kSKIM1l
    & "" ft</text><path d='M480 470 L580 470' class='pg'/><path d='M480 470 L580 470' class='fl'/><rect x='503' y='464' width='14' height='12' rx='2' fill='rgb(38,78,190)' stroke='rgb(150,170,230)'/><circle cx='523' cy='470' r='9' fill='rgb(38,78,190)' stroke='rgb(150,170,230)' stroke-width='1.5'/><circle cx='523' cy='470' r='3' fill='rgb(210,220,245)'/><text x='520' y='492' class='s d' text-anchor='middle' style='font-size:10px'>Flowserve</text><rect x='544' y='446' width='22' height='18' rx='3' fill='rgb(255,255,255)' stroke='rgb(35,31,32)'/><text x='555' y='460' class='s b' text-anchor='middle'>11</text><path d='M480 390 L560 390 L560 300 L568 300' class='pm'/><text x='552' y='345' class='s d' text-anchor='end' style='font-size:10px'>natas</text><path d='M450 500 L450 518 L300 518' class='pg'/><path d='M450 500 L450 518 L300 518' class='fl'/><rect x='389' y='508' width='22' height='18' rx='3' fill='rgb(255,255,255)' stroke='rgb(35,31,32)'/><text x='400' y='522' class='s b' text-anchor='middle'>12</text><text x='296' y='522' class='s d' text-anchor='end' style='font-size:10px'>otros paquetes / CPF-1</text><rect x='580' y='440' width='120' height='60' rx='8' fill='url(#gp)' stroke='rgb(88,89,91)'/><text x='640' y='466' class='s b' text-anchor='middle' style='fill:rgb(255,255,255)'>DAF / WEMCO</text><text x='640' y='482' class='s' text-anchor='middle' style='font-size:9px;fill:rgb(255,255,255)'>trenes · CL·FL·CO</text><path d='M700 470 L760 470' class='pw'/><path d='M700 470 L760 470' class='fl'/><rect x='715' y='464' width='14' height='12' rx='2' fill='rgb(38,78,190)' stroke='rgb(150,170,230)'/><circle cx='735' cy='470' r='9' fill='rgb(38,78,190)' stroke='rgb(150,170,230)' stroke-width='1.5'/><circle cx='735' cy='470' r='3' fill='rgb(210,220,245)'/><text x='732' y='492' class='s d' text-anchor='middle' style='font-size:10px'>Griswold</text><rect x='760' y='438' width='60' height='64' rx='6' fill='rgb(30,40,200)' stroke='rgb(88,89,91)'/><text x='790' y='474' class='s b' text-anchor='middle' style='font-size:10px;fill:rgb(255,255,255)'>FILTROS</text><path d='M820 470 L880 470' class='pw'/><path d='M820 470 L880 470' class='fl'/><path d='M880 450 L1000 450 L990 490 L890 490Z' fill='url(#gp)' stroke='rgb(88,89,91)'/><text x='940' y='474' class='s b' text-anchor='middle' style='font-size:10px;fill:rgb(255,255,255)'>PISCINA INY.</text><path d='M1000 470 L1090 470' class='pw'/><path d='M1000 470 L1090 470' class='fl'/><rect x='1029' y='446' width='22' height='18' rx='3' fill='rgb(255,255,255)' stroke='rgb(35,31,32)'/><text x='1040' y='460' class='s b' text-anchor='middle'>13</text><text x='1092' y='500' class='s b' text-anchor='end'>PADs 2·3·4·6·7</text><path d='M790 502 L790 516 L860 516' class='pg'/><text x='866' y='520' class='s d' style='font-size:10px'>retrolavado → decantadores</text><rect x='1124' y='100' width='456' height='428' rx='6' class='pn'/><text x='1138' y='122' class='h'>BALANCE DE ENERGÍA · INTERCAMBIADORES HE</text><text x='1138' y='150' class='s d'>T entrada (TK cabeza)</text><text x='1566' y='150' class='m b' text-anchor='end'>""
    & _t_tin
    & "" °F</text><text x='1138' y='174' class='s d'>T salida (almacenamiento)</text><text x='1566' y='174' class='m b' text-anchor='end'>""
    & _t_tout
    & "" °F</text><text x='1138' y='198' class='s d'>ΔT de calentamiento</text><text x='1566' y='198' class='m b' text-anchor='end'>""
    & _t_dt
    & "" °F</text><text x='1138' y='222' class='s d'>API / gravedad específica</text><text x='1566' y='222' class='m b' text-anchor='end'>""
    & _t_api
VAR _s2 =
    "" / ""
    & _t_sg
    & ""</text><text x='1138' y='246' class='s d'>Calor al crudo</text><text x='1566' y='246' class='m b' text-anchor='end'>""
    & _t_qo
    & "" MMBTU/d</text><text x='1138' y='270' class='s d'>Calor al agua</text><text x='1566' y='270' class='m b' text-anchor='end'>""
    & _t_qw
    & "" MMBTU/d</text><text x='1138' y='294' class='s d'>Calor total</text><text x='1566' y='294' class='m b' text-anchor='end'>""
    & _t_qt
    & "" MMBTU/d (""
    & _t_qh
    & ""/h)</text><text x='1138' y='318' class='s d'>Vapor requerido</text><text x='1566' y='318' class='m b' text-anchor='end'>""
    & _t_vap
    & "" klb/d</text><text x='1138' y='342' class='s d'>Crudo combustible estimado</text><text x='1566' y='342' class='m b' text-anchor='end'>""
    & _t_fuel
    & "" bbl/d</text><text x='1138' y='376' class='s d' style='font-size:10px'>Supuestos: Cp crudo 0.45 y agua 1.0 BTU/lb°F · 350 lb/bbl·SG</text><text x='1138' y='390' class='s d' style='font-size:10px'>λ vapor 880 BTU/lb · eficiencia caldera 80% · crudo 6.0 MMBTU/bbl</text><line x1='1138' x2='1566' y1='404' y2='404' stroke='rgb(209,211,212)'/><text x='1138' y='424' class='h'>CIERRES DEL BALANCE</text><text x='1138' y='448' class='s d'>Agua a otros paquetes / CPF-1 (12)</text><text x='1566' y='448' class='m b' text-anchor='end'>""
    & _t_w12
    & "" bbl/d · ""
    & _t_p12
    & "" %</text><text x='1138' y='472' class='s d'>Aceite en agua libre FWKO (3)</text><text x='1566' y='472' class='m b' text-anchor='end'>""
    & _t_o3
    & "" bbl/d</text><text x='1138' y='496' class='s d'>Natas recuperadas − aceite en agua</text><text x='1566' y='496' class='m b' text-anchor='end'>""
    & _t_dnat
    & "" bbl/d</text><text x='1138' y='518' class='s d' style='font-size:10px'>(recuperaciones de plantas y fluidos externos)</text><rect x='20' y='540' width='1560' height='346' rx='6' class='pn'/><text x='34' y='562' class='h'>TABLA DE CORRIENTES · BALANCE DE MATERIA</text><rect x='30' y='572' width='1540' height='24' fill='rgb(204,0,0)'/><text x='38' y='589' class='s b' style='fill:rgb(255,255,255)'>Nº</text><text x='78' y='589' class='s b' style='fill:rgb(255,255,255)'>Corriente</text><text x='308' y='589' class='s b' style='fill:rgb(255,255,255)'>Desde → hacia</text><text x='638' y='589' class='s b' style='fill:rgb(255,255,255)'>Crudo bbl/d</text><text x='768' y='589' class='s b' style='fill:rgb(255,255,255)'>Agua bbl/d</text><text x='898' y='589' class='s b' style='fill:rgb(255,255,255)'>BSW %</text><text x='988' y='589' class='s b' style='fill:rgb(255,255,255)'>O/W ppm</text><text x='1088' y='589' class='s b' style='fill:rgb(255,255,255)'>T °F</text><text x='1168' y='589' class='s b' style='fill:rgb(255,255,255)'>Nota</text><rect x='30' y='600' width='1540' height='20' fill='rgb(244,244,244)'/><text x='38' y='614.0' class='s b' style='font-size:12px'>1</text><text x='78' y='614.0' class='s' style='font-size:12px'>Fluido de pozos</text><text x='308' y='614.0' class='s' style='font-size:12px'>Pozos → manifold A/B → FWKO</text><text x='638' y='614.0' class='s b' style='font-size:12px'>""
    & _t_o1
    & ""</text><text x='768' y='614.0' class='s b' style='font-size:12px'>""
    & _t_w1
    & ""</text><text x='898' y='614.0' class='s' style='font-size:12px'>""
    & _t_bsw1
    & ""</text><text x='988' y='614.0' class='s' style='font-size:12px'>—</text><text x='1088' y='614.0' class='s' style='font-size:12px'>—</text><text x='1168' y='614.0' class='s' style='font-size:11px;fill:rgb(109,110,113)'>agua = libre FWKO + arrastre al TK cabeza</text><text x='38' y='634.5' class='s b' style='font-size:12px'>2</text><text x='78' y='634.5' class='s' style='font-size:12px'>Crudo de FWKO</text><text x='308' y='634.5' class='s' style='font-size:12px'>FWKO A–E → TK cabeza</text><text x='638' y='634.5' class='s b' style='font-size:12px'>""
    & _t_prod
    & ""</text><text x='768' y='634.5' class='s b' style='font-size:12px'>""
    & _t_w2
    & ""</text><text x='898' y='634.5' class='s' style='font-size:12px'>""
    & _t_bfw
    & ""</text><text x='988' y='634.5' class='s' style='font-size:12px'>—</text><text x='1088' y='634.5' class='s' style='font-size:12px'>—</text><text x='1168' y='634.5' class='s' style='font-size:11px;fill:rgb(109,110,113)'>BSW de rebose FWKO</text><rect x='30' y='641' width='1540' height='20' fill='rgb(244,244,244)'/><text x='38' y='655.0' class='s b' style='font-size:12px'>3</text><text x='78' y='655.0' class='s' style='font-size:12px'>Agua libre FWKO</text><text x='308' y='655.0' class='s' style='font-size:12px'>FWKO → Ruhrpumpen → skim</text><text x='638' y='655.0' class='s b' style='font-size:12px'>""
    & _t_o3
    & ""</text><text x='768' y='655.0' class='s b' style='font-size:12px'>""
    & _t_aguafw
    & ""</text><text x='898' y='655.0' class='s' style='font-size:12px'>—</text><text x='988' y='655.0' class='s' style='font-size:12px'>""
    & _t_owfw
VAR _s3 =
    ""</text><text x='1088' y='655.0' class='s' style='font-size:12px'>—</text><text x='1168' y='655.0' class='s' style='font-size:11px;fill:rgb(109,110,113)'>aceite = agua × O/W</text><text x='38' y='675.5' class='s b' style='font-size:12px'>4</text><text x='78' y='675.5' class='s' style='font-size:12px'>Crudo TK cabeza</text><text x='308' y='675.5' class='s' style='font-size:12px'>TK cabeza → Houttuin → HE</text><text x='638' y='675.5' class='s b' style='font-size:12px'>""
    & _t_prod
    & ""</text><text x='768' y='675.5' class='s b' style='font-size:12px'>""
    & _t_w4
    & ""</text><text x='898' y='675.5' class='s' style='font-size:12px'>""
    & _t_btc
    & ""</text><text x='988' y='675.5' class='s' style='font-size:12px'>—</text><text x='1088' y='675.5' class='s' style='font-size:12px'>""
    & _t_tin
    & ""</text><text x='1168' y='675.5' class='s' style='font-size:11px;fill:rgb(109,110,113)'></text><rect x='30' y='682' width='1540' height='20' fill='rgb(244,244,244)'/><text x='38' y='696.0' class='s b' style='font-size:12px'>5</text><text x='78' y='696.0' class='s' style='font-size:12px'>Drenaje TK cabeza</text><text x='308' y='696.0' class='s' style='font-size:12px'>TK cabeza → skim</text><text x='638' y='696.0' class='s b' style='font-size:12px'>—</text><text x='768' y='696.0' class='s b' style='font-size:12px'>""
    & _t_w5
    & ""</text><text x='898' y='696.0' class='s' style='font-size:12px'>—</text><text x='988' y='696.0' class='s' style='font-size:12px'>—</text><text x='1088' y='696.0' class='s' style='font-size:12px'>—</text><text x='1168' y='696.0' class='s' style='font-size:11px;fill:rgb(109,110,113)'>por diferencia (2 − 4)</text><text x='38' y='716.5' class='s b' style='font-size:12px'>6</text><text x='78' y='716.5' class='s' style='font-size:12px'>Natas recuperadas</text><text x='308' y='716.5' class='s' style='font-size:12px'>Skim → carga tratadores</text><text x='638' y='716.5' class='s b' style='font-size:12px'>""
    & _t_natas
    & ""</text><text x='768' y='716.5' class='s b' style='font-size:12px'>—</text><text x='898' y='716.5' class='s' style='font-size:12px'>—</text><text x='988' y='716.5' class='s' style='font-size:12px'>—</text><text x='1088' y='716.5' class='s' style='font-size:12px'>—</text><text x='1168' y='716.5' class='s' style='font-size:11px;fill:rgb(109,110,113)'>recirculación interna</text><rect x='30' y='723' width='1540' height='20' fill='rgb(244,244,244)'/><text x='38' y='737.0' class='s b' style='font-size:12px'>7</text><text x='78' y='737.0' class='s' style='font-size:12px'>Carga tratadores</text><text x='308' y='737.0' class='s' style='font-size:12px'>HE → tratadores ET</text><text x='638' y='737.0' class='s b' style='font-size:12px'>""
    & _t_o7
    & ""</text><text x='768' y='737.0' class='s b' style='font-size:12px'>""
    & _t_w4
    & ""</text><text x='898' y='737.0' class='s' style='font-size:12px'>""
    & _t_btc
    & ""</text><text x='988' y='737.0' class='s' style='font-size:12px'>—</text><text x='1088' y='737.0' class='s' style='font-size:12px'>""
    & _t_tout
    & ""</text><text x='1168' y='737.0' class='s' style='font-size:11px;fill:rgb(109,110,113)'>calentada con vapor</text><text x='38' y='757.5' class='s b' style='font-size:12px'>8</text><text x='78' y='757.5' class='s' style='font-size:12px'>Crudo tratado</text><text x='308' y='757.5' class='s' style='font-size:12px'>Tratadores → TK almacenamiento</text><text x='638' y='757.5' class='s b' style='font-size:12px'>""
    & _t_o7
    & ""</text><text x='768' y='757.5' class='s b' style='font-size:12px'>""
    & _t_w8
    & ""</text><text x='898' y='757.5' class='s' style='font-size:12px'>""
    & _t_btr
    & ""</text><text x='988' y='757.5' class='s' style='font-size:12px'>—</text><text x='1088' y='757.5' class='s' style='font-size:12px'>""
    & _t_tout
    & ""</text><text x='1168' y='757.5' class='s' style='font-size:11px;fill:rgb(109,110,113)'>BSW de rebose tratadores</text><rect x='30' y='764' width='1540' height='20' fill='rgb(244,244,244)'/><text x='38' y='778.0' class='s b' style='font-size:12px'>9</text><text x='78' y='778.0' class='s' style='font-size:12px'>Agua de tratadores</text><text x='308' y='778.0' class='s' style='font-size:12px'>Tratadores → skim</text><text x='638' y='778.0' class='s b' style='font-size:12px'>—</text><text x='768' y='778.0' class='s b' style='font-size:12px'>""
    & _t_w9
    & ""</text><text x='898' y='778.0' class='s' style='font-size:12px'>—</text><text x='988' y='778.0' class='s' style='font-size:12px'>—</text><text x='1088' y='778.0' class='s' style='font-size:12px'>—</text><text x='1168' y='778.0' class='s' style='font-size:11px;fill:rgb(109,110,113)'>por diferencia (7 − 8)</text><text x='38' y='798.5' class='s b' style='font-size:12px'>10</text><text x='78' y='798.5' class='s' style='font-size:12px'>Crudo fiscalizado</text><text x='308' y='798.5' class='s' style='font-size:12px'>TK 0103/0203/0303 → ODL</text><text x='638' y='798.5' class='s b' style='font-size:12px'>""
    & _t_prod
    & ""</text><text x='768' y='798.5' class='s b' style='font-size:12px'>""
    & _t_w10
    & ""</text><text x='898' y='798.5' class='s' style='font-size:12px'>""
    & _t_bswf
    & ""</text><text x='988' y='798.5' class='s' style='font-size:12px'>—</text><text x='1088' y='798.5' class='s' style='font-size:12px'>""
    & _t_tout
    & ""</text><text x='1168' y='798.5' class='s' style='font-size:11px;fill:rgb(109,110,113)'>BSW de laboratorio</text><rect x='30' y='805' width='1540' height='20' fill='rgb(244,244,244)'/><text x='38' y='819.0' class='s b' style='font-size:12px'>11</text><text x='78' y='819.0' class='s' style='font-size:12px'>Agua a flotación</text><text x='308' y='819.0' class='s' style='font-size:12px'>Skim → Flowserve → DAF</text><text x='638' y='819.0' class='s b' style='font-size:12px'>""
    & _t_o11
VAR _s4 =
    ""</text><text x='768' y='819.0' class='s b' style='font-size:12px'>""
    & _t_aguafl
    & ""</text><text x='898' y='819.0' class='s' style='font-size:12px'>—</text><text x='988' y='819.0' class='s' style='font-size:12px'>""
    & _t_owsk
    & ""</text><text x='1088' y='819.0' class='s' style='font-size:12px'>—</text><text x='1168' y='819.0' class='s' style='font-size:11px;fill:rgb(109,110,113)'>medida (agua total trenes)</text><text x='38' y='839.5' class='s b' style='font-size:12px'>12</text><text x='78' y='839.5' class='s' style='font-size:12px'>Agua a otros paquetes</text><text x='308' y='839.5' class='s' style='font-size:12px'>Skim → paquetes / CPF-1</text><text x='638' y='839.5' class='s b' style='font-size:12px'>—</text><text x='768' y='839.5' class='s b' style='font-size:12px'>""
    & _t_w12
    & ""</text><text x='898' y='839.5' class='s' style='font-size:12px'>—</text><text x='988' y='839.5' class='s' style='font-size:12px'>—</text><text x='1088' y='839.5' class='s' style='font-size:12px'>—</text><text x='1168' y='839.5' class='s' style='font-size:11px;fill:rgb(109,110,113)'>por diferencia</text><rect x='30' y='846' width='1540' height='20' fill='rgb(244,244,244)'/><text x='38' y='860.0' class='s b' style='font-size:12px'>13</text><text x='78' y='860.0' class='s' style='font-size:12px'>Agua a inyección</text><text x='308' y='860.0' class='s' style='font-size:12px'>Piscina → PADs</text><text x='638' y='860.0' class='s b' style='font-size:12px'>""
    & _t_o13
    & ""</text><text x='768' y='860.0' class='s b' style='font-size:12px'>""
    & _t_aguafl
    & ""</text><text x='898' y='860.0' class='s' style='font-size:12px'>—</text><text x='988' y='860.0' class='s' style='font-size:12px'>""
    & _t_owpi
    & ""</text><text x='1088' y='860.0' class='s' style='font-size:12px'>—</text><text x='1168' y='860.0' class='s' style='font-size:11px;fill:rgb(109,110,113)'>O/W de piscinas</text></svg>""
VAR _svg = _s0 & _s1 & _s2 & _s3 & _s4
RETURN
    ""data:image/svg+xml;utf8,"" & SUBSTITUTE ( SUBSTITUTE ( _svg, ""%"", ""%25"" ), ""#"", ""%23"" )");
Crear("Calidad_Crudo", "SCADA Crudo SVG", @"// SCADA Crudo SVG · generado automáticamente. Data category = Image URL.
// Usa solo medidas y columnas que ya existen en Tablero_Diario_Rubiales.
VAR _prod = CALCULATE ( [Producción reportada BOPD], REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _natas = CALCULATE ( [Natas skim BOPD], REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _aguafw = CALCULATE ( [Agua FWKO BWPD], REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _corte = CALCULATE ( 100 * DIVIDE ( [Agua FWKO BWPD], [Agua FWKO BWPD] + [Producción reportada BOPD] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _ppmg = CALCULATE ( [PPM rompedor global], REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _ppmgo = CALCULATE ( CALCULATE ( [PPM global objetivo], KEEPFILTERS ( LEFT ( Dim_Sistemas[Producto], 8 ) = ""Rompedor"" ) ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rdgpd = CALCULATE ( [Rompedor directo GPD], REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _bswf = CALCULATE ( [BSW fiscalizado %], REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _meta = CALCULATE ( [Meta BSW %], REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _pap = CALCULATE ( [Puesta a punto h], REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _bfw = CALCULATE ( CALCULATE ( [BSW rebose %], Reboses[Grupo] = ""FWKO"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _btc = CALCULATE ( CALCULATE ( [BSW rebose %], Reboses[Grupo] = ""TANQUES DE CABEZA"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _btr = CALCULATE ( CALCULATE ( [BSW rebose %], Reboses[Grupo] = ""TRATADORES"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rf1_r = CALCULATE ( CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 1"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rf1_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 1"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rf1_st = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 1"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _af1_r = CALCULATE ( CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 1 (AE)"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _af1_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 1 (AE)"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _af1_st = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 1 (AE)"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _bf1 = CALCULATE ( CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE FWKO 1"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _ef1 = CALCULATE ( CALCULATE ( [Emulsión rebose %], Reboses[Equipo] = ""REBOSE FWKO 1"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rf2_r = CALCULATE ( CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 2"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rf2_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 2"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rf2_st = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 2"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _af2_r = CALCULATE ( CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 2 (AE)"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _af2_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 2 (AE)"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _af2_st = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 2 (AE)"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _bf2 = CALCULATE ( CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE FWKO 2"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _ef2 = CALCULATE ( CALCULATE ( [Emulsión rebose %], Reboses[Equipo] = ""REBOSE FWKO 2"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rf3_r = CALCULATE ( CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 3"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rf3_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 3"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rf3_st = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 3"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _af3_r = CALCULATE ( CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 3 (AE)"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _af3_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 3 (AE)"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _af3_st = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 3 (AE)"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _bf3 = CALCULATE ( CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE FWKO 3"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _ef3 = CALCULATE ( CALCULATE ( [Emulsión rebose %], Reboses[Equipo] = ""REBOSE FWKO 3"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rf4_r = CALCULATE ( CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 4"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rf4_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 4"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rf4_st = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 4"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _af4_r = CALCULATE ( CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 4 (AE)"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _af4_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 4 (AE)"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _af4_st = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 4 (AE)"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _bf4 = CALCULATE ( CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE FWKO 4"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _ef4 = CALCULATE ( CALCULATE ( [Emulsión rebose %], Reboses[Equipo] = ""REBOSE FWKO 4"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rf5_r = CALCULATE ( CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 5"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rf5_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 5"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rf5_st = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 5"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _af5_r = CALCULATE ( CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 5 (AE)"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _af5_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA FWKO 5 (AE)"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _af5_st = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 5 (AE)"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _bf5 = CALCULATE ( CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE FWKO 5"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _ef5 = CALCULATE ( CALCULATE ( [Emulsión rebose %], Reboses[Equipo] = ""REBOSE FWKO 5"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rt1_r = CALCULATE ( CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA TANQUE DE CABEZA 1"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rt1_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA TANQUE DE CABEZA 1"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rt1_st = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA TANQUE DE CABEZA 1"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTKCABEZA1w = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Colchón de agua (ft)] ), Tanque[Tanque] = ""TK CABEZA 1"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTKCABEZA1e = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Espesor emulsión (in)] ), Tanque[Tanque] = ""TK CABEZA 1"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTKCABEZA1o = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Columna de crudo (ft)] ), Tanque[Tanque] = ""TK CABEZA 1"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTKCABEZA1n = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Nivel total (ft)] ), Tanque[Tanque] = ""TK CABEZA 1"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _bt1 = CALCULATE ( CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE TK CABEZA 1"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _et1 = CALCULATE ( CALCULATE ( [Emulsión rebose %], Reboses[Equipo] = ""REBOSE TK CABEZA 1"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rtr_r = CALCULATE ( CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA TRATADORES"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rtr_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA TRATADORES"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rtr_st = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA TRATADORES"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rsk_r = CALCULATE ( CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""RECUPERACION SKIM TANK"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rsk_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""RECUPERACION SKIM TANK"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _rsk_st = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""RECUPERACION SKIM TANK"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _e0001 = CALCULATE ( CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE TRATADOR ET 0001"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _m0001 = CALCULATE ( CALCULATE ( [Emulsión rebose %], Reboses[Equipo] = ""REBOSE TRATADOR ET 0001"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _e0101 = CALCULATE ( CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE TRATADOR ET 0101"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _m0101 = CALCULATE ( CALCULATE ( [Emulsión rebose %], Reboses[Equipo] = ""REBOSE TRATADOR ET 0101"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _e0201 = CALCULATE ( CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE TRATADOR ET 0201"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _m0201 = CALCULATE ( CALCULATE ( [Emulsión rebose %], Reboses[Equipo] = ""REBOSE TRATADOR ET 0201"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _e0301 = CALCULATE ( CALCULATE ( [BSW rebose %], Reboses[Equipo] = ""REBOSE TRATADOR ET 0301"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _m0301 = CALCULATE ( CALCULATE ( [Emulsión rebose %], Reboses[Equipo] = ""REBOSE TRATADOR ET 0301"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _ral_r = CALCULATE ( CALCULATE ( [PPM real], Dim_Sistemas[Sistema] = ""ENTRADA ALMACENAMIENTO"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _ral_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio], Dim_Sistemas[Sistema] = ""ENTRADA ALMACENAMIENTO"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _ral_st = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA ALMACENAMIENTO"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTK103w = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Colchón de agua (ft)] ), Tanque[Tanque] = ""TK-103"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTK103e = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Espesor emulsión (in)] ), Tanque[Tanque] = ""TK-103"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTK103o = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Columna de crudo (ft)] ), Tanque[Tanque] = ""TK-103"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTK103n = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Nivel total (ft)] ), Tanque[Tanque] = ""TK-103"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _tk103 = CALCULATE ( CALCULATE ( [BSW fiscalizado %], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = ""TK-103"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _tk103c = CALCULATE ( CALCULATE ( [BSW cliente prom], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = ""TK-103"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _tk103e = CALCULATE ( CALCULATE ( AVERAGE ( tPerfilCrudo[Emulsión (%)] ), Tanque[Tanque] = ""TK-103"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _tk103p = CALCULATE ( CALCULATE ( [Puesta a punto h], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = ""TK-103"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTK203w = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Colchón de agua (ft)] ), Tanque[Tanque] = ""TK-203"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTK203e = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Espesor emulsión (in)] ), Tanque[Tanque] = ""TK-203"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTK203o = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Columna de crudo (ft)] ), Tanque[Tanque] = ""TK-203"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTK203n = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Nivel total (ft)] ), Tanque[Tanque] = ""TK-203"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _tk203 = CALCULATE ( CALCULATE ( [BSW fiscalizado %], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = ""TK-203"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _tk203c = CALCULATE ( CALCULATE ( [BSW cliente prom], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = ""TK-203"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _tk203e = CALCULATE ( CALCULATE ( AVERAGE ( tPerfilCrudo[Emulsión (%)] ), Tanque[Tanque] = ""TK-203"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _tk203p = CALCULATE ( CALCULATE ( [Puesta a punto h], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = ""TK-203"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTK303w = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Colchón de agua (ft)] ), Tanque[Tanque] = ""TK-303"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTK303e = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Espesor emulsión (in)] ), Tanque[Tanque] = ""TK-303"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTK303o = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Columna de crudo (ft)] ), Tanque[Tanque] = ""TK-303"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _iTK303n = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesTanques[Nivel total (ft)] ), Tanque[Tanque] = ""TK-303"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _tk303 = CALCULATE ( CALCULATE ( [BSW fiscalizado %], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = ""TK-303"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _tk303c = CALCULATE ( CALCULATE ( [BSW cliente prom], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = ""TK-303"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _tk303e = CALCULATE ( CALCULATE ( AVERAGE ( tPerfilCrudo[Emulsión (%)] ), Tanque[Tanque] = ""TK-303"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _tk303p = CALCULATE ( CALCULATE ( [Puesta a punto h], REMOVEFILTERS ( Dim_Puntos_Muestra ), Calidad_Crudo[Punto de muestra] = ""TK-303"" ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _temp = CALCULATE ( [Average Temperatura], REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Reboses[Equipo] ), REMOVEFILTERS ( Dim_Sistemas[Sistema] ) )
VAR _hsFWKO1 = ( ISFILTERED ( Reboses[Equipo] ) && NOT ISEMPTY ( FILTER ( VALUES ( Reboses[Equipo] ), Reboses[Equipo] IN { ""REBOSE FWKO 1"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas[Sistema] ), Dim_Sistemas[Sistema] IN { ""ENTRADA FWKO 1"", ""ENTRADA FWKO 1 (AE)"" } ) ) )
VAR _hsFWKO2 = ( ISFILTERED ( Reboses[Equipo] ) && NOT ISEMPTY ( FILTER ( VALUES ( Reboses[Equipo] ), Reboses[Equipo] IN { ""REBOSE FWKO 2"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas[Sistema] ), Dim_Sistemas[Sistema] IN { ""ENTRADA FWKO 2"", ""ENTRADA FWKO 2 (AE)"" } ) ) )
VAR _hsFWKO3 = ( ISFILTERED ( Reboses[Equipo] ) && NOT ISEMPTY ( FILTER ( VALUES ( Reboses[Equipo] ), Reboses[Equipo] IN { ""REBOSE FWKO 3"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas[Sistema] ), Dim_Sistemas[Sistema] IN { ""ENTRADA FWKO 3"", ""ENTRADA FWKO 3 (AE)"" } ) ) )
VAR _hsFWKO4 = ( ISFILTERED ( Reboses[Equipo] ) && NOT ISEMPTY ( FILTER ( VALUES ( Reboses[Equipo] ), Reboses[Equipo] IN { ""REBOSE FWKO 4"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas[Sistema] ), Dim_Sistemas[Sistema] IN { ""ENTRADA FWKO 4"", ""ENTRADA FWKO 4 (AE)"" } ) ) )
VAR _hsFWKO5 = ( ISFILTERED ( Reboses[Equipo] ) && NOT ISEMPTY ( FILTER ( VALUES ( Reboses[Equipo] ), Reboses[Equipo] IN { ""REBOSE FWKO 5"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas[Sistema] ), Dim_Sistemas[Sistema] IN { ""ENTRADA FWKO 5"", ""ENTRADA FWKO 5 (AE)"" } ) ) )
VAR _hsTKCABEZA1 = ( ISFILTERED ( Tanque[Tanque] ) && NOT ISEMPTY ( FILTER ( VALUES ( Tanque[Tanque] ), Tanque[Tanque] IN { ""TK CABEZA 1"" } ) ) ) || ( ISFILTERED ( Reboses[Equipo] ) && NOT ISEMPTY ( FILTER ( VALUES ( Reboses[Equipo] ), Reboses[Equipo] IN { ""REBOSE TK CABEZA 1"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas[Sistema] ), Dim_Sistemas[Sistema] IN { ""ENTRADA TANQUE DE CABEZA 1"" } ) ) )
VAR _hsTKCABEZA2 = ( ISFILTERED ( Tanque[Tanque] ) && NOT ISEMPTY ( FILTER ( VALUES ( Tanque[Tanque] ), Tanque[Tanque] IN { ""TK CABEZA 2"" } ) ) ) || ( ISFILTERED ( Reboses[Equipo] ) && NOT ISEMPTY ( FILTER ( VALUES ( Reboses[Equipo] ), Reboses[Equipo] IN { ""REBOSE TK CABEZA 2"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas[Sistema] ), Dim_Sistemas[Sistema] IN { ""ENTRADA TANQUE DE CABEZA 2"" } ) ) )
VAR _hsET0001 = ( ISFILTERED ( Reboses[Equipo] ) && NOT ISEMPTY ( FILTER ( VALUES ( Reboses[Equipo] ), Reboses[Equipo] IN { ""REBOSE TRATADOR ET 0001"" } ) ) )
VAR _hsET0101 = ( ISFILTERED ( Reboses[Equipo] ) && NOT ISEMPTY ( FILTER ( VALUES ( Reboses[Equipo] ), Reboses[Equipo] IN { ""REBOSE TRATADOR ET 0101"" } ) ) )
VAR _hsET0201 = ( ISFILTERED ( Reboses[Equipo] ) && NOT ISEMPTY ( FILTER ( VALUES ( Reboses[Equipo] ), Reboses[Equipo] IN { ""REBOSE TRATADOR ET 0201"" } ) ) )
VAR _hsET0301 = ( ISFILTERED ( Reboses[Equipo] ) && NOT ISEMPTY ( FILTER ( VALUES ( Reboses[Equipo] ), Reboses[Equipo] IN { ""REBOSE TRATADOR ET 0301"" } ) ) )
VAR _hsET0401 = ( ISFILTERED ( Reboses[Equipo] ) && NOT ISEMPTY ( FILTER ( VALUES ( Reboses[Equipo] ), Reboses[Equipo] IN { ""REBOSE TRATADOR ET 0401"" } ) ) )
VAR _hsET0501 = ( ISFILTERED ( Reboses[Equipo] ) && NOT ISEMPTY ( FILTER ( VALUES ( Reboses[Equipo] ), Reboses[Equipo] IN { ""REBOSE TRATADOR ET 0501"" } ) ) )
VAR _hsTK103 = ( ISFILTERED ( Tanque[Tanque] ) && NOT ISEMPTY ( FILTER ( VALUES ( Tanque[Tanque] ), Tanque[Tanque] IN { ""TK-103"" } ) ) )
VAR _hsTK203 = ( ISFILTERED ( Tanque[Tanque] ) && NOT ISEMPTY ( FILTER ( VALUES ( Tanque[Tanque] ), Tanque[Tanque] IN { ""TK-203"" } ) ) )
VAR _hsTK303 = ( ISFILTERED ( Tanque[Tanque] ) && NOT ISEMPTY ( FILTER ( VALUES ( Tanque[Tanque] ), Tanque[Tanque] IN { ""TK-303"" } ) ) )
VAR _c_af1 = IF ( ISBLANK ( _af1_r ) || ISBLANK ( _af1_o ) || _af1_o = 0, ""nd"", VAR _af1_r_dv = ABS ( _af1_r - _af1_o ) / _af1_o RETURN IF ( _af1_r_dv <= 0.10, ""ok"", IF ( _af1_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_af1_st = IF ( ISBLANK ( _af1_st ), ""nd"", IF ( _af1_st >= 5, ""ok"", IF ( _af1_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_af2 = IF ( ISBLANK ( _af2_r ) || ISBLANK ( _af2_o ) || _af2_o = 0, ""nd"", VAR _af2_r_dv = ABS ( _af2_r - _af2_o ) / _af2_o RETURN IF ( _af2_r_dv <= 0.10, ""ok"", IF ( _af2_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_af2_st = IF ( ISBLANK ( _af2_st ), ""nd"", IF ( _af2_st >= 5, ""ok"", IF ( _af2_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_af3 = IF ( ISBLANK ( _af3_r ) || ISBLANK ( _af3_o ) || _af3_o = 0, ""nd"", VAR _af3_r_dv = ABS ( _af3_r - _af3_o ) / _af3_o RETURN IF ( _af3_r_dv <= 0.10, ""ok"", IF ( _af3_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_af3_st = IF ( ISBLANK ( _af3_st ), ""nd"", IF ( _af3_st >= 5, ""ok"", IF ( _af3_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_af4 = IF ( ISBLANK ( _af4_r ) || ISBLANK ( _af4_o ) || _af4_o = 0, ""nd"", VAR _af4_r_dv = ABS ( _af4_r - _af4_o ) / _af4_o RETURN IF ( _af4_r_dv <= 0.10, ""ok"", IF ( _af4_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_af4_st = IF ( ISBLANK ( _af4_st ), ""nd"", IF ( _af4_st >= 5, ""ok"", IF ( _af4_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_af5 = IF ( ISBLANK ( _af5_r ) || ISBLANK ( _af5_o ) || _af5_o = 0, ""nd"", VAR _af5_r_dv = ABS ( _af5_r - _af5_o ) / _af5_o RETURN IF ( _af5_r_dv <= 0.10, ""ok"", IF ( _af5_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_af5_st = IF ( ISBLANK ( _af5_st ), ""nd"", IF ( _af5_st >= 5, ""ok"", IF ( _af5_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_bf1 = IF ( ISBLANK ( _bf1 ) || ISBLANK ( 25.0 ), ""nd"", IF ( _bf1 <= 0.85 * 25.0, ""ok"", IF ( _bf1 <= 25.0, ""warn"", ""alm"" ) ) )
VAR _c_bf2 = IF ( ISBLANK ( _bf2 ) || ISBLANK ( 25.0 ), ""nd"", IF ( _bf2 <= 0.85 * 25.0, ""ok"", IF ( _bf2 <= 25.0, ""warn"", ""alm"" ) ) )
VAR _c_bf3 = IF ( ISBLANK ( _bf3 ) || ISBLANK ( 25.0 ), ""nd"", IF ( _bf3 <= 0.85 * 25.0, ""ok"", IF ( _bf3 <= 25.0, ""warn"", ""alm"" ) ) )
VAR _c_bf4 = IF ( ISBLANK ( _bf4 ) || ISBLANK ( 25.0 ), ""nd"", IF ( _bf4 <= 0.85 * 25.0, ""ok"", IF ( _bf4 <= 25.0, ""warn"", ""alm"" ) ) )
VAR _c_bf5 = IF ( ISBLANK ( _bf5 ) || ISBLANK ( 25.0 ), ""nd"", IF ( _bf5 <= 0.85 * 25.0, ""ok"", IF ( _bf5 <= 25.0, ""warn"", ""alm"" ) ) )
VAR _c_bfw = IF ( ISBLANK ( _bfw ) || ISBLANK ( 25.0 ), ""nd"", IF ( _bfw <= 0.85 * 25.0, ""ok"", IF ( _bfw <= 25.0, ""warn"", ""alm"" ) ) )
VAR _c_bswf = IF ( ISBLANK ( _bswf ) || ISBLANK ( _meta ), ""nd"", IF ( _bswf <= 0.85 * _meta, ""ok"", IF ( _bswf <= _meta, ""warn"", ""alm"" ) ) )
VAR _c_bt1 = IF ( ISBLANK ( _bt1 ) || ISBLANK ( 8.0 ), ""nd"", IF ( _bt1 <= 0.85 * 8.0, ""ok"", IF ( _bt1 <= 8.0, ""warn"", ""alm"" ) ) )
VAR _c_btc = IF ( ISBLANK ( _btc ) || ISBLANK ( 8.0 ), ""nd"", IF ( _btc <= 0.85 * 8.0, ""ok"", IF ( _btc <= 8.0, ""warn"", ""alm"" ) ) )
VAR _c_btr = IF ( ISBLANK ( _btr ) || ISBLANK ( 1.5 ), ""nd"", IF ( _btr <= 0.85 * 1.5, ""ok"", IF ( _btr <= 1.5, ""warn"", ""alm"" ) ) )
VAR _c_e0001 = IF ( ISBLANK ( _e0001 ) || ISBLANK ( 1.5 ), ""nd"", IF ( _e0001 <= 0.85 * 1.5, ""ok"", IF ( _e0001 <= 1.5, ""warn"", ""alm"" ) ) )
VAR _c_e0101 = IF ( ISBLANK ( _e0101 ) || ISBLANK ( 1.5 ), ""nd"", IF ( _e0101 <= 0.85 * 1.5, ""ok"", IF ( _e0101 <= 1.5, ""warn"", ""alm"" ) ) )
VAR _c_e0201 = IF ( ISBLANK ( _e0201 ) || ISBLANK ( 1.5 ), ""nd"", IF ( _e0201 <= 0.85 * 1.5, ""ok"", IF ( _e0201 <= 1.5, ""warn"", ""alm"" ) ) )
VAR _c_e0301 = IF ( ISBLANK ( _e0301 ) || ISBLANK ( 1.5 ), ""nd"", IF ( _e0301 <= 0.85 * 1.5, ""ok"", IF ( _e0301 <= 1.5, ""warn"", ""alm"" ) ) )
VAR _c_hhsET0001 = IF ( _hsET0001, ""hl"", ""nh"" )
VAR _c_hhsET0101 = IF ( _hsET0101, ""hl"", ""nh"" )
VAR _c_hhsET0201 = IF ( _hsET0201, ""hl"", ""nh"" )
VAR _c_hhsET0301 = IF ( _hsET0301, ""hl"", ""nh"" )
VAR _c_hhsET0401 = IF ( _hsET0401, ""hl"", ""nh"" )
VAR _c_hhsET0501 = IF ( _hsET0501, ""hl"", ""nh"" )
VAR _c_hhsFWKO1 = IF ( _hsFWKO1, ""hl"", ""nh"" )
VAR _c_hhsFWKO2 = IF ( _hsFWKO2, ""hl"", ""nh"" )
VAR _c_hhsFWKO3 = IF ( _hsFWKO3, ""hl"", ""nh"" )
VAR _c_hhsFWKO4 = IF ( _hsFWKO4, ""hl"", ""nh"" )
VAR _c_hhsFWKO5 = IF ( _hsFWKO5, ""hl"", ""nh"" )
VAR _c_hhsTK103 = IF ( _hsTK103, ""hl"", ""nh"" )
VAR _c_hhsTK203 = IF ( _hsTK203, ""hl"", ""nh"" )
VAR _c_hhsTK303 = IF ( _hsTK303, ""hl"", ""nh"" )
VAR _c_hhsTKCABEZA1 = IF ( _hsTKCABEZA1, ""hl"", ""nh"" )
VAR _c_hhsTKCABEZA2 = IF ( _hsTKCABEZA2, ""hl"", ""nh"" )
VAR _c_pap = IF ( ISBLANK ( _pap ) || ISBLANK ( 12 ), ""nd"", IF ( _pap <= 0.85 * 12, ""ok"", IF ( _pap <= 12, ""warn"", ""alm"" ) ) )
VAR _c_ppmg = IF ( ISBLANK ( _ppmg ) || ISBLANK ( _ppmgo ) || _ppmgo = 0, ""nd"", VAR _ppmg_dv = ABS ( _ppmg - _ppmgo ) / _ppmgo RETURN IF ( _ppmg_dv <= 0.10, ""ok"", IF ( _ppmg_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ral = IF ( ISBLANK ( _ral_r ) || ISBLANK ( _ral_o ) || _ral_o = 0, ""nd"", VAR _ral_r_dv = ABS ( _ral_r - _ral_o ) / _ral_o RETURN IF ( _ral_r_dv <= 0.10, ""ok"", IF ( _ral_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ral_st = IF ( ISBLANK ( _ral_st ), ""nd"", IF ( _ral_st >= 5, ""ok"", IF ( _ral_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rf1 = IF ( ISBLANK ( _rf1_r ) || ISBLANK ( _rf1_o ) || _rf1_o = 0, ""nd"", VAR _rf1_r_dv = ABS ( _rf1_r - _rf1_o ) / _rf1_o RETURN IF ( _rf1_r_dv <= 0.10, ""ok"", IF ( _rf1_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rf1_st = IF ( ISBLANK ( _rf1_st ), ""nd"", IF ( _rf1_st >= 5, ""ok"", IF ( _rf1_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rf2 = IF ( ISBLANK ( _rf2_r ) || ISBLANK ( _rf2_o ) || _rf2_o = 0, ""nd"", VAR _rf2_r_dv = ABS ( _rf2_r - _rf2_o ) / _rf2_o RETURN IF ( _rf2_r_dv <= 0.10, ""ok"", IF ( _rf2_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rf2_st = IF ( ISBLANK ( _rf2_st ), ""nd"", IF ( _rf2_st >= 5, ""ok"", IF ( _rf2_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rf3 = IF ( ISBLANK ( _rf3_r ) || ISBLANK ( _rf3_o ) || _rf3_o = 0, ""nd"", VAR _rf3_r_dv = ABS ( _rf3_r - _rf3_o ) / _rf3_o RETURN IF ( _rf3_r_dv <= 0.10, ""ok"", IF ( _rf3_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rf3_st = IF ( ISBLANK ( _rf3_st ), ""nd"", IF ( _rf3_st >= 5, ""ok"", IF ( _rf3_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rf4 = IF ( ISBLANK ( _rf4_r ) || ISBLANK ( _rf4_o ) || _rf4_o = 0, ""nd"", VAR _rf4_r_dv = ABS ( _rf4_r - _rf4_o ) / _rf4_o RETURN IF ( _rf4_r_dv <= 0.10, ""ok"", IF ( _rf4_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rf4_st = IF ( ISBLANK ( _rf4_st ), ""nd"", IF ( _rf4_st >= 5, ""ok"", IF ( _rf4_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rf5 = IF ( ISBLANK ( _rf5_r ) || ISBLANK ( _rf5_o ) || _rf5_o = 0, ""nd"", VAR _rf5_r_dv = ABS ( _rf5_r - _rf5_o ) / _rf5_o RETURN IF ( _rf5_r_dv <= 0.10, ""ok"", IF ( _rf5_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rf5_st = IF ( ISBLANK ( _rf5_st ), ""nd"", IF ( _rf5_st >= 5, ""ok"", IF ( _rf5_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rsk = IF ( ISBLANK ( _rsk_r ) || ISBLANK ( _rsk_o ) || _rsk_o = 0, ""nd"", VAR _rsk_r_dv = ABS ( _rsk_r - _rsk_o ) / _rsk_o RETURN IF ( _rsk_r_dv <= 0.10, ""ok"", IF ( _rsk_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rsk_st = IF ( ISBLANK ( _rsk_st ), ""nd"", IF ( _rsk_st >= 5, ""ok"", IF ( _rsk_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rt1 = IF ( ISBLANK ( _rt1_r ) || ISBLANK ( _rt1_o ) || _rt1_o = 0, ""nd"", VAR _rt1_r_dv = ABS ( _rt1_r - _rt1_o ) / _rt1_o RETURN IF ( _rt1_r_dv <= 0.10, ""ok"", IF ( _rt1_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rt1_st = IF ( ISBLANK ( _rt1_st ), ""nd"", IF ( _rt1_st >= 5, ""ok"", IF ( _rt1_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_rtr = IF ( ISBLANK ( _rtr_r ) || ISBLANK ( _rtr_o ) || _rtr_o = 0, ""nd"", VAR _rtr_r_dv = ABS ( _rtr_r - _rtr_o ) / _rtr_o RETURN IF ( _rtr_r_dv <= 0.10, ""ok"", IF ( _rtr_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_rtr_st = IF ( ISBLANK ( _rtr_st ), ""nd"", IF ( _rtr_st >= 5, ""ok"", IF ( _rtr_st >= 2, ""warn"", ""alm"" ) ) )
VAR _c_tempc = IF ( ISBLANK ( _temp ), ""nd"", IF ( _temp >= 0, ""ok"", IF ( _temp >= 0, ""warn"", ""alm"" ) ) )
VAR _c_tk103 = IF ( ISBLANK ( _tk103 ) || ISBLANK ( _meta ), ""nd"", IF ( _tk103 <= 0.85 * _meta, ""ok"", IF ( _tk103 <= _meta, ""warn"", ""alm"" ) ) )
VAR _c_tk103c = IF ( ISBLANK ( _tk103c ) || ISBLANK ( _meta ), ""nd"", IF ( _tk103c <= 0.85 * _meta, ""ok"", IF ( _tk103c <= _meta, ""warn"", ""alm"" ) ) )
VAR _c_tk103e = IF ( ISBLANK ( _tk103e ), ""nd"", IF ( _tk103e >= 0, ""ok"", IF ( _tk103e >= 0, ""warn"", ""alm"" ) ) )
VAR _c_tk103p = IF ( ISBLANK ( _tk103p ) || ISBLANK ( 12 ), ""nd"", IF ( _tk103p <= 0.85 * 12, ""ok"", IF ( _tk103p <= 12, ""warn"", ""alm"" ) ) )
VAR _c_tk203 = IF ( ISBLANK ( _tk203 ) || ISBLANK ( _meta ), ""nd"", IF ( _tk203 <= 0.85 * _meta, ""ok"", IF ( _tk203 <= _meta, ""warn"", ""alm"" ) ) )
VAR _c_tk203c = IF ( ISBLANK ( _tk203c ) || ISBLANK ( _meta ), ""nd"", IF ( _tk203c <= 0.85 * _meta, ""ok"", IF ( _tk203c <= _meta, ""warn"", ""alm"" ) ) )
VAR _c_tk203e = IF ( ISBLANK ( _tk203e ), ""nd"", IF ( _tk203e >= 0, ""ok"", IF ( _tk203e >= 0, ""warn"", ""alm"" ) ) )
VAR _c_tk203p = IF ( ISBLANK ( _tk203p ) || ISBLANK ( 12 ), ""nd"", IF ( _tk203p <= 0.85 * 12, ""ok"", IF ( _tk203p <= 12, ""warn"", ""alm"" ) ) )
VAR _c_tk303 = IF ( ISBLANK ( _tk303 ) || ISBLANK ( _meta ), ""nd"", IF ( _tk303 <= 0.85 * _meta, ""ok"", IF ( _tk303 <= _meta, ""warn"", ""alm"" ) ) )
VAR _c_tk303c = IF ( ISBLANK ( _tk303c ) || ISBLANK ( _meta ), ""nd"", IF ( _tk303c <= 0.85 * _meta, ""ok"", IF ( _tk303c <= _meta, ""warn"", ""alm"" ) ) )
VAR _c_tk303e = IF ( ISBLANK ( _tk303e ), ""nd"", IF ( _tk303e >= 0, ""ok"", IF ( _tk303e >= 0, ""warn"", ""alm"" ) ) )
VAR _c_tk303p = IF ( ISBLANK ( _tk303p ) || ISBLANK ( 12 ), ""nd"", IF ( _tk303p <= 0.85 * 12, ""ok"", IF ( _tk303p <= 12, ""warn"", ""alm"" ) ) )
VAR _n_iTKCABEZA1hw = IF ( ISBLANK ( _iTKCABEZA1w ) || _iTKCABEZA1w <= 0, 0, MAX ( ROUND ( 157 * MIN ( _iTKCABEZA1w, 32.7 ) / 32.7, 0 ), 2 ) )
VAR _n_iTKCABEZA1he = IF ( ISBLANK ( _iTKCABEZA1e ) || _iTKCABEZA1e <= 0, 0, MAX ( ROUND ( 157 * MIN ( _iTKCABEZA1e, 392.40000000000003 ) / 392.40000000000003, 0 ), 3 ) )
VAR _n_iTKCABEZA1ho = IF ( ISBLANK ( _iTKCABEZA1o ) || _iTKCABEZA1o <= 0, 0, ROUND ( 157 * MIN ( _iTKCABEZA1o, 32.7 ) / 32.7, 0 ) )
VAR _n_iTK103hw = IF ( ISBLANK ( _iTK103w ) || _iTK103w <= 0, 0, MAX ( ROUND ( 157 * MIN ( _iTK103w, 38.1 ) / 38.1, 0 ), 2 ) )
VAR _n_iTK103he = IF ( ISBLANK ( _iTK103e ) || _iTK103e <= 0, 0, MAX ( ROUND ( 157 * MIN ( _iTK103e, 457.20000000000005 ) / 457.20000000000005, 0 ), 3 ) )
VAR _n_iTK103ho = IF ( ISBLANK ( _iTK103o ) || _iTK103o <= 0, 0, ROUND ( 157 * MIN ( _iTK103o, 38.1 ) / 38.1, 0 ) )
VAR _n_iTK203hw = IF ( ISBLANK ( _iTK203w ) || _iTK203w <= 0, 0, MAX ( ROUND ( 157 * MIN ( _iTK203w, 38.1 ) / 38.1, 0 ), 2 ) )
VAR _n_iTK203he = IF ( ISBLANK ( _iTK203e ) || _iTK203e <= 0, 0, MAX ( ROUND ( 157 * MIN ( _iTK203e, 457.20000000000005 ) / 457.20000000000005, 0 ), 3 ) )
VAR _n_iTK203ho = IF ( ISBLANK ( _iTK203o ) || _iTK203o <= 0, 0, ROUND ( 157 * MIN ( _iTK203o, 38.1 ) / 38.1, 0 ) )
VAR _n_iTK303hw = IF ( ISBLANK ( _iTK303w ) || _iTK303w <= 0, 0, MAX ( ROUND ( 157 * MIN ( _iTK303w, 38.1 ) / 38.1, 0 ), 2 ) )
VAR _n_iTK303he = IF ( ISBLANK ( _iTK303e ) || _iTK303e <= 0, 0, MAX ( ROUND ( 157 * MIN ( _iTK303e, 457.20000000000005 ) / 457.20000000000005, 0 ), 3 ) )
VAR _n_iTK303ho = IF ( ISBLANK ( _iTK303o ) || _iTK303o <= 0, 0, ROUND ( 157 * MIN ( _iTK303o, 38.1 ) / 38.1, 0 ) )
VAR _n_ncorte = IF ( ISBLANK ( _corte ) || _corte <= 0, 0, ROUND ( 92 * ( LOG10 ( MAX ( MIN ( _corte, 100 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 100 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_nbfw = IF ( ISBLANK ( _bfw ) || _bfw <= 0, 0, ROUND ( 92 * ( LOG10 ( MAX ( MIN ( _bfw, 100 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 100 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_nbtc = IF ( ISBLANK ( _btc ) || _btc <= 0, 0, ROUND ( 92 * ( LOG10 ( MAX ( MIN ( _btc, 100 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 100 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_nbtr = IF ( ISBLANK ( _btr ) || _btr <= 0, 0, ROUND ( 92 * ( LOG10 ( MAX ( MIN ( _btr, 100 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 100 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_nbswf = IF ( ISBLANK ( _bswf ) || _bswf <= 0, 0, ROUND ( 92 * ( LOG10 ( MAX ( MIN ( _bswf, 100 ), 0.1 ) ) - LOG10 ( 0.1 ) ) / ( LOG10 ( 100 ) - LOG10 ( 0.1 ) ), 0 ) )
VAR _n_al_p = IF ( _c_rf1 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af1 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf2 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af2 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf3 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af3 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf4 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af4 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf5 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af5 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rt1 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rtr IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rsk IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ral IN { ""warn"", ""alm"" }, 1, 0 )
VAR _n_al_s = IF ( _c_rf1_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af1_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf2_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af2_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf3_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af3_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf4_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af4_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rf5_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_af5_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rt1_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rtr_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rsk_st IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_ral_st IN { ""warn"", ""alm"" }, 1, 0 )
VAR _n_al_b = IF ( _c_bf1 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_bf2 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_bf3 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_bf4 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_bf5 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_bt1 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_e0001 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_e0101 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_e0201 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_e0301 IN { ""warn"", ""alm"" }, 1, 0 )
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
VAR _t_ef1 = IF ( ISBLANK ( _ef1 ), ""—"", FORMAT ( _ef1, ""0.0"" ) )
VAR _t_rf2_r = IF ( ISBLANK ( _rf2_r ), ""—"", FORMAT ( _rf2_r, ""0.0"" ) )
VAR _t_af2_r = IF ( ISBLANK ( _af2_r ), ""—"", FORMAT ( _af2_r, ""0.0"" ) )
VAR _t_bf2 = IF ( ISBLANK ( _bf2 ), ""—"", FORMAT ( _bf2, ""0.0"" ) )
VAR _t_ef2 = IF ( ISBLANK ( _ef2 ), ""—"", FORMAT ( _ef2, ""0.0"" ) )
VAR _t_rf3_r = IF ( ISBLANK ( _rf3_r ), ""—"", FORMAT ( _rf3_r, ""0.0"" ) )
VAR _t_af3_r = IF ( ISBLANK ( _af3_r ), ""—"", FORMAT ( _af3_r, ""0.0"" ) )
VAR _t_bf3 = IF ( ISBLANK ( _bf3 ), ""—"", FORMAT ( _bf3, ""0.0"" ) )
VAR _t_ef3 = IF ( ISBLANK ( _ef3 ), ""—"", FORMAT ( _ef3, ""0.0"" ) )
VAR _t_rf4_r = IF ( ISBLANK ( _rf4_r ), ""—"", FORMAT ( _rf4_r, ""0.0"" ) )
VAR _t_af4_r = IF ( ISBLANK ( _af4_r ), ""—"", FORMAT ( _af4_r, ""0.0"" ) )
VAR _t_bf4 = IF ( ISBLANK ( _bf4 ), ""—"", FORMAT ( _bf4, ""0.0"" ) )
VAR _t_ef4 = IF ( ISBLANK ( _ef4 ), ""—"", FORMAT ( _ef4, ""0.0"" ) )
VAR _t_rf5_r = IF ( ISBLANK ( _rf5_r ), ""—"", FORMAT ( _rf5_r, ""0.0"" ) )
VAR _t_af5_r = IF ( ISBLANK ( _af5_r ), ""—"", FORMAT ( _af5_r, ""0.0"" ) )
VAR _t_bf5 = IF ( ISBLANK ( _bf5 ), ""—"", FORMAT ( _bf5, ""0.0"" ) )
VAR _t_ef5 = IF ( ISBLANK ( _ef5 ), ""—"", FORMAT ( _ef5, ""0.0"" ) )
VAR _t_rt1_r = IF ( ISBLANK ( _rt1_r ), ""—"", FORMAT ( _rt1_r, ""0.0"" ) )
VAR _t_iTKCABEZA1n = IF ( ISBLANK ( _iTKCABEZA1n ), ""—"", FORMAT ( _iTKCABEZA1n, ""0.0"" ) )
VAR _t_iTKCABEZA1e = IF ( ISBLANK ( _iTKCABEZA1e ), ""—"", FORMAT ( _iTKCABEZA1e, ""0"" ) )
VAR _t_iTKCABEZA1w = IF ( ISBLANK ( _iTKCABEZA1w ), ""—"", FORMAT ( _iTKCABEZA1w, ""0.0"" ) )
VAR _t_bt1 = IF ( ISBLANK ( _bt1 ), ""—"", FORMAT ( _bt1, ""0.0"" ) )
VAR _t_et1 = IF ( ISBLANK ( _et1 ), ""—"", FORMAT ( _et1, ""0.0"" ) )
VAR _t_rtr_r = IF ( ISBLANK ( _rtr_r ), ""—"", FORMAT ( _rtr_r, ""0.0"" ) )
VAR _t_rsk_r = IF ( ISBLANK ( _rsk_r ), ""—"", FORMAT ( _rsk_r, ""0.0"" ) )
VAR _t_natas = IF ( ISBLANK ( _natas ), ""—"", FORMAT ( _natas, ""#,0"" ) )
VAR _t_e0001 = IF ( ISBLANK ( _e0001 ), ""—"", FORMAT ( _e0001, ""0.0"" ) )
VAR _t_m0001 = IF ( ISBLANK ( _m0001 ), ""—"", FORMAT ( _m0001, ""0.0"" ) )
VAR _t_e0101 = IF ( ISBLANK ( _e0101 ), ""—"", FORMAT ( _e0101, ""0.0"" ) )
VAR _t_m0101 = IF ( ISBLANK ( _m0101 ), ""—"", FORMAT ( _m0101, ""0.0"" ) )
VAR _t_e0201 = IF ( ISBLANK ( _e0201 ), ""—"", FORMAT ( _e0201, ""0.0"" ) )
VAR _t_m0201 = IF ( ISBLANK ( _m0201 ), ""—"", FORMAT ( _m0201, ""0.0"" ) )
VAR _t_e0301 = IF ( ISBLANK ( _e0301 ), ""—"", FORMAT ( _e0301, ""0.0"" ) )
VAR _t_m0301 = IF ( ISBLANK ( _m0301 ), ""—"", FORMAT ( _m0301, ""0.0"" ) )
VAR _t_ral_r = IF ( ISBLANK ( _ral_r ), ""—"", FORMAT ( _ral_r, ""0.0"" ) )
VAR _t_iTK103n = IF ( ISBLANK ( _iTK103n ), ""—"", FORMAT ( _iTK103n, ""0.0"" ) )
VAR _t_iTK103e = IF ( ISBLANK ( _iTK103e ), ""—"", FORMAT ( _iTK103e, ""0"" ) )
VAR _t_iTK103w = IF ( ISBLANK ( _iTK103w ), ""—"", FORMAT ( _iTK103w, ""0.0"" ) )
VAR _t_tk103 = IF ( ISBLANK ( _tk103 ), ""—"", FORMAT ( _tk103, ""0.00"" ) )
VAR _t_tk103c = IF ( ISBLANK ( _tk103c ), ""—"", FORMAT ( _tk103c, ""0.00"" ) )
VAR _t_tk103e = IF ( ISBLANK ( _tk103e ), ""—"", FORMAT ( _tk103e, ""0.00"" ) )
VAR _t_tk103p = IF ( ISBLANK ( _tk103p ), ""—"", FORMAT ( _tk103p, ""0.0"" ) )
VAR _t_iTK203n = IF ( ISBLANK ( _iTK203n ), ""—"", FORMAT ( _iTK203n, ""0.0"" ) )
VAR _t_iTK203e = IF ( ISBLANK ( _iTK203e ), ""—"", FORMAT ( _iTK203e, ""0"" ) )
VAR _t_iTK203w = IF ( ISBLANK ( _iTK203w ), ""—"", FORMAT ( _iTK203w, ""0.0"" ) )
VAR _t_tk203 = IF ( ISBLANK ( _tk203 ), ""—"", FORMAT ( _tk203, ""0.00"" ) )
VAR _t_tk203c = IF ( ISBLANK ( _tk203c ), ""—"", FORMAT ( _tk203c, ""0.00"" ) )
VAR _t_tk203e = IF ( ISBLANK ( _tk203e ), ""—"", FORMAT ( _tk203e, ""0.00"" ) )
VAR _t_tk203p = IF ( ISBLANK ( _tk203p ), ""—"", FORMAT ( _tk203p, ""0.0"" ) )
VAR _t_iTK303n = IF ( ISBLANK ( _iTK303n ), ""—"", FORMAT ( _iTK303n, ""0.0"" ) )
VAR _t_iTK303e = IF ( ISBLANK ( _iTK303e ), ""—"", FORMAT ( _iTK303e, ""0"" ) )
VAR _t_iTK303w = IF ( ISBLANK ( _iTK303w ), ""—"", FORMAT ( _iTK303w, ""0.0"" ) )
VAR _t_tk303 = IF ( ISBLANK ( _tk303 ), ""—"", FORMAT ( _tk303, ""0.00"" ) )
VAR _t_tk303c = IF ( ISBLANK ( _tk303c ), ""—"", FORMAT ( _tk303c, ""0.00"" ) )
VAR _t_tk303e = IF ( ISBLANK ( _tk303e ), ""—"", FORMAT ( _tk303e, ""0.00"" ) )
VAR _t_tk303p = IF ( ISBLANK ( _tk303p ), ""—"", FORMAT ( _tk303p, ""0.0"" ) )
VAR _t_temp = IF ( ISBLANK ( _temp ), ""—"", FORMAT ( _temp, ""0"" ) )
VAR _t_meta = IF ( ISBLANK ( _meta ), ""—"", FORMAT ( _meta, ""0.0"" ) )
VAR _t_bfw = IF ( ISBLANK ( _bfw ), ""—"", FORMAT ( _bfw, ""0.0"" ) )
VAR _t_btc = IF ( ISBLANK ( _btc ), ""—"", FORMAT ( _btc, ""0.0"" ) )
VAR _t_btr = IF ( ISBLANK ( _btr ), ""—"", FORMAT ( _btr, ""0.00"" ) )
VAR _s0 =
    ""<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 1600 900' width='1600' height='900'><style>text{font-family:Segoe UI,Arial,sans-serif;fill:rgb(35,31,32)}.d{fill:rgb(109,110,113)}.s{font-size:11px}.m{font-size:13px}.b{font-weight:600}.l{font-size:16px;font-weight:600}.xl{font-size:24px;font-weight:700}.h{font-size:12px;font-weight:600;letter-spacing:1.5px;fill:rgb(109,110,113)}.eq{fill:rgb(236,237,238);stroke:rgb(88,89,91);stroke-width:1.5}.pn{fill:rgb(255,255,255);stroke:rgb(209,211,212);stroke-width:1}.po{stroke:rgb(170,105,40);stroke-width:6;fill:none}.pw{stroke:rgb(40,122,192);stroke-width:6;fill:none}.pr{stroke:rgb(222,52,52);stroke-width:6;fill:none}.pm{stroke:rgb(150,32,66);stroke-width:6;fill:none}.pk{stroke:rgb(10,10,12);stroke-width:5;fill:none}.pu{stroke:rgb(167,169,172);stroke-width:9;fill:none}.pg{stroke:rgb(140,150,160);stroke-width:6;fill:none}.hot{fill:transparent;cursor:pointer}.hl{stroke:rgb(204,0,0);stroke-width:4;stroke-dasharray:10 5;fill:rgba(204,0,0,.07)}.nh{stroke:none}.pq{stroke:rgb(88,89,91);stroke-width:1.5;fill:none;stroke-dasharray:3 3}.fl{stroke:rgb(255,255,255);stroke-opacity:.8;stroke-width:2;fill:none;stroke-dasharray:5 11;animation:f 1.1s linear infinite}@keyframes f{to{stroke-dashoffset:-16}}@keyframes k{50%{opacity:.2}}.fok{fill:rgb(46,133,64)}.fwarn{fill:rgb(242,169,0)}.falm{fill:rgb(204,0,0);animation:k 1s steps(1) infinite}.fnd{fill:rgb(167,169,172)}.sok{stroke:rgb(46,133,64)}.swarn{stroke:rgb(242,169,0)}.salm{stroke:rgb(204,0,0);animation:k 1s steps(1) infinite}.snd{stroke:rgb(167,169,172)}.tok{fill:rgb(30,120,60)}.twarn{fill:rgb(176,120,0)}.talm{fill:rgb(204,0,0)}.tnd{fill:rgb(109,110,113)}</style><defs><linearGradient id='go' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(150,96,42)'/><stop offset='.62' stop-color='rgb(96,60,28)'/><stop offset='.63' stop-color='rgb(36,92,150)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient><linearGradient id='gt' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(236,237,238)'/><stop offset='.22' stop-color='rgb(236,237,238)'/><stop offset='.23' stop-color='rgb(140,90,38)'/><stop offset='.84' stop-color='rgb(92,58,26)'/><stop offset='.85' stop-color='rgb(30,84,140)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient><linearGradient id='gw' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(236,237,238)'/><stop offset='.2' stop-color='rgb(236,237,238)'/><stop offset='.21' stop-color='rgb(120,100,60)'/><stop offset='.3' stop-color='rgb(120,100,60)'/><stop offset='.31' stop-color='rgb(40,110,170)'/><stop offset='1' stop-color='rgb(22,66,118)'/></linearGradient><linearGradient id='gp' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(50,140,200)'/><stop offset='1' stop-color='rgb(24,74,126)'/></linearGradient></defs><rect width='1600' height='900' fill='rgb(246,246,246)'/><rect x='0' y='0' width='1600' height='88' fill='rgb(255,255,255)'/><rect x='0' y='86' width='1600' height='2' fill='rgb(204,0,0)'/><text x='24' y='36' class='l' style='font-size:20px;letter-spacing:.5px'>DESHIDRATACIÓN DE CRUDO</text><text x='24' y='62' class='m d'>Prueba de campo Rubiales · RD EXP-EB-10079 · AE MC MX 7-4533</text><rect x='560' y='14' width='196' height='58' rx='6' class='pn'/><text x='574' y='33' class='s d'>PRODUCCIÓN REPORTADA</text><text x='574' y='61' class='xl'>""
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
    & ""<tspan class='m d'> GPD</tspan></text><text x='20' y='112' class='h'>MANIFOLD Y FWKO 300-TK-0101/0301</text><text x='20' y='128' class='s d'>5 FWKO · t. residencia 20–30 h</text><rect x='14' y='158' width='72' height='7' rx='2' fill='rgb(167,169,172)'/><rect x='20' y='165' width='7' height='5' fill='rgb(110,60,40)'/><rect x='35' y='165' width='7' height='5' fill='rgb(110,60,40)'/><rect x='50' y='165' width='7' height='5' fill='rgb(110,60,40)'/><rect x='65' y='165' width='7' height='5' fill='rgb(110,60,40)'/><rect x='80' y='165' width='7' height='5' fill='rgb(110,60,40)'/><text x='24' y='153' class='s b'>MANIFOLD 1A</text><rect x='14' y='222' width='72' height='7' rx='2' fill='rgb(167,169,172)'/><rect x='20' y='229' width='7' height='5' fill='rgb(110,60,40)'/><rect x='35' y='229' width='7' height='5' fill='rgb(110,60,40)'/><rect x='50' y='229' width='7' height='5' fill='rgb(110,60,40)'/><rect x='65' y='229' width='7' height='5' fill='rgb(110,60,40)'/><rect x='80' y='229' width='7' height='5' fill='rgb(110,60,40)'/><text x='24' y='217' class='s b'>MANIFOLD 1B</text><path d='M18 170 L18 218' class='pr'/><path d='M18 170 L18 218' class='fl'/><path d='M86 226 L100 226' class='pr'/><path d='M86 226 L100 226' class='fl'/><text x='14' y='300' class='s d'>POZOS</text><text x='14' y='318' class='m b'>""
    & _t_prod
    & ""</text><text x='14' y='332' class='s d'>BOPD</text><text x='14' y='362' class='s d'>Corte agua</text><text x='14' y='378' class='m b'>""
    & _t_corte
    & ""<tspan class='s d'> %</tspan></text><path d='M100 185 L100 617' class='pr'/><text x='140' y='150' class='s b d' text-anchor='middle'>RD</text><text x='184' y='150' class='s b d' text-anchor='middle'>AE</text><path d='M100 185 L215 185' class='pr'/><path d='M100 185 L215 185' class='fl'/><line x1='140' y1='173' x2='140' y2='185' class='pq'/><circle cx='140' cy='163' r='10' class='f""
    & _c_rf1
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M136 158 L145 163 L136 168Z' fill='rgb(246,246,246)'/><text x='140' y='149' class='s d' text-anchor='middle'></text><text x='140' y='202' class='s b t""
    & _c_rf1
    & ""' text-anchor='middle'>""
    & _t_rf1_r
    & ""</text><line x1='184' y1='173' x2='184' y2='185' class='pq'/><circle cx='184' cy='163' r='10' class='f""
    & _c_af1
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M180 158 L189 163 L180 168Z' fill='rgb(246,246,246)'/><text x='184' y='149' class='s d' text-anchor='middle'></text><text x='184' y='202' class='s b t""
    & _c_af1
    & ""' text-anchor='middle'>""
    & _t_af1_r
    & ""</text><path d='M300 219 L300 231' class='pg'/><path d='M212 163 L300 151 L388 163Z' fill='rgb(167,169,172)' stroke='rgb(88,89,91)'/><rect x='215' y='163' width='170' height='56' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><path d='M286 167 h76 v4 h-76 v4 h76' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='218' y1='167' x2='274' y2='219' stroke='rgb(236,237,238)' stroke-width='3' stroke-dasharray='2 2'/><text x='320.4' y='197' class='m b' text-anchor='middle' style='fill:rgb(255,255,255)'>FWKO 1</text><text x='300' y='215' class='s' text-anchor='middle' style='font-size:9px;fill:rgb(255,255,255)'>interfase: sin medición</text><path d='M385 179 L478 179' class='pm'/><path d='M385 179 L478 179' class='fl'/><rect x='392' y='185' width='76' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_bf1
    & ""' stroke-width='2'/><circle cx='459' cy='194' r='4' class='f""
    & _c_bf1
    & ""'/><text x='399' y='198' class='s d'>BSW sal.</text><text x='399' y='212' class='l'>""
    & _t_bf1
    & ""<tspan class='s d'> %</tspan></text><text x='430' y='231' class='s d' text-anchor='middle' style='font-size:10px'>Emul. ""
    & _t_ef1
VAR _s1 =
    "" %</text><path d='M100 293 L215 293' class='pr'/><path d='M100 293 L215 293' class='fl'/><line x1='140' y1='281' x2='140' y2='293' class='pq'/><circle cx='140' cy='271' r='10' class='f""
    & _c_rf2
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M136 266 L145 271 L136 276Z' fill='rgb(246,246,246)'/><text x='140' y='257' class='s d' text-anchor='middle'></text><text x='140' y='310' class='s b t""
    & _c_rf2
    & ""' text-anchor='middle'>""
    & _t_rf2_r
    & ""</text><line x1='184' y1='281' x2='184' y2='293' class='pq'/><circle cx='184' cy='271' r='10' class='f""
    & _c_af2
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M180 266 L189 271 L180 276Z' fill='rgb(246,246,246)'/><text x='184' y='257' class='s d' text-anchor='middle'></text><text x='184' y='310' class='s b t""
    & _c_af2
    & ""' text-anchor='middle'>""
    & _t_af2_r
    & ""</text><path d='M300 327 L300 339' class='pg'/><path d='M212 271 L300 259 L388 271Z' fill='rgb(167,169,172)' stroke='rgb(88,89,91)'/><rect x='215' y='271' width='170' height='56' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><path d='M286 275 h76 v4 h-76 v4 h76' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='218' y1='275' x2='274' y2='327' stroke='rgb(236,237,238)' stroke-width='3' stroke-dasharray='2 2'/><text x='320.4' y='305' class='m b' text-anchor='middle' style='fill:rgb(255,255,255)'>FWKO 2</text><text x='300' y='323' class='s' text-anchor='middle' style='font-size:9px;fill:rgb(255,255,255)'>interfase: sin medición</text><path d='M385 287 L478 287' class='pm'/><path d='M385 287 L478 287' class='fl'/><rect x='392' y='293' width='76' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_bf2
    & ""' stroke-width='2'/><circle cx='459' cy='302' r='4' class='f""
    & _c_bf2
    & ""'/><text x='399' y='306' class='s d'>BSW sal.</text><text x='399' y='320' class='l'>""
    & _t_bf2
    & ""<tspan class='s d'> %</tspan></text><text x='430' y='339' class='s d' text-anchor='middle' style='font-size:10px'>Emul. ""
    & _t_ef2
    & "" %</text><path d='M100 401 L215 401' class='pr'/><path d='M100 401 L215 401' class='fl'/><line x1='140' y1='389' x2='140' y2='401' class='pq'/><circle cx='140' cy='379' r='10' class='f""
    & _c_rf3
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M136 374 L145 379 L136 384Z' fill='rgb(246,246,246)'/><text x='140' y='365' class='s d' text-anchor='middle'></text><text x='140' y='418' class='s b t""
    & _c_rf3
    & ""' text-anchor='middle'>""
    & _t_rf3_r
    & ""</text><line x1='184' y1='389' x2='184' y2='401' class='pq'/><circle cx='184' cy='379' r='10' class='f""
    & _c_af3
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M180 374 L189 379 L180 384Z' fill='rgb(246,246,246)'/><text x='184' y='365' class='s d' text-anchor='middle'></text><text x='184' y='418' class='s b t""
    & _c_af3
    & ""' text-anchor='middle'>""
    & _t_af3_r
    & ""</text><path d='M300 435 L300 447' class='pg'/><path d='M212 379 L300 367 L388 379Z' fill='rgb(167,169,172)' stroke='rgb(88,89,91)'/><rect x='215' y='379' width='170' height='56' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><path d='M286 383 h76 v4 h-76 v4 h76' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='218' y1='383' x2='274' y2='435' stroke='rgb(236,237,238)' stroke-width='3' stroke-dasharray='2 2'/><text x='320.4' y='413' class='m b' text-anchor='middle' style='fill:rgb(255,255,255)'>FWKO 3</text><text x='300' y='431' class='s' text-anchor='middle' style='font-size:9px;fill:rgb(255,255,255)'>interfase: sin medición</text><path d='M385 395 L478 395' class='pm'/><path d='M385 395 L478 395' class='fl'/><rect x='392' y='401' width='76' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_bf3
    & ""' stroke-width='2'/><circle cx='459' cy='410' r='4' class='f""
    & _c_bf3
    & ""'/><text x='399' y='414' class='s d'>BSW sal.</text><text x='399' y='428' class='l'>""
    & _t_bf3
    & ""<tspan class='s d'> %</tspan></text><text x='430' y='447' class='s d' text-anchor='middle' style='font-size:10px'>Emul. ""
    & _t_ef3
VAR _s2 =
    "" %</text><path d='M100 509 L215 509' class='pr'/><path d='M100 509 L215 509' class='fl'/><line x1='140' y1='497' x2='140' y2='509' class='pq'/><circle cx='140' cy='487' r='10' class='f""
    & _c_rf4
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M136 482 L145 487 L136 492Z' fill='rgb(246,246,246)'/><text x='140' y='473' class='s d' text-anchor='middle'></text><text x='140' y='526' class='s b t""
    & _c_rf4
    & ""' text-anchor='middle'>""
    & _t_rf4_r
    & ""</text><line x1='184' y1='497' x2='184' y2='509' class='pq'/><circle cx='184' cy='487' r='10' class='f""
    & _c_af4
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M180 482 L189 487 L180 492Z' fill='rgb(246,246,246)'/><text x='184' y='473' class='s d' text-anchor='middle'></text><text x='184' y='526' class='s b t""
    & _c_af4
    & ""' text-anchor='middle'>""
    & _t_af4_r
    & ""</text><path d='M300 543 L300 555' class='pg'/><path d='M212 487 L300 475 L388 487Z' fill='rgb(167,169,172)' stroke='rgb(88,89,91)'/><rect x='215' y='487' width='170' height='56' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><path d='M286 491 h76 v4 h-76 v4 h76' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='218' y1='491' x2='274' y2='543' stroke='rgb(236,237,238)' stroke-width='3' stroke-dasharray='2 2'/><text x='320.4' y='521' class='m b' text-anchor='middle' style='fill:rgb(255,255,255)'>FWKO 4</text><text x='300' y='539' class='s' text-anchor='middle' style='font-size:9px;fill:rgb(255,255,255)'>interfase: sin medición</text><path d='M385 503 L478 503' class='pm'/><path d='M385 503 L478 503' class='fl'/><rect x='392' y='509' width='76' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_bf4
    & ""' stroke-width='2'/><circle cx='459' cy='518' r='4' class='f""
    & _c_bf4
    & ""'/><text x='399' y='522' class='s d'>BSW sal.</text><text x='399' y='536' class='l'>""
    & _t_bf4
    & ""<tspan class='s d'> %</tspan></text><text x='430' y='555' class='s d' text-anchor='middle' style='font-size:10px'>Emul. ""
    & _t_ef4
    & "" %</text><path d='M100 617 L215 617' class='pr'/><path d='M100 617 L215 617' class='fl'/><line x1='140' y1='605' x2='140' y2='617' class='pq'/><circle cx='140' cy='595' r='10' class='f""
    & _c_rf5
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M136 590 L145 595 L136 600Z' fill='rgb(246,246,246)'/><text x='140' y='581' class='s d' text-anchor='middle'></text><text x='140' y='634' class='s b t""
    & _c_rf5
    & ""' text-anchor='middle'>""
    & _t_rf5_r
    & ""</text><line x1='184' y1='605' x2='184' y2='617' class='pq'/><circle cx='184' cy='595' r='10' class='f""
    & _c_af5
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M180 590 L189 595 L180 600Z' fill='rgb(246,246,246)'/><text x='184' y='581' class='s d' text-anchor='middle'></text><text x='184' y='634' class='s b t""
    & _c_af5
    & ""' text-anchor='middle'>""
    & _t_af5_r
    & ""</text><path d='M300 651 L300 663' class='pg'/><path d='M212 595 L300 583 L388 595Z' fill='rgb(167,169,172)' stroke='rgb(88,89,91)'/><rect x='215' y='595' width='170' height='56' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><path d='M286 599 h76 v4 h-76 v4 h76' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='218' y1='599' x2='274' y2='651' stroke='rgb(236,237,238)' stroke-width='3' stroke-dasharray='2 2'/><text x='320.4' y='629' class='m b' text-anchor='middle' style='fill:rgb(255,255,255)'>FWKO 5</text><text x='300' y='647' class='s' text-anchor='middle' style='font-size:9px;fill:rgb(255,255,255)'>interfase: sin medición</text><path d='M385 611 L478 611' class='pm'/><path d='M385 611 L478 611' class='fl'/><rect x='392' y='617' width='76' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_bf5
    & ""' stroke-width='2'/><circle cx='459' cy='626' r='4' class='f""
    & _c_bf5
    & ""'/><text x='399' y='630' class='s d'>BSW sal.</text><text x='399' y='644' class='l'>""
    & _t_bf5
    & ""<tspan class='s d'> %</tspan></text><text x='430' y='663' class='s d' text-anchor='middle' style='font-size:10px'>Emul. ""
    & _t_ef5
VAR _s3 =
    "" %</text><path d='M478 179 L478 611' class='pm'/><text x='215' y='678' class='s d'>Agua libre → pantalla Tratamiento de agua</text><text x='510' y='112' class='h'>TK DE CABEZA 300-TK-0001</text><text x='510' y='128' class='s d'>t. residencia 3–6 h</text><path d='M478 401 L510 401' class='pm'/><path d='M478 401 L510 401' class='fl'/><path d='M510 235 L510 505' class='pm'/><path d='M510 235 L590 235' class='pm'/><path d='M510 235 L590 235' class='fl'/><line x1='550' y1='223' x2='550' y2='235' class='pq'/><circle cx='550' cy='213' r='10' class='f""
    & _c_rt1
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M546 208 L555 213 L546 218Z' fill='rgb(246,246,246)'/><text x='550' y='199' class='s d' text-anchor='middle'>RD</text><text x='550' y='252' class='s b t""
    & _c_rt1
    & ""' text-anchor='middle'>""
    & _t_rt1_r
    & ""</text><path d='M700 205 L730 205' class='pm'/><path d='M700 205 L730 205' class='fl'/><path d='M590 175 Q645.0 155 700 175 L700 335 L590 335Z' fill='rgb(236,237,238)' stroke='rgb(88,89,91)' stroke-width='1.5'/><g transform='translate(592,334) scale(1,-1)'><rect width='106' height='""
    & FORMAT ( _n_iTKCABEZA1hw, ""0"" )
    & ""' fill='rgb(40,110,180)'/><g transform='translate(0,""
    & FORMAT ( _n_iTKCABEZA1hw, ""0"" )
    & "")'><rect width='106' height='""
    & FORMAT ( _n_iTKCABEZA1he, ""0"" )
    & ""' fill='rgb(196,150,70)'/><g transform='translate(0,""
    & FORMAT ( _n_iTKCABEZA1he, ""0"" )
    & "")'><rect width='106' height='""
    & FORMAT ( _n_iTKCABEZA1ho, ""0"" )
    & ""' fill='rgb(120,78,36)'/><g transform='translate(0,""
    & FORMAT ( _n_iTKCABEZA1ho, ""0"" )
    & "")'></g></g></g></g><text x='645.0' y='159' class='m b' text-anchor='middle'>TK CABEZA 1</text><text x='645.0' y='289' class='s b' text-anchor='middle' style='fill:rgb(255,255,255)'>Nivel ""
    & _t_iTKCABEZA1n
    & "" ft</text><text x='645.0' y='303' class='s' text-anchor='middle' style='fill:rgb(255,236,190)'>Emul. ""
    & _t_iTKCABEZA1e
    & "" in</text><text x='645.0' y='317' class='s' text-anchor='middle' style='fill:rgb(205,228,250)'>Agua ""
    & _t_iTKCABEZA1w
    & "" ft</text><rect x='590' y='343' width='110' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_bt1
    & ""' stroke-width='2'/><circle cx='691' cy='352' r='4' class='f""
    & _c_bt1
    & ""'/><text x='597' y='356' class='s d'>BSW rebose</text><text x='597' y='370' class='l'>""
    & _t_bt1
    & ""<tspan class='s d'> %</tspan></text><text x='645' y='391' class='s d' text-anchor='middle'>Emulsión ""
    & _t_et1
    & "" %</text><path d='M510 505 L590 505' class='pm'/><circle cx='550' cy='483' r='10' fill='rgb(167,169,172)'/><text x='550' y='469' class='s d' text-anchor='middle'>RD</text><path d='M590 445 Q645 425 700 445 L700 605 L590 605Z' fill='rgb(236,237,238)' stroke='rgb(167,169,172)' stroke-width='1.5' stroke-dasharray='5 4'/><text x='645' y='429' class='m b d' text-anchor='middle'>TK CABEZA 2</text><rect x='590' y='445' width='110' height='160' fill='rgb(246,246,246)' fill-opacity='.78'/><rect x='583' y='514' width='124' height='22' rx='3' fill='rgb(109,110,113)'/><text x='645.0' y='529.0' class='s b' text-anchor='middle' style='fill:rgb(255,255,255);font-size:10px'>FUERA DE SERVICIO</text><path d='M730 205 L730 475' class='pm'/><text x='760' y='112' class='h'>CALENTAMIENTO Y TRATADORES ET</text><text x='760' y='128' class='s d'>t. residencia 30–60 min</text><path d='M730 340 L905 340' class='pm'/><path d='M730 340 L905 340' class='fl'/><rect x='735' y='334' width='14' height='12' rx='2' fill='rgb(38,78,190)' stroke='rgb(150,170,230)'/><circle cx='755' cy='340' r='9' fill='rgb(38,78,190)' stroke='rgb(150,170,230)' stroke-width='1.5'/><circle cx='755' cy='340' r='3' fill='rgb(210,220,245)'/><text x='752' y='362' class='s d' text-anchor='middle' style='font-size:10px'>Houttuin</text><line x1='792' y1='328' x2='792' y2='340' class='pq'/><circle cx='792' cy='318' r='10' class='f""
    & _c_rtr
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M788 313 L797 318 L788 323Z' fill='rgb(246,246,246)'/><text x='792' y='304' class='s d' text-anchor='middle'>RD</text><text x='792' y='357' class='s b t""
    & _c_rtr
    & ""' text-anchor='middle'>""
    & _t_rtr_r
    & ""</text><rect x='832' y='329' width='50' height='22' rx='5' fill='rgb(150,220,235)' stroke='rgb(80,140,160)' stroke-width='1.5'/><rect x='827' y='326' width='6' height='28' fill='rgb(120,122,125)'/><rect x='881' y='326' width='6' height='28' fill='rgb(120,122,125)'/><line x1='847' y1='329' x2='847' y2='322' stroke='rgb(120,122,125)' stroke-width='4'/><line x1='867' y1='351' x2='867' y2='358' stroke='rgb(120,122,125)' stroke-width='4'/><text x='857.0' y='374' class='s d' text-anchor='middle' style='font-size:10px'>HE-0002/0402</text><path d='M866 286 V318' stroke='rgb(222,52,52)' stroke-width='2'/><path d='M861 312 L866 322 L871 312Z' fill='rgb(222,52,52)'/><text x='872' y='296' class='s d' style='font-size:10px'>vapor</text><path d='M700 730 L815 730 L815 340' class='pm'/><path d='M700 730 L815 730 L815 340' class='fl'/><path d='M557 708 L630 696 L703 708Z' fill='rgb(167,169,172)' stroke='rgb(88,89,91)'/><rect x='560' y='708' width='140' height='58' fill='url(#gw)' stroke='rgb(88,89,91)' stroke-width='1.5'/><line x1='563' y1='712' x2='609' y2='766' stroke='rgb(236,237,238)' stroke-width='3' stroke-dasharray='2 2'/><text x='646.8' y='735.0' class='m b' text-anchor='middle' style='fill:rgb(255,255,255)'>SKIM</text><text x='646.8' y='752.0' class='s' text-anchor='middle' style='font-size:9px'>400-TK-0101</text><line x1='760' y1='718' x2='760' y2='730' class='pq'/><circle cx='760' cy='708' r='10' class='f""
    & _c_rsk
VAR _s4 =
    ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M756 703 L765 708 L756 713Z' fill='rgb(246,246,246)'/><text x='760' y='694' class='s d' text-anchor='middle'>RD skim</text><text x='760' y='747' class='s b t""
    & _c_rsk
    & ""' text-anchor='middle'>""
    & _t_rsk_r
    & ""</text><text x='420' y='722' class='s d'>Natas recuperadas</text><text x='420' y='740' class='m b'>""
    & _t_natas
    & ""<tspan class='s d'> BOPD</tspan></text><path d='M905 187 L905 407' class='pm'/><path d='M905 187 L1135 187' class='pm'/><path d='M1135 187 L1160 187' class='pu'/><path d='M1135 187 L1160 187' class='pk'/><path d='M905 297 L1135 297' class='pm'/><path d='M1135 297 L1160 297' class='pu'/><path d='M1135 297 L1160 297' class='pk'/><path d='M905 407 L1135 407' class='pm'/><path d='M1135 407 L1160 407' class='pu'/><path d='M1135 407 L1160 407' class='pk'/><path d='M1160 187 L1160 407' class='pu'/><path d='M1160 187 L1160 407' class='pk'/><rect x='955' y='158' width='40' height='8' fill='rgb(120,122,125)'/><rect x='943' y='165' width='64' height='6' fill='rgb(240,220,40)'/><rect x='925' y='170' width='100' height='34' rx='17' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><text x='975.0' y='185.0' class='s b' text-anchor='middle' style='fill:rgb(255,255,255)'>ET-0001</text><rect x='939' y='210' width='72' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_e0001
    & ""' stroke-width='2'/><circle cx='1002' cy='219' r='4' class='f""
    & _c_e0001
    & ""'/><text x='946' y='223' class='s d'>BSW</text><text x='946' y='237' class='l'>""
    & _t_e0001
    & ""<tspan class='s d'> %</tspan></text><text x='975' y='258' class='s d' text-anchor='middle' style='font-size:10px'>Emul. ""
    & _t_m0001
    & "" %</text><rect x='1065' y='158' width='40' height='8' fill='rgb(120,122,125)'/><rect x='1053' y='165' width='64' height='6' fill='rgb(240,220,40)'/><rect x='1035' y='170' width='100' height='34' rx='17' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><text x='1085.0' y='185.0' class='s b' text-anchor='middle' style='fill:rgb(255,255,255)'>ET-0101</text><rect x='1049' y='210' width='72' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_e0101
    & ""' stroke-width='2'/><circle cx='1112' cy='219' r='4' class='f""
    & _c_e0101
    & ""'/><text x='1056' y='223' class='s d'>BSW</text><text x='1056' y='237' class='l'>""
    & _t_e0101
    & ""<tspan class='s d'> %</tspan></text><text x='1085' y='258' class='s d' text-anchor='middle' style='font-size:10px'>Emul. ""
    & _t_m0101
    & "" %</text><rect x='955' y='268' width='40' height='8' fill='rgb(120,122,125)'/><rect x='943' y='275' width='64' height='6' fill='rgb(240,220,40)'/><rect x='925' y='280' width='100' height='34' rx='17' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><text x='975.0' y='295.0' class='s b' text-anchor='middle' style='fill:rgb(255,255,255)'>ET-0201</text><rect x='939' y='320' width='72' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_e0201
    & ""' stroke-width='2'/><circle cx='1002' cy='329' r='4' class='f""
    & _c_e0201
    & ""'/><text x='946' y='333' class='s d'>BSW</text><text x='946' y='347' class='l'>""
    & _t_e0201
    & ""<tspan class='s d'> %</tspan></text><text x='975' y='368' class='s d' text-anchor='middle' style='font-size:10px'>Emul. ""
    & _t_m0201
    & "" %</text><rect x='1065' y='268' width='40' height='8' fill='rgb(120,122,125)'/><rect x='1053' y='275' width='64' height='6' fill='rgb(240,220,40)'/><rect x='1035' y='280' width='100' height='34' rx='17' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><text x='1085.0' y='295.0' class='s b' text-anchor='middle' style='fill:rgb(255,255,255)'>ET-0301</text><rect x='1049' y='320' width='72' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_e0301
    & ""' stroke-width='2'/><circle cx='1112' cy='329' r='4' class='f""
    & _c_e0301
    & ""'/><text x='1056' y='333' class='s d'>BSW</text><text x='1056' y='347' class='l'>""
    & _t_e0301
    & ""<tspan class='s d'> %</tspan></text><text x='1085' y='368' class='s d' text-anchor='middle' style='font-size:10px'>Emul. ""
    & _t_m0301
    & "" %</text><rect x='955' y='378' width='40' height='8' fill='rgb(120,122,125)'/><rect x='943' y='385' width='64' height='6' fill='rgb(240,220,40)'/><rect x='925' y='390' width='100' height='34' rx='17' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><text x='975.0' y='405.0' class='s b' text-anchor='middle' style='fill:rgb(255,255,255)'>ET-0401</text><rect x='921' y='376' width='108' height='90' fill='rgb(246,246,246)' fill-opacity='.78'/><rect x='913' y='410' width='124' height='22' rx='3' fill='rgb(109,110,113)'/><text x='975.0' y='425.0' class='s b' text-anchor='middle' style='fill:rgb(255,255,255);font-size:10px'>FUERA DE LÍNEA</text><rect x='1065' y='378' width='40' height='8' fill='rgb(120,122,125)'/><rect x='1053' y='385' width='64' height='6' fill='rgb(240,220,40)'/><rect x='1035' y='390' width='100' height='34' rx='17' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><text x='1085.0' y='405.0' class='s b' text-anchor='middle' style='fill:rgb(255,255,255)'>ET-0501</text><rect x='1031' y='376' width='108' height='90' fill='rgb(246,246,246)' fill-opacity='.78'/><rect x='1023' y='410' width='124' height='22' rx='3' fill='rgb(109,110,113)'/><text x='1085.0' y='425.0' class='s b' text-anchor='middle' style='fill:rgb(255,255,255);font-size:10px'>FUERA DE LÍNEA</text><text x='1210' y='112' class='h'>ALMACENAMIENTO 300-TK-0103/0203</text><text x='1210' y='150' class='s d'>Crudo tratado (BS&amp;W &lt; 0,5 %) precalienta el FWKO</text><text x='1210' y='166' class='s d'>por el serpentín antes de llegar a almacenamiento.</text><path d='M1160 300 L1190 300 L1190 235 L1530 235' class='pu'/><path d='M1160 300 L1190 300 L1190 235 L1530 235' class='pk'/><path d='M1160 300 L1190 300 L1190 235 L1530 235' class='fl'/><line x1='1175' y1='288' x2='1175' y2='300' class='pq'/><circle cx='1175' cy='278' r='10' class='f""
    & _c_ral
VAR _s5 =
    ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M1171 273 L1180 278 L1171 283Z' fill='rgb(246,246,246)'/><text x='1175' y='264' class='s d' text-anchor='middle'>RD</text><text x='1175' y='317' class='s b t""
    & _c_ral
    & ""' text-anchor='middle'>""
    & _t_ral_r
    & ""</text><path d='M1255 235 L1255 267' class='pu'/><path d='M1255 235 L1255 267' class='pk'/><path d='M1255 437 L1255 595' class='pu'/><path d='M1255 437 L1255 595' class='pk'/><path d='M1210 277 Q1256.0 257 1302 277 L1302 437 L1210 437Z' fill='rgb(236,237,238)' stroke='rgb(88,89,91)' stroke-width='1.5'/><g transform='translate(1212,436) scale(1,-1)'><rect width='88' height='""
    & FORMAT ( _n_iTK103hw, ""0"" )
    & ""' fill='rgb(40,110,180)'/><g transform='translate(0,""
    & FORMAT ( _n_iTK103hw, ""0"" )
    & "")'><rect width='88' height='""
    & FORMAT ( _n_iTK103he, ""0"" )
    & ""' fill='rgb(196,150,70)'/><g transform='translate(0,""
    & FORMAT ( _n_iTK103he, ""0"" )
    & "")'><rect width='88' height='""
    & FORMAT ( _n_iTK103ho, ""0"" )
    & ""' fill='rgb(120,78,36)'/><g transform='translate(0,""
    & FORMAT ( _n_iTK103ho, ""0"" )
    & "")'></g></g></g></g><text x='1256.0' y='291' class='m b' text-anchor='middle'>TK-103</text><text x='1256.0' y='391' class='s b' text-anchor='middle' style='fill:rgb(255,255,255)'>Nivel ""
    & _t_iTK103n
    & "" ft</text><text x='1256.0' y='405' class='s' text-anchor='middle' style='fill:rgb(255,236,190)'>Emul. ""
    & _t_iTK103e
    & "" in</text><text x='1256.0' y='419' class='s' text-anchor='middle' style='fill:rgb(205,228,250)'>Agua ""
    & _t_iTK103w
    & "" ft</text><rect x='1206' y='445' width='100' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tk103
    & ""' stroke-width='2'/><circle cx='1297' cy='454' r='4' class='f""
    & _c_tk103
    & ""'/><text x='1213' y='458' class='s d'>BSW lab.</text><text x='1213' y='472' class='l'>""
    & _t_tk103
    & ""<tspan class='s d'> %</tspan></text><rect x='1206' y='481' width='100' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tk103c
    & ""' stroke-width='2'/><circle cx='1297' cy='490' r='4' class='f""
    & _c_tk103c
    & ""'/><text x='1213' y='494' class='s d'>BSW cliente</text><text x='1213' y='508' class='l'>""
    & _t_tk103c
    & ""<tspan class='s d'> %</tspan></text><rect x='1206' y='517' width='100' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tk103e
    & ""' stroke-width='2'/><circle cx='1297' cy='526' r='4' class='f""
    & _c_tk103e
    & ""'/><text x='1213' y='530' class='s d'>Emulsión</text><text x='1213' y='544' class='l'>""
    & _t_tk103e
VAR _s6 =
    ""<tspan class='s d'> %</tspan></text><rect x='1206' y='553' width='100' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tk103p
    & ""' stroke-width='2'/><circle cx='1297' cy='562' r='4' class='f""
    & _c_tk103p
    & ""'/><text x='1213' y='566' class='s d'>T. fiscalización</text><text x='1213' y='580' class='l'>""
    & _t_tk103p
    & ""<tspan class='s d'> h</tspan></text><path d='M1367 235 L1367 267' class='pu'/><path d='M1367 235 L1367 267' class='pk'/><path d='M1367 437 L1367 595' class='pu'/><path d='M1367 437 L1367 595' class='pk'/><path d='M1322 277 Q1368.0 257 1414 277 L1414 437 L1322 437Z' fill='rgb(236,237,238)' stroke='rgb(88,89,91)' stroke-width='1.5'/><g transform='translate(1324,436) scale(1,-1)'><rect width='88' height='""
    & FORMAT ( _n_iTK203hw, ""0"" )
    & ""' fill='rgb(40,110,180)'/><g transform='translate(0,""
    & FORMAT ( _n_iTK203hw, ""0"" )
    & "")'><rect width='88' height='""
    & FORMAT ( _n_iTK203he, ""0"" )
    & ""' fill='rgb(196,150,70)'/><g transform='translate(0,""
    & FORMAT ( _n_iTK203he, ""0"" )
    & "")'><rect width='88' height='""
    & FORMAT ( _n_iTK203ho, ""0"" )
    & ""' fill='rgb(120,78,36)'/><g transform='translate(0,""
    & FORMAT ( _n_iTK203ho, ""0"" )
    & "")'></g></g></g></g><text x='1368.0' y='291' class='m b' text-anchor='middle'>TK-203</text><text x='1368.0' y='391' class='s b' text-anchor='middle' style='fill:rgb(255,255,255)'>Nivel ""
    & _t_iTK203n
    & "" ft</text><text x='1368.0' y='405' class='s' text-anchor='middle' style='fill:rgb(255,236,190)'>Emul. ""
    & _t_iTK203e
    & "" in</text><text x='1368.0' y='419' class='s' text-anchor='middle' style='fill:rgb(205,228,250)'>Agua ""
    & _t_iTK203w
    & "" ft</text><rect x='1318' y='445' width='100' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tk203
    & ""' stroke-width='2'/><circle cx='1409' cy='454' r='4' class='f""
    & _c_tk203
    & ""'/><text x='1325' y='458' class='s d'>BSW lab.</text><text x='1325' y='472' class='l'>""
    & _t_tk203
    & ""<tspan class='s d'> %</tspan></text><rect x='1318' y='481' width='100' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tk203c
    & ""' stroke-width='2'/><circle cx='1409' cy='490' r='4' class='f""
    & _c_tk203c
    & ""'/><text x='1325' y='494' class='s d'>BSW cliente</text><text x='1325' y='508' class='l'>""
    & _t_tk203c
    & ""<tspan class='s d'> %</tspan></text><rect x='1318' y='517' width='100' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tk203e
    & ""' stroke-width='2'/><circle cx='1409' cy='526' r='4' class='f""
    & _c_tk203e
VAR _s7 =
    ""'/><text x='1325' y='530' class='s d'>Emulsión</text><text x='1325' y='544' class='l'>""
    & _t_tk203e
    & ""<tspan class='s d'> %</tspan></text><rect x='1318' y='553' width='100' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tk203p
    & ""' stroke-width='2'/><circle cx='1409' cy='562' r='4' class='f""
    & _c_tk203p
    & ""'/><text x='1325' y='566' class='s d'>T. fiscalización</text><text x='1325' y='580' class='l'>""
    & _t_tk203p
    & ""<tspan class='s d'> h</tspan></text><path d='M1479 235 L1479 267' class='pu'/><path d='M1479 235 L1479 267' class='pk'/><path d='M1479 437 L1479 595' class='pu'/><path d='M1479 437 L1479 595' class='pk'/><path d='M1434 277 Q1480.0 257 1526 277 L1526 437 L1434 437Z' fill='rgb(236,237,238)' stroke='rgb(88,89,91)' stroke-width='1.5'/><g transform='translate(1436,436) scale(1,-1)'><rect width='88' height='""
    & FORMAT ( _n_iTK303hw, ""0"" )
    & ""' fill='rgb(40,110,180)'/><g transform='translate(0,""
    & FORMAT ( _n_iTK303hw, ""0"" )
    & "")'><rect width='88' height='""
    & FORMAT ( _n_iTK303he, ""0"" )
    & ""' fill='rgb(196,150,70)'/><g transform='translate(0,""
    & FORMAT ( _n_iTK303he, ""0"" )
    & "")'><rect width='88' height='""
    & FORMAT ( _n_iTK303ho, ""0"" )
    & ""' fill='rgb(120,78,36)'/><g transform='translate(0,""
    & FORMAT ( _n_iTK303ho, ""0"" )
    & "")'></g></g></g></g><text x='1480.0' y='291' class='m b' text-anchor='middle'>TK-303</text><text x='1480.0' y='391' class='s b' text-anchor='middle' style='fill:rgb(255,255,255)'>Nivel ""
    & _t_iTK303n
    & "" ft</text><text x='1480.0' y='405' class='s' text-anchor='middle' style='fill:rgb(255,236,190)'>Emul. ""
    & _t_iTK303e
    & "" in</text><text x='1480.0' y='419' class='s' text-anchor='middle' style='fill:rgb(205,228,250)'>Agua ""
    & _t_iTK303w
    & "" ft</text><rect x='1430' y='445' width='100' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tk303
    & ""' stroke-width='2'/><circle cx='1521' cy='454' r='4' class='f""
    & _c_tk303
    & ""'/><text x='1437' y='458' class='s d'>BSW lab.</text><text x='1437' y='472' class='l'>""
    & _t_tk303
    & ""<tspan class='s d'> %</tspan></text><rect x='1430' y='481' width='100' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tk303c
    & ""' stroke-width='2'/><circle cx='1521' cy='490' r='4' class='f""
    & _c_tk303c
    & ""'/><text x='1437' y='494' class='s d'>BSW cliente</text><text x='1437' y='508' class='l'>""
    & _t_tk303c
    & ""<tspan class='s d'> %</tspan></text><rect x='1430' y='517' width='100' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tk303e
VAR _s8 =
    ""' stroke-width='2'/><circle cx='1521' cy='526' r='4' class='f""
    & _c_tk303e
    & ""'/><text x='1437' y='530' class='s d'>Emulsión</text><text x='1437' y='544' class='l'>""
    & _t_tk303e
    & ""<tspan class='s d'> %</tspan></text><rect x='1430' y='553' width='100' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tk303p
    & ""' stroke-width='2'/><circle cx='1521' cy='562' r='4' class='f""
    & _c_tk303p
    & ""'/><text x='1437' y='566' class='s d'>T. fiscalización</text><text x='1437' y='580' class='l'>""
    & _t_tk303p
    & ""<tspan class='s d'> h</tspan></text><path d='M1255 595 L1560 595' class='pu'/><path d='M1255 595 L1560 595' class='pk'/><path d='M1255 595 L1560 595' class='fl'/><path d='M1560 583 L1584 595 L1560 607Z' fill='rgb(10,10,12)' stroke='rgb(167,169,172)'/><text x='1580' y='625' class='h' text-anchor='end'>→ ESTACIÓN DE BOMBEO RUBIALES</text><rect x='1210' y='637' width='86' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tempc
    & ""' stroke-width='2'/><circle cx='1287' cy='646' r='4' class='f""
    & _c_tempc
    & ""'/><text x='1217' y='650' class='s d'>Temp. TK</text><text x='1217' y='664' class='l'>""
    & _t_temp
    & ""<tspan class='s d'> °F</tspan></text><rect x='1305' y='637' width='200' height='40' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_bswf
    & ""' stroke-width='2'/><circle cx='1496' cy='646' r='4' class='f""
    & _c_bswf
    & ""'/><text x='1312' y='650' class='s d'>BSW fiscalizado · meta ≤ ""
    & _t_meta
    & "" %</text><text x='1312' y='670' class='l'>""
    & _t_bswf
    & ""<tspan class='s d'> %</tspan></text><path d='M24 812 h26' class='pr'/><text x='58' y='816' class='s d'>Crudo BS&amp;W &gt; 80 % (manifold)</text><path d='M254 812 h26' class='pm'/><text x='288' y='816' class='s d'>Crudo en tratamiento</text><path d='M484 812 h26' class='pu'/><path d='M484 812 h26' class='pk'/><text x='518' y='816' class='s d'>Crudo tratado &lt; 0,5 %</text><rect x='820' y='700' width='520' height='186' rx='6' class='pn'/><text x='834' y='722' class='h'>PERFIL DE DESHIDRATACIÓN · BSW % (ESCALA LOG)</text><line x1='874' x2='1326' y1='860' y2='860' stroke='rgb(209,211,212)'/><text x='870' y='864.0' class='s d' text-anchor='end'>0,1</text><line x1='874' x2='1326' y1='821' y2='821' stroke='rgb(209,211,212)'/><text x='870' y='825.3333333333334' class='s d' text-anchor='end'>1</text><line x1='874' x2='1326' y1='783' y2='783' stroke='rgb(209,211,212)'/><text x='870' y='786.6666666666666' class='s d' text-anchor='end'>10</text><line x1='874' x2='1326' y1='744' y2='744' stroke='rgb(209,211,212)'/><text x='870' y='748.0' class='s d' text-anchor='end'>100</text><line x1='874' x2='1326' y1='833' y2='833' stroke='rgb(204,0,0)' stroke-dasharray='6 4'/><text x='1326' y='722' class='s talm' text-anchor='end'>- - meta 0,5 %</text><g transform='translate(898,860) scale(1,-1)'><rect x='0' y='0' width='53' height='""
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
VAR _s9 =
    ""' rx='3' class='f""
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
    & ""</text><text x='1404' y='753' class='s d'>Bombas fuera de ±10 % (de 14)</text><text x='1370' y='788' class='l b talm'>""
    & FORMAT ( _n_al_s, ""0"" )
    & ""</text><text x='1404' y='787' class='s d'>Puntos con stock &lt; 5 d</text><text x='1370' y='822' class='l b talm'>""
    & FORMAT ( _n_al_b, ""0"" )
    & ""</text><text x='1404' y='821' class='s d'>Etapas con BSW alto</text><text x='1370' y='856' class='l b talm'>""
    & FORMAT ( _n_al_t, ""0"" )
    & ""</text><text x='1404' y='855' class='s d'>Tanques > meta BSW</text><circle cx='24' cy='880' r='6' class='fok'/><text x='36' y='884' class='s d'>En rango / objetivo ±10 %</text><circle cx='199' cy='880' r='6' class='fwarn'/><text x='211' y='884' class='s d'>Atención</text><circle cx='374' cy='880' r='6' class='falm'/><text x='386' y='884' class='s d'>Alarma</text><circle cx='549' cy='880' r='6' class='fnd'/><text x='561' y='884' class='s d'>Sin dato</text><text x='24' y='848' class='s d'>Ref. BSW por etapa (propuesta): FWKO ≤ 25 % · TK cabeza ≤ 8 % · tratadores ≤ 1,5 % · fiscal ≤ 0,5 % · t. residencia total ≈ 37 h</text><text x='24' y='864' class='s d'>Bomba: verde = ppm real dentro de ±10 % del objetivo · amarillo = 10–25 % · rojo intermitente = > 25 %</text><rect class='hot ""
    & _c_hhsFWKO1
    & ""' data-eq='FWKO 1' x='106' y='139' width='370' height='98' rx='8'/><rect class='hot ""
    & _c_hhsFWKO2
    & ""' data-eq='FWKO 2' x='106' y='247' width='370' height='98' rx='8'/><rect class='hot ""
    & _c_hhsFWKO3
    & ""' data-eq='FWKO 3' x='106' y='355' width='370' height='98' rx='8'/><rect class='hot ""
    & _c_hhsFWKO4
    & ""' data-eq='FWKO 4' x='106' y='463' width='370' height='98' rx='8'/><rect class='hot ""
    & _c_hhsFWKO5
VAR _s10 =
    ""' data-eq='FWKO 5' x='106' y='571' width='370' height='98' rx='8'/><rect class='hot ""
    & _c_hhsTKCABEZA1
    & ""' data-eq='TK CABEZA 1' x='530' y='139' width='182' height='262' rx='8'/><rect class='hot ""
    & _c_hhsTKCABEZA2
    & ""' data-eq='TK CABEZA 2' x='530' y='409' width='182' height='262' rx='8'/><rect class='hot ""
    & _c_hhsET0001
    & ""' data-eq='ET-0001' x='917' y='154' width='116' height='112' rx='8'/><rect class='hot ""
    & _c_hhsET0101
    & ""' data-eq='ET-0101' x='1027' y='154' width='116' height='112' rx='8'/><rect class='hot ""
    & _c_hhsET0201
    & ""' data-eq='ET-0201' x='917' y='264' width='116' height='112' rx='8'/><rect class='hot ""
    & _c_hhsET0301
    & ""' data-eq='ET-0301' x='1027' y='264' width='116' height='112' rx='8'/><rect class='hot ""
    & _c_hhsET0401
    & ""' data-eq='ET-0401' x='917' y='374' width='116' height='112' rx='8'/><rect class='hot ""
    & _c_hhsET0501
    & ""' data-eq='ET-0501' x='1027' y='374' width='116' height='112' rx='8'/><rect class='hot ""
    & _c_hhsTK103
    & ""' data-eq='TK-103' x='1202' y='258' width='108' height='334' rx='8'/><rect class='hot ""
    & _c_hhsTK203
    & ""' data-eq='TK-203' x='1314' y='258' width='108' height='334' rx='8'/><rect class='hot ""
    & _c_hhsTK303
    & ""' data-eq='TK-303' x='1426' y='258' width='108' height='334' rx='8'/></svg>""
VAR _svg = _s0 & _s1 & _s2 & _s3 & _s4 & _s5 & _s6 & _s7 & _s8 & _s9 & _s10
RETURN
    ""data:image/svg+xml;utf8,"" & SUBSTITUTE ( SUBSTITUTE ( _svg, ""%"", ""%25"" ), ""#"", ""%23"" )");
Crear("Calidad_Agua", "SCADA Agua SVG", @"// SCADA Agua SVG · generado automáticamente. Data category = Image URL.
// Usa solo medidas y columnas que ya existen en Tablero_Diario_Rubiales.
VAR _aguafw = CALCULATE ( [Agua FWKO BWPD], REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _aguafl = CALCULATE ( [Agua a flotación BWPD], REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ret_n = CALCULATE ( [N° retrolavados], REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ret_rec = CALCULATE ( [Recuperación ΔP %], REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _dp_sp = CALCULATE ( [Setpoint retrolavado psi], REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _dp_a = CALCULATE ( [ΔP antes promedio psi], REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _dp_d = CALCULATE ( [ΔP después promedio psi], REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ow_in = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""ENTRADA FWKO"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ow_fw = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""FWKO"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ow_sk = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""SKIM TANKS"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ow_tr = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""TRENES DE FLOTACIÓN"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ow_fi = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""FILTROS"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ow_pi = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Grupo] = ""PISCINAS"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _rem = CALCULATE ( [Remoción O/W %], REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ri1_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 1 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ri1_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 1 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ro1_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 1 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ro1_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 1 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _q1 = CALCULATE ( CALCULATE ( AVERAGEX ( VALUES ( Produccion_Agua[Fecha] ), CALCULATE ( SUM ( Produccion_Agua[Valor] ) ) ), Produccion_Agua[Corriente] = ""Agua FWKO 1"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ow1 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA AGUA FWKO 1"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ri2_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 2 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ri2_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 2 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ro2_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 2 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ro2_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 2 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _q2 = CALCULATE ( CALCULATE ( AVERAGEX ( VALUES ( Produccion_Agua[Fecha] ), CALCULATE ( SUM ( Produccion_Agua[Valor] ) ) ), Produccion_Agua[Corriente] = ""Agua FWKO 2"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ow2 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA AGUA FWKO 2"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ri3_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 3 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ri3_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 3 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ro3_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 3 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ro3_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 3 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _q3 = CALCULATE ( CALCULATE ( AVERAGEX ( VALUES ( Produccion_Agua[Fecha] ), CALCULATE ( SUM ( Produccion_Agua[Valor] ) ) ), Produccion_Agua[Corriente] = ""Agua FWKO 3"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ow3 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA AGUA FWKO 3"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ri4_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 4 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ri4_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 4 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ro4_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 4 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ro4_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 4 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _q4 = CALCULATE ( CALCULATE ( AVERAGEX ( VALUES ( Produccion_Agua[Fecha] ), CALCULATE ( SUM ( Produccion_Agua[Valor] ) ) ), Produccion_Agua[Corriente] = ""Agua FWKO 4"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ow4 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA AGUA FWKO 4"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ri5_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 5 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ri5_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""ENTRADA FWKO 5 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ro5_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 5 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ro5_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""SALIDA FWKO 5 (RI)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _q5 = CALCULATE ( CALCULATE ( AVERAGEX ( VALUES ( Produccion_Agua[Fecha] ), CALCULATE ( SUM ( Produccion_Agua[Valor] ) ) ), Produccion_Agua[Corriente] = ""Agua FWKO 5"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _ow5 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA AGUA FWKO 5"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM1l = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Altura de lodos (ft)] ), Tanque[Tanque] = ""SKIM 1"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM1a = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Agua útil (ft)] ), Tanque[Tanque] = ""SKIM 1"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM1e = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Emulsión (in)] ), Tanque[Tanque] = ""SKIM 1"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM1o = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Aceite libre (in)] ), Tanque[Tanque] = ""SKIM 1"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _sk1 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SKIM 1"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM2l = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Altura de lodos (ft)] ), Tanque[Tanque] = ""SKIM 2"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM2a = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Agua útil (ft)] ), Tanque[Tanque] = ""SKIM 2"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM2e = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Emulsión (in)] ), Tanque[Tanque] = ""SKIM 2"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM2o = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Aceite libre (in)] ), Tanque[Tanque] = ""SKIM 2"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _sk2 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SKIM 2"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM3l = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Altura de lodos (ft)] ), Tanque[Tanque] = ""SKIM 3"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM3a = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Agua útil (ft)] ), Tanque[Tanque] = ""SKIM 3"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM3e = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Emulsión (in)] ), Tanque[Tanque] = ""SKIM 3"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM3o = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Aceite libre (in)] ), Tanque[Tanque] = ""SKIM 3"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _sk3 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SKIM 3"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM4l = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Altura de lodos (ft)] ), Tanque[Tanque] = ""SKIM 4"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM4a = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Agua útil (ft)] ), Tanque[Tanque] = ""SKIM 4"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM4e = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Emulsión (in)] ), Tanque[Tanque] = ""SKIM 4"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _kSKIM4o = CALCULATE ( CALCULATE ( AVERAGE ( tInterfasesSkim[Aceite libre (in)] ), Tanque[Tanque] = ""SKIM 4"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _sk4 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SKIM 4"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl15_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 15 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl15_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 15 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl15_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 15 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl15_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 15 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co15_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 15 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co15_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 15 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _tr15 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 15"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl16_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 16 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl16_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 16 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl16_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 16 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl16_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 16 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co16_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 16 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co16_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 16 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _tr16 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 16"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl17_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 17 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl17_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 17 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl17_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 17 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl17_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 17 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co17_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 17 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co17_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 17 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _tr17 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 17"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl18_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 18 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl18_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 18 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl18_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 18 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl18_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 18 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co18_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 18 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co18_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 18 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _tr18 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 18"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl19_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 19 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl19_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 19 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl19_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 19 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl19_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 19 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co19_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 19 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co19_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 19 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _tr19 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 19"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl20_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 20 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl20_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 20 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl20_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 20 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl20_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 20 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co20_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 20 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co20_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 20 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _tr20 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 20"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl21_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 21 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl21_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 21 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl21_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 21 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl21_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 21 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co21_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 21 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co21_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 21 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _tr21 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 21"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl22_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 22 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl22_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 22 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl22_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 22 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl22_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 22 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co22_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 22 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co22_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 22 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _tr22 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 22"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl23_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 23 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _cl23_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 23 (CL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl23_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 23 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _fl23_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 23 (FL)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co23_r = CALCULATE ( CALCULATE ( [PPM real (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 23 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _co23_o = CALCULATE ( CALCULATE ( [PPM objetivo promedio (agua)], Dim_Sistemas_Agua[Sistema] = ""TREN 23 (CO)"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _tr23 = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""SALIDA TREN 23"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _nt14 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 14"", ""FILTRO B TREN 14"", ""FILTRO C TREN 14"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _rc14 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 14"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _nt15 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 15"", ""FILTRO B TREN 15"", ""FILTRO C TREN 15"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _rc15 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 15"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _nt16 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 16"", ""FILTRO B TREN 16"", ""FILTRO C TREN 16"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _rc16 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 16"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _nt17 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 17"", ""FILTRO B TREN 17"", ""FILTRO C TREN 17"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _rc17 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 17"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _nt18 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 18"", ""FILTRO B TREN 18"", ""FILTRO C TREN 18"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _rc18 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 18"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _nt19 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 19"", ""FILTRO B TREN 19"", ""FILTRO C TREN 19"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _rc19 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 19"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _nt20 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 20"", ""FILTRO B TREN 20"", ""FILTRO C TREN 20"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _rc20 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 20"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _nt21 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 21"", ""FILTRO B TREN 21"", ""FILTRO C TREN 21"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _rc21 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Tren] = ""TREN 21"" ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _p0ow = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0002"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _p0ss = CALCULATE ( CALCULATE ( [SST promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0002"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _p0ph = CALCULATE ( CALCULATE ( [pH promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0002"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _p1ow = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0004"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _p1ss = CALCULATE ( CALCULATE ( [SST promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0004"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _p1ph = CALCULATE ( CALCULATE ( [pH promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0004"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _p2ow = CALCULATE ( CALCULATE ( [O/W promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0005"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _p2ss = CALCULATE ( CALCULATE ( [SST promedio ppm], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0005"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _p2nt = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""PISCINA 0005"" } ), REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _dp_hi = CALCULATE ( 1.3 * [Setpoint retrolavado psi], REMOVEFILTERS ( Dim_Muestras_Agua[Equipo muestra] ), REMOVEFILTERS ( Tanque[Tanque] ), REMOVEFILTERS ( Dim_Sistemas_Agua[Sistema] ) )
VAR _hsFWKO1 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""FWKO 1"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas_Agua[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas_Agua[Sistema] ), Dim_Sistemas_Agua[Sistema] IN { ""ENTRADA FWKO 1 (RI)"", ""SALIDA FWKO 1 (RI)"" } ) ) )
VAR _hsFWKO2 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""FWKO 2"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas_Agua[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas_Agua[Sistema] ), Dim_Sistemas_Agua[Sistema] IN { ""ENTRADA FWKO 2 (RI)"", ""SALIDA FWKO 2 (RI)"" } ) ) )
VAR _hsFWKO3 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""FWKO 3"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas_Agua[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas_Agua[Sistema] ), Dim_Sistemas_Agua[Sistema] IN { ""ENTRADA FWKO 3 (RI)"", ""SALIDA FWKO 3 (RI)"" } ) ) )
VAR _hsFWKO4 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""FWKO 4"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas_Agua[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas_Agua[Sistema] ), Dim_Sistemas_Agua[Sistema] IN { ""ENTRADA FWKO 4 (RI)"", ""SALIDA FWKO 4 (RI)"" } ) ) )
VAR _hsFWKO5 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""FWKO 5"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas_Agua[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas_Agua[Sistema] ), Dim_Sistemas_Agua[Sistema] IN { ""ENTRADA FWKO 5 (RI)"", ""SALIDA FWKO 5 (RI)"" } ) ) )
VAR _hsSKIM1 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""SKIM 1"" } ) ) ) || ( ISFILTERED ( Tanque[Tanque] ) && NOT ISEMPTY ( FILTER ( VALUES ( Tanque[Tanque] ), Tanque[Tanque] IN { ""SKIM 1"" } ) ) )
VAR _hsSKIM2 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""SKIM 2"" } ) ) ) || ( ISFILTERED ( Tanque[Tanque] ) && NOT ISEMPTY ( FILTER ( VALUES ( Tanque[Tanque] ), Tanque[Tanque] IN { ""SKIM 2"" } ) ) )
VAR _hsSKIM3 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""SKIM 3"" } ) ) ) || ( ISFILTERED ( Tanque[Tanque] ) && NOT ISEMPTY ( FILTER ( VALUES ( Tanque[Tanque] ), Tanque[Tanque] IN { ""SKIM 3"" } ) ) )
VAR _hsSKIM4 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""SKIM 4"" } ) ) ) || ( ISFILTERED ( Tanque[Tanque] ) && NOT ISEMPTY ( FILTER ( VALUES ( Tanque[Tanque] ), Tanque[Tanque] IN { ""SKIM 4"" } ) ) )
VAR _hsTREN15 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""TREN 15"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas_Agua[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas_Agua[Sistema] ), Dim_Sistemas_Agua[Sistema] IN { ""TREN 15 (CO)"", ""TREN 15 (FL)"", ""TREN 15 (CL)"" } ) ) )
VAR _hsTREN16 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""TREN 16"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas_Agua[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas_Agua[Sistema] ), Dim_Sistemas_Agua[Sistema] IN { ""TREN 16 (CO)"", ""TREN 16 (FL)"", ""TREN 16 (CL)"" } ) ) )
VAR _hsTREN17 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""TREN 17"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas_Agua[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas_Agua[Sistema] ), Dim_Sistemas_Agua[Sistema] IN { ""TREN 17 (CO)"", ""TREN 17 (FL)"", ""TREN 17 (CL)"" } ) ) )
VAR _hsTREN18 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""TREN 18"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas_Agua[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas_Agua[Sistema] ), Dim_Sistemas_Agua[Sistema] IN { ""TREN 18 (CO)"", ""TREN 18 (FL)"", ""TREN 18 (CL)"" } ) ) )
VAR _hsTREN19 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""TREN 19"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas_Agua[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas_Agua[Sistema] ), Dim_Sistemas_Agua[Sistema] IN { ""TREN 19 (CO)"", ""TREN 19 (FL)"", ""TREN 19 (CL)"" } ) ) )
VAR _hsTREN20 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""TREN 20"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas_Agua[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas_Agua[Sistema] ), Dim_Sistemas_Agua[Sistema] IN { ""TREN 20 (CO)"", ""TREN 20 (FL)"", ""TREN 20 (CL)"" } ) ) )
VAR _hsTREN21 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""TREN 21"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas_Agua[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas_Agua[Sistema] ), Dim_Sistemas_Agua[Sistema] IN { ""TREN 21 (CO)"", ""TREN 21 (FL)"", ""TREN 21 (CL)"" } ) ) )
VAR _hsTREN22 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""TREN 22"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas_Agua[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas_Agua[Sistema] ), Dim_Sistemas_Agua[Sistema] IN { ""TREN 22 (CO)"", ""TREN 22 (FL)"", ""TREN 22 (CL)"" } ) ) )
VAR _hsTREN23 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""TREN 23"" } ) ) ) || ( ISFILTERED ( Dim_Sistemas_Agua[Sistema] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Sistemas_Agua[Sistema] ), Dim_Sistemas_Agua[Sistema] IN { ""TREN 23 (CO)"", ""TREN 23 (FL)"", ""TREN 23 (CL)"" } ) ) )
VAR _hsFILTROSTREN14 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""FILTRO A TREN 14"", ""FILTRO B TREN 14"", ""FILTRO C TREN 14"" } ) ) )
VAR _hsFILTROSTREN15 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""FILTRO A TREN 15"", ""FILTRO B TREN 15"", ""FILTRO C TREN 15"" } ) ) )
VAR _hsFILTROSTREN16 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""FILTRO A TREN 16"", ""FILTRO B TREN 16"", ""FILTRO C TREN 16"" } ) ) )
VAR _hsFILTROSTREN17 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""FILTRO A TREN 17"", ""FILTRO B TREN 17"", ""FILTRO C TREN 17"" } ) ) )
VAR _hsFILTROSTREN18 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""FILTRO A TREN 18"", ""FILTRO B TREN 18"", ""FILTRO C TREN 18"" } ) ) )
VAR _hsFILTROSTREN19 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""FILTRO A TREN 19"", ""FILTRO B TREN 19"", ""FILTRO C TREN 19"" } ) ) )
VAR _hsFILTROSTREN20 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""FILTRO A TREN 20"", ""FILTRO B TREN 20"", ""FILTRO C TREN 20"" } ) ) )
VAR _hsFILTROSTREN21 = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""FILTRO A TREN 21"", ""FILTRO B TREN 21"", ""FILTRO C TREN 21"" } ) ) )
VAR _hsPISCINA0002Vertimiento = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""PISCINA 0002"" } ) ) )
VAR _hsPISCINA0004Vertimiento = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""PISCINA 0004"" } ) ) )
VAR _hsPISCINA0005Inyección = ( ISFILTERED ( Dim_Muestras_Agua[Equipo muestra] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Muestras_Agua[Equipo muestra] ), Dim_Muestras_Agua[Equipo muestra] IN { ""PISCINA 0005"" } ) ) )
VAR _c_cl15 = IF ( ISBLANK ( _cl15_r ) || ISBLANK ( _cl15_o ) || _cl15_o = 0, ""nd"", VAR _cl15_r_dv = ABS ( _cl15_r - _cl15_o ) / _cl15_o RETURN IF ( _cl15_r_dv <= 0.10, ""ok"", IF ( _cl15_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl16 = IF ( ISBLANK ( _cl16_r ) || ISBLANK ( _cl16_o ) || _cl16_o = 0, ""nd"", VAR _cl16_r_dv = ABS ( _cl16_r - _cl16_o ) / _cl16_o RETURN IF ( _cl16_r_dv <= 0.10, ""ok"", IF ( _cl16_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl17 = IF ( ISBLANK ( _cl17_r ) || ISBLANK ( _cl17_o ) || _cl17_o = 0, ""nd"", VAR _cl17_r_dv = ABS ( _cl17_r - _cl17_o ) / _cl17_o RETURN IF ( _cl17_r_dv <= 0.10, ""ok"", IF ( _cl17_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl18 = IF ( ISBLANK ( _cl18_r ) || ISBLANK ( _cl18_o ) || _cl18_o = 0, ""nd"", VAR _cl18_r_dv = ABS ( _cl18_r - _cl18_o ) / _cl18_o RETURN IF ( _cl18_r_dv <= 0.10, ""ok"", IF ( _cl18_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl19 = IF ( ISBLANK ( _cl19_r ) || ISBLANK ( _cl19_o ) || _cl19_o = 0, ""nd"", VAR _cl19_r_dv = ABS ( _cl19_r - _cl19_o ) / _cl19_o RETURN IF ( _cl19_r_dv <= 0.10, ""ok"", IF ( _cl19_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl20 = IF ( ISBLANK ( _cl20_r ) || ISBLANK ( _cl20_o ) || _cl20_o = 0, ""nd"", VAR _cl20_r_dv = ABS ( _cl20_r - _cl20_o ) / _cl20_o RETURN IF ( _cl20_r_dv <= 0.10, ""ok"", IF ( _cl20_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl21 = IF ( ISBLANK ( _cl21_r ) || ISBLANK ( _cl21_o ) || _cl21_o = 0, ""nd"", VAR _cl21_r_dv = ABS ( _cl21_r - _cl21_o ) / _cl21_o RETURN IF ( _cl21_r_dv <= 0.10, ""ok"", IF ( _cl21_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl22 = IF ( ISBLANK ( _cl22_r ) || ISBLANK ( _cl22_o ) || _cl22_o = 0, ""nd"", VAR _cl22_r_dv = ABS ( _cl22_r - _cl22_o ) / _cl22_o RETURN IF ( _cl22_r_dv <= 0.10, ""ok"", IF ( _cl22_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_cl23 = IF ( ISBLANK ( _cl23_r ) || ISBLANK ( _cl23_o ) || _cl23_o = 0, ""nd"", VAR _cl23_r_dv = ABS ( _cl23_r - _cl23_o ) / _cl23_o RETURN IF ( _cl23_r_dv <= 0.10, ""ok"", IF ( _cl23_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co15 = IF ( ISBLANK ( _co15_r ) || ISBLANK ( _co15_o ) || _co15_o = 0, ""nd"", VAR _co15_r_dv = ABS ( _co15_r - _co15_o ) / _co15_o RETURN IF ( _co15_r_dv <= 0.10, ""ok"", IF ( _co15_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co16 = IF ( ISBLANK ( _co16_r ) || ISBLANK ( _co16_o ) || _co16_o = 0, ""nd"", VAR _co16_r_dv = ABS ( _co16_r - _co16_o ) / _co16_o RETURN IF ( _co16_r_dv <= 0.10, ""ok"", IF ( _co16_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co17 = IF ( ISBLANK ( _co17_r ) || ISBLANK ( _co17_o ) || _co17_o = 0, ""nd"", VAR _co17_r_dv = ABS ( _co17_r - _co17_o ) / _co17_o RETURN IF ( _co17_r_dv <= 0.10, ""ok"", IF ( _co17_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co18 = IF ( ISBLANK ( _co18_r ) || ISBLANK ( _co18_o ) || _co18_o = 0, ""nd"", VAR _co18_r_dv = ABS ( _co18_r - _co18_o ) / _co18_o RETURN IF ( _co18_r_dv <= 0.10, ""ok"", IF ( _co18_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co19 = IF ( ISBLANK ( _co19_r ) || ISBLANK ( _co19_o ) || _co19_o = 0, ""nd"", VAR _co19_r_dv = ABS ( _co19_r - _co19_o ) / _co19_o RETURN IF ( _co19_r_dv <= 0.10, ""ok"", IF ( _co19_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co20 = IF ( ISBLANK ( _co20_r ) || ISBLANK ( _co20_o ) || _co20_o = 0, ""nd"", VAR _co20_r_dv = ABS ( _co20_r - _co20_o ) / _co20_o RETURN IF ( _co20_r_dv <= 0.10, ""ok"", IF ( _co20_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co21 = IF ( ISBLANK ( _co21_r ) || ISBLANK ( _co21_o ) || _co21_o = 0, ""nd"", VAR _co21_r_dv = ABS ( _co21_r - _co21_o ) / _co21_o RETURN IF ( _co21_r_dv <= 0.10, ""ok"", IF ( _co21_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co22 = IF ( ISBLANK ( _co22_r ) || ISBLANK ( _co22_o ) || _co22_o = 0, ""nd"", VAR _co22_r_dv = ABS ( _co22_r - _co22_o ) / _co22_o RETURN IF ( _co22_r_dv <= 0.10, ""ok"", IF ( _co22_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_co23 = IF ( ISBLANK ( _co23_r ) || ISBLANK ( _co23_o ) || _co23_o = 0, ""nd"", VAR _co23_r_dv = ABS ( _co23_r - _co23_o ) / _co23_o RETURN IF ( _co23_r_dv <= 0.10, ""ok"", IF ( _co23_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_dp_a_c = IF ( ISBLANK ( _dp_a ) || ISBLANK ( _dp_hi ), ""nd"", IF ( _dp_a <= 0.85 * _dp_hi, ""ok"", IF ( _dp_a <= _dp_hi, ""warn"", ""alm"" ) ) )
VAR _c_dp_d = IF ( ISBLANK ( _dp_d ) || ISBLANK ( 6 ), ""nd"", IF ( _dp_d <= 0.85 * 6, ""ok"", IF ( _dp_d <= 6, ""warn"", ""alm"" ) ) )
VAR _c_fl15 = IF ( ISBLANK ( _fl15_r ) || ISBLANK ( _fl15_o ) || _fl15_o = 0, ""nd"", VAR _fl15_r_dv = ABS ( _fl15_r - _fl15_o ) / _fl15_o RETURN IF ( _fl15_r_dv <= 0.10, ""ok"", IF ( _fl15_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl16 = IF ( ISBLANK ( _fl16_r ) || ISBLANK ( _fl16_o ) || _fl16_o = 0, ""nd"", VAR _fl16_r_dv = ABS ( _fl16_r - _fl16_o ) / _fl16_o RETURN IF ( _fl16_r_dv <= 0.10, ""ok"", IF ( _fl16_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl17 = IF ( ISBLANK ( _fl17_r ) || ISBLANK ( _fl17_o ) || _fl17_o = 0, ""nd"", VAR _fl17_r_dv = ABS ( _fl17_r - _fl17_o ) / _fl17_o RETURN IF ( _fl17_r_dv <= 0.10, ""ok"", IF ( _fl17_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl18 = IF ( ISBLANK ( _fl18_r ) || ISBLANK ( _fl18_o ) || _fl18_o = 0, ""nd"", VAR _fl18_r_dv = ABS ( _fl18_r - _fl18_o ) / _fl18_o RETURN IF ( _fl18_r_dv <= 0.10, ""ok"", IF ( _fl18_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl19 = IF ( ISBLANK ( _fl19_r ) || ISBLANK ( _fl19_o ) || _fl19_o = 0, ""nd"", VAR _fl19_r_dv = ABS ( _fl19_r - _fl19_o ) / _fl19_o RETURN IF ( _fl19_r_dv <= 0.10, ""ok"", IF ( _fl19_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl20 = IF ( ISBLANK ( _fl20_r ) || ISBLANK ( _fl20_o ) || _fl20_o = 0, ""nd"", VAR _fl20_r_dv = ABS ( _fl20_r - _fl20_o ) / _fl20_o RETURN IF ( _fl20_r_dv <= 0.10, ""ok"", IF ( _fl20_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl21 = IF ( ISBLANK ( _fl21_r ) || ISBLANK ( _fl21_o ) || _fl21_o = 0, ""nd"", VAR _fl21_r_dv = ABS ( _fl21_r - _fl21_o ) / _fl21_o RETURN IF ( _fl21_r_dv <= 0.10, ""ok"", IF ( _fl21_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl22 = IF ( ISBLANK ( _fl22_r ) || ISBLANK ( _fl22_o ) || _fl22_o = 0, ""nd"", VAR _fl22_r_dv = ABS ( _fl22_r - _fl22_o ) / _fl22_o RETURN IF ( _fl22_r_dv <= 0.10, ""ok"", IF ( _fl22_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_fl23 = IF ( ISBLANK ( _fl23_r ) || ISBLANK ( _fl23_o ) || _fl23_o = 0, ""nd"", VAR _fl23_r_dv = ABS ( _fl23_r - _fl23_o ) / _fl23_o RETURN IF ( _fl23_r_dv <= 0.10, ""ok"", IF ( _fl23_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_hhsFILTROSTREN14 = IF ( _hsFILTROSTREN14, ""hl"", ""nh"" )
VAR _c_hhsFILTROSTREN15 = IF ( _hsFILTROSTREN15, ""hl"", ""nh"" )
VAR _c_hhsFILTROSTREN16 = IF ( _hsFILTROSTREN16, ""hl"", ""nh"" )
VAR _c_hhsFILTROSTREN17 = IF ( _hsFILTROSTREN17, ""hl"", ""nh"" )
VAR _c_hhsFILTROSTREN18 = IF ( _hsFILTROSTREN18, ""hl"", ""nh"" )
VAR _c_hhsFILTROSTREN19 = IF ( _hsFILTROSTREN19, ""hl"", ""nh"" )
VAR _c_hhsFILTROSTREN20 = IF ( _hsFILTROSTREN20, ""hl"", ""nh"" )
VAR _c_hhsFILTROSTREN21 = IF ( _hsFILTROSTREN21, ""hl"", ""nh"" )
VAR _c_hhsFWKO1 = IF ( _hsFWKO1, ""hl"", ""nh"" )
VAR _c_hhsFWKO2 = IF ( _hsFWKO2, ""hl"", ""nh"" )
VAR _c_hhsFWKO3 = IF ( _hsFWKO3, ""hl"", ""nh"" )
VAR _c_hhsFWKO4 = IF ( _hsFWKO4, ""hl"", ""nh"" )
VAR _c_hhsFWKO5 = IF ( _hsFWKO5, ""hl"", ""nh"" )
VAR _c_hhsPISCINA0002Vertimiento = IF ( _hsPISCINA0002Vertimiento, ""hl"", ""nh"" )
VAR _c_hhsPISCINA0004Vertimiento = IF ( _hsPISCINA0004Vertimiento, ""hl"", ""nh"" )
VAR _c_hhsSKIM1 = IF ( _hsSKIM1, ""hl"", ""nh"" )
VAR _c_hhsSKIM2 = IF ( _hsSKIM2, ""hl"", ""nh"" )
VAR _c_hhsSKIM3 = IF ( _hsSKIM3, ""hl"", ""nh"" )
VAR _c_hhsSKIM4 = IF ( _hsSKIM4, ""hl"", ""nh"" )
VAR _c_hhsTREN15 = IF ( _hsTREN15, ""hl"", ""nh"" )
VAR _c_hhsTREN16 = IF ( _hsTREN16, ""hl"", ""nh"" )
VAR _c_hhsTREN17 = IF ( _hsTREN17, ""hl"", ""nh"" )
VAR _c_hhsTREN18 = IF ( _hsTREN18, ""hl"", ""nh"" )
VAR _c_hhsTREN19 = IF ( _hsTREN19, ""hl"", ""nh"" )
VAR _c_hhsTREN20 = IF ( _hsTREN20, ""hl"", ""nh"" )
VAR _c_hhsTREN21 = IF ( _hsTREN21, ""hl"", ""nh"" )
VAR _c_hhsTREN22 = IF ( _hsTREN22, ""hl"", ""nh"" )
VAR _c_hhsTREN23 = IF ( _hsTREN23, ""hl"", ""nh"" )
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
VAR _c_p2ss = IF ( ISBLANK ( _p2ss ) || ISBLANK ( 5 ), ""nd"", IF ( _p2ss <= 0.85 * 5, ""ok"", IF ( _p2ss <= 5, ""warn"", ""alm"" ) ) )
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
VAR _c_ri1 = IF ( ISBLANK ( _ri1_r ) || ISBLANK ( _ri1_o ) || _ri1_o = 0, ""nd"", VAR _ri1_r_dv = ABS ( _ri1_r - _ri1_o ) / _ri1_o RETURN IF ( _ri1_r_dv <= 0.10, ""ok"", IF ( _ri1_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ri2 = IF ( ISBLANK ( _ri2_r ) || ISBLANK ( _ri2_o ) || _ri2_o = 0, ""nd"", VAR _ri2_r_dv = ABS ( _ri2_r - _ri2_o ) / _ri2_o RETURN IF ( _ri2_r_dv <= 0.10, ""ok"", IF ( _ri2_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ri3 = IF ( ISBLANK ( _ri3_r ) || ISBLANK ( _ri3_o ) || _ri3_o = 0, ""nd"", VAR _ri3_r_dv = ABS ( _ri3_r - _ri3_o ) / _ri3_o RETURN IF ( _ri3_r_dv <= 0.10, ""ok"", IF ( _ri3_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ri4 = IF ( ISBLANK ( _ri4_r ) || ISBLANK ( _ri4_o ) || _ri4_o = 0, ""nd"", VAR _ri4_r_dv = ABS ( _ri4_r - _ri4_o ) / _ri4_o RETURN IF ( _ri4_r_dv <= 0.10, ""ok"", IF ( _ri4_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ri5 = IF ( ISBLANK ( _ri5_r ) || ISBLANK ( _ri5_o ) || _ri5_o = 0, ""nd"", VAR _ri5_r_dv = ABS ( _ri5_r - _ri5_o ) / _ri5_o RETURN IF ( _ri5_r_dv <= 0.10, ""ok"", IF ( _ri5_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ro1 = IF ( ISBLANK ( _ro1_r ) || ISBLANK ( _ro1_o ) || _ro1_o = 0, ""nd"", VAR _ro1_r_dv = ABS ( _ro1_r - _ro1_o ) / _ro1_o RETURN IF ( _ro1_r_dv <= 0.10, ""ok"", IF ( _ro1_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ro2 = IF ( ISBLANK ( _ro2_r ) || ISBLANK ( _ro2_o ) || _ro2_o = 0, ""nd"", VAR _ro2_r_dv = ABS ( _ro2_r - _ro2_o ) / _ro2_o RETURN IF ( _ro2_r_dv <= 0.10, ""ok"", IF ( _ro2_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ro3 = IF ( ISBLANK ( _ro3_r ) || ISBLANK ( _ro3_o ) || _ro3_o = 0, ""nd"", VAR _ro3_r_dv = ABS ( _ro3_r - _ro3_o ) / _ro3_o RETURN IF ( _ro3_r_dv <= 0.10, ""ok"", IF ( _ro3_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ro4 = IF ( ISBLANK ( _ro4_r ) || ISBLANK ( _ro4_o ) || _ro4_o = 0, ""nd"", VAR _ro4_r_dv = ABS ( _ro4_r - _ro4_o ) / _ro4_o RETURN IF ( _ro4_r_dv <= 0.10, ""ok"", IF ( _ro4_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
VAR _c_ro5 = IF ( ISBLANK ( _ro5_r ) || ISBLANK ( _ro5_o ) || _ro5_o = 0, ""nd"", VAR _ro5_r_dv = ABS ( _ro5_r - _ro5_o ) / _ro5_o RETURN IF ( _ro5_r_dv <= 0.10, ""ok"", IF ( _ro5_r_dv <= 0.25, ""warn"", ""alm"" ) ) )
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
VAR _n_kSKIM1hl = IF ( ISBLANK ( _kSKIM1l ) || _kSKIM1l <= 0, 0, MAX ( ROUND ( 137 * MIN ( _kSKIM1l, 30.9 ) / 30.9, 0 ), 2 ) )
VAR _n_kSKIM1ha = IF ( ISBLANK ( _kSKIM1a ) || _kSKIM1a <= 0, 0, ROUND ( 137 * MIN ( _kSKIM1a, 30.9 ) / 30.9, 0 ) )
VAR _n_kSKIM1he = IF ( ISBLANK ( _kSKIM1e ) || _kSKIM1e <= 0, 0, MAX ( ROUND ( 137 * MIN ( _kSKIM1e, 370.79999999999995 ) / 370.79999999999995, 0 ), 3 ) )
VAR _n_kSKIM1ho = IF ( ISBLANK ( _kSKIM1o ) || _kSKIM1o <= 0, 0, MAX ( ROUND ( 137 * MIN ( _kSKIM1o, 370.79999999999995 ) / 370.79999999999995, 0 ), 3 ) )
VAR _n_kSKIM2hl = IF ( ISBLANK ( _kSKIM2l ) || _kSKIM2l <= 0, 0, MAX ( ROUND ( 137 * MIN ( _kSKIM2l, 30.9 ) / 30.9, 0 ), 2 ) )
VAR _n_kSKIM2ha = IF ( ISBLANK ( _kSKIM2a ) || _kSKIM2a <= 0, 0, ROUND ( 137 * MIN ( _kSKIM2a, 30.9 ) / 30.9, 0 ) )
VAR _n_kSKIM2he = IF ( ISBLANK ( _kSKIM2e ) || _kSKIM2e <= 0, 0, MAX ( ROUND ( 137 * MIN ( _kSKIM2e, 370.79999999999995 ) / 370.79999999999995, 0 ), 3 ) )
VAR _n_kSKIM2ho = IF ( ISBLANK ( _kSKIM2o ) || _kSKIM2o <= 0, 0, MAX ( ROUND ( 137 * MIN ( _kSKIM2o, 370.79999999999995 ) / 370.79999999999995, 0 ), 3 ) )
VAR _n_kSKIM3hl = IF ( ISBLANK ( _kSKIM3l ) || _kSKIM3l <= 0, 0, MAX ( ROUND ( 137 * MIN ( _kSKIM3l, 30.9 ) / 30.9, 0 ), 2 ) )
VAR _n_kSKIM3ha = IF ( ISBLANK ( _kSKIM3a ) || _kSKIM3a <= 0, 0, ROUND ( 137 * MIN ( _kSKIM3a, 30.9 ) / 30.9, 0 ) )
VAR _n_kSKIM3he = IF ( ISBLANK ( _kSKIM3e ) || _kSKIM3e <= 0, 0, MAX ( ROUND ( 137 * MIN ( _kSKIM3e, 370.79999999999995 ) / 370.79999999999995, 0 ), 3 ) )
VAR _n_kSKIM3ho = IF ( ISBLANK ( _kSKIM3o ) || _kSKIM3o <= 0, 0, MAX ( ROUND ( 137 * MIN ( _kSKIM3o, 370.79999999999995 ) / 370.79999999999995, 0 ), 3 ) )
VAR _n_kSKIM4hl = IF ( ISBLANK ( _kSKIM4l ) || _kSKIM4l <= 0, 0, MAX ( ROUND ( 137 * MIN ( _kSKIM4l, 30.9 ) / 30.9, 0 ), 2 ) )
VAR _n_kSKIM4ha = IF ( ISBLANK ( _kSKIM4a ) || _kSKIM4a <= 0, 0, ROUND ( 137 * MIN ( _kSKIM4a, 30.9 ) / 30.9, 0 ) )
VAR _n_kSKIM4he = IF ( ISBLANK ( _kSKIM4e ) || _kSKIM4e <= 0, 0, MAX ( ROUND ( 137 * MIN ( _kSKIM4e, 370.79999999999995 ) / 370.79999999999995, 0 ), 3 ) )
VAR _n_kSKIM4ho = IF ( ISBLANK ( _kSKIM4o ) || _kSKIM4o <= 0, 0, MAX ( ROUND ( 137 * MIN ( _kSKIM4o, 370.79999999999995 ) / 370.79999999999995, 0 ), 3 ) )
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
VAR _t_kSKIM1o = IF ( ISBLANK ( _kSKIM1o ), ""—"", FORMAT ( _kSKIM1o, ""0.0"" ) )
VAR _t_kSKIM1e = IF ( ISBLANK ( _kSKIM1e ), ""—"", FORMAT ( _kSKIM1e, ""0.0"" ) )
VAR _t_kSKIM1l = IF ( ISBLANK ( _kSKIM1l ), ""—"", FORMAT ( _kSKIM1l, ""0.0"" ) )
VAR _t_sk1 = IF ( ISBLANK ( _sk1 ), ""—"", FORMAT ( _sk1, ""#,0"" ) )
VAR _t_kSKIM2o = IF ( ISBLANK ( _kSKIM2o ), ""—"", FORMAT ( _kSKIM2o, ""0.0"" ) )
VAR _t_kSKIM2e = IF ( ISBLANK ( _kSKIM2e ), ""—"", FORMAT ( _kSKIM2e, ""0.0"" ) )
VAR _t_kSKIM2l = IF ( ISBLANK ( _kSKIM2l ), ""—"", FORMAT ( _kSKIM2l, ""0.0"" ) )
VAR _t_sk2 = IF ( ISBLANK ( _sk2 ), ""—"", FORMAT ( _sk2, ""#,0"" ) )
VAR _t_kSKIM3o = IF ( ISBLANK ( _kSKIM3o ), ""—"", FORMAT ( _kSKIM3o, ""0.0"" ) )
VAR _t_kSKIM3e = IF ( ISBLANK ( _kSKIM3e ), ""—"", FORMAT ( _kSKIM3e, ""0.0"" ) )
VAR _t_kSKIM3l = IF ( ISBLANK ( _kSKIM3l ), ""—"", FORMAT ( _kSKIM3l, ""0.0"" ) )
VAR _t_sk3 = IF ( ISBLANK ( _sk3 ), ""—"", FORMAT ( _sk3, ""#,0"" ) )
VAR _t_kSKIM4o = IF ( ISBLANK ( _kSKIM4o ), ""—"", FORMAT ( _kSKIM4o, ""0.0"" ) )
VAR _t_kSKIM4e = IF ( ISBLANK ( _kSKIM4e ), ""—"", FORMAT ( _kSKIM4e, ""0.0"" ) )
VAR _t_kSKIM4l = IF ( ISBLANK ( _kSKIM4l ), ""—"", FORMAT ( _kSKIM4l, ""0.0"" ) )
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
    ""<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 1600 900' width='1600' height='900'><style>text{font-family:Segoe UI,Arial,sans-serif;fill:rgb(35,31,32)}.d{fill:rgb(109,110,113)}.s{font-size:11px}.m{font-size:13px}.b{font-weight:600}.l{font-size:16px;font-weight:600}.xl{font-size:24px;font-weight:700}.h{font-size:12px;font-weight:600;letter-spacing:1.5px;fill:rgb(109,110,113)}.eq{fill:rgb(236,237,238);stroke:rgb(88,89,91);stroke-width:1.5}.pn{fill:rgb(255,255,255);stroke:rgb(209,211,212);stroke-width:1}.po{stroke:rgb(170,105,40);stroke-width:6;fill:none}.pw{stroke:rgb(40,122,192);stroke-width:6;fill:none}.pr{stroke:rgb(222,52,52);stroke-width:6;fill:none}.pm{stroke:rgb(150,32,66);stroke-width:6;fill:none}.pk{stroke:rgb(10,10,12);stroke-width:5;fill:none}.pu{stroke:rgb(167,169,172);stroke-width:9;fill:none}.pg{stroke:rgb(140,150,160);stroke-width:6;fill:none}.hot{fill:transparent;cursor:pointer}.hl{stroke:rgb(204,0,0);stroke-width:4;stroke-dasharray:10 5;fill:rgba(204,0,0,.07)}.nh{stroke:none}.pq{stroke:rgb(88,89,91);stroke-width:1.5;fill:none;stroke-dasharray:3 3}.fl{stroke:rgb(255,255,255);stroke-opacity:.8;stroke-width:2;fill:none;stroke-dasharray:5 11;animation:f 1.1s linear infinite}@keyframes f{to{stroke-dashoffset:-16}}@keyframes k{50%{opacity:.2}}.fok{fill:rgb(46,133,64)}.fwarn{fill:rgb(242,169,0)}.falm{fill:rgb(204,0,0);animation:k 1s steps(1) infinite}.fnd{fill:rgb(167,169,172)}.sok{stroke:rgb(46,133,64)}.swarn{stroke:rgb(242,169,0)}.salm{stroke:rgb(204,0,0);animation:k 1s steps(1) infinite}.snd{stroke:rgb(167,169,172)}.tok{fill:rgb(30,120,60)}.twarn{fill:rgb(176,120,0)}.talm{fill:rgb(204,0,0)}.tnd{fill:rgb(109,110,113)}</style><defs><linearGradient id='go' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(150,96,42)'/><stop offset='.62' stop-color='rgb(96,60,28)'/><stop offset='.63' stop-color='rgb(36,92,150)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient><linearGradient id='gt' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(236,237,238)'/><stop offset='.22' stop-color='rgb(236,237,238)'/><stop offset='.23' stop-color='rgb(140,90,38)'/><stop offset='.84' stop-color='rgb(92,58,26)'/><stop offset='.85' stop-color='rgb(30,84,140)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient><linearGradient id='gw' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(236,237,238)'/><stop offset='.2' stop-color='rgb(236,237,238)'/><stop offset='.21' stop-color='rgb(120,100,60)'/><stop offset='.3' stop-color='rgb(120,100,60)'/><stop offset='.31' stop-color='rgb(40,110,170)'/><stop offset='1' stop-color='rgb(22,66,118)'/></linearGradient><linearGradient id='gp' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(50,140,200)'/><stop offset='1' stop-color='rgb(24,74,126)'/></linearGradient></defs><rect width='1600' height='900' fill='rgb(246,246,246)'/><rect x='0' y='0' width='1600' height='88' fill='rgb(255,255,255)'/><rect x='0' y='86' width='1600' height='2' fill='rgb(204,0,0)'/><text x='24' y='36' class='l' style='font-size:20px;letter-spacing:.5px'>TRATAMIENTO DE AGUA</text><text x='24' y='62' class='m d'>Prueba de campo Rubiales · RI 7-6148 · CO 7-4295 · FL 7-4240 · CL 7-3882</text><rect x='560' y='14' width='196' height='58' rx='6' class='pn'/><text x='574' y='33' class='s d'>AGUA FWKO</text><text x='574' y='61' class='xl'>""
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
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M52 153 L61 158 L52 163Z' fill='rgb(246,246,246)'/><text x='56' y='144' class='s d' text-anchor='middle'></text><text x='56' y='197' class='s b t""
    & _c_ri1
    & ""' text-anchor='middle'>""
    & _t_ri1_r
    & ""</text><path d='M250 190 L390 190' class='pg'/><path d='M250 190 L390 190' class='fl'/><path d='M97 162 L175 150 L253 162Z' fill='rgb(167,169,172)' stroke='rgb(88,89,91)'/><rect x='100' y='162' width='150' height='48' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><path d='M163 166 h68 v4 h-68 v4 h68' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='103' y1='166' x2='152' y2='210' stroke='rgb(236,237,238)' stroke-width='3' stroke-dasharray='2 2'/><text x='193.0' y='188' class='m b' text-anchor='middle' style='fill:rgb(255,255,255)'>FWKO 1</text><text x='193' y='203' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_q1
    & ""<tspan class='d'> BWPD</tspan></text><line x1='300' y1='178' x2='300' y2='190' class='pq'/><circle cx='300' cy='168' r='10' class='f""
    & _c_ro1
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M296 163 L305 168 L296 173Z' fill='rgb(246,246,246)'/><text x='300' y='154' class='s d' text-anchor='middle'></text><text x='300' y='207' class='s b t""
    & _c_ro1
    & ""' text-anchor='middle'>""
    & _t_ro1_r
    & ""</text><rect x='320' y='150' width='64' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_ow1
    & ""' stroke-width='2'/><circle cx='375' cy='159' r='4' class='f""
    & _c_ow1
    & ""'/><text x='327' y='163' class='s d'>O/W</text><text x='327' y='177' class='l'>""
    & _t_ow1
    & ""<tspan class='s d'> </tspan></text><path d='M14 275 L100 275' class='pr'/><path d='M14 275 L100 275' class='fl'/><line x1='56' y1='263' x2='56' y2='275' class='pq'/><circle cx='56' cy='253' r='10' class='f""
    & _c_ri2
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M52 248 L61 253 L52 258Z' fill='rgb(246,246,246)'/><text x='56' y='239' class='s d' text-anchor='middle'></text><text x='56' y='292' class='s b t""
    & _c_ri2
    & ""' text-anchor='middle'>""
    & _t_ri2_r
VAR _s1 =
    ""</text><path d='M250 285 L390 285' class='pg'/><path d='M250 285 L390 285' class='fl'/><path d='M97 257 L175 245 L253 257Z' fill='rgb(167,169,172)' stroke='rgb(88,89,91)'/><rect x='100' y='257' width='150' height='48' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><path d='M163 261 h68 v4 h-68 v4 h68' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='103' y1='261' x2='152' y2='305' stroke='rgb(236,237,238)' stroke-width='3' stroke-dasharray='2 2'/><text x='193.0' y='283' class='m b' text-anchor='middle' style='fill:rgb(255,255,255)'>FWKO 2</text><text x='193' y='298' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_q2
    & ""<tspan class='d'> BWPD</tspan></text><line x1='300' y1='273' x2='300' y2='285' class='pq'/><circle cx='300' cy='263' r='10' class='f""
    & _c_ro2
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M296 258 L305 263 L296 268Z' fill='rgb(246,246,246)'/><text x='300' y='249' class='s d' text-anchor='middle'></text><text x='300' y='302' class='s b t""
    & _c_ro2
    & ""' text-anchor='middle'>""
    & _t_ro2_r
    & ""</text><rect x='320' y='245' width='64' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_ow2
    & ""' stroke-width='2'/><circle cx='375' cy='254' r='4' class='f""
    & _c_ow2
    & ""'/><text x='327' y='258' class='s d'>O/W</text><text x='327' y='272' class='l'>""
    & _t_ow2
    & ""<tspan class='s d'> </tspan></text><path d='M14 370 L100 370' class='pr'/><path d='M14 370 L100 370' class='fl'/><line x1='56' y1='358' x2='56' y2='370' class='pq'/><circle cx='56' cy='348' r='10' class='f""
    & _c_ri3
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M52 343 L61 348 L52 353Z' fill='rgb(246,246,246)'/><text x='56' y='334' class='s d' text-anchor='middle'></text><text x='56' y='387' class='s b t""
    & _c_ri3
    & ""' text-anchor='middle'>""
    & _t_ri3_r
    & ""</text><path d='M250 380 L390 380' class='pg'/><path d='M250 380 L390 380' class='fl'/><path d='M97 352 L175 340 L253 352Z' fill='rgb(167,169,172)' stroke='rgb(88,89,91)'/><rect x='100' y='352' width='150' height='48' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><path d='M163 356 h68 v4 h-68 v4 h68' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='103' y1='356' x2='152' y2='400' stroke='rgb(236,237,238)' stroke-width='3' stroke-dasharray='2 2'/><text x='193.0' y='378' class='m b' text-anchor='middle' style='fill:rgb(255,255,255)'>FWKO 3</text><text x='193' y='393' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_q3
    & ""<tspan class='d'> BWPD</tspan></text><line x1='300' y1='368' x2='300' y2='380' class='pq'/><circle cx='300' cy='358' r='10' class='f""
    & _c_ro3
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M296 353 L305 358 L296 363Z' fill='rgb(246,246,246)'/><text x='300' y='344' class='s d' text-anchor='middle'></text><text x='300' y='397' class='s b t""
    & _c_ro3
    & ""' text-anchor='middle'>""
    & _t_ro3_r
    & ""</text><rect x='320' y='340' width='64' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_ow3
    & ""' stroke-width='2'/><circle cx='375' cy='349' r='4' class='f""
    & _c_ow3
    & ""'/><text x='327' y='353' class='s d'>O/W</text><text x='327' y='367' class='l'>""
    & _t_ow3
    & ""<tspan class='s d'> </tspan></text><path d='M14 465 L100 465' class='pr'/><path d='M14 465 L100 465' class='fl'/><line x1='56' y1='453' x2='56' y2='465' class='pq'/><circle cx='56' cy='443' r='10' class='f""
    & _c_ri4
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M52 438 L61 443 L52 448Z' fill='rgb(246,246,246)'/><text x='56' y='429' class='s d' text-anchor='middle'></text><text x='56' y='482' class='s b t""
    & _c_ri4
    & ""' text-anchor='middle'>""
    & _t_ri4_r
VAR _s2 =
    ""</text><path d='M250 475 L390 475' class='pg'/><path d='M250 475 L390 475' class='fl'/><path d='M97 447 L175 435 L253 447Z' fill='rgb(167,169,172)' stroke='rgb(88,89,91)'/><rect x='100' y='447' width='150' height='48' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><path d='M163 451 h68 v4 h-68 v4 h68' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='103' y1='451' x2='152' y2='495' stroke='rgb(236,237,238)' stroke-width='3' stroke-dasharray='2 2'/><text x='193.0' y='473' class='m b' text-anchor='middle' style='fill:rgb(255,255,255)'>FWKO 4</text><text x='193' y='488' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_q4
    & ""<tspan class='d'> BWPD</tspan></text><line x1='300' y1='463' x2='300' y2='475' class='pq'/><circle cx='300' cy='453' r='10' class='f""
    & _c_ro4
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M296 448 L305 453 L296 458Z' fill='rgb(246,246,246)'/><text x='300' y='439' class='s d' text-anchor='middle'></text><text x='300' y='492' class='s b t""
    & _c_ro4
    & ""' text-anchor='middle'>""
    & _t_ro4_r
    & ""</text><rect x='320' y='435' width='64' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_ow4
    & ""' stroke-width='2'/><circle cx='375' cy='444' r='4' class='f""
    & _c_ow4
    & ""'/><text x='327' y='448' class='s d'>O/W</text><text x='327' y='462' class='l'>""
    & _t_ow4
    & ""<tspan class='s d'> </tspan></text><path d='M14 560 L100 560' class='pr'/><path d='M14 560 L100 560' class='fl'/><line x1='56' y1='548' x2='56' y2='560' class='pq'/><circle cx='56' cy='538' r='10' class='f""
    & _c_ri5
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M52 533 L61 538 L52 543Z' fill='rgb(246,246,246)'/><text x='56' y='524' class='s d' text-anchor='middle'></text><text x='56' y='577' class='s b t""
    & _c_ri5
    & ""' text-anchor='middle'>""
    & _t_ri5_r
    & ""</text><path d='M250 570 L390 570' class='pg'/><path d='M250 570 L390 570' class='fl'/><path d='M97 542 L175 530 L253 542Z' fill='rgb(167,169,172)' stroke='rgb(88,89,91)'/><rect x='100' y='542' width='150' height='48' fill='url(#go)' stroke='rgb(88,89,91)' stroke-width='1.5'/><path d='M163 546 h68 v4 h-68 v4 h68' stroke='rgb(12,12,14)' stroke-width='2' fill='none'/><line x1='103' y1='546' x2='152' y2='590' stroke='rgb(236,237,238)' stroke-width='3' stroke-dasharray='2 2'/><text x='193.0' y='568' class='m b' text-anchor='middle' style='fill:rgb(255,255,255)'>FWKO 5</text><text x='193' y='583' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_q5
    & ""<tspan class='d'> BWPD</tspan></text><line x1='300' y1='558' x2='300' y2='570' class='pq'/><circle cx='300' cy='548' r='10' class='f""
    & _c_ro5
    & ""' stroke='rgb(246,246,246)' stroke-width='2'/><path d='M296 543 L305 548 L296 553Z' fill='rgb(246,246,246)'/><text x='300' y='534' class='s d' text-anchor='middle'></text><text x='300' y='587' class='s b t""
    & _c_ro5
    & ""' text-anchor='middle'>""
    & _t_ro5_r
    & ""</text><rect x='320' y='530' width='64' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_ow5
    & ""' stroke-width='2'/><circle cx='375' cy='539' r='4' class='f""
    & _c_ow5
    & ""'/><text x='327' y='543' class='s d'>O/W</text><text x='327' y='557' class='l'>""
    & _t_ow5
    & ""<tspan class='s d'> </tspan></text><path d='M390 190 L390 610' class='pg'/><path d='M300 610 L390 610' class='pg'/><path d='M300 610 L390 610' class='fl'/><text x='296' y='614' class='s d' text-anchor='end'>Agua TK cabeza 300-TK-0001</text><text x='14' y='632' class='s d'>RI = rompedor inverso, ppm sobre agua (objetivo 0,06)</text><text x='420' y='112' class='h'>SKIM TANKS 400-TK-0101</text><text x='420' y='128' class='s d'>t. residencia 3–6 h</text><path d='M390 200 L770 200' class='pg'/><path d='M390 200 L770 200' class='fl'/><rect x='407' y='194' width='14' height='12' rx='2' fill='rgb(38,78,190)' stroke='rgb(150,170,230)'/><circle cx='427' cy='200' r='9' fill='rgb(38,78,190)' stroke='rgb(150,170,230)' stroke-width='1.5'/><circle cx='427' cy='200' r='3' fill='rgb(210,220,245)'/><text x='424' y='222' class='s d' text-anchor='middle' style='font-size:10px'>Ruhr Pumpen</text><path d='M456 200 L456 232' class='pg'/><path d='M456 422 L456 450' class='pg'/><path d='M425 242 Q456.0 222 487 242 L487 382 L425 382Z' fill='rgb(236,237,238)' stroke='rgb(88,89,91)' stroke-width='1.5'/><g transform='translate(427,381) scale(1,-1)'><rect width='58' height='""
    & FORMAT ( _n_kSKIM1hl, ""0"" )
    & ""' fill='rgb(110,96,80)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM1hl, ""0"" )
    & "")'><rect width='58' height='""
    & FORMAT ( _n_kSKIM1ha, ""0"" )
VAR _s3 =
    ""' fill='rgb(40,110,180)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM1ha, ""0"" )
    & "")'><rect width='58' height='""
    & FORMAT ( _n_kSKIM1he, ""0"" )
    & ""' fill='rgb(196,150,70)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM1he, ""0"" )
    & "")'><rect width='58' height='""
    & FORMAT ( _n_kSKIM1ho, ""0"" )
    & ""' fill='rgb(120,78,36)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM1ho, ""0"" )
    & "")'></g></g></g></g></g><text x='456.0' y='258' class='s b' text-anchor='middle'>SKIM 1</text><text x='456.0' y='338' class='s' text-anchor='middle' style='font-size:10px;fill:rgb(255,236,190)'>Aceite ""
    & _t_kSKIM1o
    & """"""</text><text x='456.0' y='351' class='s' text-anchor='middle' style='font-size:10px;fill:rgb(255,236,190)'>Emul. ""
    & _t_kSKIM1e
    & """"""</text><text x='456.0' y='364' class='s' text-anchor='middle' style='font-size:10px;fill:rgb(255,255,255)'>Lodos ""
    & _t_kSKIM1l
    & "" ft</text><rect x='421' y='390' width='70' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_sk1
    & ""' stroke-width='2'/><circle cx='482' cy='399' r='4' class='f""
    & _c_sk1
    & ""'/><text x='428' y='403' class='s d'>O/W sal.</text><text x='428' y='417' class='l'>""
    & _t_sk1
    & ""<tspan class='s d'> </tspan></text><path d='M534 200 L534 232' class='pg'/><path d='M534 422 L534 450' class='pg'/><path d='M503 242 Q534.0 222 565 242 L565 382 L503 382Z' fill='rgb(236,237,238)' stroke='rgb(88,89,91)' stroke-width='1.5'/><g transform='translate(505,381) scale(1,-1)'><rect width='58' height='""
    & FORMAT ( _n_kSKIM2hl, ""0"" )
    & ""' fill='rgb(110,96,80)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM2hl, ""0"" )
    & "")'><rect width='58' height='""
    & FORMAT ( _n_kSKIM2ha, ""0"" )
    & ""' fill='rgb(40,110,180)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM2ha, ""0"" )
    & "")'><rect width='58' height='""
    & FORMAT ( _n_kSKIM2he, ""0"" )
    & ""' fill='rgb(196,150,70)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM2he, ""0"" )
    & "")'><rect width='58' height='""
    & FORMAT ( _n_kSKIM2ho, ""0"" )
    & ""' fill='rgb(120,78,36)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM2ho, ""0"" )
    & "")'></g></g></g></g></g><text x='534.0' y='258' class='s b' text-anchor='middle'>SKIM 2</text><text x='534.0' y='338' class='s' text-anchor='middle' style='font-size:10px;fill:rgb(255,236,190)'>Aceite ""
    & _t_kSKIM2o
VAR _s4 =
    """"""</text><text x='534.0' y='351' class='s' text-anchor='middle' style='font-size:10px;fill:rgb(255,236,190)'>Emul. ""
    & _t_kSKIM2e
    & """"""</text><text x='534.0' y='364' class='s' text-anchor='middle' style='font-size:10px;fill:rgb(255,255,255)'>Lodos ""
    & _t_kSKIM2l
    & "" ft</text><rect x='499' y='390' width='70' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_sk2
    & ""' stroke-width='2'/><circle cx='560' cy='399' r='4' class='f""
    & _c_sk2
    & ""'/><text x='506' y='403' class='s d'>O/W sal.</text><text x='506' y='417' class='l'>""
    & _t_sk2
    & ""<tspan class='s d'> </tspan></text><path d='M612 200 L612 232' class='pg'/><path d='M612 422 L612 450' class='pg'/><path d='M581 242 Q612.0 222 643 242 L643 382 L581 382Z' fill='rgb(236,237,238)' stroke='rgb(88,89,91)' stroke-width='1.5'/><g transform='translate(583,381) scale(1,-1)'><rect width='58' height='""
    & FORMAT ( _n_kSKIM3hl, ""0"" )
    & ""' fill='rgb(110,96,80)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM3hl, ""0"" )
    & "")'><rect width='58' height='""
    & FORMAT ( _n_kSKIM3ha, ""0"" )
    & ""' fill='rgb(40,110,180)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM3ha, ""0"" )
    & "")'><rect width='58' height='""
    & FORMAT ( _n_kSKIM3he, ""0"" )
    & ""' fill='rgb(196,150,70)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM3he, ""0"" )
    & "")'><rect width='58' height='""
    & FORMAT ( _n_kSKIM3ho, ""0"" )
    & ""' fill='rgb(120,78,36)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM3ho, ""0"" )
    & "")'></g></g></g></g></g><text x='612.0' y='258' class='s b' text-anchor='middle'>SKIM 3</text><text x='612.0' y='338' class='s' text-anchor='middle' style='font-size:10px;fill:rgb(255,236,190)'>Aceite ""
    & _t_kSKIM3o
    & """"""</text><text x='612.0' y='351' class='s' text-anchor='middle' style='font-size:10px;fill:rgb(255,236,190)'>Emul. ""
    & _t_kSKIM3e
    & """"""</text><text x='612.0' y='364' class='s' text-anchor='middle' style='font-size:10px;fill:rgb(255,255,255)'>Lodos ""
    & _t_kSKIM3l
    & "" ft</text><rect x='577' y='390' width='70' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_sk3
    & ""' stroke-width='2'/><circle cx='638' cy='399' r='4' class='f""
    & _c_sk3
    & ""'/><text x='584' y='403' class='s d'>O/W sal.</text><text x='584' y='417' class='l'>""
    & _t_sk3
    & ""<tspan class='s d'> </tspan></text><path d='M690 200 L690 232' class='pg'/><path d='M690 422 L690 450' class='pg'/><path d='M659 242 Q690.0 222 721 242 L721 382 L659 382Z' fill='rgb(236,237,238)' stroke='rgb(88,89,91)' stroke-width='1.5'/><g transform='translate(661,381) scale(1,-1)'><rect width='58' height='""
    & FORMAT ( _n_kSKIM4hl, ""0"" )
VAR _s5 =
    ""' fill='rgb(110,96,80)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM4hl, ""0"" )
    & "")'><rect width='58' height='""
    & FORMAT ( _n_kSKIM4ha, ""0"" )
    & ""' fill='rgb(40,110,180)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM4ha, ""0"" )
    & "")'><rect width='58' height='""
    & FORMAT ( _n_kSKIM4he, ""0"" )
    & ""' fill='rgb(196,150,70)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM4he, ""0"" )
    & "")'><rect width='58' height='""
    & FORMAT ( _n_kSKIM4ho, ""0"" )
    & ""' fill='rgb(120,78,36)'/><g transform='translate(0,""
    & FORMAT ( _n_kSKIM4ho, ""0"" )
    & "")'></g></g></g></g></g><text x='690.0' y='258' class='s b' text-anchor='middle'>SKIM 4</text><text x='690.0' y='338' class='s' text-anchor='middle' style='font-size:10px;fill:rgb(255,236,190)'>Aceite ""
    & _t_kSKIM4o
    & """"""</text><text x='690.0' y='351' class='s' text-anchor='middle' style='font-size:10px;fill:rgb(255,236,190)'>Emul. ""
    & _t_kSKIM4e
    & """"""</text><text x='690.0' y='364' class='s' text-anchor='middle' style='font-size:10px;fill:rgb(255,255,255)'>Lodos ""
    & _t_kSKIM4l
    & "" ft</text><rect x='655' y='390' width='70' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_sk4
    & ""' stroke-width='2'/><circle cx='716' cy='399' r='4' class='f""
    & _c_sk4
    & ""'/><text x='662' y='403' class='s d'>O/W sal.</text><text x='662' y='417' class='l'>""
    & _t_sk4
    & ""<tspan class='s d'> </tspan></text><rect x='745' y='232' width='30' height='60' fill='rgb(200,24,60)' stroke='rgb(240,120,140)'/><path d='M745 292 L760 308 L775 292Z' fill='rgb(200,24,60)'/><text x='759' y='226' class='s d' text-anchor='middle'>Recup.</text><text x='759' y='324' class='s d' text-anchor='middle' style='font-size:10px'>natas → crudo</text><path d='M456 450 L790 450 L790 160 L830 160' class='pg'/><path d='M456 450 L790 450 L790 160 L830 160' class='fl'/><rect x='683' y='444' width='14' height='12' rx='2' fill='rgb(38,78,190)' stroke='rgb(150,170,230)'/><circle cx='703' cy='450' r='9' fill='rgb(38,78,190)' stroke='rgb(150,170,230)' stroke-width='1.5'/><circle cx='703' cy='450' r='3' fill='rgb(210,220,245)'/><text x='700' y='472' class='s d' text-anchor='middle' style='font-size:10px'>Flowserve</text><path d='M440 520 h26' class='pr'/><text x='474' y='524' class='s d'>Emulsión del manifold</text><path d='M440 538 h26' class='pg'/><text x='474' y='542' class='s d'>Agua aceitosa</text><path d='M440 556 h26' class='pw'/><text x='474' y='560' class='s d'>Agua tratada</text><text x='840' y='112' class='h'>FLOTACIÓN WEMCO 400-PK-0101</text><text x='840' y='128' class='s d'>Trenes 15–23 · CL + FL a la entrada · CO a la salida (t. res. 12 min)</text><path d='M830 160 L830 560' class='pg'/><path d='M830 188 L850 188' class='pg'/><rect x='859' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='864' y1='158' x2='864' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='888' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='893' y1='158' x2='893' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='917' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='922' y1='158' x2='922' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='850' y='158' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='860' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='876' cy='205' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='893' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='910' cy='205' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='926' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='893.0' y='173' class='s b' text-anchor='middle'>TREN 15</text><circle cx='864' cy='192' r='7' class='f""
    & _c_cl15
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='864' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CL</text><circle cx='882' cy='192' r='7' class='f""
    & _c_fl15
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='882' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>FL</text><circle cx='922' cy='192' r='7' class='f""
    & _c_co15
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='922' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CO</text><rect x='850' y='224' width='86' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tr15
    & ""' stroke-width='2'/><circle cx='927' cy='233' r='4' class='f""
    & _c_tr15
    & ""'/><text x='857' y='237' class='s d'>O/W salida</text><text x='857' y='251' class='l'>""
    & _t_tr15
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 188 L954 188' class='pg'/><rect x='963' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='968' y1='158' x2='968' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='992' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='997' y1='158' x2='997' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1021' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1026' y1='158' x2='1026' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='954' y='158' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='964' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='980' cy='205' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='997' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1014' cy='205' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1030' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='997.0' y='173' class='s b' text-anchor='middle'>TREN 16</text><circle cx='968' cy='192' r='7' class='f""
    & _c_cl16
VAR _s6 =
    ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='968' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CL</text><circle cx='986' cy='192' r='7' class='f""
    & _c_fl16
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='986' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>FL</text><circle cx='1026' cy='192' r='7' class='f""
    & _c_co16
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='1026' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CO</text><rect x='954' y='224' width='86' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tr16
    & ""' stroke-width='2'/><circle cx='1031' cy='233' r='4' class='f""
    & _c_tr16
    & ""'/><text x='961' y='237' class='s d'>O/W salida</text><text x='961' y='251' class='l'>""
    & _t_tr16
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 188 L1058 188' class='pg'/><rect x='1067' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1072' y1='158' x2='1072' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1096' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1101' y1='158' x2='1101' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1125' y='148' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1130' y1='158' x2='1130' y2='204' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1058' y='158' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='1068' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1084' cy='205' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1101' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1118' cy='205' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1134' cy='210' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='1101.0' y='173' class='s b' text-anchor='middle'>TREN 17</text><circle cx='1072' cy='192' r='7' class='f""
    & _c_cl17
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='1072' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CL</text><circle cx='1090' cy='192' r='7' class='f""
    & _c_fl17
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='1090' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>FL</text><circle cx='1130' cy='192' r='7' class='f""
    & _c_co17
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='1130' y='195' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CO</text><rect x='1058' y='224' width='86' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tr17
    & ""' stroke-width='2'/><circle cx='1135' cy='233' r='4' class='f""
    & _c_tr17
    & ""'/><text x='1065' y='237' class='s d'>O/W salida</text><text x='1065' y='251' class='l'>""
    & _t_tr17
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 328 L850 328' class='pg'/><rect x='859' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='864' y1='298' x2='864' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='888' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='893' y1='298' x2='893' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='917' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='922' y1='298' x2='922' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='850' y='298' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='860' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='876' cy='345' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='893' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='910' cy='345' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='926' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='893.0' y='313' class='s b' text-anchor='middle'>TREN 18</text><circle cx='864' cy='332' r='7' class='f""
    & _c_cl18
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='864' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CL</text><circle cx='882' cy='332' r='7' class='f""
    & _c_fl18
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='882' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>FL</text><circle cx='922' cy='332' r='7' class='f""
    & _c_co18
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='922' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CO</text><rect x='850' y='364' width='86' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tr18
    & ""' stroke-width='2'/><circle cx='927' cy='373' r='4' class='f""
    & _c_tr18
    & ""'/><text x='857' y='377' class='s d'>O/W salida</text><text x='857' y='391' class='l'>""
    & _t_tr18
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 328 L954 328' class='pg'/><rect x='963' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='968' y1='298' x2='968' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='992' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='997' y1='298' x2='997' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1021' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1026' y1='298' x2='1026' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='954' y='298' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='964' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='980' cy='345' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='997' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1014' cy='345' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1030' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='997.0' y='313' class='s b' text-anchor='middle'>TREN 19</text><circle cx='968' cy='332' r='7' class='f""
    & _c_cl19
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='968' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CL</text><circle cx='986' cy='332' r='7' class='f""
    & _c_fl19
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='986' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>FL</text><circle cx='1026' cy='332' r='7' class='f""
    & _c_co19
VAR _s7 =
    ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='1026' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CO</text><rect x='954' y='364' width='86' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tr19
    & ""' stroke-width='2'/><circle cx='1031' cy='373' r='4' class='f""
    & _c_tr19
    & ""'/><text x='961' y='377' class='s d'>O/W salida</text><text x='961' y='391' class='l'>""
    & _t_tr19
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 328 L1058 328' class='pg'/><rect x='1067' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1072' y1='298' x2='1072' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1096' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1101' y1='298' x2='1101' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1125' y='288' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1130' y1='298' x2='1130' y2='344' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1058' y='298' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='1068' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1084' cy='345' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1101' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1118' cy='345' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1134' cy='350' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='1101.0' y='313' class='s b' text-anchor='middle'>TREN 20</text><circle cx='1072' cy='332' r='7' class='f""
    & _c_cl20
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='1072' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CL</text><circle cx='1090' cy='332' r='7' class='f""
    & _c_fl20
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='1090' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>FL</text><circle cx='1130' cy='332' r='7' class='f""
    & _c_co20
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='1130' y='335' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CO</text><rect x='1058' y='364' width='86' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tr20
    & ""' stroke-width='2'/><circle cx='1135' cy='373' r='4' class='f""
    & _c_tr20
    & ""'/><text x='1065' y='377' class='s d'>O/W salida</text><text x='1065' y='391' class='l'>""
    & _t_tr20
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 468 L850 468' class='pg'/><rect x='859' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='864' y1='438' x2='864' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='888' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='893' y1='438' x2='893' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='917' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='922' y1='438' x2='922' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='850' y='438' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='860' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='876' cy='485' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='893' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='910' cy='485' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='926' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='893.0' y='453' class='s b' text-anchor='middle'>TREN 21</text><circle cx='864' cy='472' r='7' class='f""
    & _c_cl21
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='864' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CL</text><circle cx='882' cy='472' r='7' class='f""
    & _c_fl21
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='882' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>FL</text><circle cx='922' cy='472' r='7' class='f""
    & _c_co21
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='922' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CO</text><rect x='850' y='504' width='86' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tr21
    & ""' stroke-width='2'/><circle cx='927' cy='513' r='4' class='f""
    & _c_tr21
    & ""'/><text x='857' y='517' class='s d'>O/W salida</text><text x='857' y='531' class='l'>""
    & _t_tr21
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 468 L954 468' class='pg'/><rect x='963' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='968' y1='438' x2='968' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='992' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='997' y1='438' x2='997' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1021' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1026' y1='438' x2='1026' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='954' y='438' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='964' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='980' cy='485' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='997' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1014' cy='485' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1030' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='997.0' y='453' class='s b' text-anchor='middle'>TREN 22</text><circle cx='968' cy='472' r='7' class='f""
    & _c_cl22
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='968' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CL</text><circle cx='986' cy='472' r='7' class='f""
    & _c_fl22
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='986' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>FL</text><circle cx='1026' cy='472' r='7' class='f""
    & _c_co22
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='1026' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CO</text><rect x='954' y='504' width='86' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_tr22
    & ""' stroke-width='2'/><circle cx='1031' cy='513' r='4' class='f""
    & _c_tr22
VAR _s8 =
    ""'/><text x='961' y='517' class='s d'>O/W salida</text><text x='961' y='531' class='l'>""
    & _t_tr22
    & ""<tspan class='s d'> ppm</tspan></text><path d='M830 468 L1058 468' class='pg'/><rect x='1067' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1072' y1='438' x2='1072' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1096' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1101' y1='438' x2='1101' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1125' y='428' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='1130' y1='438' x2='1130' y2='484' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='1058' y='438' width='86' height='60' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='1068' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1084' cy='485' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1101' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1118' cy='485' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='1134' cy='490' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='1101.0' y='453' class='s b' text-anchor='middle'>TREN 23</text><circle cx='1072' cy='472' r='7' class='f""
    & _c_cl23
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='1072' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CL</text><circle cx='1090' cy='472' r='7' class='f""
    & _c_fl23
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='1090' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>FL</text><circle cx='1130' cy='472' r='7' class='f""
    & _c_co23
    & ""' stroke='rgb(246,246,246)' stroke-width='1.5'/><text x='1130' y='475' class='s b' text-anchor='middle' style='font-size:7px;fill:rgb(246,246,246)'>CO</text><rect x='1058' y='504' width='86' height='34' rx='4' fill='rgb(255,255,255)' class='s""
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
VAR _s9 =
    ""</tspan></text><text x='1206' y='319' class='s d'>Rec. ΔP <tspan class='b t""
    & _c_rc16
    & ""'>""
    & _t_rc16
    & ""</tspan></text><rect x='1298' y='244' width='80' height='44' rx='4' class='eq'/><path d='M1302 274 h72' stroke='rgb(170,150,100)' stroke-width='8' stroke-opacity='.7'/><text x='1306' y='261' class='s b'>F-17</text><circle cx='1368' cy='256' r='5' class='f""
    & _c_rc17
    & ""'/><text x='1298' y='304' class='s d'>NTU <tspan class='b t""
    & _c_nt17
    & ""'>""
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
VAR _s10 =
    ""</tspan></text><text x='1206' y='527' class='s d'>Rec. ΔP <tspan class='b t""
    & _c_rc20
    & ""'>""
    & _t_rc20
    & ""</tspan></text><rect x='1298' y='452' width='80' height='44' rx='4' class='eq'/><path d='M1302 482 h72' stroke='rgb(170,150,100)' stroke-width='8' stroke-opacity='.7'/><text x='1306' y='469' class='s b'>F-21</text><circle cx='1368' cy='464' r='5' class='f""
    & _c_rc21
    & ""'/><text x='1298' y='512' class='s d'>NTU <tspan class='b t""
    & _c_nt21
    & ""'>""
    & _t_nt21
    & ""</tspan></text><text x='1298' y='527' class='s d'>Rec. ΔP <tspan class='b t""
    & _c_rc21
    & ""'>""
    & _t_rc21
    & ""</tspan></text><text x='1206' y='572' class='s d'>● recuperación ΔP por retrolavado</text><text x='1206' y='586' class='s d'>verde ≥ 85 · ámbar 75–85 · rojo &lt; 75</text><path d='M1390 330 L1420 330' class='pw'/><path d='M1390 330 L1420 330' class='fl'/><text x='1436' y='112' class='h'>PISCINAS</text><path d='M1420 180 L1420 520' class='pw'/><path d='M1420 180 L1436 180' class='pw'/><path d='M1436 150 L1586 150 L1574 206 L1448 206Z' fill='url(#gp)' stroke='rgb(88,89,91)' stroke-width='1.5'/><text x='1511' y='172' class='s b' text-anchor='middle'>PISCINA 0002</text><text x='1511' y='188' class='s' text-anchor='middle' style='font-size:9px'>VERTIMIENTO</text><rect x='1436' y='212' width='48' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_p0ow
    & ""' stroke-width='2'/><text x='1460' y='225' class='s d' text-anchor='middle' style='font-size:9px'>G&amp;A</text><text x='1460' y='241' class='m b' text-anchor='middle'>""
    & _t_p0ow
    & ""</text><rect x='1488' y='212' width='48' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_p0ss
    & ""' stroke-width='2'/><text x='1512' y='225' class='s d' text-anchor='middle' style='font-size:9px'>SST</text><text x='1512' y='241' class='m b' text-anchor='middle'>""
    & _t_p0ss
    & ""</text><rect x='1540' y='212' width='48' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_p0ph
    & ""' stroke-width='2'/><text x='1564' y='225' class='s d' text-anchor='middle' style='font-size:9px'>pH</text><text x='1564' y='241' class='m b' text-anchor='middle'>""
    & _t_p0ph
    & ""</text><path d='M1420 330 L1436 330' class='pw'/><path d='M1436 300 L1586 300 L1574 356 L1448 356Z' fill='url(#gp)' stroke='rgb(88,89,91)' stroke-width='1.5'/><text x='1511' y='322' class='s b' text-anchor='middle'>PISCINA 0004</text><text x='1511' y='338' class='s' text-anchor='middle' style='font-size:9px'>VERTIMIENTO</text><rect x='1436' y='362' width='48' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_p1ow
    & ""' stroke-width='2'/><text x='1460' y='375' class='s d' text-anchor='middle' style='font-size:9px'>G&amp;A</text><text x='1460' y='391' class='m b' text-anchor='middle'>""
    & _t_p1ow
    & ""</text><rect x='1488' y='362' width='48' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_p1ss
    & ""' stroke-width='2'/><text x='1512' y='375' class='s d' text-anchor='middle' style='font-size:9px'>SST</text><text x='1512' y='391' class='m b' text-anchor='middle'>""
    & _t_p1ss
    & ""</text><rect x='1540' y='362' width='48' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_p1ph
    & ""' stroke-width='2'/><text x='1564' y='375' class='s d' text-anchor='middle' style='font-size:9px'>pH</text><text x='1564' y='391' class='m b' text-anchor='middle'>""
    & _t_p1ph
    & ""</text><path d='M1420 480 L1436 480' class='pw'/><path d='M1436 450 L1586 450 L1574 506 L1448 506Z' fill='url(#gp)' stroke='rgb(88,89,91)' stroke-width='1.5'/><text x='1511' y='472' class='s b' text-anchor='middle'>PISCINA 0005</text><text x='1511' y='488' class='s' text-anchor='middle' style='font-size:9px'>INYECCIÓN</text><rect x='1436' y='512' width='48' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_p2ow
VAR _s11 =
    ""' stroke-width='2'/><text x='1460' y='525' class='s d' text-anchor='middle' style='font-size:9px'>G&amp;A</text><text x='1460' y='541' class='m b' text-anchor='middle'>""
    & _t_p2ow
    & ""</text><rect x='1488' y='512' width='48' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_p2ss
    & ""' stroke-width='2'/><text x='1512' y='525' class='s d' text-anchor='middle' style='font-size:9px'>SST</text><text x='1512' y='541' class='m b' text-anchor='middle'>""
    & _t_p2ss
    & ""</text><rect x='1540' y='512' width='48' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_p2nt
    & ""' stroke-width='2'/><text x='1564' y='525' class='s d' text-anchor='middle' style='font-size:9px'>NTU</text><text x='1564' y='541' class='m b' text-anchor='middle'>""
    & _t_p2nt
    & ""</text><path d='M1511 546 L1511 590 L1560 590' class='pw'/><path d='M1511 546 L1511 590 L1560 590' class='fl'/><path d='M1560 580 L1584 590 L1560 600Z' fill='rgb(40,122,192)'/><text x='1500' y='612' class='s b' text-anchor='end'>Flowserve vert. → PAD DE INYECCIÓN</text><rect x='20' y='640' width='760' height='230' rx='6' class='pn'/><text x='34' y='662' class='h'>REMOCIÓN DE ACEITE EN AGUA · O/W ppm (ESCALA LOG)</text><line x1='74' x2='766' y1='844' y2='844' stroke='rgb(209,211,212)'/><text x='70' y='848.0' class='s d' text-anchor='end'>0,1</text><line x1='74' x2='766' y1='812' y2='812' stroke='rgb(209,211,212)'/><text x='70' y='816.0' class='s d' text-anchor='end'>1</text><line x1='74' x2='766' y1='780' y2='780' stroke='rgb(209,211,212)'/><text x='70' y='784.0' class='s d' text-anchor='end'>10</text><line x1='74' x2='766' y1='748' y2='748' stroke='rgb(209,211,212)'/><text x='70' y='752.0' class='s d' text-anchor='end'>100</text><line x1='74' x2='766' y1='716' y2='716' stroke='rgb(209,211,212)'/><text x='70' y='720.0' class='s d' text-anchor='end'>1000</text><line x1='74' x2='766' y1='684' y2='684' stroke='rgb(209,211,212)'/><text x='70' y='688.0' class='s d' text-anchor='end'>10000</text><line x1='74' x2='766' y1='790' y2='790' stroke='rgb(204,0,0)' stroke-dasharray='6 4'/><text x='766' y='662' class='s talm' text-anchor='end'>- - límite inyección 5 ppm</text><g transform='translate(103,844) scale(1,-1)'><rect x='0' y='0' width='68' height='""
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
VAR _s12 =
    ""</text><g transform='translate(669,844) scale(1,-1)'><rect x='0' y='0' width='68' height='""
    & FORMAT ( _n_now_pi, ""0"" )
    & ""' rx='3' fill='rgb(70,120,170)'/></g><text x='703.3333333333333' y='860' class='s d' text-anchor='middle'>Piscinas</text><text x='703' y='838' class='m b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_now_pi, ""0"" )
    & "")'>""
    & _t_ow_pi
    & ""</text><rect x='800' y='640' width='420' height='230' rx='6' class='pn'/><text x='814' y='662' class='h'>RETROLAVADOS DE FILTROS</text><rect x='814' y='680' width='125' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_dp_a_c
    & ""' stroke-width='2'/><circle cx='930' cy='689' r='4' class='f""
    & _c_dp_a_c
    & ""'/><text x='821' y='693' class='s d'>ΔP antes prom.</text><text x='821' y='707' class='l'>""
    & _t_dp_a
    & ""<tspan class='s d'> psi</tspan></text><rect x='949' y='680' width='125' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_dp_d
    & ""' stroke-width='2'/><circle cx='1065' cy='689' r='4' class='f""
    & _c_dp_d
    & ""'/><text x='956' y='693' class='s d'>ΔP después prom.</text><text x='956' y='707' class='l'>""
    & _t_dp_d
    & ""<tspan class='s d'> psi</tspan></text><rect x='1084' y='680' width='125' height='34' rx='4' fill='rgb(255,255,255)' class='s""
    & _c_ret_rec
    & ""' stroke-width='2'/><circle cx='1200' cy='689' r='4' class='f""
    & _c_ret_rec
    & ""'/><text x='1091' y='693' class='s d'>Recuperación ΔP</text><text x='1091' y='707' class='l'>""
    & _t_ret_rec
    & ""<tspan class='s d'> </tspan></text><text x='814' y='750' class='s d'>ΔP antes vs después (0–20 psi)</text><rect x='814' y='760' width='280' height='16' rx='3' fill='rgb(230,231,232)'/><rect x='814' y='760' width='""
    & FORMAT ( _n_bda, ""0"" )
    & ""' height='16' rx='3' fill='rgb(242,169,0)'/><rect x='814' y='782' width='280' height='16' rx='3' fill='rgb(230,231,232)'/><rect x='814' y='782' width='""
    & FORMAT ( _n_bdd, ""0"" )
    & ""' height='16' rx='3' fill='rgb(46,133,64)'/><text x='1100' y='773' class='s d'>antes</text><text x='1100' y='795' class='s d'>después</text><rect x='1168' y='726' width='34' height='70' fill='rgb(30,40,200)' stroke='rgb(140,150,240)'/><path d='M1168 796 L1185 820 L1202 796Z' fill='rgb(30,40,200)'/><text x='1185' y='840' class='s d' text-anchor='middle' style='font-size:10px'>Decantador</text><text x='814' y='830' class='s d'>Setpoint ""
    & _t_dp_sp
    & "" psi · lecho limpio 3 psi</text><text x='814' y='846' class='s d'>Agua de retrolavado → decantador → piscina de retrolavado</text><rect x='1240' y='640' width='344' height='230' rx='6' class='pn'/><text x='1254' y='662' class='h'>RESUMEN DE ALARMAS</text><text x='1254' y='700' class='l b talm'>""
    & FORMAT ( _n_al_p, ""0"" )
    & ""</text><text x='1290' y='699' class='s d'>Bombas fuera de ±10 % (de 37)</text><text x='1254' y='734' class='l b talm'>""
    & FORMAT ( _n_al_q, ""0"" )
    & ""</text><text x='1290' y='733' class='s d'>Puntos de calidad en atención/alarma</text><text x='1254' y='768' class='l b'>""
    & _t_ret_n
    & ""</text><text x='1290' y='767' class='s d'>Retrolavados en el periodo</text><text x='1254' y='800' class='s d'>Ref. proceso (propuesta): FWKO O/W ≤ 400 · skim ≤ 150</text><text x='1254' y='816' class='s d'>trenes ≤ 30 ppm · filtros ≤ 25 NTU</text><text x='1254' y='840' class='s d'>Vert.: G&amp;A ≤ 1 · SST ≤ 5 · pH 6–9</text><text x='1254' y='856' class='s d'>Iny.: G&amp;A ≤ 5 · SST ≤ 5 · NTU ≤ 50</text><circle cx='24' cy='892' r='6' class='fok'/><text x='36' y='896' class='s d'>En rango / objetivo ±10 %</text><circle cx='199' cy='892' r='6' class='fwarn'/><text x='211' y='896' class='s d'>Atención</text><circle cx='374' cy='892' r='6' class='falm'/><text x='386' y='896' class='s d'>Alarma</text><circle cx='549' cy='892' r='6' class='fnd'/><text x='561' y='896' class='s d'>Sin dato</text><rect class='hot ""
    & _c_hhsFWKO1
    & ""' data-eq='FWKO 1' x='36' y='138' width='352' height='80' rx='8'/><rect class='hot ""
    & _c_hhsFWKO2
VAR _s13 =
    ""' data-eq='FWKO 2' x='36' y='233' width='352' height='80' rx='8'/><rect class='hot ""
    & _c_hhsFWKO3
    & ""' data-eq='FWKO 3' x='36' y='328' width='352' height='80' rx='8'/><rect class='hot ""
    & _c_hhsFWKO4
    & ""' data-eq='FWKO 4' x='36' y='423' width='352' height='80' rx='8'/><rect class='hot ""
    & _c_hhsFWKO5
    & ""' data-eq='FWKO 5' x='36' y='518' width='352' height='80' rx='8'/><rect class='hot ""
    & _c_hhsSKIM1
    & ""' data-eq='SKIM 1' x='419' y='222' width='74' height='206' rx='8'/><rect class='hot ""
    & _c_hhsSKIM2
    & ""' data-eq='SKIM 2' x='497' y='222' width='74' height='206' rx='8'/><rect class='hot ""
    & _c_hhsSKIM3
    & ""' data-eq='SKIM 3' x='575' y='222' width='74' height='206' rx='8'/><rect class='hot ""
    & _c_hhsSKIM4
    & ""' data-eq='SKIM 4' x='653' y='222' width='74' height='206' rx='8'/><rect class='hot ""
    & _c_hhsTREN15
    & ""' data-eq='TREN 15' x='844' y='144' width='98' height='118' rx='8'/><rect class='hot ""
    & _c_hhsTREN16
    & ""' data-eq='TREN 16' x='948' y='144' width='98' height='118' rx='8'/><rect class='hot ""
    & _c_hhsTREN17
    & ""' data-eq='TREN 17' x='1052' y='144' width='98' height='118' rx='8'/><rect class='hot ""
    & _c_hhsTREN18
    & ""' data-eq='TREN 18' x='844' y='284' width='98' height='118' rx='8'/><rect class='hot ""
    & _c_hhsTREN19
    & ""' data-eq='TREN 19' x='948' y='284' width='98' height='118' rx='8'/><rect class='hot ""
    & _c_hhsTREN20
    & ""' data-eq='TREN 20' x='1052' y='284' width='98' height='118' rx='8'/><rect class='hot ""
    & _c_hhsTREN21
    & ""' data-eq='TREN 21' x='844' y='424' width='98' height='118' rx='8'/><rect class='hot ""
    & _c_hhsTREN22
    & ""' data-eq='TREN 22' x='948' y='424' width='98' height='118' rx='8'/><rect class='hot ""
    & _c_hhsTREN23
    & ""' data-eq='TREN 23' x='1052' y='424' width='98' height='118' rx='8'/><rect class='hot ""
    & _c_hhsFILTROSTREN14
    & ""' data-eq='FILTROS TREN 14' x='1200' y='134' width='92' height='90' rx='8'/><rect class='hot ""
    & _c_hhsFILTROSTREN15
    & ""' data-eq='FILTROS TREN 15' x='1292' y='134' width='92' height='90' rx='8'/><rect class='hot ""
    & _c_hhsFILTROSTREN16
    & ""' data-eq='FILTROS TREN 16' x='1200' y='238' width='92' height='90' rx='8'/><rect class='hot ""
    & _c_hhsFILTROSTREN17
VAR _s14 =
    ""' data-eq='FILTROS TREN 17' x='1292' y='238' width='92' height='90' rx='8'/><rect class='hot ""
    & _c_hhsFILTROSTREN18
    & ""' data-eq='FILTROS TREN 18' x='1200' y='342' width='92' height='90' rx='8'/><rect class='hot ""
    & _c_hhsFILTROSTREN19
    & ""' data-eq='FILTROS TREN 19' x='1292' y='342' width='92' height='90' rx='8'/><rect class='hot ""
    & _c_hhsFILTROSTREN20
    & ""' data-eq='FILTROS TREN 20' x='1200' y='446' width='92' height='90' rx='8'/><rect class='hot ""
    & _c_hhsFILTROSTREN21
    & ""' data-eq='FILTROS TREN 21' x='1292' y='446' width='92' height='90' rx='8'/><rect class='hot ""
    & _c_hhsPISCINA0002Vertimiento
    & ""' data-eq='PISCINA 0002 · Vertimiento' x='1430' y='144' width='162' height='108' rx='8'/><rect class='hot ""
    & _c_hhsPISCINA0004Vertimiento
    & ""' data-eq='PISCINA 0004 · Vertimiento' x='1430' y='294' width='162' height='108' rx='8'/><rect class='hot {{c:hhsPISCINA0005Inyección}}' data-eq='PISCINA 0005 · Inyección' x='1430' y='444' width='162' height='108' rx='8'/></svg>""
VAR _svg = _s0 & _s1 & _s2 & _s3 & _s4 & _s5 & _s6 & _s7 & _s8 & _s9 & _s10 & _s11 & _s12 & _s13 & _s14
RETURN
    ""data:image/svg+xml;utf8,"" & SUBSTITUTE ( SUBSTITUTE ( _svg, ""%"", ""%25"" ), ""#"", ""%23"" )");
Crear("Retrolavados", "SCADA Retrolavados SVG", @"// SCADA Retro SVG · generado automáticamente. Data category = Image URL.
// Usa solo medidas y columnas que ya existen en Tablero_Diario_Rubiales.
VAR _ret_n = CALCULATE ( [N° retrolavados], REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _ret_rec = CALCULATE ( [Recuperación ΔP %], REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _carr = CALCULATE ( [Carrera entre retrolavados h], REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _qpr = CALCULATE ( [Química por retrolavado gal], REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _remo = CALCULATE ( [Remojo promedio min], REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _qtot = CALCULATE ( [Química remojo gal], REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dpg = CALCULATE ( [ΔP recuperado por galón], REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _frt = CALCULATE ( [Filtros retrolavados], REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dp_sp = CALCULATE ( [Setpoint retrolavado psi], REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dp_a = CALCULATE ( [ΔP antes promedio psi], REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dp_d = CALCULATE ( [ΔP después promedio psi], REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _n14 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Tren] = ""TREN 14"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rA14 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO A TREN 14"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aA14 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 14"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dA14 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 14"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kA14 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO A TREN 14"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tA14 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 14"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rB14 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO B TREN 14"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aB14 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 14"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dB14 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 14"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kB14 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO B TREN 14"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tB14 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO B TREN 14"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rC14 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO C TREN 14"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aC14 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 14"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dC14 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 14"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kC14 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO C TREN 14"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tC14 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO C TREN 14"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _n15 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Tren] = ""TREN 15"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rA15 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO A TREN 15"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aA15 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 15"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dA15 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 15"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kA15 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO A TREN 15"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tA15 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 15"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rB15 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO B TREN 15"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aB15 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 15"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dB15 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 15"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kB15 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO B TREN 15"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tB15 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO B TREN 15"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rC15 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO C TREN 15"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aC15 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 15"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dC15 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 15"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kC15 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO C TREN 15"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tC15 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO C TREN 15"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _n16 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Tren] = ""TREN 16"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rA16 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO A TREN 16"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aA16 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 16"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dA16 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 16"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kA16 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO A TREN 16"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tA16 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 16"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rB16 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO B TREN 16"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aB16 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 16"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dB16 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 16"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kB16 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO B TREN 16"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tB16 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO B TREN 16"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rC16 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO C TREN 16"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aC16 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 16"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dC16 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 16"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kC16 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO C TREN 16"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tC16 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO C TREN 16"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _n17 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Tren] = ""TREN 17"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rA17 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO A TREN 17"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aA17 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 17"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dA17 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 17"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kA17 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO A TREN 17"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tA17 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 17"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rB17 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO B TREN 17"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aB17 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 17"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dB17 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 17"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kB17 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO B TREN 17"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tB17 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO B TREN 17"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rC17 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO C TREN 17"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aC17 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 17"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dC17 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 17"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kC17 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO C TREN 17"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tC17 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO C TREN 17"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _n18 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Tren] = ""TREN 18"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rA18 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO A TREN 18"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aA18 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 18"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dA18 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 18"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kA18 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO A TREN 18"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tA18 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 18"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rB18 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO B TREN 18"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aB18 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 18"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dB18 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 18"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kB18 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO B TREN 18"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tB18 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO B TREN 18"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rC18 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO C TREN 18"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aC18 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 18"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dC18 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 18"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kC18 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO C TREN 18"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tC18 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO C TREN 18"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _n19 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Tren] = ""TREN 19"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rA19 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO A TREN 19"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aA19 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 19"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dA19 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 19"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kA19 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO A TREN 19"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tA19 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 19"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rB19 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO B TREN 19"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aB19 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 19"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dB19 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 19"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kB19 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO B TREN 19"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tB19 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO B TREN 19"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rC19 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO C TREN 19"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aC19 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 19"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dC19 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 19"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kC19 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO C TREN 19"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tC19 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO C TREN 19"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _n20 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Tren] = ""TREN 20"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rA20 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO A TREN 20"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aA20 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 20"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dA20 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 20"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kA20 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO A TREN 20"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tA20 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 20"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rB20 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO B TREN 20"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aB20 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 20"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dB20 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 20"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kB20 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO B TREN 20"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tB20 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO B TREN 20"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rC20 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO C TREN 20"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aC20 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 20"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dC20 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 20"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kC20 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO C TREN 20"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tC20 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO C TREN 20"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _n21 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Tren] = ""TREN 21"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rA21 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO A TREN 21"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aA21 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 21"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dA21 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO A TREN 21"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kA21 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO A TREN 21"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tA21 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO A TREN 21"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rB21 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO B TREN 21"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aB21 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 21"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dB21 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO B TREN 21"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kB21 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO B TREN 21"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tB21 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO B TREN 21"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _rC21 = CALCULATE ( CALCULATE ( [Recuperación ΔP %], Retrolavados[Filtro] = ""FILTRO C TREN 21"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _aC21 = CALCULATE ( CALCULATE ( [ΔP antes promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 21"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _dC21 = CALCULATE ( CALCULATE ( [ΔP después promedio psi], Retrolavados[Filtro] = ""FILTRO C TREN 21"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _kC21 = CALCULATE ( CALCULATE ( [N° retrolavados], Retrolavados[Filtro] = ""FILTRO C TREN 21"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _tC21 = CALCULATE ( CALCULATE ( [NTU promedio], REMOVEFILTERS ( Dim_Muestras_Agua ), Dim_Muestras_Agua[Punto de muestra] IN { ""FILTRO C TREN 21"" } ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _c14 = CALCULATE ( CALCULATE ( [Carrera entre retrolavados h], Retrolavados[Tren] = ""TREN 14"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _q14 = CALCULATE ( CALCULATE ( [Química por retrolavado gal], Retrolavados[Tren] = ""TREN 14"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _c15 = CALCULATE ( CALCULATE ( [Carrera entre retrolavados h], Retrolavados[Tren] = ""TREN 15"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _q15 = CALCULATE ( CALCULATE ( [Química por retrolavado gal], Retrolavados[Tren] = ""TREN 15"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _c16 = CALCULATE ( CALCULATE ( [Carrera entre retrolavados h], Retrolavados[Tren] = ""TREN 16"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _q16 = CALCULATE ( CALCULATE ( [Química por retrolavado gal], Retrolavados[Tren] = ""TREN 16"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _c17 = CALCULATE ( CALCULATE ( [Carrera entre retrolavados h], Retrolavados[Tren] = ""TREN 17"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _q17 = CALCULATE ( CALCULATE ( [Química por retrolavado gal], Retrolavados[Tren] = ""TREN 17"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _c18 = CALCULATE ( CALCULATE ( [Carrera entre retrolavados h], Retrolavados[Tren] = ""TREN 18"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _q18 = CALCULATE ( CALCULATE ( [Química por retrolavado gal], Retrolavados[Tren] = ""TREN 18"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _c19 = CALCULATE ( CALCULATE ( [Carrera entre retrolavados h], Retrolavados[Tren] = ""TREN 19"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _q19 = CALCULATE ( CALCULATE ( [Química por retrolavado gal], Retrolavados[Tren] = ""TREN 19"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _c20 = CALCULATE ( CALCULATE ( [Carrera entre retrolavados h], Retrolavados[Tren] = ""TREN 20"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _q20 = CALCULATE ( CALCULATE ( [Química por retrolavado gal], Retrolavados[Tren] = ""TREN 20"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _c21 = CALCULATE ( CALCULATE ( [Carrera entre retrolavados h], Retrolavados[Tren] = ""TREN 21"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _q21 = CALCULATE ( CALCULATE ( [Química por retrolavado gal], Retrolavados[Tren] = ""TREN 21"" ), REMOVEFILTERS ( Retrolavados[Tren] ), REMOVEFILTERS ( Retrolavados[Filtro] ) )
VAR _hsTREN14 = ( ISFILTERED ( Retrolavados[Tren] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Tren] ), Retrolavados[Tren] IN { ""TREN 14"" } ) ) ) || ( ISFILTERED ( Retrolavados[Filtro] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Filtro] ), Retrolavados[Filtro] IN { ""FILTRO A TREN 14"", ""FILTRO B TREN 14"", ""FILTRO C TREN 14"" } ) ) )
VAR _hsTREN15 = ( ISFILTERED ( Retrolavados[Tren] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Tren] ), Retrolavados[Tren] IN { ""TREN 15"" } ) ) ) || ( ISFILTERED ( Retrolavados[Filtro] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Filtro] ), Retrolavados[Filtro] IN { ""FILTRO A TREN 15"", ""FILTRO B TREN 15"", ""FILTRO C TREN 15"" } ) ) )
VAR _hsTREN16 = ( ISFILTERED ( Retrolavados[Tren] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Tren] ), Retrolavados[Tren] IN { ""TREN 16"" } ) ) ) || ( ISFILTERED ( Retrolavados[Filtro] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Filtro] ), Retrolavados[Filtro] IN { ""FILTRO A TREN 16"", ""FILTRO B TREN 16"", ""FILTRO C TREN 16"" } ) ) )
VAR _hsTREN17 = ( ISFILTERED ( Retrolavados[Tren] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Tren] ), Retrolavados[Tren] IN { ""TREN 17"" } ) ) ) || ( ISFILTERED ( Retrolavados[Filtro] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Filtro] ), Retrolavados[Filtro] IN { ""FILTRO A TREN 17"", ""FILTRO B TREN 17"", ""FILTRO C TREN 17"" } ) ) )
VAR _hsTREN18 = ( ISFILTERED ( Retrolavados[Tren] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Tren] ), Retrolavados[Tren] IN { ""TREN 18"" } ) ) ) || ( ISFILTERED ( Retrolavados[Filtro] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Filtro] ), Retrolavados[Filtro] IN { ""FILTRO A TREN 18"", ""FILTRO B TREN 18"", ""FILTRO C TREN 18"" } ) ) )
VAR _hsTREN19 = ( ISFILTERED ( Retrolavados[Tren] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Tren] ), Retrolavados[Tren] IN { ""TREN 19"" } ) ) ) || ( ISFILTERED ( Retrolavados[Filtro] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Filtro] ), Retrolavados[Filtro] IN { ""FILTRO A TREN 19"", ""FILTRO B TREN 19"", ""FILTRO C TREN 19"" } ) ) )
VAR _hsTREN20 = ( ISFILTERED ( Retrolavados[Tren] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Tren] ), Retrolavados[Tren] IN { ""TREN 20"" } ) ) ) || ( ISFILTERED ( Retrolavados[Filtro] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Filtro] ), Retrolavados[Filtro] IN { ""FILTRO A TREN 20"", ""FILTRO B TREN 20"", ""FILTRO C TREN 20"" } ) ) )
VAR _hsTREN21 = ( ISFILTERED ( Retrolavados[Tren] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Tren] ), Retrolavados[Tren] IN { ""TREN 21"" } ) ) ) || ( ISFILTERED ( Retrolavados[Filtro] ) && NOT ISEMPTY ( FILTER ( VALUES ( Retrolavados[Filtro] ), Retrolavados[Filtro] IN { ""FILTRO A TREN 21"", ""FILTRO B TREN 21"", ""FILTRO C TREN 21"" } ) ) )
VAR _c_hhsTREN14 = IF ( _hsTREN14, ""hl"", ""nh"" )
VAR _c_hhsTREN15 = IF ( _hsTREN15, ""hl"", ""nh"" )
VAR _c_hhsTREN16 = IF ( _hsTREN16, ""hl"", ""nh"" )
VAR _c_hhsTREN17 = IF ( _hsTREN17, ""hl"", ""nh"" )
VAR _c_hhsTREN18 = IF ( _hsTREN18, ""hl"", ""nh"" )
VAR _c_hhsTREN19 = IF ( _hsTREN19, ""hl"", ""nh"" )
VAR _c_hhsTREN20 = IF ( _hsTREN20, ""hl"", ""nh"" )
VAR _c_hhsTREN21 = IF ( _hsTREN21, ""hl"", ""nh"" )
VAR _c_rA14 = IF ( ISBLANK ( _rA14 ), ""nd"", IF ( _rA14 >= 0.85, ""ok"", IF ( _rA14 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rA15 = IF ( ISBLANK ( _rA15 ), ""nd"", IF ( _rA15 >= 0.85, ""ok"", IF ( _rA15 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rA16 = IF ( ISBLANK ( _rA16 ), ""nd"", IF ( _rA16 >= 0.85, ""ok"", IF ( _rA16 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rA17 = IF ( ISBLANK ( _rA17 ), ""nd"", IF ( _rA17 >= 0.85, ""ok"", IF ( _rA17 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rA18 = IF ( ISBLANK ( _rA18 ), ""nd"", IF ( _rA18 >= 0.85, ""ok"", IF ( _rA18 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rA19 = IF ( ISBLANK ( _rA19 ), ""nd"", IF ( _rA19 >= 0.85, ""ok"", IF ( _rA19 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rA20 = IF ( ISBLANK ( _rA20 ), ""nd"", IF ( _rA20 >= 0.85, ""ok"", IF ( _rA20 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rA21 = IF ( ISBLANK ( _rA21 ), ""nd"", IF ( _rA21 >= 0.85, ""ok"", IF ( _rA21 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rB14 = IF ( ISBLANK ( _rB14 ), ""nd"", IF ( _rB14 >= 0.85, ""ok"", IF ( _rB14 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rB15 = IF ( ISBLANK ( _rB15 ), ""nd"", IF ( _rB15 >= 0.85, ""ok"", IF ( _rB15 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rB16 = IF ( ISBLANK ( _rB16 ), ""nd"", IF ( _rB16 >= 0.85, ""ok"", IF ( _rB16 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rB17 = IF ( ISBLANK ( _rB17 ), ""nd"", IF ( _rB17 >= 0.85, ""ok"", IF ( _rB17 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rB18 = IF ( ISBLANK ( _rB18 ), ""nd"", IF ( _rB18 >= 0.85, ""ok"", IF ( _rB18 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rB19 = IF ( ISBLANK ( _rB19 ), ""nd"", IF ( _rB19 >= 0.85, ""ok"", IF ( _rB19 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rB20 = IF ( ISBLANK ( _rB20 ), ""nd"", IF ( _rB20 >= 0.85, ""ok"", IF ( _rB20 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rB21 = IF ( ISBLANK ( _rB21 ), ""nd"", IF ( _rB21 >= 0.85, ""ok"", IF ( _rB21 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rC14 = IF ( ISBLANK ( _rC14 ), ""nd"", IF ( _rC14 >= 0.85, ""ok"", IF ( _rC14 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rC15 = IF ( ISBLANK ( _rC15 ), ""nd"", IF ( _rC15 >= 0.85, ""ok"", IF ( _rC15 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rC16 = IF ( ISBLANK ( _rC16 ), ""nd"", IF ( _rC16 >= 0.85, ""ok"", IF ( _rC16 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rC17 = IF ( ISBLANK ( _rC17 ), ""nd"", IF ( _rC17 >= 0.85, ""ok"", IF ( _rC17 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rC18 = IF ( ISBLANK ( _rC18 ), ""nd"", IF ( _rC18 >= 0.85, ""ok"", IF ( _rC18 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rC19 = IF ( ISBLANK ( _rC19 ), ""nd"", IF ( _rC19 >= 0.85, ""ok"", IF ( _rC19 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rC20 = IF ( ISBLANK ( _rC20 ), ""nd"", IF ( _rC20 >= 0.85, ""ok"", IF ( _rC20 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_rC21 = IF ( ISBLANK ( _rC21 ), ""nd"", IF ( _rC21 >= 0.85, ""ok"", IF ( _rC21 >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_ret_rec = IF ( ISBLANK ( _ret_rec ), ""nd"", IF ( _ret_rec >= 0.85, ""ok"", IF ( _ret_rec >= 0.75, ""warn"", ""alm"" ) ) )
VAR _c_tA14 = IF ( ISBLANK ( _tA14 ) || ISBLANK ( 25 ), ""nd"", IF ( _tA14 <= 0.85 * 25, ""ok"", IF ( _tA14 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tA15 = IF ( ISBLANK ( _tA15 ) || ISBLANK ( 25 ), ""nd"", IF ( _tA15 <= 0.85 * 25, ""ok"", IF ( _tA15 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tA16 = IF ( ISBLANK ( _tA16 ) || ISBLANK ( 25 ), ""nd"", IF ( _tA16 <= 0.85 * 25, ""ok"", IF ( _tA16 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tA17 = IF ( ISBLANK ( _tA17 ) || ISBLANK ( 25 ), ""nd"", IF ( _tA17 <= 0.85 * 25, ""ok"", IF ( _tA17 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tA18 = IF ( ISBLANK ( _tA18 ) || ISBLANK ( 25 ), ""nd"", IF ( _tA18 <= 0.85 * 25, ""ok"", IF ( _tA18 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tA19 = IF ( ISBLANK ( _tA19 ) || ISBLANK ( 25 ), ""nd"", IF ( _tA19 <= 0.85 * 25, ""ok"", IF ( _tA19 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tA20 = IF ( ISBLANK ( _tA20 ) || ISBLANK ( 25 ), ""nd"", IF ( _tA20 <= 0.85 * 25, ""ok"", IF ( _tA20 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tA21 = IF ( ISBLANK ( _tA21 ) || ISBLANK ( 25 ), ""nd"", IF ( _tA21 <= 0.85 * 25, ""ok"", IF ( _tA21 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tB14 = IF ( ISBLANK ( _tB14 ) || ISBLANK ( 25 ), ""nd"", IF ( _tB14 <= 0.85 * 25, ""ok"", IF ( _tB14 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tB15 = IF ( ISBLANK ( _tB15 ) || ISBLANK ( 25 ), ""nd"", IF ( _tB15 <= 0.85 * 25, ""ok"", IF ( _tB15 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tB16 = IF ( ISBLANK ( _tB16 ) || ISBLANK ( 25 ), ""nd"", IF ( _tB16 <= 0.85 * 25, ""ok"", IF ( _tB16 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tB17 = IF ( ISBLANK ( _tB17 ) || ISBLANK ( 25 ), ""nd"", IF ( _tB17 <= 0.85 * 25, ""ok"", IF ( _tB17 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tB18 = IF ( ISBLANK ( _tB18 ) || ISBLANK ( 25 ), ""nd"", IF ( _tB18 <= 0.85 * 25, ""ok"", IF ( _tB18 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tB19 = IF ( ISBLANK ( _tB19 ) || ISBLANK ( 25 ), ""nd"", IF ( _tB19 <= 0.85 * 25, ""ok"", IF ( _tB19 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tB20 = IF ( ISBLANK ( _tB20 ) || ISBLANK ( 25 ), ""nd"", IF ( _tB20 <= 0.85 * 25, ""ok"", IF ( _tB20 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tB21 = IF ( ISBLANK ( _tB21 ) || ISBLANK ( 25 ), ""nd"", IF ( _tB21 <= 0.85 * 25, ""ok"", IF ( _tB21 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tC14 = IF ( ISBLANK ( _tC14 ) || ISBLANK ( 25 ), ""nd"", IF ( _tC14 <= 0.85 * 25, ""ok"", IF ( _tC14 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tC15 = IF ( ISBLANK ( _tC15 ) || ISBLANK ( 25 ), ""nd"", IF ( _tC15 <= 0.85 * 25, ""ok"", IF ( _tC15 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tC16 = IF ( ISBLANK ( _tC16 ) || ISBLANK ( 25 ), ""nd"", IF ( _tC16 <= 0.85 * 25, ""ok"", IF ( _tC16 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tC17 = IF ( ISBLANK ( _tC17 ) || ISBLANK ( 25 ), ""nd"", IF ( _tC17 <= 0.85 * 25, ""ok"", IF ( _tC17 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tC18 = IF ( ISBLANK ( _tC18 ) || ISBLANK ( 25 ), ""nd"", IF ( _tC18 <= 0.85 * 25, ""ok"", IF ( _tC18 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tC19 = IF ( ISBLANK ( _tC19 ) || ISBLANK ( 25 ), ""nd"", IF ( _tC19 <= 0.85 * 25, ""ok"", IF ( _tC19 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tC20 = IF ( ISBLANK ( _tC20 ) || ISBLANK ( 25 ), ""nd"", IF ( _tC20 <= 0.85 * 25, ""ok"", IF ( _tC20 <= 25, ""warn"", ""alm"" ) ) )
VAR _c_tC21 = IF ( ISBLANK ( _tC21 ) || ISBLANK ( 25 ), ""nd"", IF ( _tC21 <= 0.85 * 25, ""ok"", IF ( _tC21 <= 25, ""warn"", ""alm"" ) ) )
VAR _n_haA14 = IF ( ISBLANK ( _aA14 ) || _aA14 <= 0, 0, ROUND ( 100 * MIN ( _aA14, 20 ) / 20, 0 ) )
VAR _n_hdA14 = IF ( ISBLANK ( _dA14 ) || _dA14 <= 0, 0, ROUND ( 100 * MIN ( _dA14, 20 ) / 20, 0 ) )
VAR _n_haB14 = IF ( ISBLANK ( _aB14 ) || _aB14 <= 0, 0, ROUND ( 100 * MIN ( _aB14, 20 ) / 20, 0 ) )
VAR _n_hdB14 = IF ( ISBLANK ( _dB14 ) || _dB14 <= 0, 0, ROUND ( 100 * MIN ( _dB14, 20 ) / 20, 0 ) )
VAR _n_haC14 = IF ( ISBLANK ( _aC14 ) || _aC14 <= 0, 0, ROUND ( 100 * MIN ( _aC14, 20 ) / 20, 0 ) )
VAR _n_hdC14 = IF ( ISBLANK ( _dC14 ) || _dC14 <= 0, 0, ROUND ( 100 * MIN ( _dC14, 20 ) / 20, 0 ) )
VAR _n_haA15 = IF ( ISBLANK ( _aA15 ) || _aA15 <= 0, 0, ROUND ( 100 * MIN ( _aA15, 20 ) / 20, 0 ) )
VAR _n_hdA15 = IF ( ISBLANK ( _dA15 ) || _dA15 <= 0, 0, ROUND ( 100 * MIN ( _dA15, 20 ) / 20, 0 ) )
VAR _n_haB15 = IF ( ISBLANK ( _aB15 ) || _aB15 <= 0, 0, ROUND ( 100 * MIN ( _aB15, 20 ) / 20, 0 ) )
VAR _n_hdB15 = IF ( ISBLANK ( _dB15 ) || _dB15 <= 0, 0, ROUND ( 100 * MIN ( _dB15, 20 ) / 20, 0 ) )
VAR _n_haC15 = IF ( ISBLANK ( _aC15 ) || _aC15 <= 0, 0, ROUND ( 100 * MIN ( _aC15, 20 ) / 20, 0 ) )
VAR _n_hdC15 = IF ( ISBLANK ( _dC15 ) || _dC15 <= 0, 0, ROUND ( 100 * MIN ( _dC15, 20 ) / 20, 0 ) )
VAR _n_haA16 = IF ( ISBLANK ( _aA16 ) || _aA16 <= 0, 0, ROUND ( 100 * MIN ( _aA16, 20 ) / 20, 0 ) )
VAR _n_hdA16 = IF ( ISBLANK ( _dA16 ) || _dA16 <= 0, 0, ROUND ( 100 * MIN ( _dA16, 20 ) / 20, 0 ) )
VAR _n_haB16 = IF ( ISBLANK ( _aB16 ) || _aB16 <= 0, 0, ROUND ( 100 * MIN ( _aB16, 20 ) / 20, 0 ) )
VAR _n_hdB16 = IF ( ISBLANK ( _dB16 ) || _dB16 <= 0, 0, ROUND ( 100 * MIN ( _dB16, 20 ) / 20, 0 ) )
VAR _n_haC16 = IF ( ISBLANK ( _aC16 ) || _aC16 <= 0, 0, ROUND ( 100 * MIN ( _aC16, 20 ) / 20, 0 ) )
VAR _n_hdC16 = IF ( ISBLANK ( _dC16 ) || _dC16 <= 0, 0, ROUND ( 100 * MIN ( _dC16, 20 ) / 20, 0 ) )
VAR _n_haA17 = IF ( ISBLANK ( _aA17 ) || _aA17 <= 0, 0, ROUND ( 100 * MIN ( _aA17, 20 ) / 20, 0 ) )
VAR _n_hdA17 = IF ( ISBLANK ( _dA17 ) || _dA17 <= 0, 0, ROUND ( 100 * MIN ( _dA17, 20 ) / 20, 0 ) )
VAR _n_haB17 = IF ( ISBLANK ( _aB17 ) || _aB17 <= 0, 0, ROUND ( 100 * MIN ( _aB17, 20 ) / 20, 0 ) )
VAR _n_hdB17 = IF ( ISBLANK ( _dB17 ) || _dB17 <= 0, 0, ROUND ( 100 * MIN ( _dB17, 20 ) / 20, 0 ) )
VAR _n_haC17 = IF ( ISBLANK ( _aC17 ) || _aC17 <= 0, 0, ROUND ( 100 * MIN ( _aC17, 20 ) / 20, 0 ) )
VAR _n_hdC17 = IF ( ISBLANK ( _dC17 ) || _dC17 <= 0, 0, ROUND ( 100 * MIN ( _dC17, 20 ) / 20, 0 ) )
VAR _n_haA18 = IF ( ISBLANK ( _aA18 ) || _aA18 <= 0, 0, ROUND ( 100 * MIN ( _aA18, 20 ) / 20, 0 ) )
VAR _n_hdA18 = IF ( ISBLANK ( _dA18 ) || _dA18 <= 0, 0, ROUND ( 100 * MIN ( _dA18, 20 ) / 20, 0 ) )
VAR _n_haB18 = IF ( ISBLANK ( _aB18 ) || _aB18 <= 0, 0, ROUND ( 100 * MIN ( _aB18, 20 ) / 20, 0 ) )
VAR _n_hdB18 = IF ( ISBLANK ( _dB18 ) || _dB18 <= 0, 0, ROUND ( 100 * MIN ( _dB18, 20 ) / 20, 0 ) )
VAR _n_haC18 = IF ( ISBLANK ( _aC18 ) || _aC18 <= 0, 0, ROUND ( 100 * MIN ( _aC18, 20 ) / 20, 0 ) )
VAR _n_hdC18 = IF ( ISBLANK ( _dC18 ) || _dC18 <= 0, 0, ROUND ( 100 * MIN ( _dC18, 20 ) / 20, 0 ) )
VAR _n_haA19 = IF ( ISBLANK ( _aA19 ) || _aA19 <= 0, 0, ROUND ( 100 * MIN ( _aA19, 20 ) / 20, 0 ) )
VAR _n_hdA19 = IF ( ISBLANK ( _dA19 ) || _dA19 <= 0, 0, ROUND ( 100 * MIN ( _dA19, 20 ) / 20, 0 ) )
VAR _n_haB19 = IF ( ISBLANK ( _aB19 ) || _aB19 <= 0, 0, ROUND ( 100 * MIN ( _aB19, 20 ) / 20, 0 ) )
VAR _n_hdB19 = IF ( ISBLANK ( _dB19 ) || _dB19 <= 0, 0, ROUND ( 100 * MIN ( _dB19, 20 ) / 20, 0 ) )
VAR _n_haC19 = IF ( ISBLANK ( _aC19 ) || _aC19 <= 0, 0, ROUND ( 100 * MIN ( _aC19, 20 ) / 20, 0 ) )
VAR _n_hdC19 = IF ( ISBLANK ( _dC19 ) || _dC19 <= 0, 0, ROUND ( 100 * MIN ( _dC19, 20 ) / 20, 0 ) )
VAR _n_haA20 = IF ( ISBLANK ( _aA20 ) || _aA20 <= 0, 0, ROUND ( 100 * MIN ( _aA20, 20 ) / 20, 0 ) )
VAR _n_hdA20 = IF ( ISBLANK ( _dA20 ) || _dA20 <= 0, 0, ROUND ( 100 * MIN ( _dA20, 20 ) / 20, 0 ) )
VAR _n_haB20 = IF ( ISBLANK ( _aB20 ) || _aB20 <= 0, 0, ROUND ( 100 * MIN ( _aB20, 20 ) / 20, 0 ) )
VAR _n_hdB20 = IF ( ISBLANK ( _dB20 ) || _dB20 <= 0, 0, ROUND ( 100 * MIN ( _dB20, 20 ) / 20, 0 ) )
VAR _n_haC20 = IF ( ISBLANK ( _aC20 ) || _aC20 <= 0, 0, ROUND ( 100 * MIN ( _aC20, 20 ) / 20, 0 ) )
VAR _n_hdC20 = IF ( ISBLANK ( _dC20 ) || _dC20 <= 0, 0, ROUND ( 100 * MIN ( _dC20, 20 ) / 20, 0 ) )
VAR _n_haA21 = IF ( ISBLANK ( _aA21 ) || _aA21 <= 0, 0, ROUND ( 100 * MIN ( _aA21, 20 ) / 20, 0 ) )
VAR _n_hdA21 = IF ( ISBLANK ( _dA21 ) || _dA21 <= 0, 0, ROUND ( 100 * MIN ( _dA21, 20 ) / 20, 0 ) )
VAR _n_haB21 = IF ( ISBLANK ( _aB21 ) || _aB21 <= 0, 0, ROUND ( 100 * MIN ( _aB21, 20 ) / 20, 0 ) )
VAR _n_hdB21 = IF ( ISBLANK ( _dB21 ) || _dB21 <= 0, 0, ROUND ( 100 * MIN ( _dB21, 20 ) / 20, 0 ) )
VAR _n_haC21 = IF ( ISBLANK ( _aC21 ) || _aC21 <= 0, 0, ROUND ( 100 * MIN ( _aC21, 20 ) / 20, 0 ) )
VAR _n_hdC21 = IF ( ISBLANK ( _dC21 ) || _dC21 <= 0, 0, ROUND ( 100 * MIN ( _dC21, 20 ) / 20, 0 ) )
VAR _n_nc14 = IF ( ISBLANK ( _c14 ) || _c14 <= 0, 0, ROUND ( 120 * MIN ( _c14, 120 ) / 120, 0 ) )
VAR _n_nc15 = IF ( ISBLANK ( _c15 ) || _c15 <= 0, 0, ROUND ( 120 * MIN ( _c15, 120 ) / 120, 0 ) )
VAR _n_nc16 = IF ( ISBLANK ( _c16 ) || _c16 <= 0, 0, ROUND ( 120 * MIN ( _c16, 120 ) / 120, 0 ) )
VAR _n_nc17 = IF ( ISBLANK ( _c17 ) || _c17 <= 0, 0, ROUND ( 120 * MIN ( _c17, 120 ) / 120, 0 ) )
VAR _n_nc18 = IF ( ISBLANK ( _c18 ) || _c18 <= 0, 0, ROUND ( 120 * MIN ( _c18, 120 ) / 120, 0 ) )
VAR _n_nc19 = IF ( ISBLANK ( _c19 ) || _c19 <= 0, 0, ROUND ( 120 * MIN ( _c19, 120 ) / 120, 0 ) )
VAR _n_nc20 = IF ( ISBLANK ( _c20 ) || _c20 <= 0, 0, ROUND ( 120 * MIN ( _c20, 120 ) / 120, 0 ) )
VAR _n_nc21 = IF ( ISBLANK ( _c21 ) || _c21 <= 0, 0, ROUND ( 120 * MIN ( _c21, 120 ) / 120, 0 ) )
VAR _n_nq14 = IF ( ISBLANK ( _q14 ) || _q14 <= 0, 0, ROUND ( 120 * MIN ( _q14, 20 ) / 20, 0 ) )
VAR _n_nq15 = IF ( ISBLANK ( _q15 ) || _q15 <= 0, 0, ROUND ( 120 * MIN ( _q15, 20 ) / 20, 0 ) )
VAR _n_nq16 = IF ( ISBLANK ( _q16 ) || _q16 <= 0, 0, ROUND ( 120 * MIN ( _q16, 20 ) / 20, 0 ) )
VAR _n_nq17 = IF ( ISBLANK ( _q17 ) || _q17 <= 0, 0, ROUND ( 120 * MIN ( _q17, 20 ) / 20, 0 ) )
VAR _n_nq18 = IF ( ISBLANK ( _q18 ) || _q18 <= 0, 0, ROUND ( 120 * MIN ( _q18, 20 ) / 20, 0 ) )
VAR _n_nq19 = IF ( ISBLANK ( _q19 ) || _q19 <= 0, 0, ROUND ( 120 * MIN ( _q19, 20 ) / 20, 0 ) )
VAR _n_nq20 = IF ( ISBLANK ( _q20 ) || _q20 <= 0, 0, ROUND ( 120 * MIN ( _q20, 20 ) / 20, 0 ) )
VAR _n_nq21 = IF ( ISBLANK ( _q21 ) || _q21 <= 0, 0, ROUND ( 120 * MIN ( _q21, 20 ) / 20, 0 ) )
VAR _n_al_f = IF ( _c_rA14 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rB14 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rC14 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rA15 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rB15 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rC15 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rA16 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rB16 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rC16 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rA17 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rB17 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rC17 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rA18 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rB18 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rC18 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rA19 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rB19 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rC19 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rA20 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rB20 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rC20 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rA21 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rB21 IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_rC21 IN { ""warn"", ""alm"" }, 1, 0 )
VAR _t_ret_n = IF ( ISBLANK ( _ret_n ), ""—"", FORMAT ( _ret_n, ""0"" ) )
VAR _t_ret_rec = IF ( ISBLANK ( _ret_rec ), ""—"", FORMAT ( _ret_rec, ""0 %"" ) )
VAR _t_carr = IF ( ISBLANK ( _carr ), ""—"", FORMAT ( _carr, ""0.0"" ) )
VAR _t_qpr = IF ( ISBLANK ( _qpr ), ""—"", FORMAT ( _qpr, ""0.0"" ) )
VAR _t_remo = IF ( ISBLANK ( _remo ), ""—"", FORMAT ( _remo, ""0"" ) )
VAR _t_dp_sp = IF ( ISBLANK ( _dp_sp ), ""—"", FORMAT ( _dp_sp, ""0"" ) )
VAR _t_n14 = IF ( ISBLANK ( _n14 ), ""—"", FORMAT ( _n14, ""0"" ) )
VAR _t_rA14 = IF ( ISBLANK ( _rA14 ), ""—"", FORMAT ( _rA14, ""0 %"" ) )
VAR _t_aA14 = IF ( ISBLANK ( _aA14 ), ""—"", FORMAT ( _aA14, ""0.0"" ) )
VAR _t_dA14 = IF ( ISBLANK ( _dA14 ), ""—"", FORMAT ( _dA14, ""0.0"" ) )
VAR _t_tA14 = IF ( ISBLANK ( _tA14 ), ""—"", FORMAT ( _tA14, ""0"" ) )
VAR _t_kA14 = IF ( ISBLANK ( _kA14 ), ""—"", FORMAT ( _kA14, ""0"" ) )
VAR _t_rB14 = IF ( ISBLANK ( _rB14 ), ""—"", FORMAT ( _rB14, ""0 %"" ) )
VAR _t_aB14 = IF ( ISBLANK ( _aB14 ), ""—"", FORMAT ( _aB14, ""0.0"" ) )
VAR _t_dB14 = IF ( ISBLANK ( _dB14 ), ""—"", FORMAT ( _dB14, ""0.0"" ) )
VAR _t_tB14 = IF ( ISBLANK ( _tB14 ), ""—"", FORMAT ( _tB14, ""0"" ) )
VAR _t_kB14 = IF ( ISBLANK ( _kB14 ), ""—"", FORMAT ( _kB14, ""0"" ) )
VAR _t_rC14 = IF ( ISBLANK ( _rC14 ), ""—"", FORMAT ( _rC14, ""0 %"" ) )
VAR _t_aC14 = IF ( ISBLANK ( _aC14 ), ""—"", FORMAT ( _aC14, ""0.0"" ) )
VAR _t_dC14 = IF ( ISBLANK ( _dC14 ), ""—"", FORMAT ( _dC14, ""0.0"" ) )
VAR _t_tC14 = IF ( ISBLANK ( _tC14 ), ""—"", FORMAT ( _tC14, ""0"" ) )
VAR _t_kC14 = IF ( ISBLANK ( _kC14 ), ""—"", FORMAT ( _kC14, ""0"" ) )
VAR _t_n15 = IF ( ISBLANK ( _n15 ), ""—"", FORMAT ( _n15, ""0"" ) )
VAR _t_rA15 = IF ( ISBLANK ( _rA15 ), ""—"", FORMAT ( _rA15, ""0 %"" ) )
VAR _t_aA15 = IF ( ISBLANK ( _aA15 ), ""—"", FORMAT ( _aA15, ""0.0"" ) )
VAR _t_dA15 = IF ( ISBLANK ( _dA15 ), ""—"", FORMAT ( _dA15, ""0.0"" ) )
VAR _t_tA15 = IF ( ISBLANK ( _tA15 ), ""—"", FORMAT ( _tA15, ""0"" ) )
VAR _t_kA15 = IF ( ISBLANK ( _kA15 ), ""—"", FORMAT ( _kA15, ""0"" ) )
VAR _t_rB15 = IF ( ISBLANK ( _rB15 ), ""—"", FORMAT ( _rB15, ""0 %"" ) )
VAR _t_aB15 = IF ( ISBLANK ( _aB15 ), ""—"", FORMAT ( _aB15, ""0.0"" ) )
VAR _t_dB15 = IF ( ISBLANK ( _dB15 ), ""—"", FORMAT ( _dB15, ""0.0"" ) )
VAR _t_tB15 = IF ( ISBLANK ( _tB15 ), ""—"", FORMAT ( _tB15, ""0"" ) )
VAR _t_kB15 = IF ( ISBLANK ( _kB15 ), ""—"", FORMAT ( _kB15, ""0"" ) )
VAR _t_rC15 = IF ( ISBLANK ( _rC15 ), ""—"", FORMAT ( _rC15, ""0 %"" ) )
VAR _t_aC15 = IF ( ISBLANK ( _aC15 ), ""—"", FORMAT ( _aC15, ""0.0"" ) )
VAR _t_dC15 = IF ( ISBLANK ( _dC15 ), ""—"", FORMAT ( _dC15, ""0.0"" ) )
VAR _t_tC15 = IF ( ISBLANK ( _tC15 ), ""—"", FORMAT ( _tC15, ""0"" ) )
VAR _t_kC15 = IF ( ISBLANK ( _kC15 ), ""—"", FORMAT ( _kC15, ""0"" ) )
VAR _t_n16 = IF ( ISBLANK ( _n16 ), ""—"", FORMAT ( _n16, ""0"" ) )
VAR _t_rA16 = IF ( ISBLANK ( _rA16 ), ""—"", FORMAT ( _rA16, ""0 %"" ) )
VAR _t_aA16 = IF ( ISBLANK ( _aA16 ), ""—"", FORMAT ( _aA16, ""0.0"" ) )
VAR _t_dA16 = IF ( ISBLANK ( _dA16 ), ""—"", FORMAT ( _dA16, ""0.0"" ) )
VAR _t_tA16 = IF ( ISBLANK ( _tA16 ), ""—"", FORMAT ( _tA16, ""0"" ) )
VAR _t_kA16 = IF ( ISBLANK ( _kA16 ), ""—"", FORMAT ( _kA16, ""0"" ) )
VAR _t_rB16 = IF ( ISBLANK ( _rB16 ), ""—"", FORMAT ( _rB16, ""0 %"" ) )
VAR _t_aB16 = IF ( ISBLANK ( _aB16 ), ""—"", FORMAT ( _aB16, ""0.0"" ) )
VAR _t_dB16 = IF ( ISBLANK ( _dB16 ), ""—"", FORMAT ( _dB16, ""0.0"" ) )
VAR _t_tB16 = IF ( ISBLANK ( _tB16 ), ""—"", FORMAT ( _tB16, ""0"" ) )
VAR _t_kB16 = IF ( ISBLANK ( _kB16 ), ""—"", FORMAT ( _kB16, ""0"" ) )
VAR _t_rC16 = IF ( ISBLANK ( _rC16 ), ""—"", FORMAT ( _rC16, ""0 %"" ) )
VAR _t_aC16 = IF ( ISBLANK ( _aC16 ), ""—"", FORMAT ( _aC16, ""0.0"" ) )
VAR _t_dC16 = IF ( ISBLANK ( _dC16 ), ""—"", FORMAT ( _dC16, ""0.0"" ) )
VAR _t_tC16 = IF ( ISBLANK ( _tC16 ), ""—"", FORMAT ( _tC16, ""0"" ) )
VAR _t_kC16 = IF ( ISBLANK ( _kC16 ), ""—"", FORMAT ( _kC16, ""0"" ) )
VAR _t_n17 = IF ( ISBLANK ( _n17 ), ""—"", FORMAT ( _n17, ""0"" ) )
VAR _t_rA17 = IF ( ISBLANK ( _rA17 ), ""—"", FORMAT ( _rA17, ""0 %"" ) )
VAR _t_aA17 = IF ( ISBLANK ( _aA17 ), ""—"", FORMAT ( _aA17, ""0.0"" ) )
VAR _t_dA17 = IF ( ISBLANK ( _dA17 ), ""—"", FORMAT ( _dA17, ""0.0"" ) )
VAR _t_tA17 = IF ( ISBLANK ( _tA17 ), ""—"", FORMAT ( _tA17, ""0"" ) )
VAR _t_kA17 = IF ( ISBLANK ( _kA17 ), ""—"", FORMAT ( _kA17, ""0"" ) )
VAR _t_rB17 = IF ( ISBLANK ( _rB17 ), ""—"", FORMAT ( _rB17, ""0 %"" ) )
VAR _t_aB17 = IF ( ISBLANK ( _aB17 ), ""—"", FORMAT ( _aB17, ""0.0"" ) )
VAR _t_dB17 = IF ( ISBLANK ( _dB17 ), ""—"", FORMAT ( _dB17, ""0.0"" ) )
VAR _t_tB17 = IF ( ISBLANK ( _tB17 ), ""—"", FORMAT ( _tB17, ""0"" ) )
VAR _t_kB17 = IF ( ISBLANK ( _kB17 ), ""—"", FORMAT ( _kB17, ""0"" ) )
VAR _t_rC17 = IF ( ISBLANK ( _rC17 ), ""—"", FORMAT ( _rC17, ""0 %"" ) )
VAR _t_aC17 = IF ( ISBLANK ( _aC17 ), ""—"", FORMAT ( _aC17, ""0.0"" ) )
VAR _t_dC17 = IF ( ISBLANK ( _dC17 ), ""—"", FORMAT ( _dC17, ""0.0"" ) )
VAR _t_tC17 = IF ( ISBLANK ( _tC17 ), ""—"", FORMAT ( _tC17, ""0"" ) )
VAR _t_kC17 = IF ( ISBLANK ( _kC17 ), ""—"", FORMAT ( _kC17, ""0"" ) )
VAR _t_n18 = IF ( ISBLANK ( _n18 ), ""—"", FORMAT ( _n18, ""0"" ) )
VAR _t_rA18 = IF ( ISBLANK ( _rA18 ), ""—"", FORMAT ( _rA18, ""0 %"" ) )
VAR _t_aA18 = IF ( ISBLANK ( _aA18 ), ""—"", FORMAT ( _aA18, ""0.0"" ) )
VAR _t_dA18 = IF ( ISBLANK ( _dA18 ), ""—"", FORMAT ( _dA18, ""0.0"" ) )
VAR _t_tA18 = IF ( ISBLANK ( _tA18 ), ""—"", FORMAT ( _tA18, ""0"" ) )
VAR _t_kA18 = IF ( ISBLANK ( _kA18 ), ""—"", FORMAT ( _kA18, ""0"" ) )
VAR _t_rB18 = IF ( ISBLANK ( _rB18 ), ""—"", FORMAT ( _rB18, ""0 %"" ) )
VAR _t_aB18 = IF ( ISBLANK ( _aB18 ), ""—"", FORMAT ( _aB18, ""0.0"" ) )
VAR _t_dB18 = IF ( ISBLANK ( _dB18 ), ""—"", FORMAT ( _dB18, ""0.0"" ) )
VAR _t_tB18 = IF ( ISBLANK ( _tB18 ), ""—"", FORMAT ( _tB18, ""0"" ) )
VAR _t_kB18 = IF ( ISBLANK ( _kB18 ), ""—"", FORMAT ( _kB18, ""0"" ) )
VAR _t_rC18 = IF ( ISBLANK ( _rC18 ), ""—"", FORMAT ( _rC18, ""0 %"" ) )
VAR _t_aC18 = IF ( ISBLANK ( _aC18 ), ""—"", FORMAT ( _aC18, ""0.0"" ) )
VAR _t_dC18 = IF ( ISBLANK ( _dC18 ), ""—"", FORMAT ( _dC18, ""0.0"" ) )
VAR _t_tC18 = IF ( ISBLANK ( _tC18 ), ""—"", FORMAT ( _tC18, ""0"" ) )
VAR _t_kC18 = IF ( ISBLANK ( _kC18 ), ""—"", FORMAT ( _kC18, ""0"" ) )
VAR _t_n19 = IF ( ISBLANK ( _n19 ), ""—"", FORMAT ( _n19, ""0"" ) )
VAR _t_rA19 = IF ( ISBLANK ( _rA19 ), ""—"", FORMAT ( _rA19, ""0 %"" ) )
VAR _t_aA19 = IF ( ISBLANK ( _aA19 ), ""—"", FORMAT ( _aA19, ""0.0"" ) )
VAR _t_dA19 = IF ( ISBLANK ( _dA19 ), ""—"", FORMAT ( _dA19, ""0.0"" ) )
VAR _t_tA19 = IF ( ISBLANK ( _tA19 ), ""—"", FORMAT ( _tA19, ""0"" ) )
VAR _t_kA19 = IF ( ISBLANK ( _kA19 ), ""—"", FORMAT ( _kA19, ""0"" ) )
VAR _t_rB19 = IF ( ISBLANK ( _rB19 ), ""—"", FORMAT ( _rB19, ""0 %"" ) )
VAR _t_aB19 = IF ( ISBLANK ( _aB19 ), ""—"", FORMAT ( _aB19, ""0.0"" ) )
VAR _t_dB19 = IF ( ISBLANK ( _dB19 ), ""—"", FORMAT ( _dB19, ""0.0"" ) )
VAR _t_tB19 = IF ( ISBLANK ( _tB19 ), ""—"", FORMAT ( _tB19, ""0"" ) )
VAR _t_kB19 = IF ( ISBLANK ( _kB19 ), ""—"", FORMAT ( _kB19, ""0"" ) )
VAR _t_rC19 = IF ( ISBLANK ( _rC19 ), ""—"", FORMAT ( _rC19, ""0 %"" ) )
VAR _t_aC19 = IF ( ISBLANK ( _aC19 ), ""—"", FORMAT ( _aC19, ""0.0"" ) )
VAR _t_dC19 = IF ( ISBLANK ( _dC19 ), ""—"", FORMAT ( _dC19, ""0.0"" ) )
VAR _t_tC19 = IF ( ISBLANK ( _tC19 ), ""—"", FORMAT ( _tC19, ""0"" ) )
VAR _t_kC19 = IF ( ISBLANK ( _kC19 ), ""—"", FORMAT ( _kC19, ""0"" ) )
VAR _t_n20 = IF ( ISBLANK ( _n20 ), ""—"", FORMAT ( _n20, ""0"" ) )
VAR _t_rA20 = IF ( ISBLANK ( _rA20 ), ""—"", FORMAT ( _rA20, ""0 %"" ) )
VAR _t_aA20 = IF ( ISBLANK ( _aA20 ), ""—"", FORMAT ( _aA20, ""0.0"" ) )
VAR _t_dA20 = IF ( ISBLANK ( _dA20 ), ""—"", FORMAT ( _dA20, ""0.0"" ) )
VAR _t_tA20 = IF ( ISBLANK ( _tA20 ), ""—"", FORMAT ( _tA20, ""0"" ) )
VAR _t_kA20 = IF ( ISBLANK ( _kA20 ), ""—"", FORMAT ( _kA20, ""0"" ) )
VAR _t_rB20 = IF ( ISBLANK ( _rB20 ), ""—"", FORMAT ( _rB20, ""0 %"" ) )
VAR _t_aB20 = IF ( ISBLANK ( _aB20 ), ""—"", FORMAT ( _aB20, ""0.0"" ) )
VAR _t_dB20 = IF ( ISBLANK ( _dB20 ), ""—"", FORMAT ( _dB20, ""0.0"" ) )
VAR _t_tB20 = IF ( ISBLANK ( _tB20 ), ""—"", FORMAT ( _tB20, ""0"" ) )
VAR _t_kB20 = IF ( ISBLANK ( _kB20 ), ""—"", FORMAT ( _kB20, ""0"" ) )
VAR _t_rC20 = IF ( ISBLANK ( _rC20 ), ""—"", FORMAT ( _rC20, ""0 %"" ) )
VAR _t_aC20 = IF ( ISBLANK ( _aC20 ), ""—"", FORMAT ( _aC20, ""0.0"" ) )
VAR _t_dC20 = IF ( ISBLANK ( _dC20 ), ""—"", FORMAT ( _dC20, ""0.0"" ) )
VAR _t_tC20 = IF ( ISBLANK ( _tC20 ), ""—"", FORMAT ( _tC20, ""0"" ) )
VAR _t_kC20 = IF ( ISBLANK ( _kC20 ), ""—"", FORMAT ( _kC20, ""0"" ) )
VAR _t_n21 = IF ( ISBLANK ( _n21 ), ""—"", FORMAT ( _n21, ""0"" ) )
VAR _t_rA21 = IF ( ISBLANK ( _rA21 ), ""—"", FORMAT ( _rA21, ""0 %"" ) )
VAR _t_aA21 = IF ( ISBLANK ( _aA21 ), ""—"", FORMAT ( _aA21, ""0.0"" ) )
VAR _t_dA21 = IF ( ISBLANK ( _dA21 ), ""—"", FORMAT ( _dA21, ""0.0"" ) )
VAR _t_tA21 = IF ( ISBLANK ( _tA21 ), ""—"", FORMAT ( _tA21, ""0"" ) )
VAR _t_kA21 = IF ( ISBLANK ( _kA21 ), ""—"", FORMAT ( _kA21, ""0"" ) )
VAR _t_rB21 = IF ( ISBLANK ( _rB21 ), ""—"", FORMAT ( _rB21, ""0 %"" ) )
VAR _t_aB21 = IF ( ISBLANK ( _aB21 ), ""—"", FORMAT ( _aB21, ""0.0"" ) )
VAR _t_dB21 = IF ( ISBLANK ( _dB21 ), ""—"", FORMAT ( _dB21, ""0.0"" ) )
VAR _t_tB21 = IF ( ISBLANK ( _tB21 ), ""—"", FORMAT ( _tB21, ""0"" ) )
VAR _t_kB21 = IF ( ISBLANK ( _kB21 ), ""—"", FORMAT ( _kB21, ""0"" ) )
VAR _t_rC21 = IF ( ISBLANK ( _rC21 ), ""—"", FORMAT ( _rC21, ""0 %"" ) )
VAR _t_aC21 = IF ( ISBLANK ( _aC21 ), ""—"", FORMAT ( _aC21, ""0.0"" ) )
VAR _t_dC21 = IF ( ISBLANK ( _dC21 ), ""—"", FORMAT ( _dC21, ""0.0"" ) )
VAR _t_tC21 = IF ( ISBLANK ( _tC21 ), ""—"", FORMAT ( _tC21, ""0"" ) )
VAR _t_kC21 = IF ( ISBLANK ( _kC21 ), ""—"", FORMAT ( _kC21, ""0"" ) )
VAR _t_c14 = IF ( ISBLANK ( _c14 ), ""—"", FORMAT ( _c14, ""0"" ) )
VAR _t_c15 = IF ( ISBLANK ( _c15 ), ""—"", FORMAT ( _c15, ""0"" ) )
VAR _t_c16 = IF ( ISBLANK ( _c16 ), ""—"", FORMAT ( _c16, ""0"" ) )
VAR _t_c17 = IF ( ISBLANK ( _c17 ), ""—"", FORMAT ( _c17, ""0"" ) )
VAR _t_c18 = IF ( ISBLANK ( _c18 ), ""—"", FORMAT ( _c18, ""0"" ) )
VAR _t_c19 = IF ( ISBLANK ( _c19 ), ""—"", FORMAT ( _c19, ""0"" ) )
VAR _t_c20 = IF ( ISBLANK ( _c20 ), ""—"", FORMAT ( _c20, ""0"" ) )
VAR _t_c21 = IF ( ISBLANK ( _c21 ), ""—"", FORMAT ( _c21, ""0"" ) )
VAR _t_q14 = IF ( ISBLANK ( _q14 ), ""—"", FORMAT ( _q14, ""0.0"" ) )
VAR _t_q15 = IF ( ISBLANK ( _q15 ), ""—"", FORMAT ( _q15, ""0.0"" ) )
VAR _t_q16 = IF ( ISBLANK ( _q16 ), ""—"", FORMAT ( _q16, ""0.0"" ) )
VAR _t_q17 = IF ( ISBLANK ( _q17 ), ""—"", FORMAT ( _q17, ""0.0"" ) )
VAR _t_q18 = IF ( ISBLANK ( _q18 ), ""—"", FORMAT ( _q18, ""0.0"" ) )
VAR _t_q19 = IF ( ISBLANK ( _q19 ), ""—"", FORMAT ( _q19, ""0.0"" ) )
VAR _t_q20 = IF ( ISBLANK ( _q20 ), ""—"", FORMAT ( _q20, ""0.0"" ) )
VAR _t_q21 = IF ( ISBLANK ( _q21 ), ""—"", FORMAT ( _q21, ""0.0"" ) )
VAR _t_frt = IF ( ISBLANK ( _frt ), ""—"", FORMAT ( _frt, ""0"" ) )
VAR _t_qtot = IF ( ISBLANK ( _qtot ), ""—"", FORMAT ( _qtot, ""#,0"" ) )
VAR _t_dpg = IF ( ISBLANK ( _dpg ), ""—"", FORMAT ( _dpg, ""0.00"" ) )
VAR _t_dp_a = IF ( ISBLANK ( _dp_a ), ""—"", FORMAT ( _dp_a, ""0.0"" ) )
VAR _t_dp_d = IF ( ISBLANK ( _dp_d ), ""—"", FORMAT ( _dp_d, ""0.0"" ) )
VAR _s0 =
    ""<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 1600 900' width='1600' height='900'><style>text{font-family:Segoe UI,Arial,sans-serif;fill:rgb(35,31,32)}.d{fill:rgb(109,110,113)}.s{font-size:11px}.m{font-size:13px}.b{font-weight:600}.l{font-size:16px;font-weight:600}.xl{font-size:24px;font-weight:700}.h{font-size:12px;font-weight:600;letter-spacing:1.5px;fill:rgb(109,110,113)}.eq{fill:rgb(236,237,238);stroke:rgb(88,89,91);stroke-width:1.5}.pn{fill:rgb(255,255,255);stroke:rgb(209,211,212);stroke-width:1}.po{stroke:rgb(170,105,40);stroke-width:6;fill:none}.pw{stroke:rgb(40,122,192);stroke-width:6;fill:none}.pr{stroke:rgb(222,52,52);stroke-width:6;fill:none}.pm{stroke:rgb(150,32,66);stroke-width:6;fill:none}.pk{stroke:rgb(10,10,12);stroke-width:5;fill:none}.pu{stroke:rgb(167,169,172);stroke-width:9;fill:none}.pg{stroke:rgb(140,150,160);stroke-width:6;fill:none}.hot{fill:transparent;cursor:pointer}.hl{stroke:rgb(204,0,0);stroke-width:4;stroke-dasharray:10 5;fill:rgba(204,0,0,.07)}.nh{stroke:none}.pq{stroke:rgb(88,89,91);stroke-width:1.5;fill:none;stroke-dasharray:3 3}.fl{stroke:rgb(255,255,255);stroke-opacity:.8;stroke-width:2;fill:none;stroke-dasharray:5 11;animation:f 1.1s linear infinite}@keyframes f{to{stroke-dashoffset:-16}}@keyframes k{50%{opacity:.2}}.fok{fill:rgb(46,133,64)}.fwarn{fill:rgb(242,169,0)}.falm{fill:rgb(204,0,0);animation:k 1s steps(1) infinite}.fnd{fill:rgb(167,169,172)}.sok{stroke:rgb(46,133,64)}.swarn{stroke:rgb(242,169,0)}.salm{stroke:rgb(204,0,0);animation:k 1s steps(1) infinite}.snd{stroke:rgb(167,169,172)}.tok{fill:rgb(30,120,60)}.twarn{fill:rgb(176,120,0)}.talm{fill:rgb(204,0,0)}.tnd{fill:rgb(109,110,113)}</style><defs><linearGradient id='go' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(150,96,42)'/><stop offset='.62' stop-color='rgb(96,60,28)'/><stop offset='.63' stop-color='rgb(36,92,150)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient><linearGradient id='gt' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(236,237,238)'/><stop offset='.22' stop-color='rgb(236,237,238)'/><stop offset='.23' stop-color='rgb(140,90,38)'/><stop offset='.84' stop-color='rgb(92,58,26)'/><stop offset='.85' stop-color='rgb(30,84,140)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient><linearGradient id='gw' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(236,237,238)'/><stop offset='.2' stop-color='rgb(236,237,238)'/><stop offset='.21' stop-color='rgb(120,100,60)'/><stop offset='.3' stop-color='rgb(120,100,60)'/><stop offset='.31' stop-color='rgb(40,110,170)'/><stop offset='1' stop-color='rgb(22,66,118)'/></linearGradient><linearGradient id='gp' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(50,140,200)'/><stop offset='1' stop-color='rgb(24,74,126)'/></linearGradient></defs><rect width='1600' height='900' fill='rgb(246,246,246)'/><rect x='0' y='0' width='1600' height='88' fill='rgb(255,255,255)'/><rect x='0' y='86' width='1600' height='2' fill='rgb(204,0,0)'/><text x='24' y='36' class='l' style='font-size:20px;letter-spacing:.5px'>RETROLAVADOS DE FILTROS</text><text x='24' y='62' class='m d'>Prueba de campo Rubiales · filtros A/B/C trenes 14–21 · química de remojo</text><rect x='560' y='14' width='196' height='58' rx='6' class='pn'/><text x='574' y='33' class='s d'>RETROLAVADOS</text><text x='574' y='61' class='xl'>""
    & _t_ret_n
    & ""<tspan class='m d'> eventos</tspan></text><rect x='766' y='14' width='196' height='58' rx='6' class='pn'/><rect x='766' y='14' width='5' height='58' rx='2' class='f""
    & _c_ret_rec
    & ""'/><text x='780' y='33' class='s d'>RECUPERACIÓN ΔP</text><text x='780' y='61' class='xl'>""
    & _t_ret_rec
    & ""<tspan class='m d'> </tspan></text><rect x='972' y='14' width='196' height='58' rx='6' class='pn'/><text x='986' y='33' class='s d'>CARRERA ENTRE RETROS</text><text x='986' y='61' class='xl'>""
    & _t_carr
    & ""<tspan class='m d'> h</tspan></text><rect x='1178' y='14' width='196' height='58' rx='6' class='pn'/><text x='1192' y='33' class='s d'>QUÍMICA POR RETRO</text><text x='1192' y='61' class='xl'>""
    & _t_qpr
    & ""<tspan class='m d'> gal</tspan></text><rect x='1384' y='14' width='196' height='58' rx='6' class='pn'/><text x='1398' y='33' class='s d'>REMOJO PROMEDIO</text><text x='1398' y='61' class='xl'>""
    & _t_remo
    & ""<tspan class='m d'> min</tspan></text><rect x='20' y='100' width='1560' height='120' rx='6' class='pn'/><text x='34' y='120' class='h'>CIRCUITO DE FILTRACIÓN Y RETROLAVADO</text><path d='M150 170 L560 170' class='pg'/><path d='M150 170 L560 170' class='fl'/><rect x='49' y='135' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='54' y1='145' x2='54' y2='179' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='90' y='135' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='95' y1='145' x2='95' y2='179' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='131' y='135' width='10' height='10' rx='2' fill='rgb(60,150,90)'/><line x1='136' y1='145' x2='136' y2='179' stroke='rgb(180,200,220)' stroke-opacity='.5'/><rect x='40' y='145' width='110' height='48' rx='8' fill='url(#gp)' stroke='rgb(150,110,230)' stroke-width='2'/><circle cx='50' cy='185' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='72' cy='180' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='95' cy='185' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='118' cy='180' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><circle cx='140' cy='185' r='3' fill='rgb(200,230,255)' fill-opacity='.6'/><text x='95.0' y='160' class='s b' text-anchor='middle'>WEMCO 400-PK-0101</text><rect x='233' y='164' width='14' height='12' rx='2' fill='rgb(38,78,190)' stroke='rgb(150,170,230)'/><circle cx='253' cy='170' r='9' fill='rgb(38,78,190)' stroke='rgb(150,170,230)' stroke-width='1.5'/><circle cx='253' cy='170' r='3' fill='rgb(210,220,245)'/><text x='250' y='192' class='s d' text-anchor='middle' style='font-size:10px'>Griswold</text><path d='M560 170 L900 170' class='pw'/><path d='M560 170 L900 170' class='fl'/><rect x='480' y='138' width='80' height='64' rx='6' fill='rgb(30,40,200)' stroke='rgb(140,150,240)' stroke-width='1.5'/><text x='520' y='175' class='s b' text-anchor='middle'>FILTROS</text><rect x='900' y='150' width='140' height='40' fill='rgb(236,237,238)' stroke='rgb(88,89,91)'/><text x='970' y='175' class='s b' text-anchor='middle'>PISCINA INYECCIÓN</text><text x='370' y='140' class='s d' text-anchor='middle'>Agua flotada</text><rect x='380' y='178' width='26' height='26' rx='2' fill='rgb(140,90,220)' stroke='rgb(200,170,250)'/><text x='393' y='214' class='s d' text-anchor='middle' style='font-size:10px'>Química remojo</text><path d='M406 191 H480' stroke='rgb(200,170,250)' stroke-width='2' stroke-dasharray='4 3'/><path d='M560 190 L640 190 L640 205 L1130 205' class='pg'/><path d='M560 190 L640 190 L640 205 L1130 205' class='fl'/><rect x='1130' y='130' width='30' height='70' fill='rgb(30,40,200)' stroke='rgb(140,150,240)'/><path d='M1130 200 L1145 214 L1160 200Z' fill='rgb(30,40,200)'/><text x='1122' y='150' class='s d' text-anchor='end'>Decantador</text><path d='M1160 205 L1300 205' class='pg'/><path d='M1160 205 L1300 205' class='fl'/><rect x='1300' y='170' width='120' height='40' fill='rgb(236,237,238)' stroke='rgb(88,89,91)'/><text x='1360' y='194' class='s b' text-anchor='middle'>PISCINA RETROLAV.</text><path d='M1420 190 L1560 190' class='pg'/><path d='M1420 190 L1560 190' class='fl'/><text x='1490' y='178' class='s d' text-anchor='middle' style='font-size:10px'>Moyno → sumidero</text><text x='700' y='198' class='s d' style='font-size:10px'>agua de retrolavado</text><text x='1566' y='120' class='s d' text-anchor='end'>Setpoint de retrolavado ""
    & _t_dp_sp
    & "" psi · lecho limpio 3 psi</text><text x='20' y='248' class='h'>FILTROS · ΔP ANTES (ÁMBAR) Y DESPUÉS (VERDE) DEL RETROLAVADO · BORDE = RECUPERACIÓN DE ΔP</text><rect x='20' y='260' width='188' height='370' rx='6' class='pn'/><text x='32' y='282' class='m b'>TREN 14</text><text x='196' y='282' class='s d' text-anchor='end'>""
    & _t_n14
    & "" retros</text><rect x='32' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rA14
    & ""' stroke-width='3'/><text x='56' y='311' class='s b' text-anchor='middle'>F-A</text><rect x='42' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(42,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haA14, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdA14, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='38' x2='74' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='38' x2='74' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='40' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='66' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='56' y='462' class='m b t""
    & _c_rA14
    & ""' text-anchor='middle'>""
    & _t_rA14
    & ""</text><text x='56' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aA14
    & ""→""
    & _t_dA14
    & ""</text><text x='56' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tA14
    & ""'>""
    & _t_tA14
    & ""</tspan></text><text x='56' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kA14
    & ""</text><rect x='92' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rB14
    & ""' stroke-width='3'/><text x='116' y='311' class='s b' text-anchor='middle'>F-B</text><rect x='102' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(102,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haB14, ""0"" )
VAR _s1 =
    ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdB14, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='98' x2='134' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='98' x2='134' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='100' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='126' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='116' y='462' class='m b t""
    & _c_rB14
    & ""' text-anchor='middle'>""
    & _t_rB14
    & ""</text><text x='116' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aB14
    & ""→""
    & _t_dB14
    & ""</text><text x='116' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tB14
    & ""'>""
    & _t_tB14
    & ""</tspan></text><text x='116' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kB14
    & ""</text><rect x='152' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rC14
    & ""' stroke-width='3'/><text x='176' y='311' class='s b' text-anchor='middle'>F-C</text><rect x='162' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(162,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haC14, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdC14, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='158' x2='194' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='158' x2='194' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='160' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='186' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='176' y='462' class='m b t""
    & _c_rC14
    & ""' text-anchor='middle'>""
    & _t_rC14
    & ""</text><text x='176' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aC14
    & ""→""
    & _t_dC14
    & ""</text><text x='176' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tC14
    & ""'>""
    & _t_tC14
    & ""</tspan></text><text x='176' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kC14
    & ""</text><rect x='215' y='260' width='188' height='370' rx='6' class='pn'/><text x='227' y='282' class='m b'>TREN 15</text><text x='391' y='282' class='s d' text-anchor='end'>""
    & _t_n15
    & "" retros</text><rect x='227' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rA15
VAR _s2 =
    ""' stroke-width='3'/><text x='251' y='311' class='s b' text-anchor='middle'>F-A</text><rect x='237' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(237,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haA15, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdA15, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='233' x2='269' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='233' x2='269' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='235' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='261' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='251' y='462' class='m b t""
    & _c_rA15
    & ""' text-anchor='middle'>""
    & _t_rA15
    & ""</text><text x='251' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aA15
    & ""→""
    & _t_dA15
    & ""</text><text x='251' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tA15
    & ""'>""
    & _t_tA15
    & ""</tspan></text><text x='251' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kA15
    & ""</text><rect x='287' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rB15
    & ""' stroke-width='3'/><text x='311' y='311' class='s b' text-anchor='middle'>F-B</text><rect x='297' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(297,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haB15, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdB15, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='293' x2='329' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='293' x2='329' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='295' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='321' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='311' y='462' class='m b t""
    & _c_rB15
    & ""' text-anchor='middle'>""
    & _t_rB15
    & ""</text><text x='311' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aB15
    & ""→""
    & _t_dB15
    & ""</text><text x='311' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tB15
    & ""'>""
    & _t_tB15
    & ""</tspan></text><text x='311' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kB15
    & ""</text><rect x='347' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rC15
VAR _s3 =
    ""' stroke-width='3'/><text x='371' y='311' class='s b' text-anchor='middle'>F-C</text><rect x='357' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(357,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haC15, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdC15, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='353' x2='389' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='353' x2='389' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='355' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='381' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='371' y='462' class='m b t""
    & _c_rC15
    & ""' text-anchor='middle'>""
    & _t_rC15
    & ""</text><text x='371' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aC15
    & ""→""
    & _t_dC15
    & ""</text><text x='371' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tC15
    & ""'>""
    & _t_tC15
    & ""</tspan></text><text x='371' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kC15
    & ""</text><rect x='410' y='260' width='188' height='370' rx='6' class='pn'/><text x='422' y='282' class='m b'>TREN 16</text><text x='586' y='282' class='s d' text-anchor='end'>""
    & _t_n16
    & "" retros</text><rect x='422' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rA16
    & ""' stroke-width='3'/><text x='446' y='311' class='s b' text-anchor='middle'>F-A</text><rect x='432' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(432,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haA16, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdA16, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='428' x2='464' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='428' x2='464' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='430' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='456' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='446' y='462' class='m b t""
    & _c_rA16
    & ""' text-anchor='middle'>""
    & _t_rA16
    & ""</text><text x='446' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aA16
    & ""→""
    & _t_dA16
    & ""</text><text x='446' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tA16
    & ""'>""
    & _t_tA16
    & ""</tspan></text><text x='446' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kA16
VAR _s4 =
    ""</text><rect x='482' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rB16
    & ""' stroke-width='3'/><text x='506' y='311' class='s b' text-anchor='middle'>F-B</text><rect x='492' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(492,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haB16, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdB16, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='488' x2='524' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='488' x2='524' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='490' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='516' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='506' y='462' class='m b t""
    & _c_rB16
    & ""' text-anchor='middle'>""
    & _t_rB16
    & ""</text><text x='506' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aB16
    & ""→""
    & _t_dB16
    & ""</text><text x='506' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tB16
    & ""'>""
    & _t_tB16
    & ""</tspan></text><text x='506' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kB16
    & ""</text><rect x='542' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rC16
    & ""' stroke-width='3'/><text x='566' y='311' class='s b' text-anchor='middle'>F-C</text><rect x='552' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(552,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haC16, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdC16, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='548' x2='584' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='548' x2='584' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='550' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='576' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='566' y='462' class='m b t""
    & _c_rC16
    & ""' text-anchor='middle'>""
    & _t_rC16
    & ""</text><text x='566' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aC16
    & ""→""
    & _t_dC16
    & ""</text><text x='566' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tC16
    & ""'>""
    & _t_tC16
    & ""</tspan></text><text x='566' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kC16
VAR _s5 =
    ""</text><rect x='605' y='260' width='188' height='370' rx='6' class='pn'/><text x='617' y='282' class='m b'>TREN 17</text><text x='781' y='282' class='s d' text-anchor='end'>""
    & _t_n17
    & "" retros</text><rect x='617' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rA17
    & ""' stroke-width='3'/><text x='641' y='311' class='s b' text-anchor='middle'>F-A</text><rect x='627' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(627,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haA17, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdA17, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='623' x2='659' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='623' x2='659' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='625' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='651' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='641' y='462' class='m b t""
    & _c_rA17
    & ""' text-anchor='middle'>""
    & _t_rA17
    & ""</text><text x='641' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aA17
    & ""→""
    & _t_dA17
    & ""</text><text x='641' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tA17
    & ""'>""
    & _t_tA17
    & ""</tspan></text><text x='641' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kA17
    & ""</text><rect x='677' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rB17
    & ""' stroke-width='3'/><text x='701' y='311' class='s b' text-anchor='middle'>F-B</text><rect x='687' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(687,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haB17, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdB17, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='683' x2='719' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='683' x2='719' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='685' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='711' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='701' y='462' class='m b t""
    & _c_rB17
    & ""' text-anchor='middle'>""
    & _t_rB17
    & ""</text><text x='701' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aB17
    & ""→""
    & _t_dB17
    & ""</text><text x='701' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tB17
    & ""'>""
    & _t_tB17
VAR _s6 =
    ""</tspan></text><text x='701' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kB17
    & ""</text><rect x='737' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rC17
    & ""' stroke-width='3'/><text x='761' y='311' class='s b' text-anchor='middle'>F-C</text><rect x='747' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(747,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haC17, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdC17, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='743' x2='779' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='743' x2='779' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='745' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='771' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='761' y='462' class='m b t""
    & _c_rC17
    & ""' text-anchor='middle'>""
    & _t_rC17
    & ""</text><text x='761' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aC17
    & ""→""
    & _t_dC17
    & ""</text><text x='761' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tC17
    & ""'>""
    & _t_tC17
    & ""</tspan></text><text x='761' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kC17
    & ""</text><rect x='800' y='260' width='188' height='370' rx='6' class='pn'/><text x='812' y='282' class='m b'>TREN 18</text><text x='976' y='282' class='s d' text-anchor='end'>""
    & _t_n18
    & "" retros</text><rect x='812' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rA18
    & ""' stroke-width='3'/><text x='836' y='311' class='s b' text-anchor='middle'>F-A</text><rect x='822' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(822,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haA18, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdA18, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='818' x2='854' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='818' x2='854' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='820' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='846' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='836' y='462' class='m b t""
    & _c_rA18
    & ""' text-anchor='middle'>""
    & _t_rA18
    & ""</text><text x='836' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aA18
    & ""→""
    & _t_dA18
    & ""</text><text x='836' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tA18
VAR _s7 =
    ""'>""
    & _t_tA18
    & ""</tspan></text><text x='836' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kA18
    & ""</text><rect x='872' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rB18
    & ""' stroke-width='3'/><text x='896' y='311' class='s b' text-anchor='middle'>F-B</text><rect x='882' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(882,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haB18, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdB18, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='878' x2='914' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='878' x2='914' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='880' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='906' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='896' y='462' class='m b t""
    & _c_rB18
    & ""' text-anchor='middle'>""
    & _t_rB18
    & ""</text><text x='896' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aB18
    & ""→""
    & _t_dB18
    & ""</text><text x='896' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tB18
    & ""'>""
    & _t_tB18
    & ""</tspan></text><text x='896' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kB18
    & ""</text><rect x='932' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rC18
    & ""' stroke-width='3'/><text x='956' y='311' class='s b' text-anchor='middle'>F-C</text><rect x='942' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(942,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haC18, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdC18, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='938' x2='974' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='938' x2='974' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='940' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='966' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='956' y='462' class='m b t""
    & _c_rC18
    & ""' text-anchor='middle'>""
    & _t_rC18
    & ""</text><text x='956' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aC18
    & ""→""
    & _t_dC18
    & ""</text><text x='956' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tC18
VAR _s8 =
    ""'>""
    & _t_tC18
    & ""</tspan></text><text x='956' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kC18
    & ""</text><rect x='995' y='260' width='188' height='370' rx='6' class='pn'/><text x='1007' y='282' class='m b'>TREN 19</text><text x='1171' y='282' class='s d' text-anchor='end'>""
    & _t_n19
    & "" retros</text><rect x='1007' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rA19
    & ""' stroke-width='3'/><text x='1031' y='311' class='s b' text-anchor='middle'>F-A</text><rect x='1017' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(1017,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haA19, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdA19, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='1013' x2='1049' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='1013' x2='1049' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='1015' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='1041' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='1031' y='462' class='m b t""
    & _c_rA19
    & ""' text-anchor='middle'>""
    & _t_rA19
    & ""</text><text x='1031' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aA19
    & ""→""
    & _t_dA19
    & ""</text><text x='1031' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tA19
    & ""'>""
    & _t_tA19
    & ""</tspan></text><text x='1031' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kA19
    & ""</text><rect x='1067' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rB19
    & ""' stroke-width='3'/><text x='1091' y='311' class='s b' text-anchor='middle'>F-B</text><rect x='1077' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(1077,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haB19, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdB19, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='1073' x2='1109' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='1073' x2='1109' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='1075' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='1101' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='1091' y='462' class='m b t""
    & _c_rB19
    & ""' text-anchor='middle'>""
    & _t_rB19
    & ""</text><text x='1091' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aB19
    & ""→""
    & _t_dB19
VAR _s9 =
    ""</text><text x='1091' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tB19
    & ""'>""
    & _t_tB19
    & ""</tspan></text><text x='1091' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kB19
    & ""</text><rect x='1127' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rC19
    & ""' stroke-width='3'/><text x='1151' y='311' class='s b' text-anchor='middle'>F-C</text><rect x='1137' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(1137,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haC19, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdC19, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='1133' x2='1169' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='1133' x2='1169' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='1135' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='1161' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='1151' y='462' class='m b t""
    & _c_rC19
    & ""' text-anchor='middle'>""
    & _t_rC19
    & ""</text><text x='1151' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aC19
    & ""→""
    & _t_dC19
    & ""</text><text x='1151' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tC19
    & ""'>""
    & _t_tC19
    & ""</tspan></text><text x='1151' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kC19
    & ""</text><rect x='1190' y='260' width='188' height='370' rx='6' class='pn'/><text x='1202' y='282' class='m b'>TREN 20</text><text x='1366' y='282' class='s d' text-anchor='end'>""
    & _t_n20
    & "" retros</text><rect x='1202' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rA20
    & ""' stroke-width='3'/><text x='1226' y='311' class='s b' text-anchor='middle'>F-A</text><rect x='1212' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(1212,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haA20, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdA20, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='1208' x2='1244' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='1208' x2='1244' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='1210' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='1236' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='1226' y='462' class='m b t""
    & _c_rA20
    & ""' text-anchor='middle'>""
    & _t_rA20
    & ""</text><text x='1226' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aA20
VAR _s10 =
    ""→""
    & _t_dA20
    & ""</text><text x='1226' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tA20
    & ""'>""
    & _t_tA20
    & ""</tspan></text><text x='1226' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kA20
    & ""</text><rect x='1262' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rB20
    & ""' stroke-width='3'/><text x='1286' y='311' class='s b' text-anchor='middle'>F-B</text><rect x='1272' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(1272,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haB20, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdB20, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='1268' x2='1304' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='1268' x2='1304' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='1270' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='1296' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='1286' y='462' class='m b t""
    & _c_rB20
    & ""' text-anchor='middle'>""
    & _t_rB20
    & ""</text><text x='1286' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aB20
    & ""→""
    & _t_dB20
    & ""</text><text x='1286' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tB20
    & ""'>""
    & _t_tB20
    & ""</tspan></text><text x='1286' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kB20
    & ""</text><rect x='1322' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rC20
    & ""' stroke-width='3'/><text x='1346' y='311' class='s b' text-anchor='middle'>F-C</text><rect x='1332' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(1332,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haC20, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdC20, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='1328' x2='1364' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='1328' x2='1364' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='1330' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='1356' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='1346' y='462' class='m b t""
    & _c_rC20
    & ""' text-anchor='middle'>""
    & _t_rC20
    & ""</text><text x='1346' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aC20
VAR _s11 =
    ""→""
    & _t_dC20
    & ""</text><text x='1346' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tC20
    & ""'>""
    & _t_tC20
    & ""</tspan></text><text x='1346' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kC20
    & ""</text><rect x='1385' y='260' width='188' height='370' rx='6' class='pn'/><text x='1397' y='282' class='m b'>TREN 21</text><text x='1561' y='282' class='s d' text-anchor='end'>""
    & _t_n21
    & "" retros</text><rect x='1397' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rA21
    & ""' stroke-width='3'/><text x='1421' y='311' class='s b' text-anchor='middle'>F-A</text><rect x='1407' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(1407,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haA21, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdA21, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='1403' x2='1439' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='1403' x2='1439' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='1405' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='1431' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='1421' y='462' class='m b t""
    & _c_rA21
    & ""' text-anchor='middle'>""
    & _t_rA21
    & ""</text><text x='1421' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aA21
    & ""→""
    & _t_dA21
    & ""</text><text x='1421' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tA21
    & ""'>""
    & _t_tA21
    & ""</tspan></text><text x='1421' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kA21
    & ""</text><rect x='1457' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rB21
    & ""' stroke-width='3'/><text x='1481' y='311' class='s b' text-anchor='middle'>F-B</text><rect x='1467' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(1467,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haB21, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdB21, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='1463' x2='1499' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='1463' x2='1499' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='1465' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='1491' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='1481' y='462' class='m b t""
    & _c_rB21
    & ""' text-anchor='middle'>""
    & _t_rB21
VAR _s12 =
    ""</text><text x='1481' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aB21
    & ""→""
    & _t_dB21
    & ""</text><text x='1481' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tB21
    & ""'>""
    & _t_tB21
    & ""</tspan></text><text x='1481' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kB21
    & ""</text><rect x='1517' y='296' width='48' height='140' rx='8' fill='rgb(26,40,110)' class='s""
    & _c_rC21
    & ""' stroke-width='3'/><text x='1541' y='311' class='s b' text-anchor='middle'>F-C</text><rect x='1527' y='318' width='28' height='100' fill='rgb(230,231,232)'/><g transform='translate(1527,418) scale(1,-1)'><rect width='28' height='""
    & FORMAT ( _n_haC21, ""0"" )
    & ""' fill='rgb(242,169,0)' fill-opacity='.85'/><rect x='7' width='14' height='""
    & FORMAT ( _n_hdC21, ""0"" )
    & ""' fill='rgb(46,133,64)'/></g><line x1='1523' x2='1559' y1='343' y2='343' stroke='rgb(204,0,0)' stroke-dasharray='3 2'/><line x1='1523' x2='1559' y1='403' y2='403' stroke='rgb(180,190,200)' stroke-dasharray='2 2'/><rect x='1525' y='436' width='6' height='10' fill='rgb(26,40,110)'/><rect x='1551' y='436' width='6' height='10' fill='rgb(26,40,110)'/><text x='1541' y='462' class='m b t""
    & _c_rC21
    & ""' text-anchor='middle'>""
    & _t_rC21
    & ""</text><text x='1541' y='478' class='s' text-anchor='middle' style='font-size:10px'>""
    & _t_aC21
    & ""→""
    & _t_dC21
    & ""</text><text x='1541' y='493' class='s d' text-anchor='middle' style='font-size:10px'>NTU <tspan class='t""
    & _c_tC21
    & ""'>""
    & _t_tC21
    & ""</tspan></text><text x='1541' y='508' class='s d' text-anchor='middle' style='font-size:10px'>n = ""
    & _t_kC21
    & ""</text><text x='20' y='646' class='s d'>Medidor: escala 0–20 psi · línea roja = setpoint · línea gris = lecho limpio · texto = recuperación de ΔP, ΔP antes→después (psi), NTU de salida y número de retrolavados</text><rect x='20' y='664' width='560' height='200' rx='6' class='pn'/><text x='34' y='686' class='h'>CARRERA ENTRE RETROLAVADOS POR TREN (h)</text><line x1='34' x2='566' y1='840' y2='840' stroke='rgb(209,211,212)'/><g transform='translate(53,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nc14, ""0"" )
    & ""' rx='2' fill='rgb(70,130,190)'/></g><text x='72.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T14</text><text x='72' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nc14, ""0"" )
    & "")'>""
    & _t_c14
    & ""</text><g transform='translate(118,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nc15, ""0"" )
    & ""' rx='2' fill='rgb(70,130,190)'/></g><text x='137.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T15</text><text x='138' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nc15, ""0"" )
VAR _s13 =
    "")'>""
    & _t_c15
    & ""</text><g transform='translate(183,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nc16, ""0"" )
    & ""' rx='2' fill='rgb(70,130,190)'/></g><text x='202.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T16</text><text x='202' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nc16, ""0"" )
    & "")'>""
    & _t_c16
    & ""</text><g transform='translate(248,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nc17, ""0"" )
    & ""' rx='2' fill='rgb(70,130,190)'/></g><text x='267.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T17</text><text x='268' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nc17, ""0"" )
    & "")'>""
    & _t_c17
    & ""</text><g transform='translate(313,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nc18, ""0"" )
    & ""' rx='2' fill='rgb(70,130,190)'/></g><text x='332.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T18</text><text x='332' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nc18, ""0"" )
    & "")'>""
    & _t_c18
    & ""</text><g transform='translate(378,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nc19, ""0"" )
    & ""' rx='2' fill='rgb(70,130,190)'/></g><text x='397.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T19</text><text x='398' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nc19, ""0"" )
    & "")'>""
    & _t_c19
    & ""</text><g transform='translate(443,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nc20, ""0"" )
    & ""' rx='2' fill='rgb(70,130,190)'/></g><text x='462.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T20</text><text x='462' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nc20, ""0"" )
    & "")'>""
    & _t_c20
    & ""</text><g transform='translate(508,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nc21, ""0"" )
    & ""' rx='2' fill='rgb(70,130,190)'/></g><text x='527.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T21</text><text x='528' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nc21, ""0"" )
    & "")'>""
    & _t_c21
    & ""</text><rect x='596' y='664' width='560' height='200' rx='6' class='pn'/><text x='610' y='686' class='h'>QUÍMICA DE REMOJO POR RETROLAVADO (gal)</text><line x1='610' x2='1142' y1='840' y2='840' stroke='rgb(209,211,212)'/><g transform='translate(629,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nq14, ""0"" )
VAR _s14 =
    ""' rx='2' fill='rgb(70,130,190)'/></g><text x='648.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T14</text><text x='648' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nq14, ""0"" )
    & "")'>""
    & _t_q14
    & ""</text><g transform='translate(694,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nq15, ""0"" )
    & ""' rx='2' fill='rgb(70,130,190)'/></g><text x='713.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T15</text><text x='714' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nq15, ""0"" )
    & "")'>""
    & _t_q15
    & ""</text><g transform='translate(759,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nq16, ""0"" )
    & ""' rx='2' fill='rgb(70,130,190)'/></g><text x='778.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T16</text><text x='778' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nq16, ""0"" )
    & "")'>""
    & _t_q16
    & ""</text><g transform='translate(824,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nq17, ""0"" )
    & ""' rx='2' fill='rgb(70,130,190)'/></g><text x='843.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T17</text><text x='844' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nq17, ""0"" )
    & "")'>""
    & _t_q17
    & ""</text><g transform='translate(889,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nq18, ""0"" )
    & ""' rx='2' fill='rgb(70,130,190)'/></g><text x='908.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T18</text><text x='908' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nq18, ""0"" )
    & "")'>""
    & _t_q18
    & ""</text><g transform='translate(954,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nq19, ""0"" )
    & ""' rx='2' fill='rgb(70,130,190)'/></g><text x='973.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T19</text><text x='974' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nq19, ""0"" )
    & "")'>""
    & _t_q19
    & ""</text><g transform='translate(1019,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nq20, ""0"" )
    & ""' rx='2' fill='rgb(70,130,190)'/></g><text x='1038.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T20</text><text x='1038' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nq20, ""0"" )
    & "")'>""
    & _t_q20
VAR _s15 =
    ""</text><g transform='translate(1084,840) scale(1,-1)'><rect width='39' height='""
    & FORMAT ( _n_nq21, ""0"" )
    & ""' rx='2' fill='rgb(70,130,190)'/></g><text x='1103.5' y='855' class='s d' text-anchor='middle' style='font-size:10px'>T21</text><text x='1104' y='835' class='s b' text-anchor='middle' transform='translate(0,-""
    & FORMAT ( _n_nq21, ""0"" )
    & "")'>""
    & _t_q21
    & ""</text><rect x='1172' y='664' width='408' height='200' rx='6' class='pn'/><text x='1186' y='686' class='h'>RESUMEN</text><text x='1186' y='716' class='l b talm'>""
    & FORMAT ( _n_al_f, ""0"" )
    & ""</text><text x='1320' y='715' class='s d'>Filtros con recuperación &lt; 85 % (de 24)</text><text x='1186' y='746' class='l b'>""
    & _t_frt
    & ""</text><text x='1320' y='745' class='s d'>Filtros retrolavados en el periodo</text><text x='1186' y='776' class='l b'>""
    & _t_qtot
    & ""</text><text x='1320' y='775' class='s d'>Galones de química de remojo</text><text x='1186' y='806' class='l b'>""
    & _t_dpg
    & ""</text><text x='1320' y='805' class='s d'>psi recuperados por galón</text><text x='1186' y='836' class='l b'>""
    & _t_dp_a
    & "" → ""
    & _t_dp_d
    & ""</text><text x='1320' y='835' class='s d'>ΔP promedio antes → después (psi)</text><circle cx='24' cy='886' r='6' class='fok'/><text x='36' y='890' class='s d'>En rango / objetivo ±10 %</text><circle cx='199' cy='886' r='6' class='fwarn'/><text x='211' y='890' class='s d'>Atención</text><circle cx='374' cy='886' r='6' class='falm'/><text x='386' y='890' class='s d'>Alarma</text><circle cx='549' cy='886' r='6' class='fnd'/><text x='561' y='890' class='s d'>Sin dato</text><rect class='hot ""
    & _c_hhsTREN14
    & ""' data-eq='TREN 14' x='20' y='260' width='188' height='370' rx='8'/><rect class='hot ""
    & _c_hhsTREN15
    & ""' data-eq='TREN 15' x='215' y='260' width='188' height='370' rx='8'/><rect class='hot ""
    & _c_hhsTREN16
    & ""' data-eq='TREN 16' x='410' y='260' width='188' height='370' rx='8'/><rect class='hot ""
    & _c_hhsTREN17
    & ""' data-eq='TREN 17' x='605' y='260' width='188' height='370' rx='8'/><rect class='hot ""
    & _c_hhsTREN18
    & ""' data-eq='TREN 18' x='800' y='260' width='188' height='370' rx='8'/><rect class='hot ""
    & _c_hhsTREN19
    & ""' data-eq='TREN 19' x='995' y='260' width='188' height='370' rx='8'/><rect class='hot ""
    & _c_hhsTREN20
    & ""' data-eq='TREN 20' x='1190' y='260' width='188' height='370' rx='8'/><rect class='hot ""
    & _c_hhsTREN21
    & ""' data-eq='TREN 21' x='1385' y='260' width='188' height='370' rx='8'/></svg>""
VAR _svg = _s0 & _s1 & _s2 & _s3 & _s4 & _s5 & _s6 & _s7 & _s8 & _s9 & _s10 & _s11 & _s12 & _s13 & _s14 & _s15
RETURN
    ""data:image/svg+xml;utf8,"" & SUBSTITUTE ( SUBSTITUTE ( _svg, ""%"", ""%25"" ), ""#"", ""%23"" )");
Crear("Registro_Diario", "SCADA Inventario SVG", @"// SCADA Inventario SVG · generado automáticamente. Data category = Image URL.
// Usa solo medidas y columnas que ya existen en Tablero_Diario_Rubiales.
VAR _sENTRADAFWKO1RD = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 1"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAFWKO1RD = CALCULATE ( CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = ""ENTRADA FWKO 1"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADAFWKO2RD = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 2"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAFWKO2RD = CALCULATE ( CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = ""ENTRADA FWKO 2"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADAFWKO3RD = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 3"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAFWKO3RD = CALCULATE ( CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = ""ENTRADA FWKO 3"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADAFWKO4RD = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 4"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAFWKO4RD = CALCULATE ( CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = ""ENTRADA FWKO 4"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADAFWKO5RD = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 5"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAFWKO5RD = CALCULATE ( CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = ""ENTRADA FWKO 5"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADATANQUEDECABEZA1RD = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA TANQUE DE CABEZA 1"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADATANQUEDECABEZA1RD = CALCULATE ( CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = ""ENTRADA TANQUE DE CABEZA 1"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADATANQUEDECABEZA2RD = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA TANQUE DE CABEZA 2"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADATANQUEDECABEZA2RD = CALCULATE ( CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = ""ENTRADA TANQUE DE CABEZA 2"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADATRATADORESRD = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA TRATADORES"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADATRATADORESRD = CALCULATE ( CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = ""ENTRADA TRATADORES"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sRECUPERACIONSKIMTANKRD = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""RECUPERACION SKIM TANK"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsRECUPERACIONSKIMTANKRD = CALCULATE ( CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = ""RECUPERACION SKIM TANK"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADAALMACENAMIENTORD = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA ALMACENAMIENTO"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAALMACENAMIENTORD = CALCULATE ( CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = ""ENTRADA ALMACENAMIENTO"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADAFWKO1AEAE = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 1 (AE)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAFWKO1AEAE = CALCULATE ( CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = ""ENTRADA FWKO 1 (AE)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADAFWKO2AEAE = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 2 (AE)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAFWKO2AEAE = CALCULATE ( CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = ""ENTRADA FWKO 2 (AE)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADAFWKO3AEAE = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 3 (AE)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAFWKO3AEAE = CALCULATE ( CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = ""ENTRADA FWKO 3 (AE)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADAFWKO4AEAE = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 4 (AE)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAFWKO4AEAE = CALCULATE ( CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = ""ENTRADA FWKO 4 (AE)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADAFWKO5AEAE = CALCULATE ( CALCULATE ( [Días de stock piso exacto], Dim_Puntos[Punto] = ""ENTRADA FWKO 5 (AE)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAFWKO5AEAE = CALCULATE ( CALCULATE ( [Existencias piso gal], Dim_Puntos[Punto] = ""ENTRADA FWKO 5 (AE)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADAFWKO1RIRI = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""ENTRADA FWKO 1 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAFWKO1RIRI = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""ENTRADA FWKO 1 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sSALIDAFWKO1RIRI = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""SALIDA FWKO 1 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsSALIDAFWKO1RIRI = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""SALIDA FWKO 1 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADAFWKO2RIRI = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""ENTRADA FWKO 2 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAFWKO2RIRI = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""ENTRADA FWKO 2 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sSALIDAFWKO2RIRI = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""SALIDA FWKO 2 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsSALIDAFWKO2RIRI = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""SALIDA FWKO 2 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADAFWKO3RIRI = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""ENTRADA FWKO 3 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAFWKO3RIRI = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""ENTRADA FWKO 3 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sSALIDAFWKO3RIRI = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""SALIDA FWKO 3 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsSALIDAFWKO3RIRI = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""SALIDA FWKO 3 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADAFWKO4RIRI = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""ENTRADA FWKO 4 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAFWKO4RIRI = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""ENTRADA FWKO 4 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sSALIDAFWKO4RIRI = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""SALIDA FWKO 4 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsSALIDAFWKO4RIRI = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""SALIDA FWKO 4 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sENTRADAFWKO5RIRI = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""ENTRADA FWKO 5 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsENTRADAFWKO5RIRI = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""ENTRADA FWKO 5 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sSALIDAFWKO5RIRI = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""SALIDA FWKO 5 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsSALIDAFWKO5RIRI = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""SALIDA FWKO 5 (RI)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN15COCO = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 15 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN15COCO = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 15 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN16COCO = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 16 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN16COCO = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 16 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN17COCO = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 17 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN17COCO = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 17 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN18COCO = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 18 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN18COCO = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 18 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN19COCO = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 19 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN19COCO = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 19 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN20COCO = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 20 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN20COCO = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 20 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN21COCO = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 21 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN21COCO = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 21 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN22COCO = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 22 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN22COCO = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 22 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN23COCO = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 23 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN23COCO = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 23 (CO)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN15FLFL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 15 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN15FLFL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 15 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN16FLFL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 16 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN16FLFL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 16 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN17FLFL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 17 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN17FLFL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 17 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN18FLFL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 18 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN18FLFL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 18 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN19FLFL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 19 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN19FLFL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 19 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN20FLFL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 20 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN20FLFL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 20 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN21FLFL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 21 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN21FLFL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 21 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN22FLFL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 22 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN22FLFL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 22 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN23FLFL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 23 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN23FLFL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 23 (FL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN15CLCL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 15 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN15CLCL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 15 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN16CLCL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 16 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN16CLCL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 16 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN17CLCL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 17 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN17CLCL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 17 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN18CLCL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 18 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN18CLCL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 18 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN19CLCL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 19 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN19CLCL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 19 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN20CLCL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 20 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN20CLCL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 20 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN21CLCL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 21 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN21CLCL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 21 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN22CLCL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 22 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN22CLCL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 22 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _sTREN23CLCL = CALCULATE ( CALCULATE ( [Días de stock piso exacto (agua)], Dim_Puntos_Agua[Punto] = ""TREN 23 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _gsTREN23CLCL = CALCULATE ( CALCULATE ( [Existencias piso gal (agua)], Dim_Puntos_Agua[Punto] = ""TREN 23 (CL)"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _bod_rd = CALCULATE ( CALCULATE ( [Existencias bodega gal], Dim_Puntos[Producto] = ""Rompedor EXP-EB-10079"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _bod_ae = CALCULATE ( CALCULATE ( [Existencias bodega gal], Dim_Puntos[Producto] = ""Antiespumante MC MX 7-4533"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _bRD = CALCULATE ( CALCULATE ( [Existencias bodega gal], Dim_Puntos[Producto] = ""Rompedor EXP-EB-10079"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _bAE = CALCULATE ( CALCULATE ( [Existencias bodega gal], Dim_Puntos[Producto] = ""Antiespumante MC MX 7-4533"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _bRI = CALCULATE ( CALCULATE ( [Existencias bodega gal (agua)], Dim_Puntos_Agua[Producto] = ""Rompedor Inverso MC MX 7-6148"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _bCO = CALCULATE ( CALCULATE ( [Existencias bodega gal (agua)], Dim_Puntos_Agua[Producto] = ""Coagulante MC MX 7-4295"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _bFL = CALCULATE ( CALCULATE ( [Existencias bodega gal (agua)], Dim_Puntos_Agua[Producto] = ""Floculante MC MX 7-4240"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _bCL = CALCULATE ( CALCULATE ( [Existencias bodega gal (agua)], Dim_Puntos_Agua[Producto] = ""Clarificador MC MX 7-3882"" ), REMOVEFILTERS ( Dim_Puntos[Punto] ), REMOVEFILTERS ( Dim_Puntos_Agua[Punto] ) )
VAR _hsENTRADAFWKO1 = ( ISFILTERED ( Dim_Puntos[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos[Punto] ), Dim_Puntos[Punto] IN { ""ENTRADA FWKO 1"" } ) ) )
VAR _hsENTRADAFWKO2 = ( ISFILTERED ( Dim_Puntos[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos[Punto] ), Dim_Puntos[Punto] IN { ""ENTRADA FWKO 2"" } ) ) )
VAR _hsENTRADAFWKO3 = ( ISFILTERED ( Dim_Puntos[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos[Punto] ), Dim_Puntos[Punto] IN { ""ENTRADA FWKO 3"" } ) ) )
VAR _hsENTRADAFWKO4 = ( ISFILTERED ( Dim_Puntos[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos[Punto] ), Dim_Puntos[Punto] IN { ""ENTRADA FWKO 4"" } ) ) )
VAR _hsENTRADAFWKO5 = ( ISFILTERED ( Dim_Puntos[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos[Punto] ), Dim_Puntos[Punto] IN { ""ENTRADA FWKO 5"" } ) ) )
VAR _hsENTRADATANQUEDECABEZA1 = ( ISFILTERED ( Dim_Puntos[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos[Punto] ), Dim_Puntos[Punto] IN { ""ENTRADA TANQUE DE CABEZA 1"" } ) ) )
VAR _hsENTRADATANQUEDECABEZA2 = ( ISFILTERED ( Dim_Puntos[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos[Punto] ), Dim_Puntos[Punto] IN { ""ENTRADA TANQUE DE CABEZA 2"" } ) ) )
VAR _hsENTRADATRATADORES = ( ISFILTERED ( Dim_Puntos[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos[Punto] ), Dim_Puntos[Punto] IN { ""ENTRADA TRATADORES"" } ) ) )
VAR _hsRECUPERACIONSKIMTANK = ( ISFILTERED ( Dim_Puntos[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos[Punto] ), Dim_Puntos[Punto] IN { ""RECUPERACION SKIM TANK"" } ) ) )
VAR _hsENTRADAALMACENAMIENTO = ( ISFILTERED ( Dim_Puntos[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos[Punto] ), Dim_Puntos[Punto] IN { ""ENTRADA ALMACENAMIENTO"" } ) ) )
VAR _hsENTRADAFWKO1AE = ( ISFILTERED ( Dim_Puntos[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos[Punto] ), Dim_Puntos[Punto] IN { ""ENTRADA FWKO 1 (AE)"" } ) ) )
VAR _hsENTRADAFWKO2AE = ( ISFILTERED ( Dim_Puntos[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos[Punto] ), Dim_Puntos[Punto] IN { ""ENTRADA FWKO 2 (AE)"" } ) ) )
VAR _hsENTRADAFWKO3AE = ( ISFILTERED ( Dim_Puntos[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos[Punto] ), Dim_Puntos[Punto] IN { ""ENTRADA FWKO 3 (AE)"" } ) ) )
VAR _hsENTRADAFWKO4AE = ( ISFILTERED ( Dim_Puntos[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos[Punto] ), Dim_Puntos[Punto] IN { ""ENTRADA FWKO 4 (AE)"" } ) ) )
VAR _hsENTRADAFWKO5AE = ( ISFILTERED ( Dim_Puntos[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos[Punto] ), Dim_Puntos[Punto] IN { ""ENTRADA FWKO 5 (AE)"" } ) ) )
VAR _hsENTRADAFWKO1RIagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""ENTRADA FWKO 1 (RI)"" } ) ) )
VAR _hsSALIDAFWKO1RIagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""SALIDA FWKO 1 (RI)"" } ) ) )
VAR _hsENTRADAFWKO2RIagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""ENTRADA FWKO 2 (RI)"" } ) ) )
VAR _hsSALIDAFWKO2RIagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""SALIDA FWKO 2 (RI)"" } ) ) )
VAR _hsENTRADAFWKO3RIagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""ENTRADA FWKO 3 (RI)"" } ) ) )
VAR _hsSALIDAFWKO3RIagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""SALIDA FWKO 3 (RI)"" } ) ) )
VAR _hsENTRADAFWKO4RIagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""ENTRADA FWKO 4 (RI)"" } ) ) )
VAR _hsSALIDAFWKO4RIagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""SALIDA FWKO 4 (RI)"" } ) ) )
VAR _hsENTRADAFWKO5RIagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""ENTRADA FWKO 5 (RI)"" } ) ) )
VAR _hsSALIDAFWKO5RIagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""SALIDA FWKO 5 (RI)"" } ) ) )
VAR _hsTREN15COagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 15 (CO)"" } ) ) )
VAR _hsTREN16COagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 16 (CO)"" } ) ) )
VAR _hsTREN17COagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 17 (CO)"" } ) ) )
VAR _hsTREN18COagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 18 (CO)"" } ) ) )
VAR _hsTREN19COagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 19 (CO)"" } ) ) )
VAR _hsTREN20COagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 20 (CO)"" } ) ) )
VAR _hsTREN21COagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 21 (CO)"" } ) ) )
VAR _hsTREN22COagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 22 (CO)"" } ) ) )
VAR _hsTREN23COagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 23 (CO)"" } ) ) )
VAR _hsTREN15FLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 15 (FL)"" } ) ) )
VAR _hsTREN16FLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 16 (FL)"" } ) ) )
VAR _hsTREN17FLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 17 (FL)"" } ) ) )
VAR _hsTREN18FLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 18 (FL)"" } ) ) )
VAR _hsTREN19FLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 19 (FL)"" } ) ) )
VAR _hsTREN20FLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 20 (FL)"" } ) ) )
VAR _hsTREN21FLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 21 (FL)"" } ) ) )
VAR _hsTREN22FLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 22 (FL)"" } ) ) )
VAR _hsTREN23FLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 23 (FL)"" } ) ) )
VAR _hsTREN15CLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 15 (CL)"" } ) ) )
VAR _hsTREN16CLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 16 (CL)"" } ) ) )
VAR _hsTREN17CLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 17 (CL)"" } ) ) )
VAR _hsTREN18CLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 18 (CL)"" } ) ) )
VAR _hsTREN19CLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 19 (CL)"" } ) ) )
VAR _hsTREN20CLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 20 (CL)"" } ) ) )
VAR _hsTREN21CLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 21 (CL)"" } ) ) )
VAR _hsTREN22CLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 22 (CL)"" } ) ) )
VAR _hsTREN23CLagua = ( ISFILTERED ( Dim_Puntos_Agua[Punto] ) && NOT ISEMPTY ( FILTER ( VALUES ( Dim_Puntos_Agua[Punto] ), Dim_Puntos_Agua[Punto] IN { ""TREN 23 (CL)"" } ) ) )
VAR _c_hhsENTRADAALMACENAMIENTO = IF ( _hsENTRADAALMACENAMIENTO, ""hl"", ""nh"" )
VAR _c_hhsENTRADAFWKO1 = IF ( _hsENTRADAFWKO1, ""hl"", ""nh"" )
VAR _c_hhsENTRADAFWKO1AE = IF ( _hsENTRADAFWKO1AE, ""hl"", ""nh"" )
VAR _c_hhsENTRADAFWKO1RIagua = IF ( _hsENTRADAFWKO1RIagua, ""hl"", ""nh"" )
VAR _c_hhsENTRADAFWKO2 = IF ( _hsENTRADAFWKO2, ""hl"", ""nh"" )
VAR _c_hhsENTRADAFWKO2AE = IF ( _hsENTRADAFWKO2AE, ""hl"", ""nh"" )
VAR _c_hhsENTRADAFWKO2RIagua = IF ( _hsENTRADAFWKO2RIagua, ""hl"", ""nh"" )
VAR _c_hhsENTRADAFWKO3 = IF ( _hsENTRADAFWKO3, ""hl"", ""nh"" )
VAR _c_hhsENTRADAFWKO3AE = IF ( _hsENTRADAFWKO3AE, ""hl"", ""nh"" )
VAR _c_hhsENTRADAFWKO3RIagua = IF ( _hsENTRADAFWKO3RIagua, ""hl"", ""nh"" )
VAR _c_hhsENTRADAFWKO4 = IF ( _hsENTRADAFWKO4, ""hl"", ""nh"" )
VAR _c_hhsENTRADAFWKO4AE = IF ( _hsENTRADAFWKO4AE, ""hl"", ""nh"" )
VAR _c_hhsENTRADAFWKO4RIagua = IF ( _hsENTRADAFWKO4RIagua, ""hl"", ""nh"" )
VAR _c_hhsENTRADAFWKO5 = IF ( _hsENTRADAFWKO5, ""hl"", ""nh"" )
VAR _c_hhsENTRADAFWKO5AE = IF ( _hsENTRADAFWKO5AE, ""hl"", ""nh"" )
VAR _c_hhsENTRADAFWKO5RIagua = IF ( _hsENTRADAFWKO5RIagua, ""hl"", ""nh"" )
VAR _c_hhsENTRADATANQUEDECABEZA1 = IF ( _hsENTRADATANQUEDECABEZA1, ""hl"", ""nh"" )
VAR _c_hhsENTRADATANQUEDECABEZA2 = IF ( _hsENTRADATANQUEDECABEZA2, ""hl"", ""nh"" )
VAR _c_hhsENTRADATRATADORES = IF ( _hsENTRADATRATADORES, ""hl"", ""nh"" )
VAR _c_hhsRECUPERACIONSKIMTANK = IF ( _hsRECUPERACIONSKIMTANK, ""hl"", ""nh"" )
VAR _c_hhsSALIDAFWKO1RIagua = IF ( _hsSALIDAFWKO1RIagua, ""hl"", ""nh"" )
VAR _c_hhsSALIDAFWKO2RIagua = IF ( _hsSALIDAFWKO2RIagua, ""hl"", ""nh"" )
VAR _c_hhsSALIDAFWKO3RIagua = IF ( _hsSALIDAFWKO3RIagua, ""hl"", ""nh"" )
VAR _c_hhsSALIDAFWKO4RIagua = IF ( _hsSALIDAFWKO4RIagua, ""hl"", ""nh"" )
VAR _c_hhsSALIDAFWKO5RIagua = IF ( _hsSALIDAFWKO5RIagua, ""hl"", ""nh"" )
VAR _c_hhsTREN15CLagua = IF ( _hsTREN15CLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN15COagua = IF ( _hsTREN15COagua, ""hl"", ""nh"" )
VAR _c_hhsTREN15FLagua = IF ( _hsTREN15FLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN16CLagua = IF ( _hsTREN16CLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN16COagua = IF ( _hsTREN16COagua, ""hl"", ""nh"" )
VAR _c_hhsTREN16FLagua = IF ( _hsTREN16FLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN17CLagua = IF ( _hsTREN17CLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN17COagua = IF ( _hsTREN17COagua, ""hl"", ""nh"" )
VAR _c_hhsTREN17FLagua = IF ( _hsTREN17FLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN18CLagua = IF ( _hsTREN18CLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN18COagua = IF ( _hsTREN18COagua, ""hl"", ""nh"" )
VAR _c_hhsTREN18FLagua = IF ( _hsTREN18FLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN19CLagua = IF ( _hsTREN19CLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN19COagua = IF ( _hsTREN19COagua, ""hl"", ""nh"" )
VAR _c_hhsTREN19FLagua = IF ( _hsTREN19FLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN20CLagua = IF ( _hsTREN20CLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN20COagua = IF ( _hsTREN20COagua, ""hl"", ""nh"" )
VAR _c_hhsTREN20FLagua = IF ( _hsTREN20FLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN21CLagua = IF ( _hsTREN21CLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN21COagua = IF ( _hsTREN21COagua, ""hl"", ""nh"" )
VAR _c_hhsTREN21FLagua = IF ( _hsTREN21FLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN22CLagua = IF ( _hsTREN22CLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN22COagua = IF ( _hsTREN22COagua, ""hl"", ""nh"" )
VAR _c_hhsTREN22FLagua = IF ( _hsTREN22FLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN23CLagua = IF ( _hsTREN23CLagua, ""hl"", ""nh"" )
VAR _c_hhsTREN23COagua = IF ( _hsTREN23COagua, ""hl"", ""nh"" )
VAR _c_hhsTREN23FLagua = IF ( _hsTREN23FLagua, ""hl"", ""nh"" )
VAR _c_sENTRADAALMACENAMIENTORD = IF ( ISBLANK ( _sENTRADAALMACENAMIENTORD ), ""nd"", IF ( _sENTRADAALMACENAMIENTORD >= 5, ""ok"", IF ( _sENTRADAALMACENAMIENTORD >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADAFWKO1AEAE = IF ( ISBLANK ( _sENTRADAFWKO1AEAE ), ""nd"", IF ( _sENTRADAFWKO1AEAE >= 5, ""ok"", IF ( _sENTRADAFWKO1AEAE >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADAFWKO1RD = IF ( ISBLANK ( _sENTRADAFWKO1RD ), ""nd"", IF ( _sENTRADAFWKO1RD >= 5, ""ok"", IF ( _sENTRADAFWKO1RD >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADAFWKO1RIRI = IF ( ISBLANK ( _sENTRADAFWKO1RIRI ), ""nd"", IF ( _sENTRADAFWKO1RIRI >= 5, ""ok"", IF ( _sENTRADAFWKO1RIRI >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADAFWKO2AEAE = IF ( ISBLANK ( _sENTRADAFWKO2AEAE ), ""nd"", IF ( _sENTRADAFWKO2AEAE >= 5, ""ok"", IF ( _sENTRADAFWKO2AEAE >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADAFWKO2RD = IF ( ISBLANK ( _sENTRADAFWKO2RD ), ""nd"", IF ( _sENTRADAFWKO2RD >= 5, ""ok"", IF ( _sENTRADAFWKO2RD >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADAFWKO2RIRI = IF ( ISBLANK ( _sENTRADAFWKO2RIRI ), ""nd"", IF ( _sENTRADAFWKO2RIRI >= 5, ""ok"", IF ( _sENTRADAFWKO2RIRI >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADAFWKO3AEAE = IF ( ISBLANK ( _sENTRADAFWKO3AEAE ), ""nd"", IF ( _sENTRADAFWKO3AEAE >= 5, ""ok"", IF ( _sENTRADAFWKO3AEAE >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADAFWKO3RD = IF ( ISBLANK ( _sENTRADAFWKO3RD ), ""nd"", IF ( _sENTRADAFWKO3RD >= 5, ""ok"", IF ( _sENTRADAFWKO3RD >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADAFWKO3RIRI = IF ( ISBLANK ( _sENTRADAFWKO3RIRI ), ""nd"", IF ( _sENTRADAFWKO3RIRI >= 5, ""ok"", IF ( _sENTRADAFWKO3RIRI >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADAFWKO4AEAE = IF ( ISBLANK ( _sENTRADAFWKO4AEAE ), ""nd"", IF ( _sENTRADAFWKO4AEAE >= 5, ""ok"", IF ( _sENTRADAFWKO4AEAE >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADAFWKO4RD = IF ( ISBLANK ( _sENTRADAFWKO4RD ), ""nd"", IF ( _sENTRADAFWKO4RD >= 5, ""ok"", IF ( _sENTRADAFWKO4RD >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADAFWKO4RIRI = IF ( ISBLANK ( _sENTRADAFWKO4RIRI ), ""nd"", IF ( _sENTRADAFWKO4RIRI >= 5, ""ok"", IF ( _sENTRADAFWKO4RIRI >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADAFWKO5AEAE = IF ( ISBLANK ( _sENTRADAFWKO5AEAE ), ""nd"", IF ( _sENTRADAFWKO5AEAE >= 5, ""ok"", IF ( _sENTRADAFWKO5AEAE >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADAFWKO5RD = IF ( ISBLANK ( _sENTRADAFWKO5RD ), ""nd"", IF ( _sENTRADAFWKO5RD >= 5, ""ok"", IF ( _sENTRADAFWKO5RD >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADAFWKO5RIRI = IF ( ISBLANK ( _sENTRADAFWKO5RIRI ), ""nd"", IF ( _sENTRADAFWKO5RIRI >= 5, ""ok"", IF ( _sENTRADAFWKO5RIRI >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADATANQUEDECABEZA1RD = IF ( ISBLANK ( _sENTRADATANQUEDECABEZA1RD ), ""nd"", IF ( _sENTRADATANQUEDECABEZA1RD >= 5, ""ok"", IF ( _sENTRADATANQUEDECABEZA1RD >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADATANQUEDECABEZA2RD = IF ( ISBLANK ( _sENTRADATANQUEDECABEZA2RD ), ""nd"", IF ( _sENTRADATANQUEDECABEZA2RD >= 5, ""ok"", IF ( _sENTRADATANQUEDECABEZA2RD >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sENTRADATRATADORESRD = IF ( ISBLANK ( _sENTRADATRATADORESRD ), ""nd"", IF ( _sENTRADATRATADORESRD >= 5, ""ok"", IF ( _sENTRADATRATADORESRD >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sRECUPERACIONSKIMTANKRD = IF ( ISBLANK ( _sRECUPERACIONSKIMTANKRD ), ""nd"", IF ( _sRECUPERACIONSKIMTANKRD >= 5, ""ok"", IF ( _sRECUPERACIONSKIMTANKRD >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sSALIDAFWKO1RIRI = IF ( ISBLANK ( _sSALIDAFWKO1RIRI ), ""nd"", IF ( _sSALIDAFWKO1RIRI >= 5, ""ok"", IF ( _sSALIDAFWKO1RIRI >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sSALIDAFWKO2RIRI = IF ( ISBLANK ( _sSALIDAFWKO2RIRI ), ""nd"", IF ( _sSALIDAFWKO2RIRI >= 5, ""ok"", IF ( _sSALIDAFWKO2RIRI >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sSALIDAFWKO3RIRI = IF ( ISBLANK ( _sSALIDAFWKO3RIRI ), ""nd"", IF ( _sSALIDAFWKO3RIRI >= 5, ""ok"", IF ( _sSALIDAFWKO3RIRI >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sSALIDAFWKO4RIRI = IF ( ISBLANK ( _sSALIDAFWKO4RIRI ), ""nd"", IF ( _sSALIDAFWKO4RIRI >= 5, ""ok"", IF ( _sSALIDAFWKO4RIRI >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sSALIDAFWKO5RIRI = IF ( ISBLANK ( _sSALIDAFWKO5RIRI ), ""nd"", IF ( _sSALIDAFWKO5RIRI >= 5, ""ok"", IF ( _sSALIDAFWKO5RIRI >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN15CLCL = IF ( ISBLANK ( _sTREN15CLCL ), ""nd"", IF ( _sTREN15CLCL >= 5, ""ok"", IF ( _sTREN15CLCL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN15COCO = IF ( ISBLANK ( _sTREN15COCO ), ""nd"", IF ( _sTREN15COCO >= 5, ""ok"", IF ( _sTREN15COCO >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN15FLFL = IF ( ISBLANK ( _sTREN15FLFL ), ""nd"", IF ( _sTREN15FLFL >= 5, ""ok"", IF ( _sTREN15FLFL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN16CLCL = IF ( ISBLANK ( _sTREN16CLCL ), ""nd"", IF ( _sTREN16CLCL >= 5, ""ok"", IF ( _sTREN16CLCL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN16COCO = IF ( ISBLANK ( _sTREN16COCO ), ""nd"", IF ( _sTREN16COCO >= 5, ""ok"", IF ( _sTREN16COCO >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN16FLFL = IF ( ISBLANK ( _sTREN16FLFL ), ""nd"", IF ( _sTREN16FLFL >= 5, ""ok"", IF ( _sTREN16FLFL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN17CLCL = IF ( ISBLANK ( _sTREN17CLCL ), ""nd"", IF ( _sTREN17CLCL >= 5, ""ok"", IF ( _sTREN17CLCL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN17COCO = IF ( ISBLANK ( _sTREN17COCO ), ""nd"", IF ( _sTREN17COCO >= 5, ""ok"", IF ( _sTREN17COCO >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN17FLFL = IF ( ISBLANK ( _sTREN17FLFL ), ""nd"", IF ( _sTREN17FLFL >= 5, ""ok"", IF ( _sTREN17FLFL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN18CLCL = IF ( ISBLANK ( _sTREN18CLCL ), ""nd"", IF ( _sTREN18CLCL >= 5, ""ok"", IF ( _sTREN18CLCL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN18COCO = IF ( ISBLANK ( _sTREN18COCO ), ""nd"", IF ( _sTREN18COCO >= 5, ""ok"", IF ( _sTREN18COCO >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN18FLFL = IF ( ISBLANK ( _sTREN18FLFL ), ""nd"", IF ( _sTREN18FLFL >= 5, ""ok"", IF ( _sTREN18FLFL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN19CLCL = IF ( ISBLANK ( _sTREN19CLCL ), ""nd"", IF ( _sTREN19CLCL >= 5, ""ok"", IF ( _sTREN19CLCL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN19COCO = IF ( ISBLANK ( _sTREN19COCO ), ""nd"", IF ( _sTREN19COCO >= 5, ""ok"", IF ( _sTREN19COCO >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN19FLFL = IF ( ISBLANK ( _sTREN19FLFL ), ""nd"", IF ( _sTREN19FLFL >= 5, ""ok"", IF ( _sTREN19FLFL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN20CLCL = IF ( ISBLANK ( _sTREN20CLCL ), ""nd"", IF ( _sTREN20CLCL >= 5, ""ok"", IF ( _sTREN20CLCL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN20COCO = IF ( ISBLANK ( _sTREN20COCO ), ""nd"", IF ( _sTREN20COCO >= 5, ""ok"", IF ( _sTREN20COCO >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN20FLFL = IF ( ISBLANK ( _sTREN20FLFL ), ""nd"", IF ( _sTREN20FLFL >= 5, ""ok"", IF ( _sTREN20FLFL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN21CLCL = IF ( ISBLANK ( _sTREN21CLCL ), ""nd"", IF ( _sTREN21CLCL >= 5, ""ok"", IF ( _sTREN21CLCL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN21COCO = IF ( ISBLANK ( _sTREN21COCO ), ""nd"", IF ( _sTREN21COCO >= 5, ""ok"", IF ( _sTREN21COCO >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN21FLFL = IF ( ISBLANK ( _sTREN21FLFL ), ""nd"", IF ( _sTREN21FLFL >= 5, ""ok"", IF ( _sTREN21FLFL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN22CLCL = IF ( ISBLANK ( _sTREN22CLCL ), ""nd"", IF ( _sTREN22CLCL >= 5, ""ok"", IF ( _sTREN22CLCL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN22COCO = IF ( ISBLANK ( _sTREN22COCO ), ""nd"", IF ( _sTREN22COCO >= 5, ""ok"", IF ( _sTREN22COCO >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN22FLFL = IF ( ISBLANK ( _sTREN22FLFL ), ""nd"", IF ( _sTREN22FLFL >= 5, ""ok"", IF ( _sTREN22FLFL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN23CLCL = IF ( ISBLANK ( _sTREN23CLCL ), ""nd"", IF ( _sTREN23CLCL >= 5, ""ok"", IF ( _sTREN23CLCL >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN23COCO = IF ( ISBLANK ( _sTREN23COCO ), ""nd"", IF ( _sTREN23COCO >= 5, ""ok"", IF ( _sTREN23COCO >= 2, ""warn"", ""alm"" ) ) )
VAR _c_sTREN23FLFL = IF ( ISBLANK ( _sTREN23FLFL ), ""nd"", IF ( _sTREN23FLFL >= 5, ""ok"", IF ( _sTREN23FLFL >= 2, ""warn"", ""alm"" ) ) )
VAR _n_hsENTRADAFWKO1RD = IF ( ISBLANK ( _sENTRADAFWKO1RD ) || _sENTRADAFWKO1RD <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAFWKO1RD, 15 ) / 15, 0 ) )
VAR _n_hsENTRADAFWKO2RD = IF ( ISBLANK ( _sENTRADAFWKO2RD ) || _sENTRADAFWKO2RD <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAFWKO2RD, 15 ) / 15, 0 ) )
VAR _n_hsENTRADAFWKO3RD = IF ( ISBLANK ( _sENTRADAFWKO3RD ) || _sENTRADAFWKO3RD <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAFWKO3RD, 15 ) / 15, 0 ) )
VAR _n_hsENTRADAFWKO4RD = IF ( ISBLANK ( _sENTRADAFWKO4RD ) || _sENTRADAFWKO4RD <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAFWKO4RD, 15 ) / 15, 0 ) )
VAR _n_hsENTRADAFWKO5RD = IF ( ISBLANK ( _sENTRADAFWKO5RD ) || _sENTRADAFWKO5RD <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAFWKO5RD, 15 ) / 15, 0 ) )
VAR _n_hsENTRADATANQUEDECABEZA1RD = IF ( ISBLANK ( _sENTRADATANQUEDECABEZA1RD ) || _sENTRADATANQUEDECABEZA1RD <= 0, 0, ROUND ( 50 * MIN ( _sENTRADATANQUEDECABEZA1RD, 15 ) / 15, 0 ) )
VAR _n_hsENTRADATANQUEDECABEZA2RD = IF ( ISBLANK ( _sENTRADATANQUEDECABEZA2RD ) || _sENTRADATANQUEDECABEZA2RD <= 0, 0, ROUND ( 50 * MIN ( _sENTRADATANQUEDECABEZA2RD, 15 ) / 15, 0 ) )
VAR _n_hsENTRADATRATADORESRD = IF ( ISBLANK ( _sENTRADATRATADORESRD ) || _sENTRADATRATADORESRD <= 0, 0, ROUND ( 50 * MIN ( _sENTRADATRATADORESRD, 15 ) / 15, 0 ) )
VAR _n_hsRECUPERACIONSKIMTANKRD = IF ( ISBLANK ( _sRECUPERACIONSKIMTANKRD ) || _sRECUPERACIONSKIMTANKRD <= 0, 0, ROUND ( 50 * MIN ( _sRECUPERACIONSKIMTANKRD, 15 ) / 15, 0 ) )
VAR _n_hsENTRADAALMACENAMIENTORD = IF ( ISBLANK ( _sENTRADAALMACENAMIENTORD ) || _sENTRADAALMACENAMIENTORD <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAALMACENAMIENTORD, 15 ) / 15, 0 ) )
VAR _n_hsENTRADAFWKO1AEAE = IF ( ISBLANK ( _sENTRADAFWKO1AEAE ) || _sENTRADAFWKO1AEAE <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAFWKO1AEAE, 15 ) / 15, 0 ) )
VAR _n_hsENTRADAFWKO2AEAE = IF ( ISBLANK ( _sENTRADAFWKO2AEAE ) || _sENTRADAFWKO2AEAE <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAFWKO2AEAE, 15 ) / 15, 0 ) )
VAR _n_hsENTRADAFWKO3AEAE = IF ( ISBLANK ( _sENTRADAFWKO3AEAE ) || _sENTRADAFWKO3AEAE <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAFWKO3AEAE, 15 ) / 15, 0 ) )
VAR _n_hsENTRADAFWKO4AEAE = IF ( ISBLANK ( _sENTRADAFWKO4AEAE ) || _sENTRADAFWKO4AEAE <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAFWKO4AEAE, 15 ) / 15, 0 ) )
VAR _n_hsENTRADAFWKO5AEAE = IF ( ISBLANK ( _sENTRADAFWKO5AEAE ) || _sENTRADAFWKO5AEAE <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAFWKO5AEAE, 15 ) / 15, 0 ) )
VAR _n_hsENTRADAFWKO1RIRI = IF ( ISBLANK ( _sENTRADAFWKO1RIRI ) || _sENTRADAFWKO1RIRI <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAFWKO1RIRI, 15 ) / 15, 0 ) )
VAR _n_hsSALIDAFWKO1RIRI = IF ( ISBLANK ( _sSALIDAFWKO1RIRI ) || _sSALIDAFWKO1RIRI <= 0, 0, ROUND ( 50 * MIN ( _sSALIDAFWKO1RIRI, 15 ) / 15, 0 ) )
VAR _n_hsENTRADAFWKO2RIRI = IF ( ISBLANK ( _sENTRADAFWKO2RIRI ) || _sENTRADAFWKO2RIRI <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAFWKO2RIRI, 15 ) / 15, 0 ) )
VAR _n_hsSALIDAFWKO2RIRI = IF ( ISBLANK ( _sSALIDAFWKO2RIRI ) || _sSALIDAFWKO2RIRI <= 0, 0, ROUND ( 50 * MIN ( _sSALIDAFWKO2RIRI, 15 ) / 15, 0 ) )
VAR _n_hsENTRADAFWKO3RIRI = IF ( ISBLANK ( _sENTRADAFWKO3RIRI ) || _sENTRADAFWKO3RIRI <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAFWKO3RIRI, 15 ) / 15, 0 ) )
VAR _n_hsSALIDAFWKO3RIRI = IF ( ISBLANK ( _sSALIDAFWKO3RIRI ) || _sSALIDAFWKO3RIRI <= 0, 0, ROUND ( 50 * MIN ( _sSALIDAFWKO3RIRI, 15 ) / 15, 0 ) )
VAR _n_hsENTRADAFWKO4RIRI = IF ( ISBLANK ( _sENTRADAFWKO4RIRI ) || _sENTRADAFWKO4RIRI <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAFWKO4RIRI, 15 ) / 15, 0 ) )
VAR _n_hsSALIDAFWKO4RIRI = IF ( ISBLANK ( _sSALIDAFWKO4RIRI ) || _sSALIDAFWKO4RIRI <= 0, 0, ROUND ( 50 * MIN ( _sSALIDAFWKO4RIRI, 15 ) / 15, 0 ) )
VAR _n_hsENTRADAFWKO5RIRI = IF ( ISBLANK ( _sENTRADAFWKO5RIRI ) || _sENTRADAFWKO5RIRI <= 0, 0, ROUND ( 50 * MIN ( _sENTRADAFWKO5RIRI, 15 ) / 15, 0 ) )
VAR _n_hsSALIDAFWKO5RIRI = IF ( ISBLANK ( _sSALIDAFWKO5RIRI ) || _sSALIDAFWKO5RIRI <= 0, 0, ROUND ( 50 * MIN ( _sSALIDAFWKO5RIRI, 15 ) / 15, 0 ) )
VAR _n_hsTREN15COCO = IF ( ISBLANK ( _sTREN15COCO ) || _sTREN15COCO <= 0, 0, ROUND ( 50 * MIN ( _sTREN15COCO, 15 ) / 15, 0 ) )
VAR _n_hsTREN16COCO = IF ( ISBLANK ( _sTREN16COCO ) || _sTREN16COCO <= 0, 0, ROUND ( 50 * MIN ( _sTREN16COCO, 15 ) / 15, 0 ) )
VAR _n_hsTREN17COCO = IF ( ISBLANK ( _sTREN17COCO ) || _sTREN17COCO <= 0, 0, ROUND ( 50 * MIN ( _sTREN17COCO, 15 ) / 15, 0 ) )
VAR _n_hsTREN18COCO = IF ( ISBLANK ( _sTREN18COCO ) || _sTREN18COCO <= 0, 0, ROUND ( 50 * MIN ( _sTREN18COCO, 15 ) / 15, 0 ) )
VAR _n_hsTREN19COCO = IF ( ISBLANK ( _sTREN19COCO ) || _sTREN19COCO <= 0, 0, ROUND ( 50 * MIN ( _sTREN19COCO, 15 ) / 15, 0 ) )
VAR _n_hsTREN20COCO = IF ( ISBLANK ( _sTREN20COCO ) || _sTREN20COCO <= 0, 0, ROUND ( 50 * MIN ( _sTREN20COCO, 15 ) / 15, 0 ) )
VAR _n_hsTREN21COCO = IF ( ISBLANK ( _sTREN21COCO ) || _sTREN21COCO <= 0, 0, ROUND ( 50 * MIN ( _sTREN21COCO, 15 ) / 15, 0 ) )
VAR _n_hsTREN22COCO = IF ( ISBLANK ( _sTREN22COCO ) || _sTREN22COCO <= 0, 0, ROUND ( 50 * MIN ( _sTREN22COCO, 15 ) / 15, 0 ) )
VAR _n_hsTREN23COCO = IF ( ISBLANK ( _sTREN23COCO ) || _sTREN23COCO <= 0, 0, ROUND ( 50 * MIN ( _sTREN23COCO, 15 ) / 15, 0 ) )
VAR _n_hsTREN15FLFL = IF ( ISBLANK ( _sTREN15FLFL ) || _sTREN15FLFL <= 0, 0, ROUND ( 50 * MIN ( _sTREN15FLFL, 15 ) / 15, 0 ) )
VAR _n_hsTREN16FLFL = IF ( ISBLANK ( _sTREN16FLFL ) || _sTREN16FLFL <= 0, 0, ROUND ( 50 * MIN ( _sTREN16FLFL, 15 ) / 15, 0 ) )
VAR _n_hsTREN17FLFL = IF ( ISBLANK ( _sTREN17FLFL ) || _sTREN17FLFL <= 0, 0, ROUND ( 50 * MIN ( _sTREN17FLFL, 15 ) / 15, 0 ) )
VAR _n_hsTREN18FLFL = IF ( ISBLANK ( _sTREN18FLFL ) || _sTREN18FLFL <= 0, 0, ROUND ( 50 * MIN ( _sTREN18FLFL, 15 ) / 15, 0 ) )
VAR _n_hsTREN19FLFL = IF ( ISBLANK ( _sTREN19FLFL ) || _sTREN19FLFL <= 0, 0, ROUND ( 50 * MIN ( _sTREN19FLFL, 15 ) / 15, 0 ) )
VAR _n_hsTREN20FLFL = IF ( ISBLANK ( _sTREN20FLFL ) || _sTREN20FLFL <= 0, 0, ROUND ( 50 * MIN ( _sTREN20FLFL, 15 ) / 15, 0 ) )
VAR _n_hsTREN21FLFL = IF ( ISBLANK ( _sTREN21FLFL ) || _sTREN21FLFL <= 0, 0, ROUND ( 50 * MIN ( _sTREN21FLFL, 15 ) / 15, 0 ) )
VAR _n_hsTREN22FLFL = IF ( ISBLANK ( _sTREN22FLFL ) || _sTREN22FLFL <= 0, 0, ROUND ( 50 * MIN ( _sTREN22FLFL, 15 ) / 15, 0 ) )
VAR _n_hsTREN23FLFL = IF ( ISBLANK ( _sTREN23FLFL ) || _sTREN23FLFL <= 0, 0, ROUND ( 50 * MIN ( _sTREN23FLFL, 15 ) / 15, 0 ) )
VAR _n_hsTREN15CLCL = IF ( ISBLANK ( _sTREN15CLCL ) || _sTREN15CLCL <= 0, 0, ROUND ( 50 * MIN ( _sTREN15CLCL, 15 ) / 15, 0 ) )
VAR _n_hsTREN16CLCL = IF ( ISBLANK ( _sTREN16CLCL ) || _sTREN16CLCL <= 0, 0, ROUND ( 50 * MIN ( _sTREN16CLCL, 15 ) / 15, 0 ) )
VAR _n_hsTREN17CLCL = IF ( ISBLANK ( _sTREN17CLCL ) || _sTREN17CLCL <= 0, 0, ROUND ( 50 * MIN ( _sTREN17CLCL, 15 ) / 15, 0 ) )
VAR _n_hsTREN18CLCL = IF ( ISBLANK ( _sTREN18CLCL ) || _sTREN18CLCL <= 0, 0, ROUND ( 50 * MIN ( _sTREN18CLCL, 15 ) / 15, 0 ) )
VAR _n_hsTREN19CLCL = IF ( ISBLANK ( _sTREN19CLCL ) || _sTREN19CLCL <= 0, 0, ROUND ( 50 * MIN ( _sTREN19CLCL, 15 ) / 15, 0 ) )
VAR _n_hsTREN20CLCL = IF ( ISBLANK ( _sTREN20CLCL ) || _sTREN20CLCL <= 0, 0, ROUND ( 50 * MIN ( _sTREN20CLCL, 15 ) / 15, 0 ) )
VAR _n_hsTREN21CLCL = IF ( ISBLANK ( _sTREN21CLCL ) || _sTREN21CLCL <= 0, 0, ROUND ( 50 * MIN ( _sTREN21CLCL, 15 ) / 15, 0 ) )
VAR _n_hsTREN22CLCL = IF ( ISBLANK ( _sTREN22CLCL ) || _sTREN22CLCL <= 0, 0, ROUND ( 50 * MIN ( _sTREN22CLCL, 15 ) / 15, 0 ) )
VAR _n_hsTREN23CLCL = IF ( ISBLANK ( _sTREN23CLCL ) || _sTREN23CLCL <= 0, 0, ROUND ( 50 * MIN ( _sTREN23CLCL, 15 ) / 15, 0 ) )
VAR _n_al_c = IF ( _c_sENTRADAFWKO1RD IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADAFWKO2RD IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADAFWKO3RD IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADAFWKO4RD IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADAFWKO5RD IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADATANQUEDECABEZA1RD IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADATANQUEDECABEZA2RD IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADATRATADORESRD IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sRECUPERACIONSKIMTANKRD IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADAALMACENAMIENTORD IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADAFWKO1AEAE IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADAFWKO2AEAE IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADAFWKO3AEAE IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADAFWKO4AEAE IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADAFWKO5AEAE IN { ""warn"", ""alm"" }, 1, 0 )
VAR _n_al_a = IF ( _c_sENTRADAFWKO1RIRI IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sSALIDAFWKO1RIRI IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADAFWKO2RIRI IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sSALIDAFWKO2RIRI IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADAFWKO3RIRI IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sSALIDAFWKO3RIRI IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADAFWKO4RIRI IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sSALIDAFWKO4RIRI IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sENTRADAFWKO5RIRI IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sSALIDAFWKO5RIRI IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN15COCO IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN16COCO IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN17COCO IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN18COCO IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN19COCO IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN20COCO IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN21COCO IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN22COCO IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN23COCO IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN15FLFL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN16FLFL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN17FLFL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN18FLFL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN19FLFL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN20FLFL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN21FLFL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN22FLFL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN23FLFL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN15CLCL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN16CLCL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN17CLCL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN18CLCL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN19CLCL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN20CLCL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN21CLCL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN22CLCL IN { ""warn"", ""alm"" }, 1, 0 ) + IF ( _c_sTREN23CLCL IN { ""warn"", ""alm"" }, 1, 0 )
VAR _n_cr_c = IF ( _c_sENTRADAFWKO1RD = ""alm"", 1, 0 ) + IF ( _c_sENTRADAFWKO2RD = ""alm"", 1, 0 ) + IF ( _c_sENTRADAFWKO3RD = ""alm"", 1, 0 ) + IF ( _c_sENTRADAFWKO4RD = ""alm"", 1, 0 ) + IF ( _c_sENTRADAFWKO5RD = ""alm"", 1, 0 ) + IF ( _c_sENTRADATANQUEDECABEZA1RD = ""alm"", 1, 0 ) + IF ( _c_sENTRADATANQUEDECABEZA2RD = ""alm"", 1, 0 ) + IF ( _c_sENTRADATRATADORESRD = ""alm"", 1, 0 ) + IF ( _c_sRECUPERACIONSKIMTANKRD = ""alm"", 1, 0 ) + IF ( _c_sENTRADAALMACENAMIENTORD = ""alm"", 1, 0 ) + IF ( _c_sENTRADAFWKO1AEAE = ""alm"", 1, 0 ) + IF ( _c_sENTRADAFWKO2AEAE = ""alm"", 1, 0 ) + IF ( _c_sENTRADAFWKO3AEAE = ""alm"", 1, 0 ) + IF ( _c_sENTRADAFWKO4AEAE = ""alm"", 1, 0 ) + IF ( _c_sENTRADAFWKO5AEAE = ""alm"", 1, 0 ) + IF ( _c_sENTRADAFWKO1RIRI = ""alm"", 1, 0 ) + IF ( _c_sSALIDAFWKO1RIRI = ""alm"", 1, 0 ) + IF ( _c_sENTRADAFWKO2RIRI = ""alm"", 1, 0 ) + IF ( _c_sSALIDAFWKO2RIRI = ""alm"", 1, 0 ) + IF ( _c_sENTRADAFWKO3RIRI = ""alm"", 1, 0 ) + IF ( _c_sSALIDAFWKO3RIRI = ""alm"", 1, 0 ) + IF ( _c_sENTRADAFWKO4RIRI = ""alm"", 1, 0 ) + IF ( _c_sSALIDAFWKO4RIRI = ""alm"", 1, 0 ) + IF ( _c_sENTRADAFWKO5RIRI = ""alm"", 1, 0 ) + IF ( _c_sSALIDAFWKO5RIRI = ""alm"", 1, 0 ) + IF ( _c_sTREN15COCO = ""alm"", 1, 0 ) + IF ( _c_sTREN16COCO = ""alm"", 1, 0 ) + IF ( _c_sTREN17COCO = ""alm"", 1, 0 ) + IF ( _c_sTREN18COCO = ""alm"", 1, 0 ) + IF ( _c_sTREN19COCO = ""alm"", 1, 0 ) + IF ( _c_sTREN20COCO = ""alm"", 1, 0 ) + IF ( _c_sTREN21COCO = ""alm"", 1, 0 ) + IF ( _c_sTREN22COCO = ""alm"", 1, 0 ) + IF ( _c_sTREN23COCO = ""alm"", 1, 0 ) + IF ( _c_sTREN15FLFL = ""alm"", 1, 0 ) + IF ( _c_sTREN16FLFL = ""alm"", 1, 0 ) + IF ( _c_sTREN17FLFL = ""alm"", 1, 0 ) + IF ( _c_sTREN18FLFL = ""alm"", 1, 0 ) + IF ( _c_sTREN19FLFL = ""alm"", 1, 0 ) + IF ( _c_sTREN20FLFL = ""alm"", 1, 0 ) + IF ( _c_sTREN21FLFL = ""alm"", 1, 0 ) + IF ( _c_sTREN22FLFL = ""alm"", 1, 0 ) + IF ( _c_sTREN23FLFL = ""alm"", 1, 0 ) + IF ( _c_sTREN15CLCL = ""alm"", 1, 0 ) + IF ( _c_sTREN16CLCL = ""alm"", 1, 0 ) + IF ( _c_sTREN17CLCL = ""alm"", 1, 0 ) + IF ( _c_sTREN18CLCL = ""alm"", 1, 0 ) + IF ( _c_sTREN19CLCL = ""alm"", 1, 0 ) + IF ( _c_sTREN20CLCL = ""alm"", 1, 0 ) + IF ( _c_sTREN21CLCL = ""alm"", 1, 0 ) + IF ( _c_sTREN22CLCL = ""alm"", 1, 0 ) + IF ( _c_sTREN23CLCL = ""alm"", 1, 0 )
VAR _n_nbRD = IF ( ISBLANK ( _bRD ) || _bRD <= 0, 0, ROUND ( 330 * MIN ( _bRD, 4000 ) / 4000, 0 ) )
VAR _n_nbAE = IF ( ISBLANK ( _bAE ) || _bAE <= 0, 0, ROUND ( 330 * MIN ( _bAE, 4000 ) / 4000, 0 ) )
VAR _n_nbRI = IF ( ISBLANK ( _bRI ) || _bRI <= 0, 0, ROUND ( 330 * MIN ( _bRI, 4000 ) / 4000, 0 ) )
VAR _n_nbCO = IF ( ISBLANK ( _bCO ) || _bCO <= 0, 0, ROUND ( 330 * MIN ( _bCO, 4000 ) / 4000, 0 ) )
VAR _n_nbFL = IF ( ISBLANK ( _bFL ) || _bFL <= 0, 0, ROUND ( 330 * MIN ( _bFL, 4000 ) / 4000, 0 ) )
VAR _n_nbCL = IF ( ISBLANK ( _bCL ) || _bCL <= 0, 0, ROUND ( 330 * MIN ( _bCL, 4000 ) / 4000, 0 ) )
VAR _t_sENTRADAFWKO1RD = IF ( ISBLANK ( _sENTRADAFWKO1RD ), ""—"", FORMAT ( _sENTRADAFWKO1RD, ""0.0"" ) )
VAR _t_gsENTRADAFWKO1RD = IF ( ISBLANK ( _gsENTRADAFWKO1RD ), ""—"", FORMAT ( _gsENTRADAFWKO1RD, ""#,0"" ) )
VAR _t_sENTRADAFWKO2RD = IF ( ISBLANK ( _sENTRADAFWKO2RD ), ""—"", FORMAT ( _sENTRADAFWKO2RD, ""0.0"" ) )
VAR _t_gsENTRADAFWKO2RD = IF ( ISBLANK ( _gsENTRADAFWKO2RD ), ""—"", FORMAT ( _gsENTRADAFWKO2RD, ""#,0"" ) )
VAR _t_sENTRADAFWKO3RD = IF ( ISBLANK ( _sENTRADAFWKO3RD ), ""—"", FORMAT ( _sENTRADAFWKO3RD, ""0.0"" ) )
VAR _t_gsENTRADAFWKO3RD = IF ( ISBLANK ( _gsENTRADAFWKO3RD ), ""—"", FORMAT ( _gsENTRADAFWKO3RD, ""#,0"" ) )
VAR _t_sENTRADAFWKO4RD = IF ( ISBLANK ( _sENTRADAFWKO4RD ), ""—"", FORMAT ( _sENTRADAFWKO4RD, ""0.0"" ) )
VAR _t_gsENTRADAFWKO4RD = IF ( ISBLANK ( _gsENTRADAFWKO4RD ), ""—"", FORMAT ( _gsENTRADAFWKO4RD, ""#,0"" ) )
VAR _t_sENTRADAFWKO5RD = IF ( ISBLANK ( _sENTRADAFWKO5RD ), ""—"", FORMAT ( _sENTRADAFWKO5RD, ""0.0"" ) )
VAR _t_gsENTRADAFWKO5RD = IF ( ISBLANK ( _gsENTRADAFWKO5RD ), ""—"", FORMAT ( _gsENTRADAFWKO5RD, ""#,0"" ) )
VAR _t_sENTRADATANQUEDECABEZA1RD = IF ( ISBLANK ( _sENTRADATANQUEDECABEZA1RD ), ""—"", FORMAT ( _sENTRADATANQUEDECABEZA1RD, ""0.0"" ) )
VAR _t_gsENTRADATANQUEDECABEZA1RD = IF ( ISBLANK ( _gsENTRADATANQUEDECABEZA1RD ), ""—"", FORMAT ( _gsENTRADATANQUEDECABEZA1RD, ""#,0"" ) )
VAR _t_sENTRADATANQUEDECABEZA2RD = IF ( ISBLANK ( _sENTRADATANQUEDECABEZA2RD ), ""—"", FORMAT ( _sENTRADATANQUEDECABEZA2RD, ""0.0"" ) )
VAR _t_gsENTRADATANQUEDECABEZA2RD = IF ( ISBLANK ( _gsENTRADATANQUEDECABEZA2RD ), ""—"", FORMAT ( _gsENTRADATANQUEDECABEZA2RD, ""#,0"" ) )
VAR _t_sENTRADATRATADORESRD = IF ( ISBLANK ( _sENTRADATRATADORESRD ), ""—"", FORMAT ( _sENTRADATRATADORESRD, ""0.0"" ) )
VAR _t_gsENTRADATRATADORESRD = IF ( ISBLANK ( _gsENTRADATRATADORESRD ), ""—"", FORMAT ( _gsENTRADATRATADORESRD, ""#,0"" ) )
VAR _t_sRECUPERACIONSKIMTANKRD = IF ( ISBLANK ( _sRECUPERACIONSKIMTANKRD ), ""—"", FORMAT ( _sRECUPERACIONSKIMTANKRD, ""0.0"" ) )
VAR _t_gsRECUPERACIONSKIMTANKRD = IF ( ISBLANK ( _gsRECUPERACIONSKIMTANKRD ), ""—"", FORMAT ( _gsRECUPERACIONSKIMTANKRD, ""#,0"" ) )
VAR _t_sENTRADAALMACENAMIENTORD = IF ( ISBLANK ( _sENTRADAALMACENAMIENTORD ), ""—"", FORMAT ( _sENTRADAALMACENAMIENTORD, ""0.0"" ) )
VAR _t_gsENTRADAALMACENAMIENTORD = IF ( ISBLANK ( _gsENTRADAALMACENAMIENTORD ), ""—"", FORMAT ( _gsENTRADAALMACENAMIENTORD, ""#,0"" ) )
VAR _t_sENTRADAFWKO1AEAE = IF ( ISBLANK ( _sENTRADAFWKO1AEAE ), ""—"", FORMAT ( _sENTRADAFWKO1AEAE, ""0.0"" ) )
VAR _t_gsENTRADAFWKO1AEAE = IF ( ISBLANK ( _gsENTRADAFWKO1AEAE ), ""—"", FORMAT ( _gsENTRADAFWKO1AEAE, ""#,0"" ) )
VAR _t_sENTRADAFWKO2AEAE = IF ( ISBLANK ( _sENTRADAFWKO2AEAE ), ""—"", FORMAT ( _sENTRADAFWKO2AEAE, ""0.0"" ) )
VAR _t_gsENTRADAFWKO2AEAE = IF ( ISBLANK ( _gsENTRADAFWKO2AEAE ), ""—"", FORMAT ( _gsENTRADAFWKO2AEAE, ""#,0"" ) )
VAR _t_sENTRADAFWKO3AEAE = IF ( ISBLANK ( _sENTRADAFWKO3AEAE ), ""—"", FORMAT ( _sENTRADAFWKO3AEAE, ""0.0"" ) )
VAR _t_gsENTRADAFWKO3AEAE = IF ( ISBLANK ( _gsENTRADAFWKO3AEAE ), ""—"", FORMAT ( _gsENTRADAFWKO3AEAE, ""#,0"" ) )
VAR _t_sENTRADAFWKO4AEAE = IF ( ISBLANK ( _sENTRADAFWKO4AEAE ), ""—"", FORMAT ( _sENTRADAFWKO4AEAE, ""0.0"" ) )
VAR _t_gsENTRADAFWKO4AEAE = IF ( ISBLANK ( _gsENTRADAFWKO4AEAE ), ""—"", FORMAT ( _gsENTRADAFWKO4AEAE, ""#,0"" ) )
VAR _t_sENTRADAFWKO5AEAE = IF ( ISBLANK ( _sENTRADAFWKO5AEAE ), ""—"", FORMAT ( _sENTRADAFWKO5AEAE, ""0.0"" ) )
VAR _t_gsENTRADAFWKO5AEAE = IF ( ISBLANK ( _gsENTRADAFWKO5AEAE ), ""—"", FORMAT ( _gsENTRADAFWKO5AEAE, ""#,0"" ) )
VAR _t_sENTRADAFWKO1RIRI = IF ( ISBLANK ( _sENTRADAFWKO1RIRI ), ""—"", FORMAT ( _sENTRADAFWKO1RIRI, ""0.0"" ) )
VAR _t_gsENTRADAFWKO1RIRI = IF ( ISBLANK ( _gsENTRADAFWKO1RIRI ), ""—"", FORMAT ( _gsENTRADAFWKO1RIRI, ""#,0"" ) )
VAR _t_sSALIDAFWKO1RIRI = IF ( ISBLANK ( _sSALIDAFWKO1RIRI ), ""—"", FORMAT ( _sSALIDAFWKO1RIRI, ""0.0"" ) )
VAR _t_gsSALIDAFWKO1RIRI = IF ( ISBLANK ( _gsSALIDAFWKO1RIRI ), ""—"", FORMAT ( _gsSALIDAFWKO1RIRI, ""#,0"" ) )
VAR _t_sENTRADAFWKO2RIRI = IF ( ISBLANK ( _sENTRADAFWKO2RIRI ), ""—"", FORMAT ( _sENTRADAFWKO2RIRI, ""0.0"" ) )
VAR _t_gsENTRADAFWKO2RIRI = IF ( ISBLANK ( _gsENTRADAFWKO2RIRI ), ""—"", FORMAT ( _gsENTRADAFWKO2RIRI, ""#,0"" ) )
VAR _t_sSALIDAFWKO2RIRI = IF ( ISBLANK ( _sSALIDAFWKO2RIRI ), ""—"", FORMAT ( _sSALIDAFWKO2RIRI, ""0.0"" ) )
VAR _t_gsSALIDAFWKO2RIRI = IF ( ISBLANK ( _gsSALIDAFWKO2RIRI ), ""—"", FORMAT ( _gsSALIDAFWKO2RIRI, ""#,0"" ) )
VAR _t_sENTRADAFWKO3RIRI = IF ( ISBLANK ( _sENTRADAFWKO3RIRI ), ""—"", FORMAT ( _sENTRADAFWKO3RIRI, ""0.0"" ) )
VAR _t_gsENTRADAFWKO3RIRI = IF ( ISBLANK ( _gsENTRADAFWKO3RIRI ), ""—"", FORMAT ( _gsENTRADAFWKO3RIRI, ""#,0"" ) )
VAR _t_sSALIDAFWKO3RIRI = IF ( ISBLANK ( _sSALIDAFWKO3RIRI ), ""—"", FORMAT ( _sSALIDAFWKO3RIRI, ""0.0"" ) )
VAR _t_gsSALIDAFWKO3RIRI = IF ( ISBLANK ( _gsSALIDAFWKO3RIRI ), ""—"", FORMAT ( _gsSALIDAFWKO3RIRI, ""#,0"" ) )
VAR _t_sENTRADAFWKO4RIRI = IF ( ISBLANK ( _sENTRADAFWKO4RIRI ), ""—"", FORMAT ( _sENTRADAFWKO4RIRI, ""0.0"" ) )
VAR _t_gsENTRADAFWKO4RIRI = IF ( ISBLANK ( _gsENTRADAFWKO4RIRI ), ""—"", FORMAT ( _gsENTRADAFWKO4RIRI, ""#,0"" ) )
VAR _t_sSALIDAFWKO4RIRI = IF ( ISBLANK ( _sSALIDAFWKO4RIRI ), ""—"", FORMAT ( _sSALIDAFWKO4RIRI, ""0.0"" ) )
VAR _t_gsSALIDAFWKO4RIRI = IF ( ISBLANK ( _gsSALIDAFWKO4RIRI ), ""—"", FORMAT ( _gsSALIDAFWKO4RIRI, ""#,0"" ) )
VAR _t_sENTRADAFWKO5RIRI = IF ( ISBLANK ( _sENTRADAFWKO5RIRI ), ""—"", FORMAT ( _sENTRADAFWKO5RIRI, ""0.0"" ) )
VAR _t_gsENTRADAFWKO5RIRI = IF ( ISBLANK ( _gsENTRADAFWKO5RIRI ), ""—"", FORMAT ( _gsENTRADAFWKO5RIRI, ""#,0"" ) )
VAR _t_sSALIDAFWKO5RIRI = IF ( ISBLANK ( _sSALIDAFWKO5RIRI ), ""—"", FORMAT ( _sSALIDAFWKO5RIRI, ""0.0"" ) )
VAR _t_gsSALIDAFWKO5RIRI = IF ( ISBLANK ( _gsSALIDAFWKO5RIRI ), ""—"", FORMAT ( _gsSALIDAFWKO5RIRI, ""#,0"" ) )
VAR _t_sTREN15COCO = IF ( ISBLANK ( _sTREN15COCO ), ""—"", FORMAT ( _sTREN15COCO, ""0.0"" ) )
VAR _t_gsTREN15COCO = IF ( ISBLANK ( _gsTREN15COCO ), ""—"", FORMAT ( _gsTREN15COCO, ""#,0"" ) )
VAR _t_sTREN16COCO = IF ( ISBLANK ( _sTREN16COCO ), ""—"", FORMAT ( _sTREN16COCO, ""0.0"" ) )
VAR _t_gsTREN16COCO = IF ( ISBLANK ( _gsTREN16COCO ), ""—"", FORMAT ( _gsTREN16COCO, ""#,0"" ) )
VAR _t_sTREN17COCO = IF ( ISBLANK ( _sTREN17COCO ), ""—"", FORMAT ( _sTREN17COCO, ""0.0"" ) )
VAR _t_gsTREN17COCO = IF ( ISBLANK ( _gsTREN17COCO ), ""—"", FORMAT ( _gsTREN17COCO, ""#,0"" ) )
VAR _t_sTREN18COCO = IF ( ISBLANK ( _sTREN18COCO ), ""—"", FORMAT ( _sTREN18COCO, ""0.0"" ) )
VAR _t_gsTREN18COCO = IF ( ISBLANK ( _gsTREN18COCO ), ""—"", FORMAT ( _gsTREN18COCO, ""#,0"" ) )
VAR _t_sTREN19COCO = IF ( ISBLANK ( _sTREN19COCO ), ""—"", FORMAT ( _sTREN19COCO, ""0.0"" ) )
VAR _t_gsTREN19COCO = IF ( ISBLANK ( _gsTREN19COCO ), ""—"", FORMAT ( _gsTREN19COCO, ""#,0"" ) )
VAR _t_sTREN20COCO = IF ( ISBLANK ( _sTREN20COCO ), ""—"", FORMAT ( _sTREN20COCO, ""0.0"" ) )
VAR _t_gsTREN20COCO = IF ( ISBLANK ( _gsTREN20COCO ), ""—"", FORMAT ( _gsTREN20COCO, ""#,0"" ) )
VAR _t_sTREN21COCO = IF ( ISBLANK ( _sTREN21COCO ), ""—"", FORMAT ( _sTREN21COCO, ""0.0"" ) )
VAR _t_gsTREN21COCO = IF ( ISBLANK ( _gsTREN21COCO ), ""—"", FORMAT ( _gsTREN21COCO, ""#,0"" ) )
VAR _t_sTREN22COCO = IF ( ISBLANK ( _sTREN22COCO ), ""—"", FORMAT ( _sTREN22COCO, ""0.0"" ) )
VAR _t_gsTREN22COCO = IF ( ISBLANK ( _gsTREN22COCO ), ""—"", FORMAT ( _gsTREN22COCO, ""#,0"" ) )
VAR _t_sTREN23COCO = IF ( ISBLANK ( _sTREN23COCO ), ""—"", FORMAT ( _sTREN23COCO, ""0.0"" ) )
VAR _t_gsTREN23COCO = IF ( ISBLANK ( _gsTREN23COCO ), ""—"", FORMAT ( _gsTREN23COCO, ""#,0"" ) )
VAR _t_sTREN15FLFL = IF ( ISBLANK ( _sTREN15FLFL ), ""—"", FORMAT ( _sTREN15FLFL, ""0.0"" ) )
VAR _t_gsTREN15FLFL = IF ( ISBLANK ( _gsTREN15FLFL ), ""—"", FORMAT ( _gsTREN15FLFL, ""#,0"" ) )
VAR _t_sTREN16FLFL = IF ( ISBLANK ( _sTREN16FLFL ), ""—"", FORMAT ( _sTREN16FLFL, ""0.0"" ) )
VAR _t_gsTREN16FLFL = IF ( ISBLANK ( _gsTREN16FLFL ), ""—"", FORMAT ( _gsTREN16FLFL, ""#,0"" ) )
VAR _t_sTREN17FLFL = IF ( ISBLANK ( _sTREN17FLFL ), ""—"", FORMAT ( _sTREN17FLFL, ""0.0"" ) )
VAR _t_gsTREN17FLFL = IF ( ISBLANK ( _gsTREN17FLFL ), ""—"", FORMAT ( _gsTREN17FLFL, ""#,0"" ) )
VAR _t_sTREN18FLFL = IF ( ISBLANK ( _sTREN18FLFL ), ""—"", FORMAT ( _sTREN18FLFL, ""0.0"" ) )
VAR _t_gsTREN18FLFL = IF ( ISBLANK ( _gsTREN18FLFL ), ""—"", FORMAT ( _gsTREN18FLFL, ""#,0"" ) )
VAR _t_sTREN19FLFL = IF ( ISBLANK ( _sTREN19FLFL ), ""—"", FORMAT ( _sTREN19FLFL, ""0.0"" ) )
VAR _t_gsTREN19FLFL = IF ( ISBLANK ( _gsTREN19FLFL ), ""—"", FORMAT ( _gsTREN19FLFL, ""#,0"" ) )
VAR _t_sTREN20FLFL = IF ( ISBLANK ( _sTREN20FLFL ), ""—"", FORMAT ( _sTREN20FLFL, ""0.0"" ) )
VAR _t_gsTREN20FLFL = IF ( ISBLANK ( _gsTREN20FLFL ), ""—"", FORMAT ( _gsTREN20FLFL, ""#,0"" ) )
VAR _t_sTREN21FLFL = IF ( ISBLANK ( _sTREN21FLFL ), ""—"", FORMAT ( _sTREN21FLFL, ""0.0"" ) )
VAR _t_gsTREN21FLFL = IF ( ISBLANK ( _gsTREN21FLFL ), ""—"", FORMAT ( _gsTREN21FLFL, ""#,0"" ) )
VAR _t_sTREN22FLFL = IF ( ISBLANK ( _sTREN22FLFL ), ""—"", FORMAT ( _sTREN22FLFL, ""0.0"" ) )
VAR _t_gsTREN22FLFL = IF ( ISBLANK ( _gsTREN22FLFL ), ""—"", FORMAT ( _gsTREN22FLFL, ""#,0"" ) )
VAR _t_sTREN23FLFL = IF ( ISBLANK ( _sTREN23FLFL ), ""—"", FORMAT ( _sTREN23FLFL, ""0.0"" ) )
VAR _t_gsTREN23FLFL = IF ( ISBLANK ( _gsTREN23FLFL ), ""—"", FORMAT ( _gsTREN23FLFL, ""#,0"" ) )
VAR _t_sTREN15CLCL = IF ( ISBLANK ( _sTREN15CLCL ), ""—"", FORMAT ( _sTREN15CLCL, ""0.0"" ) )
VAR _t_gsTREN15CLCL = IF ( ISBLANK ( _gsTREN15CLCL ), ""—"", FORMAT ( _gsTREN15CLCL, ""#,0"" ) )
VAR _t_sTREN16CLCL = IF ( ISBLANK ( _sTREN16CLCL ), ""—"", FORMAT ( _sTREN16CLCL, ""0.0"" ) )
VAR _t_gsTREN16CLCL = IF ( ISBLANK ( _gsTREN16CLCL ), ""—"", FORMAT ( _gsTREN16CLCL, ""#,0"" ) )
VAR _t_sTREN17CLCL = IF ( ISBLANK ( _sTREN17CLCL ), ""—"", FORMAT ( _sTREN17CLCL, ""0.0"" ) )
VAR _t_gsTREN17CLCL = IF ( ISBLANK ( _gsTREN17CLCL ), ""—"", FORMAT ( _gsTREN17CLCL, ""#,0"" ) )
VAR _t_sTREN18CLCL = IF ( ISBLANK ( _sTREN18CLCL ), ""—"", FORMAT ( _sTREN18CLCL, ""0.0"" ) )
VAR _t_gsTREN18CLCL = IF ( ISBLANK ( _gsTREN18CLCL ), ""—"", FORMAT ( _gsTREN18CLCL, ""#,0"" ) )
VAR _t_sTREN19CLCL = IF ( ISBLANK ( _sTREN19CLCL ), ""—"", FORMAT ( _sTREN19CLCL, ""0.0"" ) )
VAR _t_gsTREN19CLCL = IF ( ISBLANK ( _gsTREN19CLCL ), ""—"", FORMAT ( _gsTREN19CLCL, ""#,0"" ) )
VAR _t_sTREN20CLCL = IF ( ISBLANK ( _sTREN20CLCL ), ""—"", FORMAT ( _sTREN20CLCL, ""0.0"" ) )
VAR _t_gsTREN20CLCL = IF ( ISBLANK ( _gsTREN20CLCL ), ""—"", FORMAT ( _gsTREN20CLCL, ""#,0"" ) )
VAR _t_sTREN21CLCL = IF ( ISBLANK ( _sTREN21CLCL ), ""—"", FORMAT ( _sTREN21CLCL, ""0.0"" ) )
VAR _t_gsTREN21CLCL = IF ( ISBLANK ( _gsTREN21CLCL ), ""—"", FORMAT ( _gsTREN21CLCL, ""#,0"" ) )
VAR _t_sTREN22CLCL = IF ( ISBLANK ( _sTREN22CLCL ), ""—"", FORMAT ( _sTREN22CLCL, ""0.0"" ) )
VAR _t_gsTREN22CLCL = IF ( ISBLANK ( _gsTREN22CLCL ), ""—"", FORMAT ( _gsTREN22CLCL, ""#,0"" ) )
VAR _t_sTREN23CLCL = IF ( ISBLANK ( _sTREN23CLCL ), ""—"", FORMAT ( _sTREN23CLCL, ""0.0"" ) )
VAR _t_gsTREN23CLCL = IF ( ISBLANK ( _gsTREN23CLCL ), ""—"", FORMAT ( _gsTREN23CLCL, ""#,0"" ) )
VAR _t_bod_rd = IF ( ISBLANK ( _bod_rd ), ""—"", FORMAT ( _bod_rd, ""#,0"" ) )
VAR _t_bod_ae = IF ( ISBLANK ( _bod_ae ), ""—"", FORMAT ( _bod_ae, ""#,0"" ) )
VAR _t_bRD = IF ( ISBLANK ( _bRD ), ""—"", FORMAT ( _bRD, ""#,0"" ) )
VAR _t_bAE = IF ( ISBLANK ( _bAE ), ""—"", FORMAT ( _bAE, ""#,0"" ) )
VAR _t_bRI = IF ( ISBLANK ( _bRI ), ""—"", FORMAT ( _bRI, ""#,0"" ) )
VAR _t_bCO = IF ( ISBLANK ( _bCO ), ""—"", FORMAT ( _bCO, ""#,0"" ) )
VAR _t_bFL = IF ( ISBLANK ( _bFL ), ""—"", FORMAT ( _bFL, ""#,0"" ) )
VAR _t_bCL = IF ( ISBLANK ( _bCL ), ""—"", FORMAT ( _bCL, ""#,0"" ) )
VAR _s0 =
    ""<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 1600 900' width='1600' height='900'><style>text{font-family:Segoe UI,Arial,sans-serif;fill:rgb(35,31,32)}.d{fill:rgb(109,110,113)}.s{font-size:11px}.m{font-size:13px}.b{font-weight:600}.l{font-size:16px;font-weight:600}.xl{font-size:24px;font-weight:700}.h{font-size:12px;font-weight:600;letter-spacing:1.5px;fill:rgb(109,110,113)}.eq{fill:rgb(236,237,238);stroke:rgb(88,89,91);stroke-width:1.5}.pn{fill:rgb(255,255,255);stroke:rgb(209,211,212);stroke-width:1}.po{stroke:rgb(170,105,40);stroke-width:6;fill:none}.pw{stroke:rgb(40,122,192);stroke-width:6;fill:none}.pr{stroke:rgb(222,52,52);stroke-width:6;fill:none}.pm{stroke:rgb(150,32,66);stroke-width:6;fill:none}.pk{stroke:rgb(10,10,12);stroke-width:5;fill:none}.pu{stroke:rgb(167,169,172);stroke-width:9;fill:none}.pg{stroke:rgb(140,150,160);stroke-width:6;fill:none}.hot{fill:transparent;cursor:pointer}.hl{stroke:rgb(204,0,0);stroke-width:4;stroke-dasharray:10 5;fill:rgba(204,0,0,.07)}.nh{stroke:none}.pq{stroke:rgb(88,89,91);stroke-width:1.5;fill:none;stroke-dasharray:3 3}.fl{stroke:rgb(255,255,255);stroke-opacity:.8;stroke-width:2;fill:none;stroke-dasharray:5 11;animation:f 1.1s linear infinite}@keyframes f{to{stroke-dashoffset:-16}}@keyframes k{50%{opacity:.2}}.fok{fill:rgb(46,133,64)}.fwarn{fill:rgb(242,169,0)}.falm{fill:rgb(204,0,0);animation:k 1s steps(1) infinite}.fnd{fill:rgb(167,169,172)}.sok{stroke:rgb(46,133,64)}.swarn{stroke:rgb(242,169,0)}.salm{stroke:rgb(204,0,0);animation:k 1s steps(1) infinite}.snd{stroke:rgb(167,169,172)}.tok{fill:rgb(30,120,60)}.twarn{fill:rgb(176,120,0)}.talm{fill:rgb(204,0,0)}.tnd{fill:rgb(109,110,113)}</style><defs><linearGradient id='go' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(150,96,42)'/><stop offset='.62' stop-color='rgb(96,60,28)'/><stop offset='.63' stop-color='rgb(36,92,150)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient><linearGradient id='gt' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(236,237,238)'/><stop offset='.22' stop-color='rgb(236,237,238)'/><stop offset='.23' stop-color='rgb(140,90,38)'/><stop offset='.84' stop-color='rgb(92,58,26)'/><stop offset='.85' stop-color='rgb(30,84,140)'/><stop offset='1' stop-color='rgb(22,62,110)'/></linearGradient><linearGradient id='gw' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(236,237,238)'/><stop offset='.2' stop-color='rgb(236,237,238)'/><stop offset='.21' stop-color='rgb(120,100,60)'/><stop offset='.3' stop-color='rgb(120,100,60)'/><stop offset='.31' stop-color='rgb(40,110,170)'/><stop offset='1' stop-color='rgb(22,66,118)'/></linearGradient><linearGradient id='gp' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='rgb(50,140,200)'/><stop offset='1' stop-color='rgb(24,74,126)'/></linearGradient></defs><rect width='1600' height='900' fill='rgb(246,246,246)'/><rect x='0' y='0' width='1600' height='88' fill='rgb(255,255,255)'/><rect x='0' y='86' width='1600' height='2' fill='rgb(204,0,0)'/><text x='24' y='36' class='l' style='font-size:20px;letter-spacing:.5px'>INVENTARIO DE QUÍMICA EN PISO</text><text x='24' y='62' class='m d'>Un tote por punto de inyección · nivel = días de stock (0–15 d)</text><rect x='24' y='106' width='10' height='10' fill='rgb(70,170,90)'/><text x='40' y='116' class='h'>ROMPEDOR DIRECTO EXP-EB-10079</text><rect x='40' y='130' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAFWKO1RD
    & ""' stroke-width='2.5'/><g transform='translate(44,183) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAFWKO1RD, ""0"" )
    & ""' fill='rgb(70,170,90)' fill-opacity='.85'/></g><line x1='55' y1='130' x2='55' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='70' y1='130' x2='70' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='85' y1='130' x2='85' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='40' y1='149' x2='100' y2='149' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='40' y1='168' x2='100' y2='168' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='62' y='124' width='16' height='6' fill='rgb(167,169,172)'/><rect x='42' y='186' width='8' height='5' fill='rgb(88,89,91)'/><rect x='90' y='186' width='8' height='5' fill='rgb(88,89,91)'/><text x='70' y='206' class='s b' text-anchor='middle' style='font-size:10px'>FWKO 1</text><text x='70' y='222' class='m b t""
    & _c_sENTRADAFWKO1RD
    & ""' text-anchor='middle'>""
    & _t_sENTRADAFWKO1RD
    & ""<tspan class='d'> d</tspan></text><text x='70' y='236' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAFWKO1RD
    & "" gal</text><rect x='144' y='130' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAFWKO2RD
    & ""' stroke-width='2.5'/><g transform='translate(148,183) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAFWKO2RD, ""0"" )
    & ""' fill='rgb(70,170,90)' fill-opacity='.85'/></g><line x1='159' y1='130' x2='159' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='174' y1='130' x2='174' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='189' y1='130' x2='189' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='144' y1='149' x2='204' y2='149' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='144' y1='168' x2='204' y2='168' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='166' y='124' width='16' height='6' fill='rgb(167,169,172)'/><rect x='146' y='186' width='8' height='5' fill='rgb(88,89,91)'/><rect x='194' y='186' width='8' height='5' fill='rgb(88,89,91)'/><text x='174' y='206' class='s b' text-anchor='middle' style='font-size:10px'>FWKO 2</text><text x='174' y='222' class='m b t""
    & _c_sENTRADAFWKO2RD
    & ""' text-anchor='middle'>""
    & _t_sENTRADAFWKO2RD
    & ""<tspan class='d'> d</tspan></text><text x='174' y='236' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAFWKO2RD
    & "" gal</text><rect x='248' y='130' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAFWKO3RD
    & ""' stroke-width='2.5'/><g transform='translate(252,183) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAFWKO3RD, ""0"" )
    & ""' fill='rgb(70,170,90)' fill-opacity='.85'/></g><line x1='263' y1='130' x2='263' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='278' y1='130' x2='278' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='293' y1='130' x2='293' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='248' y1='149' x2='308' y2='149' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='248' y1='168' x2='308' y2='168' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='270' y='124' width='16' height='6' fill='rgb(167,169,172)'/><rect x='250' y='186' width='8' height='5' fill='rgb(88,89,91)'/><rect x='298' y='186' width='8' height='5' fill='rgb(88,89,91)'/><text x='278' y='206' class='s b' text-anchor='middle' style='font-size:10px'>FWKO 3</text><text x='278' y='222' class='m b t""
    & _c_sENTRADAFWKO3RD
    & ""' text-anchor='middle'>""
    & _t_sENTRADAFWKO3RD
    & ""<tspan class='d'> d</tspan></text><text x='278' y='236' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAFWKO3RD
    & "" gal</text><rect x='352' y='130' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAFWKO4RD
    & ""' stroke-width='2.5'/><g transform='translate(356,183) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAFWKO4RD, ""0"" )
    & ""' fill='rgb(70,170,90)' fill-opacity='.85'/></g><line x1='367' y1='130' x2='367' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='382' y1='130' x2='382' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='397' y1='130' x2='397' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='352' y1='149' x2='412' y2='149' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='352' y1='168' x2='412' y2='168' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='374' y='124' width='16' height='6' fill='rgb(167,169,172)'/><rect x='354' y='186' width='8' height='5' fill='rgb(88,89,91)'/><rect x='402' y='186' width='8' height='5' fill='rgb(88,89,91)'/><text x='382' y='206' class='s b' text-anchor='middle' style='font-size:10px'>FWKO 4</text><text x='382' y='222' class='m b t""
    & _c_sENTRADAFWKO4RD
    & ""' text-anchor='middle'>""
    & _t_sENTRADAFWKO4RD
    & ""<tspan class='d'> d</tspan></text><text x='382' y='236' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAFWKO4RD
VAR _s1 =
    "" gal</text><rect x='456' y='130' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAFWKO5RD
    & ""' stroke-width='2.5'/><g transform='translate(460,183) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAFWKO5RD, ""0"" )
    & ""' fill='rgb(70,170,90)' fill-opacity='.85'/></g><line x1='471' y1='130' x2='471' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='486' y1='130' x2='486' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='501' y1='130' x2='501' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='456' y1='149' x2='516' y2='149' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='456' y1='168' x2='516' y2='168' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='478' y='124' width='16' height='6' fill='rgb(167,169,172)'/><rect x='458' y='186' width='8' height='5' fill='rgb(88,89,91)'/><rect x='506' y='186' width='8' height='5' fill='rgb(88,89,91)'/><text x='486' y='206' class='s b' text-anchor='middle' style='font-size:10px'>FWKO 5</text><text x='486' y='222' class='m b t""
    & _c_sENTRADAFWKO5RD
    & ""' text-anchor='middle'>""
    & _t_sENTRADAFWKO5RD
    & ""<tspan class='d'> d</tspan></text><text x='486' y='236' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAFWKO5RD
    & "" gal</text><rect x='560' y='130' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADATANQUEDECABEZA1RD
    & ""' stroke-width='2.5'/><g transform='translate(564,183) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADATANQUEDECABEZA1RD, ""0"" )
    & ""' fill='rgb(70,170,90)' fill-opacity='.85'/></g><line x1='575' y1='130' x2='575' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='590' y1='130' x2='590' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='605' y1='130' x2='605' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='560' y1='149' x2='620' y2='149' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='560' y1='168' x2='620' y2='168' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='582' y='124' width='16' height='6' fill='rgb(167,169,172)'/><rect x='562' y='186' width='8' height='5' fill='rgb(88,89,91)'/><rect x='610' y='186' width='8' height='5' fill='rgb(88,89,91)'/><text x='590' y='206' class='s b' text-anchor='middle' style='font-size:10px'>TK CAB 1</text><text x='590' y='222' class='m b t""
    & _c_sENTRADATANQUEDECABEZA1RD
    & ""' text-anchor='middle'>""
    & _t_sENTRADATANQUEDECABEZA1RD
    & ""<tspan class='d'> d</tspan></text><text x='590' y='236' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADATANQUEDECABEZA1RD
    & "" gal</text><rect x='664' y='130' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADATANQUEDECABEZA2RD
    & ""' stroke-width='2.5'/><g transform='translate(668,183) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADATANQUEDECABEZA2RD, ""0"" )
    & ""' fill='rgb(70,170,90)' fill-opacity='.85'/></g><line x1='679' y1='130' x2='679' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='694' y1='130' x2='694' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='709' y1='130' x2='709' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='664' y1='149' x2='724' y2='149' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='664' y1='168' x2='724' y2='168' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='686' y='124' width='16' height='6' fill='rgb(167,169,172)'/><rect x='666' y='186' width='8' height='5' fill='rgb(88,89,91)'/><rect x='714' y='186' width='8' height='5' fill='rgb(88,89,91)'/><text x='694' y='206' class='s b' text-anchor='middle' style='font-size:10px'>TK CAB 2</text><text x='694' y='222' class='m b t""
    & _c_sENTRADATANQUEDECABEZA2RD
    & ""' text-anchor='middle'>""
    & _t_sENTRADATANQUEDECABEZA2RD
    & ""<tspan class='d'> d</tspan></text><text x='694' y='236' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADATANQUEDECABEZA2RD
    & "" gal</text><rect x='768' y='130' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADATRATADORESRD
    & ""' stroke-width='2.5'/><g transform='translate(772,183) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADATRATADORESRD, ""0"" )
    & ""' fill='rgb(70,170,90)' fill-opacity='.85'/></g><line x1='783' y1='130' x2='783' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='798' y1='130' x2='798' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='813' y1='130' x2='813' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='768' y1='149' x2='828' y2='149' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='768' y1='168' x2='828' y2='168' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='790' y='124' width='16' height='6' fill='rgb(167,169,172)'/><rect x='770' y='186' width='8' height='5' fill='rgb(88,89,91)'/><rect x='818' y='186' width='8' height='5' fill='rgb(88,89,91)'/><text x='798' y='206' class='s b' text-anchor='middle' style='font-size:10px'>TRATAD.</text><text x='798' y='222' class='m b t""
    & _c_sENTRADATRATADORESRD
    & ""' text-anchor='middle'>""
    & _t_sENTRADATRATADORESRD
    & ""<tspan class='d'> d</tspan></text><text x='798' y='236' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADATRATADORESRD
VAR _s2 =
    "" gal</text><rect x='872' y='130' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sRECUPERACIONSKIMTANKRD
    & ""' stroke-width='2.5'/><g transform='translate(876,183) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsRECUPERACIONSKIMTANKRD, ""0"" )
    & ""' fill='rgb(70,170,90)' fill-opacity='.85'/></g><line x1='887' y1='130' x2='887' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='902' y1='130' x2='902' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='917' y1='130' x2='917' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='872' y1='149' x2='932' y2='149' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='872' y1='168' x2='932' y2='168' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='894' y='124' width='16' height='6' fill='rgb(167,169,172)'/><rect x='874' y='186' width='8' height='5' fill='rgb(88,89,91)'/><rect x='922' y='186' width='8' height='5' fill='rgb(88,89,91)'/><text x='902' y='206' class='s b' text-anchor='middle' style='font-size:10px'>SKIM</text><text x='902' y='222' class='m b t""
    & _c_sRECUPERACIONSKIMTANKRD
    & ""' text-anchor='middle'>""
    & _t_sRECUPERACIONSKIMTANKRD
    & ""<tspan class='d'> d</tspan></text><text x='902' y='236' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsRECUPERACIONSKIMTANKRD
    & "" gal</text><rect x='976' y='130' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAALMACENAMIENTORD
    & ""' stroke-width='2.5'/><g transform='translate(980,183) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAALMACENAMIENTORD, ""0"" )
    & ""' fill='rgb(70,170,90)' fill-opacity='.85'/></g><line x1='991' y1='130' x2='991' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1006' y1='130' x2='1006' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1021' y1='130' x2='1021' y2='186' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='976' y1='149' x2='1036' y2='149' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='976' y1='168' x2='1036' y2='168' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='998' y='124' width='16' height='6' fill='rgb(167,169,172)'/><rect x='978' y='186' width='8' height='5' fill='rgb(88,89,91)'/><rect x='1026' y='186' width='8' height='5' fill='rgb(88,89,91)'/><text x='1006' y='206' class='s b' text-anchor='middle' style='font-size:10px'>ALMAC.</text><text x='1006' y='222' class='m b t""
    & _c_sENTRADAALMACENAMIENTORD
    & ""' text-anchor='middle'>""
    & _t_sENTRADAALMACENAMIENTORD
    & ""<tspan class='d'> d</tspan></text><text x='1006' y='236' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAALMACENAMIENTORD
    & "" gal</text><rect x='24' y='260' width='10' height='10' fill='rgb(60,180,170)'/><text x='40' y='270' class='h'>ANTIESPUMANTE MC MX 7-4533</text><rect x='544' y='260' width='10' height='10' fill='rgb(150,95,225)'/><text x='560' y='270' class='h'>ROMPEDOR INVERSO MC MX 7-6148</text><rect x='40' y='288' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAFWKO1AEAE
    & ""' stroke-width='2.5'/><g transform='translate(44,341) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAFWKO1AEAE, ""0"" )
    & ""' fill='rgb(60,180,170)' fill-opacity='.85'/></g><line x1='55' y1='288' x2='55' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='70' y1='288' x2='70' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='85' y1='288' x2='85' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='40' y1='307' x2='100' y2='307' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='40' y1='326' x2='100' y2='326' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='62' y='282' width='16' height='6' fill='rgb(167,169,172)'/><rect x='42' y='344' width='8' height='5' fill='rgb(88,89,91)'/><rect x='90' y='344' width='8' height='5' fill='rgb(88,89,91)'/><text x='70' y='364' class='s b' text-anchor='middle' style='font-size:10px'>FWKO 1</text><text x='70' y='380' class='m b t""
    & _c_sENTRADAFWKO1AEAE
    & ""' text-anchor='middle'>""
    & _t_sENTRADAFWKO1AEAE
    & ""<tspan class='d'> d</tspan></text><text x='70' y='394' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAFWKO1AEAE
    & "" gal</text><rect x='144' y='288' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAFWKO2AEAE
    & ""' stroke-width='2.5'/><g transform='translate(148,341) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAFWKO2AEAE, ""0"" )
    & ""' fill='rgb(60,180,170)' fill-opacity='.85'/></g><line x1='159' y1='288' x2='159' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='174' y1='288' x2='174' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='189' y1='288' x2='189' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='144' y1='307' x2='204' y2='307' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='144' y1='326' x2='204' y2='326' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='166' y='282' width='16' height='6' fill='rgb(167,169,172)'/><rect x='146' y='344' width='8' height='5' fill='rgb(88,89,91)'/><rect x='194' y='344' width='8' height='5' fill='rgb(88,89,91)'/><text x='174' y='364' class='s b' text-anchor='middle' style='font-size:10px'>FWKO 2</text><text x='174' y='380' class='m b t""
    & _c_sENTRADAFWKO2AEAE
    & ""' text-anchor='middle'>""
    & _t_sENTRADAFWKO2AEAE
    & ""<tspan class='d'> d</tspan></text><text x='174' y='394' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAFWKO2AEAE
VAR _s3 =
    "" gal</text><rect x='248' y='288' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAFWKO3AEAE
    & ""' stroke-width='2.5'/><g transform='translate(252,341) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAFWKO3AEAE, ""0"" )
    & ""' fill='rgb(60,180,170)' fill-opacity='.85'/></g><line x1='263' y1='288' x2='263' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='278' y1='288' x2='278' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='293' y1='288' x2='293' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='248' y1='307' x2='308' y2='307' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='248' y1='326' x2='308' y2='326' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='270' y='282' width='16' height='6' fill='rgb(167,169,172)'/><rect x='250' y='344' width='8' height='5' fill='rgb(88,89,91)'/><rect x='298' y='344' width='8' height='5' fill='rgb(88,89,91)'/><text x='278' y='364' class='s b' text-anchor='middle' style='font-size:10px'>FWKO 3</text><text x='278' y='380' class='m b t""
    & _c_sENTRADAFWKO3AEAE
    & ""' text-anchor='middle'>""
    & _t_sENTRADAFWKO3AEAE
    & ""<tspan class='d'> d</tspan></text><text x='278' y='394' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAFWKO3AEAE
    & "" gal</text><rect x='352' y='288' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAFWKO4AEAE
    & ""' stroke-width='2.5'/><g transform='translate(356,341) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAFWKO4AEAE, ""0"" )
    & ""' fill='rgb(60,180,170)' fill-opacity='.85'/></g><line x1='367' y1='288' x2='367' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='382' y1='288' x2='382' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='397' y1='288' x2='397' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='352' y1='307' x2='412' y2='307' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='352' y1='326' x2='412' y2='326' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='374' y='282' width='16' height='6' fill='rgb(167,169,172)'/><rect x='354' y='344' width='8' height='5' fill='rgb(88,89,91)'/><rect x='402' y='344' width='8' height='5' fill='rgb(88,89,91)'/><text x='382' y='364' class='s b' text-anchor='middle' style='font-size:10px'>FWKO 4</text><text x='382' y='380' class='m b t""
    & _c_sENTRADAFWKO4AEAE
    & ""' text-anchor='middle'>""
    & _t_sENTRADAFWKO4AEAE
    & ""<tspan class='d'> d</tspan></text><text x='382' y='394' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAFWKO4AEAE
    & "" gal</text><rect x='456' y='288' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAFWKO5AEAE
    & ""' stroke-width='2.5'/><g transform='translate(460,341) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAFWKO5AEAE, ""0"" )
    & ""' fill='rgb(60,180,170)' fill-opacity='.85'/></g><line x1='471' y1='288' x2='471' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='486' y1='288' x2='486' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='501' y1='288' x2='501' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='456' y1='307' x2='516' y2='307' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='456' y1='326' x2='516' y2='326' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='478' y='282' width='16' height='6' fill='rgb(167,169,172)'/><rect x='458' y='344' width='8' height='5' fill='rgb(88,89,91)'/><rect x='506' y='344' width='8' height='5' fill='rgb(88,89,91)'/><text x='486' y='364' class='s b' text-anchor='middle' style='font-size:10px'>FWKO 5</text><text x='486' y='380' class='m b t""
    & _c_sENTRADAFWKO5AEAE
    & ""' text-anchor='middle'>""
    & _t_sENTRADAFWKO5AEAE
    & ""<tspan class='d'> d</tspan></text><text x='486' y='394' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAFWKO5AEAE
    & "" gal</text><rect x='560' y='288' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAFWKO1RIRI
    & ""' stroke-width='2.5'/><g transform='translate(564,341) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAFWKO1RIRI, ""0"" )
    & ""' fill='rgb(150,95,225)' fill-opacity='.85'/></g><line x1='575' y1='288' x2='575' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='590' y1='288' x2='590' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='605' y1='288' x2='605' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='560' y1='307' x2='620' y2='307' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='560' y1='326' x2='620' y2='326' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='582' y='282' width='16' height='6' fill='rgb(167,169,172)'/><rect x='562' y='344' width='8' height='5' fill='rgb(88,89,91)'/><rect x='610' y='344' width='8' height='5' fill='rgb(88,89,91)'/><text x='590' y='364' class='s b' text-anchor='middle' style='font-size:10px'>ENT FWKO 1</text><text x='590' y='380' class='m b t""
    & _c_sENTRADAFWKO1RIRI
    & ""' text-anchor='middle'>""
    & _t_sENTRADAFWKO1RIRI
    & ""<tspan class='d'> d</tspan></text><text x='590' y='394' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAFWKO1RIRI
VAR _s4 =
    "" gal</text><rect x='1080' y='288' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sSALIDAFWKO1RIRI
    & ""' stroke-width='2.5'/><g transform='translate(1084,341) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsSALIDAFWKO1RIRI, ""0"" )
    & ""' fill='rgb(150,95,225)' fill-opacity='.85'/></g><line x1='1095' y1='288' x2='1095' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1110' y1='288' x2='1110' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1125' y1='288' x2='1125' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1080' y1='307' x2='1140' y2='307' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1080' y1='326' x2='1140' y2='326' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='1102' y='282' width='16' height='6' fill='rgb(167,169,172)'/><rect x='1082' y='344' width='8' height='5' fill='rgb(88,89,91)'/><rect x='1130' y='344' width='8' height='5' fill='rgb(88,89,91)'/><text x='1110' y='364' class='s b' text-anchor='middle' style='font-size:10px'>SAL FWKO 1</text><text x='1110' y='380' class='m b t""
    & _c_sSALIDAFWKO1RIRI
    & ""' text-anchor='middle'>""
    & _t_sSALIDAFWKO1RIRI
    & ""<tspan class='d'> d</tspan></text><text x='1110' y='394' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsSALIDAFWKO1RIRI
    & "" gal</text><rect x='664' y='288' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAFWKO2RIRI
    & ""' stroke-width='2.5'/><g transform='translate(668,341) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAFWKO2RIRI, ""0"" )
    & ""' fill='rgb(150,95,225)' fill-opacity='.85'/></g><line x1='679' y1='288' x2='679' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='694' y1='288' x2='694' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='709' y1='288' x2='709' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='664' y1='307' x2='724' y2='307' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='664' y1='326' x2='724' y2='326' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='686' y='282' width='16' height='6' fill='rgb(167,169,172)'/><rect x='666' y='344' width='8' height='5' fill='rgb(88,89,91)'/><rect x='714' y='344' width='8' height='5' fill='rgb(88,89,91)'/><text x='694' y='364' class='s b' text-anchor='middle' style='font-size:10px'>ENT FWKO 2</text><text x='694' y='380' class='m b t""
    & _c_sENTRADAFWKO2RIRI
    & ""' text-anchor='middle'>""
    & _t_sENTRADAFWKO2RIRI
    & ""<tspan class='d'> d</tspan></text><text x='694' y='394' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAFWKO2RIRI
    & "" gal</text><rect x='1184' y='288' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sSALIDAFWKO2RIRI
    & ""' stroke-width='2.5'/><g transform='translate(1188,341) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsSALIDAFWKO2RIRI, ""0"" )
    & ""' fill='rgb(150,95,225)' fill-opacity='.85'/></g><line x1='1199' y1='288' x2='1199' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1214' y1='288' x2='1214' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1229' y1='288' x2='1229' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1184' y1='307' x2='1244' y2='307' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1184' y1='326' x2='1244' y2='326' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='1206' y='282' width='16' height='6' fill='rgb(167,169,172)'/><rect x='1186' y='344' width='8' height='5' fill='rgb(88,89,91)'/><rect x='1234' y='344' width='8' height='5' fill='rgb(88,89,91)'/><text x='1214' y='364' class='s b' text-anchor='middle' style='font-size:10px'>SAL FWKO 2</text><text x='1214' y='380' class='m b t""
    & _c_sSALIDAFWKO2RIRI
    & ""' text-anchor='middle'>""
    & _t_sSALIDAFWKO2RIRI
    & ""<tspan class='d'> d</tspan></text><text x='1214' y='394' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsSALIDAFWKO2RIRI
    & "" gal</text><rect x='768' y='288' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAFWKO3RIRI
    & ""' stroke-width='2.5'/><g transform='translate(772,341) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAFWKO3RIRI, ""0"" )
    & ""' fill='rgb(150,95,225)' fill-opacity='.85'/></g><line x1='783' y1='288' x2='783' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='798' y1='288' x2='798' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='813' y1='288' x2='813' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='768' y1='307' x2='828' y2='307' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='768' y1='326' x2='828' y2='326' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='790' y='282' width='16' height='6' fill='rgb(167,169,172)'/><rect x='770' y='344' width='8' height='5' fill='rgb(88,89,91)'/><rect x='818' y='344' width='8' height='5' fill='rgb(88,89,91)'/><text x='798' y='364' class='s b' text-anchor='middle' style='font-size:10px'>ENT FWKO 3</text><text x='798' y='380' class='m b t""
    & _c_sENTRADAFWKO3RIRI
    & ""' text-anchor='middle'>""
    & _t_sENTRADAFWKO3RIRI
    & ""<tspan class='d'> d</tspan></text><text x='798' y='394' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAFWKO3RIRI
VAR _s5 =
    "" gal</text><rect x='1288' y='288' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sSALIDAFWKO3RIRI
    & ""' stroke-width='2.5'/><g transform='translate(1292,341) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsSALIDAFWKO3RIRI, ""0"" )
    & ""' fill='rgb(150,95,225)' fill-opacity='.85'/></g><line x1='1303' y1='288' x2='1303' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1318' y1='288' x2='1318' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1333' y1='288' x2='1333' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1288' y1='307' x2='1348' y2='307' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1288' y1='326' x2='1348' y2='326' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='1310' y='282' width='16' height='6' fill='rgb(167,169,172)'/><rect x='1290' y='344' width='8' height='5' fill='rgb(88,89,91)'/><rect x='1338' y='344' width='8' height='5' fill='rgb(88,89,91)'/><text x='1318' y='364' class='s b' text-anchor='middle' style='font-size:10px'>SAL FWKO 3</text><text x='1318' y='380' class='m b t""
    & _c_sSALIDAFWKO3RIRI
    & ""' text-anchor='middle'>""
    & _t_sSALIDAFWKO3RIRI
    & ""<tspan class='d'> d</tspan></text><text x='1318' y='394' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsSALIDAFWKO3RIRI
    & "" gal</text><rect x='872' y='288' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAFWKO4RIRI
    & ""' stroke-width='2.5'/><g transform='translate(876,341) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAFWKO4RIRI, ""0"" )
    & ""' fill='rgb(150,95,225)' fill-opacity='.85'/></g><line x1='887' y1='288' x2='887' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='902' y1='288' x2='902' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='917' y1='288' x2='917' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='872' y1='307' x2='932' y2='307' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='872' y1='326' x2='932' y2='326' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='894' y='282' width='16' height='6' fill='rgb(167,169,172)'/><rect x='874' y='344' width='8' height='5' fill='rgb(88,89,91)'/><rect x='922' y='344' width='8' height='5' fill='rgb(88,89,91)'/><text x='902' y='364' class='s b' text-anchor='middle' style='font-size:10px'>ENT FWKO 4</text><text x='902' y='380' class='m b t""
    & _c_sENTRADAFWKO4RIRI
    & ""' text-anchor='middle'>""
    & _t_sENTRADAFWKO4RIRI
    & ""<tspan class='d'> d</tspan></text><text x='902' y='394' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAFWKO4RIRI
    & "" gal</text><rect x='1392' y='288' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sSALIDAFWKO4RIRI
    & ""' stroke-width='2.5'/><g transform='translate(1396,341) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsSALIDAFWKO4RIRI, ""0"" )
    & ""' fill='rgb(150,95,225)' fill-opacity='.85'/></g><line x1='1407' y1='288' x2='1407' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1422' y1='288' x2='1422' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1437' y1='288' x2='1437' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1392' y1='307' x2='1452' y2='307' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1392' y1='326' x2='1452' y2='326' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='1414' y='282' width='16' height='6' fill='rgb(167,169,172)'/><rect x='1394' y='344' width='8' height='5' fill='rgb(88,89,91)'/><rect x='1442' y='344' width='8' height='5' fill='rgb(88,89,91)'/><text x='1422' y='364' class='s b' text-anchor='middle' style='font-size:10px'>SAL FWKO 4</text><text x='1422' y='380' class='m b t""
    & _c_sSALIDAFWKO4RIRI
    & ""' text-anchor='middle'>""
    & _t_sSALIDAFWKO4RIRI
    & ""<tspan class='d'> d</tspan></text><text x='1422' y='394' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsSALIDAFWKO4RIRI
    & "" gal</text><rect x='976' y='288' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sENTRADAFWKO5RIRI
    & ""' stroke-width='2.5'/><g transform='translate(980,341) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsENTRADAFWKO5RIRI, ""0"" )
    & ""' fill='rgb(150,95,225)' fill-opacity='.85'/></g><line x1='991' y1='288' x2='991' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1006' y1='288' x2='1006' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1021' y1='288' x2='1021' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='976' y1='307' x2='1036' y2='307' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='976' y1='326' x2='1036' y2='326' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='998' y='282' width='16' height='6' fill='rgb(167,169,172)'/><rect x='978' y='344' width='8' height='5' fill='rgb(88,89,91)'/><rect x='1026' y='344' width='8' height='5' fill='rgb(88,89,91)'/><text x='1006' y='364' class='s b' text-anchor='middle' style='font-size:10px'>ENT FWKO 5</text><text x='1006' y='380' class='m b t""
    & _c_sENTRADAFWKO5RIRI
    & ""' text-anchor='middle'>""
    & _t_sENTRADAFWKO5RIRI
    & ""<tspan class='d'> d</tspan></text><text x='1006' y='394' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsENTRADAFWKO5RIRI
VAR _s6 =
    "" gal</text><rect x='1496' y='288' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sSALIDAFWKO5RIRI
    & ""' stroke-width='2.5'/><g transform='translate(1500,341) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsSALIDAFWKO5RIRI, ""0"" )
    & ""' fill='rgb(150,95,225)' fill-opacity='.85'/></g><line x1='1511' y1='288' x2='1511' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1526' y1='288' x2='1526' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1541' y1='288' x2='1541' y2='344' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1496' y1='307' x2='1556' y2='307' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='1496' y1='326' x2='1556' y2='326' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='1518' y='282' width='16' height='6' fill='rgb(167,169,172)'/><rect x='1498' y='344' width='8' height='5' fill='rgb(88,89,91)'/><rect x='1546' y='344' width='8' height='5' fill='rgb(88,89,91)'/><text x='1526' y='364' class='s b' text-anchor='middle' style='font-size:10px'>SAL FWKO 5</text><text x='1526' y='380' class='m b t""
    & _c_sSALIDAFWKO5RIRI
    & ""' text-anchor='middle'>""
    & _t_sSALIDAFWKO5RIRI
    & ""<tspan class='d'> d</tspan></text><text x='1526' y='394' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsSALIDAFWKO5RIRI
    & "" gal</text><rect x='24' y='418' width='10' height='10' fill='rgb(230,130,50)'/><text x='40' y='428' class='h'>COAGULANTE MC MX 7-4295</text><rect x='40' y='442' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN15COCO
    & ""' stroke-width='2.5'/><g transform='translate(44,495) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN15COCO, ""0"" )
    & ""' fill='rgb(230,130,50)' fill-opacity='.85'/></g><line x1='55' y1='442' x2='55' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='70' y1='442' x2='70' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='85' y1='442' x2='85' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='40' y1='461' x2='100' y2='461' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='40' y1='480' x2='100' y2='480' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='62' y='436' width='16' height='6' fill='rgb(167,169,172)'/><rect x='42' y='498' width='8' height='5' fill='rgb(88,89,91)'/><rect x='90' y='498' width='8' height='5' fill='rgb(88,89,91)'/><text x='70' y='518' class='s b' text-anchor='middle' style='font-size:10px'>TREN 15</text><text x='70' y='534' class='m b t""
    & _c_sTREN15COCO
    & ""' text-anchor='middle'>""
    & _t_sTREN15COCO
    & ""<tspan class='d'> d</tspan></text><text x='70' y='548' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN15COCO
    & "" gal</text><rect x='144' y='442' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN16COCO
    & ""' stroke-width='2.5'/><g transform='translate(148,495) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN16COCO, ""0"" )
    & ""' fill='rgb(230,130,50)' fill-opacity='.85'/></g><line x1='159' y1='442' x2='159' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='174' y1='442' x2='174' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='189' y1='442' x2='189' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='144' y1='461' x2='204' y2='461' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='144' y1='480' x2='204' y2='480' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='166' y='436' width='16' height='6' fill='rgb(167,169,172)'/><rect x='146' y='498' width='8' height='5' fill='rgb(88,89,91)'/><rect x='194' y='498' width='8' height='5' fill='rgb(88,89,91)'/><text x='174' y='518' class='s b' text-anchor='middle' style='font-size:10px'>TREN 16</text><text x='174' y='534' class='m b t""
    & _c_sTREN16COCO
    & ""' text-anchor='middle'>""
    & _t_sTREN16COCO
    & ""<tspan class='d'> d</tspan></text><text x='174' y='548' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN16COCO
    & "" gal</text><rect x='248' y='442' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN17COCO
    & ""' stroke-width='2.5'/><g transform='translate(252,495) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN17COCO, ""0"" )
    & ""' fill='rgb(230,130,50)' fill-opacity='.85'/></g><line x1='263' y1='442' x2='263' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='278' y1='442' x2='278' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='293' y1='442' x2='293' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='248' y1='461' x2='308' y2='461' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='248' y1='480' x2='308' y2='480' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='270' y='436' width='16' height='6' fill='rgb(167,169,172)'/><rect x='250' y='498' width='8' height='5' fill='rgb(88,89,91)'/><rect x='298' y='498' width='8' height='5' fill='rgb(88,89,91)'/><text x='278' y='518' class='s b' text-anchor='middle' style='font-size:10px'>TREN 17</text><text x='278' y='534' class='m b t""
    & _c_sTREN17COCO
    & ""' text-anchor='middle'>""
    & _t_sTREN17COCO
    & ""<tspan class='d'> d</tspan></text><text x='278' y='548' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN17COCO
VAR _s7 =
    "" gal</text><rect x='352' y='442' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN18COCO
    & ""' stroke-width='2.5'/><g transform='translate(356,495) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN18COCO, ""0"" )
    & ""' fill='rgb(230,130,50)' fill-opacity='.85'/></g><line x1='367' y1='442' x2='367' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='382' y1='442' x2='382' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='397' y1='442' x2='397' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='352' y1='461' x2='412' y2='461' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='352' y1='480' x2='412' y2='480' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='374' y='436' width='16' height='6' fill='rgb(167,169,172)'/><rect x='354' y='498' width='8' height='5' fill='rgb(88,89,91)'/><rect x='402' y='498' width='8' height='5' fill='rgb(88,89,91)'/><text x='382' y='518' class='s b' text-anchor='middle' style='font-size:10px'>TREN 18</text><text x='382' y='534' class='m b t""
    & _c_sTREN18COCO
    & ""' text-anchor='middle'>""
    & _t_sTREN18COCO
    & ""<tspan class='d'> d</tspan></text><text x='382' y='548' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN18COCO
    & "" gal</text><rect x='456' y='442' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN19COCO
    & ""' stroke-width='2.5'/><g transform='translate(460,495) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN19COCO, ""0"" )
    & ""' fill='rgb(230,130,50)' fill-opacity='.85'/></g><line x1='471' y1='442' x2='471' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='486' y1='442' x2='486' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='501' y1='442' x2='501' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='456' y1='461' x2='516' y2='461' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='456' y1='480' x2='516' y2='480' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='478' y='436' width='16' height='6' fill='rgb(167,169,172)'/><rect x='458' y='498' width='8' height='5' fill='rgb(88,89,91)'/><rect x='506' y='498' width='8' height='5' fill='rgb(88,89,91)'/><text x='486' y='518' class='s b' text-anchor='middle' style='font-size:10px'>TREN 19</text><text x='486' y='534' class='m b t""
    & _c_sTREN19COCO
    & ""' text-anchor='middle'>""
    & _t_sTREN19COCO
    & ""<tspan class='d'> d</tspan></text><text x='486' y='548' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN19COCO
    & "" gal</text><rect x='560' y='442' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN20COCO
    & ""' stroke-width='2.5'/><g transform='translate(564,495) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN20COCO, ""0"" )
    & ""' fill='rgb(230,130,50)' fill-opacity='.85'/></g><line x1='575' y1='442' x2='575' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='590' y1='442' x2='590' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='605' y1='442' x2='605' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='560' y1='461' x2='620' y2='461' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='560' y1='480' x2='620' y2='480' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='582' y='436' width='16' height='6' fill='rgb(167,169,172)'/><rect x='562' y='498' width='8' height='5' fill='rgb(88,89,91)'/><rect x='610' y='498' width='8' height='5' fill='rgb(88,89,91)'/><text x='590' y='518' class='s b' text-anchor='middle' style='font-size:10px'>TREN 20</text><text x='590' y='534' class='m b t""
    & _c_sTREN20COCO
    & ""' text-anchor='middle'>""
    & _t_sTREN20COCO
    & ""<tspan class='d'> d</tspan></text><text x='590' y='548' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN20COCO
    & "" gal</text><rect x='664' y='442' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN21COCO
    & ""' stroke-width='2.5'/><g transform='translate(668,495) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN21COCO, ""0"" )
    & ""' fill='rgb(230,130,50)' fill-opacity='.85'/></g><line x1='679' y1='442' x2='679' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='694' y1='442' x2='694' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='709' y1='442' x2='709' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='664' y1='461' x2='724' y2='461' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='664' y1='480' x2='724' y2='480' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='686' y='436' width='16' height='6' fill='rgb(167,169,172)'/><rect x='666' y='498' width='8' height='5' fill='rgb(88,89,91)'/><rect x='714' y='498' width='8' height='5' fill='rgb(88,89,91)'/><text x='694' y='518' class='s b' text-anchor='middle' style='font-size:10px'>TREN 21</text><text x='694' y='534' class='m b t""
    & _c_sTREN21COCO
    & ""' text-anchor='middle'>""
    & _t_sTREN21COCO
    & ""<tspan class='d'> d</tspan></text><text x='694' y='548' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN21COCO
VAR _s8 =
    "" gal</text><rect x='768' y='442' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN22COCO
    & ""' stroke-width='2.5'/><g transform='translate(772,495) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN22COCO, ""0"" )
    & ""' fill='rgb(230,130,50)' fill-opacity='.85'/></g><line x1='783' y1='442' x2='783' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='798' y1='442' x2='798' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='813' y1='442' x2='813' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='768' y1='461' x2='828' y2='461' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='768' y1='480' x2='828' y2='480' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='790' y='436' width='16' height='6' fill='rgb(167,169,172)'/><rect x='770' y='498' width='8' height='5' fill='rgb(88,89,91)'/><rect x='818' y='498' width='8' height='5' fill='rgb(88,89,91)'/><text x='798' y='518' class='s b' text-anchor='middle' style='font-size:10px'>TREN 22</text><text x='798' y='534' class='m b t""
    & _c_sTREN22COCO
    & ""' text-anchor='middle'>""
    & _t_sTREN22COCO
    & ""<tspan class='d'> d</tspan></text><text x='798' y='548' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN22COCO
    & "" gal</text><rect x='872' y='442' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN23COCO
    & ""' stroke-width='2.5'/><g transform='translate(876,495) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN23COCO, ""0"" )
    & ""' fill='rgb(230,130,50)' fill-opacity='.85'/></g><line x1='887' y1='442' x2='887' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='902' y1='442' x2='902' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='917' y1='442' x2='917' y2='498' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='872' y1='461' x2='932' y2='461' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='872' y1='480' x2='932' y2='480' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='894' y='436' width='16' height='6' fill='rgb(167,169,172)'/><rect x='874' y='498' width='8' height='5' fill='rgb(88,89,91)'/><rect x='922' y='498' width='8' height='5' fill='rgb(88,89,91)'/><text x='902' y='518' class='s b' text-anchor='middle' style='font-size:10px'>TREN 23</text><text x='902' y='534' class='m b t""
    & _c_sTREN23COCO
    & ""' text-anchor='middle'>""
    & _t_sTREN23COCO
    & ""<tspan class='d'> d</tspan></text><text x='902' y='548' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN23COCO
    & "" gal</text><rect x='24' y='564' width='10' height='10' fill='rgb(225,195,60)'/><text x='40' y='574' class='h'>FLOCULANTE MC MX 7-4240</text><rect x='40' y='588' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN15FLFL
    & ""' stroke-width='2.5'/><g transform='translate(44,641) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN15FLFL, ""0"" )
    & ""' fill='rgb(225,195,60)' fill-opacity='.85'/></g><line x1='55' y1='588' x2='55' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='70' y1='588' x2='70' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='85' y1='588' x2='85' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='40' y1='607' x2='100' y2='607' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='40' y1='626' x2='100' y2='626' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='62' y='582' width='16' height='6' fill='rgb(167,169,172)'/><rect x='42' y='644' width='8' height='5' fill='rgb(88,89,91)'/><rect x='90' y='644' width='8' height='5' fill='rgb(88,89,91)'/><text x='70' y='664' class='s b' text-anchor='middle' style='font-size:10px'>TREN 15</text><text x='70' y='680' class='m b t""
    & _c_sTREN15FLFL
    & ""' text-anchor='middle'>""
    & _t_sTREN15FLFL
    & ""<tspan class='d'> d</tspan></text><text x='70' y='694' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN15FLFL
    & "" gal</text><rect x='144' y='588' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN16FLFL
    & ""' stroke-width='2.5'/><g transform='translate(148,641) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN16FLFL, ""0"" )
    & ""' fill='rgb(225,195,60)' fill-opacity='.85'/></g><line x1='159' y1='588' x2='159' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='174' y1='588' x2='174' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='189' y1='588' x2='189' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='144' y1='607' x2='204' y2='607' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='144' y1='626' x2='204' y2='626' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='166' y='582' width='16' height='6' fill='rgb(167,169,172)'/><rect x='146' y='644' width='8' height='5' fill='rgb(88,89,91)'/><rect x='194' y='644' width='8' height='5' fill='rgb(88,89,91)'/><text x='174' y='664' class='s b' text-anchor='middle' style='font-size:10px'>TREN 16</text><text x='174' y='680' class='m b t""
    & _c_sTREN16FLFL
    & ""' text-anchor='middle'>""
    & _t_sTREN16FLFL
    & ""<tspan class='d'> d</tspan></text><text x='174' y='694' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN16FLFL
VAR _s9 =
    "" gal</text><rect x='248' y='588' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN17FLFL
    & ""' stroke-width='2.5'/><g transform='translate(252,641) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN17FLFL, ""0"" )
    & ""' fill='rgb(225,195,60)' fill-opacity='.85'/></g><line x1='263' y1='588' x2='263' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='278' y1='588' x2='278' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='293' y1='588' x2='293' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='248' y1='607' x2='308' y2='607' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='248' y1='626' x2='308' y2='626' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='270' y='582' width='16' height='6' fill='rgb(167,169,172)'/><rect x='250' y='644' width='8' height='5' fill='rgb(88,89,91)'/><rect x='298' y='644' width='8' height='5' fill='rgb(88,89,91)'/><text x='278' y='664' class='s b' text-anchor='middle' style='font-size:10px'>TREN 17</text><text x='278' y='680' class='m b t""
    & _c_sTREN17FLFL
    & ""' text-anchor='middle'>""
    & _t_sTREN17FLFL
    & ""<tspan class='d'> d</tspan></text><text x='278' y='694' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN17FLFL
    & "" gal</text><rect x='352' y='588' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN18FLFL
    & ""' stroke-width='2.5'/><g transform='translate(356,641) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN18FLFL, ""0"" )
    & ""' fill='rgb(225,195,60)' fill-opacity='.85'/></g><line x1='367' y1='588' x2='367' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='382' y1='588' x2='382' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='397' y1='588' x2='397' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='352' y1='607' x2='412' y2='607' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='352' y1='626' x2='412' y2='626' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='374' y='582' width='16' height='6' fill='rgb(167,169,172)'/><rect x='354' y='644' width='8' height='5' fill='rgb(88,89,91)'/><rect x='402' y='644' width='8' height='5' fill='rgb(88,89,91)'/><text x='382' y='664' class='s b' text-anchor='middle' style='font-size:10px'>TREN 18</text><text x='382' y='680' class='m b t""
    & _c_sTREN18FLFL
    & ""' text-anchor='middle'>""
    & _t_sTREN18FLFL
    & ""<tspan class='d'> d</tspan></text><text x='382' y='694' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN18FLFL
    & "" gal</text><rect x='456' y='588' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN19FLFL
    & ""' stroke-width='2.5'/><g transform='translate(460,641) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN19FLFL, ""0"" )
    & ""' fill='rgb(225,195,60)' fill-opacity='.85'/></g><line x1='471' y1='588' x2='471' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='486' y1='588' x2='486' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='501' y1='588' x2='501' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='456' y1='607' x2='516' y2='607' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='456' y1='626' x2='516' y2='626' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='478' y='582' width='16' height='6' fill='rgb(167,169,172)'/><rect x='458' y='644' width='8' height='5' fill='rgb(88,89,91)'/><rect x='506' y='644' width='8' height='5' fill='rgb(88,89,91)'/><text x='486' y='664' class='s b' text-anchor='middle' style='font-size:10px'>TREN 19</text><text x='486' y='680' class='m b t""
    & _c_sTREN19FLFL
    & ""' text-anchor='middle'>""
    & _t_sTREN19FLFL
    & ""<tspan class='d'> d</tspan></text><text x='486' y='694' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN19FLFL
    & "" gal</text><rect x='560' y='588' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN20FLFL
    & ""' stroke-width='2.5'/><g transform='translate(564,641) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN20FLFL, ""0"" )
    & ""' fill='rgb(225,195,60)' fill-opacity='.85'/></g><line x1='575' y1='588' x2='575' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='590' y1='588' x2='590' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='605' y1='588' x2='605' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='560' y1='607' x2='620' y2='607' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='560' y1='626' x2='620' y2='626' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='582' y='582' width='16' height='6' fill='rgb(167,169,172)'/><rect x='562' y='644' width='8' height='5' fill='rgb(88,89,91)'/><rect x='610' y='644' width='8' height='5' fill='rgb(88,89,91)'/><text x='590' y='664' class='s b' text-anchor='middle' style='font-size:10px'>TREN 20</text><text x='590' y='680' class='m b t""
    & _c_sTREN20FLFL
    & ""' text-anchor='middle'>""
    & _t_sTREN20FLFL
    & ""<tspan class='d'> d</tspan></text><text x='590' y='694' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN20FLFL
VAR _s10 =
    "" gal</text><rect x='664' y='588' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN21FLFL
    & ""' stroke-width='2.5'/><g transform='translate(668,641) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN21FLFL, ""0"" )
    & ""' fill='rgb(225,195,60)' fill-opacity='.85'/></g><line x1='679' y1='588' x2='679' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='694' y1='588' x2='694' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='709' y1='588' x2='709' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='664' y1='607' x2='724' y2='607' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='664' y1='626' x2='724' y2='626' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='686' y='582' width='16' height='6' fill='rgb(167,169,172)'/><rect x='666' y='644' width='8' height='5' fill='rgb(88,89,91)'/><rect x='714' y='644' width='8' height='5' fill='rgb(88,89,91)'/><text x='694' y='664' class='s b' text-anchor='middle' style='font-size:10px'>TREN 21</text><text x='694' y='680' class='m b t""
    & _c_sTREN21FLFL
    & ""' text-anchor='middle'>""
    & _t_sTREN21FLFL
    & ""<tspan class='d'> d</tspan></text><text x='694' y='694' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN21FLFL
    & "" gal</text><rect x='768' y='588' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN22FLFL
    & ""' stroke-width='2.5'/><g transform='translate(772,641) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN22FLFL, ""0"" )
    & ""' fill='rgb(225,195,60)' fill-opacity='.85'/></g><line x1='783' y1='588' x2='783' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='798' y1='588' x2='798' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='813' y1='588' x2='813' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='768' y1='607' x2='828' y2='607' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='768' y1='626' x2='828' y2='626' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='790' y='582' width='16' height='6' fill='rgb(167,169,172)'/><rect x='770' y='644' width='8' height='5' fill='rgb(88,89,91)'/><rect x='818' y='644' width='8' height='5' fill='rgb(88,89,91)'/><text x='798' y='664' class='s b' text-anchor='middle' style='font-size:10px'>TREN 22</text><text x='798' y='680' class='m b t""
    & _c_sTREN22FLFL
    & ""' text-anchor='middle'>""
    & _t_sTREN22FLFL
    & ""<tspan class='d'> d</tspan></text><text x='798' y='694' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN22FLFL
    & "" gal</text><rect x='872' y='588' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN23FLFL
    & ""' stroke-width='2.5'/><g transform='translate(876,641) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN23FLFL, ""0"" )
    & ""' fill='rgb(225,195,60)' fill-opacity='.85'/></g><line x1='887' y1='588' x2='887' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='902' y1='588' x2='902' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='917' y1='588' x2='917' y2='644' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='872' y1='607' x2='932' y2='607' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='872' y1='626' x2='932' y2='626' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='894' y='582' width='16' height='6' fill='rgb(167,169,172)'/><rect x='874' y='644' width='8' height='5' fill='rgb(88,89,91)'/><rect x='922' y='644' width='8' height='5' fill='rgb(88,89,91)'/><text x='902' y='664' class='s b' text-anchor='middle' style='font-size:10px'>TREN 23</text><text x='902' y='680' class='m b t""
    & _c_sTREN23FLFL
    & ""' text-anchor='middle'>""
    & _t_sTREN23FLFL
    & ""<tspan class='d'> d</tspan></text><text x='902' y='694' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN23FLFL
    & "" gal</text><rect x='24' y='710' width='10' height='10' fill='rgb(70,170,220)'/><text x='40' y='720' class='h'>CLARIFICADOR MC MX 7-3882</text><rect x='40' y='734' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN15CLCL
    & ""' stroke-width='2.5'/><g transform='translate(44,787) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN15CLCL, ""0"" )
    & ""' fill='rgb(70,170,220)' fill-opacity='.85'/></g><line x1='55' y1='734' x2='55' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='70' y1='734' x2='70' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='85' y1='734' x2='85' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='40' y1='753' x2='100' y2='753' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='40' y1='772' x2='100' y2='772' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='62' y='728' width='16' height='6' fill='rgb(167,169,172)'/><rect x='42' y='790' width='8' height='5' fill='rgb(88,89,91)'/><rect x='90' y='790' width='8' height='5' fill='rgb(88,89,91)'/><text x='70' y='810' class='s b' text-anchor='middle' style='font-size:10px'>TREN 15</text><text x='70' y='826' class='m b t""
    & _c_sTREN15CLCL
    & ""' text-anchor='middle'>""
    & _t_sTREN15CLCL
    & ""<tspan class='d'> d</tspan></text><text x='70' y='840' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN15CLCL
VAR _s11 =
    "" gal</text><rect x='144' y='734' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN16CLCL
    & ""' stroke-width='2.5'/><g transform='translate(148,787) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN16CLCL, ""0"" )
    & ""' fill='rgb(70,170,220)' fill-opacity='.85'/></g><line x1='159' y1='734' x2='159' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='174' y1='734' x2='174' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='189' y1='734' x2='189' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='144' y1='753' x2='204' y2='753' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='144' y1='772' x2='204' y2='772' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='166' y='728' width='16' height='6' fill='rgb(167,169,172)'/><rect x='146' y='790' width='8' height='5' fill='rgb(88,89,91)'/><rect x='194' y='790' width='8' height='5' fill='rgb(88,89,91)'/><text x='174' y='810' class='s b' text-anchor='middle' style='font-size:10px'>TREN 16</text><text x='174' y='826' class='m b t""
    & _c_sTREN16CLCL
    & ""' text-anchor='middle'>""
    & _t_sTREN16CLCL
    & ""<tspan class='d'> d</tspan></text><text x='174' y='840' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN16CLCL
    & "" gal</text><rect x='248' y='734' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN17CLCL
    & ""' stroke-width='2.5'/><g transform='translate(252,787) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN17CLCL, ""0"" )
    & ""' fill='rgb(70,170,220)' fill-opacity='.85'/></g><line x1='263' y1='734' x2='263' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='278' y1='734' x2='278' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='293' y1='734' x2='293' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='248' y1='753' x2='308' y2='753' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='248' y1='772' x2='308' y2='772' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='270' y='728' width='16' height='6' fill='rgb(167,169,172)'/><rect x='250' y='790' width='8' height='5' fill='rgb(88,89,91)'/><rect x='298' y='790' width='8' height='5' fill='rgb(88,89,91)'/><text x='278' y='810' class='s b' text-anchor='middle' style='font-size:10px'>TREN 17</text><text x='278' y='826' class='m b t""
    & _c_sTREN17CLCL
    & ""' text-anchor='middle'>""
    & _t_sTREN17CLCL
    & ""<tspan class='d'> d</tspan></text><text x='278' y='840' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN17CLCL
    & "" gal</text><rect x='352' y='734' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN18CLCL
    & ""' stroke-width='2.5'/><g transform='translate(356,787) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN18CLCL, ""0"" )
    & ""' fill='rgb(70,170,220)' fill-opacity='.85'/></g><line x1='367' y1='734' x2='367' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='382' y1='734' x2='382' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='397' y1='734' x2='397' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='352' y1='753' x2='412' y2='753' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='352' y1='772' x2='412' y2='772' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='374' y='728' width='16' height='6' fill='rgb(167,169,172)'/><rect x='354' y='790' width='8' height='5' fill='rgb(88,89,91)'/><rect x='402' y='790' width='8' height='5' fill='rgb(88,89,91)'/><text x='382' y='810' class='s b' text-anchor='middle' style='font-size:10px'>TREN 18</text><text x='382' y='826' class='m b t""
    & _c_sTREN18CLCL
    & ""' text-anchor='middle'>""
    & _t_sTREN18CLCL
    & ""<tspan class='d'> d</tspan></text><text x='382' y='840' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN18CLCL
    & "" gal</text><rect x='456' y='734' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN19CLCL
    & ""' stroke-width='2.5'/><g transform='translate(460,787) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN19CLCL, ""0"" )
    & ""' fill='rgb(70,170,220)' fill-opacity='.85'/></g><line x1='471' y1='734' x2='471' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='486' y1='734' x2='486' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='501' y1='734' x2='501' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='456' y1='753' x2='516' y2='753' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='456' y1='772' x2='516' y2='772' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='478' y='728' width='16' height='6' fill='rgb(167,169,172)'/><rect x='458' y='790' width='8' height='5' fill='rgb(88,89,91)'/><rect x='506' y='790' width='8' height='5' fill='rgb(88,89,91)'/><text x='486' y='810' class='s b' text-anchor='middle' style='font-size:10px'>TREN 19</text><text x='486' y='826' class='m b t""
    & _c_sTREN19CLCL
    & ""' text-anchor='middle'>""
    & _t_sTREN19CLCL
    & ""<tspan class='d'> d</tspan></text><text x='486' y='840' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN19CLCL
VAR _s12 =
    "" gal</text><rect x='560' y='734' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN20CLCL
    & ""' stroke-width='2.5'/><g transform='translate(564,787) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN20CLCL, ""0"" )
    & ""' fill='rgb(70,170,220)' fill-opacity='.85'/></g><line x1='575' y1='734' x2='575' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='590' y1='734' x2='590' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='605' y1='734' x2='605' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='560' y1='753' x2='620' y2='753' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='560' y1='772' x2='620' y2='772' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='582' y='728' width='16' height='6' fill='rgb(167,169,172)'/><rect x='562' y='790' width='8' height='5' fill='rgb(88,89,91)'/><rect x='610' y='790' width='8' height='5' fill='rgb(88,89,91)'/><text x='590' y='810' class='s b' text-anchor='middle' style='font-size:10px'>TREN 20</text><text x='590' y='826' class='m b t""
    & _c_sTREN20CLCL
    & ""' text-anchor='middle'>""
    & _t_sTREN20CLCL
    & ""<tspan class='d'> d</tspan></text><text x='590' y='840' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN20CLCL
    & "" gal</text><rect x='664' y='734' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN21CLCL
    & ""' stroke-width='2.5'/><g transform='translate(668,787) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN21CLCL, ""0"" )
    & ""' fill='rgb(70,170,220)' fill-opacity='.85'/></g><line x1='679' y1='734' x2='679' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='694' y1='734' x2='694' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='709' y1='734' x2='709' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='664' y1='753' x2='724' y2='753' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='664' y1='772' x2='724' y2='772' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='686' y='728' width='16' height='6' fill='rgb(167,169,172)'/><rect x='666' y='790' width='8' height='5' fill='rgb(88,89,91)'/><rect x='714' y='790' width='8' height='5' fill='rgb(88,89,91)'/><text x='694' y='810' class='s b' text-anchor='middle' style='font-size:10px'>TREN 21</text><text x='694' y='826' class='m b t""
    & _c_sTREN21CLCL
    & ""' text-anchor='middle'>""
    & _t_sTREN21CLCL
    & ""<tspan class='d'> d</tspan></text><text x='694' y='840' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN21CLCL
    & "" gal</text><rect x='768' y='734' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN22CLCL
    & ""' stroke-width='2.5'/><g transform='translate(772,787) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN22CLCL, ""0"" )
    & ""' fill='rgb(70,170,220)' fill-opacity='.85'/></g><line x1='783' y1='734' x2='783' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='798' y1='734' x2='798' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='813' y1='734' x2='813' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='768' y1='753' x2='828' y2='753' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='768' y1='772' x2='828' y2='772' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='790' y='728' width='16' height='6' fill='rgb(167,169,172)'/><rect x='770' y='790' width='8' height='5' fill='rgb(88,89,91)'/><rect x='818' y='790' width='8' height='5' fill='rgb(88,89,91)'/><text x='798' y='810' class='s b' text-anchor='middle' style='font-size:10px'>TREN 22</text><text x='798' y='826' class='m b t""
    & _c_sTREN22CLCL
    & ""' text-anchor='middle'>""
    & _t_sTREN22CLCL
    & ""<tspan class='d'> d</tspan></text><text x='798' y='840' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN22CLCL
    & "" gal</text><rect x='872' y='734' width='60' height='56' rx='3' fill='rgb(250,250,250)' class='s""
    & _c_sTREN23CLCL
    & ""' stroke-width='2.5'/><g transform='translate(876,787) scale(1,-1)'><rect width='52' height='""
    & FORMAT ( _n_hsTREN23CLCL, ""0"" )
    & ""' fill='rgb(70,170,220)' fill-opacity='.85'/></g><line x1='887' y1='734' x2='887' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='902' y1='734' x2='902' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='917' y1='734' x2='917' y2='790' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='872' y1='753' x2='932' y2='753' stroke='rgb(167,169,172)' stroke-opacity='.45'/><line x1='872' y1='772' x2='932' y2='772' stroke='rgb(167,169,172)' stroke-opacity='.45'/><rect x='894' y='728' width='16' height='6' fill='rgb(167,169,172)'/><rect x='874' y='790' width='8' height='5' fill='rgb(88,89,91)'/><rect x='922' y='790' width='8' height='5' fill='rgb(88,89,91)'/><text x='902' y='810' class='s b' text-anchor='middle' style='font-size:10px'>TREN 23</text><text x='902' y='826' class='m b t""
    & _c_sTREN23CLCL
    & ""' text-anchor='middle'>""
    & _t_sTREN23CLCL
    & ""<tspan class='d'> d</tspan></text><text x='902' y='840' class='s d' text-anchor='middle' style='font-size:10px'>""
    & _t_gsTREN23CLCL
VAR _s13 =
    "" gal</text><rect x='560' y='14' width='196' height='58' rx='6' class='pn'/><text x='574' y='33' class='s d'>PUNTOS EN ALERTA · CRUDO</text><text x='574' y='61' class='xl twarn'>""
    & FORMAT ( _n_al_c, ""0"" )
    & ""<tspan class='m d'> de 15</tspan></text><rect x='766' y='14' width='196' height='58' rx='6' class='pn'/><text x='780' y='33' class='s d'>PUNTOS EN ALERTA · AGUA</text><text x='780' y='61' class='xl twarn'>""
    & FORMAT ( _n_al_a, ""0"" )
    & ""<tspan class='m d'> de 37</tspan></text><rect x='972' y='14' width='196' height='58' rx='6' class='pn'/><text x='986' y='33' class='s d'>PUNTOS CRÍTICOS (&lt; 2 d)</text><text x='986' y='61' class='xl talm'>""
    & FORMAT ( _n_cr_c, ""0"" )
    & ""<tspan class='m d'> de 52</tspan></text><rect x='1178' y='14' width='196' height='58' rx='6' class='pn'/><text x='1192' y='33' class='s d'>BODEGA ROMPEDOR</text><text x='1192' y='61' class='xl'>""
    & _t_bod_rd
    & ""<tspan class='m d'> gal</tspan></text><rect x='1384' y='14' width='196' height='58' rx='6' class='pn'/><text x='1398' y='33' class='s d'>BODEGA ANTIESPUMANTE</text><text x='1398' y='61' class='xl'>""
    & _t_bod_ae
    & ""<tspan class='m d'> gal</tspan></text><rect x='1000' y='440' width='580' height='420' rx='6' class='pn'/><text x='1014' y='462' class='h'>BODEGA · EXISTENCIAS POR PRODUCTO (gal)</text><text x='1014' y='492' class='s'>Rompedor directo EXP-EB-10079</text><rect x='1014' y='500' width='330' height='18' rx='3' fill='rgb(230,231,232)'/><rect x='1014' y='500' width='""
    & FORMAT ( _n_nbRD, ""0"" )
    & ""' height='18' rx='3' fill='rgb(70,170,90)'/><text x='1356' y='514' class='m b'>""
    & _t_bRD
    & ""<tspan class='s d'> gal</tspan></text><text x='1014' y='550' class='s'>Antiespumante MC MX 7-4533</text><rect x='1014' y='558' width='330' height='18' rx='3' fill='rgb(230,231,232)'/><rect x='1014' y='558' width='""
    & FORMAT ( _n_nbAE, ""0"" )
    & ""' height='18' rx='3' fill='rgb(60,180,170)'/><text x='1356' y='572' class='m b'>""
    & _t_bAE
    & ""<tspan class='s d'> gal</tspan></text><text x='1014' y='608' class='s'>Rompedor inverso MC MX 7-6148</text><rect x='1014' y='616' width='330' height='18' rx='3' fill='rgb(230,231,232)'/><rect x='1014' y='616' width='""
    & FORMAT ( _n_nbRI, ""0"" )
    & ""' height='18' rx='3' fill='rgb(150,95,225)'/><text x='1356' y='630' class='m b'>""
    & _t_bRI
    & ""<tspan class='s d'> gal</tspan></text><text x='1014' y='666' class='s'>Coagulante MC MX 7-4295</text><rect x='1014' y='674' width='330' height='18' rx='3' fill='rgb(230,231,232)'/><rect x='1014' y='674' width='""
    & FORMAT ( _n_nbCO, ""0"" )
    & ""' height='18' rx='3' fill='rgb(230,130,50)'/><text x='1356' y='688' class='m b'>""
    & _t_bCO
    & ""<tspan class='s d'> gal</tspan></text><text x='1014' y='724' class='s'>Floculante MC MX 7-4240</text><rect x='1014' y='732' width='330' height='18' rx='3' fill='rgb(230,231,232)'/><rect x='1014' y='732' width='""
    & FORMAT ( _n_nbFL, ""0"" )
    & ""' height='18' rx='3' fill='rgb(225,195,60)'/><text x='1356' y='746' class='m b'>""
    & _t_bFL
    & ""<tspan class='s d'> gal</tspan></text><text x='1014' y='782' class='s'>Clarificador MC MX 7-3882</text><rect x='1014' y='790' width='330' height='18' rx='3' fill='rgb(230,231,232)'/><rect x='1014' y='790' width='""
    & FORMAT ( _n_nbCL, ""0"" )
    & ""' height='18' rx='3' fill='rgb(70,170,220)'/><text x='1356' y='804' class='m b'>""
    & _t_bCL
    & ""<tspan class='s d'> gal</tspan></text><text x='1014' y='846' class='s d'>Escala 0–4.000 gal · tanqueo programado cuando el piso baja de 5 días</text><circle cx='24' cy='886' r='6' class='fok'/><text x='36' y='890' class='s d'>En rango / objetivo ±10 %</text><circle cx='199' cy='886' r='6' class='fwarn'/><text x='211' y='890' class='s d'>Atención</text><circle cx='374' cy='886' r='6' class='falm'/><text x='386' y='890' class='s d'>Alarma</text><circle cx='549' cy='886' r='6' class='fnd'/><text x='561' y='890' class='s d'>Sin dato</text><text x='640' y='890' class='s d'>Borde y número: verde ≥ 5 días · ámbar 2–5 días · rojo &lt; 2 días (umbrales del tablero actual)</text><rect class='hot ""
    & _c_hhsENTRADAFWKO1
    & ""' data-eq='ENTRADA FWKO 1' x='32' y='118' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADAFWKO2
    & ""' data-eq='ENTRADA FWKO 2' x='136' y='118' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADAFWKO3
VAR _s14 =
    ""' data-eq='ENTRADA FWKO 3' x='240' y='118' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADAFWKO4
    & ""' data-eq='ENTRADA FWKO 4' x='344' y='118' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADAFWKO5
    & ""' data-eq='ENTRADA FWKO 5' x='448' y='118' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADATANQUEDECABEZA1
    & ""' data-eq='ENTRADA TANQUE DE CABEZA 1' x='552' y='118' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADATANQUEDECABEZA2
    & ""' data-eq='ENTRADA TANQUE DE CABEZA 2' x='656' y='118' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADATRATADORES
    & ""' data-eq='ENTRADA TRATADORES' x='760' y='118' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsRECUPERACIONSKIMTANK
    & ""' data-eq='RECUPERACION SKIM TANK' x='864' y='118' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADAALMACENAMIENTO
    & ""' data-eq='ENTRADA ALMACENAMIENTO' x='968' y='118' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADAFWKO1AE
    & ""' data-eq='ENTRADA FWKO 1 (AE)' x='32' y='276' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADAFWKO2AE
    & ""' data-eq='ENTRADA FWKO 2 (AE)' x='136' y='276' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADAFWKO3AE
    & ""' data-eq='ENTRADA FWKO 3 (AE)' x='240' y='276' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADAFWKO4AE
    & ""' data-eq='ENTRADA FWKO 4 (AE)' x='344' y='276' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADAFWKO5AE
    & ""' data-eq='ENTRADA FWKO 5 (AE)' x='448' y='276' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADAFWKO1RIagua
    & ""' data-eq='ENTRADA FWKO 1 (RI) (agua)' x='552' y='276' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsSALIDAFWKO1RIagua
    & ""' data-eq='SALIDA FWKO 1 (RI) (agua)' x='1072' y='276' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADAFWKO2RIagua
    & ""' data-eq='ENTRADA FWKO 2 (RI) (agua)' x='656' y='276' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsSALIDAFWKO2RIagua
    & ""' data-eq='SALIDA FWKO 2 (RI) (agua)' x='1176' y='276' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADAFWKO3RIagua
    & ""' data-eq='ENTRADA FWKO 3 (RI) (agua)' x='760' y='276' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsSALIDAFWKO3RIagua
    & ""' data-eq='SALIDA FWKO 3 (RI) (agua)' x='1280' y='276' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADAFWKO4RIagua
    & ""' data-eq='ENTRADA FWKO 4 (RI) (agua)' x='864' y='276' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsSALIDAFWKO4RIagua
VAR _s15 =
    ""' data-eq='SALIDA FWKO 4 (RI) (agua)' x='1384' y='276' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsENTRADAFWKO5RIagua
    & ""' data-eq='ENTRADA FWKO 5 (RI) (agua)' x='968' y='276' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsSALIDAFWKO5RIagua
    & ""' data-eq='SALIDA FWKO 5 (RI) (agua)' x='1488' y='276' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN15COagua
    & ""' data-eq='TREN 15 (CO) (agua)' x='32' y='430' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN16COagua
    & ""' data-eq='TREN 16 (CO) (agua)' x='136' y='430' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN17COagua
    & ""' data-eq='TREN 17 (CO) (agua)' x='240' y='430' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN18COagua
    & ""' data-eq='TREN 18 (CO) (agua)' x='344' y='430' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN19COagua
    & ""' data-eq='TREN 19 (CO) (agua)' x='448' y='430' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN20COagua
    & ""' data-eq='TREN 20 (CO) (agua)' x='552' y='430' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN21COagua
    & ""' data-eq='TREN 21 (CO) (agua)' x='656' y='430' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN22COagua
    & ""' data-eq='TREN 22 (CO) (agua)' x='760' y='430' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN23COagua
    & ""' data-eq='TREN 23 (CO) (agua)' x='864' y='430' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN15FLagua
    & ""' data-eq='TREN 15 (FL) (agua)' x='32' y='576' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN16FLagua
    & ""' data-eq='TREN 16 (FL) (agua)' x='136' y='576' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN17FLagua
    & ""' data-eq='TREN 17 (FL) (agua)' x='240' y='576' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN18FLagua
    & ""' data-eq='TREN 18 (FL) (agua)' x='344' y='576' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN19FLagua
    & ""' data-eq='TREN 19 (FL) (agua)' x='448' y='576' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN20FLagua
    & ""' data-eq='TREN 20 (FL) (agua)' x='552' y='576' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN21FLagua
    & ""' data-eq='TREN 21 (FL) (agua)' x='656' y='576' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN22FLagua
    & ""' data-eq='TREN 22 (FL) (agua)' x='760' y='576' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN23FLagua
VAR _s16 =
    ""' data-eq='TREN 23 (FL) (agua)' x='864' y='576' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN15CLagua
    & ""' data-eq='TREN 15 (CL) (agua)' x='32' y='722' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN16CLagua
    & ""' data-eq='TREN 16 (CL) (agua)' x='136' y='722' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN17CLagua
    & ""' data-eq='TREN 17 (CL) (agua)' x='240' y='722' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN18CLagua
    & ""' data-eq='TREN 18 (CL) (agua)' x='344' y='722' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN19CLagua
    & ""' data-eq='TREN 19 (CL) (agua)' x='448' y='722' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN20CLagua
    & ""' data-eq='TREN 20 (CL) (agua)' x='552' y='722' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN21CLagua
    & ""' data-eq='TREN 21 (CL) (agua)' x='656' y='722' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN22CLagua
    & ""' data-eq='TREN 22 (CL) (agua)' x='760' y='722' width='76' height='124' rx='8'/><rect class='hot ""
    & _c_hhsTREN23CLagua
    & ""' data-eq='TREN 23 (CL) (agua)' x='864' y='722' width='76' height='124' rx='8'/></svg>""
VAR _svg = _s0 & _s1 & _s2 & _s3 & _s4 & _s5 & _s6 & _s7 & _s8 & _s9 & _s10 & _s11 & _s12 & _s13 & _s14 & _s15 & _s16
RETURN
    ""data:image/svg+xml;utf8,"" & SUBSTITUTE ( SUBSTITUTE ( _svg, ""%"", ""%25"" ), ""#"", ""%23"" )");
if (Model.Tables["Calidad_Crudo"].Measures.Contains("SCADA Planta SVG")) Model.Tables["Calidad_Crudo"].Measures["SCADA Planta SVG"].Delete();
Info("Listo: 5 medidas SCADA y 2 de días de stock a consumo real creadas. Guarde con Ctrl+S y vuelva a Power BI.");
