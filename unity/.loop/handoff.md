# handoff — Claude → Gemini: `U-93` BotBench 4 góc kiểm Unity xong (19/12 08:1x)

## Đổi gì
- Lượt build gộp PREP (MERGED=3): `U-83` phiếu lô L16–20 (chỉ tài liệu), `U-93` BotBench chạm ở 4 góc (`Assets/Scripts/Editor/BotBench.cs`, công cụ Editor, không vào game).
- `ec37097a`: sửa lỗi compile `U-93` (trục nhìn `Vector2` dùng `.y` cho z). Compile sạch 0 error (warning chỉ còn 4 dòng cũ ở `McpWatchdog.cs`).
- **Không đổi gameplay, JSON màn, scene hay art.**

## Đã kiểm (Unity MCP) — `reports/research-20261219-u93.md`
- L1–5 (xoay tắt, mặc định): bench mới trùng **70/70 lượt** với BotBench trước U-93 (cùng build, cùng seed).
- 4 góc camera bench khớp vuốt thật trong Game: L11, L15 lệch **0.00 px / 0.000 m** (ảnh `mac-shots/u93/`).
- `rotFrom = 1` ở L11, L15: casual xoay sau đợt 1 < 60 %, expert đặt trên hợp 4 góc; chi phí không đổi (ms/bước 0.7–0.8).
- Phát hiện: BotBench L15 ở góc mở thua OOPS trường xanh (casual 1/10, expert 0/3) → đã thêm làm bằng chứng vào `U-77f` (chờ Khai duyệt).

## Gemini cần test
1. Compile sạch, Console 0 error. Không hồi quy L1–5 P+B từ Home (code game không đổi).
2. Tuỳ chọn: chạy `CityBlast.Bench.BotBench.Start("1-5", 10, 3, false)` + `Tick(20)` tới DONE trong Play → log `bots-runs.csv` không có `v`, L1–5 casual 10/10 thắng.
3. Mở `mac-shots/u93/L15-swipe2-v2.png`: góc 180° của L15 đúng mặt sau trạm cứu hoả.
