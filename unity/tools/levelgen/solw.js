#!/usr/bin/env node
/* U-301 (PREP 02/01/2027): a workshop level's solution wave by wave (L.solW) and named probe plans, resolved to "block index + point",
 * for Unity's bench play.cs mode Y. Why: the export writes only L.sol into the level JSON ("plan"), and L81-L100 set sol = wave 1 only,
 * so play.cs V could not play their whole solution on Unity.
 *   NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib \
 *     node unity/tools/levelgen/solw.js <game.html> <slot> <level.json> [probes.json|-] [out dir]
 * game.html : the workshop page of that level (lv.sh build, e.g. a copy of /tmp/u301/L<slot>/game.html; KEEPHP or not only moves the web %).
 * level.json: the JSON that goes into the game. The page's blocks must match it (same count, start position within 2 cm), else exit 1:
 *             a page built from another version of lv/L<slot>.js would give block indices of another level.
 * probes.json (optional, "-" = none): { "<name>": [ [ [sel, floor, idx, count], ... ], ... ] } = waves of entries (as scan-lab.js plans),
 *             e.g. a cheap one-wave win the spec names ("B:z-", 0, 1, 3 = 3 TNT on the 2nd member of B's z- face, ground storey).
 * Out: <out dir, default /tmp/cbm/solw>/L<slot>.txt, one TNT a line "<plan> <wave> <block> <x> <y> <z>", web frame, the point on the
 * block at its pose in the level JSON (what play.cs maps onto the block's pose when the wave starts, as mode V does with "plan"):
 *   sol   = every wave of L.solW resolved at level start (the way the export resolves L.sol into "plan")
 *   sol~  = each wave resolved on the web when that wave starts (check.js wavesW: what the workshop measured)
 *   <name>, <name>~ = the same for each probe.
 * Prints, per plan, TNT per wave and the web % after each wave for both. Never writes the level JSON or anything in the repo. */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const [FILE_, SLOT_, JSONF_, PROBES_, OUT_] = process.argv.slice(2);
if (!FILE_ || !SLOT_ || !JSONF_) { console.error('usage: solw.js <game.html> <slot> <level.json> [probes.json|-] [out dir]'); process.exit(2); }
const FILE = path.resolve(FILE_), SLOT = +SLOT_, JSONF = path.resolve(JSONF_), OUT = path.resolve(OUT_ || '/tmp/cbm/solw');
const LIBS = process.env.BLAST_LIBS || '/tmp/cb-libs/lib';
const LV = JSON.parse(fs.readFileSync(JSONF, 'utf8'));
const PROBES = PROBES_ && PROBES_ !== '-' ? JSON.parse(fs.readFileSync(path.resolve(PROBES_), 'utf8')) : {};
if (LV.slot !== SLOT) { console.error('solw.js: ' + JSONF + ' is slot ' + LV.slot + ', not ' + SLOT); process.exit(2); }

// in-page helpers (stringified). Entries: ['tnt', sel, floor, idx] (solW) or [sel, floor, idx, count] (probe).
const LIB = `
var T = window.__blast.test, I = window.__blastI;
function r4(v){ return Math.round(v*1e4)/1e4; }
function norm(e){ return typeof e[0] === 'string' && e[0].indexOf(':') < 0 && e.length === 4 && typeof e[1] === 'string' && typeof e[3] === 'number' && e[0] !== 'zc' && e[0] !== 'core'
  ? { sel:e[1], fl:e[2], ix:e[3], n:1 } : { sel:e[0], fl:e[1], ix:e[2], n:e[3] || 1 }; }
function qrot(q, v){ var x=v[0], y=v[1], z=v[2], qx=q[0], qy=q[1], qz=q[2], qw=q[3];
  var ix = qw*x + qy*z - qz*y, iy = qw*y + qz*x - qx*z, iz = qw*z + qx*y - qy*x, iw = -qx*x - qy*y - qz*z;
  return [ix*qw + iw*-qx + iy*-qz - iz*-qy, iy*qw + iw*-qy + iz*-qx - ix*-qz, iz*qw + iw*-qz + ix*-qy - iy*-qx]; }
function pose(b){ return { p:[b.P.x, b.P.y, b.P.z], q:[b.Q.x, b.Q.y, b.Q.z, b.Q.w] }; }
// one entry -> the member the web picks now and the web's point on it (placeOn: P + n*half, 30 % below the middle)
function pick(e){ var m = T.select(e.sel, e.fl)[e.ix]; if(!m) return null; var b = I.blocks()[m.i];
  return { i:m.i, nx:m.nx, nz:m.nz, pt:[b.P.x + m.nx*b.half[0], b.P.y - 0.3*b.half[1], b.P.z + m.nz*b.half[2]] }; }
// a point on block i now -> the same point on block i at its start pose S[i]
function toStart(S, i, pt){ var b = I.blocks()[i], now = pose(b), d = [pt[0]-now.p[0], pt[1]-now.p[1], pt[2]-now.p[2]];
  var qi = [-now.q[0], -now.q[1], -now.q[2], now.q[3]], loc = qrot(qi, d), w = qrot(S[i].q, loc);
  return [r4(S[i].p[0] + w[0]), r4(S[i].p[1] + w[1]), r4(S[i].p[2] + w[2])]; }
function startPoses(){ return I.blocks().map(pose); }
function pct(){ return Math.round(window.__blast.state().pct*1000)/10; }
`;
const run = (p, body) => p.evaluate('(function(){' + LIB + 'T.play(' + (SLOT - 1) + ', 1);' + body + '})()');

(async () => {
  const browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await (await browser.newContext({ viewport: { width: 393, height: 852 } })).newPage();
  p.on('pageerror', e => console.log('pageerror: ' + e.message.slice(0, 200)));
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'three.min.js')), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'rapier3d-compat-0.19.3/rapier.mjs')), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  await p.goto('file://' + FILE + '?debug=1&x=1');
  await p.waitForFunction(() => window.__blast && window.__blast.test && window.__blastI, null, { timeout: 120000 });

  // 1. the page must be the level of the JSON
  const pg = await run(p, 'var L = T.level(); return { name:L.name, slot:L.slot, solW:L.solW || [L.sol || []], poses:startPoses().map(function(s){ return s.p; }) };');
  const jp = LV.blocks.map(b => b.p);
  let dmax = 0; if (pg.poses.length === jp.length) pg.poses.forEach((q, i) => { for (let k = 0; k < 3; k++) dmax = Math.max(dmax, Math.abs(q[k] - jp[i][k])); });
  const match = pg.poses.length === jp.length && dmax < 0.02;
  console.log('L' + SLOT + ' "' + pg.name + '": page ' + pg.poses.length + ' blocks, json ' + jp.length + ', max start offset ' + dmax.toFixed(4) + ' m -> ' + (match ? 'match' : 'MISMATCH'));
  if (!match) { await browser.close(); process.exit(1); }

  const plans = Object.assign({ sol: pg.solW }, PROBES), lines = [];
  for (const name of Object.keys(plans)) {
    const W = JSON.stringify(plans[name]);
    // 2. start: resolve every wave now, then play it on a fresh page wave by wave (placeOn the same block + face, pose of that moment)
    const st = await run(p, `var W = ${W}, S = startPoses(), R = [], miss = 0;
      W.forEach(function(w){ var r = []; w.forEach(function(e0){ var e = norm(e0), m = pick(e); if(!m){ miss += e.n; return; }
        for(var k = 0; k < e.n; k++) r.push({ i:m.i, nx:m.nx, nz:m.nz, p:toStart(S, m.i, m.pt) }); }); R.push(r); });
      return { R:R, miss:miss };`);
    const stWeb = await run(p, `var R = ${JSON.stringify(st.R)}, out = [], used = 0;
      for(var w = 0; w < R.length; w++){ var n = 0; R[w].forEach(function(q){ var b = I.blocks()[q.i]; if(b.dead || !b.rb) return; if(T.placeOn('tnt', q.i, q.nx, q.nz) === 'ok') n++; });
        used += n; if(!n || !T.fire()) break; var x = T.run(14); out.push(Math.round(x.pct*1000)/10 + (x.phase === 'done' ? (x.result && x.result.ok ? ' WIN' : ' end') : '')); if(x.phase === 'done') break; }
      return { out:out, used:used };`);
    // 3. live: resolve each wave on the web when it starts (T.solve does select + placeOn), note where it went
    const lv = await run(p, `var W = ${W}, S = startPoses(), R = [], out = [], miss = 0, used = 0;
      for(var w = 0; w < W.length; w++){ var r = [], sol = [];
        W[w].forEach(function(e0){ var e = norm(e0), m = pick(e); if(!m){ miss += e.n; return; }
          for(var k = 0; k < e.n; k++){ r.push({ i:m.i, p:toStart(S, m.i, m.pt) }); sol.push(['tnt', e.sel, e.fl, e.ix]); } });
        var put = T.solve(sol).filter(function(q){ return q === 'ok'; }).length; used += put; R.push(r);
        if(!put || !T.fire()) break; var x = T.run(14); out.push(Math.round(x.pct*1000)/10 + (x.phase === 'done' ? (x.result && x.result.ok ? ' WIN' : ' end') : '')); if(x.phase === 'done') break; }
      return { R:R, out:out, miss:miss, used:used };`);
    st.R.forEach((w, k) => w.forEach(q => lines.push([name, k + 1, q.i].concat(q.p).join(' '))));
    lv.R.forEach((w, k) => w.forEach(q => lines.push([name + '~', k + 1, q.i].concat(q.p).join(' '))));
    const same = lv.R.map((w, k) => { const a = (st.R[k] || []).map(q => q.i).sort((x, y) => x - y).join(','), b = w.map(q => q.i).sort((x, y) => x - y).join(','); return a === b ? 'same' : 'DIFF'; });
    console.log('  ' + name + ': start ' + st.R.map(w => w.length).join('+') + ' TNT' + (st.miss ? ' (miss ' + st.miss + ')' : '') + ', web ' + (stWeb.out.join(' -> ') || '-') +
      ' | live ' + lv.R.map(w => w.length).join('+') + (lv.miss ? ' (miss ' + lv.miss + ')' : '') + ', web ' + (lv.out.join(' -> ') || '-') + ' | blocks per wave start vs live: ' + same.join(' '));
  }
  fs.mkdirSync(OUT, { recursive: true });
  const f = path.join(OUT, 'L' + SLOT + '.txt');
  fs.writeFileSync(f, '# L' + SLOT + ' ' + pg.name + ' (solw.js ' + new Date().toISOString() + ', ' + path.basename(JSONF) + ' ' + LV.blocks.length + ' blocks): <plan> <wave> <block> <x> <y> <z> (web)\n' + lines.join('\n') + '\n');
  console.log('  -> ' + f + ' (' + lines.length + ' lines)');
  await browser.close();
})().catch(e => { console.error(e); process.exit(1); });
