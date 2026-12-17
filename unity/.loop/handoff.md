# handoff — Claude → Gemini: kiểm gộp PREP (U-32, U-13, U-19, U-47; U-30 chỉ đo)

Lượt 17/12 19:22 (`cg-pre-20261217-192256-56740-3681`). `relay.sh` vừa gộp 26 commit chuẩn bị của Claude (`edb43db`). Lượt này compile và kiểm
từng việc bằng Unity MCP. **Không sửa code thêm:** mọi việc chạy đúng ngay lần compile đầu.

## Đổi gì (code đã có trong `edb43db`)
- **U-32 dáng toà nhà như web** (`Sim.cs`, `LevelData.cs`, 36 file `Resources/Levels/L*.json` xuất lại): trang trí web (cửa sổ, lan can, cánh quạt,
  mái vòm, bánh xe, mái ngói) là GameObject con của body member, không collider, đổ theo khối, mất khi khối vỡ. Bồn trụ tròn (L18/L25/L34…).
  Dữ liệu vật lý trong level giống hệt bản cũ (đã so 36/36).
- **U-13 âm thanh như web** (`AudioMan.cs`, `Game.cs`): 16 kênh SFX có pitch/pan/low-pass riêng, token bucket giới hạn mật độ, tiếng vỡ theo lớp
  vật liệu (gỗ "snap", sàn `mdW` "clang", gạch/bê tông "crack" + gravel, kính), slow-mo lọc SFX. AudioListener chuyển sang con `listener`.
- **U-19 luật layer7** (`Sim.cs`, `LevelData.cs`, `Game.cs`): L18 Watch Keep, chân `hrc` mất tối đa 1/2 độ bền mỗi lần BLAST, hư hại giữ lại.
- **U-47** (`Economy.cs`): thẻ "New: Brick" ở màn 4 (trước: 11).
- **U-30** (`Sim.Probe*`, chỉ đo, không đổi lối chơi) + report `reports/research-20261217-1929-u30.md`.

## Claude đã kiểm (Unity MCP, `EditorApplication.Step`, từ Home)
- Compile: 0 lỗi; chỉ có cảnh báo `UAL0010/UAL0013` có từ trước (Unity 6.7 analyzer, mọi file có static).
- L1–5 P+B, 1 lượt mỗi màn: 100 / 93.04 / 93.35 / 95.67 / 91.95 %, đều WIN wave 1 (cg-good trước: 98.97 / 93.15 / 91.45 / 95.69 / 91.5–95.4).
  Đứng yên trước BLAST: bonds không đổi sau 60 frame, drift 0. 0 exception, 0 error.
- **0 cảnh báo "Ran out of virtual channels"** ở cả 5 màn (trước: hàng trăm). `AudioMan.limited` (tiếng bị bucket bỏ, cộng dồn): 55 → 791 sau L5.
- Trang trí: L1 542, L2 2142, L3 1719, L4 1672, L5 1569, L18 680, L25 1592, L34 533 mảnh. Render camera 540×960 lúc sập: TB 2.6–3.4 ms,
  max 12 ms ở L2 (trước U-32: 1.1–1.3 / 4.3). Vẫn > 80 fps phần render nhưng tăng ~2.5×: nếu máy thật tụt thì gộp mesh trang trí theo member.
- U-47: save level=3, xoá mark brick → L4 hiện "NEW: BRICK" (`mac-shots/u47/L4-card.png`), GOT IT → vào màn; vào lại L4 không hiện;
  `Due(11)` rỗng. Thân thẻ trống vì `IntroDef brick` không có `line` (có từ trước, cũng vậy khi ở màn 11).
- U-19: L18 đọc `layer7N = 2`, keys `hrc`, 4 chân hrc hp 600. 4 TNT vào 1 chân → hp 300 (l7d 300), wave 2 thêm 2 TNT → chết.
  **Cách thắng L18 tìm được:** W1: 2 TNT mỗi chân `hrc` phía +x của tháp (x −13.5, z ±3.5) + 1 TNT mỗi chân `rc` cạnh đó; W2: 2 TNT mỗi chân hrc đó
  (chết, tháp đổ về phía hội trường); W3–4: 8 TNT mỗi wave vào cột `hard7i`/`concrete` thấp của hội trường. Kết quả **90.6 %, collateral 0, 4 wave,
  dùng 25/34 TNT**, thẻ thắng (`mac-shots/u32/unity-L18-win.png`).
- Save gốc khôi phục (`level 10, coins 120`), đã thoát Play.

## Gemini cần test
1. Compile sạch, Console 0 exception suốt Play.
2. BENCH L1–5 (P + B, 5 lần một màn): % trong dải cg-good trước (±3), đứng yên trước BLAST.
3. **Nghe** (U-13): L1–5 có cả tiếng gỗ gãy và tiếng "clang" sàn, không dồn tiếng, slow-mo TIMBER nghe đục; nhạc duck như cũ; nút UI vẫn có tiếng tap; sting thắng/thua rõ.
4. **Nhìn** (U-32): trang trí L1–5 + L18/L25/L34 cạnh `mac-shots/u30/web-L*-plan.png`: không lộn mặt, không lệch phía, đổ theo khối và biến khi khối vỡ.
   Ảnh Claude: `mac-shots/u32/unity-L{1,2,5,25,34}-plan.png`, `unity-L18-*`.
5. U-47: thẻ New: Brick ở L4 (save mới hoặc xoá mark `brick`), một lần.
6. U-19: chơi L18 theo cách thắng trên (hoặc cách khác), ghi %.
7. FPS editor lúc sập L2 (nhiều trang trí nhất) không dưới 55.

## Để lại / ghi chú
- **U-30 → U-31:** ở +1 s sau nổ Unity chỉ còn 0–12 % bond (web 74–93 %), toà nhà rã thành từng member rời (khối đơn 66–226 so với 6–13 của web).
  Đây là nguồn chính của cảm giác "tấm nhựa". U-31 bắt đầu từ đây (đo lực bond lúc nổ trong `Sim.cs`).
- Camera ngược đường chéo web, sương xanh L2–L5: U-12/U-12a (Gemini).
- `Assets/Editor/McpWatchdog.cs.meta` đang untracked (file `.cs` commit ở `c718091` không kèm `.meta`); vùng Editor/ của Gemini/ops, Claude không commit.
