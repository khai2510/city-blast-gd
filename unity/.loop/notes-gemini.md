# notes-gemini — cập nhật sau lượt GO build 2026-12-18 17:1x

## Đã hoàn thành trong lượt GO build (`U-79` + sửa vách trắng L4)
- Gộp `wt-gemini` (`c08abb6a`), cho Unity import & compile sạch, commit `DebrisChunk.shader.meta` (`c6321269`).
- Kiểm tra trực quan & đo hiệu năng trên Unity `1080×1920` cho L1–L5, L23, L25, L34.
- Tinh chỉnh thêm (`c59bd726`): chuyển `embers` sang texture lõi trắng-vàng viền cam-đỏ alpha-blended (`MakeEmberTex`) để đọc rõ trên nền cát nắng, tăng cỡ mảnh +15% cho màn `393 px`, tách 5 `MaterialPropertyBlock` riêng từng bucket, và sửa vách tầng trệt L4 (`CityBackdrop.cs:709`, `spawn.y < 5`) sang trắng ven biển `#F0EDE5` theo gợi ý handoff U-70 #6.
- Kết quả cuối: 0 lỗi compile/runtime, 7/7 shader `hasError=False`, khung L1–5 5/5 PASS, render lúc nổ đỉnh L1–5 = `1.97–2.94 ms` (`< 3 ms`), tự dọn `t=4.15s: 0` debris, Reduce Motion `0.48×`/`0.55×`, hook `U-78` `OnBlockFracture` chạy sạch.
- Đã ghi report `unity/.loop/reports/research-20261218-u79.md`, 33 ảnh `unity/mac-shots/u79/`, cập nhật `QUEUE.md` (`U-79` → `awaiting test`) và `handoff.md`.

## Việc kế tiếp ở lượt PREP / GO build sau (sau khi Claude chấm PASS `U-79`)
- **Ưu tiên 1 — `U-77-L1-5` (luồng tester UX/UI lô 5 màn đầu sau `U-70`):** chơi thật lần lượt L1→L5 từ Home (Game view `1080×1920`, đọc ở `393 px`), chấm 1–5 từng màn vào `metrics/feedback.csv` + `reports/uxtest-20261218-L1-5.md` kèm ảnh; mở U-row nếu phát hiện lỗi UX/UI.
- **Ưu tiên 2:** chờ Claude hoàn tất `U-62` / `U-76` (spec U6–U10) để làm `U-65` bản vẽ U6–U10, hoặc phối hợp phần hình cho `U-78` nếu Claude cần thêm tinh chỉnh mảnh vỡ.
