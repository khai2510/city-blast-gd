# Tester AI · slot 9 Water Tower (lane A, 10/12, play.js, clean build ws-lv-a, round 2, 10 TNT)

| Run | First try | % | TNT | Blasts | Ball | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|---|
| 1 | win | 99 | 9/10 | 2 | no | ok | 4 | whole tower folding down at once |
| 2 | win | 94 | 10/10 | 2 | no | ok | 4 | coins as the tower dropped |
| 3 | win | 92 | 10/10 | 3 | no | ok | 3 | tower frame ignored two leg TNT |
| 4 | lose | 58 | 10/10 | 1 | no | hard | 2 | ten TNT spread everywhere |
| 5 | win | 85 | 5/10 | 1 | no | easy | 3 | level ended at 85 % with 5 TNT left |
First try 4/5 = 80 %. No tester saw the Wrecking Ball card; booster buttons were locked (play.js seed / unlock schedule, not the level) → Lead.

TỔNG: người 5 · thắng lần đầu 4/5 · phê 3.2/5

## Re-run with the fixed play.js (Wrecking Ball card shown), next f7cb727+, 3 runs
| Run | First try | % | TNT | Blasts | Ball | Phê | Note |
|---|---|---|---|---|---|---|---|
| 1 | win | 97 | 7/10 | 1 | claimed, 1 swing (tower frame, ~6 %) | 4 | camera zoomed out after the swing, taps missed |
| 2 | win | 89 | 9/10 | 2 | claimed, swings flattened a stilt house + a roof | 4 | first ball tap did nothing; count showed 2 with 1 left |
| 3 | win | 92 | 8/10 | 1 | claimed, 1 swing knocked the tank off (13 %) | 3 | 2nd ball stuck; only the small red X cancels |
First try 3/3; phê 3.7. Ball UI notes (zoom-out after a swing, dead taps, wrong count, cancel) → Feel.

TỔNG: người 8 · thắng lần đầu 7/8 · phê 3.4/5

# Re-test 10/12 on next fee8dd0 (Feel FIX-1254..1258, CAM_NEAR): bots.js spread 3/3, 91 %
| Run | First try | % | TNT | Blasts | Feel | Phê | Note |
|---|---|---|---|---|---|---|---|
| casual | win | 86 | 9/10 | 1 + 3 swings | ok | 3 | 2 forced swings 9.5 %; after the blast 63 %, a 3rd swing + settle -> 86 % |
| spread | win | 98 | 10/10 | 1 | easy | 4 | cancelled the ball via the chip's X; 3/3/2/2 split, clean |
| impatient | lose | 56 | 10/10 | 1 | unfair | 2 | tutorial dim came ~1 s late, then TNT taps did nothing silently; accidental first swing into a cabin; level ended with 1 ball charge unused |
Hand now points at the ball chip (fixed). Open UI: TNT silently blocked during the forced step; level ends with ball charges left; after a win MAP started Level 1 (no replay).
TỔNG: người 3 · thắng lần đầu 2/3 · phê 3.0/5

# New-player run (lane A, 10/12: player who cleared L1-6 plays L7->L9 in order, next 21b0b87; casual / careful / impatient; seconds include thinking)
| Player | First try | Tries | Blasts | TNT | Seconds | Phê |
|---|---|---|---|---|---|---|
| casual | yes (99.8 %) | 1 | 1 + 1 swing | 6/10 | 59 | 5 |
| careful | yes (96.1 %) | 1 | 1 + 1 swing | 6/10 | 77 | 5 |
| impatient | yes (91.7 %) | 1 | 2 + 2 swings | 10/10 | 112 | 4 |
Confusing: after a swing the camera moves and taps on legs do nothing for a few seconds (impatient: 5 taps lost); the swing takes ~6 s to show a result; '1 swing' label after both swings; the building behind the water tower is two, not one.
Samey: NOT samey for 3/3 (the ball is a new tool), though the win still needs TNT on legs.
TỔNG: người 3 · thắng lần đầu 3/3 · phê 4.7/5

# Re-test 10/12 on next 99b0d4e: FIX-1268 (?fx1268=1, ball keeps aim + view between its 2 swings) OFF vs ON, 3 fresh players each (cleared L1-8)
Swing1→2 seconds are container wall time incl. the tester's reaction (container ~8× slow): compare only OFF vs ON.
| Set | Player | First try | % | TNT | Swing1→2 s | Taps lost | Phê |
|---|---|---|---|---|---|---|---|
| OFF | casual | yes | 99 | 7/10 | 4–10 | 0 | 4 |
| OFF | careful | yes | 99 | 6/10 | 18–21 | 1 (just off the crosshair) | 4 |
| OFF | impatient | yes | 87 | 8/10 | 29–34 | 4 silent + 2 "wait until it stops" | 3 |
| ON | casual | yes | 87 | 8/10 | ~4 | 8 before the tutorial hand, 0 after a swing | 4 |
| ON | careful | yes | 96 | 7/10 | ~5 | 0 | 5 |
| ON | impatient | yes | 100 | 9/10 | 10–15 | 3 before the tutorial + ~6 of 8 mashed during swing 1; 1 TNT placed by accident | 3 |
OFF: first try 3/3, phê 3.7, swing1→2 4–34 s. ON: 3/3, phê 4.0, swing1→2 4–15 s; "taps lost after a swing" 5 -> 0 for casual+careful (still for mashing).
Both: the default crosshair sits on the tower TOP (6–10 % per swing); a low swing at the legs drops the tower (best moment, 2/6 found it). The ball goes where you tap, but taps off the crosshair are sometimes ignored silently (OFF). Badges: chip "1" after both swings reads as "1 swing left". Taps in the ~2 s between CLAIM and the tutorial hand are swallowed (ON 2/3; OFF 1/3). No % bar while the ball swings.
TỔNG: người 6 · thắng lần đầu 6/6 · phê 3.8/5

## Level D r1 10/12 (Lead OK, group A, 1 round) — WIPX ?wip=1, ws-level 901252f on next 677a727+
Change: tank body member height 1.0 → 4.8 m (same look, footprint and height; 10 TNT; same legs). Tank share of site mass 3.7 → 15.6 %; knocking it off scores 16.3 % (was 3.9 %). Image: docs/level/L9-r1-tank-heavy.png.
Bots: casual 10/10 (90–100) · spread 10/10 (88; was 91). Unchanged band.

| Player | First try | % | TNT | Waves | Ball swings (target → gain) | Phê |
|---|---|---|---|---|---|---|
| careful | win | 87.8 | 5/10 | 1 | default crosshair at mid-tower → hit a hidden shed +8.7; fallen tank +4.7 | 4 |
| spreader | win | 99.9 | 8/10 | 1 | the tank → **+16.5** (tank flew off) | 4 |
| impatient | win | 98.3 | 9/10 | 2 | mid-tower +7; top of the grey stilt house +16.8 | 4 |

First try 3/3, phê 4.0 (was 7/8, phê 3.4). A swing aimed at the tank now gives +16.5 (was +4–9). The tutorial crosshair sits on the middle of the tower, not on the tank, so 2/3 first swings missed the tank (Feel: crosshair default / reach).
Other notes (Feel/UI): camera swipe locked during the ball tutorial; % keeps rising for seconds after a swing; no target % while planning; camera zooms out after a swing, so taps miss.
TỔNG: người 3 · thắng lần đầu 3/3 · phê 4/5
