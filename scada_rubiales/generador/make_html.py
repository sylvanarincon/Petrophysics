"""Tablero HTML autónomo (Halliburton): 6 secciones de gerencia + SCADA de planta con selector de vista y periodo."""
import json, sys
D, OUT = sys.argv[1], sys.argv[2]
data = json.load(open(f"{D}/out/_proto_data.json", encoding="utf-8"))
secs = [("g1", "Crudo", "gx01crudo00000000001"), ("g2", "Agua", "gx02agua000000000001"), ("g3", "Retrolavados", "gx03retrolavados0001"),
        ("g4", "Inventarios", "gx04stockinventario1"), ("g5", "Tanqueos", "gx05tanqueos00000001"), ("g6", "Perfiles", "gx06perfiles00000001")]
for k, _, f in secs:
    data["screens"][k] = {"static": open(f"{D}/out/maqueta_{f}.svg", encoding="utf-8").read()}
vistas = [("balance", "1 · Planta CPF-2 y balance de materia y energía"), ("crudo", "2 · Crudo"), ("agua", "3 · Agua"),
          ("retro", "4 · Retrolavados"), ("inventario", "5 · Inventario de química")]
js = json.dumps(data, ensure_ascii=False, separators=(",", ":")).replace("</", "<\\/")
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
</main>
<script>const DATA = {js};</script>
<script>
{{
const scr = document.getElementById('screen'), sel = document.getElementById('per'), vis = document.getElementById('vista'), play = document.getElementById('play'), nota = document.getElementById('nota');
const st = {{screen: 'g1', period: 'prueba', timer: null}};
const esc = s => String(s).replace(/[&<>"']/g, c => ({{'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}})[c]);
sel.innerHTML = DATA.periods.map(p => '<option value="' + esc(p[0]) + '">' + esc(p[1]) + '</option>').join('');
sel.value = 'prueba';
const draw = () => {{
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
}}
</script></body></html>
"""
open(OUT, "w", encoding="utf-8").write(html)
print(len(html))
