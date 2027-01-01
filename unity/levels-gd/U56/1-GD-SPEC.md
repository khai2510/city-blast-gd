# Màn 56 · Opera Steps · phiếu (U-301, lô L51–L60)

Bậc **Thường (N)**. Bài **L4 phá trên, gỡ dưới**. Slot 56. Ba kiểu nhà mới `g7uStage56` (đế tháp sân khấu), `g7uFly56` (dải kính và tháp sân khấu), `g7uHall56` (sảnh và hai cánh) trong `lv/K56-opera.js`. Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một nhà hát trên một trục: thềm bậc trải thảm đỏ, sảnh kính mái vòm rộng, hai cánh thấp hai bên, tháp sân khấu 63 m phía sau |
| Thử đầu tiên | Đánh chân tháp sân khấu |
| Vì sao chưa được | Đế tháp là khối đá cao 11 m, trụ dày: bom rải chỉ làm sứt, muốn phá phải chồng 3–4 quả mỗi trụ |
| Cách hay | Nhìn lên: ngay trên đế có một dải kính sáng đèn với cột mảnh 1.25 m. Phá dải kính đó, tháp phía trên rơi xuống, đè nát sảnh |
| Khoảnh khắc đã mắt | Cả tháp gãy ngang ở dải kính sáng rồi úp xuống mái vòm của sảnh |
| `ftip` (thua) | **Thick below? Break it above.** (5 từ) |
| `dud` | "The glass belt above is thin!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Đối xứng qua trục z.
| Toà | x, z | Mặt bằng (x × z) | Cao |
|---|---|---|---|
| S đế tháp sân khấu | 0, −7.1 | 9.2 × 8.4 m | 11 m |
| T dải kính và tháp, đứng trên S | 0, −7.1 | 9.2 × 8.4 m | 11 → 63 m |
| F sảnh mái vòm | 0, 5 | 12.8 × 7.8 m | 15 m |
| W, E hai cánh | ∓11.4, −1 | 5.8 × 12 m | 15.2 m |
Khe T – F 4 m, F – cánh 2.1 m. Góc xa nhất 16.3 m (bãi bán kính 19 m). Khối lượng: T 48 %, F 14 %, W 13 %, E 13 %, S 12 %. Chỉ còn sót: T = 31 %, F = 82 %, W = 82 %, E = 82 %, S = 86 %. Chỉ còn đế S đứng là vừa đủ thắng; sót một cánh hay sót sảnh thì chưa đủ.
Khác màn bên: vị trí 55 là ba dãy nhà in gầy; vị trí 57 là khối văn phòng che nhà giao dịch sắt.

## 3. Vật liệu và bảng màu
Bê tông sáng `#EAE5DB` / `#C4BDB0` / `#8F887C`, kính `#79AEB8` / `#4F7F8A`, đèn ấm `#FFCE86`, mái `#B9C4C6`, thảm đỏ `#B23A3A`, chỉ vàng `#DCA848`, thềm đá `#E4DCCB`.
Chịu lực: đế S 4 trụ đá 1.7 m (`stiff-tip`, `pierTnt 3`, mỗi trụ cần 3–4 quả chồng, mất hai trụ thì cả tháp ngã); dải kính 8 cột 1.25 m (`stiff-tip`, `pierTnt 2.2`: 2 quả một cột, mất hai cột cạnh nhau thì tháp ngã về phía đó); sảnh là khung kính mảnh (`weak`, `pierTnt 1.3`, 1 quả đúng cột là sập); hai cánh cột 1.25 m (`weak`, `pierTnt 1.9`, 2 quả đúng một cột là sập).

## 4. Lời giải mẫu
Đợt 1: 2 + 2 quả ở hai cột mặt z+ của dải kính, tháp úp xuống sảnh. Đợt 2: 2 + 2 quả ở mỗi cánh. Hết 12 trên 32 quả; đợt 1 một mình mới được ≈ 76 %.

## 5. Số đo (web, `KEEPHP=1`: vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 199 | 450 | 32 | 0 gãy, trôi 0.006 m | 76.7 → 97.8 % | 6/6 (TB 27.7 TNT) | 4/6 (TB 31 TNT) | 6/6 (TB 24.5 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **16/18 = 89 %** (dải Thường 70–90 %). Hai ván thua là người bắn chùm chỉ đánh chân các nhà thấp, không nhìn lên dải kính (dừng ở 25–26 %). Một lượt của vai giỏi thắng ngay đợt 1 với 12 quả (37 % số bom).
Điểm cuối từng ván: moi 98, 99, 99, 98, 99, 96 · thuong 99, 99, 99, 99, 26, 25 · gioi 85, 95, 98, 92, 98, 86.
Bản sáng 01/01 (cột dải kính 1 m, 1 quả một cột) đo lúc web còn hồi độ bền giữa các đợt: 16/18. Đo lại `KEEPHP=1` bản đó thắng 11/12 và có hai lượt thắng ngay đợt 1, nên đã siết kết cấu hai lần, giữ nguyên 32 quả: dải kính 1.25 m (2 quả một cột): 16/18; thêm cột hai cánh 1.25 m (2 quả một cột): vẫn 16/18 nhưng vai rải phải dùng 27.7 quả thay vì 21.7.

## 6. Tự phá
- Một quả đúng cột dải kính: 1 %. Phá bằng chân vẫn được nhưng tốn gấp đôi: 6–8 quả chồng vào hai trụ, so với 4 quả ở dải kính.
- Đánh dải kính mặt sau thì tháp ngã ra sau, sảnh còn đứng (còn sót sảnh = 82 %), phải gỡ thêm.
- Không toà xanh. Dải kính cao 11–16.6 m, thấy được ở cả góc trước và góc sau.

## 7. Rủi ro khi sang Unity
- Quan trọng nhất: luật trụ của T nằm ở tầng 1 (đứng trên đế S, chung `bg 561`). File xuất có ghi nhóm trụ theo chỉ số; cần kiểm Unity đọc đúng nhóm này và tháp không tụt khỏi đế khi đứng yên 10 giây.
- Đế S cứng: kiểm phần đế còn lại không chặn điểm thắng (web tính còn S = 86 %, sát ngưỡng 85 %). Vết nứt giữ giữa các đợt nên bom rải nhiều đợt có thể phá được đế: lối thứ hai này chấp nhận được.
- Bot mù trên Unity không lệch tay nên dễ thắng hơn số ở đây. Nếu thắng trên 9/10: cột hai cánh lên 1.4 m, `pierTnt 2.8` (3 quả một cột), không bớt bom.
- Mảnh kính nhiều khi tháp gãy: đo khung hình.

## 8. Gợi ý art
1. Nhà hát bê tông trắng và kính lúc chạng vạng, đèn sảnh vàng ấm, thảm đỏ chạy xuống thềm.
2. Dải kính dưới tháp sáng đèn nhất màn để mắt tự tìm tới; đế đá bên dưới tối và nặng.
3. Mái vòm sảnh cong rộng, mép vàng mảnh; quảng trường trước thềm trống.
