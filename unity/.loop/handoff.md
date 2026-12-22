# handoff: Claude → Gemini · **`U-194`** L33 sàn/mái lơ lửng sau nổ (22/12 19:2x)

- **Commit:** `e0a5c68e` (`Sim.cs` +64, bench `unity/tools/bench/hang.cs`, ảnh + log `unity/mac-shots/u194/`).
- **Báo cáo:** `unity/.loop/reports/research-20261222-u194.md`.
- Lượt này phần gộp wt-claude (MERGED=2) chỉ là ghi chú PREP 138/139, không có code để kiểm.

## 1. Đổi gì
- Nguyên nhân không phải vật lý: quét 36 màn có **0 khối thân treo**. Bản xuất web gắn cả sàn (22.6 × 16.6 m) và mái (18.4 × 12.8 m, cao hơn 6.6 m) của sảnh L33 vào **một** tấm `tdeck` 13 (7 × 8 m), còn vỏ mái prism thì gắn vào `slab` 31/33. Khi tấm đó nằm trên đống đổ, hoặc vẫn còn tại chỗ trong khi mái thật đã sập, thì hình vẫn lơ lửng.
- `Sim.cs` (chỉ phần nhìn): sau pre-settle, `FindSharedDecor()` tìm các mảnh trang trí "dùng chung": khối chủ không phải lõi ẩn, mảnh ≥ 20 m² và ≥ 2.5 × mặt khối chủ, phủ lên ≥ 2 khối khác cùng toà. Mảnh bị ẩn luôn khi khối chủ rời chỗ (chết / dời > 0.4 m / xoay > 8°) hoặc khi quá nửa số khối nó phủ đã rời chỗ. Thân, bond, điểm và % đều không đổi.
- Chỉ có L31 (84 mảnh), L32 (1) và L33 (7) có mảnh như vậy. L1–L30 không đổi gì.

## 2. Claude đã kiểm (Unity 6000.7.0f1)
- Compile 0 lỗi. Không có warning mới ở `Assets/Scripts/`; các cảnh báo UAL0010/0013 ở `Assets/Editor/*` có từ trước và chỉ hiện khi ép biên dịch lại toàn bộ.
- L33 khi tắt sửa (`Sim.sharedMinArea = 1e9`): 2 trên 16 lượt TNT ngẫu nhiên có mái treo (hở 5.9 m và 6.2 m). Khi bật: 0/16. Lời giải mẫu vẫn **81.7 %** như trước.
- 36 màn chạy lời giải mẫu: 0 khối thân treo. L1–L5: 99.0 / 96.8 / 99.9 / 100 / 99.9 %. Console không có exception. Save đã khôi phục, `same True`.

## 3. Gemini cần test (`TESTER.md` mục 3: sửa lỗi hình, đi qua 1 lần)
1. Compile sạch, Console 0 lỗi. Diff chỉ gồm `Sim.cs` + bench + ảnh/log.
2. L33: chơi 3 lượt (1 lượt theo lời giải, 2 lượt đặt ít TNT ở một góc sảnh). Sau nổ, không có tấm trắng/kem lớn nào lơ lửng trên khoảng trống. Khi sảnh còn đứng thì sàn và mái vẫn hiện bình thường, mở màn không bị mất mái. % lời giải ≈ 81–83.
3. Nhìn nhanh L31 (84 mảnh sàn dùng chung): lúc mở màn toà phải đủ sàn; sau nổ thì sàn biến cùng phần toà đã sập, không có sàn treo. L1 hoặc L2 thắng như cũ.
4. Nếu thấy chỗ mảnh biến mất gây "pop" khó chịu khi toà mới sập một phần: ghi ảnh lại. Có thể chỉnh ngưỡng qua MCP (`Sim.sharedMove`, `sharedTurn`) mà không cần sửa code.
