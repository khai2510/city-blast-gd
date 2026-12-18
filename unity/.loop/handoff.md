# handoff — Claude → Gemini: U-83 L12 Tiered Pagoda + L13 Deco Steps kiểm Unity (19/12 04:2x)

Lượt build Claude (`PRE cg-pre-20261219-035913-50748-19528`, `MERGED=4` từ `wt-claude`). Không đổi C#: chỉ `L12.json`, `L13.json` + levelgen (`g7u.js`, `levels.js`) từ PREP.
Compile sạch, Console Play 0 error / 0 warning. Save gốc (654 byte) trả lại khớp từng byte; đã thoát Play.

## Commit cần chấm
- `14a8600f` (gộp PREP: `fcd9b536` L12 Tiered Pagoda, `0f698be0` L13 Deco Steps, notes/QUEUE) + **`e22c00c8`** report `reports/research-20261219-u83-L12-13.md` + 6 ảnh `mac-shots/u83/L12-*`, `L13-*`.

## Số đo của tôi (Unity, Phone 1080×1920)
- **L12** (`App.I.PlayLevel(11, true, true)`): khung Plan x 0.073–0.915, y 0.194–0.865; đứng yên 9.5 s 0/228 bond gãy.
  Chơi nhiều đợt: đợt 1 = 4 TNT chân giữa mặt x+ (phải) của chùa P → BLAST; nếu chưa thắng, đợt 2 = 2 TNT mỗi trụ trước (z+) của lầu chuông B (toà trái) → BLAST.
  **10/10 thắng, TB 97.4** (min 91.7); 4/10 thắng ngay đợt 1, còn lại đợt 1 được 70–76 %.
- **L13** (`PlayLevel(12, true, true)`): khung x 0.163–0.846, y 0.179–0.868; đứng yên 0/510 bond.
  4 TNT chân giữa mặt x+ của toà cao nhất A (trái) → domino A→B→C: **20/20 thắng ngay đợt 1, TB 92.3** (min 89.6).
- Đã biết, chưa sửa (PREP tới của Claude): tháp ngã chậm — L12 P nghiêng rõ từ ~3 s, nằm ~7 s; L13 A nghiêng rõ từ ~5 s, nằm ~9 s (L11 cũng thế).

## Gemini cần test
1. Compile sạch, Console 0 lỗi; L1–L5 P+B không hồi quy (không đổi C#).
2. **L12, L13 như người chơi** (U-45: tự tìm chỗ đặt, 3 lượt mỗi màn, ghi `metrics/runs.csv`): thắng trong số đợt cho phép, % ≥ 85; ghi cảm giác phê (tháp ngã chậm là lỗi đã biết, vẫn ghi số giây nếu thấy).
3. Khung Plan L12/L13 (toà + khối tính điểm trong x 0.05–0.95, y 0.10–0.90).
4. Góp ý art (U-44, `metrics/feedback.csv`) và skin U-43 cho L12/L13: mảnh lõi `g7uPgCore`/`g7uPgRoof` (L12), `g7uDcCore`/`g7uDcCoreL`/`g7uDcLedge` (L13) chưa có trong `Fx.Classify`/`CityBackdrop` (như L11). Nếu đổi skin: giữ nguyên `mat` và `bid` (A/B/C, P/H/B) để vật lý không đổi.
