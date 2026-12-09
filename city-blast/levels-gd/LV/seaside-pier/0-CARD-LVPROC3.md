# Slot 6 · Seaside Pier · card (lane A, D-blast-LVPROC3, 09/12)

Stage: wood. Tier: N. Slot 6. Lesson L2 sweep (Level 09/12, LESSONS-6-10.md). TNT 12 (Lead).

## 1. Card
| Item | Content |
|---|---|
| Lesson (1 line) | L2 sweep: "Drop the tall pavilion onto the row." |
| Feel | "One push on the pavilion and half the pier goes with it." |
| Wow | the 31.6 m domed pavilion falls sideways down the pier and flattens a row of bath houses |
| First try fails because | the pavilion is dropped on its own (front/back) or toward the short side, and the houses get 2 TNT each |
| TNT | 12. Used on a win 70–80 % |
| First-try band | 80–90 % |
| New | nothing |

## 2. Round 0 (next, P0-1 at 11 TNT + LV/seaside-pier/check.txt)
casual 10/10 · expert 10/10 · TNT used 88 / 82 % (FAIL 7) · best-3 54 % (FAIL 3) · half 55 % · layout same type as old L7 (FAIL, L7 changed since) · AI tester 09/12 at 12 TNT 3/3 "easy", used 83–100 %.
Probe at 12 TNT: 2 TNT on the pavilion's left legs drop it plus all three row houses (B, C, D) = 54 %. That one sweep is 4 of 5 buildings.

## 3. Change (round 1)
- A sixth building F (bath house, 4 storeys, 18.1 m, same `wsBathHouse` kit) at the right end of the pier (x 27), so the right side
  (E + F) weighs as much as the left row and the sweep alone is < 50 % (probe: left sweep 46 %, right sweep 49 %).
- B 2 m further out (x −27). Pad centred, r 31. 12 TNT. Hero (pavilion) unchanged.

## 4. Rounds (lv.js check)
| Gate | R0 (11 TNT) | R1 (+F, B out, 12) | R2 (F 5 storeys, 14) | **R3 (E 5 / F 4, 16)** |
|---|---|---|---|---|
| 1 rest | 0 | 0 | 0 | **0** |
| 3 best 3 | 54 % | 51 % | 51 % | **51 % (open: sweep lesson, Lead 09/12)** |
| 4 half | 55 % (5) | 54 % (6) | 55 % (7) | **92 % (8)** ✗ |
| 6 casual | 10/10 | 10/10 | 10/10 | **10/10** |
| 7 TNT used | 87 % | 96 % | 87 % | **74 %** ✓ |
| big collapse / chain | yes | yes | yes | **55–97 % / A x+ → F** |
| layout vs 7 | same (old L7) | 40 % | 40 % | **40 % (differs)** |
| AI tester | 3/3 (12 TNT) | | | **3/3, phê 4, all use 16/16** |

## 5. Gate table — final (R3, ws-lv-a)
| # | Gate | Pass | Result | |
|---|---|---|---|---|
| A | lv.js check | rows | heights A 31.6 / 14.7–21.5 m, 344 bodies, pad r 31, yaw 0, layout differs from 5 and 7 | ✓ |
| 1 | rest | 0 % | 0 % | ✓ |
| 2 | 1 TNT | — | every building needs 2 (1 TNT: 4–14 %) | ✓ |
| 3 | best 3 | < 50 % | 51 % | open (Lead) |
| 4 | half (8) | < 85 % | 92 % | ✗ (same lever: the two sweeps cost 4 TNT) |
| 5 | wrong way | < 80 % | one TNT per building, no sweep: 1 TNT a building → each needs 2 → 12 TNT for 6 houses; pavilion to the front/back sweeps nothing (A z+ 2 TNT = 32 %) | ✓ |
| 6 | first try | 80–90 % | bots 10/10; AI tester 3/3 | high |
| 7 | TNT used | 70–80 % | bots 74 %; testers 100 % (they spend all) | ✓ bots |
| 8 | tester | ≥ 3, phê ≥ 4 | 3, phê 4 | ✓ |
| 9 | perf | ≤ 450 | 344 | ✓ |
| 11 | fun | collapse, chain | big collapse 55–97 %; A x+ → E, F | ✓ |

Headline: TNT used on a win 87 % → 74 % (bots); best-3 54 % → 51 %. Image `docs/levels/6-seaside-pier-before-after.png`.
Rounds used 3 of 4. Gate 4 is not tuned further: a half-stock gate cannot pass on a level whose expert solution is two 2-TNT sweeps
unless the stock is ≤ 11 (and then gate 7 goes to 87–96 %). Lead to choose: 16 (gate 7 ✓, gate 4 ✗) or 12 (gate 4 ✓, gate 7 ✗).
