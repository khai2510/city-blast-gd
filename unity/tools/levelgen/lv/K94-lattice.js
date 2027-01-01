// K94-lattice.js (U-301, L94): g7uLattice94 = an office tower inside an exposed steel lattice: painted corner columns and diagonal arms on
// every storey (diamonds over two storeys), dark glass behind them, a wide closed foot that steps in over the first storeys. P.nx / P.nz = piers
// per side of the foot (3 = a mid pier too). The arms and belts are drawn on the real columns and decks, so the lattice breaks with them.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K94: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, bar = H.bar;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
    kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  // ground walls set back by s behind the faces of the piers, so every steel pier stands proud and is seen (and hit) from the corner of the view too
  function inset(st, r, n, w0, m0, y, ch, s){ var i, t = 0.26, hh = ch - 0.05, xs = []; for(i = 0; i < n; i++) xs.push(-r + w0/2 + i*(2*r - w0)/(n - 1));
    for(i = 0; i < n - 1; i++){ var a = (i === 0 ? -r + w0 : xs[i] + m0/2) + 0.02, b = (i === n - 2 ? r - w0 : xs[i + 1] - m0/2) - 0.02, d = r - t/2 - s;
      [["z+", (a + b)/2, d], ["z-", (a + b)/2, -d], ["x+", d, (a + b)/2], ["x-", -d, (a + b)/2]].forEach(function(q){ var X = q[0].charAt(0) === "x", w = mem("cpan", q[1], y + hh/2, q[2], X ? t : b - a, hh, X ? b - a : t, 0, null, null); w.a1face = q[0]; st.walls.push(w); }); } }
  V5_PARTS.g7uLattice94 = function(P){
    var n0 = blocks.length, C = { st:P.c || 0xF2B134, stD:P.cD || 0xC98A1E, glass:0x2C3B40, glassL:0x45606A, lit:0xFFDF9A, pan:0xD8D3C6, panD:0xA9A497, foot:0x5B5F63, dark:0x33383B };
    var hx = P.hx || 4.5, foot = P.foot || 6.0, fs = P.fs || 2, gh = P.gh || 6.0, hs = P.hs || 5.6, ns = P.ns || 11, nn = P.nn || 3, dk = 0.5, y = 0, f, k, pw = P.pw || 1.5, seed = P.seed || 0;
    var base = addBlock(0, -0.25, 0, 2*foot + 1.4, 0.5, 2*foot + 1.4, "base", {anchor:true}); kd(base, "box", C.foot, 0, 0.1, 0, 2*foot + 1.4, 0.2, 2*foot + 1.4);
    for(f = 0; f < ns; f++){ var h = f ? hs : gh, hh = h - dk, r = f >= fs ? hx : foot - (foot - hx)*f/fs, r2 = f + 1 >= fs ? hx : foot - (foot - hx)*(f + 1)/fs, w0 = f ? (f < fs ? 1.2 : P.cw || 0.9) : pw, m0 = f ? (nn > 2 && f < fs ? 1.0 : 0.7) : pw*0.94, n = f < fs || P.midAll ? nn : 2;
      var st = H.boxSt({ y0:y, h:h, hx:r, hz:r, nx:n, nz:n, pw:w0, mw:m0, fl:f, MT:api.mat("steel"), deck:"mdS", skin:f ? "glass" : P.ws ? "open" : "wall", mat:"concrete", wall:"cpan", split:[2, 2], dk:dk });
      if(!f && P.ws) inset(st, r, n, w0, m0, y, h - dk, P.ws);
      st.piers.forEach(function(p){ var sx = Math.sign(Math.round(p.a1x*10)), sz = Math.sign(Math.round(p.a1z*10)), cor = sx && sz, e = f ? 0.16 : 0.24;
        kd(p, "box", C.st, p.spawn.x + sx*0.06, y + h/2 - (f ? 0 : 0.2), p.spawn.z + sz*0.06, 2*p.half[0] + e, f ? h : hh, 2*p.half[2] + e);
        if(!f){ kd(p, "box", C.dark, p.spawn.x + sx*0.06, 0.45, p.spawn.z + sz*0.06, 2*p.half[0] + 0.6, 0.9, 2*p.half[2] + 0.6); kd(p, "box", C.stD, p.spawn.x + sx*0.06, hh - 0.5, p.spawn.z + sz*0.06, 2*p.half[0] + 0.5, 0.5, 2*p.half[2] + 0.5); return; }
        if(!cor) return; var up = (f + seed) % 2, a = r + 0.16, b = r2 === r ? a : a, yb = y + 0.1, yt = y + h - 0.1, cu = a - w0*0.5;   // two arms per corner column: corner foot -> face centre (up) or face centre -> corner head
        bar(p, C.st, sx*cu, up ? yb : yt, sz*a, 0, up ? yt : yb, sz*a, P.at || 0.42, "box"); bar(p, C.st, sx*a, up ? yb : yt, sz*cu, sx*a, up ? yt : yb, 0, P.at || 0.42, "box"); });
      st.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]), q; onF(w, "box", C.pan, 0, 0, L - 0.02, hh - 0.1, 0.08); for(q = 0; q < 5; q++) onF(w, "ibox", C.panD, 0, -hh/2 + 0.7 + q*0.62, L - 0.1, 0.14, 0.06, 0.08); onF(w, "box", C.glass, 0, hh/2 - 1.05, L - 0.3, 1.2, 0.05, 0.08); onF(w, "lit", C.lit, L*0.1, hh/2 - 1.05, L*0.5, 0.9, 0.03, 0.12); });
      st.panes.forEach(function(p){ var L = 2*Math.max(p.half[0], p.half[2]), q, m = Math.max(2, Math.round(L/1.6)), on = (f*3 + Math.round(p.spawn.x + 2*p.spawn.z) + seed*5 + 100) % 4 === 0; onF(p, "box", f % 2 ? C.glass : C.glassL, 0, 0, L, hh, 0.03); if(on) onF(p, "lit", C.lit, -L*0.12, 0.3, L*0.55, hh*0.42, 0.02, 0.04);
        for(q = 1; q < m; q++) onF(p, "ibox", C.dark, -L/2 + q*L/m, 0, 0.09, hh, 0.1); onF(p, "ibox", C.dark, 0, 0, L, 0.16, 0.1); });
      st.decks.forEach(function(d){ var q = Math.sign(d.spawn.x), v = Math.sign(d.spawn.z), R = r + 0.2; kd(d, "box", f === fs - 1 || f === ns - 1 || !f ? C.stD : C.st, q*(R/2), y + h - 0.22, v*(R/2), R, 0.5, R); });
      y += h; }
    var rb = mem("g7uShin", 0, y + 0.5, 0, 2*hx - 1.6, 1.0, 2*hx - 1.6, ns, null, null, C.dark), ch = P.ch || 3.2; kd(rb, "box", C.glass, 0, y + 0.9, 0, 2*hx - 1.5, 1.8, 2*hx - 1.5);
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(s){ kd(rb, "box", C.st, s[0]*(hx - 0.35), y + ch/2, s[1]*(hx - 0.35), 0.7, ch, 0.7); bar(rb, C.st, s[0]*(hx - 0.35), y + ch, s[1]*(hx - 0.35), 0, y + 0.2, s[1]*(hx - 0.35), 0.36, "box"); bar(rb, C.st, s[0]*(hx - 0.35), y + ch, s[1]*(hx - 0.35), s[0]*(hx - 0.35), y + 0.2, 0, 0.36, "box"); });
    [[0, 1], [0, -1], [1, 0], [-1, 0]].forEach(function(s){ kd(rb, "box", C.stD, s[0]*(hx - 0.35), y + ch, s[1]*(hx - 0.35), s[0] ? 0.5 : 2*hx - 0.4, 0.5, s[0] ? 2*hx - 0.4 : 0.5); });
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    return { w:2*foot + 2, d:2*foot + 2 };
  };
})();
