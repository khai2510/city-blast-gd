#!/usr/bin/env node
/* City Blast! -> Unity level exporter (ws-unity prototype).
 * Runs the web build headless (Playwright + Chromium), plays each slot with the game's own test API, and dumps the
 * RUNTIME state the Unity prototype needs: every body (pose, size, material, hp, mass, building id, keep / anchor / prop),
 * every bond (the Rapier joint the game made: anchors, normal axis, stiffness k, capacities t/s/m/c), the per-building
 * base rule groups (piers / skin / decks, BASE v15), the level rules (TNT stock, waves, 85 % target, keep max, pad, yaw)
 * and the global tuning tables (MEMBERS, BONDS, BOND_K, CHARGES.tnt, solver + crush constants).
 * Nothing is hand-copied: what the web game builds is what Unity loads.
 *
 *   1. build the web game:      node src/tools/build-main.js /tmp/game.html
 *   2. local libs (no CDN):     BLAST_LIBS=<dir> with three.min.js (r128) and rapier3d-compat-0.19.3/rapier.mjs
 *                               (npm pack three@0.128.0 @dimforge/rapier3d-compat@0.19.3, see unity/README.md)
 *   3. export:                  NODE_PATH=$(npm root -g) BLAST_LIBS=<dir> node unity/tools/export-levels.js /tmp/game.html [slots=1,2,7]
 * Output: unity/CityBlastU/Assets/Resources/Levels/Lxx.json (xx = slot, 2 digits); EXPORT_OUT=<dir> writes elsewhere (to diff first).
 * U-32: blocks[].kd = the visual decor pieces on each member, kdGeo = their shapes (page geometry), materials[].hide.
 */
'use strict';
const path = require('path'), fs = require('fs');
const FILE = path.resolve(process.argv[2] || ''), SLOTS = (process.argv[3] || '1,2,7').split(',').map(Number);
const LIBS = process.env.BLAST_LIBS || '/dev/shm/cb-rel-libs';
const OUT = process.env.EXPORT_OUT ? path.resolve(process.env.EXPORT_OUT) : path.join(__dirname, '..', 'CityBlastU', 'Assets', 'Resources', 'Levels');
if (!fs.existsSync(FILE)) { console.error('usage: export-levels.js <built game.html> [slots csv]'); process.exit(2); }
// U-130a: a level edited by hand in Unity's Level Editor carries "handEdited" in its Lxx.json. Exporting over it would throw that work
// away, so the export stops before it starts (levelgen's only writer is this script). FORCE_HAND=1 overwrites on purpose; to give a
// level back to levelgen use "Quay lại bản cũ" in the editor.
const levelFile = s => path.join(OUT, 'L' + String(s).padStart(2, '0') + '.json');
const HAND = SLOTS.map(s => { try { const h = JSON.parse(fs.readFileSync(levelFile(s), 'utf8')).handEdited; return h ? 'L' + s + ' (' + h + ')' : null; } catch (e) { return null; } }).filter(Boolean);
if (HAND.length && process.env.FORCE_HAND !== '1') {
  console.error('export-levels.js: TỪ CHỐI ghi đè màn đã sửa tay trong Level Editor: ' + HAND.join(', ') + '\n  Xuất ra chỗ khác: EXPORT_OUT=<thư mục>. Cố ý ghi đè: FORCE_HAND=1.');
  process.exit(3);
}

// runs inside the page after __blast.test.play(slotIndex, 1)
function dump() {
  const T = window.__blast.test, B = window.__blastI.blocks(), Ls = window.__blastI.links(), L = T.level(), st = window.__blast.state();
  const r4 = v => Math.round(v * 1e4) / 1e4, v3 = v => [r4(v.x), r4(v.y), r4(v.z)];
  const idx = new Map(B.map((b, i) => [b, i]));
  const keys = {};
  const hex = c => '#' + ('000000' + (c >>> 0).toString(16)).slice(-6);
  const colorOf = b => {   // the colour the player sees: per-instance colour if the member is instanced, else its material's
    try { if (b.im && b.im.instanceColor && b.slot != null) { const a = b.im.instanceColor.array, k = b.slot * 3;
      const s = x => { x = Math.max(0, Math.min(1, x)); return Math.round(255 * (x <= 0.0031308 ? 12.92 * x : 1.055 * Math.pow(x, 1 / 2.4) - 0.055)); };
      return '#' + [a[k], a[k + 1], a[k + 2]].map(s).map(n => ('0' + n.toString(16)).slice(-2)).join(''); } } catch (e) {}
    return b.key === 'slab' ? hex(L.palette) : hex(b.def.color);
  };
  // U-32 decor: the web draws every building's look (trims, cornices, window frames, roofs, lamps, interiors...) as visual
  // pieces riding on a member (b.kd, l6KdAdd: shape g, colour, offset o / rotation q / size s in the member's frame, no body).
  // Per piece: [g, colour as drawn (instance colour, sRGB hex), ox, oy, oz, qx, qy, qz, qw, sx, sy, sz]. The shapes are the
  // page's own geometries (kdGeo below), so nothing is re-modelled by hand.
  const toHex = a => '#' + a.map(x => { x = Math.max(0, Math.min(1, x)); return Math.round(255 * (x <= 0.0031308 ? 12.92 * x : 1.055 * Math.pow(x, 1 / 2.4) - 0.055)); })
    .map(n => ('0' + n.toString(16)).slice(-2)).join('');
  const kdGeo = {}, kdCol = new THREE.Color();
  const kdOf = b => (b.kd || []).filter(p => p.im).map(p => {
    if (!kdGeo[p.g]) { const g = p.im.geometry, m = Array.isArray(p.im.material) ? p.im.material[0] : p.im.material;
      const pos = g.attributes.position.array, nrm = g.attributes.normal ? g.attributes.normal.array : null;
      const idx = g.index ? Array.from(g.index.array) : Array.from({ length: pos.length / 3 }, (_, k) => k);
      kdGeo[p.g] = { v: Array.from(pos, r4), n: nrm ? Array.from(nrm, r4) : null, i: idx,
        mat: m.isMeshBasicMaterial ? 'basic' : 'lambert', transparent: !!m.transparent, opacity: m.opacity == null ? 1 : r4(m.opacity), shadow: !!p.im.castShadow }; }
    let c = '#ffffff';
    if (p.im.instanceColor) { p.im.getColorAt(p.ii, kdCol); c = toHex([kdCol.r, kdCol.g, kdCol.b]); }
    return [p.g, c, r4(p.o.x), r4(p.o.y), r4(p.o.z), r4(p.q.x), r4(p.q.y), r4(p.q.z), r4(p.q.w), r4(p.s.x), r4(p.s.y), r4(p.s.z)];
  });
  const blocks = B.map((b, i) => {
    keys[b.key] = 1;
    const o = { i, key: b.key, bid: b.bid == null ? null : String(b.bid), floor: b.floor || 0, keep: !!b.keep, prop: !!b.prop, anchor: !!b.anchor,
      weak: !!b.weak, hard7: !!(window.LV7 && window.LV7.isHard7 && window.LV7.isHard7(b)), cyl: b.key === 'tank',
      spawn: v3(b.spawn), p: v3(b.P), q: [r4(b.Q.x), r4(b.Q.y), r4(b.Q.z), r4(b.Q.w)], h: b.half.map(r4),
      hp: b.hp >= 1e8 ? 1e9 : r4(b.hp), mass: r4(b.mass), color: colorOf(b) };
    const kd = kdOf(b); if (kd.length) o.kd = kd;
    return o;
  });
  const links = Ls.filter(l => l.alive).map(l => ({ a: idx.get(l.a), b: idx.get(l.b), a1: v3(l.a1), a2: v3(l.a2), n: l.n, sign: l.sign,
    k: l.k, cap: { t: l.cap.t, s: l.cap.s, m: l.cap.m, c: l.cap.c } }));
  const groups = [], seen = new Set();
  B.forEach(b => { const G = b.baseG; if (!G || seen.has(G)) return; seen.add(G);
    const ids = a => (a || []).map(x => idx.get(x)).filter(x => x != null);
    // U-83 L20 (base spec shoveAll: 1, Unity only): the tip `shove` also pushes every member of the building above its ground decks, not
    // only the deck (Unity 20/12: a 46 m tower cut at the foot crumbled in place and its top fell back onto the school in 8/10 runs with
    // the deck-only shove; the web is deterministic and falls the right way with it). The web game never reads this list.
    let decks = G.decks;
    if (G.sp.shoveAll) { const y0 = Math.max(...G.decks.map(d => d.spawn.y), 0);
      decks = decks.concat(B.filter(b => String(b.bid) === String(G.bid) && !b.anchor && !b.prop && !b.keep && b.rb && b.spawn.y > y0 + 0.5 && G.decks.indexOf(b) < 0)); }
    groups.push({ bid: String(G.bid), rule: G.sp.rule, n: G.sp.n || 2, reach: G.sp.reach || 1.6, hold: G.sp.hold || 0, sag: G.sp.sag ? 1 : 0,
      shove: G.sp.shove || 0, via: !!G.via, piers: ids(G.piers), skin: ids(G.skin), decks: ids(decks), c: G.c.map(r4), hh: G.h.map(r4), gap: r4(G.gap) }); });
  const defs = {}; B.forEach(b => { defs[b.key] = defs[b.key] || b.def; });
  const mats = {}; Object.keys(keys).forEach(k => { const m = defs[k]; mats[k] = { hp: m.hp, density: m.density, fric: m.fric, rest: m.rest, dmg: m.dmg,
    armor: m.armor, shatter: m.shatter, bond: m.bond, color: hex(m.color), glass: !!m.glass, volatile: !!m.volatile, prop: !!m.prop,
    hide: (() => { const h = B.find(b => b.key === k && b.im); return h ? !h.im.visible : !!m.hide; })() }; });   // hidden member: only its decor is drawn
  const rules = {}; ['hard7', 'stage7', 'rack7', 'drop7', 'layer7', 'cap7', 'hit7', 'dom7'].forEach(k => { if (L[k]) rules[k] = L[k]; });
  return {
    format: 'cityblast-level/1', slot: st.level, name: L.name, target: L.target, keepMax: L.keepMax, stock: Object.assign({}, st.stock),
    waves: L.waves || 0, maxWaves: st.waves, tntStart: L.tntStart || null, hint: L.hint || null, ftip: L.ftip || null, yaw: L.yaw || 0,
    pad: L.pad || null, palette: hex(L.palette), tier: L.tier || null, hard: !!(L.tier === 'H' || L.tier === 'SH' || L.hard), boss: !!L.boss, dbl: !!L.dbl, keepName: L.keep && L.keep.name || null, rules,
    materials: mats,
    counts: { blocks: blocks.length, links: links.length, groups: groups.length, kd: blocks.reduce((n, b) => n + (b.kd ? b.kd.length : 0), 0) },
    blocks, links, groups, kdGeo
  };
}

// the tuning tables live inside the game's closure (not on window): read them from the built source text, so they are
// exactly what the build ships (a table that moved or was renamed stops the export instead of going stale)
const HTML = fs.readFileSync(FILE, 'utf8');
const grab = (re, what) => { const m = HTML.match(re); if (!m) throw new Error('export: cannot find ' + what + ' in the build'); return m[1]; };
const js = src => Function('"use strict"; return (' + src + ');')();
const num = (name) => +grab(new RegExp('\\b' + name + ' *= *([-0-9.e]+)'), name);
const TABLES = {
  bonds: js(grab(/var BONDS = (\{[\s\S]*?\n\});/, 'BONDS')),
  tnt: js(grab(/\n *tnt: *(\{[^}]*\})/, 'CHARGES.tnt')),
  constants: { gravity: num('G'), dt: 1 / 60, solverIterations: +grab(/SOLVER_IT = \+\(QS\.get\("it"\) \|\| (\d+)\)/, 'SOLVER_IT'),
    pgsIterations: +grab(/SOLVER_PGS = \+\(QS\.get\("pgs"\) \|\| (\d+)\)/, 'SOLVER_PGS'),
    crushN: num('CRUSH_N'), bondA0: num('BOND_A0'), bondK: js(grab(/var BOND_K = (\{[^}]*\})/, 'BOND_K')),
    maxFrag: +grab(/MAX_FRAG = \+\(QS\.get\("mf"\)\|\|(\d+)\)/, 'MAX_FRAG'), bodyCap: num('BODY_CAP'),
    tiltMaxDeg: +grab(/TILT_MAX = (\d+)\*Math\.PI/, 'TILT_MAX'), standDrop: 1.2, groundY: 1.5, impactMin: 2.6, impactBase: 3.5, impactMul: 10 }
};

(async () => {
  const { chromium } = require('playwright');
  fs.mkdirSync(OUT, { recursive: true });
  const browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  const ctx = await browser.newContext({ viewport: { width: 393, height: 852 }, deviceScaleFactor: 1 });
  const p = await ctx.newPage();
  p.on('pageerror', e => console.log('pageerror: ' + e.message.slice(0, 200)));
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'three.min.js')), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'rapier3d-compat-0.19.3/rapier.mjs')), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  await p.goto('file://' + FILE + '?debug=1&x=1');   // debug=1 exposes window.__blastI (raw blocks + links)
  await p.waitForFunction(() => window.__blast && window.__blast.test && window.__blastI, null, { timeout: 120000 });
  for (const s of SLOTS) {
    const d = await p.evaluate(`(function(){ window.__blast.test.play(${s - 1}, 1); return (${dump.toString()})(); })()`);
    // the level's own solution (L.sol, what the level bot plays): where each TNT goes, then the web's result for it
    d.plan = await p.evaluate(`(function(){ var T = window.__blast.test, L = T.level(), B = window.__blastI.blocks(), out = [];
      (L.sol || []).forEach(function(e){ var m = T.select(e[1], e[2])[e[3]]; if(!m) return; var b = B[m.i];
        out.push({ i: m.i, p: [b.P.x + m.nx*b.half[0], b.P.y - 0.3*b.half[1], b.P.z + m.nz*b.half[2]].map(function(v){ return Math.round(v*1e4)/1e4; }) }); });
      return out; })()`);
    d.web = await p.evaluate(`(function(){ var T = window.__blast.test, r = [], placed = T.solve();
      for (var w = 0; w < 6; w++) { if (!T.fire()) break; var x = T.run(12); r.push({ wave: x.wave, phase: x.phase, pct: Math.round(x.pct*1000)/10 });
        if (x.phase === 'done') break; placed = T.solve(); }
      var st = window.__blast.state(); return { waves: r, final: Math.round(st.pct*1000)/10, result: st.result ? { ok: st.result.ok, pct: Math.round(st.result.pct*1000)/10, code: st.result.code || null } : null }; })()`);
    Object.assign(d, TABLES);
    if (d.slot !== s) throw new Error('slot mismatch: asked ' + s + ', got ' + d.slot);
    const f = levelFile(s);
    fs.writeFileSync(f, JSON.stringify(d));
    console.log('L' + s + ' "' + d.name + '": ' + d.counts.blocks + ' bodies, ' + d.counts.links + ' bonds, ' + d.counts.groups + ' base groups, ' + d.counts.kd + ' decor pieces (' + Object.keys(d.kdGeo).join('/') + '), TNT ' + JSON.stringify(d.stock) +
      ', keep ' + d.blocks.filter(b => b.keep && !b.anchor).length + ', rules ' + (Object.keys(d.rules).join(',') || '-') + ', web plan ' + d.plan.length + ' TNT -> ' + JSON.stringify(d.web) + ' -> ' + path.relative(process.cwd(), f) + ' (' + (fs.statSync(f).size / 1024).toFixed(0) + ' KB)');
  }
  await browser.close();
})().catch(e => { console.error(e); process.exit(1); });
