# L07 "Split Ring" (H7, 14/12) — spec

Khai 14/12: "dùng file này để tạo một level khó" with `AG02/fig-hero.jpg` (Agents-Game's Figma hero of an oval three-tier arena, branch `ws-level`).
Same building as AG02 "Ring Arena", **different lesson** (AG02 = pair the arches; that lesson tested 0/3 first-try and "pillars crack, nothing happens").

## Lesson
**Cut the ring on both sides.** An arena ring is a hoop: it stands on its own arches. One gap, or a pair of arches on one side, is bridged and nothing falls. Open a gap (two neighbouring piers) at two places at least 10 of 24 piers apart round the ring and the hoop splits: the whole arena comes down, unzipping from both cuts, tier by tier.
The first instinct (bomb the piers in front of you) does nothing; the fail line names the principle: "Cut the ring on both sides."

## Rule hoop7 (new, engine.js L07 block)
- `hoop7: {armor, gap, w}`: ground ring of N = 24 RC piers ordered by angle; a cut = `w` (2) neighbouring piers killed by TNT; split when two cuts are ≥ `gap`·N (5/12 → 10) apart round the ring.
- `one: true` on the arena: the upper rings hang on the ground ring (their own piers do not count); on split every arena member crushes, delay by angular distance from the nearest cut + 0.3 s per tier.
- Also in the kit (unused with `one`): a ring guarded (TNT and landing ×0.03) until the ring below has split, read at BLAST.

## Blocks
| Part | Role | Size | Structure |
|---|---|---|---|
| A arena | the lesson | oval 30 × 21, 3 rings 5.6 + 5.0 + 3.8 m + flags | per ring 24 RC piers on a true ellipse, 8 deck bands (each bridges 2–5 piers); arches, keystones, red banners, stepped bases, cornices, seats, attic windows, flags = decor |
| L / R gate towers (x ±21, z −9) | the finish, one tip each | 6.8 × 6.8, 3 storeys 4.0 + 3.2 + 3.2 + terracotta pyramid roof | RC corner piers, arched windows, L32 tip rule |
Members 135 (rc 88, mdC 28, cpan 16, base 3).

## Tester (pipeline7 run.mjs, own route P7.hoopT) — TNT 9 (+1 in game = 10)
| check | result |
|---|---|
| oneBomb | 10 % |
| lazy | 8 % |
| allFoot / footOnly / oneWave | 22 / 22 / 14 % |
| right `opp` (2 piers at each end, then each tower) | **88 % win, 8 TNT, 3 waves** (56 > 62 > 88) |
| wrong `pair` (neighbouring pairs) | 11 % |
| wrong `side` (everything on one side) | 17 % |
| fair bot | lost 3/3 |
Verdict PASS (run-e.log).
