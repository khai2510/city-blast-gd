# Màn 28 · Tank Farm · phiếu (U-83 lô L26–30, làm lại L28 cho bản Unity)

Chặng: **bê tông** + gạch + **thùng đỏ** + **toà xanh**. Bậc: **Khó (H)** (spike x8 của chặng 21–30; U-66). Slot: 28.
Thay `L28.json` "Dome Works" (web cũ, H, 21 TNT, cao 27.3 m, pad null +15.7 m, bot 100 % quá dễ cho Khó).
Không thẻ mới, không cơ chế mới. Kết cấu: catalog U-99 **#09 thùng đỏ kẹp trong lõi** + **#03 lớp chắn tiền cảnh** + **#05 toà xanh** (thùng cạnh toà xanh là bẫy). **Không `layer7`, không `hit7`** (hit7 chưa có mốc ra mắt Khai duyệt; layer7 lỗi L18).
Dải Khó (RULES §2): bot thường thắng lần đầu **30–50 %**; TNT dùng khi thắng 85–100 %; thua sát 70–84 %, không thua < 50 %. Luật L3+: lời giải 10/10 thắng, TB ≥ 90 %.
Khó bằng kết cấu, không bớt bom (Khai 19/12): kho 28.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Open the pump house first. Then light the drums inside.** |
| Cảm giác | "Trạm bơm nhiên liệu: tháp xử lý bê tông 62 m, chân tháp là khoang chứa thùng đỏ sau một nhà bơm gạch. Đợt đầu phá nhà bơm, đợt sau một quả châm cả khoang — tháp sụp đè hai bồn tròn." |
| Khoảnh khắc "phê" | khoang 4 thùng nổ nối nhau ngay dưới chân tháp, tháp khuỵu thẳng rồi ngả +x đè bồn, bồn lăn |
| Lần thử đầu thất bại vì | (1) đánh thẳng cột bê tông (cột dày, 3 TNT/cột) → tốn 12+ quả mới 50–65 %; (2) thấy thùng đỏ dễ lấy cạnh nhà điều khiển xanh → châm → nổ sượt nhà xanh → OOPS |
| Bom | **28 TNT**. Lời giải mẫu 24–26 (~90 %) |
| Mới | không (thùng dạy L25, toà xanh L15) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | khu bồn nhiên liệu công nghiệp: tháp xử lý bê tông cao có ống đứng và sàn thao tác, 2 bồn chứa trụ tròn mái vòm thấp, nhà điều khiển nhỏ. Không tên thật, không logo hãng |
| Dáng từ xa | tháp bê tông 62 m có 2 ống đứng (decor) và sàn thao tác thép lưới (decor) ở 3 cao độ; chân tháp có nhà bơm gạch đỏ thấp chắn phía trước, qua khe trên mái nhà bơm thấy ánh đỏ thùng bên trong; 2 bồn tròn trắng xám mái vòm; nhà điều khiển xanh 1 tầng cạnh tháp nước gạch nhỏ có 2 thùng lộ ở chân |
| 3 chi tiết | 1. khe giữa nhà bơm và chân tháp hé thấy thùng đỏ đai vàng (U-99 #09 phần Gemini) · 2. bồn tròn mái vòm có thang xoắn · 3. ống đứng + sàn thao tác lưới |
| Chiều cao | tháp P **62 m**; bồn T1 16 m (Ø 10), T2 14 m (Ø 9); nhà xanh B 8 m |
| Vật liệu | P bê tông 4 cột pierTnt 3 (dày); nhà bơm gạch W đứng trước khoang chân x+ (khối thật, che chạm, cách thùng > tầm TNT); khoang 2 cặp thùng `tank` sát 2 cột x+; T1, T2 bê tông vỏ trụ (hình trụ `Sim.cs:303`) `brittle` mái; B `keep`; tháp nước gạch WT `weak-tip` + 2 thùng bẫy ở chân, cạnh B |

## 3. Phương án vẽ (Gemini, P2)
a. tháp xử lý + khoang thùng sau nhà bơm gạch + 2 bồn tròn (đề xuất) · b. tháp nạp nhiên liệu bến tàu + kho thùng mái vòm + 2 bồn · c. trạm bơm nhà máy nước cũ + bể tròn.
Mọi PA: thùng đỏ trong khoang **nhìn thấy được qua cửa lưới** ở `q0` (không giấu hẳn: luật "độ chắc phải nhìn thấy"); tháp nước có thùng bẫy rõ là đứng ngay cạnh nhà xanh.

## 4. Bố cục
Đổ **+x → T1 + T2** (mặt x+ lộ). Khoang thùng ở chân x+ của P sau nhà bơm W. Nhà xanh B phía +z, cạnh tháp nước WT có 2 thùng bẫy lộ ngoài.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| P tháp xử lý | −8 | −2 | 10 (x) × 10 (z) m | 62 m |
| W nhà bơm gạch (tường chắn) | 0 | −2 | 1.2 (x) × 9 (z) m, khe P–W 2.4 m | 5 m |
| 4 thùng khoang | −4.6 | −5 / 1 | 2 cặp, mỗi cặp sát mặt trong 1 cột x+ (khe 0.5 m, như L25: thùng nổ r 3.0 phải chạm cột), dưới sàn tầng 1; mặt ngoài W (x 0.6) cách mép thùng 4.1 m > tầm TNT 3.8 m | 2.4 m |
| T1 bồn | 7.5 | −5 | Ø 10 m, khe W–T1 1.9 m | 16 m |
| T2 bồn | 8 | 8 | Ø 9 m | 14 m |
| B nhà điều khiển xanh (keep) | −8 | 14 | 7 × 5 m | 8 m |
| WT tháp nước gạch nhỏ | −2 | 12 | 3 × 3 m, cách mép B 2.5 m | 12 m |
| 2 thùng bẫy | 0.6 | 12 | sát chân x+ của WT | 2.4 m |
Pad (−1, 3), r 20. Khối lượng ước P 50 · T1 22 · T2 18 · W 7 · WT 3 % (WT không phải giữ: chỉ B là keep). Bỏ sót T2 → ~82 %.
Khe P–B 8.5 m theo +z: P đổ +x không chạm B. **Nổ không gây sát thương cho toà xanh** (`Sim.Boom` bỏ `keep`, `Sim.cs:820`): bẫy là tháp nước WT — thùng bẫy nổ đẩy WT ngã −x đè B → B hỏng do va chạm > 5 % (OOPS). Đo Unity (U-107: thùng dmg 200, r 3.0, imp 6000).

## 5. Kết cấu (bài học)
- P: 4 cột bê tông **pierTnt 3**, BaseRule n 2. Đánh thẳng: 3 × 2 = 6 TNT x+ vẫn đổ được nhưng tầm giết bê tông 1.8 m → cần đặt chính xác, bot rải trượt.
- Khoang thùng: 2 cặp thùng sát 2 cột x+, sau W. TNT đặt trên mặt ngoài W **không** kích thùng (mặt ngoài W cách mép thùng 4.1 m > tầm TNT 3.8 m; sát thương nổ không bị tường chặn nên chỉ khoảng cách quyết định). W che chạm (raycast) tới thùng và chân cột x+ ở `q0`. Đợt 1: **2–3 TNT phá W** (gạch, 2.5 m). Đợt 2: **1 TNT mỗi cặp (2)** → 4 thùng nổ → gãy 2 cột x+ → P đổ +x.
- Thùng bẫy chân WT cạnh B: 1 TNT → WT đổ đè B → OOPS. Đây là chỗ "dễ" nhất mắt thấy (lộ, gần camera) → lần thử đầu thất bại.
- T1, T2: P đè T1 ≥ 70 %; T2 mép → **2 × 2 TNT + 2 dọn** đợt 3.
- Đường đúng: 3 (W) + 2 (khoang) + 2–4 (cột x+ bù nếu chuỗi thùng chưa gãy hết) + 6 (T1/T2 sót) + 6–8 dọn → 24–26 / 28 (~90 %).
- Chống "đi đường vòng" kiểu L18: sàn tầng 1 trên khoang là bê tông dày, thùng nổ phá cột không phá sàn trên rồi thôi — đo bond gãy theo tầng.

## 6. Chuỗi wow (lời giải mẫu, 3 đợt)
Đợt 1: 3 TNT trên W → nhà bơm vỡ, lộ khoang. Đợt 2: 1 TNT mỗi cặp thùng (+ 2 bù ở cột) → chuỗi 4 thùng, P khuỵu rồi ngả +x đè T1, T2 lăn/vỡ một nửa. Đợt 3: dọn T2 + sót. ≥ 90 %, B 0 %.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy, 0 thùng tự nổ |
| 2 | lời giải mẫu ≥ 10 lượt P+B | 10/10 thắng, TB ≥ 90 %, B ≤ 2 % |
| 3 | TNT trên mặt ngoài W (đợt 1, 3 quả) | 0 thùng khoang nổ ≥ 9/10 (`fuelBooms` 0) |
| 4 | 1 TNT ở thùng bẫy | WT đổ đè B, OOPS ≥ 4/5 |
| 5 | bot thường ≥ 10 (BotBench mù 3 hồ sơ U-97, có xoay) | 30–50 % thắng lần đầu |
| 6 | rải 28 TNT mặt trước 1 đợt | < 85 %, không thắng |
| 7 | TNT dùng khi thắng | 85–100 % |
| 8 | khung Plan Phone 1080×1920 | P 62 m + T1 + T2 + B + WT + mọi thùng trong x 0.05–0.95, y 0.10–0.90 |
| 9 | bãi / occ45 4 góc / perf | ≤ 450 khối |
| 10 | phê | chuỗi 4 thùng dưới chân tháp, P đổ nguyên khối 10/10 |

## 8. Điểm mở
- Nếu thùng bẫy làm bot thường thua toàn OOPS (< 30 % thắng, kiểu L17): dời WT xa B thêm 1 m (bẫy còn đó nhưng sượt thay vì phá); không bỏ. Nếu WT không đổ về B (thùng đẩy yếu): hạ chân WT `weak-tip`, không đổi số thùng.
- Nếu TNT trên W vẫn kích thùng: lùi W thêm 0.5 m (T1 lùi theo); số TNT/thùng giữ đúng web (U-107), không chỉnh.
- Bot thường > 50 %: pierTnt 3 → 4 ở 2 cột x+ (dồn bom vẫn được, nhưng đường thùng rõ rẻ hơn).
- Bot "moi" không xoay phải vẫn thấy được khoang (mặt x+ lộ): không cần xoay ở màn này.
