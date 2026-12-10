# L52 Twin Hoppers — lane B revisit (10/12, Lead: goals tester ≥ 2/3, phê ≥ 3.7, spread ≥ 70 %, ≤ 2 rounds, behind ?wip=1)

Hero unchanged (two hopper towers A/B, stiff-tip). Camera unchanged. Edit lives in `src/main/wslv-lane-b.js` (`// 52 Twin Hoppers`, only with `?wip=1`).
Measured on a local build with lane D's two L52 lines removed (lane D loads after lane B and would override). Level removes them in a separate commit; Lead merges both together.

## Layout
| | Live (lane D) | Lane B r1 | Lane B r2 (proposed) |
|---|---|---|---|
| Hoppers A/B | close together | (∓8, −12) | (∓8, −12) |
| Houses C/D | in front, hide legs | wsBrickWorks ns2 at (∓8, 14), 9.2 × 8.4 m | **ns1** at (∓8, **8**), 9.2 × 8.4 m |
| TNT | 13 | 13 | **14** |
| Pad | — | dz 1 r 22 | dz 1 r 22 |

Idea: each bin falls about one tower length, so the house sits right in its fall path, and it is one storey low so the hopper legs stay visible down to the base.

## Numbers
| | r1 | r2 |
|---|---|---|
| Spread bot (needs ≥ 70 %) | 84 % | 82 % ✓ |
| Casual bot win | 10/10, used 85 % | 10/10, used 86–100 % |
| Expert bot win | 10/10, used 62 % | 10/10, used 86 % |
| AI testers, first try | 1/3 (84.4 lose · 87.9 win · 73 lose) | **3/3** (89.3 · 88.5 · 85) ✓ |
| Phê | 3.3 (3 · 4 · 3) | **3.5** (3.5 · 4 · 3) ✗ (goal 3.7) |

## Testers r2
| Tester | Style | Result | TNT | Waves | Phê | Note |
|---|---|---|---|---|---|---|
| t4 | spreads evenly | win 89.3 | 11/14 | 2 | 3.5 | wave 1 82 %, then bombed the fallen tanks |
| t5 | impatient, tallest first | win 88.5 | 14/14 | 2 | 4 | 12 TNT in one go → 84.1, "TIMBER!" moment |
| t6 | aims at what holds it up | win 85 | 6/14 | 2 | 3 | legs only → both towers fell forward, 72 %; 1 per house → win |

## What testers said (r1 + r2)
- Best moment every time: towers buckle and the red tanks crash down.
- r1 losses: towers sank in place / fell back; houses 20 m away were missed; the tip ("Drop each bin onto the house in front.") only appears on the loss card.
- r2: easy, little tension (t6 won with 6/14). Many waves end just short of 85 % (82, 84.1, 84.2), and there is no hint which leftover piece is worth %.
- t6: the game said 84.2 %, waited for the next wave, then switched to CLEARED a few seconds later as debris settled (game/UI, outside lane scope; reported).
- Coins: "+1 TNT · 150 · NEED MORE" and "+10" were unclear (economy UI, outside scope).

## Verdict
After 2 rounds (max): tester 3/3 ✓, spread 82 % ✓, phê 3.5 ✗ (goal 3.7). Parked at r2 (2 rounds used). Phê 3.5 still below 3.7. Lead 10/12: r2 clearly beats live → approved for live (?wip=1 guard removed); merged together with Level's commit removing lane D's two Twin Hoppers lines. House height 4.5 m is an lv.js line, noted only.

## lv.js check --fast (r2 build, lane D L52 lines removed)
Fails, same as live (spec §A, 10/12): main tower 35 m < 60 m (concrete stage), houses C/D < 15 m (r2: 4.5 m; live 8.4 m), TNT 14 ≤ 20 (§3), layout same type as slot 51 (Water Tower Hill). The tester line reads lane D's `tester.md`, not these runs. Passes: 82 bodies, all inside pad r 22, CAM-ONE, lesson differs from slots 51/53, spec + figure.
These architecture fails need a rebuild (hero ≥ 60 m, side buildings ≥ 15 m, TNT > 20), which is outside this revisit's brief (hero unchanged). Note: r2 trades house height for visible legs.
Before/after: `docs/levels/52-twin-hoppers-laneb-before-after.png`.

## Live vs lane B r2 (10/12, Lead asked for live numbers)
| | Live (ws-level c15d25a) | Lane B r2 |
|---|---|---|
| AI testers, first try | 0/3 (83 · 83 · 76) | 3/3 (89.3 · 88.5 · 85) |
| Phê | 3.2 | 3.5 |
| Spread bot | 76 % (lose) | 82 % (lose) |
| Houses C/D height | 8.4 m | 4.5 m |
Live tester rows are from lane D's `tester.md`; the live spread figure was measured here on the live build. Lead 10/12: parked, kept behind ?wip=1, not merged; no TNT 12 trial.
