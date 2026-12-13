# Tester AI · slot 2 Pit Head (lane A, 10/12, play.js, clean build ws-lv-a, round 1, 13 TNT)

| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| 1 | win | 99 | 10/13 | 2 | easy | 4 | headframe + a bin toppled together; one leg tap placed nothing |
| 2 | lose | 78 | 13/13 | 3 | hard | 2 | 4 TNT on upper floors before aiming at the base |
| 3 | win | 98 | 11/13 | 2 | easy | 4 | back bins hard to see |
| 4 | win | 92 | 13/13 | 2 | ok | 4 | TNT high on walls only broke the tops off |
| 5 | win | 96 | 13/13 | 2 | easy | 4 | four bins fell like dominoes |
First try 4/5 = 80 %; the loss is near (78 %). (Runs 3–5 after a container restart killed the server; same build.)

TỔNG: người 5 · thắng lần đầu 4/5 · phê 3.6/5

## Re-check on next with Level Art bin tones (1a42983), 2 runs
win 97 % 10/13 phê 4 · win 99 % 13/13 phê 4 → 2/2, phê 4.0 → **L2 done** (Lead 10/12: phê ≥ 4).

# Re-test 10/12 on next 9d88625 (Lead): bots.js spread 3/3, 99 %
| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| casual | win | 98 | 9/13 | 1 | easy | 4 | 3 on the headframe legs, 6 on the stilts |
| spread | lose | 69 | 13/13 | 1 | unfair | 2 | TNT up the bodies; tip named "ore bins" the player never saw |
| impatient | lose | 76 | 13/13 | 2 | hard | 2 | first taps after TRY AGAIN ignored (build phase) |
Lose tip changed to words on screen: "Break two tower legs on the same side."
TỔNG: người 3 · thắng lần đầu 1/3 · phê 2.7/5

# New-player run (lane A, 10/12: first-time-player session L1->L6 in order, next 1a07ea6, fixed play.js; 3 fresh players: casual / careful / impatient; seconds include the tester's thinking)
| Player | First try | Tries | Blasts | TNT | Seconds | Phê |
|---|---|---|---|---|---|---|
| casual | yes | 1 | 1 | 10/13 | 54 | 4 |
| careful | yes | 1 | 2 | 13/13 | 114 | 4 |
| impatient | yes | 1 | 3 | 13/13 | 124 | 4 |
Confusing: the NEW: BLAST card comes one level late (after L1 had none); a 2nd wave is not explained and the % bar is hidden while planning; roof/strut taps place nothing.
TỔNG: người 3 · thắng lần đầu 3/3 · phê 4.0/5

# L2 check (Lead 10/12, lane B full run 1/3 first try), next 0a3e471: 3 fresh players L1 → L2
| Player | L2 first try | % per blast | TNT | Phê | Why lost |
|---|---|---|---|---|---|
| casual | yes | 97 (1 blast) | 13/13 | 4 | – |
| careful (waves) | yes | 44.7 → 54.9 → 95.6 | 10/13 | 4 | – |
| impatient | no, then yes | try 1: 25 → 64 (lost) · try 2: 53.6 → 96.7 | 13/13 ×2 | 3 → 5 | TNT on the middle of walls (tower + house fronts), never on legs; tower stayed upright as a stump, all houses up. Not TNT count, nothing hidden (every leg visible from the default view). Lose tip "Break two tower legs on the same side." fixed it at once. |
Cause of losses = the walls-not-legs habit of an impatient first-timer (L2 is the first level where it matters), not the surroundings or TNT (13 is generous: 3 left for the careful player). No round run: 2/3 first try already in the 2/3–3/3 target, phê 4 / 4 / 3→5.
Also: L1 auto-fires on the 4th TNT (no BLAST button) and passed at 86 % for the careful player (thin margin); "NEW: BLAST" card does not say you can blast more than once.
TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.7/5

## 13/12 Khai orders on L2 (Level D): no wooden legs (bins + headframe), hero "A", bins spaced ≥ 1.5 m (live, 0692c15) · ?solid=1 test (d64b131)
| | live 0692c15 | ?solid=1 (bonded) | ?solid=1&solidglue=0 |
|---|---|---|---|
| rest: cracked / moving | 0 / 0 (612 bonds) | 0 / 0 (101 bonds) | 0 / 0 |
| members · ms/step (full blast) | 257 · 2.8 | 86 · 0.7 | 86 · 0.8 |
| 2 TNT on one side's legs drop A | 4/4 | 4/4 | 3/4 |
| bots expert / casual / spread @13 TNT | 10/10 · 10/10 · 10/10 | 10/10 · 0/10 · 0/10 | 10/10 · 2/10 · 0/10 |
| casual at 18 / 22 TNT (solid) | — | 8/8 · 8/8 | — |
| AI newcomers first try (%) · phê | 2/3 (87, 91, lose 74) · 3.0 | 0/3 (62, 67, 67; best runs 96, 76, 77) · 3.0 | — |
padOut 0 in all. Images: docs/level/L2-nolegs-before-after.png, docs/level/L2-solid-strip.png.
Solid notes (testers): the tower topple onto the row is the best moment; bins lose front blocks and leave a back slab of blocks standing, which eats TNT; "same side" unclear from the camera (tower falls toward the camera, not into the row). Live notes: target % not shown before BLAST (Feel/UI); the "NEW: BLAST" card repeats L1.
