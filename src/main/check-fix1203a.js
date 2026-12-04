#!/usr/bin/env node
/* City Blast! check for FIX-1203a (owner 03/12: "when I enter a level, right at the start the view jolts / shakes once"; group A,
 * camera only). Cause: FIX-1202a runs the front -> 45-degree turn WITH the zoom-in ("par") and locks the engine's yaw to it; frame.js
 * F11 makes any touch in the opening play the rest of the turn in 0.2 s. With the yaw locked (no damping lag) that touch whipped the
 * view. Fix: in "par" the touch ends the zoom-in only; the turn keeps its pace (main/fx1202a.js open(); ?fx1203a=0 = as merged).
 *   NODE_PATH=/opt/node22/lib/node_modules BLAST_LIBS=<dir> flock /dev/shm/chrome.lock node src/main/check-fix1203a.js <game.html> [shots dir]
 *   env LVS=11,1,52 (levels), TAPF=20 (the touch: game frame after the level start, 20 = 0.33 s, mid zoom-in + turn)
 * One headless Chrome, touch, 393 x 852 with ?sa=59,0,34,0, CDNs routed to BLAST_LIBS. The level is opened as a player does (Home
 * Play, booster sheet Play if shown); the touch is a real touchscreen tap on the 3D view. The page clock is Playwright's fake clock,
 * stepped 16.667 ms per frame (a 60 Hz phone; one rAF per step), so the frames are the same on every run and machine (swiftshader
 * draws ~5-10 fps on real time, which hides a one-frame jump between long frames). Every frame the main scene is drawn, 8 fixed
 * world points (lot centre, 4 lot corners at +-6 m, a point 8 m up, +10 m on x and z) are projected through the camera as drawn:
 * jump = the largest screen move of any of them between two drawn frames (px), step = jump - previous frame's jump.
 *   B   no touch (baseline): the opening's own largest jump (L2-L60 measured 03/12: 1.1-4.9 px a frame at 60 Hz; L11 2.33)
 *   J1  a touch at TAPF: the largest jump stays within baseline + 1 px, and no frame speeds up by more than 1.5 px over the frame
 *       before (the untouched openings change by <= 0.3 px a frame; the whip was 1.9 -> 6.7 px in one frame, peaks 7.5-10 px on L11)
 *   J2  the touched opening still ends on the final 45-degree view and planning opens still (mode "par", |yaw - expected| < 2e-3,
 *       fixed points < 1 px from the first planning frame on)
 *   A   ?fx1203a=0 (FIX-1202a as merged), same touch: the jump exceeds baseline + 1 px (A/B: the check fails on the old code)
 *   M1  Reduce Motion + the same touch: the opening is a cut, nothing moves (< 1 px a frame) */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2] || 'index-main.html'), SHOTS = path.resolve(process.argv[3] || path.join(path.dirname(FILE), 'fix1203a-shots'));
const LVS = (process.env.LVS || '11,1,52').split(',').map(Number), TAPF = +(process.env.TAPF || 20), AFTER = 30, STEP = 16.667;
const LIBS = [process.env.BLAST_LIBS, process.env.CB_LIBS, '/home/user/floormen/games/blast/native/www/vendor'].filter(Boolean);
const lib = (...names) => { for (const d of LIBS) for (const n of names) { const f = path.join(d, n); if (fs.existsSync(f)) return f; } throw new Error('lib not found: ' + names.join(' / ') + ' (set BLAST_LIBS)'); };
const THREE = lib('three.min.js', 'three-r128.min.js'), RAPIER = lib('rapier3d-compat-0.19.3/rapier.mjs', 'rapier3d-compat-0.19.3.mjs');
fs.mkdirSync(SHOTS, { recursive: true });
const K = 'blastRush.save.v2', R = [], errs = [], NUM = {};
const SIG = (() => { const m = fs.readFileSync(FILE, 'utf8').match(/SLOTS = (\[[-0-9,]+\])/); return m ? 's:' + m[1].slice(1, -1) : null; })();
const ALL = ['tnt', 'timber', 'dbltap', 't2l1', 't2l2', 't2ref', 'blast', 'brick', 'concrete', 'keep', 'rotate', 'steel', 'wreck', 'steps', 'rc', 'net', 'glass', 'sky', 'barrels', 'trap'];
const done = () => { const o = {}; ALL.forEach(k => { o[k] = { c: 1, f: 1 }; }); return o; };
const seed = (o) => `(()=>{try{if(!sessionStorage.getItem('fxSeed')){sessionStorage.setItem('fxSeed','1');${SIG ? `localStorage.setItem('${K}.lv7o','${SIG}');` : ''}localStorage.setItem('${K}',${JSON.stringify(JSON.stringify(Object.assign({ cv: 6, level: 0, coins: 0, upg: { power: 0, charge: 0, magnet: 0, slowmo: 0 }, best: {}, mute: true, music: false, tutv: 2, intro: done(), zh: 1, bseen: { wreck: 1, net: 1, sky: 1 }, bst: {} }, o)))});}}catch(e){}})()`;
const item = (id, name, ok, note) => { R.push({ id, name, ok: !!ok, note: note == null ? '' : String(note) }); console.log((ok ? 'PASS ' : 'FAIL ') + id.padEnd(7) + name + (note != null && note !== '' ? '  [' + note + ']' : '')); };
let browser;
async function open(q, save, rm) {
  const ctx = await browser.newContext({ viewport: { width: 393, height: 852 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1, reducedMotion: rm ? 'reduce' : 'no-preference' });
  const p = await ctx.newPage();
  p.on('pageerror', e => errs.push('pageerror: ' + e.message.slice(0, 200)));
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(THREE), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(RAPIER), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  await p.addInitScript(save);
  await p.goto('file://' + FILE + '?dev=0&sa=59,0,34,0' + (q || ''));
  await p.waitForFunction(() => window.__blast, null, { timeout: 120000 }); await p.waitForTimeout(1500);
  await p.waitForFunction(() => !document.getElementById('hmStudio'), null, { timeout: 15000 }).catch(() => {});
  // recorder: on every draw of the main scene, the fixed world points through the camera as drawn (+ yaw / phase)
  await p.evaluate(() => { const B = window.__blast, dv = window.__blastPerf.meter.dev(), Rn = dv.renderer, r0 = Rn.render.bind(Rn), RC = window.__rec = { on: false, f: [] };
    const WP = [[0, 0, 0], [6, 0, 6], [-6, 0, 6], [6, 0, -6], [-6, 0, -6], [0, 8, 0], [10, 0, 0], [0, 0, 10]];
    Rn.render = function (sc, cam) { const out = r0(sc, cam); if (RC.on && sc === dv.scene) { try { const s = B.state(), V = cam.position.constructor; cam.updateMatrixWorld();
      const fx = B.fx1202a && B.fx1202a.state ? B.fx1202a.state() : null;
      RC.f.push({ sc: s.screen, ph: s.phase, yaw: fx ? fx.yaw : null, exp: fx ? fx.expYaw : null, mode: fx ? fx.mode : null,
        p: WP.map(w => { const v = new V(w[0], w[1], w[2]).project(cam); return [(v.x + 1) / 2 * innerWidth, (1 - v.y) / 2 * innerHeight]; }) }); } catch (e) {} } return out; }; });
  await p.clock.install(); await p.clock.pauseAt(await p.evaluate(() => Date.now() + 50));
  return p;
}
const close = (p) => p.context().close();
const rect = (p, sel) => p.evaluate((s) => { const e = document.querySelector(s); if (!e) return null; const r = e.getBoundingClientRect(), cs = getComputedStyle(e); return r.width > 0 && cs.display !== 'none' && cs.visibility !== 'hidden' ? { x: r.left, y: r.top, w: r.width, h: r.height } : null; }, sel);
const tapEl = async (p, sel) => { const b = await rect(p, sel); if (!b) throw new Error('nothing to tap: ' + sel); await p.touchscreen.tap(b.x + b.w / 2, b.y + b.h / 2); };
const st = (p) => p.evaluate(() => { const s = window.__blast.state(), e = document.getElementById('bPick'); return { sc: s.screen, ph: s.phase, sheet: !!(e && !e.classList.contains('hidden') && e.getBoundingClientRect().height > 0) }; });
// a point of the 3D view a finger can touch (the canvas itself under it, not the HUD), in the sky above the lot
const viewPt = (p) => p.evaluate(() => { const c = window.__blastPerf.meter.dev().renderer.domElement;
  for (const [x, y] of [[196, 200], [196, 240], [120, 220], [280, 220], [196, 300], [60, 400]]) if (document.elementFromPoint(x, y) === c) return { x, y }; return null; });
// Home Play, then one fake 60 Hz frame per step until planning + AFTER frames; the touch on the TAPF-th game frame (0 = none)
const play = async (p, tapF, shot) => { await p.evaluate(() => { window.__rec.f = []; window.__rec.on = true; }); await tapEl(p, '#play');
  let g = 0, plan = -1, tap = null;
  for (let k = 0; k < 1500; k++) { await p.clock.runFor(STEP); const s = await st(p);
    if (s.sheet && plan < 0) await tapEl(p, '#bpPlay');
    if (s.sc !== 'game') continue; g++;
    if (shot && Math.abs(g - tapF - 5) <= 2 && g > tapF) await p.screenshot({ path: path.join(SHOTS, shot + '-f' + String(g).padStart(3, '0') + '.jpg'), type: 'jpeg', quality: 50 });
    if (tapF && g === tapF) { tap = await viewPt(p); if (tap) await p.touchscreen.tap(tap.x, tap.y); }
    if (s.ph === 'plan' && plan < 0) plan = g;
    if (plan >= 0 && g - plan >= AFTER) break; }
  const F = await p.evaluate(() => window.__rec.f.filter(e => e.sc === 'game'));
  let mx = 0, at = -1, step = 0, stepAt = -1, prev = 0; const D = [];
  for (let i = 1; i < F.length; i++) { let d = 0; F[i].p.forEach((v, k) => { d = Math.max(d, Math.hypot(v[0] - F[i - 1].p[k][0], v[1] - F[i - 1].p[k][1])); });
    D.push(+d.toFixed(2)); if (d > mx) { mx = d; at = i; } if (i > 1 && d - prev > step) { step = d - prev; stepAt = i; } prev = d; }
  const i0 = F.findIndex(e => e.ph === 'plan'); let still = 0; if (i0 >= 0) for (let i = i0; i < F.length; i++) F[i].p.forEach((v, k) => { still = Math.max(still, Math.hypot(v[0] - F[i0].p[k][0], v[1] - F[i0].p[k][1])); });
  const e0 = i0 >= 0 ? F[i0] : null;
  return { frames: F.length, tap, max: +mx.toFixed(2), at, step: +step.toFixed(2), stepAt, planF: i0, still: +still.toFixed(2), mode: e0 && e0.mode, dYaw: e0 && e0.yaw != null ? +Math.abs(e0.yaw - e0.exp).toFixed(5) : null, d: D.slice(Math.max(0, TAPF - 3), TAPF + 14) };
};

(async () => {
  browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  for (const lv of LVS) {
    const sv = seed({ level: lv - 1, coins: 0 }), r = NUM['L' + lv] = {};
    { const p = await open('', sv); r.base = await play(p, 0); await close(p); }
    { const p = await open('', sv); r.tap = await play(p, TAPF, 'L' + lv + '-tap-fix'); await close(p); }
    { const p = await open('&fx1203a=0', sv); r.old = await play(p, TAPF, 'L' + lv + '-tap-old'); await close(p); }
    const b = r.base, t = r.tap, o = r.old;
    item('B-L' + lv, 'no touch: the opening\'s own largest per-frame jump (baseline)', b.planF >= 0 && b.max < 6, JSON.stringify(b));
    item('J1-L' + lv, 'a touch at frame ' + TAPF + ': largest jump <= baseline + 1 px and no frame speeds up by > 1.5 px', t.tap && t.max <= b.max + 1 && t.step <= 1.5,
      JSON.stringify({ tap: t.tap, max: t.max, at: t.at, step: t.step, stepAt: t.stepAt, base: b.max, d: t.d }));
    item('J2-L' + lv, 'the touched opening ends on the final view and planning opens still (mode "par", |yaw - expected| < 2e-3, < 1 px)',
      t.planF >= 0 && t.mode === 'par' && t.dYaw != null && t.dYaw < 2e-3 && t.still < 1, JSON.stringify({ mode: t.mode, dYaw: t.dYaw, still: t.still }));
    item('A-L' + lv, '?fx1203a=0 (FIX-1202a as merged), same touch: the view whips (largest jump > baseline + 1 px)', o.tap && o.max > b.max + 1,
      JSON.stringify({ max: o.max, at: o.at, step: o.step, stepAt: o.stepAt, d: o.d }));
  }
  { const lv = LVS[0], p = await open('', seed({ level: lv - 1, coins: 0 }), true); const m = NUM.rm = await play(p, TAPF); await close(p);
    item('M1', 'Reduce Motion (L' + lv + ') + the same touch: the opening is a cut, nothing moves (< 1 px a frame)', m.mode === 'cut' && m.max < 1 && m.planF >= 0, JSON.stringify(m)); }
  await browser.close();
  const fail_ = R.filter(r => !r.ok).length;
  fs.writeFileSync(path.join(SHOTS, 'check-fix1203a.json'), JSON.stringify({ file: FILE, items: R, errs, num: NUM }, null, 1));
  console.log(`\n${R.length - fail_} PASS / ${fail_} FAIL, page errors ${errs.length}` + (errs.length ? '\n' + errs.slice(0, 5).join('\n') : ''));
  process.exit(fail_ || errs.length ? 1 : 0);
})().catch(e => { console.error(e); process.exit(2); });
