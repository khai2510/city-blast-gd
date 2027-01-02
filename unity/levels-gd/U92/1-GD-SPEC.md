# Màn 92 · Split Tower · phiếu (U-301 / U-354, thiết kế lại v2)

Bậc **Thường (N)**. Bài: đọc chân gạch (2 TNT) và chân đá khối (3 TNT) + hạ cặp tháp xẻ đôi trung tâm cùng bốn cánh vườn bao quanh. Slot 92. Kiểu nhà trong `lv/K92-split.js`: `g7uPlaza92` (quảng trường đá–đồng có dải khe sáng dọc trục `x = 0`), `g7uSplitHalf92` (hai nửa tháp xẻ đôi `A, B` tường đá ngà + mặt khe kính khung đồng phát sáng + mái kính vát dốc leo lên phía khe), `g7uWing92` (bốn cánh vườn mái xanh `C, D, E, F` trên bốn trục lệch: hai cánh chân gạch đỏ, hai cánh chân đá khối). Không cơ chế mới, không toà xanh, không thùng đỏ.
**Vị trí trong game: 92** (bậc Thường).
Trạng thái: **v2 (Biến thể 1) — ĐẠT trên web (02/01 10:46, `check.js` 0 lỗi, `11/12` hướng cô lập `0 %` domino & `12/12` toà tự đổ `97–100 %`, `Yw9` chồng bom Unity `35.7–44.2 %`, `Yw10` `47.5 %`, `T` trên cao `3.4–4.5 %`, `solw.js` khớp `0.0000 m`); đã xuất JSON vào `unity/.loop/run/plan-3010/levels/cho-do/L92.json` & `L92.txt` (mã nguồn tại `cho-do/L92-src/`) chờ Lead đo Unity.**

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Hai nửa tháp hiện đại màu đá trắng ngà đứng đối xứng qua khe kính vàng rực rộng `5.8 m` ở giữa sân (`A`, `B`, mái vát kính leo lên phía khe), bao quanh bởi bốn cánh nhà mái vườn xanh (`C, F` chân gạch đỏ ấm; `D, E` chân đá khối sáng) đặt lệch trục để lộ rõ cả sáu toà ở góc mở màn |
| Thử đầu tiên | Đặt 1 quả vào trụ gạch cánh gần nhất (`C`): trụ đứng im (`0 %`). Chồng 2 quả vào trụ gạch thì `C` ngã gọn (`100 %`); chồng 2 quả vào trụ đá của tháp xẻ đôi (`A`/`B`) hoặc cánh đá (`D`/`E`) thì toà chỉ nứt nhẹ và vẫn đứng (`4.4–4.6 %`) |
| Khoảnh khắc "à" | Hai cánh chân gạch đỏ (`C`, `F`) cần 2 quả, bốn toà chân đá khối (hai nửa tháp xẻ đôi `A`, `B` và hai cánh đá `D`, `E`) cần 3 quả; tổng 5 toà nặng nhất chỉ đạt `84.29 % < 85 %` nên bắt buộc phải hạ đủ cả sáu toà mới thắng |
| Khoảnh khắc đã mắt | Đợt 1 hạ sạch hai cánh gạch đối diện (`C`, `F`) và nửa tháp trái (`A`, 7 TNT → ~`48 %` khối lượng); đợt 2 hạ nốt nửa tháp phải (`B`) và hai cánh đá (`D`, `E`, 9 TNT → `99.6 %` web / `88.4 %` stack WIN), sáu công trình đá ngà–kính đồng đổ rạp quanh quảng trường sáng đèn |
| Vì sao có thể chưa xong | Chỉ chồng 2 quả lên trụ đá của `A/B/D/E`, hoặc để sót 1 trong 6 toà (`84.29 % < 85 %`) |
| `ftip` (thua) | **Twin stone towers take three bombs.** (6 từ) |
| `dud` | "Brick takes two, stone takes three!" |

## 2. Bảng khối lượng, chịu lực & tầm ngã (chuẩn `cb-level-factory` §4.1)
Bố cục **tháp xẻ đôi trung tâm + bốn cánh vườn lệch trục**:
- Hai nửa tháp xẻ đôi `A (−4.8, 0)` và `B (+4.8, 0)` đứng trên bệ đá chung với khe kính vàng rộng `5.8 m` dọc trục `x = 0`.
- Bốn cánh vườn `C (−1.5, +14.6)`, `D (+14.6, +1.5)`, `E (−14.6, −1.5)`, `F (+1.5, −14.6)` đặt lệch trục `±1.5 m` để mọi hành lang ngã chéo `±45°` hở ròng tối thiểu `≥ +1.8 m` và cả sáu toà tách biệt theo chiều ngang ở góc mở màn (`min du = 2.12 m`).
- **Khác màn kề:** `L91` (`Confetti Row`, vị trí 99) là hai dãy phố dài song song sơn nhiều màu; `L93` (`Court of Bricks` v2) là quảng trường gạch đỏ 5 toà cối xay gió với tháp đồng hồ chóp đồng ở tâm; `L94` là ba tháp giằng thép vàng trên đường chéo. `L92` là quần thể hiện đại đá ngà–kính đồng **6 toà** với cặp tháp xẻ đôi mái vát ở giữa và 4 cánh mái vườn xanh.

| Toà | x, z | Mặt bằng · Cao thân (mái) | Khối lượng % điểm | Chân tầng trệt | Số TNT cần | Hướng ngã | Ngã trúng ai |
|---|---|---|---|---|---|---|---|
| A (Nửa tháp trái) | `−4.8, 0` | `3.8×3.8` · `16.9 m` (`19.5 m`) | **16.99 %** | Đá khối (`concrete`, `pw 1.32`, `pierTnt 2.95`, `hp 628`, `weak-tip`, `shove 5.5`, `shoveAll 1`, `jointK 2.0`) | **3** | 4 hướng chéo `±45°` | `A_out`: `0 %` domino; `A_in` (vào khe): chạm nhẹ `B` (`67 %`), `0 %` sang `C–F` |
| B (Nửa tháp phải) | `+4.8, 0` | `3.8×3.8` · `16.9 m` (`19.5 m`) | **16.99 %** | Đá khối (`concrete`, `pw 1.32`, `pierTnt 2.95`, `hp 628`, `weak-tip`, `shove 5.5`, `shoveAll 1`, `jointK 2.0`) | **3** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`B_out`, `B_in`) |
| C (Cánh vườn trước-trái) | `−1.5, +14.6` | `4.4×4.4` · `13.35 m` (`14.9 m`) | **15.71 %** | Gạch đỏ (`bk`, `pw 1.30`, `pierTnt 2.05`, `hp 366`, `weak-tip`, `shove 3.5`, `shoveAll 1`, `jointK 1.8`) | **2** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`C_out`, `C_in`) |
| D (Cánh vườn trước-phải) | `+14.6, +1.5` | `4.4×4.4` · `13.35 m` (`14.9 m`) | **17.30 %** | Đá khối (`concrete`, `pw 1.38`, `pierTnt 2.95`, `hp 628`, `weak-tip`, `shove 5.0`, `shoveAll 1`, `jointK 2.0`) | **3** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`D_out`, `D_in`) |
| E (Cánh vườn sau-trái) | `−14.6, −1.5` | `4.4×4.4` · `13.35 m` (`14.9 m`) | **17.30 %** | Đá khối (`concrete`, `pw 1.38`, `pierTnt 2.95`, `hp 628`, `weak-tip`, `shove 5.0`, `shoveAll 1`, `jointK 2.0`) | **3** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`E_out`, `E_in`) |
| F (Cánh vườn sau-phải) | `+1.5, −14.6` | `4.4×4.4` · `13.35 m` (`14.9 m`) | **15.71 %** | Gạch đỏ (`bk`, `pw 1.30`, `pierTnt 2.05`, `hp 366`, `weak-tip`, `shove 3.5`, `shoveAll 1`, `jointK 1.8`) | **2** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`F_out`, `F_in`) |

- **Cộng thử cách rẻ nhất với 1/3 TNT (`9` trong `28` quả):**
  - **Cú ngã lớn nhất một toà:** `D`/`E` = **`17.30 %`** (`<< 50 %`).
  - **Tổng 5 toà nặng nhất (`D + E + A + B + C`):** **`84.29 % < 85 %`** → **bắt buộc phải hạ đủ cả 6 toà mới thắng.**
  - Với `9` quả trong đợt 1: tối ưu nhất chỉ phá trọn được **3 trụ** (`C(2)+F(2)+A(3) = 7` quả, dư `2` quả không gãy trụ đá `hp 628 > 492` → **`48.4 %`** trần khối lượng; hoặc `D(3)+E(3)+A(3) = 9` quả → **`51.6 %`**). Kể cả nếu `A_in` chạm rơi thêm `B` trên Unity thì `C(2)+F(2)+A_in(3)+B = 65.4 % << 85 %`, còn đo thật `Yw9_Ain_CF_D2` với `stack-patch.js` chỉ đạt **`35.7 %`** (và `Yw9_CFA_B2 = 44.2 %`, `Yw10_CFAB = 47.5 %`).
- Góc xa nhất mục tiêu `farT = 17.2 m` (`≤ 17.7 m`), `far = 17.6 m` (`pad.r = 19 m`).

## 3. Vật liệu và bảng màu
- Giữ trọn bản sắc kiến trúc `Split Tower`: tường đá trắng ngà `#E9E2D3`, gân dọc trắng sáng `#F6F1E6`, khung đồng `#8C6A45` / `#5E4630`, kính xanh trầm `#2F4A58` & kính sáng `#6F97A6`, mặt khe kính đèn vàng ấm `#FFD88A`, mái vườn cỏ xanh `#6E9E5A` + bụi cây `ibush` `#6FA257`/`#85B566`.
- Phân biệt rõ chân tầng trệt: bốn toà 3 TNT (`A, B, D, E`) dùng trụ đá khối sáng 4 lớp mạch tối `#C4B9A6`/`#CFC6B4`/`#7B7263` cổ đồng; hai cánh 2 TNT (`C, F`) dùng trụ gạch đỏ ấm `#B85C42`/`#92402C` đế đá.
- Chịu lực: 4 trụ góc mỗi toà, `weak-tip` + `shoveAll: 1` (`A/B` `shove 5.5`, `D/E` `5.0`, `C/F` `3.5`), `u70.bond 1.5`, `jointK` tầng trệt (`floorMax: 0`, đá `2.0`, gạch `1.8`). Các tầng trên dùng khối `g7uDoHead` đặc (`A/B` 4 tầng + mái kính vát `g7uShin`; `C–F` 3 tầng + mái vườn `g7uShin`) nên 1 quả ở 1/3 trên (`T`) chỉ chạm `3.4–4.5 %`.
- Biên máu trụ (`perTnt` gạch `222`, đá `246`):
  - Trụ gạch (`hp 366`): `1` TNT = `222` (`−144 HP`, đứng `0 %`); `2` TNT = `444` (`+78 HP`, gãy chắc).
  - Trụ đá (`hp 628`): `2` TNT = `492` (`−136 HP`, đứng vững); `3` TNT = `738` (`+110 HP`, gãy chắc cả Web & Unity).

## 4. Lời giải mẫu (16 trong 28 TNT, hai đợt)
1. **Đợt 1 (7 TNT):** `C:z+ [1]` ×2, `F:x+ [0]` ×2, `A:z+ [0]` ×3 → hạ sạch hai cánh gạch và nửa tháp trái (`web 28.9 %`, ~`48.4 %` khối lượng, `3/6` toà đổ `100 %`).
2. **Đợt 2 (9 TNT):** `B:z+ [1]` ×3, `D:z+ [1]` ×3, `E:x+ [1]` ×3 → hạ sạch nửa tháp phải và hai cánh đá (**`6/6` toà đổ, web `99.6 %` WIN / stack `88.4 %` WIN**).

## 5. Số đo (web + chồng bom `stack-patch.js`, v2 biến thể 1 — 02/01 10:46)
| Khối | Mối nối | TNT | Đứng yên 8 s | Lời giải 2 đợt (`solw`) | `oneWave` (10 TNT) | `Yw9` chồng bom (`9/28`) | `Yw10` chồng bom (`10/28`) | Cô lập 6 toà (12 hướng) | `T` 1 quả 1/3 trên |
|---|---|---|---|---|---|---|---|---|---|
| **87** | **146** | **28** | **0 gãy, 0 chết, trôi 0.001 m, 0 %** | **28.9 → 99.6 % WIN** (`7+9 = 16` TNT; `start == live`; stack `88.4 % WIN`) | **47.6 %** | **35.7–44.2 %** (tối đa 3/6 toà đổ) | **47.5 %** (tối đa 4/6 toà đổ) | **12/12 tự đổ `97–100 %`; 11/12 `0 %` domino** (`A_in` chạm `B` `67 %`, `0 %` `C–F`) | **A 3.4 %, C 4.5 %, D 4.5 %** |

- `check.js`: **0 fails** (`far 17.6 m`, `farT 17.2 m`, `padR 19 m`, `one 0 %`, `wrong 0.3 %`).
- `export-levels.js`: `87 bodies, 146 bonds, 6 base groups, 733 decor pieces (box/lit/ibox/ibush)`, JSON `96 KB` tại `unity/.loop/run/plan-3010/levels/cho-do/L92.json` kèm kế hoạch đợt `L92.txt` (`solw.js` khớp `0.0000 m`, `start == live`) và mã nguồn đầy đủ tại `cho-do/L92-src/`.

## 6. Tự phá (v2, có `stack-patch.js` mô phỏng chồng bom Unity)
- `1` TNT trụ gạch `C`: `0 %` (`C: 0 %`). `2` TNT chồng trụ đá `A`/`D`: `A` `4.4 %` (`19 %`), `D` `4.6 %` (`23 %`, cả hai toà vẫn đứng).
- `Yw9` (`9/28` TNT = 1/3 kho): `C(2)+F(2)+A(3)+B(2) = 44.2 %`, `A(3)+B(3)+D(3) = 37.5 %`, `C(2)+F(2)+A_in(3)+D(2) = 35.7 %`.
- `Yw10` (`10/28` TNT > 1/3 kho): `C(2)+F(2)+A(3)+B(3) = 47.5 %` (`D: 0 %, E: 0 %`).
- Cô lập 6 toà (cả hướng ra ngoài lẫn hướng vào trong): 12/12 hướng tự đổ gọn `97–100 %`; 11/12 hướng `0 %` domino sang mọi toà khác (riêng `A_in` quệt `B` `67 %` nhưng vẫn `0 %` sang `C–F`).
- `1` TNT tầng trên cùng (`m6phys T` proxy): `A (fl 4) = 3.4 %`, `C (fl 3) = 4.5 %`, `D (fl 3) = 4.5 %` (`<< 30 %`).

## 7. Rủi ro khi sang Unity (cần xác nhận qua `cho-do/L92.json`)
- Xác nhận trên Unity: `Yw9` (`9/28` TNT) đạt `0/3` thắng (`< 70 %`), `sol` `7+9` thắng `3/3` nhanh + `5/5` thật, `m6phys S` đạt `OK(tipped)` nhờ `shoveAll: 1` (`A/B 5.5`, `D/E 5.0`, `C/F 3.5`).
- Xác nhận khi `A` nổ hướng vào khe (`A_in`), kể cả nếu `A` kéo đổ `B` trên Unity thì `Yw9` tối đa vẫn `≤ 65 % < 85 %` và `0 %` lan sang `C–F`.
- Xác nhận bot mù `noise 1` (6 × 3) đạt dải Thường (`≥ 12/18`): `16/28` TNT dư tới `12` quả, trộn 2 chân gạch (2) + 4 chân đá (3) không phụ thuộc domino.

## 8. Gợi ý art
1. Hai nửa tháp trung tâm `A, B` đọc thành một toà hiện đại bị xẻ đôi: mặt ngoài gân dọc đá trắng ngà, mặt trong khe (`x+` của `A`, `x-` của `B`) kính xanh sáng có dải đèn vàng ấm và mái kính vát leo lên phía khe.
2. Bốn cánh vườn `C, D, E, F` đồng bộ đá trắng ngà + khung đồng + mái vườn xanh có bụi cây, phân biệt rõ trụ gạch đỏ (`C, F`) với trụ đá khối (`A, B, D, E`).
3. Nền quảng trường đá–đồng có dải đèn dẫn dọc khe `x = 0` giữa hai nửa tháp.

## 9. Lịch sử đo Unity
- **v1 (`1c932e81`, build 02/01 04:5x, ĐÃ GỠ):** hai nửa tháp 62 m (`A + B` chiếm ~86 % khối lượng) + 1 cánh đế `C` (~14 %). Trượt đợt 1 toàn diện: chính đợt 1 lời giải `Yw6` (`6/26`) **WIN 96.6 %**, cùng `cheapB12 / cheapB01 / cheapB02 / cheapA44` (`8/26`) đều **WIN 85.2–97.5 %** (`A 131/131, B 131/131, C 40–43/43`).
- **v2 (Biến thể 1, 02/01 10:46, Gemini U-354):** thiết kế lại toàn bộ từ thẻ theo chuẩn `cb-level-factory` (6 toà cân đều `15.71–17.30 %`: cặp tháp xẻ đôi trung tâm `A, B` đá khối 3 TNT + 4 cánh vườn lệch trục gồm 2 gạch 2 TNT `C, F` & 2 đá 3 TNT `D, E`; tổng 5 toà nặng nhất `84.29 % < 85 %`; `28` TNT; `Yw9` chồng bom `35.7–44.2 %`, `sol` `7+9 = 16/28` WIN `99.6 %`). Đã xuất vào `unity/.loop/run/plan-3010/levels/cho-do/L92.json` & `L92.txt` (mã nguồn `cho-do/L92-src/`) chờ Lead đo Unity (`do-unity/ket-qua-tong.md`).
