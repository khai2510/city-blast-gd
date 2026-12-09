# Màn 18 · Watch Keep · phiếu (RULES.md v1, D-blast-LVPROC3 lane B)

Chặng: gạch (Hard đặt như cũ: giữ toà, miễn chiều cao, RULES §4/§11). Bậc: **Khó (H)**. Slot: 18. Bộ dựng: Mac g7 L02 (`g7keep`, `g7hall`, `g7gtow`, `g7cwall`).
Phiếu: lane B viết → Lead duyệt (LVPROC3) → chỉnh bằng xung quanh, không đổi toà chính.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | L1 · Hai chân cạnh nhau: tháp đổ về phía đó. Ngắm tháp canh đổ vào sảnh đá. |
| Cảm giác | Tháp canh đá cao 32 m; sảnh lớn có chân đá không ăn bom; cổng tháp phía xa. |
| Ấn tượng | Tháp canh đổ ngang đè sảnh, sảnh sụp dây chuyền, kho thuốc súng nổ. |
| Lần thử đầu thất bại vì | Rải bom khắp nơi: chân đá sảnh không ăn bom, tháp chỉ sứt vài tấm tường. |
| Bom | 25 TNT (giữ, RULES §3 > 20). Lời giải đúng: ~9 quả 3 đợt vào góc +x của tháp (66 %) + ~6–8 quả cổng tháp G. |
| Dải thắng lần đầu | 30–50 %; thua: 50–60 % thua sát 70–84 %, không thua dưới 50 % (RULES §2). |
| Mới trong màn này | không. |

## 2. Số đo vòng 0 (bản ws-lv-b = next 10b20e4)
| Đo | Kết quả |
|---|---|
| bot thường lần đầu | 0/4 · % 30,28,28,27 (P0-1: 0/10) |
| bot giỏi | 0/4 · 14 % (đặt bom vào chân đá sảnh trước) |
| best-3 / nửa bom | 3 % / 28 % (P0-1) |
| lời giải tay, đúng hướng (+x, 3 quả × 3 đợt vào 3 chân góc +x) | 66 %: tháp 119/119, sảnh 97/119, cổng 6/68 |
| lời giải tay, sai hướng (−x / +z) | 44–45 %: chỉ tháp đổ |
| đứng yên | 0 % |

Vấn đề chính: **vách**. Không ai đổ được tháp khi chưa biết "nhiều đợt vào hai chân cạnh nhau" (chân góc `hrc` 600 hp ≈ 3 quả mỗi chân); thua xa (< 50 %), không thua sát. Góc mở có yaw riêng −0,35 (trái CAM-ONE).

## 3. Hướng chỉnh (xung quanh, không đổi tháp canh A)
1. Bỏ yaw riêng (CAM-ONE) — dòng lane B.
2. Theo phương án Level chọn trong HARD-1207 (đang hỏi): thêm toà phụ phía đổ sai / hoặc chỉnh sảnh, cổng tháp, TNT.
3. Đo: bot 10 casual + 3 expert, gate.js, và tester AI ≥ 3 người (bot không đo được màn "ngắm hướng đổ").

## 4. Vòng chỉnh (Lead duyệt phiếu 09/12; Level chọn phương án 1 + đòn bẩy 2 `layer7.n 2`)
Trần điểm đo bằng lời giải tay (đổ tháp đúng hướng +x, rồi phá cổng tháp G + tường W): **82 % với 12 TNT; 85 % cần thêm 24 TNT vào 6 khối đá sảnh** → bản cũ gần như không thắng được bằng cách nào. Đây là gốc của vách.
| Vòng | Đổi gì (xung quanh, tháp A giữ nguyên) | Bot thường 10 | Thua |
|---|---|---|---|
| 0 | gốc (yaw −0,35) | 0/10 | 27–30 % (xa) |
| 1 | yaw 0 (CAM-ONE) | 0/6 | 27–30 % |
| 2 | + chân tối 2 đợt (`layer7.n` 3 → 2) | 0/10 | 3/10 sát 66–71 %, 7/10 ~27 % |
| 3 | + TNT 30 / 35 (thử TUNE) | 0/8 · 0/8 | 30: 5/8 sát · 35: 7/8 sát 66–73 % |
| 4 | + cổng tháp G to hơn (hx 3 → 4): lời giải đúng thắng 85 % với 11 TNT | 30 TNT: 0/10 (6/10 sát 68–70 %) · 35: 0/10 (8/10 sát) | |
Bot thường không bao giờ ngắm hướng đổ (rải bom), nên cổng 6 đo bằng tester AI.
Chốt thử: yaw 0 · layer7.n 2 · G hx 4 · TNT 30 · câu khi thua "Two legs side by side. Drop it on stone." (nêu mẹo, 9 chữ).

## 5. Bảng cổng (RULES §9) — vòng 4, build ws-lv-b (next + lane B), PARK
| # | Cổng | Ngưỡng (Khó) | Kết quả | Đạt |
|---|---|---|---|---|
| 0 | phiếu | Lead duyệt | duyệt 09/12 | ĐẠT |
| A | kiến trúc | Hard đặt như cũ: miễn chiều cao | toà giữ nguyên; yaw 0 | ĐẠT |
| 1 | đứng yên | 0 % | 0 % (vòng 0) | ĐẠT |
| 3 / 4 | 3 quả / nửa bom | < 50 / < 85 | 3 % / 28 % (vòng 0; tháp cần nhiều đợt) | ĐẠT |
| 6 | bot thường lần đầu | 30–50 % | 0/10 (6/10 thua sát 68–70 %) | TRƯỢT |
| 7 | TNT dùng khi thắng | ~90 % | không có lượt thắng; lời giải đúng 11/30 (37 %) | TRƯỢT |
| 8 | tester AI | 30–50 %, phê ≥ 4 | 0/3 thắng, thua 81 / 71 / 67 % (đều sát hoặc gần sát), phê 3 | TRƯỢT |
| §2 | thua sát | 50–60 % thua ở 70–84, không < 50 | tester 2/3 ở 70–84, 1 ở 67; bot 6/10 sát, 4/10 ~31 % | gần đạt |
| 9 | màn khác | không đổi | chỉ đổi dòng "Watch Keep" | ĐẠT (Lead kiểm) |

**Park (hết 4 vòng).** Số tốt nhất: vòng 4. Cải thiện chính: thua xa 27–30 % → thua sát 67–81 %.
Nguyên nhân còn lại (tester AI): ở góc camera chung, sảnh R che chân mặt +x (phía sảnh) của tháp → người chơi chỉ phá chân mặt trước, tháp đổ về trước lên cát, không đè sảnh.
Đề xuất vòng sau (cần Lead cho thêm vòng): dời sảnh R và cổng tháp G sang phải ~3 m (x 2,5 → 5,5; 17 → 20) để lộ chân mặt +x của tháp; rồi giảm TNT về ~25 nếu có lượt thắng (cổng 7).

## 6. Vòng 5 (Lead cho thêm, 09/12): dời sảnh R x 2,5 → 5,5 và cổng tháp G x 17 → 20, TNT 30 → 26
Chân mặt +x của tháp lộ rõ ở góc mở. Kết quả: bot thường 0/10 (2 sát 68–69 %, còn lại 14–32 %); tester AI 0/3: 24 % (rải bom), 62 %, 74 %; phê 2,7. Người chơi đã đổ tháp đúng hướng (t3) nhưng sảnh đứng trên cột trong sau 2 đợt; 26 TNT không đủ.
Kém hơn vòng 4 (81 / 71 / 67 %) → **giữ vòng 4, park** (theo Lead). Đã trả dữ liệu về vòng 4.
