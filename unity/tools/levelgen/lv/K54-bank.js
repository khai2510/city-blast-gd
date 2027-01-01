// U-301 L54 Twin Banks: two kinds.
//   g7uBank54   a bank tower: a tall ground storey of four stone-clad corner piers with arched walls between them, a light shaft
//               (hidden cores) dressed as limestone ribs and dark glass, a stepped crown. P = { hx, hz, gh, sh, ns, pw, att:[half, height], door:[face], bg0 }
//   g7uVault54  the low strong room both banks share: very thick granite piers strapped with bronze, a big round vault door on every face, two
//               solid stone storeys with narrow windows above, a stepped stone roof. P = { hx, hz, gh, fh, up, n (piers a side), pw, tough, door:[face, ...], bg }
(function(){ if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined") return;
  // decor colours are the colours meant to be SEEN (the page draws them as linear light and the exporter writes what is drawn)
  var LN = {}, ln = function(c){ if(LN[c] != null) return LN[c]; var o = 0; [16, 8, 0].forEach(function(s){ var v = ((c >> s) & 255)/255; v = v <= 0.04045 ? v/12.92 : Math.pow((v + 0.055)/1.055, 2.4); o |= Math.round(v*255) << s; }); return (LN[c] = o); };
  var H = A1.h, api = M14.api, mem = H.mem, kd = function(h, g, c){ var a = [].slice.call(arguments); a[2] = ln(c); return l6KdAdd.apply(null, a); };
  var C = { lime:0xDDD2BA, limeL:0xEDE5D2, limeD:0xB5A88E, gran:0x8C877F, granD:0x6B6761, bronze:0x6B5136, bronzeL:0x9C7A4C, glass:0x3E5159, glassL:0x6C8891, gold:0xDDA63F, warm:0xFFC97A, dark:0x2E2B28, brick:0xA9573F, brickD:0x82402F, roof:0x5B4A3C };
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor && !blocks[q].bgFix) blocks[q].bg = g; };
  var FN = { "z+":[0,1], "z-":[0,-1], "x+":[1,0], "x-":[-1,0] };
  // a decor box on face f at distance e from the part's axis: u along the face, y height, w x h, t thick, off = how far out its back is
  function pf(b, f, e, g, c, u, y, w, h, t, off){ var n = FN[f], X = !!n[0], d = e + (off || 0) + t/2; kd(b, g, c, X ? n[0]*d : u, y, X ? u : n[1]*d, X ? t : w, h, X ? w : t); }
  // a disc on face f (a cylinder whose axis is the face normal)
  function disc(b, f, e, c, u, y, dia, t, off){ var n = FN[f], X = !!n[0], d = e + (off || 0) + t/2; if(X) kd(b, "cyl", c, n[0]*d, y, u, dia, t, dia, 0, 0, Math.PI/2); else kd(b, "cyl", c, u, y, n[1]*d, dia, t, dia, Math.PI/2, 0, 0); }
  function arch(b, f, e, u, y0, w, h, lit){ disc(b, f, e, C.limeL, u, y0 + h, w + 0.7, 0.08, 0); pf(b, f, e, "box", C.limeL, u, y0 + h/2, w + 0.7, h, 0.08, 0); disc(b, f, e, lit ? C.warm : C.glass, u, y0 + h, w, 0.06, 0.08); pf(b, f, e, "box", lit ? C.warm : C.glass, u, y0 + h/2, w, h, 0.06, 0.08);
    pf(b, f, e, "ibox", C.bronze, u, y0 + h*0.6, 0.14, h*1.2, 0.06, 0.14); [0.33, 0.68, 1].forEach(function(k){ pf(b, f, e, "ibox", C.bronze, u, y0 + h*k, w, 0.12, 0.06, 0.14); }); }
  V5_PARTS.g7uBank54 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, gh = P.gh, sh = P.sh, ns = P.ns, y = gh, k, i, j, sx = 2*hx, sz = 2*hz, door = P.door || ["x+", "z+"], F4 = ["x+", "x-", "z+", "z-"];
    var base = addBlock(0, -0.25, 0, sx + 1.6, 0.5, sz + 1.6, "base", {anchor:true}); kd(base, "box", C.gran, 0, 0.06, 0, sx + 1.5, 0.2, sz + 1.5);
    door.forEach(function(f){ var X = f[0] === "x", e = X ? hx : hz; [0, 1].forEach(function(s){ pf(base, f, e, "box", C.limeD, 0, 0.12 + s*0.18, 4.6 - s*0.8, 0.22 + s*0.02, 1.5 - s*0.5, 0.5); }); });
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:2, nz:2, pw:P.pw, mw:P.pw, fl:0, MT:Object.assign({}, api.mat("concrete"), { deck:"mdC" }), mat:"concrete", wall:"cpan", skin:"wall", dk:1.1, tp:C.lime, td:C.limeL, tw:C.lime });
    g.piers.forEach(function(p){ var w = 2*p.half[0]; kd(p, "box", C.gran, p.spawn.x, 0.7, p.spawn.z, w + 0.34, 1.4, w + 0.34);
      for(var c = 0; c < 6; c++) kd(p, "box", c % 2 ? C.lime : C.limeL, p.spawn.x, 1.4 + (c + 0.5)*(gh - 2.9)/6, p.spawn.z, w + 0.2, (gh - 2.9)/6 - 0.12, w + 0.2);   // light stone courses: these piers are slim
      kd(p, "box", C.gold, p.spawn.x, gh - 1.38, p.spawn.z, w + 0.36, 0.12, w + 0.36); });
    g.walls.forEach(function(q){ var f = q.a1face, X = f[0] === "x", e = (X ? q.half[0] + Math.abs(q.spawn.x) : q.half[2] + Math.abs(q.spawn.z)), L = 2*Math.max(q.half[0], q.half[2]), isD = door.indexOf(f) >= 0;
      pf(q, f, e, "box", C.limeD, 0, gh/2 - 0.6, L, gh - 1.2, 0.05, 0);
      if(isD){ var bh = Math.min(3.2, gh - 4.3); arch(q, f, e, 0, 0.5, 2.5, Math.min(4.6, gh - 3.9), 1); pf(q, f, e, "box", C.bronze, 0, 0.4 + bh/2, 1.9, bh, 0.1, 0.18); pf(q, f, e, "ibox", C.gold, 0, 0.4 + bh/2, 0.1, bh, 0.1, 0.26); if(gh > 8){ disc(q, f, e, C.gold, 0, gh - 1.9, 1.0, 0.16, 0.1); disc(q, f, e, C.bronzeL, 0, gh - 1.9, 0.66, 0.1, 0.24); } else pf(q, f, e, "box", C.gold, 0, gh - 1.95, 0.5, 0.8, 0.16, 0.12); }
      else arch(q, f, e, 0, Math.min(1.5, gh - 5.7), 2.3, Math.min(3.8, gh - 4.6), 0); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.limeL, 0, gh - 0.55, 0, sx + 0.7, 1.1, sz + 0.7); kd(d, "box", C.lime, 0, gh - 0.15, 0, sx + 1.3, 0.34, sz + 1.3); });
    F4.forEach(function(f){ var X = f[0] === "x", L = X ? sz : sx; for(i = 0; i < 9; i++) pf(g.decks[0], f, (X ? hx : hz) + 0.3, "ibox", C.limeD, (i - 4)*(L + 0.5)/9, gh - 0.5, 0.34, 0.26, 0.2, 0); });
    var secs = [];
    for(k = 0; k < ns; k++){ var cs = [];
      for(i = 0; i < 2; i++) for(j = 0; j < 2; j++){ var q2 = mem("g7uPtCore", (i - 0.5)*hx, y + sh/2, (j - 0.5)*hz, hx - 0.02, sh - 0.02, hz - 0.02, k + 1, null, null, C.lime); q2.hp = q2.hp0 = q2.hp*8; cs.push(q2); }
      F4.forEach(function(f){ var X = f[0] === "x", n = FN[f], e = X ? hx : hz, L = X ? sz : sx, at = function(u){ return H.near(cs, X ? n[0]*hx : u, X ? u : n[1]*hz); }, pu = function(g2, c, u, v, w, h, t, off){ pf(at(u), f, e, g2, c, u, y + v, w, h, t, off); };
        [-1, 1].forEach(function(s){ pu("box", C.glass, s*L/4, sh/2, L/2, sh, 0.06, 0); pu("box", C.lime, s*(L/2 - 0.75), sh/2, 1.5, sh, 0.42, 0); pu("box", C.limeL, s*(L/2 - 0.75), sh/2, 0.9, sh, 0.12, 0.42); pu("box", C.limeL, s*L*0.115, sh/2, 0.5, sh, 0.34, 0); });
        for(var fl = 0; fl < 2; fl++) [-1, 1].forEach(function(s){ pu("box", C.bronze, s*L/4, fl*sh/2 + 0.45, L/2, 0.9, 0.16, 0); pu("ibox", C.glassL, s*L/4, fl*sh/2 + sh*0.3, L/2, 0.1, 0.1, 0); if((k + fl) % 3 === (s > 0 ? 0 : 1)) pu("box", C.warm, s*L*0.245, fl*sh/2 + 2.3, 1.0, 1.9, 0.05, 0.06); });
        pu("box", C.limeL, 0, sh - 0.13, L*0.999, 0.26, 0.5, 0); });
      secs.push(cs); y += sh; }
    var rf = secs[ns - 1], top = H.near(rf, 0, 0);
    kd(top, "box", C.limeL, 0, y + 0.1, 0, sx + 1.6, 0.6, sz + 1.6); kd(top, "box", C.limeD, 0, y + 0.7, 0, sx + 0.9, 0.7, sz + 0.9);
    // the crown: a stepped attic (a member, it counts in the height), gold bands, a stone cap
    var a2 = P.att || [2.6, 4.4], a = mem("g7uPtCore", 0, y + a2[1]/2, 0, 2*a2[0], a2[1], 2*a2[0], ns + 1, null, null, C.lime); a.hp = a.hp0 = a.hp*8;
    kd(a, "box", C.lime, 0, y + 1.9, 0, 2*a2[0] + 0.9, 1.9, 2*a2[0] + 0.9); kd(a, "box", C.gold, 0, y + 2.95, 0, 2*a2[0] + 1.1, 0.2, 2*a2[0] + 1.1); kd(a, "box", C.limeL, 0, y + a2[1]*0.5 + 1.2, 0, 2*a2[0] + 0.1, a2[1] - 2.4, 2*a2[0] + 0.1);
    F4.forEach(function(f){ disc(a, f, a2[0], C.gold, 0, y + a2[1] - 0.85, 1.35, 0.14, 0.06); disc(a, f, a2[0], C.bronze, 0, y + a2[1] - 0.85, 0.95, 0.08, 0.2); });
    kd(a, "box", C.limeL, 0, y + a2[1] + 0.15, 0, 2*a2[0] + 0.7, 0.4, 2*a2[0] + 0.7); kd(a, "cone", C.roof, 0, y + a2[1] + 1.35, 0, 2*a2[0] + 0.2, 2.2, 2*a2[0] + 0.2); kd(a, "box", C.gold, 0, y + a2[1] + 2.9, 0, 0.3, 1.4, 0.3);
    bgSet(n0, P.bg0); return { w:sx + 2, d:sz + 2 };
  };
  V5_PARTS.g7uVault54 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, n = P.n || 3, y = 0, f, sts = [], door = P.door || ["x+", "z+"], F4 = ["x+", "x-", "z+", "z-"];
    var base = addBlock(0, -0.25, 0, 2*hx + 0.8, 0.5, 2*hz + 0.8, "base", {anchor:true}); kd(base, "box", C.gran, 0, 0.06, 0, 2*hx + 0.7, 0.2, 2*hz + 0.7);
    for(f = 0; f <= P.up; f++){ var h = f ? P.fh : P.gh, lo = !f;
      var s = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:n, nz:n, pw:lo ? P.pw : 1.4, mw:lo ? P.pw : 1.2, fl:f, MT:Object.assign({}, api.mat("concrete"), { deck:"mdC" }), mat:"concrete", wall:"cpan", skin:"wall", dk:0.6, split:[1, 2], tp:C.gran, td:C.limeL, tw:C.gran });
      if(!lo) [s.piers, s.walls, s.decks].forEach(function(l){ l.forEach(function(p){ p.hp = p.hp0 = p.hp*(P.tough || 4); }); });   // solid stone storeys: a tower that lands on the strong room cracks it, no more
      sts.push(s);
      s.piers.forEach(function(p){ var w = 2*p.half[0]; if(Math.abs(p.spawn.x) < 0.3 && Math.abs(p.spawn.z) < 0.3) return;
        if(lo){ kd(p, "box", C.granD, p.spawn.x, 0.55, p.spawn.z, w + 0.44, 1.1, w + 0.44); for(var c = 0; c < 3; c++){ kd(p, "box", C.gran, p.spawn.x, 1.1 + (c + 0.5)*(h - 1.7)/3, p.spawn.z, w + 0.22, (h - 1.7)/3 - 0.1, w + 0.22); if(c < 2){ var yb = 1.1 + (c + 1)*(h - 1.7)/3; kd(p, "box", C.bronze, p.spawn.x, yb, p.spawn.z, w + 0.36, 0.46, w + 0.36); [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(q){ [-1, 1].forEach(function(sg){ kd(p, "ibox", C.gold, p.spawn.x + (q[0] ? q[0]*(w/2 + 0.2) : sg*w*0.3), yb, p.spawn.z + (q[0] ? sg*w*0.3 : q[1]*(w/2 + 0.2)), 0.22, 0.22, 0.22); }); }); } } }   // granite strapped with bronze: the thick spot of the level, and it looks it
        else { kd(p, "box", C.gran, p.spawn.x, y + h/2, p.spawn.z, w + 0.1, h - 0.1, w + 0.1); [0.3, 0.62].forEach(function(t){ kd(p, "box", C.granD, p.spawn.x, y + h*t, p.spawn.z, w + 0.14, 0.14, w + 0.14); }); kd(p, "box", C.bronze, p.spawn.x, y + h - 0.75, p.spawn.z, w + 0.2, 0.34, w + 0.2); } });
      s.walls.forEach(function(q, m){ var ff = q.a1face, X = ff[0] === "x", e = X ? q.half[0] + Math.abs(q.spawn.x) : q.half[2] + Math.abs(q.spawn.z), L = 2*Math.max(q.half[0], q.half[2]), u = X ? q.spawn.z : q.spawn.x;
        if(lo){ pf(q, ff, e, "box", C.limeD, u, h/2 - 0.3, L, h - 0.7, 0.05, 0);
          if(door.indexOf(ff) >= 0){ var d = Math.min(L - 0.2, h - 1.5); disc(q, ff, e, C.granD, u, h/2 - 0.15, d, 0.2, 0.04); disc(q, ff, e, C.bronzeL, u, h/2 - 0.15, d*0.84, 0.18, 0.2); disc(q, ff, e, C.bronze, u, h/2 - 0.15, d*0.6, 0.12, 0.36); pf(q, ff, e, "ibox", C.gold, u, h/2 - 0.15, d*0.5, 0.16, 0.1, 0.48); pf(q, ff, e, "ibox", C.gold, u, h/2 - 0.15, 0.16, d*0.5, 0.1, 0.48); disc(q, ff, e, C.gold, u, h/2 - 0.15, d*0.16, 0.16, 0.48); }
          else for(var b = 0; b < 3; b++) pf(q, ff, e, "box", C.dark, u + (b - 1)*L*0.28, h*0.55, 0.45, h*0.34, 0.06, 0.05); }
        else { pf(q, ff, e, "box", C.gran, u, y + h/2 - 0.2, L, h - 0.5, 0.05, 0); [0.25, 0.5, 0.75].forEach(function(t){ pf(q, ff, e, "ibox", C.granD, u, y + (h - 0.6)*t, L, 0.1, 0.04, 0.05); });
          var nw = Math.max(1, Math.round(L/1.5)); for(var wi = 0; wi < nw; wi++){ var v = u + (wi - (nw - 1)/2)*L/nw; pf(q, ff, e, "box", C.limeL, v, y + h*0.48, 0.86, h*0.56, 0.06, 0.05); pf(q, ff, e, "box", (m + wi + f) % 3 ? C.glass : C.warm, v, y + h*0.48, 0.56, h*0.48, 0.05, 0.11); [-0.12, 0.12].forEach(function(t){ pf(q, ff, e, "ibox", C.bronze, v + t, y + h*0.48, 0.06, h*0.48, 0.05, 0.16); }); } } });
      y += h; }
    var td = sts[P.up].decks, top = H.near(td, 0, 0);
    td.forEach(function(d){ kd(d, "box", C.limeL, d.spawn.x, y + 0.1, d.spawn.z, 2*d.half[0] + 0.5, 0.5, 2*d.half[2] + 0.5); });
    F4.forEach(function(q){ var v = FN[q], X = !!v[0]; kd(H.near(td, v[0]*hx, v[1]*hz), "box", C.lime, v[0]*(hx + 0.05), y + 0.75, v[1]*(hz + 0.05), X ? 0.4 : 2*hx + 0.5, 0.9, X ? 2*hz + 0.5 : 0.4); });
    // the stepped stone roof over the strong room, a bronze lantern on top
    [[0.74, 0.9], [0.5, 1.0], [0.28, 1.1]].forEach(function(t, m){ kd(top, "box", m % 2 ? C.lime : C.limeL, 0, y + 0.8 + m*1.0, 0, 2*hx*t[0], t[1], 2*hz*t[0]); }); kd(top, "cyl", C.bronzeL, 0, y + 3.9, 0, 1.7, 1.1, 1.7); kd(top, "sph", C.gold, 0, y + 4.7, 0, 1.2, 1.2, 1.2);
    bgSet(n0, P.bg); return { w:2*hx + 2, d:2*hz + 2 };
  };
})();
