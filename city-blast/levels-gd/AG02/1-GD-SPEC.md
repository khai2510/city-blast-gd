# AG02 "Ring Arena" — spec (Level D, 14/12, Khai picked option B)

## Lesson
**Pair the arches.** An oval arena of three stacked arcade rings. A ring only drops when two arches side by side go (the existing `ring` rule, M14.api.ring: two neighbouring sectors of one ring gone = that ring crushes straight down in place). Scattered single hits crack piers but drop nothing. The ground ring stands on massive concrete piers (`hrc`) with the existing `layer7 {keys:["hrc"], n:2}`: a massive pier loses at most half its strength per BLAST. So the pair takes two blasts, and one big volley can never drop the ring.

## Rules (toolbox only)
- `ring` per arcade ring (M14.api.ring).
- `layer7` on the ground ring's massive piers (keys `hrc`, n 2), plus `hrc` crack stages (`rcDecor`).
- Gate towers: the L32 `tip` rule. Kiosk: none.
Brick + concrete look (sandstone, cream, terracotta), slot ≥ 21 per LICH-V2. No steel, no drums, no blue.

## Blocks (m)
| Part | Role | Size | Structure |
|---|---|---|---|
| A arena | the lesson | oval about 30 × 20, 3 rings (5.6 + 5.0 + 4.4 ≈ 15 m) + flags | per ring: 20 piers round an elongated octagon (`rc`, ground ring `hrc`), arch panels on the long sides (`cpan`), deck bands with seat rows (`mdC`); curved arches, keystones, chamfer arches, cornices, seats and flags are decor |
| L / R gate towers (x ±21, z −12) | easy, diagonal behind | 6.4 × 6.4, 3 storeys ≈ 12 m + terracotta pyramid roof | RC corner piers, open gateway storey, arched windows; tip rule |
| S ticket kiosk (0, −17) | easy finish, on the axis behind | 4.4 × 4.4, 1 storey + striped awning + cone roof | RC posts, cream panels |
Members: arena 106 (20 piers × 3 rings, panels, decks), towers 24 + 24, kiosk 10 = 164 (≤ 270 / 450).

## Moments
- **Recognition:** a scattered first volley only cracks piers (0 %). A pair hit twice and the ground ring folds straight down.
- **Wow:** the ground ring drops and the arena sinks a storey in one piece, then the towers tip.
- **Why one go can't win:** layer7 halves at most per blast, so no massive pier dies in one volley (one wave 15 %).

## Own test (tester route `P7.ringT`, AG02/ag02-tester.js)
- right = `pair`: two neighbouring piers of the lowest standing ring each blast, then the towers, then clean-up → must win.
- wrong = `spread`: up to 6 single hits on non-neighbouring sectors each blast → must lose.

Fail text (≤ 9 words): "Two arches side by side."
Figma: file ZrGEsdJfokXjKgZrZroJ6y, page "AG02 Oval Arena (14/12)": hero 3/4 view, side sheet (gate towers + kiosk), opening-camera layout (`fig-hero.jpg`, `fig-sides.jpg`, `fig-layout.jpg`).
