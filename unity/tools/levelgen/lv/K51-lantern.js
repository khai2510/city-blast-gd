// U-301 L51 Lantern Street: a block of P.n narrow town houses under one party-wall frame (brick shop storey, timber-framed plaster storeys
// over it, one steep gable per house, its front to the street). P.n 2 = a pair of houses that stand and fall together.
// P = { hx, hz, gh (brick storey), fh (timber storey), up (timber storeys), rh (gable), n, st (+1 / -1: the street lies at z+ / z-),
//       cols [plaster per house], roof [tile per house], bg, lan (lantern string across the street: [height, reach]) }
(function(){ if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined") return;
  // decor colours below are the colours meant to be SEEN: the page draws a decor colour as linear light (the exporter writes what is drawn), so they
  // go in through the inverse curve; member tints stay as they are
  var LN = {}, ln = function(c){ if(LN[c] != null) return LN[c]; var o = 0; [16, 8, 0].forEach(function(s){ var v = ((c >> s) & 255)/255; v = v <= 0.04045 ? v/12.92 : Math.pow((v + 0.055)/1.055, 2.4); o |= Math.round(v*255) << s; }); return (LN[c] = o); };
  var H = A1.h, api = M14.api, mem = H.mem, kd = function(h, g, c){ var a = [].slice.call(arguments); a[2] = ln(c); return l6KdAdd.apply(null, a); },
    kq = function(h, g, c){ var a = [].slice.call(arguments); a[2] = ln(c); return H.kq.apply(null, a); }, bar = function(h, c){ var a = [].slice.call(arguments); a[1] = ln(c); return H.bar.apply(null, a); };
  var C = { brick:0xA8563E, brickD:0x7F3D2C, stone:0xDDD2BC, beam:0x5B3B29, beamD:0x42291C, glass:0x5F7F8C, warm:0xFFC45E, lamp:0xFF9A3D, cap:0x3A2A22, door:0x3F5F57, sill:0xEFE4CC, cob:0xB3A791, cobD:0x9C907B };
  // the gable's tile slabs: light, and they break up when they land (no stack of slabs left standing on the rubble)
  MEMBERS.g7uL51Roof = Object.assign({}, MEMBERS.g7uShin, { shatter:4 }); MATS.g7uL51Roof = MATS.g7uShin;
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor && !blocks[q].bgFix) blocks[q].bg = g; };
  var FN = { "z+":[0,1], "z-":[0,-1], "x+":[1,0], "x-":[-1,0] };
  function onF(b, g, c, u, v, w, h, t){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + t/2;
    kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  // a bar lying on a wall face from (u0, v0) to (u1, v1)
  function slant(b, c, u0, v0, u1, v1, t){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0], d = (X ? b.half[0] : b.half[2]) + 0.05, x = b.spawn.x, y = b.spawn.y, z = b.spawn.z;
    if(X) bar(b, c, x + n[0]*d, y + v0, z + u0, x + n[0]*d, y + v1, z + u1, t); else bar(b, c, x + u0, y + v0, z + n[1]*d, x + u1, y + v1, z + n[1]*d, t); }
  function lantern(host, x, y, z, s){ kd(host, "lit", C.lamp, x, y, z, 0.5*s, 0.62*s, 0.5*s); kd(host, "ibox", C.cap, x, y + 0.38*s, z, 0.62*s, 0.14*s, 0.62*s); kd(host, "ibox", C.cap, x, y - 0.36*s, z, 0.4*s, 0.1*s, 0.4*s); }
  V5_PARTS.g7uLantern51 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, n = P.n || 1, w = 2*hx/n, st = P.st || 1, y = 0, k, f, cols = P.cols || [0xF2E3C6], roofs = P.roof || [0x8E4636];
    var hk = function(x){ return Math.max(0, Math.min(n - 1, Math.floor((x + hx)/w))); };
    var base = addBlock(0, -0.25, 0, 2*hx + 0.4, 0.5, 2*hz + 0.4, "base", {anchor:true}); kd(base, "box", C.stone, 0, 0.06, st*(hz + 0.5), 2*hx + 0.6, 0.16, 1.1);
    if(P.street){ var sq = P.street; kd(base, "box", C.cob, 0, 0.0, st*(hz + sq[1]/2), sq[0], 0.1, sq[1]); for(k = 0; k < 9; k++) kd(base, "ibox", C.cobD, (k - 4)*sq[0]/9, 0.02, st*(hz + sq[1]/2), 0.16, 0.1, sq[1] - 0.2); kd(base, "ibox", C.cobD, 0, 0.02, st*(hz + sq[1] - 0.1), sq[0], 0.1, 0.2); }
    // ---- the shop storey: brick piers at the party walls and corners, brick walls, a stone sill band over it
    var g = H.boxSt({ y0:0, h:P.gh, hx:hx, hz:hz, nx:n + 1, nz:2, pw:P.pw || 0.9, mw:P.pw || 0.9, fl:0, MT:api.mat("brick"), deck:"mdB", skin:"wall", mat:"brick", wall:"bkw", dk:0.4, tp:C.brickD, td:C.brickD, tw:C.brick });
    var tw = (P.pw || 0.9) + 0.16; g.piers.forEach(function(p){ kd(p, "box", C.stone, p.spawn.x, 0.35, p.spawn.z, tw, 0.7, tw); kd(p, "box", C.stone, p.spawn.x, P.gh - 0.75, p.spawn.z, tw, 0.3, tw); });   // P.pw: how thick the shop-storey piers are (0.9 when not given)
    g.walls.forEach(function(q){ var X = q.a1face[0] === "x", L = 2*Math.max(q.half[0], q.half[2]), front = q.a1face === (st > 0 ? "z+" : "z-"), v0 = -q.half[1];
      if(X){ onF(q, "box", C.stone, 0, 0.3, 1.2, 1.7, 0.08); onF(q, "box", C.glass, 0, 0.3, 0.9, 1.4, 0.1); return; }
      if(!front){ onF(q, "box", C.stone, 0, 0.3, 1.3, 1.9, 0.08); onF(q, "box", C.warm, 0, 0.3, 1.0, 1.6, 0.1); onF(q, "ibox", C.beam, 0, 0.3, 0.08, 1.6, 0.14); return; }
      // the shop front: a round-topped door and a wide lit window under a timber lintel
      var dx = -L*0.28; onF(q, "box", C.stone, dx, v0 + 1.45, 1.35, 2.9, 0.08); onF(q, "box", C.door, dx, v0 + 1.35, 1.0, 2.7, 0.12); onF(q, "ibox", C.warm, dx, v0 + 2.45, 0.7, 0.4, 0.15);
      onF(q, "box", C.beam, L*0.2, v0 + 1.95, L*0.5, 2.0, 0.08); onF(q, "lit", C.warm, L*0.2, v0 + 1.95, L*0.5 - 0.3, 1.7, 0.1); onF(q, "ibox", C.beam, L*0.2, v0 + 1.95, 0.1, 1.7, 0.15);
      onF(q, "box", C.beam, 0, v0 + 3.25, L, 0.35, 0.2); });
    bgSet(n0, P.bg); y = P.gh;
    // ---- the timber storeys: posts at every party wall, plaster panels with dark framing; each storey oversails the one under it (decor beam)
    var sts = [];
    for(f = 0; f < P.up; f++){ var s = H.boxSt({ y0:y, h:P.fh, hx:hx, hz:hz, nx:n + 1, nz:2, pw:0.7, mw:0.7, fl:f + 1, MT:api.mat("wood"), deck:"mdW", skin:"wall", mat:"wood", wall:"wwall", dk:0.4, split:[n, 1], tp:C.beam, td:C.beamD, tw:cols[0] });
      sts.push(s);
      s.piers.forEach(function(p){ p.hp = p.hp0 = p.hp*3; }); s.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; });
      s.walls.forEach(function(q){ q.hp = q.hp0 = q.hp*4; var X = q.a1face[0] === "x", L = 2*Math.max(q.half[0], q.half[2]), hh = q.half[1], col = cols[hk(q.spawn.x)];
        onF(q, "box", col, 0, 0, L + 0.02, 2*hh, 0.05);   // the plaster (the exporter writes the panel's own timber colour, so the colour is a plate)
        onF(q, "box", C.beam, 0, -hh + 0.14, L, 0.28, 0.1); onF(q, "box", C.beam, 0, hh - 0.14, L, 0.28, 0.1);
        [-1, 1].forEach(function(e){ onF(q, "box", C.beam, e*0.72, 0, 0.18, 2*hh - 0.5, 0.1); slant(q, C.beam, e*(L/2 - 0.1), -hh + 0.3, e*0.85, 0.1, 0.17); });
        onF(q, "box", C.beam, 0, -0.25, L, 0.16, 0.1);
        onF(q, "box", C.sill, 0, 0.55, 1.15, 1.45, 0.08); onF(q, "box", (f + hk(q.spawn.x) + (X ? 1 : 0)) % 3 ? C.warm : C.glass, 0, 0.55, 0.9, 1.2, 0.12); onF(q, "ibox", C.beam, 0, 0.55, 0.08, 1.2, 0.16); });
      [-1, 1].forEach(function(e){ for(k = 0; k < n; k++){ var xk = -hx + w*(k + 0.5), h0 = H.near(s.piers, xk - w/2, e*hz); kd(h0, "box", C.beamD, xk, y + 0.05, e*(hz + 0.12), w - 0.1, 0.34, 0.3); } });
      y += P.fh; }
    // ---- one steep gable per house, its ridge along z, a plastered timber front to both streets
    var top = sts[sts.length - 1];
    for(k = 0; k < n; k++){ var xk2 = -hx + w*(k + 0.5), rh = P.rh, sl = [], m = 3, dh = rh/m, rc = roofs[k % roofs.length], rw = w - 0.06;
      for(f = 0; f < m; f++){ var a = Math.max(0.5, rw*(1 - (f + 0.78)/m)); sl.push(mem("g7uL51Roof", xk2, y + dh*(f + 0.5), 0, a, dh, 2*hz - 0.3, P.up + 1, null, null, rc)); }
      var ang = Math.atan2(rh, w/2), pl = Math.hypot(rh, w/2) + 0.35;
      [-1, 1].forEach(function(e){ kq(sl[1], "box", rc, xk2 + e*w/4, y + rh/2 + 0.1, 0, pl, 0.22, 2*hz + 0.7, 0, 0, -e*ang);
        kd(sl[0], "prism", cols[k], xk2, y + rh/2 - 0.05, e*(hz - 0.12), 0.3, rh - 0.1, w - 0.1, 0, Math.PI/2, 0);
        kd(sl[0], "box", C.beam, xk2, y + rh*0.3, e*(hz + 0.06), w*0.62, 0.2, 0.1); kd(sl[0], "box", C.beam, xk2, y + rh*0.42, e*(hz + 0.06), 0.2, rh*0.78, 0.1);
        kd(sl[0], "box", C.sill, xk2, y + rh*0.16, e*(hz + 0.07), 0.95, 0.8, 0.1); kd(sl[0], "lit", C.warm, xk2, y + rh*0.16, e*(hz + 0.11), 0.7, 0.58, 0.08); });
      kd(sl[2], "box", C.beamD, xk2, y + rh + 0.12, 0, 0.3, 0.26, 2*hz + 0.8);
      // a chimney on one side, a bracket lantern over each shop door
      kd(sl[1], "box", C.brickD, xk2 + w*0.27, y + rh*0.72, -st*hz*0.35, 0.8, rh*0.75, 0.8); kd(sl[1], "box", C.stone, xk2 + w*0.27, y + rh*1.1, -st*hz*0.35, 1.0, 0.2, 1.0);
      var hl = H.near(g.piers, xk2 - w/2, st*hz); bar(hl, C.cap, xk2 - w*0.34, P.gh - 0.35, st*hz, xk2 - w*0.34, P.gh - 0.35, st*(hz + 1.15), 0.12); lantern(hl, xk2 - w*0.34, P.gh - 0.85, st*(hz + 1.1), 1);
    }
    // ---- a string of lanterns that sags from this house to the middle of the street
    if(P.lan) P.lan.forEach(function(q){ var hh2 = H.near(sts[q[2] || 0].walls.filter(function(b){ return b.a1face === (st > 0 ? "z+" : "z-"); }), q[3] || 0, st*hz), N = 4, pz = st*hz, py = q[0], x0 = q[3] || 0;
      for(var i = 1; i <= N; i++){ var t = i/N, nz = st*(hz + q[1]*t), ny = q[0] - 1.5*Math.sin(t*Math.PI/2); bar(hh2, C.cap, x0, py, pz, x0, ny, nz, 0.07); lantern(hh2, x0, ny - 0.5, i < N ? nz : nz - st*0.35, 1.15); pz = nz; py = ny; } });
    bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 };
  };
})();
