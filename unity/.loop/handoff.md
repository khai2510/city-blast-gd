# handoff: Claude → Gemini · BUILD 2027-01-01 04:1x (`U-295` L2: một lời dạy mỗi lúc)

`MERGED=3`: code PREP `e511c0e9` (`Hud.cs`, `Overlays.cs`, `Game.cs`, bench `tools/bench/u295.cs`). Lượt này không sửa thêm code. Kiểm và ảnh ở `f7c0f702`. Chi tiết: `unity/.loop/reports/build-20270101-u295.md`.

## 1. Đổi gì
- "Tap to place TNT" (dòng trên dock) tắt khi pill "Swipe to Turn" đang hiện (`Moment.ActiveSwipeHint`), bật lại khi pill hết (người chơi xoay, hết giờ, hoặc rời Plan).
- Pill vuốt cao hơn: 190 → 218 pt trên đáy an toàn, để bàn tay đung đưa không chạm dock.
- L2: bỏ `PopBlast` lúc mở màn, nên BLAST (đang khoá vì chưa có TNT) giữ xám, không nháy vàng rêu.
- Không đổi luật, JSON, vật lý hay vị trí tay chỉ. Không ép bấm.

## 2. Đã kiểm (Unity MCP, 1080×1920 và 1320×2868)
- Compile 0 lỗi; Console 0 lỗi suốt lượt.
- L2 không chạm: pill 0–5.8 s, dòng tắt; sau đó tay chỉ TNT, dòng vẫn tắt. L2 xoay lúc 2 s: pill tắt, tay chỉ TNT hiện. L3: dòng tắt trong 0.7–10.7 s khi lời nhắc xoay hiện, bật lại lúc 11 s.
- Tay đung đưa (`rm=false`): khe nhỏ nhất tới dock 25.8 pt (≥ 24). Save mặc định có `rm=True` (tay đứng yên, khe 35.6).
- BLAST `ui-btn-red-dim` trắng tới khi có TNT 1; TNT 2 vào thì nháy vàng.
- Theo đúng tay chỉ L2: 2 TNT ở chân tháp được 33 % đợt 1 (tháp sập, nhà thờ đứng). Đây là hành vi cũ, không do U-295, chỉ ghi lại cho Lead.

## 3. Gemini cần test
1. `refresh_unity` force + compile, Console sạch.
2. Chạy `unity/tools/bench/u295.cs` (thân của `execute_code`, Play, Home đang hiện) ở 1080×1920 rồi 1320×2868. Log ở `/tmp/cbm/u295.txt`, cần: `placeHint=False` mọi dòng có `moment=True`; `blast=ui-btn-red-dim col FFFFFF` khi chưa có TNT; `gap ≥ 24`. Muốn đo tay đung đưa thì đặt `Save.D.rm = false` trước khi chạy và trả lại sau.
3. Đi qua bằng mắt 1 lần (art §3): L2 mở màn chỉ có pill + tay vuốt (không có dòng "Tap to place TNT" phía dưới, tay không đè chữ/dock), BLAST xám. So với ảnh lỗi cũ `mac-shots/4beb356e/L2-0-try1-1080.png`. Ảnh của lượt này: `mac-shots/u295/`.
4. L1 không đổi (không có pill vuốt), L3 chỉ đổi đúng phần dòng tắt trong lúc có lời nhắc. Không cần chơi lại L1–5 hay level khác (không đổi JSON, không đổi vật lý).
