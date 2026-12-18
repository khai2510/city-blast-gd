# R&D (`U-83` PREP) · Kiểm toán sẵn sàng Art, Kiến trúc, Vật liệu & UX/UI cho chặng `L11–L30`

- **Ngày soạn:** 2026-12-19 (chuẩn bị ngoài lượt PREP trên nhánh `wt-gemini` đồng bộ `cg-good-20261219-002515-50748-7214`, 0 Unity MCP, 0 sửa code/scene/asset).
- **Mục tiêu:** Lô `L1–L10` đã hoàn tất phần dựng (`U-42`, `U-70`, `U-62`) và phần nhìn (`U-43`, `U-51`, `U-59`, `U-77-L1-5`, `U-77-L6-10`). Báo cáo này kiểm toán trực tiếp 20 màn hiện hữu **`L11.json–L30.json`**, mã nguồn vật liệu/shader/UI (`Sim.cs`, `Fx.cs`, `CityBackdrop.cs`, `HybridCasualToy.shader`, `Economy.cs`, `Overlays.cs`) và danh sách cảm hứng `LANDMARKS.md` để chuẩn bị trơn tru cho **`U-83` (`L11–15`, `L16–20`, `L21–25`, `L26–30`)** ngay khi Claude bắt đầu viết phiếu spec.
- **Kỷ luật repo public:** Không ghi tên game khác, không ghi tên công trình có thật / thương hiệu / địa danh cụ thể; chỉ mô tả dáng hình và vật liệu.

---

## 1. Kiểm toán trực tiếp 20 màn hiện hữu `L11–L30.json` theo chuẩn Khai 18/12 (`U-70` / `U-76` / `U-83`)

Chuẩn bắt buộc cho mọi màn `L11–L30` (`unity/levels-gd/README.md` + `U-83`):
1. **Trên đất, vật liệu chắc, nhiều bom (`stock ≥ 15` TNT)** — trừ màn có bài học chân riêng.
2. **Bãi vàng `U-52`:** `pad` hợp lệ, `0` khối vật lý/tính điểm tràn mép bãi.
3. **Chiều cao kiến trúc `RULES §4`:** chặng gạch `≥ 45 m`, chặng bê tông trở lên `≥ 60 m`.
4. **Ngân sách khối:** `≤ 450` khối/màn, kiểm soát lượng `kd` để giữ `Camera.Render < 3 ms` trên di động.
5. **Thắng ổn định trên Unity (`bots.csv`):** màn Thường/Nghỉ/Dạy đạt tỷ lệ thắng cao, không tắc (`0–30 %`), không OOPS nhà xanh bất ngờ.

### 1.1. Bảng tổng hợp theo 4 lô (20 màn)

| Lô | Slot | Tên hiện tại | Bậc | `stock` TNT | `padR` (m) | `maxR` (m) | `maxH` (m) | Khối | `kd` | `prism` lộn mặt | `keep` / `tank` / `glass` | Bot Unity 17/12 (`bots.csv`) | Kết luận cho `U-83` |
|---|---|---|---|---:|---:|---:|---:|---:|---:|---:|---|---|---|
| **L11–15** | **L11** | Hop Kiln | R | 15 | 26.5 | 27.5 | **37.5** | 171 | 1,778 | 7 | — | `100 %`, bãi FAIL (+1.0 m) | **Dựng mới** (`maxH < 45 m`, kiểu chân cũ) |
| | **L12** | Lakeside Tower | N | 22 | 33.0 | 35.6 | 52.9 | 368 | 3,608 | 7 | — | `100 %`, bãi FAIL (+2.6 m) | **Dựng mới / dọn nhẹ** (`kd` rất nặng `3,608`) |
| | **L13** | Canal Warehouses | N | 22 | 32.0 | 36.2 | 60.7 | **451** | **4,177** | **1,308** | — | `100 %`, bãi FAIL (+1.8 m) | **Dựng mới** (quá 450 khối, `4,177` KD, `1,308` prism) |
| | **L14** | Crescent Row | N | 22 | 32.0 | 29.8 | 52.7 | 450 | 3,478 | 3 | — | `100 %`, bãi FAIL (+0.9 m) | **Dựng mới / dọn nhẹ** (sát trần `450` khối, `3,478` KD) |
| | **L15** | Bell Tower Hall | R (`keep`) | 22 | 29.0 | 29.1 | 56.7 | **536** | **4,122** | **1,020** | **1 keep** | **60 %** FAIL, bãi FAIL (+1.5 m) | **Dựng mới** (`536` khối > 450, `4,122` KD, `1,020` prism, 60 %) |
| **L16–20** | **L16** | Station Hotel | N (`rot`) | 22 | 31.0 | 33.3 | 51.8 | 359 | 2,377 | **604** | — | `100 %`, bãi FAIL (+1.6 m) | **Dựng mới** (`604` prism, bãi FAIL, kiểu chân cũ) |
| | **L17** | Guild Square | N | 22 | 26.0 | 25.9 | 58.7 | 429 | 2,820 | **808** | **1 keep** | `100 %`, bãi FAIL (+0.9 m) | **Dựng mới** (`808` prism, `2,820` KD) |
| | **L18** | Watch Keep | **HARD** | 34 | **null (14)** | 29.3 | **39.7** | 312 | 728 | 5 | **5 tank**, `layer7` | **`0 %` FAIL**, bãi **+15.3 m** | **Dựng mới / cân lại** (tắc `0/10` & `0/3` expert, `pad=null`) |
| | **L19** | Valley Station | N (`net`) | **10** | **null (14)** | 21.0 | **17.6** | 164 | 844 | 8 | **1 keep** | **60 %** FAIL, bãi **+7.0 m** | **Dựng mới** (`TNT < 15`, `maxH` chỉ `17.6 m`, `pad=null`) |
| | **L20** | Needle Court | R / **BOSS** | **12** | 19.1 | 18.4 | **28.3** | 191 | 521 | 4 | **1 keep**, **24 glass** | **`30 %` FAIL** | **Dựng mới** (`TNT < 15`, thấp `28.3 m`, OOPS keep) |
| **L21–25** | **L21** | Floodlit Stand | N (`conc`) | **10** | 14.6 | 14.0 | **19.4** | 84 | 178 | 0 | **81 conc** | `100 %`, bãi PASS | **Dựng mới** (`TNT 10 < 15`, quá thấp `19.4 m < 60 m`) |
| | **L22** | Roadside Motel | N | **10** | 16.0 | 16.0 | **20.2** | 119 | 421 | 4 | 25 conc | `100 %`, bãi PASS | **Dựng mới** (`TNT 10 < 15`, thấp `20.2 m`) |
| | **L23** | Glass Point | N (`glass`) | **12** | 17.5 | 17.5 | **23.8** | 175 | 445 | 0 | 87 conc, **32 glass** | `100 %`, bãi FAIL (+2.3 m) | **Dựng mới** (`TNT 12 < 15`, thấp `23.8 m`) |
| | **L24** | Library | N | 15 | 17.9 | 17.2 | **17.7** | 162 | 385 | 5 | **1 keep** | **`10 %` FAIL** (`0/3` OOPS) | **Dựng mới** (OOPS keep 9/10 lượt, thấp `17.7 m`) |
| | **L25** | Tram Depot | N (`tank`) | 21 | 33.0 | 34.2 | **66.6** | 416 | 1,592 | 0 | 140 conc, **4 tank** | `100 %`, bãi FAIL (+1.0 m) | **Giữ ý tưởng / sửa bãi & trên đất** (duy nhất đạt `≥ 60 m`) |
| **L26–30** | **L26** | Rail Terminus | N | **8** | **null (14)** | 16.0 | **15.9** | 92 | 399 | 0 | **1 keep**, **3 tank** | `100 %`, bãi FAIL (+2.0 m) | **Dựng mới** (`TNT 8 < 15`, thấp nhất `15.9 m`) |
| | **L27** | Tock Yard | N | **8** | 22.0 | 19.1 | **24.3** | 216 | 670 | 10 | **1 keep**, **3 tank** | **60 %** FAIL, bãi PASS | **Dựng mới** (`TNT 8 < 15`, thấp `24.3 m`) |
| | **L28** | Dome Works | **HARD** | 21 | **null (14)** | 29.7 | **27.3** | 397 | 1,119 | 0 | **1 keep**, **7 tank** | `100 %` (quá dễ cho Hard), bãi **+15.7 m** | **Dựng mới** (`pad=null`, thấp `27.3 m`, tràn 305 khối) |
| | **L29** | Car Park | R | 21 | 30.0 | 30.5 | **28.4** | **468** | 1,609 | 3 | 396 conc | `100 %`, bãi FAIL (+0.5 m) | **Dựng mới** (> 450 khối, thấp `28.4 m`) |
| | **L30** | Lift Bridge | **BOSS** | **6** | **null (14)** | 29.6 | **27.8** | 260 | 638 | 2 | **1 keep**, 154 conc | **`10 %` FAIL** (`0/3` expert), bãi **+15.6 m** | **Dựng mới** (`TNT 6 < 15`, `pad=null`, Boss kẹt `10 %`) |

### 1.2. Kết luận số liệu chính cho Claude (`U-83`)
- **8/20 màn** đang vi phạm trần tối thiểu `TNT ≥ 15` (`L19=10, L20=12, L21=10, L22=10, L23=12, L26=8, L27=8, L30=6`).
- **17/20 màn** vi phạm bãi vàng `U-52` (riêng 5 màn `pad: null` gồm `L18/19/26/28/30` tràn từ `+2.0 m` tới `+15.7 m`).
- **14/20 màn** thấp hơn quy chuẩn chiều cao `RULES §4` (`gạch ≥ 45 m`, `bê tông+ ≥ 60 m`).
- **3/20 màn** vượt trần `450` khối (`L13: 451`, `L15: 536`, `L29: 468`) và **L12–L17** quá nặng trang trí `kd` (`2,377–4,177` mảnh, chứa `3,742/3,798 = 98.5 %` tổng số mảnh `prism` lộn mặt của cả chặng L11–L30!).
- **Khuyến nghị dứt khoát:** Cả 4 lô `L11–15`, `L16–20`, `L21–25`, `L26–30` nên **dựng mới gọn sạch bằng `g7u*` trên đất (`padR = 18–22 m`, `150–320` khối, `500–1,400` KD, 0 `prism` lộn mặt)** đúng công thức `L06–L10` đã chứng minh thành công (`Camera.Render = 0.58–2.37 ms`, `U-59 = 24.5–25/25`, 10/10 WIN).

### 1.3. Lỗi sót từ `U-75b` cần Claude vá 1 dòng trong `Sim.cs:242–243`
Kiểm tra trực tiếp `Sim.TexKeyFor` (`unity/CityBlastU/Assets/Scripts/Sim.cs:241–243`) đối chiếu bảng `materials` trong `L01–L30.json`:
```csharp
if (k.StartsWith("w") || k.Contains("wood") || k.Contains("timber") || k == "mdW") return "tx-wood";
if (b == "steel" || k.Contains("steel")) return "tx-steel";
if (b == "masonry" || k.Contains("brick") || k == "bk" || k == "bkw" || k == "g7bk" || k == "g7bkw" || k == "a1mdB") return "tx-brick";
```
- Trong JSON (`L01–L30`), cả **`a1mdB`**, **`mdB`** (`329` khối ở 15 màn `L11–L29`), **`mdC`** (`99` khối ở 6 màn `L21–L29`) và **`a1mdC`** (`6` khối ở `L18`) đều khai báo `bond = "steel"` để sàn dính chắc.
- Do dòng `242` (`b == "steel"`) chạy **trước** dòng `243`, cả `a1mdB` (vừa thêm ở `U-75b`) lẫn `mdB`/`mdC`/`a1mdC` đều không bao giờ tới nhánh `tx-brick`/`tx-concrete` mà bị rơi về **`tx-steel` (tấm thép đinh tán)**!
- **Sửa 1 lần gọn cho toàn bộ `L01–L36`:** đưa kiểm tra khóa tường/sàn gạch (`bk`, `bkw`, `g7bk`, `g7bkw`, `a1mdB`, `mdB` → `tx-brick`) và sàn bê tông (`mdC`, `a1mdC` → `tx-concrete`) lên **trước** nhánh `b == "steel"`.

---

## 2. Phân bổ công trình cảm hứng `LANDMARKS.md` cho `L11–L30` (không trùng L1–L10, hợp ràng buộc đổ `+x / +z`)

### 2.1. Tổng kết 10 công trình đã dùng ở `L01–L10` (tránh lặp)
- `L1–L5`: Điện gỗ nhiều cột Đông Á (`U1`), tháp chuông kim gỗ Đông Âu (`U2`), hội trường ván trắng tháp đồng hồ (`U3`), hải đăng gỗ lục giác (`U4`), nhà kho đỏ + 4 silo (`U5`).
- `L6–L10`: Tháp chuông tròn nghiêng (`LANDMARKS #3`), xưởng dệt 3 ống khói (`U7`), pháo đài vuông 4 tháp góc (`LANDMARKS #9`), toà tam giác mũi nhọn (`LANDMARKS #4`), tháp đôi nối cầu (`LANDMARKS #7`).

### 2.2. 6 mục `LANDMARKS.md` CÒN TRỐNG + gợi ý phân bổ cho 4 lô `L11–L30`
*(Tất cả đều mô tả theo dáng và vật liệu, tuyệt đối không dùng tên công trình có thật; bảng dưới để Claude tham khảo khi viết phiếu `U11..U30` và giúp Gemini lên nhanh 3 PA `U-49` ngay khi có spec.)*

| Lô | Mốc ra mắt chính (theo `Economy.cs` & Kế hoạch 100 màn) | Mục `LANDMARKS.md` còn trống phù hợp | Chiều cao mục tiêu | Bảng màu chủ đạo đọc rõ ở `393 px` |
|---|---|---|---|---|
| **L11–15** *(Chặng gạch + mở Nhà xanh L15)* | L11 Nghỉ (sau L10) · L14/L15 nhịp Khó/Dạy · **L15 mở Nhà xanh (`keep`)** | - **#10 Nhà hát mặt tiền nhiều cột & mái vòm nặng** (gạch + đá kem + vòm đồng rêu) cho L12/L14<br>- **#1 Tháp đồng hồ vuông trụ góc nặng trên đỉnh** (gạch nung + đá góc kem + chóp đá phiến) cho L13/L15<br>- Công trình gạch đô thị: **Khải hoàn cổng gạch / Ga tàu mái vòm gạch** cho L11 (ngắn, 1 pha sập đã tay sau L10) | `≥ 45 m` (gạch) | Gạch nung ấm `#BC523A` / `#D26C4E`, đá vôi kem `#EBE3D2`, mái đá phiến `#4A586A`, đồng cổ `#846234`; **Nhà xanh L15** giữ chuẩn xanh da trời–xanh dương `#A8D8FF` / `#2F56C4` + cửa sổ vàng `#FFD866` |
| **L16–20** *(Xoay camera L16 + Hard L18 + Net L19 + Boss L20)* | **L16 Xoay camera (`rotate`)** · **L18 Khó** · **L19 mở Safety Net (`net`)** · **L20 Boss** | - **#5 Tháp chùa / đền mái cong nhiều tầng chồng nhau** (tầng gạch + mái ngói tầng nặng, hợp L16 xoay tìm mặt sau hoặc L18 Khó)<br>- **#2 Toà chọc trời bậc thang Art Deco** (lùi tầng + chóp cao, hợp **L20 Boss** hoặc L18 Hard) | `45–60 m` | Thêm điểm nhấn đá xám sáng `#C6BFB2`, ngói đỏ trầm `#9E3E26`, mái đồng `#7E6238`; giữ tương phản mạnh khi viền tím Hard (`#7A2BC4`) hoặc cam Boss (`#FB8C18`) bật trên HUD |
| **L21–25** *(Bê tông L21 + Kính L23 + Thùng đỏ L25)* | **L21 mở Bê tông (`concrete`)** · **L23 Kính (`glass`)** · **L25 mở Thùng đỏ (`barrels`)** | - **#8 Toà tháp mặt dựng kính lõi bê tông** (L23 — mặt kính xanh ngọc sáng bọc lõi bê tông xám)<br>- **#6 Nhà hát mái vỏ sò cong bọc lõi bê tông** (L21/L22 — dễ nhận diện ở 393 px)<br>- **Trạm đầu mối / kho xưởng thùng nhiên liệu** (L25 — tháp điều hành bê tông + 4–6 thùng nổ đỏ rực bố trí lộ ngay chân) | `≥ 60 m` (bê tông/kính) | Bê tông sáng sạch `#D8D5CE` (tách nền cát vàng nhờ bóng vát đậm & phào `#5C6775`), kính xanh trong `#46B4D2` + vệt sáng chéo, **Thùng đỏ** dùng đúng khóa `tank` `#FF3B30` (shader tự vẽ đai kem-vàng + gân thép) |
| **L26–30** *(Tổ hợp Kính + Bê tông + Thùng đỏ + Nhà xanh + Boss L30)* | **L28 Khó** · **L30 Boss** *(sau L30: L31 Sky Strike, L36 Thép)* | - **Cầu nâng đôi / Tháp đôi công nghiệp** (kẹp nhà xanh hai bên — mẫu kinh điển của **L30 Boss**)<br>- **Khu bồn tròn mái vòm công nghiệp** (L28 Khó — kết hợp bồn trụ tròn + thùng nổ bẫy gần nhà xanh) | `≥ 60 m` | Giữ ranh giới màu 4 lớp không bao giờ trộn lẫn: **Bê tông xám ấm** (mục tiêu) · **Kính xanh lam nhạt** (dễ vỡ) · **Đỏ rực + đai vàng** (`tank` nổ) · **Xanh dương đậm + cửa vàng** (`keep` cấm phá) |

### 2.3. Ràng buộc hình học `+x / +z` cho Nhà xanh (`keep`, từ L15 trở đi)
Từ kinh nghiệm thực tế `L06–L10` (`notes-claude.md:600–604` & `L10` 2 đợt):
- Ở góc camera 45° cố định (`+X, +Z` bản web), toà nhà đặt trên đất dễ bị người chơi đánh đổ về **`+x`** (phải-dưới màn hình) hoặc **`+z`** (trái-dưới màn hình) từ hai mặt lộ.
- **L15 (Dạy Nhà xanh — chưa mở Xoay camera):** đặt Nhà xanh nằm phía **`+x`** (hoặc **`+z`**) của toà chính để tạo mối nguy nhìn thấy ngay bằng mắt, còn hướng đổ an toàn là trục vuông góc kia (**`+z`** hoặc **`+x`** — vẫn là mặt lộ không cần xoay camera!).
- **L16 (Dạy Xoay camera):** đặt Nhà xanh chặn cả hướng đổ trước mặt lộ (`+x`/`+z`), buộc người chơi vuốt xoay camera ra mặt sau để đặt TNT kéo toà đổ về phía ngược lại tránh Nhà xanh.
- **Lưu ý quan trọng để `HybridCasualToy.shader` giữ nguyên giao diện Nhà xanh & Thùng nổ:**
  - Mọi toà bảo vệ (`keep: true`) cần giữ khóa `kwall` (`#d9e8ff`) + `kroof`/`kroofN` (`#2f56c4`) + `kwin` (`#ffd866`) đúng chuẩn `Sim.cs`, và `CityBackdrop.SkinLevelMaterials` **không ghi đè tint** của các khối `keep` để shader tự chạy nhánh `isKeep` (`HybridCasualToy.shader:203–217`, đã bảo vệ chống mất màu khi sứt mẻ ở `U-75`).
  - Mọi thùng nổ cần giữ khóa `tank` (`#ff3b30`) để shader tự chạy nhánh `isBarrel` (`HybridCasualToy.shader:162–199`, vẽ thân đỏ + đai vàng kem + gờ thép) và kích thước đủ to (`r ≥ 1.1 m, h ≥ 2.4 m`) để đọc ngay ở cỡ màn hình `393 px` (khắc phục điểm trừ thùng quá nhỏ ở `L25` cũ).

---

## 3. Kiểm toán sẵn sàng Asset UI, Thẻ giới thiệu, VFX & `U-23` cho `L11–L30`

| Hạng mục Art / UI | Mốc màn | Hiện trạng trong `Assets/Resources/` & Code | Sẵn sàng? | Việc cần làm / cần Khai chốt |
|---|---|---|---:|---|
| Thẻ `NEW: BLUE BUILDING` | L15 | `UI/card-keep.png` (`44.4 KB`), `Economy.Intros` `at=15`, `Overlays.NewCardArt` khớp | **Có sẵn** | Kiểm xem có bỏ dòng gợi ý `"Protect it — keep it standing!"` (`Overlays.cs:477`) như đã bỏ ở `NEW: BRICK` hay giữ (nhà xanh là luật cấm phá — khuyến nghị **giữ** câu ngắn này để người chơi không vô tình phá nhầm ở L15) |
| Thẻ `UNLOCKED: SAFETY NET` | L19 | `Cards/art-net.png` (`81.4 KB`), `UI/ic-net.png`, `Economy.Boosters` `unlockAt=19` | **Có sẵn** | Đủ ảnh; phần hiển thị nút booster khi bật (`armed`) đã mở đề xuất `U-77c` |
| Thẻ `NEW: CONCRETE` | L21 | `UI/card-concrete.png` (`43.1 KB`), `Economy.Intros` `at=21`, `Overlays.NewCardArt` khớp | **Cần sửa copy** | `Overlays.cs:478` đang ghi **`"Heavy slabs — target the supports!"`** — mâu thuẫn với toà đặt trên đất (`U-76`)! Cần bỏ câu gợi ý (giống chốt `NEW: BRICK` 18/12) hoặc sửa khi tới L21 |
| Thẻ `NEW: GLASS` *(nếu bật ở L20/L23)* | L20–23 | **THIẾU `UI/card-glass.png`**; `Economy.Intros` chưa có dòng `glass`; `Overlays.NewCardArt` chưa có nhánh `"glass"` (rơi về `ic-boosts`) | **Thiếu** | Nếu Claude thêm intro `glass` ở L20/L23 → Gemini vẽ ngay `card-glass.png` (khối kính xanh nứt vỡ lấp lánh, đồng bộ phong cách `card-brick`/`card-barrels`) |
| Thẻ `NEW: BARRELS` | L25 | `UI/card-barrels.png` (`13.8 KB`, mới vẽ ở `U-73`), `Economy.Intros` `at=25`, `Overlays.NewCardArt` khớp | **Có sẵn** | Kiểm độ sắc nét ở `1080×1920` khi chạy `U-77-L21-25` |
| HUD Hard / Boss (`U-16`) | L18, L20, L28, L30 | `ui-pill-hud-hard`, `ui-pill-hud-boss`, `ui-node-hard*`, `ui-node-boss*`, vignette tím/cam trong `Hud.cs` | **Có sẵn** | Đã kiểm PASS ở L8; cần thêm banner đầu màn `HARD` / `BOSS` & thanh cảnh báo nhà xanh `#collat` khi Claude làm `U-61b` / `U-23` |
| VFX mảnh vỡ theo vật liệu (`U-79`) | L11–L30 | `Fx.cs` + `DebrisChunk.shader` đủ **9 `MatClass`** (`Timber`, `Brick`, `Stone`, `RoofTile`, `Concrete`, `Glass`, `Steel`, `Rc`, `Tank`) | **Có sẵn** | Khi Claude tạo mã lõi ẩn mới cho `g7u*` (L11–L30), Gemini bổ sung ngay case vào `Fx.Classify` + `CityBackdrop.SkinLevelMaterials` (giống L6–L10) |
| Âm thanh ASMR (`U-85`) | L1–L30 | `Assets/Editor/SfxGenerator.cs` kiểm toán `64/64 PASS` (đủ gỗ, gạch, kính, bê tông, thép, thùng nổ, sập dây chuyền, UI) | **Chờ nối** | Đang chờ Khai/Claude duyệt chạy `SfxGenerator.GenerateAll()` & nối `AudioMan.cs` (`NEEDS_REVIEW.md` 18/12 23:47) |

---

## 4. Kế hoạch thực thi ngay ở lượt `GO ROLE=build` kế tiếp (Unity MCP)

1. **`U-45` cho lô `L06–L10` (ưu tiên chạy ngay khi vào Unity, không sửa code nếu không cần):**
   - Chơi thật trên Unity Game view `Phone 1080×1920` như người chơi (không dùng phím `P`, 0 upgrade, chạm đặt TNT qua `Game.Tap` + bấm nút `BLAST!` thật; lưu & khôi phục Save byte-for-byte cuối lượt), **3 lượt mới/màn × 5 màn = 15 dòng** vào `unity/.loop/metrics/runs.csv`:
     - **L6 (`Leaning Bell`, `20 TNT`):** đặt chân mặt `+x` tháp chuông + dọn nhà phố còn sót ở đợt 2 nếu cần.
     - **L7 (`Mill Chimneys`, `24 TNT`):** đặt chân 3 ống khói (`A/B` đổ `+x`, `C` đổ `+z`) + góc xưởng `M`.
     - **L8 (`Star Fort` · HARD, `22 TNT`):** kiểm thử sức chịu gạch & lề kho mỏng (thử cả hướng đánh tháp góc trước rồi tháp giữ `T`, ghi rõ số lượt thắng/thua).
     - **L9 (`Wedge Tower`, `20 TNT` + Ball):** thử cả 2 cách chơi (dùng TNT mũi nhọn `W` và dùng Wrecking Ball đập đầu toà).
     - **L10 (`Twin Bridge`, `26 TNT`, nhiều đợt):** chơi đúng nhịp 2–3 đợt (đợt 1 dọn chợ `M/N`, đợt 2 hạ 2 tháp đôi `T/U` qua đống chợ).
2. **Nếu Khai duyệt `U-77c` → triển khai song song** (sửa phần nhìn `Hud.cs` armed chip + hint Ball, `Overlays.cs` `clearPill` gọn căn giữa + toast rương L10).
3. **Ngay khi Claude đẩy phiếu `U11..U15` (`U-83`) → lập tức chuyển sang vẽ trọn bộ 3 PA (`U-49`/`gate0.py`) cho `U11..U15`** theo bảng phân bổ §2 trên.
