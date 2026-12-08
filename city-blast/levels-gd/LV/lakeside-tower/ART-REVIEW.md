# Màn 12 · Lakeside Tower · chấm kiến trúc (cổng 10, RULES §4 / §9)

Người chấm: Level Art Design (độc lập, không dựng màn này). Ngày 08/12/2026.
Bản chấm: ws-level `f0cecba` (vòng 3, "Khai chọn A": tháp 13 tầng trên chân 5×5 trụ mảnh). Build `tools/build-main.js`, `?dev=1`, mở màn 12, khung mở màn 393×852.
Ảnh: `art/open-12.jpg` (khung mở màn, tự chụp) · `art/tower-crop.jpg` (cận tháp) · `art/fig-vs-game.jpg` (hình chốt B ↔ game) · `check-compare.png` (11 · 12 · 13 · 55).

Số đo từ build (đỉnh khối cao nhất): A tháp 48,2 m (10 × 9 m) · B 26,4 m · C 22,8 m · F 19,2 m · G 19,2 m. Chiều cao đạt §4 (gạch ≥ 45 / ≥ 15).

## Kết quả: **TRƯỢT cổng 10** (2 mục < 4)

| Mục §4 | Điểm | Lý do |
|---|---|---|
| Đọc được ở cỡ điện thoại | **3** | Tháp đọc ra "toà cao gạch", nhưng chân 2 tầng màu granite xám nhạt, trụ mảnh, kính sáng → trông rỗng, như chưa xây xong. Đỉnh chỉ có gờ mỏng. 4 toà phụ cùng một mẫu, ở 393 px không phân biệt được. |
| Chi tiết đặc trưng | **2** | Phiếu hứa 3 chi tiết. (1) Cửa sổ lồi: có hai dải nhưng cùng màu gạch, nhô 0,5 m, nhìn như cửa sổ to chứ không phải bay window. (2) Gờ đá trắng mỗi 4 tầng: 0,3 × 0,1 m, lẫn với bậu cửa, không thấy nhịp 4 tầng. (3) Mái đua + tầng đỉnh vòm: tầng đỉnh có khung kem nhưng không có vòm, mái đua nhô 0,7 m, không có răng cưa hay con-sơn. Toà phụ: không có chi tiết riêng. |
| Tỉ lệ | **4** | Tháp 48 × 10 m (≈ 4,8 : 1) đúng dáng chọc trời. Toà phụ 19–26 m hợp. Trừ điểm vì chân "2 tầng granite" đọc thành 1 tầng; F = G cùng 19,2 m nên dãy trái không bậc thang. |
| Không phải đồ chơi / hộp xếp chồng | **3** | Tháp đạt mức trung bình. 4 toà phụ cùng bộ `wsBlock` gạch: cùng lưới cửa, cùng màu đỏ (tint 0x8C4A36 / 0xB5543A / 0xC0663F / 0x9E5A3C gần như trùng), chỉ khác mái bằng/dốc → "hộp xếp chồng" mà §4 cấm. |
| Ảnh game khớp hình chốt | **2** | Hình chốt B: dãy phố 4 toà bậc thang dọc một con đường, mỗi toà một kiểu (toà vòm cửa đỉnh, toà đá vôi kem cổ điển có cửa vòm cao, toà góc có mái hiên xanh lá). Game: hai cặp hộp đỏ giống nhau hai bên tháp, không con đường, không toà kem, không mái hiên xanh. Tháp thiếu chân đá thô có cửa vòm và hàng cửa vòm tầng đỉnh. |

Bố cục §6 (ghi thêm, không tính điểm cổng 10): không toà nào che chân toà khác (đạt). Nửa trước bãi trống, cả cảnh dồn về sau. Đế toà trái trước lòi ra ngoài mép cát một chút. Toà chính không nổi bật về màu vì cùng tông đỏ với 4 toà phụ.

## Đề xuất sửa (chỉ đổi phần trang trí, không đổi khung chịu lực)

Mọi mục dưới đây là `kd`/`onF` trang trí trên khối sẵn có, nên số khối vật lý, cổng 1–7 và hình khối tháp (HERO-PROC) giữ nguyên. Riêng mục có ký hiệu ⚙ là đổi số tầng hoặc vị trí: Level quyết định, vì có thể làm trượt cổng.

### Tháp A (`wsSkyscraper`, `src/main/wslv-hero.js` ~613)
1. **Chân đá (tầng 0–1) đọc thành một khối nặng.**
   - Granite đậm và ấm hơn: `gran` 0xB9B2A6 → khoảng 0x9E958A, `granD` → 0x7A7268.
   - Thêm rãnh đá thô: 3–4 vạch ngang `granD` dày 0,08 m mỗi tầng.
   - Thay ô `K.lit` tầng trệt bằng kính tối `K.glassD`, chỉ giữ ô sáng nhỏ trên đầu cửa.
   - Mặt z+ có **một cửa vòm chính** giữa mặt tiền: ô tối 2,4 × 3,2 m, vòm đá kem (3 `box` xoay hoặc 1 `cyl` nửa) và bậc đá.
   - Đỉnh tầng 1 có gờ đá kem dày 0,5 m, nhô 0,4 m.
2. **Cửa sổ lồi.**
   - Nhô 0,9 m (hiện 0,5).
   - Ô dưới mỗi cửa (spandrel) màu đá kem `stone` 0xEFE6D2 để tạo hai dải dọc sáng chạy suốt thân.
   - Thêm hai dải tương tự ở mặt x+ (mặt camera thấy xiên) để đọc được từ góc chuẩn.
3. **Gờ đá mỗi 4 tầng:** 0,45 m cao, nhô 0,25 m, chạy vòng 4 mặt, màu `stone`. Ở 393 px phải thấy rõ 3 nhịp: thân chia thành 3 khúc.
4. **Đỉnh.**
   - Tầng đỉnh: đầu cửa vòm, nghĩa là thêm nửa trụ `cyl` kem trên mỗi ô, hoặc ô kính cao hơn với đầu tròn.
   - Mái đua nhô 1,2 m (hiện 0,7), dày 0,9 m.
   - Dưới mái đua có một hàng răng cưa (`ibox` 0,3 × 0,3 m cách 0,6 m) và 4 con-sơn ở góc.
   - Giữ tường chắn mái, chòi cầu thang và cột cờ (không cờ có chữ).
5. **Màu nổi bật toà chính:** giữ gạch cam `0xC2643C`, trang trí đá kem nhiều hơn toà phụ, để tháp là vật sáng và tương phản nhất trong cảnh (STYLE-GUIDE §3, luật 2).

### Toà phụ: 4 kiểu khác nhau theo hình chốt (`wsBlock`, ~588)
Hiện 4 toà cùng một mẫu. Đề xuất thêm tham số trang trí `P.style` vào `wsBlock` (hoặc 4 nhánh nhỏ). Khung trụ/tường giữ nguyên.

| Toà | Kiểu | Màu gạch | Chi tiết riêng (1–2) | Mái |
|---|---|---|---|---|
| B (26 m, 7 tầng) | nhà kho-văn phòng gạch nâu | nâu đá `#A0563B` | tầng đỉnh cửa vòm + gờ mái có con-sơn; trụ góc gạch đậm chạy suốt | bằng, tường chắn + chòi thang |
| C (23 m, 6 tầng) | toà "câu lạc bộ" mặt đá cát | gạch vàng cát `#D9A86C` (vẫn coursing gạch để đọc là gạch, §5) | cửa vòm cao 2 tầng giữa mặt tiền + 4 trụ ốp (pilaster) kem; trán tường tam giác thấp trên mái | bằng, trán tường |
| F (19 m, 5 tầng) | toà góc phố có cửa hàng | đỏ cam `#C8573A` | tầng trệt cửa hàng kính tối + **mái hiên xanh lá** `#3F6F55` liền dãy (SHOP[1] đã có); góc vát có cửa sổ lồi nhỏ | bằng, gờ kem |
| G (19 m → ⚙ 15–16 m, 4 tầng) | dãy nhà liền kề (rowhouse) | đất nung `#E58A4E` | 3 nhịp cửa đứng, mỗi nhịp có bậc thềm + cửa đi riêng; mái dốc có 2 cửa mái (dormer) | dốc, ngói đá phiến |

Không có chữ hay logo trên biển hiệu: dải màu trơn như SHOP hiện tại.

### Bố cục (⚙ Level quyết)
- Dãy trái bậc thang: F 6 tầng (≈ 23 m), G 4–5 tầng. Hoặc giữ chiều cao nhưng hạ G. Mục tiêu: hai dãy đều thấp dần ra xa tháp như hình chốt.
- Một dải vỉa hè/đường lát (decor trên đế, như sóng nước màn 6) chạy dọc đường chéo B–C và F–G, để thấy "dãy phố" của bài học. Đây là trang trí mặt đất đã có tiền lệ, không phải vật mới. Nếu Lead coi đây là "trang trí có ý nghĩa" thì bỏ.
- Kéo đế toà trái trước vào trong mép cát (hoặc nới bãi 1 m).

## Để đạt ≥ 4 mọi mục
Làm mục tháp 1–4 và bảng 4 toà phụ là đủ để "chi tiết" và "khớp hình chốt" lên 4. Mục 5 và phần bố cục giúp "đọc ở cỡ điện thoại" lên 4. Chấm lại trên commit mới bằng ảnh `check-compare.png` + ảnh tự chụp.
