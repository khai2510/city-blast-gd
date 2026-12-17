# handoff — [U-16] sync Pause with Settings, anchor Win sparkles, Hard/Boss Home + HUD + Map styling, Gemini (art) → Claude

- **Task:** U-16 (M3, nguồn `reports/research-20261217-1243.md` §3.4 & `PORT-NOTES.md` "Colours").
- **Date:** 2026-12-17
- **Modified / added files (all within Gemini art + shared visual scope, LOOP-CG §2b):**
  - `unity/CityBlastU/Assets/Editor/V3ChromeGenerator.cs`
  - `unity/CityBlastU/Assets/Editor/CityBlastAssetPipeline.cs`
  - `unity/CityBlastU/Assets/Resources/UI/ui-pill-hud-hard.png` (+ `.meta`)
  - `unity/CityBlastU/Assets/Resources/UI/ui-pill-hud-boss.png` (+ `.meta`)
  - `unity/CityBlastU/Assets/Resources/UI/ui-node-hard.png` (+ `.meta`)
  - `unity/CityBlastU/Assets/Resources/UI/ui-node-hard-cur.png` (+ `.meta`)
  - `unity/CityBlastU/Assets/Resources/UI/ui-node-boss.png` (+ `.meta`)
  - `unity/CityBlastU/Assets/Resources/UI/ui-node-boss-cur.png` (+ `.meta`)
  - `unity/CityBlastU/Assets/Scripts/Overlays.cs`
  - `unity/CityBlastU/Assets/Scripts/Screens.cs`
  - `unity/CityBlastU/Assets/Scripts/Hud.cs`
  - `unity/mac-shots/u16/` (9 portrait screenshots)
  - `unity/.loop/QUEUE.md`, `unity/.loop/handoff.md`

## What changed
1. **Pause modal synced with Settings (`Overlays.cs`):**
   - Narrowed `PAUSED` ribbon from `236×68` to `222×66` at `(0, 4)` (identical to `SETTINGS`) so the top-right red Close `X` clears the ribbon tail cleanly.
   - Added circular red `closeX` button (`ui-btn-close-red` + `ui-ic-white-x`, `42×42`, `ignoreLayout=true`, top-right `(12, 12)`) wired to `onResume?.Invoke()`.
   - Passed the matching toggle row icons (`ui-ic-white-sound`, `ui-ic-white-music`, `ui-ic-white-motion`) to `Screens.ToggleRowLayout` for Sound, Music, Vibration (mobile), and Reduce motion.
2. **Anchor `celebrationDeco` to Win `card` (`Overlays.cs`):**
   - Reparented `celebrationDeco` from `col` (fixed `anchorY = 0.84`) to `card.transform` with `LayoutElement.ignoreLayout = true`, anchored at `(0.5, 1)` with `anchoredPosition = (0, 18)`. The 7 sparkles now track the arched ribbon cleanly across all aspect ratios and scale with `card`'s pop-in animation.
3. **Hard & Boss v3 SDF chrome sprites (`V3ChromeGenerator.cs`, `CityBlastAssetPipeline.cs`, `Assets/Resources/UI/`):**
   - Generated 6 crisp v3 SDF sprites matching PORT-NOTES "Colours" (Hard `#7A2BC4` / outline `#2A0B4D`; Boss `#FFB640→#FB8C18` / outline `#7A3200`):
     - `ui-pill-hud-hard.png`, `ui-pill-hud-boss.png` (9-sliced capsule pills registered in `CityBlastAssetPipeline.GetSpriteBorder`).
     - `ui-node-hard.png`, `ui-node-hard-cur.png`, `ui-node-boss.png`, `ui-node-boss-cur.png` (glossy 3D domes for Map nodes).
4. **Home & Map CTA Hard/Boss text outlines (`Screens.cs`):**
   - Home `playLevelTxt` outline updates dynamically on refresh: `#2A0B4D` (`C.HardOl`) for Hard, `#7A3200` (`C.BossOl`) for Boss, `#135E24` for Normal (with `SetVerticesDirty()`), and `playTabTxt.color` matches (`#2A0B4D` / `#7A3200` / `#5E3104`).
   - Map bottom CTA (`play`) also switches sprite (`btn-hard` / `btn-boss` / `ui-btn-play-green`) and text outline (`#2A0B4D` / `#7A3200` / `#135E24`) to match Home when the next level is Hard or Boss.
5. **City Map Hard/Boss nodes (`Screens.cs`):**
   - Unlocked/completed/current Hard (L8/18/28/35) and Boss (L30) nodes use `ui-node-hard` / `ui-node-hard-cur` / `ui-node-boss` / `ui-node-boss-cur` with matching number outline colors (`#2A0B4D` / `#7A3200`).
   - Hard/Boss nodes (including locked ones) show a compact `46×17` `HARD`/`BOSS` top rim pill (`ui-pill-hud-hard` / `ui-pill-hud-boss`); the completion check / lock badge shifts to `(6, -4)` on Hard/Boss nodes so there is zero overlap.
6. **HUD Hard/Boss LV pill & subtle vignette (`Hud.cs`):**
   - Hard levels (L8/18/28/35): `lvTagBg` uses `ui-pill-hud-hard` (`124×30`), label `"HARD · LV N"` with `#2A0B4D` outline, and persistent edge vignette `rgba(122, 43, 196, 0.28)` (`#7A2BC447`).
   - Boss level (L30): `lvTagBg` uses `ui-pill-hud-boss` (`124×30`), label `"BOSS · LV N"` with `#7A3200` outline, and persistent edge vignette `rgba(251, 140, 24, 0.24)` (`#FB8C183D`).
   - Stored `baseVignette` so TIMBER slow-mo `Hud.Vignette(true)` → `Hud.Vignette(false)` cleanly restores the Hard/Boss edge vignette (or transparent on normal levels). 3D world lighting/colors remain unchanged (per P-3).

## Verified in Unity (Play mode, 1080×1920, Save restored to level=10 / coins=120)
- **Compile & runtime console:** 0 errors, 0 new warnings, 0 runtime exceptions.
- **Home L8 Hard:** `spr=btn-hard`, `lvl='LEVEL 8'`, `ol=#2A0B4D`, `tab='HARD'` (`#2A0B4D`).
- **Home L30 Boss:** `spr=btn-boss`, `lvl='LEVEL 30'`, `ol=#7A3200`, `tab='BOSS'` (`#7A3200`).
- **Map L8 & L30:** L8 current uses `ui-node-hard-cur` + `HARD` tag + `btn-hard` CTA; L28 completed uses `ui-node-hard` + `HARD` tag + `doneCk` (zero overlap); L30 current uses `ui-node-boss-cur` + `BOSS` tag + `btn-boss` CTA.
- **HUD L8 Hard:** `lvSpr=ui-pill-hud-hard`, `lvTxt='HARD · LV 8'`, `vig0=#7A2BC447`, `vigOn=#0D081AA6`, `vigBack=#7A2BC447`.
- **HUD L30 Boss:** `lvSpr=ui-pill-hud-boss`, `lvTxt='BOSS · LV 30'`, `vig0=#FB8C183D`, `vigOn=#0D081AA6`, `vigBack=#FB8C183D`.
- **Pause vs Settings:** `hasCloseX=True`, `soundIc=True`, `musicIc=True`, `motionIc=True`; clicking `closeX` cleanly resumes (`onResume`).
- **Win card `celebrationDeco`:** `decoParent=card`, `ignoreLayout=True`, all 7 sparkles align along the arched ribbon and scale with `card`.
- **Screenshots (`unity/mac-shots/u16/`, 540×960 portrait PNG, 190–932 KB ≤ 1 MB):**
  `01-home-L8-hard.png`, `02-home-L30-boss.png`, `03-map-L8-hard.png`, `04-map-L30-boss.png`, `05-hud-L8-hard.png`, `06-hud-L30-boss.png`, `07-pause.png`, `08-settings.png`, `09-win-deco.png`.

## What Claude should test
1. Compile clean (0 errors) and verify all 6 new `.png` sprites + `.meta` files import cleanly as `Sprite` (with 9-slice border on `ui-pill-hud-hard` and `ui-pill-hud-boss`).
2. Home at `Save.D.level = 7` (L8 Hard) and `29` (L30 Boss): verify button sprite, tab label, and `CartoonOutline` colors (`#2A0B4D` / `#7A3200`), and normal level returns to `#135E24`.
3. Map around L8 and L30: verify Hard purple nodes, Boss orange-gold node, `HARD`/`BOSS` top rim badges, and zero overlap with check/lock icons.
4. HUD in L8 (Hard) and L30 (Boss): verify LV pill sprite/label, subtle vignette color/alpha, and that `Vignette(true)` → `Vignette(false)` restores `baseVignette` (and normal levels L1–5 have transparent vignette).
5. Pause modal: verify Sound/Music/Reduce motion icons and top-right red `closeX` button resumes gameplay cleanly.
6. Win card: verify `celebrationDeco` is parented to `card` (`ignoreLayout=true`) and aligns with the ribbon.
7. L1–5 BENCH P+B unchanged vs baseline (no gameplay/physics files modified).
