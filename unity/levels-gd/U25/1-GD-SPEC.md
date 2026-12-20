# Màn 25 · Tram Depot · phiếu (U-83 lô L21–25, làm lại L25 cho bản Unity)

Chặng: **bê tông** + gạch. Bậc: **Dạy thùng đỏ** (mở ở 25, RULES §5 LICH-V2; `Economy.Intros` `barrels` at 25, `mode = "noForce"`, thẻ `UI/card-barrels.png` đã có). Màn nghỉ sau Hard L24. Slot: 25.
Giữ ý tưởng `L25.json` "Tram Depot" (web cũ, duy nhất lô đạt ≥ 60 m: 66.6 m, 21 TNT, 4 tank, bãi FAIL +1.0 m) → dựng lại bằng `g7u*` trên đất, đủ cổng.
Kết cấu: catalog U-99 **#09 thùng đỏ kẹp trong lõi** ở mức dạy (thùng đặt lộ, sát cột).
Dải Dạy: bot thường thắng lần đầu **80–90 %**; TNT dùng khi thắng 70–80 % (miễn như L21 nếu thùng làm phần lớn việc — báo số). Luật L3+: 10/10 thắng, TB ≥ 90 %.

## 0. Điều kiện trước khi dựng (Claude)
Web: thùng (`key "tank"`) bị nổ thì vỡ và nổ thứ cấp (`pipeline7/base-1811.html:14864`, Sky Saucer "Barrels blast for free"). **Unity `Sim.Blast` / `Damage` chưa có nhánh `tank` nổ thứ cấp** (chỉ có hình trụ `Sim.cs:303`, Fx `MatClass.Tank`). Trước khi đo L25 phải port đúng hành vi web (không phải tính năng mới: đã có ở web + thẻ intro). Nếu cần quyết định số (bán kính / lực thùng) khác web → NEEDS_REVIEW, không tự đặt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Red drums blow big. Put one TNT by them.** (thẻ "New: Barrels" hiện trước màn) |
| Cảm giác | "Xưởng tàu điện cũ: tháp nước-văn phòng bê tông 62 m, dưới chân xếp thùng đỏ. Một quả cạnh thùng là cả cụm nổ ầm, chân tháp gãy sạch." |
| Khoảnh khắc "phê" | chuỗi 4 thùng nổ nối nhau (0.15 s mỗi thùng), quả cầu lửa đỏ to hơn TNT, tháp ngả đè mái răng cưa xưởng |
| Lần thử đầu thất bại vì | đặt TNT ở cột xa thùng như các màn bê tông trước (2/cột) → vẫn đổ được nhưng tốn bom; người thử 1 quả cạnh thùng thấy nổ to → tự phát hiện (không ép, `noForce`) |
| Bom | **22 TNT**. Lời giải mẫu có thùng 8–10; không dùng thùng 14–16 (vẫn thắng: màn dạy, không ép) |
| Mới | thùng đỏ (thẻ) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | xưởng tàu điện đầu thế kỷ 20: nhà xưởng gạch mái răng cưa (shed) dài + tháp văn phòng/đồng hồ bê tông cao kiểu công nghiệp + mái che sân ray. Không tên thật |
| Dáng từ xa | tháp bê tông 62 m có đồng hồ mặt trơn và bể nước vuông trên đỉnh; xưởng gạch dài mái răng cưa đỏ sẫm; cụm thùng đỏ đai vàng ở chân tháp nổi bật |
| 3 chi tiết | 1. mái răng cưa kính xưởng · 2. tháp đồng hồ + bể nước vuông đỉnh · 3. thùng đỏ đai vàng to (`r ≥ 1.1 m, h ≥ 2.4 m`, U-83 art plan) xếp cụm 2–3 sát chân cột |
| Chiều cao | tháp D **62 m**; xưởng Y 16 m; nhà ray R 15 m |
| Vật liệu | D bê tông cột góc pierTnt 2; Y gạch + gỗ mái `weak-tip`; R bê tông + gạch; thùng `tank` (giữ màu `#ff3b30` để shader `isBarrel` chạy) |

## 3. Phương án vẽ (Gemini, P2)
a. tháp đồng hồ + bể nước trên xưởng tàu mái răng cưa (đề xuất) · b. tháp silo văn phòng + kho xe buýt mái vòm · c. tháp trạm điện + xưởng sửa chữa ray.
Mọi PA: thùng đỏ đọc được ngay ở 393 px, đặt lộ ở mặt mở màn, không giấu.

## 4. Bố cục
Đổ **+x → Y** (mặt x+ lộ). Thùng: 2 cụm × 2 thùng sát 2 cột góc x+ của D (khe thùng–cột 0.5–1 m).
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| D tháp đồng hồ | −8 | 0 | 9 × 9 m | 62 m |
| Y xưởng răng cưa | 7 | −2 | 12 (x) × 16 (z) m | 16 m |
| R nhà ray | −6 | 12 | 12 × 6 m | 15 m |
Pad (0, 2), r 19. Khối lượng ước D 50 · Y 32 · R 18 %. R ở +z, ngoài vùng đổ D: cần 4–6 TNT riêng (hoặc 1 cụm thùng thứ ba 2 thùng ở chân R).

## 5. Kết cấu (bài học)
- D: cột góc x+ bê tông pierTnt 2 (như L21: 2 TNT/cột). 1 TNT cạnh cụm thùng → 2 thùng nổ → đủ gãy cột (đo Unity). 2 cột x+ → **2 TNT có thùng** thay vì 4.
- Y: D đè ≥ 80 %; sót 2–4 TNT.
- R: cụm thùng thứ ba (2 thùng) chân R mặt z+ → 1 TNT; không dùng thùng 4–6.
- Đường có thùng: 2 + 1 + 3–4 dọn = 6–8 (+ thử 1–2) → 8–10 / 22 (36–45 %; màn dạy — báo số, Lead quyết như L21 §5).

## 6. Chuỗi wow (lời giải mẫu, 1–2 đợt)
Đợt 1: 1 TNT mỗi cụm thùng D (2) + 1 cụm R → 6 thùng nổ nối nhau, D đổ +x nát Y, R khuỵu. Đợt 2: dọn sót. ≥ 90 %.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 0 | thùng nổ thứ cấp đúng web (§0) | 1 TNT cạnh thùng → thùng nổ trong ≤ 0.3 s; thùng nổ kích thùng kề |
| 1 | đứng yên 8 s | 0 bond gãy, 0 thùng tự nổ |
| 2 | lời giải mẫu ≥ 10 lượt P+B | 10/10 thắng, TB ≥ 90 % |
| 3 | không dùng thùng (2 TNT/cột) ≥ 5 lượt | vẫn thắng (màn dạy, `noForce`) |
| 4 | bot thường ≥ 10 | 80–90 % thắng lần đầu |
| 5 | TNT dùng khi thắng | báo số (dự kiến 36–70 %) |
| 6 | khung Plan Phone 1080×1920 | D 62 m + Y + R + mọi thùng trong x 0.05–0.95, y 0.10–0.90 |
| 7 | bãi / occ45 / perf | ≤ 450 khối |
| 8 | phê | chuỗi thùng nổ đỏ to rõ hơn TNT (Fx `MatClass.Tank`), D đổ nguyên khối 10/10 |

## 8. Điểm mở
- §0 là việc gameplay Claude (Sim) chạy trước khi đo; nếu port lớn (> 40 phút) tách dòng QUEUE riêng.
- Thùng làm màn quá dễ (bot thường > 90 %): bớt 1 cụm (R không có thùng) trước khi đổi kho.
- Thẻ "New: Barrels" `Overlays.cs:1063` "Blast one to trigger a chain boom!" là gợi ý trước bài học — kiểm với luật "để người chơi tự khám phá" (Khai 18/12); như thẻ Brick đã bỏ câu gợi ý → đề xuất Lead/Gemini bỏ câu.
