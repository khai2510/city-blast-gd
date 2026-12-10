# L10 Fire Lookout — lane B measure (10/12, Lead: L10 is lane B's slot; measure live, 3 fresh testers playing L9 → L10)

Build: next 7764b06 (live). 11 TNT (screen shows 11). Lookout tower A on the left, four stilt buildings in a row (market rows B, C; green ore bins D, G), D at the back partly hidden by the tower. Loss line (lane B 200b08f): "Blow one side's legs to tip the tower."

| Player | Style | L9 Water Tower | L10 run 1 | L10 run 2 | L10 run 3 | L10 phê | Note |
|---|---|---|---|---|---|---|---|
| a | spreads evenly | win 100 % (+ 2 wrecking-ball swings) | lose 79 % (11/11, 2w) | lose 64 % | lose 80 % (1w) | 3 | stuck at 79–80 %; "which side" of the legs is unclear; the green building behind the tower is hidden from the start view |
| b | aims at supports | win 97 % | win 98 % (6/11, 1w) | — | — | 3 | one charge under each structure's legs → dominoes; "too easy, 5 TNT left, no tension" |
| c | impatient, tallest | win 85 % | lose 68 % (11/11, 1w) | win 92 % (11/11, 2w) | — | 4 | run 2: one side's legs → tower tipped into the stilt row; learned it from the lose card, not from L9 |

**L10 first try 1/3 · phê 3.3 · spread-touch 98 % · bots casual 10/10 (used 73 %, 98 %), expert 10/10 (82 %, 98 %).**

Readout:
- the level splits by play style: an even spread lands at 79–80 % (just short), aiming at legs wins in one wave with 5 TNT left; the bots (which aim low) find it trivial;
- the start view hides the green bin D behind the tower and doesn't show which side faces the row;
- L9 → L10: L9 is won with the free wrecking ball; L10 has no ball (chip shows "+" and a 360-coin shop), so L9's habit (ball + spread) led tester a into the 79–80 % near-misses. Only b (legs/stilts) carried a lesson across.
Not level: the ball chip "+" / shop at 0 coins; "+1 TNT 150 · NEED MORE"; home pill count-up.

## Round 1 (Lead 10/12, ?wip=1 only; ws-lv-b f3b30bf): TNT 11 → 12, bin D (3,−17) → (3,−7)
Probe on live: cutting the lookout's +x legs drops it toward +x along z ≈ −7, landing around x 3, so D now sits in the open, in that fall line (the middle green bin of the row, fully visible). Before/after: `docs/levels/10-fire-lookout-laneb-r1-before-after.png`.

| Player | Style | L9 | L10 run 1 | L10 run 2 | Phê | Note |
|---|---|---|---|---|---|---|
| d | spreads evenly | win 90 % | win 91 % (10/12, 1w) | — | 3 | one wave, 3 → 91 %; "too easy, no tension" |
| e | aims at supports | win 98 % | win 99 % (12/12, 2w) | — | 3.5 | wave 1 tower + 3 houses chain, 65 %; one green tower left for wave 2 |
| f | impatient, tallest | win 100 % | lose 68 % (12/12, 1w) | win 92 % (1w) | 4 | run 2: turned the view, blew the tower's left legs → it fell onto the row; tower legs hidden behind the front house at the start view |

### RULES §9 gate table (lv.js check full + bots + testers)
| Gate | Live (next 7764b06) | r1 |
|---|---|---|
| 0 card / A architecture (tower 34.9 m ≥ 30, sides ≥ 12, pad r 28, CAM-ONE, TNT ≥ 10, chain §8) | pass (spec + Figma missing) | pass (spec + Figma missing) |
| 1 rest | 0 % ✓ | 0 % ✓ |
| 3 best-3 one blast < 50 % (mass) | 54 % ✗ (game 50) | 80 % ✗ (game 62) |
| 4 half bombs < 85 % (mass) | 80 % ✓ | 80 % ✓ |
| 6 casual bot first try 80–90 % (+10 N) | 10/10 ✓ | 10/10 ✓ |
| 7 TNT used 70–80 % | 78 % ✓ | 63 % ✗ |
| spread-touch ≥ 70 % | 98 % ✓ (EASY) | 99 % ✓ (EASY) |
| 8 AI testers first try ~2/3, phê ≥ 3.7 | 1/3 ✗, phê 3.3 ✗ | **2/3 ✓**, phê 3.5 ✗ |
| 9 perf | 253 bodies | 253 bodies |

Readout: r1 fixes the even-spread near-miss (d won 91 in one wave where a lost 79/64/80) and makes the tip visible (f), so first try reaches 2/3. Phê stays 3.5: the testers now call it "too easy, no tension", and gates 3/7 confirm it (three good bombs = 80 % of the mass; TNT used 63 %). The impatient player still loses run 1 because the tower legs are hidden behind the front house at the start view.
Possible r2 (Lead to approve): keep D in the fall line, TNT back to 11 (tension, gate 7), and/or move front house C (−4, 8) so the tower's legs show at the start view.
