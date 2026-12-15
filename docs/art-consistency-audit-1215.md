# Art consistency audit — 15/12 (Art scope)

Khai 15/12: the new assets feel dusty and construction-like, so the game loses its playful, colourful feel. Elements inside a level also miss the competitor bar on position, design and animation. Every screen should be checked and made consistent.

Competitor screens were viewed privately for this audit. No competitor media, name or palette is used here.

## Direction (replaces the "real materials" note for game-facing art)
- **Look:** a toy or candy feel. Shapes are chunky and rounded; surfaces are clean satin-gloss and look brand new.
- **Palette:** sunny yellow #FFC93C, candy red #FF4D4D, sky blue #3FA9FF, mint green #4CD98A, bubblegum pink #FF8FC8, tangerine #FF9A2E. Coins are bright polished gold.
- **Never:** dirt, dust, rust, scratches, worn wood grain, sand, mud or weathering.
- **Kept unchanged:** the approved UI kit (panel, buttons, ribbon, fonts, no navy outline).

## Screen by screen

| Screen | Element | Gap vs bar | Status |
|---|---|---|---|
| Level | Ground lot (sand) | Large dusty brown area | Gemini T-LOT_v6 (clean cream pavers); needs a pad-texture swap in patch.js |
| Level | Grass, sky | A little flat | T-GRASS_v6 and T-SKY_v6 ordered; colour grade (saturation +30%) in the test skin now |
| Level | Brick buildings | Dark and realistic | T-BRICK_v6 ordered (bright red-orange toy brick) |
| Level | Booster buttons | Plain white discs | Done in the test skin: glossy round plates in their own colour (wreck orange, net green, sky purple) with a white rim and a press squash |
| Level | BLAST button | Brown and dull | Done in the test skin: bright red when it can be pressed, with an idle pulse |
| Level | TNT counter | No feedback | Done in the test skin: the counter bumps when the count changes |
| Pop-ups | All RSMON pop-ups, lose card | Static | Done: pop-in, pulse on the main button, bobbing hero art |
| Daily Gift | Panel with small cards | Not festive | Done: full screen with rays, big gold title, glowing cards, flip on reveal |
| More Lives | No timer | — | Done: heart with + and a "Next heart" timer pill |
| Shop | Coin tiers and bundles | Dusty props (sack, rusty container, realistic truck and builder) | v6 versions ordered: S-COIN1–5, S-BUNDLE-L, S-NOADS, S-STARTER |
| Lose card, bundles | Packs | Old wood crate, worn toolbox | M-CRATE_v6 and M-RESCUE_v6 ordered |
| Crew Rally | Flag on sand, wooden chests | Dusty | M-RALLY_v6 and M-CHEST_v6 ordered |
| Win screen | Card | Competitor has a celebration plus x3 and unlock-progress | Needs Khai (new feature, D-blast-NONEW) |
| Lose card | Layout | Competitor uses a compact single deal strip | Needs Monetization |

## Rules for consistency (apply to every new asset)
1. Use the THEME.md kit: panel, green or blue buttons, orange ribbon, round close button, Bebas Neue + Barlow, no outer navy outline.
2. All icons and hero art are 3D toy renders in the v6 palette. Do not mix in flat vector or realistic-weathered art.
3. Motion:
   - Pop-ups enter with a 0.34 s pop.
   - The primary CTA pulses (1.4–1.6 s).
   - Rewards bob or flip.
   - Everything stops under reduced motion.
4. Booster colours are fixed everywhere (picker, HUD, shop tiles): wreck orange, net green, sky purple.
