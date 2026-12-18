# U7 · Mill Chimneys (Slot 7 · L7 · Nghỉ) — Hồ sơ bản vẽ kiến trúc (U-65 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U7/1-GD-SPEC.md` (U-62 / U-76, toà đặt thẳng trên đất, bậc Nghỉ 24 TNT trước màn Khó L8).
Bãi vàng: tâm `(0, −4)`, bán kính `r = 22 m` (hiệu chỉnh S1/S2 lên `(±15.5, −8.5)` để góc xa nhất `21.24 m ≤ 22 m` và khe từ xưởng M = `1.0 m`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 16 px`, mặt bằng `1 m = 15 px`)
| File | Nội dung |
|---|---|
| `mill-chimneys-concept.png` | Phối cảnh diorama 3/4 nắng sáng: 3 ống khói gạch tròn thắt dần có vành sẫm đứng phía trước xưởng dệt gạch mái răng cưa kính-gỗ có tháp nước gỗ trên mái, hai lán gỗ hai bên |
| `mill-chimneys-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 16 px`: 3 ống khói K1/K2/K3 (42 / 38 / 34 m), xưởng dệt M (16 m + tháp nước 6 m), 2 lán gỗ S1/S2 (12 m) |
| `mill-chimneys-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): xưởng dệt mái răng cưa + 3 ống khói tròn thắt dần + 2 lán gỗ |
| `mill-chimneys-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): nhà máy điện gạch 4 ống khói thẳng hàng ven sông (42 m) |
| `mill-chimneys-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): lò gạch vòng vòm bậc thang (16 m) + 2 ống khói (42 / 36 m) |
| `mill-chimneys-plan.png` | Mặt bằng tỷ lệ `1 m = 15 px`: bố cục chữ L mở về phía camera (+Z), 15 điểm TNT mẫu (kho 24), mũi tên 3 ống khói đổ vào xưởng & hướng phụ sang 2 lán |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Xưởng dệt gạch mái răng cưa + 3 ống khói tròn bậc thang 42/38/34 m + 2 lán gỗ, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Xưởng dệt mái răng cưa + 3 ống khói + 2 lán gỗ** | Xưởng dệt công nghiệp gạch lịch sử (kiến trúc cao tầng rõ) | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Nhà máy điện gạch 4 ống khói thẳng hàng | Nhà máy điện 4 ống khói ven sông (biểu tượng) | 3 | 5 | 5 | 3 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Lò gạch vòng vòm bậc thang + 2 ống khói | Lò gạch công nghiệp cổ | 4 | 4 | 4 | 3 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Giải quyết triệt để lỗi che khuất `occ45` của L7 cũ & làm rõ bài học "nhắm ống khói":** đặt 3 ống khói đứng trước xưởng (`z = +2..+3.5`) theo độ cao bậc thang `42 / 38 / 34 m` giúp chân cả 3 ống khói và mặt trước xưởng lộ 100 % ở góc 45°; ngược lại PA2 xếp 4 ống khói thẳng hàng làm che nhau dọc tia nhìn 45°.
2. **Cực "đã tay" cho màn Nghỉ 24 TNT trước màn Khó L8:** 3 cây ống khói gãy thành 6–7 khúc gạch tròn đập nối nhau xuống 5 nhịp mái răng cưa kính-gỗ và tháp nước mái, xen kẽ hai lán gỗ sập giòn hai bên (nhiều mục tiêu nổ hơn hẳn PA3 chỉ có 2 ống khói).
3. **Đọc vật liệu tách bạch ở 393 px:** gạch đỏ ống khói + vành sẫm, kính xanh xám mái răng cưa và gỗ vàng ấm của 2 lán S1/S2 tạo 3 lớp chất liệu rõ ràng.

## 2. Kích thước dựng hình (mét) cho builder U-62 (theo PA1 chọn, đặt trên đất U-76)

### K1, K2, K3 · 3 ống khói gạch tròn thắt dần (`g7uChimney`) — Cao **42 / 38 / 34 m**, ~35 khối/ống
| Ống khói | Tâm `(x, z)` | Đường kính đáy → đỉnh (m) | Cao (m) | Cấu trúc & vai |
|---|---|---|---|---|
| K1 | `(−8.0, +2.0)` | Đế bát giác Ø `4.4 m` (`0–4 m`), thân Ø `4.0 → 2.8 m` | **42.0** | `bk`, tách khúc rời mỗi `6 m` (#1), vành gạch sẫm đỉnh `1.6 m`; 2 TNT mặt sau đổ vào M hoặc chéo sang S1 |
| K2 | `(+1.0, +3.5)` | Đế Ø `4.2 m`, thân Ø `3.8 → 2.6 m` | **38.0** | `bk`, tách khúc rời mỗi `6 m`, không bond khúc đỉnh; 2 TNT mặt sau đổ thẳng vào giữa xưởng M |
| K3 | `(+10.0, +2.0)` | Đế Ø `4.0 m`, thân Ø `3.6 → 2.4 m` | **34.0** | `bk`, tách khúc rời mỗi `6 m`; 2 TNT mặt sau đổ vào M hoặc chéo sang S2 |

### M · Xưởng dệt mái răng cưa (`g7uTextileMill`) — Tâm `(0, −6)`, cao **16.0 m** (+ tháp nước **22.0 m**), ~160 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Thân xưởng gạch 2 tầng | `0.0 → 12.2` | `22.0 × 9.0` (X `−11..+11`, Z `−10.5..−1.5`) | `bk` (tường gạch bond vừa) + khung sàn gỗ + cửa sổ vòm | `bgM1` (chia 3 khoang để 1 ống khói đè sập 1/3) |
| Mái răng cưa 5 nhịp | `12.2 → 16.0` | 5 nhịp rộng `4.4 m`/nhịp, mặt dốc kính hướng bắc (`−Z`) | `g7roofL` (gỗ) + `glass` (mỏng/decor để giữ perf) | `bgM2` |
| Tháp nước gỗ trên mái | `15.5 → 22.0` | Khung chân ngắn `3 m` + bồn gỗ trụ Ø `3.2 m` tại `(0, −6)` | `wpost` + `wwall` + chóp gỗ (khối rời rơi đẹp khi M sập) | `bgM3` |

### S1, S2 · Hai lán gỗ phụ (`g7uWoodShed`) — Tâm `(−15.5, −8.5)` & `(+15.5, −8.5)`*, cao **12.0 m**, ~40 khối/lán
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Vách ván & khung gỗ | `0.0 → 8.5` | `7.0 × 10.0` (khe từ M = `1.0 m`) | `wwall` / `wpost` (sập giòn bằng 2–3 TNT hoặc bị K1/K3 đè) |
| Mái dốc gỗ | `8.5 → 12.0` | Đáy `7.6 × 10.6`, đỉnh `12.0 m` | `g7roofL` (ván lợp nâu sẫm) |

## 3. Bảng màu & vật liệu (sRGB, chặng gỗ + gạch)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| 3 ống khói gạch | `bk` | `#BC523A` / đế `#923A2A` / vành đỉnh `#4A586A` | Vành gạch sẫm trên đỉnh đọc rõ ở 393 px |
| Tường xưởng dệt M | `bk` / `bkw` | `#D26C4E` + viền đá góc `#EBE3D2` | Sáng hơn ống khói một tông để tách lớp trước–sau |
| Mái răng cưa (gỗ + kính) | `g7roofL` / `glass` | Gỗ `#B07A4A` · kính `#76A4C2` | Nhịp răng cưa nhận diện ngay xưởng dệt |
| Lán gỗ S1, S2 & tháp nước | `wwall` / `wpost` | Vách `#D6A872` / mái `#805430` | Vật liệu gỗ mềm tương phản khối gạch đỏ |

## 4. Lưu ý dựng cho Claude (U-62)
- **Hiệu chỉnh toạ độ S1/S2 cho cổng bãi B1 (`r = 22 m`, tâm `(0, −4)`):** trong `1-GD-SPEC.md` §4 ghi S1 `(−15, −12)` và S2 `(15, −13)`, nhưng góc sau-ngoài `(18.5, −18)` cách tâm `(0, −4)` tới `23.2 m > 22 m`! Bản vẽ mặt bằng đã hiệu chỉnh nhẹ lên **`S1 (−15.5, −8.5)`** và **`S2 (+15.5, −8.5)`**: góc xa nhất `(19.0, −13.5)` cách `(0, −4)` = **`21.24 m ≤ 22 m`**, giữ khe sạch `1.0 m` với xưởng M và vẫn trong tầm quét chéo của K1/K3.
- **Khung Plan 1080×1920:** nếu đỉnh K1 `42 m` chạm `y > 0.90`, hạ đồng đều bộ 3 xuống `38 / 34 / 30 m` (spec §4).
- **Nhịp nổ dây chuyền:** 3 ống khói đặt cách nhau `0.2 s` theo thứ tự đặt TNT tạo sóng nổ nối tiếp cực phê; tổng ~345 khối (`≤ 450`), 0 thùng đỏ, 0 nhà xanh.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | 3 cột gạch đỏ cao vút hình bậc thang trước mặt xưởng răng cưa và 2 lán gỗ vàng cực rõ nét |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Vành gạch sẫm đỉnh ống khói + đế bát giác, mái răng cưa 5 nhịp kính-gỗ, tháp nước gỗ trên mái |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Ống khói 42/38/34 m (tương xứng bậc Nghỉ chặng gạch), xưởng 16+6 m, lán 12 m phân tầng rõ |
| Không phải đồ chơi / hộp xếp | **5/5** | Tổ hợp xưởng dệt công nghiệp thế kỷ 19 giàu kiến trúc, cửa vòm, đường lát đá |
| Ảnh game khớp bản vẽ | *Chờ U-62* | Chấm chính thức ở U-51 sau khi Claude dựng trong Unity |
