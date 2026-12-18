# Màn 9 · Wedge Tower · phiếu (U-62 / U-76, làm lại L9 cho bản Unity)

Chặng: gỗ + gạch. Bậc: **Nghỉ / Dạy Wrecking Ball** (`Economy` booster `wreck` `unlockAt = 9`, thẻ intro có sẵn — không thêm cơ chế). Slot: 9.
Thay `L09.json` "Water Tower" (toà 27.8 m, nhà phụ 4 m, B/E ngoài bãi, `rules.hit7` thừa).
Luật: toà trên đất, chắc, nhiều bom (U-76). Sau màn Khó 8 → ngắn, sướng tay (U-71 insight 5: 1 pha sập dây chuyền ≥ 70 % ngay đợt đầu). Dải R/N: 80–90 %, TNT dùng 65–80 %.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Swing the Ball at the heavy top.** (bài Wrecking Ball: đập khối nặng tầng trên) |
| Cảm giác | "Một toà gạch mặt bằng tam giác mũi nhọn, đỉnh nặng có vòm mái. Bom phá chân, quả lắc đập gãy đầu toà, đầu rơi đè các nhà bên." |
| Khoảnh khắc "phê" | quả lắc đập ngang tầng trên: chóp vòm bay khỏi thân, rơi đè nhà phụ; bom chân nổ sau → thân mũi nhọn sụp gọn |
| Lần thử đầu thất bại vì | không dùng Ball và rải bom ít: chóp nặng rơi thẳng xuống thân, nhà phụ còn → ~80 %; đợt 2 dọn |
| Bom | **20 TNT + Wrecking Ball** (gói intro cấp sẵn như web L9). Lời giải mẫu 13–14 TNT + 1 Ball |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | toà văn phòng "bàn là" mặt bằng tam giác mũi nhọn ở góc phố (LANDMARKS #4), đầu thế kỷ 20, tường gạch-đá có cửa sổ dày |
| Dáng từ xa | lưỡi rìu hẹp nhọn hướng về camera, đỉnh có mái vòm/đầu hồi nặng, hai nhà phố gạch thấp hai bên đuôi |
| 3 chi tiết | 1. mũi nhọn bo tròn ở góc phố · 2. hàng cửa sổ dày đều, phào ngang mỗi 3 tầng · 3. đầu toà nặng (tầng mái + vòm) nhô ra |
| Chiều cao | W toà chính **45 m** (12 tầng × 3.5 + đầu 3 m); nhà phụ P1, P2 16 m |
| Vật liệu | W: tường gạch, sàn gỗ; đầu toà gạch density cao (khối nặng để Ball có ý nghĩa). P1, P2 gạch + mái gỗ |

## 3. Phương án vẽ (Gemini, P2)
a. toà bàn là tam giác (đề xuất, landmark #4) · b. tháp cầu cảng 2 khối nối nhịp trên cao (#7, để dành L10) · c. khách sạn gạch nhiều tầng có tháp đồng hồ góc.

## 4. Bố cục
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| W | 0 | 0 | tam giác cạnh đáy 14 m (phía sau), mũi hướng +X+Z (về camera), dài 18 m | 45 m |
| P1 | −13 | −6 | 8 × 10 m | 16 m |
| P2 | 6 | −13 | 8 × 10 m | 16 m |
Nhà phụ nằm hai bên đuôi tam giác, nơi đầu toà rơi xuống khi thân sụp/bị Ball đập về sau. Pad (−2, −5), r 20. Thân ≈ W 200 + 2 × 50 = 300.
Mũi nhọn hướng camera nên hai mặt bên W lộ hết ở 45°; chân hai góc đuôi phải lộ (occ45) — nếu bị mũi che, xoay W ±10°.

## 5. Kết cấu
- W thân **khối rời ở tầng 9** (#1): Ball đập đầu (tầng 10–12) → đầu bay/rơi riêng thành mảng lớn; thân dưới cần 6–8 TNT chân.
- Đầu nặng (density ×2) đè P1/P2 khi rơi về sau: sập nhà phụ không cần bom.
- Không Ball: bom chân 8 → W sụp tại chỗ (đầu rơi thẳng), P1/P2 cần thêm 3 TNT mỗi nhà → vẫn thắng được bằng bom (Nghỉ, không ép Ball).
- Xoá `rules.hit7` cũ. Không keep.

## 6. Chuỗi wow (lời giải mẫu)
Ball vào đầu W (hướng ra sau-trái) → đầu rơi đè P1; 7 TNT chân W (mũi + 2 đuôi); 3 TNT P2 → 1 đợt ≥ 90 %. Kho 20 dư 10.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 gãy |
| 2 | lời giải mẫu (Ball + TNT) ≥ 10 lượt | 10/10 thắng, TB ≥ 90 %, ≥ 7/10 đợt 1 |
| 3 | chỉ TNT, không Ball (≥ 5 lượt) | vẫn thắng trong số đợt cho phép (Nghỉ) |
| 4 | bot thường | 80–90 %, TNT dùng 65–80 % |
| 5 | khung / occ45 / perf | như U6 |
| 6 | Ball | đầu W tách khỏi thân, rơi trong bãi (không bay ra ngoài pad: cổng bãi B1) |

## 8. Điểm mở
- Kiểm Ball trên Unity bắn được vào tầng 10–12 từ góc mở màn (vùng chạm R9). Nếu Ball chỉ quét tầm thấp → hạ khối rời xuống tầng 7.
