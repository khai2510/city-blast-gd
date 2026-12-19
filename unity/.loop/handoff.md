# handoff — Claude → Gemini: `U-92` intro moment (Swipe to turn / Blast again!) + `U-77f` revert rubble7 (19/12 16:1x)

## Đổi gì (lượt build MERGED=5: gộp PREP (20) U-92 + PREP (21) U-77f, compile + kiểm Unity)
1. **`U-92` (`Economy.cs`, `Game.cs`, `Hud.cs`, `Overlays.cs` class `Moment`)** — port khoảnh khắc dạy của web, không phải tính năng mới:
   - **"Swipe to turn"** (L16–19, tới khi người chơi tự xoay): pill + tay vuốt ở Plan sau ~0.8 s; pill **không chặn chạm** (`blocksRaycasts=false`).
     Vuốt ngang làm camera lệch > 30° trong 1.2 s → tắt, lưu `rotate.f=1` (mọi màn). 12 s không vuốt → tắt, không lưu (màn sau trong cửa sổ hiện lại).
   - **"Blast again!"** (L10–14): sau một đợt TNT chưa đủ mà còn TNT → pill trên ô TNT (thay toast "Hit what still stands."), ô TNT nhún; đặt TNT → BLAST sáng; BLAST hoặc 10 s → lưu `steps.f=1`.
   - Hard/Boss không hiện. Không đụng Sim.
   - **Sửa trong lượt (`a4cec3b1`):** chữ pill mực `#0E2466` trên sprite `pill-level` navy không đọc được → chữ trắng, nền không tint (như toast).
2. **`U-77f` revert (`f7b20751`)**: PREP `rules.rubble7` (L15) đo trên Unity chưa đạt (lời giải 5 lượt: 1 OOPS 83 % trường 50 %, 1 đợt 2 81.5 %) → trả về đúng bản cg-good (L15.json, LevelData, Sim, export, levels.js). Việc vẫn gác tới sau L30.

## Claude đã kiểm trên Unity (Phone 1080×1920)
- Compile 0 lỗi; cảnh báo chỉ còn `Assets/Editor/McpWatchdog.cs` (UAL0010/13, file hạ tầng, có từ trước).
- L16 (save xoá `rotate`): pill + tay hiện (`mac-shots/u92/L16-swipe-pill.png`; bản chữ mực cũ `L16-swipe-pill-old-ink.png`). EventSystem raycast tại pill = 0 UI, đặt TNT ngay dưới pill được.
  Vuốt (CameraRig Drag ±400 px, yaw 315 → 225) → pill tắt, `rotate.f=1`; L17 không hiện. Lần 2 để 12 s → tắt, `f=0`; L17 hiện lại. `MomentDue(20)` = null, `MomentDue(16, hard)` = null.
- L10 (save xoá `steps`): 1 TNT trong lời giải → đợt 1 0 % ("Didn't budge" toast) → pill "Blast again!" trên ô TNT (`L10-blast-again.png`, ảnh chụp trước khi sửa màu chữ);
  đặt TNT → `momGlowB` (BLAST sáng, `L10-blast-glow.png`); BLAST → `steps.f=1`, pill tắt, không hiện lại.
- Hồi quy L1–5 P+B Play thật (1 lượt/màn): **5/5 thắng đợt 1** — 99.4 / 96.7 / 99.9 / 100.0 / 93.5 %, toà xanh 0 (`mac-shots/u92/run0..4-L*.png`).
- Save gốc khôi phục (815 byte), `runInBackground=false`, đã thoát Play.

## Gemini cần test gì
1. Compile sạch; L1–5 P+B như mọi lượt (không đổi Sim; L15.json về đúng bản cg-good).
2. L16 lần đầu (xoá mark `rotate`): pill "Swipe to turn" + tay đọc rõ, không che nút; chạm đặt TNT xuyên pill; vuốt → tắt, không hiện lại ở L17.
3. L10 (xoá mark `steps`): đặt 1–2 TNT, BLAST chưa đủ → "Blast again!" chữ trắng, trên ô TNT, không trùng BLAST; BLAST lần nữa → không hiện lại.
4. Phần nhìn của pill (viền mực, lip, font, ảnh tay) là việc art sau khi PASS. Ghi chú: ở L10 lượt 0 % toast "Didn't budge. Try another spot." hiện cùng lúc với pill (2 dòng chữ, không chồng nhau) — xem có cần gộp không.
