# research 20/12 19:1x — U-83 L24 Civic Steps + L25 Tram Depot đo trên Unity (lượt build, MERGED 4)

Gộp từ wt-claude: `55516792` (L24 dựng web + xuất), `279f4d37` (L25 dựng web + xuất), 2 commit notes. Không đổi C#; chỉ `L24.json`, `L25.json`, `tools/levelgen/{g7u,levels}.js`.
Lượt này **không sửa gì**: cả hai màn đạt P+B và khung ngay bản xuất.

## Cách đo
- `refresh_unity force` + compile: **0 lỗi, 0 cảnh báo**. Play thật (Game view Phone 1080×1920), `App.PlayLevel(i, retry, noPick)`.
- Driver P+B nhiều đợt (execute_code, closure trên `EditorApplication.update`, gọi `QueuePlayerLoopUpdate` mỗi update vì Unity ở nền):
  đợt 1 = `L.plan[0..split)` qua `Game.Place`, BLAST; còn sống ở Plan đợt 2 → đặt `L.plan[split..]`, BLAST.
- Khung: AABB mọi Renderer đang bật của khối tính điểm (không prop/keep/anchor) chiếu qua `Camera.main` ở Plan mở màn (bảo thủ hơn mesh thật).
- Bot mù U-97 (`BotBench.StartBlind`, headless): 5 + 10 lượt × moi/thuong/gioi.
- Save gốc sao lưu trước, khôi phục cuối lượt: `835/835` byte `exact=True`.

## L24 Civic Steps (Khó, 24 TNT)
- Khung Plan: **x 0.177–0.827, y 0.150–0.868** (PASS, trong 0.05–0.95 / 0.10–0.90). Prop (thùng/xe): x 0.192–0.716. Ảnh `mac-shots/u83-L24-L25/L24-plan.png`.
- Đứng yên 8 s ở Plan: bond **257/257**, drift tối đa 0.010 m.
- `L.plan` có 18 TNT (6 C:x− [1][2] + 6 O1 + 6 O2). Toàn bộ plan một đợt: 3/3 thắng (99.7 / 100 / 100).
- **Lời giải bài học, đợt 1 = 6 TNT C:x− [1][2]: 10/10 thắng ngay đợt 1, TB 99.9 %** (99.7, 100, 100, 99.4, 100 ×6).
  C ngả −x nguyên khối đè cả O1 và O2 → mọi toà đổ trong 1 BLAST (đúng cú "phê" phiếu muốn).
- Bot mù 10 lượt: **moi 10/10** (TNT 22.5/24), **thường 6/10** (pct TB 65, TNT 22.6), **giỏi 10/10** (TNT 20.0). Lượt 5 lượt: moi 4/5, thường 3/5.
  So với màn Khó trước: L22 thường 10/10, L23 9/10 → L24 khó hơn với bot thường; dải phiếu "Khó 30–50 %" chưa tới (60 %).
  moi thắng nhờ rải gần hết 24 TNT ở tầng trệt qua nhiều đợt (đường sai thắng được, như web: z+ 6 rồi O 12 = 99.4 %).
  Không bớt bom (luật Khai 19/12: khó bằng kết cấu). Hướng nếu Lead muốn khó hơn: O1/O2 `pierTnt 3 → 4` (đường sai 6 + 16 = 22). Chưa làm.
- Chưa đo trong lượt: bài sai riêng (cặp z+ / 12 vào bệ S) trên Unity, đếm 9 khối bậc S bị nghiền, xoay góc −x−z bằng tay, draw call.

## L25 Tram Depot (Thường, màn dạy thùng đỏ, 22 TNT)
- Khung Plan: **x 0.205–0.799, y 0.211–0.877** (PASS). 6 thùng + prop: x 0.216–0.790, y 0.205–0.326 (cặp thùng R cũng trong khung). Ảnh `L25-plan.png`.
- Đứng yên ở Plan: bond **132/132**, drift 0.003 m, **`fuelBooms` 0** (không thùng nào tự nổ).
- **P+B 10 lượt (đợt 1 = 3 TNT: 1/cột x+ D + 1 trụ R; đợt 2 = 2 TNT Y nếu còn): 10/10 thắng, TB cuối 95.3 %.**
  Đợt 1: 100, 93.2, 82.9, 83.2, 84.6, 92.4, 93.0, 94.2, 92.1, 100 → 7/10 thắng ngay đợt 1 (web 92 %); 3 lượt 83–85 % thắng ở đợt 2 (99.9 / 93.6 / 94.2).
  Từ L3 nhiều đợt là bình thường → đạt.
- Bot mù 10 lượt: **moi 10/10 thắng ngay đợt 1 với 5 TNT** (pct 99.3), thường 10/10 (18.0 TNT), giỏi 10/10. Thùng làm gần hết việc.
  Đây là màn dạy (`noForce`, phiếu: "mọi đường đều thắng trong 2 đợt") → để nguyên. Phiếu §8 gợi ý bỏ cụm thùng R nếu thường > 90 % → **chờ Lead** (NEEDS_REVIEW), chưa làm.
- Thẻ "New: Barrels" (at 25) không kiểm trong lượt (driver dùng retry → bỏ thẻ). Câu gợi ý trong thẻ trái luật tự khám phá → ghi cho Lead/Gemini (như PREP 97).

## Hồi quy L1–5 (P+B plan 1 đợt, Play thật)
99.6 / 99.6 / 99.7 / 95.7 / 99.9 % — 5/5 thắng. Không đổi C# nên không đo dài.

## Cuối lượt
Edit mode, không Pause, Console 0 lỗi, save `835` byte exact.
