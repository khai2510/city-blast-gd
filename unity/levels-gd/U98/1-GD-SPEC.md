# Màn 98 · Old Town · phiếu (U-301 / U-354, thiết kế lại v2)

Bậc: **Thường (N)**. Bài: đọc chân gạch (2 TNT) và chân đá khối (3 TNT) quanh quảng trường chợ phố cổ + hạ đủ sáu căn nhà riêng biệt vây quanh đài phun nước. Slot 98. Kiểu nhà trong `lv/K98-oldtown.js`: `g7uSquare98` (quảng trường lát đá vòng tròn đồng tâm + đài phun nước đá tạc giữa sân), `g7uHouse98` (sáu căn nhà phố cổ châu Âu độc lập với tầng trệt cửa hàng mái che sọc, ba tầng trên `g7uDoHead` đặc và năm dáng mái riêng: khung gỗ trát vữa `tim`, đầu hồi bậc thang `step`, mái vườn tường hoa `flat`, mái đá phiến bốn dốc có cửa mái `hip`, mái ngói đỏ hai dốc `tile`). Không cơ chế mới, không toà xanh, không thùng đỏ, không tường màu xanh dương (tránh lẫn nhà xanh).
**Vị trí trong game: 95** (tệp vẫn là `L98`, bậc Thường, giữa `L94 Steel Lattice` và `L96 Hanging Gardens`).
Trạng thái: **v2 (Biến thể 1) — ĐẠT trên web (02/01 11:10, `check.js` 0 lỗi, `12/12` hướng cô lập tự đổ `97–100 %` & `12/12` `0 %` domino, `solStack` `28.9 → 97.4 % WIN`, `Yw9` chồng bom Unity `29.5–35.5 %`, `Yw10` `37.0 %`, `T` trên cao `4.4 %` cả 6 nhà, `solw.js` khớp `0.0000 m`); đã xuất JSON vào `unity/.loop/run/plan-3010/levels/cho-do/L98.json` & `L98.txt` (mã nguồn tại `cho-do/L98-src/`) chờ Lead đo Unity.**

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Sáu căn nhà phố cổ sáu màu – năm kiểu mái vây thành vòng tròn cân đối quanh quảng trường lát đá có đài phun nước ở chính giữa: hàng trước đối mặt người chơi là một căn khung gỗ chân gạch đỏ (`A`) cạnh một căn đầu hồi bậc thang chân đá khối dày (`B`); phía sau và hai bên là nhà mái vườn xanh rêu (`C`), quán trọ mái đá phiến hồng đất (`D`), tiệm bánh mái ngói vàng nghệ (`E`) và hiệu thuốc khung gỗ (`F`) |
| Thử đầu tiên | Đặt 1 quả vào trụ gạch căn khung gỗ gần nhất (`A`): nhà đứng im (`0.1 %`). Chồng 2 quả vào trụ gạch đó thì `A` đổ gọn (`97–100 %`); chồng 2 quả vào trụ đá của căn đầu hồi bậc thang kế bên (`B`) thì `B` chỉ vỡ tấm cửa kính cửa hàng và đứng vững (`4.4 %`) |
| Khoảnh khắc "à" | Hai căn chân gạch đỏ (`A, D`) cần 2 quả, bốn căn chân đá khối có mạch ngang (`B, C, E, F`) cần 3 quả; tổng 5 căn nặng nhất chỉ đạt `84.28 % < 85 %` nên bắt buộc hạ đủ cả sáu căn mới thắng |
| Khoảnh khắc đã mắt | Đợt 1 (7 TNT) hạ gọn hai căn chân gạch đối diện (`A, D`) cùng căn đầu hồi bậc thang (`B`, `28.9 %` web / ~`48.6 %` khối lượng, `3/6` nhà `100 %`); đợt 2 (9 TNT) hạ nốt ba căn chân đá (`C, E, F` → **`99.6 %` web / `97.4 %` stack WIN**, `6/6` nhà đổ sạch quanh đài phun nước) |
| Vì sao có thể chưa xong | Chỉ chồng 2 quả lên trụ đá của `B/C/E/F`, hoặc bỏ sót 1 trong 6 căn (`84.28 % < 85 %`) |
| `ftip` (thua) | **Stone shop piers take three bombs.** (6 từ) |
| `dud` | "Brick takes two, stone takes three!" |

## 2. Bảng khối lượng, chịu lực & tầm ngã (chuẩn `cb-level-factory` §4.1)
Bố cục **vòng phố cổ 6 nhà quanh quảng trường đài nước `(0, 0)`**:
- Bốn nhà góc `(±7.6, ±12.4)` và hai nhà cổng chợ Đông–Tây `(±12.2, 0.0)`.
- Ở góc mở màn 45°, toạ độ ngang trên màn hình `u = (x − z) / √2` của sáu căn trải đều đối xứng hoàn toàn quanh đài phun nước `u = 0`: `−14.14 (A), −8.63 (F), −3.39 (B), [Đài nước 0.0], +3.39 (E), +8.63 (C), +14.14 (D)` (**`min Δu = 5.24 m`** → cả 6 căn lộ trọn, không căn nào che khuất căn nào).
- Khoảng hở hình học dương (`≥ +0.40 m`) trên cả 8 hướng ngã (4 chéo `±45°` + 4 trục `±x/±z`) nên **12/12 hướng cô lập đạt `0 %` domino** — không có phản ứng dây chuyền giữa hai nhà bất kỳ.
- **Khác màn kề & các màn U-354 khác:** `L94` (vị trí 94, Khó) một tháp thép giằng vàng 63 m + hai khối thấp; `L96` (vị trí 96, Thường) hai cao ốc văn phòng trắng trên tầng vườn hở; `L92` cặp tháp xẻ đôi hiện đại đá ngà–kính đồng + 4 cánh vườn; `L93` quảng trường toà án gạch đỏ 5 toà cối xay gió quanh tháp đồng hồ; `L99` hàng bốn tháp ống đàn phong cầm. `L98` là **vòng chợ phố cổ 6 nhà** rực rỡ quanh đài phun nước lát đá.

| Toà | x, z | Mặt bằng · Cao thân (mái) | Khối lượng % điểm | Chân tầng trệt | Số TNT cần | Hướng ngã | Ngã trúng ai |
|---|---|---|---|---|---|---|---|
| A (Nhà khung gỗ vàng kem `tim`) | `−7.6, +12.4` | `4.1×4.1` · `13.45 m` (`16.0 m`) | **15.72 %** | Gạch đỏ (`bk`, `pw 1.28`, `pierTnt 2.05`, `hp 366`, `weak-tip`, `shove 3.8`, `shoveAll 1`, `jointK 1.8`) | **2** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`A_out`, `A_in`) |
| B (Nhà đầu hồi bậc thang đất nung `step`) | `+7.6, +12.4` | `4.1×4.1` · `13.45 m` (`16.0 m`) | **17.14 %** | Đá khối (`concrete`, `pw 1.32`, `pierTnt 2.95`, `hp 628`, `weak-tip`, `shove 6.5`, `shoveAll 1`, `jointK 1.9`) | **3** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`B_out`, `B_in`) |
| C (Nhà mái vườn xanh rêu `flat`) | `+12.2, 0.0` | `4.1×4.1` · `13.45 m` (`14.8 m`) | **17.14 %** | Đá khối (`concrete`, `pw 1.32`, `pierTnt 2.95`, `hp 628`, `weak-tip`, `shove 6.5`, `shoveAll 1`, `jointK 1.9`) | **3** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`C_out`, `C_in`) |
| D (Quán trọ mái đá phiến hồng đất `hip`) | `+7.6, −12.4` | `4.1×4.1` · `13.45 m` (`16.0 m`) | **15.72 %** | Gạch đỏ (`bk`, `pw 1.28`, `pierTnt 2.05`, `hp 366`, `weak-tip`, `shove 3.8`, `shoveAll 1`, `jointK 1.8`) | **2** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`D_out`, `D_in`) |
| E (Tiệm bánh mái ngói vàng nghệ `tile`) | `−7.6, −12.4` | `4.1×4.1` · `13.45 m` (`16.0 m`) | **17.14 %** | Đá khối (`concrete`, `pw 1.32`, `pierTnt 2.95`, `hp 628`, `weak-tip`, `shove 6.5`, `shoveAll 1`, `jointK 1.9`) | **3** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`E_out`, `E_in`) |
| F (Hiệu thuốc khung gỗ mơ `tim`) | `−12.2, 0.0` | `4.1×4.1` · `13.45 m` (`16.0 m`) | **17.14 %** | Đá khối (`concrete`, `pw 1.32`, `pierTnt 2.95`, `hp 628`, `weak-tip`, `shove 6.5`, `shoveAll 1`, `jointK 1.9`) | **3** | 4 hướng chéo `±45°` | `0 %` domino cả 2 hướng (`F_out`, `F_in`) |

- **Cộng thử cách rẻ nhất với 1/3 TNT (`9` trong `28` quả):**
  - **Cú ngã lớn nhất một nhà:** `B/C/E/F` = **`17.14 %`** (`<< 50 %`).
  - **Tổng 5 nhà nặng nhất (`B + C + E + F + A`):** **`84.28 % < 85 %`** → **bắt buộc phải hạ đủ cả 6 nhà mới thắng.**
  - Với `9` quả đợt 1: tối ưu nhất chỉ phá trọn được **3 trụ** (`A(2)+D(2)+B(3) = 7` quả, dư `2` quả đặt lên trụ đá không gãy `492 < 628 HP` → **`48.6 %`** trần khối lượng; hoặc `B(3)+C(3)+E(3) = 9` quả → **`51.4 %`**). Đo thật với `stack-patch.js` trên 4 tổ hợp `Yw9`: **`29.5–35.5 %`** (`<< 60 %`), kể cả `Yw10` (`10/28` TNT) cũng chỉ **`37.0 %`** (`4/6` nhà đổ, `E/F` đứng `0 %`).
- Góc xa nhất mục tiêu `farT = 17.4 m` (`≤ 17.7 m`), `far = 17.9 m` (`pad.r = 19 m`).

## 3. Vật liệu và bảng màu
- Giữ trọn bảng màu ấm đặc trưng của `Old Town`: vàng nghệ `#E0B45C`, đất nung `#C86848`, kem ấm `#F2E2BE`, hồng đất `#D99A86`, xanh rêu nhạt `#9CB08A`, kem mơ `#E8CDA0`; khung gỗ nâu sẫm `#6B4630`, cửa chớp xanh rêu `#6F8F74` & nâu `#8A5A45`; mái ngói đỏ `#B85C3A`/`#9A4A33`, mái đá phiến `#66707C`, mái nâu `#80503A`; mái che cửa hàng sọc trắng–đỏ/vàng/rêu/hồng; quảng trường đá be `#E4D5B8`/`#CCB896` và nước đài phun xanh ngọc nhạt `#9CCBC4`. Không dùng màu xanh dương.
- Phân biệt rõ chân tầng trệt: bốn nhà 3 TNT (`B, C, E, F`) dùng trụ đá khối thô 4 lớp mạch tối `#CDBFA8`/`#A39682`/`#7B7061`; hai nhà 2 TNT (`A, D`) dùng trụ gạch đỏ ấm `#B85C42`/`#92402C` đế đá.
- Chịu lực: 4 trụ góc mỗi nhà (`skin: { def: "glass" }` đối xứng bốn mặt cửa kính cửa hàng, không bị tường kín lệch góc khi chồng bom), `weak-tip` + `shoveAll: 1` (đá `6.5`, gạch `3.8`), `u70.bond 1.5`, `jointK` tầng trệt (`floorMax: 0`, đá `1.9`, gạch `1.8`). Các tầng trên dùng khối `g7uDoHead` đặc (3 tầng + mái `g7uShin`) nên tổng khối giảm từ `336` xuống **`85`** (mối nối `837 → 144`, mảnh trang trí `2321 → 1243`) và `T` tầng trên chỉ **`4.4 %`** trên cả 6 nhà.
- Biên máu trụ (`perTnt` gạch `222`, đá `246`):
  - Trụ gạch (`hp 366`): `1` TNT = `222` (`−144 HP`, đứng `0.1 %`); `2` TNT = `444` (`+78 HP`, gãy chắc).
  - Trụ đá (`hp 628`): `2` TNT = `492` (`−136 HP`, đứng vững `4.4 %`); `3` TNT = `738` (`+110 HP`, gãy chắc cả Web & Unity).

## 4. Lời giải mẫu (16 trong 28 TNT, hai đợt)
1. **Đợt 1 (7 TNT):** `A:z+ [1]` ×2, `D:x+ [0]` ×2, `B:z+ [1]` ×3 → hạ sạch hai nhà chân gạch và căn đầu hồi bậc thang (`web 28.9 %`, ~`48.6 %` khối lượng, `3/6` nhà `100 %`).
2. **Đợt 2 (9 TNT):** `C:z+ [1]` ×3, `E:x+ [1]` ×3, `F:x+ [1]` ×3 → hạ nốt ba nhà chân đá (**`6/6` nhà đổ sạch, web `99.6 %` WIN / stack `97.4 %` WIN**).

## 5. Số đo (web + chồng bom `stack-patch.js`, v2 biến thể 1 — 02/01 11:10)
| Khối | Mối nối | TNT | Đứng yên 8 s | Lời giải 2 đợt (`solw`) | `oneWave` (10 TNT) | `Yw9` chồng bom (`9/28`) | `Yw10` chồng bom (`10/28`) | Cô lập 6 nhà (12 hướng) | `T` 1 quả 1/3 trên |
|---|---|---|---|---|---|---|---|---|---|
| **85** | **144** | **28** | **0 gãy, 0 chết, trôi 0.001 m, 0 %** | **28.9 → 99.6 % WIN** (`7+9 = 16` TNT; `start == live`; stack **`28.9 → 97.4 % WIN`**) | **39.3 %** | **29.5–35.5 %** (tối đa 3/6 nhà đổ) | **37.0 %** (`4/6` nhà đổ, `E/F` `0 %`) | **12/12 tự đổ `97–100 %`; 12/12 `0 %` domino** | **4.4 %** cả 6 nhà (`A–F`) |

- `check.js`: **0 fails** (`far 17.9 m`, `farT 17.4 m`, `padR 19 m`, `one 0.1 %`).
- `export-levels.js`: `85 bodies, 144 bonds, 6 base groups, 1243 decor pieces (box/cyl/sph/lit/ibox/ibush/cone)`, JSON `138 KB` tại `unity/.loop/run/plan-3010/levels/cho-do/L98.json` kèm kế hoạch đợt `L98.txt` (`solw.js` khớp `0.0000 m`, `start == live`) và mã nguồn đầy đủ tại `cho-do/L98-src/`.

## 6. Tự phá (v2, có `stack-patch.js` mô phỏng chồng bom Unity)
- `1` TNT trụ gạch `A`/`D`: **`0.1 %`** (`down 1 %`). `2` TNT chồng trụ đá `B`/`C`/`E`/`F`: **`4.4 %`** (`down 22 %`, cả bốn nhà vẫn đứng vững).
- `Yw9` (`9/28` TNT = 1/3 kho): `A(2)+D(2)+B(3)+C(2) = 33.4 %`, `Yw9_ADB_in = 35.5 %`, `B(3)+C(3)+E(3) = 29.5 %`, `A(2)+D(2)+F(3)+E(2) = 30.4 %`.
- `Yw10` (`10/28` TNT > 1/3 kho): `A(2)+D(2)+B(3)+C(3) = 37.0 %` (`E: 0 %, F: 0 %`).
- Cô lập 6 nhà (hướng ra ngoài & hướng vào trong): **12/12 hướng tự đổ gọn `97–100 %` và 12/12 hướng `0 %` domino** sang mọi nhà còn lại.
- `1` TNT tầng trên cùng (`m6phys T` proxy, `floor 3`): **`4.4 %`** trên cả 6 nhà `A–F` (`<< 30 %`).

## 7. Rủi ro khi sang Unity (cần xác nhận qua `cho-do/L98.json`)
- Xác nhận trên Unity: `Yw9` (`9/28` TNT) đạt `0/3` thắng (`< 65 %`), `sol` `7+9` thắng `3/3` nhanh + `5/5` thật, `m6phys S` đạt `OK(tipped)` nhờ `shoveAll: 1` (đá `6.5`, gạch `3.8`).
- So với v1 (`336` khối / `837` mối / `2321` mảnh trang trí), v2 nhẹ gấp `4×` về vật lý (`85` khối / `144` mối) và giảm gần một nửa trang trí (`1243` mảnh), giúp khung hình mượt hơn hẳn ở `1320×2868`.
- Xác nhận bot mù `noise 1` (6 × 3) đạt dải Thường (`≥ 12/18`): `16/28` TNT dư tới `12` quả, trộn 2 chân gạch (2) + 4 chân đá (3), cả 6 nhà lộ rõ ngay ở góc mở màn (`min Δu = 5.24 m`).

## 8. Gợi ý art
1. Sáu căn nhà sáu màu ấm và năm dáng mái cổ điển châu Âu (khung gỗ trát vữa, đầu hồi bậc thang viền trắng, mái vườn xanh rêu, mái đá phiến có cửa mái và chóp vàng, mái ngói đỏ cửa chớp gỗ), có mái che cửa hàng sọc màu ở tầng trệt.
2. Phân biệt rõ ngay bằng mắt: hai căn chân gạch đỏ ấm (`A, D`) và bốn căn chân đá khối thô có mạch ngang (`B, C, E, F`).
3. Quảng trường lát đá vòng tròn đồng tâm với đài phun nước tạc đá và mặt nước xanh ngọc ở chính giữa.

## 9. Lịch sử đo Unity
- **v1 (`111ab077`, build 02/01 04:5x, ĐÃ GỠ):** ba khu lớn `2×2` nhà (`A 32 %`, `B 33 %`, `C 36 %`, ngõ hẹp `3.4 m`, `336` khối / `837` mối / `2321` mảnh trang trí). Trượt luật đợt 1: `Yw10` (`10/32` TNT, bỏ 2 trong 6 trụ) **WIN 88.6 % và 87.2 %** (web `38.2 %`): `A 105/105`, `B 99–102/102`, `C 110/126`.
- **v2 (Biến thể 1, 02/01 11:10, Gemini U-354):** thiết kế lại toàn bộ từ thẻ theo chuẩn `cb-level-factory` (vòng phố cổ 6 nhà độc lập cân đều `15.72–17.14 %` quanh quảng trường đài phun nước: 2 gạch 2 TNT `A, D` + 4 đá khối 3 TNT `B, C, E, F`; tổng 5 nhà nặng nhất `84.28 % < 85 %`; `28` TNT; `12/12` hướng cô lập tự đổ `97–100 %` & `12/12` `0 %` domino; `Yw9` chồng bom `29.5–35.5 %`, `sol` `7+9 = 16/28` WIN `99.6 %` web / `97.4 %` stack; `85` khối / `144` mối). Đã xuất vào `unity/.loop/run/plan-3010/levels/cho-do/L98.json` & `L98.txt` (mã nguồn `cho-do/L98-src/`) chờ Lead đo Unity (`do-unity/ket-qua-tong.md`).
