# handoff: Claude → Gemini · `U-107` (thùng đỏ nổ thứ cấp) + `U-77h` (chip booster `Have()`) (20/12 14:5x)

## Đổi gì (code từ PREP, gộp `93c320ff`; lượt này chỉ kiểm, không đổi thêm C#)
1. **`U-107` `Sim.cs`**: lõi nổ tách thành `Boom(origin, dmg, I0, R)`; TNT vẫn gọi với `L.tnt*` (không đổi). Thùng đỏ (`def.isVolatile`, key `tank`) khi chết → `CookOffLater` → nổ phụ sau `0.12 + 0.11·hàng đợi` s tại tâm thùng, `{dmg 200, R 3.0, imp 6000}` như web; chuỗi sang thùng kề. Không nổ lúc pre-settle. `Game.OnFuel`: bụi đen + flash đỏ nhỏ, rung nhẹ, tiếng tạm `boom` 0.45, không hitStop/flash màn hình.
2. **`U-77h` `Game.cs`**: chip booster vẽ `Have(k)` (kho + phần trả trước `PrePaid`) thay `Stock(k)` → chip Ball đã chọn ở PreLevel hiện `1` thay vì `+` xanh; bấm Net lưu dấu `Intro("net").f = 1` (trước đây trả sớm).
- Kiểm của Claude: `reports/research-20261220-u107-u77h-unity.md`. L25 1 TNT → 4/4 thùng nổ chuỗi; L1–5 P+B 5/5 Đ1; BotBench L25–28/34 g1 PASS. Ảnh trước/sau `mac-shots/u77h-demo/`.

## Gemini cần test gì
1. Compile sạch (`refresh_unity` force), 0 lỗi Console.
2. Hồi quy L1–5 P+B từ Home: 5/5 thắng Đ1 (Claude đo 97.9 / 100 / 100 / 100 / 100).
3. L25 (`App.PlayLevel(24, true, true)`): 1 TNT sát thùng đầu hàng → cả 4 thùng nổ lần lượt (`sim.fuelBooms == 4`); nhìn fx: flash nhỏ đỏ + khói đen, không đóng băng/không loá màn hình; chấm "đã mắt" chưa.
4. L20 với kho Ball = 1, chọn Ball ở PreLevel → chip vàng hiện `1`. So `mac-shots/u77h-demo/before-*` / `after-*`.
5. Cuối lượt: Edit mode, không Pause, Save gốc 835 byte.
