# U39 · Block Party (Slot 39 · L39 · NGHỈ · PHỐ CHỢ CUỐI TUẦN 3×3) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-200 · U-211)

Nguồn spec: `unity/levels-gd/U39/1-GD-SPEC.md` (U-200 lô L37–45, bậc **Nghỉ (R)** — ngay sau màn Khó L38 `Braced Tower` thép tối và trước màn Boss L40 `Twin Stage`; chặng **gạch** khu 4; 26 TNT, đích 85 %, 0 toà xanh, 0 thùng đỏ, không cơ chế mới — mục tiêu "phá đã tay, đổ chùm 9 toà").
Bãi vàng: tâm `(0, 0)`, bán kính `r = 19 m` (kiểm toán góc xa nhất: `A1 (−9.5, −9.0)` / `A3 (+9.5, −9.0)` / `C1 (−9.5, +9.0)` / `C3 (+9.5, +9.0)` mỗi khối `5.2 × 5.8 m` → góc xa nhất `17.0 m`, `far = 17.3 m ≤ 19 m` — **100 % sạch bãi U-52**).
Tuân thủ **luật tầng trệt `U-211` (Khai 22/12 23h)** & **cổng `U-216`** (`L39.json` đã PASS `m6phys S v4` `13/13 OK` ở `cg-good-20261223-033010-27824-21039`): cả 9 toà đều đứng trên tầng trệt tường gạch + cửa hàng + 1 trụ giữa mỗi mặt (`P.gn 3`, `0` cột trần).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 15.0 px`, mặt bằng `1 m = 14.0 px`)
| File | Nội dung |
|---|---|
| `block-party-concept.png` | Phối cảnh diorama 3/4 nắng sáng khu phố chợ cuối tuần lưới `3×3` (9 khối gạch mái bằng thấp dần theo trục `+x` từ 5 → 4 → 3 tầng): mỗi toà một sắc gạch di sản ấm (đất nung, vàng mù tạt, rêu dịu, san hô, xanh lam ven biển, đá cát, gạch nung cổ, mận trầm, kem bơ) có đá góc kem, cửa sổ vòm kính xanh đậm, mái hiên sọc rực rỡ và biển gỗ treo không chữ |
| `block-party-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ chuẩn `1 m = 15.0 px`: dãy A (`25 / 20 / 16 m`) ở trên + dãy B/C (`23 / 18.4 / 15 m`) ở dưới, ghi rõ tầng trệt cửa hàng `5 m` (`U-211`), vị trí trụ giữa `+x` mục tiêu (`×1 TNT`) và mũi tên đổ domino `+x` |
| `block-party-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): Phố chợ cuối tuần — 9 màu gạch di sản + mái hiên sọc + biển treo không chữ + cửa kính phản chiếu |
| `block-party-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): Khu nhà gạch đỏ công nghiệp cũ — ống khói gạch, bồn nước gỗ trên mái, cầu thang sắt |
| `block-party-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): Phố gạch sơn pastel — gạch sơn màu phấn nhạt, cửa chớp gỗ, mái hiên trơn |
| `block-party-plan.png` | Mặt bằng tỷ lệ `1 m = 14.0 px`: lưới `3×3` tâm `x ∈ {−9.5, 0, +9.5}`, `z ∈ {−9, 0, +9}`, Pad `(0, 0) r = 19 m`, 3 điểm đặt lời giải mẫu (`×1 TNT` ở mặt `+x` của `A1/B1/C1`), 3 mũi tên đổ domino song song `+x`, bảng màu 9 toà & tia camera mở `45°` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Phố chợ cuối tuần: 9 khối gạch di sản đa sắc + đá góc kem + mái hiên sọc tươi + tầng trệt cửa hàng `U-211` + cửa kính phản chiếu `WindowGlass`, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Phố chợ cuối tuần 9 sắc gạch di sản** | **Tươi sáng, lễ hội đúng tên "Block Party", tách rõ từng toà trong lưới 3×3 ở 393 px & tương phản mạnh với L38 thép tối** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Khu nhà gạch đỏ công nghiệp cũ | Cả 9 toà cùng đỏ-nâu dễ dính thành 1 mảng ở góc 45° điện thoại, thiếu sắc vui của màn Nghỉ | 4 | 5 | 4 | 3 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Phố gạch sơn pastel & cửa chớp | Tông phấn nhạt lẫn với cụm nhà nền phía sau và giảm cảm giác "chặng gạch" khu 4 | 4 | 3 | 4 | 4 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Giải quyết triệt để lỗi 9 toà đỏ chói giống hệt nhau (`02-L39-plan.png`):** Trong bản dựng gameplay thô, cả 9 khối cùng dùng gạch đỏ-cam bão hoà cao nên 3 dãy xếp chồng khó đọc ranh giới từng toà. Bảng 9 màu gạch di sản ấm (`desat 0.80–0.88`, không cắt kênh Blue) giúp người chơi đếm ngay 3 hàng bậc thang `25→20→16 m` & `23→18.4→15 m` ngay ở cỡ `393 px`.
2. **Đúng nhịp cảm xúc màn Nghỉ (R):** Ngay sau L38 `Braced Tower` (tháp kính-thép xám than nặng đô của màn Khó), khu phố chợ nhiều màu ấm + mái hiên sọc mang lại cảm giác xả hơi, vui mắt và cực "phê" khi cả 9 toà đổ rạp cùng lúc thành đống gạch đa sắc.
3. **Loại PA2 & PA3:** PA2 dính mảng đơn sắc đỏ-nâu; PA3 quá nhạt so với phố nền xung quanh.

## 2. Kích thước dựng hình (mét) — khớp 100 % `L39.json` đã PASS
| Dãy | Toà | Tâm `(x, z)` (m) | Mặt bằng X × Z (m) | Số tầng / Cao (m) | Tầng trệt `0–5 m` (`U-211`) & vai |
|---|---|---|---|---|---|
| **Dãy A** (`z = −9`) | `A1` / `A2` / `A3` | `(−9.5, −9)` / `(0, −9)` / `(+9.5, −9)` | `5.2 × 5.8` | `5T / 4T / 3T` (`25 / 20 / 16 m`) | Gạch `g7uBrickHouse` `P.flat` `P.gn 3`, tường + cửa hàng + 1 trụ giữa mỗi mặt; `1 TNT` ở trụ `+x` của `A1` kéo domino `A1 → A2 → A3` |
| **Dãy B** (`z = 0`) | `B1` / `B2` / `B3` | `(−9.5, 0)` / `(0, 0)` / `(+9.5, 0)` | `5.2 × 5.8` | `5T / 4T / 3T` (`23 / 18.4 / 15 m`) | Tương tự; `1 TNT` ở trụ `+x` của `B1` kéo domino `B1 → B2 → B3` |
| **Dãy C** (`z = +9`) | `C1` / `C2` / `C3` | `(−9.5, +9)` / `(0, +9)` / `(+9.5, +9)` | `5.2 × 5.8` | `5T / 4T / 3T` (`23 / 18.4 / 15 m`) | Tương tự; `1 TNT` ở trụ `+x` của `C1` kéo domino `C1 → C2 → C3` |

## 3. Bảng màu & vật liệu (sRGB — áp trực tiếp trong skin `U-43` `CityBackdrop.cs`, 0 đổi `L39.json`)
| Toà / Bộ phận | Key | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| `A1` / `A2` / `A3` (dãy sau) | `bk` / `bkw` | `#C66142` (đất nung) · `#D69C45` (mù tạt) · `#7B9A74` (rêu dịu) | `tx-brick` `desat 0.82–0.88`, giữ vân mạch vữa rõ |
| `B1` / `B2` / `B3` (dãy giữa) | `bk` / `bkw` | `#CD6D60` (san hô đất) · `#5E899E` (lam ven biển) · `#D4AE74` (đá cát) | Tách rõ từng hàng so với dãy A & C |
| `C1` / `C2` / `C3` (dãy trước) | `bk` / `bkw` | `#B85A3F` (gạch nung cổ) · `#946374` (mận trầm) · `#DEC58A` (kem bơ) | Góc gần camera giàu tương phản, 0 cắt kênh Blue |
| Đá góc, viền cửa & mái bằng | `a1mdB` / `kd` | Đá vôi kem `#F1EBDF` / `#EAE2D2` · hộp máy lạnh `#8E9BAA` | Làm sáng viền từng khối khi xếp gần nhau |
| Ô cửa sổ vòm (`~180` ô) | `kd` `#aecad7` | Kính xanh sâu `#34516A` (`WindowGlass.shader`) | Phản chiếu trời + vệt sáng chéo, bắn mảnh kính khi nổ |
| Mái hiên sọc chợ cuối tuần | `kd` | Ngọc `#2A9D9B` · Cam đất `#D86E4E` · Vàng `#E2B136` · Đỏ rượu `#C94E47` xen kem `#FBF7EE` | Điểm nhấn lễ hội sát mặt phố |

## 4. Lưu ý đồng bộ cho Claude & Gemini
- **Không cần dựng lại `L39.json`:** `L39.json` đã đạt `m6phys S v4` (`13/13 OK`) và đã có đủ hình học mái hiên sọc, cửa vòm, đá góc, hộp máy lạnh trên mái. Skin `U-43` trong `CityBackdrop.cs` phủ trọn bảng 9 màu PA1 + kính `WindowGlass` mà **không đổi 1 byte nào trong JSON hay collider**.
- **Sạch cổng `gate0.py` & `m6gate.py`:** Hồ sơ `U39` đủ 6 PNG `≤ 1 MB` + `2-ART.md`, `0` tên thật/logo/đối thủ.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | 9 sắc gạch tách bạch 3 hàng domino bậc thang 5→4→3 tầng ngay trong 1 giây |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Đá góc kem, cửa sổ vòm kính phản chiếu, mái hiên sọc chợ cuối tuần, biển gỗ treo & thiết bị mái |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Khối phố 3×3 đầy đặn, chuyển bậc mượt từ 25 m xuống 15 m, hứa hẹn cú sập chùm đã mắt |
| Không phải đồ chơi / hộp xếp | **5/5** | Phố chung cư gạch cổ châu Âu có tầng trệt cửa hàng thật (`U-211`), không cột trần |
| Ảnh game khớp bản vẽ | *Chờ kiểm Unity* | Chấm chính thức khi kiểm skin `U-43` `L39` trong Unity ở lượt `GO ROLE=build` kế tiếp |
