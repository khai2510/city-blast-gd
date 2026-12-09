# QA 07/12 round 2: items handed to Feel / Level (from Art)

Build: branch `ws-art` @ a9c8ee5 (= main 973fc66 + Art fixes), `src/tools/build-main.js` (54 steps), file `rel.html`. In-game numbers below are
the "LEVEL n" shown on screen; scripts seed the save with `level: n-1` (0-based slot). Phones: i15 = 393x852 `?sa=59,0,34,0`, SE = 375x667
`?sa=20,0,0,0`, DPR 2, touch. `lib.js` / `p55.js` = the tester's Playwright scripts (open with a seeded save, play, screenshot).

| # | Item | Phone, level (on screen), when | Art layer? | File |
|---|---|---|---|---|
| 1 | Blue "5%" pill (`.shield.pulse.hit`) floats over the tower and stays, no icon / context | SE, LEVEL 55; 1 TNT on the lowest member, `__blast.test.setStock({tnt:1})`, BLAST, back to planning after wave 1 (p55.js) | no (same with `fx1203e=0&art1204=0&ui1204=0`) | 07-se-L55-floating-5pct.png, 07-...-artoff.png |
| 2 | Armed Wrecking Ball: badge goes orange "1" -> blue "2", reticle "2"; cancel x top-left on Ball, top-centre on Sky, none on Net | i15, LEVEL 9, planning, tap each chip | not checked | 05-i15-L9-wreck-armed.png, 05-i15-L9-sky-armed.png |
| 3 | Lose card bar at 3%: fill is a round nub with a 2 px navy line across it | i15, LEVEL 45, lose card | not checked | 03-i15-L45-lose-bar-3pct.png |
| 4 | HUD meter shows "0%" but draws an orange nub | i15, LEVEL 55, right after BLAST | not checked | 10-i15-L55-meter-0pct.png |
| 5 | Net armed message wraps, "BUILDINGS" alone on line 2 | SE, LEVEL 41, arm Net | no | 06-se-L41-net-toast-orphan.png |
| 6 | Flat blue band behind the status bar on the City Map (top ~59 px) | i15, Map | no | 11-i15-map-top-band.png |
| (7) | Three different purples on Hard (HUD pill, TNT tile, picker) — Art keeps this one | i15, LEVEL 29 | yes | 08-i15-L29-hard-purples.png |
