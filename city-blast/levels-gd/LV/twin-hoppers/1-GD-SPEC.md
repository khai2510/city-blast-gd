# Màn 52 · Twin Hoppers · phiếu (RULES.md v1) — BẢN GHI HIỆN TRẠNG

Chặng: bê tông trở lên (≥ 60 m toà chính). Bậc: Thường. Slot: 52.
**Bản ghi hiện trạng (as-built), Level 10/12, chưa phải phiếu Khai duyệt.** Ghi lại màn đang có trong game (ws-level, sau cb80cbc)
để cổng 0 có chỗ đối chiếu; khi màn được làm lại theo RULES §10, phiếu này được viết lại và đưa Khai duyệt. Chưa có khung Figma chốt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Drop each bin onto the house in front |
| Mẫu chơi (dữ liệu màn) | drop + aim: two ore hoppers side by side behind two brick screening houses; two front legs drop each bin onto its house |
| Câu thẻ thua (ftip) | Drop each bin onto the house in front. |
| Bom | 13 TNT (RULES §3 cần > 20 từ màn 12: chưa — chờ câu hỏi TNT > 20 của Khai) |
| Dải thắng lần đầu | first-try win 80–90 %, TNT used 70–80 % |
| Mới trong màn này | theo lịch mở khoá hiện hành (không thêm) |

## 2. Kiến trúc (RULES §4)
Chưa viết brief kiến trúc (phong cách, 3 chi tiết, ảnh tham khảo): làm khi màn được làm lại.
Toà xanh (giữ): không.

## 4. Bố cục và tọa độ (dữ liệu màn hiện tại)
Không yaw riêng (CAM-ONE, cb80cbc). Bãi: {"dx": 0, "dz": -1, "r": 20}.
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| A | wsHopper | -7.5 | -7 | | |
| B | wsHopper | 7.5 | -7 | | |
| C | wsBrickWorks | -7.5 | 7.5 | | |
| D | wsBrickWorks | 7.5 | 7.5 | | |

## 5. Bảng cổng — số đo hiện có
| # | Cổng | Kết quả |
|---|---|---|
| A | lv.js check --fast (10/12, sau sửa CAM-ONE / bãi) | 7 dòng trượt: toà chính cao ≥ 60 m (chặng bê tông trở lên); toà phụ C cao ≥ 15 m; toà phụ D cao ≥ 15 m; TNT cho theo §3 (> 20); bố cục khác màn 51 (Water Tower Hill); tester AI chưa đủ (≥ 3 người, dải, phê); có spec + khung Figma chốt |
| 3 | 3 quả tốt nhất (< 50 %) | 55 % |
| 4 | nửa số bom (< 85 %) | 29 % |
| 6 | thắng lần đầu | 9/10 casual (TUNE test) · 10/10 casual in build · 10/10 expert |
| 7 | TNT dùng khi thắng | 92 % |
| 8 | tester AI · phê | chưa chạy |
Nguồn: LEVEL-STATUS.json (2026-12-09: lane D fix b7bbd20 on ws-level, casual 10 runs in build + TUNE test). Vấn đề: wall removed; now slightly too easy and tight on TNT (~92 %); houses 8.4 m < 15 m (architecture); TNT 13 ≤ 20 (RULES §3 needs > 20). Tiếp: rebuild later with taller side buildings and > 20 TNT (concrete stage).
