// U-301 L56 Opera Steps: three kinds.
//   g7uStage56  the stage house's thick foot: four heavy concrete piers with plain walls. P = { hx, hz, gh, pw, bg }
//   g7uFly56    what stands on it: a glazed gallery on slim columns (the weak belt), then the tall fly tower, light sections behind concrete fins.
//               P = { hx, hz, y0 (top of the foot), wh (gallery height), nl (columns a side, 3), pw, sh, ns, att:[half, height], bg }
//   g7uHall56   the foyer and the wings: a concrete frame behind glass. P = { hx, hz, gh, fh, up, nx, nz, pw, skin:{face:kind, def}, split, roof:"shell"|"flat",
//               steps:bool (the grand steps on z+), bg }
(function(){ if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined") return;
  // decor colours are the colours meant to be SEEN (the page draws them as linear light and the exporter writes what is drawn)
  var LN = {}, ln = function(c){ if(LN[c] != null) return LN[c]; var o = 0; [16, 8, 0].forEach(function(s){ var v = ((c >> s) & 255)/255; v = v <= 0.04045 ? v/12.92 : Math.pow((v + 0.055)/1.055, 2.4); o |= Math.round(v*255) << s; }); return (LN[c] = o); };
  var H = A1.h, api = M14.api, mem = H.mem, kd = function(h, g, c){ var a = [].slice.call(arguments); a[2] = ln(c); return l6KdAdd.apply(null, a); };
  var C = { conc:0xEAE5DB, concD:0xC4BDB0, concDD:0x8F887C, glass:0x79AEB8, glassL:0xA9D0D4, glassD:0x4F7F8A, warm:0xFFCE86, warmD:0xE9A65C, frame:0x4A4440, roof:0xB9C4C6, roofL:0xD5DCDC, roofD:0x8F9DA1, red:0xB23A3A, redD:0x8C2B2E, gold:0xDCA848, step:0xE4DCCB, stepD:0xCFC5B1 };
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor && !blocks[q].bgFix) blocks[q].bg = g; };
  var FN = { "z+":[0,1], "z-":[0,-1], "x+":[1,0], "x-":[-1,0] }, F4 = ["x+", "x-", "z+", "z-"];
  function pf(b, f, e, g, c, u, y, w, h, t, off){ var n = FN[f], X = !!n[0], d = e + (off || 0) + t/2; kd(b, g, c, X ? n[0]*d : u, y, X ? u : n[1]*d, X ? t : w, h, X ? w : t); }
  var eOf = function(q){ return q.a1face[0] === "x" ? q.half[0] + Math.abs(q.spawn.x) : q.half[2] + Math.abs(q.spawn.z); }, uOf = function(q){ return q.a1face[0] === "x" ? q.spawn.z : q.spawn.x; }, lOf = function(q){ return 2*Math.max(q.half[0], q.half[2]); };
  var MC = function(){ return Object.assign({}, api.mat("concrete"), { deck:"mdC" }); };
  V5_PARTS.g7uStage56 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, gh = P.gh, k;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.0, 0.5, 2*hz + 1.0, "base", {anchor:true}); kd(base, "box", C.concDD, 0, 0.06, 0, 2*hx + 0.9, 0.2, 2*hz + 0.9);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:2, nz:2, pw:P.pw, mw:P.pw, fl:0, MT:Object.assign({}, api.mat("brick"), { deck:"mdC" }), mat:"brick", wall:"bkw", skin:"wall", dk:0.5, tp:C.concD, td:C.conc, tw:C.concD });   // brickwork behind thick stone courses
    g.piers.forEach(function(p){ var w = 2*p.half[0]; kd(p, "box", C.concDD, p.spawn.x, 0.6, p.spawn.z, w + 0.76, 1.2, w + 0.76); for(k = 0; k < 5; k++) kd(p, "box", k % 2 ? C.concD : C.conc, p.spawn.x, 1.2 + (k + 0.5)*(gh - 2.1)/5, p.spawn.z, w + 0.56, (gh - 2.1)/5 - 0.14, w + 0.56); });   // heavy courses: this foot is thick
    g.walls.forEach(function(q){ var f = q.a1face, e = eOf(q), L = lOf(q); pf(q, f, e, "box", C.concD, 0, gh/2 - 0.5, L, gh - 1.0, 0.06, 0); for(k = 0; k < 4; k++) pf(q, f, e, "ibox", C.concDD, 0, 1.8 + k*(gh - 3.2)/3, L, 0.16, 0.05, 0.06); pf(q, f, e, "box", C.frame, 0, 1.7, 2.2, 3.2, 0.06, 0.07); pf(q, f, e, "ibox", C.concDD, 0, 1.7, 0.1, 3.2, 0.05, 0.13); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*6; kd(d, "box", C.conc, 0, gh - 0.3, 0, 2*hx + 0.7, 0.6, 2*hz + 0.7); });
    bgSet(n0, P.bg); return { w:2*hx + 2, d:2*hz + 2 };
  };
  V5_PARTS.g7uFly56 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, y = P.y0, wh = P.wh, sh = P.sh, ns = P.ns, k, i, j;
    var g = H.boxSt({ y0:y, h:wh, hx:hx - 0.25, hz:hz - 0.25, nx:P.nl || 3, nz:P.nl || 3, pw:P.pw, mw:P.pw, fl:1, MT:MC(), mat:"concrete", skin:"glass", dk:0.9, tp:C.conc, td:C.conc });
    g.piers.forEach(function(p){ kd(p, "box", C.conc, p.spawn.x, p.spawn.y, p.spawn.z, 2*p.half[0] + 0.05, 2*p.half[1], 2*p.half[2] + 0.05); kd(p, "box", C.gold, p.spawn.x, y + 0.25, p.spawn.z, 2*p.half[0] + 0.2, 0.3, 2*p.half[2] + 0.2); });
    g.panes.forEach(function(q){ var f = q.a1face, e = eOf(q), L = lOf(q), u = uOf(q); pf(q, f, e, "box", C.warm, u, y + (wh - 0.9)/2, L, wh - 1.1, 0.04, 0); [-0.25, 0.25].forEach(function(s){ pf(q, f, e, "ibox", C.frame, u + s*L, y + (wh - 0.9)/2, 0.07, wh - 1.0, 0.05, 0.04); }); pf(q, f, e, "ibox", C.frame, u, y + wh*0.42, L, 0.09, 0.05, 0.04); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*6; kd(d, "box", C.conc, 0, y + wh - 0.4, 0, 2*hx + 0.5, 0.8, 2*hz + 0.5); kd(d, "box", C.gold, 0, y + wh - 0.86, 0, 2*hx + 0.3, 0.14, 2*hz + 0.3); });
    y += wh; var secs = [];
    for(k = 0; k < ns; k++){ var cs = [];
      for(i = 0; i < 2; i++) for(j = 0; j < 2; j++){ var q2 = mem("g7uPtCore", (i - 0.5)*hx, y + sh/2, (j - 0.5)*hz, hx - 0.02, sh - 0.02, hz - 0.02, k + 2, null, null, C.conc); q2.hp = q2.hp0 = q2.hp*8; cs.push(q2); }
      F4.forEach(function(f){ var n = FN[f], X = !!n[0], e = X ? hx : hz, L = 2*(X ? hz : hx), nb = 5, at = function(u){ return H.near(cs, X ? n[0]*hx : u, X ? u : n[1]*hz); }, pu = function(g2, c, u, v, w, h, t, off){ pf(at(u), f, e, g2, c, u, y + v, w, h, t, off); };
        [-1, 1].forEach(function(s){ pu("box", k % 2 ? C.glassD : C.glass, s*L/4, sh/2, L/2, sh, 0.05, 0); });
        for(i = 0; i <= nb; i++) pu("box", i % 2 ? C.concD : C.conc, Math.max(-L/2 + 0.3, Math.min(L/2 - 0.3, -L/2 + i*L/nb)), sh/2, 0.58, sh, 0.5, 0);   // tall fins, no breaks: the tower reads as one curtain
        for(i = 0; i < nb; i++) if((i*2 + k*3 + (X ? 1 : 0)) % 7 === 0) pu("box", C.warm, (i - (nb - 1)/2)*L/nb, sh*0.5, L/nb - 0.6, sh*0.3, 0.06, 0.05);
        if(k % 2 === 1) [-1, 1].forEach(function(s){ pu("ibox", C.concD, s*L/4, sh - 0.15, L/2, 0.3, 0.3, 0.05); }); });
      secs.push(cs); y += sh; }
    var rf = secs[ns - 1], top = H.near(rf, 0, 0), a2 = P.att || [2.6, 3.6];
    kd(top, "box", C.conc, 0, y + 0.1, 0, 2*hx + 0.9, 0.5, 2*hz + 0.9);
    // the lantern: a lit glass box (a member, it counts in the height) under a thin overhanging roof
    var a = mem("g7uPtCore", 0, y + a2[1]/2, 0, 2*a2[0], a2[1], 2*a2[0], ns + 2, null, null, C.warm); a.hp = a.hp0 = a.hp*8;
    F4.forEach(function(f){ pf(a, f, a2[0], "lit", C.warm, 0, y + a2[1]*0.52, 2*a2[0] - 0.3, a2[1] - 0.8, 0.05, 0); for(i = 0; i < 4; i++) pf(a, f, a2[0], "ibox", C.frame, (i - 1.5)*(2*a2[0] - 0.3)/3, y + a2[1]*0.52, 0.12, a2[1] - 0.6, 0.08, 0.03); });
    kd(a, "box", C.roofL, 0, y + a2[1] + 0.2, 0, 2*hx + 1.6, 0.34, 2*hz + 1.6); kd(a, "box", C.gold, 0, y + a2[1], 0, 2*hx + 1.0, 0.14, 2*hz + 1.0);
    bgSet(n0, P.bg); return { w:2*hx + 2, d:2*hz + 2 };
  };
  V5_PARTS.g7uHall56 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, y = 0, f, k, sts = [], skin = P.skin || { def:"glass" };
    var base = addBlock(0, -0.25, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6, "base", {anchor:true}); kd(base, "box", C.stepD, 0, 0.06, 0, 2*hx + 0.6, 0.18, 2*hz + 0.6);
    if(P.steps) for(k = 0; k < 6; k++){ var dz = 5.2 - k*0.8; kd(base, "box", k % 2 ? C.stepD : C.step, 0, 0.1 + k*0.17, hz + 0.2 + dz/2, 2*hx + 3.0 - k*0.3, 0.2, dz); if(k === 5) kd(base, "box", C.red, 0, 0.99, hz + 0.2 + dz/2, 2.6, 0.06, dz); else kd(base, "box", C.red, 0, 0.215 + k*0.17, hz + 0.2 + dz - 0.4, 2.6, 0.05, 0.82); }   // the grand steps with a red carpet (decor, all under 1.1 m)
    for(f = 0; f <= P.up; f++){ var h = f ? P.fh : P.gh;
      var s = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:P.nx, nz:P.nz, pw:f ? 0.8 : P.pw, mw:f ? 0.8 : P.pw, fl:f, MT:MC(), mat:"concrete", wall:"cpan", skin:skin, dk:0.5, split:P.split || [2, 1], tp:C.conc, td:C.conc, tw:C.concD }); sts.push(s);
      s.piers.forEach(function(p){ var w = 2*p.half[0]; kd(p, "box", C.conc, p.spawn.x, p.spawn.y, p.spawn.z, w + 0.05, 2*p.half[1], w + 0.05); if(!f) kd(p, "box", C.gold, p.spawn.x, 0.3, p.spawn.z, w + 0.2, 0.36, w + 0.2); });
      s.panes.forEach(function(q, m){ var ff = q.a1face, e = eOf(q), L = lOf(q), u = uOf(q), hh = h - 0.5, lit = (m + f) % 3 === 0;
        pf(q, ff, e, "box", lit ? C.warm : C.glass, u, y + hh/2, L, hh - 0.1, 0.04, 0); [-0.17, 0.17].forEach(function(t){ pf(q, ff, e, "ibox", C.frame, u + t*L, y + hh/2, 0.08, hh - 0.1, 0.06, 0.04); }); pf(q, ff, e, "ibox", C.frame, u, y + hh*0.68, L, 0.09, 0.06, 0.04);
        if(!f && P.steps && ff === "z+") pf(q, ff, e, "box", C.redD, u, y + hh - 0.6, L, 1.0, 0.1, 0.05); });
      s.walls.forEach(function(q){ var ff = q.a1face, e = eOf(q), L = lOf(q), u = uOf(q); pf(q, ff, e, "box", C.concD, u, y + h/2 - 0.3, L, h - 0.7, 0.05, 0); pf(q, ff, e, "box", C.glassD, u, y + h*0.52, L*0.5, 1.1, 0.05, 0.05); });
      s.decks.forEach(function(d){ kd(d, "box", C.conc, d.spawn.x, y + h - 0.25, d.spawn.z, 2*d.half[0] + 0.35, 0.52, 2*d.half[2] + 0.35); });
      y += h; }
    var td = sts[P.up].decks, mid = H.near(td, 0, 0);
    if(P.roof === "shell"){ // the big roof: a wide overhanging slab and a curved shell (an oval cylinder lying across), gold edge
      kd(mid, "box", C.roofL, 0, y + 0.22, 0.5, 2*hx + 3.0, 0.4, 2*hz + 3.4); kd(mid, "box", C.gold, 0, y + 0.02, 0.5, 2*hx + 2.4, 0.14, 2*hz + 2.8);
      [[1, 5.0, C.roof], [0.72, 6.6, C.roofL], [0.44, 7.8, C.roof]].forEach(function(t, n){ kd(mid, "cyl", t[2], 0, y + 0.3, 0.3, t[1], (2*hx + 1.0)*t[0], 2*hz*(1 - 0.1*n) + 0.6, 0, 0, Math.PI/2); }); }
    else { kd(mid, "box", C.roofD, 0, y + 0.1, 0, 2*hx - 0.2, 0.2, 2*hz - 0.2); F4.forEach(function(q){ var v = FN[q], X = !!v[0]; kd(H.near(td, v[0]*hx, v[1]*hz), "box", C.conc, v[0]*(hx - 0.05), y + 0.4, v[1]*(hz - 0.05), X ? 0.34 : 2*hx + 0.3, 0.8, X ? 2*hz + 0.3 : 0.34); });
      [-1, 0, 1].forEach(function(s){ var X = hx > hz, x = X ? s*hx*0.55 : 0, z = X ? 0 : s*hz*0.55; kd(H.near(td, x, z), "prism", C.glassL, x, y + 0.95, z, X ? 1.9 : hx*1.1, 1.1, X ? hz*1.1 : 1.9); }); }
    bgSet(n0, P.bg); return { w:2*hx + 2, d:2*hz + 2 };
  };
})();
