# Màn 10 · Twin Bridge · phiếu (U-62 / U-76, làm lại L10 cho bản Unity)

Chặng: gỗ + gạch. Bậc: **Dạy — Nhiều đợt nổ** (Khai chốt 17/12; thẻ `Economy` "Blast again!" có sẵn). Slot: 10. Thay `L10.json` "Fire Lookout"
(bản cũ `rules {}`, 12 TNT thắng gọn 1 đợt, không dạy gì về nhiều đợt).
Luật: toà trên đất, chắc, nhiều bom (U-76). Dạy: người chơi **thấy ngay** phần đợt 1 chưa với tới (U-71 insight 4: "lá chắn trước / mở sau").
Dải: 80–90 % thắng, TNT dùng 70–80 %; đợt 1 phải có pha sập lớn (~45–60 %), đợt 2 lên ≥ 90 %.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu (ftip) | **Clear the front, then blast again.** (LESSONS-6-10 L3 "Phá trước, mở sau") |
| Cảm giác | "Một dãy chợ vòm gạch che chân hai toà tháp đôi nối cầu. Đợt 1 sập dãy chợ, lộ chân tháp; đợt 2 hạ tháp đôi, cầu gãy giữa." |
| Khoảnh khắc "phê" | đợt 2: hai tháp đổ vào nhau, cầu nối gãy đôi rơi xuống đống gạch chợ |
| Lần thử đầu thất bại vì | đặt hết bom vào chợ đợt 1 (còn ít cho tháp) hoặc cố đặt bom sau chợ (không với tới chân tháp: chân bị chợ che, R9 chọn khối chợ) |
| Bom | **26 TNT**, `waves` 3 (đặt – BLAST – đặt tiếp). Đợt 1 mẫu 8, đợt 2 mẫu 11 → 19 dùng (73 %) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng | tháp đôi nối cầu ở trên cao (LANDMARKS #7), phiên bản gạch đầu thế kỷ 20 (hai tháp vuông mái chóp, cầu kính-thép-gỗ tầng 8) đứng sau một dãy chợ mái vòm gạch |
| Dáng từ xa | hai tháp cao giống nhau, một nhịp cầu ngang nối giữa, phía trước là dải chợ vòm thấp dài |
| 3 chi tiết | 1. cầu nối kín có cửa sổ ở tầng 8 · 2. mái chóp nhọn hai tháp · 3. dãy vòm cuốn gạch của chợ, mái hiên sọc |
| Chiều cao | tháp T1, T2 **45 / 45 m**; cầu ở 28–32 m; chợ M 14 m |
| Vật liệu | tháp gạch + sàn gỗ; cầu gỗ + kính (`glass`, nhẹ); chợ gạch vòm, mái gỗ |

## 3. Phương án vẽ (Gemini, P2)
a. tháp đôi nối cầu + chợ vòm (đề xuất, landmark #7) · b. cổng thành 2 tháp + nhà gác cổng (lá chắn là tường thành) · c. nhà ga 2 tháp đồng hồ + mái hiên sân ga.

## 4. Bố cục
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T1 | −7 | −7 | 8 × 9 m | 45 m |
| T2 | 7 | −9 | 8 × 9 m | 45 m |
| Cầu B | giữa T1–T2 | | 6 m dài × 4 m rộng, tầng 28–32 m | — |
| M chợ | 1 | 3 | 26 × 7 m (dài theo x), **ngay trước chân hai tháp** | 14 m |
Chợ cao 14 m che phần chân tháp (0–10 m) ở góc mở màn: **đây là chủ ý** (khác luật occ45 thường): occ45 ghi "chân tháp bị chợ che" cho Plan,
nhưng **sau khi chợ sập** (ảnh sau đợt 1) chân tháp phải lộ ≥ 3/4 ở cả hai tháp. Pad (0, −3), r 21. Thân ≈ 2 × 110 + 20 + 80 = 320.

## 5. Kết cấu
- Chợ M: gạch vòm, 6–8 TNT sập trọn (≈ 35 % điểm) — đợt 1 sập lớn, đã mắt.
- Tháp: trên đất, gạch, 4–6 TNT chân một phía → đổ về phía đó. Cầu nối là bond giữa hai tháp: tháp 1 đổ kéo cầu gãy, tháp 2 nghiêng theo
  (không đổ hẳn: vẫn cần bom). Đổ hai tháp vào nhau (phá chân phía trong) → cầu gập, phê nhất.
- Chân tháp không đặt được TNT khi chợ còn đứng (chợ chắn mặt trước; mặt sau không thấy từ góc camera, xoay camera mở ở 16) → bắt buộc 2 đợt.
- Không keep, không `hit7`/`drop7`.

## 6. Chuỗi wow (lời giải mẫu)
Đợt 1: 8 TNT dọc chân chợ → chợ sập, lộ chân tháp (~40–50 %). Thẻ "Blast again!" lần đầu.
Đợt 2: 5 TNT chân trong T1 + 5 TNT chân trong T2 (+1 dọn) → hai tháp đổ vào nhau, cầu gãy → ≥ 90 %. 19 / 26.

## 7. Tester / cổng (Unity)
| # | Bài | Ngưỡng |
|---|---|---|
| 1 | đứng yên 8 s | 0 gãy |
| 2 | lời giải 2 đợt ≥ 10 lượt | 10/10 thắng, TB ≥ 90 %; đợt 1 ≥ 35 % và có sập lớn |
| 3 | đặt hết 26 vào đợt 1 (bot dồn) | < 85 % (không thắng 1 đợt chỉ bằng chợ) |
| 4 | bot thường nhiều đợt | 80–90 %, TNT dùng 70–80 % |
| 5 | khung Plan (tháp 45 m) / perf | như U6; occ45 đo **sau đợt 1** cho chân tháp |
| 6 | thẻ "Blast again!" | hiện đúng lần đầu sau đợt 1 ở L10 (logic có sẵn) |

## 8. Điểm mở
- Nếu R9 (hỗ trợ chạm 22 pt) cho chọn được chân tháp qua khe chợ → 1 đợt thắng được: thu khe chợ ≤ 1 m hoặc chợ cao 16 m.
