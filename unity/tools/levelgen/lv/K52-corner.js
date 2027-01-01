// U-301 L52 Corner Bakery: two kinds.
//   g7uCorner52  a street-corner tower: four thick brick piers and shop panes on the ground, a light shaft (hidden cores) dressed as brick
//                with wide glass bays, a round glass oriel up its street corner (+x +z) under a pointed roof.
//     P = { hx, hz, gh, sh, ns, att:[half, height], pw, bg0 }
//   g7uWing52    a long shop wing, brick, flat roof: P = { ax:"x"|"z" (its long axis), hl, hd (half length / depth), gh, fh, up, np (piers on
//                a long side), pw, st:[face, ...] (street faces: shop panes and awnings; the other faces are brick), tw, awn, bg }
(function(){ if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined") return;
  // decor colours below are the colours meant to be SEEN: the page draws a decor colour as linear light (the exporter writes what is drawn), so they
  // go in through the inverse curve; member tints stay as they are
  var LN = {}, ln = function(c){ if(LN[c] != null) return LN[c]; var o = 0; [16, 8, 0].forEach(function(s){ var v = ((c >> s) & 255)/255; v = v <= 0.04045 ? v/12.92 : Math.pow((v + 0.055)/1.055, 2.4); o |= Math.round(v*255) << s; }); return (LN[c] = o); };
  var H = A1.h, api = M14.api, mem = H.mem, kd = function(h, g, c){ var a = [].slice.call(arguments); a[2] = ln(c); return l6KdAdd.apply(null, a); },
    kq = function(h, g, c){ var a = [].slice.call(arguments); a[2] = ln(c); return H.kq.apply(null, a); }, bar = function(h, c){ var a = [].slice.call(arguments); a[1] = ln(c); return H.bar.apply(null, a); };
  var C = { brick:0xB65A40, brickD:0x8A4030, brickL:0xC97B5A, stone:0xE6DAC2, stoneD:0xBBA98C, glass:0x5E8791, glassL:0x86AEB2, frame:0x3C4A4A, roof:0x4D6B5E, roofD:0x3A5348, gold:0xE2B04A, bread:0xD9964A, breadD:0xB87331, cream:0xF6EDDA, warm:0xFFC866, red:0xC8473A, dark:0x35302C };
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor && !blocks[q].bgFix) blocks[q].bg = g; };
  var FN = { "z+":[0,1], "z-":[0,-1], "x+":[1,0], "x-":[-1,0] };
  function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + t/2 + (off || 0);
    kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  // a striped awning over a shop front: on the outer face `f` of host b, centre u along the face, L wide, its top edge at y
  function awning(b, f, u, L, y, e, col, reach){ var n = FN[f], X = !!n[0], ns = Math.max(3, Math.round(L/0.75)); reach = reach || 1.3;
    for(var s = 0; s < ns; s++){ var q = u + (s - (ns - 1)/2)*L/ns, c = s % 2 ? C.cream : col, r = reach*0.5;
      kq(b, "box", c, X ? n[0]*(e + r*0.94) : q, y - 0.28, X ? q : n[1]*(e + r*0.94), X ? reach : L/ns, 0.1, X ? L/ns : reach, 0, X ? 0 : n[1]*0.38, X ? -n[0]*0.38 : 0);
      kd(b, "ibox", c, X ? n[0]*(e + reach*0.93) : q, y - 0.66, X ? q : n[1]*(e + reach*0.93), X ? 0.08 : L/ns, 0.3, X ? L/ns : 0.08); } }
  V5_PARTS.g7uCorner52 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, gh = P.gh, sh = P.sh, ns = P.ns, y = gh, k, i, j, sx = 2*hx, sz = 2*hz;
    var base = addBlock(0, -0.25, 0, sx + 1.4, 0.5, sz + 1.4, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.08, 0, sx + 1.2, 0.18, sz + 1.2);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:2, nz:2, pw:P.pw, mw:P.pw, fl:0, MT:Object.assign({}, api.mat("brick"), { deck:"mdC" }), mat:"brick", skin:"glass", dk:1.0, tp:C.brickD, td:C.stone });
    g.piers.forEach(function(p){ var w = 2*p.half[0]; [0.45, gh - 1.35].forEach(function(v, n){ kd(p, "box", C.stone, p.spawn.x, v, p.spawn.z, w + 0.3, n ? 0.6 : 0.9, w + 0.3); });
      for(var c = 0; c < 4; c++) kd(p, "ibox", C.stoneD, p.spawn.x, 1.9 + c*(gh - 4.0)/4 + 0.3, p.spawn.z, w + 0.12, 0.26, w + 0.12); });
    g.panes.forEach(function(q){ var X = q.a1face[0] === "x", L = 2*Math.max(q.half[0], q.half[2]), hh = q.half[1], street = q.a1face === "x+" || q.a1face === "z+";
      onF(q, "box", C.brickD, 0, -hh + 0.4, L, 0.8, 0.14); onF(q, "box", C.frame, 0, hh - 0.3, L, 0.6, 0.16); onF(q, "box", C.frame, 0, hh*0.3, L, 0.2, 0.14);
      [-0.5, 0, 0.5].forEach(function(u){ onF(q, "ibox", C.frame, u*(L - 0.16), 0.2, 0.14, 2*hh - 1.0, 0.14); });
      if(street){ awning(q, q.a1face, 0, L + 0.5, 5.2, X ? hx : hz, C.red, 1.9);
        for(var b = 0; b < 3; b++){ var u2 = (b - 1)*L*0.3; kd(q, "sph", b % 2 ? C.breadD : C.bread, X ? hx - 0.5 : u2, 1.35, X ? u2 : hz - 0.5, 0.75, 0.5, 0.75); } } });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.stone, 0, gh - 0.5, 0, sx + 0.5, 1.0, sz + 0.5); kd(d, "box", C.stoneD, 0, gh - 0.95, 0, sx + 0.7, 0.2, sz + 0.7); });
    // the shaft: 2 x 2 light cores per section; brick corner strips, two floors of wide glass bays with brick spandrels
    var secs = [];
    for(k = 0; k < ns; k++){ var cs = [];
      for(i = 0; i < 2; i++) for(j = 0; j < 2; j++){ var q2 = mem("g7uPtCore", (i - 0.5)*hx, y + sh/2, (j - 0.5)*hz, hx - 0.02, sh - 0.02, hz - 0.02, k + 1, null, null, C.brick); q2.hp = q2.hp0 = q2.hp*8; cs.push(q2); }
      [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], e = X ? hx : hz, L = X ? sz : sx, at = function(u){ return H.near(cs, X ? f[0]*hx : u, X ? u : f[1]*hz); };
        var put = function(c, u, v, w, h, t, g2){ kd(at(u), g2 || "box", c, X ? f[0]*(e + t/2) : u, y + v, X ? u : f[1]*(e + t/2), X ? t : w, h, X ? w : t); };
        [-1, 1].forEach(function(s){ put(C.brick, s*(L/2 - 0.55), sh/2, 1.1, sh, 0.34); put(C.brickD, s*L*0.17, sh/2, 0.36, sh, 0.3); });
        for(var fl = 0; fl < 2; fl++){ var v0 = fl*sh/2;
          [-1, 1].forEach(function(s){ put(C.brickL, s*L/4, v0 + 0.55, L/2, 1.1, 0.24); put(C.glass, s*L/4, v0 + 1.1 + (sh/2 - 1.1)/2, L/2, sh/2 - 1.1, 0.1); put(C.frame, s*L*0.32, v0 + 1.1 + (sh/2 - 1.1)/2, 0.1, sh/2 - 1.1, 0.16, "ibox"); put(C.stone, s*L/4, v0 + 1.14, L/2, 0.14, 0.34, "ibox"); });
          put(C.glassL, 0, v0 + 1.1 + (sh/2 - 1.1)/2, L*0.3, sh/2 - 1.1, 0.12); } });
      // the round oriel up the street corner
      var oc = H.near(cs, hx, hz), ox = hx - 0.35, oz = hz - 0.35;
      kd(oc, "cyl", C.glassL, ox, y + sh/2, oz, 3.7, sh, 3.7);
      for(var r = 0; r < 2; r++){ kd(oc, "cyl", C.brick, ox, y + r*sh/2 + 0.5, oz, 3.9, 1.0, 3.9); kd(oc, "cyl", C.stone, ox, y + r*sh/2 + 1.06, oz, 4.1, 0.16, 4.1); }
      secs.push(cs); y += sh; }
    var rf = secs[ns - 1], top = H.near(rf, 0, 0), oc2 = H.near(rf, hx, hz);
    kd(top, "box", C.stone, 0, y - 0.1, 0, sx + 1.1, 0.5, sz + 1.1);
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ kd(H.near(rf, f[0]*hx, f[1]*hz), "box", C.stoneD, f[0]*(hx + 0.35), y + 0.65, f[1]*(hz + 0.35), f[0] ? 0.3 : sx + 1.0, 1.0, f[0] ? sz + 1.0 : 0.3); });
    // the attic (a member, it counts in the height) under a copper-green hipped roof; the oriel's own pointed cap with a wheat-gold ball
    var at2 = P.att || [2.5, 4.4], a = mem("g7uPtCore", 0, y + at2[1]/2, 0, 2*at2[0], at2[1], 2*at2[0], ns + 1, null, null, C.brick); a.hp = a.hp0 = a.hp*8;
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0]; kd(a, "box", C.warm, X ? f[0]*(at2[0] + 0.03) : 0, y + at2[1]*0.5, X ? 0 : f[1]*(at2[0] + 0.03), X ? 0.1 : 2.6, 2.0, X ? 2.6 : 0.1); kd(a, "ibox", C.frame, X ? f[0]*(at2[0] + 0.06) : 0, y + at2[1]*0.5, X ? 0 : f[1]*(at2[0] + 0.06), X ? 0.12 : 0.12, 2.0, 0.12); });
    kd(a, "cone", C.roof, 0, y + at2[1] + 2.3, 0, 2*at2[0] + 0.7, 4.6, 2*at2[0] + 0.7); kd(a, "box", C.stone, 0, y + at2[1] + 0.05, 0, 2*at2[0] + 0.7, 0.36, 2*at2[0] + 0.7); kd(a, "sph", C.gold, 0, y + at2[1] + 4.8, 0, 0.7, 0.7, 0.7);
    kd(oc2, "cyl", C.stone, hx - 0.35, y + 0.2, hz - 0.35, 4.4, 0.5, 4.4); kd(oc2, "cone", C.roof, hx - 0.35, y + 3.0, hz - 0.35, 4.3, 5.2, 4.3); kd(oc2, "cone", C.roofD, hx - 0.35, y + 2.9, hz - 0.35, 4.3, 5.0, 4.3, 0, Math.PI/4, 0); kd(oc2, "sph", C.gold, hx - 0.35, y + 5.8, hz - 0.35, 0.8, 0.8, 0.8);
    // the shop sign: a big loaf on a round board at the street corner, over the awnings
    var pc = H.near(g.piers, hx, hz), bx = hx + 0.2, bz = hz + 0.2; kd(pc, "cyl", C.cream, bx, 6.5, bz, 3.0, 0.3, 3.0, 0, Math.PI/4, Math.PI/2); kd(pc, "cyl", C.gold, bx - 0.05, 6.5, bz - 0.05, 3.3, 0.24, 3.3, 0, Math.PI/4, Math.PI/2);
    [-0.7, 0, 0.7].forEach(function(u, n){ kd(pc, "sph", n % 2 ? C.bread : C.breadD, bx + 0.25 + u*0.7, 6.5 + (n % 2 ? 0.12 : 0), bz + 0.25 - u*0.7, 1.15, 0.95, 1.15); });
    bgSet(n0, P.bg0 || 520);
    return { w:sx + 2, d:sz + 2 };
  };
  V5_PARTS.g7uWing52 = function(P){
    var n0 = blocks.length, X0 = P.ax === "x", hl = P.hl, hd = P.hd, hx = X0 ? hl : hd, hz = X0 ? hd : hl, np = P.np || 4, y = 0, f, sts = [], st = P.st || ["z+"], tw = P.tw || C.brickL, aw = P.awn || C.red;
    addBlock(0, -0.25, 0, 2*hx + 0.4, 0.5, 2*hz + 0.4, "base", {anchor:true});
    var sk = { def:"wall" }; st.forEach(function(s){ sk[s] = "glass"; });
    for(f = 0; f <= P.up; f++){ var h = f ? P.fh : P.gh;
      var s = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:X0 ? np : 2, nz:X0 ? 2 : np, pw:f ? 0.9 : P.pw, mw:f ? 0.8 : P.pw, fl:f, MT:api.mat("brick"), mat:"brick", wall:"bkw", deck:"mdB", skin:f ? "wall" : sk, dk:0.4, split:X0 ? [2, 1] : [1, 2], tp:C.brickD, td:C.stone, tw:tw });
      sts.push(s);
      s.piers.forEach(function(p){ var w = 2*p.half[0]; kd(p, "box", C.stone, p.spawn.x, y + 0.25, p.spawn.z, w + 0.12, 0.5, w + 0.12); kd(p, "box", C.stone, p.spawn.x, y + h - 0.6, p.spawn.z, w + 0.12, 0.3, w + 0.12); });
      s.walls.forEach(function(q){ var L = 2*Math.max(q.half[0], q.half[2]), nw = Math.max(1, Math.round(L/2.2));
        for(var i = 0; i < nw; i++){ var u = (i - (nw - 1)/2)*L/nw; onF(q, "box", C.stone, u, 0.2, 1.35, 2.2, 0.08); onF(q, "box", (i + f) % 3 ? C.glass : C.warm, u, 0.2, 1.05, 1.9, 0.12); onF(q, "ibox", C.frame, u, 0.2, 0.08, 1.9, 0.16); } });
      s.panes.forEach(function(q){ var X = q.a1face[0] === "x", L = 2*Math.max(q.half[0], q.half[2]), hh = q.half[1];
        onF(q, "box", C.brickD, 0, -hh + 0.35, L, 0.7, 0.14); onF(q, "box", C.frame, 0, hh - 0.3, L, 0.6, 0.16); [-0.5, 0, 0.5].forEach(function(u){ onF(q, "ibox", C.frame, u*(L - 0.12), 0, 0.12, 2*hh - 0.4, 0.14); });
        awning(q, q.a1face, X ? q.spawn.z : q.spawn.x, L + 0.3, y + h - 0.95, X ? hx : hz, aw); });
      y += h; }
    var td = sts[P.up].decks, tp = H.near(td, 0, 0);
    td.forEach(function(d){ kd(d, "box", C.stoneD, d.spawn.x, y + 0.12, d.spawn.z, 2*d.half[0] + 0.3, 0.26, 2*d.half[2] + 0.3); });
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(q){ var X = !!q[0]; [-1, 1].forEach(function(e){ var L = X ? hz : hx, hst = H.near(td, X ? q[0]*hx : e*L/2, X ? e*L/2 : q[1]*hz);
      kd(hst, "box", C.stone, X ? q[0]*(hx + 0.1) : e*L/2, y + 0.65, X ? e*L/2 : q[1]*(hz + 0.1), X ? 0.34 : L + 0.1, 0.9, X ? L + 0.1 : 0.34); }); });
    [-0.55, 0.5].forEach(function(u, n){ var x = X0 ? u*hl : -hd*0.25, z = X0 ? -hd*0.25 : u*hl; kd(H.near(td, x, z), "box", C.brickD, x, y + 1.4, z, 1.1, 2.4, 1.1); kd(H.near(td, x, z), "box", C.stone, x, y + 2.7, z, 1.4, 0.3, 1.4); });
    bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 };
  };
})();
