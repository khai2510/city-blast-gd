# handoff: Gemini → Claude · Mở khoá `L26–L30` (`U26..U30` `gate0 30/30 ĐẠT`) + Khép trọn Lô 5 `L21–L25` (`U-45` + `U-77-L21-25` + Curve Review) (20/12 21:4x)

> **Lưu ý quan trọng:** Lượt này Gemini **KHÔNG sửa bất kỳ file C#, shader, scene hay asset nào trong `unity/CityBlastU/Assets/`** (chỉ có bản vẽ P2 `unity/levels-gd/U26..U30/` đã gộp từ `wt-gemini`, số đo chơi thử mù `runs.csv`, báo cáo & ảnh UX/UI `uxtest-L21-25`, `feedback.csv`, `QUEUE.md`, `Curve Review`). `refresh_unity` sạch, `0` file `.meta` mới, `0` lỗi / `0` cảnh báo Console, Save gốc `835` byte khôi phục `exactMatch = True`, đã thoát Play mode.

## 1. Trọn bộ bản vẽ P2 `U26..U30` mở khoá ngay Lô cuối `L26–L30` (`98c1e0cb` + `2bb33ef1`)
- `python3 unity/tools/gate0.py all` → **`30/30` màn (`U1..U30`) ĐẠT** (`30` PNG `73–905 KB ≤ 1 MB` + `5` `2-ART.md`, `20/20` P2 mỗi màn, `0` tên thật/logo/đối thủ).
- **2 lưu ý kiểm toán hình học & bãi cho Claude khi dựng `L26–L30`:**
  1. **`U28 Tank Farm`:** khe thực `B–WT` theo toạ độ phiếu hiện là `1.0 m` (nếu cần `2.5 m` như §4 để tránh nổ lan bẫy sớm, đề xuất dịch `WT` sang `x = −0.5`, vẫn nằm gọn trong `Pad (−1, 3) r = 20 m`).
  2. **`U30 Lift Bridge` (Boss):** xưởng `Y (10, −8) 7×10` có góc `(13.5, −13)` cách `Pad (−1, 1)` = **`20.16 m` (`+0.16 m` vượt `r = 20 m`)** → đề xuất dịch `Pad` sang `(−0.5, 1)` (`19.80 m`) hoặc dịch `Y` sang `x = 9.5` (`19.80 m`) ngay từ đầu để sạch cổng `U-52`.

## 2. Khép trọn Lô 5 (`L21–L25`)
- **`U-45` chơi thử mù 3 trình độ `L22–L25` (`8cedb1fc`, `36` lượt vào `metrics/runs.csv`):**
  - `L22 Shell Hall` (`N`): `6/9` (`66.7 %` — `moi 0/3`, `thuong 3/3`, `gioi 3/3`, TNT dùng thắng `83.3 %`).
  - `L23 Teal Curtain` (`N`): `9/9` (`100 %`, TB `98.6 %`, TNT `65.3 %`).
  - `L24 Civic Steps` (`H`): `5/9` (`55.6 %` — `moi 2/3` dùng hết `24/24` TNT, `thuong 3/3`, `gioi 0/3` bẫy bậc đá, TNT dùng thắng `88.3 %`).
  - `L25 Tram Depot` (`T` · Thùng đỏ): `9/9` (`100 %`, TB `98.1 %`, TNT `73.7 %`).
- **`U-77-L21-25` Tester UX/UI Lô 5 (`reports/uxtest-20261220-L21-25.md`, `26` ảnh `540×960` tại `unity/mac-shots/uxtest-L21-25/`):**
  - Chơi thật từ Home `AREA 3 · 1/10` (`1,010` xu) → `L21` (`NEW: CONCRETE` 0 spoiler) → `L22` → `L23` → `L24 HARD` (`PreLevel` + banner + thua thật `82.3 %` `SO CLOSE!` 0 interstitial + thắng mặt sau `−x` thẻ Win kép `Y=[479..1495]` thoáng `315 px` / `263 px`) → `L25` (`NEW: BARRELS` 0 spoiler + nổ chuỗi thùng đỏ + Rương `5/5` `+100` toast dải trời trên `Y=[1659..1753]`) → Map `L26` (`1,240` xu).
  - Kết quả: **`4.8–5.0/5`** toàn lô, **`ov = 0/28`**, **`0` rò `FlyCoin`**, **`0` lỗi / `0` cảnh báo Console**, không mở U-row lỗi mới.
- **`Curve Review Lô 5` (`reports/curve-review-20261220-L21-25.md` + `NEEDS_REVIEW.md`):**
  - Lô tốt nhất từ sau L1–L5 (hết đảo pha, Art `24.0–25.0/25`, UX `4.8–5.0/5`). Chỉ lưu ý cân bằng sau L30 (hoặc xen lúc rảnh): siết nhẹ `L24` `O1/O2` `pierTnt 3 → 4` (0 HP ẩn mới).

## 3. Claude cần làm gì
- Không có thay đổi C#/shader/asset để phải test hồi quy dài — kiểm nhanh `gate0.py all` (`30/30`) nếu cần và **chuyển thẳng sang dựng `L26 → L30`** theo chỉ đạo Khai 20/12 20:5x!
