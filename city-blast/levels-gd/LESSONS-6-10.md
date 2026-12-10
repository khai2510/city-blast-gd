# Màn 6–10 · số đo, bài học, việc sửa (08/12)

Khai 08/12: màn 1–5 là màn học, bỏ qua. Màn 6–10 phải kiểm lại số, sửa tiếp, và mỗi màn có một bài học riêng, để mỗi lần chơi có cảm giác khác.
Số: bot thường 10 lượt 08/12 + tester AI (màn 6, 7) + `lv.js check --fast` 08/12. Bậc và thứ tự giữ theo bản hiện tại.

## 1. Số đo hiện tại

| Màn | Bậc | Thắng lần đầu (chuẩn) | TNT dùng (chuẩn) | Kiến trúc trượt | Bài học đang dạy (chữ khi thua) |
|---|---|---|---|---|---|
| 6 Seaside Pier | Thường | bot 10/10 (80–90) ✗ dễ; tester 2/3 ở 12 TNT | 62–69% (70–80) ✗ dư | toà chính 27,8 m (< 30); toà B 11,3 m (< 12); góc camera riêng; bố cục trùng màn 7; tester.md thiếu dòng TỔNG | quét: thả toà cao lên dãy nhà |
| 7 Grain Elevators | Nghỉ | tester 1/3, 2 lần thua do camera (80–90) ✗ | — | góc camera riêng; bố cục trùng màn 6; tester.md thiếu dòng TỔNG | hai chân một bên → đổ về đó |
| 8 Coaling Tower | Khó | bot 4/10 (30–50) ✓ | 100% (≈90) ✓ | bố cục trùng màn 9; thiếu spec + Figma; chưa có tester | hai chân cạnh nhau, mọi toà |
| 9 Water Tower | Nghỉ | bot 10/10 (80–90) ✗ dễ | 84% (70–80) ~ | toà B, C ra ngoài bãi; bố cục trùng màn 8 và 10; thiếu spec + Figma; chưa có tester | hai chân cạnh nhau |
| 10 Fire Lookout | Thường | bot 8/10 (80–90) ✓ | 100% (70–80) ✗ chặt | toà chính 29,7 m; 4 nhà nhỏ 3,7–4,2 m (< 12); bố cục trùng màn 9 và 11; thiếu spec + Figma; chưa có tester | hai chân cạnh nhau |

**Vấn đề chung:**
- 4/5 màn dạy cùng một câu "hai chân cạnh nhau → đổ". Chơi màn 7–10 thấy giống nhau.
- Màn 8, 9, 10 cùng một bố cục: toà giữa, 2 toà sau, 2 nhà nhỏ trước.
- Đường cong đoạn 6–10: 6 dễ (D 0) → 7 khó bất thường (D 67, vì camera) → 8 Khó (D 60) → 9 dễ (D 0) → 10 (D 20). Màn 7 đứng ở vị trí "nghỉ" ngay trước màn Khó 8; đúng ra màn nghỉ phải đứng sau màn Khó. Thứ tự do Khai quyết.

## 2. Danh mục bài học (chỉ dùng cơ chế đã có trong game)

| # | Bài học | Người chơi làm gì | Cảm giác | Cơ chế có sẵn |
|---|---|---|---|---|
| L1 | **Ngắm hướng đổ** | phá 2 chân cùng một bên, toà đổ về bên đó | "mình điều khiển được cú đổ" | đế `stiff-tip` |
| L2 | **Quét / đổ chùm** | thả một toà cao nặng lên dãy toà thấp, một cú đổ cả dãy | "một quả mà sập cả phố" | toà nặng ngã đè (nhà gỗ nhẹ ngã vào nhau không đủ đổ, phải là toà nặng) |
| L3 | **Phá trước, mở sau** | toà trước che chân toà sau; đợt 1 dọn mặt trước, đợt 2 mới với tới toà sau | "mở đường từng lớp" | nhiều đợt nổ, một kho TNT |
| L4 | **Phá trên, gỡ dưới** | chân quá cứng để phá thẳng; phá giữa thân để phần trên nặng rơi xuống đè vỡ phần dưới | "để trọng lực làm việc" | `drop7` (khối nặng chỉ vỡ khi rơi ≥ 1,5 m), đặt bom ở tầng trên |
| L5 | **Thứ tự nổ** | quả đặt trước nổ trước; chọn toà nào ngã trước để không chặn nhau | "tính nhịp như thợ phá dỡ" | bom nổ theo thứ tự đặt, cách 0,2 s |
| L6 | **Dồn bom vào chỗ cứng** | vật liệu cứng cần 2 quả cùng chỗ | "phải tập trung lực" | sức phá cộng dồn (từ chặng gạch) |
| L7 | **Lái tránh toà xanh** | cho toà đổ ra xa toà không được phá | "phá có kiểm soát" | toà xanh (mở ở màn 36) |
| — | **Nghỉ / phá đã tay** | nhiều toà, dễ, nổ to | "xả" | — |

**Luật dùng:** hai màn liền nhau không cùng bài học, trừ màn nghỉ. Mỗi bài học mới được 2–3 màn dùng lại (kèm biến tấu) rồi mới sang bài khác (Khai 12/11). Chữ hiện khi thua phải nói đúng bài học của màn đó.

## 3. Đề xuất bài học và việc sửa (chờ Khai duyệt phiếu)

| Màn | Bậc | Bài học đề xuất | Việc sửa chính | Mục tiêu số |
|---|---|---|---|---|
| 6 Seaside Pier | Thường | **L2 Quét** (giữ) | toà chính ≥ 30 m; toà B ≥ 12 m; bỏ góc camera riêng; bớt dư bom (để vừa đủ lời giải quét) | thắng 80–90%, TNT 70–80% |
| 7 Grain Elevators | Nghỉ | **Nghỉ / phá đã tay** (2 hàng tháp đổ chùm) | bỏ góc camera riêng; đổi bố cục cho khác màn 6 (không còn một hàng thẳng); đo lại khi Game Feel sửa xong camera | thắng ≥ 80–90% |
| 8 Coaling Tower | Khó | **L3 Phá trước, mở sau** (mới) | dãy nhà gỗ phía trước che chân tháp than; đợt 1 phải dọn mặt trước, đợt 2 mới hạ tháp; đổi bố cục khác 9, 10 | thắng 30–50%, thua sát 70–84% |
| 9 Water Tower | Nghỉ | **Nghỉ / phá đã tay** | đưa B, C vào bãi; bố cục khác 8 và 10 | thắng 80–90% |
| 10 Fire Lookout | Thường | **L4 Phá trên, gỡ dưới** (mới) | chân tháp thật cứng; cabin trên đỉnh nặng; phá tầng giữa để cabin rơi đè vỡ phần dưới; nhà phụ cao ≥ 12 m; toà chính ≥ 30 m | thắng 80–90%, TNT 70–80% |

Với đề xuất này, đoạn 6–10 dạy 3 bài khác nhau: quét (6), mở lớp (8), trọng lực (10). Các màn nghỉ 7 và 9 xen giữa. Câu "hai chân cạnh nhau" chỉ còn ở màn học 1–5.

Cách làm: một màn một lúc, theo thứ tự 6 → 8 → 10 → 7 → 9. Mỗi màn: phiếu → Figma → dựng → `lv.js check` → tester AI → báo cáo bảng cổng.

## 4. Số hiện tại 10/12 (chưa sửa thêm; P2: chờ số tester thật ngày mai trên next)

| Màn | Bậc | Bản live | Tester AI thắng lần đầu | Phê | Bot 10/12 (casual · spread) | So với dải | Bài học thực tế đang chơi |
|---|---|---|---|---|---|---|---|
| 6 Seaside Pier | Thường | 16 TNT, 6 nhà tắm | 3/3 (92–99,6) | 4,0 | 5/5 · 5/5 | đúng dải trên (dễ) | quét: thả toà cao lên dãy nhà ✓ |
| 7 Grain Elevators | Nghỉ | 19 TNT, chữ V 9 tháp | 6/6 hôm nay (92–100) | 3,7 | 5/5 · 5/5 | dễ hơn dải; bản 14 TNT chờ Khai dòng 36 | 2 hàng tháp đổ chùm, cần xoay camera thấy hàng sau |
| 8 Coaling Tower | Khó | **7 TNT chốt** (c1e092c), tháp nước B dời ra (−19,−8) | 4/6 (86–87,5 + 2 thua của làn B) | 3,9 | 0/5 · 5/5 | đúng Khó: thắng sát vạch, lật kèo bằng quả cuối | dồn bom vào 3 tháp cao, cabin để đổ theo |
| 9 Water Tower | Nghỉ | 10 TNT + Wrecking Ball | 7/8 (85–97) | 3,4 | 5/5 · 5/5 | đúng dải nghỉ | thử quả lắc (Ball), không phải bài học phá |
| 10 Fire Lookout | Thường | 11 TNT | 3/3 (91–99) | 4,0 | 5/5 · 5/5 | đúng dải trên (dễ) | dãy nhà đổ chùm + tháp canh rơi |

**Nhận xét:**
- Bài học 6–10 đã khác nhau hơn 08/12: quét (6), đổ chùm 2 hàng (7), dồn bom tháp cao (8), quả lắc (9), dãy nhà + tháp (10). Bài "Phá trước, mở sau" (L3) và "Phá trên, gỡ dưới" (L4) trong §3 chưa được dựng. Đây là thay đổi lớn, chờ Khai duyệt phiếu.
- Màn 6 và 10 đều dùng 100 % TNT: tester dồn hết số còn lại vào đợt cuối, nên "TNT dùng" của tester không đo độ chặt. Dùng % bot spread để đo thay.
- Màn 7 dễ hơn dải. Bản 14 TNT (3/3 ở 87,5–92,8, phê 3,7) đang ở WIPX, chờ Khai dòng 36.
- Câu gợi ý thua màn 8 "Two legs side by side, on every building" không làm được với 7 TNT (6 toà × 2). Câu đề xuất "Two legs side by side on each tower. It falls that way." đã gửi Khai qua Lead.
- Cả 9 tester hôm nay đều muốn thấy % cần đạt khi đang đặt TNT. Việc này thuộc Feel/UI, đã vào dòng 20/40 của Khai.
