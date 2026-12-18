# U9 · Wedge Tower (Slot 9 · L9 · Nghỉ / Dạy Wrecking Ball) — Hồ sơ bản vẽ kiến trúc (U-65 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U9/1-GD-SPEC.md` (U-62 / U-76, màn Nghỉ dạy Wrecking Ball sau màn Khó L8: 20 TNT + 1 Wrecking Ball, xoá `rules.hit7` cũ).
Bãi vàng: tâm `(−2, −5)`, bán kính `r = 20 m` (toà W + 2 nhà phụ P1/P2 nằm gọn trong pad; kiểm đầu W rơi không văng ngoài pad).

## 1. Bộ ảnh bản vẽ (tỷ lệ chuẩn `1 m = 16 px` cho cả mặt đứng & mặt bằng)
| File | Nội dung |
|---|---|
| `wedge-tower-concept.png` | Phối cảnh diorama 3/4 nắng sáng: toà văn phòng "bàn là" tam giác mũi nhọn bo tròn cao 12 tầng gạch-đá kem, phào ngang mỗi 3 tầng, đỉnh mái vòm nặng nhô ra, hai nhà phố gạch đỏ thấp ở hai bên đuôi |
| `wedge-tower-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 16 px`: toà mũi nhọn W (45 m, mạch khối rời tầng 9 ở `y = 31.5 m`, đầu nặng tầng 10–12 + vòm mái) + 2 nhà phụ P1, P2 (16 m) + hướng vung Ball |
| `wedge-tower-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): toà "bàn là" tam giác mũi nhọn (`LANDMARKS.md #4`) + 2 nhà phố gạch |
| `wedge-tower-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tháp cầu cảng 2 khối nối nhịp trên cao (`LANDMARKS.md #7`, 45 m) |
| `wedge-tower-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): khách sạn gạch nhiều tầng chữ L có tháp đồng hồ góc (45 m) |
| `wedge-tower-plan.png` | Mặt bằng tỷ lệ `1 m = 16 px`: mũi tam giác W hướng `(+X, +Z)` về camera, vị trí Ball đập đầu về sau-trái (P1), 10 điểm TNT mẫu, 2 nhà phụ P1 `(−13, −6)` & P2 `(6, −13)` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Toà văn phòng "bàn là" tam giác mũi nhọn 45 m có đầu nặng tầng 10–12 + 2 nhà phố gạch 16 m, `20/20`).**

| Phương án | Cảm hứng `LANDMARKS.md` | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Toà "bàn là" tam giác mũi nhọn + 2 nhà phố** | **#4 Toà văn phòng tam giác mũi nhọn góc phố** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp cầu cảng 2 khối nối nhịp trên cao | #7 Tháp đôi nối cầu | 4 | 5 | 5 | 2 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Khách sạn chữ L có tháp đồng hồ góc | Khách sạn gạch cổ điển | 3 | 5 | 4 | 3 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Mời gọi cú đập Wrecking Ball trực quan nhất:** phần đầu tầng 10–12 phình phào đá kem đậm và đội mái vòm nặng nổi bật trên mạch khối rời tầng 9 (`y = 31.5 m`) tạo đúng mục tiêu "heavy top" của câu bài học `"Swing the Ball at the heavy top."`.
2. **Dáng kiến trúc biểu tượng cực kỳ dễ nhận ở 393 px (U-59):** mặt bằng tam giác với mũi nhọn bo tròn hướng thẳng về góc camera 45° (`+X, +Z`) phô trọn cả hai mặt tiền dài dày cửa sổ và 3 đường phào ngang; khác hẳn L8 (pháo đài) và L10 (tháp đôi nối cầu).
3. **Loại PA2 & PA3:** PA2 trùng hoàn toàn biểu tượng `LANDMARKS.md #7` đã dành cho L10 Twin Bridge; PA3 dạng khối chữ L thấp rộng, thiếu đỉnh nặng tách biệt để dạy Ball.

## 2. Kích thước dựng hình (mét) cho builder U-62 (theo PA1 chọn, đặt trên đất U-76)

### W · Toà văn phòng mũi nhọn (`g7uWedgeTower`) — Tâm `(0, 0)`, cao **45.0 m**, ~200 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Đế & tầng trệt lối vào vòm | `0.0 → 4.5` | Tam giác cạnh đáy `14.0 m` (phía sau), dài `18.0 m`, mũi bo tròn hướng `(+1, +1)/√2` | `bk` / `stone` (đặt thẳng `y = 0`, cửa vòm ở mũi nhọn; 6–8 TNT chân mũi & 2 đuôi hạ thân) | `bgW1` |
| Thân chính (tầng 2–9) | `4.5 → 31.5` | 8 tầng × `3.375 m`, giữ nguyên mặt bằng tam giác, phào đá kem ở tầng 3, 6, 9 | `bk` (gạch cam-đỏ ấm) + sàn gỗ + cửa sổ dày đều (kính xanh xám) | `bgW1` |
| **Mạch khối rời tầng 9** | `31.5` | Đường tách khối ngang toàn mặt bằng (`#1`, không bond chặt lên tầng 10) | Cho phép cú đập Wrecking Ball bẻ gọn mảng đầu bay sang P1 | tách `bgW1` / `bgW2` |
| **Đầu toà nặng (tầng 10–12 + vòm)** | `31.5 → 45.0` | Tầng 10–12 (`31.5 → 40.5 m`) + phào đá nhô `+0.8 m` (`40.5 → 42.2 m`) + mái mansard & vòm đồng (`42.2 → 45.0 m`) | **`bk` density ×2** (khối nặng rơi đè sập P1 không cần bom) + mái `g7roofL` | `bgW2` |

### P1, P2 · Hai nhà phố gạch phụ (`g7uTownhouse`) — Cao **16.0 m**, ~50 khối/nhà
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao tường → mái (m) | Vật liệu & vai |
|---|---|---|---|---|
| P1 · Nhà phụ trái | `(−13.0, −6.0)` | `8.0 × 10.0` | `0 → 12.2` tường + `12.2 → 16.0` mái | `bk` + viền đá + mái gỗ `g7roofL` (đón đầu nặng W khi Ball đập về sau-trái) |
| P2 · Nhà phụ phải | `(+6.0, −13.0)` | `8.0 × 10.0` | `0 → 12.2` tường + `12.2 → 16.0` mái | `bk` + viền đá + mái gỗ `g7roofL` (3 TNT mặt trước hoặc đón thân W) |

## 3. Bảng màu & vật liệu (sRGB, chặng gỗ + gạch)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Mặt tường gạch toà W | `bk` / `bkw` | `#D26C4E` | Sắc gạch vàng-đỏ sáng lịch sử đầu TK 20 |
| Mũi bo tròn, tầng trệt & 4 phào ngang | `stone` / `bk` | `#EBE3D2` | Nhấn mạnh nhịp 3 tầng & tách rõ đầu nặng tầng 10–12 |
| Mái mansard & vòm đỉnh nặng | `g7roofL` / decor | Xám đá `#4A586A` + vòm đồng `#846234` | Đọc ra độ "nặng" của chóp toà ngay ở 393 px |
| Tường nhà phụ P1, P2 | `bk` | `#BC523A` + mái gỗ `#B07A4A` | Tông đậm hơn W để làm nổi khối mũi nhọn chính |
| Hàng cửa sổ dày | `glass` | `#76A4C2` / mũi `#4A7494` | Tạo tỷ lệ 12 tầng thực thụ, không giống khối đồ chơi |

## 4. Lưu ý dựng cho Claude (U-62)
- **Kiểm tầm quét Wrecking Ball trên Unity (spec §8):** xác minh ở góc mở màn người chơi chạm/kéo Ball bắn trúng được tầng 10–12 (`y = 32–42 m`, hỗ trợ chạm R9). Nếu tầm quét Ball thấp hơn → hạ mạch khối rời xuống tầng 7 (`y = 24.5 m`) mà không đổi dáng ngoài.
- **Cổng bãi vàng B1 cho mảnh rơi:** chỉnh khối lượng & lực bật của `bgW2` để đầu toà rơi đè trúng P1 `(−13, −6)` và nằm lại trong pad `(−2, −5), r = 20 m`, không bay văng ra ngoài pad. Lưu ý góc ngoài P1 `(−17, −11)` cách tâm `(−2, −5)` = `16.15 m`, góc ngoài P2 `(10, −18)` = `17.69 m` (đều gọn trong `r = 20 m`).
- **Xoá `rules.hit7` cũ & không ép Ball:** L9 là màn Nghỉ sau màn Khó L8; đảm bảo chỉ dùng TNT (không bấm Ball) vẫn thắng trong số đợt cho phép, còn dùng Ball + 10–14 TNT thì sập dây chuyền `≥ 70–90 %` ngay đợt 1.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Hình nêm mũi nhọn hướng camera + phào kem 3 tầng + đầu nặng đội vòm mái cực kỳ bắt mắt |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Mũi nhọn bo tròn có cửa vòm, lưới cửa sổ 12 tầng + phào ngang mỗi 3 tầng, đầu nặng mansard/vòm nhô ra |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Toà chính 45 m (12 tầng đúng tỷ lệ thực), 2 nhà phố 16 m hai bên tôn vóc dáng chọc trời |
| Không phải đồ chơi / hộp xếp | **5/5** | Công trình biểu tượng đầu TK 20 (`LANDMARKS.md #4`), tỷ lệ cửa sổ & phào đá sắc sảo |
| Ảnh game khớp bản vẽ | *Chờ U-62* | Chấm chính thức ở U-51 sau khi Claude dựng trong Unity |
