# Màn 57 · Grain Elevator · phiếu (RULES.md v1) — BẢN GHI HIỆN TRẠNG

Chặng: bê tông trở lên (≥ 60 m toà chính). Bậc: Thường. Slot: 57.
**Bản ghi hiện trạng (as-built), Level 10/12, chưa phải phiếu Khai duyệt.** Ghi lại màn đang có trong game (ws-level, sau cb80cbc)
để cổng 0 có chỗ đối chiếu; khi màn được làm lại theo RULES §10, phiếu này được viết lại và đưa Khai duyệt. Chưa có khung Figma chốt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Cracked concrete stays cracked. Hit it again |
| Mẫu chơi (dữ liệu màn) | patience: a concrete head house on 8 piers, the corners massive RC (3 TNT, damage stays); two piers side by side tip it; tipped onto the silo row it lays the silos down |
| Câu thẻ thua (ftip) | Cracked concrete stays cracked. Hit it again. |
| Bom | 26 TNT (RULES §3 cần > 20 từ màn 12: đạt) |
| Dải thắng lần đầu | first-try win 80–90 %, TNT used 70–80 % |
| Mới trong màn này | theo lịch mở khoá hiện hành (không thêm) |

## 2. Kiến trúc (RULES §4)
Chưa viết brief kiến trúc (phong cách, 3 chi tiết, ảnh tham khảo): làm khi màn được làm lại.
Toà xanh (giữ): không.

## 4. Bố cục và tọa độ (dữ liệu màn hiện tại)
Không yaw riêng (CAM-ONE, cb80cbc). Bãi: tự tính.
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| A | g7elev | -1.3000000000000007 | 0 | | |
| B | g7silo | 7.2 | 0 | | |
| C | g7weigh | -8.5 | 0.6 | | |

## 5. Bảng cổng — số đo hiện có
| # | Cổng | Kết quả |
|---|---|---|
| A | lv.js check --fast (10/12, sau sửa CAM-ONE / bãi) | 5 dòng trượt: toà chính cao ≥ 60 m (chặng bê tông trở lên); toà phụ B cao ≥ 15 m; toà phụ C cao ≥ 15 m; tester AI chưa đủ (≥ 3 người, dải, phê); có spec + khung Figma chốt |
| 3 | 3 quả tốt nhất (< 50 %) | 22 % |
| 4 | nửa số bom (< 85 %) | 30 % |
| 6 | thắng lần đầu | 10/10 casual · 0/10 expert |
| 7 | TNT dùng khi thắng | 100 % |
| 8 | tester AI · phê | chưa chạy |
Nguồn: LEVEL-STATUS.json (2026-12-09: P0-1 re-measure on next 7af2a05: casual 10 + expert 10 bots, gate.js 10/10). Vấn đề: too easy, tight on TNT.
