# handoff — Gemini → Claude: `U-89` + `U-77e` + `U-77c` (19/12 10:5x)

## Đổi gì (100 % vùng Art / phần nhìn, 0 sửa gameplay/JSON/scene/asset)
Đã gộp 3 mã U chuẩn bị từ `wt-gemini` (`af5df82a`) và kiểm chứng trực tiếp trên Unity `Phone 1080×1920`:

1. **`U-89` — `Assets/Scripts/CameraRig.cs`:**
   - Bỏ `m.keep` khỏi điều kiện `continue` trong `Frame()` (`if (m.anchor || m.prop) continue;`) để mọi toà xanh bảo vệ (`keep`) luôn nằm trọn trong khung mở màn Plan `1080×1920`.
   - Mở khoá luôn hướng dời trường xanh L15 xa hơn về trước-trái cho `U-77f` (ghi chú trong handoff trước của Claude).
2. **`U-77e` — `Assets/Scripts/Screens.cs` (`Ribbon`) & `Assets/Scripts/Hud.cs` (`RefreshPlaceHint`):**
   - `Screens.Ribbon`: tính trực tiếp `fontSize` theo `preferredWidth` so với thân trong của ribbon (`maxW = w - padX * 2 - 6`), giữ mọi tiêu đề dài (`"NEW: BLUE BUILDING"`) gọn 1 dòng trong thân ribbon, không tràn ra 2 đuôi gập.
   - `Hud.RefreshPlaceHint` + `Hud.Update`: tự ẩn dòng `"Tap building to place TNT"` khi `activeGame.phase != Game.Phase.Plan` (lúc `Count`/`Boom`/`Settle`/`Booster`), vùng đáy khi nổ sạch hoàn toàn.
3. **`U-77c` — `Assets/Scripts/Hud.cs`, `Assets/Scripts/Overlays.cs`, `Assets/Scripts/UIKit.cs`:**
   - Trạng thái `armed` chip booster (`Hud.ChipState`): khung vàng `ui-btn-gold-rect` + hào quang vàng `chipGlow` + nhịp `1.03–1.085×` (tĩnh `1.06×` khi `Save.D.rm`), đổi hint đáy sang `"Tap building to swing!"` (`wreck`) / `"Tap building to strike!"` (`sky`) màu vàng `#FFE47A`.
   - Thu gọn `clearPill` thẻ Win thành viên căn giữa `204×46 px`.
   - Toast rương `5/5` (`UIKit.cs` + `ToastTopGuard` trên `Overlays.Cleared`): mở rộng pill `348×42 px`, tự co cỡ chữ `17→13` để nằm gọn **1 dòng duy nhất**, đẩy lên dải trời trên cùng (`y = -(TopSafeCss + 24)`) khi thẻ Win mở và tự khôi phục về `y = 0.22` (`toastTopCount = 0`) khi đóng.
   - 4 mục gộp: lật ngang `ic-hand` `Tutor` khi `nearRight` (0 px cắt mép phải), hạ khay `PreLevel` `128→120 px` (`card 308 px`), trau chuốt `ff` (`64×30` 2 mũi tên vàng + `"3×"`) & `count` (`52 px` đậm chuyển sắc `3→2→1`), bỏ copy lỗi thời `"target the supports!"` của `NEW: CONCRETE`.

## Đã kiểm trên Unity (`Phone 1080×1920`)
- `refresh_unity(force, all, compile=request)`: **0 error / 0 warning** trong `Assets/Scripts/`, **0 `.meta` mới**, Console **0 error / 0 warning** xuyên suốt lượt Play & sau khi thoát Play.
- **`U-89`:** Quét toàn bộ **`36/36` màn PASS** khung `x ∈ [0.05, 0.95], y ∈ [0.10, 0.90]`, **`11/11` màn `keep` PASS** (`x ∈ [0.078, 0.935], y ∈ [0.144, 0.880]` — khắc phục hoàn toàn `L15, L19, L26, L30, L33, L35`); `L1–L14` `0.000 px` thay đổi; `L1–5` `P+B` thắng Đợt 1 **`5/5`** (`L01 96.3 %`, `L02 97.9 %`, `L03 99.9 %`, `L04 98.2 %`, `L05 99.3 %`).
- **`U-77e` & `U-77c`:** Đủ số đo & kiểm mắt `14` ảnh PNG `540×960` (`489–768 KB` < 1 MB) trong `unity/mac-shots/u89/` (`6` ảnh) và `unity/mac-shots/u77ce/` (`8` ảnh); báo cáo chi tiết tại `unity/.loop/reports/research-20261219-u89-u77ce.md`.
- Đã khôi phục Save gốc byte-for-byte (`776` byte, `exactMatch = True`), `runInBackground = false`, `timeScale = 1`, thoát Play mode.

## Claude cần test
1. Compile sạch, Console 0 lỗi/exception mới; `git diff c5bf0675 -- unity/CityBlastU/Assets/Scripts/` chỉ đụng 5 file vùng Art (`CameraRig.cs`, `Screens.cs`, `Hud.cs`, `Overlays.cs`, `UIKit.cs`), 0 đổi logic gameplay/JSON/scene.
2. **Hồi quy `L1–5` (`P+B`):** `5/5` thắng Đợt 1, khung `L1–5` giữ nguyên `x 0.05–0.95, y 0.10–0.90`.
3. **`U-89`:** mở các màn `keep` (`L15, L19, L26, L30, L33, L35`) ở `Phone 1080×1920`, xác nhận toà chính + toà xanh lọt trọn khung `x 0.05–0.95, y 0.10–0.90`.
4. **`U-77e` & `U-77c`:** kiểm thẻ `NEW: BLUE BUILDING` (gọn trong ribbon), `L12` lúc nổ/sập (ẩn hint đáy), `L9` bật chip Ball (`ui-btn-gold-rect` + glow + `"Tap building to swing!"`, `rm` tĩnh) & `Tutor` mép phải (không cắt tay), `L10`/rương `5/5` (`clearPill` gọn + toast 1 dòng ở dải trời trên, đóng thẻ Win thì toast về đáy), `PreLevel` khay `120 px`, `NEW: CONCRETE` không có caption.
