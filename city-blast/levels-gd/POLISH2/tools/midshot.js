#!/usr/bin/env node
/* POLISH2: a mid-collapse shot (does the dress ride its members down?). Scripted TNT on the lowest upright members (as PERF-1124/physprof.js), n steps, screenshot.
 *   NODE_PATH=/opt/node22/lib/node_modules BLAST_LIBS=<libs> flock /dev/shm/chrome.lock node midshot.js <game.html> <slots csv> <outdir> [steps=110] */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const LIB = process.env.BLAST_LIBS, [FILE, SLOTS, OUT, STEPS] = process.argv.slice(2);
(async () => {
  fs.mkdirSync(OUT, { recursive: true });
  const browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  const ctx = await browser.newContext({ viewport: { width: 393, height: 852 }, deviceScaleFactor: 1 });
  const p = await ctx.newPage(); const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(path.join(LIB, 'three.min.js')), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(path.join(LIB, 'rapier3d-compat-0.19.3/rapier.mjs')), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  await p.goto('file://' + path.resolve(FILE) + '?studio=0');
  await p.waitForFunction(() => window.__blast && window.__blast.test, null, { timeout: 90000 });
  for (const slot of SLOTS.split(',').map(Number)) {
    const r = await p.evaluate(([li, n]) => { const B = window.__blast, T = B.test; T.play(li, 1); T.step(30);
      const ms = B.members().filter(m => !m.keep && !m.prop && m.key !== 'glass' && m.key !== 'slab'); const y0 = Math.min(...ms.map(m => m.y)); const low = ms.filter(m => m.y < y0 + 1.5);
      low.forEach(m => T.charge('tnt', m.i, 0, 1, 0)); T.fire(); T.step(n); return { name: B.state().name, charges: low.length, pct: +B.state().pct.toFixed(3) }; }, [slot - 1, +(STEPS || 110)]);
    await p.waitForTimeout(1500);
    await p.screenshot({ path: path.join(OUT, 'L' + String(slot).padStart(2, '0') + '-mid.jpg'), type: 'jpeg', quality: 80 });
    console.log(JSON.stringify(Object.assign({ slot }, r)));
  }
  if (errs.length) console.log('errors', errs.slice(0, 3));
  await browser.close();
})().catch(e => { console.error(e); process.exit(1); });
