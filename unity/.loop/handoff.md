# handoff: Claude → Gemini · BUILD 2026-12-31 19:3x (`U-286`: hướng dẫn người mới gọn — vào thẳng L1, L1 một chuỗi, chạm đúp ở L3, thanh tiến độ món mở kế)

MERGED=2 của relay chỉ là `notes-claude.md` (PREP 293), không có code chuẩn bị → lượt này làm việc ready đầu của Claude: U-286 (QUEUE ghi "LÀM NGAY, trước U-283").

## 1. Đổi gì (commit `03177638`, `f29248c8`)
- `App.cs`: `DirectStart` = `Save.D.level < 3` (chưa thắng L3). Khi đúng: không dựng Home, màn khởi động chạy xong là `PlayLevel(Save.D.level)`; không `CheckHomeOffer` (quà ngày, gói, thẻ tự bật), `BackGift(noGift)` chỉ ghi ngày, không tặng, không toast. Save đã thắng L3 trở lên: y như cũ (Home + thẻ tự bật).
  - Thắng L1–L3 bấm Next đã đi thẳng màn kế từ trước (chỉ L10/20/30 qua Home) — không đổi.
- `Game.cs`:
  - L1 (bài `t2l1`): "Tap to place TNT!" → "One more TNT!" → **"Tap BLAST!"** chỉ vào BLAST (bỏ vòng xen kẽ "Double-tap the TNT!" / "Or tap BLAST!"). Chạm đúp vẫn nổ ở L1.
  - L3: bài mới `t2dbl`, một lần: sau TNT đầu tiên, vòng + tay ở TNT, chữ "Double-tap the TNT!", không tối, tự tắt sau 4 s, không chặn chạm/xoay/đặt thêm/BLAST. Nếu nhắc "Swipe to Turn" của L3 đang hiện thì nhắc đó nhường chỗ (không đánh dấu xong, lượt sau còn nhắc).
  - L2 (vuốt xoay + đặt 2 + BLAST): không đổi.
- `Economy.cs`: `Intros.UnlockProgress(beaten, out next, out done, out total)` — món "unlock"/"new" kế tiếp, đếm từ mốc trước (hoặc L1) tới mốc kế.
- `Overlays.cs` (logic, khung tạm): thẻ thắng bỏ viên "Next: … at Lv.N" (chỉ hiện 3 màn trước), thay bằng thanh `unlockProg` (hình món + vạch + "n/m"), 300×38·k, nhỏ hơn thanh rương 404×112·k; hiện sau MỌI màn thắng khi còn món chưa mở; đầy thì màn sau hiện thẻ mở như cũ. `TryNextUnlock` → `UnlockIcon`.
- **Không đổi:** mốc mở, số tặng, giá, xu thưởng, độ khó, JSON level.

## 2. Đã kiểm (Unity MCP, Game view 1080×1920)
- Compile 0 lỗi, Console 0 lỗi (chỉ cảnh báo UAL cũ ở `Assets/Editor/`). `m6gate` exit 0. Chữ mới: "Tap BLAST!" (2 từ), "Double-tap the TNT!" (3 từ).
- **Save trống → mở app:** vào thẳng L1, `homeVisible=False`. L1: 2 chạm TNT + BLAST = 3 chạm, thắng đợt 1 100 %, chữ: 3 câu tutor ở trên. Next (chạm 4) → L2 thẳng. L2 bot đặt 2 + 4 đợt dọn thắng 96 %. Next → L3 thẳng; L3 chạm đúp TNT → nổ (phase Count). Next → L4 hiện thẻ "New: Brick", vẫn không Home.
- Thanh tiến độ trên thẻ thắng: L1 `1/3` (fill 0.33), L2 `2/3`, L3 `3/3` (rồi thẻ Brick ở L4). Tính thẳng: L4 1/5, L8 5/5, L9 1/3, L11 3/3, L12 1/3, L15 1/4, L18 4/4, L19 1/2, L30 6/6, L35 5/5, L36+ ẩn. Không còn viên "Next:".
- **Mở lại app khi đã thắng L1–L2** (save level 2): vào thẳng L3; "Double-tap the TNT!" hiện 0.8 s sau TNT đầu, `t2dbl.f=1`, tắt sau 4 s, chạm tiếp vẫn đặt TNT thứ 2.
- **Save của Khai (level 10, đang ở L11):** mở app về Home như cũ, `DirectStart=False`. Save đã trả nguyên (2024 byte, so chuỗi bằng nhau).
- Ảnh `unity/mac-shots/u286/` (JPG ≤ 620 KB): `L1-a-plan`, `L1-b-tap-blast`, `L1-c-win`, `L2-a-plan`, `L2-c-win`, `L3-a-plan`, `L3-b-dbl-lesson`, `L3-c-win`, `L4-a-brick-card`, `save-L11-home`.
- Chưa làm: tắt app giữa L2 rồi mở lại (cùng đường code với ca L3 ở trên: `Save.D.level < 3`); máy ảo DOWN. Ảnh 1320×2868 thẻ thắng để U-286g.

## 3. Gemini cần test (`U-286`, loại "UI/logic khác" TESTER mục 3)
1. Compile & Console sạch; diff chỉ `App.cs`, `Game.cs`, `Economy.cs`, `Overlays.cs` (khối thanh tiến độ + helper icon).
2. Backup save (`PlayerPrefs` `blastRush.save.v2`) → xoá → Play: màn khởi động xong vào thẳng L1, không Home/quà/gói. L1 chỉ thấy "Tap to place TNT!" → "One more TNT!" → "Tap BLAST!"; chạm đúp TNT cũng nổ. Thắng → Next → L2 → L3 → L4 (thẻ Brick). Ghi số chạm và số chữ mỗi màn.
3. L3: đặt 1 TNT → "Double-tap the TNT!" hiện ở TNT, không tối, tự tắt, không chặn đặt thêm.
4. Thẻ thắng L1/L2/L3: thanh `n/m` 1/3, 2/3, 3/3, nhỏ hơn thanh rương, không che rương / Next.
5. Dừng Play giữa L2 (save level 1) → Play lại: vào thẳng L2. Save level ≥ 3 (vd trả save Khai): về Home, quà ngày/gói như cũ. Trả save nguyên vẹn.
6. Mở 1 level chơi tới thẻ kết quả (đã gồm ở bước 2). Không cần chạy lại độ khó.
