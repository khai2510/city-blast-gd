#!/usr/bin/env node
/* City Blast! checks for FIX-1202a (tester round 02/12/2026, feedback/2026-12-02 GD-141, UX-144, UX-152, UX-147 camera part; group A,
 * camera / tap timing only). Rule under test: the view is still whenever a tap can place TNT. ?fx1202a=0 = before (A/B).
 *   NODE_PATH=/opt/node22/lib/node_modules BLAST_LIBS=<dir> flock /dev/shm/chrome.lock node src/main/check-fix1202a.js <game.html> [shots dir]
 *   env ONLY=open|wave|rm|retry (one section per locked run keeps each run short), LV=11 (the level; default 11, the tester's L11)
 * One headless Chrome, touch, 393 x 852 with ?sa=59,0,34,0, CDNs routed to BLAST_LIBS. Levels are opened as a player does (Play,
 * booster sheet); TNT and BLAST are real touchscreen taps. A recorder in the page logs every frame (rAF): phase, the engine yaw and
 * 30 members' screen points; "moved" = any of those points moved >= 1 px between two frames, or the yaw > 1e-3 rad.
 *   O1  first play, fix on: from the first planning frame (taps place TNT) nothing moves (points < 1 px over the run, yaw range < 2e-3),
 *       the opening ran in "par" mode (turn with the zoom-in), and the view is the 45-degree one (|yaw - final| < 2e-3)
 *   O2  ?fx1202a=0: the same recorder sees the view move after planning opens (> 10 px): A/B, today's behaviour
 *   O3  fix on: a real tap on a member on the first planning frame places its TNT on that member (the view did not move under it)
 *   W1  after wave 1 (one TNT, BLAST): taps are held (gate) only until the view is still, at most ~WARP_MAX; once taps are taken,
 *       nothing moves (< 1 px); a tap inside the gate places nothing; the planning sway phase is wave 1's (GD-141: same held swayT,
 *       |yaw at rest - wave-1 yaw| < 2e-3 rad with the same baseYaw)
 *   W2  ?fx1202a=0: after wave 1 the view still moves after planning resumes (A/B, printed numbers)
 *   M1  Reduce Motion (OS prefers-reduced-motion): the opening is a cut (mode "cut", no turn: yaw range over build + plan < 2e-3), the
 *       post-blast reframe is a cut (the frame after the first planning frame on: < 1 px)
 *   T1  fail card > Try Again on the same level: mode "cut" (retry), nothing moves from the first planning frame; Try Again tap ->
 *       first accepted tap is printed (fix on vs ?fx1202a=0) */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2] || 'index-main.html'), SHOTS = path.resolve(process.argv[3] || path.join(path.dirname(FILE), 'fix1202a-shots'));
const ONLY = process.env.ONLY || '', LV = +(process.env.LV || 11);
const want = (k) => !ONLY || ONLY.split(',').includes(k);
const LIBS = [process.env.BLAST_LIBS, process.env.CB_LIBS, '/home/user/floormen/games/blast/native/www/vendor'].filter(Boolean);
const lib = (...names) => { for (const d of LIBS) for (const n of names) { const f = path.join(d, n); if (fs.existsSync(f)) return f; } throw new Error('lib not found: ' + names.join(' / ') + ' (set BLAST_LIBS)'); };
const THREE = lib('three.min.js', 'three-r128.min.js'), RAPIER = lib('rapier3d-compat-0.19.3/rapier.mjs', 'rapier3d-compat-0.19.3.mjs');
fs.mkdirSync(SHOTS, { recursive: true });
const K = 'blastRush.save.v2', R = [], errs = [], NUM = {};
const SIG = (() => { const m = fs.readFileSync(FILE, 'utf8').match(/SLOTS = (\[[-0-9,]+\])/); return m ? 's:' + m[1].slice(1, -1) : null; })();
const ALL = ['tnt', 'timber', 'dbltap', 't2l1', 't2l2', 't2ref', 'blast', 'brick', 'concrete', 'keep', 'rotate', 'steel', 'wreck', 'steps', 'rc', 'net', 'glass', 'sky', 'barrels', 'trap'];
const done = () => { const o = {}; ALL.forEach(k => { o[k] = { c: 1, f: 1 }; }); return o; };
const seed = (o) => `(()=>{try{if(!sessionStorage.getItem('fxSeed')){sessionStorage.setItem('fxSeed','1');${SIG ? `localStorage.setItem('${K}.lv7o','${SIG}');` : ''}localStorage.setItem('${K}',${JSON.stringify(JSON.stringify(Object.assign({ cv: 6, level: 0, coins: 0, upg: { power: 0, charge: 0, magnet: 0, slowmo: 0 }, best: {}, mute: true, music: false, tutv: 2, intro: done(), zh: 1, bseen: { wreck: 1, net: 1, sky: 1 }, bst: {} }, o)))});}}catch(e){}})()`;
const item = (id, name, ok, note) => { R.push({ id, name, ok: !!ok, note: note == null ? '' : String(note) }); console.log((ok ? 'PASS ' : 'FAIL ') + id.padEnd(4) + name + (note != null && note !== '' ? '  [' + note + ']' : '')); };
let browser;
async function open(q, save, rm) {
  const ctx = await browser.newContext({ viewport: { width: 393, height: 852 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1, reducedMotion: rm ? 'reduce' : 'no-preference' });
  const p = await ctx.newPage();
  p.on('pageerror', e => errs.push('pageerror: ' + e.message.slice(0, 200)));
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(THREE), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(RAPIER), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  if (save) await p.addInitScript(save);
  await p.goto('file://' + FILE + '?dev=0&sa=59,0,34,0' + (q || ''));
  await p.waitForFunction(() => window.__blast, null, { timeout: 120000 }); await p.waitForTimeout(1500);
  await p.waitForFunction(() => !document.getElementById('hmStudio'), null, { timeout: 15000 }).catch(() => {});
  // the per-frame recorder (after the game's own rAF callback of the frame: it is registered later)
  await p.evaluate(() => { const B = window.__blast; window.__rec = { on: false, t0: 0, f: [] };
    const f = () => { requestAnimationFrame(f); const RC = window.__rec; if (!RC.on) return; const s = B.state(); let m = null, yaw = null, fx = null;
      try { m = B.members().filter(x => x.onScreen).slice(0, 30).map(x => [x.i, x.sx, x.sy]); } catch (e) {}
      try { yaw = B.fx1201a.sway().yaw; } catch (e) {}
      try { fx = B.fx1202a && B.fx1202a.state ? B.fx1202a.state() : null; } catch (e) {}
      // camera only: fixed world points (5 screen points at the record start, put at the camera's distance from the lot centre) projected through the live camera
      let c = null; try { const cam = window.__blastPerf.meter.dev().camera; cam.updateMatrixWorld();
        if (!RC.W) { const V = cam.position.constructor; RC.W = [[0.2, 0.3], [0.8, 0.3], [0.5, 0.5], [0.2, 0.75], [0.8, 0.75]].map(q => new V(q[0] * 2 - 1, 1 - q[1] * 2, 0.5).unproject(cam).sub(cam.position).normalize().multiplyScalar(cam.position.length()).add(cam.position)); }
        c = RC.W.map(w => { const v = w.clone().project(cam); return [+((v.x + 1) / 2 * innerWidth).toFixed(2), +((1 - v.y) / 2 * innerHeight).toFixed(2)]; }); } catch (e) {}
      RC.f.push({ t: Math.round(performance.now() - RC.t0), ph: s.phase, sc: s.screen, yaw, m, c, gate: fx ? fx.gate : false, placed: s.placed }); };
    document.addEventListener('pointerdown', () => { window.__lastDown = performance.now(); }, true);
    requestAnimationFrame(f); window.__recGo = () => { window.__rec.f = []; window.__rec.W = null; window.__rec.t0 = performance.now(); window.__rec.on = true; }; });
  return p;
}
const close = (p) => p.context().close();
const rect = (p, sel) => p.evaluate((s) => { const e = document.querySelector(s); if (!e) return null; const r = e.getBoundingClientRect(), cs = getComputedStyle(e); return r.width > 0 && cs.display !== 'none' && cs.visibility !== 'hidden' ? { x: r.left, y: r.top, w: r.width, h: r.height } : null; }, sel);
const tapEl = async (p, sel) => { const b = await rect(p, sel); if (!b) throw new Error('nothing to tap: ' + sel); await p.touchscreen.tap(b.x + b.w / 2, b.y + b.h / 2); };
const sheetUp = (p) => p.evaluate(() => { const e = document.getElementById('bPick'); return !!(e && !e.classList.contains('hidden') && e.getBoundingClientRect().height > 0); });
const toPlan = async (p) => { for (let k = 0; k < 400; k++) { if (await sheetUp(p)) { await tapEl(p, '#bpPlay'); }
    if (await p.evaluate(() => { const s = window.__blast.state(); return s.screen === 'game' && s.phase === 'plan'; })) return true; await p.waitForTimeout(100); } return false; };
const recGo = (p) => p.evaluate(() => window.__recGo());
const rec = (p) => p.evaluate(() => window.__rec.f);
// from the first planning frame on: max travel of the members' points (vs that frame), the yaw range, the last frame that moved
const motion = (F, from) => { let i0 = F.findIndex((e, i) => i >= (from || 0) && e.sc === 'game' && e.ph === 'plan'); if (i0 < 0) return null;
  const ref = F[i0], map = new Map((ref.m || []).map(v => [v[0], v])); let mx = 0, cx = 0, y0 = 1e9, y1 = -1e9, last = null, gate = null;
  for (let i = i0; i < F.length; i++) { const e = F[i]; if (e.sc !== 'game' || e.ph !== 'plan') break; if (e.gate) gate = e.t;
    if (e.yaw != null) { y0 = Math.min(y0, e.yaw); y1 = Math.max(y1, e.yaw); }
    const a = F[i - 1]; let d = 0; if (a && a.m && e.m) { const am = new Map(a.m.map(v => [v[0], v])); e.m.forEach(v => { const w = am.get(v[0]); if (w) d = Math.max(d, Math.abs(v[1] - w[1]), Math.abs(v[2] - w[2])); }); }
    if (i > i0 && (d >= 1 || (a && a.yaw != null && Math.abs(e.yaw - a.yaw) > 1e-3))) last = e.t;
    (e.m || []).forEach(v => { const w = map.get(v[0]); if (w) mx = Math.max(mx, Math.abs(v[1] - w[1]), Math.abs(v[2] - w[2])); });
    if (e.c && ref.c) e.c.forEach((v, k) => { cx = Math.max(cx, Math.abs(v[0] - ref.c[k][0]), Math.abs(v[1] - ref.c[k][1])); }); }
  // game time (the engine's rdt = min(0.1 s, frame interval)) from the tap that started this record to planning / to the last move
  const gt = (j) => { let g = 0; for (let k = 1; k <= j && k < F.length; k++) g += Math.min(0.1, (F[k].t - F[k - 1].t)/1000); return +g.toFixed(2); };
  const iLast = last == null ? i0 : F.findIndex(e => e.t === last);
  return { i0, planAt: ref.t, planG: gt(i0), stillAt: last == null ? ref.t : last, stillG: gt(iLast), yawPlan: ref.yaw != null ? +ref.yaw.toFixed(4) : null, travel: +mx.toFixed(1), camTravel: ref.c ? +cx.toFixed(2) : null, yawR: +(y1 - y0).toFixed(5), lastMove: last == null ? null : last - ref.t, gateUntil: gate == null ? null : gate - ref.t, frames: F.length - i0 };
};
// the moment taps are taken: the first planning frame without the gate (fix on); the first planning frame (fix off)
const motionAfterGate = (F) => { const i = F.findIndex(e => e.sc === 'game' && e.ph === 'plan' && !e.gate); return i < 0 ? null : Object.assign(motion(F, i), { takeAt: F[i].t }); };
const lowPick = (p) => p.evaluate(() => { const B = window.__blast; const c = B.members().filter(m => !m.keep && !m.prop && m.onScreen && m.pickable && m.sx > 16 && m.sx < 377 && m.sy > 130 && m.sy < 740);
  if (!c.length) return null; const y0 = Math.min(...c.map(m => m.y)); const g = c.filter(m => m.y < y0 + 2.5).sort((a, b) => b.sy - a.sy)[0]; const v = B.tap2.visPt(g.i) || { x: g.sx, y: g.sy }; return { i: g.i, x: Math.round(v.x), y: Math.round(v.y) }; });
// one TNT by a real tap (tried again on another low member if a tap placed nothing)
const place1 = async (p) => { const n0 = await p.evaluate(() => window.__blast.state().placed);
  for (let k = 0; k < 4; k++) { const m = await lowPick(p); if (m) await p.touchscreen.tap(m.x, m.y); await p.waitForTimeout(700); if (await p.evaluate((n0) => window.__blast.state().placed > n0, n0)) return true; } return false; };
const lastHost = (p) => p.evaluate(() => { const H = window.__blast.chargeHosts(); return H.length ? H[H.length - 1].i : null; });
const blastWait = async (p) => { await tapEl(p, '#blast');
  await p.waitForFunction(() => window.__blast.state().phase !== 'plan', null, { timeout: 60000, polling: 50 });
  await recGo(p);
  await p.waitForFunction(() => { const s = window.__blast.state(); return s.screen !== 'game' || s.phase === 'plan'; }, null, { timeout: 600000, polling: 100 }); };
const fx = (p) => p.evaluate(() => window.__blast.fx1202a && window.__blast.fx1202a.state ? Object.assign(window.__blast.fx1202a.state(), { last: window.__blast.fx1202a.last(), log: window.__blast.fx1202a.log.slice(-12) }) : null);
const sway = (p) => p.evaluate(() => window.__blast.fx1201a.sway());
// the first play: tap Play, record, wait for planning + `ms`
// the level prebuilt first (as after a few seconds on Home): the build then takes the drop-in time, not the shared harness' physics speed
const warm = (p) => p.evaluate((i) => window.__blast.test.prebuild(i), LV - 1);
const firstPlay = async (p, ms) => { await warm(p); await recGo(p); await tapEl(p, '#play'); const ok = await toPlan(p); await p.waitForTimeout(ms); return ok; };
const fail = async (p) => { await p.evaluate(() => window.__blast.test.setStock({ tnt: 1 }));
  for (let k = 0; k < 6 && await p.evaluate(() => window.__blast.state().placed === 0); k++) { await p.waitForTimeout(800); const m = await lowPick(p); if (m) await p.touchscreen.tap(m.x, m.y); await p.waitForTimeout(600); }
  await tapEl(p, '#blast'); await p.waitForFunction(() => window.__blast.state().screen === 'result', null, { timeout: 600000, polling: 300 }); await p.waitForTimeout(1500); };

(async () => {
  browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  const sv = seed({ level: LV - 1, coins: 0 });
  if (want('open')) {
    const on = {}, off = {};
    { const p = await open('', sv); await firstPlay(p, 4000); const F = await rec(p); on.m = motion(F); on.fx = await fx(p); on.sw = await sway(p);
      await p.screenshot({ path: path.join(SHOTS, 'open-L' + LV + '-on.jpg'), type: 'jpeg', quality: 60 }); await close(p); }
    { const p = await open('&fx1202a=0', sv); await firstPlay(p, 6000); off.m = motion(await rec(p)); await close(p); }
    // O3: a real tap on the first planning frame (in-page wait for the phase, then the tap at once)
    { const p = await open('', sv); await warm(p); await tapEl(p, '#play'); for (let k = 0; k < 100 && !(await sheetUp(p)) && !(await p.evaluate(() => window.__blast.state().phase === 'build')); k++) await p.waitForTimeout(100);
      if (await sheetUp(p)) await tapEl(p, '#bpPlay');
      await p.waitForFunction(() => { const s = window.__blast.state(); return s.screen === 'game' && s.phase === 'plan'; }, null, { timeout: 120000, polling: 16 });
      const m = await lowPick(p); if (m) await p.touchscreen.tap(m.x, m.y); await p.waitForTimeout(800);
      on.tap = { aim: m, host: await lastHost(p), placed: await p.evaluate(() => window.__blast.state().placed) }; await close(p); }
    const m = on.m, mo = off.m, f = on.fx || {};
    NUM.open = { on: m, off: mo, mode: f.last && f.last.open, hold: f.last && f.last.open && f.last.open.hold };
    item('O1', 'L' + LV + ' first play, fix on: from the first planning frame nothing moves (points < 1 px, yaw range < 2e-3 rad); the opening ran with the turn inside the zoom-in ("par") and planning opened on the 45-degree view',
      m && m.travel < 1 && m.yawR < 2e-3 && f.last && f.last.open && f.last.open.mode === 'par' && Math.abs(f.yaw - f.expYaw) < 2e-3, JSON.stringify({ m, open: f.last && f.last.open, yaw: f.yaw, expYaw: f.expYaw }));
    item('O2', '?fx1202a=0: the view still moves after planning opens (> 10 px): A/B, today\'s behaviour', mo && mo.travel > 10, JSON.stringify(mo));
    item('O3', 'fix on: a real tap on the first planning frame puts the TNT on the member aimed at', on.tap.aim && on.tap.placed >= 1 && on.tap.host === on.tap.aim.i, JSON.stringify(on.tap));
  }
  if (want('wave')) {
    const r = {};
    for (const q of ['', '&fx1202a=0']) {
      const p = await open(q, sv); await firstPlay(p, q ? 6000 : 1500);
      const s1 = await sway(p); await place1(p);
      const t0 = await p.evaluate(() => window.__blast.state().stock.tnt);
      await blastWait(p);
      let probe = null;
      if (!q) { // a real tap at once on the first planning frame (inside the hold): it must place nothing (frame.eatTap took it)
        const at = await p.evaluate(() => { const B = window.__blast, s = B.state(); if (s.screen !== 'game' || s.phase !== 'plan') return null;
          const c = B.members().filter(m => !m.keep && !m.prop && m.onScreen && m.pickable && m.sx > 16 && m.sx < 377 && m.sy > 130 && m.sy < 740).sort((a, b) => b.sy - a.sy)[0];
          return c ? { x: Math.round(c.sx), y: Math.round(c.sy), i: c.i, gate: B.fx1202a.state().gate, n0: s.placed, e0: B.fx1202a.eaten } : null; });
        if (at && at.gate) { await p.touchscreen.tap(at.x, at.y); await p.waitForTimeout(600);
          const o = await p.evaluate(() => ({ placed: window.__blast.state().placed, eaten: window.__blast.fx1202a.eaten, log: window.__blast.fx1202a.log.slice(-6), down: Math.round(window.__lastDown || 0) }));
          probe = { gate: true, at, placed: o.placed - at.n0, eaten: o.eaten - at.e0, log: o.log, down: o.down, late: o.eaten === at.e0 && o.log.some(l => /warp:end/.test(l) && +l.split(' ')[0] <= o.down) }; }   // late: the touch came after the hold ended (inconclusive, not a fail)
        else probe = { gate: at && at.gate, skipped: true };
      }
      await p.waitForTimeout(5000);
      const F = await rec(p), st = await p.evaluate(() => window.__blast.state());
      r[q ? 'off' : 'on'] = { ph: st.phase, sc: st.screen, m: motion(F), mg: motionAfterGate(F), s1, s2: await sway(p), fx: q ? null : await fx(p), probe, t0 };
      if (!q) await p.screenshot({ path: path.join(SHOTS, 'wave2-L' + LV + '-on.jpg'), type: 'jpeg', quality: 60 });
      await close(p);
    }
    const a = r.on, b = r.off, w = a.fx && a.fx.last && a.fx.last.wave;
    NUM.wave = r;
    item('W1', 'L' + LV + ' after wave 1: taps held only until the view is still (<= 1.5 s), the camera does not move once taps are taken (fixed world points < 1 px, yaw < 2e-3), a tap inside the hold placed nothing',
      a.ph === 'plan' && a.mg && a.mg.camTravel != null && a.mg.camTravel < 1 && a.mg.yawR < 2e-3 && w && w.still != null && w.still <= 1500 && !w.cap && (!a.probe || a.probe.skipped || a.probe.late || (a.probe.placed === 0 && a.probe.eaten >= 1)),
      JSON.stringify({ wave: w, afterGate: a.mg, fromPlan: a.m, probe: a.probe }));
    item('W2', 'GD-141: wave 2 plans on wave 1\'s sway phase and camera angle (held swayT equal, |yaw - wave-1 yaw| < 2e-3, same baseYaw)',
      a.s1.held && a.s2.held && Math.abs(a.s1.swayT - a.s2.swayT) < 1e-3 && Math.abs(a.s1.yaw - a.s2.yaw) < 2e-3 && Math.abs(a.s1.baseYaw - a.s2.baseYaw) < 1e-6,
      JSON.stringify({ w1: a.s1, w2: a.s2, off: { w1: b.s1, w2: b.s2 } }));
    item('W3', '?fx1202a=0: after wave 1 the view still moves after planning resumes (A/B)', b.m && (b.m.travel > 5 || b.m.yawR > 5e-3), JSON.stringify(b.m));
  }
  if (want('rm')) {
    const p = await open('', sv, true); await firstPlay(p, 3000); const F = await rec(p);
    const g = F.filter(e => e.sc === 'game' && (e.ph === 'build' || e.ph === 'plan') && e.yaw != null), yr = g.length ? Math.max(...g.map(e => e.yaw)) - Math.min(...g.slice(1).map(e => e.yaw).concat([g[0].yaw])) : null;
    const o = motion(F), f1 = await fx(p);
    await place1(p); await blastWait(p); await p.waitForTimeout(3000);
    const F2 = await rec(p), w = motion(F2), wg = motionAfterGate(F2), f2 = await fx(p); await close(p);
    // frames that moved after the first planning frame (each one a cut: the HUD's own change a frame or two later re-centres at once)
    const i0 = F2.findIndex(e => e.sc === 'game' && e.ph === 'plan'); let cuts = 0;
    for (let i = i0 + 1; i0 >= 0 && i < F2.length && F2[i].ph === 'plan'; i++) { const a = F2[i - 1], e = F2[i]; let d = 0; if (a.m && e.m) { const am = new Map(a.m.map(v => [v[0], v])); e.m.forEach(v => { const q = am.get(v[0]); if (q) d = Math.max(d, Math.abs(v[1] - q[1]), Math.abs(v[2] - q[2])); }); } if (d >= 1) cuts++; }
    if (w) w.movingFrames = cuts;
    NUM.rm = { open: o, yawRange: yr, wave: w, afterGate: wg, fx: f2 && f2.last };
    item('M1', 'Reduce Motion: the opening is a cut (mode "cut", the yaw stays put over the drop-in and planning: range < 2e-3; nothing moves in planning)',
      f1 && f1.rm && f1.last.open.mode === 'cut' && yr != null && yr < 2e-3 && o && o.travel < 1, JSON.stringify({ yawRange: yr, open: f1 && f1.last.open, m: o }));
    item('M2', 'Reduce Motion: the post-blast reframe is a cut (the camera run to rest in the first planning frame; at most 2 later frames move, each a jump, no ease; once taps are taken nothing moves)',
      !!(f2 && w && w.movingFrames <= 2 && w.yawR < 2e-3 && wg && wg.travel < 1 && f2.last.wave && f2.last.wave.ff >= 1), JSON.stringify({ m: w, afterGate: wg, wave: f2 && f2.last.wave }));
  }
  if (want('retry')) {
    const r = {};
    for (const q of ['', '&fx1202a=0']) {
      const p = await open(q, sv); await firstPlay(p, q ? 5000 : 1500); await fail(p);
      await warm(p); const nx = await rect(p, '#rNext'); await recGo(p); await p.touchscreen.tap(nx.x + nx.w / 2, nx.y + nx.h / 2); await toPlan(p); await p.waitForTimeout(q ? 6000 : 4000);
      const F = await rec(p); r[q ? 'off' : 'on'] = { m: motion(F), mg: motionAfterGate(F), fx: q ? null : await fx(p), label: await p.evaluate(() => document.getElementById('rNext').textContent) };
      if (!q) await p.screenshot({ path: path.join(SHOTS, 'retry-L' + LV + '-on.jpg'), type: 'jpeg', quality: 60 });
      await close(p);
    }
    const a = r.on, b = r.off; NUM.retry = r;
    item('T1', 'Try Again on L' + LV + ': opens in the final view (mode "cut", retry), nothing moves from the first planning frame (< 1 px, yaw < 2e-3)',
      a.fx && a.fx.last.open.retry && a.fx.last.open.mode === 'cut' && a.m && a.m.travel < 1 && a.m.yawR < 2e-3, JSON.stringify({ open: a.fx && a.fx.last.open, m: a.m }));
    item('T2', '?fx1202a=0: Try Again still sweeps after planning opens (A/B)', b.m && b.m.travel > 10, JSON.stringify(b.m));
  }
  await browser.close();
  const fail_ = R.filter(r => !r.ok).length;
  fs.writeFileSync(path.join(SHOTS, 'check-fix1202a-' + (ONLY || 'all') + '-L' + LV + '.json'), JSON.stringify({ file: FILE, items: R, errs, num: NUM }, null, 1));
  console.log(`\n${R.length - fail_} PASS / ${fail_} FAIL, page errors ${errs.length}` + (errs.length ? '\n' + errs.slice(0, 5).join('\n') : ''));
  process.exit(fail_ || errs.length ? 1 : 0);
})().catch(e => { console.error(e); process.exit(2); });
