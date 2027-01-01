// U-301 L60 The Citadel: two kinds.
//   g7uKeep60  the tower: a walled ground storey on slim concrete piers, a light shaft (hidden cores) dressed as concrete slabs with narrow lit slits,
//              a wider steel crown. P = { hx, hz, gh, sh, ns, n (piers a side), pw, att:[half, height], bg }
//   g7uWard60  one of the four wings held against it: four very thick concrete piers strapped with steel bands, two storeys above, a crenellated roof, steel
//              corner turrets, a red banner.
//              P = { hx, hz, gh, fh, up, nx, nz, pw, split, out:face (the face that looks away from the tower), bg }
(function(){ if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined") return;
  // decor colours are the colours meant to be SEEN (the page draws them as linear light and the exporter writes what is drawn)
  var LN = {}, ln = function(c){ if(LN[c] != null) return LN[c]; var o = 0; [16, 8, 0].forEach(function(s){ var v = ((c >> s) & 255)/255; v = v <= 0.04045 ? v/12.92 : Math.pow((v + 0.055)/1.055, 2.4); o |= Math.round(v*255) << s; }); return (LN[c] = o); };
  var H = A1.h, api = M14.api, mem = H.mem, kd = function(h, g, c){ var a = [].slice.call(arguments); a[2] = ln(c); return l6KdAdd.apply(null, a); };
  var C = { conc:0xBDB5A6, concL:0xD9D2C3, concD:0x8F8778, concDD:0x676156, steel:0x56606A, steelL:0x7C8791, steelD:0x3A424A, rivet:0x9AA4AC, warm:0xFFB85C, glass:0x46565E, red:0xB2352F, redD:0x84241F, gold:0xD9A23C, dark:0x2A2C2E };
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor && !blocks[q].bgFix) blocks[q].bg = g; };
  var FN = { "z+":[0,1], "z-":[0,-1], "x+":[1,0], "x-":[-1,0] }, F4 = ["x+", "x-", "z+", "z-"];
  function pf(b, f, e, g, c, u, y, w, h, t, off){ var n = FN[f], X = !!n[0], d = e + (off || 0) + t/2; kd(b, g, c, X ? n[0]*d : u, y, X ? u : n[1]*d, X ? t : w, h, X ? w : t); }
  var eOf = function(q){ return q.a1face[0] === "x" ? q.half[0] + Math.abs(q.spawn.x) : q.half[2] + Math.abs(q.spawn.z); }, uOf = function(q){ return q.a1face[0] === "x" ? q.spawn.z : q.spawn.x; }, lOf = function(q){ return 2*Math.max(q.half[0], q.half[2]); };
  // battlements along the four edges of a rectangle 2ax x 2az, tops at y (each tooth rides the nearest member of `list`)
  function teeth(list, ax, az, y, w, h, c, t){ F4.forEach(function(f){ var v = FN[f], X = !!v[0], L = 2*(X ? az : ax), n = Math.max(3, Math.round(L/(2*w))); for(var i = 0; i < n; i++){ var u = (i - (n - 1)/2)*(L - w)/(n - 1), x = X ? v[0]*ax : u, z = X ? u : v[1]*az; kd(H.near(list, x, z), "box", c, x, y + h/2, z, X ? t : w, h, X ? w : t); } }); }
  V5_PARTS.g7uKeep60 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, gh = P.gh, sh = P.sh, ns = P.ns, y = gh, k, i, j;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.2, 0.5, 2*hz + 1.2, "base", {anchor:true}); kd(base, "box", C.concDD, 0, 0.06, 0, 2*hx + 1.2, 0.2, 2*hz + 1.2);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:P.n || 3, nz:P.n || 3, pw:P.pw, mw:P.pw, fl:0, MT:Object.assign({}, api.mat("concrete"), { deck:"mdC" }), mat:"concrete", wall:"cpan", skin:"wall", dk:1.0, tp:C.conc, td:C.steel, tw:C.concD });
    g.piers.forEach(function(p){ var w = 2*p.half[0]; kd(p, "box", C.concL, p.spawn.x, p.spawn.y, p.spawn.z, w + 0.08, 2*p.half[1], w + 0.08); kd(p, "box", C.concDD, p.spawn.x, 0.5, p.spawn.z, w + 0.3, 1.0, w + 0.3); kd(p, "box", C.concL, p.spawn.x, gh - 1.45, p.spawn.z, w + 0.36, 0.7, w + 0.36); });   // plain slim piers: the tower itself is not the hard spot
    g.walls.forEach(function(q){ var f = q.a1face, e = eOf(q), L = lOf(q), u = uOf(q); pf(q, f, e, "box", C.concD, u, gh/2 - 0.5, L, gh - 1.0, 0.05, 0); pf(q, f, e, "box", C.warm, u, gh*0.46, L*0.62, gh*0.52, 0.05, 0.05); [-0.16, 0.16].forEach(function(t){ pf(q, f, e, "ibox", C.steelD, u + t*L, gh*0.46, 0.14, gh*0.52, 0.06, 0.1); }); [0.34, 0.58].forEach(function(t){ pf(q, f, e, "ibox", C.steelD, u, gh*t, L*0.62, 0.14, 0.06, 0.1); }); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*5; kd(d, "box", C.steelD, 0, gh - 0.55, 0, 2*hx + 0.5, 1.05, 2*hz + 0.5); kd(d, "box", C.concL, 0, gh - 0.05, 0, 2*hx + 0.9, 0.24, 2*hz + 0.9); });
    var secs = [];
    for(k = 0; k < ns; k++){ var cs = [];
      for(i = 0; i < 2; i++) for(j = 0; j < 2; j++){ var q2 = mem("g7uPtCore", (i - 0.5)*hx, y + sh/2, (j - 0.5)*hz, hx - 0.02, sh - 0.02, hz - 0.02, k + 1, null, null, C.conc); q2.hp = q2.hp0 = q2.hp*8; cs.push(q2); }
      F4.forEach(function(f){ var v = FN[f], X = !!v[0], e = X ? hx : hz, L = 2*(X ? hz : hx), at = function(u){ return H.near(cs, X ? v[0]*hx : u, X ? u : v[1]*hz); }, pu = function(g2, c, u, w0, w, h, t, off){ pf(at(u), f, e, g2, c, u, y + w0, w, h, t, off); };
        [-1, 1].forEach(function(s){ pu("box", C.conc, s*L/4, sh/2, L/2, sh, 0.06, 0); pu("box", C.concL, s*(L/2 - 0.8), sh/2, 1.6, sh, 0.5, 0); pu("box", C.concD, s*L*0.17, sh/2, 0.5, sh, 0.36, 0);
          for(var fl = 0; fl < 2; fl++){ pu("box", (k*2 + fl + (X ? 1 : 0) + (s > 0 ? 1 : 0)) % 3 ? C.glass : C.warm, s*L*0.255, fl*sh/2 + sh*0.27, 0.42, sh*0.3, 0.06, 0.06); pu("box", C.glass, s*L*0.07, fl*sh/2 + sh*0.27, 0.42, sh*0.3, 0.06, 0.06); } pu("box", C.steel, s*L/4, 0.24, L/2, 0.48, 0.42, 0); }); });
      secs.push(cs); y += sh; }
    var rf = secs[ns - 1], a2 = P.att || [4.0, 5.0], top = H.near(rf, 0, 0);
    // the crown: wider than the shaft, a steel gallery on brackets with battlements (a member, it counts in the height)
    F4.forEach(function(f){ var v = FN[f], X = !!v[0], L = 2*(X ? hz : hx); for(i = 0; i < 6; i++){ var u = (i - 2.5)*(L - 0.6)/5; pf(H.near(rf, X ? v[0]*hx : u, X ? u : v[1]*hz), f, X ? hx : hz, "box", C.steelD, u, y - 0.9, 0.5, 1.8, 0.95, 0); } });
    kd(top, "box", C.steel, 0, y + 0.3, 0, 2*hx + 2.2, 0.7, 2*hz + 2.2); teeth(rf, hx + 1.0, hz + 1.0, y + 0.6, 1.0, 1.1, C.steelL, 0.4);
    var a = mem("g7uPtCore", 0, y + a2[1]/2, 0, 2*a2[0], a2[1], 2*a2[0], ns + 1, null, null, C.conc); a.hp = a.hp0 = a.hp*8;
    kd(a, "box", C.concL, 0, y + a2[1]/2, 0, 2*a2[0] + 0.1, a2[1], 2*a2[0] + 0.1); F4.forEach(function(f){ for(i = 0; i < 4; i++) pf(a, f, a2[0], "box", C.warm, (i - 1.5)*a2[0]*0.46, y + a2[1]*0.52, 0.7, a2[1]*0.5, 0.06, 0.06); pf(a, f, a2[0], "box", C.red, 0, y + a2[1]*0.52, 0.0001, 0.0001, 0.0001, 0); });
    kd(a, "box", C.steel, 0, y + a2[1] + 0.15, 0, 2*a2[0] + 0.7, 0.4, 2*a2[0] + 0.7); teeth([a], a2[0] + 0.15, a2[0] + 0.15, y + a2[1] + 0.3, 0.8, 0.8, C.steelL, 0.34); kd(a, "cyl", C.steelD, 0, y + a2[1] + 2.6, 0, 0.3, 4.8, 0.3); kd(a, "box", C.red, 0.95, y + a2[1] + 4.2, 0, 1.7, 1.1, 0.08); kd(a, "sph", C.gold, 0, y + a2[1] + 5.1, 0, 0.6, 0.6, 0.6);
    bgSet(n0, P.bg); return { w:2*hx + 2, d:2*hz + 2 };
  };
  V5_PARTS.g7uWard60 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, y = 0, f, k, sts = [], out = P.out || "x+";
    var base = addBlock(0, -0.25, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6, "base", {anchor:true}); kd(base, "box", C.concDD, 0, 0.05, 0, 2*hx + 0.6, 0.16, 2*hz + 0.6);
    for(f = 0; f <= P.up; f++){ var h = f ? P.fh : P.gh;
      var s = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:P.nx, nz:P.nz, pw:f ? 0.95 : P.pw, mw:f ? 0.85 : P.pw, fl:f, MT:Object.assign({}, api.mat("concrete"), { deck:"mdC" }), mat:"concrete", wall:"cpan", skin:"wall", dk:0.5, split:P.split || [1, 1], tp:C.conc, td:C.concL, tw:C.concD }); sts.push(s);
      s.piers.forEach(function(p){ var w = 2*p.half[0]; kd(p, "box", C.conc, p.spawn.x, p.spawn.y, p.spawn.z, w + 0.06, 2*p.half[1], w + 0.06); if(!f){ kd(p, "box", C.concDD, p.spawn.x, 0.55, p.spawn.z, w + 0.46, 1.1, w + 0.46); [0.36, 0.62, 0.86].forEach(function(t){ kd(p, "box", C.steelD, p.spawn.x, h*t, p.spawn.z, w + 0.28, 0.56, w + 0.28); [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(q){ [-1, 1].forEach(function(sg){ kd(p, "ibox", C.rivet, p.spawn.x + (q[0] ? q[0]*(w/2 + 0.16) : sg*w*0.32), h*t, p.spawn.z + (q[0] ? sg*w*0.32 : q[1]*(w/2 + 0.16)), 0.2, 0.2, 0.2); }); }); }); } });
      s.walls.forEach(function(q, m){ var ff = q.a1face, e = eOf(q), L = lOf(q), u = uOf(q); pf(q, ff, e, "box", f ? C.conc : C.concD, u, y + h/2 - 0.2, L, h - 0.5, 0.05, 0); if(f) [-1, 1].forEach(function(t){ pf(q, ff, e, "box", C.concL, u + t*L*0.22, y + h*0.48, 0.86, h*0.56, 0.05, 0.05); pf(q, ff, e, "box", (m + f + t) % 3 ? C.glass : C.warm, u + t*L*0.22, y + h*0.48, 0.5, h*0.48, 0.05, 0.1); }); else if(ff === out){ pf(q, ff, e, "box", C.steelD, u, h*0.4, L*0.62, h*0.68, 0.1, 0.05); for(k = 0; k < 4; k++) pf(q, ff, e, "ibox", C.rivet, u, h*0.14 + k*h*0.17, L*0.56, 0.12, 0.05, 0.15); } else pf(q, ff, e, "box", C.warm, u, h*0.55, 0.36, h*0.4, 0.05, 0.05); });
      s.decks.forEach(function(d){ kd(d, "box", C.concL, d.spawn.x, y + h - 0.22, d.spawn.z, 2*d.half[0] + 0.3, 0.46, 2*d.half[2] + 0.3); }); y += h; }
    var td = sts[P.up].decks; td.forEach(function(d){ kd(d, "box", C.concDD, d.spawn.x, y + 0.05, d.spawn.z, 2*d.half[0], 0.14, 2*d.half[2]); });
    F4.forEach(function(q){ var v = FN[q], X = !!v[0]; kd(H.near(td, v[0]*hx, v[1]*hz), "box", C.concL, v[0]*(hx - 0.02), y + 0.3, v[1]*(hz - 0.02), X ? 0.42 : 2*hx + 0.4, 0.6, X ? 2*hz + 0.4 : 0.42); }); teeth(td, hx - 0.02, hz - 0.02, y + 0.6, 0.85, 0.85, C.concL, 0.42);
    // a steel turret on each outer corner and a red banner down the outer face
    var v2 = FN[out], X2 = !!v2[0]; [-1, 1].forEach(function(s){ var x = X2 ? v2[0]*(hx - 0.6) : s*(hx - 0.6), z = X2 ? s*(hz - 0.6) : v2[1]*(hz - 0.6), hst = H.near(td, x, z); kd(hst, "cyl", C.steel, x, y + 1.2, z, 2.1, 2.4, 2.1); kd(hst, "cyl", C.steelL, x, y + 2.35, z, 2.5, 0.36, 2.5); kd(hst, "cone", C.redD, x, y + 3.7, z, 2.3, 2.5, 2.3); kd(hst, "cone", C.red, x, y + 3.65, z, 2.3, 2.4, 2.3, 0, Math.PI/4, 0); });
    var bw = sts[P.up].walls.concat(sts[Math.max(1, P.up - 1)].walls).filter(function(q){ return q.a1face === out; }); bw.forEach(function(q){ if(Math.abs(uOf(q)) < lOf(q)){ var e = eOf(q); pf(q, out, e, "box", C.red, 0, q.spawn.y, 1.5, 2*q.half[1], 0.06, 0.2); pf(q, out, e, "ibox", C.gold, 0, q.spawn.y, 0.5, 0.5, 0.05, 0.26); } });
    bgSet(n0, P.bg); return { w:2*hx + 2, d:2*hz + 2 };
  };
})();
