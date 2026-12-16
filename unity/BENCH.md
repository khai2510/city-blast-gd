# Web vs Unity bench plan (slots 1–5)

Goal: give Khai three numbers per level to decide the port: **fps on a weak phone**, **collapse feel**, **% destroyed for the
same TNT plan**. Same levels, same TNT, same phone.

## A. Same TNT plan → % destroyed (determinism of the port)

The exporter stores each level's own solution (`L.sol`, the plan the level bot plays) as host body + point, and what the web
scored with it at export time:

| Slot | Level | TNT in plan / given | Web result (export, Chromium, seed 1) |
|---|---|---|---|
| 1 | Twin Mills | 2 / 4 | 97.0 %, WIN in wave 1 |
| 2 | Pit Head | 10 / 13 | 93.9 %, WIN in wave 1 |
| 3 | Market Hall | 6 / 14 | 91.1 %, WIN in wave 1 |
| 4 | Lighthouse | 10 / 12 | 98.6 %, WIN in wave 1 |
| 5 | Red Barn | 10 / 15 | 98.2 %, WIN in wave 1 |

Unity: load the level, press **P** (or PLAN), **B**, wait for the end of the wave, note the % (the debug overlay shows the web
number next to it). Do it **5 times per level** (Spring mode; Rigid, key J, is debug only and does not hold the buildings). PhysX is deterministic on
one machine with the same inputs, so 5 runs should match; if they don't, note the spread.

Pass mark for "the port keeps the levels": every level within **±5 points** of the web and on the **same side of 85 %**
(every level WINs in one wave with its plan). Outside that, the levels need retuning in Unity (bond k / capacities,
solver iterations): note how far off and in which direction (stands too much / falls too easily).

Also play each level by hand once per platform with the same taps (photo of where the TNT went), for a feel check.

## B. Frame rate on a mid and a low phone

Phones: one **low** Android (2–3 GB RAM, e.g. a Galaxy A0x / A1x class) and one **mid** iPhone (iPhone 11–13 class). Battery
> 50 %, not charging, brightness 50 %, other apps closed, 2 minutes idle before.

| Measure | Web (Safari / Chrome, the published build) | Unity (development build) |
|---|---|---|
| Idle fps in planning (5 s) | `?metrics=1` panel, or `__blast.state().fps` | overlay `fps` |
| Collapse fps: min and average from BLAST to the card | `__blast.perf()` after the level (`avg`, `max` frame ms, `p95`) | overlay `fps`; Unity Profiler attached for min / avg |
| Physics ms per step during the collapse | `__blast.perf().stepAvg` | overlay `physics ms/step` |
| Peak body count | `__blast.state().bodies` | overlay `bodies` |
| Load time (tap level → playable) | stopwatch | stopwatch |

Unity build settings for the bench: Development Build ON (for the overlay and Profiler), IL2CPP, ARM64, target 60 fps
(`Application.targetFrameRate = 60` is set in code), vSync off. Do the run twice; keep the second.

## C. Collapse feel (blind A/B)

Record the screen of both versions for the same plan on the same phone (5 levels × 2 versions = 10 clips, 10 s from BLAST).
Shuffle, show them to Khai and one tester without saying which is which. Score 1–5 on:

1. **Weight** — does it fall like something heavy (speed, no floating)?
2. **Readability** — do you see *why* it fell (the legs go, it tips that way)?
3. **Break-up** — pieces, chunks, rubble pile: satisfying or messy?
4. **Stability before BLAST** — does anything wobble, sag or creep?
5. **Settling** — does the rubble come to rest in a believable time?

Note jitter, bodies flying off, explosions of overlapping parts, and joints stretching (visible gaps) separately.

## D. Report

One table per level: % (web / Unity), fps idle / collapse (web / Unity) per phone, physics ms, feel score.
Plus a short list: what Unity did better, what got worse, what would need retuning for a full port. Send it to the Lead.
