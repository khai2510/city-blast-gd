# Màn 37 · Radio Mast · phiếu (RULES.md v1) — BẢN GHI HIỆN TRẠNG

Chặng: bê tông trở lên (≥ 60 m toà chính). Bậc: Thường. Slot: 37.
**Bản ghi hiện trạng (as-built), Level 10/12, chưa phải phiếu Khai duyệt.** Ghi lại màn đang có trong game (ws-level, sau cb80cbc)
để cổng 0 có chỗ đối chiếu; khi màn được làm lại theo RULES §10, phiếu này được viết lại và đưa Khai duyệt. Chưa có khung Figma chốt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | TNT cannot cut steel. Cut what holds it |
| Mẫu chơi (dữ liệu màn) | steel + steps: a steel mast on grey concrete plinths; cut two plinths side by side and it falls across the timber hall; the steel on the ground takes a second blast |
| Câu thẻ thua (ftip) | TNT cannot cut steel. Cut what holds it. |
| Bom | 11 TNT (RULES §3 cần > 20 từ màn 12: chưa — chờ câu hỏi TNT > 20 của Khai) |
| Dải thắng lần đầu | first-try win 80–90 %, TNT used 70–80 % |
| Mới trong màn này | theo lịch mở khoá hiện hành (không thêm) |

## 2. Kiến trúc (RULES §4)
Chưa viết brief kiến trúc (phong cách, 3 chi tiết, ảnh tham khảo): làm khi màn được làm lại.
Toà xanh (giữ): không.

## 4. Bố cục và tọa độ (dữ liệu màn hiện tại)
Không yaw riêng (CAM-ONE, cb80cbc). Bãi: tự tính.
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| A | g7xMast | 0 | -4.8 | | |
| B | g7gshed | 0 | 4.8 | | |
| C | g7kiosk | -7.2 | -4.8 | | |
| D | g7kiosk | 7.2 | -4.8 | | |

## 5. Bảng cổng — số đo hiện có
| # | Cổng | Kết quả |
|---|---|---|
| A | lv.js check --fast (10/12, sau sửa CAM-ONE / bãi) | 8 dòng trượt: toà chính cao ≥ 60 m (chặng bê tông trở lên); toà phụ B cao ≥ 15 m; toà phụ C cao ≥ 15 m; toà phụ D cao ≥ 15 m; TNT cho theo §3 (> 20); bố cục khác màn 38 (Parachute Tower); tester AI chưa đủ (≥ 3 người, dải, phê); có spec + khung Figma chốt |
| 3 | 3 quả tốt nhất (< 50 %) | 85 % |
| 4 | nửa số bom (< 85 %) | 88 % |
| 6 | thắng lần đầu | 9/10 casual · 10/10 expert |
| 7 | TNT dùng khi thắng | 79 % |
| 8 | tester AI · phê | chưa chạy |
Nguồn: LEVEL-STATUS.json (2026-12-09: P0-1 re-measure on next 7af2a05: casual 10 + expert 10 bots, gate.js 10/10). Vấn đề: first-try win in band, TNT used in band, best-3 85 %, far losses (< 50 %), TNT 11 ≤ 20 (RULES §3 needs > 20).
