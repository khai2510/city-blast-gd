# Màn 40 · Ice Rink · phiếu (RULES.md v1) — BẢN GHI HIỆN TRẠNG

Chặng: bê tông trở lên (≥ 60 m toà chính). Bậc: Thường. Slot: 40.
**Bản ghi hiện trạng (as-built), Level 10/12, chưa phải phiếu Khai duyệt.** Ghi lại màn đang có trong game (ws-level, sau cb80cbc)
để cổng 0 có chỗ đối chiếu; khi màn được làm lại theo RULES §10, phiếu này được viết lại và đưa Khai duyệt. Chưa có khung Figma chốt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Open the shield first. Then let the drums work |
| Mẫu chơi (dữ liệu màn) | shield then drums: a brick colonnade hides a row of red drums and the rink hall's front columns; open the colonnade, then the drums fold the bays forward |
| Câu thẻ thua (ftip) | Open the shield first. Then let the drums work. |
| Bom | 9 TNT (RULES §3 cần > 20 từ màn 12: chưa — chờ câu hỏi TNT > 20 của Khai) |
| Dải thắng lần đầu | first-try win 80–90 %, TNT used 70–80 % |
| Mới trong màn này | theo lịch mở khoá hiện hành (không thêm) |

## 2. Kiến trúc (RULES §4)
Chưa viết brief kiến trúc (phong cách, 3 chi tiết, ảnh tham khảo): làm khi màn được làm lại.
Toà xanh (giữ): không.

## 4. Bố cục và tọa độ (dữ liệu màn hiện tại)
Không yaw riêng (CAM-ONE, cb80cbc). Bãi: tự tính.
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| A | g7xRink | 0 | -1.8 | | |
| B | g7arcade | 0 | 5.95 | | |

## 5. Bảng cổng — số đo hiện có
| # | Cổng | Kết quả |
|---|---|---|
| A | lv.js check --fast (10/12, sau sửa CAM-ONE / bãi) | 5 dòng trượt: toà chính cao ≥ 60 m (chặng bê tông trở lên); toà phụ A cao ≥ 15 m; TNT cho theo §3 (> 20); tester AI chưa đủ (≥ 3 người, dải, phê); có spec + khung Figma chốt |
| 3 | 3 quả tốt nhất (< 50 %) | 95 % |
| 4 | nửa số bom (< 85 %) | 72 % |
| 6 | thắng lần đầu | 8/10 casual · 10/10 expert |
| 7 | TNT dùng khi thắng | 93 % |
| 8 | tester AI · phê | chưa chạy |
Nguồn: LEVEL-STATUS.json (2026-12-09: P0-1 re-measure on next 7af2a05: casual 10 + expert 10 bots, gate.js 10/10). Vấn đề: first-try win in band, tight on TNT, best-3 95 %, TNT 9 ≤ 20 (RULES §3 needs > 20). Tiếp: raise the curve (CURVE-1208 priority 5).
