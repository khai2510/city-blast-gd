#!/usr/bin/env node
/* City Blast! checks for FIX-1201a (tester round 01/12/2026, feedback/2026-12-01 DIGEST "3 fixes for the Lead" no. 1, group A, camera
 * only: GD-135 the idle sway held while planning, GD-137 the post-blast refit frames the hero remains). ?fx1201=0 = before.
 *   NODE_PATH=/opt/node22/lib/node_modules BLAST_LIBS=<dir> flock /dev/shm/chrome.lock node src/main/check-fix1201a.js <game.html> [shots dir]
 *   env ONLY=sway|refit (one section), LV=52,55,11 (the refit levels; one per run keeps each locked run short)
 * One headless Chrome, touch, 393 x 852 with ?sa=59,0,34,0. Levels are opened as a player does (Play, cards, booster sheet); every
 * TNT is a real touchscreen tap at tap2.visPt(member) after the members' screen points stop moving; BLAST is a real tap.
 *   S1  fix on, planning (L52 after the opening): the sway is held (fx1201a.sway().held), the camera yaw and the members' screen points
 *       stay put over ~6 s (yaw range < 1e-3 rad: only the yaw's own damping settling; points < 0.5 px)
 *   S2  ?fx1201=0: the same wait shows the old sway (yaw range > 2e-3 rad): A/B proof, today's behaviour
 *   S3  released outside planning: after BLAST (count / boom / settle) and on Home the hold is off and the sway clock runs
 *   S4  frame.holdSway() (tap2's L1 "Double-tap!" prompt) still works: with ?fx1201=0 it stops the sway and releasing it lets the sway
 *       run again; with the fix on, holding and releasing it inside a plan phase moves nothing (the two holds coexist, no jump)
 *   R1  after the blind first wave on 52, 55 and 11 (the tester's rule: lowest storey, nearest on screen, ceil(TNT/3) taps): the refit
 *       ran on the hero remains (fx1201a.last), the hero remains' screen box (fx1201a.view().rem) is centred (within 15% of the screen
 *       width, inside the play rect), and: if a hero member still stands, the part that reaches tallest on screen among what stands
 *       (upright members + dress, clipped to the play rect; view().dominant) is a hero part; if the hero is all rubble (nothing of it can
 *       be the tallest), its box is at least as wide on screen as with ?fx1201=0
 *   R2  ?fx1201=0: refitFocus not installed, no hold, the refit as before (numbers printed: A/B)
 * Wave-2 measurement (printed, not asserted): on 52, 55, 11, after wave 1 one real tap on the part that stands tallest on screen (its
 * lowest, nearest standing member) and the tester's blind wave 2 (ceil(TNT left/3) taps); the member / part each TNT landed on
 * (chargeHosts + fx1130a.bids()), fix on vs ?fx1201=0. */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2] || 'index-main.html'), SHOTS = path.resolve(process.argv[3] || path.join(path.dirname(FILE), 'fix1201a-shots'));
const ONLY = process.env.ONLY || '';
const LVS = (process.env.LV || '52,55,11').split(',').map(Number);   // LV=52 (one level per run keeps each locked Chrome run short)
const want = (k) => !ONLY || ONLY.split(',').includes(k);
const LIBS = [process.env.BLAST_LIBS, process.env.CB_LIBS, '/home/user/floormen/games/blast/native/www/vendor'].filter(Boolean);
const lib = (...names) => { for (const d of LIBS) for (const n of names) { const f = path.join(d, n); if (fs.existsSync(f)) return f; } throw new Error('lib not found: ' + names.join(' / ') + ' (set BLAST_LIBS)'); };
const THREE = lib('three.min.js', 'three-r128.min.js'), RAPIER = lib('rapier3d-compat-0.19.3/rapier.mjs', 'rapier3d-compat-0.19.3.mjs');
fs.mkdirSync(SHOTS, { recursive: true });
const K = 'blastRush.save.v2', R = [], errs = [], W2 = {};
const SIG = (() => { const m = fs.readFileSync(FILE, 'utf8').match(/SLOTS = (\[[-0-9,]+\])/); return m ? 's:' + m[1].slice(1, -1) : null; })();
const ALL = ['tnt', 'timber', 'dbltap', 't2l1', 't2l2', 't2ref', 'blast', 'brick', 'concrete', 'keep', 'rotate', 'steel', 'wreck', 'steps', 'rc', 'net', 'glass', 'sky', 'barrels', 'trap'];
const done = () => { const o = {}; ALL.forEach(k => { o[k] = { c: 1, f: 1 }; }); return o; };
const seed = (o) => `(()=>{try{if(!sessionStorage.getItem('fxSeed')){sessionStorage.setItem('fxSeed','1');${SIG ? `localStorage.setItem('${K}.lv7o','${SIG}');` : ''}localStorage.setItem('${K}',${JSON.stringify(JSON.stringify(Object.assign({ cv: 6, level: 0, coins: 0, upg: { power: 0, charge: 0, magnet: 0, slowmo: 0 }, best: {}, mute: true, music: false, tutv: 2, intro: done(), zh: 1, bseen: { wreck: 1, net: 1, sky: 1 }, bst: {} }, o)))});}}catch(e){}})()`;
const item = (id, name, ok, note) => { R.push({ id, name, ok: !!ok, note: note == null ? '' : String(note) }); console.log((ok ? 'PASS ' : 'FAIL ') + id.padEnd(4) + name + (note != null && note !== '' ? '  [' + note + ']' : '')); };
let browser;
async function open(q, save) {
  const ctx = await browser.newContext({ viewport: { width: 393, height: 852 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage();
  p.on('pageerror', e => errs.push('pageerror: ' + e.message.slice(0, 200)));
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(THREE), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(RAPIER), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  if (save) await p.addInitScript(save);
  await p.goto('file://' + FILE + '?dev=0&sa=59,0,34,0' + (q || ''));
  await p.waitForFunction(() => window.__blast, null, { timeout: 120000 }); await p.waitForTimeout(1500);
  await p.waitForFunction(() => !document.getElementById('hmStudio'), null, { timeout: 15000 }).catch(() => {});
  return p;
}
const close = (p) => p.context().close();
const plan = (p) => p.waitForFunction(() => window.__blast.state().phase === 'plan' && window.__blast.state().screen === 'game', null, { timeout: 600000, polling: 200 });
const rect = (p, sel) => p.evaluate((s) => { const e = document.querySelector(s); if (!e) return null; const r = e.getBoundingClientRect(), cs = getComputedStyle(e); return r.width > 0 && cs.display !== 'none' && cs.visibility !== 'hidden' ? { x: r.left, y: r.top, w: r.width, h: r.height } : null; }, sel);
const tap = async (p, sel) => { const b = await rect(p, sel); if (!b) throw new Error('nothing to tap: ' + sel); await p.touchscreen.tap(b.x + b.w / 2, b.y + b.h / 2); await p.waitForTimeout(500); };
const sheetUp = (p) => p.evaluate(() => { const e = document.getElementById('bPick'); return !!(e && !e.classList.contains('hidden') && e.getBoundingClientRect().height > 0); });
const preCards = async (p) => { for (let k = 0; k < 6; k++) { const o = await p.evaluate(() => { const f = window.__blast.intro.pre ? window.__blast.intro.pre() : null, s = window.__blast.intro.state(); return f && f.open && s.card ? s.card : null; }); if (!o) return; await p.waitForTimeout(500); await tap(p, '#inBtn'); await p.waitForTimeout(400); } };
const playIn = async (p) => { await tap(p, '#play'); await p.waitForTimeout(1500); await preCards(p); if (await sheetUp(p)) await tap(p, '#bpPlay'); await plan(p); };
const frameSettled = (p) => p.waitForFunction(() => { const s = window.__blast.frame.state(); return !s || !s.live || s.settled; }, null, { timeout: 120000, polling: 250 }).catch(() => {});
// until the members stop moving on screen (two reads in a row within 1.5 px, the tester's settle())
const still = async (p) => { for (let k = 0, last = null, same = 0; k < 60 && same < 2; k++) { const q = await p.evaluate(() => window.__blast.members().filter(x => x.onScreen).slice(0, 40).map(x => [x.sx, x.sy]));
  if (last && q.length === last.length && q.every((v, i) => Math.abs(v[0] - last[i][0]) < 1.5 && Math.abs(v[1] - last[i][1]) < 1.5)) same++; else same = 0; last = q; await p.waitForTimeout(500); } };
const placed = (p) => p.evaluate(() => window.__blast.chargeHosts().length);
// one real tap on member i (at its visible point); returns the host member / part the TNT landed on, or null if nothing was placed
const tapMember = async (p, i) => { const v = await p.evaluate((i) => { const B = window.__blast, v = B.tap2.visPt(i); if (v) return v;   // visPt: the leg's visible point; else the member's centre if pick() sees it
    const m = B.members().find(m => m.i === i); return m && m.onScreen ? { x: m.sx, y: m.sy } : null; }, i);   // a player taps where the member shows, covered or not
  if (!v) return null; const n0 = await placed(p);
  await p.touchscreen.tap(Math.round(v.x), Math.round(v.y)); await p.waitForTimeout(700);
  const h = await p.evaluate((n0) => { const H = window.__blast.chargeHosts(), bid = window.__blast.fx1130a.bids(); if (H.length <= n0) return null; const c = H[H.length - 1]; return { i: c.i, part: bid[c.i] }; }, n0);
  return h ? Object.assign({ aim: i, at: [Math.round(v.x), Math.round(v.y)] }, h) : { aim: i, at: [Math.round(v.x), Math.round(v.y)], miss: true }; };
// the tester's blind wave: lowest standing storey, nearest on screen first, n members
const blindPick = (p, n) => p.evaluate((n) => { const B = window.__blast;
  const cand = B.members().filter(m => !m.keep && !m.prop && m.onScreen && m.standing !== false && m.sx > 8 && m.sx < 385 && m.sy > 90 && m.sy < 760);
  if (!cand.length) return []; const minY = Math.min(...cand.map(m => m.y));
  return cand.filter(m => m.y < minY + 2.5 && (m.pickable || B.tap2.visPt(m.i))).sort((a, b) => b.sy - a.sy).slice(0, n).map(m => m.i); }, n);   // only what the player can see
// the part that stands tallest on screen; its lowest, nearest standing member
const tallPick = (p) => p.evaluate(() => { const B = window.__blast, v = B.fx1201a.view(), bid = B.fx1130a.bids(), k = v.dominant; if (!k) return null;
  const M = B.members().filter(m => bid[m.i] === k && m.onScreen && m.standing !== false && !m.keep && m.sx > 8 && m.sx < 385 && m.sy > v.top && m.sy < v.bot); if (!M.length) return null;
  const V = M.filter(m => m.pickable || B.tap2.visPt(m.i)); if (!V.length) return { part: k, i: null };   // the lowest storey the player can see
  const y0 = Math.min(...V.map(m => m.y)); const g = V.filter(m => m.y < y0 + 2.5).sort((a, b) => b.sy - a.sy); return { part: k, i: g[0].i }; });
const tnt = (p) => p.evaluate(() => { const s = window.__blast.state(); return (s.stock && s.stock.tnt) != null ? s.stock.tnt : s.tnt; });
const blastAndWait = async (p) => { await tap(p, '#blast');
  await p.waitForFunction(() => { const s = window.__blast.state(); return s.screen !== 'game' || s.phase !== 'plan'; }, null, { timeout: 60000, polling: 100 }).catch(() => {});
  await p.waitForFunction(() => { const s = window.__blast.state(); return s.screen !== 'game' || s.phase === 'plan'; }, null, { timeout: 600000, polling: 300 }); };
// sample yaw + screen points over a wait (game time runs at the harness' fps)
const sample = async (p, n, ms) => { const out = []; for (let k = 0; k < n; k++) { out.push(await p.evaluate(() => { const B = window.__blast, s = B.fx1201a.sway(); return { yaw: s.yaw, held: s.held, swayT: s.swayT, ph: B.state().phase, pts: B.members().filter(m => m.onScreen).slice(0, 30).map(m => [m.sx, m.sy]) }; })); if (k < n - 1) await p.waitForTimeout(ms); } return out; };
const range = (a) => Math.max(...a) - Math.min(...a);
const ptMove = (S) => { let w = 0; for (const s of S) s.pts.forEach((v, i) => { const a = S[0].pts[i]; if (a) w = Math.max(w, Math.abs(v[0] - a[0]), Math.abs(v[1] - a[1])); }); return +w.toFixed(2); };
(async () => {
  browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  if (want('sway')) {
    const run = {};
    for (const q of ['', '&fx1201=0']) {
      const p = await open(q, seed({ level: 51, coins: 0 }));
      await playIn(p); await frameSettled(p); await still(p);
      const S = await sample(p, 7, 1000);
      const r = { yawR: range(S.map(s => s.yaw)), move: ptMove(S), held: S.every(s => s.held), swayR: range(S.map(s => s.swayT)) };
      // S4: frame.holdSway (the L1 prompt's hook) on top, then released, still in the plan
      await p.evaluate(() => window.__blast.frame.holdSway(true)); await p.waitForTimeout(2500); const H1 = await sample(p, 4, 1000);
      await p.evaluate(() => window.__blast.frame.holdSway(false)); const H2 = await sample(p, 5, 1000);
      r.hold = { yawR: range(H1.map(s => s.yaw)), move: ptMove(H1) }; r.rel = { yawR: range(H2.map(s => s.yaw)), move: ptMove(H2), jump: +Math.abs(H2[0].yaw - H1[H1.length - 1].yaw).toFixed(5) };
      // S3: BLAST (no TNT placed is a dud: place one by a real tap first), then during count / boom / settle the hold is off
      const bi = (await blindPick(p, 1))[0]; if (bi != null) await tapMember(p, bi);
      await tap(p, '#blast'); const A = []; for (let k = 0; k < 6; k++) { A.push(await p.evaluate(() => { const B = window.__blast, s = B.fx1201a.sway(); return { ph: B.state().phase, held: s.held, swayT: s.swayT }; })); await p.waitForTimeout(400); }
      r.after = A; await plan(p).catch(() => {});
      await tap(p, '#pauseBtn').catch(() => {}); await p.waitForTimeout(600); await tap(p, '#pmHome').catch(() => {}); await p.waitForTimeout(1500);
      r.home = await p.evaluate(() => { const B = window.__blast; return { screen: B.state().screen, held: B.fx1201a.sway().held }; });
      if (!q) await p.screenshot({ path: path.join(SHOTS, 'sway-on.jpg'), type: 'jpeg', quality: 60 }).catch(() => {});
      run[q ? 'off' : 'on'] = r; await close(p);
    }
    const a = run.on, b = run.off;
    item('S1', 'fix on, planning (L52): sway held, yaw range < 1e-3 rad (the yaw damping settling) and members still (< 0.5 px) over 7 reads 1 s apart', a.held && a.yawR < 1e-3 && a.move < 0.5, JSON.stringify({ yawR: a.yawR, move: a.move, held: a.held }));
    item('S2', '?fx1201=0: the old idle sway still runs in the plan (yaw range > 2e-3 rad): A/B', !b.held && b.yawR > 2e-3, JSON.stringify({ yawR: +b.yawR.toFixed(5), move: b.move, held: b.held }));
    const nonPlan = a.after.filter(s => s.ph !== 'plan');
    item('S3', 'released outside planning: after BLAST (count / boom / settle) the hold is off and the sway clock runs; on Home the hold is off',
      nonPlan.length >= 2 && nonPlan.every(s => !s.held) && range(nonPlan.map(s => s.swayT)) > 0 && a.home.screen !== 'game' && !a.home.held, JSON.stringify({ after: a.after.map(s => s.ph + (s.held ? '*' : '') + ':' + s.swayT), home: a.home }));
    item('S4', 'frame.holdSway (L1 prompt hook): with ?fx1201=0 it stops the sway (yaw range < 1e-3 after 2.5 s) and releasing it lets it run again (> 5e-3); fix on: hold + release inside the plan moves nothing (< 1e-3, no jump)',
      b.hold.yawR < 1e-3 && b.rel.yawR > 5e-3 && a.hold.yawR < 1e-3 && a.rel.yawR < 1e-3 && a.rel.jump < 1e-3, JSON.stringify({ off: { hold: b.hold.yawR, rel: +b.rel.yawR.toFixed(5) }, on: { hold: a.hold.yawR, rel: a.rel.yawR, jump: a.rel.jump } }));
  }
  if (want('refit')) {
    const res = {};
    for (const lv of LVS) for (const q of ['', '&fx1201=0']) for (let att = 1; att <= 3; att++) {
      // a wave 1 that ends the level (blue-building fail: the physics of a few px either way) has no wave 2: play it again (<= 3 tries)
      const p = await open(q, seed({ level: lv - 1, coins: 0 })), tag = 'L' + lv + (q ? '-off' : '-on');
      let again = false;
      try {
        await playIn(p); await frameSettled(p); await still(p);
        const t0 = await tnt(p), n = Math.ceil(t0 / 3), w1 = [];
        for (const i of await blindPick(p, n)) { await still(p); w1.push(await tapMember(p, i)); }
        await blastAndWait(p); await p.waitForTimeout(400); await frameSettled(p); await still(p);
        const o = await p.evaluate(() => { const B = window.__blast, s = B.state(); return { screen: s.screen, phase: s.phase, pct: s.pct, view: B.fx1201a.view(), last: B.fx1201a.last, refits: B.fx1201a.refits, rf: !!B.frame.refitFocus, r22: B.polish && B.polish.r22 ? B.polish.r22().refit : null, fs: B.frame.state() }; });
        if ((o.screen !== 'game' || o.phase !== 'plan') && att < 3) { console.log('     ' + tag + ' try ' + att + ': wave 1 ended the level (' + o.screen + '/' + o.phase + ', ' + (o.pct * 100).toFixed(1) + '%), again'); again = true; continue; }
        await p.screenshot({ path: path.join(SHOTS, tag + '-w2.jpg'), type: 'jpeg', quality: 60 });
        // wave 2 (measurement): the tallest-standing tap, then the tester's blind wave 2
        const t1 = await tnt(p), tall = await tallPick(p), w2 = { tall: null, blind: [] };
        if (o.phase === 'plan' && t1 > 0) {
          if (tall) w2.tall = Object.assign({ want: tall.part }, (tall.i != null && await tapMember(p, tall.i)) || { miss: true });
          const n2 = Math.max(0, Math.ceil(t1 / 3) - 1); for (const i of await blindPick(p, n2)) { await still(p); w2.blind.push(await tapMember(p, i)); }
        }
        res[tag] = { lv, off: !!q, att, t0, w1, after: o, w2 };
        W2[tag] = { w1: w1.map(h => h && (h.miss ? 'miss' : h.part + '#' + h.i)).join(' '), pct1: +(o.pct * 100).toFixed(1), dominant: o.view && o.view.dominant, rem: o.view && o.view.rem, tall: w2.tall && (w2.tall.miss ? 'miss(' + w2.tall.want + ')' : w2.tall.part + '#' + w2.tall.i), blind2: w2.blind.map(h => h && (h.miss ? 'miss' : h.part + '#' + h.i)).join(' ') };
        console.log('     ' + tag + ' ' + JSON.stringify(W2[tag]));
      } finally { await close(p); }
      if (!again) break;
    }
    for (const lv of LVS) { const a = res['L' + lv + '-on'], b = res['L' + lv + '-off'], v = a.after.view, vb = b && b.after.view, VW = v ? v.VW : 393, rm = v && v.rem, rb = vb && vb.rem;
      // the measurable GD-137 criterion: (a) the refit ran on the hero remains and their screen box is centred (|cx - VW/2| <= 15% VW,
      // cy inside the play rect); (b) if any hero member still stands, the part that reaches tallest on screen is a hero part; if the
      // hero is all rubble, no framing can make it the tallest thing standing, so instead its box must be at least as wide on screen
      // as with ?fx1201=0 (the rubble shown bigger, not the lot)
      const stands = rm && rm.tag === 'stand', ctr = rm && Math.abs(rm.cx - VW / 2) <= 0.15 * VW && rm.cy >= v.top && rm.cy <= v.bot;
      const ok = a.after.phase === 'plan' && a.after.last && a.after.last.lv === lv && ctr && (stands ? v.domHero : !!(rb && rm.w >= rb.w));
      item('R1', 'L' + lv + ' after the blind wave 1: refit on the hero remains, their box centred (15% of the width); hero standing: the tallest standing part on screen is the hero; hero all rubble: its box at least as wide as with ?fx1201=0',
        ok, JSON.stringify({ pct: +(a.after.pct * 100).toFixed(1), last: a.after.last, rem: rm, remOff: rb, dominant: v && v.dominant, parts: v && Object.fromEntries(Object.entries(v.parts).map(([k, e]) => [k, e.h])) })); }
    { const bad = [], r = {}; for (const lv of LVS) { const b = res['L' + lv + '-off'], v = b.after.view; r[lv] = { dominant: v && v.dominant, heroCx: v && v.heroCx, parts: v && Object.fromEntries(Object.entries(v.parts).map(([k, e]) => [k, e.h])) };
        if (b.after.rf || b.after.refits || b.after.last) bad.push(lv); }
      item('R2', '?fx1201=0: no refitFocus, the refit as before (A/B numbers)', !bad.length, (bad.length ? 'bad ' + bad.join(' ') + ' ' : '') + JSON.stringify(r)); }
    fs.writeFileSync(path.join(SHOTS, 'check-fix1201a-refit-' + LVS.join('-') + '.json'), JSON.stringify(res, null, 1));
  }
  await browser.close();
  const fail = R.filter(r => !r.ok).length;
  fs.writeFileSync(path.join(SHOTS, 'check-fix1201a-sum-' + (ONLY || 'all') + '-' + LVS.join('-') + '.json'), JSON.stringify({ file: FILE, items: R, errs, wave2: W2 }, null, 1));
  console.log(`\n${R.length - fail} PASS / ${fail} FAIL, page errors ${errs.length}` + (errs.length ? '\n' + errs.slice(0, 5).join('\n') : ''));
  process.exit(fail || errs.length ? 1 : 0);
})().catch(e => { console.error(e); process.exit(2); });
