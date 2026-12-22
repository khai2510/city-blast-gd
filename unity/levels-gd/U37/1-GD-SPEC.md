# Màn 37 · Office Row · phiếu (U-200 lô L37–45, màn mới cho bản Unity)

Chặng: **bê tông** (khu 4, L31–40). Bậc: **Thường (N)** — mở lô sau màn Nghỉ L36, trước màn Khó L38. Slot: 37.
Không cơ chế mới, không toà xanh, không thùng. Kết cấu: catalog U-99 **#08 lõi đổ quét khối phụ** (nhẹ) + **#01 trụ cứng dồn bom** (3 TNT/cột).
Bài học RULES 4.1c: **L2 quét / đổ chùm** (L36 Harbour Crane là Nghỉ; L38 sẽ là L6 dồn bom chỗ cứng → không trùng bài liền kề).
Dải Thường: bot thường thắng lần đầu **80–90 %**; TNT dùng khi thắng 70–80 % (xem §8: lời giải ngắn chỉ 6/24 — như L29, cố ý "đủ đã tay").

**Trạng thái (22/12 PREP 147):** bản dựng gameplay trên web + `L37.json` đã xuất, **chưa có 2-ART.md (P2/P3 cổng 0 chưa đạt)**.
Gemini vẽ 3 PA (§3); builder đổi phần trang trí theo PA chọn, giữ khối vật lý (đo lại nếu đổi kích thước).

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Tip the tall tower into the row. Let them fall in turn.** |
| Cảm giác | "Tháp văn phòng bê tông 64 m đứng đầu một dãy ba toà văn phòng mỏng thấp dần. Hạ hai cột phía dãy, tháp đổ dọc dãy, ba toà ngã theo nhau." |
| Ấn tượng | tháp 64 m đổ dài qua cả dãy 30 m; ba toà ngã nối nhau như domino, tầng trệt cột trần gãy theo thứ tự |
| Lần thử đầu thất bại vì | đặt 2 quả/cột như L21–L29 → cột bê tông chỉ sứt (3 quả mới gãy: thấy cột còn đứng, chưa nổ hết); hoặc hạ mặt z+ → tháp đổ ra bãi trống, dãy còn đứng (thấy rõ hướng đổ sai) |
| Công trình | tháp văn phòng thập niên 60 mặt lưới lam che nắng sâu (kiểu L21) + ba khối văn phòng mỏng có sảnh kính dưới cột trần |
| Bố cục | một hàng dọc +x: tháp T ở đầu x−, dãy O1–O3 lệch z−3 so với dãy (để cột x+ z− của T không bị O1 che ở góc 45°), khe 2–2.5 m |
| Cơ chế | có sẵn: `stiff-tip` + `pierTnt` (BaseRule), nổ nhiều đợt; chồng TNT cùng chỗ (U-203) |
| Bom | **24 TNT**, 3 đợt. Lời giải 6 (3 + 3 ở hai cột x+ của T) |
| Cần kiểm tra | Unity: T có đổ đúng +x với 3 + 3 (pierTnt 3 trên Unity là 3 quả riêng hay 1 chồng ×3 — sau U-203 chồng ×3 nổ 1 vụ dmg ×3: phải vẫn gãy cột); dãy O ngã theo; khung Plan |
| Tester kiểm thêm | đánh mặt z+ trước (sai hướng) → tháp đổ ra bãi, dãy còn → đợt 2 vẫn thắng được (màn Thường không phạt chết) |

## 2. Kiến trúc
| Toà | Dáng | Kích thước | Kết cấu (khối) |
|---|---|---|---|
| T tháp văn phòng | lưới lam bê tông sâu trên kính xanh, gờ sàn mỗi tầng, mái phẳng có phòng máy + mái "buồm" cong | 9 × 9 m, **64 m**, tầng trệt cột trần 8 m (2 × 2 cột 2 m) | `g7uPilotis` mặc định (K21), 8 đoạn lõi 2 × 2, pierTnt **3** |
| O1 / O2 / O3 văn phòng mỏng | mặt văn phòng kiểu L24 (`P.office`), sảnh kính dưới cột trần, gờ mái | 5 (x) × 10 (z) m, **30 / 26 / 22 m**, cột 1.2 m cao 5 m | `g7uPilotis office`, 4 / 3 / 3 đoạn, pierTnt 2 |
Không tên thật, không chữ, không logo.

## 3. Phương án vẽ (Gemini, P2 — chưa làm)
a. tháp lưới lam + dãy văn phòng mỏng thấp dần (bản dựng hiện tại) · b. tháp kính khung đen + dãy khối căn hộ ban công · c. tháp bê tông "bánh quế" (ô cửa vuông sâu) + dãy cửa hàng 2 tầng có biển trơn.
Mọi PA: tầng trệt T cột trần mặt x+ lộ ở góc mở; dãy O đọc được là "hàng domino" (cùng kiểu, thấp dần).

## 4. Bố cục (toạ độ web, Unity lật z)
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T | −10.5 | 3.5 | 9 × 9 | 64 |
| O1 | −1.0 | −3.0 | 5 × 10 | 30 |
| O2 | 6.0 | −3.0 | 5 × 10 | 26 |
| O3 | 13.0 | −3.0 | 5 × 10 | 22 |
Pad (0, 0) r 19. Khe T–O1 2.5 m, O–O 2 m. Phần chồng z của T lên dãy 3 m (−1…2): ít hơn thì cột x+ z− của T hết bị O1 che nhưng tháp đè dãy lệch hơn.
Khối lượng: T 58 · O1 16 · O2 14 · O3 12 %. Chỉ T đổ (sai hướng) = 56 %.

## 5. Số web (22/12 PREP, `check.js` / `spread.js` / probe `/tmp/cbprobe37/q1.js`)
| Bài | Kết quả |
|---|---|
| đứng yên 8 s | 0 bond, 0 khối chết, drift 0.004 |
| lời giải 3 + 3 T:x+ (1 đợt) | **88.2 %** (T 100, O1 83, O2 89, O3 87) |
| spread 20 (AMP 0.1) / 10 (AMP 0.3) | TB **92.9** min 88.2 / TB 92.3 min 88.2 |
| 2 / 3 / 4 / 5 TNT ở T:x+ | 0 / 0 / 0 / 1.1 % (cột bê tông cần 3 quả, cả hai cột) |
| 2 + 2 T:z+ | 0 % (với pierTnt 2 cũ: T đổ +z ra bãi trống 56 %, dãy 0) |
| 12 TNT dãy O trước, rồi lời giải | 19.7 → **95.6 %** (18 TNT) |
| 4 O1:x− rồi lời giải | 0.5 → 97.1 % |
| khối / bond | 96 khối, 176 bond; far 18.4 (r 19), farT 17.4; occ45 web 4/4 |
Lần thử trước khi chốt: pierTnt 2 → lời giải 4 TNT 93 % (quá dễ cho Thường sau Nghỉ); dãy z 0 → O1 che cột x+ z− của T (occ45 2/4); dãy z −2.5 → vẫn che 1/4 (mắt phối cảnh).

## 6. Chuỗi wow
Đợt 1: 3 + 3 ở hai cột x+ → T nghiêng +x, đè O1 (khe 2.5 m), O1 → O2 → O3 ngã nối nhau trong ~2 s. Đợt 2 (nếu cần): dọn chân O sót.

## 7. Cổng Unity (lượt build)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy |
| 2 | lời giải 3+3 (sau U-203: 1 chồng ×3 mỗi cột) ≥ 10 lượt | ≥ 9/10 thắng, TB ≥ 88 % |
| 3 | 2 + 2 T:x+ | T không đổ (bài học "bê tông cần 3") |
| 4 | khung Plan Phone 1080×1920 | T 64 m + O3 trong x 0.05–0.95, y 0.10–0.90 |
| 5 | chơi mù 10 lượt 3 vai (TESTER.md) | 8–9/10 thắng lần đầu; ghi TNT dùng |
| 6 | ≤ 450 khối, Console sạch | 96 khối |

## 8. Điểm mở
- TNT dùng khi thắng 6/24 (25 %) ngoài dải 70–80 % — như L29 (4/22). Khai: "nhiều bom, phê". Muốn sát dải thì tăng pierTnt O (dọn dãy) chứ không bớt bom.
- Unity đổ ngắn hơn web (L29/L30): nếu O3 sót > 50 % ở ≥ 3/10 lượt → khe O–O 2 → 1.5 m hoặc O3 22 → 24 m.
- Chồng ×3 (U-203: R × 1.45, dmg × 3) có thể gãy cả hai cột x+ bằng **một** chồng nếu cột cách < tầm nổ to (cột tâm–tâm 7 m): đo trên Unity; gãy cả hai → bài học thành "1 chồng ×3 giữa hai cột" (vẫn ổn cho Thường, ghi lại).
- Trang trí dùng lại mặt L21 (T) và L24 (O): chờ PA Gemini để khác L21/L24 (gate 10 chống lặp hình).
