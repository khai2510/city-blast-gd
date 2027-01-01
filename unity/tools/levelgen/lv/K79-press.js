/* U-301 L79 "Press Tower": four kinds of one newspaper works.
 * g7uPress79  : the tower: four thick brick legs, a steel belt deck, a solid shaft drawn as brick panels in an exposed steel frame, a steel cradle on the roof
 *               holding a giant roll of paper. P = { hx, hz, gh, pw, H, ns, bg }
 * g7uRotary79 : a printing hall: two brick storeys, tall windows, a thick concrete roof slab under a saw-tooth of steel and glass.
 *               P.open = loading bays (piers, no walls) on the two long ground faces: a hit on the top topples it instead of stopping on the walls. P = { hx, hz, fh, nz, teeth, wash, bg }
 * g7uBoiler79 : the boiler house: a three-storey brick block. P = { hx, hz, fh, ns, bg }
 * g7uStack79  : its chimney, free-standing: six brick lifts on one fat brick foot. P = { ch, cw, bg }
 * Members: bk legs and piers, bkw walls, a1mdB decks, g7uPtCore shaft blocks. Everything else is decor riding a member. */
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K79: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem;
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = g; };
  var C = { br:0xB65A3A, brD:0x91442C, brL:0xCB7450, st:0xE8DCC2, stl:0x47525A, stlL:0x74828A, gl:0x86B4BC, dk:0x33302D, lit:0xFFDA8E, pap:0xFBF6E8, papD:0xC9C2B0, yel:0xE2A32F, rf:0x5C6468 };
  var CO = [[1, 1], [-1, 1], [-1, -1], [1, -1]];
  var B = function(m, X, s, e, c, u, v, wd, hh, t, off, g){ kd(m, g || "box", c, X ? s*(e + (off || 0) + t/2) : u, v, X ? u : s*(e + (off || 0) + t/2), X ? t : wd, hh, X ? wd : t); };
  V5_PARTS.g7uPress79 = function(P){
    var n0 = blocks.length, hx = P.hx || 3.6, hz = P.hz || 3.6, gh = P.gh || 8.5, pw = P.pw || 1.8, HH = P.H || 62, ns = P.ns || 6, k, y = gh, cr = 7.0, sh = (HH - gh - cr)/ns;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.8, 0.5, 2*hz + 0.8, "base", {anchor:true}); kd(base, "box", C.st, 0, 0.1, 0, 2*hx + 1.3, 0.2, 2*hz + 1.3);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:2, nz:2, pw:pw, fl:0, MT:api.mat("brick"), deck:"mdB", mat:"brick", skin:"open", dk:1.0 });
    g.piers.forEach(function(p){ kd(p, "box", C.st, p.spawn.x, 0.5, p.spawn.z, pw + 0.3, 1.0, pw + 0.3); [0.34, 0.62].forEach(function(f){ kd(p, "box", C.stl, p.spawn.x, gh*f, p.spawn.z, pw + 0.16, 0.4, pw + 0.16); }); kd(p, "box", C.stl, p.spawn.x, gh - 1.4, p.spawn.z, pw + 0.4, 0.8, pw + 0.4); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.stl, 0, gh - 0.5, 0, 2*hx + 0.6, 1.0, 2*hz + 0.6); kd(d, "box", C.yel, 0, gh - 0.5, 0, 2*hx + 0.7, 0.3, 2*hz + 0.7); });
    for(k = 0; k < ns; k++){ CO.forEach(function(q){ var m = mem("g7uPtCore", q[0]*hx/2, y + sh/2, q[1]*hz/2, hx - 0.01, sh - 0.01, hz - 0.01, 1 + k, null, null, C.br); m.hp = m.hp0 = m.hp*8;
        kd(m, "box", C.stl, q[0]*(hx + 0.04), y + sh/2, q[1]*(hz + 0.04), 0.7, sh, 0.7);
        [[q[0], 0], [0, q[1]]].forEach(function(n){ var X = !!n[0], s = X ? n[0] : n[1], e = X ? hx : hz, sd = X ? q[1] : q[0], hw = X ? hz : hx;
          B(m, X, s, e, k % 2 ? C.br : C.brL, sd*hw/2, y + sh/2, hw, sh, 0.08, 0); B(m, X, s, e, C.stl, sd*hw/2, y + 0.25, hw, 0.5, 0.3, 0.02);                                   // brick panel, floor beam
          [0.2, 0.56].forEach(function(f){ B(m, X, s, e, C.st, sd*hw*0.46, y + sh*f + sh*0.13, hw*0.62, sh*0.27, 0.06, 0.08); B(m, X, s, e, (k + (f > 0.4 ? 1 : 0)) % 3 ? C.gl : C.lit, sd*hw*0.46, y + sh*f + sh*0.13, hw*0.52, sh*0.22, 0.06, 0.13); B(m, X, s, e, C.stl, sd*hw*0.46, y + sh*f + sh*0.13, 0.1, sh*0.22, 0.05, 0.18); });
          if(k === ns - 1 || k === 0) return; H.bar(m, C.stlL, X ? s*(e + 0.3) : sd*0.15, y + 0.5, X ? sd*0.15 : s*(e + 0.3), X ? s*(e + 0.3) : sd*(hw - 0.2), y + sh, X ? sd*(hw - 0.2) : s*(e + 0.3), 0.24); }); });   // steel braces, a tall zigzag
      y += sh; }
    // the roof: a brick plinth block, a steel cradle and the giant paper roll lying along x + a loose sheet hanging over the front
    var r = mem("bkw", 0, y + 0.9, 0, 2*hx - 1.0, 1.8, 2*hz - 1.0, ns + 1, null, null, C.brD), R = 2.3; kd(r, "box", C.stl, 0, y + 0.2, 0, 2*hx + 0.5, 0.4, 2*hz + 0.5);
    [-1, 1].forEach(function(s){ H.bar(r, C.stl, s*(hx - 0.5), y + 0.4, -1.9, s*(hx - 0.5), y + 2.2 + R, 0, 0.36); H.bar(r, C.stl, s*(hx - 0.5), y + 0.4, 1.9, s*(hx - 0.5), y + 2.2 + R, 0, 0.36); });
    kd(r, "cyl", C.pap, 0, y + 2.2 + R, 0, 2*R, 2*hx - 1.8, 2*R, 0, 0, Math.PI/2); kd(r, "cyl", C.papD, 0, y + 2.2 + R, 0, 2*R*0.62, 2*hx - 1.7, 2*R*0.62, 0, 0, Math.PI/2); kd(r, "cyl", C.stl, 0, y + 2.2 + R, 0, 0.8, 2*hx - 0.4, 0.8, 0, 0, Math.PI/2);
    kd(r, "box", C.pap, 0, y + 2.2, R + 0.02, 2*hx - 2.4, 4.6, 0.1); [0, 1, 2, 3].forEach(function(i){ kd(r, "box", C.dk, i % 2 ? -0.6 : 0, y + 3.6 - i*0.85, R + 0.1, (2*hx - 3.4)*(i % 2 ? 0.7 : 1), i ? 0.22 : 0.5, 0.05); });
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 }; };
  V5_PARTS.g7uRotary79 = function(P){
    var n0 = blocks.length, hx = P.hx || 3.0, hz = P.hz || 5.2, fh = P.fh || 6.8, nz = P.nz || 3, f, y = 0, top, tn = P.teeth || 4;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.5, 0.5, 2*hz + 0.5, "base", {anchor:true}); kd(base, "box", C.st, 0, 0.1, 0, 2*hx + 0.9, 0.2, 2*hz + 0.9);
    for(f = 0; f < 2; f++){ var st = H.boxSt({ y0:y, h:fh, hx:hx, hz:hz, nx:2, nz:nz, pw:P.pw || 1.0, mw:0.9, fl:f, MT:api.mat("brick"), deck:"mdB", mat:"brick", wall:"bkw", skin:f || !P.open ? "wall" : P.open > 1 ? "open" : { "z+":"wall", "z-":"wall", def:"open" }, split:[2, 3], dk:0.45, th:0.34 }); top = st;
      st.decks.forEach(function(d){ kd(d, "box", f ? C.stl : C.st, d.spawn.x + Math.sign(d.spawn.x)*0.085, y + fh - 0.22, d.spawn.z + Math.sign(Math.round(d.spawn.z))*0.085, 2*d.half[0] + 0.17, 0.45, 2*d.half[2] + (Math.abs(d.spawn.z) > 1 ? 0.17 : 0.02)); });
      st.piers.forEach(function(p){ kd(p, "box", C.brD, p.spawn.x + Math.sign(p.spawn.x)*0.08, y + (fh - 0.45)/2, p.spawn.z, 2*p.half[0] + 0.04, fh - 0.5, 2*p.half[2] + 0.08); if(!f) kd(p, "box", C.st, p.spawn.x, 0.5, p.spawn.z, 2*p.half[0] + 0.3, 1.0, 2*p.half[2] + 0.3); });
      // open loading bays on the two long faces: dark sliding doors under a yellow rail, hung on the middle pier (they go when it goes)
      if(!f && P.open) st.piers.forEach(function(p){ if(Math.abs(p.spawn.z) > 1) return; var s = Math.sign(p.spawn.x), x = s*(hx - 0.42), bw = hz - 1.5; [-1, 1].forEach(function(q){ var z = q*(0.5 + bw/2); kd(p, "box", C.dk, x, 2.55, z, 0.12, 4.9, bw); [-0.25, 0.25].forEach(function(g){ kd(p, "box", C.stlL, x + s*0.1, 2.55, z + g*bw, 0.08, 4.7, bw*0.4); kd(p, "box", C.dk, x + s*0.16, 3.6, z + g*bw, 0.06, 1.3, bw*0.28); }); kd(p, "box", C.yel, x + s*0.2, 5.15, z, 0.3, 0.3, bw + 0.1); }); });
      if(!f && P.open > 1) st.piers.forEach(function(p){ if(p.spawn.x < 0 || Math.abs(p.spawn.z) < 1) return; var s = Math.sign(p.spawn.z), z = s*(hz - 0.42), w = 2*hx - 2.1; kd(p, "box", C.dk, 0, 2.55, z, w, 4.9, 0.12); [-0.25, 0.25].forEach(function(g){ kd(p, "box", C.stlL, g*w, 2.55, z + s*0.1, w*0.4, 4.7, 0.08); kd(p, "box", C.dk, g*w, 3.6, z + s*0.16, w*0.28, 1.3, 0.06); }); kd(p, "box", C.yel, 0, 5.15, z + s*0.2, w + 0.1, 0.3, 0.3); });
      st.walls.forEach(function(w){ var X = w.half[0] < w.half[2], s = Math.sign(X ? w.spawn.x : w.spawn.z), e = X ? hx : hz, L = 2*(X ? w.half[2] : w.half[0]), u = X ? w.spawn.z : w.spawn.x; if(P.wash) B(w, X, s, e, P.wash, u, y + (fh - 0.45)/2, L, fh - 0.5, 0.05, 0);
        B(w, X, s, e, C.st, u, y + fh*0.47, L*0.72, fh*0.64, 0.1, 0.04); B(w, X, s, e, f ? C.gl : C.dk, u, y + fh*0.47, L*0.6, fh*0.58, 0.08, 0.1); [-0.15, 0.15].forEach(function(q){ B(w, X, s, e, C.stl, u + q*L, y + fh*0.47, 0.1, fh*0.58, 0.05, 0.16); }); B(w, X, s, e, C.stl, u, y + fh*0.55, L*0.6, 0.12, 0.05, 0.16); });
      y += fh; }
    // the roof: one thick concrete slab (a tower landing on it drives it down through both storeys) carrying a saw-tooth of steel and glass (decor)
    var rs = mem("cpan", 0, y + 0.8, 0, 2*hx - 0.8, 1.6, 2*hz - 0.8, 2, null, null, C.st); kd(rs, "box", C.stl, 0, y + 1.5, 0, 2*hx - 0.5, 0.3, 2*hz - 0.5);
    for(f = 0; f < tn; f++){ var dz = (2*hz - 0.8)/tn, z = -hz + 0.4 + dz*(f + 0.5), a = Math.atan2(1.9, dz - 0.3), l = Math.hypot(1.9, dz - 0.3); kd(rs, "box", C.rf, 0, y + 2.5, z - 0.02, 2*hx - 0.6, 0.18, l, -a, 0, 0); kd(rs, "box", C.gl, 0, y + 2.4, z + (dz - 0.3)/2 + 0.04, 2*hx - 0.9, 1.9, 0.1); [-1, -0.33, 0.33, 1].forEach(function(q){ kd(rs, "box", C.stl, q*(hx - 0.5), y + 2.4, z + (dz - 0.3)/2 + 0.1, 0.16, 2.1, 0.12); }); kd(rs, "box", C.stl, 0, y + 3.45, z + (dz - 0.3)/2, 2*hx - 0.6, 0.2, 0.3); }
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 1, d:2*hz + 1 }; };
  V5_PARTS.g7uBoiler79 = function(P){
    var n0 = blocks.length, hx = P.hx || 2.9, hz = P.hz || 2.9, fh = P.fh || 5.2, ns = P.ns || 3, f, y = 0, top;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.5, 0.5, 2*hz + 0.5, "base", {anchor:true}); kd(base, "box", C.st, 0, 0.1, 0, 2*hx + 0.9, 0.2, 2*hz + 0.9);
    for(f = 0; f < ns; f++){ var st = H.boxSt({ y0:y, h:fh, hx:hx, hz:hz, nx:2, nz:2, pw:1.0, fl:f, MT:api.mat("brick"), deck:"mdB", mat:"brick", wall:"bkw", skin:"wall", dk:0.4, th:0.34 }); top = st;
      kd(st.decks[0], "box", C.st, 0, y + fh - 0.2, 0, 2*hx + 0.3, 0.4, 2*hz + 0.3); st.walls.forEach(function(w){ var X = w.half[0] < w.half[2], s = Math.sign(X ? w.spawn.x : w.spawn.z), e = X ? hx : hz; if(f){ B(w, X, s, e, C.st, 0, y + fh*0.46, 2.5, 2.9, 0.1, 0.04); B(w, X, s, e, C.gl, 0, y + fh*0.46, 2.0, 2.5, 0.08, 0.1); B(w, X, s, e, C.stl, 0, y + fh*0.46, 0.12, 2.5, 0.05, 0.16); } else { B(w, X, s, e, C.stl, 0, 1.9, 2.4, 3.7, 0.1, 0.04); B(w, X, s, e, C.yel, 0, 3.9, 2.7, 0.3, 0.3, 0.04); } });
      y += fh; }
    var r = mem("bkw", 0, y + 0.6, 0, 2*hx - 1.2, 1.2, 2*hz - 1.2, ns, null, null, C.brD); kd(r, "box", C.stl, 0, y + 1.3, 0, 2*hx - 0.8, 0.24, 2*hz - 0.8);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 1, d:2*hz + 1 }; };
  V5_PARTS.g7uStack79 = function(P){
    var n0 = blocks.length, ch = P.ch || 36, cw = P.cw || 2.4, k, y = 0, lf = [5.0].concat([0, 1, 2, 3, 4].map(function(){ return (ch - 5.0)/5; }));
    var b2 = addBlock(0, -0.25, 0, cw + 0.6, 0.5, cw + 0.6, "base", {anchor:true}); kd(b2, "box", C.st, 0, 0.1, 0, cw + 1.0, 0.2, cw + 1.0);
    for(k = 0; k < lf.length; k++){ var w = cw - k*0.14, m = mem("bk", 0, y + lf[k]/2, 0, w, lf[k] - 0.01, w, k, null, null, C.br); kd(m, "box", k % 2 ? C.br : C.brL, 0, y + lf[k]/2, 0, w + 0.06, lf[k] - 0.3, w + 0.06); kd(m, "box", k === lf.length - 1 ? C.st : C.brD, 0, y + lf[k] - 0.3, 0, w + 0.4, 0.6, w + 0.4); if(!k) kd(m, "box", C.st, 0, 0.6, 0, w + 0.4, 1.2, w + 0.4); y += lf[k]; }
    if(P.bg) bgSet(n0, P.bg);
    return { w:cw + 1, d:cw + 1 }; };
})();
