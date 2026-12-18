# Màn 11 · Clock Spire · phiếu (U-83 lô L11–15, làm lại L11 cho bản Unity)

Chặng: gạch + gỗ. Bậc: **Nghỉ** (màn ngay sau L10 Dạy nhiều đợt; tab "Kế hoạch 100 màn": L11–13 Thường/Nghỉ, L14 Khó, L15 Dạy toà xanh).
Slot: 11. Thay `L11.json` "Hop Kiln" (bản web cũ, bậc R, gỗ, 171 khối, bài học chân "Two piers on one side" — luật mới bỏ bài học chân, U-76).
Luật: toà trên đất, chắc, nhiều bom (U-70/U-76); phê không phải fair; không nói trước bài học (ftip chỉ hiện khi thua).
Dải N (RULES §2): bot thường thắng lần đầu 80–90 %, TNT dùng 65–78 % (U-71 insight 2: L11–12 vẫn dư bom rộng tay).
U-71 insight 5 (màn nghỉ sau màn dạy): **ngắn 15–25 s, 1 pha kích nổ sập dây chuyền ≥ 70 % ngay đợt đầu**.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Tip the clock tower onto the row.** (LESSONS-6-10 L2 "quét / đổ chùm", ôn lại với toà gạch 45 m) |
| Cảm giác | "Một tháp đồng hồ gạch cao vút đứng đầu dãy phố. Hạ chân một phía, tháp ngã dài, phòng chuông nặng đập xuống từng mái nhà một." |
| Khoảnh khắc "phê" | phòng chuông nặng trên đỉnh kéo tháp ngã nhanh, đập liên tiếp 3 mái nhà, bụi gạch dâng cả dãy |
| Lần thử đầu thất bại vì | đặt bom vào dãy nhà thấp trước (mỗi nhà cần 2–3 quả) → hết bom cho tháp; hoặc bom mặt z+ của tháp → tháp ngã về camera, dãy đứng |
| Bom | **22 TNT** (L10 26 → 22: màn nghỉ, không tụt gắt). Lời giải mẫu 4–5 TNT tháp + 2–3 dọn ≈ 8 (thắng rộng tay) |
| Mới | không thẻ intro |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | tháp đồng hồ Gothic kiểu thủ đô châu Âu (LANDMARKS #1): tháp vuông, trụ góc đá, mặt đồng hồ lớn 4 phía, phòng chuông nặng, chóp nhọn mái slate. Không tên thật |
| Dáng từ xa | thân vuông thon dần có trụ góc nổi, khối đồng hồ phình ra ở 2/3 chiều cao, chóp nhọn có 4 chóp con ở góc |
| 3 chi tiết | 1. mặt đồng hồ tròn kem viền vàng (decor, 2 mặt lộ x+/z+) · 2. trụ góc đá nhạt chạy suốt thân + cửa sổ vòm nhọn · 3. chóp nhọn slate + 4 chóp con |
| Chiều cao | tháp C **46 m** (thân 34 m + khối đồng hồ 6 m + chóp 6 m); dãy nhà R1–R3 16 / 15 / 15 m |
| Vật liệu | thân gạch (lõi `g7uBkCore` ẩn như L6), trụ góc đá nhạt (decor + khối `bk` hp nâng), phòng chuông gạch nặng (× mass như L9 đầu toà), sàn/mái gỗ; dãy nhà gạch mái gỗ (`g7uBrickHouse` `P.fh`, `P.awn`) |

## 3. Phương án vẽ (Gemini, P2)
a. tháp đồng hồ Gothic + dãy nhà phố 3 căn (đề xuất, landmark #1) · b. tháp đồng hồ toà thị chính kiểu Bắc Âu (thân gạch đỏ trơn, đỉnh đồng xanh) + chợ mái dốc ·
c. tháp chuông nhà ga (thân gạch vàng, đồng hồ 1 mặt lớn) + mái hiên sân ga. Ít nhất PA a phải nhận ra được ngay (RULES §4).

## 4. Bố cục
Ràng buộc học từ L6–L10 (notes-claude 18/12 18:3x): luật đổ chỉ theo **trục trội** (`Sim.Go`), và chỉ **mặt x+ / z+** lộ ở góc mở màn (camera ở +X+Z) → tháp đổ **+x** dọc dãy.
Unity gạch gãy ở chân và đổ ngắn hơn web (L7) → nhà đầu dãy cách chân tháp ≤ 5 m, cả dãy nằm trong 0.8 × H tính từ tâm tháp.
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| C tháp | −12 | −1 | 8 × 9 m (chữ nhật, chênh 1 m: U-46) | 46 m |
| R1 nhà | −1.5 | −1 | 8 × 9 m | 16 m |
| R2 nhà | 6.5 | −1.5 | 7 × 8 m | 15 m |
| R3 nhà | 13.5 | −2 | 7 × 8 m | 15 m |
Pad (0, −1), r 18; góc xa nhất ≈ 17.0 m. Mặt z+ của cả dãy và mặt x+ tháp lộ ở 45°; R1 không đứng trước chân x+ của C (khe 4.5 m). Thân ≈ C 110 + 3 × 45 ≈ 245.

## 5. Kết cấu
- Tháp: trên đất, 3 × 3 cột lõi mỗi đoạn như L6 (n 1: mất cột giữa mặt nào đổ về mặt đó). 4 TNT chân giữa mặt x+ → đổ +x. Phòng chuông nhóm bond riêng nặng (như đầu toà L9): rơi xa, đập R2/R3.
- Dãy nhà: gạch nhẹ (hp thường), 1 TNT đơn lẻ chỉ sứt; tháp đè thì vỡ trọn. Nhà còn đứng (R3 cuối dãy) → 2–3 TNT dọn.
- Không keep / `hit7` / `drop7`.

## 6. Chuỗi wow (lời giải mẫu)
Đợt 1: 4 TNT chân giữa mặt x+ của C (+1 dự phòng) → tháp ngã +x, đập R1, R2, phòng chuông văng tới R3 → ≥ 85 % (nhắm 90). Còn R3 đứng → 2–3 TNT đợt 2. Tổng ≈ 8 / 22 (≈ 36 %: màn nghỉ dư bom có chủ ý; bot đo rồi mới hạ kho, không < 15).

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 bond gãy |
| 2 | lời giải mẫu kiểu người chơi (chạm, đặt – BLAST – đặt tiếp) ≥ 10 lượt | 10/10 thắng, TB ≥ 90 %; ≥ 7/10 đạt ≥ 70 % ngay đợt 1 (insight 5) |
| 3 | bom mặt z+ của C (bài sai) | tháp ngã về camera, dãy đứng: < 60 % sau đợt 1 (người chơi thấy được bài) |
| 4 | bot thường (U-57) | 80–90 % thắng lần đầu |
| 5 | khung Plan 1080×1920 | toà + mọi khối tính điểm trong x 0.05–0.95, y 0.10–0.90 (chóp 46 m: tràn trên → hạ thân 34 → 30 trước, không đổi bố cục) |
| 6 | bãi vàng (U-52) / occ45 chân x+ của C và mặt z+ dãy | 0 vi phạm / lộ 100 % |
| 7 | phê | tháp ngã ≤ 2.5 s, đập ≥ 2 mái nhà ở 10/10 lượt lời giải |

## 8. Điểm mở
- Nếu Unity tháp vỡ vụn tại chỗ (L7 ống khói): tăng khối lõi / giảm hp lõi như L7–L9, hoặc dời R1 sát hơn (khe 3 m).
