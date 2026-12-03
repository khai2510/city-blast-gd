  // ---- main/fx1203c.js (FIX-1203c, Khai D-blast-L14EASE 03/12 "giảm độ khó level 14 một tí": slot 14 Watch Keep (H2, Mac) a little
  //   easier, still a labelled Hard. Group A, surroundings only (blast-level-standard §4; D-blast-NONEW: nothing new, nothing removed).
  //   Why it was a wall (testers 25/11-02/12, quit point 8 days): in the opening view the Great Hall R stands in front of the keep, so
  //   the lowest, nearest members a player taps are the hall's ground posts, which are TNT-proof stone (hit7) and only break when
  //   something lands on them. A blind player puts 12-16 of 25 TNT there and never touches the keep (47 % of the score): 22 % after
  //   25 TNT, the last 7 adding < 2 points. Levers 1-4 of STD §4 measured first: moving the hall back (z -3 / -5) leaves G and R
  //   nearest on screen and costs the expert (90 -> 88 / 86 %); no protected building; the powder drums as a free blast are untaught
  //   before slot 25; +TNT does nothing for a player whose TNT lands on stone. The one lever is lever 5, the opening yaw: the same
  //   45-degree view from the other front corner, so the keep (and the brick wall W) is nearest and a blind player's waves reach the
  //   keep's legs: the keep falls (wrong way, away from the hall) and the player sees why (blind 22 -> 53 %, still a fail). The trick
  //   is unchanged: tip the keep onto the hall (a corner + the post next to it, both visible in the new view). Physics, parts, TNT unchanged.
  //   The keep (part A, the hero) never moves or changes; the hall keeps its members, dress, keys and powder store. ?fx1203c=0 = today's game.
  //   The level data is changed in place once, at load, before any level is built (as FIX-1130a / FIX-1202c).
  (function(){
    var QF = new URLSearchParams(location.search), OFFF = QF.get("fx1203c") === "0";
    var FX = window.__blast.fx1203c = { on:!OFFF, moved:[], tnt:[], yaw:null, ftip:null, err:null };
    if(OFFF) return;
    try{
      // yaw: opening yaw 0.35 -> -0.35, the same 45-degree view from the other front corner.
      // ftip: the lose line goes back to the level's own principle line (Mac's release/g7-hard-levels.json ftip, replaced by
      // src/g7hard/patch.js FTIP H2 "Stone ignores TNT. Dark piers need more blasts."). Measured (test API, 25 TNT): following the
      // FTIP H2 line (blast the dark corner piers again and again) ends at 44-71 %, never a win, and a casual reading (all TNT on the
      // keep's foot) 5 %; following "two legs side by side" (a corner + the post next to it, blast after blast) wins 85-89 %
      // (coordinator 03/12: the tip must lead to a winnable plan). Principle, no spot (D-blast-NOHINT), 8 words.
      var TUNE = { "Watch Keep": { yaw:-0.35, ftip:"Two legs side by side: it falls that way." } };   //@TUNE
      LEVELS.forEach(function(D){ if(!D || !D.name) return;
        var t = TUNE[D.name]; if(!t || D.fx1203c) return;
        if(t.move && D.parts) D.parts.forEach(function(pt){ var to = t.move[pt.id]; if(!to || pt.id === D.hero || pt.id === "A") return;   // never the hero part
          FX.moved.push({ lv:D.name, id:pt.id, from:[pt.x || 0, pt.z || 0], to:to.slice() }); pt.x = to[0]; pt.z = to[1]; });
        if(t.yaw != null && D.yaw != null){ FX.yaw = { lv:D.name, from:D.yaw, to:t.yaw }; D.yaw = t.yaw; }
        if(t.ftip && D.ftip != null){ FX.ftip = { lv:D.name, from:D.ftip, to:t.ftip }; D.ftip = t.ftip; }
        if(t.tnt && D.charges && D.charges.tnt){ FX.tnt.push({ lv:D.name, from:D.charges.tnt, to:t.tnt }); D.charges.tnt = t.tnt; }
        D.fx1203c = 1;
      });
    }catch(e){ FX.err = String(e && e.stack || e).slice(0, 300); }
  })();
  // ---- end main/fx1203c.js
