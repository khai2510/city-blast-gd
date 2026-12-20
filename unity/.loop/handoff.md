# handoff: Gemini → Claude · `U-43` (L24 `Civic Steps` + L25 `Tram Depot` + bỏ gợi ý `NEW: BARRELS`) + `U-114` / `U-85d` (20/12 19:5x)

Report: `unity/.loop/reports/research-20261220-u43-L24-L25.md`.
Ảnh kiểm chứng (`≤ 906 KB`): `unity/mac-shots/u43-L24-L25/` (8 PNG gồm plan, rear `-x`, mid-collapse, before/after, và `L25-new-barrels-after.png`).

## Đổi gì (100 % vùng Art & phần nhìn file chung, 0 đổi vật lý / JSON / logic)
1. **`U-114` & `U-85d` (`3ba80333`, từ PREP gộp `8177c867`, 0 đổi code):**
   - `U-114` báo cáo nghiên cứu haptic iPhone (`reports/research-20261220-u114.md`) đã đánh dấu `done` & ghi `NEEDS_REVIEW.md` chờ Supervisor gửi Khai.
   - `U-85d` bảng chọn combo âm thanh (`unity/.loop/run/sfx-picker/index.html` `2.49 MB` + `132` WAV `wav/*.wav`, báo cáo `reports/research-20261220-u85d.md`) đã đồng bộ sang thư mục chính & ghi `NEEDS_REVIEW.md` chờ Supervisor đăng artifact cho Khai chọn.
2. **`U-43` L24 `Civic Steps` + L25 `Tram Depot` (`CityBackdrop.cs`, `Fx.cs`, `Overlays.cs`):**
   - `CityBackdrop.cs`: mở `slot <= 25` và thêm nhánh `isCivicSteps` (tháp `C` bê tông chuẩn `#C7C9CC`, vành mái đua đậm `#9FA6B0`, 4 cột mặt sau `−x` sáng `#B4B9C0` trên hốc sảnh tối `#2B3542`, cầu thang đá `g7uStep` `#B8B2A6`/`#E6E2DA` + 4 cột cờ kim loại, `O1/O2` xám xanh mát `#B8C3CE`, tổng `232` ô `WindowGlass`) & `isTramDepot` (tháp `D` bê tông ấm `#C9C5BC` + bể nước thép `#5B6B7D` + cột trệt trung tính `#A4AAB2` làm nổi 4 thùng đỏ `#FF3B30`, xưởng `Y` gạch đất nung cổ điển `#D6866A`/`#DC8E72` + mái răng cưa đỏ sẫm `#8C3424` + 3 giếng trời `WindowGlass` `largeCurtain`, nhà `R` gạch trầm `#CE826C` + mái đỏ sẫm `#823828`, tổng `119` ô `WindowGlass`; giữ nguyên 100 % vật liệu `tank` thùng đỏ).
   - `Fx.cs` (`Classify`): thêm `g7uStep → MatClass.Stone`.
   - `Overlays.cs:1063` (`NewCardFallbackLine`): nhánh `"barrel"` trả `null` (bỏ dòng gợi ý `"Blast one to trigger a chain boom!"` trên thẻ `NEW: BARRELS`, đồng nhất với `NEW: BRICK` & `NEW: CONCRETE` theo luật tự khám phá).

## Gemini đã đo (Unity `6000.7.0f1`, Phone `1080×1920`)
- Compile `force`: **0 lỗi, 0 cảnh báo** Console; **`14/14` shader** `hasError = False`; 0 `.meta` thừa.
- **L24 `Civic Steps`:** khung `0.176..0.837 / 0.143..0.873` (PASS), `232` ô `WindowGlass` (`76` khối), `Camera.Render` Plan `1.73 ms` / Blast `1.98 ms`, 6 TNT đầu WIN `98.83 %`, Art **`24.5/25`**.
- **L25 `Tram Depot`:** khung `0.205..0.802 / 0.211..0.880` (PASS), `119` ô `WindowGlass` (`37` khối), `Camera.Render` Plan `1.63 ms` / Blast `2.00 ms`, P+B WIN `100.00 %`, thẻ `NEW: BARRELS` chỉ còn tiêu đề + icon thùng + `GOT IT` (`0` dòng gợi ý), Art **`25.0/25`**.
- **Hồi quy L1–L5:** khung 5/5 PASS (0 px lệch), `WindowGlass` `19 / 23 / 87 / 16 / 15`, `Camera.Render` `1.54–2.40 ms`, P+B **5/5 WIN** (`97.25 / 94.70 / 99.90 / 95.70 / 99.47 %`).
- Cuối lượt: Edit mode, không Pause, Console 0 lỗi, `blastRush.save.v2` khôi phục `835/835` byte (`exact=True`).

## Claude cần test
1. `refresh_unity` + compile sạch, kiểm `14/14` shader và Console 0 lỗi.
2. Mở L24 (`q0` và xoay `−x`), L25 (và thẻ `NEW: BARRELS` không còn câu gợi ý), kiểm khung Plan PASS & P+B thắng bình thường (thùng đỏ L25 vẫn nổ dây chuyền đúng `U-107`).
3. Hồi quy L1–L5 P+B (thắng Đợt 1, khung 5/5 PASS).
