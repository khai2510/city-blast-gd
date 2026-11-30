  // ---- main/fx1130a.js (FIX-1130a, tester round 30/11, group A: surroundings only; D-blast-NONEW: nothing new, nothing removed)
  // GD-126 / U-3: on 11 Dome Hall, 51 Sky Steps, 52 Deco Needle and 55 Sister Spires a side building that POLISH2 dressed (a part that
  //   carries `p2`) stood in the camera-front sector of the opening view (CAM45: the view is turned 45 degrees), so a blind player's
  //   first wave went on it and earned 1-3%. Those parts are moved to the flank or the back of the lot: same part, same members, same
  //   dress, same material and keys, same pad; only its x / z on the lot changes (MOVE below). Hero parts and protected buildings never
  //   move. Only when POLISH2 is on (?polish2=0 is the old game exactly) and ?fx1130 is not 0.
  //   35 Shell Hall is NOT moved: its timber shed across the hall's front IS that level's lesson (teaches "Blast in steps: clear what
  //   hides it, then the piers", tip "Clear the shed, then the hall.", sol = the shed first), so a first wave on it is the lesson.
  // GD-127 (A part): 9 Boiler Stack opens on the other 45-degree side (yaw 0.12 -> -0.12, frame.js turns it to -45 degrees), so the
  //   chimney (about 40% of the score) stands in front of the boiler house, not behind it. Camera only: no TNT, member or line change.
  // ?fx1130=0 = today's behaviour (before / after). The level data is changed in place once, at load, before any level is built.
  (function(){
    var QF = new URLSearchParams(location.search), OFFF = QF.get("fx1130") === "0", P2ON = QF.get("polish2") !== "0";
    var FX = window.__blast.fx1130a = { on:!OFFF, moved:[], yaw:[], err:null };
    // test / probe: per block, the part it belongs to ("A", "B", ... or "K0", "K1" for protected buildings); index = members()[k].i
    FX.bids = function(){ return blocks.map(function(b){ return b.anchor ? null : b.keep ? "K" + (b.kid != null ? b.kid : "") : (b.bid || "?"); }); };
    FX.parts = function(){ var o = {}; blocks.forEach(function(b){ if(b.anchor) return; var k = b.keep ? "K" + (b.kid != null ? b.kid : "") : (b.bid || "?"), q = o[k] = o[k] || { n:0, x0:1e9, x1:-1e9, z0:1e9, z1:-1e9, top:0 };
      q.n++; q.x0 = Math.min(q.x0, b.spawn.x - b.half[0]); q.x1 = Math.max(q.x1, b.spawn.x + b.half[0]); q.z0 = Math.min(q.z0, b.spawn.z - b.half[2]); q.z1 = Math.max(q.z1, b.spawn.z + b.half[2]); q.top = Math.max(q.top, b.spawn.y + b.half[1]); });
      Object.keys(o).forEach(function(k){ var q = o[k]; ["x0", "x1", "z0", "z1", "top"].forEach(function(f){ q[f] = +q[f].toFixed(2); }); }); return o; };
    if(OFFF) return;
    try{
      // name -> { part id: [x, z] new position on the lot (was: see the comment). The opening view looks from the +x +z diagonal, so
      // "front" = large x + z. Each target: the part's nearest ground member stays behind the hero's nearest one in that view, inside
      // the pad (frame.padOut() = 0), out of every hero fall line, and the opening zoom within ~7% (a right-flank spot widened the
      // view by 20-40% on 11 and 55, so those two went to the left flank, beside the building already standing there).
      var MOVE = P2ON ? {
        "Dome Hall":     { B:[-18.5, 7.3] },            // B was (12, 1), in front of the hospital: now the left flank beside its twin C (a gate pair left of the hall), clear of C's fall (z -1..3)
        "Sky Steps":     { C:[9.5, -18.0] },            // C was (10.6, -10), its foot level with the tower's front: now further back on the right flank
        "Deco Needle":   { C:[9.5, -19.5] },            // C was (16.5, -8), in front of the needle's right: now the right-back corner behind the school
        "Sister Spires": { F:[-17.0, 8.0] }             // F was (0, 10.5), on the axis in front of the spires: now the left flank, in front of the left spire's fall line (A falls over z 0..4; F starts at z 6.2)
      } : {};
      var YAW = { "Boiler Stack": -0.12 };               // was 0.12
      LEVELS.forEach(function(D, i){ if(!D || !D.name) return;
        var mv = MOVE[D.name];
        if(mv && D.parts && !D.fx1130a){ D.parts.forEach(function(pt){ var to = mv[pt.id]; if(!to || !pt.p2) return;   // only a POLISH2-dressed side part, never a hero part
          FX.moved.push({ lv:D.name, id:pt.id, from:[pt.x || 0, pt.z || 0], to:to.slice() }); pt.x = to[0]; pt.z = to[1]; }); D.fx1130a = 1; }
        if(YAW[D.name] != null && D.yaw != null && !D.fx1130y){ FX.yaw.push({ lv:D.name, from:D.yaw, to:YAW[D.name] }); D.yaw = YAW[D.name]; D.fx1130y = 1; }
      });
    }catch(e){ FX.err = String(e && e.stack || e).slice(0, 300); }
  })();
  // ---- end main/fx1130a.js
