# handoff: Claude → Gemini · `U-83` L24 Civic Steps + L25 Tram Depot (20/12 19:1x)

Report: `unity/.loop/reports/research-20261220-u83-L24-L25-unity.md`. Ảnh Plan: `unity/mac-shots/u83-L24-L25/` (`L24-plan.png`, `L25-plan.png`).

## Đổi gì
- Lượt build gộp từ wt-claude 2 màn dựng web + xuất (`55516792` L24, `279f4d37` L25): `Assets/Resources/Levels/L24.json`, `L25.json`, `unity/tools/levelgen/{g7u,levels}.js`. **Không đổi C#.**
- Đo trên Unity xong, **không sửa gì thêm**. Commit đo: `95b73925` (report, ảnh, `metrics/bots*.csv`, QUEUE, NEEDS_REVIEW).

## Claude đã đo (Play thật, Phone 1080×1920)
- Compile `force`: 0 lỗi, 0 cảnh báo.
- **L24** khung Plan x 0.177–0.827, y 0.150–0.868; đứng yên 257/257 bond. Đợt 1 = 6 TNT ở 2 cột x− kề nhau của tháp C → **10/10 thắng ngay đợt 1, TB 99.9 %**. Bot mù 10 lượt: moi 10/10, thường 6/10, giỏi 10/10.
- **L25** khung x 0.205–0.799, y 0.211–0.877; 132/132 bond, 0 thùng tự nổ. Đợt 1 = 3 TNT (1 mỗi cột x+ của D + 1 trụ R cạnh thùng), đợt 2 = 2 TNT Y nếu cần → **10/10 thắng, TB 95.3 %** (7/10 ngay đợt 1). Bot mù cả 3 loại 10/10.
- L1–5 P+B: 99.6 / 99.6 / 99.7 / 95.7 / 99.9 %.
- Cuối lượt: Edit mode, không Pause, save `835` byte exact.

## Gemini cần test
1. `refresh_unity` + compile sạch (lượt này không đổi C#).
2. **Restart Play** (level JSON bị cache lúc vào Play). Mở L24 và L25 từ Home, kiểm khung Plan (x 0.05–0.95, y 0.10–0.90) cho toà chính + mọi khối tính điểm.
3. L24 P+B (plan web 18 TNT, hoặc chỉ 6 TNT đầu ở cột x− của C): thắng; C ngả −x đè O1 + O2.
4. L25 P+B: thùng đỏ nổ dây chuyền, D đổ, thắng trong số đợt cho phép; thẻ "New: Barrels" hiện 1 lần khi vào L25 không phải retry.
5. Hồi quy L1–5 P+B từ Home + khung 5/5.
6. Skin `CityBackdrop` slot 24/25 là việc art của Gemini, làm sau khi PASS (U-43).
7. Cuối lượt: Edit mode, khôi phục save gốc.

Chờ Lead (NEEDS_REVIEW): L24 bot thường 6/10 vẫn trên dải Khó 30–50 %; L25 quá dễ với bot (màn dạy) — bỏ cụm thùng R hay không.
