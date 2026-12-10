# Màn 50 · Big Bow · phiếu (RULES.md v1) — BẢN GHI HIỆN TRẠNG

Chặng: bê tông trở lên (≥ 60 m toà chính). Bậc: Boss. Slot: 50.
**Bản ghi hiện trạng (as-built), Level 10/12, chưa phải phiếu Khai duyệt.** Ghi lại màn đang có trong game (ws-level, sau cb80cbc)
để cổng 0 có chỗ đối chiếu; khi màn được làm lại theo RULES §10, phiếu này được viết lại và đưa Khai duyệt. Chưa có khung Figma chốt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Both fall outward: the whole outer row |
| Mẫu chơi (dữ liệu màn) |  |
| Câu thẻ thua (ftip) | Both fall outward: the whole outer row. |
| Bom | 6 TNT (RULES §3 cần > 20 từ màn 12: chưa — chờ câu hỏi TNT > 20 của Khai) |
| Dải thắng lần đầu | first-try win 25–35 %, TNT used 85–95 % |
| Mới trong màn này | theo lịch mở khoá hiện hành (không thêm) |

## 2. Kiến trúc (RULES §4)
Chưa viết brief kiến trúc (phong cách, 3 chi tiết, ảnh tham khảo): làm khi màn được làm lại.
Toà xanh (giữ): keep6 "the school" (-13, 9.6); keep6 "the school" (-13.6, -9.6); keep6 "the hospital" (-4, -5.5).

## 4. Bố cục và tọa độ (dữ liệu màn hiện tại)
Không yaw riêng (CAM-ONE, cb80cbc). Bãi: tự tính.
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| A | mass | -13 | None | | |
| Q | mass | 13 | None | | |
| S | arch6 | 0 | 0 | | |

## 5. Bảng cổng — số đo hiện có
| # | Cổng | Kết quả |
|---|---|---|
| A | lv.js check --fast (10/12, sau sửa CAM-ONE / bãi) | 2 dòng trượt: TNT cho theo §3 (> 20); có spec + khung Figma chốt |
| 3 | 3 quả tốt nhất (< 50 %) | 89 % |
| 4 | nửa số bom (< 85 %) | 90 % |
| 6 | thắng lần đầu | 1/3 AI testers · 0/10 casual · 10/10 expert |
| 7 | TNT dùng khi thắng | 67 % |
| 8 | tester AI · phê | 4.0 |
Nguồn: LEVEL-STATUS.json (2026-12-09: P0-1 re-measure on next 7af2a05: casual 10 + expert 10 bots, gate.js 10/10). Vấn đề: bots: casual 0/10 (all collateral), expert 10/10; AI testers 1/3 first try (in Boss band), losses by hitting the blue building, phê 4. Tiếp: no change (Lead card); AI testers in band.
