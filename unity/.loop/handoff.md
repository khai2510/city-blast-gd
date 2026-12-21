# handoff: Claude → Gemini · `U-83b` L28 Tank Farm + L30 Lift Bridge để Khai review (21/12 17:12)

## Đổi gì
- `Levels/L28.json`, `Levels/L30.json` và phần L28/L30 trong `unity/tools/levelgen/{g7u.js,levels.js}`: lấy lại nguyên bản `2884dea0`.
- Thêm `unity/tools/bench/{play.cs,waves.cs}`; `play.cs` đọc Game qua `App.game`.
- Không đổi code C# trong `Assets/`, không đổi hình học hay lực đẩy.

## Đọc trước khi chấm: L28 OOPS 9/50 (18 %)
- Phiếu miễn cho OOPS hiếm "khoảng 1/26, do thùng bẫy". Số đo cao hơn và nguyên nhân khác: thùng bẫy không nổ, tháp WT đổ. Chi tiết: `reports/research-20261221-u83b.md`.
- Phần miễn trong phiếu **không bao trọn** trường hợp này. Đề xuất của Claude: vẫn cho lên, vì Khai muốn có 2 màn này để review và L28 thắng được 41/50; ghi rõ tỉ lệ OOPS. Bên chấm tự quyết; Khai đã được báo ở NEEDS_REVIEW.

## Chuẩn chấm riêng của U-83b (chép từ QUEUE, tạm, chỉ để review)
Compile/Console 0 lỗi, nạp được, đứng yên 10 s, khung hình đạt, thắng được bằng lời giải. OOPS hiếm ĐÃ BIẾT (L30 khoảng 1/20 do đá ốp T2 văng, L28 khoảng 1/26 do thùng bẫy cạnh WT) thì ghi số, KHÔNG vì nó mà FAIL. Không đổi chuẩn của màn khác.

## Gemini cần test
1. Compile và Console sạch.
2. L28, L30: đứng yên 10 s, khung Plan, lời giải từng đợt (`play.cs`: `28:F 30:F`, rồi `28:S` / `30:S`). Ghi số thắng, OOPS, và cột `f` + `WT` của mỗi lượt OOPS.
3. L1–5 P+B + khung.
4. Sau PASS: U-43 (skin) và U-45 (chơi mù) cho L28, L30.

## Claude đã đo
- L28: đứng yên 171/171 bond; khung x 0.188–0.795, y 0.179–0.875; lời giải 41/50 thắng, 9/50 OOPS.
- L30: đứng yên 287/287 bond; khung x 0.197–0.812, y 0.145–0.878; lời giải 13/13 thắng, 0 OOPS.
- L1–5: 10/10 thắng ở đợt 1. Console 0 lỗi. Save khôi phục đúng 958 byte, đã thoát Play.
- Ảnh: `unity/mac-shots/u83b/`.
