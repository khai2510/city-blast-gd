# WS-TUNE-1-10: trial tuning of levels 1–10 against STANDARD-1204 (04/12)

These are trial changes made at load time (`tune.js` injects them at the fx1203c TUNE hook, by level name). Nothing is in `src/` yet.
Measure: `dist.js <game.html> <levels> <out.jsonl> 5 casual`. Each level gets 5 casual players, each on their first attempt (Khai: about 5 players, at most 10).

| Slot | Baseline (10 casual) | Round 2 change | Round 2 (5 casual) |
|---|---|---|---|
| 1 Twin Mills | win 100 %, used 75 %, 4 TNT | none: a teach level, 4 TNT kept (Khai) | – |
| 2 Pit Head | 100 %, used 70–80 % | headframe hx 2.6→3.8, hz 2.4→3.6, lh 5.6→7.6 | 5/5, used 60–90 % |
| 3 Market Hall | 100 %, used 50–67 %, 6 TNT | TNT 6→10; n 3→5, hz 6→7.2, ph 5.4→6.2 | 5/5, used 60–100 % |
| 4 Hop Kiln | 100 %, used 70–100 % | hx 3→4.2, kh 5→7.2 | 5/5, used 60–90 % |
| 5 Shot Tower | **60 %**, used 100 % | TNT 11→13 (round 1) | **4/5 = 80 %** ✓, used 77–100 % |
| 6 Gas Works | 100 %, used 47–56 %, 17 TNT | TNT 17→11 | 5/5, used 73–91 % ✓ |
| 7 Grand Arch (Hard) | bot 10 %, tester agent 30 % | none | – |
| 8 Airfield Tower | 100 %, used 60–100 % | hx 3→4.2, sh 3.3→4.5 | 5/5, used 50–80 % |
| 9 Boiler Stack | 100 %, used 82–96 % | n 6→8 | 5/5, used 73–100 % ✓ |
| 10 Monorail Station | 100 %, used 71 %, 7 TNT | TNT 7→10; hx 4.2→6, hz 2.6→3.2 | 5/5, used 60–100 % |

Result so far: the TNT-used band is met on 5, 6 and 9; first-try win is met on 5 only. A bigger hero alone does not make the casual
player fail, because the casual player puts all the remaining TNT on the feet in wave 2. Next lever: a lesson that the feet alone do not
answer (L32 method: RC piers, the storey rule, side buildings with roles). Widening a hero makes the camera pull back, so it does not look more massive: add height instead.

## Round 3 (04/12): go by the tester agent's days, no new bot runs (Khai)

Khai: "the testers already ran it many times; use those numbers". The tester agent's first tries, 24/11–03/12 (floormen feedback/<day>/user.md):
L1 9/10 · L2 10/10 · L3 6/10 · L4 10/10 · L5 6/10 · L6 10/10 · L7 (Hard) 3/10 · L8 9/9 · L9 6/9 · L10 9/9. TNT noted: L3 4 of 6, L10 5 of 7.
In the band: 1 and 7. A little hard: 3, 5, 9. Too easy: 2, 4, 6, 8, 10.
Round 3 = round 2, except that Boiler Stack (9) is no longer made bigger (that went the wrong way for a level the tester already found hard): TNT 11→12 only.
The real check is the tester agent's next daily run on this build.
