# Slot 5 · Red Barn · card (lane A, D-blast-LVPROC3, 09/12)

Stage: wood. Tier: N. Lesson: "Two legs side by side tip it over." (L1, aim the fall).

## 1. Card
| Item | Content |
|---|---|
| Lesson | two legs side by side tip it over |
| Feel | "Tip the first stave silo and the whole row of silos goes down like dominoes into the farmyard." |
| Wow | four timber stave silos, 31 → 18 m, falling one into the next |
| First try fails because | TNT spread on single legs: the silos lean and stay up |
| TNT | 15. Used on a win 70–80 % |
| First-try band | 80–90 % |
| New | nothing |

## 2. Round 0 (next; lv.js check --fast + P0-1)
casual 10/10 · TNT used 95/100 % (FAIL 7) · best-3 47 · half 51 · FAIL architecture: tallest 17.8 m (wood ≥ 30), silos B/C 10.5 m and
cabins E/F 4.2 m (≥ 12), B/C off the pad, same layout type as L4 (shared 04/12 template: hero + B/C pair + two sheds).

## 3. Change (round 1)
- Barn A (`wsBarn`, unchanged shape) moved to the back right (14, −12).
- The two 4.2 m cabins go. Four timber stave silos (`wsSilo`, same kit) on a diagonal from the back left, stepping down toward the
  front: B 31.5 m, C 27 m, E 22.5 m, F 18 m. The tallest is now a silo (RULES §4: another building may be taller than the "main" one).
- Silo base `weak-tip`, barn `stiff-tip`. Pad (0, −1) r 27. TNT 13 → 15.

## 4. Rounds (lv.js check)
| Gate | R0 next | R1 diag 7/9 m, weak-tip | R2 45°, 13 m, weak-tip | R3 + stiff-tip | **R4 mirrored** |
|---|---|---|---|---|---|
| architecture rows | 9 FAIL | ✓ | ✓ | ✓ | **✓** |
| 3 best 3 | 47 | 63 | 62 | 43 | **39 %** |
| 4 half (7) | 51 | 98 | 99 | 95 | **67 %** |
| 7 TNT used | 95 | 87 | 58 | 75 | **71 %** |
| 6 casual | 10/10 | 10/10 | 10/10 | 10/10 | **10/10** |
| AI tester | — | | | 3/5 (stacked look) | **4/5, phê 3.6** |

## 5. Final gate table (R4, ws-lv-a)
| # | Gate | Pass | Result | |
|---|---|---|---|---|
| 0 | spec + drawing | | card only; no 1-GD-SPEC / Figma | ✗ (docs) |
| A | architecture | rows | tallest silo 31.5 m, all ≥ 12 m (barn 17.8), pad r 30, yaw 0, layout differs from 4 and 6, 262 bodies | ✓ |
| 1 | rest | 0 % | 0 % | ✓ |
| 3 | best 3 | < 50 % | 39 % | ✓ |
| 4 | half | < 85 % | 67 % | ✓ |
| 6 | first try | 80–90 % | AI tester 4/5 = 80 %; bots 10/10 | ✓ |
| 7 | TNT used | 70–80 % | 71 % | ✓ |
| 8 | tester | ≥ 3, phê ≥ 4 | 5, phê 3.6 | ✗ (phê) |
| 11 | fun | collapse, chain | big collapse 61–66 %; B → C 100 % | ✓ |
Headline: architecture rows 9 fail → 0; TNT used 95 % → 71 %. Image `docs/levels/5-red-barn-before-after.png`.
Open: the front silo F stands in front of the barn's legs at the opening (testers: barn legs hard to see).

## LVPROC3 spread rounds (10/12): PARKED after 2 rounds
- R1 barn past the end of the silo row: bots.js spread 66 -> 86 %, all gates but 7 (used 83 %). R2 16 TNT reverted (gate 4 99 %).
- AI spread testers 1/3 (95 / 32 / 64). The silos are one straight diagonal row (17,-15) -> (-8,12.6): from any turned view they stack, so back legs or a whole silo are hidden.
- Proposal for one more round (Lead's OK): break the silo row (stagger 2 forward / 2 back, off both 45-degree sight lines, as L3 r2), barn kept where it is now.
- Lead 10/12: parked r2, next step = separate the silo row from the two 45-degree sight lines, waiting for Khai (the silo row is the main building). R1 not merged (testers 1/3, phê 2.3); next version kept.
