# Tester AI · slot 5 Red Barn (lane A, 09/12, play.js, clean build ws-lv-a)

## Round 3: barn back-right, 4 stave silos on a 45° diagonal (back-left → front-right), silos stiff-tip, 15 TNT, 5 runs
| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| 1 | win | 98 | 15/15 | 4 | hard | 3 | front view makes the 4 silos look stacked |
| 2 | lose | 38 | 15/15 | 4 | hard | 2 | silo drums seemed floating, roofs vanished |
| 3 | win | 97 | 11/15 | 2 | easy | 5 | rotated, saw four silos, all crashed together |
| 4 | lose | 44 | 15/15 | 4 | hard | 2 | mid-body TNT only pops roofs |
| 5 | win | 99 | 15/15 | 3 | ok | 4 | rear silo hidden behind the barn |
First try 3/5 = 60 %. After the opening camera's 45° turn the diagonal of silos lines up with the view: they read as one stacked tower.
→ Round 4: mirror the farm (silos back-right → front-left, barn back-left) so the diagonal crosses the turned view.

TỔNG: người 5 · thắng lần đầu 3/5 · phê 3.2/5

## Round 4: farm mirrored (silos back-right → front-left, barn back-left), 15 TNT, 5 runs
| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| 1 | win | 99.7 | 15/15 | 3 | ok | 4 | three silos crash down in one chain |
| 2 | win | 99.7 | 15/15 | 3 | ok | 4 | whole silo row flattened by the 2nd blast |
| 3 | win | 87 | 15/15 | 4 | hard | 3 | wall hits only blew roofs off |
| 4 | lose | 53 | 15/15 | 1 | hard | 2 | all 15 TNT in one blast on bodies |
| 5 | win | 99.3 | 12/15 | 2 | easy | 5 | barn tipping over on its legs |
First try 4/5 = 80 % (round 3: 3/5). Silos fall reliably to two legs side by side; the barn's legs are harder to see.

TỔNG: người 5 · thắng lần đầu 4/5 · phê 3.6/5

## Barn-visibility fix (Level Art review): barn 4 m left, front silo 2 m right, 15 TNT, 3 runs
win 92 % 8/15 · lose 66 % 15/15 (mid-height TNT only punched holes) · win 92 % 12/15 → 2/3; phê 4, 2, 4.
With round 4 (same level, barn only moved): 6/8 = 75 %. lv.js on this build: used 80 %, best-3 39 %, half 66 %, casual 10/10.

# LVPROC3 spread rounds (10/12; Lead: bots.js spread 66 % = wall)

- Cause: in the opening 45-degree view the 4 silos stand in one row square to the camera, with the barn right behind them. The tap bot's barn picks fell off-screen and the barn stood (13/64 down) in every run.
- R1 (26a010e): barn moved past the end of the silo row to (-22, 8), pad (-2, -1.5) r 32. bots.js spread 66 -> 86 % (3/3 wins). lv.js: casual 10/10, used 83 % (band 70-80, over by 3), best3 39 %, half 66 %, chain A:x+ -> F, rest 0.
- R2: 16 TNT gave used 75 %, but half-TNT 99 % (gate 4 FAIL) and spread 99 % (EASY), so reverted to 15 TNT (3a0c263).

AI spread testers on R1 (15 TNT):

| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| 1 | win | 95 | 15/15 | 1 | easy | 4 | opening view: all 4 silos + most of the barn visible |
| 2 | lose | 32 | 15/15 | 1 | unfair | 1 | turned +160: the silos line up one behind another, only the front silo's legs reachable |
| 3 | lose | 64 | 15/15 | 1 | hard | 2 | far side: 4th silo hidden behind the barn; tip "Each silo needs two legs on one side." felt unclear |

TỔNG: người 3 · thắng lần đầu 1/3 · phê 2.3/5

# New-player run (lane A, 10/12: first-time-player session L1->L6 in order, next 1a07ea6, fixed play.js; 3 fresh players: casual / careful / impatient; seconds include the tester's thinking)
| Player | First try | Tries | Blasts | TNT | Seconds | Phê |
|---|---|---|---|---|---|---|
| casual | no (82 %) | 2 | 2 | 15/15 | 215 | 4 |
| careful | yes | 1 | 1 | 11/15 | 91 | 3 |
| impatient | yes | 1 | 2 | 11/15 | 67 | 4 |
Confusing (3/3): the red barn the level is named after is hidden behind the silos; nothing says you can rotate. The lose tip 'Each silo needs two legs on one side' was the most useful line of the session, but only after a loss. Lose card '+1 TNT · 150 · NEED MORE' not understood.
TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.7/5

# Re-test 10/12 with &lvbarn=1 (Level Art ws-lvart 2e90b27: silos grey, barn the only warm building), play.js ws-feel a0d5eff; players who cleared L1-4
| Player | First try | Tries | Blasts | TNT | Seconds | Phê | % per blast |
|---|---|---|---|---|---|---|---|
| casual | yes | 1 | 3 | 13/15 | 162 | 3 | 3.5 → 33 → 99.7 |
| careful | yes | 1 | 1 | 12/15 | 92 | 3 | 97.5 |
| impatient | yes | 1 | 3 | 15/15 | 134 | 4 | 46 → 63 → 98 |
Opening question "which is the main building?": 3/3 said the tallest silo; 3/3 saw a red roof behind silo 2 and read it as a side / background house, not the target.
Barn found: casual and careful by rotating once; impatient never rotated, the silos fell and uncovered it (taps aimed at the barn above silo 2 stuck to the silo in front, 1 blast lost).
vs before (next, warm silos): first try 2/3 -> 3/3, phê 3.7 -> 3.3, "barn hidden" 3/3 -> 0/3 hidden but 3/3 "not the main one".
TỔNG: người 3 · thắng lần đầu 3/3 · phê 3.3/5
