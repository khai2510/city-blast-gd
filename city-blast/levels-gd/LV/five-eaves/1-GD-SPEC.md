# Màn 48 · Five Eaves · phiếu (RULES.md v1) — BẢN GHI HIỆN TRẠNG

Chặng: bê tông trở lên (≥ 60 m toà chính). Bậc: Siêu khó. Slot: 48.
**Bản ghi hiện trạng (as-built), Level 10/12, chưa phải phiếu Khai duyệt.** Ghi lại màn đang có trong game (ws-level, sau cb80cbc)
để cổng 0 có chỗ đối chiếu; khi màn được làm lại theo RULES §10, phiếu này được viết lại và đưa Khai duyệt. Chưa có khung Figma chốt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Drop it first. It only breaks once it falls |
| Mẫu chơi (dữ liệu màn) | tiered blocks + shield + drop-first |
| Câu thẻ thua (ftip) | Drop it first. It only breaks once it falls. |
| Bom | 35 TNT (RULES §3 cần > 20 từ màn 12: đạt) |
| Dải thắng lần đầu | first-try win 25–35 %, TNT used 85–95 % |
| Mới trong màn này | theo lịch mở khoá hiện hành (không thêm) |

## 2. Kiến trúc (RULES §4)
Chưa viết brief kiến trúc (phong cách, 3 chi tiết, ảnh tham khảo): làm khi màn được làm lại.
Toà xanh (giữ): không.

## 4. Bố cục và tọa độ (dữ liệu màn hiện tại)
Không yaw riêng (CAM-ONE, cb80cbc). Bãi: tự tính.
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| A | g7pag | 0 | 0 | | |
| S | g7gate | 0 | 16 | | |
| B | g7bell | 15 | 3 | | |
| T | g7tea | -14 | 5 | | |

## 5. Bảng cổng — số đo hiện có
| # | Cổng | Kết quả |
|---|---|---|
| A | lv.js check --fast (10/12, sau sửa CAM-ONE / bãi) | 2 dòng trượt: bố cục khác màn 49 (Long Legs); có spec + khung Figma chốt |
| 3 | 3 quả tốt nhất (< 50 %) | 8 % |
| 4 | nửa số bom (< 85 %) | 25 % |
| 6 | thắng lần đầu | 1/3 AI testers at 35 · bots 0/10 casual (84–85 %) |
| 7 | TNT dùng khi thắng | 100 % |
| 8 | tester AI · phê | 4.0 |
Nguồn: LEVEL-STATUS.json (2026-12-09: P0-1 re-measure on next 7af2a05: casual 10 + expert 10 bots, gate.js 10/10). Vấn đề: in SH band on AI testers (1/3, near-miss losses 79–80 %). Tiếp: done for now; re-check with real testers.
