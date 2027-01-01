/* U-301 L74 "Double Wall": a new concrete tower grown out of the shell of an old brick hall (the kept-facade building type).
 * g7uShell74  : the old brick hall: only its four outer walls are left, two storeys, arched windows, a cornice. No bond to the tower (own bg).
 *               P = { r (outer half width), fh, ns, nb (bays a side), th, f0 (first floor tag), bg }
 * g7uStrong74 : the tower inside: four thick concrete legs, a transfer deck, a solid shaft with slit windows, a stepped bronze crown.
 *               P = { hx, hz, gh, pw, H, ns, dk, bg, shell:{...g7uShell74} }
 * g7uGate74   : a brick gatehouse on four thick stone-clad feet (P.gw), ns storeys, hip roof. P = { hx, hz, fh, ns, pw, gw, wash, bg },
 *               P.open = the ground storey is four stone arches between the feet, no walls: whatever lands on the roof takes the house with it.
 * Members: bk piers, bkw walls, concrete legs, g7uPtCore shaft blocks, mdB / mdC decks. Everything else is decor riding a member. */
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K74: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem;
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = g; };
  var C = { st:0xE9DDC3, stD:0xCDBE9F, br:0xB2573A, brD:0x8E4430, dk:0x3A302B, con:0xE6E3DB, conD:0xBDB8AC, slit:0x33505E, brz:0x8C5A34, brzL:0xC98B4E, gl:0x8FC0C8, lit:0xFFD88C, slate:0x59606B };
  var FC = [[1, 0], [-1, 0], [0, 1], [0, -1]];
  V5_PARTS.g7uShell74 = function(P){
    var n0 = blocks.length, r = P.r || 6.6, fh = P.fh || 5.6, ns = P.ns || 2, nb = P.nb || 3, th = P.th || 0.55, cp = P.cp || 1.1, mp = P.mp || 0.9, f0 = P.f0 || 0, f, k;
    FC.forEach(function(q){ var X = !!q[0]; addBlock(q[0]*(r - cp/2), -0.25, q[1]*(r - cp/2), X ? cp + 0.5 : 2*r + 0.5, 0.5, X ? 2*r - 2*cp - 0.3 : cp + 0.5, "base", {anchor:true}); });
    for(f = 0; f < ns; f++){ var y = f*fh, yc = y + fh/2, pr = [];
      [[1, 1], [-1, 1], [-1, -1], [1, -1]].forEach(function(s){ var p = mem("bk", s[0]*(r - cp/2), yc, s[1]*(r - cp/2), cp, fh - 0.01, cp, f + f0, null, null, null); pr.push(p);
        for(k = 0; k < Math.floor((fh - 0.3)/0.78); k++) kd(p, "box", k % 2 ? C.st : C.stD, p.spawn.x, y + 0.42 + k*0.78, p.spawn.z, cp + (k % 2 ? 0.12 : 0.2), 0.5, cp + (k % 2 ? 0.12 : 0.2)); });
      FC.forEach(function(q){ var X = !!q[0], d = r - cp/2, run = 2*r - 2*cp, bay = run/nb, s = X ? q[0] : q[1];
        for(k = 1; k < nb; k++){ var u = -run/2 + k*bay, m = mem("bk", X ? s*d : u, yc, X ? u : s*d, X ? cp*0.8 : mp, fh - 0.01, X ? mp : cp*0.8, f + f0, null, null, null); pr.push(m);
          kd(m, "box", C.br, X ? s*(r - 0.06) : u, yc, X ? u : s*(r - 0.06), X ? 0.22 : mp + 0.1, fh - 0.2, X ? mp + 0.1 : 0.22); kd(m, "box", C.st, X ? s*(r - 0.02) : u, y + 0.5, X ? u : s*(r - 0.02), X ? 0.3 : mp + 0.3, 1.0, X ? mp + 0.3 : 0.3); }
        for(k = 0; k < nb; k++){ var a = -run/2 + k*bay + (k ? mp/2 : 0), b = -run/2 + (k + 1)*bay - (k < nb - 1 ? mp/2 : 0), c = (a + b)/2, L = b - a - 0.02, w = mem("bkw", X ? s*d : c, yc, X ? c : s*d, X ? th : L, fh - 0.01, X ? L : th, f + f0, null, null, null);
          var on = function(g, col, v, wd, hh, t, off){ var D = d + th/2 + (off || 0) + t/2; if(g === "disc") kd(w, "cyl", col, X ? s*D : c, v, X ? c : s*D, X ? hh : wd, t, X ? wd : hh, X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0); else kd(w, g, col, X ? s*D : c, v, X ? c : s*D, X ? t : wd, hh, X ? wd : t); };
          var ww = Math.min(L*0.62, fh*0.44), wh = f ? fh*0.4 : fh*0.53, v0 = y + (f ? fh*0.19 : 0.35); on("box", C.st, v0 + wh/2, ww + 0.5, wh + 0.2, 0.12, 0); on("disc", C.st, v0 + wh, ww + 0.5, ww + 0.5, 0.12, 0); on("box", f ? C.gl : C.dk, v0 + wh/2, ww, wh, 0.1, 0.06); on("disc", f ? C.gl : C.dk, v0 + wh, ww, ww, 0.1, 0.06);
          on("box", f ? C.st : C.brz, v0 + wh/2 + 0.3, 0.12, wh + 1.0, 0.06, 0.15); on("box", f ? C.st : C.brz, v0 + wh*0.62, ww, 0.12, 0.06, 0.15); } });
      FC.forEach(function(q){ var X = !!q[0], host = H.near(pr, q[0]*(r - cp/2) + (X ? 0 : r - cp/2), q[1]*(r - cp/2) + (X ? r - cp/2 : 0)); });
      pr.forEach(function(p){ var cx = Math.abs(p.spawn.x) > r - cp, cz = Math.abs(p.spawn.z) > r - cp; if(cx && cz) kd(p, "box", C.st, p.spawn.x, y + fh - 0.18, p.spawn.z, cp + 0.4, 0.36, cp + 0.4); });
      // the string course / cornice: stone lengths over the walls, each rides its own wall
      for(k = n0; k < blocks.length; k++){ var bw = blocks[k]; if(bw.key !== "bkw" || Math.abs(bw.spawn.y - yc) > 0.1) continue; var XX = bw.half[0] < bw.half[2], sg = Math.sign(XX ? bw.spawn.x : bw.spawn.z), e = r - cp/2; kd(bw, "box", C.st, XX ? sg*(e + 0.1) : bw.spawn.x, y + fh - 0.18, XX ? bw.spawn.z : sg*(e + 0.1), XX ? cp*0.9 : 2*bw.half[0] + mp + 0.1, 0.36, XX ? 2*bw.half[2] + mp + 0.1 : cp*0.9); if(f === ns - 1) kd(bw, "box", C.br, XX ? sg*e : bw.spawn.x, y + fh + 0.35, XX ? bw.spawn.z : sg*e, XX ? 0.5 : 2*bw.half[0] + mp + 0.1, 0.7, XX ? 2*bw.half[2] + mp + 0.1 : 0.5); } }
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*r + 1, d:2*r + 1 }; };
  V5_PARTS.g7uStrong74 = function(P){
    if(P.shell) V5_PARTS.g7uShell74(Object.assign({ f0:1 }, P.shell));   // the kept brick shell belongs to the same building: floor tags from 1, so the base rule sees only the legs
    var n0 = blocks.length, hx = P.hx || 3.6, hz = P.hz || 3.6, gh = P.gh || 7, pw = P.pw || 1.8, HH = P.H || 62, ns = P.ns || 6, dk = P.dk || 1.0, y, k, sh;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6, "base", {anchor:true}); kd(base, "box", C.conD, 0, 0.1, 0, 2*hx + 0.8, 0.2, 2*hz + 0.8);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:2, nz:2, pw:pw, mw:pw, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:"open", dk:dk, tp:C.con, td:C.conD });
    g.piers.forEach(function(p){ kd(p, "box", C.conD, p.spawn.x, 0.35, p.spawn.z, pw + 0.3, 0.7, pw + 0.3); kd(p, "box", C.conD, p.spawn.x, gh - dk - 0.35, p.spawn.z, pw + 0.4, 0.7, pw + 0.4); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.brz, 0, gh - dk/2, 0, 2*hx + 0.5, dk, 2*hz + 0.5); });
    y = gh; sh = (HH - gh - 5.0)/ns;
    for(k = 0; k < ns; k++){ var cs = [];
      [[-1, -1], [-1, 1], [1, -1], [1, 1]].forEach(function(q){ var m = mem("g7uPtCore", q[0]*hx/2, y + sh/2, q[1]*hz/2, hx - 0.01, sh - 0.01, hz - 0.01, 1 + k, null, null, C.con); m.hp = m.hp0 = m.hp*8; cs.push(m);
        // the faces: a plain concrete skin, a corner pilaster, three slit windows a bay
        [[q[0], 0], [0, q[1]]].forEach(function(n){ var X = !!n[0], e = (X ? hx : hz), s = X ? n[0] : n[1], u0 = (X ? q[1]*hz : q[0]*hx), sd = X ? q[1] : q[0]; var B = function(c, u, v, wd, hh, t, off){ kd(m, "box", c, X ? s*(e + off) : u, v, X ? u : s*(e + off), X ? t : wd, hh, X ? wd : t); };
          B(C.con, 0 + sd*Math.abs(u0), y + sh/2, 2*Math.abs(u0), sh, 0.1, 0.05); B(C.conD, u0 + sd*(Math.abs(u0) - 0.45), y + sh/2, 0.9, sh, 0.5, 0.1); [0.42, 1.28, 2.14].forEach(function(o){ B(C.slit, sd*o, y + sh*0.52, 0.46, sh - 1.9, 0.12, 0.08); }); B(k % 2 ? C.conD : C.brzL, sd*(Math.abs(u0) - 0.45), y + 0.28, 2*Math.abs(u0) - 0.9, 0.5, 0.24, 0.1); }); });
      y += sh; }
    // the crown: two stepped slabs and a round strong-room door on the two front faces
    var c1 = mem("a1mdC", 0, y + 1.6, 0, 2*hx - 0.8, 3.2, 2*hz - 0.8, ns + 1, null, null, C.brz), c2 = mem("cpan", 0, y + 4.1, 0, 2*hx - 3.0, 1.8, 2*hz - 3.0, ns + 2, null, null, C.con);
    kd(c1, "box", C.brz, 0, y + 0.3, 0, 2*hx + 0.9, 0.6, 2*hz + 0.9); kd(c1, "box", C.brzL, 0, y + 3.1, 0, 2*hx - 0.4, 0.4, 2*hz - 0.4);
    [[1, 0], [0, 1]].forEach(function(n){ var X = !!n[0], e = hx - 0.4; [[C.con, 2.9, 0.3, 0.05], [C.brzL, 2.3, 0.3, 0.16], [C.brz, 0.9, 0.3, 0.3]].forEach(function(q){ kd(c1, "cyl", q[0], X ? e + q[3] : 0, y + 1.75, X ? 0 : e + q[3], q[1], q[2], q[1], X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0); }); });
    kd(c2, "box", C.brz, 0, y + 5.05, 0, 2*hx - 2.6, 0.3, 2*hz - 2.6); kd(c2, "cyl", C.conD, 0, y + 6.6, 0, 0.22, 3.0, 0.22); kd(c2, "sph", C.brzL, 0, y + 8.2, 0, 0.6, 0.6, 0.6);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 1, d:2*hz + 1 }; };
  V5_PARTS.g7uGate74 = function(P){
    var n0 = blocks.length, hx = P.hx || 3.2, hz = P.hz || 3.2, fh = P.fh || 4.9, ns = P.ns || 4, y = 0, f, top;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.4, 0.5, 2*hz + 0.4, "base", {anchor:true}); kd(base, "box", C.stD, 0, 0.1, 0, 2*hx + 0.8, 0.2, 2*hz + 0.8);
    for(f = 0; f < ns; f++){ var st = H.boxSt({ y0:y, h:fh, hx:hx, hz:hz, nx:2, nz:2, pw:f ? (P.pw || 1.0) : (P.gw || 1.6), fl:f, MT:api.mat("brick"), deck:"mdB", skin:!f && P.open ? "open" : "wall", mat:"brick", wall:"bkw", dk:0.4, th:0.35 }), d = st.decks[0]; top = st;
      kd(d, "box", C.st, 0, y + fh - 0.2, 0, 2*hx + 0.3, 0.4, 2*hz + 0.3);
      st.piers.forEach(function(p){ var gw = P.gw || 1.6; if(f === 0) for(var r = 0; r < 5; r++) kd(p, "box", r % 2 ? C.stD : C.st, p.spawn.x, 0.48 + r*0.9, p.spawn.z, gw + 0.24, 0.78, gw + 0.24); });   // the thick stone-clad foot
      // the arches: a stone head under the deck, haunches stepping down to the feet, a keystone
      if(!f && P.open) FC.forEach(function(q){ var X = !!q[0], s = X ? q[0] : q[1], e = (X ? hx : hz) - 0.45, hw = (X ? hz : hx) - (P.gw || 1.6), B = function(c, u, v, wd, hh, t){ kd(d, "box", c, X ? s*e : u, v, X ? u : s*e, X ? t : wd, hh, X ? wd : t); };
        B(C.br, 0, fh - 0.75, 2*hw, 0.7, 0.7); B(C.st, 0, fh - 1.18, 2*hw, 0.3, 0.9); [-1, 1].forEach(function(g){ B(C.st, g*(hw - 0.25), fh - 1.5, 0.5, 0.5, 0.9); B(C.st, g*(hw - 0.1), fh - 1.95, 0.22, 0.6, 0.9); }); B(C.stD, 0, fh - 1.1, 0.6, 0.7, 1.04); });
      st.walls.forEach(function(w){ var X = w.half[0] < w.half[2], sg = Math.sign(X ? w.spawn.x : w.spawn.z), L = 2*(X ? w.half[2] : w.half[0]), e = X ? hx : hz; if(P.wash && f) kd(w, "box", P.wash, X ? sg*(e + 0.01) : 0, y + fh/2 - 0.2, X ? 0 : sg*(e + 0.01), X ? 0.06 : L, fh - 0.45, X ? L : 0.06);
        var on = function(c, u, v, wd, hh, t, off){ kd(w, "box", c, X ? sg*(e + off) : u, v, X ? u : sg*(e + off), X ? t : wd, hh, X ? wd : t); };
        if(!f){ on(C.st, 0, 1.9, 2.6, 3.6, 0.1, 0.05); on(C.brD, 0, 1.75, 2.0, 3.3, 0.1, 0.1); on(C.lit, 0, 3.1, 1.6, 0.5, 0.06, 0.16); return; }
        [-0.25, 0.25].forEach(function(u){ on(C.st, u*L, y + fh*0.47, L*0.32, fh*0.56, 0.1, 0.06); on(C.slit, u*L, y + fh*0.47, L*0.23, fh*0.47, 0.08, 0.12); on(C.st, u*L, y + fh*0.5, L*0.23, 0.1, 0.06, 0.17); }); });
      y += fh; }
    for(f = 0; f < 3; f++){ var q = [0.78, 0.56, 0.33][f]; mem("bkw", 0, y + 0.5 + f*1.0, 0, 2*hx*q, 1.0, 2*hz*q, ns, null, null, C.slate); }
    var rm = H.near(blocks.slice(n0).filter(function(b){ return b.key === "bkw" && b.spawn.y > y; }), 0, 0); kd(rm, "cone", P.roof || C.slate, 0, y + 2.3, 0, 2.95*hx, 4.6, 2.95*hz, 0, Math.PI/4, 0); kd(rm, "sph", C.brzL, 0, y + 4.8, 0, 0.5, 0.5, 0.5);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 1, d:2*hz + 1 }; };
})();
