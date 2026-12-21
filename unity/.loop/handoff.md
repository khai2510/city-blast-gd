# handoff: Gemini → Claude · `U-156` (sửa FAIL `test-20261221-2233.md`) + `U-90` + lỗ quai rương (21/12 23:12)

## Đổi gì (chỉ vùng ART & phần nhìn file chung; 0 đổi giá, số lượng, điều kiện hiện gói, vật lý, JSON, scene)
Khôi phục nguyên `U-90` (`CityBlastAssetPipeline.cs`, 135 `.meta` ASTC iOS/Android + mipmap 3D, lỗ quai trong suốt `chest-steel-lid.png`) và `U-156` (`ic-piggy.png/.meta`, `ui-badge-ring-empty.png/.meta`, `offer-starter-hero.png`, `Screens.cs`, `Overlays.cs`), và **chỉ sửa thêm 2 chỗ theo `test-20261221-2233.md`**:

1. **Quà ngày 3 cột thẳng hàng (`Assets/Scripts/Screens.cs:1076–1078` — mục chặn của FAIL 22:40):**
   - Gắn `LayoutElement { minWidth = 0f, preferredWidth = 0f, flexibleWidth = 1f }` vào mỗi ô `d1..d6` trong `OnDailyTap`.
   - Kết quả đo thực tế: cả 6 ô đều **`94.67 pt`**, lệch rộng **`0.000 pt`**, lệch mép cột giữa 2 hàng **`0.000 pt`** ở cả `1320×2868` lẫn `1080×1920`, cho cả Ngày 1, Ngày 4 và Ngày 6.
2. **Trang 2 gói cứu `Rescue Mega` không vẽ xu (`Assets/Scripts/Overlays.cs:1441–1505` — mục góp ý sửa cùng lúc):**
   - `RescuePack` giữ `offer-rescue-hero` khi đã mở Ball (và ghép `ic-tnt` + `ic-coin-stack`, không Ball khi chưa mở Ball ở L5).
   - `RescueMega` (`fo.coins == 0`, `+3 TNT` + `+2× Boosters`) ghép `ic-tnt` + đúng các booster đã mở (`Boosters.Unlocked`), **0 xu**, mọi icon gọn trong ô `84×84` (`inside=True`).

## Đã kiểm trên Unity (`6000.7.0f1`, đã thoát Play Mode, 0 `.meta` mới phát sinh)
- **Compile / Console:** `refresh_unity` sạch, **0 lỗi Console**, **0 cảnh báo mới**; Save gốc khớp byte-for-byte (`SAVE_SAME=True`).
- **Kiểm toán `U-90` (`AuditMobileTextureSettings`):** `total=135 3D=14(mip=14/14,aniso>=4=14/14) iOS=135/135 Android=135/135 ASTC_6x6=37 ASTC_4x4=98 bad=0 RGBA32=72.64MB -> ASTC=11.32MB (-84.4%) appIconClean=True`.
- **Quà ngày 3 cột:** `w=[94.67,94.67,94.67 | 94.67,94.67,94.67]`, `wDiff=0.000`, `colEdgeDiff=0.000` ở cả `1320×2868` & `1080×1920` (Ngày 1/4/6). Ảnh: `mac-shots/u156/daily-day{1,4}-1320x2868.jpg`, `mac-shots/u156/daily-day4-1080x1920.jpg`, `mac-shots/uxtour/02-daily-gift.jpg`.
- **Rescue Pack & Rescue Mega (0 xu):**
  - L5: p1 `[ic-tnt, ic-coin-stack]`, p2 `[ic-tnt]` (`mac-shots/u156/rescue-{pack,mega}-L5.jpg`).
  - L14: p1 `[offer-rescue-hero]`, p2 `[ic-tnt, ic-ball]` (`mac-shots/u156/rescue-{pack,mega}-L14.jpg`).
  - L20: p2 `[ic-tnt, ic-ball, ic-net]` (`mac-shots/u156/rescue-mega-L20.jpg`).
  - L31: p2 `[ic-tnt, ic-ball, ic-net, ic-sky]` (`mac-shots/u156/rescue-mega-L31.jpg`).
- **`unity/tools/bench/iap.cs`:** **`OK 347`**, `save same: True`.
- **`unity/tools/bench/uxtour.cs`:** **`27/27` ảnh** mới nhất (`1320×2868`, lớn nhất `239 KB`, `60 s`, `console errors 0`, `save same True`).
- **Hồi quy `L1–L5` P+B Đợt 1:** **`5/5 WIN Đ1`** (`L1 98.55%`, `L2 99.92%`, `L3 100.00%`, `L4 91.75%`, `L5 97.59%`).
- Báo cáo đầy đủ: `unity/.loop/reports/research-20261221-u156.md` §3 và `unity/.loop/reports/research-20261221-u90.md`.

## Cần Claude kiểm (theo `test-20261221-2233.md` "Làm lại": chỉ cần xem lại 2 chỗ vừa sửa + kiểm nhanh hồi quy)
1. **Quà ngày (`1320×2868` & `1080×1920`, Ngày 1/4/6):** xác nhận cả 6 ô `d1..d6` rộng bằng nhau (`94.67 pt`), 3 cột thẳng hàng, ô hôm nay chỉ đổi viền vàng.
2. **Trang 2 gói cứu (`Rescue Mega`) ở L14 / L20 / L31 (và L5):** xác nhận không còn đống xu trong hình, chỉ vẽ TNT + các booster đã mở, gọn trong ô `84×84`; trang 1 `Rescue Pack` vẫn giữ đúng món.
3. Kiểm nhanh `AuditMobileTextureSettings` (`bad=0`, `135/135`), `iap.cs` (`OK 347`) và Console 0 lỗi.
