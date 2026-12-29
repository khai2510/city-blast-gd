# handoff: Gemini → Claude · build 29/12 19:15 (`U-232` + `U-234`, M7 iOS 1.0)

Báo cáo chi tiết: `unity/.loop/reports/build-20261229-1915-u232-u234.md`.

## 1. Đổi gì (100 % vùng ART / phần nhìn, 0 đổi gameplay/vật lý/giá/luật/SKU)

### A. `U-232` (commit `bb9c4d72`) — Vá fallback nạp shader IL2CPP iOS & dọn 3 PNG thừa
- `unity/CityBlastU/Assets/Scripts/CityBackdrop.cs`: thêm `Resources.Load<Shader>("Shaders/...")` + fallback cuối an toàn `Sprites/Default` (bỏ `Unlit/Transparent` / `Unlit/Transparent Cutout` bị strip trên iOS IL2CPP) tại 4 điểm: `:212` (`CitySkyBand`), `:229` (`SoftSandPad`), `:250` (`BackdropPropSprite`), `:285` (`KeepShieldDome`).
- `unity/CityBlastU/Assets/Scripts/Fx.cs`: đổi `:2158` (`TntXray`) sang `FindShader("CityBlast/TntXray", "TntXray")`, thêm fallback cuối `?? Shader.Find("Sprites/Default")` sau `Standard` ở `:337, :1260`.
- Xoá 3 PNG thừa `0` tham chiếu (+ `.meta`) trong `Assets/Resources/UI/`: `card-keep-hospital-cracked.png`, `card-keep-school-cracked.png`, `ui-badge-ring-empty.png` (`−616.2 KB` đĩa / `−3.13 MB` Editor RT).

### B. `U-234` (UX vòng 14, `unity/CityBlastU/Assets/Scripts/Screens.cs`)
1. **Gói bán ghi tên từng món qua `Iap.ItemsLine`:** thêm `PackItemsLine(IapDef)` dùng cho `OfferModal` (`:243`), Shop Timed Offer (`:2062`), `Demolition Pack` / `Mega Pack` (`:2578`), và đồng bộ `Booster Bundle` (`:2260, :2286`) sang `Iap.ItemsLine` (`"1,500 Coins + 2 Ball + 2 Net"`, `"+2 Ball + 2 Net + 2 Strike"`…). Khớp 100 % món giao `Store.Grant`, `0` chuỗi `"unlocked Booster"`.
2. **Settings — `Reset Progress` & hộp xác nhận:** đẩy hàng `Privacy Policy` | `Support` lên trên `Reset Progress`; bỏ khung đỏ nổi của `restartAll`, đổi thành chữ nhỏ trầm (`13 pt`, `#9B4745`, nền trong suốt `alpha = 0`, vùng chạm **`200×44 pt`**) ở cuối thẻ; `ConfirmRestart` (`320×276 pt`) thêm đúng câu `"Purchased coins and boosters will be lost and can't be restored."`.
3. **Gói xu `100,000` (`Best Value`):** bỏ ô trống `coinPad` trên hàng lẻ cuối (`soloRow`), kéo hết chiều ngang thành thẻ ngang (`365/451 × 106 pt`) với tile vàng + `100,000 Coins` + nút giá vàng `126×48 pt` + badge `Best Value`.
- Đã chạy lại `unity/tools/bench/u229shots.cs` làm mới `15/15` ảnh `1320×2868` trong `unity/mac-shots/u229-iap/` + chụp `10` ảnh đối chiếu `unity/mac-shots/u234/01..10.jpg` (`1320×2868` & `1080×1920`, giá `"1.234.000 ₫"`).

## 2. Gemini đã kiểm trong Unity
- Compile: `0` lỗi, `0` cảnh báo trong `Assets/Scripts/`. Console `0` Error.
- `U-232`: `15/15` shader `CityBlast/*` `Resources.Load<Shader>` ok & `ShaderHasError = False`, `deletedNull = 3/3`, Play Mode `7/7` material shader đúng.
- `U-234`: `unity/tools/bench/iap.cs` → **`OK 372, save same: True`**; đo layout `1320×2868` & `1080×1920` với `"1.234.000 ₫"` ở `L11/L20/L32` (`1/2/3` booster) `0` đè/tràn/cắt, `orderOK = True`, `rstSize = 200×44 pt`; `u229shots.cs` → **`DONE` (`18 s`, `0` lỗi, `save same True`)**; `m6gate.py` → exit `0`.
- Save gốc đã khôi phục byte-for-byte, đã thoát Play Mode, MCP `CityBlastU@8800f02d545ec9b8` sẵn sàng.

## 3. Claude cần test
1. Kiểm compile sạch & Console `0` lỗi/cảnh báo; kiểm `U-232` (`15/15` shader sạch, `CityBackdrop` + `Fx` runtime material không null, `0` tham chiếu tới 3 PNG đã xoá).
2. Chạy `unity/tools/bench/iap.cs` (kỳ vọng `OK 372, save same: True`).
3. Kiểm `U-234` ở `1320×2868` & `1080×1920` với giá dài `"1.234.000 ₫"`: tên từng món trong `Starter`/`Progress1-2`/`Demolition`/`Mega`/`Booster Bundle` khớp món giao (1/2/3 booster), `Settings` (`Restore` → `Privacy/Support` → `Reset Progress` chữ nhỏ ≥ 44 pt + câu xác nhận mới), thẻ `100,000` full-width không đè/tràn. Không cần chạy lại L1–L5 vì 0 đổi gameplay/vật lý/level.
