# Màn 44 · Glass Spine · phiếu (RULES.md v1) — BẢN GHI HIỆN TRẠNG

Chặng: bê tông trở lên (≥ 60 m toà chính). Bậc: Siêu khó. Slot: 44.
**Bản ghi hiện trạng (as-built), Level 10/12, chưa phải phiếu Khai duyệt.** Ghi lại màn đang có trong game (ws-level, sau cb80cbc)
để cổng 0 có chỗ đối chiếu; khi màn được làm lại theo RULES §10, phiếu này được viết lại và đưa Khai duyệt. Chưa có khung Figma chốt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | The core needs more blasts, not more TNT |
| Mẫu chơi (dữ liệu màn) | peel the podium to find the core, chip the 4 core piers over 3 blasts, the tower drops |
| Câu thẻ thua (ftip) | Hit the core low, at the ground floor. It takes several blasts. |
| Bom | 26 TNT (RULES §3 cần > 20 từ màn 12: đạt) |
| Dải thắng lần đầu | first-try win 25–35 %, TNT used 85–95 % |
| Mới trong màn này | theo lịch mở khoá hiện hành (không thêm) |

## 2. Kiến trúc (RULES §4)
Chưa viết brief kiến trúc (phong cách, 3 chi tiết, ảnh tham khảo): làm khi màn được làm lại.
Toà xanh (giữ): không.

## 4. Bố cục và tọa độ (dữ liệu màn hiện tại)
Không yaw riêng (CAM-ONE, cb80cbc). Bãi: tự tính.
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| A | g7spine | 0 | 0 | | |
| L | g7spine | -18 | 0 | | |
| R | g7spine | 18 | 0 | | |

## 5. Bảng cổng — số đo hiện có
| # | Cổng | Kết quả |
|---|---|---|
| A | lv.js check --fast (10/12, sau sửa CAM-ONE / bãi) | 2 dòng trượt: tester AI chưa đủ (≥ 3 người, dải, phê); có spec + khung Figma chốt |
| 3 | 3 quả tốt nhất (< 50 %) | 3 % |
| 4 | nửa số bom (< 85 %) | 28 % |
| 6 | thắng lần đầu | 0/3 AI testers at 25 (final: podium strip + marks x1.8) · 0/12 over 4 rounds at 24-25 · 2/3 at 26 (round 1) |
| 7 | TNT dùng khi thắng | 95 % |
| 8 | tester AI · phê | 3.0 |
Nguồn: LEVEL-STATUS.json (2026-12-10: P0-1 re-measure on next 7af2a05: casual 10 + expert 10 bots, gate.js 10/10). Vấn đề: players now reach the ground core; the tower drops after 3-4 core blasts; losses 59-83 % on cleanup (side towers, rubble taps); marks readable for 1 of 3. Tiếp: parked at 26 TNT (Lead 10/12).
