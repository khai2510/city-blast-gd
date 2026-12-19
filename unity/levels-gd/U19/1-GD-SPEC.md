# Màn 19 · Granary Wharf · phiếu (U-83 lô L16–20, làm lại L19 cho bản Unity)

Chặng: gạch + gỗ. Bậc: **Dạy — Safety Net** (intro `net` at 19 `unlock`, thẻ Unlocked + bắt buộc dùng lần đầu U-23b; Booster `net` unlockAt 19). Slot: 19.
Thay `L19.json` "Valley Station" (web cũ, bậc N, 13 TNT, keep "the hospital"; Unity sweep LOSE 85.0 % OOPS 7.7 %).
Màn sau Khó (x9) và trước Boss: **ngắn, phê, dư bom** (U-71 insight 5). Dải Dạy: bot thường 80–90 %, TNT dùng 70–80 %.
Safety Net trong Unity (`Game.NetUp`, `Game.cs:812`): khi BLAST dựng một rào 2.4 m × 0.3 m trước mỗi khối keep, quay về tâm bãi; **chặn mảnh vụn, không chặn toà**.
→ Bài học phải là: **toà đổ đúng hướng, nhưng mảnh vụn văng về phía bệnh viện xanh** — Net là thứ giữ cho mảnh khỏi chạm.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Rubble flies. Raise the Safety Net before you BLAST.** |
| Cảm giác | "Kho thóc bến cảng: tháp nâng hạt gạch cao 45 m đầu dãy hai nhà kho. Bệnh viện sơn xanh nằm sát bên kia lối đi. Hạ tháp dọc dãy kho — gạch vụn bắn tứ tung, lưới an toàn hứng hết." |
| Khoảnh khắc "phê" | tháp đổ dọc dãy kho, đống gạch tràn sang lối đi và dội vào lưới ngay trước bệnh viện, bệnh viện không sứt |
| Lần thử đầu | thẻ Unlocked + bắt buộc dùng Net (U-23b) → thắng dễ, thấy lưới hứng mảnh. Chơi lại không Net: thỉnh thoảng mảnh chạm bệnh viện > 5 % → "OOPS!" (đó là lý do có Net) |
| Bom | **22 TNT** (L18 28 → 22: màn nghỉ trước Boss). Lời giải mẫu ≈ 8–10 + Net |
| Mới | Safety Net (thẻ Unlocked, ép dùng lần đầu — đã có U-23b) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | kho thóc bến cảng gạch thế kỷ 19 với tháp nâng hạt có ròng rọc và mái hồi (toà công nghiệp cao có kiến trúc rõ). Không tên thật |
| Dáng từ xa | tháp vuông gạch nâu đỏ, hàng cửa bốc hàng chồng dọc mặt trước, đỉnh là mái hồi nhô có cần trục gỗ; hai nhà kho dài mái răng cưa thấp; bệnh viện xanh dài 2 tầng có mái hiên trắng và chữ thập |
| 3 chi tiết | 1. cần trục gỗ + ròng rọc ở mái hồi tháp · 2. hàng cửa bốc hàng gỗ chồng dọc thân tháp · 3. bệnh viện xanh có hiên trắng + chữ thập trắng trên nóc (decor; không chữ, không biểu tượng tổ chức thật) |
| Chiều cao | tháp T **45 m**; kho W1, W2 15 m; bệnh viện K (keep) 10 m |
| Vật liệu | T gạch lõi ẩn tầng trệt mở (như L11 sau PREP (11)), mái hồi nhóm riêng; W1/W2 `g7uBrickHouse` gạch mái gỗ (vật liệu dễ vỡ thành mảnh → nhiều frag); K keep (`keep.name` "the hospital") |

## 3. Phương án vẽ (Gemini, P2)
a. tháp nâng hạt + 2 kho + bệnh viện xanh sát lối đi (đề xuất) · b. tháp nước nhà máy + 2 xưởng + trạm y tế xanh · c. tháp đồng hồ chợ cá + 2 dãy chợ + trường xanh.

## 4. Bố cục
Dãy T – W1 – W2 dọc +x (như L11/L15); K chạy song song phía z+ của dãy, **sát** (lối đi 3.5 m).
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T tháp | −10 | −3 | 8 × 9 m | 45 m |
| W1 kho | 0 | −4 | 8 × 10 m | 15 m |
| W2 kho | 9 | −4.5 | 7 × 9 m | 15 m |
| K bệnh viện xanh (keep, dài theo x) | 2 | 7 | 14 × 5 m | 10 m |
Pad (0, −1), r 18; góc xa nhất T (−14, −7.5) ≈ 15.4, K (9, 9.5) ≈ 13.8, W2 (12.5, −9) ≈ 14.8 m.
Khe mặt z+ dãy (z ≈ 1) – K (z 4.5) 3.5 m. T không nằm trước K theo z (K x −5…9, T x −14…−6): tháp đổ +z **không** đè K (bài sai chỉ cho % thấp, không OOPS — tránh hai bài học chồng nhau).
Net dựng rào trước mỗi khối K quay về tâm bãi (0, −1) → rào nằm dọc mặt z− của K, đúng phía dãy kho.

## 5. Kết cấu
- T `stiff-tip` n 1 pierTnt 4: 4 TNT trụ giữa mặt x+ → đổ +x đè W1, W2.
- W1/W2 gạch giòn (`shatter` thấp như L13 lõi 3.5) → nhiều mảnh văng ngang khi bị đè: **đích là không Net thì K hỏng 1–8 %, OOPS ở 20–40 % lượt**; có Net thì K ≤ 1 %.
  Nếu Unity không bao giờ OOPS khi không Net → thu lối đi 3.5 → 2.5 m; luôn OOPS → nới 3.5 → 4.5 m (không để màn dạy thành bẫy).
- Mảnh chỉ hình (Debris U-78, Spall/Knock) không có vật lý → không tính hỏng K; chỉ `sim.frags` + khối thật mới làm K hỏng.
- Không `hit7` / `drop7` / `layer7`.

## 6. Chuỗi wow (lời giải mẫu)
Bật Net. Đợt 1: 4 TNT trụ giữa mặt x+ T → tháp đè W1, W2 (≥ 85 %), mảnh dội vào lưới. Còn W2 đứng: 3 TNT. Tổng ≈ 4–7 / 22 + 1 Net.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy; K 0 % |
| 2 | lời giải mẫu **có Net** ≥ 10 lượt | 10/10 thắng, TB ≥ 90 %, K ≤ 1 % |
| 3 | lời giải mẫu **không Net** ≥ 10 lượt | K hỏng TB 1–5 %, OOPS 2–4 / 10 (Net có ích thật) |
| 4 | thẻ Unlocked Safety Net + ép dùng lần đầu (U-23b) | hiện 1 lần, chip Net sáng, BLAST dựng rào |
| 5 | bot thường (U-57; bot chưa dùng booster → đo cả có/không Net nếu thêm được) | 80–90 % thắng lần đầu (có Net) |
| 6 | khung / bãi / occ45 / perf | như U11; K trong khung |
| 7 | phê | tháp đổ dọc dãy, mảnh dội vào rào thấy rõ ở góc mở màn |

## 8. Điểm mở
- Rào Net cao 2.4 m: đống gạch đổ cao hơn có thể vượt rào → nếu cổng 2 không đạt (K > 1 % có Net), hạ W1/W2 15 → 13 m hoặc nới lối đi; **không** đổi `NetUp` (code booster như web).
- Rào chỉ có collider, có hình chưa? (`NetUp` chỉ thêm `BoxCollider`) → Gemini kiểm phần nhìn của lưới (U-23v/U-77c); nếu không thấy lưới thì bài học không đọc được → mở việc art.
</content>
</invoke>
