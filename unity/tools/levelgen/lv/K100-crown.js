// K100-crown.js (U-301, L100): the City Crown, a tower in three structural tiers, and its six heralds.
// g7uCrown100: tier 1 a stone podium (concrete, the ground storey on eight thick granite piers with shopfronts between them), then an open belvedere
// of eight gold columns, tier 2 a steel frame with ruby mullions and glass, tier 3 a slim glass shaft with gold corner posts, a gold crown on top.
// g7uHerald100: a small square tower of the ring on four fat granite piers, P.v "brick" | "stone" | "glass", with a gold pyramid roof.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K100: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] }, FS = ["z+", "x+", "z-", "x-"];
  var C = { ivory:0xF1E3C6, ivoryD:0xD9C49C, gold:0xE8B23E, goldD:0xB9832A, ruby:0xA3343F, rubyD:0x74262F, gran:0x6B5F5C, granD:0x473F3E, glass:0x3E5259, glassL:0x86A0A4, lit:0xFFE09A, white:0xFFF8E6, brick:0xB55A42, brickD:0x8C4232, stone:0xDCC7A4, stoneD:0xB59E7A };
  function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
    kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  function len(w){ return 2*Math.max(w.half[0], w.half[2]); }
  // a shopfront on pier p: face F, from u0 to u1 along it, at d from the centre of the building, hh high (decor, so that every foot one can hit is a pier)
  function front(p, F, u0, u1, d, hh){ var n = FN[F], X = !!n[0], L = u1 - u0, m = (u0 + u1)/2, i, q = function(g, c, u, v, w, h, t, off){ var k = d + (off || 0) + t/2; kd(p, g, c, X ? n[0]*k : m + u, v, X ? m + u : n[1]*k, X ? t : w, h, X ? w : t); };
    q("box", C.ivoryD, 0, hh/2, L, hh, 0.3, -0.3); q("box", C.granD, 0, hh*0.44, L*0.86, hh*0.8, 0.06); q("box", C.glass, 0, hh*0.42, L*0.72, hh*0.72, 0.06, 0.05); q("box", C.lit, 0, hh*0.58, L*0.66, hh*0.2, 0.05, 0.1); var k = L > 2 ? 3 : 1;
    for(i = 0; i < k; i++) q("ibox", C.gold, (i - (k - 1)/2)*L*0.24, hh*0.42, 0.12, hh*0.72, 0.1, 0.09); q("box", C.ruby, 0, hh*0.835, L*0.92, 0.44, 0.95, 0.02); q("box", C.gold, 0, hh*0.8, L*0.94, 0.1, 1.0, 0.02); }
  // tiers of a part: q 0 = stone podium, 1 = the belvedere (an open storey of gold columns), 2 = steel frame, 3 = glass shaft
  function tower(P, T){
    var n0 = blocks.length, dk = 0.55, y = P.y0 || 0, f = P.fl0 || 0, k, seed = P.seed || 0, pw0 = P.pw || 2.6, hx0 = T[0].hx;
    if(!y){ var base = addBlock(0, -0.25, 0, 2*hx0 + 1.6, 0.5, 2*hx0 + 1.6, "base", {anchor:true}); kd(base, "box", C.ivoryD, 0, 0.09, 0, 2*hx0 + 1.6, 0.18, 2*hx0 + 1.6); kd(base, "box", C.granD, 0, 0.16, 0, 2*hx0 + 0.9, 0.2, 2*hx0 + 0.9); }
    T.forEach(function(t){ var q = t.q, hx = t.hx, nx = q < 3 ? 3 : 2;
      t.st.forEach(function(h, j){ var g = f === 0, hh = h - dk, pw = g ? pw0 : q === 0 ? 2.3 : q === 1 ? 1.1 : q === 2 ? 0.85 : 0.8, last = j === t.st.length - 1, xs = nx === 3 ? [-hx + pw/2, 0, hx - pw/2] : [-hx + pw/2, hx - pw/2];
        var s = H.boxSt({ y0:y, h:h, hx:hx, hz:hx, nx:nx, nz:nx, xs:xs, zs:xs, pw:pw, mw:pw, fl:f, MT:api.mat(q > 1 ? "steel" : "concrete"), deck:q ? "mdS" : "mdC", skin:g || q === 1 ? "open" : q ? "glass" : "wall", mat:"concrete", wall:"cpan", split:q === 3 ? [1, 1] : q ? [2, 1] : [2, 2], dk:dk });
        s.piers.forEach(function(p){ var sx = Math.sign(Math.round(p.a1x*5)), sz = Math.sign(Math.round(p.a1z*5)), co = sx && sz, x = p.spawn.x, z = p.spawn.z;
          if(g){ if(co){ front(p, sz > 0 ? "z+" : "z-", sx > 0 ? pw/2 : xs[0] + pw/2, sx > 0 ? xs[2] - pw/2 : -pw/2, hx - 0.25, hh); front(p, sx > 0 ? "x+" : "x-", sz > 0 ? pw/2 : xs[0] + pw/2, sz > 0 ? xs[2] - pw/2 : -pw/2, hx - 0.25, hh); }
            kd(p, "box", C.gran, x + sx*0.06, y + hh/2, z + sz*0.06, pw + 0.24, hh, pw + 0.24); kd(p, "box", C.granD, x + sx*0.06, 0.7, z + sz*0.06, pw + 0.64, 1.4, pw + 0.64); kd(p, "box", C.gold, x + sx*0.06, hh - 0.45, z + sz*0.06, pw + 0.5, 0.5, pw + 0.5); return; }
          if(q === 0){ kd(p, "box", C.ivory, x + sx*0.06, y + h/2, z + sz*0.06, pw + 0.16, h, pw + 0.16); if(!co) kd(p, "box", C.goldD, x + sx*(pw/2 + 0.16), y + h/2, z + sz*(pw/2 + 0.16), sx ? 0.1 : 0.34, h, sz ? 0.1 : 0.34); else kd(p, "box", C.ivoryD, x + sx*0.12, y + 0.5, z + sz*0.12, pw + 0.24, 0.5, pw + 0.24); return; }
          if(q === 1){ kd(p, "cyl", C.gold, x + sx*0.04, y + hh/2, z + sz*0.04, pw + 0.3, hh, pw + 0.3); kd(p, "box", C.ivory, x + sx*0.04, y + 0.35, z + sz*0.04, pw + 0.6, 0.7, pw + 0.6); kd(p, "box", C.ivory, x + sx*0.04, y + hh - 0.3, z + sz*0.04, pw + 0.6, 0.6, pw + 0.6); return; }
          if(q === 2){ kd(p, "box", co ? C.gold : C.ruby, x + sx*0.05, y + h/2, z + sz*0.05, pw + (co ? 0.2 : 0.04), h, pw + (co ? 0.2 : 0.04)); return; }
          kd(p, "cyl", C.gold, x + sx*0.02, y + h/2, z + sz*0.02, pw + 0.24, h + 0.02, pw + 0.24); });
        s.walls.forEach(function(w){ var L = len(w), i, on = (f*3 + Math.round(w.spawn.x + 2*w.spawn.z) + seed + 90) % 3;
          onF(w, "box", C.ivory, 0, dk/2, L + 0.04, h, 0.07);
          [-1, 1].forEach(function(e){ onF(w, "box", C.gold, e*L*0.24, 0.05, L*0.32, hh*0.74, 0.08, 0.06); onF(w, "box", on === (e > 0 ? 1 : 2) ? C.lit : C.glass, e*L*0.24, 0.02, L*0.25, hh*0.66, 0.06, 0.13); onF(w, "ibox", C.white, e*L*0.24, hh*0.12, L*0.25, 0.1, 0.07, 0.16); });
          if(j === 2) onF(w, "box", C.ruby, 0, -hh*0.12, L*0.13, hh*1.1, 0.1, 0.06); });
        s.panes.forEach(function(p){ var L = len(p), i, m = q === 2 ? 3 : 4; onF(p, "box", (f + seed) % 2 ? C.glass : q === 3 ? C.glassL : 0x4A6067, 0, 0, L, hh, 0.03); if((f*5 + Math.round(p.spawn.x*2 + p.spawn.z) + 80) % 4 === 0) onF(p, "lit", C.lit, 0, -0.1, L*0.8, hh*0.56, 0.02, 0.04);
          for(i = 1; i < m; i++) onF(p, "ibox", q === 2 ? C.ruby : C.gold, -L/2 + i*L/m, 0, q === 2 ? 0.2 : 0.12, hh, 0.2, 0.01); onF(p, "ibox", q === 2 ? C.rubyD : C.goldD, 0, -hh/2 + 0.45, L, 0.5, 0.14, 0.01); });
        s.decks.forEach(function(d){ kd(d, "box", g || q ? C.gold : C.ivoryD, d.spawn.x, y + h - 0.26, d.spawn.z, 2*d.half[0] + (g || last ? 0.5 : 0.16), g || last ? 0.56 : 0.34, 2*d.half[2] + (g || last ? 0.5 : 0.16)); });
        if(last && (q === 0 || q === 2)){ var e = hx - 0.55; s.decks.forEach(function(d){ [-1, 1].forEach(function(a){ [-1, 1].forEach(function(b){ if(Math.abs(d.spawn.x + a*0.01) > 0.1 && Math.sign(d.spawn.x) !== a) return; if(Math.abs(d.spawn.z + b*0.01) > 0.1 && Math.sign(d.spawn.z) !== b) return; kd(d, "box", C.ivory, a*e, y + h + 0.6, b*e, 1.1, 1.2, 1.1); kd(d, "cone", C.gold, a*e, y + h + 2.3, b*e, 1.0, 2.4, 1.0); }); }); }); }      // gold obelisks on the terraces
        y += h; f++; }); });
    if(P.crown){ // the crown: a jewelled band, twelve gold rays leaning out, in the middle an ivory drum under a ruby dome (the drum is the body, top 85 m)
    var hx = T[T.length - 1].hx, dh = 6.6, rb = mem("g7uShin", 0, y + dh/2, 0, 2.2, dh, 2.2, f, null, null, C.goldD), i;
    kd(rb, "box", C.ivoryD, 0, y + 0.5, 0, 2*hx - 0.2, 0.9, 2*hx - 0.2); kd(rb, "box", C.gold, 0, y + 0.95, 0, 2*hx + 1.3, 1.4, 2*hx + 1.3); kd(rb, "box", C.goldD, 0, y + 0.2, 0, 2*hx + 1.6, 0.3, 2*hx + 1.6); kd(rb, "box", C.white, 0, y + 1.7, 0, 2*hx + 1.5, 0.24, 2*hx + 1.5);
    kd(rb, "box", C.ivory, 0, y + 1.8 + (dh - 1.8)/2, 0, 3.7, dh - 1.7, 3.7); FS.forEach(function(F){ var n = FN[F], X = !!n[0]; [-1, 1].forEach(function(e){ kd(rb, "box", C.lit, X ? n[0]*1.88 : e*0.85, y + 3.5, X ? e*0.85 : n[1]*1.88, X ? 0.08 : 0.9, 2.2, X ? 0.9 : 0.08); }); });
    kd(rb, "box", C.gold, 0, y + dh + 0.02, 0, 4.3, 0.36, 4.3); kd(rb, "dome", C.ruby, 0, y + dh + 0.2, 0, 3.9, 1.9, 3.9); kd(rb, "sph", C.gold, 0, y + dh + 2.3, 0, 0.9, 0.9, 0.9);
    FS.forEach(function(F){ var n = FN[F], X = !!n[0]; for(i = -2; i <= 2; i++){ var u = i*hx*0.5, d = hx + 0.66; if(i % 2 === 0) kd(rb, "sph", i ? C.white : C.ruby, X ? n[0]*d : u, y + 0.95, X ? u : n[1]*d, 0.74, 0.74, 0.74); else kd(rb, "box", C.ruby, X ? n[0]*d : u, y + 0.95, X ? u : n[1]*d, X ? 0.16 : 0.62, 0.62, X ? 0.62 : 0.16); }
      for(i = -1; i <= 1; i++){ var hr = i ? 3.3 : 4.6, tl = 0.22, r = hx + 0.45 + hr/2*Math.sin(tl), v = i*hx*0.56, x = X ? n[0]*r : v, z = X ? v : n[1]*r; kq(rb, "box", C.gold, x, y + 1.8 + hr/2, z, X ? 0.34 : 0.95, hr, X ? 0.95 : 0.34, 0, X ? 0 : n[1]*tl, X ? -n[0]*tl : 0); kd(rb, "sph", i ? C.white : C.ruby, X ? n[0]*(hx + 0.45 + hr*Math.sin(tl)) : v, y + 2.0 + hr, X ? v : n[1]*(hx + 0.45 + hr*Math.sin(tl)), 0.85, 0.85, 0.85); } });
    [[-1, -1], [1, -1], [-1, 1], [1, 1]].forEach(function(s){ var hr = 5.2, tl = 0.17, r = hx + 0.35 + hr/2*Math.sin(tl), r2 = hx + 0.35 + hr*Math.sin(tl); kq(rb, "box", C.gold, s[0]*r, y + 1.8 + hr/2, s[1]*r, 0.8, hr, 0.8, 0, s[1]*tl, -s[0]*tl); kd(rb, "sph", C.ruby, s[0]*r2, y + 2.1 + hr, s[1]*r2, 1.15, 1.15, 1.15); });
    }
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    (P.drums || []).forEach(function(q){ addBlock(q[0], (P.y0 || 0) + 1.0, q[1], 1.6, 2.0, 1.6, "tank", {floor:P.fl0 || 0}); });
    return { w:2*hx0 + 2, d:2*hx0 + 2 };
  }
  V5_PARTS.g7uCrown100 = function(P){ P.crown = 1; return tower(P, [{ q:0, hx:6.2, st:[6.6, 6.3, 6.3] }, { q:1, hx:5.2, st:[6.0] }, { q:2, hx:5.2, st:[6, 6, 6, 6] }, { q:3, hx:3.7, st:[5.8, 5.8, 5.8, 5.8, 5.8] }]); };
  V5_PARTS.g7uHerald100 = function(P){
    var n0 = blocks.length, hw = P.hw || 2.7, ns = P.ns || 2, gh = P.gh || 5.4, hs = P.hs || 5.4, v = P.v || "brick", dk = 0.45, pw = P.pw || 1.9, y = 0, f, k, i, A = v === "brick" ? { m:"brick", dk:"mdB", sk:"wall", w:"bkw", c:C.brick, d:C.brickD, t:C.white } : v === "stone" ? { m:"concrete", dk:"mdC", sk:"wall", w:"cpan", c:C.stone, d:C.stoneD, t:C.white } : { m:"steel", dk:"mdS", sk:"glass", w:"cpan", c:C.ruby, d:C.rubyD, t:C.gold };
    var base = addBlock(0, -0.25, 0, 2*hw + 0.8, 0.5, 2*hw + 0.8, "base", {anchor:true}); kd(base, "box", C.ivoryD, 0, 0.1, 0, 2*hw + 0.8, 0.2, 2*hw + 0.8);
    for(f = 0; f <= ns; f++){ var h = f ? hs : gh, hh = h - dk, w0 = f ? 0.85 : pw, xs = [-hw + w0/2, hw - w0/2];
      var s = H.boxSt({ y0:y, h:h, hx:hw, hz:hw, nx:2, nz:2, xs:xs, zs:xs, pw:w0, mw:w0, fl:f, MT:api.mat(f ? A.m : P.gm || A.m), deck:A.dk, skin:f ? A.sk : "open", mat:A.m === "brick" ? "brick" : "concrete", wall:A.w, split:[1, 1], dk:dk });
      s.piers.forEach(function(p){ var sx = Math.sign(p.a1x), sz = Math.sign(p.a1z); kd(p, "box", f ? (v === "glass" ? C.gold : A.c) : C.gran, p.spawn.x + sx*0.05, y + (f ? h : hh)/2, p.spawn.z + sz*0.05, w0 + 0.14, f ? h : hh, w0 + 0.14); if(!f){ kd(p, "box", C.granD, p.spawn.x + sx*0.05, 0.45, p.spawn.z + sz*0.05, w0 + 0.3, 0.9, w0 + 0.3); kd(p, "box", C.ivory, p.spawn.x + sx*0.05, hh - 0.3, p.spawn.z + sz*0.05, w0 + 0.3, 0.5, w0 + 0.3); kd(p, "ibox", C.granD, p.spawn.x + sx*0.06, 2.3, p.spawn.z + sz*0.06, w0 + 0.15, 0.16, w0 + 0.15); kd(p, "ibox", C.granD, p.spawn.x + sx*0.06, 3.5, p.spawn.z + sz*0.06, w0 + 0.15, 0.16, w0 + 0.15); var g0 = hw - w0; if(sx < 0) front(p, sz > 0 ? "z+" : "z-", -g0, g0, hw - 0.3, hh - 0.5); if(sz < 0) front(p, sx > 0 ? "x+" : "x-", -g0, g0, hw - 0.3, hh - 0.5); } else if(v !== "glass") for(i = 0; i < 3; i++) kd(p, "ibox", A.t, p.spawn.x + sx*0.08, y + 0.6 + i*1.7, p.spawn.z + sz*0.08, w0 + 0.16, 0.5, w0 + 0.16); });
      s.walls.forEach(function(w){ var L = len(w);
        onF(w, "box", A.c, 0, dk/2, L + 0.04, h, 0.07); [-1, 1].forEach(function(e){ onF(w, "box", A.t, e*L*0.25, 0, L*0.36, hh*0.66, 0.08, 0.05); onF(w, "box", (f + e + (P.seed || 0) + 8) % 3 ? C.glass : C.lit, e*L*0.25, -0.04, L*0.27, hh*0.56, 0.06, 0.11); onF(w, "ibox", A.t, e*L*0.25, hh*0.08, L*0.27, 0.1, 0.07, 0.13); }); });
      s.panes.forEach(function(p){ var L = len(p); onF(p, "box", f % 2 ? C.glass : C.glassL, 0, 0, L, hh, 0.03); for(i = 1; i < 4; i++) onF(p, "ibox", C.ruby, -L/2 + i*L/4, 0, 0.16, hh, 0.16, 0.01); onF(p, "ibox", C.rubyD, 0, -hh/2 + 0.4, L, 0.44, 0.12, 0.01); });
      s.decks.forEach(function(d){ kd(d, "box", f === ns ? C.gold : v === "glass" ? C.gold : A.t, 0, y + h - 0.2, 0, 2*hw + (f === ns ? 0.5 : 0.2), f === ns ? 0.5 : 0.3, 2*hw + (f === ns ? 0.5 : 0.2)); });
      y += h; }
    var rb = mem("g7uShin", 0, y + 0.4, 0, 2*hw - 1.4, 0.8, 2*hw - 1.4, ns + 1, null, null, C.goldD); kd(rb, "box", A.c, 0, y + 0.45, 0, 2*hw - 0.3, 0.9, 2*hw - 0.3); kd(rb, "cone", C.gold, 0, y + 2.5, 0, 2*hw - 0.1, 3.3, 2*hw - 0.1); kd(rb, "sph", C.ruby, 0, y + 4.4, 0, 0.9, 0.9, 0.9);
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    return { w:2*hw + 1, d:2*hw + 1 };
  };
})();
