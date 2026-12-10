# Màn 36 · Harbour Crane · phiếu (RULES.md v1, lane C, D-blast-LVPROC3)

Chặng: thép mở ở 36. Bậc: **Nghỉ (R) · dạy thép** ("Steel holds. Break what it stands on."). Slot: 36.
Cách làm (Lead 09/12): giữ cụm bài học (cẩu chân thép, tàu, 2 kho gạch), thêm hàng toà "phá đã tay" như 29 để TNT > 20 thật sự cần.

## 0. Trước (09/12)
Bot thường 10/10, TNT dùng 63 %, expert 38 %; TNT 13 (§3 cần > 20); 4 phần (cẩu, tàu, 2 kho).

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học | Thép giữ: phá cái nó đứng lên (giữ nguyên) |
| Cảm giác | một góc cảng: cẩu giữa hai kho gạch, bốn khối phố quanh bến |
| Ấn tượng | cẩu đổ đè kho (dây chuyền A → C 100 %), cả bến sập |
| Bom | 21 TNT; lời giải lưu 12 (cẩu 2, kho 1 + 1, mỗi khối 2) → 98,6 % |
| Dải | 80–90 % lần đầu, 70–80 % TNT dùng |

## 2. Thêm
| Toà | Bộ dựng | x | z | Cao | Đế |
|---|---|---|---|---|---|
| D, E khối gạch | wsBlock brick ns 4 | ±17 | −12 | 15,6 m | stiff |
| F, G khối bê tông | wsBlock concrete flat ns 4 | ±23 | 4 | 15,6 m | stiff |
Không chồng x giữa hàng trước/sau → chân lộ. Bãi r 28,5 (r 27 để F/G ra ngoài).

## 5. Bảng cổng (RULES §9) — r2, 09/12 (lv.js check, bot 10 casual + 3 expert, gate.js 30/30)
| # | Cổng | Ngưỡng | Kết quả | Đạt |
|---|---|---|---|---|
| A | lv.js check | exit 0 | exit 1: chỉ thiếu tester + figma | trượt (giấy tờ) |
| 1 | đứng yên | 0 % | 0 % | đạt |
| 3 | 3 quả tốt nhất | < 50 % | 18 % | đạt |
| 4 | nửa số bom (10) | < 85 % | 48 % | đạt |
| 6 | bot thường lần đầu | 80–90 % (+10 cho R) | 10/10 | đạt |
| 7 | TNT dùng khi thắng | 70–80 % | TB 77 % (67–86) | đạt |
| 9 | khối | ≤ 450 | 268 | đạt |
| 11 | sập lớn · dây chuyền | ≥ 50 % · có | 58–84 % · A → C 100 % | đạt |
| PAD | mọi toà trong bãi | | r 28,5 ok | đạt |
| 8, 10 | tester AI · điểm kiến trúc | | chưa | — |
Vòng: r1 bãi r 27 (F/G ra ngoài) → r2 bãi r 28,5.

Lưu ý (Lead 10/12): play.js cũ coi mọi thẻ dạy là đã xem → tester AI ở trên KHÔNG thấy thẻ mở khoá và booster bị khoá. Số tester AI của màn này chưa tính thẻ dạy; đo lại khi màn tới lượt (play.js đã sửa trên next). (36 = thẻ thép: người thua ở cẩu thép có thể do thiếu thẻ.)
