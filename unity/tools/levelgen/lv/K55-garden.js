// U-301 L55 Garden Flats: a low terrace of one or two blocks of flats with a party wall (they fall as one). P = { h (half depth = half a block), n (blocks: 1|2),
//   ax:"x"|"z" (the long axis), gh, fh, up, yard:[face, ...] (faces that look on the court: balconies and planters; the other faces carry windows),
//   cols:[one per block], trim, door:face, bg, court:[w, d, x, z] (the court's lawn, drawn by one terrace), roofs:[0|1|2 per block] }
(function(){ if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined") return;
  // decor colours are the colours meant to be SEEN (the page draws them as linear light and the exporter writes what is drawn)
  var LN = {}, ln = function(c){ if(LN[c] != null) return LN[c]; var o = 0; [16, 8, 0].forEach(function(s){ var v = ((c >> s) & 255)/255; v = v <= 0.04045 ? v/12.92 : Math.pow((v + 0.055)/1.055, 2.4); o |= Math.round(v*255) << s; }); return (LN[c] = o); };
  var H = A1.h, api = M14.api, kd = function(h, g, c){ var a = [].slice.call(arguments); a[2] = ln(c); return l6KdAdd.apply(null, a); };
  var C = { white:0xF1ECE1, whiteD:0xCFC8B9, glass:0x6FA3AD, glassL:0xA9CDD0, warm:0xFFD38A, frame:0x3F4B4C, leaf:0x6FA052, leafD:0x4F7F3F, leafL:0x94BE66, flower:0xE58A7A, flowerY:0xF0C75A, soil:0x7A5A42, lawn:0x8DB965, lawnD:0x79A656, path:0xE3D6BC, wood:0xB98352, water:0x8CC6CF, door:0x46685C };
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor && !blocks[q].bgFix) blocks[q].bg = g; };
  var FN = { "z+":[0,1], "z-":[0,-1], "x+":[1,0], "x-":[-1,0] };
  function pf(b, f, e, g, c, u, y, w, h, t, off){ var n = FN[f], X = !!n[0], d = e + (off || 0) + t/2; kd(b, g, c, X ? n[0]*d : u, y, X ? u : n[1]*d, X ? t : w, h, X ? w : t); }
  V5_PARTS.g7uGarden55 = function(P){
    var n0 = blocks.length, h0 = P.h, n = P.n || 1, AX = P.ax !== "z", hl = P.hl || h0*n, hx = AX ? hl : h0, hz = AX ? h0 : hl, y = 0, f, sts = [], yard = P.yard || [], cols = P.cols || [0xC9694A], trim = P.trim || C.white, k;
    var hk = function(a){ return Math.max(0, Math.min(n - 1, Math.floor((a + hl)/(2*hl/n)))); }, al = function(b){ return AX ? b.spawn.x : b.spawn.z; };   // which block of the terrace a place along the long axis belongs to
    var base = addBlock(0, -0.25, 0, 2*hx + 0.5, 0.5, 2*hz + 0.5, "base", {anchor:true}); kd(base, "box", C.whiteD, 0, 0.05, 0, 2*hx + 0.5, 0.14, 2*hz + 0.5);
    if(P.court){ var c0 = P.court, tree = function(x, z, s){ kd(base, "cyl", C.soil, x, 0.6*s, z, 0.24*s, 1.2*s, 0.24*s); kd(base, "sph", C.leafD, x, 1.5*s, z, 1.5*s, 1.3*s, 1.5*s); kd(base, "sph", C.leaf, x + 0.12*s, 1.85*s, z + 0.1*s, 1.1*s, 0.9*s, 1.1*s); };   // the court: lawn, cross paths, a round pond, low trees (all under 2.3 m, no physics)
      kd(base, "box", C.lawn, c0[2], 0.0, c0[3], c0[0], 0.1, c0[1]); kd(base, "box", C.path, c0[2], 0.02, c0[3], 1.5, 0.1, c0[1]); kd(base, "box", C.path, c0[2], 0.02, c0[3], c0[0], 0.1, 1.5);
      kd(base, "cyl", C.path, c0[2], 0.04, c0[3], 5.0, 0.12, 5.0); kd(base, "cyl", C.white, c0[2], 0.1, c0[3], 3.2, 0.3, 3.2); kd(base, "cyl", C.water, c0[2], 0.13, c0[3], 2.8, 0.3, 2.8);
      [[-1, -1], [1, -1], [-1, 1], [1, 1]].forEach(function(s, m){ var x = c0[2] + s[0]*c0[0]*0.29, z = c0[3] + s[1]*c0[1]*0.29; kd(base, "box", C.lawnD, x, 0.03, z, c0[0]*0.3, 0.1, c0[1]*0.3); tree(x + s[0]*0.6, z + s[1]*0.6, 1.15); tree(x - s[0]*0.9, z + s[1]*0.9, 0.9); kd(base, "box", m % 2 ? C.flower : C.flowerY, x - s[0]*0.2, 0.2, z - s[1]*1.1, 1.9, 0.3, 0.5); }); }
    for(f = 0; f <= P.up; f++){ var h = f ? P.fh : P.gh;
      var s = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:AX ? n + 1 : 2, nz:AX ? 2 : n + 1, pw:f ? 0.8 : 0.95, mw:f ? 0.8 : 0.95, fl:f, MT:Object.assign({}, api.mat("brick"), { deck:"mdB" }), mat:"brick", wall:"bkw", skin:"wall", dk:0.4, split:AX ? [n, 1] : [1, n], tp:cols[0], td:trim, tw:cols[0] });
      sts.push(s); if(f) s.piers.forEach(function(p){ p.hp = p.hp0 = p.hp*3; }), s.walls.forEach(function(p){ p.hp = p.hp0 = p.hp*3; }), s.decks.forEach(function(p){ p.hp = p.hp0 = p.hp*3; });
      s.piers.forEach(function(p){ var w = 2*p.half[0], mid = n > 1 && Math.abs(al(p)) < 0.4; kd(p, "box", f ? (mid ? trim : cols[hk(al(p))]) : C.whiteD, p.spawn.x, y + (f ? h/2 : 0.35), p.spawn.z, w + 0.06, f ? h - 0.05 : 0.7, w + 0.06); });
      s.walls.forEach(function(q, m){ var ff = q.a1face, X = ff[0] === "x", e = X ? q.half[0] + Math.abs(q.spawn.x) : q.half[2] + Math.abs(q.spawn.z), L = 2*Math.max(q.half[0], q.half[2]), U = X ? q.spawn.z : q.spawn.x, yd = yard.indexOf(ff) >= 0, hn = hk(al(q)), col = cols[hn];
        pf(q, ff, e, "box", f ? col : trim, U, y + h/2 - 0.2, L, h - 0.45, 0.05, 0);
        if(!f){ if(P.door === ff){ pf(q, ff, e, "box", C.door, U, 1.35, 1.25, 2.5, 0.08, 0.05); pf(q, ff, e, "box", C.warm, U, 2.95, 1.25, 0.5, 0.08, 0.05); pf(q, ff, e, "box", C.white, U, 3.3, 2.2, 0.16, 0.9, 0.05); [-1, 1].forEach(function(s2){ pf(q, ff, e, "box", C.glass, U + s2*L*0.36, 1.9, 0.8, 1.9, 0.06, 0.05); pf(q, ff, e, "sph", C.leaf, U + s2*1.05, 0.5, 0.7, 0.8, 0.7, 0.2); }); }
          else [-1, 1].forEach(function(s2){ pf(q, ff, e, "box", C.white, U + s2*L*0.24, 2.0, 1.15, 1.9, 0.07, 0.05); pf(q, ff, e, "box", C.glass, U + s2*L*0.24, 2.0, 0.9, 1.65, 0.05, 0.12); pf(q, ff, e, "box", C.leafD, U + s2*L*0.24, 0.75, 1.1, 0.45, 0.35, 0.05); }); }
        else if(yd){ var sd = (hn + f) % 2 ? -1 : 1;   // a balcony: a white slab, a glass front with a white rail, a planter with flowers, a wide window behind
          pf(q, ff, e, "box", C.glass, U, y + h*0.45, L*0.84, h*0.68, 0.06, 0.05); pf(q, ff, e, "ibox", C.white, U, y + h*0.45, 0.14, h*0.68, 0.06, 0.1); if((m + f) % 3 === 0) pf(q, ff, e, "box", C.warm, U + L*0.21, y + h*0.45, L*0.36, h*0.6, 0.04, 0.1);
          pf(q, ff, e, "box", trim, U, y + 0.16, L + 0.5, 0.26, 1.2, 0.05); pf(q, ff, e, "box", C.glassL, U, y + 0.72, L + 0.3, 0.75, 0.06, 1.1); pf(q, ff, e, "box", trim, U, y + 1.14, L + 0.5, 0.12, 0.14, 1.06);
          pf(q, ff, e, "box", C.wood, U + sd*L*0.24, y + 1.0, 1.3, 0.3, 0.34, 1.2); pf(q, ff, e, "box", C.leaf, U + sd*L*0.24, y + 1.28, 1.35, 0.34, 0.42, 1.18); pf(q, ff, e, "ibox", sd < 0 ? C.flower : C.flowerY, U + sd*L*0.24, y + 1.46, 1.0, 0.14, 0.3, 1.24); }
        else [-1, 1].forEach(function(s2){ pf(q, ff, e, "box", C.white, U + s2*L*0.24, y + h*0.5, 1.15, h*0.52, 0.07, 0.05); pf(q, ff, e, "box", (m + f + s2) % 4 ? C.glass : C.warm, U + s2*L*0.24, y + h*0.5, 0.9, h*0.44, 0.05, 0.12); pf(q, ff, e, "ibox", C.white, U + s2*L*0.24, y + h*0.5, 0.08, h*0.44, 0.05, 0.17); }); });
      s.decks.forEach(function(d){ kd(d, "box", trim, d.spawn.x, y + h - 0.2, d.spawn.z, 2*d.half[0] + 0.24, 0.44, 2*d.half[2] + 0.24); });
      y += h; }
    sts[P.up].decks.forEach(function(td, m){ var x = td.spawn.x, z = td.spawn.z, ax = td.half[0], az = td.half[2], r = (P.roofs || [0])[m % (P.roofs || [0]).length];   // one roof garden per block: a pergola, a greenhouse, or flower beds and a stair house
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(q){ kd(td, "box", trim, x + q[0]*(ax - 0.05), y + 0.35, z + q[1]*(az - 0.05), q[0] ? 0.26 : 2*ax + 0.1, 0.7, q[0] ? 2*az + 0.1 : 0.26); });
      kd(td, "box", C.lawn, x, y + 0.06, z, 2*ax - 0.5, 0.14, 2*az - 0.5);
      if(r === 0){ [-1, 1].forEach(function(a){ [-1, 1].forEach(function(b){ kd(td, "ibox", C.wood, x + a*1.2, y + 1.1, z + b*1.0, 0.16, 2.1, 0.16); }); }); for(k = 0; k < 5; k++) kd(td, "box", C.wood, x, y + 2.15, z + (k - 2)*0.55, 3.0, 0.12, 0.16); kd(td, "sph", C.leaf, x - 1.3, y + 0.55, z + 1.3, 1.0, 0.9, 1.0); }
      else if(r === 1){ kd(td, "box", C.glassL, x + 0.3, y + 0.85, z, 2.6, 1.5, 2.0); kd(td, "prism", C.glass, x + 0.3, y + 1.95, z, 2.6, 0.75, 2.0); [-1, 0, 1].forEach(function(a){ kd(td, "ibox", C.white, x + 0.3 + a*1.3, y + 0.85, z, 0.08, 1.52, 2.06); }); kd(td, "sph", C.leafL, x - 1.5, y + 0.5, z - 1.1, 0.9, 0.8, 0.9); }
      else { kd(td, "box", C.white, x - 0.7, y + 1.0, z - 0.7, 1.9, 1.9, 1.9); kd(td, "box", C.whiteD, x - 0.7, y + 2.0, z - 0.7, 2.2, 0.16, 2.2); [0, 1].forEach(function(a){ kd(td, "box", C.leaf, x + 1.1, y + 0.35, z - 0.9 + a*1.7, 1.2, 0.5, 1.1); kd(td, "ibox", a ? C.flower : C.flowerY, x + 1.1, y + 0.64, z - 0.9 + a*1.7, 0.9, 0.14, 0.8); }); } });
    bgSet(n0, P.bg); return { w:2*hx + 1, d:2*hz + 1 };
  };
})();
