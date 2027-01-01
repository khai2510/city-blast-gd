// K96-gardens.js (U-301, L96): two stacked parts of one office block. g7uPlinth96 = the lower part: P.ns solid storeys on thick piers; the roof
// slab is P.dkt thick and P.dkh times as strong (a stack on one garden column must not blow the slab it stands on).
// g7uGardens96 = the upper part, starting on the plinth's roof (P.y0, floor number P.fl0): an open garden storey on slim round-looking
// columns under a deck in P.gp pieces (1 = it still stands with one column gone; P.gk = its strength), then P.ns office storeys with deep
// planted balconies (the floor plates reach P.ov past the columns: heavy). Same body group as the plinth.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K96: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, mem = H.mem;
  var C = { wall:0xF0E9DB, wallD:0xD5CBB8, stone:0xB7A78F, stoneD:0x8C7D68, glass:0x4A6068, glassL:0x8BA5AB, lit:0xFFE2A6, pot:0xC9825A, potD:0xA9663F, g:[0x5E9A4B, 0x77B05E, 0x93C476], fl:[0xF2A0B5, 0xF6C85F, 0xFFF4E2], dark:0x3E4A45 };
  function grid(n, h, w){ var a = [], i; for(i = 0; i < n; i++) a.push(-h + w/2 + i*(2*h - w)/(n - 1)); return a; }
  function walls(out, key, xs, zs, hx, hz, w, y, hh, f, t){ var i, s, b;                                     // panels between the piers on all four faces
    for(i = 0; i < xs.length - 1; i++) for(s = -1; s <= 1; s += 2){ var a = xs[i] + w/2 + 0.02, e = xs[i + 1] - w/2 - 0.02; b = mem(key, (a + e)/2, y + hh/2 - 0.02, s*(hz - t/2 - 0.02), e - a, hh - 0.05, t, f); b.a1face = s > 0 ? "z+" : "z-"; out.push(b); }
    for(i = 0; i < zs.length - 1; i++) for(s = -1; s <= 1; s += 2){ var a2 = zs[i] + w/2 + 0.02, e2 = zs[i + 1] - w/2 - 0.02; b = mem(key, s*(hx - t/2 - 0.02), y + hh/2 - 0.02, (a2 + e2)/2, t, hh - 0.05, e2 - a2, f); b.a1face = s > 0 ? "x+" : "x-"; out.push(b); } }
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
  function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face], X = !!n[0], d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2; kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
  function rim(xs, zs){ var out = []; xs.forEach(function(x, i){ zs.forEach(function(z, j){ if(i > 0 && i < xs.length - 1 && j > 0 && j < zs.length - 1) return; out.push([x, z]); }); }); return out; }
  function plates(key, y, dk, hx, hz, f, nx){ var out = [], i, w = 2*hx/nx; for(i = 0; i < nx; i++) out.push(mem(key, -hx + w*(i + 0.5), y + dk/2, 0, w - 0.02, dk, 2*hz, f)); return out; }
  V5_PARTS.g7uPlinth96 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, h = P.h || 5.2, ns = P.ns || 3, nx = P.nx || 3, nz = P.nz || 2, pw = P.pw || 1.5, dk = 0.6, y = 0, f, k;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.6, 0.5, 2*hz + 1.6, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.1, 0, 2*hx + 1.6, 0.2, 2*hz + 1.6);
    for(f = 0; f < ns; f++){ var top = f === ns - 1, dq = top && P.dkt ? P.dkt : dk, hh = h - dq, w = f ? pw - 0.1 : pw, xs = grid(nx, hx, w), zs = grid(nz, hz, w), W = [];
      rim(xs, zs).forEach(function(q){ var p = mem("concrete", q[0], y + hh/2, q[1], w, hh, w, f), sx = Math.sign(Math.round(q[0]*9)), sz = Math.sign(Math.round(q[1]*9)); if(f) p.hpK = P.hk || 5; kd(p, "box", f ? C.wall : C.stone, q[0] + sx*0.06, y + hh/2, q[1] + sz*0.06, w + 0.16, hh, w + 0.16); if(!f){ kd(p, "box", C.stoneD, q[0] + sx*0.08, 0.45, q[1] + sz*0.08, w + 0.5, 0.9, w + 0.5); kd(p, "box", C.stoneD, q[0] + sx*0.08, hh - 0.3, q[1] + sz*0.08, w + 0.4, 0.4, w + 0.4); } });
      walls(W, "cpan", xs, zs, hx, hz, w, y, hh, f, 0.26);
      W.forEach(function(b){ var L = 2*Math.max(b.half[0], b.half[2]), m = Math.max(2, Math.round(L/1.5)), i; onF(b, "box", f ? C.wall : C.stone, 0, 0, L, hh, 0.06); onF(b, "box", C.glass, 0, f ? 0.15 : -0.2, L - 0.5, f ? hh*0.56 : hh*0.72, 0.06, 0.04); if((f*2 + Math.round(b.spawn.x + b.spawn.z) + 50) % 3 === 0) onF(b, "lit", C.lit, 0, 0.1, L*0.5, hh*0.4, 0.03, 0.09); for(i = 1; i < m; i++) onF(b, "ibox", f ? C.wall : C.stoneD, -L/2 + i*L/m, 0, f ? 0.3 : 0.14, hh - 0.2, 0.14, 0.05); if(f) onF(b, "box", C.wallD, 0, -hh/2 + 0.35, L + 0.1, 0.4, 0.2); });
      plates("mdC", y + hh, dq, hx, hz, f, 2).forEach(function(d){ d.hpK = top && P.dkh ? P.dkh : P.dkp || 2.4; kd(d, "box", top ? C.stone : C.wallD, d.spawn.x, y + h - dq/2, 0, 2*d.half[0] + 0.3, dq + 0.04, 2*hz + 0.5); if(f === ns - 1) kd(d, "box", C.g[1], d.spawn.x, y + h + 0.05, 0, 2*d.half[0] - 0.3, 0.12, 2*hz - 0.3); });
      y += h; }
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    return { w:2*hx + 2, d:2*hz + 2 };
  };
  V5_PARTS.g7uGardens96 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, gs = P.gs || 5.4, h = P.h || 5.0, ns = P.ns || 8, nx = P.nx || 3, nz = P.nz || 2, ov = P.ov || 1.5, dk = P.dk || 0.6, y = P.y0, f = P.fl0, k, s, i, cw = P.cw || 0.9;
    var hh = gs - dk, xs = grid(nx, hx, cw), zs = grid(nz, hz, cw), OX = hx + ov, OZ = hz + ov;
    function greens(d, yt, lush){ var x0 = d.spawn.x - d.half[0], W = 2*d.half[0], one = d.half[0] > OX*0.75, m = one ? 8 : 4, ends = one ? [1, -1] : [d.spawn.x > 0 ? 1 : -1];                // planters along the plate's outer edges, plants spilling over
      [1, -1].forEach(function(s){ kd(d, "box", C.pot, d.spawn.x, yt + 0.3, s*(OZ - 0.3), W - 0.1, 0.62, 0.62); for(i = 0; i < m; i++){ kd(d, "ibush", C.g[(i + f) % 3], x0 + (i + 0.5)*W/m, yt + 0.85, s*(OZ - 0.32), W/m + 0.1, 0.9 + ((i*7 + f*3) % 4)*0.16, 0.95); if((i + f) % 2) kd(d, "ibush", C.g[(i + f + 1) % 3], x0 + (i + 0.5)*W/m, yt - 0.35, s*(OZ + 0.1), 0.8*W/m, 1.3, 0.42); if(lush && (i + f) % 3 === 0) kd(d, "ibush", C.fl[(i + f) % 3], x0 + (i + 0.6)*W/m, yt + 1.22, s*(OZ - 0.25), 0.55, 0.4, 0.55); } });
      ends.forEach(function(out){ kd(d, "box", C.pot, out*(OX - 0.3), yt + 0.3, 0, 0.62, 0.62, 2*OZ - 1.2); for(i = 0; i < 4; i++){ kd(d, "ibush", C.g[(i + f + 1) % 3], out*(OX - 0.32), yt + 0.85, -OZ + (i + 0.5)*OZ/2, 0.95, 0.9 + ((i*5 + f) % 4)*0.16, OZ/2 + 0.1); if((i + f) % 2 === 0) kd(d, "ibush", C.g[(i + f) % 3], out*(OX + 0.1), yt - 0.35, -OZ + (i + 0.5)*OZ/2, 0.42, 1.3, OZ/2.6); } }); }
    // the open garden storey
    rim(xs, zs).forEach(function(q){ var p = mem("concrete", q[0], y + hh/2, q[1], cw, hh, cw, f); kd(p, "cyl", C.wall, q[0], y + hh/2, q[1], cw*1.45, hh, cw*1.45); kd(p, "cyl", C.stone, q[0], y + 0.3, q[1], cw*1.9, 0.6, cw*1.9); kd(p, "ibush", C.g[Math.abs(Math.round(q[0] + q[1])) % 3], q[0]*0.72, y + 0.9, q[1]*0.72, 1.3, 1.5, 1.3); });
    plates("mdC", y + hh, dk, OX, OZ, f, P.gp || 2).forEach(function(d){ if(P.gk) d.hpK = P.gk; kd(d, "box", C.wallD, d.spawn.x, y + gs - 0.3, 0, 2*d.half[0] + 0.02, 0.62, 2*OZ + 0.06); greens(d, y + gs, true); });
    y += gs; f++;
    for(k = 0; k < ns; k++, f++){ var top = k === ns - 1, h2 = h - dk, W = [], x2 = grid(nx, hx, 0.9), z2 = grid(nz, hz, 0.9);
      rim(x2, z2).forEach(function(q){ var p = mem("concrete", q[0], y + h2/2, q[1], 0.9, h2, 0.9, f); kd(p, "box", C.wall, q[0], y + h2/2, q[1], 1.0, h2, 1.0); });
      walls(W, "mglass", x2, z2, hx, hz, 0.9, y, h2, f, 0.1);
      W.forEach(function(b){ var L = 2*Math.max(b.half[0], b.half[2]), i, m = Math.max(2, Math.round(L/1.7)); onF(b, "box", (k + (P.seed || 0)) % 2 ? C.glass : C.glassL, 0, 0, L, h2, 0.03); if((k*3 + Math.round(b.spawn.x - b.spawn.z) + 60 + (P.seed || 0)) % 4 === 0) onF(b, "lit", C.lit, 0, -0.1, L*0.6, h2*0.6, 0.02, 0.04); for(i = 1; i < m; i++) onF(b, "ibox", C.wall, -L/2 + i*L/m, 0, 0.12, h2, 0.1, 0.01); });
      plates("mdC", y + h2, dk, top ? hx + 0.4 : OX, top ? hz + 0.4 : OZ, f, 2).forEach(function(d){ kd(d, "box", C.wall, d.spawn.x, y + h - 0.3, 0, 2*d.half[0] + 0.02, 0.62, 2*d.half[2] + 0.06); if(!top) greens(d, y + h, k % 2 === 0); });
      y += h; }
    var rb = mem("g7uShin", 0, y + 0.4, 0, 2*hx - 2.0, 0.8, 2*hz - 2.0, f, null, null, C.stoneD); kd(rb, "box", C.wallD, 0, y + 0.5, 0, 2*hx + 0.6, 1.0, 2*hz + 0.6); kd(rb, "box", C.g[1], 0, y + 1.02, 0, 2*hx, 0.1, 2*hz); for(i = 0; i < 7; i++) kd(rb, "ibush", C.g[i % 3], -hx*0.75 + i*hx*0.25, y + 1.8, (i % 2 ? 1 : -1)*hz*0.45, 1.9, 1.9 + (i % 3)*0.5, 1.9);
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg;
    return { w:2*OX + 1, d:2*OZ + 1 };
  };
})();
