# Màn 42 · Back Court · phiếu (U-236 lô L40–L49)

Chặng: **bê tông + đá** (khu 5). Bậc: **Thường (N)** — sau L41 Nghỉ (Harbour Hall), trước L43 Thường (Fuel Yard). Slot: 42.
Bài học (thẻ README): L1 ngắm hướng · catalog U-99 **#04 mặt khuất (xoay camera)** + **#03 lớp chắn trước** (mức nhẹ). Không thẻ mới, không cơ chế mới, không toà xanh, không thùng.
**Màn duy nhất trong L40–49 được dùng cột trần** (U-211): chỉ mặt sau (x−, z−) của tháp; hai mặt góc mở (x+, z+) có tường tới đất. `m6gate`: T 4 chân, tường phủ 28 % → "cột trần", cửa sổ 5 màn ok (L43–L46 không được dùng cột trần nữa).
Dải Thường (RULES §2): bot thường thắng lần đầu 60–75 %; chơi mù 10 lượt 3 vai ≥ 8/10 (QUEUE U-236). Từ L3 nhiều đợt là bình thường.
Khác L24 Civic Steps (cùng #04 + #03, Khó, 6 TNT lời giải, mặt sau x−, bậc đá x+): L42 nhẹ hơn (4 TNT), mặt sau **z−**, lớp chắn là **nhà gác cổng** phía z+, mục tiêu là **sân sau** giữa hai cánh.

**Trạng thái (29/12 PREP 208):** phiếu + **dựng web + `L42.json`** (§5), chưa `2-ART.md` (Gemini U-237, gợi ý ở `reports/u237-20261229-L40-49-arch-ref.md` §3.3), chưa Unity.

**Trạng thái (30/12 PREP 212):** `2-ART.md` có (Gemini U-237, **PA1** granit kín + sân sau cột trần lõi hổ phách + cánh đá cát, 20/20). Bảng màu `P.pal` L42 đã khớp PA1 (`#8D8B86` / `#6F7378` / `#E5D5B8` / `#D99B43` / `#6A5A44`) → không xuất lại JSON. `gate0` ĐẠT.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| ftip (thua) | **The weak side is behind.** (5 từ, chỉ hiện khi thua) |
| dud | "Not yet. Turn the view!" (5 từ) |
| Cảm giác | "Toà lưu trữ đá xám 62 m quay mặt kín ra phố, có nhà gác cổng chắn trước. Vòng ra sau thấy nó đứng trên 2 cột trần, ngay trên sân sau giữa hai cánh nhà sáng màu." |
| Ấn tượng (wow) | tháp ngả về sân sau, lộ lõi hổ phách dưới tầng cột, nằm đè cả hai cánh; nhà gác cổng phía trước rung sập theo |
| Lần thử đầu thất bại vì | đánh mặt thấy được: x+ → tháp đổ ra phố trống (≈ 65 %), z+ → đè nhà gác (≈ 64 %); hai cánh còn nguyên → đợt 2 cần 2 + 2 mỗi cánh |
| Bom | **26 TNT**. Lời giải mẫu 4 (+ 2 dọn nhà gác nếu còn) |
| Mới | không |

## 2. Kiến trúc
| Toà | Dáng | Kích thước | Kết cấu (khối) |
|---|---|---|---|
| T toà lưu trữ | mặt x+ / z+ tường đá granit rãnh đứng tới đất (gần như không lỗ mở); mặt x− / z− tầng trệt là **2 cột trần bê tông cao 9 m** ôm lõi kính hổ phách | 10 (x) × 8 (z) m, 59 m thân + mái ≈ 62 m | `g7uPilotis` 2 × 2 trụ góc `pw 2.0`, `gh 9`, `gwall { shop: [], faces: ['x+', 'z+'] }` (tường trang trí chỉ trên 2 mặt trước), `stiff-tip pierTnt 2`, `shove 6 + shoveAll` (như L41) |
| F nhà gác cổng (lớp chắn #03) | khối đá thấp, mái phẳng gờ dày, tường kín | 9 × 4 m, 10 m | `g7uPilotis office`, 2 × 2 trụ, tường 4 mặt, `weak-tip pierTnt 1` |
| W1 / W2 hai cánh sân sau | khối đá cát sáng, dải cửa sổ ngang, mặt z+ (nhìn ra sân) kính tầng trệt | mỗi cánh 7 × 9 m, 20 m / 18 m | `g7uPilotis band`, 2 × 2 trụ, tường tầng trệt, `weak-tip pierTnt 2` |
Không tên thật, không chữ, không logo. Màu đề xuất (`P.pal`, chỉ trang trí): T granit `#8D8B86` / `#6F7378`, viền đá cát `#E5D5B8`, lõi kính `#D99B43`; cánh đá cát `#E5D5B8` dải `#6A5A44`.

## 3. Phương án vẽ (Gemini, P2 — **đã chọn PA1** 20/20, `2-ART.md`; gợi ý gốc `u237` §3.3)
Mọi PA: tương phản tối đa **mặt trước kín – tối lạnh** với **mặt sau mở – sáng ấm**; 2 cột trần z− và lõi hổ phách đọc được ở 393 px khi xoay ½ vòng; nhà gác thấp, trầm, không cao quá 10 m (không che thân tháp ở góc mở); không xanh dương trên T/F/W.

## 4. Bố cục (toạ độ web, Unity lật z)
Đổ **−z → W1 + W2** (mặt z− khuất ở góc mở +X+Z).
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T | 0 | 1.5 | 10 × 8 (x −5 … 5, z −2.5 … 5.5) | 59 (+ mái) |
| F | 0 | 11.0 | 9 × 4 (z 9 … 13) | 10 |
| W1 | −4.5 | −10.0 | 7 × 9 (x −8 … −1, z −14.5 … −5.5) | 20 |
| W2 | 4.5 | −10.0 | 7 × 9 (x 1 … 8) | 18 |
Pad (0, −1) r 19. Khe T–F 3.5 m, T–W 3 m, ngõ giữa hai cánh 2 m (thẳng tâm tháp: xoay ½ vòng thấy lõi qua ngõ). Góc xa 16.7 m (≤ 17.7).
Khối lượng (web): T 65 %, W1 16 %, W2 14 %, F 5 %.
occ45 (chỉ ghi, theo thiết kế): ở góc mở, hàng z+ của T nằm sau F (web 3/4, unity-old 3/4); hai cột bài học ở mặt z− khuất — phải xoay.

## 5. Kết cấu và số web (PREP 208, `check.js` exit 0)
- 88 khối / 160 bond / 936 trang trí. Đứng yên 0 bond (trôi 0.004).
- Lời giải (2 + 2 TNT ở 2 cột z−) **93.2 %** một đợt (T 97, W1 94, W2 87, F 100); spread 20 lượt TB 92.5, min 88.5. 1 TNT mỗi cột z− → 0 %.
- Sai hướng 2 + 2: x+ 64.8 % (ra phố), z+ 64.1 % (đè F), x− 66.2 % → đợt 2 dọn hai cánh (2 + 2 mỗi cánh) vẫn thắng trong 26 TNT.
- Bot mù web (`blind.js`, chỉ để so): mới 0/10 (TB 2.3; bot mới không xoay, như mốc L29/L41 web), thường 10/10 (TB 93.5, 22 TNT), giỏi 10/10.
- Thử bố cục (spread 20 lượt): cánh z −11 → tháp chỉ quệt W1 (W2 0 %, TB ~77); ngõ 1 m TB 79.0; cánh rộng 8 m TB 77.9; cánh thấp 14/13 m TB 82.4; tháp 8 m rộng TB 85.9 min 69.8 → chọn tháp 10 m + cánh z −10 (TB 92.5 min 88.5).
- Builder: `groundWall` thêm `o.faces` (chỉ tường các mặt ghi; không có cờ thì như cũ: L24 / L37 / L40 / L41 xuất lại khớp từng byte).

## 6. Chuỗi wow (lời giải mẫu, 1 đợt)
Xoay ½ vòng → 2 + 2 TNT ở 2 cột trần z− → tháp ngả về sân sau, lõi hổ phách lộ ra, thân nằm đè ngang cả hai cánh; nhà gác phía trước sập theo rung chấn. ≥ 85 % đợt 1 ở ≥ 7/10 lượt.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy |
| 2 | lời giải mẫu 10 lượt P+B | ≥ 9/10 thắng, TB ≥ 90 %, ≥ 7/10 thắng đợt 1 |
| 3 | sai hướng (x+ / z+ 2 + 2) | < 80 % đợt 1 (mỗi hướng 3 lượt) |
| 4 | chơi mù 10 lượt 3 vai (TESTER.md 10–3–1) | Thường ≥ 8/10 thắng |
| 5 | khung Plan Phone 1080×1920 | T 62 m + F (z 13) + W (z −14.5) trong x 0.05–0.95, y 0.10–0.90 |
| 6 | `m6gate` / perf | exit 0 (L42 là màn cột trần duy nhất của cửa sổ); ≤ 450 khối |
| 7 | màn cuối build | hết L41 → L42, hết L42 → "More levels soon" |
Lệch dải: sửa kết cấu (khe T–W, cao/rộng cánh, `pierTnt` cánh) trước, không bớt bom (luật 19/12). Console 0 lỗi; ảnh `mac-shots/`, dòng `runs.csv`.
