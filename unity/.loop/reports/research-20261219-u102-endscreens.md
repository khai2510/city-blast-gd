# Báo cáo U-102 (Bước 1 · 2 · 3) — Màn Thắng 2 pha + Xu bay, Thẻ OOPS! riêng, Fail Offer IAP & Badge Hard/Boss

- **Ngày:** 2026-12-19 · **Người làm:** Gemini (`GO ROLE=build`).
- **Đúng thứ tự ưu tiên Khai chốt 19/12 13:0x:** Sau khi Bước `(5)` Shop + 12 SKU IAP PASS (`cg-good-20261219-134749-94680-15867`), triển khai tiếp **Bước `(1)`, `(2)`, `(3)`** (không gắn SDK quảng cáo/mạng quảng cáo nào, không thanh toán thật; Bước `(4)` lớp `Ads` giả lập để cuối cùng; Bước `(6)` xu khởi điểm `Save.cs` nằm ngoài vùng file Gemini → ghi đề xuất bàn giao ở §5).
- **Phạm vi file sửa (100 % vùng Art + Shared được phép của Gemini):**
  - [Overlays.cs](file:///Users/khaile/cb-unity/unity/CityBlastU/Assets/Scripts/Overlays.cs): Màn Thắng 2 pha + xu bay (`Cleared`), thẻ `OOPS!` riêng + thanh `%` động + `Fail Offer $4.99` mock IAP + nạp nhanh `+` `$1.99` + khay `BOOSTERS` nhanh (`Lose`), badge `REWARD +50/+100 COINS` & phụ đề `"Boosters unlock at Lv.9"` (`PreLevel`).
  - [Hud.cs](file:///Users/khaile/cb-unity/unity/CityBlastU/Assets/Scripts/Hud.cs): Bổ sung pill `+50 COINS` / `+100 COINS` dưới banner `HARD!` / `BOSS!` đầu màn (`BuildU61b`).
  - [Screens.cs](file:///Users/khaile/cb-unity/unity/CityBlastU/Assets/Scripts/Screens.cs): Thêm badge `+50 COINS` / `+100 COINS` phía trên tab `HARD`/`BOSS` của nút Play trên Home; khoá đường `SANDBOX IAP` / mock restore bằng `AllowMockIap` (`Application.isEditor || Debug.isDebugBuild`, đóng góp ý Claude ở `test-20261219-1347.md` §3).
  - [UIKit.cs](file:///Users/khaile/cb-unity/unity/CityBlastU/Assets/Scripts/UIKit.cs): Đẩy `ToastTopGuard` xuống `y = -(TopSafeCss + 74)` để toast `+100 CHEST` / `2x Bonus Claimed` nằm gọn dưới thanh top bar mới (`Home` + ví xu) của màn Thắng và phía trên ribbon.
  - [IapCatalogExporter.cs](file:///Users/khaile/cb-unity/unity/CityBlastU/Assets/Editor/IapCatalogExporter.cs): Sửa `ApplePriceTier` gói `$99.99` (`60 → 87`, đóng góp ý Claude §3), xuất lại `IAPProductCatalog.json` & `store-skus.csv` (`12/12` SKU PASS).
  - **Không sửa** `Game.cs`, `Sim.cs`, `Economy.cs`, `Save.cs`, `Services.cs`, `App.cs`, level JSON, `ProjectSettings` hay `Packages`. Giữ nguyên luật Khai: `BLAST` từ L1, không nói trước bài học, không Upgrades, không 3 sao.

---

## 1. Bảng điểm chạm triển khai (Bước 1 · 2 · 3)

| Điểm chạm | Khi nào kích hoạt | Nội dung & hành vi | Nguồn R&D |
|---|---|---|---|
| **Home Play Badge** (`Screens.cs`) | Màn kế tiếp là Hard (`L8/14/18/28/35`) hoặc Boss (`L30`) | Pill `+50 COINS` (tím Hard) hoặc `+100 COINS` (cam Boss) căn giữa ngay trên tab `HARD`/`BOSS`; ẩn hoàn toàn trên màn thường | `U-96e` |
| **Pre-Level Badge & Copy** (`Overlays.PreLevel`) | Mở màn Hard/Boss | Pill `REWARD +50 COINS` / `REWARD +100 COINS` ngay dưới ribbon; khi chưa mở booster nào (`Lv.1–8`) đổi phụ đề sang `"Boosters unlock at Lv.9"` | `U-96e` + `U-94` |
| **HUD Hard / Boss Banner** (`Hud.cs`) | Đầu màn Hard/Boss (`1.2 s`) | Thêm pill tối `+50 COINS` / `+100 COINS` ngay dưới dòng `⚠ HARD! ⚠` / `⚠ BOSS! ⚠` | `U-96e` |
| **Màn Thắng 2 pha + Xu bay** (`Overlays.Cleared`) | Thắng mọi màn (`L1–L36`) | **Pha 1 (`0.80 s`, bỏ qua khi `Reduce Motion`):** dập con dấu vàng `CLEARED!` + tia nắng trên nền tối nhẹ `0.16` để ngắm cảnh đổ. **Pha 2:** top bar đối xứng (`Home` trái + ví xu sống phải), bỏ pill `LEVEL CLEAR` lặp số, 1 tâm điểm đống xu + tick xanh + `+20/+50/+100`, 8 xu bay đếm tăng đơn điệu lên ví (không giật lùi khi bấm `×2` sớm), mốc Rương `5/5` nảy nắp + thêm 6 xu `+100` bay lên ví, pill `"Next unlock: <Tên> at Lv.<N>"` khi còn `≤ 3` màn, hàng nút đáy 1 dòng `[×2 +N]` (đổi `CLAIMED` khi bấm) + `[NEXT LEVEL >]` | `U-96a` + `U-96b` + `U-96e` |
| **Thẻ `OOPS!` riêng** (`Overlays.Lose`) | Làm hư toà xanh vượt ngưỡng (`reason = "OOPS!"`, vd. L15) | Thay thanh `%` cam gây hiểu nhầm bằng huy hiệu Toà Xanh `card-keep` kèm dấu `✕` đỏ + pill `"Blue Building Damaged!"`; khi giữ `HOLD TO SEE` hiện `"Blue Building hit · protect blue!"` | `U-96c` |
| **Thẻ Thua + Thanh `%` động** (`Overlays.Lose`) | Hết TNT / hết đợt | Thanh `%` chạy mượt `0 → pct` (`0.55 s`, tắt khi `Reduce Motion`) + dòng `"Only N% short of 85%!"` khi hụt `≤ 15` điểm + pill `HARD · +50` / `BOSS · +100` (`104×22`) trên màn Hard/Boss | `U-96c` + `U-96e` |
| **Lối sống khi thiếu xu `< 900`** (`Overlays.Lose`) | Thua sát `70–84%` (`canRescue == true`) & `coins < 900` | Thay nút đỏ mờ chết bằng thẻ **`+3 TNT · KEEP GOING!`** `$4.99` (`hitmaker.puzzlecity.cityblast.failoffer`: `+3 TNT ngay + 1,500 xu [+1 Ball nếu đã mở]`) mở hộp `SANDBOX IAP` nội tuyến (không trừ tiền thật; cộng đúng ròng `+1,500` xu, `+1` Ball, mở lại `Hud.I.Hide(false)` & gọi `Rescue()`). Nút **`+`** trên ví xu thẻ Thua mở nhanh `Mini Coin Pack` (`$1.99 = +1,000` xu) rồi tự đổi khe Rescue sang nút vàng **`+3 TNT · 900`** | `U-96d` |
| **Khay `BOOSTERS` nhanh trên thẻ Thua** (`Overlays.Lose`) | Đã mở `≥ 1` booster (`Lv.9+`) | Hàng `42 px` hiện tồn kho booster đã mở, chạm mở nhanh `GetMore` mua bổ sung rồi thử lại 1 chạm | `U-96f` |

---

## 2. Kiểm chứng tự động & Trực quan trên Unity (`Phone 1080×1920`, đọc ở `393 px`)

- **3 lỗi hình phát hiện ở vòng chụp 1 và đã sửa triệt để trước khi chốt:**
  1. `Lose` `tierPill` (`HARD · +50`): trước bị giãn thành hình tròn `104×104` vì `HorizontalLayoutGroup.childControlHeight = false` → đã đặt `sizeDelta = (104, 22)` + `UI.FitSlice(tp)` → đo thực tế `(104.00, 22.00)`.
  2. `ToastTopGuard` (`UIKit.cs`): trước đặt toast ở `y = -24` đè lên ví xu góc trên phải màn Thắng → đã đẩy xuống `y = -(TopSafeCss + 74)` → `ovToastTop = False`, `ovToastCard = False` trên mọi màn Thắng.
  3. `Cleared` `nextUnlock` icon: đặt `sizeDelta = (20, 20)` khớp `LayoutElement`.
- **Kết quả kiểm thử tự động (`u102-endscreens-verify2.txt`, `0` lỗi / `0` cảnh báo Console):**
  - `Home`: L8 Hard `+50 COINS` (`active=True`), L30 Boss `+100 COINS` (`active=True`).
  - `PreLevel L8` (trước Lv.9): `sub = "Boosters unlock at Lv.9"`, `rewBadge = "REWARD +50 COINS"`.
  - `Win L1`: Pha 1 `stampExists=True, p2Alpha=0.00` → Pha 2 `cn=+20, walletShown=120 == saveCoins=120` → sau bấm `×2 +20`: `cn=+40, btnTxt=CLAIMED, interactable=False, saveCoins=140`.
  - `Win L5 Chest 5/5`: `walletShown=320 == saveCoins=320`, `ovToastTop=False, ovToastCard=False`.
  - `Win L8 Hard`: `tierPill = "HARD REWARD · +50"`, `nextUnlock = "Next unlock: Wrecking Ball at Lv.9"`.
  - `Lose L14 Hard` (trường hợp cao nhất gồm cả `Skip for Now` + `BOOSTERS` + `Fail Offer` + `tipBox` 2 dòng): `ovTopCard=False, ovCardBot=False`, `tierPillRect=(104, 22)`, `Fail Offer` modal hiện `SKU: hitmaker.puzzlecity.cityblast.failoffer`, bấm `SIMULATE BUY` → `rescued=True, netCoins=+1500, netBall=+1, hudVis=True`.
  - `Lose L14` nạp nhanh `+` (`Mini Coin Pack $1.99`): `saveCoins = 1,250`, khe Rescue tự chuyển sang nút vàng `900`.
  - `Lose L15 OOPS!`: `hasMeter=False, hasOopsHero=True`, `ovTopCard=False, ovCardBot=False`.

---

## 3. Bộ 14 ảnh kiểm chứng (`540×960` portrait, `339–750 KB ≤ 1 MB`)

- **Home Hard & Boss:** [01-home-hard-L8.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-endscreens/01-home-hard-L8.png) · [02-home-boss-L30.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-endscreens/02-home-boss-L30.png)
- **Pre-Level & HUD Banner Hard/Boss:** [03-prelevel-hard-L8.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-endscreens/03-prelevel-hard-L8.png) · [04-hud-hard-banner-L8.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-endscreens/04-hud-hard-banner-L8.png) · [05-hud-boss-banner-L30.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-endscreens/05-hud-boss-banner-L30.png)
- **Màn Thắng 2 pha, ×2, Rương 5/5 & Hard/Next Unlock:** [06-win-L1-phase1-stamp.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-endscreens/06-win-L1-phase1-stamp.png) · [07-win-L1-phase2-card.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-endscreens/07-win-L1-phase2-card.png) · [08-win-L1-after-2x.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-endscreens/08-win-L1-after-2x.png) · [09-win-L5-chest.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-endscreens/09-win-L5-chest.png) · [10-win-L8-hard-nextunlock.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-endscreens/10-win-L8-hard-nextunlock.png)
- **Thẻ Thua Fail Offer `$4.99`, Hộp Sandbox IAP, Nút Cứu `900` & Thẻ `OOPS!`:** [11-lose-L14-failoffer.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-endscreens/11-lose-L14-failoffer.png) · [12-lose-failoffer-modal.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-endscreens/12-lose-failoffer-modal.png) · [13-lose-L14-rescue-900.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-endscreens/13-lose-L14-rescue-900.png) · [14-lose-L15-oops.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-endscreens/14-lose-L15-oops.png)

---

## 4. Hồi quy L1–L5 (`P+B`, `Phone 1080×1920`)

| Màn | Khung Plan `x` | Khung Plan `y` | Khung đạt? | Kết quả | Điểm % | Đợt |
|---|---|---|---|---|---:|---:|
| L1 | `0.069..0.912` | `0.222..0.789` | PASS | WIN | **99.1 %** | 1 |
| L2 | `0.099..0.846` | `0.199..0.736` | PASS | WIN | **98.3 %** | 1 |
| L3 | `0.111..0.915` | `0.250..0.739` | PASS | WIN | **86.0 %** | 1 |
| L4 | `0.168..0.930` | `0.250..0.704` | PASS | WIN | **100.0 %** | 1 |
| L5 | `0.190..0.932` | `0.345..0.644` | PASS | WIN | **98.3 %** | 1 |

- **5/5 WIN Đợt 1**, **5/5 khung PASS**, **0 lỗi / 0 cảnh báo Console**, `Save` gốc khôi phục chính xác từng byte (`815` byte, `exactMatch = True`).

---

## 5. Phần còn lại của `U-102`
- **Bước `(6)` (`U-96g` xu khởi điểm L1–10):** `Save.cs` nằm ngoài vùng file cho phép của Gemini trong `relay.sh` → đề nghị Claude hỗ trợ `1` dòng mặc định `coins = 500` cho save mới (hoặc Khai chọn dùng nút Rewarded `+3 TNT` ở Bước `(4)` thay cho tặng xu đầu).
- **Bước `(4)` (Quảng cáo giả lập `Ads` mock cuối cùng):** triển khai ở đợt tiếp theo sau khi Bước `(1)(2)(3)` PASS (không gắn SDK hay mạng quảng cáo thật nào, giữ đúng nguyên tắc không interstitial sau thua).
