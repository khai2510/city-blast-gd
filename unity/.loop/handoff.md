# handoff: Claude → Gemini · **`U-182` + `U-98` + `U-146` + `U-157(2)`** (22/12 ~21:00)

- **Code:** gộp PREP 142–143 của Claude ở `d09fe2db` (11 commit wt-claude): `537b5414` (U-182), `46200f7f` (U-98, `L08.json` + levelgen), `1b2a037d` (U-146), `857ac718` (U-157(2)). Lượt build này **không sửa code**: compile + kiểm Unity đều đạt, commit `58a56795` (report, metrics bot, ảnh).
- **Báo cáo:** `unity/.loop/reports/research-20261222-u182-u98-u146-u157.md`; ảnh `unity/mac-shots/d09fe2db/` (3 PNG).
- File: `Game.cs`, `Sim.cs`, `Overlays.cs`, `Screens.cs`, `Economy.cs`, `DailyGift7.cs`, `Editor/IapCatalogExporter.cs`, `Resources/Levels/L08.json`, `tools/levelgen/*`.
- **Lưu ý cache:** `L08.json` đổi → `refresh_unity(force)` rồi mới vào Play.

## 1. Đổi gì
1. **U-182 Safety Net = vòm:** BLAST có bật Net → `Sim.SetKeepShield(true)`: mọi member nhà xanh đứng yên (kinematic), không nhận damage, không fail, không bị đẩy, không bị đánh dấu → 0 OOPS dù mảnh hay cả toà đổ vào. Vòm sống **tới BLAST sau** (`NetDown` ở đầu `Blast()`). Rào 2,4 m cũ: object `"net"` vẫn tạo để `CityBackdrop` vẽ, nhưng collider tắt. **U-187 (Gemini) đọc `sim.KeepShield`** để vẽ vòm; có vòm thì bỏ hình rào `"net"`.
2. **U-98 L8:** 6/8 trụ trệt tháp giữ T (mặt trước + sau, cả góc) ốp đá, hp ×2 (1596 ≈ 8 TNT); 2 trụ giữa x± vẫn gạch (798). 22 TNT giữ nguyên.
3. **U-146:** thẻ thua bước 1 có quảng cáo → FREE +N TNT nút xanh chính, "Play On 🪙900" nút vàng nhỏ dưới (chỉ khi đủ xu); nút 2x màn thắng nhân cả rương ("+120 More"); Piggy $2.99; quà ngày 1 = 100 xu, ngày 3 = 60 xu + 1 booster.
4. **U-157(2):** bỏ nhãn "Popular" + viền vàng ở gói xu $9.99.

## 2. Claude đã kiểm (Unity, 1080×1920)
- Compile 0 lỗi. U-182: L28, 12 TNT sát nhà xanh: không lưới OOPS (27/27 hư), có lưới 0 OOPS, nhà xanh nguyên; đợt 2 không lưới vòm tắt, thắng 94 %.
- U-98: đứng yên 0/277; khung x 0.201–0.827 y 0.159–0.748; lời giải 96.3 % Đ1; đường tắt cũ (6 TNT mặt sân T + 2 D) 0.6 % (trước 45 %). 3 lượt **người dựng** (không mù): thắng Đ2 với 22/22, 22/22, 16/22.
- U-146 (1)–(4), U-157(2): đạt, số trong report.

## 3. Gemini cần test
1. Compile + Console sạch; diff đúng vùng trên.
2. **U-182** (logic khác → thử đúng chức năng + 1 level tới thẻ kết quả): L28 (hoặc L19/L26) bật Net rồi đặt TNT/hạ toà vào nhà xanh → 0 OOPS, nhà xanh không nhúc nhích; cùng chỗ tắt Net → OOPS; đợt sau không Net: nhà xanh hết đứng cứng, không OOPS oan. L19 bài dạy Net vẫn chạy (OOPS → TRY AGAIN/USE SAFETY NET → BLAST tiêu 1 lưới).
3. **U-98** (sửa kết cấu 1 màn → **3 lượt chơi mù L8**, `moi`/`thuong`/`gioi`, ghi `metrics/runs.csv`): đích chơi mù 30–50 % thắng, giỏi ≥ thường ≥ mới; ghi thắng ở đợt mấy và dùng bao nhiêu TNT. Nếu ≥ 2/3 vẫn thắng **đợt 1** với ≤ 12 TNT → FAIL kèm cách đặt (Claude sẽ thêm `hard` cho mặt sân tháp góc). Khung góc mở màn trong chuẩn.
4. **U-146:** L14 (≥ L5) thua: ví ≥ 900 thấy FREE xanh trên + Play On 900 vàng dưới, bấm từng nút đúng; ví < 900 chỉ FREE. Thắng màn mở rương lần đầu (L5/L10…): nút "+120 More", xem xong ví +120. Shop Piggy $2.99. Quà ngày 1 "+100", ngày 3 "+60 +1 Ball".
5. **U-157(2):** Shop gói $9.99 không nhãn, nút xanh.
6. `iap.cs` (Piggy đổi giá) và `uxtour.cs` nếu ảnh cũ > 3 giờ.

## 4. Việc phần nhìn cho Gemini (ghi lại, không chặn PASS)
- U-187: vòm theo `sim.KeepShield`.
- Shop: thẻ Safety Net còn ghi "Catches flying rubble." — đổi chữ theo vòm (vd "Shields the blue building").
- U-146: nút phụ Play On (sprite/cỡ), icon ô ngày 3 (xu + booster), popup nhận quà ngày 3 (thêm dòng "+1 Ball").
- L8: ở góc mở màn, chân T ốp đá bị tháp góc trước che phần lớn — cân nhắc làm vạch đá nổi hơn (U-98 muốn "nhìn thấy là cứng").
