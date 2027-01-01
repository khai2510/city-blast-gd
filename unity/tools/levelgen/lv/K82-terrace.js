// K82-terrace.js (U-301, L82 Terrace Ministry): g7uMinistry82 = a limestone office block of the stepped ministry: walled ground storey on
// concrete piers, hidden core sections wearing stone pilasters and bronze glass, a planted roof terrace; with P.log the shaft is cut by an
// open loggia storey (four concrete columns under a thick transfer deck) that carries a narrower upper tower. g7uGlassHall82 = the low
// glass entrance hall between the steps. Base rule on the ground piers; the loggia columns hold by themselves (P.log.tnt each).
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K82: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] }, FS = ["x+", "z+", "x-", "z-"];
  var K = { stone:0xE6DCC8, stoneL:0xF3ECDD, stoneD:0xC2B498, base:0xA99B80, glass:0x4C6663, glassL:0x6E8F8A, bronze:0x7A6144, dark:0x3B342C, green:0x6E9F57, greenD:0x54803F, soil:0x6A5038, copper:0x7FA892, lit:0xFFE0A0, pane:0x9CD0CC };
  function bgSet(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor && !blocks[q].bgFix) blocks[q].bg = g; }
  function P2(f, e, u){ return f[0] ? [f[0]*e, u] : [u, f[1]*e]; }
  // a planted edge round a roof: low stone trough, hedge, four small trees
  function garden(h, y, sx, sz, trees){ kd(h, "box", K.stoneL, 0, y + 0.16, 0, sx + 0.7, 0.32, sz + 0.7); kd(h, "box", K.stoneD, 0, y + 0.34, 0, sx - 1.4, 0.06, sz - 1.4);
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], e = (X ? sx : sz)/2 - 0.25, L = X ? sz : sx, p = P2(f, e, 0);
      kd(h, "box", K.stone, p[0], y + 0.62, p[1], X ? 0.7 : L + 0.4, 0.7, X ? L + 0.4 : 0.7); kd(h, "box", K.green, p[0], y + 1.2, p[1], X ? 0.6 : L - 0.3, 0.62, X ? L - 0.3 : 0.6); });
    if(trees) [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ var x = q[0]*(sx/2 - 1.7), z = q[1]*(sz/2 - 1.7); kd(h, "icyl", K.soil, x, y + 0.9, z, 0.26, 1.3, 0.26); kd(h, "ibush", K.greenD, x, y + 2.2, z, 2.0, 2.2, 2.0); }); }
  // one core section's faces: bronze glass between stone pilasters, a spandrel per floor, a cornice on top
  function facade(cs, y, sh, sx, sz){ [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(f){ var X = !!f[0], e = (X ? sx : sz)/2, L = X ? sz : sx, nb = Math.max(3, Math.round(L/2.2)), nf = Math.max(1, Math.round(sh/3.7)), k, p = P2(f, e + 0.02, 0), h = H.near(cs, p[0], p[1]);
      kd(h, "box", K.glass, p[0], y + sh/2, p[1], X ? 0.06 : L - 0.3, sh - 0.1, X ? L - 0.3 : 0.06);
      for(k = 0; k <= nb; k++){ var w = k === 0 || k === nb ? 1.0 : 0.62, u = k === 0 ? -L/2 + 0.45 : k === nb ? L/2 - 0.45 : -L/2 + k*L/nb, q = P2(f, e + 0.2, u); kd(H.near(cs, q[0], q[1]), "box", k % nb ? K.stone : K.stoneL, q[0], y + sh/2, q[1], X ? 0.44 : w, sh, X ? w : 0.44); }
      for(k = 0; k < nf; k++){ var r = P2(f, e + 0.1, 0); kd(h, "box", K.bronze, r[0], y + (k + 0.5)*sh/nf - 0.1, r[1], X ? 0.22 : L - 0.4, 0.55, X ? L - 0.4 : 0.22); } });
    kd(H.near(cs, 0, 0), "box", K.stoneL, 0, y + sh - 0.2, 0, sx + 0.9, 0.4, sz + 0.9); }

  V5_PARTS.g7uMinistry82 = function(P){
    var n0 = blocks.length, hx = P.hx || 4.5, hz = P.hz || 4.5, gh = P.gh || 7, H0 = P.hs || 28, ns = P.ns || 3, gx = P.gx || 3, gz = P.gz || 3, pw = P.pw || 1.4, sx = 2*hx, sz = 2*hz, k, i, j, y = gh, LG = P.log, chp = P.chp || 8;
    var base = addBlock(0, -0.25, 0, sx + 1.2, 0.5, sz + 1.2, "base", {anchor:true}); kd(base, "box", K.base, 0, 0.12, 0, sx + 1.0, 0.24, sz + 1.0);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:gx, nz:gz, pw:pw, mw:P.mw || pw, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:P.skin || "wall", dk:1.0, th:0.3, tp:K.stone, td:K.stoneL, tw:K.stoneD });
    g.piers.forEach(function(p){ var w = 2*p.half[0]; for(k = 0; k < 4; k++) kd(p, "box", k % 2 ? K.stoneL : K.stone, p.spawn.x, 0.5 + (k + 0.5)*(gh - 1.5)/4, p.spawn.z, w + 0.16, (gh - 1.5)/4 - 0.14, w + 0.16); kd(p, "box", K.base, p.spawn.x, 0.3, p.spawn.z, w + 0.3, 0.6, w + 0.3); });
    g.walls.forEach(function(w){ var f = FN[w.a1face], X = !!f[0], L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], d = (X ? w.half[0] : w.half[2]), put = function(g2, c, v, ww, h2, t){ kd(w, g2, c, w.spawn.x + (X ? f[0]*(d + t/2) : 0), w.spawn.y + v, w.spawn.z + (X ? 0 : f[1]*(d + t/2)), X ? t : ww, h2, X ? ww : t); };
      put("box", K.stone, 0, L, hh, 0.05); put("box", K.stoneL, -hh*0.08, L*0.8, hh*0.74, 0.1); put("box", K.glass, -hh*0.1, L*0.62, hh*0.66, 0.14); put("box", K.bronze, -hh*0.02, L*0.62, 0.16, 0.18); put("box", K.bronze, -hh*0.1, 0.1, hh*0.66, 0.18); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", K.stoneL, 0, gh - 0.5, 0, sx + 0.7, 1.0, sz + 0.7); });
    var secs = [], n1 = LG ? LG.k : ns, sh = ((LG ? LG.y : H0) - gh)/n1;
    function section(cx, cz, w, d, yy, h, fl){ var cs = [], nx = P.cx || 2, nz = P.cz || 2; for(i = 0; i < nx; i++) for(j = 0; j < nz; j++){ var q = mem("g7uPtCore", cx + (i - (nx - 1)/2)*w/nx, yy + h/2, cz + (j - (nz - 1)/2)*d/nz, w/nx - 0.02, h - 0.02, d/nz - 0.02, fl, null, null, K.stone); q.hp = q.hp0 = q.hp*chp; cs.push(q); } facade(cs, yy, h, w, d); secs.push(cs); return cs; }
    for(k = 0; k < n1; k++){ section(0, 0, sx, sz, y, sh, 1 + k); y += sh; }
    if(LG){ var uh = LG.uh || hx - 0.6, lo = secs[n1 - 1], top0 = H.near(lo, 0, 0); garden(top0, y, sx, sz, false);
      var xg = H.boxSt({ y0:y, h:LG.h, hx:uh - 0.3, hz:uh - 0.3, nx:2, nz:2, pw:LG.pw || 1.2, mw:LG.pw || 1.2, fl:20, MT:api.mat("concrete"), mat:"concrete", skin:"open", dk:LG.dk || 1.4, tp:K.stoneL, td:K.stoneL });
      xg.piers.forEach(function(p){ var per = api.perTnt ? api.perTnt(p) : 260; p.hp = p.hp0 = per*((LG.tnt || 2) - 1) + per*0.6; var w = 2*p.half[0]; kd(p, "cyl", K.stoneL, p.spawn.x, p.spawn.y, p.spawn.z, w*1.3, LG.h - (LG.dk || 1.4), w*1.3);
        kd(p, "box", K.stoneD, p.spawn.x, y + 0.3, p.spawn.z, w + 0.5, 0.6, w + 0.5); kd(p, "box", K.stoneD, p.spawn.x, y + LG.h - (LG.dk || 1.4) - 0.25, p.spawn.z, w + 0.5, 0.5, w + 0.5); });
      xg.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", K.bronze, 0, y + LG.h - (LG.dk || 1.4)/2, 0, 2*uh + 0.5, (LG.dk || 1.4) - 0.1, 2*uh + 0.5); kd(d, "box", K.stoneL, 0, y + LG.h - 0.1, 0, 2*uh + 0.9, 0.3, 2*uh + 0.9); });
      y += LG.h; sh = (H0 - y)/(ns - n1); for(k = n1; k < ns; k++){ section(0, 0, 2*uh, 2*uh, y, sh, 21 + k - n1); y += sh; } sx = sz = 2*uh; }
    var top = H.near(secs[secs.length - 1], 0, 0);
    if(P.crown){ kd(top, "box", K.stoneL, 0, y + 0.3, 0, sx + 1.1, 0.6, sz + 1.1); kd(top, "box", K.stone, 0, y + 1.5, 0, sx - 1.6, 1.9, sz - 1.6); kd(top, "box", K.bronze, 0, y + 2.6, 0, sx - 1.2, 0.3, sz - 1.2);
      kd(top, "cone", K.copper, 0, y + 4.3, 0, sx - 1.4, 3.2, sz - 1.4); kd(top, "icyl", K.dark, 0, y + 7.2, 0, 0.16, 3.2, 0.16); }
    else garden(top, y, sx, sz, true);
    bgSet(n0, P.bg0 || 820); return { w:2*hx + 2, d:2*hz + 2 };
  };

  V5_PARTS.g7uGlassHall82 = function(P){ var n0 = blocks.length, hx = P.hx || 3.6, hz = P.hz || 3.6, h = P.h || 10, k;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.2, 0.5, 2*hz + 1.2, "base", {anchor:true}); kd(base, "box", K.stoneL, 0, 0.12, 0, 2*hx + 1.0, 0.24, 2*hz + 1.0);
    var g = H.boxSt({ y0:0, h:h, hx:hx, hz:hz, nx:3, nz:3, pw:0.7, mw:0.6, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:"glass", dk:0.4, deck:"g7uShin", tp:K.stoneL, td:K.stoneL });
    g.piers.forEach(function(p){ var w = 2*p.half[0]; kd(p, "box", K.bronze, p.spawn.x, p.spawn.y, p.spawn.z, w + 0.06, h - 0.4, w + 0.06); });
    g.panes.forEach(function(w){ var X = w.a1face[0] === "x", L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1]; [0.33, 0.66].forEach(function(v){ kd(w, "ibox", K.bronze, w.spawn.x, hh*v, w.spawn.z, X ? 0.18 : L, 0.12, X ? L : 0.18); }); kd(w, "ibox", K.bronze, w.spawn.x, hh/2, w.spawn.z, X ? 0.18 : 0.1, hh, X ? 0.1 : 0.18); });
    g.decks.forEach(function(d){ kd(d, "box", K.stoneL, 0, h - 0.2, 0, 2*hx + 0.8, 0.5, 2*hz + 0.8); kd(d, "cone", K.pane, 0, h + 1.5, 0, 2*hx - 0.4, 2.9, 2*hz - 0.4); [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ H.bar(d, K.bronze, q[0]*(hx - 0.2), h + 0.1, q[1]*(hz - 0.2), 0, h + 3.0, 0, 0.2); }); kd(d, "icyl", K.bronze, 0, h + 3.3, 0, 0.3, 0.8, 0.3); });
    bgSet(n0, P.bg0 || 829); return { w:2*hx + 2, d:2*hz + 2 }; };
})();
