> **ARCHIVED 08/12/2026 — history only, NOT a rule source.** Rules: `city-blast/levels-gd/RULES.md` (D-blast-RULES1). Process: skill `blast-level-standard`.

# Building a hero level in one pass (lessons of L32's six rounds), 04/12

Khai 04/12: "L32 took six rounds. What matters is to learn the process and the benchmark from it, so the next levels do not take as long."
Sources: `docs/levels/L32-MONUMENT.md` (§1, §3–§3e, §5), `BENCHMARK-L32.md`, `STANDARD-1204.md`.

## 1. What each L32 round fixed, and the rule that prevents it upfront

| Round | What went wrong | Rule from the first build |
|---|---|---|
| 1 Monument | the old hero was 40 m of boxes | **Hero from a Figma tile, 70–90 m for a tower** (1.5–2× now), real storeys of 6 m, glass, interior as decor on the members. Side buildings 20–30 m. |
| 2 RC | "1 TNT and it reacts": too soft; then too hard, 4 TNT on an upper storey still dropped it (the floor cassette broke) | **Structure tier fixed before any test:** piers `hrc` + floor cassettes `mdeck` in the same RC tier (1 TNT chips, 2 rebar, 3 breaks, damage kept between blasts). Corner piers ≤ 1.18 m. Check: **no plan of ≤ 3 TNT drops the hero** (structured + 50 random). |
| 3 Easing | "right direction, too hard": the solution was hard to FIND, not short of TNT | **The lesson opens the hero:** the structure is chosen FROM the level's one-line lesson (Khai 04/12: flexible, not always "two neighbouring piers"). L32's storey rule is one option among others: a shield to clear first, a shell and a core, a chain of spans, a heavy top that must drop first, a fall to aim. Whatever the structure, the lesson must be what makes the solution easy to FIND, and one TNT never drops the hero. Ease by making the solution easier to find, never by spare TNT on Hard; on Easy and Normal, spare TNT follows the STANDARD-1204 bands. |
| 4 Readability | bots won, a person did not: drums 3 px wide and hidden behind a fin, piers out of view | **The opening view shows the solution side:** opening yaw faces the lesson's face; no neighbour in the sight line; the lesson's props are at least as wide as a fingertip on a 393 px screen; opening push-in on the foot. |
| 5 Feedback | the player could not tell they were on the right track; the camera pulled back after a blast | Visible damage stages on the hero's piers (chips → rebar → break) are the feedback. No spot hints (STD-v3 / D-blast-NOHINT); after a blast with the hero still standing, the view returns to its foot. Side buildings forgiving: a TNT on the "wrong" face of a neighbour still sets off its drums. |
| 6 Finish | the tower fell, then 3 losses at 81–85 %: nothing pointed at what was left | **Plan the finish:** after the hero falls, what is left must be readable (side buildings in the open, each with its own lesson prop), and the expert's finish costs at most 1–2 TNT per side building. |

## 2. The one-pass process for each level

1. **Brief (1 page):** inspiration (no real name or logo), silhouette, lesson, tier (Easy/Hard/Super), TNT, the layout sketch: axis, symmetry, the hero in the middle, side buildings as a symmetric pair on the same front line, a third on the axis (front or back), everything inside the yellow pad.
2. **Tile:** Figma tile of the hero and the scene from the 3/4 camera.
3. **Build** with the L32 kit (`M14.api`, `A1.h`, the member keys allowed at that slot, `floorIn` interiors, sectors for round parts). **The structure follows the one-line lesson** (Khai 04/12), e.g. two neighbouring piers for "aim the fall", a shield for "clear the front first", a shell and core for "peel, then the core". The lesson's props sit on the face the camera opens on.
4. **Gates, all in one run** (before anyone plays): the cheapest plans never win (one TNT never drops the hero; "3 TNT like Khai": the cheap combos a player can find) · the expert plan wins with the tier's spare (STANDARD-1204) · lesson-less fails · 0 bonds cracked at rest · everything inside the pad · physics within budget (hero ≤ 270 bodies, level ≤ 450) · tile-vs-game picture.
5. **Playtest and measure the gap** (Khai 04/12): about 5 casual + the medium and expert bots, then the tester agent on the trial build. Read off: first-try win, TNT used, and the **near-miss feel** against the tier's band: Easy / Normal → most wins comfortable, a few near-wins (85–90 %), fails rare; Hard / Super Hard / Boss → **50–60 % of fails are near-losses (70–84 %)**, no far losses (< 50 %), wins mostly near-wins. Write the gap per number (e.g. "first-try 100 % vs 80–90 %: −1 TNT or a stiffer flank").
6. **Tune with surroundings only**, never the hero's look (side buildings: position, height; props; TNT; opening yaw), one lever at a time, then back to step 5 until the gap is closed.
7. **Khai plays the trial artifact**, then it goes to main when he says "duyệt".

## 3. Layout grammar (Khai 04/12: "massive, ordered, not random")

- One axis: the hero at the centre; side buildings as a symmetric pair on one front line; a third building on the axis.
- Three sizes: hero 100 %; the pair 50–60 % of its height; the third about 30 %.
- The lesson picks the structure; the layout grammar picks where things stand.
- Massive means height, not width: widening the hero makes the camera pull back, so it looks smaller.
- The sand is clean: no scattered props; props that stay are lined up with the buildings.

## 4. Hard gates (Khai 04/12 evening): a failed gate means rebuild, never a note

After the first pass of slots 2-5 let misses through as notes (side pair 29-41 % of the hero, 3 TNT clearing 67-80 %), Khai: "đợt này rất hời hợt".

| Gate | Pass | Tool |
|---|---|---|
| Best 3-TNT plan (one blast) | < 50 % | `gate.js`: every pair of hero legs within 5.5 m + 1 TNT anywhere (x4), plus 30 random 3-TNT plans on ground members |
| Best half-TNT plan | < 85 % | `gate.js`: 30 plans, half of them start with the lesson pair |
| Side pair height | 50-60 % of the hero (visible top, roofs included) | screenshot + member tops |
| Casual bot first try (5 players) | 4/5, losses mostly 70-84 % | `dist.js` casual, then medium and expert |
| Look | stands next to L32 in a screenshot: real architecture, decor riding on members | before/after sheet |

## 5. What the rebuild of slots 2-5 taught (04/12 evening)

1. **TNT reach is 3.8 m.** Ground legs closer than about 5 m die in pairs: one TNT dropped a 38 m headframe. Lesson legs at 5 m or more (3 x 3 grid on hx 5.6, or 4 corner legs 7 m apart).
2. **Check the level's `base` rule.** Old slot data carried `"*":"weak"` / `weak-tip` (one leg gone and it goes). A "two side by side" lesson needs `stiff-tip` with `reach 1.6`; side buildings `stiff`.
3. **Check the level's scoring.** `hard7` levels score mass only (no height term): every building then weighs the same and the hero's height does not count. A rebuilt level drops `hard7`.
4. **A tall hero falling sideways sweeps the side pair** (the HERO-08 problem). Put the pair BEHIND the hero on the diagonal (x +-11..13, z -14..-17): a side fall lands in front of them, a back fall passes between them.
5. **Nothing may hide another building's legs.** Rows going back from the camera hide every leg but the first (bots stuck at 78 %). Use an echelon: each next building steps out and back.
6. **Many small buildings next to each other domino.** A pancaking pavilion hit its neighbour 4 m away. Use the ring rule (`api.ring`: two neighbours gone, the storey crushes in place) and wpost legs (not g7post) with 4.6 m gaps.
7. **Share of the % per TNT.** Gate 3 < 50 % needs the solution to cost about 6+ TNT spread evenly: the hero's two legs should bring no more than ~35-45 %, each side unit ~10-15 %.
8. **Cone roofs**: the 4-sided cone is already square to the walls; do not turn it by 45 degrees.

Builders: `src/main/wslv-hero.js` (wsHeadframe, wsOreBin, wsClockTower, wsMarketRow, wsKiosk, wsOastTower, wsOastRound, wsShotTower, wsBrickWorks). Level data: `src/main/wslv.js` TUNE (`set` replaces the parts, `L` sets base / pad / hard7).
