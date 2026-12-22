# U-199 Bước 1 (Mockup HUD & Popup) — Hai lớp Booster theo cấu trúc Đối thủ A

- **Ngày:** 2026-12-23 (PREP `wt-gemini`, **0 đổi code/asset runtime** — chờ Khai duyệt + khớp danh sách logic/giá với Claude trước Bước 2)
- **Ảnh công khai (ẩn danh, 0 tên/ảnh đối thủ, đều `< 600 KB`):**
  - `unity/mac-shots/u199-demo/01-hud-4boosters-states.jpg` (`598 KB`) — So sánh HUD hiện tại vs **PA-A (khuyên dùng)** trên `L14 Hard` (2 mở + 2 khoá vàng) & `L33` (đủ 4 nút + 2 nhà xanh) vs **PA-B** (`TNT` góc trên-trái).
  - `unity/mac-shots/u199-demo/02-prelevel-popup-boosters.jpg` (`427 KB`) — Popup Trước Màn (`U-128` Mẫu D v2) tách riêng **Pre-Level Boosters**: **PA1 (2 ô sẵn có, khuyên dùng)** trên `L20 Boss` & `L14 Hard` vs **PA2 (3 ô mở rộng)**.
  - `unity/mac-shots/u199-demo/03-closeup-200pct-and-anatomy.jpg` (`290 KB`) — Zoom `200 %` bộ 4 nút tròn booster (`+3 TNT`, `Safety Net`, `Wrecking Ball`, `Sky Strike`), đủ **5 trạng thái nút**, và bảng số đo an toàn khung hình `1320×2868`.
- **Ảnh đối chiếu trực tiếp với Đối thủ A (chỉ trong `run/` gitignore, KHÔNG commit vào repo công khai):**
  - `unity/.loop/run/u199-compare/compare-u199-vs-competitorA.jpg` (`732 KB`).

---

## 1. Tóm tắt kiến trúc 2 lớp Booster của Đối thủ A & bài học áp cho City Blast

Ở Đối thủ A, người chơi không bao giờ bị lẫn giữa "mua lợi thế trước khi vào màn" và "dùng công cụ cứu nguy giữa màn" vì hai lớp được tách bạch hoàn toàn:

| Lớp | Nơi chọn | Thời điểm tác dụng | Bố cục nhìn thấy |
|---|---|---|---|
| **1. Pre-Level Boosters** | Popup Trước Màn (`Select Boosters:`) | Tự kích hoạt ngay lúc màn vừa mở | 1–2 ô tròn nổi bật giữa khay; chọn xong có `✓` xanh + giữ số tồn |
| **2. In-Game Boosters (4 ô)** | Trong màn chơi, đặt **2 trái + 2 phải quanh nút trung tâm** | Bấm chủ động bất kỳ lúc nào trong pha đặt/bắn | 4 nút tròn viền vàng đồng cỡ (`~66 pt`), icon 3D tràn nhẹ viền; chưa mở hiện **khoá vàng + `Lv.N`**, hết hàng có pill **`▶ +1`** (xem QC) hoặc **`+`** (mua xu) |

### Điểm yếu của HUD City Blast hiện tại (`L33`)
- Thanh `dock` hiện tại rộng **`76 % W`** ở đáy → không còn chỗ đặt nút hai bên, buộc đẩy booster lên **trên** `dock`. Khi đủ 3 booster (`L31+`), cột phải chồng 2 tầng leo cao lên tới **`y = 69.0 % H`**, tiến sát nhà xanh bên phải (`L33`).
- Popup Trước Màn hiện đang bày chung chính 3 booster trong màn (`Ball` / `Net` / `Strike`), và ở `L14` có tới `2/3` ô khoá xám.

---

## 2. Đề xuất ánh xạ 2 lớp cho City Blast (dùng 100 % cơ chế sẵn có, chờ Claude khớp logic & giá)

### 2.1. Lớp 1 — Pre-Level Boosters (trên Popup Trước Màn, giữ khung `U-128` Mẫu D v2)
- **PA1 (Khuyên dùng · 2 ô, khớp `D-blast-NONEW`):**
  1. **`+3 TNT`** (`tnt-v4`): cộng thẳng `+3 TNT` vào kho ngay lúc vào màn (gợi ý mở sớm `Lv.7` hoặc `Lv.8`).
  2. **`Auto Shield`** (`optA-net`): tự dựng sẵn vòm bảo vệ nhà xanh ngay khi bắt đầu màn có nhà xanh (`Lv.19`, dùng chung hoặc đồng bộ kho `Safety Net`; trên màn không có nhà xanh thì mờ nhẹ hoặc ẩn như Đối thủ A).
- **PA2 (Mở rộng · 3 ô, chỉ làm nếu Khai muốn thêm):** thêm ô thứ 3 (ví dụ `Power +15 %` đợt đầu hoặc `Free Ball` mở `Lv.25`).
- **Sửa gọn UX vòng 8:** ô đã chọn giữ **cả dấu `✓` xanh lá (góc trên-phải) lẫn số tồn (góc dưới-phải)**, bỏ chấm đỏ gây nhầm thông báo.

### 2.2. Lớp 2 — 4 In-Game Boosters quanh nút `BLAST!` (2 Trái + 2 Phải)

| Vị trí | Booster | Icon (`U-120a` v2/v3) | Màn mở gợi ý | Giá gợi ý (chờ Claude) | Vai trò thao tác tay |
|---|---|---|---|---|---|
| **Dưới-Trái** | **`+3 TNT`** | `tnt-v4` (bó TNT 3D) | `Lv.7` (sớm nhất bên trái) | `600 xu / 3` | Ngón cái trái — cứu khẩn khi gần hết TNT |
| **Trên-Trái** | **`Safety Net`** | `optA-net` (vòm nhà xanh) | `Lv.19` | `750 xu / 3` | Bật/tắt vòm bảo vệ nhà xanh bất kỳ đợt nào |
| **Dưới-Phải** | **`Wrecking Ball`** | `ball-v3B` (tạ sắt rèn) | `Lv.9` (sớm nhất bên phải) | `900 xu / 3` | Ngón cái phải — booster tấn công mở đầu |
| **Trên-Phải** | **`Sky Strike`** | `optA-strike` (búa/sao đồ chơi) | `Lv.31` | `900 xu / 3` | Giáng đòn nặng từ trên cao |

**Tính đối xứng theo tiến độ:**
- Từ **`L9–L18` (`L14 Hard`)**: 2 ô hàng dưới đã mở đối xứng (`+3 TNT` & `Ball`), 2 ô hàng trên hiện **khoá vàng (`Lv.19`, `Lv.31`)** đối xứng — người chơi thấy ngay bộ 4 công cụ mà bố cục không hề bị lệch bên nào.
- Từ **`L31+` (`L33`)**: cả 4 nút tròn đầy đủ, hỗ trợ trọn **5 trạng thái**:
  1. **Có hàng (`Owned`)**: badge đỏ tròn số lượng (`2`, `3`) góc dưới-phải.
  2. **Đang kích hoạt (`Active`)**: vòng sáng vàng ấm + badge xanh lá `−1`.
  3. **Hết hàng, có QC (`Watch Ad`)**: pill xanh biển **`▶ +1`** đáy nút (1 lần/màn, đúng chuẩn Đối thủ A).
  4. **Hết hàng, hết QC (`Buy`)**: badge tròn xanh lá **`+`** mở popup mua xu (`U-145`).
  5. **Chưa mở (`Locked`)**: giữ màu icon dịu + **khoá vàng 3D** + nhãn `Lv.N`.

---

## 3. So sánh 2 phương án cụm đáy `BLAST!` (PA-A vs PA-B) & Số đo an toàn `1320×2868`

| Tiêu chí | Hiện tại (`L33`) | **PA-A (Khuyên dùng · TNT gắn trên `BLAST!`)** | **PA-B (Thẻ TNT góc trên-trái)** |
|---|---|---|---|
| Rộng nút trung tâm | `76 % W` (wide dock) | **`44 % W`** (`174 pt`) — `BLAST!` 3D viền vàng + pill `[TNT 12]` gọn trên đỉnh | **`45 % W`** (`176 pt`) — chỉ nút `BLAST!` ở đáy, thẻ `TNT 14` góc trên-trái |
| Đỉnh cao nhất của hàng nút booster | `y = 69.0 % H` (`Strike` đe doạ nhà xanh `L33`) | **`y = 76.8 % H`** (**hạ thấp −7.8 % H**, thoáng trọn 2 nhà xanh `L33`) | **`y = 77.2 % H`** (**hạ thấp −8.2 % H**, thoáng dọc tối đa) |
| Cỡ vùng chạm nút booster | `64 pt` vuông | **`66 pt` tròn (`222 px @3x`)** — vượt Apple HIG `44 pt` (`+50 %`) | **`66 pt` tròn (`222 px @3x`)** |
| Số vùng mắt phải liếc khi đặt TNT | 1 vùng (đáy) | **1 vùng (đáy)** — mắt nhìn thẳng TNT còn lại ngay trên nút `BLAST!` | 2 vùng (trên-trái đọc TNT, đáy bấm `BLAST!`) |
| Rủi ro đụng HUD trên | 0 | **0** (HUD trên giữ nguyên thoáng) | Cần đặt thẻ TNT dưới thanh `%` (`y = 266 px @2x`), vẫn gọn 0 đè |

---

## 4. Ba câu hỏi chốt nhanh cho Khai trước khi sang Bước 2 (triển khai code)

1. **Vị trí số đếm TNT trong màn:** chọn **PA-A** (gắn pill `[TNT N]` gọn ngay trên nút `BLAST!`, khuyên dùng) hay **PA-B** (đưa thẻ vuông `TNT N` lên góc trên-trái như Đối thủ A)?
2. **Pre-Level Boosters trên Popup Trước Màn:** chọn **PA1 (2 ô sẵn có: `+3 TNT` + `Auto Shield`, khuyên dùng)** hay **PA2 (3 ô, thêm 1 booster trước màn mới)**?
3. **Nút thứ 4 trong màn (`Dưới-Trái`):** chốt dùng **`+3 TNT`** (mở sớm `Lv.7`, khớp ý Khai dùng lại `Ball/Net/Strike/+TNT`) và chờ Claude chốt bảng màn mở + giá xu trong Bước 1 của Claude?
