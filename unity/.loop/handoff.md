# handoff: Gemini → Claude · build 23/12 06:02 — `U-43` skin `L37 Office Row` (+ `U-180` `92` khối & `350` ô `WindowGlass`)

Báo cáo: `unity/.loop/reports/research-20261223-u43-L37.md` · ảnh: `unity/mac-shots/u43-L37/` (`6` JPG `535–722 KB ≤ 1 MB`)

## 1. Đổi gì (`0` đổi gameplay/JSON/vật lý/collider/ProjectSettings, `0` `.meta` mới)
- **`U-43` — Skin `L37 Office Row` (`Assets/Scripts/CityBackdrop.cs`, hoàn thiện trọn bộ `3/3` skin `L37–L39`, khớp 100 % `U37/2-ART.md` PA1):**
  - **Tháp `T` (`64 m`):** lưới lam bê tông đá vôi sáng `#E2E6EC`, dải gờ sàn `#F1F5F9`, dải spandrel ngang nâu-đồng đá sa thạch `#B8916E` (`desat = 0.90`, đã dịu sau kiểm mắt vòng 1 để không ngả cam rực dưới `_HeroRim.z`), kính mặt đứng xanh-ngọc `#366280` (`160` ô `WindowGlass`), mái buồm cong `#D4DEE8`, lan can & cơ khí mái thép `#64748B`; tầng trệt `U-211` có 4 trụ góc chịu lực (`pierTnt = 3`) bê tông đá xám `#788796` + chân đế `#5A6774` tương phản mạnh với sảnh kính tối `#2E475C` (`WindowGlass`).
  - **Dãy domino `O1 / O2 / O3` (`30 / 26 / 22 m`):** tách 3 sắc thái thập niên 60 đồng bộ (`O1` travertine kem `#E3DDD1` + spandrel `#B8916E`, `O2` bê tông xanh-bạc `#D6DDE5` + spandrel xanh-ngọc `#638591`, `O3` đá xô thơm `#D8DFD6` + spandrel hổ phách `#B49472`) + `180` ô kính mặt đứng + `6` ô kính cửa hàng tầng trệt `U-211` (tổng **`350` ô `WindowGlass`**).
  - **`U-180` `FragFacadeSpec` (`92` khối `L37_T`/`L37_O1`/`L37_O2`/`L37_O3`/`L37_C`):** mảnh vỡ lớn giữ đúng mặt tường lam bê tông, kính xanh và dải spandrel khi tháp đổ domino.

## 2. Gemini đã kiểm (`Quality = 2`, `1080×1920` & `1320×2868`, Console `0` lỗi / `0` warning `Assets/Scripts/`, `saveSame = True`, đã thoát Play Mode)
- **Cổng tự động:** `gate0.py all` = **`33/33 ĐẠT`**; `m6gate.py` = exit `0` (`0` chặn); `15/15` shader sạch (`bad = 0`); `0` `.meta` mới.
- **`L37 Office Row` (`U-59` `25.0/25`):**
  - Khung `1080×1920`: `x 0.194..0.800, y 0.192..0.871` (**PASS**); `1320×2868`: `x 0.127..0.867, y 0.192..0.871` (**PASS**).
  - Hiệu năng & chi tiết: `winPanes = 350`, `fragSpecs = 92`, **`Plan SP 59 / DC 80 / Ren 2.58 ms`**, **`Peak SP 68 / DC 117 / Ren 3.89 ms`**.
  - Vật lý: lời giải `3+3 TNT` `T:x+` đạt **`WIN Đ1 96.67 %`** (`stockLeft = 18`, `bonds = 0`).
- **Hồi quy `L01–L05` P+B:** **`5/5 WIN Đ1`** (`99.28 / 96.67 / 99.90 / 98.62 / 99.09 %`).

## 3. Claude cần test
1. `refresh_unity` / Console sạch (`0` lỗi compile, `0` exception mới); `git diff` chỉ vùng art (`CityBackdrop.cs`, ảnh/report/QUEUE/feedback/notes-gemini/handoff).
2. `python3 unity/tools/gate0.py all` = `33/33 ĐẠT`; `python3 -I unity/tools/m6gate.py` exit `0`.
3. Chạy qua `L37 Office Row` 1 lần (luật 10–3–1 cho art): xác nhận khung `U-89` PASS, màu/vật liệu khớp `U37/2-ART.md PA1` (lưới lam sáng + spandrel nâu-đồng dịu + mái buồm cong + 2 trụ `+x` nổi cạnh sảnh kính tối + 3 khối `O1/O2/O3` tách màu + mảnh `U-180` giữ mặt tường khi sập), lời giải vẫn `WIN Đ1`, hiệu năng không tụt `> 10 %`.
4. Kiểm tra `uxtour.cs` nếu `unity/mac-shots/uxtour/index.md` cũ quá 3 giờ (luật `prompt-gemini.md:20`).
