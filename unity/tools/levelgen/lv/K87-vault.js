// K87-vault.js (U-301, L87 Vault House): g7uVault87 = a concrete shell in P.ns sections over an open ground storey.
// As the vault (P.st = the steel faces): a squat block; those faces are steel plate over thick steel-clad piers (b.hpK: each needs a full
// stack), P.door carries the round vault door; the other faces, hidden behind the two screening buildings, are bare concrete piers and
// glass with the steel core inside. P.plain = the 60 m bank tower in the same dress, all four sides bare piers and glass.
// g7uGuard87 = the front block: a heavy rusticated concrete slab; P.sk = its back row is steel-clad (b.hpK), P.prop = a steel leg outside each back
// corner. g7uForecourt87 = paving (decor).
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K87: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem, kq = H.kq, bar = H.bar;
  var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] }, FS = ["x+", "z+", "x-", "z-"];
  var C = { conc:0xCDC6B8, concL:0xE6E0D2, concD:0x9A9386, steel:0x59646C, steelD:0x373F46, steelL:0x8B979F, rivet:0xAEB8BE, brass:0xC99A3C, brassD:0x96702A, glass:0x49605E, lit:0xFFDE98, pave:0xC9BEA8, paveD:0xA99D86, green:0x6A9556 };
  function onF(h, q, g, c, ex, ez, u, y, w, hh, t, off){ var n = FN[q], X = !!n[0], d = (X ? ex : ez) + (off || 0) + t/2; kd(h, g, c, X ? n[0]*d : u, y, X ? u : n[1]*d, X ? t : w, hh, X ? w : t); }
  function disc(h, q, c, ex, ez, u, y, D, t, off){ var n = FN[q], X = !!n[0], d = (X ? ex : ez) + (off || 0) + t/2; kd(h, "cyl", c, X ? n[0]*d : u, y, X ? u : n[1]*d, D, t, D, X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0); }
  V5_PARTS.g7uForecourt87 = function(P){ var b = addBlock(0, -0.25, 0, 3, 0.5, 3, "base", {anchor:true}); (P.pave || []).forEach(function(q){ kd(b, "box", q[4] || C.pave, q[0], 0.03, q[1], q[2], 0.06, q[3]); }); (P.posts || []).forEach(function(q){ kd(b, "cyl", C.steelD, q[0], 0.5, q[1], 0.5, 1.0, 0.5); kd(b, "cyl", C.brass, q[0], 1.05, q[1], 0.6, 0.16, 0.6); });
    (P.beds || []).forEach(function(q){ kd(b, "box", C.concD, q[0], 0.25, q[1], q[2], 0.5, q[3]); kd(b, "box", C.green, q[0], 0.65, q[1], q[2] - 0.5, 0.5, q[3] - 0.5); }); return { w:4, d:4 }; };

  V5_PARTS.g7uVault87 = function(P){
    var n0 = blocks.length, hx = P.hx || 5.0, hz = P.hz || 4.6, gh = P.gh || 9, H0 = P.h || 58, ns = P.ns || 5, pw = P.pw || 1.7, dk = 1.2, ch = gh - dk, y = gh, i, j, k, f, cs, cc = P.c || C.conc, cl = P.cl || C.concL, SF = P.plain ? [] : (P.st || ["x+", "x-"]), skin = {};
    FS.forEach(function(q){ skin[q] = SF.indexOf(q) >= 0 ? "wall" : "glass"; });
    var BN = P.bare ? FN[P.bare] : null;   // P.bare = the one face whose piers stay bare concrete, its corner piers too
    function onSteel(x, z, w){ if(BN && (BN[0] ? BN[0]*x > hx - w - 0.05 : BN[1]*z > hz - w - 0.05)) return false; return SF.some(function(q){ var n = FN[q]; return n[0] ? n[0]*x > hx - w - 0.05 : n[1]*z > hz - w - 0.05; }); }
    var base = addBlock(0, -0.25, 0, 2*hx + 1.2, 0.5, 2*hz + 1.2, "base", {anchor:true}); kd(base, "box", C.concD, 0, 0.12, 0, 2*hx + 1.1, 0.24, 2*hz + 1.1);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:P.nx || 4, nz:P.nz || 3, pw:pw, mw:P.mw || 1.35, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:skin, dk:dk, th:0.5, tp:cl, td:cl, tw:C.steel });
    g.piers.forEach(function(p){ var w = 2*p.half[0], x = p.spawn.x, z = p.spawn.z, st = onSteel(x, z, w); if(st){ p.hpK = P.hpK || 2.1; kd(p, "box", C.steel, x, p.spawn.y, z, w + 0.1, ch, w + 0.1); for(k = 0; k < 5; k++) kd(p, "ibox", k % 2 ? C.steelL : C.steelD, x, 0.4 + k*(ch - 0.8)/4, z, w + 0.34, 0.5, w + 0.34); }
      else { kd(p, "box", cl, x, p.spawn.y, z, w + 0.05, ch, w + 0.05); kd(p, "box", C.concD, x, 0.3, z, w + 0.24, 0.6, w + 0.24); } });
    g.walls.forEach(function(w){ var q = w.a1face, n = FN[q], X = !!n[0], L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], x = w.spawn.x + n[0]*w.half[0], z = w.spawn.z + n[1]*w.half[2]; w.hp = w.hp0 = w.hp*(P.wk || 3);
      function put(g, c, u, v, ww, h2, t, off){ kd(w, g, c, x + n[0]*(off || 0) + (X ? 0 : u), v, z + n[1]*(off || 0) + (X ? u : 0), X ? t : ww, h2, X ? ww : t); }
      put("box", C.steel, 0, hh/2, L, hh, 0.06, 0.03); [0.06, 0.36, 0.66, 0.95].forEach(function(v){ put("ibox", C.steelD, 0, hh*v, L, 0.34, 0.2, 0.1); }); [-0.36, 0.36].forEach(function(u){ put("ibox", C.steelL, u*L, hh/2, 0.22, hh, 0.2, 0.1); }); });
    // the round vault door in the middle of a steel x face (on the middle pier)
    g.piers.forEach(function(p){ if(Math.abs(p.spawn.z) > 0.1 || Math.abs(p.spawn.x) < hx - 2.2) return; var q = p.spawn.x > 0 ? "x+" : "x-"; if(SF.indexOf(q) < 0) return; disc(p, q, C.steelD, hx, hz, 0, ch*0.5, 5.6, 0.3, 0.14); disc(p, q, C.steelL, hx, hz, 0, ch*0.5, 4.9, 0.34, 0.2); disc(p, q, C.brass, hx, hz, 0, ch*0.5, 1.9, 0.3, 0.5); disc(p, q, C.steelD, hx, hz, 0, ch*0.5, 0.8, 0.3, 0.72);
      for(k = 0; k < 8; k++){ var a = k*Math.PI/4; onF(p, q, "ibox", C.rivet, hx, hz, Math.sin(a)*2.05, ch*0.5 + Math.cos(a)*2.05, 0.4, 0.4, 0.14, 0.5); if(k < 4) bar(p, C.brassD, (q === "x+" ? 1 : -1)*(hx + 0.95), ch*0.5 - Math.cos(a)*1.3, -Math.sin(a)*1.3, (q === "x+" ? 1 : -1)*(hx + 0.95), ch*0.5 + Math.cos(a)*1.3, Math.sin(a)*1.3, 0.16); } });
    g.panes.forEach(function(w){ var X = w.half[0] < w.half[2], L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1]; [0.3, 0.62, 0.9].forEach(function(v){ kd(w, "ibox", C.brassD, w.spawn.x, hh*v, w.spawn.z, X ? 0.2 : L, 0.12, X ? L : 0.2); }); kd(w, "ibox", C.brassD, w.spawn.x, hh/2, w.spawn.z, X ? 0.2 : 0.1, hh, X ? 0.1 : 0.2); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; kd(d, "box", cl, 0, gh - dk/2, 0, 2*hx + 0.5, dk, 2*hz + 0.5); });
    // the steel core seen through the glass: one light body dressed in plate (it goes with the base)
    if(!P.plain){ var co = mem("g7uPtCore", 0, ch/2, 0, 3.6, ch - 0.04, 3.0, 0, null, null, C.steel); kd(co, "box", C.steel, 0, ch/2, 0, 3.7, ch, 3.1); for(k = 0; k < 4; k++) kd(co, "box", C.steelL, 0, 0.9 + k*2.1, 0, 3.9, 0.4, 3.3); }
    // the concrete shell: heavy corner blocks, narrow slots with steel behind, a brass band per section
    var sh = (H0 - gh)/ns, e = [hx - 0.2, hz - 0.2];
    for(f = 0; f < ns; f++){ cs = []; for(i = -1; i < 2; i += 2) for(j = -1; j < 2; j += 2){ var q0 = mem("g7uPtCore", i*e[0]/2, y + sh/2, j*e[1]/2, e[0] - 0.02, sh - 0.02, e[1] - 0.02, 1 + f, null, null, cc); q0.hp = q0.hp0 = q0.hp*(P.chp || 8); cs.push(q0); }
      kd(H.near(cs, 0, 0), "box", cc, 0, y + sh/2, 0, 2*e[0], sh, 2*e[1]);
      FS.forEach(function(q){ var X = q[0] === "x", n = FN[q], hw = X ? e[1] : e[0], h1 = H.near(cs, n[0]*hx, n[1]*hz), ns2 = X ? 3 : 4, nr = Math.max(1, Math.round(sh/4.6));
        [-1, 1].forEach(function(s){ for(k = 0; k < nr*2; k++) onF(h1, q, "ibox", k % 2 ? cl : cc, e[0], e[1], s*(hw - 0.75), y + (k + 0.5)*sh/(nr*2), 1.6, sh/(nr*2) - 0.12, 0.3, 0); });
        for(i = 0; i < ns2; i++){ var u = (i - (ns2 - 1)/2)*(2*hw - 3.4)/ns2; onF(h1, q, "box", C.steelD, e[0], e[1], u, y + sh/2, 0.95, sh - 0.9, 0.08, 0); onF(h1, q, "box", C.steelL, e[0], e[1], u, y + sh/2, 0.24, sh - 0.9, 0.14, 0.04); if((i + f + (X ? 1 : 0)) % 3 === 0) onF(h1, q, "lit", C.lit, e[0], e[1], u, y + sh*0.62, 0.8, 1.3, 0.1, 0.06); onF(h1, q, "ibox", cl, e[0], e[1], u - (2*hw - 3.4)/ns2/2, y + sh/2, 0.4, sh, 0.34, 0); }
        onF(h1, q, "ibox", C.brass, e[0], e[1], 0, y + 0.22, 2*hw + 0.3, 0.4, 0.34, 0); });
      y += sh; }
    var top = H.near(cs, 0, 0); kd(top, "box", cl, 0, y + 0.5, 0, 2*hx + 0.9, 1.0, 2*hz + 0.9);
    if(P.plain){ kd(top, "box", cc, 0, y + 2.4, 0, 2*hx - 2.6, 2.8, 2*hz - 2.6); kd(top, "box", C.brass, 0, y + 3.95, 0, 2*hx - 2.2, 0.4, 2*hz - 2.2); kd(top, "box", C.steelD, 0, y + 4.6, 0, 2.2, 1.0, 2.2); kd(top, "icyl", C.steelD, 0, y + 7.2, 0, 0.18, 4.4, 0.18); }
    else { var D = 2*Math.min(hx, hz) - 1.6; kd(top, "cyl", C.steel, 0, y + 1.9, 0, D, 1.9, D); kd(top, "cyl", C.brass, 0, y + 2.95, 0, D + 0.3, 0.3, D + 0.3); kd(top, "cyl", C.steelL, 0, y + 3.6, 0, D - 1.6, 1.1, D - 1.6); kd(top, "cyl", C.steelD, 0, y + 4.3, 0, D - 4.0, 0.5, D - 4.0); }
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(s){ kd(H.near(cs, s[0]*hx, s[1]*hz), "box", cl, s[0]*(hx - 0.7), y + 1.7, s[1]*(hz - 0.7), 1.5, 1.6, 1.5); });
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg0 || 870; return { w:2*hx + 2, d:2*hz + 2 };
  };

  V5_PARTS.g7uGuard87 = function(P){
    var n0 = blocks.length, hx = P.hx || 5.0, hz = P.hz || 3.0, gh = P.gh || 6.5, H0 = P.h || 20, ns = P.ns || 2, pw = P.pw || 1.5, dk = 0.8, ch = gh - dk, y = gh, i, k, f, nx = P.nx || 3, cc = P.c || C.conc, cl = P.cl || C.concL;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.8, 0.5, 2*hz + 0.8, "base", {anchor:true}); kd(base, "box", C.concD, 0, 0.1, 0, 2*hx + 0.8, 0.2, 2*hz + 0.8);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:nx, nz:2, pw:pw, mw:pw, fl:0, MT:api.mat("concrete"), mat:"concrete", skin:"wall", dk:dk, th:0.4, split:[2, 1], tp:cc, td:cl, tw:cc });
    g.piers.forEach(function(p){ var w = 2*p.half[0], x = p.spawn.x, z = p.spawn.z; if(P.sk && z < 0){ p.hpK = P.sk; kd(p, "box", C.steel, x, p.spawn.y, z, w + 0.1, ch, w + 0.1); for(k = 0; k < 4; k++) kd(p, "ibox", k % 2 ? C.steelL : C.steelD, x, 0.4 + k*(ch - 0.8)/3, z, w + 0.32, 0.46, w + 0.32); return; }
      for(k = 0; k < 4; k++) kd(p, "box", k % 2 ? cl : cc, x, (k + 0.5)*ch/4, z, w + 0.16, ch/4 - 0.14, w + 0.16); });
    // P.prop: a steel leg outside each back corner. It widens the back of the footing, so a lost front corner always reads as "front" and the block
    // never goes over backward (base rule: a corner whose two offsets differ by less than a quarter follows the side its TNT sat on)
    if(P.prop) [-1, 1].forEach(function(s){ var px = s*(hx + 0.75), pz = -(hz - pw/2), q; addBlock(px, -0.25, pz, 1.7, 0.5, 2.3, "base", {anchor:true}); q = mem(api.mat("concrete").pier, px, ch/2, pz, 1.3, ch - 0.04, 1.7, 0); q.hpK = P.sk || 3;
      kd(q, "box", C.steel, px, ch/2, pz, 1.4, ch, 1.8); for(k = 0; k < 4; k++) kd(q, "ibox", k % 2 ? C.steelL : C.steelD, px, 0.4 + k*(ch - 0.8)/3, pz, 1.62, 0.46, 2.02); kd(q, "box", C.steelD, px, 0.25, pz, 2.0, 0.5, 2.5); });
    g.walls.forEach(function(w){ var q = w.a1face, X = q[0] === "x", n = FN[q], L = 2*Math.max(w.half[0], w.half[2]), hh = 2*w.half[1], x = w.spawn.x + n[0]*w.half[0], z = w.spawn.z + n[1]*w.half[2], put = function(gm, c, v, ww, h2, t, off){ kd(w, gm, c, x + n[0]*((off || 0) + t/2), v, z + n[1]*((off || 0) + t/2), X ? t : ww, h2, X ? ww : t); }; put("box", cc, hh/2, L, hh, 0.05); put("box", C.concD, hh*0.5, L*0.62, hh*0.62, 0.06, 0.04); put("box", C.steelD, hh*0.5, L*0.5, hh*0.52, 0.08, 0.08); [-0.16, 0, 0.16].forEach(function(u){ kd(w, "ibox", C.steelL, x + n[0]*0.22 + (X ? 0 : u*L), hh*0.5, z + n[1]*0.22 + (X ? u*L : 0), 0.12, hh*0.52, 0.12); }); });
    g.decks.forEach(function(d){ kd(d, "box", cl, d.spawn.x, gh - dk/2, 0, 2*d.half[0] + 0.25, dk, 2*hz + 0.5); });
    var sh = (H0 - gh)/ns, tops = [];
    for(f = 0; f < ns; f++){ for(i = -1; i < 2; i += 2){ var b = mem(P.core || "g7uPtCore", i*hx/2, y + sh/2, 0, hx - 0.02, sh - 0.02, 2*hz - 0.1, 1 + f, null, null, cc); b.hp = b.hp0 = b.hp*(P.chp || 5); kd(b, "box", cc, i*hx/2, y + sh/2, 0, hx, sh, 2*hz); [1, -1].forEach(function(s){ for(k = 0; k < 2; k++){ var u = i*hx/2 + (k - 0.5)*hx*0.5; kd(b, "box", cl, u, y + sh*0.5, s*(hz + 0.05), 1.7, sh*0.66, 0.14); kd(b, (k + f + i) % 3 === 0 ? "lit" : "box", (k + f + i) % 3 === 0 ? C.lit : C.glass, u, y + sh*0.5, s*(hz + 0.1), 1.2, sh*0.54, 0.12); kd(b, "ibox", C.steelL, u, y + sh*0.5, s*(hz + 0.2), 0.1, sh*0.54, 0.1); } kd(b, "ibox", cl, i*hx/2, y + sh - 0.3, s*(hz + 0.15), hx, 0.6, 0.36); });
        kd(b, "box", cl, i*(hx + 0.05), y + sh*0.5, 0, 0.14, sh*0.66, 2.4); kd(b, "box", C.glass, i*(hx + 0.1), y + sh*0.5, 0, 0.12, sh*0.54, 1.8); kd(b, "ibox", cl, i*(hx + 0.15), y + sh - 0.3, 0, 0.36, 0.6, 2*hz + 0.4); tops[i < 0 ? 0 : 1] = b; } y += sh; }
    tops.forEach(function(b){ var x = b.spawn.x; kd(b, "box", cl, x, y + 0.3, 0, hx + 0.3, 0.6, 2*hz + 0.7); for(k = 0; k < 2; k++) [1, -1].forEach(function(s){ kd(b, "box", cc, x + (k - 0.5)*hx*0.55, y + 1.0, s*(hz - 0.1), 1.2, 0.9, 0.7); }); kd(b, "box", C.steel, x, y + 1.1, 0, 2.2, 1.1, 2.6); });
    for(k = n0; k < blocks.length; k++) if(!blocks[k].anchor) blocks[k].bg = P.bg; return { w:2*hx + 1, d:2*hz + 1 };
  };
})();
