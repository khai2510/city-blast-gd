# Màn 46 · Night Market · phiếu (U-236 lô L40–L49)

Chặng: **bê tông + thép** (khu 5) — màn Nghỉ "phá đã tay" nên toà thấp 15–25 m (README: ngoại lệ chiều cao ≥ 60 m). Bậc: **Nghỉ (R)** — sau L45 Khó (Glass Keep), trước L47 Thường (Crown Tower). Slot: 46.
Không bài học (thẻ README), không thẻ mới, không cơ chế mới, không toà xanh, không thùng. Kết cấu: domino nhiều toà như L39, chỉ dùng `weak-tip pierTnt / shove` đã có.
Dải Nghỉ (RULES §2): chơi mù thắng lần đầu **8–9/10**; luật L3+: lời giải 10/10 thắng, TB ≥ 90 %, ≥ 7/10 thắng ngay đợt 1. Luật L1–5 "phê" không áp nhưng tinh thần màn Nghỉ giống: sập to, dây chuyền nhanh.

**Khác L39 Block Party** (cùng ý "nhiều toà thấp đổ chùm", README đòi khác lưới 3 × 3):
| | L39 | L46 |
|---|---|---|
| Bố cục | lưới 3 × 3, 3 dãy song song, hai phố mỗi chiều | **một vòng cung** (chữ L bo tròn) ôm quảng trường trống, mở về phía camera |
| Che khuất | các dãy che nhau ở góc mở (occ45 web 11/48 trụ khuất) → bot mù đánh dãy gần camera, đổ ra phố trống | **mọi toà quay mặt về quảng trường + camera**, không toà nào đứng trước toà khác trên đường nhìn 45° |
| Dây chuyền | 3 dãy, 3 TNT, 3 làn chạy song song +x | **2 nhánh** chạy từ đỉnh cung (góc xa) ra hai mũi cung (gần camera), 2 TNT |
| Toà | 5.2 × 5.8 m mái bằng, khe phố 4.3 m | 4 × 4.4 m **mái dốc** (vì kèo ngói nặng ở đỉnh), khe 1.2–1.8 m: dây chuyền nhanh |
| Màu | 9 sắc gạch ban ngày | chợ đêm: vữa kem / gạch đất, gỗ trầm, ngói than, đèn lồng hổ phách (PA1 `u237` §3.7) |

**Vì sao không là cung tròn thật:** toà ngã theo trục (mất trụ x+ → ngã +x, mất trụ z+ → ngã +z; camera chỉ thấy mặt x+ / z+). Toà bị đẩy ngã theo hướng bị đẩy, không rẽ. Trên cung tròn R ≈ 11 m, dây cung đổi hướng ~30°/toà → sau 2 toà, toà kế lệch ngang > nửa bề rộng hai toà và dây chuyền đứt. Nên cung = **hai cánh gần thẳng theo trục** (+x và +z) **nối bằng góc bo** ở đỉnh, mỗi cánh cong nhẹ vào trong (lệch ngang giữa hai toà kề ≤ 0.9 m, < 2 m dung sai chạm) → ở góc 45° đọc như vòng cung, vật lý vẫn là domino thẳng.

**Trạng thái (30/12 PREP 220): đã dựng web, chưa JSON — NEEDS_REVIEW 9 → 7 gian.** Dựng 9 gian khe 1.0–1.8 m (§4) thì dây chuyền đứt sau 1 gian (gian bị đẩy vỡ tại chỗ, không ngã tiếp: lời giải 27.7 %; `shove 2.5` không đỡ) → dùng dự phòng (b) của §5: **7 gian (C0 + B1–B3 + L1–L3), khe 3.0 m**, xem **§4c** (thay §4 / lời giải §5 / số gian §3, §7). Gemini U-237 vẽ theo §4c (7 gian). Chưa `2-ART.md`. L43 còn NEEDS_REVIEW, L44/L45 chưa JSON: `L46.json` chỉ xuất sau.

**Trạng thái (31/12 PREP 300): L45 PASS (`cg-good-20261231-220134-6750-503`) → tới lượt L46.** Code U46 không đổi từ PREP 220; dựng lại với `game.html` hiện tại: `check.js 46` exit 0, fails [], số y như §4c (343 / 728, plan 95.7, đứng yên 0, far 17.5). Đã xuất thử `/tmp/u236-46/exp/L46.json` (288 KB, stock 26, tier R, hard false, keepName null, plan 4 TNT web 95.7 %, 1125 mảnh decor). Chưa đặt vào `Resources/` (lượt build xuất + kiểm Unity, xem `notes-claude.md` PREP 300). 343 khối ≤ 450 (§7 #5; L39 414, L35 362 đang chạy).

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| ftip (thua) | **Start at the tall corner.** (5 từ, chỉ hiện khi thua) |
| dud | "Make them fall into each other!" (6 từ) |
| Cảm giác | "Chợ đêm: chín gian phố mái ngói, đèn lồng giăng ngang, xếp thành một vòng cung ôm quảng trường. Gian cao nhất ở góc xa, hai cánh thấp dần về phía mình." |
| Ấn tượng (wow) | 2 quả ở góc xa → gian góc đổ lên cánh sau, cùng lúc cánh trái bắt đầu đổ; hai làn sóng chạy dọc vòng cung **từ đỉnh cung ra hai mũi** (4 + 4 gian, mỗi cánh ≤ 3 s), đèn lồng và ngói tung ra quảng trường |
| Lần thử đầu thất bại vì | hiếm (Nghỉ). Đánh mặt quay ra quảng trường (mặt to nhất, thấy rõ nhất: z+ của cánh sau, x+ của cánh trái) → gian đó ngã vào quảng trường trống, dây chuyền không chạy; vẫn được trọn gian đó, đợt sau đánh gian khác. 1 TNT/trụ là đổ (`pierTnt 1`) nên đánh lẻ từng gian vẫn đủ bom (9 gian ≤ 18 TNT khi tốn 2/gian) |
| Bom | **26 TNT** (thẻ README). Lời giải mẫu **2** ở đợt 1 (+ 2–4 dọn nếu một cánh đứt) |
| Mới | không |

## 2. Kiến trúc
| Toà | Dáng | Kích thước | Kết cấu (khối) |
|---|---|---|---|
| C0 gian góc (đỉnh cung) | gian phố 5 tầng cao nhất, mái dốc ngói than, tầng trệt quầy hàng có mái hiên (U-211: tường + cửa hàng, không cột trần), dải đèn lồng ngang mặt tiền | 4.4 × 4.4 m, **25 m** (5 × 5.0) | `g7uBrickHouse` mái dốc (không `flat`: kèo ngói là khối thật, đỉnh nặng giúp ngã), `gn 3` (trụ giữa mỗi mặt tầng trệt như L39), `weak-tip pierTnt 1 shove 1.5` |
| B1–B4 cánh sau (dọc x) | gian phố mái dốc, cao thấp dần ra mũi cung | 4.0 (x) × 4.4 (z) m; **22 / 20 / 17 / 15 m** | như C0; `ns 5/4/4/3`, `fh 4.4/5.0/4.25/5.0` (chỉnh khi dựng để đúng cao) |
| L1–L4 cánh trái (dọc z) | như B, đối xứng qua đường chéo | 4.4 (x) × 4.0 (z) m; **22 / 20 / 17 / 15 m** | như B |
Không tên thật, không chữ trên biển hiệu, không logo. Mỗi gian một màu tường (vữa kem `#EFE3CE` / gạch đất `#B5614A` xen nhau) + một màu mái hiên; khung gỗ `#6E4932`, ngói `#4E5563`, đèn lồng `#F5B83D` (trang trí, không vật lý).
Hai màn kề: L45 tháp kính lạnh 64 m → L46 phố thấp ấm, ánh đèn lồng; L47 lại một tháp 64 m (ma trận chống lặp `u237` §2).
**Builder (khi dựng web):** `g7uBrickHouse` hiện chỉ treo mái hiên (`P.awn`) ở mặt **z+**; cánh trái quay mặt **x+** ra quảng trường → cần `P.awnFace` (hoặc tương đương, chỉ trang trí, mặc định `z+` giữ L6–L10 / L39 khớp byte). Đèn lồng: dây đèn trang trí (`kd`) trên mặt quay ra quảng trường.

## 3. Phương án vẽ (Gemini, P2 — chưa làm; gợi ý gốc `u237` §3.7)
PA1 quảng trường chợ đêm vòng cung mái dốc đèn lồng (đề xuất) · PA2 khu ẩm thực container (lưu ý: dáng hộp, trùng mái bằng L39) · PA3 chợ vữa trắng đơn sắc (lưu ý: ít tương phản giữa các gian, khó thấy sóng domino).
Mọi PA: **9 gian tách nhau đọc được ở 393 px** (khe tối giữa các gian, mỗi gian một màu tường); gian góc C0 cao nhất, rõ nhất; quảng trường giữa thoáng (trang trí nền ≤ 1.5 m: lát gạch, giếng nước thấp, dây đèn treo **cao trên 25 m hoặc không vắt ngang** — không che trụ tầng trệt); trụ góc x+ z+ của C0 và L1 thấy rõ ở góc mở.
"Đêm" là màu toà + đèn lồng ấm; ánh sáng cảnh vẫn theo `CityBackdrop` hiện có (không shader / ánh sáng mới — nếu PA cần trời tối thì ghi là đề xuất cho Lead, không làm trong U-237).

## 4. Bố cục (toạ độ web, Unity lật z)
Camera góc mở ở web +X+Z. Cung ôm quảng trường phía xa camera: đỉnh cung C0 ở góc (−x, −z); cánh sau B chạy +x, cánh trái L chạy +z; hai mũi cung (B4, L4) gần camera nhất và thấp nhất.
| Toà | x | z | Mặt bằng (x × z) | Cao | far góc |
|---|---|---|---|---|---|
| C0 | −9.2 | −9.2 | 4.4 × 4.4 | 25 | 16.4 |
| B1 | −3.2 | −9.0 | 4.0 × 4.4 | 22 | 12.4 |
| B2 | 2.3 | −8.8 | 4.0 × 4.4 | 20 | 11.8 |
| B3 | 7.6 | −8.3 | 4.0 × 4.4 | 17 | 14.2 |
| B4 | 12.6 | −7.4 | 4.0 × 4.4 | 15 | 17.5 |
| L1–L4 | đối xứng B qua x = z: (−9.0, −3.2), (−8.8, 2.3), (−8.3, 7.6), (−7.4, 12.6) | | 4.4 × 4.0 | 22 / 20 / 17 / 15 | như B |
Pad (0, 0) r 19; far ≤ 17.7 (B4/L4 17.5 sát — nếu builder thêm diềm/mái hiên đua ra mà vượt thì kéo hai mũi vào 0.3 m, không bớt gian).
Khe theo cánh: C0–B1 1.8 m, B1–B2 1.5, B2–B3 1.3, B3–B4 1.0 (L đối xứng). Lệch ngang giữa hai gian kề: 0.2 / 0.2 / 0.5 / 0.9 m.
Khối lượng ước: C0 ~13 %, mỗi cánh ~43 %. Thiếu cả một cánh ≈ 55 % → phải chạy cả hai nhánh mới qua 85 % (nhánh đứt giữa chừng thì đợt 2 dọn).
Góc mở 45°: quảng trường ở giữa camera và cung → không toà nào trên đường nhìn tới trụ x+/z+ của toà khác (builder chạy `occ45.py`, ghi số; mục tiêu: trụ góc x+ z+ của mọi gian lộ). Trụ giữa mặt z+ của B (mặt quay vào cánh kế) có thể bị gian kế che một phần — chấp nhận (không phải trụ của lời giải).
Trang trí quanh lô (ngoài bãi, không vật lý): xe đẩy hàng rong, ô dù, dây đèn ngoài mép pad, mấy gian lều thấp ở mũi cung phía camera (≤ 3 m, không che C0).

## 4c. Bản dựng web (PREP 220, `levels.js` U46 — thay §4)
| Toà | x | z | Mặt bằng (x × z) | Tầng × fh + mái | Cao |
|---|---|---|---|---|---|
| C0 | −9.2 | −9.2 | 4.4 × 4.4 | 4 × 5.0 + 4.5 | 24.5 |
| B1 | −2.0 | −9.0 | 4.0 × 4.4 | 4 × 5.5 + 4.0 | 26 |
| B2 | 5.0 | −8.6 | 4.0 × 4.4 | 4 × 4.75 + 4.0 | 23 |
| B3 | 12.0 | −7.8 | 4.0 × 4.4 | 4 × 4.0 + 4.0 | 20 |
| L1–L3 | đối xứng B qua x = z: (−9.0, −2.0), (−8.6, 5.0), (−7.8, 12.0) | | 4.4 × 4.0 | như B | 26 / 23 / 20 |
- Khe giữa hai gian kề **3.0 m** (như L39 4.3 m: khe hẹp thì gian sau bị tì sớm và vỡ tại chỗ). Cánh cong vào 0.2 / 0.6 / 1.4 m.
- **C0 (24.5 m) thấp hơn B1/L1 (26 m)** — đọc là "gian góc rộng mái cao", không còn "cao nhất". Đã thử C0 `fh 5.5` (26.5 m): spread tệ đi (TB 92.2, 12/20 ≥ 90) → giữ. Gian mũi 3 tầng (19 m): spread min 81.5 → 4 tầng.
- **Lời giải mẫu 4 / 26 TNT, 1 đợt:** trụ góc [0] (đầu gần camera) của `C0:x+`, `L1:z+`, `B2:x+`, `L2:z+`. Trụ giữa [1] của C0 làm C0 ngã lệch −z (vô dụng). 2 quả (C0 + L1) có lúc dọn cả hai cánh (đợt 1 96 % ở lượt thường) nhưng hay đứt một gian (spread 20 đợt 1: TB 66, min 49) → mẫu đặt thêm 1 quả giữa mỗi cánh.
- Số web: `check.js 46` exit 0, fails []; 343 bodies / 728 bonds; đứng yên 0 (drift 0.004); far 17.5 / farT 17.2; plan đợt 1 95.7 %; spread 20 (chỉ đợt 1) TB 95.9 min 88.7, 19/20 ≥ 90; 1 TNT bất kỳ tốt nhất 33.4 % (C0); hướng sai 4 TNT 10.5 %. occ45 web 49/64 lộ; cả 4 trụ lời giải lộ (C0:8, L1:204, B2:106, L2:253); khuất là trụ mặt dọc cánh sau gian kế (info).
- Builder: `P.awnX` (mái hiên cả mặt x+ tầng trệt, cho C0 + cánh L; chỉ decor, không truyền thì như cũ chỉ z+).

## 5. Kết cấu
- Mọi gian: `weak-tip pierTnt 1 shove 1.5` (như L39, `brittle 0` — L39 `brittle 1` tệ hơn). 1 TNT ở trụ x+ → gian ngã +x; ở trụ z+ → ngã +z.
- Lời giải: **1 TNT trụ x+ góc [0] của C0** (C0 ngã +x lên B1 → B1…B4) + **1 TNT trụ z+ góc của L1** (L1 ngã +z → L2…L4). 2/26, một đợt.
- Hướng sai thường gặp (đánh mặt quay ra quảng trường): gian ngã vào sân trống, chỉ được trọn gian đó; đợt 2 đánh đầu nhánh còn lại vẫn thắng.
- Domino cao → thấp, khe 1.0–1.8 m (≈ 1/12 chiều cao): gian sau bị tì từ sớm, mô-men lớn. **Rủi ro cần đo ở web:** khe hẹp có thể làm gian ngã **tựa** lên gian kế mà không đẩy đổ (chồng nghiêng, dây chuyền dừng). Thứ tự sửa nếu bị (không bớt bom): (a) `shove` 1.5 → 2.5 (lực đẩy khi trụ gãy); (b) nới khe về 2.5–3 m bằng cách bỏ 1 gian mỗi cánh (còn 7 gian: C0 + 3 + 3, vẫn dưới thẻ 9–12 → ghi NEEDS_REVIEW); (c) gian mũi cung thấp hơn (13 m).
- Không cần `shoveAll` (toà thấp, không phải tháp 60 m — lỗi `m6phys S` L26–L30/L40–L42 là tháp cao vỡ vụn tại chỗ). Nếu `m6phys 46:S` báo SLIDE/WRONGSIDE thì xử như L39.

## 6. Chuỗi wow (lời giải mẫu, 1 đợt)
Đợt 1: 2 TNT ở góc xa → C0 (25 m) ngả +x đè B1; L1 ngả +z đè L2. Hai làn sóng chạy song song dọc hai cánh vòng cung ra phía camera, gian thấp dần, mũi cung cuối cùng ngã gần camera nhất. ≥ 90 % ngay đợt 1 (≥ 7/10 lượt).

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy (gian mảnh 4 m × 25 m, mái ngói nặng: kiểm C0 không tự nghiêng) |
| 2 | lời giải mẫu ≥ 10 lượt P+B | 10/10 thắng, TB ≥ 90 %, ≥ 7/10 thắng ngay đợt 1; mỗi cánh 4/4 gian đổ ở ≥ 9/10 lượt |
| 3 | chơi mù 10 lượt 3 vai (TESTER.md 10–3–1) | Nghỉ: thắng lần đầu 8–9/10 |
| 4 | khung Plan Phone 1080×1920 | 9 gian trong x 0.05–0.95, y 0.10–0.90 (mũi cung B4/L4 gần camera: kiểm mép trái/phải và mép dưới) |
| 5 | bãi / occ45 / perf | ≤ 450 khối; occ45 ghi số (trụ góc x+ z+ của C0 / L1 lộ) |
| 6 | phê | hai cánh đổ hết trong ≤ 3 s mỗi cánh sau cú chạm đầu tiên |
| 7 | màn cuối build | nếu L46 là màn cuối build: hết L45 → L46, hết L46 → "More Soon" |
Lệch dải: sửa kết cấu (shove, khe, cao gian mũi) trước, không bớt bom (luật 19/12). Console 0 lỗi; ảnh `mac-shots/`, dòng `runs.csv`.

### 7b. Unity (build 01/01 00:4x, `42e7e570`)
- `Resources/Levels/L46.json` = bản xuất PREP 300 (trùng byte), `.meta` GUID `2a5fc99f…`. App 46 màn; Home(lv=45) "Level 46", Home(lv=46) "New Levels Soon"; thắng L46 → nút "Home". HUD 26 TNT, không Hard/Net.
- #1 đứng yên 10 s: 728/728 bond, 0 khối rơi.
- #2 lời giải mẫu (plan 4 TNT, một đợt, `bench/play.cs` P): 9/10 thắng ngay đợt 1 (99.4–99.9 %), 1/10 cánh L3 đứng (65.4 % sau đợt 1, còn 22 TNT). Cánh: 6 cánh 10/10, L3 9/10 (đạt ≥ 9/10).
- #3 bên dựng mù 3 lượt (2c): 3/3 WIN — `moi` 100 % đợt 2 (8 TNT), `thuong` 99.7 % đợt 2 (7 TNT), `gioi` 99.9 % đợt 3 (5 TNT). 10 lượt là việc bên chấm.
- #4 khung Plan 1080×1920: x 0.065–0.935, y 0.335–0.741 (đạt; mép trái/phải sát 0.065/0.935 là hai mũi cung). 1320×2868: x 0.065–0.935 y 0.367–0.702.
- `m6phys` 46:S C0 OK(tipped) / B1 OK(tipped) / L1 OK(stood), footSlideMax ≤ 0.30, 0 SLIDE / 0 WRONGSIDE. `m6gate` 0 chặn (lệch 0.29). `gate0` U46 ĐẠT.
- #6 phê: chưa đo riêng từng cánh; từ BLAST tới hết đợt 8.7–9.1 s (gồm ngòi + lắng). Ảnh `mac-shots/u236-46/`.

## 8. Điểm mở
- Bot mù web ở L39 (thuong/gioi 0–1/4) thua vì dồn 3–4 quả/trụ vào toà to nhất rồi toà đổ ra phố trống. L46 bỏ che khuất (mọi gian lộ) nhưng mặt to nhất vẫn quay ra quảng trường trống. Unity mù L39 đạt 10/10 dù web bot thua — chỉ lấy Unity làm chuẩn. Nếu Unity mù < 8/10: (a) gian thấp hơn / `pierTnt 1` giữ, `shove` lên để gian nào cũng đổ trọn từ 1 quả; (b) thêm mái che quầy thấp (≤ 4 m, có điểm, khối nhẹ) dưới quảng trường để gian ngã vào sân vẫn đè được thứ gì đó — chỉ khi Lead duyệt (đổi ý "quảng trường thoáng" của art).
