#!/usr/bin/env node
/* City Blast! checks for FIX-1201b (tester round 01/12/2026, feedback/2026-12-01 uxui.md UX-132 / 133 / 134 / 135, group A;
 * ?fx1201b=0 = before).
 *   NODE_PATH=/opt/node22/lib/node_modules BLAST_LIBS=<dir> flock /dev/shm/chrome.lock node src/main/check-fix1201b.js <game.html> [shots dir]
 *   env ONLY=fail|map|buy (one section)
 * Libraries: BLAST_LIBS (three.min.js + rapier3d-compat-0.19.3/rapier.mjs). One headless Chrome, touch, real taps (Playwright
 * touchscreen / CDP touch events), every item at 375 x 667 and at 393 x 852 (?sa=59,0,34,0, the iPhone 15 inset), plus the same
 * screen on ?fx1201b=0. Prints PASS / FAIL, exits 1 on a FAIL or a page error. Shots: b-<item>-<width>[-off].jpg.
 *   F1 UX-132  a real fail (1 TNT, one tap, BLAST): the card's tick carries "85%" (the level's goal), in the HUD tick label's style
 *              (#mPass::after: same font family / size 16 / colour / outline), centred on the tick (+-1 px), its bottom 2 px over the
 *              tick top, inside the card and clear of the other card parts; ?fx1201b=0: no label (today)
 *   M1 UX-134  City Map (save at Level 24): every cleared / locked round node on screen answers a hit at 8 points on a 48 px circle
 *              round its centre (axes + diagonals, 23.5 px out), the art box is the same size as on ?fx1201b=0, and no two nodes'
 *              hit circles overlap; ?fx1201b=0 at 375: the 48 px circle misses (the 43 px node, today)
 *   M2 UX-135  a touch held on a locked node shows the pressed state (fxPr, moved down, darker), gone <= 0.5 s after the finger lifts;
 *              the tap's shake runs (fx1201bShake) and moves the node >= 4 px sideways; the same held touch on a cleared node shows the
 *              pressed state; with Reduce Motion (Settings, save.rm) the pressed state shows and no shake runs; the screen stays the
 *              Map (no toast, no level); ?fx1201b=0: no pressed state, the old 2-3 px shake
 *   B1 UX-133  Boss Level 24 sheet ▸ "+" on Sky Strike ▸ "Get more": the buy button reads the coin + "300" only (no "×"), the "×3"
 *              sits on the art as a count badge (>= 16 px text, its box overlapping the art's top-right corner, inside the card), the
 *              button keeps its size; ?fx1201b=0: "×3 300" on the button, no badge (today) */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2] || 'index-main.html'), SHOTS = path.resolve(process.argv[3] || path.join(path.dirname(FILE), 'fix1201b-shots'));
const ONLY = process.env.ONLY || '', SA = '&sa=59,0,34,0';
const LIBS = [process.env.BLAST_LIBS, process.env.CB_LIBS, '/home/user/floormen/games/blast/native/www/vendor'].filter(Boolean);
const lib = (...names) => { for (const d of LIBS) for (const n of names) { const f = path.join(d, n); if (fs.existsSync(f)) return f; } throw new Error('lib not found: ' + names.join(' / ') + ' (set BLAST_LIBS)'); };
const THREE = lib('three.min.js', 'three-r128.min.js'), RAPIER = lib('rapier3d-compat-0.19.3/rapier.mjs', 'rapier3d-compat-0.19.3.mjs');
fs.mkdirSync(SHOTS, { recursive: true });
const K = 'blastRush.save.v2', R = [], errs = [];
const SIG = (() => { const m = fs.readFileSync(FILE, 'utf8').match(/SLOTS = (\[[-0-9,]+\])/); return m ? 's:' + m[1].slice(1, -1) : null; })();
const ALL = ['tnt', 'timber', 'dbltap', 't2l1', 't2l2', 't2ref', 'blast', 'brick', 'concrete', 'keep', 'rotate', 'steel', 'wreck', 'steps', 'rc', 'net', 'glass', 'sky', 'barrels', 'trap'];
const done = () => { const o = {}; ALL.forEach(k => { o[k] = { c: 1, f: 1 }; }); return o; };
const seed = (o) => `(()=>{try{if(!sessionStorage.getItem('fxSeed')){sessionStorage.setItem('fxSeed','1');${SIG ? `localStorage.setItem('${K}.lv7o','${SIG}');` : ''}localStorage.setItem('${K}',${JSON.stringify(JSON.stringify(Object.assign({ cv: 6, level: 0, coins: 0, upg: { power: 0, charge: 0, magnet: 0, slowmo: 0 }, best: {}, mute: true, music: false, tutv: 2, intro: done(), zh: 1, bseen: { wreck: 1, net: 1, sky: 1 }, bst: {} }, o)))});}}catch(e){}})()`;
const item = (id, name, ok, note) => { R.push({ id, name, ok: !!ok, note: note == null ? '' : String(note) }); console.log((ok ? 'PASS ' : 'FAIL ') + id.padEnd(5) + name + (note != null && note !== '' ? '  [' + note + ']' : '')); };
const SIZES = [[375, 667, ''], [393, 852, SA]];
let browser;
async function open(q, save, vw, vh) {
  const ctx = await browser.newContext({ viewport: { width: vw, height: vh }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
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
const settled = (p) => p.waitForFunction(() => { const s = window.__blast.frame.state(); return !s || !s.live || s.settled; }, null, { timeout: 180000, polling: 250 }).catch(() => {});
const members = (p) => p.evaluate(() => window.__blast.members().filter(m => m.onScreen && m.pickable));
// a quick real fail (check-r22's): 1 TNT, one tap on a member once the framing settled (repeated if nothing was placed), BLAST
const fail = async (p) => { await p.evaluate(() => window.__blast.test.setStock({ tnt: 1 })); await settled(p);
  for (let k = 0; k < 4; k++) { const m = await members(p); if (m[k % m.length]) await p.touchscreen.tap(m[k % m.length].sx, m[k % m.length].sy); await p.waitForTimeout(500); if (await p.evaluate(() => window.__blast.state().placed > 0 || window.__blast.state().phase !== 'plan')) break; await settled(p); }
  if (await p.evaluate(() => window.__blast.state().phase === 'plan')) await tap(p, '#blast'); await p.waitForFunction(() => window.__blast.state().screen === 'result', null, { timeout: 600000, polling: 300 }); await p.waitForTimeout(1800); };
const toMap = async (p) => { await tap(p, '#uicMapB'); await p.waitForTimeout(2500); };
// the visible cleared / locked round nodes (not the current one, not the boss art)
const nodes = (p) => p.evaluate(() => [...document.querySelectorAll('#cityMap .cmN')].filter(e => !e.classList.contains('cur') && !e.classList.contains('boss')).map(e => { const r = e.getBoundingClientRect(); return { i: +e.dataset.i, lock: e.classList.contains('lock'), x: r.left + r.width / 2, y: r.top + r.height / 2, w: r.width, h: r.height }; })
  .filter(n => n.y - 30 > 0 && n.y + 30 < innerHeight && n.x - 30 > 0 && n.x + 30 < innerWidth && (() => { const t = document.elementFromPoint(n.x, n.y); return t && t.closest && t.closest('.cmN') && +t.closest('.cmN').dataset.i === n.i; })()));
const hit48 = (p, ns) => p.evaluate((ns) => ns.map(n => { const e = document.querySelector('#cityMap .cmN[data-i="' + n.i + '"]'), d = 23.5, q = d / Math.SQRT2;
  const pts = [[d, 0], [-d, 0], [0, d], [0, -d], [q, q], [q, -q], [-q, q], [-q, -q]];
  const own = (x, y) => { const t = document.elementFromPoint(x, y); return t && (t === e || e.contains(t)); };
  // a point the node does not get must go to another control that keeps its taps (the Play button, the current / boss node)
  const blk = pts.filter(([dx, dy]) => !own(n.x + dx, n.y + dy)).map(([dx, dy]) => { const t = document.elementFromPoint(n.x + dx, n.y + dy), b = t && t.closest && t.closest('button');
    return b ? (b.id || b.className) : '-' + (t && (t.id || t.className || t.tagName)); });
  // the node's own hit extent along each axis (0.5 px steps from the centre)
  const run = (sx, sy) => { let d = 0; while (d < 60 && own(n.x + sx * (d + 0.5), n.y + sy * (d + 0.5))) d += 0.5; return d; };
  return { n: 8 - blk.length, blk, h: run(1, 0) + run(-1, 0), v: run(0, 1) + run(0, -1) }; }), ns);
const cdpTouch = async (p, type, x, y) => { const c = p.__cdp || (p.__cdp = await p.context().newCDPSession(p)); await c.send('Input.dispatchTouchEvent', { type, touchPoints: type === 'touchEnd' || type === 'touchCancel' ? [] : [{ x, y }] }); };
const nodeRead = (p, i) => p.evaluate((i) => { const e = document.querySelector('#cityMap .cmN[data-i="' + i + '"]'), cs = getComputedStyle(e);
  return { cls: e.className, tf: cs.transform, filter: cs.filter, anims: e.getAnimations().filter(a => a.playState === 'running').map(a => a.animationName) }; }, i);
// the widest sideways move of the shake (reads the running animation at its keyframes' times, puts the time back)
const shakeAmp = (p, i) => p.evaluate((i) => { const e = document.querySelector('#cityMap .cmN[data-i="' + i + '"]'), a = e.getAnimations().find(a => /Shake/i.test(a.animationName)); if (!a) return null;
  const t0 = a.currentTime, d = a.effect.getComputedTiming().duration; a.pause();
  a.currentTime = d; const xr = e.getBoundingClientRect().left; let mm = 0; for (let k = 0; k <= 20; k++) { a.currentTime = d * k / 20; mm = Math.max(mm, Math.abs(e.getBoundingClientRect().left - xr)); }
  a.currentTime = t0; a.play(); return { name: a.animationName, ms: Math.round(d), px: +mm.toFixed(1) }; }, i);

(async () => {
  browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  const want = (s) => !ONLY || ONLY === s;
  // ================= F1 UX-132 the fail card's tick label
  if (want('fail')) for (const [vw, vh, sa] of SIZES) {
    const got = {};
    for (const q of ['', '&fx1201b=0']) {
      const p = await open(sa + q, seed({ level: 2, coins: 0 }), vw, vh);
      await playIn(p); await fail(p);
      got[q ? 'off' : 'on'] = await p.evaluate(() => {
        const rs = document.getElementById('result'), mp = document.getElementById('rmPass'), a = getComputedStyle(mp, '::after'), hud = getComputedStyle(document.getElementById('mPass'), '::after');
        const tr = mp.getBoundingClientRect(), card = rs.querySelector('.card').getBoundingClientRect(), fsz = parseFloat(a.fontSize);
        const shown = a.display !== 'none' && a.content !== 'none' && a.content !== 'normal' && a.content !== '""' && a.visibility !== 'hidden' && parseFloat(a.opacity) > 0;
        // the label box: centred on the tick (translateX(-50%)), bottom = the tick's bottom - its `bottom` (calc(100% + 2px) of the tick), one 16 px line
        const bot = tr.bottom - parseFloat(a.bottom), lab = { x0: tr.left + tr.width / 2 - 20, x1: tr.left + tr.width / 2 + 20, y0: bot - fsz, y1: bot };
        const hits = [...rs.querySelectorAll('.card *')].filter(e => { if (e.id === 'rmPass' || e.id === 'rMeter' || e.id === 'rmFill' || e.closest('#rMeter')) return false; const r = e.getBoundingClientRect(), cs = getComputedStyle(e);
          return r.width > 0 && r.height > 0 && cs.visibility !== 'hidden' && cs.display !== 'none' && parseFloat(cs.opacity) > 0 && !e.contains(document.getElementById('rMeter')) && r.left < lab.x1 && lab.x0 < r.right && r.top < lab.y1 && lab.y0 < r.bottom; }).map(e => e.id || e.className || e.tagName);
        return { fail: !window.__blast.state().result.ok, fxFail: rs.classList.contains('fxFail'), shown, content: a.content, t: mp.dataset.t, fs: fsz, font: a.fontFamily, col: a.color, stroke: a.webkitTextStrokeWidth, hud: { font: hud.fontFamily, fs: parseFloat(hud.fontSize), col: hud.color, stroke: hud.webkitTextStrokeWidth },
          tf: a.transform, left: a.left, gap: +(parseFloat(a.bottom) - tr.height).toFixed(1), tick: { x: Math.round(tr.left + tr.width / 2), top: Math.round(tr.top) }, lab: { y0: Math.round(lab.y0), y1: Math.round(lab.y1) }, inCard: lab.y0 >= card.top && lab.y1 <= card.bottom, hits };
      });
      await shot(p, 'b-fail-' + vw + (q ? '-off' : '')); await close(p);
    }
    const a = got.on, b = got.off;
    item('F1-' + vw, 'UX-132 ' + vw + ': the fail card tick carries "' + (a.t || '?') + '" in the HUD tick label style (16 px, same font / colour / outline), centred on the tick, just above it, inside the card, clear of the other parts',
      a.fail && a.fxFail && a.shown && a.content === '"' + a.t + '"' && /^\d+%$/.test(a.t) && a.fs === 16 && a.fs === a.hud.fs && a.font === a.hud.font && a.col === a.hud.col && a.stroke === a.hud.stroke && a.gap >= 1 && a.gap <= 4 && a.inCard && !a.hits.length,
      JSON.stringify(a));
    item('F1o-' + vw, 'UX-132 ' + vw + ' ?fx1201b=0: no label on the tick (today)', b.fail && !b.fxFail && !b.shown, JSON.stringify({ shown: b.shown, content: b.content, fxFail: b.fxFail }));
  }
  // ================= M1 / M2 UX-134 hit area, UX-135 pressed state + lock shake
  if (want('map')) for (const [vw, vh, sa] of SIZES) {
    const got = {};
    for (const q of ['', '&fx1201b=0']) {
      const p = await open(sa + q, seed({ level: 23, coins: 480 }), vw, vh);
      await toMap(p);
      const ns = await nodes(p), h = await hit48(p, ns);
      // no two hit circles overlap: centre distance >= the hit diameter
      const dia = await p.evaluate(() => { const f = window.__blast.fx1201b; return f && f.hit ? f.hit.css : null; });
      let minD = 1e9; ns.forEach((a, i) => ns.forEach((b, j) => { if (j > i) minD = Math.min(minD, Math.hypot(a.x - b.x, a.y - b.y)); }));
      await shot(p, 'b-map-' + vw + (q ? '-off' : ''));
      const lk = ns.find(n => n.lock), dn = ns.find(n => !n.lock);
      // M2 a held touch on the locked node, then its release (= the tap: the existing click handler shakes it)
      await cdpTouch(p, 'touchStart', lk.x, lk.y); await p.waitForTimeout(250);
      const held = await nodeRead(p, lk.i); if (!q) await shot(p, 'b-map-' + vw + '-press');
      await cdpTouch(p, 'touchEnd'); await p.waitForTimeout(30);
      const amp = await shakeAmp(p, lk.i); await p.waitForTimeout(500);
      const after = await nodeRead(p, lk.i), scr = await p.evaluate(() => ({ map: !document.getElementById('cityMap').classList.contains('hidden'), screen: window.__blast.state().screen }));
      // the cleared node: pressed while held, then the touch is cancelled (a lift would start that level, which is not this fix)
      await cdpTouch(p, 'touchStart', dn.x, dn.y); await p.waitForTimeout(250); const heldD = await nodeRead(p, dn.i); await cdpTouch(p, 'touchCancel'); await p.waitForTimeout(500);
      const afterD = await nodeRead(p, dn.i);
      got[q ? 'off' : 'on'] = { n: ns.length, w: +ns[0].w.toFixed(1), hits: h, dia, minD: +minD.toFixed(1), lk: lk.i + 1, held, amp, after, scr, dn: dn.i + 1, heldD, afterD };
      await close(p);
    }
    const a = got.on, b = got.off, pressed = (r) => /\bfxPr\b/.test(r.cls) && /matrix\(1, 0, 0, 1, 0, [1-9]/.test(r.tf) && /brightness/.test(r.filter);
    const ctl = (x) => x.blk.every(c => /^cmPlay$|\bcmN\b.*\b(cur|boss)\b/.test(c)), ext = (x) => Math.min(x.h, x.v), sum = (o) => o.hits.map(x => x.n + '/8 ' + x.h + 'x' + x.v).join(', ');
    item('M1-' + vw, 'UX-134 ' + vw + ': all ' + a.n + ' cleared / locked nodes on screen have a hit area >= 44 x 44 (min ' + Math.min(...a.hits.map(ext)) + ' px; art ' + a.w + ' px as before; hit circle ' + a.dia + ' px) and answer at the 8 points of a 48 px circle except where the Play button / current node keeps its taps; no two hit circles overlap (closest centres ' + a.minD + ' px)',
      a.n >= 4 && a.hits.every(x => ext(x) >= 44 && ctl(x)) && a.hits.filter(x => x.n === 8).length >= a.n - 2 && Math.abs(a.w - b.w) < 0.2 && a.dia >= 48 && a.minD >= a.dia, JSON.stringify({ on: sum(a), blocked: a.hits.map(x => x.blk), dia: a.dia, minD: a.minD, off: sum(b), offW: b.w }));
    item('M2-' + vw, 'UX-135 ' + vw + ': a held touch on locked node ' + a.lk + ' shows the pressed state, gone after the lift; the tap shakes it ' + (a.amp && a.amp.px) + ' px sideways (>= 4); cleared node ' + a.dn + ' shows the pressed state while held; still the Map',
      pressed(a.held) && !/\bfxPr\b/.test(a.after.cls) && a.amp && a.amp.name === 'fx1201bShake' && a.amp.px >= 4 && a.amp.ms <= 300 && pressed(a.heldD) && !/\bfxPr\b/.test(a.afterD.cls) && a.scr.map && a.scr.screen !== 'game',
      JSON.stringify({ held: a.held, amp: a.amp, after: a.after.cls, heldD: a.heldD, afterD: a.afterD.cls, scr: a.scr }));
    item('M3-' + vw, 'UX-134 / 135 ' + vw + ' ?fx1201b=0 (today): no pressed state, the old shake (' + (b.amp && b.amp.px) + ' px)' + (vw === 375 ? ', and no node answers on the whole 48 px circle (43 px art)' : ''),
      !/\bfxPr\b/.test(b.held.cls) && !/\bfxPr\b/.test(b.heldD.cls) && b.amp && b.amp.name === 'cantShake' && (vw !== 375 || b.hits.every(x => x.n < 8)), JSON.stringify({ hits: b.hits.map(x => x.n + '/8 ' + x.h + 'x' + x.v), held: b.held.cls, amp: b.amp }));
    // Reduce Motion (Settings, save.rm): the pressed state, no shake
    const p = await open(sa, seed({ level: 23, coins: 480 }), vw, vh);
    await p.evaluate(() => window.__blast.juice.reduced(true));   // = Settings ▸ Reduce motion (save.rm; the seed loader drops rm)
    await toMap(p); const ns = await nodes(p), lk = ns.find(n => n.lock);
    await cdpTouch(p, 'touchStart', lk.x, lk.y); await p.waitForTimeout(250); const held = await nodeRead(p, lk.i);
    await cdpTouch(p, 'touchEnd'); await p.waitForTimeout(30); const r = await nodeRead(p, lk.i), rm = await p.evaluate(() => document.documentElement.classList.contains('rm'));
    await p.waitForTimeout(400); const shk = await p.evaluate((i) => /\bshake\b/.test(document.querySelector('#cityMap .cmN[data-i="' + i + '"]').className), lk.i);
    item('M4-' + vw, 'UX-135 ' + vw + ' Reduce Motion: the pressed state shows, the tap reaches the node (shake class set) but no shake animation runs', rm && pressed(held) && shk && !r.anims.length, JSON.stringify({ rm, held, after: r, shk }));
    await close(p);
  }
  // ================= B1 UX-133 "Get more": pack size on the art, price on the button
  if (want('buy')) for (const [vw, vh, sa] of SIZES) {
    const got = {};
    for (const q of ['', '&fx1201b=0']) {
      const p = await open(sa + q, seed({ level: 23, coins: 480 }), vw, vh);
      await tap(p, '#play'); await p.waitForTimeout(1500); await preCards(p);
      if (!(await sheetUp(p))) throw new Error('no Boss sheet');
      await tap(p, '#bPick .bpt[data-k="sky"]'); await p.waitForTimeout(800);
      got[q ? 'off' : 'on'] = await p.evaluate(() => {
        const bb = document.getElementById('bbBuy'), ic = document.getElementById('bbIcon'), card = document.querySelector('#bBuy .bcard'), g = ic.querySelector('.fxQty'), art = ic.querySelector('.bi, img, svg, *');
        const r = (e) => { if (!e) return null; const b = e.getBoundingClientRect(); return { x0: Math.round(b.left), y0: Math.round(b.top), x1: Math.round(b.right), y1: Math.round(b.bottom), w: Math.round(b.width), h: Math.round(b.height) }; };
        return { open: !document.getElementById('bBuy').classList.contains('hidden'), btn: bb.textContent.replace(/\s+/g, ' ').trim(), btnR: r(bb), badge: g ? g.textContent : null, badgeR: r(g), badgeFs: g ? parseFloat(getComputedStyle(g).fontSize) : null,
          art: r(art), card: r(card), fx: window.__blast.fx1201b ? window.__blast.fx1201b.buy : null };
      });
      await shot(p, 'b-getmore-' + vw + (q ? '-off' : '')); await close(p);
    }
    const a = got.on, b = got.off, ov = (u, v) => u && v && u.x0 < v.x1 && v.x0 < u.x1 && u.y0 < v.y1 && v.y0 < u.y1;
    item('B1-' + vw, 'UX-133 ' + vw + ': "Get more" button reads "' + a.btn + '" (coin + price only), "' + a.badge + '" sits on the art\'s top-right as a badge (' + a.badgeFs + ' px), inside the card, button size kept',
      a.open && !/×/.test(a.btn) && /^300\b/.test(a.btn) && a.badge === '×3' && a.badgeFs >= 16 && ov(a.badgeR, a.art) && a.badgeR.x1 > a.art.x1 - 12 && a.badgeR.y0 < a.art.y0 + 12 && a.badgeR.x0 >= a.card.x0 && a.badgeR.x1 <= a.card.x1 && a.badgeR.y0 >= a.card.y0 && a.btnR.h === b.btnR.h && a.btnR.w === b.btnR.w,
      JSON.stringify(a));
    item('B1o-' + vw, 'UX-133 ' + vw + ' ?fx1201b=0: "' + b.btn + '" on the button, no badge (today)', b.open && /^×3 ?300/.test(b.btn) && b.badge == null, JSON.stringify({ btn: b.btn, badge: b.badge }));
  }
  await browser.close();
  const bad = R.filter(r => !r.ok), KNOWN = /reading 'setMatrixAt'/;
  const known = errs.filter(e => KNOWN.test(e)).length; errs.splice(0, errs.length, ...errs.filter(e => !KNOWN.test(e)));
  fs.writeFileSync(path.join(SHOTS, 'check-fix1201b.json'), JSON.stringify({ file: FILE, results: R, errors: errs, known }, null, 1));
  console.log('\nFIX-1201b: ' + (R.length - bad.length) + ' PASS, ' + bad.length + ' FAIL, page errors ' + errs.length + (errs.length ? ': ' + errs.slice(0, 3).join(' | ') : ''));
  process.exit(bad.length || errs.length ? 1 : 0);
})().catch(e => { console.error(e); try { browser && browser.close(); } catch (x) {} process.exit(1); });
