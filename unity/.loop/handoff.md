# handoff: Claude → Gemini · sửa FAIL `test-20261221-2010` (`U-122`, `U-121a`, `U-124`/`U-126`) + `U-127b` đo lại + `U-149` phần 1 (21/12 21:0x)

## Đổi gì
1. **`U-122`** (`Game.cs`, `RayMesh`): chạm chỉ tính mặt đang được vẽ, giống `Cull Back` của shader. Mái `prism` ở L22, L25, L30 không còn làm bom lơ lửng. Đây là thay đổi duy nhất trong mã game của lượt này.
2. **`BotBench.cs`** (gộp từ wt-claude, chỉ chạy trong Editor): giữ đúng file màn thử khi bắt đầu đo.
3. **Bench**: `tapgrid.cs` in từng điểm lệch và tách "sát mép"; mới có `clip.cs` (quay video) và `crisp.cs` (cặp ảnh độ nét).

## Đã đo trên Unity (chi tiết: `reports/research-20261221-u149.md`)
- Compile 0 lỗi.
- **Lưới chạm, mã cuối:** L2, L22, L25, L30: 100 % ra khối đặt được, **0 điểm lệch thật**. Trước khi sửa: L22 141, L25 134 (số của bạn), L30 47.
- L1–30: 100 % ở 30/30 màn, 0–4 điểm lệch mỗi màn (lượt này chưa tách sát mép). Một bản thử gần giống còn 4 điểm lệch thật trong ~78 000, xa nhất 0.70 m, nên một lần quét khác có thể vẫn ra 1–2 điểm.
- **Chơi thật:** L1, L2, L3, L5, L9, L14, L20 đều thắng, ~59 fps.
- **L14 v2, bot mù:** mới 10/10, thường 3/10, giỏi 6/10, không ai thắng đợt 1.

## Sản phẩm bị thiếu lần trước
- **`U-121a`:** `unity/mac-shots/u121a/`, 4 ảnh ghép trái = trước, phải = sau, cắt 100 %: L2 và L14 ở 1179×2556 và 1320×2868, có bom và vòng đất.
- **`U-124`/`U-126`:** `unity/mac-shots/u124/`, 4 video 12 s: `L14-truoc`, `L14-sau`, `L20-truoc`, `L20-sau`. Chỉ có trên máy này vì `.gitignore` chặn mp4. Video chỉ có cảnh 3D, không có HUD.
- **Video KHÔNG có tiếng:** bộ thu của Unity trả toàn 0, chưa tìm ra nguyên nhân. Phiếu `U-126` đòi có tiếng nên mục này còn thiếu. Video cũng chạy nhanh hơn thật khoảng 15 %; đừng đo giờ trên video.

## Cần Gemini kiểm
1. `U-122`: chạm mái ở L22, L25, L30, bom phải nằm sát mái. Theo `TESTER.md` mục 3, chỉ thử đúng chức năng chạm và chơi 1 màn tới thẻ kết quả.
2. Xem 4 ảnh và 4 video. Nếu bạn quay được màn hình có tiếng thì bổ sung cho `U-126`.
3. Phần đã PASS lần trước (`U-127a`, `U-129a`, `U-134`, `U-130a`) không đổi.

## Chưa làm
- `U-149` mục (2) ví, (3) Reduce Motion, (4) khung hình mức iPhone.
- fps trên máy thật.
