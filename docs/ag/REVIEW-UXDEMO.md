# Review bản Demo UX (`?uxdemo=1` vs `?uxdemo=0`) — AG-2

Ngày: 16/12/2026 (giờ VN) · Nhánh: `ws-ag` (đối chiếu trực tiếp trên bản dựng `ws-ag + ws-mon + m14-assemble.py`, mã nguồn `src/gemart/uxdemo1215.js` và ảnh tổng hợp `docs/art-uxdemo-1215.webp`).  
Thiết bị kiểm: Chrome mobile **iPhone 15 (`393×852`)** và **iPhone SE (`375×667`)**.  
Phạm vi: **chỉ nhận xét và chấm điểm 1–5 từng món**, không chỉnh sửa code.

---

## Tóm tắt điểm 5 món

| # | Món trong `?uxdemo=1` | Điểm (1–5) | Khuyến nghị ngắn cho Khai |
|---|---|---|---|
| **1** | Win Card (`#uxWin`) | **4 / 5** | **Nên làm** — nâng cảm xúc thắng rõ rệt; cần sửa nhịp pulse vô hạn → 3 nhịp, thêm `html.rm`, nối tiến độ mở khoá thật thay cho "Next map area". |
| **2** | Hard `×3` Badge (`.uxX3`) | **3 / 5** | **Giữ bản Home, sửa vị trí trên Picker** — trên Home cực rõ và đúng số thật (30 vs 10 xu), nhưng trên Picker đang đè chữ `"11"` và sát nút `X`. |
| **3** | Side-icon Timers (`.uxTm`) | **4 / 5** | **Nên làm** — `0/7` và đồng hồ đếm ngược rất hữu ích; cần đổi chữ `"SAVE"` trên ống heo sang số xu/`FULL` và kiểm chiều cao cột khi có ≥ 3 nút trên SE. |
| **4** | Thanh 5 Tab có `HOME` nhô giữa | **3 / 5** | **Chưa nên bật ngay** — khi chưa có tính năng Team/Events, 2 tab khoá chiếm 40% thanh đáy dễ tạo cảm giác hứa hão; thanh 3 tab (`?uxdemo=0`) đang cân đối và trung thực hơn. |
| **5** | Booster Launcher Skins | **2 / 5** | **Không nên lấy** — ghi đè 3 nút booster về cùng màu xanh dương + viền navy làm **lùi chất lượng** so với đĩa màu cam/xanh lá/tím rất đẹp của `?uxdemo=0` (`mon1214.js`); `hue-rotate(-75deg)` làm `BLAST!` lệch tông. |

---

## Nhận xét chi tiết từng món

### 1. Win Card (`#uxWin`) — **4 / 5**
- **So với `?uxdemo=0`:** Bản thường (`?uxdemo=0`) chỉ hiện dấu `CLEARED!` kèm pháo giấy rồi chuyển thẳng về Home, thiếu khoảnh khắc ăn mừng và điểm chốt thưởng. Bản `?uxdemo=1` (`docs/art-uxdemo-1215.webp` hàng 2 cột 4) dùng trọn bộ UI Kit (`panel` 9-slice, `ribbon` cam, `M-COINPILE` v6, `K-BTNGREEN`, `btn-blue`, tia sáng xoay nhẹ) → không khí chiến thắng rõ rệt, đúng chất v6 và tạo sẵn điểm đặt rewarded `×2 COINS` nếu Khai duyệt (`D-blast-NONEW`).
- **Điểm trừ (-1):**
  1. **Vi phạm luật chuyển động nhất quán (`ART-HANDOVER.md` §1, `REVIEW-ART-1215c` P1-2a):** nút `NEXT LEVEL` (`.go`) chạy `animation: uxPulse 1.6s ease-in-out .6s infinite` (lặp vô hạn thay vì dừng sau 3 nhịp), và rule `@media (prefers-reduced-motion:reduce)` chưa chặn `html.rm` (công tắc Reduce Motion trong Settings).
  2. **Nhãn tiến độ chưa khớp luật game:** dòng `"Next map area"` (`(lv - 1) % 10 + 1 / 10`) không khớp `D-blast-LAUNCH` (đã bỏ chủ đề khu phố). Khi làm bản thật, nên trỏ vào vật liệu / booster sắp mở khoá tiếp theo theo lịch thật.
  3. **Luồng đóng demo:** nút `NEXT LEVEL` mới gọi `o.remove()` sau độ trễ cố định 2000 ms; khi lên thật cần đồng bộ trực tiếp với màn kết quả của engine thay vì đè overlay bằng `setTimeout`.

### 2. Hard `×3` Badge (`.uxX3`) — **3 / 5**
- **So với `?uxdemo=0`:** Bản thường (`img/ag2-home-hard-0.webp`) chỉ đổi màu nút `PLAY` sang tím và hiện chữ nhỏ `HARD · LEVEL 11` nên người chơi khó biết màn Hard có thưởng cao hơn. Bản `?uxdemo=1` (`img/ag2-home-hard-1.webp`, `img/ag2-se-home-1.webp`) gắn huy hiệu vàng `×3` nghiêng 6° ở góc trên-phải nút `PLAY` (`x:260..328, y:560..602` trên i15; `x:237..305, y:457..500` trên SE) — **rất nổi, đọc trong 1 ánh nhìn, và đúng sự thật kinh tế** (Hard = 30 xu = 3× 10 xu thường theo `D-blast-RSMON` RS-7).
- **Điểm trừ (-2):**
  1. **Đè chữ và sát nút đóng `X` trên Picker:** xem `docs/art-uxdemo-1215.webp` (hàng 2 cột 2), badge `×3` trên tiêu đề `HARD LEVEL 11` nằm ở `r.right - 62` đè thẳng lên mép phải chữ `"11"` trên dải ribbon tím và chạm sát góc trái của nút tròn `X` — trên màn hình hẹp (SE `375 px`) dễ cản tay bấm đóng. Nên đặt badge ở góc trái ribbon hoặc ngay dưới tiêu đề thay vì chen giữa tiêu đề và nút `X`.
  2. **Chưa rõ quy tắc với màn Boss:** code chỉ hiện khi `!/boss/`, trong khi Boss cũng thưởng `30 xu` — người chơi sẽ thắc mắc vì sao Hard có `×3` còn Boss lại không.
  3. **Định vị bằng `position:fixed` + `setInterval(250ms)`:** dễ gây giật trễ 1 nhịp khi mở/đóng popup; bản thật nên gắn vào DOM nội bộ của nút/card.

### 3. Side-icon Timers (`.uxTm`) — **4 / 5**
- **So với `?uxdemo=0`:** Ở `?uxdemo=0` (`img/ag2-home-hard-0.webp`), cột nút bên trái Home (Crew Rally, Daily Gift) chỉ là biểu tượng tròn trống thông tin — người chơi không biết tiến độ chuỗi thắng hay thời gian chờ quà ngày mà phải bấm mở từng cái. Ở `?uxdemo=1` (`img/ag2-home-hard-1.webp`, `img/ag2-se-home-1.webp`), pill nền tối `#2B2140` viền kem `#FFF8E1`, cỡ chữ `16 px` (`Bebas Neue`) hiện rõ `0/7` và `23:03:17`. Trên cả i15 và SE, `rsmRally` kết thúc ở `y=218`, pill ở `y=214..238`, nút `rsmGift` bắt đầu ở `y=244` → hở `6 px`, sạch sẽ, dễ đọc.
- **Điểm trừ (-1):**
  1. **Nhãn `"SAVE"` trên ống heo (`rsmPig`) gây hiểu nhầm:** dễ bị đọc thành "lưu tiến độ" thay vì ống heo tích xu; nên đổi thành số xu hiện có (VD: `60`) hoặc `FULL` khi đầy.
  2. **Rủi ro chật chiều dọc trên iPhone SE (`667 px`) khi hiện đủ 3–4 nút:** với `#rsmHome{gap:26px}` + pill thò xuống `20 px`, khi mở đồng thời Rally + Piggy + Daily Gift (và Lives từ L21), cột bên trái có thể chạm xuống vùng xe taxi / nút `PLAY` (`y=477` trên SE). Cần thu gọn `gap` hoặc đặt 2 cột khi số nút ≥ 3 trên màn hình thấp (`max-height: 700px`).

### 4. Thanh 5 Tab với `HOME` nhô cao ở giữa — **3 / 5**
- **So với `?uxdemo=0`:** Bản `?uxdemo=0` (`img/ag2-home-hard-0.webp`) đang có **3 tab rất cân đối** (`SHOP` – `HOME` ở giữa – `UPGRADES`). Bản `?uxdemo=1` (`img/ag2-home-hard-1.webp`, `img/ag2-se-home-1.webp`) thêm 2 tab khoá `TEAM (LV 30)` và `EVENTS (LV 40)` bên phải, đẩy `UPGRADES` sang trái cạnh `SHOP` và nhấc `HOME` lên cao (`translateY(-14px) scale(1.12)`). Về kích thước lưới, 5 cột vẫn vừa khung (i15: `79 px/tab`, SE: `75 px/tab`, chữ `16 px` không cắt).
- **Điểm trừ (-2):**
  1. **Hai tab khoá chưa có tính năng thật (`D-blast-NONEW` & `TAKEAWAYS` A7):** dành tới 40% thanh điều hướng chính cho `TEAM` và `EVENTS` khi game chưa có cả hai tính năng này sẽ làm người chơi lên tới màn 30 bấm vào chỉ thấy toast rỗng — đi ngược nguyên tắc trung thực và cảnh báo "Home chật" của R&D.
  2. **Lệch chất liệu Art:** ổ khoá của 2 tab khoá là **SVG vector 2D phẳng màu xám** (`uxLk svg`) đặt cạnh icon 3D toy (`SHOP`, `HOME`, `UPGRADES`), vi phạm `ART-HANDOVER.md` §1 ("Do not mix in flat vector"). Nền vàng của nút `HOME` khi bị thu hẹp xuống `66–70 px` trông hơi bó chặt dưới mái nhà, còn chấm đỏ của `UPGRADES` trên SE (`img/ag2-se-home-1.webp`) áp sát mép trái khối vàng `HOME`.
  3. **Khuyến nghị:** giữ bố cục **3 tab của `?uxdemo=0`** (chỉ cần nhấc nhẹ `HOME` nếu muốn tạo điểm nhấn), chỉ mở sang 5 tab khi Team/Events thật sự có kế hoạch lên game.

### 5. Booster Launcher Skins — **2 / 5**
- **So với `?uxdemo=0`:** Đây là điểm **đi lùi rõ nhất** của bản demo khi đặt cạnh `?uxdemo=0` (`mon1214.js`):
  - Nhìn `img/ag2-booster-0.webp` (`?uxdemo=0`): 3 nút booster đã có đĩa tròn bóng bẩy v6 theo **đúng 3 màu cố định**: Net = **xanh lá**, Wrecking Ball = **cam**, Sky Strike = **tím**, viền trắng sạch, nhìn cực kỳ dễ nhận diện và đúng `D-blast-ART-TOY`.
  - Nhìn `img/ag2-booster-1.webp` (`?uxdemo=1`): `uxdemo1215.js` ghi đè `#bottom .bst` bằng `!important` sang **cùng một nền xanh dương đậm (`#2F64D6`) cho cả 3 nút**, đi kèm **viền ngoài navy đậm** (`box-shadow: 0 5px 0 #12245E, 0 0 0 3px #12245E`).
- **3 lỗi cốt lõi (-3):**
  1. **Phá vỡ quy tắc màu booster cố định (`ART-HANDOVER.md` §1 & §4):** làm mất mã màu cam/xanh lá/tím giúp người chơi nhận diện nhanh từng booster.
  2. **Đưa viền ngoài navy trở lại:** vi phạm trực tiếp quyết định Khai 09/12 (`"T ko thích viền navy"`).
  3. **`#blast.uxArm` dùng `filter: hue-rotate(-75deg) saturate(1.3)`:** xoay màu cố định biến nút `BLAST!` thành một sắc tím-hồng lệch tông giống nhau cho cả 3 booster, không phản ánh đúng booster đang cầm.
- **Khuyến nghị:** **giữ 100% 3 đĩa màu cam/xanh lá/tím của `?uxdemo=0` (`mon1214.js`)** kèm chấm số đỏ nổi hơn; khi người chơi chọn (arm) một booster, chỉ cần thêm vòng sáng/nhịp nảy đúng màu của chính booster đó và thu gọn/làm mờ nhẹ nút `BLAST!` (hoặc đổi nhãn trạng thái ngắm nếu Khai duyệt) thay vì đổi tất cả sang đĩa xanh viền navy và `hue-rotate`.

---

## Ảnh đối chiếu kèm theo (`docs/ag/img/` & repo)

| Đối chiếu | `?uxdemo=0` | `?uxdemo=1` |
|---|---|---|
| Home Hard L11 (iPhone 15) | `docs/ag/img/ag2-home-hard-0.webp` | `docs/ag/img/ag2-home-hard-1.webp` |
| Home Hard L11 (iPhone SE) | — | `docs/ag/img/ag2-se-home-1.webp` |
| Booster trong màn L11 | `docs/ag/img/ag2-booster-0.webp` | `docs/ag/img/ag2-booster-1.webp` |
| Picker Hard L11 & Win Card L2 | `docs/art-uxdemo-1215.webp` (hàng trên) | `docs/art-uxdemo-1215.webp` (hàng dưới) |
