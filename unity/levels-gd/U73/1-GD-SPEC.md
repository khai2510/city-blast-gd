# Màn 73 · Fuse Alley · phiếu (U-301 / U-354, thiết kế lại v2)

Bậc **Thường (N)**. Bài **L5**: thứ tự nổ + đọc chân gạch/đá. Slot 73. Kiểu nhà trong `lv/K73-mills.js`: `g7uAlley73` (sân lát đá có rãnh giữa dẫn mắt dọc dây thùng), `g7uMill73` (nhà máy dệt gạch/đá khối 4 tầng), `g7uFuse73` (dây thùng đỏ hình chữ Y). Không cơ chế mới, không toà xanh.
**Vị trí trong game: 73** (bậc Thường, không đổi chỗ).
Trạng thái: **v2 (Biến thể 1) — ĐẠT trên web (02/01 10:01, `check.js` 0 lỗi, 6/6 toà cô lập 0 domino, `Yw10` tối ưu 39.1 % web / ≤ 67 % Unity, `T` trên cao 4.5–4.6 %); đã xuất JSON vào `unity/.loop/run/plan-3010/levels/cho-do/L73.json` chờ Lead đo Unity.**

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
Hai dãy A (trái, `z − x = +15.0`) và B (phải, `x − z = +15.0`) đặt trên **6 dải x và 6 dải z rời nhau 100 %** (`−12.5, −7.5, −2.5, +2.5, +7.5, +12.5`, mặt bằng `4.4 × 4.4 m` → hở ròng `0.6 m` trên cả hai trục, ngõ rộng ~15 m). **Mọi toà ngã theo bất kỳ trục nào (`±x, ±z` hoặc chéo vào ngõ) đều KHÔNG chạm toà nào khác.**

| Toà | x, z | Cao | Khối lượng % điểm | Chân tầng trệt | Số TNT cần (sau dây / nguội) | Hướng ngã | Ngã trúng ai |
|---|---|---|---|---|---|---|---|
| A1 | −12.5, +2.5 | 18.2 m (4 tầng) | **17.45 %** | Đá khối (`concrete`, `pw 1.50`, `pierTnt 3.9`, `hp 862`, `weak-tip`, `shove 3`, `shoveAll 1`) | **3** / 4 | `+x / −z` vào ngõ trống | Không trúng ai (đo cô lập: 0 toà khác đổ) |
| A2 | −7.5, +7.5 | 18.6 m (4 tầng) | **15.88 %** | Gạch (`bk`, `pw 1.35`, `pierTnt 2.9`, `hp 554`, `weak-tip`, `shove 3`, `shoveAll 1`) | **2** / 3 | `+x / −z` vào ngõ trống | Không trúng ai (đo cô lập: 0 toà khác đổ) |
| A3 | −2.5, +12.5 | 18.2 m (4 tầng) | **17.45 %** | Đá khối (`concrete`, `pw 1.50`, `pierTnt 3.9`, `hp 862`) | **3** (gồm quả châm dây) / 4 | `+x / −z` vào ngõ trống | Không trúng ai (đo cô lập: 0 toà khác đổ) |
| B1 | +2.5, −12.5 | 18.6 m (4 tầng) | **15.88 %** | Gạch (`bk`, `pw 1.35`, `pierTnt 2.9`, `hp 554`) | **2** / 3 | `−x / +z` vào ngõ trống | Không trúng ai (đo cô lập: 0 toà khác đổ) |
| B2 | +7.5, −7.5 | 18.2 m (4 tầng) | **17.45 %** | Đá khối (`concrete`, `pw 1.50`, `pierTnt 3.9`, `hp 862`) | **3** / 4 | `−x / +z` vào ngõ trống | Không trúng ai (đo cô lập: 0 toà khác đổ) |
| B3 | +12.5, −2.5 | 18.6 m (4 tầng) | **15.88 %** | Gạch (`bk`, `pw 1.35`, `pierTnt 2.9`, `hp 554`) | **2** / 3 | `−x / +z` vào ngõ trống | Không trúng ai (đo cô lập: 0 toà khác đổ) |

- **Cộng thử cách rẻ nhất với 1/3 TNT (`10` trong `30` quả):**
  - Châm dây trên góc trong A3 (`1`) + thêm `2` vào A3 (`= 3`, hạ A3 = `17.45 %`) + `2 × 3` vào 3 nhà gạch (`= 6`, hạ A2/B1/B3 = `47.64 %`) + `1` quả thừa (không đủ hạ A1 hay B2, cả hai đều cần 3 quả sau dây) → **tối đa 4/6 nhà = `65.1 %`** (`<< 85 %`, không thể thắng rẻ đợt 1!).
  - Nếu bỏ qua dây thùng (`10` quả nguội): tối đa 3 nhà gạch (`3 × 3 = 9` quả) = **`47.6 %`**.
  - **Cú ngã lớn nhất một nhà:** **`17.45 %`** (`<< 50 %`). Tổng 5 nhà nặng nhất: **`84.1 % < 85 %`** (phải hạ đủ 6 nhà hoặc gần sạch).
- Góc xa nhất mục tiêu `farT = 15.4 m` (`≤ 17.7 m`), `far = 15.7 m` (`pad.r = 19 m`). Dây cháy chữ Y gồm **20 thùng đỏ** (`tank`, khoảng cách `2.30–2.36 m` đảm bảo 0 chạm lúc spawn và 20/20 nổ nối đuôi).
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

## 5. Số đo (web, v2 biến thể 1 — 02/01 10:01)
| Khối | Mối nối | TNT | Đứng yên 8 s | Lời giải 3 đợt | `oneWave` (7 TNT) | `Yw10` tối ưu (10/30) | Cô lập 6/6 toà | `T` 1 quả 1/3 trên |
|---|---|---|---|---|---|---|---|---|
| **105** | **144** | **30** | **0 gãy, 0 chết, trôi 0.001 m, 0 %** | **0.7 → 26.1 → 96.4 %** (`1+6+8 = 15` TNT; cả 6 nhà 100 %) | **27.3 %** | **39.1 %** (4/6 nhà đổ; A1, B2 đứng nguyên 1 %) | **6/6: 0 toà khác đổ** (20/20 thùng nổ) | **A1 4.5 %, A2 4.6 %** |

- `check.js`: **0 fails** (`far 15.7 m`, `farT 15.4 m`, `padR 19 m`).
- `export-levels.js`: `105 bodies, 144 bonds, 6 base groups (mỗi nhóm đủ 5 decks nhờ shoveAll:1), 1390 decor pieces`, JSON `143 KB` tại `unity/.loop/run/plan-3010/levels/cho-do/L73.json` (kèm mã nguồn `L73.js`, `K73-mills.js` và kế hoạch đợt `L73.txt` trong `cho-do/L73-src/`).

## 6. Tự phá (v2)
- 1 quả đốt toàn bộ 20 thùng đỏ: `0.7 %`, 0 nhà ngã (`A1..B3` chỉ `0–1 %`).
- `Yw10` (10/30 TNT trong 1 đợt, tối ưu bằng dây + 3 nhà gạch + A3): chỉ hạ được 4/6 nhà (`39.1 %` web, trần lý thuyết Unity `~66 % << 85 %`).
- Cô lập từng nhà 1 (`A1, A2, A3, B1, B2, B3`): mỗi nhà đổ `100 %`, 5 nhà còn lại đứng nguyên `0–1 %` (0 domino).
- 1 quả vào tầng 3 (`1/3` trên cùng): `A1 = 4.5 %`, `A2 = 4.6 %` (`<< 50 %`).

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
- **v2 (Biến thể 1, 02/01 10:01, Gemini U-354):** thiết kế lại toàn bộ (6 nhà 18.2–18.6 m trên 6 dải x/z rời nhau 100 %, ngõ 15 m, 3 gạch `pierTnt 2.9` + 3 đá `pierTnt 3.9`, dây chữ Y 20 thùng, `shove 3` + `shoveAll 1`, 30 TNT). Đã xuất vào `unity/.loop/run/plan-3010/levels/cho-do/L73.json` chờ Lead đo Unity (`do-unity/ket-qua-tong.md`).
