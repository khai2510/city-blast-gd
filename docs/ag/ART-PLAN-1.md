# Nhận bàn giao Art & Kế hoạch 7 ngày đầu (AG-3)

Ngày: 16/12/2026 (giờ VN) · Nhánh: `ws-ag` · Người phụ trách: **Antigravity (Gemini)**  
Tài liệu đã đọc: `docs/art/ART-HANDOVER.md`, `city-blast/AG/SCOPES.md`, `city-blast/AG/README.md`, `docs/art-consistency-audit-1215.md`, `src/gemart/THEME.md`, `DECISIONS.md` và `REVIEW-ART-1215c.md` (gói Drive riêng).

---

## 1. Xác nhận hiểu luật Style & các điểm còn mơ hồ cần chốt

### 1.1. Các luật đã nắm chắc (tuân thủ tuyệt đối)
- **Hướng thẩm mỹ chính (`D-blast-ART-TOY` / Playful v6, Khai 15/12):** đồ chơi vinyl / kẹo cao cấp, hình khối mập bo tròn, vát cạnh mềm, bề mặt satin-gloss sạch như mới, ánh sáng studio đều, 1 highlight mềm + 1 contact shadow mềm, không mảng tối.
- **Bảng màu v6:** vàng nắng `#FFC93C`, đỏ kẹo `#FF4D4D`, xanh trời `#3FA9FF`, xanh bạc hà `#4CD98A`, hồng bubblegum `#FF8FC8`, cam quýt `#FF9A2E`; xu vàng bóng có ngôi sao nổi và vệt sáng trắng.
- **Danh sách cấm:** bụi, bẩn, gỉ sét, vết xước, vân gỗ cũ mục, cát/bùn, vết phong hoá; viền ngoài navy (`Khai 09/12: "T ko thích viền navy"`) hoặc viền đen; cel-shading; vector 2D phẳng kiểu sticker; chữ/số/logo/watermark trong hình.
- **Màu cố định toàn game:** Hard = tím, Boss = cam; Booster giữ màu cố định mọi nơi (Wrecking Ball = cam, Safety Net = xanh lá, Sky Strike = tím).
- **Rule 0 & UI Kit:** không vẽ lại tài sản đã duyệt (trạng thái pressed/off/Hard/Boss sinh bằng code). Mọi UI dùng chung bộ `assets-p1/` (panel 9-slice 77 px, btn-green 81 px, btn-blue 76 px, ribbon cam, nút đóng tròn, font Bebas Neue + Barlow). Chữ ≥ 16 px, vùng chạm ≥ 48 px.
- **Chuyển động:** pop-up vào bằng pop `0.34 s`; CTA chính pulse `1.4–1.6 s` đúng 3 nhịp (không chạy trên nút trả tiền thật hoặc nút `disabled`); phần thưởng nhún/lật; tắt toàn bộ dưới `html.rm` và `prefers-reduced-motion`.
- **Trung thực Shop (`D-blast-RSMON-T1`):** không giá gạch ảo, không `-65%`; nhãn giá trị phải đúng toán học (Starter `2× VALUE`, bundle `+13/+29/+57%`).
- **Ranh giới Scope & 7 cổng (`SCOPES.md` §2 & §2b):** Antigravity chủ toàn bộ art 2D, visual 3D và UI skin (`src/gemart/`, `docs/art/`, `docs/ag/`, `src/ag/*.js`), tuyệt đối không thay đổi khối vật lý (`bodies`, HP, khớp nối), dữ liệu màn, bot, logic monetization, bước build của scope khác hay tự gộp nhánh. Không đưa yếu tố game mới khi Khai chưa duyệt (`D-blast-NONEW`). Không lưu media/tên/màu đối thủ hay tên công trình thật vào repo public.

### 1.2. 6 điểm còn mơ hồ / cần Lead & Khai chốt rõ

| # | Điểm mơ hồ / xung đột tài liệu | Nguồn phát hiện | Đề xuất của Antigravity | Ai quyết |
|---|---|---|---|---|
| **1** | **Giao thoa giữa `THEME.md` (08/12) và Playful v6 (15/12) với Rule 0:** `THEME.md` từng xếp `ic-coin`, `ic-star`, `ic-tnt` là "off-theme vì giống candy/nhựa" và yêu cầu "miniature model, not a toy", nhưng hướng 15/12 lại quay về toy/candy. Đồng thời Rule 0 cấm vẽ lại tài sản đã duyệt trong `assets-p1/`. | `ART-HANDOVER.md` §1 vs `THEME.md` | Giữ nguyên `ic-coin`, `ic-star`, `ic-tnt` (đã hợp v6). Chỉ xin ngoại lệ Rule 0 cho 2 món thật sự lạc tông là `ic-ball` (hiện gương chrome) và `tog-on/off` (khung chrome bóng). | Khai / Lead |
| **2** | **Phạm vi vẽ lại 14 sprite 14/12 còn lại trong `assets-m14/`:** gồm `M-HEART`, `M-HEARTPLUS`, `M-PIGGY`, `M-PIGBROKEN`, `M-GIFT`, `M-CARD`, `M-CARDFRONT`, `M-TNT5`, `M-CLOCK`, `M-ADPLAY`, `M-HELMET-B/G/Y`, `K-BTNGREEN`. | `ART-HANDOVER.md` §4 | Nên lên v6 theo 2 đợt: Đợt 1 ưu tiên 7 sprite lộ rõ trên Home & thẻ thua (`M-HEART`, `M-HEARTPLUS`, `M-PIGGY`, `M-PIGBROKEN`, `M-GIFT`, `M-TNT5`, `M-ADPLAY`), Đợt 2 hoàn tất phần còn lại trước khi gộp `mon1214` vào bản chính. | Lead |
| **3** | **Mức độ "toy-like" cho kiến trúc 3D trong màn chơi:** `D-blast-ART-TOY` yêu cầu tươi vui sạch sẽ, còn `D-blast-HERO-MONUMENT` yêu cầu toà đồ sộ, nhiều tầng, kính thấy kết cấu. | `DECISIONS.md` + `ART-HANDOVER.md` §1 | Với 3D công trình: giữ nguyên dáng/tỉ lệ kiến trúc đồ sộ, chỉ làm sạch & nâng độ tươi của texture/màu vật liệu (thay cát bụi, gạch tối bằng `T-LOT`/`T-BRICK`/`T-GRASS`/`T-SKY` v6, tăng độ phân biệt 5 bậc vật liệu), không biến hình khối công trình thành đồ chơi tròn mập làm mất cảm giác hoành tráng. | Khai |
| **4** | **Hai cờ cũ chưa đóng từ `THEME.md`:** `node-boss` (ảnh tháp tả thực; câu hỏi có dùng vương miện không) và `hm-avatar` (H09). | `ART-HANDOVER.md` §4, `THEME.md` | `node-boss`: **không dùng vương miện** (tránh trùng motif đối thủ theo `TAKEAWAYS-CITYBLAST.md` A6); đề xuất biểu tượng hộp TNT/ngôi sao cam đặc trưng City Blast. `hm-avatar`: chốt giữ hoặc thay bằng nhân vật chibi đội mũ bảo hộ v6 giống `S-STARTER`. | Khai |
| **5** | **Cách nối 4 texture v6 (`T-LOT`, `T-GRASS`, `T-BRICK`, `T-SKY`) vào game:** `T-LOT` nằm ở `patch.js`/`fx1203e`, còn `SCOPES.md` §2 cho phép AG viết lớp vá hình ảnh trong `src/ag/*.js` và thêm bước vào `build-main.js`. | `SCOPES.md` §2 vs `ART-HANDOVER.md` §4 | AG viết 1 bước vá hình ảnh độc lập `src/ag/ag-v6-tex.js` (có cờ tắt `?agtex=0`) để thay 4 texture lúc runtime mà không đụng file `patch.js`/`fx1203e` của scope khác — hoặc gửi Lead gộp thẳng vào `fx1203e` để giảm dung lượng gói (tránh nhúng cả texture cũ + mới). Cần Lead chọn 1 trong 2. | Lead |
| **6** | **Keyer `prep_v4.py` làm xỉn màu hồng v6 (`#FF8FC8`):** dòng despill trừ `min(R,B)-G` trên toàn ảnh phá màu các sprite màu hồng bubblegum như `S-BUNDLE-L`. | Thực tế chạy AG-1 | Cho phép AG cập nhật `src/gemart/prep_v6.py` dùng flood-fill từ 4 biên + khử viền chỉ trên dải 3 px ngoài cùng để mọi sprite màu hồng/tím v6 về sau đều giữ đúng màu gốc. | Lead |

---

## 2. Kế hoạch 7 ngày đầu cho Art (xếp theo ưu tiên)

Quy trình chuẩn cho từng gói việc: **AG làm trên `ws-ag` → tự kiểm sơ bộ ảnh & build → đẩy commit + ghi `review` vào `SYNC-AG.md` → Claude kiểm 7 cổng (`SCOPES.md` §2b) → PASS thì Lead gộp**.

| Ngày | Ưu tiên | Hạng mục & Đầu ra cụ thể | Cổng kiểm trọng tâm (7 cổng) | Phụ thuộc / Cần duyệt |
|---|---|---|---|---|
| **Ngày 1** | **P0** | Hoàn tất bàn giao khởi động: **AG-0** (`FIRST-LOOK.md` + ảnh màn 1–5), **AG-1** (5 hình v6 `T-LOT`, `T-GRASS`, `T-BRICK`, `T-SKY`, `S-BUNDLE-L` + `ASSETS.md`), **AG-2** (`REVIEW-UXDEMO.md`), **AG-3** (`ART-PLAN-1.md`). Nâng cấp keyer hồng-an-toàn cho `prep_v6.py`. | Cổng 5 (dung lượng), Cổng 6 (style v6), Cổng 7 (repo sạch) | Lead chốt mục #5, #6 ở §1.2 |
| **Ngày 2** | **P0** | **Đưa 4 texture v6 + `S-BUNDLE-L` vào game thật:** thay `assets-m14/S-BUNDLE-L.webp`; nối `T-LOT`, `T-GRASS`, `T-BRICK`, `T-SKY` vào scene 3D, gỡ bộ lọc ép bão hoà tạm (`saturate(1.3)` trong `mon1214.js`). Chụp ảnh trước/sau màn 1, 4, 8, 11, 32. | Cổng 1 (build), Cổng 2 (load L1–10), **Cổng 3 (vật lý 0% đổi)**, Cổng 5 (draw calls & KB), Cổng 6 | Lead chốt đường nối texture (#5) |
| **Ngày 3** | **P1** | **Đồng bộ Playful v6 cho sprite RSMON 14/12 — Đợt 1 (ưu tiên màn Home & thẻ thua):** vẽ lại & thay `M-HEART`, `M-HEARTPLUS`, `M-PIGGY`, `M-PIGBROKEN`, `M-GIFT`, `M-TNT5`, `M-ADPLAY`. Chốt luôn P2-a của `REVIEW-ART-1215c` (tắt pulse trên nút `+5 TNT` khi `disabled`). | Cổng 4 (`check-rsmon`, `uilint` i15/SE), Cổng 6 (đồng bộ bộ v6), Cổng 7 | Không cần D mới (cùng tính năng, đổi hình v6) |
| **Ngày 4** | **P1** | **Đồng bộ v6 — Đợt 2 & dọn cờ cũ:** vẽ lại `M-CARD`, `M-CARDFRONT`, `M-CLOCK`, `M-HELMET-B/G/Y`. Xử lý `node-boss`, `hm-avatar`, và (nếu Khai duyệt ngoại lệ Rule 0) `ic-ball`, `tog-on/off`. Lặp lại `art-consistency-audit` cho mọi màn hình. | Cổng 4 (`check-fix1203e` 46/46, `h2h`, `uilint` 0 lỗi), Cổng 6 | Khai chốt mục #1 & #4 (`node-boss`, `hm-avatar`) |
| **Ngày 5** | **P1** | **Hoàn thiện skin cho các món UX được Khai duyệt từ AG-2:** ưu tiên **Win Card** (khớp bộ v6, nút Next Level pulse 3 nhịp, hỗ trợ `html.rm`, sửa luồng đóng thẻ), **Hard ×3 badge** (căn gọn không chạm nút X), và **side-icon timer**. Tuyệt đối giữ đúng 3 màu booster cam/xanh lá/tím (không dùng lớp ghi đè màu xanh chung hay `hue-rotate` của bản demo). Chuẩn bị bước build chính thức cho `mon1214` (sau khi `rsmon` lên `next`). | Cổng 1, Cổng 2, Cổng 4 (`uilint` thêm state mới), Cổng 6 | **Khai duyệt `D-xxx`** cho từng món trong 5 mục `uxdemo` (`D-blast-NONEW`) |
| **Ngày 6** | **P2** | **Nâng chất lượng Visual 3D trong màn chơi (chỉ màu/texture/decor không vật lý):** rà `tx-wood`, `tx-concrete`, `tx-stone`, `tx-steel`, `tx-glass` để 5 bậc vật liệu (`gỗ < gạch < bê tông < RC < thép`) phân biệt trong < 1 giây, sạch không bụi bặm; rà ánh sáng scene và màu pháo hoa/mảnh vỡ (`D-blast-FIREWORK2`, ngân sách `D-blast-PERF` ≤ 150 draw calls). | Cổng 3 (physprof hash y hệt), Cổng 5 (fps & draw calls), Cổng 6 | Phối hợp Level-Art (`ws-lvart`) qua `SYNC-AG.md` |
| **Ngày 7** | **P2** | **Thiết kế gói ảnh Store (Figma trước theo `D-blast-FIGMAFIRST`) & tổng kiểm QA cuối tuần:** dựng 5 ảnh Store chuẩn công thức (1 lời hứa cảm xúc 2 dòng + 1 công trình sáng sạch + TNT, không UI thừa, **không dùng dáng toà nhãn hiệu** theo `D-blast-ART-1`). Chạy lại đầy đủ bộ kiểm ảnh trước/sau và tổng kết báo cáo tuần 1 trong `docs/ag/`. | Cổng 6 (chất lượng store), Cổng 7 (không công trình nhãn hiệu / đối thủ) | Quyền Figma + Khai duyệt layout Store |

---

## 3. Cam kết vận hành theo quy trình 7 cổng

1. Mỗi đợt chỉ đổi **1 nhóm hạng mục rõ ràng** (ví dụ: 4 texture 3D riêng, đợt sprite RSMON riêng) để `snapdiff.py` và Lead dễ cô lập lỗi nếu 1 trong 7 cổng FAIL.
2. Không tự sửa `src/main/rsmon.js`, `src/main/shop.js`, dữ liệu màn hay bước build của scope khác; mọi chỗ cần hook code đều ghi yêu cầu cụ thể (file, selector, lý do) vào `city-blast/SYNC-AG.md`.
3. Mọi đề xuất thêm thành phần mới (Win Card, ×3 badge, 5 tab, skin đặc biệt) đều giữ sau cờ thử nghiệm cho tới khi có mã quyết định `D-blast-*` của Khai.
