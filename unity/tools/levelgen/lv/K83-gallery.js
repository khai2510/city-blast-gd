// K83-gallery.js (U-301, L83 Long Gallery): g7uGallery83 = one block of a long picture gallery: a tall ground storey on cream concrete piers
// with arched openings, brick floors above with high picture windows between concrete pilasters, hanging exhibition banners, a deep cornice
// and a row of glass skylights; g7uGalleryLink83 = the glass passage between two blocks (light panes and a thin roof: it breaks, it does
// not hold a block up). Base rule on the ground piers; the floors above are hidden core sections wearing the facade.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K83: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq, bar = H.bar;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] }, FS = ["x+", "z+", "x-", "z-"];
  var C = { cream:0xF0E6D2, stone:0xD9CBB0, stoneD:0xB5A68A, glass:0x3F5864, glassL:0x6F8E98, lit:0xFFE2A6, frame:0x2E3438, sky:0xA9D3DC, roof:0x6B6F72, door:0x5A3A2A };
  // a decor box on face q (sx, sz = the face's box): u along the face, y its centre, w x h, t thick, off = proud of the face
  function onF(hst, q, g, c, sx, sz, u, y, w, h, t, off){ var n = FN[q], X = !!n[0], d = (X ? sx : sz) + (off || 0) + t/2; kd(hst, g, c, X ? n[0]*d : u, y, X ? u : n[1]*d, X ? t : w, h, X ? w : t); }

  // the ground storey (same record as H.boxSt) with one SLIM side: the piers of face o.slim are o.sw wide instead of o.pw and hold o.sk x the
  // strength, so a block shows by eye which side gives way first
  function slimSt(o){ var ch = o.h - o.dk, xs = [], zs = [], i, j, out = { piers:[], decks:[], panes:[], walls:[], o:o }, at = {}, slim = function(i, j){ return o.slim === "x+" ? i === o.nx - 1 : o.slim === "x-" ? i === 0 : o.slim === "z+" ? j === o.nz - 1 : j === 0; };
    for(i = 0; i < o.nx; i++) xs.push(-o.hx + o.pw/2 + i*(2*o.hx - o.pw)/(o.nx - 1)); for(j = 0; j < o.nz; j++) zs.push(-o.hz + o.pw/2 + j*(2*o.hz - o.pw)/(o.nz - 1));
    for(i = 0; i < o.nx; i++) for(j = 0; j < o.nz; j++){ if(i > 0 && i < o.nx - 1 && j > 0 && j < o.nz - 1) continue; var s = slim(i, j), w = s ? o.sw : (i === 0 || i === o.nx - 1) && (j === 0 || j === o.nz - 1) ? o.pw : o.mw, x = i === 0 ? -o.hx + w/2 : i === o.nx - 1 ? o.hx - w/2 : xs[i], z = j === 0 ? -o.hz + w/2 : j === o.nz - 1 ? o.hz - w/2 : zs[j];
      var p = mem(o.MT.pier, x, o.y0 + ch/2, z, w, ch, w, o.fl, i, j, o.tp); p.a1x = x; p.a1z = z; if(s) p.hpK = o.sk || 1; out.piers.push(p); at[i + "," + j] = [x, z, w/2]; }
    var d = mem("a1mdC", 0, o.y0 + ch + o.dk/2, 0, 2*o.hx - 0.06, o.dk, 2*o.hz - 0.06, o.fl); d.tint = o.td; out.decks.push(d);
    function pan(face, x, z, lx, lz){ if(Math.max(lx, lz) < 0.4) return; var b = mem(o.wall, x, o.y0 + (ch - 0.05)/2, z, lx, ch - 0.05, lz, o.fl, null, null, o.tw); b.a1face = face; out.walls.push(b); }
    [["z+", o.nz - 1], ["z-", 0]].forEach(function(q){ for(i = 0; i < o.nx - 1; i++){ var a = at[i + "," + q[1]], b = at[(i + 1) + "," + q[1]], u = a[0] + a[2] + 0.02, v = b[0] - b[2] - 0.02; pan(q[0], (u + v)/2, (q[1] ? 1 : -1)*(o.hz - o.th/2 - 0.02), v - u, o.th); } });
    [["x+", o.nx - 1], ["x-", 0]].forEach(function(q){ for(j = 0; j < o.nz - 1; j++){ var a = at[q[1] + "," + j], b = at[q[1] + "," + (j + 1)], u = a[1] + a[2] + 0.02, v = b[1] - b[2] - 0.02; pan(q[0], (q[1] ? 1 : -1)*(o.hx - o.th/2 - 0.02), (u + v)/2, o.th, v - u); } });
    return out; }

  V5_PARTS.g7uGallery83 = function(P){
    var n0 = blocks.length, hx = P.hx || 3.6, hz = P.hz || 4.2, gh = P.gh || 7, H0 = P.h || 40, ns = P.ns || 3, pw = P.pw || 1.3, nx = P.nx || 3, nz = P.nz || 3, c = P.c || 0xB5583C, ban = P.ban || [0x2F7F86, 0xD9A336, 0xA63A3A], k, i, j, f;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.0, 0.5, 2*hz + 1.0, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.1, 0, 2*hx + 0.9, 0.2, 2*hz + 0.9);
    var go = { y0:0, h:gh, hx:hx, hz:hz, nx:nx, nz:nz, pw:pw, mw:P.mw || pw*0.9, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:"wall", wall:"bkw", dk:0.9, th:0.35, tp:C.cream, td:C.cream, tw:c };
    var g = P.slim ? slimSt(Object.assign(go, { slim:P.slim, sw:P.sw || pw*0.8, sk:P.sk })) : H.boxSt(go);
    g.piers.forEach(function(p){ var wx = 2*p.half[0], wz = 2*p.half[2], x = p.spawn.x, z = p.spawn.z; kd(p, "box", C.cream, x, p.spawn.y, z, wx + 0.12, gh - 0.9, wz + 0.12); kd(p, "box", C.stoneD, x, 0.4, z, wx + 0.34, 0.8, wz + 0.34); kd(p, "box", C.stone, x, gh - 1.25, z, wx + 0.34, 0.5, wz + 0.34);
      for(k = 1; k < 5; k++) kd(p, "ibox", C.stoneD, x, 0.8 + k*(gh - 2.4)/5, z, wx + 0.16, 0.08, wz + 0.16); });
    g.walls.forEach(function(w){ var q = w.a1face, X = q[0] === "x", L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], n = FN[q], d = X ? w.half[0] : w.half[2], yb = w.spawn.y - w.half[1];
      function pw2(gm, cc, v, ww, h2, t){ kd(w, gm, cc, w.spawn.x + n[0]*(d + t/2), yb + v, w.spawn.z + n[1]*(d + t/2), X ? t : ww, h2, X ? ww : t); }
      pw2("box", c, hh/2, L, hh, 0.05); pw2("box", C.stone, hh*0.44, L*0.84, hh*0.88, 0.1); pw2("lit", C.lit, hh*0.34, L*0.66, hh*0.6, 0.13); pw2("box", C.glass, hh*0.72, L*0.66, hh*0.24, 0.13); pw2("ibox", C.frame, hh*0.42, 0.1, hh*0.84, 0.17); pw2("ibox", C.frame, hh*0.62, L*0.66, 0.12, 0.17); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.cream, 0, gh - 0.45, 0, 2*hx + 0.5, 0.9, 2*hz + 0.5); });
    // upper floors: ns core sections of cx x cz cores each, dressed as tall picture floors
    var y = gh, sh = (H0 - gh)/ns, cs, cx = P.cx || 2, cz = P.cz || 2, last;
    for(f = 0; f < ns; f++){ cs = []; for(i = 0; i < cx; i++) for(j = 0; j < cz; j++){ var q0 = mem(P.core || "g7uPtCore", (i - (cx - 1)/2)*2*hx/cx, y + sh/2, (j - (cz - 1)/2)*2*hz/cz, 2*hx/cx - 0.02, sh - 0.02, 2*hz/cz - 0.02, 1 + f, null, null, c); q0.hp = q0.hp0 = q0.hp*(P.chp || 8); cs.push(q0); }
      kd(H.near(cs, 0, 0), "box", c, 0, y + sh/2, 0, 2*hx + 0.04, sh, 2*hz + 0.04);
      FS.forEach(function(q){ var X = q[0] === "x", hw = X ? hz : hx, n = FN[q], h1 = H.near(cs, n[0]*hx, n[1]*hz), vis = q[1] === "+", nb = P.nb || 3, nr = Math.max(1, Math.round(sh/5.2)), r, b2;
        for(k = 0; k <= nb; k++){ var u = -hw + 0.42 + k*(2*hw - 0.84)/nb; onF(h1, q, "box", C.cream, hx, hz, u, y + sh/2, k % nb ? 0.5 : 0.84, sh, 0.34, 0); }
        for(r = 0; r < nr; r++) for(b2 = 0; b2 < nb; b2++){ var ub = -hw + 0.42 + (b2 + 0.5)*(2*hw - 0.84)/nb, wb = (2*hw - 0.84)/nb - 0.9, vy = y + (r + 0.5)*sh/nr, hh2 = sh/nr*0.66, on = (r*2 + b2*3 + f + (P.seed || 0) + (X ? 1 : 0)) % 7 === 0;
          onF(h1, q, "box", on ? C.lit : C.glass, hx, hz, ub, vy, wb, hh2, 0.1, 0.02); if(vis){ onF(h1, q, "box", C.cream, hx, hz, ub, vy - hh2/2 - 0.16, wb + 0.3, 0.24, 0.3, 0.02); onF(h1, q, "ibox", C.frame, hx, hz, ub, vy + hh2*0.12, wb, 0.1, 0.14, 0.02); } }
        onF(h1, q, "box", C.stone, hx, hz, 0, y + sh - 0.3, 2*hw + 0.3, 0.6, 0.5, 0); });
      last = cs; y += sh; }
    // banners on the two camera faces
    ["z+", "x+"].forEach(function(q, m){ var X = q[0] === "x", hw = X ? hz : hx, n = FN[q], bh = Math.min(15, (H0 - gh)*0.42), by = gh + (H0 - gh)*0.62, hst = null, bd = 1e9; blocks.slice(n0).forEach(function(b){ if(b.floor < 1) return; var d = Math.hypot(b.spawn.x - n[0]*hx, b.spawn.y - by, b.spawn.z - n[1]*hz); if(d < bd){ bd = d; hst = b; } });
      if(!hst || P.noBan) return; onF(hst, q, "box", ban[m % ban.length], hx, hz, 0, by, 1.5, bh, 0.12, 0.55); onF(hst, q, "box", C.cream, hx, hz, 0, by + bh*0.18, 0.8, 0.8, 0.06, 0.66); onF(hst, q, "ibox", C.frame, hx, hz, 0, by + bh/2 + 0.1, 1.9, 0.16, 0.7, 0); onF(hst, q, "ibox", C.cream, hx, hz, 0, by - bh*0.32, 0.9, 0.18, 0.06, 0.66); });
    // cornice and the glass skylights
    var top = H.near(last, 0, 0), ng = P.ng || 3; kd(top, "box", C.cream, 0, y + 0.35, 0, 2*hx + 1.5, 0.7, 2*hz + 1.5); kd(top, "box", C.stone, 0, y + 0.85, 0, 2*hx + 0.9, 0.35, 2*hz + 0.9);
    for(k = 0; k < ng; k++){ var zz = (k - (ng - 1)/2)*(2*hz - 1.0)/ng; kd(top, "prism", C.sky, 0, y + 1.85, zz, 2*hx - 1.0, 1.7, (2*hz - 1.0)/ng - 0.35); kd(top, "ibox", C.frame, 0, y + 2.72, zz, 2*hx - 0.9, 0.14, 0.2); }
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg0 || 830; return { w:2*hx + 2, d:2*hz + 2 };
  };
})();
