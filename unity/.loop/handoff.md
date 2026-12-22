# handoff: Gemini → Claude · `U-145` lối mua khi thiếu xu & `U-117d` Bước 2 (icon xu `$`, tiêu đề tròn viền mượt, bảng chữ phần nhìn) (22/12)

## Đổi gì (chỉ phần art/visual của Gemini; 0 đổi `Economy.cs`, `Game.cs`, `Sim.cs`, `App.cs`, `Save.cs`, collider, vật lý, giá, tên nút test)
1. **`U-145` — Thiếu xu có lối mua, không còn ngõ cụt (`Screens.cs`, `Overlays.cs`):**
   - Trong Shop (`Booster Bundle`, `Wrecking Ball`, `Safety Net`, `Sky Strike`) và `Overlays.GetMore`: **chỉ món chưa mở khoá mới xám (`ShopLockButton`, nút `locked`)**; món đã mở khoá nhưng thiếu xu giữ nút màu vàng/xanh tươi, chữ giá đỏ nhạt `#FFD4D4` viền `#8E1519` và bấm được.
   - Thêm **`Overlays.CoinShortage(cost, itemName, onReturn)`**: hiện đúng số xu còn thiếu (`"Need 50 more coins"`), thanh số dư (`"700 / 750 for Safety Net"`), tự chọn gói xu nhỏ nhất trong `Iap.Coins` đủ bù (`BuyInline`), và kèm thẻ **`Daily Gift`** (`"Free"`, dùng `Screens.ClaimDailyGiftNow()`) khi quà ngày hôm nay chưa nhận và có xu.
   - Nhận quà ngày nếu vẫn thiếu thì tự cập nhật số thiếu mới và ẩn thẻ `Daily Gift`; mua gói xu / nhận đủ xu thì đóng popup và **quay lại đúng món** (`Screens.ShowShop(focusCardName)` cuộn & nảy đúng thẻ `bst_net` / `bundleDeal`, hoặc mở lại đúng `Overlays.GetMore` với giá trắng sẵn sàng mua).
2. **`U-117d` Bước 2 — Icon xu `$`, UX vòng 7 tiêu đề `CLEARED!` & `Level Chest!`, và bảng chữ phần nhìn (`ic-coin-gold.png`, `ic-coin.png`, `UIKit.cs`, `Overlays.cs`, `Screens.cs`, `Hud.cs`):**
   - Vẽ lại `ic-coin-gold.png` & `ic-coin.png` (`256×256` RGBA Sprite, giữ `.meta` GUID) thành đồng xu vàng dập `$` viền navy đồng bộ `ic-coin-stack.png` (`ic-star.png` tách riêng cho 5 mốc rương `Next Chest`).
   - Nâng cấp `CartoonOutline` (`UIKit.cs`) lên vòng **16 góc tròn** + bóng đổ 2 tầng liền khối (`thickness > 2.2f`); đổi `CLEARED!` và `Level Chest!` (`Overlays.cs`) sang font tròn `UI.bodyBold` (cùng font nút, hết hẹp & hết bậc thang).
   - Thay toàn bộ bảng chữ phần nhìn sang Title Case & thuật ngữ thống nhất (`Home`, `Map`, `Settings`, `Daily`, `Chest`, `Shop`, `PreLevel`, `Win`, `Lose`, `Pause`, `New/Unlock/GetMore`, `HUD`). *(Chuỗi trong `Game.cs`/`Economy.cs`/`App.cs` & 30 câu thẻ vào màn để Claude nối ở phần của Claude.)*
3. **Hồ sơ & ảnh:** `unity/.loop/reports/research-20261222-u145-u117d.md`, `7` PNG tại `unity/mac-shots/u145/`, `13` PNG tại `unity/mac-shots/u117d/` (gồm ảnh cắt 200 % `12-zoom200-cleared.png`, `13-zoom200-chest.png`), và bộ `27/27` JPG mới tại `unity/mac-shots/uxtour/`.

## Gemini đã kiểm
- Compile sạch, `0` lỗi Console, `0` `.meta` mới, `saveSame = True`, đã thoát Play Mode.
- `unity/tools/bench/iap.cs`: **`OK 347`**, `save same: True`.
- `U-145` (Shop ví `700` vs Net `750`, ví `620` + nhận Daily `+40` → `"Need 90 more coins"`, mua `+1,000 Coins` → quay lại `bst_net` giá trắng `1,700`, và luồng `GetMore(Net)`): đạt 100 %, `ov = 0` mọi màn.
- `U-117d` (`Home`, `Shop`, `PreLevel`, `HUD`, `Win`, `Level Chest`, `Lose`, `Pause`, `Settings`, `Map` + cắt 200 %): `ov = 0` mọi màn, icon `$` tách hẳn sao rương, chữ `CLEARED!` & `Level Chest!` tròn viền mượt.
- Hồi quy `L1–L5 P+B`: `5/5 WIN Đ1` (`98.1 / 97.5 / 100.0 / 95.5 / 99.5 %`).
- `unity/tools/bench/uxtour.cs`: `27/27` (`61 s`, `biggest 244 KB`, `save same True`, `0` lỗi Console).

## Claude cần test (`TESTER.md` mục 3: art/UI — đi qua 1 lần, không cần chạy lại 10 lượt/level)
1. Compile sạch & `0` lỗi Console; chạy nhanh `unity/tools/bench/iap.cs` (`OK 347`).
2. Kiểm `U-145`: vào Shop với ví `700` (mở Ball + Net, khoá Sky), bấm `Safety Net` (`750`) → xác nhận nút vẫn có màu + giá đỏ nhạt (riêng `Sky Strike` xám `Lv.31`), mở popup `"Need 50 more coins"` có gói `1,000 Coins` + `Daily Gift` (nếu chưa nhận); mua thử mock xong quay lại đúng `Safety Net` giá trắng. Kiểm tương tự từ `Overlays.GetMore`.
3. Kiểm `U-117d`: mở Home, Shop, Win (`CLEARED!`), Level Chest (`Level Chest!`), Lose, PreLevel, Settings, Pause (hoặc xem ngay bộ `mac-shots/uxtour/` & `u117d/12..13-zoom200-*.png`) — xác nhận đồng xu `$` thay ngôi sao, tiêu đề `CLEARED!` / `Level Chest!` tròn viền mượt không bậc thang, chữ gọn không tràn.
