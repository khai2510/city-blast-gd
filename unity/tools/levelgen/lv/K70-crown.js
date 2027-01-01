// K70-crown.js (U-301, L70; needs K63-tower.js):
// g7uCrown70 = the court tower: eight thick piers round a thicker core, a one-piece shaft, an open belvedere on slim corner columns near the top, and a solid heavy
//   crown on it (P.ht: its upper ring hollow). Cut two belvedere columns side by side and the crown drops off that way.
(function(){
  var H = A1.h, T = H && H.t63, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq; if(!T){ console.error("K70: K63-tower.js missing"); return; }
  V5_PARTS.g7uCrown70 = function(P){
    var n0 = blocks.length, hx = P.hx || 4.5, gh = P.gh || 9, yb = P.yb || 51, bh = P.bh || 6, hs = P.hs || 75, ns = P.ns || 6, pw = P.pw || 1.7, cw = P.cw || 1.2, hc = P.hc || 5.2, i, j, k, dk = 1.2, ch = gh - dk,
      C = Object.assign({ wall:0xF4E6CC, wallD:0xD8C39C, rib:0xFFF9EA, glass:0x55706C, lit:0xFFD98A, gold:0xE8B03A, goldD:0xC48A22, red:0xA63D3A, dark:0x5A3330 }, P.pal || {}), F = T.F(hx, hx), base = T.slab(2*hx + 1.8, 2*hx + 1.8, 0, 0, C.wallD);
    for(i = -1; i < 2; i++) for(j = -1; j < 2; j++){ if(!i && !j) continue; var x = i*(hx - pw/2), z = j*(hx - pw/2), p = T.pier("concrete", x, z, pw, pw, 0, ch, 0, C.wall); kd(p, "box", C.red, x, 0.6, z, pw + 0.3, 1.2, pw + 0.3); for(k = 0; k < 4; k++) kd(p, "ibox", C.wallD, x, 2.1 + k*1.45, z, pw + 0.06, 0.14, pw + 0.06); kd(p, "box", C.rib, x, ch - 0.5, z, pw + 0.5, 1.0, pw + 0.5); }
    // P.core = [size, TNT]: a thick reinforced core in the middle of the hall; it holds the tower up whatever single pier goes
    var co = P.core || [3.0, 6], q0 = T.pier("rc", 0, 0, co[0], co[0], 0, ch, 0, C.dark, co[1]); q0.hpK = (co[1] - 0.4)/((P.pt || 1) - 0.4); for(k = 0; k < 4; k++) kd(q0, "ibox", C.red, 0, 1.0 + k*(ch - 1.8)/3, 0, co[0] + 0.08, 0.16, co[0] + 0.08); F.forEach(function(f){ T.on(q0, { n:f.n, X:f.X, s:f.s, e:co[0]/2, L:co[0], cx:0, cz:0 }, "box", C.lit, 0, 1.9, 1.3, 3.2, 0.12, 0.02); });
    // four slabs: only the one over the corner towards the court counts as the ground floor's, so that none is left "standing" on the core once the tower has gone over
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ var d = T.deck(q[0]*hx/2, ch, q[1]*hx/2, hx - 0.02, dk, hx - 0.02, q[0] > 0 && q[1] > 0 ? 0 : 1, C.rib, 12); kd(d, "box", C.rib, q[0]*(hx/2 + 0.2), ch + dk/2, q[1]*(hx/2 + 0.2), hx + 0.4, dk, hx + 0.4); kd(d, "box", C.gold, q[0]*(hx/2 + 0.1), gh + 0.1, q[1]*(hx/2 + 0.1), hx + 0.2, 0.3, hx + 0.2); });
    var secs = T.shaft({ y0:gh, y1:yb, ns:ns, hx:hx, hz:hx, gx:2, gz:2, fl:1, col:C.wall, mono:P.mono || 4.8, sk:P.sk }); ns = secs.length;
    secs.forEach(function(cs, s){ var y = cs.y, h = cs.h, nf = Math.max(1, Math.round(h/3.5)), fh = h/nf;
      F.forEach(function(f){ T.on(cs, f, "box", C.wall, 0, y + h/2, f.L + 0.02, h, 0.08, 0); [-1, 1].forEach(function(q){ T.on(cs, f, "box", C.red, q*(f.L/2 - 0.55), y + h/2, 1.1, h, 0.3, 0); T.on(cs, f, "box", C.rib, q*1.55, y + h/2, 0.5, h, 0.4, 0); });
        for(i = 0; i < nf; i++){ var yy = y + (i + 0.55)*fh; T.on(cs, f, "box", (i + s) % 4 ? C.glass : C.lit, 0, yy, 2.3, fh*0.66, 0.1, 0.06); [-1, 1].forEach(function(q){ T.on(cs, f, "box", (i*2 + s + q) % 5 ? C.glass : C.lit, q*2.6, yy, 1.1, fh*0.5, 0.1, 0.06); }); } T.on(cs, f, "box", C.rib, 0, y + 0.2, f.L + 0.4, 0.4, 0.44, 0); }); });
    var top = secs[ns - 1]; top.forEach(function(b){ kd(b, "box", C.rib, b.spawn.x, yb - 0.25, b.spawn.z, 2*b.half[0] + 0.5, 0.5, 2*b.half[2] + 0.5); });
    // the belvedere: four corner columns (P.bc = 8: and one in the middle of each side), a glazed lantern room inside (drawn), a rail
    var fl = 30; for(i = -1; i < 2; i++) for(j = -1; j < 2; j++){ if((!i && !j) || (P.bc !== 8 && (!i || !j))) continue; var x1 = i*(hx - cw/2 - (P.ci || 0.1)), z1 = j*(hx - cw/2 - (P.ci || 0.1)), q = T.pier("concrete", x1, z1, cw, cw, yb, bh - 1, fl, C.rib, P.ck || 1); kd(q, "box", C.gold, x1, yb + 0.3, z1, cw + 0.24, 0.6, cw + 0.24); kd(q, "box", C.gold, x1, yb + bh - 1.35, z1, cw + 0.3, 0.7, cw + 0.3); }
    var tc = H.near(top, 0, 0); kd(tc, "box", C.lit, 0, yb + (bh - 1)/2, 0, 2*hx - 4.4, bh - 1.2, 2*hx - 4.4); F.forEach(function(f){ for(k = -1; k < 2; k++) T.on(tc, f, "box", C.gold, k*1.6, yb + (bh - 1)/2, 0.16, bh - 1.2, 0.1, -2.2); });
    var cd = T.deck(0, yb + bh - 1, 0, 2*hx + 0.6, 1, 2*hx + 0.6, fl, C.rib); kd(cd, "box", C.rib, 0, yb + bh - 0.5, 0, 2*hc + 0.3, 1.0, 2*hc + 0.3);
    // the crown: solid concrete, two rings of four blocks, flaring out; gold points round its rim
    var y0 = yb + bh, hh = (hs - y0)/2, cr = []; for(k = 0; k < 2; k++) for(i = -1; i < 2; i += 2) for(j = -1; j < 2; j += 2){ var w = hc + (k ? 0.5 : 0) - 0.02, b = mem(P.ht > 1 - k ? "g7uPtCore" : "concrete", i*w/2, y0 + (k + 0.5)*hh, j*w/2, w - 0.02, hh - 0.02, w - 0.02, fl + 1 + k, null, null, C.red); b.hp = b.hp0 = b.hp*6; cr.push(b); }
    [0, 1].forEach(function(r){ var w = hc + (r ? 0.5 : 0), G = T.F(w, w), yy = y0 + r*hh, l = cr.slice(r*4, r*4 + 4); G.forEach(function(f){ T.on(l, f, "box", C.red, 0, yy + hh/2, f.L, hh, 0.08, 0); for(k = -2; k < 3; k++) T.on(l, f, "box", r ? C.gold : C.rib, k*f.L/5, yy + hh/2, 0.9, hh*0.74, 0.3, 0.05); T.on(l, f, "box", C.gold, 0, yy + 0.35, f.L + 0.5, 0.7, 0.4, 0); T.on(l, f, "box", C.goldD, 0, yy + hh - 0.25, f.L + 0.3, 0.5, 0.3, 0); });
      if(r) G.forEach(function(f){ for(k = -2; k < 3; k++){ var u = k*(f.L - 1.0)/4, X = f.X, o = f.s*(f.e - 0.5), hb = H.near(l, X ? o : u, X ? u : o), hp = k % 2 ? 2.4 : 3.8; kd(hb, "cone", C.gold, X ? o : u, hs + hp/2, X ? u : o, 1.5, hp, 1.5); kd(hb, "dome", C.red, X ? o : u, hs + hp, X ? u : o, 0.8, 0.8, 0.8); } }); });
    T.bg(n0, P.bg); return { w:2*hx + 2, d:2*hx + 2 };
  };
})();
