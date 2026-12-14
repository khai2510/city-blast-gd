// AG02 bot (Level D, 14/12): P7.ringT(idx, budget, mode).
// mode 'pair' (right): each blast, the LOWEST ring that still stands gets 2 TNT on two piers in neighbouring sectors (reachable);
//   when no ring is left, the gate towers (2 neighbouring posts each), then clean-up (6 a blast on what is still up).
// mode 'spread' (wrong): each blast, up to 6 single TNT on piers of DIFFERENT, non-neighbouring sectors (never a pair), all rings.
(function(){
  const T = () => __blast.test, L7 = () => __blast.lv7;
  window.P7 = window.P7 || {};
  window.P7.ringT = function(idx, budget, mode){
    T().load(idx, 1); T().run(3);
    let used = 0, r = { pct: 0 }; const waves = [];
    const fire = tag => { T().fire(); r = T().run(30); waves.push(tag + Math.round(r.pct * 100)); };
    const B = () => T().blocks();
    const up = () => { const bl = B(); return (window.__ag02 ? window.__ag02.piers : []).filter(p => { const b = bl[p.i]; return b && !b.dead && b.y > 0.3; }); };
    for(let w = 0; w < 12 && used < budget && r.phase !== 'done'; w++){
      const pk = window.P7.reach4(), U = up(); if(!U.length) break;
      let pick = [];
      if(mode === 'pair'){
        const tt = Math.min(...U.map(p => p.t)), R = U.filter(p => p.t === tt && pk.has(p.i));
        outer: for(const a of R) for(const b of R){ if(a === b) continue; const d = (a.k - b.k + 8) % 8; if(d === 1 || d === 7){ pick = [a, b]; break outer; } }
        if(!pick.length && R.length >= 2) pick = R.slice(0, 2);
      } else {
        const R = U.filter(p => pk.has(p.i)), seen = new Set();
        for(const p of R){ if(pick.length >= 6) break; const key = p.t + ':' + p.k; if([...seen].some(s => { const [t2, k2] = s.split(':').map(Number); return t2 === p.t && ((k2 - p.k + 8) % 8 <= 1 || (p.k - k2 + 8) % 8 <= 1); })) continue; seen.add(key); pick.push(p); }
      }
      if(!pick.length){ waves.push('nopick'); break; }
      pick.forEach(p => { if(used < budget){ T().charge('tnt', p.i, Math.sign(p.x) || 1, Math.sign(p.z) || 0, 0); used++; } });
      fire((mode === 'pair' ? 'r' : 's') + ':');
    }
    if(mode === 'pair' && r.phase !== 'done' && used < budget){   // gate towers: two posts side by side on the outer face
      const pk3 = window.P7.reach4(), I3 = L7().info(); let n3 = 0;
      ['L', 'R'].forEach(g => { const po = I3.filter(b => b.bid === g && b.key === 'rc' && b.f === 0 && b.st && pk3.has(b.i)); if(po.length < 2) return;
        po.sort((a, b) => (b.sz - a.sz)).slice(0, 2).forEach(b => { if(used < budget){ T().charge('tnt', b.i, 0, 1, 0); used++; n3++; } }); });
      if(n3) fire('g');
    }
    for(let w = 0; w < 8 && used < budget && r.phase !== 'done'; w++){
      const pk2 = window.P7.reach4(), I = B().map((b, i) => Object.assign({ i }, b));
      const left = I.filter(b => !b.dead && !b.anchor && b.key !== 'base' && pk2.has(b.i) && b.y > 1.2).sort((a, b) => b.y - a.y);
      if(!left.length) break; const pick = [];
      for(const b of left){ if(pick.length >= Math.min(6, budget - used)) break; if(pick.some(u => Math.hypot(u.x - b.x, u.y - b.y, u.z - b.z) < 2.5)) continue; pick.push(b); }
      pick.forEach(b => { T().charge('tnt', b.i, 0, 1, 0); used++; }); fire('c');
    }
    return { mode, pct: Math.round(r.pct * 100), used, waves: waves.join('>'), win: r.pct >= 0.85 };
  };
})();
