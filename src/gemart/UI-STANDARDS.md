# City Blast! UI standards (Art WS)

Written 07/12 after 5 + 3 QA rounds where most "new" bugs were made by the previous fix (Khai: the designer fixes by feel instead of a
standard, so it takes many rounds). **Read this before any UI change. A change is done only when `uilint.js` is clean, the screenshot diff
shows no change outside the target, and every place the element appears has been checked (§8).**

Scope: the UI layer on top of the game (HUD, buttons, panels, ribbons, icons, cards, popups, tab bar, Map, Upgrades). Never level data,
camera, ground, physics or rules. The style is the chosen P1 "toy-box" art + Bebas Neue (headlines) / Barlow (body).

---

## 1. Canvas and safe areas
- Design reference: iPhone 15, **393 x 852** CSS px, safe area top 59 / bottom 34. Always check iPhone SE **375 x 667** (top 20, bottom 0):
  every layout must work on both. `@media (max-height:700px)` is the SE branch.
- Nothing tappable or readable inside the top safe area or the bottom home-indicator band, except a background that bleeds through it.
  A background behind the status bar must continue the screen's art (gradient into it), never a flat band with a hard edge.
- Side gutter >= 12 px for text and buttons.

## 2. Spacing (4 px grid)
- Use multiples of 4: 4 / 8 / 12 / 16 / 24 / 32.
- Inside a card: 16 px side padding, 12 px between rows (a list of setting rows / toggles: 4-8 px, it is one list; SE Pause has no room for more), 16-24 px above the primary button, >= 12 px under it to the card edge.
- Between two buttons side by side: >= 12 px. Between stacked buttons: >= 12 px. **Never** let one button's rim touch another.
- A card never covers the HUD the player needs next (BLAST, booster chips, coin pill): shrink rows on SE instead (scale() is forbidden on
  9-slice art: it makes seams, see §6).

## 3. Type
| Role | Font | Size (i15 / SE) | Colour / outline |
|---|---|---|---|
| Screen / popup title on a ribbon | Bebas Neue (ULClean) | 30-33 px / 26-29 px | white, navy outline `#0E2466` 3-4 px, soft drop shadow |
| Primary button label | Bebas Neue | 28-34 px | white, dark-green outline `#14460F` 2-2.5 px |
| Secondary button label | Bebas Neue | 20-24 px | white, navy outline |
| Body / description | Barlow 800 (Nunito 651-900) | 18-20 px | ink `#3A2E54` on cream, no outline |
| Small label / tag | Barlow 800 | >= 12 px (badges >= 10 px) | ink or white on a solid pill |
| Numbers (coins, price, TNT) | Bebas Neue | follow the slot | same family everywhere (coin pill, price, shop) |
- Body text is never lighter than `#3A2E54` on cream (contrast >= 4.5:1); white text only on a solid colour, never on cream or sky.
- Text over animated rays / glow gets its own halo or sits above them (z-index); text may not change colour word by word.
- One headline style per role: CAPS, letter-spacing .02em, the outline weights above. Don't invent a new outline for one screen.

## 4. Colour tokens
- Ink `#0E2466` (outlines, dark text on light), cream `#FEF5E1` (card body), gold `#FFCB2E`, orange `#FD702A`, green outline `#14460F`.
- **Hard = one purple**: `--ul-purple #7A2BC4` / outline `--ul-purple-ol #2A0B4D`, ribbon `ribbon-hard.webp`, node `node-open-hard.webp`.
  Every Hard surface (TNT tile, level pill, picker ribbon + PLAY, Pause ribbon, result ribbon, Map node) uses it.
- **Badge orange (white text)** `#D9480F` (>= 3:1 with cream / white); the lighter `#FD702A` / `#FF6A1A` only for art, never behind text.
- **Boss = one orange**: `#FFB640 -> #FB8C18`, outline `#7A3200`.
- Do not tint art with `filter: hue-rotate()` on an element that has children: it recolours everything inside (rubble, flags, digits).
  Make a recoloured asset instead (see `gemart/fix_p1.py`), or tint only a pseudo-element that holds the art.

## 5. Components (anatomy and rules)
**Ribbon title** (`.bhead`, `.chead`, `#rTitle`, `#bpLv`): the ribbon art is the element's border-image. The **letters must be centred on
the ribbon's front band** (uilint L4, ±4 px measured on the screenshot), not on the element box. Move the text with padding-top / bottom
pairs on the title, measured with uilint; never by eye on a scaled-down picture. Check i15 and SE separately (the SE branch has its own
heights). Ribbon tails stay inside the card frame.

**Buttons**: one family, three sizes only — primary (full card width, 60-66 px tall), secondary (48-58 px), round icon (48-54 px).
Tap target >= 44 x 44 (uilint L1). States: normal / pressed (translateY 2-4 px) / disabled (grayscale + label still readable) /
selected. A price button always shows the coin icon (>= 24 px) next to the number.

**Close / back**: round 48-54 px, on the card's top-right corner (popups) or the screen's top-left (full screens). It never sits on a
ribbon or a title. Same art and size on every popup (uilint L6).

**Cards / popups**: panel art 9-slice, cream body, ribbon title on top, content, primary button last. One primary action per card.

**Pills (coin, level)**: 3-piece art (cap / middle / cap) — never a stretched border-image (seams). Number in Bebas.

**Booster icon**: the P1 art (`ic-ball`, `ic-net`, `ic-sky`) everywhere the booster appears: HUD chip, picker tile, buy sheet, NEW /
Unlocked card. Same visual size in every slot (art fills ~75 % of its disc).

**Tags on the 3D scene** (shield %, damage): only shown when what they label is visible; never float alone.

## 6. Art assets and slicing
- P1 assets live in `gemart/assets-p1`; any derived asset (recolour, cut pieces, cleaned) is made by `gemart/fix_p1.py` so it can be
  rebuilt, and is listed in the build step's `src`.
- 9-slice / 3-slice: no `transform: scale()` on the element (seams); slice values from the asset's own measurements.
- Gemini art: always check the bottom-right corner for the sparkle mark (`desparkle_sprite.py`); magenta key leftovers.
- Card art must match the in-game object (colour, shape): compare with a level screenshot before shipping.

## 7. Decisions you may not change in a fix
- Khai's locked decisions (e.g. sflay 22/11: Pause = gear icon; % meter only after BLAST).
- New elements (D-blast-NONEW): anything the player did not have before needs Khai's approval (mockup first).
- Big layout changes waiting for Khai: tab bar on Upgrades, PLAY / × / ←, button size family, Win card.
- Logic / gameplay: report to Lead (Feel / Level).

## 8. How to make a UI fix (the process)
1. Find **every place** the element appears (search the CSS selector and the class in `rel.html`; list the screens). Fix them together.
2. Write the change in the art layer (`gemart/ui1204.css`, `main/ui1204-patch.js`, `main/fx1203e-patch.js`, `main/art1204-patch.js`).
3. Build `rel2`, run `QA_BUILD=rel2 node src/gemart/qa/uilint.js i15,se` → 0 issues on the touched states (or each one explained).
4. Screenshot diff (`snapdiff.py base after`) → only the intended boxes changed.
5. `check-fix1203e.js` green. Then commit (new commit, never amend / force-push) and only then send to the tester.

## 9. Automatic checks (`src/gemart/qa/uilint.js`)
| Rule | What | Pass |
|---|---|---|
| L1 | tap target of every visible enabled button | >= 44 x 44 px |
| L2 | text size | >= 12 px (badges >= 10 px) |
| L3 | text cut by its own clipping box / off-screen | none |
| L4 | ribbon title letters vs ribbon band centre (screenshot) | ±4 px |
| L5 | text vs background contrast (screenshot, 10th/90th luminance) | >= 3:1 |
| L6 | same role, same size in one state (close, primary) | <= 6 px apart |
| L7 | action buttons stacked in one card (horizontal overlap > 20 px; not list rows / text links) | >= 12 px apart |
Elements covered by a card / dim layer are skipped (what the player can't see now isn't judged now).
L1 counts a transparent hit area (`::before` / `::after`, absolute, negative insets) as part of the target: use one when the art sits in a
scaled plate (Home plate, City Map: x0.42 on SE) instead of enlarging the art. L5 judges an element's own text (a settings row is
judged on its label, not its switch); text inside a scroller's fade-out mask (last 40 px) is skipped, it is meant to fade.
Known gaps (check by eye, 08/12 tester): side gutter of fixed pills, one title style
across every ribbon, same-role art box sizes on one sheet (booster icons), body text colour on cream, one outline weight per button
role, one badge colour, Hard / Boss colour on EVERY surface incl. Home PLAY + level sign (a 3-piece art skin drops the game's colour
classes: give each variant its own recoloured pieces). An inline-block art box with a bigger hidden child still moves the line:
`vertical-align:top` on inline art boxes.
L5 is a sampling estimate: an item at 2.5-3.0:1 is a "look at it", not an automatic fix.
