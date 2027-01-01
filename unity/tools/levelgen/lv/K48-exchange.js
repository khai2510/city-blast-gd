// U-301 L48 Steel Exchange: two kinds.
//   g7uTower48     a smoked-glass office tower braced with steel chevrons. Ground storey: two steel corner legs on x- (an X of thin rods between them), two fat cast
//                  piers on x+, a dark glass lobby set back. P = { hx, hz, gh, hs, ns, sw (steel leg), pw (pier), pz, pal, bg0 }
//   g7uExchange48  the old exchange: a low stone hall under a glazed barrel vault. Its street front (z+) is ONE solid stone wall with a portal and a clock; its back (z-)
//                  stands on P.n fat piers with yellow dock stripes: the soft side is the one you do not see first. P = { hx, hz, gh, hs, ns, n, pw, ft, wallTnt, pal, vault, bg0 }
// b.j48 on a member scales the strength of its joints with the other members of its building (the hall's floor only rests on the front wall, it is not built into it).
(function(){ if(typeof startLevel !== "function") return; var s0 = startLevel;
  startLevel = function(){ var r = s0.apply(this, arguments); links.forEach(function(l){ var a = l.a, b = l.b; if(!l.cap || !a || !b) return; var k = (a.j48 || 1)*(b.j48 || 1); if(k === 1 || a.anchor || b.anchor) return; l.cap.t *= k; l.cap.s *= k; l.cap.m *= k; }); return r; }; })();
(function(){ if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined") return;
  // decor colours are the colours meant to be SEEN (the page draws them as linear light and the exporter writes what is drawn)
  var LN = {}, ln = function(c){ if(LN[c] != null) return LN[c]; var o = 0; [16, 8, 0].forEach(function(s){ var v = ((c >> s) & 255)/255; v = v <= 0.04045 ? v/12.92 : Math.pow((v + 0.055)/1.055, 2.4); o |= Math.round(v*255) << s; }); return (LN[c] = o); };
  var H = A1.h, api = M14.api, mem = H.mem, kd = function(h, g, c){ var a = [].slice.call(arguments); a[2] = ln(c); return l6KdAdd.apply(null, a); }, bar = function(h, c){ var a = [].slice.call(arguments); a[1] = ln(c); return H.bar.apply(null, a); };
  var FN = { "z+":[0,1], "z-":[0,-1], "x+":[1,0], "x-":[-1,0] }, F4 = ["x+", "x-", "z+", "z-"];
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor && !blocks[q].bgFix) blocks[q].bg = g; };
  // a decor box on face f at distance e from the part's axis: u along the face, y height, w x h, t thick, off = how far out its back is
  function pf(b, f, e, g, c, u, y, w, h, t, off){ var n = FN[f], X = !!n[0], d = e + (off || 0) + t/2; kd(b, g, c, X ? n[0]*d : u, y, X ? u : n[1]*d, X ? t : w, h, X ? w : t); }
  function disc(b, f, e, c, u, y, dia, t, off){ var n = FN[f], X = !!n[0], d = e + (off || 0) + t/2; if(X) kd(b, "cyl", c, n[0]*d, y, u, dia, t, dia, 0, 0, Math.PI/2); else kd(b, "cyl", c, u, y, n[1]*d, dia, t, dia, Math.PI/2, 0, 0); }
  // a flat bar drawn on a face between (u0, y0) and (u1, y1)
  function pb(b, f, e, c, u0, y0, u1, y1, w, off){ var n = FN[f], X = !!n[0], d = e + off; if(X) bar(b, c, n[0]*d, y0, u0, n[0]*d, y1, u1, w); else bar(b, c, u0, y0, n[1]*d, u1, y1, n[1]*d, w); }
  V5_PARTS.g7uTower48 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, gh = P.gh, ns = P.ns, K = P.pal, sx = 2*hx, sz = 2*hz, cx = sx/2, cz = sz/2, sh = (P.hs - gh)/ns, dk = 1.0, ch = gh - dk, sw = P.sw, pw = P.pw, MT = api.mat("concrete"), i, j, k;
    var base = addBlock(0, -0.25, 0, sx + 1.4, 0.5, sz + 1.4, "base", {anchor:true}); kd(base, "box", K.concD, 0, 0.1, 0, sx + 1.2, 0.2, sz + 1.2);
    [-1, 1].forEach(function(s){ var x = -hx + sw/2, z = s*(hz - sw/2), st = mem("steel", x, ch/2, z, sw, ch - 0.04, sw, 0); st.hpK = P.stK || 1;   // a riveted box column: flanges, rivet bands, a wide shoe and head, half of the thin X
      kd(st, "box", K.steel, x, ch/2, z, sw + 0.1, ch, sw + 0.1); kd(st, "box", K.steelD, x, 0.35, z, sw + 0.7, 0.7, sw + 0.7); kd(st, "box", K.steelD, x, ch - 0.35, z, sw + 0.7, 0.7, sw + 0.7);
      [-1, 1].forEach(function(a){ [-1, 1].forEach(function(b){ kd(st, "box", K.steelL, x + a*(sw/2 + 0.02), ch/2, z + b*(sw/2 + 0.02), 0.26, ch - 1.4, 0.26); }); });
      for(var q = 0; q < 4; q++) kd(st, "box", K.steelL, x, 1.5 + q*(ch - 3.0)/3, z, sw + 0.2, 0.22, sw + 0.2);
      bar(st, K.steelL, x, 0.7, z - s*0.8, x, ch - 0.7, -z + s*0.8, 0.24); });
    [-P.pz, P.pz].forEach(function(pz){ var x = hx - pw/2, pr = mem(MT.pier, x, ch/2, pz, pw, ch, pw, 0);
      kd(pr, "box", K.concT, x, ch - 0.45, pz, pw + 0.6, 0.9, pw + 0.6); kd(pr, "box", K.concD, x, 0.35, pz, pw + 0.4, 0.7, pw + 0.4); for(var bl = 0; bl < 4; bl++) kd(pr, "box", K.concD, x, 1.5 + bl*1.25, pz, pw + 0.08, 0.14, pw + 0.08); });
    var d = mem("a1mdC", 0, ch + dk/2, 0, sx - 0.06, dk, sz - 0.06, 0); d.tint = K.concT; d.hp = d.hp0 = d.hp*4;
    kd(d, "box", K.lite, 0, gh - 0.5, 0, sx + 0.4, 1.0, sz + 0.4); kd(d, "box", K.beam, 0, gh - 0.05, 0, sx + 0.6, 0.18, sz + 0.6);
    kd(d, "box", K.lobby, -0.3, (gh - 1.2)/2 + 0.1, 0, sx - 5.2, gh - 1.3, sz - 3.6); [-1, 0, 1].forEach(function(q){ kd(d, "box", K.glassL, -0.3 + q*1.5, (gh - 1.2)/2 + 0.1, 0, 0.14, gh - 1.4, sz - 3.5); kd(d, "box", K.glassL, -0.3, (gh - 1.2)/2 + 0.1, q*2.1, sx - 5.1, gh - 1.4, 0.14); });
    kd(d, "box", K.beam, -0.3, gh - 1.35, 0, sx - 5.0, 0.2, sz - 3.4);
    var y = gh, secs = [];
    for(k = 0; k < ns; k++){ var cs = [];
      for(i = 0; i < 2; i++) for(j = 0; j < 2; j++){ var q2 = mem("g7uPtCore", (i - 0.5)*cx, y + sh/2, (j - 0.5)*cz, cx - 0.02, sh - 0.02, cz - 0.02, 1 + k); q2.hp = q2.hp0 = q2.hp*8; cs.push(q2); }
      F4.forEach(function(f){ var X = f[0] === "x", e = X ? hx : hz, L = X ? sz : sx, n = FN[f], at = function(u){ return H.near(cs, X ? n[0]*hx : u, X ? u : n[1]*hz); }, c, fl, nf = Math.max(1, Math.round(sh/3.6));
        for(c = 0; c < 4; c++){ var u = -L/2 + (c + 0.5)*L/4; pf(at(u), f, e, "box", c % 2 ? K.glass : K.glassL, u, y + sh/2, L/4 - 0.06, sh - 0.06, 0.06, 0); }
        for(fl = 0; fl < nf; fl++) pf(at(0), f, e, "box", K.beam, 0, y + fl*sh/nf + 0.2, L + 0.2, 0.36, 0.22, 0);
        if(f !== "x+"){ pb(at(0), f, e, K.steel, -L/2 + 0.4, y + 0.4, 0, y + sh - 0.2, 0.45, 0.35); pb(at(0), f, e, K.steel, L/2 - 0.4, y + 0.4, 0, y + sh - 0.2, 0.45, 0.35); pf(at(0), f, e, "box", K.steelD, 0, y + sh - 0.6, 1.0, 1.0, 0.3, 0.15); }
        else for(c = 1; c < 8; c++) pf(at(-L/2 + c*L/8), f, e, "box", K.body, -L/2 + c*L/8, y + sh/2, 0.24, sh, 0.5, 0);
        [-1, 1].forEach(function(s2){ pf(at(s2*L/2), f, e, "box", K.steel, s2*(L/2 - 0.15), y + sh/2, 0.5, sh, 0.4, 0); }); });
      secs.push(cs); y += sh; }
    var rf = secs[ns - 1], top = H.near(rf, 0, 0), mh = H.near(rf, -hx, 0);
    kd(top, "box", K.lite, 0, y + 0.15, 0, sx + 0.8, 0.3, sz + 0.8); F4.forEach(function(f){ var X = f[0] === "x"; pf(top, f, X ? hx : hz, "box", K.steelL, 0, y + 1.1, (X ? sz : sx) + 0.4, 0.14, 0.14, 0.1); });
    kd(top, "box", K.steelD, 0.5, y + 1.5, 0, 5.0, 2.6, 6.0); kd(top, "box", K.beam, 0.5, y + 2.9, 0, 5.3, 0.25, 6.3);
    kd(mh, "box", K.steel, -hx + 1.2, y + 4.0, 0, 0.5, 8.0, 0.5); kd(mh, "lit", 0xFF6B5B, -hx + 1.2, y + 8.2, 0, 0.5, 0.5, 0.5); bar(mh, K.steelL, -hx + 1.2, y + 0.3, -2.5, -hx + 1.2, y + 7.0, 0, 0.18); bar(mh, K.steelL, -hx + 1.2, y + 0.3, 2.5, -hx + 1.2, y + 7.0, 0, 0.18);
    bgSet(n0, P.bg0); return { w:sx + 2, d:sz + 2 };
  };
  V5_PARTS.g7uExchange48 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, gh = P.gh, ns = P.ns, n = P.n, pw = P.pw, ft = P.ft, K = P.pal, V = P.vault, sx = 2*hx, sz = 2*hz, sh = (P.hs - gh)/ns, dk = 1.0, ch = gh - dk, MT = api.mat("concrete"), i, j, k;
    var base = addBlock(0, -0.25, 0, sx + 1.4, 0.5, sz + 1.4, "base", {anchor:true}); kd(base, "box", K.stoneD, 0, 0.1, 0, sx + 1.2, 0.2, sz + 1.2);
    // the back: fat dock piers, yellow stripes, a dark hall behind them
    for(i = 0; i < n; i++){ var x = -hx + pw/2 + i*(sx - pw)/(n - 1), z = -hz + pw/2, pr = mem(MT.pier, x, ch/2, z, pw, ch, pw, 0);
      kd(pr, "box", K.pier, x, ch/2, z, pw + 0.06, ch, pw + 0.06); kd(pr, "box", K.stoneD, x, 0.3, z, pw + 0.4, 0.6, pw + 0.4); kd(pr, "box", K.stoneL, x, ch - 0.4, z, pw + 0.5, 0.8, pw + 0.5);
      kd(pr, "box", K.dock, x, 1.25, z, pw + 0.16, 0.42, pw + 0.16); kd(pr, "box", K.dark, x, 1.7, z, pw + 0.14, 0.3, pw + 0.14); kd(pr, "box", K.dock, x, 2.1, z, pw + 0.16, 0.42, pw + 0.16); }
    // the street front: ONE solid stone wall (as thick as it looks), a bronze portal, four blind arches, steps
    var wl = mem(MT.pier, 0, ch/2, hz - ft/2, sx - 0.04, ch - 0.04, ft, 0), per = api.perTnt(wl); wl.hp = wl.hp0 = Math.max(1, per*(P.wallTnt - 0.4)); wl.j48 = P.rest;
    for(k = 0; k < 5; k++) kd(wl, "box", k % 2 ? K.stone : K.stoneL, 0, 0.5 + (k + 0.5)*(ch - 0.5)/5, hz - ft/2, sx + 0.1, (ch - 0.5)/5 - 0.1, ft + 0.16); kd(wl, "box", K.stoneD, 0, 0.35, hz - ft/2, sx + 0.3, 0.7, ft + 0.5); kd(wl, "box", K.stoneD, 0, ch/2, hz - ft/2, sx - 0.1, ch - 0.2, ft + 0.02);
    [-0.78, -0.42, 0.42, 0.78].forEach(function(q){ var u = q*hx; pf(wl, "z+", hz, "box", K.stoneL, u, 2.35, 2.3, 3.3, 0.14, 0.08); disc(wl, "z+", hz, K.stoneL, u, 4.0, 2.3, 0.14, 0.08); pf(wl, "z+", hz, "box", K.dark, u, 2.3, 1.7, 3.1, 0.1, 0.16); disc(wl, "z+", hz, K.dark, u, 3.85, 1.7, 0.1, 0.16); });
    pf(wl, "z+", hz, "box", K.stoneL, 0, 2.6, 3.6, 5.2, 0.5, 0); pf(wl, "z+", hz, "box", K.bronze, 0, 2.15, 2.4, 4.1, 0.16, 0.5); [-1, 1].forEach(function(s){ pf(wl, "z+", hz, "ibox", K.gold, s*0.18, 2.2, 0.12, 1.2, 0.12, 0.66); }); pf(wl, "z+", hz, "box", K.gold, 0, 4.75, 2.9, 0.4, 0.16, 0.5);
    [0, 1, 2].forEach(function(q){ pf(base, "z+", hz, "box", K.stoneL, 0, 0.12 + q*0.14, 5.2 - q*0.8, 0.24 + q*0.02, 1.5 - q*0.45, 0.1); });
    var d = mem("a1mdC", 0, ch + dk/2, 0, sx - 0.06, dk, sz - 0.06, 0); d.tint = K.stoneL; d.hp = d.hp0 = d.hp*4;
    kd(d, "box", K.stoneL, 0, gh - 0.5, 0, sx + 0.5, 1.0, sz + 0.5); kd(d, "box", K.stoneD, 0, gh - 1.0, 0, sx + 0.3, 0.16, sz + 0.3); kd(d, "box", K.dark, 0, (ch - 0.2)/2 + 0.1, 0.3, sx - 2.6, ch - 0.3, sz - ft - pw - 1.0);
    [-1, 1].forEach(function(s){ for(var q = 0; q < 3; q++) kd(d, "ibox", K.steel, s*(hx - 1.28), (ch - 0.2)/2, 0.3 - 1.2 + q*1.2, 0.1, ch - 0.4, 0.16); });
    var y = gh, rf = [];
    for(k = 0; k < ns; k++){ var cs = [], cx = sx/3, cz = sz/2;
      for(i = 0; i < 3; i++) for(j = 0; j < 2; j++){ var q2 = mem("g7uPtCore", (i - 1)*cx, y + sh/2, (j - 0.5)*cz, cx - 0.02, sh - 0.02, cz - 0.02, 1 + k); q2.hp = q2.hp0 = q2.hp*8; cs.push(q2); }
      F4.forEach(function(f){ var X = f[0] === "x", e = X ? hx : hz, L = X ? sz : sx, nb = Math.round(L/2.3), w = L/nb, v = FN[f], at = function(u){ return H.near(cs, X ? v[0]*hx : u, X ? u : v[1]*hz); }, c, u;
        for(c = 0; c < nb; c++){ u = -L/2 + (c + 0.5)*w; pf(at(u), f, e, "box", K.glass, u, y + sh*0.47, w - 0.7, sh - 1.0, 0.06, 0); pf(at(u), f, e, "ibox", K.gold, u, y + sh*0.62, w - 0.7, 0.14, 0.08, 0.06); pf(at(u), f, e, "ibox", K.stoneL, u, y + sh*0.47, 0.14, sh - 1.0, 0.08, 0.06); if((c*3 + k) % 5 === 1) pf(at(u), f, e, "box", K.warm, u - (w - 0.7)/4, y + sh*0.33, (w - 0.7)/2 - 0.2, sh*0.36, 0.05, 0.07); }
        for(c = 0; c <= nb; c++){ u = -L/2 + c*w; u = Math.max(-L/2 + 0.35, Math.min(L/2 - 0.35, u)); pf(at(u), f, e, "box", K.stone, u, y + sh/2, 0.7, sh, 0.3, 0); }
        pf(at(0), f, e, "box", K.stoneL, 0, y + sh - 0.25, L + 0.5, 0.5, 0.42, 0); pf(at(0), f, e, "box", K.stone, 0, y + 0.2, L + 0.3, 0.4, 0.34, 0); });
      rf = cs; y += sh; }
    // the glazed barrel vault on steel ribs, a clock in each end
    var at2 = function(x, z){ return H.near(rf, x, z); }, D = sz - 1.0, nr = 7, W = sx - 0.6, w2 = W/nr, tube = function(x, c, dia, t){ kd(at2(x, 0), "cyl", c, x, y, 0, dia, t, dia, 0, 0, Math.PI/2); };
    for(i = 0; i < nr; i++) tube(-W/2 + (i + 0.5)*w2, i % 2 ? V.glassL : V.glass, D, w2 - 0.02);
    for(i = 0; i <= nr; i++) tube(-W/2 + i*w2, V.steel, D + 0.5, 0.36);
    [-1, 1].forEach(function(s){ tube(s*(hx - 0.2), V.steelD, D + 0.1, 0.3); kd(at2(s*hx, 0), "box", V.gold, s*(hx - 0.02), y + 0.15, 0, 0.3, 0.3, D + 0.9); disc(at2(s*hx, 0), s > 0 ? "x+" : "x-", hx - 0.1, V.gold, 0, y + D*0.24, 2.5, 0.16, 0); disc(at2(s*hx, 0), s > 0 ? "x+" : "x-", hx - 0.1, 0xF4EEDC, 0, y + D*0.24, 2.1, 0.12, 0.12);
      pf(at2(s*hx, 0), s > 0 ? "x+" : "x-", hx - 0.1, "ibox", V.steelD, 0, y + D*0.24 + 0.4, 0.12, 0.8, 0.06, 0.24); pf(at2(s*hx, 0), s > 0 ? "x+" : "x-", hx - 0.1, "ibox", V.steelD, 0.28, y + D*0.24, 0.6, 0.12, 0.06, 0.24); });
    kd(at2(0, 0), "box", V.steel, 0, y + D/2 + 0.25, 0, W, 0.5, 0.7);
    bgSet(n0, P.bg0); return { w:sx + 2, d:sz + 2 };
  };
})();
