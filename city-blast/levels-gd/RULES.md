# City Blast · Level RULES (canonical) — v1, 08/12/2026

The only rule source for building, tuning or reviewing a level (Khai 08/12: "Ok làm đi", D-blast-RULES1).
Process and commands: skill `blast-level-standard`. Per-level card: `LV/_TEMPLATE/1-GD-SPEC.md`.
Conflict with any other file: this file wins. Conflict with a newer Khai D-xxx: the D-xxx wins; tell the Lead, who updates this file.
Every number names its decision (D-blast-…, in floormen `02_decisions.md`). "OPEN" = waiting for Khai; follow the stated default.
Old rule docs are in `levels-gd/archive/` (history only, never a rule source).

## 1. Win / lose (fixed, every level)
| Rule | Value | D |
|---|---|---|
| Pass | 85 % of buildings down | THRESH-2 |
| Protected (blue) building damage | ≤ 5 %, else lose | THRESH-2 |
| Street / road rule | none | THRESH-2 |
| Blasts per level | unlimited | THRESH-2 |
| Level length | ~2 min | THRESH-2 |
| Stacking TNT on one spot | allowed | STACKOK |
| Tap | bomb lands exactly where tapped; no tap assist | TAPEXACT |

## 2. Numbers by tier (the one table)
| Tier | First-try win | TNT used on a win | Losses |
|---|---|---|---|
| Easy / Normal / teach / relief | 80–90 % | 70–80 % | rare; a few near-wins 85–90 % |
| Hard | 30–50 % | ~90 % (no spare) | 50–60 % near (70–84 %), none < 50 % |
| Super Hard / Boss | 25–35 % | ~90 % (no spare) | as Hard |
Sources: LVSTD, LVPROC, TNTTIGHT. Make a level easier by making the solution easier to find, never by spare TNT on Hard+.
Other bands (game-designer skill §3, hard-level skill criteria.md §3) do NOT apply (LVSTD, HARDSKILL).

## 3. TNT given
| Levels | TNT | D |
|---|---|---|
| 1 | 4 | LVSTD |
| 2–11 | ≥ 10 | LVSTD |
| ≥ 12 | > 20, and the level must really NEED it: TNT used on a win inside §2 (a level won with 9 of 22 fails) | BLDG-TNT20, RULES1 |
| Sky Saucer (53) | 9 today — OPEN: exception or retune | L32-AT53, BLDG-TNT20 |
Reach > 20 with a bigger level (more / taller buildings), never by padding the count.
Engine fact for counting TNT (lanes A/C, 09/12): a building falls when the ground legs of ONE face each take about 1 TNT; `pierTnt` does not change this on walled storeys, and it only counts TNT in the same blast (spreading single TNT over waves never drops it). So real TNT need ≈ ground legs on the falling faces + barrels; > 20 real TNT needs about 20 such legs across the level.

## 4. Buildings and architecture
| Rule | Value | D |
|---|---|---|
| What is built | buildings only (homes, offices, blocks, halls…); no water tanks, hoppers, cranes. OPEN: old levels? default = new/rebuilt levels only | BLDG-TNT20 |
| Copying | inspired by real buildings, not identical; no real name, logo, text | LEGALSKIP, ART-2 |
| Tallest building | wood (1–10) ≥ 30 m · brick (11–20) ≥ 45 m · concrete+ (21+) ≥ 60 m | CH12-20 |
| Every other building | ≥ 12 m (wood) · ≥ 15 m (brick+); may be taller than the "main" one | CH12-20, SIDEARCH |
| Relief "phá đã tay" | 9–12 buildings, 15–25 m — OPEN (default: allowed on relief levels, lv.js exempts tier R) | — |
| Hard levels placed as-is | keep their buildings; heights exempt — OPEN (default: exempt) | — |
| Legacy exemption: L9 Water Tower | keeps its water tower hero (a tank, not a building) and its height; "buildings only" does not apply to it (Lead 10/12) | Lead 10/12 |
| Architecture | real architecture: storeys, facade, roof, entrance, signature details; never stacked boxes or a toy | SIDEARCH, POLISH2 |
| Architecture brief (card) | style + era, silhouette from far, 3 signature details, storeys, materials, 2–3 reference images | RULES1 |
| Architecture score | independent reviewer, 1–5 on: reads at phone size · signature details · proportions · not a toy · game shot matches the approved drawing. Every item ≥ 4 | RULES1 |
| Massive | by height, not width | HERO-MONUMENT |
| Hero shape | never changed for difficulty; tune with surroundings, TNT, position | HERO-PROC, LVPROC |
| Structure | chosen from the level's one-line lesson | LVPROC |
| Bodies | ≤ 270 per building, ≤ 450 per level — OPEN vs NOCAP; default: warning only | NOCAP, PERF |
| Perf | iPhone 11: 60 fps planning, ≥ 30 fps collapse, ≤ 150 draw calls, ≤ 100k triangles, physics ≤ 8 ms/step | PERF |

## 5. Materials and new things
| Rule | Value | D |
|---|---|---|
| Ladder | wood < brick < concrete/RC < steel; nothing immune; glass is decor | MATCURVE |
| Which material where | by the chapter curve and unlock slot | MATCURVE |
| Unlock slots | Wrecking Ball 9 · brick 11 · blue 15 · camera turn 16 · Net 19 · concrete 21 · red drums 25 · Sky Strike 31 · multi-blast 33 · steel 36 · drop-first 51 (`src/g7hard/patch.js` INTRO_AT) | LICH-V2 |
| Launch | nothing before its slot; first level with it teaches it; ≤ 1 new thing per level; intro card before the level | LAUNCH, SCHED, INTROFIRST |
| Nothing new | no new rule / material / mechanic / meaningful decor / lesson without a Khai D-xxx | NONEW |
| Props | trees, cars = decor, not scored; few | PROPS |

## 6. Layout and camera
| Rule | Value | D |
|---|---|---|
| Order | architectural: axis, right angles, symmetry, rows, clean diagonals; never random | LVSTD |
| Pad | every building, blue included, inside the sand pad | PAD |
| Camera | one rule for every level (20.6° tilt, turn +45°, keep framing); **no per-level yaw or angle** | CAM-ONE |
| Repeat | no layout shape or architecture repeated on adjacent levels; a building whose removal changes nothing is surplus | CH12-20 |
| Opening view | no building hides another's legs; lesson parts visible and fingertip-sized at 393 px | LVPROC |

## 7. Hints and feedback
| Rule | Value | D |
|---|---|---|
| Placement hints | none: no dots, tip line, arrows, camera push to the solution | NOHINT |
| Fail line | states the principle, not the place (≤ 9 words); never names a building already down | NOHINT |
| Allowed | L1 hand pointer; forced first use of a new booster/material; physical cracks/smoke | NOHINT |

## 8. Fun — "cuốn, phê" (measured; Khai 08/12, numbers tunable)
| Metric | Pass | Tool | D |
|---|---|---|---|
| Big collapse | the winning blast drops ≥ 50 % of the level within one collapse (≤ 4 s) | bot % over time | RULES1 |
| Chain | a winning plan has ≥ 1 building that brings another down | collision log | RULES1 |
| Near miss | on Hard+, most losses end at 70–84 % (§2) | bots | LVPROC |
| Pace | ≤ 2 min; Hard never twice in a row; 1–2 relief levels after Hard/Boss | time bot, order | THRESH-2, LVSTD |
| Fresh | adjacent levels differ in architecture, layout and lesson | lv.js | CH12-20 |
| Feel | tester AI "phê" score ≥ 4/5 and names the best moment | play.js / tester | RULES1 |
| Wow moment | the card's "ấn tượng" line is visible in the shots / clip | shots | LVPROC |

## 9. Gates (all must pass before a level is reported; fail = fix from B3, content change = redo from B1)
| # | Gate | Pass | Tool |
|---|---|---|---|
| 0 | card + approved drawing before build | both exist, card approved | `lv.js gate0` |
| A | architecture (§4, §6) | rows met | `lv.js check` (exit 1 = do not report) |
| 1 | at rest | 0 broken, 0 % fallen | `gate.js` rest |
| 2 | 1 TNT anywhere | never drops a building the lesson needs several for | 1-TNT probe |
| 3 | best 3 TNT, one blast | < 50 % (OPEN for lever lessons; default applies) | `gate.js` |
| 4 | half the TNT, one blast | < 85 % | `gate.js` |
| 5 | lesson test (wrong way) | < 80 % | spec script |
| 6 | casual bot first try (≥ 10 runs) | §2 band | `dist.js casual` |
| 7 | TNT used on a win | §2 band (and §3 for ≥ 12) | `dist.js expert` |
| 8 | tester AI | ≥ 3 players, inside §2, "phê" ≥ 4/5 | `graph/play.js` → `LV/<slug>/tester.md` |
| 9 | perf / physprof | §4 perf; untouched levels' hash unchanged | `physprof.js` |
| 10 | architecture score | §4 every item ≥ 4 (independent reviewer, not the builder) | `check-compare.png` + review |
| 11 | fun | §8 rows | bots + shots |

## 10. Way of working (D-blast-LVPROC2)

> **D-blast-LVPROC3 (Khai 09/12, overrides 1, 2 and 4 below for slots 1–36):** "các số từ level 1 tới 36 đã có thì bắt đầu chạy cùng một lúc làm level design lại, coi đã đạt chuẩn hay chưa và làm luôn; tự làm, tự chạy, không cần Khai involve nhiều; 4 tiếng một lần kiểm tra kết quả."
> - Three lanes run at once: **A = slots 1–12, B = 13–24, C = 25–36**, each its own session and branch (`ws-lv-a`, `ws-lv-b`, `ws-lv-c`). Level (`ws-level`) keeps P0-1 for 37–58, the shared tools and review.
> - A lane edits only its own levels: data in `src/main/wslv-lane-<x>.js`, its own `levels-gd/LV/<level>/` folders, its own lines of `wslv.js` TUNE (one level per line). Shared tools, RULES, LEVEL-STATUS.json: Level only.
> - Cards are approved by the Lead (not Khai). Khai reviews results every 4 hours on the sheet and the before/after page; a "sửa"/"bad" there sends the level back.
> - Tuning rounds: up to 4 per level, then the level is parked with numbers and the lane moves on (never stop the lane to wait).
> - Rules that still need Khai: new game elements (D-blast-NONEW), changing a decided rule (e.g. BLDG-TNT20), money/publish.
1. **One level at a time.** Next level only after this one passed every gate and the Lead re-checked it.
2. **Card first.** The Lead writes the card (template), Khai approves it; then the drawing (3 options, 1 picked); then build.
3. **Builder ≠ reviewer.** The level agent builds; a separate reviewer scores gate 10–11; the Lead re-runs `lv.js check` + bots on the reported commit before the Planner.
4. **Two tuning rounds max.** Still failing → stop, report the numbers and ask. Never send more variants instead.
5. **Report = gate table.** A report without the full §9 table (numbers, not "ok") is not a report.
6. **Learning loop.** Every Khai rejection becomes one line in `city-blast/LEARNINGS.md` §5 AND, where measurable, a new check in `lv.js`, in the same commit.
7. **References.** Each card cites 2–3 reference images (building style); competitor screenshots live only in the private floormen repo, never here.
Target: ≥ 70 % of levels approved by Khai on first showing.

## 11. Open items (Khai)
body cap vs NOCAP · relief 15–25 m pattern · H as-is heights · Sky Saucer TNT · gate 3 for lever lessons · buildings-only on old levels.
