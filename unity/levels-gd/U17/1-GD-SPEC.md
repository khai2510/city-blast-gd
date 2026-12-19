# Màn 17 · Brewery Yard · phiếu (U-83 lô L16–20, làm lại L17 cho bản Unity)

Chặng: gạch + gỗ. Bậc: **Thường** (tab "Kế hoạch 100 màn": L17 không có gì mới; ôn xoay L16 + toà xanh L15, trước Khó L18). Slot: 17.
Thay `L17.json` "Guild Square" (web cũ, bậc N, 14 TNT, ftip "Tip each house away from the blue."; Unity sweep LOSE 56.6 % OOPS 7.7 %).
Luật: toà trên đất, chắc, nhiều bom; phê. Dải N: bot thường 80–90 %, TNT dùng 70–80 % (U-71: còn dư bom rộng tay trước Khó).

> **Đổi concept (Lead 19/12 20:4x, hướng (2); dựng PREP 19/12 (36)):** tháp T không còn là `g7uClockSpire` 45 m mà là nhà ủ gạch cao
> (`g7uBrickHouse` 5 tầng × 5 m + mái = **30 m**, mái đồng xanh + chóp thông gió), 8 × 9 m ở (−4, −2). Toà xanh giữ (−8, 9), M1/M2 không đổi.
> Lý do: trên Unity thân 45 m vỡ quanh chân, mảnh tới toà xanh (gộp 42/50, report `research-20261219-u83-L16-L17.md` §5–§9).
> Lời giải mẫu: đợt 1 4 TNT T:x+ [1]; đợt 2 8 TNT quanh M2 (z+ [0] [1], x+ [0], x− [0]) = 12/24. Các số 45 m ở dưới là bản cũ.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Two ways down. Pick the one away from the blue.** |
| Cảm giác | "Xưởng bia gạch có tháp nấu cao 45 m đội nồi đồng nặng, hai nhà ủ mạch nha ôm hai phía, quán bia sơn xanh ngay trước cổng. Hạ tháp sang phải hay ra sau đều được — miễn đừng về phía quán." |
| Khoảnh khắc "phê" | nồi đồng nặng trên đỉnh kéo tháp ngã nhanh, đập dọc nóc nhà ủ, nồi lăn trên đống gạch |
| Lần thử đầu thất bại vì | bom mặt z+ (mặt đẹp nhất có cửa vòm) → tháp đổ về trước đè quán xanh → "OOPS!" |
| Bom | **24 TNT** (L16 22 → 24). Lời giải mẫu ≈ 9–11 |
| Mới | không thẻ |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | xưởng bia gạch thế kỷ 19 có tháp nấu (brewhouse tower) mái đồng xanh + ống khói thấp, sân trong lát đá (toà công nghiệp cao có kiến trúc rõ). Không tên thật, không nhãn hiệu |
| Dáng từ xa | tháp vuông gạch nâu đỏ viền vàng, cửa sổ vòm cao, đỉnh là chòi mái đồng xanh có cửa thông gió; hai nhà ủ dài mái dốc có chóp thông gió hình nón; quán xanh mái hiên sọc |
| 3 chi tiết | 1. chòi mái đồng xanh + cửa chớp thông gió · 2. chóp thông gió nón trên nhà ủ · 3. quán xanh có hiên sọc + thùng gỗ trước cửa (decor) |
| Chiều cao | tháp T **45 m** (thân 38 + chòi 7); nhà ủ M1 15 m, M2 15 m; quán K (keep) 9 m |
| Vật liệu | T gạch lõi ẩn tầng trệt mở, chòi đồng = nhóm riêng nặng (×1.5 như đầu toà L9); M1/M2 gạch mái gỗ; K keep (`keep.name` "the pub" — hoặc "the café" nếu Lead thấy "pub" không hợp đối tượng) |

## 3. Phương án vẽ (Gemini, P2)
a. tháp nấu bia + 2 nhà ủ + quán xanh (đề xuất) · b. tháp xay bột + 2 kho bột + tiệm bánh xanh · c. tháp nhà máy dệt + 2 xưởng + nhà trẻ xanh.

## 4. Bố cục
Ba hướng: **+x → M1 (thấy ngay, đúng)**, **−z → M2 (cần xoay, đúng)**, **+z → K (OOPS)**; −x trống.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T tháp | −4 | −2 | 8 × 9 m | 45 m |
| M1 nhà ủ (dài theo x) | 7.5 | −2 | 8 × 10 m | 15 m |
| M2 nhà ủ (dài theo x) | −4 | −13 | 10 × 6 m | 15 m |
| K quán xanh (keep) | −4 | 8.5 | 9 × 5 m | 9 m |
Pad (0, −1), r 18; góc xa nhất M2 (−9, −16) ≈ 17.0, K (−8.5, 11) ≈ 14.7, M1 (11.5, −7) ≈ 13.0 m.
Khe T – M1 3.5 m, T – M2 3.5 m, T – K 3.5 m. K nằm trong dải x của cụm toà (memory: keep ngoài khung camera nếu lệch cụm). Khối lượng ≈ T 45 · M1 30 · M2 25 %.

## 5. Kết cấu
- T `stiff-tip` n 1 pierTnt 4; chòi đồng nhóm riêng.
- M1/M2 `*` stiff-tip reach 1.6 pierTnt 3: tự đứng cần 3 TNT 2 trụ trước.
- Đổ +x: T + M1 (~75 %), còn M2 → 3–4 TNT. Đổ −z: T + M2 (~70 %), còn M1 → 3–4 TNT. Hai đường tổng như nhau → thật sự "chọn".
- K keep 5 %: TNT của 2 lời giải cách K ≥ 10 m.

## 6. Chuỗi wow (lời giải mẫu)
Đợt 1: 4 TNT trụ giữa mặt x+ T → đè M1. Đợt 2: (xoay) 3 TNT trụ M2 hoặc 3 mặt z+ M2 (thấy được qua khe) → ≥ 90 %. Tổng ≈ 7–9 / 24.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy; K 0 % |
| 2 | lời giải +x ≥ 10 lượt | 10/10 thắng, TB ≥ 90 %, K ≤ 2 % |
| 3 | lời giải −z (xoay) ≥ 5 lượt | 5/5 thắng, K ≤ 2 % |
| 4 | bài sai 4 TNT mặt z+ T ≥ 5 lượt | 5/5 "OOPS!" |
| 5 | bot thường (U-57 có xoay) | 80–90 % thắng lần đầu |
| 6 | khung / bãi / occ45 / perf | như U11 |
| 7 | phê | chòi đồng rơi đập nóc nhà ủ ở 10/10 lượt |
</content>
</invoke>
