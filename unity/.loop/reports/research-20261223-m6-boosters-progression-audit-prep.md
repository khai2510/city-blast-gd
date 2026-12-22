# Chuẩn bị R&D #2/2 (2026-12-23, offline trong `wt-gemini`) — Kiểm toán Sức phá Booster (`Sky Strike` & `Wrecking Ball` trên `L09–L39`), VFX `Fx.cs` & Cạnh tiến trình M6 Soft Launch `45` màn

- **Trạng thái:** Chuẩn bị offline trong `.wt/gemini` (trên `cg-good-20261223-060308-27824-2293` `d3a733f2`), `0` Unity MCP, `0` sửa `.cs`/`Assets/`/`QUEUE.md`/`handoff.md`/`.meta`.
- **Phạm vi không trùng R&D #1/2 (`research-20261223-0641.md`):** R&D #1/2 đã đo VRAM mobile, `U-180` / skin `L31–L36`, `Fx.Classify()` và `UI.Bump()`. Bản #2/2 này trả lời thẳng yêu cầu đo **`Sky Strike` (như đã đo `Ball`, `U-161` UX v8 & `U-220(g)(i)` UX v11)**, kiểm toán ngưỡng HP của cả hai booster trả phí trên toàn bộ tháp bê tông mới (`L21–L30`, `L37–L38`), kiểm toán `Fx.cs` booster VFX, và rà lỗi tiến trình `45` màn M6 (`AREA N COMPLETE!`, `ShowMap`, `Area pill`, `PreLevel` L8, `ftip` vs cổng `U-216`).

---

## 1. Câu hỏi nghiên cứu (M6 Soft Launch — lõi kiếm tiền Booster & tiến trình 45 màn)

1. **Vì sao `Sky Strike` (`900` xu, mở Lv.31) chỉ phá `1–2 %` trên `L20 Boss` (`uxtour/19-strike.jpg`, `cd466982/23-L20-sky-1.6.jpg`) — và tình trạng thực tế của CẢ `Sky Strike` lẫn `Wrecking Ball` (`U-161` PA1) trên toàn bộ `L09–L39` (đặc biệt cụm bê tông `L21–L30` & `L37–L39`) ra sao?**
2. **Phần nhìn `Sky Strike` & `Wrecking Ball` trong `Fx.cs` có bị lệch khung trên toà cao `56–66 m`, lệch phong cách hybrid-casual (`U-120a`), hay bỏ qua `reduceMotion` không?**
3. **Các lỗi tiến trình & UX khi mở rộng lên `45` màn M6 (`Screens.cs`, `Overlays.cs`, `OfferTiming.cs`, `L01–L39.json`):** `AREA N COMPLETE!` ở `L10/L20/L30/L40`, `Area N · M/10`, `ShowMap()` `mapChapterOffset`, nghi vấn `U-220(i)` (L20 Strike khoá/mở), `PreLevel` ở `L08`, và tỷ lệ `ftip` vượt ngưỡng `6` từ của cổng `U-216`.

---

## 2. Phát hiện kiểm toán tĩnh từ mã nguồn & `39/39` tệp `L01–L39.json`

### 2.1. Hỏng thang HP trên toàn bộ `12/19` màn bê tông hiện đại (`L21–L30`, `L37–L38`) — CẢ `Sky Strike` lẫn `Wrecking Ball`

Đối chiếu trực tiếp công thức `Game.cs:1488` (`Ball`), `Game.cs:1500–1521` (`Sky`), `Sim.cs:746–774` (`Damage`), `Sim.cs:1079–1136` (`CapsuleHit` / `Loosen` / `Drive`) trên dữ liệu thực `L01–L39.json`:

1. **Chênh lệch thang HP (`600` / `780` vs `1,040 HP`):**
   - `Wrecking Ball` (`Game.cs:1488`, `U-161` PA1) nâng `dmg = 600f` để vượt lõi `560 HP` (`L09–L20`).
   - `Sky Strike` (`Game.cs:1515`) vẫn giữ tham số web cũ `dmg = 780f`, `rc = 1.4f`, `R = 3.2f`, `depth = 7.5f * s` (`s = Clamp(L.tnt / 8, 0.4, 1.0) = 1.0`).
   - **Trong khi đó, TOÀN BỘ `12` màn tháp bê tông mới dựng (`L21–L30`, `L37`, `L38`) dùng `g7uPtCore` có `hp = 1,040` (`armor = 0.0`, chiếm `25.3–83.6 %` tổng số khối mục tiêu của màn!):**
     - **`Wrecking Ball` vung 1 (`600 < 1,040`):** diệt **`0` khối `g7uPtCore`** ngay cú vung 1 trên cả **`12/12` màn** (`L21–L30`, `L37–L38`)!
     - **`Sky Strike` `CapsuleHit` (`780 < 1,040`):** diệt **`0` khối (`capK = 0`)** trên cả **`12/12` màn**! Chỉ có `sim.Blast(top)` đi sau (`+260..300` dmg tại đỉnh `roof`) mới đẩy vừa đủ **đúng `1` khối đỉnh duy nhất** vượt `1,040 HP` → phá trực tiếp **`1` khối (`0.8–1.6 %`)** cho một booster giá **`900` xu**!
2. **Độ xuyên cố định `7.5 m` quá nông so với tháp Unity `45–66 m`:**
   - Công thức web `depth = 7.5 m` viết cho toà web cũ cao `11–22 m` (`34–68 %` chiều cao toà ở `L31–L36`), nhưng chỉ bằng **`11.4–13.4 %`** chiều cao các tháp Unity mới (`L21–L30`: `52–64 m`, `L37`: `64 m`, `L38`: `66 m`).
3. **Bẫy thép trên mái (`steelFirst` → cắt `−55 %` sát thương) & lỗi quét `roof` / `keep`:**
   - Trên **`L32`, `L34`, `L39`**, khối đỉnh/mái mang `bond == "steel"` (`MatK == 0`) nằm ngay đầu tia `CapsuleHit` (`kills == 0`) → `Sim.cs:1114` kích `clang = true; scale = 0.45f`, **cắt `−55 %` sát thương (`780 → 351`)** cho toàn bộ phần còn lại của cú Sky Strike.
   - `Game.cs:1504` tìm `roof` trên mọi `!b.dead && !b.anchor` trong `|dx| < 2, |dz| < 2` mà **không loại trừ `b.keep` hay `b.prop`** (trên `L33` có khối mục tiêu bị `keep` chiếm đỉnh `roof`); đồng thời `sim.Blast(top)` (`Game.cs:1516`) **có gây sát thương `keep`** trong bán kính `tntRadius` (`L33`: `1` khối, `L35`: `8` khối mục tiêu chạm có thể dội `Blast(top)` sang `keep`), trái với `CapsuleHit` vốn bỏ qua `m.keep`.

#### Bảng mô phỏng tĩnh `Sky Strike` & `Wrecking Ball` (theo đúng `Sim.Damage(pierce=true)` trên `L09–L39`)

| Màn | Bậc | Chiều cao `H` | Khối `HP > 780` (trừ thép) | `Sky` `dep/H` | `Sky` `stl*` | `Sky` `capK + blK` (% trực tiếp) | `Ball` vung 1 lõi chính (`HP`, dmg) |
|---|---|---:|---:|---:|:---:|---:|---|
| `L09` Wedge Tower | N | `45.0 m` | `8/156` (`5.1 %`) | `16.7 %` | — | `7 + 1 = 8/156` (`5.1 %`) | `g7uWgCore` (`560`, `600`) → diệt |
| `L14` Dome Opera | HARD | `40.3 m` | `0/325` (`0.0 %`) | `18.6 %` | — | `14 + 0 = 14/325` (`4.3 %`) | `g7uDoCore` (`70`, `600`) → diệt |
| `L18` Gate Keep | HARD | `39.0 m` | `0/116` (`0.0 %`) | `19.2 %` | — | `8 + 2 = 10/116` (`8.6 %`) | `g7uCsCore` (`560`, `600`) → diệt |
| `L20` Twin Spire Minster | BOSS | `38.0 m` | `16/148` (`10.8 %`) | `19.8 %` | — | `8 + 0 = 8/148` (`5.4 %`) | `g7uCsCore` (`560`, `600`) → diệt |
| **`L21` Pilotis Tower** | N | `58.2 m` | **`36/65` (`55.4 %`)** | `12.9 %` | — | **`0 + 1 = 1/65` (`1.5 %`)** | `g7uPtCore` (`1040`, `600`) → **`0` diệt!** |
| **`L24` Civic Steps** | HARD | `57.0 m` | **`88/119` (`73.9 %`)** | `13.2 %` | — | **`0 + 1 = 1/119` (`0.8 %`)** | `g7uPtCore` (`1040`, `600`) → **`0` diệt!** |
| **`L28` Tank Farm** | HARD | `62.0 m` | **`24/64` (`37.5 %`)** | `12.1 %` | — | **`0 + 1 = 1/64` (`1.6 %`)** | `g7uPtCore` (`1040`, `600`) → **`0` diệt!** |
| **`L30` Lift Bridge** | BOSS | `56.0 m` | **`58/125` (`46.4 %`)** | `13.4 %` | — | **`0 + 1 = 1/125` (`0.8 %`)** | `g7uPtCore` (`1040`, `600`) → **`0` diệt!** |
| `L31` Star Dome *(mở Strike)* | N | `19.2 m` | `0/287` (`0.0 %`) | `39.1 %` | — | `13 + 5 = 18/287` (`6.3 %`) | `bk` (`70`, `690`) → diệt |
| `L32` The Bullet | N | `17.0 m` | `0/158` (`0.0 %`) | `44.1 %` | **YES** | `14 + 4 = 18/158` (`11.4 %`) | `concrete` (`130`, `600`) → diệt |
| `L33` Shell Hall | N | `11.0 m` | `0/96` (`0.0 %`) | `68.2 %` | — | `6 + 2 = 8/96` (`8.3 %`) | `cpan` (`60`, `600`) → diệt |
| `L34` Rivet Depot | N | `18.4 m` | `0/130` (`0.0 %`) | `40.8 %` | **YES** | `8 + 1 = 9/130` (`6.9 %`) | `concrete` (`130`, `600`) → diệt |
| **`L35` Grand Stage** | HARD | `22.2 m` | `0/275` (`0.0 %`) | `33.8 %` | — | **`3 + 0 = 3/275` (`1.1 %`)** | `cpan` (`60`, `600`) → diệt |
| `L36` Harbour Crane | N | `15.6 m` | `0/268` (`0.0 %`) | `48.1 %` | — | `13 + 5 = 18/268` (`6.7 %`) | `bk` (`70`, `690`) → diệt |
| **`L37` Office Row** | N | **`64.0 m`** | **`72/92` (`78.3 %`)** | **`11.7 %`** | — | **`0 + 1 = 1/92` (`1.1 %`)** | `g7uPtCore` (`1040`, `600`) → **`0` diệt!** |
| **`L38` Braced Tower** | HARD | **`66.0 m`** | **`61/73` (`83.6 %`)** | **`11.4 %`** | — | **`0 + 1 = 1/73` (`1.4 %`)** | `g7uPtCore` (`1040`, `600`) → **`0` diệt!** |
| `L39` Block Party | N | `25.0 m` | `0/405` (`0.0 %`) | `30.0 %` | **YES** | `16 + 0 = 16/405` (`4.0 %`) | `bk` (`70`, `690`) → diệt |

*(Toàn bộ `12` màn `g7uPtCore` `hp = 1040` có `Sky capK = 0` & `Ball vung 1 = 0 diệt lõi`: `L21, L22, L23, L24, L25, L26, L27, L28, L29, L30, L37, L38`.)*

---

### 2.2. Phần nhìn `Sky Strike` trong `Fx.cs` (`Fx.cs:1251–1605`)

1. **Lệch cao độ VFX trên tháp `56–66 m`:** `EmitSkyImpactVfx(top)` (`Fx.cs:1374–1393`) phát toàn bộ cầu lửa và sóng xung kích ở `top + up * (2.0..12.5 m)` — trên `L24/L28/L30/L37/L38` (đỉnh toà đã ở biên viewport `y ≈ 0.85–0.87`), quả cầu nổ bị bắn lên **chạm thanh HUD trên hoặc vượt khỏi mép màn hình**, trong khi phần thân toà bên dưới gần như không thấy hư hại (`U-220(g)`).
2. **Thiếu kiểm soát `reduceMotion` cho `Sky Strike`:** khác với `EmitBallImpactVfx` (`Fx.cs:1358`) và `UpdateBallTrailMesh` (`Fx.cs:1414`), cả `EmitSkyImpactVfx` (`Fx.cs:1365`) lẫn `UpdateSkyBeamMesh` (`Fx.cs:1443`, cột sáng cao `48 m` nhấp nháy `Sin(t * 28)`) đều **không hạ cường độ / không tắt nhấp nháy** khi `reduceMotion = true`.
3. **Hình khối đầu đạn `DecorateSkyVisual` (`Fx.cs:1260–1265`):** vẫn dựng hình tên lửa/bom có `4` cánh đuôi (`Capsule` + `finX` + `finZ` xanh dương-vàng), chưa đồng bộ hẳn với định hướng đồ chơi/thiên thạch-pháo hoa hybrid-casual (`U-120a`, Khai 22/12).

---

### 2.3. Lỗi tiến trình `45` màn M6 Soft Launch & rà soát UX (`Screens.cs`, `Overlays.cs`, `Economy.cs`, `L01–L39.json`)

1. **`"AREA N COMPLETE!"` (`Screens.cs:111`) bỏ sót `L10` (Area 1) và `L40` (Area 4), và mất luôn khi không có Timed Offer:**
   - Dòng `Screens.cs:111`: `if (pick.kind == OfferKind.Timed && !afterLoss && beaten > 0 && beaten % 10 == 0)` gắn chặt màn ăn mừng qua chặng vào `OfferKind.Timed`.
   - Do `OfferConfig.Timed` (`OfferTiming.cs:20–25`) chỉ gồm `starter` (sau **L9**), `progress_1` (sau **L20**) và `progress_2` (sau **L30**):
     - Hạ Boss **`L10`** (xong Area 1): **không bao giờ hiện `"AREA 1 COMPLETE!"`** (Starter đã bật ở L9).
     - Hạ Boss **`L40`** (xong Area 4 của mốc M6 `45` màn): **không bao giờ hiện `"AREA 4 COMPLETE!"`** (chưa có offer sau L40).
     - Hạ **`L20`/`L30`** khi `Store.CanSell == false` hoặc bị `OfferConfig.GapSec` chặn: cũng bỏ qua `"AREA 2/3 COMPLETE!"`.
2. **`Area pill` lệch chỉ số cuối chặng (`Screens.cs:862–864`) & `mapChapterOffset` trên City Map (`Screens.cs:1566, 1626, 1685, 1692`):**
   - Khi thắng hết `39` màn (`Save.D.level = 39`) hoặc `45` màn M6 (`Save.D.level = 45`), công thức `(level / 10) + 1` và `(level % 10) + 1` hiện `"Area 4 · 10/10"` / `"Area 5 · 6/10"` (dư 1 bậc sau màn cuối).
   - `mapChapterOffset` không được kẹp về `startIdx - defaultStart` sau khi `Mathf.Clamp` (gây bước nhảy lệch khi bấm `prevCh` chạm đáy rồi bấm `nextCh`), và chỉ reset ở nút `Back` (`Screens.cs:1707`) chứ không reset khi vào màn từ node Map (`Screens.cs:1626`).
3. **Giải đáp dứt điểm `U-220(i)` (UX v11 #10b) & ca biên `PreLevel` ở `L08`:**
   - Kiểm tra đủ 4 điểm (`Economy.cs:160, 219`, `Overlays.cs:2875`, `Game.cs:1201`): `Sky Strike` khoá nhất quán tới `Lv.31` (`Save.D.bseen["sky"]`); ảnh `cd466982/20-L20-sky-0.6.jpg` chỉ hiện `Strike` trên `L20` vì script đo `U-201(b)` mở tay `bseen["sky"] = 1` để quay VFX (không phải bug save thật).
   - **Ca biên thật ở `L08` Hard:** trên save mới (`Save.D.level = 7`), `App.PreWants(7, L08)` (`App.cs:26–31`) vẫn mở popup `Overlays.PreLevel(8, false)` dù **`0/3` booster đã mở** (cả 3 ô đều khoá, phụ đề `"Boosters unlock at Lv.9"`).
4. **Độ dài `ftip` trên `L01–L39.json` so với cổng M6 `U-216` (`≤ 6` từ) & từ kỹ thuật sót:**
   - **`33/39` (`84.6 %`)** màn vượt ngưỡng `6` từ (`9` màn dài `10–11` từ, tới `58` ký tự: `L05, L16–18, L20, L22, L28–30`).
   - `L31` (`"Open the shell first. The core still counts."`) còn sót từ kỹ thuật `"core"` chưa được `Overlays.PlainLoseTip` (`Overlays.cs:2171`, `U-195`) xử lý.

---

## 3. Kế hoạch kiểm chứng thực nghiệm bằng Unity MCP cho lượt `GO ROLE=build` kế tiếp (R&D #2/2 — `0` sửa scene/script/asset)

Nếu ở lượt `GO ROLE=build` kế tiếp vẫn chưa có việc art `ready` mới (`U40`/`U-206`/`U-207`), thực hiện ngay **R&D #2/2 (23/12)** theo đúng kịch bản đo chỉ đọc sau (`Quality = 2`, `1080×1920`, lưu & khôi phục save gốc byte-for-byte, thoát Play Mode):

1. **Đo thực nghiệm `Sky Strike` (và đối chứng `Wrecking Ball`) trong Play Mode Unity (`6` màn trọng yếu × `2` điểm nhắm = `12–18` lượt):**
   - Chọn bộ đại diện đủ 3 nhóm: **`L20` Boss** (`560 HP`, đối chứng thẳng UX v11 #1), **`L24` Hard** (`1040 HP` bê tông), **`L30` Boss** (`1040 HP` + `keep`), **`L31` Star Dome** (màn mở khoá Strike), **`L35` Hard** (`keep` + `a1lite`), **`L38` Hard** (`66 m` `1040 HP` cao nhất game).
   - Mỗi màn chạy `1` cú `Sky Strike` vào đỉnh/thân tháp chính (không đặt TNT): ghi **`%` sau `1.5 s` và khi yên (`WaveDone`)**, số khối vỡ trực tiếp (`kills`), `keep` collateral `%`, vị trí viewport Y của đỉnh cầu lửa VFX (`Fx`), và chạy đối chứng `1` quả `Wrecking Ball` (2 vung) trên `L24` & `L38` để xác nhận `0` diệt vung 1 trên `g7uPtCore 1040 HP`.
   - Chụp `6–8` ảnh chứng thực (`≤ 1 MB`) vào `unity/mac-shots/rd-20261223-b/` (tách khỏi `rd-20261223/` của R&D #1/2): khung chạm + sau lắng của `L20`, `L24`, `L30`, `L31`, `L35`, `L38` + kiểm `L08` `PreLevel` save mới (`0/3` mở) và `L10` / `L39` `Home` `Area pill`.
2. **Xác minh thực nghiệm `AREA N COMPLETE!` & `reduceMotion` trên `Sky Strike`:**
   - Kiểm tra trực tiếp `CheckHomeOffer(false)` sau khi thắng `L10` (`Save.D.level = 10`) xác nhận không hiện `AREA 1 COMPLETE!`.
   - Bật `Save.D.rm = true`, bắn `Sky Strike` trên `L31` xác nhận `skyBeamGo` vẫn nhấp nháy full `48 m`.
3. **Xuất báo cáo cuối `unity/.loop/reports/research-20261223-HHMM.md` (R&D #2/2)** và đề xuất **`≤ 3` việc `proposed` vào `QUEUE.md`** (không thêm tính năng mới, chờ Khai duyệt):
   - **Đề xuất 1 (Claude, `proposed`):** Cân bằng thang sát thương & độ xuyên **`Sky Strike` + `Wrecking Ball`** theo HP khối bê tông mới (`1,040 HP` trên `L21–L30 / L37–L38`), gỡ phạt `steelFirst` `0.45×` khi gặp mái thép ở `Sky Strike`, loại `b.keep` khỏi quét `roof` & bảo vệ `keep` khỏi `Blast(top)` (gộp mở rộng `U-161b` / `U-220(g)`).
   - **Đề xuất 2 (Claude, `proposed`):** Sửa tiến trình M6 `45` màn trong `Screens.cs` (`AREA N COMPLETE!` chạy độc lập với `OfferKind.Timed` cho đủ `L10/L20/L30/L40`, chặn lệch `Area pill` khi vượt màn cuối, kẹp & reset `mapChapterOffset`, xem xét không bật `PreLevel` ở `L08` khi `0/3` booster mở).
   - **Đề xuất 3 (Gemini, `proposed`):** Nâng cấp phần nhìn `Sky Strike` trong `Fx.cs` (giữ cầu lửa/xung kích gọn trong khung trên tháp `56–66 m`, thêm hỗ trợ `reduceMotion`, đổi dáng đầu đạn sang thiên thạch/pháo hoa đồ chơi đồng bộ `U-120a`) + vá từ kỹ thuật `"core"` ở `L31` trong `Overlays.PlainLoseTip` (`Overlays.cs:2171`).
