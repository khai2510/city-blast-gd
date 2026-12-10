# Tester AI · slot 4 Lighthouse (lane A, 09/12, play.js, clean build ws-lv-a, round 4, 13 TNT)

| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| 1 | win | 96 | 10/13 | 2 | easy | 4 | lighthouse collapsing after leg TNT |
| 2 | win | 99 | 13/13 | 4 | ok | 4 | mid-height TNT only half-breaks towers |
| 3 | win | 97 | 11/13 | 2 | easy | 4 | camera turn showed the second house |
| 4 | win | 99 | 13/13 | 3 | ok | 4 | 2 TNT jumped 56 → 99 % |
| 5 | win | 98 | 9/13 | 2 | easy | 3 | some taps placed nothing (UI) |
First try 5/5 (band 80–90 %, upper side). TNT used on wins 69–100 %.

(round 4 total: 5 people, 5/5 first try, phê 3.8)

# Round 5 (10/12): lighthouse pair reach 1.6 -> 2.6, "spread" testers (Lead: all TNT spread over every building, one blast)

Why: a new tester on next f852714 lost 3/3 (35/74/74 %): spread players rarely put 2 TNT on side-by-side lighthouse legs.

| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| 1 | win | 96 | 13/13 | 1 | easy | 4 | split 2/2/3/2/4, 4 on the lighthouse front legs; one big chain |
| 2 | win | 98 | 13/13 | 1 | easy | 4 | 4 on the lighthouse; "double-tap" hint bubble covered its legs (UI) |
| 3 | lose | 40 | 13/13 | 1 | unfair | 2 | placed from the turned view: 2 on far-apart lighthouse legs (orange bath house hides the rest); tip "Two nearby legs topple the lighthouse." read as fair |

Probe, 8 seeded random-face spread plans of 13 TNT: wins 4/8 -> 8/8. Bot spread gate (ws-level gate.js): 98 % before, 100 % after (EASY, side gate, not blocking).
Lead target "spread testers win first try >= 2/3": 2/3.

TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.3/5

# New-player run (lane A, 10/12: first-time-player session L1->L6 in order, next 1a07ea6, fixed play.js; 3 fresh players: casual / careful / impatient; seconds include the tester's thinking)
| Player | First try | Tries | Blasts | TNT | Seconds | Phê |
|---|---|---|---|---|---|---|
| casual | yes | 1 | 2 | 13/13 | 81 | 3 |
| careful | yes (89.7 %) | 1 | 1 | 11/13 | 87 | 4 |
| impatient | yes | 1 | 3 | 13/13 | 96 | 3 |
Confusing: each camera angle hides one building (back house at the start, a tower behind the lighthouse after rotating); the lighthouse base survived 3 TNT; leftover bits cost extra blasts.
TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.3/5

<!-- merged by Lead 10/12: ws-level notes below -->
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
<!-- merged by Lead 10/12: ws-lv-a notes below -->
# Re-test 10/12 on next 99b0d4e (lane D r1 live: 12 TNT), 3 fresh players who cleared L1-3
| Player | First try | Blasts | TNT | Seconds | % per blast | Phê |
|---|---|---|---|---|---|---|
| casual | yes | 1 | 11/12 | 65 | 98.9 | 3 |
| careful | yes | 2 | 12/12 | 125 | 45 → 94 | 4 |
| impatient | yes | 3 | 12/12 | 122 | 66 → 72 → 93 | 4 |
Where the short blasts came from (no losses): 1 TNT on one leg of a 4-legged building leaves it standing (green tower leaning, both stilt houses) (2/3); the two middle stilt houses overlap on screen, so taps go to the wrong house's legs (2/3); the impatient player skipped the small houses in blast 1. The yellow tower falls from 1 TNT while the look-alike green one does not ("felt random").
Casual: "looks scary, plays easy, no real puzzle". 85 % target only visible during a blast (3/3).
TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.7/5

# Re-test 10/12 on next cd24fec with &fx1275=1 (dust puff + x1.8 scorch + small camera kick when one charge kills a leg and the building stays up), 3 fresh players; each put ONE TNT on a single leg in blast 1
| Player | First try | % per blast | TNT | Phê | Did the single TNT read as "something happened"? |
|---|---|---|---|---|---|
| casual | win | 52 → 98 | 12/12 | 4 | yes: green tower lost the leg and leaned ("I could tell it was hurt") |
| careful | win | 44 → 98 | 12/12 | 4 | kind of: yellow tower straight on 3 legs, dark patch ("only if you look for it") |
| impatient | lose 75, win 99 on retry | 32 → 75 · 74 → 99 | 12/12 | 3 | barely: lighthouse unmoved, scorch + 2 chips ("felt like that TNT was wasted") |
Reads only where the lost leg makes the building lean; camera kick not seen in any run (stills / slow container).
TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.7/5
