#!/usr/bin/env node
/* City Blast! checks for FIX-1202c (tester round 02/12/2026, feedback/2026-12-02 designer GD-139, group A, surroundings only):
 * the low side parts on a camera-facing side of the hero move within the lot on 3 Market Hall (arcade B), 4 Hop Kiln (cottage C)
 * and 8 Airfield Tower (baggage hall S, wing C). ?fx1202c=0 = before.
 *   NODE_PATH=/opt/node22/lib/node_modules BLAST_LIBS=<dir> flock /dev/shm/chrome.lock node src/main/check-fix1202c.js <game.html> [shots dir]
 * One headless Chrome, touch, 393 x 852 with ?sa=59,0,34,0. Opens each level as a player does (Play, cards, booster sheet) and reads
 * the opening view after the members stop moving on screen. Prints PASS / FAIL, exits 1 on a FAIL or a page error.
 *   C1  ?fx1202c=0: nothing moved, every moved part at its level-data spot (today's game)
 *   C2  fix on: 3 B, 4 C, 8 S + C at their new spots; per part the member count and key mix are unchanged; the hero A and every other
 *       part keep their footprint (x0 x1 z0 z1 top within 1 cm of ?fx1202c=0)
 *   C3  fix on: frame.padOut() = 0 on 3 4 8; the opening zoom (frame zOpen) vs ?fx1202c=0 printed, asserted <= 1.6 (the lot is deeper:
 *       the moved part stands behind the hero, so the opening frame widens; known cost, reported)
 *   C4  the blind first wave (check-fix1201a's rule: lowest standing storey, nearest on screen first, ceil(TNT/3) members; 3 reads 0.7 s
 *       apart): L3 fix on = hero A only, ?fx1202c=0 = the arcade B first; L4 / L8 fix on = the landing part S only (the hero's own
 *       z+ fall zone; designer §4 order note) and no C in the first two waves' worth of the blind order (2 x ceil(TNT/3)), while with
 *       ?fx1202c=0 C is in it (A/B proof of GD-139)
 *   C5  L5 Shot Tower (no move proposed) is unchanged: same parts, same footprints, same blind wave on vs off */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2] || 'index-main.html'), SHOTS = path.resolve(process.argv[3] || path.join(path.dirname(FILE), 'fix1202c-shots'));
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
// the opening view of level lv (1-based) under query q, after the camera settles
const view = async (lv, q, shotName) => {
  const p = await open(q, seed({ level: lv - 1, coins: 0 }));
  try {
    await playIn(p);
    await p.waitForFunction(() => { const s = window.__blast.frame.state(); return s && s.settled; }, null, { timeout: 60000, polling: 250 }).catch(() => {});
    // then until the members stop moving on screen (two reads in a row within 1.5 px, as the 30/11 tester's settle()): the opening
    // ease runs for seconds at headless fps, and a read during it ranks the members differently (LEARNINGS FIX-1127)
    for (let k = 0, last = null, same = 0; k < 60 && same < 2; k++) { const q = await p.evaluate(() => window.__blast.members().filter(x => x.onScreen).slice(0, 40).map(x => [x.sx, x.sy]));
      if (last && q.length === last.length && q.every((v, i) => Math.abs(v[0] - last[i][0]) < 1.5 && Math.abs(v[1] - last[i][1]) < 1.5)) same++; else same = 0; last = q; await p.waitForTimeout(500); }
    const o = await p.evaluate(() => {
      const B = window.__blast, FX = B.fx1202c, M = B.members(), s = B.state(), bid = B.fx1130a.bids(), fr = B.frame.state();
      const n = Math.ceil(((s.stock && s.stock.tnt) || s.tnt || 8) / 3);
      const cand = M.filter(m => !m.keep && !m.prop && m.onScreen && m.standing !== false && m.sx > 8 && m.sx < 385 && m.sy > 90 && m.sy < 760);
      const vis = (m) => m.pickable || B.tap2.visPt(m.i);   // check-fix1201a blindPick: only what the player can see
      const minY = Math.min(...cand.map(m => m.y)), g = cand.filter(m => m.y < minY + 2.5 && vis(m)).sort((a, b) => b.sy - a.sy);
      const keys = {}; M.forEach(m => { const k = bid[m.i]; if (!k) return; (keys[k] = keys[k] || {})[m.key] = (keys[k][m.key] || 0) + 1; });
      const near = {}; M.forEach(m => { const k = bid[m.i]; if (!k || !m.onScreen || m.y > minY + 2.5) return; near[k] = Math.max(near[k] || 0, Math.round(m.sy)); });
      const rest = cand.filter(m => !(m.y < minY + 2.5) && vis(m)).sort((a, b) => (a.y - b.y) || (b.sy - a.sy));
      return { name: s.name, on: FX.on, moved: FX.moved, err: FX.err, parts: B.fx1130a.parts(), keys, near, blind: g.slice(0, n).map(m => bid[m.i]), order: g.concat(rest).slice(0, 2 * n).map(m => bid[m.i]), n, tnt: (s.stock && s.stock.tnt) || s.tnt,
        pad: B.frame.padOut(), zOpen: fr && fr.zOpen, yawOpen: fr && fr.yawOpen, turn: fr && fr.turn };
    });
    // the idle sway moves the view a few px: read the blind ranking twice more, 0.7 s apart, and keep every read
    o.blinds = [o.blind];
    for (let k = 0; k < 2; k++) { await p.waitForTimeout(700); o.blinds.push(await p.evaluate((n) => { const B = window.__blast, bid = B.fx1130a.bids();
      const cand = B.members().filter(m => !m.keep && !m.prop && m.onScreen && m.standing !== false && m.sx > 8 && m.sx < 385 && m.sy > 90 && m.sy < 760);
      const minY = Math.min(...cand.map(m => m.y)); return cand.filter(m => m.y < minY + 2.5 && (m.pickable || B.tap2.visPt(m.i))).sort((a, b) => b.sy - a.sy).slice(0, n).map(m => bid[m.i]); }, o.n)); }
    if (shotName) await p.screenshot({ path: path.join(SHOTS, shotName + '.jpg'), type: 'jpeg', quality: 62 });
    return o;
  } finally { await close(p); }
};
const MOVED = { 3: { B: [[0, 7.4], [0, -12.5]] }, 4: { C: [[8.8, -3.9], [3, -14.5]] }, 8: { S: [[3.8, 5.7], [9.7, -4.7]], C: [[9, -4.1], [3, -15]] } };
const centre = (q) => [+((q.x0 + q.x1) / 2).toFixed(2), +((q.z0 + q.z1) / 2).toFixed(2)];
const near = (a, b, t) => Math.abs(a[0] - b[0]) <= (t || 0.6) && Math.abs(a[1] - b[1]) <= (t || 0.6);
const LV = [3, 4, 8];
(async () => {
  browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  const off = {}, on = {};
  for (const lv of [3, 4, 8, 5]) { off[lv] = await view(lv, '&fx1202c=0', lv === 5 ? null : 'L' + lv + '-off'); on[lv] = await view(lv, '', lv === 5 ? null : 'L' + lv + '-on'); }
  // C1
  { const bad = []; for (const lv of LV) { if (off[lv].on || off[lv].moved.length) bad.push(lv + ' moved'); for (const id of Object.keys(MOVED[lv])) { const c = centre(off[lv].parts[id]); if (!near(c, MOVED[lv][id][0])) bad.push(lv + ':' + id + '@' + c); } }
    item('C1', '?fx1202c=0: nothing moved, the side parts at their level-data spots', !bad.length, bad.join(' ') || 'ok'); }
  // C2
  { const bad = [], at = {}; for (const lv of LV) { const a = on[lv], b = off[lv], ids = Object.keys(MOVED[lv]);
      for (const id of ids) { const c = centre(a.parts[id]); at[lv + id] = c; if (!near(c, MOVED[lv][id][1])) bad.push(lv + ':' + id + ' at ' + c); }
      for (const k of Object.keys(b.parts)) { if (!a.parts[k] || a.parts[k].n !== b.parts[k].n || JSON.stringify(a.keys[k]) !== JSON.stringify(b.keys[k])) bad.push(lv + ':' + k + ' members/keys');
        if (!ids.includes(k)) for (const f of ['x0', 'x1', 'z0', 'z1', 'top']) if (Math.abs(a.parts[k][f] - b.parts[k][f]) > 0.01) { bad.push(lv + ':' + k + '.' + f); break; }
        if (ids.includes(k) && Math.abs(a.parts[k].top - b.parts[k].top) > 0.01) bad.push(lv + ':' + k + '.top'); }
      if (ids.includes('A')) bad.push(lv + ': hero A in MOVED'); }
    item('C2', 'fix on: 3 B, 4 C, 8 S + C at their new spots; members and keys unchanged per part; the hero A and the other parts not moved', !bad.length, bad.join(' ') || JSON.stringify(at)); }
  // C3
  { const r = {}, bad = []; for (const lv of LV) { const z = on[lv].zOpen / off[lv].zOpen; r[lv] = { out: on[lv].pad.n, outOff: off[lv].pad.n, zoom: +z.toFixed(3) }; if (on[lv].pad.n || z > 1.6 || z < 0.88) bad.push(lv); }
    item('C3', 'fix on: frame.padOut() = 0; the opening zoom-out vs ?fx1202c=0 printed (the deeper lot: 3 ~1.2, 4 ~1.5, 8 ~1.2), asserted <= 1.6', !bad.length, JSON.stringify(r)); }
  // C4
  { const r = {}, bad = []; for (const lv of LV) { const a = on[lv], b = off[lv]; r[lv] = { off: b.blinds.map(x => x.join('')).join(','), on: a.blinds.map(x => x.join('')).join(','), orderOn: a.order.join(''), orderOff: b.order.join('') };
      if (lv === 3) { if (a.blinds.some(x => !x.length || x.some(k => k !== 'A'))) bad.push('3 on'); if (b.blinds.some(x => !x.length || x[0] !== 'B')) bad.push('3 off'); }
      else { if (a.blinds.some(x => !x.length || x.some(k => k !== 'S'))) bad.push(lv + ' on w1'); if (a.order.includes('C')) bad.push(lv + ' on C in 2 waves'); if (!b.order.includes('C')) bad.push(lv + ' off no C'); } }
    item('C4', 'blind first wave (lowest storey, nearest on screen, ceil(TNT/3); 3 reads): L3 on = hero only, off = arcade first; L4 / L8 on = S only and no C in 2 waves of the order, off = C in them', !bad.length, (bad.length ? bad.join(' ') + ' ' : '') + JSON.stringify(r)); }
  // C5
  { const a = on[5], b = off[5], bad = []; for (const k of Object.keys(b.parts)) for (const f of ['x0', 'x1', 'z0', 'z1', 'top']) if (!a.parts[k] || Math.abs(a.parts[k][f] - b.parts[k][f]) > 0.01) { bad.push(k + '.' + f); break; }
    if (a.moved.some(m => m.lv === 'Shot Tower') || a.blind.join('') !== b.blind.join('')) bad.push('blind ' + a.blind.join('') + '/' + b.blind.join(''));
    item('C5', 'L5 Shot Tower unchanged (no move proposed): same parts and footprints, same blind wave', !bad.length, bad.join(' ') || a.blind.join('')); }
  await browser.close();
  const fail = R.filter(r => !r.ok).length;
  fs.writeFileSync(path.join(SHOTS, 'check-fix1202c.json'), JSON.stringify({ file: FILE, items: R, errs, off, on }, null, 1));
  console.log(`\n${R.length - fail} PASS / ${fail} FAIL, page errors ${errs.length}` + (errs.length ? '\n' + errs.slice(0, 5).join('\n') : ''));
  process.exit(fail || errs.length ? 1 : 0);
})().catch(e => { console.error(e); process.exit(2); });
