# Màn 6 · Leaning Bell · phiếu (U-62 / U-76, làm lại L6 cho bản Unity)

Chặng: gỗ + gạch (gạch mở ở 4). Bậc: **Thường (N)**. Slot: 6. Thay `L06.json` "Seaside Pier".
Luật áp dụng: Khai 18/12 14:4x (U-76) — **toà đặt thẳng trên đất, vật liệu chắc, nhiều bom (≥ 15)**; không bài học chân. Dải đo theo RULES §2 bậc N
(bot thường 80–90 % thắng lần đầu, TNT dùng 70–80 %; U-71 insight 1: chặng 1 cho dư hơn, chấp nhận 65–78 %). Nhiều đợt (đặt – BLAST – đặt tiếp) là bình thường.
Phiếu: Claude 18/12 PREP → Gemini 3 PA bản vẽ (U-65, luật P2) → dựng (builder `g7u.js`) → Unity ≥ 10 lượt.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Drop the tall tower onto the row.** (bài "Quét / đổ chùm", LESSONS-6-10 L2; giữ bài cũ của màn 6) |
| Cảm giác | "Một tháp chuông gạch vốn đã hơi nghiêng đứng đầu dãy phố. Phá chân phía nghiêng, tháp đổ dọc phố, đè sập cả dãy nhà như domino." |
| Khoảnh khắc "phê" | tháp 45 m ngã chậm, phòng chuông nặng đập xuống mái nhà thứ nhất, từng nhà sập nối nhau trong ~2 s, bụi gạch đỏ phủ dãy phố |
| Lần thử đầu thất bại vì | rải bom đều mọi nhà: từng nhà sụp tại chỗ, tháp còn đứng (gạch dày, 1–2 quả chỉ sứt chân) → còn ~55–70 %; hoặc phá tháp ngả ra ngoài dãy |
| Bom | **20 TNT** (U-71 insight 2: L6–10 đi ngang/tăng nhẹ sau L5 = 22 kho). Lời giải mẫu 14–15 TNT |
| Dải thắng lần đầu | N: 80–90 %; TNT dùng khi thắng 65–80 % |
| Mới trong màn này | không (gạch luyện tiếp sau L4, insight 3) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng (không sao chép) | tháp chuông tròn nhiều vòng cột đá nghiêng nổi tiếng ở Ý (LANDMARKS #3), đặt đầu một dãy phố buôn gạch đỏ ven kênh. Không tên thật, không chép tỷ lệ |
| Phong cách | Romanesque: thân tròn 6 tầng vòng cột (hàng vòm nhỏ), tầng chuông nhỏ hơn trên đỉnh; dãy phố gạch 3–4 tầng mái dốc, cửa hiệu tầng trệt có mái hiên |
| Dáng nhìn từ xa | một trụ tròn trắng ngà nghiêng nhẹ (~4°) về phía dãy phố, dãy nhà đỏ thấp dần chạy chéo qua khung hình |
| 3 chi tiết đặc trưng | 1. vòng cột vòm mỗi tầng (decor bám thân) · 2. tầng chuông nhỏ + chuông đồng nặng trên đỉnh · 3. dãy phố gạch mái ngói đỏ, mái hiên sọc cửa hiệu |
| Chiều cao | tháp A **45 m** (đế đá 4 m + 6 tầng × 6 m + tầng chuông 5 m); dãy phố B–E 18 / 17 / 16 / 15 m (thấp dần theo hướng đổ) |
| Vật liệu | tháp: thân gạch (`bk`, phủ màu đá ngà), sàn gỗ trong; phòng chuông nặng (gạch + khối chuông). Dãy phố: tường gạch `bk`, sàn/mái gỗ |
| Toà phụ (vai) | B–E: dãy cần đổ chùm (vai "dãy"); không thùng đỏ, không toà xanh, không `hit7`/`drop7` |
| Khác màn kề | L5: kho + 4 silo vành cung. L7: dãy xưởng ống khói chữ V. U6 = 1 tháp cao + 1 dãy thẳng, đổ một hướng |

## 3. Phương án vẽ (Gemini vẽ 3 PA, chấm P2; Claude gợi ý)
| PA | Mô tả | Ghi chú |
|---|---|---|
| a | tháp tròn nghiêng nhiều vòng cột (LANDMARKS #3) + dãy phố gạch 4 nhà | đề xuất; landmark dễ nhận |
| b | tháp đồng hồ gạch vuông (LANDMARKS #1) + dãy phố | dễ dựng hơn, nhưng gần L3 Clock House → trừ điểm "khác màn kề" |
| c | tháp nước gạch bát giác của xưởng + dãy kho cảng | không landmark, công nghiệp |

## 4. Bố cục và toạ độ (camera 45° web +X+Z; kiểm `occ45.py` + khung Plan)
Dãy phố chạy **vuông góc với tia nhìn 45°** (dọc hướng (1, 0, −1)/√2) để mọi nhà lộ mặt trước, không nhà nào đứng sau nhà khác trên tia nhìn.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| A tháp | −10.5 | 8.5 | tròn Ø 9 m (ván hộp 16 cạnh, như silo L5) | 45 m |
| B | −4.5 | 2.5 | 7 × 9 m (dài theo hướng dãy) | 18 m |
| C | 1.5 | −3.5 | 7 × 9 m | 17 m |
| D | 7.5 | −9.5 | 7 × 9 m | 16 m |
| E | 13.0 | −15.0 | 6 × 8 m | 15 m |
Khe giữa các nhà 1.0–1.5 m (đổ chùm cần chạm nhau), khe tháp–B 2.5 m. Pad tâm (1, −3), r 22 (≤ 22, Gemini R&D: bãi gọn để toà to trên 393 px).
Dãy dài ≈ 33 m chéo khung: nếu khung Plan tràn x 0.05–0.95, rút còn 3 nhà (bỏ E) hoặc giảm khe — **khung là cổng FAIL**, đo trước khi gửi chấm.
Thân: A ≈ 140, mỗi nhà ≈ 50 → ≈ 340 (≤ 450).

## 5. Kết cấu theo bài học
- Tháp A đứng trên đất (đế đá anchor). Thân tròn ghép ván gạch 16 cạnh × 6 tầng, mỗi tầng là **khối rời theo tầng** (DIFFICULTY-MECHANICS #1) để khi đổ gãy thành 3–4 khúc lớn.
  Nghiêng sẵn 4° về phía B (decor + trọng tâm lệch): phá 3–4 ván chân phía B (cung 90°) → đổ về B. Phá phía ngược → đổ ra ngoài bãi (sai hướng).
- Gạch Unity (U-53): tầm giết 2.5 m từ mặt khối → cung chân phía B cần 4–6 TNT xếp quanh chân. hp `u70` chỉnh để 2 quả không đủ, 4 quả đủ.
- Dãy B–E: nhà gạch trên đất (`ground`), tường bond vừa; một mình mỗi nhà cần 3–4 TNT; bị tháp/nhà bên đè thì sập không cần bom.
- Phòng chuông nặng (density cao) để cú đập đủ lực sập B, B đổ nghiêng sang C… (mái gỗ nhẹ, tường gạch nặng nghiêng là thứ đẩy nhà sau).

## 6. Khoảnh khắc nhận ra
1. Rải bom đều: nhà sụp tại chỗ, tháp còn → "tháp là quân domino đầu".
2. Phá tháp ngả ra ngoài: tháp nằm ngoài, dãy nguyên → "phá chân phía nghiêng".
3. Đúng hướng: một cú cả dãy — nhớ L4 "đổ vào chỗ khó".

## 7. Chuỗi wow (lời giải mẫu, đặt – BLAST – đặt tiếp được phép)
1. 5 TNT cung chân tháp phía B + 2 TNT chân nhà B phía C (7). BLAST: tháp đổ đè B, B ngả sang C, C sụp nửa.
2. Đợt 2 (nếu < 85 %): 4–6 TNT vào D/E còn đứng. Kho 20 dư 5–7 cho người chơi rải.
Mục tiêu Unity: lời giải 1 đợt ≥ 90 % ở ≥ 7/10 lượt; 10/10 thắng trong số đợt cho phép; TB ≥ 90 %.

## 8. Tester / cổng (RULES §9, đo trên Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s ở Plan | 0 bond gãy |
| 2 | 1 TNT vào tháp | tháp không đổ |
| 3 | 3 quả tốt nhất | < 50 % |
| 4 | rải đều 20 TNT mỗi nhà, không chạm tháp | < 85 % (thua sát) |
| 5 | lời giải mẫu ≥ 10 lượt | 10/10 thắng (≤ waves), TB ≥ 90 % |
| 6 | bot thường lần đầu (U-57, ≥ 10) | 80–90 % thắng, TNT dùng 65–80 % |
| 7 | khung Plan 1080×1920 | toà + khối tính điểm trong x 0.05–0.95, y 0.10–0.90 |
| 8 | occ45 | chân phía B của tháp và mặt trước B–E lộ 100 % |
| 9 | perf | ≤ 450 khối, `sim.stepMsAvg` < 2 ms |
| 10 | phê | sập lớn ≥ 50 % trong 3 s sau BLAST, dây chuyền tháp → ≥ 2 nhà |

## 9. Điểm mở
- Thân tròn: builder có `wsSilo` (ván hộp quanh vòng, L5) → dùng lại cho tháp; vòng cột vòm là decor.
- Nghiêng sẵn: nếu PhysX làm tháp tự đổ lúc đứng yên, bỏ nghiêng vật lý, chỉ nghiêng hình (decor) + chân phía B mảnh hơn.
