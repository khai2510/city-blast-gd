#!/usr/bin/env node
/* City Blast! checks for FIX-1203c (Khai D-blast-L14EASE 03/12: "giảm độ khó level 14 một tí"; group A, surroundings only, STD §4 lever 5):
 * slot 14 Watch Keep (H2, Mac data) opens from the other front corner, level yaw 0.35 -> -0.35, so the keep is nearest on screen
 * instead of the TNT-proof hall, and its lose line is the level's own principle line again. ?fx1203c=0 = before.
 *   NODE_PATH=/opt/node22/lib/node_modules BLAST_LIBS=<dir> flock /dev/shm/chrome.lock node src/main/check-fix1203c.js <game.html> [shots dir]
 * One headless Chrome, touch, 393 x 852 with ?sa=59,0,34,0. Opens slot 14 as a player does (Play, cards, booster sheet) and reads the
 * opening view after the members stop moving on screen.
 *   C1  ?fx1203c=0: nothing changed (fx1203c.on false, no yaw record), Watch Keep yaw 0.35 as in release/g7-hard-levels.json
 *   C2  fix on: Watch Keep yaw -0.35 (fx1203c.yaw 0.35 -> -0.35) and the lose line back to the level's own ftip "Two legs side by
 *       side: it falls that way." (was FTIP H2 "Stone ignores TNT. Dark piers need more blasts."); every part keeps its footprint, member count and key mix, the TNT
 *       stock is the same (25): only the view changed
 *   C3  the blind first wave (check-fix1201a's rule: lowest standing storey, nearest on screen first, ceil(TNT/3); 3 reads 0.7 s apart):
 *       fix on = at least 3 taps on the keep A; ?fx1203c=0 = none on the keep (G / R first: the measured wall)
 *   C4  every other level's data (name, yaw, tier, TNT, parts) is the same on and off (__blast.lv7.L() = LEVELS)
 * Measured with these builds (numbers in city-blast/SYNC.md FIX-1203c): blind real taps 22 % -> 52-68 %, expert aim 90 % unchanged. */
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
      const B = window.__blast, FX = B.fx1203c, M = B.members(), s = B.state(), bid = B.fx1130a.bids(), fr = B.frame.state();
      const n = Math.ceil(((s.stock && s.stock.tnt) || s.tnt || 8) / 3);
      const cand = M.filter(m => !m.keep && !m.prop && m.onScreen && m.standing !== false && m.sx > 8 && m.sx < 385 && m.sy > 90 && m.sy < 760);
      const vis = (m) => m.pickable || B.tap2.visPt(m.i);   // check-fix1201a blindPick: only what the player can see
      const minY = Math.min(...cand.map(m => m.y)), g = cand.filter(m => m.y < minY + 2.5 && vis(m)).sort((a, b) => b.sy - a.sy);
      const keys = {}; M.forEach(m => { const k = bid[m.i]; if (!k) return; (keys[k] = keys[k] || {})[m.key] = (keys[k][m.key] || 0) + 1; });
      const near = {}; M.forEach(m => { const k = bid[m.i]; if (!k || !m.onScreen || m.y > minY + 2.5) return; near[k] = Math.max(near[k] || 0, Math.round(m.sy)); });
      const rest = cand.filter(m => !(m.y < minY + 2.5) && vis(m)).sort((a, b) => (a.y - b.y) || (b.sy - a.sy));
      const LV = (B.lv7 && B.lv7.L ? B.lv7.L() : []).map(D => D && JSON.stringify([D.name, D.name === 'Watch Keep' ? null : D.yaw, D.tier, D.charges && D.charges.tnt, (D.parts || []).map(q => [q.id, q.kind, q.x, q.z])]));
      return { name: s.name, on: FX.on, yawRec: FX.yaw, lvYaw: B.test.level().yaw, ftip: B.test.level().ftip, ftipRec: FX.ftip, lvs: LV, err: FX.err, parts: B.fx1130a.parts(), keys, near, blind: g.slice(0, n).map(m => bid[m.i]), order: g.concat(rest).slice(0, 2 * n).map(m => bid[m.i]), n, tnt: (s.stock && s.stock.tnt) || s.tnt,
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
(async () => {
  browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  const off = await view(14, '&fx1203c=0', 'L14-off'), on = await view(14, '', 'L14-on');
  item('C1', '?fx1203c=0: nothing changed, Watch Keep yaw 0.35 (level data), lose line = FTIP H2', off.name === 'Watch Keep' && !off.on && !off.yawRec && !off.ftipRec && Math.abs(off.lvYaw - 0.35) < 1e-9 && off.ftip === 'Stone ignores TNT. Dark piers need more blasts.', JSON.stringify({ name: off.name, on: off.on, yaw: off.lvYaw, ftip: off.ftip }));
  { const bad = []; if (on.name !== 'Watch Keep' || !on.on || on.err) bad.push('state ' + on.name + ' ' + on.on + ' ' + on.err);
    if (!on.yawRec || on.yawRec.from !== 0.35 || on.yawRec.to !== -0.35 || Math.abs(on.lvYaw + 0.35) > 1e-9) bad.push('yaw ' + JSON.stringify(on.yawRec) + ' ' + on.lvYaw);
    for (const k of new Set(Object.keys(off.parts).concat(Object.keys(on.parts)))) { const a = on.parts[k], b = off.parts[k];
      if (!a || !b || a.n !== b.n || JSON.stringify(on.keys[k]) !== JSON.stringify(off.keys[k])) { bad.push(k + ' members/keys'); continue; }
      for (const f of ['x0', 'x1', 'z0', 'z1', 'top']) if (Math.abs(a[f] - b[f]) > 0.01) { bad.push(k + '.' + f); break; } }
    if (on.tnt !== off.tnt) bad.push('tnt ' + on.tnt + '/' + off.tnt);
    if (on.ftip !== 'Two legs side by side: it falls that way.' || !on.ftipRec) bad.push('ftip ' + on.ftip);
    item('C2', 'fix on: Watch Keep yaw -0.35, lose line "Two legs side by side: it falls that way."; every part, member count, key mix and the TNT (' + on.tnt + ') as with ?fx1203c=0', !bad.length, bad.join(' ') || 'parts ' + Object.keys(on.parts).join('')); }
  { const cnt = (L) => L.map(x => x.filter(k => k === 'A').length), a = cnt(on.blinds), b = cnt(off.blinds);
    const ok = a.every(n => n >= 3) && b.every(n => n === 0);
    item('C3', 'blind first wave (ceil(TNT/3) = ' + on.n + ', 3 reads): fix on >= 3 taps on the keep A, ?fx1203c=0 none', ok, JSON.stringify({ on: on.blinds.map(x => x.join('')), off: off.blinds.map(x => x.join('')) })); }
  { const d = []; const n = Math.max(on.lvs.length, off.lvs.length); for (let k = 0; k < n; k++) if (on.lvs[k] !== off.lvs[k]) d.push(k + 1);
    item('C4', 'every other level unchanged (name, yaw, tier, TNT, parts; ' + on.lvs.length + ' levels)', on.lvs.length > 40 && !d.length, d.join(',') || 'same'); }
  await browser.close();
  const fail = R.filter(r => !r.ok).length;
  fs.writeFileSync(path.join(SHOTS, 'check-fix1203c.json'), JSON.stringify({ file: FILE, items: R, errs, off, on }, null, 1));
  console.log(`\n${R.length - fail} PASS / ${fail} FAIL, page errors ${errs.length}` + (errs.length ? '\n' + errs.slice(0, 5).join('\n') : ''));
  process.exit(fail || errs.length ? 1 : 0);
})().catch(e => { console.error(e); process.exit(2); });
