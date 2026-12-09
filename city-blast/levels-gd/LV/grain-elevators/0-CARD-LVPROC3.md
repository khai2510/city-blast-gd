# Slot 7 · Grain Elevators · card (lane A, D-blast-LVPROC3, 09/12)

Stage: wood. Tier: R (relief, "phá đã tay", after the Normal run 4–6, before Hard 8). Slot 7.
Card: lane A writes, Lead approves (LVPROC3). Sent to the Lead 09/12; no reply after 30 min → built.

## 1. Card
| Item | Content |
|---|---|
| Lesson (1 line) | none (relief). Fail line kept: "Break two legs on one side. It falls there." |
| Feel | "I just felled a whole yard of silos." |
| Wow | A "^" chevron of 9 timber grain elevators stepping up to the tall middle three; tip one the right way and it takes the next one with it. |
| First try fails because | bombs spread one per tower: one leg is rarely enough, so towers lean and stay up and the TNT runs out |
| TNT | 19 (RULES §3 slots 2–11 ≥ 10). Used on a win: 70–80 % |
| First-try win band | 80–90 % (relief) |
| New | nothing (D-blast-NONEW) |

## 2. Architecture (RULES §4; relief: 9–12 buildings, 15–25 m, OPEN)
| Item | Content |
|---|---|
| Style | prairie railway grain elevators, timber, early 1900s |
| Silhouette | 9 tall square towers on braced timber legs in a "^" chevron, highest in the middle |
| 3 details | 1. braced 4-leg timber undercroft on stone pads · 2. board-and-batten shaft with a white sign band · 3. headhouse cupola + iron spout |
| Heights | A, B, F 21.3 m · C, D, G, H 15.7 m · E, I 14.5 m (0.5 m under the OPEN relief 15 m; lv.js exempts R) |
| Material | wood (`wpost` legs, `wwall` shaft); builder `wsElevator` unchanged (hx 2.6 → 3.0: legs 5.1 m apart, RULES/skill 4.5 "≥ 5 m") |
| Different from 6 / 8 | 6 Seaside Pier: one row + tall pavilion (layout check 50 %); 8 Coaling Tower: trestle + 2 towers (40 %) |

## 3. Layout (RULES §6, yaw 0)
Apex A (0, −14.5); two arms of 4 at 45°, 9 m apart: B/F (∓6.4, −6.6), C/G (∓12.7, −0.3), D/H (∓19.1, 6.1), E/I (∓25.5, 12.5). Pad (0, 0.5) r 32.5.
At 45° a tower that falls along a face misses its neighbour, so chains happen only when the player aims them (A z+ → B, C corner → D, G → F).
Opening view: every leg visible (screen gap between neighbours ≈ 0.9 m).

## 4. Rounds (lv.js check: bots 10 casual + 3 expert, gate.js 30/30)
| Gate | R0 next (12 towers, 2 rows, yaw −0.6, 15 TNT) | R1 chevron 30°, 6.6 m, 16 TNT | R2 wider towers, 18 TNT | R3 45°, 9 m, 19 TNT | **R4 apex back 1.5 m, pad 32.5** |
|---|---|---|---|---|---|
| CAM-ONE | FAIL −0.6 | 0 | 0 | 0 | **0** |
| pad | ok | E, I out | ok | E, I out | **ok** |
| 1 rest | 0 % | 0 % | 0 % | 0 % | **0 %** |
| 3 best 3 | 48 % | 51 % | 63 % | 37 % | **39 %** |
| 4 half | 88 % | 99 % | 99 % | 88 % | **61 % (9 TNT)** |
| 6 casual first try | 10/10 | 10/10 | 10/10 | 10/10 | **10/10** |
| 7 TNT used | 83 % | 69 % | 59 % | 75 % | **75 %** |
| §8 big collapse | yes | yes | yes | yes | **yes (52–99)** |
| §8 chain | A→B | A→B | A→B | C→D | **A z+ → B** |
| layout vs 6 | SAME (100 %) | 0 % | 50 % | 50 % | **50 % (differs)** |
| hidden legs | back row hidden | none | none | none | **none** |
