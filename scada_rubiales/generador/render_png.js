const { chromium } = require('playwright'); const fs = require('fs');
(async () => { const [svgp, out, w, h] = process.argv.slice(2);
  const b = await chromium.launch(); const p = await b.newPage({ viewport: { width: +w, height: +h }, deviceScaleFactor: 1.5 });
  const svg = fs.readFileSync(svgp, 'utf8');
  await p.setContent(`<html><body style="margin:0;background:#fff">${svg}</body></html>`);
  await p.evaluate(([w,h]) => { const s = document.querySelector('svg'); s.setAttribute('width', w); s.setAttribute('height', h); s.setAttribute('preserveAspectRatio','xMinYMin meet'); }, [+w, +h]);
  await p.screenshot({ path: out, clip: { x: 0, y: 0, width: +w, height: +h } }); await b.close(); })();
