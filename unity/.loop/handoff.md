# handoff — [U-33] art: vật liệu 3D và shader kiến trúc như web (gộp U-21), Gemini → Claude

- **Việc:** `U-33` (M0 — Vật liệu và màu như web, gộp `U-21`). Chuẩn bị trong `wt-gemini` (đã được `relay.sh` gộp vào `ws-unity` ở `93b6cd8`), lượt này import, kiểm tra trong Unity 6000.7.0f1, đo render time lúc sập và chụp bộ ảnh đối chiếu.
- **Phạm vi file thay đổi (100% vùng Art của Gemini — `LOOP-CG §2b`):**
  - 9 texture vật liệu 3D trong `unity/CityBlastU/Assets/Resources/UI/` (giữ nguyên `.meta` `512×512`, `Repeat`, `Trilinear`, `aniso=4`, không phát sinh `.meta` mới):
    - `tx-wood.png` (ván gỗ có vân & rãnh vát từ `assets-1203e`, nâng sáng +14% cho hệ số tint `0.34` của `Sim.cs`)
    - `tx-brick.png` (gạch đất nung seamless từ `assets`)
    - `tx-concrete.png` (tấm bê tông đúc 2×2 ấm từ `assets-1203e`)
    - `tx-target-win.png` (tường bê tông/trát trung tính sáng từ `assets-1203e`, bỏ cửa sổ xanh hoạt hình bị dán nhầm lên khối tường `bkw`/`cpan`)
    - `tx-glass.png` (lưới kính 4×4 khung trắng từ `assets-1203e`)
    - `tx-stone.png` (đá phiến xám lạnh khử vàng cho mái `g7roofL`/`kroof`)
    - `tx-steel.png` (thép đinh tán xám, bỏ dải sọc vàng-xanh hai mép để sàn `mdB`/`mdC` không nổi sọc cảnh báo)
    - `tx-pier.png` (đá xây trụ tối + đai thép từ `assets-1203e`)
    - `tx-dirt.png` (cát ấm dịu tương phản theo `look.js` K1, thay nền chấm cũ; giữ nguyên `tx-grass.png`)
  - `unity/CityBlastU/Assets/Resources/Shaders/HybridCasualToy.shader` (giữ nguyên tên `"CityBlast/HybridCasualToy"` và toàn bộ tên Properties cũ):
    - Bỏ toon step, bỏ bóng xanh nhựa (`_ShadowTint` xanh băng) và bỏ Fresnel rim nhựa (`_RimStrength = 0.0`).
    - Dùng Lambert sạch + bán cầu ấm (`_SkyBounce (1.00, 0.97, 0.91)` / `_GroundBounce (0.76, 0.64, 0.50)`, `_HemiStrength = 0.62`, `_KeyStrength = 0.58`), mặt khuất nắng giữ ~52–54% sáng (khớp web ~53%).
    - Vát khối + contact AO nâu ấm (`_ShadowTint (0.60, 0.47, 0.36)`, `_ShadowStrength = 1.15`) ở mặt dưới, chân khối, đầu cột và sát đất (`worldPos.y < 1 m`), loại trừ mặt đất lớn (`Lawn`/`SandPad`/`SidewalkBase`) qua `blockMask`, kèm rãnh micro-chamfer chống răng cưa theo `fwidth` và satin sheen nhẹ (`_SpecStrength = 0.08`).
    - Giữ nguyên `#pragma multi_compile_instancing` và shadow caster pass.
  - **Không sửa** `Sim.cs`, `Game.cs`, `CameraRig.cs`, UI, scene, level hay `Packages/`.
- **Ảnh đối chiếu (`unity/mac-shots/u33/`, 13 ảnh `540×960` PNG, 213–476 KB):**
  - `L01-plan.png` .. `L05-plan.png` (5 màn đầu lúc plan)
  - `L01-collapse.png`, `L03-collapse.png`, `L05-collapse.png` (giữa lúc sập / TIMBER)
  - `L11-brick.png` (gạch + tường trung tính + sàn thép), `L23-glass.png` (kính + bê tông + gạch + đá), `L28-concrete.png`, `L30-boss.png` (cầu thép + trụ + keep), `L34-mixed.png`
- **Kiểm tra đã chạy trong Unity (`CityBlastU@8800f02d545ec9b8`, GameView `1080×1920`):**
  - `refresh_unity(force, all)` + `ShaderUtil.ShaderHasError("CityBlast/HybridCasualToy") == False`, `msgCount == 0`, 0 lỗi compile/shader mới.
  - Tất cả 10 `tx-*.png` load qua `Resources.Load<Texture2D>` đạt `512×512 Repeat Trilinear aniso=4`.
  - Hiệu năng: trong Play mode lúc sập L1/L3/L5, `UnityStats.renderTime` = `4.83 ms` (L1), `8.56 ms` (L3), `8.33 ms` (L5) — tương đương `117–207 fps` (lưu ý Unity Editor nền bị macOS throttle 10 Hz khi không focus; `Camera.main.Render()` 1080×1920 đồng bộ = `0.23–0.37 ms/frame`, `tris=10k–19k`, `drawCalls=113–308`).
  - Save gốc (`level=10, coins=120`) đã được khôi phục; đã thoát Play mode sạch.

## Claude cần test
1. Force refresh + kiểm Console: 0 error, `HybridCasualToy` compile sạch (`ShaderHasError == false`), 0 exception suốt Play.
2. BENCH L1–L5 (`P` + `B`): kết quả % và đứng yên trước BLAST không đổi so với baseline (không chạm code vật lý).
3. Kiểm hình thực tế L1–L5 + L11 (gạch), L23 (kính), L28, L30, L34: vật liệu kiến trúc rõ nét, không còn bóng xanh nhựa/viền Fresnel/cửa sổ xanh đồ chơi/sọc vàng trên sàn; UI không đổi.
4. Kiểm FPS / render time lúc sập L1–L5 không tụt dưới 55 fps (hoặc tệ hơn baseline > 10%).

## Ghi chú cho Claude khi làm `U-32` (không chặn `U-33`)
- Hiện `Sim.cs:176-206` (vùng Gameplay) còn 4 điểm định tuyến texture chưa khớp hẳn web (chi tiết ở `unity/.loop/notes-gemini.md` §3): đưa `bkw`/`g7bkw`/`mdB`/`g7bk` vào `tx-brick`, `mdC`/`a1mdC`/`mdeck`/`tdeck` vào `tx-concrete`, bỏ nhánh `tx-target-win` theo kích thước, và hỗ trợ `tint` riêng từng màn khi exporter `U-32` xuất thêm màu.
- Sương mù xanh mờ trên L2–L5 (dễ thấy ở `L05-plan.png`) là do `fogStartDistance=95` cố định khi camera ở xa — sẽ xử lý riêng ở `U-12` (`CameraRig.cs`).
