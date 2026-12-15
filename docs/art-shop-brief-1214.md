# Shop redo brief (Art, 14/12/2026)

Khai 14/12: "tab monetization gói bán ko attractive, t muốn giống với bên đối thủ, brief làm lại".
Current design: Figma ZrGEsdJfokXjKgZrZroJ6y node 137:650 (15/11). SKUs and prices are unchanged
(design/shop/SPEC.md). This brief changes how the packs are presented, not what they contain.
We copy the selling patterns only: no competitor art, names, mascot, crowns or red-gold palette.

## Why the current shop does not sell
1. Each pack is a text row (amount + price). Nothing makes a player want it.
2. All five coin tiers use the same coin heap, so $49.99 looks like $1.99.
3. There is no saving shown: no "% off", no crossed-out price, no "x more" tag.
4. The Starter Pack has no story or picture, only a purple box with a timer.
5. The fonts (Lilita / Nunito) and colours are older than the current game kit (Bebas Neue + Barlow, game panel, green 3-slice button).

## Selling patterns to use (from the 14/12 competitor teardown)
- **Hero offer card at the top.** A full illustration: the builder character with the goods, on light rays. It also has:
  - an item strip "coins + ball + net", joined by + signs;
  - a big "-65 %" sticker;
  - the old price crossed out above the new price;
  - a timer chip.
- **Each price tier has its own, bigger art**, so the player sees the jump in value at a glance.
- **Value stickers on the tiles:** "+27 %", "POPULAR", "BEST VALUE". The best-value tile also gets a gold frame and soft rays behind its art.
- **Bundles shown as a physical box** (toolbox → crate → container), with the items spilling out.
- **One big green price button per pack.** Price only, no extra words.

## New layout (393 × 852, scroll)
| Order | Block | Size | Content |
|---|---|---|---|
| 1 | Hero offer (Starter, from L10, once) | 361 × 230 | S-STARTER art left, ribbon "STARTER PACK", item strip 1,200 coins + Ball ×2 + Net ×2 + TNT ×2, sticker "-65 %", ~~$8.99~~ **$2.99**, timer 47:59:12 |
| 2 | No Ads strip | 361 × 110 | S-NOADS art, "No ads between levels", $6.99 |
| 3 | Coin packs, 2-column grid | 175 × 200 each | S-COIN1..S-COIN5 (art grows), amount Bebas 32, "+13 / +27 / +42 / +60 %" corner tag, POPULAR on $9.99, BEST VALUE on $49.99 (gold frame + rays) |
| 4 | Bundles | 361 × 190 each | S-BUNDLE-S / M / L art, items strip, "x2 VALUE" sticker, POPULAR on Builder |
| 5 | Restore Purchases + footnote | | unchanged |

Kit: game panel 9-slice for cards, game green button for prices, ribbon.webp for section titles,
gold #F6C33A / orange #F2802E stickers, navy #1F3A8A text plates. No outer navy outline on art (THEME rule 1).

## New art (Gemini sheet rows S-*, 14/12)
| ID | Art |
|---|---|
| S-COIN1 | a small handful of gold coins ($1.99) |
| S-COIN2 | a canvas pouch of coins ($4.99) |
| S-COIN3 | a builder's bucket full of coins ($9.99) |
| S-COIN4 | a wheelbarrow heaped with coins ($19.99) |
| S-COIN5 | a small dump truck tipping a mountain of coins ($49.99) |
| S-BUNDLE-S | Rescue toolbox (already made: M-RESCUE) |
| S-BUNDLE-M | Builder crate (already made: M-CRATE) |
| S-BUNDLE-L | an open shipping container overflowing with TNT, balls, nets, coins |
| S-STARTER | the City Blast builder (yellow hard hat, orange vest) sitting on a coin pile with a small crate of boosters |
| S-NOADS | a construction barrier with a "stop" hand sign, no letters |
| S-RAYS | a soft cream sunburst disc to put behind best-value art |

Next step: when the art is in, Art rebuilds the shop in Figma file RY2TMmfTP0MzVPE7A6OLbo next to the RSMON frames.
Monetization then applies it in main/shop.js.
