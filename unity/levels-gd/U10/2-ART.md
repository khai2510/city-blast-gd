# U10 · Twin Bridge (Slot 10 · L10 · Dạy Nhiều Đợt) — Hồ sơ bản vẽ kiến trúc (U-65 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U10/1-GD-SPEC.md` (U-62 / U-76, Khai chốt 17/12: màn Dạy Nhiều Đợt nổ với thẻ `"Blast again!"`, 26 TNT / 3 waves).
Bãi vàng: tâm `(0, −3)`, bán kính `r = 21 m` (góc xa nhất: chợ M `(14, 6.5)` = `16.92 m`, tháp T2 `(11, −13.5)` = `15.21 m` ≤ `21 m`).

## 1. Bộ ảnh bản vẽ (tỷ lệ chuẩn `1 m = 16 px` cho cả mặt đứng & mặt bằng)
| File | Nội dung |
|---|---|
| `twin-bridge-concept.png` | Phối cảnh diorama 3/4 nắng sáng: hai tháp đôi gạch vuông mái chóp nối bằng cầu kính-gỗ trên cao đứng ngay sau dãy chợ vòm gạch dài có mái hiên sọc chắn tầng trệt |
| `twin-bridge-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 16 px`: tháp đôi T1/T2 (45 m), cầu kính-gỗ B (`y = 28–32 m`), dãy chợ vòm gạch M (14 m) che kín chân `0–10 m` ở đợt 1 |
| `twin-bridge-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): tháp đôi gạch mái chóp nối cầu (`LANDMARKS.md #7`) + chợ vòm gạch chắn trước |
| `twin-bridge-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): cổng thành 2 tháp tròn (45 m) + tường thành lá chắn (14 m) |
| `twin-bridge-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): nhà ga 2 tháp đồng hồ (45 m) + mái hiên sân ga hở khung (14 m) |
| `twin-bridge-plan.png` | Mặt bằng tỷ lệ `1 m = 16 px`: chợ M `(1, 3)` chắn trực diện tia nhìn 45° trước T1 `(−7, −7)` & T2 `(7, −9)`, 8 TNT đợt 1 (cam), 10 TNT đợt 2 (W2 xanh), hướng đổ chụm gãy cầu B |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp đôi gạch vuông mái chóp nối cầu kính-gỗ tầng 8 + Dãy chợ vòm gạch chắn trước, `20/20`).**

| Phương án | Cảm hứng `LANDMARKS.md` | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp đôi nối cầu + chợ vòm gạch** | **#7 Tháp đôi nối cầu trên cao** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Cổng thành 2 tháp tròn + tường chắn | #9 Cổng thành cổ | 4 | 5 | 4 | 3 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Nhà ga 2 tháp đồng hồ + mái hiên sân ga | Nhà ga cổ điển | 3 | 4 | 4 | 4 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Dạy bài học "Clear the front, then blast again" không cần đoán:** dãy chợ vòm gạch đặc cao `14 m` dài `26 m` chắn trọn `0–10 m` mặt trước hai tháp đôi → người chơi nhìn là hiểu ngay phải san phẳng chợ ở đợt 1 (sập 40–50 % cực đã mắt) để lộ chân tháp đôi cho đợt 2 (vượt trội PA3 mái sân ga hở dễ chạm lọt bom đợt 1).
2. **Khoảnh khắc "phê" bậc nhất lô L6–L10:** đợt 2 đặt bom vào hai chân đối diện bên trong khiến hai toà tháp 45 m đổ chụm vào nhau, bẻ gập đôi nhịp cầu kính-gỗ ở độ cao 30 m rơi ầm xuống đống gạch chợ.
3. **Đa dạng chủ đề đô thị so với L8–L9 (U-59):** PA1 là tổ hợp tháp đôi thương mại + chợ vòm (`LANDMARKS.md #7`), tách biệt hẳn với pháo đài quân sự của L8 Star Fort (lý do loại PA2).

## 2. Kích thước dựng hình (mét) cho builder U-62 (theo PA1 chọn, đặt trên đất U-76)

### M · Dãy chợ vòm gạch (`g7uMarketHall`) — Tâm `(1.0, 3.0)`, cao **14.0 m**, ~80 khối (Lá chắn đợt 1)
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Hành lang vòm gạch 7 nhịp | `0.0 → 10.5` | `26.0 × 7.0` (X `−12..+14`, Z `−0.5..+6.5`), đặt thẳng `y = 0` | `bk` (tường/vòm gạch, bond vừa: 6–8 TNT san phẳng trọn ~35–45 % điểm) + mái hiên sọc (decor) | `bgM` |
| Mái gỗ dài dốc | `10.5 → 14.0` | Đáy `27.0 × 7.8`, sống mái `14.0 m` | `g7roofL` (gỗ ván ấm) | `bgM` |

### T1, T2 · Tháp đôi gạch mái chóp (`g7uTwinTower`) — Cao **45.0 m**, ~110 khối/tháp (Đích đợt 2)
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Tầng & chiều cao (m) | Vật liệu & vai |
|---|---|---|---|---|
| T1 · Tháp trái | `(−7.0, −7.0)` | `8.0 × 9.0` | Thân gạch `0 → 37.0 m` + phào kem `37.6 m` + mái chóp nhọn `37.6 → 45.0 m` | `bk` + sàn gỗ + đá góc kem; đợt 2: 5 TNT chân trong (`+X`) → đổ về `+X` |
| T2 · Tháp phải | `(+7.0, −9.0)` | `8.0 × 9.0` | Thân gạch `0 → 37.0 m` + phào kem `37.6 m` + mái chóp nhọn `37.6 → 45.0 m` | `bk` + sàn gỗ + đá góc kem; đợt 2: 5 TNT chân trong (`−X`) → đổ về `−X` |

### B · Cầu nối kính–gỗ tầng 8 (`g7uSkyBridge`) — Giữa T1 & T2, cao **28.0 → 32.0 m**, ~20 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Nhịp cầu kín & dầm đỡ | `28.0 → 32.0` | Dài `6.0 m` (X `−3..+3`) × rộng `4.0 m` (Z `−10..−6`) | `wpost`/`wwall` (khung gỗ nhẹ) + `glass` (hàng cửa sổ 2 mặt) — liên kết bond giữa T1 và T2; T1 đổ kéo gãy giữa, 2 tháp đổ chụm làm cầu gập đôi |

## 3. Bảng màu & vật liệu (sRGB, chặng gỗ + gạch + kính nhẹ)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Thân tháp đôi T1, T2 | `bk` / `bkw` | `#BC523A` + đá góc `#EBE3D2` | Gạch đỏ trầm chắc chắn, nổi trên bầu trời |
| Mái chóp nhọn T1, T2 | `g7roofL` | `#4A586A` (ngói đá phiến xám xanh) | Tương phản mạnh với gạch đỏ & kính cầu |
| Cầu nối kính–gỗ B | `wpost` + `glass` | Khung `#B07A4A` · kính `#76A4C2` | Đọc rõ dải ngang giữa 2 tháp ở 393 px |
| Chợ vòm gạch M (lá chắn) | `bk` (tông sáng hơn) | `#D26C4E` + mái gỗ `#B07A4A` + hiên sọc `#CE382E`/`#F6F4EE` | Sáng hơn tháp đôi để tách rõ tiền cảnh (đợt 1) vs hậu cảnh (đợt 2) |

## 4. Lưu ý dựng cho Claude (U-62)
- **Kiểm chống thắng 1 đợt & hỗ trợ chạm R9 (`22 pt`):** đặt hết 26 TNT vào chợ M ở đợt 1 bắt buộc phải `< 85 %` (cổng #3 trong spec §7). Kiểm tra thực tế trong Unity xem R9 có bắt nhầm vào chân T1/T2 qua khe hở chợ không; nếu có → nâng chợ M lên `16 m` hoặc khép kín vòm mặt sau chợ (spec §8).
- **Luật `occ45` hai thời điểm:** ở góc Plan, chân T1/T2 bị chợ M che **là chủ ý**; sau khi chợ M sập (cuối đợt 1), `occ45` phải xác nhận lộ `≥ 3/4` chân cả T1 và T2.
- **Kích hoạt thẻ `"Blast again!"`:** xác nhận màn 10 là nơi đầu tiên hiện thẻ dạy nhiều đợt sau đợt 1 (`waves = 3`, mẫu 8 + 11 = 19 / 26 TNT = `73 %`).
- **Tổng khối:** ~320 khối (`≤ 450`), mọi toà ngồi trực tiếp `y = 0`, 0 thùng đỏ, 0 nhà xanh.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Hình chữ H khổng lồ của tháp đôi nối cầu phía sau dãy chợ vòm mái sọc tạo bố cục 2 lớp cực rõ |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Cầu nối kín kính–gỗ ở tầng 8 có thanh chống, hai mái chóp nhọn viền đá kem, 7 nhịp vòm chợ có hiên sọc |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Hai tháp đôi 45 m (≥ 45 m), cầu cao 28–32 m, chợ 14 m phân tầng tiền cảnh – hậu cảnh chuẩn xác |
| Không phải đồ chơi / hộp xếp | **5/5** | Dáng tháp đôi nối cầu đầu TK 20 (`LANDMARKS.md #7`) kết hợp nhà chợ vòm châu Âu giàu chi tiết |
| Ảnh game khớp bản vẽ | *Chờ U-62* | Chấm chính thức ở U-51 sau khi Claude dựng trong Unity |
