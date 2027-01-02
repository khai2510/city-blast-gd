// K63-tower.js (U-301, L63 and the later levels of this set): a small toolkit for shafts built of hollow core boxes (A1.h.t63), and
// g7uCivic63 = a brick civic tower: thick brick piers round the ground storey, arches on the street faces, closed brick walls on the back,
// cream stone bands and paired windows above, clocks under a green hipped roof.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K63: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq, T = A1.h.t63 = {};
  // the member takes k TNT in one blast (the same rule as base.pierTnt)
  T.tnt = function(b, k){ var per = api.perTnt ? api.perTnt(b) : 246; b.hp = b.hp0 = Math.max(1, per*(k - 1) + per*0.6); return b; };
  T.F = function(hx, hz, cx, cz){ return [["x+", 1, 1], ["x-", 1, -1], ["z+", 0, 1], ["z-", 0, -1]].map(function(q){ return { n:q[0], X:!!q[1], s:q[2], e:q[1] ? hx : hz, L:q[1] ? 2*hz : 2*hx, cx:cx || 0, cz:cz || 0 }; }); };
  // decor on a face: u along the face, y world height of its centre, w x h, t thick, off proud of the face. cs = host member or list (nearest)
  T.on = function(cs, f, g, c, u, y, w, h, t, off){ var d = f.s*(f.e + (off || 0) + t/2), x = f.cx + (f.X ? d : u), z = f.cz + (f.X ? u : d), b = cs.length ? H.near(cs, f.cx + (f.X ? f.s*f.e*0.9 : u), f.cz + (f.X ? u : f.s*f.e*0.9)) : cs;
    kd(b, g, c, x, y, z, f.X ? t : w, h, f.X ? w : t); return b; };
  T.slab = function(w, d, cx, cz, col){ var b = addBlock(cx || 0, -0.25, cz || 0, w, 0.5, d, "base", {anchor:true}); kd(b, "box", col || 0xB9B2A4, cx || 0, 0.1, cz || 0, w - 0.1, 0.2, d - 0.1); return b; };
  T.pier = function(key, x, z, wx, wz, y0, h, fl, tint, k){ var p = mem(key, x, y0 + h/2, z, wx, h, wz, fl, null, null, tint); if(k) T.tnt(p, k); return p; };
  T.deck = function(x, y, z, sx, sy, sz, fl, tint, k){ var d = mem("concrete", x, y + sy/2, z, sx, sy, sz, fl, null, null, tint); if(k) T.tnt(d, k); else d.hp = d.hp0 = d.hp*4; return d; };
  // o = { y0, y1, ns, hx, hz, gx, gz, cx, cz, fl, col, key, chp, sk (TNT per box: then a pile on the body is never cheaper than the feet) } -> sections, each a list of core boxes with .y .h
  // o.mono = a height: one block per section of about that height, with reinforced joints: a charge on the body never cuts the tower, only its feet do
  // body of a tower with reinforced joints (bond "core" = twice the strength of plain concrete): same weight and look as g7uPtCore
  MEMBERS.g7uRcCore = Object.assign({}, MEMBERS.g7uPtCore, { bond:"core" }); MATS.g7uRcCore = MATS.g7uPtCore;
  T.shaft = function(o){ if(o.mono){ o.key = o.key || "g7uRcCore"; o.sk = o.sk || 12; o.gx = o.gz = 1; o.ns = Math.max(1, Math.round((o.y1 - o.y0)/o.mono)); } var out = [], sh = (o.y1 - o.y0)/o.ns, y = o.y0, cx = o.cx || 0, cz = o.cz || 0, gx = o.gx || 2, gz = o.gz || 2, wx = 2*o.hx/gx, wz = 2*o.hz/gz, k, i, j;
    for(k = 0; k < o.ns; k++){ var cs = []; for(i = 0; i < gx; i++) for(j = 0; j < gz; j++){ var q = mem(o.key || "g7uPtCore", cx - o.hx + (i + 0.5)*wx, y + sh/2, cz - o.hz + (j + 0.5)*wz, wx - 0.02, sh - 0.02, wz - 0.02, (o.fl || 1) + k, null, null, o.col); if(o.sk) T.tnt(q, o.sk); else q.hp = q.hp0 = q.hp*(o.chp || 8); cs.push(q); }
      cs.y = y; cs.h = sh; out.push(cs); y += sh; }
    return out; };
  T.bg = function(n0, g){ for(var k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = g; };
  T.clock = function(cs, f, y, D, face, ink){ var x = f.cx + (f.X ? f.s*(f.e + 0.2) : 0), z = f.cz + (f.X ? 0 : f.s*(f.e + 0.2)), rx = f.X ? 0 : Math.PI/2, rz = f.X ? Math.PI/2 : 0, b = H.near(cs, x, z), k, o = 0.12;
    kd(b, "cyl", ink, x, y, z, D + 0.4, 0.2, D + 0.4, rx, 0, rz); kd(b, "cyl", face, x + (f.X ? f.s*o : 0), y, z + (f.X ? 0 : f.s*o), D, 0.2, D, rx, 0, rz);
    for(k = 0; k < 4; k++){ var a = k*Math.PI/2, u = Math.sin(a)*D*0.38, v = Math.cos(a)*D*0.38; T.on(b, f, "ibox", ink, u, y + v, 0.22, 0.22, 0.1, 0.42); }
    T.on(b, f, "ibox", ink, 0, y + D*0.16, 0.16, D*0.34, 0.1, 0.42); T.on(b, f, "ibox", ink, D*0.11, y, D*0.24, 0.14, 0.1, 0.42); };

  V5_PARTS.g7uCivic63 = function(P){
    var n0 = blocks.length, hx = P.hx || 4.5, hz = P.hz || 4.5, gh = P.gh || 7.5, hs = P.hs || 52, ns = P.ns || 6, pw = P.pw || 1.5, n = P.n || 3, k, i, b,
      C = Object.assign({ brick:0xB9583E, brickD:0x96432F, cream:0xF3E8D0, creamD:0xD9CBAE, glass:0x4C5F66, lit:0xFFE0A0, roof:0x5E8C74, roofD:0x4A7360, door:0x5A3A2A, ink:0x3A2A26, stone:0xA89E8C, stoneD:0x857C6C }, P.pal || {}), ch = gh - 1.0;
    var base = T.slab(2*hx + 1.6, 2*hz + 1.6, 0, 0, C.creamD);
    var back = P.back || ["x-", "z-"], sk = { def:"open" }; back.forEach(function(f){ sk[f] = "wall"; });
    // P.walls: the two back sides stand on a solid stone wall each (P.wl long, P.wt thick, P.bk TNT) and a stone block at the far corner, with ribs and courses; the near
    // sides stand on 2 P.n - 3 brick piers (P.pw wide, pierTnt)
    var stoneWall = function(x, z, X, s, L){ var t = L > 2.5 ? P.wt || 1.7 : L, wx = X ? t : L, wz = X ? L : t, q = T.pier("concrete", x, z, wx, wz, 0, ch, 0, C.stone); q.hpK = ((P.bk || 6) - 0.4)/((P.pt || 1) - 0.4);
      for(k = 0; k < 6; k++) kd(q, "ibox", k % 2 ? C.stone : C.stoneD, x, 0.95 + (k + 0.5)*(ch - 1.0)/6, z, wx + 0.16, (ch - 1.0)/6 - 0.12, wz + 0.16);
      kd(q, "box", C.stoneD, x, 0.45, z, wx + 0.6, 0.9, wz + 0.6); kd(q, "box", C.creamD, x, ch - 0.2, z, wx + 0.5, 0.4, wz + 0.5);
      (L > 2.5 ? [-1, 0, 1] : [0]).forEach(function(e){ kd(q, "box", C.stone, x + (X ? s*(t/2 + 0.3) : e*(L/2 - 0.45)), ch*0.4, z + (X ? e*(L/2 - 0.45) : s*(t/2 + 0.3)), X ? 0.7 : 0.8, ch*0.8, X ? 0.8 : 0.7); }); return q; };
    var g; if(P.walls){ var c0 = hx - pw/2 - 0.05, c1 = hz - pw/2 - 0.05, wt = P.wt || 1.7, at2 = [[c0, c1]], e1; for(i = 1; i < n - 1; i++){ e1 = 1 - 2*i/(n - 1); at2.push([c0, c1*e1], [c0*e1, c1]); } var near = at2.map(function(q){ return T.pier("bk", q[0], q[1], pw, pw, 0, ch, 0, C.brick); });
      near.forEach(function(p){ kd(p, "box", C.cream, p.spawn.x, 0.45, p.spawn.z, pw + 0.3, 0.9, pw + 0.3); kd(p, "box", C.cream, p.spawn.x, ch - 0.35, p.spawn.z, pw + 0.3, 0.7, pw + 0.3); for(k = 0; k < 3; k++) kd(p, "ibox", C.brickD, p.spawn.x, 1.9 + k*1.5, p.spawn.z, pw + 0.06, 0.3, pw + 0.06); });
      var wl = P.wl || 4.4, cb = P.cb || 2.4; stoneWall(-hx + wt/2 + 0.1, hz - wl/2 - 0.1, 1, -1, wl); stoneWall(hx - wl/2 - 0.1, -hz + wt/2 + 0.1, 0, -1, wl); stoneWall(-hx + cb/2 + 0.1, -hz + cb/2 + 0.1, 1, -1, cb);
      g = { piers:[], decks:[T.deck(0, ch, 0, 2*hx, 1.0, 2*hz, 0, C.cream)] }; g.decks[0].hp = g.decks[0].hp0 = g.decks[0].hp0/4; }
    else g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:n, nz:n, pw:pw, mw:pw, fl:0, MT:api.mat("brick"), deck:"concrete", mat:"brick", wall:"bkw", skin:sk, dk:1.0, tp:C.brick, td:C.cream, tw:C.brickD });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.cream, 0, gh - 0.5, 0, 2*hx + 0.5, 1.0, 2*hz + 0.5); });
    // the sides named in P.butt (default: the two back sides) stand on stone-faced buttress piers (P.bk TNT each), the others on plain brick piers (pierTnt P.pt); P.free "z+" keeps the whole front row, corners included, plain
    g.piers.forEach(function(p){ var x = p.spawn.x, z = p.spawn.z, bt = P.butt || P.back || ["x-", "z-"], back = P.bk && !(P.free && P.free === (z > 1 ? "z+" : "")) && (bt.indexOf(x < -1 ? "x-" : x > 1 ? "x+" : "") >= 0 || bt.indexOf(z < -1 ? "z-" : z > 1 ? "z+" : "") >= 0);
      if(back){ p.hpK = (P.bk - 0.4)/((P.pt || 1) - 0.4); kd(p, "box", C.stone, x, ch/2, z, pw + 0.7, ch, pw + 0.7); for(k = 0; k < 5; k++) kd(p, "ibox", C.creamD, x, 0.9 + k*(ch - 1.2)/4.4, z, pw + 0.78, 0.12, pw + 0.78); kd(p, "box", C.stoneD, x, 0.5, z, pw + 1.1, 1.0, pw + 1.1); }
      else { kd(p, "box", C.cream, x, 0.45, z, pw + 0.3, 0.9, pw + 0.3); } kd(p, "box", C.cream, x, ch - 0.35, z, pw + (back ? 0.9 : 0.3), 0.7, pw + (back ? 0.9 : 0.3)); });
    var F = T.F(hx, hz), D = g.decks;
    F.forEach(function(f){ if(back.indexOf(f.n) >= 0){ if(P.walls) T.on(D, f, "box", C.glass, 0, ch/2, f.L - 3.2, ch, 0.1, -2.4); return; } var bay = (f.L - pw)/(n - 1);
      for(i = 0; i < n - 1; i++){ var u = -f.L/2 + pw/2 + (i + 0.5)*bay, w = bay - pw;      // a recessed dark lobby, a cream arch over each opening
        T.on(D, f, "box", C.glass, u, ch/2, w, ch, 0.1, -1.6); T.on(D, f, "box", i === 0 ? C.door : C.cream, u, 1.5, w*0.5, 3.0, 0.12, -1.5);
        T.on(D, f, "box", C.cream, u, ch - 0.35, w + 0.1, 0.7, 0.5, -0.6); } });
    var secs = T.shaft({ y0:gh, y1:hs, ns:ns, hx:hx, hz:hz, gx:P.gx || 2, gz:P.gz || 2, fl:1, col:C.brick, sk:P.sk });
    secs.forEach(function(cs, s){ var y = cs.y, h = cs.h, nf = Math.max(1, Math.round(h/3.7)), fh = h/nf;
      F.forEach(function(f){ T.on(cs, f, "box", C.brick, 0, y + h/2, f.L + 0.02, h, 0.08, 0);
        [-1, 1].forEach(function(q){ T.on(cs, f, "box", C.brickD, q*(f.L/2 - 0.55), y + h/2, 1.1, h, 0.16, 0.05); for(i = 0; i < nf*2; i++) T.on(cs, f, "ibox", C.cream, q*(f.L/2 - (i % 2 ? 0.45 : 0.6)), y + (i + 0.5)*fh/2, i % 2 ? 0.9 : 1.2, 0.5, 0.12, 0.2); });   // corner quoins
        T.on(cs, f, "box", C.cream, 0, y + 0.25, f.L + 0.5, 0.5, 0.3, 0.05);                                                                          // string course
        for(i = 0; i < nf; i++) for(b = 0; b < 3; b++){ var u = (b - 1)*(f.L - 2.8)/3, yy = y + (i + 0.58)*fh;
          T.on(cs, f, "box", C.cream, u, yy, 1.34, fh*0.62, 0.1, 0.06); T.on(cs, f, "box", (i + b + s) % 5 ? C.glass : C.lit, u, yy, 0.98, fh*0.5, 0.12, 0.1); } }); });
    // clock storey, cornice, hipped roof, lantern
    var top = secs[ns - 1], y = hs; F.forEach(function(f){ T.on(top, f, "box", C.cream, 0, y - 3.6, 5.0, 5.0, 0.16, 0.12); T.clock(top, f, y - 3.6, 3.8, C.cream, C.ink); });
    var tc = H.near(top, 0, 0); kd(tc, "box", C.cream, 0, y + 0.35, 0, 2*hx + 1.5, 0.7, 2*hz + 1.5); kd(tc, "box", C.creamD, 0, y + 0.85, 0, 2*hx + 0.9, 0.4, 2*hz + 0.9);
    kd(tc, "cone", C.roof, 0, y + 4.0, 0, 2*hx + 1.0, 6.0, 2*hz + 1.0); kd(tc, "box", C.cream, 0, y + 6.0, 0, 1.9, 2.4, 1.9); kd(tc, "cone", C.roofD, 0, y + 8.3, 0, 2.6, 2.4, 2.6);
    T.bg(n0, P.bg); return { w:2*hx + 1, d:2*hz + 1 };
  };
})();
