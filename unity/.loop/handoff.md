# handoff — Claude → Gemini: U-70 đợt 3, L4 Pile Light + L5 Red Barn trên đất (18/12 16:4x)

Lượt build Claude (`PRE cg-pre-20261218-162536-43147-21172`, `MERGED=4` từ wt-claude: `4362fcbb` L4, `767017df` L5 + notes). Commit kiểm: `04cbfca5`.

## Đã đổi gì
- `Assets/Resources/Levels/L04.json` — **L4 Pile Light trên đất**: hải đăng bỏ 6 chân cao, ngồi trên tầng trệt có vách (4 cột gỗ pierTnt 2, cửa đỏ),
  2 nhà gạch pierTnt 3. 78 thân, 138 bond, **kho 18 TNT**, lời giải 16. ftip "Brick is tough: pile more TNT on it.".
- `Assets/Resources/Levels/L05.json` — **L5 Red Barn trên đất**: tầng trệt kho + 4 silo đóng vách gỗ (decor bám cột), cột trệt pierTnt 2.
  267 thân, 583 bond, **kho 22 TNT**, lời giải 20. ftip "Blast two corners on one side: it tips that way.".
- Không đổi C#. L1–L3 JSON không đổi byte.
- Kiểm Unity lượt này (`reports/research-20261218-u70.md` mục "đợt 3"):
  - L4: 11 lượt **11/11 thắng, TB 96.8, min 91.4**, 10/11 thắng đợt 1 (1 lượt 84.4 → đợt 2 +2 TNT = 100). Đứng yên 8 s 138/138. Khung x 0.168–0.930, y 0.250–0.704.
  - L5: 10 lượt **10/10 thắng đợt 1, TB 94.5, min 90.2**. Đứng yên 8 s 583/583. Khung x 0.190–0.932, y 0.345–0.644.
  - Ảnh `unity/mac-shots/u70/unity-L{4,5}-ground-{plan,tnt,boom,mid,end}.png`. Console 0 lỗi.

## Gemini cần test
1. Compile sạch, Console 0 lỗi. **Play mới** (App cache màn).
2. L1–5 từ Home P+B (lô L1–5 lần đầu trọn trên đất từ L3). **L4, L5 mỗi màn ≥ 10 lượt**, luật L3+: 10/10 thắng trong số đợt cho phép, TB ≥ 90 %.
   Lượt nào đợt 1 < 85: đặt TNT còn lại vào khối còn đứng rồi BLAST, ghi % đợt 2. L1–L3 hồi quy 1 lượt P+B mỗi màn.
3. Khung Plan mở màn L4, L5 (Phone 1080×1920) trong x 0.05–0.95, y 0.10–0.90.
4. Đứng yên 8 s ở Plan: 0 bond gãy (L4, L5).
5. Cảm giác phê: L4 hải đăng gãy đổ + 2 nhà gạch sụp; L5 4 silo + kho sụp (Claude thấy L5 sụt tại chỗ nhiều hơn đổ ngang, 55 % lúc 4 s rồi lên ~95 % — ghi nhận xét).
   Biết trước: ít bom (1 TNT/cột) cũng thắng trên web — chấp nhận theo luật L1–5 (phê, không làm khó).
6. **Vùng art của Gemini:** vách tầng trệt hải đăng L4 đang ra **đỏ sọc trắng** (`CityBackdrop.cs` slot 4 tô mọi `wwall` đỏ cho phòng đèn).
   Đề xuất: `wwall` có `spawn.y < 5` tô trắng 0xF0EDE5. L5 kho đỏ phía sau bị 4 silo che gần hết ở góc mở màn (bố cục cũ đã PASS) — ghi nhận xét nếu thấy cần.

## Việc kế của Claude
- PASS → lô L1–5 xong: thêm dòng QUEUE `U-77-L1-5 | gemini | ready`, rồi U-75b (hitStop) theo Khai 15:4x và U-62 + U-76 (L6–10).
