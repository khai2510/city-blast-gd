# Màn 93 · Court of Bricks · phiếu (U-301 / U-354, thiết kế lại v2)

Bậc **Thường (N)**. Bài: đọc chân gạch/đá + chia bom quanh quảng trường. Slot 93. Kiểu nhà trong `lv/K93-court.js`: `g7uPlaza93` (quảng trường lát đá hai trục chéo dẫn mắt), `g7uCourt93` (toà đồng hồ trung tâm chân đá 4 tầng gạch + chóp đồng xanh), `g7uChamber93` (bốn toà xử án quanh sân kiểu cối xay gió: 2 chân gạch, 2 chân đá). Không cơ chế mới, không toà xanh, không thùng đỏ.
**Vị trí trong game: 93** (bậc Thường, không đổi chỗ).
Trạng thái: **v2 (Biến thể 1) — ĐẠT trên web (02/01 10:23, `check.js` 0 lỗi, 10/10 lượt cô lập 0 domino, `Yw9` chồng bom Unity `43.1–52.2 %`, `Yw10` `46.9–56.4 %`, `T` trên cao `5.5–11.9 %`, `solw.js` khớp `0.0000 m`); đã xuất JSON vào `unity/.loop/run/plan-3010/levels/cho-do/L93.json` chờ Lead đo Unity.**

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Quảng trường toà án lát đá có tháp đồng hồ gạch đỏ nổi bật ở giữa (`C`, đứng trên 4 trụ đá khối sáng dày) và bốn toà xử án đặt so le kiểu cối xay gió quanh sân: hai toà chân gạch đỏ (`D` trước-trái, `F` sau-phải) đối xứng với hai toà chân đá khối sáng (`E` trước-phải, `G` sau-trái) |
| Thử đầu tiên | Đặt 1 quả vào chân toà gạch gần nhất (`D`): chỉ nứt (`0.1 %`). Chồng 2 quả vào trụ gạch thì `D` ngã gọn; chồng 2 quả vào trụ đá (`E`/`C`) thì vẫn đứng |
| Khoảnh khắc "à" | Trụ gạch đỏ cần 2 quả, trụ đá khối sáng (cả `E`, `G` lẫn tháp đồng hồ `C`) cần 3 quả; mọi toà đều ngã vào khoảng trống mà không kéo theo toà khác, nên phải hạ đủ cả năm toà mới vượt 85 % |
| Khoảnh khắc đã mắt | Đợt 1 hạ gọn hai toà gạch chéo nhau (`D`, `F`, ~38 % khối lượng); đợt 2 hạ nốt hai toà đá (`E`, `G`) và tháp đồng hồ trung tâm `C` ngả dọc đại lộ chéo với 4 mặt đồng hồ lớn và chóp đồng xanh — sập sạch `99.7 %` |
| Vì sao có thể chưa xong | Chồng chưa đủ 3 quả vào trụ đá (`C/E/G`) hoặc bỏ sót 1 trong 5 toà (4 toà nặng nhất chỉ đạt `81.3 % < 85 %`) |
| `ftip` (thua) | **Stone piers need three bombs.** (5 từ) |
| `dud` | "Brick takes two, stone takes three!" |

## 2. Bảng khối lượng, chịu lực & tầm ngã (chuẩn `cb-level-factory` §4.1)
Bố cục **quảng trường cối xay gió (pinwheel)**: tháp đồng hồ `C` tại `(0, 0)`, bốn toà xung quanh tại `(−2.4, +13.8)`, `(+13.8, +2.4)`, `(+2.4, −13.8)`, `(−13.8, −2.4)`.
- **Chống domino tuyệt đối:** `C` (`4.7×4.7 m`, 4 trụ góc) ngả dọc 4 đường chéo `x = ±z`, cách bốn toà xung quanh ít nhất **`1.20–4.6 m`** khoảng không; bốn toà ngoài cách nhau **`19.81 m`** tâm tới tâm (`12.88 m` hở ròng) và lệch góc `10°` khỏi trục chéo `45°` nên không toà nào ngả trúng hàng xóm.
- **Khác màn kề:** L92 là hai tháp cao xẻ đôi + cánh đế phía trước; L94 là ba tháp giằng thép vàng trên đường chéo; L85 là 6 cụm nhà cao–xưởng gỗ ghép cặp lưới 3×2; L81 là 8 nhà vòng quanh sân đèn tròn.

| Toà | x, z | Mặt bằng · Cao thân (mái) | Khối lượng % điểm | Chân tầng trệt | Số TNT cần | Hướng ngã | Ngã trúng ai |
|---|---|---|---|---|---|---|---|
| C (Tháp đồng hồ) | `0, 0` | `4.7×4.7` · `18.6 m` (`23.5 m`) | **21.0 %** | Đá khối (`concrete`, `pw 1.50`, `pierTnt 2.95`, `hp 628`, `weak-tip`, `shove 4.5`, `shoveAll 1`, `jointK 2.5`) | **3** | 4 đường chéo `±x, ±z` vào đại lộ lát đá | Không trúng ai (đo cô lập: `0 %` domino) |
| D (Phòng xử trước-trái) | `−2.4, +13.8` | `4.9×4.9` · `14.4 m` (`16.5 m`) | **18.7 %** | Gạch đỏ (`bk`, `pw 1.35`, `pierTnt 2.05`, `hp 366`, `weak-tip`, `shove 3.0`, `shoveAll 1`, `jointK 1.8`) | **2** | 4 đường chéo ra bãi hoặc khoảng trống | Không trúng ai (đo cô lập cả trong & ngoài: `0 %`) |
| E (Phòng xử trước-phải) | `+13.8, +2.4` | `4.9×4.9` · `14.4 m` (`16.5 m`) | **20.8 %** | Đá khối (`concrete`, `pw 1.50`, `pierTnt 2.95`, `hp 628`, `weak-tip`, `shove 3.5`, `shoveAll 1`, `jointK 2.5`) | **3** | 4 đường chéo ra bãi hoặc khoảng trống | Không trúng ai (đo cô lập cả trong & ngoài: `0 %`) |
| F (Phòng xử sau-phải) | `+2.4, −13.8` | `4.9×4.9` · `14.4 m` (`16.5 m`) | **18.7 %** | Gạch đỏ (`bk`, `pw 1.35`, `pierTnt 2.05`, `hp 366`, `weak-tip`, `shove 3.0`, `shoveAll 1`, `jointK 1.8`) | **2** | 4 đường chéo ra bãi hoặc khoảng trống | Không trúng ai (đo cô lập cả trong & ngoài: `0 %`) |
| G (Phòng xử sau-trái) | `−13.8, −2.4` | `4.9×4.9` · `14.4 m` (`16.5 m`) | **20.8 %** | Đá khối (`concrete`, `pw 1.50`, `pierTnt 2.95`, `hp 628`, `weak-tip`, `shove 3.5`, `shoveAll 1`, `jointK 2.5`) | **3** | 4 đường chéo ra bãi hoặc khoảng trống | Không trúng ai (đo cô lập cả trong & ngoài: `0 %`) |

- **Cộng thử cách rẻ nhất với 1/3 TNT (`9` trong `28` quả):**
  - **Cú ngã lớn nhất một toà:** `C` = **`21.0 %`** (`<< 50 %`).
  - **Tổng 4 toà nặng nhất (`C + E + G + D`):** **`81.3 % < 85 %`** → **phải hạ đủ cả 5 toà mới thắng.**
  - Với `9` quả trong đợt 1: tối ưu nhất chỉ hạ trọn được **3 toà** (`D(2)+F(2)+C(3) = 7` quả, dư `2` quả không đủ gãy trụ đá `hp 628 > 492` → **`58.4 %`** trần khối lượng; hoặc `C(3)+E(3)+G(3) = 9` quả → **`62.6 %`**). Kể cả nới lên `10` quả (`> 1/3`), vẫn chỉ hạ được tối đa 4 toà (`79.2 % < 85 %`).
- Góc xa nhất mục tiêu `farT = 17.0 m` (`≤ 17.7 m`), `far = 17.3 m` (`pad.r = 19 m`).

## 3. Vật liệu và bảng màu
- Gạch đỏ ấm `#B5563C` / `#93402C` / `#C96E4B`, viền cửa vòm & gờ tầng đá ngà `#E6DCC6`, trụ đá khối tầng trệt 4 lớp mạch tối `#E6DCC6` / `#CFC2A7` / `#8E8674` phân biệt ngay ở tầng trệt với trụ gạch đỏ `#93402C`.
- Mái đồng xanh `#5E9A86` / `#47786A`, chóp cầu vàng `#E0AE46`, 4 mặt đồng hồ trắng kem `#FBF6E8` kim nâu đậm `#3C2A22`, kính tối `#3A4C56` xen kính sáng `#FFD98C`, quảng trường lát đá `#D3C7AE` kẻ rãnh `#B0A38A` kèm 4 trụ đèn thấp trang trí.
- Chịu lực: 4 trụ góc mỗi toà, `weak-tip` + `shoveAll: 1` (`C` `shove 4.5`, `E/G` `3.5`, `D/F` `3.0`), `u70.bond 1.5`, `jointK` tầng trệt (`floorMax: 0`, đá `2.5`, gạch `1.8`) chống gãy mối nối chân do sóng xung kích khi chồng 2 quả chưa đủ sát thương. Tầng trên là các khối `g7uDoHead` đặc (`C` 2 tầng thân + 2 tầng tháp đồng hồ thu gọn; 4 toà ngoài 3 tầng đặc) để 1 quả trên cao (`T`) không làm sập cả toà.
- Biên máu trụ (`perTnt` gạch `222`, đá `246`):
  - Trụ gạch (`hp 366`): `1` TNT = `222` (`−144 HP`, đứng vững); `2` TNT = `444` (`+78 HP`, gãy chắc).
  - Trụ đá (`hp 628`): `2` TNT = `492` (`−136 HP`, đứng vững); `3` TNT = `738` (`+110 HP`, gãy chắc cả Web & Unity).

## 4. Lời giải mẫu (13 trong 28 TNT, hai đợt)
1. **Đợt 1 (4 TNT):** `D:z+ [1]` ×2, `F:x+ [0]` ×2 → hạ sạch 2 toà gạch (`web 22.1 %`, ~`37.4 %` khối lượng).
2. **Đợt 2 (9 TNT):** `E:z+ [1]` ×3, `G:x+ [1]` ×3, `C:z+ [1]` ×3 → hạ sạch 2 toà đá và tháp đồng hồ trung tâm (**5/5 toà đổ, web `99.7 %` WIN**).

## 5. Số đo (web + chồng bom `stack-patch.js`, v2 biến thể 1 — 02/01 10:23)
| Khối | Mối nối | TNT | Đứng yên 8 s | Lời giải 2 đợt (`solw`) | `oneWave` (7 TNT) | `Yw9` chồng bom (`9/28`) | `Yw10` chồng bom (`10/28`) | Cô lập 5 toà (10 hướng) | `T` 1 quả 1/3 trên |
|---|---|---|---|---|---|---|---|---|---|
| **72** | **125** | **28** | **0 gãy, 0 chết, trôi 0.001 m, 0 %** | **22.1 → 99.7 % WIN** (`4+9 = 13` TNT; `start == live`) | **43.2 %** | **43.1–52.2 %** (tối đa 3/5 toà đổ) | **46.9–56.4 %** (tối đa 4/5 toà đổ) | **10/10: `0 %` domino** | **C 11.9 %, D 5.5 %, E 5.5 %** |

- `check.js`: **0 fails** (`far 17.3 m`, `farT 17.0 m`, `padR 19 m`).
- `export-levels.js`: `72 bodies, 125 bonds, 5 base groups (C 6 decks, D/E/F/G 5 decks nhờ shoveAll:1), 1146 decor pieces`, JSON `126 KB` tại `unity/.loop/run/plan-3010/levels/cho-do/L93.json` kèm kế hoạch đợt `L93.txt` (`solw.js` khớp `0.0000 m`) và mã nguồn đầy đủ tại `cho-do/L93-src/`.

## 6. Tự phá (v2, có `stack-patch.js` mô phỏng chồng bom Unity)
- `1` TNT trụ gạch `D`: `0.1 %` (`D: 0 %`). `2` TNT chồng trụ đá `E`/`C`: `E` trụ đứng (`5.5 %`), `C` trụ đứng (`14.5 %`).
- `Yw9` (`9/28` TNT = 1/3 kho): `D(2)+F(2)+C(3)+E(2) = 52.2 %`, `C(3)+E(3)+G(3) = 45.5 %` (`D:0 %, F:0 %`), `D(2)+F(2)+E(3)+G(2) = 43.1 %`.
- `Yw10` (`10/28` TNT > 1/3 kho): `D(2)+F(2)+C(3)+E(3) = 56.4 %` (`G: 0 %`), `D(2)+F(2)+E(3)+G(3) = 46.9 %` (`C: 0 %`).
- Cô lập cả 5 toà (cả hướng ra ngoài lẫn hướng vào trong): **10/10 lượt `0 %` domino** sang mọi toà còn lại.
- `1` TNT tầng trên cùng (`m6phys T` proxy): `C = 11.9 %`, `D = 5.5 %`, `E = 5.5 %` (`<< 30 %`).

## 7. Rủi ro khi sang Unity (cần xác nhận qua `cho-do/L93.json`)
- Xác nhận trên Unity: `Yw9` (`9/28` TNT) đạt `0/3` thắng (`< 70 %`), `sol` `4+9` thắng `3/3` nhanh + `5/5` thật, `m6phys S` đạt `OK(tipped)` nhờ `shoveAll: 1` (`C` `shove 4.5`, `E/G` `3.5`, `D/F` `3.0`).
- Xác nhận 2 quả chồng trên trụ đá `C/E/G` (`hp 628`, `jointK 2.5`) không làm sập toà trên Unity (kể cả nếu có 1 toà sập sớm thì 4/5 toà vẫn `≤ 81.3 % < 85 %`).
- Xác nhận bot mù `noise 1` (6 × 3) đạt dải Thường (`≥ 12/18`): `13/28` TNT dư tới `15` quả, hai loại chân gạch (2) / đá (3) trực quan giống `L81`/`L85`.

## 8. Gợi ý art
1. Gạch đỏ ấm, viền đá ngà ở mọi cửa vòm và gờ tầng; 4 mặt đồng hồ trắng to trên tháp trung tâm `C`, đọc rõ từ xa.
2. Trụ đá tầng trệt (`C`, `E`, `G`) sáng màu, to và có 4 lớp mạch tối khác hẳn trụ gạch đỏ (`D`, `F`) để người chơi đọc ngay số bom cần đặt.
3. Mái đồng xanh và chóp cầu vàng đồng bộ cả 5 toà trên nền quảng trường lát đá hai trục chéo sáng sạch.

## 9. Lịch sử đo Unity
- **v1 (`d598780b`, build 02/01 04:5x, ĐÃ GỠ):** một toà án + tháp 62 m chiếm ~79 % điểm cùng 4 toà góc nhỏ (~5 % mỗi toà). Trượt đợt 1: `Yw9` (4 toà góc + 5 quả vào `C`, `9/28`) **WIN 99.6 %** (`C` 144/145).
- **v2 (Biến thể 1, 02/01 10:23, Gemini U-354):** thiết kế lại toàn bộ từ thẻ theo chuẩn `cb-level-factory` (5 toà cân đều `18.7–21.0 %` trên quảng trường cối xay gió chống domino, 4 toà nặng nhất `81.3 % < 85 %`, 2 gạch `pierTnt 2.05` + 3 đá `pierTnt 2.95` + `jointK` + `shoveAll: 1`, `28` TNT). Đã xuất vào `unity/.loop/run/plan-3010/levels/cho-do/L93.json` & `L93.txt` chờ Lead đo Unity (`do-unity/ket-qua-tong.md`).
