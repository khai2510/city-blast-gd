// K65-studio.js (U-301, L65): g7uStudio65 = a painter's studio house: painted brick front, one tall glass studio window per floor on the
// street face, paint splashes on the side walls and a slanted glass north-light on the roof (high at P.up = x+ | x-).
// Members: 6 ground posts on small stone pads + 3 walls + deck; per upper storey 4 posts, 3 brick walls, 1 glass pane, deck; a light attic box.
// Like the market houses of L61 the house is one tied box that stands loose on its pads, and its brick snaps when rubble hits it (P.snap m/s).
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K65: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq, FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
    kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  function disc(b, c, u, v, D){ var n = FN[b.a1face], X = !!n[0], d = (X ? b.half[0] : b.half[2]) + 0.07; kd(b, "cyl", c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), D, 0.08, D, X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0); }
  var C = { white:0xFFFAEE, stone:0xCDBFA6, glass:0x6FA3A0, glassD:0x4C6B6C, lit:0xFFE6B0, dark:0x4A3A32, leaf:0x6E9E5A }, PAINT = [0xE8503A, 0xF6B232, 0x7DB249, 0xF08A9C, 0x8E6BB0, 0x3FA58C];
  V5_PARTS.g7uStudio65 = function(P){
    var n0 = blocks.length, hx = P.hx || 2.2, hz = P.hz || 2.6, h0 = P.h0 || 5.2, h1 = P.h1 || 5.0, ns = P.ns || 2, rh = P.rh || 4.2, c = P.c || 0xE8735A, c2 = P.c2 || C.white, MT = api.mat("brick"), f = P.front || "z+", fs = f === "z-" ? -1 : 1, pw = P.pw || 0.85, mw = 0.75, pad = P.pad || 0.42, sd = P.seed || 0, k, i, j, y = h0;
    var base = addBlock(0, -0.25, 0, 2*hx - 2*pw - 0.1, 0.5, 2*hz - 2*pw - 0.1, "base", {anchor:true}); kd(base, "box", C.stone, 0, 0.09, 0, 2*hx + 0.3, 0.18, 2*hz + 0.4);
    for(k = 0; k < 2; k++) for(j = 0; j < 3; j++){ var cw = j === 1 ? mw : pw; addBlock((k ? 1 : -1)*(hx - cw/2), -0.25, j === 1 ? 0 : (j ? 1 : -1)*(hz - cw/2), pad, 0.5, pad, "base", {anchor:true}); }
    var sk = { def:"wall" }; sk[f] = "open";
    var g = H.boxSt({ y0:0, h:h0, hx:hx, hz:hz, nx:2, nz:3, pw:pw, mw:mw, fl:0, MT:MT, deck:"mdB", skin:sk, mat:"brick", wall:"bkw", dk:0.4, tp:c2, td:c2, tw:c });
    g.piers.forEach(function(p){ kd(p, "box", C.stone, p.spawn.x, 0.4, p.spawn.z, 2*p.half[0] + 0.14, 0.44, 2*p.half[2] + 0.14); });
    g.walls.forEach(function(w, n){ var L = 2*Math.max(w.half[0], w.half[2]); onF(w, "box", C.white, 0, w.half[1] - 0.2, L + 0.1, 0.24, 0.1); if(L > 1.4) onF(w, "box", C.glassD, 0, 0.3, Math.min(1.1, L*0.5), 1.5, 0.1); });
    var d0 = g.decks[0];   // shop front: a big window set back, a coloured awning, a door
    kd(base, "box", C.glass, 0.55, 2.3, fs*(hz - 0.55), 2*hx - 2.9, 3.2, 0.12); kd(base, "box", C.dark, -hx + 1.35, 1.7, fs*(hz - 0.5), 1.0, 3.0, 0.14); kd(base, "box", C.white, 0, 0.5, fs*(hz - 0.5), 2*hx - 1.8, 0.6, 0.3);
    kq(d0, "box", PAINT[sd % 6], 0, h0 - 1.2, fs*(hz + 0.6), 2*hx - 0.1, 0.14, 1.5, 0, fs*0.4, 0); kd(d0, "box", C.white, 0, h0 - 0.2, 0, 2*hx + 0.3, 0.3, 2*hz + 0.3);
    for(i = 0; i < ns; i++){ var s1 = { def:"wall" }; s1[f] = "glass"; var st = H.boxSt({ y0:y, h:h1, hx:hx - 0.05, hz:hz - 0.05, nx:2, nz:2, pw:0.75, mw:0.7, fl:i + 1, MT:MT, deck:"mdB", skin:s1, mat:"brick", wall:"bkw", dk:0.4, tp:c, td:c2, tw:c });
      st.panes.forEach(function(g1){ var L = 2*g1.half[0], hh = 2*g1.half[1]; onF(g1, "box", C.white, 0, hh/2 - 0.35, L, 0.7, 0.16); onF(g1, "box", C.white, 0, -hh/2 + 0.45, L, 0.9, 0.18); for(k = -1; k < 2; k++) onF(g1, "box", C.white, k*(L/2 - 0.1), 0, 0.16, hh, 0.16); onF(g1, "box", C.white, 0, hh*0.12, L, 0.12, 0.14); onF(g1, "ibox", C.leaf, 0, -hh/2 + 1.02, L*0.8, 0.28, 0.3); });
      st.walls.forEach(function(w, n){ var L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1]; onF(w, "box", C.white, 0, hh*0.47, L + 0.1, 0.24, 0.1);
        if(w.a1face.charAt(0) === "x"){ for(k = 0; k < 4; k++){ var a = sd*1.7 + i*2.3 + k*1.9 + n; disc(w, PAINT[(sd + k + i) % 6], Math.sin(a*2.1)*L*0.28, Math.cos(a*1.3)*hh*0.26, 0.5 + 0.35*((k + sd) % 3)); } onF(w, "box", PAINT[(sd + i + 2) % 6], L*0.2, -hh*0.1, 0.3, hh*0.55, 0.09); }   // paint splashes, a drip
        else onF(w, "box", C.glassD, 0, 0.2, Math.min(1.4, L*0.5), hh*0.45, 0.1); });
      y += h1; }
    // the attic: one light box under a slanted glass north-light
    var up = P.up === "x-" ? -1 : 1, at = mem("g7uShin", 0, y + rh*0.28, 0, 2*hx - 0.3, rh*0.56, 2*hz - 0.3, ns + 1, null, null, c), sl = Math.atan2(rh - 0.8, 2*hx), pl = Math.hypot(rh - 0.8, 2*hx) + 0.5;
    kq(at, "box", C.glass, 0, y + 0.8 + (rh - 0.8)/2, 0, pl, 0.16, 2*hz + 0.1, 0, 0, up*sl); for(k = 0; k < 5; k++) kq(at, "box", C.white, 0, y + 0.86 + (rh - 0.8)/2, -hz + 0.05 + k*(2*hz - 0.1)/4, pl + 0.06, 0.2, 0.14, 0, 0, up*sl);
    kd(at, "box", c, up*(hx - 0.1), y + rh/2, 0, 0.24, rh, 2*hz); kd(at, "box", c2, up*(hx - 0.1), y + rh + 0.1, 0, 0.5, 0.3, 2*hz + 0.3); kd(at, "box", c, 0, y + 0.45, 0, 2*hx, 0.9, 2*hz);
    for(k = 0; k < 7; k++){ var sx = -hx + (k + 0.5)*2*hx/7, hk = 0.75 + (rh - 0.8)*(k + 0.5)/7; [-1, 1].forEach(function(e){ kd(at, "box", c, up*sx, y + hk/2, e*(hz - 0.12), 2*hx/7 + 0.01, hk, 0.22); }); }   // the end gables follow the slope
    var DF = {}; for(k = n0; k < blocks.length; k++){ var b = blocks[k]; if(b.anchor) continue; b.bg = P.bg; if(b.key === "bk" || b.key === "bkw") b.def = DF[b.key] = DF[b.key] || Object.assign({}, b.def, { bond:"concrete", shatter:P.snap || b.def.shatter }); }
    return { w:2*hx + 1, d:2*hz + 1 };
  };
})();
