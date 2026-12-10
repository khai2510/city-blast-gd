# Màn 45 · Stack Tower · phiếu (RULES.md v1) — BẢN GHI HIỆN TRẠNG

Chặng: bê tông trở lên (≥ 60 m toà chính). Bậc: Nghỉ. Slot: 45.
**Bản ghi hiện trạng (as-built), Level 10/12, chưa phải phiếu Khai duyệt.** Ghi lại màn đang có trong game (ws-level, sau cb80cbc)
để cổng 0 có chỗ đối chiếu; khi màn được làm lại theo RULES §10, phiếu này được viết lại và đưa Khai duyệt. Chưa có khung Figma chốt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Breather: Two legs side by side. It falls that way |
| Mẫu chơi (dữ liệu màn) | stacked blocks on one storey of legs: two legs side by side and the stack pitches onto the hall |
| Câu thẻ thua (ftip) | Two legs side by side. It falls that way. |
| Bom | 12 TNT (RULES §3 cần > 20 từ màn 12: chưa — chờ câu hỏi TNT > 20 của Khai) |
| Dải thắng lần đầu | first-try win 80–90 %, TNT used 70–80 % |
| Mới trong màn này | theo lịch mở khoá hiện hành (không thêm) |

## 2. Kiến trúc (RULES §4)
Chưa viết brief kiến trúc (phong cách, 3 chi tiết, ảnh tham khảo): làm khi màn được làm lại.
Toà xanh (giữ): không.

## 4. Bố cục và tọa độ (dữ liệu màn hiện tại)
Không yaw riêng (CAM-ONE, cb80cbc). Bãi: {"dx": 0, "dz": 3.3, "r": 18.4}.
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| A | g7oStack | 0 | -4.7 | | |
| S | g7oRetort | 0 | 5.9 | | |
| B | g7oWhse | -10.4 | -4.7 | | |
| C | g7oWhse | 10.4 | -4.7 | | |

## 5. Bảng cổng — số đo hiện có
| # | Cổng | Kết quả |
|---|---|---|
| A | lv.js check --fast (10/12, sau sửa CAM-ONE / bãi) | 4 dòng trượt: TNT cho theo §3 (> 20); bố cục khác màn 46 (Palm House); tester AI chưa đủ (≥ 3 người, dải, phê); có spec + khung Figma chốt |
| 3 | 3 quả tốt nhất (< 50 %) | 67 % |
| 4 | nửa số bom (< 85 %) | 99 % |
| 6 | thắng lần đầu | 10/10 casual · 10/10 expert |
| 7 | TNT dùng khi thắng | 72 % |
| 8 | tester AI · phê | chưa chạy |
Nguồn: LEVEL-STATUS.json (2026-12-09: P0-1 re-measure on next 7af2a05: casual 10 + expert 10 bots, gate.js 10/10). Vấn đề: too easy, TNT used in band, best-3 67 %, TNT 12 ≤ 20 (RULES §3 needs > 20). Tiếp: raise the curve (CURVE-1208 priority 5).
