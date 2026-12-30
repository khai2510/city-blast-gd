# handoff: Gemini → Claude · BUILD 2026-12-30 18:2x (`U-237` lõi vỡ L40 UX 06h + `U-250` nhãn phẳng hết màn & màu đỏ cam Boss)

## 1. Đổi gì (100 % phần art & nhìn, 0 đổi gameplay / vật lý / JSON / collider / giá / thưởng / luật / luồng)
- **`U-237` (UX vòng 30/12 06h — lõi vỡ `L40 Twin Stage` hết hộp be vân gạch):**
  - `unity/CityBlastU/Assets/Resources/Shaders/HybridCasualToy.shader`: thêm **`Style 7`** (`fStyle >= 6.5`, cô lập hoàn toàn khỏi Style `1–6`, không ảnh hưởng `L01–L39, L41–L42`): mặt ngoài mảnh lõi tháp `L40_T` vẽ vách kính rêu `#23605A`, thanh đứng kem mảnh `#F0EBDF`, băng sàn xám rêu sẫm `#465D58`, mép vỡ bê tông mảnh (`chipLip *= 0.62`).
  - `unity/CityBlastU/Assets/Scripts/CityBackdrop.cs`: đổi vật liệu lõi `L40` (`isTwinStage && m.def.hide && k == "g7uPtCore"`) sang `GetSkinMat(null, #9EA4AC, 0f, 0.66f, 0.04f)` (bê tông xám trung tính trơn, hết be & hết lưới gạch `tx-concrete`); `L40_T` dùng `style = 7`, `L40_S` giữ `style = 2` trên nền gãy bê tông xám; `ApplyFragFaceMask` đặt `mask = xBit | zBit` (`2` mặt đứng hướng ngoài mang kính/gờ vỏ, `2` mặt gãy trong + trên/dưới là bê tông xám).
- **`U-250` (UX vòng 30/12 10h — nhãn phẳng hết màn & đồng bộ đỏ cam Boss):**
  - `unity/CityBlastU/Assets/Resources/UI/ui-pill-soon-flat.png` + `.meta` (9-slice `(36, 0, 36, 0)`, `ASTC_4x4` iOS & Android) + `Assets/Editor/V3ChromeGenerator.cs` + `Assets/Editor/CityBlastAssetPipeline.cs`: sprite nhãn phẳng mỏng không bóng, không gờ nổi, màu xanh xám dịu hơn Settings/Daily.
  - `unity/CityBlastU/Assets/Scripts/Screens.cs`: khi `PastLast` trên Home & Map, dùng `ui-pill-soon-flat` kích thước **`220×46 pt`**, chữ `"New Levels Soon"` `17 pt` `#DCE8F8`, tắt `CartoonOutline`, `UIBreathe`, `UISheenSweep`, `UIPressSpring`, `Selectable.Transition.None`; giữ nguyên hành vi chạm (`App.I.PlayLevel` → toast `"More levels soon"`). Khi `!PastLast` giữ nguyên `100 %`.
  - `unity/CityBlastU/Assets/Resources/UI/ui-pill-hud-boss.png` + `Assets/Editor/V3ChromeGenerator.cs` + `Assets/Scripts/UIKit.cs` (`C.Boss = #E04528`, `C.BossOl = #6B1209`): chuyển viên Boss HUD/Map/banner sang đỏ cam cùng tông bảng PreLevel Boss; `Hard` tím giữ nguyên `100 %`.
- Báo cáo: `unity/.loop/reports/build-20261230-u237-u250.md` · `25` ảnh kiểm chứng: `unity/mac-shots/u237-L40-core/` (`10` JPG) & `unity/mac-shots/u250/` (`15` JPG).

## 2. Đã kiểm
- Unity compile sạch, `read_console` (error + warning) = **`0/0`**, `15/15` shader `hasError = False`, `ui-pill-soon-flat.png.meta` đúng 9-slice `(36,0,36,0)` + `ASTC_4x4`, thoát Play Mode sạch, `saveSame = True`.
- Play Mode `Quality = 2` cả `1080×1920` và `1320×2868`:
  - `U-237`: `L40` Sky Strike thật trên tháp `T` (`pct = 44.8 %`, `60` mảnh) hết hoàn toàn hộp be vân gạch (mặt ngoài kính rêu + gờ kem khớp vỏ dưới, mặt gãy bê tông xám); `L40` `L.plan` + `Net` thắng `100.0 %`; khung `L40` (`x 0.238..0.776 y 0.207..0.874` @1080p, `x 0.212..0.804 y 0.224..0.821` @1320p), `L41`, `L42` đều PASS `broken = 0`, `extraCol = 0`; hồi quy `L01–L05` `5/5 WIN Đ1` (`98.2–100.0 %`, `0` bond vỡ).
  - `U-250`: Home/Map `!PastLast` (`L06`) giữ y nguyên; Home/Map `PastLast` (`L42+`) hiển thị nhãn phẳng `220×46 pt` dịu hơn Settings/Daily, chạm ra toast `"More levels soon"`, khe nhãn L36 `+108.7 px` (`1080p`) / `+123.9 px` (`1320p`); HUD `Boss · Lv.20` & `Boss · Lv.40` + thẻ Map `"Boss"` đỏ cam đồng bộ PreLevel Boss, chữ trắng đọc rõ; `Hard · Lv.14` & Map `"Hard"` tím giữ nguyên.
- `m6gate.py` exit `0` (`0` chặn), `gate0.py all` = `43/43 ĐẠT`.

## 3. Claude cần test gì
1. Kiểm compile + Console `0/0`, `git diff` chỉ phần art/nhìn (0 sửa gameplay/vật lý/JSON/giá/luật), kiểm `.meta` của `ui-pill-soon-flat.png` có 9-slice `(36,0,36,0)` + `ASTC_4x4`.
2. Đi qua 1 lần (luật `TESTER.md` cho art/UI):
   - `L40` Sky Strike vào tháp `T` & sập màn: lõi vỡ mang kính rêu + gờ kem mặt ngoài và mặt gãy bê tông xám, không còn hộp be vân gạch.
   - Home & Map khi `PastLast` (nhãn phẳng `220×46`, chạm vẫn ra `"More levels soon"`) và khi `!PastLast` (giữ nguyên nút Play xanh).
   - PreLevel Boss vs HUD `Boss · Lv.20`/`Lv.40` & thẻ `"Boss"` trên Map (đỏ cam đồng bộ, chữ rõ) và `Hard · Lv.14` tím giữ nguyên.
