// K89-harbour.js (U-301, L89 Safe Harbour): g7uHarbour89 = a white steel-framed harbour office tower: ground storey on concrete piers in steel
// sleeves with glass between, floors above in hidden core sections wearing a big outside cross frame, a signal lantern (P.crown 1) or a
// roof deck. g7uQuay89 = one bay of the quay hall: brick piers, tall sliding doors, a barrel roof. g7uBasin89 = the quay edge with a small
// dock basin and two boats (decor on a base; grey green water, never the blue of the protected house). Base rule on the ground piers.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K89: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq, bar = H.bar;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] }, FS = ["x+", "z+", "x-", "z-"];
  var C = { white:0xF1EFE8, grey:0xC4C6C2, steel:0x59666C, steelD:0x343D42, glass:0x58706E, lit:0xFFE2A0, orange:0xE07A35, brick:0xB0543E, brickD:0x8C4232, stone:0xD9CFBB, stoneD:0xA89F8C, roof:0x6F7B7C, water:0x7FAE9F, waterL:0xA0CBBB, wood:0x9A6B42, sail:0xF7F1E2 };
  function onF(h, q, g, c, ex, ez, u, y, w, hh, t, off, cx, cz){ var n = FN[q], X = !!n[0], d = (X ? ex : ez) + (off || 0) + t/2; kd(h, g, c, (cx || 0) + (X ? n[0]*d : u), y, (cz || 0) + (X ? u : n[1]*d), X ? t : w, hh, X ? w : t); }
  V5_PARTS.g7uBasin89 = function(P){ var b = addBlock(0, -0.25, 0, 3, 0.5, 3, "base", {anchor:true}), w = P.water || [5, 9, 12, 9], k; kd(b, "box", C.water, w[0], 0.03, w[1], w[2], 0.06, w[3]);
    [[w[0], w[1] - w[3]/2, w[2] + 0.8, 0.5], [w[0], w[1] + w[3]/2, w[2] + 0.8, 0.5], [w[0] - w[2]/2, w[1], 0.5, w[3]], [w[0] + w[2]/2, w[1], 0.5, w[3]]].forEach(function(q){ kd(b, "box", C.stone, q[0], 0.2, q[1], q[2], 0.4, q[3]); });
    for(k = 0; k < 6; k++) kd(b, "box", C.waterL, w[0] - w[2]*0.36 + (k*37 % 10)*w[2]*0.075, 0.07, w[1] - w[3]*0.35 + k*w[3]*0.14, 1.6, 0.03, 0.14);
    (P.boats || []).forEach(function(q, n){ var x = q[0], z = q[1], c = n % 2 ? C.orange : C.white; kd(b, "box", c, x, 0.45, z, 3.0, 0.7, 1.2); kd(b, "box", C.wood, x, 0.84, z, 2.8, 0.1, 1.0); kd(b, "box", c, x + 1.75, 0.5, z, 0.7, 0.6, 0.7); kd(b, "icyl", C.wood, x + 0.2, 2.2, z, 0.12, 2.8, 0.12); kd(b, "box", C.sail, x - 0.45, 2.1, z, 1.1, 1.9, 0.07); });
    (P.posts || []).forEach(function(q){ kd(b, "cyl", C.steelD, q[0], 0.6, q[1], 0.45, 0.8, 0.45); }); return { w:4, d:4 }; };

  V5_PARTS.g7uHarbour89 = function(P){
    var n0 = blocks.length, hx = P.hx || 4, hz = P.hz || hx, gh = P.gh || 8, H0 = P.h || 60, ns = P.ns || 5, pw = P.pw || 1.4, dk = 1.0, ch = gh - dk, y = gh, i, j, k, f, cs, ac = P.ac || C.orange;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.0, 0.5, 2*hz + 1.0, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.1, 0, 2*hx + 0.9, 0.2, 2*hz + 0.9);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:3, nz:3, pw:pw, mw:P.mw || pw, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:P.skin || { def:"wall", "x+":"glass", "z+":"glass" }, dk:dk, th:0.35, tp:C.white, td:C.white, tw:C.grey });
    g.piers.forEach(function(p){ var w = 2*p.half[0], x = p.spawn.x, z = p.spawn.z; kd(p, "box", C.white, x, p.spawn.y, z, w + 0.08, ch, w + 0.08); [0.45, ch*0.5, ch - 0.4].forEach(function(v, n){ kd(p, "ibox", n === 1 ? ac : C.steel, x, v, z, w + 0.26, n === 1 ? 0.5 : 0.7, w + 0.26); }); });
    g.walls.forEach(function(w){ var q = w.a1face, X = q[0] === "x", n = FN[q], L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], x = w.spawn.x + n[0]*w.half[0], z = w.spawn.z + n[1]*w.half[2], put = function(gm, c, v, ww, h2, t, off){ kd(w, gm, c, x + n[0]*((off || 0) + t/2), v, z + n[1]*((off || 0) + t/2), X ? t : ww, h2, X ? ww : t); }; put("box", C.grey, hh/2, L, hh, 0.05); for(k = 0; k < 5; k++) put("ibox", C.steel, hh*(0.1 + k*0.2), L, 0.12, 0.12, 0.02); put("box", C.glass, hh*0.72, L*0.7, hh*0.22, 0.1, 0.03); });
    g.panes.forEach(function(w){ var X = w.a1face[0] === "x", L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1]; [0.34, 0.68].forEach(function(v){ kd(w, "ibox", C.white, w.spawn.x, hh*v, w.spawn.z, X ? 0.2 : L, 0.14, X ? L : 0.2); }); kd(w, "ibox", C.white, w.spawn.x, hh/2, w.spawn.z, X ? 0.2 : 0.12, hh, X ? 0.12 : 0.2); kd(w, "lit", C.lit, w.spawn.x, hh*0.9, w.spawn.z, X ? 0.16 : L*0.9, 0.24, X ? L*0.9 : 0.16); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.white, 0, gh - dk/2, 0, 2*hx + 0.5, dk, 2*hz + 0.5); });
    var sh = (H0 - gh)/ns, e = [hx - 0.25, hz - 0.25];
    for(f = 0; f < ns; f++){ cs = []; for(i = -1; i < 2; i += 2) for(j = -1; j < 2; j += 2){ var q0 = mem("g7uPtCore", i*e[0]/2, y + sh/2, j*e[1]/2, e[0] - 0.02, sh - 0.02, e[1] - 0.02, 1 + f, null, null, C.white); q0.hp = q0.hp0 = q0.hp*(P.chp || 8); cs.push(q0); }
      kd(H.near(cs, 0, 0), "box", C.glass, 0, y + sh/2, 0, 2*e[0], sh, 2*e[1]);
      FS.forEach(function(q){ var X = q[0] === "x", n = FN[q], hw = X ? hz : hx, E1 = X ? hx : hz, h1 = H.near(cs, n[0]*hx, n[1]*hz), nr = Math.max(1, Math.round(sh/3.5)), d = E1 + 0.12, a0 = hw - 0.35;
        for(k = 0; k < nr; k++) onF(h1, q, "box", C.white, e[0], e[1], 0, y + (k + 0.08)*sh/nr + 0.2, 2*hw - 0.3, 0.5, 0.16, 0); for(k = -1; k < 2; k += 2) onF(h1, q, "box", C.white, e[0], e[1], k*(hw - 0.35), y + sh/2, 0.8, sh, 0.42, 0); [-0.33, 0.33].forEach(function(u){ onF(h1, q, "ibox", C.grey, e[0], e[1], u*2*hw*0.5, y + sh/2, 0.16, sh, 0.14, 0); });
        for(k = 0; k < 2; k++) onF(h1, q, "lit", C.lit, e[0], e[1], ((f*5 + k*7 + (X ? 3 : 0) + (P.seed || 0)) % 6 - 2.5)*hw*0.27, y + ((f + k*2) % nr + 0.62)*sh/nr, hw*0.3, sh/nr*0.42, 0.08, 0.02);
        var s = f % 2 ? 1 : -1, p0 = X ? [n[0]*d, y + 0.3, -s*a0] : [-s*a0, y + 0.3, n[1]*d], p1 = X ? [n[0]*d, y + sh - 0.1, s*a0] : [s*a0, y + sh - 0.1, n[1]*d]; bar(h1, P.brace || C.steel, p0[0], p0[1], p0[2], p1[0], p1[1], p1[2], 0.46); onF(h1, q, "ibox", ac, e[0], e[1], 0, y + sh - 0.12, 2*hw + 0.1, 0.34, 0.5, 0); });
      y += sh; }
    var top = H.near(cs, 0, 0); kd(top, "box", C.white, 0, y + 0.35, 0, 2*hx + 0.9, 0.7, 2*hz + 0.9);
    if(P.crown){ kd(top, "box", C.grey, 0, y + 1.7, 0, 2*hx - 2.4, 2.0, 2*hz - 2.4); kd(top, "box", ac, 0, y + 2.9, 0, 2*hx - 1.8, 0.5, 2*hz - 1.8); kd(top, "lit", C.lit, 0, y + 4.3, 0, 2.6, 2.3, 2.6); [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ kd(top, "ibox", C.steelD, q[0]*1.35, y + 4.3, q[1]*1.35, 0.22, 2.5, 0.22); }); kd(top, "cone", ac, 0, y + 6.3, 0, 3.8, 1.7, 3.8); kd(top, "icyl", C.steelD, 0, y + 8.3, 0, 0.16, 2.6, 0.16); }
    else { kd(top, "box", C.wood, 0, y + 0.76, 0, 2*hx - 0.6, 0.1, 2*hz - 0.6); FS.forEach(function(q){ onF(top, q, "ibox", C.steel, hx, hz, 0, y + 1.5, 2*(q[0] === "x" ? hz : hx), 0.1, 0.1, 0); onF(top, q, "ibox", C.steel, hx, hz, 0, y + 1.1, 2*(q[0] === "x" ? hz : hx), 0.07, 0.07, 0); }); kd(top, "box", C.grey, -hx*0.35, y + 1.8, -hz*0.35, 2.6, 2.0, 2.4); kd(top, "box", ac, -hx*0.35, y + 2.9, -hz*0.35, 3.0, 0.3, 2.8); }
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg0 || 890; return { w:2*hx + 2, d:2*hz + 2 };
  };

  V5_PARTS.g7uQuay89 = function(P){
    var n0 = blocks.length, hx = P.hx || 2.6, hz = P.hz || 3.6, gh = P.gh || 6.5, fh = P.fh || 6.0, k, i, dk = 0.6, ch = gh - dk, y = gh, ac = P.ac || C.orange;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.1, 0, 2*hx + 0.6, 0.2, 2*hz + 0.6);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:2, nz:3, pw:P.pw || 1.1, mw:P.pw || 1.1, fl:0, MT:api.mat("brick"), deck:"mdB", split:[1, 2], skin:"wall", mat:"brick", wall:"bkw", dk:dk, tp:C.brick, td:C.stone, tw:C.brick });
    g.piers.forEach(function(p){ var w = 2*p.half[0], x = p.spawn.x, z = p.spawn.z; kd(p, "box", C.brick, x, p.spawn.y, z, w + 0.05, ch, w + 0.05); kd(p, "box", C.stone, x, 0.4, z, w + 0.18, 0.8, w + 0.18); kd(p, "ibox", C.stone, x, ch - 0.3, z, w + 0.2, 0.5, w + 0.2); });
    g.walls.forEach(function(w, m){ var q = w.a1face, X = q[0] === "x", n = FN[q], L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], x = w.spawn.x + n[0]*w.half[0], z = w.spawn.z + n[1]*w.half[2], put = function(gm, c, u, v, ww, h2, t, off){ kd(w, gm, c, x + n[0]*((off || 0) + t/2) + (X ? 0 : u), v, z + n[1]*((off || 0) + t/2) + (X ? u : 0), X ? t : ww, h2, X ? ww : t); };
      put("box", C.brick, 0, hh/2, L, hh, 0.05); put("box", C.white, 0, hh*0.42, L*0.9, hh*0.84, 0.08); put("box", m % 2 ? ac : C.steel, 0, hh*0.41, L*0.8, hh*0.78, 0.12); [-0.27, 0, 0.27].forEach(function(u){ put("ibox", C.white, u*L, hh*0.41, 0.08, hh*0.78, 0.05, 0.12); }); put("lit", C.lit, 0, hh*0.93, L*0.5, 0.3, 0.1, 0.05); });
    g.decks.forEach(function(d){ kd(d, "box", C.stone, 0, gh - 0.28, d.spawn.z, 2*hx + 0.3, 0.5, 2*d.half[2] + 0.1); });
    var b = mem(P.core || "g7uDoHead", 0, y + fh/2, 0, 2*hx - 0.02, fh - 0.02, 2*hz - 0.02, 1, null, null, C.brick); kd(b, "box", C.brick, 0, y + fh/2, 0, 2*hx, fh, 2*hz);
    FS.forEach(function(q){ var X = q[0] === "x", hw = X ? hz : hx, nw = Math.max(2, Math.round(2*hw/1.7)); for(i = 0; i < nw; i++){ var u = -hw + (i + 0.5)*2*hw/nw; onF(b, q, "box", C.white, hx, hz, u, y + fh*0.5, 1.15, fh*0.62, 0.08, 0); onF(b, q, (i + (P.seed || 0)) % 4 === 0 ? "lit" : "box", (i + (P.seed || 0)) % 4 === 0 ? C.lit : C.glass, hx, hz, u, y + fh*0.5, 0.86, fh*0.54, 0.1, 0.02); } onF(b, q, "ibox", C.white, hx, hz, 0, y + fh - 0.25, 2*hw + 0.3, 0.5, 0.36, 0); });
    y += fh; var r = mem("g7uShin", 0, y + 0.82, 0, 2*hx - 2.2, 1.6, 2*hz - 0.3, 2, null, null, C.roof); kd(r, "cyl", C.roof, 0, y - 0.55, 0, 2*hx + 0.2, 2*hz - 0.3, 2*hx + 0.2, Math.PI/2, 0, 0); [-1, 1].forEach(function(s){ kd(r, "cyl", C.white, 0, y - 0.55, s*(hz - 0.12), 2*hx + 0.5, 0.2, 2*hx + 0.5, Math.PI/2, 0, 0); kd(r, "cyl", ac, 0, y + 0.95, s*(hz - 0.02), 1.4, 0.14, 1.4, Math.PI/2, 0, 0); }); kd(r, "lit", C.lit, 0, y + 2.1, 0, 0.9, 0.3, 2*hz - 1.2);
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg; return { w:2*hx + 1, d:2*hz + 1 };
  };
})();
