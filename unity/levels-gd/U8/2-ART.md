# U8 · Star Fort (Slot 8 · L8 · KHÓ) — Hồ sơ bản vẽ kiến trúc (U-65 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U8/1-GD-SPEC.md` (U-62 / U-76, màn Khó đầu tiên, độ khó nằm ở gạch cứng cần dồn bom, không bóp bom: 22 TNT).
Bãi vàng: tâm `(0, −2)`, bán kính `r = 21 m` (thành vuông cạnh `24 m` xoay `20°` → mép ngoài tháp góc `19.97 m ≤ 21 m`).

## 1. Bộ ảnh bản vẽ (tỷ lệ chuẩn `1 m = 16 px` cho cả mặt đứng & mặt bằng)
| File | Nội dung |
|---|---|
| `star-fort-concept.png` | Phối cảnh diorama 3/4 nắng sáng: pháo đài gạch vuông xoay góc với 4 tường thành răng cưa, 4 tháp góc tròn mái nón ngói đỏ và tháp giữ trung tâm cao 45 m có đá góc kem & cờ cam nhỏ |
| `star-fort-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 16 px`: tháp giữ trung tâm T (45 m) + 4 tháp góc tròn C1–C4 (22 m) + tường răng cưa W1–W4 (12 m, tường trước hạ 10 m lộ chân T) |
| `star-fort-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): pháo đài gạch vuông 4 tháp góc tròn + tháp giữ trung tâm (`LANDMARKS.md #9`) |
| `star-fort-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): thành hình sao 5 cánh góc nhọn (12 m) + tháp giữ giữa (45 m) |
| `star-fort-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): lâu đài trên đồi Trung Âu 2 tháp + cổng thành (45 m) |
| `star-fort-plan.png` | Mặt bằng tỷ lệ `1 m = 16 px`: hình vuông cạnh 24 m xoay `20°` quanh `(0, −2)`, cụm dồn 4× TNT đợt 1 vào C1/C2/T, đợt 2 (4W2) vào C3/C4, hướng đổ vào sân |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Pháo đài gạch vuông xoay 20° gồm 4 tháp góc tròn mái nón + Tháp giữ trung tâm 45 m, `20/20`).**

| Phương án | Cảm hứng `LANDMARKS.md` | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Pháo đài vuông 4 tháp góc + tháp giữ 45 m** | **#9 Pháo đài / thành cổ có tường dày & tháp góc** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Thành hình sao 5 cánh + tháp giữ 45 m | #9 Thành hình sao | 3 | 5 | 5 | 3 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Lâu đài 2 tháp + cổng thành Trung Âu | Lâu đài Trung Âu | 3 | 4 | 4 | 4 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Phục vụ trực tiếp bài học màn Khó "stack TNT on one corner tower":** 4 tháp canh góc tròn mái nón ngói nổi bật rõ rệt ở 4 góc thành, mời gọi người chơi dồn 4 quả TNT vào 1 tháp góc để bẻ nó đổ vào sân đập tháp giữ T (trái ngược với tường răng cưa dài dễ "bẫy" người chơi rải bom đều).
2. **Sạch che khuất `occ45` & nằm gọn trong bãi `r = 21 m`:** xoay hình vuông `20°` (tránh `0°` và `45°` theo bài học U-46) giúp không tháp góc sau nào nằm thẳng sau tháp góc trước; đồng thời giữ tổng số khối `~340` (`≤ 450`), vượt trội PA2 (5 cánh tự che chân sau và đội số khối).
3. **Uy lực thị giác xứng tầm màn Khó đầu tiên (U-59):** tháp giữ 45 m cao gấp đôi tháp góc 22 m, tương phản rõ với tường 10–12 m; không bị trùng kiểu ít tháp như PA3.

## 2. Kích thước dựng hình (mét) cho builder U-62 (theo PA1 chọn, đặt trên đất U-76)

### T · Tháp giữ trung tâm (`g7uFortKeep`) — Tâm `(0, −2)`, xoay `20°`, cao **45.0 m**, ~120 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Thân tháp gạch chịu lực | `0.0 → 34.0` | `8.0 × 10.0` (chữ nhật chênh 2 m, tránh trùng tia 45°) | **`bk` (hp nâng `u70`)** + đá góc kem (decor) + cổng gỗ vòm tầng trệt | `bgT1` (1 mình cần 6–8 TNT; bị tháp góc đè cần 2–4 TNT) |
| Bờ đá châu mai (machicolation) | `34.0 → 36.5` | Nhô ra `9.0 × 11.0`, răng cưa đá kem | `stone` / `bk` + sàn gỗ trong | `bgT2` |
| Mái chóp ngói + cờ trơn | `36.5 → 45.0` | Chóp tứ giác ngói đỏ `8.8 × 10.8 → đỉnh 45.0 m`, cờ cam trơn `47 m` | `g7roofL` (nặng để đổ đè tường sau) + decor cờ không logo | `bgT2` |

### C1–C4 · 4 tháp canh góc tròn (`g7uCornerTower`) — 4 góc vuông cạnh `24 m` xoay `20°`, cao **22.0 m**, ~30 khối/tháp
| Phần | `y0 → y1` (m) | Kích thước (m) | Vật liệu & vai |
|---|---|---|---|
| Thân trụ gạch tròn | `0.0 → 17.0` | Trụ 12–16 cạnh Ø `6.0 m`, đặt thẳng `y = 0` | **`bk` (hp nâng `u70`)**: cần **4 TNT dồn 1 tháp** mới gãy (2 quả chỉ sứt); tường ngoài đỡ phía ngoài nên gãy đổ vào trong sân |
| Vành đá & mái nón ngói | `17.0 → 22.0` | Vành đá Ø `6.5 m` + mái nón ngói Ø `6.8 m → 22.0 m` | `g7roofL` + `stone` |

### W1–W4 · 4 tường thành răng cưa (`g7uCurtainWall`) — Nối giữa C1–C4, cao **10.0 m (trước) / 12.0 m (sau & bên)**, ~25 khối/đoạn
| Phần | `y0 → y1` (m) | Kích thước (m) | Vật liệu & vai |
|---|---|---|---|
| Tường thành gạch dày | `0.0 → 10.0` (W trước) / `0.0 → 12.0` (W2–W4) | Dày `2.0 m`, dài `~18 m` giữa 2 tháp góc | **`bk` hp cao** (mỗi đoạn ~6 % điểm, cần 3–4 TNT nếu tự phá → bẫy rải bom) |
| Răng cưa châu mai (decor) | `+0.0 → +1.2` trên đỉnh tường | Khối răng cưa đều mỗi `1.4 m` | Decor gắn đỉnh tường (không cản chạm chân T) |

## 3. Bảng màu & vật liệu (sRGB, chặng gạch thuần + mái ngói/gỗ)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Thân tháp giữ T & 4 tháp góc | `bk` / `bkw` | `#BC523A` | Gạch đất nung chắc chắn (`tx-brick`) |
| Tường thành răng cưa W1–W4 | `bk` (tông sẫm hơn) | `#923A2A` | Tách biệt rõ 4 tháp góc sáng hơn và tháp giữ |
| Viền đá góc & bờ châu mai T | `stone` / decor | `#EBE3D2` / `#C6BFB2` | Tạo khung kiến trúc rõ nét ở 393 px |
| Mái nón tháp góc & chóp T | `g7roofL` | `#C25C36` | Ngói đỏ ấm đồng bộ |
| Cổng vòm gỗ & cờ trơn | `wpost` / decor | Gỗ `#805430` · cờ cam `#F26A1B` | Cờ tam giác trơn, tuyệt đối không huy hiệu thật |

## 4. Lưu ý dựng cho Claude (U-62)
- **Cạnh thành `24 m` (thay vì `26 m`) để đạt cứng cổng bãi B1 (`r = 21 m`):** với cạnh `24 m`, tâm tháp góc cách `(0, −2)` là `12√2 = 16.97 m`, cộng bán kính tháp `3.0 m` = **`19.97 m ≤ 21 m`** (cạnh `26 m` sẽ ra `21.38 m > 21 m`, đúng lưu ý spec §4).
- **Lộ chân tháp giữ T ở góc mở màn:** hạ tường trước `W1` xuống `10 m` (có cổng vòm giữa) giúp tia nhìn 45° thấy `≥ 3/4` chân T và `100 %` chân C1/C2.
- **Hiệu chỉnh sức phá gạch cho bậc Khó (H):** đảm bảo rải đều 22 TNT (2–3 quả mỗi đoạn tường/tháp) chỉ đạt `55–80 %` (`< 85 %`), còn dồn `4 TNT` vào C1 + `4 TNT` vào C2 + `4 TNT` chân trước T (đợt 1) rồi `7–8 TNT` C3/C4 (đợt 2) đạt `≥ 9/10` thắng (`85–90 %` TNT dùng), bot thường `30–50 %` (nhắm `45–50 %`).

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Khối pháo đài vuông đối xứng, 4 chóp nón tháp góc và tháp giữ 45 m vượt trội ở tâm cực dễ đọc |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Tường răng cưa châu mai, 4 tháp góc tròn mái nón, tháp giữ đá góc + cổng vòm + chóp mái cờ cam |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp giữ 45 m (≥ 45 m), tháp góc 22 m (≥ 15 m), tường 10–12 m phân 3 cấp chiều cao rất uy thế |
| Không phải đồ chơi / hộp xếp | **5/5** | Dáng thành cổ / pháo đài lịch sử (`LANDMARKS.md #9`), có chiều sâu sân trong & lớp tường dày |
| Ảnh game khớp bản vẽ | *Chờ U-62* | Chấm chính thức ở U-51 sau khi Claude dựng trong Unity |
