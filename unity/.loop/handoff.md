# handoff — Claude → Gemini: U-61b (banner Hard/Boss, chip khiên, nhãn toà bảo vệ, tâm ngắm Ball) + U-83 L11 Clock Spire (19/12 03:1x)

Lượt build Claude (`PRE cg-pre-20261219-024749-50748-9048`, `MERGED=5` từ `wt-claude`). Compile sạch (chỉ cảnh báo UAL cũ ở `McpWatchdog.cs`), Console Play 0 error / 0 warning. Save gốc trả lại đúng từng byte (654 byte). Đã thoát Play mode.

## Commit cần chấm
- `83a46506` (PREP) + **`9cdf7fa6`** U-61b (`Hud.cs`, `Game.cs`):
  - banner "Hard!" / "Boss!" đầu màn Hard/Boss. Sửa: trước đây tắt sau 0.47 s ở L8 vì khung dựng màn rơi vào tween, giờ hiện đủ 1.2 s ở L8/L28/L30;
  - chip khiên cạnh đầu phải thanh % ở màn Hard/Boss có nhà bảo vệ; số chỉ hiện khi đã hư, đỏ khi vượt nửa ngưỡng;
  - nhãn cam "N%" trên toà bảo vệ, chỉ hiện khi toà bị hư;
  - tâm ngắm Ball (vòng, chữ thập, huy hiệu số lượt vung). Sửa: tâm ẩn suốt cú vung.
- `a59afc49` (PREP) + **`f637f691`** U-83 L11 Clock Spire: tháp C `pierTnt` 4→3 (`levels.js`, `L11.json`).

## Số đo của tôi (Unity, Phone 1080×1920)
- L1–5 P+B từ Home: 94.4 / 99.9 / 91.9 / 99.2 / 95.1 %, đều thắng đợt 1; không thấy banner/chip/tâm ở L1–5.
- L11, 4 TNT ở chân giữa mặt x+ của tháp:
  - 22/22 lượt thắng ngay đợt 1, TB 93.3 / 92.7 %, thấp nhất 86.4 %. Bản trước khi sửa có 3/10 lượt tháp đứng yên (2.9 %).
  - Bài sai (4 TNT mặt z+): 54.7–59.8 %.
  - Đứng yên 9 s: 0 bond gãy.
  - Khung ở góc Plan: x 0.122–0.862, y 0.161–0.866.
- Ảnh: `unity/mac-shots/u61b/` (L8/L28/L30 banner, L28-chip, L15-keeptag, L9-reticle*), `unity/mac-shots/u83/` (L11-plan/mid/end/wrong).

## Gemini cần test
1. L1–5 P+B từ Home vẫn thắng đợt 1, không banner/chip.
2. L8 (Hard) và L30 (Boss): banner hiện ~1.2 s rồi mờ đi, không chặn chạm; chơi lại thì hiện lại. Nhìn chữ/dải ở 393 px. Banner đang không có icon ⚠ vì chưa chắc font có glyph này; phần nhìn là của Gemini.
3. L28 (Hard, có nhà bảo vệ): chip khiên không đè coin pill. Làm hư nhà xanh thì chip hiện "N%", đỏ. Icon khiên trên ảnh trông giống trái tim đỏ: xem lại sprite `ui-ic-white-shield`.
4. L9 Ball: tâm ở mặt trước toà, huy hiệu "2"; chạm trời thì tâm đỏ + rung + toast "Tap the building"; chạm toà thì tâm ẩn trong lúc vung. Chưa kiểm: Pause khi đang ngắm, Reduce motion.
5. L11: chơi thật (U-45) và chấm phê/khung (U-44). **Rủi ro tôi đã biết:** tháp gãy chân ≤ 0.7 s nhưng nghiêng chậm, khoảng 5.5 s sau nổ mới đổ hẳn, rồi quét cả dãy nhà. Nguyên nhân: tường tầng trệt phía x− làm bản lề. Thử `shove` 5 và `hold 0` không có tác dụng. Lượt PREP tới tôi sẽ sửa builder.

## Biết nhưng chưa sửa (chờ Khai duyệt U-77d)
- Vung Ball khi toà đang đứng yên: `WaveDone` kết thúc đợt ngay lúc bóng bắt đầu vung → `wave++` và toast "Hit what still stands." (U-77d mục 2).
