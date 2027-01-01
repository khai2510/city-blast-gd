// K98-oldtown.js (U-301, L98): g7uQuarter98 = an old-town quarter: four different narrow houses back to back (2 x 2) as one body group on a shared
// 3 x 3 grid of brick piers. Every house has its own storeys (P.h), colours (P.c wall, P.t trim, P.r roof) and style (P.st): "tim" timber frame
// over a brick ground storey, "step" stepped brick gable, "tile" tiled gable, "hip" hipped roof, "flat" cornice and roof garden.
// House index q = a + 2*b: a 0 / 1 = x- / x+, b 0 / 1 = z- / z+.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K98: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, mem = H.mem, kq = H.kq;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] }, FS = ["z+", "x+", "z-", "x-"];
  var C = { stone:0xCDBFA8, stoneD:0xA39682, glass:0x46555A, glassL:0x8FA6A8, lit:0xFFDF9A, white:0xFFF7E8, beam:0x6B4630, leaf:0x6AA457, chim:0xA4553D, flag:[0xC8553D, 0xE3A93B, 0x7C9C6B, 0xB5655A] };
  function onF(b, g, c, u, v, w, h, t, off, rz){ var n = FN[b.a1face], X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2, x = b.spawn.x + (X ? n[0]*d : u), z = b.spawn.z + (X ? u : n[1]*d);
    if(rz) kq(b, g, c, x, b.spawn.y + v, z, X ? t : w, h, X ? w : t, 0, X ? (n[0] > 0 ? -rz : -rz) : 0, X ? 0 : rz); else kd(b, g, c, x, b.spawn.y + v, z, X ? t : w, h, X ? w : t); }
  V5_PARTS.g7uQuarter98 = function(P){
    var n0 = blocks.length, B = P.b || 5.0, pw1 = P.pw || 0.95, pw = pw1, gp = P.gp || pw1, dk = 0.4, fh = P.fh || 4.2, gh = P.gh || 4.6, hs = P.h, N = Math.max.apply(null, hs), cs = P.c, ts = P.t, rs = P.r, st = P.st, y = 0, f, i, j, q, k;
    function hq(a, b){ return a < 0 || a > 1 || b < 0 || b > 1 ? 0 : hs[a + 2*b]; }
    function pos(i, j, f){ var L = hq(i - 1, j - 1) > f || hq(i - 1, j) > f, R = hq(i, j - 1) > f || hq(i, j) > f, D = hq(i - 1, j - 1) > f || hq(i, j - 1) > f, U = hq(i - 1, j) > f || hq(i, j) > f; if(!L && !R) return null; var e = L && R ? 0 : R ? 1 : -1, g = D && U ? 0 : U ? 1 : -1; return { x:-B + i*B + e*pw/2, z:-B + j*B + g*pw/2, e:e, g:g }; }
    var base = addBlock(0, -0.25, 0, 2*B + 0.7, 0.5, 2*B + 0.7, "base", {anchor:true}); kd(base, "box", C.stone, 0, 0.1, 0, 2*B + 0.6, 0.2, 2*B + 0.6);
    if(P.sq){ var X0 = P.sq[0], Z0 = P.sq[1], r;                                                                                     // the market square in front of this quarter: paving, a low round basin
      kd(base, "box", 0xE6D6B8, X0, 0.05, Z0, 9.6, 0.1, 9.6); for(r = 0; r < 3; r++) kd(base, "cyl", r % 2 ? 0xE6D6B8 : 0xCDB892, X0, 0.11 + r*0.02, Z0, 8.2 - r*2.0, 0.04, 8.2 - r*2.0);
      kd(base, "cyl", C.stone, X0, 0.45, Z0, 3.0, 0.7, 3.0); kd(base, "cyl", 0x9CCBC4, X0, 0.8, Z0, 2.5, 0.08, 2.5); kd(base, "cyl", C.stoneD, X0, 1.1, Z0, 0.5, 1.6, 0.5); kd(base, "cyl", C.stone, X0, 1.9, Z0, 1.3, 0.18, 1.3); kd(base, "sph", C.stone, X0, 2.25, Z0, 0.5, 0.5, 0.5); }
    function front(w, q, f){ var s = st[q], c = cs[q], t = ts[q], hh = 2*w.half[1], L = 2*Math.max(w.half[0], w.half[2]), bay = L + pw*0.9, top = f === hs[q] - 1, party = w.party, i, r;
      onF(w, "box", c, 0, dk/2, L + 0.06, hh + dk, 0.08, 0);
      if(party){ onF(w, "box", s === "tim" ? C.beam : C.chim, 0, -hh*0.1, L*0.5, 0.2, 0.06, 0.08); return; }                            // a bare party wall above the lower neighbour
      if(!f){ var A = C.flag[(q + (P.seed || 0)) % 4]; onF(w, "box", C.stone, 0, -hh*0.02, L + 0.04, hh, 0.07, 0.08); onF(w, "box", C.glass, L*0.12, -hh*0.12, L*0.62, hh*0.62, 0.06, 0.14); onF(w, "box", C.lit, L*0.12, -hh*0.02, L*0.56, hh*0.3, 0.05, 0.18); onF(w, "ibox", C.white, L*0.12, -hh*0.12, 0.1, hh*0.62, 0.08, 0.18);
        onF(w, "box", C.beam, -L*0.34, -hh*0.1, L*0.2, hh*0.72, 0.08, 0.14); onF(w, "box", t, 0, hh*0.37, L*0.96, 0.5, 0.14, 0.12); onF(w, "box", c, 0, hh*0.37, L*0.6, 0.24, 0.06, 0.26);
        for(i = 0; i < 5; i++) onF(w, "ibox", i % 2 ? C.white : A, L*0.12 + (i - 2)*L*0.13, hh*0.23, L*0.13, 0.12, 0.95, 0.12); return; }
      if(s === "tim"){ onF(w, "box", C.beam, 0, -hh/2 + 0.14, bay, 0.3, 0.12, 0.08); onF(w, "box", C.beam, 0, hh/2 - 0.02, bay, 0.3, 0.12, 0.08); [-1, 0, 1].forEach(function(k){ onF(w, "ibox", C.beam, k*(L/2 - 0.06), 0, 0.22, hh, 0.1, 0.08); });
        [-1, 1].forEach(function(k){ onF(w, "ibox", C.beam, k*L*0.25, -hh*0.3, 0.16, L*0.34, 0.08, 0.08, k*(f % 2 ? 0.9 : -0.9)); onF(w, "box", C.white, k*L*0.25, hh*0.13, L*0.27, hh*0.4, 0.06, 0.08); onF(w, "box", (f*3 + q + k + (P.seed || 0) + 9) % 4 ? C.glass : C.lit, k*L*0.25, hh*0.13, L*0.21, hh*0.34, 0.05, 0.13); onF(w, "ibox", C.white, k*L*0.25, hh*0.13, 0.07, hh*0.34, 0.07, 0.15); });
        if(f % 2) onF(w, "ibush", C.leaf, 0, -hh*0.1, L*0.8, 0.36, 0.36, 0.1); return; }
      var nw = s === "flat" ? 3 : 2; for(i = 0; i < nw; i++){ var u = (i - (nw - 1)/2)*L/nw*1.02, ww = nw === 3 ? L*0.22 : L*0.27, on = (f*3 + i*2 + q + (P.seed || 0)) % 5 === 0, sh = s === "hip" || s === "tile";
        onF(w, "box", t, u, 0.0, ww + 0.3, hh*0.62, 0.08, 0.07); onF(w, "box", on ? C.lit : C.glass, u, -0.04, ww, hh*0.52, 0.06, 0.13); onF(w, "ibox", t, u, -0.04, 0.08, hh*0.52, 0.08, 0.15); onF(w, "ibox", t, u, hh*0.06, ww, 0.08, 0.08, 0.15);
        if(sh) [-1, 1].forEach(function(k){ onF(w, "ibox", s === "hip" ? 0x6F8F74 : 0x8A5A45, u + k*(ww/2 + 0.3), -0.04, 0.3, hh*0.56, 0.06, 0.12); });
        if(s === "step") onF(w, "box", C.white, u, hh*0.36, ww + 0.4, 0.22, 0.12, 0.08); if((f + i + q) % 2 === 0 && s !== "step") onF(w, "ibush", C.leaf, u, -hh*0.31, ww + 0.3, 0.34, 0.36, 0.1); }
      onF(w, "box", t, 0, hh/2 + dk*0.3, bay, top ? 0.5 : 0.2, top ? 0.36 : 0.16, 0.04); if(s === "step") [-1, 1].forEach(function(k){ onF(w, "box", C.white, 0, k*hh*0.44, L, 0.12, 0.06, 0.08); }); }
    for(f = 0; f < N; f++){ var h = f ? fh : gh, hh = h - dk; pw = f ? pw1 : gp;      // ground piers may be thicker (P.gp)
      for(i = 0; i < 3; i++) for(j = 0; j < 3; j++){ var o = pos(i, j, f); if(!o) continue; var ad = [], tim = f > 0; [[i - 1, j - 1], [i, j - 1], [i - 1, j], [i, j]].forEach(function(z){ if(hq(z[0], z[1]) > f){ ad.push(z); if(st[z[0] + 2*z[1]] !== "tim") tim = false; } });
        var p = mem(tim ? "wpost" : "bk", o.x, y + hh/2, o.z, pw, hh, pw, f, i, j, cs[ad[0][0] + 2*ad[0][1]]); p.a1x = o.x; p.a1z = o.z;
        if(ad.length < 4) ad.forEach(function(z){ var qq = z[0] + 2*z[1], x0 = o.e ? o.x - pw/2 : z[0] < i ? o.x - pw/2 : o.x, x1 = o.e ? o.x + pw/2 : z[0] < i ? o.x : o.x + pw/2, z0 = o.g ? o.z - pw/2 : z[1] < j ? o.z - pw/2 : o.z, z1 = o.g ? o.z + pw/2 : z[1] < j ? o.z : o.z + pw/2;
          if(i === 0) x0 -= 0.06; if(i === 2) x1 += 0.06; if(j === 0) z0 -= 0.06; if(j === 2) z1 += 0.06; if(o.e && i === 1){ x0 -= 0.05; x1 += 0.05; } if(o.g && j === 1){ z0 -= 0.05; z1 += 0.05; }
          kd(p, "box", f ? (st[qq] === "tim" ? C.beam : cs[qq]) : C.stone, (x0 + x1)/2, y + (f || P.gp ? h : hh)/2, (z0 + z1)/2, x1 - x0, f || P.gp ? h : hh, z1 - z0);
          if(!f) kd(p, "box", C.stoneD, (x0 + x1)/2, 0.4, (z0 + z1)/2, x1 - x0 + 0.14, 0.8, z1 - z0 + 0.14);
          if(!f && P.gp){ kd(p, "box", C.stoneD, (x0 + x1)/2, hh - 0.24, (z0 + z1)/2, x1 - x0 + 0.18, 0.46, z1 - z0 + 0.18); [1.35, 2.15, 2.95].forEach(function(v){ kd(p, "ibox", C.stoneD, (x0 + x1)/2, v, (z0 + z1)/2, x1 - x0 + 0.05, 0.09, z1 - z0 + 0.05); }); } }); }      // rusticated stone piers
      for(q = 0; q < 4; q++){ if(hs[q] <= f) continue; var a = q % 2, b = q >> 1, cx = (a - 0.5)*B, cz = (b - 0.5)*B, T = st[q] === "tim" && f > 0;
        FS.forEach(function(F){ var n = FN[F]; if(hq(a + n[0], b + n[1]) > f) return; var X = !!n[0], pl = X ? a + (n[0] > 0 ? 1 : 0) : b + (n[1] > 0 ? 1 : 0), p0 = X ? pos(pl, b, f) : pos(a, pl, f), p1 = X ? pos(pl, b + 1, f) : pos(a + 1, pl, f), lo = (X ? p0.z : p0.x) + pw/2 + 0.02, hi = (X ? p1.z : p1.x) - pw/2 - 0.02, s = X ? n[0] : n[1], d = -B + pl*B - s*0.15, L = hi - lo;
          var w = mem(T ? "wwall" : "bkw", X ? d : (lo + hi)/2, y + (hh - 0.05)/2, X ? (lo + hi)/2 : d, X ? 0.26 : L, hh - 0.05, X ? L : 0.26, f, null, null, cs[q]); w.a1face = F; w.party = pl === 1; front(w, q, f); });
        var dd = mem(T ? "mdW" : "mdB", cx, y + hh + dk/2, cz, B - 0.04, dk, B - 0.04, f, null, null, C.stoneD); if(f === hs[q] - 1) kd(dd, "box", ts[q], cx, y + h - 0.14, cz, B + 0.16, 0.3, B + 0.16); }
      y += h; }
    hs.forEach(function(n, q){ var a = q % 2, b = q >> 1, x = (a - 0.5)*B, z = (b - 0.5)*B, yr = gh + (n - 1)*fh, s = st[q], c = cs[q], t = ts[q], ro = rs[q], rh = s === "flat" ? 0.9 : P.rh && P.rh[q] || 3.2, ax = P.ax && P.ax[q] || 0, i, sg;      // ax 0: ridge along z (gable on z+/z-), 1: ridge along x
      var rb = mem("g7uShin", x, yr + 0.35, z, B - 1.8, 0.7, B - 1.8, n, null, null, C.stoneD);
      if(s === "flat"){ [-1, 1].forEach(function(k){ kd(rb, "box", c, x + k*(B/2 - 0.14), yr + 0.45, z, 0.3, 0.9, B - 0.02); kd(rb, "box", c, x, yr + 0.45, z + k*(B/2 - 0.14), B - 0.02, 0.9, 0.3); kd(rb, "box", t, x + k*(B/2 - 0.12), yr + 0.96, z, 0.44, 0.16, B + 0.12); kd(rb, "box", t, x, yr + 0.96, z + k*(B/2 - 0.12), B + 0.12, 0.16, 0.44); });
        kd(rb, "box", 0xD8C49C, x, yr + 0.72, z, B - 0.6, 0.08, B - 0.6); [[-1, -1], [1, -1], [0, 1]].forEach(function(k){ kd(rb, "box", C.chim, x + k[0]*1.1, yr + 1.0, z + k[1]*1.1, 1.0, 0.5, 1.0); kd(rb, "ibush", C.leaf, x + k[0]*1.1, yr + 1.6, z + k[1]*1.1, 1.3, 1.1, 1.3); }); return; }
      if(s === "hip"){ kd(rb, "box", t, x, yr + 0.12, z, B + 0.5, 0.26, B + 0.5); kd(rb, "cone", ro, x, yr + 0.24 + rh/2, z, B + 0.4, rh, B + 0.4); kd(rb, "sph", 0xE0B04C, x, yr + rh + 0.4, z, 0.5, 0.5, 0.5); [-1, 1].forEach(function(k){ kd(rb, "box", c, x + k*B*0.27, yr + 0.9, z, 1.2, 1.3, 1.1); kd(rb, "box", C.glass, x + k*(B*0.27 + 0.6), yr + 0.95, z, 0.06, 0.8, 0.7); kd(rb, "box", c, x, yr + 0.9, z + k*B*0.27, 1.1, 1.3, 1.2); kd(rb, "box", C.glass, x, yr + 0.95, z + k*(B*0.27 + 0.6), 0.7, 0.8, 0.06); }); return; }
      // gabled roofs: two tiled slopes and a gable wall at both ends
      var sl = Math.atan2(rh, B/2), pl = Math.hypot(rh, B/2) + 0.25; [-1, 1].forEach(function(k){ if(ax) kq(rb, "box", ro, x, yr + rh/2 + 0.08, z + k*B/4, B - (s === "step" ? 0.5 : -0.3), 0.2, pl, 0, k*sl, 0); else kq(rb, "box", ro, x + k*B/4, yr + rh/2 + 0.08, z, pl, 0.2, B - (s === "step" ? 0.5 : -0.3), 0, 0, -k*sl); });
      [-1, 1].forEach(function(k){ var e = k*(B/2 - 0.16), m = s === "step" ? 5 : 8; for(i = 0; i < m; i++){ var hi = (rh + (s === "step" ? 0.7 : -0.1))/m, wi = (B - 0.04)*(s === "step" ? 1 - i*0.2 : 1 - (i + 0.5)/m); if(ax) kd(rb, "box", s === "tim" && i % 3 === 2 ? C.beam : c, x + e, yr + (i + 0.5)*hi, z, 0.34, hi + 0.02, wi); else kd(rb, "box", s === "tim" && i % 3 === 2 ? C.beam : c, x, yr + (i + 0.5)*hi, z + e, wi, hi + 0.02, 0.34);
          if(s === "step"){ if(ax) kd(rb, "box", C.white, x + e, yr + (i + 1)*hi, z, 0.46, 0.16, wi + 0.12); else kd(rb, "box", C.white, x, yr + (i + 1)*hi, z + e, wi + 0.12, 0.16, 0.46); } }
        var gx = ax ? x + k*(B/2 + 0.03) : x, gz = ax ? z : z + k*(B/2 + 0.03); kd(rb, "box", C.white, gx, yr + rh*0.34, gz, ax ? 0.08 : 1.1, 1.3, ax ? 1.1 : 0.08); kd(rb, "box", q % 2 ? C.lit : C.glass, gx + (ax ? k*0.03 : 0), yr + rh*0.34, gz + (ax ? 0 : k*0.03), ax ? 0.08 : 0.76, 0.98, ax ? 0.76 : 0.08); });
      kd(rb, "box", C.chim, x + (ax ? B*0.24 : -B*0.22), yr + rh*0.72, z - B*0.2, 0.8, rh*0.9, 0.8); kd(rb, "box", C.white, x + (ax ? B*0.24 : -B*0.22), yr + rh*1.18, z - B*0.2, 1.0, 0.18, 1.0); });
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    return { w:2*B + 1, d:2*B + 1 };
  };
})();
