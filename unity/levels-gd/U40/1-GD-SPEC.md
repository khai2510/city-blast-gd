# Màn 40 · Twin Stage · phiếu (U-236 lô L40–L49)

Chặng: **bê tông + thép** (cuối khu 4, L31–40). Bậc: **Boss (B)** — sau L39 Nghỉ (Block Party), trước L41 Nghỉ (Harbour Hall). Slot: 40.
Kết cấu: catalog U-99 **#13 sàn chuyển tầng** (U-99c, Khai chốt 22/12 21h: thử) + **#05 nhà xanh chắn hướng đổ dễ**. Không thùng, không cơ chế mới
(chỉ khối/bond/`keep`/chồng TNT U-203 đã có). Bài học RULES 4.1c: **L4 phá trên** (L39 không bài, L41 không bài → không trùng bài liền kề).
Dải Boss: thắng lần đầu **3–4/10** chơi mù, phần lớn thua là thua sát hoặc OOPS thấy rõ lý do; đợt 2–3 là bình thường.

**Trạng thái (29/12 build 21:2x):** phiếu xong, **chưa dựng web, chưa JSON, chưa 2-ART.md**. Gemini vẽ 3 PA (§3) theo tham khảo
`reports/u237-20261229-L40-49-arch-ref.md` §3.1 (PA1 travertine–đồng–kính rêu đã đề xuất). Builder giữ khối vật lý theo §2/§4, PA chỉ đổi trang trí.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| ftip (thua) | **Break it above the thick floor.** (6 từ, chỉ hiện khi thua — không nói trước) |
| dud | "The base is too tough!" (5 từ) |
| Cảm giác | "Cao ốc 64 m có một tầng sàn dày đua ra giữa thân. Đánh chân đế thì đế lì hoặc cả tháp ngã đè nhà xanh. Đánh tầng mảnh ngay dưới sàn dày: nửa trên rơi thẳng xuống, đè nát nửa dưới." |
| Ấn tượng (wow) | 8 quả ở tầng kỹ thuật → sàn dày + nửa trên (33 m) rơi thẳng 4 m, nửa dưới vỡ vụn dưới sức nặng; nửa trên còn đứng nghiêng trên đống đổ → đợt 2 hạ nốt về phía sảnh S |
| Lần thử đầu thất bại vì | (a) dồn bom chân đế mặt x+ (mặt rõ nhất) → cả tháp ngã +x đè nhà xanh → **OOPS** ngay; (b) rải bom quanh chân đế → đế lún tại chỗ, sàn chuyển + nửa trên đứng nguyên trên đống đổ (#13, ~50 %), hết bom trước đợt 2 nếu đã rải quá nhiều |
| Công trình | cao ốc văn phòng có tầng kỹ thuật/sàn chuyển đua rộng giữa thân (chỉ lấy cảm hứng, không công trình thật) + sảnh hội nghị thấp + nhà xanh (thư viện nhỏ) |
| Bố cục | T giữa pad; nhà xanh K ngay mặt x+ của T (hướng ngã dễ nhất); sảnh S phía z+ của T (hướng ngã đúng, đè S lấy điểm) |
| Cơ chế | có sẵn: `stiff-tip` + `pierTnt 3` cho chân đế (tường + 4 trụ góc to), tầng kỹ thuật 4 trụ bê tông mảnh `pierTnt 2`, sàn chuyển hp ×4 (như sàn chuyển L38), `keep: true` cho K, `landShatter` có sẵn |
| Bom | **32 TNT** (thẻ README), dự kiến 2–3 đợt |
| Lời giải mẫu (giả thuyết, đo ở web/Unity) | Đợt 1: 2 + 2 + 2 + 2 ở 4 trụ tầng kỹ thuật (24–28 m) → nửa trên rơi thẳng. Đợt 2: 2 + 2 ở hai trụ z+ còn lại của nửa trên / chân đế z+ → phần còn đứng ngã +z đè S. Tổng ~12–14/32 |
| Đường thắng thứ hai | chỉ phá cặp trụ z+ tầng kỹ thuật → nửa trên ngã +z lên S (không qua K) → đợt 2 dọn đế. Phá cặp x+ → nửa trên ngã +x qua K → OOPS |
| Cần kiểm tra | xem §7 |
| Tester kiểm thêm | dồn chân đế x+ → OOPS rõ ràng (K bị đè, không phải mảnh lẻ — luật OOPS 22/12: mảnh nhỏ không tính); rải chân đế → còn đường thắng ở đợt sau |

## 2. Kiến trúc
| Toà | Dáng | Kích thước | Kết cấu (khối) |
|---|---|---|---|
| T nửa dưới (đế) | khối đá kem, sảnh kính 2 tầng ở tầng trệt (tường kín 2 bên, kính giữa — **không cột trần**, U-211), cửa sổ băng | 12 × 12 m, 0–24 m | 4 trụ góc bê tông 2.4 m + tường tầng trệt (`P.gwall`), `stiff-tip pierTnt 3`; 3 đoạn thân + lõi 3 × 3 |
| T tầng kỹ thuật | tầng lùi vào 1 m, lam tối, 4 trụ bê tông lộ ra ở 4 góc (nhìn rõ là chỗ mảnh) | 10 × 10 m, 24–28 m | **4 trụ 1.4 m** (`pierTnt 2`) + lõi 2 × 2 (`chp 6`) |
| T sàn chuyển | băng dày gờ đồng, đua +1.5 m mỗi phía | 13 × 13 m, 28–31 m (3 m, gấp ~2.5 sàn thường) | 1 khối bê tông (hp ×4, chỉ rơi chứ không vỡ khi đứng) |
| T nửa trên | kính rêu kẹp vây, thu bậc nhẹ ở đỉnh, mái phòng máy | 9 × 9 m, 31–64 m (**64 m**) | 4 trụ góc + 4 đoạn thân, `stiff-tip pierTnt 2` (đợt 2 hạ được) |
| S sảnh hội nghị | mái phẳng đua, kính ngang | 11 × 6 m, **20 m** | `g7uPilotis band` có tường tầng trệt, 3 đoạn, `pierTnt 2` |
| K nhà xanh | thư viện nhỏ (màu keep có sẵn, khiên vàng) | 6 × 6 m, **9 m** | khối `keep: true`, `keepMax` 5 % mặc định |
Không tên thật, không chữ, không logo. Hai màn kề: L39 gạch đa sắc thấp → L40 một đại tháp đá–đồng (Gemini §2 ma trận chống lặp).

## 3. Phương án vẽ (Gemini, P2 — chưa làm; gợi ý sẵn ở `u237` §3.1)
PA1 cao ốc bệ chuyển tầng travertine `#E4D8C4` + sàn đồng `#7B5D3F` gờ `#C8B08E` + kính rêu `#2D5A68` vây `#D4B57E` (đề xuất) ·
PA2 tầng chuyển giàn thép (lưu ý trùng ngôn ngữ L38) · PA3 tháp bậc đá xám (lưu ý #13 khó đọc ở 393 px).
Mọi PA: **sàn chuyển đọc được trong 1 giây** (dày, đua, khác màu), **4 trụ tầng kỹ thuật thấy rõ ở góc mở**, nhà xanh K không bị nhầm với toà mục tiêu
(không kính/sơn xanh dương trên T và S). Tách key vật liệu `lower` / `upper` để `CityBackdrop` phủ hai tông.

## 4. Bố cục (toạ độ web, Unity lật z)
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T | −4.0 | −2.0 | 12 × 12 (sàn chuyển 13 × 13) | 64 |
| S | −4.0 | 11.0 | 11 × 6 | 20 |
| K (keep) | 10.0 | −2.0 | 6 × 6 | 9 |
Pad (0, 0) r 19. Khe T–K 5 m (mặt x+ T ở 2, K từ 7), khe T–S 4 m (mặt z+ T ở 4, S từ 8). Góc xa: S (−9.5, 14) 16.9 m, sàn chuyển (−10.5, −8.5) 13.5 m, K (13, −5) 13.9 m (≤ 17.7).
Góc mở (web +X+Z): S 20 m che phần dưới mặt z+ của đế nhưng tầng kỹ thuật (24–28 m) nằm trên S → thấy; K 9 m thấp → thấy chân đế x+ (bẫy) và cả tầng kỹ thuật.
Builder chạy `occ45.py` với toạ độ thật: 4 trụ tầng kỹ thuật phải lộ ≥ 1 trụ mỗi cặp x+ / z+ ở cả hai dấu.
Khối lượng ước tính (t, chỉnh khi dựng): T ~80 % (đế ~45, nửa trên ~30, sàn ~5), S ~20 %. Chỉ nửa trên rơi thẳng ≈ 50–60 % → phải hạ thêm đế/S mới qua 85 %.

## 5. Số web
Chưa dựng. Lượt kế: builder `levels.js` (bắt đầu từ `g7uBraced` L38 cho sàn chuyển, `g7uPilotis band` cho S) → `check.js` (đứng yên 8 s 0 bond) →
`spread.js` → `blind.js` → `export-levels.js` → `Resources/Levels/L40.json`.

## 6. Chuỗi wow
Đợt 1: 4 tiếng nổ trên cao → sàn chuyển + nửa trên rơi thẳng, đế vỡ vụn tầng tầng; bụi + mảnh lớn. Đợt 2: phần còn đứng ngã +z đè sảnh S, camera thấy cả tháp nằm xuống, nhà xanh còn nguyên.

## 7. Cổng Unity (lượt build) và điểm mở
1. **#13 trên PhysX (U-99c):** sàn chuyển khi trụ tầng kỹ thuật gãy hết phải rơi thẳng (không xoay > 15°) và đè vỡ đế (`landShatter`); đo 5 lượt.
   Nếu sàn trượt khỏi đế/ nảy ra ngoài, hoặc đế không vỡ (< 30 % đế mất) → **dự phòng thẻ README: #01 + #05 + #06** (bỏ sàn chuyển, giữ bố cục và bảng màu), ghi `NEEDS_REVIEW.md`.
2. 2 TNT gãy 1 trụ 1.4 m tầng kỹ thuật (bê tông 1.8 m tầm giết, U-53); 1 TNT không gãy. 3 TNT ở 1 trụ góc chân đế không gãy (đế lì).
3. OOPS chân đế x+: ≥ 8/10 lượt dồn x+ làm K hỏng > 5 % bằng thân tháp (không phải mảnh nhỏ).
4. Khung Plan 1080×1920: T 64 m + sàn đua + K + S trong x 0.05–0.95, y 0.10–0.90 (tràn thì hạ nửa trên trước, không đổi bố cục).
5. Màn cuối build: L40 thành màn cuối → kiểm hết L39 → L40 và hết L40 → "More Soon" (`Screens.cs:893,930` dùng `PastLast`, không hard-code 39; vẫn chạy thử).
6. Chơi mù 10 lượt 3 vai (luật 10–3–1): Boss 3–4/10; lời giải mẫu ≥ 9/10; `m6gate` exit 0; Console 0 lỗi; ảnh `mac-shots/`, dòng `runs.csv`.
7. Lệch dải: sửa kết cấu (độ dày chân đế, khe T–K, hp sàn) trước, không bớt bom (luật 19/12).
