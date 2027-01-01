# Màn 59 · Red Cellar · phiếu (U-301, lô L51–L60)

Bậc **Thường (N)**. Bài **L5 thứ tự nổ**. Slot 59. Ba kiểu nhà mới `g7uOffice59` (văn phòng), `g7uCellar59` (kho thùng đỏ), `g7uAnnex59` (nhà phụ) trong `lv/K59-cellar.js`. Dùng thùng đỏ có sẵn trong game, không toà xanh.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một khối văn phòng bê tông 62 m ở phía sau; từ chân nó chạy ra phía người chơi một nhà kho dài, tầng trệt để trống, bên trong là một hàng thùng đỏ thẳng tắp như ngòi nổ; bên trái là nhà phụ bốn tầng chân dày |
| Thử đầu tiên | Đánh thùng đỏ hoặc đánh kho |
| Vì sao chưa được | Thùng nổ lan dọc kho và làm sập kho, nhưng văn phòng và nhà phụ vẫn đứng |
| Cách hay | Đặt bom ở hai trụ trước của văn phòng, rồi châm hàng thùng đỏ cùng đợt: chuỗi nổ chạy tới chân văn phòng, văn phòng ngã dọc theo kho |
| Khoảnh khắc đã mắt | Lửa chạy từng thùng một về phía văn phòng, tới nơi thì cả khối 62 m nằm xuống đúng trên đường lửa |
| `ftip` (thua) | **Light the red row first.** (5 từ) |
| `dud` | "Red drums burn in a row!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Chữ T lệch: văn phòng nằm ngang phía sau, kho chạy dọc ra trước, nhà phụ ở bên trái.
| Toà | x, z | Mặt bằng (x × z) | Cao |
|---|---|---|---|
| T văn phòng, trệt mở ở mặt z+ | 1, −8.6 | 12.4 × 7.2 m | 62 m |
| C kho thùng đỏ, trệt mở ở mặt x+, z+ và z− | 3.65, 2.8 | 6.6 × 14.6 m | 15 m |
| K nhà phụ | −10.4, 5.2 | 7 × 9.8 m | 20.1 m |
Thùng đỏ (9): 6 thùng sát hàng cột sau của kho (x = 2.3, z từ 8.4 tới −2.8, cách nhau 2.2–2.3 m, hai thùng một khoang cột), 1 thùng ở khe giữa hai toà (3.35, −4.9), 2 thùng trong tầng trệt mở của văn phòng (2.35 và 4.95, −7.5), mỗi thùng cạnh một trụ trước. Góc xa nhất 17.6 m (bãi bán kính 19 m). Khối lượng: T 65 %, K 19 %, C 16 %. Chỉ còn sót: T = 21 %, K = 76 %, C = 81 %.
Khác màn bên: L58 là các dãy nhà gầy; L60 là tháp giữa bốn cánh.

## 3. Vật liệu và bảng màu
Bê tông `#D6D1C6` / `#EBE7DE` / `#A39D91`, kính `#4F6E78`, đèn `#FFC973`, vạch cảnh báo vàng `#E9B93C`, đỏ `#C93B30` (dầm kho, vành mái, thùng), cam `#E58A3C`, cây mái `#6E9A55`.
Chịu lực: văn phòng 6 trụ 1.8 m (`stiff-tip`, `pierTnt 1.45`, `shove 5`, `shoveAll 1`); kho 8 cột 1.1 m (`stiff`, `pierTnt 1.3`); nhà phụ 6 trụ 1.5 m (`stiff`, `pierTnt 1.9`: một quả chỉ làm sứt, hai quả chồng thì vỡ). Cả ba mất hai trụ cạnh nhau thì sập.

## 4. Lời giải mẫu
Đợt 1: 1 quả ở đầu kho (mặt z+) châm hàng thùng, 1 + 1 quả ở hai trụ trước của văn phòng. Đợt 2: 2 + 2 quả ở hai trụ nhà phụ.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 165 | 358 | 28 | 0 gãy, trôi 0.003 m | 75.5 → 97.7 % | 3/6 (TB 22.7 TNT) | 5/6 (TB 27.2 TNT) | 6/6 (TB 24.8 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **14/18 = 78 %** (dải Thường 70–90 %). Ván thua kết thúc trong khoảng 70–84 %: 4/4.

## 6. Tự phá
- Một quả châm hàng thùng đỏ: kho sập, 8.2 %. Không thắng bằng một quả. Dồn hết bom lên tường văn phòng, bỏ qua thùng: 69.9 %.
- Bản trước, thùng ở giữa lòng kho: một quả cho chín tiếng nổ mà không gì đổ, rất bực. Đã dời hàng thùng sát cột sau nên châm là kho sập ngay.
- Không có toà xanh gần thùng nên thùng nổ không gây thua.
- Văn phòng đổ ra sau thì kho và nhà phụ vẫn gỡ được bằng bom còn lại.

## 7. Rủi ro khi sang Unity
- Thùng đỏ trên Unity phải nổ theo hàng đợi (trễ ngắn từng thùng). Kiểm khoảng cách 2.2–3.1 m có lan đủ, và hai thùng cuối có làm yếu hai trụ trước của văn phòng.
- Thùng không tính điểm và không được bot nhắm: cần một lượt chơi tay để xem người chơi có thấy thùng qua khoang mở không.
- Văn phòng ngã dọc kho lúc kho đang sập: đo khung hình.
- Nút chỉnh độ khó là độ dày trụ nhà phụ: trụ 1.2 m (`pierTnt 1.3`) cho 18/18, trụ 1.5 m (`pierTnt 1.9`) cho 14/18.

## 8. Gợi ý art
1. Khu văn phòng bê tông sáng, sạch; màu đỏ chỉ dành cho thùng, dầm kho và vành mái để mắt đi theo đường đỏ.
2. Khoang kho mở, nền sẫm, vạch vàng hai bên hàng thùng: nhìn như đường ray dẫn tới chân văn phòng.
3. Bóng đổ trong kho nhẹ, thùng đỏ phải đọc được ở cỡ điện thoại.
