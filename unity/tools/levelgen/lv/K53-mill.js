// U-301 L53 Mill Lofts: a brick mill turned into lofts. Long axis z, thickness x. P = { hx, hz, gh, np (piers along z), nx (piers along x, default 2: a mill whose long axis is x has nx 4, np 2), pw, bg0,
//   storeys: { n, fh }                     -> real brick storeys over the ground storey (mills B, C)
//   shaft:   { sh, n, tower:{ n, hz, z } } -> light sections dressed as brick (mill A): n full-length sections, then n more of a loft tower
//   mat "brick" | "concrete" (ground piers), saw (teeth of a north-light roof along z), stack (a brick chimney, decor), dock (faces with a loading dock) }
(function(){ if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined") return;
  // decor colours are the colours meant to be SEEN (the page draws them as linear light and the exporter writes what is drawn)
  var LN = {}, ln = function(c){ if(LN[c] != null) return LN[c]; var o = 0; [16, 8, 0].forEach(function(s){ var v = ((c >> s) & 255)/255; v = v <= 0.04045 ? v/12.92 : Math.pow((v + 0.055)/1.055, 2.4); o |= Math.round(v*255) << s; }); return (LN[c] = o); };
  var H = A1.h, api = M14.api, mem = H.mem, kd = function(h, g, c){ var a = [].slice.call(arguments); a[2] = ln(c); return l6KdAdd.apply(null, a); },
    kq = function(h, g, c){ var a = [].slice.call(arguments); a[2] = ln(c); return H.kq.apply(null, a); };
  var C = { brick:0xA94E38, brickD:0x7D3628, brickL:0xC26B4E, stone:0xD9CDB6, stoneD:0xA79A82, conc:0xB7B3AB, concD:0x86837C, glass:0x54747C, glassL:0x8FB4B8, warm:0xFFC466, frame:0x2F3536, roof:0x525B60, roofD:0x3C4448, dock:0x6F6A62, door:0x3E6A62, iron:0x2B2F31 };
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor && !blocks[q].bgFix) blocks[q].bg = g; };
  var FN = { "z+":[0,1], "z-":[0,-1], "x+":[1,0], "x-":[-1,0] };
  function onF(b, g, c, u, v, w, h, t){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + t/2;
    kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  // one tall mill window (arched head, small panes) on host b: outer face f at distance e from the part's axis, centre u, sill y0, w x h
  function win(b, f, e, u, y0, w, h, lit){ var n = FN[f], X = !!n[0], P = function(g, c, du, v, ww, hh, t){ kd(b, g, c, X ? n[0]*(e + t/2) : u + du, v, X ? u + du : n[1]*(e + t/2), X ? t : ww, hh, X ? ww : t); };
    P("box", C.stone, 0, y0 + h/2, w + 0.3, h + 0.1, 0.07); P("box", lit ? C.warm : C.glass, 0, y0 + h/2, w, h - 0.2, 0.11);
    P("ibox", C.frame, 0, y0 + h/2, 0.1, h - 0.2, 0.16); P("ibox", C.frame, 0, y0 + h*0.36, w, 0.09, 0.16); P("ibox", C.frame, 0, y0 + h*0.68, w, 0.09, 0.16);
    P("box", C.brickL, 0, y0 + h + 0.18, w + 0.5, 0.34, 0.13); P("ibox", C.stone, 0, y0 - 0.06, w + 0.5, 0.18, 0.2); }
  V5_PARTS.g7uMill53 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, gh = P.gh, np = P.np || 4, nx = P.nx || 2, sp = nx > 2 ? [2, 1] : [1, 2], y = gh, k, i, j, f, dock = P.dock || [], conc = P.mat === "concrete", T = P.shaft && P.shaft.tower;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.0, 0.5, 2*hz + 1.0, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.05, 0, 2*hx + 0.9, 0.16, 2*hz + 0.9);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:nx, nz:np, pw:P.pw, mw:P.pw, fl:0, MT:Object.assign({}, api.mat(conc ? "concrete" : "brick"), { deck:conc ? "mdC" : "mdB" }), mat:"brick", wall:"bkw", skin:"wall", dk:conc ? 0.8 : 0.5, split:sp, tp:C.brickD, td:C.stone });
    g.piers.forEach(function(p){ var w = 2*p.half[0]; kd(p, "box", conc ? C.concD : C.stone, p.spawn.x, 0.4, p.spawn.z, w + 0.24, 0.8, w + 0.24); kd(p, "box", conc ? C.conc : C.stone, p.spawn.x, gh - (conc ? 1.15 : 0.85), p.spawn.z, w + 0.24, 0.5, w + 0.24); });
    g.walls.forEach(function(q){ var X = q.a1face[0] === "x", L = 2*Math.max(q.half[0], q.half[2]), hh = q.half[1], e = X ? hx : hz;
      if(dock.indexOf(q.a1face) >= 0){ onF(q, "box", C.stone, 0, -hh*0.18, L*0.82, hh*1.62, 0.08); onF(q, "box", C.door, 0, -hh*0.2, L*0.74, hh*1.55, 0.14); for(k = 0; k < 4; k++) onF(q, "ibox", C.iron, 0, -hh*0.85 + k*hh*0.4, L*0.74, 0.08, 0.18);
        kd(q, "box", C.dock, q.spawn.x + FN[q.a1face][0]*0.75, 0.3, q.spawn.z + FN[q.a1face][1]*0.75, X ? 1.3 : L, 0.6, X ? L : 1.3);
        kd(q, "box", C.iron, q.spawn.x + FN[q.a1face][0]*0.85, gh - 1.55, q.spawn.z + FN[q.a1face][1]*0.85, X ? 1.5 : L + 0.3, 0.16, X ? L + 0.3 : 1.5); }
      else win(q, q.a1face, e, X ? q.spawn.z : q.spawn.x, 1.1, Math.min(2.2, L*0.7), gh - 2.6, (k = (k || 0) + 1) % 3 === 0); });
    if(conc) g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; });
    g.decks.forEach(function(d){ kd(d, "box", conc ? C.conc : C.stone, d.spawn.x, gh - 0.25, d.spawn.z, 2*d.half[0] + 0.3, 0.5, 2*d.half[2] + 0.3); });
    bgSet(n0, P.bg0);
    var topH = [], top;
    if(P.storeys){ var S = P.storeys, sts = [];   // real brick storeys
      for(f = 0; f < S.n; f++){ var s = H.boxSt({ y0:y, h:S.fh, hx:hx, hz:hz, nx:nx, nz:np, pw:0.9, mw:0.8, fl:f + 1, MT:api.mat("brick"), mat:"brick", wall:"bkw", deck:"mdB", skin:"wall", dk:0.4, split:sp, tp:C.brickD, td:C.stone }); sts.push(s);
        s.piers.forEach(function(p){ kd(p, "box", C.stone, p.spawn.x, y + S.fh - 0.62, p.spawn.z, 2*p.half[0] + 0.14, 0.3, 2*p.half[2] + 0.14); });
        s.walls.forEach(function(q, n){ var X = q.a1face[0] === "x", L = 2*Math.max(q.half[0], q.half[2]); win(q, q.a1face, X ? hx : hz, X ? q.spawn.z : q.spawn.x, y + 0.75, Math.min(2.2, L*0.72), S.fh - 1.85, (n + f) % 4 === 1); });
        y += S.fh; }
      topH = sts[S.n - 1].decks; bgSet(n0, P.bg0); }
    if(P.shaft){ var A = P.shaft, nz = 2, secs = [];
      var sect = function(zc, hz1, fl){ var cs = [], m = hz1 > 4 ? 2 : 1;
        for(i = 0; i < 2; i++) for(j = 0; j < 2*m; j++){ var q = mem("g7uPtCore", (i - 0.5)*hx, y + A.sh/2, zc + (j - (2*m - 1)/2)*hz1/m, hx - 0.02, A.sh - 0.02, hz1/m - 0.02, fl, null, null, C.brick); q.hp = q.hp0 = q.hp*8; cs.push(q); }
        [["x+", hx, hz1], ["x-", hx, hz1], ["z+", hz1, hx], ["z-", hz1, hx]].forEach(function(F){ var n = FN[F[0]], X = !!n[0], L = 2*F[2], nb = Math.max(2, Math.round(L/2.9)), at = function(u){ return H.near(cs, X ? n[0]*hx : u, X ? zc + u : zc + n[1]*hz1); };
          var put = function(c, u, v, w, h, t){ kd(at(u), "box", c, X ? n[0]*(hx + t/2) : u, y + v, X ? zc + u : zc + n[1]*(hz1 + t/2), X ? t : w, h, X ? w : t); };
          for(i = 0; i < nb; i++) put(C.brick, (i - (nb - 1)/2)*L/nb, A.sh/2, L/nb, A.sh, 0.06);
          for(i = 0; i <= nb; i++) put(C.brickD, Math.max(-L/2 + 0.35, Math.min(L/2 - 0.35, -L/2 + i*L/nb)), A.sh/2, 0.6, A.sh, 0.34);
          for(k = 0; k < 2; k++) for(i = 0; i < nb; i++){ var u = (i - (nb - 1)/2)*L/nb, h0 = at(u), o = zc*(X ? 1 : 0); win(h0, F[0], X ? hx + 0.06 : Math.abs(zc*n[1] + hz1) + 0.06, X ? zc + u : u, y + k*A.sh/2 + 0.7, L/nb - 1.0, A.sh/2 - 1.5, (i*3 + k + fl) % 5 === 1); void o; }
          put(C.stone, 0, A.sh - 0.12, L + 0.3, 0.24, 0.42); });
        y += A.sh; return cs; };
      for(k = 0; k < A.n; k++) secs.push(sect(0, hz, k + 1)), k = secs.length - 1;
      var body = secs[secs.length - 1];
      if(T){ var yb = y; body.forEach(function(b){ if(Math.abs(b.spawn.z - T.z) > T.hz) { kd(b, "box", C.roof, b.spawn.x, yb + 0.1, b.spawn.z, 2*b.half[0] + 0.1, 0.24, 2*b.half[2] + 0.1); } });
        for(var t = 0; t < T.n; t++) secs.push(sect(T.z, T.hz, A.n + t + 1));
        [1, -1].forEach(function(s){ var zz = (s > 0 ? hz : -hz), h1 = H.near(body, s*hx, -T.z); kd(h1, "box", C.stoneD, s*(hx + 0.1), yb + 0.6, (T.z > 0 ? -hz + T.z - T.hz : hz + T.z + T.hz)/2, 0.3, 1.0, 2*hz - 2*T.hz); void zz; });
        kd(H.near(body, 0, T.z > 0 ? -hz : hz), "box", C.stoneD, 0, yb + 0.6, T.z > 0 ? -hz - 0.1 : hz + 0.1, 2*hx + 0.5, 1.0, 0.3); }
      topH = secs[secs.length - 1]; bgSet(n0, P.bg0); }
    top = H.near(topH, 0, T ? T.z : 0); var cz = T ? T.z : 0, hz2 = T ? T.hz : hz;
    // the roof: a slab and a parapet; a north-light roof (teeth along z) or a plant room and a brick chimney
    topH.forEach(function(d){ kd(d, "box", C.roof, d.spawn.x, y + 0.1, d.spawn.z, 2*d.half[0] + 0.1, 0.24, 2*d.half[2] + 0.1); });
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(q){ var X = !!q[0]; kd(H.near(topH, q[0]*hx, cz + q[1]*hz2), "box", C.stone, q[0]*(hx + 0.08), y + 0.55, cz + q[1]*(hz2 + 0.08), X ? 0.34 : 2*hx + 0.5, 0.9, X ? 2*hz2 + 0.5 : 0.34); });
    if(P.saw){ var pz = (2*hz2 - 0.6)/P.saw, ht = Math.min(2.6, pz*0.7); for(k = 0; k < P.saw; k++){ var z0 = cz - hz2 + 0.3 + (k + 0.5)*pz, h3 = H.near(topH, 0, z0);
      kd(h3, "prism", k % 2 ? C.roof : C.roofD, 0, y + 0.9 + ht/2, z0, 2*hx - 0.5, ht, pz); kq(h3, "box", C.glassL, 0, y + 0.95 + ht/2, z0 + pz/4 + 0.06, 2*hx - 0.9, 0.1, Math.hypot(ht, pz/2)*0.8, 0, Math.atan2(ht, pz/2), 0); } }
    else { kd(top, "box", C.brickL, -hx*0.2, y + 1.5, cz, hx*1.1, 2.6, Math.min(3.4, hz2)); kd(top, "box", C.stoneD, -hx*0.2, y + 2.9, cz, hx*1.1 + 0.4, 0.25, Math.min(3.4, hz2) + 0.4); }
    if(P.stack){ var q3 = P.stack, h4 = H.near(topH, q3[0], q3[1]); kd(h4, "cyl", C.brickD, q3[0], y + q3[2]/2, q3[1], 1.7, q3[2], 1.7); kd(h4, "cyl", C.stone, q3[0], y + q3[2] - 0.5, q3[1], 2.05, 0.5, 2.05); kd(h4, "cyl", C.brickL, q3[0], y + q3[2]*0.6, q3[1], 1.85, 0.5, 1.85); }
    bgSet(n0, P.bg0);
    return { w:2*hx + 2, d:2*hz + 2 };
  };
})();
