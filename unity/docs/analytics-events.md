# Sự kiện đo (U-217; gửi GameAnalytics: U-315)

Khung đo trong máy. Danh sách theo `unity/.loop/run/product-loop/UA-PLAN.md` §5.2. Code: `Assets/Scripts/Analytics.cs`
(`LocalAnalytics`, `AnalyticsLog`, `AnalyticsPump`), các chỗ gọi `Services.Analytics.Event(...)`. Kiểm: `unity/tools/bench/u217.cs`.
Gửi lên GameAnalytics (tắt tới khi có khoá và công tắc): `Assets/Scripts/GameAnalyticsSink.cs`, §5, bench `u315.cs`.

## 1. Ghi ở đâu, gửi đi đâu

- **Mọi bản, cả bản store**, ghi từng sự kiện thành một dòng JSON vào tệp trong máy:
  `Application.persistentDataPath/analytics/events.jsonl`. Tệp quá 1 MB thì đổi tên thành `events.1.jsonl` (tệp `.1` cũ bị xoá),
  nên tối đa khoảng 2 MB.
- **Tệp này không gửi đi đâu.** Việc gửi là của GameAnalytics (U-315, §5), chỉ bật khi có tệp khoá và công tắc
  (`GameAnalyticsSink.ReleaseOn`, hoặc bản Development có `"dev": true`). Bản store hiện tại chưa bật: không mạng, không tài khoản,
  không key, không id máy, không id quảng cáo, không tên, nên câu "Data Not Collected" (Privacy Label, Data Safety) vẫn đúng.
  Trước khi bật ở bản store phải sửa hai câu trả lời đó (§5.5).
- Bộ đệm ghi xuống đĩa: ngay khi có `level_end`, `level_quit`, `level_continue`, `session_end`, `iap_purchase`, `iap_fail`, `error`;
  còn lại mỗi 5 giây hoặc khi đủ 8 KB; và khi app về nền. App bị tắt lúc đang chạy thì mất tối đa 5 giây cuối.
- Ổ đĩa lỗi 3 lần liền thì thôi ghi tới lần mở app sau. Không lần nào làm game dừng hay báo lỗi.
- Bản debug (Editor, Development Build) vẫn in dòng `[analytics] <ev> k=v ...` trên Console như `LogAnalytics` cũ,
  có thêm `try_n` và `sec`. `LogAnalytics` vẫn còn trong `Services.cs`, không ai dùng.
- Lấy tệp ra:
  - Editor: đường dẫn ở `CityBlast.AnalyticsLog.FilePath` (bench u217 in ra).
  - Android: `adb pull /sdcard/Android/data/<package>/files/analytics/events.jsonl` (persistentDataPath mặc định của Unity).
  - iOS: `Documents/analytics/` trong vùng chứa app. Bản Xcode cài thẳng: Devices and Simulators > Download Container.
    Bản TestFlight thì không lấy được, phải chờ SDK.

Ví dụ một dòng:

```json
{"t":1767260400,"ev":"level_end","seq":14,"level":1,"slot":1,"res":"win","pct":0.9667,"waves":1,"tnt_used":2,"tnt_left":1,"sec":21.4,"try_n":1,"build":"1.0","bguid":"1a2b3c4d","platform":"android","country":"PH","day_since_install":0,"session_n":1}
```

## 2. Trường chung (mọi dòng)

| Trường | Nghĩa |
|---|---|
| `t` | Giờ UTC, giây unix, theo đồng hồ máy |
| `ev` | Tên sự kiện |
| `seq` | Thứ tự trong lần mở app này, từ 1. Mỗi lần mở app đếm lại |
| `build` | `Application.version` (vd `1.0`) |
| `bguid` | 8 ký tự đầu của build GUID: phân biệt hai bản cùng số version |
| `platform` | `ios`, `android`, `editor`, ... Dòng `editor` không phải người chơi |
| `country` | 2 chữ hoa theo **cài đặt vùng / ngôn ngữ của máy** (Android `Locale.getCountry`, nơi khác theo culture .NET). Không phải GPS hay IP. Trống khi không biết (iOS có thể trống) |
| `day_since_install` | `GameClock.Day` trừ ngày mở app đầu tiên (`Save.D.shop.offer.firstDay`). 0 là ngày cài |
| `session_n` | Số lần mở app từ đầu (`Save.D.shop.sess`, đếm mỗi lần khởi động nguội) |

Tham số nào sự kiện đã tự đặt thì giữ nguyên, khung không ghi đè.

## 3. Các sự kiện

| Sự kiện | Tham số | Gửi ở đâu | Tình trạng |
|---|---|---|---|
| `session_start` | `kind` `cold` (mở app) / `back` (về lại sau ≥ 30 s), `away` (giây, khi `back`) | `AnalyticsLog.Begin`, `OnPause(false)` | Mới |
| `session_resume` | `away` (< 30 s): cùng phiên, không tính phiên mới | `OnPause(false)` | Mới |
| `session_end` | `sec` (giây dùng thật từ lúc phiên bắt đầu / tiếp tục), `why` `pause` / `quit` | `OnPause(true)`, `OnQuit` | Mới |
| `tutorial_step` | `level`, `slot`, `step`, `done` (true = bài đó xong: học rồi hoặc bỏ qua) | `Game.Tut` | Mới |
| `level_start` | `level`, `slot`, `retry`, **`try_n`** | `Game.Begin` | Có, thêm `try_n` |
| `level_end` | `level`, `slot`, `res` `win` / `lose`, `pct`, `waves`, **`tnt_used`**, **`tnt_left`**, **`fail_reason`** (khi thua), **`sec`**, **`try_n`** | `Game.Win`, `Game.Lose` | Có, đủ tham số |
| `level_quit` | `level`, `slot`, `how` `home` / `restart`, `pct`, `waves`, `tnt_used`, `tnt_left`, `sec`, `try_n` | `Game.Quit` (thẻ Pause) | Mới |
| `level_continue` | `level`, `slot`, `wave`, `pct`, `via` `coins` / `ad` / `iap` | `Game.DoRescue` | Có, thêm `iap` |
| `booster_use` | `key` (`wreck`, `sky`, `net`, `tnt3`), `level`, `slot`, `source` `stock` / `pick`, `wave` | `Game.Spend`, `Game.PrePaid` | Mới |
| `prelevel_pick` | `level`, `slot`, `picks` (`wreck+net`) | `Game.PrePaid` | Có |
| `booster_refund` | `key`, `level`, `slot`, `why` `left` (rời màn: Home, Restart, màn khác) / `relaunch` (app tắt giữa chừng) / `stale` | `Boosters.RefundPick` (U-307(a): booster chọn trước màn, rời màn khi chưa nổ lần nào) | Mới |
| `loop_level` | `level` (vị trí p, sau màn cuối), `slot` (file màn gốc), `name` (tên màn gốc), `group` `normal` / `easy` / `hard` / `super` / `rest`, `how` `new` (màn chưa thắng bao giờ, phát trước) / `round` (rút trong vòng) / `any` / `again` / `other` | `LevelLoop.Started` (U-343: lượt đầu của một vị trí sau màn cuối; chơi lại, thử lại không gửi). Các sự kiện màn khác vẫn có `level` = p và `slot` = màn gốc | Mới, ngủ tới khi bật `LevelLoop.On` |
| `coin_delta` | `delta`, `source`, `balance`, `level` | `Economy.TrackCoins` | Có |
| `offer_view` | `id`, `placement`, `level`, `coins` | `Economy.TrackOfferView` | Có |
| `offer_show` | `id`, `trigger`, `level`, `secs_left` (ở thẻ thua: `slot`, `pct`) | `Screens`, `Overlays` | Có |
| `offer_open` / `offer_close` | `id`, `from` / `trigger` | `Screens` | Có |
| `shop_view` | `level`, `coins`, `boosters_open` | `Screens` | Có |
| `iap_tap` / `iap_purchase` / `iap_fail` / `iap_cancel` / `iap_pending` | `sku`, `id`, `usd`, `mock`, `level`, `coins` | `Store.Track` (và thẻ mua thử) | Có. Bỏ dòng `mock` true khỏi báo cáo |
| `ad_rv_tap` / `ad_rv_complete` / `ad_rv_reward` / `ad_rv_cancel` | `placement`, `mock` | `Overlays` | Có, ngủ tới khi bật quảng cáo |
| `ad_int_show` | `placement`, `level`, `mock` | `Overlays` | Có |
| `gift_show` / `gift_claim` | `step` / `step`, `coins`, `booster` | `Screens` | Có |
| `back_gift` | `coins` | `App.BackGift` | Có |
| `streak_win` / `streak_chest` / `streak_end` | `n` / `step`, `coins` / `n` | `Game`, `App` | Có |
| `life_lost` | `level` (màn của lượt mất mạng), `how` `lose` (rời thẻ thua) / `quit` (rời màn khi chưa xong: Home, Restart, Map) / `relaunch` (app tắt giữa lượt), `lives` (mạng còn lại) | `App.SettleTry` (U-319: mạng chỉ mất khi lượt đã nổ mà không thắng kết thúc; Play On rồi thắng không mất) | Mới |
| `lives_out` | `level` | `App.SettleTry`, khi mạng còn 0 | Mới |
| `lives_card` | `from` (`home`, `map`, `chest`, `next`, `retry`, `skip`, `restart`, `pill`), `lives` (mạng còn lúc mở) | `Overlays.MoreLives` | Mới |
| `lives_refill` | `coins` (xu trả), `lives` (mạng trước khi nạp) | `Overlays.MoreLives` (nút Refill) | Mới |
| `life_ad` | `lives` (mạng sau khi cộng) | `Overlays.MoreLives` (xem quảng cáo +1) | Mới, ngủ tới khi bật quảng cáo |
| `error` | `kind` `error` / `exception` / `assert`, `msg` (dòng đầu, ≤ 120 ký tự, đường dẫn thay bằng `<path>`), `where` (khung đầu của stack), `level` (0 = ngoài màn), `device` | `AnalyticsLog.OnLog` | Mới |
| `low_fps` | `level`, `fps` (trung bình 5 s), `device`, `q` (quality level), `w`, `h` | `AnalyticsLog.Tick` | Mới |
| `ad_revenue` | `placement`, `format`, `network`, `usd` | | Chưa: làm cùng SDK quảng cáo (U-218) |
| `install_source` | `utm_source`, `utm_campaign`, `utm_content` | | Chưa: cần thư viện Play Install Referrer và thử bằng link thật |

### Bước hướng dẫn (`tutorial_step.step`)

Mỗi tên gửi tối đa 1 lần mỗi lượt chơi. Đánh dấu `*` là `done` true.

| Màn | Các bước theo thứ tự |
|---|---|
| L1 | `l1_place` (tay chỉ chỗ đặt), `l1_more` ("One more TNT!", khi chỗ 2 ở phần khác và còn TNT), `l1_blast` ("Tap BLAST!"), `l1_done*` (bấm BLAST) |
| L2 | `m_rotate` ("Swipe to turn"), `m_rotate_done*` (người chơi xoay), `l2_place`, `l2_blast`, `l2_done*` |
| L2 nổ lại (U-310) | `again_pill` ("N TNT left. Blast again!"), `again_spots` ("Hit what's left!"), `again_blast` ("Tap BLAST!"), `again_done*` (BLAST lần 2); lần 2 chưa đủ, còn TNT: vòng 2 `again2_spots`, `again2_blast`, `again2_done*` (BLAST lần 3, U-310 (b)); vòng 2 không có chỗ chạm tới hoặc lần 3 chưa đủ thì `m_steps` |
| L3 | `dbl*` (vòng "Double-tap the TNT!": đánh dấu ngay khi hiện) |
| L10–14 | `m_steps` ("Blast again!"), `m_steps_done*` |
| Màn mở booster | `force_<key>` (tay chỉ nút booster), `force_<key>_done*` (bấm đúng) hoặc `force_<key>_skip*` (4.6 s không có nút) |

## 4. Đọc thế nào

- **Một lượt chơi** = `level_start` (`try_n` mới) → có thể có `level_continue` → kết thúc bằng `level_end` hoặc `level_quit`.
  Không có dòng kết thúc = app bị tắt giữa màn (xem `session_end` cuối cùng).
- Thua rồi mua cứu (`level_continue`) thì một lượt có 2 `level_end` trở lên, cùng `try_n`. **Kết quả của lượt là `level_end` cuối cùng.**
  `sec` luôn tính từ `level_start`, gồm cả lúc đứng ở thẻ thua.
- `try_n` đếm số lần chơi từng tệp màn trên máy này. Lưu riêng ở PlayerPrefs `cityblast.analytics.tries`, không nằm trong save,
  nên xoá save hay chơi lại từ Level 1 vẫn đếm tiếp. Lần đầu chơi một màn là `try_n` 1.
- `tnt_used` = số TNT đã nổ. `tnt_left` = TNT chưa dùng (trong kho + đã đặt mà chưa nổ). TNT cứu và +3 TNT nằm trong hai số này.
- `fail_reason`: `oops` (đổ vào nhà xanh quá mức), `out_of_tnt` (hết TNT cả trong kho lẫn trên nhà), `waves` (hết số đợt của màn).
- `booster_use.source`: `pick` = lượt dùng đã trả ở thẻ chọn trước màn Hard / Boss; `stock` = lấy từ kho. Ball tính 1 lần ở cú vung đầu
  (1 lượt dùng = 2 cú vung). Net tính lúc vòm dựng (BLAST hoặc vung). +3 TNT tính lúc vào màn.
- Phiên: về nền rồi quay lại trong 30 s là `session_resume` (cùng phiên, vd hộp mua của hệ thống). iOS tắt app khi đang ở nền mà không
  báo, nên dòng `session_end why quit` hiếm; dòng `pause` đã ghi lúc về nền.
- Editor: bấm Pause của Editor hay đổi cửa sổ có thể sinh `session_end` / `session_resume`; Editor chạy nền ~10 fps sinh `low_fps`.
  Lọc `platform` khác `editor` khi đọc số.

Bốn bảng của UA-PLAN:

| Bảng | Lấy từ (tệp trong máy) | Trên GameAnalytics (§5.4) |
|---|---|---|
| D1 / D3 / D7 theo ngày cài | `session_start` có `day_since_install` 1 / 3 / 7 | Retention (theo `user_id`, có sẵn) |
| Phễu L1 → L10 → L20 | `level_start` với `try_n` 1 theo `level` | Progression: số người có `Start:L001` / `L010` / `L020` |
| Thắng / bỏ từng màn | `level_end` cuối của mỗi lượt (`res`), `level_quit`, lượt không có dòng kết thúc | Progression `Complete` / `Fail` theo màn, `attempt_num` |
| Phễu gói mua | `offer_show` → `offer_open` → `iap_tap` → `iap_purchase` (`mock` false) | design `offer_show:*` → `offer_open:*` → `iap_tap:*` → business `iap:*` |

## 5. GameAnalytics (U-315)

### 5.1 Cách gửi

- Không SDK, không gói nào trong `Packages/`: `Assets/Scripts/GameAnalyticsSink.cs` gọi thẳng Collection API của GameAnalytics
  (REST API v2): `POST https://api.gameanalytics.com/v2/<game key>/init` rồi `/events`, JSON, gói sự kiện nén gzip, header
  `Authorization` = base64 của HMAC-SHA256 trên đúng các byte gửi đi (byte đã nén), khoá là secret key.
- Gắn vào khung đo như `AnalyticsLog.Forward` trong `App.Awake`, **ngay trước** `AnalyticsLog.Begin` (để `session_start` đầu tiên
  cũng tới). Nó nhận mọi sự kiện sau khi đã ghi `events.jsonl`, có sẵn `try_n`, `sec`. Tệp trong máy vẫn ghi song song để đối chiếu.
- Lớp đó không bao giờ gọi lại `Services.Analytics` và không bao giờ `Debug.LogError` (khung đo biến lỗi thành sự kiện: sẽ lặp).
  Bản debug chỉ in `Debug.LogWarning("[ga] ...")` khi bị từ chối hay dừng.

### 5.2 Khi nào bật

`GameAnalyticsSink.Decide` (bench u315 chạy đủ bảng):

| Bản | Không có tệp khoá | Có tệp khoá |
|---|---|---|
| Editor | tắt | tắt (bench dùng máy chủ giả `FakeGaServer`) |
| Bản store, `ReleaseOn` false (bây giờ) | tắt | tắt, không đọc cả tệp khoá |
| Bản Development | tắt | bật chỉ khi tệp khoá có `"dev": true` |
| Bản store, `ReleaseOn` true | tắt | bật |

`ReleaseOn` chỉ đổi thành true khi Lead báo Khai đã sửa câu trả lời riêng tư ở hai store (§5.5). Nút tắt trong Settings: chỉ làm
khi Khai duyệt (QUEUE U-315).

### 5.3 Tệp khoá

- `Assets/Resources/GaKeys.json`, **chỉ ở bản sao dùng để build** (`~/cb-tf`, `~/cb-apk`), chép từ `~/cb-keys/gameanalytics.json`.
  Trường: `ios_game_key`, `ios_secret_key`, `android_game_key`, `android_secret_key` (hoặc `game_key` / `secret_key`);
  thêm `"dev": true` cho bản Development; `"url"` (chỉ https) nếu muốn trỏ sang máy chủ khác. Khoá sai dạng (32 / 40 ký tự hex) = tắt.
- Repo public: `Assets/Resources/.gitignore` có dòng `GaKeys.*` (cả tệp `.meta`), không bao giờ commit. Khoá không in ra log, không
  ghi vào tệp nào; ra khỏi máy chỉ ở dạng game key trong URL và chữ ký HMAC.
- Kiểm: `bash unity/tools/ga-keys-check.sh` (chỉ in số đếm và tên tệp, không in khoá): tìm giá trị khoá trong tệp đang theo dõi,
  tệp chưa add, phần đã stage, các commit mọi nhánh từ ngày có tệp khoá, và xem `GaKeys.json` có bị git bỏ qua. Thoát 0 = sạch.

### 5.4 Sự kiện khung đo → GameAnalytics

`Lxxx` = số màn 3 chữ số (`L001`). Mọi sự kiện có trường chung của GameAnalytics: `v` 2, `user_id`, `client_ts`, `sdk_version`
`rest api v2`, `os_version` (`ios 17.5.1`), `manufacturer`, `device`, `platform`, `session_id`, `session_num`, `build`.

| Khung đo | GameAnalytics | Ghi chú |
|---|---|---|
| `session_start`, `session_resume` | `user` (mở phiên mới) | Về nền là đã đóng phiên (`session_end`), như SDK của GameAnalytics |
| `session_end` | `session_end`, `length` = `sec` | Gửi ngay |
| `level_start` | progression `Start:Lxxx` | |
| `level_end` thắng | progression `Complete:Lxxx`, `attempt_num`, `score` = `pct` × 100 | `attempt_num` = số Fail kể từ lần Complete trước + 1 (như SDK) |
| `level_end` thua | design `level_lose:<fail_reason>` (value = màn); progression `Fail:Lxxx` khi lượt thật sự hết | Thua rồi Play On (`level_continue`) thì không có Fail: lượt đó chỉ là một Complete |
| `level_continue` | design `level_continue:<via>` | |
| `level_quit` | progression `Fail:Lxxx` + design `level_quit:<how>` | |
| `coin_delta` | resource `Source` / `Sink:Coins:<source>:Lxxx` (`none` ngoài màn), `amount` = `delta` | Sink số âm |
| `iap_purchase` (`mock` false) | business `iap:<id>`, `amount` = cent USD, `currency` USD, `transaction_num` | |
| `iap_tap`, `iap_fail`, `iap_cancel`, `iap_pending` | design `<ev>:<id>`, value = `usd` | |
| `error` | error, `severity` `critical` (exception) / `error`, `message` = `kind: msg @ where (Lxxx)` | |
| `low_fps` | design `perf:low_fps:q<q>`, value = `fps` | |
| `tutorial_step` | design `tutorial:<step>` | |
| `booster_use` | design `booster:<key>:<source>`, value = màn | |
| `prelevel_pick` | design `prelevel_pick:<picks>` (`+` thành `_`) | |
| `booster_refund` | design `booster_refund:<key>:<why>`, value = màn | |
| `offer_view` / `offer_show` / `offer_open` / `offer_close` | design `<ev>:<id>` | |
| `ad_*` (`mock` false) | design `<ev>:<placement>` | |
| `gift_show`, `gift_claim`, `streak_chest` / `streak_win`, `streak_end` / `back_gift` | design `<ev>`, value = `step` / `n` / `coins` | |
| `life_lost` | design `lives:lost:<how>`, value = màn | U-319 |
| `lives_out` | design `lives:out`, value = màn | |
| `lives_card` | design `lives:card:<from>`, value = `lives` | |
| `lives_refill` / `life_ad` | design `lives:refill` / `lives:ad`, value = `lives` | |
| còn lại | design `<ev>`, value = màn | Ký tự ngoài `A-Z a-z 0-9 space - _ . ( ) ! ?` thành `_`, tối đa 64 |
| `mock` true, `bench_probe` | không gửi | |

### 5.5 Riêng tư (bản nháp cho Lead và Khai, trước khi `ReleaseOn` true)

Gửi đi: một mã ngẫu nhiên tạo trong máy (GUID, PlayerPrefs `cityblast.ga.uid`; không IDFA, không IDFV, không Android ID), đời máy và
bản hệ điều hành, phiên chơi, tiến độ màn, xu, lượt dùng booster, gói đã mua (mã gói, giá), lỗi và fps thấp. GameAnalytics tự suy ra
nước từ địa chỉ IP. Không tên, không email, không vị trí GPS, không dùng để quảng cáo theo dõi.

- App Store (App Privacy): Identifiers (Device ID; hoặc User ID, Lead chọn), Usage Data (Product Interaction), Purchases
  (Purchase History), Diagnostics (Crash Data, Performance Data), Location (Coarse Location, vì IP). Mục đích Analytics. Không
  liên kết với danh tính, không Tracking (nên không cần hộp ATT).
- Google Play (Data safety): Device or other IDs, App activity (App interactions, In-app purchase history?), App info and performance
  (Crash logs, Diagnostics), Approximate location (vì IP). Mục đích Analytics; mã hoá khi truyền (HTTPS); GameAnalytics là bên xử lý
  hộ nên thường khai "không chia sẻ".
- Trang chính sách riêng tư của game phải nhắc GameAnalytics. EU: xem lại chuyện hỏi đồng ý (UA-PLAN §5.3).

### 5.6 Gửi thế nào

- Hàng đợi trong RAM, chép ra `persistentDataPath/analytics/ga-queue.txt` (mỗi dòng `<seq> <unix ts> <json>`, chỉ nối thêm). Sự
  kiện quan trọng (Fail, Complete, mua, lỗi, `session_end`) xuống đĩa ngay, còn lại mỗi 5 giây. App bị tắt hay mất mạng: không mất.
- Số thứ tự cuối cùng đã rời hàng đợi lưu ngay ở PlayerPrefs `cityblast.ga.acked`, nên mở lại app không gửi lại dòng đã gửi. Tệp
  được viết lại cho gọn khi một nửa là dòng cũ, và khi app về nền.
- Gói tối đa 100 sự kiện / 256 K ký tự, mỗi 20 giây khi có hàng, gửi ngay khi `session_end`, khi về nền thử gửi một lần.
- Không trả lời / 5xx / 429: thử lại sau 20 s, gấp đôi tới 5 phút. 413: gói nhỏ đi một nửa. 400: máy chủ đã nhận các sự kiện đúng
  trong gói, bỏ cả gói (gửi lại sẽ thành hai lần). 401 / 403, hay init trả `"enabled": false`: thôi gửi tới lần mở app sau, hàng đợi
  giữ nguyên. Init trả 400 / 404: vẫn gửi, theo đồng hồ của máy.
- Tối đa 5000 sự kiện chờ (đầy thì bỏ 500 cũ nhất). Một yêu cầu mỗi lúc, chạy trên luồng chính, lúc rảnh không cấp phát bộ nhớ.

### 5.7 Chưa kiểm với máy chủ thật

Viết theo tài liệu REST API v2 nhớ được (lúc chuẩn bị không đọc được trang tài liệu). Cần một lần kiểm thật, một trong hai cách:

1. Lead build bản Development (iOS hoặc Android) có `GaKeys.json` với `"dev": true`, chơi 2 màn, mở GameAnalytics > Realtime:
   thấy người chơi, phiên, `Start:L001`, `Complete:L001`. Xcode / logcat có `[ga] ... 400` thì dán dòng đó (không có khoá) cho Claude.
2. Bench u315 đặt `SANDBOX = true` (chỉ khi Lead đồng ý: gửi 26 sự kiện giả tới máy chủ sandbox công khai của GameAnalytics bằng
   khoá demo trong tài liệu của họ): 200 là đúng; 400 thì dòng `text` nói trường nào sai.

Những điểm cần xác nhận: `amount` của Sink là số âm; trả 400 nghĩa là phần đúng đã được nhận; `os_version` dạng `ios 17.5.1`,
`android 14`; `device` đổi dấu phẩy thành dấu chấm (`iPhone15.2`); `attempt_num` chỉ đi với Complete; iOS không bắt buộc `ios_idfv`;
không gửi `engine_version`.

## 6. Kiểm

- `unity/tools/bench/u217.cs` (thân một lệnh MCP `execute_code`, Play mode, đang ở Home): 13 việc, in `/tmp/cbm/u217.txt`, dòng cuối `DONE`,
  trả save về như cũ. Sau đó chạy:
  `python3 -c "import json;[json.loads(l) for l in open('/tmp/cbm/u217-lines.jsonl')];print('json ok')"`.
- Việc `rotate` của bench đổi tên tệp Editor thành `events.1.jsonl`: dòng của lần kiểm nằm trong tệp `.1`.
- `unity/tools/bench/u315.cs` (cùng kiểu, Play mode, đang ở Home): 16 việc của GameAnalyticsSink trên máy chủ giả, không yêu cầu
  nào ra khỏi Editor; in `/tmp/cbm/u315.txt` (dòng cuối `DONE`) và gói sự kiện mẫu `/tmp/cbm/u315-map.json`. Xoá PlayerPrefs
  `cityblast.gabench.*` và `/tmp/cbm/ga-bench` khi xong, trả save và `AnalyticsLog.Forward` như cũ.
- `bash unity/tools/ga-keys-check.sh`: không có khoá GameAnalytics nào trong repo (§5.3).
- Nghiệm thu thật (Khai / máy thật, khi đã bật): 3 máy, đếm tay số `level_end` khớp số Complete + Fail trên GameAnalytics, một đơn
  mua thử, tắt mạng chơi 1 màn rồi bật lại (sự kiện tới sau, không mất, không trùng).
