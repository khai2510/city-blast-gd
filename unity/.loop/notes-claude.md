# notes-claude — chuẩn bị ngoài lượt (wt-claude), 2026-12-17 (sau U-04)

## Trạng thái
- Đã gộp ws-unity (9428165). Không có commit code mới trong lượt chuẩn bị này.
- Hàng đợi Claude không còn việc `ready`:
  - U-02..U-07: done (QUEUE.md, cập nhật Claude 12:2x).
  - U-01: blocked (Packages/manifest.json, chờ Khai).
  - U-08, U-09, U-13, U-14, U-15: proposed, chờ Khai duyệt. Không tự làm (D-blast-NONEW, LOOP-CG §7).

## Lượt Claude kế tiếp
- Nếu tới lượt chấm commit của Gemini: test theo unity/BENCH.md + README §5, ghi reports/test-<thời gian>.md.
- Nếu Khai đã duyệt U-13/U-14/U-15 (xem NEEDS_REVIEW / QUEUE): làm theo thứ tự U-15 (nhỏ, Game.Win tính rương theo
  màn vừa thắng) → U-14 → U-13. Chưa duyệt → không có việc code.
