# L8 Coaling Tower — Khai row 34 check (10/12, lane B, measure only, no build)

The Lead asked for a check before building option a. Row 34 says "the inner frame inside the coal tower is invisible before the blast and still standing after it, so a first wave stalls at 44–54 %". Row 34 was written before L8 r2 went live (8 TNT).
Build: live on next 644acbc (no ?wip). 3 fresh AI testers played L7 → L8 in order and judged only what is on screen.

| Player | Style | L7 | L8 run 1 | % after first wave | L8 run 2 | Phê | Hidden frame after wave 1? |
|---|---|---|---|---|---|---|---|
| a | spreads evenly | lose 37, win 99 | **win 91 %** (8/8, 1w) | 91 % | — | 3 | none seen |
| b | impatient, tallest | lose 38, win 91 | lose 82 % (8/8, 1w) "SO CLOSE" | 82 % | win 88 % (8/8, 2w; wave 1 81 %) | 4 | no frame inside the big tower; a thin ladder frame where the right lattice tower stood, and the 3 small houses barely touched |
| c | aims at supports | win 92 | **win 89 %** (8/8, 2w) | 47 % (only 5 of 8 TNT in wave 1, by choice) | — | 4 | none: the big tower collapsed into flat debris |

**First try 2/3 (91 · lose 82 · 89) · phê 3.67 · spread-touch 98 % (win).**

Verdict: the row-34 problem is **gone** on live. No tester saw an inner frame survive. Full first waves land at 81–91 %, not 44–54 %. The one 47 % first wave held back 3 of 8 TNT on purpose. Option a was not built.
For the Hard target (~1/3 first try with near-miss losses, phê ≥ 3.7), L8 sits on the easy side (2/3, one near miss at 82 %). Two testers called it quick or a bit easy once L7 had taught them "legs, not bodies".
Other (not level): the lock button next to BLAST is never explained; "+1 TNT · 150 · NEED MORE" and "HOLD TO SEE" on the cards are unclear to a tapping player. On L7, the back row of 4 towers reads as one stacked tower from the start view.

## L8 r3 round 1 (Lead 10/12, ?wip=1 only; code ws-lv-b 8bef794): TNT 8 → 7
L8's live entry is lane D's merge:1 entry (TNT 8, B moved), and lane D loads after lane B. Under ?wip=1 only, lane B puts a getter on that key that returns lane D's entry with TNT 7. Off ?wip=1 nothing changes. Hero, props and yaw are unchanged. Before/after: `docs/levels/08-coaling-tower-laneb-r3-before-after.png` (only the TNT counter differs).
"Before" testers = the row-34 check above (live, next 644acbc). L8's data has not changed since: later merges were FX/UI only.

| Player | Style | L7 | L8 run 1 | L8 run 2 | Phê | Note |
|---|---|---|---|---|---|---|
| d | spreads evenly | lose 42, win 99 | lose 51 % (7/7, 1w) | win 85.4 % (7/7, 2w; 84 % after wave 1) | 4 | "spread evenly was dead from the start with 7"; the left tower's legs are mostly hidden behind the big building |
| e | aims at supports | win 92 | **win 92 %** (7/7, 2w) | — | 4 | 2 on the front stilts dropped the big tower (~38 %); it fell straight down, not where aimed |
| f | impatient, tallest | lose 36, win 99 | lose 45 % (7/7, 1w) | win 85.5 % (7/7, 1w) | 3.5 | "side by side: same face or corner?"; front and back legs overlap on screen |

### RULES §9 table, live (8 TNT) vs r3 round 1 (7 TNT)
| Gate (Hard) | Live | Round 1 |
|---|---|---|
| A architecture | B outside pad r 23 ✗ (lane D's move); TNT 8 < 10 ✗ (§3) | same; TNT 7 |
| spec + Figma | missing | missing |
| 1 rest | 0 % ✓ | 0 % ✓ |
| 3 best-3 one blast < 50 % | 83 % ✗ | 83 % ✗ |
| 4 half bombs < 85 % | 84 % ✓ | 48 % ✓ |
| 6 casual bot first try 30–50 % | 0/10 ✗ (19–51 %) | 0/10 ✗ (19–50 %) |
| 7 TNT used on wins 85–100 % | no bot wins | no bot wins (testers' wins: 7/7, 7/7, 7/7 = 100 %) |
| spread-touch | 98 % (win) | 98 % (win) |
| 8 testers L7 → L8 first try ≈ 1/3 | 2/3 ✗ (91 · lose 82 · 89) | **1/3 ✓** (lose 51 · 92 · lose 45) |
| 8 phê ≥ 3.7 | 3.67 ✗ | **3.83 ✓** (4 · 4 · 3.5) |
| near-miss losses | 82 % ✓ | ✗ (51 %, 45 %); both retries won right on the line (85.4 %, 85.5 %) |

Readout: TNT 7 moves L8 into the Hard band for first try and phê. The losses are now clear misses (one bomb per building, or bombs on bodies), and the learned-rule retries win by a hair. The bots don't separate the two versions; the casual bot can't win either way.
