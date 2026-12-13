# AG01 "Bell Props" — spec (Level D, 13/12)

Picked by Level (Khai wants to play fast); options in `0-OPTIONS.md` (Khai can switch to B or C).

## Lesson
**Knock the props out first.** A tall stone bell tower is held up by 4 flying buttresses. While any prop stands, TNT on the tower does nothing (chips and dust). Take two neighbouring props down, and the other two give way with them. Then two neighbouring ground piers make the tower fall that way.

## Rule (existing toolbox, no new mechanic)
- `load7` (from H6) on a new relation. Every tower member is tier 1. The buttresses are tier 2 of the same group, so the tower shrugs off TNT (armor 0.97) while any buttress pier stands. This is read when BLAST is pressed, so one volley can never do both steps.
- The 4 buttress piers form one ring: two neighbours gone = all 4 give way (the load7 ring crush).
- The tower's ground storey uses the L32 `tip` rule: two neighbouring piers gone = the tower falls toward them. Its ring crush is switched off (`done = 1`), so it topples instead of sinking.
- Side chapels use the `tip` rule. The lodge has no rule (the easy finish).

## Blocks (m)
| Part | Role | Size | Structure |
|---|---|---|---|
| A bell tower | the lesson | 10.8 × 10.8, 6 storeys × 5.6 + belfry 5.2 + spire roof ≈ 41 m (+ spire decor ≈ 53 m) | RC piers 3 × 3, stone panels (`cpan`), `mdC` decks; open belfry with a bronze bell and a clock face (decor); spire = roof member (`wwall`) + slate cone decor |
| 4 flying buttresses | the props (step 1) | pier 1.8 × 8 m + cap 1.4 × 3.1 m, flyer slab to the tower corner at 11 m | `rc`; tier 2 of load7; one ring |
| L chapel (x −19, z 3) | shield / easy | 6.4 × 10.8, 3 storeys ≈ 14.5 m + roof + bell-cote | RC posts 2 × 3, stone panels, windows; tip rule |
| R chapel (x 3, z −19) | mirror of L across the camera axis | 10.8 × 6.4 | same |
| S lodge (x −13, z −13, on the axis behind) | easy finish; the tower can land on it | 8 × 6, 2 storeys + red tile roof | RC, cream panels |

Members: tower 120, chapels 40 + 40, lodge 27 = 227 (≤ 270 / 450).

## Moments
- **Recognition:** the first volley on the tower's feet just puffs (load7 armor). The props are visibly still standing, holding the tower.
- **Wow chain (≥ 2):** two props go → the other two crumble with them → the next blast tips the 41 m tower, which lands across the lodge or a chapel.
- **Why one go can't win:** props and tower piers in one volley = the tower is still "propped" at BLAST, so its piers shrug the TNT off (bot `all`: 68 %).

## Own test (pyrTest route, tester.js `P7.pyrT`)
- right = `top`: 2 TNT on two neighbouring props, then 2 on two neighbouring tower piers, then the chapels, then clean-up → must win.
- wrong = `foot`: tower ground piers first, bottom-up → must lose.

Fail text (≤ 9 words): "Knock the props out first."
