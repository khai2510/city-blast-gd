# Màn 42 · Tube Bundle · phiếu (RULES.md v1) — BẢN GHI HIỆN TRẠNG

Chặng: bê tông trở lên (≥ 60 m toà chính). Bậc: Thường. Slot: 42.
**Bản ghi hiện trạng (as-built), Level 10/12, chưa phải phiếu Khai duyệt.** Ghi lại màn đang có trong game (ws-level, sau cb80cbc)
để cổng 0 có chỗ đối chiếu; khi màn được làm lại theo RULES §10, phiếu này được viết lại và đưa Khai duyệt. Chưa có khung Figma chốt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Two legs side by side. It falls that way |
| Mẫu chơi (dữ liệu màn) | tip it down the row: two legs side by side and the tube bundle lies down along the hut row in front |
| Câu thẻ thua (ftip) | Two legs side by side. It falls that way. |
| Bom | 11 TNT (RULES §3 cần > 20 từ màn 12: chưa — chờ câu hỏi TNT > 20 của Khai) |
| Dải thắng lần đầu | first-try win 80–90 %, TNT used 70–80 % |
| Mới trong màn này | theo lịch mở khoá hiện hành (không thêm) |

## 2. Kiến trúc (RULES §4)
Chưa viết brief kiến trúc (phong cách, 3 chi tiết, ảnh tham khảo): làm khi màn được làm lại.
Toà xanh (giữ): không.

## 4. Bố cục và tọa độ (dữ liệu màn hiện tại)
Không yaw riêng (CAM-ONE, cb80cbc). Bãi: {"dx": 0, "dz": 5.7, "r": 16.7}.
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| A | g7oTubes | 0 | -2.3 | | |
| S | g7oHuts | 0 | 5.1 | | |
| B | g7oCott | -10.2 | -1.7 | | |
| C | g7oCott | 10.2 | -1.7 | | |

## 5. Bảng cổng — số đo hiện có
| # | Cổng | Kết quả |
|---|---|---|
| A | lv.js check --fast (10/12, sau sửa CAM-ONE / bãi) | 9 dòng trượt: toà chính cao ≥ 60 m (chặng bê tông trở lên); toà phụ B cao ≥ 15 m; toà phụ C cao ≥ 15 m; toà phụ S cao ≥ 15 m; TNT cho theo §3 (> 20); bố cục khác màn 41 (The Pencil); bố cục khác màn 43 (The Splinter); tester AI chưa đủ (≥ 3 người, dải, phê); có spec + khung Figma chốt |
| 3 | 3 quả tốt nhất (< 50 %) | 71 % |
| 4 | nửa số bom (< 85 %) | 97 % |
| 6 | thắng lần đầu | 10/10 casual · 10/10 expert |
| 7 | TNT dùng khi thắng | 77 % |
| 8 | tester AI · phê | chưa chạy |
Nguồn: LEVEL-STATUS.json (2026-12-09: P0-1 re-measure on next 7af2a05: casual 10 + expert 10 bots, gate.js 10/10). Vấn đề: too easy, TNT used in band, best-3 71 %, TNT 11 ≤ 20 (RULES §3 needs > 20). Tiếp: raise the curve (CURVE-1208 priority 5).
