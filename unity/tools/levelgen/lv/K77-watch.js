/* U-301 L77 "Chapel Watch": two kinds.
 * g7uWatch77 : a slender stone watch tower: four ground legs, a deck, a solid shaft with narrow lancets, an open belfry and a steep pyramid roof.
 *              P = { hx, hz, gh, pw, H, ns, roof, bg }
 * g7uLodge77 : the gate lodge: four stout legs, two storeys of separate stone piers, walls and split floors (a tower landing on it goes through), a stone
 *              gable roof. P = { hx, hz, gh, pw, hs, bg }
 * Members: concrete legs and piers, a1mdC / mdC decks, g7uPtCore shaft blocks, cpan walls. Everything else is decor riding a member. */
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K77: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem;
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = g; };
  var C = { st:0xE8D8B2, stL:0xF6ECD2, stD:0xC4AE82, dark:0x6E5C48, slit:0x3A3B42, lit:0xFFD987, rf:0x6A4A3A, rfD:0x4B342A, gold:0xE3B04A };
  var FC = [[1, 0], [-1, 0], [0, 1], [0, -1]], CO = [[1, 1], [-1, 1], [-1, -1], [1, -1]];
  // an arched opening drawn on a face: frame, dark box, half-round head. X = the face looks along x, s = its side, e = distance of the face from the centre
  var arch = function(m, X, s, e, u, v0, w, h, c1, c2){ var B = function(c, v, wd, hh, t, off){ kd(m, "box", c, X ? s*(e + off + t/2) : u, v, X ? u : s*(e + off + t/2), X ? t : wd, hh, X ? wd : t); }, D = function(c, v, d, t, off){ kd(m, "cyl", c, X ? s*(e + off + t/2) : u, v, X ? u : s*(e + off + t/2), X ? d : d, t, d, X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0); };
    B(c1, v0 + h/2, w + 0.5, h, 0.12, 0); D(c1, v0 + h, w + 0.5, 0.12, 0); B(c2, v0 + h/2, w, h, 0.1, 0.06); D(c2, v0 + h, w, 0.1, 0.06); };
  V5_PARTS.g7uWatch77 = function(P){
    var n0 = blocks.length, hx = P.hx || 3.3, hz = P.hz || 3.3, gh = P.gh || 8.5, pw = P.pw || 1.5, HH = P.H || 62, ns = P.ns || 6, dk = 1.0, k, y, rf = P.roof || C.rf;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.0, 0.5, 2*hz + 1.0, "base", {anchor:true}); kd(base, "box", C.stD, 0, 0.1, 0, 2*hx + 1.5, 0.2, 2*hz + 1.5);
    CO.forEach(function(q){ var x = q[0]*(hx - pw/2), z = q[1]*(hz - pw/2), ch = gh - dk, p = mem("concrete", x, ch/2, z, pw, ch, pw, 0, q[0] > 0 ? 1 : 0, q[1] > 0 ? 1 : 0, C.st); p.a1x = x; p.a1z = z;
      kd(p, "box", C.stD, x, 0.5, z, pw + 0.34, 1.0, pw + 0.34); kd(p, "box", C.stD, x, ch - 0.35, z, pw + 0.34, 0.7, pw + 0.34); });
    var d = mem("a1mdC", 0, gh - dk/2, 0, 2*hx - 0.02, dk, 2*hz - 0.02, 0, null, null, C.stL); d.hp = d.hp0 = d.hp*4; kd(d, "box", C.stL, 0, gh - dk/2, 0, 2*hx + 0.5, dk, 2*hz + 0.5);
    FC.forEach(function(q){ var X = !!q[0]; kd(d, "box", C.stL, q[0]*(hx - 0.25), gh - dk - 0.3, q[1]*(hz - 0.25), X ? 0.4 : 2*hx - 2*pw, 0.6, X ? 2*hz - 2*pw : 0.4); });
    y = gh; var bf = 7.0, sh = (HH - gh - bf)/ns;
    for(k = 0; k < ns; k++){ CO.forEach(function(q){ var m = mem("g7uPtCore", q[0]*hx/2, y + sh/2, q[1]*hz/2, hx - 0.01, sh - 0.01, hz - 0.01, 1 + k, null, null, C.st); m.hp = m.hp0 = m.hp*8;
        [[q[0], 0], [0, q[1]]].forEach(function(n){ var X = !!n[0], s = X ? n[0] : n[1], e = X ? hx : hz, sd = X ? q[1] : q[0], hw = X ? hz : hx, B = function(c, u, v, wd, hh, t, off){ kd(m, "box", c, X ? s*(e + off + t/2) : u, v, X ? u : s*(e + off + t/2), X ? t : wd, hh, X ? wd : t); };
          B(C.st, sd*hw/2, y + sh/2, hw, sh, 0.08, 0); for(var r = 0; r < 4; r++) B(r % 2 ? C.stL : C.stD, sd*(hw - (r % 2 ? 0.4 : 0.55)), y + sh*(r + 0.5)/4, r % 2 ? 0.8 : 1.1, sh/4 - 0.12, 0.16, 0.04);   // quoins
          B(C.stL, sd*hw/2, y + 0.16, hw, 0.32, 0.26, 0.04);
          if(k % 2) { B(C.stL, sd*hw*0.3, y + sh*0.5, 0.85, sh*0.62, 0.06, 0.08); B(C.slit, sd*hw*0.3, y + sh*0.5, 0.5, sh*0.54, 0.06, 0.12); } }); });
      if(!(k % 2)) { var hs = blocks.slice(-4); FC.forEach(function(q){ var X = !!q[0], s = X ? q[0] : q[1], m = H.near(hs, q[0]*hx/2 + (X ? 0 : 0.1), q[1]*hz/2 + (X ? 0.1 : 0)); arch(m, X, s, (X ? hx : hz) + 0.06, 0, y + sh*0.24, 1.1, sh*0.34, C.stL, C.slit); }); }
      y += sh; }
    // the belfry: one light block, four arches with a lit inside, corner pinnacles, the steep roof with two bands
    var b = mem("cpan", 0, y + 2.6, 0, 2*hx - 0.7, 5.2, 2*hz - 0.7, ns + 1, null, null, C.stL); kd(b, "box", C.stL, 0, y + 0.3, 0, 2*hx + 0.8, 0.6, 2*hz + 0.8); kd(b, "box", C.stL, 0, y + 5.1, 0, 2*hx + 0.5, 0.5, 2*hz + 0.5);
    FC.forEach(function(q){ var X = !!q[0], s = X ? q[0] : q[1]; [-1, 1].forEach(function(u){ arch(b, X, s, (X ? hx : hz) - 0.33, u*(X ? hz : hx)*0.42, y + 0.9, 1.5, 2.2, C.stD, C.lit); }); });
    var r0 = mem("cpan", 0, y + 6.0, 0, 2*hx - 2.0, 1.6, 2*hz - 2.0, ns + 2, null, null, rf); kd(r0, "cone", rf, 0, y + 9.4, 0, 2*(hx + 0.2)*1.38, 8.2, 2*(hz + 0.2)*1.38, 0, Math.PI/4, 0); kd(r0, "cone", C.rfD, 0, y + 6.0, 0, 2*(hx + 0.5)*1.38, 1.6, 2*(hz + 0.5)*1.38, 0, Math.PI/4, 0); kd(r0, "sph", C.gold, 0, y + 13.8, 0, 0.7, 0.7, 0.7);
    CO.forEach(function(q){ kd(b, "box", C.stL, q[0]*hx, y + 5.9, q[1]*hz, 0.8, 1.2, 0.8); kd(b, "cone", C.rfD, q[0]*hx, y + 7.2, q[1]*hz, 1.2, 1.5, 1.2, 0, Math.PI/4, 0); });
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 }; };
  V5_PARTS.g7uLodge77 = function(P){
    var n0 = blocks.length, hx = P.hx || 3.8, hz = P.hz || 3.4, gh = P.gh || 6.2, pw = P.pw || 1.8, hs = P.hs || 9.0, dk = 0.9, k, y = gh;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.8, 0.5, 2*hz + 0.8, "base", {anchor:true}); kd(base, "box", C.stD, 0, 0.1, 0, 2*hx + 1.3, 0.2, 2*hz + 1.3);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:2, nz:2, pw:pw, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:"open", dk:dk, tp:C.st, td:C.stL });
    g.piers.forEach(function(p){ for(k = 0; k < 4; k++) kd(p, "box", k % 2 ? C.stL : C.stD, p.spawn.x, 0.7 + k*(gh - dk - 0.2)/4, p.spawn.z, pw + 0.24, (gh - dk)/4 - 0.12, pw + 0.24); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.stL, 0, gh - dk/2, 0, 2*hx + 0.5, dk, 2*hz + 0.5); });
    // two storeys of thick stone walls: many separate stones, so a tower landing on the roof goes through them (a solid block would not break)
    for(k = 0; k < 2; k++){ var sh = hs/2, st = H.boxSt({ y0:y, h:sh, hx:hx, hz:hz, nx:2, nz:2, pw:1.2, fl:1 + k, MT:api.mat("concrete"), deck:"mdC", mat:"concrete", wall:"cpan", skin:"wall", split:[2, 2], dk:0.45, th:0.5, tp:C.st, td:C.stL }), ht = sh - 0.45;
      st.decks.forEach(function(d){ kd(d, "box", C.stL, d.spawn.x + Math.sign(d.spawn.x)*0.13, y + sh - 0.22, d.spawn.z + Math.sign(d.spawn.z)*0.13, 2*d.half[0] + 0.25, 0.46, 2*d.half[2] + 0.25); });
      st.piers.forEach(function(p){ kd(p, "box", C.stD, p.spawn.x + Math.sign(p.spawn.x)*0.06, y + ht/2, p.spawn.z + Math.sign(p.spawn.z)*0.06, 1.24, ht, 1.24); });
      st.walls.forEach(function(w){ var X = w.half[0] < w.half[2], s = Math.sign(X ? w.spawn.x : w.spawn.z), e = X ? hx : hz, L = 2*(X ? w.half[2] : w.half[0]); kd(w, "box", C.st, X ? s*(e + 0.02) : 0, y + ht/2, X ? 0 : s*(e + 0.02), X ? 0.08 : L, ht, X ? L : 0.08); [-1, 1].forEach(function(u){ arch(w, X, s, e + 0.06, u*L*0.25, y + sh*0.2, 1.1, sh*0.34, C.stL, k ? C.slit : C.lit); }); });
      y += sh; }
    var r0 = mem("cpan", 0, y + 0.45, 0, 2*hx - 2.4, 0.9, 2*hz - 2.4, 3, null, null, C.rf), r1 = r0;
    kd(r0, "box", C.stL, 0, y + 0.15, 0, 2*hx + 0.7, 0.3, 2*hz + 0.7); kd(r0, "cone", C.rf, 0, y + 2.3, 0, 2*(hx + 0.3)*1.4, 4.2, 2*(hz + 0.3)*1.4, 0, Math.PI/4, 0); kd(r1, "sph", C.gold, 0, y + 4.6, 0, 0.6, 0.6, 0.6);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 1, d:2*hz + 1 }; };
})();
