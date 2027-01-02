# Màn 73 · Fuse Alley · phiếu (U-301 / U-354, thiết kế lại v2.1)

Bậc **Thường (N)**. Bài **L5**: thứ tự nổ + đọc chân gạch/đá. Slot 73. Kiểu nhà trong `lv/K73-mills.js`: `g7uAlley73` (sân lát đá chữ V có rãnh giữa dẫn mắt dọc dây thùng), `g7uMill73` (nhà máy dệt gạch/đá khối 4 tầng), `g7uFuse73` (dây thùng đỏ hình chữ Y). Không cơ chế mới, không toà xanh.
**Vị trí trong game: 73** (bậc Thường, không đổi chỗ).
Trạng thái: **v2.1 (mở góc chữ V so le theo Lead 02/01 12:50) — ĐẠT trên web + `stack-patch.js` (02/01 13:06, giữ nguyên 6 toà & `30` TNT; đứng yên `0` gãy/`0.0012 m`/`0 %`, lời giải `1+6+8 = 15` TNT `95.4 %` web / `99.5 %` stack `6/6` toà `100 %`, `26/26` thùng nổ dây chuyền, `Yw10` tối ưu `36.8–40.0 %`, `T` trên cao `4.5–4.6 %`, `6/6` chân góc trong + thùng đầu nhánh lộ 100 % ở góc mở 45°); đã nộp lại `L73.json` + `L73.txt` + `L73-src/` vào `unity/.loop/run/plan-3010/levels/cho-do/` chờ Lead đo lại.**

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Sáu nhà máy gạch (3 toà chân gạch đỏ, 3 toà chân đá khối sáng màu dày hơn) đứng thành hai dãy so le hoàn toàn dọc hai bên ngõ đá rộng chạy thẳng về phía người chơi; dây thùng đỏ hình chữ Y rẽ vào đúng góc trong của cả sáu nhà |
| Thử đầu tiên | Một quả ở góc trong A3 chạm đầu dây thùng: cả 20 thùng nổ nối đuôi thành hình chữ Y dọc hai dãy nhà, làm nứt rạn góc trụ trong của cả sáu nhà nhưng chưa nhà nào sập |
| Khoảnh khắc "à" | Nhờ dây thùng đã làm suy yếu mỗi trụ góc trong đi ~1 quả TNT, nhà chân gạch chỉ còn tốn 2 quả (thay vì 3) và nhà chân đá tốn 3 quả (thay vì 4); không toà nào ngã trúng toà khác |
| Khoảnh khắc đã mắt | Đợt 1 đốt trọn dây 20 thùng lửa rực cả ngõ; đợt 2 hạ gọn 3 nhà gạch vào giữa ngõ; đợt 3 hạ nốt 3 nhà đá khối — sập sạch 96–100 % |
| Vì sao có thể chưa xong | Không đốt dây thùng thì tốn tới 21 quả (vẫn qua được với 30 TNT, nhưng sát hơn); hoặc rải đều 1–2 quả lên nhà đá khiến các nhà đá còn đứng |
| `ftip` (thua) | **Light the drums first.** (4 từ) |
| `dud` | "Light the drums to crack the corners!" |

## 2. Bảng khối lượng, chịu lực & tầm ngã (chuẩn `cb-level-factory` §4.1)
Hai dãy A (trái: `A1 (−14, −2) → A2 (−9, +6) → A3 (−4, +14)`, bước `dx = +5.0 m, dz = +8.0 m`) và B (phải đối xứng qua `x = z`: `B1 (−2, −14) → B2 (+6, −9) → B3 (+14, −4)`) **mở rộng hình chữ V về phía người chơi**:
- Trên màn hình ở góc mở 45° (`u = (x−z)/√2`), cả 6 nhà tách đều sang hai bên (`A3 −12.73, A2 −10.61, A1 −8.49 | B1 +8.49, B2 +10.61, B3 +12.73 m`, bước ngang `Δu = 2.12 m`): kiểm chiếu phối cảnh 3D (`FOV 34°, pitch 0.36 rad`) xác nhận **6/6 trụ góc trong bị dây thùng táp + 6/6 thùng đầu nhánh lộ trọn 100 % ngay góc mở** (không còn nhà trước che chân hai nhà sau như v2 song song).
- Khoảng hở trục X/Z trong tầm ngã giữ **0 va chạm trục (`axisHits = 0`)**: cùng hàng lệch `dx = 5.0 m / dz = 8.0 m > 4.4 m`, hai nhà gần trục khác dãy (`A3`/`B1` và `A1`/`B3`) cách nhau `28.0 m`; khoảng cách qua ngõ `A1↔B1 = 16.97 m`, `A2↔B2 = 21.21 m`, `A3↔B3 = 25.46 m` (`0 %` domino qua ngõ).

| Toà | x, z | Cao | Khối lượng % điểm | Chân tầng trệt | Số TNT cần (sau dây / nguội) | Hướng ngã | Ngã trúng ai |
|---|---|---|---|---|---|---|---|
| A1 | −14.0, −2.0 | 18.2 m (4 tầng) | **17.45 %** | Đá khối (`concrete`, `pw 1.50`, `pierTnt 3.9`, `hp 862`, `weak-tip`, `shove 3`, `shoveAll 1`) | **3** / 4 | `+x / −z` vào ngõ trống | Không trúng ai (đo cô lập: 0 toà khác đổ, `B1` cách `16.97 m`) |
| A2 | −9.0, +6.0 | 18.6 m (4 tầng) | **15.88 %** | Gạch (`bk`, `pw 1.35`, `pierTnt 2.9`, `hp 554`, `weak-tip`, `shove 3`, `shoveAll 1`) | **2** / 3 | `+x / −z` vào ngõ trống | Không trúng ai (đo cô lập: 0 toà khác đổ) |
| A3 | −4.0, +14.0 | 18.2 m (4 tầng) | **17.45 %** | Đá khối (`concrete`, `pw 1.50`, `pierTnt 3.9`, `hp 862`) | **3** (gồm quả châm dây) / 4 | `+x / −z` vào ngõ trống | Không trúng ai (đo cô lập: 0 toà khác đổ) |
| B1 | −2.0, −14.0 | 18.6 m (4 tầng) | **15.88 %** | Gạch (`bk`, `pw 1.35`, `pierTnt 2.9`, `hp 554`) | **2** / 3 | `−x / +z` vào ngõ trống | Không trúng ai (đo cô lập: 0 toà khác đổ, `A1` cách `16.97 m`) |
| B2 | +6.0, −9.0 | 18.2 m (4 tầng) | **17.45 %** | Đá khối (`concrete`, `pw 1.50`, `pierTnt 3.9`, `hp 862`) | **3** / 4 | `−x / +z` vào ngõ trống | Không trúng ai (đo cô lập: 0 toà khác đổ) |
| B3 | +14.0, −4.0 | 18.6 m (4 tầng) | **15.88 %** | Gạch (`bk`, `pw 1.35`, `pierTnt 2.9`, `hp 554`) | **2** / 3 | `−x / +z` vào ngõ trống | Không trúng ai (đo cô lập: 0 toà khác đổ) |

- **Cộng thử cách rẻ nhất với 1/3 TNT (`10` trong `30` quả):**
  - Châm dây trên góc trong A3 (`1`) + thêm `2` vào A3 (`= 3`, hạ A3 = `17.45 %`) + `2 × 3` vào 3 nhà gạch (`= 6`, hạ A2/B1/B3 = `47.64 %`) + `1` quả thừa (không đủ hạ A1 hay B2, cả hai đều cần 3 quả sau dây) → **tối đa 4/6 nhà = `65.1 %`** (`<< 85 %`, không thể thắng rẻ đợt 1!).
  - Nếu bỏ qua dây thùng (`10` quả nguội): tối đa 3 nhà gạch (`3 × 3 = 9` quả) = **`47.6 %`**.
  - **Cú ngã lớn nhất một nhà:** **`17.45 %`** (`<< 50 %`). Tổng 5 nhà nặng nhất: **`84.1 % < 85 %`** (phải hạ đủ 6 nhà hoặc gần sạch).
- Góc xa nhất mục tiêu `farT = 17.35 m` (`≤ 17.7 m`), `far = 17.67 m` (`pad.r = 19 m`). Dây cháy chữ Y gồm **26 thùng đỏ** (`tank`, bước `2.25–2.36 m`, 6 thùng đầu nhánh giữ nguyên khoảng lệch `±(2.65, −2.65)` so với tim nhà để táp đúng `−1` TNT trụ góc trong và 26/26 nổ nối đuôi).
- Khác màn bên: L72 là tháp vòm với hai toà phụ; L74 là tháp trong vỏ gạch; L81 vòng quảng trường; L85 cặp nhà cao–xưởng gỗ đan rổ không thùng đỏ.

## 3. Vật liệu và bảng màu
- Gạch đỏ nung `#A84E34`, ba nhà gạch quét vữa vàng kem `#E8CFA0`, ba nhà chân đá khối sáng `#EADFC6` / `#CDBE9F` có mạch tối (cùng ngôn ngữ trực quan chân đá như L81, L85), khung sắt xanh rêu `#2E4A40`, kính cửa sổ `#46606E` / sáng ấm `#FFDC96`, mái kính lấy sáng `#8FB9C4`, ống khói gạch nhỏ; 20 thùng đỏ là điểm nóng dọc ngõ lát đá `#C8BC9F` có rãnh tối `#8F8574`.
- Chịu lực: mỗi nhà 4 trụ góc, luật `weak-tip`, `shove 3`, `shoveAll 1` (theo `LEVEL-SKILL.md` để Unity đẩy đều toàn thân nhà khi mất trụ). Tầng trên là 3 khối `g7uDoHead` đặc + tầng áp mái `g7uShin` để 1 quả trên cao (`m6phys T`) không làm sập cả toà.
- Mỗi thùng đầu nhánh cách mặt trụ góc trong `0.55–0.75 m` → gây `185–258` sát thương (`~0.8–1.0` TNT) lên duy nhất trụ góc trong đó (3 trụ còn lại `0–16` sát thương):
  - Trụ gạch (`hp 554`): sau dây còn `322–369` → `1` TNT đứng vững, `2` TNT gãy chắc (dư `+74..+146 HP`). Nguội: `2` TNT đứng, `3` TNT gãy.
  - Trụ đá (`hp 862`): sau dây còn `604–656` → `2` TNT đứng vững, `3` TNT gãy chắc (dư `+83..+176 HP`). Nguội: `3` TNT đứng, `4` TNT gãy.

## 4. Lời giải mẫu (15 trong 30 TNT, ba đợt)
1. **Đợt 1 (1 TNT):** `A3:x+` trụ góc trong (`idx 1`) → kích nổ toàn bộ 20/20 thùng đỏ chữ Y, nứt góc trong cả 6 nhà, chưa nhà nào sập (`0.7 %`).
2. **Đợt 2 (6 TNT):** `A2:x+ [1]` ×2, `B1:z+ [0]` ×2, `B3:z+ [0]` ×2 → hạ sạch 3 nhà gạch (`A2 100 %, B1 100 %, B3 98 %`; `A1/A3/B2` đứng nguyên `0–1 %`).
3. **Đợt 3 (8 TNT):** `A1:x+ [1]` ×3, `A3:x+ [1]` ×2 (đã ăn 1 quả ở đợt 1), `B2:z+ [0]` ×3 → hạ sạch 3 nhà đá (**6/6 nhà 100 %, web `96.4 %` WIN**).

## 5. Số đo (web + `stack-patch.js`, v2.1 — 02/01 13:06)
| Khối | Mối nối | TNT | Đứng yên 8 s | Lời giải 3 đợt (web / stack) | `Yw10` tối ưu & ép dọc hàng (10/30, stack) | Thiếu bom sau dây | `T` 1 quả 1/3 trên (6/6 nhà) |
|---|---|---|---|---|---|---|---|
| **111** | **144** | **30** | **0 gãy, 0 chết, trôi 0.0012 m, 0 %** | **0.7 → 27.3 → 95.4 %** / **0.7 → 29.6 → 99.5 %** (`1+6+8 = 15` TNT; `26/26` thùng; `6/6` nhà `100 %`) | **30.0–40.0 %** (`Yw10_fuse_3brick_A3 40.0 %`, `exploit_B2_A2_B1 37.8 %`, `Yw10_fuse_3brick_A1 36.8 %`, `exploit_B1_B3_A2 35.2 %`) | **9.7 %** (gạch 1 TNT `1 %`, đá 2 TNT `22 %`) | **4.5–4.6 %** (`A1/A3/B2 4.5 %`, `A2/B1/B3 4.6 %`) |

- `simhost.js` + `stack-patch.js`: `111` khối (`26` thùng), `144` mối nối, `6` base groups (đủ `5` decks/`shoveAll:1`), `1392` trang trí, `far 17.67 m`, `farT 17.35 m`, `padR 19 m`, JSON `144.3 KB` tại `unity/.loop/run/plan-3010/levels/cho-do/L73.json` (kèm `L73.txt` `start == live` 100 % và mã nguồn `L73-src/{L73.js, K73-mills.js, L73.txt}`).
- Cô lập 6 nhà × 4 góc (`24` hướng): `24/24` tự đổ `100 %`; cả `A1→B1` và `B1→A1` qua ngõ `16.97 m` đều `0 %` domino; 4 hướng xiên dọc cùng hàng (`B1↔B2↔B3`) chỉ quẹt nhẹ một nhà kế và ép tổ hợp 10 TNT vẫn chỉ `35.2–37.8 % << 85 %`.

## 6. Tự phá (v2.1)
- 1 quả đốt toàn bộ 26 thùng đỏ: `0.7 %`, 0 nhà ngã.
- `Yw10` (10/30 TNT trong 1 đợt, cả lối dùng dây lẫn ép quẹt dọc hàng): cao nhất **`40.0 %`** (`stack-patch.js`, `<< 85 %`).
- Thiếu bom sau dây (1 TNT gạch `A2/B1`, 2 TNT đá `A1/B2`): `9.7 %` (đứng vững).
- 1 quả vào tầng 3 (`1/3` trên cùng): `4.5–4.6 %` cả 6 nhà (`<< 50 %`).

## 7. Rủi ro khi sang Unity (cần xác nhận qua `cho-do/L73.json`)
- Xác nhận trên Unity: `Yw10` (`10/30` TNT) ở cả nhịp nhanh lẫn nhịp thật đều `< 70 %` (0/3 thắng), và không có mảnh `g7uDoHead` bay quá xa làm đổ toà đối diện qua ngõ 15 m.
- Xác nhận bot mù `noise 1` (6 × 3) đạt dải Thường (`≥ 12/18`): dự kiến rất thoáng vì kể cả không dùng dây cũng chỉ tốn `21/30` TNT, còn trúng dây chỉ tốn `15–16/30` TNT.
- Xác nhận `shove 3, shoveAll 1` cho `m6phys S` đạt `OK(tipped)` 5/5 ở nhịp thật và `T ≤ 15 %`.

## 8. Gợi ý art
1. Ngõ nhà máy cũ sáng rõ: gạch đỏ nung xen vữa kem, 3 toà chân đá khối sáng mạch sâu phân biệt ngay ở tầng trệt với 3 toà chân gạch đỏ.
2. Dây 20 thùng đỏ hình chữ Y là điểm nóng nổi bật nhất màn; rãnh đá giữa ngõ dẫn mắt từ đầu dây vào cả hai dãy nhà.
3. Khung cửa sổ vòm sắt xanh rêu, mái kính lấy sáng và ống khói gạch tạo hình khối nhà máy đặc trưng.

## 9. Lịch sử đo Unity
- **v1 (`f51b3fd1`, build 02/01 04:5x, ĐÃ GỠ):** 6 nhà cao 29–39 m cách nhau ngõ 1.7 m, `pierTnt 1.25`. Trượt đợt 1: `Yw7` (7/28) **WIN 90.9 % / 92.5 %**, `Yw9` **WIN 91.7 %** do dãy A ngã qua ngõ kéo luôn dãy B.
- **v2 (Biến thể 1, 02/01 10:01, Gemini U-354):** Đạt trọn bộ số trên Unity (`0102-114957-b`: đứng yên `144→144`, khung `x 0.066–0.934 y 0.305–0.723`, lời giải `3/3` + thật `5/5`, `Yauto1 0/2 48.8`, `Yw10 0/1 38.6`, `m6phys S` thật `5/5`, `T 4.5`, bot mù `n1 18/18` đợt1 `0`). **Lead 02/01 12:50 trả về chỉnh hình:** ở góc mở 45°, hai nhà trước `A3`/`B3` che hết chân hai nhà sau ở mỗi bên (vì cả 3 nhà cùng nằm trên một đường `u = ±10.61 m`).
- **v2.1 (02/01 13:06, mở chữ V so le theo Lead 12:50):** giữ nguyên 6 nhà máy (`g7uMill73`), `pierTnt` (`2.9 / 3.9`), `shove 3 / shoveAll 1`, `30` TNT và cơ chế dây thùng chữ Y; mở hai dãy thành hình chữ V đối xứng (`A1 (−14,−2), A2 (−9,+6), A3 (−4,+14)`; `B1 (−2,−14), B2 (+6,−9), B3 (+14,−4)`) để 6/6 trụ góc trong + 6/6 thùng đầu nhánh lộ trọn 100 % ở góc mở 45° (`Δu = 2.12 m`, `0` va chạm trục X/Z, `A1↔B1 = 16.97 m`, `farT = 17.35 m`). Đã nộp lại `L73.json` + `L73.txt` + `L73-src/` vào `cho-do/` chờ Lead đo lại.
