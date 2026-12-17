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
