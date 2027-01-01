// K61-market.js (U-301, L61): g7uMarket61 = a small market house with a two-tier steep roof. Ground storey: an open stall front (P.front =
// z+ | z-) with a striped awning and crates, real walls on the three other faces; above it a skirt roof all round; upper storeys with
// half-timber (wood) or brick walls; a steep saddle roof, ridge along z. P.mat = "wood" | "brick". P.bell = a little bell turret (the row head).
// Members: 6 ground posts (2 x 3) + 4 walls + deck, 9 per upper storey, 3 roof slabs. Ridge along z: every house shows its gable to the lane.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K61: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
    kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  var C = { white:0xFFF7E6, beam:0x7A4A2A, beamD:0x5C3720, stone:0xCDBFA6, glass:0x4E6472, lit:0xFFE0A0, leaf:0x6E9E5A, crate:0xC98B4B, gold:0xFFC94D,
    fruit:[0xE8503A, 0xF6B232, 0x7DB249, 0xF08A3C] };
  V5_PARTS.g7uMarket61 = function(P){
    var n0 = blocks.length, hx = P.hx || 2.0, hz = P.hz || 2.3, h0 = P.h0 || 4.6, h1 = P.h1 || 4.2, ns = P.ns || 1, rh = P.rh || 5.0, wood = P.mat !== "brick", MT = api.mat(wood ? "wood" : "brick");
    var tw = P.tw || (wood ? 0xF3E2BC : 0xD9805C), tp = P.tp || (wood ? 0x9A6236 : 0xF1E4CC), rf = P.rf || 0xC4553B, rfD = P.rfD || 0x9E4430, aw = P.awn || 0x4FA37A, f = P.front || "z+", fs = f === "z-" ? -1 : 1, k, i, y = h0;
    var deck = wood ? "mdW" : "mdB", wall = wood ? "wwall" : "bkw", mat = wood ? "wood" : "brick";
    // the ground slab lies between the posts; every post stands on its own small stone pad (the only thing that holds it down), so a pushed house goes over whole
    var pw = P.pw || 0.85, mw = P.mw || 0.7, gz = P.gz || 3, pad = P.pad || 0.3, j;
    var base = addBlock(0, -0.25, 0, 2*hx - 2*pw - 0.1, 0.5, 2*hz - 2*pw - 0.1, "base", {anchor:true}); kd(base, "box", C.stone, 0, 0.09, 0, 2*hx + 0.3, 0.18, 2*hz + 0.4);
    for(k = 0; k < 2; k++) for(j = 0; j < gz; j++){ var cw = j === 0 || j === gz - 1 ? pw : mw; addBlock((k ? 1 : -1)*(hx - cw/2), -0.25, j === 0 ? -hz + cw/2 : j === gz - 1 ? hz - cw/2 : 0, pad, 0.5, pad, "base", {anchor:true}); }
    // ground storey: 2 x 3 posts, the lane side open
    var sk = { def:"wall" }; sk[f] = "open";
    var g0 = H.boxSt({ y0:0, h:h0, hx:hx, hz:hz, nx:2, nz:gz, pw:pw, mw:mw, fl:0, MT:MT, deck:deck, skin:sk, mat:mat, wall:wall, dk:0.4, tp:tp, td:C.beam, tw:tw });
    g0.piers.forEach(function(p){ kd(p, "box", C.stone, p.spawn.x, 0.4, p.spawn.z, 2*p.half[0] + 0.14, 0.44, 2*p.half[2] + 0.14); });
    g0.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]); if(wood) onF(w, "box", tw, 0, 0.2, L + 0.02, 2*w.half[1] - 0.5, 0.05); onF(w, "box", C.beam, 0, w.half[1] - 0.2, L + 0.1, 0.24, 0.08); onF(w, "box", C.stone, 0, -w.half[1] + 0.35, L + 0.1, 0.6, 0.1);
      if(L > 1.0) onF(w, "box", C.glass, 0, 0.35, Math.min(1.0, L*0.55), 1.2, 0.1); });
    // stall: striped awning, counter, crates of fruit (the counter rides the ground slab, the awning rides the deck)
    var d0 = g0.decks[0]; for(k = 0; k < 6; k++) kq(d0, "box", k % 2 ? C.white : aw, -hx + 0.1 + (k + 0.5)*(2*hx - 0.2)/6, h0 - 1.15, fs*(hz + 0.75), (2*hx - 0.2)/6, 0.12, 1.8, 0, fs*0.42, 0);
    kd(base, "box", C.crate, 0, 0.62, fs*(hz - 0.1), 2*hx - 2.1, 0.9, 0.8);
    for(k = 0; k < 3; k++){ kd(base, "box", C.beam, (k - 1)*0.62, 1.16, fs*(hz + 0.02), 0.56, 0.26, 0.7); kd(base, "ibush", C.fruit[(k + (P.seed || 0)) % 4], (k - 1)*0.62, 1.34, fs*(hz + 0.02), 0.5, 0.34, 0.6); }
    // the skirt roof over the ground storey (decor on the deck)
    var so = 0.55, sh = 0.9, sa = Math.atan2(sh, so + 0.3), sl = Math.hypot(sh, so + 0.3);
    [-1, 1].forEach(function(s){ kq(d0, "box", rf, s*(hx + so/2 - 0.1), h0 + 0.18, 0, sl + 0.1, 0.16, 2*hz + 2*so, 0, 0, -s*sa); kq(d0, "box", rf, 0, h0 + 0.18, s*(hz + so/2 - 0.1), 2*hx + 2*so, 0.16, sl + 0.1, 0, s*sa, 0); });
    // upper storeys
    for(i = 0; i < ns; i++){ var st = H.boxSt({ y0:y, h:h1, hx:hx - 0.1, hz:hz - 0.1, nx:2, nz:2, pw:0.7, mw:0.6, fl:i + 1, MT:MT, deck:deck, skin:"wall", mat:mat, wall:wall, dk:0.4, tp:tp, td:C.beam, tw:tw });
      st.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], X = w.a1face.charAt(0) === "x";
        if(wood){ onF(w, "box", tw, 0, 0, L + 0.04, hh, 0.05); onF(w, "box", C.beam, 0, hh*0.46, L + 0.1, 0.22, 0.09); onF(w, "box", C.beam, 0, -hh*0.46, L + 0.1, 0.22, 0.09); onF(w, "box", C.beam, 0, -hh*0.16, L + 0.1, 0.16, 0.08);
          [-1, 1].forEach(function(s){ onF(w, "box", C.beam, s*L*0.30, 0, 0.16, hh, 0.08); }); }
        else { onF(w, "box", C.white, 0, hh*0.46, L + 0.1, 0.26, 0.1); [-1, 1].forEach(function(s){ for(k = 0; k < 4; k++) onF(w, "ibox", C.white, s*(L/2 - 0.16), -hh*0.36 + k*hh*0.24, 0.3, hh*0.11, 0.08); }); }
        onF(w, "box", C.white, 0, hh*0.12, Math.min(1.3, L*0.5) + 0.2, hh*0.40 + 0.2, 0.1); onF(w, "box", (i + (P.seed || 0) + (X ? 1 : 0)) % 3 ? C.glass : C.lit, 0, hh*0.12, Math.min(1.3, L*0.5), hh*0.40, 0.13);
        onF(w, "ibox", C.white, 0, hh*0.12, 0.08, hh*0.40, 0.16); onF(w, "ibox", C.leaf, 0, -hh*0.12, Math.min(1.3, L*0.5) + 0.2, 0.3, 0.3); });
      y += h1; }
    // the steep roof: 3 light slabs stacked to the ridge (ridge along z), tiled planes and gable boards drawn on them
    var w0 = 2*hx + 0.5, l0 = 2*hz + 0.3, dh = rh/3, rs = [];
    for(k = 0; k < 3; k++) rs.push(mem("g7uShin", 0, y + dh*(k + 0.5), 0, Math.max(0.8, w0*(1 - k/3)*0.86), dh, l0 - 0.3*k, ns + 1, null, null, tw));
    var ra = Math.atan2(rh, w0/2), rl = Math.hypot(rh, w0/2) + 0.5;
    [-1, 1].forEach(function(s){ kq(rs[1], "box", rf, s*(w0/4 + 0.04), y + rh/2 + 0.14, 0, rl, 0.22, l0 + 0.7, 0, 0, -s*ra);
      for(k = 1; k < 5; k++) kq(rs[1], "ibox", rfD, s*(w0/4 + 0.13 + (k - 2.5)*(w0/2)/5), y + rh/2 + 0.2 - (k - 2.5)*rh/5, 0, 0.14, 0.16, l0 + 0.74, 0, 0, -s*ra);   // tile courses
      [-1, 1].forEach(function(e){ kq(rs[1], "box", C.white, s*(w0/4 + 0.02), y + rh/2 + 0.02, e*(l0/2 + 0.3), rl, 0.34, 0.14, 0, 0, -s*ra); }); });                        // barge boards
    kd(rs[2], "box", rfD, 0, y + rh + 0.2, 0, 0.5, 0.3, l0 + 0.8);
    kd(rs[0], "box", C.white, 0, y + rh*0.28, fs*(l0/2 + 0.02), 1.1, 1.3, 0.12); kd(rs[0], "lit", C.lit, 0, y + rh*0.28, fs*(l0/2 + 0.07), 0.8, 1.0, 0.1);               // gable window
    if(P.bell){ var bt = rs[2]; kd(bt, "box", C.white, 0, y + rh + 0.6, 0, 1.5, 1.2, 1.5); [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ kd(bt, "box", tp, q[0]*0.6, y + rh + 1.9, q[1]*0.6, 0.24, 1.5, 0.24); });
      kd(bt, "dome", C.gold, 0, y + rh + 1.9, 0, 0.9, 0.8, 0.9); kd(bt, "cone", rf, 0, y + rh + 3.5, 0, 2.2, 1.9, 2.2); kd(bt, "box", C.gold, 0, y + rh + 4.7, 0, 0.14, 0.7, 0.14); }
    else if(P.chim) { kd(rs[1], "box", 0xB5563C, hx*0.55, y + rh*0.75, -fs*hz*0.45, 0.7, rh*0.9, 0.7); kd(rs[1], "box", C.stone, hx*0.55, y + rh*1.2, -fs*hz*0.45, 0.9, 0.22, 0.9); }
    // one tied box above the pads (timber frame, or brick with ring beams): it falls as a whole. P.snap: timber posts and boards snap when rubble hits them
    // at that speed (m/s), so a falling house takes its neighbours' posts (set on EVERY timber member: the export keeps one definition per key)
    var DF = {}; for(k = n0; k < blocks.length; k++){ var b = blocks[k]; if(b.anchor) continue; b.bg = P.bg;
      if(b.def.bond === "masonry") b.def = DF[b.key] = DF[b.key] || Object.assign({}, b.def, { bond:"concrete" });
      else if(P.snap && (b.key === "wpost" || b.key === "wwall")) b.def = DF[b.key] = DF[b.key] || Object.assign({}, b.def, { shatter:P.snap }); }
    return { w:2*hx + 1, d:2*hz + 1 };
  };
})();
