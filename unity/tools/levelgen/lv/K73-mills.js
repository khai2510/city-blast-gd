/* U-301 L73 "Fuse Alley": two kinds.
 * g7uMill73 : a tall brick spinning mill on four corner piers, big arched windows, cart doors on the ground storey, flat roof with a glazed roof light.
 *             P = { hx, hz, fh, gh (ground storey), ns, pw, trim, iron, wash, bg }
 * g7uFuse73 : the fuse: red fuel drums standing in the alley. P = { pts:[[x, z], ...] } (props: they do not count as the target)
 * Members: bk piers, bkw walls, mdB decks (blast-proof a1mdB), tank drums. Everything else is decor riding a member. */
(function(){
  if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined"){ console.error("K73: A1 / M14 missing"); return; }
  var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem;
  var bgSet = function(n0, g){ for(var q = n0; q < blocks.length; q++) if(!blocks[q].anchor) blocks[q].bg = g; };
  V5_PARTS.g7uMill73 = function(P){
    var n0 = blocks.length, hx = P.hx || 3, hz = P.hz || 3, fh = P.fh || 5.4, gh = P.gh || 5.8, ns = P.ns || 6, pw = P.pw || 1.3, y = 0, f, top;
    var ST = P.trim || 0xEADFC6, IR = P.iron || 0x2E4A40, GL = 0x8FB9C4, LIT = 0xFFDC96, DK = 0x38302C, BR = 0xA84E34;
    var base = addBlock(0, -0.25, 0, 2*hx + 0.4, 0.5, 2*hz + 0.4, "base", {anchor:true}); kd(base, "box", 0x9C9284, 0, 0.1, 0, 2*hx + 0.7, 0.2, 2*hz + 0.7);
    // decor on the outer face of a wall: u along the face, v up from the storey floor
    var on = function(w, g, c, u, v, wd, h, t, off){ var X = w.half[0] < w.half[2], sg = Math.sign(X ? w.spawn.x : w.spawn.z), d = (X ? hx : hz) + (off || 0) + t/2;
      if(g === "disc") kd(w, "cyl", c, X ? sg*d : u, v, X ? u : sg*d, X ? h : wd, t, X ? wd : h, X ? 0 : Math.PI/2, 0, X ? Math.PI/2 : 0); else kd(w, g, c, X ? sg*d : u, v, X ? u : sg*d, X ? t : wd, h, X ? wd : t); };
    for(f = 0; f < ns; f++){ var h = f ? fh : gh, last = f === ns - 1;
      var st = H.boxSt({ y0:y, h:h, hx:hx, hz:hz, nx:2, nz:2, pw:pw, fl:f, MT:api.mat("brick"), deck:"mdB", skin:f ? "wall" : "open", mat:"brick", wall:"bkw", dk:0.4, th:0.3 }), dk = st.decks[0], L = 2*Math.min(hx, hz) - 2*pw;
      // the ground walls stop below the deck (a glazed strip fills the slot): they close the storey but carry nothing, the four piers do
      if(!f) [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(q){ var X = !!q[0], wh = h - 1.5, w = mem("bkw", q[0]*(hx - 0.25), wh/2, q[1]*(hz - 0.25), X ? 0.4 : 2*hx - 2*pw - 0.04, wh, X ? 2*hz - 2*pw - 0.04 : 0.4, 0, null, null, null); st.walls.push(w); kd(dk, "box", GL, q[0]*(hx - 0.25), h - 0.9, q[1]*(hz - 0.25), X ? 0.12 : 2*hx - 2*pw - 0.1, 1.0, X ? 2*hz - 2*pw - 0.1 : 0.12); });
      kd(dk, "box", last ? ST : BR, 0, y + h - 0.2, 0, 2*hx + 0.34, 0.4, 2*hz + 0.34); if(f === 0) kd(dk, "box", ST, 0, y + h - 0.5, 0, 2*hx + 0.5, 0.3, 2*hz + 0.5);
      st.piers.forEach(function(p){ var sx = Math.sign(p.spawn.x), sz = Math.sign(p.spawn.z); if(f === 0) kd(p, "box", ST, p.spawn.x, 0.7, p.spawn.z, pw + 0.24, 1.4, pw + 0.24); kd(p, "box", BR, p.spawn.x + sx*0.05, y + h/2, p.spawn.z + sz*0.05, pw + 0.06, h - 0.5, pw + 0.06); });   // the pilaster strips at the corners
      st.walls.forEach(function(w){
        if(P.wash && f) on(w, "box", P.wash, 0, y + h*0.47, L - 0.1, h - 0.6, 0.05, 0);
        if(f === 0){ on(w, "box", ST, 0, 2.3, 3.0, 4.2, 0.1, 0); on(w, "disc", ST, 0, 4.35, 3.0, 1.2, 0.1, 0); on(w, "box", IR, 0, 2.05, 2.4, 3.9, 0.1, 0.06); on(w, "disc", LIT, 0, 4.2, 2.3, 0.8, 0.08, 0.12); on(w, "box", DK, 0, 2.05, 0.1, 3.9, 0.06, 0.14); [-0.62, 0.62].forEach(function(u){ on(w, "box", 0xC9973F, u, 2.0, 0.9, 0.12, 0.05, 0.14); }); return; }
        [-1, 1].forEach(function(s){ var u = s*L*0.25, ww = L*0.36, wh = h*0.5, yc = y + h*0.42; on(w, "box", ST, u, yc, ww + 0.3, wh + 0.2, 0.08, 0.04); on(w, "disc", ST, u, yc + wh/2 + 0.05, ww + 0.3, ww*0.7, 0.08, 0.04); on(w, "box", GL, u, yc, ww, wh, 0.07, 0.1); on(w, "disc", GL, u, yc + wh/2, ww, ww*0.55, 0.07, 0.1);
          on(w, "box", IR, u, yc, 0.08, wh + 0.5, 0.04, 0.17); on(w, "box", IR, u, yc + wh*0.2, ww, 0.08, 0.04, 0.17); on(w, "box", IR, u, yc - wh*0.25, ww, 0.08, 0.04, 0.17); on(w, "box", ST, u, yc - wh/2 - 0.14, ww + 0.5, 0.16, 0.2, 0.04); }); });
      y += h; top = st; }
    // the roof: a low brick attic (member), a parapet and the glazed roof light
    var r = mem("bkw", 0, y + 0.6, 0, 2*hx - 1.0, 1.2, 2*hz - 1.0, ns, null, null, null), d = top.decks[0];
    [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(q){ var X = !!q[0]; kd(d, "box", ST, q[0]*(hx + 0.02), y + 0.45, q[1]*(hz + 0.02), X ? 0.34 : 2*hx + 0.36, 0.9, X ? 2*hz + 0.36 : 0.34); });
    kd(r, "box", IR, 0, y + 1.3, 0, 2*hx - 1.6, 0.3, 2*hz - 1.6); kd(r, "prism", GL, 0, y + 2.1, 0, 2*hx - 2.0, 1.5, 2*hz - 2.2); kd(r, "box", IR, 0, y + 2.86, 0, 2*hx - 1.8, 0.14, 0.2);
    if(P.bg) bgSet(n0, P.bg);
    return { w:2*hx + 2, d:2*hz + 2 }; };
  V5_PARTS.g7uFuse73 = function(P){
    (P.pts || []).forEach(function(q){ var b = addBlock(q[0], 0.6, q[1], 0.9, 1.2, 0.9, "tank", {floor:0}); });
    return { w:2, d:2 }; };
})();
