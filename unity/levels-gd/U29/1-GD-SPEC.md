# Màn 29 · Car Park Tower · phiếu (U-83 lô L26–30, làm lại L29 cho bản Unity)

Chặng: **bê tông**. Bậc: **Nghỉ (R)** (sau Khó L28, trước Boss L30; ngắn, phê, ≥ 70 % đợt 1). Slot: 29.
Giữ ý tưởng `L29.json` "Car Park" (web cũ, R, 21 TNT, cao 28.4 m, 468 khối > 450, bãi FAIL +0.5 m) → dựng lại bằng `g7u*` trên đất, tháp cao ≥ 60 m, ≤ 450 khối.
Không thẻ mới, không cơ chế mới, không toà xanh, không thùng. Kết cấu: catalog U-99 **#08 lõi đổ quét khối phụ** ở mức nhẹ (không bẫy): một cú đổ lớn, sàn nhà xe xếp chồng sập như bánh kếp.
Dải Nghỉ (RULES §2): bot thường thắng lần đầu **80–90 %**; TNT dùng khi thắng 70–80 %. Luật L3+: 10/10 thắng, TB ≥ 90 %; màn nghỉ ≥ 70 % lượt thắng ngay đợt 1.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Tip the tower onto the car park. Watch it pancake.** |
| Cảm giác | "Tháp văn phòng bê tông 60 m đứng sát toà nhà xe 6 tầng hở. Hạ chân một mặt, tháp đổ dọc nhà xe, sàn nối sàn sập thành chồng." |
| Khoảnh khắc "phê" | 6 sàn nhà xe sập nối nhau từ đầu tới cuối (0.2 s mỗi sàn), xe đồ chơi trên sàn văng (decor có vật lý nhẹ) |
| Lần thử đầu thất bại vì | hiếm: màn nghỉ. Đánh nhà xe trước (nhìn to) → sàn sập nhưng tháp đứng, vẫn thắng đợt 2 |
| Bom | **22 TNT**. Lời giải mẫu 15–17 (~70–75 %) |
| Mới | không |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | khu văn phòng hiện đại thập niên 70: tháp bê tông có dải cửa ngang băng dài + toà nhà xe nhiều tầng hở mặt, đường dốc xoắn ở đầu hồi. Không tên thật |
| Dáng từ xa | tháp bê tông xám 60 m, dải cửa ngang tối xen dải bê tông sáng, mái có tháp kỹ thuật; nhà xe 6 sàn mỏng hở, cột tròn, đường dốc xoắn tròn ở đầu xa; vài xe đồ chơi màu trên sàn |
| 3 chi tiết | 1. dải cửa ngang băng dài · 2. đường dốc xoắn tròn đầu nhà xe · 3. sàn hở thấy xe màu |
| Chiều cao | tháp O **60 m**; nhà xe C 18 m (6 sàn × 3 m); ki-ốt vé V 6 m |
| Vật liệu | O bê tông 4 cột góc pierTnt 2, tầng trệt mở; C bê tông sàn mỏng trên cột tròn `weak-tip` (sàn rời theo tầng); xe decor nhẹ có vật lý (khối lượng nhỏ, tính điểm ≤ 3 %) |

## 3. Phương án vẽ (Gemini, P2)
a. tháp văn phòng dải cửa ngang + nhà xe dốc xoắn (đề xuất) · b. khách sạn tháp + bãi xe nhiều tầng kiểu khung lộ · c. toà bưu điện hiện đại + nhà xe chở hàng.
Mọi PA: nhà xe **hở mặt** (thấy sàn chồng lớp ở 393 px — báo trước cảnh sập bánh kếp); cột tháp trần ở tầng trệt mặt x+.

## 4. Bố cục
Đổ **+x → C** (mặt x+ lộ). C dài theo +x ngay trên trục đổ.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| O tháp văn phòng | −10 | 0 | 9 (x) × 9 (z) m | 60 m |
| C nhà xe | 6.5 | 0 | 18 (x) × 11 (z) m, khe O–C 3 m | 18 m |
| V ki-ốt vé | 4 | 11 | 5 × 4 m | 6 m |
Pad (−1, 2), r 19. Khối lượng ước O 50 · C 45 · V 5 %. V nằm ngoài đường đổ; sót V vẫn ≥ 90 % (màn nghỉ, không bắt dọn).
Nhà xe dài 18 m: tháp 60 m đổ +x phủ hết (0.55 × H ≈ 33 m tính từ chân, đo Unity). Góc xa nhất C (15.5, −5.5) = 18.1 m.

## 5. Kết cấu (bài học)
- O: 4 cột pierTnt 2, BaseRule n 2 → **4 TNT ở 2 cột x+** đổ +x.
- C: sàn `weak-tip` nối tiếp: tháp đè đầu gần → sàn đầu sập kéo sàn kế (domino ngang), mục tiêu ≥ 85 % C chỉ từ cú đổ O.
- Rải nhà xe trước (bot / người mới): 8–10 TNT ở cột C → C sập ~45 %, O đứng → đợt 2 vẫn thắng (màn nghỉ, không phạt).
- Đường đúng: 4 (O) + 0–4 (cột C sót) + 4–6 dọn → 12–14 + thử → 15–17 / 22.

## 6. Chuỗi wow (lời giải mẫu, 1 đợt)
Đợt 1: 2 TNT × 2 cột x+ của O → O đổ +x dọc C, 6 sàn sập nối nhau, xe văng. ≥ 90 % ngay đợt 1 (≥ 7/10 lượt). Đợt 2 (nếu cần): dọn đầu xa C.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy (sàn mỏng C không võng gãy tự thân) |
| 2 | lời giải mẫu ≥ 10 lượt P+B | 10/10 thắng, TB ≥ 90 %, ≥ 7/10 thắng ngay đợt 1 |
| 3 | bot thường ≥ 10 (BotBench mù 3 hồ sơ U-97) | 80–90 % thắng lần đầu |
| 4 | TNT dùng khi thắng | 70–80 % |
| 5 | khung Plan Phone 1080×1920 | O 60 m + C + V trong x 0.05–0.95, y 0.10–0.90 (C dài 18 m: kiểm mép x+) |
| 6 | bãi / occ45 / perf | ≤ 450 khối (web cũ 468: sàn C gộp tấm lớn, cột tròn ít) |
| 7 | phê | domino sàn C ≥ 5/6 sàn sập trong ≤ 3 s sau va chạm, 10/10 |

## 8. Điểm mở
- Unity đổ ngắn (O chỉ tới nửa C): sàn `weak-tip` sẽ kéo tiếp; nếu vẫn sót đầu xa > 15 % thì rút C còn 16 m dài.
- Xe decor có vật lý: nếu tốn khối (> 450) hoặc perf, đổi xe thành decor không vật lý (R10) — không tính điểm.
- Khung: C dài + O cao có thể chạm mép x 0.95 ở góc 45°: dời cụm về x −1 trước khi rút chiều cao.
