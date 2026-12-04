# Building a hero level in one pass (lessons of L32's six rounds), 04/12

Khai 04/12: "L32 took six rounds. What matters is to learn the process and the benchmark from it, so the next levels do not take as long."
Sources: `docs/levels/L32-MONUMENT.md` (§1, §3–§3e, §5), `BENCHMARK-L32.md`, `STANDARD-1204.md`.

## 1. What each L32 round fixed, and the rule that prevents it upfront

| Round | What went wrong | Rule from the first build |
|---|---|---|
| 1 Monument | the old hero was 40 m of boxes | **Hero from a Figma tile, 70–90 m for a tower** (1.5–2× now), real storeys of 6 m, glass, interior as decor on the members. Side buildings 20–30 m. |
| 2 RC | "1 TNT and it reacts": too soft; then too hard, 4 TNT on an upper storey still dropped it (the floor cassette broke) | **Structure tier fixed before any test:** piers `hrc` + floor cassettes `mdeck` in the same RC tier (1 TNT chips, 2 rebar, 3 breaks, damage kept between blasts). Corner piers ≤ 1.18 m. Check: **no plan of ≤ 3 TNT drops the hero** (structured + 50 random). |
| 3 Easing | "right direction, too hard": the solution was hard to FIND, not short of TNT | **The lesson opens the hero:** the level's element (red drums, etc.) sits at two neighbouring piers, so the solution is found by the lesson. **Storey rule** on from the start (two neighbouring piers gone = it falls; one pier or two apart never). Ease by making the solution easier to find, never by spare TNT on Hard; on Easy and Normal, spare TNT follows the STANDARD-1204 bands. |
| 4 Readability | bots won, a person did not: drums 3 px wide and hidden behind a fin, piers out of view | **The opening view shows the solution side:** opening yaw faces the lesson's face; no neighbour in the sight line; the lesson's props are at least as wide as a fingertip on a 393 px screen; opening push-in on the foot. |
| 5 Feedback | the player could not tell they were on the right track; the camera pulled back after a blast | Visible damage stages on the hero's piers (chips → rebar → break) are the feedback. No spot hints (STD-v3 / D-blast-NOHINT); after a blast with the hero still standing, the view returns to its foot. Side buildings forgiving: a TNT on the "wrong" face of a neighbour still sets off its drums. |
| 6 Finish | the tower fell, then 3 losses at 81–85 %: nothing pointed at what was left | **Plan the finish:** after the hero falls, what is left must be readable (side buildings in the open, each with its own lesson prop), and the expert's finish costs at most 1–2 TNT per side building. |

## 2. The one-pass process for each level

1. **Brief (1 page):** inspiration (no real name or logo), silhouette, lesson, tier (Easy/Hard/Super), TNT, the layout sketch: axis, symmetry, the hero in the middle, side buildings as a symmetric pair on the same front line, a third on the axis (front or back), everything inside the yellow pad.
2. **Tile:** Figma tile of the hero and the scene from the 3/4 camera.
3. **Build** with the L32 kit (`M14.api`, `A1.h`, `mdeck` / `hrc` / `mglass`, `floorIn` interiors, sectors for round parts): RC tier, storey rule, the lesson props at two neighbouring piers on the face the camera opens on.
4. **Gates, all in one run** (before anyone plays): ≤ 3 TNT never drops the hero · the expert plan wins with the tier's spare (STANDARD-1204) · lesson-less fails · neighbour rule 15/15 splits · 0 bonds cracked at rest · everything inside the pad · physics within budget (hero ≤ 270 bodies, level ≤ 450) · tile-vs-game picture.
5. **Tune with surroundings only**, never the hero's look: side buildings (position, height), drums, TNT, opening yaw.
6. **Khai plays the trial artifact**, then it goes to the tester agent; only then to main.

## 3. Layout grammar (Khai 04/12: "massive, ordered, not random")

- One axis: the hero at the centre; side buildings as a symmetric pair on one front line; a third building on the axis.
- Three sizes: hero 100 %; the pair 50–60 % of its height; the third about 30 %.
- Massive means height, not width: widening the hero makes the camera pull back, so it looks smaller.
- The sand is clean: no scattered props; props that stay are lined up with the buildings.
