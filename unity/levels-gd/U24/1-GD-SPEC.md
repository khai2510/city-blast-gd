# Màn 24 · Civic Steps · phiếu (U-83 lô L21–25, làm lại L24 cho bản Unity)

Chặng: **bê tông** + đá. Bậc: **Khó (H)** (spike x4 của chặng 21–30; U-66). Slot: 24.
Thay `L24.json` "Library" (web cũ, N, 15 TNT, cao 17.7 m, OOPS keep 9/10).
Không thẻ mới, không cơ chế mới. Kết cấu: catalog U-99 **#04 điểm yếu mặt khuất (xoay camera, dạy L16)** + **#03 lớp chắn tiền cảnh** (bệ cầu thang đá che mặt mở màn). Không `layer7` (tránh lỗi L18 — curve-review 20/12 §4.3).
Dải Khó (RULES §2): bot thường thắng lần đầu **30–50 %**; TNT dùng khi thắng ~90 % (không dư); thua 50–60 % sát (70–84 %), không thua < 50 %. Luật L3+: lời giải 10/10 thắng, TB ≥ 90 %.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **The strong side faces you. Go round the back.** |
| Cảm giác | "Toà thị chính bê tông 62 m, mặt tiền là bệ cầu thang đá dày; mặt sau là hàng cột trần mảnh. Vòng ra sau, dồn bom vào cột, tháp ngả ngược đè hai khối văn phòng phía sau." |
| Khoảnh khắc "phê" | tháp ngả ra sau nguyên khối, bệ cầu thang trước bật lên như bập bênh rồi vỡ vụn |
| Lần thử đầu thất bại vì | đánh mặt trước (bệ đá, quen tay) → bệ vỡ, tháp đứng hoặc chỉ nghiêng; tốn 12+ quả mới 60–75 % → hết bom cho 2 khối sau |
| Bom | **26 TNT**. Lời giải mẫu 23–24 (~90 %) |
| Mới | không (xoay camera đã dạy L16) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | toà thị chính hiện đại bê tông kiểu hộp lớn, tháp hành chính trên bệ cầu thang đá rộng phía quảng trường. Không tên thật |
| Dáng từ xa | khối tháp bê tông xám trơn 62 m, đỉnh có vành mái đua dày; mặt trước: bệ cầu thang đá xám nhạt rộng 3 tầng; mặt sau: 2 tầng cột trần nhịp đều |
| 3 chi tiết | 1. bệ cầu thang đá rộng + cột cờ trống (không cờ thật) · 2. mặt sau cột trần (pilotis) nhịp 4 · 3. vành mái đua dày + đồng hồ mặt trơn |
| Chiều cao | tháp C **62 m**; khối văn phòng sau O1 18 m, O2 16 m; bệ đá S 10 m |
| Vật liệu | tháp C bê tông, mặt trước là bệ đá S (khối thật, nặng, chắn tầm nổ) dính tường đặc tầng trệt; mặt sau 4 cột bê tông pierTnt 2; O1, O2 bê tông `stiff-tip` pierTnt 2 |

## 3. Phương án vẽ (Gemini, P2)
a. thị chính tháp hộp + bệ cầu thang đá trước (đề xuất) · b. toà án cột vuông lớn mặt trước kín + sân sau cột trần · c. thư viện thành phố khối đặc mặt trước, mặt sau giàn cột.
Mọi PA: mặt trước nhìn **kín, đặc, đá** (không lộ cột mảnh); mặt sau **hở cột**, tương phản rõ khi xoay (U-99 #04 phần Gemini). Hai khối văn phòng ở phía sau, thấy được một phần qua mép tháp ở góc mở màn.

## 4. Bố cục
Đổ **−x → O1 + O2** (mặt x− khuất ở góc mở màn +X+Z: phải xoay ¼–½ vòng). Đổ +x: quảng trường + bệ đá (bệ hấp thụ, thua).
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| C tháp thị chính | 2 | 0 | 10 (x) × 14 (z) m | 62 m |
| S bệ đá | 10 | 0 | 6 × 18 m (dính mặt x+ của C) | 10 m |
| O1 văn phòng sau | −11 | −4 | 9 × 9 m | 18 m |
| O2 văn phòng sau | −11 | 7 | 8 × 8 m | 16 m |
Pad (−1, 1), r 20. Khe C – O 4.5 m. Khối lượng ước C 50 · O1 20 · O2 16 · S 14 %: bỏ sót O1 hoặc O2 → < 85 %.
Mặt z+ (lộ, bên hông): tường đặc, đánh hông → C đổ +z ra đường trống (thua, ~55–65 %, không < 50 %).

## 5. Kết cấu (bài học)
- C mặt x−: 4 cột bê tông (z −5 / −1.7 / 1.7 / 5), BaseRule **n 3**, pierTnt 2 → **6 TNT** đổ −x; tường đặc x+ / z± (cột ẩn trong tường bê tông dày) cần ≥ 4 TNT/cột → đánh mặt trước rất tốn.
- S bệ đá: khối nặng chắn, tầm giết bê tông 1.8 m không xuyên tới chân C phía sau bệ (khe ≥ 2.2 m, U-99 #03 phần Claude).
- O1, O2: C đè được ~60 %; còn lại cần **2 cột × 2 TNT mỗi toà = 8** (đặt sau khi C đổ, đợt 2 — rubble che: đo raycast).
- Phải dùng cả kho: 6 (C) + 8 (O1 + O2) + ~6 bom dọn mảnh/góc S cuốn vào → 20–24 / 26 (~90 %). Người dư bom = đã tìm đúng ngay lần đầu.
- Chống "rải mạnh qua đầu trụ" kiểu L18: tầng 1–2 của C là bê tông lõi dày, không có sàn yếu ngay trên cột.

## 6. Chuỗi wow (lời giải mẫu, 2–3 đợt)
Xoay ra mặt x−. Đợt 1: 2 TNT × 3 cột x− → C ngả −x đè O1 + một nửa O2, bệ S bật. Đợt 2: 2 cột còn đứng O2 + 2 góc O1 (8). Đợt 3: dọn sót. ≥ 90 %, còn 2–3 TNT.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy |
| 2 | lời giải mẫu (có xoay) ≥ 10 lượt P+B | 10/10 thắng, TB ≥ 90 % |
| 3 | bot không xoay (moi) ≥ 10 | 0–30 % thắng, thua 60–84 % (không < 50 %) |
| 4 | bot thường (có xoay, U-93 4 góc) ≥ 10 | 30–50 % thắng lần đầu |
| 5 | rải 26 TNT mặt trước + hông 1 đợt | < 85 % (khác L18: rải không được thắng) |
| 6 | TNT dùng khi thắng | ~90 % (85–95) |
| 7 | khung Plan Phone 1080×1920 | C 62 m + S + O1 + O2 trong x 0.05–0.95, y 0.10–0.90 (O ở phía sau: kiểm không bị C che hết) |
| 8 | bãi / occ45 4 góc / perf | ≤ 450 khối |
| 9 | phê | C ngả nguyên khối 10/10, bệ S văng |

## 8. Điểm mở
- O1/O2 phía sau có thể bị C che hoàn toàn ở góc mở màn → người chơi không biết có toà sau. Cần ≥ 1 mép O lộ qua cạnh C (dời O2 z 8–9) — đo khung.
- Bot thường > 50 %: n 3 → 4 (cả 4 cột). < 30 %: thêm cửa vòm nhỏ ở hông z− hé thấy cột sau (gợi ý bằng hình, không chữ).
- Theo curve-review L16–20: mỗi Hard đo đủ BotBench mù 3 hồ sơ (U-97) trước khi gửi chấm.
