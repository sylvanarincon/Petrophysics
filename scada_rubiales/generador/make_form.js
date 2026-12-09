// Formulario manual compacto · Registro diario tratamiento químico CPF-2 (Halliburton)
const fs = require('fs');
const path = require('path');
const {
  Document, Packer, Paragraph, TextRun, Table, TableRow, TableCell, WidthType, ShadingType, AlignmentType,
  VerticalAlign, ImageRun, Header, Footer, PageNumber, PageOrientation, BorderStyle, TableLayoutType, HeightRule,
} = require('docx');

const OUT = process.argv[2];
const LOGO = fs.readFileSync(process.argv[3]);
const RED = 'CC0000', INK = '231F20', DARK = '58595B', MID = 'D1D3D4', LIGHT = 'F2F2F2', NA = 'BFBFBF';
const FONT = 'Arial';
const W = 14400;                 // ancho útil: 11" - 2 × 0.5" = 10" = 14400 DXA
const ROW = 300;                 // alto de fila para escribir a mano (≈ 0.21")
const thin = { style: BorderStyle.SINGLE, size: 4, color: '808285' };
const borders = { top: thin, bottom: thin, left: thin, right: thin };

const run = (t, o = {}) => new TextRun({ text: t, font: FONT, size: o.size || 14, bold: !!o.bold, italics: !!o.it, color: o.color || INK });
const para = (t, o = {}) => new Paragraph({ alignment: o.align || AlignmentType.LEFT, spacing: { before: o.before || 0, after: o.after || 0 },
  keepNext: !!o.keepNext, children: Array.isArray(t) ? t : [run(t, o)] });

function cell(t, w, o = {}) {
  return new TableCell({
    width: { size: w, type: WidthType.DXA }, columnSpan: o.span, rowSpan: o.rows, borders,
    verticalAlign: VerticalAlign.CENTER,
    shading: o.fill ? { type: ShadingType.CLEAR, color: 'auto', fill: o.fill } : undefined,
    margins: { top: 10, bottom: 10, left: 40, right: 40 },
    children: [para(t || '', { size: o.size || 13, bold: o.bold, color: o.color, align: o.align })],
  });
}

// Encabezado de dos niveles: groups = [[nombre, [subcols...]], ...]; first = [titulo, ancho]
function table({ first, groups, rows, sub = 0, naCols = {}, extra = [] }) {
  const nsub = groups.reduce((a, g) => a + g[1].length, 0);
  const cw = Math.floor((W - first[1] - extra.reduce((a, e) => a + e[1], 0)) / nsub);
  const widths = [first[1], ...Array(nsub).fill(cw), ...extra.map(e => e[1])];
  widths[widths.length - 1] += W - widths.reduce((a, b) => a + b, 0);
  const two = groups.some(g => g[0]);
  const hdr = [];
  if (two) {
    hdr.push(new TableRow({ tableHeader: true, children: [
      cell(first[0], widths[0], { fill: RED, color: 'FFFFFF', bold: true, rows: 2 }),
      ...groups.map(g => cell(g[0], cw * g[1].length, { fill: RED, color: 'FFFFFF', bold: true, span: g[1].length, align: AlignmentType.CENTER })),
      ...extra.map((e, i) => cell(e[0], widths[1 + nsub + i], { fill: RED, color: 'FFFFFF', bold: true, rows: 2 })),
    ] }));
    hdr.push(new TableRow({ tableHeader: true, children: groups.flatMap(g => g[1].map(s => cell(s, cw, { fill: DARK, color: 'FFFFFF', bold: true, size: 12, align: AlignmentType.CENTER }))) }));
  } else {
    hdr.push(new TableRow({ tableHeader: true, children: [
      cell(first[0], widths[0], { fill: DARK, color: 'FFFFFF', bold: true }),
      ...groups.flatMap(g => g[1].map(s => cell(s, cw, { fill: DARK, color: 'FFFFFF', bold: true, size: 12, align: AlignmentType.CENTER }))),
      ...extra.map((e, i) => cell(e[0], widths[1 + nsub + i], { fill: DARK, color: 'FFFFFF', bold: true })),
    ] }));
  }
  const body = rows.map((r, ri) => {
    const lab = Array.isArray(r) ? r[0] : r;
    const na = (Array.isArray(r) && r[1]) || naCols[lab] || [];
    const zebra = ri % 2 ? LIGHT : undefined;
    return new TableRow({ height: { value: ROW, rule: HeightRule.ATLEAST }, cantSplit: true, children: [
      cell(lab, widths[0], { fill: zebra, bold: true, size: 12 }),
      ...Array.from({ length: nsub }, (_, i) => cell('', cw, { fill: na.includes(i) ? NA : zebra })),
      ...extra.map((e, i) => cell('', widths[1 + nsub + i], { fill: zebra })),
    ] });
  });
  return new Table({ width: { size: W, type: WidthType.DXA }, columnWidths: widths, layout: TableLayoutType.FIXED, rows: [...hdr, ...body] });
}

// Recuadro de novedades de la sección (2 líneas)
function novedades(label = 'Novedades de la sección') {
  const r = (t) => new TableRow({ height: { value: 300, rule: HeightRule.ATLEAST }, cantSplit: true, children: [
    cell(t, 1900, { fill: LIGHT, bold: true, size: 12 }), cell('', W - 1900)] });
  return new Table({ width: { size: W, type: WidthType.DXA }, columnWidths: [1900, W - 1900], layout: TableLayoutType.FIXED,
    rows: [r(label), r('')] });
}

const sec = (t, sub) => para([run(t, { size: 17, bold: true, color: RED }), ...(sub ? [run('  ' + sub, { size: 13, color: DARK, it: true })] : [])],
  { before: 140, after: 50, keepNext: true });
const part = (t) => new Paragraph({ spacing: { before: 120, after: 40 }, keepNext: true,
  border: { bottom: { style: BorderStyle.SINGLE, size: 12, color: RED, space: 1 } }, children: [run(t, { size: 20, bold: true, color: INK })] });
const note = (t) => para([run(t, { size: 12, it: true, color: DARK })], { before: 20, after: 30 });
const gap = () => para('', { after: 40 });

const TRENES = Array.from({ length: 21 }, (_, i) => `Tren ${i + 1}`);
const FWKO = [1, 2, 3, 4, 5].map(i => `FWKO ${i}`);
const ET = ['ET-0001', 'ET-0101', 'ET-0201', 'ET-0301', 'ET-0401', 'ET-0501'];
const TKS = ['TK CABEZA 1', 'TK CABEZA 2', 'TK-103', 'TK-203', 'TK-303'];
const SKIM = [1, 2, 3, 4].map(i => `SKIM ${i}`);
const Q = ['pH', 'O/W ppm', 'NTU', 'TSS ppm'];
const DOS = ['Nivel cm', 'Cons. GPD', 'Tq. ini cm', 'Tq. fin cm', 'PPM obj.'];

const content = [];

// ------------------------------------------------------------------ datos generales
content.push(table({ first: ['Datos del registro', 2400], groups: [['', ['Hora de muestra (00:00–21:00)', 'Fase de la prueba', 'Analista / responsable', 'Turno']]], rows: ['Registro'] }));
content.push(note('La hora, la fase y el analista aplican a todas las secciones de perfiles e interfases (5 a 8). Cada sección se guarda con su botón; "Guardar perfiles" guarda 5 a 8 juntas. Tanques, alturas útiles y la alerta de O/W se editan en Puntos (AF:AL).'));

// ================================================================== 1. CRUDO
content.push(part('1 · DESHIDRATACIÓN DE CRUDO'));

content.push(sec('1. FWKO, TK cabeza y tratadores', 'rebose (muestra a la salida) + nivel, interfase y temperatura para el tiempo de residencia · una hora de muestra por registro'));
const naTK = { 'TK CABEZA 1': [7, 8, 9, 10], 'TK CABEZA 2': [7, 8, 9, 10] };
content.push(table({
  first: ['Equipo', 1500],
  groups: [['Rebose · BS&W [%]', ['% Agua', 'Emulsión', 'Sólidos', 'BSW total']],
           ['Operación', ['En servicio S/N', 'Caudal ent. BPD', 'Temp. °F']],
           ['Nivel e interfases (sonda, mm desde el fondo)', ['Nivel total', 'Int. crudo / emulsión', 'Int. emulsión / agua', 'Espesor emulsión']]],
  rows: [...FWKO, 'TK CABEZA 1', 'TK CABEZA 2', ...ET.map(e => `Tratador ${e}`)], naCols: naTK,
}));
content.push(note('BSW vacío = % agua + emulsión + sólidos (se calcula solo). Nivel total ≥ int. crudo/emulsión ≥ int. emulsión/agua ≥ 0. Tiempo de residencia = volumen útil ÷ caudal × 24 h. TK cabeza: niveles en la sección 2. Al guardar se limpia para la siguiente hora.'));
content.push(novedades());

content.push(sec('2. Tanques de crudo: perfil e interfases', 'BSW, emulsión y sólidos en % · alturas en ft desde el fondo'));
content.push(table({
  first: ['Tanque', 1200],
  groups: [['Tope', ['Alt. ft', 'BSW', 'Emul.', 'Sól.']], ['Medio', ['Alt. ft', 'BSW', 'Emul.', 'Sól.']], ['Fondo', ['Alt. ft', 'BSW', 'Emul.', 'Sól.']],
           ['', ['Temp. °F']], ['Interfases (sonda) ft', ['Nivel total', 'Int. crudo / emul.', 'Int. emul. / agua']]],
  rows: TKS,
}));
content.push(note('Escriba 0,4 para 0,4 %. Nivel total ≥ int. crudo/emulsión ≥ int. emulsión/agua ≥ 0. Colchón de agua, espesor de emulsión, columna de crudo y cumplimiento del BSW fiscal (Puntos K2) se calculan solos.'));
content.push(novedades());

content.push(sec('3. Drenajes de tanques', 'una fila por drenaje · hora de inicio obligatoria'));
content.push(table({ first: ['Tanque', 1600], groups: [['', ['Hora inicio', 'Hora fin', 'Agua drenada bbl', 'O/W agua drenada ppm']]], rows: TKS, extra: [['Observaciones', 4400]] }));
content.push(note('Horas drenadas y alerta (O/W > Puntos AL2 = drenando emulsión o crudo: cerrar válvula y dar reposo) se calculan solas. Si un tanque se drena dos veces en el día, guarde el primero y luego el segundo.'));

content.push(sec('4. Tanques de almacenamiento y fiscalización', 'un registro por tanque · se puede repetir en el día'));
content.push(table({
  first: ['Tanque', 900],
  groups: [['Calidad', ['Hora', 'BS', 'W', 'BSW lab %', 'BSW cliente %', 'API', 'Temp. °F', 'Visc.']],
           ['Recibo y fiscalización (dd/mm hh:mm)', ['Inicia recibo', 'Cierra recibo', 'Punto del TK', 'Horas drenado', 'Estado', 'Fiscalizado / a punto']]],
  rows: ['TK-103', 'TK-203', 'TK-303', '', ''],
}));
content.push(novedades('Novedades operativas / comentarios'));

// ================================================================== 2. AGUA
content.push(part('2 · TRATAMIENTO DE AGUA'));

content.push(sec('5. Skim tanks: perfil, interfases y O/W', 'frecuencia: calidad cada 3 h · nata 1 vez al día'));
content.push(table({
  first: ['Skim', 900],
  groups: [['Tope / salida (nata y aceite libre)', ['O/W ppm', 'BSW nata %', 'Sól. %', 'NTU']], ['Medio (agua en tratamiento)', ['O/W ppm', 'Sól. %', 'NTU']],
           ['Fondo (sólidos y lodos)', ['O/W ppm', 'Sól. %', 'NTU']], ['', ['Temp. °F']],
           ['Interfases (sonda) ft', ['Nivel total', 'Int. aceite / emul.', 'Int. emul. / agua', 'Lodos']], ['O/W ppm', ['Entrada', 'Salida']]],
  rows: SKIM,
}));
content.push(note('Nivel total ≥ int. aceite/emulsión ≥ int. emulsión/agua ≥ lodos ≥ 0. Aceite libre, emulsión, nata total (in) y remoción de O/W se calculan solos. Natas recuperadas y rompedor de recuperación skim: secciones 10 y 12.'));
content.push(novedades());

content.push(sec('6. Calidad de agua: FWKO, skims y piscinas', 'una hora de muestra por registro'));
content.push(table({
  first: ['Punto de muestra', 1700],
  groups: [['Entrada', Q], ['Salida / muestra', Q]],
  rows: [...FWKO.map(f => [`Agua ${f}`, []]), ...SKIM.map(s => [s, [0, 1, 2, 3]]),
         ['PISCINA 0002 (fuera de servicio)', [0, 1, 2, 3]], ['PISCINA 0004 (fuera de servicio)', [0, 1, 2, 3]], ['PISCINA 0005 (inyección)', [0, 1, 2, 3]]],
  extra: [['Hora', 900]],
}));
content.push(note('O/W = grasas y aceites. El cumplimiento (vertimiento o inyección, según el tipo de agua en Puntos col. O) se calcula solo en Calidad Agua. KPI inyección: G&A ≤ 5 ppm · SST ≤ 5 ppm · NTU ≤ 50.'));

content.push(sec('7. Trenes de flotación 1–21: caudal y calidad', ''));
content.push(table({ first: ['Tren', 900], groups: [['', ['Caudal BWPD']], ['Entrada', Q], ['Salida', Q]], rows: TRENES }));
content.push(novedades());

content.push(sec('8. Filtros A/B/C de los trenes 1–21: calidad', ''));
content.push(table({ first: ['Tren', 900], groups: [['Filtro A', Q], ['Filtro B', Q], ['Filtro C', Q]], rows: TRENES }));
content.push(novedades());

content.push(sec('9. Retrolavados de filtros 1–21', 'una casilla por filtro retrolavado · hora de inicio obligatoria'));
const RL = ['Hora ini.', 't min', 'ΔP ant. psi', 'ΔP desp. psi', 'Quím. gal', 'Remojo min'];
content.push(table({ first: ['Tren', 800], groups: [['Filtro A', RL], ['Filtro B', RL], ['Filtro C', RL]], rows: TRENES }));
content.push(note('Si un filtro se retrolava dos veces en el día, guarde la primera, luego escriba la segunda hora y vuelva a guardar. El diferencial recuperado (antes − después) y el N° de retrolavados del día se calculan solos.'));
content.push(novedades());

// ================================================================== 3. QUÍMICA
content.push(part('3 · QUÍMICA: NIVELES, CONSUMO, TANQUEOS Y PPM OBJETIVO'));

content.push(sec('10. Producción y caudales del día', ''));
content.push(table({ first: ['Corriente', 1300], groups: [['Crudo BOPD', ['Producción reportada', 'Recup. natas skim']],
  ['Agua separada FWKO · BWPD', FWKO], ['Agua BWPD', ['Total trenes (global)']]], rows: ['Valor del día'] }));
content.push(note('La carga de cada punto (BOPD en crudo, BWPD en agua) se calcula sola: corriente ÷ divisor de Inventario General. El global de coagulante, floculante y clarificador usa el agua total de trenes.'));

content.push(sec('11. Puntos de inyección de crudo', 'RD = rompedor directo EXP-EB-10079 · AE = antiespumante MC MX 7-4533 · RI = rompedor inverso MC MX 7-6148'));
const g5 = [0, 1, 2, 3, 4];
const off = (...gs) => gs.flatMap(g => g5.map(i => g * 5 + i));
content.push(table({
  first: ['Punto', 1300],
  groups: [['RD · entrada', DOS], ['AE · entrada', DOS], ['RI · entrada', DOS], ['RI · salida', DOS]],
  rows: [...FWKO, ['TK cabeza 1', off(1, 2, 3)], ['TK cabeza 2', off(1, 2, 3)], ['Tratadores', off(1, 2, 3)], ['Recup. skim tank', off(1, 2, 3)],
         ['Almacenamiento', off(1, 2, 3)]],
}));

content.push(sec('12. Puntos de inyección de agua: trenes 1–21', 'CO = coagulante MC MX 7-4295 · FL = floculante MC MX 7-4240 · CL = clarificador MC MX 7-3882'));
content.push(table({ first: ['Tren', 900], groups: [['CO · salida', DOS], ['FL · entrada', DOS], ['CL · entrada', DOS]], rows: TRENES }));
content.push(note('Un tanqueo por punto y por día; nivel final mayor que el inicial. Casillas grises: el producto no se inyecta en ese punto.'));

content.push(sec('13. Bodega y PPM objetivo del escenario global', ''));
content.push(table({ first: ['Producto', 3000], groups: [['', ['Existencias bodega gal', 'PPM objetivo escenario global']]],
  rows: ['Rompedor directo EXP-EB-10079', 'Antiespumante MC MX 7-4533', 'Rompedor inverso MC MX 7-6148', 'Coagulante MC MX 7-4295',
         'Floculante MC MX 7-4240', 'Clarificador MC MX 7-3882'], extra: [['Novedades del producto', 6000]] }));
content.push(novedades('Novedades de química'));

// ================================================================== cierre
content.push(part('NOVEDADES GENERALES DEL DÍA Y FIRMAS'));
const lines = Array.from({ length: 4 }, () => new TableRow({ height: { value: 330, rule: HeightRule.ATLEAST }, children: [cell('', W)] }));
content.push(new Table({ width: { size: W, type: WidthType.DXA }, columnWidths: [W], layout: TableLayoutType.FIXED, rows: lines }));
content.push(gap());
content.push(table({ first: ['Firma', 2400], groups: [['', ['Ingeniero / técnico Halliburton', 'Operador / analista', 'Representante del cliente']]], rows: ['Nombre y firma'] }));

// ------------------------------------------------------------------ encabezado y pie
const hcell = (t, w) => cell(t, w, { fill: RED, color: 'FFFFFF', bold: true, size: 12 });
const header = new Header({ children: [
  new Paragraph({ spacing: { after: 40 }, children: [
    new ImageRun({ type: 'png', data: LOGO, transformation: { width: 150, height: 18 } }),
    run('     FORMULARIO MANUAL · REGISTRO DIARIO TRATAMIENTO QUÍMICO CPF-2 · RUBIALES', { size: 18, bold: true, color: DARK })] }),
  new Table({ width: { size: W, type: WidthType.DXA }, columnWidths: [1500, 3300, 800, 2000, 800, 2000, 700, 3300], layout: TableLayoutType.FIXED,
    rows: [new TableRow({ children: [hcell('Ingeniero / técnico:', 1500), cell('', 3300), hcell('Campo:', 800), cell('', 2000),
      hcell('Fecha:', 800), cell('', 2000), hcell('SAP:', 700), cell('', 3300)] })] }),
] });
const footer = new Footer({ children: [new Paragraph({ alignment: AlignmentType.RIGHT, children: [
  run('Halliburton · Prueba de campo Rubiales CPF-2 · Página ', { size: 12, color: DARK }),
  new TextRun({ children: [PageNumber.CURRENT], font: FONT, size: 12, color: DARK }), run(' de ', { size: 12, color: DARK }),
  new TextRun({ children: [PageNumber.TOTAL_PAGES], font: FONT, size: 12, color: DARK })] })] });

const doc = new Document({
  styles: { default: { document: { run: { font: FONT, size: 14 } } } },
  sections: [{
    properties: { page: { size: { width: 12240, height: 15840, orientation: PageOrientation.LANDSCAPE },
      margin: { top: 1150, bottom: 500, left: 720, right: 720, header: 250, footer: 250 } } },
    headers: { default: header }, footers: { default: footer }, children: content,
  }],
});
Packer.toBuffer(doc).then(b => fs.writeFileSync(OUT, b));
