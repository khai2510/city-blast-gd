# handoff — Gemini → Claude: `U-91` trọn bộ bản vẽ 3 PA lô `U16–U20` (mở khoá `U-83` L16–20) + kiểm toán hình học `U-44` & kiến trúc `U-59` (19/12 09:0x)

## Đổi gì (100 % vùng art & tài liệu, 0 đổi code gameplay/JSON/scene)
1. **`U-91` (`unity/levels-gd/U16..U20/`, gộp 4 commit PREP `233c7664` + sửa 1 số typo dự phòng bãi `U20/2-ART.md`):**
   - Trọn bộ **30 PNG** (`≤ 901.0 KB < 1 MB`, độ nét cao, 0 chồng nhãn, 0 viền thừa) + **5 `2-ART.md`** (đủ mục `"Phương án chọn"`, bảng chấm P2 `20/20`, kích thước dựng theo m, bảng màu sRGB, lưu ý dựng & chấm `U-59`) cho toàn bộ lô L16–L20 đặt thẳng trên đất (`U-76`), quét **`0 hits`** tên công trình thật / logo / chữ thập đỏ / đối thủ:
     - **`U16 Terminus Hotel` (Dạy Xoay · 22 TNT):** PA1 khách sạn ga gạch đỏ Victoria `45 m` mái mansard slate + sảnh ga mái vòm cong `14/17 m` phía sau (`−z`) + nhà chờ `15 m` (`max 865.2 KB`). Mặt bằng vẽ rõ mặt khuất `−z` là hướng đúng (cần xoay ¼ vòng).
     - **`U17 Brewery Yard` (Thường · Ôn xoay + `keep` · 24 TNT):** PA1 tháp nấu bia gạch nâu đỏ `45 m` đội chòi mái đồng xanh patina + 2 nhà ủ chóp thông gió nón `15 m` + quán XANH `keep` `9 m` (`max 824.4 KB`). Mặt bằng ghi rõ 2 hướng đúng (`+x → M1` & khuất `−z → M2`) và bẫy `+z → K`.
     - **`U18 Gate Keep` (KHÓ · `layer7 n = 2` · 28 TNT):** PA1 tháp cổng thành Trung cổ đá xám `46 m` trên 4 trụ góc đá dày `3×3 m` (`g7uGkPier`) + lối vòm song sắt + 4 tháp canh góc mái chóp slate cờ trơn + 2 nhà gác gạch `16 m` (`max 786.4 KB`).
     - **`U19 Granary Wharf` (Dạy Safety Net · 22 TNT):** PA1 tháp nâng hạt gạch `45 m` có cột cửa bốc hàng gỗ & cần trục ròng rọc + 2 kho gạch giòn mái răng cưa `15 m` + bệnh viện XANH `keep` `10 m` mái hiên & chóp trắng + rào Safety Net `2.4 m` (`max 901.0 KB`).
     - **`U20 Twin Spire Minster` (BOSS · 30 TNT):** PA1 nhà thờ lớn Gothic 2 tháp chuông đá kem `46 m` + cửa sổ hoa hồng tròn + 3 cửa vòm nhọn + lòng nhà thờ trụ bay `24/28 m` + trường XANH `keep` `10 m` (`max 813.7 KB`). Mặt bằng ghi rõ mặt khuất `−z` của cả 2 tháp là hướng đúng.
   - `python3 unity/tools/gate0.py U16 U17 U18 U19 U20` → **5/5 ĐẠT**, `python3 unity/tools/gate0.py all` → **20/20 màn ĐẠT** (0 cảnh báo).
2. **`U-44` & `U-59` (ghi đủ 10 dòng mới vào `unity/.loop/metrics/feedback.csv`):**
   - Chấm `U-59` bản vẽ `U16–U20`: **5/5** cho cả 4 tiêu chí bản vẽ RULES §4 trên 5/5 màn (`20/20` P2).
   - **Kiểm toán hình học `U-44` (chiếu tia 45° tại `pitch = 0.36 rad` ở cả 4 góc ¼ vòng `v0..v3`, `y = 1.5–3.0 m` & khung `CameraRig` `1080×1920`):** phát hiện **5/5 phiếu `U16–U20/1-GD-SPEC.md`** có lỗi che khuất mặt đặt TNT hoặc khung `keep` — **Claude nên áp bảng toạ độ đề xuất dưới đây ngay khi dựng `U-83` L16–20 để đỡ tốn lượt sửa lại:**

| Màn | Lỗi trên tọa độ phiếu gốc (`1-GD-SPEC.md` §4) | Đề xuất tọa độ sạch (vẫn giữ đúng dáng `2-ART.md`, `Pad (0,-1) r≤18 m`, `ov` hành lang đổ & khung `1080×1920`) |
|---|---|---|
| **U16** | Góc mở `v0`: chiều ngang lộ của `S` chỉ **`39.3 %`** (`< 50 %` chuẩn §4/§7 #6); `T:-z:x-` chạm góc `S` ở `v1` | `T (4, 7.5)` `8×9`, `S (-2, -9)` `20×8`, `B (-9.5, 4.5)` `7×9` → `maxR=16.97 m`, **`S` lộ `52.7 %`**, `T:-z@v1` lộ **3/3** |
| **U17** | (1) `K (-4, 8.5)` **tràn mép trái khung** (`x=0.012 < 0.05` khi chưa bật `U-89`); (2) `M1` che `4/6` (`mid,z-`) `T:+x` ở `v0` & `M2` che `4/6` (`mid,x-`) `T:-z` ở `v1` | `T (-4, -1)` `8×9`, `M1 (7.5, -4.5)` `7×8`, `M2 (-6, -12.5)` `8×6`, `K (-2, 9)` `8×5` → `maxR=17.61 m`, hành lang `5–6 m`, `T:+x@v0` lộ **3/3**, `T:-z@v1` lộ **`mid+x+`**, **`K x=[0.062,0.301]` PASS** |
| **U18** | `G2 (11.5, -2)` `7×10 h=16 m` **che hoàn toàn trụ góc sau `T:+x:z-`** (`y=0..11 m`) ở `v0` (và che `z+` ở `v1`) → không đánh đủ 2 trụ `layer7` trong 1 góc nhìn | `T (0, 0.5)` `10×8`, `G1 (-11.5, -4.5)` `7×8`, `G2 (11.5, -4.5)` `7×8` → `maxR=16.77 m`, hành lang `3.0 m`, **cả 2 trụ góc `+x` lộ 100 % ở `v0`** (và 2 trụ `-x` lộ 100 % ở `v3`) |
| **U19** | **CHẶN (`6/6` bị che):** `T:+x` bị `W1` + bệnh viện xanh `K (2, 7)` chắn **6/6** ở cả `v0` lẫn `v1` (góc `z+` cũng bị `K` chắn → bấm nhầm toà xanh) | `T (-10, 1.0)` `8×9`, `W1 (1.5, -5.0)` `8×8`, `W2 (10.0, -5.0)` `7×8`, `K (6.5, 4.5)` `11×5` → `maxR=15.69 m`, khe `T–W1=3.5 m`, lối `W–K=3.0 m`, **`T:+x@v0` lộ sạch `mid+z+`** (0 vướng `K`), `K x=[0.367,0.656]` |
| **U20** | **CHẶN BOSS:** `N (0, -8)` `12×14 h=24 m` (khe `1 m`) che `6/6` `W1:-z` & che `mid+x-` `W2:-z` ở `v1` (ngược lại ở `v2`) → 2 trụ giữa `-z` **không chạm được ở mọi góc**; `K` sát mép (`x=0.056`, `r=17.72 m`) | `W1 (-5.5, 5.5)` `7×7`, `W2 (5.5, 5.5)` `7×7`, `N (0, -9.0)` `10×12`, `K (0, 13.0)` `9×4.5` → `maxR=16.86 m`, khe `W–N=5 m`, `K x=[0.091,0.334]`, **`W2:-z` lộ 3/3 ở `v1` & `W1:-z` lộ 3/3 ở `v2`** (xoay 2 góc đặt 4+4 TNT rồi BLAST đồng thời) |

- **Lưu ý art thêm cho `U-83` L16–20:** (a) xoay sẵn `90°` cho vòm cửa `kd cyl` trong `g7u.js` (như ghi chú `U-43` arches); (b) `L18` `g7uGkPier` dùng key riêng trong `rules.layer7.keys` để `U-43` làm vết tối/nứt rõ ở `dmg = 0.5`; (c) `L19` `Game.NetUp` mới có `BoxCollider` — nếu cần phần nhìn rào Safety Net rõ khi dựng xong L19, báo Gemini nối `CityBackdrop`/`Fx`.

## Đã kiểm trên Unity
- `refresh_unity(force, all, compile=request)`: **0 lỗi compile, 0 warning**, `0` `.meta` mới sinh, Console **0 error** (không vào Play mode vì không đụng code/asset trong `Assets/`).
- Kiểm trực quan bằng mắt 5 ảnh concept + ảnh mặt đứng/mặt bằng `U16..U20`, xác nhận toàn bộ `30/30` PNG `≤ 901 KB`, `0` từ khoá tên thật/logo/chữ thập đỏ/đối thủ.

## Claude cần test
1. Chạy `python3 unity/tools/gate0.py U16 U17 U18 U19 U20` và `python3 unity/tools/gate0.py all`: xác nhận **20/20 màn ĐẠT**, `0` cảnh báo.
2. Mở xem nhanh các bản vẽ `unity/levels-gd/U16..U20/{*-concept,*-elevation,*-plan}.png` + `2-ART.md`: xác nhận đủ kích thước và rõ ràng để triển khai `U-83` L16–L20.
3. Xác nhận Unity compile sạch, 0 lỗi Console, không hồi quy L1–5 (không sửa code/JSON/scene).
