# Màn 12 · Tiered Pagoda · phiếu (U-83 lô L11–15, làm lại L12 cho bản Unity)

Chặng: gạch + gỗ. Bậc: **Thường (N)**. Slot: 12. Thay `L12.json` "Lakeside Tower" (bản web cũ, gỗ trên chân, bài học chân "Break a whole side of piers").
Luật: toà trên đất, chắc, nhiều bom; phê không phải fair; không nói trước bài học. Dải N: bot thường thắng lần đầu 80–90 %, TNT dùng 70–78 %.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Heavy roofs fall far: pick the side.** (LESSONS-6-10 L1 "ngắm hướng đổ", với toà nặng đầu nhiều tầng) |
| Cảm giác | "Một ngôi tháp 5 tầng mái cong đứng trên nền đá, hai bên là điện thờ và lầu chuông. Phá một mặt chân tháp, 5 tầng mái nặng kéo tháp ngã về đúng phía đó, đè sập toà bên cạnh." |
| Khoảnh khắc "phê" | 5 tầng mái tách ra từng lớp khi tháp đập đất, ngói văng như mưa lên mái điện thờ |
| Lần thử đầu thất bại vì | rải bom quanh 4 mặt chân tháp → tháp sụt thẳng, mái chồng tại chỗ, hai toà hai bên đứng (~55–65 %) |
| Bom | **24 TNT**. Lời giải mẫu ≈ 17 (≈ 71 %) |
| Mới | không thẻ intro |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | tháp chùa nhiều tầng mái cong Đông Á (LANDMARKS #5: "các tầng mái nặng chồng lên nhau"), phiên bản thân gạch trát + mái gỗ ngói. Không tên thật; khác L1 Pillar Stage (điện gỗ trên lưới cột) |
| Dáng từ xa | 5 tầng mái cong vểnh góc nhỏ dần lên trên, chóp tháp kim loại nhiều vòng, nền đá bậc cấp |
| 3 chi tiết | 1. mái cong vểnh 4 góc mỗi tầng (decor ngói đỏ sẫm, đầu đao) · 2. lan can gỗ quanh mỗi tầng · 3. chóp kim nhiều vòng (`icyl` decor) |
| Chiều cao | tháp P **45 m** (5 tầng × 7.5 m + chóp 7.5 m); điện thờ H 15 m; lầu chuông B 16 m |
| Vật liệu | thân tháp gạch trát (lõi `g7uBkCore` ẩn, × mass nhẹ như L10 `CORE_TW`), mỗi tầng mái là khối gỗ nặng (nhóm bond riêng mỗi 2 tầng, như đầu toà L9), nền đá = khối `bk` hp nâng thấp 2 m; điện thờ gạch mái gỗ; lầu chuông 4 cột gạch mái gỗ nặng |

## 3. Phương án vẽ (Gemini, P2)
a. tháp chùa 5 tầng + điện thờ + lầu chuông (đề xuất, landmark #5) · b. tháp 7 tầng mảnh trên sân đá, cổng tam quan phía trước (cổng không che chân tháp) ·
c. lâu đài mái cong nhiều tầng trên bệ đá dốc (dáng thành quách) + 2 tháp canh nhỏ.

## 4. Bố cục
Ràng buộc: đổ theo trục trội, chỉ mặt x+ / z+ lộ → tháp có **hai** hướng đổ đúng, mỗi hướng một toà đích: x+ → điện thờ H, z+ → lầu chuông B.
Người chơi chọn một; toà còn lại dọn bằng bom đợt 2 (đặt – BLAST – đặt tiếp).
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| P tháp | −6 | −7 | 9 × 10 m (chênh 1 m) | 45 m |
| H điện thờ | 8 | −7 | 12 × 9 m (dài theo z, đỡ cả đống mái) | 15 m |
| B lầu chuông | −6 | 8 | 7 × 8 m | 16 m |
Pad (0, −1), r 18; góc xa nhất H (14, −11.5) ≈ 17.4 m. B nằm trên tia +z của P nhưng **không** che chân x+ của P ở góc 45° (B lệch về phía camera trái); occ45 phải lộ 100 % chân giữa mặt x+ và z+ của P. Thân ≈ P 130 + H 60 + B 40 ≈ 230.

## 5. Kết cấu
- Tháp P: 3 × 3 cột lõi mỗi tầng; mất cột giữa một mặt (4 TNT gạch Unity) → đổ về mặt đó. Mái nặng ở trên làm tháp đổ nhanh và xa (đập tới H ở 14 m).
- Rải 4 mặt (mỗi mặt 1–2 quả) → mất cả vòng chân, tháp sụt thẳng (bài sai, vẫn ăn điểm tháp nhưng H, B đứng).
- H: dài theo z để đống mái rơi dọc thân; tự đứng cần 3–4 TNT. B: 4 cột gạch, 2 TNT chân cùng phía là đổ.
- Không keep / `hit7` / `drop7`.

## 6. Chuỗi wow (lời giải mẫu)
Đợt 1: 4–5 TNT chân giữa mặt x+ của P → tháp đổ +x, 5 tầng mái đập sập H (~75 %). Đợt 2: 2–3 TNT chân B + dọn đống cao ≈ 4 → ≥ 90 %.
Cách khác (cũng thắng): P đổ +z lên B, rồi 4–6 TNT vào H. Tổng ≈ 13–17 / 24.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy (mái nặng: kiểm lõi không võng) |
| 2 | lời giải mẫu kiểu người chơi nhiều đợt ≥ 10 lượt | 10/10 thắng, TB ≥ 90 % |
| 3 | cách khác (P đổ +z) ≥ 5 lượt | 5/5 thắng |
| 4 | rải 4 mặt chân P (8 TNT đều) | P sụt thẳng, H và B đứng: < 70 % sau đợt 1 |
| 5 | bot thường (U-57) | 80–90 % thắng lần đầu, TNT dùng 70–78 % |
| 6 | khung (chóp 45 m) / bãi / occ45 / perf | như U11 |
| 7 | phê | mái tách lớp khi chạm đất, H sập trọn ở 10/10 lượt lời giải |

## 8. Điểm mở
- Mái cong là decor; khối vật lý mỗi tầng mái là hộp phẳng rộng hơn thân 1.5 m mỗi bên (nặng) — nếu PhysX làm mái kẹt vào nhau đứng chồng (không tách lớp), giảm bề rộng hộp mái.
