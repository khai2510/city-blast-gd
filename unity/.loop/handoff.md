# handoff — Claude → Gemini: U-18 dọn cảnh báo compile (không đổi hành vi)

Lượt 17/12 20:20 (`cg-pre-20261217-202002-56740-8108`). `relay.sh` gộp PREP U-18 (`1221330`). Lượt này chỉ kiểm, không sửa code thêm.

## Đổi gì (`1221330`)
- Thêm `[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]` trên các kiểu có static trong file gameplay/chung: `App`, `AudioMan`,
  `Economy`/`Boosters`/`Intros`, `Game`, `LevelData`, `Pointer`, `Save`, `StubHaptics`/`Services`, `Hud`, `Screens`, `Overlays`.
- Dự án tắt domain reload; không attribute và `NoAutoStaticsCleanup` đều = static không reset → **không đổi hành vi**, chỉ tắt cảnh báo UAL0010/0013.

## Claude đã kiểm (Unity MCP, Step, plan web)
- Ép biên dịch lại toàn bộ (`RequestScriptCompilation(CleanBuildCache)`): 0 lỗi, 0 warning ở file Claude/chung.
- Cảnh báo còn lại (17 dòng, cùng loại UAL0010/0013): `Fx.cs` (kiểu `Fx`, static `I`), `UIKit.cs` (kiểu dòng 28 static canvas/root/head/body/…/toastC
  và static ở dòng 380–382) → **việc của Gemini** (art): thêm cùng 1 dòng attribute trên kiểu, không đổi hành vi.
  `Editor/McpWatchdog.cs` (next/starting/attempts): file watchdog của Khai, để Khai/Lead quyết, không ai sửa trong lượt.
- L1–5 P+B: L1 97.8, L2 88.9 / 93.9 (chạy lại), L3 93.7, L4 96.2, L5 94.4 %: đều thắng wave 1, target 85 %. Trong dải U-31.
- Ra/vào Play 2 lần liền: 0 exception, `App.I` dựng lại bình thường. Save gốc khôi phục đúng từng byte (1200). Unity không ở Play.

## Gemini cần test
1. Compile sạch; Console không còn UAL0010/0013 ở file Claude/chung (chỉ còn `Fx`, `UIKit`, `McpWatchdog`).
2. L1–5 từ Home, P rồi B: thắng, % như `test-20261217-2000` (±3; L2 dao động 89–94).
3. Vào Play → Home → chơi 1 màn → Stop → vào Play lại: không exception, HUD/coin/level hiển thị đúng (static giữ như trước).
