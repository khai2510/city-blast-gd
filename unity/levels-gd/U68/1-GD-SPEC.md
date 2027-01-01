# Màn 68 · Archive Block · phiếu (U-301)

**Bậc:** Thường. **Bài:** L3 "dọn mặt trước, rồi mở chân sau".
**Chữ:** `tip` trống · `dud` "Something hides its feet." · `ftip` **"Clear the front, then the feet."** (6 từ).
Màn này trước ở vị trí 69; 01/01 13:55 đổi chỗ với Harbour Lodgings theo nhịp khó mới (đuôi 9 phải rất dễ).

## Người chơi thấy gì
Một tháp lưu trữ gần như không cửa sổ, sống tường dày, biểu tượng quyển sách mở trên cao. Ba dãy phòng đọc gạch đỏ thấp ôm lấy chân tháp thành chữ U, che kín mặt trước. Thử đầu tiên: bấm vào thứ thấy được, tức chân phòng đọc: phòng đọc sập, tháp không nhúc nhích. Bụi tan thì lộ ba cột đỡ cả mặt trước tháp: đợt sau bắn cột, tháp gục xuống sân vừa dọn. Ai xoay ra sau thấy ba khối đá dày: phá được nhưng tốn năm quả mỗi khối, tháp ngả ra sau và còn ít nhất một phòng đọc. Khoảnh khắc đẹp: tháp 66 m ngả về phía người chơi, biểu tượng quyển sách đập xuống giữa sân.
Khác màn kề: L67 cao ốc kính khoác lưới thép đứng rời ba nhà, L69 mười hai nhà trọ vòng cung. Khác L42/L47 (nhà thấp đứng lẻ phía trước): ở đây nhà thấp ôm kín chân tháp thành một sân chữ U.

## Bố cục (toạ độ web)
Bãi (0, 0) r 19, góc xa nhất 13.3 m.
| Id | Nhà | Vị trí (x, z) | Đáy | Cao |
|---|---|---|---|---|
| M | tháp lưu trữ | (0, −5.2) | 11 × 9 | 66 |
| F | phòng đọc trước | (0, 3.7) | 13.2 × 4.4 | 15.8 |
| E | phòng đọc phải | (8.9, −0.45) | 4.2 × 12.1 | 15.8 |
| W | phòng đọc trái | (−8.9, −0.45) | 4.2 × 12.1 | 15.8 |
Khe giữa phòng đọc trước và hàng cột tháp khoảng 2.2 m, tầm nổ tới cột đã yếu: không cắt được cột khi phòng đọc còn đứng.

## Kết cấu và màu
Hai kiểu mới trong `lv/K68-archive.js`.
- `g7uArchive68`: ba cột trước 1.9 m (4 TNT một cột), ba khối đá sau 3.0 × 2.4 m (5 TNT một khối), sàn trệt tách làm hai tấm (trước và sau, để không còn mẩu sàn đứng trên khối đá khi tháp đã đổ), thân 12 khối liền 11 × 4.8 × 9 m, mối nối loại `core`, mỗi khối chịu 12 TNT: bắn vào thân chỉ nứt. Luật chân `stiff-tip`, `reach 2.05`, `shove 2.5`, `pierTnt 3.4`: mất hai cột trước liền nhau thì tháp ngả về trước; mất một cột trước và một khối đá sau cùng bên thì ngả sang bên đó.
- `g7uReading68`: nhà gạch 3 tầng, trụ 0.9 m, vách gạch, sàn nhẹ. Hai bên `weak-tip` (mất một trụ là đổ), phòng trước `stiff-tip` `reach 1.6` (mất hai trụ liền nhau), `pierTnt 1.3`, `shove 2`; lưng phòng trước có trụ ốp đá (3 TNT) nên không đổ ngược vào tháp.
Màu: tháp đá vàng nghệ `#D6A668` / `#B98A50`, gờ `#F1DDB4`, khe cửa `#4A3B30`; phòng đọc gạch `#A9503A`, viền `#F6E6C4`, mái xanh rêu `#3F6B5C`. Không xanh dương.

## Lời giải
Hai đợt, 16 quả (62 % số TNT). Đợt 1: 8 quả vào ba phòng đọc (phòng trước 2 + 2, hai bên mỗi bên 2), được 15 %. Đợt 2: 4 + 4 quả vào hai cột trước của tháp. Web: 15.3 → 94.9 %.

## Số đo (web)
| Khối | Mối nối | TNT | Lời giải | Mù 6 lượt `moi` | `thuong` | `gioi` |
|---|---|---|---|---|---|---|
| 198 | 439 | 26 | 15.2 → 92.1 % | 6/6 (TB 95.3) | 3/6 (TB 53.9) | 5/6 (TB 92.4) |
Đo với `KEEPHP=1`. Tổng 14/18 = 78 %, không ai thắng ở đợt 1; TNT dùng trung bình 23.3/26 = 90 %. Vai `gioi` kém `moi` đúng 1 lượt (thua ở 80 %, còn phòng đọc trước). Ba lượt `thuong` thua ở 15–18 %: dọn xong mặt trước nhưng đợt sau bắn sang bên, tháp còn nguyên; đó là lỗi màn này muốn dạy.
Đứng yên 8 s: 0 gãy, lệch 0.007.
Tự phá: 24–26 quả vào một trụ phòng đọc trước: 5 %. Một khối đá sau 26 quả: 76 %. Hai khối đá sau 4 + 4 quả: 2 %; 5 + 5 quả: 81 %, còn phòng đọc phải. Đi bên hông (cột trước trái 4, khối đá sau trái 5): 79 %, thêm 6 quả vào hai phòng còn lại là 98 %, tức 15 quả, không rẻ hơn lời giải. Chỉ dọn phòng trước (4 quả) rồi bắn cột: 89 % với 12 quả. Quét 17 cách bắn 8 quả quanh chân tháp: chỉ thắng khi bắn thẳng vào hai cột trước, mà lúc phòng đọc còn đứng thì không thấy và không bấm được.

## Rủi ro khi sang Unity
- Hai tấm sàn trệt phải giữ hai số tầng khác nhau (trước 0, sau 1) khi nhập: nếu gộp lại, mẩu sàn trên khối đá còn đứng và người chơi kẹt ở 83–84 %.
- Ba cột trước đỡ nửa tháp: mảnh phòng đọc sập có thể đập gãy cột, tháp đổ sớm ngay đợt 1. Trên web không xảy ra; nếu Unity xảy ra thì nới khe thêm 0.5 m.
- Ba khối đá sau là bản lề. Nổ chồng có thể cắt mối nối đất: thử 4 quả vào một khối, tháp phải đứng.
- Mảnh phòng đọc có thể phủ lên chân cột: kiểm bấm được cột sau đợt 1.
- Thân tháp dùng loại khối mới `g7uRcCore` (giống `g7uPtCore`, mối nối `core`): kiểm bảng vật liệu trong JSON.

## Gợi ý art
1. Tháp đá vàng nghệ kín mít, khe cửa hẹp, sống tường dày chạy suốt: nhìn là thấy nặng.
2. Phòng đọc gạch đỏ ấm, cửa vòm kính, mái xanh rêu có ô lấy sáng; đối lập nhẹ với tháp.
3. Biểu tượng quyển sách mở màu kem trên nền xanh, không chữ.
