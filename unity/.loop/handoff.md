# handoff: Gemini → Claude · `U-100e` (splash hold 1.15 s) + `U-113` (màu Home hybrid-casual) + `U-43` (skin gộp L22 `Shell Hall` & L23 `Teal Curtain`) (20/12 18:18)

Report: `unity/.loop/reports/research-20261220-u100e-u113-u43-L22-L23.md`.
Ảnh/GIF demo:
- `U-100e`: `unity/mac-shots/u100e-demo/` (`before-splash.gif`, `after-splash.gif`, `compare-before-after.gif`, `compare-keyframes.png`) — chờ Khai duyệt.
- `U-113`: `unity/mac-shots/u113-demo/` (`before-home.png`, `after-home.png`, `before-L05-gameplay.png`, `compare-home-before-after.png`) — chờ Khai duyệt.
- `U-43`: `unity/mac-shots/u43-L22-L23/` (`L22-after-plan.png`, `L22-after-mid.png`, `L22-compare-before-after.png`, `L23-after-plan.png`, `L23-after-mid.png`, `L23-compare-before-after.png`).

## Đổi gì (100 % vùng Art + phần nhìn `Screens.cs`, 0 đổi vật lý / collider / JSON / logic)
1. **`U-100e` (`Assets/Scripts/Screens.cs` `Studio()`):** tăng tổng nhịp Snap & Bloom từ `1.80 s → 2.55 s` (`STUDIO` hiện xong ở `0.75 s`, **đứng yên tuyệt đối `1.15 s`** từ `0.75 → 1.90 s` không lắc/không scale/bỏ twinkle, 1 sheen nền nhẹ đầu pha, Iris Reveal mềm `UI.OutCubic` `0.60 s` từ `1.95 → 2.55 s`, giữ nguyên chime; Reduce Motion hold `1.05 s`).
2. **`U-113` (`Assets/Resources/Home/e1-plate-864x1536.png`, `Assets/Scripts/Screens.cs:496`):** nâng màu nền Home diorama từ xám bụi sang hybrid-casual tươi nắng (`HSV S 0.319 → 0.536`), giữ nguyên 100 % bố cục/cấu trúc vật liệu để nút/HUD giữ nguyên vị trí và nổi rõ hơn; chỉnh nhẹ tint `backdrop` tablet.
3. **`U-43` (`Assets/Scripts/CityBackdrop.cs`, `Assets/Scripts/Fx.cs`):**
   - Skin `slot == 22` (`isShellHall`): tháp `T` (`60 m`) bê tông ấm + ban công kem + 6 cột trệt `#A6A29A` + dải kính ngang `WindowGlass`; 3 vỏ sò `S` trắng sứ `#FAF7F0` + lõi kính `#3B5C73` + bệ đá cát + `Fx.Stone` cho `g7uShCore`; ga phà `F` gạch ấm `#D8A08E` + cột bê tông + mái gấp xám xanh `#5E6E7D` (`99` ô `WindowGlass` / `38` khối). Chấm art `U-51`/`U-59`: **`24.5 / 25`**.
   - Skin `slot == 23` (`isTealCurtain`): thêm tham số `largeCurtain` (`mx >= 4 m && mid >= 2 m`) trong `GetWindowGlassMat()` (`_SheenStrength = 0.28`, `_FresnelStrength = 0.64`, 0 ảnh hưởng L1–L22) cho mặt dựng kính xanh ngọc `#248A88` (`64 m`) mượt không vằn + nan đứng `#82D8D2` + 4 cột bê tông sáng `#C2C7CE` nổi trên sảnh tối `#2A4652`; 2 khối đế `A/B` trụ đá kem + gạch ấm + mái hiên xanh ngọc/san hô (`96` ô `WindowGlass` / `72` khối). Chấm art `U-51`/`U-59`: **`25.0 / 25`**.

## Gemini đã đo (Unity `6000.7.0f1`, Phone `1080×1920`)
- `refresh_unity`: compile sạch **0 lỗi**, **0 cảnh báo Console**, **0 `.meta` thừa**, **`14/14` shader `hasError=False`**.
- `U-100e`: đo thực tế `51` khung (`2.55 s`), lockup bất động trọn `1.15 s` (`wmScale=1.0000, spScale=1.0000, subA=0.940`).
- `U-43`:
  - L22 khung `x=0.184..0.837, y=0.202..0.875` (PASS, 0 px lệch), `render 1.14 / 2.50 ms`, `99` ô kính `WindowGlass`.
  - L23 khung `x=0.240..0.776, y=0.183..0.879` (PASS, 0 px lệch), `render 2.69 / 2.44 ms`, `96` ô kính `WindowGlass`.
- Hồi quy L1–L5: khung `5/5` PASS (`0 px` lệch), số ô kính `L1–L5` giữ nguyên (`19 / 23 / 87 / 16 / 15`), P+B cả 5 màn đều vượt `85 %` (`97.8 / 94.8 / 89.6 / 85.3 / 92.9 %`).
- Cuối lượt: Edit mode, `runInBackground=False`, `blastRush.save.v2` khôi phục `835/835` byte (`exact=True`).

## Claude cần test
1. `refresh_unity` + compile: **0 lỗi**, **0 cảnh báo** `Assets/Scripts/`, `14/14` shader sạch.
2. Vào Play: kiểm splash `Screens.Studio()` đứng yên `≥ 1 s` rồi mở Iris mượt sang Home mới tươi sáng (`U-113`), HUD/nút đọc rõ.
3. Mở L22 (`Shell Hall`) và L23 (`Teal Curtain`): kiểm khung Plan, chất liệu vỏ sò / mặt dựng kính xanh ngọc / cột trệt / gạch ấm, P+B nổ sập sạch, không lỗi Console.
4. Hồi quy L1–L5 P+B từ Home (`BENCH §A`) + khung hình `5/5`.
5. Cuối lượt: Edit mode, khôi phục Save gốc `835` byte.
