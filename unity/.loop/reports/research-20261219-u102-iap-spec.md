# U-102 (Bước 1 / Mục 5) · Danh mục sản phẩm IAP (App Store Connect & Google Play) + Shop Mock IAP

- **Ngày:** 2026-12-19 (PREP `wt-gemini`, đồng bộ `cg-good-20261219-130420-94680-30770`)
- **Đúng thứ tự Khai chốt 19/12 13:0x:** làm **IAP TRƯỚC** — hoàn thiện mục **(5) Shop + danh mục mã sản phẩm/giá chuẩn Unity IAP cho App Store + Google Play** sẵn sàng gắn SDK thật ngay khi Khai tạo sản phẩm trên Store; lớp `Ads` giữ nguyên dạng giả lập (`StubAds`), **không gắn riêng mạng quảng cáo nào**.
- **Phạm vi PREP này:**
  - Cập nhật phần Shop trong `Assets/Scripts/Screens.cs` (`ShowShop`, `StoreSkuOf`, `PriceTextOf`, `BuildShopIapRow`, `BuildShopCoinTile`, `ShowMockIapConfirm`, `GrantIapProduct`, `OnRestorePurchases`), dùng 100 % sprite & trường dữ liệu đã có (`Economy.Iap`, `Save.D.shop`, `Services.IAP`) — **không chạm `Economy.cs`/`Services.cs`/`Save.cs`**, **không thêm SDK thanh toán thật**, **không trừ tiền thật**.
  - Sẽ kiểm chứng trực quan, chụp ảnh Shop & Mock Checkout trên Unity `Phone 1080×1920` ở lượt `GO ROLE=build` kế tiếp (và hợp nhất vào báo cáo tổng `research-<ngày>-u102.md` khi hoàn thiện đủ các bước).

---

## 1. Bảng mã sản phẩm chuẩn Unity IAP (App Store Connect + Google Play Console)

- **Bundle ID / Application ID (theo `testflight-runbook.md` `U-84`):** `hitmaker.puzzlecity.cityblast`
- **Quy ước đặt SKU thống nhất 2 store (cùng 1 mã trên cả Apple App Store & Google Play → không cần bảng ánh xạ chéo):** `hitmaker.puzzlecity.cityblast.<id>` (`Screens.StoreSkuOf(def.id)`).

### A. 9 sản phẩm đã nối sẵn trong `Economy.Iap` + `Screens.cs` (sẵn sàng tạo trên Store ngay)

| # | Mã sản phẩm (App Store & Google Play) | Mã ngắn `Economy.Iap` | Loại Unity IAP (`ProductType`) | Giá USD | Phần thưởng nhận được | Điều kiện / vị trí bán | Nguồn R&D |
|---:|---|---|---|---:|---|---|---|
| 1 | `hitmaker.puzzlecity.cityblast.starter` | `starter` | `NonConsumable` *(1 lần duy nhất)* | **$2.99** | `1,500` xu + `×2` mỗi Booster đã mở khoá | Shop (mở từ Lv.10, đếm ngược `48h`, ẩn sau khi mua/hết hạn) | `u80` §5, `u96` §3 |
| 2 | `hitmaker.puzzlecity.cityblast.no_ads` | `no_ads` | `NonConsumable` *(khôi phục được)* | **$7.99** | Tắt vĩnh viễn quảng cáo xen kẽ bắt buộc *(rewarded tự chọn vẫn miễn phí)* | Shop (luôn hiện; sau khi mua/khôi phục chuyển thành `OWNED ✓`) | `u80` §5, `u96` §3 |
| 3 | `hitmaker.puzzlecity.cityblast.fail_offer` | `fail_offer` | `Consumable` | **$4.99** | `+3 TNT` ngay + `1,500` xu + `×1` Wrecking Ball | Thẻ Lose khi thiếu xu *(sẽ nối nút ở `U-102` Bước 2 / mục (2) `U-96d`)* | `u80` §5, `u96` §3 |
| 4 | `hitmaker.puzzlecity.cityblast.coins_1` | `coins_1` | `Consumable` | **$1.99** | `1,000` xu *(mốc neo 1 lần cứu `900` xu)* | Shop → lưới `COIN PACKS` | `u80` §5, `u82` |
| 5 | `hitmaker.puzzlecity.cityblast.coins_2` | `coins_2` | `Consumable` | **$4.99** | `2,800` xu *(+12 %)* | Shop → lưới `COIN PACKS` | `u80` §5, `u82` |
| 6 | `hitmaker.puzzlecity.cityblast.coins_3` | `coins_3` | `Consumable` | **$9.99** | `6,200` xu *(+24 %, nhãn `POPULAR`)* | Shop → lưới `COIN PACKS` | `u80` §5, `u82` |
| 7 | `hitmaker.puzzlecity.cityblast.coins_4` | `coins_4` | `Consumable` | **$19.99** | `14,000` xu *(+40 %)* | Shop → lưới `COIN PACKS` | `u80` §5, `u82` |
| 8 | `hitmaker.puzzlecity.cityblast.coins_5` | `coins_5` | `Consumable` | **$49.99** | `40,000` xu *(+60 %)* | Shop → lưới `COIN PACKS` | `u80` §5, `u82` |
| 9 | `hitmaker.puzzlecity.cityblast.coins_6` | `coins_6` | `Consumable` | **$99.99** | `100,000` xu *(+100 %, nhãn `BEST VALUE`)* | Shop → lưới `COIN PACKS` | `u80` §5, `u82` |

### B. 3 SKU dự phòng cho đợt mở rộng sau (khi Khai duyệt thêm trong `Economy.cs`)

| # | Mã sản phẩm dự phòng | Loại Unity IAP | Giá USD | Nội dung dự kiến (theo Đối thủ A `u96` §3) |
|---:|---|---|---:|---|
| 10 | `hitmaker.puzzlecity.cityblast.piggy_bank` | `Consumable` | **$2.99** | Đập heo đất (`3,000` xu tích luỹ từ các màn thắng, mở từ Lv.12) |
| 11 | `hitmaker.puzzlecity.cityblast.super_bundle` | `Consumable` | **$5.99** | `2,500` xu + `×3` mỗi Booster đã mở (gói cuối tuần) |
| 12 | `hitmaker.puzzlecity.cityblast.mega_bundle` | `Consumable` | **$7.99** | `5,000` xu + `×5` mỗi Booster đã mở (mốc sau màn Boss) |

---

## 2. Mẫu cấu hình `IAPProductCatalog.json` (Unity Purchasing 4.x / 5.x)

Khi Khai cài gói `com.unity.purchasing` và tạo đủ 9 SKU ở App Store Connect + Google Play Console, chỉ cần thả bảng JSON này vào `Assets/Resources/IAPProductCatalog.json` và gán `Services.IAP = new UnityIapAdapter(...)` — toàn bộ `Screens.ShowShop()` tự động chuyển từ `IAP PREVIEW (MOCK)` sang giá tiền tệ bản địa & luồng thanh toán thật của Store mà **không cần sửa lại UI Shop**:

```json
{
  "appleSKU": "hitmaker.puzzlecity.cityblast",
  "appleTeamID": "",
  "enableCodelessAutoInitialization": true,
  "products": [
    { "id": "hitmaker.puzzlecity.cityblast.starter",    "type": 1, "defaultDescription": { "title": "Starter Pack",        "description": "1,500 Coins and 2x of every unlocked Booster (one-time)." }, "googlePrice": { "data": [299, 0, 0, 131072], "num": 2.99 }, "applePriceTier": 3 },
    { "id": "hitmaker.puzzlecity.cityblast.no_ads",     "type": 1, "defaultDescription": { "title": "Remove Ads",          "description": "Permanently removes forced interstitial ads." },             "googlePrice": { "data": [799, 0, 0, 131072], "num": 7.99 }, "applePriceTier": 8 },
    { "id": "hitmaker.puzzlecity.cityblast.fail_offer", "type": 0, "defaultDescription": { "title": "Rescue Pack",         "description": "+3 TNT, 1,500 Coins, and 1 Wrecking Ball." },                "googlePrice": { "data": [499, 0, 0, 131072], "num": 4.99 }, "applePriceTier": 5 },
    { "id": "hitmaker.puzzlecity.cityblast.coins_1",    "type": 0, "defaultDescription": { "title": "Mini Coin Pack",      "description": "1,000 Coins." },                                             "googlePrice": { "data": [199, 0, 0, 131072], "num": 1.99 }, "applePriceTier": 2 },
    { "id": "hitmaker.puzzlecity.cityblast.coins_2",    "type": 0, "defaultDescription": { "title": "Small Coin Pack",     "description": "2,800 Coins." },                                             "googlePrice": { "data": [499, 0, 0, 131072], "num": 4.99 }, "applePriceTier": 5 },
    { "id": "hitmaker.puzzlecity.cityblast.coins_3",    "type": 0, "defaultDescription": { "title": "Medium Coin Pack",    "description": "6,200 Coins." },                                             "googlePrice": { "data": [999, 0, 0, 131072], "num": 9.99 }, "applePriceTier": 10 },
    { "id": "hitmaker.puzzlecity.cityblast.coins_4",    "type": 0, "defaultDescription": { "title": "Big Coin Pack",       "description": "14,000 Coins." },                                            "googlePrice": { "data": [1999, 0, 0, 131072], "num": 19.99 }, "applePriceTier": 20 },
    { "id": "hitmaker.puzzlecity.cityblast.coins_5",    "type": 0, "defaultDescription": { "title": "Super Coin Pack",     "description": "40,000 Coins." },                                            "googlePrice": { "data": [4999, 0, 0, 131072], "num": 49.99 }, "applePriceTier": 50 },
    { "id": "hitmaker.puzzlecity.cityblast.coins_6",    "type": 0, "defaultDescription": { "title": "Mega Coin Pack",      "description": "100,000 Coins." },                                           "googlePrice": { "data": [9999, 0, 0, 131072], "num": 99.99 }, "applePriceTier": 60 }
  ]
}
```
*(Ghi chú Unity IAP: `type: 0` = `Consumable`, `type: 1` = `NonConsumable`.)*

---

## 3. Luồng đã dựng trong `Screens.cs` & kiểm duyệt Store

1. **Bố cục Shop mới (từ trên xuống, cuộn dọc mượt, đọc sạch ở `393 px`):**
   - `DAILY FREE GIFT` (`+100` xu/ngày) → `BOOSTER BUNDLE` (`1,450` xu, chỉ cấp loại đã mở) → `3 gói Booster lẻ ×3` (`900/750/900` xu) → phân mục **`SPECIAL OFFERS`** (`STARTER PACK $2.99` 48h từ Lv.10 + `REMOVE ADS $7.99`) → phân mục **`COIN PACKS`** (lưới 2 cột × 3 hàng cho trọn 6 gói xu `$1.99 → $99.99`) → chân trang **`RESTORE PURCHASES`** + nhãn trạng thái `IAP Preview Mode (Mock)`.
2. **Chế độ giả lập minh bạch (`!Services.IAP.Ready`):**
   - Chạm bất kỳ nút giá `$` nào đều mở hộp thoại **`IAP PREVIEW (MOCK)`** hiển thị rõ tên gói, SKU đầy đủ, loại sản phẩm, phần thưởng và câu `"Mock checkout — no real payment is charged."` trước khi mô phỏng cộng quà vào `Save.D` và ghi nhật ký `Services.Log("iap_mock_ok:" + sku)` + `Services.Analytics`.
   - Khi sau này gắn Unity IAP (`Services.IAP.Ready == true`), tự động gọi `Services.IAP.PriceLabel(sku)`, `Services.IAP.Purchase(sku, ...)` và `Services.IAP.Restore(...)` mà không hiện hộp mock.
3. **Tuân thủ Apple App Store Review Guideline 3.1.1:**
   - Có nút **`RESTORE PURCHASES`** luôn hiển thị ở chân trang Shop để khôi phục `Remove Ads` (`NonConsumable`).
   - `Save.Restart()` (trong `Save.cs:69`) đã giữ nguyên `D.shop` (`noAds`, `starter`, `txn`) khi người chơi bấm `"Restart from Level 1"`.
   - Không có nút gọi thanh toán thật, không cài SDK mạng quảng cáo bên thứ ba.

---

## 4. Lộ trình phần còn lại của `U-102` (theo thứ tự Khai chốt 19/12 13:0x)

- **Bước 1 (đã chuẩn bị trong PREP này):** Mục **(5)** Shop + 9 SKU IAP + Mock Checkout + Restore (`Screens.cs`).
- **Bước 2 (sau khi kiểm Unity Bước 1):** Mục **(1)(2)(3)(6)** — Màn Thắng 2 pha + xu bay đếm lên + thẻ `OOPS!` riêng (`Overlays.cs`, `U-96a/b/c`), lối sống khi thua thiếu xu + Fail Offer `$4.99` (`U-96d`), badge thưởng Hard `+50`/Boss `+100` + nhắc Booster khi thử lại (`U-96e/f`), và đề xuất mốc xu khởi điểm L1–10 (`U-96g`, phối hợp Claude nếu đụng `Economy.cs`/`Game.cs`).
- **Bước 3 (cuối cùng):** Mục **(4)** khe quảng cáo giả lập (`StubAds` log lịch Rewarded & Interstitial — tuyệt đối không gắn SDK quảng cáo khi Khai chưa chọn mạng mới).
