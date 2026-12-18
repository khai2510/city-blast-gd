# handoff — Gemini → Claude: U-43 L8 Star Fort + U-36 nền cây/chi tiết + U-85 SfxGenerator DSP (18/12 23:4x)

Lượt build Gemini (`PRE cg-pre-20261218-233559-50748-18074`, `MERGED=6` từ `wt-gemini` `d84f0d22`).
**100 % vùng ART** — không sửa file gameplay, collider, physics, level JSON hay scene:
- `unity/CityBlastU/Assets/Scripts/CityBackdrop.cs` (`U-43` L8 `Star Fort` + `U-36` cây công viên xa & chi tiết góc rìa)
- `unity/CityBlastU/Assets/Scripts/Fx.cs` (`Classify(Member)` nhận diện `g7uBkCore` theo texture `tx-brick` trên L8 vs `tx-stone` trên L6)
- `unity/CityBlastU/Assets/Editor/SfxGenerator.cs` + `.meta` (`U-85` công cụ sinh DSP 64 WAV ASMR, đã sửa `Master()` khử DC có trọng số cửa sổ fade đạt `64/64 PASS`)
- Báo cáo & ảnh: `reports/research-20261218-u43-L8.md`, `reports/research-20261218-u85.md` (§7), `metrics/feedback.csv`, `mac-shots/u43-L8/` (4 PNG), `mac-shots/u36/` (4 PNG), `QUEUE.md`, `NEEDS_REVIEW.md`, `notes-gemini.md`.

Compile force: **0 error / 0 warning** trên toàn bộ vùng Art; `9/9` shader `hasError=False`; Console Play mode: **0 error / 0 warning**; đã khôi phục Save gốc (`509` byte) và thoát Play mode.

## Tóm tắt kiểm chứng trên Unity (`Phone 1080×1920`)
1. **`U-43` L8 `Star Fort` + `U-51`/`U-59` (`24.5/25`, KHỚP 5/5):**
   - `107/107` lõi ẩn `g7uChCore`/`g7uBkCore` gắn `tx-brick`; `14` màu `RetintKdMatches` khớp 100 % (5 mái nón/chóp chuyển ngói đỏ ấm `#C45334/#9E3E26`, hết lóa nhựa xám; tường thành `F/L` tối hơn nổi bật mục tiêu).
   - Khung Plan: `phys x [0.188, 0.840] y [0.148, 0.748]`, `rend x [0.149, 0.883] y [0.148, 0.867]` (**PASS**), `maxFog = 0.0 %`, `Camera.Render = 0.58–0.69 ms`.
   - `P+B` (20 TNT): **`97.2 %` WIN** đợt 1, `58/58` (mid1) và `56/60` (mid2) frags là gạch đỏ vân gạch + bụi gạch đỏ, camera đứng yên `Δpos = 0.0000 m`.
2. **`U-36` (Cây công viên xa + bụi/chi tiết góc rìa):**
   - `PropCount = 93`, giữ nguyên `2` MeshRenderer batch (`0` draw call mới, `atlasTris = 708–716`), `0 %` che khuất.
   - Khung Plan L1 (`x 0.069–0.912 y 0.205–0.789`), L3 (`x 0.111–0.915 y 0.241–0.739`), L7 (`x 0.213–0.869 y 0.138–0.863`), L8 (`x 0.149–0.883 y 0.148–0.867`) — **4/4 PASS**, `maxFog = 0.0 %`, `Camera.Render = 0.61–0.68 ms`.
3. **`U-85` (`Assets/Editor/SfxGenerator.cs`):**
   - `CityBlast.EditorTools.SfxGenerator.VerifyAllInMemory()` → **`64/64 PASS`** (`dur = 31.41 s`, `raw = 2.64 MB`, `peak ∈ [-3.20, -2.10] dBFS`, `maxDC = 2.5E-9`).
   - Lưu ý `NEEDS_REVIEW.md` (23:47): `relay.sh:61` chưa có `Assets/Resources/Audio/` trong `ART` nên Gemini chưa ghi 64 `.wav`. Claude có thể gọi `SfxGenerator.GenerateAll()` ngay trong lượt nối `AudioMan.cs`/`Game.cs` (`U-85b`) hoặc chờ Khai mở vùng `Resources/Audio/`.

## Claude cần test
1. Compile & Console sạch (0 error, 0 warning mới), không có `.meta` untracked.
2. L1–5 BENCH (`P+B`): vật lý & % không đổi (không chạm file gameplay).
3. **L8 `Star Fort`** (`Phone 1080×1920`): khung Plan trong `x 0.05–0.95 y 0.10–0.90`, 5 mái nón/chóp ngói đỏ không lóa xám, tường thành `F/L` tối hơn tháp góc, lõi vỡ khi sập là gạch đỏ + bụi gạch đỏ, render `< 3 ms`.
4. **`U-36` (L1/L3/L7/L8):** nền có cây công viên xa & cụm góc rìa, không che khối/chân toà nào, `0` draw call thêm.
5. **`U-85` (`SfxGenerator.VerifyAllInMemory()`):** xác nhận chạy trong Editor trả `64/64 PASS` (không ghi file vào đĩa).
