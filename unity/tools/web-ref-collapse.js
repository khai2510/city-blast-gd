#!/usr/bin/env node
/* U-30: web reference for the Unity port, L1-5 (or any slots).
 * Plays each slot headless with the web game's own test API, places the level's plan (T.solve), and records the same
 * numbers the Unity side measures (unity/.loop/notes-claude.md "U-30 Unity side"):
 *   pre  : 1 s of stepping before BLAST (plan placed): max drift of any member from its pose at plan, max speed, bonds lost
 *   +1 s / +3 s / wave end (game time from the first blast): bonds alive, members alive, fragments, pieces
 *          (bond-connected groups of members + loose fragments), largest piece (share of building mass, bodies, size),
 *          thin plates (single bodies with smallest/largest side < 0.2), score %
 * and screenshots at plan / +1 s / +3 s / end (same camera the player has).
 *
 *   NODE_PATH=<dir with playwright> BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/web-ref-collapse.js index.html [1,2,3,4,5] [outDir]
 * Output: <outDir>/web-L<n>-{plan,1s,3s,end}.png and <outDir>/web-ref.json (default outDir unity/mac-shots/u30).
 */
'use strict';
const path = require('path'), fs = require('fs');
const { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2] || ''), SLOTS = (process.argv[3] || '1,2,3,4,5').split(',').map(Number);
const OUTD = path.resolve(process.argv[4] || path.join(__dirname, '..', 'mac-shots', 'u30'));
const LIBS = process.env.BLAST_LIBS || '/tmp/cb-libs/lib';
if (!fs.existsSync(FILE)) { console.error('usage: web-ref-collapse.js <built game.html> [slots csv] [outDir]'); process.exit(2); }

// runs in the page: one snapshot of the building
function snap() {
  const T = window.__blast.test, B = window.__blastI.blocks(), Ls = window.__blastI.links(), st = window.__blast.state();
  const F = (window.__blastI.frags ? window.__blastI.frags() : null);
  const inB = b => !b.anchor && !b.keep && !b.prop;
  const idx = new Map(); B.forEach((b, i) => idx.set(b, i));
  const par = B.map((b, i) => i), find = i => { while (par[i] !== i) { par[i] = par[par[i]]; i = par[i]; } return i; };
  let alive = 0, total = Ls.length;
  Ls.forEach(l => { if (!l.alive) return; alive++; const a = idx.get(l.a), b = idx.get(l.b);
    if (a == null || b == null || !inB(l.a) || !inB(l.b) || l.a.dead || l.b.dead) return; const ra = find(a), rb = find(b); if (ra !== rb) par[ra] = rb; });
  const groups = new Map(); let massAll = 0, members = 0;
  B.forEach((b, i) => { if (!inB(b) || b.dead) return; members++; massAll += b.mass; const r = find(i);
    const g = groups.get(r) || { m: 0, n: 0, x0: 1e9, x1: -1e9, y0: 1e9, y1: -1e9, z0: 1e9, z1: -1e9, h: b.half }; g.m += b.mass; g.n++;
    const e = Math.max(b.half[0], b.half[1], b.half[2]);
    g.x0 = Math.min(g.x0, b.P.x - e); g.x1 = Math.max(g.x1, b.P.x + e); g.y0 = Math.min(g.y0, b.P.y - e); g.y1 = Math.max(g.y1, b.P.y + e);
    g.z0 = Math.min(g.z0, b.P.z - e); g.z1 = Math.max(g.z1, b.P.z + e); groups.set(r, g); });
  let frags = 0, fragMass = 0, plates = 0, singles = 0;
  const thin = h => Math.min(h[0], h[1], h[2]) / Math.max(h[0], h[1], h[2]) < 0.2;
  groups.forEach(g => { if (g.n === 1) { singles++; if (thin(g.h)) plates++; } });
  const fr = F || [];
  fr.forEach(f => { if (f.keep || (f.src && f.src.prop) || f.dead) return; frags++; fragMass += f.mass; massAll += f.mass; if (thin(f.half)) plates++; });
  let big = null; groups.forEach(g => { if (!big || g.m > big.m) big = g; });
  const r2 = v => Math.round(v * 100) / 100;
  return { t: +window.__blast.test.step(0).toFixed(2), bonds: alive, bondsTotal: total, members, frags, fragsKnown: !!F,
    pieces: groups.size + frags, singles, plates,
    big: big ? { share: r2(big.m / massAll), bodies: big.n, size: [r2(big.x1 - big.x0), r2(big.y1 - big.y0), r2(big.z1 - big.z0)] } : null,
    pct: Math.round(st.pct * 1000) / 10, phase: st.phase || null };
}

(async () => {
  fs.mkdirSync(OUTD, { recursive: true });
  const browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  const ctx = await browser.newContext({ viewport: { width: 393, height: 852 }, deviceScaleFactor: 1 });
  const p = await ctx.newPage();
  p.on('pageerror', e => console.log('pageerror: ' + e.message.slice(0, 200)));
  await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
  await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'three.min.js')), contentType: 'application/javascript' }));
  await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'rapier3d-compat-0.19.3/rapier.mjs')), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
  await p.goto('file://' + FILE + '?debug=1&x=1');
  await p.waitForFunction(() => window.__blast && window.__blast.test && window.__blastI, null, { timeout: 120000 });
  // the result card (and its dim backdrop) stays up after a wave ends, also over the next level: hide it so the shots show the scene
  const noCard = () => p.evaluate(`(function(){ ['rTitle', 'feelStamp'].forEach(function(id){ var e = document.getElementById(id);
    while (e && e.parentElement && e.parentElement !== document.body) e = e.parentElement;
    if (e && e !== document.body) e.style.setProperty('display', 'none', 'important'); }); })()`);
  const settle = async () => { await noCard(); await p.waitForTimeout(400); };   // a few real frames so animate() redraws the stepped pose
  const shot = async (s, tag) => p.screenshot({ path: path.join(OUTD, 'web-L' + s + '-' + tag + '.png') });
  const all = [];
  for (const s of SLOTS) {
    const r = { slot: s };
    r.name = await p.evaluate(`(function(){ window.__blast.test.play(${s - 1}, 1); return window.__blast.test.level().name; })()`);
    r.planned = await p.evaluate(`window.__blast.test.solve()`);
    r.plan = await p.evaluate(`(${snap.toString()})()`);
    // 1 s before BLAST with the plan placed: does anything sag or creep?
    r.pre = await p.evaluate(`(function(){ var B = window.__blastI.blocks(), P0 = B.map(function(b){ return b.P.clone(); }), L0 = window.__blastI.links().filter(function(l){ return l.alive; }).length;
      window.__blast.test.step(60); var d = 0, v = 0;
      B.forEach(function(b, i){ if (b.anchor || b.dead) return; d = Math.max(d, b.P.distanceTo(P0[i])); v = Math.max(v, b.V ? b.V.length() : 0); });
      return { drift: Math.round(d * 1e4) / 1e4, vmax: Math.round(v * 1e3) / 1e3, bondsLost: L0 - window.__blastI.links().filter(function(l){ return l.alive; }).length }; })()`);
    await settle(); await shot(s, 'plan');
    const b0 = await p.evaluate(`(window.__blast.test.blasts() || []).length`);
    await p.evaluate(`window.__blast.test.fire()`);
    // step to the first blast
    r.tBlast = await p.evaluate(`(function(){ var T = window.__blast.test; for (var k = 0; k < 600; k++) { T.step(1); if ((T.blasts() || []).length > ${b0}) break; } return +T.step(0).toFixed(3); })()`);
    for (const [tag, sec] of [['1s', 1], ['3s', 2]]) {
      await p.evaluate(`window.__blast.test.step(${Math.round(sec * 60)})`);
      r['t' + tag] = await p.evaluate(`(${snap.toString()})()`);
      await settle(); await shot(s, tag);
    }
    // run the game's own wave-end rules a step at a time; "end" = the last frame before the wave ends (the web cleans
    // up bonds/rubble once the phase turns plan/done), "after" = the state the wave end leaves
    r.waveEnd = await p.evaluate(`(function(){ var T = window.__blast.test, snapF = ${snap.toString()}, last = snapF(), x;
      for (var k = 0; k < 720; k++) { x = T.run(1 / 60); if (x.phase === 'plan' || x.phase === 'done') break; last = snapF(); }
      window.__u30last = last; return { phase: x.phase, wave: x.wave, pct: Math.round(x.pct * 1000) / 10 }; })()`);
    r.end = await p.evaluate(`window.__u30last`);
    r.end.tFromBlast = Math.round((r.end.t - r.tBlast) * 100) / 100;
    r.after = await p.evaluate(`(${snap.toString()})()`);
    await settle(); await shot(s, 'end');
    all.push(r);
    const f = x => x ? `bonds ${x.bonds}/${x.bondsTotal} members ${x.members} frags ${x.frags} pieces ${x.pieces} plates ${x.plates} big ${x.big ? x.big.share + ' (' + x.big.bodies + ' b, ' + x.big.size.join('x') + ')' : '-'} ${x.pct}%` : '-';
    console.log(`L${s} "${r.name}" plan ${r.planned} TNT; pre drift ${r.pre.drift} m vmax ${r.pre.vmax} lost ${r.pre.bondsLost}; blast at ${r.tBlast}`);
    console.log('   +1s ' + f(r.t1s)); console.log('   +3s ' + f(r.t3s)); console.log(`   end (+${r.end.tFromBlast}s, ${r.waveEnd.phase} w${r.waveEnd.wave} ${r.waveEnd.pct}%) ` + f(r.end));
    console.log('   after ' + f(r.after));
  }
  fs.writeFileSync(path.join(OUTD, 'web-ref.json'), JSON.stringify(all, null, 1));
  await browser.close();
})().catch(e => { console.error(e); process.exit(1); });
