# U-107 thùng đỏ nổ thứ cấp + U-77h chip booster: kiểm Unity (build 20/12 14:5x)

Code từ PREP (89)/(90) (`3416a2e5`, `3cbc0fb7`), relay gộp vào ws-unity `93c320ff`. Lượt này: compile + kiểm, **không đổi thêm C#**.

## 0. Compile
`refresh_unity` force: 0 lỗi; warning chỉ có `Assets/Editor/McpWatchdog.cs` UAL0010/0013 (cũ, ngoài vùng). Console 0 lỗi sau cả lượt Play.

## 1. U-107 thùng đỏ (Sim.CookOff / Game.OnFuel)
- L25 Tram Depot (bản cũ, 4 thùng hàng ngang x −3.3…3.3, z −4.7, cách 2.2 m): 1 TNT đặt sát thùng 410 → **4/4 thùng chết, `sim.fuelBooms = 4`** (chuỗi qua bán kính 3.0 m), 0 lỗi Console.
- Play thật P+B (`PlacePlan` + `Blast`) các màn có thùng:

| Màn | Đợt | % | cook-off |
|---|---|---|---|
| L25 | 1 | 97.4 | 4 |
| L26 | 1 | 91.8 | 3 |
| L27 | 1 | 87.7 | 0 |
| L28 | 1 | 97.3 | 3 |
| L34 | 1 | 98.5 | 0 |

- BotBench `Start("25-28,34", 10, 3, false)` build 93c320ff (`metrics/bots.csv`), so với 17/12 build 37b102e:

| Màn | casual thắng Đ1 | TNT dùng | g1 đứng yên |
|---|---|---|---|
| L25 | 100 % | 41 % | PASS 0 % |
| L26 | 100 % (trước 100) | 71 % (trước 95) | PASS 0 % |
| L27 | 90 % (trước 60) | 90 % (trước 94) | PASS 0 % |
| L28 | 100 % (trước 100) | 73 % (trước 66) | PASS 0 % |
| L34 | 100 % (trước 100) | 72 % (trước 59) | PASS 0 % |

  Giữa hai lần đo có rất nhiều đổi khác (U-82, U-93…), nên lệch không thể quy hết cho thùng. g1 PASS: thùng không tự nổ lúc settle (`!live` chặn). Các màn L26+ sẽ được dựng lại ở U-83 nên không chỉnh số ở đây.
- Chưa có: tiếng `fuel_cookoff` riêng (đang dùng tạm `boom` 0.45) → NEEDS_REVIEW (Lead chọn AudioMan/Claude hay Gemini).

## 2. U-77h chip booster
- L20 (Boss), kho Ball = 1, `PrePaid(["wreck"])` → kho 0, `Have = 1`, armed wreck. Chip vàng hiện **"1"** (`after-L20-ball-chip.png`). Vẽ lại kiểu cũ `ChipState(Stock)` trên cùng khung → **"+" xanh** (`before-L20-ball-chip.png`), đúng lỗi U-77h.
- L19, xoá dấu `Intro("net")`, kho Net 1, bấm chip Net một lần → `netOn = true`, **`Intro("net").f = 1`** (trước: nhánh Net trả sớm, không lưu). `after-L19-net-chip.png`.
- Chưa kiểm Sky (mở ở L31, chưa có màn dùng).
- Ảnh `unity/mac-shots/u77h-demo/` (540×960). Khai xem trước/sau rồi chốt; không duyệt thì revert `3cbc0fb7`.

## 3. Hồi quy L1–5 P+B (Play thật, từ Home)
L1 97.9 · L2 100 · L3 100 · L4 100 · L5 100: **5/5 thắng Đ1**, 0 cook-off.

## 4. Cuối lượt
Edit mode, không Pause, Save gốc 835 byte đã khôi phục.
