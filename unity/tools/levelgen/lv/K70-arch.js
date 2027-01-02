// K70-arch.js (U-301, L70s): g7uArch70 = an office tower in an exposed ivory steel frame that stands astride a tall archway (the passage runs along x). Each side of the
// arch has ONE banded steel pier at the front (x+) and big stone piers in the middle and at the back: both front piers have to go, one on each side of the arch.
// P.hx half depth, P.hz half width, P.ns storeys, P.gh arch storey, P.hs storey, P.arch half width of the passage, P.pt = the level's pierTnt, P.rk = TNT one stone pier takes,
// P.wall = [[x, z, lx, lz], ...] garden walls drawn on the base (from the tower's centre).
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K70a: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, bar = H.bar, FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
    kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  V5_PARTS.g7uArch70 = function(P){
    var n0 = blocks.length, C = Object.assign({ st:0xF2E8D2, stD:0xCDBE9F, glass:0x4A2F4C, glassL:0x6B4768, lit:0xFFDF9A, belt:0x9C3F5E, ring:0xF0B23C, iron:0x4A3040, stone:0xB9AE9C, stoneD:0x8D8373, base:0x6A6460 }, P.pal || {});
    var hx = P.hx || 4.6, hz = P.hz || 6.2, ns = P.ns || 8, gh = P.gh || 7.6, hs = P.hs || 5.5, dk = 0.5, ar = P.arch || 2.7, pz = hz - ar, zc = ar + pz/2, hh = gh - dk, y, f, k, MT = api.mat("steel");
    var base = addBlock(0, -0.25, 0, 2*hx + 1.6, 0.5, 2*hz + 1.6, "base", {anchor:true}); kd(base, "box", C.base, 0, 0.1, 0, 2*hx + 1.6, 0.2, 2*hz + 1.6);
    kd(base, "box", C.stoneD, 0, 0.22, 0, 2*hx + 1.6, 0.06, 2*ar - 0.3);
    (P.wall || []).forEach(function(w){ kd(base, "box", C.stone, w[0], 0.6, w[1], w[2], 1.2, w[3]); kd(base, "box", C.belt, w[0], 1.28, w[1], w[2] + 0.2, 0.18, w[3] + 0.2); });
    // ---- the arch storey: two pylons, each with a steel pier in front and two stone piers behind it, panels between them set back
    var S = [[hx - 0.8, 1.6, 2.3], [0.3, 2.2, 3.1], [-hx + 1.2, 2.4, 3.1]];
    [1, -1].forEach(function(s){ var ps = S.map(function(q, i){ var p = mem(i === 2 ? "concrete" : MT.pier, q[0], hh/2, s*zc, q[1], hh, q[2], 0, null, null); p.a1x = q[0]; p.a1z = s*zc;
        if(i){ p.hpK = ((P.rk || 8) - 0.4)/((P.pt || 3) - 0.4); for(k = 0; k < 6; k++) kd(p, "box", k % 2 ? C.stone : C.stoneD, q[0], (k + 0.5)*hh/6, s*zc, q[1] + 0.3, hh/6 - 0.08, q[2] + 0.3); }
        else { kd(p, "box", C.iron, q[0] + 0.06, hh/2, s*zc, q[1] + 0.2, hh - 0.1, q[2] + 0.2); kd(p, "box", C.base, q[0] + 0.06, 0.45, s*zc, q[1] + 0.6, 0.9, q[2] + 0.5); [1.3, hh*0.38, hh*0.66, hh - 0.5].forEach(function(v){ kd(p, "box", C.ring, q[0] + 0.06, v, s*zc, q[1] + 0.4, 0.3, q[2] + 0.4); }); }
        return p; });
      for(k = 0; k < 2; k++){ var a = S[k][0] - S[k][1]/2 - 0.02, b = S[k + 1][0] + S[k + 1][1]/2 + 0.02, L = a - b; [s, -s].forEach(function(o, n){ var z = s*zc + o*(pz/2 - 0.55), w = mem("cpan", (a + b)/2, (hh - 0.05)/2, z, L, hh - 0.05, 0.26, 0, null, null); w.a1face = o > 0 ? "z+" : "z-";
          onF(w, "box", C.belt, 0, 0, L - 0.02, hh - 0.1, 0.06); onF(w, "box", C.glass, 0, hh*0.16, Math.max(0.3, L - 0.7), hh*0.42, 0.05, 0.06); if(!n && k) onF(w, "lit", C.lit, 0, hh*0.1, Math.max(0.2, L - 1.1), hh*0.2, 0.03, 0.11); }); } });
    y = gh;
    // the arch itself: haunches drawn under the first floor, on both faces, carried by the floor slabs
    function arch(d, q, v){ var x = q*(hx - 0.28), n = 5, i; for(i = 0; i < n; i++){ var t0 = i/n*Math.PI/2, t1 = (i + 1)/n*Math.PI/2, tm = (t0 + t1)/2, z = ar*Math.cos(tm), up = ar*Math.sin(tm), w = ar*(Math.cos(t0) - Math.cos(t1)) + 0.03, top = hh, bot = hh - ar - 0.1 + up; if(top - bot > 0.05) kd(d, "box", i % 2 ? C.st : C.stD, x, (top + bot)/2, v*z, 0.5, top - bot, w); } }
    for(f = 0; f < ns; f++){ var h = f ? hs : gh, y0 = f ? gh + (f - 1)*hs : 0, hc = h - dk, decks;
      if(f){ var st = H.boxSt({ y0:y0, h:h, hx:hx, hz:hz, nx:2, nz:3, pw:0.95, mw:0.8, fl:f, MT:MT, deck:"mdS", skin:"glass", mat:"concrete", wall:"cpan", split:[2, 2], dk:dk }); decks = st.decks;
        st.piers.forEach(function(p){ var sx = Math.sign(Math.round(p.a1x*10)), sz = Math.sign(Math.round(p.a1z*10)), up = f % 2, yb = y0 + 0.1, yt = y0 + h - 0.1; kd(p, "box", C.st, p.spawn.x + sx*0.06, y0 + h/2, p.spawn.z + sz*0.06, 2*p.half[0] + 0.2, h, 2*p.half[2] + 0.2);
          // steel braces: V and A in turn, so two storeys make a diamond; on the long faces one diamond per bay
          if(sz){ bar(p, C.st, sx*(hx + 0.14), up ? yb : yt, sz*(hz - 0.5), sx*(hx + 0.14), up ? yt : yb, 0.4*sz, 0.4, "box"); bar(p, C.st, sx*(hx - 0.5), up ? yb : yt, sz*(hz + 0.14), 0, up ? yt : yb, sz*(hz + 0.14), 0.4, "box"); } });
        st.panes.forEach(function(p){ var L = 2*Math.max(p.half[0], p.half[2]), q, m = Math.max(2, Math.round(L/1.5)), on = (f*3 + Math.round(p.spawn.x + 2*p.spawn.z) + 100) % 3 === 0; onF(p, "box", f % 2 ? C.glass : C.glassL, 0, 0, L, hc, 0.03); if(on) onF(p, "lit", C.lit, L*0.1, 0.2, L*0.5, hc*0.4, 0.02, 0.04);
          for(q = 1; q < m; q++) onF(p, "ibox", C.iron, -L/2 + q*L/m, 0, 0.1, hc, 0.08); onF(p, "ibox", C.iron, 0, 0, L, 0.14, 0.08); });
      } else { decks = []; [1, -1].forEach(function(a){ [1, -1].forEach(function(b){ decks.push(mem("mdS", a*(hx/2 - 0.015), hh + dk/2, b*(hz/2 - 0.015), hx - 0.03, dk, hz - 0.03, 0)); }); }); }
      decks.forEach(function(d){ var q = Math.sign(d.spawn.x), v = Math.sign(d.spawn.z), R = hx + 0.24, Z = hz + 0.24, big = !f || f === ns - 1; kd(d, "box", big ? C.belt : C.st, q*R/2, y0 + h - 0.22, v*Z/2, R, big ? 0.8 : 0.5, Z); if(!f) arch(d, q, v); });
      y = y0 + h; }
    // the crown: a light body; a second, small arch is drawn on it
    var rb = mem("g7uShin", 0, y + 0.5, 0, 2*hx - 1.6, 1.0, 2*hz - 1.6, ns, null, null, C.iron); kd(rb, "box", C.glass, 0, y + 0.8, 0, 2*hx - 1.5, 1.6, 2*hz - 1.5); kd(rb, "box", C.belt, 0, y + 1.7, 0, 2*hx - 1.2, 0.3, 2*hz - 1.2);
    for(k = 0; k < 9; k++){ var t = (k + 0.5)/9*Math.PI, r = hz - 2.2; kd(rb, "box", k % 2 ? C.stD : C.st, 0, y + 1.8 + 2.9*Math.sin(t), r*Math.cos(t), 1.2, 0.8, r*Math.PI/9*0.95 + 0.25, -Math.atan2(2.9*Math.cos(t), -r*Math.sin(t)) + Math.PI, 0, 0); } kd(rb, "sph", C.ring, 0, y + 5.4, 0, 1.0, 1.0, 1.0);
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    return { w:2*hx + 2, d:2*hz + 2 };
  };
})();
