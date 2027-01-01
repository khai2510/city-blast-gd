// K95-festival.js (U-301, L95): g7uFest95 = a row of festival blocks (brick frames, glazed fronts on the square side, flat terraces with
// canopies) standing shoulder to shoulder as one body group, along x (P.ax "x") or along z ("z"). P.h = storeys per block, P.c = front colours,
// P.hw half a block's width, P.hd half its depth, P.in = +1 / -1: the side of the square along the other axis.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K95: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, mem = H.mem;
  var C = { white:0xFFF9EC, glass:0x3D5560, glassL:0x8FB0B8, stone:0xCFC4AF, stoneD:0xA2967F, lit:0xFFE0A0, leaf:0x6AA457, dark:0x3F3A38, flag:[0xE4572E, 0xF3A712, 0x76B041, 0xD95D8C, 0xFFF9EC] };
  V5_PARTS.g7uFest95 = function(P){
    var n0 = blocks.length, X = P.ax !== "z", hw = P.hw || 2.4, hd = P.hd || 2.6, fh = P.fh || 5.0, dk = 0.4, pw0 = 0.9, pw = pw0, hs = P.h, n = hs.length, cs = P.c, IN = P["in"] || 1, N = Math.max.apply(null, hs), HU = n*hw, f, k, i, y = 0;
    // u along the row, v toward the square (v > 0 = the square side)
    function B(key, u, yy, v, su, sy, sv, fl, tint){ return mem(key, X ? u : IN*v, yy, X ? IN*v : u, X ? su : sv, sy, X ? sv : su, fl, null, null, tint); }
    function K(h, g, c, u, yy, v, su, sy, sv){ kd(h, g, c, X ? u : IN*v, yy, X ? IN*v : u, X ? su : sv, sy, X ? sv : su); }
    var base = addBlock(0, -0.25, 0, X ? 2*HU + 0.5 : 2*hd + 1.0, 0.5, X ? 2*hd + 1.0 : 2*HU + 0.5, "base", {anchor:true}); K(base, "box", C.stone, 0, 0.1, 0, 2*HU + 0.4, 0.2, 2*hd + 0.9);
    var u0 = function(h){ return -HU + (2*h + 1)*hw; }, hOf = function(u){ return Math.max(0, Math.min(n - 1, Math.floor((u + HU)/(2*hw)))); };
    for(f = 0; f < N; f++){ var hh = fh - dk; pw = f ? pw0 : P.gp || pw0;
      for(k = 0; k <= n; k++){ var L = k > 0 && hs[k - 1] > f, R = k < n && hs[k] > f; if(!L && !R) continue; var e = L && R ? 0 : R ? 1 : -1, pu = -HU + 2*hw*k + e*pw/2;     // one pier per joint, shared by both blocks
        [1, -1].forEach(function(s){ var p = B(!f && P.gm || "bk", pu, y + hh/2, s*(hd - pw/2), pw, hh, pw, f, cs[R ? k : k - 1]); p.a1x = X ? pu : IN*s*(hd - pw/2); p.a1z = X ? IN*s*(hd - pw/2) : pu;
          if(e){ K(p, "box", cs[R ? k : k - 1], pu, y + hh/2, s*(hd - pw/2 + 0.04), pw + 0.1, hh, pw + 0.08); K(p, "box", cs[R ? k : k - 1], -HU + 2*hw*k + e*0.17, y + hh/2, s*(hd - pw)/2, 0.36, hh, hd - pw + 0.16); }
          else { K(p, "box", cs[k - 1], pu - pw/4, y + hh/2, s*(hd - pw/2 + 0.04), pw/2, hh, pw + 0.08); K(p, "box", cs[k], pu + pw/4, y + hh/2, s*(hd - pw/2 + 0.04), pw/2, hh, pw + 0.08); K(p, "box", C.white, pu, y + hh/2, s*(hd - pw/2 + 0.1), 0.2, hh, pw + 0.06); }
          if(!f) K(p, "box", C.stoneD, pu, 0.4, s*(hd - pw/2 + 0.06), pw + (P.gm ? 0.44 : 0.2), P.gm ? 1.0 : 0.8, pw + (P.gm ? 0.4 : 0.16));
          if(!f && P.gm){ K(p, "box", C.stone, pu, hh/2, s*(hd - pw/2 + 0.06), pw + 0.18, hh, pw + 0.18); K(p, "box", C.stoneD, pu, hh - 0.25, s*(hd - pw/2 + 0.06), pw + 0.4, 0.5, pw + 0.4); for(i = 0; i < 3; i++) K(p, "ibox", C.stoneD, pu, 1.6 + i*0.9, s*(hd - pw/2 + 0.06), pw + 0.22, 0.1, pw + 0.22); } }); }      // rusticated stone piers (P.gm)
      for(k = 0; k < n; k++){ if(hs[k] <= f) continue; var c = cs[k], top = f === hs[k] - 1, uL = -HU + 2*hw*k + (k > 0 && hs[k - 1] > f ? pw/2 : pw) + 0.02, uR = -HU + 2*hw*(k + 1) - (k < n - 1 && hs[k + 1] > f ? pw/2 : pw) - 0.02, um = (uL + uR)/2, w = uR - uL;
        var d = B("mdB", u0(k), y + hh + dk/2, 0, 2*hw - 0.04, dk, 2*hd - 0.06, f); d.tint = C.stone; K(d, "box", C.white, u0(k), y + fh - 0.16, 0, 2*hw + 0.06, 0.34, 2*hd + 0.3);
        var g = B("mglass", um, y + (hh - 0.05)/2, hd - 0.08, w, hh - 0.05, 0.1, f), zg = hd - 0.02;                                                  // the glazed front on the square
        K(g, "box", f === 0 ? C.glass : (f + k) % 2 ? C.glass : C.glassL, um, y + hh/2, zg, w, hh - 0.06, 0.04); for(i = 1; i < 3; i++) K(g, "ibox", C.white, uL + i*w/3, y + hh/2, zg + 0.04, 0.1, hh - 0.06, 0.1); K(g, "ibox", C.white, um, y + hh*0.64, zg + 0.04, w, 0.12, 0.1);
        if((f*2 + k + (P.seed || 0)) % 3 === 0) K(g, "lit", C.lit, um, y + hh*0.34, zg + 0.03, w - 0.2, hh*0.5, 0.03);
        if(f) K(g, "ibox", c, um, y + 0.3, zg + 0.24, w, 0.5, 0.5); if(f && (f + k) % 2) K(g, "ibush", C.leaf, um, y + 0.68, zg + 0.26, w*0.86, 0.42, 0.42);                       // planter balconies
        if(!f) for(i = 0; i < 6; i++) K(g, "ibox", i % 2 ? C.white : C.flag[k % 4], uL + (i + 0.5)*w/6, y + hh*0.8, zg + 0.62, w/6, 0.12, 1.2);                                            // striped canopy over the shop
        var b = B("bkw", um, y + (hh - 0.05)/2, -(hd - 0.15), w, hh - 0.05, 0.26, f, c), zb = -(hd + 0.02); K(b, "box", c, um, y + hh/2, zb, w + 0.02, hh, 0.08); [-1, 1].forEach(function(s){ K(b, "box", C.white, um + s*w*0.25, y + hh*0.52, zb - 0.04, w*0.3, hh*0.5, 0.08); K(b, "box", (f*3 + k + s) % 4 === 0 ? C.lit : C.glass, um + s*w*0.25, y + hh*0.52, zb - 0.08, w*0.22, hh*0.42, 0.06); });
        if(top){ var yr = y + fh, rb = B("g7uShin", u0(k), yr + 0.35, 0, 2*hw - 1.4, 0.7, 2*hd - 1.4, f + 1, C.stoneD); [[1, 0], [-1, 0]].forEach(function(s){ K(rb, "box", c, u0(k), yr + 0.4, s[0]*(hd - 0.15), 2*hw - 0.04, 0.8, 0.3); K(rb, "box", c, u0(k) + s[0]*(hw - 0.17), yr + 0.4, 0, 0.3, 0.8, 2*hd - 0.1); }); K(rb, "box", 0xD9C8A4, u0(k), yr + 0.74, 0, 2*hw - 0.7, 0.08, 2*hd - 0.7);
          if(k % 2 === 0){ var tw = hw*1.3, ty = yr + 2.7; [[-1, -1], [1, -1], [-1, 1], [1, 1]].forEach(function(s){ K(rb, "ibox", C.white, u0(k) + s[0]*tw*0.5, yr + 1.5, s[1]*tw*0.5, 0.16, 2.4, 0.16); }); K(rb, "cone", C.flag[(k/2 + (P.seed || 0)) % 4], u0(k), ty + 0.7, 0, tw + 0.9, 1.5, tw + 0.9); K(rb, "sph", C.flag[1], u0(k), ty + 1.6, 0, 0.4, 0.4, 0.4); }   // a festival marquee
          else { for(i = 0; i < 3; i++) K(rb, "ibush", i % 2 ? C.leaf : 0x86BA6B, u0(k) - hw*0.5 + i*hw*0.5, yr + 1.15, -hd*0.35, 1.1, 1.0, 1.1); K(rb, "box", C.white, u0(k), yr + 2.6, hd*0.4, 2*hw - 1.0, 0.14, 1.9); [-1, 1].forEach(function(s){ K(rb, "ibox", C.white, u0(k) + s*(hw - 0.7), yr + 1.6, hd*0.4, 0.16, 1.9, 0.16); }); } } }
      y += fh; }
    // light strings under the first floor all along the front
    for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = P.bg;
    return { w:X ? 2*HU + 1 : 2*hd + 1.4, d:X ? 2*hd + 1.4 : 2*HU + 1 };
  };
})();
