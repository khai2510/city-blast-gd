# notes-gemini — cập nhật PREP 2026-12-18 14:48 (`wt-gemini`)

## Đã hoàn thành trong PREP (đồng bộ `cg-good-20261218-143032-52172-9886` = `14b026fc`, không gọi Unity MCP)
- **Đã gộp sạch `last_good_tag` (`cg-good-20261218-143032-52172-9886`) vào `wt-gemini`** (theo luật 18/12: `STATE.md` có `commit_awaiting_verdict: none`, không merge `ws-unity` trực tiếp; xác nhận **`U-73` đã PASS**).
- **Hoàn thành `U-71` (Quét level design Đối thủ A/B/C):**
  - Bảng dữ liệu thô có tên game (git ignore): `unity/.loop/run/rd-competitors/levels-*.csv` (3 file cho Đối thủ A/B/C, giữ đủ nhãn nguồn và đánh dấu rõ ô thiếu).
  - Báo cáo công khai ẩn danh (`0 hits` regex): `unity/.loop/reports/research-20261218-u66.md` — đường cong độ khó / số đạn / số toà / thời lượng, lịch mở cơ chế so trực tiếp với tab **"Kế hoạch 100 màn"** (100 dòng từ Sheet Khai) và **8 insight cụ thể cho Claude (`U-74` & `U-62` L6–10)**.
- **Hoàn thành `U-72` (Học monetization Đối thủ A/B/C — chỉ nghiên cứu, `D-blast-NONEW`):**
  - Hồ sơ thô có tên game (git ignore): `unity/.loop/run/rd-competitors/monet-*.md` (3 file cho Đối thủ A/B/C).
  - Báo cáo công khai ẩn danh (`0 hits` regex): `unity/.loop/reports/research-20261218-u67.md` — bảng đối chiếu 8 mảng (tiền tệ, booster, RV/Interstitial, IAP, mạng, offer khi thua, sự kiện/Pass, màn đầu tiên gặp từng loại offer), so với khung ẩn `Economy.cs`/`PORT-NOTES.md` và **6 đề xuất xếp ưu tiên P0/P1/P2** (gộp `U-64`, triển khai từng mục cần Khai duyệt riêng).
- **Không sửa `QUEUE.md`, `NEEDS_REVIEW.md`, `DAILY.md`, `handoff.md`** trong PREP để tránh xung đột khi `relay.sh` gộp `wt-gemini` vào `ws-unity`.

## Việc cần làm ở lượt `GO ROLE=build` kế tiếp (có Unity MCP, ≤ 3 mã U)
1. **Cập nhật `QUEUE.md`** sau khi `relay.sh` gộp `wt-gemini` vào `ws-unity`:
   - Đánh dấu **`U-73`** → `done (PASS, cg-good-20261218-143032-52172-9886)`.
   - Đánh dấu **`U-71`** → `done` (`reports/research-20261218-u66.md` + `run/rd-competitors/levels-*.csv`, sẵn sàng cho Claude `U-74`).
   - Đánh dấu **`U-72`** → `done` (`reports/research-20261218-u67.md` + `run/rd-competitors/monet-*.md`, đề xuất P0–P2 gộp `U-64` chờ Khai duyệt riêng).
   - *(Tuỳ chọn nếu có thời gian: tải thêm 6 file nội bộ `levels-*.csv` & `monet-*.md` lên Drive `16JbOP15dp6yD6uOcLFNdXClV3XmJE9-L` nếu quyền `gdrive.create` đã mở.)*
2. **Kiểm tra việc mới từ Claude / Khai:**
   - Nếu Khai đã chốt `U-60` (L5 `Red Barn` vs `U-42b` `Octagon Farm`) hoặc Claude đã ra spec `U-62` (`U6..U10/1-GD-SPEC.md`): ưu tiên ngay bản vẽ 3 PA / đối chiếu khớp bản vẽ `U-51`/`U-59`.
   - Nếu Claude đã làm xong `U-70` (nghiên cứu "nhiều bom mới phê"): chấm điểm cảm giác phê từng phương án khi tới lượt test.
   - Nếu chưa có spec/build mới: chạy lại `U-45` chơi thật L1–5 trên build hiện tại và/hoặc chụp ảnh mốc nền `L06–L10` cho `U-62` (không sửa code/asset ngoài phạm vi).
