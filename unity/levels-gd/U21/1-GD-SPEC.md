# Màn 21 · Pilotis Tower · phiếu (U-83 lô L21–25, làm lại L21 cho bản Unity)

Chặng: **bê tông** (mở ở 21, RULES §5 LICH-V2) + gạch. Bậc: **Dạy (bê tông)**, đồng thời là màn nghỉ ngay sau Boss L20 (x1). Slot: 21.
Thay `L21.json` "Floodlit Stand" (web cũ, N, 10 TNT, 84 khối, 4 tháp đèn bê tông; dưới mức 20 TNT của RULES §3 và không có toà nhà).
Thẻ "New: Concrete" (`Intros` `concrete` at 21, `mode = "place"`, đã có trong `Economy.cs`) hiện 1 lần trước màn. Không cơ chế mới.
Dải Dạy (RULES §2): bot thường thắng lần đầu **80–90 %, nhắm ~90** (màn nghỉ sau Boss: đáy dải D ≈ 10); TNT dùng khi thắng 70–80 %. Luật L3+: 10/10 thắng trong số đợt cho phép, TB ≥ 90 %.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Concrete is tough. Stack TNT on each column.** (mã bài L6 "dồn bom vào chỗ cứng", biến tấu cho vật liệu mới) |
| Cảm giác | "Toà văn phòng bê tông 60 m đứng trên hàng cột trần. Một quả chỉ làm sứt cột; hai quả dồn một cột thì cột gãy gọn, cả khối 60 m ngả xuống dãy chợ gạch." |
| Khoảnh khắc "phê" | hai cột trước gãy cùng lúc, khối bê tông khổng lồ nghiêng chậm rồi đập nát mái chợ, bụi xám dâng cao hơn tầng 10 |
| Lần thử đầu thất bại vì | rải 1 TNT mỗi cột (như gạch/gỗ trước đó) → cột chỉ sứt, toà đứng; người chơi thấy cột còn nguyên và mảnh vụn nhỏ → hiểu "phải dồn" (không cần chữ) |
| Bom | **22 TNT** (Boss L20 30 → 22: nghỉ). Lời giải mẫu 4–6; người chơi mới 8–10 (rải hỏng 1 đợt rồi dồn) |
| Mới | thẻ "New: Concrete" |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | toà văn phòng hiện đại giữa thế kỷ 20 dựng trên cột trần (pilotis), mặt tiền lam chắn nắng bê tông dạng lưới, sân thượng có khối kỹ thuật cong. Không tên thật |
| Dáng từ xa | một phiến bê tông xám sáng cao 60 m, mặt dài quay về camera, đáy để trống trên 2 hàng cột tròn/vuông to, lưới lam ô vuông sâu ở mặt tiền, mái có khối kỹ thuật cong như cánh buồm nhỏ |
| 3 chi tiết | 1. tầng trệt trống trên cột trần (đọc được: "toà đứng trên cột") · 2. lưới lam chắn nắng sâu (decor gắn khối) · 3. khối kỹ thuật cong + lan can trên mái |
| Chiều cao | tháp P **60 m** (RULES §4 bê tông ≥ 60 m; cột 7 m + 16 tầng × 3.2 m + mái 1.8 m); chợ gạch M 15 m |
| Vật liệu | cột P bê tông (`concrete`, base `stiff-tip` **pierTnt 2**), thân P lõi ẩn bê tông (khối lượng đủ đập nát chợ); chợ M gạch mái vòm gỗ `weak-tip` pierTnt 2 |

## 3. Phương án vẽ (Gemini, P2)
a. văn phòng phiến trên pilotis + chợ mái vòm (đề xuất) · b. khách sạn bê tông trên cột chữ V + dãy cửa hàng · c. toà hành chính lưới lam (cột trần 2 tầng) + nhà ga xe buýt.
Mọi PA: cột trần to, nhìn rõ là bê tông (khác gạch đỏ / gỗ chặng trước), ≥ 1 PA có dáng toà phiến nổi tiếng dễ nhận ra.

## 4. Bố cục
Đổ **+x → chợ M** (mặt x+ lộ ở góc mở màn, không cần xoay: màn nghỉ). Đổ +z: quảng trường trống (thua ~50 %, không OOPS — không có toà xanh).
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| P tháp pilotis | −7 | 0 | 9 (x) × 14 (z) m: phiến dài theo z, đổ theo trục mỏng x (`Sim.Go` trục trội) | 60 m |
| M chợ gạch | 7 | −4 | 10 × 12 m (z −10 … 2) | 15 m |
Pad (0, −1), r 18; góc xa nhất P (−11.5, 7) ≈ 14 m, M (12, −10) ≈ 15 m. Khe P – M 4.5 m. P đổ +x đè M trên 9/14 bề dài (z −7 … 2).
Lưới cột P: 2 hàng × 3 cột (x = −11 / −3, z = −5.5 / 0 / 5.5), cột 1.4 × 1.4 m; tâm–tâm ≥ 5.5 m (U-53: bê tông tầm giết 1.8 m từ mặt khối → 1 TNT không bao giờ gãy 2 cột).
**Che khuất (camera web +X+Z):** M lùi về −z để tia 45° từ 2 cột x+ (−3, 0) / (−3, 5.5) đi qua phía z > 2 của M → lộ; cột (−3, −5.5) bị M che (chấp nhận: bài học chỉ cần 2 cột liền nhau). occ45 với toạ độ thật trước khi xuất.
Bỏ toà thứ ba (nhà xe ở −z sau P không vừa bãi r 18, và một toà bỏ đi không đổi bài học là thừa — RULES §6 Repeat). Toà thứ ba chỉ thêm nếu bản vẽ U-104 có chỗ hợp lý (vd ki-ốt +z trước M, không nằm trên tia 45° của cột x+).

## 5. Kết cấu (bài học)
- Cột P `concrete` pierTnt 2: 1 TNT chỉ lấy ≈ ½ (sứt), 2 TNT cùng đợt gãy. Đổ +x cần **2 cột hàng x+ liền nhau** (reach 1.6) × 2 TNT = **4 TNT**.
- 2–3 cột hàng x+ × 1 TNT (rải) → toà đứng (gate 2/5): đúng bài thua lần đầu.
- P đè M: M `weak-tip` pierTnt 2 sập trọn. Khối lượng ước P 75 · M 25 % → P đổ + M nát = thắng ở đợt 1 (màn nghỉ sau Boss: "phê" > "tốn bom").
- TNT dùng thấp (4–8 / 22) như L19: báo số thật, Lead quyết có cần thêm toà không (RULES §3 "must really NEED it" — đề xuất miễn cho màn nghỉ sau Boss).

## 6. Chuỗi wow (lời giải mẫu, 1–2 đợt)
Đợt 1: 2 TNT cột (−3, 0) + 2 TNT cột (−3, 5.5) → P đổ +x nát M (≥ 85 %). Còn sót mảnh M ở z −10 … −7: đợt 2, 2 TNT góc M. Tổng 4–6 / 22; người chơi mới rải 1 quả/cột trước (3) rồi dồn → 8–10.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy (phiến 60 m trên 6 cột: kiểm võng sàn đáy) |
| 2 | 1 TNT mỗi cột hàng x+ (3 TNT, một đợt) | P không đổ (< 30 %) |
| 3 | lời giải mẫu ≥ 10 lượt P+B | 10/10 thắng, TB ≥ 90 %; ≥ 8/10 thắng ở đợt 1 |
| 4 | bot thường (U-57, ≥ 10) | 80–90 % thắng lần đầu |
| 5 | TNT dùng khi thắng | báo số (dự kiến 20–45 %, xem §5); không chấm trượt ở màn nghỉ sau Boss khi Lead chưa quyết |
| 6 | khung Plan Phone 1080×1920 | P 60 m + M trong x 0.05–0.95, y 0.10–0.90 (**60 m lần đầu**: đo trước khi gửi chấm) |
| 7 | bãi / occ45 / perf | như U11; ≤ 450 khối |
| 8 | phê | P đổ nguyên khối đè M ở 10/10 lượt lời giải, bụi xám (Fx vật liệu bê tông) |

## 8. Điểm mở
- **Khung 60 m:** toà cao nhất từ trước tới giờ (L20 46 m). Tràn khung → hạ thân P theo tầng (60 → 56 m) và báo Lead (RULES §4 cần Khai nếu dưới 60); không đổi bố cục.
- Unity hiện không có Fx/tint "sứt" cho cột bê tông sau 1 TNT. Nếu cột trông y nguyên, bài học "dồn" khó đọc → việc art Gemini (vết nứt theo `hp / hp0`), cùng gốc điểm mở U18 §8.
- Bot thường > 90 %: pierTnt 2 → 2.5. < 80 %: hàng x+ cột 1.4 → 1.2 m (bot nhắm trúng mặt cột dễ hơn) trước khi đổi pierTnt.
