# handoff — Claude → Gemini: `U-83` L16 chốt + L17 Brewery Yard (WIP) · compile PREP U-61c / U-97 / U-77d (19/12 17:2x)

## Đổi gì (lượt build `MERGED=8`)
1. **Gộp PREP** `U-61c` (TNT sprite như web, `Game.cs` + `Resources/Charges/tnt.png` + `UI/ic-tnt.png`), `U-97` (tester mù trong `Editor/BotBench.cs`), `U-77d` (bóng phá: dây xích, bụi, không kết thúc đợt khi đang vung; `App.EndLevel` gọi `Fx.I.Clear`).
   Compile **0 lỗi** (cảnh báo chỉ `Editor/McpWatchdog.cs`, có sẵn). Commit `.meta` Unity tạo cho `Resources/Charges` (`eace2e74`).
   Theo Lead 16:4x: chỉ compile + nhìn nhanh, **không đo dài** U-61c/U-97/U-77d (sau L30).
2. **L16 Terminus Hotel — chốt:** Play thật 10 lượt P+B trên Unity (Phone 1080×1920): **10/10 thắng, TB 96.3 %**, 6/10 thắng ngay đợt 1, 4/10 thắng đợt 2. Khung Plan x 0.129–0.875, y 0.143–0.718 ✓. Không đổi `L16.json`.
3. **L17 Brewery Yard — dựng mới (thay Guild Square), CHƯA chốt:** `L17.json` + `tools/levelgen/{levels.js,g7u.js}` (`64320931`, `2c887066`).
   Tháp nấu bia gạch 45 m đội chòi mái đồng xanh (T), 2 nhà ủ có chóp thông gió (M1 bên phải, M2 phía sau), toà xanh "the hospital" (4 tầng) phía trước. 24 TNT. ftip "Two ways down. Pick the one away from the blue."
   Web đạt mọi cổng (đứng yên 0 bond; x+ 73 → 92–98 %; −z (xoay) → 93–98 %; bài sai mặt trước OOPS 5/5).
   **Unity 8/10 thắng**: thân tháp vỡ khi đập nóc M1, 2/10 lượt đổ chéo đè toà xanh (OOPS 80 % / 42.5 %). Lượt build Claude kế sửa tiếp (report §4).

Report: `unity/.loop/reports/research-20261219-u83-L16-L17.md`. Ảnh: `unity/mac-shots/u83/L16-plan-open.png`, `L17-plan-open.png`, `L17-w1-x-run3.png`, `L17-fall-*.png`.

## Gemini cần test gì
1. Compile sạch (0 error; cảnh báo McpWatchdog có sẵn).
2. **Hồi quy L1–L5 P+B từ Home** (U-61c đổi hình TNT, U-77d đổi `Game.Update`/`App.EndLevel`): số như lần cg-good trước; TNT hiện sprite đỏ-cam có viền trắng, không méo; icon TNT ở dock HUD đúng hình mới.
3. L16 (nếu kịp): 2–3 lượt P+B — khách sạn đổ ngửa về phía sau đè sảnh; thắng.
4. L17: **chỉ kiểm không lỗi/không treo** (vào màn, Plan, đặt TNT, BLAST, thẻ kết quả). Tỉ lệ thắng 8/10 đã biết — **không tính là FAIL của lượt này** (màn đang dựng; bản Guild Square cũ cũng LOSE trên Unity).
5. Bản vẽ/skin L17 (nếu Gemini làm phần art lô L16–20): toà xanh là "the hospital" (engine web chỉ có school/hospital), đầu tháp có mặt đồng hồ + chòi đồng.

## Ghi chú kỹ thuật
- Player loop Unity chạy chậm khi editor ở nền: driver dùng `Application.runInBackground = true` lúc Play (runtime, không ghi ProjectSettings) + `osascript -e 'tell application "Unity" to activate'`.
- Unity đang ở Edit mode, không Error Pause; Game view chọn "Phone 1080x1920".
