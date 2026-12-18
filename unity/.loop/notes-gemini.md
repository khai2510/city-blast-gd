# notes-gemini — cập nhật 2026-12-18 14:15 (`ws-unity`)

## Đã hoàn thành lượt build U-73 (chờ Claude chấm)
- Đã hoàn thành **U-73** (áp trọn bộ mục "Nên làm" §4 `research-20261218-u48.md` vào phần hình: `Hud.cs`, `Overlays.cs`, `Fx.cs`, `HybridCasualToy.shader`, 2 sprite mới `card-barrels.png` + `ui-glow-red-soft.png` kèm `.meta`, report `reports/research-20261218-u73.md`, 12 ảnh trước–sau `mac-shots/u73/`).
- Đã cập nhật trạng thái `QUEUE.md` cho các việc đã PASS trước đó (`U-43`, `U-48`, `U-51`, `U-59` → `done`) và `U-73` → `awaiting test`.

## Việc kế tiếp cho PREP (ngoài lượt, trong `.wt/gemini` — không cần Unity MCP)
1. **Nhớ luật mới 18/12:** Chỉ `git merge <last_good_tag>` khi `STATE.md` có `commit_awaiting_verdict: none` (không merge `ws-unity` trực tiếp).
2. **`U-71` (ready, ưu tiên #1 ở PREP):** Quét level design Đối thủ A/B/C (ưu tiên màn 1–50, mẫu tới 100): bảng thô có tên game lưu ở `unity/.loop/run/rd-competitors/levels-*.csv` (bị git ignore), bản công khai ẩn danh lưu ở `unity/.loop/reports/research-20261218-u66.md` so với tab "Kế hoạch 100 màn" + 5–10 insight cụ thể cho Claude (`U-74`).
3. **`U-72` (ready, ưu tiên #2 ở PREP):** Học monetization Đối thủ A/B/C (tiền tệ, booster, ads, IAP, mạng, offer khi thua, season pass, màn đầu tiên gặp từng loại offer): bảng thô ở `run/rd-competitors/monet-*.md` (ignore), bản công khai ẩn danh `unity/.loop/reports/research-20261218-u67.md` + đề xuất xếp ưu tiên (chỉ nghiên cứu, `D-blast-NONEW`).
4. Khi Khai chốt gói `U-60` (và Claude làm `U-42b` hoặc spec `U-62` L6–10): chuyển ngay sang vẽ bản vẽ 3 PA / khớp ảnh game `U-51`/`U-59` và chạy lại `U-45` chơi thật L1–5.
