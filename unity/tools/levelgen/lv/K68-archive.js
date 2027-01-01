// K68-archive.js (U-301, L68; needs K63-tower.js):
// g7uArchive68 = a windowless record tower: three slim columns under its front (z+), three massive wall blocks under its back. The front
//   columns take P.fk TNT each, the back blocks P.bk (P.ruled: as a factor over the level's pierTnt = P.fk); two columns side by side gone
//   and the tower goes over forward (base stiff-tip).
// g7uReading68 = the low brick reading rooms wrapped round that front (a U of three wings, one building): while they stand nobody can reach the
//   slim columns. P.w = [[cx, cz, hx, hz, nx, nz], ...].
(function(){
  var H = A1.h, T = H && H.t63, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq; if(!T){ console.error("K68: K63-tower.js missing"); return; }
  V5_PARTS.g7uArchive68 = function(P){
    var n0 = blocks.length, hx = P.hx || 5.5, hz = P.hz || 4.5, gh = P.gh || 8, hs = P.hs || 60, ns = P.ns || 6, fw = P.fw || 1.3, bd = P.bd || 2.4, bw = P.bw || 3.0, ft = P.ft || 1.2, i, j, k, dk = 1.0, ch = gh - dk,
      C = Object.assign({ wall:0xD6A668, wallD:0xB98A50, rib:0xF1DDB4, slit:0x4A3B30, door:0x3F6B5C, lit:0xFFD98A, cap:0x8A6A48 }, P.pal || {});
    T.slab(2*hx + 1.4, 2*fw + 1.0, 0, hz - fw/2, C.cap); for(i = -1; i < 2; i++){ var a = addBlock(i*(hx - bw/2 - 0.1), -0.25, -hz + bd/2 + 0.1, ft, 0.5, ft, "base", {anchor:true}); if(!i) kd(a, "box", C.cap, 0, 0.1, -hz + bd/2, 2*hx + 1.0, 0.2, bd + 0.9); }
    for(i = -1; i < 2; i++){ var x = i*(hx - fw/2 - 0.3), p = T.pier("concrete", x, hz - fw/2 - 0.1, fw, fw, 0, ch, 0, C.rib, P.fk || 1); kd(p, "box", C.door, x, 0.3, p.spawn.z, fw + 0.3, 0.6, fw + 0.3); kd(p, "box", C.door, x, ch - 0.25, p.spawn.z, fw + 0.3, 0.5, fw + 0.3);
      var x2 = i*(hx - bw/2 - 0.1), bh = P.pad ? ch - 0.5 : ch, q = T.pier("concrete", x2, -hz + bd/2 + 0.1, bw, bd, 0, bh, 0, C.wallD, P.bk || 4); if(P.pad){ var g = mem("concrete", x2, ch - 0.25, q.spawn.z, P.pad, 0.48, P.pad, 1, null, null, C.cap); g.hp = g.hp0 = g.hp*6; kd(g, "box", C.cap, x2, ch - 0.25, q.spawn.z, bw + 0.3, 0.5, bd + 0.3); }   // the deck rests on a small bearing under a stone corbel: a tower that goes over takes its deck along
      if(P.ruled) q.hpK = ((P.bk || 4) - 0.4)/((P.fk || 1) - 0.4); for(k = 0; k < 5; k++) kd(q, "ibox", C.wall, x2, 0.7 + k*(bh - 0.6)/5, q.spawn.z, bw + 0.1, 0.9, bd + 0.1); kd(q, "box", C.cap, x2, 0.25, q.spawn.z, bw + 0.3, 0.5, bd + 0.3); }   // coursed stone blocks
    // two slabs, front and back: the front one goes with the columns, so nothing counts as a standing floor over the back blocks afterwards
    [1, -1].forEach(function(q){ var d = T.deck(0, ch, q*hz/2, 2*hx, dk, hz - 0.02, q > 0 ? 0 : 1, C.rib, P.dt); kd(d, "box", C.rib, 0, ch + dk/2, q*(hz/2 + 0.125), 2*hx + 0.5, dk, hz + 0.25); });
    var secs = T.shaft({ y0:gh, y1:hs, ns:ns, hx:hx, hz:hz, gx:P.gx || 2, gz:P.gz || 2, fl:1, col:C.wall, mono:P.mono }), F = T.F(hx, hz);
    secs.forEach(function(cs, s){ var y = cs.y, h = cs.h;
      ns = secs.length; F.forEach(function(f){ var nb = f.X ? 3 : 4, bwid = f.L/nb; T.on(cs, f, "box", C.wall, 0, y + h/2, f.L + 0.02, h, 0.08, 0);
        for(k = 0; k <= nb; k++) T.on(cs, f, "box", C.wallD, -f.L/2 + k*bwid, y + h/2, k === 0 || k === nb ? 1.3 : 0.9, h, 0.6, 0.0);                                   // deep wall piers up the shaft
        for(k = 0; k < nb; k++) for(j = 0; j < (h > 7 ? 2 : 1); j++){ var u = -f.L/2 + (k + 0.5)*bwid, v = h > 7 ? y + h*(0.27 + 0.48*j) : y + h*0.54; T.on(cs, f, "box", C.rib, u, v, 0.9, h > 7 ? h*0.34 : h*0.66, 0.1, 0.06); T.on(cs, f, "box", (k + j + s) % 6 ? C.slit : C.lit, u, v, 0.42, h > 7 ? h*0.29 : h*0.56, 0.12, 0.1); }   // one narrow slit per bay
        T.on(cs, f, "box", C.rib, 0, y + 0.22, f.L + 0.7, 0.44, 0.7, 0.0); }); });
    var tp = secs[ns - 1], tc = H.near(tp, 0, 0); kd(tc, "box", C.rib, 0, hs + 0.5, 0, 2*hx + 1.4, 1.0, 2*hz + 1.4); kd(tc, "box", C.wallD, 0, hs + 1.6, 0, 2*hx - 0.6, 1.4, 2*hz - 0.6); kd(tc, "prism", C.door, 0, hs + 3.8, 0, 2*hz - 0.4, 3.2, 2*hx - 0.4, 0, Math.PI/2, 0);
    [-1, 1].forEach(function(e){ kd(tc, "box", C.rib, e*(hx - 1.2), hs + 3.2, 0, 1.0, 3.0, 1.6); });
    // the record office sign: an open book over the front, no lettering
    var fz = F[2]; T.on(tp, fz, "box", C.door, 0, hs - 3.4, 5.2, 3.8, 0.3, 0.55); [-1, 1].forEach(function(e){ T.on(tp, fz, "box", C.rib, e*1.1, hs - 3.4, 2.0, 2.5, 0.2, 0.8); for(k = 0; k < 3; k++) T.on(tp, fz, "ibox", C.wallD, e*1.1, hs - 2.7 - k*0.65, 1.4, 0.16, 0.1, 0.98); });
    T.bg(n0, P.bg); return { w:2*hx + 1, d:2*hz + 1 };
  };
  V5_PARTS.g7uReading68 = function(P){
    var n0 = blocks.length, MT = api.mat("brick"), h0 = P.h0 || 5.2, h1 = P.h1 || 5.0, ns = P.ns || 2, pw = P.pw || 0.9, k, i, j,
      C = Object.assign({ brick:0xA9503A, brickD:0x8A3F2E, cream:0xF6E6C4, glass:0x5D7A74, lit:0xFFDC94, roof:0x3F6B5C, stone:0xC9B692 }, P.pal || {});
    (P.w || [[0, 0, 5, 2.2, 4, 2]]).forEach(function(w, wi){ var cx = w[0], cz = w[1], hx = w[2], hz = w[3], F = T.F(hx, hz, cx, cz), y = 0, all = [];
      T.slab(2*hx + 0.8, 2*hz + 0.8, cx, cz, C.stone);
      for(i = 0; i <= ns; i++){ var h = i ? h1 : h0, st = H.boxSt({ y0:y, h:h, hx:hx - (i ? 0.05 : 0), hz:hz - (i ? 0.05 : 0), cx:cx, cz:cz, nx:w[4], nz:w[5], pw:pw, mw:pw, fl:i, MT:MT, deck:"mdB", split:w[4] > 3 ? [2, 1] : w[5] > 3 ? [1, 2] : [1, 1], skin:i ? "wall" : (w[6] || "open"), mat:"brick", wall:"bkw", dk:0.4, tp:i ? C.brick : C.brickD, td:C.cream, tw:C.brick });
        st.walls.forEach(function(b){ var X = b.a1face.charAt(0) === "x", sg = b.a1face.charAt(1) === "-" ? -1 : 1, L = 2*(X ? b.half[2] : b.half[0]), hh = 2*b.half[1], o = (X ? b.half[0] : b.half[2]), put = function(c, u, v, ww, hh2, t, off, g){ var dd = sg*(o + off + t/2); kd(b, g || "box", c, b.spawn.x + (X ? dd : u), b.spawn.y + v, b.spawn.z + (X ? u : dd), X ? t : ww, hh2, X ? ww : t); };
          put(C.cream, 0, 0, Math.min(1.8, L*0.72), hh*0.74, 0.08, 0.02); put((i + Math.round(b.spawn.x + b.spawn.z)) % 4 ? C.glass : C.lit, 0, 0, Math.min(1.4, L*0.56), hh*0.64, 0.1, 0.06); put(C.cream, 0, 0, 0.12, hh*0.64, 0.1, 0.12); put(C.cream, 0, hh*0.1, Math.min(1.4, L*0.56), 0.12, 0.1, 0.12); });
        st.piers.forEach(function(p){ if(!i && P.bkT && p.spawn.z < cz - 0.5){ p.hpK = (P.bkT - 0.4)/((P.apt || 1.3) - 0.4); kd(p, "box", C.stone, p.spawn.x, h*0.42, p.spawn.z - 0.12, pw + 0.5, h*0.84, pw + 0.3); }      // P.bkT: stone buttresses along the back (TNT each): the wing cannot be dropped backwards onto the tower's columns
          if(!i){ kd(p, "box", C.stone, p.spawn.x, 0.35, p.spawn.z, pw + 0.2, 0.7, pw + 0.2); kd(p, "box", C.cream, p.spawn.x, h - 0.75, p.spawn.z, pw + 0.24, 0.5, pw + 0.24); } });
        st.decks.forEach(function(d){ kd(d, "box", C.cream, d.spawn.x, y + h - 0.2, d.spawn.z, 2*d.half[0] + 0.3, 0.44, 2*hz + 0.34); all.push(d); });
        if(!i) F.forEach(function(f){ T.on(st.decks, f, "box", C.glass, 0, h*0.44, f.L - 2*pw, h*0.84, 0.1, -1.1); });   // the glazed arcade behind the brick piers
        y += h; }
      var r = mem("g7uShin", cx, y + 0.3, cz, 2*hx - 0.4, 0.6, 2*hz - 0.4, ns + 1, null, null, C.cream); kd(r, "box", C.cream, cx, y + 0.35, cz, 2*hx + 0.5, 0.7, 2*hz + 0.5); kd(r, "prism", C.roof, cx, y + 1.9, cz, (hx < hz ? 2*hx : 2*hz) - 0.2, 2.4, (hx < hz ? 2*hz : 2*hx) - 0.2, 0, hx < hz ? 0 : Math.PI/2, 0);
      for(k = -1; k < 2; k++) kd(r, "box", C.glass, cx + (hx < hz ? 0 : k*hx*0.55), y + 2.6, cz + (hx < hz ? k*hz*0.55 : 0), 1.5, 1.6, 1.5); });
    T.bg(n0, P.bg); return { w:6, d:6 };
  };
})();
