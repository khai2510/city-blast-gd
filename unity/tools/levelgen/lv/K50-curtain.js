// U-301 L50 The Curtain: two kinds.
//   g7uCurtain50  a tall thin slab building, pleated like a stage curtain in bottle green and brass, the roof climbing in two steps towards one end.
//                 The street side stands on a row of slim columns with lit shop fronts between them; the court side stands on two thick granite legs
//                 strapped with brass. P = { ax:'x'|'z' (long axis), L, D, gh, sh, ns (full storeys groups), step:[h1, h2], hi:1|-1 (the high end along the
//                 axis), wi (thick pier), wo (slim column), no (slim columns), ui (where the thick legs stand along the axis), kIn (how much harder a
//                 thick pier is than a slim one, seen as its size and its bands), bg }     the court side is the minus side of the short axis
//   g7uLodge50    a square lodge: a granite ground storey on four very thick banded piers, light masonry storeys with arches over it, a copper dome. P = { hx, hz, gh, fh, up, pw, pu (upper piers), door:[faces], bg }
(function(){ if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined") return;
  // decor colours are the colours meant to be SEEN (the page draws them as linear light and the exporter writes what is drawn)
  var LN = {}, ln = function(c){ if(LN[c] != null) return LN[c]; var o = 0; [16, 8, 0].forEach(function(s){ var v = ((c >> s) & 255)/255; v = v <= 0.04045 ? v/12.92 : Math.pow((v + 0.055)/1.055, 2.4); o |= Math.round(v*255) << s; }); return (LN[c] = o); };
  var H = A1.h, api = M14.api, mem = H.mem, kd = function(h, g, c){ var a = [].slice.call(arguments); a[2] = ln(c); return l6KdAdd.apply(null, a); };
  var C = { green:0x2F7257, greenL:0x4A9474, greenD:0x1F4D3C, brass:0xD9A547, brassD:0x9C7430, glass:0x2B4741, warm:0xFFCB73, stone:0xCDAE94, stoneL:0xE6D2BD, stoneD:0x9A7D68, gran:0x6E625B, granD:0x4E4641, copper:0x5FA793, copperD:0x3F7F6E, dark:0x262B29, pave:0xA39A8C };
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor && !blocks[q].bgFix) blocks[q].bg = g; };
  var FN = { "z+":[0,1], "z-":[0,-1], "x+":[1,0], "x-":[-1,0] }, F4 = ["x+", "x-", "z+", "z-"];
  // a banded pier: granite courses, brass straps, rivets: the look of "this one needs a stack" in this level
  function banded(p, h, n){ var w = 2*p.half[0], x = p.spawn.x, z = p.spawn.z, y0 = p.spawn.y - p.half[1]; kd(p, "box", C.granD, x, y0 + 0.5, z, w + 0.4, 1.0, w + 0.4); kd(p, "box", C.gran, x, y0 + h/2, z, w + 0.12, h - 0.1, w + 0.12);
    for(var k = 0; k < n; k++){ var y = y0 + 1.0 + (k + 0.6)*(h - 1.4)/n; kd(p, "box", C.brass, x, y, z, w + 0.3, 0.46, w + 0.3); [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(q){ [-1, 1].forEach(function(s){ kd(p, "ibox", C.brassD, x + (q[0] ? q[0]*(w/2 + 0.17) : s*w*0.3), y, z + (q[0] ? s*w*0.3 : q[1]*(w/2 + 0.17)), 0.2, 0.2, 0.2); }); }); } }
  V5_PARTS.g7uCurtain50 = function(P){
    var n0 = blocks.length, X = P.ax === "x", L = P.L, D = P.D, hu = L/2, hv = D/2, gh = P.gh, dk = 1.0, ch = gh - dk, sh = P.sh, hi = P.hi || 1, wi = P.wi, wo = P.wo, no = P.no || 6, i, j, k, y = gh;
    // (u, v): u along the building, v across it; the court side is v = -hv
    var X3 = function(u, v){ return X ? u : v; }, Z3 = function(u, v){ return X ? v : u; };
    var mb = function(key, u, y0, v, su, sy, sv, fl, tint){ return mem(key, X3(u, v), y0, Z3(u, v), X ? su : sv, sy, X ? sv : su, fl, null, null, tint); };
    var bx = function(host, g, c, u, y0, v, su, sy, sv){ kd(host, g, c, X3(u, v), y0, Z3(u, v), X ? su : sv, sy, X ? sv : su); };
    var fc = function(u, v){ return X ? (v ? (v > 0 ? "z+" : "z-") : (u > 0 ? "x+" : "x-")) : (v ? (v > 0 ? "x+" : "x-") : (u > 0 ? "z+" : "z-")); };
    var base = addBlock(0, -0.25, 0, X ? L + 0.8 : D + 0.8, 0.5, X ? D + 0.8 : L + 0.8, "base", {anchor:true}); bx(base, "box", C.pave, 0, 0.06, 0, L + 0.8, 0.2, D + 0.8);
    // ground storey: the two thick court legs, the slim street columns; real wall panels only where they cannot hold the slab up (the other bays are decor)
    var uI = P.ui, uO = [], inn = [], out = [];
    uI.forEach(function(u){ var p = mb("concrete", u, ch/2, -hv + wi/2, wi, ch, wi, 0, C.gran); p.hpK = P.kIn || 1; inn.push(p); banded(p, ch, 3); });
    for(i = 0; i < no; i++){ uO.push(-hu + wo/2 + i*(L - wo)/(no - 1)); var q = mb("concrete", uO[i], ch/2, hv - wo/2, wo, ch, wo, 0, C.greenL); out.push(q); bx(q, "box", C.greenD, uO[i], 0.35, hv - wo/2, wo + 0.22, 0.7, wo + 0.22); bx(q, "box", C.brass, uO[i], ch - 0.45, hv - wo/2, wo + 0.26, 0.5, wo + 0.26); bx(q, "box", C.greenL, uO[i], ch/2, hv - wo/2, wo + 0.04, ch - 0.1, wo + 0.04); }
    var pan = function(u, v, su, sv, face){ var w = mb("cpan", u, (ch - 0.05)/2, v, su, ch - 0.05, sv, 0, C.greenD); w.a1face = face; return w; };
    var ui2 = uI.slice().sort(function(a, b){ return a - b; });
    for(i = 0; i <= ui2.length; i++){ var a0 = i ? ui2[i - 1] + wi/2 + 0.02 : -hu + 0.3, a1 = i < ui2.length ? ui2[i] - wi/2 - 0.02 : hu - 0.3, um = (a0 + a1)/2; if(a1 - a0 < 0.4) continue; var w1 = i && i < ui2.length ? pan(um, -hv + 0.15, a1 - a0, 0.26, fc(0, -1)) : inn[uI.indexOf(ui2[i ? i - 1 : 0])];   // court side: bronze doors; a real panel between the legs, dressing that hangs on a leg outside them (so nothing but the two legs carries this side)
      if(!(i && i < ui2.length)) bx(w1, "box", C.greenD, um, (ch - 0.05)/2, -hv + 0.15, a1 - a0, ch - 0.05, 0.26);
      bx(w1, "box", C.dark, um, ch*0.42, -hv + 0.0, a1 - a0, ch*0.84, 0.06); bx(w1, "box", C.brassD, um, ch*0.4, -hv - 0.04, (a1 - a0)*0.72, ch*0.72, 0.06); bx(w1, "ibox", C.brass, um, ch*0.4, -hv - 0.1, 0.1, ch*0.72, 0.06); bx(w1, "box", C.greenL, um, ch*0.92, -hv + 0.0, a1 - a0, ch*0.14, 0.08); }
    for(i = 0; i < no - 1; i++){ var b0 = uO[i] + wo/2 + 0.02, b1 = uO[i + 1] - wo/2 - 0.02, ub = (b0 + b1)/2, w2 = pan(ub, hv - 0.15, b1 - b0, 0.26, fc(0, 1));   // street side: tall lit shop fronts
      bx(w2, "box", C.warm, ub, ch*0.44, hv, b1 - b0, ch*0.8, 0.06); [0, 0.5, 1].forEach(function(t){ bx(w2, "ibox", C.greenD, b0 + 0.05 + t*(b1 - b0 - 0.1), ch*0.44, hv + 0.05, 0.1, ch*0.8, 0.06); }); [0.28, 0.6].forEach(function(t){ bx(w2, "ibox", C.greenD, ub, ch*t, hv + 0.05, b1 - b0, 0.1, 0.06); });
      bx(w2, "box", C.brass, ub, ch*0.875, hv + 0.42, b1 - b0 + 0.1, 0.2, 0.9); }
    [-1, 1].forEach(function(s){ var v0 = -hv + 0.02, v1 = hv - wo - 0.02, hf = (v1 - v0)/2;   // the two ends: a closed green wall, dressing as well: the court half hangs on the leg, the street half on the corner column
      [[inn[uI.indexOf(ui2[s < 0 ? 0 : ui2.length - 1])], v0 + hf/2], [out[s < 0 ? 0 : no - 1], v1 - hf/2]].forEach(function(q){ var w3 = q[0], vm = q[1]; bx(w3, "box", C.green, s*(hu - 0.1), ch/2, vm, 0.28, ch - 0.1, hf); [-0.3, 0.2].forEach(function(t){ bx(w3, "box", C.greenL, s*(hu + 0.06), ch/2, vm + t*hf, 0.14, ch - 0.1, 0.5); }); bx(w3, "box", C.brass, s*(hu + 0.05), ch - 0.35, vm, 0.16, 0.3, hf); }); });
    var d0 = mb("a1mdC", 0, ch + dk/2, 0, L - 0.06, dk, D - 0.06, 0, C.brassD); d0.hp = d0.hp0 = d0.hp*5;
    bx(d0, "box", C.brass, 0, gh - 0.55, 0, L + 0.5, 0.86, D + 0.5); bx(d0, "box", C.brassD, 0, gh - 0.06, 0, L + 0.8, 0.2, D + 0.8);
    // the shaft: 3 x 2 light cells a storey group, pleated all round; the last two groups only cover two thirds, then one third, at the high end
    var NU = 3, cu = L/NU, cv = D/2, rows = []; for(k = 0; k < P.ns; k++) rows.push([sh, 0]); (P.step || []).forEach(function(h, n){ rows.push([h, n + 1]); });
    var all = [], roofY = [gh, gh, gh];
    rows.forEach(function(r, kk){ var h = r[0], cs = {}, has = function(c){ return hi > 0 ? c >= r[1] : c < NU - r[1]; };
      for(i = 0; i < NU; i++) if(has(i)) for(j = 0; j < 2; j++){ var c = mb("g7uPtCore", (i - 1)*cu, y + h/2, (j - 0.5)*cv, cu - 0.02, h - 0.02, cv - 0.02, kk + 1, C.green); c.hp = c.hp0 = c.hp*8; cs[i + ":" + j] = c; all.push(c); }
      for(i = 0; i < NU; i++) if(has(i)){ roofY[i] = y + h; var u0 = (i - 1)*cu, lit = (i*2 + kk) % 3;
        [[0, -1], [1, 1]].forEach(function(f){ var hst = cs[i + ":" + f[0]], v = f[1]*hv;   // the two broad sides: folds 1.29 m apart, a lit slit in every other fold
          bx(hst, "box", C.greenD, u0, y + h/2, v + f[1]*0.02, cu, h, 0.06); for(j = 0; j < 4; j++){ var uf = u0 + (j - 1.5)*cu/4; bx(hst, "box", j % 2 ? C.greenL : C.green, uf - cu*0.045, y + h/2, v + f[1]*0.2, cu*0.14, h, 0.4); bx(hst, "box", (j + lit) % 3 === 0 ? C.warm : C.glass, uf + cu*0.085, y + h*0.5, v + f[1]*0.05, 0.34, h*0.86, 0.06); }
          bx(hst, "box", C.brass, u0, y + h - 0.11, v + f[1]*0.24, cu, 0.2, 0.5); });
        [-1, 1].forEach(function(s){ var o = i + s, open = o < 0 || o >= NU || !has(o); if(!open) return; for(j = 0; j < 2; j++){ var h2 = cs[i + ":" + j], ue = u0 + s*cu/2, vc = (j - 0.5)*cv;   // the narrow ends and the faces of the steps
            bx(h2, "box", C.greenD, ue + s*0.02, y + h/2, vc, 0.06, h, cv); [-0.3, 0.1].forEach(function(t, m){ bx(h2, "box", m ? C.greenL : C.green, ue + s*0.17, y + h/2, vc + t*cv, 0.34, h, cv*0.22); }); bx(h2, "box", (j + kk) % 2 ? C.warm : C.glass, ue + s*0.05, y + h/2, vc + cv*0.34, 0.06, h*0.84, 0.34); bx(h2, "box", C.brass, ue + s*0.2, y + h - 0.11, vc, 0.42, 0.2, cv); } }); }
      y += h; });
    // every step of the roof: a brass hem, a low copper roof with a lantern
    for(i = 0; i < NU; i++){ var yt = roofY[i], uu = (i - 1)*cu, hs = all.filter(function(b){ return Math.abs(b.spawn.y + b.half[1] - yt) < 0.1 && Math.abs((X ? b.spawn.x : b.spawn.z) - uu) < 0.1; }); hs.forEach(function(b){ var v = X ? b.spawn.z : b.spawn.x, s = v > 0 ? 1 : -1; bx(b, "box", C.brass, uu, yt + 0.35, s*(hv - 0.05), cu + 0.06, 0.7, 0.5); bx(b, "box", C.copperD, uu, yt + 0.12, v, cu, 0.24, cv); bx(b, "box", C.copper, uu, yt + 0.75, s*hv*0.36, cu - 0.5, 1.1, hv*0.66); bx(b, "box", C.copperD, uu, yt + 1.45, s*hv*0.2, cu - 1.3, 0.5, hv*0.36); }); }
    var ue1 = hi*cu, tp = all.filter(function(b){ return Math.abs(b.spawn.y + b.half[1] - y) < 0.1; }); tp.slice(0, 1).forEach(function(b){ bx(b, "cyl", C.brass, ue1, y + 2.5, 0, 1.5, 1.7, 1.5); bx(b, "dome", C.copper, ue1, y + 3.8, 0, 1.9, 1.0, 1.9); bx(b, "box", C.brass, ue1, y + 5.3, 0, 0.16, 2.2, 0.16); });
    bgSet(n0, P.bg); return X ? { w:L + 2, d:D + 2 } : { w:D + 2, d:L + 2 };
  };
  V5_PARTS.g7uLodge50 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, y = 0, f, sts = [], door = P.door || ["x-", "z-"], m0 = Math.min(hx, hz);
    var pf = function(b, fa, e, g, c, u, y0, w, h, t, off){ var n = FN[fa], X = !!n[0], d = e + (off || 0) + t/2; kd(b, g, c, X ? n[0]*d : u, y0, X ? u : n[1]*d, X ? t : w, h, X ? w : t); };
    var disc = function(b, fa, e, c, u, y0, dia, t, off){ var n = FN[fa], X = !!n[0], d = e + (off || 0) + t/2; if(X) kd(b, "cyl", c, n[0]*d, y0, u, dia, t, dia, 0, 0, Math.PI/2); else kd(b, "cyl", c, u, y0, n[1]*d, dia, t, dia, Math.PI/2, 0, 0); };
    var base = addBlock(0, -0.25, 0, 2*hx + 0.5, 0.5, 2*hz + 0.5, "base", {anchor:true}); kd(base, "box", C.pave, 0, 0.05, 0, 2*hx + 0.5, 0.16, 2*hz + 0.5);
    for(f = 0; f <= P.up; f++){ var h = f ? P.fh : P.gh, lo = !f;
      var s = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:2, nz:2, pw:lo ? P.pw : (P.pu || 0.95), mw:0.9, fl:f, MT:Object.assign({}, api.mat(lo ? "concrete" : "brick"), { deck:lo ? "mdC" : "mdB" }), mat:lo ? "concrete" : "brick", wall:lo ? "cpan" : "bkw", skin:"wall", dk:0.5, tp:lo ? C.gran : C.stone, td:C.stoneL, tw:lo ? C.stoneD : C.stone }); sts.push(s);
      s.piers.forEach(function(p){ if(lo) banded(p, h - 0.5, 3); else { var w = 2*p.half[0]; kd(p, "box", C.stoneL, p.spawn.x, p.spawn.y, p.spawn.z, w + 0.1, 2*p.half[1], w + 0.1); } });
      s.walls.forEach(function(q, n){ var fa = q.a1face, XX = fa[0] === "x", e = XX ? q.half[0] + Math.abs(q.spawn.x) : q.half[2] + Math.abs(q.spawn.z), Lw = 2*Math.max(q.half[0], q.half[2]);
        if(lo){ pf(q, fa, e, "box", C.stoneD, 0, h*0.45, Lw, h*0.88, 0.05, 0); if(door.indexOf(fa) >= 0 && Lw > 1.2) pf(q, fa, e, "box", C.brassD, 0, h*0.36, Lw*0.8, h*0.66, 0.08, 0.05); else pf(q, fa, e, "box", C.warm, 0, h*0.55, Math.min(0.5, Lw*0.5), h*0.45, 0.05, 0.05); return; }
        pf(q, fa, e, "box", C.stone, 0, y + h/2 - 0.2, Lw, h - 0.5, 0.05, 0); var nw = Math.max(1, Math.round(Lw/2.2)), ww = Math.min(1.3, Lw/nw - 0.5); for(var i = 0; i < nw; i++){ var u = (i - (nw - 1)/2)*Lw/nw, c1 = (n + i + f) % 3 ? C.glass : C.warm, hw = h*0.42; pf(q, fa, e, "box", C.stoneL, u, y + 0.9 + hw/2, ww + 0.4, hw, 0.06, 0.05); disc(q, fa, e, C.stoneL, u, y + 0.9 + hw, ww + 0.4, 0.06, 0.05); pf(q, fa, e, "box", c1, u, y + 0.9 + hw/2, ww, hw, 0.05, 0.11); disc(q, fa, e, c1, u, y + 0.9 + hw, ww, 0.05, 0.11); } });
      s.decks.forEach(function(d){ kd(d, "box", lo ? C.brass : C.stoneL, d.spawn.x, y + h - 0.2, d.spawn.z, 2*d.half[0] + 0.4, 0.42, 2*d.half[2] + 0.4); }); y += h; }
    var td = sts[P.up].decks[0]; kd(td, "box", C.stoneL, 0, y + 0.3, 0, 2*hx + 0.1, 0.6, 2*hz + 0.1); kd(td, "cyl", C.stone, 0, y + 1.0, 0, 2*m0 - 0.5, 1.0, 2*m0 - 0.5); kd(td, "cyl", C.brass, 0, y + 1.55, 0, 2*m0 - 0.2, 0.22, 2*m0 - 0.2);
    kd(td, "dome", C.copper, 0, y + 1.6 + m0*0.5, 0, 2*m0 - 0.5, m0*1.0, 2*m0 - 0.5); kd(td, "cyl", C.brass, 0, y + 1.75 + m0, 0, 0.9, 0.7, 0.9); kd(td, "sph", C.brass, 0, y + 2.3 + m0, 0, 0.7, 0.7, 0.7);
    bgSet(n0, P.bg); return { w:2*hx + 2, d:2*hz + 2 };
  };
})();
