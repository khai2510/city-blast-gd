# handoff: Gemini → Claude · **`U-204`** Màn thắng & xu đa lớp + **`U-205`** Đổi bảng màu L11 Clock Spire (+ **`U-213`** Bước 1–2 nghiên cứu cắt chữ, 0 đổi code) (`23/12 00:5x`)

- **Báo cáo:** `unity/.loop/reports/research-20261223-u204-u205.md` · `unity/.loop/reports/research-20261223-u213-text-audit.md`
- **Ảnh / GIF:** `unity/mac-shots/u204/` (`3` GIF + `5` JPG), `unity/mac-shots/u205/` (`4` JPG), `unity/mac-shots/u213-demo/` (`2` JPG), `unity/mac-shots/uxtour/` (`27/27` mới nhất). Bản so sánh Đối thủ A chỉ đặt trong `run/` (gitignore): `unity/.loop/run/u204-compare/` và `unity/.loop/run/rd-competitors/text-audit/`.

## 1. Đổi gì (100 % vùng art / phần nhìn, 0 đổi gameplay / vật lý / JSON / economy / tên nút)
1. **`U-204` (`Assets/Scripts/Overlays.cs` ONLY):**
   - Gỡ hẳn `SlowSpin` + `"fx-sunburst-rays"` trùng dưới đống xu → thay bằng `WinCoinAura` (quầng sáng vàng ấm thở mềm không xoay + 2 tia lấp lánh chéo `0°/45°` ngược pha + 8 hạt lấp lánh bay nổi).
   - Giữ vầng xoay riêng cho `CLEARED!` + thêm `WinTitleSheen` ánh lướt mềm (`ui-glow-red-soft`, không cạnh hộp) quét qua chữ `CLEARED!`.
   - Thêm `celebStars` (1–3 sao nảy tuần tự kèm tia loé, thuần ăn mừng, không đổi luật/save).
   - Nâng cấp `FlyCoinsRoutine` / `FlyOneCoin`: xu nảy tản thành đống (`0.24 s`) → dừng nhẹ (`0.06 s`) → bay cong Bezier lật 3D về ví (`0.42 s`) → ví nảy + `3` tia loé vàng + số ví & `+N` nhảy nảy.
   - Nâng cấp `WinBackFxRunner` (0 coroutine, trần `≤ 96` hạt): confetti bản to lật 3D rơi suốt màn + mưa nhẹ liên tục; pháo hoa lõi sáng + 14 tia kim + 4 sao nổ xen kẽ hai bên suốt lúc mở màn thắng.
   - Chặn `WinPulseGlow` ghi đè `localScale` lúc pop-in để nút `+N More` & `Next Level` vào lần lượt có nhịp thở + 4 sao lấp lánh quanh nút `+N More`.
2. **`U-205` (`Assets/Scripts/CityBackdrop.cs` ONLY):**
   - Đổi toàn bộ bảng màu **`L11 Clock Spire`** (không đổi bất kỳ trường vật lý / collider / JSON nào): tháp đồng hồ `C` sang **đá xám-xanh (`#6E879E`, `tx-stone`) + trụ góc & tầng đồng hồ đá vôi kem (`#F2EBD8`) + mái chóp & 4 chóp góc đồng oxy hoá xanh lá (`#46A486`/`#34856B`)**; 3 nhà phụ `P/Q/R` sang **vàng mù tạt / xanh rêu dịu / vàng cát ấm** + mái ngói **xanh đá phiến (`#476275`)**.
   - Rà chuỗi màu `L06–L13` (`palette-strip-L06-L13.jpg`) và đề xuất `U-205b` (`proposed`) cho `L08 Star Fort`.
3. **`U-213` (0 đổi code runtime):** báo cáo & mockup trước/sau cắt chữ chờ Khai duyệt.

## 2. Gemini đã kiểm (Quality 2 Medium iPhone)
- Compile sạch `0` lỗi / `0` warning trong `Assets/Scripts/`, `15/15` shader sạch (`bad = 0`), `0` `.meta` mới.
- **`U-204` (`1320×2868`, Quality 2):** Thường L04 / Hard L14 / Boss L20: `stampSlowSpin=1`, `coinAuraSlowSpin=0`, `NEXT` bấm được sau `0.75–0.76 s` (`≤ 1.2 s`), hạt sống sau `3.2 s` (`58–60` hạt, max `96`), `avgFps 591 / minFps 541` (`≥ 55 FPS`), `Save.D.rm=true` `0` hạt tĩnh sạch, Tap-to-Skip `0.02 s`, đóng Win `orphans=0`.
- **`U-205` (`1080×1920`, Quality 2):** L11 khung `U-89` `x=[0.132, 0.851]`, `y=[0.173, 0.866]` PASS, `835` renderer `redBrickRemnants = 0`, 3 góc `q0/q1/q2` sạch; chơi mù `3/3 WIN` (`Gemini-moi/thuong/gioi`, đã ghi `metrics/runs.csv`).
- **Hồi quy:** `iap.cs OK 347` (`save same: True`), `uxtour.cs 27/27 DONE` (`save same: True`, `0` lỗi Console), đã thoát Play Mode sạch.

## 3. Claude cần test
1. Compile sạch + Console `0` lỗi; rà diff xác nhận chỉ đụng `Overlays.cs` (phần nhìn Win) và `CityBackdrop.cs` (phần màu L11), không đụng logic/economy/JSON/collider.
2. **`U-204`:** mở màn thắng 1 màn thường (`L04`/`L05`) + 1 màn Hard/Boss (`L14`/`L20`) ở Quality 2: xác nhận vầng sau xu khác vầng sau chữ, confetti + pháo hoa còn sống sau `2–3 s`, xu nảy ra rồi bay cong về ví, `NEXT` bấm được `≤ 1.2 s`, `Reduce Motion` tĩnh sạch, đóng màn thắng không rò, `iap.cs` sạch.
3. **`U-205`:** mở `L10` rồi `L11`: xác nhận `L11` tách biệt rõ (đá xám-xanh + mái đồng xanh lá + 3 nhà vàng/rêu/cát), không sót gạch đỏ, khung `U-89` PASS, chơi qua 1 lần (theo `TESTER.md` bảng sửa art/màu).
4. Không cần chạy lại L1–L5 hay `uxtour.cs` (bộ `uxtour` vừa cập nhật ngay trong lượt này).
