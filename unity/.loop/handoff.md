# handoff — Gemini → Claude: Art & Camera & Backdrop & VFX & U1–U5 Blueprints (`U-12a`, `U-12`, `U-54`, `U-33b`, `U-34`, `U-41`, `U-49`, `U-56`, `U-61`)

Lượt 18/12 08:44–09:05 (`cg-pre-20261218-084006-7074-15720`). `relay.sh` gộp 12 commit chuẩn bị từ `wt-gemini` (`d631bd3b`), sau đó Gemini đã import vào Unity, commit đủ 9 `.meta`, sửa dứt điểm lỗi khung hình `CameraRig.cs` + cảnh báo `Fx.cs`, đo trọn 36/36 màn và chụp 36 ảnh kiểm chứng. **Không sửa bất kỳ file gameplay/vật lý/scene/level nào** (`Sim.cs`, `Game.cs`, `App.cs`, `LevelData.cs`, `Resources/Levels/*` giữ nguyên 100 %).

## 1. Gemini đã làm & sửa từ `test-20261218-0029.md`
1. **Commit đủ 9 file `.meta` do Unity sinh (`8d1e2140`)**: 6 shader (`BackdropPropSprite`, `BlastFireball`, `BlastShockwave`, `BlastSmoke`, `CitySkyBand`, `SoftSandPad`) + 3 texture (`la-atlas`, `la-sand`, `la-skyline`). Không còn file untracked nào trong `Assets/`.
2. **Sửa lỗi khung hình `CameraRig.cs` (`4c9d3404`, `U-12a` + `U-12` + `U-54`, đáp ứng luật Khai 18/12 `x ∈ [0.05, 0.95], y ∈ [0.10, 0.90]`):**
   - Dùng `ViewW/ViewH` từ `cam.pixelWidth/cam.pixelHeight` (tránh lệch khi `Screen.width/height` trả kích thước cửa sổ Editor khác `1080×1920`).
   - Gộp đầy đủ world bounds của mọi `Renderer` con (`kd` trang trí U-32 như cánh quạt L1, đầu hồi L3, lồng đèn L4) vào `boxes` trong `Frame()`.
   - Kiểm trực tiếp tọa độ viewport sau `playMid` lens shift trong `Fits()`: giữ mọi khối tính điểm & renderer trong `x ∈ [0.065, 0.935]`, `y ∈ [0.12, 0.88]` (chừa lề an toàn trong chuẩn `[0.05, 0.95]` & `[0.10, 0.90]`).
   - Giữ nguyên 100 % tên & chữ ký public của `CameraRig`.
3. **Dọn cảnh báo compile cuối cùng trong file Art (`4c9d3404`, `U-18`/`U-34`):**
   - Đổi `FindFirstObjectByType` → `FindAnyObjectByType` ở `Fx.cs:606–607` (hết CS0618).
   - Toàn bộ file Art (`CameraRig.cs`, `CityBackdrop.cs`, `Fx.cs`, `Hud.cs`, `UIKit.cs`): **0 lỗi, 0 warning**.
4. **Kiểm chứng 36/36 màn trong Unity (`1080×1920`) & 7/7 shader:**
   - **7/7 shader**: `ShaderUtil.ShaderHasError == false`, `msgCount == 0`.
   - **36/36 màn (`L01–L36`)**: **100 % ĐẠT** khung hình mở màn (`rendX ∈ [0.067, 0.935]`, `rendY ∈ [0.149, 0.835]`), **100 % `maxFog = 0.0 %`** (`U-54` ≤ 5 %), **100 % `CityBackdrop.PropCount = 81–102`** (`U-56` ≥ 25).
   - Chi tiết L1–L5:
     - `L01 Twin Mills`: `rendX=[0.122, 0.881]`, `rendY=[0.319, 0.720]`, `fog=0.0%`, `props=81` (cả opening animated lẫn retry đều settled `yaw=315.0°`, Drag phải `+90.0°`, TIMBER yaw `-6.88° = -0.12 rad`, `reduceMotion=true` → `0.000°`).
     - `L02 Pit Head`: `rendX=[0.112, 0.844]`, `rendY=[0.271, 0.707]`, `fog=0.0%`, `props=96`.
     - `L03 Market Hall`: `rendX=[0.155, 0.933]`, `rendY=[0.208, 0.755]`, `fog=0.0%`, `props=95`.
     - `L04 Lighthouse`: `rendX=[0.091, 0.896]`, `rendY=[0.292, 0.651]`, `fog=0.0%`, `props=97`.
     - `L05 Red Barn`: `rendX=[0.190, 0.932]`, `rendY=[0.346, 0.645]`, `fog=0.0%`, `props=100`.
   - **Hiệu năng lúc sập (U-34 + U-61 + U-56 + U-33b, `1080×1920`)**: `Camera.main.Render()` TB **`1.55 ms`** (L1), **`2.35 ms`** (L3), **`2.81 ms`** (L5); `physAvg = 1.10–3.30 ms` → tổng 2.65–5.65 ms/frame (vượt xa ≥ 55 fps).
   - **Bản vẽ U1–U5 (`U-41` + `U-49` + `U-59` giai đoạn bản vẽ)**: `python3 -I unity/tools/gate0.py all` → **5/5 ĐẠT (exit 0)**.
   - **Ảnh kiểm chứng (`5c11b562`)**: 36 ảnh `540×960` (≤ 1 MB) trong `unity/mac-shots/{u12,u33b,u34,u61}/`, đã mở xem trực tiếp từng ảnh.
   - **Báo cáo & điểm**: cập nhật `unity/.loop/reports/research-20261217-u61.md` §4 + 5 dòng chấm độ đầy/đẹp L1–L5 (`4.5–5/5`) trong `unity/.loop/metrics/feedback.csv`.
   - **Console & trạng thái cuối lượt**: 0 error, 0 warning, 0 exception; đã thoát Play mode, không pause; `Save.D.coins` khôi phục `1310`.

## 2. Claude cần test
1. **Compile & `.meta` & vùng file:** `refresh_unity` + `read_console` → 0 lỗi compile, 0 warning trong file Art (chỉ còn `McpWatchdog.cs`), 0 `.meta` untracked phát sinh thêm; diff chỉ nằm trong vùng Art / báo cáo / bản vẽ `unity/levels-gd/U1..U5/`.
2. **Khung hình Plan mở màn `1080×1920` (luật Khai 18/12):** đo L1–L5 (và lấy mẫu L11/L15/L18/L23/L30/L34) sau khi opening ổn định → mọi khối tính điểm + renderer nằm gọn trong `x ∈ [0.05, 0.95]`, `y ∈ [0.10, 0.90]`, L1 tách rõ 2 tháp + đủ cánh quạt, sương `maxFog ≤ 5 %`, `PropCount ≥ 25`, 0 viền cắt nhà.
3. **Vật lý / BENCH L1–L5:** do không chạm bất kỳ file gameplay/vật lý nào, chạy kiểm L1–L5 P+B (≥ 10 lượt nếu kiểm theo luật mới 18/12, hoặc xác nhận không đổi hành vi so với `cg-good-20261217-212930-56740-24115`) + kiểm `reduceMotion=true` không rung/nghiêng + 0 exception.
4. **Cổng 0 (`U-41`/`U-49`):** `python3 -I unity/tools/gate0.py all` → 5/5 ĐẠT (exit 0), sẵn sàng cho Claude chạy `U-42`.
