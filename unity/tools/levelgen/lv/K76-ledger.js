/* U-301 L76 "Leaning Ledger": an office that reads as a pile of account books, every book pushed a little further out than the one below.
 * g7uLedger76 : the wide slab: six concrete legs in two rows, a transfer deck, ns "books" (sections) shifted P.step m toward z+ one after the other.
 *               Covers and the spine (x+ end) are coloured cloth, the long faces are pages: cream bands and window ribbons.
 *               P = { hx, hz, gh, pw, H, ns, step, cols:[...], bg }
 * g7uLift76   : the steel lift tower behind it (the stem of the T plan): concrete feet, steel posts, open-web steel floors, braces. P = { hx, hz, gh, fh, ns, br (bridge length toward z+), bg }
 * g7uAnnex76  : a low concrete office with a glazed middle storey and a steel pergola. P = { hx, hz, fh, ns, gw (ground pier width, banded), acc, bg }
 * Members: concrete legs, g7uPtCore blocks, steel posts, sdeck / mdC decks, cpan / mglass walls. Everything else is decor riding a member. */
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K76: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem;
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = g; };
  var C = { page:0xF4ECD8, pageD:0xDCCFB2, con:0xD9D4C8, conD:0xA9A294, gl:0x3F5F66, glL:0x7FB0B5, gold:0xE0B04C, stl:0x4C565E, stlL:0x7B878F, lit:0xFFDF9A, dk:0x34302C };
  V5_PARTS.g7uLedger76 = function(P){
    var n0 = blocks.length, hx = P.hx || 6, hz = P.hz || 2.9, gh = P.gh || 9, pw = P.pw || 1.8, HH = P.H || 61, ns = P.ns || 6, st0 = P.step == null ? 0.4 : P.step, nx = P.nx || 3, k, i, j, q, last = null;
    var COL = P.cols || [0x6B3A30, 0x2F6353, 0xC28A35, 0x5C3B60, 0x46603A, 0x8C5B3B], sh = (HH - gh)/ns, cw = 2*hx/nx;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.0, 0.5, 2*hz + 1.0, "base", {anchor:true}); kd(base, "box", C.conD, 0, 0.1, 0, 2*hx + 1.4, 0.2, 2*hz + 1.4);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:nx, nz:2, pw:pw, mw:pw, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:"open", dk:1.0, tp:C.con, td:C.conD });
    g.piers.forEach(function(p){ kd(p, "box", C.conD, p.spawn.x, 0.35, p.spawn.z, pw + 0.3, 0.7, pw + 0.3); kd(p, "box", C.gold, p.spawn.x, gh - 1.25, p.spawn.z, pw + 0.24, 0.5, pw + 0.24); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.con, 0, gh - 0.5, 0, 2*hx + 0.5, 1.0, 2*hz + 0.5); kd(d, "box", C.gl, 0, (gh - 1)/2, 0, 2*hx - 2*pw - 1.0, gh - 1.1, 0.9); for(i = -2; i <= 2; i++) kd(d, "box", C.lit, i*(2*hx - 2*pw - 1.6)/5, (gh - 1)/2, 0, 0.5, gh - 1.6, 1.0); });
    for(k = 0; k < ns; k++){ var y = gh + k*sh, zc = k*st0, cs = [], col = COL[k % COL.length];
      for(i = 0; i < nx; i++) for(j = -1; j <= 1; j += 2){ var m = mem("g7uPtCore", -hx + cw*(i + 0.5), y + sh/2, zc + j*hz/2, cw - 0.01, sh - 0.01, hz - 0.01, 1 + k, null, null, C.page); m.hp = m.hp0 = m.hp*8; cs.push(m); }
      var near = function(x, z){ return H.near(cs, x, z); };
      for(i = 0; i < nx; i++) [-1, 1].forEach(function(s){ var x = -hx + cw*(i + 0.5), m2 = near(x, zc + s*hz/2), zf = zc + s*(hz + 0.03);
        kd(m2, "box", C.page, x, y + sh/2, zf, cw, sh - 0.9, 0.1);                                                       // the page edge
        for(q = 0; q < 3; q++){ var v = y + 1.35 + q*(sh - 1.9)/3; kd(m2, "box", C.gl, x, v + 0.55, zf + s*0.07, cw - 0.5, 1.15, 0.08); kd(m2, "box", C.glL, x - cw*0.2, v + 0.55, zf + s*0.1, cw*0.22, 1.0, 0.06); kd(m2, "box", C.pageD, x, v - 0.16, zf + s*0.12, cw, 0.14, 0.22); }
        [0.35, sh - 0.35].forEach(function(v2){ kd(m2, "box", col, x, y + v2, zc + s*(hz/2 + 0.22), cw + (i === 0 || i === nx - 1 ? 0.45 : 0), 0.68, hz + 0.45); }); });   // the two covers
      // the spine on the x+ end (rounded by two strips), gold bands and a blank label; page edge on the x- end
      [-1, 1].forEach(function(s){ var ms = near(hx, zc + s*hz/2), mf = near(-hx, zc + s*hz/2), z = zc + s*hz/2; kd(ms, "box", col, hx + 0.16, y + sh/2, z, 0.34, sh - 0.3, hz + 0.1); kd(ms, "box", col, hx + 0.38, y + sh/2, zc + s*hz*0.36, 0.22, sh - 0.6, hz*0.72);
        [0.17, 0.27, 0.74, 0.84].forEach(function(f){ kd(ms, "box", C.gold, hx + 0.5, y + sh*f, zc + s*hz*0.36, 0.1, 0.2, hz*0.72); }); kd(mf, "box", C.pageD, -hx - 0.03, y + sh/2, z, 0.1, sh - 0.9, hz); for(q = 0; q < 4; q++) kd(mf, "box", C.gl, -hx - 0.1, y + 1.5 + q*(sh - 2.4)/3.3, z, 0.08, 0.7, hz - 0.7); });
      kd(near(hx, zc + hz/2), "box", C.page, hx + 0.52, y + sh*0.51, zc, 0.1, sh*0.3, hz*0.9);
      last = cs; }
    // the roof: a plant box, a steel rail and the ribbon bookmark hanging down the long face
    var yt = gh + ns*sh, zt = (ns - 1)*st0, r = mem("cpan", -hx*0.3, yt + 1.0, zt, 5.0, 2.0, 3.0, ns + 1, null, null, C.con); kd(r, "box", C.stl, r.spawn.x, yt + 2.1, zt, 5.4, 0.25, 3.4);
    last.forEach(function(m){ var s = Math.sign(m.spawn.z - zt); kd(m, "box", C.stlL, m.spawn.x, yt + 0.9, zt + s*(hz - 0.2), cw, 0.12, 0.12); kd(m, "box", C.stlL, m.spawn.x, yt + 0.5, zt + s*(hz - 0.2), 0.12, 0.9, 0.12); });
    var hb = H.near(last, hx*0.35, zt + hz); kd(hb, "box", C.gold, hx*0.42, yt - sh*0.55, zt + hz + 0.42, 0.9, sh*1.05, 0.08);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 4 }; };
  V5_PARTS.g7uLift76 = function(P){
    var n0 = blocks.length, hx = P.hx || 1.9, hz = P.hz || 1.9, gh = P.gh || 7, fh = P.fh || 5.6, ns = P.ns || 7, y = gh, f, FC = [[1, 0], [-1, 0], [0, 1], [0, -1]], top;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.5, 0.5, 2*hz + 0.5, "base", {anchor:true}); kd(base, "box", C.conD, 0, 0.1, 0, 2*hx + 0.9, 0.2, 2*hz + 0.9);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:2, nz:2, pw:1.0, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:"open", dk:0.5, tp:C.con, td:C.conD });
    g.piers.forEach(function(p){ kd(p, "box", C.conD, p.spawn.x, 0.4, p.spawn.z, 1.2, 0.8, 1.2); });
    for(f = 0; f < ns; f++){ var st = H.boxSt({ y0:y, h:fh, hx:hx, hz:hz, nx:2, nz:2, pw:P.pw || 0.5, fl:f + 1, MT:api.mat("steel"), deck:"sdeck", mat:"steel", skin:"open", dk:0.34, tp:C.stl, td:C.stlL }), d = st.decks[0]; top = st;
      kd(d, "box", f % 2 ? C.stlL : C.gold, 0, y + fh - 0.17, 0, 2*hx + 0.3, 0.34, 2*hz + 0.3); kd(d, "box", C.glL, 0, y + fh/2 - 0.2, 0, 2*hx - 1.3, fh - 0.5, 2*hz - 1.3);
      st.piers.forEach(function(p){ var sx = Math.sign(p.spawn.x), sz = Math.sign(p.spawn.z), ht = fh - 0.34; if(sx*sz > 0){ H.bar(p, C.stlL, sx*(hx - 0.1), y + 0.1, sz*(hz - 0.4), sx*(hx - 0.1), y + ht, -sz*(hz - 0.4), 0.18); H.bar(p, C.stlL, sx*(hx - 0.4), y + 0.1, sz*(hz - 0.1), -sx*(hx - 0.4), y + ht, sz*(hz - 0.1), 0.18); } });
      if(P.br && f % 2){ kd(d, "box", C.glL, 0, y + fh - 1.7, hz + P.br/2, 1.7, 2.3, P.br); [-0.5, -2.9].forEach(function(v){ kd(d, "box", C.stl, 0, y + fh + v, hz + P.br/2, 2.0, 0.24, P.br); }); [-0.93, 0.93].forEach(function(u){ kd(d, "box", C.gold, u, y + fh - 1.7, hz + P.br/2, 0.12, 0.2, P.br); }); }   // the glazed bridge over to the office (hangs on the lift tower only)
      y += fh; }
    var r = mem("cpan", 0, y + 0.9, 0, 2*hx - 0.6, 1.8, 2*hz - 0.6, ns + 1, null, null, C.con); kd(r, "box", C.gold, 0, y + 1.9, 0, 2*hx + 0.3, 0.25, 2*hz + 0.3);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 1, d:2*hz + 1 }; };
  V5_PARTS.g7uAnnex76 = function(P){
    var n0 = blocks.length, hx = P.hx || 3.2, hz = P.hz || 3.2, fh = P.fh || 5.8, ns = P.ns || 3, acc = P.acc || 0x2F6353, y = 0, f, top;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.5, 0.5, 2*hz + 0.5, "base", {anchor:true}); kd(base, "box", C.conD, 0, 0.1, 0, 2*hx + 0.9, 0.2, 2*hz + 0.9);
    for(f = 0; f < ns; f++){ var st = H.boxSt({ y0:y, h:fh, hx:hx, hz:hz, nx:2, nz:2, pw:f ? 1.0 : P.gw || 1.0, fl:f, MT:api.mat("concrete"), deck:"mdC", skin:f === 1 ? "glass" : "wall", mat:"concrete", wall:"cpan", dk:0.45, tp:C.con, td:C.conD, th:0.3 }), d = st.decks[0]; top = st;
      if(!f && P.gw) st.piers.forEach(function(p){ [0.55, 2.0, 3.45, 4.75].forEach(function(v, r){ kd(p, "box", r % 2 ? C.conD : C.page, p.spawn.x, v, p.spawn.z, P.gw + 0.2, 1.2, P.gw + 0.2); }); });   // thick banded corner feet: this one needs a stack
      kd(d, "box", f === ns - 1 ? acc : C.page, 0, y + fh - 0.22, 0, 2*hx + 0.5, 0.45, 2*hz + 0.5);
      st.walls.forEach(function(w){ var X = w.half[0] < w.half[2], s = Math.sign(X ? w.spawn.x : w.spawn.z), L = 2*(X ? w.half[2] : w.half[0]), e = (X ? hx : hz), B = function(c, u, v, wd, hh, t, off){ kd(w, "box", c, X ? s*(e + off) : u, v, X ? u : s*(e + off), X ? t : wd, hh, X ? wd : t); };
        B(C.page, 0, y + (fh - 0.45)/2, L, fh - 0.5, 0.06, 0.0);
        if(!f){ B(acc, 0, 1.7, 2.2, 3.3, 0.1, 0.06); B(C.lit, 0, 1.6, 1.6, 2.9, 0.1, 0.1); B(acc, 0, 3.6, 3.0, 0.24, 1.0, 0.4); [-0.38, 0.38].forEach(function(u){ B(C.gl, u*L, 2.7, L*0.16, 2.0, 0.08, 0.08); }); return; }
        [0.3, 0.66].forEach(function(v){ B(C.gl, 0, y + fh*v, L - 0.3, 1.2, 0.08, 0.08); B(C.pageD, 0, y + fh*v - 0.7, L, 0.14, 0.2, 0.12); }); });
      st.panes.forEach(function(w){ var X = w.half[0] < w.half[2], s = Math.sign(X ? w.spawn.x : w.spawn.z), L = 2*(X ? w.half[2] : w.half[0]), e = (X ? hx : hz) + 0.02; [-0.5, -0.17, 0.17, 0.5].forEach(function(u){ kd(w, "box", C.stl, X ? s*e : u*(L - 0.1), y + (fh - 0.45)/2, X ? u*(L - 0.1) : s*e, 0.12, fh - 0.5, 0.12); }); });
      y += fh; }
    var r = mem("cpan", -hx*0.3, y + 0.8, -hz*0.3, 2.6, 1.6, 2.6, ns, null, null, C.con); kd(r, "box", C.stl, r.spawn.x, y + 1.7, r.spawn.z, 2.9, 0.2, 2.9);
    for(f = 0; f < 5; f++) kd(top.decks[0], "box", C.stl, hx*0.45, y + 1.5, -hz + 0.5 + f*(2*hz - 1)/4, 2.6, 0.16, 0.2); [[0.05, 1], [0.05, -1], [0.85, 1], [0.85, -1]].forEach(function(q){ kd(top.decks[0], "box", C.stl, q[0]*hx, y + 0.75, q[1]*(hz - 0.5), 0.16, 1.5, 0.16); });
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 1, d:2*hz + 1 }; };
})();
