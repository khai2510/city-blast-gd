// U-301 L57 Iron Exchange: two kinds.
//   g7uIron57  the tall trading office in front: slim brick piers with stone bands and big arched windows between them on the ground, a light shaft
//              (hidden cores) dressed as brick panels in an iron frame, an iron-and-glass crown. P = { hx, hz, gh, sh, ns, n (piers a side), pw, att:[half, height], bg }
//   g7uTrade57 a brick hall with iron trim. iron:1 = the exchange itself: its ground storey stands on thick riveted iron columns; without it the small
//              corner houses on brick piers. P = { hx, hz, gh, fh, up, nx, nz, pw, split, iron, roof:"truss"|"flat", col, clock:[face], bg }
(function(){ if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined") return;
  // decor colours are the colours meant to be SEEN (the page draws them as linear light and the exporter writes what is drawn)
  var LN = {}, ln = function(c){ if(LN[c] != null) return LN[c]; var o = 0; [16, 8, 0].forEach(function(s){ var v = ((c >> s) & 255)/255; v = v <= 0.04045 ? v/12.92 : Math.pow((v + 0.055)/1.055, 2.4); o |= Math.round(v*255) << s; }); return (LN[c] = o); };
  var H = A1.h, api = M14.api, mem = H.mem, kd = function(h, g, c){ var a = [].slice.call(arguments); a[2] = ln(c); return l6KdAdd.apply(null, a); }, bar = function(h, c){ var a = [].slice.call(arguments); a[1] = ln(c); return H.bar.apply(null, a); };
  var C = { iron:0x4B5359, ironL:0x6C767C, ironD:0x343A3F, rivet:0x8A949A, brick:0xB5654A, brickD:0x8E4A37, brickL:0xC98263, stone:0xD8CBB4, stoneD:0xA89B85, glass:0x5C7F88, glassL:0x93B6BA, warm:0xFFC56E, amber:0xE09A3E, roof:0x59646A, roofL:0x7B878C, dark:0x262A2D };
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor && !blocks[q].bgFix) blocks[q].bg = g; };
  var FN = { "z+":[0,1], "z-":[0,-1], "x+":[1,0], "x-":[-1,0] }, F4 = ["x+", "x-", "z+", "z-"];
  function pf(b, f, e, g, c, u, y, w, h, t, off){ var n = FN[f], X = !!n[0], d = e + (off || 0) + t/2; kd(b, g, c, X ? n[0]*d : u, y, X ? u : n[1]*d, X ? t : w, h, X ? w : t); }
  function disc(b, f, e, c, u, y, dia, t, off){ var n = FN[f], X = !!n[0], d = e + (off || 0) + t/2; if(X) kd(b, "cyl", c, n[0]*d, y, u, dia, t, dia, 0, 0, Math.PI/2); else kd(b, "cyl", c, u, y, n[1]*d, dia, t, dia, Math.PI/2, 0, 0); }
  // a flat diagonal bar on face f from (u0, y0) to (u1, y1)
  function diag(b, f, e, c, u0, y0, u1, y1, t){ var n = FN[f], X = !!n[0], d = n[X ? 0 : 1]*(e + t/2 + 0.02); if(X) bar(b, c, d, y0, u0, d, y1, u1, t); else bar(b, c, u0, y0, d, u1, y1, d, t); }
  var eOf = function(q){ return q.a1face[0] === "x" ? q.half[0] + Math.abs(q.spawn.x) : q.half[2] + Math.abs(q.spawn.z); }, uOf = function(q){ return q.a1face[0] === "x" ? q.spawn.z : q.spawn.x; }, lOf = function(q){ return 2*Math.max(q.half[0], q.half[2]); };
  V5_PARTS.g7uIron57 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, gh = P.gh, sh = P.sh, ns = P.ns, n = P.n || 2, y = gh, k, i, j;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.4, 0.5, 2*hz + 1.4, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.06, 0, 2*hx + 1.3, 0.2, 2*hz + 1.3);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:n, nz:n, pw:P.pw, mw:P.pw, fl:0, MT:Object.assign({}, api.mat("brick"), { deck:"mdC" }), mat:"brick", wall:"bkw", skin:"wall", dk:1.0, tp:C.brickD, td:C.stone, tw:C.brick });
    g.piers.forEach(function(p){ var w = 2*p.half[0], px = p.spawn.x, pz = p.spawn.z; kd(p, "box", C.brickL, px, p.spawn.y, pz, w + 0.06, 2*p.half[1], w + 0.06); kd(p, "box", C.stone, px, 0.55, pz, w + 0.3, 1.1, w + 0.3); [0.3, 0.5, 0.7].forEach(function(t){ kd(p, "box", C.stone, px, gh*t, pz, w + 0.14, 0.34, w + 0.14); }); kd(p, "box", C.stone, px, gh - 1.4, pz, w + 0.3, 0.6, w + 0.3); });   // slim brick piers with stone bands
    g.walls.forEach(function(q, m){ var f = q.a1face, e = eOf(q), L = lOf(q), u = uOf(q); pf(q, f, e, "box", C.brick, u, gh/2 - 0.5, L, gh - 1.0, 0.04, 0); pf(q, f, e, "box", C.stone, u, 0.6, L, 1.2, 0.08, 0);
      pf(q, f, e, "box", C.ironD, u, 3.6, L*0.74, 4.2, 0.08, 0.04); pf(q, f, e, "box", m % 2 ? C.warm : C.glass, u, 3.6, L*0.66, 3.8, 0.06, 0.1); disc(q, f, e, C.ironD, u, 5.7, L*0.74, 0.08, 0.04); disc(q, f, e, m % 2 ? C.warm : C.glass, u, 5.7, L*0.66, 0.06, 0.1); for(k = 0; k < 3; k++) pf(q, f, e, "ibox", C.ironD, u + (k - 1)*L*0.2, 4.2, 0.1, 5.4, 0.06, 0.15); pf(q, f, e, "ibox", C.ironD, u, 5.6, L*0.66, 0.14, 0.06, 0.15); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*5; kd(d, "box", C.iron, 0, gh - 0.5, 0, 2*hx + 0.6, 1.0, 2*hz + 0.6); kd(d, "box", C.ironL, 0, gh - 0.08, 0, 2*hx + 1.0, 0.2, 2*hz + 1.0); });
    F4.forEach(function(f){ var L = 2*(f[0] === "x" ? hz : hx); for(i = 0; i < 11; i++) pf(g.decks[0], f, (f[0] === "x" ? hx : hz) + 0.3, "ibox", C.rivet, (i - 5)*L/11, gh - 0.5, 0.18, 0.18, 0.08, 0); });
    var secs = [];
    for(k = 0; k < ns; k++){ var cs = [];
      for(i = 0; i < 2; i++) for(j = 0; j < 2; j++){ var q2 = mem("g7uPtCore", (i - 0.5)*hx, y + sh/2, (j - 0.5)*hz, hx - 0.02, sh - 0.02, hz - 0.02, k + 1, null, null, C.brick); q2.hp = q2.hp0 = q2.hp*8; cs.push(q2); }
      F4.forEach(function(f){ var v = FN[f], X = !!v[0], e = X ? hx : hz, L = 2*(X ? hz : hx), at = function(u){ return H.near(cs, X ? v[0]*hx : u, X ? u : v[1]*hz); }, pu = function(g2, c, u, w0, w, h, t, off){ pf(at(u), f, e, g2, c, u, y + w0, w, h, t, off); };
        [-1, 1].forEach(function(s){ pu("box", C.brick, s*L/4, sh/2, L/2, sh, 0.05, 0);
          for(var fl = 0; fl < 2; fl++) [0.13, 0.33].forEach(function(t, m){ var v0 = fl*sh/2 + sh*0.27; pu("box", C.stone, s*L*t, v0, L*0.15, sh*0.36, 0.05, 0.05); pu("box", (k + fl + m + (s > 0 ? 1 : 0)) % 5 === 0 ? C.warm : C.glass, s*L*t, v0, L*0.115, sh*0.31, 0.05, 0.1); pu("ibox", C.ironD, s*L*t, v0, 0.08, sh*0.31, 0.04, 0.15); }); });
        [-1, 1].forEach(function(s){ pu("box", C.iron, s*(L/2 - 0.42), sh/2, 0.84, sh, 0.36, 0); }); pu("box", C.iron, 0, sh/2, 0.56, sh, 0.34, 0);
        [-1, 1].forEach(function(s){ pu("box", C.iron, s*L/4, 0.28, L/2, 0.56, 0.34, 0); });
        if((k + (X ? 1 : 0)) % 2 === 0) [-1, 1].forEach(function(s){ var hst = at(s*L/4); diag(hst, f, e + 0.1, C.ironL, s*0.3, y + 0.5, s*(L/2 - 0.8), y + sh - 0.1, 0.26); diag(hst, f, e + 0.1, C.ironL, s*(L/2 - 0.8), y + 0.5, s*0.3, y + sh - 0.1, 0.26); }); });
      secs.push(cs); y += sh; }
    var rf = secs[ns - 1], top = H.near(rf, 0, 0), a2 = P.att || [2.9, 4.0];
    kd(top, "box", C.iron, 0, y + 0.15, 0, 2*hx + 0.9, 0.6, 2*hz + 0.9); kd(top, "box", C.stone, 0, y + 0.55, 0, 2*hx + 0.5, 0.3, 2*hz + 0.5);
    // the crown: a lit glass hall in an iron frame under a four-sided iron roof (a member, it counts in the height)
    var a = mem("g7uPtCore", 0, y + a2[1]/2, 0, 2*a2[0], a2[1], 2*a2[0], ns + 1, null, null, C.glassL); a.hp = a.hp0 = a.hp*8;
    F4.forEach(function(f){ pf(a, f, a2[0], "lit", C.warm, 0, y + a2[1]*0.55, 2*a2[0] - 0.3, a2[1] - 1.2, 0.04, 0); for(i = 0; i < 5; i++) pf(a, f, a2[0], "ibox", C.iron, (i - 2)*(2*a2[0] - 0.3)/4, y + a2[1]*0.55, 0.22, a2[1] - 0.9, 0.12, 0.03); disc(a, f, a2[0], C.stone, 0, y + a2[1]*0.62, 1.7, 0.12, 0.12); disc(a, f, a2[0], C.dark, 0, y + a2[1]*0.62, 0.24, 0.1, 0.24); pf(a, f, a2[0], "ibox", C.dark, 0.0, y + a2[1]*0.62 + 0.32, 0.12, 0.62, 0.08, 0.24); pf(a, f, a2[0], "ibox", C.dark, 0.24, y + a2[1]*0.62, 0.5, 0.12, 0.08, 0.24); });
    kd(a, "box", C.iron, 0, y + a2[1] + 0.1, 0, 2*a2[0] + 0.8, 0.36, 2*a2[0] + 0.8); kd(a, "cone", C.roof, 0, y + a2[1] + 1.9, 0, 2*a2[0] + 0.4, 3.4, 2*a2[0] + 0.4); kd(a, "cyl", C.ironL, 0, y + a2[1] + 4.2, 0, 0.22, 2.4, 0.22); kd(a, "sph", C.amber, 0, y + a2[1] + 5.4, 0, 0.6, 0.6, 0.6);
    bgSet(n0, P.bg); return { w:2*hx + 2, d:2*hz + 2 };
  };
  V5_PARTS.g7uTrade57 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, y = 0, f, k, sts = [], col = P.col || C.brickL;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.06, 0, 2*hx + 0.6, 0.18, 2*hz + 0.6);
    for(f = 0; f <= P.up; f++){ var h = f ? P.fh : P.gh;
      var s = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:P.nx, nz:P.nz, pw:f ? 0.9 : P.pw, mw:f ? 0.8 : P.pw, fl:f, MT:!f && P.iron ? Object.assign({}, api.mat("steel"), { deck:"mdB" }) : api.mat("brick"), mat:"brick", wall:"bkw", deck:"mdB", skin:"wall", dk:0.45, split:P.split || [1, 1], tp:!f && P.iron ? C.iron : C.brickD, td:C.stone, tw:col }); sts.push(s);
      s.piers.forEach(function(p){ var w = 2*p.half[0], px = p.spawn.x, pz = p.spawn.z; if(!f && P.iron){   // riveted iron columns: thick, and they look it
          kd(p, "box", C.iron, px, h/2, pz, w + 0.06, h - 0.02, w + 0.06); kd(p, "box", C.ironD, px, 0.5, pz, w + 0.5, 1.0, w + 0.5); kd(p, "box", C.ironL, px, h - 0.95, pz, w + 0.4, 0.6, w + 0.4);
          [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(q){ kd(p, "box", C.ironL, px + q[0]*(w/2 + 0.07), h*0.46, pz + q[1]*(w/2 + 0.07), q[0] ? 0.1 : w*0.5, h - 2.3, q[0] ? w*0.5 : 0.1); for(k = 0; k < 5; k++) [-1, 1].forEach(function(sg){ kd(p, "ibox", C.rivet, px + (q[0] ? q[0]*(w/2 + 0.1) : sg*w*0.38), 1.35 + k*(h - 2.7)/4, pz + (q[0] ? sg*w*0.38 : q[1]*(w/2 + 0.1)), 0.18, 0.18, 0.18); }); }); return; }
        if(!f){ kd(p, "box", C.stone, p.spawn.x, 0.6, p.spawn.z, w + 0.24, 1.2, w + 0.24); kd(p, "box", C.iron, p.spawn.x, h*0.56, p.spawn.z, w + 0.14, 0.3, w + 0.14); } kd(p, "box", C.stone, p.spawn.x, y + h - 0.66, p.spawn.z, w + 0.16, 0.34, w + 0.16); });
      s.walls.forEach(function(q, m){ var ff = q.a1face, e = eOf(q), L = lOf(q), u = uOf(q); pf(q, ff, e, "box", col, u, y + h/2 - 0.2, L, h - 0.5, 0.04, 0);
        if(!f){ pf(q, ff, e, "box", C.ironD, u, h*0.42, L*0.8, h*0.56, 0.07, 0.04); pf(q, ff, e, "box", m % 3 ? C.glass : C.warm, u, h*0.42, L*0.72, h*0.5, 0.05, 0.1); pf(q, ff, e, "ibox", C.ironD, u, h*0.42, 0.1, h*0.5, 0.05, 0.14); pf(q, ff, e, "box", C.iron, u, h*0.78, L*0.96, 0.16, 1.1, 0.04); }
        else { var ww = L*0.5, hh = h*0.5; pf(q, ff, e, "box", C.stone, u, y + h*0.45, ww + 0.3, hh + 0.2, 0.06, 0.04); disc(q, ff, e, C.stone, u, y + h*0.45 + hh/2, ww + 0.3, 0.06, 0.04); pf(q, ff, e, "box", (m + f) % 4 ? C.glass : C.warm, u, y + h*0.45, ww, hh, 0.05, 0.1); disc(q, ff, e, (m + f) % 4 ? C.glass : C.warm, u, y + h*0.45 + hh/2, ww, 0.05, 0.1); pf(q, ff, e, "ibox", C.ironD, u, y + h*0.5, 0.1, hh*1.3, 0.05, 0.15); pf(q, ff, e, "ibox", C.ironD, u, y + h*0.52, ww, 0.1, 0.05, 0.15); } });
      s.decks.forEach(function(d){ kd(d, "box", f === P.up ? C.iron : C.stone, d.spawn.x, y + h - 0.2, d.spawn.z, 2*d.half[0] + 0.34, 0.42, 2*d.half[2] + 0.34); });
      y += h; }
    var td = sts[P.up].decks, mid = H.near(td, 0, 0);
    if(P.roof === "truss"){ // north-light glass roof on iron trusses: three ridges across the hall
      var nr = 3, pz = (2*hz - 0.4)/nr; for(k = 0; k < nr; k++){ var zc = -hz + 0.2 + (k + 0.5)*pz, hst = H.near(td, 0, zc); kd(hst, "prism", C.glassL, 0, y + 1.25, zc, 2*hx - 0.5, 2.3, pz - 0.1); [-1, -0.34, 0.34, 1].forEach(function(s){ var x = s*(hx - 0.3); bar(hst, C.iron, x, y + 0.1, zc - pz/2 + 0.05, x, y + 2.45, zc, 0.24); bar(hst, C.iron, x, y + 0.1, zc + pz/2 - 0.05, x, y + 2.45, zc, 0.24); }); kd(hst, "box", C.iron, 0, y + 2.45, zc, 2*hx - 0.3, 0.24, 0.3); } }
    else { kd(mid, "box", C.roof, 0, y + 0.08, 0, 2*hx - 0.2, 0.2, 2*hz - 0.2); F4.forEach(function(q){ var v = FN[q], X = !!v[0]; kd(H.near(td, v[0]*hx, v[1]*hz), "box", C.stone, v[0]*(hx - 0.05), y + 0.45, v[1]*(hz - 0.05), X ? 0.34 : 2*hx + 0.3, 0.9, X ? 2*hz + 0.3 : 0.34); }); kd(mid, "box", C.brickD, hx*0.4, y + 1.3, -hz*0.35, 1.0, 2.4, 1.0); kd(mid, "box", C.iron, hx*0.4, y + 2.6, -hz*0.35, 1.3, 0.26, 1.3); kd(mid, "prism", C.glassL, -hx*0.3, y + 0.75, hz*0.25, hx*0.8, 1.0, hz*0.8); }
    if(P.clock) P.clock.forEach(function(ff){ var X = ff[0] === "x", v = FN[ff], hst = H.near(td, v[0]*hx, v[1]*hz), e = (X ? hx : hz); pf(hst, ff, e, "box", C.stone, 0, y + 0.9, 3.0, 2.6, 0.3, 0.1); disc(hst, ff, e, C.ironD, 0, y + 1.0, 2.1, 0.14, 0.4); disc(hst, ff, e, C.stone, 0, y + 1.0, 1.75, 0.1, 0.54); pf(hst, ff, e, "ibox", C.dark, 0, y + 1.32, 0.12, 0.7, 0.06, 0.64); pf(hst, ff, e, "ibox", C.dark, 0.25, y + 1.0, 0.55, 0.12, 0.06, 0.64); });
    bgSet(n0, P.bg); return { w:2*hx + 2, d:2*hz + 2 };
  };
})();
