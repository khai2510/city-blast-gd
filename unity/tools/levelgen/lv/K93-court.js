// K93-court.js (U-301, L93): g7uCourt93 = a brick courthouse: a stone-columned ground storey (concrete piers), two brick storeys with tall
// arched windows, and a square brick clock tower rising from its middle on four inner columns. g7uChamber93 = the corner blocks: small
// brick chambers on the same stone base. Base rules in the levels file; the courthouse front (z+) has slim portico piers, its other
// sides thick stone ones (b.hpK, drawn thicker and darker).
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K93: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
    kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  // a round-headed recess on a wall body: frame, glass, arch disc (the disc is a flat cylinder turned to the face)
  function arch(b, cF, cG, u, v, w, h, off){ var n = FN[b.a1face], X = !!n[0], o = off || 0, r = w/2;
    [[cF, 0.34, 0.08, 0], [cG, 0, 0.1, 0.05]].forEach(function(q){ var t = q[2], e = q[1], d = (X ? b.half[0] : b.half[2]) + o + q[3] + t/2; onF(b, "box", q[0], u, v - e*0.25, w + e, h + e*0.5, t, o + q[3]);
      kd(b, "cyl", q[0], b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v + h/2, b.spawn.z + (X ? u : n[1]*d), w + e, t, w + e, X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0); });
    onF(b, "ibox", cF, u, v, 0.1, h, 0.12, o + 0.06); onF(b, "ibox", cF, u, v + h*0.18, w, 0.1, 0.12, o + 0.06); }
  var C = { brick:0xB5563C, brickD:0x93402C, brickL:0xCB7350, stone:0xE6DCC6, stoneD:0xB9AD96, stoneK:0x8E8674, glass:0x3A4C56, lit:0xFFD98C, copper:0x5E9A86, copperD:0x47786A, slate:0x5B626D, gold:0xE0AE46, dark:0x3C2A22 };
  function gable(h, c, x, y, z, w, d, rh){ var sl = Math.atan2(rh, w/2), pl = Math.hypot(rh, w/2) + 0.2; [-1, 1].forEach(function(s){ kq(h, "box", c, x + s*w/4, y + rh/2 + 0.06, z, pl, 0.24, d, 0, 0, -s*sl); }); }
  V5_PARTS.g7uCourt93 = function(P){
    var n0 = blocks.length, hx = P.hx || 7.2, hz = P.hz || 5.6, gh = P.gh || 6.2, hs = P.hs || 6.2, ns = P.ns || 2, tx = P.tx || 2.8, th = P.th || 7.0, tn = P.tn || 6, y = 0, f, k, dk = 0.5;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.6, 0.5, 2*hz + 1.6, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.12, 0, 2*hx + 1.6, 0.24, 2*hz + 1.6); kd(base, "box", C.stone, 0, 0.3, hz + 0.55, 2*hx*0.62, 0.3, 1.5);
    var inner = [[-tx + 0.5, -tx + 0.5, 1.0], [tx - 0.5, -tx + 0.5, 1.0], [-tx + 0.5, tx - 0.5, 1.0], [tx - 0.5, tx - 0.5, 1.0]];
    for(f = 0; f <= ns; f++){ var h = f ? hs : gh, hh = h - dk, st = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:4, nz:3, pw:1.2, mw:1.0, fl:f, MT:api.mat(f ? "brick" : "concrete"), deck:f ? "mdB" : "mdC", skin:f ? "wall" : { "z+":"open", "z-":"open", def:"wall" }, mat:f ? "brick" : "concrete", wall:f ? "bkw" : "cpan", split:[3, 2], dk:dk, inner:inner, tp:f ? C.brick : C.stone, td:C.stone, tw:f ? C.brick : C.stone });
      st.piers.forEach(function(p){ if(p.a1x == null) return; var fr = p.a1z > hz - 1.5, c = f ? C.brickD : fr ? C.stone : C.stoneK, e = f ? 0.14 : fr ? 0.2 : 0.55; if(!f && !fr && P.hk) p.hpK = P.hk;
        kd(p, "box", c, p.spawn.x + Math.sign(p.a1x)*(f ? 0.05 : fr ? 0.05 : 0.12), y + hh/2, p.spawn.z + Math.sign(p.a1z)*(f ? 0.05 : 0.12), 2*p.half[0] + e, hh, 2*p.half[2] + e);
        if(!f){ kd(p, "box", C.stoneD, p.spawn.x + Math.sign(p.a1x)*0.1, 0.4, p.spawn.z + Math.sign(p.a1z)*0.12, 2*p.half[0] + e + 0.3, 0.8, 2*p.half[2] + e + 0.3); kd(p, "box", C.stone, p.spawn.x + Math.sign(p.a1x)*0.1, hh - 0.25, p.spawn.z + Math.sign(p.a1z)*0.12, 2*p.half[0] + e + 0.26, 0.5, 2*p.half[2] + e + 0.26); }
        else kd(p, "box", C.stone, p.spawn.x + Math.sign(p.a1x)*0.05, y + hh - 0.3, p.spawn.z + Math.sign(p.a1z)*0.05, 2*p.half[0] + 0.3, 0.6, 2*p.half[2] + 0.3); });
      // ground storey fronts: an open entrance hall in the middle bay (the tower columns show inside), walls in the two outer bays
      if(!f) ["z+", "z-"].forEach(function(F){ [-1, 1].forEach(function(s){ var x0 = hx - 1.2 - 0.02, x1 = (2*hx - 1.2)/6 + 0.5 + 0.02, w = mem("cpan", s*(x0 + x1)/2, (hh - 0.05)/2, (F === "z+" ? 1 : -1)*(hz - 0.15), x0 - x1, hh - 0.05, 0.26, 0, null, null, C.stone); w.a1face = F; st.walls.push(w); }); });
      st.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]), i; if(f === 0){ onF(w, "box", C.stoneD, 0, 0, L - 0.02, hh - 0.1, 0.06); arch(w, C.stone, C.glass, 0, -0.35, Math.min(1.9, L*0.55), 2.9, 0.06); for(i = 0; i < 2; i++) onF(w, "ibox", C.stoneK, 0, -hh/2 + 0.9 + i*0.9, L, 0.08, 0.1, 0.02); return; }
        onF(w, "box", C.brick, 0, 0, L + 0.02, hh, 0.05); [-1, 1].forEach(function(s){ arch(w, C.stone, (f + (s > 0 ? 1 : 0) + Math.round(w.spawn.x + w.spawn.z)) % 4 === 0 ? C.lit : C.glass, s*L*0.25, -0.1, Math.min(1.1, L*0.3), 2.9, 0.05); }); onF(w, "box", C.stone, 0, -hh/2 + 0.35, L + 0.1, 0.4, 0.22); });
      st.decks.forEach(function(d){ kd(d, "box", C.stone, d.spawn.x, y + h - 0.22, d.spawn.z, 2*d.half[0] + (f === ns ? 0.9 : 0.5), 0.5, 2*d.half[2] + (f === ns ? 0.9 : 0.5)); });
      y += h; }
    // main roof: two low copper ridges left and right of the tower
    [-1, 1].forEach(function(s){ var w = hx - tx - 0.4, rb = mem("g7uShin", s*(tx + 0.2 + w/2), y + 0.4, 0, w*0.5, 0.8, 2*hz - 1.2, ns + 1, null, null, C.copperD); gable(rb, C.copper, s*(tx + 0.2 + w/2), y + 0.1, 0, w, 2*hz - 0.4, 1.9); kd(rb, "box", C.brick, s*(tx + 0.2 + w/2), y + 0.7, hz - 0.5, w*0.6, 1.4, 0.3); });
    // the front pediment (z+), decor on the middle deck's edge is carried by a light body over the portico
    // the clock tower
    for(k = 0; k < tn; k++){ var top = k === tn - 1, hh2 = th - 0.45, t = H.boxSt({ y0:y, h:th, hx:tx, hz:tx, nx:2, nz:2, pw:1.0, mw:0.8, fl:ns + 1 + k, MT:api.mat("brick"), deck:"mdB", skin:"wall", mat:"brick", wall:"bkw", dk:0.45, tp:C.brick, td:C.stone, tw:C.brick });
      t.piers.forEach(function(p){ kd(p, "box", C.brickD, p.spawn.x + Math.sign(p.spawn.x)*0.08, y + hh2/2, p.spawn.z + Math.sign(p.spawn.z)*0.08, 1.14, hh2, 1.14); kd(p, "box", C.stone, p.spawn.x + Math.sign(p.spawn.x)*0.08, y + hh2*0.5, p.spawn.z + Math.sign(p.spawn.z)*0.08, 1.24, 0.5, 1.24); });
      t.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]); onF(w, "box", C.brick, 0, 0, L + 0.02, hh2, 0.05);
        if(k === tn - 2){ var n = FN[w.a1face], X = !!n[0], d = (X ? w.half[0] : w.half[2]); [[3.5, C.stone, 0.2], [3.0, 0xFBF6E8, 0.26]].forEach(function(q){ kd(w, "cyl", q[1], w.spawn.x + (X ? n[0]*(d + q[2]/2) : 0), w.spawn.y, w.spawn.z + (X ? 0 : n[1]*(d + q[2]/2)), q[0], q[2], q[0], X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0); }); onF(w, "box", C.dark, 0, 0.55, 0.16, 1.1, 0.06, 0.26); onF(w, "box", C.dark, 0.4, 0, 0.8, 0.16, 0.06, 0.26); }
        else if(top){ [-1, 1].forEach(function(s){ arch(w, C.stone, C.dark, s*L*0.24, -0.3, L*0.3, 3.4, 0.05); }); }
        else arch(w, C.stone, k % 2 ? C.glass : C.lit, 0, -0.2, 1.0, 3.2, 0.05); });
      t.decks.forEach(function(d){ kd(d, "box", C.stone, 0, y + th - 0.2, 0, 2*tx + (top || k === tn - 3 ? 1.0 : 0.5), top ? 0.7 : 0.45, 2*tx + (top || k === tn - 3 ? 1.0 : 0.5)); });
      y += th; }
    var cap = mem("g7uShin", 0, y + 0.7, 0, 2*tx - 2.6, 1.4, 2*tx - 2.6, ns + 1 + tn, null, null, C.copperD); kd(cap, "cone", C.copper, 0, y + 2.6, 0, 2*tx + 0.3, 5.2, 2*tx + 0.3); kd(cap, "sph", C.gold, 0, y + 5.4, 0, 0.7, 0.7, 0.7);
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    return { w:2*hx + 2, d:2*hz + 2 };
  };
  V5_PARTS.g7uChamber93 = function(P){
    var n0 = blocks.length, hx = P.hx || 2.6, hz = P.hz || 2.6, hs = P.hs || 5.4, ns = P.ns || 3, y = 0, f, k, dk = 0.4;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.0, 0.5, 2*hz + 1.0, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.1, 0, 2*hx + 1.0, 0.2, 2*hz + 1.0);
    for(f = 0; f < ns; f++){ var hh = hs - dk, st = H.boxSt({ y0:y, h:hs, hx:hx, hz:hz, nx:2, nz:2, pw:1.0, mw:0.8, fl:f, MT:api.mat("brick"), deck:"mdB", skin:"wall", mat:"brick", wall:"bkw", dk:dk, tp:C.brickL, td:C.stone, tw:C.brickL });
      st.piers.forEach(function(p){ kd(p, "box", f ? C.brick : C.stoneD, p.spawn.x + Math.sign(p.spawn.x)*0.05, y + hh/2, p.spawn.z + Math.sign(p.spawn.z)*0.05, 1.1, hh, 1.1); if(f) kd(p, "box", C.stone, p.spawn.x + Math.sign(p.spawn.x)*0.05, y + hh - 0.25, p.spawn.z + Math.sign(p.spawn.z)*0.05, 1.22, 0.5, 1.22); });
      st.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]); onF(w, "box", f ? C.brickL : C.stone, 0, 0, L + 0.02, hh, 0.05); if(f) [-1, 1].forEach(function(s){ arch(w, C.stone, (f*2 + (s > 0 ? 1 : 0) + (P.seed || 0)) % 5 === 0 ? C.lit : C.glass, s*L*0.25, -0.1, 0.85, 2.4, 0.05); }); else arch(w, C.stoneD, w.a1face === (P.door || "z+") ? C.dark : C.glass, 0, -0.5, 1.5, 2.3, 0.05); });
      st.decks.forEach(function(d){ kd(d, "box", C.stone, 0, y + hs - 0.18, 0, 2*hx + (f === ns - 1 ? 0.8 : 0.4), 0.42, 2*hz + (f === ns - 1 ? 0.8 : 0.4)); });
      y += hs; }
    var rb = mem("g7uShin", 0, y + 0.4, 0, 2*hx - 2.4, 0.8, 2*hz - 2.4, ns, null, null, C.copperD); kd(rb, "cone", C.copper, 0, y + 1.3, 0, 2*hx + 0.2, 2.6, 2*hz + 0.2); kd(rb, "sph", C.gold, 0, y + 2.7, 0, 0.45, 0.45, 0.45);
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    return { w:2*hx + 1, d:2*hz + 1 };
  };
})();
