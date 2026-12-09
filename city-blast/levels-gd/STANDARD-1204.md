> **ARCHIVED 08/12/2026 — history only, NOT a rule source.** Rules: `city-blast/levels-gd/RULES.md` (D-blast-RULES1). Process: skill `blast-level-standard`.

# Level standard 04/12 (Khai)

Khai, 04/12, in the Level Design chat. This standard replaces the first-try win bands of `docs/GAME-DESIGN-CHECKLIST.md` §3 for City Blast levels.
The Lead records it in 02_decisions.

## 1. Bands per tier

| Tier | First-try win | TNT used on a win | Minimum TNT |
|---|---|---|---|
| Easy / Normal (and teach, relief) | **80–90 %** | **70–80 %** (20–30 % left) | **10** (level 1: 4, see below) |
| Hard | **30–50 %** | **about 90 %** | **10** |
| Super Hard / Boss | **25–35 %** | **about 90 %** | **10** |

**Exception (Khai 04/12):** level 1 keeps its small TNT count (4). Four TNT are enough to teach the first tap, so the minimum of 10 does not apply there.

The old rules still apply: no two Hard levels in a row; a relief level after each Hard or Boss; change one lever at a time and measure again.

## 2. The buildings

- A level only works if it gives a sense of breaking apart and blowing up. That needs at least 10 TNT **and** massive buildings.
- The layout is strategic and architectural: straight lines, right angles, symmetry, or another clear order. Buildings are never placed at random.
- This builds on D-blast-SIDEARCH (04/12) and D-blast-HERO-MONUMENT.


## 2b. How to build a building: the Level 32 method (Khai 04/12)

Khai 04/12: "build the buildings by learning from level 32, the one we benchmarked: the brief, the investment, the art."
Sources: `BENCHMARK-L32.md`, `docs/levels/L32-MONUMENT.md` (§1 what was built, §5 rules for every hero).

| Step | L32 method | What a level must show |
|---|---|---|
| 1. Brief | an iconic building, painted first as a Figma tile; the level has one lesson | one-line brief: inspiration, silhouette, lesson; tile before the build |
| 2. Investment (structure) | 427 real members: every pier, slab and pane is a body; 6 m storeys; corner and mid piers; RC tier (1 TNT chips, 2 show the rebar, 3 break; damage stays) | the hero is 70–90 m for a tower (1.5–2× now), with real storeys; side buildings 20–30 m; no "stacked concrete boxes" |
| 3. Art (detail) | real glass that reflects the sky; an interior seen through it (floors, core, stairs, furniture, lamps) as decor on the members; round parts cut into 16 sectors that break with their members | readable from the overview camera; it breaks into pieces you can recognise |
| 4. Side buildings | each has a role: red drums at the corner piers, a boundary ring, a road | each side building has a role (shield, gift, hard one, easy one, protected neighbour) and is real architecture (D-blast-SIDEARCH) |
| 5. Layout | the hero in the middle; side buildings placed for the lesson; neighbours outside the hero's widest part + 8 m | straight lines, right angles, symmetry or another clear order; everything inside the yellow pad (D-blast-PAD) |
| 6. Feel | storey rule (two neighbouring piers drop it); tip rule (it falls towards the blasted side); free chain from red drums | at least 10 TNT (level 1: 4); a big collapse |
| 7. Checks | load, 0 bonds cracked at rest, bots, tile-vs-game picture | + the bands in §1 and a picture in the score sheet |

**Conflict to settle:** L32 says "make a level easier by making the solution easier to find, never by giving spare TNT; the expert ends with 0–1
left". The 04/12 bands give an Easy/Normal level 20–30 % spare TNT. This file follows the newer 04/12 bands (spare TNT on Easy/Normal,
about 10 % on Hard and Super Hard), and keeps the L32 rule for Hard and Boss levels.

### Score sheet for each level (task b), 0–5 per row
1. Mass: the hero's height and members against L32 (70–90 m, 150–430 members).
2. Architecture: a real building type with storeys, piers, glass and detail, not boxes.
3. Side buildings: each has a role and is real architecture.
4. Layout: order (axis, right angles, symmetry), everything inside the pad.
5. Collapse: it breaks into big readable pieces, with a satisfying fall.
6. Bands: first-try win and TNT used inside §1.
Each level gets a screenshot from the opening camera and one from mid-collapse.

## 3. Open questions for Khai

1. ~~Does the 10-TNT minimum also apply to tutorial levels 1–3?~~ Level 1: no, 4 TNT stays (Khai 04/12). Level 3 (6 TNT) is still open.
2. ~~Is "win rate" the first-try win rate?~~ Yes (Khai 04/12).
3. ~~Does Boss share the Super Hard band?~~ Yes, Boss uses the Super Hard band (Khai 04/12).
4. The 10-TNT minimum after the L32 method (L32 has 9 TNT): (1) drop it, or (2) 10 by default, 7–9 allowed for an L32-style hero. Open.

## 4. Measured against the bands on 04/12

Data: the 3 WS-BOT3 bots, plus the human testers where 5 or more people played.

- Easy/Normal: 33 of 43 levels are too easy (everyone wins on the first try), 8 are too hard, 2 are in the band.
- Hard: 3 of 7 are in the band.
- Super Hard/Boss: none of the 6 is in the band.
- 13 levels have fewer than 10 TNT (level 1 is exempt): 3, 10, 11, 24, 26, 29, 35, 37, 49, 51, 52, 53, 55.

The bot estimate is coarse: 3 runs give steps of 0/20/30/50/70/80/100 %. Before tuning, measure each level 15–20 times with varied casual players.
