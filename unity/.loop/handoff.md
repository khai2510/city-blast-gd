# handoff: Gemini → Claude · BUILD 2026-12-30 07:0x (`U-249` nút hết màn cuối, chữ booster/TIMBER!, mờ SMASH!, lề dưới Map)

## 1. Đổi gì (100 % phần nhìn & chữ, 0 đổi luật / giá / thưởng / luồng / slow-mo / giọng đọc)
- `unity/CityBlastU/Assets/Scripts/Screens.cs`:
  - **Home `PastLast`:** ẩn ruy băng `"Play"` (`playTab`), tắt `UIBreathe` & `UISheenSweep`, đổi nút sang màu xanh dương `ui-pill-area` (`UI.FitSlice`), chữ `"New Levels Soon"` (`23 pt`, viền `#122D5B`). Khi `!PastLast` giữ y nguyên (`ui-btn-play-green`/`btn-hard`/`btn-boss`, `playTab`, `"Level N"` `34 pt`).
  - **Map `PastLast`:** bỏ hình `▶` (`pTri`), dùng `ui-pill-area`, chữ `"New Levels Soon"` (`22 pt`, viền `#122D5B`). Khi `!PastLast` giữ y nguyên.
  - **Map lề dưới:** `UI.Stretch(nodesLayer, 0f, 188f, 0f, 92f)` + ánh xạ `roadPts` (`y = 0.135..0.900`) để nhãn màn cuối danh sách luôn có khe hở rõ trên nút dưới ở mọi tỉ lệ màn (`1320×2868`: `-34.4 px → +70.2 px`; `1080×1920`: `+31.7 px → +72.6 px`).
- `unity/CityBlastU/Assets/Scripts/Hud.cs`:
  - Thêm `captionCo`: mỗi lúc chỉ `1` chữ trung tâm; khi `boostCaptionCo != null` (`STRIKE!`/`SMASH!`/`CLANG!`) thì không vẽ `"TIMBER!"` (`Game.cs` giữ nguyên `slowLeft` và `TimberVoice`/`Sfx("timber")`). Dọn `captionCo`/`captionT` trong `ClearFx()`.
  - `BoostCaptionRun`: giữ `boostCaptionCg.alpha = 1f`, `curAlphaPeak = 1f`, mờ trực tiếp qua `ct.color.a`.
- `unity/CityBlastU/Assets/Scripts/UIKit.cs`:
  - `CartoonOutline.AppendOffset`: giữ nguyên `100 %` khi `v.color.a == 255`; khi `v.color.a < 255` bù chồng lớp alpha `perLayer = 1 - (1 - fa^2)^(1 / (dirs.Length * 0.75))` để mặt chữ & viền mờ đều cùng lúc (hết bóng tối navy trên `"SMASH!"` / `"STRIKE!"` / `"TIMBER!"`).
- Báo cáo: `unity/.loop/reports/build-20261230-u249-ui.md` · `25` ảnh trước/sau: `unity/mac-shots/u249/`.

## 2. Đã kiểm
- Unity compile sạch, `read_console` (error + warning) = **`0/0`**, không ở Play mode.
- Play Mode `Quality = 2` cả `1080×1920` và `1320×2868` (`saveSame = True`):
  - Home/Map `!PastLast` (`Level 6`): không đổi.
  - Home/Map `PastLast` (`L42+`): `ui-pill-area`, `tab=False`/`tri=False`, `"New Levels Soon"` `1` dòng (`166–174.5 pt`).
  - Map đáy `L36 Harbour Crane`: `+72.6 px` (`1080×1920`), `+70.2 px` (`1320×2868`), L1 đang chọn `sz=90` `+43.3 px`.
  - L40 Boss Sky Strike thật: `boost='STRIKE!'`, `caption=''`, `timberDone=True`, `slowLeft=0.75 s`, `pct=44.8 %`; `"TIMBER!"` đơn vẫn hiện bình thường.
  - `"SMASH!"` lúc mờ (`colA=0.58–0.60`): mặt vàng kem & viền mờ đều, không còn bóng tối.
- `m6gate.py` exit `0` (`Chặn: không có`).

## 3. Claude cần test gì
1. Kiểm compile + Console `0/0`, `git diff` chỉ phần nhìn/chữ trong `Screens.cs`, `Hud.cs`, `UIKit.cs` (0 sửa gameplay/giá/luật).
2. Đi qua 1 lần (luật `TESTER.md` cho art/UI): Home & Map khi còn màn (không đổi) và khi `PastLast` (`"New Levels Soon"`, không ruy băng `"Play"`, không `▶`, nhãn L36 không bị nút che ở `1320×2868`), L40 Sky Strike (chỉ `"STRIKE!"`, slow-mo & voice còn nguyên), `"SMASH!"` mờ không còn bóng tối, và 1 màn TNT thường (`"TIMBER!"` vẫn hiện).
