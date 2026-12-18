# R&D #2 (`U-44` PREP) · Kiểm toán hình học 45° (`occ45`), Bãi vàng (`U-52`) & Khung hình `CameraRig` cho lô `U11–U15` (trước khi Claude dựng `U-83`)

- **Ngày soạn:** 2026-12-19 (PREP ngoài lượt trên nhánh `wt-gemini`, đồng bộ `cg-good-20261219-012305-50748-18132`; 0 Unity MCP, 0 sửa C#/scene/asset/QUEUE).
- **Câu hỏi nghiên cứu:**
  1. Bố cục tọa độ §4 trong 5 phiếu `unity/levels-gd/U11..U15/1-GD-SPEC.md` có thực sự lộ 100 % chân bài học ở góc camera `45°` thật của Unity (`CameraRig.cs`: `TURN = -PI/4`, `PITCH = 0.36 rad`, `FOV = 34°`, `1080×1920`), giữ đúng khe tối thiểu `≥ 2.5 m`, và nằm gọn trong bãi vàng `r = 18.0 m` (`U-52`) hay không?
  2. `CameraRig.cs:56` (`if (m.anchor || m.keep || m.prop) continue;`) ảnh hưởng thế nào đến khả năng nhìn thấy **Nhà xanh bảo vệ (`keep`)** trên **U15 (`Fire Hall`)** và toàn bộ các màn `keep` hiện hữu `L15–L35`?
- **Cách đo:** Port chính xác `CameraRig.Frame()` + `SolvePivotAndDist()` (`FOV = 34°`, `PITCH = 0.36`, `TURN = -PI/4`, `topInset = 102`, `botInset = 94`, `1080×1920`) và phép chiếu tia 3D (`3 × 4 = 12` mẫu trên mặt chân bài học ở `y = 0.6 / 1.2 / 2.0 / 3.0 m`, cả phối cảnh thật từ vị trí camera lẫn trực giao 45°) ra Python; hiệu chuẩn trước trên **L06, L07, L09** thật đã PASS trong Unity, sau đó chạy trên đúng tọa độ §4 của `U11..U15` và toàn bộ 11 màn `keep` trong `L01–L36.json`.
- **Kỷ luật repo public:** 0 tên game khác, 0 tên công trình thật / thương hiệu.

---

## 1. Quy tắc hình học 45° đã hiệu chuẩn trên L06 / L07 / L09 thật

Khi hai toà đặt cùng hàng dọc trục `+x` (`A` bên trái đổ `+x` sang `B` bên phải) dưới góc camera 45° (`+X, +Z` bản web = `TURN = -PI/4` Unity), tia nhìn từ tâm mặt `+x` của toà `A` là `(A.x_max, y, A.c_z)` đi theo hướng `(+1, +tan(0.36), +1)` sẽ vượt qua mép trước `B.z_max` của toà `B` **khi và chỉ khi:**

$$\Delta_{\text{vis}} = \text{gap}_x(A, B) - (B.z_{\max} - A.c_z) > 0$$

Đối chiếu trực tiếp trên 3 màn `+x` đã chạy PASS trong Unity (`Assets/Resources/Levels/L0{6,7,9}.json`):

| Màn thật đã PASS | Cặp toà `A → B` | `gap_x(A, B)` | `B.z_max − A.c_z` | **$\Delta_{\text{vis}}$** | `plan[0]` thực tế | Kết quả Unity |
|---|---|---:|---:|---:|---|---|
| **L06 `Leaning Bell`** | `T → B` | `5.00 m` | `4.00 m` | **`+1.00 m`** | `[-8.5, 1.92, 0.0]` (`T:x+`) | Lộ 100 %, PASS |
| **L07 `Mill Chimneys`** | `A → M` | `4.00 m` | `3.50 m` | **`+0.50 m`** | `[-8.5, 1.57, -7.0]` (`A:x+`) | Lộ 100 %, PASS |
| **L09 `Wedge Tower`** | `W → A` | `5.00 m` | `3.80 m` | **`+1.20 m`** | `[-2.0, 1.92, -3.8]` (`W:x+`) | Lộ 100 %, PASS |

**Ngưỡng an toàn thực nghiệm:** cần $\Delta_{\text{vis}} \ge +0.5\text{ m}$ (tốt nhất $\ge +1.0\text{ m}$ để tránh rìa phối cảnh che chân).

---

## 2. Kết quả kiểm toán 5 phiếu `U11..U15/1-GD-SPEC.md` §4 (phát hiện 5/5 màn có lỗi hình học nghiêm trọng)

| Màn | `maxR` từ `pad (0,-1)` (`≤ 18 m`) | Khe nhỏ nhất (`≥ 2.5 m`) | $\Delta_{\text{vis}}$ cặp chính | `occ45` chân lời giải (phối cảnh / trực giao) | Khung `1080×1920` (`x 0.05–0.95`, `y 0.10–0.90`) | Lỗi phát hiện cần chỉnh trước khi dựng `U-83` |
|---|---:|---:|---:|---|---|---|
| **U11 `Clock Spire`** | `17.72 m` (OK) | **`0.00 m`** (`R2↔R3` **chồng**!), `0.50 m` (`R1↔R2`) | **`-2.00 m`** (`C→R1`) | **`C:x+` = `0/12` / `0/12`** (bị `R1` che kín!) | `x [0.132, 0.883]`, `y [0.153, 0.879]` OK | (1) Spec ghi nhầm khe `C–R1` là `4.5 m`, thực tế là `2.5 m` → `R1` che **100 %** chân bài học `C:x+`; (2) `R2 (x 3..10)` và `R3 (x 10..17)` chạm chồng `0.0 m`; `R1–R2` chỉ `0.5 m`. |
| **U12 `Tiered Pagoda`** | `17.50 m` (OK) | `3.50 m` (`P↔H`) OK | **`-1.00 m`** (`P→H`) | **`P:x+` = `0/12` / `0/12`** (bị `H` che kín!); `P:z+` = `12/12` | `x [0.116, 0.891]`, `y [0.219, 0.866]` OK | `P` và `H` cùng `z = -7`, khe `3.5 m < hd(H) = 4.5 m` → đường thắng chính `+X` (`P → H`) bị `H` che **100 %** ở góc mở màn `45°`! |
| **U13 `Deco Steps`** | `17.09 m` (OK) | **`1.50 m`** (`D2↔D3` < 2.5 m) | **`-2.50 m`** (`D1→D2`), **`-3.50 m`** (`D2→D3`) | **`D1:x+` = `0/12` / `0/12`** (bị `D2` che!); **`D2:x+` = `0/12`** (bị `D3` che!) | `x [0.223, 0.883]`, `y [0.177, 0.880]` OK | (1) Cả 2 mặt kích domino `+X` (`D1:x+` và `D2:x+`) đều bị toà kế bên che **100 %**; (2) Spec ghi nhầm khe `D2–D3` là `3.5 m`, thực tế `6.5 → 8.0` chỉ còn **`1.5 m`**. |
| **U14 `Dome Opera` (Khó)** | `17.89 m` (sát trần) | **`0.00 m`** (`F↔W1` & `F↔W2` **chồng**!), `0.50 m` (`V↔F`) | N/A (`F` bịt kín) | **Cả 5 mặt/trụ `V` (`z+right`, `x+front`, `x+`, `z+`, `z+left`) = `0/12`**, `W1:z+` = **`0/12`** | `x [0.156, 0.911]`, `y [0.140, 0.880]` OK | (1) `F (x -9..+9, z 1.5..8.5)` **cắt chồng trực tiếp** `W1/W2 (x ±9..±16, z -9..3)` → hoàn toàn **không có khe `F–W2`** như §4/§6 mô tả; (2) **100 % trụ vòm `V` bị che kín**, người chơi không thể chạm trụ vòm ở Đợt 1 như lời giải §6! |
| **U15 `Fire Hall` (`keep`)** | **`19.83 m` OVER!** (`+1.83 m`) | **`0.50 m`** (`G1↔G2` < 2.5 m) | **`0.00 m`** (`T→G1`, sát mép) | `T:x+` = **`4/12`** (phối cảnh bị `G1` che `2/3`!); `T:z+` = `12/12` | **`K` (`keep`) = `x [-0.130, 0.201]` OOB!** (cắt mất ~40 % trường xanh ngoài mép trái!) | (1) Tính nhầm khoảng cách pad: `G2 (16.5, -12)` cách `(0,-1)` là **`19.83 m`**, `K (-14.5, 12.5)` là **`19.81 m`** (> `18.0 m` fail `U-52`); (2) `T:x+` bị `G1` che 67 % ở phối cảnh thật; (3) `G1–G2` chỉ `0.5 m`; (4) **`CameraRig.cs:56` bỏ qua `m.keep` khiến trường xanh `K` bị cắt ra ngoài mép trái màn hình!** |

---

## 3. Phát hiện lỗi hệ thống trong `CameraRig.cs:56` trên TOÀN BỘ màn `keep` (`L15–L35` + `U15`)

Kiểm tra trực tiếp `Assets/Scripts/CameraRig.cs:56`:
```csharp
if (m.anchor || m.keep || m.prop) continue;
```
Vì `Frame()` loại `m.keep` khỏi hộp `boxes` và `all`, khi `dBox < dPad` camera chỉ đóng khung quanh các toà tính điểm (`heroXZ`), đẩy toà xanh bảo vệ (`keep`) văng ra sát hoặc **tràn hẳn ngoài màn hình `1080×1920`**.

Mô phỏng chính xác `CameraRig.Frame()` trên toàn bộ **11 màn có `keep` trong `L01–L36.json`** + **`U15 Fire Hall` mới**:

| Màn (`keep`) | `dist` hiện tại → sau sửa | Khung `KEEP` hiện tại (`xMin..xMax`) | Trạng thái hiện tại | Khung `KEEP` khi gồm `m.keep` (`xMin..xMax`) | Khung toàn bộ (`yMin..yMax`) | Trạng thái sau sửa |
|---|---:|---|---|---|---:|---|
| **U15 `Fire Hall` (bản sửa tọa độ §4)** | `116.4 → 125.5 m` | **`[-0.042, 0.242]`** *(spec gốc: `-0.130`!)* | **OOB (cắt trái!)** | **`[0.114, 0.368]`** | `[0.221, 0.861]` | **PASS** |
| **L15** *(cũ)* | `189.0 → 189.0 m` | `[0.307, 0.499]` | OK | `[0.307, 0.499]` | `[0.212, 0.749]` | **PASS** |
| **L17** | `163.4 → 159.1 m` | `[0.337, 0.503]` | OK | `[0.347, 0.517]` | `[0.181, 0.800]` | **PASS** |
| **L19** | `102.2 → 92.3 m` | **`[0.026, 0.288]`** | **OOB (`< 0.05`)** | **`[0.081, 0.368]`** | `[0.285, 0.656]` | **PASS** |
| **L20** | `81.1 → 101.7 m` | `[0.115, 0.389]` | OK | `[0.257, 0.487]` | `[0.300, 0.695]` | **PASS** |
| **L24** | `76.8 → 94.2 m` | `[0.095, 0.389]` | OK | `[0.230, 0.481]` | `[0.323, 0.665]` | **PASS** |
| **L26** | `70.5 → 84.3 m` | **`[0.811, 1.098]`** | **OOB (cắt phải!)** | **`[0.688, 0.931]`** | `[0.288, 0.660]` | **PASS** |
| **L27** | `106.0 → 98.9 m` | `[0.669, 0.795]` | OK | `[0.649, 0.784]` | `[0.296, 0.680]` | **PASS** |
| **L28** | `189.4 → 190.0 m` | `[0.279, 0.360]` | OK | `[0.282, 0.362]` | `[0.322, 0.668]` | **PASS** |
| **L30** *(Boss)* | `158.5 → 180.6 m` | **`[0.029, 0.715]`** | **OOB (`< 0.05`)** | **`[0.161, 0.749]`** | `[0.332, 0.627]` | **PASS** |
| **L33** | `103.3 → 141.1 m` | **`[0.206, 1.151]`** | **OOB (cắt phải!)** | **`[0.255, 0.935]`** | `[0.388, 0.610]` | **PASS** |
| **L35** | `114.5 → 118.7 m` | **`[0.291, 0.952]`** | **OOB (`> 0.95`)** | **`[0.298, 0.935]`** | `[0.268, 0.699]` | **PASS** |

- **Kết luận §3:** Sửa đúng 1 điều kiện trong `CameraRig.cs:56` (`if (m.anchor || m.prop) continue;`, vùng Art của Gemini) giữ **0.0000 % thay đổi** trên toàn bộ `L1–L14` (không có `keep`), đồng thời đưa **6/12 màn `keep` bị cắt biên (`U15`, `L19`, `L26`, `L30`, `L33`, `L35`) về 12/12 PASS sạch trong `[0.081, 0.935] × [0.181, 0.861]`**!

---

## 4. Bảng tọa độ hiệu chỉnh đề xuất cho Claude khi dựng `U-83` (`U11..U15`)

Giữ nguyên **100 % kiến trúc, chiều cao, dáng công trình PA1 (`U-88`) và bài học từng màn**, chỉ hiệu chỉnh nhẹ vị trí/bề rộng mặt bằng (và dịch bậc `-z` `1.5–2.0 m` cho hàng domino `U13` để giữ chồng sâu `84–85 %` mà vẫn lộ sạch mặt `+x`):

### U11 · `Clock Spire` (pad `(0, -1)`, `r = 18 m`)
| Toà | Tâm `(x, z)` mới | Mặt bằng `w × d` (m) | Cao (m) | Kiểm toán sau sửa |
|---|---|---|---:|---|
| **C** tháp | `(-12.5, -1.0)` | `8.0 × 9.0` | `46` | `maxR = 17.24 m ≤ 18 m` · khe `C–R1 = 5.0 m`, `R1–R2 = 2.5 m`, `R2–R3 = 2.5 m` |
| **R1** nhà | `(-1.0, -1.5)` | `5.0 × 7.0` | `16` | $\Delta_{\text{vis}}(C \to R1) = +2.0\text{ m}$ → **`C:x+ = 12/12`**, `C:z+ = 12/12`, `R1–R3:z+ = 12/12` |
| **R2** nhà | `(6.5, -2.0)` | `5.0 × 7.0` | `15` | Tầm quét `C → R3` tâm–tâm = `26.5 m = 0.58 × H` (trong ngưỡng `0.8 × H`) |
| **R3** nhà | `(14.0, -2.5)` | `5.0 × 7.0` | `15` | Khung `1080×1920`: `x [0.132, 0.883]`, `y [0.159, 0.879]` (`dist = 120.0 m`) |

### U12 · `Tiered Pagoda` (pad `(0, -1)`, `r = 18 m`)
| Toà | Tâm `(x, z)` mới | Mặt bằng `w × d` (m) | Cao (m) | Kiểm toán sau sửa |
|---|---|---|---:|---|
| **P** tháp | `(-7.5, -6.5)` | `9.0 × 10.0` | `45` | `maxR = 16.65 m ≤ 18 m` · khe `P–H = 5.5 m`, `P–B = 5.0 m` |
| **H** điện thờ | `(7.5, -7.5)` | `10.0 × 7.0` | `15` | $\Delta_{\text{vis}}(P \to H) = +3.0\text{ m}$ → **`P:x+ = 12/12`**, **`P:z+ = 12/12`**, `H/B = 12/12` |
| **B** lầu chuông | `(-7.5, 7.5)` | `7.0 × 8.0` | `16` | Tầm đổ `P → H = 15.0 m (0.33 × H)`, `P → B = 14.0 m (0.31 × H)` · Khung `x [0.092, 0.892]`, `y [0.208, 0.880]` |

### U13 · `Deco Steps` (pad `(0, -1)`, `r = 18 m`)
| Toà | Tâm `(x, z)` mới | Mặt bằng `w × d` (m) | Cao (m) | Kiểm toán sau sửa |
|---|---|---|---:|---|
| **D1** cao nhất | `(-11.0, -1.5)` | `9.0 × 10.0` | `50` | `maxR = 17.44 m ≤ 18 m` · khe `D1–D2 = 4.0 m`, `D2–D3 = 3.5 m`, `D2–S = 5.25 m` |
| **D2** giữa | `(1.25, -3.5)` | `7.5 × 8.5` | `38` | $\Delta_{\text{vis}}(D1 \to D2) = +1.75\text{ m}$, $\Delta_{\text{vis}}(D2 \to D3) = +1.00\text{ m}$ → **`D1:x+ = 12/12`**, **`D2:x+ = 12/12`** |
| **D3** phải | `(12.0, -5.0)` | `7.0 × 8.0` | `28` | Chồng chiếu trục Z: `D1–D2 = 7.25 m (85 %)`, `D2–D3 = 6.75 m (84 %)` → domino đè giữa thân chắc chắn |
| **S** lối tàu điện | `(4.0, 7.5)` | `4.0 × 3.0` | `5` | Tầm domino `0.24 × H1` / `0.28 × H2` · Khung `x [0.176, 0.894]`, `y [0.178, 0.880]` (`dist = 129.6 m`) |

### U14 · `Dome Opera` · Khó (pad `(0, -1)`, `r = 18 m`)
| Toà | Tâm `(x, z)` mới | Mặt bằng `w × d` (m) | Cao (m) | Kiểm toán sau sửa |
|---|---|---|---:|---|
| **V** khối vòm | `(0.0, -6.5)` | `11.0 × 11.0` | `46` | `maxR = 16.89 m ≤ 18 m` · khe `V–F = 4.25 m`, `V–W1/W2 = 4.25 m`, `F–W1/W2 = 5.62 m` (0 chồng lấn!) |
| **F** sảnh hàng cột | `(0.0, 5.5)` | `10.0 × 4.5` | `15` | **`V:z+right = 12/12`** & **`V:x+front = 12/12`** lộ sạch qua khe `F–W2`! `V:z+` giữa vẫn bị `F` che nhẹ (`4/12`) giữ đúng bẫy màn Khó |
| **W1** cánh trái | `(-12.5, -4.0)` | `5.5 × 8.5` | `15` | Giữ đối xứng cổ điển 100 % với `W2`; Đợt 1 `V` đổ `+z` đập sập `F` → Đợt 2 lộ `12/12` `W1` để dọn *(nếu muốn `W1:z+` chạm ngay Đợt 1: kéo `W1` ra `z = -1.5`, lộ `8/12`, `pad = 16.77 m`)* |
| **W2** cánh phải | `(12.5, -4.0)` | `5.5 × 8.5` | `15` | `W2:z+ = 12/12`, `F:z+ = 12/12` · Khung `x [0.217, 0.887]`, `y [0.158, 0.880]` (`dist = 117.7 m`) |

### U15 · `Fire Hall` · Nhà xanh `keep` (pad `(0, -1)`, `r = 18 m`)
| Toà | Tâm `(x, z)` mới | Mặt bằng `w × d` (m) | Cao (m) | Kiểm toán sau sửa |
|---|---|---|---:|---|
| **T / S** tháp & trạm | `(-8.5, -5.5)` | `8.0 × 9.0` | `45` | `maxR = 17.68 m ≤ 18 m` (hết tràn `+1.83 m`!) · khe `T–G1 = 4.75 m`, `G1–G2 = 2.5 m`, `T–K = 6.25 m` |
| **G1** nhà xe 1 | `(3.5, -6.5)` | `6.5 × 8.0` | `13` | $\Delta_{\text{vis}}(T \to G1) = +1.75\text{ m}$ → **`T:x+ = 12/12`** (lời giải đúng), **`T:z+ = 12/12`** (bài sai → OOPS) |
| **G2** nhà xe 2 | `(12.0, -6.5)` | `5.5 × 7.5` | `13` | `G1:z+ = 12/12`, `G2:z+ = 12/12`; khoảng cách TNT lời giải `(-4.5, -5.5)` tới mép `K (z = +5.25)` là **`11.16 m ≥ 10 m`** |
| **K** trường xanh (`keep`) | `(-7.5, 8.5)` | `9.5 × 6.5` | `10` | Với bản vá `CameraRig.cs:56`: **`K` ở `x [0.114, 0.368], y [0.235, 0.410]`** (toàn bộ 4 toà trong `x [0.114, 0.900], y [0.221, 0.861]`, `dist = 125.5 m`) |

---

## 5. Đề xuất hành động (≤ 3 mục cho `QUEUE.md` ở lượt build kế tiếp, không thêm tính năng mới)

1. **`U-89` (gemini, `proposed` — sửa lỗi khung hình `CameraRig.cs:56`):** Đổi `if (m.anchor || m.keep || m.prop) continue;` → `if (m.anchor || m.prop) continue;` để mọi toà xanh bảo vệ (`keep`) luôn lọt trọn trong viewport `x 0.05–0.95, y 0.10–0.90` ở góc Plan `1080×1920` (khắc phục 6/12 màn `keep`: `U15` `-0.130`, `L19` `0.026`, `L26` `1.098`, `L30` `0.029`, `L33` `1.151`, `L35` `0.952`; không đổi 1 pixel nào trên `L1–L14`).
2. **`U-83` (claude, lưu ý dựng L11–L15 — không cần mở dòng mới):** Khi dựng `L11–L15` trong `unity/tools/levelgen/levels.js`, áp bảng tọa độ §4 ở trên (nhất là tách chồng `F↔W1/W2` ở `U14`, kéo `G2`/`K` về trong `pad r = 18 m` ở `U15`, và giữ $\Delta_{\text{vis}} \ge +1.0\text{ m}$ cho mọi mặt `+x` ở `U11/U12/U13/U15`). Không cần vẽ lại `U-88` (kiến trúc, chiều cao, vật liệu và mặt đứng PA1 giữ nguyên 100 %).
3. **Chấm `U-44` (`metrics/feedback.csv`):** Ghi 5 dòng góp ý cấu trúc/thiết kế cho phiếu `U11–U15` vào `unity/.loop/metrics/feedback.csv` ở lượt GO build kế tiếp (tránh sửa CSV trong PREP).
