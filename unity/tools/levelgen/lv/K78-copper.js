/* U-301 L78 "Copper Quarter": one kind.
 * g7uCopper78 : coppersmiths' town houses standing wall to wall along x, three storeys on four corner piers each, brick or concrete, each under its own big copper roof.
 *               P = { hx, hz, list:[house, ...], bg }, house = { fh:[...], mat:'brick'|'concrete', rk:'dome'|'barrel'|'spire'|'bell', along:'x'|'z' (barrel axis), wash, cop, copD, door (face) }
 * Members: bk / concrete piers, bkw / cpan walls, mdB / mdC decks, a light roof block. Everything else is decor riding a member. */
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K78: A1 / M14 missing"); return; }
  var H = A1.h, kd0 = l6KdAdd, api = M14.api;
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = g; };
  var C = { st:0xEDE2CC, stD:0xCBBC9F, fr:0xFFF8EA, dk:0x3A3431, gl:0x86B9C0, lit:0xFFD98E, brz:0x6E452C };
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  // one house of the row, its centre at x = ox
  var house = function(P, ox){
    var kd = function(){ var a = [].slice.call(arguments); a[3] += ox; return kd0.apply(null, a); }, mem = function(){ var a = [].slice.call(arguments); a[1] += ox; return H.mem.apply(H, a); };
    var hx = P.hx || 2.0, hz = P.hz || 2.0, FH = P.fh || [5.4, 4.8, 4.6], pw = P.pw || 0.9, con = P.mat === "concrete", cop = P.cop || 0xC9763F, copD = P.copD || 0x9C5429, y = 0, f, top, hm = Math.min(hx, hz);
    var on = function(w, c, u, v, wd, hh, t, off, g){ var n = FN[w.a1face], X = !!n[0], s = X ? n[0] : n[1], e = (X ? hx : hz) + (off || 0) + t/2;
      if(g === "disc") kd(w, "cyl", c, X ? s*e : u, v, X ? u : s*e, X ? hh : wd, t, X ? wd : hh, X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0); else kd(w, "box", c, X ? s*e : u, v, X ? u : s*e, X ? t : wd, hh, X ? wd : t); };
    for(f = 0; f < FH.length; f++){ var fh = FH[f], last = f === FH.length - 1, st = H.boxSt({ y0:y, h:fh, cx:ox, cz:0, hx:hx, hz:hz, nx:2, nz:2, pw:pw, fl:f, MT:api.mat(con ? "concrete" : "brick"), deck:con ? "mdC" : "mdB", skin:"wall", mat:con ? "concrete" : "brick", wall:con ? "cpan" : "bkw", dk:0.36, th:0.3 }), d = st.decks[0]; top = st;
      kd(d, "box", last ? copD : C.st, 0, y + fh - 0.18, 0, 2*hx + (last ? 0.6 : 0.26), 0.36, 2*hz + (last ? 0.6 : 0.26));
      st.piers.forEach(function(p){ if(!f) kd0(p, "box", C.st, p.spawn.x, 0.5, p.spawn.z, pw + 0.16, 1.0, pw + 0.16); });
      st.walls.forEach(function(w){ var X = w.half[0] < w.half[2], L = 2*(X ? w.half[2] : w.half[0]), fr = w.a1face === (P.door || "z+");
        if(P.wash) on(w, P.wash, 0, y + (fh - 0.36)/2, L, fh - 0.4, 0.05, 0);
        if(!f){ on(w, C.st, 0, 1.75, fr ? 1.9 : 1.6, 3.5, 0.1, 0.05); on(w, C.st, 0, 3.5, fr ? 1.9 : 1.6, fr ? 1.9 : 1.6, 0.1, 0.05, "disc"); on(w, fr ? copD : C.dk, 0, 1.7, fr ? 1.4 : 1.15, 3.3, 0.08, 0.12); on(w, C.lit, 0, 3.4, fr ? 1.4 : 1.15, fr ? 1.4 : 1.15, 0.08, 0.1, "disc");
          if(fr){ on(w, cop, 0, 4.45, 2.1, 0.22, 0.8, 0.05); on(w, C.brz, 0.35, 1.7, 0.12, 0.5, 0.08, 0.2); } return; }
        [-0.25, 0.25].forEach(function(u){ on(w, C.fr, u*L, y + fh*0.45, L*0.32, fh*0.5, 0.1, 0.05); on(w, C.gl, u*L, y + fh*0.45, L*0.22, fh*0.42, 0.08, 0.11); on(w, C.fr, u*L, y + fh*0.5, L*0.22, 0.09, 0.06, 0.16); on(w, cop, u*L, y + fh*0.45 + fh*0.25 + 0.1, L*0.38, 0.16, 0.24, 0.05); }); });
      y += fh; }
    // the copper roof: one light block under the shell, the shell itself is decor on it
    var rk = P.rk || "dome", al = P.along === "z", r = mem(con ? "cpan" : "bkw", 0, y + 0.55, 0, 2*hx - 0.9, 1.1, 2*hz - 0.9, FH.length, null, null, cop), k;
    if(rk === "dome"){ kd(r, "cyl", C.st, 0, y + 0.5, 0, 2*hm - 0.1, 1.0, 2*hm - 0.1); kd(r, "cyl", copD, 0, y + 1.05, 0, 2*hm + 0.2, 0.2, 2*hm + 0.2); kd(r, "dome", cop, 0, y + 1.1 + hm*0.55, 0, 2*hm, hm*1.1, 2*hm); kd(r, "cyl", C.st, 0, y + 1.1 + hm*1.1 + 0.3, 0, 0.9, 0.9, 0.9); kd(r, "dome", copD, 0, y + 1.1 + hm*1.1 + 1.05, 0, 1.1, 0.7, 1.1); kd(r, "sph", 0xF0C050, 0, y + 1.1 + hm*1.1 + 1.6, 0, 0.35, 0.35, 0.35); }
    else if(rk === "barrel"){ var LX = al ? 2*hz + 0.3 : 2*hx + 0.3, W = al ? 2*hx + 0.1 : 2*hz + 0.1; kd(r, "cyl", cop, 0, y + 0.2, 0, W, LX, W*0.95, al ? Math.PI/2 : 0, 0, al ? 0 : Math.PI/2); for(k = 0; k < 4; k++){ var o = -LX/2 + 0.2 + k*(LX - 0.4)/3; kd(r, "cyl", copD, al ? 0 : o, y + 0.2, al ? o : 0, W + 0.14, 0.18, W*0.95 + 0.14, al ? Math.PI/2 : 0, 0, al ? 0 : Math.PI/2); } kd(r, "box", C.st, 0, y + 0.1, 0, 2*hx + 0.4, 0.3, 2*hz + 0.4); }
    else if(rk === "spire"){ kd(r, "box", C.st, 0, y + 0.3, 0, 2*hx - 0.2, 0.6, 2*hz - 0.2); kd(r, "cone", cop, 0, y + 3.0, 0, 2*hx*1.38, 5.0, 2*hz*1.38, 0, Math.PI/4, 0); kd(r, "sph", 0xF0C050, 0, y + 5.7, 0, 0.5, 0.5, 0.5);
      FNK.forEach(function(q){ kd(r, "box", C.st, q[0]*hx*0.72, y + 1.3, q[1]*hz*0.72, 1.1, 1.3, 1.1); kd(r, "box", C.gl, q[0]*(hx*0.72 + 0.53), y + 1.3, q[1]*(hz*0.72 + 0.53), q[0] ? 0.06 : 0.7, 0.9, q[0] ? 0.7 : 0.06); kd(r, "box", copD, q[0]*hx*0.74, y + 2.05, q[1]*hz*0.74, 1.4, 0.2, 1.4); }); }
    else { kd(r, "box", cop, 0, y + 0.5, 0, 2*hx + 0.1, 1.0, 2*hz + 0.1); kd(r, "box", cop, 0, y + 1.5, 0, 2*hx - 0.7, 1.1, 2*hz - 0.7); kd(r, "box", cop, 0, y + 2.45, 0, 2*hx - 1.7, 0.9, 2*hz - 1.7); kd(r, "box", copD, 0, y + 1.0, 0, 2*hx + 0.3, 0.16, 2*hz + 0.3); kd(r, "box", copD, 0, y + 2.02, 0, 2*hx - 0.5, 0.14, 2*hz - 0.5); kd(r, "cone", copD, 0, y + 3.5, 0, (2*hx - 1.5)*1.38, 1.3, (2*hz - 1.5)*1.38, 0, Math.PI/4, 0); kd(r, "sph", 0xF0C050, 0, y + 4.3, 0, 0.4, 0.4, 0.4); }
  };
  V5_PARTS.g7uCopper78 = function(P){
    var n0 = blocks.length, L = P.list || [P], hx = P.hx || 2.0, hz = P.hz || 2.0, stp = 2*hx + 0.02, W = L.length*stp - 0.02;   // 2 cm: close enough for party-wall bonds, so a block leans as one
    var base = addBlock(0, -0.25, 0, W + 0.4, 0.5, 2*hz + 0.4, "base", {anchor:true}); kd0(base, "box", C.stD, 0, 0.1, 0, W + 0.8, 0.2, 2*hz + 0.8);
    L.forEach(function(q, k){ house(Object.assign({}, P, q), (k - (L.length - 1)/2)*stp); });
    if(P.bg) bgSet(n0, P.bg);
    return { w:W + 1, d:2*hz + 1 }; };
  var FNK = [[1, 0], [0, 1], [-1, 0], [0, -1]];
})();
