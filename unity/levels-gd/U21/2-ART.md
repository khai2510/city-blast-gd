# U21 · Pilotis Tower (Slot 21 · L21) — Hồ sơ bản vẽ kiến trúc (U-83 lô L21–25 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U21/1-GD-SPEC.md` (U-83 lô 4, bậc **Dạy bê tông**, đồng thời là màn nghỉ ngay sau Boss L20; toà đặt trên đất, vật liệu mới **bê tông** + gạch, 22 TNT, thẻ `NEW: CONCRETE`).
Bãi vàng: tâm `(0, −1)`, bán kính `r = 18 m` (kiểm toán góc xa nhất: `P (−11.5, +7)` = **`14.01 m ≤ 18 m`**, `M (+12.0, −10.0)` = **`15.00 m ≤ 18 m`**; `0` chồng khối, khe `P–M = 4.5 m`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 12 px`, mặt bằng `1 m = 16 px`)
| File | Nội dung |
|---|---|
| `pilotis-tower-concept.png` | Phối cảnh diorama 3/4 nắng sáng: tháp văn phòng phiến bê tông xám sáng 60 m đứng trên 2 hàng × 3 cột trần pilotis mở tầng trệt, mặt tiền lưới lam chắn nắng brise-soleil sâu lộ kính xanh, mái có khối kỹ thuật cong cánh buồm + lan can; bên phải qua khe sân lát đá là chợ gạch mái vòm gỗ–kính 15 m. Không tên thật/logo |
| `pilotis-tower-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 12 px`: tháp Pilotis `P` `60.0 m` (`0–7.0 m` 2×3 cột bê tông trần + `7.0–58.2 m` 16 tầng lưới lam + `58.2–60.0 m` lan can & khối kỹ thuật cong) + chợ gạch mái vòm `M` `15.0 m` |
| `pilotis-tower-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): văn phòng phiến bê tông trên pilotis + chợ gạch mái vòm gỗ–kính |
| `pilotis-tower-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): khách sạn bê tông trên cột chữ V + dãy cửa hàng gạch mái bằng |
| `pilotis-tower-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): toà hành chính lưới lam cột 2 tầng (12 m) + nhà ga xe buýt bê tông–gạch |
| `pilotis-tower-plan.png` | Mặt bằng tỷ lệ `1 m = 16 px`: lưới cột `2×3` (`x = −11/−3`, `z = −5.5/0/+5.5`), hướng đổ đúng **`+x → M`** (2 cột đích lộ sạch 100 % ở góc mở 45° `+X,+Z`), bẫy **`+z → quảng trường trống`** (`~50 %`), khe `4.5 m`, kiểm toán bãi `r = 18 m` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Văn phòng phiến bê tông 60 m trên 2×3 cột trần pilotis có lưới lam sâu & khối mái cong cánh buồm + Chợ gạch mái vòm gỗ–kính 15 m, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Văn phòng phiến trên pilotis + chợ mái vòm** | **Kiến trúc hiện đại giữa thế kỷ 20 (phiến bê tông cột trần + mái kỹ thuật cong dễ nhận diện, không tên thật)** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Khách sạn bê tông trên cột chữ V + dãy cửa hàng | Hiện đại nghỉ dưỡng | 4 | 4 | 4 | 4 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Toà hành chính cột 2 tầng + nhà ga xe buýt | Công sở thực dụng | 4 | 4 | 4 | 3 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Đọc bài học bê tông trong 1 giây ở `393 px`:** tầng trệt mở cao `7.0 m` đặt khối phiến `60 m` lên 6 cột bê tông vuông to (`1.4 × 1.4 m`), tách biệt hoàn toàn với mọi toà gạch/gỗ của L1–L20 — người chơi nhìn là muốn đặt TNT vào 2 cột trước, gặp cột sứt/nứt sau 1 TNT và tự hiểu phải dồn 2 TNT/cột.
2. **Tương phản vật liệu mới (bê tông) vs vật liệu cũ (gạch) sắc nét:** phiến bê tông xám sáng (`#CFCBC2`) + kính xanh sâu đứng cạnh chợ gạch đỏ ấm mái vòm gỗ–kính (`#BD553B`), không bị loãng màu như PA3 (nhà ga xe buýt xám bê tông).
3. **Silhouette đỉnh nổi bật & kết cấu vững trên PhysX:** khối kỹ thuật cong cánh buồm + lan can trên mái (`58.2–60.0 m`) tránh dáng hộp phẳng của PA3, trong khi cột thẳng `7.0 m` giữ tâm–tâm `5.5 m` chuẩn xác hơn cột chữ V xoè chéo của PA2 và ít võng sàn chuyển hơn cột `12 m` của PA3.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn)

### P · Tháp văn phòng Pilotis (`g7uPilotis`) — Tâm `(−7.0, 0.0)`, cao **60.0 m**, ~200–280 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Ghi chú kết cấu |
|---|---|---|---|---|
| 6 cột bê tông trần (pilotis) | `0.0 → 7.0` | `2` hàng × `3` cột, mỗi cột `1.4 × 1.4` m tại `x = −11, −3`, `z = −5.5, 0, +5.5` | `concrete`, `stiff-tip`, **`pierTnt = 2`** | Tâm–tâm `5.5 m` (z) & `8.0 m` (x) ≫ tầm giết bê tông `1.8 m` (U-53); 1 TNT chỉ sứt/nứt cột, 2 TNT cùng đợt gãy gọn |
| Dầm/sàn chuyển tầng 1 | `7.0 → 8.0` | `9.2 × 14.2` m | Bê tông cứng (`concrete`) | Liên kết đều 6 đầu cột chống võng khi đứng yên 8 s (cổng 1) |
| Thân phiến 16 tầng lưới lam | `7.0 → 58.2` (`16 × 3.2 m`) | `9.0 (x) × 14.0 (z)` m | Lõi ẩn bê tông nặng (`75 %` KL màn) + decor lưới lam brise-soleil sâu + ô kính `WindowGlass` | Dài theo `z`, mỏng theo `x` để `Sim.Go` đổ gọn theo trục trội `+x` |
| Sân thượng & khối kỹ thuật cong | `58.2 → 60.0` | Lan can chu vi `9.0 × 14.0` + khối mái cong giữa `4.6 × 8.0` | Decor bê tông sáng gắn khối tầng trên cùng | Đỉnh `60.0 m` đạt RULES §4 chặng bê tông (`≥ 60 m`); nếu khung `1080×1920` tràn thì báo Lead trước khi hạ tầng |

### M · Chợ gạch mái vòm (`g7uMarketVault`) — Tâm `(+7.0, −4.0)`, cao **15.0 m**, ~70–95 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Ghi chú |
|---|---|---|---|---|
| Thân chợ gạch cửa vòm | `0.0 → 10.5` | `10.0 (x) × 12.0 (z)` m (`x +2…+12`, `z −10…+2`) | Gạch `weak-tip` (`pierTnt = 2`, `25 %` KL màn), viền đá kem, cửa vòm cao | Lùi về `−z` để lộ sạch 2 cột đích `P` ở góc mở 45° |
| Mái vòm gỗ–kính giếng trời | `10.5 → 15.0` | Vòm chạy dọc `z` + sườn gỗ & kính `WindowGlass` | Gỗ + decor kính mái (nổ/vỡ bắn mảnh kính `U-95`) | P đổ `+x` quét `9/14 m` bề dài (`z −7…+2`) đập nát M ngay Đợt 1 |

## 3. Bảng màu & vật liệu (sRGB, chặng Bê tông + Gạch)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Cột bê tông trần `P` | `concrete` / `col` | `#A7A39A` (đầu cột `#BDB8AE`, chân `#8C877E`) | Bê tông thô trầm hơn thân một nấc để đọc ngay vùng mục tiêu đặt bom ở `393 px`; hỗ trợ `_Crack` khi `hp < hp0` |
| Thân phiến & lưới lam `P` | `concrete` / lõi ẩn | `#CFCBC2` (gờ sáng `#E6E1D7`, hốc bóng `#8F8A80`) | Xám bê tông nắng ấm, không lạnh xám chì, tách rõ khỏi gạch/gỗ L1–L20 |
| Kính hốc lưới lam `P` | `WindowGlass` (`kd`) | `#456E8D` (`#8794A0` thô cho `UpgradeWindowGlass`) | Kính xanh phản chiếu trời tạo chiều sâu hốc brise-soleil |
| Khối kỹ thuật cong mái `P` | decor bê tông | `#E6E1D7` / thân `#BDB8AE` | Sáng nổi trên nền trời xanh |
| Chợ gạch `M` | `bk` / `bkw` | `#BD553B` + viền đá kem `#EAE1CE` | Giữ sắc gạch ấm quen thuộc để làm nổi bật bê tông mới |
| Mái vòm chợ `M` | gỗ + kính (`kd`) | Viền mái `#8F4F2D`, gân vòm `#6E4428`, kính vòm `#6FA2C2` | Tự bắt `WindowGlass` + bắn mảnh kính khi `P` đập sập |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-83)
- **Kiểm toán bãi & khe:** `Pad (0, −1) r = 18 m` — góc xa nhất `P (−11.5, +7) = 14.01 m`, `M (+12, −10) = 15.00 m` (`0` vi phạm bãi, `0` chồng khối, khe `P–M = 4.5 m`).
- **Kiểm toán góc mở 45° (`+X, +Z`, không cần xoay):** tia 45° từ hai cột đích `(−3, 0)` và `(−3, +5.5)` đi qua miền `z > +2`, hoàn toàn không chạm `M` (`z ∈ [−10, +2]`) → **2/2 cột bài học lộ 100 %**; cột `(−3, −5.5)` bị `M` che đúng như spec §4.
- **Vết nứt sau 1 TNT (điểm mở U21 §8):** Gemini đã mở rộng lớp `_Crack` trong `CityBackdrop.SyncStructuralDamage` + `HybridCasualToy.shader` áp cho **mọi khối kết cấu bị giảm `hp` (`dmgFrac ≥ 12 %`)** (không chỉ `layer7`), nên cột bê tông sau 1 TNT sẽ tự động hiện vết nứt + mẻ cạnh rõ rệt mà không cần sửa `Sim.cs`.
- **Cảnh báo khung `60 m`:** toà cao nhất từ trước tới nay (`+14 m` so với L20 `46 m`). Đo khung Plan `Phone 1080×1920` (`x 0.05–0.95`, `y 0.10–0.90`) trước khi chốt; giữ `WindowGlass` màu chuẩn bảng `GlassWindowPalette` để tự bật kính phản chiếu khi skin.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Phiến bê tông sáng 60 m đứng trên 6 cột trần + chợ gạch đỏ mái vòm phân vai và vật liệu trong 1 giây |
| Chi tiết đặc trưng (≥ 3) | **5/5** | (1) Tầng trệt mở 2×3 cột pilotis, (2) lưới lam chắn nắng brise-soleil sâu, (3) khối mái kỹ thuật cong cánh buồm + lan can, (4) chợ gạch vòm gỗ–kính |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | P `60 m` đúng chuẩn chặng bê tông (`≥ 60 m`), tỷ lệ `4:1` đầy uy lực so với chợ `15 m` |
| Không phải đồ chơi / hộp xếp | **5/5** | Dáng kiến trúc hiện đại giữa thế kỷ 20 chuẩn mực, 0 tên thật / logo |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng L21 trong Unity |
