// K88-river.js (U-301, L88 Riverside Flats): g7uFlats88 = one or two slim concrete flats (P.list) on one ground storey with glass lobbies:
// painted panels, a balcony with a glass rail on every floor of the two camera faces, planted roofs. Two flats in a list stand wall to wall
// (P.ax) and go over together. g7uRiver88 = the river strip and its two promenades along the view diagonal (decor on a base; the water is a
// grey green, never the blue of protected buildings). Base rule: weak-tip on the concrete ground piers.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K88: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] }, FS = ["x+", "z+", "x-", "z-"];
  var C = { white:0xF4EFE4, conc:0xCFC9BC, concD:0xA39D90, glass:0x4B6660, lit:0xFFE1A0, rail:0xBFDCD3, frame:0x3A4442, green:0x6FA35A, soil:0x6B5138, water:0x7FAFA0, waterL:0x9CC6B6, path:0xD9CBAE, wood:0xA9794C };
  V5_PARTS.g7uRiver88 = function(P){ var b = addBlock(0, -0.25, 0, 3, 0.5, 3, "base", {anchor:true}), w = P.w || 5.0, L = P.l || 34, a = -Math.PI/4, k, q = Math.SQRT1_2;
    function at(t, v){ return [(t + v)*q, (t - v)*q]; }   // t along the river toward the camera, v to the right
    function put(g, c, t, v, y, l, h, ww){ var p = at(t, v); kd(b, g, c, p[0], y, p[1], l, h, ww, 0, a, 0); }
    put("box", C.water, 0, 0, 0.03, L, 0.06, w); for(k = 0; k < 9; k++) put("box", C.waterL, -14 + k*3.5, (k % 3 - 1)*1.3, 0.07, 1.9, 0.03, 0.16);
    [-1, 1].forEach(function(s){ put("box", C.path, 0, s*(w/2 + 0.75), 0.07, L, 0.14, 1.5); put("box", C.concD, 0, s*(w/2 + 0.06), 0.16, L, 0.3, 0.24);
      for(k = 0; k < 6; k++){ var p = at(-13.5 + k*5.4, s*(w/2 + 0.9)); if(k % 2) kd(b, "ibush", C.green, p[0], 0.95, p[1], 1.2, 1.4, 1.2); else { kd(b, "icyl", C.frame, p[0], 1.1, p[1], 0.14, 2.2, 0.14); kd(b, "lit", C.lit, p[0], 2.3, p[1], 0.42, 0.42, 0.42); } } });
    // a low arched footbridge
    var bt = P.bridge == null ? 4.5 : P.bridge; for(k = -3; k <= 3; k++){ var h = 0.95 - k*k*0.085, v = k*(w + 1.0)/7; put("box", C.wood, bt, v, h, 1.9, 0.18, (w + 1.0)/7 + 0.03); [-0.9, 0.9].forEach(function(u){ put("box", C.white, bt + u, v, h + 0.5, 0.1, 0.1, (w + 1.0)/7 + 0.03); put("box", C.white, bt + u, v, h + 0.25, 0.1, 0.5, 0.1); }); }
    return { w:4, d:4 }; };

  V5_PARTS.g7uFlats88 = function(P){
    var n0 = blocks.length, hh = P.hw || 2.3, list = P.list, n = list.length, AX = (P.ax || "x") === "x", gh = P.gh || 5.0, hx = AX ? hh*n : hh, hz = AX ? hh : hh*n, i, k, r;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.5, 0.5, 2*hz + 0.5, "base", {anchor:true}); kd(base, "box", C.concD, 0, 0.1, 0, 2*hx + 0.5, 0.2, 2*hz + 0.5);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:AX ? n + 1 : 2, nz:AX ? 2 : n + 1, pw:P.pw || 1.0, mw:P.pw || 1.0, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:P.skin || { def:"wall", "x+":"glass", "z+":"glass" }, wall:"bkw", split:AX ? [n, 1] : [1, n], dk:0.5, th:0.3, tp:C.white, td:C.conc, tw:C.conc });
    g.piers.forEach(function(p){ var wx = 2*p.half[0], wz = 2*p.half[2]; kd(p, "box", C.white, p.spawn.x, p.spawn.y, p.spawn.z, wx + 0.06, gh - 0.5, wz + 0.06); kd(p, "box", C.concD, p.spawn.x, 0.35, p.spawn.z, wx + 0.16, 0.7, wz + 0.16); });
    function pan(w, glass){ var q = w.a1face, X = q[0] === "x", L = 2*Math.max(w.half[0], w.half[2]), h2 = 2*w.half[1], f = FN[q], d = X ? w.half[0] : w.half[2]; function fw(gm, cc, a, v, ww, hq, t, off){ kd(w, gm, cc, w.spawn.x + (X ? f[0]*(d + (off || 0) + t/2) : a), w.spawn.y + v, w.spawn.z + (X ? a : f[1]*(d + (off || 0) + t/2)), X ? t : ww, hq, X ? ww : t); }
      if(!glass){ fw("box", C.conc, 0, 0, L, h2, 0.05); fw("box", C.glass, 0, h2*0.22, L*0.7, h2*0.2, 0.08); fw("box", C.wood, -L*0.1, -h2*0.18, L*0.34, h2*0.5, 0.1); return; }
      fw("lit", C.lit, 0, h2*0.34, L*0.86, 0.2, 0.05); [-0.47, 0, 0.47].forEach(function(t){ fw("ibox", C.frame, t*L, 0, 0.09, h2, 0.1); }); fw("ibox", C.frame, 0, h2*0.2, L, 0.1, 0.1); fw("ibox", C.frame, 0, -h2*0.47, L, 0.2, 0.12); fw("box", C.wood, 0, h2*0.5 - 0.1, L + 0.4, 0.16, 1.0); }
    g.walls.forEach(function(w){ pan(w, false); }); g.panes.forEach(function(w){ pan(w, true); });
    g.decks.forEach(function(d){ kd(d, "box", C.white, d.spawn.x, gh - 0.22, d.spawn.z, 2*d.half[0] + 0.3, 0.42, 2*d.half[2] + 0.3); });
    list.forEach(function(F, m){ var cx = AX ? (m - (n - 1)/2)*2*hh : 0, cz = AX ? 0 : (m - (n - 1)/2)*2*hh, ns = P.ns || 3, fh = (F.h - gh)/ns, y = gh, b, nr = Math.max(1, Math.round(fh/3.1));
      function fc(h, q, gm, cc, a, yy, w, hq, t, off){ var f = FN[q], X = !!f[0], d = hh + (off || 0) + t/2; kd(h, gm, cc, cx + (X ? f[0]*d : a), yy, cz + (X ? a : f[1]*d), X ? t : w, hq, X ? w : t); }
      var free = FS.filter(function(q){ var f = FN[q], s = AX ? f[0] : f[1]; return !s || (s < 0 ? m === 0 : m === n - 1); });
      for(i = 0; i < ns; i++){ b = mem(P.core || "g7uPtCore", cx, y + fh/2, cz, 2*hh - 0.02, fh - 0.02, 2*hh - 0.02, 1 + i, null, null, F.c); if(P.chp) b.hp = b.hp0 = b.hp*P.chp; kd(b, "box", F.c, cx, y + fh/2, cz, 2*hh, fh, 2*hh);
        free.forEach(function(q){ var vis = q[1] === "+"; for(r = 0; r < nr; r++){ var v = y + (r + 0.5)*fh/nr, on = (i*3 + r*2 + m + (F.s || 0) + (q[0] === "x" ? 1 : 0)) % 5 === 0;
            fc(b, q, "box", on ? C.lit : C.glass, vis ? 0.35 : 0, v + 0.1, hh*(vis ? 1.3 : 1.1), fh/nr*0.62, 0.07);
            if(vis){ fc(b, q, "ibox", C.frame, 0.35 - hh*0.2, v + 0.1, 0.1, fh/nr*0.62, 0.1); fc(b, q, "box", C.white, 0.35, v - fh/nr*0.36, hh*1.5, 0.18, 1.0); fc(b, q, "box", C.rail, 0.35, v - fh/nr*0.36 + 0.5, hh*1.5, 0.75, 0.06, 0.9); } } });
        kd(b, "ibox", C.white, cx, y + fh - 0.1, cz, 2*hh + 0.16, 0.2, 2*hh + 0.16); y += fh; }
      var t = mem("g7uShin", cx, y + 0.325, cz, 2*hh - 0.1, 0.66, 2*hh - 0.1, 1 + ns, null, null, C.conc); kd(t, "box", C.white, cx, y + 0.35, cz, 2*hh + 0.3, 0.7, 2*hh + 0.3); kd(t, "box", C.soil, cx, y + 0.74, cz, 2*hh - 0.5, 0.1, 2*hh - 0.5);
      kd(t, "ibush", C.green, cx + hh*0.45, y + 1.25, cz + hh*0.45, 1.7, 1.4, 1.7); kd(t, "ibush", C.green, cx - hh*0.5, y + 1.1, cz + hh*0.5, 1.3, 1.1, 1.3); kd(t, "box", F.c, cx - hh*0.3, y + 1.6, cz - hh*0.35, 1.9, 1.8, 1.7); kd(t, "box", C.white, cx - hh*0.3, y + 2.58, cz - hh*0.35, 2.2, 0.18, 2.0); });
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg; return { w:2*hx + 1, d:2*hz + 1 };
  };
})();
