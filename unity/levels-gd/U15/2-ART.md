# U15 · Fire Hall (Slot 15 · L15 · DẠY TOÀ XANH) — Hồ sơ bản vẽ kiến trúc (U-88 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U15/1-GD-SPEC.md` (U-83 / U-76, bậc **Dạy — Toà xanh bảo vệ `keep`**, thẻ `"New: Blue Building"`, toà đặt thẳng trên đất, 24 TNT).
Bãi vàng: tâm `(0, −1)`, bán kính `r = 18 m` (góc xa nhất: `G2 (16.5, −12.0)` ≈ `17.8 m`, `K (−14.5, 12.5)` ≈ `17.6 m ≤ 18 m`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 15 px`, mặt bằng `1 m = 16 px`)
| File | Nội dung |
|---|---|
| `fire-hall-concept.png` | Phối cảnh diorama 3/4 nắng sáng: trạm cứu hoả gạch đỏ 2 tầng có 3 cửa xe vòm kem + tháp phơi vòi cao `45 m` đỉnh chuông mái slate + 2 nhà xe gạch bên phải + **Trường XANH bảo vệ (`keep`)** tách rõ ở sân trước-trái có hàng rào trắng |
| `fire-hall-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 15 px`: trạm S `12 m` + tháp phơi vòi T `45 m`, 2 nhà xe `G1–G2 13 m`, trường xanh `K 10 m` (chiếu cạnh đo tỷ lệ cao) |
| `fire-hall-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): trạm cứu hoả gạch có tháp phơi vòi + 2 nhà xe + trường xanh bảo vệ |
| `fire-hall-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tháp nước gạch trên nhà bơm + kho bơm + nhà trẻ xanh |
| `fire-hall-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): tháp đồng hồ nhà ga gạch + nhà chờ xanh |
| `fire-hall-plan.png` | Mặt bằng tỷ lệ `1 m = 16 px`: tháp T `(−8, −7)` đổ `+X` đè `G1–G2` (**AN TOÀN**, cách K ≥ 7 m) vs đổ `+Z` đè trường xanh `K (−8.5, 9)` (**OOPS!**), khe `7.5 m`, camera `45° (+X, +Z)` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Trạm cứu hoả gạch đỏ 3 cửa xe vòm + Tháp phơi vòi `45 m` + 2 nhà xe + Trường XANH `keep`, `20/20`).**

| Phương án | Kiến trúc (`RULES §4`) | Cấu trúc bài học `keep` | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Trạm cứu hoả + tháp phơi vòi + trường xanh** | **Kiến trúc cao tầng giàu kể chuyện** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp nước gạch + nhà bơm + nhà trẻ xanh | Công nghiệp | 4 | 5 | 4 | 3 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Tháp đồng hồ nhà ga + nhà chờ xanh | Trùng L11 Clock Spire | 4 | 4 | 3 | 2 | **13/20** | Không chọn |

**Lý do chọn PA1:**
1. **Tương phản màu Đỏ Gạch vs Xanh Dương (`keep`) cực sắc ở `393 px`:** trạm cứu hoả gạch đỏ sẫm `#B84232` tạo đối lập thị giác mạnh nhất có thể với ngôi trường xanh dương `#2574E8` có rào trắng phía trước — không bao giờ nhầm toà cần giữ.
2. **Đọc bài học tránh toà xanh ngay ở góc 45° (chưa mở xoay camera):** 3 cửa xe vòm kem trên mặt `+X` là dấu hiệu đặt bom hướng về dãy nhà xe `G1–G2`, trong khi mặt `+Z` nhìn thẳng xuống trường xanh `K` dạy rõ hậu quả `"OOPS!"` nếu đặt ẩu.
3. **Loại PA2 & PA3:** PA2 dáng công nghiệp kém cảm xúc "bảo vệ ngôi trường"; PA3 lặp mô-típ tháp đồng hồ với L11 `Clock Spire` trong cùng lô L11–15.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### T / S · Trạm cứu hoả & Tháp phơi vòi (`g7uFireHall`) — Tâm `(−8.0, −7.0)`, cao **45.0 m**, ~140 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Sảnh trạm 2 tầng S | `0.0 → 12.0` | `8.0 × 9.0` (đặt thẳng `y = 0`, chênh 1 m) | Lõi `g7uBkCore` 3×3 cột + vỏ gạch đỏ + **3 cửa xe vòm kem mặt `+X`**; đặt 4–5 TNT chân mặt `+X` → đổ `+X` | `bgT0` |
| Tháp phơi vòi T | `12.0 → 39.0` | `5.8 × 6.2` (mảnh, vươn thẳng từ góc/tâm trạm) | Lõi `g7uBkCore` ẩn + vỏ gạch đỏ + gờ đá kem mỗi 3 tầng + cửa sổ dọc hẹp | `bgT1..T2` |
| Ban công chuông & chóp slate | `39.0 → 45.0` | Ban công `6.4 × 6.8`, chóp cao `3.5 m` | Lan can đá kem + chuông đồng (decor) + chóp mái đá phiến `#4A586A` | `bgT3` |

### G1, G2 · Dãy 2 nhà xe gạch (`+X`) — Cao **13 m**, ~45 khối/nhà
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao (m) | Vật liệu & vai |
|---|---|---|---|---|
| G1 · Nhà xe 1 | `(5.0, −7.0)` | `8.0 × 10.0` (khe từ T = `5.0 m`) | `0 → 9.2` + mái `13.0` | Gạch đỏ + mái gỗ ngói; đích đầu tiên tháp T đổ `+X` |
| G2 · Nhà xe 2 | `(13.0, −7.5)` | `7.0 × 9.0` | `0 → 9.2` + mái `13.0` | Gạch đỏ trầm + mái gỗ ngói; đầu tháp tới / 2–3 TNT Đ2 |

### K · Trường XANH bảo vệ (`keep: true`, `+Z`) — Tâm `(−8.5, 9.0)`, cao **10 m**, ~30 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Thân trường & mái | `0.0 → 9.2` | `12.0 × 7.0` (dài theo `x`, khe từ mặt `+Z` T = `7.5 m`) | Khối `kwall` (`keep: true`) — giữ nguyên key `kwall` để `HybridCasualToy.shader` tự bật `isKeep` xanh nổi bật |
| Tháp chuông nhỏ & sân rào trắng | `9.2 → 10.5` / `0 → 1.0` | Cupola đỉnh + hàng rào trắng quanh sân | Decor không vật lý (không làm tăng % hỏng oan) |

## 3. Bảng màu & vật liệu (sRGB, chặng gỗ + gạch + keep)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Trạm S & tháp phơi vòi T | `bk` / `g7uBkCore` | `#B84232` | Gạch đỏ cổ điển tương phản cực mạnh với trường xanh |
| Vòm cửa xe & gờ tầng | `stone` / decor | `#EFE7D6` | Dẫn mắt về mặt `+X` an toàn |
| Chóp tháp & chuông | decor | `#4A586A` / `#C49A3E` | Lì, không lóa |
| Nhà xe G1–G2 | `bk` / `g7uShin` | `#C85A3E` · `#A64430` / mái `#B85634` | Đồng bộ khu trạm cứu hoả |
| Trường XANH K (`keep`) | `kwall` (`keep: true`) | `#2574E8` / mái `#184EA8` / rào `#FFFFFF` | Giữ nguyên hệ màu `keep` sẵn có của game |

## 4. Lưu ý dựng cho Claude (U-83)
- **An toàn mảnh văng (`Spall`/`Knock`):** TNT đặt trên mặt `+X` của T cách K `≥ 10 m`, và tháp T ngã `+X` cách mép K `≥ 7 m` → phải đạt **10/10 lượt thắng với `K hỏng ≤ 2 %`** (dư lề dưới `keepMax = 5 %`). Nếu mảnh rơi về `−Z/+Z` chạm K, dời K ra `z = 10.5–11.0` (vẫn trong bãi `r = 18 m`).
- **Kiểm bài sai & thẻ mở cơ chế:** 4 TNT mặt `+Z` của T → 5/5 `"OOPS!"`; thẻ `"New: Blue Building"` hiện đúng 1 lần đầu vào L15.
- **Tổng khối:** ~260 khối (`≤ 450`), 0 tên thật/logo/huy hiệu thật.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Trạm cứu hoả đỏ cao 45 m vs trường học xanh rào trắng phía trước đọc tức thì |
| Chi tiết đặc trưng (≥ 3) | **5/5** | 3 cửa xe vòm kem, tháp phơi vòi gờ kem + ban công chuông, trường xanh tháp chuông & rào trắng |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp 45 m (≥ 45 m chặng gạch), nhà xe 13 m, trường xanh 10 m không che mặt `+X` |
| Không phải đồ chơi / hộp xếp | **5/5** | Cụm trạm cứu hoả & trường học đầu thế kỷ 20 giàu kể chuyện (`RULES §4` nhánh 2) |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng trong Unity |
