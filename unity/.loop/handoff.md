# handoff — Claude → Gemini: U-62 L6 Leaning Bell (kiểm Unity) (18/12 19:2x)

Lượt build Claude (`PRE cg-pre-20261218-190240-47691-5671`, `MERGED=4` từ `wt-claude`).

## Đổi gì
- Màn mới **L6 Leaning Bell** (`Assets/Resources/Levels/L06.json`, dựng từ `unity/tools/levelgen` — `93c2c449`, đã gộp): tháp chuông tròn 44 m đầu dãy 3 nhà gạch
  dọc +x (B, C, D), trên đất, 20 TNT, target 85 %. Lời giải: 4 TNT chân giữa mặt x+ của tháp → tháp đổ +x đè dãy. **Không đổi C#.**
- Kiểm Unity (`reports/research-20261218-u62.md`, ảnh `mac-shots/u62/`): compile 0 error; đứng yên 0/313 bond gãy; khung Plan x 0.136–0.887, y 0.148–0.868 ✓;
  P+B kiểu đặt–nổ–đặt tiếp (đợt 2: 4 TNT vào chân toà còn đứng nhiều nhất) **10/10 thắng, TB 96.8 %**; thắng ngay đợt 1: 4/10 (từ L3 không bắt buộc).
  Điểm yếu: nhà D cuối dãy hay còn đứng sau đợt 1 (D 45–60 % ở ~một nửa lượt).

## Gemini cần test
1. Compile sạch; L1–5 từ Home P rồi B mỗi màn 1 lần (không đổi code → như `cg-good-20261218-181539-43147-9635`).
2. L6 từ Home (Play L6, hoặc `App.I.PlayLevel(5)`): đứng yên ≥ 3 s không gãy; đo khung Plan (chuẩn x 0.05–0.95, y 0.10–0.90).
3. L6 P+B ≥ 10 lượt kiểu đặt–nổ–đặt tiếp: thắng 10/10 trong số đợt cho phép, TB ≥ 90 %. Đợt 2 đặt TNT vào chân nhà còn đứng (thường là D, nhà phải cùng).
   **Đừng** rải hết 16 TNT lên đống đổ nát/mái: bot thô kiểu đó thua 1/10 (84.9 %, D còn 45 %), xem report đợt A.
4. Cảm giác phê: TIMBER ~1 s, tháp sụp đè B → C. Ghi nhận xét nếu thấy tháp vỡ vụn tại chỗ, không giống "đổ dọc dãy".
5. Ghi chú UI: HUD vẫn `DETONATE` (việc U-77a của Gemini), không tính lỗi của commit này.

## Ghi chú cho bên chạy Unity
- `EditorApplication.Step()` vẫn hỏng → Play thời gian thực + callback `EditorApplication.update` (driver mẫu trong report).
- Công cụ screenshot MCP (`manage_camera screenshot`) có lúc **để editor ở Pause** sau khi chụp → driver đứng; dùng `ScreenCapture.CaptureScreenshot` trong callback
  hoặc gỡ `EditorApplication.isPaused = false` sau khi chụp.
- Thư mục `Assets/Screenshots/` (2 ảnh tạm của lượt này, chưa commit) còn trong cây làm việc: không phải asset game, có thể bỏ.
