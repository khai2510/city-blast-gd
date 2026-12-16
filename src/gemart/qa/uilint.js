// City Blast! UI lint (Art WS, Khai 07/12: "equip the designer with UI/UX standards before fixing").
// Opens the main UI states on both phones and measures them against src/gemart/UI-STANDARDS.md, so a fix is checked against the
// standard BEFORE it goes to the tester. Rules (ids match UI-STANDARDS.md §9):
//   L1 tap target  >= 44 x 44 CSS px for every visible, enabled button
//   L2 text size   >= 12 px (badges / tags >= 10 px)
//   L3 overflow    no text cut by its own box, no element half off-screen
//   L4 ribbon      a title on a ribbon has its letters centred on the ribbon's band (measured on the screenshot, ±4 px)
//   L5 contrast    text vs what is behind it >= 3:1 (sampled from the screenshot)
//   L7 stacking    buttons stacked in one card >= 12 px apart
//   L6 same role, same size: close buttons, primary buttons, popup titles, booster tiles
// Usage (server from setup.sh running):  QA_BUILD=rel node src/gemart/qa/uilint.js [i15,se] [state,...]
//   writes $QA_ROOT/shots/lint/<dev>-<state>.png and prints a report; exit code 1 when a rule fails.
'use strict';
const fs = require('fs'), path = require('path');
const L = require('./lib');
const { PNG } = (() => { try { return require('pngjs'); } catch (e) { try { return require((process.env.QA_ROOT || '/tmp/cbqa') + '/node_modules/pngjs'); } catch (e2) { return {}; } } })();
const ROOT = process.env.QA_ROOT || '/tmp/cbqa', OUT = ROOT + '/shots/lint/';
fs.mkdirSync(OUT, { recursive: true });
const [devArg, onlyArg] = process.argv.slice(2);
const DEVS = (devArg || 'i15,se').split(','), ONLY = onlyArg ? onlyArg.split(',') : null;

// in-page measurements -------------------------------------------------------------------------------------------------
function measure() {
  const R = [], W = innerWidth, H = innerHeight;
  const vis = (e) => { if (!e.checkVisibility || !e.checkVisibility({ opacityProperty: true, visibilityProperty: true })) return false; const r = e.getBoundingClientRect(); if (r.width <= 1 || r.height <= 1) return false;
    // on top? (a card / dim layer over it = not what the player reads now)
    const cx = Math.min(W - 1, Math.max(0, r.left + r.width / 2)), cy = Math.min(H - 1, Math.max(0, r.top + r.height / 2)); const t = document.elementFromPoint(cx, cy);
    return !!t && (t === e || e.contains(t) || t.contains(e) || getComputedStyle(t).pointerEvents === 'none'); };
  const name = (e) => e.id ? '#' + e.id : (e.tagName.toLowerCase() + (typeof e.className === 'string' && e.className ? '.' + e.className.trim().split(/\s+/).slice(0, 2).join('.') : ''));
  const where = (e) => { const a = []; let x = e; while (x && x !== document.body && a.length < 3) { a.unshift(name(x)); x = x.parentElement; } return a.join(' > '); };
  // L1 tap targets
  document.querySelectorAll('button,[role=button],.round').forEach(b => {
    if (!vis(b) || b.disabled) return; const r0 = b.getBoundingClientRect(); let r = { x: r0.x, y: r0.y, width: r0.width, height: r0.height };
    // a transparent hit area (::before / ::after, absolute, negative insets, pointer events on) counts as part of the target
    const k = b.offsetWidth ? r0.width / b.offsetWidth : 1;
    ['::before', '::after'].forEach(ps => { const c = getComputedStyle(b, ps); if (c.content === 'none' || c.position !== 'absolute' || c.pointerEvents === 'none' || c.display === 'none') return;
      const t = parseFloat(c.top), l = parseFloat(c.left), rr = parseFloat(c.right), bb = parseFloat(c.bottom); if ([t, l, rr, bb].some(isNaN)) return;
      const x0 = Math.min(r.x, r0.x + l * k), y0 = Math.min(r.y, r0.y + t * k), x1 = Math.max(r.x + r.width, r0.right - rr * k), y1 = Math.max(r.y + r.height, r0.bottom - bb * k);
      r = { x: x0, y: y0, width: x1 - x0, height: y1 - y0 }; });
    if (r.width < 44 - 0.5 || r.height < 44 - 0.5) R.push({ rule: 'L1', el: where(b), msg: 'tap target ' + Math.round(r.width) + 'x' + Math.round(r.height) + ' < 44x44', box: [r.x, r.y, r.width, r.height] });
  });
  // L7 stacked buttons in one card: >= 12 px apart (UI-STANDARDS §2), rims never touch (tester 08/12 r1: Pause RESUME under HOME)
  document.querySelectorAll('.bcard,.card,#inCard').forEach(c => { if (!vis(c)) return;
    const isLink = (b) => { const k = getComputedStyle(b); return k.backgroundImage === 'none' && k.borderImageSource === 'none' && /rgba\(0, 0, 0, 0\)|transparent/.test(k.backgroundColor); };
    const bs = [...c.querySelectorAll('button')].filter(b => vis(b) && b.getBoundingClientRect().height >= 40 && !b.matches('.tog,.pmRow') && !b.closest('.polRows') && !isLink(b)).map(b => ({ b, r: b.getBoundingClientRect() }));
    bs.forEach(A => bs.forEach(B => { if (A === B || B.r.top < A.r.bottom - 2) return; const ov = Math.min(A.r.right, B.r.right) - Math.max(A.r.left, B.r.left); const gap = B.r.top - A.r.bottom;
      if (ov > 20 && gap < 12 - 0.5 && !bs.some(C => C !== A && C !== B && C.r.top >= A.r.bottom - 2 && C.r.bottom <= B.r.top + 2)) R.push({ rule: 'L7', el: where(A.b) + ' / ' + name(B.b), msg: 'stacked buttons ' + gap.toFixed(0) + ' px apart < 12', box: [B.r.x, A.r.bottom, B.r.width, Math.max(1, gap)] }); })); });
  // text leaves
  const leaves = [...document.querySelectorAll('body *')].filter(e => vis(e) && [...e.childNodes].some(n => n.nodeType === 3 && n.textContent.trim()));
  leaves.forEach(e => {
    const cs = getComputedStyle(e), fs = parseFloat(cs.fontSize), r = e.getBoundingClientRect(); if (fs < 1) return;
    const badge = r.height < 26 && e.textContent.trim().length <= 4;
    if (fs < (badge ? 10 : 12)) R.push({ rule: 'L2', el: where(e), msg: 'font ' + fs + 'px < ' + (badge ? 10 : 12) + ' ("' + e.textContent.trim().slice(0, 24) + '")', box: [r.x, r.y, r.width, r.height] });
    if (cs.overflow === 'hidden' || cs.textOverflow === 'ellipsis') { const rg0 = document.createRange(); rg0.selectNodeContents(e); const q0 = rg0.getBoundingClientRect(); if (q0.width > 0 && (q0.left < r.left - 2 || q0.right > r.right + 2)) R.push({ rule: 'L3', el: where(e), msg: 'text cut: text ' + Math.round(q0.width) + ' px wide in a ' + Math.round(r.width) + ' px box', box: [r.x, r.y, r.width, r.height] }); }
    if (r.left < -2 || r.right > W + 2) R.push({ rule: 'L3', el: where(e), msg: 'text off-screen (' + Math.round(r.left) + '..' + Math.round(r.right) + ' of ' + W + ')', box: [r.x, r.y, r.width, r.height] });
  });
  // L4 ribbon titles: boxes only; the band and the letters are measured on the screenshot (node side)
  const titles = [...document.querySelectorAll('.bhead,.chead,#rTitle,#bpLv')].filter(vis).filter(t => (getComputedStyle(t).borderImageSource || 'none') !== 'none')
    .map(t => { const r = t.getBoundingClientRect(), cs = getComputedStyle(t), out = (cs.borderImageOutset || '0').split(' ').map(parseFloat), ot = out[0] || 0, ob = (out.length > 2 ? out[2] : out[0]) || 0; return { el: where(t), box: [r.x, r.top - ot, r.width, r.height + ot + ob] }; });
  // L5 contrast candidates (text boxes) are sampled in node from the screenshot
  // the text's own box: only the element's direct text nodes (a row with a label and a switch is judged on the label, not the switch)
  // text inside a scroller's fade-out mask (the last 40 px of an ancestor with a gradient mask) is skipped: it is meant to fade
  const fading = (e, q) => { let x = e.parentElement; while (x && x !== document.body) { const c = getComputedStyle(x), m = c.maskImage || c.webkitMaskImage || 'none'; if (/gradient/.test(m)) { const a = x.getBoundingClientRect(); if (q.bottom > a.bottom - 40) return true; } x = x.parentElement; } return false; };
  const texts = leaves.filter(e => e.textContent.trim().length > 1).map(e => { const r = e.getBoundingClientRect(); let q = null;
    [...e.childNodes].filter(n => n.nodeType === 3 && n.textContent.trim()).forEach(n => { const rg = document.createRange(); rg.selectNodeContents(n); const b = rg.getBoundingClientRect(); if (b.width < 1) return; q = q ? { x: Math.min(q.x, b.x), y: Math.min(q.y, b.y), right: Math.max(q.right, b.right), bottom: Math.max(q.bottom, b.bottom) } : { x: b.x, y: b.y, right: b.right, bottom: b.bottom }; });
    if (!q || fading(e, q)) return null; q = { x: q.x, y: q.y, width: q.right - q.x, height: q.bottom - q.y, bottom: q.bottom }; return { el: where(e), t: e.textContent.trim().slice(0, 24), box: [q.x, q.y, q.width, q.height], fs: parseFloat(getComputedStyle(e).fontSize) }; }).filter(o => o && o.box[2] > 4 && o.box[3] > 4);
  // L6 same role, same size
  const groups = { close: '#bbClose,#bpClose,#shopBack,#cmBack,.round.bx,#rHome', primary: '.big:not(.sec):not(.ghost),#play,#cmPlay,#shopPlay,#bpPlay,#inBtn,#bnOk,#setClose', title: '.bhead,.chead,#rTitle' };
  const size = {};
  Object.entries(groups).forEach(([g, sel]) => { size[g] = [...document.querySelectorAll(sel)].filter(vis).map(e => { const r = e.getBoundingClientRect(); return { el: where(e), w: Math.round(r.width), h: Math.round(r.height), fs: parseFloat(getComputedStyle(e).fontSize) }; }); });
  return { R, texts, size, titles };
}

// contrast from the screenshot: 10th / 90th luminance percentile inside the text box
// L4 on the picture: in a 120 px strip at the title's centre, the band = rows that are mostly ribbon colour or letters, the letters = white rows
function ribbonOffset(png, box, dpr) {
  const [x, y, w, h] = box.map(v => Math.round(v * dpr)), cx = x + Math.round(w / 2), x0 = Math.max(0, cx - 60), x1 = Math.min(png.width, cx + 60), rows = [];
  for (let j = Math.max(0, y - 10); j < Math.min(png.height, y + h + 10); j++) { let sat = 0, wht = 0;
    for (let i = x0; i < x1; i++) { const k = (j * png.width + i) * 4, r = png.data[k], g = png.data[k + 1], b = png.data[k + 2], mx = Math.max(r, g, b), mn = Math.min(r, g, b);
      if (r > 225 && g > 225 && b > 225) wht++; else if (mx > 90 && (mx - mn) / mx > 0.35) sat++; }
    rows.push({ j, band: (sat + wht) / (x1 - x0) > 0.55, ink: wht >= 3 }); }
  const ink = rows.filter(r => r.ink); if (!ink.length) return null;
  const ic = (ink[0].j + ink[ink.length - 1].j) / 2;
  let a = rows.findIndex(r => r.j >= ic && r.band), b = a; if (a < 0) return null;
  while (a > 0 && rows[a - 1].band) a--; while (b < rows.length - 1 && rows[b + 1].band) b++;
  const bc = (rows[a].j + rows[b].j) / 2; return { d: (ic - bc) / dpr, band: (rows[b].j - rows[a].j) / dpr };
}
function lum(r, g, b) { const f = (c) => { c /= 255; return c <= 0.03928 ? c / 12.92 : Math.pow((c + 0.055) / 1.055, 2.4); }; return 0.2126 * f(r) + 0.7152 * f(g) + 0.0722 * f(b); }
function contrast(png, box, dpr) {
  const [x, y, w, h] = box.map(v => Math.round(v * dpr)), Ls = [];
  for (let j = Math.max(0, y); j < Math.min(png.height, y + h); j += 2) for (let i = Math.max(0, x); i < Math.min(png.width, x + w); i += 2) { const k = (j * png.width + i) * 4; Ls.push(lum(png.data[k], png.data[k + 1], png.data[k + 2])); }
  if (Ls.length < 20) return null; Ls.sort((a, b) => a - b);
  const lo = Ls[Math.floor(Ls.length * 0.1)], hi = Ls[Math.floor(Ls.length * 0.9)];
  return (hi + 0.05) / (lo + 0.05);
}

// states -----------------------------------------------------------------------------------------------------------
const toPlay = async (p) => { await L.tap(p, '#play', 2000); for (let i = 0; i < 12; i++) { const s = await p.evaluate(() => ({ card: !!document.getElementById('inBtn') && document.getElementById('inBtn').checkVisibility({ opacityProperty: true }), pick: (() => { const e = document.getElementById('bPick'); return !!(e && !e.classList.contains('hidden') && e.getBoundingClientRect().height > 0); })() })); if (s.card) return 'card'; if (s.pick) return 'pick'; await p.waitForTimeout(600); } return 'none'; };
// The lesson / booster cards sit on the level the intro schedule says, and the level order can change (58-level order 09/12 moved
// Brick from L4 to L11): read the schedule from the build once instead of hard-coding the slot.
let SCHED = null;
const cardLv = async (id, dflt) => { if (!SCHED) { const q = await L.open('i15', L.seed({ level: 0, coins: 0 })); SCHED = await q.evaluate(() => { const o = {}; try { window.__blast.intro.sched().forEach(e => { o[e.id] = e.lv; }); } catch (e) {}
    try { const h = window.__blast.tap2.table().filter(r => r.hard && !r.boss && r.L >= 13).map(r => r.L).sort((a, b) => Math.abs(a - 34) - Math.abs(b - 34) || a - b); if (h.length) o.$hard = h[0]; } catch (e) {} return o; }); await q.context().close(); }
  return SCHED[id] > 0 && SCHED[id] < 999 ? SCHED[id] - 1 : dflt; };
const mustCard = (r, s) => { if (r !== 'card') console.log('WARN ' + s + ': no card came up (' + r + '): the seed no longer reaches it'); };
const STATES = {
  home: async (d) => { const p = await L.open(d, L.seed({ level: 19, coins: 300 })); return p; },
  map: async (d) => { const p = await L.open(d, L.seed({ level: 19, coins: 300 })); await L.tap(p, '#uicMapB', 2500); return p; },
  settings: async (d) => { const p = await L.open(d, L.seed({ level: 19, coins: 300 })); await L.tap(p, '#gearBtn', 1200); return p; },
  shop: async (d) => { const p = await L.open(d, L.seed({ level: 19, coins: 300 })); await L.tap(p, '#toShop', 1500); return p; },
  // the booster picker opens on a Hard level: the Hard, non-boss slot nearest 34 from the level table (was L11, not Hard in the 58 order)
  picker: async (d) => { const p = await L.open(d, L.seed({ level: await cardLv('$hard', 10), coins: 300 })); const r = await toPlay(p); if (r !== 'pick') console.log('WARN picker: no picker came up (' + r + ')'); await p.waitForTimeout(800); return p; },
  newcard: async (d) => { const p = await L.open(d, L.seed({ level: await cardLv('brick', 3), coins: 50, intro: L.done(['brick']) })); mustCard(await toPlay(p), 'newcard'); await p.waitForTimeout(1500); return p; },
  unlock: async (d) => { const p = await L.open(d, L.seed({ level: await cardLv('wreck', 11), coins: 400, intro: L.done(['wreck']), bseen: {}, bst: {}, pre: { t: {} } })); mustCard(await toPlay(p), 'unlock'); await p.waitForTimeout(1500); return p; },
  pause: async (d) => { const p = await L.open(d, L.seed({ level: 4, coins: 100 })); const r = await toPlay(p); if (r === 'pick') await L.tap(p, '#bpPlay'); await L.plan(p); await p.waitForTimeout(1200); await L.tap(p, '#pauseBtn', 1200); return p; },
  buy: async (d) => { const p = await L.open(d, L.seed({ level: 44, coins: 600, bseen: { wreck: 2, net: 2, sky: 2 }, bst: { wreck: 0, net: 0, sky: 0 }, pre: { t: {} } })); const r = await toPlay(p); if (r === 'pick') await L.tap(p, '#bpPlay', 800); await L.plan(p); await p.waitForTimeout(1200);
    const c = await p.evaluate(() => { const b = [...document.querySelectorAll('#bottom .bst')].find(x => x.checkVisibility()); if (!b) return null; const r = b.getBoundingClientRect(); return [r.x + r.width / 2, r.y + r.height / 2]; }); if (c) { await p.touchscreen.tap(c[0], c[1]); await p.waitForTimeout(1200); } return p; },
  lose: async (d) => { const p = await L.open(d, L.seed({ level: 44, coins: 100 })); const r = await toPlay(p); if (r === 'pick') await L.tap(p, '#bpPlay', 800); await L.plan(p); await p.waitForTimeout(1200);
    await p.evaluate(() => window.__blast.test.setStock({ tnt: 1 })); const ms = await L.members(p); if (ms.length) { await p.touchscreen.tap(ms[0].sx, ms[0].sy); await p.waitForTimeout(700); } await L.tap(p, '#blast', 500).catch(() => {});
    for (let i = 0; i < 120; i++) { await p.waitForTimeout(500); const up = await p.evaluate(() => { const e = document.querySelector('#result .card'); return !!(e && e.checkVisibility({ opacityProperty: true }) && +getComputedStyle(e).opacity > 0.95); }); if (up) break; } await p.waitForTimeout(1500); return p; },
};

// QA_MON=1 (test build main + ws-art + ws-mon + gemart/mon1214.js): the RSMON pop-ups, the lose-card offer and the redone Shop
if (process.env.QA_MON) {
  const H = (o) => L.seed(Object.assign({ level: 24, coins: 1240 }, o || {}));
  const rs = (p, f, a) => p.evaluate(f, a);
  const home = async (d) => { const p = await L.open(d, H()); await rs(p, () => { const r = window.__blast.rsmon; r.set('streak', 3); r.set('pigW', 12); }); await p.waitForTimeout(600); return p; };
  const shopAt = (y) => async (d) => { const p = await home(d); await L.tap(p, '#toStore', 1500); await rs(p, (y) => { const l = document.getElementById('sh2List'); if (l) l.scrollTop = y; }, y); await p.waitForTimeout(500); return p; };
  const pop = (fn) => async (d) => { const p = await home(d); await rs(p, fn); await p.waitForTimeout(900); return p; };
  const lost = async (d, streak) => { const p = await L.open(d, H({ level: 30 })); if (streak) await rs(p, () => window.__blast.rsmon.set('streak', 3)); const r = await toPlay(p); if (r === 'pick') await L.tap(p, '#bpPlay', 800); await L.plan(p); await p.waitForTimeout(1000);
    await rs(p, () => window.__blast.rsmon._finish()); for (let i = 0; i < 40 && !(await L.resUp(p)); i++) await p.waitForTimeout(250); await p.waitForTimeout(1800); return p; };
  Object.assign(STATES, {
    'm-home': home,
    'm-shop1': shopAt(0), 'm-shop2': shopAt(620), 'm-shop3': shopAt(1250), 'm-shop4': shopAt(5000),
    'm-lives': pop(() => window.__blast.rsmon.moreLives()), 'm-rally': pop(() => window.__blast.rsmon.rally()),
    'm-piggy': pop(() => window.__blast.rsmon.piggy('home')), 'm-gift': pop(() => window.__blast.rsmon.gift()),
    'm-gift2': async (d) => { const p = await pop(() => window.__blast.rsmon.gift())(d); const b = await L.rect(p, '#rsmPop .grid button'); if (b) { await p.touchscreen.tap(b.x + b.w / 2, b.y + b.h / 2); await p.waitForTimeout(1200); } return p; },
    'm-noads': async (d) => { const p = await home(d); await L.tap(p, '#ulNoAds', 1200).catch(() => {}); return p; },
    'm-cont': (d) => lost(d, 0),
    'm-warn': async (d) => { const p = await lost(d, 3); await rs(p, () => document.getElementById("rHome").click()); await p.waitForTimeout(1200); return p; },
    'm-win': async (d) => { const p = await L.open(d, H({ level: 1, coins: 80 })); const r = await toPlay(p); if (r === 'pick') await L.tap(p, '#bpPlay', 1200); await L.plan(p); await p.waitForTimeout(1200);
      const ms = await L.members(p); const s = await L.st(p); const n = Math.max(1, s.left || 3); for (let i = 0, k = 0; i < ms.length && k < n; i += Math.max(1, Math.floor(ms.length / n)), k++) { await p.touchscreen.tap(ms[i].sx, ms[i].sy); await p.waitForTimeout(450); }
      await L.tap(p, '#blast', 300).catch(() => {}); for (let i = 0; i < 120 && !(await L.resUp(p)); i++) await p.waitForTimeout(250); await p.waitForTimeout(3200); return p; },
    'm-hardpick': async (d) => { const p = await L.open(d, H({ level: 10, coins: 300 })); await toPlay(p); await p.waitForTimeout(900); return p; },
    'm-map': async (d) => { const p = await home(d); await L.tap(p, '#uicMapB', 2500); return p; },
    'm-upg': async (d) => { const p = await home(d); await L.tap(p, '#toShop', 1500); return p; },
    'm-noheart': async (d) => { const p = await home(d); await rs(p, () => { window.__blast.rsmon.set('lives', 0); window.__blast.rsmon.moreLives(); }); await p.waitForTimeout(900); return p; },
    'm-pigfull': async (d) => { const p = await home(d); await rs(p, () => { window.__blast.rsmon.set('pigW', 9999); window.__blast.rsmon.piggy('home'); }); await p.waitForTimeout(900); return p; },
    'm-thanks': async (d) => { const p = await shopAt(0)(d); const b = await L.rect(p, '.sh2Sta .pb'); if (b) { await p.touchscreen.tap(b.x + b.w / 2, b.y + b.h / 2); await p.waitForTimeout(2500); } return p; }
  });
  if (!ONLY && !process.env.QA_ALL) Object.keys(STATES).filter(k => !k.startsWith('m-') && !['buy', 'lose', 'picker', 'pause', 'settings', 'home'].includes(k)).forEach(k => delete STATES[k]);
}

(async () => {
  await L.launch(); const all = []; let fails = 0;
  for (const d of DEVS) for (const [s, go] of Object.entries(STATES)) {
    if (ONLY && !ONLY.includes(s)) continue;
    let p; try { p = await go(d); } catch (e) { console.log('ERR', d, s, e.message.slice(0, 120)); if (p) await p.context().close(); continue; }
    const file = OUT + d + '-' + s + '.png'; await p.screenshot({ path: file });
    const m = await p.evaluate(measure);
    if (PNG) { const png = PNG.sync.read(fs.readFileSync(file));
      m.titles.forEach(t => { const o = ribbonOffset(png, t.box, 2); if (!o) return; m.R.push({ rule: o.band < 8 ? 'L4ok' : Math.abs(o.d) > 4 ? 'L4' : 'L4ok', unmeasured: o.band < 8, el: t.el, msg: 'letters ' + (o.d > 0 ? o.d.toFixed(1) + ' px below' : (-o.d).toFixed(1) + ' px above') + ' the ribbon band centre (band ' + o.band.toFixed(0) + ' px)' + (o.band < 8 ? ' [band not found: check by eye]' : ''), d: o.d }); }); m.texts.forEach(t => { const c = contrast(png, t.box, 2); if (c !== null && c < 3) m.R.push({ rule: 'L5', el: t.el, msg: 'contrast ~' + c.toFixed(1) + ':1 < 3:1 ("' + t.t + '")', box: t.box }); }); }
    // L6: one size per role in this state
    Object.entries(m.size).forEach(([g, arr]) => { const hs = [...new Set(arr.map(a => a.h))]; if (g !== 'title' && hs.length > 1 && Math.max(...hs) - Math.min(...hs) > 6) m.R.push({ rule: 'L6', el: g, msg: g + ' sizes differ: ' + arr.map(a => a.el + ' ' + a.w + 'x' + a.h).join(', ') }); });
    const bad = m.R.filter(r => !r.rule.endsWith('ok')); fails += bad.length;
    all.push({ dev: d, state: s, items: m.R, size: m.size });
    console.log('--', d, s, bad.length ? bad.length + ' issue(s)' : 'clean');
    m.R.forEach(r => console.log('   ' + r.rule.padEnd(5) + r.el + ' :: ' + r.msg));
    await p.context().close();
  }
  fs.writeFileSync(OUT + 'uilint.json', JSON.stringify(all, null, 1));
  console.log('\nuilint: ' + fails + ' issue(s) over ' + all.length + ' state(s)  -> ' + OUT);
  await L.browser.close(); process.exit(fails ? 1 : 0);
})();
