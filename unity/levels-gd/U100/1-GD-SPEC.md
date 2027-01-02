# Màn 100 · City Crown · phiếu bản 2 Boss `56/15/15/15` (U-301 / U-354)

Bậc: **Siêu khó, Boss (B)** · Slot: **100** (vị trí **100**, màn trùm kết bộ 100 màn) · Bài: **L6 dồn bom 4 quả vào trụ granit dày + L2 hạ hai trụ kề nhau trên tháp vương miện chính (`stiff-tip`) rồi quét ba đình chầu xung quanh**.

**Lý do thiết kế lại bản 2 (2027-01-02 15:1x, theo kết luận `a2b2 13:55 / 14:45` & `Lead 13:46`):**
- Bản 1 (`5` tháp chia đều `26/20/20/17/17 %`, `N = 30`) đo nhanh trên Unity qua lối rẻ (`46.6 %`) và `T` (`10.9 %`), nhưng **TRƯỢT bot `16/18`** (`moi 4/6, thuong 6/6, gioi 6/6`; Siêu khó cần **`5–9/18`**) và lời giải sát mép (`86.9 %`, cần `≥ 90 %`).
- Theo đúng quy luật `a2b2` (`LEVEL-SKILL.md` 14:45, bằng chứng `L94 bản 2` `56/15/15/15` đạt đủ `bot 10/18`, `T 0.2`): đổi sang **1 Tháp Vương miện trung tâm uy nghi (`55.86 %` khối lượng, cao `~46.8 m` đỉnh vương miện — gấp >2× nhà phụ) + 3 Đình Hầu Cận thấp (`14.71 %` mỗi nhà, cao `17.1 m` thân / `~19.5 m` chóp vàng)** đặt lệch vào **3 góc chéo trống** ngoài cả 4 hành lang ngã trục của tháp chính.

## 1. Người chơi thấy gì
- **Cảm giác:** màn trùm kết bộ uy nghi và đọc ra ngay trong 1 giây đâu là **toà chính** — **Tháp Vương miện `T`** cao `~46.8 m` (bằng 6 tầng thân đồng nhất đá ngà–thép ruby–cột vàng + điện vương miện 12 tia nắng nạm ruby–ngọc trai và mái vòm ruby) ngự ở trung tâm hậu cảnh `(-3.8, -3.8)`, kết nối qua ba đại lộ đá cẩm thạch viền vàng tới **3 Đình Hầu Cận thấp** (`P` đỏ ruby, `Q` đồng ánh kim, `R` gạch đất nung–cát mật ong), **không dùng tường xanh dương**.
- **Tín hiệu độ cứng nhìn bằng mắt (không HP ẩn):**
  - Mọi chân tầng trệt (`T` 3×3 = 8 trụ biên, `P/Q/R` 2×2 = 4 trụ) đều là **trụ granit đen dày có bệ móng, 2 đai thép và đầu cột vàng (`pw = 1.65 m`)** nhô hẳn ra trước tường kính lùi `0.26–0.30 m` (tín hiệu 4 TNT).
  - Tháp chính `T` rộng `8.4×8.4 m` với 3 trụ mỗi mặt (`khoảng cách tâm 3.375 m > 3.1 m`): **1 chồng 4 quả chỉ phá 1 trụ (`1.5 %`), bắt buộc phá 2 trụ kề nhau (`4+4 = 8 TNT`)** mới đổ.
  - Mỗi đình `P, Q, R` cần **1 chồng 4 TNT** (`3 TNT` chỉ `0.4 %`).
- **Câu thua (`ftip`):** `"Two 4-TNT stacks drop the crown; four drop each pavilion."` · `dud`: `"Stack four on two crown piers!"`
- **Khác màn kề & chống lặp bố cục:** không còn kiểu 5–6 khối đều nhau quanh sân — đây là **quần thể cao–thấp đối lập kiểu sân chầu vương miện** (1 tháp trụ 47 m + 3 đình thấp 17 m ở 3 góc chéo).

## 2. Bố cục & Bảng khối lượng / chống thắng rẻ (Mục 4.1 `cb-level-factory`)

| Toà | Toạ độ `(x, z)` | Mặt bằng / Cao vật lý (đỉnh nhìn thấy) | Khối lượng (% điểm) | Chân tầng trệt (nhìn thấy) | TNT cần | Hướng ngã | Ngã trúng ai? |
|---|---|---|---|---|---|---|---|
| `T` Imperial Crown Tower | `(-3.8, -3.8)` | `8.4×8.4 m` · `41.2 m` (`~46.8 m` vương miện) | **55.86 %** | 3×3 trụ granit đen `pw 1.65 m`, cách tâm `3.375 m`, tường lùi `0.30 m` (`hp 874`, `stiff-tip`) | **8** (`4+4` hai trụ kề) | `±z` hoặc `±x` | **Không** (`P/Q/R` nằm ngoài cả 4 hành lang trục `x,z ∈ [-8.0, +0.4]`) |
| `P` Left Ruby Pavilion | `(-12.2, +6.0)` | `6.0×6.0 m` · `17.1 m` (`~19.5 m` chóp vàng) | **14.71 %** | 2×2 trụ granit đen `pw 1.65 m`, tường lùi `0.26 m` (`hp 825`, `weak`) | **4** (`1` trụ) | chéo / trục | **Không** (cách `T` chéo `12.9 m`, hở hành lang `+1.2 m`) |
| `Q` Right Bronze Pavilion | `(+6.0, -12.2)` | `6.0×6.0 m` · `17.1 m` (`~19.5 m` chóp vàng) | **14.71 %** | 2×2 trụ granit đen `pw 1.65 m`, tường lùi `0.26 m` (`hp 825`, `weak`) | **4** (`1` trụ) | chéo / trục | **Không** (đối xứng `P` qua `x = z`) |
| `R` Front Gatehouse | `(+12.0, +4.4)` | `6.0×6.0 m` · `17.1 m` (`~19.5 m` chóp vàng) | **14.71 %** | 2×2 trụ granit đen `pw 1.65 m`, tường lùi `0.26 m` (`hp 825`, `weak`) | **4** (`1` trụ) | chéo / trục | **Không** (cách `T` `17.8 m`, hở trục `+x` `+1.0 m`, `+z` `+8.6 m`) |

- **Khoá cứng toán học chống thắng rẻ đợt 1 (`N = 26 TNT`, `1/3 = 8 TNT`):**
  - Công thức điểm (`0.6 × massFrac + 0.4 × hFrac`):
    - Hạ riêng `T` (`8 TNT`, `55.86 %` khối lượng, đỉnh đứng còn `17.1 m`): **`56.9–58.1 % << 85 %`**.
    - Hạ `T + 2` đình (`16 TNT`, còn `1` đình `17.1 m`): tối đa **`74.6 % < 85 %`** → **bắt buộc phải hạ đủ cả 4/4 toà mới thắng!**
    - Hạ 2 đình với `8 TNT` (`Yw8_PQ / Yw8_PR`): chỉ **`17.4 % << 30 %`** (hạ cả 3 đình mà chưa hạ `T` cũng chỉ **`~26.4 % < 30 %`** — khớp chuẩn `a2b2` 12–15 quả đầu của bot dưới ~30 điểm!).
- **Khung & góc nhìn 45° mở màn (dò tia ray-AABB trực tiếp trên JSON):**
  - `far = 17.66 m` (`pad.r = 19`, dư `1.34 m` an toàn).
  - Cả **3/3 trụ mặt `+z` của `T`** (`#4`, `#6`, `#9`) và đủ mặt trước của `P` (`#46, #47, #48`), `Q` (`#66, #67`), `R` (`#84, #85, #86`) **lộ trọn 100 % ngay góc mở 45°**, không nhà nào che chân nhau.

## 3. Kết cấu & chống `T > 50` (`K100-crown.js`, `L100.js`)
- Áp dụng đúng chuẩn `LEVEL-SKILL.md` §7 (14:45): toàn bộ thân trên của `T` (`6` tầng) và `P/Q/R` (`2` tầng) cùng lõi vương miện dùng **`2×2 g7uPtCore` (`hp × 8`)** như `L57`, mặt cắt đều từ chân tới đỉnh, sàn tầng trệt `mdC` nhân **`hp × 5`** → 1 quả TNT ở 1/3 trên gần như `0 %` (`Top_T = 0.9 %`, `Top_P = 0.5 %`).
- Luật đế (`base`): `T` dùng `stiff-tip` (`reach 2.6, hold 2.5, shove 6.5, shoveAll: 1, pierTnt 3.95, force: true`); `P/Q/R` dùng `weak` (`shove 5.5, shoveAll: 1, pierTnt 3.75, force: true`). `u70.bond = 1.3`, `jointK` tầng trệt `1.65`.
- Cân bot Boss (`5–9/18` với `N = 26 TNT`, lời giải `8 + 12 = 20 TNT`, dư `6` quả — chặt hơn `L94 bản 2` `10/18` vì `KT = 3.95` cao hơn `L94` `3.0`).

## 4. Lời giải (`solW`, `20/26 TNT` trong 2 đợt)
- **Đợt 1 (8 TNT):** `T:z+` trụ 0 (`#4`, 4 TNT) + trụ 1 (`#6`, 4 TNT) → hạ trọn tháp vương miện `T` (`56.9 %` web / `58.1 %` stack, `0 %` domino `P/Q/R`).
- **Đợt 2 (12 TNT):** `P:z+` trụ 1 (4 TNT) + `Q:x+` trụ 0 (4 TNT) + `R:x+` trụ 0 (4 TNT) → hạ trọn 3 đình (**`99.2 %`** web / **`99.7 %`** stack, `4/4` toà `100 %` **WIN**).

## 5. Số đo kiểm chứng web + mô phỏng chồng bom Unity (`simhost.js` + `stack-patch.js`, 2027-01-02 15:18)

| Mục | Số đo |
|---|---|
| Khối / liên kết / nhóm / trang trí | **101 khối** / **199 mối** / **4 nhóm** (`shoveAll: 1` đủ cả 4) / **954 trang trí** (`L100.json` `139.5 KB`) |
| Bán kính | `far 17.66 m` (`pad.r = 19`) |
| Đứng yên 8 s (`stand`) | **0 mối gãy (`199→199`)**, **0 khối chết**, lệch **0.0016 m**, **0.0 %** |
| Lời giải web (`solW`, `8+12`) | **`56.9 % → 99.2 % WIN`** (`4/4` toà `100 %`) |
| Lời giải chồng bom (`solStack`) | **`58.1 % → 99.7 % WIN`** (`T 100, P 100, Q 100, R 100`) |
| `L100.txt` (`solw`) | `40` dòng (`sol`+`sol~`), `dmax = 0.00008 m`, `miss = 0`, **`start == live` 100 %** |
| Thử thiếu bom (chồng bom) | `T` 1 trụ giữa/góc `4 TNT`: **`1.5 %`** · `P/Q/R` `3 TNT`: **`0.4 %`** |
| Cô lập 4 hướng `T` (`4+4`) & `P/Q/R` (`4`) | `T` 4 hướng `55.6–57.5 %` (`0 %` domino `P/R`, `Q ≤ 5–7 %` mảnh văng) · `P/Q/R` `8.6–8.8 %` (`100 %` tự đổ, `0 %` domino) |
| Lối rẻ `≤ 1/3` (`8 TNT`) | `T (4+4): 56.1–58.1 %` · `Yw8_PQ: 17.4 %` · `Yw8_PR: 17.4 %` |
| 1 TNT 1/3 trên (`T`) | `Top_T: 0.9 %` · `Top_P: 0.5 %` (`<< 30 %`) |

## 6. Ghi chú gửi trạm Unity (`cho-do/L100.json`, `L100.txt`, `L100-src/`)
- **Lời giải:** 2 đợt `8 + 12 = 20/26 TNT` (`T:z+[0,1] 4+4`, `P/Q/R 4+4+4`), tất cả `shoveAll: 1`, `g7uPtCore 2×2 hp*8` như `L57`.
- **Điều cần theo dõi trên Unity (`NHANH_BOT=1`):** (1) tỉ lệ bot Boss có vào đúng dải **`5–9/18`** không (nếu `> 9/18` quá dễ thì hạ `N 26 → 24` hoặc nâng `KT 3.95 → 4.15`; nếu `< 5/18` quá khó thì nâng `N 26 → 28` hoặc hạ `KT 3.95 → 3.60`); (2) kiểm xem khi `T` đổ theo hướng `+x` có mảnh nào chạm `R (12.0, 4.4)` không (nếu có chỉ cần dịch `R` sang `(12.4, 5.2)`).
