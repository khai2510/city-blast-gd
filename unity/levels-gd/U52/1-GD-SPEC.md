# Màn 52 · Corner Bakery · phiếu (U-301, lô L51–L60)

Bậc **Thường (N)**. Bài **L1 ngắm hướng đổ**. Slot 52. Hai kiểu nhà mới `g7uCorner52` (tháp góc phố), `g7uWing52` (dãy cửa hàng) trong `lv/K52-corner.js`. Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **CHƯA vào game** (build 01/01 10:2x): trên Unity quá dễ cho bậc Thường, bot mù 30/30 (§9). JSON xuất thử cất ở `/tmp/u301b/L52/parked/` (mất khi khởi động lại; xuất lại bằng `export-levels.js … 52`).
Trước: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một góc phố: tiệm bánh dưới chân tháp gạch kính 62 m có cột kính tròn chạy suốt góc, hai dãy cửa hàng 4 tầng chạy lùi về hai phía, mái hiên sọc |
| Thử đầu tiên | Đánh chân tháp ở hai mặt phố đang nhìn thấy |
| Vì sao chưa được | Tháp ngã ra đường trống phía người chơi, hai dãy nhà vẫn đứng (≈ 62 %). Phải đánh từng dãy riêng, dễ hết bom |
| Cách hay | Xoay máy, đánh hai trụ mặt trong của tháp: tháp nằm dài lên một dãy nhà |
| Khoảnh khắc đã mắt | Tháp 62 m nằm dọc theo dãy cửa hàng, mái hiên và kính văng dọc cả phố |
| `ftip` (thua) | **Aim the tall one at others.** (6 từ) |
| `dud` | "It fell the wrong way!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Chữ L: tháp ở góc gần người chơi, hai dãy chạy lùi theo −x và −z, sân trong phía sau để trống.
| Toà | x, z | Mặt bằng (x × z) | Cao |
|---|---|---|---|
| T tháp góc | 7.2, 7.2 | 7.2 × 7.2 m | 62.6 m |
| W dãy trái | −6.2, 7.6 | 13.2 × 5.8 m | 17.9 m |
| N dãy phải | 7.6, −6.2 | 5.8 × 13.2 m | 17.9 m |
Khe tháp – dãy 3.2 m. Góc xa nhất 16.8 m (bãi bán kính 19 m). Khối lượng: T 53 %, W 23 %, N 23 %. Chỉ còn sót: T = 28 %, W = 75 %, N = 75 %.
Khác màn bên: L51 là hai dãy nhà thấp đối mặt; L53 là ba xưởng song song.

## 3. Vật liệu và bảng màu
Gạch `#B65A40`, trụ `#8A4030`, nẹp đá `#E6DAC2`, kính `#5E8791` / `#86AEB2`, chóp xanh đồng `#4D6B5E`, hiên đỏ `#C8473A` (tháp) và xanh ngọc `#2F8A78` (dãy), biển ổ bánh vàng `#D9964A`.
Chịu lực: tháp đứng trên 4 trụ gạch 2.1 m (`stiff-tip`, mất hai trụ bất kỳ thì ngã, `pierTnt 2.2`: 2 quả một trụ, `shove 5`, `shoveAll 1`); dãy có 4 × 2 trụ 1.6 m (`pierTnt 2.8`: 3 quả một trụ, mất hai trụ cạnh nhau thì ngã). Trụ dày lên nhìn thấy được, không cộng độ bền ẩn.

## 4. Lời giải mẫu
Đợt 1: 2 + 2 quả ở hai trụ mặt x− của tháp, tháp ngã dọc dãy W. Đợt 2: 3 + 3 quả ở hai trụ giữa dãy N và 3 + 3 quả ở hai trụ giữa dãy W. Hết 16 trên 28 quả; đợt 1 một mình mới được ≈ 66 %.

## 5. Số đo (web, `KEEPHP=1`: vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 181 | 412 | 28 | 0 gãy, trôi 0.003 m | 66.5 → 98.3 % | 12/12 (TB 25.3 TNT) | 5/12 (TB 27.3 TNT) | 11/12 (TB 24.3 TNT) |
Chơi mù có độ lệch tay, 36 lượt: **28/36 = 78 %** (dải Thường 70–90 %). Điểm cuối từng ván: moi 100, 91, 98, 91, 88, 91, 97, 93, 94, 86, 93, 90 · thuong 88, 28, 89, 89, 17, 26, 28, 90, 91, 28, 28, 28 · gioi 99, 78, 99, 99, 99, 98, 99, 99, 98, 99, 100, 99. Ván thua của người bắn chùm là dồn hai đợt đầu vào hai dãy thấp, tháp vẫn đứng (dừng ở 17–28 %); ván thua của vai giỏi là sót một dãy (78 %). Vai giỏi kém vai mới một ván trên 12: nằm trong sai số, không phải màn phạt người dồn bom.
Bản sáng 01/01 (trụ tháp 1.9 m, trụ dãy 1.2 m) đo lúc web còn hồi độ bền giữa các đợt: 16/18. Đo lại `KEEPHP=1` bản đó thắng 11/12, chỉ dày trụ dãy (1.6 m) vẫn 12/12, nên đã dày cả trụ tháp (2.1 m, 2 quả một trụ). Giữ nguyên 28 quả.

## 6. Tự phá
- Một trụ tháp bị dồn hết bom thì tháp không ngã (phải mất hai trụ): không thắng bằng một điểm.
- Bắn bừa mặt phố: tháp ngã ra đường, được ≈ 62 %, còn hai dãy, vẫn đủ bom để sửa nếu không phí.
- Không toà xanh nên mảnh văng không gây thua. Mọi trụ đều chạm được khi xoay máy.

## 7. Rủi ro khi sang Unity
- Bot mù trên Unity không lệch tay nên dễ thắng hơn số ở đây. Nếu Unity thắng trên 9/10: tăng trụ tháp lên 2.3 m, `pierTnt 3.2` (3 quả một trụ), không bớt bom.
- Tháp cao mảnh (7.2 × 62 m): kiểm đứng yên 10 giây và kiểm tháp ngã nguyên khối, không gãy ở mối nối trệt khi nổ chồng.
- Cột kính tròn ở góc là trang trí, không chịu lực; người chơi có thể bắn vào đó và không có gì xảy ra: dòng `dud` nói đúng chuyện hướng đổ.

## 8. Gợi ý art
1. Góc phố buổi sáng mùi bánh mì: gạch ấm, kính sáng, biển ổ bánh vàng tròn treo đúng góc.
2. Hiên sọc đỏ của tiệm bánh tách khỏi hiên xanh ngọc của hai dãy để mắt nhận ra tháp là nhân vật chính.
3. Mặt phố hai bên trống và sáng (chỗ tháp dễ ngã nhầm), sân trong phía sau tối hơn một chút.

## 9. Số Unity (build 01/01 10:1x–10:2x, JSON xuất từ bản gộp `wt-levels`, thử ở vị trí 50; KHÔNG nộp)
- Web dựng lại bằng `build.js` sau gộp: xuất `L52.json` exit 0, 181 khối / 412 mối nối, 28 TNT, lời giải cả 12 quả một đợt 99.1 %.
- Đứng yên 10 s: 412 / 412. Khung 1080×1920: x 0.238–0.762, y 0.202–0.845 (đạt).
- Lời giải 2 đợt (`sol` [0..3] rồi [4..11]): **3/3 thắng**, 99.7–100 %; đợt 1 72.4–73.9 % (tháp T đổ dọc dãy W, W 59–64/72 khối). Cả 12 quả một đợt: 100 %.
- `m6phys 50:S`: T **OK(tipped) 2/2** (lean10 +0.14 / +0.13, footSlide ≤ 0.09), W OK(stood), N OK(tipped) (lean10 +0.17). Không SLIDE / WRONGSIDE.
- Bot mù `BotBench 50` 10 × 3 vai: **moi 10/10** (14.8 / 28 TNT), **thuong 10/10** (24.0), **gioi 10/10** (24.0), không lượt nào thắng đợt 1. Dải Thường của PLAN-51-100 là 7–9/10 → **quá dễ, rút khỏi lượt** (PLAN: "màn nào chưa đạt thì rút khỏi lượt").
- Gợi ý lượt sau (không bớt bom, khó bằng kết cấu nhìn thấy được): để đánh sai hướng phải trả giá. Tháp ngã ra đường trống thì hai dãy còn đứng và mỗi dãy cần ≥ 2 cặp trụ đúng mặt (dãy `stiff-tip` đã cần cặp; tăng `pierTnt` 1.3 → 2 cho trụ dãy, cột dày hơn cho thấy). Đo lại bot mù Unity, mục tiêu 7–9/10 với moi thua vài lượt ở 70–84 %.
