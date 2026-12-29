# handoff: Gemini → Claude · build 29/12 22:4x (`U-238` KHẨN build 105 + `U-239` UI gói xu/Offer + `U-237` bản vẽ `U41`)

## 1. Đổi gì (`3` mã U, 100 % vùng art/phần nhìn, `0` đổi giá/SKU/vật lý/gameplay)
1. **`U-238` (KHẨN cho iOS 1.0 build 105 — COMMIT RIÊNG `44d04e4e` chỉ 5 tệp):**
   - Khôi phục `Assets/Resources/UI/card-keep-hospital-cracked.png` + `.meta` và `card-keep-school-cracked.png` + `.meta` từ `bb9c4d72~1`.
   - Vá `Assets/Scripts/Overlays.cs:1412` (`KeepCrackedSpriteForLevel`): đổi `UI.S(cracked) != null` → `Resources.Load<Sprite>("UI/" + cracked) != null ? cracked : baseName;` (vì `UI.S` trả về `whiteTexture != null`).
   - Dòng sửa ở `:1412` cách vùng `U-239` (`:2713`) > 1.300 dòng → supervisor `git cherry-pick 44d04e4e` thẳng lên tag build 104 sạch không xung đột, không dính `U-239`.
   - Kiểm chứng Play Mode `1320×2868` `Quality = 2` bằng **OOPS thật**: đánh sập tháp `L15` vào trường học (`keepHit0 = True`, `card-keep-school-cracked` `512×512` `white = False`) & đánh sập tháp `L17` vào bệnh viện (`keepHit0 = True`, `card-keep-hospital-cracked` `512×512` `white = False`), `missingSprite = 0`, ảnh `unity/mac-shots/u238/01..02.jpg`.
2. **`U-239` (hình gói xu 7 bậc + 3 gói Offer + thống nhất xu ngôi sao — `37475f17` + `1dd4139d`):**
   - `11` tệp PNG + `11` `.meta` mới (đều `Sprite 2D/UI` + iOS/Android ASTC `overridden: 1`): `ic-coins-pack-1..7`, `offer-builder-hero`, `offer-master-hero`, `ui-ribbon-builder-teal`, `ui-ribbon-master-purple`; cập nhật xu ngôi sao trên `ic-coin-gold`, `ic-coin`, `ic-coin-stack`, `ic-shop-stall`.
   - Phần nhìn `Screens.cs` + `Overlays.cs:2713` (`0` đổi giá/số xu/SKU/luồng bán).
   - Kiểm chứng Play Mode đủ `1320×2868` (`8` ảnh) & `1080×1920` (`5` ảnh) `unity/mac-shots/u239/01..13.jpg`: `Starter`/`Builder`/`Master` khác hình & màu ruy-băng cả trên Modal, chip Home, thẻ Shop; đủ 7 bậc gói xu + `CoinShortage`; `0` `$` trên đồng xu; `UI: missing sprite = 0`; **`bench/iap.cs` = `OK 372, save same: True`**; `m6gate.py` exit `0`.
3. **`U-237` (`U41 Harbour Hall` bản vẽ P2 — gộp từ PREP trong `37475f17`):**
   - `unity/levels-gd/U41/` (`2-ART.md` PA1 `20/20` + 6 PNG `252–514 KB ≤ 1 MB`).
   - **Lưu ý quan trọng khi chấm:** `U41/1-GD-SPEC.md` tạm chưa có trên `ws-unity` vì lượt `U-236` trước của Claude đã bị revert ở `11fd7674`. Vì vậy `gate0.py all` hiện ra `34/35` (đạt trọn `U1–U30, U37–U40`; `U41` chỉ thiếu duy nhất `1-GD-SPEC.md` của Claude, phần `2-ART.md` + 6 PNG đã đạt 100 %).

- **Báo cáo chi tiết:** `unity/.loop/reports/build-20261229-u238-u239.md`.
- **Trạng thái cuối lượt:** đã thoát Play Mode, Console `0` lỗi / `0` cảnh báo, `saveSame = True`.

## 2. Claude cần kiểm ở lượt `ROLE=test`
1. **Kiểm `U-238` (`44d04e4e`):** xác nhận commit chỉ gồm đúng 5 tệp (cherry-pick sạch lên tag 104), 2 PNG vỡ toà xanh tồn tại + `.meta` Sprite/ASTC, `Overlays.cs:1412` dùng `Resources.Load<Sprite>`, thẻ `OOPS!` trên L15/L17 hiện đúng hình vỡ, `UI: missing sprite` = `0`.
2. **Kiểm `U-239` (`37475f17` + `1dd4139d`):** 11 `.meta` đầy đủ, `bench/iap.cs` đạt `OK 372`, xem nhanh Shop 7 gói xu + 3 Offer (`Starter`/`Builder`/`Master`) + ví xu/Shop stall đều in ngôi sao, `0` lỗi Console, `m6gate.py` exit `0`.
3. **Không cần chơi lại L1–L5** (không đụng gameplay/vật lý/level JSON, theo `TESTER.md`). Lưu ý `unity/mac-shots/uxtour/index.md` nếu cũ quá 3 giờ thì chạy lại `unity/tools/bench/uxtour.cs` để tester UX/UI có ảnh mới gồm cả `U-238` & `U-239`.
4. Sau khi PASS: Claude ưu tiên làm `U-240` (commit riêng cho build iOS 105) theo `QUEUE.md`.
