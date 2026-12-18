# Màn 7 · Mill Chimneys · phiếu (U-62 / U-76, làm lại L7 cho bản Unity)

Chặng: gỗ + gạch. Bậc: **Nghỉ (R)** — "phá đã tay" trước màn Khó 8. Slot: 7. Thay `L07.json` "Grain Elevators".
Luật: toà trên đất, chắc, nhiều bom (U-76). Nghỉ = dễ, nổ to, nhiều toà; RULES §2 dải R = N (80–90 %), U-71 insight 1–2: dư bom (TNT dùng 60–75 %).

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Tall chimneys fall far: aim them at the sheds.** |
| Cảm giác | "Một xưởng dệt gạch đỏ với ba ống khói cao. Bom ở đâu cũng sập, ống khói đổ dài đè các lán, cả xưởng ầm ầm." |
| Khoảnh khắc "phê" | ba ống khói 40 m đổ lần lượt (quả đặt trước nổ trước, cách 0.2 s), gãy thành khúc gạch tròn, đè mái răng cưa; bụi gạch đỏ dày |
| Lần thử đầu thất bại vì | hiếm; nếu bỏ sót một ống khói thì còn ~80 % → đợt 2 dọn nốt |
| Bom | **24 TNT** (nhiều toà, insight 2: không tụt). Lời giải mẫu 15–16 |
| Dải | R: 80–90 % thắng lần đầu (thực tế cho dễ ≥ 90 %), TNT dùng 60–75 % |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | xưởng dệt gạch thời công nghiệp (mái răng cưa, ống khói tròn có vành trên đỉnh, tháp nước gỗ trên mái) — kiểu "cao tầng có kiến trúc rõ" (README §3). Không tên thật |
| Dáng từ xa | ba cây ống khói đỏ cao vượt hẳn một khối xưởng dài mái răng cưa, hai lán gỗ hai bên |
| 3 chi tiết | 1. ống khói tròn thắt dần, vành gạch sẫm trên đỉnh · 2. mái răng cưa kính hướng bắc · 3. tháp nước gỗ trên mái xưởng |
| Chiều cao | ống khói K1/K2/K3 **42 / 38 / 34 m**; xưởng M 16 m (+ tháp nước 6 m trên mái); lán S1, S2 12 m |
| Vật liệu | ống khói gạch (`bk`, khối rời theo khúc 6 m); xưởng tường gạch, mái/khung gỗ, mái răng cưa kính (`glass` mỏng, decor nếu phá perf); lán gỗ |

## 3. Phương án vẽ (Gemini, P2)
| PA | Mô tả |
|---|---|
| a | xưởng dệt mái răng cưa + 3 ống khói (đề xuất) |
| b | nhà máy điện gạch 4 ống khói thẳng hàng (dáng nổi tiếng ven sông) — landmark, nhưng bố cục 1 hàng dễ che nhau ở 45° |
| c | lò gạch vòng (vòm gạch bậc thang) + 2 ống khói |

## 4. Bố cục (chữ L mở về phía camera; không toà nào trên tia 45° qua chân toà khác — lỗi F/G/H 0/4 của L7 cũ)
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| M xưởng | 0 | −6 | 22 × 9 m (dài theo x) | 16 m |
| K1 | −8 | 2 | tròn Ø 4 m chân, Ø 2.8 m đỉnh | 42 m |
| K2 | 1 | 3.5 | tròn Ø 3.8 m | 38 m |
| K3 | 10 | 2 | tròn Ø 3.6 m | 34 m |
| S1 lán gỗ | −15 | −12 | 7 × 10 m | 12 m |
| S2 lán gỗ | 15 | −13 | 7 × 10 m | 12 m |
Ống khói đứng trước xưởng (phía camera) nên chân lộ; đổ về sau đè xưởng, hoặc chéo đè lán. Pad tâm (0, −4), r 22. Thân ≈ 3 × 35 + 160 + 2 × 40 ≈ 345.
Kiểm: occ45 chân 3 ống khói + 4 góc xưởng lộ 100 %; khung Plan (ống khói 42 m dễ chạm y 0.90 → nếu tràn, giảm còn 38/34/30 m).

## 5. Kết cấu
- Ống khói: khúc gạch rời 6 m (#1), không bond giữa khúc trên cùng — đổ gãy thành 6–7 khúc tròn. 2 TNT chân một phía → đổ về phía đó (luật nghiêng có sẵn).
- Xưởng: khung gỗ + tường gạch bond vừa; mái răng cưa nhẹ. 1 ống khói đè → sập 1/3 xưởng.
- Lán gỗ: 2–3 TNT hoặc bị đè là sập.
- Không gợi ý thêm, không thùng đỏ (mở 25).

## 6. Chuỗi wow (lời giải mẫu)
2 TNT/ống khói phía sau (6) → 3 ống khói đổ vào xưởng; 3 TNT góc xưởng trước (3); 3 TNT/lán (6). 15 TNT, 1 đợt ≥ 90 %. Kho 24 dư 9.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 gãy |
| 2 | lời giải mẫu ≥ 10 lượt | 10/10 thắng, TB ≥ 90 % |
| 3 | bot thường (≥ 10) | ≥ 80 % thắng; TNT dùng 60–75 % |
| 4 | 3 quả tốt nhất | < 50 % |
| 5 | khung Plan / occ45 / perf | như U6 |
| 6 | phê | sập lớn ≥ 13/13 lượt (L7 cũ 3/13 FAIL), ≥ 2 ống khói đè xưởng |
