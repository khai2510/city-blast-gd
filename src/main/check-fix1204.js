#!/usr/bin/env node
/* City Blast! check for FIX-1204 (Khai 04/12: "the camera itself suddenly jolts, at random, on many levels" and "the camera angle is
 * still not fixed on many levels, above all the hard ones"; group A, camera only).
 *   NODE_PATH=/opt/node22/lib/node_modules BLAST_LIBS=<dir> flock /dev/shm/chrome.lock timeout -k 10 900 node src/main/check-fix1204.js <game.html> [out dir]
 *   env LVS=3,9,25 (reframe levels), HL=19,39 (hard levels)
 * One headless Chrome, touch, 393 x 852, ?sa=59,0,34,0, CDNs routed to BLAST_LIBS, the page clock = Playwright's fake clock stepped
 * 16.667 ms a frame (a 60 Hz phone). Every draw of the main scene projects 8 fixed world points through the camera as drawn:
 * jump = the largest screen move of any of them between two drawn frames (px). A run: Home Play, opening, 60 still frames of planning,
 * one real tap on the most central member, BLAST, then frames until planning resumes (or the result) + 60.
 *   W1  planning resumes after the blast: the reframe's largest jump <= 14 px a frame and it never speeds up by > 4 px over one frame
 *       (v59: 8-105 px in one frame); 30 frames after taps are taken again the view moves < 1 px
 *   A   ?fx1204=0 (&fx1205=0: ws-feel FIX-1205's glide would smooth the old warp too), same plan: the reframe jumps > 20 px in one frame
 *   H1  a Mac hard level opens on the CAM-ALL camera (frame.camHard true, the view ends 45 deg +- 5 off a face) and from the 3rd planning
 *       frame on the view is still (< 0.05 px a frame over 60 frames; v59: 2-3 px ping-pong for ~0.5 s, then 0.12 px flicker)
 *   H2  ?fx1204cam=0: the same hard level is on F4 again (camHard false)
 *   M1  Reduce Motion: the reframe is a cut (<= 2 drawn frames move > 1 px) and the view is still after it (v59 and this fix both
 *       follow the cut with the same slow sub-pixel glide, <= 0.67 px a frame over ~0.7 s: the clearance settling, not a jolt)
 *   R1  120 Hz (8.333 ms a frame): the reframe's largest jump <= 8 px a frame */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2] || 'index-main.html'), OUT = path.resolve(process.argv[3] || path.join(path.dirname(FILE), 'fix1204-check'));
const LVS = (process.env.LVS || '3,9,25').split(',').map(Number), HL = (process.env.HL || '19,39').split(',').map(Number);
const LIBS = [process.env.BLAST_LIBS, process.env.CB_LIBS, '/home/user/floormen/games/blast/native/www/vendor'].filter(Boolean);
const lib = (...names) => { for (const d of LIBS) for (const n of names) { const f = path.join(d, n); if (fs.existsSync(f)) return f; } throw new Error('lib not found: ' + names.join(' / ') + ' (set BLAST_LIBS)'); };
const THREE = lib('three.min.js', 'three-r128.min.js'), RAPIER = lib('rapier3d-compat-0.19.3/rapier.mjs', 'rapier3d-compat-0.19.3.mjs');
fs.mkdirSync(OUT, { recursive: true });
const K = 'blastRush.save.v2', R = [], errs = [], NUM = {};
const SIG = (() => { const m = fs.readFileSync(FILE, 'utf8').match(/SLOTS = (\[[-0-9,]+\])/); return m ? 's:' + m[1].slice(1, -1) : null; })();
const ALL = ['tnt', 'timber', 'dbltap', 't2l1', 't2l2', 't2ref', 'blast', 'brick', 'concrete', 'keep', 'rotate', 'steel', 'wreck', 'steps', 'rc', 'net', 'glass', 'sky', 'barrels', 'trap'];
const done = () => { const o = {}; ALL.forEach(k => { o[k] = { c: 1, f: 1 }; }); return o; };
const seed = (o) => `(()=>{try{if(!sessionStorage.getItem('fxSeed')){sessionStorage.setItem('fxSeed','1');${SIG ? `localStorage.setItem('${K}.lv7o','${SIG}');` : ''}localStorage.setItem('${K}',${JSON.stringify(JSON.stringify(Object.assign({ cv: 6, level: 0, coins: 0, upg: { power: 0, charge: 0, magnet: 0, slowmo: 0 }, best: {}, mute: true, music: false, tutv: 2, intro: done(), zh: 1, bseen: { wreck: 1, net: 1, sky: 1 }, bst: {} }, o)))});}}catch(e){}})()`;
const item = (id, name, ok, note) => { R.push({ id, name, ok: !!ok, note: note == null ? '' : String(note) }); console.log((ok ? 'PASS ' : 'FAIL ') + id.padEnd(7) + name + (note != null && note !== '' ? '  [' + note + ']' : '')); };
let browser;
async function open(lv, q, rm) {
  const ctx = await browser.newContext({ viewport: { width: 393, height: 852 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1, reducedMotion: rm ? 'reduce' : 'no-preference' });
  const p = await ctx.newPage();
  p.on('pageerror', e => errs.push('L' + lv + ' pageerror: ' + e.message.slice(0, 200)));
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(THREE), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(RAPIER), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  await p.addInitScript(seed({ level: lv - 1 }));
  await p.goto('file://' + FILE + '?dev=0&sa=59,0,34,0' + (q || ''));
  await p.waitForFunction(() => window.__blast, null, { timeout: 120000 }); await p.waitForTimeout(1500);
  await p.waitForFunction(() => !document.getElementById('hmStudio'), null, { timeout: 15000 }).catch(() => {});
  // recorder (the scene is not drawn, only the camera read: same camera chain, ~10x faster under swiftshader)
  await p.evaluate(() => { const B = window.__blast, dv = window.__blastPerf.meter.dev(), Rn = dv.renderer, r0 = Rn.render.bind(Rn), RC = window.__rec = { on: false, f: [] };
    const WP = [[0, 0, 0], [6, 0, 6], [-6, 0, 6], [6, 0, -6], [-6, 0, -6], [0, 8, 0], [10, 0, 0], [0, 0, 10]];
    Rn.render = function (sc, cam) { if (sc !== dv.scene) return r0(sc, cam); if (RC.on) { try { const s = B.state(), V = cam.position.constructor; cam.updateMatrixWorld();
      const w = B.fx1202a && B.fx1202a.state ? B.fx1202a.state() : {};
      RC.f.push({ ph: s.phase, warp: !!w.warp, gate: !!w.gate, p: WP.map(q => { const v = new V(q[0], q[1], q[2]).project(cam); return [(v.x + 1) / 2 * innerWidth, (1 - v.y) / 2 * innerHeight]; }) }); } catch (e) {} } }; });
  await p.clock.install(); await p.clock.pauseAt(await p.evaluate(() => Date.now() + 50));
  return p;
}
const rect = (p, sel) => p.evaluate((s) => { const e = document.querySelector(s); if (!e) return null; const r = e.getBoundingClientRect(), cs = getComputedStyle(e); return r.width > 0 && cs.display !== 'none' && cs.visibility !== 'hidden' ? { x: r.left, y: r.top, w: r.width, h: r.height } : null; }, sel);
const tapEl = async (p, sel) => { const b = await rect(p, sel); if (!b) return false; await p.touchscreen.tap(b.x + b.w / 2, b.y + b.h / 2); return true; };
const st = (p) => p.evaluate(() => { const s = window.__blast.state(), e = document.getElementById('bPick'); return { sc: s.screen, ph: s.phase, placed: s.placed, sheet: !!(e && !e.classList.contains('hidden') && e.getBoundingClientRect().height > 0) }; });
const jumps = (F, a, b) => { const D = []; for (let i = Math.max(1, a); i < Math.min(b, F.length); i++) { let d = 0; F[i].p.forEach((v, k) => { d = Math.max(d, Math.hypot(v[0] - F[i - 1].p[k][0], v[1] - F[i - 1].p[k][1])); }); D.push(d); } return D; };
const stat = (D) => { let mx = 0, acc = 0; D.forEach((d, i) => { mx = Math.max(mx, d); if (i) acc = Math.max(acc, d - D[i - 1]); }); return { max: +mx.toFixed(2), acc: +acc.toFixed(2), moving: D.filter(d => d > 0.05).length }; };
// one run: opening -> 60 plan frames -> tap -> 30 -> BLAST -> until plan/done + 60
async function run(lv, q, rm, step) {
  const p = await open(lv, q, rm), STEP = step || 16.667, M = {};
  const tick = () => p.clock.runFor(STEP);
  await p.evaluate(() => { window.__rec.f = []; window.__rec.on = true; }); await tapEl(p, '#play');
  for (let k = 0; k < 1500; k++) { await tick(); const s = await st(p); if (s.sheet) await tapEl(p, '#bpPlay'); if (s.sc === 'game' && s.ph === 'plan') break; }
  M.plan = await p.evaluate(() => window.__rec.f.length);
  const cam = await p.evaluate(() => { const B = window.__blast, f = B.frame, s = f.state ? f.state() : null; let yaw = null; try { yaw = B.fx1202a.state().yaw; } catch (e) {} return { camHard: f.camHard ? f.camHard() : null, yaw, s }; });
  for (let k = 0; k < 60; k++) await tick();
  M.tap = await p.evaluate(() => window.__rec.f.length);
  const m = await p.evaluate(() => { const ms = window.__blast.members().filter(m => m.pickable && m.onScreen && !m.keep && !m.prop && m.sy > 150 && m.sy < 700); ms.sort((a, b) => Math.hypot(a.sx - 196, a.sy - 480) - Math.hypot(b.sx - 196, b.sy - 480)); return ms[0] || null; });
  if (m) await p.touchscreen.tap(m.sx, m.sy);
  for (let k = 0; k < 30; k++) await tick();
  M.blast = await p.evaluate(() => window.__rec.f.length);
  let back = -1; await tapEl(p, '#blast');
  for (let k = 0; k < 2500; k++) { await tick(); const s = await st(p); if (back < 0 && k > 30 && (s.ph === 'plan' || s.ph === 'done')) back = k; if (back >= 0 && k - back > 60 * STEP / 16.667 + 60) break; }
  const F = await p.evaluate(() => window.__rec.f); await p.context().close();
  const b0 = F.findIndex((f, i) => i > M.blast + 5 && f.ph === 'plan');
  const re = b0 > 0 ? stat(jumps(F, b0, F.length)) : null;
  const open1 = F.findIndex((f, i) => i > b0 && b0 > 0 && f.ph === 'plan' && !f.warp);   // taps taken again
  const after = open1 > 0 ? stat(jumps(F, open1 + 30, F.length)) : null;
  const idle = stat(jumps(F, M.plan + 3, M.tap));
  return { F: rm ? F : null, b0, lv, q, rm: !!rm, cam, reframe: re, after, idle, warpFrames: open1 > 0 ? open1 - b0 : null, frames: F.length, phases: [...new Set(F.map(f => f.ph))].join(',') };
}
const yawOff = (y) => { const q = Math.PI / 2, r = ((y % q) + q) % q; return Math.min(r, q - r) * 180 / Math.PI; };
(async () => {
  browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  for (const lv of LVS) {
    const a = NUM['L' + lv] = await run(lv, ''), o = NUM['L' + lv + 'old'] = await run(lv, '&fx1204=0&fx1205=0');
    item('W1-L' + lv, 'planning resumes: reframe <= 14 px a frame, speeds up <= 4 px a frame, still 30 frames after taps are taken (< 1 px)', a.reframe && a.reframe.max <= 14 && a.reframe.acc <= 4 && a.after && a.after.max < 1, JSON.stringify({ re: a.reframe, after: a.after, warpFrames: a.warpFrames }));
    item('A-L' + lv, '?fx1204=0, same plan: the reframe jumps > 20 px in one frame', o.reframe && o.reframe.max > 20, JSON.stringify({ re: o.reframe, warpFrames: o.warpFrames }));
  }
  for (const lv of HL) {
    const a = NUM['H' + lv] = await run(lv, ''), o = NUM['H' + lv + 'cam0'] = await run(lv, '&fx1204cam=0');
    item('H1-L' + lv, 'hard level: CAM-ALL camera (camHard, 45 +- 5 deg off a face), planning view still (< 0.05 px a frame)', a.cam.camHard === true && a.cam.yaw != null && Math.abs(yawOff(a.cam.yaw) - 45) <= 5 && a.idle.max < 0.05,
      JSON.stringify({ camHard: a.cam.camHard, yawOff: a.cam.yaw != null ? +yawOff(a.cam.yaw).toFixed(1) : null, idle: a.idle }));
    item('H2-L' + lv, '?fx1204cam=0: the hard level is on F4 again (camHard false)', o.cam.camHard === false, JSON.stringify({ camHard: o.cam.camHard, yawOff: o.cam.yaw != null ? +yawOff(o.cam.yaw).toFixed(1) : null, idle: o.idle }));
  }
  { const lv = LVS[1] || LVS[0], a = NUM.rm = await run(lv, '', true);
    const big = a.F && a.b0 > 0 ? jumps(a.F, a.b0, a.F.length).filter(d => d > 1).length : null; delete a.F;
    item('M1-L' + lv, 'Reduce Motion: the reframe is a cut (<= 2 frames move > 1 px) and still after it', a.reframe && big != null && big <= 2 && a.after && a.after.max < 1, JSON.stringify({ re: a.reframe, big, after: a.after })); }
  { const lv = LVS[1] || LVS[0], a = NUM.hz120 = await run(lv, '', false, 8.333);
    item('R1-L' + lv, '120 Hz: the reframe <= 8 px a frame', a.reframe && a.reframe.max <= 8, JSON.stringify({ re: a.reframe, warpFrames: a.warpFrames })); }
  await browser.close();
  const fail_ = R.filter(r => !r.ok).length;
  fs.writeFileSync(path.join(OUT, 'check-fix1204.json'), JSON.stringify({ file: FILE, items: R, errs, num: NUM }, null, 1));
  console.log(`\n${R.length - fail_} PASS / ${fail_} FAIL, page errors ${errs.length}` + (errs.length ? '\n' + errs.slice(0, 5).join('\n') : ''));
  process.exit(fail_ || errs.length ? 1 : 0);
})().catch(e => { console.error(e); process.exit(2); });
