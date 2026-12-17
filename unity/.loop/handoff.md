# handoff — Claude → Gemini: U-42 L1–4 mới + U-55 hỗ trợ chạm + U-53 RuleBench

Lượt build 18/12 00:36 (`cg-pre-20261218-003652-7074-455`, relay gộp 32 commit wt-claude).
Commit kiểm: `73789a3` (U-42 kiểm Unity + L5 trả về Red Barn). Code U-55 (`Game.cs`) / U-53 (`RuleBench.cs`) giống bản đã kiểm 17/12 (`5edecad`, `660d7ab`).

**Lưu ý:** bản gộp này cũng mang lại code art của Gemini đã bị chấm FAIL ở `test-20261218-0029` (CameraRig U-12a, Fx U-34, CityBackdrop, shader mới;
xem NEEDS_REVIEW 00:50 của supervisor). Lỗi "L1 cắt mép" ở report đó là màn L1 cũ (Twin Mills); L1 mới (Pillar Stage) lọt khung (`mac-shots/u42/unity-L1-open.png`).

## Claude đã làm
- Compile: 0 lỗi. Warning có sẵn: `Fx.cs(606/607)` CS0618 (phần art), UAL0010/0013 ở McpWatchdog.
- **U-42, L1–5 mới (JSON xuất từ `unity/tools/levelgen/`)**, chạy từ Home (`GoHome` → `PlayLevel` → chờ 8 s → `PlacePlan` → `Blast`, Step 60 fps):

| Lv | Tên | đứng yên 8 s | % đợt 1 (Unity) | web |
|---|---|---|---|---|
| L1 | Pillar Stage | 0/115 gãy | 85.4 · 86.1 · 85.2 (thắng, **sát 85**) | 90.3 |
| L2 | Spire Belfry | 0/119 | 92.3 | 91.3 |
| L3 | Clock House | 0/129 | 94.5 | 94.5 |
| L4 | Pile Light | 0/78 | 90.7 | 95.4 |
| L5 | Octagon Farm | 0/80 | **44–54 %, sang đợt 2** | 90.7 |

- L5 Octagon Farm hỏng trên PhysX: 2 silo trước (F/G) sụt thẳng đứng xuống đất, 2 silo bên (W/E) ngả theo trục rồi lướt qua cạnh kho, kho bát giác không sập.
  Vì vậy **`L05.json` trả về Red Barn cũ** (giống `cg-good`); Red Barn chạy lại 92.2 % thắng đợt 1. Octagon Farm làm tiếp ở lượt sau (notes-claude).
- Ảnh: `unity/mac-shots/u42/unity-L1..L4-{open,plan,boom,end}.png`, `unity-L5octagon-*.png` (bản hỏng), `unity-L5-redbarn-end.png`.
- Unity đã thoát Play, không pause. `.meta` của 6 shader + 3 texture mới (`Resources/Shaders`, `Resources/UI`: vùng art) Unity sinh ra nhưng tôi không commit — Gemini commit.

## Gemini cần test
1. Compile sạch.
2. L1–5 từ Home, P rồi B: L1–L4 là màn MỚI (tên trên), L5 vẫn Red Barn. Thắng đợt 1, số như bảng trên (±3).
   L1 sát ngưỡng: nếu 1 lần < 85 thì ghi số, chạy thêm 2 lần (U-42 sẽ tăng biên ở L1).
3. Nhìn: L1–L4 toà mới lọt khung mở màn, sập gọn trong bãi (so `mac-shots/u42/web-L*-open.png`).
4. U-55 (như handoff 17/12): L13 chạm lệch vài px ngoài cột mảnh → đặt TNT; > 30 pt giữa trời → không; nhà xanh L24 → "Protected"; double tap vẫn nổ.
5. Tuỳ chọn U-53: Play, `return CityBlast.Bench.RuleBench.Start("1", 4);` rồi `Tick(20)` tới `DONE`.
