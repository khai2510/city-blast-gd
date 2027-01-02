// K02-belfry.js (L2 remade, Khai 02/01/2027; needs the timber toolkit of g7u.js): the bell tower of the first L2 without its four open legs. It goes straight to
// the ground and has more storeys. Thick corner posts on stone feet carry it: two posts on one side gone and it falls that way.
(function(){
  var Z = typeof A1 !== "undefined" && A1.h && A1.h.timber; if(!Z){ console.error("K02: g7u.js timber toolkit missing"); return; }
  var H = A1.h, kd = l6KdAdd, mem = H.mem, api = M14.api, K2 = Z.K2, kq = Z.kq, F4 = [[0, 1], [0, -1], [1, 0], [-1, 0]];
  // an upper storey as in the first L2, with windows on all four faces
  function room(y, h, r, fl, dk){ var st = H.boxSt({ y0:y, h:h, hx:r, hz:r, nx:2, nz:2, pw:0.75, mw:0.55, fl:fl, MT:api.mat("wood"), deck:dk, skin:"wall", mat:"wood", wall:"wwall", split:[1, 1], dk:0.4, tp:K2.leg, td:K2.logD, tw:K2.farm });
    st.walls.forEach(function(w, k){ Z.dressWall(w, k, false); }); st.piers.forEach(function(p){ p.hp = p.hp0 = p.hp*3; }); st.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*3; }); return st; }
  V5_PARTS.g7uBellTower = function(P){
    var n0 = blocks.length, pw = P.pw || 1.1, h0 = P.h0 || 5.6, hs = P.hs || 4.2, tiers = P.tiers || [[3.4, 3], [2.95, 3]], hx = tiers[0][0], y, dk = "mdWT";
    MEMBERS.mdWT = Object.assign({}, MEMBERS.mdW, { density:(MEMBERS.mdW.density || 600)*(P.deckD || 0.65) }); MATS.mdWT = MATS.mdW || MATS.wood;
    var base = addBlock(0, -0.25, 0, 2*hx + 2.0, 0.5, 2*hx + 2.0, "base", {anchor:true}); kd(base, "box", K2.white, 0, 0.1, 0, 2*hx + 1.8, 0.2, 2*hx + 1.8);
    var course = function(host, r, yy, t){ F4.forEach(function(q){ var X = !!q[0]; kd(host, "box", K2.legD, q[0]*(r + 0.1), yy, q[1]*(r + 0.1), X ? 0.26 : 2*r + 0.46, t || 0.34, X ? 2*r + 0.46 : 0.26); }); };
    var skirt = function(hosts, r, yy, w){ F4.forEach(function(q){ var X = !!q[0]; kq(H.near(hosts, q[0]*r, q[1]*r), "box", K2.shin, q[0]*(r + w*0.36), yy, q[1]*(r + w*0.36), X ? w : 2*r + w*1.5, 0.2, X ? 2*r + w*1.5 : w, 0, X ? 0 : -q[1]*0.55, X ? q[0]*0.55 : 0); }); };
    // the ground storey: corner posts are the legs; the plank walls, the door and the windows between them are drawn on the posts
    var g = H.boxSt({ y0:0, h:h0, hx:hx, hz:hx, nx:2, nz:2, pw:pw, mw:pw, fl:0, MT:api.mat("wood"), deck:dk, skin:"open", mat:"wood", wall:"wwall", split:[1, 1], dk:0.4, tp:K2.leg, td:K2.logD, tw:K2.farm });
    Z.openSkin(g, K2.farm).forEach(function(w, n){ var door = w.a1face === "z+" || w.a1face === "x+"; Z.dressWall(w, n, door); });
    g.piers.forEach(function(p){ var x = p.spawn.x, z = p.spawn.z; kd(p, "box", K2.leg, x, h0/2 - 0.2, z, pw + 0.24, h0 - 0.5, pw + 0.24); kd(p, "box", 0x8E9299, x, 0.4, z, pw + 0.6, 0.8, pw + 0.6); kd(p, "box", K2.legD, x, h0 - 0.8, z, pw + 0.42, 0.4, pw + 0.42); });
    g.decks.forEach(function(d){ d.hp = d.hp0 = d.hp*4; course(d, hx, h0 - 0.2, 0.44); }); y = h0; skirt(g.decks, hx, y + 0.35, 1.5);
    // the shaft: storeys in tiers, each tier a little slimmer, a string course at every floor and a skirt roof at every step
    var fl = 1, prev = g.decks;
    tiers.forEach(function(t, k){ hx = t[0]; if(k) skirt(prev, hx + 0.1, y + 0.35, 1.3);
      for(var i = 0; i < t[1]; i++){ var s = room(y, hs, hx, fl++, dk); y += hs; s.decks.forEach(function(d){ course(d, hx, y - 0.2); }); prev = s.decks; } });
    // the open bell storey, the spire and its four pinnacles: as in the first L2
    hx = P.bell || 2.5; if(tiers[tiers.length - 1][0] > hx + 0.2) skirt(prev, hx + 0.1, y + 0.3, 1.1);
    var hb = 4.0, sb = Z.storeyK(y, hb, hx, hx, 2, 2, fl, [1, 1], K2.shin, "open", 3); Z.railRect(sb.piers, 0, 0, y, 2.9, 2.9, 0.75, K2.leg);
    kd(sb.decks[0], "icyl", K2.gold, 0, y + 2.6, 0, 1.3, 1.3, 1.3); kd(sb.decks[0], "icyl", K2.legD, 0, y + 3.4, 0, 0.9, 0.3, 0.9); y += hb; var y1 = y;
    var sp = [[4.8, 2.6], [3.7, 2.4], [2.7, 2.2], [1.8, 2.0], [1.0, 2.0]], spire = [];
    sp.forEach(function(q, k){ var b = mem("g7uShin", 0, y + q[1]/2, 0, q[0], q[1], q[0], fl + 1, null, null, k % 2 ? K2.shinL : K2.shin), nx = k + 1 < sp.length ? sp[k + 1][0] : 0.5, sl = Math.atan2((q[0] - nx)/2, q[1]), m = (q[0] + nx)/4; spire.push(b);
      F4.forEach(function(d){ var X = !!d[0]; kq(b, "box", K2.shin, d[0]*m, y + q[1]/2, d[1]*m, X ? 0.12 : 2*m + 0.1, q[1] + 0.02, X ? 2*m + 0.1 : 0.12, 0, X ? 0 : d[1]*sl, X ? -d[0]*sl : 0); }); y += q[1]; });
    kd(spire[4], "sph", K2.gold, 0, y + 0.45, 0, 0.9, 0.9, 0.9);
    [[1, 1], [1, -1], [-1, 1], [-1, -1]].forEach(function(q){ kd(spire[0], "cone", K2.shin, q[0]*2.7, y1 + 1.7, q[1]*2.7, 0.9, 3.4, 0.9); kd(spire[0], "sph", K2.gold, q[0]*2.7, y1 + 3.5, q[1]*2.7, 0.3, 0.3, 0.3); });
    Z.bgSet(n0, P.bg || 71); return { w:2*tiers[0][0] + 2, d:2*tiers[0][0] + 2 }; };
})();
