# Màn 27 · Crown Exchange · phiếu (U-83 lô L26–30, làm lại L27 cho bản Unity)

Chặng: **bê tông** + kính decor. Bậc: **Thường (N)**. Slot: 27.
Thay `L27.json` "Tock Yard" (web cũ, N, 8 TNT < 15, cao 24.3 m, bot 60 % < dải).
Không thẻ mới, không cơ chế mới, không toà xanh (L26 vừa dùng; nghỉ toà xanh 1 màn). Kết cấu: catalog U-99 **#08 khối phụ to trước mặt vs lõi nhỏ** + **#11 mái nặng lệch tâm** (gợi ý L27 trong ma trận U-99 §3).
Dải N (RULES §2): bot thường thắng lần đầu **80–90 %**; TNT dùng khi thắng 70–80 %. Luật L3+: 10/10 thắng, TB ≥ 90 %.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **The heavy top pulls. Blast under it.** |
| Cảm giác | "Toà giao dịch bê tông 64 m, đỉnh có khối vương miện đua hẳn sang một bên. Phá đúng chân dưới phía nặng, cả toà gập xuống quét sạch sảnh kính rộng phía trước." |
| Khoảnh khắc "phê" | khối vương miện lệch kéo thân tháp gập nhanh, đập dọc sảnh kính dài → kính vỡ thành dải |
| Lần thử đầu thất bại vì | rải bom vào sảnh kính rộng trước mặt (chiếm nửa màn hình nhưng chỉ ~25 % khối lượng) → sảnh sập, tháp đứng; hoặc đánh chân phía nhẹ → tháp nghiêng rồi bị vương miện kéo ngược, đứng chênh vênh |
| Bom | **24 TNT**. Lời giải mẫu 17–19 (~75 %) |
| Mới | không |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | toà giao dịch/ngân hàng hiện đại: thân bê tông lưới cửa sổ vuông, đỉnh là khối "vương miện" mái đua đặc nặng lệch về một phía (kiểu toà có tầng đỉnh đua ra như cần cẩu), sảnh kính rộng thấp bao chân. Không tên thật |
| Dáng từ xa | thân bê tông xám ấm 54 m, khối vương miện 10 m đua ra 5 m về phía +x; sảnh kính 1 tầng rộng chạy dọc mặt +x; quảng trường lát đá |
| 3 chi tiết | 1. khối vương miện đua lệch (đọc "nặng bên này") có dải cửa đứng · 2. lưới cửa sổ vuông đều mặt thân · 3. sảnh kính mái phẳng có cột mảnh nhịp đều |
| Chiều cao | tháp X **64 m** (54 + 10 vương miện); sảnh kính G 12 m; nhà phụ A 16 m |
| Vật liệu | X bê tông, 4 cột góc pierTnt 2 ở tầng trệt mở; vương miện bê tông đặc (khối lượng thật, không decor) lệch +x; G khung bê tông nhẹ + kính decor `brittle`; A bê tông `stiff-tip` pierTnt 2 |

## 3. Phương án vẽ (Gemini, P2)
a. toà giao dịch vương miện đua lệch + sảnh kính (đề xuất) · b. toà báo chí có tầng đỉnh đua hai bậc lệch + nhà in thấp · c. khách sạn tháp có bể bơi treo đua một phía + sảnh hội nghị.
Mọi PA: phần đua **phải nhìn thấy rõ lệch về một phía** ở góc 45° (bóng đổ dưới phần đua đậm, U-99 #11 phần Gemini); sảnh kính rộng nhưng thấp, rõ là "nhẹ".

## 4. Bố cục
Đổ **+x → G + A** (mặt x+ lộ). Vương miện lệch +x: đánh chân x+ → gập +x nhanh, xa. Đánh chân x− (mặt khuất, phải xoay) → tháp nghiêng −x rồi bị vương miện ghì, đứng 40–60 %.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| X tháp giao dịch | −8 | 0 | 9 (x) × 10 (z) m (vương miện 14 × 10, đua +x 5 m) | 64 m |
| G sảnh kính | 6 | 0 | 14 (x) × 9 (z) m, khe X–G 2.5 m (vương miện đua phía trên G) | 12 m |
| A nhà phụ | 10 | 11 | 8 × 8 m | 16 m |
Pad (0, 3), r 19. Khối lượng ước X 58 · G 24 · A 18 % (lõi ≥ 55 % theo #08). Bỏ sót A → ~82 % (thua sát).
Mặt z+ của X: đánh 2 cột z+ → đổ +z vào khoảng trống (A lệch +x), ~60–65 % (không < 50 %).

## 5. Kết cấu (bài học)
- X: 4 cột pierTnt 2, BaseRule n 2. Vương miện lệch dồn trọng tâm về +x → **4 TNT ở 2 cột x+** đủ; 2 cột x− cần 3/cột (6) và không đổ dứt khoát (vương miện kéo ngược) — đo Unity bằng `mass` thật của khối vương miện, không chỉnh luật.
- G: X đè dọc ≥ 85 %. A: X đè mép (~40 %), còn lại **2 cột × 2 = 4** đợt 2.
- Rải 24 TNT vào G + chân X mặt trước 1 đợt: G sập, X còn đứng hoặc nghiêng → < 85 %.
- Đường đúng: 4 (X) + 4 (A) + 4–6 dọn → 12–14 + thử 3–5 → 17–19 / 24.
- Sàn tầng 1 ngay trên cột X dày (bê tông lõi), không để TNT ở chân sảnh G "rải qua đầu cột" (curve-review §4.3).

## 6. Chuỗi wow (lời giải mẫu, 2 đợt)
Đợt 1: 2 TNT × 2 cột x+ của X → X gập +x, vương miện đập giữa sảnh G, kính vỡ dải dài, A mất góc. Đợt 2: 2 cột A + dọn. ≥ 90 %.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy (vương miện lệch không tự kéo đổ: kiểm kỹ) |
| 2 | lời giải mẫu ≥ 10 lượt P+B | 10/10 thắng, TB ≥ 90 % |
| 3 | bài "phía nhẹ" 3 TNT × 2 cột x− ≥ 5 | X không đổ hẳn về −x ≥ 4/5 (đứng hoặc ngả ngược) |
| 4 | rải 24 TNT G + mặt trước 1 đợt | < 85 % |
| 5 | bot thường ≥ 10 (BotBench mù 3 hồ sơ U-97) | 80–90 % thắng lần đầu |
| 6 | TNT dùng khi thắng | 70–80 % |
| 7 | khung Plan Phone 1080×1920 | X 64 m + vương miện + G + A trong x 0.05–0.95, y 0.10–0.90 |
| 8 | bãi / occ45 / perf | ≤ 450 khối |
| 9 | phê | X gập nguyên khối 10/10, sảnh kính vỡ dải |

## 8. Điểm mở
- PhysX: vương miện đua 5 m có thể làm X tự nghiêng khi đứng yên (cổng 1). Nếu có: giảm đua 5 → 3.5 m, không thêm giằng ẩn.
- Bài 3 có thể vẫn đổ −x trên Unity (trụ gãy → trọng tâm vẫn rơi): chấp nhận nếu bot thường trong dải; ghi số, không cố ép.
- Bot thường > 90 % (dễ quá vì 2 cột x+ lộ ngay): dời G sang che bớt chân x+ ở `q0` là đổi bài học → không làm; thay bằng pierTnt 3 ở X.
