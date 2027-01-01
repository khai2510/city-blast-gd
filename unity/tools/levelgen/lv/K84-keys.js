// K84-keys.js (U-301, L84 Four Keys): g7uKey84 = a concrete office tower with one open side. Three faces of the ground storey are closed
// with braced steel plate over thick concrete (b.hpK = P.sk), the fourth (P.key) is an open colonnade with a glass lobby and a coloured band that runs up
// the whole tower: that is the side with something to fall on. Floors above = hidden core sections wearing a fin facade. Base rule on
// the concrete piers. g7uKeyCourt84 = the paved court (decor on a base).
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K84: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq, bar = H.bar;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] }, FS = ["x+", "z+", "x-", "z-"];
  var C = { conc:0xDCD5C6, concL:0xEFEAE0, concD:0xA8A193, steel:0x48525A, steelD:0x2F373D, rivet:0x7D8992, glass:0x4D6468, glassL:0x7FA0A0, lit:0xFFE2A2, pave:0xD2C7B2, paveD:0xB3A78F, green:0x6C9A58 };
  V5_PARTS.g7uKeyCourt84 = function(P){ var b = addBlock(0, -0.25, 0, 3, 0.5, 3, "base", {anchor:true}), k; (P.pave || []).forEach(function(q){ kd(b, "box", C.pave, q[0], 0.03, q[1], q[2], 0.06, q[3]); });
    (P.lines || []).forEach(function(q){ kd(b, "box", q[4] || C.paveD, q[0], 0.07, q[1], q[2], 0.04, q[3]); }); (P.trees || []).forEach(function(q){ kd(b, "box", C.concD, q[0], 0.25, q[1], 1.7, 0.5, 1.7); kd(b, "ibush", C.green, q[0], 1.1, q[1], 1.5, 1.4, 1.5); }); return { w:4, d:4 }; };

  V5_PARTS.g7uKey84 = function(P){
    var n0 = blocks.length, hx = P.hx || 3.6, hz = P.hz || hx, gh = P.gh || 8, H0 = P.h || 46, ns = P.ns || 4, pw = P.pw || 1.5, kf = P.key || "x+", kc = P.kc || 0xE8B23A, i, j, k, f, y = gh, dk = 1.0;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.0, 0.5, 2*hz + 1.0, "base", {anchor:true}); kd(base, "box", C.concD, 0, 0.1, 0, 2*hx + 0.9, 0.2, 2*hz + 0.9);
    var skin = { def:"wall" }; skin[kf] = "glass";
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:P.nx || 3, nz:P.nz || 3, pw:pw, mw:P.mw || pw, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:skin, dk:dk, th:0.4, tp:C.conc, td:C.concL, tw:C.steel });
    var kn = FN[kf], onKey = function(p){ return kn[0] ? p.spawn.x*kn[0] > hx - pw - 0.1 : p.spawn.z*kn[1] > hz - pw - 0.1; }, ch = gh - dk;
    g.piers.forEach(function(p){ var w = 2*p.half[0], x = p.spawn.x, z = p.spawn.z; if(onKey(p)){ kd(p, "box", C.concL, x, p.spawn.y, z, w + 0.06, ch, w + 0.06); kd(p, "box", kc, x, ch - 0.7, z, w + 0.3, 0.9, w + 0.3); kd(p, "box", C.concD, x, 0.3, z, w + 0.24, 0.6, w + 0.24); return; }
      if(P.sk) p.hpK = P.sk;   // riveted plate: this pier needs a bigger stack than the bare ones on the open side
      kd(p, "box", C.steel, x, p.spawn.y, z, w + 0.1, ch, w + 0.1); [0.5, ch*0.36, ch*0.68, ch - 0.35].forEach(function(v){ kd(p, "ibox", C.steelD, x, v, z, w + 0.3, 0.42, w + 0.3); }); });
    g.walls.forEach(function(w){ var q = w.a1face, X = q[0] === "x", L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], n = FN[q], d = X ? w.half[0] : w.half[2], yb = w.spawn.y - w.half[1]; w.hp = w.hp0 = w.hp*(P.wk || 2);
      function pq(gm, cc, a, v, ww, h2, t, off){ kd(w, gm, cc, w.spawn.x + (X ? n[0]*(d + (off || 0) + t/2) : a), yb + v, w.spawn.z + (X ? a : n[1]*(d + (off || 0) + t/2)), X ? t : ww, h2, X ? ww : t); }
      pq("box", C.steel, 0, hh/2, L, hh, 0.06); [0.02, 0.35, 0.67, 0.98].forEach(function(v){ pq("ibox", C.steelD, 0, hh*v, L, 0.3, 0.2, 0.05); });
      for(k = 0; k < 3; k++){ var v0 = hh*(0.03 + k*0.325), v1 = v0 + hh*0.3, e = d + 0.16, a0 = -L/2 + 0.15, a1 = L/2 - 0.15, fx = w.spawn.x, fz = w.spawn.z; if(X) bar(w, C.rivet, fx + n[0]*e, yb + v0, fz + (k % 2 ? a1 : a0), fx + n[0]*e, yb + v1, fz + (k % 2 ? a0 : a1), 0.24); else bar(w, C.rivet, fx + (k % 2 ? a1 : a0), yb + v0, fz + n[1]*e, fx + (k % 2 ? a0 : a1), yb + v1, fz + n[1]*e, 0.24); } });
    g.panes.forEach(function(w){ var X = w.a1face[0] === "x", L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1]; kd(w, "lit", C.lit, w.spawn.x, hh*0.62, w.spawn.z, X ? 0.16 : L*0.9, 0.24, X ? L*0.9 : 0.16); [0.3, 0.86].forEach(function(v){ kd(w, "ibox", kc, w.spawn.x, hh*v, w.spawn.z, X ? 0.2 : L, 0.14, X ? L : 0.2); }); [-0.25, 0.25].forEach(function(u){ kd(w, "ibox", C.steelD, w.spawn.x + (X ? 0 : u*L), hh/2, w.spawn.z + (X ? u*L : 0), X ? 0.18 : 0.1, hh, X ? 0.1 : 0.18); }); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.concL, 0, gh - dk/2, 0, 2*hx + 0.5, dk, 2*hz + 0.5); });
    // floors: ns core sections (2 x 2), a fin facade; the key face carries the coloured band from the lobby to the roof
    var sh = (H0 - gh)/ns, cs;
    for(f = 0; f < ns; f++){ cs = []; for(i = -1; i < 2; i += 2) for(j = -1; j < 2; j += 2){ var q0 = mem("g7uPtCore", i*hx/2, y + sh/2, j*hz/2, hx - 0.02, sh - 0.02, hz - 0.02, 1 + f, null, null, C.conc); q0.hp = q0.hp0 = q0.hp*(P.chp || 8); cs.push(q0); }
      kd(H.near(cs, 0, 0), "box", C.glass, 0, y + sh/2, 0, 2*hx - 0.1, sh, 2*hz - 0.1);
      FS.forEach(function(q){ var n = FN[q], X = !!n[0], hw = X ? hz : hx, e = X ? hx : hz, h1 = H.near(cs, n[0]*hx, n[1]*hz), nf = Math.max(3, Math.round(2*hw/1.25)), nr = Math.max(1, Math.round(sh/3.6)), vis = q[1] === "+";
        function w2(gm, cc, a, yy, ww, hq, t, off){ var d = e + (off || 0) + t/2; kd(h1, gm, cc, X ? n[0]*d : a, yy, X ? a : n[1]*d, X ? t : ww, hq, X ? ww : t); }
        for(k = 0; k <= nf; k++){ var a = -hw + 0.2 + k*(2*hw - 0.4)/nf; if(q === kf && Math.abs(a) < 1.15) continue; w2("box", k % nf ? C.conc : C.concL, a, y + sh/2, k % nf ? 0.28 : 0.6, sh, k % nf ? 0.5 : 0.56, -0.06); }
        for(k = 0; k < nr; k++) w2("box", C.concL, 0, y + k*sh/nr + 0.2, 2*hw, 0.34, 0.3, -0.06);
        if(vis) for(k = 0; k < 2; k++) w2("lit", C.lit, -hw + 0.2 + ((f*3 + k*4 + (P.seed || 0) + (X ? 2 : 0)) % nf + 0.5)*(2*hw - 0.4)/nf, y + (((f + k*2) % nr) + 0.55)*sh/nr, 0.7, sh/nr*0.5, 0.08);
        if(q === kf){ w2("box", kc, 0, y + sh/2, 2.0, sh, 0.62, -0.04); for(k = 0; k < nr; k++) w2("box", C.steelD, 0, y + (k + 0.5)*sh/nr, 0.9, sh/nr*0.56, 0.1, 0.56); } });
      y += sh; }
    var top = H.near(cs, 0, 0); kd(top, "box", C.concL, 0, y + 0.3, 0, 2*hx + 0.8, 0.6, 2*hz + 0.8); kd(top, "box", C.concD, 0, y + 1.2, 0, 2*hx - 1.8, 1.4, 2*hz - 1.8);
    kd(top, "box", kc, kn[0]*(hx - 1.1), y + 2.0, kn[1]*(hz - 1.1), kn[0] ? 2.0 : 2.3, 3.2, kn[0] ? 2.3 : 2.0); kd(top, "icyl", C.steelD, -kn[0]*hx*0.4, y + 3.4, -kn[1]*hz*0.4, 0.16, 3.4, 0.16);
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg0 || 840; return { w:2*hx + 2, d:2*hz + 2 };
  };
})();
