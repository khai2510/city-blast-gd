  // ---- main/wslv.js (Level WS 04/12, Khai: "fix levels 1 to 10 by the rules", STANDARD-1204 / WS-TUNE-1-10 round 3)
  //   Slots 1-10 tuned toward the 04/12 bands (Easy first-try win 80-90 %, TNT used 70-80 %, minimum 10 TNT, slot 1 keeps 4), going by
  //   the tester agent's 10 days (24/11-03/12): a bigger hero where the tester always won (2 Pit Head, 4 Hop Kiln, 8 Airfield Tower,
  //   10 Monorail Station), TNT raised to the minimum (3 Market Hall 6 -> 10 with a bigger hall, 10 Monorail 7 -> 10), more TNT where the
  //   tester often lost (5 Shot Tower 11 -> 13, 9 Boiler Stack 11 -> 12), less where it was spare (6 Gas Works 17 -> 11). Slots 1 and 7 unchanged.
  //   Level data changed in place once, at load, before any level is built (as fx1203c). ?wslv=0 = today's levels.
  (function(){
    var OFF = new URLSearchParams(location.search).get("wslv") === "0";
    var FX = window.__blast.wslv = { on:!OFF, changed:[], err:null };
    if(OFF) return;
    try{
      var TUNE = {"Pit Head":{"parts":{"A":{"hx":3.8,"hz":3.6,"lh":7.6}}},"Market Hall":{"tnt":10,"parts":{"A":{"n":5,"hz":7.2,"ph":6.2}}},"Hop Kiln":{"parts":{"A":{"hx":4.2,"kh":7.2}}},"Shot Tower":{"tnt":13},"Gas Works":{"tnt":11},"Airfield Tower":{"parts":{"A":{"hx":4.2,"sh":4.5}}},"Boiler Stack":{"tnt":12},"Monorail Station":{"tnt":10,"parts":{"A":{"hx":6.0,"hz":3.2}}}};
      LEVELS.forEach(function(D){ var t = D && TUNE[D.name]; if(!t || D.wslv) return; D.wslv = 1;
        if(t.tnt && D.charges){ FX.changed.push({ lv:D.name, tnt:[D.charges.tnt, t.tnt] }); D.charges.tnt = t.tnt; }
        if(t.parts && D.parts) D.parts.forEach(function(p){ var q = t.parts[p.id]; if(!q) return; var was = {}; for(var k in q){ was[k] = p[k]; p[k] = q[k]; } FX.changed.push({ lv:D.name, part:p.id, from:was, to:q }); });
      });
    }catch(e){ FX.err = String(e && e.stack || e).slice(0, 300); }
  })();
  // ---- end main/wslv.js
