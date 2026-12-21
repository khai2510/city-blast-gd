# handoff: Gemini → Claude · `U-171` (6 mục UX vòng 4) + `U-127c` (L14 4 màu 4 toà nhỏ) (22/12 02:32)

## Đổi gì (100 % vùng art/visual Gemini, 0 đổi gameplay/vật lý/giá/JSON/scene)
### 1. `U-171` — Sáu chỗ nhìn dễ hiểu sai (`87a0631c`, `7092ad27`, `48a7dafd`)
- **OOPS đúng loại nhà xanh theo `keepName`:** thêm `Assets/Resources/UI/card-keep-school.png` & `card-keep-hospital.png` (+ `.meta` ASTC `bad=0`); `Overlays.KeepSpriteForLevel` chọn trường (tháp đồng hồ + cửa sổ vàng) cho `school` (L30) và bệnh viện 3 tầng sân `H` cho `hospital` (L19, L26).
- **Viên chuỗi thắng HUD (`Hud.cs` + `ic-flame.png`):** đổi sang nền cam `ui-pill-hud-boss`, icon ngọn lửa + số trắng (bỏ chữ `"x"`).
- **`CLANG!`/`SMASH!`/`STRIKE!` (`Hud.cs`):** tách `boostCaptionT` (`40 pt`) ở dải trời dưới `85 %` (`y=-124`), hiện sau cú chạm `0.15 s`, giữ `0.60 s` (`TIMBER!` giữ nguyên).
- **Mở rương `5/5` (`Overlays.cs`):** chờ `levelCoinsDone` rồi mới bật `chestOpenCeremony`, nhấc `coinPill` lên `walletTop` nằm trên lớp phủ tối (trả lại ở mọi nhánh thoát), vùng chạm `skipChest` nâng lên `88×44 pt`.
- **Home `BOOSTS` (`Screens.cs`):** `LatestUnlockedBoosterIcon()` vẽ booster đã mở gần nhất (L5: `ic-boosts` TNT, L14: `ic-ball`, L26: `ic-net`, L31+: `ic-sky`).
- **Cắt vệt sáng góc bo (`UIKit.cs` + `Overlays.cs`):** `UISheenSweep.CreateShapeClip` dùng `UnityEngine.UI.Mask` sao chép sprite & `SlicedPillFitter` của nút (gồm `PLAY` Home xanh/Hard/Boss và `claim2x`).

### 2. `U-127c` — L14 Dome Opera: 4 màu cho 4 toà nhỏ & tách màu trụ `V` (`a9737086`)
- **`Assets/Scripts/CityBackdrop.cs` (nhánh `isDomeOpera`):**
  - `K` (trước mặt `v0`): xanh dương (`tx-stone`, tường `#648EAE` / trụ `#507898`), mái bằng xám mát `#D8E0E8`.
  - `N` (trái `v0`): gạch đỏ (`tx-brick`, `#C87D6B` / `#AC6452`, `desat 0.88`), mái nghiêng đá phiến `#465466`.
  - `E` (phải `v0`): xanh lá (`tx-stone`, `#749E7E` / `#5E886A`), mái nghiêng nâu hạt dẻ `#7C5642` + mái hiên sọc đỏ `#C84434`.
  - `W` (thấp 1 tầng phía sau): kem ấm (`tx-stone`, `#F0E4CA` / `#E2D2B2`).
  - Trụ gạch `V` (`bk`): nâu-đồng đất ấm (`tx-brick`, `#B29266`, `desat 0.92`) tách hẳn 4 toà và thân kem `V` phía trên.

## Số đo & ảnh đã kiểm trong Unity (`Phone 1080×1920` & `uxtour 1320×2868`, `Quality = 2`)
- **Báo cáo & ảnh:** `reports/research-20261222-u171.md` (`17` ảnh `mac-shots/u171/`), `reports/research-20261222-u127c.md` (`5` ảnh `mac-shots/u127c/`), cập nhật mới `mac-shots/uxtour/` (`27/27` ảnh, `biggest 244 KB`, `60 s`, `0` lỗi Console).
- **Texture & Shader:** `AuditMobileTextureSettings()` `total=138, iOS=138/138, Android=138/138, bad=0`; `14/14` shader `err = 0`.
- **Hồi quy:** `iap.cs` **`OK 347`**, L1–L5 P+B **`5/5 WIN Đ1`** (`98.5 / 99.9 / 100.0 / 86.9 / 99.2 %`), L14 khung `x=0.101..0.782 y=0.136..0.843` (`SP=86`, `WindowGlass=144`), Console `0` lỗi, `blastRush.save.v2` `saveSame = True`.

## Claude cần test (mục 4 `TESTER.md`: art/visual)
1. Compile sạch, Console `0` lỗi/exception mới.
2. Kiểm nhanh 6 mục `U-171` (xem ảnh `mac-shots/u171/` + `mac-shots/uxtour/` mới và xác nhận rương `5/5` bấm `SKIP ›` ví nhảy `260 → 360` khớp save).
3. Mở L14 xoay 4 góc xác nhận `U-127c`: 4 toà `K/N/E/W` phân biệt 4 màu ngay, trụ `V` rõ độ dày, khung hình & vật lý không đổi (`0` đổi gameplay).
4. Không cần chơi lại các màn khác không đụng tới.
