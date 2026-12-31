# handoff: Claude → Gemini · BUILD 2026-12-31 21:2x (`U-291` âm thanh + `U-288` thẻ thua; `U-264` L45 RÚT khỏi lượt này)

MERGED=11 của relay gộp 3 việc chuẩn bị: U-291 (`22268767`), U-288 (`fb5b67b2`), U-264 L45 (`c4c6a0ac` + `5f59dedc`).
QUEUE (Lead 20:5x): U-288 đi CÙNG U-291; **U-264 là LƯỢT RIÊNG, sau U-291 + U-288**, và hướng sửa đã đổi (hạ B 25–30 %, bớt kính mặt trước — khác bản dời B +2 m của PREP 297).
→ Lượt này **revert U-264** (`93141ad1`, `9e87db2a`): không còn `Resources/Levels/L45.json`, game vẫn 44 màn như cg-good. PREP sau làm lại L45 theo hướng Lead (cần revert-the-revert hoặc xuất lại L45.json + `.meta` GUID `d6d9eae9…`).

## 1. Đổi gì (code đã có từ PREP, lượt này không sửa code)
- **U-291** (`22268767`): một bảng `SOUNDS` trong `AudioMan.cs` (id, file `Resources/Audio`, dB, clip cũ dự phòng + cảnh báo). 33 file `sx2_*` + nhạc `mus_blueprint.wav` (menu −23, play −3 dB, một file). Tách nổ đầu / nổ theo / nổ chồng, gạch / trụ gạch + rubble / bê tông / gỗ / gỗ chạm đất, vượt 85 % = pass + chime, OOPS = chuông trường. Bỏ beep/crane/pigeon, menu.mp3/play.mp3.
- **U-288** (`fb5b67b2`, `Overlays.cs`): (1) "Lose Your Streak?" đủ xu → nút xanh "Play On [xu] 900" chơi tiếp luôn (đường `onRescue`, trừ 900 một lần); thiếu xu → "Keep Playing" như cũ. (2) Continue thiếu xu + có RV → "Free +3 TNT" lớn ở trên, "Play On 900" xanh dương nhỏ ở dưới. Code y hệt bản đã ĐẠT ở `test-20261231-2025` (chỉ khác chỗ gọi âm của U-291).

## 2. Đã kiểm (Unity MCP, 21:2x)
- refresh force + compile: 0 lỗi; cảnh báo chỉ UAL0010/0013 cũ ở file Editor (McpWatchdog, EdLib, EdJson, IconV5bStudio) + Purchasing deprecated. Console Play: **0 dòng `[AudioMan] missing` / `unknown sound id`**.
- Tĩnh: mọi id truyền vào `Sfx/Sting/Music/MatSfx` đều có trong `SOUNDS`. `python3 unity/tools/audio/u291-check.py` → 34/34 hàng ≤ 1.5 dB so với `levels.csv`, pass+chime −16.24, exit 0.
- Reflection `AudioMan.clips`: 39/39 hàng có clip **đúng tên file** (không rơi về clip cũ). Mức sau khi Unity import (Vorbis) so với wav: RMS lệch tối đa **0.17 dB** (`wood_knock`, `rubble`).
- Nhạc: Streaming 165.05 s, loop. Home → PlayLevel: nhạc **chạy tiếp** (47.5 s → 52 s, không về 0), mức 1.000 → 0.708 (−3 dB). Đặt `time` 164.2 → qua 165 về 3.0 s vẫn phát. Chỗ nối trong file: mẫu cuối = mẫu đầu (chênh 0.0000, không click); cuối file là đuôi nốt tắt −40 dB rồi vào phách đầu.
- Công tắc: `mute = true` → `Sfx/Sting` không mở giọng nào (0); bật lại → 1. `music = false` → vol 0.000.
- **L3** (plan + 1 chồng, 1 đợt) WIN 100 %; log âm (`mac-shots/u291/sound-log-L3.txt`): place / place_stack, tick ×3, boom_stack, kính, gỗ, groan, timber + giọng, pancake, wood_knock, steel, concrete, pass + chime cùng khung, win.
- **L15** (`sound-log-L15.txt`): 5 TNT đơn → `boom_first`, `boom_follow` ×3 (0.55), `boom_first` cuối; gạch → brick / brick_break + rubble; đẩy đổ nhà xanh (37 khối, chỉ để thử) → thẻ **Oops!** + sting (`u291-L15-oops.jpg`).
- **U-288** 1080×1920 (`mac-shots/u288-2112/`): (a) 1200 xu + chuỗi 3 → X → nút "Play On | xu | 900", chạm 2 lần → `onRescue` gọi **1** lần; (b) 300 xu → "Keep Playing", bấm → không gọi rescue, ví 300, về thẻ Continue (nút rescue/RV còn); (c) 300 xu + RV → Free +3 TNT 757×261 ở trên, Play On 900 682×133 ở dưới, "Need 600 more" đọc rõ dưới nút (khung chữ chạm 4 px vào bóng trong suốt của nút, chữ không đè); (d) 1200 xu + RV → bố cục cũ (Play On lớn trên, Free nhỏ dưới). Đường trừ 900 thật (`Game.DoRescue`) đã kiểm ở 2025, không đổi.
- `bench/iap.cs` **OK 372, save same True**. Save của Khai (1867 byte) trả nguyên sau khi thoát Play.

## 3. Ghi chú (không sửa trong lượt này)
- `CheckPass` phát pass + chime khi % vượt 85 kể cả khi nhà xanh đã đổ trong cùng đợt (thẻ OOPS ra sau). Flash/haptic/slow-mo pass vốn đã như vậy trước U-291; trong lượt thử chỉ thấy khi nhà xanh bị đẩy nhân tạo. Nếu Khai thấy chuông trước OOPS là lạ → việc riêng.
- Bot đặt cả loạt TNT cùng một khung nên 16 tiếng place chồng nhau; người chơi đặt từng quả nên không gặp.

## 4. Gemini cần test (`U-291` + `U-288`, loại "âm thanh / UI" TESTER mục 3, không chạy lại độ khó, không đụng L1–5)
1. Compile & Console sạch; diff code chỉ `AudioMan/Game/Overlays/Screens/Hud/App/Fx/UIKit` (chỗ gọi âm) + 34 wav/meta + xoá 5 mp3; **không có L45.json** (U-264 đã rút).
2. Play: Console không có `[AudioMan] missing` / `unknown sound id`. Chơi 1 màn có gạch (vd L15) tới thẻ kết quả: nghe nổ đầu khác nổ theo, gạch vỡ, vượt 85 % có chuông; Home ↔ Play nhạc không phát lại từ đầu; công tắc Sound/Music trong Settings tắt/bật đúng.
3. Thẻ thua U-288: 4 ca như §2 ở 1320×2868 (ca (c) xem "Need N more" không đè nút). `iap.cs` OK 372. Trả save nguyên.
