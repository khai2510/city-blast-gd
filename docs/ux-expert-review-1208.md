# City Blast! UX/UI expert review (08/12)

Builds: `prev.html` (Art skin) for Home, Map, Upgrades, Settings, levels and HUD. **`prev.html` on :8098 is stale.** It was built at 04:41, has no `ux8Stamp` / `ux8Peek` and no popup scrim, so it does not show today's UX. I used `rel2.html` (10:06, has ux1208 and the scrim) for the win, lose, NEW, picker and pause checks, and noted where. Devices i15 393x852 and SE 375x667.
Scripts: `/tmp/cbqa/expert/walk.js` (`walk2.js` writes to `r2/`), `win.js`, `coins.js`, `upg.js`. Shots: `/tmp/cbqa/expert/*.png`, `/tmp/cbqa/expert/r2/*.png`, contact strips `strip-*.png`.

## 1. Top 10 (ranked by impact / effort)

**1. The win moment is effectively not seen, and its coin number is wrong.** Feel (flow), with Art (number source)
- Seen: rel2 i15 `ev-stamp-T0.png` → `ev-stamp-T150.png`, `r2/strip-win.png`, SE `r2/se-n-win100.png`. The game switches to Home about 150 ms after `result` is set. `#ux8Stamp` is gone from the DOM by T+150 ms (coins.js), or Home already covers it by T+400 ms (walk). On SE, the frame 100 ms after the stamp already shows Home. The stamp reads **+115**, but `result` = coins 10 + bonus 10 + debris 0, and the save goes 50 → **60**. I saw this in 3 captures, including the existing `/tmp/cbqa/pick/ux-win.png`.
- Why: in top casual games, the reward beat is the payoff of the whole loop. It needs about 1.5–2 s of screen time, and the number shown must equal what lands in the wallet (trust).
- Change: hold the Home transition until the stamp has finished, at 1.8 s plus a 0.25 s fade. Alternatively, mount the stamp above Home and leave it there for the same time. Take the stamp number from the same value Home counts up (the wallet change), not from summing `result` fields. Repro: `QA_BUILD=rel2 node /tmp/cbqa/expert/coins.js`.

**2. BLAST → result takes 8–25 s of watching rubble settle.** Feel
- Seen: (forced win, one block left) BLAST → stamp 10.1 s on i15 and 8.1 s on SE. A natural L2 run sat in `settle` for 15.6 s (result at 25 s). Lose card at 9.4–16 s. Frames `i15-n-blast*.png` show the site is already flat with the meter at 100 % from about 1 s.
- Why: casual loops resolve 1–2 s after the last big motion. A 10 s dead wait after the climax is the biggest pacing loss in the game.
- Change: resolve as soon as the % is at least 85 % and nothing has moved more than a small threshold for 0.8 s. Hard cap of 4 s after the last collapse. On a loss, resolve when the % has been stable for 1.5 s. Optional: after 2.5 s, a tap anywhere fast-forwards the physics at 3x.

**3. "Hold to see" still shows the navy scrim (bug from today's popup-contrast change).** Art (UI only), 1 line
- Seen: rel2 i15 `ev-lose-hold-scrim.png`. While the pill is held, the card hides but the scene stays about 75 % dark.
- Cause: `html.fx3e.gem body #result.dim{background:radial-gradient(...)!important}` (1 id + 3 classes) beats `html.ux8peek body #result.dim{background:transparent!important}` (1 id + 2 classes).
- Change: `html.fx3e.gem.ux8peek body #result.dim{background:transparent!important;transition:background .15s}`. Also hide `#top .coinPill` while held so the view is clean.

**4. Placing TNT gives almost no feedback.** Art (counter), with Feel and owner for in-world changes
- Seen: i15 and SE level 3, `ev-tnt-placed-crop.png`. The placed TNT is about 10x14 CSS px and partly hidden behind a roof. The only other signal is the counter changing 11 → 10.
- Why: every tap in top puzzle games gets a 100–200 ms answer at the spot the finger touched, plus a pulse on the counter it changed.
- Change (Art): on each placement, the TNT tile in `#top` (the `×N` button) scales 1 → 1.18 → 1 over 160 ms (ease-out-back), and the digit rolls down. BLAST does one 300 ms shine sweep the first time it becomes active.
- Change (Feel, owner OK = new element): a 48 px gold `#FFCB2E` ring pulse at the tap point over 250 ms. Draw the placed TNT at 1.4x, or with an outline that shows through when it is occluded.

**5. The lose card covers what the player wants to see, and has no level context.** Art (UI only)
- Seen: i15 `r2/i15-lose.png`, SE `r2/se-lose.png`. The card sits at y 300–610 (i15), exactly over the standing building, so the player can only "see how close" by holding the pill. The card does not say which level it is.
- Change: anchor the card's top at about 46 % of the viewport on i15. That leaves the upper building visible and keeps the pill 16 px below the card. SE stays as is. Add a subtitle "LEVEL 45" under the ribbon (Bebas 20 px, ink `#3A2E54`). Hard and Boss levels get their own colour on that subtitle.

**6. The picker card (Hard / Boss) does not say what you are picking.** Art (UI only)
- Seen: rel2 i15 `r2/i15-hard-picker.png`, SE `r2/se-boss-picker.png`. There are three discs with green "+" badges, but no names, no owned count and no price. "PICK YOUR BOOSTERS" is shown even when every tile is really a purchase.
- Change: under each disc, add the name in Barlow 800 13 px, ink. When the player owns some, show a "×N" badge (white on `#D9480F`, 10–12 px). When they own none, show a price pill with a 24 px coin. A selected tile gets a 3 px gold ring and a green check. Under the ribbon, add one chip "10 TNT" (Hard purple / Boss orange) so the stakes read before PLAY. This is a TNT count, not the % meter, so it fits §7.

**7. Three different navigation patterns between the meta screens.** Owner decision (tab bar on Upgrades), with Art (icon)
- Seen: SE `r2/se-strip-meta.png`.
  - Home has a tab bar: HOME / UPGRADES.
  - On the Map, the same left tab turns into "MAP" and there is a ← at the top left.
  - Upgrades has no tab bar, an × at the top left, and its own PLAY button.
- Why: one way back. §5 says full screens use a back button at the top left.
- Change (Art now): replace the × on Upgrades with the same ← as the Map (`#cmBack` art, 48–54 px). Keep the left tab labelled HOME everywhere and mark the Map with the active state, not by renaming the tab.
- Change (owner decision): the tab bar on Upgrades (already in the §7 waiting list).

**8. Upgrade rows are hard to scan.** Art (UI only)
- Seen: i15 `i15-upg.png`, SE `se-upg-poor.png`. The level pips are tan on cream (about 1.3:1) and empty at level 0, so "how far can this go" is invisible. The subtitle "Permanent. Paid with coins only." reads like developer copy. The unaffordable state (grey price) is good.
- Change: pips 10 px. Empty = `#E8DCC0` with a 1.5 px `#3A2E54` outline at 35 %. Filled = `#4DBA2F` with a `#14460F` outline. Add "LV 0/8" in Bebas 16 px next to the pips. Change the subtitle to "Upgrades last forever" or remove it. On SE, that frees 32 px so a full fourth row fits above PLAY.

**9. The NEW card teaches with repeated text only.** Art (copy), with owner for any illustration
- Seen: rel2 `r2/i15-new.png`, `r2/se-new.png`. Title "NEW: BRICK", body "Brick: one TNT per pier." The name appears twice and the rule is a 16–20 px line under a large pier picture.
- Change (Art): body text "One TNT on each pier", 20 px, centred.
- Change (owner OK, new element): a 2-step mini strip under the picture, "TNT on pier → pier gone", using the existing TNT icon and pier art, as top games do for every new blocker.

**10. Home repeats the level and gives no sense of progress.** Owner decision
- Seen: i15 `i15-home.png`, `i15-hard-home.png`. The "LEVEL 20" sign and "PLAY / LEVEL 20" sit 250 px apart. After a win, Home changes to "LEVEL 4" with no progress beat.
- Change: let the sign carry the district progress the Map already has ("DOWNTOWN 9/10", next district "SKYLINE"), so PLAY owns the level number. After a win, the bar ticks +1 with a 400 ms fill.

## 2. Quick wins Art can do today (UI only, no logic)
- Peek scrim specificity fix (#3): one CSS line.
- TNT counter bump on placement plus a one-time BLAST shine (#4, Art part): CSS keyframes triggered by the counter text changing.
- Lose card: "LEVEL N" subtitle, and on i15 move the card down so the building shows (#5).
- Picker tiles: name label, ×N / price pill, selected ring (#6), if the counts are already in the DOM. Otherwise ask Feel for them.
- Upgrades: pip contrast, "LV n/max", new subtitle (#8).
- NEW card copy without the repeated name (#9).
- Upgrades × → ← icon (#7, Art part).
- Settings (SE `r2/se-settings.png`): "Restart from Level 1" sits between the toggles and DONE. Move it below DONE with 24 px of space, ink `#B3261E`, 14 px. A destructive link should never be next to the primary button.
- Map, SE (`se-map-bottom.png`): node 1 almost touches the PLAY rim. Add `padding-bottom` of about 96 px to `#cmScroll` so the lowest node clears PLAY. When scrolled to the bottom, the sticky "DOWNTOWN 9/10" label sits just above "OLD QUARTER 10/10": hide the sticky label while another district label is on screen.
- Win stamp (once #1 is fixed): raise its dim from the current light tint to about 55 % navy so the white "CLEARED!" does not sit on bright lawn.
- Rebuild `prev.html` from HEAD so the preview link shows today's UX.

## 3. Already good (keep)
- Hard = purple and Boss = orange on every surface I checked: Home PLAY and sign, picker ribbon and PLAY, HUD TNT tile, level pill, Map nodes (`strip-hard.png`, `strip-boss.png`).
- Normal levels go straight from PLAY into the level with no pre-level popup: one tap to play. Keep the picker for Hard / Boss only.
- The large TNT counter at the top left, and the BLAST button that is clearly disabled until a TNT is placed.
- The coin fly into the pill and the count-up on Home after a win.
- The lose tip is actionable ("Two legs side by side. It falls that way."). TRY AGAIN reaches the plan phase in 2.2 s.
- The navy scrim behind popups: the card is now the only bright thing (picker, pause, buy).
- The buy sheet: one item, a big price with a coin, and "You have 600" underneath. The unaffordable price state on Upgrades.
- The Pause card: four clear toggles including Reduce motion, RESTART / HOME as secondary buttons, RESUME as the one primary.
- The first-time tutorial: a pointing hand plus "DOUBLE-TAP!", and locked booster slots that hint at what comes later.
- The red dot on the Upgrades tab when something is affordable.
