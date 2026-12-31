# Màn 47 · Crown Tower · phiếu (U-236 lô L40–L49)

Chặng: **bê tông + kính** (khu 5). Bậc: **Thường (N)** — sau L46 Nghỉ (Night Market), trước L48 Khó (Steel Exchange). Slot: 47.
Bài học (thẻ README): **L2 quét** — tháp nặng ngã đè cả dãy. Catalog U-99: **#11 đỉnh nặng lệch** (khối đỉnh đua hẫng về một phía kéo tháp ngã về phía đó).
Không thẻ mới, không cơ chế mới, không toà xanh (L45 vừa dùng), không thùng đỏ. Chỉ `stiff-tip reach / pierTnt / shove`, `weak-tip`, `P.xch` (vương miện đua, L27) đã có. Tầng trệt tháp **có tường** (U-211: đá + sảnh kính giữa các trụ, trụ vẫn đọc rõ là trụ).
Dải Thường (RULES §2): chơi mù thắng lần đầu **8/10** (D ≈ 20: màn ngay trước Khó L48 ở đỉnh dải Thường). Luật L3+: lời giải 10/10 thắng, TB ≥ 90 %.

**Khác L27 Crown Exchange** (cùng #11; L27 ở khu 3, cách 20 màn — vẫn phải khác rõ để không thấy lặp):
| | L27 | L47 |
|---|---|---|
| Đích đổ | **một** sảnh kính thấp 12 m sát chân tháp (khe 2.5 m), vương miện đua ngay trên sảnh | **ba** nhà trưng bày 25 / 22 / 18 m, đứng **cách tháp 11 m**, xếp **chéo** (mỗi nhà lệch 2.5 m về +z) thấp dần theo hướng đổ |
| Cảm giác đổ | gập ngắn, đập dọc một mái | **quét dài**: thân tháp đè D1, trượt tiếp lên D2, vương miện rời ra lăn tới D3 |
| Tháp | 9 × 10 m, `gx 2 gz 3` (trụ x+ cách 3.3 m, một trụ khuất sau sảnh) | **mảnh hơn 7 × 9 m**, `gx 2 gz 2` (4 trụ, nhịp z 9 m ≥ 5): cả hai trụ x+ lộ ở góc mở (không gì đứng trước mặt x+ trong 11 m) |
| Màu | xám-xanh bê tông, vương miện xám | thân **ngà trắng**, vương miện **đồng-nâu sẫm viền vàng** (u237 §3.8 PA1) |

**Trạng thái (01/01 build 03:1x): slot 47 = L47p — KHÔNG nhà xanh (Lead 01/01 02:5x: "nếu lần này vẫn trượt: bỏ nhà xanh ở L47 … để nhà xanh cho L48").** L47k sau PREP 307 trên Unity (Game.Tap thật, q0, 1080×1920): lưới chạm mặt x+ 24/24 điểm vào trụ thật, cách hộp ≤ 0.23 m (lỗi khe đã hết), nhưng trường vẫn bị trúng: lời giải bench 3/3 OOPS (trường 61–86 %), góc + giữa ×3 (kiểu thuong-1 của FAIL 0232) OOPS 13.9 %, z− (phía trường) 3 + 3 OOPS → 5 OOPS / 13 > ngưỡng Lead 1/6. **L47p = U47 gốc (không trường, pad U47) + sửa tháp PREP 307 (2 × 3 trụ `gz 3`, `reach 2.1`, kính chỉ mặt x+) + `shove 8 shoveAll`**; 26 TNT, pierTnt 3, bậc Thường, lời giải như cũ. Web `check.js 47` exit 0, 165 / 356, drift 0.019, plan 96, occ45 6/6. Unity: đứng yên 356/356; khung 1080×1920 x 0.252–0.700 y 0.207–0.873, 1320×2868 x 0.197–0.744 y 0.206–0.873; lời giải 9/9 WIN TB 98.8 (đợt 1); chạm thật: góc 3 + 3 WIN, góc + giữa ×3 WIN 99.2, moi-1 cũ WIN 96.1, 2 + 2 góc T đứng 0 %, giữa ×3 đứng 1.4 %, z− 3 + 3 LOSE 70.9 (T đổ −z, dãy D nguyên), 1 quả/trụ 0 %; mù bên dựng 3/3 (moi đợt 2, thuong/gioi đợt 1), dư 16–20 TNT. Báo cáo `reports/build-20270101-u236-L47p.md`, ảnh `mac-shots/u236-47p/`.

**Trạng thái cũ (01/01 PREP 307): sửa sau FAIL `test-20270101-0232` (build `0a2b1668`, mù 0/3, 3 OOPS).** Lỗi gốc (2/3): mặt x+ tầng trệt T là MỘT ô kính liền phủ khe rỗng 5.0 m giữa hai trụ x+ (z ±3.5, pw 2); chạm thật trên kính gần z 0 gắn TNT vào nửa vách của trụ gần nhất nhưng cách hộp trụ 2.1 m → ×3 ở đó chỉ 780 × (1 − 2.1/5.51)^1.1 = 459 < hp 640: mất 1 trụ, không thành cặp, T sụp tại chỗ đè trường. Lỗi phụ (1/3): góc q3 mặt z+ (phía trường) cũng là kính shop giống mặt x+ → nhầm là "dưới hộp nặng". **Sửa bằng kết cấu, giữ 26 TNT, pierTnt 3:** T đứng trên **2 × 3 trụ** (`gz 3` như X của L27: thêm trụ giữa mỗi mặt x ở z 0, khe 1.5 m) → mọi chạm trên kính x+ cách hộp trụ ≤ 0.75 m (×3: 780 × 0.851 = 664 ≥ 640); `reach 1.5 → 2.1` (gap nay 3.5 m: 2.1 × 3.5 = 7.35 ≥ 7.0, hai góc x+ vẫn thành cặp); **kính shop chỉ ở mặt x+** (mặt z+ thành tường bê tông trơn: mặt nặng là mặt kính duy nhất). Lời giải: hai góc x+ (`[0]` z+, `[2]` z−; `[1]` là trụ giữa). Giữ số build 01/01: `shove 8 + shoveAll`, trường z 16, pad `(−0.5, 2) r 22`. Web (`/tmp/u236-47m/game-47m.html`): `check.js 47` exit 0, fails [], 202 / 417, drift 0.019, plan 92.7 (đợt 1), far 22.3 / farT 17.5 (r 22), occ45 web 6/6 / unity-old 6/6; spread 20 TB 90.9 min 85.5 (20/20 ≥ 85). Bài thêm (tất định): góc z+ + giữa 3 + 3 = 87.7 % thắng, góc z− + giữa 3 + 3 = 88.4 % thắng, giữa ×3 = T đứng 1.4 %, 1 quả mỗi trụ x+ = 0 %, 2 + 2 hai góc = 0 %, z+ 3 + 3 = **OOPS** (trường 94 %), x− 3 + 3 = 4.2 % không OOPS. Xuất thử `/tmp/u236-47m/exp/L47.json` (196 KB). Kế hoạch kiểm Unity: `notes-claude.md` PREP 307.

**Trạng thái cũ (01/01 PREP 303): slot 47 = L47k — thêm nhà xanh "the school"** (`keep6` x −12 z 11, 3 tầng, `cx 3 cz 2`, trong bãi trống phía z+ của T; `keepMax 0.05`; pad `(−0.5, 1.5) r 20`) theo Lead 31/12 22:4x "ít nhất một trong L46–L48 có nhà xanh" (L46 Nghỉ, L48 Khó #06 đều không có; dòng "không toà xanh (L45 vừa dùng)" ở trên đã cũ: L45 cuối cùng không có nhà xanh). Mẫu như L26: bẫy (a) mặt z+ đổi từ thua sát thành **OOPS**; lời giải, dãy D, 26 TNT không đổi. Web: `check.js 47` exit 0, 188 / 381, drift 0.012, plan 96.1, far 19.2 / farT 17.5, occ45 web 3/4 (T:2 = trụ x− z+ khuất sau trường: mặt sai) / unity-old 4/4; spread 20 TB 92.2 min 85.4, 20/20 thắng, 0 lần chạm trường; z+ 3 + 3 = OOPS 68.5 % (trường 78 %); x− 3 + 3 = 69.8 % không OOPS. Xuất thử `/tmp/u236-47k/exp/L47.json` (185 KB, keepName "the school"). Lùi về bản không nhà xanh: `VARIANT=L47n` (byte trùng bản PREP 301). Kế hoạch kiểm Unity: `notes-claude.md` PREP 303.
**Trạng thái cũ (31/12 PREP 301):** web dựng lại từ `levels.js` U47 (không đổi từ PREP 222): `check.js 47` exit 0, fails [], 151 / 320, đứng yên drift 0.012, plan 98.4 (đợt 1), occ45 4/4; xuất thử `/tmp/u236-47/exp/L47.json` (156 KB, 26 TNT, N, ftip "Blast under the heavy top.", 767 mảnh decor, plan 10 TNT = 6 trụ x+ + 4 dọn D3). Chưa vào `Resources/Levels/`: chờ L46 PASS (slot theo thứ tự). Kế hoạch kiểm Unity: `unity/.loop/notes-claude.md` PREP 301.
**Trạng thái cũ (30/12 PREP 221): chỉ phiếu.** Chưa `2-ART.md` (Gemini U-237, gợi ý `reports/u237-20261229-L40-49-arch-ref.md` §3.8 PA1), chưa dựng web, chưa JSON, chưa Unity. L43 còn NEEDS_REVIEW (chờ Lead), L44–L46 chưa JSON: slot đi theo thứ tự, `L47.json` chỉ xuất sau L43–L46.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| ftip (thua) | **Blast under the heavy top.** (5 từ, chỉ hiện khi thua — không nói trước) |
| dud | "Not yet. Watch the heavy top!" (6 từ; không trùng câu L27; sửa BUILD 30/12 05:0x, bản cũ 7 từ) |
| Cảm giác | "Tháp ngà mảnh 64 m đội một hộp đồng nâu chìa hẳn ra một bên như đang nghiêng người. Phía bên đó, ba nhà trưng bày đá cát đứng chéo nhau, thấp dần ra xa." |
| Ấn tượng (wow) | 2 trụ phía hộp đồng gãy → tháp ngả nhanh (hộp đồng kéo), thân tháp đè sập D1, trượt tiếp nghiền D2; hộp đồng **rời khỏi thân**, lăn/đập qua D3 ở cuối dãy — một đường quét chéo dài trên màn hình |
| Lần thử đầu thất bại vì | (a) đánh mặt **z+** (mặt to nhất quay về camera, trống trước mặt) → tháp ngã ra bãi trống, ba nhà còn nguyên ≈ 84 % (thua sát), phải tốn 2 + 2 + 2 cho từng nhà; (b) đánh mặt **x−** (phía nhẹ, phải xoay) → tháp nghiêng rồi bị hộp đồng ghì lại, đứng chênh vênh 40–60 %; (c) rải bom vào ba nhà sáng màu gần camera trước → nhà sập, tháp đứng ≈ 40 % |
| Bom | **26 TNT** (thẻ README). Lời giải mẫu **6** (3 + 3 ở hai trụ x+), + 2 dọn D3 nếu vương miện chỉ sượt |
| Mới | không |

TNT dùng khi thắng (6–8 / 26 ≈ 25–30 %) thấp hơn dải RULES 70–80 %: theo luật Khai 18/12 "nhiều bom" + "khó bằng kết cấu, không bớt bom" (như L45 10 / 30); ghi để Lead biết, không bớt bom.

## 2. Kiến trúc
| Toà | Dáng | Kích thước | Kết cấu (khối) |
|---|---|---|---|
| T tháp vương miện | thân bê tông ngà gân ngang mảnh, cửa sổ băng; tầng trệt tường đá + sảnh kính giữa 4 trụ; trên đỉnh **hộp quan sát đồng-nâu đua hẫng 4.5 m về +x**, có công-xon xiên đỡ (U-209: đọc "đầu tháp nặng một bên", không phải nắp úp) | 7 (x) × 9 (z) m, thân 54 m + hộp 10 m = **64 m** | `g7uPilotis P.xch` `hx 3.5 hz 4.5 gh 9 hs 54 ns 6 gx 2 gz 2 pw 2.0 ov 4.5 ch 10 brk 3`, `gwall { shop: ['x+', 'z+'] }`, `stiff-tip reach 1.25 pierTnt 3 shove 3` (L27: `reach 1.25 shove 3 pierTnt 2`; khu 5 trụ chắc hơn) |
| D1 nhà trưng bày lớn | khối đá cát mái phẳng, ô kính đứng cao, mái đua mỏng | 4 (x) × 5 (z) m, **25 m** | `g7uBrickHouse flat brittle` `fh 5 ns 5`, `weak-tip pierTnt 2` — vai: **đích quét đầu** (tháp chạm trước nhất) |
| D2 nhà trưng bày vừa | như D1 | 4 × 5 m, **22 m** | `fh 5.5 ns 4`, như D1 — vai: đích quét giữa |
| D3 nhà trưng bày nhỏ | như D1, mái hiên tầng trệt | 4 × 5 m, **18 m** | `fh 4.5 ns 4`, như D1 — vai: **đích của vương miện** (mép dải đổ): sượt thì 2 TNT dọn |
Không tên thật, không chữ, không logo. Màu (`P.pal`, chỉ trang trí, chờ `2-ART.md`): thân ngà `#EAE6DE`, hộp đồng-nâu `#5C4638` viền vàng `#D4A34A`, kính quan sát `#2C4759`, nhà trưng bày đá cát `#D7C8B2`. **Không xanh dương đậm** trên T/D (dành cho nhà xanh).
**Builder (khi dựng web):** `xchCrown` đang lấy màu cứng `K27` (không đọc `P.pal`) → cần cho vương miện đọc `P.pal` (chỉ trang trí, không truyền thì giữ `K27`: `L27.json` khớp byte). Hướng đua chỉ +x (đủ cho L47, không cần xoay).

## 3. Phương án vẽ (Gemini, P2)
Gợi ý gốc u237 §3.8: **PA1** tháp ngà + hộp quan sát đồng-nâu đua hẫng + cụm nhà trưng bày đá cát chéo (đề xuất). Gemini vẽ thêm 2 PA để chấm (ví dụ: PA2 khách sạn tháp có bể bơi treo đua một phía; PA3 toà báo chí đỉnh đua hai bậc) — **mọi PA giữ hình khối §2** (chỉ đổi vỏ / màu).
Mọi PA phải đọc được ở 393 px, **ở góc mở**: (1) phần đua **lệch rõ về +x** (bóng dưới phần đua đậm, công-xon xiên thấy được); (2) **2 trụ x+** của T đọc rõ là trụ (đá tầng trệt lùi vào giữa trụ); (3) ba nhà D thấp hẳn, **xếp chéo, thấp dần** ra xa tháp, rõ là "dãy để đè". Mặt x− / z− của T không cần chi tiết riêng.

## 4. Bố cục (toạ độ web, Unity lật z)
Trục đổ đúng **+x** (phía hộp đồng). Dãy D nằm trọn trong **dải đổ +x** của T (z −7.5 … 1.5), mỗi nhà lệch +2.5 m về z (chéo về phía camera) và thấp dần.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T | −10.0 | −3.0 | 7 × 9 (x −13.5 … −6.5, z −7.5 … 1.5); hộp đỉnh tới x −2 | 64 |
| D1 | 6.5 | −5.0 | 4 × 5 (x 4.5 … 8.5, z −7.5 … −2.5) | 25 |
| D2 | 12.5 | −2.5 | 4 × 5 (x 10.5 … 14.5, z −5 … 0) | 22 |
| D3 | 18.0 | −0.5 | 4 × 5 (x 16 … 20, z −3 … 2) | 18 |
Pad (3.0, −3.0) r 19. Góc xa: T (−13.5, −7.5) 17.1 m; D3 (20, 2) 17.7 (= trần 17.7, sát: nếu `far` > 17.7 thì thu khe D–D 2 → 1.5 m trước, không đổi chiều cao).
- **Khe T–D1 11 m** (không 2.5 m như L27): để không gì đứng trước mặt x+ ở góc mở (xem dưới) và để cú quét dài. Tháp 64 m ngã +x: D1 25 m ở 11–15 m (chạm ở góc ≈ 66°), D2 22 m ở 17–21 m, D3 18 m ở 22.5–26.5 m — cả ba dưới thân tháp (thân dài 54 m), vương miện rơi ở cuối dải.
- **D3 lệch mép dải** (z −3 … 2, dải tới 1.5): 90 % mặt bằng trong dải → thân/vương miện **thường** đè D3; khi chỉ sượt thì cần 2 TNT dọn (thua sát nếu quên, §4b ước).
- **Che ở góc mở +X+Z (45°):** tia từ trụ x+ z− (−6.5, −7.5) theo z = x − 1 ra khỏi dải ở x 2.5 (z 1.5); D1 bắt đầu ở x 4.5 với z ≤ −2.5 < 3.5 → không che ✓. Tia trụ x+ z+ (−6.5, 1.5) theo z = x + 8 → luôn trên mọi D ✓. Trụ z+ x− (−13.5, 1.5): tia z = x + 15, không có gì ✓. Hai trụ x− (−13.5, *) khuất sau thân T (bình thường, mặt x− là phía nhẹ, cần xoay).
- Mặt z+ của T nhìn ra bãi trống (z 1.5 … 16): ngã +z không chạm gì → bẫy (a) "thua sát" đúng ý.
Khối lượng ước (chưa đo): T ≈ 60 %, D1 ≈ 15 %, D2 ≈ 13 %, D3 ≈ 12 %. T + D1 + D2 đổ, D3 đứng: ≈ 0.6 × 0.88 + 0.4 × (1 − 18 / 64) ≈ 82 % → thua sát, phải dọn D3. T ngã +z (ba D đứng): ≈ 0.6 + 0.4 × (1 − 25 / 64) ≈ 84 % → thua sát. Chỉ ba D: ≈ 40 %.

## 5. Cần kiểm tra (web trước, Unity sau)
1. **Đứng yên 10 s:** 0 bond vỡ — vương miện đua 4.5 m trên tháp mảnh 7 m **không tự kéo đổ** (rủi ro chính: trọng tâm hộp đỉnh ở x ≈ −7.75, còn trong đế x ≥ −13.5 … −6.5 ✓, nhưng tháp mảnh hơn L27). Lệch: `ov 4.5 → 4.0`, không đổi khe.
2. **Cặp đúng:** 3 + 3 TNT ở T:x+ [0] + [1] → T ngã +x, D1 ≥ 90 %, D2 ≥ 80 %, D3 bị chạm (vương miện hoặc thân). Đợt 1 ≥ 85 % ở phần lớn lượt; nếu D3 sót thì 2 TNT đợt 2 → ≥ 90 %.
3. **Mặt z+ (bẫy a):** 3 + 3 ở T:z+ [0] + [1] → T ngã ra bãi (hoặc xoắn về +x vì vương miện): ghi %; mục tiêu **thua sát 75–85 %**, không ≥ 85 % ở đợt 1. Nếu xoắn về +x và thắng luôn: dời dãy D `z −1` (xa hướng xoắn) rồi đo lại.
4. **Mặt x− (bẫy b):** 3 + 3 ở T:x− → T không đổ hẳn về −x ≥ 4/5 lượt (đứng / ngả ngược), như L27 bài 3.
5. **1 quả / trụ** (rải 4): `pierTnt 3` → không trụ nào gãy, T đứng.
6. **Quét đủ dài:** T ngã +x phải **chạm D3** ở ≥ 7/10 lượt (đây là "quét 3 toà" của thẻ). Không đạt: khe D–D 2 → 1.5 m (kéo dãy về gần tháp), hoặc D3 `z −0.5 → −1` (vào sâu dải). Không tăng `shove` trước (L27/L37: shove lớn làm tháp văng xa, mảnh rơi ngoài pad).
7. **Vương miện rời:** khối `g7uXcCrown` tách khỏi thân khi chạm đất ở phần lớn lượt (bond vỡ) — chỉ là hình, không chặn nếu không tách.
8. `occ45` (web + trực giao, D 60/90/130): 2 trụ x+ và 2 trụ z+ của T lộ. Ghi `u42.legs ['T']`, `wrong ['T']`, `occInfo` (hai trụ x− khuất sau thân T).
9. Spread 20 lượt lời giải (đợt 1 + dọn): TB ≥ 90, min ≥ 85. `check.js 47` exit 0.
10. `m6gate`: T có tường tầng trệt, toà chính ≥ 60 m, ≤ 450 khối (T ≈ 120–150, mỗi D ≈ 30–45). `m6phys 47:S` OK(tipped) 6/6 (khung U-236 L40/L41: `gh 9` + trụ `pw 2.0`; nếu T chỉ ngồi xuống không lật: `shove 3 → 5` + `shoveAll`).

## 6. Chuỗi wow (lời giải mẫu)
Đợt 1: 3 TNT chồng ở trụ x+ gần camera, 3 ở trụ x+ còn lại → hai trụ gãy, hộp đồng kéo tháp ngả nhanh về phía dãy, thân tháp đè D1 rồi trượt nghiền D2; hộp đồng văng khỏi đỉnh, lăn/đập qua D3 cuối dãy. (Nếu D3 còn: đợt 2 thêm 2 TNT ở chân D3.) Phố còn lại một vệt đổ chéo dài.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 10 s | 0 bond gãy (vương miện lệch không tự kéo đổ) |
| 2 | lời giải mẫu 10 lượt P+B | 10/10 thắng, TB ≥ 90 % |
| 3 | mặt z+ (5 lượt) / mặt x− (5 lượt) | z+: 75–85 %, không thắng đợt 1 ≥ 4/5; x−: T không đổ hẳn ≥ 4/5 |
| 4 | quét: T chạm D3 | ≥ 7/10 lượt cặp đúng |
| 5 | chơi mù 10 lượt 3 vai (TESTER.md 10–3–1) | Thường: thắng lần đầu ≈ 8/10; thua là thua sát (bãi trống / quên D3) |
| 6 | khung Plan Phone 1080×1920 | T 64 m + hộp đồng + D1–D3 trọn trong x 0.05–0.95, y 0.10–0.90 (dãy dài theo x: rủi ro chạm mép x; tràn thì thu khe D–D trước, không hạ tháp) |
| 7 | `m6gate` / perf | exit 0; ≤ 450 khối; `m6phys 47:S` OK(tipped) 6/6 |
Lệch dải: dễ quá (mù 10/10, đánh z+ vẫn thắng) → dời dãy D `z −1` hoặc `pierTnt 3 → 4` (cặp = 8), **không bớt bom**; khó quá (mù ≤ 6/10) → khe T–D1 11 → 9 m nếu vẫn không che trụ x+ (đo `occ45`), hoặc D3 vào sâu dải. Console 0 lỗi; ảnh `mac-shots/`, dòng `runs.csv`.

## 8. Số web (PREP 222, `26314193`)
- Dựng: toạ độ phiếu dời (−3, +3) để đích nằm trong vòng 17.7 m quanh gốc (T ở (−13, 0); D1 (3.5, −2), D2 (9.3, 0.5), D3 (14.8, 2.5)); T `pal` ngà + hộp đồng + gờ vàng (`crownL`), D sa thạch. 151 bodies / 320 bonds; share T 76 / D1 9 / D2 8 / D3 7 %. `far` 18.0 / `farT` 17.5.
- §5.1 đứng yên: 0 vỡ, drift 0.012 ✓. §5.5 1 quả/trụ (4): 0 %, T đứng ✓. §5.8 occ45 web 4/4, unity-old 4/4 ✓.
- §5.2 cặp đúng (đợt 1, tất định): 88.5 % thắng; T 100 / D1 90 / D2 75 / D3 65 % đổ ✓.
- §5.6 quét chạm D3 (spread 20 đợt 1, D3 đổ ≥ 9 %): 16/20 ✓ (4 lượt D3 sót 0–3 % → đợt 2 dọn).
- §5.9 spread 20: đợt 1 TB 90.6 min 81.4 (16/20 ≥ 85); đợt 1 + dọn D3 TB 93.5 min 85.9 (20/20 ≥ 85) ✓. `check.js 47` exit 0, fails [] (warn info: mặt lesson T không có tường — tường tầng trệt ở x+/z+ là shop, info).
- §5.3 mặt z+: 69.8 % (T đổ ra bãi, D 0 %) — thua, nhưng **dưới dải 75–85 %** (thua xa hơn phiếu muốn); thêm dọn D3 → 73.4 %. Chấp nhận cho Thường: còn 20 TNT để phá D bằng tay.
- §5.4 mặt x−: **T đổ hẳn về −x** (lệch tâm −31 m), 69.8 % thua — **lệch phiếu** (phiếu muốn vương miện ghì lại như L27 bài 3). Bẫy vẫn thua; không sửa ở web (đổi shove/ov sẽ đụng §5.2). Đo lại trên Unity (PhysX); nếu cần ghì: thử `ov 4.5 → 5.0` trước.
