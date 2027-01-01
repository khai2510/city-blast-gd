# Màn 48 · Steel Exchange · phiếu (U-236 lô L40–L49)

Chặng: **bê tông + thép** (khu 5). Bậc: **Khó (H)**. Đứng sau L47 Thường (Crown Tower, L2 quét) và trước L49 Nghỉ (Spiral Row). Slot: 48.
Bài học (thẻ README): **L6 dồn bom**. Hai cụm tách rời, mỗi cụm có một chỗ cứng riêng phải dồn bom vào; người chơi phải **chia kho bom cho cả hai**, bỏ một cụm thì không qua 85 %.
Catalog U-99: **#10 khung giằng thép** (tháp A) + **#01 trụ dày dồn bom** (toà B, cả trụ bê tông của A) + **#06 hai cụm, chia quỹ bom**.
Không thẻ mới, không cơ chế mới: A dùng `g7uBraced` của L38 (vật lý thuần, không base rule); B dùng `g7uPilotis` + `stiff-tip reach / pierTnt / shove / shoveAll` như L45. Không thùng đỏ. **Bản vào game = L48k (PREP 309/310, §10): thêm một bệnh viện xanh an toàn ở góc sau**, mọi thứ khác giữ nguyên; bản không nhà xanh còn là `VARIANT=L48n`. Tầng trệt B có tường (`gwall`, U-211); A giữ sảnh kính lùi sau khung thép + trụ như L38 (không lưới cột trần).
Dải Khó (RULES §2): chơi mù thắng lần đầu **30–50 %**. Luật L3+: lời giải 10/10 thắng, TB ≥ 90 %.

Khác L38 (cùng bài L6 và #10 + #01, cách 10 màn): L38 là **một** tháp, một trụ, các toà thấp chỉ là chỗ để đè. L48 có **hai tháp cao ngang nhau**, hai kiểu chỗ cứng khác hẳn (một trụ bê tông đơn độc của A; **cặp** trụ dày kề nhau của B), và hai hướng ngã khác nhau. Khác L45 (cũng đế 3 × 2 trụ): L45 là cặp kề + nhà xanh (lái tránh), L48 không có nhà xanh; cái khó là trụ dày hơn (`pierTnt 4`, cặp = 8 quả) và phải giữ bom cho tháp kia.

**Trạng thái (31/12 PREP 301):** web dựng lại (U48 không đổi): `check.js 48` exit 0, fails [], 80 / 158, drift 0.013, plan 100 (đợt 1), occ45 web 7/7 + unity-old 6/7 (A:2 sau B, như cũ); xuất thử `/tmp/u236-48/exp/L48.json` (97 KB, 32 TNT, plan 12). Chưa vào game: sau L46, L47 PASS.
**Trạng thái cũ (30/12 PREP 224): đã dựng web** (`levels.js` U48, `g7uBraced` đọc `P.pal` + `P.chev`; số ở §9). Chưa `2-ART.md` (Gemini U-237, gợi ý `reports/u237-20261229-L40-49-arch-ref.md` §3.9 PA1), chưa JSON, chưa Unity. L43 còn NEEDS_REVIEW (chờ Lead), L44–L47 chưa JSON: slot đi theo thứ tự, `L48.json` chỉ xuất sau L43–L47.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| ftip (thua) | **Save TNT for both towers.** (5 từ, chỉ hiện khi thua, không nói trước) |
| dud | **Not yet. Pile them up!** (5 từ) |
| Cảm giác | "Hai toà cao đứng hai bên một quảng trường: bên phải là tháp kính khói giằng thép chữ K lộ ngoài, đứng trên khung thép và một trụ bê tông to; bên trái là toà giao dịch bê tông cát, hàng trụ bản to ôm vòm tầng trệt." |
| Ấn tượng (wow) | Hai tháp ngã cùng lúc, mỗi tháp một phía. Ở góc mở 45°: A ngả sang phải màn hình (+x), B ngả sang trái (+z), như chữ V mở ra giữa quảng trường |
| Lần thử đầu thất bại vì | (a) đánh vào khung thép A: thép chỉ kêu keng, cần ≥ 14 quả một đợt (`ftnt 14`), đốt kho; (b) rải 1–2 quả mỗi trụ B: `pierTnt 4`, trụ chỉ sứt; (c) hai trụ B không kề nhau (hai góc z+): trụ gãy lẻ, B đứng (`reach 1.1`); (d) dồn hết vào một tháp: tháp kia đứng cao nên điểm chỉ ≈ 30–33 % (xem §4c) |
| Bom | **32 TNT**. Lời giải mẫu 12 trong một đợt: **4** (một chồng, U-203) ở trụ bê tông A:x+ + **4 + 4** ở cặp trụ kề B:z+ [giữa] + [x+]. Cho phép tách 2 đợt (A rồi B) |
| Mới | không |

## 2. Kiến trúc
| Toà | Dáng | Kích thước | Kết cấu (khối) |
|---|---|---|---|
| A tháp giằng thép | tháp văn phòng kính khói, **giằng chữ K / chevron** thép lộ ngoài trên mặt x− / z+ / z− (khác giằng X của L38), dầm nhấn vàng ở gờ sàn; mặt x+ lam bê tông dọc (mặt "mềm"); tầng trệt 8 m: khung thép cả mặt x−, **một trụ bê tông to** giữa mặt x+, sảnh kính tối lùi vào giữa | 10 × 10 m, **62 m** | `g7uBraced` (L38) `hx 5 hz 5 gh 8 hs 62 ns 8 pw 2.6 ptnt 4 ftnt 14` + `P.pal` (decor, mới) + `P.chev` (giằng chữ K thay X, decor, mới); vật lý y hệt L38: thép một khối `ftnt 14`, trụ `ptnt 4`, sàn chuyển hp ×4, lõi 2 × 2 mỗi đoạn |
| B toà giao dịch bê tông | khối bê tông cát dày, cửa băng hẹp; tầng trệt 10 m: **6 trụ bản to** (hai hàng × 3) ốp đá gồ ghề, **vòm** khoét sâu giữa các trụ (tường cửa hàng lùi vào), mái phẳng có gờ đậm | 15 (x) × 9 (z) m, **58 m** | `g7uPilotis P.band` + `P.pal` (decor, như L41) `gx 3 gz 2` (`boxSt`: tâm trụ cách (15 − 2.6) / 2 = **6.2 m** theo x, 6.4 m theo z; mặt trụ cách mặt trụ 3.6 m > tầm một chồng ×4 trên bê tông ≈ 1.8 × 1.6 = 2.9 m, nên một chồng không gãy trụ kề. Bề rộng 12 m cho nhịp 4.7 m: loại), `gh 10`, **`pw 2.6`** (trụ dày, nhìn là biết "cần dồn"), `gwall { shop: ['z+', 'x+'] }`, `ns 6`, `stiff-tip reach 1.1 pierTnt 4`, Unity `shove 7 + shoveAll` (như L45) |
Không tên thật, không chữ, không logo. Màu (`P.pal`, chỉ trang trí, chờ `2-ART.md`; gợi ý u237 §3.9): A thép gunmetal `#475569`, kính khói `#324A5C`, dầm vàng `#E2A832`; B bê tông cát `#D8C9B0`, trụ `#9E8F7A`. Hai cụm phải khác hẳn nhau về màu và dáng (thép tối, mảnh, kính bóng ↔ bê tông sáng, khối, trụ thô) để nhìn là biết "hai bài toán".
Thép A phải khác L38 (xanh thép `#5E6B7D`, giằng X, kính xanh đậm): L48 tối hơn, giằng chữ K, có vàng.

## 3. Phương án vẽ (Gemini, P2)
Gợi ý gốc u237 §3.9: **PA1** quảng trường song cực, tháp thép chevron ↔ khối bê tông trụ dày (đề xuất); PA2 hai tháp thép giống nhau (mất phân biệt #10 / #01, lẫn L10/L20/L30 — loại); PA3 nhà kho thép thấp + tháp bê tông cao (mất thế hai tháp ngã ngược — loại).
Mọi PA phải đọc được ở 393 px, **ở góc mở**: (1) trụ bê tông A ở giữa mặt x+ đọc rõ là **một khối to, đơn độc**, khung thép thấy ở góc z+ x− là **thép** (tối, đinh tán, giằng); (2) **ba trụ z+ của B** và **hai trụ x+ của B** đọc rõ thành hàng, vòm/tường cửa hàng lùi vào giữa trụ, trụ dày hơn hẳn trụ L45 (2.0 m); (3) quảng trường lát giữa hai cụm trống, không đồ vật che chân.
Ghi phối hợp: key vật liệu thép riêng (`Fx` keng + tia lửa khi TNT nổ trên thép, U-99 #10), bê tông B vỡ thành khối lớn. Chỉ trang trí, không đổi khối vật lý.

## 4. Bố cục (toạ độ web, Unity lật z)
Góc mở web +X+Z: hướng **phải màn hình** = (+x, −z), **trái màn hình** = (−x, +z). A nằm phía phải và ngã +x; B nằm phía trái và ngã +z. Hai dải đổ không giao nhau, không toà nào nằm trong dải của toà kia.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| A | 4.0 | −10.0 | 10 × 10 (x −1 … 9, z −15 … −5) | 62 |
| B | −8.5 | 1.0 | 15 × 9 (x −16 … −1, z −3.5 … 5.5) | 58 |
Pad (0, 0) r 19. Góc xa: A (9, −15) 17.5 m; B (−16, 5.5) 16.9 m (≤ 17.7). Tâm trụ B: x −14.7 / −8.5 / −2.3; hàng z+ ở z 4.2, hàng z− ở z −2.2.
- **Dải đổ +x của A** (đúng, cách duy nhất A ngã: trụ ở x+, thép ở x−): z −15 … −5 → trống. B (z ≥ −3.5) ngoài dải 1.5 m.
- **Dải đổ +z của B** (đúng): x −16 … −1, z > 5.5 → trống; A nằm phía −z của B (z ≤ −5), không ở trong dải. **Dải +x của B** (cặp mặt x+ [z−] + [z+], cũng đúng, khó đặt hơn vì [z−] gần A): z −3.5 … 5.5 → qua quảng trường về phía Pad, A (z ≤ −5) ngoài 1.5 m. Hai mặt đúng của B đều cho trọn điểm B; mặt z− / x− khuất (không cần xoay).
- Khe A–B: 1.5 m theo z (B z ≥ −3.5, A z ≤ −5); theo x hai toà chạm mép x = −1 nhưng lệch z, đứng chéo nhau qua quảng trường. **Không toà nào ngã được sang cụm kia** (A chỉ ngã ±x trong dải z −15 … −5; B ngã +z / +x ra xa A). Đây là #06: một cú không hạ được cả hai. Cần đo: mảnh văng của B ngã +x có chạm chân A không (nếu chạm và làm A đổ → bỏ bài #06 → dời B `z +1`).
- **Che ở góc mở +X+Z (pitch 0.36):** tia từ trụ A:x+ (7.7, −10) đi theo z = x − 17.7 về +x: trống ✓. Tia từ trụ B:z+ [x+] (−2.3, 4.2) và [giữa] (−8.5, 4.2) đi về +x+z: trống (A ở z ≤ −5) ✓. Trụ B:z+ [x−] (−14.7, 4.2): trống. Trụ B:x+ [z−] (−2.3, −2.2): tia z = x + 0.1 về +x, A ở z ≤ −5 → không chạm ✓. Khung thép A (x −1 … 0, z −15 … −5): thấy đầu khung ở góc z+ x− qua quảng trường; B ở x ≤ −1, z ≥ −3.5 nằm **sau** tia (tia z = x − 4.5 từ đầu khung (−0.5, −5)) (tia đi về +x+z) ✓.
- Khung Plan (Phone 1080 × 1920): hai tháp 62 + 58 m đứng hai bên, cần đo trên Unity (`U-89`). Nếu tràn y: hạ B `hs 58 → 55` trước, không dời toà ra xa hơn.

## 4c. Khối lượng và điểm (ước, chưa đo)
Lõi hai tháp cùng `g7uPtCore`: A ≈ 10 × 10 × 54 = 5400 m³, B ≈ 15 × 9 × 48 = 6480 m³ (+ tầng trệt) → **A ≈ 45 %, B ≈ 55 %** (đúng ghi chú u237: mỗi cụm 45–55 %).
Điểm = 0.6 khối lượng + 0.4 (1 − cao còn đứng / cao toà cao nhất):
- Chỉ A đổ, B đứng: 0.6 × 0.45 + 0.4 × (1 − 58 / 62) ≈ **30 %**. Chỉ B đổ, A đứng: 0.6 × 0.55 + 0.4 × 0 ≈ **33 %**.
- Cả hai đổ: ≥ 95 %.
**Rủi ro dải Khó (ghi sẵn):** thua vì bỏ một cụm là thua xa (≈ 30 %), không phải thua sát. Thẻ README muốn đúng vậy ("bỏ một cụm thì không đủ 85 %"), nhưng RULES §2 Khó muốn "không thua < 50 % ở vai thường". Kho 32 rộng so với lời giải 12: vai thường hiếm khi hết bom; thua < 50 % chỉ xảy ra khi đốt ≥ 21 quả vào chỗ sai (thép A, rải lẻ B). Nếu chơi mù cho nhiều thua < 50 %: **không** thêm toà thấp để "đỡ điểm" (lệch thẻ), mà hạ `ftnt 14 → 11` (thép bớt hút bom) hoặc ghi NEEDS_REVIEW cho Lead.

## 5. Cần kiểm tra (web trước, Unity sau)
1. **Đứng yên 10 s:** 0 bond vỡ (A như L38: khung thép + 1 trụ, sàn chuyển ×4; B 6 trụ `pw 2.6`, `gh 10`).
2. **A trụ:** 3 TNT chồng ở A:x+ → A đứng (0 %); **4** → A ngã +x (A ≥ 95 % khối A). Số L38 web: ×3 = 0, ×4 = 72.1 (T + H); Unity L38 v3: ×4 gãy.
3. **A thép:** 8 / 11 / 14 TNT ở khung x− (một đợt) → ghi %. **Lưu ý Unity L38 v3:** chồng 8 / 11 / 14 trên thép vẫn đẩy T ngã +x (lực chồng, không phải thép gãy) → ở L48 đường thép không sai hướng (A chỉ ngã +x) nhưng tốn bom gấp 2–3 lần trụ: đây là "đốt kho", đúng ý #06. Ghi số Unity.
4. **B cặp đúng:** 4 + 4 ở B:z+ [giữa] + [x+] → B ngã +z, **A 0 %**. Cặp z+ [x−] + [giữa] cũng đúng. Cặp x+ [z−] + [z+] → B ngã +x, A 0 % (mảnh không làm A đổ).
5. **B thiếu bom:** 3 + 3 ở cặp đúng → B đứng (`pierTnt 4`); 4 + 0 / 1 quả × 6 trụ → B đứng, < 10 %.
6. **B không kề:** 4 + 4 ở z+ [x−] + z+ [x+] (cách 12.4 m), hoặc z+ [x−] + x+ [z−] → B **đứng**, < 10 %. Không đạt (B vẫn đổ): `reach 1.1 → 1.0`.
7. **Lời giải 1 đợt 12 quả:** ≥ 95 %. **2 đợt** (A 4, rồi B 4 + 4): đợt 1 ≈ 30 %, đợt 2 ≥ 95 %. Spread 20 lượt TB ≥ 90, min ≥ 85.
8. **Chia kho:** đốt 14 ở thép A (A đổ hoặc đứng tuỳ Unity) + rải 6 lẻ ở B + lời giải B 8 = 28 / 32 → vẫn thắng (đường "vụng nhưng sửa kịp"); đốt 14 thép + 14 rải B → còn 4: B đứng → thua ≈ 30 % (đường "không chia bom").
9. `occ45` (web + trực giao, D 60/90/130): A:x+ trụ, B:z+ [giữa] / [x+], B:x+ [z+] lộ 100 %. Ghi `u42.legs ['A', 'B']`, `occInfo`.
10. `m6gate`: B có tường tầng trệt; A sảnh kính lùi (như L38 đã qua); toà chính ≥ 60 m (A 62); ≤ 450 khối. `m6phys 48:S` OK(tipped) 6/6 cho B (`shove 7 + shoveAll`, nhịp x 6.2 m, trụ dày hơn L45 → đo vòng quay `w ≥ 0.26`).

## 6. Chuỗi wow (lời giải mẫu)
Đợt 1: một chồng 4 TNT ở trụ bê tông to của tháp thép, 4 + 4 ở hai trụ kề mặt trước toà bê tông → BLAST: trụ A gãy, tháp thép treo một nhịp trên khung thép rồi ngả sang phải; cùng lúc hai trụ bản to của B vỡ, toà bê tông gập về phía trước sang trái. Hai tháp mở ra hai phía, quảng trường giữa trống trơn.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 10 s | 0 bond gãy |
| 2 | lời giải mẫu 10 lượt (1 đợt, 12 quả) | 10/10 thắng, TB ≥ 90 % |
| 3 | trụ A ×3 / B 3 + 3 (5 lượt mỗi bài) | tháp đứng (không đủ) |
| 4 | B cặp không kề / 1 quả mỗi trụ | B đứng, không thắng đợt 1 |
| 5 | chơi mù 10 lượt 3 vai (TESTER.md 10–3–1) | Khó: thắng lần đầu 3–5/10; ghi bao nhiêu lượt thua do bỏ một cụm (≈ 30 %) và bao nhiêu thua vì đốt thép |
| 6 | khung Plan Phone 1080×1920 | A 62 m + B 58 m trọn trong x 0.05–0.95, y 0.10–0.90 |
| 7 | `m6gate` / perf | exit 0; ≤ 450 khối; `m6phys 48:S` OK(tipped) 6/6 |
Lệch dải: dễ quá (mù ≥ 6/10) → `pierTnt 4 → 5` ở B **và** `pw 2.6 → 3.0` (dày hơn thấy được, không HP ẩn), hoặc `ptnt 4 → 5` + `pw 3.0` ở A; **không bớt bom**. Khó quá (mù ≤ 2/10, toàn thua ≈ 30 %) → `ftnt 14 → 11` hoặc NEEDS_REVIEW (§4c). Console 0 lỗi; ảnh `mac-shots/`, dòng `runs.csv`.

## 8. Builder cần (khi dựng web)
- `g7uBraced`: đọc `P.pal` (màu, mặc định `K38` giữ byte L38) và `P.chev` (giằng chữ K: hai thanh từ hai góc dưới gặp nhau ở giữa cạnh trên, thay cặp X; decor). Không đổi khối vật lý; L38.json không xuất lại.
- `g7uPilotis P.band + P.pal`: đã có (L41). Vòm tầng trệt B: dùng `gwall` sẵn có; vòm thật là việc skin của Gemini (decor).
- `levels.js` U48: `base: { A: 'none', B: { preset: 'stiff-tip', reach: 1.1, shove: 7, shoveAll: 1, pierTnt: 4 }, '*': … }`, `charges { tnt: 32 }`, `sol` = A:x+ ×4 + B:z+ [x+] ×4 + B:z+ [giữa] ×4.

## 9. Số web (PREP 224, `check.js 48` + probe `/tmp/p48`)
- `check.js 48` exit 0, `fails []`: 80 bodies / 158 links; cao A 62 / B 58; đứng yên 0 (drift 0.013); lời giải 1 đợt **100 %**; `far 18.5` / `farT 17.5` (padR 19); occ45 web 7/7 (dấu Unity cũ 6/7: A:2 sau B, chỉ ghi). `wrong` không đo được (tầng trệt mở, chỉ ghi).
- Spread 20 (lời giải): TB **99.0**, min **89.1**.
- Phần khối: A 45 %, B 55 % (đúng §4c).
| Bài §5 | Kết quả web |
|---|---|
| 2. A trụ ×3 / ×4 | 0 % (đứng) / A đổ 100 %, ngã **+x** (dời trọng tâm +17.9 m), B 0 % → 29.4 % |
| 3. A thép 8 / 11 / 14 | 0 / 0 / A đổ 96 % nhưng ngã **−x** (−22.6 m, ra sau trái, không chạm B) → 27.9 %. Lệch phiếu "A chỉ ngã +x" giống L38 web (thép 11 → −x); đo lại trên Unity (L38 Unity: chồng trên thép đẩy +x) |
| 4. B cặp z+ [giữa]+[x+] / [x−]+[giữa] / x+ cặp | B đổ 100 % (+z 21.8 / +z 20.7 / +x 19.9), A 0 % → 32.7 / 32.9 / 33.2 % |
| 5. B 3+3 / 4 + 0 / 1 quả × 6 trụ | 0 / 1.4 / 0 % — B đứng |
| 6. B không kề z+ [x−]+[x+] / z+ [x−]+x+ [z−] | 2.8 / 2.8 % — B đứng (`reach 1.1` đủ) |
| 7. 2 đợt (A 4, rồi B 8) | 29.4 → **100 %** |
- Mảnh B (cặp x+) không làm A đổ ✓ (#06 giữ). Bỏ một cụm ≈ 29–33 % (thua xa) đúng §4c: chờ chơi mù Unity để chốt dải Khó.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u48.html 48`; check/spread với `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib`; probe `/tmp/p48/probe.js <html> 48 /tmp/p48/plans.json` (mất khi khởi động lại).

## 10. L48k: nhà xanh ở L48 (PREP 309/310, theo Lead 01/01 03:43 "nhà xanh thử ở L48 chỉ khi đứng ngoài tầm văng, không thì bỏ")
- `levels.js`: `U48k` = U48 + `keeps [keep6 hospital x 16 z 14, 3 tầng, cx 3 cz 2]` (6 × 3.4 m, cao 10.1 m), `keepMax 0.05` (như L47k), `pad (3, 3) r 22`; `module.exports[48] = U48k`. Cùng 32 TNT, cùng hai toà, cùng lời giải. Bản cũ: `VARIANT=L48n`.
- Chỗ đặt: góc trống giữa hai hướng ngã đúng (A ngã +x, B ngã +z). Đây là **nhà xanh an toàn**, không phải bẫy: không bài nào đã thử đè lên nó.
- Web (`/tmp/u236-48k2/`, `check.js 48` exit 0, `fails []`): 112 bodies / 211 links, đứng yên drift 0.013, lời giải 1 đợt **100 %**, far 21.3 (padR 22), occ45 web 6/7 (B:41 = trụ x+ z− của B, khuất sau bệnh viện ở dấu camera web; không thuộc lời giải; dấu Unity 6/7 như U48: A:2 sau B, bệnh viện không che gì). Xuất thử `/tmp/u236-48k2/exp/L48.json` (119 KB, keep 31 khối).
- Probe 14 bài (`/tmp/p48k/probe48k.js`, `probe48k2.js`), **keep 0 % ở cả 14**:

| Bài | % | Mảnh toà ngã (x, z) |
|---|---|---|
| lời giải (A x+ 4, B z+ [2] 4 + [1] 4) | 100 | A x −4.7..86.6, z −13.7..−3.3; B x −24.7..−2.3, z −2.2..74.6 |
| B z+ [0]+[1] | 32.9 | B x ≤ 13.9, z −2.2..51.4 (gần nhất: mép x 13 của bệnh viện, nhưng z lệch) |
| B x+ cặp / góc z+ [2] + x+ [1] | 32.7 | B x ≤ 38.7, z ≤ 4.2 |
| B z− / x− cặp, A thép ×14 | 28–33 | phía −z / −x, xa bệnh viện |
| B x+ [0] + z+ [2], z+ [2] ×6, x+ [1] ×8, 3+3+3 | 0–1.4 | B đứng |

- Khoảng trống lời giải → bệnh viện (x 13..19, z 12.3..15.7): **≥ 15 m** cả hai toà. Rủi ro Unity: L47k cho thấy mảnh vỡ Unity có thể văng ngược xa hơn web → lượt build phải đo chạm bệnh viện; chạm ≥ 1/10 lượt lời giải hoặc bài đúng của tester → lùi `L48n` (bỏ nhà xanh, theo Lead), KHÔNG dời toà, KHÔNG bớt bom.

## 11. Unity (build 01/01 04:57–05:3x, `reports/build-20270101-u236-L48n.md`)
- **L48k trượt:** bệnh viện mở ở phía TRƯỚC (đáy màn, viewport y 0.19–0.29), không phải góc sau. Lời giải 10/10 + chạm 5/5 WIN, 0 OOPS (1 lượt hỏng 1/31 khối). Nhưng B x+ cặp (mặt đúng thứ hai, §4) **OOPS 2/8**, A thép ×14 **OOPS 4/9**; `Sim.keepHitLog`: mảnh lõi `g7uPtCore` 9.8–10.5 t (A 19–27 m/s, B 8.6 m/s). Web không thấy vì mảnh web không văng xa vậy.
- **L48n vào game** (`module.exports[48] = U48`; JSON trùng byte bản PREP 301): 80 / 158, 32 TNT, Khó, keep 0.
  Đứng yên 158/158. Khung 1080×1920 x 0.231–0.773 y 0.238–0.861; 1320×2868 x 0.172–0.834 y 0.238–0.861.
  Lời giải 10/10 WIN đợt 1 TB 98.1. Bẫy: B z+ hai góc không kề 3/3 LOSE ~30 % (B đứng); A ×3 3/3 LOSE ~33 % (A đứng); B x+ cặp 3/3 WIN; A thép ×14 2 WIN / 1 LOSE 81 %.
  `m6phys 48:S` A và B OK(tipped); `48:T` lowKeep 100. Mù bên dựng 3/3 (moi đợt 3, thuong đợt 2, gioi đợt 1).
- Rủi ro: có thể dễ so với dải Khó; tester 10 lượt > 5/10 → làm khó bằng kết cấu B (`pierTnt`, `reach`), không bớt bom.

## 12. L48h: khó hơn bằng kết cấu (PREP 313, sau FAIL `test-20270101-0530`: L48n mù 6/6 WIN, Khó cần 3–5/10)
- Lý do L48n dễ trên Unity (`Sim.Blast` U-203: chồng N quả = sát thương × N, bán kính × N^0.34, TNT cách mặt 0.18 m): trụ `T` TNT có hp = per × (T − 0.4); một chồng N sát mặt gây ~0.97 N per. L48n T 4: ×4 gãy; ×3 còn 20 % hp và cú xô ×3 (lực × 2.54 lên trụ 114 t) làm nốt (tester: A sập 2/2 với ×3); ×5 ở sảnh kính tối (decor của sàn chuyển, cách trụ ~2 m) gây ~94 % hp trụ → A sập dù không quả nào trên trụ (`moi-2`).
- **L48h** (`levels.js` `U48h`, `module.exports[48] = U48h`): cùng 32 TNT, cùng hai toà / vị trí / hướng ngã.
  - A: trụ bê tông `pw 2.6 → 3.2` (to hơn thấy rõ, +51 % khối → cú xô mỗi quả yếu đi), `ptnt 4 → 5.8` (hp 1330 = 5.4 per): ×6 gãy kể cả cách mặt 0.6 m (đặt trên đầu / chân trụ), ×5 còn ~10 %, ×4 hay ×5 ở sảnh còn ≥ 30 %.
  - B: 6 trụ `pw 2.6 → 3.0`, `pierTnt 4 → 5.8` (hp 1330, ×6 mỗi trụ, vẫn hai trụ kề), `shove 7 → 9` (web: trụ to giữ nửa sau của B, B riêng 27.6 %, lời giải 88.4; xô 9 → 33.0 / 99.5).
  - Thép `ftnt 14`, sàn chuyển, chữ, khung: không đổi. Lời giải `A:x+ ×6 + B:z+ [2] ×6 + [1] ×6` = **18 / 32** (tester gợi ý 16–18).
- Biến thể (`VARIANT=`): `L48h5` = B `pierTnt 4.8` (×5 mỗi trụ, lời giải 16/32) nếu Unity mù < 3/10; `L48h28` = B `pw 2.8`, xô 7 (web lời giải 100, B riêng 33.0) nếu `m6phys 48:S:B` SLIDE / WRONGSIDE với xô 9; `L48n` = bản cũ.
- Web (`/tmp/u236-48h/`, `check.js 48` exit 0, `fails []`): 80 / 158, đứng yên drift 0.011, lời giải **99.5 %**, far 18.5 / padR 19, occ45 web 7/7. Spread 20: TB 99.5 min 99.5.

| Bài (web, quả rời) | % | |
|---|---|---|
| lời giải 18 | 99.5 | cả hai đổ |
| A ×6 / ×5 / ×4 | 28.5 / 0 / 0 | A cần cả chồng 6 |
| B 6+6 / 5+5 / 4+4 (z+ [2]+[1]) | 33.0 / 0 / 0 | |
| B x+ cặp 6+6 | 34.1 | mặt đúng thứ hai, A không bị chạm |
| B không kề 6+6, 1 quả × 6 trụ, 3 × 4 trụ | 3.5 / 0 / 1.8 | B đứng |
| L48n cũ 4+4+4 (gioi thắng đợt 1) | 0 | |
| A ×3 + B 4+4 (gioi-2 thắng đợt 1) | 0 | |
| A thép ×14 | 26.0 | A ngã −x (web), như L48n |

- Xuất thử: `/tmp/u236-48h/exp-48h/L48.json` (97 KB; trụ hp 1330, B xô 9), `exp-48h5/`, `exp-48h28/`.

## 13. Unity L48h → L48h2 (build 01/01 06:13–06:4x, `reports/build-20270101-u236-L48h2.md`)
- **L48h:** đúng các bài của `test-20270101-0530` giờ giữ (A `(735,480)` ×3/×4/×5 đứng 8/8, ×6 sập; thép + lõi ×12 A đứng 2/2; gioi-1 / gioi-2 0 %). Nhưng **BotBench mù 11/12**: gioi ×13 vào khung thép (`ftnt 14`) → A đổ −x đè B (89–91 % một đợt); hư hại giữ qua các đợt nên chồng 2–3 quả mỗi đợt vẫn gãy trụ; lời giải chỉ 18/32.
- **L48h2 (vào game, `module.exports[48] = U48h2`):** A đứng trên **trụ đôi** to (`pz 1.9`, `pw 3.2`, `ptnt 5.8`, cách nhau 0.6 m) + khung thép **`ftnt 30`** (không chồng nào cắt được). Lời giải bench A 6+6 + B 6+6 = **24/32**. Web: check exit 0, 81 / 160, drift 0.004, plan 99.5, occ45 web 8/8.
- Unity: đứng yên 160/160; khung 1080×1920 x 0.231–0.773 y 0.238–0.861, 1320×2868 x 0.172–0.834; `m6phys 48:S:A / B` OK(tipped); m6gate 0; gate0 ĐẠT. Lời giải 3/3 WIN 100.
- **Bot mù 8/12** (moi 3/4, thuong 4/4, gioi 1/4 thua sát 79–82 %). Đã thử `pz 3.4` 10/12 và một trụ + `ftnt 30` 11/12. Vẫn trên dải Khó 3–5/10.
- Trên Unity A đổ khi mất **một** trụ của cặp (×6 một trụ, 4/4) → nhu cầu thật 6 + 12 = 18. Kết cấu không đủ để kéo về 3–5/10 khi hư hại cộng dồn qua 12 đợt; cần Lead chọn một luật (giới hạn đợt cho màn Khó / hồi máu giữa đợt như web v10) hoặc chấp nhận L48 nhẹ hơn dải. Theo Lead 01/01 06:0x ("tối đa 2 lần sửa, vẫn lệch thì ghi số và sang L49"): ghi số, sang L49.

## 14. L48j: mối nối chân A (PREP 315, Lead 01/01 07:0x "lượt sửa cuối", sau FAIL `test-20270101-0640`)
- **Lỗi gốc (từ JSON `830153b5` + `Sim.Push`):** lực đẩy của nổ chồng = `tntImp × StackI(n) × f × diện tích mặt`; trụ A to (mặt 3.2 × 7 m ≈ 22 m²) nhận lực gấp ~3 trụ cũ, mà mối nối chân A yếu nhất toà: đế–trụ `m 5.3e6`, trụ–sàn `m 1.06e7`, sàn–lõi `m 2.56e7`, trong khi thép–sàn `m 1.26e8`. ×3 giữ, ×4 đứt (biên ~1.3 lần) → A đổ khi trụ còn sống (`bondBreaks1s moment 3`).
- **Sửa (chỉ dữ liệu, không C#):** nút mới `jointK` trong `levelgen/build.js` (nhân `t / s / m` của mối nối TRONG một toà, tầng ≤ `floorMax`, bỏ qua khối có key trong `skip`). L48j: A tầng 0 trừ khung thép ×8 → đúng 8 mối nối (đế–trụ ×2, trụ–sàn ×2, sàn–lõi ×4), JSON khác `830153b5` chỉ ở 8 mối nối đó. Khung thép KHÔNG nhân: đó là bản lề để A lật khi hai trụ chết. 32 TNT, lời giải 24/32 giữ nguyên.
- **Kính B (ý 2 của Lead):** kính là decor bám trụ (chạm kính = chạm trụ, theo `groundWall`); khe 3.0 m nên mọi điểm trên kính cách CẢ HAI trụ kề ≤ 1.5 m, ×3 (bán kính 5.5 m) luôn trúng cả hai (~550–700 / 1330 mỗi trụ; trụ kẹp giữa hai ô ~1100–1400 ≈ một chồng ×6). Không vị trí kính nào tách được (lùi vào, gắn sàn, gắn đế đều cùng điểm nổ hoặc để kính đứng trơ khi B đổ). Nhân mối nối B thì B không đổ: web lời giải B ×8 = 34.3 %, B ×3 = 82.2 %, chỉ đế–trụ B ×8 = 82.2 % (luật tip của B cần mối nối trụ xa nhả ra). → B giữ như L48h2. Việc cần Lead: chấp nhận "9 TNT rải 3 ô kính B = hai trụ kề chết" là hợp lệ (gần bằng 12 của lời giải), hoặc một thay đổi C# (ngoài vùng PREP).
- **Web:** `check.js 48` exit 0, 81 / 160, drift 0.004, plan 99.5, far 18.5 / padR 19. Biến thể: `L48jc` (cả thân A trừ thép ×8) 99.2, `L48j4` 99.2, `L48j16` 98.3; `L48jb` / `L48jb83` / `L48jbf` (có B) 34.3 / 82.2 / 82.2 — bỏ.
- Xuất thử: `/tmp/u236-48j/exp-L48j/L48.json` (= slot 48), `exp-L48jc/`, `exp-L48j4/`, `exp-L48j16/`.

## 15. Unity L48j → L48jc (build 01/01 08:5x–09:2x): A đã giữ, nhưng moi-3 vẫn làm B đổ → KHÔNG nộp (Lead 07:0x "vẫn lệch")
Driver `unity/tools/bench/u236tap.cs`: `Game.Tap` thật, q0, Game view 1080×1920, save sạch (0 nâng cấp, 0 booster), `Volley.stack` bật, Quality 2, 0.45 s một chạm, đúng toạ độ của `test-20270101-0640` §3. Mỗi dòng: điểm sau đợt 1, số khối đổ A/B, `bondBreaks1s`, `memberFails1s`.

| bài (chạm → khối nhận TNT) | L48j (chân A ×8) | **L48jc** (mọi mối nối A trừ khung thép ×8) |
|---|---|---|
| A `(735,480)` ×4 → trụ 3 ×4 | A đứng 2/2 (0 %, không đứt mối nối) | A đứng 2/2 |
| A ×5 → trụ 3 ×5 | A đứng 2/2 | A đứng 2/2 |
| gioi-1 → trụ A3 ×4 + trụ B42 ×4 + B43 ×4 | A, B đứng 2/2 (0 %) | A, B đứng 2/2 |
| gioi-2 → A3 ×3 + B42 ×4 + B43 ×4 | A, B đứng 2/2 | A, B đứng 2/2 |
| thép `(585,500)` ×10 → khung thép ×10 | A đứng 2/2 (thép 4347/5466) | A đứng 2/2 |
| **"kính trên A" `(630,640)` ×3 → lõi tầng 1 (khối 6)** | **A gãy thân 2/2 (18–19 %, `bond1s` tension 2 moment 3, không khối nào chết)** | **A đứng 2/2 (0 %)** |
| **moi-3** → B41 ×3 + **B43 ×6** (hai ô kính `(400,480)` và `(485,480)` cùng nằm trước trụ góc 43) + lõi A6 ×3 | A đổ 2/4, B đổ 3/4 (30.6 / 79.7 / 1.7 / 86.0 % WIN) | **A đứng 3/3, B đổ 3/3 (29.7 / 33.2 / 28.0 %, thua đợt 1, còn 20 TNT)**; `memberFails1s blast 1` = trụ 43 |
| B41 ×3 + B43 ×6, không có ×3 vào A | B đứng 2/2 (1.7 %, chỉ trụ 43 chết) | — |
| A ×6 một trụ (trụ 3) | — | A đứng (1.5 %, trụ 3 chết) — đúng ý "cần cả 6 + 6" |
| lời giải A 6 + 6 (trụ 2, 3) | — | A đổ 2/2 (25.8 / 26.3 %) |

- **Gốc moi-3 ở B:** trụ 43 nhận ×6 nên chết thật (chạm kính = chạm trụ phía sau). Riêng như thế thì B vẫn đứng (B41 ×3 + B43 ×6: 2/2). Nhưng chồng ×3 ở lõi A6 (mặt x−, cách trụ B42, sàn B44 và lõi B49 chỉ khoảng 4–4.5 m, trong bán kính 5.5 m của ×3; hai toà cách nhau 1.5 m) đánh thêm vào B, nên B đổ 5/5 lượt có chồng ấy (L48j + L48jc).
- **L48jc trên Unity:** đứng yên 160/160 bond lúc vào màn. `m6phys 48:S:A` OK(tipped) 2/2 (lean10 0.17, t10 3.6 s, footSlideAt10 1.06, dxAll +33.4 / +34.3; lượt đầu sau BotBench bị lệch vì màn chưa nạp sạch, lượt chạy lại sạch). `48:S:B` OK(tipped) (lean10 0.18, dxAll +29.1). `48:T:A` lowKeep 100 %. Console 0 lỗi.
- **Bot mù L48jc** (`BotBench.StartBlind("48", …)`): 4 × 3 = **3/12** (moi 0/4, thuong 0/4, gioi 3/4); 10 × 3 = **9/30** (moi 0/10 TB 5 %, thuong 3/10, gioi 6/10). Lượt thua gần như toàn thua xa: moi 5 % (chia đều 3 quả mỗi đợt lên 6 trụ B, không trụ nào chết), thuong và gioi khoảng 30 % (một toà đổ). Chỉ 1/42 lượt thua sát (gioi 81.2 %).
- **Kết luận:** ý (1) của Lead đạt: A chỉ đổ khi trụ thật sự chết, kể cả ×3 vào lõi A. Ý (2) tách kính B không làm được bằng dữ liệu (§14). moi-3 không còn thắng đợt 1 nhưng **B vẫn đổ**, trái "moi-3 … phải đứng". Bot mù chỉ vừa chạm đáy dải (3/10), thua thì thua xa. Theo Lead 07:0x "vẫn lệch: KHÔNG nộp L48" → cất nháp (`levels.js` slot 48 = `U48jc`, tái tạo bằng build.js + export như §14), sang L49. Ảnh: `unity/mac-shots/u236-48jc/`.
- **Cần Lead chọn:** (a) nhận L48jc như hiện tại: moi-3 ra 28–33 % (B đổ vì trụ 43 chết thật + chồng ×3 sát bên), thắng cần thêm 6 + 6 vào A; hoặc (b) dời B ra xa A thêm khoảng 1.5 m (khe 3 m, ×3 ở mặt x− của A không với tới B) rồi đo lại, thay đổi hình, không đụng C#; hoặc (c) đóng L48 và để slot 48 trống (vị trí 48 sẽ chơi L49).
