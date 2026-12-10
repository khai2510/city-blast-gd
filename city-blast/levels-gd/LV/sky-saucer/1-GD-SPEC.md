# Màn 55 · Sky Saucer · phiếu (RULES.md v1) — BẢN GHI HIỆN TRẠNG

Chặng: bê tông trở lên (≥ 60 m toà chính). Bậc: Thường. Slot: 55.
**Bản ghi hiện trạng (as-built), Level 10/12, chưa phải phiếu Khai duyệt.** Ghi lại màn đang có trong game (ws-level, sau cb80cbc)
để cổng 0 có chỗ đối chiếu; khi màn được làm lại theo RULES §10, phiếu này được viết lại và đưa Khai duyệt. Chưa có khung Figma chốt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Break two legs side by side: it falls |
| Mẫu chơi (dữ liệu màn) |  |
| Câu thẻ thua (ftip) | Break two legs side by side: it falls. |
| Bom | 14 TNT (RULES §3 cần > 20 từ màn 12: chưa — chờ câu hỏi TNT > 20 của Khai) |
| Dải thắng lần đầu | first-try win 80–90 %, TNT used 70–80 % |
| Mới trong màn này | theo lịch mở khoá hiện hành (không thêm) |

## 2. Kiến trúc (RULES §4)
Chưa viết brief kiến trúc (phong cách, 3 chi tiết, ảnh tham khảo): làm khi màn được làm lại.
Toà xanh (giữ): không.

## 4. Bố cục và tọa độ (dữ liệu màn hiện tại)
Không yaw riêng (CAM-ONE, cb80cbc). Bãi: tự tính.
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| A | mon14 | 0 | 0 | | |
| B | mass | 25 | 0 | | |
| C | mass | -25 | 0 | | |
| E | mass | 0 | -25 | | |

## 5. Bảng cổng — số đo hiện có
| # | Cổng | Kết quả |
|---|---|---|
| A | lv.js check --fast (10/12, sau sửa CAM-ONE / bãi) | 4 dòng trượt: TNT cho theo §3 (> 20); bố cục khác màn 54 (Canal Row); tester AI chưa đủ (≥ 3 người, dải, phê); có spec + khung Figma chốt |
| 3 | 3 quả tốt nhất (< 50 %) | 7 % |
| 4 | nửa số bom (< 85 %) | 11 % |
| 6 | thắng lần đầu | 5/10 casual · 0/10 expert (all expert losses 74–77 %) |
| 7 | TNT dùng khi thắng | 64 % |
| 8 | tester AI · phê | chưa chạy |
Nguồn: LEVEL-STATUS.json (2026-12-09: lane D fix on ws-level, casual 10 runs in build). Vấn đề: wall removed; plays as Hard (5/10, near-miss losses) in a Normal slot; TNT 14 ≤ 20 (RULES §3). Tiếp: waiting on Khai: tag Hard, slot 32 or 55.
