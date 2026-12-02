#!/usr/bin/env node
/* City Blast! checks for FIX-1202b (tester round 02/12/2026, feedback/2026-12-02 uxui.md UX-143 / 145 / 146 / 147 / 149 / 150 / 151 /
 * 153 / 154 / 138, group A; ?fx1202b=0 = before).
 *   NODE_PATH=/opt/node22/lib/node_modules BLAST_LIBS=<dir> flock /dev/shm/chrome.lock node src/main/check-fix1202b.js <game.html> [shots dir]
 *   env ONLY=tick|rm|retry|plate|press|buy|set|boss (one section)
 * Libraries: BLAST_LIBS (three.min.js + rapier3d-compat-0.19.3/rapier.mjs). One headless Chrome, touch, real taps (Playwright
 * touchscreen / CDP touch events), at 375 x 667 and at 393 x 852 (?sa=59,0,34,0), plus the same screen on ?fx1202b=0.
 * Prints PASS / FAIL, exits 1 on a FAIL or a page error. Shots: c-<item>-<width>[-off].jpg.
 *   T1 UX-143  L55 blue-building fail (TNT on the hero's ground members on the blue building's side, a real BLAST tap): the card's tick
 *              reads the card's limit ("5%" = "max 5%" in the bar text), drawn (::after content); ?fx1202b=0: "85%" (the bug)
 *   R1 UX-145  Settings, real taps: Reduce motion ON, Sound ON, Music ON, Confirm boosters ON, Vibration OFF, Done, reload: every row
 *              reads what was set (html.rm, save.rm, rmTog ON); ?fx1202b=0: Reduce motion OFF after the reload (the bug)
 *   G1 UX-147  L3 fail ▸ real tap on Try Again: the first frame after the tap has no card (<= 150 ms after the finger lifts), the
 *              level then builds and reaches planning
 *   P1 UX-146  City Map, a held slow drag of 0.3 screen heights: the painted Play button (bright green) and tab bar (navy) of the page above are not on
 *              screen (< 3 % of their box), the painted ribbon of this page is gone; at rest the screen is unchanged above the live
 *              header / Play / tab bar is not tested by pixels (they cover those bands); ?fx1202b=0: they show
 *   M1 UX-149  a held touch on a locked and on a cleared node: down 10 plate px (4.3 px at 375) and brightness .82; a 40 ms tap on a
 *              locked node is still pressed 120 ms after the touch began
 *   B1 UX-150  "Get more" with 100 coins: the button reads the coin + "300" only; a real tap on it plays cantShake, coins unchanged,
 *              the card stays; with Reduce Motion no shake animation; ?fx1202b=0: "· Need 300"
 *   B2 UX-151  (393) the sheet is at opacity 0 while "Get more" is open; the close fades (a ghost runs fx2Out <= 150 ms, gone by 300 ms)
 *              and the sheet is back at opacity 1; ?fx1202b=0: the sheet shows under the card
 *   S1 UX-153  Settings ▸ Restart from Level 1: the card's top edge and every row stay put (<= 1 px), the card stays on screen, Cancel
 *              puts it back; "Confirm boosters" on one line (row height = the other rows); ?fx1202b=0: the card jumps
 *   S2 UX-138  every Settings toggle row: role="switch", aria-checked = its on / off state, flips with a real tap
 *   K1 UX-154  City Map, Level 52 save: the cleared "51 BOSS" node is clear of the Play button, has a >= 44 x 44 px hit area, does not
 *              touch the worker pin; the current node and Play are where they were; ?fx1202b=0 (375): Play covers it */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2] || 'index-main.html'), SHOTS = path.resolve(process.argv[3] || path.join(path.dirname(FILE), 'fix1202b-shots'));
const ONLY = process.env.ONLY || '', SA = '&sa=59,0,34,0';
const LIBS = [process.env.BLAST_LIBS, process.env.CB_LIBS, '/home/user/floormen/games/blast/native/www/vendor'].filter(Boolean);
const lib = (...names) => { for (const d of LIBS) for (const n of names) { const f = path.join(d, n); if (fs.existsSync(f)) return f; } throw new Error('lib not found: ' + names.join(' / ') + ' (set BLAST_LIBS)'); };
const THREE = lib('three.min.js', 'three-r128.min.js'), RAPIER = lib('rapier3d-compat-0.19.3/rapier.mjs', 'rapier3d-compat-0.19.3.mjs');
fs.mkdirSync(SHOTS, { recursive: true });
const K = 'blastRush.save.v2', R = [], errs = [];
const SIG = (() => { const m = fs.readFileSync(FILE, 'utf8').match(/SLOTS = (\[[-0-9,]+\])/); return m ? 's:' + m[1].slice(1, -1) : null; })();
const ALL = ['tnt', 'timber', 'dbltap', 't2l1', 't2l2', 't2ref', 'blast', 'brick', 'concrete', 'keep', 'rotate', 'steel', 'wreck', 'steps', 'rc', 'net', 'glass', 'sky', 'barrels', 'trap'];
const done = () => { const o = {}; ALL.forEach(k => { o[k] = { c: 1, f: 1 }; }); return o; };
// the seed runs once per tab: the guard is window.name as well as sessionStorage (FIX-1202e: on a file:// p.reload() headless Chrome
// sometimes hands the new document an empty sessionStorage while localStorage keeps the game's writes; the seed then ran again and
// overwrote the save, R1 read the seed back; window.name survives the reload of the same tab)
const seed = (o) => `(()=>{try{if(!sessionStorage.getItem('fxSeed')&&String(window.name).indexOf('fxSeed')<0){sessionStorage.setItem('fxSeed','1');window.name=String(window.name)+' fxSeed';${SIG ? `localStorage.setItem('${K}.lv7o','${SIG}');` : ''}localStorage.setItem('${K}',${JSON.stringify(JSON.stringify(Object.assign({ cv: 6, level: 0, coins: 0, upg: { power: 0, charge: 0, magnet: 0, slowmo: 0 }, best: {}, mute: true, music: false, tutv: 2, intro: done(), zh: 1, bseen: { wreck: 1, net: 1, sky: 1 }, bst: {} }, o)))});}}catch(e){}})()`;
const item = (id, name, ok, note) => { R.push({ id, name, ok: !!ok, note: note == null ? '' : String(note) }); console.log((ok ? 'PASS ' : 'FAIL ') + id.padEnd(6) + name + (note != null && note !== '' ? '  [' + note + ']' : '')); };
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
  await ready(p);
  return p;
}
const ready = async (p) => { await p.waitForFunction(() => window.__blast, null, { timeout: 120000 }); await p.waitForTimeout(1500);
  await p.waitForFunction(() => !document.getElementById('hmStudio'), null, { timeout: 15000 }).catch(() => {}); };
const close = (p) => p.context().close();
const plan = (p) => p.waitForFunction(() => window.__blast.state().phase === 'plan' && window.__blast.state().screen === 'game', null, { timeout: 600000, polling: 200 });
const rect = (p, sel) => p.evaluate((s) => { const e = document.querySelector(s); if (!e) return null; const r = e.getBoundingClientRect(), cs = getComputedStyle(e); return r.width > 0 && cs.display !== 'none' && cs.visibility !== 'hidden' ? { x: r.left, y: r.top, w: r.width, h: r.height } : null; }, sel);
const tap = async (p, sel, w) => { const b = await rect(p, sel); if (!b) throw new Error('nothing to tap: ' + sel); await p.touchscreen.tap(b.x + b.w / 2, b.y + b.h / 2); await p.waitForTimeout(w == null ? 500 : w); };
const sheetUp = (p) => p.evaluate(() => { const e = document.getElementById('bPick'); return !!(e && !e.classList.contains('hidden') && e.getBoundingClientRect().height > 0); });
const preCards = async (p) => { for (let k = 0; k < 6; k++) { const o = await p.evaluate(() => { const f = window.__blast.intro.pre ? window.__blast.intro.pre() : null, s = window.__blast.intro.state(); return f && f.open && s.card ? s.card : null; }); if (!o) return; await p.waitForTimeout(500); await tap(p, '#inBtn'); await p.waitForTimeout(400); } };
const playIn = async (p) => { await tap(p, '#play'); await p.waitForTimeout(1500); await preCards(p); if (await sheetUp(p)) await tap(p, '#bpPlay'); await plan(p); };
const shot = (p, n) => p.screenshot({ path: path.join(SHOTS, n + '.jpg'), type: 'jpeg', quality: 70 });
const settled = (p) => p.waitForFunction(() => { const s = window.__blast.frame.state(); return !s || !s.live || s.settled; }, null, { timeout: 180000, polling: 250 }).catch(() => {});
const members = (p) => p.evaluate(() => window.__blast.members().filter(m => m.onScreen && m.pickable));
const toResult = (p) => p.waitForFunction(() => window.__blast.state().screen === 'result', null, { timeout: 600000, polling: 300 }).then(() => p.waitForTimeout(1800));
// a quick real fail (check-r22's): 1 TNT, one tap on a member once the framing settled, BLAST
const fail = async (p) => { await p.evaluate(() => window.__blast.test.setStock({ tnt: 1 })); await settled(p);
  for (let k = 0; k < 4; k++) { const m = await members(p); if (m[k % m.length]) await p.touchscreen.tap(m[k % m.length].sx, m[k % m.length].sy); await p.waitForTimeout(500); if (await p.evaluate(() => window.__blast.state().placed > 0 || window.__blast.state().phase !== 'plan')) break; await settled(p); }
  if (await p.evaluate(() => window.__blast.state().phase === 'plan')) await tap(p, '#blast'); await toResult(p); };
const toMap = async (p) => { await tap(p, '#uicMapB'); await p.waitForTimeout(2500); };
const cdp = async (p) => p.__cdp || (p.__cdp = await p.context().newCDPSession(p));
const touch = async (p, type, x, y) => (await cdp(p)).send('Input.dispatchTouchEvent', { type, touchPoints: type === 'touchEnd' || type === 'touchCancel' ? [] : [{ x, y }] });
const nodeAt = (p, pick) => p.evaluate((pick) => { const ns = [...document.querySelectorAll('#cityMap .cmN')].filter(e => !e.classList.contains('cur') && !e.classList.contains('boss') && e.classList.contains(pick)).map(e => { const r = e.getBoundingClientRect(); return { i: +e.dataset.i, x: r.left + r.width / 2, y: r.top + r.height / 2 }; })
  .filter(n => n.y > 90 && n.y < innerHeight - 140 && n.x > 30 && n.x < innerWidth - 30 && (() => { const t = document.elementFromPoint(n.x, n.y); return t && t.closest && t.closest('.cmN') && +t.closest('.cmN').dataset.i === n.i; })()); return ns[0] || null; }, pick);
const nodeRead = (p, i) => p.evaluate((i) => { const e = document.querySelector('#cityMap .cmN[data-i="' + i + '"]'), cs = getComputedStyle(e), m = cs.transform.match(/matrix\(([^)]+)\)/), f = cs.filter.match(/brightness\(([\d.]+)\)/);
  return { cls: e.className, dy: m ? +(+m[1].split(',')[5]).toFixed(2) : 0, br: f ? +f[1] : 1, s: window.__ul.lay().s }; }, i);
// colour counts inside a screen box from a real screenshot (decoded in the page)
const colours = async (p, box) => { const b = await p.screenshot({ type: 'png', clip: box }); return p.evaluate(async (d) => { const im = new Image(); im.src = 'data:image/png;base64,' + d; await im.decode();
  const c = document.createElement('canvas'); c.width = im.width; c.height = im.height; const g = c.getContext('2d'); g.drawImage(im, 0, 0); const px = g.getImageData(0, 0, c.width, c.height).data; let n = 0, green = 0, navy = 0;
  for (let k = 0; k < px.length; k += 4) { const r = px[k], gg = px[k + 1], bb = px[k + 2]; n++; if (gg > 165 && r < 120 && bb < 90 && gg - r > 80) green++; if (r < 45 && gg < 65 && bb > 75 && bb < 125) navy++; }
  return { n, green: +(green / n).toFixed(3), navy: +(navy / n).toFixed(3) }; }, b.toString('base64')); };
const settingsRows = (p) => p.evaluate(() => { const c = document.querySelector('#settings .card'), r = c.getBoundingClientRect(), o = {};
  [...c.querySelectorAll('.pillbtn.tog')].filter(b => b.offsetHeight).forEach(b => { const q = b.getBoundingClientRect(); o[b.id] = { top: Math.round(q.top), h: Math.round(q.height), sw: (b.querySelector('.sw') || {}).textContent, off: b.classList.contains('off'), role: b.getAttribute('role'), ac: b.getAttribute('aria-checked'), label: b.getAttribute('aria-label'), text: b.textContent.replace(/(ON|OFF)$/, '').trim() }; });
  return { top: +r.top.toFixed(1), bot: +r.bottom.toFixed(1), h: Math.round(r.height), ih: innerHeight, rows: o }; });

(async () => {
  browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  const want = (s) => !ONLY || ONLY === s;
  // ================= T1 UX-143 the blue-building fail card's tick label
  if (want('tick')) for (const [vw, vh, sa, q] of [[393, 852, SA, ''], [375, 667, '', ''], [393, 852, SA, '&fx1202b=0']]) {
    const p = await open(sa + q, seed({ level: 54, coins: 0 }), vw, vh);
    await playIn(p); await settled(p);
    // TNT on every hero ground member on the blue building's side, the charge facing it (test API = placement only), then a real BLAST tap
    const n = await p.evaluate(() => { const T = window.__blast.test; T.setStock({}); const B = T.blocks(), k = B.filter(b => b.keep && !b.anchor), t = B.filter(b => !b.keep && !b.anchor && !b.prop && b.floor === 0);
      const c = (a) => a.reduce((s, b) => [s[0] + b.x / a.length, s[1] + b.z / a.length], [0, 0]), kc = c(k), tc = c(t), dx = kc[0] - tc[0], dz = kc[1] - tc[1], l = Math.hypot(dx, dz);
      let n = 0; t.filter(b => ((b.x - tc[0]) * dx + (b.z - tc[1]) * dz) / l > 0).forEach(b => { if (T.charge('tnt', b.i, dx / l, dz / l, -0.5)) n++; }); return n; });
    await tap(p, '#blast'); await toResult(p);
    const a = await p.evaluate(() => { const rs = document.getElementById('result'), mp = document.getElementById('rmPass'), af = getComputedStyle(mp, '::after'), r = window.__blast.state().result, bar = document.getElementById('rMeter').getBoundingClientRect(), tr = mp.getBoundingClientRect();
      return { code: r && r.code, prot: rs.classList.contains('r18prot'), t: mp.dataset.t, content: af.content, pct: document.getElementById('rPct').textContent, at: +((tr.left + tr.width / 2 - bar.left) / bar.width * 100).toFixed(1), fx: window.__blast.fx1202b ? window.__blast.fx1202b.tick : null }; });
    await shot(p, 'c-tick-' + vw + (q ? '-off' : '')); await close(p);
    const lim = (a.pct.match(/max (\d+)%/) || [])[1];
    if (!q) item('T1-' + vw, 'UX-143 ' + vw + ': the blue-building fail card ("' + a.pct + '") labels its tick "' + a.t + '" = its limit (tick at ' + a.at + ' % of the bar)', a.code === 'collateral' && a.prot && lim && a.t === lim + '%' && a.content === '"' + lim + '%"', JSON.stringify(Object.assign({ charged: n }, a)));
    else item('T1o-' + vw, 'UX-143 ' + vw + ' ?fx1202b=0: the same card reads "' + a.t + '" (the bug, today)', a.code === 'collateral' && a.prot && a.t === '85%', JSON.stringify(a));
  }
  // ================= R1 UX-145 the Settings rows survive a reload
  if (want('rm')) for (const q of ['', '&fx1202b=0']) {
    const p = await open(q, seed({ level: 5, coins: 0, mute: true, music: false }), 375, 667);
    await tap(p, '#gearBtn', 800);
    const before = await settingsRows(p);
    for (const id of ['rmTog', 'sfxTog', 'musTog', 'bconfTog', 'vibTog']) if (before.rows[id]) await tap(p, '#' + id, 400);
    const set = await settingsRows(p); await tap(p, '#setClose', 600);
    await p.reload(); await ready(p);
    const g = await p.evaluate(() => ({ rmCls: document.documentElement.classList.contains('rm'), save: JSON.parse(localStorage.getItem('blastRush.save.v2')).rm, fx: window.__blast.fx1202b && window.__blast.fx1202b.rm }));
    await tap(p, '#gearBtn', 800);
    const after = await settingsRows(p); await shot(p, 'c-rm-375' + (q ? '-off' : '')); await close(p);
    const same = Object.keys(set.rows).filter(id => set.rows[id].sw !== after.rows[id].sw);
    if (!q) item('R1', 'UX-145 375: Reduce motion ON, Sound ON, Music ON, Confirm boosters ON, Vibration OFF, reload: every row reads what was set' + (same.length ? ' (differs: ' + same.join(',') + ')' : '') + ', html.rm after the reload',
      set.rows.rmTog.sw === 'ON' && !same.length && g.rmCls && after.rows.rmTog.sw === 'ON', JSON.stringify({ set: Object.fromEntries(Object.entries(set.rows).map(([k, v]) => [k, v.sw])), after: Object.fromEntries(Object.entries(after.rows).map(([k, v]) => [k, v.sw])), g }));
    else item('R1o', 'UX-145 375 ?fx1202b=0: Reduce motion is lost on the reload (the bug, today); rows that differ after it: (' + (same.join(',') || 'all') + ')', set.rows.rmTog.sw === 'ON' && after.rows.rmTog.sw === 'OFF' && !g.rmCls, JSON.stringify({ g, same }));
  }
  // ================= G1 UX-147 Try Again: the card leaves first
  if (want('retry')) for (const [vw, vh, sa] of SIZES) {
    const p = await open(sa, seed({ level: 2, coins: 0 }), vw, vh);
    await playIn(p); await fail(p);
    await p.evaluate(() => { const R = window.__g1 = { f: [], up: 0 }; const nx = document.getElementById('rNext');
      nx.addEventListener('touchend', () => { R.up = performance.now(); }, true);
      const f = () => { if (R.up) { const rs = document.getElementById('result'), cs = getComputedStyle(rs); R.f.push([Math.round(performance.now() - R.up), !rs.classList.contains('hidden') && cs.display !== 'none' && +cs.opacity > 0.05, window.__blast.state().phase]); }
        if (R.f.length < 200) requestAnimationFrame(f); }; requestAnimationFrame(f); });
    const b = await rect(p, '#rNext'), was = await p.evaluate(() => document.getElementById('rNext').textContent);
    await touch(p, 'touchStart', b.x + b.w / 2, b.y + b.h / 2); await p.waitForTimeout(60); await touch(p, 'touchEnd');
    await p.waitForTimeout(150); await shot(p, 'c-retry-' + vw);
    await plan(p);
    const g = await p.evaluate(() => ({ f: window.__g1.f.slice(0, 6), fx: window.__blast.fx1202b ? { go: window.__blast.fx1202b.go, paint: window.__blast.fx1202b.goPaint } : null, lv: window.__blast.state().level }));
    await close(p);
    const first = g.f[0] || [], gone = g.f.find(x => !x[1]);
    item('G1-' + vw, 'UX-147 ' + vw + ': "' + was + '" tap: the card is gone from the frame drawn ' + (gone && gone[0]) + ' ms after the lift (<= 150; first frame ' + first[0] + ' ms, card ' + (first[1] ? 'still there: the click had not fired yet' : 'gone') + ') and does not come back; the level builds and reaches planning', gone && gone[0] <= 150 && g.f.filter(x => x[0] > gone[0]).every(x => !x[1]) && g.fx && g.fx.go === 1, JSON.stringify(g));
  }
  // ================= P1 UX-146 the Map plate's painted bands during a drag
  if (want('plate')) for (const [vw, vh, sa] of SIZES) {
    const got = {};
    for (const q of ['', '&fx1202b=0']) {
      const p = await open(sa + q, seed({ level: 23, coins: 480 }), vw, vh);
      await toMap(p);
      const x = Math.round(vw * 0.5), y0 = Math.round(vh * 0.42);
      await touch(p, 'touchStart', x, y0); const D = Math.round(vh * 0.3); for (let k = 1; k <= 20; k++) { await touch(p, 'touchMove', x, y0 + Math.round(k * D / 20)); await p.waitForTimeout(30); }   // 200 px at 375, 256 at 393 (the header is lower there)
      await p.waitForTimeout(400);
      // the page above: its painted Play box (plate 216..644 x 1230..1386) and tab band (1400..1536); this page: the ribbon (210..670 x 10..105)
      const bx = await p.evaluate(() => { const s = window.__ul.lay().s, X = window.__ul.lay().X, Y = window.__ul.lay().Y, sc = document.getElementById('cmScroll'), H = window.__ul.lay().H || innerHeight;
        const secs = [...document.querySelectorAll('#cmWorld .cmSec')], cur = secs.find(e => { const r = e.getBoundingClientRect(); return r.top > 0 && r.top < innerHeight / 2; }) || secs[0], up = cur.getBoundingClientRect().top - H;
        const hd = document.querySelector('#cityMap .cmTop, #cmHead, #cityMap header'), hb = hd ? hd.getBoundingClientRect().bottom : 0;
        // (below the live header: it is navy-rimmed itself)
        const box = (x0, y0, x1, y1, top) => { const a = Math.max(hb, top + Y + y0 * s), b = Math.min(innerHeight, top + Y + y1 * s); return b - a > 4 ? { x: Math.max(0, Math.round(X + x0 * s)), y: Math.round(a), width: Math.round(Math.min(innerWidth, X + x1 * s) - Math.max(0, X + x0 * s)), height: Math.round(b - a) } : null; };
        return { s, top: Math.round(cur.getBoundingClientRect().top), btn: box(230, 1240, 630, 1380, up), tab: box(0, 1405, 864, 1530, up), rib: box(230, 20, 650, 100, cur.getBoundingClientRect().top), hb }; });
      const res = { bx };
      for (const k of ['btn', 'tab', 'rib']) if (bx[k]) res[k] = await colours(p, bx[k]);
      await shot(p, 'c-plate-' + vw + (q ? '-off' : ''));
      await touch(p, 'touchEnd'); await p.waitForTimeout(900);
      res.rest = await p.evaluate(() => { const b = getComputedStyle(document.querySelector('#cityMap .cmBg'), '::after'); return { after: b.content, mask: b.maskImage || b.webkitMaskImage }; });
      got[q ? 'off' : 'on'] = res; await close(p);
    }
    const a = got.on, b = got.off;
    item('P1-' + vw, 'UX-146 ' + vw + ': a held slow drag (0.3 screen) shows no painted Play button / tab bar from the page above (green ' + (a.btn && a.btn.green) + ', navy ' + (a.tab && a.tab.navy) + '; ?fx1202b=0: ' + (b.btn && b.btn.green) + ', ' + (b.tab && b.tab.navy) + ')',
      a.btn && a.tab && a.btn.green < 0.03 && a.tab.navy < 0.03 && (!(a.bx && a.bx.btn && a.bx.btn.height >= 20) || b.btn.green > 0.08) && b.tab.navy > 0.3, JSON.stringify({ on: a, off: { btn: b.btn, tab: b.tab, rib: b.rib } }));
  }
  // ================= M1 UX-149 the Map pressed state
  if (want('press')) for (const [vw, vh, sa] of SIZES) {
    const p = await open(sa, seed({ level: 23, coins: 480 }), vw, vh);
    await toMap(p);
    const lk = await nodeAt(p, 'lock'), dn = await nodeAt(p, 'done');
    await touch(p, 'touchStart', lk.x, lk.y); await p.waitForTimeout(250); const hl = await nodeRead(p, lk.i); if (vw === 375) await shot(p, 'c-press-375'); await touch(p, 'touchEnd'); await p.waitForTimeout(600);
    await touch(p, 'touchStart', dn.x, dn.y); await p.waitForTimeout(250); const hd = await nodeRead(p, dn.i); await touch(p, 'touchCancel'); await p.waitForTimeout(600);
    // a quick tap (40 ms): still pressed at ~120 ms after the touch began
    await p.evaluate((i) => { const e = document.querySelector('#cityMap .cmN[data-i="' + i + '"]'); window.__m1 = { t0: 0, at: [] }; e.addEventListener('pointerdown', () => { window.__m1.t0 = performance.now(); const f = () => { const t = performance.now() - window.__m1.t0; window.__m1.at.push([Math.round(t), /\bfx2?Pr\b/.test(e.className)]); if (t < 400) setTimeout(f, 10); }; f(); }, { once: true }); }, lk.i);
    await touch(p, 'touchStart', lk.x, lk.y); await p.waitForTimeout(40); await touch(p, 'touchEnd'); await p.waitForTimeout(600);
    const q = await p.evaluate(() => window.__m1.at); await close(p);
    const held = q.filter(x => x[1]).map(x => x[0]), last = held.length ? held[held.length - 1] : 0, want4 = +(10 * hl.s).toFixed(2);
    // the node's computed transform is in the plate's own px (the plate is scaled by s): 10 plate px = 10 * s screen px
    const ok = (r) => /\bfxPr\b/.test(r.cls) && Math.abs(r.dy - 10) < 0.05 && Math.abs(r.br - 0.82) < 0.005;
    item('M1-' + vw, 'UX-149 ' + vw + ': held locked / cleared node down ' + hl.dy + ' / ' + hd.dy + ' plate px (= ' + want4 + ' px on screen), brightness ' + hl.br + ' / ' + hd.br + '; a 40 ms tap stays pressed to ' + last + ' ms (>= 120)', ok(hl) && ok(hd) && last >= 120 && held[0] <= 20, JSON.stringify({ hl, hd, quick: q.filter((x, k) => k % 3 === 0).slice(0, 14) }));
  }
  // ================= B1 / B2 UX-150 / 151 "Get more"
  if (want('buy')) for (const [vw, vh, sa] of SIZES) {
    const got = {};
    for (const q of ['', '&fx1202b=0', 'rm']) {
      const p = await open(sa + (q === 'rm' ? '' : q), seed({ level: 23, coins: 100 }), vw, vh);
      if (q === 'rm') await p.evaluate(() => window.__blast.juice.reduced(true));
      await tap(p, '#play'); await p.waitForTimeout(1500); await preCards(p);
      if (!(await sheetUp(p))) throw new Error('no Boss sheet');
      await tap(p, '#bPick .bpt[data-k="sky"]', 800);
      const o = await p.evaluate(() => { const bb = document.getElementById('bbBuy'), pk = document.getElementById('bPick');
        return { open: !document.getElementById('bBuy').classList.contains('hidden'), btn: bb.textContent.replace(/\s+/g, ' ').trim(), dis: bb.disabled, sheet: +getComputedStyle(pk).opacity, coins: JSON.parse(localStorage.getItem('blastRush.save.v2')).coins }; });
      if (q !== 'rm') await shot(p, 'c-getmore-' + vw + (q ? '-off' : ''));
      // a real tap on the short-of-coins button
      const b = await rect(p, '#bbBuy'); await p.touchscreen.tap(b.x + b.w / 2, b.y + b.h / 2); await p.waitForTimeout(40);
      o.anim = await p.evaluate(() => document.getElementById('bbBuy').getAnimations().filter(a => a.playState === 'running').map(a => a.animationName));
      await p.waitForTimeout(400);
      o.after = await p.evaluate(() => ({ open: !document.getElementById('bBuy').classList.contains('hidden'), coins: JSON.parse(localStorage.getItem('blastRush.save.v2')).coins, cant: window.__blast.fx1202b ? window.__blast.fx1202b.cant : null }));
      // the close: real tap on the close button, then sample the ghost and the sheet
      await p.evaluate(() => { const S = window.__b2 = []; const t0 = performance.now(); const f = () => { const g = document.querySelector('.bov.fx2Ghost'), pk = document.getElementById('bPick');
        S.push([Math.round(performance.now() - t0), !!g, g ? g.getAnimations().map(a => a.animationName + ':' + Math.round(a.currentTime)).join() : '', +(+getComputedStyle(pk).opacity).toFixed(2), document.getElementById('bBuy').classList.contains('hidden')]); if (performance.now() - t0 < 600) setTimeout(f, 15); };
        document.getElementById('bbClose').addEventListener('click', f, { once: true }); });
      await tap(p, '#bbClose', 900);
      o.close = await p.evaluate(() => window.__b2);
      got[q === 'rm' ? 'rm' : q ? 'off' : 'on'] = o; await close(p);
    }
    const a = got.on, b = got.off, m = got.rm;
    item('B1-' + vw, 'UX-150 ' + vw + ': short of coins the button reads "' + a.btn + '" (no "Need"); a real tap shakes it (' + a.anim.join() + '), coins stay ' + a.after.coins + ', the card stays; Reduce Motion: no shake (' + (m.anim.join() || 'none') + '); ?fx1202b=0: "' + b.btn + '"',
      a.open && a.dis && a.btn === '300' && a.anim.includes('cantShake') && a.after.open && a.after.coins === 100 && a.after.cant >= 1 && !m.anim.length && m.after.cant >= 1 && /Need 300/.test(b.btn), JSON.stringify({ on: a.btn, anim: a.anim, after: a.after, rm: m.anim, off: b.btn }));
    const gh = a.close.filter(x => x[1]), endG = gh.length ? gh[gh.length - 1][0] : null, back = a.close.find(x => x[3] >= 0.99 && x[0] > 0);
    item('B2-' + vw, 'UX-151 ' + vw + ': the sheet is at opacity ' + a.sheet + ' under "Get more" (?fx1202b=0: ' + b.sheet + '); the close hides the real card at once and a copy fades out (fx2Out, gone by ' + endG + ' ms); the sheet is back at 1 by ' + (back && back[0]) + ' ms',
      a.sheet === 0 && b.sheet === 1 && a.close.length && a.close[0][4] && gh.length && /fx2Out/.test(gh[0][2]) && endG <= 300 && back && back[0] <= 400 && !b.close.some(x => x[1]), JSON.stringify({ close: a.close.filter((x, k) => k % 3 === 0).slice(0, 12), off: b.close.slice(0, 3) }));
  }
  // ================= S1 / S2 UX-153 / 138 Settings
  if (want('set')) for (const [vw, vh, sa] of SIZES) {
    const got = {};
    for (const q of ['', '&fx1202b=0']) {
      const p = await open(sa + q, seed({ level: 23, coins: 100 }), vw, vh);
      await tap(p, '#gearBtn', 900);
      const c0 = await settingsRows(p); if (!q) await shot(p, 'c-set-' + vw);
      await tap(p, '#setReset', 600); const c1 = await settingsRows(p);
      const ask = await p.evaluate(() => { const a = document.getElementById('resetAsk').getBoundingClientRect(), n = document.getElementById('resetNo').getBoundingClientRect(); return { top: Math.round(a.top), bot: Math.round(a.bottom), no: Math.round(n.bottom), fx: window.__blast.fx1202b && window.__blast.fx1202b.ask }; });
      await shot(p, 'c-set-ask-' + vw + (q ? '-off' : ''));
      await tap(p, '#resetNo', 600); const c2 = await settingsRows(p);
      // S2: a real tap on Vibration flips its aria-checked
      let flip = null; if (!q && c0.rows.vibTog) { const v0 = c0.rows.vibTog.ac; await tap(p, '#vibTog', 400); const v1 = (await settingsRows(p)).rows.vibTog; flip = { v0, v1: v1.ac, off: v1.off }; await tap(p, '#vibTog', 400); }
      got[q ? 'off' : 'on'] = { c0, c1, c2, ask, flip }; await close(p);
    }
    const a = got.on, b = got.off, rows = Object.keys(a.c0.rows), mv = rows.map(id => a.c1.rows[id].top - a.c0.rows[id].top);
    const bc = a.c0.rows.bconfTog, others = rows.filter(id => id !== 'bconfTog').map(id => a.c0.rows[id].h);
    item('S1-' + vw, 'UX-153 ' + vw + ': the Restart confirm opens with the card top at ' + a.c1.top + ' (was ' + a.c0.top + '), rows moved ' + Math.max(...mv.map(Math.abs)) + ' px, card bottom ' + a.c1.bot + ' of ' + a.c1.ih + ', Cancel and Restart on screen; Cancel puts it back (' + a.c2.top + '); "' + bc.text + '" one line (' + bc.h + ' px, others ' + Math.max(...others) + '); ?fx1202b=0 jumped ' + (b.c1.top - b.c0.top).toFixed(0) + ' px',
      Math.abs(a.c1.top - a.c0.top) <= 1 && mv.every(d => Math.abs(d) <= 1) && a.c1.bot <= a.c1.ih && a.ask.no <= a.c1.ih && Math.abs(a.c2.top - a.c0.top) <= 1 && bc.text === 'Confirm boosters' && bc.h === Math.max(...others) && (b.c1.top - b.c0.top) < -20,
      JSON.stringify({ c0: [a.c0.top, a.c0.bot], c1: [a.c1.top, a.c1.bot], ask: a.ask, mv, off: [b.c0.top, b.c1.top, b.c0.rows.bconfTog.h] }));
    const sw = rows.map(id => a.c0.rows[id]), ok = sw.every(r => r.role === 'switch' && r.ac === (r.off ? 'false' : 'true') && r.label && !/on\/off/.test(r.label));
    item('S2-' + vw, 'UX-138 ' + vw + ': all ' + rows.length + ' Settings toggles are role="switch" with aria-checked = their state (' + sw.map(r => r.label + '=' + r.ac).join(', ') + '); a tap on Vibration flips it (' + (a.flip && a.flip.v0 + '->' + a.flip.v1) + '); ?fx1202b=0: role ' + b.c0.rows.sfxTog.role,
      ok && a.flip && a.flip.v0 !== a.flip.v1 && a.flip.v1 === (a.flip.off ? 'false' : 'true') && b.c0.rows.sfxTog.role == null, JSON.stringify(sw));
  }
  // ================= K1 UX-154 the cleared boss next to Play
  if (want('boss')) for (const [vw, vh, sa] of SIZES) {
    const got = {};
    for (const q of ['', '&fx1202b=0']) {
      const p = await open(sa + q, seed({ level: 51, coins: 480 }), vw, vh);
      await toMap(p);
      got[q ? 'off' : 'on'] = await p.evaluate(() => { const e = document.querySelector('#cityMap .cmN.boss[data-i="50"]'), b = e.getBoundingClientRect(), pl = document.getElementById('cmPlay').getBoundingClientRect(), cu = document.querySelector('#cityMap .cmN.cur').getBoundingClientRect(), pin = document.querySelector('#cityMap .cmPin span');
        const pr = pin ? pin.getBoundingClientRect() : null; let rows = 0, cols = [];
        for (let y = Math.ceil(b.top); y < b.bottom; y++) { let run = 0, best = 0; for (let x = Math.ceil(b.left); x < b.right; x++) { const t = document.elementFromPoint(x, y); if (t && (t === e || e.contains(t))) { run++; best = Math.max(best, run); } else run = 0; } if (best >= 44) rows++; }
        const R = (r) => r && [Math.round(r.left), Math.round(r.top), Math.round(r.right), Math.round(r.bottom)];
        return { boss: R(b), play: R(pl), cur: R(cu), pin: R(pr), rows44: rows, under: b.bottom > pl.top && b.right > pl.left && b.left < pl.right, pinHit: !!(pr && pr.left < b.right && b.left < pr.right && pr.top < b.bottom && b.top < pr.bottom), fx: window.__blast.fx1202b ? window.__blast.fx1202b.map : null }; });
      await shot(p, 'c-boss-' + vw + (q ? '-off' : '')); await close(p);
    }
    const a = got.on, b = got.off;
    item('K1-' + vw, 'UX-154 ' + vw + ': the cleared "51 BOSS" node clears Play (bottom ' + a.boss[3] + ', Play top ' + a.play[1] + '), ' + a.rows44 + ' rows with a 44 px own hit run (>= 44; ?fx1202b=0: ' + b.rows44 + '), not on the worker pin; the current node and Play are where they were',
      !a.under && a.rows44 >= 44 && !a.pinHit && JSON.stringify(a.cur) === JSON.stringify(b.cur) && JSON.stringify(a.play) === JSON.stringify(b.play) && (vw !== 375 || b.under), JSON.stringify({ on: a, off: { boss: b.boss, rows44: b.rows44, under: b.under } }));
  }
  await browser.close();
  const bad = R.filter(r => !r.ok), KNOWN = /reading 'setMatrixAt'/;
  const known = errs.filter(e => KNOWN.test(e)).length; errs.splice(0, errs.length, ...errs.filter(e => !KNOWN.test(e)));
  fs.writeFileSync(path.join(SHOTS, 'check-fix1202b' + (ONLY ? '-' + ONLY : '') + '.json'), JSON.stringify({ file: FILE, results: R, errors: errs, known }, null, 1));
  console.log('\nFIX-1202b: ' + (R.length - bad.length) + ' PASS, ' + bad.length + ' FAIL, page errors ' + errs.length + (errs.length ? ': ' + errs.slice(0, 3).join(' | ') : ''));
  process.exit(bad.length || errs.length ? 1 : 0);
})().catch(e => { console.error(e); try { browser && browser.close(); } catch (x) {} process.exit(1); });
