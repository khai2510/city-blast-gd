# Màn 91 · Confetti Row · phiếu (U-301)

Bậc: **Rất dễ (R)**, ngay trước màn Siêu khó 100. Bài: không. Web: **ĐẠT** (số đo chính thức 01/01 18:22–18:25, vết nứt giữ giữa các đợt như Unity). Chưa chạy Unity.

**Vị trí trong game: 99** (tệp vẫn là L91). Nhịp khó 01/01 trưa: vị trí 99 phải rất dễ, 91 là Thường, nên đổi chỗ trong nhóm; toà nhà giữ nguyên.

## 1. Người chơi thấy gì
- **Cảm giác:** một con phố sơn màu, mười hai nhà dính liền nhau thành hai dãy dài, tầng trệt toàn cửa hàng có mái hiên sọc.
- **Ấn tượng:** bắn hai trụ cạnh nhau ở dãy sau, cả dãy sáu nhà ngả qua phố và đè lên dãy trước.
- **Thử đầu tiên:** bắn dãy trước vì gần và lộ hết chân. Dãy đó ngã ra ngoài, được khoảng 25 %, dãy sau lộ chân cho đợt hai.
- **Câu thua (`ftip`):** "Drop one row onto the other." · `dud`: "Push one row into the other!"

## 2. Bố cục (toạ độ web)
| Toà | x | z | Mặt bằng (x × z) | Cao | Tầng từng nhà (trái sang phải) |
|---|---|---|---|---|---|
| A dãy sau | 0 | −5.2 | 28.2 × 5.0 m | 19–25 m | 4 5 4 4 5 4, mỗi tầng 4.8 m |
| B dãy trước | 0 | +5.2 | 28.2 × 5.0 m | 14–19.5 m | 4 3 4 3 4 3, mỗi tầng 4.6 m |

Phố giữa rộng 5.4 m. Bãi (0, 0) r 19, góc xa nhất 16.1 m.
Khác màn kề và L39–L50: L39 là lưới 9 toà, L46 là cung 7 gian rời; ở đây chỉ có hai khối dài, ngã theo bề ngang cả dãy. Màn 98 (Old Town) là ba khu vuông quanh quảng trường, màn 100 (City Crown) là một tháp giữa vòng sáu toà.

## 3. Kết cấu và vật liệu
- Kit `K91-confetti.js`, kiểu `g7uConfetti91`: trụ gạch 0.9 m trên mỗi vách chung (7 trụ một mặt), tường gạch mặt phố, sàn gạch thép, mái nhẹ riêng từng nhà.
- Luật đế: `stiff-tip`, `reach 1.6`, `shove 2.5`, `pierTnt 1`. Mất một trụ chỉ lún tường, mất hai trụ cạnh nhau thì cả dãy ngã.
- Màu: san hô E8604C, vàng F4B63F, bạc hà 8CCFA9, hồng F39AAB, kem FAE8C6, đất nung C9573B, đào F7C592, hồng sẫm DB7386, xanh ô liu B9C873, cam F0A04B. Viền trắng ngà FFFBF0, mái xám đá 6B727E. Không dùng xanh dương.

## 4. Lời giải
5 TNT, một đợt: `A:z+` trụ 3, 4, 5 rồi `B:z+` trụ 3, 4. Chỉ 2 TNT ở `A:z+` cũng đổ cả hai dãy khoảng một nửa số lần thử, còn lại dãy B giữ hai tầng dưới (khoảng 66 %).

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 273 / 691 (1797 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.003 m |
| TNT | 26 |
| Lời giải đợt 1 | 93.7 % |
| Chơi mù `moi` (`blind 6`, NOISE=1, KEEPHP=1) | 6/6, TB 95.9 %, dùng 15.0 TNT |
| Chơi mù `thuong` | 6/6, TB 96.2 %, dùng 20.7 TNT |
| Chơi mù `gioi` | 6/6, TB 97.5 %, dùng 21.2 TNT |

Cả ba vai 18/18 (100 %).
Tự phá: 26 TNT dồn một trụ không đổ gì (cần hai trụ). Bắn bừa từng quả vẫn thắng, đúng ý của vị trí rất dễ. Mối nối gãy lúc vào màn: 0/691.

## 6. Rủi ro khi sang Unity
- Dãy dài 28 m là một nhóm khối. Nếu liên kết gạch gãy sớm, chỉ nửa dãy ngã: vẫn đủ bom cho đợt hai. Nếu cần thì tăng `shove` lên 3.
- Dãy A đè lên B có khi chỉ cắt hai tầng trên của B. Đó là kết quả bình thường, không phải lỗi.
- Bậc thang ở đỉnh các nhà cao thấp là hai trụ lệch nửa bề rộng trên trụ dưới: đo lún khi đứng yên.

## 7. Gợi ý vẽ cho Gemini
1. Mỗi nhà một màu sơn lì, viền cửa trắng ngà, góc nhà có đá xen kẽ; ranh giữa hai nhà phải đọc được ở bề ngang 393 px.
2. Bốn kiểu đầu hồi xen nhau: bậc thang, chuông, tam giác, mái gãy có cửa sổ tum; dây cờ nhỏ nhiều màu dưới tầng hai.
3. Khi vỡ phải thấy gạch đỏ bên trong lớp sơn, để cú sập có hai lớp màu.
