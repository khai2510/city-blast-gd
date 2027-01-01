// K92-split.js (U-301, L92): g7uSplit92 = one half of a tower split down the middle: a concrete shaft on a walled ground storey (8 piers,
// 3 per side), solid pale faces outside, a glass face with lit floors on the slot side (P.slot = 1: x+, -1: x-), the top storeys steel and
// glass under a roof that climbs toward the slot. Base rule on the ground piers (levels file).
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K92: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
    kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  var C = { wall:0xE9E2D3, wallD:0xCFC6B4, fin:0xF6F1E6, bronze:0x8C6A45, bronzeD:0x5E4630, glass:0x2F4A58, glassL:0x6F97A6, lit:0xFFD88A, stone:0xB9AF9F, stoneD:0x8F8577 };
  V5_PARTS.g7uSplit92 = function(P){
    var n0 = blocks.length, hx = P.hx || 4.2, hz = P.hz || 4.8, gh = P.gh || 6.2, hs = P.hs || 6.8, ns = P.ns || 8, st0 = P.steel == null ? 2 : P.steel, sl = P.slot || 1, dk = 0.5, y, f, k;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.4, 0.5, 2*hz + 1.4, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.08, 0, 2*hx + 1.4, 0.16, 2*hz + 1.4);
    if(P.plinth) kd(base, "box", C.stone, P.plinth, 0.2, 0, P.plinthW || 22, 0.24, 2*hz + 1.0);
    var face = function(o){ return sl > 0 ? { "x+":o.slot, def:o.out } : { "x-":o.slot, def:o.out }; };
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:3, nz:3, pw:1.2, mw:1.1, fl:0, MT:api.mat("concrete"), deck:"mdC", skin:"wall", mat:"concrete", wall:"cpan", split:P.sg || [2, 2], dk:0.6, tp:C.stone, td:C.stone, tw:C.wall });
    g.piers.forEach(function(p){ kd(p, "box", C.stone, p.spawn.x, 2.8, p.spawn.z, 2*p.half[0] + 0.24, 5.5, 2*p.half[2] + 0.24); kd(p, "box", C.stoneD, p.spawn.x, 0.35, p.spawn.z, 2*p.half[0] + 0.5, 0.7, 2*p.half[2] + 0.5); kd(p, "box", C.bronze, p.spawn.x, 5.2, p.spawn.z, 2*p.half[0] + 0.4, 0.3, 2*p.half[2] + 0.4); });
    g.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]); onF(w, "box", C.glass, 0, -0.2, L - 0.1, 4.3, 0.06); [-0.33, 0, 0.33].forEach(function(u){ onF(w, "ibox", C.bronze, u*L, -0.2, 0.1, 4.3, 0.12, 0.02); }); onF(w, "ibox", C.bronze, 0, 0.7, L, 0.12, 0.12, 0.02);
      onF(w, "box", C.wall, 0, 2.35, L + 0.1, 0.9, 0.16); onF(w, "lit", C.lit, 0, 1.3, L - 0.3, 0.9, 0.03, 0.05); });
    g.decks.forEach(function(d){ kd(d, "box", C.fin, d.spawn.x, gh - 0.2, d.spawn.z, 2*d.half[0] + 0.5, 0.5, 2*d.half[2] + 0.5); });
    y = gh;
    for(f = 1; f <= ns; f++){ var S = f > ns - st0, hh = hs - dk;
      var st = H.boxSt({ y0:y, h:hs, hx:hx - 0.1, hz:hz - 0.1, nx:2, nz:3, pw:S ? 0.7 : 1.2, mw:S ? 0.6 : 1.0, fl:f, MT:api.mat(S ? "steel" : "concrete"), deck:S ? "mdS" : "mdC", skin:S ? "glass" : face({ slot:"glass", out:"wall" }), mat:"concrete", wall:"cpan", split:[1, 2], dk:dk, tp:S ? C.bronzeD : C.wall, td:C.wallD, tw:C.wall });
      st.piers.forEach(function(p){ var sz = Math.sign(p.spawn.z), sx = Math.sign(p.spawn.x), c = S ? C.bronzeD : C.wall; kd(p, "box", c, p.spawn.x + sx*0.06, y + hs/2, p.spawn.z + sz*0.06, 2*p.half[0] + 0.12, hs, 2*p.half[2] + 0.12); });
      st.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]), n = Math.round(L/1.5), q, r; onF(w, "box", C.wall, 0, 0.25, L + 0.04, hs, 0.06);
        for(r = 0; r < 2; r++){ onF(w, "box", C.glass, 0, (r ? 1.8 : -1.5), L - 0.2, 1.75, 0.07, 0.05); if((f*2 + r + (P.seed || 0)) % 5 === 0) onF(w, "lit", C.lit, L*0.18, (r ? 1.8 : -1.5), L*0.3, 1.5, 0.03, 0.12); }
        for(q = 0; q <= n; q++) onF(w, "box", C.fin, -L/2 + q*L/n, 0.25, 0.22, hs, 0.34, 0.05); });
      st.panes.forEach(function(p){ var X = Math.abs(p.half[0]) < Math.abs(p.half[2]), L = 2*Math.max(p.half[0], p.half[2]), slot = p.a1face === (sl > 0 ? "x+" : "x-"), q, r, n = S ? 3 : 4; onF(p, "box", slot ? C.glassL : C.glass, 0, 0, L, hh, 0.03);
        for(r = 0; r < 2; r++){ var on = slot ? (f + r + (P.seed || 0)) % 3 !== 0 : (f*3 + r*2 + (P.seed || 0)) % 4 === 0; if(on) onF(p, "lit", C.lit, 0, (r ? 1.6 : -1.6), L - 0.3, slot ? 2.0 : 1.3, 0.02, 0.04); onF(p, "ibox", C.bronze, 0, (r ? 2.95 : 0), L, 0.24, 0.16); }
        for(q = 1; q < n; q++) onF(p, "ibox", C.bronze, -L/2 + q*L/n, 0, 0.1, hh, 0.14); });
      st.decks.forEach(function(d){ kd(d, "box", S ? C.bronze : C.fin, d.spawn.x, y + hs - 0.25, d.spawn.z, 2*d.half[0] + 0.5, 0.4, 2*d.half[2] + 0.42); });
      y += hs; }
    // the climbing roof: one light body, a glass wedge drawn on it, its high edge on the slot side
    var rh = P.rh || 5.0, rb = mem("g7uShin", sl*1.2, y + 0.7, 0, 2*hx - 3.2, 1.4, 2*hz - 0.8, ns + 1, null, null, C.bronzeD), W = 2*hx - 0.3, a = Math.atan2(rh - 0.6, W);
    for(k = 0; k < 6; k++){ var h = 0.6 + (rh - 0.6)*(k + 0.5)/6; kd(rb, "box", k % 2 ? C.glass : C.glassL, sl*(-W/2 + (k + 0.5)*W/6), y + h/2, 0, W/6 + 0.01, h, 2*hz - 0.5); }
    kq(rb, "box", C.fin, 0, y + 0.3 + rh/2 + 0.15, 0, Math.hypot(W, rh - 0.6) + 0.5, 0.36, 2*hz + 0.1, 0, 0, sl*a);
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    return { w:2*hx + 2, d:2*hz + 2 };
  };
  // g7uWing92: the low wing of the shared base: P.ns glazed concourse storeys on the same stone ground storey, a planted roof terrace
  V5_PARTS.g7uWing92 = function(P){
    var n0 = blocks.length, hx = P.hx || 3.0, hz = P.hz || 4.8, hs = P.hs || 5.2, ns = P.ns || 3, dk = 0.5, y = 0, f, k;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.2, 0.5, 2*hz + 1.4, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.08, 0, 2*hx + 1.2, 0.16, 2*hz + 1.4);
    for(f = 0; f < ns; f++){ var hh = hs - dk, st = H.boxSt({ y0:y, h:hs, hx:hx, hz:hz, nx:hx > hz ? 3 : 2, nz:hx > hz ? 2 : 3, pw:1.1, mw:1.0, fl:f, MT:api.mat("concrete"), deck:"mdC", skin:"wall", mat:"concrete", wall:"cpan", split:hx > hz ? [2, 1] : [1, 2], dk:dk, tp:C.stone, td:C.stone, tw:C.wall });
      st.piers.forEach(function(p){ kd(p, "box", f ? C.wall : C.stone, p.spawn.x, y + hh/2, p.spawn.z, 2*p.half[0] + 0.2, hh, 2*p.half[2] + 0.2); if(!f) kd(p, "box", C.bronze, p.spawn.x, hh - 0.2, p.spawn.z, 2*p.half[0] + 0.36, 0.3, 2*p.half[2] + 0.36); });
      st.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]), q, n = 3; onF(w, "box", (f + 1) % 2 ? C.glass : C.glassL, 0, 0, L - 0.06, hh - 0.5, 0.07); if((f + (P.seed || 0)) % 2) onF(w, "lit", C.lit, 0, 0.3, L*0.6, hh*0.4, 0.03, 0.05); for(q = 0; q <= n; q++) onF(w, "ibox", C.bronze, -L/2 + q*L/n, 0, 0.12, hh - 0.3, 0.16, 0.02); onF(w, "box", C.wall, 0, hh/2 - 0.35, L + 0.1, 0.7, 0.18); });
      st.decks.forEach(function(d){ kd(d, "box", C.fin, d.spawn.x, y + hs - 0.2, d.spawn.z, 2*d.half[0] + 0.6, 0.45, 2*d.half[2] + 0.5); });
      y += hs; }
    var rb = mem("g7uShin", 0, y + 0.5, 0, 2*hx - 1.0, 1.0, 2*hz - 1.0, ns, null, null, C.bronzeD); kd(rb, "box", C.wall, 0, y + 0.55, 0, 2*hx - 0.9, 1.1, 2*hz - 0.9); kd(rb, "box", 0x6E9E5A, 0, y + 1.12, 0, 2*hx - 1.4, 0.12, 2*hz - 1.4);
    for(k = 0; k < 6; k++) kd(rb, "ibush", k % 2 ? 0x6FA257 : 0x85B566, (k % 2 ? 1 : -1)*hx*0.4, y + 1.6, -hz*0.66 + k*hz*0.265, 1.5, 1.2, 1.5);
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    return { w:2*hx + 2, d:2*hz + 2 };
  };
})();
