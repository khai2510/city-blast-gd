// K91-confetti.js (U-301, L91): g7uConfetti91 = a terrace of painted town houses sharing party walls (one body group): brick piers, brick
// street walls (z+ / z-) as bodies, party and end walls as decor on the piers, a light roof body per house behind a shaped gable.
// P.h = storeys per house (left to right), P.c / P.t = wall / trim colours, P.gab = step | bell | tri | mans, P.hw = half a house width.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K91: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
    kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  var C = { white:0xFFFBF0, glass:0x3F5563, glassL:0x86A3AF, stone:0xD3C9B6, stoneD:0xA99F8D, dark:0x4A3328, slate:0x6B727E, slateD:0x4E5560, lit:0xFFDf9A, leaf:0x5F9E52, flag:[0xE8604C, 0xF6C044, 0x6DBE8E, 0xF48FA6, 0xFFFBF0] };
  V5_PARTS.g7uConfetti91 = function(P){
    var n0 = blocks.length, hw = P.hw || 2.0, hz = P.hz || 2.5, fh = P.fh || 5.0, dk = 0.4, pw = P.pw || 0.9, hs = P.h || [4, 3], n = hs.length, cs = P.c, ts = P.t || hs.map(function(){ return C.white; }), gb = P.gab || ["step", "bell"], N = Math.max.apply(null, hs), HX = n*hw, f, k, y = 0;
    var base = addBlock(0, -0.25, 0, 2*HX + 0.5, 0.5, 2*hz + 0.9, "base", {anchor:true}); kd(base, "box", C.stone, 0, 0.1, 0, 2*HX + 0.4, 0.2, 2*hz + 0.8);
    var hOf = function(x){ return Math.max(0, Math.min(n - 1, Math.floor((x + HX)/(2*hw)))); }, hx0 = function(h){ return -HX + (2*h + 1)*hw; };     // house index at x / centre x of house h
    function front(w, h, f){ var c = cs[h], t = ts[h], hh = 2*w.half[1], L = 2*Math.max(w.half[0], w.half[2]), fr = w.a1face === "z+", bay = L + pw, top = f === hs[h] - 1, i, r;
      onF(w, "box", c, 0, 0, bay - 0.06, hh + 0.02, 0.1, 0.02);                                                                                // the painted front, over the piers' inner halves
      if(f === 0){ onF(w, "box", P.door && P.door[h] || C.dark, -L*0.3, -hh*0.1, L*0.3, hh*0.74, 0.1, 0.1); onF(w, "box", C.glassL, -L*0.3, hh*0.2, L*0.2, hh*0.1, 0.1, 0.14);
        onF(w, "box", t, L*0.2, -hh*0.04, L*0.62, hh*0.66, 0.08, 0.1); onF(w, "box", C.glass, L*0.2, -hh*0.03, L*0.54, hh*0.56, 0.1, 0.12); onF(w, "ibox", t, L*0.2, -hh*0.03, 0.07, hh*0.56, 0.12, 0.13);
        onF(w, "box", t, 0, hh*0.44, bay + 0.02, 0.36, 0.3, 0.06);
        if(fr) for(i = 0; i < 5; i++) kq(w, "box", i % 2 ? C.white : P.awn && P.awn[h] || 0xE8604C, w.spawn.x + L*0.2 + (i - 2)*(L*0.72)/5, w.spawn.y + hh*0.325, w.spawn.z + w.half[2] + 0.62, L*0.72/5, 0.1, 1.15, 0, 0.42, 0);
        return; }
      for(r = 0; r < (fr ? 2 : 1); r++){ var v = fr ? (r ? 0.23 : -0.24)*hh : 0; [-1, 1].forEach(function(s){ var u = s*L*0.27, ww = Math.min(0.92, L*0.36), wh = hh*(fr ? 0.28 : 0.5), lit = (f*3 + r*2 + (s > 0 ? 1 : 0) + (P.seed || 0) + h) % 5 === 0;
          onF(w, "box", t, u, v - 0.05, ww + 0.28, wh + 0.36, 0.1, 0.11); onF(w, "box", lit ? C.lit : C.glass, u, v, ww, wh, 0.08, 0.15); onF(w, "ibox", t, u, v, 0.07, wh, 0.1, 0.15);          // frame + sill, glass, mullion
          if(fr && r === 0 && (f + h + (P.seed || 0)) % 2) onF(w, "ibox", C.leaf, u, v - wh/2 + 0.02, ww + 0.26, 0.26, 0.26, 0.12); }); }
      onF(w, "box", t, 0, hh/2 - 0.1, bay + 0.02, top ? 0.42 : 0.2, top ? 0.34 : 0.18, 0.06);                                                   // string course / cornice
      if(fr && f === 1) for(i = 0; i < 7; i++){ var uu = (i - 3)*bay/7, sg = 0.34*(1 - Math.pow((i - 3)/3.5, 2)); onF(w, "prism", C.flag[(i + h*2) % 5], uu, hh*0.5 - 0.42 - sg, 0.3, -0.36, 0.05, 0.28); } }   // bunting under the first floor
    for(f = 0; f < N; f++){ var runs = [], r0 = -1; for(k = 0; k <= n; k++){ var on = k < n && hs[k] > f; if(on && r0 < 0) r0 = k; if(!on && r0 >= 0){ runs.push([r0, k - 1]); r0 = -1; } }
      runs.forEach(function(R){ var m = R[1] - R[0] + 1, cx = (hx0(R[0]) + hx0(R[1]))/2, xl = cx - m*hw, xr = cx + m*hw, hh = fh - dk;
        var st = H.boxSt({ y0:y, h:fh, cx:cx, hx:m*hw, hz:hz, nx:m + 1, nz:2, pw:pw, mw:pw, xs:Array.apply(null, {length:m + 1}).map(function(_, q){ return q === 0 ? -m*hw + pw/2 : q === m ? m*hw - pw/2 : -m*hw + 2*hw*q; }), fl:f, MT:api.mat("brick"), deck:"mdB",
          skin:{ "z+":"wall", "z-":"wall", def:"open" }, mat:"brick", wall:"bkw", split:[m, 1], dk:dk, tp:cs[R[0]], td:C.stone, tw:cs[R[0]] });
        st.piers.forEach(function(p){ var x = p.spawn.x, e = x - xl < pw ? -1 : xr - x < pw ? 1 : 0, sz = Math.sign(p.spawn.z), h = hOf(x + (e ? 0 : 0.01)), t = ts[h], c = cs[h];
          if(!e){ [-1, 1].forEach(function(q){ kd(p, "box", cs[hOf(x + q*0.1)], x + q*(pw/4 + 0.02), y + hh/2, p.spawn.z + sz*0.05, pw/2 + 0.02, hh, pw + 0.08); }); kd(p, "box", C.white, x, y + hh/2, p.spawn.z + sz*0.1, 0.22, hh, pw + 0.08); }      // the joint between two fronts
          else { kd(p, "box", c, x, y + hh/2, p.spawn.z + sz*0.05, pw + 0.1, hh, pw + 0.08); if(sz > 0) for(k = 0; k < 3; k++) kd(p, "ibox", t, x + e*0.04, y + 0.7 + k*(hh - 0.6)/2.7, p.spawn.z + 0.08, pw + 0.12, 0.55, pw + 0.12);                         // painted quoins (street side)
            kd(p, "box", c, (e < 0 ? xl : xr) - e*0.16, y + hh/2, sz*(hz - pw)/2, 0.34, hh, hz - pw + 0.02); } });                                                                  // end / party wall, half on each pier
        st.walls.forEach(function(w){ front(w, hOf(w.spawn.x), f); });
        st.decks.forEach(function(d){ var h = hOf(d.spawn.x); kd(d, "box", ts[h], hx0(h), y + fh - 0.18, 0, 2*hw + 0.1, 0.32, 2*hz + 0.3); }); });
      y += fh; }
    hs.forEach(function(_, h){ var yr = hs[h]*fh, rh = P.rh && P.rh[h] || 2.8, x = hx0(h), sd = h % 2 ? 1 : -1, c = cs[h], t = ts[h], g = gb[h], rb = mem("g7uShin", x, yr + rh*0.2, 0, g === "mans" ? 2*hw - 0.5 : hw*1.16, rh*0.4, 2*hz - 0.5, hs[h], null, null, C.slateD), roof = P.roof && P.roof[h] || C.slate;
      if(g === "mans"){ [1, -1].forEach(function(s){ kq(rb, "box", roof, x, yr + rh*0.42, s*(hz - 0.5), 2*hw - 0.06, rh*0.95, 0.2, 0, -s*0.32, 0); [-1, 1].forEach(function(e){ kd(rb, "box", t, x + e*hw*0.45, yr + rh*0.4, s*(hz - 0.28), 0.95, 1.35, 0.5); kd(rb, "box", C.glass, x + e*hw*0.45, yr + rh*0.4, s*(hz - 0.02), 0.62, 0.95, 0.06); kd(rb, "box", roof, x + e*hw*0.45, yr + rh*0.4 + 0.76, s*(hz - 0.3), 1.15, 0.18, 0.7); }); });
        kd(rb, "box", roof, x, yr + rh*0.45, 0, 2*hw - 0.08, rh*0.86, 2*hz - 1.5); kd(rb, "box", t, x, yr + rh*0.9, 0, 2*hw, 0.16, 2*hz - 1.3); }
      else { var sl = Math.atan2(rh, hw), pl = Math.hypot(rh, hw) + 0.2; [-1, 1].forEach(function(s){ kq(rb, "box", roof, x + s*hw/2, yr + rh/2 + 0.06, 0, pl, 0.18, 2*hz - 0.3, 0, 0, -s*sl); });
        [1, -1].forEach(function(s){ var z = s*(hz - 0.12), i;
          if(g === "step"){ for(i = 0; i < 4; i++){ var w1 = 2*hw*(1 - i*0.25) - 0.04, hh = (rh + 0.5)/4; kd(rb, "box", c, x, yr + hh*(i + 0.5), z, w1, hh + 0.04, 0.36); kd(rb, "box", t, x, yr + hh*(i + 1), z, w1 + 0.12, 0.14, 0.46); } kd(rb, "cyl", C.glass, x, yr + rh*0.45, z + s*0.17, 0.8, 0.06, 0.8, Math.PI/2, 0, 0); }
          else if(g === "bell"){ kd(rb, "box", c, x, yr + rh*0.25, z, 2*hw - 0.04, rh*0.5, 0.36); kd(rb, "box", c, x, yr + rh*0.62, z, hw*1.3, rh*0.5, 0.36); kd(rb, "cyl", c, x, yr + rh*0.86, z, hw*1.3, 0.36, hw*1.3, Math.PI/2, 0, 0); kd(rb, "cyl", t, x, yr + rh*0.72, z + s*0.05, 1.0, 0.36, 1.0, Math.PI/2, 0, 0); kd(rb, "cyl", C.glass, x, yr + rh*0.72, z + s*0.08, 0.7, 0.36, 0.7, Math.PI/2, 0, 0); [-1, 1].forEach(function(e){ kd(rb, "cyl", t, x + e*(hw - 0.42), yr + rh*0.5, z, 0.76, 0.42, 0.76, Math.PI/2, 0, 0); }); }
          else { var m = 7; for(i = 0; i < m; i++){ var wi = (2*hw - 0.1)*(1 - (i + 0.5)/m); kd(rb, "box", c, x, yr + (i + 0.5)*(rh + 0.3)/m, z, wi, (rh + 0.3)/m + 0.02, 0.36); } var L2 = Math.hypot(hw, rh + 0.3); [-1, 1].forEach(function(e){ kq(rb, "box", t, x + e*hw/2, yr + (rh + 0.3)/2 + 0.08, z, L2 + 0.1, 0.22, 0.5, 0, 0, -e*Math.atan2(rh + 0.3, hw)); });
            kd(rb, "cyl", t, x, yr + rh*0.4, z + s*0.05, 1.1, 0.36, 1.1, Math.PI/2, 0, 0); kd(rb, "cyl", C.glass, x, yr + rh*0.4, z + s*0.08, 0.76, 0.36, 0.76, Math.PI/2, 0, 0); } }); }
      kd(rb, "box", 0xB5563C, x + sd*hw*0.5, yr + rh*0.75, -hz*0.3, 0.7, rh*1.1, 0.9); kd(rb, "box", C.white, x + sd*hw*0.5, yr + rh*1.32, -hz*0.3, 0.9, 0.2, 1.1); });
    for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = P.bg;
    return { w:2*HX + 1, d:2*hz + 1 };
  };
})();
