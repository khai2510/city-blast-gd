# Màn 14 · Dome Opera · phiếu (U-83 lô L11–15, làm lại L14 cho bản Unity)

Chặng: gạch + gỗ. Bậc: **Khó (H)** (tab "Kế hoạch 100 màn": Khó ở x4 → L14; màn Khó thứ hai sau L8). Slot: 14.
Thay `L14.json` "Crescent Row" (bản web cũ, bậc N, gỗ, plan web không thắng 1 đợt).
Luật: toà trên đất, chắc, nhiều bom; **độ khó nằm ở kết cấu, không bóp bom** (U-71 insight 2). Dải H (RULES §2): bot thường thắng lần đầu **30–50 %, nhắm đầu trên 45–50 %**
(insight 1), thua sát 75–84 %; TNT dùng khi thắng 85–100 %. Không cần thắng đợt 1. Màn Khó không hiện thẻ (Economy).
U-23 (offer booster trước màn Hard, Booster Pocket) chưa port: ghi, không chặn màn này; Ball (mở L9) dùng được.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Stack TNT under one side of the dome.** (LESSONS-6-10 L6 "dồn bom vào chỗ cứng", nâng từ L8: trụ dày + nắp nặng) |
| Cảm giác | "Một nhà hát mặt tiền hàng cột, mái vòm lớn trên tầng trống tròn. Rải bom dọc hàng cột chỉ sứt mặt tiền. Dồn bom vào hai trụ cùng phía dưới vòm, vòm nặng nghiêng rồi đổ ập xuống sảnh và hai cánh." |
| Khoảnh khắc "phê" | mái vòm (khối nặng nhất màn) nghiêng chậm ~1 s rồi rơi, đập vỡ sảnh hàng cột phía trước, bụi bốc cao hơn toà |
| Lần thử đầu thất bại vì | rải bom vào hàng cột mặt tiền (dễ thấy nhất, nhiều cột) → cột gãy, vòm đứng trên 8 trụ trong → 55–70 %; đợt 2 dồn vào trụ vòm thì thường thiếu 2–3 quả → thua sát 75–84 % |
| Bom | **26 TNT** (không tụt so với L13 24). Lời giải mẫu ≈ 22–24 (85–92 %) |
| Mới | không thẻ intro |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | nhà hát opera kiểu Pháp thuộc (LANDMARKS #10): mặt tiền nhiều cột, mái vòm nặng trên tầng trống, hai cánh thấp hai bên. Không tên thật |
| Dáng từ xa | khối ngang đối xứng màu kem vàng, hàng cột trắng tầng 2, giữa nhô cao tầng trống tròn đỡ mái vòm xanh đồng có đèn lồng trên đỉnh |
| 3 chi tiết | 1. hàng cột đôi + lan can tầng 2 mặt tiền · 2. mái vòm xanh đồng có sườn + đèn lồng đỉnh · 3. hai cánh mái mansard + cửa sổ tròn mắt bò |
| Chiều cao | khối vòm V **46 m** (tầng trống 18–30 m, vòm 30–42 m, đèn lồng 42–46 m); sảnh hàng cột F 18 m; cánh W1, W2 16 m |
| Vật liệu | 8 trụ vòm gạch dày (hp nâng như keep L8, × 1.3), tầng trống gạch (lõi ẩn), vòm = nhóm bond riêng nặng (× mass 1.5, như đầu toà L9), cột mặt tiền gạch trát (hp thường, mảnh 1.2 m), mái cánh gỗ |

## 3. Phương án vẽ (Gemini, P2)
a. nhà hát mặt tiền hàng cột + vòm giữa + 2 cánh (đề xuất, landmark #10) · b. toà nghị viện vòm cao trên tầng trống 2 lớp, 2 cánh dài (dáng thủ đô) ·
c. nhà thờ vòm kiểu Phục hưng + 2 tháp chuông thấp trước (vòm là toà chính, tháp là cánh).

## 4. Bố cục
Ràng buộc: đổ theo trục trội, chỉ mặt x+ / z+ lộ. Vòm đổ **+z** (về camera) đè sảnh F nằm trước; cánh W1 ở −x, W2 ở +x đổ riêng.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| V khối vòm | 0 | −6 | 13 × 14 m (8 trụ trên vòng chữ nhật, chênh 1 m), vòm Ø 13 m | 46 m |
| F sảnh hàng cột | 0 | 5 | 18 × 7 m (dài theo x), 10 cột mặt tiền | 18 m |
| W1 cánh trái | −12.5 | −3 | 7 × 12 m | 16 m |
| W2 cánh phải | 12.5 | −3 | 7 × 12 m | 16 m |
Pad (0, −1), r 18; góc xa nhất W2 (16, −9) ≈ 17.3 m. Sảnh F cao 18 m nằm trước V: **chủ ý** che một phần chân trụ z+ của V (giống L10 nhưng nhẹ hơn) —
2 trụ góc trước của V phải lộ ở góc 45° qua khe F–W (occ45 ≥ 2/4 trụ mặt z+, 100 % trụ mặt x+). Thân ≈ V 150 + F 70 + 2 × 50 ≈ 320.

## 5. Kết cấu (cái khó)
- Trụ vòm gạch dày: **4 TNT mỗi trụ**, cần mất **2 trụ cùng phía** (8 TNT) mới nghiêng vòm. Mất 1 trụ: vòm đứng trên 7 (sứt).
- Cột mặt tiền F: mảnh, 1 TNT 1–2 cột; F sập trọn cần 5–6 TNT nhưng chỉ ≈ 15 % điểm → đường thua dễ thấy.
- Vòm rơi về +z: đè F (F mất ≥ 80 % nếu còn đứng). Vòm rơi về +x: đè W2, F đứng.
- W1, W2: 3 TNT chân cùng phía mỗi cánh; vòm không với tới W1 → luôn cần dọn W1 (bom định mức).
- Không keep / `hit7` / `drop7`.

## 6. Chuỗi wow (lời giải mẫu, 2 đợt)
Đợt 1: 4 TNT trụ góc trước-phải V (mặt z+, qua khe F–W2) + 4 TNT trụ giữa mặt x+ V phía trước + 3 TNT W1 (11) → vòm nghiêng về trước-phải, đổ +z đè F (~70–75 %).
Đợt 2: 3 TNT W2 + 4–6 dọn chân trụ sau / đống tầng trống cao → ≥ 85 %. Tổng ≈ 20–22 / 26.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy (vòm nặng trên 8 trụ: kiểm võng) |
| 2 | bot thường (U-57, ≥ 10) | **30–50 %** thắng lần đầu (nhắm 45–50), thua sát 75–84 % |
| 3 | TNT dùng khi thắng | 85–100 % |
| 4 | rải 26 TNT dọc mặt tiền F + cánh (thứ thấy trước tiên) | < 85 % |
| 5 | lời giải mẫu ≥ 10 lượt | ≥ 9/10 thắng, TB ≥ 88 % (đầu ra cho người chơi giỏi, như L8) |
| 6 | khung / bãi / occ45 (trụ V như §4) / perf | như U11 |
| 7 | phê | vòm rơi nguyên khối, vỡ khi chạm đất, ở 10/10 lượt lời giải |
| 8 | Ball (có sẵn từ L9) 1 cú vào vòm | không thắng một mình (< 60 %): vòm nặng chỉ lắc |

## 8. Điểm mở
- Nếu bot thường > 50 % (gạch Unity yếu hơn dự tính): nâng hp trụ vòm, không giảm kho. < 30 %: giảm hp trụ góc trước trước khi nghĩ tới thêm bom (độ khó ở kết cấu, insight 2).
