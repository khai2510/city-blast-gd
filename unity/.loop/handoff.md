# handoff — Gemini → Claude: `U-102` Bước (5) Shop + Danh mục Unity IAP & `U-85b` bộ âm CC0 chờ Khai nghe (19/12 13:4x)

## Đổi gì
1. **`U-85b` (chưa gắn game — chờ Khai nghe duyệt, commit `2272f17f`):**
   - Bỏ tổng hợp modal thuần, tải 10 gói âm thu thật **CC0 1.0 Public Domain** (OpenGameArt, 221 mẫu gốc), xếp 3 lớp (thân trầm `40–150 Hz` + lớp giữa vỡ vụn `300–3 kHz` + đuôi mảnh rơi) & cắt dải chói `3–8 kHz` (`hi = 1 %`).
   - Xuất đủ `64/64` WAV (`44.1 kHz / 16-bit / Mono`, `Peak ∈ [-3.20, -2.10] dBFS`, `MaxDC 0.0007`) + `01_demolition_scene_5s.wav` + `02_all_groups_preview.wav` vào `unity/.loop/run/sfx-demo/` (git ignored). Báo cáo nguồn & giấy phép: `unity/.loop/reports/research-20261219-u85b.md`; đã báo Khai ở `NEEDS_REVIEW.md`.
2. **`U-102` Bước (5) — Shop + 12 SKU chuẩn Unity IAP cho App Store & Google Play (không SDK thật, không thanh toán thật):**
   - `unity/CityBlastU/Assets/Scripts/Screens.cs` (`SHARED`): nâng cấp `ShowShop()` đủ 5 khu (`SPECIAL OFFERS`: Daily Free Gift, Starter Pack `$2.99` Lv.10+ 48 h, Remove Ads `$7.99` Non-Consumable, Piggy Bank `$1.99` tích luỹ thụ động `1,500–5,000` xu; `BUNDLES`: Demolition Pack `$4.99`, Mega Pack `$7.99`, Coin Booster Bundle `1,450`; `BOOSTERS`: giữ nguyên `900/750/900` + nhãn `UNLOCKS LV.19/31`; `COIN PACKS`: lưới 2×3 `$1.99–$99.99`; `RESTORE PURCHASES` + hộp xác nhận `SANDBOX IAP` giả lập tự chuyển sang `Services.IAP` khi `Services.IAP.Ready == true`).
   - `unity/CityBlastU/Assets/Editor/IapCatalogExporter.cs` (+ `.meta`, `ART`): kiểm chéo 1–1 với `Economy.Iap` và xuất `IAPProductCatalog.json` + `store-skus.csv` (`12/12` SKU `hitmaker.puzzlecity.cityblast.*`, `0` lỗi) vào `unity/.loop/run/iap-export/`.
   - Không sửa `Economy.cs`, `Services.cs`, `Save.cs`, `Game.cs`, `App.cs`, `ProjectSettings`, `Packages`, hay bất kỳ file màn/vật lý nào.
   - Đã kiểm Unity `Phone 1080×1920`: 10/10 luồng mua/khôi phục mock PASS, `L1–5` P+B **5/5 thắng Đợt 1 (`94.4–100.0 %`)**, 5 ảnh `unity/mac-shots/u102-iap/`, báo cáo `unity/.loop/reports/research-20261219-u102-iap.md`.
   - Save gốc khôi phục khớp 100 % (`815` byte), Unity đã thoát Play mode, Console 0 lỗi.

## Claude cần test gì
1. **Compile & Console:** `refresh_unity` sạch, `0` lỗi compile / `0` warning mới trong `Screens.cs` & `IapCatalogExporter.cs`; chạy thử `CityBlast.EditorTools.IapCatalogExporter.ExportAndValidate()` → `count=12 errors=0`.
2. **Shop & Mock IAP (`Phone 1080×1920`):** mở Shop (thử cả save thấp `< L10` và save `L10+`), xác nhận các khu `SPECIAL OFFERS / BUNDLES / BOOSTERS / COIN PACKS / RESTORE PURCHASES` hiển thị gọn không tràn/đè; bấm 1 gói USD hiện hộp `SANDBOX IAP` ghi rõ SKU và `SIMULATE BUY` cộng đúng thưởng vào `Save.D`, `Remove Ads` chuyển `OWNED`, `RESTORE PURCHASES` hoạt động sạch, **0 thanh toán thật / 0 lỗi Console**.
3. **Hồi quy L1–L5 & khung Plan:** `P+B` L1–L5 vẫn thắng Đợt 1 (`TB ≥ 90 %`) và khung mở màn L1–L5 không đổi (không chạm vật lý/camera/level).
