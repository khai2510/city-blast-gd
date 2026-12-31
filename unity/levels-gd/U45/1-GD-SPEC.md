# Màn 45 · Glass Keep · phiếu (U-236 lô L40–L49)

Chặng: **bê tông + kính** (khu 5). Bậc: **Khó (H)** — sau L44 Thường (Arcade Front, L3 phá trước mở sau), trước L46 Nghỉ (Night Market). Slot: 45.
Bài học (thẻ README): **L7 lái tránh** — nhà xanh đứng ngay hướng đổ dễ thấy; phải chọn đúng mặt để tháp ngã sát bên nhà xanh mà không chạm.
Catalog U-99: **#05 nhà xanh chặn hướng đổ thuận** + **#07 đế rộng, phá đồng bộ hai trụ kề cùng mặt** (dự phòng ghi sẵn ở README dòng 45).
**Không dùng `#02 layer7`:** L18 cho thấy rải bom tầng trệt phá phần không mang `layer7` và thắng ngay đợt 1 (`curve-review-20261220-L16-20.md` §3.3); từ L24 mọi phiếu đã bỏ `layer7`. "Vỏ kính 2 lớp" ở L45 giữ làm **hình** (lớp kính mặt dựng ngoài + lõi bê tông thấy mờ bên trong, kính vỡ trước khi tháp ngã), không phải luật sát thương.
Không thẻ mới, không cơ chế mới (chỉ `stiff-tip reach / pierTnt / shove / shoveAll`, `keep6`, `gwall` đã có). Tầng trệt tháp **có tường** (U-211; kính cửa hàng giữa các trụ, trụ vẫn đọc rõ là trụ).
Dải Khó (RULES §2): chơi mù thắng lần đầu **30–50 %**, phần lớn thua là thua sát (70–84 %) hoặc OOPS thấy rõ lý do; không thua < 50 % ở vai thường. Luật L3+: lời giải 10/10 thắng, TB ≥ 90 %.

Khác các màn nhà xanh trước: L26 (2 × 2 trụ, nhà xanh sau tháp, sai = mặt z+), L40 Boss (2 × 2 trụ dày `pierTnt 4`, cái khó là **dồn bom**). L45: đế **3 × 2 trụ** mảnh, cái khó là **chọn đúng cặp trụ kề**: trụ góc gần camera nhất (x+ z+) thuộc cả hai mặt; cặp nào đi kèm nó quyết định tháp ngã lên nhà xanh hay ra phố. Khác L23 (#07 không nhà xanh, mọi cặp cùng mặt dài đều đúng): ở L45 một cặp kề **đúng luật** vẫn là cặp sai.

**Trạng thái (30/12 PREP 217): chỉ phiếu.** Chưa `2-ART.md` (Gemini U-237, gợi ý `reports/u237-20261229-L40-49-arch-ref.md` §3.6 PA1), chưa dựng web, chưa JSON, chưa Unity. L43 còn NEEDS_REVIEW (chờ Lead), L44 chưa JSON: slot đi theo thứ tự, `L45.json` chỉ xuất sau L43 / L44.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| ftip (thua) | **Tip away from the blue house.** (6 từ, chỉ hiện khi thua — không nói trước; PREP 220 rút từ 7 từ sau FAIL `test-20261230-0359`) |
| dud | "Not yet. Two legs together!" (5 từ; bản cũ "Not yet. Two legs side by side!" là 7 từ) |
| Cảm giác | "Tháp văn phòng kính bạc–ngọc lam 64 m đứng trên một hàng trụ rộng, lõi bê tông ấm thấy mờ sau lớp kính. Ngay sát bên phải là ngôi nhà xanh nhỏ; trước mặt là dãy văn phòng thấp và một toà nhỏ ở góc phố." |
| Ấn tượng (wow) | 2 trụ mặt trước gãy → lớp kính mặt dựng vỡ tung trước, tháp ngả chậm ra phố, sượt qua nhà xanh 3 m, đè nát dãy văn phòng thấp; nhà xanh còn nguyên giữa đám bụi kính |
| Lần thử đầu thất bại vì | (a) đánh trụ góc gần nhất (x+ z+) và trụ kề nó ở mặt **x+** (mặt sát nhà xanh) → tháp ngã +x đè nhà xanh → **OOPS**; (b) rải 1 quả mỗi trụ / hai trụ cách nhau → trụ vỡ lẻ, tháp đứng trên các trụ còn lại (`reach 1.1`: chỉ cặp kề mới kích đổ), tốn bom; (c) chỉ hạ tháp + dãy, quên toà góc B → thua sát ≈ 83 % |
| Bom | **30 TNT**. Lời giải mẫu ≈ 10: đợt 1 = 3 + 3 (cặp trụ z+ giữa và z+ góc x+), đợt 2 = 2 + 2 (toà góc B). Giỏi: cả 10 trong một đợt (cho phép, như L40) |
| Mới | không |

## 2. Kiến trúc
| Toà | Dáng | Kích thước | Kết cấu (khối) |
|---|---|---|---|
| G tháp kính | lăng kính văn phòng, **vỏ kính ngoài** chia mô-đun khung bạch kim, lõi bê tông ấm thấy mờ sau kính, vát góc ở đỉnh; tầng trệt sảnh kính cao giữa các trụ bê tông | 15 (x) × 9 (z) m, 64 m (gồm vát đỉnh) | `g7uPilotis P.curt` (như L23) `gx 3, gz 2` (6 trụ, nhịp x 7.5 m, z 9 m ≥ 5.5), `gh 10`, `pw 2.0` (trụ mảnh: bài học `m6phys S` L40/L41), `gwall { shop: ['x+', 'z+'] }`, `ns 7`, `stiff-tip reach 1.1 pierTnt 3`, Unity `shove 7 + shoveAll` (như L40 / L44) |
| A dãy văn phòng thấp | khối 3 tầng mái bằng, cửa sổ băng ngang, mặt tiền đá sáng | 9 × 6 m, 15 m | `g7uBrickHouse flat brittle` `fh 5 ns 3` (như A/B L23), `weak-tip pierTnt 2` — vai: **chỗ tháp ngã đúng** (bị đè là có điểm) |
| B toà góc phố | khối 4 tầng nhỏ, mái hiên tầng trệt | 4 × 4 m, 22 m (PREP 218, xem §4) | `g7uBrickHouse flat brittle` `fh 5.5 ns 4`, `weak-tip pierTnt 2` — vai: **việc riêng** ngoài dải đổ của G (#06 nhẹ): thiếu B thì thua sát |
| K nhà xanh | văn phòng nhỏ 3 tầng (màu keep có sẵn, khiên) | 6 × 6 m, 10.5 m (`floors 3`, PREP 218: `floors 2` làm bẫy hết OOPS) | `keep6 cx 3 cz 3 floors 3`, `keepMax 0.05` — vai: **cấm chạm**, đứng ngay hướng đổ +x |
Không tên thật, không chữ, không logo. Màu (`P.pal`, chỉ trang trí, chờ `2-ART.md`): kính bạc–ngọc lam `#85BBB7 / #9CC7C4`, khung bạch kim `#DCE4EB`, lõi bê tông ấm `#B6ABA0`. **Không xanh dương đậm** trên G/A/B (nhà xanh là màu duy nhất xanh dương). Kính phải khác hẳn L23 Teal Curtain (ngọc lam đậm, lõi tối): ở L45 kính sáng, bạc, khung dày nổi — Gemini đối chiếu khi vẽ.

## 3. Phương án vẽ (Gemini, P2)
Gợi ý gốc u237 §3.6: **PA1** lăng kính vỏ đôi bạch kim–ngọc lam + lõi bê tông (đề xuất); PA2 kính cobalt (trùng màu nhà xanh — loại); PA3 bê tông lam đứng dày (che mất kính, mất wow).
Mọi PA phải đọc được ở 393 px, **ở góc mở**: (1) **6 trụ tầng trệt** đọc rõ thành hai hàng (z+ 3 trụ, x+ 2 trụ thấy được), kính sảnh lùi vào giữa trụ; (2) nhà xanh K **sát mặt x+** của G, thấp, nổi bật; (3) A và B thấp hơn hẳn, rõ là "chỗ để đè". Mặt z− / x− của G không cần chi tiết riêng.
Ghi phối hợp (u237 §3.6): key vật liệu vỏ kính riêng để `Fx` bật mảnh kính lúc tháp ngả (đợt 1), lõi bê tông lộ ra khi gãy. Chỉ trang trí, không đổi khối vật lý.

## 4. Bố cục (toạ độ web, Unity lật z)
Hai trục: G ngã **+z** (đúng) lên A; **+x** (sai) lên K. B ở góc −x (sau A về phía x−), ngoài cả hai dải đổ (PREP 218: dời từ (8, 10.5), ở đó B che trụ z+ [giữa] / [x+] ở góc mở).
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| G | −4.0 | −6.0 | 15 × 9 (x −11.5 … 3.5, z −10.5 … −1.5) | 64 |
| A | −7.0 | 5.5 | 9 × 6 (x −11.5 … −2.5, z 2.5 … 8.5) | 15 |
| B | −14.0 | 4.0 | 4 × 4 (x −16 … −12, z 2 … 6) | 22 (fh 5.5 × 4) |
| K (keep) | 9.5 | −7.0 | 6 × 6 (x 6.5 … 12.5, z −10 … −4) | 10.5 (floors 3) |
Pad (0, 0) r 19. Góc xa: G (−11.5, −10.5) 15.6 m; A (−11.5, 8.5) 14.3; B (−16, 6) 17.1; K (12.5, −10) 16.0 (≤ 17.7).
- **Dải đổ +x** của G: z −10.5 … −1.5 → chứa trọn K (z −10 … −4), khe G–K 3 m → ngã +x là OOPS chắc.
- **Dải đổ +z** của G: x −11.5 … 3.5 → K (x ≥ 6.5) nằm ngoài **3 m** ("sượt qua nhà xanh"); A nằm trọn trong dải (khe G–A 4 m); B (x ≤ −12) ngoài dải 0.5 m (web: G ngã +z không chạm B, B 0 % sau đợt 1).
- **Che ở góc mở +X+Z (pitch 0.36):** tia từ trụ x+ z+ (3.5, −1.5) đi theo z = x − 5 về +x, B ở x ≤ −12 (sau lưng): không chạm B ✓; trụ z+ giữa (−4, −1.5): tia z = x + 2.5 đi về +x, xa A ✓. Trụ z+ x− (−11.5, −1.5) khuất sau A (chấp nhận, như L23: cặp bài học là giữa + góc x+). Trụ x+ z− (3.5, −10.5): ~~K 6 m che tới ≈ 4.4 m~~ — **K nay 10.5 m (`floors 3`)**: theo `test-20261230-0359` §4.2, tia 45° từ tâm G:5 (2.5, −9.5) gặp mặt x− của K tại (6.5, −5.5) (ngang 5.66 m, nâng +2.13 m) → K che G:5 tới y ≈ 8.4 m (mép trước tới ≈ 8.9 m), **chỉ lộ ngọn trụ ~1.1–1.6 m** dưới gh 10. Bẫy vẫn với tới được ở phía trên (và khi xoay camera) — cần đo ở 393 px khi lên Unity; nếu quá khó chạm thì đó là bẫy yếu, không phải lỗi (cặp bẫy vẫn OOPS ở web). Nếu `occ45` báo trụ này khuất hẳn: hạ K → `floors 1` không được (K phải đọc rõ) → dời K `x +1` (khe 4 m) và đo lại OOPS hướng sai.
Khối lượng ước (chưa đo): G ≈ 62 %, A ≈ 24 %, B ≈ 14 %. G + A đổ, B đứng: ≈ 0.6 × 0.86 + 0.4 × (1 − 15 / 64) ≈ 82 % → **thua sát, phải hạ B**. Chỉ A + B: ≈ 25 %.

## 4b. Số web (PREP 218, `check.js 45` exit 0, fails [])
147 bodies / 296 bonds; đứng yên 0 (drift 0.003); far 17.3 (≤ 17.7). Lời giải 2 đợt: đợt 1 81.8 % (thua sát nếu quên B ✓), đợt 2 99.9 %; spread 20 TB 95.9 min 90.4. Cặp z+ [x−]+[giữa] + B: 97.8 %. Bẫy x+ [z−]+[z+]: K hỏng 59 % → collateral (OOPS) ✓. Rải 1 quả × 5 trụ: G 0 % ✓. Cặp không kề z+ [x−]+[x+]: G 5 %, 2.8 % ✓. occ45 web 4/6 lộ: khuất G:2 (z+ [x−] sau A, chấp nhận) và G:5 (sau K, một phần — `occInfo` info). Thử K `floors 2`: bẫy hết OOPS (K hỏng 3 %) → giữ `floors 3`.

## 5. Cần kiểm tra (web trước, Unity sau)
1. **Đứng yên 10 s:** 0 bond vỡ (G 6 trụ mảnh `pw 2.0`, `gh 10`).
2. **Cặp đúng:** 3 + 3 TNT ở G:z+ [giữa] + [x+] → G ngã +z, đè A ≥ 90 % khối A, **K 0 %** (≤ 1 % mảnh lẻ; luật OOPS 22/12: mảnh nhỏ không tính). Cặp z+ [x−] + [giữa] cũng đúng (khó đặt hơn vì [x−] khuất sau A).
3. **Cặp bẫy:** 3 + 3 ở G:x+ [z+] + [z−] → G ngã +x lên K → **OOPS ≥ 5/5** (K hỏng > 5 %, không phải mảnh lẻ).
4. **Không kề / chéo:** 3 + 3 ở z+ [x−] + z+ [x+] (cách nhau 15 m), hoặc z+ [x−] + x+ [z−] → G **đứng** (trụ vỡ lẻ, `reach 1.1`), < 10 %. Không đạt (G vẫn đổ): `reach 1.1 → 1.0`.
5. **1 quả / trụ** cả 6 trụ (rải 6): `pierTnt 3` → không trụ nào gãy, G đứng. Đây là đường "rải bừa" của vai mới — phải không thắng được ở đợt 1 (bài học L18).
6. **Lời giải 2 đợt:** đợt 1 cặp đúng (≈ 82 %), đợt 2 B 2 + 2 (B:z+) → ≥ 90 %. Spread 20 lượt TB ≥ 90, min ≥ 85.
7. **Mảnh văng đường đúng:** G ngã +z không đá ngược mảnh lõi sang +x lên K (lỗi L26 21/12: lõi nảy ngược). Có thì: `shove` tăng (G ngã xa hơn), hoặc dời K `x +1`; không dời K vào dải +z.
8. `occ45` (web + trực giao, D 60/90/130): trụ z+ [giữa], z+ [x+], x+ [z+] lộ; x+ [z−] lộ một phần (§4). Ghi `u42.legs ['G']`, `wrong ['G']`, `occInfo`.
9. `m6gate`: G có tường tầng trệt, toà chính ≥ 60 m, ≤ 450 khối. `m6phys 45:S` OK(tipped) 6/6 (shoveAll cần trụ mảnh; nhịp x 7.5 m dài hơn L40 → đo vòng quay `w ≥ 0.26`).

## 6. Chuỗi wow (lời giải mẫu)
Đợt 1: 3 TNT chồng ở trụ giữa mặt trước, 3 ở trụ góc gần nhất → hai trụ gãy cùng lúc, lớp kính mặt dựng vỡ tung trước, tháp 64 m ngả ra phố, sượt cạnh nhà xanh, đè phẳng dãy văn phòng thấp. Đợt 2: 2 + 2 vào toà góc B → toà góc gục xuống, phố sạch, nhà xanh đứng nguyên giữa đám bụi kính.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 10 s | 0 bond gãy |
| 2 | lời giải mẫu 10 lượt P+B (2 đợt) | 10/10 thắng, TB ≥ 90 %, **0 OOPS** |
| 3 | cặp bẫy x+ (5 lượt) | ≥ 5/5 OOPS |
| 4 | cặp không kề / rải 1 quả mỗi trụ | G đứng, không thắng đợt 1 |
| 5 | chơi mù 10 lượt 3 vai (TESTER.md 10–3–1) | Khó: thắng lần đầu 3–5/10, thua phần lớn là OOPS rõ hoặc thua sát 70–84 % |
| 6 | khung Plan Phone 1080×1920 | G 64 m + A + B + K trọn trong x 0.05–0.95, y 0.10–0.90 (U-89: CameraRig tính keep) |
| 7 | `m6gate` / perf | exit 0; ≤ 450 khối; `m6phys 45:S` OK(tipped) 6/6 |
Lệch dải: dễ quá (mù ≥ 6/10) → `pierTnt 3 → 4` (cặp = 8) hoặc khe G–K 3 → 2.5 (bẫy chắc hơn), **không bớt bom**; khó quá (mù ≤ 2/10, toàn OOPS) → dời K `x +1`. Có Net (booster từ L19, vòm bảo vệ trọn nhà): cặp bẫy x+ + Net có thể thắng — đường mua, cho phép; ghi số. Console 0 lỗi; ảnh `mac-shots/`, dòng `runs.csv`.

## Bản vào game (Khai 31/12 19:2x, PREP 295): L45 = **L45gc, bậc Thường (N), 20 TNT, không nhà xanh**
- Thay phiếu trên: bỏ K (nhà xanh), bỏ dải Khó và mục tiêu mù 3–5/12; bài học còn là **phá kính trước, rồi hai trụ trước cùng lúc** (`ftip 'Glass first.'`). Hình học, kế hoạch, bond y hệt biến thể `L45gc` (levels.js PREP 290); `levels.js` `U45n` = U45gc + `tier 'N'`, `charges/tntStart 20`.
- Web (`check.js 45`): 173 khối / 374 link, đứng yên 0 link mất (trôi 0.004), far 18.1 / farT 17.3 < pad 19; lời giải 1.4 → 82.9 → 83.0 (hụt 85 trên web vì kính còn đứng — đã biết, Unity build 18:0x mẫu C 10/10 WIN đợt 2 với 8 TNT).
- `L45.json` xuất PREP 295 (164 KB): khác bản đo 18:0x đúng 4 trường `stock/tntStart 20`, `tier N`, `hard false`.
- Kiểm còn lại (lượt build): đứng yên, khung Plan, lời giải mẫu 10/10, tester mù TESTER.md 10–3–1 (Thường: không đòi 3–5/12).

## Sửa sau FAIL `test-20261231-2025` (PREP 297): dời B +2 m x, giữ 20 TNT
- Tester mù dừng ở 7 lượt: 4 WIN / 3 LOSE (Thường cần ≥ 8/10). 2/3 lượt thua: G (0/107) và A (0/27) đã sập hết, chỉ còn toà góc B (36/36) nguyên khi hết 20 TNT → 82.0 / 83.7 %. Lượt thua còn lại: G đứng (kính chưa bóc hết, 8.5 %).
- Gốc: thân G nằm ở x −10.5 … 4.5, B ở x −14.5 … −10.5, sát ngoài mép → G ngã +z hay sụp tại chỗ đều không chạm B.
- Sửa (`levels.js` `U45nparts`): B x −12.5 → −10.5 (x −12.5 … −8.5: lọt 2 m dưới thân G, cách A 1 m; z giữ 5.5 … 9.5, ngoài nền kính G z+ 5.2). **TNT giữ 20** (Khai 19:2x) — sửa bằng bố cục, không thêm bom.
- Web `check.js 45`: fails [], đứng yên 0 link mất (trôi 0.004), far 18.1 / farT 17.1 < pad 19, lời giải 1.6 → **86.2 %** (trước 83.0, hụt 85; giờ G quét luôn B, đợt mop-up B không cần). Export: 173 khối / 374 link y hệt, chỉ 37 khối của B đổi `p/spawn` x +2 và `plan` 4 điểm B. `occ45` unity-old thêm B che một phần G:3 (thông tin; trụ vốn nằm sau kính).
- Lượt build: đo lại như lần trước, tester mù 10 lượt 3 vai (≥ 8/10). Nếu vẫn thua vì B còn đứng: B thêm +1 m x (−9.5, cách A 0 m — xem có dính A không); nếu thua vì hết bom ở đợt kính thì báo Lead (24 TNT là quyết định của Khai, không tự đổi).
