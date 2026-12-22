# Màn 38 · Braced Tower · phiếu (U-200 lô L37–45)

Chặng: **bê tông + thép** (khu 4, L31–40). Bậc: **Khó (H)** — sau L37 Thường, trước L39 Nghỉ (Block Party). Slot: 38.
Kết cấu: catalog U-99 **#10 khung giằng thép** + **#01 trụ cứng dồn bom**. Không toà xanh, không thùng, không cơ chế mới.
Bài học RULES 4.1c: **L6 dồn bom vào chỗ cứng** (L37 là L2 quét → không trùng bài liền kề).
Dải Khó: thắng lần đầu **30–50 %**, phần lớn lần thua là thua sát.

**Trạng thái (22/12 PREP 148):** dựng gameplay trên web + `L38.json` đã xuất, **chưa có 2-ART.md** (P2/P3 cổng 0 chưa đạt). Gemini vẽ 3 PA (§3);
builder đổi trang trí theo PA chọn, giữ khối vật lý.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Steel holds. Pile your TNT on the concrete.** |
| Cảm giác | "Tháp kính 66 m giằng thép chữ X ba mặt. Đánh vào thép chỉ nghe keng. Mặt trước chỉ có một trụ bê tông to — dồn cả chồng bom vào đó, tháp đổ sập lên khối giao dịch phía trước." |
| Ấn tượng | một chồng ×4 ở một trụ → tháp 66 m đổ úp lên H; rồi khách sạn K ngã theo (hoặc ngã ngang lên H) |
| Lần thử đầu thất bại vì | rải bom 1–2 quả nhiều chỗ: thép không gãy, trụ bê tông chỉ sứt (3 quả vẫn đứng); hoặc dồn 8 quả vào khung thép → tháp đổ ngược ra sau, H còn đứng (thấy rõ sai hướng) |
| Công trình | tháp văn phòng kính khung thép giằng chữ X lộ ngoài (kiểu tháp giằng thập niên 70, chỉ lấy cảm hứng) + khối giao dịch thấp cửa băng + khách sạn ban công |
| Bố cục | hình chữ L: T ở x−, H thấp ngay trước mặt x+ của T trên cùng trục (hướng đổ), K tách riêng phía z− (cần bom riêng) |
| Cơ chế | có sẵn: vật lý thuần ở T (không base rule; tầng trệt chủ yếu thép), `stiff-tip` + `pierTnt 2` ở H/K; chồng TNT cùng chỗ (U-203) |
| Bom | **26 TNT**, 3 đợt. Lời giải 8: 4 (một chồng) ở trụ bê tông T + 2 + 2 ở hai cột x+ của K |
| Cần kiểm tra | Unity: một chồng ×4 (U-203: dmg ×4, R ×1.6) gãy trụ; ×3 không gãy; thép 1 m cần ~8 quả; khung Plan T 66 m + K |
| Tester kiểm thêm | rải bom khắp tầng trệt (không dồn) → 0 %; dồn vào thép → đổ sai hướng, đợt 2 vẫn còn đường thắng (H + K) |

## 2. Kiến trúc
| Toà | Dáng | Kích thước | Kết cấu (khối) |
|---|---|---|---|
| T tháp giằng | kính xanh đậm 4 ô mỗi mặt, gờ sàn sáng mỗi ~3.6 m, giằng thép chữ X mỗi đoạn trên x− / z+ / z−, cột góc thép; mặt x+ lam bê tông dọc (mặt "mềm"); mái phòng máy + cột ăng-ten đèn đỏ | 10 × 10 m, **66 m**, tầng trệt 8 m | `g7uBraced`: x− = **1 khối thép** 1 × 7 × 10 m (cột góc, giằng X, đai đinh tán là trang trí; hp = 8 TNT), x+ = **1 trụ bê tông 2.6 m** giữa mặt (hp = 4 TNT, vạch cốp pha), góc x+ công-xôn; sàn chuyển hp ×4; 8 đoạn lõi 2 × 2 (chp 8) |
| H khối giao dịch | cửa băng ngang (bộ mặt L29 `P.band`) | 8 × 8 m, **26 m**, cột 1.2 m cao 5 m | `g7uPilotis band`, 3 đoạn, pierTnt 2 |
| K khách sạn | ban công liền (bộ mặt L22 `P.bal`), khung biển trống | 7 × 6 m, **32 m** | `g7uPilotis bal`, 4 đoạn, pierTnt 2 |
Không tên thật, không chữ, không logo.

## 3. Phương án vẽ (Gemini, P2 — chưa làm)
a. tháp kính giằng X thép lộ ngoài + trụ bê tông cốp pha (bản dựng hiện tại) · b. tháp khung thép đen "lưới mắt cáo" (diagrid) ba mặt, mặt trước bê tông trơn · c. tháp thép đỏ sẫm kiểu nhà kho chuyển đổi, giằng chữ K.
Mọi PA: thép đọc ngay là "thép" (xám xanh, đinh tán, keng), trụ bê tông x+ thấy rõ to và đơn độc ở góc mở; H thấp không che trụ ở góc 45°.
Trang trí H / K đang mượn mặt L29 / L22 (gate 10 chống lặp hình): PA phải đổi.

## 4. Bố cục (toạ độ web, Unity lật z)
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T | −9.0 | 3.0 | 10 × 10 | 66 |
| H | 5.5 | 3.0 | 8 × 8 | 26 |
| K | 6.0 | −11.0 | 7 × 6 | 32 |
Pad (0, 0) r 19. Khe T–H 5.5 m (mặt x+ T ở −4, H từ 1.5). H hz 4 (không 5): với hz 5 và x 4.5, H che trụ ở góc web 45° (occ45 2/3).
Khối lượng (t): T 2942 · H 610 · K 521 → T 72 %. Chỉ T đổ (đè H) = 72 %; cần K mới qua 85 %.

## 5. Số web (22/12 PREP 148, `check.js` / `spread.js` / `blind.js` / probe `/tmp/cbprobe38/q1b.js`)
| Bài | Kết quả |
|---|---|
| đứng yên 8 s | 0 bond, 0 khối chết, drift 0.007 |
| lời giải 4 trụ + 2 + 2 K:x+ (1 đợt) | **99.4 %** (T 100, H 91, K 94) |
| spread 20 (AMP 0.1) | TB **98.2** min 86.8 |
| 3 / 4 TNT ở trụ T | 0 / **72.1 %** (T đổ +x, H 91 %) |
| 4 / 6 / 8 TNT ở khung thép x− | 0 / 0 / 61.7 % (T đổ −x, H 0) |
| 2 + 2 + 2 + 2 rải 4 mặt T | 0 % |
| 3 ở z+ T (cột góc thép) | 0 % |
| K: 2 ở một cột / 1 + 1 / 2 + 2 z+ | 0.2 / 0 / 13.2 % (K ngã +z lên H: đường thứ hai hạ H) |
| trụ trước, rồi K 2 + 2 (2 đợt) | 72.1 → 98.9 % |
| bot mù web 4 lượt (moi / thuong / gioi) | 0/4 · 4/4 (26 TNT, đợt 3) · 4/4 (22 TNT, đợt 2); không ai thắng đợt 1 |
| khối / bond | 76 khối, 140 bond, 763 decor; far 17.9 (r 19), farT 16.9; occ45 web 1/1, unity-old 1/1 |
Lần thử trước khi chốt: x− = 2 cột thép + 1 tấm thép → 3 TNT ở một cột thép đẩy văng cột khỏi bond, T đổ −x (59.5 %): gộp thành 1 khối thép. Thép web `armor 0.25`
(2 quả gãy 1 m³ thép, không miễn nhiễm — RULES) → hp khung đặt theo 8 TNT (`ftnt`).

## 6. Chuỗi wow
Đợt 1 (đúng): chồng ×4 ở trụ → trụ vỡ, tháp treo trên khung thép một nhịp rồi gãy bond, ngã +x úp lên H (H vỡ 91 %). Đợt 2: 2 + 2 ở K → K ngã.

## 7. Cổng Unity (lượt build)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy (T đứng trên 1 trụ + 1 khối thép: xem trụ có bị nghiền không) |
| 2 | 1 chồng ×3 ở trụ / 1 chồng ×4 | ×3 không đổ T; ×4 đổ +x lên H |
| 3 | lời giải (×4 trụ + 2 + 2 K) ≥ 10 lượt | ≥ 9/10 thắng, TB ≥ 88 % |
| 4 | 4 / 8 TNT khung thép | 4: 0 %; 8: T đổ −x, không thắng đợt 1 |
| 5 | khung Plan Phone 1080×1920 | T 66 m + K trong x 0.05–0.95, y 0.10–0.90 (tràn → hạ T 66 → 62 m trước) |
| 6 | chơi mù 10 lượt 3 vai (TESTER.md) | thắng lần đầu 3–5/10; thua phần lớn sát (70–84 %) |
| 7 | ≤ 450 khối, Console sạch | 76 khối |

## 8. Điểm mở
- Lời giải 8/26 TNT (31 %), ngoài dải Khó ~90 % — như L37; Khai: "nhiều bom, phê", khó bằng kết cấu. Muốn sát dải thì K pierTnt 2 → 3 hoặc thêm lớp, không bớt bom.
- Bot mù web: `moi` 0/4 (rải đều, không dồn) — đúng bài học nhưng có thể quá khó cho người mới; Unity + tester quyết. Quá khó → trụ 4 → 3 quả (`ptnt`), quá dễ → 5.
- Unity: chồng ×4 = 1 vụ `Sim.Blast(…, 4)` dmg ×4 (≥ 3.6 per cần) → gãy; ×3 dmg ×3 < 3.6 → không gãy (đúng ý). Khung thép hp 8 TNT: chồng trần 6 → **một** chồng không gãy nổi khung, hai chồng ×4 thì gãy.
- `Sim.MatK` (booster) coi thép = 0: Ball/Strike không phá khung thép — hợp bài.

## 9. Bản v2 (PREP 150, 23/12) — sau lượt build 00:30 "quá dễ" (mù Unity 11/12, T đổ +x quét cả H lẫn K)
| Đổi | Cũ → mới | Lý do |
|---|---|---|
| K | (6, −11) → (5, −12) sau khi dời cả cảnh; khe K–dải đổ của T **6 → 11.5 m** | T đổ +x không còn với tới K: K phải có bom riêng |
| Cả cảnh | dời (+2, +4.5): T (−7, 7.5), H (7.5, 7.5), K (5, −12); pad (0, 0) r 18 | mọi khối tính điểm ≤ 17.7 m tính từ gốc (`check.js` farT 17.3) |
| Khung thép | `ftnt` 8 → **11** | Unity: 8 TNT ở khung làm T ngả +x và thắng 2/3 |
| Tầng trệt H / K | 4 cột trần → **tường + mặt kính cửa hàng** (`P.gwall`, trang trí trên cột như L5/L24; H kính z+ và x+, K kính z+) | U-211 (Khai 22/12); m6gate: H/K không còn là cột trần |
| ftip / dud | → "Steel holds. Pile TNT on concrete." / "Steel holds. Find what breaks!" | ≤ 6 từ (U-213/U-216) |

Số web v2 (`/tmp/game-u38e.html`): đứng yên 0 bond, trôi 0.007 m; lời giải **98.2 %** (T 100, H 91, K 94); spread 20 TB 98.0 min 86.8; trụ ×3 = 0, ×4 = **72.1** (T + H, K đứng → thua đợt 1); thép 4/6/8/10 = 0, 11 = 61.7 (đổ −x); rải 2 ở mỗi mặt T = 0; K:z+ 2 + 2 = 15.2 (K ngã lên H); trụ rồi K = 72.1 → 99.4. Bot mù web 4/vai: moi 0/4, thuong 4/4 (26 TNT, không thắng đợt 1), gioi 4/4 (22 TNT, đợt 1: 0). m6gate L38: không cột trần, 0 khối rời/treo, lệch 0.62, chữ ok.
