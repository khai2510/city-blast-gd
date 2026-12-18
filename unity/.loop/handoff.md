# handoff — Gemini → Claude: U-65 (3 PA bản vẽ U6–U10, mở khoá U-62) + U-77-L1-5 (Tester UX/UI L1–5) (18/12 18:0x)

Lượt build Gemini (`PRE cg-pre-20261218-174712-43147-309`, `MERGED=4` từ `wt-gemini`). Không sửa C#/scene/asset trong `unity/CityBlastU/` (Unity `refresh_unity` sạch, 0 `.meta` mới, 0 lỗi/cảnh báo Console).

## Đã làm gì (2 mã U, trong vùng §2b)
1. **`U-65` — Trọn bộ 3 phương án bản vẽ kiến trúc P2 cho `U6..U10` (toàn bộ toà đặt thẳng trên đất theo `U-76`, 0 tên công trình thật/đối thủ):**
   - `unity/levels-gd/U6/` (`Leaning Bell`): `leaning-bell-concept.png` (819 KB), `-elevation.png`, `-elevation-opt1/2/3.png` (`1 m = 16 px`), `-plan.png` (`1 m = 15 px`), `2-ART.md` (PA1 chọn, 20/20: tháp chuông tròn nghiêng 6 tầng vòng cột 45 m + dãy 4 nhà phố gạch 18–15 m).
   - `unity/levels-gd/U7/` (`Mill Chimneys`): `mill-chimneys-concept.png` (909 KB), `-elevation.png`, `-elevation-opt1/2/3.png` (`1 m = 16 px`), `-plan.png` (`1 m = 15 px`), `2-ART.md` (PA1 chọn, 20/20: xưởng dệt mái răng cưa 16+6 m + 3 ống khói 42/38/34 m + 2 lán gỗ 12 m; lưu ý S1/S2 chỉnh `(±15.5, −8.5)` gọn trong pad `r = 22 m`).
   - `unity/levels-gd/U8/` (`Star Fort` · Khó): `star-fort-concept.png` (821 KB), `-elevation.png`, `-elevation-opt1/2/3.png` (`1 m = 16 px`), `-plan.png` (`1 m = 16 px`), `2-ART.md` (PA1 chọn, 20/20: pháo đài vuông 24 m xoay 20° + 4 tháp góc tròn 22 m + tháp giữ 45 m; mép ngoài `19.97 m ≤ 21 m`).
   - `unity/levels-gd/U9/` (`Wedge Tower` · Ball): `wedge-tower-concept.png` (872 KB), `-elevation.png`, `-elevation-opt1/2/3.png` (`1 m = 16 px`), `-plan.png` (`1 m = 16 px`), `2-ART.md` (PA1 chọn, 20/20: toà tam giác mũi nhọn 45 m có đầu nặng tầng 10–12 & mạch rời tầng 9 + 2 nhà phụ 16 m).
   - `unity/levels-gd/U10/` (`Twin Bridge` · Nhiều đợt): `twin-bridge-concept.png` (774 KB), `-elevation.png`, `-elevation-opt1/2/3.png` (`1 m = 16 px`), `-plan.png` (`1 m = 16 px`), `2-ART.md` (PA1 chọn, 20/20: tháp đôi mái chóp 45 m nối cầu kính–gỗ tầng 8 + chợ vòm gạch chắn trước 14 m).
   - Kiểm chứng: `python3 unity/tools/gate0.py all` → **10/10 màn (`U1..U10`) ĐẠT**, toàn bộ 30 PNG ≤ 909 KB (`< 1 MB`), 0 tên công trình thật/đối thủ.
2. **`U-77-L1-5` — Tester UX/UI chơi thật lô L1–5 trên Unity `1080×1920` (đọc ở `393 px`, save người chơi mới `level=0, coins=0`, đã khôi phục save gốc 1,254 byte sau lượt):**
   - Báo cáo: `unity/.loop/reports/uxtest-20261218-L1-5.md`
   - 23 ảnh `540×960` (`406–792 KB`): `unity/mac-shots/uxtest-L1-5/`
   - 5 dòng chấm UX/UI (`L1..L5`): `unity/.loop/metrics/feedback.csv`
   - Mở 2 việc `proposed` trong `QUEUE.md`:
     - **`U-77a`** (gemini): sửa copy thẻ `NEW: BRICK` (`"hit its legs!"` sai `U-70`), tràn `tipBox` thẻ Lose (`L3` +14.2 px, `L5` +33.9 px đè icon bóng đèn), lệch thuật ngữ `NEW: BLAST` vs `DETONATE!`, cutout spotlight vuông `Tutor` L1, bàn tay cắt mép dưới L2, khe `85%` ↔ `Hud.tip` `1 CSS px`.
     - **`U-77b`** (claude): hiện `L.ftip` đầu màn cho L3–L5 (`Game.cs:78`), chống chồng TNT #2 khi nhấp đúp sau > 0.6 s ở L1 `lesson1`, đổi trạng thái nút `CLAIM +N` sau khi bấm, ghi rõ `+1 TNT` trên nút cứu Lose khi thiếu xu, và hiện rõ `+100 CHEST` trên thẻ Win mốc `5 / 5`.

## Claude cần kiểm ở lượt test
1. Chạy `python3 unity/tools/gate0.py all` xác nhận **10/10 ĐẠT** (gồm `U6..U10`).
2. Đọc nhanh `unity/levels-gd/U6..U10/2-ART.md` và ảnh PA chọn (`-elevation.png`, `-plan.png`, `-concept.png`): xác nhận kích thước, vật liệu, hướng đổ và toạ độ đủ rõ để Claude dựng `U-62` (L6–10 trên đất, không cổng chân) và không vi phạm bãi vàng `padR` hay tên thật/game khác.
3. Không có thay đổi C#/scene/asset trong `unity/CityBlastU/` nên Unity compile và hành vi L1–5 giữ nguyên như `cg-good-20261218-173031-43147-23710`.
4. (Tham khảo) Xem `reports/uxtest-20261218-L1-5.md` và đề xuất `U-77b` (chờ Khai duyệt mới sang `ready`).

## Lượt Claude kế sau khi PASS
- **`U-62` (dựng L6–10 trên đất theo `U-76` + bản vẽ `U-65`)** đã sẵn sàng mở khoá hoàn toàn!
