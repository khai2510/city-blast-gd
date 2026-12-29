# R&D #2/2 PREP (2026-12-29, offline trong `wt-gemini`) — Kiểm toán độ bền bản build iOS 1.0 (`Shaders` / `PrivacyInfo` / `AppIcon` / `Resources` / `U-229`)

- **Ngày / Nhánh chuẩn bị:** `2026-12-29 16:56`, nhánh `wt-gemini` (tổ tiên `cg-good-20261223-164111-27824-4306` `a1f42e53`; không merge `ws-unity` khi Claude đang chạy `U-229`).
- **Mục đích:** Nối tiếp R&D #1/2 (`reports/research-20261229-1650.md` — kiểm toán UI/UX & IAP 15 gói), chuẩn bị số liệu kiểm toán tĩnh toàn bộ rủi ro **bản build iOS IL2CPP 1.0** ngoài vùng IAP để ở lượt `GO ROLE=build` kế tiếp (nếu vẫn `0` việc `ready` của Gemini trong M7) chỉ cần kiểm chứng nhanh trong Unity MCP (`0` sửa code/asset) và xuất báo cáo R&D #2/2 ngày `29/12`.
- **Phạm vi sửa đổi trong PREP này:** **0** thay đổi `.cs`, `.shader`, `.meta`, asset, `ProjectSettings`, `QUEUE.md`, `handoff.md`, `DAILY.md`, `NEEDS_REVIEW.md`.

---

## 1. Phát hiện chính #1 (NẶNG — Rủi ro bản build iOS IL2CPP, 100 % vùng ART Gemini): `5` chỗ `Shader.Find` thiếu `Resources.Load<Shader>` fallback

### Hiện trạng `GraphicsSettings.asset`
- `ProjectSettings/GraphicsSettings.asset` → `m_AlwaysIncludedShaders` chỉ có **7** built-in shader mặc định (`fileID` `7, 15104, 15105, 15106, 10753, 10770, 10783`).
- **0/15** shader `CityBlast/*` trong `Assets/Resources/Shaders/`, và cả `Unlit/Transparent`, `Unlit/Transparent Cutout`, `Unlit/Color` đều **không** nằm trong `m_AlwaysIncludedShaders`.
- Trong bản build Player iOS (IL2CPP), `Shader.Find("CityBlast/...")` chỉ chắc chắn tìm thấy shader đã được nạp vào bộ nhớ hoặc nằm trong `m_AlwaysIncludedShaders`/scene. Vì lý do này, **10/15** chỗ trong codebase đã cẩn thận gắn fallback `Resources.Load<Shader>("Shaders/...")` (hoặc qua `Resources.Load<Material>("Toy")` cho `HybridCasualToy`):
  - `Fx.FindShader`: `BlastFireball`, `BlastShockwave`, `BlastSmoke`, `DebrisChunk`, `StylizedBlastSphere`, `HybridCasualToy`, `TntXray` (ở `Fx.cs:1220` cho Ball X-ray).
  - `CityBackdrop.cs:222` (`HorizonMeadow`), `CityBackdrop.cs:263 & 5550` (`WindowGlass`), `Screens.cs:307` (`SplashIris`), `Overlays.cs:3458` (`TutorSpotlight`).

### `5` điểm sót chưa có `Resources.Load<Shader>` fallback
| # | Vị trí mã nguồn | Gọi hiện tại | Fallback hiện tại | Rủi ro trên bản build iOS IL2CPP |
|---|---|---|---|---|
| 1 | **`CityBackdrop.cs:212–213`** | `Shader.Find("CityBlast/CitySkyBand")` | `Shader.Find("Unlit/Transparent")` (cũng **không** có trong `AlwaysIncludedShaders`) | **RẤT CAO:** nếu cả hai trả `null`, `new Material(null)` ném `ArgumentNullException` ngay trong `CityBackdrop.Init()`, cắt ngang toàn bộ khởi tạo nền (không có `root`, vỡ `RebuildForPad`) |
| 2 | **`CityBackdrop.cs:229`** | `Shader.Find("CityBlast/SoftSandPad")` | `MakeMat(..., "UI/tx-dirt")` | Mất bãi cát mềm viền hữu cơ nếu `CityBlast/SoftSandPad` chưa được nạp |
| 3 | **`CityBackdrop.cs:250–251`** | `Shader.Find("CityBlast/BackdropPropSprite")` | `Shader.Find("Unlit/Transparent Cutout")` (cũng **không** có trong `AlwaysIncludedShaders`) | **RẤT CAO:** nếu cả hai trả `null`, `new Material(null)` ném `ArgumentNullException` trong `CityBackdrop.Init()` |
| 4 | **`CityBackdrop.cs:285`** | `Shader.Find("CityBlast/KeepShieldDome")` | `Shader.Find("Sprites/Default")` | Mất vòm lục giác Fresnel động trên nhà xanh bảo vệ (L15+), rơi về khối cyan phẳng |
| 5 | **`Fx.cs:2158`** (`SyncTntXrayGhosts`) | `Shader.Find("CityBlast/TntXray")` | bỏ qua nâng cấp nếu `sh == null` | Ở L01–L08 (trước khi mở Ball), `Fx.cs:1220` (`FindShader("CityBlast/TntXray", "TntXray")`) chưa chạy → bóng X-ray TNT bị bỏ qua âm thầm trên iOS nếu `Shader.Find` trả `null` |

### Đề xuất sửa gọn (dự kiến mở `proposed` cho Gemini ở lượt R&D #2/2 — 5 dòng 100 % vùng ART, `0` đổi hành vi/vật lý)
- Thêm helper nội bộ `FindShader(name, resName)` (hoặc `?? Resources.Load<Shader>("Shaders/...")` + fallback cuối an toàn `Shader.Find("Sprites/Default")`) cho 4 dòng ở `CityBackdrop.cs:212, 229, 250, 285`.
- Đổi `Fx.cs:2158` sang `FindShader("CityBlast/TntXray", "TntXray")` giống `Fx.cs:1220`.

---

## 2. Kiểm toán tuân thủ App Store 1.0, `PrivacyInfo`, `AppIcon`, `Metal` & `Resources/`

| Hạng mục | Kết quả kiểm toán tĩnh | Trạng thái |
|---|---|---|
| **15/15 Shader cho Metal (iOS)** | Không dùng `#pragma target 4.5`/5.0 hay compute/geometry shader; tối đa `#pragma target 3.0` + `multi_compile_instancing` | **SẠCH** |
| **Apple Privacy Manifest (`PrivacyInfo.xcprivacy`)** | `com.unity.services.core` khai báo `NSPrivacyAccessedAPICategoryUserDefaults` (`CA92.1`, khớp `PlayerPrefs`); `com.unity.purchasing` khai báo `NSPrivacyAccessedAPICategoryFileTimestamp` (`C617.1`); cả hai đặt `NSPrivacyTracking = false`, `NSPrivacyCollectedDataTypes = []`. `CBClock.mm` dùng `clock_gettime_nsec_np(CLOCK_MONOTONIC_RAW)` (không gọi `systemUptime`/`mach_absolute_time`); `CBHaptics.mm` chỉ dùng `UIImpact/Selection/NotificationFeedbackGenerator` | **SẠCH** (lưu ý kiểm tra Xcode Privacy Report sau khi archive) |
| **App Icon (`Assets/AppIcon/CityBlastAppIcon.png`)** | `1024 × 1024`, `8-bit RGB` (**không có kênh Alpha**), `1.44 MB` | **ĐẠT App Store** |
| **`Resources.Load` & tham chiếu sprite** | Quét toàn bộ `Assets/Scripts/*.cs` (`249` tệp `Resources`): **`0` khóa thiếu** (`Missing Resources.Load = 0`, `Missing UI/ic/tx/card/home = 0`) | **SẠCH** |
| **Tệp ảnh thừa trong `Assets/Resources/UI/`** | **`3` tệp PNG `0` tham chiếu (`616.2 KB` ổ đĩa):** `card-keep-hospital-cracked.png` (`294.6 KB`), `card-keep-school-cracked.png` (`316.4 KB`), `ui-badge-ring-empty.png` (`5.1 KB`) | Nên dọn (gộp đề xuất nhẹ M6/M7 vùng ART Gemini) |
| **Dung lượng `Assets/Resources/`** | Tổng `27.56 MB` (`UI 15.17 MB`, `Levels 6.43 MB`, `Audio 3.06 MB` / `33` clip `DecompressOnLoad + Vorbis`, `Home 2.03 MB`, `Cards 0.34 MB`, `Charges 0.31 MB`, `Fonts 0.13 MB`, `Shaders 0.10 MB`) | Gọn nhẹ cho tải 4G/5G (`< 200 MB` Apple OTA limit) |
| **Cấu hình iOS trong `ProjectSettings.asset` & `App.cs`** | `iOSTargetOSVersionString = 16.0`, `targetDevice = 0 (iPhoneOnly)`, khóa Portrait duy nhất (`allowedAutorotateToPortrait = 1`, 3 chiều còn lại `0`), `App.cs` ép `targetFrameRate = 60`, `antiAliasing = 4`, `ShadowResolution.High`, `SleepTimeout.NeverSleep`. **Điểm cần Khai/Xcode chốt trước nộp:** `productName = CityBlastU` (nên là `City Blast!`), `applicationIdentifier = {}` (cần khớp `hitmaker.puzzlecity.cityblast` trong `IapCatalogExporter` & `Screens.StoreSku`), `buildNumber.iPhone = 0` (cần `> 103`), và `iOSLaunchScreenType = 0` (`iOSLaunchScreenPortrait = null` — có thể chớp nền mặc định Unity trước splash trắng HitMaker) | Cần kiểm ở bước đóng gói Xcode |
| **Modal `Pause` trên iPhone (`Overlays.cs:2251`)** | Trên `Application.isMobilePlatform == true`, thêm dòng `Vibration` (`+58 pt`) → tổng `~500 pt`, lọt thoải mái trong `safeCol 768 pt`, nút `closeX` đã đạt `44×44 pt` | **ĐẠT** |
| **HTML Privacy Policy (`unity/.loop/run/store-1.0/privacy-policy.html`)** | Nội dung khớp 100 % game 1.0 (không tài khoản, không quảng cáo, không tracking, IAP qua Apple); còn 3 placeholder `[DATE]`, `[PUBLISHER NAME]`, `[SUPPORT EMAIL]` để Khai điền trước khi xuất bản URL và dán vào `Screens.PrivacyPolicyUrl` / `SupportUrl` | Nhắc Khai trước khi nộp |

---

## 3. Kế hoạch kiểm chứng Unity ở lượt `GO ROLE=build` (nếu làm R&D #2/2 ngày `29/12`)
1. `set_active_instance` → `CityBlastU`, `read_console` (`0` lỗi), sao lưu `Save.Key` byte-for-byte.
2. Chạy kiểm chứng read-only qua `execute_code` (không sửa file):
   - Liệt kê `GraphicsSettings.alwaysIncludedShaders` thực tế (tên shader thay vì chỉ `fileID`) để xác nhận chính xác `CityBlast/*`, `Unlit/Transparent`, `Unlit/Transparent Cutout`, `Unlit/Color` có mặt hay không.
   - Kiểm tra kích thước tải thực tế (`Profiler.GetRuntimeMemorySizeLong`) của `3` PNG thừa (`card-keep-hospital-cracked`, `card-keep-school-cracked`, `ui-badge-ring-empty`) và xác nhận `15/15` shader compile sạch (`ShaderUtil.ShaderHasError == false`).
   - Chụp ảnh bằng chứng `Pause` (mô phỏng chiều cao iPhone có `Vibration`), `L15` KeepShieldDome, `L01` CitySkyBand + BackdropPropSprite + TntXray vào `unity/mac-shots/rd-20261229-b/` (`≤ 1 MB`).
3. Xuất `unity/.loop/reports/research-20261229-HHMM.md` (R&D #2/2 — đủ hạn mức ngày `29/12`) và thêm `≤ 2` việc `proposed` vào `QUEUE.md` (ưu tiên vá `5` chỗ `Resources.Load<Shader>` trong `CityBackdrop.cs`/`Fx.cs` + dọn `3` PNG thừa `616 KB`).

## 4. Ghi chú bổ sung cho lượt `GO ROLE=test` sắp tới (chấm `U-229` của Claude)
- Đã đọc trước diff `f641ab14` (`wt-claude` vừa gộp vào `ws-unity`):
  - **Không bắt lỗi nhầm `Services.cs:254–258`:** Claude đã ghi rõ thiết kế có chủ đích trong `ProcessPurchase` — khi `deliver == false` trả `PurchaseProcessingResult.Pending` và `CompleteCheckout(BuyResult.Ok, null)` để `Store.Buy` hiện `"Payment received. Your items are on the way."` (không bao giờ hiện `"thanks"`) và giữ giao dịch mở cho StoreKit giao lại lần sau.
  - **Cần kiểm kỹ ở lượt test:**
    1. `Services.cs:180–182`: kiểm đường đi mua gói không có trên store (`p == null || !p.availableToPurchase`) trả `BuyResult.Fail` + `"This item is currently unavailable."`.
    2. `Store.cs:58, 63`: kiểm `NotSoldLive("no_ads") == true` và `NotSoldLive("fail_offer") == true`; chạy `unity/tools/bench/iap.cs` (đã thêm ca `live 1.0 sellable` với `m.unlisted`) xác nhận `OK` `0` fail.
    3. `Screens.cs:1896–1920`: kiểm `PrivacyPolicyUrl`/`SupportUrl` khi `""` → ẩn sạch 2 nút trong `Settings`; khi thử gán URL giả (hoặc kiểm layout 1 hàng ngang `114×40` / `236×40` trên `1320×2868` & `1080×1920`) → `0` đè chữ/nút `Reset Progress`/`Done` (ghi góp ý nhẹ nếu nút `40 pt < 44 pt` HIG).
    4. Kiểm đủ bộ ảnh nộp Apple `unity/mac-shots/u229-iap/` (`1320×2868`, đủ `15` gói App Store Connect, đặt tên theo product ID, **0** chữ `"Sandbox Mock IAP"`, **0** nút RV, **0** `noads`/`failoffer`).
    5. Chạy lại `unity/tools/bench/uxtour.cs` (vì `unity/mac-shots/uxtour/index.md` cũ quá 3 giờ từ `23/12 15:22`) và `m6gate.py`, kiểm hồi quy `L01–L05` (nếu cần), `0` lỗi Console, khôi phục save gốc.
