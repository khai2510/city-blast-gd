# Màn 59 · Red Cellar · phiếu (U-301, lô L51–L60)

Bậc **Thường (N)**. Bài **L5 thứ tự nổ**. Slot file 59. Ba kiểu nhà mới `g7uOffice59` (văn phòng), `g7uCellar59` (kho thùng đỏ), `g7uAnnex59` (nhà phụ) trong `lv/K59-cellar.js`. Dùng thùng đỏ có sẵn trong game, không toà xanh.
**Vị trí trong game: 58** (nhịp khó 01/01 trưa: vị trí 59 phải là màn rất dễ, nên Red Cellar dời lên 58, Garden Flats về 59). Tên file vẫn theo số 59.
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
Thùng đỏ (9): 6 thùng sát hàng cột sau của kho (x = 2.3, z từ 8.4 tới −2.8, cách nhau 2.2–2.3 m, hai thùng một khoang cột), 1 thùng ở khe giữa hai toà (3.35, −4.9), 2 thùng trong tầng trệt mở của văn phòng (2.35 và 4.95, −7.5), mỗi thùng cạnh một trụ trước. Góc xa nhất 17.6 m (bãi bán kính 19 m). Khối lượng: T 63 %, K 22 %, C 15 %. Chỉ còn sót: T = 22 %, K = 74 %, C = 81 %.
Khác màn bên: vị trí 57 là khối văn phòng gạch che nhà giao dịch sắt; vị trí 59 là vòng nhà thấp quanh sân.

## 3. Vật liệu và bảng màu
Bê tông `#D6D1C6` / `#EBE7DE` / `#A39D91`, kính `#4F6E78`, đèn `#FFC973`, vạch cảnh báo vàng `#E9B93C`, đỏ `#C93B30` (dầm kho, vành mái, thùng), cam `#E58A3C`, cây mái `#6E9A55`.
Chịu lực: văn phòng 6 trụ 2 m (`stiff-tip`, `pierTnt 1.9`: 1 quả cộng thùng đỏ nổ cạnh trụ là đủ, không có thùng thì 2 quả; `shove 5`, `shoveAll 1`); kho 8 cột 1.1 m (`stiff`, `pierTnt 1.3`: 1 quả một cột); nhà phụ 6 trụ 2.1 m (`stiff`, `pierTnt 3.8`: phải chồng đủ 4 quả mới vỡ). Cả ba mất hai trụ cạnh nhau thì sập.

## 4. Lời giải mẫu
Đợt 1: 1 quả ở đầu kho (mặt z+) châm hàng thùng, 1 + 1 quả ở hai trụ trước của văn phòng. Đợt 2: 4 + 4 quả ở hai trụ nhà phụ. Hết 11 trên 32 quả (34 %); đợt 1 một mình mới được ≈ 70 %.

## 5. Số đo (web, `KEEPHP=1`: vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 165 | 358 | 32 | 0 gãy, trôi 0.002 m | 69.7 → 90.2 % | 5/6 (TB 23.3 TNT) | 5/6 (TB 29.8 TNT) | 6/6 (TB 28.2 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **16/18 = 89 %** (dải Thường 70–90 %). Ván thua kết thúc trong khoảng 70–84 %: 1/2. Thắng ngay đợt 1: 1/18 (`gioi`, 12 quả dồn vào chân văn phòng, 88 %).
Các vòng trước: bản sáng 14/18 lúc web còn hồi độ bền, đo lại `KEEPHP=1` thành 11/12. Dày cột kho lên 1.35 m được 16/18, nhưng châm thùng không còn làm sập kho nên bỏ. Nhà phụ 2 quả một trụ (28 quả): 33/36 = 92 %, hơi dễ, và cả lời giải chỉ hết 7 quả. Bản này: nhà phụ 4 quả một trụ, 32 quả.

## 6. Tự phá
- Một quả châm hàng thùng đỏ: kho sập, 7.2 %. Không thắng bằng một quả. Dồn hết bom lên tường văn phòng, bỏ qua thùng: 8 %.
- Bản trước, thùng ở giữa lòng kho: một quả cho chín tiếng nổ mà không gì đổ, rất bực. Đã dời hàng thùng sát cột sau nên châm là kho sập ngay.
- Không có toà xanh gần thùng nên thùng nổ không gây thua.
- Văn phòng đổ ra sau thì kho và nhà phụ vẫn gỡ được bằng bom còn lại.

## 7. Rủi ro khi sang Unity
- Thùng đỏ trên Unity phải nổ theo hàng đợi (trễ ngắn từng thùng). Kiểm khoảng cách 2.2–3.1 m có lan đủ, và hai thùng cuối có làm yếu hai trụ trước của văn phòng.
- Thùng không tính điểm và không được bot nhắm: cần một lượt chơi tay để xem người chơi có thấy thùng qua khoang mở không.
- Văn phòng ngã dọc kho lúc kho đang sập: đo khung hình.
- Nút chỉnh độ khó là độ dày trụ nhà phụ (đang 2.1 m, 4 quả một trụ). Bot mù trên Unity không lệch tay nên dễ thắng hơn số ở đây: nếu thắng trên 9/10 thì dày trụ văn phòng lên 2.4 m, `pierTnt 2.8` (2 quả cộng thùng đỏ), và dời hai thùng trong văn phòng vào sau trụ vì trụ dày sẽ chạm thùng. Nếu thắng dưới 7/10 thì nhà phụ về 1.9 m, `pierTnt 2.8` (3 quả một trụ). Không bớt bom.

## 8. Gợi ý art
1. Khu văn phòng bê tông sáng, sạch; màu đỏ chỉ dành cho thùng, dầm kho và vành mái để mắt đi theo đường đỏ.
2. Khoang kho mở, nền sẫm, vạch vàng hai bên hàng thùng: nhìn như đường ray dẫn tới chân văn phòng.
3. Bóng đổ trong kho nhẹ, thùng đỏ phải đọc được ở cỡ điện thoại.
