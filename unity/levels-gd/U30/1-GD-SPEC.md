# Màn 30 · Lift Bridge · phiếu (U-83 lô L26–30, làm lại L30 cho bản Unity)

Chặng: **bê tông** + đá + **thùng đỏ** + **toà xanh**. Bậc: **Boss** (x0 từ 20; cuối chặng bê tông 21–30, rương 5/5 như L20). Slot: 30.
Giữ ý tưởng `L30.json` "Lift Bridge" (web cũ, Boss, 6 TNT < 15, cao 27.8 m, pad null +15.6 m, 10 % kẹt, expert 0/3) → dựng lại bằng `g7u*` trên đất, đủ cổng.
Không thẻ mới, không cơ chế mới. Kết cấu tổng hợp chặng (ma trận U-99 §3 L30): **#06 hai cụm chia bom** + **#05 toà xanh chặn hướng thuận** + **#09 thùng đỏ** + **#04 mặt khuất (xoay)**. `layer7` **không dùng** (lỗi L18, curve-review §4.3); **không `hit7`** (chưa có mốc Khai duyệt).
Dải Boss (RULES §2, U-66): bot thường thắng lần đầu **25–35 %**; TNT dùng khi thắng 85–100 %; thua sát 70–84 %. Luật L3+: lời giải 10/10 thắng, TB ≥ 90 %.
Bài học curve-review L20 (§3.5): Boss **không được thắng ngay đợt 1 khi rải** (< 60 % kho) — mỗi tháp cần bài riêng, tổng bom gần hết kho.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Two towers, two ways down. Turn the view for the far one.** |
| Cảm giác | "Cầu nâng cảng: hai tháp bê tông-đá 62 m giữ nhịp cầu nâng giữa, nhà điều hành xanh nép dưới chân cầu. Tháp gần dùng thùng đỏ ở chân, tháp xa phải xoay ra sau mới thấy chân yếu. Hai tháp đổ ra hai phía, nhịp cầu rơi xuống kênh." |
| Khoảnh khắc "phê" | tháp 1 ngả +x đè xưởng cảng, nhịp cầu treo bị kéo lệch rồi rơi, tháp 2 đổ ngược −x đè kho bến → toàn cảnh sập hai phía |
| Lần thử đầu thất bại vì | (1) đánh cả 2 tháp từ mặt trước → tháp 2 đổ +z trúng nhà xanh → OOPS; (2) dồn 18+ quả cho tháp 1 bằng cột (không dùng thùng) → thiếu bom tháp 2 (thua sát 75–82 %) |
| Bom | **30 TNT**. Lời giải mẫu 26–28 (~90 %) |
| Mới | không |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | cầu nâng cảng thế kỷ 20: hai tháp nâng bê tông ốp đá chân, đỉnh có buồng máy mái dốc, nhịp cầu sàn phẳng treo giữa bằng dầm (bê tông, không thép tới L36). Không tên thật |
| Dáng từ xa | hai tháp vuông cao 62 m chân ốp đá xám dày, buồng máy mái dốc đỏ sẫm trên đỉnh, dầm nối đỉnh; nhịp cầu giữa ở cao độ 14 m; xưởng cảng gạch phía +x, kho bến phía −x, nhà điều hành xanh dưới nhịp cầu phía +z |
| 3 chi tiết | 1. dầm nối đỉnh hai tháp (đọc "cầu" ở 393 px) · 2. buồng máy mái dốc + bánh xe đối trọng tròn (decor) · 3. chân tháp ốp đá + cụm thùng đỏ ở chân tháp 1 |
| Chiều cao | T1, T2 **62 m**; nhịp cầu S ở 14 m (dài 12 m); xưởng Y 16 m; kho bến Q 15 m; nhà xanh B 8 m |
| Vật liệu | T1, T2 bê tông, chân đá ốp (khối thật nặng); cột pierTnt 3; dầm đỉnh + nhịp S bê tông (bond yếu ở 2 đầu: rơi khi một tháp đổ); Y gạch `weak-tip`; Q bê tông `stiff-tip` pierTnt 2; B `keep`; 4 thùng `tank` (2 cặp) chân x+ T1 |

## 3. Phương án vẽ (Gemini, P2)
a. cầu nâng hai tháp + xưởng cảng + kho bến (đề xuất) · b. cổng âu thuyền hai tháp + nhà máy bơm · c. ga cáp treo hai trụ + nhà ga.
Mọi PA: hai tháp **khác nhau ở chân** (T1 chân trần lộ thùng đỏ mặt x+; T2 mặt +z / +x ốp đá kín, mặt x− cột trần — vẽ cả hai mặt T2 như U24); nhà xanh B nhìn rõ ngay giữa, dưới nhịp cầu.

## 4. Bố cục
Hai cụm (#06), khe giữa 2 tháp 7 m (nhịp cầu S). T1 đổ **+x → Y** (mặt x+ lộ). T2 đổ **−x → Q** (mặt x− khuất ở góc mở màn +X+Z: phải xoay ¼ vòng). Đổ T2 +z: đè B → OOPS. Đổ T2 +x: vào nhịp S + trống, sót Q. Đổ T1 −x: trống, sót Y.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T1 tháp nâng 1 | 0 | −9 | 8 × 8 m | 62 m |
| T2 tháp nâng 2 | −2 | 6 | 8 × 8 m | 62 m |
| S nhịp cầu + dầm đỉnh | −1 | −1.5 | 6 (x) × 7 (z) m, sàn ở 14 m, dầm đỉnh ở 58 m | — |
| Y xưởng cảng | 10 | −8 | 7 (x) × 10 (z) m, khe T1–Y 2.5 m | 16 m |
| Q kho bến | −12 | 6 | 7 (x) × 10 (z) m, khe T2–Q 2.5 m | 15 m |
| B nhà điều hành xanh (keep) | 2 | 16 | 7 × 4 m, khe T2–B 4 m | 8 m |
| 4 thùng | 4.8 | −12 / −6 | 2 cặp, mỗi cặp sát mặt ngoài 1 cột x+ của T1 (khe 0.5 m; thùng nổ r 3.0 phải chạm cột) | 2.4 m |
Pad (−1, 1), r 20 (góc xa nhất Y (13.5, −13) = 20.0 m). Khối lượng ước T1 28 · T2 28 · Y 15 · Q 15 · S 8 · khác 6 %. Bỏ sót 1 cụm (T1+Y hoặc T2+Q) → ≤ 57 %; bỏ sót Q → ~85 % (sát).
B cách T2 4 m: 1 cột z+ của T2 gãy chỉ làm T2 nghiêng (cột pierTnt 3 + đá ốp), chỉ đổ hẳn +z mới tới B — đo Unity; nếu cú thử 1–2 quả đã OOPS thì nới B ra z 17 (góc 18.9 m).
occ45: Y không nằm trên đường nhìn 45° tới cột x+ của T1 và cụm thùng; B không che chân x+ T2.

## 5. Kết cấu (bài học)
- T1: 4 cột pierTnt 3, BaseRule n 2. Đường thùng: **1 TNT cạnh mỗi cặp thùng (2)** chân x+ → gãy 2 cột x+ (đo U-107) → T1 đổ +x đè Y. Không thùng: 3 × 2 = 6 TNT.
- T2: mặt +z, +x ốp đá dày (khối thật, chắn tầm 1.8 m của bê tông: cột ẩn sau đá cần ≥ 4 TNT/cột, đánh mặt trước rất tốn và dễ đổ +z → B). Mặt x− cột trần pierTnt 3 → **6 TNT** đổ −x đè Q.
- Nhịp S + dầm đỉnh: bond 2 đầu yếu → khi T1 đổ, S bị kéo, rơi (phê, tính điểm); dầm đỉnh **không** đủ khoẻ kéo T2 đổ theo (đo: T2 đứng sau T1 đổ ≥ 9/10).
- Chia bom: T1 (2–3) + Y sót (4) + T2 (6) + Q sót (4–6) + dọn S/mảnh (6–8) → 26–28 / 30. Người dùng cột thay thùng ở T1 tốn thêm 4–5 → hết bom ở Q (thua sát) — đúng vai "Boss đòi lời giải".
- Rải 30 TNT từ góc mở màn 1 đợt: T1 đổ (thùng), T2 bị đá chắn hoặc đổ +z → OOPS / < 80 %.

## 6. Chuỗi wow (lời giải mẫu, 3 đợt, có xoay)
Đợt 1: 1 TNT mỗi cặp thùng T1 (+ 0–1 bù cột x+) → 4 thùng nổ, T1 ngả +x đè Y, nhịp S giật rơi. Xoay ¼ vòng ra mặt x− của T2. Đợt 2: 2 TNT × 3 cột x− T2 → T2 đổ −x đè Q. Đợt 3: dọn Y, Q, S sót. ≥ 90 %, B 0 %, còn 2–4 TNT.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy, 0 thùng tự nổ, nhịp S không rơi |
| 2 | lời giải mẫu (có xoay) ≥ 10 lượt P+B | 10/10 thắng, TB ≥ 90 %, B ≤ 2 % |
| 3 | T1 đổ xong, T2 còn đứng | ≥ 9/10 (dầm/nhịp không kéo T2) |
| 4 | bài sai: T2 đánh từ mặt trước z+ ≥ 5 | ≥ 4/5 OOPS hoặc < 80 % |
| 5 | bot không xoay (moi) ≥ 10 | 0–20 % thắng, thua phần lớn 60–84 % |
| 6 | bot thường (có xoay, U-93 4 góc; BotBench mù 3 hồ sơ U-97) ≥ 10 | 25–35 % thắng lần đầu |
| 7 | rải 30 TNT 1 đợt từ `q0` | không thắng |
| 8 | TNT dùng khi thắng | 85–100 % |
| 9 | khung Plan Phone 1080×1920 | T1 + T2 62 m + S + Y + Q + B + thùng trong x 0.05–0.95, y 0.10–0.90 |
| 10 | bãi / occ45 4 góc / perf | ≤ 450 khối |
| 11 | phê | hai tháp đổ hai phía 10/10, nhịp S rơi, chuỗi thùng rõ |

## 8. Điểm mở
- Hai tháp 62 m cách nhau 15 m tâm–tâm theo z + Y/Q hai bên: khung Plan dễ tràn. Đo khung **trước** khi đo bom; tràn thì thu khe T1–T2 còn 5 m (nhịp S 5 m) và kéo Y/Q vào 1 m trước khi hạ chiều cao.
- T2 mặt x− khuất phải có gợi ý bằng hình (cột trần thấy một phần qua mép T2 ở `q0`), không chữ (luật để người chơi tự khám phá).
- Bot thường > 35 %: pierTnt 3 → 4 cho cột x− T2; < 25 %: thêm 1 thùng mỗi cặp T1 hoặc nới B z 16 → 17.
- Theo curve-review: đo đủ BotBench mù 3 hồ sơ (U-97) trước khi gửi chấm; Boss có rương 5/5 như L20 (kiểm `Economy` đã có mốc 30).
