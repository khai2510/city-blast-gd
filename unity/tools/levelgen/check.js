#!/usr/bin/env node
/* U-42 checks on the web build of the remade levels (before the export to Unity; Unity re-checks with its own physics, BotBench).
 *   NODE_PATH=<dir with playwright> BLAST_LIBS=<dir> node unity/tools/levelgen/check.js /tmp/game-u.html [slots csv]
 * Per slot (blast-level-standard / the spec's §8 table, web physics):
 *   stand   8 s untouched: bonds lost, members dead, max drift (m), % -> want 0 / 0 / < 0.05 / 0
 *   plan    the sample plan (L.sol), one BLAST, then L.sol again per wave: % per wave -> want >= 85 in wave 1
 *           (L.solW + L.u42.multi: wave i = solW[i]; wave 1 inside [w1min, w1max], the last solW wave >= 85; oneWave = solW[0] + multi.extra < 85)
 *   one     sol[0] alone: % and share of that building brought down
 *   wrong   the lesson done wrong (the whole stock on the wall panels of the lesson building): % -> want < 50 (spec §8; RULES §9 gate 5 is < 80)
 *   pad     farthest corner of any non-prop body from the pad centre vs pad.r (+0.5, BotBench's rule) and of any target vs 17.7 m
 *   size    bodies (<= 450), tallest member top per building
 *   occ45   lesson posts of L.u42.legs buildings seen from both 45° camera signs (unity/levels-gd/occ45.py on the real boxes);
 *           L.u42.other (U-70, buildings on the ground): only OTHER buildings count as blockers (a corner post among its own walls)
 *   phe     L.u42.phe (U-70, Khai 18/12: L1-5 aim at PHÊ, not a precise lesson; TNT on the walls may win too): wrong / occ45 are info, not gates
 * Exit 1 if a gate fails. */
'use strict';
const path = require('path'), fs = require('fs'), cp = require('child_process');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2] || ''), LIBS = process.env.BLAST_LIBS || '/tmp/cb-libs/lib';
if(!fs.existsSync(FILE)) { console.error('usage: check.js <game-u.html> [slots csv]'); process.exit(2); }
const SLOTS = (process.argv[3] || '1').split(',').map(Number);
const OCC = path.join(__dirname, '..', '..', 'levels-gd');

async function page(browser){
  const p = await (await browser.newContext({ viewport: { width: 393, height: 852 } })).newPage();
  p.on('pageerror', e => console.log('pageerror: ' + e.message.slice(0, 200)));
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'three.min.js')), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'rapier3d-compat-0.19.3/rapier.mjs')), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  await p.goto('file://' + FILE + '?debug=1&x=1');
  await p.waitForFunction(() => window.__blast && window.__blast.test && window.__blastI, null, { timeout: 120000 });
  return p;
}
// in-page helpers (stringified)
const LIB = `
var T = window.__blast.test, I = window.__blastI;
function r1(v){ return Math.round(v*10)/10; }
function wavesW(sw){ var out = []; T.solve(sw[0]); for(var w = 0; w < 6; w++){ if(!T.fire()) break; var x = T.run(14); out.push(r1(x.pct*100)); if(x.phase === 'done') break; T.solve(sw[Math.min(w + 1, sw.length - 1)]); } return out; }
function waves(first){ var out = [], placed = first(); for(var w = 0; w < 6; w++){ if(!T.fire()) break; var x = T.run(14); out.push(r1(x.pct*100)); if(x.phase === 'done') break; placed = T.solve(); } return out; }
function downOf(bid){ var B = I.blocks(), m = 0, d = 0; B.forEach(function(b){ if(b.anchor || b.prop || b.keep || b.bid !== bid) return; m += b.mass; if(b.dead || b.spawn.y - b.P.y > 2) d += b.mass; }); return m ? Math.round(100*d/m) : 0; }
`;
const L_alt = info => !!(info.alt && Object.keys(info.alt).length);
const run = (p, slot, body) => p.evaluate('(function(){' + LIB + 'T.play(' + (slot - 1) + ', 1);' + body + '})()');

(async () => {
  const browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  let bad = 0;
  for(const s of SLOTS){
    const p = await page(browser), out = { slot: s }, fails = [];
    const info = await run(p, s, `var L = T.level(), B = I.blocks(), byB = {}, far = 0, farT = 0, pr = L.pad || {dx:0, dz:0, r:0};
      B.forEach(function(b){ if(b.prop) return; var q = b.Q || {x:0,y:0,z:0,w:1}, yaw = Math.atan2(2*(q.w*q.y + q.x*q.z), 1 - 2*(q.y*q.y + q.z*q.z)), c = Math.cos(yaw), sn = Math.sin(yaw);
        for(var e = 0; e < 4; e++){ var ex = (e & 1 ? 1 : -1)*b.half[0], ez = (e & 2 ? 1 : -1)*b.half[2], x = b.spawn.x + ex*c + ez*sn, z = b.spawn.z - ex*sn + ez*c;
          far = Math.max(far, Math.hypot(x - (pr.dx || 0), z - (pr.dz || 0))); if(!b.anchor && !b.keep) farT = Math.max(farT, Math.hypot(x, z)); }
        if(b.anchor) return; var k = b.bid || '?'; byB[k] = Math.max(byB[k] || 0, b.spawn.y + b.half[1]); });
      var legs = (L.u42 && L.u42.legs) || [], solids = [], lg = [];
      B.forEach(function(b){ if(b.anchor || b.prop) return; var up = !b.keep && b.floor === 0 && b.half[1] > 0.8 && b.half[1] > 1.4*Math.max(b.half[0], b.half[2]);
        var tag = (b.bid || '?') + ':' + B.indexOf(b); solids.push([tag, b.spawn.x, b.spawn.z, 2*b.half[0], 2*b.half[2], b.spawn.y - b.half[1], b.spawn.y + b.half[1]]);
        if(up && legs.indexOf(b.bid) >= 0 && (!(L.u42 && L.u42.inner) || b.u42in)) lg.push([tag, b.spawn.x, b.spawn.z, 2*Math.min(b.half[0], b.half[2])].concat(L.u42 && L.u42.other ? [1] : [])); });
      return { multi:(L.u42 && L.u42.multi && L.solW) ? { w1min:L.u42.multi.w1min, w1max:L.u42.multi.w1max, nw:L.solW.length } : null, phe:!!(L.u42 && L.u42.phe), occInfo:(L.u42 && L.u42.occInfo) || '', alt:(L.u42 && L.u42.alt) || null, altOnly:!!(L.u42 && L.u42.alt && L.u42.altOnly), name:L.name, bodies:B.length, links:I.links().filter(function(l){ return l.alive; }).length, tops:byB, far:r1(far), farT:r1(farT), padR:pr.r, stock:L.charges, solids:solids, legs:lg };`);
    if(process.env.OCCDBG) console.error(JSON.stringify(info.legs.map(l => [l[0], Math.round(l[1]*10)/10, Math.round(l[2]*10)/10])));   // lesson-post tags + x, z (map occ45 ids)
    Object.assign(out, { name: info.name, bodies: info.bodies, links: info.links, tops: Object.fromEntries(Object.entries(info.tops).map(([k, v]) => [k, Math.round(v * 10) / 10])), far: info.far, farT: info.farT, padR: info.padR });
    if(info.bodies > 450) fails.push('size: ' + info.bodies + ' bodies > 450');
    if(info.far > info.padR + 0.5) fails.push('pad: farthest body corner ' + info.far + ' m > r ' + info.padR + ' + 0.5');
    if(info.farT > 17.7) fails.push('pad: farthest target corner ' + info.farT + ' m > 17.7');
    out.stand = await run(p, s, `var B = I.blocks(), n0 = I.links().filter(function(l){ return l.alive; }).length; T.step(480);
      var drift = 0, dead = 0; B.forEach(function(b){ if(b.anchor || b.prop) return; if(b.dead) dead++; else drift = Math.max(drift, Math.hypot(b.P.x - b.spawn.x, b.P.y - b.spawn.y, b.P.z - b.spawn.z)); });
      return { lost: n0 - I.links().filter(function(l){ return l.alive; }).length, dead: dead, drift: Math.round(drift*1000)/1000, pct: r1(T.score()*100) };`);
    if(out.stand.lost || out.stand.dead || out.stand.drift > 0.05 || out.stand.pct > 0) fails.push('stand: ' + JSON.stringify(out.stand));
    // L.solW (U-62 L10, multi-wave lesson): wave i places solW[i]; L.u42.multi = { w1min, w1max, extra }: wave 1 must stay inside
    // [w1min, w1max] (a big first collapse that cannot win), the last wave of solW must reach 85; multi.extra = TNT a player could add to
    // wave 1 on what the camera shows (solW[0] + extra in ONE blast must stay < 85: spec §7 gate 3)
    if(info.multi){
      out.plan = await run(p, s, 'return wavesW(T.level().solW);');
      const nw = info.multi.nw, last = out.plan[Math.min(nw, out.plan.length) - 1];
      if(!(out.plan[0] >= info.multi.w1min && out.plan[0] <= info.multi.w1max)) fails.push('plan: wave 1 ' + out.plan[0] + ' % not in [' + info.multi.w1min + ', ' + info.multi.w1max + ']');
      if(!(last >= 85)) fails.push('plan: wave ' + nw + ' ' + last + ' % < 85');
      out.oneWave = await run(p, s, 'var L = T.level(), e = L.solW[0].concat(L.u42.multi.extra || []), r = T.solve(e); T.fire(); var x = T.run(14); return { tnt: r.filter(function(q){ return q !== "nomember" && q; }).length, pct: r1(x.pct*100) };');
      if(!(out.oneWave.pct < 85)) fails.push('one wave: ' + out.oneWave.pct + ' % >= 85 with ' + out.oneWave.tnt + ' TNT');
    } else {
      out.plan = await run(p, s, 'return waves(function(){ return T.solve(); });');
      if(!(out.plan[0] >= 85)) fails.push('plan: wave 1 ' + out.plan[0] + ' % < 85');
    }
    out.one = await run(p, s, `var L = T.level(), e = L.sol[0], bid = e[1].split(':')[0]; T.solve([e]); T.fire(); var x = T.run(14); return { pct: r1(x.pct*100), bid: bid, down: downOf(bid) };`);
    // spec §1 "the first try fails because": the whole stock on the wall panels of the lesson building (sol[0]), camera-facing first;
    // L.u42.wrong = other buildings too (round robin)
    out.wrong = await run(p, s, `var L = T.level(), B = I.blocks(), n = L.charges.tnt || 4, put = 0, by = {}, only = (L.u42 && L.u42.wrong) || [L.sol[0][1].split(':')[0]];
      B.filter(function(b){ return !b.dead && /wall|wwall|bkw|pan/.test(b.key) && b.a1face && only.indexOf(b.bid) >= 0; }).sort(function(a, b){ return (b.spawn.z + b.spawn.x) - (a.spawn.z + a.spawn.x); })
        .forEach(function(b){ (by[b.bid] = by[b.bid] || []).push(b); });
      var ids = Object.keys(by).sort(), walls = []; for(var r = 0; walls.length < n && r < 50; r++) ids.forEach(function(id){ if(by[id][r] && walls.length < n) walls.push(by[id][r]); });
      // a player tapping the big wall panels spreads the charges: none within L.u42.spread m (default 5.5, the README's 'one charge one post' spacing) of another (two on one panel
      // pair = a TNT on the post between them, which is the right lesson, not the wrong one)
      var sp = (L.u42 && L.u42.spread) || 5.5, at = [];
      B.filter(function(b){ return !b.dead && /wall|wwall|bkw|pan/.test(b.key) && b.a1face && only.indexOf(b.bid) >= 0; }).forEach(function(b){ if(walls.indexOf(b) < 0) walls.push(b); });
      for(var k = 0; k < walls.length && put < n; k++){ var w = walls[k], f = { 'z+':[0,1], 'z-':[0,-1], 'x+':[1,0], 'x-':[-1,0] }[w.a1face];
        if(at.some(function(q){ return Math.hypot(q[0] - w.spawn.x, q[1] - w.spawn.y, q[2] - w.spawn.z) < sp; })) continue;
        if(T.charge('tnt', B.indexOf(w), f[0], f[1], 0)){ put++; at.push([w.spawn.x, w.spawn.y, w.spawn.z]); } }
      return { tnt: put, waves: (function(){ if(!T.fire()) return []; var x = T.run(14); return [r1(x.pct*100)]; })() };`);
    // L.u42.alt = { name: { pick: 'inner1' | 'inner' | 'outer' | 'diag', max: % } }: charges straight on the legs of every L.u42.legs part (turned frames,
    // whose legs are no face's extreme member), each on the leg's outward side (away from its part's leg centre), one BLAST; fail if >= max
    if(L_alt(info)) for(const [nm, a] of Object.entries(info.alt)){
      const pct = await run(p, s, `var L = T.level(), B = I.blocks(), pick = ${JSON.stringify(a.pick)}, put = 0;
        L.u42.legs.forEach(function(bid){ var lg = B.filter(function(b){ return b.bid === bid && !b.anchor && b.floor === 0 && b.key === 'wpost'; }); if(!lg.length) return;
          var cx = 0, cz = 0; lg.forEach(function(b){ cx += b.spawn.x; cz += b.spawn.z; }); cx /= lg.length; cz /= lg.length;
          var inn = lg.filter(function(b){ return b.u42in; }), out = lg.filter(function(b){ return !b.u42in; }), use;
          if(pick === 'inner1') use = inn.slice(0, 1); else if(pick === 'inner') use = inn; else if(pick === 'outer') use = out;
          else { var a = inn[0]; use = [a, out.slice().sort(function(p, q){ return Math.hypot(q.spawn.x - a.spawn.x, q.spawn.z - a.spawn.z) - Math.hypot(p.spawn.x - a.spawn.x, p.spawn.z - a.spawn.z); })[0]]; }
          use.forEach(function(b){ var dx = b.spawn.x - cx, dz = b.spawn.z - cz, X = Math.abs(dx) >= Math.abs(dz);
            if(T.charge('tnt', B.indexOf(b), X ? Math.sign(dx) : 0, X ? 0 : Math.sign(dz), 0)) put++; }); });
        if(!T.fire()) return [put, -1]; var x = T.run(14), dn = {}; L.parts.forEach(function(q){ dn[q.id] = downOf(q.id); }); return [put, r1(x.pct*100), dn];`);
      out['alt_' + nm] = pct;
      if(!(pct[1] >= 0 && pct[1] < a.max)) fails.push('alt ' + nm + ': ' + pct[1] + ' % (' + pct[0] + ' TNT) not < ' + a.max);
    }
    if(info.altOnly){ /* the level's wrong lessons are the alt tests */ }
    // U-83 (19/12): an open ground storey (decor walls, g7u.js openSkin: L11-L13) has no wall member to put the stock on; its wrong lessons
    // are measured with probe.js (notes-claude), not here
    else if(!out.wrong.tnt) out.warn = 'wrong lesson: no wall member on the lesson building (open ground storey; info only)';
    else if(info.phe) out.warn = 'wrong lesson ' + out.wrong.waves[0] + ' % (info only: L.u42.phe)';
    else if(!(out.wrong.waves[0] < 80)) fails.push('wrong lesson: ' + out.wrong.waves[0] + ' % >= 80 (RULES §9 gate 5)');
    else if(!info.altOnly && !(out.wrong.waves[0] < 50)) out.warn = 'wrong lesson ' + out.wrong.waves[0] + ' % >= 50 (spec §8 target)';
    // occlusion on the real boxes (occ45.py: both camera signs, perspective D 60/90/130 + orthographic)
    if(info.legs.length){
      const py = `import sys, json; sys.path.insert(0, ${JSON.stringify(OCC)}); import occ45
d = json.load(sys.stdin); S = [occ45.box(q[1], q[2], q[3], q[4], q[5], q[6], q[0]) for q in d['solids']]
res = occ45.check(d['name'], S, [tuple(l) for l in d['legs']], quiet=True)
print(json.dumps([[sx, v, n, [b[0] + '<' + ','.join(b[3]) for b in bad]] for sx, v, n, bad in res]))`;
      const r = JSON.parse(cp.execFileSync('python3', ['-c', py], { input: JSON.stringify({ name: info.name, solids: info.solids, legs: info.legs }) }).toString());
      out.occ45 = r.map(([sx, v, n, b]) => (sx > 0 ? 'web' : 'unity-old') + ' ' + v + '/' + n + (b.length ? ' blocked ' + b.join(' ') : ''));
      if(r[0][1] !== r[0][2]) (info.phe || info.occInfo ? (out.warnOcc = 'occ45 (info only: ' + (info.occInfo || 'L.u42.phe') + '): ' + out.occ45[0]) : fails.push('occ45 (web sign, U-12a): ' + out.occ45[0]));
    }
    out.fails = fails; if(fails.length) bad++;
    console.log(JSON.stringify(out));
    await p.close();
  }
  await browser.close();
  process.exit(bad ? 1 : 0);
})().catch(e => { console.error(e); process.exit(1); });
