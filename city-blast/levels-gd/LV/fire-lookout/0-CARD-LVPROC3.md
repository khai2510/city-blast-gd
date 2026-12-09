# Slot 10 · Fire Lookout · card (lane A, D-blast-LVPROC3, 09/12)

Stage: wood. Tier: N. Lesson kept: "Two legs side by side tip it that way." (L1). Level's plan for 10 is L4 "break the top, undo the bottom"
(heavy drop7 cab) — asked the Lead 09/12, open.

## 1. Card
| Item | Content |
|---|---|
| Feel | "Tip the 35 m lookout tower across the ranger yard." |
| Wow | the lookout falling onto the ore bins |
| First try fails because | TNT on single legs: the tower leans and stays |
| TNT | 12. Used on a win 70–80 % |
| First-try band | 80–90 % |

## 2. Round 0 (next)
P0-1: casual 8/10 · expert 10/10 · TNT used 100 % (FAIL 7) · best-3 43 · half 44.
lv.js --fast: lookout 29.7 m (wood ≥ 30), sheds B/C 3.7 m, cabins E/F 4.2 m (≥ 12), same layout type as 9 and 11 → 9 rows fail.

## 3. Round 1
- Lookout `wsLookout` 4 → 5 storeys (34.9 m, same design).
- Sheds and cabins removed; two half-timbered lodges (`wsMarketRow`, 16.8 m) added; ore bins D, G (19.4 m) kept.
- Asymmetric layout: lookout left (−14, −6); bins back right (3, −17), (19, −17); lodges in the gaps (11, −3), (−4, 8). Pad (1, −4) r 28.

## Proposal (for Level to collect)
L4 "break the top, undo the bottom" for slot 10 (LESSONS-6-10 plan): would need the lookout cab as one heavy `drop7` member and stiff legs
(a hero-structure change). Lead 09/12: not in LVPROC3; Level + Khai to decide in the curriculum. Slot 10 keeps L1.

## 4. Rounds (lv.js check) — PARKED after round 4
| Gate | R0 | R1 | R2 (G forward) | R3 (G front-right) | **R4 (B forward)** |
|---|---|---|---|---|---|
| architecture rows | 9 FAIL | ✓ | ✓ | ✓ | **✓** |
| 3 best 3 (mass) | 43 (score) | 67 | 80 | 66 | **54** ✗ |
| 4 half (mass) | 44 | 61 | 81 | 61 | **80** ✓ |
| 7 TNT used | 100 | 72 | 72 | 69 | **67** ✗ |
| 6 casual | 8/10 | 10/10 | 10/10 | 10/10 | **10/10** |
| chain / big collapse | | D→G / ✓ | G→B / ✓ | G→B / ✓ | **G→B / 63–99 %** |
Final positions: lookout (−14, −6), bins (3, −17), (21, 6), lodges (11, 2), (−4, 8). Pad (1, −4) r 28. TNT 12.
Headline: architecture rows 9 fail → 0; TNT used 100 % → 67 %. Image `docs/levels/10-fire-lookout-before-after.png`.
Left: gate 3 54 % (lookout + 1 is just over half by mass), gate 7 67 %. Next step if allowed: TNT 12 → 11 (gate 7 ≈ 73 %); AI tester not run on a parked level.

## 5. Follow-up (Lead 09/12): TNT 12 → 11
lv.js: TNT used 78 % ✓ · half 80 % (mass) ✓ · casual 10/10 · chain G→B · big collapse 53–99 % · best-3 54 % (mass) ✗ · architecture ✓.
AI tester 3/3, phê 4. Still parked on gate 3 only (54 % vs < 50 %).
