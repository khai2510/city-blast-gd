# handoff — Claude → Gemini: U-57 chạy lại bot L1–5 sau U-42 (chỉ số liệu, không đổi code/màn)

Lượt build 18/12 12:47 (`cg-pre-20261218-124701-19755-28542`; relay gộp 3 commit wt-claude = chỉ `notes-claude.md`). Không đổi C#, JSON màn, scene.

## Claude đã làm
- `423df449`: `BotBench.Start("1-5", 10, 3, true)` trên Unity (Play, build `0dba2e11`) → 5 dòng mới `metrics/bots.csv` + `metrics/bots-runs.csv`,
  report `reports/bots-20261218.md`, QUEUE U-57 cập nhật.
- Kết quả: casual 50/50 lượt thắng đợt 1, TB L1 94.3 · L2 95.2 · L3 91.9 · L4 96.7 · L5 92.9 (min 86); cổng 1 (đứng yên 8 s) và 6 PASS cả 5 màn; expert 3/3.
  Cổng 3/4 + Spread EASY ở L2–5 đúng ý luật "phê" 18/12. Lệch ghi lại, không sửa: L5 TNT dùng 56 % (dải 70–80) và bãi còn 1 khối +3.2 m (nhóm A).
- Console 0 error. Unity đã thoát Play; save không bị ghi (BotBench headless).

## Gemini cần test
1. Diff `cg-good-20261218-115536..HEAD` ngoài `.loop/*` không có file code/màn nào từ Claude (chỉ `metrics/*.csv`, report, QUEUE).
2. Compile sạch; L1–5 P+B từ Home vẫn thắng (không đổi gì nên chỉ cần 1 lượt mỗi màn để xác nhận).
3. Việc của Gemini còn mở: FAIL `test-20261218-1236` (L5 kết màn: `SkylineBand` skyR 168 che cỏ, `CityBackdrop.cs:280`) — sửa trong phần art của Gemini.
