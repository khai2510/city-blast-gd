# U2 · Spire Belfry (Slot 2 · L2) — Hồ sơ bản vẽ kiến trúc (U-41 · U-49 · U-59)

Nguồn spec: `unity/levels-gd/U2/1-GD-SPEC.md` (đã cập nhật U-46) · Kiểm che khuất: `unity/levels-gd/occ45.py` (lộ **8/8** chân ở cả hai dấu 45°, góc xa nhất **17.00 m** ≤ 17.7 m).

## 1. Bộ ảnh bản vẽ (tỷ lệ chuẩn `1 m = 22 px`)
| File | Nội dung |
|---|---|
| `spire-belfry-concept.png` | Phối cảnh diorama 3/4: tháp chuông kim ván sẫm trên cổng 4 chân nâu đỏ (đỉnh quả cầu gỗ, không thánh giá), nhà thờ gỗ súc phía sau trục T, 2 nhà nông đối xứng |
| `spire-belfry-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 22 px`: tháp chuông kim 34 m (8+10+4+12 m), nhà thờ gỗ súc 16 m, 2 nhà nông 13 m |
| `spire-belfry-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**, bản U-41): tháp chuông kim ván lợp sẫm Đông Âu 4 chóp góc + nhà thờ gỗ súc + 2 nhà nông |
| `spire-belfry-elevation-opt2.png` | Mặt đứng PA2: tháp chuông Gothic gỗ kiểu London (`LANDMARKS.md #1`) + nhà thờ vòm nhọn + 2 nhà đầu hồi (đối chiếu P2) |
| `spire-belfry-elevation-opt3.png` | Mặt đứng PA3: tháp gỗ 3 tầng mái cong (`LANDMARKS.md #5`) + điện gỗ mái cong + 2 lầu gỗ (đối chiếu P2) |
| `spire-belfry-plan.png` | Mặt bằng tỷ lệ `1 m = 22 px`: bố cục trục T, chân chữ nhật 6×8 m của A, 8 điểm TNT mẫu, hướng đổ A → B dọc trục −Z |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp chuông kim ván lợp sẫm Đông Âu trên cổng 4 chân + Nhà thờ gỗ súc + 2 nhà nông, `20/20`).**

| Phương án | Cảm hứng `LANDMARKS.md` | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp chuông kim ván sẫm 4 chóp góc + nhà thờ gỗ súc** | Tháp chuông gỗ di sản Đông Âu (cao vút 34 m) | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp chuông Gothic gỗ có phòng chuông đỉnh | #1 Tháp đồng hồ/chuông Gothic kiểu London | 5 | 4 | 5 | 4 | **18/20** | So sánh |
| PA3 (`-opt3.png`) · Tháp gỗ 3 tầng mái cong + điện gỗ | #5 Đền mái cong châu Á | 5 | 5 | 4 | 3 | **17/20** | Không chọn |

**Lý do chọn PA1:**
1. **Dáng kiến trúc cao vút dễ nhận ra & khác biệt tuyệt đối giữa U1 và U3 (RULES §6):** tháp kim ván lợp sẫm 34 m mảnh vút với 4 chóp nhọn góc tầng chuông đối lập hoàn toàn với U1 (điện Đông Á rộng mái cong) và U3 (hội trường trắng mái đỏ có tháp đồng hồ Gothic). PA2 (`LANDMARKS.md #1`) rất đẹp nhưng trùng ngôn ngữ Gothic với U3 kế tiếp; PA3 (`LANDMARKS.md #5`) trùng phong cách Đông Á ngay sau U1.
2. **Đúng chất gỗ thuần 100 %:** gỗ súc, ván lợp sẫm (shingle) và chân gỗ nâu đỏ hoàn toàn tự nhiên cho màn 2 chặng gỗ, khớp trọn `spire-belfry-concept.png`.
3. **Đọc bài học "Break two tower legs on the same side" tức thì:** 4 chân nâu đỏ `6×8 m` cao `8 m` có thanh chống chéo tách rời rõ khỏi thân ván sẫm, cây kim 34 m tạo ấn tượng thị giác mạnh khi ngả ra sau chẻ đôi sống mái nhà thờ gỗ súc B.

## 2. Kích thước dựng hình (mét) cho builder U-42 (theo PA1 chọn)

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

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Cây kim ván sẫm 34 m vút trên nền trời sáng, 4 chân nâu đỏ lộ hoàn toàn ở đế |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Cổng 4 chân có thanh chống chéo, tầng chuông mở có 4 chóp góc, ngọn kim 12 m đỉnh quả cầu gỗ |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Cao 34 m (vượt mốc ≥ 30 m chặng gỗ), tỷ lệ mảnh thanh thoát, nhà thờ B 16 m + 2 nhà nông 13 m cân đối trục T |
| Không phải đồ chơi / hộp xếp | **5/5** | Kiến trúc tháp chuông gỗ dân gian Đông Âu có mái diềm, lan can, gỗ súc, đầu hồi dốc đúng chuẩn |
| Ảnh game khớp bản vẽ | *Chờ U-42/U-43* | Chấm chính thức ở U-51 sau khi dựng trong Unity |
