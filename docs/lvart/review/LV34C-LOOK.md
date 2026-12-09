# L34c Rivet Depot (lane C WIP e1cc086, ?wip=1): soát nhìn (Level Art, 09/12 22:45)
Vấn đề (AI tester 3/3 thắng): không ai dùng thùng (bài "thả tháp lên thùng" không đọc được); khối xám phía sau bị tháp che lúc mở màn.

## Đã sửa (lvart, chỉ nhìn, tông bê tông, không dấu chỉ chỗ)
- 6 thùng đỏ rời rạc trên cát → bãi nhiên liệu: sân bê tông sẫm dầu `#5E5A55` dưới thùng + bờ bao bê tông thấp 0,6 m `#A9A398` ba phía, mở về phía tháp (đúng kiểu kho nhiên liệu thật). `lv34c-drum-yard.png` (trái trước / phải sau).
- Gắn vào nền T_base (đứng yên). Màn 34 hiện hành (không wip) không có thùng → công thức tự bỏ qua.
- Vật lý: bật = tắt (1e1c75e94de7 / 74b118785a66 bản wip); 58/58 màn bật = tắt.

## Không sửa được bằng trang trí (đề xuất cho lane C)
1. Thùng quá nhỏ ở 393 px (≈ 6 × 10 px mỗi thùng): bài học cần bãi thùng to hơn: 2 hàng × 5 thùng xếp 2 tầng, hoặc thùng sát hẳn chân phải tháp (bãi bắt đầu ngay mép chân, không cách 3 m).
2. PICK-34 đặt tháp **lệch trái** trục để hướng đổ sang phải (về thùng) đọc ra từ bố cục; bản dựng đặt tháp gần giữa → hướng đổ không rõ. Dời tháp sang trái ~3 m.
3. Khối xám Q (sau, phải) bị tháp che một phần: dời Q sang phải ~2 m (PICK-34c: x 4…10 → 6…12, vẫn trước mép xưởng phải) hoặc sẽ tự hết khi tháp dời trái.
