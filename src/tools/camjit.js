#!/usr/bin/env node
/* ws-feel camjit: does the CAMERA move on its own on a phone? One headless Chrome, touch, 393 x 852, Playwright fake clock stepped with a
 * PHONE-LIKE frame time (60 Hz with +-2.5 ms jitter, a 33 ms frame every ~25, a 50-80 ms hitch every ~150; HZ=120 for ProMotion; HZ=60e = even).
 * Every draw of the main scene projects 8 fixed world points through the camera as drawn + logs the camera parts (offset, shake, Q1 shift,
 * frame.js weight, yaw, dist, position). Run per level: Play, opening, 90 idle plan frames, a 1-finger horizontal drag (turn), 90 idle,
 * tap a central member, BLAST, until planning resumes / result, + 120 idle.
 *   NODE_PATH=$(npm root -g) BLAST_LIBS=<dir> node src/tools/camjit.js <game.html> [out.json]   env LVS=1,3,14  HZ=60|120|60e  Q=&fx1204=0
 * Report per level, per window (idle1 / idle2 / postBlastIdle = after the reframe has settled): max px a frame, frames moving > 0.3 px,
 * reversals (the motion flips direction with >= 0.3 px both ways = reads as shaking), and which camera part moved. */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const RM = process.env.RM === '1';
const FILE = path.resolve(process.argv[2]), OUTF = process.argv[3];
const LVS = (process.env.LVS || '1,3,9,14,19,25').split(',').map(Number), HZ = process.env.HZ || '60', Q = process.env.Q || '';
const LIBS = [process.env.BLAST_LIBS, process.env.CB_LIBS].filter(Boolean);
const lib = (...n) => { for (const d of LIBS) for (const x of n) { const f = path.join(d, x); if (fs.existsSync(f)) return f; } throw new Error('lib ' + n); };
const THREE = lib('three.min.js', 'three-r128.min.js'), RAPIER = lib('rapier3d-compat-0.19.3.mjs');
const K = 'blastRush.save.v2';
const SIG = (() => { const m = fs.readFileSync(FILE, 'utf8').match(/SLOTS = (\[[-0-9,]+\])/); return m ? 's:' + m[1].slice(1, -1) : null; })();
const ALL = ['tnt', 'timber', 'dbltap', 't2l1', 't2l2', 't2ref', 'blast', 'brick', 'concrete', 'keep', 'rotate', 'steel', 'wreck', 'steps', 'rc', 'net', 'glass', 'sky', 'barrels', 'trap'];
const tut = {}; ALL.forEach(k => { tut[k] = { c: 1, f: 1 }; });
let seedN = 1; const rnd = () => { seedN = (seedN * 16807) % 2147483647; return seedN / 2147483647; };
const dtNext = () => { if (HZ === '60e') return 16.667; if (HZ === '120e') return 8.333; if (HZ === '120') { const r = rnd(); return r < 0.01 ? 40 + 30 * rnd() : r < 0.08 ? 16.667 : 8.333 + (rnd() - 0.5) * 2; }
  const r = rnd(); return r < 0.007 ? 50 + 30 * rnd() : r < 0.04 ? 33.3 : 16.667 + (rnd() - 0.5) * 5; };
async function run(browser, lv) {
  const ctx = await browser.newContext({ viewport: { width: 393, height: 852 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1, reducedMotion: RM ? 'reduce' : 'no-preference' });
  const p = await ctx.newPage(), errs = [];
  p.on('pageerror', e => errs.push(e.message.slice(0, 160)));
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(THREE), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(RAPIER), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  await p.addInitScript(`(()=>{try{if(!sessionStorage.getItem('cjSeed')){sessionStorage.setItem('cjSeed','1');${SIG ? `localStorage.setItem('${K}.lv7o','${SIG}');` : ''}localStorage.setItem('${K}',${JSON.stringify(JSON.stringify({ cv: 6, level: lv - 1, coins: 0, upg: { power: 0, charge: 0, magnet: 0, slowmo: 0 }, best: {}, mute: true, music: false, tutv: 2, intro: tut, zh: 1, bseen: { wreck: 1, net: 1, sky: 1 }, bst: {} }))});}}catch(e){}})()`);
  await p.goto('file://' + FILE + '?dev=0&sa=59,0,34,0' + Q);
  await p.waitForFunction(() => window.__blast, null, { timeout: 120000 }); await p.waitForTimeout(1500);
  await p.evaluate(() => { const B = window.__blast, dv = window.__blastPerf.meter.dev(), Rn = dv.renderer, r0 = Rn.render.bind(Rn), RC = window.__rec = { on: false, f: [], tag: '' };
    const WP = [[0, 0, 0], [6, 0, 6], [-6, 0, 6], [6, 0, -6], [-6, 0, -6], [0, 8, 0], [10, 0, 0], [0, 0, 10]];
    Rn.render = function (sc, cam) { if (sc !== dv.scene) return r0(sc, cam); if (RC.on) { try { const s = B.state(), V = cam.position.constructor; cam.updateMatrixWorld();
      let fr = null; try { fr = B.frame && B.frame.state ? B.frame.state() : null; } catch (e) {}
      const w = B.fx1202a && B.fx1202a.state ? B.fx1202a.state() : {};
      const hr = (id) => { const e = document.getElementById(id); if (!e) return null; const r = e.getBoundingClientRect(); return [Math.round(r.top * 10) / 10, Math.round(r.bottom * 10) / 10, String(e.className).slice(0, 40), String(e.textContent || '').slice(0, 30)]; };
      RC.f.push({ hud: window.__cjHud !== false ? { tip: hr('tip'), top: hr('top'), bottom: hr('bottom'), collat: hr('collat'), meter: hr('meter'), chips: hr('chips') } : null, t: performance.now(), tag: RC.tag, ph: s.phase, warp: !!w.warp, ox: cam.view ? cam.view.offsetX : 0, oy: cam.view ? cam.view.offsetY : 0, vs: window.viewShift, tr: window.trauma, kt: window.kickT,
        pos: [cam.position.x, cam.position.y, cam.position.z], q: [cam.quaternion.x, cam.quaternion.y, cam.quaternion.z, cam.quaternion.w], fov: cam.fov, W: fr && fr.W, fr: window.__cjFr ? fr : undefined,
        p: WP.map(q => { const v = new V(q[0], q[1], q[2]).project(cam); return [(v.x + 1) / 2 * innerWidth, (1 - v.y) / 2 * innerHeight]; }) }); } catch (e) {} } }; });
  await p.clock.install(); await p.clock.pauseAt(await p.evaluate(() => Date.now() + 50));
  const tick = () => p.clock.runFor(dtNext()), tag = (t) => p.evaluate((t) => { window.__rec.tag = t; }, t);
  const rect = (sel) => p.evaluate((s) => { const e = document.querySelector(s); if (!e) return null; const r = e.getBoundingClientRect(), cs = getComputedStyle(e); return r.width > 0 && cs.display !== 'none' && cs.visibility !== 'hidden' ? { x: r.left + r.width / 2, y: r.top + r.height / 2 } : null; }, sel);
  const tapEl = async (s) => { const b = await rect(s); if (!b) return false; await p.touchscreen.tap(b.x, b.y); return true; };
  const st = () => p.evaluate(() => { const s = window.__blast.state(), e = document.getElementById('bPick'); return { sc: s.screen, ph: s.phase, sheet: !!(e && !e.classList.contains('hidden') && e.getBoundingClientRect().height > 0) }; });
  await p.evaluate((x) => { window.__rec.on = true; window.__cjFr = x; }, !!process.env.FRS); await tag('open'); await tapEl('#play');
  for (let k = 0; k < 2000; k++) { await tick(); const s = await st(); if (s.sheet) await tapEl('#bpPlay'); if (s.sc === 'game' && s.ph === 'plan') break; }
  // wait until the opening is over (fx1202a gate / still), max 6 s
  for (let k = 0; k < 360; k++) { await tick(); const g = await p.evaluate(() => { try { const s = window.__blast.fx1202a.state(); return !s.opening && !s.warp; } catch (e) { return true; } }); if (g) break; }
  await tag('idle1'); for (let k = 0; k < (+process.env.IDLE1 || 90); k++) await tick();
  await tag('drag'); { const c = await p.context().newCDPSession(p); const y = 330, x0 = 120, x1 = 270;
    await c.send('Input.dispatchTouchEvent', { type: 'touchStart', touchPoints: [{ x: x0, y }] });
    for (let i = 1; i <= 20; i++) { await c.send('Input.dispatchTouchEvent', { type: 'touchMove', touchPoints: [{ x: x0 + (x1 - x0) * i / 20, y }] }); await tick(); }
    await c.send('Input.dispatchTouchEvent', { type: 'touchEnd', touchPoints: [] }); }
  await tag('afterDrag'); for (let k = 0; k < 60; k++) await tick();
  await tag('idle2'); for (let k = 0; k < 90; k++) await tick();
  await tag('tap');
  const m = await p.evaluate(() => { const ms = window.__blast.members().filter(m => m.pickable && m.onScreen && !m.keep && !m.prop && m.sy > 150 && m.sy < 700); ms.sort((a, b) => Math.hypot(a.sx - 196, a.sy - 480) - Math.hypot(b.sx - 196, b.sy - 480)); return ms[0] ? { x: ms[0].sx, y: ms[0].sy } : null; });
  if (m) await p.touchscreen.tap(m.x, m.y);
  for (let k = 0; k < 30; k++) await tick();
  await tag('blast'); await tapEl('#blast');
  let back = -1, endPh = '';
  for (let k = 0; k < 3000; k++) { await tick(); const s = await st(); endPh = s.ph; if (k > 30 && (s.ph === 'plan' || s.ph === 'done')) { back = k; break; } }
  await tag('reframe'); for (let k = 0; k < 400; k++) { await tick(); const w = await p.evaluate(() => { try { return !window.__blast.fx1202a.state().warp; } catch (e) { return true; } }); if (w) break; }
  for (let k = 0; k < 20; k++) await tick();
  await tag('idle3'); for (let k = 0; k < (+process.env.IDLE3 || 120); k++) await tick();
  const F = await p.evaluate(() => window.__rec.f); await ctx.close();
  return { F, errs, endPh };
}
const mv = (a, b) => { let d = 0, dx = 0, dy = 0; a.p.forEach((v, k) => { const x = v[0] - b.p[k][0], y = v[1] - b.p[k][1], h = Math.hypot(x, y); if (h > d) { d = h; dx = x; dy = y; } }); return { d, dx, dy }; };
function win(F, t) { const ix = F.map((f, i) => i).filter(i => i > 0 && F[i].tag === t && F[i - 1].tag === t); let mx = 0, n = 0, rev = 0, pv = null; const parts = {};
  ix.forEach(i => { const a = F[i], b = F[i - 1], m = mv(a, b); mx = Math.max(mx, m.d); if (m.d > 0.3) { n++;
      const P = []; if (Math.abs(a.ox - b.ox) > 0.05 || Math.abs(a.oy - b.oy) > 0.05) P.push('offset'); if (a.vs !== b.vs) P.push('Q1shift'); if (a.tr > 0.001 || a.kt > 0) P.push('shake');
      if (Math.hypot(a.pos[0] - b.pos[0], a.pos[1] - b.pos[1], a.pos[2] - b.pos[2]) > 1e-3) P.push('pos'); if (Math.abs(a.q[0] - b.q[0]) + Math.abs(a.q[1] - b.q[1]) + Math.abs(a.q[2] - b.q[2]) > 1e-5) P.push('rot'); if (a.fov !== b.fov) P.push('fov');
      P.forEach(k => { parts[k] = (parts[k] || 0) + 1; });
      if (pv && pv.d > 0.3 && (m.dx * pv.dx + m.dy * pv.dy) < 0) rev++; }
    pv = m; });
  let bumps = 0, kicks = 0; const bt = []; ix.forEach(i => { if (F[i].tr > F[i - 1].tr + 0.02) { bumps++; if (bt.length < 12) bt.push(i - ix[0]); } if (F[i].kt > F[i - 1].kt + 1e-3) kicks++; });
  return { frames: ix.length, max: +mx.toFixed(2), moving: n, rev, parts, bumps, kicks, bt }; }
(async () => {
  const browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] }), out = {};
  for (const lv of LVS) { seedN = 1000 + lv; const t0 = Date.now(); let r; try { r = await run(browser, lv); } catch (e) { console.log('L' + lv, 'ERR', e.message.slice(0, 200)); continue; }
    const W = {}; ['open', 'idle1', 'afterDrag', 'idle2', 'blast', 'reframe', 'idle3'].forEach(t => { W[t] = win(r.F, t); });
    out['L' + lv] = { W, errs: r.errs, endPh: r.endPh, frames: r.F.length };
    if (process.env.RAW) out['L' + lv].F = r.F;
    console.log('L' + lv, ((Date.now() - t0) / 1000).toFixed(0) + 's', r.endPh, JSON.stringify(W), r.errs.length ? 'ERR ' + r.errs[0] : ''); }
  await browser.close(); if (OUTF) fs.writeFileSync(OUTF, JSON.stringify(out, null, 1));
})().catch(e => { console.error(e); process.exit(2); });
