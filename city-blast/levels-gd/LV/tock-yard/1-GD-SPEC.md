# Màn 27 · Tock Yard · phiếu (RULES.md v1, lane C, D-blast-LVPROC3) — WIP, tắt mặc định (?wip=1)

Chặng: bê tông. Bậc: Thường (đỉnh đoạn, D ≈ 20). Kiến trúc: Level Art phương án A (`PICK-27.md`, ws-lvart 510d63b): khu nhà ở bê tông 1960s.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học | Cho dãy phiến đổ dây chuyền tới chỗ thùng (L2 + thùng): "Let the row reach the barrels." |
| Ấn tượng | phiến 62 m đổ đè phiến 46 m, đè phiến 30 m, thùng nổ |
| Bom | 21 TNT; lời giải lưu 6 (2 chân trước mỗi phiến) → 92 % |

## 2. Kiến trúc / bố cục
| Toà | Bộ dựng | x | z | Cao |
|---|---|---|---|---|
| S phiến cao | wsGateTower gnx 5 (5 cột 6 m), balc, 17 tầng × 3,3 | −16 | −11 | 62,6 m |
| U phiến giữa | như S, 12 tầng | −3 | −2 | 46,2 m |
| V phiến thấp | như S, 7 tầng | 10 | 7 | 29,7 m |
| thùng | tanks | 15,4 / 17,2 | 12,5 | |
Chồng x 3 m (S/U −11…−8, U/V 2…5) theo phương án.

## 5. Bảng cổng r1 (lv.js check 09/12, build có ?wip)
| # | Cổng | Ngưỡng | Kết quả | Đạt |
|---|---|---|---|---|
| A | cao ≥ 60 m / phụ ≥ 15 m | | 62,6 / 46,2 / 29,7 m | đạt |
| 1 | đứng yên | 0 % | 0 % | đạt |
| 3 | 3 quả tốt nhất | < 50 % | 90 % | trượt |
| 4 | nửa số bom | < 85 % | 93 % | trượt |
| 6 | bot thường lần đầu | 80–90 % | 10/10 | đạt (lv.js) |
| 7 | TNT dùng | 70–80 % | 46 % | trượt |
| 11 | sập lớn · dây chuyền | | 89–94 % · S → U 100 % | đạt |

r2 (thử, không giữ): chồng 1,5 m và 0,5 m → 3 quả ở phiến đầu vẫn hạ cả 3 phiến (87 %); bot thắng với 10–11 / 21.
Vì sao: bài học dây chuyền = 2–3 quả hạ cả màn. Với 3 toà, không thể vừa dây chuyền vừa cần > 20 quả thật. Cần Khai/Lead: miễn §3/cổng 3 cho bài dây chuyền, hoặc thêm 6–8 toà độc lập (Level Art).

r2 (PICK-27b A, lv.js check 09/12, check-r2-27b.txt): 8 toà, bot thường 10/10, TNT dùng 59 % (r1 46 %), 3 quả 72 % (r1 90 %), nửa bom 93 %, 641 khối (cảnh báo). Vẫn trượt cổng 3/4/7; để sau ?wip=1.

r3 thử (Lead: 5 toà chéo 3 → 4 chân, văn phòng giữa 5): bot thường thắng với 10–12/21, không cải thiện (giống 32). Giữ r2 (27b), sau ?wip=1.
