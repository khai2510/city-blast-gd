# Màn 23 · Teal Curtain · phiếu (U-83 lô L21–25, làm lại L23 cho bản Unity)

Chặng: **bê tông** + kính (kính là decor, RULES §5: không phải vật liệu mới, không thẻ). Bậc: **Thường (N)**. Slot: 23.
Thay `L23.json` "Glass Point" (web cũ, N, 12 TNT, cao 23.8 m, bãi FAIL +2.3 m).
Không thẻ mới, không cơ chế mới. Kết cấu: catalog U-99 **#07 đế rộng — phá đồng bộ cùng cạnh** (`BaseRule n ≥ 2`, gợi ý L23), mức nhẹ cho màn N.
Dải N: bot thường thắng lần đầu **80–90 %**; TNT dùng khi thắng 70–80 %. Luật L3+: 10/10 thắng, TB ≥ 90 %.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Break the legs on one side, all together.** |
| Cảm giác | "Tháp kính xanh ngọc 64 m đứng trên đế rộng 4 chân mỗi mặt. Đánh lung tung thì chỉ vỡ kính; đánh cả hàng chân một mặt cùng lúc thì tháp gập xuống như bản lề." |
| Khoảnh khắc "phê" | mặt kính xanh vỡ thành mưa mảnh lấp lánh khi tháp gập về +z, đè 2 khối đế thương mại |
| Lần thử đầu thất bại vì | đặt bom ở 2 mặt khác nhau / chéo góc → vỏ sụt (`sag`) nhưng lõi đứng (< 45 %); người chơi thấy một mặt chân đã gãy hết vẫn đứng vì mặt kia chưa → gom về một mặt |
| Bom | **24 TNT**. Lời giải mẫu 16–18 (67–75 %); người chơi mới 20–22 |
| Mới | không |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | tháp văn phòng mặt dựng kính xanh ngọc bọc lõi bê tông (LANDMARKS #8), đế khối thương mại 3 tầng hai bên. Không tên thật, không logo |
| Dáng từ xa | trụ kính xanh ngọc mảnh, vát chéo ở đỉnh, đứng trên đế cột bê tông xám lộ 2 tầng; hai khối đế thấp màu kem ở phía trước |
| 3 chi tiết | 1. mặt kính liền ô lớn, đường viền nhôm sáng mỗi 4 tầng · 2. đỉnh vát chéo có giàn đèn · 3. đế cột bê tông 2 tầng cao, nhịp 4 chân mỗi mặt (đọc rõ "hàng chân") |
| Chiều cao | tháp G **64 m** (đế 7 m + 18 tầng × 3.1 m + đỉnh vát 1.2 m); đế thương mại A, B 15 m |
| Vật liệu | lõi + chân G bê tông `stiff-tip` pierTnt 2, kính `glass` decor (+ vài tấm kính khối nhẹ nếu ngân sách khối cho phép); A, B gạch + bê tông `weak-tip` pierTnt 2 |

## 3. Phương án vẽ (Gemini, P2)
a. tháp kính xanh ngọc đỉnh vát + 2 khối đế kem (đề xuất) · b. tháp kính xoắn nhẹ (từng 4 tầng xoay 5°, trên khối hộp) + quảng trường mái kính · c. tháp kính đôi nối cầu (chỉ 1 tháp tính đổ) + dãy cửa hàng.
Mọi PA: hàng chân đế lộ rõ cột bê tông xen kính (U-99 #07 phần Gemini), kính đọc được là kính ở 393 px.

## 4. Bố cục
Đổ **+z → A + B** (mặt z+ lộ ở góc mở màn). Đổ +x: bãi trống (thua ~55 %).
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| G tháp kính | 0 | −6 | 16 (x) × 10 (z) m: đổ theo trục mỏng z | 64 m |
| A đế thương mại trái | −6 | 9 | 9 × 10 m | 15 m |
| B đế thương mại phải | 6.5 | 9 | 9 × 10 m | 15 m |
Pad (0, 2), r 19; khe G – A/B 5 m; khe A – B 3.5 m (G 16 m rộng đè cả hai).
Chân G: mặt z+ 4 cột (x −6.5 / −2 / 2 / 6.5), tâm–tâm 4.3–4.5 m ≥ 2 × tầm giết bê tông 1.8 m (1 TNT không ăn 2 cột).
Che khuất: A, B (15 m, cao hơn đế 7 m) ở +z trước G có thể che chân mặt z+ từ góc 45° → occ45 bắt buộc; nếu che, lùi A/B ra z 10–11 hoặc tách khe A – B ở x 0 thành 5 m để lộ 2 chân giữa, 2 chân mép lộ qua khe hai bên.

## 5. Kết cấu (bài học)
- G `BaseRule` **n 3 trên mặt z+** (3 trong 4 chân kề cùng một mặt gãy cùng đợt mới kích bản lề), pierTnt 2 → **6 TNT** một đợt; 4 chân × 2 = 8 cho chắc.
- Chân 2 mặt khác nhau hoặc chéo góc gãy → `sag`, lõi đứng (bài sai).
- A, B: G đè trúng thì nát ≥ 80 %; sót góc → 2 + 2 TNT đợt 2.
- Đường thật: 6–8 (G) + 4 (A, B sót) + 1 đợt thử sai ~4 → 16–18 / 24.
- Màn N: n 3 là trần; nếu bot thường < 80 %, hạ n 2 (catalog: n 2 là mức dạy).

## 6. Chuỗi wow (lời giải mẫu, 1–2 đợt)
Đợt 1: 2 TNT × 3–4 chân z+ của G → G gập +z, mưa kính, đè A + B. Đợt 2: dọn sót A/B. ≥ 90 %.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy (tháp 64 m, cao nhất tới nay: kiểm sàn đế) |
| 2 | 2 chân z+ + 2 chân x+ (2 TNT mỗi chân, một đợt) | G không đổ (< 45 %) |
| 3 | lời giải mẫu ≥ 10 lượt P+B | 10/10 thắng, TB ≥ 90 % |
| 4 | bot thường ≥ 10 | 80–90 % thắng lần đầu |
| 5 | TNT dùng khi thắng | 67–80 % (báo số) |
| 6 | khung Plan Phone 1080×1920 | G 64 m + A + B trong x 0.05–0.95, y 0.10–0.90 |
| 7 | bãi / occ45 / perf | ≤ 450 khối; kính decor không vượt draw call PERF |
| 8 | phê | G gập nguyên khối 10/10, mảnh kính xanh lấp lánh (Fx kính), bụi xám |

## 8. Điểm mở
- 64 m: khung y trên có thể chạm 0.90 (L21 60 m đo 0.88) → nếu tràn, hạ 18 → 17 tầng (61 m), báo Lead.
- Fx vỡ kính trên Unity: kiểm `Fx` có lớp kính (Gemini, nếu thiếu → việc art riêng, không chặn dựng).
- Màn N thứ hai liên tiếp sau L22 cũng dùng "dồn đúng chỗ" — khác bài: L22 chia bom 2 cụm, L23 gom một mặt.
