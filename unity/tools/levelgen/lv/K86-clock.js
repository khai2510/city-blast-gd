// K86-clock.js (U-301, L86 Clock Arcade): g7uClock86 = a honey brick clock tower: an arched ground storey on brick and concrete piers, a tall
// shaft of hidden core sections between white corner strips, a clock on every face, an arched belfry and a green copper roof.
// P.nz 2 = the tower stands astride the street: one big arch between two corner piers on the street faces.
// g7uArcade86 = one shopping arcade: brick piers with arches, P.st floors above, a glass roof with a copper ridge (P.nb bays along P.ax).
// g7uArcadeCourt86 = the paved street in front (decor on a base). Base rule on the ground piers.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K86: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq, bar = H.bar;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] }, FS = ["x+", "z+", "x-", "z-"];
  var C = { honey:0xD3A057, honeyD:0xB98443, white:0xF6EFE1, stone:0xE1D5BD, stoneD:0xB3A488, win:0x4A5C55, lit:0xFFDF96, copper:0x5E9C86, copperD:0x45786A, face:0xFBF7EC, hand:0x2C2B29, frame:0x3A3530, glass:0xB5D8CF, red:0xB4483A, pave:0xD8C8A8, paveD:0xBDAA86, green:0x6A9A55 };
  // decor on face q of a box (half sizes ex, ez): u along the face, y, w x h, t thick, off proud
  function onF(h, q, g, c, ex, ez, u, y, w, hh, t, off, cx, cz){ var n = FN[q], X = !!n[0], d = (X ? ex : ez) + (off || 0) + t/2; kd(h, g, c, (cx || 0) + (X ? n[0]*d : u), y, (cz || 0) + (X ? u : n[1]*d), X ? t : w, hh, X ? w : t); }
  function disc(h, q, c, ex, ez, u, y, D, t, off, cx, cz){ var n = FN[q], X = !!n[0], d = (X ? ex : ez) + (off || 0) + t/2; kd(h, "cyl", c, (cx || 0) + (X ? n[0]*d : u), y, (cz || 0) + (X ? u : n[1]*d), D, t, D, X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0); }
  V5_PARTS.g7uArcadeCourt86 = function(P){ var b = addBlock(0, -0.25, 0, 3, 0.5, 3, "base", {anchor:true}), k; (P.pave || []).forEach(function(q){ kd(b, "box", q[4] || C.pave, q[0], 0.03, q[1], q[2], 0.06, q[3]); });
    (P.stalls || []).forEach(function(q, n){ kd(b, "box", C.honeyD, q[0], 0.5, q[1], 1.9, 1.0, 1.1); for(k = 0; k < 4; k++) kd(b, "box", k % 2 ? C.white : (n % 2 ? C.copper : C.red), q[0] - 0.9 + k*0.6, 2.2, q[1], 0.6, 0.14, 1.8); [-0.85, 0.85].forEach(function(s){ kd(b, "box", C.frame, q[0] + s, 1.1, q[1] - 0.7, 0.1, 2.2, 0.1); }); });
    (P.trees || []).forEach(function(q){ kd(b, "cyl", C.stoneD, q[0], 0.25, q[1], 1.5, 0.5, 1.5); kd(b, "ibush", C.green, q[0], 1.15, q[1], 1.5, 1.5, 1.5); }); return { w:4, d:4 }; };

  function pier(p, gh, dk, c){ var w = 2*p.half[0], x = p.spawn.x, z = p.spawn.z, ch = gh - dk; kd(p, "box", c, x, p.spawn.y, z, w + 0.05, ch, w + 0.05); kd(p, "box", C.stone, x, 0.45, z, w + 0.2, 0.9, w + 0.2); kd(p, "ibox", C.white, x, ch - 0.25, z, w + 0.22, 0.5, w + 0.22); kd(p, "ibox", C.white, x, ch*0.55, z, w + 0.12, 0.34, w + 0.12); }
  function arch(w, c, lit){ var q = w.a1face, X = q[0] === "x", L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], ex = w.half[0], ez = w.half[2], x = w.spawn.x, z = w.spawn.z, yb = w.spawn.y - w.half[1], aw = Math.min(L*0.86, hh*0.66), sy = hh - aw/2 - hh*0.12, u0 = X ? 0 : 0;
    onF(w, q, "box", c, ex, ez, u0, yb + hh/2, L, hh, 0.05, 0, x, z); disc(w, q, C.white, ex, ez, 0, yb + sy, aw + 0.5, 0.1, 0.03, x, z); onF(w, q, "box", C.white, ex, ez, 0, yb + sy/2, aw + 0.5, sy, 0.1, 0.03, x, z);
    disc(w, q, lit ? C.lit : C.win, ex, ez, 0, yb + sy, aw, 0.1, 0.08, x, z); onF(w, q, lit ? "lit" : "box", lit ? C.lit : C.win, ex, ez, 0, yb + sy/2, aw, sy, 0.1, 0.08, x, z); onF(w, q, "ibox", C.frame, ex, ez, 0, yb + (sy + aw/2)/2, 0.1, sy + aw/2, 0.06, 0.18, x, z); onF(w, q, "ibox", C.frame, ex, ez, 0, yb + sy, aw, 0.12, 0.06, 0.18, x, z); }

  V5_PARTS.g7uArcade86 = function(P){
    var n0 = blocks.length, AX = (P.ax || "x") === "x", L2 = P.l || 5.4, W2 = P.w || 3.6, gh = P.gh || 7, nb = P.nb || 3, fh = P.fh || 6, st = P.st || 1, c = P.c || C.honey, hx = AX ? L2 : W2, hz = AX ? W2 : L2, k, i, f;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.1, 0, 2*hx + 0.6, 0.2, 2*hz + 0.6);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:AX ? nb + 1 : 2, nz:AX ? 2 : nb + 1, pw:P.pw || 1.1, mw:P.pw || 1.1, fl:0, MT:api.mat("brick"), deck:"mdB", split:AX ? [nb, 1] : [1, nb], skin:"wall", mat:"brick", wall:"bkw", dk:0.6, tp:c, td:C.white, tw:c });
    g.piers.forEach(function(p){ pier(p, gh, 0.6, c); }); g.walls.forEach(function(w, n){ arch(w, c, (n + (P.seed || 0)) % 2 === 0); var q = w.a1face; if((q === "z+" && AX) || (q === "x+" && !AX)){ var X = q[0] === "x", s, L = 2*Math.max(w.half[0], w.half[2]); for(s = 0; s < 4; s++){ var u = (s - 1.5)*L/4; kq(w, "box", s % 2 ? C.white : (P.awn || C.copper), w.spawn.x + (X ? w.half[0] + 0.7 : u), gh*0.56, w.spawn.z + (X ? u : w.half[2] + 0.7), X ? 1.4 : L/4, 0.1, X ? L/4 : 1.4, 0, X ? 0 : 0.36, X ? -0.36 : 0); } } });
    g.decks.forEach(function(d){ kd(d, "box", C.white, d.spawn.x, gh - 0.3, d.spawn.z, 2*d.half[0] + (AX ? 0.08 : 0.4), 0.64, 2*d.half[2] + (AX ? 0.4 : 0.08)); });
    var y = gh, bl = 2*L2/nb, tops = [];
    for(f = 0; f < st; f++){ for(k = 0; k < nb; k++){ var u0 = (k - (nb - 1)/2)*bl, bx = AX ? u0 : 0, bz = AX ? 0 : u0, ex = (AX ? bl : 2*W2)/2, ez = (AX ? 2*W2 : bl)/2, b = mem(P.core || "g7uDoHead", bx, y + fh/2, bz, 2*ex - 0.02, fh - 0.02, 2*ez - 0.02, 1 + f, null, null, c); kd(b, "box", c, bx, y + fh/2, bz, 2*ex, fh, 2*ez);
      FS.forEach(function(q){ var end = (q[0] === "x") === AX, s = q[1] === "+" ? 1 : -1; if(end && (s > 0 ? k < nb - 1 : k > 0)) return; var hw = q[0] === "x" ? ez : ex, nw = Math.max(2, Math.round(2*hw/1.9)); for(i = 0; i < nw; i++){ var u = -hw + (i + 0.5)*2*hw/nw + (q[0] === "x" ? bz : bx); onF(b, q, "box", C.white, ex, ez, u - (q[0] === "x" ? bz : bx), y + fh*0.5, 1.25, fh*0.62, 0.08, 0, bx, bz); onF(b, q, "box", (i + k + 2*f + (P.seed || 0)) % 4 === 0 ? C.lit : C.win, ex, ez, u - (q[0] === "x" ? bz : bx), y + fh*0.5, 0.95, fh*0.54, 0.1, 0.02, bx, bz); }
        onF(b, q, "ibox", C.white, ex, ez, 0, y + fh - 0.25, 2*hw + 0.1, 0.5, 0.35, 0, bx, bz); });
      tops.push(b); } y += fh; }
    for(k = 0; k < nb; k++){ var u1 = (k - (nb - 1)/2)*bl, rx = AX ? u1 : 0, rz = AX ? 0 : u1, rf = mem("g7uShin", rx, y + 0.52, rz, AX ? bl - 0.02 : 2*W2 - 2.8, 1.0, AX ? 2*W2 - 2.8 : bl - 0.02, 1 + st, null, null, C.copperD); kd(rf, "prism", C.glass, rx, y + 1.15, rz, bl, 2.3, 2*W2 - 0.2, 0, AX ? 0 : Math.PI/2, 0); kd(rf, "ibox", C.copper, rx, y + 2.3, rz, AX ? bl + 0.02 : 0.5, 0.22, AX ? 0.5 : bl + 0.02);
      [-1, 1].forEach(function(s){ var a = Math.atan2(2.3, W2 - 0.1), sl = Math.hypot(2.3, W2 - 0.1); [-0.5, 0].forEach(function(t){ var v = u1 + t*bl; if(AX) bar(rf, C.copper, v, y + 0.05, s*(W2 - 0.1), v, y + 2.34, 0, 0.2); else bar(rf, C.copper, s*(W2 - 0.1), y + 0.05, v, 0, y + 2.34, v, 0.2); }); }); }
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg; return { w:2*hx + 1, d:2*hz + 1 };
  };

  V5_PARTS.g7uClock86 = function(P){
    var n0 = blocks.length, h = P.hx || 3.8, gh = P.gh || 9, H0 = P.h || 52, ns = P.ns || 5, pw = P.pw || 1.5, dk = 1.0, c = P.c || C.honey, y = gh, i, j, k, f, cs;
    var base = addBlock(0, -0.25, 0, 2*h + 1.2, 0.5, 2*h + 1.2, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.12, 0, 2*h + 1.1, 0.24, 2*h + 1.1);
    var g = H.boxSt({ y0:0, h:gh, hx:h, hz:h, nx:3, nz:P.nz || 3, pw:pw, mw:P.mw || pw, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:"wall", wall:"bkw", dk:dk, th:0.35, tp:C.stone, td:C.white, tw:c });
    g.piers.forEach(function(p){ pier(p, gh, dk, C.stone); }); g.walls.forEach(function(w, n){ arch(w, c, n % 3 === 0); }); g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.white, 0, gh - dk/2, 0, 2*h + 0.6, dk, 2*h + 0.6); });
    var sh = (H0 - gh)/ns, e = h - 0.15;
    for(f = 0; f < ns; f++){ cs = []; for(i = -1; i < 2; i += 2) for(j = -1; j < 2; j += 2){ var q0 = mem("g7uPtCore", i*e/2, y + sh/2, j*e/2, e - 0.02, sh - 0.02, e - 0.02, 1 + f, null, null, c); q0.hp = q0.hp0 = q0.hp*(P.chp || 8); cs.push(q0); }
      kd(H.near(cs, 0, 0), "box", c, 0, y + sh/2, 0, 2*e, sh, 2*e); [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(s){ kd(H.near(cs, s[0]*e, s[1]*e), "box", C.white, s[0]*(e - 0.35), y + sh/2, s[1]*(e - 0.35), 1.1, sh, 1.1); });
      FS.forEach(function(q){ var n = FN[q], h1 = H.near(cs, n[0]*e, n[1]*e), nr = Math.max(1, Math.round(sh/4.2)); for(k = 0; k < nr; k++) [-1, 0, 1].forEach(function(u){ var v = y + (k + 0.5)*sh/nr; onF(h1, q, "box", (k + u + f + (q[0] === "x" ? 1 : 0)) % 5 === 0 ? C.lit : C.win, e, e, u*e*0.5, v, 0.8, sh/nr*0.66, 0.1, 0); onF(h1, q, "ibox", C.white, e, e, u*e*0.5, v - sh/nr*0.38, 1.1, 0.2, 0.24, 0); });
        [-0.25, 0.25].forEach(function(u){ onF(h1, q, "box", C.honeyD, e, e, u*2*e*0.5, y + sh/2, 0.3, sh, 0.16, 0); }); onF(h1, q, "box", C.white, e, e, 0, y + sh - 0.25, 2*e + 0.3, 0.5, 0.4, 0); });
      y += sh; }
    // the clock stage: one section, a clock on every face, then the belfry (arches) and the copper roof
    cs = []; var ck = P.ck || 7; for(i = -1; i < 2; i += 2) for(j = -1; j < 2; j += 2){ var q1 = mem("g7uPtCore", i*h/2, y + ck/2, j*h/2, h - 0.02, ck - 0.02, h - 0.02, 1 + ns, null, null, c); q1.hp = q1.hp0 = q1.hp*(P.chp || 8); cs.push(q1); }
    kd(H.near(cs, 0, 0), "box", c, 0, y + ck/2, 0, 2*h, ck, 2*h); [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(s){ kd(H.near(cs, s[0]*h, s[1]*h), "box", C.white, s[0]*(h - 0.35), y + ck/2, s[1]*(h - 0.35), 1.2, ck, 1.2); });
    FS.forEach(function(q){ var n = FN[q], h1 = H.near(cs, n[0]*h, n[1]*h), D = Math.min(5.4, 2*h - 1.9), yc = y + ck/2; disc(h1, q, C.copperD, h, h, 0, yc, D + 0.6, 0.16, 0); disc(h1, q, C.face, h, h, 0, yc, D, 0.16, 0.06);
      for(k = 0; k < 12; k++){ var a = k*Math.PI/6, r = D*0.41; onF(h1, q, "ibox", C.hand, h, h, Math.sin(a)*r, yc + Math.cos(a)*r, k % 3 ? 0.14 : 0.24, k % 3 ? 0.14 : 0.5, 0.06, 0.22); }
      onF(h1, q, "ibox", C.hand, h, h, 0, yc + D*0.15, 0.2, D*0.36, 0.07, 0.24); onF(h1, q, "ibox", C.hand, h, h, D*0.11, yc, D*0.28, 0.2, 0.07, 0.24); onF(h1, q, "box", C.white, h, h, 0, y + ck - 0.3, 2*h + 0.7, 0.6, 0.6, 0); });
    y += ck; var top = H.near(cs, 0, 0), r2 = h - 0.7; kd(top, "box", c, 0, y + 1.9, 0, 2*r2, 3.8, 2*r2); FS.forEach(function(q){ [-0.5, 0.5].forEach(function(u){ disc(top, q, C.hand, r2, r2, u*r2, y + 2.3, 1.5, 0.1, 0); onF(top, q, "box", C.hand, r2, r2, u*r2, y + 1.3, 1.5, 2.0, 0.1, 0); }); onF(top, q, "ibox", C.white, r2, r2, 0, y + 3.6, 2*r2 + 0.5, 0.5, 0.4, 0); });
    kd(top, "cone", C.copper, 0, y + 6.7, 0, 2*r2 + 1.0, 5.8, 2*r2 + 1.0); kd(top, "icyl", C.hand, 0, y + 10.4, 0, 0.16, 2.2, 0.16); kd(top, "dome", C.lit, 0, y + 9.5, 0, 0.7, 0.7, 0.7);
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg0; return { w:2*h + 2, d:2*h + 2 };
  };
})();
