# U1 · Pillar Stage (Slot 1 · L1) — Hồ sơ bản vẽ kiến trúc (U-41 · U-49 · U-59)

Nguồn spec: `unity/levels-gd/U1/1-GD-SPEC.md` (đã cập nhật U-46) · Kiểm che khuất: `unity/levels-gd/occ45.py` (lộ **8/8** cột A ở cả hai dấu 45°, góc xa nhất **16.99 m** ≤ 17.7 m).

## 1. Bộ ảnh bản vẽ (tỷ lệ chuẩn `1 m = 22 px`)
| File | Nội dung |
|---|---|
| `pillar-stage-concept.png` | Phối cảnh diorama 3/4 nắng sáng: đại điện gỗ 2 tầng mái ngói cong chồng diêm trên rừng cột nâu đỏ + cổng tam quan 2 lớp mái sau-phải |
| `pillar-stage-elevation.png` | **Mặt đứng phương án chọn (PA2)**, tỷ lệ `1 m = 22 px`: đền gỗ 2 tầng mái cong chồng diêm (30 m) + cổng tam quan 2 lớp mái (13 m) |
| `pillar-stage-elevation-opt1.png` | Mặt đứng PA1 (bản U-41 gốc): đại điện 1 mái cong lớn + cổng 1 mái (đối chiếu P2) |
| `pillar-stage-elevation-opt2.png` | Mặt đứng PA2 (**CHỌN**): đền gỗ 2 tầng mái cong chồng diêm (`LANDMARKS.md #5`) + cổng tam quan 2 lớp mái |
| `pillar-stage-elevation-opt3.png` | Mặt đứng PA3: đình gỗ mặt tiền nhiều cột & mái vòm bát úp (`LANDMARKS.md #10`) + cổng vòm gỗ (đối chiếu P2) |
| `pillar-stage-plan.png` | Mặt bằng tỷ lệ `1 m = 22 px`: hệ toạ độ Web/U-12a (`+X` phải, `+Z` camera), lưới cột 4×2 lệch (`4.6 × 6.2 m`), TNT mẫu, mũi tên hướng đổ A → B |

## Phương án chọn

**Chọn: Phương án 2 (PA2 — Đền gỗ 2 tầng mái cong chồng diêm trên rừng cột 4×2 + Cổng tam quan 2 lớp mái, `20/20`).**

| Phương án | Cảm hứng `LANDMARKS.md` | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| PA1 (`-opt1.png`) · Đại điện 1 mái cong + cổng 1 mái | #5 Đền mái cong châu Á (đơn tầng) | 5 | 5 | 4 | 4 | **18/20** | So sánh |
| **PA2 (`-opt2.png`) · Đền 2 tầng mái chồng diêm + cổng tam quan 2 mái** | **#5 Đền mái cong châu Á (chồng diêm)** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA3 (`-opt3.png`) · Sảnh mặt tiền nhiều cột + mái vòm gỗ | #10 Nhà hát opera mặt tiền cột & mái vòm | 3 | 4 | 4 | 3 | **14/20** | Không chọn |

**Lý do chọn PA2:**
1. **Nhận diện công trình nổi tiếng ngay ở 393 px (U-59):** hai tầng mái ngói cong chồng diêm thu cấp với 4 đầu đao vểnh giúp mắt đọc ngay dáng đền/chùa cổ sườn núi châu Á (`LANDMARKS.md #5`), vượt trội PA1 (1 mái đơn dễ nhìn như nhà kho rộng khi thu nhỏ) và ăn khớp 100 % với ảnh `pillar-stage-concept.png`.
2. **Bảo toàn tuyệt đối bài học L1 & toạ độ U-46:** giữ nguyên lưới cột `4×2` (`4.6 × 6.2 m`, cao `12 m`, 3 tầng giằng `nuki`), tách `bg1/bg2` trên sàn `y = 13 m`, khe A–B `3.5 m`, lộ `8/8` cột ở cả 2 dấu góc 45°.
3. **Loại PA3 vì xung đột bài học:** 6 cột trang trí trên mặt tiền tầng trên dễ làm người chơi mới ở màn 1 nhầm với lưới cột chịu lực ở tầng trệt, đồng thời mái vòm bán cầu kém hợp chất gỗ thuần mở màn.

## 2. Kích thước dựng hình (mét) cho builder U-42 (theo PA2 chọn)

### A · Đại điện 2 tầng mái cong trên sàn cột (`g7uStage`) — Tâm `(0, 2)`, cao **30.0 m**, ~150 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Đế đá chân cột (decor) | `0.0 → 0.75` | `1.25 × 1.25` tại mỗi cột | Đá trang trí (gắn đáy cột, không chịu lực riêng) | `bg1` |
| Lưới cột chịu lực 4×2 | `0.0 → 12.0` | Cột `0.90 × 0.90`; 4 hàng X = `−6.9, −2.3, +2.3, +6.9`; 2 hàng Z = `−1.1, +5.1` (cách `4.6 × 6.2 m`) | `wpost` (**TRỤ CHỊU LỰC**, 1 TNT giữa 2 cột kề gãy 2 cột) | `bg1` |
| 3 tầng xà giằng ngang (`nuki`) | `3.2, 6.4, 9.6` (±0.35) | Xà xuyên suốt 4 cột theo X & 2 cột theo Z (`0.45 × 0.55`) | `wpost` nhẹ / giằng liên kết giữa cột | `bg1` |
| Sàn gỗ chìa ra trước | `12.0 → 13.0` | `15.0 × 8.0` (X `−7.5..+7.5`, Z `−2.0..+6.0`) | Sàn gỗ chịu lực | `bg1` |
| Lan can hiên tầng 1 (decor) | `13.0 → 14.1` | Chạy quanh mép sàn `15.0 × 8.0`, trụ lan can cách `1.05 m` | Decor gắn vào khối sàn | `bg1` |
| Điện tầng 1 | `13.0 → 17.2` | `12.0 × 7.0` (X `−6.0..+6.0`, Z `−1.5..+5.5`) | `wwall`/`mdW` (**KHÔNG chịu lực**; TNT lên vách chỉ bung ván) + kính cửa | `bg2` (khối rời trên sàn) |
| **Mái hiên cong tầng 1 (PA2)** | `16.6 → 19.2` | Đáy `14.4 × 9.4`, vểnh góc `16.0 × 10.6`, đỉnh `10.2 × 6.2` | `g7roofL` / decor gắn trần tầng 1 (chồng diêm lớp dưới) | `bg2` |
| Lan can ban công tầng 2 (decor) | `19.2 → 20.1` | Chạy quanh mép `10.2 × 6.2` | Decor gắn sàn tầng 2 | `bg2` |
| **Điện tầng 2 thu cấp (PA2)** | `19.2 → 23.2` | `9.6 × 5.6` (thu nhỏ 1.2 m mỗi bên so với tầng 1) | `wwall`/`mdW` + cửa sổ chấn song | `bg2` |
| Mái cong lớn tầng 2 (khối nặng) | `23.0 → 29.5` | Đáy `14.6 × 9.6`, vểnh góc `16.4 × 10.8`, nóc `6.8 × 1.6`, bờ nóc `29.8` | `g7roofL` (**MÁI NẶNG 1 KHỐI**, rơi nguyên khối đè B) | `bg2` |
| Trang trí mái (decor) | `22.8 → 30.8` | Hàng con sơn dưới mái, 4 đầu đao góc vểnh (+0.9 m), 2 chóp vàng đầu bờ nóc | Decor gắn vào `g7roofL` (xuất qua U-32) | `bg2` |

### B · Cổng tam quan gỗ 2 lớp mái (`g7uGate`) — Tâm `(8.0, −8.5)`, cao **13.0 m**, ~55 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| 8 cột cổng (4×2) | `0.0 → 5.0` | Cột `0.75 × 0.75`; X = `4.1, 6.7, 9.3, 11.9`; Z = `−11.0, −6.0` (cách `2.6 × 5.0 m`) | `wpost` (1 TNT ở 2 cột góc là đổ) | `bgB1` |
| **Mái hiên tầng 1 (PA2)** | `5.3 → 6.9` | Đáy `9.0 × 6.0`, đỉnh `6.4 × 4.2` | `g7roofL` / decor chồng diêm lớp dưới | `bgB2` |
| Gác lầu trên thu nhỏ | `6.9 → 9.5` | `6.0 × 4.0` | `wwall`/`mdW` + cửa sổ chấn song | `bgB2` |
| Mái cong đỉnh cổng | `9.5 → 12.7` | Đáy `8.2 × 5.4`, nóc `4.2 × 1.0`, chóp vàng `13.5` | `g7roofL` + đầu đao decor | `bgB2` |

## 3. Bảng màu & vật liệu (sRGB, chỉ gỗ — không xanh dương/tím mục tiêu)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Cột chịu lực, xà `nuki`, lan can | `wpost` | `#6A3626` (nâu đỏ sẫm) | Tương phản mạnh với vách sáng & nền sân cát |
| Sàn gỗ chìa | `wfloor` / `wpost` | `#A46D42` (nâu gỗ trung) | Đường phân tách rõ giữa rừng cột và thân điện |
| Vách ván điện & cổng | `wwall` / `mdW` | `#D8B07A` / `#E0BC88` (gỗ vàng mật sáng) | Dễ đọc là vách nhẹ, không chịu lực |
| Mái ngói cong (2 tầng) | `g7roofL` | `#4B6276` – `#52697D` (xám xanh ngói ấm — giảm bão hoà để không lẫn nhà bảo vệ) | Mái nặng một khối |
| Cửa sổ chấn song / kính | `glass` | `#5E7B8C` (xám kính đục, opaque) | Theo `STYLE-GUIDE.md` §5 |
| Chóp nóc trang trí | decor | `#E5B234` (vàng đồng gỗ) | Điểm nhấn silhouette |

## 4. Lưu ý dựng cho Claude (U-42)
- **Tách khối bắt buộc:** `bg2` (điện 2 tầng mái chồng diêm) đứng rời ngay trên mặt sàn `y = 13.0` của `bg1` (không hở quá 0.02 m) để khi 2 cột sau-phải (`x = 2.3` và `6.9, z = −1.1`) gãy, sàn chúi về `(+X, −Z)` và toàn bộ điện trượt xuống đè sập cổng B (khe A–B = `3.5 m`).
- **Tầm phá 1 TNT (3.8 m):** khoảng cách cột theo X là `4.6 m` (< 5 m nên 1 TNT đặt giữa ở `x = 4.6, z = −1.1` gãy cả 2 cột); khoảng cách theo Z là `6.2 m` (> 5 m nên không gãy cột hàng trước).
- **Chạm đúp L1 (`dbl: true`):** giữ bàn tay chỉ của L1 trỏ thẳng vào chân cột A (`x = 4.6, z = −1.1` hoặc cặp cột mặt trước lộ rõ), tuyệt đối không trỏ vào vách điện.
- **Không logo / chữ / tên công trình thật.** Chạy lại `python3 unity/levels-gd/occ45.py` nếu chỉnh kích thước mái hoặc cột.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | 3 tầng thị giác cực tách bạch: rừng cột nâu đỏ (12 m) → thân gỗ sáng 2 tầng mái chồng diêm → bờ nóc cong nổi bật |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Rừng cột `nuki` 3 tầng, sàn hiên có lan can đôi, 2 tầng mái ngói cong chồng diêm có đầu đao & chóp vàng |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Đủ 30 m (chặng gỗ ≥ 30 m), cổng 13 m (≥ 12 m), tỷ lệ thu cấp giữa tầng 1 và tầng 2 cân đối |
| Không phải đồ chơi / hộp xếp | **5/5** | Kiến trúc chùa/điện gỗ cổ sườn núi (`LANDMARKS.md #5`), có đế đá, con sơn, lan can, cửa chấn song |
| Ảnh game khớp bản vẽ | *Chờ U-42/U-43* | Chấm chính thức ở U-51 sau khi dựng trong Unity |
