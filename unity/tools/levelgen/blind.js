#!/usr/bin/env node
/* U-127b: BotBench's three blind testers (moi / thuong / gioi, U-97) on the web build, to compare layouts of one level in PREP (no Unity).
 *   NODE_PATH=<playwright> BLAST_LIBS=<dir> node unity/tools/levelgen/blind.js /tmp/game-u.html 14 10 [moi,thuong,gioi]
 * They tap only member centres a camera corner really sees (ray cast on the live boxes, pitch 0.36, fov 34, D from env D, default 100 m),
 * as BotBench.Members does. Opening corner = web (+x, +z). moi keeps the opening view; from slot ROT (BotBench.rotFrom 16) on it turns to the view
 * with the most feet once wave 1 stayed under 60 %, or when nothing is left to tap (Lead 01/01 23:15: before, it never turned). ROT=999 = never. Web physics: a comparison between
 * layouts, NOT the Unity numbers; TESTER.md decides. Log "<placed>v<view>=<%>", views 0 = opening, 1 / 3 = quarter turns, 2 = 180 deg. */
'use strict';
const path = require('path'), fs = require('fs'), { chromium } = require('playwright');
const FILE = path.resolve(process.argv[2]), SLOTS = (process.argv[3] || '14').split(',').map(Number), N = +(process.argv[4] || 10), PROF = (process.argv[5] || 'moi,thuong,gioi').split(',');
const LIBS = process.env.BLAST_LIBS || '/tmp/cb-libs/lib', D = +(process.env.D || 100);
const BOT = function(slot, prof, seed, D, NOISE, ROT){ ROT = ROT || 16;
  const T = window.__blast.test, I = window.__blastI; T.play(slot - 1, 1); const L = T.level(), B = I.blocks(), stock0 = (L.charges && L.charges.tnt) || 20;
  T.step(30);
  let rs = (7919*slot + 104729*seed + { moi:3, thuong:4, gioi:5 }[prof]) % 2147483647; const rnd = () => { rs = (rs*16807) % 2147483647; return rs/2147483647; }; rnd(); rnd(); rnd();
  const P = 0.36, F = 426/Math.tan(17*Math.PI/180), V = [[1, 1], [-1, 1], [-1, -1], [1, -1]];
  const topY = Math.max(...B.filter(b => !b.anchor && !b.prop).map(b => b.spawn.y + b.half[1])), fy = topY*0.44, pd = L.pad || {}, cx = pd.dx || 0, cz = pd.dz || 0;
  const live = b => !b.anchor && !b.dead && b.rb, tgt = b => live(b) && !b.keep && !b.prop && b.bid, hard = b => /^(rc|rcs|hrc|core|steel|sdeck|tdeck|truss|hard7.*|drum7)$/.test(b.key) || b.hard7;
  const stands = b => b.spawn.y - b.P.y < 1.5 && 2*Math.acos(Math.min(1, Math.abs(b.Q.w))) < 0.44, vol = b => b.half[0]*b.half[1]*b.half[2];
  const rot = (q, v, inv) => { const s = inv ? -1 : 1, x = q.x*s, y = q.y*s, z = q.z*s, w = q.w, tx = 2*(y*v[2] - z*v[1]), ty = 2*(z*v[0] - x*v[2]), tz = 2*(x*v[1] - y*v[0]); return [v[0] + w*tx + y*tz - z*ty, v[1] + w*ty + z*tx - x*tz, v[2] + w*tz + x*ty - y*tx]; };
  function members(v){ const s = V[v], c = Math.cos(P)*D/Math.SQRT2, e = [cx + s[0]*c, fy + Math.sin(P)*D, cz + s[1]*c], list = B.filter(live), out = [];
    const f = [-s[0]*Math.cos(P)/Math.SQRT2, -Math.sin(P), -s[1]*Math.cos(P)/Math.SQRT2], r = [s[1]/Math.SQRT2, 0, -s[0]/Math.SQRT2], u = [r[1]*f[2] - r[2]*f[1], r[2]*f[0] - r[0]*f[2], r[0]*f[1] - r[1]*f[0]];
    const obs = list.map(b => { const o = rot(b.Q, [e[0] - b.P.x, e[1] - b.P.y, e[2] - b.P.z], true); return { b, o }; });
    const dot = (a, b) => a[0]*b[0] + a[1]*b[1] + a[2]*b[2];
    list.forEach(m => { const d = [m.P.x - e[0], m.P.y - e[1], m.P.z - e[2]]; let bt = 1e9, bb = null, ax = 0, sg = 1;
      for(const { b, o } of obs){ const l = rot(b.Q, d, true); let t0 = 0, t1 = 1e9, a0 = 0;
        for(let a = 0; a < 3; a++){ const q = l[a] || 1e-9; let p1 = (-b.half[a] - o[a])/q, p2 = (b.half[a] - o[a])/q; if(p1 > p2){ const t = p1; p1 = p2; p2 = t; } if(p1 > t0){ t0 = p1; a0 = a; } t1 = Math.min(t1, p2); }
        if(t0 <= t1 && t0 < bt){ bt = t0; bb = b; ax = a0; sg = l[a0] > 0 ? -1 : 1; } }
      if(bb !== m) return; const z = dot(d, f), hit = [e[0] + d[0]*bt, e[1] + d[1]*bt, e[2] + d[2]*bt], nl = [0, 0, 0]; nl[ax] = sg; let n = rot(m.Q, nl, false);
      if(Math.hypot(n[0], n[2]) < 0.3) n = [s[0], 0, 0];
      out.push({ m, v, sx: F*dot(d, r)/z, sy: F*dot(d, u)/z, hit, n, ay: m.spawn.y }); });
    return out; }
  const spaced = (l, m) => !l.some(q => Math.hypot(q.sx - m.sx, q.sy - m.sy) < 45 || Math.hypot(q.m.P.x - m.m.P.x, q.m.P.y - m.m.P.y, q.m.P.z - m.m.P.z) < 1.2);
  function even(c0, n, out, ph){ if(n <= 0) return; const c = c0.filter(m => !out.includes(m)).sort((a, b) => a.sx - b.sx); if(!c.length) return; const goal = out.length + n, st = c.length/n;
    for(let k = 0; k < n; k++){ const m = c[Math.min(c.length - 1, Math.floor((k + ph)*st))]; if(out.length < goal && !out.includes(m) && spaced(out, m)) out.push(m); }
    for(const m of c){ if(out.length >= goal) break; if(!out.includes(m) && spaced(out, m)) out.push(m); } }
  const stack = (h, q) => { const w = []; while(h.length && w.length < q) for(const m of h){ if(w.length >= q) break; w.push(m); } return w; };
  const biggest = st => { const g = {}; st.forEach(m => { g[m.m.bid] = (g[m.m.bid] || 0) + vol(m.m); }); return Object.keys(g).sort((a, b) => g[b] - g[a])[0]; };
  const ground = v => { const st = members(v).filter(m => tgt(m.m) && stands(m.m)); if(!st.length) return 0; const y = Math.min(...st.map(m => m.ay)); return st.filter(m => m.ay < y + 0.8).length; };
  const best = cur => { let b = cur, s = ground(cur); [1, 2, 3].map(k => (cur + k) % 4).forEach(v => { const q = ground(v); if(q > s){ s = q; b = v; } }); return b; };
  const tried = new Set(), log = []; let left = stock0, view = 0, pct = 0, seenV = -1, look = false, w1 = -1;
  for(let wi = 0; wi < 30 && left > 0; wi++){
    let cand = null; if(prof === 'thuong') view = best(view); if(prof === 'moi' && (look || (wi >= 1 && w1 < 0.6 && slot >= ROT))){ look = true; view = best(view); }
    if(prof === 'gioi'){ const sa = B.filter(b => tgt(b) && stands(b)), h = {}; sa.forEach(b => { h[b.bid] = Math.max(h[b.bid] || 0, b.P.y + b.half[1]); }); const tall = Object.keys(h).sort((a, b) => h[b] - h[a])[0], bl = sa.filter(b => b.bid === tall), yb = Math.min(...bl.map(b => b.spawn.y - b.half[1]));
      cand = bl.filter(b => b.spawn.y - b.half[1] < yb + 3.2).sort((a, b) => (tried.has(a) - tried.has(b)) || (!!hard(b) - !!hard(a)) || (Math.round((a.spawn.y - a.half[1])*2) - Math.round((b.spawn.y - b.half[1])*2)) || (vol(b) - vol(a)));
      let bs = -1, bv = view; [0, 1, 2, 3].map(k => (view + k) % 4).forEach(v => { const pk = new Set(members(v).map(m => m.m)); let sc = 0; cand.slice(0, 8).forEach((b, k) => { if(pk.has(b)) sc += 8 - k; }); if(sc > bs){ bs = sc; bv = v; } }); view = bv; if(wi === 0) seenV = bs; }
    const M = members(view).filter(m => tgt(m.m)), st = M.filter(m => stands(m.m)), y0 = st.length ? Math.min(...st.map(m => m.ay)) : 0, feet = st.filter(m => m.ay < y0 + 0.8), low = st.filter(m => m.ay < y0 + 3.5); let want = [];
    if(!st.length){ M.map(m => [m, M.filter(o => Math.hypot(o.m.P.x - m.m.P.x, o.m.P.z - m.m.P.z) < 3).length]).sort((a, b) => b[1] - a[1]).forEach(([m]) => { if(want.length < (prof === 'moi' ? left : Math.min(left, 4)) && !want.some(u => Math.hypot(u.m.P.x - m.m.P.x, u.m.P.z - m.m.P.z) < 3)) want.push(m); }); }
    else if(prof === 'moi'){ if(wi === 0){ const n = Math.min(left, Math.max(1, Math.ceil(stock0*0.6*(0.85 + 0.3*rnd())))), big = biggest(st), bg = st.filter(m => m.m.bid === big), yb = Math.min(...bg.map(m => m.ay)); even(bg.filter(m => m.ay < yb + 0.8), n, want, rnd()); even(feet, n - want.length, want, 0.5); even(low, n - want.length, want, 0.5); }
      else { even(feet, left, want, rnd()); even(low, left - want.length, want, 0.5); } }
    else if(prof === 'thuong'){ const q = Math.min(left, Math.max(3, Math.ceil(stock0*0.4))), per = rnd() < 0.5 ? 3 : 4, nf = Math.max(1, Math.floor((q + per - 1)/per)), big = biggest(st), h = []; even(feet.filter(m => m.m.bid === big), nf, h, rnd()); even(feet, nf - h.length, h, 0.5); even(low, nf - h.length, h, 0.5); want = stack(h, q); }
    else { const q = left <= 3 ? left : Math.min(left - 3, Math.max(4, Math.ceil(stock0*0.4))), nh = Math.max(1, Math.floor((q + 3)/4)), h = []; for(const b of cand){ if(h.length >= nh) break; const m = st.find(o => o.m === b); if(m && spaced(h, m)) h.push(m); } if(h.length < nh) even(feet, nh - h.length, h, 0.5); h.forEach(m => tried.add(m.m)); want = stack(h, q); }
    // U-301: NOISE=1 (lv.sh) = human aim: each chosen point slips to another visible standing member within 130 px (moi 35 %, thuong 22 %, gioi 12 %),
    // and one wave in three places 1-2 TNT fewer. Without it the runs of one tester are near copies and a win rate means nothing.
    if(NOISE && want.length){ const pr = { moi:.35, thuong:.22, gioi:.12 }[prof], mp = new Map(); want.forEach(m => { if(mp.has(m)) return; let r = m;
        if(rnd() < pr){ const nb = (st.length ? st : M).filter(o => o !== m && Math.hypot(o.sx - m.sx, o.sy - m.sy) < 130); if(nb.length) r = nb[Math.floor(rnd()*nb.length)]; } mp.set(m, r); });
      want = want.map(m => mp.get(m)); if(left > want.length && want.length > 5 && rnd() < 0.34) want = want.slice(0, want.length - 1 - Math.floor(rnd()*2)); }
    if(!want.length && prof === 'moi' && !look && slot >= ROT){ look = true; continue; }
    if(!want.length) break; let put = 0;
    want.forEach(m => { const b = m.m, dy = Math.max(-1, Math.min(1, (m.hit[1] - b.P.y)/b.half[1])); if(put < left && T.charge('tnt', B.indexOf(b), m.n[0], m.n[2], dy)) put++; });
    if(!put) break; left -= put; T.setStock({ tnt: left }); if(!T.fire()) break; let x = T.run(16); for(let w = 0; w < 4 && (x.phase === 'boom' || x.phase === 'settle'); w++) x = T.run(8); pct = x.pct; if(w1 < 0) w1 = pct; log.push(put + 'v' + view + '=' + Math.round(100*pct)); if(pct >= 0.85 || x.phase === 'done') break; }
  return { win: pct >= 0.85, pct: Math.round(1000*pct)/10, used: stock0 - left, waves: log.length, seen: seenV, log: log.join(' ') };
};
(async () => { const br = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader'] });
  for(const s of SLOTS){ const p = await (await br.newContext({ viewport: { width: 393, height: 852 } })).newPage(); p.on('pageerror', e => console.log('pageerror ' + e.message.slice(0, 200)));
    await p.route(/fonts\.(googleapis|gstatic)\.com/, r => r.fulfill({ status: 200, body: '', contentType: 'text/css' }));
    await p.route(/cdnjs\.cloudflare\.com/, r => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'three.min.js')), contentType: 'application/javascript' }));
    await p.route(/rapier\.mjs/, r => r.fulfill({ body: fs.readFileSync(path.join(LIBS, 'rapier3d-compat-0.19.3/rapier.mjs')), contentType: 'application/javascript', headers: { 'Access-Control-Allow-Origin': '*' } }));
    await p.goto('file://' + FILE + '?debug=1&x=1'); await p.waitForFunction(() => window.__blast && window.__blast.test && window.__blastI, null, { timeout: 120000 });
    for(const f of PROF){ const R = []; for(let k = 1; k <= N; k++) R.push(await p.evaluate('(' + BOT.toString() + ')(' + [s, JSON.stringify(f), k, D, +(process.env.NOISE || 0), +(process.env.ROT || 16)].join(',') + ')'));
      console.log('L' + s + ' ' + f + ' win ' + R.filter(r => r.win).length + '/' + N + ' (wave 1: ' + R.filter(r => r.win && r.waves === 1).length + ') avg ' + (R.reduce((a, r) => a + r.pct, 0)/N).toFixed(1) + ' tnt ' + (R.reduce((a, r) => a + r.used, 0)/N).toFixed(1) + (f === 'gioi' ? ' target score wave 1: ' + R[0].seen : '') + '\n   ' + R.map(r => r.log).join('\n   ')); }
    await p.close(); }
  await br.close(); })().catch(e => { console.error(e); process.exit(1); });
