# Tester AI · slot 3 Market Hall (lane A, 09/12, play.js, clean build ws-lv-a)

## Round 0: unchanged level (stalls 3 storeys, 11 TNT), 6 runs
First try 4/6 = 67 %; losses 54 %, 48 % (TNT on stall bodies only popped roofs); phê 4,4,2,4,2,5.

## Round 1: stalls 2 storeys, 12 TNT, 5 runs
| Run | First try | % | TNT | Blasts | Feel | Phê | Best moment | Confusion |
|---|---|---|---|---|---|---|---|---|
| 1 | win | 88 | 11/12 | 3 | ok | 4 | clock tower toppling onto the front row | tower stilts hidden behind front houses |
| 2 | win | 93 | 9/12 | 3 | easy | 4 | front row falls, tower stilts show | first blast 23 % |
| 3 | lose | 72 | 12/12 | 3 | hard | 2 | spire crumpling | roof/spire TNT wasted |
| 4 | win | 93 | 12/12 | 2 | easy | 4 | 8-TNT chain wipes the front row | tower survived with legs half-gone |
| 5 | win | 98 | 10/12 | 2 | easy | 5 | rotated camera shows the stilts | tap in rotated view missed |
First try 4/5 = 80 % (band 80–90 %), the loss is near (72 %). TNT used on wins 75–100 % (avg 88 %).
Open: from the front, the tower's legs sit behind the front stalls; 2 of 5 found them only after the camera turn or the first blast.

(earlier total) người 5 · thắng lần đầu 4/5 · phê 3.8/5

## Round 2: yaw 0, tower 30.2 m, kiosk removed, 12 TNT, 5 runs
win 97 % · lose 76 % · lose 74 % · lose 72 % · win 99 % → first try 2/5; phê 4,2,3,2,5. Losses are near (72–76 %), all 12/12 used on walls/tops.
Tower legs still found only after turning the camera (2 of 5). → Round 3: 14 TNT.

## Round 3: as round 2 + 14 TNT, 5 runs
| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| 1 | win | 99 | 8/14 | 2 | ok | 4 | tower + four houses in one blast; tower base hidden from start camera |
| 2 | win | 91 | 14/14 | 4 | hard | 3 | mid-wall TNT only blew out walls |
| 3 | win | 99 | 10/14 | 3 | ok | 4 | rotated view showed the stilts, then it toppled |
| 4 | lose | 52 | 14/14 | 2 | hard | 2 | high hits only took off roofs |
| 5 | win | 98 | 8/14 | 3 | easy | 5 | two side-by-side leg TNTs dropped the tower |
First try 4/5 = 80 % (band 80–90 %). Lesson read by the winners (legs / stilts). Open: tower legs behind the front stalls at the start camera.

(earlier total) người 5 · thắng lần đầu 4/5 · phê 3.6/5

## Round 4 (next b129954 + Level Art: stalls between the tower columns removed), 14 TNT, 5 runs
win 97 · lose 73 · win 99 · lose 50 · win 97 → first try 3/5; phê 4,2,4,2,4 = 3.2. Losses: tower legs still read as hidden behind the front houses (run 2); one 14-TNT single blast on bodies (run 4).
Result: fun < 4 → **L3 parked** (Lead 09/12). Best state stays round 3 (34ac630: 4/5, phê 3.6). Across rounds 1–4 (20 runs) first try 13/20 = 65 %; the gap is that the tower legs are not read from the start camera.

## Re-run on next eba2f36 (Level Art post/ground contrast 2.05 → 4.75:1), 5 runs — measures the art change only
lose 74 · lose 29 · win 95 · lose 74 · lose 75 → 1/5; phê 3, 1, 5, 2, 3. The tower legs are still not read from the start camera
(found only after turning or after the front houses fall); near misses stop at 74–75 %. Contrast alone does not fix L3. L3 stays parked.

## Layout round (Lead-allowed): front stall pairs wider (B/C ±12, D/E ±17, F/G ±22), tower legs fully visible, 14 TNT, 5 runs
win 100 · win 99 · win 99 · lose 57 · win 97 → 4/5; phê 4, 3, 4, 2, 4 = 3.4. Legs now found; losses are TNT on wall bodies / roofs.
Fun < 4 → stays parked at 34ac630 (lane entry reverted to that state).

# LVPROC3 spread rounds (10/12, Lead: spread tester lost 3/3; bot spread one blast 33 %)

## Round 1 (f643640): tower pair reach 1.6 -> 2.6, stall V 1.7 m wider
Probe spread 1/8 -> 8/8; bot spread gate 33 -> 98 %. AI spread testers: win 97 / lose 75 / lose 75 (phê 4/2/2).
Replay of a loss (76 %): from the turned view the stall trio hides the tower legs, TNT goes on the tower wall, only the top breaks.

## Round 2 (ec15f69): stall rows beside the tower (off both 45-degree sight lines), tip "Blast the clock tower's legs, not its walls."
lv.js: casual 10/10, chain A:z+ -> B, rest 0 %, big collapse 13/13 (gates 3/4/7 exempt, T tier).

| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| 1 | lose | 81 | 14/14 | 1 | hard | 2 | opening view: 4 TNT on the tower WALLS, houses fell, tower barely moved; card shows 80 vs state 81 |
| 2 | lose | 75 | 14/14 | 1 | hard | 2 | turned view: tower legs visible but "stilts look decorative"; TNT on walls again |
| 3 | win | 99 | 14/14 | 1 | ok | 4 | 4 on the stilts after reading the tip twice (not blind) |

Camera: nothing hidden any more. Cause: players read the stilts as decoration and put TNT on the walls; the rule "legs, not walls" is only said on the lose card.

TỔNG: người 3 · thắng lần đầu 1/3 · phê 2.7/5

# New-player run (lane A, 10/12: first-time-player session L1->L6 in order, next 1a07ea6, fixed play.js; 3 fresh players: casual / careful / impatient; seconds include the tester's thinking)
| Player | First try | Tries | Blasts | TNT | Seconds | Phê |
|---|---|---|---|---|---|---|
| casual | yes | 1 | 2 | 14/14 | 94 | 3 |
| careful | yes | 1 | 1 | 8/14 | 68 | 4 |
| impatient | yes | 1 | 2 | 11/14 | 77 | 5 |
Confusing: after the 1st blast the screen sat at 75 % ~30 s, then back to planning with no 'wave 2' message; here the last TNT did NOT auto-fire (L1 did). No reward for unused TNT.
TỔNG: người 3 · thắng lần đầu 3/3 · phê 4.0/5

# Re-test 10/12: &lvl3=1 (Level Art f0b553f, no stalls) × FIX-1267 off/on (ws-feel c7b7f1f), local merge build, play.js ws-feel a0d5eff; players who cleared L1-2
| Set | Player | First try | % per blast | TNT | Blast-1 s | Turn cue after wave 1 | Phê |
|---|---|---|---|---|---|---|---|
| fx off | casual | win | 96.7 | 9/14 | – | – | 4 |
| fx off | careful | lose | 59.4 → 75.7 | 14/14 | – | TNT counter only; BLAST dim | 2 |
| fx off | impatient | win | 69.3 → 98.8 | 14/14 | 42 | TNT counter only; BLAST dim | 4 |
| fx on | casual | lose | 39 → 77 | 14/14 | 37.2 | TNT counter only; no pulse | 2 |
| fx on | careful | win | 68 → 97 | 14/14 | 41.8 | TNT counter only; no pulse | 4 |
| fx on | impatient | win | 43 → 95 | 14/14 | 46.7 | TNT counter only; no pulse | 3 |
- The "silent 75 %" is the first blast itself: 37–47 s of settle before control returns; after it, nothing marks wave 2 (no bar, no 85 % target, BLAST dim, no message).
- FIX-1267 never showed: it glows BLAST only when TNT is already placed in the new wave and no touch for 4 s; with 0 placed it relies on the idle "tap a building" hint, which none of the 6 testers saw.
- lvl3: the tower's stilts read as legs (6/6), short and partly behind the houses. 9 TNT on legs wins in one blast (easy).
TỔNG: người 6 · thắng lần đầu 4/6 · phê 3.2/5

> CORRECTION (Lead/Feel 10/12): the "Blast-1 s" 37–47 s above is WALL time in this container (swiftshader, ~8× slower than real); Feel measured the L3 wave-1 settle at 4.5 game-s. The real L3 issue is the missing cue after wave 1, not the wait. Waits from now on in game-s (play.js gameT).

# Re-test 10/12 on next 99b0d4e with &fx1267=1 r2 (TNT counter bumps 3× after a short wave with 0 placed), 3 fresh players
Testers were told to put wave 1 mostly on walls (to force a wave 2), so the losses below are by design, not a first-try measure.
| Player | % blast 1 → 2 | Cue seen after wave 1 (no touch, shots at +0/3/6/10 s) | Thought it was over? | Phê |
|---|---|---|---|---|
| casual | 54 → 67 | none (HUD pixel diff ≤ 1/255 across 4 shots); BLAST dull red | probably yes | 2 |
| careful | 54 → 78 | one frame at +3 s: TNT box ~5 % larger, back to normal at +6 s; not read as "your turn" | half | 2.5 |
| impatient | 56 → 73 | none caught | yes | 2 |
Verdict: the counter bump is too small and short to be noticed (1/3 caught it, 0/3 read it as a cue). Harness note: game time nearly stops once the scene settles (~1.5–2 game-s per 10 wall-s), the bump uses real time; confirm on a device.
