# Màn 19 · Học viện tháp đôi + cầu · ART-BRIEF (bản nháp cho Level)

Người viết: Level Art Design, 09/12/2026. Nguồn: tờ chặng `CH12-20`, màn 19 "Học viện tháp đôi + cầu · trục đôi", chọn **A** (`CH12-20/opt-19.jpg`).
- Thư mục `college-towers`: tạm.
- Bài học, TNT, bậc: theo phiếu. Brief không gắn số độ khó (P0).
- Slot 19 mở **Safety Net** (Lịch v2).
- Hình phác: `art/layout-19.png`.

## 1. Cảnh báo
1. **Toà xanh không có chữ thập đỏ.** Hình A vẽ chữ thập trên nhà bệnh viện. Game cấm (`l6KdType`: "no cross / crescent / Star of Life"). Dùng đúng kiểu bệnh viện có sẵn: chòi thang navy + vòng trắng + chữ H trên mái.
2. **Dãy tu viện phải thấp** (1,5 tầng, mái ≤ 5,5 m). Camera chuẩn nghiêng ~12°, toà cao h đứng trước tháp d m che mất khoảng h − 0,21·d m chân tháp. Dãy 3 tầng như hình (~12 m) che ~7,8 m chân hai tháp, trượt RULES §6. Dãy 1,5 tầng che ~0,8 m.

## 2. Từng toà
| Toà | Vai | Tầng / cao | Mặt bằng | Mặt tiền | Mái | Chi tiết riêng |
|---|---|---|---|---|---|---|
| **TL** tháp trái | toà chính | 12 / ≈ 46 m | 7 × 7 m | gạch đỏ, trụ góc đá kem chạy suốt; cửa sổ vòm nhọn cao 2 tầng ở tầng 7–8; gờ đá mỗi 4 tầng | 4 tháp nhọn nhỏ ở góc + mái chóp đá phiến (trang trí) | (1) 4 tháp nhọn góc · (2) cửa sổ Gothic cao |
| **TR** tháp phải | toà đôi | 11 / ≈ 42 m (thấp hơn TL một tầng để không đối xứng tuyệt đối) | 7 × 7 m | như TL | như TL | như TL |
| **Cầu** TL–TR | nối tầng 8–9 | 2 tầng | 5 × 4 m | hành lang gạch có hàng cửa sổ vòm | mái dốc đá phiến | ⚙ Level quyết là khối kết cấu (cầu đổ khi một tháp đổ) hay trang trí |
| **CL / CF** tu viện | sân trong | 1,5 / ≤ 5,5 m | CL 5 × 14 · CF 13 × 5 | hàng cuốn vòm (arcade) quay vào sân | mái dốc đá phiến thấp | arcade vòm đá kem |
| **K** toà xanh | bảo vệ | 2 tầng; mái ≤ 7 m | 7 × 6 m | `PROTECTED-SPEC`, kiểu bệnh viện của game | mái navy | không chữ thập |

## 3. Chất liệu (slot 19)
- Gạch: mọi toà trừ K.
- Gỗ: cửa.
- Kính: trang trí.
- Đá kem, đá phiến: màu trang trí.
- Không bê tông (mở ở 21).

## 4. Bảng màu
| Vai | Hex |
|---|---|
| gạch tháp | `#B8452E` · sẫm `#9C3A26` |
| gạch tu viện | `#A8402B` |
| đá kem (trụ góc, gờ, arcade) | `#E3DCCB` |
| mái, chóp | `#4A4F5C` |
| toà xanh | theo spec |

## 5. Bố cục (camera ở +z)
| Toà | x | z |
|---|---|---|
| TL | −6 | −12 |
| TR | +6 | −12 |
| cầu | 0 | −12 |
| CL | −11 | −1 |
| CF | −2 | +8 |
| K | +15 | +6 |
- Hai tháp trên trục đôi; khe giữa hai tháp 5 m để thấy cầu.
- K bên phải ngoài vệt đổ thẳng của hai tháp.
- Bãi r ≈ 26.
- **Khác màn kề:**
  - 18 Watch Keep: một tháp đá;
  - 20: một khối Art Deco;
  - 19 là trục đôi Gothic có cầu nối.

## 6. Ràng buộc chung
- Không logo, chữ, số, tên thật, chữ thập.
- Body: 2 tháp × ≈ 130 + cầu ≈ 15 + tu viện ≈ 40 + K ≈ 15 ≈ 330.
