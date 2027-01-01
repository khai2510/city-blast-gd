// K97-gates.js (U-301, L97): g7uGate97 = a slab building with a tall gate through its middle bay: thick concrete ground piers (4 per long side,
// walled bays left and right of the gate), concrete storeys, the top P.steel storeys steel and glass. Long side along x, thin along z.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K97: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
    kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  V5_PARTS.g7uGate97 = function(P){
    var n0 = blocks.length, C = { wall:P.c || 0xC08F86, wallD:P.cD || 0x9C6C66, trim:0xF6EADB, stone:0x7A6A68, stoneD:0x574B4B, steel:0x6B4A45, glass:0x46555C, glassL:0x93A7AC, lit:0xFFE0A0, gate:0x8E3B33 };
    var hx = P.hx || 9.0, hz = P.hz || 2.7, gh = P.gh || 7.0, hs = P.hs || 6.0, ns = P.ns || 9, st0 = P.steel || 0, gx = P.gx || 3.2, pw = P.pw || 1.5, dk = 0.55, y = 0, f, k, seed = P.seed || 0;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.2, 0.5, 2*hz + 1.4, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.09, 0, 2*hx + 1.2, 0.18, 2*hz + 1.4); kd(base, "box", C.trim, 0, 0.2, 0, 2*gx - 1.4, 0.06, 2*hz + 1.5);
    for(f = 0; f <= ns; f++){ var S = f > ns - st0, Z = f > 0 && f <= (P.rus || 0), h = f ? hs : gh, hh = h - dk, w0 = f ? (S ? 0.8 : Z ? 1.4 : 1.1) : pw, xs = [-hx + w0/2, -gx, gx, hx - w0/2];
      var s = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:4, nz:2, xs:xs, pw:w0, mw:f ? (S ? 0.7 : Z ? 1.3 : 1.0) : pw, fl:f, MT:api.mat(S ? "steel" : !f && P.gm || "concrete"), deck:S ? "mdS" : "mdC", skin:f ? (S ? "glass" : "wall") : { "x+":"wall", "x-":"wall", def:"open" }, mat:"concrete", wall:"cpan", split:[3, 1], dk:dk });
      if(!f) ["z+", "z-"].forEach(function(F){ [-1, 1].forEach(function(q){ var a = gx + pw/2 + 0.02, b = hx - pw - 0.02, w = mem("cpan", q*(a + b)/2, (hh - 0.05)/2, (F === "z+" ? 1 : -1)*(hz - 0.15), b - a, hh - 0.05, 0.26, 0); w.a1face = F; s.walls.push(w); }); });      // walled bays beside the gate
      s.piers.forEach(function(p){ var sx = Math.sign(p.a1x), sz = Math.sign(p.a1z), e = f ? 0.14 : 0.26; if(Z) p.hpK = P.hk || 2.4; kd(p, "box", S ? C.steel : f && !Z ? C.wall : C.stone, p.spawn.x + (f ? sx*0.04 : 0), y + h/2 - (f ? 0 : dk/2), p.spawn.z + sz*0.06, 2*p.half[0] + e, f ? h : hh, 2*p.half[2] + e);
        if(!f){ kd(p, "box", C.stoneD, p.spawn.x, 0.5, p.spawn.z + sz*0.06, 2*p.half[0] + 0.6, 1.0, 2*p.half[2] + 0.6); kd(p, "box", C.stoneD, p.spawn.x, hh - 0.35, p.spawn.z + sz*0.06, 2*p.half[0] + 0.5, 0.6, 2*p.half[2] + 0.5); } });
      s.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]), i, m;
        if(!f){ onF(w, "box", C.stone, 0, 0, L, hh, 0.07); onF(w, "box", C.glass, 0, -0.5, L*0.56, hh*0.6, 0.06, 0.07); onF(w, "box", C.lit, 0, hh*0.34, L*0.56, 0.7, 0.05, 0.07); for(i = 1; i < 3; i++) onF(w, "ibox", C.stoneD, -L*0.28 + i*L*0.187, -0.5, 0.1, hh*0.6, 0.1, 0.08); return; }
        if(f === 1 && w.a1face.charAt(0) === "z" && Math.abs(w.spawn.x) < 1){                                            // the fan light over the gate: a half round of cream, lit glass and red bars
          onF(w, "box", C.wall, 0, dk/2, L + 0.04, h, 0.06); var R = Math.min(L/2 - 0.05, hh*0.62), R2 = R - 0.5, nq = 7, q, v0, dv = R/nq;
          for(q = 0; q < nq; q++){ v0 = (q + 0.5)*dv; onF(w, "box", C.trim, 0, -hh/2 + v0, 2*Math.sqrt(R*R - v0*v0), dv + 0.01, 0.12, 0.05); if(v0 < R2) onF(w, "box", C.lit, 0, -hh/2 + v0, 2*Math.sqrt(R2*R2 - v0*v0), dv + 0.01, 0.06, 0.15); }
          [-1, 0, 1].forEach(function(z){ onF(w, "ibox", C.gate, z*R2*0.5, -hh/2 + R2*(z ? 0.36 : 0.46), 0.14, R2*(z ? 0.72 : 0.92), 0.08, 0.2); }); onF(w, "box", C.gate, 0, hh/2 - 0.95, 1.5, 1.1, 0.16, 0.05); onF(w, "box", C.trim, 0, hh/2 - 0.95, 0.9, 0.5, 0.06, 0.21); return; }
        onF(w, "box", C.wall, 0, dk/2, L + 0.04, h, 0.06); m = Math.max(1, Math.round(L/2.4)); for(i = 0; i < m; i++){ var u = -L/2 + (i + 0.5)*L/m, on = (f*5 + i*3 + Math.round(w.spawn.x) + seed + 60) % 7 === 0; onF(w, "box", C.trim, u, 0.05, L/m*0.62, hh*0.66, 0.08, 0.05); onF(w, "box", on ? C.lit : C.glass, u, 0.05, L/m*0.5, hh*0.58, 0.06, 0.1); onF(w, "ibox", C.trim, u, 0.05, L/m*0.5, 0.12, 0.08, 0.12); }
        onF(w, "box", C.wallD, 0, -hh/2 + 0.3, L + 0.1, 0.34, 0.16); });
      s.panes.forEach(function(p){ var L = 2*Math.max(p.half[0], p.half[2]), i, m = Math.max(2, Math.round(L/1.9)); onF(p, "box", (f + seed) % 2 ? C.glass : C.glassL, 0, 0, L, hh, 0.03); if((f*3 + Math.round(p.spawn.x) + seed + 40) % 4 === 0) onF(p, "lit", C.lit, 0, 0, L*0.7, hh*0.6, 0.02, 0.04); for(i = 1; i < m; i++) onF(p, "ibox", C.steel, -L/2 + i*L/m, 0, 0.12, hh, 0.12, 0.01); onF(p, "ibox", C.steel, 0, hh*0.12, L, 0.14, 0.12, 0.01); });
      s.decks.forEach(function(d){ kd(d, "box", S ? C.steel : f === 0 ? C.trim : C.wallD, d.spawn.x, y + h - 0.24, 0, 2*d.half[0] + 0.02, f ? 0.44 : 0.8, 2*hz + (f ? 0.3 : 0.6)); });
      y += h; }
    // the gate: a deep portal on the two middle ground piers, drawn on the piers and the deck over the gate
    blocks.slice(n0).forEach(function(b){ if(b.floor !== 0 || b.anchor || Math.abs(b.spawn.x) > 1 || b.half[1] > 0.6) return; [1, -1].forEach(function(q){ [-1, 1].forEach(function(k){ kd(b, "box", C.trim, k*(gx - pw/2 - 0.16), (gh - 1.9)/2, q*(hz - 0.1), 0.34, gh - 1.9, 0.9); }); kd(b, "box", C.gate, 0, gh - 1.25, q*(hz + 0.12), 2*gx - 1.2, 1.5, 0.5); kd(b, "box", C.trim, 0, gh - 2.1, q*(hz + 0.16), 2*gx - 1.0, 0.24, 0.6); for(k = 0; k < 5; k++) kd(b, "ibox", C.trim, (k - 2)*(2*gx - 1.8)/5, gh - 1.25, q*(hz + 0.4), 0.3, 0.9, 0.12); }); });
    var rb = mem("g7uShin", 0, y + 0.45, 0, 2*hx - 2.0, 0.9, 2*hz - 1.6, ns + 1, null, null, C.stoneD); kd(rb, "box", C.wallD, 0, y + 0.55, 0, 2*hx + 0.3, 1.1, 2*hz + 0.3); kd(rb, "box", C.trim, 0, y + 1.16, 0, 2*hx + 0.5, 0.2, 2*hz + 0.5); [-1, 1].forEach(function(q){ kd(rb, "box", C.gate, q*(hx - 1.6), y + 1.9, 0, 2.0, 1.4, 2*hz - 1.4); }); kd(rb, "box", C.stone, 0, y + 1.7, 0, 5.0, 0.9, 2*hz - 2.0);
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    return { w:2*hx + 2, d:2*hz + 2 };
  };
})();
