# Notes Gemini Backend (wt-backend, chưa kiểm trong Unity)

Tất cả commit bên dưới đã chạy `typecheck.sh` đạt `TYPECHECK OK`, **chưa kiểm trong Unity**.

## [U-142] Sửa 7 lỗi rà được
- `Overlays.cs` (`LoseCard.refresh`) + `Game.cs` (`WalletChanged`): khi gói cứu/xu về muộn lúc thẻ thua đang mở, cập nhật số xu, vẽ lại ô cứu (chuyển từ nút IAP sang nút cứu bằng xu 900) và thanh booster, tránh bấm mua lại lần 2.
- `Game.cs` (`HandleInput`): lưu `downPhase` khi chạm xuống; chỉ gọi `Tap` khi `downPhase == Phase.Plan` (giữ ngón từ Settle sang Plan không tự đặt TNT).
- `Game.cs` (`CollectSeen`, `BoxNearScreen`): thêm khối `dead && rubble` và `sim.frags` làm vật che (`owner = null`, trúng sẽ rơi sang `SnapPick` thay vì gắn bom vào khối khuất phía sau); lọc mesh theo hộp màn hình (`pad = 22 pt`) để giữ điểm trượt dưới 8 ms.
- `Game.cs` (`Sky`): đặt `swinging = true` đầu coroutine và `false` cuối coroutine để đợt không kết trước khi bom rơi.
- `Game.cs` (`HideOrphanCharges`, `Win`, `Lose`, `Update`): vào `Phase.Done`, ẩn hình bom có `host.go == null` (không nổ, giữ bom còn khối cho Rescue).
- `Store.cs` (`Buy`): khi đang có giao dịch chờ store, bấm món khác hiện toast `"Purchase in progress"`.
- `unity/tools/bench/tapgrid.cs`: đo thêm `missMs` cho các điểm chạm trượt.
- **Cần kiểm trong Unity:**
  1. Chạy `iap.cs` kịch bản `pending`/`late` khi thẻ thua đang mở → thẻ tự đổi sang nút cứu bằng xu, không mời mua lại.
  2. Giữ ngón trong lúc toà đang đổ (`Settle`), nhả tay ngay khi về `Plan` → không mất TNT.
  3. Chạm vào đống đổ nát / mảnh vỡ phía trước khối còn sống → không gắn TNT vào khối khuất sau.
  4. Dùng Sky Strike → đợt giữ nguyên cho tới khi bom rơi và nổ xong.
  5. Chạy `tapgrid.cs` kiểm `miss` max < 8 ms.

## [U-138] Dạy xoay ở level 2 (bỏ L16–19)
- `Economy.cs`: đổi intro `rotate` từ `at = 16` sang `at = 2, upto = 3` (nhắc lại ở L3 nếu chưa xoay ở L2; bỏ hẳn ở L16–19; người chơi cũ có `IntroDone("rotate")` không hiện lại).
- `Game.cs`: ở L2 (`EnterPlan`), nếu chưa xoay thì hiện `Swipe to turn` trước bài đặt bom (`lesson2WaitSwipe`), cho phép kéo xoay tự do; xoay vượt 25° (hoặc thả tay xoay > 30°) sẽ lưu xong và chuyển sang tay chỉ đặt bom L2; nếu không xoay sau 6 s thì tự qua (không lưu, sẽ nhắc lại ở L3).
- `Overlays.cs` (`Moment.Make`): hạ vị trí pill `swipe` xuống `-0.5 * size.y + BotSafeCss + 190` (dưới chân toà, trên dock) để không che chỗ đặt bom.
- **Cần kiểm trong Unity:**
  1. Save mới: vào L1 (chỉ đặt bom + BLAST) → thắng vào L2 thấy "Swipe to turn" dưới toà trước khi hiện tay đặt bom; xoay 1 lần thì biến mất và hiện tay đặt bom L2.
  2. Save mới vào L2 không xoay 6 s → tự qua bài đặt bom; qua L3 thấy nhắc lại 1 lần.
  3. Mở L16–19 với save chưa xoay → không hiện "Swipe to turn".
  4. Kiểm lời giải L1–2 vẫn thắng.

## [U-137] Giá Booster Bundle theo số booster đã mở + bảng cấu hình duy nhất trong Economy.cs
- `Economy.cs`:
  - Thêm `BundleCosts = { 0, 500, 950, 1450 }` và `BundlePrice(unlockedCount)` (500 / 950 / 1 450 xu cho 1 / 2 / 3 booster đã mở).
  - Nâng `BundleSmall` ($4.99 Demolition Pack) từ 1 200 lên 2 500 xu; `BundleMega` ($7.99 Mega Pack) từ 2 500 lên 4 500 xu.
  - Gom toàn bộ hằng số kiếm/tiêu xu, heo đất (`PiggyPerLevel/Min/Cap`), cứu màn, nhịp chào gói (`OfferFromLevel`, `GiftOpensFromLevel`, `OfferGapSec`, `RvFromLevel`, `StarterHours`, `ProgressHours`) về một bảng duy nhất trong `Economy.cs` (`OfferTiming.cs` và `Screens.cs` đọc lại từ đây).
  - Thêm `Economy.TrackCoins(delta, source, level)` và `Economy.TrackOfferView(id, placement, level)`; gắn vào `Game.cs` (thắng màn, rương, cứu màn), `Screens.cs` (`shop_view`, mua booster/bundle), `Store.cs` (thêm `id`, `level`, `coins` vào các sự kiện IAP).
- `IapCatalogExporter.cs`: cập nhật 2 500 / 4 500 xu và thêm đối chiếu `bundle_small`/`bundle_mega`.
- **Cần kiểm trong Unity:**
  1. Mở Shop với 1 / 2 / 3 booster đã mở → Booster Bundle hiện đúng 500 / 950 / 1 450 xu và trừ đúng khi mua.
  2. Kiểm Demolition Pack hiện `2,500 Coins` ($4.99), Mega Pack hiện `4,500 Coins` ($7.99).
  3. Chạy `IapCatalogExporter.ExportAndValidate()` → 0 lỗi.

## [U-125b] Đối chiếu & hoàn thiện logic rương tiến độ
- Đã rà commit `749aef34` của Claude đối chiếu toàn bộ yêu cầu U-125b:
  - `Economy.ChestStep(beaten, levelIdx, out from, out to)`: thắng mới L1→L11 cho chuỗi `0→1, 1→2, 2→3, 3→4, 4→5 (+100, Home=0/5), 0→1, 1→2, 2→3, 3→4, 4→5 (+100, Home=0/5), 0→1`.
  - Chơi lại màn cũ (`levelIdx < beaten`): `from == to == beaten % 5`, không cộng xu rương, thẻ hiển thị `"New levels fill the chest"` + mức hiện tại, thanh không chạy giả.
  - Bỏ toast `"Level Chest Unlocked"` trùng cảnh mở rương; thẻ `Cleared` tự chạy thanh (`ChestFill`) và bung xu rương.
  - Bổ sung: `Screens.OnChestTap` dùng `Economy.ChestEvery` thay số `5` cứng; `grant2x` gọi `Economy.TrackCoins(totalCoins, "win_x2", levelN)`.
- **Cần kiểm trong Unity:**
  1. Thắng mới L1–L11 → xác nhận thanh rương chạy từ `from` đến `to`, cộng `+100` đúng 1 lần ở L5 và L10, về Home ngay sau L5/L10 hiện `0/5`.
  2. Chơi lại L3 khi đang ở L7 → thẻ ghi `"New levels fill the chest"` và `2 / 5`, không cộng `+100`.

## [U-135] Khiên nhà xanh mọi màn + ô Use Safety Net ở OOPS + toast lên trên
- `Game.cs` (`HudUp`, `EnterPlan`, `KeepHud`, `ArmNet`):
  - `Hud.I.KeepRules(sim.keepCount > 0)` — bật khiên bảo vệ cạnh thanh % trên MỌI màn có nhà xanh (kể cả màn thường như L15, L19, không chỉ Hard/Boss).
  - Vào `Plan` khi có nhà xanh đặt `keepIntroT = 1.5f` để hiện khiên xanh nhỏ trên nóc mỗi nhà xanh trong 1.5 s đầu (`Hud.KeepTag` hỗ trợ `pct <= 0` làm khiên xanh, `pct > 0` làm pill % cam như cũ).
  - Thêm `ArmNet()` bật `netOn = true` từ OOPS retry mà chưa trừ kho; kho chỉ trừ 1 khi bấm BLAST (`NetUp`).
- `App.cs` (`PlayLevel`, `PlayRun`): thêm tham số mặc định `bool armNet = false`, gọi `game.ArmNet()` sau `PrePaid`.
- `Overlays.cs` (`Lose`):
  - Khi OOPS trước Lv.19: gợi ý đổi thành `"Tip the tower away from the blue building."`.
  - Khi OOPS từ Lv.19+ và đang có Safety Net (`Stock("net") > 0`): hiện ô bật/tắt `"Use Safety Net (N)"` (mặc định bật; ẩn nếu hết kho), TRY AGAIN mở lại màn với lưới đã bật.
- `UIKit.cs` (`ApplyToastPos`) + `Hud.cs` (`Visible`): khi HUD đang chơi hiển thị, toast đặt ở trên cùng ngay dưới thanh % (`-(Hud.I.TopInsetCss + 6)`), không che chân toà hay TNT.
- **Cần kiểm trong Unity:**
  1. Vào L15, L19, L20, L30 thấy khiên cạnh thanh % + khiên nhỏ trên nóc nhà xanh 1.5 s; vào L14 không có khiên.
  2. Thua OOPS ở L15 thấy gợi ý `"Tip the tower away from the blue building."`; thua OOPS ở L19 (khi có Net) thấy ô `"Use Safety Net"`, bấm TRY AGAIN lưới bật sẵn, kho chỉ trừ đúng 1 lúc bấm BLAST.
  3. Chụp toast trong gameplay ở L2, L14, L19 xác nhận nằm dưới thanh %, không che chân toà/TNT.

## [U-129b] Lớp IAP/quảng cáo sẵn sàng cắm SDK thật + `CB_TEST_STORE`
- `Services.cs`:
  - `IIAP`: thêm `Action<string, string> Reject { set; }` (từ chối / hết hạn giao dịch pending); `Services.IAP` đổi sang property tự động nối `Store.BindProvider` kể cả khi gán muộn sau `App.Awake`.
  - Thêm `RewardedOnce` gộp 2 callback SDK (`OnRewarded` + `OnClosed`) thành đúng 1 lần gọi `done(bool rewarded)`.
  - Thêm `UnityIapProvider : IIAP, IDetailedStoreListener` bọc sau `#if UNITY_PURCHASING` (đăng ký toàn bộ `Iap.All`, định tuyến `ProcessPurchase` qua `Deliver`, xử lý `OnPurchaseDeferred` → `Pending`, `RestoreTransactions` iOS/Android, không sửa `Packages/manifest.json`).
  - `MockIAP` (Editor): thêm `Reject` và `Expire(sku, reason)`.
- `Save.cs` & `Store.cs`:
  - Lưu `Save.D.shop.waiting` vào save (save cũ thiếu trường vẫn đọc bình thường); `Deliver` xoá `waiting` và ghi thưởng + `txn` trong 1 lần `Save.Write()`; `OnReject` xoá `waiting` và báo toast.
  - Thêm `Store.TestStore` (`#if CB_TEST_STORE`) và thu hẹp `Store.Sandbox` chỉ còn `#if UNITY_EDITOR || CB_TEST_STORE`: build ngoài Editor KHÔNG có define `CB_TEST_STORE` tuyệt đối không bật hộp mua giả hay cấp quà/quảng cáo giả (kể cả Development Build).
- `Overlays.cs` / `Screens.cs` / `Game.cs`: nhãn `"TEST STORE · IAP"` / `"TEST STORE · AD"` rõ ràng trên hộp giả lập; đủ analytics `shop_view`, `iap_tap`, `iap_purchase`, `iap_cancel`, `iap_fail`, `iap_pending`, `ad_rv_tap`, `ad_rv_complete`, `ad_rv_reward`, `ad_rv_cancel`, `level_end`, `level_continue`.
- `IapCatalogExporter.cs`: đổi đích xuất sang `unity/.loop/run/store-iap/`; cập nhật `iap.cs` theo mức xu mới của U-137.
- **Cần kiểm trong Unity:**
  1. Chạy `unity/tools/bench/iap.cs` → toàn bộ test đạt, save hoàn trả nguyên vẹn.
  2. Chạy `IapCatalogExporter.ExportAndValidate()` → xuất file vào `unity/.loop/run/store-iap/`, 0 lỗi.
  3. Kiểm build iOS/Android KHÔNG có `CB_TEST_STORE`: `Store.Sandbox == false`, ẩn nút ×2/RV, bấm mua không mở hộp giả; bật `CB_TEST_STORE`: hiện nhãn `TEST STORE` rõ ràng và đi hết luồng mua/RV.

## [U-117c] Luồng thua hai bước (Continue? → Try Again)
- `Overlays.cs` (`Lose`):
  - Bước 1 (`"CONTINUE?"`, hiện khi hết TNT và có ít nhất 1 cách chơi tiếp: đủ 900 xu, hoặc có RV, hoặc `Store.CanSell`): chỉ 1 lời mời làm nút xanh chính (`Play On 900` hoặc `FREE +3 TNT`), nút ✕ đỏ góc trên phải để từ chối; gói IAP tách thành `offerBanner` riêng có minh hoạ bên dưới khung, hiển thị giá địa phương `Store.Price(...)` (và hỗ trợ lật trang cho U-132). **TRY AGAIN ẩn ở bước 1.**
  - Bước 2 (hiện sau khi bấm ✕ từ chối, hoặc vào thẳng khi OOPS / không cứu được): hiện gợi ý, ô `"Use Safety Net"` (OOPS Lv.19+), thanh booster, nút xanh **"TRY AGAIN"** và `"Skip for Now"`.
  - `HoldToSee` ẩn đồng thời cả thẻ lẫn `offerBanner` bên dưới; `lc.refresh` vẫn cập nhật xu và vẽ lại Bước 1 khi giao dịch về muộn.
- **Cần kiểm trong Unity:**
  1. Thua hết TNT (có ≥ 900 xu, hoặc có RV / Mock store) → thấy Bước 1 `"CONTINUE?"`, 1 nút chính, banner IAP riêng phía dưới, KHÔNG có nút TRY AGAIN.
  2. Bấm ✕ → chuyển sang Bước 2 có gợi ý + booster + TRY AGAIN, ẩn banner IAP.
  3. Giữ `HOLD TO SEE` ở cả Bước 1 và Bước 2 → ẩn sạch thẻ và banner, thả ra hiện lại.
  4. Chạy `iap.cs` kiểm no-SDK 700 xu (vào thẳng Bước 2) và 900 xu (vào Bước 1 `Play On 900`).

## [U-132] Nối OfferTiming + GameClock + 4 SKU mới theo `unity/docs/offers-wiring.md`
- `Save.cs`: thêm `clock`, `gift`, `streak`, `offer` vào `ShopState` (giữ nguyên khi Restart from Level 1; save cũ thiếu trường vẫn đọc về 0 và tự `Migrate` từ `starter/starterT/foDay`).
- `Services.cs`: thêm `GameClock` dùng `GuardedClock` (iOS `clock_gettime_nsec_np(4)`, Android `elapsedRealtime`, Editor fallback `0`).
- `Economy.cs`, `Screens.StoreSku`, `IapCatalogExporter.cs`, `Store.cs`, `iap.cs`: thêm 4 SKU consumable `rescue_pack` ($3.99), `rescue_mega` ($5.99), `progress_1` ($1.99), `progress_2` ($2.99); giữ `fail_offer` trong `Iap.All` cho giao dịch cũ còn treo; gọi `OfferTiming.Bought` trong `Store.Grant`.
- `App.cs` + `Screens.cs`: gọi `GameClock.Read()` lúc khởi động & `OnApplicationPause(false)`; `CheckHomeOffer(afterLoss)` gọi `OfferTiming.OnHome` đúng 1 lần mỗi lượt về Home (sau thắng/mở app = `false`, từ Lose/Pause = `true`, mở Map hết màn bỏ qua); chip đếm giờ trên Home dùng `OfferTiming.Live`; Shop dùng `OfferTiming.Open` thay `EnsureStarterDeadline`; analytics đủ `offer_show`, `offer_open`, `offer_close`.
- `Game.cs` + `Hud.cs` + `Overlays.cs`:
  - Màn thua bỏ giới hạn thiếu ≤ 15 %, gọi `OfferTiming.Rescue` hiển thị 2 trang gói `rescue_pack` / `rescue_mega` ở banner bước 1.
  - Màn thắng hiện dòng `PIGGY BANK +N COINS` theo `OfferTiming.PiggyLine`.
  - Chip booster hết kho hiện nhãn `"▶+1"` theo `OfferTiming.RvBooster` (tối đa 1 lần/lượt chơi chung mọi booster).
- **Cần kiểm trong Unity:**
  1. Thắng L9 → về Home: Starter tự mở đúng 1 lần; tắt mở lại app: chip còn chạy giờ, thẻ không tự mở lại.
  2. Thua rồi về Home: không gói nào tự mở; bản không có `Store.CanSell`: không mở gói, không chạy đồng hồ.
  3. Màn thua L9+ có 2 trang gói lật qua lại (`rescue_pack` $3.99 / `rescue_mega` $5.99); màn OOPS không hiện gói cứu.
  4. Chạy `IapCatalogExporter.ExportAndValidate()` và `iap.cs` → 0 lỗi.

## [U-133] Nối chuỗi thắng 3/5/7 (`Streak.cs`) + quà ngày 7 bậc (`DailyGift7.cs`)
- `Game.cs`:
  - `Begin`: gọi `Streak.Begin` trước `HudUp()`, bắn `streak_end` nếu chuỗi cũ vừa đứt (kể cả khi tắt app ở thẻ thua).
  - `Blast`, `Ball`, `Sky`: gọi `Streak.Used` + `Save.Write()` ngay ở lần nổ / dùng booster đầu tiên.
  - `Win`: gọi `Streak.Win` cộng xu rương chuỗi 3/5/7 (40/60/100 xu) trong cùng `Save.Write()` với xu thắng màn, truyền `streakChestStep/Coins` lên `Overlays.Cleared`, bắn `streak_win` / `streak_chest`.
  - `Lose`: truyền `Streak.LoseLine` (`"Continue to keep your N-win streak!"`) lên Bước 1 và gọi `Streak.GiveUp` + `Save.Write()` + `streak_end` khi từ chối (✕ / Try Again / Home), KHÔNG gọi khi cứu màn.
- `Hud.cs` (`StreakChip`): chip chuỗi `xN` trên HUD khi `Streak.Shown >= 2`.
- `Screens.cs`:
  - Chip `WIN STREAK N · CHEST AT M` trên nút Play ở Home.
  - Đổi toàn bộ kiểm tra quà ngày (`dailyRedDot`, Shop card, `OnDailyTap`) sang `DailyGift7` + `GameClock.Day` (bỏ `DateTime.Now`), dựng thẻ quà 7 bậc (`40/50/60/70/80/100` xu + Ngày 7 tặng 1 booster ít nhất hoặc 300 xu), cộng quà và lưu `gift` trong 1 lần `Save.Write()`, bắn `gift_claim`.
- **Cần kiểm trong Unity / thiết bị thật:**
  1. Thử chuỗi thắng 3/5/7 từ L6+: L1–5 không hiện; thắng liên tiếp L6–L12 mở đủ 3 rương 40/60/100 xu; tắt app ở thẻ thua rồi vào lại → chuỗi về 0; cứu bằng xu/RV rồi thắng → chuỗi tăng 1.
  2. Quà ngày 7 bậc: nhận đủ 7 ngày không cộng 2 lần trong cùng ngày; **thử chỉnh giờ máy tới +1 ngày trên iPhone thật** → đồng hồ chống chỉnh giờ vẫn giữ trạng thái đã nhận.

## [U-109] Bộ haptic web (đã xong từ trước)
- Kiểm tra `git log`: đã được port hoàn chỉnh trong `6c341e23` (`Haptics.cs` 50 sự kiện + ngân sách 10/s + Android `Vibrator` + `Assets/Plugins/iOS/CBHaptics.mm`) và `f2c4e6d4` (`.meta` chỉ iOS), đã PASS ở vòng trước — bỏ qua theo hướng dẫn `backend.md`.

## [Research] 3 tài liệu cho Khai đọc và chốt
Đã ghi đầy đủ vào `/Users/khaile/cb-unity/unity/.loop/run/solo/research/` (ngoài repo):
1. `monetization.md`: đối chiếu từng gói bán với Đối thủ A, bảng xu kiếm/tiêu L1–L30 (tính trực tiếp từ `L01–L30.json`), vị trí/tần suất IAA, kế hoạch test & ngưỡng đổi giá.
2. `app-store-connect.md`: bảng 15 SKU chính (+ 1 SKU legacy) kèm Product ID, loại, giá USD/Apple Tier, mô tả EN, ảnh Review cần nộp, và hướng dẫn từng bước trên App Store Connect & Google Play Console.
3. `luong-choi-doi-thu.md`: phân tích 7 luồng chơi của Đối thủ A (chuyển động, nhịp thời gian, chỗ học/chỗ tránh, danh sách animation ưu tiên cho City Blast).
