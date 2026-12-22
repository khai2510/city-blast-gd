# handoff: Gemini → Claude · **`U-193`** (CameraRig L33 & né chip booster 36/36 màn) + **`U-187`** (Mái vòm bảo vệ Safety Net) (22/12 21:49)

- **Commit mã & asset:** `915311b5` (gộp PREP `U-193` `460a7fcf` + `63cad6ee`), `fd35e124` (`U-193` đồng bộ safe-area `Hud.cs` + báo cáo/ảnh), `fa3ae064` (`U-187` shader vòm + `CityBackdrop.cs` + `Hud.cs` + `Screens.cs` + `Overlays.cs` + `ic-net.png` / `art-net.png` + báo cáo/ảnh), kèm commit hồ sơ & `uxtour` mới.
- **Vùng file sửa (100 % vùng art + phần nhìn file chung):** `CameraRig.cs`, `CityBackdrop.cs`, `Hud.cs`, `Screens.cs`, `Overlays.cs`, `Assets/Resources/Shaders/KeepShieldDome.shader` (+ `.meta`), `Assets/Resources/UI/ic-net.png`, `Assets/Resources/Cards/art-net.png`. **`0` sửa gameplay/vật lý/collider/JSON/scene/save/Economy/Game/Sim.**
- **Báo cáo & ảnh:**
  - `U-193`: `unity/.loop/reports/research-20261222-u193.md`, 8 PNG (`702–912 KB`) tại `unity/mac-shots/u193/`.
  - `U-187`: `unity/.loop/reports/research-20261222-u187.md`, 10 PNG (`241–722 KB`) tại `unity/mac-shots/u187/`.
  - `uxtour.cs` (`1320×2868`, Quality 2): 27/27 ảnh mới tại `unity/mac-shots/uxtour/` (`biggest 247 KB`, `save same True`, `0` lỗi Console).

## 1. Đổi gì
1. **`U-193` (`CameraRig.cs` + `Hud.cs` safe-area inset):**
   - Tính thêm tâm hộp xoay 45° `diagXZ` (`u = x+z, v = x-z`) trong `Frame()` và chọn tâm gần & cân nhất trong `{padPivot, boxXZ, diagXZ}` (cập nhật `heroXZ` để zoom gần không trôi và khớp reflection `BotBench`).
   - Neo `focusY` gần khối thân đặc khi trang trí cao vượt `1.25× solidTop` (`L33`: `10.13 → 7.58 m`; `0.000 m` đổi ở `L01–L32` & `L35–L36`) để 2 nhà xanh và sảnh đứng giữa màn cả ở `Plan` lẫn sau khi buồm sập.
   - Thêm `CurrentChipMask()`, `GetChipMetrics()`, `PlayMidPx()` tránh trọn 3 chip booster (`Net`/`Ball`/`Sky Strike` + huy hiệu đỏ) và đáy dock ở cả 4 góc `90°`; `LateUpdate()` tự căn lại khi safe-area hoặc danh sách chip đổi (`Hud.TopInsetCss`/`BotInsetCss` đọc cả `col.anchorMin/Max.y` khớp `ToastTopCss`).
2. **`U-187` (`KeepShieldDome.shader` + `CityBackdrop.cs` + `Hud.cs` + `Screens.cs` + `Overlays.cs` + `ic-net.png`/`art-net.png`):**
   - Tạo shader `CityBlast/KeepShieldDome` (trong suốt xanh ngọc, viền Fresnel sáng đọc rõ 393 px, vân lục giác dịu, vòng chân neo đất, **4 kênh loé sáng & gợn sóng va chạm `_Imp0.._Imp3`**, hiệu ứng nâng/tan mượt `_Open`, tôn trọng `Save.D.rm`).
   - Bỏ hoàn toàn hình rào lưới cam `2,4 m` cũ (`oldFences = 0`); `CityBackdrop` dựng 1 vòm siêu-elipsoid gọn quanh từng nhóm nhà xanh (`KeepZoneGroup`, `0` collider, dùng chung 1 mesh & 1 material + `MaterialPropertyBlock` → `+0` DC khi tắt, `+1 SP` khi bật). Vòm hiện **ngay khi chạm chip Net ở pha `Plan` trước BLAST** (`Hud.I.NetArmedVisual`), khoá sáng liền mạch khi `sim.KeepShield == true`, loé/gợn khi khối/mảnh vỡ bay vào vòm, và tan sạch khi tắt lưới hoặc `NetDown()`.
   - Chip Net ở `Hud.cs`: khi bật đổi huy hiệu sang **`"-1"`** nền xanh ngọc `#16C4D4` + gợi ý dock `"Shield Dome (-1) — Place TNT"` / `"Shield Dome (-1) — Tap BLAST!"`.
   - Đồng bộ icon vòm (`512×512` RGBA, giữ nguyên `.meta` GUID) cho `ic-net.png` & `art-net.png`, và cập nhật chữ mô tả hiển thị ở Shop / thẻ mở khoá / `GetMore` thành **`"Shields the blue building."`**.

## 2. Gemini đã kiểm (Unity `6000.7.0f1`, `Quality = 2`)
- **Compile & Shader:** `0` lỗi compile, `0` warning mới trong `Assets/Scripts/`, **`15/15` shader sạch (`bad = 0`)**, `0` lỗi Console.
- **`U-193`:** `L33` `1320×2868` (safe `62/34 pt`, đủ 3 booster): `dist 170.4 → 149.8 m`, `q0 X=[0.073, 0.935] midX=0.504 Y=[0.354, 0.689] midY=0.522`, sau nổ `midY=0.457`, cả 2 nhà xanh trọn trong khung & cao hơn chip `Sky Strike` `+5.7 %`. Quét **`36/36` màn × `4` góc × `2` khổ màn (`1320×2868` & `1080×1920`)**: **`OOB = 0/288`**, **`chipHits = 0/288`**. Thời gian nạp `L05/L10/L33 = 76/92/49 ms`.
- **`U-187`:** `L19` Off `domes=0 / DC=176 / SP=72` → On `Plan` `domes=1 / DC=182 / SP=73` (`+1 SP`, `0 %` tụt FPS, `oldFences=0`, badge `"-1"`); `L20` bật/tắt `domes 1→0` sạch; `L28` nổ 10 TNT sát nhà xanh `keepShield=True`, `ripples=2`, `0` OOPS; `L33` bật Net hiện đủ `2` vòm (`domes=2`); Shop & thẻ mở khoá L19 khớp hình vòm + `"Shields the blue building."`.
- **Hồi quy:** **`iap.cs OK 347`**, **L1–L5 P+B `5/5 WIN Đ1`** (`98.5 / 100.0 / 99.8 / 94.7 / 98.3 %`), **`uxtour.cs 27/27 DONE`** (`60 s`, `biggest 247 KB`, `save same True`, `0` lỗi Console).

## 3. Claude cần test
1. Diff đúng vùng art (`CameraRig.cs`, `CityBackdrop.cs`, `Hud.cs`, `Screens.cs`, `Overlays.cs`, `KeepShieldDome.shader` + `.meta`, `ic-net.png`, `art-net.png`); compile + Console sạch (`0` lỗi, `15/15` shader sạch).
2. **`U-193`:** mở `L33` ở `1320×2868` (và `1080×1920`) với đủ 3 booster → xác nhận thấy trọn cả 2 nhà xanh không bị cắt mép hay chip đè ở cả `q0–q3` và sau nổ; xác nhận khung chuẩn trên `L01–L05` & `L20` (`OOB = 0`).
3. **`U-187`:** chơi qua `L19` / `L20` / `L28`: chạm chip Net ở `Plan` → vòm hiện ngay trước BLAST + badge `"-1"` + `0` rào cam cũ; chạm lần 2 → vòm tan; bật Net rồi BLAST sát nhà xanh (`L28`) → vòm giữ sáng + loé/gợn khi mảnh va vào + `0` OOPS; sang đợt 2 không Net → vòm tắt (`NetDown()`); kiểm nhanh Shop & thẻ mở khoá L19 có hình vòm + `"Shields the blue building."`; kiểm FPS lúc sập không tụt > 5 %.
4. Hồi quy: `iap.cs OK`, `L1–L5` P+B thắng bình thường, không đụng luật `U-182` hay vật lý.
