# U4 · Pile Light (Slot 4 · L4) — Hồ sơ bản vẽ kiến trúc (U-41)

Nguồn spec: `unity/levels-gd/U4/1-GD-SPEC.md` (đã cập nhật U-46; Khai chốt 17/12 gạch mở ở L4, U-47) · Kiểm che khuất: `unity/levels-gd/occ45.py` (lộ **10/10** chân ở cả hai dấu 45°, góc xa nhất **17.56 m** ≤ 17.7 m).

## 1. Bộ ảnh bản vẽ (tỷ lệ chuẩn `1 m = 22 px`)
| File | Nội dung |
|---|---|
| `pile-light-concept.png` | Phối cảnh diorama 3/4 trên kè đá bờ biển: hải đăng khung gỗ lục giác sơn trắng 6 chân giằng X, phòng gác đỏ, lồng đèn đen phát sáng ấm; 2 nhà gạch đỏ viền đá kem phía sau hai bên |
| `pile-light-elevation.png` | Mặt đứng tỷ lệ `1 m = 22 px`: hải đăng A 31 m (17+4+10 m), nhà gạch B 15 m, nhà còi C 15 m + ống khói gạch 19 m |
| `pile-light-plan.png` | Mặt bằng tỷ lệ `1 m = 22 px`: vòng cung kè U-46 (A tiến `z=+1.5`, B/C lùi `z=−2`), lục giác 6 chân, 7 điểm TNT mẫu, hướng đổ A → B |

## 2. Kích thước dựng hình (mét) cho builder U-42

### A · Hải đăng khung gỗ lục giác 6 chân (`g7uPileLight`) — Tâm `(0, 1.5)`, cao **31.0 m**, ~140 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Đế kè đá (anchor) | `−0.8 → 0.0` | Đĩa/kè đá bán kính ~7 m quanh đế | Anchor không tính điểm | static |
| 6 chân dang chéo (4 tầng) | `0.0 → 17.0` | 6 góc `θ = 30° + 60°k` (`k = 0..5`); bán kính thuôn từ **`r = 5.5 m`** (đế) về **`r = 3.0 m`** (đỉnh `y = 17 m`); 4 đoạn × `4.25 m`, tiết diện `0.8 × 0.8 m` | `wpost` (**TRỤ CHỊU LỰC**, cạnh lục giác đáy = `5.5 m` > 5 m → mỗi TNT 1 chân; 2 chân kề nhau → đổ) | `bgA1` |
| 4 tầng giằng ngang & chữ X | `4.25, 8.5, 12.75, 17.0` | Vòng giằng lục giác + giằng chéo chữ X mỗi ô tầng (`0.3 × 0.3 m`) | `wpost` nhẹ / decor giằng hở | `bgA1` |
| Phòng gác lục giác + ban công | `17.0 → 21.0` | Phòng ván đỏ `r = 3.2 m`; sàn ban công `r = 3.8 m` có lan can trắng (`y = 17..18.2 m`) | `wwall` (gỗ ván đỏ) + decor lan can | `bgA2` (rời trên khung) |
| Hành lang đỉnh & lồng đèn kính | `21.0 → 26.5` | Sàn tròn `r = 3.0 m`; lồng đèn `r = 1.9 m` khung đen, kính ấm | `glass` + `wpost`/decor viền đen | `bgA2` |
| Chóp đèn đen + đỉnh cầu | `26.5 → 31.0` | Chóp nón đen đáy `r = 2.4 m` → đỉnh `30.2 m`, quả cầu đỉnh `31.0 m` | `g7roofL` (khối nặng trên cao quật bung mái gạch B) | `bgA2` |

### B · Nhà người gác đèn (`g7uKeeperHouse`) — Tâm `(−13.0, −2.0)`, cao **15.0 m**, ~90 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Tường & trụ góc GẠCH (2 tầng) | `0.0 → 10.0` | `7.0 × 8.0` (X `−16.5..−9.5`, Z `−6.0..+2.0`); 2 trụ góc trước `(−16.5, 2)` & `(−9.5, 2)` lộ 100 % | **`bk` / `bkw` (GẠCH MỚI)** + đá góc kem (decor); cứng hơn gỗ (~3 TNT nếu tự phá) | `bgB` |
| Mái dốc gỗ | `10.0 → 15.0` | Đáy `8.0 × 8.6`, sống mái cao `15.0 m` | `g7roofL` (gỗ ván lợp) | `bgB` |

### C · Nhà còi sương + ống khói (`g7uFogHouse`) — Tâm `(+13.0, −2.0)`, cao **15.0 m** (ống khói **19.0 m**), ~90 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Thân nhà GẠCH (1 tầng cao) | `0.0 → 10.0` | `7.0 × 8.0` (X `+9.5..+16.5`, Z `−6.0..+2.0`); 2 trụ góc trước `(+9.5, 2)` & `(+16.5, 2)` | **`bk` / `bkw` (GẠCH MỚI)** + cửa vòm + viền đá | `bgC` |
| Ống khói gạch vuông | `0.0 → 19.0` | `1.5 × 1.5` tại `(15.0, −4.0)`, cổ đá trắng ở `18.2..19.0 m` | `bk` (gãy làm 2 khúc đẹp mắt khi nhà C sụp) | `bgC` |
| Mái dốc gỗ | `10.0 → 15.0` | Đáy `8.0 × 8.6` | `g7roofL` | `bgC` |

## 3. Bảng màu & vật liệu (sRGB, gỗ + ra mắt GẠCH)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Khung hải đăng 6 chân + giằng X | `wpost` | `#EEF0F2` (gỗ sơn trắng ấm, dùng vân gỗ sáng) | Dễ đọc 6 chân tách bạch trên nền trời/biển |
| Phòng gác lưng chừng | `wwall` | `#C63E30` (đỏ hải đăng) | Mốc nhận diện hải đăng ở giữa thân |
| Lồng đèn & chóp | `g7roofL` / `glass` | Khung `#363A42`, lõi đèn `#FFD060` (ấm) | Silhouette hải đăng rõ ngay từ xa |
| Tường & trụ nhà B, C + ống khói | **`bk` / `bkw`** | `#B84E38` (gạch đất nung đỏ, texture `tx-brick` U-33) | **Tương phản vật liệu rõ ràng** với hải đăng gỗ trắng |
| Viền góc đá (quoins) & kè đế | decor / `stone` | `#D8D0C2` (đá kem nhạt) | Tạo cảm giác khối gạch chắc chắn |
| Mái gỗ nhà B, C | `g7roofL` | `#A87648` (ván lợp nâu ấm) | — |

## 4. Lưu ý dựng cho Claude (U-42)
- **Không lùi nhà B/C thêm:** góc sau-ngoài nhà gạch hiện ở **`17.56 m`** (sát trần `17.7 m` của `D-blast-PAD`). Giữ đúng `B (−13, −2)`, `C (+13, −2)`, `A (0, +1.5)` (khe `4.7 m`).
- **Chân nghiêng 6 góc (quaternion):** mỗi chân nghiêng vào trong `2.5 m` trên chiều cao `17 m` (góc nghiêng `~8.4°`); kiểm kỹ exporter U-32 giữ đúng góc xoay và collider để không bị bung mối nối trong 8 s đứng yên.
- **Nhịp ra mắt Gạch (U-47):** màn 4 là nơi đầu tiên hiện thẻ `"New: Brick"`; 1 TNT đặt giữa tường gạch B chỉ làm sập `< 20 %`, khuyến khích người chơi bẻ 2 chân kề phía `−x` của A (`150°` & `210°`) để đổ cả hải đăng 31 m đập nát nhà gạch B.
