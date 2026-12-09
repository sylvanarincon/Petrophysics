"""Tablero HTML autónomo (Halliburton): 6 secciones de gerencia + SCADA de planta con selector de vista y periodo."""
import json, sys
import pandas as pd
import detail
D, OUT = sys.argv[1], sys.argv[2]
data = json.load(open(f"{D}/out/_proto_data.json", encoding="utf-8"))
secs = [("g1", "Crudo", "gx01crudo00000000001"), ("g2", "Agua", "gx02agua000000000001"), ("g3", "Retrolavados", "gx03retrolavados0001"),
        ("g4", "Inventarios", "gx04stockinventario1"), ("g5", "Tanqueos", "gx05tanqueos00000001"), ("g6", "Perfiles", "gx06perfiles00000001")]
for k, _, f in secs:
    data["screens"][k] = {"static": open(f"{D}/out/maqueta_{f}.svg", encoding="utf-8").read()}
vistas = [("planta", "1 · Planta CPF-2 · vista general"), ("crudo", "2 · Crudo"), ("agua", "3 · Agua"),
          ("retro", "4 · Retrolavados"), ("inventario", "5 · Inventario de química")]
T = {k: pd.read_csv(f"{D}/data/{k}.csv") for k in ["Historico_PPM", "Historico_PPM_Agua", "Reboses", "Calidad_Crudo", "Calidad_Agua", "Produccion_Agua", "Produccion_Crudo",
     "Retrolavados", "tPerfilCrudo", "tInterfasesTanques", "tInterfasesSkim", "tPerfilSkim", "tSkimES", "Registro_Diario", "Registro_Diario_Agua", "Dim_Puntos", "Dim_Puntos_Agua"]}
data["detail"] = detail.build(T)
js = json.dumps(data, ensure_ascii=False, separators=(",", ":"), allow_nan=False).replace("</", "<\\/")
btns = "".join(f'<button data-s="{k}" aria-pressed="{str(k == "g1").lower()}">{n}</button>' for k, n, _ in secs)
opts = "".join(f'<option value="{k}">{n}</option>' for k, n in vistas)
html = f"""<!doctype html>
<html lang="es"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>Rubiales CPF-2 · Tratamiento químico</title>
<style>
:root{{--red:#CC0000;--ink:#231F20;--dim:#6D6E71;--line:#D1D3D4;--bg:#F4F4F4;--panel:#FFFFFF}}
*{{box-sizing:border-box;min-width:0}}
body{{margin:0;background:var(--bg);color:var(--ink);font:15px/1.5 "Segoe UI",Arial,sans-serif}}
[hidden]{{display:none!important}}
header{{background:#fff;border-bottom:4px solid var(--red);padding:14px max(3vw,16px)}}
.brand{{display:flex;align-items:center;gap:14px;flex-wrap:wrap}}
.logo{{background:var(--red);color:#fff;font-weight:800;letter-spacing:.12em;padding:6px 12px;font-size:14px}}
h1{{margin:0;font-size:clamp(20px,2.4vw,30px);letter-spacing:-.01em}}
.sub{{color:var(--dim);margin:2px 0 0}}
main{{padding:14px max(3vw,16px) 28px}}
.bar{{display:flex;flex-wrap:wrap;gap:10px 18px;align-items:center;margin-bottom:12px}}
.lab{{font-size:12px;font-weight:700;color:var(--dim);text-transform:uppercase;letter-spacing:.08em}}
.seg{{display:flex;flex-wrap:wrap;border:1px solid var(--line);border-radius:6px;overflow:hidden;background:#fff}}
.seg button{{border:0;background:#fff;color:var(--ink);font:600 14px "Segoe UI",Arial;padding:9px 14px;min-height:40px;cursor:pointer;border-right:1px solid var(--line)}}
.seg button:last-child{{border-right:0}}
.seg button[aria-pressed=true]{{background:var(--red);color:#fff}}
.seg button:hover{{background:#f8e5e5}} .seg button[aria-pressed=true]:hover{{background:#a80000}}
select,.ib{{font:14px "Segoe UI",Arial;min-height:40px;border:1px solid var(--line);border-radius:6px;background:#fff;color:var(--ink);padding:0 10px}}
.ib{{cursor:pointer;font-weight:600}} .ib:hover{{border-color:var(--red)}}
.screen{{background:#fff;border:1px solid var(--line);border-radius:8px;overflow-x:auto}}
.screen svg{{display:block;width:100%;height:auto;min-width:900px}}
.note{{color:var(--dim);font-size:13px;margin:8px 0 0}}
.det{{margin-top:14px;background:#fff;border:1px solid var(--line);border-radius:8px;padding:14px 16px}}
.det h2{{margin:0 0 4px;font-size:20px}} .det .hint{{color:var(--dim);margin:0 0 12px;font-size:13px}}
.dhead{{display:flex;flex-wrap:wrap;gap:10px 16px;align-items:center;justify-content:space-between;margin-bottom:10px}}
.kp{{display:grid;grid-template-columns:repeat(auto-fit,minmax(170px,1fr));gap:10px;margin-bottom:12px}}
.k{{border:1px solid var(--line);border-left:5px solid #A7A9AC;border-radius:6px;padding:8px 12px}}
.k.ok{{border-left-color:#2E8540}} .k.warn{{border-left-color:#F2A900}} .k.alm{{border-left-color:#CC0000}}
.k b{{display:block;font-size:22px}} .k span{{color:var(--dim);font-size:12px}}
.cg{{display:grid;grid-template-columns:repeat(auto-fit,minmax(min(100%,520px),1fr));gap:12px}}
.cc{{border:1px solid var(--line);border-radius:6px;padding:8px 10px}} .cc h3{{margin:0 0 4px;font-size:14px}}
.cc svg{{width:100%;height:230px;display:block}}
.screen rect.hot:hover{{stroke:#CC0000;stroke-width:2;stroke-dasharray:4 3;fill:rgba(204,0,0,.05)}} .off{{padding:30px;text-align:center;color:var(--dim);font-size:16px}}
@media (prefers-reduced-motion:reduce){{.screen svg *{{animation:none!important}}}}
</style></head><body>
<header><div class="brand"><span class="logo">HALLIBURTON</span><div><h1>Prueba de campo Rubiales · CPF-2</h1>
<p class="sub">Tratamiento químico de deshidratación de crudo y tratamiento de agua</p></div></div></header>
<main>
<div class="bar"><span class="lab">Gerencia</span><div class="seg" id="gseg">{btns}</div></div>
<div class="bar"><span class="lab">SCADA</span>
<select id="vista" aria-label="Vista de planta"><option value="">Vista de planta…</option>{opts}</select>
<span id="perwrap" style="display:contents"><button class="ib" id="prev" aria-label="Día anterior">◀</button>
<select id="per" aria-label="Periodo"></select><button class="ib" id="next" aria-label="Día siguiente">▶</button>
<button class="ib" id="play">Reproducir días</button></span></div>
<div class="screen" id="screen"></div>
<p class="note" id="nota"></p>
<section class="det" id="det" hidden><div class="dhead"><div><h2 id="dtit">Análisis por equipo</h2>
<p class="hint">Haga clic en un equipo del diagrama (o elíjalo en la lista) para ver sus indicadores y gráficas (fase Prueba, por día). Líneas punteadas = KPI.</p></div>
<label><span class="lab">Equipo&nbsp;</span><select id="equipo" aria-label="Equipo"></select></label></div>
<div class="kp" id="dk"></div><div class="cg" id="dc"></div></section>
</main>
<script>const DATA = {js};</script>
<script>
{{
const scr = document.getElementById('screen'), sel = document.getElementById('per'), vis = document.getElementById('vista'), play = document.getElementById('play'), nota = document.getElementById('nota');
const st = {{screen: 'g1', period: 'prueba', timer: null}};
const esc = s => String(s).replace(/[&<>"']/g, c => ({{'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}})[c]);
sel.innerHTML = DATA.periods.map(p => '<option value="' + esc(p[0]) + '">' + esc(p[1]) + '</option>').join('');
sel.value = 'prueba';
let draw = () => {{
  const s = DATA.screens[st.screen];
  const scada = !s.static;
  document.getElementById('perwrap').hidden = !scada;
  if (!scada) {{ scr.innerHTML = s.static; nota.textContent = 'Sección de gerencia · fase Prueba (01/10 – 18/11/2026). En Power BI estas gráficas responden a los segmentadores.'; return; }}
  const map = s.maps[st.period] || {{}};
  scr.innerHTML = s.tpl.replace(/\\{{\\{{([vcn]):(\\w+)\\}}\\}}/g, m => esc(map[m] ?? '—'));
  nota.textContent = 'Vista SCADA · ' + sel.options[sel.selectedIndex].text + '. Elija otra vista de planta o recorra los días con ◀ ▶.';
}};
const pick = k => {{
  st.screen = k;
  document.querySelectorAll('#gseg button').forEach(b => b.setAttribute('aria-pressed', b.dataset.s === k));
  if (k.startsWith('g')) vis.value = ''; else vis.value = k;
  draw();
}};
const stop = () => {{ clearInterval(st.timer); st.timer = null; play.textContent = 'Reproducir días'; }};
const step = d => {{
  const first = DATA.periods.findIndex(p => /^\\d{{4}}-/.test(p[0]));
  let i = sel.selectedIndex + d;
  if (i < first) i = d > 0 ? first : sel.options.length - 1;
  if (i >= sel.options.length) i = first;
  sel.selectedIndex = i; st.period = sel.value; draw();
}};
document.querySelectorAll('#gseg button').forEach(b => b.onclick = () => {{ stop(); pick(b.dataset.s); }});
vis.onchange = () => {{ if (vis.value) pick(vis.value); }};
sel.onchange = () => {{ stop(); st.period = sel.value; draw(); }};
document.getElementById('prev').onclick = () => {{ stop(); step(-1); }};
document.getElementById('next').onclick = () => {{ stop(); step(1); }};
play.onclick = () => {{ if (st.timer) return stop(); play.textContent = 'Pausa'; step(1); st.timer = setInterval(() => step(1), 900); }};
draw();
const PAL = ['#CC0000','#231F20','#A7A9AC','#F2A900','#7F0000','#6D6E71','#E06666','#3C3C3C'];
const eq = document.getElementById('equipo'), det = document.getElementById('det');
const fmt = v => v === null || v === undefined ? '—' : (typeof v === 'number' ? v.toLocaleString('es-CO', {{maximumFractionDigits: Math.abs(v) < 10 ? 2 : (Math.abs(v) < 1000 ? 1 : 0)}}) : esc(v));
const chart = c => {{
  const W = 560, H = 230, L = 46, R = 10, Tp = 26, B = 34, w = W - L - R, h = H - Tp - B;
  const vals = c.s.flatMap(s => s.v).filter(v => v !== null && (!c.log || v > 0)).concat(c.kpi.map(k => k[0]));
  if (!vals.length) return '<svg viewBox="0 0 560 230"><text x="280" y="120" text-anchor="middle" fill="#6D6E71">Sin datos en el periodo</text></svg>';
  let lo = c.log ? Math.min(...vals) / 1.5 : Math.min(0, ...vals), hi = Math.max(...vals) * 1.12;
  const yv = v => c.log ? Tp + h - h * (Math.log10(v) - Math.log10(lo)) / (Math.log10(hi) - Math.log10(lo)) : Tp + h - h * (v - lo) / (hi - lo || 1);
  const n = c.x.length, xs = i => L + (n <= 1 ? w / 2 : (c.type === 'bar' ? (i + .5) * w / n : i * w / (n - 1)));
  let s = '<svg viewBox="0 0 560 230" role="img">';
  const ticks = c.log ? [0.01,0.1,1,10,100,1000,10000].filter(t => t >= lo && t <= hi) : [0,1,2,3,4].map(i => lo + (hi - lo) * i / 4);
  ticks.forEach(t => {{ const y = yv(t); s += `<line x1="${{L}}" x2="${{W-R}}" y1="${{y}}" y2="${{y}}" stroke="#E6E6E6"/><text x="${{L-6}}" y="${{y+4}}" font-size="10" text-anchor="end" fill="#6D6E71">${{fmt(+t.toPrecision(3))}}</text>`; }});
  const step = Math.max(1, Math.ceil(n / 8));
  c.x.forEach((x, i) => {{ if (i % step === 0) s += `<text x="${{xs(i)}}" y="${{H-12}}" font-size="10" text-anchor="middle" fill="#6D6E71">${{esc(String(x).length > 10 ? String(x).slice(5) : String(x))}}</text>`; }});
  c.s.forEach((se, j) => {{
    const col = PAL[j % PAL.length];
    if (c.type === 'bar') {{
      const bw = w / n / (c.s.length + .5);
      se.v.forEach((v, i) => {{ if (v === null) return; const y = yv(Math.max(v, c.log ? lo : 0)), y0 = yv(c.log ? lo : Math.max(lo, 0)); s += `<rect x="${{xs(i) - (c.s.length * bw) / 2 + j * bw}}" y="${{Math.min(y, y0)}}" width="${{bw * .9}}" height="${{Math.abs(y0 - y)}}" fill="${{col}}"><title>${{esc(c.x[i])}}: ${{fmt(v)}}</title></rect>`; }});
    }} else {{
      let d = '', pen = false;
      se.v.forEach((v, i) => {{ if (v === null || (c.log && v <= 0)) {{ pen = false; return; }} d += (pen ? 'L' : 'M') + xs(i).toFixed(1) + ' ' + yv(v).toFixed(1) + ' '; pen = true; }});
      s += `<path d="${{d}}" fill="none" stroke="${{col}}" stroke-width="2"/>`;
      se.v.forEach((v, i) => {{ if (v !== null && (!c.log || v > 0) && n < 80) s += `<circle cx="${{xs(i)}}" cy="${{yv(v)}}" r="2.5" fill="${{col}}"><title>${{esc(c.x[i])}}: ${{fmt(v)}}</title></circle>`; }});
    }}
    s += `<rect x="${{L + j * 120}}" y="6" width="10" height="10" fill="${{col}}"/><text x="${{L + 14 + j * 120}}" y="15" font-size="11" fill="#231F20">${{esc(se.n)}}</text>`;
  }});
  c.kpi.forEach(k => {{ const y = yv(k[0]); s += `<line x1="${{L}}" x2="${{W-R}}" y1="${{y}}" y2="${{y}}" stroke="#CC0000" stroke-dasharray="6 4"/><text x="${{W-R}}" y="${{y-4}}" font-size="10" text-anchor="end" fill="#CC0000">${{esc(k[1])}}</text>`; }});
  return s + '</svg>';
}};
const showDet = () => {{
  const view = DATA.detail[st.screen];
  if (!view) {{ det.hidden = true; return; }}
  det.hidden = false;
  const keys = Object.keys(view);
  if (eq.dataset.view !== st.screen) {{ eq.innerHTML = keys.map(k => '<option>' + esc(k) + '</option>').join(''); eq.dataset.view = st.screen; }}
  const d = view[eq.value] || view[keys[0]];
  document.getElementById('dtit').textContent = 'Análisis · ' + eq.value;
  scr.querySelectorAll('rect.hot').forEach(r => r.classList.toggle('hl', r.dataset.eq === eq.value));
  if (d.off) {{ document.getElementById('dk').innerHTML = ''; document.getElementById('dc').innerHTML = '<div class="off">' + esc(d.off) + '</div>'; return; }}
  document.getElementById('dk').innerHTML = d.kpis.map(k => `<div class="k ${{esc(k[3])}}"><span>${{esc(k[0])}}</span><b>${{fmt(k[1])}} <span>${{esc(k[2])}}</span></b></div>`).join('');
  document.getElementById('dc').innerHTML = d.charts.map(c => `<div class="cc"><h3>${{esc(c.t)}}</h3>${{chart(c)}}</div>`).join('');
}};
eq.onchange = showDet;
const _draw = draw;
draw = () => {{
  _draw();
  scr.querySelectorAll('rect.hot').forEach(r => {{
    const t = document.createElementNS('http://www.w3.org/2000/svg', 'title'); t.textContent = 'Ver análisis de ' + r.dataset.eq; r.appendChild(t);
    r.addEventListener('click', () => {{
      if ([...eq.options].some(o => o.value === r.dataset.eq)) {{ eq.value = r.dataset.eq; showDet(); document.getElementById('det').scrollIntoView({{behavior: 'smooth', block: 'start'}}); }}
    }});
  }});
  showDet();
}};
showDet();
}}
</script></body></html>
"""
open(OUT, "w", encoding="utf-8").write(html)
print(len(html))
