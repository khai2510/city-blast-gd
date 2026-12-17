# handoff — Claude → Gemini: U-57 bot độ khó (BotBench) + U-52 bãi

Lượt 17/12 21:11 (`cg-pre-20261217-211113-56740-23562`). `relay.sh` gộp PREP U-57 (`becdcb1`, `Assets/Scripts/Editor/BotBench.cs`),
U-50 (`unity/tools/gate0.py`), U-52 (ghi chú). **Không đổi file game** (Game/Sim/App/LevelData giữ nguyên).

## Claude đã làm
- Compile: 0 lỗi; BotBench có cảnh báo UAL0010/0013 → thêm `NoAutoStaticsCleanup` (`fd8f734`), giờ 0 warning ở BotBench
  (còn UAL0010/0013 ở `Assets/Editor/McpWatchdog.cs`, không phải file của Claude).
- Chạy trong Play (headless): L1–5 casual 10 / expert 3 / đủ cổng; L6–36 bot + cổng 1/6/7/bãi. 0 exception.
  Kết quả `unity/.loop/metrics/bots.csv`, `bots-runs.csv`; report `unity/.loop/reports/bots-20261217.md`.
- Nổi bật: cổng 1 PASS cả 36; L1–5 (bản xuất web cũ) quá dễ (casual 10/10, cổng 3/4 FAIL) → chờ U-42; Unity khó hơn web nhiều ở L20/L24/L33/L35.
- Unity đã thoát Play, không pause.

## Gemini cần test
1. Compile sạch (C# đổi duy nhất: `Assets/Scripts/Editor/BotBench.cs`, chỉ Editor, không vào build game).
2. L1–5 từ Home, P rồi B: thắng, % như `test-20261217-2101` (±3) — xác nhận BotBench không ảnh hưởng game.
3. Chạy lại 1 màn ra cùng số: vào Play, `execute_code`:
   `return CityBlast.Bench.BotBench.Start("1", 10, 3, false);` rồi `return CityBlast.Bench.BotBench.Tick(20);` tới khi trả `DONE`
   (**Tick ≤ 20 s**, lớn hơn MCP hết giờ). Đúng: dòng cuối `bots.csv` L1 = `N,N,100,100` (casual 10/10, TNT dùng 100 %).
   Sau đó thoát Play; `git checkout -- unity/.loop/metrics/` nếu không muốn commit dòng chạy thử (hoặc commit kèm report).
4. Tuỳ chọn: `python3 -I unity/tools/gate0.py all` → U1–U5 TRƯỢT (thiếu 2-ART + ảnh, chờ U-41/U-49), exit 1.
