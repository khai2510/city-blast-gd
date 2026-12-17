# handoff — [U-17] fix Home cold-start layout, Map/HUD overlaps, UI tween null-safety, Toast Canvas & confetti/fireworks cleanup, Gemini (art) → Claude

- **Task:** U-17 (M1, nguồn `reports/research-20261217-1243.md` §3.1–3.3).
  *(Ghi chú: `U-25` trước đó trong QUEUE bị chặn quyền đọc thư mục `~/.gemini/antigravity/brain/3a203947-…` ngoài workspace khi chạy automation không người trông → đã ghi `NEEDS_REVIEW.md` cho Khai và chuyển sang làm `U-17`.)*
- **Date:** 2026-12-17
- **Modified code files (all within Gemini art + shared visual scope, LOOP-CG §2b):**
  - `unity/CityBlastU/Assets/Scripts/UIKit.cs`
  - `unity/CityBlastU/Assets/Scripts/Hud.cs`
  - `unity/CityBlastU/Assets/Scripts/Screens.cs`

## What changed
1. **Home cold-start `SafeColumnFitter` + `CanvasScaler` sync (`UIKit.cs`):**
   - `UI.Init`: gọi `Canvas.ForceUpdateCanvases()` ngay sau khi cấu hình `CanvasScaler`.
   - `SafeColumnFitter`: lưu `lastParentW` và theo dõi `parent.rect.width` trong `OnRectTransformDimensionsChange()` và `LateUpdate()` (không chỉ `Screen.safeArea` / `Screen.width`), xoá triệt để lỗi Home bị nén còn `213 px` (`44.4%`) ở lần mở đầu.
2. **Home top bar breathing room on narrow 393 px screens (`Screens.cs`):**
   - Tinh chỉnh kích thước/vị trí `avatar` (`x=8, w=56`), `areaPill` (`x=40, w=134`, `bestFit 12–15`), `gear` (`x=-10, w=46`) và `BuildCleanCoinPill` (`x=-64, w=126`, icon `38`, `bestFit 14–19`) → khe hở giữa cụm trái và `coinPill/ic` trên chiều rộng `393 logical px` tăng từ `3.0 px` lên `27.0 px`.
3. **Null-safety for UI & HUD tweens (`UIKit.cs`, `Hud.cs`):**
   - `UI.Bump`, `UI.ToastRun`, `Hud.Wiggle`, `Hud.PopGlow`, `Hud.GlowBlast`, `Hud.CaptionRun`: thêm null-check (`if (t != null)`, capture local ref `r`/`img`/`ct` trước tween) để không bao giờ ném `MissingReferenceException` khi `Hud.Teardown()` huỷ UI giữa chừng. Thêm helper `UI.Stop(Coroutine)`.
4. **Destroy `confetti` & `fireworks` on teardown (`Hud.cs`):**
   - Thêm `fxLayers` + `fxCoros` và `Hud.ClearFx()`, gọi từ cả `Hud.Teardown()` và đầu `Hud.Build(...)`, huỷ ngay lập tức các lớp `confetti` (56 hạt) và `fireworks` (120 hạt / 3.9 s) khi người chơi rời màn thắng.
5. **`UI.Toast` dedicated sorting layer (`UIKit.cs`):**
   - Gắn nested `Canvas` (`overrideSorting = true`, `sortingOrder = 20`) cho `toastBg` (tái khẳng định sau `SetActive(true)`) để Toast luôn nổi trên mọi màn/modal (kể cả khi `ShowMap()` được gọi sau `UI.Toast()`).
6. **Map `roadPts` bottom clearance (`Screens.cs`):**
   - Nâng `roadPts[0].y` từ `0.220` lên `0.290` và điều chỉnh mượt các khúc cua `0..6` trong `[0.290..0.835]` → nút màn slot 0 và nhãn tên nằm hoàn toàn trên nút CTA `LEVEL N`, không che nhau kể cả khi slot 0 là màn hiện tại (`sz = 90`).
7. **HUD L1 `tip` vs `85%` & compact `dock` (`Hud.cs`):**
   - Dời `tip` từ `y = -118` xuống `y = -142` (cách đáy `targetTag` `85%` ở `-135` một khe `7 logical px` / `15.8 screen px`).
   - Lưu `dockR` và chỉnh `dockR.sizeDelta = new Vector2(visible ? 280f : 100f, 66f)` trong `ShowBlast(bool visible, bool armed)` → khi `blast` ẩn ở L1, dock co gọn đối xứng quanh `[TNT N]` thay vì thừa khoảng trống `408 px`.

## Verified in Unity (Play mode, 1080×1920, Save restored to level=10 / coins=120)
- **Compile:** 0 errors (chỉ các cảnh báo UAL0010/UAL0013 cũ, không thêm cảnh báo mới).
- **Cold-start Home (`frame=2`, trước khi chuyển tab):** `rootW=479.25`, `colW=479.25` (`anchorX=0.00..1.00`), `innerW=479.25`; `areaPill x=[90.1..392.1]`, `coinIc x=[647.3..733.0]` (`+255.2 px` gap trên 1080 px, `+27.0 logical px` trên 393 px).
- **Map + Toast (`UI.Toast` gọi TRƯỚC `ShowMap`):** `node5/lbl y=[437.4..491.4]` vs `playCTA y=[238.9..405.6]` → khe hở `+31.8 px`, 0 chồng lấn; `toast` (`toastSib=1 < mapSib=2`, `overrideSorting=True`, `sortingOrder=20`) hiển thị rõ trên mặt Map.
- **HUD L1:** `targetTag y=[1615.8..1656.3]` vs `tip y=[1433.2..1600.0]` → khe hở `+15.8 px`, 0 chồng lấn; `dock` `w=100.0` (khi `blast` ẩn) → `w=280.0` (khi `blast` hiện).
- **Stress test tween + particle teardown:** kích đồng thời `Confetti(56)` + `Fireworks()` + `CoinBump()` + `PopBlast()` + `GlowBlast()` + `Caption()` + `Wiggle()` rồi bấm `NEXT LEVEL` → `Before: confetti=1, fireworks=1`, `After: confetti=0, fireworks=0`, Console `0 errors` (`0 MissingReferenceException`).
- **Screenshots (540×960 portrait PNG, 133–776 KB ≤ 1 MB) in `unity/mac-shots/u17/`:**
  `01-home-cold.png`, `02-map.png`, `02-map-toast.png`, `03-shop.png`, `04-settings.png`, `05-hud-L1.png`, `05b-hud-L1-armed.png`, `06-pause.png`, `07-win.png`, `08-lose.png`. (So sánh trước/sau với `unity/mac-shots/rd-20261217/`.)

## What Claude should test
1. Compile sạch (0 error mới).
2. Cold-start Home (Stop → Play, không chuyển tab): `home/col.rect.width == UI.root.rect.width` (`479.25` ở 1080×1920), top bar không chồng lấn.
3. Map: `node` slot 0 + `lbl` không chạm nút `LEVEL N`; gọi `UI.Toast` trước `ShowMap()` vẫn thấy Toast trên Map.
4. HUD L1: `tip` không che nhãn `85%`; `dock` co về `100` trước khi đặt TNT và mở ra `280` khi hiện `DETONATE!`.
5. Tween & particle cleanup: `CoinBump` + `Confetti` + `Fireworks` → `PlayLevel` → 0 `MissingReferenceException`, 0 `confetti`/`fireworks` còn dưới `UI.root`.
6. L1–5 BENCH P+B không thay đổi so với baseline (không chạm file gameplay/physics).
