  // ---- main/wslv-lane-d.js (Level lane D, slots 37-58; Lead 09/12, Khai: tune 1-36 in parallel)
  //   Only Level edits this file. Put this lane's level data overrides in L below (same shape as wslv.js TUNE, keyed by level name).
  //   New hero/side builders for this lane go in their own (function(){ ... })() block below, copying the helper header of wslv-hero.js.
  (function(){
    var L = {
      "Parachute Tower": {"parts":{"B":{"x":-10.15}}},   // N r1 10/12 (Lead OK): brick warehouse B 1.5 m further left so the tower's left leg bases are not hidden behind its corner on screen (lvlegs testers: leg taps landed on brick). TNT 11 kept; r2 = 12 if < 2/3.
      "Tube Bundle": {"tnt":11,"parts":{"S":{"z":8.2}}},   // LIVE (Lead OK 10/12: 3/3, phê 3.5). N r2 10/12: r1 (12 TNT) gave 2/3, phê 3.3, the even spreader still lost 68 % ("legs tiny, hidden behind the huts"). r2: TNT back to 11, the hut row S 3.1 m further forward (z 5.1 -> 8.2) so the two front legs show and the bundle still lies down along the huts.
      "Hop Kiln": {"tnt":12,"L":{"name":"Lighthouse","tier":"N","hard":false,"hard7":null,"keeps":[],"tanks":[],"yaw":0,"tip":"","ftip":"Two nearby legs topple the lighthouse.","base":{"A":{"preset":"stiff-tip","reach":2.6,"shove":1},"B":"stiff","C":"stiff","*":"stiff-tip"},"pad":{"dx":-1,"dz":-5,"r":28},"sol":[["tnt","A:x-",0,0],["tnt","A:x-",0,1],["tnt","B:z+",0,0],["tnt","B:z+",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","E:z+",0,0],["tnt","E:z+",0,1],["tnt","F:z+",0,0],["tnt","F:z+",0,1]]},"set":[{"id":"A","kind":"wsWindmill","x":16,"z":-8,"light":1,"ns":6,"gh":4.8,"r":7.6,"ur":5.2,"taper":0.45,"sh":4.2},{"id":"B","kind":"wsOreBin","x":-12,"z":-14,"hx":3.8,"hz":3.2,"nb":2,"side":-1,"wc":4157269,"wcD":3036481},{"id":"C","kind":"wsOreBin","x":-1,"z":-15,"hx":3.8,"hz":3.2,"nb":2,"side":1,"wc":4157269,"wcD":3036481},{"id":"E","kind":"wsBathHouse","x":-20,"z":6,"ns":5,"tint":4033712,"hx":3},{"id":"F","kind":"wsBathHouse","x":-4,"z":6,"ns":5,"tint":14174254,"hx":3}]},   // LIVE (Lead OK 10/12: r1 at 12 TNT 1/3, phê 3.8). L4 Lighthouse r1 10/12 (Lead: Khai focus L1-10; copy of lane A next 7764b06 entry + changes): front tall bath houses E/F and back ore bins B/C interleaved so no building hides behind another from the opening view (E -14,3 -> -20,6; F 2,5 -> -4,6; B -21,-16 -> -12,-14; C -7,-16 -> -1,-15); TNT 13 -> 11 -> 12 (Lead 10/12: r1 0/3 at 11, phê 4.0) (testers 3/3, bots 10/10: too easy for N 80-90 %, Lead target ~2/3).
      "Boiler Stack": {"tnt":10,"L":{"name":"Water Tower","ballTop":"A","tier":"R","hard":false,"hard7":null,"keeps":[],"yaw":0,"tip":"","ftip":"Two legs on one side drop the tank.","base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":2.5},"B":"stiff","C":"stiff","*":"weak","E":"stiff","F":"stiff"},"pad":{"dx":-4,"dz":-5,"r":26},"sol":[["tnt","A:z+",0,1],["tnt","B:z+",0,0],["tnt","B:z+",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","E:z+",0,0]]},"set":[{"id":"A","kind":"wsWaterTower","x":10,"z":0,"gx":5.6,"tmh":4.8},{"id":"B","kind":"wsOreBin","x":-16,"z":-15,"hx":3.8,"hz":3.2,"nb":3,"side":-1,"wc":4157269,"wcD":3036481},{"id":"C","kind":"wsOreBin","x":-7,"z":-16,"hx":3.8,"hz":3.2,"nb":3,"side":1,"wc":4157269,"wcD":3036481},{"id":"E","kind":"g7oCabin","x":-25,"z":1,"hx":2.6,"hz":2.3,"nb":1,"side":-1},{"id":"F","kind":"g7oCabin","x":-10,"z":6,"hx":2.6,"hz":2.3,"nb":1,"side":1}]},   // LIVE (Lead OK 10/12 19:12; ?l9live=1 = old 1.0). L9 Water Tower r1 10/12: 3/3 phê 4.0 (was 7/8 3.4), ball on tank +16.5: copy of lane A entry + tank body member height 1.0 -> 4.8 (same footprint/height, 10 TNT, same legs). Tank share of site mass 3.7 -> ~16 %, so a Ball swing that knocks the tank off scores ~16 % instead of ~4 %.
      "Airfield Tower": {"merge":1,"tnt":7,"parts":{"B":{"x":-19,"z":-8}}},   // LIVE (Lead OK 10/12: r2 TNT 8, 2/3 tight 87/87 + near-miss 78, phê 3.8). L8 Coaling Tower (H) r1+r2 10/12 (Lead: surroundings/TNT only, WIPX until numbers): water tower B from (-13.5,-16) to (-19,-8) so it no longer hides behind the coaling tower (only its cap showed); TNT 11 -> 10 -> 8 (r2, Lead OK: r1 2/3 phê 3.0, wins used 7-9). Bots: base casual 3/5 spread 5/5 (95 %); r1 casual 0/5 (48-84 %), spread 5/5 (99 %).
      "Telephone Exchange": {"tnt":12},   // N r1 10/12 (Lead priority L47, TNT/surroundings only): 10 -> 12. Bots: casual 6/6 at 10 (uses 8); even spread on the 16 ground piers 38 % at 10, 49 % at 13: only a cluster on one face topples it (hero tip rule hold 1.5/3 tested by TUNE: no change, 40 %). Testers 0/3 at 84/76/58: give the near-misses slack.
      "Sky Saucer": {"tnt":12,"parts":{"E":{"x":-14,"z":-20,"tiers":[{"f":2,"cx":2,"cz":2,"mat":"conc","skin":"alt"},{"f":5,"cx":2,"cz":2,"mat":"conc","skin":"alt"}]}}},   // P1 09/12 (Lead card: TNT only, structure untouched): 9 -> 14; casual 0/10 -> 5/10, losses near-miss 75-77 %; 37-58 tester pass 10/12: AI testers 1/3 at 14 (near misses 79-82 %) -> 16 (1/3); spread 14 % -> Lead 10/12 b+c: back block E out from behind the tower, its steel storeys concrete, 12 TNT (RC piers kept, D-blast-RC)
      "Glass Spine": {"tnt":26,"parts":{"A":{"pod":1,"n":10},"L":{"n":2},"R":{"n":2}},"L":{"rcKeep":["core7","hrc"],"ftip":"Hit the core low, at the ground floor. It takes several blasts."}},  // P3 09/12 (Lead card): AI testers 2/3 at 26, 0/3 at 24 -> 25 final (Lead), parked; one fail tip instead of two conflicting ones
      "Long Legs": {"tnt":24,"parts":{"A":{"x":-10,"secs":2},"B":{"x":-22},"C":{"x":22}},"add":[{"id":"D","kind":"g7slab","x":10,"z":0,"hx":3.5,"hz":4.5,"secs":2,"legH":6,"floors":5,"bg0":86,"softDeck":1,"legKey":"concrete"}]},   // N 09/12 round 2 (Lead batch), PARKED, NOT FOR MERGE: two raised blocks on their own legs 20 m apart, 24 TNT. TUNE-env: casual 9/10 (loss 84 %), expert needs 12-15 (was 9), best-3 65 % (gate 3 FAIL: a block tips from one front-leg pair; RULES gate 3 "lever lessons" question open). Rounds: r1 4 sections best-3 70, stiff legs no effect, r2 two blocks 61-65.
      "Ice Rink": {"tnt":11,"parts":{"B":{"n":4,"len":12,"h1":4.4,"h2":3}}},   // LIVE (Lead OK: 2/3, phê 4.0 with Level Art red drums). N r3 10/12 (Lead priority L40, surroundings/TNT only): the brick shield B shorter (17.6 -> 12 m, 4 bays) and a bit lower, so the two end drums show at its sides and only the middle one hides; 9 -> 11 TNT. Old r2 (22 TNT + 6 cottages, 0/3) parked in LV/ice-rink/tester.md + git 5ccf8e2
      "Floodlit Stand": {"tnt":21,"L":{"yaw":0,"layer7":{"keys":["hrc"],"n":3},"rcKeep":["hrc"],"hard7":null,"keeps":[],"tanks":[],"hero":"T","base":{"T":{"preset":"stiff-tip","reach":1.6},"Q":{"preset":"stiff-tip","reach":1.6},"*":"stiff"},"pad":{"dx":0,"dz":-1,"r":28.5},"sol":[["tnt","T:x+",0,0],["tnt","T:x+",0,1],["tnt","Q:x-",0,0],["tnt","Q:x-",0,1],["tnt","U:z+",0,0],["tnt","U:z+",0,1],["tnt","U:z+",0,2],["tnt","V:z+",0,0],["tnt","V:z+",0,1],["tnt","V:z+",0,2]]},"set":[{"id":"T","kind":"wsdFlood","x":-16,"z":0,"hx":2.5,"gh":6,"ns":13,"sh":4.2,"hrc":1},{"id":"Q","kind":"wsdFlood","x":16,"z":0,"hx":2.5,"gh":6,"ns":13,"sh":4.2,"hrc":1},{"id":"S","kind":"g7oStand","x":0,"z":0},{"id":"U","kind":"wsBlock","mat":"concrete","flat":true,"x":-22.5,"z":-9.5,"hx":2.5,"hz":2.5,"nx":3,"ns":4,"seed":2},{"id":"V","kind":"wsBlock","mat":"concrete","flat":true,"x":22.5,"z":-9.5,"hx":2.5,"hz":2.5,"nx":3,"ns":4,"seed":4}]},   // 21 (moved from lane B, Lead 10/12) round 1 WIP: Level Art PICK-21 A + 21c: two Deco floodlight towers on 4 open legs (~62 m, new wsdFlood), the old grandstand between, two 15 m concrete ticket halls behind-outside (3 front legs each); 10 -> 21 TNT
      "Roadside Motel": {"tnt":21,"L":{"yaw":0,"hard7":null,"keeps":[],"tanks":[],"hero":"T","base":{"T":{"preset":"stiff-tip","reach":1.6},"*":"stiff"},"pad":{"dx":0,"dz":0,"r":30},"sol":[["tnt","P:z+",0,2],["tnt","P:z+",0,3],["tnt","T:z+",0,0],["tnt","T:z+",0,1],["tnt","V:z+",0,0],["tnt","V:z+",0,1],["tnt","V:z+",0,2],["tnt","W:z+",0,0],["tnt","W:z+",0,1],["tnt","W:z+",0,2]]},"set":[{"id":"T","kind":"wsdFlood","hotel":1,"x":0,"z":-2.5,"hx":5.5,"hz":3.5,"gh":7,"ns":15,"sh":3.6,"lw":1.2},{"id":"P","kind":"wsBlock","mat":"brick","x":-4,"z":5.5,"hx":18,"hz":3.5,"nx":7,"ns":2,"sh":3.4,"flat":true,"seed":1},{"id":"Q","kind":"wsBlock","mat":"brick","x":-18.5,"z":-4,"hx":3.5,"hz":6,"nx":2,"nz":3,"ns":2,"sh":3.4,"flat":true,"seed":3},{"id":"V","kind":"wsBlock","mat":"concrete","flat":true,"x":18.5,"z":-5,"hx":2.5,"hz":3,"nx":3,"ns":4,"seed":5},{"id":"W","kind":"wsBlock","mat":"concrete","flat":true,"x":24,"z":7,"hx":3,"hz":3,"nx":3,"ns":4,"seed":6}]},   // 22 (moved from lane B, Lead 10/12) round 1 WIP: PICK-22 A + 22c: 1950s hotel slab on 4 legs (~62 m, wsdFlood hotel) behind an L-shaped brick motel (front wing hides the legs), two 15 m concrete blocks right; 10 -> 21 TNT
      "Glass Point": {"tnt":21,"L":{"yaw":0,"hard7":null,"keeps":[],"tanks":[],"hero":"T","base":{"T":{"preset":"stiff-tip","reach":1.6},"*":"stiff"},"pad":{"dx":0,"dz":-1,"r":29},"sol":[["tnt","P:z+",0,1],["tnt","P:z+",0,2],["tnt","T:z+",0,0],["tnt","T:z+",0,1],["tnt","X:z+",0,0],["tnt","X:z+",0,1],["tnt","X:z+",0,2],["tnt","Y:z+",0,0],["tnt","Y:z+",0,1],["tnt","Y:z+",0,2]]},"set":[{"id":"T","kind":"wsdFlood","glass":1,"x":0.5,"z":-4,"hx":5.5,"hz":3,"gh":8.4,"ns":15,"sh":3.6,"lw":1.2},{"id":"P","kind":"wsBlock","mat":"concrete","flat":true,"x":0.5,"z":3.5,"hx":9,"hz":2.5,"nx":4,"ns":2,"sh":4.2,"seed":2},{"id":"B","kind":"wsBlock","mat":"brick","x":-12.9,"z":-3.1,"hx":3,"hz":3,"nx":3,"ns":4,"seed":4},{"id":"C","kind":"wsBlock","mat":"brick","x":13.9,"z":-3.1,"hx":3,"hz":3,"nx":3,"ns":4,"seed":6},{"id":"X","kind":"wsBlock","mat":"concrete","flat":true,"x":-21.5,"z":-11.5,"hx":2.5,"hz":2.5,"nx":3,"ns":4,"seed":3},{"id":"Y","kind":"wsBlock","mat":"concrete","flat":true,"x":21.5,"z":-11.5,"hx":2.5,"hz":2.5,"nx":3,"ns":4,"seed":7}]},   // 23 (moved from lane B, Lead 10/12) round 1 WIP: PICK-23 B + 23c: glass office tower on an open 8.4 m concrete frame (~62 m, wsdFlood glass) behind a 2-storey concrete podium, the old brick wings, two 15 m concrete blocks behind-outside; 12 -> 21 TNT
      "Library": {"tnt":21,"L":{"yaw":0,"layer7":{"keys":["hrc"],"n":2},"rcKeep":["hrc"],"hard7":null,"keeps":[],"tanks":[],"hero":"T","base":{"T":{"preset":"stiff-tip","reach":1.6},"*":"stiff"},"pad":{"dx":0,"dz":0,"r":30.5},"sol":[["tnt","T:x-",0,0],["tnt","T:x-",0,1],["tnt","R:z+",0,0],["tnt","R:z+",0,1],["tnt","Y:z+",0,0],["tnt","Y:z+",0,1],["tnt","Y:z+",0,2],["tnt","Z:z+",0,0],["tnt","Z:z+",0,1],["tnt","Z:z+",0,2]]},"set":[{"id":"T","kind":"wsdFlood","x":14,"z":-0.5,"hx":4.5,"gh":4.5,"ns":15,"sh":3.8,"lw":1.3,"hrc":1},{"id":"R","kind":"g7oRead","x":-4,"z":1},{"id":"Y","kind":"wsBlock","mat":"concrete","flat":true,"x":-23,"z":11,"hx":3,"hz":3,"nx":3,"ns":4,"seed":2},{"id":"Z","kind":"wsBlock","mat":"concrete","flat":true,"x":23,"z":-11,"hx":3,"hz":3,"nx":3,"ns":4,"sh":4.0,"seed":5}]},   // 24 (moved from lane B, Lead 10/12) round 1 WIP: PICK-24 B + 24c: stone-coloured stack tower (~62 m, wsdFlood, open 4.5 m legs) at the head of the old reading hall (it falls left along it), two 15-16 m blocks front-left / back-right; old blue school dropped (PICK-24 has none, it stood where the hall now is); 15 -> 21 TNT
      "Water Tower Hill": {"merge":1,"parts":{"B":{"x":-12.6},"C":{"x":12.6}},"L":{"drop7":{"keys":["hard7e"],"fall":1.5,"armor":0.9},"ftip":"Cut two legs on one side. Drop the tank onto a house.","base":{"A":{"preset":"stiff-tip","reach":1.6,"shove":2.5},"*":"weak"}}},   // 37-58 tester pass 10/12 r1: AI testers 0/3 (tank fell into the 4.8 m gap, whole): houses 2.4 m closer, tank armor 0.97 -> 0.9; r1 testers 1/3 (tower sank straight down, house shells stood) -> r2 tower base stiff-tip (two legs tip it), houses weak
      "Sister Spires": {"merge":1,"L":{"keeps":[{"kind":"keep6","x":-13,"z":-9.5,"floors":2,"cx":2,"cz":2,"fixType":"school","name":"the school","role":"school","p2":{"site":[["pave",0,0,6.4,6,14275262],["fence",-3.2,-2.8,-3.2,2.8],["fence",-3.2,-2.8,3.2,-2.8],["tree",-2.2,-4.4,0.8]]}},{"kind":"keep6","x":17,"z":3,"floors":2,"cx":2,"cz":2,"fixType":"hospital","name":"the hospital","role":"hospital","p2":{"site":[["pave",0,1,6.4,7.2],["bay",0,3.6,4.6,2,1],["hedge",3.2,-2.2,3.2,4.4],["lamp",-2.6,4],["tree",2.2,6,0.8]]}}]}},   // LIVE (Lead OK 10/12: 2/3, phê 3.8, 0 blue in 5 runs). H r1 10/12 (Lead: blue out of the fall line): the school next to the back spire R from x -9 to -13 (lane B: the spire sinks onto it, blue 11-36 %). Bots (TUNE): base casual 3/4 (1 blue loss) + spread 3/4; -13 casual 4/4, spread 0/4 at 40 % (bots noisy here: spread swings 87/39).
      "Deco Needle": {"merge":1,"tnt":6,"L":{"keeps":[{"kind":"keep6","x":-16.5,"z":-3.5,"floors":2,"cx":2,"cz":2,"fixType":"hospital","name":"the hospital","role":"hospital","p2":{"site":[["pave",0,1.2,6.6,7.6],["path",0,4.8,0,9.5,2],["bay",0,3.6,4.6,2,1],["hedge",-3.3,-2.2,-3.3,4.6],["lamp",2.6,4.2],["tree",-4.4,7,0.9]]}},{"kind":"keep6","x":16.5,"z":-3.5,"floors":2,"cx":2,"cz":2,"fixType":"school","name":"the school","role":"school","p2":{"site":[["pave",0,1.2,6.6,7.6,14275262],["path",0,4.8,0,9.5,2],["fence",3.3,-2.2,3.3,4.8],["flag",-2.4,4.2],["bench",1.6,4.2,1],["tree",4.4,7,0.9]]}}]}},   // LIVE (Lead OK 10/12: r2 2/3 tight wins 88-89 %, phê 3.3). H r2 10/12: r1 + TNT 7 -> 6 (both r1 wins left 2 TNT; H near 1/3).
      "Sky Steps": {"merge":1,"parts":{"Q":{"tiers":[{"f":6,"cx":3,"cz":2,"mat":"conc","skin":"full","g":"open","cols":{"0,1":"steel","1,1":"steel","2,1":"steel"}}]}}},   // SH 10/12 last round (Lead (2)): steel tower grid 2x2 -> 3x2, steel legs on the front row only (the back legs hid behind the front ones at yaw 0), back row concrete; lesson kept
      "Grain Elevator": {"merge":1,"L":{"rcKeep":["hrc"]}},   // N 10/12 r1 (Lead / Level Art): the RC piers show their crack stages and keep them (as L44), lesson "cracked concrete stays cracked"
  "Five Eaves": {"tnt":35,"L":{"ftip":"Clear the fallen pieces. They still count."}}    // P3 09/12 round 2: AI testers 2/3 at 36 (too easy for SH); bots at 35: casual 0/10, every loss 84-85 %
    };
    // L8 Coaling Tower TNT 8 -> 7 default (Lead OK 10/12, lane B measure ws-lv-b 6c58100: first try 2/3 -> 1/3, phê 3.67 -> 3.83); ?l8live=1 gives the old 8
    if(/[?&]l9live=1/.test(location.search) && L["Boiler Stack"]) L["Boiler Stack"].set.forEach(function(q){ if(q.id === "A") q.tmh = 1.0; });
    if(/[?&]l8live=1/.test(location.search) && L["Airfield Tower"]) L["Airfield Tower"].tnt = 8;
    // parked / work in progress (not gated): off unless ?wip=1, so a merge of ws-level never ships them (as lane C, Lead 09/12)
    var WIP = ["Long Legs","Floodlit Stand","Roadside Motel","Glass Point","Library"];
    // WIPX: a parked level's next round that replaces its live entry only with ?wip=1 (the live entry stays as it is without it)
    var WIPX = {
      "Grand Arch": {"tnt":14,"L":{"name":"Grain Elevators","tier":"R","hard7":null,"keeps":[],"tip":"","ftip":"Break two legs on one side. It falls there.","base":{"*":"stiff-tip"},"pad":{"dx":0,"dz":0.5,"r":32.5},"yaw":0,"hard":false,"sol":[["tnt","A:x-",0,0],["tnt","A:x-",0,1],["tnt","C:z+",0,0],["tnt","C:z+",0,1],["tnt","D:z+",0,0],["tnt","D:z+",0,1],["tnt","E:z+",0,0],["tnt","E:z+",0,1],["tnt","G:x-",0,0],["tnt","G:x-",0,1],["tnt","H:z+",0,0],["tnt","H:z+",0,1],["tnt","I:z+",0,0],["tnt","I:z+",0,1]]},"set":[{"id":"A","kind":"wsElevator","x":-0.0,"z":0.5,"ns":3,"sh":5.6,"hx":3.0,"c":12597547},{"id":"B","kind":"wsElevator","x":4.95,"z":-4.45,"ns":3,"sh":5.6,"hx":3.0,"c":13734952},{"id":"C","kind":"wsElevator","x":9.9,"z":-9.4,"ns":2,"sh":5.6,"hx":3.0,"c":8952696},{"id":"D","kind":"wsElevator","x":14.85,"z":-14.35,"ns":2,"sh":5.6,"hx":3.0,"c":9539985},{"id":"E","kind":"wsElevator","x":19.8,"z":-19.3,"ns":2,"sh":5.0,"hx":3.0,"c":12597547},{"id":"F","kind":"wsElevator","x":-4.95,"z":5.45,"ns":3,"sh":5.6,"hx":3.0,"c":8952696},{"id":"G","kind":"wsElevator","x":-9.9,"z":10.4,"ns":2,"sh":5.6,"hx":3.0,"c":9539985},{"id":"H","kind":"wsElevator","x":-14.85,"z":15.35,"ns":2,"sh":5.6,"hx":3.0,"c":12597547},{"id":"I","kind":"wsElevator","x":-19.8,"z":20.3,"ns":2,"sh":5.0,"hx":3.0,"c":13734952}]},   // L7 Grain Elevators r1 10/12 (Lead; WIPX until numbers; copy of lane A next 077238e entry + changes): the V (its right line F-I was end-on from the opening view, legs hidden) becomes one straight line of 9, 7 m apart, running across the view so every elevator and its legs show. No yaw (CAM-ONE). TNT 19 -> 14 (r1 at 19: 3/3, used 63-89 %; Lead: in-band version for Khai row 35).
      "Sister Spires": {"merge":1,"L":{"keeps":[{"kind":"keep6","x":-13,"z":-9.5,"floors":2,"cx":2,"cz":2,"fixType":"school","name":"the school","role":"school","p2":{"site":[["pave",0,0,6.4,6,14275262],["fence",-3.2,-2.8,-3.2,2.8],["fence",-3.2,-2.8,3.2,-2.8],["tree",-2.2,-4.4,0.8]]}},{"kind":"keep6","x":17,"z":3,"floors":2,"cx":2,"cz":2,"fixType":"hospital","name":"the hospital","role":"hospital","p2":{"site":[["pave",0,1,6.4,7.2],["bay",0,3.6,4.6,2,1],["hedge",3.2,-2.2,3.2,4.4],["lamp",-2.6,4],["tree",2.2,6,0.8]]}}]},"tnt":6},   // H r2 10/12 (WIPX, Lead OK, run after L56 r2): r1 + TNT 8 -> 6 (r1 wins used 3 and 5 of 8; H near 1/3).
      "Big Bow": {"merge":1,"L":{"keeps":[{"kind":"keep6","x":-15.5,"z":9.6,"floors":2,"cx":2,"cz":2,"fixType":"school","name":"the school","role":"school","p2":{"site":[["pave",0,0.8,6.4,6.6,14275262],["fence",-3.2,-2.4,-3.2,4],["fence",-3.2,4,3.2,4],["flag",2.2,3.2],["tree",-2,3,0.8]]}},{"kind":"keep6","x":-15.5,"z":-9.6,"floors":2,"cx":2,"cz":2,"fixType":"school","name":"the school","role":"school","p2":{"site":[["pave",0,0.8,6.4,6.6,14275262],["fence",-3.2,-2.4,-3.2,4],["bench",1.8,3.4,1],["tree",-2,3,0.8]]}},{"kind":"keep6","x":-4,"z":-5.5,"floors":2,"cx":2,"cz":2,"fixType":"hospital","name":"the hospital","role":"hospital","p2":{"site":[["pave",0,0.8,6.4,6.6],["bay",0,3.4,4.6,2,1],["hedge",3.2,-2.2,3.2,2.6],["lamp",-2.6,3.6]]}}]}},   // SH r1 10/12 (WIPX until numbers; Lead: blue out of the fall line): the two schools beside tower A from x -13/-13.6 to -15.5. Bots (TUNE): base casual 0/4 + spread 0/4, all LOSE on blue 2.4-9.2 %; at -15.5 casual 2/4, spread 4/4 at 86 % (blue 0). -17 was 3/4 + 4/4 (too safe for SH).
    };
    if(!/[?&]wip=1/.test(location.search)) WIP.forEach(function(k){ delete L[k]; });
    else for(var wx in WIPX) L[wx] = WIPX[wx];
    // P0-2 gate A (10/12, look only, physics checked with physprof): CAM-ONE (every level on the one 3/4 camera: no per-level yaw)
    // for this lane's slots, and the yellow pad grown to hold every building (D-blast-PAD) where lv.js check found one outside.
    var LOOK = { yaw0:["Radio Mast","Parachute Tower","Sky Steps","Ice Rink","Glass Spine","Palm House","Telephone Exchange","Five Eaves","Long Legs","Big Bow","High Cistern","Canal Row","Sky Saucer","Deco Needle","Grain Elevator","Sister Spires"],
      pad:{ "The Pencil":{"dx":0,"dz":4.4,"r":18.3}, "The Splinter":{"dx":0,"dz":6.4,"r":18.4}, "Water Tower Hill":{"dx":0,"dz":-1,"r":21.4} } };
    LOOK.yaw0.forEach(function(k){ var e = L[k] = L[k] || { merge:1 }; e.L = e.L || {}; e.L.yaw = 0; });
    for(var pk in LOOK.pad){ var e2 = L[pk] = L[pk] || { merge:1 }; e2.L = e2.L || {}; e2.L.pad = LOOK.pad[pk]; }
    // D-blast-SOLID (Khai 13/12, L2 only): ?solid=1 swaps L2's parts to the solid-block builders (same ids, places, TNT, base rule)
    if(/[?&]solid=1(&|$)/.test(location.search) && window.__wslvLane && window.__wslvLane["Pit Head"]){
      var PH = JSON.parse(JSON.stringify(window.__wslvLane["Pit Head"])); PH.set.forEach(function(q){ if(q.kind === "wsHeadframe") q.kind = "wsdSolidHead"; else if(q.kind === "wsOreBin") q.kind = "wsdSolidBin"; });
      delete PH.L.sol; L["Pit Head"] = PH; }
    var W = window.__wslvLane = window.__wslvLane || {}; for(var k in L) W[k] = L[k];
  })();
  // ---- lane D: per-level RC damage stages (Lead 09/12, option a, ONLY where a level sets L.rcKeep, today L44 Glass Spine).
  //   Each member of the L.rcKeep keys gets the existing RC damage stages of v14 (M14.api.rcDecor: chips + cracks at stage 1, cover
  //   gone + rebar at stage 2, shown by v14's rcStage on damage), read against the member's whole layer7 hp (see below).
  //   No new element (D-blast-NONEW): the same stages the L32 monument piers use. Other levels: no flag, no change (physics hash kept).
  (function(){
    if(typeof detonateAll !== "function" || typeof buildScene !== "function" || typeof M14 === "undefined" || !M14.api || !M14.api.rcDecor) return;
    // RC_K: the stage marks this lane adds are drawn RC_K times bigger (Lead 09/12, L44 testers: "too small at phone size"); only the
    // marks added here (core faces + Level Art strip of a level with L.rcKeep), v14's own rcDecor calls elsewhere are untouched
    var RC_K = 1.8;
    var rcBig = function(b, n0){ for(var q = n0; q < b.kd.length; q++){ var e = b.kd[q]; if(e && e.m14){ e.m14.s.multiplyScalar(RC_K); e.m14.v *= RC_K; } } };
    var keys = function(){ try{ return (typeof L !== "undefined" && L && L.rcKeep) || null; }catch(e){ return null; } };
    window.__laneD = { rc:function(){ var ks = keys() || []; return blocks.map(function(b, i){ return ks.indexOf(b.key) >= 0 ? { i:i, hp:Math.round(b.hp), hp0:b.hp0, l7:b.l7max, dead:!!b.dead, st:b.m14s } : null; }).filter(Boolean); } };   // test read-out (Level probes)
    // layer7 (g7 hard levels) already keeps the damage between blasts: it sets hp0 = hp after each hit, so the v10 restore at BLAST
    // restores the damaged hp. But v14's rcStage reads 1 - hp/hp0, i.e. only THIS blast's share (<= 1/n): stage 1 at most, never
    // stage 2, and the player sees no wear (L44 AI testers 09/12). For the flagged keys the stage reads the whole damage (l7max).
    var dmD = damage;
    damage = function(b, amount, pierce, cause){ var ks = keys();
      if(ks && b && !b.dead && b.l7max != null && ks.indexOf(b.key) >= 0){ b.hp0 = b.l7max; }
      return dmD.apply(this, arguments); };
    var bs = buildScene;
    buildScene = function(P){ var r = bs.apply(this, arguments);
      try{ var ks = P && P.rcKeep; if(ks) blocks.forEach(function(b){ if(ks.indexOf(b.key) < 0 || b.m14s != null) return;
        var w = 2*Math.min(b.half[0], b.half[2]);
        [[1, 0], [-1, 0], [0, 1], [0, -1]].forEach(function(n){ var k0 = b.kd ? b.kd.length : 0; M14.api.rcDecor(b, n[0], n[1], b.spawn.x + n[0]*(b.half[0] + 0.012), b.spawn.z + n[1]*(b.half[2] + 0.012), w); rcBig(b, k0); }); });
        window.__blast && (window.__blast.rcKeepN = ks ? blocks.filter(function(b){ return ks.indexOf(b.key) >= 0; }).length : 0); }catch(e){ window.__laneDerr = String(e && e.stack || e).slice(0, 300); }
      return r; };
    if(typeof LANDMARK_BUILD !== "undefined" && LANDMARK_BUILD.scene === bs) LANDMARK_BUILD.scene = buildScene;
    // the stages must show where the player looks: Level Art draws the core on the street face as a dark strip hosted on the core
    // member (lvart "Glass Spine", a buildScene wrapper made AFTER this file). So at the first level start this wraps buildScene once
    // more (outermost, after the Level Art recipe, still inside the build) and puts the same stages on that strip's face.
    var strip = function(P){ var n = 0, ks = P && P.rcKeep; if(!ks) return 0;
      blocks.forEach(function(b){ if(ks.indexOf(b.key) < 0 || !b.kd) return;
        b.kd.slice().forEach(function(e){ if(e.m14 || e.c !== 0x5A6068 || !e.o || !e.s || e.s.z > 0.5) return;
          var k0 = b.kd.length; M14.api.rcDecor(b, 0, 1, b.spawn.x + e.o.x, b.spawn.z + e.o.z + e.s.z/2 + 0.02, Math.min(e.s.x, 4.6)*0.8); rcBig(b, k0); n++; }); });
      return n; };
    var outer = false;
    if(typeof startLevel === "function"){ var sl = startLevel;
      startLevel = function(){
        if(!outer){ outer = true; var bs2 = buildScene;
          buildScene = function(P){ var r = bs2.apply(this, arguments);
            try{ var n = strip(P); if(window.__blast) window.__blast.rcStripN = n; }catch(e){ window.__laneDerr = String(e && e.stack || e).slice(0, 300); }
            return r; };
          if(typeof LANDMARK_BUILD !== "undefined" && LANDMARK_BUILD.scene === bs2) LANDMARK_BUILD.scene = buildScene; }
        return sl.apply(this, arguments); }; }
  })();
  // ---- lane D builders (copied helper header of wslv-hero.js / lane C; structure = ladder members, everything seen = decor on them; no new member key, D-blast-NONEW)
  (function(){
    if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined" || typeof V5_PARTS === "undefined") return;
    var H = A1.h, kd = l6KdAdd, api = M14.api, mem = H.mem;
    var FN = { "z+":[0, 1], "z-":[0, -1], "x+":[1, 0], "x-":[-1, 0] };
    var PLAIN = { a1mdC:"mdC", a1mdB:"mdB", a1slab:"mdC" };
    var plain = function(n0){ for(var q = n0; q < blocks.length; q++){ var b = blocks[q], pk = PLAIN[b.key]; if(pk && MEMBERS[pk]){ b.key = pk; b.def = MEMBERS[pk]; b.hp = b.hp0 = MEMBERS[pk].hp; } } };
    function onF(b, g, c, u, v, w, h, t, off){ var n = FN[b.a1face]; if(!n) return; var X = !!n[0]; t = t || 0.06; var d = (X ? b.half[0] : b.half[2]) + (off || 0) + t/2;
      kd(b, g, c, b.spawn.x + (X ? n[0]*d : u), b.spawn.y + v, b.spawn.z + (X ? u : n[1]*d), X ? t : w, h, X ? w : t); }
    var L2 = function(w){ return 2*Math.max(w.half[0], w.half[2]); };
    // PICK-21 colours (Level Art 09/12): concrete, grooves / legs, ledges, lamp frame + lamps. No blue, no bright colour.
    var C = { conc:0xCFCAC0, groove:0xA9A398, ledge:0xE3DED4, frame:0x2B2F36, lamp:0xFFD27A, stoneD:0x8E877C, glass:0x6E7F88 };
    // P.hotel (22 "Roadside Motel", PICK-22 A): the 1950s hotel slab on the same frame: ribbon windows, a continuous balcony band on the
    // front, a plant room and a plain sign frame (no letters) on the roof instead of the Deco grooves / crown / lamps.
    // P.glass (23 "Glass Point", PICK-23 B): glass curtain storeys (panes = decor-weight glass members, the concrete frame carries it; RULES §5).
    // ============================================================== 21 "Floodlit Stand" (Level Art pick A, PICK-21.md): a 1930s Deco floodlight
    // tower. Four open concrete legs P.gh high (the lesson: two legs on one side gone -> it falls that way), a transfer deck, P.ns concrete
    // storeys P.sh high round a P.hx square (4 corner piers, concrete panels, a deck), vertical grooves + a horizontal ledge every 3 storeys,
    // a three-step setback crown and the lamp frame on the roof (decor on the roof member).
    V5_PARTS.wsdFlood = function(P){
      var n0 = blocks.length, MT = api.mat("concrete"), hx = P.hx || 2.5, hz = P.hz || hx, GH = P.gh || 6, SH = P.sh || 3.8, NS = P.ns || 13, lw = P.lw || 0.9, y = 0;
      var base = addBlock(0, -0.25, 0, 2*hx + 3, 0.5, 2*hz + 3, "base", {anchor:true}); kd(base, "box", C.stoneD, 0, 0.03, 0, 2*hx + 2.6, 0.06, 2*hz + 2.6);
      var g = H.boxSt({ y0:0, h:GH, hx:hx, hz:hz, nx:2, nz:2, pw:lw, mw:lw, fl:0, MT:MT, deck:"mdC", skin:"open", mat:"concrete", tp:C.groove, td:C.conc, dk:0.7 });
      // P.hrc: the four legs are massive RC (key hrc, the v14 / lane B L18 member: with L.layer7 {keys:["hrc"], n} a leg loses at most 1/n per
      // BLAST and keeps the damage; the v14 RC stages show the wear on the leg faces). No new member key (D-blast-NONEW).
      if(P.hrc && MEMBERS.hrc) g.piers.forEach(function(p){ p.key = "hrc"; p.def = MEMBERS.hrc; p.hp = p.hp0 = MEMBERS.hrc.hp;
        var sx = Math.sign(p.spawn.x - (g.piers.reduce(function(a, q){ return a + q.spawn.x; }, 0)/g.piers.length)) || 1, sz = Math.sign(p.spawn.z - (g.piers.reduce(function(a, q){ return a + q.spawn.z; }, 0)/g.piers.length)) || 1;
        api.rcDecor(p, sx, 0, p.spawn.x + sx*(p.half[0] + 0.02), p.spawn.z, 2*p.half[2]); api.rcDecor(p, 0, sz, p.spawn.x, p.spawn.z + sz*(p.half[2] + 0.02), 2*p.half[0]); });
      g.piers.forEach(function(p){ kd(p, "ibox", C.groove, p.spawn.x, GH/2, p.spawn.z, 2*p.half[0] + 0.1, GH - 0.7, 2*p.half[2] + 0.1); kd(p, "box", C.stoneD, p.spawn.x, 0.35, p.spawn.z, 2*p.half[0] + 0.4, 0.7, 2*p.half[2] + 0.4);
        kd(p, "box", C.ledge, p.spawn.x, GH - 1.0, p.spawn.z, 2*p.half[0] + 0.3, 0.25, 2*p.half[2] + 0.3); });
      g.decks.forEach(function(d){ kd(d, "box", C.ledge, 0, GH - 0.35, 0, 2*hx + 0.4, 0.7, 2*hz + 0.4); });
      y = GH;
      for(var s = 1; s <= NS; s++){
        var st = H.boxSt({ y0:y, h:SH, hx:hx, hz:hz, nx:P.unx || 2, nz:2, pw:0.9, mw:0.85, fl:s, MT:MT, deck:"mdC", skin:P.glass ? "glass" : "wall", mat:"concrete", wall:"cpan", dk:0.35, tp:C.groove, td:C.conc, tw:C.conc });
        if(P.glass){ st.panes.forEach(function(g2){ H.paneDress(g2, y, SH, s); }); st.piers.forEach(function(p){ kd(p, "ibox", C.ledge, p.spawn.x, y + SH/2, p.spawn.z, 2*p.half[0] + 0.12, SH, 2*p.half[2] + 0.12); }); y += SH; continue; }
        st.walls.forEach(function(wl){ var l = L2(wl); onF(wl, "box", C.conc, 0, 0, l, SH - 0.1, 0.03);
          if(P.hotel){ onF(wl, "box", C.groove, 0, 0.25, l - 0.4, 1.6, 0.06); var nw = Math.max(2, Math.round(l/1.6)); for(var q = 0; q < nw; q++){ var u = -l/2 + 0.2 + (q + 0.5)*(l - 0.4)/nw; onF(wl, "box", (q*3 + s*5) % 7 === 0 ? C.lamp : C.glass, u, 0.25, (l - 0.4)/nw - 0.2, 1.4, 0.08); }
            if(wl.a1face === "z+"){ onF(wl, "box", C.ledge, 0, -SH/2 + 0.2, l + 0.3, 0.22, 1.1); onF(wl, "box", 0x5E6B7D, 0, -SH/2 + 0.75, l + 0.3, 0.9, 0.06, 1.05); } return; }
          [-0.28, 0, 0.28].forEach(function(f){ onF(wl, "box", C.groove, f*l, 0, 0.22, SH + 0.02, 0.06); });
          [-0.14, 0.14].forEach(function(f){ onF(wl, "box", (s % 4) ? C.glass : C.lamp, f*l, 0.2, 0.42, SH - 1.4, 0.08); });
          if(s % 3 === 0) onF(wl, "box", C.ledge, 0, SH/2 - 0.15, l + 0.3, 0.3, 0.14); });
        st.piers.forEach(function(p){ kd(p, "ibox", C.groove, p.spawn.x, y + SH/2, p.spawn.z, 2*p.half[0] + 0.1, SH, 2*p.half[2] + 0.1); });
        y += SH; }
      var rf = mem("g7roofL", 0, y + 0.3, 0, 2*hx, 0.6, 2*hz, NS + 1, null, null, C.groove); rf.tint = C.groove;
      var yL;
      if(P.hotel){ kd(rf, "box", C.ledge, 0, y + 0.5, 0, 2*hx + 0.6, 0.5, 2*hz + 0.6); kd(rf, "box", C.groove, -hx*0.4, y + 1.8, -hz*0.2, 3.2, 2.6, 2.6);
        // the plain sign frame on the roof (PICK-22: no letters, a blank face): two posts and a pale panel
        yL = y + 1.0; [-hx*0.45, hx*0.45].forEach(function(x){ kd(rf, "box", C.frame, x, yL + 1.6, hz*0.3, 0.25, 3.2, 0.25); }); kd(rf, "box", C.ledge, 0, yL + 3.6, hz*0.3, hx*1.3, 1.8, 0.25); kd(rf, "box", C.frame, 0, yL + 3.6, hz*0.3 - 0.05, hx*1.3 + 0.3, 2.1, 0.12); yL += 2.6; }
      else { for(var k = 0; k < 3; k++){ var w = 2*hx - 0.7*k, d2 = 2*hz - 0.7*k; kd(rf, "box", k % 2 ? C.ledge : C.conc, 0, y + 0.6 + 0.6 + 1.2*k, 0, w, 1.2, d2); }
        yL = y + 0.6 + 3.6; kd(rf, "box", C.frame, 0, yL + 1.1, 0, 2*hx + 0.6, 2.2, 0.35);
        for(var r = 0; r < 2; r++) for(var c2 = 0; c2 < 4; c2++) kd(rf, "box", C.lamp, -hx - 0.3 + (c2 + 0.5)*(2*hx + 0.6)/4, yL + 0.55 + r*1.1, 0.2, (2*hx + 0.6)/4 - 0.25, 0.8, 0.12); }
      window.__blast.wsinfo = Object.assign(window.__blast.wsinfo || {}, { flood:{ members:blocks.length - n0, top:yL + 2.2 } });
      plain(n0); if(P.bg) blocks.slice(n0).forEach(function(b){ if(!b.anchor) b.bg = P.bg; }); return { w:2*hx + 3, d:2*hz + 3 };
    };
  })();
  // ---- D-blast-SOLID (Khai 13/12, L2 only, ?solid=1): buildings as a few big SOLID timber blocks on a grid (a chunky core that tumbles
  //   whole, no stick frame), wrapped in a decor skin that rides the blocks (boards, trims, windows, roofs, wheels). ?solidglue=0 = no bonds
  //   between blocks (gravity + friction only). Builders wsdSolidHead (headframe) and wsdSolidBin (ore bin); the L2 entry swaps to them.
  (function(){
    if(typeof A1 === "undefined" || !A1.h || typeof M14 === "undefined" || typeof V5_PARTS === "undefined") return;
    var plain = function(){}, kd = l6KdAdd, mem = A1.h.mem, glue = !/[?&]solidglue=0(&|$)/.test(location.search), uid = 0;
    var K = { wood:0xC58B55, woodD:0x8A5A33, plank:0xD3A06A, plankD:0xA9784A, red:0xB8432F, redD:0x8E3324, white:0xF6F2EA, lit:0xFFD98A,
      shingle:0x7C5A3C, shingleD:0x5E4330, stone:0xB9B2A6, iron:0x3B4048, gravel:0xB8AE9B, head:0x9B3B2E, headD:0x742C22, glass:0x6E97AD };
    // one solid block + its skin: boards on the faces that face out (sx/sz sign of the block centre), white corner trims, an optional window
    var block = function(x, y, z, w, h, d, fl, cw, cwD, out, winF){
      var b = mem("wpost", x, y + h/2, z, w, h, d, fl); b.tint = K.woodD; if(!glue) b.bg = "solid" + (uid++);
      out.forEach(function(f){ var X = f[0] !== 0, t = 0.08, ox = X ? x + f[0]*(w/2 + t/2) : x, oz = X ? z : z + f[1]*(d/2 + t/2), L = X ? d : w;
        kd(b, "box", cw, ox, y + h/2, oz, X ? t : L - 0.1, h - 0.06, X ? L - 0.1 : t);
        for(var q = 1; q < 4; q++) kd(b, "ibox", cwD, ox + (X ? f[0]*0.05 : -L/2 + q*L/4), y + h/2, oz + (X ? -L/2 + q*L/4 : f[1]*0.05), X ? 0.03 : 0.08, h - 0.3, X ? 0.08 : 0.03);   // board joints
        kd(b, "box", K.white, ox + (X ? f[0]*0.04 : 0), y + h - 0.12, oz + (X ? 0 : f[1]*0.04), X ? 0.06 : L, 0.18, X ? L : 0.06);   // top trim
        if(winF && winF(f)){ kd(b, "box", K.white, ox + (X ? f[0]*0.07 : 0), y + h*0.55, oz + (X ? 0 : f[1]*0.07), X ? 0.05 : 1.2, 1.3, X ? 1.2 : 0.05);
          kd(b, "box", K.glass, ox + (X ? f[0]*0.1 : 0), y + h*0.55, oz + (X ? 0 : f[1]*0.1), X ? 0.04 : 0.9, 1.0, X ? 0.9 : 0.04); } });
      [[-1, -1], [-1, 1], [1, -1], [1, 1]].forEach(function(c){ kd(b, "ibox", K.white, x + c[0]*(w/2), y + h/2, z + c[1]*(d/2), 0.16, h, 0.16); });
      return b; };
    // a 2 x 2 storey of blocks filling [-hx,hx] x [-hz,hz] at y, height h
    var layer = function(cx, cz, y, hx, hz, h, fl, cw, cwD, winF){ var bs = [];
      [-1, 1].forEach(function(i){ [-1, 1].forEach(function(j){ bs.push(block(cx + i*hx/2, y, cz + j*hz/2, hx - 0.04, h - 0.02, hz - 0.04, fl, cw, cwD, [[i, 0], [0, j]], winF)); }); });
      return bs; };
    V5_PARTS.wsdSolidBin = function(P){
      var n0 = blocks.length, hx = P.hx || 3.8, hz = P.hz || 3.2, SH = P.sh || 3.4, NB = P.nb || 4, y = 0, side = P.side || 1, top;
      var base = addBlock(0, -0.25, 0, 2*hx + 4, 0.5, 2*hz + 4, "base", {anchor:true}); kd(base, "box", K.gravel, 0, 0.03, 0, 2*hx + 3.6, 0.06, 2*hz + 3.6);
      for(var s = 0; s < NB; s++){ var L = layer(0, 0, y, hx, hz, SH, s, P.wc || K.red, P.wcD || K.redD, function(f){ return s > 0 && (f[0] === -side || f[1] === 1); }); top = L; y += SH; }
      var roof = mem("wpost", 0, y + 0.45, 0, 2*hx - 0.1, 0.9, 2*hz - 0.1, NB); roof.tint = K.shingle; if(!glue) roof.bg = "solid" + (uid++);
      kd(roof, "box", K.shingleD, 0, y + 0.45, 0, 2*hx + 0.3, 0.92, 2*hz + 0.3); kd(roof, "cone", K.shingle, 0, y + 0.9 + 1.2, 0, 2*hx + 0.9, 2.4, 2*hz + 0.9, 0, Math.PI/4, 0);
      kd(roof, "box", K.plankD, 0, y + 3.1, 0, 1.4, 0.8, 1.0);   // the vent
      plain(n0); return { w:2*hx + 4, d:2*hz + 4 }; };
    V5_PARTS.wsdSolidHead = function(P){
      var n0 = blocks.length, hx = P.hx || 4.6, SH = P.sh || 4.6, NS = P.ns || 3, tp = P.taper || 0.45, y = 0, s;
      var base = addBlock(0, -0.25, 0, 2*hx + 6, 0.5, 2*hx + 7, "base", {anchor:true}); kd(base, "box", K.gravel, 0, 0.03, 0, 2*hx + 5.6, 0.06, 2*hx + 6.6);
      kd(base, "box", K.stone, 0, 0.18, hx + 2.4, 3.0, 0.36, 2.0); [-1, 1].forEach(function(e){ kd(base, "box", K.iron, e*0.55, 0.1, hx + 2.2, 0.12, 0.08, 4.4); });
      // the lesson storey: 4 chunky solid corner pillars (P.pw wide), so two gone on one side tip the core that way
      var PW = P.pw || 1.9, GH = P.gh || 4.6;
      [-1, 1].forEach(function(i){ [-1, 1].forEach(function(j){ block(i*(hx - PW/2), 0, j*(hx - PW/2), PW, GH, PW, 0, K.woodD, K.wood, [[i, 0], [0, j]]); }); });
      y = GH;
      for(s = 0; s < NS; s++){ var w = hx - s*tp; layer(0, 0, y, w, w, SH, s + 1, K.wood, K.woodD, function(f){ return f[1] === 1; }); y += SH; }
      var wH = hx - NS*tp + 0.2, HH = P.hh || 3.8;
      var house = block(0, y, 0, 2*wH, HH, 2*wH, NS + 1, K.head, K.headD, [[1, 0], [-1, 0], [0, 1], [0, -1]], function(f){ return f[1] !== 1; });
      kd(house, "box", K.headD, 0, y + 1.1, wH + 0.06, 1.6, 2.2, 0.08);   // hoist doors
      y += HH; var hood = mem("wpost", 0, y + 0.4, 0, 2*wH - 0.2, 0.8, 2*wH - 0.2, NS + 2); hood.tint = K.shingle; if(!glue) hood.bg = "solid" + (uid++);
      kd(hood, "cone", K.shingle, 0, y + 1.6, 0, 2*wH + 0.8, 1.8, 2*wH + 0.8, 0, Math.PI/4, 0);
      [-1, 1].forEach(function(e){ kd(hood, "cyl", K.red, e*1.1, y + 3.3, 0, 2.6, 0.22, 2.6, Math.PI/2, 0, 0); kd(hood, "cyl", K.iron, e*1.1, y + 3.3, 0, 0.5, 0.4, 0.5, Math.PI/2, 0, 0); });   // the two sheave wheels
      plain(n0); return { w:2*hx + 6, d:2*hx + 7 }; };
  })();
  // ---- D-blast-THICK (Khai 11/12, Lead job): ?thick=1 = every building's members twice as thick + one interior wall per storey.
  //   Test flag only (default off). Runs just before linkAll(): resizes members in place (outer faces kept, growth goes inward),
  //   trims anything the growth overlaps (slab > post > wall), adds an interior wall per storey, so nothing overlaps at rest.
  (function(){
    if(!/[?&]thick=1(&|$)/.test(location.search)) return;
    var TH = { wpost:"post", wwall:"wall", mdW:"slab", g7roofL:"slab" }, PRI = { slab:3, post:2, wall:1 }, lk0 = linkAll;
    var st = window.__thick = { resized:0, walls:0, trims:0, err:null };
    var HPM = +((location.search.match(/[?&]thickhp=([0-9.]+)/) || [])[1]) || 1;   // optional: member hit points x HPM (geometry alone does not change TNT damage)
    var box = function(b){ return { b:b, c:[b.spawn.x, b.spawn.y, b.spawn.z], h:b.half.slice(), t:TH[b.key] || "other", ch:false }; };
    var thick = function(){
      var G = {};
      blocks.forEach(function(b){ if(b.anchor || b.keep || b.prop || b.bid == null || b.dead) return; (G[b.bid] = G[b.bid] || []).push(box(b)); });
      Object.keys(G).forEach(function(bid){ var A = G[bid], x0 = 1e9, x1 = -1e9, z0 = 1e9, z1 = -1e9;
        A.forEach(function(q){ x0 = Math.min(x0, q.c[0] - q.h[0]); x1 = Math.max(x1, q.c[0] + q.h[0]); z0 = Math.min(z0, q.c[2] - q.h[2]); z1 = Math.max(z1, q.c[2] + q.h[2]); });
        var mx = (x0 + x1)/2, mz = (z0 + z1)/2, inw = function(q, k, d){ var m = k === 0 ? mx : mz; q.c[k] += (q.c[k] < m ? 1 : -1)*d; };
        // 1) grow, keeping the outer face: posts x and z, walls their thin axis, slabs downward (top face kept)
        A.forEach(function(q){
          if(q.t === "post"){ [0, 2].forEach(function(k){ inw(q, k, q.h[k]); q.h[k] *= 2; }); q.ch = true; }
          else if(q.t === "wall"){ var k = q.h[0] < q.h[2] ? 0 : 2; inw(q, k, q.h[k]); q.h[k] *= 2; q.ch = true; }
          else if(q.t === "slab"){ q.c[1] -= q.h[1]; q.h[1] *= 2; q.ch = true; } });
        // 2) interior wall per storey: along the longer axis through the middle, between that storey's posts, cut around posts on the line
        var F = {}; A.forEach(function(q){ if(q.t === "post") (F[q.b.floor || 0] = F[q.b.floor || 0] || []).push(q); });
        Object.keys(F).forEach(function(f){ var P = F[f]; if(P.length < 4) return;
          var a0 = 1e9, a1 = -1e9, c0 = 1e9, c1 = -1e9, y0 = 1e9, y1 = -1e9, ax = (x1 - x0) >= (z1 - z0) ? 0 : 2, cx = 2 - ax;
          P.forEach(function(q){ a0 = Math.min(a0, q.c[ax] - q.h[ax]); a1 = Math.max(a1, q.c[ax] + q.h[ax]); c0 = Math.min(c0, q.c[cx] - q.h[cx]); c1 = Math.max(c1, q.c[cx] + q.h[cx]); y0 = Math.min(y0, q.c[1] - q.h[1]); y1 = Math.max(y1, q.c[1] + q.h[1]); });
          var c = (c0 + c1)/2, T = 0.52, segs = [], s = a0 + 0.02, e = a1 - 0.02;
          P.filter(function(q){ return Math.abs(q.c[cx] - c) < q.h[cx] + T/2 + 0.02; }).map(function(q){ return [q.c[ax] - q.h[ax] - 0.02, q.c[ax] + q.h[ax] + 0.02]; })
            .sort(function(p, r){ return p[0] - r[0]; }).forEach(function(r){ if(r[1] <= s || r[0] >= e) return; if(r[0] > s) segs.push([s, r[0]]); s = Math.max(s, r[1]); });
          if(s < e) segs.push([s, e]);
          segs.forEach(function(g){ if(g[1] - g[0] < 0.6) return; var q = { b:null, c:[0, (y0 + y1)/2, 0], h:[0, (y1 - y0)/2 - 0.02, 0], t:"wall", ch:true, add:+f };
            q.c[ax] = (g[0] + g[1])/2; q.h[ax] = (g[1] - g[0])/2; q.c[cx] = c; q.h[cx] = T/2; A.push(q); }); });
        // 3) trim overlaps: the lower-priority member gives way along the axis of least overlap (2 passes)
        for(var pass = 0; pass < 3; pass++) for(var i = 0; i < A.length; i++) for(var j = i + 1; j < A.length; j++){ var p = A[i], r = A[j]; if(!p.ch && !r.ch) continue;
          var pen = [0, 1, 2].map(function(k){ return Math.min(p.c[k] + p.h[k], r.c[k] + r.h[k]) - Math.max(p.c[k] - p.h[k], r.c[k] - r.h[k]); });
          if(Math.min(pen[0], pen[1], pen[2]) <= 0.005) continue;
          var lo = (PRI[p.t] || 4) < (PRI[r.t] || 4) ? p : (PRI[r.t] || 4) < (PRI[p.t] || 4) ? r : (p.ch ? p : r), hi = lo === p ? r : p, k = pen.indexOf(Math.min(pen[0], pen[1], pen[2])), d = pen[k] + 0.01;
          if(lo.h[k] - d/2 < 0.05) { lo.dead = true; continue; }
          lo.h[k] -= d/2; lo.c[k] += (lo.c[k] < hi.c[k] ? -1 : 1)*d/2; lo.ch = true; st.trims++; }
        // 4) apply
        A.forEach(function(q){ if(!q.ch) return;
          if(!q.b){ if(q.dead) return; var w = addBlock(q.c[0], q.c[1], q.c[2], 2*q.h[0], 2*q.h[1], 2*q.h[2], "wwall", { floor:q.add, hpMul:HPM }); w.bid = bid; st.walls++; return; }
          var b = q.b; if(q.dead){ q.h = q.h.map(function(v){ return Math.max(v, 0.05); }); }
          var m0 = b.mass; world.removeRigidBody(b.rb); if(colMap[b.col.handle]) delete colMap[b.col.handle];
          var bb = makeBody(b.key, q.c[0], q.c[1], q.c[2], 2*q.h[0], 2*q.h[1], 2*q.h[2], false); b.rb = bb.rb; b.col = bb.col; b.half = q.h;
          b.spawn.set(q.c[0], q.c[1], q.c[2]); b.P.copy(b.spawn); b.P0.copy(b.spawn);
          b.mass = b.def.density*bodyVolume(b.key, 2*q.h[0], 2*q.h[1], 2*q.h[2]); structuralMass += b.mass - m0;
          if(isColumn(b) && (b.def.bond === "concrete" || b.def.bond === "masonry")){ bb.col.setActiveEvents(RAPIER.ActiveEvents.CONTACT_FORCE_EVENTS); bb.col.setContactForceEventThreshold(CRUSH_N*0.5); colMap[bb.col.handle] = b; }
          if(HPM !== 1) b.hp *= HPM; st.resized++; });
      });
    };
    linkAll = function(){ try{ thick(); }catch(e){ st.err = String(e && e.stack || e).slice(0, 300); } return lk0.apply(this, arguments); };
  })();
  // ---- end main/wslv-lane-d.js
