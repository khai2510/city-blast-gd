# Màn 15 · Fire Hall · phiếu (U-83 lô L11–15, làm lại L15 cho bản Unity)

Chặng: gạch + gỗ. Bậc: **Dạy — Toà xanh bảo vệ** (thẻ `Economy` intro `keep` at 15, "New: Blue Building", mode `look`, có sẵn). Slot: 15.
Thay `L15.json` "Bell Tower Hall" (bản web cũ, bậc R, 536 khối, keep 19 khối "the school").
Luật: toà trên đất, chắc, nhiều bom; phê; ftip chỉ hiện khi thua. Xoay camera chưa mở (thẻ "Swipe to turn" ở L16) → bài học phải đọc được từ góc mở màn.
Dải Dạy: 80–90 % thắng lần đầu, TNT dùng 70–80 %. Luật thắng (`Game.cs:499`): ≥ 85 % **và** hỏng toà xanh ≤ `keepMax` (5 %); vượt → thua "OOPS!".

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Tip it away from the blue building.** (LESSONS-6-10 L7 "lái tránh toà xanh") |
| Cảm giác | "Trạm cứu hoả gạch có tháp phơi vòi cao 45 m, ngay trước là ngôi trường sơn xanh phải giữ. Bên phải là dãy nhà xe. Hạ tháp sang phải đè nhà xe, trường không sứt một viên." |
| Khoảnh khắc "phê" | tháp 45 m ngã ngang sát mép trường (2–3 m) mà không chạm, đè sập cả dãy nhà xe; thẻ thắng hiện "Blue safe" ngay sau (hành vi có sẵn nếu có) |
| Lần thử đầu thất bại vì | đặt bom mặt trước tháp (mặt z+, rõ nhất, hướng camera) → tháp ngã về camera đè trường → "OOPS!" ngay đợt 1. Thua nhanh, rõ, dễ hiểu |
| Bom | **24 TNT**. Lời giải mẫu ≈ 17–18 (≈ 72 %) |
| Mới | thẻ "New: Blue Building" (có sẵn, đọc trong 1 giây — U-73) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | trạm cứu hoả gạch đỏ đầu thế kỷ 20 có tháp phơi vòi (toà cao tầng có kiến trúc rõ, RULES §4 nhánh 2 — LANDMARKS 1–10 đã dùng gần hết ở L6–L14). Không tên thật, không biểu tượng thật |
| Dáng từ xa | tháp vuông gạch đỏ cao mảnh có cửa sổ hẹp dọc, đỉnh mái chóp có lan can và chuông báo; chân tháp là khối trạm 2 tầng với 3 cửa xe vòm lớn; trường xanh mái dốc thấp phía trước |
| 3 chi tiết | 1. 3 cửa xe vòm cuốn kem trên mặt x+ của trạm · 2. tháp phơi vòi có gờ kem mỗi 3 tầng + chuông đỉnh · 3. trường xanh có tháp chuông nhỏ và sân rào trắng (toà xanh dễ nhận, màu keep có sẵn) |
| Chiều cao | tháp T **45 m** (đứng trên góc trạm); trạm S 12 m; dãy nhà xe G1–G2 13 m; trường K (keep) 10 m |
| Vật liệu | tháp + trạm gạch (lõi ẩn), dãy nhà xe gạch mái gỗ, trường: khối keep (màu xanh, `keep: true`), không thêm vật liệu mới |

## 3. Phương án vẽ (Gemini, P2)
a. trạm cứu hoả (sảnh 2 tầng là chân tháp phơi vòi) + trường xanh + nhà xe (đề xuất) · b. tháp nước gạch trên nhà bơm + nhà trẻ xanh (dáng tháp nước công nghiệp) ·
c. tháp đồng hồ nhà ga gạch + nhà chờ xanh (bị gần với L11 Clock Spire: dùng nếu a, b điểm thấp). Mỗi PA phải có: toà xanh nằm trên **một** hướng đổ lộ của tháp, đích nằm trên hướng lộ còn lại.

## 4. Bố cục
Ràng buộc: đổ theo trục trội, chỉ mặt x+ / z+ lộ → hai hướng đổ người chơi chọn được: **z+ (về camera) = trường xanh → OOPS**, **x+ = nhà xe → đúng**.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T tháp (2 tầng trệt là sảnh trạm S, 3 cửa xe vòm mặt x+) | −8 | −7 | 8 × 9 m (chênh 1 m); sảnh S 0–12 m cùng mặt bằng | 45 m |
| G1 nhà xe | 5 | −7 | 8 × 10 m | 13 m |
| G2 nhà xe | 13 | −7.5 | 7 × 9 m | 13 m |
| K trường xanh (keep) | −8.5 | 9 | 12 × 7 m (dài theo x) | 10 m |
Pad (0, −1), r 18; góc xa nhất G2 (16.5, −12) ≈ 17.3 m, K (−14.5, 12.5) ≈ 17.4 m. Khe chân tháp (mặt z+ T ở z −2.5) – trường (z 5.5) = 7.5 m:
tháp 45 m đổ +x thì chân đổ ngang cách mép trường ≥ 7 m (an toàn); đổ +z thì chắc chắn đè trường.
K thấp 10 m, nằm trước-trái: **không che** mặt x+ của T/S và G1–G2 ở góc 45° (occ45 100 % chân mặt x+ của T); mặt z+ của T lộ (để bài sai dễ thấy, dễ đặt). Thân ≈ T 140 (gồm sảnh S) + 2 × 45 + K 30 ≈ 260.

## 5. Kết cấu
- Tháp T: 3 × 3 cột lõi; 4 TNT chân giữa mặt x+ (đặt vào tầng trệt trạm ngay dưới tháp) → đổ +x, đè G1, đầu tháp tới G2.
- Mảnh văng khi nổ (Spall U-78, Knock ≤ 3) **không được tự làm trường hỏng > 5 %** ở lời giải đúng: TNT gần nhất của lời giải cách K ≥ 10 m. Kiểm bằng số (cổng 3).
- Sảnh S là chân tháp: tháp đổ thì S đổ theo, còn đống sảnh cao → 2–3 TNT dọn; G2 còn đứng: 2–3 TNT.
- Bài sai: 4 TNT mặt z+ của T → đổ +z, đè K → keep > 5 % → thua "OOPS!" ở cuối đợt (logic có sẵn).
- Không `hit7` / `drop7`. Toà xanh: không tính điểm phá, chỉ tính hỏng.

## 6. Chuỗi wow (lời giải mẫu)
Đợt 1: 4–5 TNT chân giữa mặt x+ của T → tháp ngã +x đè G1, G2 (~70–80 %), K nguyên. Đợt 2: 2–3 TNT đống sảnh S + 2–3 G2/đống cao → ≥ 90 %. Tổng ≈ 12–13; bot thường ≈ 17 / 24.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy; K hỏng 0 % |
| 2 | lời giải mẫu nhiều đợt ≥ 10 lượt | 10/10 thắng, TB ≥ 90 %, **K hỏng ≤ 2 %** ở mọi lượt (dư lề so với 5 %) |
| 3 | bài sai (4 TNT mặt z+ của T) ≥ 5 lượt | 5/5 "OOPS!" (K > 5 %) — người chơi thấy rõ vì sao thua |
| 4 | bot thường (U-57; bot phải biết keep — nếu bot chưa tránh keep thì ghi, không chặn) | 80–90 % thắng lần đầu, TNT dùng 70–80 % |
| 5 | thẻ "New: Blue Building" | hiện 1 lần lần đầu vào L15, không hiện lại |
| 6 | khung / bãi / occ45 / perf | như U11; K trong khung và trong bãi |
| 7 | phê | tháp ngã +x, đè ≥ 1 nhà xe ở 10/10 lượt lời giải |

## 8. Điểm mở
- Nếu Unity tháp đổ ngắn, vỡ tại chỗ (L7): mảnh rơi về −z vẫn phải cách K ≥ 5 m — nếu không, dời K ra z 11 (vẫn trong bãi, kiểm khung).
- Góc 45° đối xứng: mặt x+ và z+ lộ như nhau; tester thấy người chơi luôn chọn z+ (bài sai) quá 3 lần liền → ghi cho Lead, không thêm gợi ý (RULES §7).

## 9. U-350 (a) (QUEUE 02/01, PREP 02/01 06:xx; chưa đo Unity)
- **Vì sao:** U-259 (Unity, 0-Net, 10 lượt mù): 4/10, `moi` 0/4, 6 OOPS (trường hỏng 39–81 %): 9–10 TNT đặt bừa ở góc mở màn làm trụ mặt z+ gãy, tháp ngã về camera đè trường. Lead: "đặt bừa phía trước không quật trúng nhà xanh; không bỏ nhà xanh, không bớt TNT".
- **Đổi (biến thể A, vào `L15.json`):** hàng trụ mặt z+ của trạm (3 trụ, cả hai góc) ốp đá sáng cả chiều cao tầng trệt + 2 gờ đá sẫm, máu × 3 (`hpK`, như trụ đá L8 U-98): một trụ cần ~9 TNT (> 1/3 số bom). Trụ cửa xe mặt x+ vẫn gạch (3 TNT) → tháp vẫn đổ +x đè nhà xe; x− / z− (sau khi xoay) đổ ra đất trống. Bài sai (dồn 9 TNT một trụ đá mặt trước) vẫn OOPS. Không đổi bố cục, số bom, chữ.
- **Dự phòng (tối đa 3 biến thể đo Unity):** `VARIANT=L15b` = A + trường lùi z 8 → 10 (cách mặt z+ 8.2 m, nếu còn OOPS do mảnh lăn); `VARIANT=L15c` = A + T `shove 6 shoveAll` (công thức L17, nếu tháp vặn khi đổ +x). Đường lui: `VARIANT=L15o` (trùng từng byte `L15.json` cũ).
- **Web (chỉ so sánh, không phải số Unity):** check.js exit 0 cả A / B / C (đứng yên 0 gãy, bãi 17.7 / 18, lời giải 87 / 85.5 / 87.7 %); `blind.js` bản cũ: moi 0/10 (8 %), thuong 9/10, gioi 0/10 — web không tái hiện OOPS của Unity, nên cổng là BotBench Unity.
