  // ---- main/fx1201a.js (FIX-1201a, tester round 01/12, feedback/2026-12-01 DIGEST "3 fixes for the Lead" no. 1, group A: camera only;
  // D-blast-NONEW: no new button, text or rule; no member, level, physics or score change)
  // GD-135 (answers GD-134): the engine's +-0.06 rad idle yaw sway (v13-feel, ~18 s cycle) kept turning the planning view, so the same
  //   pixel landed on a different member (L9 pier 9 vs 5, L3 59 vs 64) and the same member 10-13 px apart could win or lose (L3 33 vs 69).
  //   While the player plans (game screen, phase "plan", not the test harness) the sway phase is held where it is; it runs again from
  //   the same phase once BLAST is pressed (count / boom / settle use their own camera, so nothing jumps). Home / menus have no sway of
  //   their own (the "title" phase returns before it), so nothing decorative is lost there. frame.holdSway() (tap2's L1 "Double-tap!"
  //   prompt) still works on its own: this hold follows whatever phase the inner camera left (frame's hold included), so either hold
  //   can start or end first without a jump.
  // GD-137: after a blast that leaves TNT, frame.js API.refit() fitted every remaining member of the lot, so once the hero was rubble the
  //   moved side buildings were the tallest standing things in the frame and a blind wave 2 went there (52 lodge C, 55 house F, 11 gate
  //   C). The refit now frames the HERO's remains (frame.js API.refitFocus): its members that still stand (base standing(): at spawn
  //   height and upright, or upright with the top still >= 3 m up: a tower that sat down a storey) with their drawn dress; if none
  //   stands, its members still alive (the rubble). Look-at and centre are the hero
  //   remains; the fit holds them and the protected (blue) buildings (the player must still see what not to hit; the old refit fitted
  //   those too); side buildings may fall off the frame. The rest is frame.js as before (F6 fitCH / placeCH: one distance for the 4 faces and the sway, 16 px sides, FILL_HH of
  //   the play height, zoom through clampZoom, so v14's clearance (camera never inside a building) and perf P3's ease still apply).
  //   Side buildings may stay at the frame edge. L1 keeps FIX-1129 (its standing mill B). No hero left: the old refit.
  // ?fx1201=0 = today's behaviour exactly (no hold, no refitFocus). Test API: window.__blast.fx1201a.
  (function(){
    var QF = new URLSearchParams(location.search), OFFF = QF.get("fx1201") === "0";
    var FX = window.__blast.fx1201a = { on:!OFFF, holds:0, refits:0, last:null };
    var _w = new THREE.Vector3();
    var heroIds = function(){ return String((L && L.hero) || "A").split(","); };
    var partOf = function(b){ return b.anchor ? null : b.keep ? "K" + (b.kid != null ? b.kid : "") : (b.bid || "?"); };
    var isStand = function(b){ try{ return standing(b); }catch(e){ return false; } };
    // what a player sees standing: base standing(), or upright with its top still >= UP_H m up (L52: the needle sat down a storey on its
    // blown arcade, every member > 1.2 m under its spawn height, so standing() said "rubble" while the tower stood on screen)
    var UP_H = 3;
    var upright = function(b){ if(isStand(b)) return true; try{ return !b.dead && tiltOf(b) < TILT_MAX && b.P.y + b.half[1] >= UP_H; }catch(e){ return false; } };
    // world corners of a member (+ its drawn dress) at its current pose
    var corners = function(b, P, dress){ var p = b.P || b.spawn, q = b.Q, h = b.half, c, k; if(!p || !h) return;
      for(c=0;c<8;c++){ _w.set(c&1 ? h[0] : -h[0], c&2 ? h[1] : -h[1], c&4 ? h[2] : -h[2]); if(q) _w.applyQuaternion(q); _w.add(p); P.push(_w.x, Math.max(0, _w.y), _w.z); }
      if(dress) (b.kd || []).forEach(function(d){ if(!d || !d.o || !d.s || d.hide || d.mark) return; for(k=0;k<8;k++){ var x = p.x + d.o.x + (k&1 ? 0.5 : -0.5)*d.s.x, y = p.y + d.o.y + (k&2 ? 0.5 : -0.5)*d.s.y, z = p.z + d.o.z + (k&4 ? 0.5 : -0.5)*d.s.z;
        if(isFinite(x + y + z)) P.push(x, Math.max(0, y), z); } }); };
    // GD-137: the hero's remains, for frame.js API.refit()
    var heroRem = function(){ var ids = heroIds(), tag = "stand", sel = function(st){ return blocks.filter(function(b){ return !b.anchor && !b.prop && !b.bonus && !b.dead && !b.keep && b.spawn && ids.indexOf(b.bid) >= 0 && (!st || st(b)); }); };
      var M = sel(upright); if(!M.length){ M = sel(null); tag = "alive"; } if(!M.length) return null;
      var P = [], x0 = 1e9, x1 = -1e9, z0 = 1e9, z1 = -1e9;
      M.forEach(function(b){ var p = b.P || b.spawn; x0 = Math.min(x0, p.x - b.half[0]); x1 = Math.max(x1, p.x + b.half[0]); z0 = Math.min(z0, p.z - b.half[2]); z1 = Math.max(z1, p.z + b.half[2]); corners(b, P, tag !== "alive"); });
      // the fit also holds the protected (blue) buildings still there, as the old refit did: the player must see what not to hit
      var LP = P.slice(); blocks.forEach(function(b){ if(b.keep && !b.anchor && !b.prop && !b.bonus && !b.dead && b.spawn) corners(b, LP, true); });
      return { pts:new Float32Array(P), lpts:new Float32Array(LP), hx:(x0 + x1)/2, hz:(z0 + z1)/2, tag:tag, n:M.length }; };
    // test API: per part, the screen box of what still STANDS (upright(): members + dress, clipped to the play rect between the HUD and the tray),
    // the part that reaches tallest on screen ("dominant"), and the hero remains' box centre
    FX.view = function(){ camera.updateMatrixWorld(); var top = topH(), bot = VH - botH(), parts = {}, ids = heroIds();
      blocks.forEach(function(b){ if(b.anchor || b.prop || b.bonus || b.dead || !b.spawn || !upright(b)) return; var P = []; corners(b, P, true);
        var k = partOf(b), e = parts[k] = parts[k] || { x0:1e9, x1:-1e9, y0:1e9, y1:-1e9, n:0, hero:!b.keep && ids.indexOf(b.bid) >= 0, keep:!!b.keep }, any = false;
        for(var i=0;i<P.length;i+=3){ _w.set(P[i], P[i+1], P[i+2]).project(camera); if(_w.z > 1 || _w.z < -1) continue; var sx = (_w.x + 1)/2*VW, sy = (1 - _w.y)/2*VH;
          if(sx < 0 || sx > VW || sy < top || sy > bot){ sx = Math.max(0, Math.min(VW, sx)); sy = Math.max(top, Math.min(bot, sy)); } else any = true;
          e.x0 = Math.min(e.x0, sx); e.x1 = Math.max(e.x1, sx); e.y0 = Math.min(e.y0, sy); e.y1 = Math.max(e.y1, sy); }
        if(any) e.n++; });
      var out = {}, dom = null, domH = -1, hb = null;
      Object.keys(parts).forEach(function(k){ var e = parts[k]; if(!e.n) return; var h = Math.round(e.y1 - e.y0), w = Math.round(e.x1 - e.x0);
        out[k] = { n:e.n, hero:e.hero, keep:e.keep, box:[Math.round(e.x0), Math.round(e.y0), Math.round(e.x1), Math.round(e.y1)], h:h, w:w };
        if(!e.keep && h > domH){ domH = h; dom = k; }
        if(e.hero){ hb = hb ? [Math.min(hb[0], e.x0), Math.min(hb[1], e.y0), Math.max(hb[2], e.x1), Math.max(hb[3], e.y1)] : [e.x0, e.y0, e.x1, e.y1]; } });
      var R = heroRem(), rem = null;   // the hero remains the refit frames (upright members, else the rubble), clipped to the play rect
      if(R){ var a0 = 1e9, a1 = -1e9, b0 = 1e9, b1 = -1e9, r0 = 1e9, r1 = -1e9, s0 = 1e9, s1 = -1e9; for(var j=0;j<R.pts.length;j+=3){ _w.set(R.pts[j], R.pts[j+1], R.pts[j+2]).project(camera); if(_w.z > 1 || _w.z < -1) continue;
          var rx = (_w.x + 1)/2*VW, ry = (1 - _w.y)/2*VH, ux = Math.max(0, Math.min(VW, rx)), uy = Math.max(top, Math.min(bot, ry));
          a0 = Math.min(a0, ux); a1 = Math.max(a1, ux); b0 = Math.min(b0, uy); b1 = Math.max(b1, uy); r0 = Math.min(r0, rx); r1 = Math.max(r1, rx); s0 = Math.min(s0, ry); s1 = Math.max(s1, ry); }
        if(a1 >= a0) rem = { tag:R.tag, n:R.n, box:[Math.round(a0), Math.round(b0), Math.round(a1), Math.round(b1)], raw:[Math.round(r0), Math.round(s0), Math.round(r1), Math.round(s1)], cx:Math.round((a0 + a1)/2), cy:Math.round((b0 + b1)/2), w:Math.round(a1 - a0), h:Math.round(b1 - b0) }; }
      return { lv:levelIdx + 1, VW:VW, VH:VH, top:Math.round(top), bot:Math.round(bot), parts:out, rem:rem, dominant:dom, domHero:!!(dom && out[dom].hero), hero:ids,
        heroBox:hb ? hb.map(Math.round) : null, heroCx:hb ? Math.round((hb[0] + hb[2])/2) : null, heroCy:hb ? Math.round((hb[1] + hb[3])/2) : null }; };
    FX.sway = function(){ var t = 0; try{ t = swayT; }catch(e){} return { on:FX.on, held:FX.hold != null, swayT:+t.toFixed(4), idle:+(0.06*Math.sin(t*0.35)).toFixed(5), holds:FX.holds, yaw:+yaw.toFixed(5), baseYaw:+baseYaw.toFixed(5) }; };
    FX.heroRem = function(){ var r = heroRem(); return r ? { tag:r.tag, n:r.n, hx:+r.hx.toFixed(2), hz:+r.hz.toFixed(2) } : null; };
    FX.hold = null;
    if(OFFF) return;
    // GD-135: hold the idle sway's phase while planning
    var uc0 = updateCamera;
    updateCamera = function(rdt){
      var pl = false; try{ pl = screen === "game" && !manual && phase === "plan"; }catch(e){}
      if(!pl){ FX.hold = null; return uc0.apply(this, arguments); }
      if(FX.hold == null){ FX.hold = swayT; FX.holds++; }
      swayT = FX.hold - (rdt || 0);   // the inner v13-feel camera adds rdt back
      try{ return uc0.apply(this, arguments); } finally { FX.hold = swayT; } };   // follow what the inner camera left (frame.holdSway's own hold included)
    // GD-137: the post-blast refit frames the hero's remains
    var FA = window.__blast.frame;
    if(FA){ FA.refitFocus = function(){ if(levelIdx === 0) return null; var r = heroRem(); FX.refits++; FX.last = r ? { lv:levelIdx + 1, tag:r.tag, n:r.n } : null; return r; }; }
  })();
  // ---- end main/fx1201a.js
