# U16 · Terminus Hotel (Slot 16 · L16) — Hồ sơ bản vẽ kiến trúc (U-91 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U16/1-GD-SPEC.md` (U-83 / U-76, bậc **Dạy — Xoay camera**, toà đặt thẳng trên đất, vật liệu chắc, 22 TNT).
Bãi vàng: tâm `(0, −1)`, bán kính `r = 18 m` (kiểm toán góc xa nhất: `B (−13, 10)` = **`17.03 m ≤ 18 m`**, `S (−12, −12)` = `16.28 m`, `T (9, 10.5)` = `14.60 m`; `0` chồng khối).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 15 px`, mặt bằng `1 m = 16 px`)
| File | Nội dung |
|---|---|
| `terminus-hotel-concept.png` | Phối cảnh diorama 3/4 nắng sáng: khách sạn ga gạch đỏ thời Victoria 9 tầng viền đá kem, đồng hồ nhỏ mặt tiền, mái mansard slate có cửa sổ mái & chóp góc; phía sau là sảnh ga dài mái vòm cong kính-sắt có cửa hồi nửa tròn; bên trái là nhà chờ mái ngói; phía trước là quảng trường lát đá trống |
| `terminus-hotel-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 15 px`: khách sạn T `45 m` (`0–38` thân + `38–45` mansard nặng) + sảnh ga S `14/17 m` + nhà chờ B `15 m` |
| `terminus-hotel-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): khách sạn ga gạch đỏ thời Victoria + sảnh ga mái vòm phía sau + nhà chờ |
| `terminus-hotel-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): toà bưu điện trung tâm vòm đồng xanh + nhà phân loại thư mái răng cưa + bưu cục |
| `terminus-hotel-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): khách sạn bến tàu gạch vàng chòi đèn + kho hải quan + nhà kiểm soát |
| `terminus-hotel-plan.png` | Mặt bằng tỷ lệ `1 m = 16 px`: ghi rõ **mặt khuất `−z` là hướng đúng (cần xoay ¼ vòng `+X,+Z → +X,−Z`)**, 4 TNT mặt `z−` của T → ngửa đè S (`−2, −8`), bài sai `+z` đổ ra quảng trường trống |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Khách sạn ga gạch đỏ thời Victoria mái mansard slate + Sảnh ga mái vòm cong phía sau + Nhà chờ, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Khách sạn ga Victoria + sảnh ga mái vòm + nhà chờ** | **Khách sạn nhà ga gạch đỏ cổ điển (cao tầng rõ dáng)** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Bưu điện trung tâm vòm đồng + nhà phân loại | Dễ trùng vòm đồng L14 | 4 | 5 | 4 | 2 | **15/20** | So sánh |
| PA3 (`-opt3.png`) · Khách sạn bến tàu + kho hải quan | Dễ nhầm hải đăng L4 | 3 | 4 | 4 | 3 | **14/20** | Không chọn |

**Lý do chọn PA1:**
1. **Nhận diện tức thì ở `393 px` (RULES §4):** hình khối khách sạn gạch đỏ 9 tầng đội mái mansard xanh đá phiến + 2 chóp góc đứng chắn trước mái vòm cong rộng 20 m của nhà ga kể ngay câu chuyện "có cả nhà ga nằm sau lưng" mà không cần chữ.
2. **Dẫn dắt bài học xoay camera tự nhiên:** mặt tiền `+z` của khách sạn mở ra quảng trường trống hoàn toàn, trong khi hai đầu mái vòm cong sảnh ga `S` (`20 m`) ló ra hai bên thân khách sạn (`8 m`) ở góc mở màn (`≥ 50 %` chiều ngang lộ), thôi thúc người chơi vuốt xoay ¼ vòng ra sau.
3. **Loại PA2 & PA3:** PA2 dùng vòm đồng xanh dễ trùng nhịp thị giác với L14 `Dome Opera` và L17 `Brewery Yard`; PA3 tông vàng + chòi đỉnh nhọn giống hải đăng L4 và kho sau thiếu nét đặc trưng.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### T · Khách sạn ga (`g7uTerminusHotel`) — Tâm `(5.0, 6.0)`, cao **45.0 m**, ~115 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Tầng trệt mở & thân 9 tầng | `0.0 → 38.0` | `8.0 × 9.0` (đặt thẳng `y = 0`) | Tầng trệt mở 3×3 trụ (`openSkin`, `stiff-tip`, `n = 1`, `pierTnt = 4`), lõi gạch ẩn `g7uThCore` + vỏ gạch đỏ `bk` + trụ góc đá kem + cửa sổ vòm viền kem + đồng hồ nhỏ mặt `+z` | `bgT0..T2` |
| Mái mansard slate nặng | `38.0 → 45.0` | Đáy `8.2 × 9.2`, đỉnh thu `6.4 × 7.4` | Nhóm bond riêng **nặng** (rơi xa đập vỡ mái vòm S) + cửa sổ mái (dormer) + 2 chóp góc slate (decor) | `bgT3` (rời riêng) |

### S · Sảnh ga mái vòm (`g7uTrainShed`) — Tâm `(−2.0, −8.0)`, cao **14.0 m** (mái vòm tới **17.0 m**), ~90 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Tường & hàng trụ sảnh ga | `0.0 → 14.0` | `20.0 × 8.0` (dài theo trục X, khe từ T = `5.5 m`) | Hàng trụ gạch `stiff-tip`: T ngửa `−z` đè thì sập trọn; tự đứng cần 3–4 TNT |
| Mái vòm cong & cửa hồi nửa tròn | `14.0 → 17.0` | Rộng `20.0 m`, vòm cung cao `3.0 m` | Decor kính-sắt trên khung gạch (**không dùng kính vật lý** — kính ra mắt sau) |

### B · Nhà chờ (`g7uBrickHouse`) — Tâm `(−9.0, 5.0)`, cao **15.0 m**, ~45 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Thân gạch & mái ngói | `0.0 → 11.5` tường + `11.5 → 15.0` mái | `8.0 × 10.0` (khe từ T = `6.0 m`, từ S = `4.0 m`) | `weak-tip` (`pierTnt = 3`), đợt 2 dọn bằng 3 TNT 1 góc |

## 3. Bảng màu & vật liệu (sRGB, chặng gạch + gỗ)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Thân khách sạn T | `bk` / `g7uThCore` | `#B84434` | Gạch đỏ Victoria ấm, lõi vỡ ra mảnh gạch đỏ |
| Trụ góc, phào & viền cửa | `stone` / decor | `#EFE7D6` | Đá kem sạch, tách khối rõ ở 393 px |
| Mái mansard & chóp góc T | `g7uThHead` / decor | `#465466` / `#364252` (lì) | Khử lóa bạc, tương phản rõ với gạch đỏ |
| Sảnh ga S & cửa vòm kính | `bk` / decor | `#C86648` / kính `#8CC4DE` | Khung sắt vòm `#5B6E82` |
| Nhà chờ B & mái ngói | `bk` / `g7uShin` | `#D88460` / ngói `#C25634` | Gạch sáng hơn T để phân lớp độ sâu |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-83)
- **Kiểm toán bãi & khe:** `Pad (0, −1) r = 18 m` — `B = 17.03 m`, `S = 16.28 m`, `T = 14.60 m` (0 vi phạm bãi, 0 chồng khối; khe `T–S = 5.5 m`, `T–B = 6.0 m`, `S–B = 4.0 m`).
- **Mặt khuất & xoay góc:** Ở góc mở `+X,+Z`, `S` lộ `≥ 50 %` chiều ngang sau `T`; sau khi xoay ¼ vòng sang `+X,−Z`, mặt `z−` của `T` lộ `100 %` để đặt 4 TNT.
- **Vòm cửa `kd cyl`:** Lưu ý xoay sẵn góc `90°` trong `g7u.js` cho các vòm cửa sổ trên tường T/S (tránh lỗi đĩa nằm ngang như L03–L15).
- **Phụ thuộc logic:** Cần `U-92` để hiện thẻ khoảnh khắc `"Swipe to turn"` lần đầu vào L16 và `U-93` để `BotBench` đo được 4 góc xoay.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Khách sạn gạch đỏ mansard 45 m nổi bật trước sảnh ga mái vòm cong 20 m |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Mái mansard + cửa sổ mái & 2 chóp góc, cửa sổ vòm viền kem + đồng hồ nhỏ, mái vòm ga cong cửa hồi nửa tròn |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | T cao 45 m (đạt chuẩn ≥ 45 m chặng gạch), S 14/17 m, B 15 m |
| Không phải đồ chơi / hộp xếp | **5/5** | Cụm nhà ga Victoria cổ điển có câu chuyện không gian trước/sau rõ ràng |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng trong Unity |
