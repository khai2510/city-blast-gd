# Slot 12 · Lakeside Tower · card (lane A, D-blast-LVPROC3, 09/12)

Stage: brick. Tier: N. Slot 12. Lead decision (LVPROC3) = option a: stepped layout like picture B, fix gate-10 points,
gates 3/4 accepted open with the lever lesson, difficulty from needing 2–3 TNT per side building.

## 1. Card
| Item | Content |
|---|---|
| Lesson (1 line) | "Break a whole side of piers. It falls there." (tip the tower onto the street) |
| Feel | "Two piers' worth of the right side and the 48 m tower lies down along the street." |
| Wow | the brick tower falls down the stepped street and takes the first building with it |
| First try fails because | the tower tips away from the street (wrong side), or the side buildings get one TNT each and stay up |
| TNT | 22 (BLDG-TNT20, > 20). Target used on a win 70–80 % (≈ 16) |
| First-try win band | 80–90 % |
| New | nothing (brick opened at 11) |

## 2. Architecture (fix list = LV/lakeside-tower/ART-REVIEW.md)
| Item | Content |
|---|---|
| Tower A | 1890s Chicago-school brick skyscraper, 48 m, same members as before (`laSkyscraper` = `wsSkyscraper` structure). Decor: darker rusticated granite base with an arched stone door + steps, stone cornice over the base, bay windows 0.9 m deep with cream spandrels on z+ and x+, a stone band all round every 4 storeys, round-headed top arcade, 1.2 m cornice with dentils and corner brackets |
| Side buildings (`laBlock` = `wsBlock` structure, own facade each) | B warehouse-office, brown brick, arched top storey, bracketed cornice, dark corner piers · C sandstone club, tall arched door + cream pilasters, low pediment · F corner shop, dark glass shopfront + green awning · G rowhouses, 3 doors with stoops, slate gable with 2 dormers |
| Heights | A 48 m; B 33.6, C 26.4, F 19.2, G 15.6 m: stepping down away from the tower as in picture B |

## 3. Layout
Picture B: tower at the back-left, the street of four steps down toward the front-right on a 35° diagonal (yaw 0, every pier visible).

## 4. Rounds (lane A, 09/12; P0-1 = round 0: casual 10/10, expert 10/10, TNT used 52/36 %, fails 6, 7, 10)
| Round | Change | Result |
|---|---|---|
| 1 | picture-B street on a 35° diagonal, new builders, base stiff | tower falls from 1 TNT and takes B + C; ≈ 8 TNT clears it (probe) |
| 2 | B beside the tower, C/F/G on a 45° diagonal out of the fall path; `pierTnt` 2 on every building (4 TNT each) | lv.js: casual 0/10, expert 0 wins; best-3 53 %, half 63 %; rest 0, pad, yaw, layout, heights ok |
| 3 | F/G back to 1 TNT a pier, stored plan fixed | bots 0/20, all stop at 79 %: a pier with `pierTnt` 2 only dies to 2 TNT **in the same blast**; spread single TNTs never drop C (C 17 % with 4 singles). A trap, not difficulty |
| 4 | six side buildings B–G (picture B mirrored, two stepped streets), 1 TNT a pier; then base `crush` | side buildings within their own height of the tower knock it over (B x− → A, E x+ → A): ≈ 8 TNT clears it |
| park | picture-B street (round 2 geometry), 1 TNT a pier, new architecture | full check below |

**Why it does not converge.** The win needs the tower (≈ 40 % of the score); one tower blast plus its chain gives 50–60 %. Every side building in picture B
stands within one tower height, so either it is crushed by the tower or it knocks the tower down. Each needs 2 TNT (two piers on one side, 1 TNT a pier
on brick). So the cheapest win is ≈ 3 + 2·3 = 9–10 of 22 TNT (≈ 45 %), and gate 7 (70–80 %) cannot be met with 22 TNT without a stacking trap
(`pierTnt` 2) or many more buildings out of the tower's reach (a much wider pad). Parked: the Lead / Khai to choose (a) accept TNT used ≈ 50–60 % on
this lever slot, (b) more buildings on a wider lot (r ≥ 38), or (c) teach stacking (2 TNT on one pier) as this level's lesson.

## 5. Gate table — PARKED state (lv.js check, ws-lv-a)
| # | Gate | Pass | Result | |
|---|---|---|---|---|
| A | architecture | exit 0 rows | A 48.2 m; B 33.6, C 26.4, F 19.2, G 15.6 m; 363 bodies; pad r 33 ok; yaw 0; layout differs from 11/13; lesson line differs from 13 | ✓ |
| 1 | rest | 0 % | 0 % | ✓ |
| 3 | best 3 | < 50 % (open for lever) | 87 % | open |
| 4 | half (11) | < 85 % (open for lever) | 97 % | open |
| 6 | casual first try | 80–90 % | 10/10 | high |
| 7 | TNT used | 70–80 % | **46 %** (P0-1: 52 casual / 36 expert) | ✗ |
| 8 | tester AI | | old 08/12 run (3/3, phê 3.7); not re-run on a parked level | — |
| 10 | architecture score | ≥ 4, independent | new decor per ART-REVIEW; needs Level Art re-score | pending |
| 11 | fun | big collapse, chain | big collapse 95–96 %; A x+ → B 100 % | ✓ |

Headline: TNT used on a win 36–52 % → 46 % (still out of band: parked). Image: `docs/levels/12-lakeside-tower-before-after.png`.
