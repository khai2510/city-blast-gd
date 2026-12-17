# U2 · Spire Belfry (Slot 2 · L2) — Hồ sơ bản vẽ kiến trúc (U-41)

Nguồn spec: `unity/levels-gd/U2/1-GD-SPEC.md` (đã cập nhật U-46) · Kiểm che khuất: `unity/levels-gd/occ45.py` (lộ **8/8** chân ở cả hai dấu 45°, góc xa nhất **17.00 m** ≤ 17.7 m).

## 1. Bộ ảnh bản vẽ (tỷ lệ chuẩn `1 m = 22 px`)
| File | Nội dung |
|---|---|
| `spire-belfry-concept.png` | Phối cảnh diorama 3/4: tháp chuông kim ván sẫm trên cổng 4 chân nâu đỏ (đỉnh quả cầu gỗ, không thánh giá), nhà thờ gỗ súc phía sau trục T, 2 nhà nông đối xứng |
| `spire-belfry-elevation.png` | Mặt đứng tỷ lệ `1 m = 22 px`: tháp A 34 m (8+10+4+12 m), nhà thờ B 16 m, nhà nông C/D 13 m, bảng vai trò & tách khối |
| `spire-belfry-plan.png` | Mặt bằng tỷ lệ `1 m = 22 px`: bố cục trục T, chân chữ nhật 6×8 m của A, 8 điểm TNT mẫu, hướng đổ A → B dọc trục −Z |

## 2. Kích thước dựng hình (mét) cho builder U-42

### A · Tháp chuông kim trên cổng 4 chân (`g7uBelfry`) — Tâm `(0, 10)`, cao **34.0 m**, ~110 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| 4 chân cổng chữ nhật | `0.0 → 8.0` | Chân `0.85 × 0.85` tại `(±3.0, 6.0)` và `(±3.0, 14.0)` (nhịp **6.0 × 8.0 m** > 5 m) | `wpost` (**TRỤ CHỊU LỰC**, 1 TNT = đúng 1 chân; cần 2 chân cùng mặt) | `bgA1` |
| Dầm cổng & thanh chống chéo | `4.8 → 8.2` | Khung dầm đỉnh `7.2 × 9.0` + 8 thanh chống chéo góc 45° | `wpost` + decor chống chéo | `bgA1` |
| Mái diềm chân tháp (decor) | `8.0 → 9.3` | Vát `7.6 × 9.4 → 5.2 × 5.2` | Decor ván lợp sẫm gắn đáy thân | `bgA2` |
| Thân tháp ốp ván lợp | `8.0 → 18.0` | `5.0 × 5.0` | `wwall`/`mdW` (khung gỗ ốp ván lợp sẫm) | `bgA2` (rời trên cổng) |
| Tầng chuông mở + lan can | `18.0 → 22.0` | Thân mở `6.2 × 6.2` (nhô 0.6 m mỗi phía), 4 cột góc, lan can gỗ + chuông trang trí giữa | `wpost` + `decor` | `bgA2` |
| 4 chóp nhọn nhỏ ở 4 góc | `22.0 → 25.4` | Đáy `0.9 × 0.9`, cao `3.4 m` tại 4 góc tầng chuông | Decor gắn mái tầng chuông | `bgA2` |
| Ngọn kim ván lợp | `22.0 → 33.2` | Thuôn đều `4.8 × 4.8 → 0.7 × 0.7` (xếp 4–5 đốt hộp thu nhỏ hoặc mesh chóp U-32) | `g7roofL` (rơi thành khúc dài đập dọc mái B) | `bgA2` |
| Quả cầu gỗ đỉnh kim | `33.2 → 34.0` | Đường kính `0.9 m` (**U-46: không thánh giá**) | Decor gắn đỉnh kim | `bgA2` |

### B · Nhà thờ gỗ súc (`g7uLogChurch`) — Tâm `(0, −6)`, cao **16.0 m**, ~120 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Khung cột + tường gỗ súc | `0.0 → 10.0` | `9.0 × 18.0` (X `−4.5..+4.5`, Z `−15.0..+3.0`); 4 cột góc + 2 cột giữa mặt dài | `wpost` + `wwall` (mặt trước Z = +3, cách chân sau A đúng `3.0 m`) | `bgB` |
| Mái dốc 2 lớp (sống dọc Z) | `10.0 → 16.0` | Đáy `10.4 × 18.6`, sống mái chạy dọc trục Z ở `y = 16.0` | `g7roofL` (tháp A đổ dọc Z chọc gãy đôi sống mái) | `bgB` |

### C, D · Hai nhà nông đối xứng (`g7uFarmhouse`) — Tâm `(±11.5, 3.5)`, cao **13.0 m**, ~55 khối/nhà
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Khung gỗ 2 tầng | `0.0 → 8.0` | `7.0 × 9.0` (Z `−1.0..+8.0`); 2 cột góc trước tại `(±11.5 ± 3.5, 8.0)` lộ 100 % | `wpost` + `wwall` (2 TNT ở 2 cột mặt trước) | `bgC` / `bgD` |
| Mái dốc ván lợp | `8.0 → 13.0` | Đáy `8.2 × 9.6`, nóc cao `13.0` | `g7roofL` | `bgC` / `bgD` |

## 3. Bảng màu & vật liệu (sRGB, chỉ gỗ)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| 4 chân cổng A & cột góc B/C/D | `wpost` | `#6A3626` (nâu đỏ nổi bật) | Tách rõ chân khỏi thân ván sẫm |
| Ván lợp mái & ngọn kim | `g7roofL` / `wwall` | `#4D3A30` – `#584236` (nâu sẫm gần đen) | Tạo dáng kim sắc nét trên nền trời sáng |
| Thân gỗ súc B & tầng chuông | `wwall` / `mdW` | `#B07C4C` (nâu mật ong) | Ấm, tương phản với mái sẫm |
| Vách nhà nông C, D | `wwall` | `#D4AC76` (gỗ sáng ấm) | Phân biệt vai phụ với nhà thờ đích |
| Quả cầu đỉnh kim | decor | `#E5B234` (vàng gỗ sơn) | Điểm kết thúc đỉnh 34 m |

## 4. Lưu ý dựng cho Claude (U-42)
- **Vì sao chân A là `6 × 8 m` (không phải 6×6):** ở góc 45°, hình vuông làm chân sau-trái trùng thẳng sau chân trước-phải; `6 × 8 m` đảm bảo lộ 4/4 chân ở cả hai dấu góc 45°.
- **Tọa độ nhà nông nhạy ±0.5 m:** giữ đúng `z = 3.5` (mặt trước `z = 8.0`); dời về `z = 2..3` sẽ bị chân tháp A che. Chạy lại `occ45.py` sau khi dựng hình thật.
- **Độ ổn định ngọn kim 34 m:** kiểm đứng yên 8 s không tự rung/đứt mối nối ở phần đỉnh mảnh (`0.7 m`); khi đổ xuống, kim gãy thành khúc dài chứ không tan thành tấm mỏng (vật lý U-31).
- **Biểu tượng tôn giáo:** giữ quả cầu gỗ đơn giản ở đỉnh kim (U-46), không vẽ thánh giá hay ký hiệu tôn giáo.
