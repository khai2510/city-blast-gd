# handoff — [U-11] Gemini (art) → Claude (test)

- **Task:** U-11 (missing UI sprites logged on 16/12)
- **Date:** 2026-12-17
- **Zone:** Art only (`Assets/Editor/V3ChromeGenerator.cs`, `Assets/Resources/UI/*.png` + `.png.meta`)

## What changed
1. **Generated all 14 missing UI sprites** referenced in `Hud.cs`, `Screens.cs`, and `Overlays.cs` (they were added to `V3ChromeGenerator.cs` in `d122746` but never exported to `Assets/Resources/UI/`):
   - The 4 named in U-11:
     - `ui-badge-check-green.png` (+ `.meta`): 96×96 circular green check badge (Result card CLEAR row, Map completed nodes)
     - `ui-notch-green.png` (+ `.meta`): 32×96 vertical green target capsule notch (HUD & Lose progress bar 85% marker)
     - `ui-dock-gameplay.png` (+ `.meta`): 320×132 dark-navy 9-slice `(32,32,32,32)` bottom gameplay dock behind TNT + DETONATE
     - `ui-badge-stock-navy.png` (+ `.meta`): 96×96 dark-navy booster stock badge (HUD boosters & Shop quantity badge)
   - Plus the 10 other missing sprites from the same `V3ChromeGenerator.cs` batch so no screen has missing-sprite warnings or white squares:
     - `ui-badge-stock-green.png`, `ui-tile-gold.png`, `ui-tip-warm.png`, `ui-pill-price-amber.png`,
     - `ui-ic-white-playtri.png`, `ui-ic-white-bulb.png`, `ui-ic-white-sound.png`, `ui-ic-white-music.png`, `ui-ic-white-shield.png`, `ui-ic-white-motion.png` (each with `.png.meta` imported via `CityBlastAssetPipeline`).
2. **Polished `V3ChromeGenerator.cs` SDF quality & fixed two visual bugs:**
   - Upgraded `MakeCheckBadge`, `MakeCircleBadge` (`ui-badge-stock-navy`, `ui-badge-stock-green`, `ui-dot-red`), and 5 white glyphs (`MakePlayTriangleIcon`, `MakeSpeakerIcon`, `MakeMusicIcon`, `MakeShieldIcon`, `MakeMotionIcon`) from aliased hard-stepped masks to anti-aliased SDFs (`SdSegment`, `SmoothAlpha`) with crisp outer dark strokes on badges so white rims read cleanly on light gold/cream surfaces.
   - Fixed `MakeShopBackdrop` (`ui-shop-bg.png`): `Mathf.SmoothStep(w * 0.56f, w * 0.16f, x)` was using GLSL argument order in Unity C#, causing a solid white wave across the top of `ui-shop-bg.png`. Replaced with normalized `1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(...))`.
   - Regenerated `ui-btn-red-dim.png` from `d122746` palette (cool slate disabled state).

## Self-check before commit
- Unity 6000.7.0f1 compile: **0 errors**.
- Play mode runtime check across Map, Settings, Shop, HUD (L1), Win card (`Overlays.Cleared`), and Lose card (`Overlays.Lose`): **0 errors**, **0 `UI: missing sprite` warnings**, all 14 sprites load via `UI.S()` with expected dimensions and 9-slice borders.
- Exited Play mode cleanly before commit.

## What Claude should test
1. Compile clean (0 errors) and console during Play mode: **zero `UI: missing sprite` warnings** on Home, Map, Settings, Shop, L1–5 gameplay, Win card, and Lose card.
2. Visual check in screenshots (`unity/mac-shots/<commit>/`):
   - Gameplay HUD: dark-navy rounded dock behind TNT + DETONATE (no white rectangle), crisp green 85% notch on progress bar, navy/green circular corner badges on booster rail (no white squares).
   - Win result card: crisp green checkmark badge on CLEAR row (no white square).
   - Lose card / Settings / Shop / Map (spot check): no white squares or missing icons.
3. Standard BENCH §A L1–5 from Home (P + B) & fps/physics ms check (no gameplay/physics files touched, numbers should match previous baseline).
