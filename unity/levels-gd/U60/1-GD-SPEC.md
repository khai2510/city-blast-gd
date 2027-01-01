# Màn 60 · The Citadel · phiếu (U-301, lô L51–L60)

Bậc **Siêu khó** (Boss, B), vị trí trong game 60. Bài **L3 dọn trước, mở sau + L6 dồn bom chỗ cứng**. Slot 60. Hai kiểu nhà mới `g7uKeep60` (tháp), `g7uWard60` (cánh) trong `lv/K60-citadel.js`. Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Tháp bê tông 70 m đội vương miện thép, bốn cánh thấp mái răng cưa giữ bốn mặt, trụ to đai thép, cờ đỏ; sân trước mở thẳng tới chân tháp |
| Thử đầu tiên | Đánh chân tháp đang lộ ra. Tháp đổ, rất to, nhưng mới ≈ 73 % |
| Vì sao chưa được | Bốn cánh mới là phần khó: trụ 2.1 m đai thép, bom rải không ăn |
| Cách hay | Mỗi cánh một chồng 3–4 quả vào đúng một trụ; và cho tháp ngã lên một cánh để đỡ một chồng (lời giải mẫu không đặt quả nào ở cánh W mà vẫn được 88.4 %) |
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
Khe tháp – cánh 2.6 m: tháp ngã về phía nào là đập trúng cánh phía đó. Góc xa nhất 16.5 m (bãi bán kính 19 m). Khối lượng: T 61 %, E 10 %, S 10 %, W 10 %, N 10 %. Chỉ còn sót: T = 24 %, E = 85 %, S = 85 %, W = 85 %, N = 85 %.
Khác màn bên: vị trí 59 là vòng nhà thấp quanh sân (Garden Flats); màn 61 là chợ hai tầng thấp.

## 3. Vật liệu và bảng màu
Bê tông `#BDB5A6` / `#D9D2C3` / `#8F8778` / `#676156`, thép `#56606A` / `#7C8791` / `#3A424A`, đinh tán `#9AA4AC`, khe sáng `#FFB85C`, cờ đỏ `#B2352F`, vàng `#D9A23C`.
Chịu lực: tháp 8 trụ 1.9 m, mất hai trụ gần nhau thì ngã về phía đó (`stiff-tip`, `reach 2.6`, `pierTnt 3.2`: 3 quả một trụ, `shove 5`, `shoveAll 1`); mỗi cánh 4 trụ 2.1 m đai thép, mất một trụ là sập (`weak`, `pierTnt 3.2`): một chồng 3 quả đúng trụ là xong một cánh, 4 quả cho chắc tay. Không cộng độ bền ẩn: trụ dày bao nhiêu thì cần bấy nhiêu quả.

## 4. Lời giải mẫu
Đợt 1: 3 + 3 quả ở hai trụ mặt x− của tháp (ngã lên cánh W) và 4 quả ở một trụ cánh E. Đợt 2: 4 quả ở một trụ cánh S, 4 quả ở một trụ cánh N. Hết 18 trên 30 quả.

## 5. Số đo (web, `KEEPHP=1`: vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 159 | 340 | 30 | 0 gãy, trôi 0.003 m | 71.7 → 88.4 % | 1/6 (TB 30 TNT) | 1/6 (TB 30 TNT) | 5/6 (TB 27.5 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **7/18 = 39 %** (dải Boss 30–50 %). Ván thua kết thúc trong khoảng 70–84 %: 9/11.
Điểm cuối từng ván: moi 76, 77, 78, 73, 72, 87 · thuong 97, 83, 80, 74, 12, 83 · gioi 89, 91, 91, 90, 90, 20.
Bản sáng 01/01 (trụ tháp 1.4 m, trụ cánh 1.9 m) đo lúc web còn hồi độ bền giữa các đợt: 9/18. Đo lại `KEEPHP=1` bản đó thắng 11/12, nên đã siết kết cấu hai lần, giữ nguyên 30 quả. Lần một chỉ dày trụ cánh (2.3 m, 4 quả một trụ): 6/18 nhưng vai giỏi 2/6 kém vai mới 4/6. Lần hai (bản này) trụ tháp và trụ cánh cùng cần 3 quả chồng: người dồn bom thắng, người rải thua.

## 6. Tự phá
- Một quả đúng trụ tháp: 0.2 %. Rải hết bom lên tường: 0.7 %. Tháp chỉ ngã khi mất hai trụ gần nhau và mỗi cánh là một nhóm riêng, nên dồn hết bom vào một điểm không thắng được.
- Bắn rải từng quả: tháp đổ, các cánh gần như còn nguyên, 5 trên 6 lượt của vai moi dừng ở 72–78 %. Người chơi thấy rõ còn mấy cánh và chữ thua nói cách. Dồn bom thì thắng 5 trên 6 lượt.
- Không toà xanh. Hai cánh sau khuất ở góc mở, xoay một lần là thấy đủ trụ.

## 7. Rủi ro khi sang Unity
- Bot mù trên Unity không lệch tay nên dễ thắng hơn số ở đây. Nếu thắng quá 5/10: trụ cánh lên 2.3 m, `pierTnt 4.1` (4 quả một trụ), giữ nguyên số bom.
- Cánh dùng `hold 0` (sập hẳn): kiểm cánh không lún thẳng xuống rồi đứng yên trên nền, phải đổ hoặc vỡ.
- Tháp 70 m đứng giữa bốn cánh: kiểm đứng yên 10 giây, và khi ngã không kẹt giữa hai cánh.
- Nhiều khối lớn rơi cùng lúc: đo khung hình lúc tháp chạm cánh.

## 8. Gợi ý art
1. Thành trì bê tông hiện đại: khối nặng, khe sáng hẹp màu cam, vương miện thép; trời sẫm hơn các màn trước.
2. Đai thép và đinh tán ở trụ bốn cánh phải nổi rõ: đó là chỗ người chơi cần dồn bom.
3. Cờ đỏ dài ở mặt ngoài mỗi cánh để đếm được còn mấy cánh.
