// K99-pipes.js (U-301, L99): g7uPipe99 = a slim square steel and glass tower drawn as a bundle of organ pipes: four thick steel corner piers and closed
// lobby walls on the ground, steel posts, glass and steel decks above, three round pipes per face and storey, and a crown of pipes that
// steps up toward x- (P.up = -1) so that a row of towers reads as one rising line. Two neighbour corner piers and it falls that way.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K99: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
    kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  V5_PARTS.g7uPipe99 = function(P){
    var n0 = blocks.length, C = { pipe:P.c || 0xE9A857, pipeD:P.cD || 0xB9793A, trim:0xFBEFD8, stone:0x6E6560, stoneD:0x4C4643, glass:0x43565C, glassL:0x89A0A4, lit:0xFFE2A2, door:0x3A3331 };
    var hw = P.hw || 3.0, gh = P.gh || 6.4, hs = P.hs || 6.0, ns = P.ns || 4, pw = P.pw || 1.2, w1 = P.w1 || 0.85, dk = 0.5, up = P.up || -1, cl = P.cl || 0, seed = P.seed || 0, y = 0, f, k;
    var base = addBlock(0, -0.25, 0, 2*hw + 0.9, 0.5, 2*hw + 0.9, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.1, 0, 2*hw + 0.9, 0.2, 2*hw + 0.9);
    for(f = 0; f <= ns; f++){ var h = f ? hs : gh, hh = h - dk, w0 = f ? w1 : pw;
      var s = H.boxSt({ y0:y, h:h, hx:hw, hz:hw, nx:2, nz:2, xs:[-hw + w0/2, hw - w0/2], pw:w0, mw:w0, fl:f, MT:api.mat(f ? "steel" : P.gm || "steel"), deck:"mdS", skin:f ? "glass" : "open", mat:"steel", wall:"cpan", split:[1, 1], dk:dk });
      if(!f) ["z+", "z-", "x+", "x-"].forEach(function(F){ var n = FN[F], X = !!n[0], L = 2*hw - 2*pw - 0.04, w = mem("cpan", X ? n[0]*(hw - 0.2) : 0, (hh - 0.05)/2, X ? 0 : n[1]*(hw - 0.2), X ? 0.26 : L, hh - 0.05, X ? L : 0.26, 0); w.a1face = F; s.walls.push(w); });
      s.piers.forEach(function(p){ var sx = Math.sign(p.a1x), sz = Math.sign(p.a1z);
        if(!f){ var e = 0.05 + cl/2; kd(p, "box", C.stone, p.spawn.x + sx*e, y + hh/2, p.spawn.z + sz*e, pw + 0.16 + cl, hh, pw + 0.16 + cl); kd(p, "box", C.stoneD, p.spawn.x + sx*e, 0.55, p.spawn.z + sz*e, pw + 0.5 + cl, 1.1, pw + 0.5 + cl); kd(p, "box", C.trim, p.spawn.x + sx*e, hh - 0.3, p.spawn.z + sz*e, pw + 0.36 + cl, 0.5, pw + 0.36 + cl); if(cl) kd(p, "box", C.stoneD, p.spawn.x + sx*e, 2.9, p.spawn.z + sz*e, pw + 0.3 + cl, 0.3, pw + 0.3 + cl); return; }
        kd(p, "cyl", C.pipe, sx*(hw - 0.42), y + h/2, sz*(hw - 0.42), 1.04, h + 0.02, 1.04); kd(p, "box", C.pipeD, sx*(hw - 0.6), y + h/2, sz*(hw - 0.6), 0.9, h, 0.9); });
      s.walls.forEach(function(w){ var L = 2*Math.max(w.half[0], w.half[2]), i; onF(w, "box", C.stone, 0, 0, L, hh, 0.08); onF(w, "box", C.glass, 0, -hh*0.08, L*0.74, hh*0.72, 0.06, 0.08); onF(w, "box", C.lit, 0, hh*0.1, L*0.66, hh*0.24, 0.05, 0.12); for(i = 0; i < 4; i++) onF(w, "ibox", C.pipe, (i - 1.5)*L*0.245, -hh*0.08, 0.16, hh*0.72, 0.14, 0.1); onF(w, "box", C.pipe, 0, hh*0.37, L + 0.1, 0.5, 0.7, 0.06); });
      s.panes.forEach(function(p){ var L = 2*Math.max(p.half[0], p.half[2]), i; onF(p, "box", (f + seed) % 2 ? C.glass : C.glassL, 0, 0, L, hh, 0.03); if((f*3 + (p.a1face || "").charCodeAt(0) + seed) % 4 === 0) onF(p, "lit", C.lit, 0, -0.2, L*0.86, hh*0.5, 0.02, 0.04);
        for(i = -1; i <= 1; i++){ var n = FN[p.a1face], X = n && !!n[0]; if(!n) break; var u = i*L/3.1; kd(p, "cyl", i ? C.pipe : C.trim, X ? n[0]*(hw - 0.06) : u, y + h/2 - 0.02, X ? u : n[1]*(hw - 0.06), 0.56, h + 0.02, 0.56); } });
      s.decks.forEach(function(d){ kd(d, "box", f ? C.pipeD : C.trim, 0, y + h - 0.25, 0, 2*hw + (f ? 0.06 : 0.5), f ? 0.3 : 0.7, 2*hw + (f ? 0.06 : 0.5)); });
      y += h; }
    // the crown: rows of pipes stepping up toward the next tower
    var rb = mem("g7uShin", 0, y + 0.45, 0, 2*hw - 1.6, 0.9, 2*hw - 1.6, ns + 1, null, null, C.stoneD); kd(rb, "box", C.stoneD, 0, y + 0.3, 0, 2*hw - 0.5, 0.6, 2*hw - 0.5); kd(rb, "box", C.pipeD, 0, y + 0.95, 0, 2*hw - 1.5, 0.12, 2*hw - 1.5);
    for(k = 0; k < 5; k++) [-1, 0, 1, 2, -2].forEach(function(j){ var hc = 1.4 + k*(P.step || 0.85) + (Math.abs(j) === 2 ? 0 : 0.35), d = 1.04; if(k > 0 && k < 4 && Math.abs(j) < 2) return; kd(rb, "cyl", (k + j + 10) % 2 ? C.pipe : C.trim, up*(k - 2)*(hw - 0.5)/2, y + hc/2, j*(hw - 0.5)/2, d, hc, d); kd(rb, "cyl", C.door, up*(k - 2)*(hw - 0.5)/2, y + hc + 0.02, j*(hw - 0.5)/2, d*0.62, 0.05, d*0.62); });
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    return { w:2*hw + 1, d:2*hw + 1 };
  };
})();
