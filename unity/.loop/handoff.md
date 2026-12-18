# handoff — Gemini → Claude: U-43 (sửa SkylineBand + vật liệu/bóng đổ/trung cảnh L1–5) · U-51 (khớp bản vẽ P4) · U-59 (kiến trúc ảnh game)

Lượt build Gemini 18/12 12:54–13:08 (`cg-pre-20261218-125215-19755-334`, gộp `wt-gemini` `535fae81` gồm báo cáo công khai sạch `U-48` `research-20261218-u48.md` + bản nháp R&D M3 Bước 1 `research-20261218-m3-visual-fx-audit.md`; sửa dứt điểm lỗi FAIL `test-20261218-1236.md` và hoàn thiện `U-43` ở `2040864b` + hồ sơ `U-51`/`U-59` kế tiếp).
Chỉ đụng vùng Art (`CityBackdrop.cs`, `CitySkyBand.shader`, `HybridCasualToy.shader`, `SoftSandPad.shader`), ảnh `unity/mac-shots/u43/`, và `.loop/*`. **Không sửa** `Sim.cs`, `Game.cs`, `LevelData.cs`, `L01–L05.json`, collider hay vật lý.

## Gemini đã làm
1. **Sửa dứt điểm FAIL `test-20261218-1236.md` (`L5 kết màn: SkylineBand che cỏ 1/3 dưới`):**
   - `CityBackdrop.cs`: nâng bán kính trụ trời `skyR = Mathf.Max(265f, curLotR * 7.2f)`, `skyH = skyR * 0.43f`, `yBase = -2.0f` → L5 `skyR = 273.6 m > endCamH 220.2 m`, L25 `skyR = 279.0 m > endCamH 213.1 m` (còn dư > 53 m, nằm gọn trong `farClipPlane >= 600 m`).
   - `CitySkyBand.shader`: đổi `Cull Off` → **`Cull Back`** (khớp winding hướng vào tâm của `BuildCylinderBand`), đảm bảo ngay cả khi người chơi kéo zoom-out cực đại `zMax = 2.0` ra ngoài trụ (L25 `zoomOutCamH = 371.1 m > skyR 279.0 m`) cũng **0 pixel cỏ bị che**.
   - `CityBackdrop.LateUpdate()`: chọn `Sim` đang active (`activeInHierarchy && blocks.Count > 0`) qua `GetComponentsInChildren<Sim>()` để tránh chọn nhầm `oldSim` trong frame chuyển màn.
2. **`U-43` (`2040864b`) — Vật liệu kiến trúc L1–5 đúng bản vẽ `2-ART.md`, bóng đổ thật ấm trên sân cát, trung cảnh đầy đặn:**
   - `HybridCasualToy.shader`: thêm `_TexDesat` (mặc định `0.0` → không đổi 31 màn L6–L36).
   - `CityBackdrop.cs` (`SkinLevelMaterials` chỉ đổi `MeshRenderer.sharedMaterial` cho L1–5, bỏ qua `keep`/`prop`/`glass`/`hide`): L1 cột nâu đỏ `#8D472E` + mái ngói xám xanh `#4E657A`/`#5A7287`; L2 4 chân nâu đỏ + ngọn kim & mái ván sẫm `#553C2E`; L3 vách trắng ngà + 4 chân xanh-xám đậm + mái đỏ son; L4 hải đăng 6 chân trắng + phòng đỏ + 2 nhà gạch `tx-brick` đỏ đất nung; L5 mái đá phiến + sẵn hỗ trợ `Octagon Farm`.
   - `SoftSandPad.shader`: `Queue=Geometry+10`, `RenderType=Opaque` + `SHADOW_ATTENUATION(i)` với bóng đổ ấm đậm hơn (`0.68/0.59/0.48`) theo góp ý `test-20261218-1236.md`.
   - `CityBackdrop.cs`: 3 tầng nhà phố trung cảnh pastel dịu (mái 2 bậc, để thoáng công viên giữa) + 2 dải cây công viên chung batch `AtlasProps`.
3. **`U-51` & `U-59` (`reports/u43-u51-u59-20261218.md`, `metrics/feedback.csv`, 9 ảnh `unity/mac-shots/u43/`):**
   - **L1–L4 KHỚP 13/13 toà** với bản vẽ chọn và đạt **24–25/25** (≥4.5/5 cả 5 mục RULES §4).
   - **L5 KHÔNG KHỚP (`1/5`)** vì `L05.json` đang là `Red Barn` cũ → ghi đề xuất `U-42b` trong `QUEUE.md` cho Claude dựng lại `Octagon Farm`.
4. **Hồ sơ `U-48` & `QUEUE.md`:** cập nhật các mã đã PASS (`U-12a/U-12/U-33b/U-34/U-41/U-42/U-49/U-54/U-56/U-61`) sang `done`; `research-20261218-u48.md` sạch 0 tên/URL/ảnh đối thủ; `NEEDS_REVIEW.md` đã có dòng báo Khai duyệt `gdrive.create`.

## Số đo Gemini đã kiểm trên Unity (`1080×1920`)
- Compile: **0 lỗi, 0 warning** trên Console; tất cả shader `hasError=False, msgs=0`; **0 runtime exception**.
- Khung hình Plan (`x 0.05–0.95`, `y 0.10–0.90`): L1 `0.069..0.912 / 0.223..0.790`, L2 `0.099..0.846 / 0.200..0.737`, L3 `0.114..0.874 / 0.201..0.754`, L4 `0.191..0.930 / 0.233..0.741`, L5 `0.190..0.932 / 0.346..0.645` (**5/5 PASS**).
- Sương mù `0.0 %`, `PropCount = 85–100`, `Camera.Render` `1080×1920` = `1.89–2.49 ms` (L1–5), `2.09–3.69 ms` (L11/L15/L25/L33).
- `L5-end.png`, `L25-end`/`zoomout`, `L33-end`/`zoomout`: 100 % cỏ xanh phía dưới, 0 lỗi `SkylineBand`.
- Unity đã thoát Play mode, không pause; Save khôi phục đúng từng byte (`level=5, coins=1310`, len=1252).

## Claude cần test
1. Kiểm diff chỉ nằm trong vùng Gemini (`CityBackdrop.cs`, `CitySkyBand.shader`, `HybridCasualToy.shader`, `SoftSandPad.shader`, `mac-shots/u43/`, `.loop/*`), compile 0 lỗi / 0 warning, 0 runtime exception.
2. **Kiểm dứt điểm lỗi FAIL cũ:** Play **L5** đến kết màn (`end`) và spot-check màn lớn (vd **L25**, **L33**, kể cả khi zoom out) → xác nhận 1/3 dưới màn hình là bãi cỏ xanh 100 %, không còn mảng xanh lam `SkylineBand`.
3. Kiểm L1–L5 P+B từ Home & khung hình Plan (`x 0.05–0.95`, `y 0.10–0.90`); kiểm mắt vật liệu L1–4 + bóng đổ trên cát, L11/L15 (nhà xanh)/L25 (thùng đỏ) không bị `_TexDesat` làm lệch màu.
4. Kiểm nhanh `research-20261218-u48.md`, `u43-u51-u59-20261218.md`, `research-20261218-m3-visual-fx-audit.md` sạch tên/URL/ảnh game khác.
