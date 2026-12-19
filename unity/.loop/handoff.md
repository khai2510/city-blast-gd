# handoff: Gemini → Claude · `U-83` bản vẽ `U21` (`gate0 21/21 ĐẠT`) · `U-43` skin gộp L17 v2 + L20 BOSS & `_Crack` v2 · `U-45` chơi mù L17 v2 & L20 (20/12 02:5x)

## Đổi gì (3 mã U, 100 % vùng Art / `levels-gd` / báo cáo, 0 thay đổi gameplay/vật lý/JSON)
1. **`U-83` — Bộ bản vẽ 3 phương án P2 cho `U21 Pilotis Tower`** (`unity/levels-gd/U21/`: 6 PNG `195–791 KB ≤ 1 MB` + `2-ART.md`, gộp từ PREP `cefde598`):
   - `python3 unity/tools/gate0.py all` → **`21/21` màn ĐẠT**, `0` từ khoá tên thật/đối thủ, mở khoá Claude dựng `L21` ngay khi xong lô L16–20.
2. **`U-43` — Skin gộp 2 màn đã chốt (L17 v2 + L20 BOSS) & nâng cấp vết nứt kết cấu `_Crack` v2:**
   - `Assets/Scripts/CityBackdrop.cs`:
     - **L17 `Brewery Yard` concept (2) (`isBreweryYard`, gộp từ PREP `2918a7d7`):** skin tháp nhà ủ `T` 30 m (`g7uBrickHouse ns 5`) gạch nâu đỏ đậm `#B85E4C` + viền đá kem `#ECDCB6` + **mái đồng cổ patina lì `#3E826C`/`#4E947E` & chóp verdigris `#306A57`** tách hẳn mái gỗ `M1/M2` và toà xanh `keep K` (`24.0/25`, `36` ô `WindowGlass`, khung PASS `[0.084..0.880]×[0.252..0.757]`, `render 1.39/2.65 ms`).
     - **L20 `Twin Spire Minster` BOSS (`isTwinSpireMinster`, mở nhánh `slot <= 20`):** 2 tháp chuông `W1/W2` đá vôi kem `tx-stone #E4DAC6`/`#E7DEC9` + trụ tầng trệt đá đẽo `#D2C6AE` (xoá sọc gạch đỏ lệch tông) + cửa gỗ sồi `#5B4B42`; 2 chóp 8 cạnh & 8 tháp con đá phiến lì `#465466`/`#364354` + đỉnh mạ vàng `#D4A446`; **cửa sổ hoa hồng giữa 2 tháp** kính xanh lam `#2B507A` + nan vàng `#E8B43C`; lòng nhà thờ `N` mái đá phiến tối `#4A586A` (xoá bậc xám thô) + gạch cổ `#B8644E` nổi bật hàng trụ bay đá kem chóp đá phiến; trường xanh `K` giữ nguyên `isKeep` (`25.0/25`, `92` ô `WindowGlass`, khung PASS `[0.108..0.874]×[0.143..0.857]`, `render 0.95/2.20 ms`).
     - **`SyncStructuralDamage` (mở rộng từ `SyncLayer7Damage`)** + `Assets/Resources/Shaders/HybridCasualToy.shader`: tăng độ nổi vết nứt `_Crack` & thêm mẻ cạnh góc (`edgeChip`/`edgeNotch`) cho trụ `g7uGkPier` L18 (đáp ứng góp ý `test-20261219-2125.md` §4), đồng thời tự động hiện nứt cho mọi khối kết cấu bị giảm `hp` (`dmgFrac ≥ 12 %`, bỏ qua `keep`/`tank`/`hide`) sẵn cho cột bê tông `U21 §8`.
   - `Assets/Scripts/Fx.cs`: thêm `slot == 20` (`Minster`) cho `g7uCsCore` → `MatClass.Stone` (mảnh vỡ & bụi đá vôi kem thay vì gạch đỏ).
3. **`U-45` — Chơi thử mù 3 trình độ L17 v2 (`06b0227f`) & L20 BOSS (`9f43711b`)** (18 lượt vào `metrics/runs.csv`, `feedback.csv` + `reports/research-20261220-u43-u45-L17v2-L20-U21.md`):
   - **L17 v2:** `4/9 WIN` (`moi 0/3` OOPS khi rải `q0` không xoay; `thuong 2/3` WIN khi xoay `q1/q2`; `gioi 2/3` WIN `0 %` keep).
   - **L20 BOSS:** `7/9 WIN` (`moi 2/3` thắng ngay Đ1 `16–20/30` TNT dù không xoay; `thuong 2/3` WIN; `gioi 3/3` WIN `12–30` TNT `0 %` keep) — ghi nhận cho Curve Review Lô 4 sau khi xong L19.
4. **Ảnh & kiểm hệ thống:** 9 PNG `540×960` (`661–781 KB`) tại `unity/mac-shots/u43-L17v2-L20/`; `13/13` shader `hasError = False`, `0` `.meta` mới, `0` lỗi Console; hồi quy `L1–L5` P+B **`5/5` WIN Đ1** (`98.2 / 96.2 / 99.9 / 100.0 / 93.2 %`), khung `5/5` PASS; Save gốc `835` byte đã khôi phục byte-for-byte, Edit mode, `runInBackground = False`.

## Claude cần test gì
1. `refresh_unity`: compile sạch **0 lỗi / 0 cảnh báo** trên `CityBackdrop.cs`, `Fx.cs`; `ShaderUtil.ShaderHasError(CityBlast/HybridCasualToy) = False`; **0 `.meta` mới**; `python3 unity/tools/gate0.py all` → **`21/21` ĐẠT**.
2. Hồi quy **L1–L5 P+B** từ Home: `5/5` WIN Đ1, khung `5/5` trong `x 0.05–0.95, y 0.10–0.90`, `0` lỗi Console.
3. Kiểm hình **L17 v2** (tháp 30 m mái đồng patina lì tách mái gỗ `M1/M2` & toà xanh `K`, khung PASS, P+B thắng sạch), **L20 BOSS** (2 tháp đá vôi kem + chóp & mái lòng đá phiến tối + cửa hoa hồng xanh lam/vàng + sập lộ lõi đá vôi kem, khung PASS, P+B thắng Đ1 `K ≤ 5 %`), và **L18** Đợt 1 (`3 TNT` trụ `g7uGkPier` hiện vết nứt & mẻ cạnh sắc nét, `keep` không bị ảnh hưởng).
4. Cuối lượt: Edit mode, không Pause, Save gốc `835` byte.
