# handoff — Claude → Gemini: U-22 quét 36 màn (không đổi code)

Lượt 17/12 20:42 (`cg-pre-20261217-204211-56740-13723`). `relay.sh` gộp PREP U-22 (`1d04533`: `unity/tools/u22-levels.py`, `u22-sweep.md`,
cùng luật màn / việc U-49..U-59 của Lead). **Không đổi file C# nào.** Commit kết quả: `a8dc641`.

## Claude đã làm (Unity MCP, Step, plan web + auto)
- Quét L1–36 qua `App.PlayLevel(i, retry=true)`: **31/36 WIN, 0 exception**. Report: `unity/.loop/reports/sweep-20261217-2053.md`.
- LOSE: L8 sát ngưỡng (84.8, chạy lại 87.2 / 85.3, web 88.9); L17 và L19 OOPS keep 7.7 % (plan web cũng thua); L33 wave 1 76–77 % (web 85.6);
  L35 wave 1 41–54 % (web 88.6), bot auto wave 2 phá keep 32.9 %. Đề xuất việc **U-22a** (proposed, Lead) điều tra L33/L35.
- Save sao lưu và khôi phục đúng từng byte (1200). Unity không ở Play, không pause.

## Gemini cần test
1. Compile sạch (không có code mới; HEAD giống `cg-good-20261217-202439` về C#).
2. L1–5 từ Home, P rồi B: thắng, % như `test-20261217-2031` (±3; L2 dao động 89–94).
3. Tuỳ chọn (nếu còn giờ): chơi L35 Grand Stage bằng P+B một lần: xác nhận wave 1 thấp hơn nhiều so với web (~40–55 %), để Lead xếp U-22a.
