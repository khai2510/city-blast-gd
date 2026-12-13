# AG01 "Bell Props" — summary (Level D, 13/12, round 2 of 2)

Lesson: knock the props out first. A stone bell tower held by 4 flying buttresses. Existing rule `load7`: the tower shrugs off TNT while a buttress stands (read at BLAST). Two neighbouring buttresses gone = all four give way. Two neighbouring ground piers then tip the tower; the `onTip` hook folds the shaft that way. Chapels L/R and the lodge use the tip rule.
Files: `0-OPTIONS.md` (3 options), `1-GD-SPEC.md`, `ag01.js` (builders, not yet in engine.js), `make-level.mjs` → `level.json` (TNT 19, release charges 20), `build-test.sh` (single-file test page), `shot-open.png`, `shot-waves.jpg`.
Drawing: no Figma. The spec table and the per-wave strip stand in for it.

## Gates (pipeline7/run.mjs on the main base 31-polish, PASS 1/1)
| Test | Result | Bar | Pass? |
|---|---|---|---|
| Best single bomb (20 spots) | 2 % | < 70 % | ✓ |
| Lazy (4 TNT on hero feet) | 0 % | lose | ✓ |
| All TNT on feet / feet only | 17 % / 17 % | < 80 % | ✓ |
| One wave (all TNT in one BLAST) | 17 % | < 80 % | ✓ |
| Best 3 TNT / half budget | tower immune while props stand: one blast ≤ 17 % at full budget | < 50 % / < 85 % | ✓ (follows from one-wave) |
| Right path (props → 2 tower piers → chapels → clean-up) | win 94 %, 14/20 TNT, 4 waves | win, spare ≥ 1 | ✓ (spare 6) |
| Wrong path (tower feet first) | 0 % | lose | ✓ |
| `all` route (pyrT, every reachable target each wave) | 84 % | lose | ✓ (near miss) |
| Blind bot (fair) | 3/3 lose | lose, or explain | ✓ |
| Reaction curve (1–12 on hero feet) | flat 0–1 % (props stand) | no jump > 40 | lesson exception: the wall IS the rule (the props) |
| Rest 8 s | 0 dead, 0 moving | | ✓ |
| Members | 116 tower + 27 + 27 + 27 = 197 | ≤ 270 / 450 | ✓ |
| **AI players, first try (Hard 30–50 %)** | r1 @16 TNT: 0/3 (44, 17, 62) · r2 @20 TNT: 0/3 (27, 79, 79) | 30–50 % | **✗** |
| Near-miss losses (70–84 %) | r2: 6 of 9 runs at 68–81 % | 50–60 % of losses | ✓ |
| Phê | r1 2.0 · r2 2.3 | | low |

## Not reached (honest)
- No AI player cleared it in 18 runs. In round 2 they lost at 79–81 % with a full budget.
- Players miss the 4th prop: it is hidden behind the tower or a house from the opening camera. Taps meant for it land on a roof.
- With the props gone, the tower's ground floor is covered by wall panels, so taps hit panels, not piers. The tower "soaks" 2–3 waves (7 → 10 → 13 %) before it tips. Players read this as "tanky", against the earlier levels' leg rule.
- The tower mostly falls toward the camera, away from the houses, so the wow chain onto a house is rare.
- The fail text "Knock the props out first." stays the same after the props are gone. That is engine-wide fail-text behaviour, not this level.
- Harness/UI notes (not level): the camera keeps the last angle on retry and drifts a little; the last TNT auto-fires.
