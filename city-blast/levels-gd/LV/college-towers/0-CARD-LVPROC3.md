# Slot 19 · College Towers · card (lane A, D-blast-LVPROC3, 10/12) — PARKED after 2 rounds, behind ?wip=1

Brick stage, tier N. Brief: ART-BRIEF.md (twin Gothic towers + low cloister + hospital). Lesson (LEVEL-STATUS): "It falls toward the legs you break. Turn around."
Built in `src/main/wslv-lane-a.js` (data key "Valley Station", WIP list): `laGothTower` = copy of lane B's `wsbGothTower` (+ P.gnx ground grid,
P.spire slate). Twins 46.4 / 42.6 m (12 / 11 storeys at 3.75 m, 7 × 7 m, ground 2 × 2 piers = 2 TNT a tower), six 4-storey college halls (`laBlock`,
15.6 m) on two 45° arms, protected hospital (`keep6`, fixType hospital, no cross). 21 TNT. Brief deviation: the 1.5-storey cloister would fail the
brick side-building minimum (15 m, RULES §4), so halls are 4 storeys.

| Gate | R1 (twins side by side, hospital centre) | R2 (twins staggered 10 m, hospital centre between the fall bands) |
|---|---|---|
| architecture | ✓ (46.4 m, halls 15.6, 431 bodies, layout ≠ 18/20) | pad: hall H 0.5 m off r 33 |
| 1 rest | 0 | 0 |
| 3 best 3 | 67 % ✗ (tower onto tower) | 69 % ✗ (near tower sideways down its hall arm C-D-E) |
| 4 half | 89 % ✗ | 73 % ✓ |
| 6 casual | 9/10 | 7/10 ✗ |
| 7 TNT used | 60 % ✗ | 56 % ✗ |
| chain / collapse | A→H / 44–89 % | B→C / 58–91 % |

Why it does not converge: a 46 m tower falling sideways reaches 46 m; any hall arm that starts beside a tower lies in that band and goes in one
blast, so 2 TNT clears tower + 3 halls. Needs a layout where no hall row lines up with a tower face (e.g. halls behind the towers, or a
square quad with the towers on its back corners facing out), or Khai's lever decision (row 15). Image: `LV/college-towers/check-compare.png`.
