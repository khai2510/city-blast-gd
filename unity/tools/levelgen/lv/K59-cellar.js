// U-301 L59 Red Cellar: three kinds.
//   g7uOffice59  the tall office slab: a ground storey of six thick concrete piers, walled except for the loading bays (P.open), a light shaft (hidden cores)
//                as a concrete grid with ribbon windows, a roof garden and a red ring. P = { hx, hz, gh, sh, ns, nx, pw, open:[faces], bg }
//   g7uCellar59  the store: a long low hall, its ground storey open to the yard between concrete posts, red drums in a row down the middle, two office
//                floors on top. P = { hx, hz, gh, fh, up, nz, pw, drums:[[x, z], ...], dd, dh, lane (x of the painted lane under the row), open:[faces], bg }
//   g7uAnnex59   a plain office block. P = { hx, hz, gh, fh, up, nx, nz, pw, split, bg }
(function(){ if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined") return;
  // decor colours are the colours meant to be SEEN (the page draws them as linear light and the exporter writes what is drawn)
  var LN = {}, ln = function(c){ if(LN[c] != null) return LN[c]; var o = 0; [16, 8, 0].forEach(function(s){ var v = ((c >> s) & 255)/255; v = v <= 0.04045 ? v/12.92 : Math.pow((v + 0.055)/1.055, 2.4); o |= Math.round(v*255) << s; }); return (LN[c] = o); };
  var H = A1.h, api = M14.api, mem = H.mem, kd = function(h, g, c){ var a = [].slice.call(arguments); a[2] = ln(c); return l6KdAdd.apply(null, a); };
  var C = { conc:0xD6D1C6, concL:0xEBE7DE, concD:0xA39D91, concDD:0x77726A, glass:0x4F6E78, glassL:0x86A9AE, warm:0xFFC973, frame:0x3A3F42, red:0xC93B30, redD:0x97291F, orange:0xE58A3C, leaf:0x6E9A55, roof:0x6B6F70, yellow:0xE9B93C, dark:0x2C2F31 };
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor && !blocks[q].bgFix && blocks[q].key !== "tank") blocks[q].bg = g; };
  var FN = { "z+":[0,1], "z-":[0,-1], "x+":[1,0], "x-":[-1,0] }, F4 = ["x+", "x-", "z+", "z-"];
  function pf(b, f, e, g, c, u, y, w, h, t, off){ var n = FN[f], X = !!n[0], d = e + (off || 0) + t/2; kd(b, g, c, X ? n[0]*d : u, y, X ? u : n[1]*d, X ? t : w, h, X ? w : t); }
  function disc(b, f, e, c, u, y, dia, t, off){ var n = FN[f], X = !!n[0], d = e + (off || 0) + t/2; if(X) kd(b, "cyl", c, n[0]*d, y, u, dia, t, dia, 0, 0, Math.PI/2); else kd(b, "cyl", c, u, y, n[1]*d, dia, t, dia, Math.PI/2, 0, 0); }
  var eOf = function(q){ return q.a1face[0] === "x" ? q.half[0] + Math.abs(q.spawn.x) : q.half[2] + Math.abs(q.spawn.z); }, uOf = function(q){ return q.a1face[0] === "x" ? q.spawn.z : q.spawn.x; }, lOf = function(q){ return 2*Math.max(q.half[0], q.half[2]); };
  var MC = function(){ return Object.assign({}, api.mat("concrete"), { deck:"mdC" }); };
  function floorDress(s, y, h, lo, seed){ s.piers.forEach(function(p){ var w = 2*p.half[0]; kd(p, "box", lo ? C.concD : C.conc, p.spawn.x, p.spawn.y, p.spawn.z, w + 0.05, 2*p.half[1], w + 0.05); if(lo) kd(p, "box", C.yellow, p.spawn.x, 0.75, p.spawn.z, w + 0.12, 0.34, w + 0.12); });
    s.walls.forEach(function(q, m){ var ff = q.a1face, e = eOf(q), L = lOf(q), u = uOf(q); pf(q, ff, e, "box", C.conc, u, y + h/2 - 0.25, L, h - 0.55, 0.05, 0); pf(q, ff, e, "box", (m + seed) % 4 === 0 ? C.warm : C.glass, u, y + h*0.52, L*0.96, h*0.42, 0.06, 0.05); [-0.3, 0, 0.3].forEach(function(t){ pf(q, ff, e, "ibox", C.frame, u + t*L, y + h*0.52, 0.08, h*0.42, 0.05, 0.11); }); });
    s.decks.forEach(function(d){ kd(d, "box", C.concL, d.spawn.x, y + h - 0.25, d.spawn.z, 2*d.half[0] + 0.4, 0.5, 2*d.half[2] + 0.4); }); }
  function flatRoof(td, hx, hz, y){ var mid = H.near(td, 0, 0); td.forEach(function(d){ kd(d, "box", C.roof, d.spawn.x, y + 0.05, d.spawn.z, 2*d.half[0], 0.14, 2*d.half[2]); }); F4.forEach(function(q){ var v = FN[q], X = !!v[0]; kd(H.near(td, v[0]*hx, v[1]*hz), "box", C.concL, v[0]*(hx - 0.05), y + 0.4, v[1]*(hz - 0.05), X ? 0.3 : 2*hx + 0.3, 0.8, X ? 2*hz + 0.3 : 0.3); }); return mid; }
  V5_PARTS.g7uOffice59 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, gh = P.gh, sh = P.sh, ns = P.ns, y = gh, k, i, j;
    var base = addBlock(0, -0.25, 0, 2*hx + 1.0, 0.5, 2*hz + 1.0, "base", {anchor:true}); kd(base, "box", C.concDD, 0, 0.05, 0, 2*hx + 1.0, 0.18, 2*hz + 1.0);
    var g = H.boxSt({ y0:0, h:gh, hx:hx, hz:hz, nx:P.nx || 3, nz:2, pw:P.pw, mw:P.pw, fl:0, MT:MC(), mat:"concrete", wall:"cpan", skin:(P.open || []).reduce(function(o, f){ o[f] = "open"; return o; }, { def:"wall" }), dk:0.9, split:[1, 1], tp:C.concD, td:C.concL, tw:C.conc });
    (P.open || []).forEach(function(f){ var X = f[0] === "x"; pf(g.decks[0], f, X ? hx : hz, "box", C.red, 0, gh - 1.35, 2*(X ? hz : hx), 0.7, 0.3, 0.05); });   // the red beam over the loading bays
    g.piers.forEach(function(p){ var w = 2*p.half[0]; kd(p, "box", C.concD, p.spawn.x, p.spawn.y, p.spawn.z, w + 0.06, 2*p.half[1], w + 0.06); kd(p, "box", C.concDD, p.spawn.x, 0.6, p.spawn.z, w + 0.3, 1.2, w + 0.3); kd(p, "box", C.concL, p.spawn.x, gh - 1.25, p.spawn.z, w + 0.3, 0.5, w + 0.3); for(k = 0; k < 3; k++) kd(p, "ibox", C.concDD, p.spawn.x, 2.4 + k*1.6, p.spawn.z, w + 0.1, 0.14, w + 0.1); });
    g.walls.forEach(function(q, m){ var f = q.a1face, e = eOf(q), L = lOf(q), u = uOf(q); pf(q, f, e, "box", C.conc, u, gh/2 - 0.45, L, gh - 0.95, 0.05, 0); pf(q, f, e, "box", C.glass, u, gh*0.48, L*0.8, gh*0.5, 0.06, 0.05); [-0.2, 0.2].forEach(function(t){ pf(q, f, e, "ibox", C.frame, u + t*L, gh*0.48, 0.1, gh*0.5, 0.05, 0.11); }); pf(q, f, e, "ibox", C.frame, u, gh*0.55, L*0.8, 0.1, 0.05, 0.11); pf(q, f, e, "box", m % 2 ? C.red : C.concL, u, gh - 1.55, L, 0.5, 0.5, 0.05); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*5; kd(d, "box", C.concL, 0, gh - 0.4, 0, 2*hx + 0.6, 0.85, 2*hz + 0.6); });
    var secs = [], mx = 3;
    for(k = 0; k < ns; k++){ var cs = [];
      for(i = 0; i < mx; i++) for(j = 0; j < 2; j++){ var q2 = mem("g7uPtCore", (i - 1)*2*hx/mx, y + sh/2, (j - 0.5)*hz, 2*hx/mx - 0.02, sh - 0.02, hz - 0.02, k + 1, null, null, C.conc); q2.hp = q2.hp0 = q2.hp*8; cs.push(q2); }
      F4.forEach(function(f){ var v = FN[f], X = !!v[0], e = X ? hx : hz, L = 2*(X ? hz : hx), nb = X ? 3 : 6, m3 = X ? 2 : 3, at = function(u){ return H.near(cs, X ? v[0]*hx : u, X ? u : v[1]*hz); }, pu = function(g2, c, u, w0, w, h, t, off){ pf(at(u), f, e, g2, c, u, y + w0, w, h, t, off); };
        for(var fl = 0; fl < 2; fl++) for(i = 0; i < m3; i++){ var u0 = (i - (m3 - 1)/2)*L/m3, v0 = fl*sh/2; pu("box", C.concL, u0, v0 + 0.6, L/m3, 1.2, 0.3, 0); pu("box", (k*2 + fl + i*2 + (X ? 1 : 0)) % 7 === 0 ? C.warm : C.glass, u0, v0 + 1.2 + (sh/2 - 1.2)/2, L/m3, sh/2 - 1.2, 0.07, 0); pu("ibox", C.glassL, u0, v0 + 1.2 + (sh/2 - 1.2)*0.75, L/m3, 0.1, 0.05, 0.07); }
        for(i = 0; i <= nb; i++) pu("box", C.conc, Math.max(-L/2 + 0.22, Math.min(L/2 - 0.22, -L/2 + i*L/nb)), sh/2, 0.44, sh, 0.5, 0); });
      secs.push(cs); y += sh; }
    var rf = secs[ns - 1], top = flatRoof(rf, hx, hz, y);
    // on the roof: a plant room with a red band (a member, it counts in the height), two planters
    var a = mem("g7uPtCore", 0, y + 1.5, 0, hx*1.1, 3.0, hz*1.2, ns + 1, null, null, C.concL); a.hp = a.hp0 = a.hp*8; kd(a, "box", C.concL, 0, y + 1.5, 0, hx*1.1 + 0.1, 3.0, hz*1.2 + 0.1); kd(a, "box", C.red, 0, y + 2.3, 0, hx*1.1 + 0.3, 0.7, hz*1.2 + 0.3); kd(a, "box", C.concD, 0, y + 3.1, 0, hx*1.1 + 0.5, 0.24, hz*1.2 + 0.5);
    [-1, 1].forEach(function(s){ kd(H.near(rf, s*hx, 0), "box", C.leaf, s*(hx - 1.1), y + 0.5, 0, 1.2, 0.8, hz*1.5); }); void top;
    bgSet(n0, P.bg); return { w:2*hx + 2, d:2*hz + 2 };
  };
  V5_PARTS.g7uCellar59 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, y = 0, f, k, sts = [], open = P.open || ["x+", "z+"], dd = P.dd || 1.5, dh = P.dh || 1.9;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6, "base", {anchor:true}); kd(base, "box", C.concDD, 0, 0.04, 0, 2*hx + 0.6, 0.14, 2*hz + 0.6); var lx = P.lane || 0; kd(base, "box", C.yellow, lx, 0.06, 0, 2.0, 0.14, 2*hz + 0.2); kd(base, "box", C.concD, lx, 0.07, 0, 1.6, 0.14, 2*hz + 0.2);
    var sk = { def:"wall" }; open.forEach(function(s){ sk[s] = "open"; });
    for(f = 0; f <= P.up; f++){ var h = f ? P.fh : P.gh;
      var s = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:2, nz:P.nz, pw:f ? 0.85 : P.pw, mw:f ? 0.8 : P.pw, fl:f, MT:MC(), mat:"concrete", wall:"cpan", skin:f ? "wall" : sk, dk:0.45, split:[1, 2], tp:C.conc, td:C.concL, tw:C.conc }); sts.push(s);
      floorDress(s, y, h, !f, f); y += h; }
    // over the open bays: a red beam with a warning stripe, so the eye goes to the drums behind it
    open.forEach(function(ff){ var X = ff[0] === "x", L = 2*(X ? hz : hx), e = X ? hx : hz; sts[0].decks.forEach(function(d){ var hh = X ? d.half[2] : d.half[0], c0 = X ? d.spawn.z : d.spawn.x; if(!X && d.spawn.z*FN[ff][1] < 0) return; pf(d, ff, e, "box", C.red, c0, P.gh - 0.7, 2*hh, 0.8, 0.3, 0.05); for(k = 0; k < 6; k++) pf(d, ff, e, "ibox", C.concL, c0 + (k - 2.5)*2*hh/6, P.gh - 0.7, 0.36, 0.5, 0.06, 0.36); }); void L; });
    (P.drums || []).forEach(function(q){ addBlock(q[0], dh/2, q[1], dd, dh, dd, "tank", {floor:0}); });
    var mid = flatRoof(sts[P.up].decks, hx, hz, y); kd(mid, "box", C.concD, 0, y + 0.9, 0, hx*0.9, 1.5, 2.4); kd(mid, "box", C.red, 0, y + 1.75, 0, hx*0.9 + 0.2, 0.24, 2.6);
    bgSet(n0, P.bg); return { w:2*hx + 2, d:2*hz + 2 };
  };
  V5_PARTS.g7uAnnex59 = function(P){
    var n0 = blocks.length, hx = P.hx, hz = P.hz, y = 0, f, sts = [];
    var base = addBlock(0, -0.25, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6, "base", {anchor:true}); kd(base, "box", C.concDD, 0, 0.05, 0, 2*hx + 0.6, 0.16, 2*hz + 0.6);
    for(f = 0; f <= P.up; f++){ var h = f ? P.fh : P.gh;
      var s = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:P.nx, nz:P.nz, pw:f ? 0.85 : P.pw, mw:f ? 0.8 : P.pw, fl:f, MT:MC(), mat:"concrete", wall:"cpan", skin:"wall", dk:0.45, split:P.split || [1, 1], tp:C.conc, td:C.concL, tw:C.conc }); sts.push(s); floorDress(s, y, h, !f, f + 1); y += h; }
    var mid = flatRoof(sts[P.up].decks, hx, hz, y); kd(mid, "box", C.orange, hx*0.25, y + 1.0, -hz*0.2, hx*0.9, 1.7, hz*0.7); kd(mid, "box", C.concL, hx*0.25, y + 1.95, -hz*0.2, hx*0.9 + 0.3, 0.2, hz*0.7 + 0.3); kd(mid, "box", C.leaf, -hx*0.45, y + 0.4, hz*0.4, hx*0.7, 0.6, hz*0.5);
    bgSet(n0, P.bg); return { w:2*hx + 2, d:2*hz + 2 };
  };
})();
