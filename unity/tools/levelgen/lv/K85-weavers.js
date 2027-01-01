// K85-weavers.js (U-301, L85 Weaver Blocks): g7uWeavers85 = one weavers' block: a tall brick loom house and a low timber weaving shed built
// wall to wall on one brick ground storey (6 piers, big workshop windows on the camera faces), so the pair goes over together; long loom
// windows under the eaves, woven cloth hanging from poles, a stone gable on the house and a north-light glass roof on the shed.
// g7uDyeYard85 = the ground between the blocks: paving, low drying racks with cloth, dye tubs (decor on a base, nothing to shoot).
// P.ax = "x" | "z" (the long axis), P.flip = the tall house at the + end. Base rule: weak-tip on the ground piers.
// P.stone = the shared ground storey is rough-cut pale stone (key concrete) in place of brick: the same house on feet that take one charge more.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K85: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  var C = { stone:0xE2D6C0, stoneD:0xB7A88E, rock:0xCDBE9F, win:0x46606E, lit:0xFFDD8E, wood:0xB5824E, woodD:0x7A5232, slab:0x77716A, slabD:0x5A5650, sky:0xA7CBD2, pave:0xCDBFA4, frame:0x3A302A }, CL = [0xC8483C, 0xE0A63A, 0x3E8C7E, 0xEFE3CC, 0x8A4E7C];
  V5_PARTS.g7uDyeYard85 = function(P){ var b = addBlock(0, -0.25, 0, 3, 0.5, 3, "base", {anchor:true}); (P.pave || []).forEach(function(q){ kd(b, "box", C.pave, q[0], 0.03, q[1], q[2], 0.06, q[3]); });
    (P.racks || []).forEach(function(q, k){ var x = q[0], z = q[1], X = q[2] === "x", L = 3.4, i; [-1, 1].forEach(function(s){ kd(b, "box", C.woodD, x + (X ? s*L/2 : 0), 1.1, z + (X ? 0 : s*L/2), 0.16, 2.2, 0.16); }); kd(b, "box", C.woodD, x, 2.15, z, X ? L + 0.3 : 0.14, 0.14, X ? 0.14 : L + 0.3);
      for(i = 0; i < 3; i++) kd(b, "box", CL[(i + k) % 5], x + (X ? (i - 1)*1.05 : 0), 1.35, z + (X ? 0 : (i - 1)*1.05), X ? 0.9 : 0.07, 1.5, X ? 0.07 : 0.9); });
    (P.tubs || []).forEach(function(q, k){ kd(b, "cyl", C.woodD, q[0], 0.4, q[1], 1.3, 0.8, 1.3); kd(b, "cyl", CL[k % 3], q[0], 0.8, q[1], 1.08, 0.06, 1.08); }); return { w:4, d:4 }; };

  V5_PARTS.g7uWeavers85 = function(P){
    var n0 = blocks.length, ax = P.ax || "x", s = P.flip ? -1 : 1, L2 = P.l || 4.6, W2 = P.w || 2.2, gh = P.gh || 5.2, nt = P.nt || 3, ft = P.ft || 5.4, nl = P.nl || 2, fl = P.fl || 4.2, c = P.c || 0xA94B38, sd = P.seed || 0, AX = ax === "x", i, k, f;
    function X(u, w){ return AX ? u*s : w; } function Z(u, w){ return AX ? w : u*s; }
    function bx(h, g, cc, u, y, w, su, sy, sw){ kd(h, g, cc, X(u, w), y, Z(u, w), AX ? su : sw, sy, AX ? sw : su); }
    function roofPr(h, cc, u, y, w, su, sy, sw, alongU){ kd(h, "prism", cc, X(u, w), y, Z(u, w), alongU ? su : sw, sy, alongU ? sw : su, 0, alongU === AX ? 0 : Math.PI/2, 0); }   // ridge along u (or along w)
    // free faces of a house whose centre is uc, half length hu: [world face, u-face?, sign]
    function face(h, q, g, cc, uc, hu, a, y, w, hh, t, off){ var n = FN[q], isU = (q[0] === "x") === AX, d = (isU ? hu : W2) + (off || 0) + t/2, wx, wz; if(isU){ var us = (AX ? n[0] : n[1])*s; wx = X(uc + us*d, a); wz = Z(uc + us*d, a); } else { wx = AX ? uc*s + a : n[0]*d; wz = AX ? n[1]*d : uc*s + a; }
      kd(h, g, cc, wx, y, wz, q[0] === "x" ? t : w, hh, q[0] === "x" ? w : t); }
    function freeFaces(tall){ var end = (tall ? -1 : 1)*s > 0 ? "+" : "-"; return (AX ? ["z+", "z-", "x" + end] : ["x+", "x-", "z" + end]); }
    var base = addBlock(0, -0.25, 0, (AX ? 2*L2 : 2*W2) + 0.5, 0.5, (AX ? 2*W2 : 2*L2) + 0.5, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.1, 0, (AX ? 2*L2 : 2*W2) + 0.5, 0.2, (AX ? 2*W2 : 2*L2) + 0.5);
    var ST = !!P.stone, cg = ST ? C.stone : c, g = H.boxSt({ y0:0, h:gh, hx:AX ? L2 : W2, hz:AX ? W2 : L2, nx:AX ? 3 : 2, nz:AX ? 2 : 3, pw:P.pw || 1.05, mw:P.pw || 1.05, fl:0, MT:api.mat(ST ? "concrete" : "brick"), deck:"mdB", split:AX ? [2, 1] : [1, 2], skin:P.skin || { def:"wall", "x+":"glass", "z+":"glass" }, mat:ST ? "concrete" : "brick", wall:ST ? "cpan" : "bkw", dk:0.5, tp:cg, td:C.stone, tw:cg });
    g.piers.forEach(function(p){ var wx = 2*p.half[0], wz = 2*p.half[2], x = p.spawn.x, z = p.spawn.z;
      if(ST){ kd(p, "box", C.stoneD, x, p.spawn.y, z, wx + 0.04, gh - 0.5, wz + 0.04); for(k = 0; k < 4; k++) kd(p, "box", k % 2 ? C.stone : C.rock, x, 0.1 + (k + 0.5)*(gh - 0.7)/4, z, wx + 0.24, (gh - 0.7)/4 - 0.14, wz + 0.24); return; }   // four courses of rough-cut stone, dark joints
      kd(p, "box", c, x, p.spawn.y, z, wx + 0.05, gh - 0.5, wz + 0.05); kd(p, "box", C.stoneD, x, 0.35, z, wx + 0.16, 0.7, wz + 0.16); kd(p, "ibox", C.stone, x, gh*0.5, z, wx + 0.12, 0.4, wz + 0.12); kd(p, "ibox", C.stone, x, gh - 0.85, z, wx + 0.16, 0.5, wz + 0.16); });
    function work(w, glass){ var q = w.a1face, XX = q[0] === "x", Lw = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], n = FN[q], d = XX ? w.half[0] : w.half[2]; function fw(gm, cc, a, v, ww, h2, t, off){ kd(w, gm, cc, w.spawn.x + (XX ? n[0]*(d + (off || 0) + t/2) : a), w.spawn.y + v, w.spawn.z + (XX ? a : n[1]*(d + (off || 0) + t/2)), XX ? t : ww, h2, XX ? ww : t); }
      if(!glass) fw("box", cg, 0, 0, Lw, hh, 0.05); fw(glass ? "lit" : "box", glass ? C.lit : C.win, 0, -hh*0.02, Lw*0.82, hh*(glass ? 0.14 : 0.5), 0.04, 0.05); [-0.44, -0.15, 0.15, 0.44].forEach(function(t){ fw("ibox", C.frame, t*Lw, 0.1, 0.1, hh*0.86, 0.1, 0.03); }); [-0.32, 0.12, 0.46].forEach(function(t){ fw("ibox", C.frame, 0, t*hh, Lw*0.9, 0.13, 0.11, 0.03); }); fw("box", C.stone, 0, -hh*0.44, Lw, hh*0.12, 0.2, 0.02); }
    g.walls.forEach(function(w){ work(w, false); }); g.panes.forEach(function(w){ work(w, true); });
    g.decks.forEach(function(d){ kd(d, "box", C.stone, d.spawn.x, gh - 0.22, d.spawn.z, 2*d.half[0] + 0.25, 0.4, 2*d.half[2] + 0.25); });
    // the tall brick loom house (u < 0) and the low timber weaving shed (u > 0)
    var hu = L2/2, y = gh, b, top;
    for(f = 0; f < nt; f++){ b = mem(P.core || "g7uDoHead", X(-hu, 0), y + ft/2, Z(-hu, 0), (AX ? 2*hu : 2*W2) - 0.08, ft - 0.02, (AX ? 2*W2 : 2*hu) - 0.08, 1 + f, null, null, c); kd(b, "box", c, X(-hu, 0), y + ft/2, Z(-hu, 0), AX ? 2*hu : 2*W2, ft, AX ? 2*W2 : 2*hu);
      freeFaces(true).forEach(function(q){ var isU = (q[0] === "x") === AX, hw = isU ? W2 : hu, last = f === nt - 1, wh = last ? ft*0.56 : ft*0.42, vy = y + ft*(last ? 0.56 : 0.5);
        face(b, q, "box", C.stone, -hu, hu, 0, vy, hw*1.66, wh + 0.5, 0.07); for(k = -1; k <= 1; k++) face(b, q, "box", (f + k + sd + (isU ? 1 : 0)) % 4 === 0 ? C.lit : C.win, -hu, hu, k*hw*0.53, vy, hw*0.44, wh, 0.1, 0.02); face(b, q, "ibox", C.stone, -hu, hu, 0, vy + wh*0.16, hw*1.6, 0.12, 0.14, 0.02); face(b, q, "ibox", C.stone, -hu, hu, 0, y + 0.16, 2*hw + 0.16, 0.26, 0.14); });
      y += ft; top = b; }
    b = mem("g7uShin", X(-hu, 0), y + 0.58, Z(-hu, 0), AX ? 2*hu - 1.2 : W2, 1.14, AX ? W2 : 2*hu - 1.2, 1 + nt, null, null, C.slabD);
    roofPr(b, c, -hu, y + 1.2, 0, 2*hu - 0.1, 2.4, 2*W2 - 0.1, true); [1, -1].forEach(function(t){ var sl = Math.hypot(W2 + 0.3, 2.6), a = Math.atan2(2.6, W2 + 0.3); kd(b, "box", C.slab, X(-hu, t*(W2 + 0.3)/2), y + 1.36, Z(-hu, t*(W2 + 0.3)/2), AX ? 2*hu + 0.5 : sl, 0.24, AX ? sl : 2*hu + 0.5, AX ? t*a : 0, 0, AX ? 0 : -t*a); });
    bx(b, "ibox", C.stone, -hu, y + 2.72, 0, 2*hu + 0.5, 0.2, 0.34); bx(b, "box", c, -hu - hu*0.55, y + 2.6, 0, 0.8, 2.2, 0.8); bx(b, "box", C.stone, -hu - hu*0.55, y + 3.75, 0, 1.05, 0.25, 1.05);   // chimney
    // cloth poles on the tall house's camera faces
    ["z+", "x+"].forEach(function(q, m){ if(freeFaces(true).indexOf(q) < 0) return; var yy = gh + ft*1.06; for(k = 0; k < 3; k++) face(top.floor > 1 ? blocks[blocks.indexOf(top) - 1] : top, q, "box", CL[(k + sd + m) % 5], -hu, hu, (k - 1)*1.15, yy - 1.3, 0.95, 2.7, 0.07, 0.85); face(blocks[blocks.indexOf(top) - 1], q, "ibox", C.woodD, -hu, hu, 0, yy + 0.12, 3.9, 0.14, 0.14, 0.8); [-1, 1].forEach(function(t){ face(blocks[blocks.indexOf(top) - 1], q, "ibox", C.woodD, -hu, hu, t*1.7, yy + 0.12, 0.12, 0.12, 0.9, 0); }); });
    y = gh;
    for(f = 0; f < nl; f++){ b = mem(P.coreL || P.core || "g7uDoHead", X(hu, 0), y + fl/2, Z(hu, 0), (AX ? 2*hu : 2*W2) - 0.08, fl - 0.02, (AX ? 2*W2 : 2*hu) - 0.08, 1 + f, null, null, C.wood); kd(b, "box", C.wood, X(hu, 0), y + fl/2, Z(hu, 0), AX ? 2*hu - 0.1 : 2*W2 - 0.1, fl, AX ? 2*W2 - 0.1 : 2*hu - 0.1);
      freeFaces(false).forEach(function(q){ var isU = (q[0] === "x") === AX, hw = isU ? W2 : hu; for(k = 0; k <= 6; k++) face(b, q, "ibox", C.woodD, hu, hu, -hw + 0.12 + k*(2*hw - 0.24)/6, y + fl/2, 0.13, fl, 0.1, -0.05); face(b, q, "box", C.stone, hu, hu, 0, y + fl*0.52, hw*1.62, fl*0.5, 0.07); face(b, q, "box", (f + sd) % 2 ? C.lit : C.win, hu, hu, 0, y + fl*0.52, hw*1.5, fl*0.42, 0.1, 0.01); for(k = -1; k <= 1; k++) face(b, q, "ibox", C.stone, hu, hu, k*hw*0.5, y + fl*0.52, 0.12, fl*0.42, 0.14, 0.01); face(b, q, "ibox", C.woodD, hu, hu, 0, y + fl - 0.15, 2*hw + 0.1, 0.3, 0.16, -0.05); });
      y += fl; }
    b = mem("g7uShin", X(hu, 0), y + 0.14, Z(hu, 0), (AX ? 2*hu : 2*W2) - 0.5, 0.26, (AX ? 2*W2 : 2*hu) - 0.5, 1 + nl, null, null, C.slabD); bx(b, "box", C.woodD, hu, y + 0.12, 0, 2*hu + 0.4, 0.3, 2*W2 + 0.4);
    for(k = 0; k < 2; k++){ var uu = (k + 0.5)*hu, tw = hu - 0.1; roofPr(b, C.slab, uu, y + 0.98, 0, tw, 1.5, 2*W2 - 0.1, false); [1, -1].forEach(function(t){ var sl = Math.hypot(tw/2, 1.5), a = Math.atan2(1.5, tw/2), cc = (t > 0) === (s > 0) ? "lit" : "box"; kd(b, cc, cc === "lit" ? C.sky : C.slabD, X(uu + t*tw/4, 0), y + 1.06, Z(uu + t*tw/4, 0), AX ? sl - 0.1 : 2*W2 - 0.3, 0.1, AX ? 2*W2 - 0.3 : sl - 0.1, AX ? 0 : t*s*a, 0, AX ? -t*s*a : 0); }); }
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg; return { w:(AX ? 2*L2 : 2*W2) + 1, d:(AX ? 2*W2 : 2*L2) + 1 };
  };
})();
