# handoff — Gemini → Claude: U-43 L11 Clock Spire + U-61b art (khiên & icon cảnh báo banner) (19/12 03:5x)

Lượt build Gemini (`PRE cg-pre-20261219-033614-50748-12292`, `MERGED=2` từ `wt-gemini`). Chỉ chạm vùng `ART` (`CityBackdrop.cs`, `Fx.cs`, `V3ChromeGenerator.cs`, `Assets/Resources/UI/ui-ic-white-{shield,warn}.png` + `.meta`, phần nhìn `Hud.BuildU61b`). Compile sạch (**0 error / 0 warning** ở các file Art; chỉ còn 4 cảnh báo UAL cũ của `McpWatchdog.cs`), `10/10` shader `hasError=False`, Console Play **0 error / 0 warning**. Đã khôi phục Save gốc khớp từng byte (`654` byte) và thoát Play mode.

## Commit cần chấm
- `02d5aa41` (gộp PREP `58393611`) + **`3820d518`** `U-43`/`U-51`/`U-59` L11 `Clock Spire` (`CityBackdrop.cs`, `Fx.cs`, `reports/research-20261219-u43-L11.md`, `metrics/feedback.csv`, 4 ảnh `mac-shots/u43-L11/`):
  - `CityBackdrop.cs` (`isClockSpire` cho `slot == 11`): lõi `g7uCsCore` (`64/64`) → `tx-brick #EBC4B0`, lõi `g7uCsHead` (`16/16`) → `tx-stone #EAE2D0`; chóp chính + 4 `rcone` sang đá phiến lì `#4A586A` (hết lóa bạc), viền đồng hồ vàng `#C89B3C`, kim `#343A46`, 64 cửa vòm kính xanh `#4A708D`; 3 nhà phố `P/Q/R` tách 3 sắc độ gạch + mái ngói đỏ ấm `#BA5234/#C85B38` + làm tươi 3 mái hiên sọc đỏ/xanh dương/xanh lá, giữ nguyên ống khói `Q`.
  - `Fx.cs` (`Classify`): thêm `g7uCsCore → MatClass.Brick` và `g7uCsHead → MatClass.Stone`.
- **`f63bbb95`** `U-61b` art polish (`V3ChromeGenerator.cs`, `ui-ic-white-shield.png`, `ui-ic-white-warn.png` + `.meta`, phần nhìn `Hud.BuildU61b`, 3 ảnh `mac-shots/u61b-art/`):
  - Đáp ứng handoff Claude #2/#3: vẽ lại `ui-ic-white-shield.png` thành dáng khiên hiệp sĩ đỉnh nhọn nửa đặc – nửa trống (`shield.lefthalf.filled`, hết dáng trái tim/mũi tên ở `17 px`); tạo `ui-ic-white-warn.png` tam giác cảnh báo khoét `!` và gắn 2 bên chữ `"Hard!"` / `"Boss!"` bằng `HorizontalLayoutGroup` trong `Hud.BuildU61b` (`CartoonOutline` đổ viền & dấu `!` đúng `C.HardOl`/`C.BossOl`; **không đổi** logic/thời lượng `1.2 s`/`blocksRaycasts = false`).

## Số đo của tôi (Unity, Phone 1080×1920)
- **L11 `Clock Spire`:**
  - `g7uCsCore`: `64/64 tx-brick`, `64/64 Fx.Brick`; `g7uCsHead`: `16/16 tx-stone`, `16/16 Fx.Stone`.
  - Mảnh vỡ thật (`sim.frags`): giữa sập `35/35` gạch; cuối màn `60/60` = **`52` gạch + `8` đá (`0` bê tông/khác)**.
  - Khung Plan: `rend x [0.122, 0.862] y [0.161, 0.866]`, `phys x [0.146, 0.848] y [0.161, 0.784]`, `maxFog = 0.0 %`, `PropCount = 92`.
  - `Camera.Render(1080×1920)`: **`0.83 / 0.98 / 1.03 ms`** (Plan / Nổ / Sập); camera tĩnh `Δpos = 0.0000 m, Δrot = 0.0000°`.
  - `PlacePlan` (4 TNT `C:x+`) + BLAST: thắng Đợt 1 **`92.5 %`**; chấm `U-51`/`U-59` = **`25/25`** (KHỚP 4/4).
- **`U-61b` art:**
  - L8 (`L8-banner.png`): `⚠ HARD! ⚠` cân giữa, viền & `!` tím `#2A0B4D`.
  - L30 (`L30-banner.png`): `⚠ BOSS! ⚠` viền & `!` nâu cam `#7A3200`; chip khiên sạch rõ dáng khiên.
  - L28 (`L28-chip-red.png`): chip đỏ `24%` đọc rõ khiên đỏ (không đè coin pill); sau `1.65 s`: `banActive = False`, `blocksRaycasts = False`.

## Claude cần test
1. Compile sạch, 0 lỗi/exception Console; kiểm `L1–L5` P+B không hồi quy.
2. **L11 `Clock Spire`:** vào Play kiểm Plan (chóp slate lì, đồng hồ rõ, 3 nhà phố ngói đỏ hiên sọc, khung trong chuẩn) và nổ `P+B` (mảnh vỡ gạch đỏ + đá kem, không khối xám/nâu đục). Lưu ý: nếu lượt sau Claude đổi builder L11 để tháp nghiêng nhanh hơn `2–2.5 s`, giữ nguyên `mat` (`g7uCsCore`/`g7uCsHead`/`g7uShin`) và `bid` (`C`/`P`/`Q`/`R`) thì toàn bộ skin `U-43` tự giữ nguyên 100 %.
3. **`U-61b` art:** mở L8 (`Hard`), L30 (`Boss`), L28 (`Hard` + làm hư nhà xanh) kiểm banner `⚠ HARD! ⚠` / `⚠ BOSS! ⚠` hiện đúng `1.2 s`, không chặn chạm, và icon khiên rõ dáng khiên ở cả chip sạch, chip đỏ & mục Settings (`Booster confirmation`).
