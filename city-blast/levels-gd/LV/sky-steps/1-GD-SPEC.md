# Màn 39 · Sky Steps · phiếu (RULES.md v1) — BẢN GHI HIỆN TRẠNG

Chặng: bê tông trở lên (≥ 60 m toà chính). Bậc: Boss. Slot: 39.
**Bản ghi hiện trạng (as-built), Level 10/12, chưa phải phiếu Khai duyệt.** Ghi lại màn đang có trong game (ws-level, sau cb80cbc)
để cổng 0 có chỗ đối chiếu; khi màn được làm lại theo RULES §10, phiếu này được viết lại và đưa Khai duyệt. Chưa có khung Figma chốt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Tower back. Mast back: stack |
| Mẫu chơi (dữ liệu màn) |  |
| Câu thẻ thua (ftip) | Tower back. Mast back: stack. |
| Bom | 8 TNT (RULES §3 cần > 20 từ màn 12: chưa — chờ câu hỏi TNT > 20 của Khai) |
| Dải thắng lần đầu | first-try win 25–35 %, TNT used 85–95 % |
| Mới trong màn này | theo lịch mở khoá hiện hành (không thêm) |

## 2. Kiến trúc (RULES §4)
Chưa viết brief kiến trúc (phong cách, 3 chi tiết, ảnh tham khảo): làm khi màn được làm lại.
Toà xanh (giữ): keep6 "the school" (8.6, 0).

## 4. Bố cục và tọa độ (dữ liệu màn hiện tại)
Không yaw riêng (CAM-ONE, cb80cbc). Bãi: tự tính.
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| A | mass | 0 | None | | |
| Q | mass | -13 | -3 | | |
| C | mass | 9.5 | -18 | | |

## 5. Bảng cổng — số đo hiện có
| # | Cổng | Kết quả |
|---|---|---|
| A | lv.js check --fast (10/12, sau sửa CAM-ONE / bãi) | 4 dòng trượt: TNT cho theo §3 (> 20); bố cục khác màn 38 (Parachute Tower); tester AI chưa đủ (≥ 3 người, dải, phê); có spec + khung Figma chốt |
| 3 | 3 quả tốt nhất (< 50 %) | 75 % |
| 4 | nửa số bom (< 85 %) | 46 % |
| 6 | thắng lần đầu | 2/9 AI testers over 3 rounds (1/3, 1/3, 0/3 with pads) · 0/10 casual · 10/10 expert |
| 7 | TNT dùng khi thắng | 100 % |
| 8 | tester AI · phê | 3.8 |
Nguồn: LEVEL-STATUS.json (2026-12-09: P0-1 re-measure on next 7af2a05: casual 10 + expert 10 bots, gate.js 10/10). Vấn đề: Boss band within noise (2/9 = 22 %); phê 3.3 -> 3.8; empty pads not seen (dust, legs 40 px apart); everyone wins by run 2-3 after the lose line. Tiếp: parked; no level change.
