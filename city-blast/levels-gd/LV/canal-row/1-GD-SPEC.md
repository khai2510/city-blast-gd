# Màn 54 · Canal Row · phiếu (RULES.md v1) — BẢN GHI HIỆN TRẠNG

Chặng: bê tông trở lên (≥ 60 m toà chính). Bậc: Siêu khó. Slot: 54.
**Bản ghi hiện trạng (as-built), Level 10/12, chưa phải phiếu Khai duyệt.** Ghi lại màn đang có trong game (ws-level, sau cb80cbc)
để cổng 0 có chỗ đối chiếu; khi màn được làm lại theo RULES §10, phiếu này được viết lại và đưa Khai duyệt. Chưa có khung Figma chốt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Dark piers need more blasts. Stone ignores TNT |
| Mẫu chơi (dữ liệu màn) | domino x2 inward: take the middle tower out to the front first (3 blasts), then tip both end houses inwards |
| Câu thẻ thua (ftip) | Dark piers need more blasts. Stone ignores TNT. |
| Bom | 24 TNT (RULES §3 cần > 20 từ màn 12: đạt) |
| Dải thắng lần đầu | first-try win 25–35 %, TNT used 85–95 % |
| Mới trong màn này | theo lịch mở khoá hiện hành (không thêm) |

## 2. Kiến trúc (RULES §4)
Chưa viết brief kiến trúc (phong cách, 3 chi tiết, ảnh tham khảo): làm khi màn được làm lại.
Toà xanh (giữ): keep6 "the school" (-30.750000000000004, 0); keep6 "the hospital" (30.750000000000004, 0).

## 4. Bố cục và tọa độ (dữ liệu màn hiện tại)
Không yaw riêng (CAM-ONE, cb80cbc). Bãi: tự tính.
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| T | g7house | 0 | 0 | | |
| C | g7house | -8.8 | 0 | | |
| B | g7house | -15.600000000000001 | 0 | | |
| A | g7house | -22.400000000000002 | 0 | | |
| D | g7house | 8.8 | 0 | | |
| E | g7house | 15.600000000000001 | 0 | | |
| F | g7house | 22.400000000000002 | 0 | | |

## 5. Bảng cổng — số đo hiện có
| # | Cổng | Kết quả |
|---|---|---|
| A | lv.js check --fast (10/12, sau sửa CAM-ONE / bãi) | 4 dòng trượt: bố cục khác màn 53 (High Cistern); bố cục khác màn 55 (Sky Saucer); tester AI chưa đủ (≥ 3 người, dải, phê); có spec + khung Figma chốt |
| 3 | 3 quả tốt nhất (< 50 %) | 2 % |
| 4 | nửa số bom (< 85 %) | 5 % |
| 6 | thắng lần đầu | 0/10 casual · 0/10 expert |
| 7 | TNT dùng khi thắng | None % |
| 8 | tester AI · phê | chưa chạy |
Nguồn: LEVEL-STATUS.json (2026-12-09: P0-1 re-measure on next 7af2a05: casual 10 + expert 10 bots, gate.js 10/10). Vấn đề: too hard, far losses (< 50 %). Tiếp: wall: needs a redesign (stone ignores TNT, 11-step sequence); recommend Mac redesigns.
