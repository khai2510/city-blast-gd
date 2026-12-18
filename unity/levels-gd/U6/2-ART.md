# U6 · Leaning Bell (Slot 6 · L6) — Hồ sơ bản vẽ kiến trúc (U-65 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U6/1-GD-SPEC.md` (U-62 / U-76, toà đặt thẳng trên đất, vật liệu chắc, 20 TNT).
Bãi vàng: tâm `(1, −3)`, bán kính `r = 22 m` (góc xa nhất: tháp A `20.76 m`, nhà E `20.97 m` ≤ `22 m`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 16 px`, mặt bằng `1 m = 15 px`)
| File | Nội dung |
|---|---|
| `leaning-bell-concept.png` | Phối cảnh diorama 3/4 nắng sáng: tháp chuông tròn đá ngà 6 tầng vòng cột vòm nghiêng ~4° về phía dãy 4 nhà phố gạch đỏ mái ngói & mái hiên sọc, đặt thẳng trên sân lát đá |
| `leaning-bell-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 16 px`: tháp chuông nghiêng 45 m (đế đá 4 m + 6 tầng vòng cột × 6 m + phòng chuông 5 m) + dãy phố B–E (18 / 17 / 16 / 15 m) |
| `leaning-bell-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): tháp chuông tròn nghiêng nhiều vòng cột (`LANDMARKS.md #3`) + dãy phố gạch 4 nhà |
| `leaning-bell-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tháp đồng hồ gạch vuông mái chóp (`LANDMARKS.md #1`, 45 m) + dãy 4 nhà phố gạch |
| `leaning-bell-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): tháp nước gạch bát giác công nghiệp (45 m) + dãy 4 nhà kho cảng |
| `leaning-bell-plan.png` | Mặt bằng tỷ lệ `1 m = 15 px`: dãy phố chạy dọc `(1, 0, −1)/√2` vuông góc tia nhìn 45°, cung TNT đợt 1 (1–7), đợt 2 (W2), mũi tên domino A → E |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp chuông tròn nghiêng 6 tầng vòng cột đá ngà + Dãy 4 nhà phố gạch mái ngói đỏ, `20/20`).**

| Phương án | Cảm hứng `LANDMARKS.md` | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp tròn nghiêng nhiều vòng cột + 4 nhà phố gạch** | **#3 Tháp chuông tròn nghiêng nhiều vòng cột** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp đồng hồ gạch vuông mái chóp + 4 nhà phố gạch | #1 Tháp đồng hồ gạch vuông | 4 | 5 | 4 | 2 | **15/20** | So sánh |
| PA3 (`-opt3.png`) · Tháp nước gạch bát giác + 4 nhà kho cảng | Không có (công nghiệp) | 4 | 4 | 4 | 2 | **14/20** | Không chọn |

**Lý do chọn PA1:**
1. **Đọc ngay bài học "Drop the tall tower onto the row" trong < 2 giây ở 393 px:** độ nghiêng sẵn `~4°` hướng trực tiếp về phía dãy phố là dấu hiệu thị giác tự nhiên không cần chữ hướng dẫn — người chơi thấy ngay tháp muốn đổ dọc theo dãy nhà.
2. **Nhận diện công trình biểu tượng & tách biệt hoàn toàn màn kề (U-59):** dáng trụ tròn màu đá ngà sáng nhiều tầng vòm cột (`LANDMARKS.md #3`) tương phản cực mạnh với 4 khối nhà gạch đỏ trầm thấp dần; khác hẳn L5 (nông trại + silo vành cung) và L7 (xưởng dệt + 3 ống khói).
3. **Loại PA2 & PA3:** PA2 lặp mô-típ tháp đồng hồ của L3 (`Clock House`) và thiếu độ nghiêng chỉ hướng đổ; PA3 mang tính công nghiệp rời rạc, kém nhận diện ở cỡ điện thoại.

## 2. Kích thước dựng hình (mét) cho builder U-62 (theo PA1 chọn, đặt trên đất U-76)

### A · Tháp chuông tròn nghiêng (`g7uLeaningBell`) — Tâm `(−10.5, 8.5)`, cao **45.0 m**, ~140 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Đế đá chạm đất | `0.0 → 4.0` | Tròn Ø `9.2 m` (16 cạnh, đặt thẳng `y = 0`) | `bk` / `stone` (đế neo mặt đất, phá 4–6 TNT cung phía B để nghiêng đổ) | `bgA0` |
| 6 tầng vòng cột vòm | `4.0 → 40.0` | 6 tầng × `6.0 m`, Ø `8.8 → 8.4 m` (16 ván/tầng), trục nghiêng `~4°` về `(+1, −1)/√2` | `bk` (tông đá ngà `#EBE3D2`) + sàn gỗ trong + decor vòm cột & phào ngang | `bgA1..A3` (rời mỗi 2 tầng → gãy 3–4 khúc lớn) |
| Phòng chuông đỉnh & chuông | `40.0 → 45.0` | Trụ Ø `6.4 m` + mái ngói thấp + khối chuông đồng trong lòng | `bk` + khối chuông **density cao** (đập sập mái nhà B) | `bgA4` |

### B, C, D, E · Dãy 4 nhà phố gạch (`g7uRowHouse`) — Xoay `−45°` dọc `(1, −1)/√2`, cao **18 / 17 / 16 / 15 m**, ~50 khối/nhà
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao tường → mái (m) | Vật liệu & vai |
|---|---|---|---|---|
| B · Nhà phố 1 | `(−4.5, 2.5)` | `7.0 × 9.0` (khe từ A `2.5 m`) | `0 → 14.4` tường + `14.4 → 18.0` mái | `bk` (tường gạch đỏ, bond vừa) + sàn/mái gỗ `g7roofL` + mái hiên sọc (decor) |
| C · Nhà phố 2 | `(1.5, −3.5)` | `7.0 × 9.0` (khe `1.5 m`) | `0 → 13.4` tường + `13.4 → 17.0` mái | `bk` + mái ngói đỏ + viền đá góc (decor) |
| D · Nhà phố 3 | `(7.5, −9.5)` | `7.0 × 9.0` (khe `1.5 m`) | `0 → 12.4` tường + `12.4 → 16.0` mái | `bk` + mái ngói đỏ + mái hiên sọc |
| E · Nhà phố 4 | `(13.0, −15.0)` | `6.0 × 8.0` (khe `1.3 m`) | `0 → 11.4` tường + `11.4 → 15.0` mái | `bk` (gạch trầm hơn tạo nhịp màu cuối dãy) + mái ngói |

## 3. Bảng màu & vật liệu (sRGB, chặng gỗ + gạch)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Thân tháp chuông 6 tầng | `bk` (tông đá ngà) | `#EBE3D2` / phào `#CEC4B0` | Khác biệt rõ với dãy nhà gạch đỏ |
| Đế đá tháp | `stone` / `bk` | `#C6BFB2` | Đặt thẳng trên cát `y = 0` |
| Chuông đồng trên đỉnh | `bk` (nặng) / decor | `#846234` | Điểm nhấn silhouette đỉnh 40–45 m |
| Tường dãy phố B–E | `bk` / `bkw` | `#BC523A` – `#D26C4E` – `#923A2A` | Luân phiên 3 sắc độ gạch đỏ ấm để đọc từng nhà |
| Mái ngói dãy phố | `g7roofL` | `#C25C36` | Ngói đất nung sáng nổi trên nền trời |
| Mái hiên sọc & cửa sổ | decor / `glass` | Đỏ `#CE382E` + Trắng `#F6F4EE` / kính `#4A7494` | Không vật lý, bám tường tầng trệt |

## 4. Lưu ý dựng cho Claude (U-62)
- **Không tự đổ lúc đứng yên 8 s:** nếu nghiêng vật lý `4°` khiến PhysX tự trượt ở Plan, giữ collider đứng thẳng với trọng tâm lệch nhẹ + ván chân phía B mỏng/ít bond hơn, còn góc nghiêng `4°` thể hiện trên lớp vỏ hình ảnh (spec §9).
- **Khe domino 1.0–1.5 m:** mặt rộng `7 m` đặt dọc hướng dãy `(1, −1)/√2` cho khe chính xác `1.48 m` giữa B–C–D, đủ chạm dây chuyền khi đổ mà không tự va lúc Plan.
- **Kiểm khung Plan 1080×1920:** tổng dãy dài ~33 m chéo khung; nếu mép ngoài A hoặc E vượt `x ∈ [0.05, 0.95]` hoặc đỉnh 45 m vượt `y = 0.90`, hạ chiều cao A xuống `42 m` hoặc rút nhà E trước khi đổi bố cục (spec §4).
- **Tổng khối:** ~340 khối (`≤ 450`), 0 cổng chân, 0 thùng đỏ/nhà xanh, 0 chữ/logo thật.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | 1 trụ trắng ngà nghiêng cao 45 m đối lập hẳn với dãy 4 khối gạch đỏ thấp dần theo đường chéo |
| Chi tiết đặc trưng (≥ 3) | **5/5** | 6 tầng vòng cột vòm, phòng chuông lộ chuông đồng, mái ngói đỏ & mái hiên sọc cửa hiệu |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp chính 45 m (đạt chuẩn chặng gạch ≥ 45 m), dãy phố 15–18 m (≥ 15 m), bậc giảm chiều cao nhịp nhàng |
| Không phải đồ chơi / hộp xếp | **5/5** | Dáng tháp chuông Romanesque cổ điển (`LANDMARKS.md #3`) kết hợp phố buôn ven kênh giàu chi tiết |
| Ảnh game khớp bản vẽ | *Chờ U-62* | Chấm chính thức ở U-51 sau khi Claude dựng trong Unity |
