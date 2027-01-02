// KT-keep.js (U-301, the Hard levels at 64 and 67): g7uKeep = an office tower or a low block with ONE section from foot to head (no open storey, no heavy top), a closed
// foot a little wider than the shaft, and steel piers that stand proud of set-back shutters so each can be seen and hit from the corner view. Two dresses:
//   P.dress "clay" = terracotta fins and cream floor bands, a lantern crown      "copper" = bronze glass, copper belts, a stepped copper hat
// P.hx half width (P.hz half depth for a slab, P.nz piers on its long side), P.foot half width of the foot over P.fs storeys, P.nn piers per side, P.ns storeys, P.gh / P.hs heights, P.pw foot pier size.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("KT: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  var PAL = { clay:{ col:0xC4623A, colD:0x8F4127, band:0xF1E4CC, bandD:0xD9C7A6, glass:0x33485A, glassL:0x4C6A80, lit:0xFFDF9A, pan:0xE6D8BF, panD:0xBBAA8C, base:0x6A6460, iron:0x3A3F46, ring:0xF0B23C, top:0xB5522F },
    copper:{ col:0x2F4A48, colD:0x1F3332, band:0xC9793C, bandD:0x9A5527, glass:0x5A4630, glassL:0x7A6142, lit:0xFFD27A, pan:0xC8CFC6, panD:0x97A39B, base:0x595F5C, iron:0x263230, ring:0xE08A45, top:0x4FA08A } };
  function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
    kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  // the shutters of the ground storey, set back by s behind the faces of the piers
  function shutters(st, rx, rz, nx, nz, w0, m0, hh, s){ var t = 0.26, i; hh -= 0.05;
    function bay(r, n, i){ var at = function(k){ return -r + w0/2 + k*(2*r - w0)/(n - 1); }; return [(i === 0 ? -r + w0 : at(i) + m0/2) + 0.02, (i === n - 2 ? r - w0 : at(i + 1) - m0/2) - 0.02]; }
    function put(f, x, z, lx, lz){ var w = mem("cpan", x, hh/2, z, lx, hh, lz, 0, null, null); w.a1face = f; st.walls.push(w); }
    for(i = 0; i < Math.max(nx, nz) - 1; i++){ var g, d;
      if(i < nx - 1){ g = bay(rx, nx, i); d = rz - t/2 - s; put("z+", (g[0] + g[1])/2, d, g[1] - g[0], t); put("z-", (g[0] + g[1])/2, -d, g[1] - g[0], t); }
      if(i < nz - 1){ g = bay(rz, nz, i); d = rx - t/2 - s; put("x+", d, (g[0] + g[1])/2, t, g[1] - g[0]); put("x-", -d, (g[0] + g[1])/2, t, g[1] - g[0]); } } }
  V5_PARTS.g7uKeep = function(P){
    var n0 = blocks.length, clay = P.dress !== "copper", C = Object.assign({}, PAL[clay ? "clay" : "copper"], P.pal || {}), hx = P.hx || 4.4, hz = P.hz || hx, foot = P.foot || hx + 1.2, dz = hz - hx, fs = P.fs || 2, gh = P.gh || 6.0, hs = P.hs || 5.6, ns = P.ns || 10, nn = P.nn || 3, nz = P.nz || nn, pw = P.pw || 1.5, dk = 0.5, seed = P.seed || 0, y = 0, f, k;
    var base = addBlock(0, -0.25, 0, 2*foot + 1.4, 0.5, 2*(foot + dz) + 1.4, "base", {anchor:true}); kd(base, "box", C.base, 0, 0.1, 0, 2*foot + 1.4, 0.2, 2*(foot + dz) + 1.4);
    for(f = 0; f < ns; f++){ var h = f ? hs : gh, hh = h - dk, r = f >= fs ? hx : foot - (foot - hx)*f/fs, w0 = f ? (f < fs ? 1.2 : 0.9) : pw, rz = r + dz, m0 = f ? (nn > 2 && f < fs ? 1.0 : 0.7) : pw*0.94, n = f < fs ? nn : 2;
      var st = H.boxSt({ y0:y, h:h, hx:r, hz:rz, nx:n, nz:f < fs || P.midAll ? nz : Math.max(2, nz - 2), pw:w0, mw:m0, fl:f, MT:api.mat("steel"), deck:"mdS", skin:f ? "glass" : "open", mat:"concrete", wall:"cpan", split:[2, 2], dk:dk }); if(!f) shutters(st, r, rz, nn, nz, w0, m0, hh, 0.3);
      st.piers.forEach(function(p){ var x = p.spawn.x, z = p.spawn.z, sx = Math.sign(Math.round(p.a1x*10)), sz = Math.sign(Math.round(p.a1z*10));
        if(!f){ kd(p, "box", P.slim ? C.pan : C.iron, x + sx*0.06, hh/2, z + sz*0.06, pw + 0.24, hh - 0.1, pw + 0.24); kd(p, "box", C.base, x + sx*0.06, 0.45, z + sz*0.06, pw + 0.6, 0.9, pw + 0.6);
          (P.slim ? [hh - 0.55] : [1.15, hh*0.5, hh - 0.55]).forEach(function(v){ kd(p, "box", C.ring, x + sx*0.06, v, z + sz*0.06, pw + 0.42, 0.26, pw + 0.42); }); return; }
        kd(p, "box", C.col, x + sx*0.05, y + h/2, z + sz*0.05, 2*p.half[0] + 0.2, h, 2*p.half[2] + 0.2); if(!clay && sx && sz) kd(p, "box", C.band, x + sx*0.12, y + h/2, z + sz*0.12, 2*p.half[0] - 0.3, h, 2*p.half[2] - 0.3); });
      st.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]), q; onF(w, "box", C.pan, 0, 0, L - 0.02, hh - 0.1, 0.08); for(q = 0; q < 5; q++) onF(w, "ibox", C.panD, 0, -hh/2 + 0.7 + q*0.62, L - 0.1, 0.14, 0.06, 0.08); onF(w, "box", C.glass, 0, hh/2 - 1.05, L - 0.3, 1.2, 0.05, 0.08); onF(w, "lit", C.lit, L*0.1, hh/2 - 1.05, L*0.5, 0.9, 0.03, 0.12); });
      st.panes.forEach(function(p){ var L = 2*Math.max(p.half[0], p.half[2]), q, m = clay ? Math.max(3, Math.round(L/1.25)) : Math.max(2, Math.round(L/2.2)), on = (f*3 + Math.round(p.spawn.x + 2*p.spawn.z) + seed*5 + 100) % 3 === 0;
        onF(p, "box", f % 2 ? C.glass : C.glassL, 0, 0, L, hh, 0.03); if(on) onF(p, "lit", C.lit, L*0.12, 0.2, L*0.5, hh*0.42, 0.02, 0.04);
        for(q = 1; q < m; q++) onF(p, clay ? "box" : "ibox", clay ? C.col : C.colD, -L/2 + q*L/m, 0, clay ? 0.34 : 0.1, hh, clay ? 0.3 : 0.1);
        if(clay) onF(p, "ibox", C.bandD, 0, -hh*0.32, L, 0.22, 0.12); else { onF(p, "ibox", C.band, 0, -hh/2 + 0.45, L, 0.9, 0.12); onF(p, "ibox", C.colD, 0, hh*0.16, L, 0.12, 0.1); } });
      st.decks.forEach(function(d){ var q = Math.sign(d.spawn.x), v = Math.sign(d.spawn.z), R = r + (f < fs ? 0.45 : clay ? 0.26 : 0.2), Z = R + dz; kd(d, "box", f < fs || f === ns - 1 ? C.bandD : C.band, q*R/2, y + h - 0.22, v*Z/2, R, f < fs ? 0.7 : 0.5, Z); });
      y += h; }
    // the crown: a light body, what stands on it is drawn
    var rb = mem("g7uShin", 0, y + 0.5, 0, 2*hx - 1.6, 1.0, 2*hz - 1.6, ns, null, null, C.iron), big = ns > 6, a = 2*hx - 1.2, c = P.ch || (big ? 4.2 : clay ? 2.0 : 3.4);
    if(clay){ kd(rb, "box", C.top, 0, y + 0.45, 0, a, 0.9, a); kd(rb, "lit", C.lit, 0, y + 0.9 + c*0.35, 0, a*0.62, c*0.7, a*0.62);
      [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(s){ kd(rb, "box", C.col, s[0]*a*0.33, y + 0.9 + c*0.35, s[1]*a*0.33, 0.55, c*0.7, 0.55); }); kd(rb, "box", C.band, 0, y + 1.0 + c*0.7, 0, a*0.8, 0.4, a*0.8); kd(rb, "box", C.top, 0, y + 1.5 + c*0.7, 0, a*0.5, 0.7, a*0.5); if(big) kd(rb, "box", C.ring, 0, y + 3.4 + c*0.7, 0, 0.3, 3.4, 0.3); }
    else { for(k = 0; k < (big ? 5 : 3); k++) kd(rb, "box", k % 2 ? C.band : C.top, 0, y + (k + 0.5)*c/5 + 0.1, 0, a*(1.08 - k*(big ? 0.2 : 0.26)), c/5 + 0.02, a*(1.08 - k*(big ? 0.2 : 0.26)) + 2*dz*(1 - k*0.12)); kd(rb, "sph", C.ring, 0, y + (big ? c + 0.6 : c*0.6 + 0.4), 0, 0.9, 0.9, 0.9); }
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    return { w:2*foot + 2, d:2*(foot + dz) + 2 }; };
})();
