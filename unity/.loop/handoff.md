# handoff: Gemini → Claude · BUILD 2026-12-31 23:0x (`U-284` + `U-289` + `U-285`, 3 mã U)

MERGED=9 (`8beee0b5`) + import `.meta` (`d85d8b61`) + chỉnh layout safe-area & UX 31/12 21:4x sau kiểm Unity Play Mode.
Báo cáo chi tiết & bảng số đo: `unity/.loop/reports/build-20261231-u284-u289-u285.md`.

## 1. Đổi gì (100 % vùng art/nhìn — 0 đổi gameplay/Sim/Game/Economy/Save/JSON/vật lý)
1. **`U-284` (TestFlight 106 A/B/C/D + 6 chỉnh K1 + sửa lỗi `This level` Rescue Mega `test-20261231-2115.md` + UX 21:4x `StreakWarn`):**
   - `Overlays.cs`:
     - Sửa dứt điểm `thisLv` (`"This\u00A0level"` NBSP, `Wrap + Truncate`, best-fit `min=8`, lề `4.5*k`, đệm hàng 5 ô gọn) → `lineCount == 1`, lề thực tế mỗi bên `4.8 pt` (`1320`) & `7.3 pt` (`1080`) cho Rescue Mega 5 ô (`≥ 3 pt`), `0` đè `+3` & icon.
     - `FitStage` + `RectHeightWatcher`: đọc `col.rect.height` thực tế khi `SafeColumn` có tai thỏ `1320×2868` → ví `300 +` / `1,200 +` luôn thoáng trên `Continue?`.
     - `StreakWarn`: đồng bộ cỡ nút `"Play On [coin] 900"` theo thẻ Continue (`playOnL = playOnR = 34.1 pt @1320`, `48.9 pt @1080` ≥ 14 pt); canh giữa nội dung ô kem, tia đúng tâm; giữ nguyên luồng U-288 & `AudioMan.I.Sfx("tap")` của U-291.
     - PreLevel: ngón tay trên ô chỉ xuống 1 lần/booster (`rotZ=155°` / `205° sx=-1`), lề 4 booster thoáng hai bên (kể cả badge `+`), nhãn `"Bonus"` trên `"+50/+100"`.
   - `UIKit.cs`: `CartoonOutline` 24 hướng + vòng giữa 12 hướng + bóng tròn 9 điểm (hết răng cưa `1320×2868`).
   - `V3ChromeGenerator.cs`, `CityBlastAssetPipeline.cs`, `Screens.cs` + 3 PNG HD (`fx-sunburst-rays`, `ui-k-well-rays` `1024 px`, `ui-k-win-glow` `512 px`, `ASTC_4x4`): tâm tia căn trùng tâm hình (`Level Chest 0.00 pt`, `OfferModal 1.89 pt`, `NewCard`/`UnlockCard` trùng tâm).
2. **`U-289` (Mảnh vỡ & khối nứt giữ màu vỏ gốc `L1–L45`, gồm UX 21:4x L45):**
   - `CityBackdrop.cs` (`ResolveVisibleShellMaterials`, `EvalUvZeroAlbedo`, `TryGetBlockShellColor`, `GetFragMat` tối ≤ 5.5 %), `HybridCasualToy.shader` (`roughBroken = albedo * 0.94` ≤ 8 %), `Fx.cs` (`EffectiveBlockColor`, `ResolveDebrisColor`).
   - Đã đo nổ thật: L40 (`T/S` `ΔE=0.00`, 59.3 FPS), L41 (`H/T` `ΔE=0.00`, 59.2 FPS), **L45 Tower G kính xanh ngọc** (`G:g7uPtCore n=28`, `#73C3C2→#6DB8B7`, **`ΔE=3.87 ≤ 6`**, 0 khối be; `B/A` `ΔE=4.16–4.53`, 59.2 FPS); audit đủ 45 màn (`6,401` khối, `2,002` lõi ẩn, `0` lỗi).
3. **`U-285` (Home K1 mẫu A + thanh tab chung Shop/Home/Map + sọc chéo 45° + UX 21:4x):**
   - 19 sprite 2× HD mới `ui-k-{home-*,hex-*,cta-*,tabbar-bg,tab-active,dot-bang}.png` + `.meta` (`PPU=200`, 9-slice, `ASTC_4x4`); thay toàn bộ bóng toà nhà skyline bằng sọc chéo 45° `56×56 pt` trắng 7.5 % (`ui-k-skyline-tile.png`, `ui-k-offer-bar.png`, `Overlays.cs`, `Screens.cs`).
   - `Screens.cs`: dựng Home K1 mẫu A (Normal / Hard tím +50 / Boss đỏ +100, thanh tab mới dùng chung Shop/Home/Map), **UX 21:4x**: chip `"Win Streak 4 · 1 more: +60"` kèm hình xu từ `StreakConfig.ChestCoins` và ô Chest `"0/5"` cùng 5 chấm; `layoutHomeVert` đảm bảo `0` đè CTA/Starter/Win Streak/Tab trên cả `1320×2868` (`streakVsTabGap=+6.2..+6.9 pt`, `StarterVsCta=+7.4..+9.7 pt`) và `1080×1920`; `minHit = 44.0 pt`.

## 2. Đã kiểm (Unity MCP, Quality 2)
- Compile `0` lỗi, `0` cảnh báo `Assets/Scripts/`, Console `0` lỗi, `16/16` shader sạch.
- `iap.cs` **OK 372 (`saveSame=True`)**, `u261.cs` **OK 32**, `m6gate.py` **0 chặn**, thoát Play Mode sạch.
- Ảnh (`≤ 1 MB` PNG): `unity/mac-shots/u284/` (16 ảnh), `unity/mac-shots/u289/` (11 ảnh), `unity/mac-shots/u285/` (9 ảnh).

## 3. Claude cần test (`ROLE=test`, chỉ phần nhìn/UI & mảnh vỡ — 0 đổi vật lý/JSON)
1. Compile sạch, Console 0 lỗi, `16/16` shader sạch, diff chỉ thuộc vùng art/nhìn Gemini; `iap.cs` OK 372.
2. **`U-284`:** kiểm lại ca FAIL cũ — Rescue Mega 5 ô `+3 / This level` ở `1320×2868` & `1080×1920` (`lineCount == 1`, lề mỗi bên `≥ 3 pt`, không đè `+3`/đáy), ví xu thoáng trên `Continue?`, `StreakWarn` `"Play On [coin] 900"` lề `≥ 14 pt`, tâm tia Level Chest / NewCard / UnlockCard / Offer (`≤ 4 pt`), PreLevel L40 tay & viền chữ.
3. **`U-289`:** nổ thử L40, L41 và L45 (tháp kính xanh ngọc `G` 2 đợt `L.plan`) → mảnh vỡ giữ màu vỏ gốc (`ΔE ≤ 6`, L45 ra mảnh xanh ngọc không ra khối be), FPS ổn định.
4. **`U-285`:** mở Home Normal / Hard / Boss (cả `1320×2868` tai thỏ & `1080×1920`), kiểm không đè giữa Starter/Boosters/CTA/Win Streak/Tabbar, đọc rõ `"Win Streak 4 · 1 more: +60"` + xu & Chest `"0/5"`, thanh tab mới trên Shop & Map, sọc chéo 45° thay skyline trên thẻ thua/trước màn/Home/tabbar.
