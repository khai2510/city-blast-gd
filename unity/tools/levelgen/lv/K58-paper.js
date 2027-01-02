// U-301 L58 Paper District: a terrace of slim brick printing houses, side by side, which tips over its rear feet toward the side that lost a foot, house after house.
//   P = { h (half side), gh, fh, up, pw (ground piers, 0.9 when not given), front (the street face), list:[{ dx, dz, col, sign (0-3: the painted sign panel), roof:0-2, bales, up }, ...], band, bg }
(function(){ if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined") return;
  // decor colours are the colours meant to be SEEN (the page draws them as linear light and the exporter writes what is drawn)
  var LN = {}, ln = function(c){ if(LN[c] != null) return LN[c]; var o = 0; [16, 8, 0].forEach(function(s){ var v = ((c >> s) & 255)/255; v = v <= 0.04045 ? v/12.92 : Math.pow((v + 0.055)/1.055, 2.4); o |= Math.round(v*255) << s; }); return (LN[c] = o); };
  var H = A1.h, api = M14.api, OX = 0, OZ = 0, kd = function(h, g, c){ var a = [].slice.call(arguments); a[0] = h.host || h; a[2] = ln(c); a[3] += OX; a[5] += OZ; return l6KdAdd.apply(null, a); };   // OX, OZ: the axis of the house being drawn
  var C = { stone:0xE5D8BF, stoneD:0xB7A88E, glass:0x55757E, warm:0xFFCB7A, frame:0x3A3532, iron:0x3F464A, paper:0xF4EBD7, paperD:0xD9CBAE, ink:0x33363B, red:0xB9493A, green:0x5E7F5A, ochre:0xD39A3F, roof:0x5A5450, wood:0x8A5E3E };
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor && !blocks[q].bgFix) blocks[q].bg = g; };
  var FN = { "z+":[0,1], "z-":[0,-1], "x+":[1,0], "x-":[-1,0] }, F4 = ["x+", "x-", "z+", "z-"];
  function pf(b, f, e, g, c, u, y, w, h, t, off){ var n = FN[f], X = !!n[0], d = e + (off || 0) + t/2; kd(b, g, c, X ? n[0]*d : u, y, X ? u : n[1]*d, X ? t : w, h, X ? w : t); }
  function disc(b, f, e, c, u, y, dia, t, off){ var n = FN[f], X = !!n[0], d = e + (off || 0) + t/2; if(X) kd(b, "cyl", c, n[0]*d, y, u, dia, t, dia, 0, 0, Math.PI/2); else kd(b, "cyl", c, u, y, n[1]*d, dia, t, dia, Math.PI/2, 0, 0); }
  function house(P, h0, band, hid){
    var y = 0, f, k, sts = [], col = P.col || 0xB65C44, sg = [C.red, C.green, C.ochre, C.ink][P.sign || 0], front = P.front || "x+";
    var base = addBlock(OX, -0.25, OZ, 2*h0 + 0.5, 0.5, 2*h0 + 0.5, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.05, 0, 2*h0 + 0.7, 0.16, 2*h0 + 0.7);
    for(f = 0; f <= P.up; f++){ var h = f ? P.fh : P.gh;
      var s = H.boxSt({ y0:y, h:h, cx:OX, cz:OZ, hx:h0, hz:h0, nx:2, nz:2, pw:f ? 0.75 : (P.pw || 0.9), mw:0.75, fl:f, MT:api.mat("brick"), mat:"brick", wall:"bkw", deck:"mdB", skin:f ? "wall" : "open", dk:0.4, split:[1, 1], tp:col, td:band, tw:col });
      sts.push(s); if(f) [s.piers, s.walls, s.decks].forEach(function(l){ l.forEach(function(p){ p.hp = p.hp0 = p.hp*3; }); });   // the upper floors hold together: a house falls in one piece
      s.piers.forEach(function(p){ var w = 2*p.half[0]; if(!f) kd(p, "box", C.stone, p.spawn.x - OX, 0.5, p.spawn.z - OZ, w + 0.14, 1.0, w + 0.14); kd(p, "box", col, p.spawn.x - OX, y + h/2 + (f ? 0 : 0.4), p.spawn.z - OZ, w + 0.05, h - (f ? 0.1 : 1.0), w + 0.05); });
      // P.rk: the two feet on the side away from the front are stone blocks that take P.rk TNT (P.pt = the level's pierTnt): the house only goes over its front
      if(!f && P.rk) s.piers.forEach(function(p){ var v = FN[front], w = 2*p.half[0]; if((p.spawn.x - OX)*v[0] + (p.spawn.z - OZ)*v[1] > 0) return; p.hpK = (P.rk - 0.4)/((P.pt || 1) - 0.4);
        for(k = 0; k < 4; k++) kd(p, "box", k % 2 ? C.stone : C.stoneD, p.spawn.x - OX, 0.55 + (k + 0.5)*(h - 0.7)/4, p.spawn.z - OZ, w + 0.3, (h - 0.7)/4 - 0.08, w + 0.3); });
      // the ground storey is piers only: its shop fronts and walls are drawn and ride on the piers (one each), so no wall is left to hold a tipping house up
      var ws = f ? s.walls : [["x+", 1, 1], ["z-", 1, -1], ["x-", -1, -1], ["z+", -1, 1]].map(function(w){ var v = FN[w[0]], X = !!v[0], L2 = h0 - (P.pw || 0.9) - 0.02, hh = (h - 0.45)/2;
        return { a1face:w[0], half:X ? [0.13, hh, L2] : [L2, hh, 0.13], spawn:{ x:OX + v[0]*(h0 - 0.15), y:hh, z:OZ + v[1]*(h0 - 0.15) }, host:H.near(s.piers, OX + w[1]*h0, OZ + w[2]*h0) }; });
      ws.forEach(function(q, m){ var ff = q.a1face, X = ff[0] === "x", e = X ? q.half[0] + Math.abs(q.spawn.x - OX) : q.half[2] + Math.abs(q.spawn.z - OZ), L = 2*Math.max(q.half[0], q.half[2]), st = ff === front || ff === "z+";
        if(f) pf(q, ff, e, "box", col, 0, y + h/2 - 0.2, L, h - 0.45, 0.04, 0); else pf(q, ff, e, "box", col, 0, h/2 - 0.2, L + 0.04, h - 0.42, 0.26, -0.24);
        if(hid.indexOf(ff) >= 0) return;   // a party wall: plain brick
        if(!f){ if(st){ pf(q, ff, e, "box", C.frame, 0, 1.75, L*0.96, 2.9, 0.07, 0.04); pf(q, ff, e, "box", C.warm, -L*0.14, 1.85, L*0.56, 2.3, 0.05, 0.1); pf(q, ff, e, "box", C.wood, L*0.33, 1.6, L*0.24, 2.6, 0.05, 0.1); pf(q, ff, e, "box", sg, 0, 3.5, L, 0.5, 0.2, 0.04); [-0.3, -0.14, 0.02].forEach(function(t, n){ pf(q, ff, e, "box", n % 2 ? C.paperD : C.paper, t*L, 1.05, L*0.12, 0.5, 0.06, 0.14); }); }
          else pf(q, ff, e, "box", C.glass, 0, 2.2, L*0.5, 1.5, 0.05, 0.05); }
        else if(f === P.up && (ff === front || (st && !((P.sign || 0) % 2)))){ // the painted sign: a pale panel with a bold emblem (an open book, a sheet, an ink drop or a press wheel), no words
          var yc = y + h*0.46; pf(q, ff, e, "box", C.paper, 0, yc, L*0.94, h*0.66, 0.06, 0.04); pf(q, ff, e, "ibox", sg, 0, yc + h*0.29, L*0.94, 0.14, 0.05, 0.1); pf(q, ff, e, "ibox", sg, 0, yc - h*0.29, L*0.94, 0.14, 0.05, 0.1);
          if((P.sign || 0) === 0) [-1, 1].forEach(function(t){ pf(q, ff, e, "box", sg, t*0.5, yc, 0.86, 1.15, 0.06, 0.1); [0.24, 0, -0.24].forEach(function(v){ pf(q, ff, e, "ibox", C.paper, t*0.5, yc + v, 0.56, 0.08, 0.05, 0.15); }); });
          else if(P.sign === 1){ pf(q, ff, e, "box", sg, 0, yc, 1.15, 1.5, 0.06, 0.1); [0.4, 0.15, -0.1, -0.35].forEach(function(v){ pf(q, ff, e, "ibox", C.paper, 0, yc + v, 0.8, 0.09, 0.05, 0.15); }); }
          else if(P.sign === 2){ disc(q, ff, e, sg, 0, yc, 1.5, 0.08, 0.1); disc(q, ff, e, C.paper, 0, yc, 0.95, 0.06, 0.17); disc(q, ff, e, sg, 0, yc, 0.42, 0.06, 0.22); }
          else { disc(q, ff, e, sg, 0, yc - 0.15, 1.1, 0.08, 0.1); pf(q, ff, e, "box", sg, 0, yc + 0.45, 0.34, 0.9, 0.08, 0.1); } }
        else { pf(q, ff, e, "box", C.stone, 0, y + h*0.46, L*0.72, h*0.58, 0.06, 0.04); pf(q, ff, e, "box", (f*3 + m + (P.sign || 0)) % 4 ? C.glass : C.warm, 0, y + h*0.46, L*0.64, h*0.5, 0.05, 0.1); [-0.21, 0, 0.21].forEach(function(t){ pf(q, ff, e, "ibox", C.frame, t*L*0.72, y + h*0.46, 0.08, h*0.5, 0.05, 0.14); }); pf(q, ff, e, "ibox", C.frame, 0, y + h*0.52, L*0.64, 0.08, 0.05, 0.14); } });
      s.decks.forEach(function(d){ kd(d, "box", band, 0, y + h - 0.2, 0, 2*h0 + 0.2, 0.42, 2*h0 + 0.2); });
      y += h; }
    var td = sts[P.up].decks[0], r = P.roof || 0;
    F4.forEach(function(q){ var v = FN[q], X = !!v[0]; kd(td, "box", band, v[0]*(h0 - 0.04), y + 0.35, v[1]*(h0 - 0.04), X ? 0.28 : 2*h0 + 0.24, 0.7, X ? 2*h0 + 0.24 : 0.28); });
    kd(td, "box", C.roof, 0, y + 0.06, 0, 2*h0 - 0.4, 0.14, 2*h0 - 0.4);
    if(r === 0){ kd(td, "prism", C.glass, 0, y + 0.95, 0, 2*h0 - 1.0, 1.5, 2*h0 - 1.3); kd(td, "box", C.iron, 0, y + 1.7, 0, 2*h0 - 0.9, 0.14, 0.24); }                     // a skylight ridge
    else if(r === 1){ [-0.9, 0.5].forEach(function(u, n){ kd(td, "box", 0x8A4A38, u, y + 1.2 + n*0.3, -0.7, 0.9, 2.2 + n*0.6, 0.9); kd(td, "box", band, u, y + 2.35 + n*0.6, -0.7, 1.15, 0.24, 1.15); }); }   // chimneys
    else { kd(td, "box", col, 0.3, y + 0.95, 0.2, 2.0, 1.7, 2.0); kd(td, "box", band, 0.3, y + 1.9, 0.2, 2.3, 0.2, 2.3); kd(td, "box", C.warm, 0.3, y + 1.0, 1.23, 1.0, 0.9, 0.06); kd(td, "box", C.warm, 1.33, y + 1.0, 0.2, 0.06, 0.9, 1.0); }   // a studio box
    // paper bales on the pavement by the door (decor, under 1 m)
    if(P.bales) [[-1, 0], [0, 1], [1, 0]].forEach(function(t, n){ var z = t[0]*0.55 - h0*0.2, v = 0.36 + t[1]*0.5; kd(base, "box", n % 2 ? C.paperD : C.paper, h0 + 0.55, v, z, 0.7, 0.5, 0.9); kd(base, "ibox", sg, h0 + 0.55, v, z, 0.72, 0.52, 0.12); });
    return sts;
  }
  V5_PARTS.g7uPaper58 = function(P){
    var n0 = blocks.length, band = P.band || C.stone, L = P.list, near = function(a, b){ return Math.abs(a.dx - b.dx) < 1.5 && Math.abs(a.dz - b.dz) < 2*P.h + 0.6; };
    var all = L.map(function(q){ var hid = []; L.forEach(function(o){ if(o !== q && near(o, q)) hid.push(o.dz > q.dz ? "z+" : "z-"); }); OX = q.dx; OZ = q.dz; var r = house(Object.assign({}, P, q), P.h, band, hid); OX = OZ = 0; return r; });
    // a stone strip on both long faces where two houses meet: the terrace reads as one
    for(var k = 0; k + 1 < all.length; k++) all[k].forEach(function(s, f){ if(!all[k + 1][f]) return; var a = L[k], b = L[k + 1], z = (a.dz + b.dz)/2; [1, -1].forEach(function(t){ var x = t*(Math.max(t*a.dx, t*b.dx) + P.h), p = H.near(s.piers, a.dx + t*P.h, a.dz + P.h); kd(p, "box", band, x, p.spawn.y + 0.2, z, 0.34, 2*p.half[1] + 0.42, 0.5); }); });
    bgSet(n0, P.bg); return { w:2*P.h + 1, d:2*P.h + 1 };
  };
})();
