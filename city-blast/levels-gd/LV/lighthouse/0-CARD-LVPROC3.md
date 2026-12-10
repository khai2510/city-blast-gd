# Slot 4 · Lighthouse · card (lane A, D-blast-LVPROC3, 09/12)

Stage: wood. Tier: N. Lesson: "Two legs side by side tip it over." (L1).

## 1. Card
| Item | Content |
|---|---|
| Feel | "Knock two legs out from under the 30 m lighthouse and it keels over beside the harbour sheds." |
| Wow | the striped lighthouse toppling |
| First try fails because | one TNT per leg spread round the base: it sags, stays up |
| TNT | 12. Used on a win 70–80 % |
| First-try band | 80–90 % |

## 2. Round 0 (next)
P0-1: casual 10/10 · TNT used 70/50 % (FAIL 7 expert) · best-3 48 · half 62.
lv.js --fast: lighthouse 21.5 m (wood ≥ 30), cabins E/F 4.2 m (≥ 12), bins B/C off the pad, same layout type as 5 → 7 rows fail.

## 3. Round 1
- Lighthouse (`wsWindmill` light, same design) 4 → 6 storeys at 4.2 m: 30.7 m.
- Cabins out; two seaside bath houses (`wsBathHouse`, 14.7 m) in; ore bins kept.
- Asymmetric layout: lighthouse right (12, −8); bins back left (−16, −16), (−2, −16); bath houses in the gaps (−9, 3), (−23, 4). Pad (−4, −5) r 27.

## 4. Rounds (lv.js check)
| Gate | R0 next | R1 | R2 (bath 4 st, 13 TNT) | R3 (yard spread) | **R4 (bath 5 st)** |
|---|---|---|---|---|---|
| architecture rows | 7 FAIL | ✓ | ✓ | ✓ | **✓** |
| 3 best 3 | 48 | 54 (mass) | 63 (mass) | 50 (mass) | **38 %** (score; lighthouse < 1.6 × next) |
| 4 half | 62 | 57 | 41 | 41 | **35 %** |
| 7 TNT used | 70/50 | 83 | 72 | 72 | **73 %** |
| 6 casual | 10/10 | 10/10 | 10/10 | 10/10 | **10/10** |
| AI tester | — | | | | **5/5, phê 3.8** |
Final: lighthouse (16, −8) 30.7 m; bins (−21, −16), (−7, −16) 12.6 m; bath houses (−14, 3), (2, 5) 21.5 m; pad (−1, −5) r 28; 13 TNT.
Headline: architecture fails 7 → 0; TNT used (expert) 50 % → 73 %. Image `docs/levels/4-lighthouse-before-after.png`.
Open: phê 3.8; first try 5/5 is on the easy side of the band.

## Round 5 (10/12, Lead: new spread tester lost 3/3)
- Change: lighthouse base reach 1.6 -> 2.6 (two NEARBY legs, not only side by side). Lose tip: "Two nearby legs topple the lighthouse."
- lv.js check: casual 10/10, used 73 %, best 3 38 %, half 41 %, chain F -> E, all architecture rows pass.
- Spread: random-face probe 4/8 -> 8/8; bot spread gate 98 -> 100 % (EASY, not blocking); AI spread testers 2/3 first try (target >= 2/3), phê 3.3.
- Open: in the turned view the orange bath house hides the lighthouse legs (run 3 loss); "double-tap" hint bubble covers the legs (UI, Feel).
