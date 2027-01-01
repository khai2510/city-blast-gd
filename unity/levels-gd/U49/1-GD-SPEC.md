# Màn 49 · Spiral Row · phiếu (U-236 lô L40–L49)

Chặng: **bê tông + đá** (khu 5). Bậc: **Nghỉ (R)**: màn chốt lô, sau L48 Khó (Steel Exchange). Slot: 49.
Không bài học (thẻ README), không thẻ mới, không cơ chế mới, không toà xanh, không thùng. Dùng các kiểu đã có: `weak-tip pierTnt / shove` (nhà, như L39/L46) và `stiff-tip reach / pierTnt / shove / shoveAll` (tháp, như L41/L48 B).
Dải Nghỉ (RULES §2): chơi mù thắng lần đầu **8–9/10**. Luật L3+: lời giải 10/10 thắng, TB ≥ 90 %, ≥ 7/10 thắng ngay đợt 1.

**Trạng thái (01/01 build 09:5x): vào game `L49.json` = U49s7** (chỉ đổi T `shove` 3 → 7, số Unity ở §10). L48 chưa vào game (cất nháp L48jc, chờ Lead, QUEUE U-236), nên **L49 chơi ở vị trí 48** ("Level 48" trên màn hình; bench `48:…`); hết nó là "New Levels Soon". Chờ chấm.
**Trạng thái (01/01 PREP 304):** §0 **đã chọn (a) 5 toà, `far` ≤ 17** từ 30/12 11h (QUEUE U-236: "HƯỚNG ĐÃ CHỌN 30/12 11h … L49 = (a)", Supervisor chọn mặc định sau lệnh "chạy tiếp đi" của Khai; NEEDS_REVIEW dòng 30/12 05:4x có ghi "[ĐÃ CHỌN 30/12 11h]"). Hai dòng trạng thái dưới ghi "§0 vẫn NEEDS_REVIEW" là ghi nhầm. `build.js … 49` ở PREP 304 trùng byte `/tmp/u236-49/game-49.html` (PREP 301) → số web không đổi; màu U49 trong `levels.js` đã khớp `2-ART.md` PA1. **L49 vào game sau L48 PASS** (một màn một lượt).
**Trạng thái (31/12 PREP 301):** web dựng lại (U49 không đổi): `check.js 49` exit 0, fails [], 273 / 596, drift 0.027, plan 98.3 (đợt 2), occ45 web 24/36 (như cũ); xuất thử `/tmp/u236-49/exp/L49.json` (245 KB, 26 TNT, plan 8). §0 vẫn NEEDS_REVIEW (30/12 05:4x) → chưa vào game tới khi Lead/Khai trả lời §0 và L46–L48 PASS.
**Trạng thái cũ (30/12 build 06:0x): đã dựng web** theo phương án (a) 5 toà (`levels.js` U49, `g7uPilotis P.lant`; số ở §9). §0 vẫn NEEDS_REVIEW. **Lời giải đổi 5 → 8/26**: tháp phải cặp trụ x+ 3 + 3 (§9). Chưa có `2-ART.md` (Gemini U-237 vẽ theo `u237` §3.10 PA1 và **bố cục §4 của phiếu này**), chưa xuất JSON. L43 còn NEEDS_REVIEW nên `L49.json` chỉ xuất sau L43–L48.

## 0. Thẻ README không dựng đúng được: hai chỗ lệch, cần Lead
Thẻ: "8–9 toà xoắn ốc, thấp ở ngoài, tháp 60 m ở tâm; **đẩy toà ngoài cùng là cả chuỗi chạy vào tâm**; tháp tâm ngã cuối".
1. **Một cú đẩy thì chuỗi không rẽ được.** Khối vật lý luôn thẳng trục (kq yaw chỉ dùng cho trang trí). Toà mất trụ x+ thì ngã +x, toà bị đẩy thì ngã theo hướng bị đẩy và không đổi hướng (L46 §"Vì sao không là cung tròn thật": 2 gian là đứt). Xoắn ốc phải rẽ ở mỗi góc, nên mỗi cánh cần một quả mồi riêng. Thêm nữa, camera mở màn chỉ thấy mặt x+ / z+, nên mọi chuỗi bắt đầu ở mặt nhìn thấy đều chạy về phía camera (+x hoặc +z). Một xoắn ốc chạy **vào** tâm phải có cánh chạy −x / −z, tức là mồi ở mặt khuất.
2. **8–9 toà không vừa bãi.** Mỗi góc toà phải cách tâm ≤ 17.7 m. Tháp 7 × 7 m. Khe giữa hai nhà phải 2.5–3 m (L46: khe 1–1.8 m thì nhà bị tì vỡ tại chỗ, chuỗi đứt). Nhà dài 4 m theo chiều chuỗi. Với các số này, một cánh hướng vào tháp chỉ chứa được **2 nhà** (từ mặt tháp −3.5 ra −16.5).
**Phương án dựng (mặc định, lượt PREP sau dựng web theo phương án này nếu Lead chưa trả lời):** "chong chóng xoáy": **2 cánh × 2 nhà + tháp = 5 toà**. Chiều cao tăng dần theo vòng xoáy: W1 16 → S1 22 → W2 28 → S2 36 → T 60 m. Mỗi cánh có 1 quả mồi, chuỗi chạy vào lưng tháp. Tháp cần mìn riêng, đổ chậm nên **ngã cuối**.
Phương án khác cho Lead: (b) 7 toà, thêm 2 nhà thấp 12 m ở đuôi xoắn góc sau-trái (−10, −10) và (−3, −13), mỗi nhà đứng riêng, người chơi tự đánh: đúng số toà nhưng thêm 2 việc lẻ, kém "một chuỗi". (c) Giữ 5 toà nhưng nới `far` lên 19 m (đổi luật chung, không làm khi chưa được Khai duyệt).

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| ftip (thua) | **Start from the smallest house.** (5 từ, chỉ hiện khi thua) |
| dud | "Let them knock each other!" (5 từ) |
| Cảm giác | "Bốn ngôi nhà phố leo cao dần quanh một tháp đá vôi 60 m đội chóp đèn lồng xanh ngọc. Nhà thấp nhất ở xa bên trái, nhà nào cũng cao hơn nhà trước, tất cả quay vào tháp." |
| Ấn tượng (wow) | Hai quả đặt ở hai nhà thấp nhất, hai quả kia ở chân tháp. Hai làn nhà đổ dồn vào lưng tháp từ hai phía, tháp đang nghiêng vì mất trụ thì bị đẩy thêm và đổ chéo ra quảng trường trước mặt sau cùng, đá vôi và chóp ngọc văng khắp sân |
| Lần thử đầu thất bại vì | hiếm (Nghỉ). Đánh tháp trước (toà to, rõ nhất): tháp đổ, 4 nhà còn nguyên ≈ 45–55 %, đợt 2 đánh 2 nhà đầu cánh là thắng. Đánh nhà cao W2/S2 trước: nhà đổ vào tháp nhưng không đẩy đổ được tháp, còn W1/S1 đứng thì đợt 2 dọn |
| Bom | **26 TNT** (thẻ README). Lời giải mẫu **8** ở đợt 1: W1 ×1, S1 ×1, T cặp trụ x+ 3 + 3 (web §9; bản phiếu cũ 5 với T ×3 một trụ góc: tháp không đổ) |
| Mới | không |
TNT dùng khi thắng (5 / 26 ≈ 19 %) thấp hơn dải RULES: theo luật "nhiều bom, không bớt bom" (như L46 4 / 26), ghi để Lead biết.

## 2. Kiến trúc
| Toà | Dáng | Kích thước (x × z, cao) | Kết cấu (khối) |
|---|---|---|---|
| T tháp đèn lồng | thân đá vôi sáng `#F2EDE2` gân ngang, cửa sổ băng; tầng trệt tường đá + sảnh vòm kín giữa trụ (U-211); trên đỉnh **chóp đèn lồng** xanh ngọc `#499488` (khung 4 cột + mái nhọn, decor) | 7 × 7 m, thân 51 m + chóp 9 m = **60 m** | `g7uPilotis P.band + P.pal` `hx 3.5 hz 3.5 gh 9 hs 51 gx 2 gz 2 pw 2.0` (nhịp tâm–tâm 5 m < 5.5, xem §5), `gwall { shop: ['x+', 'z+'] }`, `stiff-tip reach 1.25 pierTnt 3 shove 3 shoveAll` |
| W1 nhà phố (cánh trái, ngoài) | nhà phố đất nung `#CE7E5E`, mái bằng có lan can, tầng trệt cửa hàng vòm | 4.0 × 4.4 m, **16 m** | `g7uBrickHouse flat` `fh 4 ns 4`, `weak-tip pierTnt 1 shove 1.5` |
| W2 nhà phố (cánh trái, trong) | mật ong `#E3B463`, như W1 | 4.0 × 4.4 m, **28 m** | `fh 4.67 ns 6`, như W1 |
| S1 nhà phố (cánh sau, ngoài) | mật ong nhạt / cát `#EAD8B7` | 4.4 × 4.0 m, **22 m** | `fh 4.4 ns 5`, như W1 |
| S2 nhà phố (cánh sau, trong) | cát `#EAD8B7`, gờ đá vôi | 4.4 × 4.0 m, **36 m** | `fh 4.5 ns 8`, như W1 (nhà mảnh 4 × 36: kiểm đứng yên, §7 #1) |
Màu tường chuyển từ ấm sang sáng theo chiều cao (u237 §3.10 PA1), mắt người chơi lần theo vòng xoáy từ W1 thấp nhất. Không tên thật, không chữ, không logo, **không xanh dương đậm** (dành cho nhà xanh).
Hai màn kề: L48 hai khối tối, nặng (thép xám, bê tông) → L49 sáng, ấm, nhiều màu, kết lô tươi. L50 Boss để lô sau.
**Builder (khi dựng web):** `g7uPilotis P.band` đã đọc `P.pal` (L48 B). Chóp đèn lồng: decor `P.lant` (khung + mái nhọn trên mái; không truyền thì như cũ, L29/L41/L48 khớp byte). Nhà `g7uBrickHouse` cánh W cần mái hiên mặt **x+** (`P.awnX` đã có từ L46), cánh S dùng mặt z+ mặc định.

## 3. Phương án vẽ (Gemini, P2 — chưa làm; gợi ý gốc `u237` §3.10)
PA1 phố xoắn bậc thang + tháp đèn lồng đá vôi, chóp đồng ngọc (đề xuất) · PA2 bê tông xám đơn sắc (lưu ý: các nhà dính thành một mảng, không thấy nhà bắt đầu) · PA3 vòng toà cao bằng nhau (lưu ý: mất chiều xoáy, lặp vòng cung L46).
Mọi PA vẽ theo **5 toà ở §4**, không phải 8–9 toà như gợi ý §3.10 cũ. Bậc cao phải rõ (16 / 22 / 28 / 36 / 60). W1 thấp nhất và màu ấm nhất, lộ trọn ở góc mở. Quảng trường trước tháp (phía camera, +x +z) để trống vì đó là chỗ tháp đổ: trang trí nền ≤ 1.5 m (lát gạch, bồn hoa thấp), không cột đèn cao, không dây treo ngang.

## 4. Bố cục (toạ độ web, Unity lật z)
Camera góc mở ở web +X+Z. Tháp ở tâm. Cánh W nằm trên hàng z = 0 phía −x (trái-xa trên màn hình), chuỗi chạy +x vào mặt x− của tháp. Cánh S nằm trên cột x = 0 phía −z (phải-xa trên màn hình), chuỗi chạy +z vào mặt z− của tháp. Quảng trường +x +z (giữa tháp và camera) để trống.
| Toà | x | z | Mặt bằng (x × z) | Cao | far góc |
|---|---|---|---|---|---|
| T | 0 | 0 | 7 × 7 | 60 | 4.9 |
| W2 | −8.0 | 0 | 4.0 × 4.4 | 28 | 10.2 |
| W1 | −14.5 | 0 | 4.0 × 4.4 | 16 | 16.6 |
| S2 | 0 | −8.0 | 4.4 × 4.0 | 36 | 10.2 |
| S1 | 0 | −14.5 | 4.4 × 4.0 | 22 | 16.6 |
Khe: W1–W2 2.5 m, W2–T 2.5 m (S đối xứng). Pad (0, 0) r 19, far ≤ 17.7 (cao nhất 16.6).
- **Không đối xứng qua x = z về chiều cao** (W 16 / 28, S 22 / 36) để thành vòng xoáy, khác hai cánh đều nhau của L46.
- Che khuất ở góc 45°: tia từ trụ góc [0] mặt x+ của W1, điểm (−12.5, +2.2), đi theo (+1, +1) lên z ≥ 4.7 khi qua W2 (z ≤ 2.2) → lộ. Trụ góc mặt z+ của S1 (+2.2, −12.5) đối xứng → lộ. Trụ x+ / z+ của tháp quay ra quảng trường trống → lộ. Builder chạy `occ45.py` với toạ độ thật, ghi số; mục tiêu là cả 5 trụ của lời giải đều lộ.
- Khối lượng ước: T ≈ 50 %, W ≈ 20 %, S ≈ 30 %. Chỉ đổ tháp: điểm ≈ 0.6 × 0.5 + 0.4 × (1 − 36/60) = 46 %. Đổ hết trừ W1: ≈ 93 %, vẫn thắng.
Trang trí quanh lô (ngoài bãi, không vật lý): hàng cây thấp dọc mép, ghế đá, bồn hoa ở góc sau-trái (−10, −10) trống giữa hai cánh.

## 5. Kết cấu
- Nhà: `weak-tip pierTnt 1 shove 1.5` (như L46). 1 TNT ở trụ góc x+ [0] thì nhà ngã +x, ở trụ góc z+ thì ngã +z.
- Chuỗi **thấp → cao** (ngược L46 cao → thấp). Rủi ro chính, đo trước tiên ở web: W1 16 m ngã lên W2 28 m, chạm ở độ cao ≈ 15.8 m (khe 2.5 m), tức trên ½ thân W2. Tỉ lệ cao 1.75 (W) và 1.64 (S). Nếu W2/S2 chỉ nghiêng tựa mà không đổ, sửa theo thứ tự (không bớt bom): (a) `shove` 1.5 → 2.5 ở nhà trong; (b) hạ nhà trong (W2 28 → 24, S2 36 → 30) và nâng nhà ngoài (W1 16 → 18); (c) nhà trong `pierTnt 1` + `brittle 0` (đã có) để cú chạm làm gãy trụ chân. Vẫn đứt thì lời giải đặt thêm 1 quả ở trụ x+ / z+ của W2 / S2 (7 / 26), ghi NEEDS_REVIEW.
- Tháp: 2 × 2 trụ, `pw 2.0`, nhịp tâm–tâm 5 m (< 5.5: 1 TNT có thể gãy kèm trụ kề, chấp nhận vì lời giải đánh trụ góc). **Lời giải đánh trụ góc trước (+x +z) ×3** → tháp mất trụ góc, ngã chéo về camera ra quảng trường trống. W2 đập mặt x− (đẩy +x), S2 đập mặt z− (đẩy +z), cùng chiều với hướng ngã. Tháp không cần nhà đẩy mới đổ (nhà không đủ nặng); nhà đẩy chỉ làm đổ nhanh và gọn hơn.
- `shoveAll` vì tháp 60 m bê tông trên Unity vỡ vụn tại chỗ nếu không có (L40–L42, `m6phys S`).
- **Tháp ngã cuối**: tháp 60 m đổ hết ≈ 4–5 s, mỗi cánh 2 nhà ≈ 2–3 s. Đo ở web: thời điểm chạm đất của T sau W2/S2 ≥ 9/10 lượt (chỉ là cảm giác, không phải cổng).
- Hướng sai thường gặp: (1) đánh trụ x+ của tháp thì tháp ngã +x (phải màn hình) ra bãi trống, vẫn đổ trọn; (2) đánh mặt quay ra ngoài của W1 (z+) thì W1 ngã ra sân trống, W2 đứng, đợt 2 đánh W2.

## 6. Chuỗi wow (lời giải mẫu, 1 đợt)
Đợt 1 (sửa theo web §9): 1 TNT trụ góc x+ [0] của W1, 1 TNT trụ góc x+ của mặt z+ của S1 ([0]), 3 + 3 TNT cặp trụ x+ của T. Nổ → tháp bắt đầu nghiêng chậm sang phải ra quảng trường. W1 ngã đè W2, S1 ngã đè S2, hai nhà trong ngã vào lưng tháp đang nghiêng. Tháp đổ chéo về phía camera sau cùng, chóp ngọc văng xa nhất. ≥ 90 % ngay đợt 1 (≥ 7/10 lượt).

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy (S2 mảnh 4 × 36 m, tháp 60 m đội chóp) |
| 2 | lời giải mẫu ≥ 10 lượt P+B | 10/10 thắng, TB ≥ 90 %, ≥ 7/10 thắng ngay đợt 1; mỗi cánh 2/2 nhà đổ ở ≥ 9/10 lượt; `m6phys 49:S` tháp không SLIDE / WRONGSIDE |
| 3 | chơi mù 10 lượt 3 vai (TESTER.md 10–3–1) | Nghỉ: thắng lần đầu 8–9/10 |
| 4 | khung Plan Phone 1080×1920 | tháp 60 m + 4 nhà trong x 0.05–0.95, y 0.10–0.90 (tháp cao: kiểm mép trên; W1/S1 xa: kiểm mép trái/phải) |
| 5 | bãi / occ45 / perf | ≤ 450 khối; occ45 ghi số (5 trụ lời giải lộ) |
| 6 | phê | cả 5 toà nằm trong ≤ 6 s sau nổ |
| 7 | màn cuối build | nếu L49 là màn cuối build: hết L48 → L49, hết L49 → "More Soon" (Map khu 5 đủ 10 ô L40–L49) |
Lệch dải: sửa kết cấu (shove, cao nhà, khe) trước, không bớt bom (luật 19/12). Console 0 lỗi; ảnh `mac-shots/`, dòng `runs.csv`.

## 8. Điểm mở
- §0: đã chọn (a) 5 toà / 2 mồi (30/12 11h). Khai đổi sang (b) thì thêm 2 nhà đuôi 12 m ở §4 và cập nhật khối lượng; (c) cần Khai.
- Bot mù web hay dồn bom vào toà to nhất (tháp). Sửa câu cũ "tháp đổ trọn chỉ với 1 trụ góc" (sai so với §9): 3 quả ở **một** trụ góc thì tháp **đứng** (2–7 %); phải cặp trụ cùng mặt (x+ hoặc z+) 3 + 3. Người mù dồn 6 quả vào một trụ thì đợt 1 hỏng, đợt 2 còn 20 TNT → kiểm ở Unity xem có tìm ra cặp trụ không (ghi số lượt "dồn 1 trụ"). Đợt 2 còn 4 nhà lộ cả, nên mù 8/10 là dễ đạt. Nếu Unity mù > 9/10 (quá dễ cho slot 49) thì vẫn giữ: Nghỉ, kết lô.

## 9. Số web (build 30/12 06:0x, `check.js 49` + probe `/tmp/p49`)
- `check.js 49` exit 0, `fails []`: 273 bodies / 596 links; cao T 51 (+ chóp đèn lồng 9 m decor = 60) / W1 16 / S1 22 / W2 28 / S2 36; đứng yên 0 (drift 0.027); `far 16.9` / `farT 16.6` (padR 19). Lời giải 1 đợt **98.3 %**. occ45 web 24/36 khối bị che (chỉ ghi: trụ của nhà trong nằm sau nhà ngoài dọc cánh); đo lại ở Unity.
- Spread 20 (lời giải): TB **97.7**, min **91.6** (20/20 ≥ 85).
- Phần khối: T 50 %, W1 8, W2 14, S1 11, S2 18 (§4 ước T 50 / W 20 / S 30: khớp).
- **Lệch phiếu, đã sửa:**
  1. T ×3 (hay ×4) ở một trụ góc: tháp **đứng** (7 %). 2 × 2 trụ `stiff-tip` mất một trụ không đổ. Cặp x+ 3 + 3 → T đổ 100 % ngã **+x** (dời trọng tâm +17–19 m) ra sân trống, cặp z+ 3 + 3 → ngã +z. Cặp 2 + 2 đứng. Lời giải dùng cặp x+ (8/26 ≈ 31 %), tháp ngã sang phải màn hình, không chéo như §6.
  2. Trụ góc x+ của mặt z+ ở S1 là chỉ số **[0]** (thứ tự x giảm dần), không phải [2]: [2] chỉ 12 %.
  3. Chuỗi thấp → cao (rủi ro §5): `shove 1.5` ở W2 / S2 thì nổ đủ lời giải W2 vẫn đứng (5 %). Sửa (a) của §5: `shove 2.5` cho **W2, S2** → lời giải đổ 5/5 toà (T 100, W1 100, W2 98, S1 100, S2 100).
| Bài | Kết quả web |
|---|---|
| lời giải 1 đợt | 98.3 % (5/5 toà đổ) |
| chỉ T cặp x+ | 41.6 % (gần ước 46 % của §4) |
| T trước, đợt 2 chỉ W1 + S1 | 41.6 → 48.3 %: khi tháp đổ trước, nhà ngoài **không** đẩy đổ được nhà trong (W2 5 %, S2 2 %) |
| T trước, đợt 2 cả 4 nhà (W2/S2 2 quả, W1/S1 1 quả) | 41.6 → **98.1 %** (thắng, 14/26) |
| hai cánh trước (W1 + S1), đợt 2 T | 13.1 → 68.7 %: không có lưng tháp, W2 đứng |
| W1 mặt z+ (ra sân) | W1 đổ ra ngoài, W2 đứng, 4.7 % |
| nhà trong trước (1 hoặc 2 quả ở mỗi W2 / S2) | 1.7 / 2 %: nhà trong đứng |
| T 3 ở một trụ góc | 2 % (tháp đứng) |
- **Rủi ro cho dải Nghỉ (8–9/10 mù):** thứ tự "tháp trước" là hướng tự nhiên của người mù (§1). Đợt 2 thắng được, nhưng phải đánh cả 4 nhà (nhà trong cần ≥ 2 quả, đứng một mình với 1). Kho 26 đủ. Nếu chơi mù Unity < 8/10 thì sửa kết cấu nhà trong (núm (c) §5: `pierTnt 1` + `brittle 1`, hay `gn 2` để 1–2 quả ở trụ góc đủ lật), không bớt bom.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u49.html 49`; check/spread với `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib`; probe `/tmp/p49/probe.js <html> 49 /tmp/p49/plans*.json` (mất khi khởi động lại).
- Khi xuất JSON (sau L43–L48): Unity `m6phys 49:S` (T `shoveAll`), đứng yên S2 4 × 36 m, chuỗi hai cánh ≥ 9/10, khung Plan (tháp 60 m mép trên; W1 / S1 mép trái / phải), chơi mù 10 lượt 3 vai.

## 10. Số Unity (build 01/01 09:2x–09:5x, `L49.json` = U49s7, chơi ở vị trí 48)
- **U49 gốc (T `shove 3`) trượt cổng `m6phys`**: `48:S:T` lần 1 **WRONGSIDE** (lean10 −0.19), lần 2 tháp vỡ vụn tại chỗ (OK(stood), maxTilt 5). Vòng quay lật của T chỉ w 0.14 rad/s (shove × khối sàn / khối × cao), thua lực giữ của cặp trụ xa; L47 T (`shove 8`) và L45 G (`shove 7`) lật tốt. Sửa: **U49s7 = T `shove 7`**, không đổi gì khác (JSON chỉ khác nhóm T `shove` và trường `web`).
- Web U49s7: `check.js 49` exit 0, `fails []`, 273 / 596, drift 0.027, lời giải **97.1 % đợt 1**, far 16.9, padR 19. `build.js … 49` (mặc định) trùng byte bản `VARIANT=L49s7`.
- `m6phys 48:S:T` **OK(tipped) 3/3**: lean10 +0.18, t10 0.72–0.76, footSlideAt10 0.00 / 0.00 / 0.39, dxAll +13.7 / +12.7 / +5.9.
- Đứng yên 10 s: 596 / 596 bond. Khung góc mở (mọi khối không neo): **1080×1920 x 0.260–0.743, y 0.199–0.847**; **1320×2868 x 0.209–0.794, y 0.201–0.844** (trong 0.05–0.95 / 0.10–0.90).
- Lời giải (`play.cs 48:M`: đợt 1 đủ 8 quả của plan; đợt 2 nếu còn toà thì 1 quả ở mỗi toà): **10/10 thắng ngay đợt 1**, 99.5–99.9 %, cả 5 toà đổ.
- Bot mù `BotBench 48` 10 × 3 vai: **moi 10/10** (0 thắng đợt 1, 5–6 đợt, TB 99.9, 13 TNT), **thuong 10/10** (2 đợt, TB 99.5, 22 TNT), **gioi 10/10** (9/10 đợt 1, TB 99.6, 12 TNT). Trên dải Nghỉ 8–9/10; theo §8 vẫn giữ (Nghỉ, kết lô).
- Bẫy bằng `Game.Tap` / `Game.Place` (`u236tap.cs`, 1080×1920, Quality 2, save sạch; khối T: 2, 4 = cặp z+ web, 3, 4 = cặp x+ web):
| Bài | Kết quả Unity (3 lượt) | Web §9 |
|---|---|---|
| T ×3 một trụ góc (khối 4) | T **đứng** 3/3 (2.0 / 2.0 / 12.8 %; lần 3 nhà S2 đổ 79/80 dù không có bom, T vẫn đứng) | đứng (2 %) |
| T cặp z+ web 3 + 3 (khối 2 + 4) | T đổ 3/3, ngã **+z web** (Unity z −31 / −50 / −37 m, về phía trước-trái màn hình, ra sân trống), 58.7 / 41.9 / 41.5 %, chưa thắng ở đợt 1 | ngã +z |
| Tháp trước (T cặp x+ 3 + 3 bằng chạm), đợt 2 mỗi nhà 1 quả | **thắng 3/3**: 99.9 / 99.9 % ngay đợt 1 (tháp ngã +x, đổ kéo cả 4 nhà), lần 3 65.0 → 96.8 % ở đợt 2 | 41.6 → 98.1 % (đợt 2) |
- Lệch web: ở Unity "tháp trước" thường dọn luôn cả 4 nhà ngay đợt 1 (web chỉ 41.6 %), nên màn dễ hơn phiếu. Vẫn là màn Nghỉ, không đổi thêm.
- Ảnh `mac-shots/u236-49/`: góc mở 1320, T ×3 một trụ (đứng), cặp z+ trước / sau nổ, tháp trước trước / sau nổ.
