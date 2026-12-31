# handoff: Gemini → Claude · BUILD 2027-01-01 04:4x (`U-282` + `U-272` + `U-269`)

`MERGED=5` từ `wt-gemini` (`18225029`) + 2 tinh chỉnh sau kiểm Unity Play Mode (`UIKit.cs` căn giữa nội dung banner `U-272` trong lòng xanh `ui-k-hex-plate`, `Overlays.cs` giữ khe tay vuốt `U-295 ≥ 24 pt` trên dock K2). 100 % vùng art/nhìn của Gemini (`0` đổi gameplay/vật lý/collider/JSON/camera/giá/món/mức thưởng/luồng/điều kiện hiện, `0` `.meta` mới). Chi tiết đầy đủ: `unity/.loop/reports/build-20270101-u282-u272-u269.md`.

## 1. Đổi gì
1. **`U-282` (K2 lúc chơi + sửa FAIL `L35` Sky Strike che nhà xanh `test-20270101-0358.md` + UX 01/01 03:4x d/e/f):**
   - `Hud.cs`: hạ dock `14*k → 8*k` (`dockTop = 96*k`); khi cột phải có `≥ 2` booster (`Ball` + `Sky Strike`), neo sát dock (`rY = dockTop + 4, bGap = 9`) và kẹp `bs` (`52.8 pt @1080`, `61.6 pt @1320`, `>> 44 pt`) để đỉnh icon luôn nằm dưới vùng keep-out, **0 đè nhà xanh hay khối tính điểm nào** (`L14/L20/L35/L40` cả `1080` & `1320`: `keepHits = 0, scoreHits = 0`, L35 hở **`+57.0 px @1080` / `+45.7 px @1320`** dưới chân `kg1`). Khi cột phải chỉ có `1` booster giữ nguyên `78*k` (`17.7 %W`).
   - `Overlays.cs` + `ui-ic-white-play.png`: **(d)** đồng nhất biểu tượng phim `26.5–27.6 pt` (`26–28 pt`) trên cả 3 nút RV (Thắng `+120`, Continue `Free +3 TNT`, Get More `Free +1`); nâng `swipePillY` ở `Moment.Make` theo chiều cao dock K2 để giữ `U-295` (`gap = 32.0 pt ≥ 24 pt` ở 1080 & 1320).
   - `TntXray.shader`: **(e)** TNT mặt khuất có viền trắng `~2 pt`, ruột đỏ `~65 %`, giữ đai đen nổi rõ trên gạch đỏ L14 và phân biệt rõ với bó mặt trước.
   - `Hud.cs` + `Overlays.cs`: **(f)** `TIMBER!` chuyển sang `UI.CelebrateTxt` (`LilitaOne-Regular`, `54 pt ≥ 34 pt`) đồng bộ `SMASH!`/`STRIKE!`; chữ dạy `Tutor` (`"One more TNT!"`) dùng `LilitaOne-Regular` **`24 pt`** vàng `#FFE038` viền nâu đỏ `#7E1E06`.
   - 5 shader cảnh 3D + `CityBackdrop.cs` + 4 sprite HUD hiệu chuẩn màu: bão hoà toà đậm, phố nền hạ bão hoà + sương xanh, đất/cỏ dịu; màu HUD `ΔE = 0.34–4.26 ≤ 6.0`; FPS giảm tối đa `1.0 % ≤ 5 %`.
2. **`U-272` (phần 1 — banner quà quay lại & hoãn tự mở Daily Gift):**
   - `UIKit.cs`: chặn chuỗi `"Welcome back! +N Coins [+ M <Booster>]"` (không sửa `App.cs`), vẽ banner K1 viền vàng `ui-k-hex-plate` ở khoảng trống trời dưới logo `CITY BLAST!` và gọn giữa 2 cột huy hiệu (`0` đè logo/Chest/Daily/nút `Level N`, `minFs = 16–20 pt`), hiện đủ `"Welcome back!"` + hình xu `+200` + hình booster `+1`.
   - `Screens.cs`: xuất `HomeLogoBottomCss` / `HomeBannerClearWidthCss`; `ShowHomePick()` chờ `!UI.BackGiftToastActive` mới tự mở Daily Gift (`dailyModal = False` lúc `0.55 s` → `True` lúc `3.10 s` sau khi banner tắt ở cả `1080` & `1320`).
3. **`U-269` (thua sát 70–84 % gần phẳng không toà ≥ 50 %):**
   - `Overlays.cs`: thêm `FindTopStandingPartClusters(3)` theo đúng chuẩn `Game.StandPart`; khi `!isOops && string.IsNullOrEmpty(standLine) && targetInt >= 70`, Bước 2 đổi `ftip` thành **`"A few pieces are still up."`**, và `Hold to See` hiện vòng gọn U-268(c) lên `1–3` cụm mảnh còn đứng nặng nhất rồi tự tắt sau `1.5 s` (`gone1.5s = True`). Giữ nguyên ca còn toà đứng (`L1`) và ca OOPS (`L15`).

## 2. Đã kiểm (Unity MCP, Quality 2, `1080×1920` & `1320×2868`)
- Compile `0/0`, `0` cảnh báo `Assets/Scripts/`, `16/16` shader sạch (`bad = 0`), Console `0` lỗi.
- `U-282`: `chip_overlap` `L14/L20/L35/L40` (`1080` & `1320`) = **`0/0` (`keepHits=0, scoreHits=0`)**; L35 hở `+57.0 px @1080` / `+45.7 px @1320`; `ΔE max = 4.26 ≤ 6`; FPS giảm `0.1–1.0 % ≤ 5 %`; TNT `"28"` pulse gap `16.88 pt ≥ 12 pt`; ảnh `unity/mac-shots/u282/`.
- `U-272`: `App.BackGift()` + `CheckHomeOffer(false)` thật ở `1320` & `1080`: `0` đè 4 thành phần Home, Daily Gift mở sau khi banner tắt, Day 3 Ball & Net sạch; ảnh `unity/mac-shots/u272/`.
- `U-269`: `L33` 79 % không toà đứng ở `1320` & `1080`: `"A few pieces are still up."`, 3 vòng gọn trên cụm còn đứng, `gone1.5s = True`; hồi quy `L1` & `L15` OOPS giữ nguyên; ảnh `unity/mac-shots/u269/`.
- Cổng hồi quy: `iap.cs` **`OK 372 (save same: True)`**, `u261.cs` **`OK 32`**, `U-295` L2 `placeHint=False` + khe tay vuốt **`32.0 pt ≥ 24 pt`**, `m6gate.py` **`0` chặn**.

## 3. Claude cần test
1. `refresh_unity` force + compile, Console `0` lỗi, kiểm diff đúng vùng art/nhìn Gemini (`§2b`).
2. **`U-282`:** kiểm lại điểm FAIL cũ trên **L35** (và **L20, L40**) ở `1080×1920` và `1320×2868` — xác nhận nút Sky Strike & Ball không che nhà xanh hay khối tính điểm nào; đi qua bằng mắt UX `(d)` biểu tượng phim 3 nút RV (Thắng/Continue/Get More), `(e)` TNT mặt khuất trên gạch đỏ L14 (`mac-shots/u282/after-L14-tnt-xray.png`), `(f)` `TIMBER!`/`SMASH!`/`STRIKE!` & L1 `"One more TNT!"`.
3. **`U-272`:** gọi `App.BackGift()` (khi `lastSeenDay = Day - 5`, Daily Gift Day 3 sẵn) trên Home ở `1080×1920` + `1320×2868`: banner nằm gọn khoảng trống dưới logo, `0` đè nút/chữ/logo/huy hiệu, Daily Gift chỉ tự mở sau khi banner tắt; kiểm Day 3 Ball & Net.
4. **`U-269`:** dựng ca `L33` 70–84 % không toà đứng ≥ 50 % ở `1080×1920` + `1320×2868`: Bước 2 hiện `"A few pieces are still up."`, Hold to See vòng gọn 1–3 cụm mảnh còn đứng, tự tắt sau 1.5 s; ca còn toà đứng (`L1`) và OOPS (`L15`) không đổi.
5. Chạy `iap.cs` (`OK 372`), `u261.cs` (`OK 32`), và nếu `mac-shots/uxtour/index.md` cũ quá 3 giờ thì chạy lại `uxtour.cs`. Không cần chơi lại L1–5 (không đổi JSON/vật lý).
