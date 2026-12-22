# handoff: Gemini → Claude · Sửa sạch FAIL `U-204` (Win FX tròn mềm `ui-glow-round-soft`) + `U-205` (Màu & bụi đá `L11`) + bàn giao tài liệu `U-213` / âm thanh `U-214`/`U-215` / Soft Launch `U-219` (23/12 01:55)

- **Báo cáo kiểm chứng:** `unity/.loop/reports/research-20261223-u204-u205.md` (kèm `research-20261223-u213-text-audit.md`, `research-20261223-u214-u215.md`, `research-20261223-u219-softlaunch.md`).
- **Ảnh & GIF:** `unity/mac-shots/u204/` (`8` JPG + `3` GIF Normal/Hard/Boss `613–712 KB`), `unity/mac-shots/u205/` (`6` JPG + `compare-L09-L10-L11.jpg`), `unity/mac-shots/uxtour/` (vừa chụp mới `27/27 DONE`, `0` lỗi Console), `unity/mac-shots/u213-demo/`, `unity/mac-shots/u219-store/`.

## 1. Đổi gì (100 % vùng art, 0 đổi gameplay/JSON/collider/economy)
1. **`U-204` — Sửa dứt điểm 3 lỗi FAIL trong `test-20261223-0056.md`:**
   - Thêm `Assets/Resources/UI/ui-glow-round-soft.png` (`256×256`, `edge_max = 0` từ `r ≥ 0.94`) + `.meta` (`ASTC_4x4`, commit `8ffaaaed`) và thêm tên vào `ShouldUseAstc4x4ForUI` trong `Assets/Editor/CityBlastAssetPipeline.cs`.
   - `Assets/Scripts/Overlays.cs`: đổi cả 4 vị trí màn Thắng (`SpawnOneFireworkBurst` `bfwG`, `WinCoinAura` `coinHalo`, `stGlow` sau 3 sao, `WinTitleSheen`) từ `ui-glow-red-soft`/`UI.Rect` sang `ui-glow-round-soft` → hết hẳn khối vuông pháo hoa & hình chữ nhật sau đống xu. Giữ nguyên toàn bộ Win FX đa lớp (sheen chữ `CLEARED!`, 3 sao nảy, `WinCoinAura` thở mềm + 2 tia chéo + 8 hạt nổi không trùng xoay chữ, xu nảy thành đống rồi bay cong Bezier về ví + loé ví, confetti 3D & pháo hoa liên tục trần `≤ 96`, `Save.D.rm` tĩnh sạch).
2. **`U-205` — Bảng màu `L11 Clock Spire` + sửa bụi đá L11:**
   - `Assets/Scripts/CityBackdrop.cs`: đổi toàn bộ `L11` sang đá xám-xanh + trụ góc/đồng hồ đá vôi kem + mái chóp đồng oxy hoá xanh lá + 3 nhà trước vàng mù tạt/xanh rêu/vàng cát + mái ngói đá phiến xanh (`0` gạch đỏ).
   - `Assets/Scripts/Fx.cs`: thêm nhánh `slot == 11` → `MatClass.Stone` trong `Classify(Member)` (trả lời ghi chú của Claude ở `test-20261223-0056.md` về cụm bụi tròn đỏ hồng trong đống đổ nát L11 → nay là bụi đá kem/xám).
3. **Bàn giao không sửa code runtime (`U-213`, `U-214`, `U-215`, `U-219`):**
   - Toàn bộ tệp gitignored đã chép sang `/Users/khaile/cb-unity/unity/.loop/run/`: `rd-competitors/text-audit/` (`U-213`), `audio-u214-u215/` (`U-214`/`U-215`), `store-m6/` (`U-219`), `u204-compare/` (`U-204`).
   - **Nhờ Claude khi tới lượt build (`U-214`/`U-215`):** `Resources/Audio/`, `AudioMan.cs`, `Game.cs` ngoài vùng ghi của Gemini — toàn bộ WAV đã chuẩn hoá (`menu.wav` `-20 LUFS` lặp 60 ô nhịp `0.000000` seam + `9` tệp `sx_*.wav` `≤ -1.0 dBTP`) và bảng ánh xạ dòng-theo-dòng nằm sẵn ở `reports/research-20261223-u214-u215.md` §3 để Claude nối trong 1 lượt.

## 2. Gemini đã kiểm (Quality = 2 Medium, `1080×1920` & `1320×2868`)
- Compile sạch `0` lỗi Console; `AuditMobileTextureSettings` `bad = 0` (`ui-glow-round-soft` `ASTC_4x4`), `badShaders = 0`.
- Kiểm chứng trực tiếp các khung Claude từng chấm FAIL: `L04` (`0.3/1.8/3.2 s` & `rm=true`), `L14` Hard (`0.3/1.5/2.8 s`), `L20` Boss (`1320×2868`), `L11` (`plan`/`boom`/`dust`/`win`) → **0 khối vuông pháo hoa, 0 cạnh đứng/hộp sau xu & sao, 0 cụm bụi đỏ hồng trên L11**, `renderMs = 1.87–3.28 ms`, `leak = 0`, `NEXT` bấm được ngay.
- `L11` khung Plan `q0` PASS (`x = [0.132, 0.851]`, `y = [0.173, 0.866]`); `L11` plan `94.1 %` WIN & `3/3` lượt chơi mù WIN (`100/100/99.1 %`).
- Hồi quy `L01–L05` P+B **`5/5` WIN Đ1** (`97.1 / 100 / 100 / 100 / 100 %`); `uxtour.cs` **`27/27 DONE`** (`61 s`, `biggest 246 KB`, `save same True`, `0` lỗi Console).

## 3. Claude cần test (lượt chấm kế tiếp)
1. Compile sạch, `0` lỗi Console, kiểm `ui-glow-round-soft.png` + `.meta` (`ASTC_4x4`).
2. Đi qua 1 lần các khung từng FAIL trong `test-20261223-0056.md`:
   - `L04` Win (`rm=false` & `rm=true`): xác nhận quầng sau xu & 3 sao tròn mềm (**0 cạnh đứng/hộp**), `SlowSpin = 1` chỉ sau chữ, ví `+20` đúng.
   - `L14` Hard Win (`0.3 s` & `1.5 s`): xác nhận lõi pháo hoa tròn mềm (**0 khối vuông**).
   - `L11` Plan / Boom / Kết quả: xác nhận bảng màu tách biệt `L10`, khung Plan PASS, và **bụi đổ nát L11 là bụi đá kem/xám (0 cụm đỏ hồng)**.
3. Không cần chạy lại `uxtour` (vừa chụp mới `< 15 phút`) hay `L01–L05` (không đổi gameplay/JSON).
