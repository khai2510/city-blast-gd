# Màn 51 · Lantern Street · phiếu (U-301, lô L51–L60)

Bậc **Thường (N)** từ 01/01 trưa (trước đó Nghỉ). Bài: nhẹ, **dồn đủ bom vào một chân**. Slot 51. **Vị trí trong game: 51**. Kiểu nhà mới `g7uLantern51` (file `lv/K51-lantern.js`), không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01 chiều), bản Thường này chưa thử trên Unity: chỉ dày trụ tầng trệt từ 0.9 lên 1.45 m và thêm bom từ 32 lên 36; nhà và bố cục giữ nguyên.
Bản Nghỉ trước đó: **vào game 01/01 build 10:2x, chờ chấm** (số Unity ở §9). Sửa 1 lần trên Unity: 4 cặp nhà `hold 0` (§9). Chưa có L48 / L50 nên **L51 đang chơi ở vị trí 49** ("Level 49"; bench `49:…`), ngay sau L49 (Nghỉ) ở vị trí 48; thêm L48, L50 thì tự về vị trí 51.
Trước: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một phố cổ: 10 ngôi nhà mái nhọn đứng hai bên đường lát đá, đèn lồng sáng. Tầng trệt là cửa hàng trụ gạch, các tầng trên khung gỗ |
| Thử đầu tiên | Đặt mỗi nhà một quả ở chân. Trụ nứt, nhà vẫn đứng |
| Khoảnh khắc đã mắt | Hai nhà cao ở giữa ngã chéo qua đường, mái ngói và đèn lồng văng kín phố; từng cặp nhà sụp theo |
| Cách hay | Chồng ba quả vào một trụ là cả toà ngã; đi lần lượt sáu toà, hai nhà cao ở giữa ngã qua đường |
| Vì sao có thể thua | Rải mỗi chỗ một quả thì nhà nào cũng nứt mà chưa nhà nào đổ; dồn bốn quả một chỗ thì hết bom khi còn nhà chưa ai đụng |
| `ftip` (thua) | **Stack bombs on one pier.** (5 từ) |
| `dud` | "One bomb only cracks a pier!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Hai dãy đối mặt qua đường chạy dọc trục x, rộng 9.8 m. Mỗi dãy: cặp nhà chung tường – nhà cao đứng riêng trên trục giữa – cặp nhà chung tường. Đối xứng qua hai trục, mái đổi màu xen kẽ.
| Toà | x, z | Mặt bằng (x × z) | Cao |
|---|---|---|---|
| A1, A3 (mỗi toà 2 nhà) | ∓9.5, −7.2 | 8.4 × 4.6 m | 16.6 m |
| A2 | 0, −7.2 | 4.6 × 4.6 m | 22 m |
| B1, B3 (mỗi toà 2 nhà) | ∓9.5, +7.2 | 8.4 × 4.6 m | 16.6 m |
| B2 | 0, +7.2 | 4.6 × 4.6 m | 22 m |
Khe giữa hai toà cùng dãy 3.0 m. Góc xa nhất 16.9 m (bãi bán kính 19 m).
Khác màn bên: vị trí 50 là hai bức tường cao che sân; vị trí 52 là khối góc phố chữ L có tháp.

## 3. Vật liệu và bảng màu
Tầng trệt gạch `#C9583A` trụ 1.45 m, nẹp đá `#E6D9BD`. Tầng trên: khung gỗ nâu `#6B4630`, vữa 6 màu ấm (`#F2E3C6`, `#F0D48A`, `#E6B596`, `#D98C5F`, `#C9D2B4`, `#E9C9A0`). Mái đỏ gạch `#8E4636` và đá phiến `#55606E`. Cửa `#3F5F57`, đèn lồng cam, đường lát đá `#B3A791`.
Chịu lực: trụ gạch tầng trệt 1.45 m vỡ với 3 TNT (`weak-tip`, `pierTnt 2.8`, `shove 1.5`), một luật cho cả phố; mất một trụ là nhà ngã. Cả sáu toà có `hold 0`: bản Nghỉ chỉ cần cho bốn cặp nhà (§9), trụ dày hơn thì hai nhà cao cũng đứng lại trên hàng trụ sau. Tầng trên cứng để ngã nguyên nhà.

## 4. Lời giải mẫu
18 TNT, hai đợt, mỗi toà một chồng 3 quả vào một trụ. Đợt 1: A2, B2 (hai nhà cao), A1, B3. Đợt 2: A3, B1.

## 5. Số đo (web, `KEEPHP=1`: vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 272 | 582 | 36 | 0 gãy, trôi 0.001 m | 46.9 → 98.1 % | 6/6 (TB 31.7 TNT) | 4/6 (TB 34.7 TNT) | 6/6 (TB 32.7 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **16/18 = 89 %** (dải Thường 70–90 %). Thắng ngay đợt 1: 0/18.
Điểm cuối từng ván: moi 86, 100, 99, 99, 86, 100 · thuong 97, 97, 98, 45, 52, 98 · gioi 96, 98, 97, 98, 96, 97.
Bản Nghỉ (trụ 0.9 m, 1 quả một nhà): 18/18 trên web, 30/30 trên Unity.

## 6. Tự phá
- Dồn cả 36 TNT vào tường một nhà: 4.1 %. Một quả vào nhà giữa: 0.3 %. Không có lối thắng rẻ một điểm: sáu toà đứng rời nhau, toà nào cũng cần một chồng 3 quả.
- Cách ít bom nhất là khoảng 18 quả (50 % số bom), nên không thắng được ở đợt 1 với một phần ba số bom.
- Không có phần sót ngoài tầm: mọi nhà đều chạm được ở góc mở hoặc sau một lần xoay. Không có toà xanh nên mảnh văng không gây thua.

## 7. Rủi ro khi sang Unity
- Hai nhà trong một cặp chung tường và chung mái đôi; nếu nổ chồng ×4 làm đứt mối nối tầng trệt thì nửa cặp có thể đổ riêng. Vẫn thắng được, chỉ cần kiểm nhìn có tự nhiên không.
- Mái là 3 tấm nhẹ xếp bậc, ngói vẽ nghiêng phủ ngoài: kiểm không lộ bậc ở góc nhìn thấp.
- Bot mù trên Unity không lệch tay nên dễ thắng hơn số ở đây. Nếu thắng trên 9/10: hai nhà cao lên 1.7 m, `pierTnt 3.8` (4 quả một trụ). Nếu thắng dưới 7/10: bốn cặp nhà về 1.25 m, `pierTnt 2.2` (2 quả một trụ; bản này đo trên web với 32 quả được 16/18).

## 8. Gợi ý art
1. Phố cổ khung gỗ buổi chập tối: vữa ấm nhiều màu, cửa sổ sáng, đèn lồng cam treo giữa đường.
2. Mái ngói hai màu xen kẽ (đỏ gạch, xám đá), ống khói gạch có chóp đá; mỗi nhà một cửa gỗ xanh rêu.
3. Nền đá cuội, viền vỉa hè sáng; ngoài bãi chỉ có bồn hoa thấp, không cột cao che nhà.

## 9. Số Unity của bản Nghỉ cũ (trụ 0.9 m; build 01/01 09:5x–10:2x, chơi ở vị trí 49)
- **Bản xưởng (weak-tip `hold 2.5`) trượt lời giải trên Unity:** 1 quả mỗi toà → **37.5 % 3/3 lượt**: A2, B2 đổ, cả 4 cặp nhà mất trụ mặt trước rồi **tựa trên hàng trụ sau như công-xôn**, không ngã (`mac-shots/u301-51/L51-hold25-sol-end.png`). Nhà cặp 8.4 m có 3 trụ sau; preset `weak-tip` cho hàng trụ xa giữ 2.5 s, và mối nối của 3 trụ sau đỡ nổi cả thân.
- **Sửa (lần 1, chỉ `lv/L51.js`):** `base` A1, A3, B1, B3 thêm `hold: 0` (giá trị của preset `weak`: luật lật hạ hàng trụ xa ở 0.7 s). A2, B2 giữ nguyên. Web dựng lại: `check.js 51` **exit 0**, 272 / 582, đứng yên 0 (drift 0.001), far 16.9 / padR 19, lời giải **93.7 %** đợt 1 (trước 94.9). JSON xuất lại chỉ khác bản xưởng ở 4 ô `hold` và trường `web`.
- Đứng yên 10 s: **582 / 582** bond. Khung góc mở: **1080×1920 x 0.085–0.935, y 0.277–0.709**; **1320×2868 x 0.082–0.935, y 0.322–0.676**.
- Lời giải (`play.cs 49:P`, 6 quả một đợt): **10/10 thắng ngay đợt 1**, 98.6–100 %, cả 6 toà đổ; các cặp nhà lật nghiêng ra đường và ra sau (`L51-sol-mid.png`).
- Mỗi toà riêng 1 quả của lời giải (lượt riêng, không quả nào khác): B1 47/47, B3 47/47, A1 47/47, A2 39/39, **B2 39/39 và đè A2 36/39 bên kia đường**: toà nào trúng chân là đổ trọn.
- Bot mù `BotBench 49` 10 × 3 vai: **moi 10/10** (11.0 TNT), **thuong 10/10** (24.7 TNT, 1 lượt thắng đợt 1), **gioi 10/10** (26.0 TNT); cổng 1 (đứng yên) PASS. Dải Nghỉ 9–10/10: đạt.
- `m6gate` 0 chặn (dòng L51: 6 toà, chính A1, rời 0, treo 0, lệch 0.51). `gate0 U51` trượt vì chưa có gói art (2-ART.md, ảnh concept / elevation / plan): theo PLAN-51-100, skin làm sau khi PASS, không cần 3 PA.
- **`m6phys 49:S` không dùng được cho màn này (ghi để bên chấm khỏi đọc nhầm):** phép S hạ các khối tầng trệt phía +x của một toà. A1 / A3 ra **WRONGSIDE chỉ vì dấu của lean10 = 0.00** (nhà dẹt 4.6 m theo z, hạ trụ là đổ sập theo trục z, không theo x): dxAll −0.08 / +0.10 / +0.15 m (ngưỡng −0.5), footSlide ≤ 0.04 m, không trượt. A2 OK(tipped) (lean10 0.00, dz −2.6). B1–B3 ra OK(stood) với 0 khối chết, 0 m rơi (chạy lại trong phiên Play mới vẫn vậy): phép S không kích được luật lật ở dãy B, trong khi 1 quả thật vào B1 / B3 / B2 đều làm toà đổ trọn (dòng trên). Cả 6 toà không SLIDE.
- Vị trí: chưa có L48 (cất nháp) và L50 (chưa có phiếu) nên hiện hai màn Nghỉ đứng liền (L49 ở vị trí 48, L51 ở vị trí 49). Có L48, L50 thì tự đúng nhịp.
- Ảnh `mac-shots/u301-51/`: góc mở 1320, lời giải giữa nổ và cuối, bản `hold 2.5` cuối lời giải (4 cặp nhà còn đứng).
