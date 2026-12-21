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


---

# Phiên 2 — Sửa 14 lỗi rà độc lập ([U-147.1]..[U-147.14], chưa kiểm trong Unity)

Tất cả 14 commit bên dưới đã chạy `typecheck.sh` đạt `TYPECHECK OK` sau từng mục, **chưa kiểm trong Unity**.

## [U-147.1] Đồng hồ khởi động iOS `CBBootSeconds()` tránh xung đột header Apple
- Tạo `Assets/Plugins/iOS/CBClock.mm` (kèm `CBClock.mm.meta` đặt trong thư mục chỉ iOS theo mẫu `CBHaptics.mm`) xuất `extern "C" int64_t CBBootSeconds(void)` gọi `clock_gettime_nsec_np(CLOCK_MONOTONIC_RAW) / 1000000000ULL`.
- `Services.cs` (`GameClock.Boot`): đổi từ `[DllImport("__Internal")] clock_gettime_nsec_np(int)` sang `[DllImport("__Internal")] static extern long CBBootSeconds()`.
- Cập nhật mẫu code và ghi chú trong `unity/docs/offers-wiring.md` §4.
- **Cần kiểm trong Unity / Xcode:**
  1. Kiểm Inspector của `Assets/Plugins/iOS/CBClock.mm` chỉ tick iOS (khớp `CBHaptics.mm`).
  2. Build Xcode iOS (IL2CPP) không báo lỗi trùng khai báo `clock_gettime_nsec_np`; kiểm `GameClock.Now` tăng đúng khi đổi giờ máy trên iPhone thật.

## [U-147.2] `Store.waiting` có thời điểm và tự hết hạn sau 24 h
- `Save.cs`: thêm `[Serializable] public class PendingWait { public string id; public long t; }` và `ShopState.waitingAt` (giữ `waiting` cũ để migrate save cũ không mất dữ liệu).
- `Store.cs`: thêm `WaitingExpirySec = 24 * 3600`, `PruneWaiting()` tự migrate `waiting` cũ sang `waitingAt` với thời điểm hiện tại, xoá các mục quá 24 h (hoặc kẹp nếu đồng hồ bị đẩy tới trước > 1 h). `Deliver` vẫn kiểm trùng qua `S.txn` (`#txn`), nên giao dịch về muộn sau 24 h vẫn trao đúng 1 lần.
- **Cần kiểm trong Unity:**
  1. Chạy `unity/tools/bench/iap.cs` → toàn bộ test đạt.
  2. Thử save cũ chỉ có `shop.waiting: ["coins_1"]` (thiếu `waitingAt`) → load bình thường và được migrate.
  3. Đặt `waitingAt[0].t = now - 90000` (25 h trước) → `Store.IsWaiting` trả `false`, cho mua lại; gọi `MockIAP.Flush()` giao muộn vẫn cộng quà đúng 1 lần.

## [U-147.3] Thẻ thua ẩn banner gói cứu khi đang chờ duyệt hoặc vừa giao trong thẻ này
- `Store.cs`: thêm `RescueDeliverySeq` (tăng mỗi khi giao gói có `d.tnt > 0`), gọi `App.I.WalletChanged()` khi `MarkWaiting` và khi `OnReject` xoá chờ.
- `Overlays.cs` (`Lose`): lưu `rescueSeq0 = Store.RescueDeliverySeq` lúc mở thẻ; `rescueOfferHidden()` ẩn `offerBanner` nếu có bất kỳ gói cứu nào đang `Store.IsWaiting(...)` hoặc `Store.RescueDeliverySeq != rescueSeq0`.
- **Cần kiểm trong Unity:**
  1. Mở thẻ thua, mua `rescue_pack` ở chế độ `pending` → banner gói cứu lập tức ẩn (và nếu không đủ xu/RV thì chuyển sang bước 2).
  2. Khi thẻ thua đang mở, gọi `MockIAP.Flush()` để giao muộn gói cứu → thẻ hiện nút `Play On 900`, banner gói cứu vẫn ẩn.

## [U-147.4] Thẻ thua bước 2 hiện lại `Play On` khi ví đổi đủ 900 xu; sửa dòng mô tả mua xu nhanh
- `Overlays.cs` (`Lose`):
  - Theo dõi `lastWalletCoins` và `step2PlayOn`: nếu đang ở bước 2 mà số xu thay đổi (`lc.refresh()` hoặc sau khi mua gói xu nhanh) và `!isOops && canRescue && Save.D.coins >= 900` thì hiện lại `rbWrap` với nút xanh `Play On 900` (giữ nguyên ẩn nếu người chơi tự bấm ✕ từ bước 1 mà ví chưa đổi).
  - Trong `openQuickCoins`: chỉ nối chuỗi `"(enough for +N TNT Rescue!)"` khi `!isOops && canRescue`; khi OOPS hoặc đã cứu 1 lần chỉ ghi `"+1,000 Coins"`.
- **Cần kiểm trong Unity:**
  1. Thua hết TNT với 700 xu (vào thẳng bước 2 hoặc bấm ✕) → bấm dấu `+` trên thanh xu mua Mini Coin Pack → thấy nút `Play On 900` hiện lại và bấm cứu được.
  2. Thua OOPS (hoặc thua lần 2 sau khi đã cứu 1 lần) → bấm `+` trên thanh xu → hộp mua chỉ ghi `"+1,000 Coins"`, không ghi `"enough for +3 TNT Rescue!"`.

## [U-147.5] `RewardedOnce` chờ 1.5 s thời gian thật khi đóng quảng cáo trước thưởng
- `Services.cs` (`RewardedOnce`): thêm `GraceSec = 1.5f`. Khi `OnClosed()` tới trước `OnRewarded()`, chạy coroutine `WaitForSecondsRealtime(1.5f)` qua `UI.Run`; nếu `OnRewarded()` tới trong lúc chờ thì huỷ chờ và trả `true` ngay lập tức; quá 1.5 s mà chưa có thưởng mới trả `false`; cờ `sent` đảm bảo không bao giờ gọi `done` lần 2.
- **Cần kiểm trong Unity:**
  1. Gọi `OnClosed()` rồi gọi `OnRewarded()` sau 0.5 s (kể cả khi `Time.timeScale = 0`) → callback nhận `true` đúng 1 lần.
  2. Gọi `OnClosed()` không gọi `OnRewarded()` → sau ~1.5 s thời gian thật callback nhận `false` đúng 1 lần; gọi `OnRewarded()` muộn ở giây thứ 2 không gọi lại callback.

## [U-147.6] Lớp `UnityIapProvider` hoàn chỉnh cho Unity IAP 4.x (`UNITY_PURCHASING`)
- **Giả định phiên bản Unity IAP:** **Unity IAP 4.x (`com.unity.purchasing` 4.9.x – 4.12.x)** — sử dụng `IDetailedStoreListener`, `StandardPurchasingModule`, `ConfigurationBuilder`, `IAppleExtensions.RegisterPurchaseDeferredListener`, `IGooglePlayConfiguration.SetDeferredPurchaseListener`, `IGooglePlayStoreExtensions.IsPurchasedProductDeferred(Product)` và `RestoreTransactions(Action<bool, string>)`. (Nếu sau này nâng lên Unity IAP 5.x dùng `StoreController` async thì cần đổi adapter theo API v5.) Không sửa `Packages/manifest.json`.
- `App.cs` (`Awake`): dưới `#if UNITY_PURCHASING`, khi `Services.IAP is StubIAP` thì khởi tạo `new UnityIapProvider()`, gán `Services.IAP` (tự nối `Deliver`/`Reject`) và gọi `Initialize()`.
- `Services.cs` (`UnityIapProvider`):
  - Retry khởi tạo khi lỗi theo giãn cách `5 / 15 / 30 / 60 / 120 s` (`WaitForSecondsRealtime`), tránh chồng coroutine.
  - Khi `OnInitialized` (tức `Ready == true`), gọi `Screens.I.WalletChanged()` và `App.I.WalletChanged()` để cập nhật ngay giá và thẻ Shop/Home/Lose.
  - Android: đăng ký `IGooglePlayConfiguration.SetDeferredPurchaseListener` và kiểm `IGooglePlayStoreExtensions.IsPurchasedProductDeferred(prod)` trong `ProcessPurchase` → trả `Pending`, tuyệt đối không gọi `deliver` trước khi thanh toán hoàn tất.
  - `OnPurchaseFailed`: chỉ log chi tiết thô SDK vào `Services.Log`, truyền thông báo thân thiện qua `PlayerFailMessage(reason)` (hoặc `null` để dùng câu mặc định của `Store.cs`), không bao giờ hiện chuỗi lỗi thô của SDK lên toast.
- **Cần kiểm trong Unity (bản có cài `com.unity.purchasing` 4.12.x + define `UNITY_PURCHASING`):**
  1. Khởi động lúc tắt mạng → xác nhận log retry sau 5 s, 15 s…; bật mạng lại → `OnInitialized` chạy, Shop/Home tự hiện giá địa phương.
  2. Android test thẻ chậm (Slow test card, approves after a few minutes) → `ProcessPurchase` deferred không cộng xu/booster trước khi Google Play chốt thanh toán; sau khi chốt mới cộng đúng 1 lần.
  3. Test giao dịch fail → toast không chứa thông báo thô của SDK.

## [U-147.7] Đồng bộ nhãn chip `"▶+1"` và dùng chung cờ `rvBoosterUsed` với `GetMore`
- `Game.cs`: thay toàn bộ các lời gọi `Hud.I.ChipState(...)` lẻ (Net toggle, arm/disarm, `NetUp`, `ArmNet`, `PrePaid`, `UseBoosterAt` Ball/Sky) bằng `RefreshChips()`; thêm `RvBoosterUsed` và `MarkRvBoosterUsed()`.
- `Overlays.cs` (`MockAds.CanClaimFreeBooster` / `MarkFreeBoosterClaimed`): khi đang trong lượt chơi (`lastGameRef != null`), đọc và cập nhật chung `lastGameRef.RvBoosterUsed` (tối đa 1 quảng cáo booster mỗi lượt chơi chung cả chip lẫn `GetMore`).
- **Cần kiểm trong Unity:**
  1. Ở L9+ có 1 Ball: dùng xong 2 cú vung → chip Ball chuyển sang `"▶+1"`.
  2. Xem RV từ chip `"▶+1"` → các chip booster 0 khác đổi thành `"+"`; bấm mở `GetMore` của booster khác → hiện `"Free +1 used this level"`, không hiện nút `"+1 FREE"`.
  3. Ngược lại, xem `"+1 FREE"` trong `GetMore` (từ HUD hoặc thẻ thua bước 2) → mọi chip 0 trên HUD mất `"▶+1"`, không thể xem thêm RV booster nào nữa trong cùng lượt.

## [U-147.8] Toast `"Rescue Pack added to your wallet"` khi rời thẻ thua mà gói cứu về
- `Game.cs` (`LoseOpen`), `App.cs` (`LoseCardOpen`), `Store.cs` (`Deliver`): khi giao gói có `d.tnt > 0` mà thẻ thua đã đóng (`!App.I.LoseCardOpen`), hiện toast `"Rescue Pack added to your wallet"`.
- **Cần kiểm trong Unity:**
  1. Mở thẻ thua, mua `rescue_pack` ở chế độ `pending`, bấm Home rời thẻ thua, rồi gọi `MockIAP.Flush()` → thấy toast `"Rescue Pack added to your wallet"` và số xu đã cộng đủ `1000 + 900`.

## [U-147.9] Thẻ thắng hiển thị đủ xu rương chuỗi thắng (40/60/100)
- `Overlays.cs` (`Cleared` & `WinSequenceRoutine`): lưu `streakChestRt` của dòng rương chuỗi thắng và bay `streakChestCoins` lên `walletRt` (cộng `addShownWallet`), giúp số ví hiển thị khớp `Save.D.coins` (cả khi bật lẫn tắt Reduce Motion).
- **Cần kiểm trong Unity:**
  1. Thắng liền L6→L8 (mở rương chuỗi 3: +40 xu), L10 (mở cả rương 5 màn +100 và rương chuỗi 5 +60) → kiểm số ví trên thẻ thắng nhảy khớp đúng `Save.D.coins` sau khi xu bay xong.

## [U-147.10] `Game.Win` chỉ gọi `Save.Write()` đúng 1 lần
- `Screens.cs`: thêm tham số mặc định `SyncPiggyBank(bool write = true)`.
- `Game.cs` (`Win`) và `Store.cs` (`Grant`): gọi `Screens.SyncPiggyBank(false)` để toàn bộ thay đổi thắng màn (level, xu, rương, heo đất, chuỗi thắng, điểm cao) lưu trong 1 lần `Save.Write()` duy nhất.
- **Cần kiểm trong Unity:**
  1. Đặt breakpoint/log ở `Save.Write()` khi thắng 1 màn mới → xác nhận chỉ ghi 1 lần duy nhất trong `Game.Win`.

## [U-147.11] Sửa 4 lỗi analytics
- `Game.cs` (`RescueAd` / `DoRescue(bool viaAd)`) + `Overlays.cs` (`Lose` thêm tham số tuỳ chọn `onRescueAd`): cứu bằng quảng cáo không cộng/trừ 900 xu giả và không bắn `coin_delta -900` (chỉ bắn `level_continue` kèm `via="ad"`).
- `Store.cs` (`Grant` trả tổng xu cộng, `Deliver` gọi `Economy.TrackCoins(coinsAdded, "iap_" + d.id)`) + `Overlays.cs` (`GetMore` gọi `Economy.TrackCoins(-b.packCost, "getmore_" + b.key)`).
- `Overlays.cs` (`Lose` dùng `HashSet<string> shownOfferIds`) + `Screens.cs` (`ShowShop` dùng `shopShownOfferId` & `shopWasOpen`): `offer_show` chỉ bắn 1 lần mỗi lần mở thẻ (và mỗi trang được xem ở thẻ thua), không bắn lặp khi `refresh` hoặc redraw Shop.
- `Overlays.cs` (`ShowInlineMockIap`): nút `CANCEL` bắn `iap_cancel`.
- **Cần kiểm trong Unity (Console bật Debug):**
  1. Cứu bằng RV ở thẻ thua → Console có `level_continue ... via=ad`, KHÔNG có `coin_delta delta=-900`.
  2. Mua gói xu / mua booster trong `GetMore` → Console có `coin_delta` tương ứng.
  3. Mở thẻ thua, kích `WalletChanged` / mở `GetMore` rồi đóng → `offer_show` cho `rescue_pack` chỉ hiện 1 lần; lật sang trang 2 mới bắn 1 lần cho `rescue_mega`.
  4. Bấm mua gói cứu hoặc `+` xu ở thẻ thua rồi bấm `CANCEL` → Console có `iap_cancel`.

## [U-147.12] Trở lại từ nền làm mới chip/chấm đỏ; đồng hồ thẻ gói chạy
- `App.cs` (`OnApplicationPause(false)`): sau `GameClock.Read(); Save.Write();` gọi `Screens.I.OnAppResume()`.
- `Screens.cs`: lưu `offerModalTimerTxt` / `offerModalId` / `offerModalSecs` / `offerModalRefT` trong `ShowOfferModal`, cập nhật đếm ngược mỗi khung hình trong `LateUpdate()` (ẩn chip khi chạm 0), và làm mới `Refresh()` + Shop + thẻ gói đang mở trong `OnAppResume()`.
- **Cần kiểm trong Unity / thiết bị:**
  1. Mở thẻ gói Starter/Progress trên Home → quan sát đồng hồ `LIMITED TIME · HH:MM:SS` đếm ngược từng giây.
  2. Đưa app xuống nền qua ngày mới hoặc qua hạn gói rồi mở lại → chấm đỏ quà ngày tự bật / chip đếm giờ tự cập nhật hoặc ẩn khi hết giờ.

## [U-147.13] U-135(4): câu bật Net `"Net ready!"` và không báo `"Hit what still stands."` khi chưa nổ TNT
- `Game.cs`: bật Net (`Chip("net")` và `ArmNet`) toast đúng `"Net ready!"`; `WaveEnd` chỉ toast `"Hit what still stands."` khi `stepDef == null && charges.Exists(c => c.fired)`.
- **Cần kiểm trong Unity:**
  1. Bật Net từ chip hoặc từ OOPS TRY AGAIN → toast ghi `"Net ready!"`.
  2. Vào màn có Wrecking Ball, dùng Ball trước khi nổ quả TNT nào (chưa đủ 85 %) → hết sóng không hiện `"Hit what still stands."`.

## [U-147.14] U-137: một bảng cấu hình duy nhất trong `Economy.cs`
- `Economy.cs`: xoá các hằng số không ai đọc (`Config.IAP_READY`, `Config.ADS_READY`, `Economy.DailyCoins`, `Economy.BundleCost`); gom mốc quảng cáo và nhịp quảng cáo của `MockAds` (`RvFromLevel = 5`, `InterstitialFromLevel = 15`, `AdSessionGraceSec`, `AdInterstitialCooldownSec`, `AdPostRewardedCooldownSec`, `AdWinsBetweenInterstitials`) cùng mốc level/giờ của gói đếm giờ (`StarterAfterLevel = 9`, `Progress1AfterLevel = 20`, `Progress2AfterLevel = 30`, `TimedOfferHours = 48`) vào `Economy.cs`.
- `OfferTiming.cs`, `Overlays.cs` (`MockAds`, `PreLevel`), `Screens.cs` (bỏ bản sao `PiggyPerLevel/Min/Cap`, badge `"LIMITED " + od.hours + "H"`), `Store.cs`, `Hud.cs` đều đọc trực tiếp từ `Economy` và `Iap`.
- **Cần kiểm trong Unity:**
  1. Đổi thử `Economy.TimedOfferHours` hoặc `Economy.RvFromLevel` → toàn bộ Shop, `OfferTiming`, `MockAds` tự đổi theo mà không cần sửa file thứ hai.
  2. Chạy `IapCatalogExporter.ExportAndValidate()` và `iap.cs` → 0 lỗi.
