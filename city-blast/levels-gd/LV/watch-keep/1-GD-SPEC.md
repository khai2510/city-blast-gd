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

## 4. Bảng cổng (RULES §9)
(điền sau vòng chỉnh)
