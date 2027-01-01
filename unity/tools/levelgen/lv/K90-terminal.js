// K90-terminal.js (U-301, L90 Grand Terminal): g7uHeadTower90 = a station tower in cream stone and dark green steel: ground storey on concrete
// piers, a trunk, an open clock storey on four slim columns (P.log) and a heavy glass head with a clock on each side. g7uGrandHall90 = the
// great hall between the towers: thick piers in riveted green steel on the plaza side (b.hpK = P.fk), bare thin piers on the track side
// (P.rk), a deep concrete gallery deck and a glass barrel roof. g7uGoods90 = the brick goods store behind the tracks. g7uStation90 = plaza,
// tracks and the red drums (the web's "tank" prop) on the loading bay (decor on a base + P.drums). Base rule on the ground piers.
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K90: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, bar = H.bar;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] }, FS = ["x+", "z+", "x-", "z-"];
  var C = { stone:0xEADFC6, stoneL:0xF6EEDC, stoneD:0xB8A888, green:0x2F5B4C, greenL:0x4F8A73, glass:0x5A7871, glassL:0x86A89C, brass:0xD0A042, brassD:0x8F6A28, lit:0xFFDF9A, face:0xFFF6DF, dark:0x2C2A26, brick:0xA9563C, brickD:0x86412E, pave:0xD9CBAE, paveD:0xB7A684, rail:0x6B6660, sleeper:0x7A5A3E, leaf:0x6C9C58 };
  function onF(h, q, g, c, ex, ez, u, y, w, hh, t, off){ var n = FN[q], X = !!n[0], d = (X ? ex : ez) + (off || 0) + t/2; kd(h, g, c, X ? n[0]*d : u, y, X ? u : n[1]*d, X ? t : w, hh, X ? w : t); }
  function disc(h, q, g, c, ex, ez, u, y, D, t, off){ var n = FN[q], X = !!n[0], d = (X ? ex : ez) + (off || 0) + t/2; kd(h, g, c, X ? n[0]*d : u, y, X ? u : n[1]*d, D, t, D, X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0); }
  function bgSet(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = g; }
  function per(b){ return api.perTnt ? api.perTnt(b) : 260; }
  function drums(P){ (P.drums || []).forEach(function(q){ addBlock(q[0], (P.dh || 2.0)/2, q[1], P.dd || 1.5, P.dh || 2.0, P.dd || 1.5, "tank", {floor:0}); }); }

  V5_PARTS.g7uStation90 = function(P){ var b = addBlock(0, -0.25, 0, 3, 0.5, 3, "base", {anchor:true}), k; drums(P);
    (P.pave || []).forEach(function(q){ kd(b, "box", q[4] || C.pave, q[0], 0.03, q[1], q[2], 0.06, q[3]); });
    (P.tracks || []).forEach(function(q){ var n = Math.round(q[2]/1.3); kd(b, "box", C.paveD, q[0], 0.05, q[1], q[2], 0.1, 2.4); for(k = 0; k < n; k++) kd(b, "box", C.sleeper, q[0] - q[2]/2 + (k + 0.5)*q[2]/n, 0.12, q[1], 0.45, 0.1, 2.0); [-0.6, 0.6].forEach(function(u){ kd(b, "box", C.rail, q[0], 0.22, q[1] + u, q[2], 0.14, 0.14); }); });
    (P.lamps || []).forEach(function(q){ kd(b, "icyl", C.green, q[0], 1.6, q[1], 0.18, 3.2, 0.18); kd(b, "box", C.brass, q[0], 3.2, q[1], 1.1, 0.12, 0.12); [-0.5, 0.5].forEach(function(u){ kd(b, "lit", C.lit, q[0] + u, 2.95, q[1], 0.36, 0.4, 0.36); }); });
    (P.beds || []).forEach(function(q){ kd(b, "box", C.stoneD, q[0], 0.25, q[1], q[2], 0.5, q[3]); kd(b, "box", C.leaf, q[0], 0.62, q[1], q[2] - 0.5, 0.45, q[3] - 0.5); });
    return { w:4, d:4 }; };

  V5_PARTS.g7uHeadTower90 = function(P){
    var n0 = blocks.length, hx = P.hx || 3.8, hz = P.hz || hx, gh = P.gh || 8, H0 = P.h || 60, pw = P.pw || 1.5, dk = 1.0, ch = gh - dk, LG = P.log || { y:27, h:5.5 }, y = gh, i, j, k, f, cs, chp = P.chp || 8;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.0, 0.5, 2*hz + 1.0, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.1, 0, 2*hx + 0.9, 0.2, 2*hz + 0.9);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:3, nz:3, pw:pw, mw:P.mw || pw, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:"wall", dk:dk, th:0.35, tp:C.stone, td:C.stoneL, tw:C.stone });
    g.piers.forEach(function(p){ var w = 2*p.half[0], x = p.spawn.x, z = p.spawn.z; for(k = 0; k < 4; k++) kd(p, "box", k % 2 ? C.stoneL : C.stone, x, 0.45 + (k + 0.5)*(ch - 0.45)/4, z, w + 0.14, (ch - 0.45)/4 - 0.12, w + 0.14); kd(p, "box", C.green, x, 0.3, z, w + 0.3, 0.6, w + 0.3); });
    g.walls.forEach(function(w){ var q = w.a1face, X = q[0] === "x", n = FN[q], L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], x = w.spawn.x + n[0]*w.half[0], z = w.spawn.z + n[1]*w.half[2], put = function(gm, c, v, ww, h2, t, off){ kd(w, gm, c, x + n[0]*((off || 0) + t/2), v, z + n[1]*((off || 0) + t/2), X ? t : ww, h2, X ? ww : t); }; put("box", C.stone, hh/2, L, hh, 0.05); put("box", C.green, hh*0.44, L*0.78, hh*0.82, 0.1); put("lit", C.lit, hh*0.74, L*0.62, hh*0.16, 0.12, 0.02); put("box", C.glass, hh*0.4, L*0.62, hh*0.44, 0.12, 0.02); put("ibox", C.brass, hh*0.64, L*0.78, 0.14, 0.16, 0.02); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.stoneL, 0, gh - dk/2, 0, 2*hx + 0.6, dk, 2*hz + 0.6); kd(d, "box", C.brass, 0, gh - dk - 0.02, 0, 2*hx + 0.4, 0.16, 2*hz + 0.4); });
    function section(sx, sz, yy, h, fl, head){ cs = []; for(i = -1; i < 2; i += 2) for(j = -1; j < 2; j += 2){ var q0 = mem("g7uPtCore", i*sx/2, yy + h/2, j*sz/2, sx - 0.02, h - 0.02, sz - 0.02, fl, null, null, C.stone); q0.hp = q0.hp0 = q0.hp*chp; cs.push(q0); }
      kd(H.near(cs, 0, 0), "box", head ? C.glass : C.stone, 0, yy + h/2, 0, 2*sx, h, 2*sz); var nr = Math.max(1, Math.round(h/3.6));
      FS.forEach(function(q){ var X = q[0] === "x", n = FN[q], hw = X ? sz : sx, h1 = H.near(cs, n[0]*sx, n[1]*sz);
        [-1, 1].forEach(function(s){ onF(h1, q, "box", head ? C.green : C.stoneL, sx, sz, s*(hw - 0.5), yy + h/2, 1.05, h, 0.32, 0); });
        if(head){ for(k = -1; k < 2; k++) onF(h1, q, "ibox", C.greenL, sx, sz, k*hw*0.45, yy + h/2, 0.26, h, 0.22, 0); for(k = 0; k < nr; k++) onF(h1, q, "ibox", C.green, sx, sz, 0, yy + k*h/nr + 0.16, 2*hw - 0.6, 0.32, 0.18, 0); }
        else { for(k = -1; k < 2; k += 2) onF(h1, q, "box", C.glass, sx, sz, k*hw*0.36, yy + h/2, hw*0.42, h - 1.0, 0.08, 0); onF(h1, q, "ibox", C.stoneL, sx, sz, 0, yy + h/2, 0.5, h, 0.24, 0); for(k = 0; k < nr; k++) onF(h1, q, "ibox", C.green, sx, sz, 0, yy + (k + 0.1)*h/nr + 0.3, 2*hw - 1.6, 0.5, 0.14, 0); onF(h1, q, "lit", C.lit, sx, sz, ((fl + (X ? 1 : 0) + (P.seed || 0)) % 2 ? 1 : -1)*hw*0.36, yy + (((fl*2 + (X ? 1 : 0)) % nr) + 0.62)*h/nr, hw*0.36, h/nr*0.42, 0.1, 0.02); }
        onF(h1, q, "ibox", C.brass, sx, sz, 0, yy + h - 0.14, 2*hw + 0.3, 0.28, 0.36, 0); }); return cs; }
    var nt = P.nt || 2, sh = (LG.y - gh)/nt, lo; for(f = 0; f < nt; f++){ lo = section(hx - 0.2, hz - 0.2, y, sh, 1 + f, false); y += sh; }
    // the open clock storey: four slim steel-cased columns under the heavy head
    var uh = LG.uh || hx - 0.1, ld = LG.dk || 1.2, xg = H.boxSt({ y0:y, h:LG.h, hx:uh - 0.35, hz:uh - 0.35, nx:2, nz:2, pw:LG.pw || 1.1, mw:LG.pw || 1.1, fl:20, MT:api.mat("concrete"), mat:"concrete", skin:"open", dk:ld, tp:C.stoneL, td:C.stoneL });
    kd(H.near(lo, 0, 0), "box", C.stoneL, 0, y + 0.1, 0, 2*hx + 0.5, 0.3, 2*hz + 0.5);
    xg.piers.forEach(function(p){ p.hp = p.hp0 = per(p)*((LG.tnt || 1.5) - 1) + per(p)*0.6; var w = 2*p.half[0]; kd(p, "cyl", C.stoneL, p.spawn.x, p.spawn.y, p.spawn.z, w*1.25, LG.h - ld, w*1.25); [0.3, LG.h - ld - 0.3].forEach(function(v){ kd(p, "box", C.brass, p.spawn.x, y + v, p.spawn.z, w + 0.4, 0.5, w + 0.4); }); });
    xg.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.green, 0, y + LG.h - ld/2, 0, 2*uh + 0.5, ld, 2*uh + 0.5); kd(d, "box", C.brass, 0, y + LG.h - ld, 0, 2*uh + 0.7, 0.2, 2*uh + 0.7); });
    y += LG.h; var nh = P.nh || 2, hh = (H0 - y)/nh, top; for(f = 0; f < nh; f++){ top = section(uh, uh, y, hh, 21 + f, true); if(f === nh - 1) FS.forEach(function(q){ var n = FN[q], h1 = H.near(top, n[0]*uh, n[1]*uh), cy = y + hh - 3.9; disc(h1, q, "cyl", C.brass, uh, uh, 0, cy, 5.6, 0.3, 0.2); disc(h1, q, "cyl", C.face, uh, uh, 0, cy, 4.9, 0.16, 0.44); for(k = 0; k < 12; k += 3){ var a = k*Math.PI/6; onF(h1, q, "ibox", C.dark, uh, uh, Math.sin(a)*2.0, cy + Math.cos(a)*2.0, 0.24, 0.24, 0.1, 0.58); } onF(h1, q, "ibox", C.dark, uh, uh, 0.0, cy + 0.75, 0.2, 1.6, 0.1, 0.6); onF(h1, q, "ibox", C.dark, uh, uh, 0.5, cy, 1.15, 0.2, 0.1, 0.6); }); y += hh; }
    var t0 = H.near(top, 0, 0); kd(t0, "box", C.stoneL, 0, y + 0.3, 0, 2*uh + 1.0, 0.6, 2*uh + 1.0); kd(t0, "box", C.green, 0, y + 1.5, 0, 2*uh - 1.4, 1.9, 2*uh - 1.4); kd(t0, "box", C.brass, 0, y + 2.5, 0, 2*uh - 1.0, 0.3, 2*uh - 1.0); kd(t0, "cone", C.greenL, 0, y + 4.4, 0, 2*uh - 1.6, 3.6, 2*uh - 1.6); kd(t0, "lit", C.lit, 0, y + 6.3, 0, 0.9, 0.9, 0.9); kd(t0, "icyl", C.brass, 0, y + 7.8, 0, 0.16, 2.4, 0.16);
    bgSet(n0, P.bg0 || 900); return { w:2*hx + 2, d:2*hz + 2 };
  };

  V5_PARTS.g7uGrandHall90 = function(P){
    var n0 = blocks.length, hx = P.hx || 7, hz = P.hz || 5, gh = P.gh || 9, dk = P.dk || 1.2, ch = gh - dk, H0 = P.h || 17, pw = P.pw || 1.9, nx = P.nx || 4, i, k, y = gh;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.0, 0.5, 2*hz + 1.0, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.1, 0, 2*hx + 0.8, 0.2, 2*hz + 0.9);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:nx, nz:3, pw:pw, mw:pw, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:{ "z+":"glass", "z-":"open", "x+":"wall", "x-":"wall" }, dk:dk, th:0.4, tp:C.stone, td:C.stoneL, tw:C.stone });
    g.piers.forEach(function(p){ var w = 2*p.half[0], x = p.spawn.x, z = p.spawn.z, back = z < -hz + w; if(back){ p.hpK = P.rk || 0.5; kd(p, "box", C.stone, x, p.spawn.y, z, w + 0.02, ch, w + 0.02); kd(p, "box", C.stoneD, x, 0.35, z, w + 0.2, 0.7, w + 0.2); return; }
      if(P.fk) p.hpK = P.fk; kd(p, "box", C.green, x, p.spawn.y, z, w + 0.1, ch, w + 0.1); for(k = 0; k < 5; k++) kd(p, "ibox", k % 2 ? C.brass : C.greenL, x, 0.35 + k*(ch - 0.7)/4, z, w + 0.32, k % 2 ? 0.22 : 0.6, w + 0.32); });
    g.walls.forEach(function(w){ kd(w, "box", C.stone, w.spawn.x, w.spawn.y, w.spawn.z, 2*w.half[0] + 0.05, 2*w.half[1], 2*w.half[2]); });
    g.panes.forEach(function(w){ var L = 2*w.half[0], hh = 2*w.half[1]; [0.3, 0.62, 0.86].forEach(function(v){ kd(w, "ibox", C.green, w.spawn.x, hh*v, w.spawn.z, L, 0.16, 0.22); }); [-0.25, 0.25].forEach(function(u){ kd(w, "ibox", C.green, w.spawn.x + u*L, hh/2, w.spawn.z, 0.12, hh, 0.22); }); kd(w, "lit", C.lit, w.spawn.x, hh*0.94, w.spawn.z, L*0.9, 0.24, 0.16); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", C.stoneL, 0, gh - dk/2, 0, 2*hx + 0.5, dk, 2*hz + 0.7); kd(d, "box", C.green, 0, gh - dk, 0, 2*hx + 0.3, 0.24, 2*hz + 0.5); kd(d, "box", C.brass, 0, gh - 0.1, 0, 2*hx + 0.6, 0.2, 2*hz + 0.9); });
    // the barrel roof: two light bodies (left and right half) in a drum shape, steel ribs, glass between, a lit ridge
    var rh = H0 - gh, D = 2*hz - 0.3, yc = y + rh - D/2, hs = []; for(i = -1; i < 2; i += 2){ var b = mem(P.core || "g7uPtCore", i*hx/2, y + rh*0.42, 0, hx - 0.02, rh*0.84 - 0.02, D*0.72, 1, null, null, C.glass); b.hp = b.hp0 = b.hp*(P.chp || 3); hs.push(b); kd(b, "box", C.stone, i*hx/2, y + Math.max(0.3, yc - y)/2, 0, hx, Math.max(0.3, yc - y), D); kd(b, "cyl", C.glassL, i*hx/2, yc, 0, D, hx - 0.05, D, 0, 0, Math.PI/2); }
    for(k = 0; k <= 6; k++){ var x = -hx + 0.25 + k*(2*hx - 0.5)/6; kd(hs[x < 0 ? 0 : 1], "cyl", C.green, x, yc, 0, D + 0.5, 0.42, D + 0.5, 0, 0, Math.PI/2); }
    hs.forEach(function(b, m){ var s = m ? 1 : -1; kd(b, "box", C.brass, s*hx/2, yc + D/2 + 0.25, 0, hx, 0.3, 0.9); kd(b, "lit", C.lit, s*hx/2, yc + D/2 + 0.5, 0, hx - 0.6, 0.3, 0.5); [1, -1].forEach(function(t){ for(k = 1; k < 3; k++){ var a = k*Math.PI/7; kd(b, "ibox", C.green, s*hx/2, yc + Math.cos(a)*(D/2 + 0.06), t*Math.sin(a)*(D/2 + 0.06), hx, 0.16, 0.16); } }); });
    // the great arch window over the plaza door
    var fr = g.decks[0], q = "z+"; disc(fr, q, "cyl", C.stoneL, hx, hz, 0, gh - 0.3, 9.0, 0.5, -0.1); disc(fr, q, "cyl", C.green, hx, hz, 0, gh - 0.3, 8.0, 0.3, 0.3); disc(fr, q, "cyl", C.glassL, hx, hz, 0, gh - 0.3, 7.3, 0.2, 0.48); for(k = 0; k < 4; k++){ var a2 = k*Math.PI/4, n2 = 3.6; bar(fr, C.green, -Math.cos(a2)*n2, gh - 0.3 - Math.sin(a2)*n2, hz + 0.75, Math.cos(a2)*n2, gh - 0.3 + Math.sin(a2)*n2, hz + 0.75, 0.22); } disc(fr, q, "cyl", C.brass, hx, hz, 0, gh - 0.3, 2.6, 0.3, 0.7); disc(fr, q, "cyl", C.face, hx, hz, 0, gh - 0.3, 2.1, 0.16, 0.92); onF(fr, q, "ibox", C.dark, hx, hz, 0, gh + 0.05, 0.14, 0.8, 0.08, 1.08); onF(fr, q, "ibox", C.dark, hx, hz, 0.28, gh - 0.3, 0.6, 0.14, 0.08, 1.08);
    bgSet(n0, P.bg0 || 905); return { w:2*hx + 1, d:2*hz + 2 };
  };

  V5_PARTS.g7uGoods90 = function(P){
    var n0 = blocks.length, hx = P.hx || 6, hz = P.hz || 2.7, gh = P.gh || 6.5, H0 = P.h || 15.5, dk = 0.7, ch = gh - dk, y = gh, i, k, n = P.nx || 4;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.1, 0, 2*hx + 0.6, 0.2, 2*hz + 0.6);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:n, nz:2, pw:P.pw || 1.2, mw:P.pw || 1.2, fl:0, MT:api.mat("brick"), deck:"mdB", split:[2, 1], skin:"wall", mat:"brick", wall:"bkw", dk:dk, tp:C.brick, td:C.stone, tw:C.brick });
    g.piers.forEach(function(p){ var w = 2*p.half[0], x = p.spawn.x, z = p.spawn.z; kd(p, "box", C.brick, x, p.spawn.y, z, w + 0.05, ch, w + 0.05); kd(p, "box", C.stone, x, 0.35, z, w + 0.2, 0.7, w + 0.2); kd(p, "ibox", C.stone, x, ch - 0.25, z, w + 0.2, 0.4, w + 0.2); });
    g.walls.forEach(function(w, m){ var q = w.a1face, X = q[0] === "x", nn = FN[q], L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], x = w.spawn.x + nn[0]*w.half[0], z = w.spawn.z + nn[1]*w.half[2], put = function(gm, c, v, ww, h2, t, off){ kd(w, gm, c, x + nn[0]*((off || 0) + t/2), v, z + nn[1]*((off || 0) + t/2), X ? t : ww, h2, X ? ww : t); }; put("box", C.brick, hh/2, L, hh, 0.05); put("box", C.stone, hh*0.42, L*0.86, hh*0.84, 0.08); put("box", m % 2 ? C.green : C.greenL, hh*0.4, L*0.72, hh*0.76, 0.12); put("ibox", C.brass, hh*0.4, L*0.72, 0.16, 0.16); });
    g.decks.forEach(function(d){ kd(d, "box", C.stone, d.spawn.x, gh - dk/2, 0, 2*d.half[0] + 0.15, dk, 2*hz + 0.4); });
    var fh = H0 - gh - 1.6, tops = []; for(i = -1; i < 2; i += 2){ var b = mem(P.core || "g7uDoHead", i*hx/2, y + fh/2, 0, hx - 0.02, fh - 0.02, 2*hz - 0.02, 1, null, null, C.brick); tops.push(b); kd(b, "box", C.brick, i*hx/2, y + fh/2, 0, hx, fh, 2*hz); [1, -1].forEach(function(s){ for(k = 0; k < 3; k++){ var u = i*hx/2 + (k - 1)*hx*0.31; kd(b, "box", C.stone, u, y + fh*0.5, s*(hz + 0.05), 1.35, fh*0.66, 0.12); kd(b, (k + i) % 2 ? "lit" : "box", (k + i) % 2 ? C.lit : C.glass, u, y + fh*0.5, s*(hz + 0.1), 1.0, fh*0.56, 0.12); } kd(b, "ibox", C.stone, i*hx/2, y + fh - 0.2, s*(hz + 0.1), hx + 0.1, 0.4, 0.4); }); kd(b, "box", C.stone, i*(hx + 0.05), y + fh*0.5, 0, 0.12, fh*0.6, 1.4); kd(b, "box", C.glass, i*(hx + 0.1), y + fh*0.5, 0, 0.12, fh*0.5, 1.0); }
    y += fh; for(i = -1; i < 2; i += 2){ var r = mem("g7uShin", i*hx/2, y + 0.5, 0, hx - 0.1, 0.98, 2*hz*0.55, 2, null, null, C.green); kd(r, "prism", C.green, i*hx/2, y + 0.85, 0, hx + 0.1, 1.7, 2*hz + 0.5); kd(r, "box", C.brass, i*hx/2, y + 1.72, 0, hx + 0.1, 0.16, 0.3); kd(r, "box", C.greenL, i*hx/2, y + 1.9, 0, 1.6, 0.9, 1.4); }
    bgSet(n0, P.bg0 || 909); return { w:2*hx + 1, d:2*hz + 1 };
  };
})();
