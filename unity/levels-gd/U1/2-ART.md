# U1 · Pillar Stage (Slot 1 · L1) — Hồ sơ bản vẽ kiến trúc (U-41)

Nguồn spec: `unity/levels-gd/U1/1-GD-SPEC.md` (đã cập nhật U-46) · Kiểm che khuất: `unity/levels-gd/occ45.py` (lộ **8/8** cột A ở cả hai dấu 45°, góc xa nhất **16.99 m** ≤ 17.7 m).

## 1. Bộ ảnh bản vẽ (tỷ lệ chuẩn `1 m = 22 px`)
| File | Nội dung |
|---|---|
| `pillar-stage-concept.png` | Phối cảnh diorama 3/4 nắng sáng: đại điện gỗ 2 tầng trên rừng cột nâu đỏ + mái ngói xám xanh cong vút, cổng lầu gỗ sau-phải |
| `pillar-stage-elevation.png` | Mặt đứng tỷ lệ `1 m = 22 px`: lưới cao 0–35 m, kích thước từng tầng, nhãn vai trò (`wpost`, `floor`, `wwall`, `g7roofL`, `decor`), bảng vai trò |
| `pillar-stage-plan.png` | Mặt bằng tỷ lệ `1 m = 22 px`: hệ toạ độ Web/U-12a (`+X` phải, `+Z` camera), lưới cột 4×2 lệch (`4.6 × 6.2 m`), TNT mẫu, mũi tên hướng đổ A → B |

## 2. Kích thước dựng hình (mét) cho builder U-42

### A · Đại điện trên sàn cột (`g7uStage`) — Tâm `(0, 2)`, cao **30.0 m**, ~140 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Đế đá chân cột (decor) | `0.0 → 0.7` | `1.1 × 1.1` tại mỗi cột | Đá trang trí (gắn đáy cột, không chịu lực riêng) | `bg1` |
| Lưới cột chịu lực 4×2 | `0.0 → 12.0` | Cột `0.85 × 0.85`; 4 hàng X = `−6.9, −2.3, +2.3, +6.9`; 2 hàng Z = `−1.1, +5.1` (cách `4.6 × 6.2 m`) | `wpost` (**TRỤ CHỊU LỰC**, 1 TNT giữa 2 cột kề gãy 2 cột) | `bg1` |
| 3 tầng xà giằng ngang (`nuki`) | `3.2, 6.4, 9.6` (±0.35) | Xà xuyên suốt 4 cột theo X & 2 cột theo Z (`0.45 × 0.55`) | `wpost` nhẹ / giằng liên kết giữa cột | `bg1` |
| Sàn gỗ chìa ra trước | `12.0 → 13.0` | `15.0 × 8.0` (X `−7.5..+7.5`, Z `−2.0..+6.0`) | Sàn gỗ chịu lực | `bg1` |
| Lan can hiên (decor) | `13.0 → 14.1` | Chạy quanh mép sàn `15.0 × 8.0`, trụ lan can cách `1.5 m` | Decor gắn vào khối sàn | `bg1` |
| Điện tầng 1 | `13.0 → 18.0` | `12.0 × 7.0` (X `−6.0..+6.0`, Z `−1.5..+5.5`) | `wwall`/`mdW` (**KHÔNG chịu lực**; TNT lên vách chỉ bung ván) + kính cửa | `bg2` (khối rời trên sàn) |
| Gờ phân tầng & hiên giữa | `17.6 → 18.4` | `12.8 × 7.8` | Decor gắn khung sàn tầng 2 | `bg2` |
| Điện tầng 2 | `18.0 → 23.0` | `12.0 × 7.0` | `wwall`/`mdW` + cửa sổ chấn song | `bg2` |
| Mái cong lớn (khối nặng) | `23.0 → 30.0` | Đáy `15.0 × 10.0`, nóc `7.2 × 1.6` ở `y = 29.4`, bờ nóc `30.0` | `g7roofL` (**MÁI NẶNG 1 KHỐI**, rơi nguyên khối đè B) | `bg2` |
| Trang trí mái (decor) | `22.6 → 30.6` | 4 đầu đao góc vểnh (+0.8 m), hàng con sơn dưới mái, 2 chóp đầu bờ nóc | Decor gắn vào `g7roofL` (xuất qua U-32) | `bg2` |

### B · Cổng lầu gỗ (`g7uGate`) — Tâm `(8.0, −8.5)`, cao **13.0 m**, ~50 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| 8 cột cổng (4×2) | `0.0 → 5.0` | Cột `0.7 × 0.7`; X = `4.1, 6.7, 9.3, 11.9`; Z = `−11.0, −6.0` (cách `2.6 × 5.0 m`) | `wpost` (1 TNT ở 2 cột góc là đổ) | `bgB1` |
| Thân lầu trên | `5.0 → 9.0` | `8.0 × 5.0` | `wwall`/`mdW` + cửa sổ chấn song | `bgB2` |
| Mái cong cổng | `9.0 → 13.0` | Đáy `9.0 × 6.0`, nóc `5.2 × 1.0` | `g7roofL` + đầu đao decor | `bgB2` |

## 3. Bảng màu & vật liệu (sRGB, chỉ gỗ — không xanh dương/tím mục tiêu)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Cột chịu lực, xà `nuki`, lan can | `wpost` | `#6A3626` (nâu đỏ sẫm) | Tương phản mạnh với vách sáng & nền sân cát |
| Sàn gỗ chìa | `wfloor` / `wpost` | `#A26C42` (nâu gỗ trung) | Đường phân tách rõ giữa rừng cột và thân điện |
| Vách ván điện & cổng | `wwall` / `mdW` | `#D8B07A` (gỗ vàng mật sáng) | Dễ đọc là vách nhẹ, không chịu lực |
| Mái ngói cong | `g7roofL` | `#566C80` (xám xanh ngói ấm — giảm bão hoà để không lẫn nhà bảo vệ) | Mái nặng một khối |
| Cửa sổ chấn song / kính | `glass` | `#688494` (xám kính đục, opaque) | Theo `STYLE-GUIDE.md` §5 |
| Chóp nóc trang trí | decor | `#E5B234` (vàng đồng gỗ) | Điểm nhấn silhouette |

## 4. Lưu ý dựng cho Claude (U-42)
- **Tách khối bắt buộc:** `bg2` (điện 2 tầng + mái) đứng rời ngay trên mặt sàn `y = 13.0` của `bg1` (không hở quá 0.02 m) để khi 2 cột sau-phải (`x = 2.3` và `6.9, z = −1.1`) gãy, sàn chúi về `(+X, −Z)` và toàn bộ điện trượt xuống đè sập cổng B (khe A–B = `3.5 m`).
- **Tầm phá 1 TNT (3.8 m):** khoảng cách cột theo X là `4.6 m` (< 5 m nên 1 TNT đặt giữa ở `x = 4.6, z = −1.1` gãy cả 2 cột); khoảng cách theo Z là `6.2 m` (> 5 m nên không gãy cột hàng trước).
- **Chạm đúp L1 (`dbl: true`):** giữ bàn tay chỉ của L1 trỏ thẳng vào chân cột A (`x = 4.6, z = −1.1` hoặc cặp cột mặt trước lộ rõ), tuyệt đối không trỏ vào vách điện.
- **Không logo / chữ / tên công trình thật.** Chạy lại `python3 unity/levels-gd/occ45.py` nếu chỉnh kích thước mái hoặc cột.
