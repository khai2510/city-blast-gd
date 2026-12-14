# AG02 "Ring Arena" — summary (14/12)

Khai picked B · Oval Arena. Figma: file ZrGEsdJfokXjKgZrZroJ6y, page "AG02 Oval Arena (14/12)" (198:2): fig-hero.jpg, fig-sides.jpg, fig-layout.jpg.
Lesson: pair the arches (toolbox `ring` rule: 2 neighbouring sectors of a ring dead = that ring drops). Ground ring = hrc massive piers + layer7 n2.
Test page: `bash city-blast/levels-gd/AG02/build-test.sh out.html` (slot 37). Shots: shot-open.png, shot-waves.jpg.

## Gates (pipeline7 run.mjs, ringTest patch = fixed TNT, own pair/spread bot)

| Round | TNT (game) | oneBomb | lazy | allFoot | footOnly | oneWave | right (pair) | wrong (spread) | fair bot | verdict |
|---|---|---|---|---|---|---|---|---|---|---|
| r1 | 22 | 21 | 1 | 16 | 18 | 15 | 90 win, 20 TNT, 7 w | 36 | 1/3 | PASS |
| r2 var a (no hrc) | 22 | 21 | 43 | 88 | 96 | 97 | 91 | 47 | 3/3 | FAIL |
| r2 var b (no hrc) | 19 | 21 | 43 | 87 | 96 | 19 | 91 | 44 | 3/3 | FAIL |
| **r2 var c (kept)** | **24** | 26 | 1 | 18 | 19 | 17 | 91 win, 20 TNT, 7 w | 34 | 2/3 | PASS |

## AI newcomers (first try, % / phê)

| Round | careful | spreader | impatient | first-try wins | phê avg |
|---|---|---|---|---|---|
| r1 (22) | lose 72 / 2 | lose 65 / 2 | lose 12 / 2 | 0/3 | 2.0 |
| r2 (24, tower ground walls) | lose 82 / 3 | lose 50 / 2 | lose 64 / 2 | 0/3 | 2.3 |

Hard band wants 30–50 % first-try. **Not reached after the 2 allowed rounds → to Lead.**

## What the players say (both rounds)
- Big moment works: when a ring finally caves in (10→56, 16→81) it is the best part.
- Ground ring (hrc + layer7) reads as "pillars crack, nothing happens" for 1–2 waves (0–2 %). Against "hit the base" from 36 levels before.
- The fail tip "Two arches side by side" is too vague for a ring; literal pairs on the ground do ~nothing in wave 1.
- Gate towers: with ground walls they eat 3+ TNT and crumble in place, not tip.
- Same plan gives very different % between runs (44 vs 81) → feels random.
- Out of scope (Game Feel): camera drifts after taps; auto-blast at 0 TNT; broken stubs look tappable.

## Options for a 3rd round (needs Lead OK)
1. Ground ring plain RC (no hrc), but upper rings hrc: the base pair drops the whole arena at once (big moment in wave 1), the upper rings land standing and need their own pair (the lesson). Guard foot/oneWave with fewer TNT.
2. Keep r2, +2 TNT (26) and towers back to open ground storey (r1) → cheaper side buildings.
3. Park AG02; take the lesson into a smaller ring (one ring + 2 towers).
