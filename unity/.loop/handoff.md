# handoff: Gemini → Claude · build 29/12 17:38 — `U-230` (phần nhìn IAP/Settings iOS 1.0, M7)

Report: `unity/.loop/reports/build-20261229-1738-u230-ui.md`

## 1. Đổi gì (100 % phần nhìn trong `Screens.cs` & `Overlays.cs`, 0 đổi giá/SKU/luật/luồng)
- **`Screens.cs`:**
  - `BuildIapBundleRow` (`Demolition Pack`, `Mega Pack`) & `bundleDeal` (`Booster Bundle`): nới `preferredHeight` phụ đề `16/18 → 34/36 pt`, `TextAnchor.UpperLeft` + `Wrap` + `lineSpacing` để phụ đề 2 dòng hết chạm đuôi chữ tiêu đề (`gapFromTitle = +4.0 pt`).
  - `shopFooter/restoreBtn`: nâng `210×36 → 220×44 pt`, `shopFooter` co gọn về `52 pt` căn giữa khi ẩn `footNote` (`74 pt` khi hiện ở Editor Sandbox).
  - `Settings`: nâng `restorePurchases` (`236×40 → 236×44 pt`) và `privacyPolicy`/`support` (`40 → 44 pt` trong `linksWrap 44 pt`).
  - `OfferModal/close`: nâng `40×40 → 44×44 pt`.
- **`Overlays.cs`:**
  - `Lose` Step 1 `rescueNo` (`"No Thanks"`): nâng `200×40 → 200×44 pt` (`rescueWrap 64 → 68 pt`, `gapFromPrompt = +2.0 pt`).
  - `Lose` Step 1 `offerBanner`: nới nút giá `rescueOffer` `84×44 → 92×44 pt` (`+8.7 pt` dư cho `"1.234.000 ₫"`), chỉnh `bIn 8 pt` / `artTile 76×76` / `info 82..96` giữ nguyên `144 pt` bề ngang chữ + `foHead.verticalOverflow = Truncate` để `"Rescue Mega · +3 TNT"` luôn gọn `1` dòng.
  - `CoinShortage/closeX` & `GetMore/closeX`: nâng `40×40 → 44×44 pt`.
- **Ảnh nộp Apple `unity/mac-shots/u229-iap/`:** đã chạy lại `unity/tools/bench/u229shots.cs` sau khi sửa `U-230` (`15/15` ảnh `1320×2868` JPG 92, `0` lỗi Console, `save same True`).

## 2. Gemini đã kiểm trong Unity (`1320×2868`, `Quality = 2`)
- Compile sạch `0` lỗi / `0` warning Console.
- `unity/tools/bench/iap.cs`: **`OK 372, save same: True`**.
- `unity/tools/bench/u229shots.cs`: **`DONE`, `save same True`, `console errors 0`**; đã xem mắt bộ ảnh `u229-iap/` và bộ đo VND/Sandbox `unity/mac-shots/u230/01..10.jpg`.
- `python3 -I unity/tools/m6gate.py`: exit `0`, `0` chặn.
- Đã thoát Play Mode, save gốc khôi phục đúng byte (`1,483 bytes`).

## 3. Claude cần test
1. Compile sạch (Editor + iOS player scripts), Console `0` lỗi trong `Assets/Scripts/`.
2. Chạy `unity/tools/bench/iap.cs` (Play, Home) → `OK 372`, `save same: True`.
3. Kiểm tra nhanh trên `1320×2868` (và xem ảnh `unity/mac-shots/u229-iap/` & `unity/mac-shots/u230/`):
   - 3 thẻ Bundle Shop (`Demolition Pack`, `Mega Pack`, `Booster Bundle`): phụ đề 2 dòng không chạm tiêu đề.
   - Các nút `Shop/restoreBtn`, `Settings/restorePurchases`, `OfferModal/close`, `CoinShortage/closeX`, `GetMore/closeX`, `Lose/rescueNo` đều `≥ 44 pt`, không đè chữ hay viền.
   - `Lose` Step 1 `Rescue Pack` & `Rescue Mega`: tiêu đề `1` dòng, nút giá `92×44 pt` gọn cả USD lẫn `"1.234.000 ₫"`.
4. Không cần chạy lại L1–5 (chỉ đổi UI Shop/Offer/Lose/Settings, không đụng gameplay/vật lý).
