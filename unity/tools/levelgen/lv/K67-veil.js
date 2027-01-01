// K67-veil.js (U-301, L67; needs K63-tower.js): g7uVeil67 = a glass office behind a white steel lattice (the veil, drawn). Ground storey: bare
// columns P.st = [[x, z], ...] of material P.key ("concrete": slim, painted; "steel": heavy I-sections, they need a pile), and an optional thick
// reinforced core P.core = [x, z, size, TNT] set well off centre: the building can only go over to a side without the core.
(function(){
  var H = A1.h, T = H && H.t63, kd = l6KdAdd, mem = H.mem, bar = H.bar; if(!T){ console.error("K67: K63-tower.js missing"); return; }
  V5_PARTS.g7uVeil67 = function(P){
    var n0 = blocks.length, hx = P.hx || 5, hz = P.hz || 5, gh = P.gh || 8, hs = P.hs || 60, ns = P.ns || 6, sw = P.sw || 0.8, k = P.k || 3, i, j, dk = 1.0, ch = gh - dk,
      C = Object.assign({ steel:0x5B6672, steelL:0x8A96A3, veil:0xF2F4F0, glass:0x6FA8A4, glassD:0x4B7F7E, lit:0xFFE6AE, core:0xB8AE9C, coreD:0x8F8676, slab:0xDAD6CC, acc:0xE8A23C }, P.pal || {}), F = T.F(hx, hz);
    T.slab(2*hx + 1.4, 2*hz + 1.4, 0, 0, C.slab);
    // q = [x, z, TNT, width]: a column of its own strength (wider, clad in stone) among the plain ones of P.sw and P.k
    var key = P.key || "steel", st = key === "steel"; (P.st || []).forEach(function(q){ var fat = q[2] && q[2] > k, w = q[3] || sw, p = T.pier(key, q[0], q[1], w, w, 0, ch, 0, st ? C.steel : fat ? C.core : C.veil, k); if(fat) p.hpK = (q[2] - 0.4)/(k - 0.4);
      kd(p, "box", fat ? C.coreD : C.steelL, q[0], 0.3, q[1], w + 0.5, 0.6, w + 0.5); kd(p, "box", fat ? C.coreD : C.steelL, q[0], ch - 0.2, q[1], w + 0.5, 0.4, w + 0.5); if(fat) for(i = 0; i < 4; i++) kd(p, "ibox", C.coreD, q[0], 1.4 + i*(ch - 2.2)/3.4, q[1], w + 0.08, 0.16, w + 0.08);
      if(st) [-1, 1].forEach(function(s){ kd(p, "box", C.steelL, q[0] + s*(w/2 + 0.02), ch/2, q[1], 0.06, ch, w*0.34); kd(p, "box", C.steelL, q[0], ch/2, q[1] + s*(w/2 + 0.02), w*0.34, ch, 0.06); }); });
    var c = P.core, b = null; if(c){ b = T.pier("rc", c[0], c[1], c[2], c[2], 0, ch, 0, C.core, c[3]); b.hpK = (c[3] - 0.4)/(k - 0.4); for(i = 0; i < 4; i++) kd(b, "ibox", C.coreD, c[0], 0.8 + i*(ch - 1.4)/3, c[1], c[2] + 0.08, 0.16, c[2] + 0.08); kd(b, "box", C.coreD, c[0], ch - 0.3, c[1], c[2] + 0.5, 0.6, c[2] + 0.5); kd(b, "box", C.acc, c[0], 1.5, c[1], c[2]*0.4, 2.8, c[2] + 0.12); }
    // one slab, or (with a core) four: only the one at the corner away from the core counts as the ground floor's slab, so that none is left "standing" beside the core once the tower has gone over
    var ds = c ? [[1, 1], [1, -1], [-1, 1], [-1, -1]].map(function(q){ var over = q[0]*c[0] > 0 || q[1]*c[1] > 0, e = T.deck(q[0]*hx/2, ch, q[1]*hz/2, hx - 0.02, dk, hz - 0.02, over ? 1 : 0, C.slab, P.dt); kd(e, "box", C.slab, q[0]*(hx/2 + 0.15), ch + dk/2, q[1]*(hz/2 + 0.15), hx + 0.3, dk, hz + 0.3); kd(e, "box", C.steelL, q[0]*(hx/2 + 0.22), ch + dk - 0.1, q[1]*(hz/2 + 0.22), hx + 0.46, 0.24, hz + 0.46); return e; }) : [T.deck(0, ch, 0, 2*hx, dk, 2*hz, 0, C.slab, P.dt)];
    if(!c){ kd(ds[0], "box", C.slab, 0, ch + dk/2, 0, 2*hx + 0.6, dk, 2*hz + 0.6); kd(ds[0], "box", C.steelL, 0, ch + dk - 0.1, 0, 2*hx + 0.9, 0.24, 2*hz + 0.9); }
    // the lobby (drawn): a glass room set back behind the columns, a door, a warm ceiling; it stops at the core
    var li = P.li || 1.6; F.forEach(function(f){ var far = c && f.s*(f.X ? c[0] : c[1]) > 0, u0 = -f.L/2 + li, u1 = f.L/2 - li; if(far){ var cu = f.X ? c[1] : c[0]; if(cu < 0) u0 = cu + c[2]/2 + 0.2; else u1 = cu - c[2]/2 - 0.2; }
      var w = u1 - u0, u = (u0 + u1)/2, nb = Math.max(2, Math.round(w/1.7)); T.on(ds, f, "box", C.lobby || C.glassD, u, ch/2 + 0.1, w, ch - 0.3, 0.12, -li - 0.1); for(i = 0; i <= nb; i++) T.on(ds, f, "box", C.veil, u0 + i*w/nb, ch/2 + 0.1, 0.14, ch - 0.3, 0.14, -li - 0.04); T.on(ds, f, "box", C.veil, u, ch*0.56, w, 0.14, 0.14, -li - 0.04);
      if(!far){ T.on(ds, f, "box", C.acc, u, 1.4, 1.6, 2.7, 0.14, -li); T.on(ds, f, "box", C.acc, u, 3.0, 2.8, 0.22, 1.2, -li); } });
    ds.forEach(function(e){ kd(e, "box", C.lit, e.spawn.x, ch - 0.16, e.spawn.z, 2*e.half[0] - 1.6, 0.14, 2*e.half[2] - 1.6); });
    var secs = T.shaft({ y0:gh, y1:hs, ns:ns, hx:hx, hz:hz, gx:P.gx || 2, gz:P.gz || 2, fl:1, col:C.glassD, mono:P.mono, sk:P.sk || 12 }); ns = secs.length;
    secs.forEach(function(cs, n){ var y = cs.y, h = cs.h, nf = Math.max(1, Math.round(h/3.6)), fh = h/nf;
      F.forEach(function(f){ T.on(cs, f, "box", n % 2 ? C.glass : C.glassD, 0, y + h/2, f.L + 0.02, h, 0.08, 0); var nb = Math.max(2, Math.round(f.L/2.6));
        for(i = 0; i < nf; i++){ T.on(cs, f, "box", C.steelL, 0, y + i*fh + 0.12, f.L + 0.1, 0.2, 0.14, 0.05); if((i*3 + n*2 + f.s) % 4 === 0) T.on(cs, f, "box", C.lit, ((i + n) % nb - (nb - 1)/2)*f.L/nb, y + (i + 0.55)*fh, f.L/nb - 0.3, fh*0.66, 0.06, 0.07); }
        // the veil: one big X of white steel per section and half face, standing off the glass
        var hw = f.L/2, e = f.e + 0.55, hs2 = H.near(cs, f.X ? f.s*f.e*0.9 : 0, f.X ? 0 : f.s*f.e*0.9), P3 = function(u, v){ return f.X ? [f.s*e, v, u] : [u, v, f.s*e]; };
        [-1, 1].forEach(function(s){ var a = P3(s*hw, y), m = P3(0, y + h), a2 = P3(0, y), m2 = P3(s*hw, y + h); bar(hs2, C.veil, a[0], a[1], a[2], m[0], m[1], m[2], 0.26); bar(hs2, C.veil, a2[0], a2[1], a2[2], m2[0], m2[1], m2[2], 0.26); });
        T.on(cs, f, "box", C.veil, 0, y, f.L + 1.3, 0.3, 0.3, 0.42); }); });
    var tp = secs[ns - 1], tc = H.near(tp, 0, 0); kd(tc, "box", C.veil, 0, hs + 0.3, 0, 2*hx + 1.3, 0.5, 2*hz + 1.3); kd(tc, "box", C.slab, 0, hs + 0.6, 0, 2*hx, 0.4, 2*hz); if(c) kd(H.near(tp, c[0], c[1]), "box", C.core, c[0], hs + 2.2, c[1], c[2], 3.0, c[2]); kd(tc, "box", C.acc, c ? -c[0]*0.6 : 0, hs + 1.6, 0, 2.4, 1.6, 4.2);
    T.bg(n0, P.bg); return { w:2*hx + 1, d:2*hz + 1 };
  };
})();
