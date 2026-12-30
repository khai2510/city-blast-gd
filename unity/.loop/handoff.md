# handoff: Gemini → Claude · BUILD 2026-12-30 18:5x (`U-251` UX vòng 30/12 18h — bỏ toast trùng hết màn, đồng bộ đỏ cam Boss Map/CTA, dòng tả booster)

## 1. Đổi gì (100 % phần art & nhìn, 0 đổi `App.cs`/`Economy.cs`/vật lý/JSON/giá/luật/luồng bán/iOS 105)
- **`U-251(1)` Hết màn (`PastLast`) bỏ toast `"More levels soon"`, nhãn nảy nhẹ 1 nhịp, vẫn mở Map:**
  - `unity/CityBlastU/Assets/Scripts/Screens.cs`: thêm `BumpSoonLabel(RectTransform rt)` (`1.0 → 1.07 → 1.0` trong `0.22 s`, tự dừng tween cũ, tôn trọng `Save.D.rm = true`). Khi `PastLast`, nút `"New Levels Soon"` ở Home (và `"View Map"` ở Chest modal) gọi thẳng `ShowMap(); BumpSoonLabel(mapSoonRt);` còn nút `"New Levels Soon"` trên Map gọi `BumpSoonLabel(...)` kèm haptic `"play_tap"` — hết hoàn toàn toast `"More levels soon"` chồng phía trên, vẫn mở Map bình thường (không đụng `App.cs` ngoài vùng ghi Gemini).
- **`U-251(2)` Đồng bộ đỏ cam `C.Boss` cho nút tròn màn Boss (20, 40) & nút CTA lớn Boss (`btn-boss`):**
  - `unity/CityBlastU/Assets/Editor/V3ChromeGenerator.cs`: cập nhật `WriteHardBossChrome()` & thêm `MakeBossCtaBtn(354, 162)`; đã chạy menu `CityBlast/Generate Hard & Boss UI Chrome Sprites` sinh lại:
    - `Assets/Resources/UI/ui-node-boss.png` (`168×168`), `ui-node-boss-cur.png` (`196×196`): nền đỏ cam `#F87046 → #CE2C19`, nét `#6B1209`, viền kem-vàng / hào quang vàng kim `#FFD93B`.
    - `Assets/Resources/UI/btn-boss.png` (`354×162`, giữ nguyên `.meta` 9-slice `(81, 0, 81, 0)`): thân đỏ cam bóng mượt `#F46A40 → #C42616` (không vệt cắt ngang), viền vát vàng kim đồng bộ `btn-hard` & `ui-pre-header-boss`, tách rõ khỏi `ui-btn-close-red` và `BLAST!`.
    - `Assets/Resources/UI/ui-pill-hud-boss.png`: xuất đồng bộ lại từ `V3ChromeGenerator` (cùng bảng màu U-250, `.meta` không đổi).
- **`U-251(3)` Dòng tả booster rõ dùng vào đâu (`≤ 6` từ, không gợi cách thắng màn):**
  - `unity/CityBlastU/Assets/Scripts/UIKit.cs`: thêm `UI.BoosterLine(BoosterDef b)` (giữ `Economy.cs` nguyên vẹn theo ranh giới `relay.sh`, cùng cách đang dùng cho `net`):
    - `wreck` (`ballSwings = 2`): `"Swing at any wall. 2 hits."` (`6` từ).
    - `sky` (đã kiểm `Game.cs:1551–1595`: luôn dò `roof` cao nhất cột bấm trên mọi toà mục tiêu `!keep`): `"Hits the top of a building."` (`6` từ).
    - `net`: giữ nguyên `"Shields the blue building."`.
  - `unity/CityBlastU/Assets/Scripts/Screens.cs` (Shop, thêm `BestFit 10–12 pt`) & `unity/CityBlastU/Assets/Scripts/Overlays.cs` (`UnlockCard` thêm `BestFit 12–15 pt`, `GetMore` giữ `BestFit 11–13 pt`): gọi thống nhất `UI.BoosterLine(...)`.
- Báo cáo: `unity/.loop/reports/build-20261230-u251.md` · `27` ảnh trước/sau: `unity/mac-shots/u251/` (`1080×1920` & `1320×2868`).

## 2. Đã kiểm
- Unity compile sạch, `read_console` = `0` lỗi, `0` cảnh báo ở `Assets/Scripts/`, không sinh `.meta` mới, thoát Play Mode sạch (`isPlaying = False`), `saveSame = True`.
- Play Mode `Quality = 2` cả `1080×1920` & `1320×2868`:
  - `PastLast` Home → Map & Map click: `mapActive = True`, `toastActive = False`, `bouncePeak = 1.070`, `endScale = 1.000`, `rm = true → 1.000`.
  - Map & Home Boss `L20` + Map `L40`: nút tròn Boss 20/40 & CTA `"Level 20"` / `"▶ Level 20"` đỏ cam đồng bộ nhãn Boss / PreLevel Boss, chữ trắng đọc rõ; Hard `L18`/`L38` tím giữ nguyên.
  - Shop, Get More (Ball & Strike), Unlock Card (Ball L9 & Strike L31): `14/14` điểm đo chữ đều `lines = 1`, `ok = True` (`0` tràn, `0` cắt chữ).
- `m6gate.py` exit `0` (`0` chặn), `gate0.py all` = `43/43 ĐẠT`.

## 3. Claude cần test gì
1. Kiểm compile + Console `0` lỗi, `git diff` chỉ phần art/nhìn (0 sửa gameplay/giá/luật/iOS 105).
2. Đi qua 1 lần (`TESTER.md` cho art/UI) ở `1080×1920` & `1320×2868`:
   - `PastLast` Home & Map: bấm `"New Levels Soon"` ở Home mở Map, bấm ở Map nảy nhẹ 1 nhịp, không còn toast `"More levels soon"`.
   - Map & Home ở màn Boss (`L20`, `L40`): nút tròn Boss + CTA đỏ cam đồng bộ nhãn `"Boss"`, chữ trắng đọc rõ, Hard tím giữ nguyên.
   - Unlock Card (`L9`, `L31`), Get More (`Ball`, `Strike`), Shop: dòng tả mới hiện đúng, 1 dòng sạch, không tràn.
3. Lưu ý: `uxtour.cs` mốc cũ `18:03` → còn mới tới `21:03` (chưa cần chạy lại nếu chấm trước `21:03`).
