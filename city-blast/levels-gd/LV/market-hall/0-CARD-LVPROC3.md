# Slot 3 · Market Hall · card (lane A, D-blast-LVPROC3, 09/12)

Stage: wood. Tier: T (teach). Lesson: "Two tower legs side by side tip it over." TNT 11.

## 1. Card
| Item | Content |
|---|---|
| Lesson | two tower legs side by side tip it over (L1 aim the fall) |
| Feel | "Knock out two legs and the clock tower leans over the market." |
| Wow | the 24.8 m clock tower tips over the square |
| First try fails because | one leg per side, or legs on opposite sides: the tower sags but stands |
| TNT | 11. Used on a win 70–80 % |
| First-try band | 80–90 % |
| New | nothing |

## 2. Round 0 (P0-1, next 7af2a05)
casual 10/10 · expert 10/10 · TNT used 93 % casual / 73 % expert · best-3 52 % (FAIL) · half 58 %.
Probe: the tower alone (2 TNT) = 30–33 % of the score; a stall tipped into its neighbours adds 12–19 % → best-3 ≈ 52 %.
Spec + Figma: missing for this slot (gate 0); card written now.

## 3. Change (round 1)
Market stalls (`wsMarketRow`) 3 → 2 storeys (16.8 → 13.4 m, wood side minimum 12 m): fewer stall chains, and the tower is now
1.85 × the next building, so lv.js measures gates 3/4 by mass (Khai 08/12 (ii), tall-hero rule). Positions, tower and kiosk unchanged.

## 4. Update 09/12: tier T exemption (Lead: "T: gates 3/4/7 do not apply")
Round 1 (stalls 2 storeys) dropped before measuring: with gates 3/4/7 exempt for T, L3 only fails gate 6 by bot (10/10).
L3 stays as on next (no data change). Gate 6 is checked with the AI tester (person-like first try) on the unchanged level.

## 5. AI tester round 0 (unchanged level, 11 TNT, clean build, 6 runs)
| Run | First try | % | TNT | Feel | Phê | Note |
|---|---|---|---|---|---|---|
| 1 | win | 93 | 10/11 | ok | 4 | tower tap too high, wasted |
| 2 | win | 99 | 11/11 | ok | 4 | 2 TNT on clock base did little |
| 3 | lose | 54 | 11/11 | hard | 2 | mid-height taps only took roofs off |
| 4 | win | 93 | 10/11 | ok | 4 | tiny TNT markers |
| 5 | lose | 48 | 11/11 | hard | 2 | mid-body TNT only popped roofs |
| 6 | win | 96 | 8/11 | easy | 5 | front view hides tower legs |
First try 4/6 = 67 % (band 80–90 %), both losses far (48–54 %), both from TNT on 3-storey stall bodies.
→ Round 1 (Lead-approved): stalls 3 → 2 storeys (taps land nearer the legs), 11 → 12 TNT. Testing.

## 6. Final gate table — round 3 (ws-lv-a; tier T: gates 3/4/7 do not apply, Lead 09/12)
| # | Gate | Pass | Result | |
|---|---|---|---|---|
| 0 | spec + drawing | | card (this file); no 1-GD-SPEC / Figma frame for slot 3 | ✗ (docs) |
| A | architecture | rows | tower 30.2 m (was 24.8 ✗), stalls 13.4 m, kiosk (3.4 m ✗) removed, yaw 0 (was 0.12 ✗), pad, layout differs from 2/4, 264 bodies | ✓ |
| 1 | rest | 0 % | 0 % | ✓ |
| 3 / 4 | best 3 / half | — | 78 % / 100 % by mass | n/a (T) |
| 6 | first try | 80–90 % | **AI tester 4/5 = 80 %** (round 0: 4/6 = 67 %); bots 10/10 | ✓ |
| 7 | TNT used | — | 71 % (bots) | n/a (T), in band anyway |
| 8 | tester | ≥ 3, phê ≥ 4 | 5 players, phê 3.6 | ✗ (phê) |
| 11 | fun | collapse, chain | big collapse 68–98 %; chain B → D | ✓ |

Changes on next's data: stalls 3 → 2 storeys; clock tower hall storeys [5, 4.6] → [5, 5, 5] (24.8 → 30.2 m, wood ≥ 30 m); kiosk removed (3.4 m, not a building); yaw 0.12 → 0; TNT 11 → 14.
Headline: AI-tester first try 67 % → 80 %. Image `docs/levels/3-market-hall-before-after.png`.
Open (phê 3.6): from the start camera the tower legs sit behind the front stalls; players who never turn the camera tap walls/roofs (8–28 %).
A fix is layout (open the front pair B/C wider) or the camera rule (Feel); not done in this round.

## LVPROC3 spread rounds (10/12): PARKED after 2 rounds
- R1 reach 2.6: probe spread 1/8 -> 8/8, bot spread 33 -> 98 %; AI spread testers 1/3 (75 % losses: legs hidden in the turned view).
- R2 stall rows beside the tower + tip about legs: legs visible in every view; AI spread testers still 1/3 blind (81/75 % losses, TNT on the tower WALLS; win only after reading the tip).
- Not the camera now: the lesson "TNT on the legs, not the walls" is never shown before the first blast. Options for the Lead: (a) a teach card / pre-blast hint on L3 (new lesson type: needs Khai, D-blast-NONEW); (b) let wall TNT on the tower's 1st storey count for the tip rule (rule change, Level/v15 owner); (c) keep r2 and accept.
