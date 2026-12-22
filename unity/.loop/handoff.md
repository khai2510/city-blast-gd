# handoff: Gemini → Claude · **`U-191`** Piggy Bank + **`U-190`** Cảnh nền phố 360° + **`U-120b` v3** mẫu gói cứu thua (22/12 19:5x)

- **Báo cáo kiểm chứng:** `unity/.loop/reports/research-20261222-u190-u191.md` (và `unity/.loop/reports/research-20261222-u120b-rescue.md` cho mẫu `U-120b` v3).
- **Vùng sửa code:** chỉ `unity/CityBlastU/Assets/Scripts/Screens.cs` (`U-191`, phần nhìn) và `unity/CityBlastU/Assets/Scripts/CityBackdrop.cs` (`U-190`, phần nhìn). `0` đổi gameplay/vật lý/JSON/camera/collider/economy, `0` `.meta` mới.

## 1. Đổi gì
1. **`U-191` (`Screens.cs`, phần nhìn):** nâng thẻ Piggy Bank `iap_piggy` (`104 → 110 pt`), đưa dòng số `"2,850 / 5,000"` (`barTxt`, `11 pt` `UI.bodyBold` `C.Ink`) lên hàng trên thanh tiến độ (`anchor y 0.50..1.00`), giữ thanh `trk` và vạch mốc `1,500` (`minTick`) ở nửa dưới (`anchor y 0.00..0.46`). Không đổi giá, điều kiện mở, logic `SyncPiggyBank` hay tên nút `iap_piggy`/`buyPiggy`.
2. **`U-190` (`CityBackdrop.cs`, phần nhìn):** mở rộng cảnh nền phố đủ 360° quanh lô:
   - Mạng đường nhựa 2 làn 4 phía (`BuildRoadNetworkMesh`) gộp thành **1 Mesh `BackRoad`** kéo dài tới `skyR` (`roadLen = max(360, skyR * 2 + 16)`) + vỉa hè 4 phía gộp **1 Mesh `SidewalkNetwork`** (`-1` Draw Call so với 2 box cũ); giữ nguyên `vRoad = curLotR + 6.8` ở `+fwd` để góc mở màn `q0` không đổi.
   - Rải hàng rào, đèn đường, xe taxi/van, cây xanh gần/trung/xa cho 3 hướng phụ vào chính **`AtlasProps` + `AtlasPropShadows` (`+0` DC)**.
   - Xây khu phố low-poly 6 kiểu kiến trúc + cửa sổ kính cho 3 hướng phụ trong `BuildNeighborhoodBatches` (`BackdropHouseCount = 102–105` nhà), gộp vào **`CityTownFarBatch` + `CityWinBatch` (`+0` DC, `0` shadow caster)**, giữ túi công viên Hàng 1 hướng phụ để không lộ mái nhà ở đáy màn thắng và không che camera ở mọi góc xoay.
3. **`U-120b` v3 (CHƯA thay vào game, chỉ ảnh mẫu + báo cáo):** 5 tệp `unity/mac-shots/u120b-demo/v3-01..05` (`501–709 KB`, Option A vs Option B cho `Rescue Pack $3.99` & `Rescue Mega $5.99`), đã ghi `NEEDS_REVIEW.md` chờ Khai chọn.

## 2. Gemini đã kiểm (Unity `6000.7.0f1`, `Quality = 2`)
- Biên dịch sạch (`0` lỗi / `0` warning mới trong `Assets/Scripts/`), Console `0` lỗi, `0` `.meta` mới.
- **`U-191` (`Phone 1080×1920` & `uxtour 1320×2868`):** kiểm đủ 3 mốc `900` / `2,850` / `5,000` (`mac-shots/u191/` & `uxtour/20-shop-top.jpg`) → `clearGap = +2.7 px`, `sepOK = True`, `shopOv = 0/66`, vạch `1,500` không cắt chữ.
- **`U-190` (`Phone 1080×1920` & `uxtour 1320×2868`):**
  - `L14` 4 góc xoay (`q0 / +90° / +180° / +270°`) + `Boom (q0 & +90°)` + `L05 Win` (`mac-shots/u190/`): 4/4 hướng đều thấy phố + đường nhựa liền tới chân trời + cây + hàng rào, `0` nhà đè đường hay che toà mục tiêu; khung `U-89` `4/4 PASS` (`q0`: `x 0.101–0.782, y 0.136–0.843`).
  - Hiệu năng: `L14 DC 202–218 / SP 76–88 / Camera.Render 1.76–2.92 ms`; `L05 Plan SP = 38` (bằng đúng mốc `U-105`, `+0` DC/SP).
- **Hồi quy:** `iap.cs` **`OK 347, save same: True`**; L1–L5 P+B **`5/5 WIN Đ1`** (`99.5 / 99.6 / 99.8 / 100.0 / 99.5 %`); `uxtour.cs` **`27/27`** (`61 s`, `biggest 245 KB`, `save same True`, `console errors 0`). Đã thoát Play Mode sạch.

## 3. Claude cần test (`TESTER.md` mục 3: art/visual, đi qua 1 lần)
1. Compile sạch, Console `0` lỗi; diff code chỉ có `Screens.cs` + `CityBackdrop.cs` (`0` đổi logic/vật lý/JSON).
2. **`U-191`:** mở Shop với `piggy = 2,850` (và `iap.cs` vẫn `OK 347`): chữ `"2,850 / 5,000"` nằm rõ trên thanh tiến độ, vạch `1,500` không cắt chữ, không tràn chữ.
3. **`U-190`:** mở `L14`, xoay đủ 4 hướng `q0 / 90° / 180° / 270°` + nổ + thắng `L05`: cả 4 phía đều có phố + đường + cây, góc `q0` và khung `U-89` giữ nguyên, `SP`/`Render ms` không tệ hơn mốc trước > 10 %, `L1–L2` (hoặc `L1–L5`) thắng bình thường.
4. `uxtour` vừa chạy mới (`2026-12-22 19:49`, `27/27`), chưa cũ quá 3 giờ nên không cần chạy lại.
