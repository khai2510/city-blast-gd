# City Blast! — Ấn tượng đầu tiên khi chơi màn 1–5 (AG-0)

Ngày: 16/12/2026 (giờ VN) · Nhánh: `ws-ag` (commit gốc `4f8176a`)  
Bản dựng: `src/tools/build-main.js` (59 bước, `9.20 MB`, 0 lỗi console) · Mở bằng Chrome khung iPhone 15 (`393×852`, touch mobile).  
Tài liệu đã đọc trước khi kiểm: `city-blast/AG/README.md`, `city-blast/AG/SCOPES.md`, `docs/art/ART-HANDOVER.md`, và `DECISIONS.md` (từ gói Drive riêng, giữ ngoài repo).

---

## 5 điều đầu tiên thấy chưa ổn (hình ảnh, cảm giác, chữ / UI)

### 1. [Hình ảnh + Bố cục] Bãi cát công trường bụi bặm và một số công trình lệch mép bãi
- **Bằng chứng:** [`ag0-l1-open.webp`](img/ag0-l1-open.webp), [`ag0-l2-open.webp`](img/ag0-l2-open.webp), [`ag0-l3-open.webp`](img/ag0-l3-open.webp).
- **Quan sát:**
  - Nền đặt công trình hiện là mảng cát vàng nâu lớn có vết bánh xe công trường, tạo tông bụi bặm khô khan so với hướng `D-blast-ART-TOY` (vừa được xử lý mặt hình bằng `T-LOT.webp` ở AG-1, chờ nối vào 3D).
  - Về căn giữa bãi (`D-blast-PAD`): ở **Màn 3** (`ag0-l3-open.webp`), dãy nhà lệch hẳn lên góc trên phải, để trống hơn nửa bãi cát phía dưới-trái trong khi gian ngoài cùng bên phải **chòi ra hẳn nền cỏ xanh**; ở **Màn 2** (`ag0-l2-open.webp`), chân kho gỗ ngoài cùng bên phải cũng chạm sát/tràn nhẹ ra mép cỏ.
- **Hướng xử lý đề xuất:** Art nối `T-LOT.webp` (sân gạch lát kem sáng v6) thay bãi cát; chuyển phản hồi lệch bãi Màn 2–3 sang Level scope (AG không tự chỉnh vị trí công trình / dữ liệu màn).

### 2. [Hình ảnh] Dải sương mù trắng-xanh trống trải phía sau công trình ở Màn 2–5
- **Bằng chứng:** [`ag0-l2-open.webp`](img/ag0-l2-open.webp), [`ag0-l3-open.webp`](img/ag0-l3-open.webp), [`ag0-l4-open.webp`](img/ag0-l4-open.webp), [`ag0-l5-open.webp`](img/ag0-l5-open.webp).
- **Quan sát:** Từ con đường nhựa sau lưng công trình lên tới dải thành phố chân trời có một **vùng mù xanh-trắng phẳng lì chiếm ~22–28% chiều cao màn hình**. Độ chuyển từ mặt cỏ xanh tươi sang vùng mù khá gắt, tạo cảm giác hậu cảnh bị "đứt lớp" giữa thế giới 3D và phông 2D, làm cảnh bớt chiều sâu và kém vui mắt.
- **Hướng xử lý đề xuất:** Khi nối `T-GRASS.webp` và `T-SKY.webp` (AG-1) trong đợt visual 3D (Ngày 2 của `ART-PLAN-1.md`), chỉnh lại khoảng cách/màu sương mù (`scene.fog`) để chuyển sắc mượt vào chân trời thay vì tạo mảng mù trắng rộng.

### 3. [Hình ảnh + Cảm giác] Ba nút Booster trong màn sai màu cố định, nằm trên đĩa trắng viền navy
- **Bằng chứng:** [`ag0-l1-open.webp`](img/ag0-l1-open.webp), [`ag0-l4-open.webp`](img/ag0-l4-open.webp), [`ag0-l5-open.webp`](img/ag0-l5-open.webp).
- **Quan sát:**
  - Trên bản `ws-ag` (chưa có skin `mon1214`), cả 3 nút booster ở đáy màn hình đều là **đĩa tròn trắng xám nhạt kèm viền ngoài navy** (đi ngược quyết định bỏ viền navy 09/12 và hướng đồ chơi sáng bóng v6).
  - Màu icon mâu thuẫn với quy tắc màu booster cố định (`wreck = cam`, `net = xanh lá`, `sky = tím`): icon Lưới (`ic-net`) lại có màu **cam**, Bóng phá (`ic-ball`) là quả cầu **xám gương chrome**, còn Sky Strike (`ic-sky`) màu **xanh đậm + vàng**.
  - Ở Màn 4–5 khi chưa có booster (`ag0-l4-open.webp`, `ag0-l5-open.webp`), cả 3 nút hiện chấm `+` nhỏ thay vì khoá `Lv.N` (như `D-blast-INTRO-BTF`), dễ làm người chơi mới bấm nhầm vào màn mua sớm.
- **Hướng xử lý đề xuất:** Đưa style đĩa tròn bóng màu cam / xanh lá / tím từ `mon1214.js` vào bản chính (và rà lại `ic-ball` bỏ chất gương chrome); phần trạng thái khoá `Lv.N` giữ thuộc phạm vi code/Lead.

### 4. [Cảm giác + HUD] Nút `BLAST!` lúc chưa đặt bom nhìn đục nâu khó phân biệt, và thiếu mốc 85% lúc mở màn
- **Bằng chứng:** [`ag0-l2-open.webp`](img/ag0-l2-open.webp), [`ag0-l3-open.webp`](img/ag0-l3-open.webp), [`ag0-l4-open.webp`](img/ag0-l4-open.webp), [`ag0-l5-open.webp`](img/ag0-l5-open.webp).
- **Quan sát:**
  - Ở trạng thái chưa đặt TNT (`disabled`), nút `BLAST!` hiển thị màu **đỏ nâu xỉn** (`saturate(0.55) brightness(0.94)`), nhìn giống nút màu đất hơn là trạng thái tắt rõ ràng — thiếu độ tách biệt mạnh giữa "chưa nổ được" và "sẵn sàng kích nổ".
  - Trên HUD mở màn 1–5 chỉ có `TNT N`, `LEVEL N` và nút bánh răng; **thanh tiến độ % và mốc thắng 85%** không hiện lúc bắt đầu màn (chỉ xuất hiện sau lượt nổ đầu). Người chơi mới vào Màn 2–5 chưa biết mình cần phá tới bao nhiêu % để qua màn.
- **Hướng xử lý đề xuất:** Làm rõ tương phản trạng thái tắt/bật của nút `BLAST!` (xám sáng/nhẹ hơn khi tắt, đỏ rực + nhún nhẹ 3 nhịp khi đã có TNT); ghi nhận phản hồi về hiển thị mốc 85% cho Feel/Lead xem xét (không tự đổi luật HUD vì `D-blast-NONEW`).

### 5. [Chữ / UI + Góc nhìn] Nhãn `LEVEL 1` lặp đôi trên Home, viền navy trên bong bóng hướng dẫn, và toà chính Màn 5 bị che
- **Bằng chứng:** [`ag0-home.webp`](img/ag0-home.webp), [`ag0-l1-tut.webp`](img/ag0-l1-tut.webp), [`ag0-l5-open.webp`](img/ag0-l5-open.webp).
- **Quan sát:**
  - **Home (`ag0-home.webp`):** chữ `LEVEL 1` xuất hiện **2 lần** ngay sát nhau theo chiều dọc — một lần trên biển xanh treo ở cần cẩu (`LEVEL 1`), một lần nữa ngay bên dưới chữ `PLAY` trên nút xanh (`PLAY / LEVEL 1`). Cùng lúc đó, thanh tab đáy chỉ có 2 nút (`HOME` chiếm khối vàng lớn bên trái, `UPGRADES` mũi tên xanh lọt thỏm bên phải) gây mất cân đối nặng về bên trái.
  - **Chữ hướng dẫn Màn 1 (`ag0-l1-tut.webp`):** bong bóng `"DOUBLE-TAP!"` dùng viền/bóng nền xanh đậm navy rất dày (trái quy tắc bỏ viền navy 09/12), và có độ trễ nhỏ sau khi vào màn trước khi vòng sáng xuất hiện.
  - **Góc nhìn Màn 5 ("Red Barn", `ag0-l5-open.webp`):** ở góc camera mở màn 45°, hàng 4 tháp silo gỗ đứng phía trước **che gần như toàn bộ nhà kho đỏ (Red Barn)** phía sau — người chơi mới nhìn vào tưởng mục tiêu chỉ là 4 tháp silo. (Ghi nhận cho Level/Level-Art, AG không tự sửa bố cục màn.)

---

## Ảnh chụp kèm theo (`docs/ag/img/`)

| Màn hình | File ảnh | Ghi chú |
|---|---|---|
| Home (Màn 1) | `docs/ag/img/ag0-home.webp` | Lặp nhãn `LEVEL 1`, thanh 2 tab lệch trái |
| Màn 1 — Twin Mills (mở màn) | `docs/ag/img/ag0-l1-open.webp` | Bãi cát công trường, 3 nút booster trắng viền navy |
| Màn 1 — Hướng dẫn chạm đôi | `docs/ag/img/ag0-l1-tut.webp` | Bong bóng `"DOUBLE-TAP!"` viền navy dày |
| Màn 2 — Pit Head | `docs/ag/img/ag0-l2-open.webp` | Dải mù trắng sau đường, nút `BLAST!` nâu xỉn, chân kho sát mép bãi |
| Màn 3 — Clock Tower / Market | `docs/ag/img/ag0-l3-open.webp` | Cụm nhà lệch góc trên-phải bãi cát, gian phải tràn ra cỏ |
| Màn 4 — Lighthouse | `docs/ag/img/ag0-l4-open.webp` | Dải mù trắng, booster trống hiện `+` |
| Màn 5 — Red Barn | `docs/ag/img/ag0-l5-open.webp` | 4 silo che gần hết nhà kho đỏ phía sau |
