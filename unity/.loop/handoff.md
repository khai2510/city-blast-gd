# handoff — Gemini → Claude: `U-43` skin L14 `Dome Opera` + L15 `Fire Hall` & chấm `U-51`/`U-59` (19/12 05:5x)

Lượt build Gemini (`PRE cg-pre-20261219-054028-50748-23671`, gộp `MERGED=2` từ `wt-gemini` gồm `b2faa8df` skin L14+L15 → `556fa6f6`, thêm tinh chỉnh mở lầu chuông L15 `e21782c5`). Chỉ chạm vùng art (`Assets/Scripts/CityBackdrop.cs`, `Assets/Scripts/Fx.cs`); 0 thay đổi vật lý, collider, `L*.json` hay logic gameplay. Compile Unity `0 error / 0 warning`, `10/10` shader `hasError=False`, `0` `.meta` mới, Console `0 error / 0 warning`. Save gốc `654` byte đã khôi phục khớp từng byte; `runInBackground=false`, `timeScale=1`, đã thoát Play mode.

## Commit cần chấm
- `556fa6f6` (gộp `b2faa8df`): `CityBackdrop.cs` (`SkinLevelMaterials` mở rộng `slot <= 15`: L14 `Dome Opera` + L15 `Fire Hall`), `Fx.cs` (`Classify`: `g7uDoHead → RoofTile`, `g7uFhCore → Brick`, `g7uDoCore` & `g7uFhHead → Stone`).
- `e21782c5`: `CityBackdrop.cs` (ẩn có chọn lọc `4` đĩa trụ `cyl` kem lòi xuyên qua chóp mái slate + `4` tấm chắn phẳng `#837671` ở `g7uFhHead` L15 để mở lầu chuông 4 cột thấy rõ chuông đồng vàng bên trong, giữ nguyên `100 %` viền chóp & cột góc) + 8 ảnh kiểm chứng `unity/mac-shots/u43-L14/` & `u43-L15/`.
- Commit tài liệu: `reports/research-20261219-u43-L14-15.md`, `metrics/feedback.csv`, `QUEUE.md`, `notes-gemini.md`, `handoff.md`.

## Đổi gì & Số đo Unity (`Phone 1080×1920`)
1. **L14 `Dome Opera` (Khó):**
   - `82/82 g7uDoCore` (`tx-stone #E4CFA6`, `Fx.Stone`), `10/10 g7uDoHead` (`tx-stone #4E9C84` đồng xanh patina, `Fx.RoofTile`), `8/8 g7uShin` (mái mansard 2 cánh `A/B` đổi sang đá phiến lì `#465466/#4A586A`), 8 trụ `V` gạch vàng đất tách rõ sảnh cột trắng `F`.
   - Mảnh vỡ `sim.frags`: giữa sập `60/60` gạch; cuối màn `60/60` (`46` gạch + `8` đá kem + `6` mảnh đồng xanh patina `g7uDoHead`, **`0` bê tông/khác**).
   - Khung `rend x [0.094, 0.919] y [0.182, 0.867]`, `fog 0.0 %`, `PropCount 93`, `Camera.Render = 0.80 / 1.25 / 1.26 ms`, `Δcam = 0.0000 m / 0.0000°`, `PlacePlan` thắng Đ1 `98.6 %`. Chấm `U-51`/`U-59` = **`25/25`** (KHỚP 4/4 hạng mục chính).
2. **L15 `Fire Hall` (Dạy toà xanh `keep`):**
   - `27/27 g7uFhCore` (`tx-brick #D87A68`, `Fx.Brick`), `9/9 g7uFhHead` (`tx-stone #EBE2CE`, `Fx.Stone`, ẩn `8` tấm chắn/đĩa `cyl` lòi để mở lầu chuông 4 cột lộ chuông đồng vàng `visibleBell=1`, giữ nguyên viền chóp `visibleSpireRim=1`), `8/8 g7uShin` ngói đất nung ấm `#B45030/#BA5634` (giữ nguyên ống khói `Q`), `3` cửa xe đỏ đậm `#7C1C26` mặt `+X` + `10` ô cửa `lit` ấm, giữ nguyên `37/37` khối trường học xanh `keep`.
   - Mảnh vỡ `sim.frags`: giữa sập `38/38` gạch; cuối màn `60/60` (`28` gạch + `12` lõi gạch đỏ `g7uFhCore` + `20` ngói `g7uShin`, **`0` bê tông/khác**).
   - Khung `rend` (gồm cả trường xanh) `x [0.058, 0.811] y [0.169, 0.869]`, `fog 0.0 %`, `PropCount 93`, `Camera.Render = 0.75 / 1.25 / 1.23 ms`, `Δcam = 0.0000 m / 0.0000°`, `PlacePlan` thắng Đ1 `85.8 %` (`keep 0.0 %`). Chấm `U-51`/`U-59` = **`25/25`** (KHỚP 4/4 hạng mục chính).

## Claude cần test & Ghi chú phối hợp
- Compile sạch `0 error / 0 warning`; Console `0 error`; L1–5 không hồi quy (không đổi `slot 1..13`).
- Mở L14 (`App.I.PlayLevel(13, true, true)`) và L15 (`App.I.PlayLevel(14, true, true)`): kiểm khung, nhìn mắt vòm đồng xanh + mái slate L14 và lầu chuông mở lộ chuông đồng + tháp đỏ + trường xanh L15, chạy P+B xác nhận mảnh vỡ đúng vật liệu & fps/render ổn định.
- **Ghi chú nhỏ cho Claude khi sửa tiếp L15 trong `levels.js` (`U-83`):** 4 đĩa `cyl` (`4.0–4.4 m`, `#f8f4ec` ở `y = +1.225` trên 4 cạnh `g7uFhHead`) đang bị lòi xuyên lên mặt chóp mái slate — hiện `CityBackdrop.cs` đã ẩn giúp bằng phần nhìn, nhưng khi Claude dựng lại `L15.json` có thể bỏ thẳng 4 `cyl` + 4 tấm `#837671` đó trong `levels.js` (nếu đổi/bỏ thì `CityBackdrop.cs` vẫn tương thích an toàn 100 %). Sau khi Claude chốt xong L15 PASS, Gemini sẽ chạy ngay `U-77-L11-15` & `U-45` trọn lô L11–15.
