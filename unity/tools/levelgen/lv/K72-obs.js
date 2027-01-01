/* U-301 L72 "Observatory Hall": three kinds.
 * g7uObsBase72 : the eight-sided podium: one storey of eight thick stone-clad concrete posts (P.cw), arched panels between them. P = { r, h, cw, bg }
 * g7uObsHall72 : the domed hall standing on it (its own building id, same bond group): an open gallery of slim posts first, then storeys of glass and
 *                concrete, a drum and the dome. P = { y0, r, gh (gallery), gw (gallery post), hs, ns, cw, bg }
 * g7uObsWing72 : an annex: a square concrete pavilion with a low copper dome. P = { hx, hz, fh, gw (thick stone ground corners), ns, bg }
 * Members: concrete posts, cpan walls, mglass panes, a1mdC floors (o8: two crossing strips per storey). Everything else is decor riding a member. */
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K72: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq, oct = H.oct;
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = g; };
  var C = { stone:0xE7DDC8, stoneD:0xC9BCA2, wall:0xF3EBDC, post:0xDCCFB6, trim:0xFFFFFF, cop:0x4E9A8C, copD:0x3C7D72, gold:0xE8B23A, glass:0x86BCD2, dark:0x3B4450, lit:0xFFE0A0 };
  // one octagon storey like A1's octSt, but the floor is TWO CROSSING STRIPS, one on top of the other, instead of three pieces: a strip is held by posts at both
  // ends, so it never turns; octSt's side pieces hang on one pair of posts, and under this tall tower about 40 joints broke before the first blast.
  // o = { y0, h, r, cw, fl, wall, dk, th, tp, td, tw, dir, bd, bs }: dir 0 = the lower strip runs along x, 1 = along z; bd, bs = dir and strip thickness of the
  // floor below (bs 0 on the ground): the posts standing on its lower strip start that much deeper
  var o8 = function(o){ var r = o.r, cw = o.cw, sd = o.dk/2, ch = o.h - o.dk, dir = o.dir || 0, bs = o.bs || 0, px = r - cw/2, a = r*0.4142, pa = Math.max(cw/2 + 0.02, a - cw/2), a2 = Math.max(a, pa + cw/2), L = 2*(r - 0.06), th = o.th || 0.24, len = 2*pa - cw - 0.04, out = { posts:[], decks:[], walls:[], o:o };
    var bot = function(X){ return o.y0 - ((X ? 0 : 1) === (o.bd || 0) ? bs : 0); }, top = function(X){ return o.y0 + ch + ((X ? 0 : 1) === dir ? 0 : sd); };
    [[px, pa, 1, 1], [px, -pa, 1, 0], [-px, pa, 0, 1], [-px, -pa, 0, 0], [pa, px, 1, 2], [-pa, px, 0, 2], [pa, -px, 1, -1], [-pa, -px, 0, -1]].forEach(function(q, n){ var y0 = bot(n < 4), y1 = top(n < 4); out.posts.push(mem(o.MT.pier, q[0], (y0 + y1)/2, q[1], cw, y1 - y0, cw, o.fl, q[2], q[3], o.tp)); });
    [!dir, !!dir].forEach(function(X){ var d = mem("a1mdC", 0, top(X) + sd/2, 0, X ? L : 2*a2, sd, X ? 2*a2 : L, o.fl); d.tint = o.td; out.decks.unshift(d); });   // decks[0] = the upper strip
    if(o.wall && len > 0.3) [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(q){ var X = !!q[0], y0 = bot(X), hh = top(X) - y0 - 0.05, wl = mem(o.wall, q[0]*(r - th/2), y0 + hh/2, q[1]*(r - th/2), X ? th : len, hh, X ? len : th, o.fl, null, null, o.tw); wl.a1f = q; out.walls.push(wl); });
    return out; };
  // the four axis faces carry a real panel; the four diagonal faces are decor on the posts
  var DI = [1, 3, 5, 7];
  V5_PARTS.g7uObsBase72 = function(P){
    var n0 = blocks.length, r = P.r || 6, h = P.h || 8, cw = P.cw || 1.8, MT = api.mat("concrete");
    var base = addBlock(0, -0.25, 0, 2*r + 1.2, 0.5, 2*r + 1.2, "base", {anchor:true});
    oct(base, 0xD5C8AC, 0, 0.18, r + 1.3); oct(base, 0xE6DBC2, 0.18, 0.17, r + 0.7);
    var st = o8({ y0:0, h:h, r:r, cw:cw, fl:0, MT:MT, wall:"cpan", dk:P.dk || 0.5, tp:C.stoneD, td:C.stone, tw:C.wall, th:0.5 });
    st.posts.forEach(function(p){ for(var k = 0; k < 5; k++) kd(p, "box", k % 2 ? C.stone : C.stoneD, p.spawn.x, 0.75 + k*(h - 0.9)/5, p.spawn.z, cw + 0.16, (h - 0.9)/5 - 0.12, cw + 0.16); });   // rusticated blocks: the thick foot
    st.walls.forEach(function(w){ var q = w.a1f, X = !!q[0], d = r + 0.03; kd(w, "box", C.dark, q[0]*d, h*0.4, q[1]*d, X ? 0.1 : 1.5, h*0.62, X ? 1.5 : 0.1); kd(w, "lit", C.lit, q[0]*(d + 0.04), h*0.36, q[1]*(d + 0.04), X ? 0.08 : 1.0, h*0.5, X ? 1.0 : 0.08); });
    oct(st.decks[0], C.stone, h - 0.55, 0.6, r + 0.4); oct(st.decks[0], C.trim, h - 0.12, 0.2, r + 0.55);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*r + 2, d:2*r + 2 }; };
  V5_PARTS.g7uObsHall72 = function(P){
    var n0 = blocks.length, r = P.r || 5.6, y = P.y0 || 8, gh = P.gh || 5.2, gw = P.gw || 0.85, hs = P.hs || 5.4, ns = P.ns || 7, cw = P.cw || 1.0, MT = api.mat("concrete"), s, k, sts = [];
    // the gallery: eight slim posts, glass between them
    var g = o8({ y0:y, dir:1, bd:0, bs:0.25, h:gh, r:r, cw:gw, fl:1, MT:MT, wall:"mglass", dk:0.5, tp:0xF7F1E4, td:C.stone, th:0.12 }); sts.push(g);
    g.posts.forEach(function(p){ kd(p, "box", C.gold, p.spawn.x, y + 0.3, p.spawn.z, gw + 0.2, 0.5, gw + 0.2); kd(p, "box", C.gold, p.spawn.x, y + gh - 0.75, p.spawn.z, gw + 0.2, 0.4, gw + 0.2); });
    g.walls.forEach(function(w){ var q = w.a1f, X = !!q[0]; [-0.5, 0.5].forEach(function(u){ kd(w, "box", C.gold, q[0]*(r + 0.02) + (X ? 0 : u), w.spawn.y, q[1]*(r + 0.02) + (X ? u : 0), 0.1, 2*w.half[1], 0.1); }); });
    kd(g.decks[0], "icyl", C.dark, 0, y + gh/2, 0, 2.4, gh - 0.8, 2.4); oct(g.decks[0], C.gold, y + gh - 0.5, 0.22, r + 0.42); oct(g.decks[0], C.stone, y + gh - 0.28, 0.5, r + 0.3);
    y += gh;
    for(s = 0; s < ns; s++){ var gl = s % 3 === 1, st = o8({ y0:y, dir:s % 2, bd:1 - s % 2, bs:s ? 0.2 : 0.25, h:hs, r:r, cw:cw, fl:s + 2, MT:MT, wall:gl ? "mglass" : "cpan", dk:0.4, tp:C.post, td:C.stone, tw:C.wall, th:gl ? 0.12 : 0.18 }); sts.push(st);
      st.walls.forEach(function(w){ var q = w.a1f, X = !!q[0], d = r + 0.03; if(gl){ [-0.9, 0, 0.9].forEach(function(u){ kd(w, "box", C.trim, q[0]*d + (X ? 0 : u), w.spawn.y, q[1]*d + (X ? u : 0), 0.09, 2*w.half[1], 0.09); }); kd(w, "box", C.trim, q[0]*d, w.spawn.y + 0.4, q[1]*d, X ? 0.09 : 2*w.half[0], 0.12, X ? 2*w.half[2] : 0.09); }
        else { kd(w, "box", C.trim, q[0]*d, y + hs*0.48, q[1]*d, X ? 0.1 : 1.6, 3.2, X ? 1.6 : 0.1); kd(w, "box", C.glass, q[0]*(d + 0.05), y + hs*0.48, q[1]*(d + 0.05), X ? 0.08 : 1.2, 2.8, X ? 1.2 : 0.08); } });
      // the diagonal faces: a stone sheet between two posts with one tall window (decor on the nearer post)
      DI.forEach(function(i){ var an = i*Math.PI/4, x = Math.sin(an), z = Math.cos(an), q = H.near(st.posts, x*r, z*r), rr = r - 0.06, wd = 2*r*0.4142 - 0.7; kq(q, "box", gl ? C.glass : C.wall, x*rr, y + hs/2 - 0.2, z*rr, wd, hs - 0.5, 0.16, an); kq(q, "box", C.trim, x*(rr + 0.1), y + hs*0.48, z*(rr + 0.1), 1.5, 3.2, 0.1, an); kq(q, "box", C.glass, x*(rr + 0.15), y + hs*0.48, z*(rr + 0.15), 1.1, 2.8, 0.1, an); });
      oct(st.decks[0], s === ns - 1 ? C.gold : C.stone, y + hs - 0.42, 0.34, r + 0.26);
      y += hs; }
    // the drum and the dome: heavy concrete slabs stacked inside the shell; the copper dome with its open slit is decor on them
    var dr = r*0.88, dh = P.dh || 2.4, m = [], DH = dr*1.15, yd = y + 1.6;
    for(k = 0; k < 3; k++){ var f = [0.98, 0.84, 0.54][k]; m.push(mem("a1mdC", 0, y + dh*(k + 0.5), 0, 1.42*dr*f, dh, 1.42*dr*f, ns + 2, null, null, k ? C.cop : C.wall)); }
    oct(m[0], C.wall, y, 1.6, dr + 0.2); oct(m[0], C.gold, y + 1.5, 0.25, dr + 0.35);
    for(k = 0; k < 8; k++){ var a = k*Math.PI/4; kq(m[0], "box", C.dark, Math.sin(a)*(dr + 0.22), y + 0.8, Math.cos(a)*(dr + 0.22), 1.3, 0.9, 0.1, a); }
    kd(m[1], "dome", C.cop, 0, yd + DH/2, 0, 2*dr + 0.5, DH, 2*dr + 0.5);
    for(k = 0; k < 8; k++){ var b = k*Math.PI/4 + Math.PI/8, sb = Math.sin(b), cb = Math.cos(b), R0 = dr + 0.28, e0 = [1, 0.866, 0.5, 0.05], e1 = [0, 0.5, 0.866, 1]; for(var j = 0; j < 3; j++) H.bar(m[1], C.copD, sb*R0*e0[j], yd + DH*e1[j], cb*R0*e0[j], sb*R0*e0[j + 1], yd + DH*e1[j + 1], cb*R0*e0[j + 1], 0.2); }
    // the open slit and the telescope, looking at the camera (x+ z+)
    kq(m[2], "box", C.dark, dr*0.48, yd + DH*0.72, dr*0.48, 1.3, DH*0.62, 0.7, Math.PI/4, -0.72, 0); kq(m[2], "icyl", C.gold, dr*0.72, yd + DH*0.98, dr*0.72, 0.8, 3.6, 0.8, Math.PI/4, 0.95, 0);
    kd(m[2], "box", C.gold, 0, yd + DH + 0.6, 0, 0.24, 1.6, 0.24); kd(m[2], "sph", C.gold, 0, yd + DH + 1.5, 0, 0.75, 0.75, 0.75);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*r + 2, d:2*r + 2 }; };
  V5_PARTS.g7uObsWing72 = function(P){
    var n0 = blocks.length, hx = P.hx || 3.2, hz = P.hz || 3.2, fh = P.fh || 5.6, ns = P.ns || 3, y = 0, f, sts = [], MT = api.mat("concrete");
    var base = addBlock(0, -0.25, 0, 2*hx + 0.4, 0.5, 2*hz + 0.4, "base", {anchor:true}); kd(base, "box", 0xD5C8AC, 0, 0.12, 0, 2*hx + 1.2, 0.24, 2*hz + 1.2);
    for(f = 0; f < ns; f++){ var st = H.boxSt({ y0:y, h:fh, hx:hx, hz:hz, nx:2, nz:2, pw:f ? P.pw || 1.0 : P.gw || P.pw || 1.0, fl:f, MT:MT, deck:"mdC", skin:f === 1 ? "glass" : "wall", mat:"concrete", wall:"cpan", dk:0.4, tp:C.post, td:C.stone, tw:C.wall }); sts.push(st);
      if(!f && P.gw) st.piers.forEach(function(p){ for(var k = 0; k < 4; k++) kd(p, "box", k % 2 ? C.stone : C.stoneD, p.spawn.x, 0.66 + k*(fh - 0.7)/4, p.spawn.z, P.gw + 0.16, (fh - 0.7)/4 - 0.12, P.gw + 0.16); });   // P.gw: thick ground corners in the podium's stone blocks
      var dk = st.decks[0]; kd(dk, "box", f === ns - 1 ? C.gold : C.stone, 0, y + fh - 0.2, 0, 2*hx + 0.5, 0.4, 2*hz + 0.5);
      st.walls.concat(st.panes).forEach(function(w){ var X = w.half[0] < w.half[2], sg = Math.sign(X ? w.spawn.x : w.spawn.z), L = 2*(X ? w.half[2] : w.half[0]), d = (X ? hx : hz) + 0.02;
        if(f === 1){ [-0.33, 0, 0.33].forEach(function(u){ kd(w, "box", C.trim, X ? sg*d : u*L, w.spawn.y, X ? u*L : sg*d, 0.1, 2*w.half[1], 0.1); }); return; }
        [-0.25, 0.25].forEach(function(u){ kd(w, "box", C.trim, X ? sg*d : u*L, y + fh*0.46, X ? u*L : sg*d, X ? 0.08 : L*0.34, fh*0.62, X ? L*0.34 : 0.08); kd(w, "box", f ? C.glass : C.dark, X ? sg*(d + 0.05) : u*L, y + fh*0.46, X ? u*L : sg*(d + 0.05), X ? 0.06 : L*0.26, fh*0.55, X ? L*0.26 : 0.06); }); });
      y += fh; }
    var m = mem("cpan", 0, y + 0.8, 0, 2*hx - 0.8, 1.6, 2*hz - 0.8, ns, null, null, C.wall); oct(m, C.wall, y, 1.0, Math.min(hx, hz) - 0.3); kd(m, "dome", C.cop, 0, y + 1.0 + Math.min(hx, hz)*0.45, 0, 2*Math.min(hx, hz) - 0.6, Math.min(hx, hz)*0.9, 2*Math.min(hx, hz) - 0.6); kd(m, "sph", C.gold, 0, y + 1.2 + Math.min(hx, hz)*0.9, 0, 0.6, 0.6, 0.6);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 }; };
})();
