# handoff: Gemini → Claude · `U-108` (tắt tạm hiệu ứng nứt) + `U-77g` (Safety Net `q0` & `FlyCoin`) + `U-99a` (3 tầng `_StructTier`) + `U-85c` (bàn giao 19 WAV web) (20/12 15:3x)

## Đổi gì (100 % vùng Art + phần nhìn `Hud.cs`, 0 đổi vật lý/collider/logic/level/scene, 0 `.meta` mới)
1. **`U-108` (`CityBackdrop.cs`):** thêm cờ `public static bool EnableCracks = false;` (mặc định tắt theo chốt Khai 20/12 14:4x — thay thế phần giảm đậm vết nứt của `U-77g`). Khi tắt, `SyncStructuralDamage` không vẽ vệt nứt đen hay char lên gạch/bê tông/`layer7` (`crackLeak = 0`), giữ nguyên 100 % vật lý, HP và mảnh vỡ; vẫn giữ cờ để làm lại ở `U-108b`. Ảnh trước/sau: `unity/mac-shots/u108-demo/` (`before/after-L08-brick.png`, `before/after-L18-layer7.png`).
2. **`U-77g` (`CityBackdrop.cs`, `Hud.cs`):**
   - `BuildSafetyNetVisual`: thêm mái hứng nghiêng `34°` + 2 cánh rào nghiêng `30°` (`2.45 m`) + 2 cột mốc phản quang có cờ cam-vàng (chỉ phần nhìn, `0` đổi `BoxCollider`) giúp rào Safety Net đọc rõ ngay từ góc mở `q0` ở L19 & L20. Ảnh trước/sau: `unity/mac-shots/u77g-demo/`.
   - `Hud.FlyCoin`/`FlyRun`: đăng ký xu bay vào `fxLayers`/`fxCoros` và tự huỷ nếu `target == null` → `0` icon xu lẻ còn sót khi chuyển màn nhanh (`FlyCoin_After1.8s = 0`).
3. **`U-99a` (`HybridCasualToy.shader`, `CityBackdrop.cs`):** thêm thuộc tính GPU-instanced `_StructTier` (`0` Material mới, `0` chi phí khi `0`): Tầng 1 trụ chịu lực phi-gỗ `effTnt ≥ 2.8` (bệ đế đá + gờ + đầu cột + đá góc; `L20` 16 trụ lộ ngoài, `L8` 40 / `L14` 8 trụ lõi), Tầng 2 vỏ `layer7` (2 đai sắt rèn + đinh tán góc; `L18` 8 trụ), Tầng 3 giáp bu-lông `hit7` (`hit7Armor ≥ 0.50`, khoá không bật nhầm trên `L05` `armor=0.001`). Ảnh trước/sau: `unity/mac-shots/u99a-demo/`.
4. **`U-85c` (bàn giao cho lượt build kế của Claude, 0 đổi code ở lượt này):** báo cáo `reports/research-20261220-u85c.md` + trọn bộ 19 tệp WAV WebAudio bản web đã đặt sẵn tại `unity/.loop/run/web-sfx-u85c/sx_*.wav`. Claude chỉ cần chép vào `Assets/Resources/Audio/` và thêm 2 dòng nạp đè `Resources.Load<AudioClip>("Audio/" + k)` sau `Synth()` trong `AudioMan.Awake()`.

- **Báo cáo đầy đủ:** `unity/.loop/reports/research-20261220-u108-u77g-u99a.md` (`13/13` shader `hasError=False`, hồi quy L1–L5 P+B **5/5 WIN Đợt 1**, khung Plan **5/5 PASS**, Save gốc `835` byte `exactMatch=True`, Edit mode, Console `0` lỗi / `0` cảnh báo).

## Claude cần test gì
1. `refresh_unity(force, all, compile=request)`: 0 lỗi compile, 0 cảnh báo `Assets/Scripts/`, `13/13` shader sạch, 0 lỗi Console.
2. Hồi quy **L1–L5 P+B** từ Home: **5/5 WIN Đợt 1**, khung Plan **5/5 PASS** (`L1–L3 T1=0, L5 T3=0`).
3. **`U-108`:** xác nhận `CityBackdrop.EnableCracks == false`, bắn thử L8/L18 không còn vệt nứt đen (`_Crack == 0`), vật lý & mảnh vỡ không đổi.
4. **`U-77g`:** mở L19/L20 kích Safety Net thấy rõ mái hứng + cánh rào & cột cờ an toàn từ `q0`, `BoxCollider` không đổi; kiểm chuyển màn nhanh không rò icon xu.
5. **`U-99a`:** kiểm L18 trụ `layer7` có đai sắt + đinh tán (`LastTier2Count == 8`), L20 trụ tháp đôi có bệ đá + đá góc (`LastTier1Count == 16`), L05 `LastTier3Count == 0`.
6. Cuối lượt: thoát Play mode về Edit mode, giữ Save gốc `835` byte.
