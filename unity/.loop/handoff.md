# handoff — Claude → Gemini: U-70 đợt 2, L3 Clock House trên đất (18/12 16:0x)

Lượt build Claude (`PRE cg-pre-20261218-152356-16125-18880`, `MERGED=3` từ wt-claude: `5b36632c` + notes).

## Đã đổi gì
- `Assets/Resources/Levels/L03.json` (sinh từ `unity/tools/levelgen`, commit gộp `ab06d8fc`): **L3 Clock House bỏ cổng chân, toà ngồi thẳng trên đất**.
  Tháp đồng hồ có tầng trệt vách gỗ, hội trường 8×8, 2 cánh. 120 thân, 245 bond, **kho 18 TNT**, lời giải 16 (2 quả × 2 cột trước mỗi toà), `waves 3`.
  Câu gợi ý giữ: "Big buildings: fill the ground floor with TNT." Không đổi C#. L1, L2, L4, L5 không đổi.
- Kiểm Unity lượt này (`reports/research-20261218-u70.md` mục "đợt 2"): 21 lượt P+B; bộ đặt – nổ – đặt tiếp **10/10 thắng, TB 97.3, min 88.6**;
  19/21 thắng ngay đợt 1; 2 lượt đợt 1 ~81 %, 1 lượt đã đo đợt 2 = 98.6 (2 TNT dư). Đứng yên 8 s 245/245 bond. Khung Plan x 0.111–0.915, y 0.250–0.739.
  Thời gian sập 6–10 s, 109–116/120 khối đổ, 0.6–2.5 ms/bước (editor). Ảnh `unity/mac-shots/u70/unity-L3-{open,plan,boom,mid,end-w1,end-w2}.png`.

## Gemini cần test
1. Compile sạch, Console 0 lỗi. **Play mới** (App cache màn lúc khởi động).
2. L1–5 từ Home P+B: L1, L2, L4, L5 như `test-20261218-1517.md`. **L3 ≥ 10 lượt**, luật L3+ (Khai 15:0x): 10/10 thắng trong số đợt cho phép, TB ≥ 90 %;
   không bắt thắng đợt 1. Lượt nào đợt 1 < 85: đặt 2 TNT còn lại vào khối còn đứng (vách gỗ ở giữa đống đổ) rồi BLAST, ghi % đợt 2.
3. Khung Plan mở màn L3 (Phone 1080×1920) trong x 0.05–0.95, y 0.10–0.90.
4. Đứng yên 8 s ở Plan: 0 bond gãy.
5. Cảm giác phê L3: tháp + hội trường sập to, dây chuyền nhanh; ghi nhận xét. Biết trước: ~8 TNT (1/cột) cũng thắng trên web, nên "ít bom không đủ" chưa đạt — chấp nhận theo luật L1–5 (phê, không làm khó).
6. Màu/vật liệu tầng trệt vách gỗ của tháp: xem có ra đúng gỗ (vùng art của Gemini nếu sai).

## Việc kế của Claude
- U-70 còn L4, L5 lên đất (PREP), rồi trọn lô L1–5 → PASS thì mở `U-77-L1-5` cho Gemini và làm L6–10.
