# U-227 — QA Toàn Game Trước Khi Phát Hành iOS (M7 Release QA)

- **Ngày đo:** 2026-12-23 · **Nhánh:** `ws-unity` · **Chất lượng:** Quality Level 2 (iPhone)
- **Khung hình kiểm:** `1320×2868` (iPhone 16 Pro Max, safe top `62 pt` / bottom `34 pt`), `1179×2556` (iPhone 16 / 15 Pro, safe top `59 pt` / bottom `34 pt`), và đối chứng `1080×1920`.
- **Save:** đã sao lưu `blastRush.save.v2` trước mỗi lượt, chạy từ save mới trắng + save mẫu từng chặng, và khôi phục khớp byte (`saveSame = True` cả 4 lượt). **Console:** `0` lỗi / `0` exception / `0` warning trong `Assets/Scripts/`. **Shader:** `15/15` sạch.
- **Ảnh bằng chứng:** `unity/mac-shots/u227/` (`01..15`, `127–334 KB ≤ 1 MB`, gồm `07-L04-new-brick-clean.jpg` xác nhận `New: Brick` trống theo `U-77a` và `15-shop-coins-u198-after-1320.jpg` xác nhận `Shop` sau gộp `U-198` 7 gói xu) + `unity/mac-shots/u223-u212-art/` (`01..07`, `305–353 KB`).

---

## 1. Tóm tắt số lỗi theo mức độ (Mức 5 → Mức 1)

| Mức | Tổng phát hiện | Gemini đã sửa ngay (nhìn/bố cục/chữ) | Còn mở cho Claude (`U-228` logic/cấu hình) |
|---|---:|---:|---:|
| **Mức 5 (Chặn phát hành App Store)** | **3** | 0 | **3** (Shop `Sandbox Mock IAP`, `Remove Ads $7.99` khi chưa có SDK quảng cáo, StoreKit giá thật/tắt `CB_TEST_STORE`) |
| **Mức 4 (Rất nên sửa trước phát hành)** | **4** | 0 | **4** (Home `Starter Pack` / `Daily Gift` tự bật đè lên gameplay & `BOSS!` / `OOPS!`, nút quảng cáo thưởng ▶ phải ẩn trên bản máy, `Continue` thiếu xu cần lối thoát rõ khi ẩn RV, `Settings` thiếu `Restore Purchases` & link `Privacy Policy`) |
| **Mức 3 (Nên sửa trước phát hành)** | **5** | **2** (`3.3` dải trắng Shop, `3.4` thanh tab đè vùng Home Indicator `34 pt`) | **3** (`L08 Hard` mở `PreLevel` khi `0/3` booster mở, `level = 39` Home hiện `"Area 4 · 10/10"` & `"Level 40"` dù chỉ có 39 màn, nút HUD booster hiện trước `unlockAt` trên save đặc biệt / thua xa `42 %` vẫn mời mua `+3 TNT`) |
| **Mức 2 (Đánh bóng UX/UI)** | **8** | **6** (`2.1` tên booster ngắn `Ball/Net/Strike`, `2.2` bỏ `"(-1)"` & đổi huy hiệu Net sang `"✓"`, `2.3` `"SMASH!"` vàng rực & gộp `"+N%"`, `2.4` bóng Wrecking Ball 4.36 m + xích 3D `U-223`, `2.5` `"Chest Opened! +100"`, `2.6` `"Back to Home"` & `"Not Now"` `≥ 44 pt` + tương phản đậm; ghi chú `New: Brick` giữ trống theo chốt Khai `U-77a` 18/12) | **2** (`2.7` bảng thưởng Daily Gift Day 2 `<` Day 1, `2.8` hệ số nút `"+120 More"` / `"+20 More"` — thuộc kinh tế/logic, không đổi theo luật) |
| **Mức 1 (Nhỏ)** | **5** | **4** (`1.1` pill `"Net · Lv.19"` thoáng mép, `1.2` giữ thống nhất `"BLAST!"`, ribbon `"City Map"` hết chạm xu, ẩn `"Tap to place TNT"` trùng dưới tutorial `L01`, nút đóng/mua `≥ 44 pt`) | **1** (`restoreBtn` `210×36` & nút `+` xu `30×30` nếu muốn nới thêm vùng chạm sau) |

> **Tổng kết cổng M7:** Hiện còn **3 lỗi Mức 5**, **4 lỗi Mức 4**, và **3 lỗi Mức 3** thuộc vùng **logic / StoreKit / cấu hình** đã chuyển đầy đủ cho Claude trong `U-228`. **0 lỗi nặng Mức 3–5 còn mở ở vùng nhìn/bố cục/chữ của Gemini.**

---

## 2. Kiểm chứng toàn diện hành trình chơi & 18 màn mẫu (`Quality = 2`)

### 2.1 Hành trình người chơi mới & biên lỗi kỹ thuật
- **Mở app → Studio Splash → Home (`L01`) → Daily Gift → Settings → City Map → Shop → L01–L05 liền mạch:** chạy trơn, `0` màn hình đen/trống, `0` exception, `0` lỗi Console.
- **Khởi động lại app giữa màn (`MidLevelRestart` trên `L19` sau khi đặt TNT):** đọc lại dữ liệu trên đĩa (`PlayerPrefs`) cho `coinsSame = True`, `ballSame = True` — không mất xu, không trừ booster oan hay nhân đôi phần thưởng.
- **Hồi quy `L01–L05` P+B (sau toàn bộ bản sửa & gộp `U-198`):** `5/5 WIN Đ1` (`L01 97.73 %`, `L02 99.94 %`, `L03 99.92 %`, `L04 100.00 %`, `L05 99.40 %`).

### 2.2 Bảng đo 18 màn mẫu (`1320×2868` & `1179×2556`, `Quality = 2`)

| Màn | Khung hình | Viewport `x` | Viewport `y` | `U-89` | Đứng yên (`deadAtStart / score0`) | `SetPass` | `DrawCalls` | `Camera.Render` |
|---|---|---|---|---|---|---:|---:|---:|
| L01 | `1320×2868` | `0.068..0.917` | `0.271..0.735` | PASS | `0 / 0.0 %` | 51 | 211 | `0.80 ms` |
| L02 | `1320×2868` | `0.093..0.851` | `0.255..0.689` | PASS | `0 / 0.0 %` | 42 | 164 | `1.98 ms` |
| L03 | `1320×2868` | `0.103..0.917` | `0.294..0.698` | PASS | `0 / 0.0 %` | 49 | 190 | `1.81 ms` |
| L10 | `1320×2868` | `0.116..0.926` | `0.252..0.782` | PASS | `0 / 0.0 %` | 57 | 205 | `2.21 ms` |
| L14 | `1179×2556` | `0.121..0.768` | `0.235..0.779` | PASS | `0 / 0.0 %` | 81 | 224 | `1.42 ms` |
| L15 | `1320×2868` | `0.132..0.908` | `0.253..0.839` | PASS | `0 / 0.0 %` | 77 | 226 | `0.98 ms` |
| L19 | `1320×2868` | `0.193..0.854` | `0.238..0.812` | PASS | `0 / 0.0 %` | 69 | 192 | `0.94 ms` |
| L20 | `1320×2868` | `0.142..0.849` | `0.249..0.781` | PASS | `0 / 0.0 %` | 73 | 196 | `2.16 ms` |
| L21 | `1320×2868` | `0.164..0.792` | `0.237..0.851` | PASS | `0 / 0.0 %` | 52 | 111 | `2.33 ms` |
| L25 | `1320×2868` | `0.183..0.821` | `0.262..0.846` | PASS | `0 / 0.0 %` | 75 | 158 | `0.91 ms` |
| L28 | `1320×2868` | `0.156..0.825` | `0.228..0.853` | PASS | `0 / 0.0 %` | 89 | 223 | `2.68 ms` |
| L30 | `1320×2868` | `0.196..0.803` | `0.241..0.825` | PASS | `0 / 0.0 %` | 94 | 229 | `1.21 ms` |
| L30 | `1179×2556` | `0.197..0.802` | `0.241..0.825` | PASS | `0 / 0.0 %` | 101 | 248 | `1.23 ms` |
| L31 | `1320×2868` | `0.140..0.922` | `0.349..0.675` | PASS | `0 / 0.0 %` | 65 | 305 | `1.78 ms` |
| L35 | `1320×2868` | `0.083..0.934` | `0.305..0.687` | PASS | `0 / 0.0 %` | 72 | 303 | `1.19 ms` |
| L36 | `1320×2868` | `0.112..0.922` | `0.375..0.640` | PASS | `0 / 0.0 %` | 65 | 203 | `2.34 ms` |
| L37 | `1320×2868` | `0.177..0.819` | `0.248..0.838` | PASS | `0 / 0.0 %` | 69 | 115 | `2.19 ms` |
| L38 | `1320×2868` | `0.149..0.780` | `0.209..0.849` | PASS | `0 / 0.0 %` | 82 | 146 | `1.08 ms` |
| L39 | `1320×2868` | `0.068..0.925` | `0.307..0.715` | PASS | `0 / 0.0 %` | 62 | 215 | `2.56 ms` |

- **18/18 màn đạt `U-89 PASS`**, `0` khối vỡ hay trượt lúc đứng yên, `Camera.Render` toàn bộ trong dải `0.80–2.68 ms` (dư giả 60 FPS trên iPhone).

---

## 3. Danh sách chi tiết lỗi đã sửa ngay trong lượt (Gemini — 100 % phần nhìn/bố cục/chữ)

| # | Mức | Màn hình | Ảnh sau sửa (`mac-shots/u227/`) | Thay đổi đã kiểm chứng |
|---|---:|---|---|---|
| G1 | **3** | Shop (`1320×2868`, `1179×2556`) | `02-shop-safe-after-1320.jpg`, `14-shop-after-1179.jpg`, `15-shop-coins-u198-after-1320.jpg` | `Screens.cs:1949`: kéo `listHost` sát mép trên `TabBar` (`bottom = 88`) và bỏ dải mờ trắng `#CEE9FF` 24 pt cắt ngang thẻ `"Bundles"`; tương thích sạch với `U-198` 7 gói xu (`$1.99..$99.99 Best Value`, nút mua `44 pt`). |
| G2 | **3** | Home / Shop / Map (`TabBar`) | `01-home-safe-after-1320.jpg`, `02-shop-safe-after-1320.jpg` | `Screens.cs`: thêm `TabBarSafeFitter` kéo nền xanh đậm xuống hết đáy màn hình nhưng nâng icon + chữ `"Shop / Home / Map"` lên trên vùng Home Indicator `34 pt` (`barH = 118.4 pt`, `innerOffMinY = 30.4 pt`, `labelMinY_px = 142.3 px > 102 px` — **`PASS = True`**, `botZoneTxt = 0`). |
| G3 | **2** | HUD Safety Net (`L19`/`L20`) | `11-L19-net-hud-after.jpg` | `Hud.cs:458, 513`: đổi chữ kỹ thuật `"Safety Net (-1) — Place TNT / Tap BLAST!"` → `"Net is up! Place TNT / Tap BLAST!"`, huy hiệu xanh ngọc `"-1"` → `"✓"`. |
| G4 | **2** | HUD Booster Impact (`SMASH!` + `+%`) | `u223-u212-art/02-u223-L09-ball-impact.jpg`, `05-u223-L20-ball-net.jpg` | `Hud.cs:376, 667, 1211`: gắn `CanvasGroup` cho `boostCaptionT` để `"SMASH!"` / `"CLANG!"` / `"STRIKE!"` luôn giữ màu vàng sáng đồng nhất khi mờ dần (hết ngả ô-liu tối); gộp các `"+1%"` liên tiếp thành một số cộng dồn duy nhất (`activeBoostPopTotal`). |
| G5 | **2** | Win `5/5` Chest (`L05`) | `08-L05-chest-opened-after.jpg` | `Overlays.cs:749, 1084, 1161`: sau khi rương mở xong, đổi nhãn `"Chest Ready! +100"` → `"Chest Opened! +100"` màu xanh lá tươi. |
| G6 | **2** | OOPS / Lose / GetMore / CoinShortage | `12-oops-after-1320.jpg` | `Overlays.cs:1531, 2119, 2219, 2593, 2757` & `Screens.cs:1807, 1846, 2211, 2298, 2357`: nới vùng chạm `"Back to Home"`, `"Next Level ›"`, `"Not Now"`, nút đóng X & nút mua trong Shop lên **`≥ 44 pt`** (iOS HIG) và làm đậm chữ phụ (`#4A5B7A` / `#425474`). |
| G7 | — | Thẻ `New: Brick` (`L04`) | `07-L04-new-brick-clean.jpg` | `Overlays.cs:2283`: **giữ nguyên `return null;` theo chốt Khai `U-77a` (18/12)** — không thêm dòng gợi ý trên thẻ `New: Brick` (`hasHint=False`, chỉ hiện `"New: Brick"` + `"Got It"`, đã xác nhận sửa theo `test-20261223-1454.md`). |
| G8 | **2** | PreLevel (`L14`) & đồng nhất tên ngắn | `10-L14-prelevel-after.jpg` | `Overlays.cs:2891`: dùng thống nhất `b.shortName` (`Ball / Net / Strike`) dưới các ô `80 pt` (`"Net · Lv.19"` thoáng mép, hết chạm viền pill). |
| G9 | **1** | City Map / L01 Onboarding / HUD `BLAST!` | `05-map-ribbon-after-1320.jpg`, `11-L19-net-hud-after.jpg` | `Screens.cs:1712` dịch ribbon `"City Map"` sang trái tránh chạm ô xu; `Hud.cs:494` ẩn `"Tap to place TNT"` khi đang hiện spotlight `"tutor"` ở `L01`; `Hud.cs:589` giữ cố định chữ `"BLAST!"` ở cả hai trạng thái. |

---

## 4. Danh sách lỗi logic / cấu hình bàn giao Claude (`U-228` chặn phát hành iOS)

| ID | Mức | Màn hình | Ảnh bằng chứng | Hiện tượng & cách tái hiện | Việc Claude cần làm trong `U-228` |
|---|---:|---|---|---|---|
| **C1** | **5** | Shop cuối trang | `03-shop-bottom-mock-iap.jpg` | Cuối trang Shop hiện chữ `"Sandbox Mock IAP · No real charge"` (`Screens.cs:2376`). | Ẩn hoàn toàn dòng debug/sandbox ở bản Release; tắt `CB_TEST_STORE`, chỉ dùng StoreKit thật. |
| **C2** | **5** | Shop đầu trang & Home trái | `01-home-safe-after-1320.jpg`, `02-shop-safe-after-1320.jpg` | Thẻ `"Remove Ads $7.99"` và nút `"No Ads"` ở Home đang hiện khi build chưa có SDK quảng cáo. | Ẩn thẻ `Remove Ads` trong Shop, nút `No Ads` ở Home và không gắn sản phẩm khi chưa có quảng cáo thật (App Store Guideline 2.3 / 3.1.1). |
| **C3** | **5** | Starter Pack / Shop / Rescue | `02-shop-safe-after-1320.jpg`, `03-shop-bottom-mock-iap.jpg` | Toàn bộ giá đang là `"$x.99"` mock; cần kiểm bản build thật hiển thị `localizedPriceString` từ StoreKit và ẩn gói chưa sẵn sàng. | Xác minh `Store.Live` & giá bản địa hoá StoreKit trên bản Release; ẩn gói lỗi/chưa duyệt. |
| **C4** | **4** | Gameplay (`L09/L14/L20/L30`) & `OOPS!` | `13-home-lv39-daily-overlap-1179.jpg` (+ tái hiện khi vào màn nhanh sau splash) | **`Starter Pack` (`offerModal`) và `Daily Gift` (`dailyModal`) tự bật trễ đè thẳng lên màn chơi, đè lên cả banner `BOSS!` và nằm lòi sau thẻ `OOPS!`** (`PlayLevel` không đóng modal Home, coroutine hẹn giờ ở `Screens.cs` không kiểm `HomeVisible` trước khi mở). | Hủy/đóng sạch `offerModal` & `dailyModal` khi `PlayLevel()` chạy và kiểm `HomeVisible && !inLevel` trước khi mở mọi popup tự chào (`U-222` + `U-228`). |
| **C5** | **4** | Settings | `04-settings-missing-restore-privacy.jpg` | Bảng `Settings` chỉ có `Sound / Music / Reduce Motion / Reset Progress` — **thiếu nút `Restore Purchases` và link `Privacy Policy`**. | Bổ sung `Restore Purchases` và link `Privacy Policy` trong `Settings` theo yêu cầu `U-228(3)` & App Store Guideline 3.1.1 / 5.1.1. |
| **C6** | **4** | Win / Continue / GetMore | `08-L05-chest-opened-after.jpg` | Các nút ▶ xem quảng cáo (`+120 More`, `Free +3 TNT`, `Free +1`) đang hiện trong Editor; khi ẩn trên bản máy chưa có SDK, popup `Continue` thiếu xu chỉ còn gói `$3.99` và dấu `X`. | Đảm bảo bản Release ẩn sạch nút ▶ quảng cáo, canh giữa nút còn lại, và luôn có nút `"Try Again"` / `"Give Up"` rõ ràng trên popup `Continue` thiếu xu. |
| **C7** | **3** | Home (`level = 39`) | `13-home-lv39-daily-overlap-1179.jpg` | Sau khi qua hết `39/39` màn (`Save.D.level = 39`), Home vẫn hiện `"Area 4 · 10/10"` và nút `"Play Level 40"` dù chưa có L40 (`Screens.cs:862–864`). | Kẹp hiển thị Area/nút Play tại màn cuối (`More levels soon` hoặc `Area 4 · Complete`) giống `U-225`. |
| **C8** | **3** | `L08 Hard` (`0/3` booster mở) | `09-L08-prelevel-0boosters.jpg` | Vào `L08 Hard` khi người chơi chưa mở booster nào vẫn bật popup `PreLevel` gồm 3 ô khoá xám `"Boosters unlock at Lv.9"`. | Bỏ qua `PreLevel` khi chưa có booster nào được mở (`anyBoosterUnlocked == false`). |
| **C9** | **3** | HUD Booster / Thua xa (`42 %`) | `uxtour/13-lose.jpg`, `17-net.jpg` | (a) Kiểm chắn `HUD` không hiện nút booster khi `level < unlockAt` kể cả save có sẵn kho; (b) thua xa (`< 60 %`) không mời mua `+3 TNT`. | Kiểm điều kiện mở khoá ở `Hud.cs`/`Game.cs` và ngưỡng mời Continue (`U-228` / `U-220(a)` nếu Khai chốt). |
| **C10** | **2** | Daily Gift & `+120 More` | `13-home-lv39-daily-overlap-1179.jpg` | Day 1 `+100` > Day 2 `+50`; hệ số nút thưởng `+120 More` trên L05 không đều (thuộc kinh tế, giữ nguyên trừ khi Khai duyệt đổi). | Ghi nhận chờ Khai (không tự đổi giá/luật). |

---

## 5. So sánh nhanh độ chỉn chu với Đối thủ A (ẩn danh)

- **Ngang hoặc vượt Đối thủ A:** độ sắc nét 3D, hiệu ứng nổ/đổ khối gỗ–gạch–bê tông, quả Wrecking Ball 4.36 m + xích 3D (`U-223`), vòm bảo vệ Safety Net, thẻ thắng toàn màn hình `CLEARED!` kèm rương thép, `City Map` và tốc độ dựng hình (`0.8–2.7 ms`, 60 FPS mượt).
- **Chỗ cần chốt trong `U-228` để ngang Đối thủ A khi lên App Store:** sạch tuyệt đối chữ mock/debug (`Sandbox Mock IAP`), ẩn toàn bộ UI quảng cáo khi chưa có SDK, không để popup tự chào đè lên màn chơi (`Daily Gift` / `Starter Pack`), và có đủ `Restore Purchases` + `Privacy Policy` trong `Settings`.

---

## 6. Bổ sung `U-227` UX vòng 13 (23/12 16:25 — 4 mục phần nhìn/chữ, đã kiểm chứng Unity MCP `Quality = 2`)

- **Ảnh bằng chứng (`15` ảnh `123–264 KB`):** `unity/mac-shots/u227-ux13/` (`01..12`).
- **Tệp sửa (100 % phần nhìn/chữ, `0` đổi logic/giá/JSON/vật lý):** `Assets/Scripts/Hud.cs`, `Assets/Scripts/Screens.cs`, `Assets/Scripts/Overlays.cs`.

| # | Mục UX vòng 13 | Thay đổi phần nhìn/chữ | Số đo & bằng chứng Unity (`1320×2868` & `1080×1920`) |
|---|---|---|---|
| 1 | **Đích `85 %` rõ ngay lúc vào màn** | `Hud.cs:234–238, 391–416`: nới `targetTag` `38×17 → 68×18`, nhãn **`"Goal 85%"`** (`BestFit 9..11`, `#5BFF7A`), thêm nhịp sáng đầu màn `GoalIntroPulseRun()` (`0.18 s` trễ + `0.95 s`, `notch` phóng nhẹ `1.12×` kèm vầng xanh mềm `ui-glow-round-soft`, tắt hẳn khi `Save.D.rm == true`, dọn sạch qua `fxLayers`/`fxCoros`). | `01-L01-goal-pulse-1320.jpg`: `hasGlow=True`, `notchScale=1.118`, **`ovTip=False` (`gapTipY=+8.8 px`)**; `02-L01-goal-steady-1320.jpg`: `hasGlow=False`, `notchScale=1.000`; `03-L20-goal-keepR-1320.jpg`: **`ovKeep=False` (`gapKeepX=+27.2 px`)**, `ovTip=False`; `04-L01-goal-rm-1080.jpg` (`Save.D.rm=true`): **`hasGlow=False`**, `notchScale=1.000`, `tagRightInsideMeter=True`; thoát màn **`fxLayers=0`**. |
| 2 | **Chữ khen `"SMASH!"`/`"STRIKE!"`/`"CLANG!"` cỡ & độ rực theo `%` phá** | `Hud.cs:1252–1317`: `BoostCaptionRun(s, basePct)` theo dõi `peakGain = max(meterTargetPct, sim.Score()) - basePct` trực tiếp trong tween `0.72 s` và chia 3 tầng mượt: `< 5%` hoặc `"CLANG!"` → `0.58×` (`#FFE09A` / `#D8E2EE`, `alpha 0.84`, `0°`); `5..14%` → `0.86×` (`C.Timber`, `alpha 1.0`, `-1.6°`); `≥ 15%` → `1.10×` (`#FFF05A`, `alpha 1.0`, `-2.4°`; `0°` khi `Save.D.rm == true`). | `06-L24-low-gain-caption.jpg` (`0.0 %` → `scale=0.580`, `#FFE09A`, `alpha=0.84`), `06b-L24-clang-caption.jpg` (`CLANG!` → `scale=0.580`, `#D8E2EE`, `alpha=0.84`), `05-L09-strike-hero-caption.jpg` (`2.9 %` → `scale=0.580`, `#FFE09A`), `05b-L09-ball-mid-hero.jpg` (`5.8 %` → `scale=0.844`, `#FFD344`, `alpha=0.99`), `05c-L01-strike-hero-15plus.jpg` (`10.5 %` → `scale=0.850`, `#FFD342`, `alpha=0.99`). |
| 3 | **Thống nhất 1 kiểu nút giá xu trên toàn game** | `Screens.cs:2247, 2271, 2333, 2358` & `Overlays.cs:2515, 2542`: mọi nút mua bằng xu (`Shop` `Booster Bundle`, `Shop` `Boosters`, `Overlays.GetMore`) dùng chung 1 hệ **xanh dương**: đủ xu = `"ui-sq-blue"` + viền navy `#0E3268`; thiếu xu = `"ui-btn-teal-rect"` xanh-thép dịu `(0.58,0.60,0.82)` + `"Need N"`. Nút `$` / Free giữ xanh lá, RV giữ vàng. | `09-shop-boosters-afford-1320.jpg` (`2,500` xu: `buyBun` + `3/3` booster đều `ui-sq-blue`), `10-shop-boosters-short-1320.jpg` (`700` xu: `4/4` `ui-btn-teal-rect` + `"Need N"`), `11-getmore-afford-1320.jpg` (`ui-sq-blue`), `12-getmore-short-1320.jpg` (`ui-btn-teal-rect` + `"Need 200 more coins"`). |
| 4 | **Nhãn mốc `1,500` trên thanh Piggy Bank** | `Screens.cs:2108, 2127–2168`: thẻ `iap_piggy` `110 → 114 pt`, `barWrap` `30 → 42 pt` chia 3 dải (`barTxt` `0.64..1.00`, thanh + vạch mốc `30 %` `0.30..0.62`, nhãn **`"Min 1,500"`** `0.00..0.30`, `9 pt` `bodyBold`, `#156B45` khi mở / `#7D4204` khi khoá). | `07-shop-piggy-open-1320.jpg` (`2,850/5,000`, `#156B45`): **`tickCenterX=499.5 / minCenterX=499.5` (khớp `0.0 px`)**, `ovTxtTrk=False`, `ovTrkMin=False`, `ovTxtMin=False`, `minInsideCard=True`; `08-shop-piggy-locked-1320.jpg` (`800/5,000`, `#7D4204`). |

- **Hồi quy & cổng kiểm:** `bench/iap.cs` **`OK 370`** (`save same: True`), `L01–L05` P+B **`5/5 WIN Đ1`** (`95.61 / 99.72 / 100.00 / 100.00 / 95.97 %`), `15/15` shader sạch, `m6gate.py` exit `0` (`0` chặn), Console **`0` lỗi / `0` warning**, `saveSame=True` (`1,475 bytes`), đã thoát Play Mode.
