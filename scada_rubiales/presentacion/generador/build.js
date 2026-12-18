const path = require("path");
const pptxgen = require("pptxgenjs");
const React = require("react");
const RDS = require("react-dom/server");
const sharp = require("sharp");
const fa = require("react-icons/fa");
const { applyTheme } = require("/root/.claude/skills/synced/e164a6c9-dcab-4587-9466-8186d06e90bb_63006321-22c7-4ce8-a1ff-2b0529ce791e/pptx/scripts/apply_theme.js");

const IMG = path.resolve(__dirname, "../../images");
const PBI = "/home/user/Petrophysics/scada_rubiales/powerbi";
const OUT = process.argv[2] || "deck.pptx";

const THEME = {
  name: "Rubiales CPF-2",
  headFontFace: "Arial", bodyFontFace: "Arial",
  colors: {
    dk1: "231F20", lt1: "FFFFFF", dk2: "4D4D4F", lt2: "F2F2F2",
    accent1: "CC0000", accent2: "231F20", accent3: "A7A9AC", accent4: "6D6E71",
    accent5: "E06666", accent6: "D9D9D9", hlink: "CC0000", folHlink: "8B0000",
  },
};
const HEX = { red: "CC0000", black: "231F20", g1: "F2F2F2", g2: "D9D9D9", g3: "A7A9AC", g4: "6D6E71" };

async function icon(Comp, color, size = 256) {
  const svg = RDS.renderToStaticMarkup(React.createElement(Comp, { color: "#" + color, size }));
  const buf = await sharp(Buffer.from(svg)).png().toBuffer();
  return "image/png;base64," + buf.toString("base64");
}

(async () => {
  const pres = new pptxgen();
  pres.layout = "LAYOUT_WIDE"; // 13.33 x 7.5
  pres.theme = { headFontFace: THEME.headFontFace, bodyFontFace: THEME.bodyFontFace };
  pres.title = "Captura de datos y Tablero de Reporte Diario - Rubiales CPF-2";
  const C = pres.SchemeColor;

  // ---------- Layouts ----------
  pres.defineSlideMaster({
    title: "PORTADA", background: { color: HEX.black },
    objects: [
      { placeholder: { options: { name: "title", type: "title", x: 0.8, y: 2.0, w: 9.5, h: 1.9, fontSize: 40, bold: true, color: C.background1, valign: "bottom", align: "left", margin: 0 }, text: "" } },
      { placeholder: { options: { name: "body", type: "body", x: 0.8, y: 4.1, w: 9.5, h: 0.9, fontSize: 20, color: C.accent3, valign: "top", align: "left", margin: 0 }, text: "" } },
    ],
  });
  pres.defineSlideMaster({
    title: "CONTENIDO", background: { color: C.background1 },
    margin: [0.5, 0.6, 0.6, 0.6],
    objects: [
      { placeholder: { options: { name: "title", type: "title", x: 0.6, y: 0.35, w: 12.1, h: 0.8, fontSize: 28, bold: true, color: C.text1, valign: "middle", align: "left", margin: 0 }, text: "" } },
      { text: { text: "Prueba de campo · Tratamiento químico CPF-2 Rubiales", options: { x: 0.6, y: 7.0, w: 8, h: 0.3, fontSize: 10, color: C.accent4, margin: 0 } } },
    ],
    slideNumber: { x: 12.2, y: 7.0, w: 0.5, h: 0.3, fontSize: 10, color: "6D6E71", align: "right" },
  });
  pres.defineSlideMaster({
    title: "CIERRE", background: { color: HEX.black },
    objects: [
      { placeholder: { options: { name: "title", type: "title", x: 0.6, y: 0.35, w: 12.1, h: 0.8, fontSize: 28, bold: true, color: C.background1, valign: "middle", align: "left", margin: 0 }, text: "" } },
    ],
    slideNumber: { x: 12.2, y: 7.0, w: 0.5, h: 0.3, fontSize: 10, color: "A7A9AC", align: "right" },
  });

  const ic = {
    user: await icon(fa.FaUserShield, "FFFFFF"), mobile: await icon(fa.FaMobileAlt, "FFFFFF"),
    db: await icon(fa.FaDatabase, "FFFFFF"), cogs: await icon(fa.FaCogs, "FFFFFF"),
    chart: await icon(fa.FaChartBar, "FFFFFF"), eye: await icon(fa.FaEye, "FFFFFF"),
    pen: await icon(fa.FaPenAlt, "FFFFFF"), lock: await icon(fa.FaLock, "FFFFFF"),
    bell: await icon(fa.FaBell, "FFFFFF"), hist: await icon(fa.FaHistory, "FFFFFF"),
    check: await icon(fa.FaCheckCircle, "FFFFFF"), flask: await icon(fa.FaFlask, "FFFFFF"),
    arrow: await icon(fa.FaChevronRight, HEX.g3),
  };
  const circle = (s, img, x, y, d, fill, name) => {
    s.addShape(pres.shapes.OVAL, { x, y, w: d, h: d, fill: { color: fill }, line: { type: "none" }, objectName: name + " círculo" });
    const p = d * 0.25;
    s.addImage({ data: img, x: x + p, y: y + p, w: d - 2 * p, h: d - 2 * p, objectName: name + " ícono", altText: name });
  };
  const T = (s, text, o) => s.addText(text, Object.assign({ isTextBox: true, margin: 0, color: C.text1, fontSize: 14, valign: "top" }, o));
  const shadow = () => ({ type: "outer", color: "000000", opacity: 0.12, blur: 6, offset: 2, angle: 90 });

  // ---------- 1. Portada ----------
  pres.addSection({ title: "Apertura" });
  let s = pres.addSlide({ masterName: "PORTADA", sectionTitle: "Apertura" });
  s.addText("Captura de datos y Tablero de Reporte Diario", { placeholder: "title" });
  s.addText("Prueba de campo · Tratamiento químico CPF-2 Rubiales", { placeholder: "body" });
  s.addShape(pres.shapes.RECTANGLE, { x: 0.8, y: 1.45, w: 0.9, h: 0.12, fill: { color: C.accent1 }, line: { type: "none" }, objectName: "marca" });
  T(s, "Power Apps → SharePoint → Power BI", { x: 0.8, y: 5.3, w: 7, h: 0.4, fontSize: 16, color: C.background1, bold: true });
  T(s, "Equipo de liderazgo · Diciembre 2026", { x: 0.8, y: 5.75, w: 7, h: 0.4, fontSize: 14, color: C.accent3 });
  circle(s, ic.mobile, 10.6, 1.6, 1.3, HEX.red, "Captura");
  circle(s, ic.db, 10.6, 3.2, 1.3, HEX.g4, "Datos");
  circle(s, ic.chart, 10.6, 4.8, 1.3, HEX.red, "Tablero");
  s.addNotes("Objetivo: presentar cómo se captura la información de campo y cómo se convierte en el tablero de reporte diario de la prueba.");

  // ---------- 2. Resumen ejecutivo ----------
  pres.addSection({ title: "Resumen" });
  s = pres.addSlide({ masterName: "CONTENIDO", sectionTitle: "Resumen" });
  s.addText("Una sola fuente de datos: del campo al tablero cada día", { placeholder: "title" });
  const stats = [["16", "secciones de captura digital (A–P)"], ["21", "trenes de retrolavado monitoreados"], ["3", "campañas históricas como línea base"], ["< 24 h", "del dato de campo al tablero"]];
  stats.forEach(([n, l], i) => {
    const x = 0.6 + i * 3.1;
    s.addShape(pres.shapes.RECTANGLE, { x, y: 1.5, w: 2.8, h: 2.1, fill: { color: C.background2 }, line: { type: "none" }, objectName: "kpi " + i });
    T(s, n, { x: x + 0.25, y: 1.7, w: 2.4, h: 1.0, fontSize: 48, bold: true, color: C.accent1, valign: "middle" });
    T(s, l, { x: x + 0.25, y: 2.75, w: 2.4, h: 0.7, fontSize: 14, color: C.text2 });
  });
  const pts = [
    ["Captura estandarizada", "El formato en papel se reemplaza por una app con validación y novedades por sección."],
    ["Visibilidad diaria", "KPIs de crudo y agua (BSW, fiscalización, G&A, SST, NTU) contra la meta del contrato."],
    ["Alertas tempranas", "Cada punto se compara con el comportamiento histórico (P10–P90) para detectar desvíos."],
  ];
  pts.forEach(([h, d], i) => {
    const y = 4.1 + i * 0.9;
    circle(s, ic.check, 0.6, y, 0.6, HEX.red, h);
    T(s, h, { x: 1.4, y, w: 3.2, h: 0.6, fontSize: 16, bold: true, valign: "middle" });
    T(s, d, { x: 4.6, y, w: 8.1, h: 0.6, fontSize: 14, color: C.text2, valign: "middle" });
  });

  // ---------- 3. Flujo de trabajo ----------
  pres.addSection({ title: "Flujo de datos" });
  s = pres.addSlide({ masterName: "CONTENIDO", sectionTitle: "Flujo de datos" });
  s.addText("Flujo de trabajo: del ingreso del usuario al tablero", { placeholder: "title" });
  const steps = [
    [ic.user, "1 · Ingreso", "Personal técnico entra a Power Apps “Captura Rubiales” con su SAP"],
    [ic.pen, "2 · Captura", "Fecha, analista y 16 secciones A–P con novedades → Guardar"],
    [ic.db, "3 · Almacén", "Registros en tablas del sitio SharePoint del proyecto"],
    [ic.cogs, "4 · Procesamiento", "Power BI: limpieza, modelo, KPIs, línea base y alertas"],
    [ic.eye, "5 · Visualización", "Tablero publicado en SharePoint para el personal autorizado"],
  ];
  const sw = 2.2, gap = 0.275;
  steps.forEach(([img, h, d], i) => {
    const x = 0.6 + i * (sw + gap);
    const fill = i === 4 ? C.accent1 : C.background2;
    s.addShape(pres.shapes.RECTANGLE, { x, y: 1.45, w: sw, h: 2.75, fill: { color: fill }, line: { type: "none" }, shadow: shadow(), objectName: "paso " + (i + 1) });
    circle(s, img, x + 0.75, 1.65, 0.7, i === 4 ? HEX.black : (i < 2 ? HEX.red : HEX.g4), h);
    T(s, h, { x: x + 0.15, y: 2.5, w: sw - 0.3, h: 0.4, fontSize: 15, bold: true, align: "center", color: i === 4 ? C.background1 : C.text1 });
    T(s, d, { x: x + 0.15, y: 2.95, w: sw - 0.3, h: 1.15, fontSize: 12, align: "center", color: i === 4 ? C.background1 : C.text2 });
    if (i < 4) s.addImage({ data: ic.arrow, x: x + sw + 0.02, y: 2.68, w: 0.23, h: 0.23, objectName: "flecha " + i, altText: "siguiente" });
  });
  // franja de sistemas
  [["Power Apps", 0, 2], ["SharePoint", 2, 1], ["Power BI", 3, 2]].forEach(([t, a, n]) => {
    const x = 0.6 + a * (sw + gap), w = n * sw + (n - 1) * gap;
    s.addShape(pres.shapes.RECTANGLE, { x, y: 4.35, w, h: 0.35, fill: { color: HEX.black }, line: { type: "none" }, objectName: "sistema " + t });
    T(s, t, { x, y: 4.35, w, h: 0.35, fontSize: 12, bold: true, color: C.background1, align: "center", valign: "middle" });
  });
  // Accesos
  const acc = [
    [ic.pen, "Personal técnico", "Solo tendrá acceso a INGRESO DE DATOS en Power Apps. No visualiza ni modifica el tablero.", HEX.red],
    [ic.lock, "Personal autorizado", "Solo el personal autorizado tendrá acceso a la VISUALIZACIÓN DEL TABLERO en Power BI / SharePoint.", HEX.black],
  ];
  acc.forEach(([img, h, d, col], i) => {
    const x = 0.6 + i * 6.15;
    s.addShape(pres.shapes.RECTANGLE, { x, y: 4.95, w: 5.95, h: 1.75, fill: { color: C.background1 }, line: { color: col, width: 1.5 }, objectName: "acceso " + h });
    circle(s, img, x + 0.25, 5.2, 0.8, col, h);
    T(s, h, { x: x + 1.3, y: 5.15, w: 4.4, h: 0.4, fontSize: 18, bold: true, color: i ? C.text1 : C.accent1 });
    T(s, d, { x: x + 1.3, y: 5.6, w: 4.45, h: 0.95, fontSize: 14, color: C.text2 });
  });
  s.addNotes("Mensaje clave: separación de roles. Quien captura no ve el tablero; quien ve el tablero no captura. Todo queda en un solo repositorio en SharePoint, con trazabilidad por usuario SAP, fecha y analista.");

  // ---------- 4. Power App ----------
  pres.addSection({ title: "Captura" });
  s = pres.addSlide({ masterName: "CONTENIDO", sectionTitle: "Captura" });
  s.addText("Captura en campo: Power Apps “Captura Rubiales”", { placeholder: "title" });
  const shots = [["9.png", "Inicio: fecha, analista y avance del día"], ["10.png", "A · Tanques: BSW, API, estado, fiscalización"], ["11.png", "I · Perfil de crudo: tope y medio por tanque"]];
  shots.forEach(([f, cap], i) => {
    const h = 4.6, w = h * 426 / 780, x = 0.6 + i * 2.85;
    s.addImage({ path: path.join(IMG, f), x, y: 1.4, w, h, shadow: shadow(), objectName: "pantalla " + f, altText: cap });
    T(s, cap, { x, y: 6.1, w: 2.6, h: 0.6, fontSize: 11, color: C.accent4 });
  });
  const grp = [
    ["A–H", "Reporte diario", "Tanques · Niveles · Bodega · Producción · PPM objetivo · Reboses · Calidad de agua · Retrolavados (trenes 1–21)"],
    ["I–N", "Prueba de campo", "Perfil de crudo · Interfases TK · Perfil skim · Interfases skim · Skim E/S · Drenajes"],
    ["O–P", "Equipos", "FWKO y tratadores: nivel de emulsión, temperatura y tiempo de residencia"],
  ];
  grp.forEach(([k, h, d], i) => {
    const y = 1.4 + i * 1.45;
    s.addShape(pres.shapes.RECTANGLE, { x: 9.1, y, w: 0.95, h: 1.25, fill: { color: i === 1 ? C.accent1 : C.text1 }, line: { type: "none" }, objectName: "grupo " + k });
    T(s, k, { x: 9.1, y, w: 0.95, h: 1.25, fontSize: 18, bold: true, color: C.background1, align: "center", valign: "middle" });
    T(s, h, { x: 10.2, y, w: 2.5, h: 0.35, fontSize: 15, bold: true });
    T(s, d, { x: 10.2, y: y + 0.38, w: 2.55, h: 0.9, fontSize: 11, color: C.text2 });
  });
  T(s, "Cada sección incluye un campo de Novedades para registrar lo observado.", { x: 9.1, y: 5.85, w: 3.65, h: 0.7, fontSize: 12, italic: true, color: C.accent1 });

  // ---------- 5. Tablero ----------
  pres.addSection({ title: "Tablero" });
  s = pres.addSlide({ masterName: "CONTENIDO", sectionTitle: "Tablero" });
  s.addText("Tablero de reporte diario: de la planta al detalle en un clic", { placeholder: "title" });
  s.addImage({ path: path.join(PBI, "captura_SCADA_Crudo.png"), x: 0.6, y: 1.4, w: 7.6, h: 7.6 * 9 / 16, shadow: shadow(), objectName: "captura tablero", altText: "Página SCADA de crudo del tablero" });
  T(s, "Vista SCADA de crudo: tanques, BSW y estado de fiscalización", { x: 0.6, y: 5.8, w: 7.6, h: 0.3, fontSize: 11, color: C.accent4 });
  const pages = [
    ["Reporte diario", "Resumen del día, KPIs y novedades"],
    ["SCADA", "Planta, crudo, agua, retrolavados 1–21 e inventario de químicos"],
    ["Análisis", "Crudo, agua, inventarios, perfiles de tanques y skims"],
    ["Histórico y prueba", "Línea base 2020 · 2022 · 2026 vs prueba"],
    ["Alertas", "Desvíos frente al comportamiento histórico"],
  ];
  pages.forEach(([h, d], i) => {
    const y = 1.4 + i * 0.95;
    s.addShape(pres.shapes.RECTANGLE, { x: 8.6, y, w: 4.1, h: 0.8, fill: { color: i >= 3 ? "FBE5E5" : C.background2 }, line: { type: "none" }, objectName: "página " + h });
    T(s, h, { x: 8.8, y: y + 0.08, w: 3.8, h: 0.3, fontSize: 14, bold: true, color: i >= 3 ? C.accent1 : C.text1 });
    T(s, d, { x: 8.8, y: y + 0.4, w: 3.8, h: 0.35, fontSize: 11, color: C.text2 });
  });
  T(s, [{ text: "Publicado en: ", options: { bold: true } }, { text: "sitio SharePoint “Reporte Diario Campo Rubiales”", options: { hyperlink: { url: "https://halliburton.sharepoint.com/sites/ReporteDiarioCampoRubiales/SitePages/Home.aspx" } } }], { x: 0.6, y: 6.25, w: 12.1, h: 0.4, fontSize: 12, color: C.text2 });

  // ---------- 6. KPIs y alertas ----------
  pres.addSection({ title: "Control" });
  s = pres.addSlide({ masterName: "CONTENIDO", sectionTitle: "Control" });
  s.addText("KPIs del contrato y niveles de alerta", { placeholder: "title" });
  const hdr = (t) => ({ text: t, options: { bold: true, color: "FFFFFF", fill: { color: HEX.black } } });
  const rows = [
    [hdr("Corriente"), hdr("Indicador"), hdr("Meta")],
    ["Crudo", "BSW en tanque", "≤ 0,5 %"],
    ["Crudo", "Tiempo de fiscalización", "≤ 12 h"],
    ["Agua a vertimiento", "Grasas y aceites / SST", "≤ 1 / ≤ 5 ppm"],
    ["Agua a inyección", "Grasas y aceites / SST", "≤ 5 / ≤ 5 ppm"],
    ["Agua a inyección", "Turbidez", "≤ 50 NTU"],
  ];
  s.addTable(rows, { x: 0.6, y: 1.5, w: 6.2, colW: [2.0, 2.6, 1.6], fontSize: 14, color: HEX.black, border: { type: "solid", pt: 0.5, color: HEX.g2 }, rowH: 0.55, valign: "middle", margin: 0.08 });
  T(s, "Semáforo por punto de muestreo y día", { x: 7.3, y: 1.5, w: 5.4, h: 0.4, fontSize: 16, bold: true });
  const lv = [
    ["Crítico", "Fuera de meta y sobre el P90 histórico, o 3 días seguidos en alerta", "990000"],
    ["Alerta", "Fuera de meta o fuera de la banda histórica", HEX.red],
    ["Similar", "Dentro de la banda histórica P10–P90", HEX.g4],
    ["Mejor", "Mejor que el comportamiento histórico", HEX.black],
  ];
  lv.forEach(([h, d, col], i) => {
    const y = 2.05 + i * 0.95;
    s.addShape(pres.shapes.OVAL, { x: 7.3, y: y + 0.1, w: 0.55, h: 0.55, fill: { color: col }, line: { type: "none" }, objectName: "nivel " + h });
    T(s, h, { x: 8.05, y, w: 4.6, h: 0.35, fontSize: 15, bold: true });
    T(s, d, { x: 8.05, y: y + 0.37, w: 4.65, h: 0.5, fontSize: 12, color: C.text2 });
  });
  T(s, "Cada alerta muestra además el “día análogo” histórico más parecido y qué pasó al día siguiente.", { x: 0.6, y: 5.3, w: 6.2, h: 0.8, fontSize: 14, italic: true, color: C.accent1 });

  // ---------- 7. Línea base ----------
  pres.addSection({ title: "Línea base" });
  s = pres.addSlide({ masterName: "CONTENIDO", sectionTitle: "Línea base" });
  s.addText("Línea base: la prueba se mide contra su propio pasado", { placeholder: "title" });
  s.addChart(pres.charts.BAR, [{ name: "Días-punto", labels: ["Mejor", "Similar", "Alerta", "Crítico"], values: [14, 1390, 144, 42] }], {
    x: 0.6, y: 1.4, w: 6.6, h: 4.6, barDir: "bar",
    showTitle: true, title: "Validación retrospectiva (oct–nov 2026): días-punto por nivel", titleFontSize: 14, titleColor: HEX.black, titleFontFace: "+mn-lt",
    chartColors: [HEX.black, HEX.g4, HEX.red, "990000"], showValue: true, dataLabelPosition: "outEnd", dataLabelFontSize: 12, dataLabelColor: HEX.black, dataLabelFontFace: "+mn-lt",
    catAxisLabelColor: HEX.black, catAxisLabelFontSize: 12, catAxisLabelFontFace: "+mn-lt", valAxisHidden: true,
    valGridLine: { style: "none" }, catGridLine: { style: "none" }, showLegend: false, catAxisOrientation: "maxMin",
  });
  T(s, "1.590 combinaciones día-punto evaluadas · 186 (12 %) marcadas para revisión", { x: 0.6, y: 6.1, w: 6.6, h: 0.5, fontSize: 12, color: C.accent4 });
  const per = [["2020", "Química histórica y reboses"], ["2022", "Prueba Alberta"], ["2026", "Operación previa a la prueba"], ["Prueba", "Datos diarios desde Power Apps"]];
  per.forEach(([y0, d], i) => {
    const y = 1.45 + i * 0.85;
    circle(s, i === 3 ? ic.flask : ic.hist, 7.7, y, 0.6, i === 3 ? HEX.red : HEX.g4, y0);
    T(s, y0, { x: 8.5, y, w: 1.3, h: 0.6, fontSize: 18, bold: true, valign: "middle", color: i === 3 ? C.accent1 : C.text1 });
    T(s, d, { x: 9.8, y, w: 2.9, h: 0.6, fontSize: 14, color: C.text2, valign: "middle" });
  });
  T(s, "Bandas P10–P50–P90 por punto y variable; la prueba se superpone en la misma escala de fechas para comparar campañas.", { x: 7.7, y: 4.95, w: 5.0, h: 1.1, fontSize: 14, color: C.text1 });

  // ---------- 8. Gobierno y próximos pasos ----------
  pres.addSection({ title: "Cierre" });
  s = pres.addSlide({ masterName: "CIERRE", sectionTitle: "Cierre" });
  s.addText("Gobierno de datos y próximos pasos", { placeholder: "title" });
  const gov = [
    [ic.user, "Trazabilidad", "Cada registro queda con usuario SAP, fecha y analista"],
    [ic.lock, "Roles separados", "Técnicos: ingreso de datos · Autorizados: visualización del tablero"],
    [ic.db, "Fuente única", "Un solo repositorio en SharePoint; sin hojas paralelas"],
  ];
  gov.forEach(([img, h, d], i) => {
    const y = 1.5 + i * 1.5;
    circle(s, img, 0.6, y, 0.9, HEX.red, h);
    T(s, h, { x: 1.75, y: y + 0.02, w: 4.4, h: 0.4, fontSize: 18, bold: true, color: C.background1 });
    T(s, d, { x: 1.75, y: y + 0.45, w: 4.4, h: 0.8, fontSize: 14, color: C.accent3 });
  });
  s.addShape(pres.shapes.RECTANGLE, { x: 6.8, y: 1.5, w: 5.9, h: 4.95, fill: { color: "3A3637" }, line: { type: "none" }, objectName: "próximos pasos" });
  T(s, "Próximos pasos", { x: 7.1, y: 1.75, w: 5.3, h: 0.45, fontSize: 20, bold: true, color: C.background1 });
  const nx = [
    "Aprobar la lista de usuarios autorizados para ver el tablero",
    "Capacitar al personal técnico en la captura diaria",
    "Arrancar la captura diaria con el inicio de la prueba",
    "Revisión semanal de alertas con operaciones y el cliente",
    "Completar volúmenes útiles de FWKO y tratadores",
  ];
  s.addText(nx.map((t, i) => ({ text: t, options: { bullet: { type: "number" }, breakLine: i < nx.length - 1, paraSpaceAfter: 10 } })),
    { isTextBox: true, x: 7.1, y: 2.35, w: 5.35, h: 3.9, fontSize: 15, color: C.background1, valign: "top", margin: 0 });
  s.addText("Decisión solicitada: aprobar accesos y fecha de arranque", { isTextBox: true, x: 0.6, y: 6.1, w: 5.6, h: 0.45, fontSize: 15, bold: true, color: C.accent5, margin: 0 });

  await pres.writeFile({ fileName: OUT });
  await applyTheme(OUT, THEME);
  console.log("ok", OUT);
})();
