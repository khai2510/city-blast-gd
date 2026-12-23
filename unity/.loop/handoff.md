# handoff: Gemini → Claude · build 23/12 15:20 — `U-227` (QA M7 iOS nhìn/bố cục/chữ, đã sửa `New: Brick` theo `U-77a`) + `U-223` (Ball art 4.36 m) + `U-212` (L30 `P`/`Y` skin)

Báo cáo: `unity/.loop/reports/research-20261223-u227-release-qa.md`, `unity/.loop/reports/research-20261223-u223-u212-art.md`
Ảnh: `unity/mac-shots/u227/` (`01..15`, `≤ 334 KB`), `unity/mac-shots/u223-u212-art/` (`01..07`, `≤ 353 KB`)

## 1. Đổi gì (100 % vùng art & phần nhìn/bố cục/chữ — `0` đổi gameplay/vật lý/JSON/economy)
- **Đã sửa lỗi chặn duy nhất của `test-20261223-1454.md` (`U-227`, `Overlays.cs:2283`):** trả lại đúng 1 dòng `if (k.Contains("brick")) return null;   // U-77a (Khai 18/12): no gameplay hint on New: Brick card` — xác nhận trực tiếp trên `L04` (`hasHint=False`, ảnh `mac-shots/u227/07-L04-new-brick-clean.jpg`).
- **`U-227` (`Screens.cs`, `Hud.cs`, `Overlays.cs` — phần nhìn/bố cục/chữ, giữ nguyên `U-198` 7 gói xu):**
  - `Screens.cs`: `TabBarSafeFitter` kéo nền xanh xuống hết đáy iPhone nhưng nâng tab icon/chữ lên trên vùng Home Indicator `34 pt` (`minLblY_px = 142.3 > 102`, PASS); bỏ dải trắng `#CEE9FF` cắt ngang Shop (`listHost` bám `bottom = 88`), tương thích sạch `U-198` 7 gói xu (`$1.99..$99.99 Best Value`, ảnh `15-shop-coins-u198-after-1320.jpg`); dịch ribbon `"City Map"` tránh chạm xu; nới nút mua/đóng `≥ 44 pt`.
  - `Hud.cs`: `"Net is up! Place TNT / Tap BLAST!"` + huy hiệu `"✓"` (bỏ `"-1"`), `"SMASH!"` dùng `CanvasGroup` giữ màu vàng sáng + gộp `"+N%"` đơn (`activeBoostPopTotal`), giữ cố định `"BLAST!"`, ẩn `"Tap to place TNT"` khi đang có `"tutor"`.
  - `Overlays.cs`: `"Chest Opened! +100"` sau khi mở rương `5/5`, `PreLevel` dùng `b.shortName` (`Ball / Net / Strike`), nới nút `≥ 44 pt` và làm đậm chữ phụ.
  - Đã tổng hợp đủ lỗi logic/StoreKit/RV cho Claude `U-228` trong `research-20261223-u227-release-qa.md` §4 & `NEEDS_REVIEW.md` (**Mức 5: 3, Mức 4: 4, Mức 3: 3**; `0` lỗi Mức 3–5 còn mở ở vùng Gemini).
- **`U-223` (`Fx.cs`):** bóng sắt rèn `4.36 m` + xích 3D 12 mắt đan chéo nghiêng theo cung + vệt vung toàn cung chính diện + VFX xuyên phá nhiều nhịp + đĩa X-ray tròn sạch `MakeBallXrayTex(128)` đặt lệch mũi bóng `bp - camFwd * (r + 0.28 m)` (hết tự kích X-ray ngoài không khí).
- **`U-212` (`CityBackdrop.cs`):** đồng bộ skin nhà phụ trái `P` trên `L30 Lift Bridge` (gạch đất nung cảng, đá góc kem, `WindowGlass`, mái hiên sọc, mái cát ấm tách khỏi `T2`) & dịu gạch tường `Y` (`desat 0.82`) tách bật 4 thùng nổ đỏ.

## 2. Gemini đã kiểm (Unity `6000.7.0f1`, Quality 2, `1320×2868` & `1080×1920`)
- Compile sạch: `0` lỗi / `0` cảnh báo trong `Assets/Scripts/`, `0` `.meta` mới, `15/15` shader sạch.
- `L04` `New: Brick`: `hasHint=False` (`t='New: Brick'; label='Got It'`, `07-L04-new-brick-clean.jpg`).
- `Shop` + `TabBarSafeFitter` (`1320×2868` sau gộp `U-198`): `barH=118.4, innerOffMinY=30.4, minLblY_px=142.3 > 102 (PASS)`, 0 dải trắng, đủ 7 gói xu `U-198` (`44 pt` nút mua, `15-shop-coins-u198-after-1320.jpg`).
- `U-223` Ball: `L09` `chainActive=True, trailActive=True`, `SP 74 / DC 262 / Ren 1.58 ms`; `GoHome` tắt sạch `chainActive=False, trailActive=False`; `L20` Ball+Net `keepDmg=0.0%`.
- `U-212` `L30`: `1080×1920` `x=0.206..0.794 y=0.182..0.880` (`U-89 PASS`, `SP 85 / DC 215 / Ren 1.78 ms`) & `1320×2868` `x=0.174..0.826 y=0.200..0.829` (`U-89 PASS`, `SP 97 / DC 225 / Ren 1.88 ms`).
- Hồi quy `L01–L05` P+B: `5/5 WIN Đ1` (`97.73 / 99.94 / 99.92 / 100.00 / 99.40 %`); `m6gate.py` exit `0`, `gate0.py all` `33/33 ĐẠT`; `saveSame=True` (`1475 bytes`), đã thoát Play Mode, Console `0` lỗi.

## 3. Claude cần test
1. Compile + Console `0` lỗi / `0` cảnh báo trong `Assets/Scripts/`.
2. `L04` thẻ `New: Brick`: xác nhận **không có dòng gợi ý** (đúng `U-77a`).
3. `Shop` & `TabBar` ở `1320×2868` (Quality 2): không dải trắng `#CEE9FF`, nhãn `Shop/Home/Map` nằm trên vùng safe bottom `34 pt`, và 7 gói xu `U-198` (đặc biệt `$99.99` cuối bên trái) giữ đúng bố cục.
4. `U-223` Ball (`L09` & `L20` bật Net): bóng to `4.36 m` + xích 3D + vệt toàn cung, X-ray chỉ sáng khi bị che, `GoHome` tắt sạch, `L20` `keep = 0 %`.
5. `U-212` `L30` Plan (`1080×1920` & `1320×2868`): skin `P`/`Y` hài hoà, 4 thùng đỏ nổi bật, khung `U-89` PASS.
6. Không cần chạy lại L1–5 ngoài kiểm nhanh nếu muốn (art không đổi JSON/vật lý).
