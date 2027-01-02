# Màn 100 · City Crown · phiếu v2 (U-301 / U-354)

Bậc: **Siêu khó, Boss (B)** · Slot: **100** (vị trí **100**, màn trùm kết bộ 100 màn) · Bài: **L6 dồn bom vào trụ granit dày (4 quả) + L2 hạ hai trụ cùng phía trên tháp trung tâm (stiff-tip)**.

**Lý do thiết kế lại từ thẻ (v2 Biến thể 1, 2027-01-02):** bản v1 bị Unity trả (`ket-qua-tong.md` 09:42: `TRƯỢT lối đợt 1 ≤ 1/3: Yauto1 2/2 90.8 %, Yw12 1/1 87.6 %, quét 88.4/3 thắng`) vì tháp giữa `T` cao 84.8 m chiếm riêng **59 %** khối lượng, ngả dài qua vòng 6 toà nhỏ và kích 3 thùng đỏ ăn gọn trên 85 % ngay đợt 1 với ≤ 12/38 TNT. Bản v2 thay bằng **Quảng trường Vương miện 5 tháp độc lập cân đều (`16.8–25.9 %` mỗi tháp)** dàn hình chong chóng rộng quanh tháp Vương miện trung tâm, loại bỏ hoàn toàn thùng đỏ nổ muộn và khóa cứng toán học chống thắng rẻ đợt 1.

## 1. Người chơi thấy gì
- **Cảm giác:** màn trùm kết bộ uy nghi — **Tháp Vương miện `T`** ở chính giữa quảng trường lát đá cẩm thạch–đồng vàng, ba tầng bậc thang (bệ đá ngà → hành lang cột vàng kính ruby → thân kính vàng) đội vương miện 12 tia nắng nạm ruby–ngọc trai và mái vòm ruby (cao nhìn thấy `~24.2 m`), bao quanh bởi **4 Tháp Hầu Cận (`A, B, C, D`)** chóp vàng đối xứng lệch trục (`16.2–17.8 m`).
- **Tín hiệu độ cứng nhìn bằng mắt (không HP ẩn):**
  - 2 tháp tiền cảnh `A` (gạch đất nung) và `B` (đá cát mật ong): **chân đá khối sáng (`stone`, `pw 1.34`, `3 TNT`)** — cùng ngôn ngữ thị giác với trụ đá 3 TNT ở L98/L99.
  - 2 tháp hậu cảnh `C` (thép ruby–kính) và `D` (đồng–đá ngà) cùng tháp trung tâm `T`: **chân granit đen dày có đai thép + đầu cột vàng (`granite`, `pw 1.56–1.60`, `4 TNT`)**, đặc biệt tháp trung tâm `T` rộng hơn và cần hạ **2 trụ granit cùng phía (`4+4 = 8 TNT`)**.
- **Câu thua (`ftip`):** `"Two granite piers drop the crown; back heralds take four."` · `dud`: `"Granite takes four; drop two crown piers!"`
- **Khác màn kề:** L99 (`The Overture` / `Confetti Row`) là khán đài ống đàn mở tiền cảnh / hai dãy phố thấp; L100 là **Tháp Vương miện trung tâm giữa chong chóng 4 tháp chóp vàng**, không dùng tường xanh dương.

## 2. Bố cục & Bảng khối lượng / chống thắng rẻ (Mục 4.1 `cb-level-factory`)

| Toà | Toạ độ `(x, z)` | Mặt bằng / Cao vật lý (đỉnh nhìn thấy) | Khối lượng (% điểm) | Chân tầng trệt (nhìn thấy) | TNT cần | Hướng ngã | Ngã trúng ai? |
|---|---|---|---|---|---|---|---|
| `T` Imperial Crown Tower | `(0.0, 0.0)` | `4.8×4.8 m` · `16.9 m` (`~24.2 m` vương miện) | **25.9 %** | 4 trụ granit đen `pw 1.60` (`concrete`, `hp 899`, `stiff-tip`) | **8** (`4+4` hai trụ cùng phía) | `±z` hoặc `±x` (trục phố) | **Không** (hở ngang `+1.15 m` tới mọi tháp ngoài) |
| `C` Back-Left Ruby Herald | `(-13.0, -5.6)` | `4.1×4.1 m` · `14.9 m` (`~17.8 m` chóp vàng) | **20.2 %** | 4 trụ granit đen `pw 1.56` (`concrete`, `hp 849`, `weak-tip`) | **4** (`1` trụ) | chéo / trục | **Không** (`dist 14.15 m`, hở chéo `+0.78 m`) |
| `D` Back-Right Bronze Herald | `(+5.6, -13.0)` | `4.1×4.1 m` · `14.9 m` (`~17.8 m` chóp vàng) | **20.2 %** | 4 trụ granit đen `pw 1.56` (`concrete`, `hp 849`, `weak-tip`) | **4** (`1` trụ) | chéo / trục | **Không** (`dist 14.15 m`, hở chéo `+0.78 m`) |
| `A` Front-Right Brick Herald | `(+13.0, +5.6)` | `4.1×4.1 m` · `13.8 m` (`~16.6 m` chóp vàng) | **16.8 %** | 4 trụ đá khối sáng `pw 1.34` (`concrete`, `hp 603`, `weak-tip`) | **3** (`1` trụ) | chéo / trục | **Không** (`dist 14.15 m`, hở chéo `+0.78 m`) |
| `B` Front-Left Sand Herald | `(-5.6, +13.0)` | `4.1×4.1 m` · `13.8 m` (`~16.6 m` chóp vàng) | **16.8 %** | 4 trụ đá khối sáng `pw 1.34` (`concrete`, `hp 603`, `weak-tip`) | **3** (`1` trụ) | chéo / trục | **Không** (`dist 14.15 m`, hở chéo `+0.78 m`) |

- **Khoá cứng toán học chống thắng rẻ đợt 1 (`N = 30 TNT`, `1/3 = 10 TNT`):**
  - Cú ngã lớn nhất: **`25.9 %`** (`<< 50 %`).
  - Tổng 4 tháp nặng nhất (`T + C + D + A`): **`83.1 % < 85.0 %`** → bắt buộc phải hạ đủ cả **5/5 tháp** mới thắng.
  - Cách rẻ nhất với **`10 TNT` (`1/3`)**: hạ `A (3) + B (3) + C (4) = 10 TNT` → tối đa lý thuyết **`53.8 %`** (`< 60 %`; đo mô phỏng chồng bom Unity **`31.2 %`**); hoặc hạ `T (8) + 2 dư` → tối đa **`25.9 %`** (đo **`24.7 %`**). Ngay cả **`12 TNT`** tối đa chỉ hạ 3 tháp (**`57.2 %`** lý thuyết, **`34.4 %`** đo).
- **Khung & góc nhìn 45° mở màn:** 5 tháp tách hoàn toàn (`u = -13.15 B, -5.23 C, 0.00 T, +5.23 A, +13.15 D`, `min Δu = 5.23 m`, **0 che khuất**), bán kính góc xa nhất `far = 17.4 m`, `farT = 16.9 m` (`pad.r = 19`).

## 3. Kết cấu & tham số (`K100-crown.js`, `L100.js`)
- Ba thành phần: `g7uPlaza100` (sân đá cẩm thạch + 4 đường sao viền vàng, `anchor`), `g7uCrown100` (`T`), `g7uHerald100` (`A, B, C, D`).
- Mọi tầng trệt có tường kính + mái hiên cửa hàng đối xứng 4 mặt (`skin: { def: "glass" }`), 3 tầng thân trên dùng khối đặc `g7uDoHead` chống sập khi bị 1 TNT đánh cao (`T ≤ 10.9 %`), đỉnh `g7uShin` trang trí vương miện / chóp vàng.
- Luật đế (`base`): `T` dùng `stiff-tip` (`reach 1.6, hold 2.5, shove 11.0, shoveAll: 1, pierTnt 4.05`); `C, D` dùng `weak-tip` (`shove 11.0, shoveAll: 1, pierTnt 3.85`); `A, B` dùng `weak-tip` (`shove 11.0, shoveAll: 1, pierTnt 2.85`). `u70.bond = 1.5`, `jointK` tầng trệt `T/C/D = 1.85`, `A/B = 1.75`.
- Cân bot Boss (`5–9/18` với `N = 30 TNT`, `quota = 12/đợt`): lời giải sạch cần **`22/30 TNT`** (`8` dư); `gioi` dồn `[4,4,4]` mỗi đợt hạ `T` (đợt 1) → `C/D/A` (đợt 2) → `B` (đợt 3, `3 TNT`), `thuong` tung `3` hay `4` nên vướng trụ granit 4 TNT ở `T/C/D`, `moi` rải đều không phá nổi trụ granit.

## 4. Lời giải (`solW`, `22/30 TNT` trong 3 đợt)
- **Đợt 1 (8 TNT):** `T:z+` trụ 0 (4 TNT) + trụ 1 (4 TNT) → hạ `T` (`20.4 %` web / `18.8 %` stack).
- **Đợt 2 (8 TNT):** `C:x+` trụ 0 (4 TNT) + `D:z+` trụ 0 (4 TNT) → hạ `C, D` (`47.3 %` web / `44.6 %` stack).
- **Đợt 3 (6 TNT):** `A:z+` trụ 1 (3 TNT) + `B:x+` trụ 1 (3 TNT) → hạ `A, B` (**`97.9 %`** web / **`95.6 %`** stack, `5/5` tháp `100 %` **WIN**).

## 5. Số đo kiểm chứng web + mô phỏng chồng bom Unity (`simhost.js` + `stack-patch.js`, 2027-01-02)

| Mục | Số đo |
|---|---|
| Khối / liên kết / nhóm / trang trí | **71 khối** / **124 mối** / **5 nhóm** (`shoveAll: 1` đủ cả 5) / **746 trang trí** (`L100.json` `104.3 KB`) |
| Bán kính | `far 17.4 m`, `farT 16.9 m` (`pad.r = 19`) |
| Đứng yên 8 s (`stand`) | **0 mối gãy**, **0 khối chết**, lệch **0.000 m**, **0 %** |
| Lời giải web (`solW`, `8+8+6`) | **`20.4 % → 47.3 % → 97.9 % WIN`** |
| Lời giải chồng bom (`solStack`) | **`18.8 % → 44.6 % → 95.6 % WIN`** (`T 100, A 100, B 100, C 100, D 100`) |
| `L100.txt` (`solw`) | `22` dòng, **`start == live` khớp 100 %** cả 3 đợt |
| Cô lập 5 tháp (10 hướng) | **`10/10` tự đổ `100 %` & `10/10` `0 %` domino** |
| Thử thiếu bom | `T` 1 trụ 4 TNT: `13.1 %` · `C/D` 3 TNT: `4.7 %` · `A/B` 2 TNT: `4.3 %` |
| Lối rẻ `Yw10` (`1/3`) & `Yw12` | `Yw10_ABC: 31.2 %` · `Yw10_TA2: 24.7 %` · `Yw12_CDA: 34.4 %` · `Yw12_TA: 30.6 %` |
| 1 TNT tầng trên (`T`, tầng 3) | `T 10.9 %`, `A 4.3 %`, `B 4.3 %`, `C 4.7 %`, `D 4.7 %` (`<< 30 %`) |

## 6. Ghi chú gửi trạm Unity (`cho-do/L100.json`, `L100.txt`, `L100-src/`)
- **Lời giải:** 3 đợt `8+8+6 = 22/30 TNT` (`T:z+ 4+4`, `C+D 4+4`, `A+B 3+3`), mọi toà `shoveAll: 1` (`shove 11.0`).
- **Điều cần theo dõi trên Unity:** (1) tỉ lệ bot Boss có rơi đúng dải **`5–9/18`** không (nếu `> 9/18` quá dễ thì nâng `A/B` từ 3 → 4 TNT hoặc hạ `N` 30 → 28; nếu `< 5/18` quá khó thì nâng `N` 30 → 32 hoặc hạ `T` `pierTnt` 4.05 → 3.85); (2) trên Unity `T` có `stiff-tip` `4+4` (2 trụ cách nhau 1.6 m): kiểm xem `3+3` chồng bom có đủ phá `T` không — kể cả nếu đủ thì `T (6) + C (4) = 46.1 % << 60 %` vẫn tuyệt đối không thắng rẻ đợt 1.
