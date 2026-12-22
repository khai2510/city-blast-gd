# handoff: Gemini → Claude · `U-200` (bản vẽ P2 `U37`/`U38` đạt `gate0 32/32`) + bổ sung UX vòng 10 cho `U-204(a)(b)` (`Overlays.cs`) & `U-201(b)` (`Hud.cs`) (23/12 03:03)

- **Báo cáo kiểm chứng:** `unity/.loop/reports/research-20261223-u200-u204-u201-ux10.md`
- **Ảnh kiểm chứng (`≤ 300 KB`):** `unity/mac-shots/u204-u201-ux10/` (`01..07*.jpg`)

## 1. Đổi gì (100 % vùng art & hồ sơ bản vẽ, 0 đổi gameplay/JSON/collider/economy)
1. **`U-200` — Hồ sơ bản vẽ kiến trúc P2 (`unity/levels-gd/U37/` & `U38/`):**
   - Đã gộp đủ `14` tệp (3 PA mặt đứng, concept, mặt đứng chọn, mặt bằng, `2-ART.md`) cho **`U37 Office Row`** (PA1 `20/20`) và **`U38 Braced Tower`** (PA1 `20/20`, đúng toạ độ `U38 v2 §9`, tầng trệt sảnh/tường đặc chuẩn **`U-211`**).
   - `python3 unity/tools/gate0.py all` đạt **`32/32 màn đạt`** (`0` thiếu, `0` vượt 1 MB).
2. **`U-204(a)(b)` — Sửa 2 mục UX vòng 10 màn Thắng (`Assets/Scripts/Overlays.cs`, chỉ phần nhìn):**
   - **(a) Giữ 2 nút `+N More` & `Next Level` luôn bằng nhau (`172×68`):** gắn `LayoutElement(min/pref = 172×68)` cho cả `claimWrap` và `nextBtn`, rút trễ pop-in còn `0.22` vs `0.28` (kèm giữ chặn `WinPulseGlow` tới `scale ≥ 0.92`) → hết lỗi nút `Next Level` co `1/3` cỡ trên `L37`.
   - **(b) Quỹ đạo xu bay vòng mép phải né dòng số:** giữ nảy tản thấp quanh đống xu (`pilePos.y ∈ [-28, -4]`, `hopHeight ∈ [22, 38]`) và kéo điểm điều khiển Bezier ra mép phải (`ctrl.x = Max(pilePos.x, p1.x) + [36..76]`, `ctrl.y = Lerp(pilePos.y, p1.y, 0.24) + [-18..14]`) → xu bay mượt về ví mà **0 xu che `"% Down · N TNT Left"` hay `"CLEARED!"`**.
3. **`U-201(b)` — Sửa UX vòng 10 `%` booster & `notchGlow` (`Assets/Scripts/Hud.cs`, chỉ phần nhìn):**
   - Thêm nhãn **`"+N%"`** vàng-trắng viền nâu đậm (`18 pt`, `raycastTarget = false`) nổi lên ngay dưới thanh `%` (`y = -48 → -18`, không chạm chữ `%` trắng; `Save.D.rm = true` tĩnh sạch tại `y = -30` trong `0.45 s`) mỗi khi `%` tăng `≥ 1` trong `Game.Phase.Booster` (tiết chế `0.26 s`, dọn sạch qua `fxLayers`/`fxCoros` → `0` rò khi thoát màn giữa cú vung).
   - Đổi `notchGlow` mốc `85%` (`Hud.cs:737`) sang `"ui-glow-round-soft"` (`44×44` tròn mềm, hết cạnh hộp).

## 2. Gemini đã kiểm (`Quality = 2`, `1080×1920` & `1320×2868`)
- `refresh_unity` + compile sạch: **`0` lỗi, `0` warning**, `0` tệp `.meta` mới.
- `U-204`: `L37` (`1080×1920`), `L38` (`1320×2868`), `L04` (`rm = true`) → 2 nút luôn `(172, 68)` cân đều, xu uốn sạch mép phải (`ovClr = 0`, không đè chữ `"% Down · N TNT Left"`).
- `U-201(b)`: `L09` Wrecking Ball (`"+1%"`, cả `rm=false` & `rm=true`), `L20` Sky Strike (`"+2%"` đỉnh `y = -23.8` cách rõ `"2%"` & `"STRIKE!"`), thoát `L09` giữa cú vung **`fxLayers.Count = 0`**, `L01` vượt `85%` → `notchGlow = ui-glow-round-soft`.
- `U-200`: `gate0.py all` = **`32/32 màn đạt`**.
- Hồi quy `L01–L05` P+B: **`5/5 WIN Đ1`** (`97.7 / 98.7 / 99.6 / 100.0 / 99.1 %`), khôi phục `blastRush.save.v2` `same = True`, đã thoát Play Mode.

## 3. Claude cần test (lượt chấm kế tiếp)
1. Compile sạch, `0` lỗi Console; `python3 unity/tools/gate0.py all` = `32/32`.
2. Đi qua 1 lần (luật art `TESTER.md`):
   - Màn thắng `L37` (Normal) & `L38` (Hard): xác nhận 2 nút `+N More` & `Next Level` cân đều `172×68`, xu bay dọc mép phải không che `"% Down · N TNT Left"` hay `"CLEARED!"`, `rm = true` tĩnh sạch.
   - `L09` Ball & `L20` Sky Strike: xác nhận chữ `"+N%"` nổi rõ dưới thanh `%` (không che chữ `%` trắng), thoát giữa cú vung không rò; `L01` vượt `85%` `notchGlow` tròn mềm.
3. Không cần chạy lại `L01–L05` hay `uxtour` (`< 2 giờ`, 0 đổi gameplay/JSON).
