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

## Round 2 (Lead 10/12, last round, ?wip=1 only; code ws-lv-b 0fec6a2): TNT back to 11, D stays (3,−7), front house C (−4,8) → (−1,16)
C was already at (−4,8) in live and r1 and hid the tower's right legs. Screenshots of 4 spots: (−4,14) still covers them, (9,13) hides B's legs, (−24,8) widens the frame. (−1,16) shows the tower legs fully, ~25 m from the tower, off the fall line (z ≈ −7), inside the pad; it partly hides D's legs. Before/after: `docs/levels/10-fire-lookout-laneb-r2-before-after.png`.

| Player | Style | L9 | L10 run 1 | L10 run 2 | L10 run 3 | Phê | Note |
|---|---|---|---|---|---|---|---|
| g | spreads evenly | win 100 % | win 98 % (10/11, 2w) | — | — | 3.5 | wave 1 tower + 3 houses 0 → 67 %; "too easy, never close to losing" |
| h | aims at supports | win 97 % | win 98 % (10/11, 2w) | — | — | 4 | 2 per tower leg/stilt cluster → 71 % chain; one house's stilts hidden behind another, tap placed nothing |
| i | impatient, tallest | lose 56, lose 59, win 100 | lose 49 % (11/11, 1w) | lose 74 % | win 85.0 % (8/11) | 3.5 | bodies first = 49 %; 2 legs not enough, 3 legs on the house side tipped it; "an impatient player always loses the first try" |

### RULES §9 gate table, r1 vs r2 (lv.js check full + bots + testers + physprof)
| Gate | Live | r1 (TNT 12) | r2 (TNT 11, C moved) |
|---|---|---|---|
| 0 / A architecture (tower 34.9 m, sides ≥ 12 m, pad r 28, CAM-ONE, TNT ≥ 10, chain §8) | pass | pass | pass |
| spec + Figma | missing | missing | missing |
| 1 rest | 0 % ✓ | 0 % ✓ | 0 % ✓ |
| 3 best-3 one blast < 50 % (mass) | 54 % ✗ | 80 % ✗ | 80 % ✗ (game 64) |
| 4 half bombs < 85 % (mass) | 80 % ✓ | 80 % ✓ | 87 % ✗ (game 70) |
| 6 casual bot first try | 10/10 | 10/10 | 10/10 |
| 7 TNT used 70–80 % | 78 % ✓ | 63 % ✗ | **76 % ✓** |
| spread-touch ≥ 70 % | 98 % | 99 % | 99 % |
| 8 testers L9 → L10 first try ≈ 2/3 | 1/3 ✗ | 2/3 ✓ | **2/3 ✓** (98 · 98 · lose 49) |
| 8 phê ≥ 3.7 | 3.3 ✗ | 3.5 ✗ | **3.67 ✗** (3.5 · 4 · 3.5) |
| 9 bodies | 253 | 253 | 253 |
| 9 physprof L1–9 hashes | — | — | unchanged vs live (5449e90e · f3bce871 · 77a09a9e · 804a4809 · e0b18303 · 33054d51 · 5f70303a · 3f9736a2 · 8457597f) |

**Verdict (Lead's ship rule: first try ≈ 2/3, phê ≥ 3.7, gate 7 ≥ 70 %): first try ✓, gate 7 ✓, phê 3.67 misses by 0.03 → PARKED after 2 rounds, live (lane A) stays.** r2 stays in lane B behind ?wip=1.
Readout: r2 is the best of the three (first try 1/3 → 2/3, phê 3.3 → 3.67, gate 7 back in band). Remaining fun loss: the impatient player's first run (bodies, not legs) still loses, and for the other two it reads easy.
Not level (for Feel/Lead): on L9 the tutorial hand pushes the wrecking ball before any TNT, and one tester spent the swing on the tower (56 %, "a trap"); after a ball swing the first BLAST didn't fire the placed TNT (needed a second press); the ball chip on L10 shows "+" with no count; "HOLD TO SEE" on the result card; taps on hidden stilts give no feedback.

## Lead 10/12 decision: r2 is the default for L10
The Lead overrode the ship rule. r2 beats live on every player measure; its only regression is bot gate 4 (80 → 87). The `?wip=1` gate is gone; `?l10live=1` shows lane A's previous layout.
physprof (scripted charges), previous live build vs new default:
- L1–9, L12, L32 unchanged: 5449e90e · f3bce871 · 77a09a9e · 804a4809 · e0b18303 · 33054d51 · 5f70303a · 3f9736a2 · 8457597f · b27bdf33 · 0ad23797.
- L10 changes: e5cc0ce0 763 96.7 → 31ee4e78 884 97.2. With `?l10live=1` it is back to e5cc0ce0 763 96.7.

## Check on next 0a3e471 (Lead 10/12): why the full run showed L10 at 1/3
L10 live here is the r2 layout (TNT 11, D (3,−7), C (−1,16)). 3 fresh L9 → L10 players, one per style:

| Player | Style | L9 | L10 run 1 | L10 run 2 | L10 run 3 | Phê | L9's effect on L10 (their words) |
|---|---|---|---|---|---|---|---|
| j | spreads evenly | win 90 | **win 86 %** (10/11, 1w) | — | — | 3.5 | neutral: the ball looked weak, so they skipped it and used TNT |
| k | impatient, tallest | lose 81, 83, 62 | lose 63 % | lose 72 % | lose 75 % | 3 | partly helped: the L9 hint taught them legs and turning the camera; stilt buildings soak up bombs ("3 on one still standing") |
| l | aims at supports | win 99 (ball did most) | lose 81 % "SO CLOSE" | win 94 % | — | 4 | worse: L9 taught "legs, spread"; expected the ball on L10, which shows only "+" |

**First try 1/3 · phê 3.5.** Across today's 9 fresh L9 → L10 players (r2 measure, full run, this check): first try **4/9**, phê ~3.5.
Readout: the drop is mostly the impatient style (0/2 first try today, and they never won L10 on any run in this check), plus a small L9 carry-over: the ball is the star of L9 and gone on L10. The level itself is ~1 TNT short. The losses at 81 % here and 79/80 % on live run 1 are near misses, so r3 tries TNT 12 on the r2 layout.

## r3 step 1 (Lead 10/12, ?wip=1 only; code 8964f6b): TNT 11 → 12 on the live r2 layout
| Player | Style | L9 | L10 run 1 | L10 run 2 | Phê | Note |
|---|---|---|---|---|---|---|
| m | impatient, tallest | lose 82, 83, win 100 | lose 62 % (12/12, 1w) | win 97 % (8 + 4) | 4 | one side's legs → tower onto the row, 70 % in one blast |
| n | spreads evenly | win 100 | lose 64 % (12/12, 2w) | win 95 % (7/12, 1w) | 4 | tower fell but the tall green stilt building G soaked up 4 more TNT and stood |
| o | aims at supports | win 99 | **win 99 %** (12/12, 2w) | — | 4 | 6 on stilts/legs → 4 of 5 down, 61 %; "too easy"; one TNT on G's stilts didn't drop it |

**First try 1/3 · phê 4.0.** Bots: spread 99, casual 10/10, gate 7 71 % ✓, gate 4 80 % ✓ (r2 87 ✗), gate 3 80 % ✗.
Readout: one more TNT fixes phê (3.5 → 4.0) but not first try (still 1/3; losses 62/64 are clear misses). Both losses and o's note point at G (21, 6): the tall green stilt building at the far right is off the tower's fall line and soaks up bombs. Step 2 moves G into the fall line.

## r3 step 2 (code b18cd51, reverted): TNT 12 + tall bin G (21,6) → (17,−9) into the tower's fall line
Probe: 3 TNT on the tower's x+ legs now also drop G (60 % vs 49 %). Bots: spread 100, casual 10/10, gate 7 74 % ✓, but gate 4 **100 %** ✗ (half the bombs win in one blast) and gate 3 87 % ✗.

| Player | Style | L9 | L10 run 1 | L10 run 2 | Phê | Note |
|---|---|---|---|---|---|---|
| p | spreads evenly | lose 84, win 100 | lose 54 % (12/12, 1w; walls and upper floors) | win 98 % (6 + 6) | 4 | tower legs hidden behind the front-left house; a tap meant for the legs landed on the house |
| q | aims at supports | win 89 | **win 98 %** (12/12, 2w) | — | 4 | wave 1 three stilt houses, wave 2 the tower |
| r | impatient, tallest | lose 53, 55, win 99 | lose 55 % (12/12, 1w) | win 98 % (2 on one side's legs → tower toppled, then 10) | 4 | the tower tipped toward the camera, not onto the houses |

**First try 1/3 · phê 4.0**, the same as step 1, with worse bot gates.

### §9 summary, L10 (fresh L9 → L10 testers)
| | Live r2 (TNT 11) | r3 step 1 (TNT 12) | r3 step 2 (TNT 12 + G moved) |
|---|---|---|---|
| First try | 1/3 (check) · 2/3 (r2 measure) · 1/3 (full run) | 1/3 | 1/3 |
| Phê | 3.5 (check) · 3.67 (r2 measure) | **4.0** | 4.0 |
| Gate 7 TNT used 70–80 % | 76 ✓ | 71 ✓ | 74 ✓ |
| Gate 4 half bombs < 85 % | 87 ✗ | **80 ✓** | 100 ✗ |
| Gate 3 best-3 < 50 % | 80 ✗ | 80 ✗ | 87 ✗ |
| Spread / casual | 99 / 10/10 | 99 / 10/10 | 100 / 10/10 |

Verdict (both rounds used): first try does not move with TNT or surroundings. Every first-try loss across both steps (6 players, 4 losses at 54–64 %) is a one-wave, bombs-on-the-bodies try, and every loser won the retry after reading the lose card ("Blow one side's legs to tip the tower."). That is a teaching problem (the rule only appears after losing), not a layout one, so it's outside surroundings/TNT. Recommendation: **step 1 (TNT 12)** is the better build: phê 3.5 → 4.0, gate 4 back in band, gate 7 in band, nothing else moved. Step 2 is reverted; step 1 stays behind ?wip=1, parked for the Lead's call.
