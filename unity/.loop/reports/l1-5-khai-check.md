# Gói gửi Khai kiểm L1–5 làm lại (U-60), Claude 18/12 13:3x

Bản chơi: `cg-good-20261218-130815-19755-25188` (commit `29a71b8e`, test PASS `reports/test-20261218-1308.md`).
Không có thay đổi Assets nào sau tag này. Mở Unity CityBlastU → Play → Home → L1…L5.

**Tóm tắt (đọc mục này là đủ):**
- **L1–L4 xong theo đủ chuẩn**: phê (bot 10/10 thắng đợt 1, TB 91.9–96.7 %), bãi vàng đạt, khung hình đạt, khớp bản vẽ 13/13 toà, điểm kiến trúc 24–25/25.
- **L5 cần Khai chọn 1 trong 2** (mục "Câu hỏi cho Khai"): game đang chạy **Red Barn** (bản cũ, phê 92.9 %, nhưng không khớp bản vẽ Octagon Farm: kiến trúc 1/5 ở mục "khớp bản vẽ").
  Bản Octagon Farm dựng theo bản vẽ đổ được 89.5 % trên web nhưng chỉ **47.9 % trên Unity** (silo sụt thẳng, kho không sập), nên phải làm lại phần vật lý (U-42b, ước 2–3 lượt).

## 1. Bảng số từng màn

Bot U-57 (`BotBench` trên vật lý Unity, 10 lượt casual + 3 expert, `reports/bots-20261218.md`, số thô `metrics/bots.csv`).
Khung hình và % đợt 1 lần chấm cuối: `reports/test-20261218-1308.md`. Khớp bản vẽ (U-51) và kiến trúc (U-59): `reports/u43-u51-u59-20261218.md` (Gemini chấm).

| Lv | Tên | Bậc (spec) | Ra mắt | Thắng đợt 1 (10 lượt) | TB % (min) | TNT dùng | Bãi | Khung Plan x / y | Khớp bản vẽ (U-51) | Kiến trúc (U-59) |
|---|---|---|---|---:|---|---:|---|---|---|---|
| L1 | Pillar Stage | T, chạm đúp | gỗ | 10/10 | 94.3 (90) | 77 % | PASS | 0.069–0.912 / 0.223–0.790 | KHỚP 2/2 toà | 25/25 |
| L2 | Spire Belfry | T, thẻ BLAST | gỗ | 10/10 | 95.2 (89) | 73 % | PASS | 0.099–0.846 / 0.200–0.737 | KHỚP 4/4 | 24/25 |
| L3 | Clock House | T | gỗ | 10/10 | 91.9 (86) | 77 % | PASS | 0.114–0.874 / 0.201–0.754 | KHỚP 4/4 | 24/25 |
| L4 | Pile Light | N | **gạch (mới)** | 10/10 | 96.7 (92) | 78 % | PASS | 0.191–0.930 / 0.233–0.741 | KHỚP 3/3 | 25/25 |
| L5 | Red Barn (thay Octagon Farm) | N, rương 5/5 | gỗ + gạch | 10/10 | 92.9 (87) | **56 %** | **FAIL** 1 khối +3.2 m (nhóm A) | 0.190–0.932 / 0.346–0.645 | **KHÔNG KHỚP** | **15.5/25** (khớp bản vẽ 1/5) |

- Chuẩn khung hình (Khai 18/12): x 0.05–0.95, y 0.10–0.90 ở góc Plan, Phone 1080×1920 → 5/5 đạt.
- Chuẩn phê (Khai 18/12 11:5x): TB ≥ 90 %, ≥ 9/10 thắng đợt 1 → 5/5 đạt. Expert 3/3 ở cả 5 màn. Đứng yên (cổng 1) 0.0 % ở cả 5 màn.
- Theo "Ba điều" mục 1, bậc Dễ/Thường có dải thắng lần đầu 80–90 % và TNT 70–80 %. L1–5 đang **100 %**, cao hơn dải, vì luật phê 18/12 cho L1–5 đè lên dải này.
  Spread (rải bom ngẫu nhiên) L2–5 là EASY 96–99 %, L1 là WALL 13 %: L1 phải bắn vào cột mới đổ, đó là bài học của màn này.
- Cổng 3/4 (3 quả tốt nhất / nửa số bom) FAIL ở L2–5. Hai cổng này dành cho màn khó; ở màn phê thì FAIL là đúng ý (nửa số bom vẫn đổ được).

## 2. Ảnh: bản vẽ chọn · mở màn · giữa sập · kết màn

Ảnh game 540×960 render `Camera.main` (không UI), bản `29a71b8e`: `unity/mac-shots/29a71b8e/`. Ảnh có UI của Gemini: `unity/mac-shots/u43/`.

| Lv | Bản vẽ chọn | Mở màn (Plan) | Sau nổ | Kết màn |
|---|---|---|---|---|
| L1 | ![](../../levels-gd/U1/pillar-stage-elevation.png) | ![](../../mac-shots/29a71b8e/L1-plan.png) | ![](../../mac-shots/29a71b8e/L1-mid.png) | ![](../../mac-shots/29a71b8e/L1-end.png) |
| L2 | ![](../../levels-gd/U2/spire-belfry-elevation.png) | ![](../../mac-shots/29a71b8e/L2-plan.png) | ![](../../mac-shots/29a71b8e/L2-mid.png) | ![](../../mac-shots/29a71b8e/L2-end.png) |
| L3 | ![](../../levels-gd/U3/clock-house-elevation.png) | ![](../../mac-shots/29a71b8e/L3-plan.png) | ![](../../mac-shots/29a71b8e/L3-mid.png) | ![](../../mac-shots/29a71b8e/L3-end.png) |
| L4 | ![](../../levels-gd/U4/pile-light-elevation.png) | ![](../../mac-shots/29a71b8e/L4-plan.png) | ![](../../mac-shots/29a71b8e/L4-mid.png) | ![](../../mac-shots/29a71b8e/L4-end.png) |
| L5 | ![](../../levels-gd/U5/octagon-farm-elevation.png) (Octagon Farm, chưa có trong game) | ![](../../mac-shots/29a71b8e/L5-plan.png) (Red Barn) | ![](../../mac-shots/29a71b8e/L5-mid.png) | ![](../../mac-shots/29a71b8e/L5-end.png) |

Concept + mặt bằng + 3 phương án mặt đứng mỗi màn: `unity/levels-gd/U1..U5/` (lý do chọn: mục "Phương án chọn" trong `2-ART.md`).

## 3. Câu hỏi cho Khai

1. **L5: giữ Red Barn hay làm Octagon Farm?**
   - (a) **Giữ Red Barn** (mặc định đang chạy): phê đạt, chơi được ngay. Nhưng nó không theo bản vẽ U5 (P4 và "Ba điều" mục 3 không đạt) và không phải công trình nổi tiếng.
     Nếu chọn (a), Claude sẽ chỉnh thêm 2 lệch nhỏ: bớt 1 TNT để TNT dùng về 70–80 %, và kéo khối +3.2 m vào bãi. Sau đó đo lại 10 lượt.
   - (b) **Làm Octagon Farm (U-42b, Claude đề xuất)**: đúng bản vẽ PA2 20/20. Phải làm lại vật lý silo, vì lõi silo nằm trên đất chỉ được tính nửa điểm và kho bát giác không sập trên PhysX.
     Ước 2–3 lượt build + 10 lượt đo. Trong lúc làm, game vẫn chạy Red Barn.
   - Claude nghiêng về **(b)**: L5 là màn có rương 5/5, nên có toà đẹp nhất trong 5 màn đầu.
2. **Duyệt L1–L4** (chơi thử từ Home): phê / nhìn đẹp chưa? Có toà nào cần sửa hình không?
3. Dải "Ba điều" mục 1 (thắng lần đầu 80–90 %) và luật phê 18/12 (≥ 9/10) mâu thuẫn ở L1–5. Claude đang hiểu là luật phê thắng cho L1–5, còn dải 80–90 % áp từ L6. Đúng không?

## 4. Còn mở (không chặn L1–4)
- Góp ý của Gemini (U-51) cho L3: vài bậc trang trí `g7uRoof` trên mái A cắt nhẹ qua tấm mái nghiêng. Chỉ là trang trí, Claude sửa chung lượt L5.
- L6–10 (U-62) bắt đầu sau khi Khai trả lời gói này.
