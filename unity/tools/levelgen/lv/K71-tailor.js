/* U-301 L71 "Tailor Street": nhà may ba tầng (tailor house). Brick, three storeys, the ground storey is a shop: the front face is open
 * between three brick piers (the piers are the thing to shoot), brick panels on the other faces. Roofs: gable (stepped ends) | mans | hip.
 * P = { hx, hz, gx, gz (ground piers per side), fh:[storey heights], rh, wash (painted panels), roof:'gable'|'mans'|'hip', along:'x'|'z' (ridge), front:'z+'|'x+'|'x-'|'z-', tw wall, tp pier, trim, paint, awn, rc, rcD,
 *       sign:'button'|'spool'|'scissors', gw (ground pier, 0.9 when not given; thicker piers get a stone foot and head), bg } . Members: bk piers, bkw walls, mdB decks, g7uShin roof slabs. Everything else is decor riding a member. */
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K71: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq, FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = g; };
  V5_PARTS.g7uTailor71 = function(P){
    var n0 = blocks.length, hx = P.hx || 2.2, hz = P.hz || 2.2, fh = P.fh || [5.4, 4.8, 4.6], ns = fh.length, front = P.front || "z+", y = 0, f, sts = [];
    var ST = P.trim || 0xF0E6D0, PT = P.paint || 0x2F5D57, GL = 0x7FB2C9, LIT = 0xFFE3A0, tw = P.tw || 0xC0603F, tp = P.tp || 0xA84E34, gw = P.gw || 0.9, big = gw > 1;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.4, 0.5, 2*hz + 0.4, "base", {anchor:true});
    kd(base, "box", 0xB9AE98, 0, 0.1, 0, 2*hx + 0.5, 0.2, 2*hz + 0.5);
    // decor on a face of the house: u along the face (x for z faces, z for x faces), y absolute, w x h x t, off = proud of the wall line
    var on = function(host, fc, g, c, u, yy, w, h, t, off, rot){ var n = FN[fc], X = !!n[0], d = (X ? hx : hz) + (off || 0) + t/2, px = X ? n[0]*d : u, pz = X ? u : n[1]*d;
      if(g === "disc") kd(host, "cyl", c, px, yy, pz, w, t, h, X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0);
      else kq(host, g, c, px, yy, pz, X ? t : w, h, X ? w : t, 0, X ? (rot || 0) : 0, X ? 0 : (rot || 0)); };
    var half = function(fc){ return FN[fc][0] ? hz : hx; };
    var hostOn = function(list, fc, u){ var n = FN[fc]; return H.near(list, n[0] ? n[0]*hx : u, n[0] ? u : n[1]*hz); };
    for(f = 0; f < ns; f++){ var h = fh[f], skin = { def:"wall" }; if(f === 0) skin[front] = "open";
      var st = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:f ? 2 : (P.gx || 3), nz:f ? 2 : (P.gz || 3), pw:f ? 0.9 : gw, mw:0.72, fl:f, MT:api.mat("brick"), deck:"mdB", skin:skin, mat:"brick", wall:"bkw", dk:0.4, tp:tp, td:ST, tw:tw }); sts.push(st);
      if(P.wash) st.walls.forEach(function(w){ var X = w.half[0] < w.half[2], sg = Math.sign(X ? w.spawn.x : w.spawn.z); kd(w, "box", P.wash, w.spawn.x + (X ? sg*(w.half[0] + 0.02) : 0), w.spawn.y, w.spawn.z + (X ? 0 : sg*(w.half[2] + 0.02)), X ? 0.05 : 2*w.half[0], 2*w.half[1], X ? 2*w.half[2] : 0.05); });
      if(!f && big) st.piers.forEach(function(p){ kd(p, "box", ST, p.spawn.x, 0.5, p.spawn.z, gw + 0.16, 1.0, gw + 0.16); kd(p, "box", ST, p.spawn.x, h - 0.72, p.spawn.z, gw + 0.16, 0.44, gw + 0.16); for(var r = 0; r < 3; r++) kd(p, "box", r % 2 ? ST : 0xCFC3A6, p.spawn.x, 1.0 + (r + 0.5)*(h - 1.94)/3, p.spawn.z, gw + 0.08, (h - 1.94)/3 - 0.1, gw + 0.08); });
      var all = st.walls.concat(st.piers), dk = st.decks[0], top = y + h;
      kd(dk, "box", ST, 0, top - 0.16, 0, 2*hx + 0.36, 0.32, 2*hz + 0.36); kd(dk, "box", f === ns - 1 ? PT : tp, 0, top - 0.42, 0, 2*hx + 0.2, 0.2, 2*hz + 0.2);   // the cornice
      ["z+", "x+", "z-", "x-"].forEach(function(fc){ var hw = half(fc);
        if(f === 0 && fc === front){   // the shop: painted piers, lit windows set back, a fascia with the sign, a striped awning
          var mid = ((FN[fc][0] ? P.gz : P.gx) || 3) > 2;
          [-1, 0, 1].forEach(function(s){ if(!s && !mid) return; var u = s*(hw - gw/2), q = hostOn(st.piers, fc, u); on(q, fc, "box", PT, u, h*0.42, s ? gw + 0.06 : 0.78, h*0.84, 0.1, 0); on(q, fc, "box", ST, u, 0.45, s ? gw + 0.16 : 0.88, 0.9, 0.14, 0); });
          [-1, 1].forEach(function(s){ var q = hostOn(st.piers, fc, s*(hw - gw/2)), u = big ? s*(hw - gw)/2 : s*(hw - 0.1)/2, ow = hw - gw; on(q, fc, "box", PT, u, 0.5, ow, 1.0, 0.12, -0.3); on(q, fc, "lit", LIT, u, 2.25, big ? ow : ow - 0.05, 2.4, 0.06, -0.34); if(big) on(q, fc, "box", PT, s*0.04, 2.25, 0.08, 2.5, 0.1, -0.3);
            on(q, fc, "box", s > 0 ? 0xC9507A : 0x3FA37A, u - 0.25*s, 1.55, 0.34, 1.0, 0.2, -0.3); on(q, fc, "box", 0xE9B23C, u + 0.28*s, 1.45, 0.3, 0.8, 0.2, -0.3); });
          on(dk, fc, "box", PT, 0, h - 1.0, 2*hw + 0.1, 0.9, 0.16, 0.02); on(dk, fc, "box", 0xF3D27A, 0, h - 1.0, 2*hw - 0.7, 0.16, 0.06, 0.18);
          for(var a = 0; a < 6; a++){ var au = -hw + (a + 0.5)*hw/3, n = FN[fc], X = !!n[0], d = (X ? hx : hz) + 0.62; kq(dk, "box", a % 2 ? 0xFBF4E6 : P.awn || 0xF08A3C, X ? n[0]*d : au, h - 1.75, X ? au : n[1]*d, X ? 1.3 : hw/3, 0.1, X ? hw/3 : 1.3, 0, X ? 0 : 0.42*n[1], X ? -0.42*n[0] : 0); }
          return; }
        var ws = f === 0 ? (big ? [0] : [-hw*0.36, hw*0.36]) : [0], ww = f === 0 ? (big ? 0.7 : 0.62) : Math.min(1.5, hw*0.62), wh = f === 0 ? 1.5 : 2.1, yc = y + h*0.46;
        ws.forEach(function(u){ var q = hostOn(all, fc, u); on(q, fc, "box", ST, u, yc, ww + 0.36, wh + 0.36, 0.08, 0.02); on(q, fc, "box", GL, u, yc, ww, wh, 0.06, 0.1);
          on(q, fc, "box", 0xFFFFFF, u, yc + 0.1, ww, 0.1, 0.05, 0.13); on(q, fc, "box", ST, u, yc - wh/2 - 0.26, ww + 0.6, 0.18, 0.24, 0.02);
          if(f){ on(q, fc, "box", PT, u - ww/2 - 0.38, yc, 0.42, wh + 0.1, 0.08, 0.03); on(q, fc, "box", PT, u + ww/2 + 0.38, yc, 0.42, wh + 0.1, 0.08, 0.03); } }); });
      y += h; }
    // the trade sign over the shop: a big button, a spool of thread or a pair of scissors
    var sg = sts[1].walls.filter(function(w){ return w.a1face === front; })[0] || sts[1].decks[0], sy = fh[0] + 0.75, sc = P.awn || 0xF08A3C, k;
    if(P.sign === "spool"){ on(sg, front, "box", 0xC79A5B, 0, sy + 0.55, 1.5, 0.2, 0.9, 0.12); on(sg, front, "box", sc, 0, sy, 1.15, 0.95, 0.7, 0.2); on(sg, front, "box", 0xC79A5B, 0, sy - 0.55, 1.5, 0.2, 0.9, 0.12); }
    else if(P.sign === "scissors"){ on(sg, front, "box", 0xDDE3E8, 0.1, sy + 0.3, 0.2, 1.7, 0.12, 0.22, 0.5); on(sg, front, "box", 0xDDE3E8, -0.1, sy + 0.3, 0.2, 1.7, 0.12, 0.22, -0.5); on(sg, front, "disc", sc, 0.52, sy - 0.62, 0.72, 0.72, 0.16, 0.2); on(sg, front, "disc", sc, -0.52, sy - 0.62, 0.72, 0.72, 0.16, 0.2); }
    else { on(sg, front, "disc", sc, 0, sy, 1.7, 1.7, 0.2, 0.2); on(sg, front, "disc", ST, 0, sy, 1.15, 1.15, 0.1, 0.36); [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ on(sg, front, "disc", 0x4A3A34, q[0]*0.2, sy + q[1]*0.2, 0.2, 0.2, 0.06, 0.46); }); }
    // roof members: flat slabs stacked inside the walls (the pad corner rule); the sloped faces are decor
    var rh = P.rh || 4.4, rc = P.rc || 0x4E5563, rcD = P.rcD || 0x3A3F4A, mr = [], al = P.along === "z", n = P.roof === "mans" ? 2 : 3, yr = y;
    for(k = 0; k < n; k++){ var fr = P.roof === "mans" ? (k ? 0.72 : 0.9) : Math.max(0.16, 1 - (k + 0.9)/n), dh = rh/n, a1 = 2*hx*(P.roof === "gable" && !al ? 1 : fr), b1 = 2*hz*(P.roof === "gable" && al ? 1 : fr);
      mr.push(mem(P.rk || "g7uShin", 0, yr + dh/2, 0, Math.max(0.8, a1 - 0.1), dh, Math.max(0.8, b1 - 0.1), ns, null, null, rcD)); yr += dh; }
    if(P.roof === "hip"){ kd(mr[1], "cone", rc, 0, y + rh*0.56, 0, 2*hx + 0.5, rh*1.12, 2*hz + 0.5); kd(mr[n - 1], "box", 0xE9B23C, 0, y + rh*1.12 + 0.5, 0, 0.18, 1.3, 0.18); kd(mr[n - 1], "sph", 0xE9B23C, 0, y + rh*1.12 + 1.2, 0, 0.5, 0.5, 0.5); }
    else if(P.roof === "mans"){ var s1 = Math.atan2(rh*0.18, 1), g4 = ["z+", "x+", "z-", "x-"];
      kd(mr[0], "box", rc, 0, y + rh*0.25, 0, 2*hx + 0.1, rh*0.5, 2*hz + 0.1); kd(mr[1], "box", rc, 0, y + rh*0.72, 0, 2*hx*0.8, rh*0.46, 2*hz*0.8); kd(mr[1], "box", ST, 0, y + rh*0.98, 0, 2*hx*0.84, 0.22, 2*hz*0.84); kd(mr[0], "box", ST, 0, y + rh*0.5, 0, 2*hx + 0.3, 0.2, 2*hz + 0.3);
      g4.forEach(function(fc){ on(mr[0], fc, "box", ST, 0, y + rh*0.28, 1.5, 1.7, 0.3, 0.02); on(mr[0], fc, "box", GL, 0, y + rh*0.27, 1.0, 1.2, 0.08, 0.3); });
      kd(mr[1], "box", tp, hx*0.5, y + rh + 0.7, -hz*0.4, 0.8, 1.5, 0.8); kd(mr[1], "box", ST, hx*0.5, y + rh + 1.5, -hz*0.4, 1.0, 0.2, 1.0); }
    else { var lw = al ? 2*hx : 2*hz, ll = al ? 2*hz : 2*hx, sl = Math.atan2(rh, lw/2), pl = Math.hypot(rh, lw/2) + 0.4;
      [-1, 1].forEach(function(s){ if(al) kq(mr[1], "box", rc, s*lw/4, y + rh/2 + 0.12, 0, pl, 0.24, ll + 0.2, 0, 0, -s*sl); else kq(mr[1], "box", rc, 0, y + rh/2 + 0.12, s*lw/4, ll + 0.2, 0.24, pl, 0, s*sl, 0);
        for(k = 0; k < 4; k++){ var w1 = lw*(1 - k/4) + 0.3, q1 = s*(ll/2 + 0.02); kd(mr[Math.min(2, k)], "box", k % 2 ? tw : tw, al ? 0 : q1, y + (k + 0.5)*rh/4, al ? q1 : 0, al ? w1 : 0.34, rh/4, al ? 0.34 : w1); kd(mr[Math.min(2, k)], "box", ST, al ? 0 : q1, y + (k + 1)*rh/4 + 0.06, al ? q1 : 0, al ? w1 + 0.1 : 0.44, 0.14, al ? 0.44 : w1 + 0.1); } });
      kd(mr[0], "box", tp, al ? lw*0.3 : ll*0.28, y + rh*0.75, al ? -ll*0.28 : -lw*0.3, 0.8, rh*0.9, 0.8); kd(mr[0], "box", ST, al ? lw*0.3 : ll*0.28, y + rh*1.22, al ? -ll*0.28 : -lw*0.3, 1.0, 0.2, 1.0); }
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 }; };
})();
