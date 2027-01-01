# Màn 66 · Stair Hotel · phiếu (U-301)

**Bậc:** Thường. **Bài:** L1 "nhắm hướng đổ", biến thể "chỗ nặng là chỗ phải đánh".
**Chữ:** `tip` trống · `dud` "Where does the weight sit?" · `ftip` **"Blast under the heavy side."** (5 từ).

## Người chơi thấy gì
Một khách sạn trắng giật bốn bậc, mỗi bậc một sân thượng có bể bơi và dù, đứng trên hàng cột chạy quanh. Dưới đầu cao là bốn cột đá to sẫm màu, chỗ khác toàn cột mảnh chân cam. Thử đầu tiên: bấm mấy cột mảnh gần tay nhất. Cột mất mà khách sạn không nhúc nhích, vì sức nặng nằm trên bốn cột to. Chồng ba quả lên từng cột to, cả mặt trước lẫn mặt sau: khách sạn mất chỗ tựa và lật nguyên khối. Người chơi nào cứ dọn cột mảnh thì phải dọn gần hết mới đổ về phía thấp. Khoảnh khắc đẹp: bốn sân thượng nghiêng cùng lúc.
Khác màn kề: L65 dãy nhà xưởng vẽ, L67 cao ốc kính. Trong L40–L50 chưa có toà nhà đơn lệch tâm.

## Bố cục (toạ độ web)
Một toà dọc trục x, tâm (0, 0), dài 24 m, sâu 9 m. Bãi (0, 0) r 20, góc xa nhất 13.7 m.
| Bậc | 1 | 2 | 3 | 4 |
|---|---|---|---|---|
| x | −9 | −3 | 3 | 9 |
| Cao (m) | 61.5 | 48 | 34.5 | 21 |
Trọng tâm ở x = −3. Cột: 7 hàng theo x từ −11 tới 11.3, mỗi hàng hai cột (mặt z+ và mặt z−).

## Kết cấu và màu
Kiểu mới `g7uStair66` (`lv/K66-stair.js`): bốn bậc buộc thành một thân, tầng trệt 14 cột bê tông: 4 cột to 1.7 m ở hai hàng đầu (3 TNT một cột), 10 cột mảnh 1.05 m (1 TNT một cột); bốn sàn chuyển, phía trên là các đoạn lõi rỗng. Không luật chân: đổ theo trọng tâm thật.
Màu: trắng ngà `#FBF3E2`, lan can trắng, kính xanh ngọc `#5F9A98`, chân cột và mái che cam `#E9785C`, cột đá `#C2AF92` / `#9C8A70`, bể bơi xanh ngọc `#63C7B2`, sàn gỗ `#C98B4B`. Không xanh dương.

## Lời giải
12 quả ở đợt 1: ba quả chồng lên mỗi cột to, hai cột mặt trước và hai cột mặt sau. Web: 93.2 %.

## Số đo (web)
| Khối | Mối nối | TNT | Lời giải | Mù 6 lượt `moi` | `thuong` | `gioi` |
|---|---|---|---|---|---|---|
| 59 | 117 | 22 | 93.2 % | 5/6 (TB 89.8) | 5/6 (TB 92.0) | 6/6 (TB 96.9) |
Đứng yên 8 s: 0 gãy, lệch 0.005.
Bề rộng cột mảnh quyết định độ khó, và dốc rất gắt (18 lượt mù mỗi cỡ): 0.95 m thắng 15/15 (26 TNT) · 1.05 m 16/18 · 1.15 m 18/18 · 1.25 m 7/18 (22 TNT).
Tự phá: dồn hết bom vào một cột: 0 %. Ba trong bốn cột to (9 quả): 2 %, vẫn đứng. Hai cột to mặt trước (6 quả): 1 %. Năm cột mảnh mặt trước (5 quả) đã đủ làm nhà đổ về phía thấp: đó là lối thắng rẻ, chấp nhận ở màn Thường.
Chưa đẹp: khi cả khối lật dọc trục x, đống đổ còn cao hơn 20 m nên có lượt dừng ở 82–84 % dù không còn gì đứng.

## Rủi ro khi sang Unity
- Kết quả là "đổ hoặc không", và phụ thuộc mạnh vào sức chịu nén của cột mảnh. Phải đo lại bằng bot Unity; chỉnh bằng bề rộng cột mảnh 1.0–1.2 m, không chỉnh TNT.
- Đổ bằng trọng lực thật nên chậm: trên web mất 4–7 giây mới nằm. Nếu Unity chốt kết quả sớm thì kiểm thời gian chờ.
- Đống đổ cao: nếu Unity cũng dừng ở 82–84 % thì hạ bề ngang mỗi bậc từ 6 m xuống 5 m.

## Gợi ý art
1. Khách sạn nghỉ dưỡng trắng ngà, ban công sâu, hồ bơi xanh ngọc và dù cam trên từng bậc.
2. Bốn cột đá to sẫm màu dưới đầu cao, cột mảnh trắng chân cam ở chỗ khác: nhìn là biết chỗ nào đỡ cả nhà.
3. Đầu cao có phòng máy và biển trống màu cam, không chữ; đầu thấp có vườn cây.
