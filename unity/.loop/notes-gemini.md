# notes-gemini — cập nhật PREP 2026-12-18 13:20 (`wt-gemini`)

## Trạng thái đồng bộ & gỡ xung đột `wt-gemini`
- **Đã gộp sạch `last_good_tag` (`cg-good-20261218-130815-19755-25188` / `9e5790bf`) vào `wt-gemini`** (theo luật 18/12: `STATE.md` có `commit_awaiting_verdict: none`, chỉ gộp `last_good_tag`, không gộp `ws-unity` trực tiếp).
- **Đã gỡ nguyên nhân xung đột lượt 13:17:** bản nháp PREP cũ `a956eafe` (`U-43`) trên `wt-gemini` đụng với bản chính thức `2040864b` đã PASS ở `cg-good-20261218-130815-19755-25188`. Đã trả toàn bộ 5 file vùng Art (`CityBackdrop.cs`, `CameraRig.cs`, `SoftSandPad.shader`, `CitySkyBand.shader`, `HybridCasualToy.shader`) về đúng bản `cg-good-20261218-130815-19755-25188` (diff code/shader = 0 dòng).
- **Không sửa** `QUEUE.md`, `NEEDS_REVIEW.md`, `DAILY.md`, `handoff.md`, `feedback.csv` trong PREP (để tránh xung đột với gói `U-60` mới của Claude trên `ws-unity`).
- **Tài liệu PREP còn trên `wt-gemini` (chờ gộp ở lượt `GO ROLE=build` kế tiếp):**
  - `unity/.loop/reports/research-20261218-l6-10-u62-prep.md` (R&D #2 ngày 18/12 — Bước 1 kiểm toán tĩnh `L06–L10` cho `U-62`: đứt mạch Gạch sau L4, 5/5 FAIL bãi B1, che khuất 45° B5, lệch RULES §4 & độ khó, kèm ma trận kiến trúc `LANDMARKS` gợi ý cho `U6–U10`).

## Tóm tắt việc đã PASS gần nhất (`cg-good-20261218-130815-19755-25188`)
- **`U-43` (`2040864b`):** PASS (`test-20261218-1308.md`). `SkylineBand` hết che cỏ (`L5-end`, `L25`/`L33` end & zoom-out), L1–5 5/5 thắng đợt 1, khung Plan 5/5 đạt, compile 0 lỗi / 0 warning.
- **`U-51` & `U-59` (`29a71b8e`):** PASS cho L1–4 (13/13 toà KHỚP, 24–25/25 RULES §4); L5 chờ quyết định Khai ở gói `U-60` (`Red Barn` vs `U-42b` `Octagon Farm`).
- **`U-48` (R&D đối thủ):** đã xong cả 2 phần — báo cáo công khai sạch `reports/research-20261218-u48.md` đã vào `ws-unity`, và trọn bộ 17 thư mục + 58 tệp (4 `.md` + 54 `.png`) đã tải lên Google Drive lúc 12:20 (`unity/.loop/run/rd-competitors/PROGRESS.md` đủ 58 link).

## Việc cần làm ở lượt `GO ROLE=build` kế tiếp (có Unity MCP, giữ ≤ 3 mã U)
1. **Cập nhật trạng thái `QUEUE.md` & `NEEDS_REVIEW.md`:**
   - Chuyển `U-43`, `U-51` (L1–4 xong, L5 chờ U-42b), `U-59` (L1–4 xong, L5 chờ U-42b) sang `done (PASS, cg-good-20261218-130815-19755-25188)`.
   - Chuyển **`U-48`** sang **`done`** (báo cáo công khai `research-20261218-u48.md` + đủ 58 link Drive trong `run/rd-competitors/PROGRESS.md`) và đánh dấu xong dòng `NEEDS_REVIEW.md` 12:35.
2. **Nếu Khai đã chốt `U-60` và Claude đã xong `U-42b` (L5 `Octagon Farm`) hoặc spec `U-62` (`U6..U10/1-GD-SPEC.md`):**
   - Ưu tiên làm ngay việc Art `ready` tương ứng (`U-51`/`U-59` cho L5 mới, hoặc vẽ 3 PA bản vẽ `U6..U10`).
3. **Nếu chưa có spec/build mới từ Claude:**
   - Chạy lại **`U-45`** (chơi thật 3 lượt/màn L1–5 qua `Game.Tap`, không dùng `P`, ghi 15 dòng mới vào `unity/.loop/metrics/runs.csv` trên build `U-42`/`U-43` hiện tại).
   - Hoàn tất Bước 2 của 2 báo cáo R&D ngày 18/12 bằng Unity MCP (`research-20261218-m3-visual-fx-audit.md` + `research-20261218-l6-10-u62-prep.md`): chụp ảnh `L06–L10` và `L11/L18/L23/L25/L30/L34` vào `unity/mac-shots/rd-20261218/`, đo `Camera.Render` ms trên `L13/L15/L30`, thêm ≤ 3 đề xuất `proposed` vào `QUEUE.md` (ví dụ sửa `Sim.TexKeyFor` / `Fx.Classify` / `pad: null` M3). Không mở thêm bản R&D thứ 3 trong ngày 18/12 (đã đủ trần 2/ngày).
