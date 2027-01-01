# Màn 60 · The Citadel · phiếu (U-301, lô L51–L60)

Bậc **Boss (B)**. Bài **L3 dọn trước, mở sau + L6 dồn bom chỗ cứng**. Slot 60. Hai kiểu nhà mới `g7uKeep60` (tháp), `g7uWard60` (cánh) trong `lv/K60-citadel.js`. Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Tháp bê tông 70 m đội vương miện thép, bốn cánh thấp mái răng cưa giữ bốn mặt, trụ to đai thép, cờ đỏ; sân trước mở thẳng tới chân tháp |
| Thử đầu tiên | Đánh chân tháp đang lộ ra. Tháp đổ, rất to, nhưng mới ≈ 73 % |
| Vì sao chưa được | Bốn cánh mới là phần khó: trụ 1.9 m đai thép, bom rải không ăn |
| Cách hay | Mỗi cánh một chồng 3–4 quả vào đúng một trụ; và cho tháp ngã lên một cánh để đỡ một chồng (lời giải mẫu không đặt quả nào ở cánh W mà vẫn được 93.4 %) |
| Khoảnh khắc đã mắt | Tháp 70 m nằm xuống đập lên một cánh, rồi từng cánh còn lại sập gọn sau mỗi cú dồn |
| `ftip` (thua) | **One good stack per wing.** (5 từ) |
| `dud` | "Steel bands need a stack!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Tháp ở giữa, bốn cánh giữ bốn mặt; hai cánh phía trước lùi lại để chừa sân trước. Đối xứng gương qua đường chéo nhìn.
| Toà | x, z | Mặt bằng (x × z) | Cao |
|---|---|---|---|
| T tháp | 0, 0 | 10.4 × 10.4 m | 70 m |
| E cánh phải | 11, −3.6 | 6.4 × 8 m | 15.4 m |
| S cánh trái | −3.6, 11 | 8 × 6.4 m | 15.4 m |
| W cánh sau trái | −11, 0 | 6.4 × 8 m | 15.4 m |
| N cánh sau phải | 0, −11 | 8 × 6.4 m | 15.4 m |
Khe tháp – cánh 2.6 m: tháp ngã về phía nào là đập trúng cánh phía đó. Góc xa nhất 16.5 m (bãi bán kính 19 m). Khối lượng: T 61 %, E 10 %, S 10 %, W 10 %, N 10 %. Chỉ còn sót: T = 23 %, E = 85 %, S = 85 %, W = 85 %, N = 85 %.
Khác màn bên: L59 là văn phòng với kho thùng đỏ; màn 61 là chợ hai tầng thấp.

## 3. Vật liệu và bảng màu
Bê tông `#BDB5A6` / `#D9D2C3` / `#8F8778` / `#676156`, thép `#56606A` / `#7C8791` / `#3A424A`, đinh tán `#9AA4AC`, khe sáng `#FFB85C`, cờ đỏ `#B2352F`, vàng `#D9A23C`.
Chịu lực: tháp 8 trụ 1.4 m, mất hai trụ gần nhau thì ngã về phía đó (`stiff-tip`, `reach 2.6`, `pierTnt 1.3`, `shove 5`, `shoveAll 1`); mỗi cánh 4 trụ 1.9 m đai thép, mất một trụ là sập (`weak`, `pierTnt 3`): một chồng 3–4 quả đúng trụ là xong một cánh.

## 4. Lời giải mẫu
Đợt 1: 2 + 2 quả ở hai trụ mặt x− của tháp (ngã lên cánh W) và 4 quả ở một trụ cánh E. Đợt 2: 4 quả ở một trụ cánh S, 4 quả ở một trụ cánh N.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 159 | 340 | 30 | 0 gãy, trôi 0.004 m | 76.2 → 93.4 % | 0/6 (TB 30 TNT) | 3/6 (TB 28.8 TNT) | 6/6 (TB 27.5 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **9/18 = 50 %** (dải Boss 30–50 %). Ván thua kết thúc trong khoảng 70–84 %: 9/9.
Điểm cuối từng ván: moi 74, 74, 72, 78, 76, 74 · thuong 81, 89, 98, 89, 82, 78 · gioi 92, 88, 94, 91, 91, 90.

## 6. Tự phá
- Một quả đúng trụ tháp: 0.6 %. Rải hết bom lên tường: 1.4 %. Tháp chỉ ngã khi mất hai trụ gần nhau và mỗi cánh là một nhóm riêng, nên dồn hết bom vào một điểm không thắng được.
- Bắn rải từng quả: tháp đổ, các cánh còn nguyên, cả 6 lượt của vai moi dừng ở 72–78 %. Người chơi thấy rõ còn mấy cánh và chữ thua nói cách.
- Không toà xanh. Hai cánh sau khuất ở góc mở, xoay một lần là thấy đủ trụ.

## 7. Rủi ro khi sang Unity
- Trên Unity máu không hồi giữa các đợt: bom rải nhiều đợt có thể phá được trụ cánh. Nếu thắng quá 5/10: tăng `pierTnt` cánh lên 3.8.
- Tháp 70 m đứng giữa bốn cánh: kiểm đứng yên 10 giây, và khi ngã không kẹt giữa hai cánh.
- Nhiều khối lớn rơi cùng lúc: đo khung hình lúc tháp chạm cánh.

## 8. Gợi ý art
1. Thành trì bê tông hiện đại: khối nặng, khe sáng hẹp màu cam, vương miện thép; trời sẫm hơn các màn trước.
2. Đai thép và đinh tán ở trụ bốn cánh phải nổi rõ: đó là chỗ người chơi cần dồn bom.
3. Cờ đỏ dài ở mặt ngoài mỗi cánh để đếm được còn mấy cánh.
