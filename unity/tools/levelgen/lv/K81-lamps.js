// K81-lamps.js (U-301, L81 Lamp Square): g7uLampHouse81 = a brick town house with a shop front on its two camera faces, a slate mansard roof
// and a glowing glass lantern on top; g7uLampPlaza81 = the round paved square in the middle (ground only: paving, a stone ring, lamp
// posts; nothing to shoot, nothing that counts). Ground storey = 4 brick piers + 4 panels + 1 deck (the glass shop fronts are real panes);
// each upper storey = one brick body wearing a drawn facade (wall colour, corner stones, windows: b.tint is not exported to Unity), so a
// house goes over in one piece. Base rule: weak-tip, two bombs on one brick leg;
// P.stone (the corner houses A1, B1) = ground piers of pale rough-cut stone (key concrete), three bombs on one leg.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K81: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq, bar = H.bar;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] }, FS = ["x+", "z+", "x-", "z-"];
  var C = { cream:0xF3EBDC, stone:0xD8CDB8, stoneD:0xB3A68F, pave:0xE3D6BC, pave2:0xCDBB9A, slate:0x5F6872, slateD:0x474F59, win:0x54707C, lit:0xFFDB7A, frame:0x2F3A38, lead:0x3A4046, door:0x6B3A2A };
  // a decor box on face q of a member: u along the face, v up from its centre, w x h, t thick, off = proud of the face
  function fd(b, q, g, c, u, v, w, h, t, off){ var n = FN[q], X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
    kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  // a street lantern head: lit glass box, dark corner frame, small hood
  function lamp(h, x, y, z, s){ kd(h, "lit", C.lit, x, y + 0.75*s, z, 0.9*s, 1.3*s, 0.9*s);
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ kd(h, "ibox", C.lead, x + q[0]*0.46*s, y + 0.75*s, z + q[1]*0.46*s, 0.12*s, 1.4*s, 0.12*s); });
    kd(h, "box", C.lead, x, y + 0.05*s, z, 1.15*s, 0.16*s, 1.15*s); kd(h, "cone", C.lead, x, y + 1.75*s, z, 1.3*s, 0.7*s, 1.3*s); }
  function awning(w, q, c, yy, L){ var X = q[0] === "x", k, sg = FN[q][0] || FN[q][1]; for(k = 0; k < 4; k++){ var uu = (k - 1.5)*L/4, cc = k % 2 ? C.cream : c;
    if(X) kq(w, "box", cc, w.spawn.x + sg*(w.half[0] + 0.55), yy, w.spawn.z + uu, 1.15, 0.1, L/4, 0, 0, -sg*0.38); else kq(w, "box", cc, w.spawn.x + uu, yy, w.spawn.z + sg*(w.half[2] + 0.55), L/4, 0.1, 1.15, 0, sg*0.38, 0); } }

  V5_PARTS.g7uLampPlaza81 = function(P){ var r = P.r || 8.0, k, n = P.n || 6;
    var b = addBlock(0, -0.25, 0, 2*r*0.66, 0.5, 2*r*0.66, "base", {anchor:true});
    kd(b, "cyl", C.pave2, 0, 0.03, 0, 2*r, 0.06, 2*r); kd(b, "cyl", C.pave, 0, 0.05, 0, 2*r - 1.2, 0.08, 2*r - 1.2); kd(b, "cyl", C.pave2, 0, 0.07, 0, r*0.95, 0.08, r*0.95); kd(b, "cyl", C.pave, 0, 0.09, 0, r*0.8, 0.08, r*0.8);
    for(k = 0; k < 12; k++) kq(b, "box", C.pave2, Math.cos(k*Math.PI/6)*r*0.68, 0.1, Math.sin(k*Math.PI/6)*r*0.68, r*0.5, 0.05, 0.22, -k*Math.PI/6, 0, 0);
    kd(b, "cyl", C.stone, 0, 0.35, 0, 2.6, 0.7, 2.6); kd(b, "cyl", C.stoneD, 0, 0.72, 0, 2.0, 0.12, 2.0);                                     // the stone ring round the big lamp
    kd(b, "icyl", C.lead, 0, 2.2, 0, 0.34, 3.0, 0.34); lamp(b, 0, 3.6, 0, 1.15);
    for(k = 0; k < n; k++){ var a = (k + 0.5)*2*Math.PI/n, x = Math.cos(a)*(r - 1.3), z = Math.sin(a)*(r - 1.3);
      kd(b, "cyl", C.stoneD, x, 0.2, z, 0.7, 0.4, 0.7); kd(b, "icyl", C.lead, x, 1.5, z, 0.2, 2.4, 0.2); lamp(b, x, 2.6, z, 0.72); }
    return { w:2*r, d:2*r }; };

  V5_PARTS.g7uLampHouse81 = function(P){
    var n0 = blocks.length, hx = P.hx || 2.3, hz = P.hz || 2.3, ns = P.ns || 3, gh = P.gh || 5.6, fh = P.fh || 6.4, rh = P.rh || 2.8, c = P.c || 0xB4553D, aw = P.awn || 0x9C3B3B, sd = P.seed || 0, y = 0, f, k;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.5, 0.5, 2*hz + 0.5, "base", {anchor:true}); kd(base, "box", C.stone, 0, 0.1, 0, 2*hx + 0.4, 0.2, 2*hz + 0.4);
    var front = P.front || ["x+", "z+"], sk = { def:"wall" }; if(P.glass !== 0) front.forEach(function(q){ sk[q] = "glass"; });
    // ground storey
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:2, nz:2, pw:P.pw || 1.1, mw:0.8, fl:0, MT:api.mat(P.stone ? "concrete" : "brick"), deck:"mdB", skin:sk, mat:P.stone ? "concrete" : "brick", wall:"bkw", dk:0.5, tp:c, td:C.stone, tw:c });
    g.piers.forEach(function(p){ var w2 = 2*p.half[0]; if(P.stone){ kd(p, "box", C.stoneD, p.spawn.x, p.spawn.y, p.spawn.z, w2 + 0.04, gh - 0.5, w2 + 0.04); for(k = 0; k < 4; k++) kd(p, "box", k % 2 ? C.cream : C.stone, p.spawn.x, 0.1 + (k + 0.5)*(gh - 0.7)/4, p.spawn.z, w2 + 0.24, (gh - 0.7)/4 - 0.14, w2 + 0.24); return; }   // four courses of rough-cut stone, dark joints
      kd(p, "box", c, p.spawn.x, p.spawn.y, p.spawn.z, w2 + 0.05, gh - 0.5, w2 + 0.05);
      for(k = 0; k < 3; k++) kd(p, "ibox", C.cream, p.spawn.x, 1.3 + k*(gh - 2.0)/2, p.spawn.z, w2 + 0.13, 0.5, w2 + 0.13); kd(p, "box", C.stoneD, p.spawn.x, 0.35, p.spawn.z, w2 + 0.18, 0.7, w2 + 0.18); });
    g.walls.forEach(function(w){ var q = w.a1face, L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1]; fd(w, q, "box", c, 0, 0, L + 0.02, hh, 0.05);
      if(front.indexOf(q) < 0){ fd(w, q, "box", C.door, 0, -hh*0.27, L*0.4, hh*0.42, 0.1, 0.05); fd(w, q, "box", C.win, 0, hh*0.24, L*0.6, hh*0.2, 0.08, 0.05); return; }
      shop(w, q, L, hh, 0.05); });
    g.panes.forEach(function(w){ shop(w, w.a1face, 2*Math.max(w.half[0], w.half[2]), 2*w.half[1], 0.02); });
    function shop(w, q, L, hh, o){ fd(w, q, "lit", C.lit, 0, -hh*0.13, L*0.9, hh*0.1, 0.03, o); [-0.47, -0.16, 0.16, 0.47].forEach(function(s){ fd(w, q, "ibox", C.frame, s*L, 0, 0.11, hh, 0.1, o); });
      [-0.46, 0.1, 0.48].forEach(function(s){ fd(w, q, "ibox", C.frame, 0, s*hh, L, s < -0.4 ? hh*0.08 : 0.16, 0.12, o); }); awning(w, q, aw, w.spawn.y + hh*0.12, L + 0.5); }
    g.decks.forEach(function(d){ kd(d, "box", C.cream, 0, gh - 0.24, 0, 2*hx + 0.4, 0.44, 2*hz + 0.4); });
    y = gh;
    // upper storeys: one brick body each
    for(f = 1; f < ns; f++){ var b = mem(P.core || "g7uDoHead", 0, y + fh/2, 0, 2*hx - 0.02, fh - 0.02, 2*hz - 0.02, f, null, null, c), nr = Math.max(1, Math.round(fh/3.2)), r, L = 2*hx;
      kd(b, "box", c, 0, y + fh/2, 0, 2*hx, fh, 2*hz);
      [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(s){ for(k = 0; k < nr*2; k++) kd(b, "ibox", C.cream, s[0]*(hx - 0.42), y + (k + 0.5)*fh/(nr*2), s[1]*(hz - 0.42), 0.98, fh/(nr*2)*0.52, 0.98); });   // corner stones
      FS.forEach(function(q){ var vis = front.indexOf(q) >= 0; for(r = 0; r < nr; r++){ var v = -fh/2 + (r + 0.5)*fh/nr, wh = Math.min(2.0, fh/nr*0.62);
          [-1, 1].forEach(function(s){ var u = s*hx*0.3; if(vis) fd(b, q, "box", C.cream, u, v, 1.06, wh + 0.3, 0.06, 0.05); fd(b, q, "box", (f*2 + r + (s > 0 ? 1 : 0) + sd + (q[0] === "x" ? 2 : 0)) % 5 === 0 ? C.lit : C.win, u, v, 0.78, wh, 0.09, 0.05); });
          if(vis) fd(b, q, "ibox", C.cream, 0, v - wh/2 - 0.22, hx*1.15, 0.14, 0.22, 0.05); } });
      if(f === 1) front.forEach(function(q){ fd(b, q, "box", C.cream, 0, -fh/2 + 0.14, hx*1.25, 0.2, 0.75, 0.05); fd(b, q, "ibox", C.frame, 0, -fh/2 + 0.95, hx*1.2, 0.09, 0.07, 0.7); fd(b, q, "ibox", C.frame, 0, -fh/2 + 0.6, hx*1.2, 0.05, 0.05, 0.71); });   // iron balcony
      kd(b, "box", C.cream, 0, y + fh - 0.16, 0, 2*hx + 0.34, 0.3, 2*hz + 0.34); y += fh; }
    // mansard roof: one light body, four slate slopes with lead hips, dormers on the camera faces, the glass lantern
    var rb = mem("g7uShin", 0, y + rh/2, 0, 2*hx - 0.9, rh - 0.04, 2*hz - 0.9, ns, null, null, C.slateD), inx = 0.75, sl = Math.hypot(rh, inx), a = Math.atan2(inx, rh); kd(rb, "box", C.slate, 0, y + rh/2, 0, 2*hx - 0.84, rh, 2*hz - 0.84);
    [1, -1].forEach(function(s){ kq(rb, "box", C.slate, 0, y + rh/2, s*(hz - inx/2 - 0.06), 2*hx - inx - 0.1, sl, 0.2, 0, -s*a, 0); kq(rb, "box", C.slate, s*(hx - inx/2 - 0.06), y + rh/2, 0, 2*hz - inx - 0.1, sl, 0.2, Math.PI/2, -s*a, 0);
      [1, -1].forEach(function(t){ bar(rb, C.slateD, s*(hx - 0.22), y, t*(hz - 0.22), s*(hx - inx + 0.02), y + rh, t*(hz - inx + 0.02), 0.5); }); });
    kd(rb, "box", C.cream, 0, y + rh, 0, 2*(hx - inx) + 0.5, 0.22, 2*(hz - inx) + 0.5);
    front.forEach(function(q){ var n = FN[q], X = !!n[0], e = (X ? hx : hz) - 0.28, dx = X ? n[0]*e : 0, dz = X ? 0 : n[1]*e;
      kd(rb, "box", C.cream, dx, y + 1.05, dz, X ? 0.7 : 1.3, 1.5, X ? 1.3 : 0.7); kd(rb, "lit", C.lit, dx + n[0]*0.34, y + 1.0, dz + n[1]*0.34, X ? 0.08 : 0.8, 1.0, X ? 0.8 : 0.08);
      kd(rb, "box", C.slateD, dx, y + 1.86, dz, X ? 0.9 : 1.5, 0.16, X ? 1.5 : 0.9); });
    lamp(rb, 0, y + rh + 0.1, 0, P.ls || 1.5);
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    return { w:2*hx + 1, d:2*hz + 1 };
  };
  // two houses wall to wall (P.ax = "x" | "z"), each with its own colour and lantern: one building, so they go over together
  V5_PARTS.g7uLampPair81 = function(P){ var hx = P.hx || 2.2, n = blocks.length, X = P.ax === "x";
    V5_PARTS.g7uLampHouse81(Object.assign({}, P, P.one)); v5Shift(n, X ? -hx : 0, X ? 0 : -hx); n = blocks.length;
    V5_PARTS.g7uLampHouse81(Object.assign({}, P, P.two)); v5Shift(n, X ? hx : 0, X ? 0 : hx); return { w:X ? 4*hx + 1 : 2*hx + 1, d:X ? 2*hx + 1 : 4*hx + 1 }; };
})();
