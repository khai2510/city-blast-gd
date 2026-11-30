#!/usr/bin/env node
/* City Blast! checks for FIX-1130b (tester round 30/11/2026, feedback/2026-11-30 DIGEST "3 fixes for the Lead" items 2-3, group A;
 * ?fx1130b=0 = before).
 *   NODE_PATH=/opt/node22/lib/node_modules BLAST_LIBS=<dir> flock /dev/shm/chrome.lock node src/main/check-fix1130b.js <game.html> [shots dir]
 *   env ONLY=keep|l1|win|up|rm (one section)
 * Libraries: BLAST_LIBS (three.min.js + rapier3d-compat-0.19.3/rapier.mjs). One headless Chrome, touch, 393 x 852 with ?sa=59,0,34,0
 * unless said. Prints PASS / FAIL, exits 1 on a FAIL or a page error.
 *   B1 UX-127 / U-4  L7 keep look spotlight: ring on a protected member (pick()), NO hand / ripple shown, still up at 3.3 s, gone by
 *                    itself at 4 s (3.8-5.5 s wall); the ?fx1130b=0 run shows the hand and ends at ~2.2 s (A/B)
 *   B2               the same spotlight ends at the player's first touch (a touch on the dim, away from BLAST), well before 4 s
 *   B3               the barrel spotlight (forced tap) still shows its hand
 *   B4 GD-132        L1 mill B after the lesson: no idle hand at 6.5 s, the hand by 8-12 s (first nudge 8 s); ?fx1130b=0: by 5-7.5 s
 *   B5 UX-126        real wins on L1, L7 and L11: from 0.45 s into the result (the ease is 400 ms) while "CLEARED!" shows (or up
 *                    to 1.8 s) the lot box centre is at 48-52 % of
 *                    the height in every sampled frame; the planning view carries no win offset (fx30b().cam null in plan)
 *   B6 UX-129        Upgrades at 375 and 393: the locked row's whole line shows (no ellipsis / clip), <= 2 lines, >= 8 px from the
 *                    "Lv.N" pill, the row >= 16 px from the screen sides, the pips under the line and inside the row
 *   B7 UX-128        Reduce Motion, 375 x 667, a real L11 win: every frame the "+N" shows, its drawn words (outline included) sit
 *                    >= 8 px under the meter's bottom edge where they share columns (?fx1130b=0 recorded for the A/B, not asserted) */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2] || 'index-main.html'), SHOTS = path.resolve(process.argv[3] || path.join(path.dirname(FILE), 'fix1130b-shots'));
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
async function open(q, save, vw, vh, extra) {
  const ctx = await browser.newContext(Object.assign({ viewport: { width: vw || 393, height: vh || 852 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 }, extra || {}));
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
const preCards = async (p) => { for (let k = 0; k < 6; k++) { const o = await p.evaluate(() => { const f = window.__blast.intro.pre ? window.__blast.intro.pre() : null, s = window.__blast.intro.state(); return f && f.open && s.card ? s.card : null; }); if (!o) return; await p.waitForTimeout(500); await tap(p, '#inBtn'); await p.waitForTimeout(400); } };
const playIn = async (p) => { await tap(p, '#play'); await p.waitForTimeout(1500); await preCards(p); if (await sheetUp(p)) await tap(p, '#bpPlay'); await plan(p); };
const shot = (p, n) => p.screenshot({ path: path.join(SHOTS, n + '.jpg'), type: 'jpeg', quality: 70 });
const lvOf = async (id) => { const p = await open('', seed({})); const o = await p.evaluate((id) => window.__blast.intro.lockLv(id) || (window.__blast.intro.sched().find(e => e.id === id) || {}).lv, id); await close(p); return o; };
// wait for a spotlight (or its skip); returns the wall time it went up
const spotUp = async (p, id) => { for (let k = 0; k < 300; k++) { const st = await p.evaluate(() => window.__blast.intro.state()); if (st.forced === id || st.log.some(x => x === 'skip:' + id)) return st.forced === id ? Date.now() : null; await p.waitForTimeout(50); } return null; };
const spotRead = (p) => p.evaluate(() => { const B = window.__blast, st = B.intro.state(), hd = document.getElementById('inHand'), rp = document.getElementById('inRip');
  const hand = !!(hd && hd.offsetWidth && getComputedStyle(hd).display !== 'none'), rip = !!(rp && getComputedStyle(rp).display !== 'none');
  let hit = null; if (st.hole) { const i = B.test.pickAt(st.hole.x, st.hole.y), m = i != null ? B.members().find(q => q.i === i) : null; hit = m ? { key: m.key, keep: !!m.keep } : { i }; }
  return { forced: st.forced, hole: st.hole && { x: Math.round(st.hole.x), y: Math.round(st.hole.y), r: st.hole.r }, hand, rip, hit, fx: st.fx1130b, lookMs: st.lookMs, log: st.log.slice(-6) }; });
// play the level's own plan to the end (as check-fix1129 K8); returns the last state
const winLive = async (p) => { for (let k = 0; k < 8; k++) { const s = await p.evaluate(() => window.__blast.state()); if (s.screen !== 'game') break;
    if (s.phase === 'plan') await p.evaluate(() => { const T = window.__blast.test; T.setStock({ tnt: 40 }); T.solve(); T.fire(); });
    await p.waitForFunction(() => { const s = window.__blast.state(); return s.screen !== 'game' || s.phase === 'plan' || s.phase === 'done'; }, null, { timeout: 300000, polling: 200 }).catch(() => {});
    const s2 = await p.evaluate(() => window.__blast.state()); if (s2.phase === 'done' || s2.screen !== 'game') break; } };

(async () => {
  browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  const want = (s) => !ONLY || ONLY === s;
  // ================= B1 / B2 / B3 the keep look spotlight, the barrel spotlight
  if (want('keep')) {
    const lk = await lvOf('keep');
    for (const q of ['', '&fx1130b=0']) {
      const p = await open(SA + q, seed({ level: lk - 1, intro: done(['keep']) }));
      await playIn(p); const t0 = await spotUp(p, 'keep'); await p.waitForTimeout(400);
      const a = await spotRead(p); await shot(p, 'b-L' + lk + '-keep-spotlight' + (q ? '-off' : ''));
      let at33 = null; if (!q) { const w = 3300 - (Date.now() - t0); if (w > 0) await p.waitForTimeout(w); at33 = await p.evaluate(() => window.__blast.intro.state().forced); }
      let endMs = null; for (let k = 0; k < 120; k++) { const f = await p.evaluate(() => window.__blast.intro.state().forced); if (!f) { endMs = Date.now() - t0; break; } await p.waitForTimeout(50); }
      const lm = await p.evaluate(() => window.__blast.intro.state().lookMs);
      if (!q) item('B1', 'L' + lk + ' keep look spotlight (UX-127 / U-4): ring on a protected member, no hand / ripple, still up at 3.3 s, ends by itself at 4 s', t0 && a.forced === 'keep' && a.hit && a.hit.keep === true && !a.hand && !a.rip && a.fx === true && at33 === 'keep' && lm >= 3900 && lm <= 4600 && endMs >= 3800 && endMs <= 5500, JSON.stringify({ a, at33, endMs, lookMs: lm }));
      else item('B1b', 'L' + lk + ' with ?fx1130b=0: the hand shows and the spotlight ends at ~2.2 s (A/B proof)', t0 && a.forced === 'keep' && a.hand && a.fx === false && lm >= 2100 && lm <= 3200, JSON.stringify({ a, endMs, lookMs: lm }));
      await close(p);
    }
    { const p = await open(SA, seed({ level: lk - 1, intro: done(['keep']) }));
      await playIn(p); const t0 = await spotUp(p, 'keep'); await p.waitForTimeout(800);
      const h = await p.evaluate(() => window.__blast.intro.state().hole), b = await rect(p, '#blast');
      // a touch on the dim, away from the ring and from BLAST: the top-left of the play area
      const x = 40, y = Math.round(h ? Math.max(170, h.y - 120) : 220); const tt = Date.now(); await p.touchscreen.tap(x, y); await p.waitForTimeout(300);
      const s = await p.evaluate(() => { const st = window.__blast.intro.state(); return { forced: st.forced, lookMs: st.lookMs, log: st.log.slice(-5), placed: window.__blast.state().placed }; });
      item('B2', 'L' + lk + ' keep look spotlight ends at the first touch (well before 4 s); the touch places nothing', t0 && !s.forced && s.lookMs != null && s.lookMs < 3000 && s.log.some(l => /^look(Touch|Tap):keep/.test(l)) && !(s.placed > 0), JSON.stringify({ s, touchAt: tt - t0, blast: b }));
      await close(p); }
    const lb = await lvOf('barrels');
    const p = await open(SA, seed({ level: lb - 1, intro: done(['barrels']) }));
    await playIn(p); const t0 = await spotUp(p, 'barrels'); await p.waitForTimeout(400); const s = await spotRead(p); await shot(p, 'b-L' + lb + '-barrel-spotlight');
    item('B3', 'L' + lb + ' barrel spotlight (forced tap) keeps its hand', t0 && s.forced === 'barrels' && s.hand && s.hit && /tank|barrel/i.test(s.hit.key || ''), JSON.stringify(s));
    await close(p);
  }
  // ================= B4 L1 mill B: the first idle nudge at 8 s
  if (want('l1')) {
    for (const q of ['', '&fx1130b=0']) {
      const p = await open(SA + q, null);
      await playIn(p); await p.waitForFunction(() => { const t = window.__blast.tap2.tut(); return t.l1 && t.hole; }, null, { timeout: 60000, polling: 200 }).catch(() => {}); await p.waitForTimeout(900);
      const a = await p.evaluate(() => window.__blast.tap2.hand()), hx = Math.round(a.x), hy = Math.round(a.y);
      await p.touchscreen.tap(hx, hy); await p.waitForTimeout(700);
      const h2 = await p.evaluate(() => window.__blast.tap2.hand()), tx = Math.round(h2.on ? h2.x : hx), ty = Math.round(h2.on ? h2.y : hy);
      await p.touchscreen.tap(tx, ty); await p.waitForTimeout(120); await p.touchscreen.tap(tx, ty);
      await p.waitForFunction(() => window.__blast.state().phase !== 'plan', null, { timeout: 30000, polling: 100 }).catch(() => {});
      await p.waitForFunction(() => { const s = window.__blast.state(); return s.phase === 'plan' || s.screen !== 'game'; }, null, { timeout: 300000, polling: 200 }).catch(() => {});
      const t0 = Date.now(), S = () => p.evaluate(() => ({ hand: window.__blast.tap2.hand().on, tb: window.__blast.tap2.tutB(), opening: window.__blast.frame.opening ? window.__blast.frame.opening() : false }));
      // the clock starts when tap2 starts counting (plan, after the opening camera)
      let s = await S(); for (let k = 0; k < 60 && s.opening; k++) { await p.waitForTimeout(100); s = await S(); }
      const t1 = Date.now(); let at65 = null, onMs = null;
      for (let k = 0; k < 120; k++) { const ms = Date.now() - t1; s = await S(); if (at65 == null && ms >= 6500) at65 = s.hand; if (s.hand) { onMs = ms; break; } await p.waitForTimeout(150); }
      if (!q) { await shot(p, 'b-L1-millB-first-nudge'); item('B4', 'L1 mill B (GD-132): no idle hand at 6.5 s, the first nudge at 8 s (seen 7-12 s after the opening settles: tap2 starts counting a little before)', at65 === false && onMs >= 7000 && onMs <= 12000 && s.tb.fx1130b === true, JSON.stringify({ at65, onMs, tb: s.tb, preOpening: t1 - t0 })); }
      else item('B4b', 'L1 mill B with ?fx1130b=0: the first nudge at 5 s (seen 4-7.5 s: tap2 starts counting a little before; A/B proof)', onMs >= 4000 && onMs <= 7500 && s.tb.fx1130b === false, JSON.stringify({ onMs, tb: s.tb }));
      await close(p);
    }
  }
  // ================= B5 the win camera on L1, L7, L11
  if (want('win')) {
    const lk = await lvOf('keep'), out = [];
    for (const [lv, q] of [[1, ''], [lk, ''], [11, ''], [11, '&fx1130b=0']]) {
      const p = await open(SA + q, seed({ level: lv - 1, coins: 90 }));
      await playIn(p); await p.waitForTimeout(2500);
      const pl = await p.evaluate(() => { const f = window.__blast.fx30b(); return { cam: f.cam || null, offY: window.__blast.state ? null : null }; });
      await p.evaluate(() => { const ov = window.__ov30 = { fr: [], r0: 0 }, st = document.getElementById('feelStamp');
        (function f() { const B = window.__blast, s = B.state();
          if (s.screen === 'result' && !ov.r0) ov.r0 = performance.now();
          const a = +getComputedStyle(st).opacity;
          const dt = performance.now() - ov.r0; if (ov.r0 && dt >= 450 && (a > 0.05 || dt <= 1800)) { const x = B.fx30b(); if (x.lot) ov.fr.push({ t: Math.round(performance.now() - ov.r0), cy: +(x.lot.cy / x.H).toFixed(3), y0: x.lot.y0, y1: x.lot.y1, k: x.cam ? x.cam.k : null }); }
          if (ov.fr.length < 400 && (!ov.r0 || performance.now() - ov.r0 < 4000)) requestAnimationFrame(f); })(); });
      await winLive(p);
      await p.waitForFunction(() => window.__ov30.r0 && performance.now() - window.__ov30.r0 > 1200, null, { timeout: 120000, polling: 200 }).catch(() => {});
      await shot(p, 'b-L' + lv + '-win' + (q ? '-off' : ''));
      await p.waitForTimeout(1500);
      const r = await p.evaluate(() => ({ fr: window.__ov30.fr, res: window.__blast.state().result, by: window.__blast.fx30b().camBy, log: window.__blast.polish.log().filter(x => /^cam/.test(x)).slice(-3) }));
      const cys = r.fr.map(f => f.cy); out.push({ lv, q, frames: cys.length, min: cys.length ? Math.min(...cys) : null, max: cys.length ? Math.max(...cys) : null, by: r.by, plan: pl.cam, log: r.log, ok: r.res && r.res.ok });
      await close(p);
    }
    const on = out.filter(o => !o.q), off = out.find(o => o.q);
    item('B5', 'Wins on L1, L' + lk + ', L11 (UX-126): from 0.45 s into the result (the 400 ms ease) while CLEARED! shows (or up to 1.8 s) the lot box centre sits at 48-52 % of the height in every frame; no win offset while planning',
      on.every(o => o.ok !== false && o.frames >= 1 && o.min >= 0.48 && o.max <= 0.52 && o.by === 'lot' && o.plan === null), JSON.stringify(out));
    console.log('     A/B ?fx1130b=0 L11: lot centre ' + (off ? off.min + '-' + off.max : 'n/a'));
  }
  // ================= B6 Upgrades, the locked row
  if (want('up')) {
    const out = [];
    for (const [W, H] of [[375, 667], [393, 852]]) {
      const p = await open('', seed({ level: 14, coins: 480, bseen: {} }), W, H);
      const tabs = await p.$$('#ulTabs .ulTab'); let ui = null; for (const t of tabs) if (/Upgrades/i.test(await t.textContent())) ui = t;
      const bb = await ui.boundingBox(); await p.touchscreen.tap(bb.x + bb.width / 2, bb.y + bb.height / 2); await p.waitForTimeout(1500);
      const m = await p.evaluate(() => { const d = [...document.querySelectorAll('#ups .up2')].find(x => x.querySelector('.pb2.lock')); if (!d) return null; d.scrollIntoView({ block: 'center' });
        const R = e => { const r = e.getBoundingClientRect(); return [Math.round(r.left), Math.round(r.top), Math.round(r.right), Math.round(r.bottom)]; };
        const ef = d.querySelector('.ef2'), g = document.createRange(); g.selectNodeContents(ef); const cs = getComputedStyle(ef), pp = d.querySelector('.pip2');
        const tops = new Set([...g.getClientRects()].map(r => Math.round(r.top))); const ink = g.getBoundingClientRect();
        return { W: innerWidth, id: d.dataset.id, txt: ef.textContent, row: R(d), ink: [Math.round(ink.left), Math.round(ink.top), Math.round(ink.right), Math.round(ink.bottom)], ef: R(ef), sw: ef.scrollWidth, cw: ef.clientWidth, sh: ef.scrollHeight, ch: ef.clientHeight,
          lines: tops.size, ellipsis: cs.textOverflow === 'ellipsis' && cs.whiteSpace === 'nowrap', pill: R(d.querySelector('.pb2')), pip: R(pp), pipVis: getComputedStyle(pp).visibility, fx: window.__blast.fx30b() }; });
      await p.waitForTimeout(300); await shot(p, 'b-upgrades-' + W);
      out.push(m); await close(p);
    }
    const ok = out.every(m => m && m.txt === 'Unlocks with your first booster' && !m.ellipsis && m.sw <= m.cw + 1 && m.lines <= 2 && m.ink[2] <= m.pill[0] - 8 && m.row[0] >= 16 && m.row[2] <= m.W - 16
      && m.ink[3] <= m.row[3] - 3 && (m.pipVis === 'hidden' || (m.pip[1] >= m.ink[3] + 2 && m.pip[3] <= m.row[3] - 3)));
    item('B6', 'Upgrades (UX-129) at 375 / 393: the locked line shows whole (no ellipsis), <= 2 lines, >= 8 px from the Lv pill, row >= 16 px from the sides, pips under it inside the row', ok, JSON.stringify(out.map(m => m && { W: m.W, id: m.id, row: m.row, ink: m.ink, lines: m.lines, sw: m.sw, cw: m.cw, pill: m.pill, pip: m.pip, pipVis: m.pipVis })));
  }
  // ================= B7 Reduce Motion "+N" vs the meter at 375 (a real L11 win)
  if (want('rm')) {
    const out = [];
    for (const q of ['', '&fx1130b=0']) {
      const p = await open(q, seed({ level: 10, coins: 90 }), 375, 667, { reducedMotion: 'reduce' });
      await playIn(p); await p.waitForTimeout(2500);
      await p.evaluate(() => { const ov = window.__ov7 = { fr: [] }, pl = document.getElementById('uicPlus'), mt = document.getElementById('meter');
        (function f() { const b = +getComputedStyle(pl).opacity;
          if (b > 0.3 && pl.textContent) { const g = document.createRange(); g.selectNodeContents(pl); const ib = g.getBoundingClientRect(), mr = mt.getBoundingClientRect(), sw = (parseFloat(getComputedStyle(pl).webkitTextStrokeWidth) || 0) / 2;
            const share = ib.right + sw > mr.left && ib.left - sw < mr.right;
            ov.fr.push({ gap: share ? Math.round(ib.top - sw - mr.bottom) : 999, ink: [Math.round(ib.left - sw), Math.round(ib.top - sw), Math.round(ib.right + sw), Math.round(ib.bottom + sw)], m: [Math.round(mr.left), Math.round(mr.top), Math.round(mr.right), Math.round(mr.bottom)], t: pl.textContent }); }
          if (ov.fr.length < 1500) requestAnimationFrame(f); })(); });
      await winLive(p);
      await p.waitForFunction(() => window.__ov7.fr.length > 0, null, { timeout: 120000, polling: 50 }).catch(() => {});
      await shot(p, 'b-L11-rm-plus-375' + (q ? '-off' : ''));
      await p.waitForTimeout(3000);
      const r = await p.evaluate(() => ({ fr: window.__ov7.fr, fx: window.__blast.fx30b(), rm: document.documentElement.classList.contains('rm') || matchMedia('(prefers-reduced-motion: reduce)').matches }));
      const gaps = r.fr.map(f => f.gap); out.push({ q, rm: r.rm, frames: gaps.length, minGap: gaps.length ? Math.min(...gaps) : null, first: r.fr[0] || null, fx: r.fx.on ? { rm: r.fx.rm, last: r.fx.rmLast } : null });
      await close(p);
    }
    const on = out.find(o => !o.q), off = out.find(o => o.q);
    item('B7', 'Reduce Motion 375 x 667, a real L11 win (UX-128): in every frame the "+N" shows, its drawn words (outline incl.) are >= 8 px under the meter where they share columns', on.rm && on.frames >= 1 && on.minGap >= 8, JSON.stringify(on));
    console.log('     A/B ?fx1130b=0: min gap ' + (off ? off.minGap : 'n/a') + ' ' + JSON.stringify(off && off.first));
  }
  await browser.close();
  const fail = R.filter(r => !r.ok).length;
  fs.writeFileSync(path.join(SHOTS, 'check-fix1130b.json'), JSON.stringify({ file: FILE, items: R, errs }, null, 1));
  console.log(`\n${R.length - fail} PASS / ${fail} FAIL, page errors ${errs.length}` + (errs.length ? '\n' + errs.slice(0, 5).join('\n') : ''));
  process.exit(fail || errs.length ? 1 : 0);
})().catch(e => { console.error(e); process.exit(2); });
