// 3 bot testers (Level WS 04/12): casual / medium / expert. Screen taps only (like pipeline7 tester.js P7.fair), the level's own TNT.
//   casual = the human tester's habit: lowest parts it can see, spread left to right, ~60% of the TNT first, the rest next wave.
//   medium = P7.fair (3 per part per wave, the lowest storey, then the heap).
//   spread = the skilled spread player (Lead 10/12): every TNT in one wave, even per building, lowest storeys; keeps off blue.
//   expert = reads the building: hard / dark members first (2 each), the lowest storeys of the main building, ~45% per wave,
//            and changes plan after a fail (attempt 2: all on the foot in one wave; 3: fair; 4: hard-first small waves; 5: spread).
(function(){
  const T = () => __blast.test, INF = () => __blast.lv7.info(), LV = () => __blast.lv7.L();
  const HARD = new Set(['rc','rcs','hrc','core','steel','sdeck','tdeck','truss','hard7','hard7s','hard7v','hard7e','hard7i','hard7t','hard7p','drum7']);
  const isHard = b => HARD.has(b.key) || b.ar >= 0.5;
  const tgt = b => !b.an && !b.kp && b.key !== 'plinth7' && !b.rack;
  const sleep = ms => new Promise(r => setTimeout(r, ms));
  let rs = 1; const rnd = () => { rs = (rs * 16807) % 2147483647; return rs / 2147483647; };
  // GD-46 (10/12): optional finger error for the tap bots: window.__JIT = N px (gaussian-ish, |offset| <= N), off by default
  const JIT = () => { const n = +(window.__JIT || 0); if(!n) return 0; return ((rnd() + rnd() + rnd()) / 3 * 2 - 1) * n; };
  const TAP = (x, y) => { x += JIT(); y += JIT(); const cv = document.querySelector('canvas');
    for(const t of ['pointerdown','pointerup']) cv.dispatchEvent(new PointerEvent(t, { clientX:x, clientY:y, bubbles:true, pointerId:1, isPrimary:true, pointerType:'touch' }));
    cv.dispatchEvent(new MouseEvent('click', { clientX:x, clientY:y, bubbles:true })); };
  const spaced = (list, m) => !list.some(u => Math.hypot(u.sx - m.sx, u.sy - m.sy) < 45 || Math.hypot(u.x - m.x, u.y - m.y, u.z - m.z) < 1.2);
  function evenPick(c, n, out, ph){ ph = ph == null ? 0.5 : ph; c = c.slice().sort((a, b) => a.sx - b.sx); if(!c.length || n <= 0) return out;
    for(let k = 0; k < c.length && out.length < n + 0; k++){} const step = c.length / n;
    for(let k = 0; k < n; k++){ const m = c[Math.min(c.length - 1, Math.floor((k + ph) * step))]; if(spaced(out, m)) out.push(m); }
    for(const m of c){ if(out.length >= n) break; if(spaced(out, m)) out.push(m); } return out; }
  function choose(prof, plan, w, left, B, stand, heap, inf){
    const want = [];
    if(!stand.length){ heap.forEach(m => { m.d = heap.filter(o => Math.hypot(o.x - m.x, o.z - m.z) < 3).length; m.hd = isHard(inf[m.i]) ? 1 : 0; });
      heap.sort((a, b) => (b.hd - a.hd) || (b.d - a.d)); const n = prof === 'casual' ? left : Math.min(left, 4);
      for(const m of heap){ if(want.length >= n) break; if(want.some(u => Math.hypot(u.x - m.x, u.z - m.z) < 3)) continue; want.push(m); } return want; }
    const y0 = Math.min(...stand.map(m => m.anchorY));
    if(prof === 'casual'){
      const n = w === 0 ? Math.max(1, Math.ceil(B * 0.6 * (0.85 + 0.3 * rnd()))) : left;
      let c = stand.filter(m => m.anchorY < y0 + 0.8); evenPick(c, Math.min(n, left), want, rnd());
      if(want.length < Math.min(n, left)){ c = stand.filter(m => m.anchorY < y0 + 3.5 && !want.includes(m)); evenPick(c, Math.min(n, left) - want.length, want); }
      return want.slice(0, Math.min(n, left));
    }
    if(prof === 'spread'){   // Lead 10/12: the skilled "spread" player: ALL the TNT in one wave, split evenly over every standing
      // building (remainder to the main one), each building's share on its lowest storey (legs / piers first), spaced left to right
      if(w > 0 && !heap.length && !stand.length) return [];
      if(w > 0){ const o = []; evenPick(stand.length ? stand : heap, left, o); return o.slice(0, left); }   // only if a TNT could not be placed in wave 1
      const by = {}; stand.forEach(m => { const k = inf[m.i].bid; (by[k] = by[k] || []).push(m); });
      const ks = Object.keys(by).sort((a, b) => (b === 'A') - (a === 'A') || by[b].length - by[a].length);
      const q = {}; ks.forEach(k => q[k] = Math.floor(left / ks.length)); for(let r = left - ks.length * Math.floor(left / ks.length), j = 0; r > 0; r--, j++) q[ks[j % ks.length]]++;
      for(const k of ks){ const c = by[k], yb = Math.min(...c.map(m => m.anchorY)), out = [];
        evenPick(c.filter(m => m.anchorY < yb + 0.8), q[k], out); if(out.length < q[k]) evenPick(c.filter(m => m.anchorY < yb + 3.5 && !out.includes(m)), q[k] - out.length, out);
        if(out.length < q[k]) evenPick(c.filter(m => !out.includes(m)), q[k] - out.length, out);
        want.push(...out.slice(0, q[k])); }
      // top up so EVERY TNT goes in this one blast: looser spacing (20 px / 0.6 m), lowest first, any building
      const loose = (list, m) => !list.some(u => u === m || Math.hypot(u.sx - m.sx, u.sy - m.sy) < 20 || Math.hypot(u.x - m.x, u.y - m.y, u.z - m.z) < 0.6);
      for(const m of stand.slice().sort((a, b) => a.anchorY - b.anchorY)){ if(want.length >= left) break; if(loose(want, m)) want.push(m); }
      return want.slice(0, left);
    }
    // expert
    const A = stand.filter(m => inf[m.i].bid === 'A'), main = A.length ? A : stand, yA = Math.min(...main.map(m => m.anchorY));
    const frac = plan === 2 ? 1 : plan === 4 ? 0.3 : plan === 5 ? 0.5 : 0.45;
    const n = Math.min(left, Math.max(2, Math.ceil(B * frac)));
    if(plan === 5){ evenPick(stand.filter(m => m.anchorY < y0 + 1.5), n, want); return want; }
    const hard = main.filter(m => isHard(inf[m.i]) && m.anchorY < yA + 3.2).sort((a, b) => a.anchorY - b.anchorY);
    for(const m of hard){ if(want.length >= n) break; if(!spaced(want, m)) continue; want.push(m); }
    const foot = main.filter(m => m.anchorY < yA + 0.8 && !want.includes(m) && !/wall|cpan|wwall|glass/.test(inf[m.i].key));
    evenPick(foot, n - want.length, want);
    if(want.length < n){ const rest = stand.filter(m => !want.includes(m) && m.anchorY < y0 + 3); evenPick(rest, n - want.length, want); }
    return want.slice(0, n);
  }
  async function play(idx, prof, att, seed){
    seed = seed || att; rs = 7919 * (idx + 1) + 104729 * seed + (prof === 'casual' ? 1 : 2); for(let q = 0; q < 3; q++) rnd();
    const L = LV()[idx], B = (L.charges && L.charges.tnt) || 5;
    if(prof === 'medium'){ const f = await P7.fair(idx, B, seed); return { win: f.win, pct: f.pct, used: f.used, B, waves: f.waves, log: f.log, res: f.res }; }
    const plan = prof === 'expert' ? att : 0;
    if(prof === 'expert' && plan === 3){ const f = await P7.fair(idx, B, att); return { win: f.win, pct: f.pct, used: f.used, B, waves: f.waves, log: 'fair ' + f.log, res: f.res }; }
    T().play(idx, seed); T().run(6); __blast.lv7.syncDraw();
    const waves = []; let stuck = 0, w = 0;
    for(let q = 0; q < 30; q++){
      const st = __blast.state(); if(st.phase !== 'plan' || st.left <= 0) break;
      __blast.lv7.syncDraw();
      const inf = INF(), M = __blast.members().filter(m => !m.keep && inf[m.i] && !inf[m.i].an && m.pickable);
      const KP = __blast.members().filter(m => m.keep), near = m => KP.some(k => Math.hypot(k.x - m.x, k.z - m.z) < 2.8);
      const careful = prof === 'expert' || prof === 'spread' || att >= 2;   // the casual player learns the blue building after one hit
      let stand = M.filter(m => inf[m.i].st && inf[m.i].bid && tgt(inf[m.i]));
      if(careful && KP.length){ const f = stand.filter(m => !near(m)); if(f.length) stand = f;
        // and knock the far side out first, so the building falls away from the blue one
        const dk = m => Math.min(...KP.map(k => Math.hypot(k.x - m.x, k.z - m.z))); stand.forEach(m => m.dk = dk(m));
        const ds = stand.map(m => m.dk).sort((a, b) => a - b), med = ds[Math.floor(ds.length / 2)];
        if(w === 0 && prof !== 'spread'){ const far = stand.filter(m => m.dk >= med); if(far.length) stand = far; } }
      const heap = M.filter(m => !inf[m.i].st && !inf[m.i].dead && tgt(inf[m.i]));
      const want = choose(prof, plan, w, st.left, B, stand, heap, inf);
      if(!want.length) break;
      const p0 = st.placed;
      for(const m of want){ const q0 = __blast.state().placed; if(__blast.state().left <= 0) break; TAP(m.sx, m.sy);
        if(__blast.state().placed === q0){ TAP(20, 160); TAP(m.sx, m.sy); } }
      const placed = __blast.state().placed - p0;
      if(!placed){ if(++stuck > 2) break; continue; }
      if(__blast.state().phase === 'plan') T().fire(); else { for(let k = 0; k < 10 && __blast.state().phase === 'count'; k++) await sleep(300); }
      const r = T().run(25); waves.push(placed + '=' + Math.round(r.pct * 100)); w++;
      if(r.phase === 'done') break;
    }
    const s = __blast.state(), win = !!(s.result && s.result.ok);
    return { win, pct: Math.round(s.pct * 100), used: B - s.left, B, waves: waves.length, log: waves.join(' '), keep: +(s.collateral || 0).toFixed(3), res: s.result ? (s.result.ok ? 'WIN' : 'LOSE ' + s.result.code) : s.phase };
  }
  window.P3 = { play };
})();
