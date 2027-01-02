# Màn 99 · The Overture · phiếu (U-301 / U-354, thiết kế lại v2)

Bậc: **Thường (N)**. Bài: đọc chân gạch đỏ (2 TNT) ở cặp tháp mở màn phía trước và chân đá khối (3 TNT) ở vòng ba tháp hợp xướng phía sau quanh sân khấu nhạc giao hưởng + hạ trọn cả năm tháp ống đàn phong cầm. Slot 99. Kiểu nhà trong `lv/K99-pipes.js`: `g7uStage99` (quảng trường sân khấu hình tròn ốp đá travertine–viền đồng có cụm ống đàn biểu tượng và đèn sân khấu ấm, khối neo cố định), `g7uPipe99` (năm tháp ống đàn phong cầm độc lập thân `4.1×4.1×13.45 m`, ba tầng `g7uDoHead` bọc ống đàn tròn xen kẽ màu ấm – màu ngà và vương miện ống đàn bậc thang `g7uShin` nâng dần từ cánh trước lên tháp trung tâm). Không cơ chế mới, không toà xanh, không thùng đỏ, không tường màu xanh dương.
**Vị trí trong game: 98** (tệp vẫn là `L99`, bậc Thường, đứng giữa `L97 Triple Gate` [Khó, 97] và `L91 Confetti Row` [Rất dễ, 99]).
Trạng thái: **v2 (Biến thể 1) — ĐẠT trên web (02/01 12:13, `check.js` 0 lỗi, `10/10` hướng cô lập tự đổ `97–100 %` & `10/10` `0 %` domino, `solStack` `33.7 → 98.6 % WIN` (`5/5` tháp `100 %`), `Yw9` chồng bom Unity `37.2–43.0 %`, `Yw10` `47.4 %`, `T` trên cao `5.3 %` cả 5 tháp, `solw.js` khớp `0.0000 m`); đã xuất JSON vào `unity/.loop/run/plan-3010/levels/cho-do/L99.json` & `L99.txt` (mã nguồn tại `cho-do/L99-src/`) chờ Lead đo Unity.**

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Năm tháp ống đàn phong cầm màu ấm (vàng kem, hổ phách, san hô, đỏ gạch, đỏ đô) dàn đối xứng thành vòng khán đài hình cánh cung quanh sân khấu nhạc giao hưởng tròn ở chính giữa: hai tháp tiền cảnh chân gạch đỏ vương miện thấp (`A, E`), hai tháp cánh giữa chân đá khối vương miện vừa (`B, D`), và tháp chính giữa phía sau chân đá khối đội vương miện ống đàn cao nhất (`C`) |
| Thử đầu tiên | Đặt 1 quả vào trụ gạch tháp vàng kem gần nhất (`A`): tháp đứng yên (`0.1 %`). Chồng 2 quả vào trụ gạch đó thì `A` đổ gọn (`97–100 %`); chồng 2 quả vào trụ đá khối tháp cánh (`B/C/D`) thì tháp chỉ rụng kính sảnh và đứng vững (`5.4 %`) |
| Khoảnh khắc "à" | Hai tháp phía trước chân gạch đỏ (`A, E`) cần 2 quả, ba tháp vòng sau chân đá khối dày có mạch ngang (`B, C, D`) cần 3 quả; tổng 4 tháp nặng nhất chỉ đạt `81.04 % < 85 %` nên bắt buộc hạ đủ cả năm tháp mới thắng |
| Khoảnh khắc đã mắt | Đợt 1 (7 TNT) hạ gọn cặp tháp mở màn chân gạch (`A, E`) cùng tháp hợp xướng cánh trái (`B`, `33.5 %` web / `33.7 %` stack, `3/5` tháp `97–100 %`); đợt 2 (6 TNT) hạ nốt tháp chính giữa `C` và cánh phải `D` → **`97.2 %` web / `98.6 %` stack WIN (`5/5` tháp `100 %`)** đổ sạch quanh sân khấu nhạc |
| Vì sao có thể chưa xong | Chỉ chồng 2 quả lên trụ đá của `B/C/D`, hoặc bỏ sót 1 trong 5 tháp (`81.04 % < 85 %`) |
| `ftip` (thua) | **Back stone organ piers take three bombs.** (7 từ) |
| `dud` | "Brick takes two, stone takes three!" |

## 2. Bảng khối lượng, chịu lực & tầm ngã (chuẩn `cb-level-factory` §4.1)
Bố cục **khán đài giao hưởng 5 tháp đối xứng quanh sân khấu tròn `(0, 0)`**:
- Ở góc mở màn 45°, toạ độ ngang trên màn hình `u = (x − z) / √2` của năm tháp đối xứng hoàn toàn trái–phải quanh sân khấu và tháp trung tâm `C` (`u = 0`): `−14.14 (B), −8.34 (A), 0.00 (C), +8.34 (E), +14.14 (D)` (**`min Δu = 5.80 m`** → cả 5 tháp lộ trọn ngay góc mở, tạo đường vương miện ống đàn cao dần về tâm như khúc mở màn dàn nhạc).
- Khoảng cách tim–tim nhỏ nhất giữa hai tháp bất kỳ là **`14.63 m`** (`> 13.45 m` chiều cao thân vật lý), kèm khoảng hở hình học dương cả trên 4 hướng chéo (`+0.73 m`) lẫn 4 hướng trục (`+0.85 m`) → **10/10 hướng cô lập đạt `0 %` domino**.
- **Khác màn kề & các màn U-354 khác:** `L97` (vị trí 97, Khó) ba cổng phẳng xếp chồng chiều sâu; `L91` (vị trí 99, Rất dễ) hai dãy nhà phố thấp dính liền; `L98` vòng phố cổ 6 nhà quanh đài nước; `L93` quảng trường 5 toà án gạch quanh tháp đồng hồ tâm; `L92` cặp tháp xẻ đôi tâm + 4 cánh vườn; `L73` 6 nhà máy dây thùng đỏ. `L99` là **khán đài 5 tháp ống đàn tròn đối xứng quanh sân khấu tròn trống giữa**.

| Toà | x, z | Mặt bằng · Cao thân (vương miện) | Khối lượng % điểm | Chân tầng trệt | Số TNT cần | Hướng ngã | Ngã trúng ai |
|---|---|---|---|---|---|---|---|
| A (Tháp ống đàn vàng kem, trước–trái) | `+0.8, +12.6` | `4.1×4.1` · `13.45 m` (`15.9 m`) | **18.97 %** | Gạch đỏ (`bk`, `pw 1.28`, `pierTnt 2.05`, `hp 366`, `weak-tip`, `shove 5.0`, `shoveAll 1`, `jointK 1.70`) | **2** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`A_out`, `A_in`) |
| E (Tháp ống đàn hổ phách, trước–phải) | `+12.6, +0.8` | `4.1×4.1` · `13.45 m` (`15.9 m`) | **18.97 %** | Gạch đỏ (`bk`, `pw 1.28`, `pierTnt 2.05`, `hp 366`, `weak-tip`, `shove 5.0`, `shoveAll 1`, `jointK 1.70`) | **2** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`E_out`, `E_in`) |
| B (Tháp hợp xướng san hô, cánh trái) | `−12.8, +7.2` | `4.1×4.1` · `13.45 m` (`16.7 m`) | **20.69 %** | Đá khối (`concrete`, `pw 1.32`, `pierTnt 2.85`, `hp 603`, `weak-tip`, `shove 10.0`, `shoveAll 1`, `jointK 1.75`) | **3** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`B_out`, `B_in`) |
| D (Tháp hợp xướng đỏ gạch, cánh phải) | `+7.2, −12.8` | `4.1×4.1` · `13.45 m` (`16.7 m`) | **20.69 %** | Đá khối (`concrete`, `pw 1.32`, `pierTnt 2.85`, `hp 603`, `weak-tip`, `shove 10.0`, `shoveAll 1`, `jointK 1.75`) | **3** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`D_out`, `D_in`) |
| C (Đại phong cầm đỏ đô, tâm sau) | `−9.2, −9.2` | `4.1×4.1` · `13.45 m` (`17.6 m`) | **20.69 %** | Đá khối (`concrete`, `pw 1.32`, `pierTnt 2.85`, `hp 603`, `weak-tip`, `shove 10.0`, `shoveAll 1`, `jointK 1.75`) | **3** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`C_out`, `C_in`) |

- **Cộng thử cách rẻ nhất với 1/3 TNT (`9` trong `28` quả):**
  - **Cú ngã lớn nhất một tháp:** `B/C/D` = **`20.69 %`** (`<< 50 %`).
  - **Tổng 4 tháp nặng nhất (`B + C + D + A`):** **`81.04 % < 85 %`** → **bắt buộc phải hạ đủ cả 5 tháp mới thắng.**
  - Với `9` quả đợt 1: tối ưu nhất chỉ phá trọn được **3 trụ** (`A(2)+E(2)+B(3) = 7` quả, dư `2` quả đặt lên trụ đá không gãy `492 < 603 HP` → trần khối lượng **`58.6 %`**; hoặc `B(3)+C(3)+D(3) = 9` quả → **`62.1 %`**). Đo thật với `stack-patch.js` trên 4 tổ hợp `Yw9`: **`37.2–43.0 %`** (`<< 60 %`); kể cả `Yw10` (`10/28` TNT) cũng chỉ **`47.4 %`** (`4/5` tháp đổ, `D` đứng `0 %`). Cần tối thiểu **`13/28` TNT (`46.4 %`)** mới đủ phá cả 5 tháp.
- Góc xa nhất mục tiêu `farT = 17.5 m` (`≤ 17.7 m`), `far = 18.0 m` (`pad.r = 19 m`).

## 3. Vật liệu và bảng màu
- Giữ trọn bản sắc màu ấm tăng dần theo độ cao của `The Overture`: vàng kem `#F1D08F` (`A`), hổ phách `#EBA552` (`E`), cam san hô `#DC7450` (`B`), đỏ gạch ấm `#CA6044` (`D`), đỏ đô trầm `#B24A45` (`C`), ống đàn màu ngà `#FBEFD8` xen kẽ, vòng đồng vàng `#E4B858`, miệng ống tối `#362E2B`; sân khấu trung tâm đá travertine `#E8D8BC`/`#D2BE9C`, thảm đỏ nhung `#9C3D38`, đèn sân khấu vàng `#FFE2A2`. Không dùng màu xanh dương.
- Phân biệt rõ chân tầng trệt bằng mắt: hai tháp trước 2 TNT (`A, E`) dùng trụ gạch đỏ ấm `#B85C42`/`#92402C` cổ trắng; ba tháp vòng sau 3 TNT (`B, C, D`) dùng trụ đá khối thô 4 lớp mạch tối `#CDBFA8`/`#A39682`/`#7B7061` mũ viền đồng vàng.
- Chịu lực: 4 trụ góc mỗi tháp (`skin: { def: "glass" }` sảnh kính đối xứng 4 mặt), `weak-tip` + `shoveAll: 1` (đá `10.0`, gạch `5.0`), `u70.bond 1.5`, `jointK` tầng trệt (`floorMax: 0`, đá `1.75`, gạch `1.70`). Ba tầng trên dùng `g7uDoHead` đặc + vương miện `g7uShin` nên tổng khối giảm mạnh từ `242` xuống **`71`** (mối nối `524 → 120`, trang trí `896 → 836`) và `T` tầng trên chỉ **`5.3 %`** trên cả 5 tháp.
- Biên máu trụ (`perTnt` gạch `222`, đá `246`):
  - Trụ gạch (`hp 366`): `1` TNT = `222` (`−144 HP`, đứng `0.1 %`); `2` TNT = `444` (`+78 HP`, gãy chắc).
  - Trụ đá (`hp 603`): `2` TNT = `492` (`−111 HP`, đứng vững `5.4 %`); `3` TNT = `738` (`+135 HP`, gãy chắc cả Web & Unity).

## 4. Lời giải mẫu (13 trong 28 TNT, hai đợt)
1. **Đợt 1 (7 TNT):** `A:z+ [1]` ×2, `E:x+ [0]` ×2, `B:x+ [1]` ×3 → hạ sạch cặp tháp mở màn chân gạch và tháp cánh trái (`web 33.5 %` / `stack 33.7 %`, `3/5` tháp `97–100 %`).
2. **Đợt 2 (6 TNT):** `C:z+ [1]` ×3, `D:x+ [1]` ×3 → hạ nốt tháp trung tâm và cánh phải (**`5/5` tháp `100 %`, web `97.2 %` WIN / stack `98.6 %` WIN**).

## 5. Số đo (web + chồng bom `stack-patch.js`, v2 biến thể 1 — 02/01 12:13)
| Khối | Mối nối | TNT | Đứng yên 8 s | Lời giải 2 đợt (`solw`) | `oneWave` (10 TNT) | `Yw9` chồng bom (`9/28`) | `Yw10` chồng bom (`10/28`) | Cô lập 5 tháp (10 hướng) | `T` 1 quả 1/3 trên |
|---|---|---|---|---|---|---|---|---|---|
| **71** | **120** | **28** | **0 gãy, 0 chết, trôi 0.001 m, 0 %** | **33.5 → 97.2 % WIN** (`7+6 = 13` TNT; `start == live`; stack **`33.7 → 98.6 % WIN`** `5/5` tháp `100 %`) | **46.1 %** | **37.2–43.0 %** (tối đa 3/5 tháp đổ) | **47.4 %** (`4/5` tháp đổ, `D` `0 %`) | **10/10 tự đổ `97–100 %`; 10/10 `0 %` domino** | **5.3 %** cả 5 tháp (`A–E`) |

- `check.js`: **0 fails** (`far 18.0 m`, `farT 17.5 m`, `padR 19 m`, `one 0.1 %`).
- `export-levels.js`: `71 bodies, 120 bonds, 5 base groups, 836 decor pieces (cyl/lit/box/ibox)`, JSON `94 KB` tại `unity/.loop/run/plan-3010/levels/cho-do/L99.json` kèm kế hoạch đợt `L99.txt` (`solw.js` khớp `0.0000 m`, `start == live`) và mã nguồn đầy đủ tại `cho-do/L99-src/`.

## 6. Tự phá (v2, có `stack-patch.js` mô phỏng chồng bom Unity)
- `1` TNT trụ gạch `A`/`E`: **`0.1 %`** (`down 1 %`). `2` TNT chồng trụ đá `B`/`C`/`D`: **`5.4 %`** (`down 22 %`, cả ba tháp đứng vững).
- `Yw9` (`9/28` TNT = 1/3 kho): `A(2)+E(2)+B(3)+C(2) = 41.9 %`, `Yw9_AEB_in = 43.0 %`, `B(3)+C(3)+D(3) = 37.2 %`, `A(2)+E(2)+C(3)+D(2) = 41.9 %`.
- `Yw10` (`10/28` TNT > 1/3 kho): `A(2)+E(2)+B(3)+C(3) = 47.4 %` (`D: 0 %`).
- Cô lập 5 tháp (hướng ra ngoài & hướng vào trong): **10/10 hướng tự đổ gọn `97–100 %` và 10/10 hướng `0 %` domino** sang mọi tháp còn lại (kể cả `D:z+[0]` sau khi nâng `shove 10.0`, `KS 2.85`).
- `1` TNT tầng trên cùng (`m6phys T` proxy, `floor 3`): **`5.3 %`** trên cả 5 tháp `A–E` (`<< 30 %`).

## 7. Rủi ro khi sang Unity (cần xác nhận qua `cho-do/L99.json`)
- Xác nhận trên Unity: `Yw9` (`9/28` TNT) đạt `0/3` thắng (`< 70 %`), `sol` `7+6` thắng `3/3` nhanh + `5/5` thật, `m6phys S` đạt `OK(tipped)` nhờ `shoveAll: 1` (đá `10.0`, gạch `5.0`).
- So với v1 (`242` khối / `524` mối), v2 nhẹ hơn `3.4×` về vật lý (`71` khối / `120` mối), giữ nguyên toàn bộ chất thị giác ống đàn phong cầm + thêm sân khấu giao hưởng trung tâm.
- Xác nhận bot mù `noise 1` (6 × 3) đạt dải Thường (`≥ 12/18`): `13/28` TNT dư tới `15` quả, trộn 2 chân gạch (2) + 3 chân đá (3), cả 5 tháp lộ rõ ngay ở góc mở màn (`min Δu = 5.80 m`).

## 8. Gợi ý art
1. Năm tháp ống đàn tròn nổi rõ sọc ngà xen năm sắc ấm tăng dần từ tiền cảnh về tháp chính giữa (vàng kem → hổ phách → san hô → đỏ gạch → đỏ đô), có vòng đồng vàng và miệng ống tối trên đỉnh bậc thang.
2. Phân biệt rõ ngay bằng mắt: hai tháp mở màn phía trước chân gạch đỏ ấm (`A, E`) và ba tháp hợp xướng phía sau chân đá khối thô có mạch ngang và mũ viền đồng (`B, C, D`).
3. Sân khấu tròn travertine–đồng vàng có thảm đỏ nhung, năm ống đàn biểu tượng và hàng đèn vàng ấm nằm giữa năm tháp.

## 9. Lịch sử đo Unity
- **v1 (`acb623ba`, build 02/01 04:5x, ĐÃ GỠ):** bốn tháp ống đàn `61 / 49 / 31 / 19 m` (`D 41.3 %`, `C 29.3 %`, `B 18.4 %` xếp một hàng domino + `A 11 %`; `242` khối / `524` mối). Trượt luật đợt 1 bằng lối rẻ `9/28` (`≤ 1/3`): chân `D` `3+2` + chân `A` `2+2` = **WIN `93.4 %`** (`D 3+3, A 2+1` = **WIN `93.0 %`**) do `D` đổ kéo sạch `C` và `B`.
- **v2 (Biến thể 1, 02/01 12:13, Gemini U-354):** thiết kế lại toàn bộ từ thẻ theo chuẩn `cb-level-factory` (khán đài giao hưởng 5 tháp ống đàn đối xứng cân đều `18.97–20.69 %` quanh sân khấu tròn: 2 gạch 2 TNT `A, E` + 3 đá khối 3 TNT `B, C, D`; tổng 4 tháp nặng nhất `81.04 % < 85 %`; `28` TNT; `10/10` hướng cô lập tự đổ `97–100 %` & `10/10` `0 %` domino; `Yw9` chồng bom `37.2–43.0 %`, `sol` `7+6 = 13/28` WIN `97.2 %` web / `98.6 %` stack `5/5` tháp `100 %`; `71` khối / `120` mối). Đã xuất vào `unity/.loop/run/plan-3010/levels/cho-do/L99.json` & `L99.txt` (mã nguồn `cho-do/L99-src/`) chờ Lead đo Unity (`do-unity/ket-qua-tong.md`).
