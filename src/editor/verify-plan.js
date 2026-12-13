#!/usr/bin/env node
/* City Blast! level editor: is the plan the game? (13/12, Lead / Khai "an editor that draws wrong is not an editor")
 *   flock /dev/shm/chrome.lock timeout 1500 node editor/verify-plan.js [outDir]      (outDir: the build's, with index.html + game.html)
 * For every level: the editor page says what its plan draws (__editor.planShapes: building / protected outlines, barrels, pad edge,
 * street, back road, opening camera, buildings off the pad); a separate copy of the real game starts the same level (__blast.editor.play)
 * and reports what it built (__blast.editor.truth, __blast.frame.pad / padOut). Tolerance 0.5 m (pad-out 0.15 m: a member can settle 0.1 m between load and play, camera 0.06 rad).
 * Prints the table and writes <outDir>/verify-plan.txt; env SIDE="2,7,9" = side-by-side images (game straight down | editor plan)
 * into <outDir>/shots/plan-Lnn.png. Exit 1 when a level fails. */
'use strict';
const fs = require('fs'), path = require('path'), os = require('os');
const { chromium } = require('playwright');
const DIR = __dirname, OUT = path.resolve(process.argv[2] || path.join(DIR, 'out')), LIBS = process.env.BLAST_LIBS || path.join(DIR, '..', 'tools', 'libs');
const SIDE = (process.env.SIDE || '2,7,9').split(',').filter(Boolean).map(Number), TOL = 0.5, TOLP = 0.15, TOLY = 0.06;
const TMP = fs.mkdtempSync(path.join(os.tmpdir(), 'cb-plan-')), PREVIEW = path.join(TMP, 'preview.html');
fs.writeFileSync(PREVIEW, '<!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><style>body{margin:0}[hidden]{display:none!important}</style></head><body>' +
  fs.readFileSync(path.join(OUT, 'index.html'), 'utf8') + '</body></html>');
fs.mkdirSync(path.join(OUT, 'shots'), { recursive: true });
const route = async (p) => {
  await p.route(/fonts\.(googleapis|gstatic)\.com/, (r) => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, (r) => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'three.min.js')), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, (r) => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'rapier3d-compat-0.19.3/rapier.mjs')), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } })); };
const box = (a, b) => Math.max(Math.abs(a.x0 - b.x0), Math.abs(a.x1 - b.x1), Math.abs(a.z0 - b.z0), Math.abs(a.z1 - b.z1));
const angD = (a, b) => { let d = (a - b) % (2 * Math.PI); if (d > Math.PI) d -= 2 * Math.PI; if (d < -Math.PI) d += 2 * Math.PI; return Math.abs(d); };

(async () => {
  const b = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const ed = await (await b.newContext({ viewport: { width: 390, height: 844 } })).newPage(); await route(ed);
  await ed.addInitScript(() => { try { localStorage.setItem('cbEditorLang', 'en'); } catch (e) {} });
  await ed.goto('file://' + PREVIEW + '#layout'); await ed.waitForFunction(() => window.__editor);
  const N = await ed.evaluate(() => __editor.defaults.length);
  const gm = await (await b.newContext({ viewport: { width: 390, height: 844 } })).newPage(); await route(gm);
  gm.on('pageerror', (e) => console.log('  game pageerror', e.message));
  await gm.goto('file://' + path.join(OUT, 'game.html')); await gm.waitForFunction(() => window.__blast && window.__blast.editor, null, { timeout: 120000 });
  const rows = [], only = process.env.LV ? process.env.LV.split(',').map(Number) : null;
  for (let n = 1; n <= N; n++) {
    if (only && !only.includes(n)) continue;
    const E = await ed.evaluate((n) => __editor.planShapes(n), n);
    await gm.evaluate((k) => window.__blast.editor.play(k), n - 1); await gm.waitForTimeout(1300);
    const G = await gm.evaluate(() => { const T = window.__blast.editor.truth(), po = window.__blast.frame.padOut(), out = {};
      po.out.forEach((q) => { const id = window.__blast.editor.owner(q.i); out[id] = Math.max(out[id] || 0, q.over); }); T.padOut = out; return T; });
    let objs = 0, err = 0; const why = [];
    const chk = (e, what) => { objs++; if (!(e <= TOL)) why.push(what + ' ' + (isFinite(e) ? e.toFixed(2) + ' m' : 'missing')); if (isFinite(e)) err = Math.max(err, e); else err = Infinity; };
    Object.keys(G.parts).forEach((id) => chk(E.parts[id] ? box(E.parts[id], G.parts[id]) : Infinity, 'building ' + id));
    Object.keys(E.parts).forEach((id) => { if (!G.parts[id]) why.push('building ' + id + ' drawn, not built'); });
    Object.keys(G.keeps).forEach((i) => chk(E.keeps[i] ? box(E.keeps[i], G.keeps[i]) : Infinity, 'protected ' + i));
    if (E.tanks.length !== G.tanks.length) why.push('barrels ' + E.tanks.length + ' drawn / ' + G.tanks.length + ' built');
    G.tanks.forEach((t) => chk(Math.min(...E.tanks.map((u) => Math.hypot(u[0] - t[0], u[1] - t[1])), Infinity), 'barrel'));
    const pe = Math.max(...G.pad.edge.map((r, i) => Math.abs(r - E.edge[i]))); chk(pe, 'pad edge');
    if (G.street != null || E.street != null) chk(G.street == null || E.street == null ? Infinity : Math.abs(G.street - E.street), 'street');
    if (G.road && G.road.visible) chk(E.street == null ? Math.abs(E.road - G.road.z) : Infinity, 'back road');
    const yd = angD(E.yaw, G.yaw.cur); if (yd > TOLY) why.push('camera ' + yd.toFixed(3) + ' rad');
    let pmax = 0; const pid = new Set(Object.keys(G.padOut).concat(Object.keys(E.padOut)));
    pid.forEach((id) => { const d = Math.abs((G.padOut[id] || 0) - (E.padOut[id] || 0)); pmax = Math.max(pmax, d); if (d > TOLP) why.push('pad-out ' + id + ' ' + (E.padOut[id] || 0) + ' vs ' + (G.padOut[id] || 0)); });
    // the off-pad LIST must be the game's exactly: same buildings (and protected), none extra, none missing
    const fmt = (o) => Object.keys(o).sort().map((id) => id.replace(/^p/, '') + ' ' + o[id].toFixed(2)).join(', ') || '-';
    const listG = Object.keys(G.padOut).sort().join(','), listE = Object.keys(E.padOut).sort().join(','), same = listG === listE;
    if (!same) why.push('off-pad list: editor [' + fmt(E.padOut) + '] vs game [' + fmt(G.padOut) + ']');
    const outs = Object.keys(G.padOut).sort().map((id) => id.replace(/^p/, '') + ' ' + G.padOut[id].toFixed(2)).join(', ');
    const r = { n, name: G.yaw && (await gm.evaluate(() => window.__blast.state().name)), objs, err: isFinite(err) ? +err.toFixed(2) : 'inf', yaw: +yd.toFixed(3), pad: +pmax.toFixed(2), outs: outs || '-', eouts: fmt(E.padOut), same, ok: !why.length, why };
    rows.push(r); console.log(String(n).padStart(2) + ' ' + (r.ok ? 'PASS' : 'FAIL') + ' ' + r.name + ' · ' + objs + ' objects · max ' + r.err + ' m · camera ' + r.yaw + ' rad · off pad game: ' + r.outs + ' | editor: ' + r.eouts + (same ? ' (same list)' : ' (DIFFERENT)') + (why.length ? ' · ' + why.join('; ') : ''));
    if (SIDE.includes(n)) {
      const R = Math.max(36, Math.ceil(Math.max(...G.pad.edge) + 4));
      const g = await gm.evaluate((R) => window.__blast.editor.topView(R, 640), R), e = await ed.evaluate(([n, R]) => __editor.planImage(n, R, 640), [n, R]);
      const pg = await (await b.newContext({ viewport: { width: 1320, height: 720 } })).newPage();
      await pg.setContent('<body style="margin:0;background:#222;font:16px system-ui;color:#fff;display:flex;gap:16px;padding:12px"><div><div>Game, straight down (L' + n + ' ' + r.name + ')</div><img src="' + g + '" width="640"></div><div><div>Editor plan, same scale (' + (2 * R) + ' m square)</div><img src="' + e + '" width="640"></div></body>');
      const f = path.join(OUT, 'shots', 'plan-L' + String(n).padStart(2, '0') + '.png'); await pg.screenshot({ path: f }); await pg.context().close(); console.log('   shot ' + f);
      // the same plan as Khai sees it: phone 390 px, Vietnamese, the level opened in the editor
      const vi = await (await b.newContext({ viewport: { width: 390, height: 844 }, deviceScaleFactor: 2 })).newPage(); await route(vi);
      await vi.goto('file://' + PREVIEW + '#layout'); await vi.waitForFunction(() => window.__editor); await vi.evaluate((n) => __editor.open(n), n); await vi.waitForTimeout(500);
      await vi.locator('#plan').scrollIntoViewIfNeeded(); const f2 = path.join(OUT, 'shots', 'plan-L' + String(n).padStart(2, '0') + '-390.png'); await vi.screenshot({ path: f2 }); await vi.context().close(); console.log('   shot ' + f2);
    }
  }
  await b.close();
  const pass = rows.filter((r) => r.ok).length, txt = ['level | name | objects | max error (m) | camera (rad) | pad-out diff (m) | off the pad: game __blast.frame.padOut() | off the pad: editor | same list | result']
    .concat(rows.map((r) => [r.n, r.name, r.objs, r.err, r.yaw, r.pad, r.outs, r.eouts, r.same ? 'yes' : 'NO', r.ok ? 'pass' : 'FAIL: ' + r.why.join('; ')].join(' | '))).concat(['', pass + '/' + rows.length + ' levels pass']).join('\n');
  fs.writeFileSync(path.join(OUT, 'verify-plan.txt'), txt + '\n'); console.log('\n' + pass + '/' + rows.length + ' levels pass -> ' + path.join(OUT, 'verify-plan.txt'));
  process.exit(pass === rows.length ? 0 : 1);
})().catch((e) => { console.error(e); process.exit(1); });
