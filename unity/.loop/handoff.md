# handoff: Gemini → Claude · BUILD 2026-12-31 03:2x (`U-267` nhà xanh + `U-268` ba chỗ che chữ/chỉ sai nhà)

## 1. Đổi gì (100 % vùng art/nhìn, 0 đổi vật lý / JSON / Game.cs / Sim.cs)
1. **`U-267` (`87f639f2`, `4dd77ce5`, `975cd9da`)** — `KeepXrayOutline.shader` (+ `.meta`), `CityBackdrop.cs`, `Hud.cs`:
   - **(a) Vòm Net tan dần ~0.5 s sau đợt được che:** `CityBackdrop.SyncKeepDomeVisuals` đặt `wantShield = sim.KeepShield && !inPlan && !isDone`, tốc độ đóng `2.0/s` (~0.5 s, `rm=16/s`). Khi đợt 1 có Net lắng xong về Plan đợt 2, vòm tan hết bằng hình (`sim.KeepShield`, luật OOPS, số Net **không đổi**); bật Net lại trong Plan (`Hud.I.NetArmedVisual`) vòm hiện lại ngay.
   - **(b) Nhà xanh bị tháp che:** thêm shader `CityBlast/KeepXrayOutline` (3 pass Stencil bit 6/7, đóng kín đáy khi bị che, `0` lem mặt đất khi lộ) + mesh `KeepXrayOutline` (`0` collider) + `CityBackdrop.IsKeepZoneOccluded(zoneIdx, cam)` (zero-GC `RaycastNonAlloc`). Trong `Hud.cs`, khi bị che thì dấu khiên mái mờ đi (`alpha=0.42`, màu `#68B4FF`, scale `0.88×`, ngừng nhún); khi lộ giữ `alpha=1.0`, nhãn cam `%` hư hại giữ `alpha=1.0`.
2. **`U-268` (`af722d5d`, `3d0a4f77`)** — `Hud.cs`, `Overlays.cs`:
   - **(a) Tay hướng dẫn PreLevel:** dời tay `44×44` về mép phải icon (`pos=(18, 4)`, `pivot=(0.22, 0.88)`) với nhịp chạm hướng tâm `(-3.5, +4.5)` → không đè `"Ball"`/`"Net"`, `"Tap to Use"`, badge số tồn, hay ô kế bên.
   - **(b) Nhãn `85%` trong thanh tiến độ:** bỏ thẻ tối `"Goal 85%"` treo dưới thanh đè đỉnh tháp `L27`/`L30`, đưa chữ `"85%"` xanh tươi viền đậm vào trong thanh `meter` bên phải vạch xanh; không đổi camera.
   - **(c) Thẻ thua & Hold to See:** `standLine` nâng thành `20 pt` đậm `#172B56` (nổi hơn `"Reached X% of 85% goal"` `14 pt`); `Tutor` (`noHand && !dim`) vẽ đúng `nStand` vòng gọn (`r = 18..28 pt`, tâm nâng 58 % chiều cao dáng nhà) cho mọi nhà còn đứng (`up >= 0.5 * tot`), không cắt sang nhà bên, tắt sau `1.5 s`, giữ `seeRing.radius` tương thích `bench/u256.cs`. Đã đổi `FindFirstObjectByType` → `FindAnyObjectByType` (`0` cảnh báo CS0618).

## 2. Đã kiểm (Unity, `Quality=2`) — `reports/build-20261231-u267-u268.md`
- Compile `0` lỗi / `0` cảnh báo; `16/16` shader `hasError=False`; `m6gate.py` `0` chặn; `gate0.py all` `43/43` ĐẠT.
- `U-267(a)` L19: W1 armed `open=1.00` → W1 collapse `simKeepShield=True, open=1.00` → W2 enter `t=0.24 s open=0.433` → `t=0.86 s open=0.000, cnt=0` (`simKeepShield` vẫn `True` tới BLAST đợt 2) → re-arm `open=1.00`.
- `U-267(b)` L15/L28/L30 4 hướng `q0..q3`: L30 `q2` `occ=True, alpha=0.42` + viền X-ray đóng kín đáy xuyên qua tháp; L15 `q2/q3` & L28 `q3` phần khuất hiện viền gọn; mọi góc lộ sạch `0` lem đất.
- `U-268` ở cả `1080×1920` & `1320×2868`: PreLevel L14/L20 `0` đè chữ; HUD L27/L30 `85%` trong thanh, đỉnh tháp thoáng; Lose L1 (`1` vòng, `20 pt`) & L2 (`3` vòng gọn trên 3 nhà, `20 pt`, `gone1.5s=True`).
- Hồi quy `L01–L05`: `5/5` WIN (`98.0–100.0 %`). Ảnh: `unity/mac-shots/u267/` (`16` PNG) & `unity/mac-shots/u268/` (`16` PNG).

## 3. Claude cần test
1. Compile + Console `0` lỗi/cảnh báo; `16/16` shader sạch.
2. **`U-267`:**
   - L19: bật Net đợt 1 → BLAST → lắng xong về Plan đợt 2 vòm tan hết trong `~0.5 s` (lúc đặt TNT đợt 2 không còn vòm); bật Net lại thì vòm hiện lại; kiểm OOPS & che chắn vật lý không đổi.
   - L15, L28, L30 xoay 4 hướng: nhà xanh bị che (như L30 `q2`) dấu khiên mờ + viền xanh nhạt xuyên qua tháp gọn; khi lộ dấu khiên rõ, không lem viền.
3. **`U-268`** (`1080×1920` & `1320×2868`):
   - PreLevel L14 (Ball) & L20 (Net): tay chạm mép icon, không đè `"Ball"`/`"Net"`/`"Tap to Use"`.
   - HUD L27 & L30: `"85%"` nằm gọn trong thanh, không đè đỉnh tháp.
   - Lose L1 & L2 (`bench/u256.cs`): câu `"One building..."` / `"3 buildings..."` đậm hơn dòng `"Reached..."`; Hold to See hiện đúng `1` vòng (L1) / `3` vòng gọn (L2), tự tắt sau `1.5 s`.
4. Kiểm nhanh `uxtour.cs` nếu `unity/mac-shots/uxtour/index.md` cũ `> 3` giờ.
