#!/usr/bin/env node
/* City Blast! checks for FIX-1129 (tester round 29/11/2026, feedback/2026-11-29 DIGEST "3 fixes for the Lead", group A; ?fx1129=0 = before).
 *   NODE_PATH=/opt/node22/lib/node_modules BLAST_LIBS=<dir> flock /dev/shm/chrome.lock node src/main/check-fix1129.js <game.html> [shots dir]
 *   env ONLY=keep|l1|card|plus|win (one section)
 * Libraries: BLAST_LIBS (three.min.js + rapier3d-compat-0.19.3/rapier.mjs). One headless Chrome, touch, 393 x 852 with ?sa=59,0,34,0
 * (375 x 667 for the card margins). Real taps for the L1 lesson and mill B. Prints PASS / FAIL, exits 1 on a FAIL or a page error.
 *   K1 UX-120 / GD-120  L7 Blue Building look spotlight: the ring's centre is a pixel the game's pick() maps to a protected member
 *   K2                  the same with ?fx1129=0 lands on a non-protected member (the 29/11 bug: A/B proof)
 *   K3                  the barrel spotlight (same rule) still rings a barrel
 *   K4 GD-118           L1 after the lesson: the standing mill B, sails included, inside the 16 px sides and centred (|dx| <= 40 px)
 *   K5 UX-124           L1 mill B: no hand for the first seconds, the hand (no label, no dim) after 8 s idle (FIX-1130b GD-132: the first
 *                       nudge 8 s, was 5 s); after one single tap and
 *                       5 s idle, the hand on that TNT + "Double-tap the TNT!"; a double tap on it wins L1
 *   K6 UX-125           booster card at 375 and 393: the ribbon says the booster's name, "Unlocked!" under the art, ribbon >= 16 px
 *                       from both edges, its title fitted to the band; a material card at 375 keeps the same margins
 *   K7 user "+20 on 11" stamp then "+N" 150 ms later (as finish -> showResult), frozen at 0.9 s: the "+N" words >= 12 px under the
 *                       stamp's drawn words + their 8 px shadow / outline
 *   K8                  a real L11 win (the level's own plan, live): in every frame with both shown, the same >= 10 px */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2] || 'index-main.html'), SHOTS = path.resolve(process.argv[3] || path.join(path.dirname(FILE), 'fix1129-shots'));
const ONLY = process.env.ONLY || '', SA = '&sa=59,0,34,0';
const LIBS = [process.env.BLAST_LIBS, process.env.CB_LIBS, '/home/user/floormen/games/blast/native/www/vendor'].filter(Boolean);
const lib = (...names) => { for (const d of LIBS) for (const n of names) { const f = path.join(d, n); if (fs.existsSync(f)) return f; } throw new Error('lib not found: ' + names.join(' / ') + ' (set BLAST_LIBS)'); };
const THREE = lib('three.min.js', 'three-r128.min.js'), RAPIER = lib('rapier3d-compat-0.19.3/rapier.mjs', 'rapier3d-compat-0.19.3.mjs');
fs.mkdirSync(SHOTS, { recursive: true });
const K = 'blastRush.save.v2', R = [], errs = [];
const SIG = (() => { const m = fs.readFileSync(FILE, 'utf8').match(/SLOTS = (\[[-0-9,]+\])/); return m ? 's:' + m[1].slice(1, -1) : null; })();
const ALL = ['tnt', 'timber', 'dbltap', 't2l1', 't2l2', 't2ref', 'blast', 'brick', 'concrete', 'keep', 'rotate', 'steel', 'wreck', 'steps', 'rc', 'net', 'glass', 'sky', 'barrels', 'trap'];
const done = (but) => { const o = {}; ALL.filter(k => !(but || []).includes(k)).forEach(k => { o[k] = { c: 1, f: 1 }; }); return o; };
const seed = (o) => `(()=>{try{if(!sessionStorage.getItem('fxSeed')){sessionStorage.setItem('fxSeed','1');${SIG ? `localStorage.setItem('${K}.lv7o','${SIG}');` : ''}localStorage.setItem('${K}',${JSON.stringify(JSON.stringify(Object.assign({ cv: 6, level: 0, coins: 0, upg: { power: 0, charge: 0, magnet: 0, slowmo: 0 }, best: {}, mute: true, music: false, tutv: 2, intro: done(), zh: 1, bseen: { wreck: 1, net: 1, sky: 1 }, bst: {} }, o)))});}}catch(e){}})()`;
const item = (id, name, ok, note) => { R.push({ id, name, ok: !!ok, note: note == null ? '' : String(note) }); console.log((ok ? 'PASS ' : 'FAIL ') + id.padEnd(4) + name + (note != null && note !== '' ? '  [' + note + ']' : '')); };
let browser;
async function open(q, save, vw, vh) {
  const ctx = await browser.newContext({ viewport: { width: vw || 393, height: vh || 852 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage();
  p.on('pageerror', e => errs.push('pageerror: ' + e.message.slice(0, 200)));
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(THREE), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(RAPIER), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  if (save) await p.addInitScript(save);
  await p.goto('file://' + FILE + '?dev=0' + (q || ''));
  await p.waitForFunction(() => window.__blast, null, { timeout: 120000 }); await p.waitForTimeout(1500);
  await p.waitForFunction(() => !document.getElementById('hmStudio'), null, { timeout: 15000 }).catch(() => {});
  return p;
}
const close = (p) => p.context().close();
const plan = (p) => p.waitForFunction(() => window.__blast.state().phase === 'plan' && window.__blast.state().screen === 'game', null, { timeout: 600000, polling: 200 });
const rect = (p, sel) => p.evaluate((s) => { const e = document.querySelector(s); if (!e) return null; const r = e.getBoundingClientRect(), cs = getComputedStyle(e); return r.width > 0 && cs.display !== 'none' && cs.visibility !== 'hidden' ? { x: r.left, y: r.top, w: r.width, h: r.height } : null; }, sel);
const tap = async (p, sel) => { const b = await rect(p, sel); if (!b) throw new Error('nothing to tap: ' + sel); await p.touchscreen.tap(b.x + b.w / 2, b.y + b.h / 2); await p.waitForTimeout(500); };
const sheetUp = (p) => p.evaluate(() => { const e = document.getElementById('bPick'); return !!(e && !e.classList.contains('hidden') && e.getBoundingClientRect().height > 0); });
const preCards = async (p, cb) => { for (let k = 0; k < 6; k++) { const o = await p.evaluate(() => { const f = window.__blast.intro.pre ? window.__blast.intro.pre() : null, s = window.__blast.intro.state(); return f && f.open && s.card ? s.card : null; }); if (!o) return; if (cb) await cb(o); await p.waitForTimeout(500); await tap(p, '#inBtn'); await p.waitForTimeout(400); } };
const playIn = async (p, cb) => { await tap(p, '#play'); await p.waitForTimeout(1500); await preCards(p, cb); if (await sheetUp(p)) await tap(p, '#bpPlay'); await plan(p); };
const shot = (p, n) => p.screenshot({ path: path.join(SHOTS, n + '.jpg'), type: 'jpeg', quality: 70 });
const lvOf = async (id) => { const p = await open('', seed({})); const o = await p.evaluate((id) => window.__blast.intro.lockLv(id) || (window.__blast.intro.sched().find(e => e.id === id) || {}).lv, id); await close(p); return o; };
// a spotlight's ring: wait for it (or its skip), then what the game's pick() finds under its centre
const spot = async (p, id) => { let st = null; for (let k = 0; k < 200; k++) { st = await p.evaluate(() => window.__blast.intro.state()); if (st.forced || st.log.some(x => x === 'skip:' + id)) break; await p.waitForTimeout(100); }
  await p.waitForTimeout(300); st = await p.evaluate(() => window.__blast.intro.state());
  const hit = st.hole ? await p.evaluate((h) => { const B = window.__blast, i = B.test.pickAt(h.x, h.y), m = i != null ? B.members().find(q => q.i === i) : null; return m ? { i, key: m.key, keep: !!m.keep } : { i }; }, st.hole) : null;
  return { forced: st.forced, hole: st.hole && { x: Math.round(st.hole.x), y: Math.round(st.hole.y), r: st.hole.r }, hit, skip: st.log.includes('skip:' + id), vis: st.vis, fx: st.fx1129 }; };

(async () => {
  browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  const want = (s) => !ONLY || ONLY === s;
  // ================= K1 / K2 / K3 the look / barrel spotlights
  if (want('keep')) {
    const lk = await lvOf('keep');
    for (const [q, id] of [['', 'K1'], ['&fx1129=0', 'K2']]) {
      const p = await open(SA + q, seed({ level: lk - 1, intro: done(['keep']) }));
      await playIn(p); const s = await spot(p, 'keep'); await shot(p, 'fx-L' + lk + '-keep-spotlight' + (q ? '-off' : ''));
      if (!q) item('K1', 'L' + lk + ' Blue Building look spotlight: the ring centre is a pixel pick() maps to a protected member (UX-120 / GD-120)', s.forced === 'keep' && s.hit && s.hit.keep === true && s.fx === true, JSON.stringify(s));
      else item('K2', 'L' + lk + ' with ?fx1129=0: the old ring (centre on a member that is not protected: the arch), A/B proof', s.forced === 'keep' && s.hit && s.hit.keep === false && s.fx === false, JSON.stringify(s));
      await close(p);
    }
    const lb = await lvOf('barrels');
    const p = await open(SA, seed({ level: lb - 1, intro: done(['barrels']) }));
    await playIn(p); const s = await spot(p, 'barrels'); await shot(p, 'fx-L' + lb + '-barrel-spotlight');
    item('K3', 'L' + lb + ' Barrels spotlight (same visibility rule): the ring centre is on a barrel', s.forced === 'barrels' && s.hit && /tank|barrel/i.test(s.hit.key || ''), JSON.stringify(s));
    await close(p);
  }
  // ================= K4 / K5 L1 mill B: framing after the lesson, the idle nudge, the win
  if (want('l1')) {
    const p = await open(SA, null);
    await playIn(p); await p.waitForFunction(() => { const t = window.__blast.tap2.tut(); return t.l1 && t.hole; }, null, { timeout: 60000, polling: 200 }).catch(() => {}); await p.waitForTimeout(900);
    const a = await p.evaluate(() => window.__blast.tap2.hand()), hx = Math.round(a.x), hy = Math.round(a.y);
    await p.touchscreen.tap(hx, hy); await p.waitForTimeout(700);
    const h2 = await p.evaluate(() => window.__blast.tap2.hand()), tx = Math.round(h2.on ? h2.x : hx), ty = Math.round(h2.on ? h2.y : hy);
    await p.touchscreen.tap(tx, ty); await p.waitForTimeout(120); await p.touchscreen.tap(tx, ty);
    await p.waitForFunction(() => window.__blast.state().phase !== 'plan', null, { timeout: 30000, polling: 100 }).catch(() => {});
    await p.waitForFunction(() => { const s = window.__blast.state(); return s.phase === 'plan' || s.screen !== 'game'; }, null, { timeout: 300000, polling: 200 }).catch(() => {});
    const t0 = Date.now(), S = () => p.evaluate(() => { const B = window.__blast, lb = document.getElementById('t2Lbl'), d = document.getElementById('t2Dim'); return { m: B.frame.measureStand(), hand: B.tap2.hand(), tb: B.tap2.tutB(), lbl: lb && !lb.classList.contains('hidden') ? lb.textContent : null, dim: !!(d && !d.classList.contains('hidden')), phase: B.state().phase, screen: B.state().screen, easing: B.frame.state().easing }; });
    let s = await S(), early = [];
    for (let k = 0; k < 40 && (s.easing || Date.now() - t0 < 1500); k++) { early.push(s.hand.on); await p.waitForTimeout(150); s = await S(); }
    await p.waitForTimeout(400); const s1 = await S(); early.push(s1.hand.on); await shot(p, 'fx-L1-millB-framed');
    const b = s1.m && s1.m.box, VW = 393, dx = b ? Math.round((b[0] + b[2]) / 2 - VW / 2) : null;
    item('K4', 'L1 after the lesson: mill B standing, sails included, inside the 16 px sides and the play rows, centred (|dx| <= 40) (GD-118)', s1.screen === 'game' && s1.phase === 'plan' && b && b[0] >= 16 && b[2] <= VW - 16 && b[1] >= s1.m.top - 2 && b[3] <= s1.m.bot + 2 && Math.abs(dx) <= 40 && s1.m.stand, JSON.stringify({ m: s1.m, dx, ms: Date.now() - t0 }));
    const wasEarly = early.some(Boolean), ms0 = Date.now() - t0;
    let s2 = null; for (let k = 0; k < 90; k++) { s2 = await S(); if (s2.hand.on) break; await p.waitForTimeout(200); }   // FIX-1130b: the first nudge at 8 s
    const ms1 = Date.now() - t0; if (s2.hand.on) await shot(p, 'fx-L1-millB-idle-hand');
    const okIdle = !wasEarly && s2.hand.on && s2.hand.mode === 'dbl' && !s2.lbl && !s2.dim && ms1 >= 7500;   // FIX-1130b GD-132: first nudge 8 s (was 5 s: 4500)
    // one single tap on a leg of B, then wait: the hand on that TNT + its label
    const leg = await p.evaluate(() => { const B = window.__blast, m = B.test.select('B:z+', 0)[0], v = m ? B.tap2.visPt(m.i) : null; return v ? { x: Math.round(v.x), y: Math.round(v.y) } : null; });
    if (leg) await p.touchscreen.tap(leg.x, leg.y); await p.waitForTimeout(300);
    const s3 = await S(), t1 = Date.now(); let s4 = null; for (let k = 0; k < 60; k++) { s4 = await S(); if (s4.lbl) break; await p.waitForTimeout(200); }
    const ms2 = Date.now() - t1; if (s4.lbl) await shot(p, 'fx-L1-millB-idle-tnt');
    const okTnt = !!leg && !s3.hand.on && s4.hand.on && s4.lbl === 'Double-tap the TNT!' && !s4.dim && ms2 >= 4000;
    // the double tap on that TNT (CDP touches with timestamps) wins
    let won = null; if (s4.hand.on) { const cdp = await p.context().newCDPSession(p), tt = Date.now() / 1000, pt = [{ x: Math.round(s4.hand.x), y: Math.round(s4.hand.y), id: 1 }];
      for (const [type, d] of [['touchStart', 0], ['touchEnd', 0.04], ['touchStart', 0.16], ['touchEnd', 0.2]]) await cdp.send('Input.dispatchTouchEvent', { type, touchPoints: type === 'touchStart' ? pt : [], timestamp: tt + d });
      won = await p.waitForFunction(() => { const s = window.__blast.state(); return s.screen === 'result' || (s.result && s.result.ok != null) || s.screen === 'title' ? { screen: s.screen, ok: s.result ? s.result.ok : null } : null; }, null, { timeout: 600000, polling: 300 }).then(h => h.jsonValue()).catch(() => null); }
    item('K5', 'L1 mill B (UX-124): no hand at first; after 8 s idle (GD-132) the hand double-taps a leg (no label, no dim); after one single tap and 5 s, the hand on that TNT + "Double-tap the TNT!"; its double tap wins',
      okIdle && okTnt && !!won && won.ok !== false, JSON.stringify({ early: wasEarly, idleMs: ms1, idle: { hand: s2.hand.on, mode: s2.hand.mode, lbl: s2.lbl, dim: s2.dim }, afterTap: { hand: s3.hand.on }, tntMs: ms2, tnt: { hand: s4.hand.on, lbl: s4.lbl, dim: s4.dim }, tb: s4.tb, won, ms0 }));
    await close(p);
  }
  // ================= K6 the card ribbons
  if (want('card')) {
    const lw = await lvOf('wreck'), lk = await lvOf('keep'), out = [];
    for (const [W, H, q, k, lv] of [[375, 667, '', 'wreck', lw], [393, 852, SA, 'wreck', lw], [375, 667, '', 'keep', lk]]) {
      const p = await open(q, seed({ level: lv - 1, bseen: k === 'wreck' ? {} : { wreck: 1, net: 1, sky: 1 }, bst: {}, intro: done([k]) }), W, H); let got = null;
      await playIn(p, async () => { if (got) return; await p.waitForTimeout(900);
        got = await p.evaluate(() => { const r = (s) => { const e = document.querySelector(s); if (!e || !e.getBoundingClientRect().width || getComputedStyle(e).display === 'none') return null; const b = e.getBoundingClientRect(); return { x: Math.round(b.left), r: Math.round(b.right), t: e.textContent, fs: parseFloat(getComputedStyle(e).fontSize), w: e.offsetWidth }; };
          const s = window.__blast.intro.state(), mat = document.getElementById('inCard').classList.contains('mat'); return { W: innerWidth, mat, rib: mat ? r('#inT') : r('#inS'), sub: mat ? null : r('#inT'), fit: s.ribFit, card: s.card }; });
        await shot(p, 'fx-card-' + k + '-' + W); });
      out.push(Object.assign({ k }, got)); await close(p);
    }
    const ok = out.every(o => o.rib && o.rib.x >= 16 && o.rib.r <= o.W - 16 && o.fit && o.fit.w <= o.fit.av + 1) && out.filter(o => o.k === 'wreck').every(o => o.rib.t === 'Wrecking Ball' && o.sub && o.sub.t === 'Unlocked!') && out.find(o => o.k === 'keep').rib.t.indexOf('New: ') === 0;
    item('K6', 'Cards (UX-125): the booster ribbon says its name ("Unlocked!" under the art), every ribbon >= 16 px from both edges at 375 / 393, the title fitted to the band', ok, JSON.stringify(out.map(o => ({ k: o.k, W: o.W, rib: o.rib, sub: o.sub && o.sub.t, fit: o.fit }))));
  }
  // ================= K7 the "+N" under the stamp (frozen still) / K8 a real L11 win
  if (want('plus')) {
    const p = await open(SA, seed({ level: 10, coins: 90 }));
    await playIn(p); await p.waitForTimeout(1500);
    const r = await p.evaluate(async () => {
      const st = document.getElementById('feelStamp'), pl = document.getElementById('uicPlus'), c = document.getElementById('coinPill').getBoundingClientRect();
      window.__blast.feelApi.stamp(); await new Promise(r => setTimeout(r, 150));
      pl.textContent = '+20'; pl.style.left = (c.left - 10) + 'px'; pl.style.top = (c.top + c.height / 2) + 'px';
      pl.animate([{ opacity: 0, transform: 'translate(-100%,-50%) scale(.6)' }, { opacity: 1, transform: 'translate(-100%,-50%) scale(1.15)', offset: 0.25 }, { opacity: 1, transform: 'translate(-100%,-60%) scale(1)', offset: 0.75 }, { opacity: 0, transform: 'translate(-100%,-75%) scale(1)' }], { duration: 1500, easing: 'ease-out' });
      st.getAnimations().concat(pl.getAnimations()).forEach(a => a.pause()); st.getAnimations()[0].currentTime = 900; pl.getAnimations()[0].currentTime = 750;
      await new Promise(r => requestAnimationFrame(() => requestAnimationFrame(r)));
      const ink = (e) => { const g = document.createRange(); g.selectNodeContents(e); const b = g.getBoundingClientRect(); return [Math.round(b.left), Math.round(b.top), Math.round(b.right), Math.round(b.bottom), +getComputedStyle(e).opacity]; };
      return { stamp: ink(st), plus: ink(pl), fx: window.__blast.fx29().ink };
    });
    await shot(p, 'fx-L11-plus-still');
    const gap = r.plus[1] - (r.stamp[3] + 8);
    item('K7', '"+N" under "CLEARED!" (stamp, then "+N" 150 ms later; frozen at 0.9 s): the words >= 12 px under the stamp words + 8 px shadow / outline', r.stamp[4] > 0.9 && r.plus[4] > 0.9 && gap >= 12, JSON.stringify(Object.assign({ gap }, r)));
    await close(p);
  }
  if (want('win') || want('plus')) {
    const p = await open(SA, seed({ level: 10, coins: 90 }));
    await playIn(p); await p.waitForTimeout(2500);
    await p.evaluate(() => { const ov = window.__ov = { fr: [] }, st = document.getElementById('feelStamp'), pl = document.getElementById('uicPlus');
      const ink = (e) => { const g = document.createRange(); g.selectNodeContents(e); return g.getBoundingClientRect(); };
      (function f() { const a = +getComputedStyle(st).opacity, b = +getComputedStyle(pl).opacity;
        if (a > 0.3 && b > 0.3) { const ia = ink(st), ib = ink(pl); ov.fr.push({ gap: ib.left < ia.right && ia.left < ib.right ? Math.round(ib.top - (ia.bottom + 8)) : 999, a: +a.toFixed(2), b: +b.toFixed(2) }); }
        if (ov.fr.length < 2000) requestAnimationFrame(f); })(); });
    for (let k = 0; k < 8; k++) { const s = await p.evaluate(() => window.__blast.state()); if (s.screen !== 'game') break;
      if (s.phase === 'plan') await p.evaluate(() => { const T = window.__blast.test; T.setStock({ tnt: 40 }); T.solve(); T.fire(); });
      await p.waitForFunction(() => { const s = window.__blast.state(); return s.screen !== 'game' || s.phase === 'plan' || s.phase === 'done'; }, null, { timeout: 300000, polling: 200 }).catch(() => {});
      const s2 = await p.evaluate(() => window.__blast.state()); if (s2.phase === 'done' || s2.screen !== 'game') break; }
    await p.waitForTimeout(6000);
    const r = await p.evaluate(() => ({ fr: window.__ov.fr, fx: window.__blast.fx29(), last: window.__blast.state().result }));
    const gaps = r.fr.map(x => x.gap), mn = gaps.length ? Math.min(...gaps) : null;
    item('K8', 'A real L11 win (its own plan, live): every frame with "CLEARED!" and "+N" both shown keeps the words >= 10 px apart (shadow / outline included)', gaps.length >= 1 && mn >= 10 && r.fx.plus >= 1, JSON.stringify({ frames: gaps.length, minGap: mn, plusAt: r.fx.plusAt, ink: r.fx.ink }));
    await close(p);
  }
  await browser.close();
  const fail = R.filter(r => !r.ok).length;
  fs.writeFileSync(path.join(SHOTS, 'check-fix1129.json'), JSON.stringify({ file: FILE, items: R, errs }, null, 1));
  console.log(`\n${R.length - fail} PASS / ${fail} FAIL, page errors ${errs.length}` + (errs.length ? '\n' + errs.slice(0, 5).join('\n') : ''));
  process.exit(fail || errs.length ? 1 : 0);
})().catch(e => { console.error(e); process.exit(2); });
