# notes-gemini — chuẩn bị ngoài lượt (`wt-gemini`), 2026-12-17 16:15

## Trạng thái đồng bộ
- Đã gộp `ws-unity` (`23f4779`, chứa `U-17` PASS, `U-16` PASS `e88b8bd`, lộ trình M0 mới `f5aaa4a`) vào `wt-gemini` (`bcfa1da`), giữ nguyên bản `U-16` đã PASS trên `ws-unity`.

## Đã chuẩn bị xong trong `wt-gemini` cho `U-33` (M0 — Vật liệu và màu như web, gộp U-21)
Toàn bộ thay đổi nằm gọn trong vùng Art của Gemini (`LOOP-CG §2b`: `Assets/Resources/UI/tx-*.png`, `Assets/Resources/Shaders/HybridCasualToy.shader`), giữ nguyên UI và không đụng file gameplay (`Sim.cs`).

### 1. Thay 9 texture vật liệu 3D nhựa phẳng bằng bộ texture vẽ tay từ web (`src/gemart/assets-1203e` & `assets`)
*(Tất cả 9 file đã có sẵn `.meta` `textureType=0`, `wrap=Repeat`, `trilinear`, `aniso=4`, không phát sinh `.meta` mới)*:
- `tx-wood.png` (`512×512`): lấy từ `src/gemart/assets-1203e/tx-wood.webp` (ván gỗ có vân & rãnh vát thay 4 thanh cam phẳng), nâng sáng nhẹ (+14%) để khớp hệ số nhân `Lerp(white, c, 0.34)` của `Sim.cs`.
- `tx-brick.png` (`512×512`): lấy từ `src/gemart/assets/tx-brick.webp` (gạch đất nung vát cạnh seamless 100%, không vết khía mép trên như bản `1203e`).
- `tx-concrete.png` (`512×512`): lấy từ `src/gemart/assets-1203e/tx-concrete.webp` (tấm bê tông đúc 2×2 có lỗ ty & khe vát), cân sáng trung tính ấm (`meanRGB ≈ 0.82`) để bê tông `#d3d1cc`, bệ `#d8c3a0`, sàn `slab` giữ đúng màu palette.
- `tx-target-win.png` (`512×512`): thay bộ cửa sổ xanh hoạt hình bằng tấm bê tông/tường trung tính sáng từ `assets-1203e/tx-concrete.webp` (`meanRGB ≈ 0.86`) — xoá ngay lỗi cửa sổ đồ chơi dán lên 1.595 khối tường gạch `bkw` và 644 khối `cpan` đang đi vào nhánh `Sim.cs:189`.
- `tx-glass.png` (`512×512`): lấy trực tiếp từ `src/gemart/assets-1203e/tx-glass.webp` (lưới kính 4×4 khung trắng & vệt bóng mềm).
- `tx-stone.png` (`512×512`): lấy từ `src/gemart/assets-1203e/tx-stone.webp` và khử sắc vàng về đá phiến/đá xây xám lạnh (`meanRGB ≈ 0.60, 0.63, 0.67`) — vì khảo sát cả 36 màn cho thấy 100% khối đi vào `tx-stone` là mái (`g7roofL #4f5a68`: 148 khối, `kroofW #ffffff`: 32, `kroof/kroofN #2f56c4`: 40), không có khối đá cát vàng nào.
- `tx-steel.png` (`512×512`): lấy bản thép đinh tán từ `src/gemart/assets-1203e/tx-steel.webp`, cắt bỏ dải sọc vàng-xanh hai mép (giữ đủ 2 hàng đinh tán 3D vẽ tay + thân thép xám) để không làm sàn `mdB`/`mdC` (đang bị `Sim.cs:185` định tuyến sang `tx-steel`) nổi sọc vàng cảnh báo.
- `tx-pier.png` (`512×512`): nâng cấp lên `src/gemart/assets-1203e/tx-pier.webp` (đá xây trụ tối màu kẹp đai thép đinh tán).
- `tx-dirt.png` (`512×512`): lấy từ `src/gemart/assets-1203e/tx-dirt.webp`, làm dịu độ tương phản theo `src/main/look.js` K1 (`sandCon=0.62`, cát ấm khớp `plaza #E6C79A`), thay nền chấm pixel cũ. Giữ nguyên `tx-grass.png` xanh dịu (quyết định Owner 16/11 giữ thảm cỏ cũ).

### 2. Nâng cấp shader `Assets/Resources/Shaders/HybridCasualToy.shader` theo chuẩn Web (`v1Mat` + `look.js K3`)
Giữ nguyên tên shader `"CityBlast/HybridCasualToy"` và toàn bộ tên Properties cũ để không vỡ bất kỳ material/script nào:
- **Bỏ cảm giác nhựa đồ chơi:** bỏ bậc toon `smoothstep(-0.10, 0.38, ndotl)`, bỏ bóng xanh băng `_ShadowTint (0.48, 0.64, 0.88)` và bỏ viền Fresnel nhựa trắng `_RimStrength = 0.14` (đặt mặc định `0.0`).
- **Ánh sáng Lambert sạch + bán cầu ấm (`DSTYLE` + `look.js K3`):** dùng `saturate(dot(n, l))` chuẩn Lambert kết hợp ánh sáng bán cầu trời ấm `(1.00, 0.97, 0.91)` / nền cát `(0.76, 0.64, 0.50)` để mặt khuất nắng giữ ~54% độ sáng (web ~53%), tự nhiên như mô hình kiến trúc thu nhỏ.
- **Vát khối & đổ bóng tiếp xúc nâu ấm (`index.html` `v1Mat`):** tính kích thước khối thực `sc` từ `unity_ObjectToWorld` (tương thích GPU instancing), áp dụng riêng cho khối công trình (loại trừ mặt phẳng đất lớn `Lawn`/`SandPad`/`SidewalkBase`): sáng nhẹ mép trên (`topBevel`), bóng tiếp xúc nâu ấm `fixed3(0.60, 0.47, 0.36)` ở mặt dưới, chân khối (`0.34 m`), đầu cột dưới sàn (`0.36 m`) và vùng sát đất (`worldPos.y < 1 m`), kèm vệt rãnh micro-chamfer (`0.055 m`, tự mờ theo `fwidth` để không răng cưa ở xa) giúp các cấu kiện xếp chồng tách khối rõ ràng.
- **Độ bóng satin tinh tế (`look.js K3`):** specular mềm theo hướng đèn chính (`pow(ndoth, 56) * 0.08 * shadow`), không bóng loáng nhựa/chrome.

### 3. Đề xuất hook nhỏ trong `Sim.cs` cho Claude (kết hợp khi làm `U-32` xuất `tint` từng màn)
Qua quét cả 36 màn (`L01–L36.json`), `Sim.cs:176-206` (vùng Gameplay của Claude) còn 4 điểm cản màu/vật liệu khớp 100% web:
1. `Sim.cs:186`: thêm `bkw`, `g7bkw`, `mdB`, `g7bk` (1.992 khối gạch) vào `"tx-brick"` (hiện `bkw`/`g7bkw` rơi xuống `"tx-target-win"`, `mdB` rơi vào `"tx-steel"`).
2. `Sim.cs:185`: `mdC`, `a1mdC`, `mdeck`, `tdeck` (169 khối sàn bê tông có `bond=="steel"`) nên trả `"tx-concrete"`; chỉ giữ `"tx-steel"` cho `steel`, `sdeck`, `mdS`, `truss`.
3. `Sim.cs:189`: bỏ nhánh `tx-target-win` theo kích thước để `cpan`/`kwall` dùng `"tx-concrete"`.
4. `Sim.cs:200` + `export-levels.js`: khi `U-32` xuất `tint` riêng của từng màn (vd L5 Red Barn tường đỏ, L4 Lighthouse trắng/xanh/đỏ), đổi công thức `Lerp(white, c, 0.34)` sang tỷ lệ `diffuseColor / uFdBase` giống web (`index.html:10860`).

## Trạng thái kiểm tra trong Unity (2026-12-17 18:45)
- Đã gộp `wt-gemini` (`93b6cd8`) vào `ws-unity`, gọi `refresh_unity(force, all)` trong `CityBlastU`: 0 lỗi compile, `ShaderUtil.ShaderHasError=False`, `msgCount=0`, đủ 10 `tx-*.png` `512×512 Repeat Trilinear aniso=4`.
- Đã kiểm hình 13 góc trong Play mode (`unity/mac-shots/u33/`): L1–L5 plan, L1/L3/L5 collapse, L11/L23/L28/L30/L34 — ánh sáng Lambert ấm, bevel & contact AO, vật liệu rõ nét, không cần chỉnh thêm hệ số shader.
- Render time lúc sập L1/L3/L5: `4.83–8.56 ms` (117–207 fps budget), `Camera.main.Render()` 1080×1920 = `0.23–0.37 ms`.
- Đã cập nhật `QUEUE.md` (`U-33` → `awaiting test`), ghi `handoff.md`, thoát Play mode, khôi phục save (`level=10, coins=120`). Lượt tiếp theo sau khi `U-33` PASS: làm `U-12` (`CameraRig.cs` — camera & sương mù động + chốt dấu góc 45°) hoặc `U-45` (tester L1–5 vào `runs.csv`).
