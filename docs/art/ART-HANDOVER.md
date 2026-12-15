# City Blast! art handover (15/12/2026)

From 15/12, Khai moved all art (2D, 3D, every visual) to Google Antigravity (Gemini). Claude agents now do code and tests only.
This file is the handover from the Claude Art workspace (branch `ws-art`). It is built from the ws-art history and the files in
`src/gemart/` and `docs/`. The repo is public: no competitor media, names or palettes, and no real-building names.

## 1. Style rules

### Current direction: D-blast-ART-TOY, "bright, playful toy / candy" (Khai 15/12)
Khai's feedback on 15/12 was that the newer art was "too dusty" and construction-like, and the game had lost its playful, colourful feel.
The full audit is `docs/art-consistency-audit-1215.md`.
- **Look:** a premium vinyl-toy or candy feel. Chunky rounded shapes with soft bevels. Surfaces are clean satin-gloss and look brand new.
- **v6 palette:** sunny yellow `#FFC93C`, candy red `#FF4D4D`, sky blue `#3FA9FF`, mint green `#4CD98A`, bubblegum pink `#FF8FC8`,
  tangerine `#FF9A2E`. Coins are bright polished yellow-gold with a raised star and a white highlight.
- **Lighting and shading:** bright even studio light, one soft highlight, one soft contact shadow, no dark areas.
- **Outline:** none. No outer navy outline (Khai 09/12: "T ko thích viền navy"). The silhouette ends on its own material edge.
  Buttons keep a light, gold or tan rim moulded into the body.
- **Never:** dirt, dust, rust, scratches, worn or old wood grain, sand, mud, weathering, chrome or mirror shine, black outlines,
  cel shading, flat 2D sticker look, text or letters inside the art.
- **Consistency rules (every new asset):**
  - Use the UI kit: panel, green or blue buttons, orange ribbon, round close, Bebas Neue and Barlow.
  - Icons and hero art are 3D toy renders in the v6 palette. Do not mix in flat vector or realistic art.
  - Booster colours are fixed everywhere: wreck orange, net green, sky purple.
  - Motion: pop-ups enter with a 0.34 s pop; the primary CTA pulses 1.4–1.6 s, 3 cycles, never on paid or disabled buttons;
    rewards bob or flip. All motion stops under `html.rm` and `prefers-reduced-motion`.

### History: what Khai rejected and why
| Date | Direction | Outcome |
|---|---|---|
| 22/11 | First Gemini test set (`assets/`, `?art=1`) | Test only, never default |
| 04/12 | p1 "bright playful toy" set (`assets-p1/`) | Base of the shipped UI kit |
| 07/12 | v4 matte "real material" picks | Only Khai's picked sprites kept |
| 08/12 | THEME.md: 2–3 colours, satin, chunky, "miniature model, not a toy" | Superseded on 15/12 by the toy direction for game-facing art |
| 09/12 | v5: navy outline stripped | "T ko thích viền navy": no outer outline, ever |
| 14/12 | RSMON / Shop Gemini art (`assets-m14/`) | "too dusty", construction-like, sacks, rusty container, realistic truck and builder |
| 15/12 | v6 playful set | Current. 13 of 18 items in; 5 still open (section 4) |

**Rule 0 (still valid):** an approved asset is never redrawn. Its states (pressed, off, Hard purple, Boss orange) are made from it in
code (`fix_r2.py`, `fix_r4.py`).
**Shop honesty (Lead / Monetization 15/12):**
- No fake discounts: no crossed-out prices and no "-65%".
- A value tag only shows a number the prices back: Starter "2× VALUE", bundles +13 / +29 / +57 %.
- Every text is at least 16 px.

## 2. Every asset in the game
All sprites are `.webp` with a transparent background. Gemini renders them on flat magenta `#FF00FF`; a script keys the magenta out and crops.
Sprites are stored at about 2× the size they show.
- The prompts are in the Gemini sheet `1LPu7kW3TzpdAdGxteKXN3GWb_Tp-j-VW_AIG4lnC-yM`, tab `TASKS`. Each row has the ID, use, aspect,
  the FULL PROMPT and the "Save as" name.
- The raw PNGs are named `<ID>_<set>.png`.

Other visuals that are not sprites:
- **Level materials:** three.js materials. Textures `tx-*` are wired in `gemart-engine.js` / `gemart-engine2.js` (gem-art) and
  `main/fx1203e.js` (FIX-1203e).
- **Home scene:** the game's own three.js scene. The `hm-*` layers exist but stay OFF (FX3E_HOME=off, Khai 08/12).
- **Fonts:** `src/gemart/fonts/` (Bebas Neue, Barlow 500 / 800, woff2), added by the art1204 step.
- **Vector icons:** inline SVG (lock in `uxdemo1215.js`, booster glyphs in `main/shop.js`).
- **CSS-only art:** rays, gradients, value stickers, timers and pills, in `ui1204.css`, `ux1208.js`, `mon1214.js` and `uxdemo1215.js`.

### src/gemart/assets-p1/ (76 files, all .webp)
Pipeline: Gemini p1 (prep_p1.py) + v4/v5 overrides (prep_v4/v5.py) + fix_p1/r2/r4.py states

| File | Where it shows | Size px | KB |
|---|---|---|---|
| bar-fill | progress meter (% bar) | 384x63 | 2 |
| bar-track | progress meter (% bar) | 384x70 | 2 |
| btn-blast | BLAST! button | 384x185 | 9 |
| btn-blue | blue secondary / rewarded button | 384x153 | 7 |
| btn-boss-l | Home PLAY on Boss levels (3-piece) | 81x162 | 3 |
| btn-boss-m | Home PLAY on Boss levels (3-piece) | 64x162 | 0 |
| btn-boss-r | Home PLAY on Boss levels (3-piece) | 81x162 | 4 |
| btn-cream | cream secondary button | 384x175 | 7 |
| btn-green-l | primary green button (PLAY, NEXT, buy) | 81x162 | 3 |
| btn-green-m | primary green button (PLAY, NEXT, buy) | 64x162 | 0 |
| btn-green-off | primary green button (PLAY, NEXT, buy) | 384x148 | 6 |
| btn-green-press | primary green button (PLAY, NEXT, buy) | 384x156 | 7 |
| btn-green-r | primary green button (PLAY, NEXT, buy) | 81x162 | 4 |
| btn-green | primary green button (PLAY, NEXT, buy) | 384x162 | 7 |
| btn-hard-l | Home PLAY on Hard levels (3-piece) | 81x162 | 4 |
| btn-hard-m | Home PLAY on Hard levels (3-piece) | 64x162 | 0 |
| btn-hard-r | Home PLAY on Hard levels (3-piece) | 81x162 | 4 |
| btn-round | round icon button plate (close, gear, back) | 160x160 | 6 |
| bubble | speech bubble | 320x250 | 8 |
| card-brick | material / NEW cards | 256x256 | 10 |
| card-concrete | material / NEW cards | 256x256 | 6 |
| card-keep | material / NEW cards | 256x256 | 9 |
| card-steel | material / NEW cards | 256x256 | 9 |
| hm-avatar | Home scene layer | 176x176 | 7 |
| hm-building | Home scene layer | 320x486 | 44 |
| hm-cloud | Home scene layer | 280x183 | 7 |
| hm-crane | Home scene layer | 400x584 | 48 |
| hm-fence | Home scene layer | 480x120 | 16 |
| hm-ground | Home scene layer | 720x1290 | 30 |
| hm-pile | Home scene layer | 200x188 | 13 |
| hm-shop | Home scene layer | 260x297 | 26 |
| hm-skyline | Home scene layer | 1032x256 | 3 |
| hm-taxi | Home scene layer | 220x180 | 14 |
| ic-back | icon | 128x128 | 2 |
| ic-ball | icon | 192x192 | 6 |
| ic-close | icon | 128x128 | 1 |
| ic-coin | icon | 128x128 | 5 |
| ic-gear | icon | 128x128 | 5 |
| ic-hand | icon | 192x192 | 7 |
| ic-lock | icon | 128x128 | 3 |
| ic-net | icon | 256x256 | 25 |
| ic-sky | icon | 192x192 | 8 |
| ic-star | icon | 128x128 | 4 |
| ic-tnt | icon | 192x192 | 8 |
| node-boss | Map node | 192x192 | 10 |
| node-cur | Map node | 160x160 | 5 |
| node-lock | Map node | 160x160 | 4 |
| node-open-hard | Map node | 160x160 | 6 |
| node-open | Map node | 160x160 | 5 |
| panel-boss | pop-up card frame (9-slice) | 384x534 | 15 |
| panel-hard | pop-up card frame (9-slice) | 384x534 | 12 |
| panel | pop-up card frame (9-slice) | 384x534 | 9 |
| pill-coin-l | HUD pill (coins / level) | 52x103 | 2 |
| pill-coin-m | HUD pill (coins / level) | 64x103 | 0 |
| pill-coin-r | HUD pill (coins / level) | 52x103 | 2 |
| pill-coin | HUD pill (coins / level) | 320x103 | 4 |
| pill-level | HUD pill (coins / level) | 320x118 | 5 |
| ribbon-hard | title ribbon | 384x122 | 11 |
| ribbon | title ribbon | 384x122 | 10 |
| tab-home | tab bar | 160x160 | 7 |
| tab-map | tab bar | 160x160 | 6 |
| tab-on | tab bar | 256x133 | 2 |
| tab-upg | tab bar | 160x160 | 5 |
| tabbar | tab bar | 768x193 | 7 |
| tag-hard | Hard tag on Home | 256x130 | 6 |
| tog-off | Settings toggle | 128x65 | 2 |
| tog-on | Settings toggle | 128x64 | 2 |
| tx-brick | level material texture (three.js) | 512x512 | 8 |
| tx-concrete | level material texture (three.js) | 512x512 | 1 |
| tx-dirt | level material texture (three.js) | 320x480 | 0 |
| tx-glass | level material texture (three.js) | 512x512 | 9 |
| tx-grass | level material texture (three.js) | 320x480 | 6 |
| tx-pier | level material texture (three.js) | 512x512 | 4 |
| tx-steel | level material texture (three.js) | 512x512 | 7 |
| tx-stone | level material texture (three.js) | 512x512 | 7 |
| tx-wood | level material texture (three.js) | 512x512 | 5 |

### src/gemart/assets-m14/ (27 files, all .webp)
Pipeline: Gemini M-/S- rows (keyed by prep_v4 keyer); v6 items by prep_v6.py

| File | Where it shows | Size px | KB |
|---|---|---|---|
| K-BTNGREEN | mon1214 skin kit | 354x162 | 25 |
| M-ADPLAY | RSMON pop-ups / lose card (mon1214 skin) | 72x71 | 2 |
| M-CARD | RSMON pop-ups / lose card (mon1214 skin) | 88x128 | 1 |
| M-CARDFRONT | RSMON pop-ups / lose card (mon1214 skin) | 91x128 | 0 |
| M-CHEST | RSMON pop-ups / lose card (mon1214 skin) | 256x234 | 22 |
| M-CLOCK | RSMON pop-ups / lose card (mon1214 skin) | 49x64 | 2 |
| M-COINPILE | RSMON pop-ups / lose card (mon1214 skin) | 440x263 | 40 |
| M-CRATE | RSMON pop-ups / lose card (mon1214 skin) | 236x256 | 23 |
| M-GIFT | RSMON pop-ups / lose card (mon1214 skin) | 125x128 | 5 |
| M-HEART | RSMON pop-ups / lose card (mon1214 skin) | 160x147 | 4 |
| M-HEARTPLUS | RSMON pop-ups / lose card (mon1214 skin) | 128x115 | 3 |
| M-HELMET-B | RSMON pop-ups / lose card (mon1214 skin) | 80x80 | 2 |
| M-HELMET-G | RSMON pop-ups / lose card (mon1214 skin) | 80x80 | 2 |
| M-HELMET-Y | RSMON pop-ups / lose card (mon1214 skin) | 80x80 | 2 |
| M-PIGBROKEN | RSMON pop-ups / lose card (mon1214 skin) | 220x199 | 12 |
| M-PIGGY | RSMON pop-ups / lose card (mon1214 skin) | 220x215 | 8 |
| M-RALLY | RSMON pop-ups / lose card (mon1214 skin) | 221x256 | 14 |
| M-RESCUE | RSMON pop-ups / lose card (mon1214 skin) | 248x256 | 19 |
| M-TNT5 | RSMON pop-ups / lose card (mon1214 skin) | 140x140 | 5 |
| S-BUNDLE-L | Shop (mon1214 skin) | 220x195 | 16 |
| S-COIN1 | Shop (mon1214 skin) | 300x257 | 25 |
| S-COIN2 | Shop (mon1214 skin) | 296x300 | 27 |
| S-COIN3 | Shop (mon1214 skin) | 285x300 | 26 |
| S-COIN4 | Shop (mon1214 skin) | 320x279 | 28 |
| S-COIN5 | Shop (mon1214 skin) | 340x286 | 34 |
| S-NOADS | Shop (mon1214 skin) | 212x256 | 17 |
| S-STARTER | Shop (mon1214 skin) | 440x401 | 41 |

### src/gemart/assets-1203e/ (55 files, all .webp)
Pipeline: Gemini 03/12 set (prep1203e.py), FIX-1203e step

| File | Where it shows | Size px | KB |
|---|---|---|---|
| bar-fill | progress meter (% bar) | 384x74 | 3 |
| bar-track | progress meter (% bar) | 384x78 | 3 |
| btn-blue | blue secondary / rewarded button | 384x186 | 8 |
| btn-cream | cream secondary button | 384x162 | 7 |
| btn-green-off | primary green button (PLAY, NEXT, buy) | 384x199 | 10 |
| btn-green-press | primary green button (PLAY, NEXT, buy) | 384x155 | 8 |
| btn-green | primary green button (PLAY, NEXT, buy) | 384x208 | 10 |
| btn-round | round icon button plate (close, gear, back) | 160x160 | 7 |
| bubble | speech bubble | 320x210 | 8 |
| hm-avatar | Home scene layer | 176x176 | 10 |
| hm-building | Home scene layer | 320x397 | 37 |
| hm-cloud | Home scene layer | 280x197 | 9 |
| hm-crane | Home scene layer | 400x534 | 50 |
| hm-fence | Home scene layer | 480x113 | 14 |
| hm-ground | Home scene layer | 720x1290 | 114 |
| hm-pile | Home scene layer | 200x184 | 10 |
| hm-shop | Home scene layer | 260x314 | 21 |
| hm-skyline | Home scene layer | 1032x256 | 4 |
| hm-taxi | Home scene layer | 220x190 | 11 |
| ic-back | icon | 128x128 | 4 |
| ic-ball | icon | 192x192 | 9 |
| ic-close | icon | 128x128 | 4 |
| ic-coin | icon | 128x128 | 5 |
| ic-gear | icon | 128x128 | 4 |
| ic-hand | icon | 192x192 | 5 |
| ic-lock | icon | 128x128 | 3 |
| ic-net | icon | 192x192 | 18 |
| ic-sky | icon | 192x192 | 11 |
| ic-star | icon | 128x128 | 4 |
| ic-tnt | icon | 192x192 | 9 |
| node-boss | Map node | 192x192 | 8 |
| node-cur | Map node | 160x160 | 7 |
| node-lock | Map node | 160x160 | 5 |
| node-open | Map node | 160x160 | 7 |
| panel | pop-up card frame (9-slice) | 384x504 | 15 |
| pill-coin | HUD pill (coins / level) | 320x125 | 6 |
| pill-level | HUD pill (coins / level) | 320x134 | 6 |
| ribbon | title ribbon | 384x175 | 15 |
| tab-home | tab bar | 160x160 | 9 |
| tab-map | tab bar | 160x160 | 6 |
| tab-on | tab bar | 256x139 | 3 |
| tab-upg | tab bar | 160x160 | 5 |
| tabbar | tab bar | 768x127 | 5 |
| tag-hard | Hard tag on Home | 256x108 | 4 |
| tog-off | Settings toggle | 128x79 | 2 |
| tog-on | Settings toggle | 128x77 | 3 |
| tx-brick | level material texture (three.js) | 512x512 | 11 |
| tx-concrete | level material texture (three.js) | 512x512 | 1 |
| tx-dirt | level material texture (three.js) | 320x480 | 1 |
| tx-glass | level material texture (three.js) | 512x512 | 11 |
| tx-grass | level material texture (three.js) | 320x480 | 17 |
| tx-pier | level material texture (three.js) | 512x512 | 5 |
| tx-steel | level material texture (three.js) | 512x512 | 8 |
| tx-stone | level material texture (three.js) | 512x512 | 6 |
| tx-wood | level material texture (three.js) | 512x512 | 5 |

### src/gemart/assets/ (25 files, all .webp)
Pipeline: Gemini 22/11 test set (prep.py), gem-art step ?art=1

| File | Where it shows | Size px | KB |
|---|---|---|---|
| bar-fill | progress meter (% bar) | 384x95 | 3 |
| bar-track | progress meter (% bar) | 512x229 | 11 |
| btn-blue | blue secondary / rewarded button | 512x234 | 12 |
| btn-cream | cream secondary button | 512x249 | 15 |
| btn-green-off | primary green button (PLAY, NEXT, buy) | 384x240 | 12 |
| btn-green-press | primary green button (PLAY, NEXT, buy) | 384x240 | 14 |
| btn-green | primary green button (PLAY, NEXT, buy) | 512x233 | 12 |
| btn-round | round icon button plate (close, gear, back) | 192x195 | 8 |
| ic-ball | icon | 256x256 | 16 |
| ic-coin | icon | 256x256 | 12 |
| ic-lock | icon | 256x256 | 10 |
| ic-net | icon | 256x256 | 25 |
| ic-sky | icon | 256x256 | 14 |
| ic-tnt | icon | 256x256 | 13 |
| panel | pop-up card frame (9-slice) | 512x676 | 18 |
| ribbon | title ribbon | 512x206 | 17 |
| sky | level backdrop band | 768x834 | 9 |
| tog-off | Settings toggle | 192x141 | 7 |
| tog-on | Settings toggle | 192x142 | 7 |
| tx-brick | level material texture (three.js) | 512x512 | 15 |
| tx-concrete | level material texture (three.js) | 512x512 | 3 |
| tx-glass | level material texture (three.js) | 512x512 | 10 |
| tx-pier | level material texture (three.js) | 512x512 | 3 |
| tx-steel | level material texture (three.js) | 512x512 | 13 |
| tx-stone | level material texture (three.js) | 512x512 | 6 |

The v6 items in `assets-m14/`, written by `prep_v6.py` (e78867e):
- M-CHEST, M-CRATE, M-RESCUE, M-RALLY, M-COINPILE
- S-COIN1–5, S-NOADS, S-STARTER

Everything else in that folder is still the 14/12 art. How the Shop uses the bundle art (no image repeats across the Shop and the lose card):
- Small Bundle = M-CHEST
- Builder Bundle = M-COINPILE
- Mega Bundle = S-BUNDLE-L
- Lose card = M-RESCUE (Rescue Kit) and M-CRATE (Builder Crate)

## 3. Pipelines and how to re-run them
All Python runs with `python3 -I` (needs Pillow and numpy). Run from the repo root.

| Tool | What it does | Command |
|---|---|---|
| `prep_v6.py` | Keys and crops the v6 PNGs, writes `assets-m14/<ID>.webp` at 2× display size. Reuses the prep_v4 keyer | `python3 -I src/gemart/prep_v6.py <dir with <ID>.png>` |
| `prep_p1.py` → `fix_p1.py` → `fix_r2.py` → `fix_r4.py` | Builds the `assets-p1/` UI kit, then the QA fixes, then the Hard / Boss PLAY pieces and the panel by difficulty | `python3 -I src/gemart/<script> [dir]` |
| `prep_v4.py`, `prep_v5.py` | Overwrite only the picked or re-themed sprites in `assets-p1/` (v5 strips the navy ring) | same |
| `prep.py`, `prep1203e.py` | Old test sets (`assets/`, `assets-1203e/`) | same |
| `desparkle_sprite.py` | Removes the Gemini 4-point sparkle mark from a sprite | `python3 gemart/desparkle_sprite.py <file.webp> x0 y0 x1 y1` |
| `m14-assemble.py` | Test build: adds the RSMON / Shop skin (`mon1214.js` + `assets-m14`), test flags and the UX demo to a built page | `python3 -I src/gemart/m14-assemble.py <built.html> <out.html> [--site <dir>] [--uxdemo]` |
| `?uxdemo=1` | UX demo of 5 gaps (win card, ×3 Hard badge, side-icon timers, 5 tabs, booster launcher skins). Proposals only | Open the test build with `?uxdemo=1`; `--uxdemo` makes it the default, `?uxdemo=0` shows the before view |
| `qa/h2h.js` | 18 size and position checks of the test build against numeric targets for the genre leader. Only pt numbers are stored, no media | `QA_ROOT=<dir> QA_BUILD=<name> node src/gemart/qa/h2h.js` |
| `qa/uilint.js` | UI-STANDARDS lint: tap targets, ≥16 px text, cut text, ribbon centring, contrast, same-role sizes. `QA_MON=1` adds the RSMON / Shop states | `QA_ROOT=<dir> QA_BUILD=<name> [QA_MON=1] node src/gemart/qa/uilint.js i15,se [states]` |
| `qa/setup.sh`, `cap.js`, `ext*.js`, `snapdiff.py` | Builds into `$QA_ROOT/site`, serves on :8098, screenshots every screen, diffs two sets | see `src/gemart/qa/README.md` |
| Consistency audit | Screen-by-screen check against the direction above | `docs/art-consistency-audit-1215.md`; repeat it after any art swap |
| `ws-preview.js` | Wraps a main + ws-art build for the preview link | `node src/gemart/ws-preview.js <build.html> <out.html>` |

How to build the test page (main + ws-art + ws-mon):
1. In a scratch worktree on `ws-art`, merge `origin/main` and then `origin/ws-mon`. If `src/tools/build-main.js` conflicts in STEPS, keep both entries.
2. Run `QA_ROOT=<dir> bash src/gemart/qa/setup.sh base`.
3. Run `python3 -I src/gemart/m14-assemble.py <dir>/base.html <out>.html --site <dir>/site`.

## 4. Open items
**Five v6 images are missing.** The first v6 textures came back with coins or a playground in them, so they were re-briefed as `_v6b` rows.
S-BUNDLE-L_v6 was briefed again in the last row of the sheet. Prompts, verbatim from the TASKS sheet:
- **T-LOT_v6b** (in-level building pad, 1:1): "Seamless tileable top-down game texture ONLY: clean light paving tiles in warm cream and pale butter-yellow with soft mint-green grout lines, slightly rounded tile edges, bright even lighting, gentle tone variation between tiles. TEXTURE ONLY: absolutely NO coins, NO objects, NO props, NO gems, NO sweets, NO stains, NO dirt, NO sand, NO shadows from objects. Fill the whole canvas edge to edge, no border, no text, no watermark."
- **T-GRASS_v6b** (in-level ground, 1:1): "Seamless tileable top-down game texture ONLY: bright cheerful short lawn, fresh saturated green (#5CD65C to #3DBB4A), soft stylised grass tufts with lighter tips, a very few tiny white and yellow flower dots spread evenly, bright even lighting, no large features so it tiles without visible repeats. TEXTURE ONLY: absolutely NO coins, NO objects, NO props, NO dirt patches, NO paths. Fill the whole canvas edge to edge, no border, no text, no watermark."
- **T-BRICK_v6b** (brick buildings, 1:1): "Seamless tileable front-on game texture ONLY: clean toy-like running-bond bricks in bright warm red-orange (#F2643A) with gentle tone variation (some slightly more orange, some slightly more red), slightly rounded soft edges, clean light cream mortar lines, bright even lighting. TEXTURE ONLY: absolutely NO coins, NO emblems, NO studs, NO objects, NO cracks, NO soot, NO stains. Fill the whole canvas edge to edge, no border, no text, no watermark."
- **T-SKY_v6b** (level and Home sky, 16:9): "A plain bright cartoon sky backdrop ONLY: smooth vertical gradient from clear sky blue (#4DB8FF) at the top to very light aqua (#C9F3FF) at the bottom, with three or four soft puffy rounded white clouds in the upper half. BACKDROP ONLY: absolutely NO ground, NO platforms, NO buildings, NO toys, NO coins, NO stars, NO objects of any kind. Fill the whole canvas edge to edge, no border, no text, no watermark."
- **S-BUNDLE-L_v6** (Shop Mega Bundle, 1:1): the v6 style block ("Bright playful toy-like 3D game render ... NO dirt, dust, rust, scratches or weathering."), then "A rounded toy shipping container in bubblegum pink (#FF8FC8) with white trim and rounded corners, both doors open, overflowing with cartoon red TNT sticks tied with yellow bands, glossy navy wrecking balls with gold chains, rolled bright green nets and shiny gold star coins. No outline. Centered single object on a plain solid #FF00FF magenta background, keep the bottom-right 15% of the canvas empty background, no text, no letters, no logo, no watermark."

Wiring each one in:
- **The 4 textures:** they are full-bleed images, so do not run them through the magenta keyer. Each needs a swap in code:
  - T-LOT: the pad texture in `patch.js` / `fx1203e`.
  - T-GRASS: the ground.
  - T-BRICK: `tx-brick`.
  - T-SKY: the backdrop band `sky`.
  - Until they land, the test skin applies a colour grade (saturation +30 %).
- **S-BUNDLE-L:** goes into `assets-m14/` through `prep_v6.py`.

**Two pending win / lose items** (from the audit):
1. **Win screen card:** a celebration with a ×3 reward and an unlock-progress bar. Needs Khai (new feature, D-blast-NONEW). A demo is in `?uxdemo=1`.
2. **Lose card layout:** a compact single deal strip. Needs Monetization. Since ws-mon a27fbd2 the packs lead when the player is short of coins.

**Other unfinished work:**
- **The 5 uxdemo items** (`docs/competitor-ux-gap-1214.md`, `docs/art-uxdemo-1215.webp`) wait for Khai's decision:
  - win card
  - Hard ×3 badge (true: Hard pays 30, normal pays 10)
  - side-icon timers
  - 5-tab bar with locked Team / Events
  - booster launcher skins
- **Approved art that is not toy-style yet:** the 14/12 art still in `assets-m14/` (M-HEART, M-PIGGY, M-GIFT, M-CARD*, M-TNT5,
  M-CLOCK, M-ADPLAY, M-HELMET-*, M-PIGBROKEN). Check it against the toy direction before reuse.
- **Old flags:** node-boss (photoreal tower, crown question for Khai) and hm-avatar (H09) were flagged in THEME.md and never closed.
- **Test only:** `mon1214.js` is not a build-main step yet. When the RSMON skin is approved, it needs its own step after `rsmon`.
- **QA gap:** uilint has no `?uxdemo=1` states; it cannot pass the flag.

## 5. Files Antigravity must not break
- **CSS kit and skins:**
  - `src/gemart/ui1204.css` (UI kit)
  - `gemart.css` + `gemart.js` (9-slice pill caps keep `--gh`)
  - `ux1208.js`, `mon1214.js`, `uxdemo1215.js`
  - the `assets-p1/` sprite names: CSS and build steps reference them by name, so a swap must keep the name, the 9-slice margins
    (panel 77 px, green 81 px, blue 76 px) and the aspect.
- **Build steps in `src/tools/build-main.js`:**
  - `gem-art`: assets.json drives the file list
  - `fx1203e`: assets-p1/assets.json drives the file list, plus prep / fix scripts
  - `art1204`: fonts
  - `ui1204`: ui1204.css, ux1208.js and the listed p1 sprites
  - `rsmon`: on ws-mon
  - Renaming or removing a listed file breaks the build. Update `assets.json` when adding a sprite.
- **Check scripts:**
  - `src/main/check-fix1203e.js`: 46 checks, expects the Hard frame, etc. Run with `BLAST_LIBS=$QA_ROOT/libs`.
  - `src/main/check-rsmon.js`: on ws-mon.
  - `src/gemart/qa/uilint.js`: 0 issues is the bar on i15 and SE.
  - `src/gemart/qa/h2h.js`.
  - `snapdiff.py`: a fix must change only its own boxes.
- **Rules:**
  - Approved art is never redrawn. States are made in code.
  - No game element is added without Khai (D-blast-NONEW).
  - No competitor media or names in the repo.
  - Never edit level data, camera, ground physics or gameplay from art work.
