# U19 · Granary Wharf (Slot 19 · L19 · Dạy Safety Net) — Hồ sơ bản vẽ kiến trúc (U-91 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U19/1-GD-SPEC.md` (U-83 / U-76 / U-23b, bậc **Dạy — Safety Net**, màn nghỉ ngắn & phê trước Boss L20, toà đặt thẳng trên đất, 22 TNT).
Bãi vàng: tâm `(0, −1)`, bán kính `r = 18 m` (kiểm toán góc xa nhất: `T (−14, −7.5)` = **`15.44 m ≤ 18 m`**, `W2 (12.5, −9)` = `14.84 m`, `K (9, 9.5)` = `13.83 m`, `W1 (4, −9)` = `8.94 m`; `0` chồng khối).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 15 px`, mặt bằng `1 m = 16 px`)
| File | Nội dung |
|---|---|
| `granary-wharf-concept.png` | Phối cảnh diorama 3/4 nắng sáng: tháp nâng hạt kho thóc cảng gạch nâu đỏ có cột cửa bốc hàng gỗ chồng dọc & mái hồi nhô gắn cần trục ròng rọc gỗ; nối tiếp 2 nhà kho gạch mái dốc/răng cưa; song song bên kia lối đi hẹp là bệnh viện XANH 2 tầng mái hiên trắng & chóp kính trắng trên nóc xanh (0 chữ thập đỏ/biểu tượng tổ chức thật) |
| `granary-wharf-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 15 px`: tháp nâng hạt T `45 m` (`0–39` thân + `39–45` mái hồi cần trục) + 2 kho `W1/W2` `15 m` + bệnh viện XANH `K` `10 m` cùng rào Safety Net `2.4 m` |
| `granary-wharf-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): tháp nâng hạt cần trục gỗ + 2 kho mái răng cưa + bệnh viện XANH (`keep`) |
| `granary-wharf-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tháp nước nhà máy bồn tròn + 2 xưởng + trạm y tế xanh (`keep`) |
| `granary-wharf-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): tháp đồng hồ chợ cá + 2 dãy chợ + trường xanh (`keep`) |
| `granary-wharf-plan.png` | Mặt bằng tỷ lệ `1 m = 16 px`: dãy `T → W1 → W2` đổ dọc `+x` (thấy ngay ở góc mở), **bệnh viện XANH `K (2, 7)` sát lối đi 3.5 m**, vẽ rõ dải **rào Safety Net (`2.4 m`) dọc mặt `−z` của K** hứng mảnh gạch văng ngang |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp nâng hạt kho thóc cảng có cần trục ròng rọc + 2 Nhà kho mái răng cưa + Bệnh viện XANH sát lối đi, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp nâng hạt + 2 kho răng cưa + bệnh viện xanh** | **Kho thóc bến cảng thế kỷ 19 (công nghiệp cao tầng rõ dáng)** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp nước nhà máy + 2 xưởng + trạm y tế xanh | Trùng dáng tháp bồn | 4 | 5 | 4 | 2 | **15/20** | So sánh |
| PA3 (`-opt3.png`) · Tháp đồng hồ chợ cá + 2 dãy chợ + trường xanh | Trùng mạnh L11 | 3 | 4 | 4 | 3 | **14/20** | Không chọn |

**Lý do chọn PA1:**
1. **Nhận diện bến cảng tức thì ở `393 px`:** mái hồi gỗ nhô có dầm cần trục & bánh xe ròng rọc ở độ cao `45 m` cùng cột cửa gỗ bốc hàng chồng dọc thân tháp tách biệt hẳn với L11 (đồng hồ) và L17 (chòi đồng).
2. **Đúng trọng tâm bài học Safety Net:** lối đi thẳng 3.5 m chạy dọc giữa dãy kho gạch giòn `W1/W2` và bệnh viện XANH `K` (`14×5 m`) giúp người chơi thấy cực rõ mảnh gạch bắn ngang dội ngược lại từ hàng rào Safety Net ngay ở góc mở màn (không cần xoay).
3. **Loại PA2 & PA3:** PA2 bồn nước dễ trùng nhịp với các màn công nghiệp bồn chứa về sau; PA3 tháp đồng hồ lặp lại L11 `Clock Spire`.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### T · Tháp nâng hạt (`g7uGranaryTower`) — Tâm `(−10.0, −3.0)`, cao **45.0 m**, ~110 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Tầng trệt mở & thân gạch | `0.0 → 39.0` | `8.0 × 9.0` (đặt thẳng `y = 0`) | Tầng trệt mở 3×3 trụ (`openSkin`, `stiff-tip`, `n = 1`, `pierTnt = 4`), lõi gạch ẩn `g7uGrCore` + vỏ gạch nâu đỏ + hàng cửa gỗ bốc hàng chồng dọc mặt `+z`/`+x` | `bgT0..T2` |
| Mái hồi gỗ & cần trục ròng rọc | `39.0 → 45.0` | Mái hồi nhô `1.2 m` + dầm gỗ & bánh ròng rọc | Nhóm bond riêng rơi đập qua `W1/W2` | `bgT3` |

### W1, W2 · Hai nhà kho gạch giòn (`g7uBrickHouse` mái răng cưa) — Cao **15.0 m**, ~55 khối/kho
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao tường → mái (m) | Vật liệu & vai |
|---|---|---|---|---|
| W1 · Kho cảng 1 | `(0.0, −4.0)` | `8.0 × 10.0` (khe từ T = `2.0 m`) | `0 → 12.0` tường + `12.0 → 15.0` mái răng cưa | Gạch giòn (`shatter` thấp ~3.5 → nhiều `sim.frags` văng ngang về phía K), mái gỗ + giếng trời decor |
| W2 · Kho cảng 2 | `(9.0, −4.5)` | `7.0 × 9.0` (khe từ W1 = `1.5 m`) | `0 → 12.0` tường + `12.0 → 15.0` mái răng cưa | Gạch giòn, T đè hoặc dọn 3 TNT đợt 2 |

### K · Bệnh viện XANH bảo vệ (`keep`) — Tâm `(2.0, 7.0)`, cao **10.0 m**, ~45 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Bệnh viện 2 tầng xanh ngọc | `0.0 → 8.2` tường + `8.2 → 10.0` gờ mái | `14.0 × 5.0` (khe lối đi từ W1 = `3.5 m`, từ W2 = `4.5 m`) | `keep` (`keepMax = 0.05`, `keep.name = "the hospital"`), mái hiên trắng + chóp sáng trắng (có thể gắn decor dấu cộng trắng trên nóc xanh; 0 chữ, 0 chữ thập đỏ/biểu tượng tổ chức thật) |

## 3. Bảng màu & vật liệu (sRGB, chặng gạch + gỗ)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Thân tháp nâng hạt T | `bk` / `g7uGrCore` | `#A64B38` | Gạch cảng nâu đỏ ấm, lõi vỡ ra mảnh gạch đỏ |
| Cửa bốc hàng & cần trục T | `wd` / decor | `#6E4427` / ròng rọc `#D9A84E` | Gỗ mộc nổi bật trên nền gạch |
| Kho cảng W1 / W2 & mái | `bk` / `g7uShin` | `#C86648` · `#BD5D40` / mái `#7A5034` + giếng `#8CC4DE` | Tách hai sắc gạch sáng–trầm |
| Bệnh viện XANH bảo vệ K | `keep` (`isKeep`) | Giữ nguyên shader xanh `isKeep` + hiên & chữ thập `#FFFFFF` | Tuyệt đối dùng chữ thập TRẮNG trên nền xanh |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-83)
- **Kiểm toán bãi & khe:** `Pad (0, −1) r = 18 m` — `T = 15.44 m`, `W2 = 14.84 m`, `K = 13.83 m`, `W1 = 8.94 m` (0 vi phạm bãi, 0 chồng khối; khe `T–W1 = 2.0 m`, `W1–W2 = 1.5 m`, `W1–K = 3.5 m`).
- **Tách sạch bài học:** `T` (`x = −14..−6`) nằm lệch trái hẳn khỏi `K` (`x = −5..9`), nên đổ `+z` không đè `K`; rào `Game.NetUp` dựng dọc mặt `−z` của `K` hướng về `(0, −1)` đón đúng luồng mảnh văng từ `W1/W2`.
- **Phần nhìn của rào Safety Net (`§8`):** Spec ghi nhận `Game.NetUp` hiện mới dựng `BoxCollider` (`2.4 × 0.3 m`) — khi dựng L19, Gemini sẽ kiểm tra và bổ sung phần nhìn lưới chắn (`CityBackdrop`/`Fx`) để người chơi thấy tận mắt mảnh gạch dội vào lưới!

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Tháp hạt cần trục 45 m + 2 kho răng cưa + bệnh viện XANH chữ thập trắng cực kỳ rõ vai |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Cần trục gỗ & ròng rọc mái hồi, cột cửa bốc hàng dọc thân, bệnh viện xanh mái hiên trắng & chữ thập trắng |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | T 45 m (≥ 45 m chặng gạch), W1/W2 15 m, K 10 m |
| Không phải đồ chơi / hộp xếp | **5/5** | Cụm kho thóc bến cảng thế kỷ 19 giàu chất công nghiệp, 0 biểu tượng tổ chức thật |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng trong Unity |
