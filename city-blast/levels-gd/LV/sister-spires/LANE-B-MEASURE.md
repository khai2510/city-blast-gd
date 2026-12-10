# L58 Sister Spires (Hard) — lane B measure (10/12, Lead: measure only, no file changes to the level)

Build: next f3afbf3 (live, no ?wip). 8 TNT, three glass spires (two overlap from the start view) joined by a sky bridge, blue buildings beside the outer spires (blue limit 5 %).
Testers judged only what is on screen; % from the play.js end log where the card was missed.

| Player | Style | Run 1 | Run 2 | Run 3 | Phê | Note |
|---|---|---|---|---|---|---|
| a | spreads evenly | lose 29 % (8/8, 1w) | win 87.1 % (3/8) | — | 3 | run 2: 1 TNT at the very bottom of each spire → chain collapse; the win registered only after settle, the screen went back to planning first and the card was missed |
| b | aims at supports | lose 92 %, blue 11 % | lose 90 %, blue 16 % | lose 25 %, blue 9 % | 2 | the spire next to the blue police tower always sank straight onto it; TNT on the far side did not tip it away |
| c | impatient, tallest | lose 38 % (8/8, 1w) | lose ~92 %, blue 36 % | lose ~90 %, blue 29 % | 3 | "damage is easy, aiming the fall is the puzzle"; faces toward open dirt still caved onto blue |

**First try 0/3 · wins 1 of 9 runs · phê 2.7 · spread-touch 87 % (won)** (bots spread profile, 1 run).

Why phê is low:
- two players lost at 90 %+ on blue damage: the fall direction of the spire beside the blue tower does not follow "hit the side away from it" for them;
- from the start view the two right spires overlap (3 spires read as 2), and players can't tell which spire a TNT is on;
- unclear which building is "blue" (white building with a blue badge vs a blue-roofed tower);
- a blue hit ends the level at once, so TNT kept back never gets a wave; the result card covers the wreckage.
Other: same settle-to-CLEARED as L52 (planning screen first, then a win without a blast).
