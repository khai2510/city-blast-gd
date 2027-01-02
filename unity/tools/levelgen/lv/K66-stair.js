// K66-stair.js (U-301, L66; needs K63-tower.js): g7uStair66 = one hotel stepping down in four terraces along x, highest at x-. All four steps
// are one tied concrete body on a two-sided row of ground columns, so it only goes over when the columns under its heavy end are gone:
// the weight sits 3 m left of the middle. Columns in P.nc rows along x, two per row: thick ones under the tall end, slim ones elsewhere.
(function(){
  var H = A1.h, T = H && H.t63, kd = l6KdAdd, mem = H.mem, kq = H.kq; if(!T){ console.error("K66: K63-tower.js missing"); return; }
  V5_PARTS.g7uStair66 = function(P){
    var n0 = blocks.length, W = P.w || 6, hz = P.hz || 4.5, gh = P.gh || 7.5, sh = P.sh || 6.75, N = P.n || [8, 6, 4, 2], m = N.length, hx = m*W/2, nc = P.nc || 5, cw = P.cw || 1.25, k = P.k || 2, i, j, s, e, dk = 1.0, ch = gh - dk,
      C = Object.assign({ body:0xFBF3E2, bodyD:0xE3D6BC, rail:0xFFFFFF, glass:0x5F9A98, glassD:0x467977, lit:0xFFE0A0, acc:0xE9785C, pool:0x63C7B2, leaf:0x6E9E5A, wood:0xC98B4B, stone:0xC2AF92, stoneD:0x9C8A70 }, P.pal || {});
    var base = T.slab(2*hx + 1.4, 2*hz + 1.4, 0, 0, C.bodyD), cols = [];
    // the first P.nt rows, under the tall end, are thick stone-banded columns (P.ct wide, P.kt TNT each); the others are slim (P.cw, P.k TNT)
    var nt = P.nt || 0, ct = P.ct || 1.5, x0 = -hx + (nt ? ct : cw)/2 + 0.2, x1 = hx - cw/2 - 0.2;
    for(i = 0; i < nc; i++) [1, -1].forEach(function(q){ var fat = i < nt, w = fat ? ct : cw, x = x0 + i*(x1 - x0)/(nc - 1), p = T.pier("concrete", x, q*(hz - w/2 - 0.2 + (fat ? P.fz || 0 : 0)), w, w, 0, ch, 0, fat ? C.stone : C.body, fat ? P.kt || 3 : k); cols.push(p); p.gi = i; p.gj = q > 0 ? 1 : 0;
      if(fat) for(e = 0; e < 5; e++) kd(p, "ibox", C.stoneD, x, 1.5 + e*(ch - 2.2)/4.2, p.spawn.z, w + 0.1, 0.16, w + 0.1);
      kd(p, "box", fat ? C.stoneD : C.acc, x, 0.4, p.spawn.z, w + (fat ? 0.5 : 0.24), 0.8, w + (fat ? 0.5 : 0.24)); kd(p, "box", C.bodyD, x, ch - 0.25, p.spawn.z, w + 0.3, 0.5, w + 0.3); });
    // P.lift = [x, size, TNT]: the lift shaft under the low end, a thick core in the middle of the hall: the slim columns round it can go and the low end still stands
    if(P.lift){ var q0 = P.lift, w0 = q0[1], lp = T.pier("concrete", q0[0], 0, w0, w0, 0, ch, 0, C.stone, q0[2]); for(e = 0; e < 4; e++) kd(lp, "ibox", C.stoneD, q0[0], 1.2 + e*(ch - 2)/3.2, 0, w0 + 0.08, 0.14, w0 + 0.08);
      kd(lp, "box", C.stoneD, q0[0], 0.35, 0, w0 + 0.4, 0.7, w0 + 0.4); kd(lp, "box", C.stoneD, q0[0], ch - 0.3, 0, w0 + 0.4, 0.6, w0 + 0.4); [1, -1].forEach(function(q){ kd(lp, "box", C.acc, q0[0], 1.5, q*(w0/2 + 0.04), w0*0.5, 3.0, 0.1); }); }
    for(i = 0; i < m; i++){ var cx = -hx + (i + 0.5)*W, d = T.deck(cx, ch, 0, W - 0.02, dk, 2*hz, 0, C.body); kd(d, "box", C.body, cx, ch + dk/2, 0, W + (i === 0 || i === m - 1 ? 0.2 : 0), dk + 0.02, 2*hz + 0.5);
      // the lobby behind the columns: glass, a warm light, a planter
      [1, -1].forEach(function(q){ kd(d, "box", C.glassD, cx, ch/2 + 0.1, q*(hz - 2.0), W - 0.1, ch - 0.3, 0.12); for(j = 0; j < 3; j++) kd(d, "box", C.rail, cx - W/2 + 0.3 + j*(W - 0.6)/2, ch/2 + 0.1, q*(hz - 1.94), 0.14, ch - 0.3, 0.14); }); kd(d, "box", C.lit, cx, ch - 0.5, 0, W*0.6, 0.2, 3.0); }
    // the steps
    var tops = [];
    for(i = 0; i < m; i++){ var c0 = -hx + (i + 0.5)*W, secs = T.shaft({ y0:gh, y1:gh + N[i]*sh, ns:N[i], hx:W/2, hz:hz, gx:1, gz:P.gz || 2, cx:c0, fl:1, col:C.body }), F = T.F(W/2, hz, c0, 0), yT = gh + N[i]*sh;
      secs.forEach(function(cs, n){ var y = cs.y, h = cs.h, nf = 2, fh = h/nf;
        F.forEach(function(f){ var open = !f.X || (f.n === "x+" && (i === m - 1 || n >= N[i + 1])) || (f.n === "x-" && i === 0); if(!open) return;
          T.on(cs, f, "box", C.body, 0, y + h/2, f.L, h, 0.08, 0);
          for(j = 0; j < nf; j++){ var yy = y + j*fh;
            if(f.X){ for(e = -1; e < 2; e++) T.on(cs, f, "box", (j + n + e + i) % 4 ? C.glass : C.lit, e*2.7, yy + fh*0.56, 1.5, fh*0.5, 0.1, 0.06); continue; }
            T.on(cs, f, "box", (j + n + i) % 5 === 3 ? C.lit : C.glass, 0, yy + fh*0.58, f.L - 0.5, fh*0.66, 0.1, 0.05);                                   // balcony doors
            T.on(cs, f, "box", C.body, 0, yy + 0.14, f.L - 0.06, 0.28, 1.1, 0); T.on(cs, f, "box", C.rail, 0, yy + 0.78, f.L - 0.06, 0.9, 0.12, 1.0);          // balcony slab + rail
            T.on(cs, f, "box", C.body, 0, yy + fh*0.5, 0.24, fh, 1.0, 0); if((j + n*2 + i) % 3 === 0) T.on(cs, f, "box", C.acc, f.L*0.24, yy + fh - 0.45, f.L*0.4, 0.5, 0.9, 0.1); } }); });   // party fin, an awning here and there
      var tc = secs[N[i] - 1], h0 = H.near(tc, c0, 0); tops.push(h0);
      // each terrace: a deck edge, loungers and a pool (teal, never the protected blue), umbrellas
      kd(h0, "box", C.rail, c0, yT + 0.3, 0, W + 0.3, 0.6, 2*hz + 0.6); kd(h0, "box", C.wood, c0, yT + 0.62, 0, W - 0.4, 0.08, 2*hz - 0.4);
      if(i){ kd(h0, "box", C.pool, c0 + 0.3, yT + 0.72, -1.2, W*0.55, 0.1, 3.4); kd(h0, "box", C.rail, c0 + 0.3, yT + 0.68, -1.2, W*0.55 + 0.4, 0.1, 3.8); kd(h0, "cyl", C.bodyD, c0, yT + 1.5, 2.6, 0.14, 1.8, 0.14); kd(h0, "cone", i % 2 ? C.acc : C.rail, c0, yT + 2.7, 2.6, 2.6, 0.8, 2.6); kd(h0, "ibush", C.leaf, c0 + W*0.3, yT + 1.1, 3.4, 1.2, 1.0, 1.2); }
      else { kd(h0, "box", C.body, c0, yT + 2.0, -1.5, W*0.7, 3.0, 4.0); kd(h0, "box", C.acc, c0, yT + 3.7, -1.5, W*0.8, 0.4, 4.4); [-1, 1].forEach(function(q){ kd(h0, "box", C.bodyD, c0 + q*1.6, yT + 1.6, 3.2, 0.2, 2.2, 0.2); }); kd(h0, "box", C.acc, c0, yT + 2.9, 3.2, 4.0, 1.4, 0.24); } }   // plant room, an empty sign board
    T.bg(n0, P.bg); return { w:2*hx + 1, d:2*hz + 1 };
  };
})();
