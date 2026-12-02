  // ---- main/fx1202c.js (FIX-1202c, tester round 02/12, GD-139, group A: surroundings only; D-blast-NONEW: nothing new, nothing removed)
  // GD-139: on 3 Market Hall, 4 Hop Kiln and 8 Airfield Tower a low side part stood on a camera-facing side of the hero in the 45-degree
  //   opening view (CAM45), so a blind player's first waves went on it (arcade B on 3; cart lodge S then cottage C on 4; baggage hall S
  //   then wing C on 8) and the level failed blind 0/7 (designer 02/12 §3). The designer's measured moves (§4, local copy, 2/2 wins
  //   each) move those parts within the lot: same part, same members, same dress, same material and keys; only its x / z changes
  //   (MOVE below). Tuned from §4: the designer's C spots (behind B, on the left) hid the cottage / wing completely in the opening
  //   view, so C stands behind the hero on the right instead (visible, out of the hero's fall lines, still after the hero's legs in
  //   the blind order). The hero (part A: the market halls, the kiln, the tower) never moves or changes. ?fx1202c=0 = today's game.
  //   The level data is changed in place once, at load, before any level is built (as FIX-1130a).
  (function(){
    var QF = new URLSearchParams(location.search), OFFF = QF.get("fx1202c") === "0";
    var FX = window.__blast.fx1202c = { on:!OFFF, moved:[], err:null };
    if(OFFF) return;
    try{
      // name -> { part id: [x, z] }. The opening view looks from the +x +z diagonal ("front" = large x + z).
      var MOVE = {
        "Market Hall":    { B:[0, -12.5] },               // B timber arcade was (0, 7.4) in front of the halls: now along the back street, 3.9 m behind the halls (at -10.6 the halls fold back onto it: expert sol 79%)
        "Hop Kiln":       { C:[3, -14.5] },               // C cottage was (8.8, -3.9) in the kiln's camera-facing x+ fall line: now behind the kiln, right (still in view)
        "Airfield Tower": { S:[9.7, -4.7], C:[3, -15] }   // S baggage hall was (3.8, 5.7): now in the tower's x+ fall line (where C stood); C wing was (9, -4.1): now behind the tower, right (still in view)
      };
      LEVELS.forEach(function(D){ if(!D || !D.name) return;
        var mv = MOVE[D.name];
        if(mv && D.parts && !D.fx1202c){ D.parts.forEach(function(pt){ var to = mv[pt.id]; if(!to || pt.id === "A") return;   // never the hero part
          FX.moved.push({ lv:D.name, id:pt.id, from:[pt.x || 0, pt.z || 0], to:to.slice() }); pt.x = to[0]; pt.z = to[1]; }); D.fx1202c = 1; }
      });
    }catch(e){ FX.err = String(e && e.stack || e).slice(0, 300); }
  })();
  // ---- end main/fx1202c.js
