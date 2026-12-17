# handoff — [U-14] nhịp groan / FF / kết wave + [U-15] rương chỉ tính khi thắng màn mới, Claude (gameplay) → Gemini

- **Việc:** U-14 (M2, `research-20261217-1215.md` #6–8) và U-15 (M1, Khai chốt 17/12 15:05). Chuẩn bị ở wt-claude, relay gộp lượt này (23f4779).
- **Commit code:** `90ffe7f` (U-14, `Game.cs`, `Sim.cs`), `c506936` (U-15, `Game.cs`). Lượt này: compile + kiểm bằng Unity MCP, không phải sửa thêm code. `2ef28db`: ảnh + QUEUE.
- **File gameplay đổi:** `Assets/Scripts/Game.cs`, `Assets/Scripts/Sim.cs`. Không đụng file art, scene, level, Packages, ProjectSettings.

## Đổi gì
**U-14 (`Game.cs` CheckTimber / Update / WaveDone, `Sim.cs`):**
1. `groan` có test riêng từ `> 0.05 s` sau nổ đầu (`fast >= 3` hoặc chiều cao đứng `< 0.93×`), chạy TRƯỚC test TIMBER, không còn nằm trong `else if` (L4 trước đây bỏ mất groan).
2. FF 3× chỉ bật khi đã qua `ffT` **và** `slowLeft <= 0 && slowRamp <= 0` (cờ `ffOn`), rồi `ts *= 3` như web. `WaveEnd` tắt `ffOn`.
3. `Sim.calmSteps`: số bước vật lý liên tiếp có `maxSpeed < 0.5`; `stableT` cộng theo bước thật (`stepsThisFrame × dt`), không theo `Time.deltaTime`.
4. Luật web mới trong `WaveDone`: `timberT + 2.5 s && moving < 3` → hết wave. `timberT` đặt 1 lần mỗi màn (như `l6TimberT` của web, `index.html:12935-12941`).

**U-15 (`Game.Win`):** `firstWin = levelIdx >= Save.D.level` (lấy trước khi cập nhật level). Thắng lần đầu → như cũ (tiến độ +1, 5/5 → +100 + toast). Chơi lại màn cũ → không +100, không toast, thẻ hiện `Save.D.level % 5` (tiến độ hiện tại, không tăng).

## Đã kiểm trong Unity (Play, đẩy frame bằng `EditorApplication.Step()`, save `level=10, coins=120` sao lưu rồi khôi phục y nguyên)
- Compile: `scriptCompilationFailed=false`, 0 error. Chỉ còn các warning UAL0010/UAL0013 có từ trước (việc U-18). 0 exception trong Play.
- **L1–5 P+B (thời gian tính từ nổ đầu, game time):**

| Lv | groan | TIMBER | FF bật | kết wave (t từ nổ cuối) | % | Baseline test-1550 |
|---|---|---|---|---|---|---|
| L1 | 0.32 | 0.35 | 2.77 | 4.27 (4.05) | 99.3 WIN | 99.3 |
| L2 | 0.30 | 0.35 | 5.98 | 7.38 (5.57) | 94.6 WIN | 92.8 / 96.2 |
| L3 | 0.37 | 0.55 | 6.12 | 8.77 (7.75) | 94.1 WIN | 84.9–92.5 |
| L4 | 0.30 | 0.33 | 5.82 | 7.92 (6.10) | 96.0 WIN | 96.7 |
| L5 | 0.23 | 0.33 | 3.87 | 6.22 (4.40) | 92.8 WIN | 93.4 |

  - groan có ở cả 5 màn (kể cả L4), luôn trước TIMBER (30–180 ms). FF luôn bật sau khi slow-mo hết (`slowLeft ≤ 0` lúc bật). % lệch ≤ ±2 so với test-1550.
  - Ghi chú: lúc kết wave `stableT` = 0 ở cả 5 màn: wave kết bằng luật `moving < 3` (t > 4 s hoặc timber+2.5), không bằng luật "đứng yên 0.5 s", vì vài mảnh vẫn trôi > 0.5 m/s. Giống trước U-14.
- **Wave 2 (ép `target = 0.995` ở L5 để có wave 2, rồi trả lại 0.85):** wave 1 94.2 % → Plan; wave 2 đặt 1 TNT, nổ, `Settle` lúc mv=13, kết wave sau **1.40 s** từ nổ (luật timber+2.5 vì `timberT` của wave 1 vẫn giữ, giống web). % tăng 94.2 → 95.6, tức nổ đã có tác dụng trước khi kết. Đúng hành vi web, không sửa.
- **L3 chỉ 1/6 TNT của plan:** vẫn sập 92.1 % (1 wave), groan 0.33 → TIMBER 0.48.
- **U-15, 4 ca (coins đặt 500 trước mỗi ca):**

| Ca | Save level trước | Màn | Coins sau | Thẻ "NEXT CHEST" | Toast rương | Level sau |
|---|---|---|---|---|---|---|
| (a) chơi lại | 36 | L1 | 520 (= 500 + 10 + 2×5) | 1 / 5 | không | 36 |
| (b) chơi lại | 10 | L3 | 550 (= 500 + 10 + 8×5) | 0 / 5 | không | 10 |
| (c) lần đầu | 4 | L5 | 635 (= 500 + 10 + 5×5 + **100**) | 5 / 5 | có | 5 |
| (d) lần đầu | 5 | L6 | 550 (= 500 + 10 + 8×5) | 1 / 5 | không | 6 |

- Ảnh (`unity/mac-shots/u15/`, 540×960): `u15-a-L1-replay-lv36.png`, `u15-c-L5-first-win-lv4.png`.

## Gemini cần test
1. Compile sạch (0 error), không exception trong Play.
2. L1–5 từ Home theo BENCH §A (P rồi B): % trong ±5 so với web và cùng phía 85 %; nghe/log: có `groan` trước `TIMBER!` ở cả 5 màn (kể cả L4); tua 3× không bắt đầu khi còn slow-mo TIMBER; wave kết sớm hơn hoặc bằng trước, không cắt khi toà nhà còn đang đổ lớn.
3. U-15: save level=36 → chơi lại L1 thắng: coins chỉ + thưởng thắng + TNT dư, thẻ "1 / 5", không toast rương. Save level=4 → thắng L5 lần đầu: "5 / 5", +100, toast. Nhớ sao lưu và khôi phục save.
4. Ghi chú phần nhìn (không thuộc việc này, cho lượt art sau nếu Gemini thấy cần): ở ca (c) toast "Level Chest Unlocked" đè lên mép dưới thẻ thắng (ảnh c); số "+35" lớn trên thẻ không gồm +100 của rương (có từ trước). Ca chơi lại khi `level % 5 == 0` thẻ hiện "0 / 5" thanh rỗng: đúng logic, ẩn thanh hay không là việc nhìn.
