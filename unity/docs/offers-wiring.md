# Nối luật chào gói, chuỗi thắng, quà 7 ngày (U-132, U-133)

Luật nằm trong ba file không gọi Unity và không tự lưu: `OfferTiming.cs`, `Streak.cs`, `DailyGift7.cs` (kèm `GuardedClock`).
Lượt build chỉ cần: đọc giờ, gọi hàm, hiện kết quả, cộng quà, rồi lưu **quà và trạng thái trong cùng một `Save.Write()`**.
Mọi con số ở `OfferConfig`, `StreakConfig`, `DailyGiftConfig` đầu mỗi file; dời nguyên lớp sang `Economy.cs` được.

## 1. Lịch chào

| Sự kiện | Gói | Lần đầu | Tần suất |
|---|---|---|---|
| Về Home sau khi thắng L9 | `starter` | L9 | tự mở 1 lần trong đời, 48 h |
| Về Home sau Boss L20 | `progress_1` | L20 | tự mở 1 lần, 48 h |
| Về Home sau Boss L30 | `progress_2` | L30 | tự mở 1 lần, 48 h |
| Heo đất đầy (5 000) | `piggy_bank` | L34 | 1 lần mỗi lần đầy, khi không có gói đếm giờ nào đang chạy |
| Hết TNT mà chưa thắng | `rescue_pack` + `rescue_mega` | L9 | mọi lần; không hiện khi OOPS |
| Booster đã mở mà hết, có RV | nhãn "▶ +1" | L9 | 1 lần mỗi lượt chơi, tính chung mọi booster |
| Thắng màn mới | dòng "+N" heo đất | L9 | mỗi lần thắng, tới khi đầy |
| Về Home, chưa nhận quà ngày | quà ngày | sắp chơi L6 | tự mở 1 lần/ngày |

Trần: mỗi lần về Home tối đa 1 thẻ tự mở; hai gói tự mở cách nhau ít nhất 1 giờ; chỉ một gói đếm giờ chạy cùng lúc; từ màn thua về
Home thì không gói nào tự mở; L1–8 không chào gì; cửa hàng chưa bán được thì đồng hồ không chạy.
Quà ngày đi trước gói (U-312(c), F036, Khai duyệt 01/01/2027): lần đầu về Home trong ngày (thường là lúc mở app) mở quà
miễn phí; gói tới hạn tự mở ở lần về Home sau (cùng phiên cũng được, trần 1 gói/phiên chỉ đếm gói), nên mỗi lần về Home vẫn
tối đa 1 thẻ. Gói đầu không bị quà chiếm mất: thắng L10 lần đầu thì Next đi qua Home (`NextViaHome`). Trước U-312 gói đi
trước, quà giữ chấm đỏ.

## 2. Quà

| | Bậc | Xu |
|---|---|---|
| Quà ngày 1–6 | mỗi ngày 1 bậc, bỏ ngày không mất bậc | 40, 50, 60, 70, 80, 100 |
| Quà ngày 7 | 1 booster người chơi đang có ít nhất | khoảng 300 (Net 250); chưa mở booster nào thì 300 xu |
| Rương chuỗi 3 / 5 / 7 | mỗi bộ 3 rương tối đa 1 lần/7 ngày | 40 / 60 / 100 |
| **Tổng tối đa mỗi tuần** | | **900** (850 nếu ngày 7 ra Net) |

Rương 5 màn (100 xu) và xu thắng màn không tính vào đây và không đổi.

## 3. Save

`Save.cs`, thêm vào `ShopState` (để "Restart from Level 1" không cho nhận lại quà hay gói):

```csharp
public ClockState clock; public DailyState gift; public StreakState streak; public OfferState offer;
```

Save cũ thiếu trường: `JsonUtility` để giá trị 0, đúng nghĩa "chưa dùng". `Save.Load`, sau khi có `D`, trước `Write()`:

```csharp
OfferTiming.Migrate(ref D.shop.offer, D.shop.starter, D.shop.starterT);
DailyGift7.Migrate(ref D.shop.gift, D.shop.foDay);
```

`Save.Restart`: `Streak.Restart(ref D.shop.streak)` trước `Write()`.
`foDay`, `starterT` giữ trong `ShopState` để đọc save cũ; không chỗ nào khác dùng nữa.

## 4. Đồng hồ

`Services.cs`, một chỗ đọc giờ duy nhất:

```csharp
public static class GameClock
{
    public static long Now { get; private set; }
    public static int Day { get; private set; }
#if UNITY_IOS && !UNITY_EDITOR
    [DllImport("__Internal")] static extern long CBBootSeconds();   // Assets/Plugins/iOS/CBClock.mm (CLOCK_MONOTONIC_RAW)
    static long Boot() { return CBBootSeconds(); }
#elif UNITY_ANDROID && !UNITY_EDITOR
    static long Boot() { using (var c = new AndroidJavaClass("android.os.SystemClock")) return c.CallStatic<long>("elapsedRealtime") / 1000; }
#else
    static long Boot() { return 0; }
#endif
    public static void Read()
    {
        Now = GuardedClock.Read(ref Save.D.shop.clock, DateTimeOffset.UtcNow.ToUnixTimeSeconds(), Boot());
        Day = GuardedClock.Day(Now, (int)TimeZoneInfo.Local.GetUtcOffset(DateTime.UtcNow).TotalSeconds);
    }
}
```

Gọi `GameClock.Read()`: sau `Save.Load`; khi app trở lại (`OnApplicationPause(false)`, rồi `Save.Write()`); đầu `ShowHome`, `ShowShop`,
`Game.Win`; ngay trước khi nhận quà. Đồng hồ đếm ngược chạy từng giây thì trừ dần `secsLeft` bằng `Time.realtimeSinceStartup`.
Không đọc `DateTime.Now` cho quà hoặc gói ở chỗ khác. `CBBootSeconds()` (trong `Assets/Plugins/iOS/CBClock.mm`, gọi `clock_gettime_nsec_np(CLOCK_MONOTONIC_RAW)`) tránh xung đột kiểu `clockid_t` với header Apple khi build IL2CPP iOS; **cần thử trên iPhone và Android thật**.

Chặn được: chỉnh giờ tới hoặc lùi khi máy vẫn bật. Không chặn hết: chỉnh giờ tới **rồi khởi động lại máy** được thêm 1 quà mỗi lần
(trả giờ về thì bị khoá lại bấy nhiêu ngày, tối đa 7); đổi múi giờ mượn trước được 1 ngày. Chặn hẳn cần giờ từ server.

## 5. Điểm nối

`S = Save.D.shop`. Hàm dựng ngữ cảnh đặt ở `Screens.cs`:

```csharp
static OfferCtx OfferNow(bool afterLoss)
{
    GameClock.Read();
    int open = 0; foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) open++;
    return new OfferCtx { beaten = Save.D.level, now = GameClock.Now, day = GameClock.Day, canSell = Store.CanSell, boostersOpen = open,
        piggy = SyncPiggyBank(), piggyCap = PiggyCap, giftReady = DailyGift7.CanClaim(ref Save.D.shop.gift, GameClock.Day), afterLoss = afterLoss };
}
```

| File, hàm | Gọi | Lúc nào | Analytics |
|---|---|---|---|
| `App.Start` (sau `Studio()`), `App.GoHome` | `OfferTiming.OnHome(ref S.offer, ctx)`, `Save.Write()`, mở thẻ theo `kind` / `id` | mỗi lần **đến** Home, không gọi ở tab Home hay nút Back của Map. Thêm tham số `afterLoss` cho `GoHome`: thẻ thua và Pause > Home = true, thẻ thắng = false. `PlayLevel` hết màn (mở Map ngay) thì bỏ qua | `offer_show {id, trigger:"home", level, secs_left}`; quà: `gift_show {step}` |
| `Screens.ShowHome`, trong `refreshers` | `OfferTiming.Live(ref S.offer, ctx)` | chip gói + đếm ngược; `None` thì ẩn; bấm chip mở thẻ gói | bấm: `offer_open {id, from:"chip"}` |
| `Screens.ShowShop` | `OfferTiming.Open(ref S.offer, ctx)`, `Save.Write()` | thay `EnsureStarterDeadline` (xoá hàm này); thẻ gói đếm giờ dùng chung cho 3 id | `shop_open {level}`, `offer_show {id, trigger:"shop"}` |
| `Store.Grant` | `OfferTiming.Bought(ref S.offer, d.id)` | cạnh dòng `S.starter = true` (giữ dòng đó) | đã có `iap_purchase` |
| Nút ✕ của thẻ gói | không | | `offer_close {id, trigger}` |
| `Screens.OnDailyTap`, nút Claim ở Shop, thẻ quà ngày | `DailyGift7.Claim(ref S.gift, GameClock.Day, DailyGift7.PickBooster(...))`; `!Any` thì toast "come back tomorrow"; cộng quà; `Save.Write()` | bấm nhận. Các ô của thẻ: `Preview(1..7, booster)`, ô hiện tại: `NextStep` | `gift_claim {step, coins, booster}` |
| `Screens` (`dailyRedDot`, `claimed`) | `DailyGift7.CanClaim(ref S.gift, GameClock.Day)` | thay so sánh `foDay` | |
| `Game.Begin` | `Streak.Begin(ref S.streak, idx + 1, idx >= Save.D.level)` **trước** khi vẽ HUD; chip: `Streak.Shown` | mỗi lần vào màn, cả chơi lại | nếu chuỗi vừa mất: `streak_end {n}` |
| `Game.Blast` (sau kiểm tra `wv.Count`), `Ball`, `Sky` (dòng đầu) | `if (Streak.Used(ref S.streak, levelIdx + 1, levelIdx >= Save.D.level)) Save.Write();` | nổ hoặc dùng booster đầu tiên. **Thiếu chỗ nào thì màn thắng bằng chỗ đó không được tính** | |
| `Game.Win` | `Streak.Win(ref S.streak, levelIdx + 1, firstWin, GameClock.Day)`; cộng xu; dùng chung `Save.Write()` sẵn có | sau khi tính `firstWin` (dòng này đọc `Save.D.level` cũ) | `streak_win {n}`, `streak_chest {step, coins}` |
| `Game.Win` → `Overlays.Cleared` | `OfferTiming.PiggyLine(levelIdx + 1, firstWin, before, after)`; `before` = `S.pk[0]`, `after` = `SyncPiggyBank()` sau khi tăng `level` | dòng "+N" | |
| `Game.Lose` → `Overlays.Lose` | `OfferTiming.Rescue(levelIdx + 1, reason != null, placeable, Store.CanSell, Boosters.Unlocked("wreck"))` | banner lật trang dưới lời mời chơi tiếp, bước 1 (U-117c). Bỏ điều kiện thiếu ≤ 15 % | `offer_show {id, trigger:"lose", level, pct}` mỗi trang được xem |
| `Overlays.Lose` | `Streak.LoseLine(S.streak, levelN, !beaten)` | bước 1, `null` thì ẩn | |
| `Overlays.Lose`: từ chối (✕ ở bước 1), Try again, Home | `Streak.GiveUp(ref S.streak, levelN, !beaten)`, `Save.Write()` | khi thôi chơi tiếp. Không gọi khi cứu bằng quảng cáo, xu hoặc gói | `streak_end {n}` |
| `Hud` / `Game` chip booster | `OfferTiming.RvBooster(levelIdx + 1, Unlocked, Have(key), MockAds.RewardedAvailable(), usedThisTry)` | hiện "▶ +1"; `usedThisTry` là một bool của `Game`, bật khi RV xong; cộng `OfferConfig.RvBoosterN` | đã có `ad_rv_tap`, `ad_rv_complete`; placement `booster_chip` |
| `Screens` nút Play | `Streak.Shown`, `Streak.NextChest` (0 = bộ rương tuần này đã hết) | chip chuỗi | |

## 6. SKU cần thêm (`Economy.cs`, `Screens.StoreSku`, `IapCatalogExporter`)

| id | SKU gợi ý | Giá | Nội dung | Nguồn |
|---|---|---|---|---|
| `rescue_pack` | `rescue.pack` | $3.99 | tnt 3, ball 1, 1 000 xu | U-132 |
| `rescue_mega` | `rescue.mega` | $5.99 | tnt 3, boosterEach 2, 0 xu | U-132 |
| `progress_1` | `progress.1` | $1.99 | 1 200 xu + 1 mỗi booster đã mở | **giá theo U-132, nội dung là đề xuất** |
| `progress_2` | `progress.2` | $2.99 | 1 800 xu + 2 mỗi booster đã mở | **giá theo U-132, nội dung là đề xuất** |

Bốn gói đều là consumable; "1 lần" do `OfferState` giữ. `fail_offer` $4.99 bỏ khỏi thẻ thua, nhưng giữ trong `Iap.All` nếu đã từng bán,
để giao dịch còn treo vẫn được trao. `Store.Grant` đã trao đúng `tnt` / `ball` / `boosterEach`, không cần sửa thêm.
Phép kiểm chéo trong `IapCatalogExporter` đang kiểm `FailOffer`: đổi sang 4 id mới.

## 7. Kiểm sau khi nối

- Thắng L9 → Home: Starter mở một lần; tắt mở app: chip còn, giờ vẫn chạy, thẻ không tự mở lại.
- Thua rồi về Home: không gói nào tự mở. Bản release chưa có store thật: không gói, không đồng hồ.
- Đổi giờ máy tới 1 ngày trên iPhone thật, mở lại app: quà ngày vẫn báo đã nhận.
- Thua ở L10+ với chuỗi ≥ 2, tắt app ở thẻ thua, mở lại và chơi lại màn đó: chuỗi về 0. Cứu rồi thắng: chuỗi tăng 1.
