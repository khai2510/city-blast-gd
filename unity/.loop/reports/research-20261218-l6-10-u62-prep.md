# R&D (PREP Bước 1 — kiểm toán trước `U-62`) — Hiện trạng `L06–L10` trên Unity & Định hướng kiến trúc chuẩn 10 màn đầu

- **Ngày soạn PREP:** 2026-12-18 (trên nhánh `wt-gemini` đã đồng bộ `cg-good-20261218-115536-89649-8503`, không gọi Unity MCP, không sửa code/scene/asset).
- **Trạng thái:** **Bước 1 (PREP — đo tĩnh từ `L06–L10.json`, `Economy.cs`, `metrics/bots.csv`, `unity/levels-gd/README.md`, `city-blast/levels-gd/RULES.md` & `LESSONS-6-10.md`)**. Phục vụ trực tiếp cho `U-62` (làm lại L6–10 theo chuẩn L1–5 ngay sau gói `U-60`). Bước 2 (chụp ảnh mở màn `L06–L10` hiện tại làm mốc trước/sau trên Unity MCP + thêm ≤ 3 đề xuất `proposed` nếu cần) sẽ ghép vào lượt `GO ROLE=build` khi có Unity MCP.
- **Mục tiêu:** Đo định lượng toàn bộ sai lệch hiện tại của `L06–L10` trên Unity theo 3 điều Khai yêu cầu (độ khó đo được bằng bot, cổng cứng bãi vàng B1, kiến trúc nổi tiếng/cao tầng + 3 phương án P2) và lịch ra mắt vật liệu/cơ chế (gạch mở ở L4, Khó ở L8, Wrecking Ball ở L9, nhiều đợt nổ ở L10).

---

## 1. Câu hỏi nghiên cứu

Sau khi `L01–L04` đã đạt chuẩn mới (`U-42`/`U-43`/`U-51`/`U-59`) và `U-60` chuẩn bị bàn giao lô L1–5 cho Khai, 5 màn kế tiếp **`L06–L10`** (`U-62`) hiện đang lệch những cổng cứng nào về **vật liệu, bãi vàng (B1), che khuất góc 45° (B5), chiều cao/kiến trúc (RULES §4), và dải độ khó bot (U-57)** — và cần cấu trúc spec/bản vẽ 3 phương án như thế nào để Claude dựng và Gemini vẽ không vấp lại các lỗi từng gặp ở L1–5?

---

## 2. Bảng kiểm toán tĩnh `L06–L10` hiện tại trên Unity

### 2.1. Tổng hợp số đo hình học, bãi vàng (B1), che khuất 45° (B5) và độ khó (`bots.csv`)

*(Chiếu tia 45° theo góc chuẩn mở màn Unity `TURN = -PI/4` / Web `+X,+Z`, pitch `0.36 rad`, không xoay camera vì xoay chỉ mở ở L16.)*

| Màn | Tên hiện tại | Bậc / TNT (`plan`) | Vật liệu hiện dùng | Chiều cao Hero / phụ (m) | `padR` (m) & Tràn bãi B1 (`> padR+0.5`) | Lộ chân góc 45° (`vis/total`) | Bot Unity `bots.csv` (Thắng / TNT / C7 / Sập lớn) |
|---|---|---|---|---|---|---|---|
| **L06** | Seaside Pier | N · `16` (`8`) | **100 % gỗ** (`0` gạch) | `31.6` / `14.7–21.5` | `33.0` · **FAIL**: 2 đế (`B, K` `+1.4 m`); tâm lệch `(-10.2, -4.0)` | **9/24 (37.5 %)** · `J` **0/4**, `K` **0/4** | `100 %` / `57 %` (**FAIL** C7 `70–80`) / PASS `13/13` |
| **L07** | Grain Elevators | R · `19` (`14`) | **100 % gỗ** (`0` gạch) | `21.3` / `14.5–21.3` | `32.5` · **FAIL**: 2 đế (`E, I` `+1.9 m`) | **16/36 (44.4 %)** · `F,G,H` **0/4**, `A` **1/4** | `100 %` / `69 %` (**FAIL** C7) / **FAIL** Sập lớn `3/13` |
| **L08** | Coaling Tower | **H** · `7` (**`8`**) | **100 % gỗ** (`0` gạch) | **`20.0`** / **`2.9–4.2`** | `23.0` · **FAIL nặng**: 18 khối (`+2.7 m`) + 2 đế (`+6.3 m`: `B, C`) | **26/42 (61.9 %)** · `A` `5/8`, `B` `2/4` | **`0/10` (`<SH`, FAIL)** / `100 %` / Expert `3/3` (2 đợt) |
| **L09** | Water Tower | R · `10` (`6`) | **100 % gỗ** (`0` gạch) | **`27.8`** / **`4.2–16.0`** | `26.0` · **FAIL nặng**: 16 khối (`+1.8 m`) + 2 đế (`+4.1 m`: `B, E`) | **20/36 (55.6 %)** · `C` **1/4**, `B` `2/4` | `100 %` / `72 %` (PASS C6/C7) / PASS `13/13` |
| **L10** | Fire Lookout | N · `12` (`10`) | **100 % gỗ** (`0` gạch) | `34.9` / `16.8–19.4` | `28.0` · **FAIL**: 1 đế (`G` `+1.0 m`) | **17/32 (53.1 %)** · `D` **0/4**, `A` `3/8`, `B` `3/8` | `100 %` / `69 %` (**FAIL** C7) / PASS `13/13` |

---

## 3. Năm lỗi hệ thống chặn chuẩn trên `L06–L10` hiện tại

1. **Đứt mạch ra mắt vật liệu Gạch sau L4 (quan trọng nhất):**
   - Khai đã chốt mở **Gạch ở màn 4** (`Economy.cs:105`, đã có thẻ `New: Brick` ở `L04 Pile Light`).
   - Thế nhưng **5/5 màn `L06–L10` hiện tại dùng 100 % gỗ** (`wpost`, `mdW`, `wwall`, `g7roofL`), **0 khối gạch** trên toàn bộ 1,175 khối — tạo khoảng trống 5 màn liên tiếp không dùng vật liệu vừa mở cho tới tận `L11`.
   - Ngoài ra `L09` còn mang cấu hình `rules.hit7` tham chiếu thừa tới `bk`/`bkw`/`mdB` dù màn không có khối gạch nào.
   - *(Cần xác nhận với Lead theo tab "Kế hoạch 100 màn" trước khi viết spec `U6–U10`: L6–L10 đều dùng gỗ + gạch, và chốt rõ Bê tông vẫn mở ở L21 theo `Economy.cs:109` hay dời sớm.)*

2. **5/5 màn vi phạm cổng cứng Bãi Vàng (B1 / `U-52`) và bãi quá rộng làm nhỏ toà nhà:**
   - Mọi màn `L06–L10` đều bị `BotBench` đánh `FAIL` bãi (`+1.0 m` đến `+6.3 m`), nặng nhất là `L08` (`18` khối tính điểm + `2` đế lấn tới `+6.3 m`) và `L09` (`16` khối + `2` đế lấn tới `+4.1 m`).
   - `padR` hiện tại quá lớn (`23–33 m`, riêng `L06` lệch tâm `(-10.2, -4.0)`), buộc camera phải lùi rất xa so với `padR = 18 m` gọn của `L01–L04`, làm toà nhà trên màn 393 px nhỏ và khó chạm chân hơn hẳn. Khi dựng mới `U-62`, nên giữ `padR` gọn trong khoảng `18–22 m`, tâm đối xứng gần `(0, 0)` để toà nhà to rõ và không lấn vùng mờ `0.87 × padR` của `SoftSandPad.shader`.

3. **Che khuất nặng ở góc mở màn 45° (B5) — dù xoay camera chưa mở tới L16:**
   - Tổng tỷ lệ lộ chân tầng trệt chỉ **`37.5 %`–`61.9 %`** trên cả 5 màn (`L06`: `J, K` bị che `0/4`; `L07`: cả 3 tháp cánh phải `F, G, H` xếp dọc tia 45° bị che `0/4`; `L09`: `C` chỉ lộ `1/4`; `L10`: `D` bị che `0/4`).
   - **Nguyên nhân hình học lặp lại 100 %:** cả 5 toà chính `A` của `L06–L10` đều dùng **mặt bằng chân vuông** (`11.2×11.2 m` ở L6/8/9/10; `6.0×6.0 m` ở cả 9 tháp L7) — theo bài học `U-46`, chân vuông ở góc 45° **luôn tự che chân chéo đối diện**. Mọi spec mới `U6–U10` phải dùng chân chữ nhật (chênh cạnh ≥ 1.0 m) hoặc đặt xoay/lệch hàng để `occ45.py` đạt `100 %` ở góc mở màn.

4. **Lệch chuẩn Kiến trúc RULES §4, lệch `plan`/`stock`, và thiếu cơ chế dạy ở L9–L10:**
   - `L08 Coaling Tower` (`HARD`): toà chính chỉ cao `20.0 m` (< `30 m`), 3 nhà phụ `E/F/S` chỉ cao **`2.9–4.2 m`** (< `12 m`, trông như hộp đồ chơi); ngoài ra `L08.json` có **`plan` 8 TNT trong khi `stock` chỉ có 7 TNT**, khiến casual bot `0/10` (`<SH`, trượt dải `30–50 %`).
   - `L09 Water Tower` (mở **Wrecking Ball** `unlockAt = 9`): toà chính `27.8 m` (< `30 m`), 2 nhà phụ `4.2 m` (< `12 m`), là bồn nước cũ không thuộc dạng công trình kiến trúc (chỉ giữ nhờ ngoại lệ tạm `Lead 10/12`).
   - `L10 Fire Lookout` (Khai chốt 17/12 là màn **Dạy nhiều đợt nổ `steps`**, `Economy.cs:104` `"Blast again!"`): bản hiện tại `rules = {}`, 12 TNT thắng gọn 1 đợt `10/10` (`100 %`), **chưa hề tạo tình huống bắt buộc hoặc khuyến khích rõ 2 đợt nổ**.
   - Cả 5 màn đều còn `5–9` mảnh trang trí `prism` lộn mặt (`38` mảnh tổng cộng).

5. **Phân bố độ khó & cảm giác sập lệch nhịp sawtooth:**
   - `L07` (`Relief`): `SapLon` chỉ `3/13` (FAIL) vì 9 tháp vuông giống nhau rời rạc, nổ không kéo sập dây chuyền lớn.
   - `L08` (`HARD`): `0/10` casual thắng (`0 %` vs dải `30–50 %`), trong khi `L06` dư bom (`57 %` vs `70–80 %`).
   - 4/5 câu `ftip` hiện tại vẫn xoay quanh câu cũ *"two legs on one side"* giống hệt L2/L4/L5, chưa tách bài học riêng từng màn (`LESSONS-6-10.md`).

---

## 4. Ma trận đề xuất chuẩn bị cho `U-62` (Spec Claude → Bản vẽ 3 PA Gemini → Dựng)

*(Tuân thủ `unity/levels-gd/README.md`, `RULES.md` §4/§5, `LANDMARKS.md` — không trùng công trình đã dùng ở `U1–U5` và `L11–L36`, không tên thật/logo, áp dụng số đo vật lý Unity `U-53`: gỗ tầm giết `3.3 m`, gạch `2.5 m`, tách chân đơn `≥ 5.5 m`.)*

| Slot | Bậc & Ra mắt | Bài học riêng (không lặp câu L1–5) | Vật liệu gợi ý | Hướng dáng công trình chính (`≥ 32–45 m`, có ≥ 1 PA `LANDMARKS`) | Bố cục chống che 45° & mục tiêu số |
|---|---|---|---|---|---|
| **U6** | Thường (N) | **Quét / đổ chùm:** hạ toà chính cao nặng dọc dãy nhà phố | Gỗ + **Gạch** (nhà phụ hoặc đế gạch, luyện tiếp bài L4) | **Đại sảnh cột vòm mái bán cầu kiểu cổ điển (`LANDMARKS #10`)** hoặc **Nhà ga bến tàu mái vòm** (`32–36 m`) + 3–4 nhà phố `15–18 m` | Dãy nhà đặt chếch vuông góc tia nhìn 45° (không xếp sau lưng `A`); `padR ≤ 20 m`; thắng `80–90 %`, TNT `70–80 %`, `SapLon ≥ 11/13` |
| **U7** | Nghỉ (R) | **Phá đã tay (đổ chùm 2 cánh):** 2 nhánh tháp/nhà liên hoàn sập đồng loạt | Gỗ + **Gạch** | **Cụm tháp vòng cột đá-gạch (`LANDMARKS #3`)** hoặc **Khu lò xưởng vòm gạch bậc thang** (`≥ 30 m` hoặc cụm 6–8 toà `16–24 m` khác dáng nhau) | Hình cánh cung/chữ V **lệch góc khỏi đường chéo 45°** (sửa triệt để lỗi `F/G/H 0/4` của L7 cũ), chân chữ nhật; `SapLon ≥ 12/13` |
| **U8** | **Khó (H)** *(0 thẻ intro)* | **Phá có chọn lọc / dồn lực vào trụ gạch cứng** (tầm gạch Unity `2.5 m`, có điểm cứng cần tập trung bom) | Gỗ + **Gạch** (chủ đạo) | **Pháo đài cổ & tháp canh góc (`LANDMARKS #9`)** hoặc **Tháp bậc thang công nghiệp (`LANDMARKS #2`)** (`≥ 36–45 m`) + 2–3 khối phụ `≥ 15 m` (**bỏ hẳn hộp 3–4 m**) | Phân tách rõ trụ chịu lực chính và tường gạch mồi; **không dư TNT**; casual `30–50 %`, thua sát `70–84 %`, TNT `85–100 %`, `occ45 100 %` |
| **U9** | Nghỉ / **Dạy Wrecking Ball** (`unlockAt = 9`) | **Đập xuyên trên cao bằng Wrecking Ball:** quả lắc vung trúng khối nặng tầng trên kéo sập cả thân | Gỗ + **Gạch** | **Toà mũi nhọn tam giác tầng vòm (`LANDMARKS #4`)** hoặc **Tháp cầu cảng 2 khối nối nhịp trên cao (`LANDMARKS #7`)** (`≥ 34 m`) + nhà phụ `≥ 15 m` | Mục tiêu Wrecking Ball nằm cao, thoáng ở 1/3 giữa khung hình; bỏ `rules.hit7` thừa; thắng `80–90 %`, TNT `70–80 %` |
| **U10** | **Dạy Nhiều đợt nổ (`steps`)** (`"Blast again!"`) | **Phá lớp trước, mở lõi sau (2 đợt nổ):** đợt 1 dọn mái/cánh ngoài hoặc làm rơi khối nặng, đợt 2 phá chân/lõi vừa lộ ra | Gỗ + **Gạch** | **Tháp đôi nối cầu (`LANDMARKS #7`)** hoặc **Toà bậc thang đế rộng (`LANDMARKS #2`)** (`≥ 36–45 m`) + cánh trước `15–18 m` | Thiết kế đúng nhịp 2 wave: wave 1 lộ 100 % chân ngoài → sau khi đổ, chân lõi/nhịp 2 tự lộ hoàn toàn ở góc 45° không cần xoay camera; thắng `80–90 %`, TNT `70–80 %` |

---

## 5. Khuyến nghị chuẩn bị sang lượt `GO ROLE=build` kế tiếp

1. **Không tạo việc trùng:** toàn bộ phần dựng `L06–L10` đã nằm trong **`U-62`** (`QUEUE.md`, Claude chủ trì spec + dựng, Gemini làm bản vẽ 3 PA P2 + chấm kiến trúc U-59 + khớp bản vẽ U-51). Báo cáo này là đầu vào trực tiếp để Claude viết 5 spec `unity/levels-gd/U6..U10/1-GD-SPEC.md` nhanh và né toàn bộ lỗi đã gặp ở L1–5 (chân vuông tự che, bãi rộng lệch tâm, quên gạch sau L4, hộp phụ < 12 m).
2. **Bước 2 khi có Unity MCP:** chụp bộ ảnh mốc nền `L06–L10` hiện tại vào `unity/mac-shots/rd-20261218/` (cùng loạt ảnh M3 `L11/18/23/25/30/34` của R&D #1) để làm cặp ảnh **Trước / Sau** khi `U-62` triển khai; không sửa bất kỳ file code/scene/asset nào trong phạm vi báo cáo này.
