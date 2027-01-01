// K62-ribbon.js (U-301, L62): g7uRibbon62 = one segment of a long, gently curved apartment block. Bodies are axis-aligned boxes; the curve is
// drawn: the white balcony ribbons on the two long faces are turned by P.ry (the tangent of the arc) and reach over the joint to the next
// segment. Ground storey: a thick concrete stair wall (three pieces) on one side and two columns on the other with shop glass between them, so a
// segment that loses a column always goes over to its column side (x+, or x- with P.mir), into the next one. Above: P.ns sections of P.gz hollow core boxes.
// The stair wall stands on small footings (weak in tension), so a pushed segment lifts off it. Columns: base rule pierTnt (level file); P.fat = an
// end of the row: its two columns are thicker and banded.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K62: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq;
  var C = { white:0xFBF7EC, lite:0xEDE6D6, conc:0xCFC8BA, concD:0xA9A294, glass:0x5E8F92, glassD:0x47757A, lit:0xFFE2A6, leaf:0x7FA65A, wall:0xE58B62, roof:0x8C8578 };
  V5_PARTS.g7uRibbon62 = function(P){
    var n0 = blocks.length, hx = P.hx || 2.2, hz = P.hz || 4.0, gh = P.gh || 7.0, hs = P.hs || 50, ns = P.ns || 6, gz = P.gz || 2, ry = P.ry || 0, ext = P.ext == null ? 1.1 : P.ext, cw = P.cw || 1.2, ww = P.ww || 1.2,
      wl = P.wl || 2*hz - 0.3, wn = P.wn || 3, dk = 0.9, sh = (hs - gh)/ns, wall = P.wall || C.wall, m = P.mir ? -1 : 1, k, j, s, y, top = [];
    var base = addBlock(0, -0.25, 0, 2*hx - 2.9, 0.5, 2*hz, "base", {anchor:true}); kd(base, "box", C.concD, 0, 0.08, 0, 2*hx + 0.8, 0.16, 2*hz + 0.8);
    // ground storey
    var ch = gh - dk, xw = m*(-hx + ww/2), xc = m*(hx - cw/2), ft = P.ft || 0.8;
    [-1, 1].forEach(function(s){ addBlock(xc, -0.25, s*(hz - cw/2 - 0.2), P.fc || cw, 0.5, P.fc || cw, "base", {anchor:true}); });
    // the stair wall: P.wn cast pieces side by side (P.wl metres in all), each on its own small footing
    for(j = 0; j < wn; j++){ var wz = wl/wn, z0 = -wl/2 + (j + 0.5)*wz; addBlock(xw, -0.25, z0, ft, 0.5, ft, "base", {anchor:true}); var w0 = mem("concrete", xw, ch/2, z0, ww, ch, wz - 0.12, 0, m > 0 ? 0 : 1, j, C.concD), per = api.perTnt ? api.perTnt(w0) : 246; w0.hp = w0.hp0 = per*((P.wt || 5) - 1) + per*0.6; w0.hpK = ((P.wt || 5) - 0.4)/((P.ct || 4) - 0.4);
      for(k = 0; k < 5; k++) kd(w0, "ibox", C.conc, xw - m*(ww/2 + 0.03), 0.8 + k*(ch - 1.4)/4, z0, 0.08, 0.16, wz - 0.1); }                                    // board marks: a thick cast wall
    var cols = [1, -1].map(function(s){ var p = mem("concrete", xc, ch/2, s*(hz - cw/2 - 0.2), cw, ch, cw, 0, m > 0 ? 1 : 0, s > 0 ? 1 : 0, P.fat ? C.concD : C.white); if(P.fat) for(k = 0; k < 5; k++) kd(p, "ibox", C.conc, p.spawn.x, 1.2 + k*(ch - 2)/4, p.spawn.z, cw + 0.1, 0.18, cw + 0.1);
      kd(p, "box", C.concD, p.spawn.x, 0.3, p.spawn.z, cw + 0.24, 0.6, cw + 0.24); kd(p, "box", C.concD, p.spawn.x, ch - 0.3, p.spawn.z, cw + 0.24, 0.5, cw + 0.24); return p; });
    var d0 = mem("concrete", 0, ch + dk/2, 0, 2*hx, dk, 2*hz, 0, null, null, C.white); d0.hp = d0.hp0 = d0.hp*4;
    var gw = wl < 2*hz - 1 ? 2*hx - cw - 0.5 : 2*hx - ww - cw - 0.3, gx = wl < 2*hz - 1 ? -m*(cw/2 - 0.05) : -0.1*m;                                            // shop glass, set back behind the columns
    [-1, 1].forEach(function(s){ kd(d0, "box", C.glassD, gx, ch/2 + 0.1, s*(hz - 1.5), gw, ch - 0.3, 0.12);
      for(k = 0; k < 4; k++) kd(d0, "box", C.white, gx - gw/2 + k*gw/3, ch/2 + 0.1, s*(hz - 1.44), 0.12, ch - 0.3, 0.14); kd(d0, "box", C.white, gx, ch*0.72, s*(hz - 1.44), gw, 0.14, 0.14); });
    if(wl < 2*hz - 1){ var ex = m*(hx - 1.5), el = 2*hz - 3; kd(d0, "box", C.glassD, ex, ch/2 + 0.1, 0, 0.12, ch - 0.3, el); for(k = 0; k < 4; k++) kd(d0, "box", C.white, ex + m*0.06, ch/2 + 0.1, -el/2 + k*el/3, 0.14, ch - 0.3, 0.12); kd(d0, "box", C.white, ex + m*0.06, ch*0.72, 0, 0.14, 0.14, el); }
    y = gh;
    for(k = 0; k < ns; k++){ var cs = [], dz = 2*hz/gz, nf = Math.max(1, Math.round(sh/3.4)), fh = sh/nf;
      for(j = 0; j < gz; j++){ var q = mem("g7uPtCore", 0, y + sh/2, -hz + (j + 0.5)*dz, 2*hx - 0.02, sh - 0.02, dz - 0.02, k + 1, null, null, wall); q.hp = q.hp0 = q.hp*8; cs.push(q); }
      var front = function(s){ return s > 0 ? cs[gz - 1] : cs[0]; };
      // party walls (x faces): coloured render, a column of small windows
      [-1, 1].forEach(function(s){ cs.forEach(function(q){ kd(q, "box", wall, s*(hx + 0.02), y + sh/2, q.spawn.z, 0.1, sh, dz); }); for(j = 0; j < nf; j++) kd(H.near(cs, s*hx, 0), "box", (j + k) % 4 ? C.glassD : C.lit, s*(hx + 0.08), y + (j + 0.55)*fh, 0.9, 0.08, 1.3, 1.0); });
      // long faces: glass, then one ribbon per floor, turned to the arc
      [-1, 1].forEach(function(s){ var h = front(s), L = 2*hx + 2*ext; kd(h, "box", C.glass, 0, y + sh/2, s*(hz + 0.03), 2*hx - 0.1, sh, 0.1);
        for(j = 0; j < 3; j++) kd(h, "box", C.white, -hx + 0.5 + j*(2*hx - 1)/2, y + sh/2, s*(hz + 0.08), 0.14, sh, 0.12);
        for(j = 0; j < nf; j++){ var yy = y + j*fh + 0.5; kq(h, "box", C.white, 0, yy, s*(hz + 0.55), L, 1.05, 0.9, ry, 0, 0); kq(h, "box", C.lite, 0, yy - 0.6, s*(hz + 0.5), L, 0.16, 1.0, ry, 0, 0);
          if((j + k + (P.seed || 0)) % 2 === 0) kq(h, "ibush", C.leaf, (j % 2 ? 1 : -1)*hx*0.5, yy + 0.62, s*(hz + 0.5), 1.6, 0.45, 0.6, ry, 0, 0); } });
      y += sh; top = cs; }
    // roof: a white coping that follows the arc, a low plant room, roof trees
    [-1, 1].forEach(function(s){ kq(s > 0 ? top[gz - 1] : top[0], "box", C.white, 0, y + 0.5, s*(hz + 0.5), 2*hx + 2*ext, 1.1, 1.0, ry, 0, 0); });
    top.forEach(function(q){ kd(q, "box", C.roof, 0, y + 0.1, q.spawn.z, 2*hx, 0.2, 2*hz/gz); });
    if(P.hut) { kd(top[0], "box", wall, -0.3, y + 1.5, -hz*0.35, 2.4, 2.8, 2.6); kd(top[0], "box", C.white, -0.3, y + 3.0, -hz*0.35, 2.8, 0.3, 3.0); } else kd(top[gz - 1], "ibush", C.leaf, 0.2, y + 0.8, hz*0.4, 2.2, 1.5, 2.2);
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    return { w:2*hx + 1, d:2*hz + 1 };
  };
})();
