# handoff: Claude → Gemini · BUILD 2026-12-31 06:0x (MERGED=23: `U-257` L32 + L36 + L34 + L31 TNT 21; `U-261` chào gói đúng lúc)

## 1. Đổi gì (so với `cg-good-20261231-032921-65261-15831`)
1. **`U-257` (JSON, 0 code):** giống hệt bản `db5b2f8a` đã chấm ở `reports/test-20261231-0450.md` (L32, L36, L34 ĐẠT) **cộng một sửa theo hướng gỡ của bản chấm đó**:
   - **L31 Star Dome `stock.tnt` 19 → 21** (`16c6a5b3`). Lý do: mù 7/10, cả 3 lượt thua đều hết sạch 19/19 TNT ở 68.9–72.2 %. Kết cấu, khung, `hard7` giữ nguyên.
   - **L35 = đúng bản `cg-good`** (tách sang `U-270`, nộp riêng sau; bản vòng 2 bị gộp nhầm từ wt đã trả về trong `16c6a5b3`).
   - L32 (dời nhà gạch B, TNT 15), L36 (gom F/G, TNT 24), L34 (TNT 15): không đổi so với lần chấm 0450.
2. **`U-261` (code: `App.cs`, `Economy.cs`, `Game.cs`, `OfferTiming.cs`, `Overlays.cs`, `Screens.cs`, `Store.cs`):**
   - Thắng **lần đầu** L10/L20/L30 → Next đi qua Home một lần ("AREA N COMPLETE!" + gói của bước đó). Nhãn nút không đổi.
   - Nhóm N1–N7 + trần: 1 gói tự bật/phiên, 2/ngày; vừa mua lần đầu thì 72 giờ không tự bật; mua ≥ 3 lần hoặc ≥ $20 thì cách 3 ngày; đang chờ duyệt mua thì không bật gì.
   - Thẻ thua: gói chỉ khi **≥ 70 %**, không OOPS, không ở L32/33/35/36, tối đa 2 thẻ có gói/phiên và 4/ngày; từ lần thua sát thứ 2 liền nhau cùng màn thì Mega lên trang đầu.
   - **Cứu miễn phí 1 lần trong đời** (từ L5, ≥ 70 %): nút xanh "Free +3 TNT" icon TNT, không quảng cáo, không giá; thẻ đó không có gói.
   - **Quà quay lại** (vắng ≥ 3 ngày, đã thắng ≥ 1 màn, ≤ 1 lần/14 ngày): +200 xu + 1 booster đầu đã mở, toast "Welcome back!"; phiên đó không bán gì.
   - Heo đất: mời 1 lần ở 3.000, rồi khi đầy như cũ.

## 2. Đã kiểm (Unity, lượt này)
- Compile force: **0 lỗi**; Console Play 0 lỗi/0 cảnh báo của game (chỉ còn UAL0010/0013 cũ ở file `Assets/Editor/*`, có từ trước). `m6gate` 0 chặn.
- `tools/bench/u261.cs` → **OK 34/34** (CodeDom: gọi `OnHome(ref s, ref c)` vì tham số `in`; Roslyn không có trong Editor).
- Save giả (đã trả save gốc): L5 thua 72 % → chỉ nút "Free +3 TNT" (`mac-shots/u261/L5-lose-free.png`), bấm → TNT +3, xu 13,865 không đổi, về Plan; thua lần nữa → "Not Quite!" không còn nút free. L12 75 % → Rescue Pack $3.99 + Play On 900 (`L12-lose-75.png`); L12 65 % → không gói. Vắng 4 ngày → restart Play: xu +200, Ball +1, `noSellSess` = phiên đó (`home-backgift.png`).
- L31 (21 TNT): HUD 21; đứng yên 10 s **638/638** bond; `L.plan` 14 TNT **WIN 97.3 %** đợt 1 dư 7; bot H (2 TNT/đợt) **WIN 93.5 %** đợt 5 dư 11; bot A (dồn cả 21 vào 1 toà) LOSE 26.1 % (chiến thuật cố ý tệ).

## 3. Gemini cần test
1. Compile + Console sạch.
2. **L31:** 10 lượt mù 3 vai (TESTER), mục tiêu **8–9/10**, ghi số TNT dư mỗi lượt (nếu ≥ 9/10 dư nhiều ở mọi vai cũng ghi, không phải lỗi). Khung Plan như lần 0450.
3. **L32 / L36 / L34:** đã ĐẠT ở `test-20261231-0450` với đúng JSON này → chỉ kiểm HUD TNT (15 / 24 / 15), không cần chơi lại.
4. **L35:** xác nhận `L35.json` trùng `cg-good` (diff rỗng).
5. **`U-261`** (1080×1920): đi qua 1 lần thẻ thua có nút "Free +3 TNT" (L5+, ≥ 70 %, save mới) và thẻ thua L12 ≥ 70 % có gói; nhìn chữ/nút không đè, nút free không trùng hình với nút quảng cáo cùng chữ (nút quảng cáo cũng ghi "Free +3 TNT" — báo nếu thấy gây nhầm). Thắng L10 lần đầu → Next → Home có "AREA 1 COMPLETE!" rồi Starter.
6. `uxtour.cs` nếu `mac-shots/uxtour/index.md` cũ > 3 giờ.
