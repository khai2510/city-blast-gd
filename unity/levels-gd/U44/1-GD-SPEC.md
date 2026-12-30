# Màn 44 · Arcade Front · phiếu (U-236 lô L40–L49)

Chặng: **bê tông + đá** (khu 5). Bậc: **Thường (N)** — sau L43 Thường (Fuel Yard, L5 thứ tự), trước L45 Khó (Glass Keep). Slot: 44.
Bài học (thẻ README): **L3 phá trước, mở sau** · catalog U-99 **#03 lớp chắn trước** (dãy thấp che chân tháp). Không thẻ mới, không cơ chế mới, không toà xanh, không thùng.
Khác L42 (#03 mức nhẹ, mặt khuất phía sau, xoay camera): ở L44 chân tháp **bị che hoàn toàn ở góc mở**; không cần xoay camera, chỉ cần dọn dãy trước. Khác L43: ở L43 chân với tới ngay, cái chặn là đường đổ; ở L44 cái chặn là **lối nhìn / lối đặt bom**.
Tầng trệt tháp **có tường** (U-211: suất cột trần duy nhất của L40–49 đã dùng ở L42). Dãy cửa hàng là toà **có tường** (mặt tiền cửa hàng, KHÔNG `P.open` như hội trường L41: vòm hở để tia nhìn lọt qua tới chân tháp).
Dải Thường (RULES §2): chơi mù 10 lượt 3 vai ≥ 8/10 thắng. Màn này **dự kiến 2 đợt** (đợt 1 dãy, đợt 2 tháp) — từ L3 nhiều đợt là bình thường.

**Trạng thái (30/12 PREP 216): dựng web xong (`levels.js` U44, chưa JSON).** 96 bodies / 223 bonds; khối lượng T 58 % / A 42 %. Đứng yên 0 bond. Lời giải 3 TNT (A:z+ trụ 0 / 3 / 5) → **21.5 %** (A 100 % đổ, T 0 %) rồi 2 + 2 TNT T:z+ → **97.1 %**; spread 20 lượt TB 97.5, min 95.0. occ45 web **0/4 trụ T lộ** (đúng ý đồ). 1 TNT bất kỳ trụ trước A: A đổ hết, 24.8 %. Bom tầng 2 của A (3 TNT): 3.7 % (dud). Đường tắt xoay camera: 2 + 2 T:x− (hoặc z−) + 3 A một đợt 99.3–99.8 %; T:z+ 2 + 2 khi A còn đứng (chỉ đặt được sau khi xoay) đè nát A, **85.5 %** sát ngưỡng — ghi để đo trên Unity. `g7uMarket` thêm `P.awn` / `P.roof` (chỉ màu trang trí; mặc định L6–L10 giữ nguyên). Màu `P.pal` tạm theo u237 §3.5 PA1, chờ `2-ART.md`.

**Trạng thái cũ (30/12 PREP 215):** chỉ phiếu. Chưa `2-ART.md` (Gemini U-237, gợi ý `reports/u237-20261229-L40-49-arch-ref.md` §3.5 PA1), chưa dựng web, chưa JSON, chưa Unity. L43 vẫn NEEDS_REVIEW (chờ Lead). Slot đi theo thứ tự: `L44.json` chỉ xuất khi L43 đã có hướng (hoặc Lead cho L44 vào slot 43).

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| ftip (thua) | **Clear the shops first.** (4 từ, chỉ hiện khi thua) |
| dud | "Not yet. The shops hide it!" (6 từ) |
| Cảm giác | "Dãy thương xá đá vôi vàng hai tầng, mái hiên xanh rừng, chạy dài ngay trước mặt. Sau lưng nó vươn lên tháp bách hoá Art Deco 62 m màu kem; chân tháp khuất hẳn sau dãy." |
| Ấn tượng (wow) | đợt 1: cả dãy thương xá ngả ra phố, mái ngói đổ dồn, lộ ra sảnh vòm cao của tháp. Đợt 2: tháp 62 m ngã thẳng ra trước, nằm đè lên đống đổ của dãy, chóp đèn lồng văng tới cuối phố |
| Lần thử đầu thất bại vì | đánh vào thứ to và thấy rõ nhất: thân tháp phía trên mái dãy (bê tông dày, chỉ vỡ mảng vỏ ≈ 3–8 %) hoặc mái dãy (thủng mái, dãy đứng). Nhìn là hiểu: "chân tháp bị dãy che, phải dọn dãy trước" |
| Bom | **28 TNT**. Lời giải mẫu ≈ 7: đợt 1 ≈ 3 (trụ mặt tiền dãy: hai đầu + giữa), đợt 2 = 4 (2 + 2 trụ z+ của tháp) |
| Mới | không |

## 2. Kiến trúc
| Toà | Dáng | Kích thước | Kết cấu (khối) |
|---|---|---|---|
| T tháp bách hoá | Art Deco đá kem, trụ ốp gờ đồng chạy suốt thân, cửa kính xanh trầm, giật bậc 2 lần ở phần trên, chóp đèn lồng; tầng trệt là **sảnh vòm cao** (cửa kính) | 8 (x) × 8 (z) m, 62 m (gồm chóp) | `g7uPilotis` 2 × 2 trụ góc `pw 2.0`, `gh 10` (trụ mảnh 0.20: bài học L40/L41 `m6phys S`), `gwall { shop: ['x+', 'z+'] }`, `ns 7`, `stiff-tip pierTnt 2`, Unity `reach 1.25, shove 7 + shoveAll` (như L40) |
| A dãy thương xá | **hai tầng cửa hàng có tường** (vòm cuốn trang trí trên mỗi ô tường, mái hiên xanh ở tầng 1 mặt z+), mái dốc ngói đá phiến dọc x | 25 (x) × 7 (z) m, 2 × 7.5 m + mái 3 m ≈ 18 m | `g7uMarket` `ns 2`, `fh 7.5`, `nx 6` (ô ≈ 4.2 m), **không** `open`, mái `gable` (`rh 3`), `weak-tip pierTnt 1` (như L6 market: mất trụ mặt tiền thì dãy ngả về phía camera, +z) |
Không tên thật, không chữ, không logo. Màu (`P.pal`, chỉ trang trí, theo u237 §3.5 PA1, chờ `2-ART.md` chốt): dãy đá vôi vàng rơm `#DFC697`, mái hiên xanh rừng `#2F6E56`, ngói `#5A636E`; tháp kem `#F0E8D8`, gờ đồng `#B3874C`, kính `#2B4D60`.
Builder: `g7uMarket` hiện vẽ mái hiên sọc đỏ / trắng (`K10.awnR/awnW`) → cần thêm tham số màu mái hiên (`P.awn`, chỉ trang trí, mặc định giữ nguyên cho L6–L10) khi dựng web.
Khác L41 Harbour Hall (cũng `g7uMarket` + tháp): L41 là hội trường **một tầng vòm hở** nằm dọc theo hướng đổ, tháp ở đầu hội trường; L44 là dãy **hai tầng kín** nằm **ngang trước** tháp, che chân tháp.

## 3. Phương án vẽ (Gemini, P2)
Gợi ý gốc u237 §3.5: **PA1** thương xá vòm cổ điển + tháp bách hoá Art Deco (đề xuất); PA2 hộp trơn (khó đọc 2 lớp ở 45°); PA3 gạch đỏ + tháp đồng hồ (trùng L10/L11).
Mọi PA phải đọc được ở 393 px, **ở góc mở**: (1) dãy trước là một khối **thấp, dài, liền**, nằm ngang trước tháp; (2) chân tháp **không thấy** (không vẽ lỗ hở / vòm xuyên qua dãy); (3) thân tháp nhô cao trên mái dãy, rõ là "to, nặng, phía sau". Mặt sau dãy (z−, phía tháp) không cần chi tiết. Phố +z trước dãy để trống (chỗ dãy và tháp ngã xuống): nền lát, vài cột đèn thấp (trang trí `kd`, không khối vật lý), không vật gì cao quá 1 m.

## 4. Bố cục (toạ độ web, Unity lật z)
Một trục theo +z: T (sau) → khe 2.5 m → A (trước) → phố trống. Đổ theo lời giải: A ngả **+z**, rồi T ngả **+z** lên đống đổ của A.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T | −7.0 | −6.5 | 8 × 8 (x −11 … −3, z −10.5 … −2.5) | 62 |
| A | 0.5 | 3.5 | 25 × 7 (x −12 … 13, z 0 … 7) | 15 (+ mái 3) |
| phố (trang trí) | −12 … 15 | 7 … 18 | trống | ≤ 1 |
Pad (0, 0) r 19. Góc xa T (−11, −10.5) cách tâm 15.2 m; góc A (13, 7) 14.8 m (≤ 17.7).
**Vì sao A dài tới x 13 (vượt mép x+ của T 16 m):** ở góc mở +X+Z, tia tới mặt x+ của T đi chéo qua dải z của A tại x = −3 + (0 − z). Trụ x+ z− của T (mép z −8.5) → tia vào A tại x ≈ 5.5, cao ≈ h + 0.53 × 8.5 (pitch 0.36). Tường A cao 15 m che trụ tới h ≈ 10.5 m > `gh 10` → **cả 4 trụ T khuất ở góc mở**, kể cả qua mặt x+. Trụ x+ z+ (gần) che tới h ≈ 13.7.
Khối lượng ước (chưa đo): T ≈ 60–65 %, A ≈ 35–40 %. Chỉ T đổ (A đứng): ≈ 0.6 × 62 + 0.4 × (1 − 18 / 62) ≈ 66 % → phải dọn cả hai. Chỉ A đổ: ≈ 25–35 %.

## 5. Cần kiểm tra (web trước, Unity sau)
1. **Che có thật không:** `occ45.py` (web + trực giao, D 60/90/130): **0/4 trụ T lộ** ở góc mở (ngược với các màn khác — ghi `u42.legs: ['A']`, `occInfo: 'L44: T piers hidden behind the shop row A by design (L3)'`). Lộ ≥ 1 trụ: nâng `fh 7.5 → 8` hoặc khe 2.5 → 2 (không dưới 2: tầm nổ bê tông 1.8 m + mảnh vỡ), không hạ `gh` (bài học `m6phys S`).
2. **Đợt 1 dọn được dãy:** 3 TNT vào trụ mặt tiền z+ (hai đầu + giữa) → A ngả +z và nằm xuống (≥ 85 % khối A dưới 1.5 m), **không đổ ngược −z vào chân T**, mảnh vỡ không vùi trụ z+ của T quá 2 m. Không đạt: thêm 1 trụ (4 TNT), hoặc `nx 6 → 5`; mảnh văng −z: mái dốc nặng về +z (`ROOF_MK` chỉ cho A).
3. **Sau đợt 1, chân T lộ:** chụp góc mở sau đợt 1, `occ45` trên trạng thái đổ (hoặc nhìn ảnh): 2 trụ z+ của T thấy rõ, đặt được bom.
4. **Đợt 2:** 2 + 2 TNT trụ z+ của T → T ngả +z, nằm qua đống A. Mục tiêu lời giải ≥ 90 % (2 đợt). Nổ đợt 1 không làm T lung lay (0 bond T gãy sau đợt 1).
5. **Đứng yên 10 s:** 0 bond vỡ cả hai toà.
6. **Đường tắt (xoay camera, slot ≥ 16 đã mở):** mặt x− / z− của T thấy được khi xoay → 2 + 2 trụ x− (hoặc z−) + 3 trụ A trong **một đợt** vẫn thắng (T ngả ra sau, ra xa A). Cho phép (như L42), là cách của vai giỏi; ghi số.
7. `m6gate`: T có tường tầng trệt (không cột trần), toà chính ≥ 60 m; ≤ 450 khối. `m6phys 44:S` OK(tipped) ≥ 6/6 (luật §7; shoveAll cần trụ mảnh, L40/L41 gh 10).

## 6. Chuỗi wow (lời giải mẫu)
Đợt 1: 1 TNT mỗi trụ mặt tiền A ở hai đầu và giữa → dãy thương xá ngả ra phố, mái ngói đổ dồn, khoảng trống mở ra, sảnh vòm của tháp hiện ra sau màn bụi. Đợt 2: 2 TNT mỗi trụ z+ của T → tháp 62 m ngả thẳng ra phố, nằm dài qua đống đổ của dãy, chóp đèn lồng văng tới cuối phố.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 10 s | 0 bond gãy |
| 2 | lời giải mẫu 10 lượt P+B (2 đợt) | ≥ 9/10 thắng, TB ≥ 90 % |
| 3 | che chân ở góc mở | 0/4 trụ T lộ (occ45); sau đợt 1: 2 trụ z+ lộ |
| 4 | chơi mù 10 lượt 3 vai (TESTER.md 10–3–1) | Thường ≥ 8/10 thắng |
| 5 | khung Plan Phone 1080×1920 | T 62 m (cả chóp) + A + mép phố z+ trong x 0.05–0.95, y 0.10–0.90 |
| 6 | `m6gate` / perf | exit 0; ≤ 450 khối; `m6phys 44:S` OK(tipped) 6/6 |
| 7 | màn cuối build | hết L43 → L44, hết L44 → "More levels soon" (nếu L44 là màn cuối của build) |
Lệch dải: sửa kết cấu (cao A, khe, `nx`, `pierTnt`) trước, không bớt bom (luật 19/12). Console 0 lỗi; ảnh `mac-shots/`, dòng `runs.csv`.

## 8. Build 30/12 21:1x (U-236, sau L43 PASS `cg-good-20261230-204949-65261-7825`)
- Xuất nguyên bản web (không đổi `levels.js` ngoài chú thích) → `Resources/Levels/L44.json`. Web `check.js 44` exit 0: đứng yên 0, lời giải 21.5 → 97.1 %, 1 đợt sai 12 TNT 19.7 %.
- Unity: `m6phys 44:S:T` **6/6 OK(tipped)** (footSlideAt10 ≤ 0.41, lean10 +0.17..0.18, shove `T w 0.29`). `44:S:A` (dãy nhà thấp 25 m, chỉ tham khảo): 2 "SLIDE" + 1 WRONGSIDE là ảo thước đo — cắt đầu +x làm khối chân ở đầu đó chết, tâm chân (chỉ tính khối sống) lùi −x 3–8 m trong khi `dxAll` −0.75..+0.06, maxTilt 6° (dãy nhà đứng yên). S là bài cho tháp; cổng L40–43 cũng đo toà nặng nhất.
- Đứng yên 10 s 223/223 bond; lời giải 2 đợt **10/10 WIN** TB ~98 % (2/10 tháp đổ luôn ở đợt 1); 7 TNT một đợt 100 %; người giả lập (đợt 1 ngẫu nhiên 6–12 TNT tầng thấp, rồi nhắm chân tháp hoặc tiếp ngẫu nhiên) 5/5 WIN 99.5–100 %. Chỉ ngẫu nhiên đợt 1: ~25 % (tháp còn nguyên — đúng bài "dẹp mặt tiền rồi nổ tiếp").
- Khung Plan 1080×1920: x 0.282–0.661, y 0.209–0.869. `m6gate` exit 0 (L44 lệch 0.52, không ⚠). Ảnh `mac-shots/u236-L44/`.
