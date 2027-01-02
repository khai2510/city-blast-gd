# Màn 1 · Pillar Stage · phiếu bản làm lại 02/01/2027

Khai đặt lại màn này ngày 02/01/2027: một chùa lớn và hai chùa nhỏ, dạy hết tutorial trong một màn, chùa lớn để người chơi tự phá. Bậc hướng dẫn (T), slot 1. Kiểu nhà `g7uGreatTemple`, `g7uShrine` (`lv/K01-temples.js`), bố cục `lv/L1.js`. Phần "Bản cũ" ở cuối tả màn trước đó.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Chùa lớn năm tầng đứng thẳng trên đất, mái xanh đen chồng lớp; bên trái là chùa nhỏ trên sáu cột hở, thấy ngay chỗ đặt TNT |
| Bài dạy | Đặt TNT, chạm lại thành ×2, vuốt xoay, tìm ra chùa nhỏ 2 khuất sau chùa lớn, BLAST |
| Cảm giác | Học xong thì hai chùa nhỏ đổ, còn nguyên chùa lớn cho mình |
| Khoảnh khắc đã mắt | Chùa lớn 36 m ngả cả năm tầng mái |
| `ftip` (thua) | **Posts hold it up. Stack TNT!** (PREP 02/01 22:5x rút từ "Posts hold it up. Stack TNT on one.", 8 từ > 6 của TESTER §7; chỉ đổi trường này, sha256 JSON e1473f1a → 226b06cb) |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | Tâm (x, z) | Cỡ | Cao | Khối lượng | Cột | Cần |
|---|---|---|---|---|---|---|
| A chùa lớn | 6.4, 1.2 | 14.4 × 9.6 (cũ 12 × 7) | 36,1 m (cũ 30,7) | 66 % | 10 cột 1.1 m quanh tầng trệt | hai cột cạnh nhau, 2 quả mỗi cột |
| B chùa nhỏ 1 | -9.8, 7.4 | 5.3 × 4.1 | 13,9 m | 19 % | 6 cột 1.0 m | 2 quả một cột (×2) |
| C chùa nhỏ 2 | -1.5, -13.1 | 4.7 × 3.5 | 13,9 m | 15 % | 6 cột 0.75 m | 1 quả |
C bị che ở góc mở là cố ý: bài dạy bắt vuốt xoay. Xoay 90° về bên nào cũng thấy rõ chân.

## 3. Toạ độ bài dạy
| Bước | Chạm |
|---|---|
| 1 | B, cột giữa mặt z+: (-9.80, 1.75, 10.20) |
| 2 | chạm lại đúng điểm đó, thành ×2 |
| 3 | vuốt xoay 90°, trái hay phải đều được |
| 4 | C, cột góc x-/z-: mặt z- (-4.10, 1.75, -15.48), hoặc mặt x- (-4.48, 1.75, -15.10) |
| 5 | BLAST |

## 4. TNT: 15 quả = 3 dạy + 12 chơi (lời giải chùa lớn 4 quả)

## 5. Cách đo lối rẻ của riêng màn này
Lối rẻ đo **từ trạng thái sau bài dạy**, không đo từ đầu màn. Lý do: trong game, ba quả đầu bị bài dạy giữ đúng chỗ, chạm ngoài chỗ chỉ thì bị bỏ qua, nên người chơi không đi được các lối 3–4 quả tự do lúc mở màn. Đo tự do từ đầu thì có lối 4 quả làm chùa lớn ngã đè cả hai chùa nhỏ.
Điều kiện: 1 và 2 quả ở mọi cột không thắng; 4 quả thắng là đúng ý thiết kế.
**Nếu U-361 cho đặt tự do trong lúc dạy thì phải đo lại.**


## 6. Kết quả Unity (02/01/2027, sha256 e1473f1adeaf317838a72aa4eb59ff25db756b959aea025d167a928f08327437): ĐẠT theo mục 5
| Phép đo | Kết quả | Phiên `do-unity/` |
|---|---|---|
| Đợt dạy, 24 lượt (12 chạm mặt z-, 12 mặt x-) | 24/24 đổ cả hai chùa nhỏ, chùa lớn không mất khối nào, còn 18,7–20,4 % | 0102-144518-c |
| Lời giải đủ màn | nhanh 3/3, thật 5/5 (98,7–99,8) | 0102-144518-c |
| Sau bài dạy, 2 quả ở từng cột trong 10 cột | 30 lượt, 0 thắng | 0102-144539 |
| Sau bài dạy, 1 quả ở từng cột | 30 lượt, 0 thắng (đo ở bản 14 TNT, cùng nhà) | 0102-143119-b |
| Bot mù sau bài dạy, 12 quả | 18/18, vai mới 6/6, dùng 8,0/12 quả (67 %) | 0102-144539 |
| S / T | ngã đúng hướng, thật 5/5 ở cả hai bản / 4,5 | cả hai |
| Đứng yên | 0 mối gãy | 0102-143119-b |
Trạm đo ghi "TRƯỢT" cho bản sau bài dạy vì lời giải 4/12 quả thắng trong một đợt; mục 5 cho phép điều này. 12/18 lượt bot hạ chùa lớn ngay đợt đầu, đều ở vai thường và giỏi; vai mới không lượt nào.
Bản sau bài dạy được dựng riêng (chỉ còn chùa lớn, `SAUDAY=1` trong `lv/L1.js`), nên không có mảnh vỡ của hai chùa nhỏ trên sân, và điểm tính trên riêng chùa lớn (khó hơn thật một chút).
**Còn phải đo:** khi U-361 nối tutorial xong, lượt Claude đo lại 6 ván vai mới từ sau bài dạy, có mảnh vỡ thật của hai chùa nhỏ trên sân.
Chờ Khai duyệt hình.

---

# Bản cũ (17/12/2026), đã thay

# Màn 1 · Pillar Stage · phiếu (U-40, làm lại L1 cho bản Unity)

Chặng: gỗ. Bậc: Dễ, T (hướng dẫn). Slot: 1. Thay `L01.json` "Twin Mills".
Phiếu: Claude (lead) viết 17/12 → **Lead duyệt, gửi Khai** → Figma mặt đứng (U-41) → dựng (U-42).
Giữ nhịp hướng dẫn của bản hiện tại: **L1 dạy chạm đúp** (`dbl: true`, tay chỉ là gợi ý duy nhất được phép, RULES §7).

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | **A post holds a building up. Hit the posts.** (giữ nguyên câu báo thua của L1) |
| Cảm giác | "Cả toà nhà đứng trên một rừng cột gỗ. Phá hai cột là nó trượt khỏi sàn." |
| Ấn tượng / khoảnh khắc "phê" | Đại điện trượt khỏi sàn cột, mái lớn cong vút rơi nguyên khối xuống sân, đè sập cổng gỗ bên cạnh |
| Lần thử đầu thất bại vì | đặt TNT lên vách điện (trên cao): chỉ bung vài tấm ván, điện vẫn đứng |
| Bom | **4 TNT** (RULES §3 slot 1). Thắng mẫu: 2 TNT |
| Dải thắng lần đầu | T: 80–90 % (RULES §2); cổng 3/4/7 không áp cho T (Lead 09/12) |
| Mới trong màn này | không (gỗ là vật liệu đầu tiên) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng (không sao chép) | điện gỗ trên sườn đồi có sàn gỗ lớn đứng trên lưới cột cao, giằng ngang nhiều tầng (kiểu chùa gỗ cổ Nhật Bản xây trên vách núi). Không trùng 36 màn hiện có (không có điện trên lưới cột nào); khác hẳn chùa nhiều tầng mái (Five Eaves, web) |
| Phong cách + thời kỳ | kiến trúc gỗ Đông Á cổ, mái ngói cong, đầu đao |
| Dáng nhìn từ xa | một khối mái lớn cong vút nằm trên một "rừng cột" sẫm màu; phần dưới thưa, phần trên nặng |
| 3 chi tiết đặc trưng | 1. lưới cột gỗ cao 12 m, 3 tầng xà giằng ngang (nuki) · 2. sàn gỗ chìa ra trước có lan can · 3. mái cong lớn, đầu đao vểnh ở 4 góc |
| Tầng / chiều cao toà chính | lưới cột 12 m + điện 2 tầng (2 × 5 m) + mái 8 m ≈ **30 m** (gỗ ≥ 30 m, RULES §4) |
| Toà phụ | 1 toà: **cổng lầu gỗ 2 tầng** (cổng kiểu tam quan gỗ, 13 m, đứng trên 8 cột) |
| Vật liệu | chỉ gỗ (`wpost` cột/xà, `wwall`/`mdW` vách ván, `g7roofL` mái). Màu: cột sẫm nâu đỏ, vách gỗ sáng, mái xám xanh |
| Ảnh tham khảo | (1) sàn gỗ trên lưới cột ở sườn núi, nhìn chéo từ dưới; (2) chi tiết xà giằng xuyên cột; (3) cổng lầu gỗ hai tầng mái cong. Chỉ lưu link trong repo floormen riêng, không đưa ảnh vào repo public |
| Khác màn kề | L2 (Spire Belfry): tháp gỗ ván sẫm kiểu Đông Âu, bố cục trục chữ T, bài "hai chân cùng một phía". U1 là điện thấp rộng trên lưới cột, 2 toà đặt chéo |

## 3. Phương án vẽ (chọn 1)
| Phương án | Bài học | Kiến trúc | Đồ sộ | Cảm giác | Khác màn kề | Tổng |
|---|---|---|---|---|---|---|
| **a. Điện trên lưới cột + cổng lầu** | 5 (cột lộ rõ, phá cột là đổ) | 5 | 4 | 5 (trượt khỏi sàn) | 5 | **24** ✔ |
| b. Hai nhà sàn dài (nhà sàn Tây Nguyên) | 5 | 4 | 3 (thấp, < 30 m) | 3 | 4 | 19 |
| c. Lầu canh gỗ trên 4 cột cao | 4 | 3 | 4 | 3 | 2 (giống L2: tháp trên chân) | 16 |

## 4. Bố cục và tọa độ
**U-46 (17/12):** điện A ở giữa-trước, cổng B **sau-phải** (không còn đứng trước A). Không yaw riêng (CAM-ONE); camera mở màn kết thúc ở góc xoay 45°.
Camera nhìn từ phía +z, nên toà nào đứng trước (+z) cột của A trong dải chéo 45° đều che cột; B đặt sau A thì không che được cột nào, ở cả hai dấu góc
(web +X+Z và Unity cũ −X+Z, xem U-12a). Cột của B (phụ) nhìn qua rừng cột A: lộ 8/8 ở góc web, 1/8 ở góc Unity cũ (đặt bên trái thì ngược lại);
chọn bên phải vì U-12a đưa camera Unity về góc web. Thắng mẫu không cần TNT ở B (A đè). Lưới cột đổi 4 × 3 cách 4.5 m → **4 × 2, cách 4.6 m (x) × 6.2 m (z)**: lưới vuông ở góc 45° có cột nằm
thẳng hàng sau cột khác theo đường chéo (6/12 cột bị chính cột của A che, kiểm bằng `unity/levels-gd/occ45.py`); với 4.6 × 6.2 thì không cặp cột nào thẳng hàng.


| Toà | Bộ dựng (đề xuất) | x | z | Kích thước | Cao | Vật liệu |
|---|---|---|---|---|---|---|
| A Đại điện trên sàn cột | `g7uStage` (mới) | 0 | 2 | sàn 15 × 8 m (+ hiên chìa trước), lưới cột 4 × 2: x −6.9 / −2.3 / 2.3 / 6.9, z −3.1 / 3.1 (cách 4.6 × 6.2 m); điện 12 × 7 m | 30 m | gỗ |
| B Cổng lầu | `g7uGate` (mới) | 8 | −8.5 | 8 × 5 m, 8 cột (4 × 2, cách 2.6 / 5 m) | 13 m | gỗ |
Pad tâm (0, 0), r 25; góc xa nhất ≈ 17.0 m (mái B, ≤ 17.7 m, D-blast-PAD). Khe A–B 3.5 m theo z (sàn A z −2 … 6, mái B z −11.5 … −5.5; ≥ 2.5 m). A đổ về sau-phải (+x/−z) thì điện + mái 30 m phủ trọn B.
Thân: A ≈ 140 khối, B ≈ 50 khối (≤ 270 / toà, ≤ 450 / màn).

## 5. Kết cấu theo bài học
- A: điện (2 tầng + mái) là **một khối rời** (`bg` riêng) đặt lên sàn; sàn + lưới cột là khối thứ hai. Cột cách 4.6 m theo x (< 5 m): 1 TNT giữa 2 cột kề trong một hàng làm gãy cả hai; hai hàng cách 6.2 m (> 5 m) nên 1 quả không gãy cột hàng kia.
- Luật nghiêng (tip, như L1–5 hiện tại): mất 2 cột cạnh nhau ở cùng một mép → sàn nghiêng về mép đó, điện trượt xuống.
- Vách điện (`wwall`/`mdW`) yếu nhưng **không chịu lực**: TNT lên vách chỉ bung ván (đúng câu "hit the posts").
- Mái là khối nặng một mảnh (rơi nguyên), không `drop7` (chưa tới slot 51).
- B: 8 cột, 1 TNT ở 2 cột góc là đổ.

## 6. Khoảnh khắc nhận ra (không chữ, không mũi tên)
1. TNT lên vách điện: vài tấm ván bay, điện đứng yên → "vách không giữ nhà".
2. TNT dưới chân, giữa hai cột: hai cột gãy, cả sàn chúi xuống → "cột giữ nhà".
3. Phá cột ở góc gần cổng (sau-phải): điện đổ về phía cổng và kéo luôn cổng → "đổ về phía cột bị phá" (gieo trước cho L2).

## 7. Chuỗi wow (thắng mẫu, 1 lần BLAST, 2 TNT)
1. TNT 1 giữa 2 cột phải của hàng sau A (x 2.3 và 6.9, z −1.1, lộ ở cả hai dấu góc 45°); TNT 2 (dự phòng) giữa 2 cột góc mặt trước của B.
2. B sụp tại chỗ; 0.2 s sau hai cột của A gãy, sàn chúi về sau-phải.
3. Điện trượt khỏi sàn, mái cong rơi nguyên khối xuống chỗ cổng vừa sập, lưới cột phía sau đổ theo.
Ước tính ≥ 90 % (mẫu Twin Mills cũ: 97 % với 2 TNT).

## 8. Tester (bài riêng)
| Bài | Ngưỡng |
|---|---|
| đứng yên 8 s | 0 gãy, 0 % |
| thắng mẫu (2 TNT, 1 BLAST) | ≥ 85 % |
| sai bài học: 4 TNT lên vách điện + vách cổng | < 50 % (bài học phải thấy được) |
| 1 TNT ở chân A, đúng chỗ | A sập ≥ 60 % của A (cột là chìa khoá) |
| người chơi thường lần đầu | T: 80–90 % thắng (cổng 3/4/7 không áp) |
| kiểm trong Unity (vật lý U-31) | trước BLAST đứng yên tuyệt đối; mái rơi thành khối, không tan thành tấm |

## 9. Bảng cổng (RULES §9) — điền khi dựng (U-42)
| # | Cổng | Ngưỡng | Kết quả | Đạt |
|---|---|---|---|---|
| 0 | phiếu + hình chốt | có, đã duyệt | phiếu này; Figma U-41 | |
| A | lv.js check | exit 0 | | |
| 1 | đứng yên | 0 gãy, 0 % | | |
| 2 | 1 TNT | không đổ toà cần nhiều quả | | |
| 3 / 4 / 7 | 3 quả / nửa số bom / TNT dùng | n/a (T) | | |
| 5 | sai bài học | < 80 % (ở đây đặt < 50 %) | | |
| 6 | bot thường lần đầu (≥ 10) | 80–90 % | | |
| 8 | tester AI (≥ 3) | dải bậc, phê ≥ 4/5 | | |
| 9 | perf | ≤ 450 khối | | |
| 10 | điểm kiến trúc | mỗi mục ≥ 4 | | |
| 11 | phê | sập lớn ≥ 50 %, có dây chuyền (A → B) | | |

## 10. Điểm mở
- Chạm đúp ở L1: giữ `dbl: true` và bàn tay chỉ của bản hiện tại; vị trí tay chỉ phải trỏ vào chân A (không phải vách).
