// K68-lodge.js (U-301, L68): g7uLodge68 = a slim harbour lodging house: brick shop floor on four posts, two very tall storeys of tarred boards
// (each drawn as two floors), a stepped or pointed gable with a hoist beam on the street face. P.front = z+ | x+ | x- | z-.
// Members: 4 posts on stone pads + 2 side walls + deck; per storey 4 posts + 2 side walls + deck; 2 roof slabs. One tied box, loose on its pads;
// posts and boards snap when rubble hits them, so one house starts the next along the quay.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K68: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq;
  var C = { white:0xFBF6E8, stone:0xB9AE9A, glass:0x53696E, lit:0xFFDF9C, beam:0x5A3A28, rope:0xD8B878, slate:0x4F5A60, slateD:0x3F484D };
  V5_PARTS.g7uLodge68 = function(P){
    var n0 = blocks.length, hx = P.hx || 1.9, hz = P.hz || 1.9, h0 = P.h0 || 5.0, h1 = P.h1 || 6.2, ns = P.ns || 2, rh = P.rh || 3.6, c = P.c || 0xB5483A, t = P.t || C.white, brick = P.mat === "brick", MT = api.mat(brick ? "brick" : "wood"),
      wall = brick ? "bkw" : "wwall", f = P.front || "z+", X = f.charAt(0) === "x", s = f.charAt(1) === "-" ? -1 : 1, pad = P.pad || 0.34, pw = P.pw || 0.8, k, i, j, y = h0;
    var fx = function(host, g, col, u, v, off, w, h, d, tilt){ var o = (X ? hx : hz) + off; kq(host, g, col, X ? s*o : u, v, X ? u : s*o, X ? d : w, h, X ? w : d, 0, X ? 0 : (tilt || 0)*s, X ? -(tilt || 0)*s : 0); };   // a decor box on the street face
    var bk = function(host, col, u, v, off, w, h, d){ var o = -((X ? hx : hz) + off); kd(host, "box", col, X ? s*o : u, v, X ? u : s*o, X ? d : w, h, X ? w : d); };      // the plain back face
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ addBlock(q[0]*(hx - pw/2), -0.25, q[1]*(hz - pw/2), pad, 0.5, pad, "base", {anchor:true}); });
    var bs = blocks[n0]; kd(bs, "box", C.stone, 0, 0.1, 0, 2*hx + 0.4, 0.2, 2*hz + 0.4);
    // the harbour basin (drawn on this house's fixed footing, nothing in it can be hit): P.basin = [dx, dz, radius]
    if(P.basin){ var q0 = P.basin, r0 = q0[2], bx = q0[0], bz = q0[1]; kd(bs, "cyl", 0xD9C7A2, bx, 0.1, bz, 2*r0 + 5.6, 0.2, 2*r0 + 5.6); kd(bs, "cyl", C.stone, bx, 0.2, bz, 2*r0 + 1.0, 0.4, 2*r0 + 1.0); kd(bs, "cyl", 0x63B8A6, bx, 0.3, bz, 2*r0, 0.26, 2*r0); kd(bs, "cyl", 0x86CDBB, bx - r0*0.2, 0.33, bz - r0*0.15, r0*0.9, 0.24, r0*0.9);
      for(k = 0; k < 10; k++){ var a = k*Math.PI/5 + 0.2; kd(bs, "icyl", C.beam, bx + Math.cos(a)*(r0 + 0.25), 0.7, bz + Math.sin(a)*(r0 + 0.25), 0.34, 0.8, 0.34); }
      [[-0.42, 0.3, 0.5, 0xB5483A, C.white], [0.4, -0.38, -0.7, 0x7E9B6A, 0xF2C46A], [0.3, 0.46, 2.2, 0xE8A93C, C.white]].forEach(function(b){ var x = bx + b[0]*r0, z = bz + b[1]*r0, u = Math.cos(b[2]), v = Math.sin(b[2]);
        kq(bs, "box", b[3], x, 0.72, z, 3.2, 0.7, 1.3, b[2], 0, 0); kq(bs, "box", C.beam, x, 1.1, z, 3.5, 0.14, 1.5, b[2], 0, 0); kd(bs, "cyl", C.beam, x, 2.8, z, 0.14, 3.6, 0.14); kq(bs, "box", b[4], x + u*0.62, 2.9, z - v*0.62, 1.1, 2.5, 0.06, b[2], 0, 0); kq(bs, "box", b[4], x - u*0.5, 2.5, z + v*0.5, 0.8, 1.6, 0.06, b[2], 0, 0); }); }
    var sk = { def:"open" }; (X ? ["z+", "z-"] : ["x+", "x-"]).forEach(function(q){ sk[q] = "wall"; });
    for(i = 0; i <= ns; i++){ var g = i === 0, h = g ? h0 : h1, yy = g ? 0 : y, st = H.boxSt({ y0:yy, h:h, hx:hx - (g ? 0 : 0.04), hz:hz - (g ? 0 : 0.04), nx:2, nz:2, pw:g ? pw : 0.7, mw:0.6, fl:i, MT:MT, deck:brick ? "mdB" : "mdW", skin:sk, mat:brick ? "brick" : "wood", wall:wall, dk:0.4, tp:g ? C.stone : c, td:C.beam, tw:c });
      st.walls.forEach(function(w){ var a = w.a1face.charAt(0) === "x", L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], o = (a ? w.half[0] : w.half[2]) + 0.05, sg = w.a1face.charAt(1) === "-" ? -1 : 1, B = function(g2, col, u, v, ww, hh2, tt, off){ var d = sg*((a ? w.half[0] : w.half[2]) + (off || 0) + tt/2); kd(w, g2, col, w.spawn.x + (a ? d : u), w.spawn.y + v, w.spawn.z + (a ? u : d), a ? tt : ww, hh2, a ? ww : tt); };
        B("box", c, 0, 0, L + 0.7, hh, 0.12); if(!brick) for(j = 0; j < 6; j++) B("ibox", C.beam, 0, -hh/2 + (j + 0.5)*hh/6, L + 0.7, 0.05, 0.14); if(!g) for(j = 0; j < 2; j++){ B("box", t, 0, -hh*0.22 + j*hh*0.46, 1.0, 1.3, 0.08, 0.1); B("box", (i + j + (P.seed || 0)) % 3 ? C.glass : C.lit, 0, -hh*0.22 + j*hh*0.46, 0.72, 1.02, 0.1, 0.12); } });
      var d0 = st.decks[0]; kd(d0, "box", t, 0, yy + h - 0.16, 0, 2*hx + 0.2, 0.34, 2*hz + 0.2);
      if(g){ fx(d0, "box", C.glass, 0, h*0.42, -0.35, 2*hx - 0.4, h*0.72, 0.12); fx(d0, "box", C.beam, -hx*0.38, h*0.33, -0.28, 0.95, h*0.58, 0.14); bk(d0, c, 0, h*0.44, -0.2, 2*hx - 0.3, h*0.84, 0.12); bk(d0, C.beam, 0, h*0.3, -0.12, 1.0, h*0.56, 0.1); fx(d0, "box", P.awn || 0xE0533D, 0, h - 1.05, 0.5, 2*hx - 0.1, 0.12, 1.2, 0.4); }
      else { fx(d0, "box", c, 0, yy + h/2, -0.14, 2*hx - 0.06, h, 0.14);                                                                    // street face (decor on the deck above: it falls with the house)
        for(j = 0; j < 2; j++){ var v = yy + h*(0.26 + 0.48*j); [-1, 1].forEach(function(q){ fx(d0, "box", t, q*hx*0.46, v, 0.0, 1.0, 1.7, 0.1); fx(d0, "box", (j + i + q + (P.seed || 0)) % 4 === 1 ? C.lit : C.glass, q*hx*0.46, v, 0.05, 0.72, 1.4, 0.1); }); fx(d0, "ibox", t, 0, v - 1.05, 0.05, 2*hx - 0.3, 0.16, 0.2); }
        bk(d0, c, 0, yy + h/2, -0.14, 2*hx - 0.06, h, 0.14); for(j = 0; j < 2; j++){ bk(d0, t, 0, yy + h*(0.26 + 0.48*j), 0.0, 1.0, 1.5, 0.08); bk(d0, (i + j + (P.seed || 0)) % 4 ? C.glass : C.lit, 0, yy + h*(0.26 + 0.48*j), 0.05, 0.72, 1.2, 0.08); }
        y += h1; } }
    // roof: two light slabs; slate planes with the ridge towards the street, a pointed or stepped gable, hoist beam and rope
    var w0 = 2*(X ? hz : hx), l0 = 2*(X ? hx : hz), r1 = mem("g7uShin", 0, y + rh*0.22, 0, X ? l0 - 0.2 : w0*0.86, rh*0.44, X ? w0*0.86 : l0 - 0.2, ns + 1, null, null, c), r2 = mem("g7uShin", 0, y + rh*0.62, 0, X ? l0 - 0.3 : w0*0.44, rh*0.36, X ? w0*0.44 : l0 - 0.3, ns + 1, null, null, c), ra = Math.atan2(rh, w0/2), rl = Math.hypot(rh, w0/2) + 0.3;
    [-1, 1].forEach(function(q){ if(X) kq(r1, "box", P.rf || C.slate, 0, y + rh/2 + 0.1, q*w0/4, l0 + 0.1, 0.2, rl, 0, q*ra, 0); else kq(r1, "box", P.rf || C.slate, q*w0/4, y + rh/2 + 0.1, 0, rl, 0.2, l0 + 0.1, 0, 0, -q*ra); });
    for(k = 0; k < 4; k++) fx(r1, "box", c, 0, y + (k + 0.5)*(rh + 0.4)/4, -0.05, w0*(1 - k*0.25) + 0.1, (rh + 0.4)/4 + 0.02, 0.3); if(P.step) for(k = 0; k < 4; k++) fx(r1, "box", t, 0, y + (k + 1)*(rh + 0.4)/4, 0.0, w0*(1 - k*0.25) + 0.24, 0.16, 0.4);
    fx(r1, "box", t, 0, y + rh*0.34, 0.14, 0.9, 1.1, 0.08); fx(r1, "box", C.glass, 0, y + rh*0.34, 0.18, 0.64, 0.84, 0.08); fx(r2, "box", C.beam, 0, y + rh*0.78, 0.5, 0.2, 0.22, 1.3); fx(r2, "ibox", C.rope, 0, y + rh*0.78 - 1.2, 0.95, 0.06, 2.3, 0.06);
    var DF = {}; for(k = n0; k < blocks.length; k++){ var b = blocks[k]; if(b.anchor) continue; b.bg = P.bg; if(/^(bk|bkw|wpost|wwall)$/.test(b.key)) b.def = DF[b.key] = DF[b.key] || Object.assign({}, b.def, { bond:"concrete", shatter:P.snap || b.def.shatter }); }
    return { w:2*hx + 1, d:2*hz + 1 };
  };
})();
