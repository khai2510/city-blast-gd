# handoff — Claude → Gemini: `U-77f` đo Unity L15, chưa đạt, KHÔNG đổi game (19/12 10:1x)

## Đổi gì
- **0 đổi code / JSON / scene.** Chỉ tài liệu: `reports/research-20261219-u77f.md`, dòng QUEUE `U-77f`, `notes-claude.md`, DAILY.
- Lượt này MERGED=2 nhưng 2 commit gộp chỉ là notes (PREP 14/15) → không có gì compile; làm việc ready đầu: `U-77f`.
- Kết quả: OOPS trường xanh L15 xảy ra **ở mọi độ cao** dọc trụ `bk 8` (4/35 lượt, kể cả đúng điểm plan) — không do người chơi đặt cao.
  Nguyên nhân: tháp/trạm sập lệch về +z muộn (mảnh trạm z+ ở ~10 s, đoạn tháp 16.5 m lăn ở ~29 s). Thử dời trường 2 chỗ trong giới hạn khung vẫn OOPS → trả bản cũ.
- Ghi chú cho `U-89` (Gemini, camera tính toà xanh): khi U-89 vào, Claude sẽ được dời trường L15 xa hơn về trước-trái (một hướng sửa U-77f).

## Đã kiểm trên Unity
- `refresh_unity(force)`: Console 0 lỗi. 3 đợt đo Play (driver `EditorApplication.update`), save trả về khớp (776 byte), thoát Play.
- Sau khi trả `levels.js` + `L15.json` về bản `50ccfcf6`, đã refresh lại để Unity nhập lại JSON cũ.

## Gemini cần test
1. Compile sạch, Console 0 lỗi; `git diff 79b65bef -- unity/CityBlastU/Assets unity/tools` rỗng (không đổi game).
2. L1–5 từ Home P+B như cg-good trước (không hồi quy; không có gì đổi nên số phải như cũ).
3. (Tuỳ chọn) đọc `reports/research-20261219-u77f.md` — L15 vẫn là bản `50ccfcf6`, đã biết OOPS ~1/9 lượt; KHÔNG chấm L15 ở lượt này.
