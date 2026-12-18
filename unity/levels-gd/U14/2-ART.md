# U14 · Dome Opera (Slot 14 · L14 · KHÓ) — Hồ sơ bản vẽ kiến trúc (U-88 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U14/1-GD-SPEC.md` (U-83 / U-76, bậc **Khó H**, toà đặt thẳng trên đất, vật liệu chắc, 26 TNT — khó ở kết cấu, không bóp bom).
Bãi vàng: tâm `(0, −1)`, bán kính `r = 18 m` (góc xa nhất: `W2 (16.0, −9.0)` ≈ `17.9 m ≤ 18 m`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 15 px`, mặt bằng `1 m = 16 px`)
| File | Nội dung |
|---|---|
| `dome-opera-concept.png` | Phối cảnh diorama 3/4 nắng sáng: nhà hát opera đối xứng gạch kem vàng, sảnh hàng cột đôi mặt tiền, tầng trống tròn 8 trụ đỡ mái vòm xanh đồng có sườn & đèn lồng đỉnh + 2 cánh mái mansard slate |
| `dome-opera-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 15 px`: khối vòm V `46 m` (`0–18` 8 trụ dày + `18–30` tầng trống + `30–42` vòm xanh đồng + `42–46` đèn lồng), sảnh cột F `18 m`, 2 cánh W1/W2 `16 m` |
| `dome-opera-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): nhà hát mặt tiền hàng cột + vòm xanh đồng + 2 cánh mansard (`LANDMARKS.md #10`) |
| `dome-opera-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): toà nghị viện vòm trắng trên tầng trống 2 lớp + 2 cánh dài liền khối |
| `dome-opera-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): nhà thờ vòm ngói Phục hưng + 2 tháp chuông trước |
| `dome-opera-plan.png` | Mặt bằng tỷ lệ `1 m = 16 px`: khối vòm V `(0, −6)` đổ `+Z` đè sảnh F `(0, 5)`, khe F–W lộ 2 trụ góc trước của V, 2 cánh W1/W2 `(±12.5, −3)`, TNT đợt 1/2, bãi `r = 18 m` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Nhà hát opera mặt tiền hàng cột đôi + Vòm xanh đồng 46 m + 2 cánh mansard slate, `20/20`).**

| Phương án | Cảm hứng `LANDMARKS.md` | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Nhà hát hàng cột + vòm đồng xanh + 2 cánh** | **#10 Nhà hát opera kiểu Pháp thuộc** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Toà nghị viện vòm trắng + 2 cánh dài | Biến thể cổ điển | 4 | 4 | 4 | 3 | **15/20** | So sánh |
| PA3 (`-opt3.png`) · Nhà thờ vòm ngói + 2 tháp chuông trước | Biến thể nhà thờ | 3 | 5 | 4 | 2 | **14/20** | Không chọn |

**Lý do chọn PA1:**
1. **Thiết kế bẫy thị giác & bài học màn Khó xuất sắc:** hàng cột đôi trắng ở sảnh F (`18 m`) cực bắt mắt nhưng chỉ đáng ~15 % điểm; người chơi tinh ý sẽ luồn bom qua khe `F–W2` dồn `8 TNT` vào 2 trụ dày cùng phía dưới mái vòm xanh đồng (`46 m`) để vòm đổ `+Z` nghiền nát cả sảnh F.
2. **Tương phản màu đọc ngay ở `393 px` (kể cả dưới vignette tím màn Khó):** mái vòm đồng xanh ngọc `#52A088` + 2 mái mansard đá phiến `#4A586A` nổi bật hoàn toàn trên thân gạch kem vàng `#DEC89E`.
3. **Loại PA2 & PA3:** PA2 hai cánh trắng liền khối khó tách ranh giới trụ vòm vs cánh ở `393 px`; PA3 hai tháp chuông cao `27 m` phía trước che khuất góc nhìn 45° vào trụ vòm.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### V · Khối tầng trống & Mái vòm xanh đồng (`g7uDomeOpera`) — Tâm `(0.0, −6.0)`, cao **46.0 m**, ~150 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| 8 trụ vòm gạch dày | `0.0 → 18.0` | Vòng chữ nhật `13.0 × 14.0` (chênh 1 m, đặt thẳng `y = 0`) | Gạch dày **hp ×1.3** (~4 TNT/trụ; mất 2 trụ cùng phía = 8 TNT mới nghiêng vòm) | `bgV0` |
| Tầng trống tròn (drum) | `18.0 → 30.0` | Đường kính `Ø 13.0 m` (16 cạnh) | Lõi `g7uBkCore` ẩn + vỏ gạch kem & cửa sổ vòm cao | `bgV1` |
| Mái vòm đồng xanh + đèn lồng | `30.0 → 46.0` | Vòm `Ø 13.0 m` (`30–42`) + đèn lồng (`42–46`) | Nhóm bond riêng **density ×1.5** (khối nặng nhất màn; rơi nguyên khối, vỡ khi đập đất; Ball 1 cú chỉ lắc `< 60 %`) | `bgV2` (nặng) |

### F, W1, W2 · Sảnh hàng cột & 2 cánh mansard — Cao **18 / 16 / 16 m**, ~70 + 2×50 khối
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao (m) | Vật liệu & vai |
|---|---|---|---|---|
| F · Sảnh hàng cột | `(0.0, 5.0)` | `18.0 × 7.0` (dài theo `x`, 10 cột đôi mặt tiền) | `0 → 14.5` + trán tường/lan can `18.0` | Cột gạch trát mảnh `1.2 m` (hp thường, chỉ ~15 % tổng điểm); đích cho vòm V đổ `+Z` đè |
| W1 · Cánh trái | `(−12.5, −3.0)` | `7.0 × 12.0` | `0 → 11.5` tường + `11.5 → 16.0` mansard | Gạch kem + mái gỗ mansard slate + cửa sổ mắt bò (3 TNT đổ) |
| W2 · Cánh phải | `(12.5, −3.0)` | `7.0 × 12.0` | `0 → 11.5` tường + `11.5 → 16.0` mansard | Đối xứng W1 (3 TNT đợt 2 hoặc bị vòm V đè nếu đổ `+X`) |

## 3. Bảng màu & vật liệu (sRGB, chặng gỗ + gạch)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Mái vòm đồng xanh & đèn lồng | `bk` nặng / decor | `#52A088` / sườn `#2A6150` | Đọc ngay mục tiêu chính trên vignette tím Hard |
| Tầng trống & thân gạch kem | `bk` / `g7uBkCore` | `#E4CFA6` / `#DEC89E` | Ấm, tương phản mạnh với vòm xanh |
| 8 trụ vòm dày (dưới vòm) | `bk` (hp ×1.3) | `#C8A674` | Hơi sẫm hơn mặt tiền F để gợi ý độ chắc |
| Hàng cột đôi & lan can F | `stone` / `bk` | `#FAF6EE` / `#EFE6D2` | Mảnh, sáng, rõ là mặt tiền trang trí |
| Mái mansard W1/W2 | `g7uRoof` / decor | `#4A586A` (lì, `spec 0.04`) | Có cửa sổ tròn mắt bò viền kem `#EAE2D0` |

## 4. Lưu ý dựng cho Claude (U-83)
- **Kiểm độ khó đúng dải H (30–50 %, nhắm 45–50 %):** giữ kho `26 TNT` (không bóp bom). Nếu bot thường > 50 % → nâng hp 8 trụ vòm; < 30 % → giảm nhẹ hp 2 trụ góc trước.
- **Khe `F–W2` lộ trụ `V`:** bảo đảm `occ45` lộ `≥ 2/4` trụ mặt `+Z` của V và `100 %` trụ mặt `+X` để người chơi đặt bom chính xác mà không cần xoay camera (L14 chưa mở xoay).
- **Tổng khối:** ~320 khối (`≤ 450`), 0 keep/barrels, 0 tên thật/logo.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Khối vòm xanh đồng lớn ở giữa + hàng cột trắng trước + 2 cánh mái xám đối xứng rất rõ |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Hàng cột đôi + lan can tầng 2, mái vòm xanh đồng có sườn & đèn lồng, mái mansard cửa mắt bò |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Vòm 46 m (≥ 45 m chặng gạch), sảnh 18 m, 2 cánh 16 m |
| Không phải đồ chơi / hộp xếp | **5/5** | Nhà hát opera cổ điển đối xứng (`LANDMARKS.md #10`) |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng trong Unity |
