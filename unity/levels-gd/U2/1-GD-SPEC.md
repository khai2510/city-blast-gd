# Màn 2 · Spire Belfry · phiếu bản làm lại 02/01/2027

Khai đặt lại tháp chuông ngày 02/01/2027: bỏ bốn chân hở, thân chạy thẳng xuống đất, thêm 4–5 tầng. Bậc hướng dẫn (T), slot 2. Kiểu tháp `g7uBellTower` (`lv/K02-belfry.js`), bố cục `lv/L2.js`. Phần "Bản cũ" ở cuối tả màn trước đó.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Tháp chuông gỗ 46 m cửa sổ sáng đèn vươn lên trước nhà thờ gỗ, hai nhà nông hai bên |
| Bài học | không dạy thêm; màn phá cho sướng sau Level 1 |
| Khoảnh khắc đã mắt | Cả tháp ngả ra sau, chóp nhọn đè dọc mái nhà thờ |
| `ftip` (thua) | **Break two posts on one side.** (PREP 02/01 22:5x rút từ "Break two tower posts on the same side.", 8 từ > 6 của TESTER §7; chỉ đổi trường này, sha256 JSON 54b1b28e → 8f5f9904) |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | Tâm (x, z) | Cỡ | Cao | Khối lượng | Cần |
|---|---|---|---|---|---|
| A tháp chuông | 0, 10 | 6.8 × 6.8, thon 5.9 ở giữa | 46 m (cũ 33,2) | khoảng 35 % | hai cột góc một bên, 2 quả mỗi cột |
| B nhà thờ | 0, -7.5 | 9 × 15 | 16 m | khoảng 29 % | hai cột góc trước, 2 quả mỗi cột |
| C, D nhà nông | ∓12, 3.3 | 7 × 7 | 13 m | khoảng 18 % mỗi nhà | hai cột góc trước, 1 quả mỗi cột |
Tầng trệt tháp kín, có cửa và cột góc dày trên đế đá. Thân từ 2 tầng lên 6 tầng. Giữ chóp, bốn tháp con, gác chuông.
Nhà thờ ngắn lại 3 m và lùi 1,5 m, hai nhà nông hẹp 2 m và dời ra 0,5 m: ở bố cục cũ, hạ hai nhà nông bằng 4 quả thì nhà nghiêng vào nhà thờ, kéo đổ cả tháp và thắng ngay (4/10 lượt).

## 3. TNT: 14 quả, lời giải 12 (tháp 4, nhà thờ 4, mỗi nhà nông 2)


## 4. Kết quả Unity (02/01/2027, `do-unity/0102-142330-c`, sha256 54b1b28e7393f59a…): ĐẠT
| Phép đo | Kết quả |
|---|---|
| Đứng yên | 0 mối gãy; khung 1080 x 0,16–0,79, y 0,20–0,80 |
| Lời giải | nhanh 3/3, thật 5/5 (97,9–100) |
| Lối ≤ 1/3 TNT (4 quả) | cao nhất 76,4, 0 lượt thắng |
| S / T | ngã đúng hướng, thật 5/5 / 12,8 |
| Bot mù | 18/18, vai mới 6/6, không lượt nào thắng đợt 1 |
Chờ Khai duyệt hình.

---

# Bản cũ (17/12/2026), đã thay

# Màn 2 · Spire Belfry · phiếu (U-40, làm lại L2 cho bản Unity)

Chặng: gỗ. Bậc: Dễ, T. Slot: 2. Thay `L02.json` "Pit Head".
Phiếu: Claude (lead) viết 17/12 → **Lead duyệt, gửi Khai** → Figma (U-41) → dựng (U-42).
Giữ nhịp hướng dẫn: **L2 là màn có thẻ BLAST** (đặt nhiều TNT rồi bấm nổ một lần), như bản hiện tại.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | **Break two tower legs on the same side.** (giữ nguyên câu báo thua của L2) |
| Cảm giác | "Tháp chuông gỗ cao vút đứng trên bốn chân. Bẻ hai chân phía sau, ngọn tháp đổ dài xuống mái nhà thờ." |
| Ấn tượng / khoảnh khắc "phê" | ngọn tháp nhọn 34 m ngả ra sau, chọc dọc sống mái nhà thờ gỗ, mái gãy đôi từ đầu tới cuối |
| Lần thử đầu thất bại vì | mỗi chân một quả ở hai phía đối nhau (hoặc 1 chân): tháp chùng xuống rồi đứng |
| Bom | **10 TNT** (RULES §3 slot 2–11: ≥ 10). Thắng mẫu: 8 TNT |
| Dải thắng lần đầu | T: 80–90 %; cổng 3/4/7 không áp cho T |
| Mới trong màn này | không (thẻ BLAST là hướng dẫn thao tác, đã có) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng (không sao chép) | nhà thờ gỗ vùng núi Đông Âu có tháp chuông ốp ván lợp sẫm, ngọn tháp kim rất mảnh, 4 tháp nhọn nhỏ ở 4 góc tầng chuông; tháp chuông đứng riêng trên cổng có 4 chân gỗ lớn. Không trùng 36 màn (L15 "Bell Tower Hall" là toà hội trường gạch có tháp chuông, khác dáng, khác vật liệu, cách xa 13 màn) |
| Phong cách + thời kỳ | kiến trúc gỗ dân gian Đông Âu thế kỷ 17–18, ván lợp (shingle) sẫm, gỗ súc |
| Dáng nhìn từ xa | một cây kim gỗ sẫm rất cao và mảnh, đứng trên cổng 4 chân, sau lưng là mái nhà thờ dốc đứng |
| 3 chi tiết đặc trưng | 1. 4 chân gỗ lớn có thanh chống chéo, lộ rõ dưới tháp (cổng đi qua được) · 2. tầng chuông mở có lan can + 4 tháp nhọn nhỏ ở góc · 3. ngọn kim ván lợp 12 m, đỉnh là quả cầu gỗ (U-46: bỏ thánh giá, theo góp ý U-44) |
| Tầng / chiều cao toà chính | chân 8 m + thân tháp 10 m + tầng chuông 4 m + kim 12 m ≈ **34 m** (gỗ ≥ 30 m) |
| Toà phụ | 3 toà: **nhà thờ gỗ súc** (đích, mái dốc 16 m) · 2 **nhà nông gỗ** đối xứng hai bên tháp (13 m, mái dốc cao) |
| Vật liệu | chỉ gỗ. Màu: ván lợp nâu sẫm gần đen, gỗ súc nâu mật ong, chân tháp nâu đỏ |
| Ảnh tham khảo | (1) tháp chuông gỗ kim mảnh ở làng núi; (2) cổng chuông gỗ 4 chân có mái lợp ván; (3) nhà thờ gỗ súc mái dốc nhiều lớp. Link chỉ lưu ở repo riêng |
| Khác màn kề | L1 (Pillar Stage): điện Đông Á thấp rộng trên lưới cột, 2 toà chéo. L3 (Clock House): hội trường ván trắng, tháp đồng hồ giữa mặt tiền dài, bố cục chữ U. U2 là bố cục trục chữ T, tháp đứng một mình phía trước |

## 3. Phương án vẽ (chọn 1)
| Phương án | Bài học | Kiến trúc | Đồ sộ | Cảm giác | Khác màn kề | Tổng |
|---|---|---|---|---|---|---|
| **a. Tháp chuông kim trên cổng 4 chân + nhà thờ** | 5 (4 chân, đổ về phía 2 chân) | 5 | 5 (34 m, mảnh) | 5 | 5 | **25** ✔ |
| b. Tháp canh lửa gỗ 4 chân + phố nhà gỗ | 5 | 3 | 4 | 4 | 2 (trùng kiểu L10 Fire Lookout) | 18 |
| c. Tháp nước gỗ trên giàn | 5 | 2 (không phải toà nhà, RULES §4) | 3 | 3 | 3 | 16 |

## 4. Bố cục và tọa độ
Trục z: tháp A ở trước trên trục, nhà thờ B phía sau cùng trục (chữ T), hai nhà nông C/D đối xứng hai bên tháp, mép trước thẳng hàng.
Camera xoay 45°: nhà thờ lệch khỏi đường nhìn qua tháp.
**U-46 (17/12):** chân tháp đổi 6 × 6 → **6 × 8 m** (x × z): ở góc 45° chân vuông có 1 chân nằm thẳng sau chân chéo đối diện (web che chân
sau-trái, đúng chân của thắng mẫu); 6 × 8 thì 4/4 lộ ở cả hai dấu góc (`unity/levels-gd/occ45.py`). Tháp lùi lên z = 10 để chân sau (z = 6)
vẫn cách nhà thờ 3 m. Nhà nông C/D dời z 4 → 3.5 để 2 cột góc mặt trước lộ ở cả hai dấu góc (z 2–3 thì chân tháp che; nhạy ±0.5 m, dựng xong chạy lại occ45).
Cột góc sau-ngoài của nhà nông phía xa camera bị thân tháp che: thắng mẫu dùng cặp cột mặt trước.

| Toà | Bộ dựng (đề xuất) | x | z | Kích thước | Cao | Vật liệu |
|---|---|---|---|---|---|---|
| A Tháp chuông trên cổng | `g7uBelfry` (mới) | 0 | 10 | chân 6 × 8 m (x ±3, z 6 / 14), thân 5 × 5 m | 34 m | gỗ |
| B Nhà thờ gỗ súc | `g7uLogChurch` (mới) | 0 | −6 | 9 × 18 m (dọc trục z) | 16 m | gỗ |
| C Nhà nông trái | `g7uFarmhouse` (mới) | −11.5 | 3.5 | 7 × 9 m | 13 m | gỗ |
| D Nhà nông phải | `g7uFarmhouse` | 11.5 | 3.5 | 7 × 9 m | 13 m | gỗ |
Pad tâm (0, 0), r 25; góc xa nhất ≈ 17.0 m (nhà nông, ≤ 17.7 m). Khoảng A → B: chân sau tháp z = 6, mép trước nhà thờ z = 3 (khe 3 m), kim cao 34 m
nên tháp đổ ra sau phủ trọn chiều dài nhà thờ (tới z ≈ −28, quá mép sau −15). Khe tháp – nhà nông 5 m, nhà nông – nhà thờ 3.5 m.
Thân: A ≈ 110, B ≈ 120, C/D ≈ 55 mỗi toà → ≈ 340 (≤ 450).

## 5. Kết cấu theo bài học
- A: 4 chân cách 6 m (ngang) / 8 m (dọc) (> 5 m): **mỗi TNT chỉ gãy 1 chân**. Luật nghiêng: 2 chân cạnh nhau cùng một mặt → tháp đổ về mặt đó.
  1 chân, hoặc 2 chân chéo nhau → tháp chùng, đứng (đúng câu báo thua). Thân tháp + tầng chuông + kim là khối rời đặt trên cổng.
- B: nhà thờ đứng trên dầm gỗ súc có cột ở 4 góc + giữa hai mặt dài; tháp đè lên làm gãy sống mái và đẩy sập vách (va chạm thường, không `hit7`).
  Không bị tháp đè thì cần 2 TNT (2 cột cạnh nhau một mặt).
- C, D: nhà khung gỗ 2 tầng, mỗi nhà 2 TNT ở 2 cột góc cùng mặt (cùng bài học); cặp lộ ở cả hai góc là cặp mặt trước (z = 8).

## 6. Khoảnh khắc nhận ra
1. Một quả dưới một chân tháp: tháp nghiêng nhẹ, đứng → "một chân chưa đủ".
2. Hai quả ở hai chân chéo: tháp sụt thẳng một chút, vẫn đứng → "phải cùng một phía".
3. Hai chân phía sau: tháp ngả về nhà thờ, phá luôn nhà thờ → "chọn phía để tháp đổ có ích".

## 7. Chuỗi wow (thắng mẫu, 1 lần BLAST, 8 TNT)
1. 2 TNT ở 2 chân sau của A; 2 TNT ở 2 cột góc mặt trước C; 2 TNT ở 2 cột góc mặt trước D; 2 TNT dự phòng ở 2 cột góc mặt trước B (phòng khi tháp lệch; hai cột này chỉ lộ một phần sau chân tháp / nhà nông, không bắt buộc).
2. C, D đổ về phía trước; tháp ngả ra sau, kim gỗ quất dọc sống mái nhà thờ, mái gãy đôi, hai vách dài đổ ra ngoài.
3. Tầng chuông rơi nguyên khối ở cuối nhà thờ, bụi dâng.
Thắng mẫu 8/10 TNT = 80 % (đúng dải 70–80 %, dù T không bắt buộc). Nếu tháp đè đủ, B chỉ cần 0 TNT: 6/10.

## 8. Tester (bài riêng)
| Bài | Ngưỡng |
|---|---|
| đứng yên 8 s | 0 gãy, 0 % |
| thắng mẫu (8 TNT, 1 BLAST) | ≥ 85 % |
| sai bài học: 1 TNT ở 1 chân A | A còn đứng (A sập < 30 %) |
| sai bài học: 2 chân chéo | A còn đứng |
| đúng: 2 chân sau A | A đổ, B mất ≥ 50 % |
| người chơi thường lần đầu | T: 80–90 % |
| Unity (vật lý U-31) | kim rơi thành khúc dài, không tan thành tấm mỏng |

## 9. Bảng cổng (RULES §9) — điền khi dựng
| # | Cổng | Ngưỡng | Kết quả | Đạt |
|---|---|---|---|---|
| 0 | phiếu + hình chốt | có, đã duyệt | | |
| A | lv.js check | exit 0 | | |
| 1 | đứng yên | 0 gãy, 0 % | | |
| 2 | 1 TNT | không đổ toà cần nhiều quả | | |
| 3 / 4 / 7 | | n/a (T) | | |
| 5 | sai bài học | < 80 % | | |
| 6 | bot thường lần đầu (≥ 10) | 80–90 % | | |
| 8 | tester AI (≥ 3) | dải bậc, phê ≥ 4/5 | | |
| 9 | perf | ≤ 450 khối | | |
| 10 | điểm kiến trúc | mỗi mục ≥ 4 | | |
| 11 | phê | sập lớn ≥ 50 %, dây chuyền A → B | | |

## 10. Điểm mở
- Ngọn kim mảnh (≤ 1.2 m ở đỉnh) dựng từ hộp xếp nhỏ dần; Unity hiện vẽ hộp (U-32 sẽ xuất mesh nhìn). Kiểm ở U-42 kim không bị gãy khi đứng yên.
- Đỉnh kim: quả cầu gỗ (U-46 bỏ thánh giá để tránh hẳn biểu tượng tôn giáo, góp ý U-44). Khai muốn giữ thánh giá đơn giản thì đổi lại, không ảnh hưởng vật lý.
