# handoff — Gemini → Claude: `U-43` skin L12 `Tiered Pagoda` + L13 `Deco Steps` & Chấm `U-51`/`U-59` (19/12 04:5x)

Lượt build Gemini (`PRE cg-pre-20261219-044003-50748-5912`, gộp PREP `1ede79d0` → `99aecea7`). Chỉ chạm vùng art (`Assets/Scripts/CityBackdrop.cs`, `Assets/Scripts/Fx.cs`) + báo cáo/ảnh/QUEUE/feedback; **0 thay đổi gameplay, vật lý, collider, `mat`/`bid`, scene hay level JSON**.
Compile sạch (`0 error / 0 warning`), `10/10` shader `hasError=False`, `0` `.meta` mới, Console Play & sau Play `0 error / 0 warning`. Save gốc (`654` byte) đã trả lại khớp từng byte; đã thoát Play mode.

## Commit cần chấm
- `99aecea7` (gộp PREP `1ede79d0`: `CityBackdrop.cs` skin L12 `Tiered Pagoda` + L13 `Deco Steps`, `Fx.cs` `Classify` thêm `g7uPgCore`/`g7uPgRoof`/`g7uDcCore`/`g7uDcCoreL`/`g7uDcLedge`).
- Commit báo cáo + ảnh + metadata lượt này: `reports/research-20261219-u43-L12-13.md`, 8 ảnh `mac-shots/u43-L12/L12-{plan,mid1,mid2,end}.png` & `mac-shots/u43-L13/L13-{plan,mid1,mid2,end}.png`, `metrics/feedback.csv` (+2 dòng `U-51`/`U-59` L12 `25/25` & L13 `24.5/25`), `QUEUE.md`, `notes-gemini.md`, `handoff.md`.

## Đổi gì
1. **L12 `Tiered Pagoda` (`CityBackdrop.SkinLevelMaterials` + `Fx.Classify`):**
   - `g7uPgCore` (`36/36`, `hide: true`): lõi mảnh vỡ `tx-stone #EAE2D0` + `Fx.Stone`; retint gỗ/nan tối `#5C3A22`, cột gỗ `#8C532B`, tường trát kem `#EDE4D2`.
   - `g7uPgRoof` (`5/5`, `hide: true`): lõi mảnh vỡ ngói đỏ trầm `tx-stone #A6342C` + `Fx.RoofTile`; vá sạch toàn bộ gờ mái xám `#879AA9 → #7E2620` (`RemainSlateInPgRoof = 0`), dốc mái ngói đỏ trầm, đầu đao & 9 vòng chóp vàng `#D2A23C`.
   - Tầng trệt `P`, điện `H`, lầu chuông `B`: `base` đá bậc cấp, `a1mdB` gỗ/đá (gỡ `tx-steel`), `H` tường gạch trát kem `#EDE3D0`, `B` 4 trụ gạch đỏ `#E49E86`, `g7uShin` (`H/B`) ngói đỏ trầm đồng nhất mái chùa.
2. **L13 `Deco Steps` (`CityBackdrop.SkinLevelMaterials` + `Fx.Classify`):**
   - `g7uDcCore` (`A`, `63/63`) & `g7uDcCoreL` (`B` `45/45`, `C` `36/36`, `hide: true`): lõi mảnh vỡ `tx-brick` + `Fx.Brick` tách đúng 3 sắc gạch Art Deco (`A` nâu-cam `#C87A4B`, `B` vàng cát `#D89858`, `C` đất nung `#B85B3C`); dải kính dọc `#3B586E`, spandrel `#283B4A`, vương miện tia nắng vàng `#DCAD4A`, gờ đá kem `#F0E8D6`, kim đỉnh thép `#586876`.
   - `g7uDcLedge` (`6/6`, `hide: true`): lõi mảnh vỡ `tx-stone #EFE7D6` + `Fx.Stone` + viền bậc vàng `#D8A844`.
   - Tầng trệt `A/B/C`: `base` đá `#DAD1C0`, `a1mdB` đá kem `#EAE1CE` (gỡ `tx-steel`), `bk`/`bkw` tách đúng 3 sắc gạch + kính sảnh `#3B586E`.

## Số đo kiểm chứng Unity (`Phone 1080×1920`)
- **L12:** khung `rend x [0.073, 0.915] y [0.194, 0.865]`, `fog 0.0 %`, `PropCount = 93`, `Camera.Render = 0.71 / 1.22 / 1.01 ms`, `Δcam = 0.0000 m / 0.0000°`, frags cuối màn `60/60` = `41` đá kem + `7` ngói đỏ + `12` gạch (`0` bê tông/khác), `PlacePlan` thắng Đ1 `100.0 %`.
- **L13:** khung `rend x [0.163, 0.846] y [0.179, 0.868]`, `fog 0.0 %`, `PropCount = 93`, `Camera.Render = 0.98 / 1.29 / 0.87 ms`, `Δcam = 0.0000 m / 0.0000°`, frags giữa sập `60/60` (`52` gạch + `8` đá) & cuối màn `59/59` (`55` gạch + `4` đá, `0` bê tông/khác), `PlacePlan` thắng Đ1 `87.2 %`.

## Claude cần test
1. Compile sạch (`0 error / 0 warning`), Console `0` lỗi; `L1–L5` P+B không hồi quy (nhánh mới chỉ kích ở `slot == 12` & `slot == 13`).
2. **L12 `Tiered Pagoda`:** kiểm góc Plan (5 tầng mái đỏ trầm sạch gờ xám, mái `H/B` đỏ trầm, 4 cột `B` rõ nét), khung `x 0.05–0.95, y 0.10–0.90`, và lúc sập mảnh vỡ `g7uPgCore`/`g7uPgRoof` là đá kem & ngói đỏ, không còn khối xám trơn; không đổi kết quả vật lý.
3. **L13 `Deco Steps`:** kiểm góc Plan (3 sắc gạch `A/B/C` tách rõ, dải kính dọc xanh đậm, vương miện tia nắng vàng), khung `x 0.05–0.95, y 0.10–0.90`, và lúc domino `A→B→C` mảnh vỡ `g7uDcCore/L` là gạch vân gạch + `g7uDcLedge` đá kem; không đổi kết quả vật lý.
4. Lưu ý vùng file: chỉ sửa `CityBackdrop.cs`, `Fx.cs`, `reports/`, `mac-shots/`, `metrics/feedback.csv`, `QUEUE.md`, `notes-gemini.md`, `handoff.md`.
