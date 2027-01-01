/* U-301 L80 "Iron Parliament": three kinds, one palace on an E plan (long block behind, tower in the middle of the court, a wing at each end).
 * g7uParlTower80 : the iron-ribbed tower: four stone legs, a deck, a solid shaft between iron corner ribs, an open iron crown. P = { hx, hz, gh, pw, H, ns, bg }
 * g7uParlWing80  : a wing: two stone storeys carried by six steel legs (steel: two TNT each), a barrel roof of iron and glass. P = { hx, hz, gh, pw, hs, bg }
 * g7uParlBlock80 : a half of the long block: nb bays, two rows of stout stone piers, one heavy chamber a bay, an attic. P = { hx, hz, gh, pw, hs, nb, bg }
 * Members: concrete legs and piers, steel legs, a1mdC / mdC decks, g7uPtCore chambers, cpan walls. Everything else is decor riding a member. */
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K80: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem;
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = g; };
  var C = { st:0xE2D9C6, stL:0xF3EDDF, stD:0xB8AC94, ir:0x3F4A46, irL:0x66756E, gl:0x7FA9A6, dk:0x2C3230, lit:0xFFD88A, gold:0xD9A441, cop:0x5E8C7C };
  var FC = [[1, 0], [-1, 0], [0, 1], [0, -1]], CO = [[1, 1], [-1, 1], [-1, -1], [1, -1]];
  // decor on a face: X = the face looks along x, s = its side, e = its distance from the centre line; u along the face, v height of the centre
  var B = function(m, X, s, e, c, u, v, wd, hh, t, off, g){ kd(m, g || "box", c, X ? s*(e + (off || 0) + t/2) : u, v, X ? u : s*(e + (off || 0) + t/2), X ? t : wd, hh, X ? wd : t); };
  var disc = function(m, X, s, e, c, u, v, d, t, off){ kd(m, "cyl", c, X ? s*(e + off + t/2) : u, v, X ? u : s*(e + off + t/2), d, t, d, X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0); };
  var win = function(m, X, s, e, u, v0, w, h, c2){ B(m, X, s, e, C.stL, u, v0 + h/2, w + 0.46, h, 0.1, 0.04); disc(m, X, s, e, C.stL, u, v0 + h, w + 0.46, 0.1, 0.04); B(m, X, s, e, c2 || C.gl, u, v0 + h/2, w, h, 0.08, 0.1); disc(m, X, s, e, c2 || C.gl, u, v0 + h, w, 0.08, 0.1); B(m, X, s, e, C.ir, u, v0 + h/2 + w*0.2, 0.1, h + w*0.5, 0.05, 0.17); };
  V5_PARTS.g7uParlTower80 = function(P){
    var n0 = blocks.length, hx = P.hx || 3.6, hz = P.hz || 3.6, gh = P.gh || 9, pw = P.pw || 2.0, HH = P.H || 66, ns = P.ns || 6, k, y = gh, cr = 7.5, sh = (HH - gh - cr)/ns;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.0, 0.5, 2*hz + 1.0, "base", {anchor:true}); kd(base, "box", C.stD, 0, 0.1, 0, 2*hx + 1.6, 0.2, 2*hz + 1.6);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:2, nz:2, pw:pw, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:"open", dk:1.0, tp:C.st, td:C.stL });
    g.piers.forEach(function(p){ kd(p, "box", C.stD, p.spawn.x, 0.6, p.spawn.z, pw + 0.4, 1.2, pw + 0.4); kd(p, "box", C.ir, p.spawn.x, gh - 1.45, p.spawn.z, pw + 0.3, 0.7, pw + 0.3); kd(p, "box", C.ir, p.spawn.x, gh*0.45, p.spawn.z, pw + 0.2, 0.35, pw + 0.2); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.ir, 0, gh - 0.5, 0, 2*hx + 0.6, 1.0, 2*hz + 0.6); });
    for(k = 0; k < ns; k++){ CO.forEach(function(q){ var m = mem("g7uPtCore", q[0]*hx/2, y + sh/2, q[1]*hz/2, hx - 0.01, sh - 0.01, hz - 0.01, 1 + k, null, null, C.st); m.hp = m.hp0 = m.hp*8;
        kd(m, "box", C.ir, q[0]*(hx + 0.05), y + sh/2, q[1]*(hz + 0.05), 1.0, sh, 1.0); kd(m, "box", C.irL, q[0]*(hx + 0.3), y + 0.3, q[1]*(hz + 0.3), 1.0, 0.6, 1.0);
        [[q[0], 0], [0, q[1]]].forEach(function(n){ var X = !!n[0], s = X ? n[0] : n[1], e = X ? hx : hz, sd = X ? q[1] : q[0], hw = X ? hz : hx; B(m, X, s, e, C.st, sd*hw/2, y + sh/2, hw, sh, 0.08, 0); B(m, X, s, e, C.ir, sd*hw/2, y + 0.3, hw, 0.6, 0.24, 0.04); win(m, X, s, e + 0.02, sd*hw*0.36, y + sh*0.24, 1.3, sh*0.42, k % 3 === 2 ? C.lit : C.gl); }); });
      y += sh; }
    // the crown: a stone drum block, iron posts round it, a ring and eight curved ribs meeting under a gold ball (all decor but the drum)
    var d = mem("cpan", 0, y + 1.9, 0, 2*hx - 1.6, 3.8, 2*hz - 1.6, ns + 1, null, null, C.stL); kd(d, "box", C.stL, 0, y + 0.3, 0, 2*hx + 0.9, 0.6, 2*hz + 0.9); FC.forEach(function(q){ var X = !!q[0]; [-1, 0, 1].forEach(function(u){ win(d, X, X ? q[0] : q[1], hx - 0.8, u*1.75, y + 0.9, 0.9, 1.5, C.lit); }); });
    kd(d, "box", C.ir, 0, y + 3.95, 0, 2*hx - 0.8, 0.35, 2*hz - 0.8); CO.concat(FC).forEach(function(q){ var l = Math.hypot(q[0], q[1]), a = q[0]/l, b = q[1]/l, R = l > 1.1 ? (hx - 0.6)*1.35 : hx - 0.6; H.bar(d, C.ir, a*R, y + 4.0, b*R, a*R*0.86, y + 6.0, b*R*0.86, 0.34); H.bar(d, C.ir, a*R*0.86, y + 6.0, b*R*0.86, a*R*0.5, y + 7.5, b*R*0.5, 0.3); H.bar(d, C.ir, a*R*0.5, y + 7.5, b*R*0.5, 0, y + 8.3, 0, 0.26); });
    kd(d, "sph", C.gold, 0, y + 8.9, 0, 1.3, 1.3, 1.3); kd(d, "box", C.gold, 0, y + 10.3, 0, 0.16, 2.2, 0.16);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 }; };
  V5_PARTS.g7uParlWing80 = function(P){
    var n0 = blocks.length, hx = P.hx || 3.0, hz = P.hz || 4.2, gh = P.gh || 6.4, pw = P.pw || 0.8, hs = P.hs || 9.6, k, y = gh, dk = 0.8, nz = P.nz || 3;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.8, 0.5, 2*hz + 0.8, "base", {anchor:true}); kd(base, "box", C.stD, 0, 0.1, 0, 2*hx + 1.3, 0.2, 2*hz + 1.3);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:2, nz:nz, pw:pw, mw:pw, fl:0, MT:api.mat("steel"), deck:"mdC", mat:"steel", skin:"open", dk:dk, tp:C.ir, td:C.ir });
    g.piers.forEach(function(p){ var x = p.spawn.x, z = p.spawn.z; kd(p, "box", C.stD, x, 0.3, z, 1.3, 0.6, 1.3); kd(p, "box", C.irL, x + pw/2 + 0.06, (gh - dk)/2, z, 0.14, gh - dk, pw + 0.3); kd(p, "box", C.irL, x - pw/2 - 0.06, (gh - dk)/2, z, 0.14, gh - dk, pw + 0.3); kd(p, "box", C.ir, x, gh - dk - 0.35, z, 1.4, 0.7, 1.4); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.ir, 0, gh - dk/2, 0, 2*hx + 0.5, dk, 2*hz + 0.5); });
    // two storeys of separate stone walls and piers: a tower landing on the roof goes through them
    for(k = 0; k < 2; k++){ var sh = hs/2, ht = sh - 0.55, st = H.boxSt({ y0:y, h:sh, hx:hx, hz:hz, nx:2, nz:nz, pw:1.1, mw:0.9, fl:1 + k, MT:api.mat("concrete"), deck:"mdC", mat:"concrete", wall:"cpan", skin:"wall", split:[2, 2], dk:0.55, th:0.5, tp:C.st, td:C.stL });
      st.decks.forEach(function(d){ kd(d, "box", C.stL, d.spawn.x + Math.sign(d.spawn.x)*0.1, y + sh - 0.27, d.spawn.z + Math.sign(d.spawn.z)*0.1, 2*d.half[0] + 0.2, 0.54, 2*d.half[2] + 0.2); });
      st.piers.forEach(function(p){ var cz = Math.abs(p.spawn.z) > 1; kd(p, "box", C.stD, p.spawn.x + Math.sign(p.spawn.x)*0.06, y + ht/2, p.spawn.z + (cz ? Math.sign(p.spawn.z)*0.06 : 0), 2*p.half[0] + 0.06, ht, 2*p.half[2] + 0.06); });
      st.walls.forEach(function(w){ var X = w.half[0] < w.half[2], s = Math.sign(X ? w.spawn.x : w.spawn.z), e = X ? hx : hz, L = 2*(X ? w.half[2] : w.half[0]), c = X ? w.spawn.z : w.spawn.x; B(w, X, s, e, C.st, c, y + ht/2, L, ht, 0.08, 0); (L > 3.2 ? [-0.24, 0.24] : [0]).forEach(function(u){ win(w, X, s, e + 0.02, c + u*L, y + sh*0.18, 1.2, sh*0.4, k ? C.lit : C.gl); }); });
      y += sh; }
    var r = mem("cpan", 0, y + 0.8, 0, 2*hx - 1.2, 1.6, 2*hz - 1.0, 3, null, null, C.stL); kd(r, "box", C.stL, 0, y + 0.2, 0, 2*hx + 0.6, 0.4, 2*hz + 0.6); kd(r, "cyl", C.gl, 0, y + 0.4, 0, 2*hx, 2*hz - 0.1, 2*hx*0.95, Math.PI/2, 0, 0); for(k = 0; k < 6; k++) kd(r, "cyl", C.ir, 0, y + 0.4, -hz + 0.15 + k*(2*hz - 0.3)/5, 2*hx + 0.16, 0.22, 2*hx*0.95 + 0.16, Math.PI/2, 0, 0); kd(r, "box", C.ir, 0, y + 0.4 + hx*0.97, 0, 0.3, 0.3, 2*hz);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 1, d:2*hz + 1 }; };
  V5_PARTS.g7uParlBlock80 = function(P){
    var n0 = blocks.length, hx = P.hx || 13, hz = P.hz || 2.6, gh = P.gh || 5.8, pw = P.pw || 1.4, hs = P.hs || 7.0, nb = P.nb || 5, dk = 0.7, k, bw = 2*hx/nb;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6, "base", {anchor:true}); kd(base, "box", C.stD, 0, 0.1, 0, 2*hx + 1.1, 0.2, 2*hz + 1.1);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:nb + 1, nz:2, pw:pw, mw:pw, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:"open", split:[nb, 1], dk:dk, tp:C.st, td:C.stL });
    g.piers.forEach(function(p){ kd(p, "box", C.stD, p.spawn.x, 0.5, p.spawn.z, pw + 0.4, 1.0, pw + 0.4); [1.75, 2.75, 3.75].forEach(function(v, i){ kd(p, "box", i % 2 ? C.stD : C.stL, p.spawn.x, v, p.spawn.z, pw + 0.24, 0.82, pw + 0.24); }); kd(p, "box", C.stL, p.spawn.x, gh - dk - 0.3, p.spawn.z, pw + 0.35, 0.6, pw + 0.35); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*3; kd(d, "box", C.stL, d.spawn.x, gh - dk/2, 0, 2*d.half[0] + 0.02, dk, 2*hz + 0.5); kd(d, "box", C.dk, d.spawn.x, (gh - dk)/2, 0, bw - 0.3, gh - dk - 0.2, 0.5); });
    for(k = 0; k < nb; k++){ var x = -hx + bw*(k + 0.5), m = mem("g7uPtCore", x, gh + hs/2, 0, bw - 0.02, hs - 0.01, 2*hz - 0.02, 1, null, null, C.st); m.hp = m.hp0 = m.hp*6;
      [-1, 1].forEach(function(s){ B(m, false, s, hz, C.st, x, gh + hs/2, bw, hs, 0.08, 0); B(m, false, s, hz, C.stL, x, gh + 0.2, bw, 0.4, 0.3, 0.04); B(m, false, s, hz, C.ir, x - bw/2 + 0.02, gh + hs/2, 0.5, hs, 0.26, 0.04); (bw > 6 ? [-0.3, 0, 0.3] : [-0.24, 0.24]).forEach(function(u){ win(m, false, s, hz + 0.02, x + u*bw, gh + 1.2, 1.25, 3.2, C.gl); }); });
      if(k === 0 || k === nb - 1){ var s2 = k ? 1 : -1; B(m, true, s2, hx, C.st, 0, gh + hs/2, 2*hz, hs, 0.08, 0); [-1.1, 1.1].forEach(function(u){ win(m, true, s2, hx + 0.02, u, gh + 1.2, 1.1, 3.2, C.gl); }); }
      var a = mem("cpan", x, gh + hs + 0.9, 0, bw - 0.02, 1.8, 2*hz - 1.0, 2, null, null, C.stL); kd(a, "box", C.stL, x, gh + hs + 0.15, 0, bw, 0.3, 2*hz + 0.7); kd(a, "prism", C.cop, x, gh + hs + 2.4, 0, bw, 1.3, 2*hz - 0.4); kd(a, "box", C.ir, x, gh + hs + 3.05, 0, bw, 0.2, 0.3); }
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 1, d:2*hz + 1 }; };
})();
