# Tester AI · slot 4 Lighthouse (lane A, 09/12, play.js, clean build ws-lv-a, round 4, 13 TNT)

| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| 1 | win | 96 | 10/13 | 2 | easy | 4 | lighthouse collapsing after leg TNT |
| 2 | win | 99 | 13/13 | 4 | ok | 4 | mid-height TNT only half-breaks towers |
| 3 | win | 97 | 11/13 | 2 | easy | 4 | camera turn showed the second house |
| 4 | win | 99 | 13/13 | 3 | ok | 4 | 2 TNT jumped 56 → 99 % |
| 5 | win | 98 | 9/13 | 2 | easy | 3 | some taps placed nothing (UI) |
First try 5/5 (band 80–90 %, upper side). TNT used on wins 69–100 %.

TỔNG: người 5 · thắng lần đầu 5/5 · phê 3.8/5

## Level D r1 10/12 (Lead: Khai focus L1–10) — ws-level 91086f5 (WIPX, ?wip=1) on next 7764b06 (lvart L4 recolour + GD-42 pads included)
Change: no yaw (CAM-ONE). Side buildings re-spaced so none hides behind another from the opening view: E (-14,3)→(-20,6), F (2,5)→(-4,6), B (-21,-16)→(-12,-14), C (-7,-16)→(-1,-15). TNT 13 → 11. Hero untouched.

| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| b (spreader) | thua | 49.1 | 11/11,1w | 4 | TNT on the walls; saw 5, nothing hidden (2 brown houses overlap a little); run 2 win 98.2 % on the stilts |
| c (impatient) | thua | 71 | 11/11,2w | 4 | TNT on the lighthouse body; saw 5, nothing hidden; run 2 win 99 % (two front legs) |
| a (careful) | thua | 80.9 | 11/11,2w | 4 | house frames survived; one brown house partly behind the orange tower; run 2 win 93.8 % (lighthouse legs) |

Before (Lead, today): 3/3, phê 3.3, each camera angle hides one building. Now 0/3 (49 / 71 / 80.9), phê 4.0, all 3 won run 2 after the lose tip; all saw all 5 buildings.

### RULES §9 gates (r1 vs before)
| # | Gate | Before (13 TNT) | r1 (11 TNT) | Pass |
|---|---|---|---|---|
| 3 | best 3 TNT, one blast (< 50 %) | 38 % | 46 % | PASS both |
| 4 | half the TNT, one blast (< 85 %) | 40 %, 0/10 | 39 %, 0/10 | PASS both |
| 6 | casual bot first try (band 80–90 %) | 5/5 | 5/5 | above band both |
| — | spread bot (gate.js / bots.js) | 100 % / lose 80 % (5/5) | 99 % / win 98–99 % (5/5) | spread now wins (all legs reachable) |
| 7 | TNT used on a win (70–80 %) | casual 8–9/13 = 62–69 % | casual 8–11/11 = 73–100 % | r1 closer |
| 8 | tester AI (≥ 3, in band, phê ≥ 4) | 3/3, phê 3.3 | 0/3, phê 4.0 | phê PASS, first try below band |
| A, 9, 10 | architecture / physprof / score | not changed by this round (hero untouched; only positions + TNT) | — | — |

Reading: readability fixed and phê up, but first try overshot from 3/3 to 0/3 (target ~2/3). Every loss is the lesson (legs, not walls/body) and all are recovered on run 2; the near-miss (80.9 %) suggests 12 TNT would land near 2/3.

TỔNG: người 3 · thắng lần đầu 0/3 · phê 4.0/5

## Level D r1 at 12 TNT (Lead 10/12, same round) — ws-level 705f148 (WIPX) on next 7764b06

| Người | Kết quả lần đầu | % | TNT · đợt | Phê | Ghi chú |
|---|---|---|---|---|---|
| c (impatient) | thắng | 94.2 | 11/12,2w | 4 | 2 brown houses overlap a little; "a bit easy" |
| b (spreader) | thua | 61 | 12/12,1w | 4 | walls; run 2 63 % (legs, wrong side); run 3 win 92 % (legs facing the cluster) |
| a (careful) | thua | 83.4 | 12/12,2w | 3.5 | 2 % short; run 2 win 98.3 % (two neighbouring lighthouse legs) |

First try 1/3, phê 3.8; all saw 5 buildings. Lead condition (1–3/3, phê ≥ 3.7) met → live.
Note: "Two nearby legs" doesn't say which side (fail tip is Khai's row 24, not changed).

TỔNG: người 3 · thắng lần đầu 1/3 · phê 3.8/5

## Lane A fresh players on next (Lead 10/12 10:23): 3/3 first try (98.9 / 94 / 93), phê 3.7. With Level D's 1/3 → 4/6 overall, in band for Normal: L4 stays, no r2.
Notes for a later r2 only if L4 leaves the band: (b) the two middle stilt houses overlap on screen and taps go to the wrong one → move one stilt house apart; (c) the yellow tower drops from 1 TNT while the look-alike green one does not → feels random (colour/material cue = Level Art).
