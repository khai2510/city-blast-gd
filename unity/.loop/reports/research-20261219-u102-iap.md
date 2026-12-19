# Báo cáo U-102 (Bước 5 — IAP & Shop trước) — Cửa hàng + Danh mục Unity IAP (App Store & Google Play)

- **Ngày:** 2026-12-19 · **Người làm:** Gemini (`GO ROLE=build`).
- **Đúng thứ tự ưu tiên Khai chốt 19/12 13:0x:** Làm **IAP TRƯỚC** (`Bước (5)` Shop + gói IAP chuẩn Unity IAP sẵn danh sách SKU/giá cho App Store Connect & Google Play Console); **quảng cáo để sau** (lớp `Ads` giữ nguyên giả lập, không gắn SDK hay mạng quảng cáo nào; không thanh toán thật).
- **Phạm vi file sửa (100 % trong vùng Art + Shared của Gemini):**
  - [Screens.cs](file:///Users/khaile/cb-unity/unity/CityBlastU/Assets/Scripts/Screens.cs): Nâng cấp `ShowShop()` đầy đủ 5 khu (Special Offers · Bundles · Boosters · 2×3 Coin Packs · Restore Purchases), đồng hồ 48 h thật cho Starter Pack, tích luỹ thụ động Piggy Bank, hộp xác nhận `SANDBOX IAP` khi `Services.IAP.Ready == false` (tự chuyển sang `Services.IAP.Purchase` / `PriceLabel` / `Restore` ngay khi gắn SDK thật).
  - [IapCatalogExporter.cs](file:///Users/khaile/cb-unity/unity/CityBlastU/Assets/Editor/IapCatalogExporter.cs): Công cụ Editor (`CityBlast/Export Unity IAP Catalog (U-102)`) kiểm chéo 1–1 với `Economy.Iap` và xuất sẵn `IAPProductCatalog.json` (chuẩn `com.unity.purchasing`) + `store-skus.csv` vào `unity/.loop/run/iap-export/`.
  - **Không sửa** `Economy.cs`, `Services.cs`, `Save.cs`, `Game.cs`, `App.cs`, `ProjectSettings`, `Packages` và **không** thêm tính năng Upgrades / 3 sao / gạch giá ảo.

---

## 1. Danh mục 12 SKU chuẩn Unity IAP (App Store Connect & Google Play Console)

- **Bundle ID / Application ID (chốt ở U-84):** `hitmaker.puzzlecity.cityblast`
- **Tệp xuất sẵn để Khai nạp thẳng khi tạo sản phẩm trên Store:**
  - `unity/.loop/run/iap-export/IAPProductCatalog.json` (chuẩn Unity IAP `ProductCatalog.LoadDefaultCatalog()`)
  - `unity/.loop/run/iap-export/store-skus.csv` (bảng nhập liệu App Store Connect & Google Play Console)
- **Kết quả kiểm định (`IapCatalogExporter.ExportAndValidate()`):** **`12/12 SKU` PASS, `0` lỗi**, khớp 100 % giá & số xu của `Economy.Iap` (`U-82`).

| Mã nội bộ | Mã SKU App Store & Google Play (Unity IAP ID) | Loại Unity IAP | Tên hiển thị | Giá USD | Apple Tier | Phần thưởng / Hiệu lực | Nguồn & Quy tắc kích hoạt |
|---|---|---|---|---:|---:|---|---|
| `no_ads` | `hitmaker.puzzlecity.cityblast.noads` | **NonConsumable** | Remove Ads | **$7.99** | 8 | Gán `Save.D.shop.noAds = true` (tắt interstitial vĩnh viễn, giữ rewarded tự nguyện) | `U-80`/`U-82`/`U-96` §3; hiện `OWNED` khi đã mua, bắt buộc hỗ trợ **Restore Purchases** (Apple 3.1.1) |
| `starter` | `hitmaker.puzzlecity.cityblast.starter` | **Consumable** *(1 lần qua Save)* | Starter Pack | **$2.99** | 3 | `1,500` xu + `+2` mỗi Booster đã mở | `Economy.Iap.Starter`: mở từ `Lv.10+`, đồng hồ đếm ngược thật `48:00:00` (`Save.D.shop.starterT`), ẩn sau khi mua |
| `piggy_bank` | `hitmaker.puzzlecity.cityblast.piggybank` | **Consumable** | Piggy Bank | **$1.99** | 2 | Nhận toàn bộ xu tích luỹ (`1,500–5,000` xu) | `U-96` §3 (Đối thủ A `$1.99`): tích thụ động `+150` xu/màn mới qua `Save.D.shop.pk`, mở đập khi `≥ 1,500`, **không gạch giá ảo** |
| `fail_offer` | `hitmaker.puzzlecity.cityblast.failoffer` | **Consumable** | Rescue Pack | **$4.99** | 5 | `+3 TNT` ngay + `1,500` xu + `+1` Wrecking Ball | `Economy.Iap.FailOffer` + `U-96` §3 (gói ngữ cảnh màn thua — nối UI thẻ Lose ở đợt kế `U-102` bước `(2)`) |
| `bundle_small` | `hitmaker.puzzlecity.cityblast.bundle.small` | **Consumable** | Demolition Pack | **$4.99** | 5 | `1,200` xu + `+2` mỗi Booster đã mở | `U-96h` (dải giá bán chạy `≤ $7.99` Top-10 Đối thủ A), badge `POPULAR` |
| `bundle_mega` | `hitmaker.puzzlecity.cityblast.bundle.mega` | **Consumable** | Mega Demolition Pack | **$7.99** | 8 | `2,500` xu + `+3` mỗi Booster đã mở | `U-96h` (dải giá bán chạy `≤ $7.99`), badge `BEST VALUE` |
| `coins_1` | `hitmaker.puzzlecity.cityblast.coins.1000` | **Consumable** | Mini Coin Pack | **$1.99** | 2 | `1,000` xu | `Economy.Iap.Coins[0]` — neo đủ 1 lần cứu `900` xu |
| `coins_2` | `hitmaker.puzzlecity.cityblast.coins.2800` | **Consumable** | Small Coin Pack | **$4.99** | 5 | `2,800` xu | `Economy.Iap.Coins[1]` |
| `coins_3` | `hitmaker.puzzlecity.cityblast.coins.6200` | **Consumable** | Medium Coin Pack | **$9.99** | 10 | `6,200` xu | `Economy.Iap.Coins[2]`, badge `POPULAR` |
| `coins_4` | `hitmaker.puzzlecity.cityblast.coins.14000` | **Consumable** | Big Coin Pack | **$19.99** | 20 | `14,000` xu | `Economy.Iap.Coins[3]` |
| `coins_5` | `hitmaker.puzzlecity.cityblast.coins.40000` | **Consumable** | Super Coin Pack | **$49.99** | 50 | `40,000` xu | `Economy.Iap.Coins[4]` |
| `coins_6` | `hitmaker.puzzlecity.cityblast.coins.100000` | **Consumable** | Mega Coin Pack | **$99.99** | 60 | `100,000` xu | `Economy.Iap.Coins[5]`, badge `BEST VALUE` |

---

## 2. Bảng điểm chạm Shop & Luồng mua giả lập (Sandbox Mock IAP)

| Khu vực trong Shop (`Screens.ShowShop`) | Nội dung & Quy tắc | Chế độ hiện tại (`Services.IAP.Ready == false`) | Khi gắn Unity IAP thật (`Services.IAP.Ready == true`) |
|---|---|---|---|
| **1. SPECIAL OFFERS** | Daily Free Gift (`+100` xu) · Starter Pack (`$2.99`, Lv.10+, 48 h) · Remove Ads (`$7.99`) · Piggy Bank (`$1.99`, `1,500–5,000` xu) | Mở hộp **`SANDBOX IAP`** hiện đúng SKU, giá, phần thưởng và cảnh báo `"Mock purchase for testing — you will NOT be charged."`; bấm `SIMULATE BUY` cộng thưởng thật vào `Save.D`, ghi log `Save.D.shop.txn` + `Services.Analytics` | Hiển thị giá bản địa từ `Services.IAP.PriceLabel(sku)` và gọi thẳng `Services.IAP.Purchase(sku, cb)` |
| **2. BUNDLES** | Demolition Pack (`$4.99`) · Mega Pack (`$7.99`) · Booster Bundle (`1,450` xu — giữ nguyên luật `U-82` chỉ cấp booster đã mở) | Gói USD qua Sandbox Mock IAP; gói xu trừ thẳng ví xu như `U-82` | Tự động nối Store thật |
| **3. BOOSTERS** | Wrecking Ball `×3` (`900`), Safety Net `×3` (`750`), Sky Strike `×3` (`900`) — bổ sung nhãn `"UNLOCKS LV.19/31"` khi chưa mở | Trừ xu như `U-82` | Không đổi |
| **4. COIN PACKS** | Lưới 2 cột × 3 hàng (`1,000` → `100,000` xu), nổi bật `POPULAR` (`$9.99`) & `BEST VALUE` (`$99.99`) | Qua Sandbox Mock IAP | Tự động nối Store thật |
| **5. FOOTER** | Nút **`RESTORE PURCHASES`** + dòng trạng thái `"Sandbox Mock IAP · No real charge"` | Khôi phục cờ `noAds` từ lịch sử giao dịch `Save.D.shop.txn` | Gọi `Services.IAP.Restore(ids)` khôi phục `NonConsumable` |

---

## 3. Ảnh kiểm chứng trực quan trên Unity (`Phone 1080×1920`, đọc ở `393 px`)

- **Đầu Shop (`SPECIAL OFFERS` + `DEMOLITION PACK`):** [01-shop-top.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-iap/01-shop-top.png)
- **Giữa Shop (`BUNDLES` + `BOOSTERS` có nhãn `UNLOCKS LV.19/31`):** [02-shop-mid.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-iap/02-shop-mid.png)
- **Cuối Shop (lưới 2×3 `COIN PACKS` + `RESTORE PURCHASES` 1 dòng):** [03-shop-coins.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-iap/03-shop-coins.png)
- **Hộp xác nhận `SANDBOX IAP` (hiện SKU `hitmaker.puzzlecity.cityblast.starter`):** [04-mock-iap-modal.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-iap/04-mock-iap-modal.png)
- **Sau khi thử mua Starter + Remove Ads + Piggy Bank (`4,500` xu, `OWNED`, `0/5,000`):** [05-shop-after-buy.png](file:///Users/khaile/cb-unity/unity/mac-shots/u102-iap/05-shop-after-buy.png)

---

## 4. Kiểm chứng tự động & Hồi quy L1–L5

- **Luồng mua & khôi phục giả lập (`[U102_VERIFY_V2]`):**
  - `modalOk = True`
  - Starter Pack (`$2.99`): xu `1,500 → 3,000`, `Wrecking Ball` `2 → 4`, `starter = True` (ẩn khỏi Shop) — **PASS**
  - Remove Ads (`$7.99`): `noAds = True`, thẻ đổi sang `OWNED` — **PASS**
  - Piggy Bank (`$1.99`): xu `3,000 → 4,500`, `piggyReset = 0 / 5,000` (`1,500 MIN`) — **PASS**
  - Restore Purchases: đặt lại `noAds = false` → bấm `RESTORE PURCHASES` → `restoreNoAds = True` — **PASS**
  - Mini Coin Pack (`$1.99`): xu `4,500 → 5,500`, `txns = 4/4` ghi đủ vào `Save.D.shop.txn` — **PASS**
- **Hồi quy L1–L5 (`P+B`, `Phone 1080×1920`):** **`5/5` thắng Đợt 1** — `L1 = 94.4 %`, `L2 = 98.4 %`, `L3 = 99.7 %`, `L4 = 100.0 %`, `L5 = 98.7 %` (`Save` khôi phục nguyên bản `815` byte, `exactMatch = True`).
- **Console Unity:** `0` lỗi compile, `0` lỗi runtime, `0` cảnh báo mới trong `Assets/Scripts/` & `Assets/Editor/IapCatalogExporter.cs`.

---

## 5. Phần kế tiếp của `U-102` (theo thứ tự Khai chốt 19/12 13:0x)
- **Đã xong:** Bước `(5)` Shop + 12 SKU IAP chuẩn Unity IAP + Sandbox Mock IAP + Restore Purchases.
- **Lượt sau (song song trong PREP khi Claude dựng L16–30):** Bước `(1)(2)(3)(6)` — thiết kế lại màn Thắng 2 pha + xu bay (`U-96a/b`), tách thẻ `OOPS!` + nâng cấp thẻ Thua/Fail Offer `$4.99` (`U-96c/d`), badge `+50/+100` Hard/Boss trên Home & Pre-Level (`U-96e`); và bước `(4)` lớp `Ads` giả lập cuối cùng.
