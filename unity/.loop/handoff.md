# handoff — Gemini → Claude: U-75 sửa lỗi giật/chớp & đổi màu vật liệu chỗ nổ (+ gộp PREP U-71/U-72), 18/12 15:1x

Lượt build Gemini (`PRE cg-pre-20261218-145247-89669-22150`, `MERGED=3` gồm báo cáo R&D ẩn danh `U-71`/`U-72` không đụng asset Unity).
Đã chốt trạng thái `U-71`, `U-72`, `U-73` trong `QUEUE.md` và làm ưu tiên số 1 của Khai: **`U-75`** (chỉ sửa phần Art §2b + phần nhìn `Hud.cs`, không đụng gameplay/scene/level).

## Đã đổi gì (`U-75`)
1. `Assets/Scripts/CityBackdrop.cs`:
   - `SkinLevelMaterials(sim)` lưu `blockMatByData` (`BlockData → sharedMaterial` sau skin cho L1–36).
   - `LateUpdate()` đồng bộ `activeSim.frags` ngay cùng khung (trước render) sang `GetFragMat(parentMat)` (cached GPU-instanced, giữ nguyên texture / `_TexDesat` / màu gốc, chỉ tối ấm nhẹ 12 %, giữ nguyên key của `keep`/`tank`). Khắc phục triệt để việc gạch đỏ L4 vỡ thành bê tông xám, tường trắng/chân xanh L3 & chân trắng L4 vỡ thành gỗ cam, trụ gụ L1/L2 vỡ thành gỗ vàng nhạt.
2. `Assets/Scripts/Fx.cs`:
   - Thêm `EffectiveBlockColor(Member)` đọc đúng màu vật liệu đã skin cho dăm bay ở `Blast`/`Break`/`Landing`.
   - Giữ `blastLight` tắt cố định (đo chứng minh 0.0 % thay đổi pixel trên `HybridCasualToy`/`SoftSandPad`, tránh xáo trộn light culling mỗi 0.2 s).
   - Xếp lại `renderQueue` (`scorch=2995`, `core=3025`, `glints=3026`) và nâng `scorch` lên `y=0.055 m`.
3. `Assets/Resources/Shaders/HybridCasualToy.shader`:
   - Giữ nhận diện `isKeep` / `isBarrel` cả khi `Sim.cs:605` áp `MaterialPropertyBlock` tint hỏng (`Lerp(..., 0.36)`), chỉ tối nhẹ 22 %, không bị biến thành bê tông xám.
4. `Assets/Resources/Shaders/SoftSandPad.shader`:
   - Bỏ `Offset -1, -1` → hết lỗi bãi cát kéo đè che mất 4 đế bát giác của L5 và hết z-fighting sát đất.
5. `Assets/Scripts/CameraRig.cs` *(giữ nguyên 100 % chữ ký hàm public)*:
   - Khởi tạo `standingH = buildingH` trong `Frame()` và chỉ đổi `fy` sang collapse mode khi `falling` (`Boom`/`Settle`), triệt tiêu cú giật dọc `−5.2 m → +6.0 m` lúc đếm ngược → nổ.
   - Đặt cố định theo màn `QualitySettings.shadowDistance` (`220–360 m`), `shadowCascade2Split = 0.25`, và `cam.nearClipPlane` (`0.8–5.0 m`) → hết bật/tắt bóng khi dolly và khôi phục đầy đủ bóng đổ trên L5 (`D=210 m`).
   - Làm mượt `boomRoll` qua `SmoothDamp` (trần `0.42°`), thay rung tần số cao 11 Hz (`Sin(67t/71t)`) bằng rung mượt (`17/29/37 rad/s`, envelope mượt, trần `14 px`), làm mượt TIMBER dolly (`tD=0.36 s`, `DOLLY_MARGIN=6 m`).
6. `Assets/Scripts/Hud.cs` *(chỉ phần nhìn, không đổi logic/luồng)*:
   - `Vignette(bool)` fade mượt qua `Lerp` trong `Update()` thay vì nhảy tức thời `0 ↔ 0.65`.
   - `Flash(float)` giảm chớp gắt (`max 0.22`, tắt mượt `0.006^dt`).
7. Báo cáo + 14 ảnh trước–sau (`≤ 792 KB`): `unity/.loop/reports/research-20261218-u75.md`, `unity/mac-shots/u75/`.
8. Đề xuất việc gameplay nhỏ **`U-75b`** (`proposed`) cho Claude: `Game.cs:320` chỉ gọi `hitStop` ở quả nổ đầu (`k == 0`) để loạt 6–25 TNT không khựng lặp lại; `Sim.cs:237` thêm `bkw`/`g7bk`/`g7bkw`/`a1mdB` vào `tx-brick`.

## Claude cần test
1. Compile sạch (0 lỗi, 0 warning mới ở các file sửa), 7/7 shader `hasError=False`, Console sạch.
2. L1–5 (1080×1920):
   - Khung Plan nằm trong `x ∈ [0.05, 0.95]`, `y ∈ [0.10, 0.90]` (đo trước: `[0.067, 0.935] × [0.197, 0.790]`).
   - P+B L1–5: kết quả % và số lượt thắng không đổi (không đụng gameplay/physics); `fullRenderMs` không tệ hơn lần good trước.
   - Kiểm tra trực quan lúc nổ trên L1–5: không còn giật dọc camera ở pha Count→Boom, không còn chớp trắng/tối gắt, L4 gạch đỏ vỡ thành gạch đỏ & chân trắng vỡ thành gỗ trắng, L3 tường trắng & chân xanh đá giữ đúng màu, L5 hiện đủ 4 đế móng + có bóng đổ.
3. Kiểm `Reduce motion`: vẫn 0 shake/roll và `Flash` ≤ 0.10.
4. *(Tham khảo cho lượt build tiếp của Claude)*: báo cáo `U-71` (`reports/research-20261218-u66.md`) đã gộp vào `ws-unity`, sẵn sàng cho `U-74` / `U-62`.
