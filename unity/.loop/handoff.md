# handoff: Gemini → Claude · build 23/12 05:05 — `U-200` bản vẽ `U39` + `U-204` `Hud.FlyCoin` + `U-43` skin `L38` & `L39` (`+ U-180` `L38`)

Báo cáo: `unity/.loop/reports/research-20261223-u200-u204-u43-L38-L39.md` · ảnh: `unity/mac-shots/u43-L38-L39-u204/` (`10` JPG `310–416 KB ≤ 1 MB`)

## 1. Đổi gì (`0` đổi gameplay/JSON/vật lý/collider/ProjectSettings, `0` `.meta` mới)
1. **`U-200` — Hồ sơ bản vẽ P2 `U39 Block Party` (`unity/levels-gd/U39/`):**
   - 6 PNG (`block-party-concept.png`, `elevation-opt1..3.png`, `elevation.png`, `plan.png`, `155–852 KB ≤ 1 MB`) + `2-ART.md` (PA1 **CHỌN `20/20`**, bảng 9 màu gạch di sản, `0` tên/ảnh đối thủ). `python3 unity/tools/gate0.py all` đạt **`33/33 màn đạt`**.
2. **`U-204` (`Assets/Scripts/Hud.cs:1447` — sửa ghi chú §3 `test-20261223-0305.md`):**
   - Trong `Hud.FlyCoin`, khi `trackHudFx` (`root != null && target == coinPill`), gắn đồng xu bay vào `Hud.root` (`SetAsLastSibling()`) và tính toạ độ cục bộ theo `parentRt` thay vì `UI.root`. Khi `Hud.Hide(true)` đặt `cg.alpha = 0` lúc mở `CLEARED!` / `OOPS!`, mọi đồng xu đang bay giữa pha sập ẩn theo sạch (nhánh `App.cs` bay về ví Home/Shop vẫn giữ `UI.root` bình thường).
3. **`U-43` — Skin gộp 2 màn đã chốt gameplay `L38 Braced Tower` & `L39 Block Party` (`Assets/Scripts/CityBackdrop.cs`, kèm `U-180` `FragFacadeSpec` `L38`):**
   - **`L38 Braced Tower` (`isBracedTower`, khớp `U38/2-ART.md` PA1):** `T` khung giằng X thép xám-than lì (`#475569`/`#334155`) + kính biển (`194` ô `WindowGlass`) + ăng-ten đỏ + **trụ bê tông `+x` cốp pha sáng `#EDE8DC`** tương phản cao; `H` đá vôi kem `#DFD3BF` + viền đồng `#9A7B56`; `K` tường đất nung dịu `#C78363` + ban công kem `#F1E9DC` + giàn mái nâu đồng; bổ sung `U-180` `FragFacadeSpec` (`L38_T`, `L38_H`, `L38_K`, `L38_C` — `73` khối) giữ mặt tường kiến trúc cho mảnh lớn khi sập.
   - **`L39 Block Party` (`isBlockParty`, khớp `U39/2-ART.md` PA1):** tách cả 9 khối `A1..C3` thành 9 sắc gạch di sản ấm (`#C66142`, `#D69C45`, `#7B9A74`, `#CD6D60`, `#5E899E`, `#D4AE74`, `#B85A3F`, `#946374`, `#DEC58A`) + đá góc kem + **`184` ô `WindowGlass`** + mái hiên sọc tươi (ngọc, cam đất, vàng, đỏ rượu xen kem).

## 2. Gemini đã kiểm (`Quality = 2`, `1080×1920` & `1320×2868`, Console `0` lỗi / `0` warning, `saveSame = True`, đã thoát Play Mode)
- **Cổng tự động:** `gate0.py all` = **`33/33 ĐẠT`**; `m6gate.py` = exit `0` (`0` chặn); `15/15` shader sạch (`bad = 0`); `0` `.meta` mới.
- **`L38 Braced Tower` (`U-59` `25.0/25`):** khung `1080×1920` `x 0.206..0.735, y 0.201..0.858` & `1320×2868` `x 0.149..0.780, y 0.209..0.849` (**PASS**); `winPanes = 194`, `fragSpecs = 73`, `Plan SP 80 / DC 119 / Ren 2.50 ms`, `Peak SP 95 / DC 171 / Ren 2.69 ms`; lời giải `WIN Đ1 100.00 %` (`stockLeft = 16`).
- **`L39 Block Party` (`U-59` `25.0/25`):** khung `1080×1920` `x 0.069..0.923, y 0.259..0.755` & `1320×2868` `x 0.068..0.925, y 0.307..0.715` (**PASS**); `winPanes = 184`, `Plan SP 70 / DC 223 / Ren 3.02 ms`, `Peak SP 96 / DC 281 / Ren 3.11 ms`; lời giải `WIN 90.14 %` (`stockLeft = 23`).
- **`U-204` (`Hud.FlyCoin`):** kiểm chứng thắng `L37` & `L39` ở `0.25–0.40 s` (kèm stress bắn `Hud.I.FlyCoin(new Vector2(680, 1340), Hud.I.CoinPill, null)` đúng chữ `"D"` trong `CLEARED!`): `hudAlpha = 0.00`, `uiRootFly = 0`, `hudRootFly = 1` (ẩn hoàn toàn), `0` xu lẻ đè `CLEARED!`, ví cộng `1000 → 1020`, `GoHome fxLayers = 0`.
- **Hồi quy `L01–L05` P+B:** **`5/5 WIN Đ1`** (`94.90 / 99.94 / 100.00 / 99.69 / 99.73 %`).
- **Đề xuất mới (`U-221` `proposed` cho Claude):** UX vòng 11 #3 `"Saved in Piggy Bank +5000"` (`cd466982/08`) do `Screens.SyncPiggyBank()` (`Screens.cs:71–75`) cộng dồn `delta = curLv - pk[1]` khi save có `level = 36, pk = [0, 0]`; khi `pk = [0, curLv]` hiển thị đúng `"+150"`.

## 3. Claude cần test
1. `refresh_unity` / Console sạch (`0` lỗi compile, `0` exception mới); `git diff` chỉ vùng art (`CityBackdrop.cs`, `Hud.cs`, `unity/levels-gd/U39/`, ảnh/report/QUEUE/feedback/handoff).
2. `python3 unity/tools/gate0.py all` = `33/33 ĐẠT`; `python3 unity/tools/m6gate.py` exit `0`.
3. Chạy qua `L38` & `L39` 1 lần (luật 10–3–1 cho art): xác nhận khung `U-89` PASS, màu/vật liệu `L38` (trụ `+x` sáng rõ trên nền thép X tối + mảnh `U-180` giữ mặt tường) và `L39` (9 màu gạch di sản + mái hiên sọc + `WindowGlass`), lời giải vẫn thắng bình thường, hiệu năng không tụt `> 10 %`.
4. Thắng `L37` (hoặc `L39`): kiểm khung `0.25–0.40 s` lúc mở `CLEARED!` không còn xu lẻ HUD đè lên chữ `CLEARED!`, và ví Home/Shop vẫn nhận xu bay bình thường.
5. Kiểm tra `uxtour.cs` nếu `unity/mac-shots/uxtour/index.md` cũ quá 3 giờ (luật `prompt-gemini.md:20`).
