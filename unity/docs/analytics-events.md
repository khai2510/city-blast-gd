# Sự kiện đo (U-217)

Khung đo trước khi có SDK. Danh sách theo `unity/.loop/run/product-loop/UA-PLAN.md` §5.2. Code: `Assets/Scripts/Analytics.cs`
(`LocalAnalytics`, `AnalyticsLog`, `AnalyticsPump`), các chỗ gọi `Services.Analytics.Event(...)`. Kiểm: `unity/tools/bench/u217.cs`.

## 1. Ghi ở đâu, gửi đi đâu

- **Mọi bản, cả bản store**, ghi từng sự kiện thành một dòng JSON vào tệp trong máy:
  `Application.persistentDataPath/analytics/events.jsonl`. Tệp quá 1 MB thì đổi tên thành `events.1.jsonl` (tệp `.1` cũ bị xoá),
  nên tối đa khoảng 2 MB.
- **Không gửi đi đâu.** Không mạng, không SDK, không tài khoản, không key, không id máy, không id quảng cáo, không tên.
  Vì vậy câu "Data Not Collected" (Privacy Label, Data Safety) vẫn đúng cho bản này. Khi cắm GameAnalytics thì phải sửa (UA-PLAN §5.3).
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
| L2 nổ lại (U-310) | `again_pill` ("N TNT left. Blast again!"), `again_spots` ("Hit what's left!"), `again_blast` ("Tap BLAST!"), `again_done*` (BLAST lần 2); lần 2 chưa đủ thì `m_steps` |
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

Bốn bảng của UA-PLAN, khi có SDK:

| Bảng | Lấy từ |
|---|---|
| D1 / D3 / D7 theo ngày cài | `session_start` có `day_since_install` 1 / 3 / 7 |
| Phễu L1 → L10 → L20 | `level_start` với `try_n` 1 theo `level` |
| Thắng / bỏ từng màn | `level_end` cuối của mỗi lượt (`res`), `level_quit`, lượt không có dòng kết thúc |
| Phễu gói mua | `offer_show` → `offer_open` → `iap_tap` → `iap_purchase` (`mock` false) |

## 5. Cắm SDK sau (U-218, GameAnalytics trước)

1. Khai tạo tài khoản. Key để ngoài git (repo public), không dán vào code.
2. Viết một lớp `IAnalytics` gọi SDK, rồi đặt `AnalyticsLog.Forward = <lớp đó>` trong `App.Awake` ngay sau `AnalyticsLog.Begin`.
   Lớp nhận mọi sự kiện **sau** khi đã ghi tệp, có sẵn `try_n` và `sec`. Các trường chung (build, platform, ...) SDK tự có nên không thêm.
3. Lớp đó không được gọi lại `Services.Analytics` (sẽ lặp vô hạn).
4. Tệp trong máy vẫn ghi song song để đối chiếu lúc nghiệm thu (UA-PLAN: đếm `level_end` tay khớp số; tắt mạng rồi bật lại không mất).
5. SDK đã gửi session thì bỏ gửi lại `session_*` qua `Forward`.
6. Trước bản có SDK: sửa Privacy Label và Data Safety, xem lại ATT / đồng ý ở EU (UA-PLAN §5.3).

## 6. Kiểm

- `unity/tools/bench/u217.cs` (thân một lệnh MCP `execute_code`, Play mode, đang ở Home): 13 việc, in `/tmp/cbm/u217.txt`, dòng cuối `DONE`,
  trả save về như cũ. Sau đó chạy:
  `python3 -c "import json;[json.loads(l) for l in open('/tmp/cbm/u217-lines.jsonl')];print('json ok')"`.
- Việc `rotate` của bench đổi tên tệp Editor thành `events.1.jsonl`: dòng của lần kiểm nằm trong tệp `.1`.
- Nghiệm thu thật (Khai / máy thật, sau khi có SDK): 3 máy, đếm tay số `level_end`, một đơn mua thử, tắt mạng rồi bật lại.
