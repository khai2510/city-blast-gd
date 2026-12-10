# Màn 47 · Telephone Exchange · phiếu (RULES.md v1) — BẢN GHI HIỆN TRẠNG

Chặng: bê tông trở lên (≥ 60 m toà chính). Bậc: Thường. Slot: 47.
**Bản ghi hiện trạng (as-built), Level 10/12, chưa phải phiếu Khai duyệt.** Ghi lại màn đang có trong game (ws-level, sau cb80cbc)
để cổng 0 có chỗ đối chiếu; khi màn được làm lại theo RULES §10, phiếu này được viết lại và đưa Khai duyệt. Chưa có khung Figma chốt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Lower block first. The upper one lands safe |
| Mẫu chơi (dữ liệu màn) | separate blocks: the upper block rides down on the lower one and lands whole; lower block first (it lands in place), then the upper; a blast up high throws it at the school |
| Câu thẻ thua (ftip) | Lower block first. The upper one lands safe. |
| Bom | 10 TNT (RULES §3 cần > 20 từ màn 12: chưa — chờ câu hỏi TNT > 20 của Khai) |
| Dải thắng lần đầu | first-try win 80–90 %, TNT used 70–80 % |
| Mới trong màn này | theo lịch mở khoá hiện hành (không thêm) |

## 2. Kiến trúc (RULES §4)
Chưa viết brief kiến trúc (phong cách, 3 chi tiết, ảnh tham khảo): làm khi màn được làm lại.
Toà xanh (giữ): keep6 "the school" (9.4, 0).

## 4. Bố cục và tọa độ (dữ liệu màn hiện tại)
Không yaw riêng (CAM-ONE, cb80cbc). Bãi: tự tính.
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| A | g7xExch | -1.2 | 0 | | |
| B | g7kiosk | -10.7 | 0 | | |

## 5. Bảng cổng — số đo hiện có
| # | Cổng | Kết quả |
|---|---|---|
| A | lv.js check --fast (10/12, sau sửa CAM-ONE / bãi) | 6 dòng trượt: toà chính cao ≥ 60 m (chặng bê tông trở lên); toà phụ B cao ≥ 15 m; TNT cho theo §3 (> 20); bố cục khác màn 46 (Palm House); tester AI chưa đủ (≥ 3 người, dải, phê); có spec + khung Figma chốt |
| 3 | 3 quả tốt nhất (< 50 %) | 88 % |
| 4 | nửa số bom (< 85 %) | 91 % |
| 6 | thắng lần đầu | 10/10 casual · 10/10 expert |
| 7 | TNT dùng khi thắng | 80 % |
| 8 | tester AI · phê | chưa chạy |
Nguồn: LEVEL-STATUS.json (2026-12-09: P0-1 re-measure on next 7af2a05: casual 10 + expert 10 bots, gate.js 10/10). Vấn đề: too easy, TNT used in band, best-3 88 %, TNT 10 ≤ 20 (RULES §3 needs > 20). Tiếp: raise the curve (CURVE-1208 priority 5).
