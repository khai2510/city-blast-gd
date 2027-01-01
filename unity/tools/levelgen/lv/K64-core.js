// K64-core.js (U-301, L64; needs K63-tower.js): g7uCore64 = a slim concrete tower that stands on ONE thick reinforced core shown on its front
// side (P.dir = the face the core stands at) and a row of P.nc lean columns on the other side. The core carries most of the weight: with it gone the tower
// goes over towards the core's side; with only a column gone it keeps standing. Strength is the size you see: P.cs metres square, P.ck TNT.
(function(){
  var H = A1.h, T = H && H.t63, kd = l6KdAdd, mem = H.mem; if(!T){ console.error("K64: K63-tower.js missing"); return; }
  V5_PARTS.g7uCore64 = function(P){
    var n0 = blocks.length, hx = P.hx || 4, hz = P.hz || 4, gh = P.gh || 8, hs = P.hs || 60, ns = P.ns || 6, cs = P.cs || 3.2, cw = P.cw || 1.1, d = P.dir || "x+", X = d.charAt(0) === "x", s = d.charAt(1) === "-" ? -1 : 1, k, i, dk = 1.0, ch = gh - dk,
      C = Object.assign({ body:0xE9DFC9, bodyD:0xCDBFA3, fin:0xFBF6E8, glass:0x5D7C80, lit:0xFFE0A0, core:0x7F8A8C, coreD:0x5F696B, acc:0xD9745A }, P.pal || {}), F = T.F(hx, hz);
    T.slab(2*hx + 1.4, 2*hz + 1.4, 0, 0, C.bodyD);
    var at = function(a, b){ return X ? [s*a, b] : [b, s*a]; }, a = (X ? hx : hz), b2 = (X ? hz : hx), q = P.mid ? [0, 0] : at(a - cs/2 - 0.1 - (P.inset || 0), 0);      // P.mid: the core in the middle, a row of P.nc columns on both sides
    // the core: one thick block, formwork lines and a hazard-free steel collar at head and foot, so it reads as the strong part
    var core = T.pier("rc", q[0], q[1], cs, cs, 0, ch, 0, C.core, P.ck || 6); if(P.ruled) core.hpK = ((P.ck || 6) - 0.4)/((P.pk || 1) - 0.4);      // a base rule (level file) sets every pier to pierTnt: keep the core at P.ck
    for(k = 0; k < 4; k++) kd(core, "ibox", C.coreD, q[0], 0.9 + k*(ch - 1.6)/3, q[1], cs + 0.08, 0.14, cs + 0.08); kd(core, "box", C.coreD, q[0], 0.3, q[1], cs + 0.5, 0.6, cs + 0.5); kd(core, "box", C.coreD, q[0], ch - 0.35, q[1], cs + 0.5, 0.7, cs + 0.5);
    var nc = P.nc || 2, row = []; for(i = 0; i < nc; i++) row.push([-1, 1 - 2*i/(nc - 1)]); if(P.mid) for(i = 0; i < nc; i++) row.push([1, 1 - 2*i/(nc - 1)]);
    row.forEach(function(rc){ var e = rc[1], r = at(rc[0]*(a - cw/2 - 0.1), e*(b2 - cw/2 - 0.1)), p = T.pier("concrete", r[0], r[1], cw, cw, 0, ch, 0, C.fin, P.pk || 4);
      kd(p, "box", C.bodyD, r[0], 0.25, r[1], cw + 0.3, 0.5, cw + 0.3); kd(p, "box", C.bodyD, r[0], ch - 0.25, r[1], cw + 0.3, 0.5, cw + 0.3); });
    // the ground slab: one piece, or (P.ruled) two halves. The half over the core counts as the floor above, so that no ground floor is left "standing" on
    // the core once the tower has gone over towards its columns
    var half = function(e){ var r = at(e*a/2, 0), g = at(e*(a/2 + 0.12), 0), w = X ? hx : 2*hx, z = X ? 2*hz : hz, t = T.deck(r[0], ch, r[1], w - (X ? 0.02 : 0), dk, z - (X ? 0 : 0.02), e > 0 ? 1 : 0, C.fin);
      kd(t, "box", C.fin, g[0], ch + dk/2, g[1], w + (X ? 0.25 : 0.5), dk, z + (X ? 0.5 : 0.25)); kd(t, "box", C.acc, g[0], ch + dk + 0.1, g[1], w + (X ? 0.15 : 0.3), 0.24, z + (X ? 0.3 : 0.15)); return t; };
    var dk0; if(P.ruled){ half(1); dk0 = half(-1); } else { dk0 = T.deck(0, ch, 0, 2*hx, dk, 2*hz, 0, C.fin); kd(dk0, "box", C.fin, 0, ch + dk/2, 0, 2*hx + 0.5, dk, 2*hz + 0.5); kd(dk0, "box", C.acc, 0, ch + dk + 0.1, 0, 2*hx + 0.3, 0.24, 2*hz + 0.3); }
    // the lobby (drawn): glass set back behind the two lean columns and along the sides up to the core, which stays bare; a door, a warm ceiling
    if(P.mid){ F.forEach(function(f){ T.on(core, { n:f.n, X:f.X, s:f.s, e:cs/2, L:cs, cx:0, cz:0 }, "box", C.acc, 0, 1.5, 1.5, 2.9, 0.12, 0.02); }); } else F.forEach(function(f){ if(f.n === d) return; var bk = f.X === X, w = bk ? f.L - 2.2 : 2*a - cs - cw - 0.4, u = bk ? 0 : s*(cw - cs - 0.2)/2, nb = Math.max(2, Math.round(w/1.6));
      T.on(dk0, f, "box", C.glass, u, ch/2 + 0.1, w, ch - 0.3, 0.12, -1.7); for(k = 0; k <= nb; k++) T.on(dk0, f, "box", C.fin, u - w/2 + k*w/nb, ch/2 + 0.1, 0.16, ch - 0.3, 0.14, -1.64); T.on(dk0, f, "box", C.fin, u, ch*0.55, w, 0.16, 0.14, -1.64);
      if(bk){ T.on(dk0, f, "box", C.acc, 0, 1.5, 1.7, 2.9, 0.14, -1.6); T.on(dk0, f, "box", C.acc, 0, 3.3, 3.0, 0.24, 1.3, -1.6); } });
    kd(dk0, "box", C.lit, 0, ch - 0.2, 0, 2*hx - 3.6, 0.16, 2*hz - 3.6);
    var secs = T.shaft({ y0:gh, y1:hs, ns:ns, hx:hx, hz:hz, gx:P.gx || 2, gz:P.gz || 2, fl:1, col:C.body, sk:P.sk, mono:P.mono }); ns = secs.length;
    secs.forEach(function(c, j){ var y = c.y, h = c.h, nf = Math.max(1, Math.round(h/3.5)), fh = h/nf;
      F.forEach(function(f){ var main = f.n === d && !P.mid; T.on(c, f, "box", C.body, 0, y + h/2, f.L + 0.02, h, 0.08, 0);
        if(main){ T.on(c, f, "box", C.core, 0, y + h/2, cs, h, 0.5, 0.05); for(i = 0; i < nf; i++) T.on(c, f, "ibox", (i + j) % 4 ? C.glass : C.lit, 0, y + (i + 0.5)*fh, cs*0.42, fh*0.42, 0.1, 0.52);      // the core goes on up the face as a dark spine
          [-1, 1].forEach(function(e){ var w = (f.L - cs)/2 - 0.5; for(i = 0; i < nf; i++) T.on(c, f, "box", (i*2 + j + e) % 5 ? C.glass : C.lit, e*(cs/2 + 0.25 + w/2), y + (i + 0.55)*fh, w, fh*0.55, 0.1, 0.06); }); }
        else { var nb = Math.max(2, Math.round(f.L/1.9)), bw = f.L/nb; for(i = 0; i < nf; i++) T.on(c, f, "box", C.glass, 0, y + (i + 0.55)*fh, f.L - 0.7, fh*0.55, 0.1, 0.04); for(k = 0; k <= nb; k++) T.on(c, f, "box", C.fin, -f.L/2 + k*bw, y + h/2, 0.3, h, 0.4, 0.04); } });
      F.forEach(function(f){ T.on(c, f, "box", C.fin, 0, y + 0.2, f.L + 0.5, 0.4, 0.34, 0.04); }); });
    // P.drums = [[x, z], ...]: red fuel drums on the pavement; P.roof: a hipped roof with a small lantern instead of the flat top with the core's head
    (P.drums || []).forEach(function(q){ var b = addBlock(q[0], 0.75, q[1], 1.1, 1.5, 1.1, "tank", { floor:0 }); b.tint = 0xD9302C; });
    var tp = secs[ns - 1], tc = H.near(tp, 0, 0); kd(tc, "box", C.fin, 0, hs + 0.4, 0, 2*hx + 0.7, 0.8, 2*hz + 0.7);
    if(P.roof){ kd(tc, "cone", C.roof || C.acc, 0, hs + 3.1, 0, 2*hx + 1.2, 4.6, 2*hz + 1.2); kd(tc, "box", C.fin, 0, hs + 4.7, 0, 1.3, 1.6, 1.3); kd(tc, "cone", C.acc, 0, hs + 6.3, 0, 1.9, 1.8, 1.9); T.bg(n0, P.bg); return { w:2*hx + 1, d:2*hz + 1 }; } var z = P.mid ? [0, 0] : at(a - cs/2, 0); kd(H.near(tp, z[0], z[1]), "box", C.core, z[0], hs + 2.0, z[1], cs, 3.4, cs); kd(H.near(tp, z[0], z[1]), "box", C.acc, z[0], hs + 3.8, z[1], cs + 0.4, 0.4, cs + 0.4);
    T.bg(n0, P.bg); return { w:2*hx + 1, d:2*hz + 1 };
  };
})();
