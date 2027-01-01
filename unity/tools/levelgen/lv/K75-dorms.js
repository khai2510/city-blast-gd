/* U-301 L75 "Student Yards": one kind.
 * g7uDorm75 : a student hall: brick corner piers, two glazed room fronts with coloured balconies, two brick sides with small windows, a roof garden or
 *             solar roof round a brick stair head. P = { hx, hz, fh, ns, glass:['x+','z+'] (glazed faces, from the first floor up), door (face), col (accent),
 *             wash (wall paint), roof:'garden'|'solar'|'court', gw (ground pier, 0.9 when not given), bg }
 * Members: bk piers, bkw walls, mglass fronts (first floor and up only: no glass beside the ground piers), mdB decks. The rest is decor riding a member. */
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K75: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem;
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = g; };
  var C = { st:0xEFE6D2, stD:0xCFC3A8, fr:0xFBF7EC, dk:0x3B3F45, gl:0x8CC4CE, green:0x6FA65A, greenD:0x4F8548, sol:0x2F3C4C, wood:0xB9824E, lit:0xFFE3A1 };
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  V5_PARTS.g7uDorm75 = function(P){
    var n0 = blocks.length, hx = P.hx || 2.0, hz = P.hz || 2.0, fh = P.fh || 4.7, ns = P.ns || 4, pw = P.pw || 0.9, gw = P.gw || pw, col = P.col || 0xE2803A, GF = P.glass || ["x+", "z+"], y = 0, f, top;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.4, 0.5, 2*hz + 0.4, "base", {anchor:true}); kd(base, "box", C.stD, 0, 0.1, 0, 2*hx + 0.9, 0.2, 2*hz + 0.9);
    // the yard lawn and a bench in front of the door: flat decor on the base
    if(P.lawn) kd(base, "box", C.green, P.lawn[0], 0.05, P.lawn[1], P.lawn[2], 0.1, P.lawn[3]);
    var on = function(w, c, u, v, wd, hh, t, off, g){ var n = FN[w.a1face], X = !!n[0], s = X ? n[0] : n[1], e = (X ? hx : hz) + (off || 0) + t/2; kd(w, g || "box", c, X ? s*e : u, v, X ? u : s*e, X ? t : wd, hh, X ? wd : t); };
    for(f = 0; f < ns; f++){ var sk = { def:"wall" }; if(f) GF.forEach(function(q){ sk[q] = "glass"; });
      var st = H.boxSt({ y0:y, h:fh, hx:hx, hz:hz, nx:2, nz:2, pw:f ? pw : gw, fl:f, MT:api.mat("brick"), deck:"mdB", skin:sk, mat:"brick", wall:"bkw", dk:0.36, th:0.3 }), d = st.decks[0]; top = st;
      kd(d, "box", f === ns - 1 ? C.fr : C.st, 0, y + fh - 0.18, 0, 2*hx + 0.24, 0.36, 2*hz + 0.24);
      st.piers.forEach(function(p){ if(f) return; kd(p, "box", C.st, p.spawn.x, 0.45, p.spawn.z, gw + 0.16, 0.9, gw + 0.16); if(gw > 1){ kd(p, "box", C.st, p.spawn.x, fh - 0.66, p.spawn.z, gw + 0.16, 0.5, gw + 0.16); for(var r = 0; r < 3; r++) kd(p, "box", r % 2 ? C.st : C.stD, p.spawn.x, 0.9 + (r + 0.5)*(fh - 1.81)/3, p.spawn.z, gw + 0.08, (fh - 1.81)/3 - 0.1, gw + 0.08); } });
      st.walls.forEach(function(w){ var X = w.half[0] < w.half[2], L = 2*(X ? w.half[2] : w.half[0]);
        if(P.wash) on(w, P.wash, 0, y + (fh - 0.36)/2, L, fh - 0.4, 0.05, 0);
        if(!f){ if(w.a1face === (P.door || "z+")){ var dw = Math.min(1.9, L - 0.06); on(w, C.fr, 0, 1.6, dw, 3.0, 0.1, 0.05); on(w, col, 0, 1.45, dw - 0.5, 2.7, 0.08, 0.13); on(w, C.lit, 0, 2.5, dw - 0.8, 0.4, 0.05, 0.2); on(w, col, 0, 3.35, dw + 0.4, 0.18, 0.9, 0.05); } else { on(w, C.fr, 0, 2.2, L*0.8, 1.7, 0.1, 0.05); on(w, C.dk, 0, 2.2, L*0.7, 1.4, 0.08, 0.1); on(w, C.fr, 0, 2.2, 0.1, 1.4, 0.06, 0.16); } return; }
        [-0.26, 0.26].forEach(function(u){ on(w, C.fr, u*L, y + fh*0.46, L*0.36, fh*0.44, 0.1, 0.05); on(w, C.gl, u*L, y + fh*0.46, L*0.27, fh*0.36, 0.08, 0.1); on(w, f % 2 ? col : C.wood, u*L, y + fh*0.2, L*0.36, 0.14, 0.28, 0.05); }); });
      st.panes.forEach(function(w){ var X = w.half[0] < w.half[2], L = 2*(X ? w.half[2] : w.half[0]); [-0.5, 0, 0.5].forEach(function(u){ on(w, C.fr, u*(L - 0.1), y + (fh - 0.36)/2, 0.1, fh - 0.42, 0.1, 0.0); }); on(w, C.fr, 0, y + fh*0.62, L, 0.1, 0.1, 0.0);
        on(w, C.fr, 0, y + 0.1, L + 0.5, 0.16, 0.8, 0.02); on(w, f % 2 ? col : C.wood, 0, y + 0.66, L + 0.5, 0.9, 0.08, 0.74); on(w, C.lit, (f % 2 ? 1 : -1)*L*0.25, y + fh*0.34, L*0.34, fh*0.34, 0.04, 0.01); });
      y += fh; }
    var d2 = top.decks[0], r = mem("bkw", P.hd ? P.hd[0] : -hx*0.35, y + 0.95, P.hd ? P.hd[1] : -hz*0.35, 1.9, 1.9, 1.9, ns, null, null, null); kd(r, "box", C.fr, r.spawn.x, y + 1.98, r.spawn.z, 2.2, 0.2, 2.2); kd(r, "box", col, r.spawn.x + 0.96, y + 0.8, r.spawn.z, 0.08, 1.4, 0.9);
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(q){ var X = !!q[0]; kd(d2, "box", C.fr, q[0]*(hx + 0.02), y + 0.3, q[1]*(hz + 0.02), X ? 0.2 : 2*hx + 0.24, 0.6, X ? 2*hz + 0.24 : 0.2); });
    if(P.roof === "solar") [-0.9, 0.3].forEach(function(u){ kd(d2, "box", C.sol, hx*0.35, y + 0.55, u, 1.9, 0.1, 0.9, 0.42, 0, 0); kd(d2, "box", C.fr, hx*0.35, y + 0.35, u, 1.5, 0.5, 0.1); });
    else if(P.roof === "court"){ kd(d2, "box", 0xC7573E, hx*0.1, y + 0.06, hz*0.1, 2*hx - 0.7, 0.12, 2*hz - 0.7); kd(d2, "box", C.fr, hx*0.1, y + 0.13, hz*0.1, 0.1, 0.04, 2*hz - 0.9); }
    else { kd(d2, "box", C.green, 0, y + 0.1, 0, 2*hx - 0.5, 0.2, 2*hz - 0.5); [[0.5, 0.5, 0.9], [0.55, -0.45, 0.7], [-0.5, 0.6, 0.75]].forEach(function(q){ kd(d2, "ibush", C.greenD, q[0]*hx, y + 0.2 + q[2]/2, q[1]*hz, q[2]*1.2, q[2]*1.1, q[2]*1.2); }); }
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 1, d:2*hz + 1 }; };
})();
