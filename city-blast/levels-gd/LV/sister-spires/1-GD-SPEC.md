# Màn 58 · Sister Spires · phiếu (RULES.md v1) — BẢN GHI HIỆN TRẠNG

Chặng: bê tông trở lên (≥ 60 m toà chính). Bậc: Khó. Slot: 58.
**Bản ghi hiện trạng (as-built), Level 10/12, chưa phải phiếu Khai duyệt.** Ghi lại màn đang có trong game (ws-level, sau cb80cbc)
để cổng 0 có chỗ đối chiếu; khi màn được làm lại theo RULES §10, phiếu này được viết lại và đưa Khai duyệt. Chưa có khung Figma chốt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Left spire left. The others back |
| Mẫu chơi (dữ liệu màn) |  |
| Câu thẻ thua (ftip) | Left spire left. The others back. |
| Bom | 8 TNT (RULES §3 cần > 20 từ màn 12: chưa — chờ câu hỏi TNT > 20 của Khai) |
| Dải thắng lần đầu | first-try win 30–50 %, TNT used 85–95 % |
| Mới trong màn này | theo lịch mở khoá hiện hành (không thêm) |

## 2. Kiến trúc (RULES §4)
Chưa viết brief kiến trúc (phong cách, 3 chi tiết, ảnh tham khảo): làm khi màn được làm lại.
Toà xanh (giữ): keep6 "the school" (-7, -4.6); keep6 "the hospital" (13, 2).

## 4. Bố cục và tọa độ (dữ liệu màn hiện tại)
Không yaw riêng (CAM-ONE, cb80cbc). Bãi: tự tính.
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| A | mass | -7 | 2 | | |
| Q | mass | 7 | 2 | | |
| R | mass | -2.5 | -8 | | |
| S | deck6 | -2.56 | 2 | | |
| V | deck6 | 2.56 | 2 | | |
| U | kit6 | -2.5 | 0 | | |
| F | mass | -17 | 8 | | |

## 5. Bảng cổng — số đo hiện có
| # | Cổng | Kết quả |
|---|---|---|
| A | lv.js check --fast (10/12, sau sửa CAM-ONE / bãi) | 3 dòng trượt: TNT cho theo §3 (> 20); tester AI chưa đủ (≥ 3 người, dải, phê); có spec + khung Figma chốt |
| 3 | 3 quả tốt nhất (< 50 %) | 90 % |
| 4 | nửa số bom (< 85 %) | 47 % |
| 6 | thắng lần đầu | 4/10 casual · 10/10 expert |
| 7 | TNT dùng khi thắng | 75 % |
| 8 | tester AI · phê | chưa chạy |
Nguồn: LEVEL-STATUS.json (2026-12-09: P0-1 re-measure on next 7af2a05: casual 10 + expert 10 bots, gate.js 10/10). Vấn đề: first-try win in band, TNT to spare, best-3 90 %, TNT 8 ≤ 20 (RULES §3 needs > 20).
