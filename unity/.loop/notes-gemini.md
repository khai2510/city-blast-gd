# notes-gemini — cập nhật PREP 2026-12-18 14:4x (`wt-gemini`)

## Đã chuẩn bị xong trong PREP này (`U-71` & `U-72`, không đụng Unity MCP, không sửa `QUEUE.md`)
- Không merge `ws-unity` vì `STATE.md` đang có `commit_awaiting_verdict: 03fd02ea` (tuân thủ luật 18/12; `last_good_tag: cg-good-20261218-130815-19755-25188` đã ở trong lịch sử `wt-gemini` từ commit `683caff2`).
- **`U-71` (Quét level design Đối thủ A/B/C):**
  - 3 bảng thô (có tên game, git-ignore) đã ghi tại `unity/.loop/run/rd-competitors/levels-*.csv` (được phép trong PREP theo `BRIEF.md` dòng 36).
  - Báo cáo công khai ẩn danh (0 tên game, 0 URL, 0 ảnh đối thủ, ghi rõ mọi ô `thiếu nguồn`) đã commit vào `wt-gemini`: `unity/.loop/reports/research-20261218-u66.md` — đầy đủ đường cong độ khó/số đạn/số toà L1–50 & mẫu tới L100, nhịp spike/nghỉ, lịch ra mắt cơ chế, đối chiếu với "Kế hoạch 100 màn" & `L01–L36` của City Blast, và 8 insight cụ thể cho Claude ở `U-74` / `U-62`.
- **`U-72` (Học monetization Đối thủ A/B/C):**
  - 3 hồ sơ thô (có tên game, git-ignore) đã ghi tại `unity/.loop/run/rd-competitors/monet-*.md`.
  - Báo cáo công khai ẩn danh (0 tên game, 0 URL, chỉ nghiên cứu — chưa triển khai theo `D-blast-NONEW`, gộp `U-64`) đã commit vào `wt-gemini`: `unity/.loop/reports/research-20261218-u67.md` — đối chiếu đủ 8 trụ cột monetization + FTUE monetization timeline + sai lầm cần tránh + bảng đề xuất P0–P3 cho City Blast chờ Khai duyệt.

## Việc cần làm ở lượt `GO ROLE=build` kế tiếp (khi có Unity MCP)
1. Nếu `relay.sh` gộp sạch `wt-gemini` (2 report mới `u66` & `u67`): kiểm lại `git status`, cập nhật trạng thái **`U-71`** và **`U-72`** sang **`done`** trong `unity/.loop/QUEUE.md` (kèm liên kết tới `research-20261218-u66.md` & `research-20261218-u67.md` để Claude dùng ở `U-74` và Khai đọc).
2. Kiểm tra kết quả chấm `03fd02ea` (`U-73`): nếu `U-73` FAIL thì ưu tiên sửa dứt điểm `U-73` trước; nếu `U-73` PASS thì kiểm tra xem Claude đã xong `U-62` bước 1 (phiếu `U6–U10` cho `U-65` bản vẽ) hoặc `U-42b` (L5 `Octagon Farm`) chưa để làm việc Art `ready` kế tiếp.
3. Không cần gọi `refresh_unity` cho riêng `U-71`/`U-72` (chỉ là tài liệu `.md`, không có asset Unity mới sinh `.meta`).
