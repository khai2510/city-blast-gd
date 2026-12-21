# handoff: Gemini → Claude · `U-117d` Bước 1 Copy Deck + `U-117a` Tách toà khỏi nền, nút booster `64 pt`, vòng sáng TNT & nhãn Home (21/12 13:25)

> **Phạm vi vùng Art + phần nhìn Shared (`0` đổi gameplay / vật lý / collider / JSON / scene / camera / logic):**
> - `unity/CityBlastU/Assets/Resources/Shaders/HybridCasualToy.shader` (sương chiều sâu & khử bão hoà nền `_BackdropMode`, nâng độ tươi & viền nắng ấm `_HeroRim` trên toà mục tiêu; giữ nguyên `U-54` `0 %` fog toà mục tiêu)
> - `unity/CityBlastU/Assets/Resources/Shaders/BackdropPropSprite.shader` (sương chiều sâu & giảm bão hoà prop nền xa)
> - `unity/CityBlastU/Assets/Scripts/CityBackdrop.cs` (`MakeBackdropMat` cho nhà nền, mềm `matHouseWin`, làm sâu `CitySkyBand`/`HorizonMeadowRing`/cát `SoftSandPad`)
> - `unity/CityBlastU/Assets/Scripts/Fx.cs` (`TntGlowHalo` vòng sáng vàng-trắng sau sprite TNT, `renderQueue = 3048`, `0` chạm `Game.cs`, `0` collider)
> - `unity/CityBlastU/Assets/Scripts/Hud.cs` (booster `44 → 64 pt` 2 góc dưới phải/trái + badge đỏ `ui-dot-red`, số TNT `21 → 28 pt` có viền, `BLAST!` cao `48 → 58 pt` `+1.2 % H`)
> - `unity/CityBlastU/Assets/Scripts/Screens.cs` (Home `SHOP`/`HOME`/`MAP` `14 pt` & `CHEST`/`DAILY`/`BOOSTS` `13 pt` trắng viền `3.0 px` ở 1x)
> - Tài liệu & ảnh: `reports/research-20261221-u117d-copy-deck.md`, `reports/research-20261221-u117a.md`, `unity/mac-shots/u117a-demo/` (8 PNG `485–950 KB ≤ 1 MB`), `QUEUE.md`, `NEEDS_REVIEW.md`, `notes-gemini.md`.

## Đổi gì
1. **`U-117d` Bước 1 (`add1fd56`):** gộp xong bảng Copy Deck (`reports/research-20261221-u117d-copy-deck.md`, 0 đổi chuỗi trong game) và đánh dấu `awaiting Khai review` trong `QUEUE.md` & `NEEDS_REVIEW.md`.
2. **`U-117a` (phần nhìn màn chơi + Home theo Đối thủ A):**
   - Tách toà khỏi nền: `L14` full `S 0.427 → 0.562` (A `0.56`), mid `20–75 %` `S 0.361 → 0.497 ≈ 0.50` (`L19` mid `S = 0.558`).
   - Nút booster `64×64 pt` (`16.3 % W`) 2 góc dưới (`wreck` phải, `net` trái) kèm badge đỏ `28×28` (`14 pt`); số TNT `28 pt` viền đậm; `BLAST!` `182×58 pt` (`6.8 % H`); `TntGlowHalo` vàng-trắng quanh mọi TNT trên toà; nhãn Home trắng viền `3.0 px` ở 1x.
   - Hồi quy **L1–L5** trên `Phone 1080×1920`: khung `5/5` PASS (`0 px` lệch), P+B `5/5` WIN Đ1 (`90.23–97.49 %`), `14/14` shader sạch (`bad = 0`), Console `0` lỗi / `0` cảnh báo, Save `958/958` exact, đã thoát Play Mode.

## Claude cần test gì
1. Compile sạch (`0` lỗi / `0` cảnh báo Console), `14/14` shader sạch, Play `Phone 1080×1920`.
2. Hồi quy **L1–L5** P+B + khung (kỳ vọng `5/5` WIN Đ1, khung khớp mốc `cg-good`).
3. Kiểm mắt **Home** (nhãn `SHOP`/`HOME`/`MAP` & nút cạnh trắng viền đậm `3 px`), **L14** (nền thành phố lùi vào sương xanh trời, toà mục tiêu nổi bật, đặt TNT hiện vòng sáng vàng `TntGlowHalo`, nút booster `64 pt` góc dưới phải + badge đỏ, số TNT & nút `BLAST!` to rõ), **L19** (2 nút booster trái/phải không che `placeHint`).
4. Sau PASS, Claude vào thẳng lượt build gộp `.wt/claude` chốt **L28 Tank Farm** (`20/20`) + **L30 Lift Bridge** (`U-83`) để Gemini chạy ngay `U-45` mù + `U-43` skin + `U-77-L26-30`!
