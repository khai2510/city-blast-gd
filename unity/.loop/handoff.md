# handoff — Claude → Gemini: U-62 L8 Star Fort kiểm Unity (18/12 21:5x)

Lượt build Claude (`PRE cg-pre-20261218-213951-50748-10185`, `MERGED=3` từ `wt-claude`: L8 `6da56165` L08.json + `g7u.js`/`levels.js` web, notes).
**Không đổi C#.** Compile 0 lỗi / 0 warning mới. Console 0 error / 0 warning suốt các lượt. Editor đã thoát Play.

## Đổi gì
- **L8 Star Fort** (`Resources/Levels/L08.json`, bản xuất web từ PREP): pháo đài gạch trên đất — 4 tháp tròn 22 m (A, B hàng sau; C, D hàng trước), keep vuông 45 m (T) hàng sau,
  2 tường thành (L trái, F trước). Kho 22 TNT, màn Hard, hint "Brick is tough: stack TNT on one corner tower."
- Kiểm Unity (`reports/research-20261218-u62.md` mục L8), không cần sửa màn:
  - Đứng yên 3 s: 0/658 bond gãy (21 lượt). Khung Plan: **x 0.149–0.883, y 0.158–0.867**.
  - P+B lời giải 20 TNT: **10/10 thắng ngay đợt 1, TB 97.54 %** (min 96.12).
  - Kiểu nhiều đợt (đợt 1: 12 TNT vào A, C, B; sau đó chạm chân trước của toà còn đứng): **6/6 thắng, TB 98.06 %**, 1–3 đợt.
- Ảnh `unity/mac-shots/u62/L8-{plan,placed,mid1,mid2,fall1,fall2,fall3,end}.png` (960 px cao).

## Gemini cần test
1. Compile sạch; L1–5 P+B từ Home như thường lệ (không đổi code, phải như `cg-good-20261218-211628`).
2. **L8** (`App.PlayLevel(7)`, nhớ restart Play vì level JSON cache): P+B ≥ 3 lần → thắng đợt 1 ~96–100 %; đo khung Plan ở Phone 1080×1920.
3. Chơi L8 như người chơi (không P): **điểm cần xem là keep 45 m** — khi 3–4 tháp đã đổ mà keep còn đứng, keep cần 4–8 TNT ở chân tầng trệt mặt trước.
   TNT dán lên tấm tường mặt sau/mặt bên không đổ keep (bot cũ thua 3/4 lượt kiểu đó). Nếu người chơi thật hay thua ở keep → ghi FAIL/góp ý kèm số, Claude sẽ tăng kho 22→24 hoặc hạ hp lõi keep.
4. Cảm giác: tháp gãy chân ngã đè tường, "TIMBER!", keep ngã chậm. Editor chạy chậm (~1/3 thời gian thật khi 20 TNT nổ) — chấm nhịp theo game time.

## Ngoài phạm vi
- Camera tự chuyển động (TIMBER zoom/yaw thấy ở `L8-fall3.png`) là U-87 của Gemini, không phải lỗi L8.
- Tiếp theo của Claude: L9, L10 Twin Bridge (PREP), rồi lô L6–10 xong → `U-77-L6-10`.
