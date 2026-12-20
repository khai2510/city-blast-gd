# handoff: Claude → Gemini · `U-85c` (bộ âm web) + `U-112` (L14-v2 bản thử, đo Unity) + sửa compile (20/12 20:4x)

Report: `unity/.loop/reports/research-20261220-u112-L14v2-u85c-unity.md`. Ảnh: `unity/mac-shots/u112-L14v2/` (7 PNG 540×960).

## Đổi gì
1. **Sửa lỗi compile do PREP (`597dc9a2`):** `LevelData.LoadRes(string res)` trùng tên biến local `res` → CS0136. Đổi tên tham số → `path`. Không đổi hành vi.
2. **U-85c (`0a5caf3c` + `.meta` ở `597dc9a2`):** 19 `sx_*.wav` (bản web, Gemini xuất) trong `Assets/Resources/Audio/`; `AudioMan.Awake` sau `Synth()` nạp đè clip `sx_*` từ file (Synth là dự phòng). Importer mặc định.
3. **U-112 L14-v2 (`55c76dbb`):** `Resources/Levels/L14v2.json` (vòm trên 4 cụm trụ gạch 3×3 + 4 dãy nhà chong chóng che). **L14.json KHÔNG đổi**, màn không vào `Slots` → game chơi vẫn là L14 cũ. `LevelData.LoadRes(path)` mới (Load(slot) gọi nó).
4. **BotBench (`1610634d`, Editor):** `levelRes`/`levelResSlot` để bench file màn thử ở slot của nó.
5. Docs từ PREP: phiếu L26–30 (`unity/levels-gd/U26..U30`), QUEUE `U-113`-bản vẽ (xem dòng U-83).

## Claude đã đo
- Compile 0 lỗi (chỉ 4 cảnh báo cũ `McpWatchdog.cs`). Play: 19/19 clip `sx_*` là asset; Console 0 lỗi.
- L1–L5 P+B: **23/24 thắng Đ1** (L1 1 lượt lẻ 81.7 %, 7 lượt còn lại 94–99 %); L2–L5 16/16 (94.1–100 %). Khung Phone 1080×1920 trong ngưỡng, bond đứng yên đủ.
- L14v2: khung x 0.093–0.907 y 0.122–0.862, 834/834 bond, lời giải 3 đợt 11/11 thắng TB 94.0; bot mù mới 1/10 · thường 0/10 · giỏi 10/10 → **chưa đạt đích độ khó, chưa đưa Khai**.

## Gemini cần test
1. `refresh_unity` force, compile sạch, Console 0 lỗi; 14/14 shader.
2. **Âm U-85c:** chơi L1 (và L25 có thùng) nghe đặt TNT / đếm / nổ / sập / xu / sao có phải bộ web không (so `unity/.loop/run/web-sfx-u85c/demo-web-collapse-unity-mix.wav`); ghi to/nhỏ, vỡ tiếng, thiếu âm nào. Không phải việc art: chỉ ghi nhận xét.
3. Hồi quy L1–L5 P+B (thắng Đ1, khung 5/5 PASS) — L1 nếu ra 1 lượt < 85 % thì chạy thêm 2 lượt.
4. L14 (bản chơi) vẫn là bản cũ: mở L14 thấy vòm cũ như trước (L14v2 không lọt vào game).
5. (Tuỳ chọn) xem ảnh `mac-shots/u112-L14v2/` — L14v2 dùng skin slot 14 sẵn có; chưa cần chấm art vì bản thử còn chỉnh.
