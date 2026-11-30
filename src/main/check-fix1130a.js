#!/usr/bin/env node
/* City Blast! checks for FIX-1130a (tester round 30/11/2026, feedback/2026-11-30 DIGEST "3 fixes for the Lead" no. 1, group A:
 * GD-126 / U-3 side buildings off the camera front, GD-127 (A part) L9 opening side). ?fx1130=0 = before, ?polish2=0 = the pre-POLISH2 game.
 *   NODE_PATH=/opt/node22/lib/node_modules BLAST_LIBS=<dir> flock /dev/shm/chrome.lock node src/main/check-fix1130a.js <game.html> [shots dir]
 * One headless Chrome, touch, 393 x 852 with ?sa=59,0,34,0. Opens each level as a player does (Play, cards, booster sheet) and reads
 * the opening view after the camera settles. Prints PASS / FAIL, exits 1 on a FAIL or a page error.
 *   A1  ?fx1130=0: nothing moved, every side part at its level-data spot, L9 opens on yaw 0.12 (today's game)
 *   A2  ?polish2=0: nothing moved either (the pre-POLISH2 game stays exactly as it was)
 *   A3  fix on: 11 B, 51 C, 52 C, 55 F stand at their new spots; per part the member count and key mix are unchanged; hero parts and
 *       protected buildings have the same footprint as with ?fx1130=0
 *   A4  fix on: frame.padOut() = 0 on 11 51 52 55 and the opening zoom within 8% of ?fx1130=0
 *   A5  fix on: the blind first wave (the 30/11 tester rule: lowest storey, nearest on screen, ceil(TNT/3) members) is all hero members on
 *       11 51 52 55; with ?fx1130=0 its first member is the side building (A/B proof of GD-126)
 *   A6  35 Shell Hall is unchanged (its shed in front is the level's lesson): same shed spot, the blind wave still on the shed
 *   A7  L9 (GD-127): opens on yaw -0.12 (-45 degrees); the chimney's ground storey is nearer on screen than the boiler house, and
 *       pick() at the chimney's visible point maps to a chimney member
 *   A8  L9 with ?fx1130=0: the house is nearer (the 30/11 view: A/B proof) */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2] || 'index-main.html'), SHOTS = path.resolve(process.argv[3] || path.join(path.dirname(FILE), 'fix1130a-shots'));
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
      const B = window.__blast, FX = B.fx1130a, M = B.members(), s = B.state(), bid = FX.bids(), fr = B.frame.state();
      const n = Math.ceil(((s.stock && s.stock.tnt) || s.tnt || 8) / 3);
      const cand = M.filter(m => !m.keep && !m.prop && m.onScreen && m.standing !== false && m.sx > 8 && m.sx < 385 && m.sy > 90 && m.sy < 760);
      const minY = Math.min(...cand.map(m => m.y)), g = cand.filter(m => m.y < minY + 2.5).sort((a, b) => b.sy - a.sy);
      const keys = {}; M.forEach(m => { const k = bid[m.i]; if (!k) return; (keys[k] = keys[k] || {})[m.key] = (keys[k][m.key] || 0) + 1; });
      const near = {}; M.forEach(m => { const k = bid[m.i]; if (!k || !m.onScreen || m.y > minY + 2.5) return; near[k] = Math.max(near[k] || 0, Math.round(m.sy)); });
      return { name: s.name, on: FX.on, moved: FX.moved, yaw: FX.yaw, err: FX.err, parts: FX.parts(), keys, near, blind: g.slice(0, n).map(m => bid[m.i]), n,
        pad: B.frame.padOut(), zOpen: fr && fr.zOpen, yawOpen: fr && fr.yawOpen, turn: fr && fr.turn };
    });
    // the idle sway moves the view a few px: read the blind ranking twice more, 0.7 s apart, and keep every read
    o.blinds = [o.blind];
    for (let k = 0; k < 2; k++) { await p.waitForTimeout(700); o.blinds.push(await p.evaluate((n) => { const B = window.__blast, bid = B.fx1130a.bids();
      const cand = B.members().filter(m => !m.keep && !m.prop && m.onScreen && m.standing !== false && m.sx > 8 && m.sx < 385 && m.sy > 90 && m.sy < 760);
      const minY = Math.min(...cand.map(m => m.y)); return cand.filter(m => m.y < minY + 2.5).sort((a, b) => b.sy - a.sy).slice(0, n).map(m => bid[m.i]); }, o.n)); }
    if (o.name === 'Boiler Stack') {   // A7: pick() at the chimney's visible ground point
      o.pick = await p.evaluate(() => { const B = window.__blast, bid = B.fx1130a.bids(), M = B.members().filter(m => bid[m.i] === 'A' && m.onScreen && !m.keep);
        const y0 = Math.min(...M.map(m => m.y)); const low = M.filter(m => m.y < y0 + 2.5).sort((a, b) => b.sy - a.sy);
        for (const m of low) { const v = B.tap2.visPt(m.i); if (!v) continue; const r = B.test.pickAt(v.x, v.y), i = r && typeof r === "object" ? r.i : r; if (i != null && i >= 0) return { at: [Math.round(v.x), Math.round(v.y)], part: bid[i] }; } return null; });
    }
    if (shotName) await p.screenshot({ path: path.join(SHOTS, shotName + '.jpg'), type: 'jpeg', quality: 62 });
    return o;
  } finally { await close(p); }
};
const MOVED = { 11: ['B', [12, 1], [-18.5, 7.3]], 51: ['C', [10.6, -10], [9.5, -18]], 52: ['C', [16.5, -8], [9.5, -19.5]], 55: ['F', [0, 10.5], [-17, 8]] };
const centre = (q) => [+((q.x0 + q.x1) / 2).toFixed(2), +((q.z0 + q.z1) / 2).toFixed(2)];
const near = (a, b, t) => Math.abs(a[0] - b[0]) <= (t || 0.6) && Math.abs(a[1] - b[1]) <= (t || 0.6);
(async () => {
  browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  const off = {}, on = {}, p2off = {};
  for (const lv of [11, 51, 52, 55, 35, 9]) { off[lv] = await view(lv, '&fx1130=0', 'L' + lv + '-off'); on[lv] = await view(lv, '', 'L' + lv + '-on'); }
  for (const lv of [11, 55]) p2off[lv] = await view(lv, '&polish2=0', null);
  // A1
  { const bad = []; for (const lv of [11, 51, 52, 55]) { const [id, was] = MOVED[lv], c = centre(off[lv].parts[id]); if (off[lv].on || off[lv].moved.length || !near(c, was)) bad.push(lv + ':' + id + '@' + c); }
    if (Math.abs(off[9].yawOpen - 0.12) > 1e-3) bad.push('9 yaw ' + off[9].yawOpen);
    item('A1', '?fx1130=0: nothing moved, the side parts at their level-data spots, L9 opens on yaw 0.12', !bad.length, bad.join(' ') || 'ok'); }
  // A2
  { const bad = []; for (const lv of [11, 55]) { const [id, was] = MOVED[lv], c = centre(p2off[lv].parts[id]); if (p2off[lv].moved.length || !near(c, was)) bad.push(lv + ':' + id + '@' + c); }
    item('A2', '?polish2=0: nothing moved (the pre-POLISH2 game as it was)', !bad.length, bad.join(' ') || 'ok'); }
  // A3
  { const bad = []; for (const lv of [11, 51, 52, 55]) { const [id, , to] = MOVED[lv], a = on[lv], b = off[lv];
      if (!near(centre(a.parts[id]), to)) bad.push(lv + ':' + id + ' at ' + centre(a.parts[id]));
      for (const k of Object.keys(b.parts)) { if (!a.parts[k] || a.parts[k].n !== b.parts[k].n || JSON.stringify(a.keys[k]) !== JSON.stringify(b.keys[k])) bad.push(lv + ':' + k + ' members/keys');
        if (k !== id) for (const f of ['x0', 'x1', 'z0', 'z1', 'top']) if (Math.abs(a.parts[k][f] - b.parts[k][f]) > 0.01) { bad.push(lv + ':' + k + '.' + f); break; } } }
    item('A3', 'fix on: 11 B, 51 C, 52 C, 55 F at their new spots; members and keys unchanged per part; hero and protected parts not moved', !bad.length, bad.join(' ') || JSON.stringify(Object.fromEntries([11, 51, 52, 55].map(lv => [lv, centre(on[lv].parts[MOVED[lv][0]])])))); }
  // A4
  { const r = {}, bad = []; for (const lv of [11, 51, 52, 55]) { const z = on[lv].zOpen / off[lv].zOpen; r[lv] = { out: on[lv].pad.n, zoom: +z.toFixed(3) }; if (on[lv].pad.n || z > 1.08 || z < 0.92) bad.push(lv); }
    item('A4', 'fix on: frame.padOut() = 0 and the opening zoom within 8% of ?fx1130=0 (11 51 52 55)', !bad.length, JSON.stringify(r)); }
  // A5
  { const r = {}, bad = []; for (const lv of [11, 51, 52, 55]) { const id = MOVED[lv][0]; r[lv] = { off: off[lv].blinds.map(b => b.join('')).join(','), on: on[lv].blinds.map(b => b.join('')).join(',') };
      if (on[lv].blinds.some(b => !b.length || b.some(k => !/^[AQRSVU]$/.test(k)) || b.includes(id))) bad.push(lv + ' on');
      if (off[lv].blinds.some(b => !b.length || b[0] !== id)) bad.push(lv + ' off'); }
    item('A5', 'blind first wave (lowest storey, nearest on screen, ceil(TNT/3); 3 reads 0.7 s apart): fix on = hero members only; ?fx1130=0 = the side building first', !bad.length, (bad.length ? bad.join(' ') + ' ' : '') + JSON.stringify(r)); }
  // A6
  { const a = on[35], b = off[35], c1 = centre(a.parts.S), c0 = centre(b.parts.S);
    item('A6', '35 Shell Hall unchanged: the shed (its lesson) at the same spot, the blind wave still on it, same zoom', near(c1, c0, 0.01) && a.blind.every(k => k === 'S') && Math.abs(a.zOpen - b.zOpen) < 1e-3 && !a.moved.some(m => m.lv === 'Shell Hall'), JSON.stringify({ S: c1, blind: a.blind.join(''), z: [a.zOpen, b.zOpen] })); }
  // A7 / A8
  { const a = on[9], b = off[9];
    item('A7', 'L9 (GD-127): opens on yaw -0.12 (turned to -45 degrees); the chimney (A) ground storey nearer on screen than the boiler house (B); pick() at its visible point = a chimney member',
      Math.abs(a.yawOpen + 0.12) < 1e-3 && a.turn < 0 && a.near.A > a.near.B && a.pick && a.pick.part === 'A' && a.blind[0] === 'A', JSON.stringify({ yaw: a.yawOpen, turn: a.turn, near: a.near, pick: a.pick, blind: a.blind.join('') }));
    item('A8', 'L9 with ?fx1130=0: the boiler house nearer (the 30/11 view, A/B proof)', b.near.B > b.near.A && b.blind[0] === 'B', JSON.stringify({ yaw: b.yawOpen, near: b.near, blind: b.blind.join('') })); }
  await browser.close();
  const fail = R.filter(r => !r.ok).length;
  fs.writeFileSync(path.join(SHOTS, 'check-fix1130a.json'), JSON.stringify({ file: FILE, items: R, errs, off, on }, null, 1));
  console.log(`\n${R.length - fail} PASS / ${fail} FAIL, page errors ${errs.length}` + (errs.length ? '\n' + errs.slice(0, 5).join('\n') : ''));
  process.exit(fail || errs.length ? 1 : 0);
})().catch(e => { console.error(e); process.exit(2); });
