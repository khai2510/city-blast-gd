# Màn 97 · Triple Gate · phiếu (U-301)

Bậc: **Khó (H)**. Bài: **L3 dọn trước, mở sau + L5 thứ tự nổ**. Web: **ĐẠT dải** (01/01 chiều, vết nứt giữ giữa các đợt như Unity), còn một điểm yếu ghi ở mục 5. Chưa chạy Unity.

**Vị trí trong game: 97** (nhịp khó 01/01 trưa: đuôi 7 là Khó). Siết lại 01/01 chiều, không bớt bom, không đổi hình: trụ bê tông của cổng sau lên **bốn quả**, trụ gạch của cổng trước và cổng giữa **ba quả**.

## 1. Người chơi thấy gì
- **Cảm giác:** ba toà cổng xếp sau nhau như ba lớp cửa thành, lớp sau cao gấp rưỡi lớp trước.
- **Ấn tượng:** toà cổng sau cùng cao 62 m ngả về phía trước, đè bẹp nửa trên của cổng giữa rồi trườn qua nóc cổng trước.
- **Thử đầu tiên:** bắn cổng trước vì nó gần nhất. Nó đổ, chỉ được khoảng 9 %, hai cổng sau còn nguyên.
- **Vì sao thua:** mỗi cổng ăn một phần bom; đi từ trước ra sau thì hết bom khi cổng cao nhất còn đứng (thua dưới 45 %); đổ được cổng sau mà thiếu bom cho cổng trước thì dừng ở 73–75 %.
- **Câu thua (`ftip`):** "Start the fall from the back." · `dud`: "Stack two neighbour piers!"

## 2. Bố cục (toạ độ web)
| Toà | x | z | Mặt bằng (x × z) | Cao |
|---|---|---|---|---|
| A cổng trước | 0 | +10.0 | 17.2 × 5.4 m | 19.9 m |
| B cổng giữa | 0 | 0 | 17.2 × 5.4 m | 43.9 m |
| C cổng sau | 0 | −10.0 | 17.2 × 5.4 m | 61.9 m |

Khe giữa hai cổng 4.6 m. Bãi (0, 0) r 18, góc xa nhất 15.3 m. Ở góc mở màn, A che chân B, B che phần lớn chân C; đầu hồi bên phải (`x+`) của cả ba lộ ra, xoay máy là thấy đủ.
Khác màn kề và L40–L50: màn 96 (Hanging Gardens) hai toà trên đường chéo, màn 98 (The Overture) bốn tháp ống một hàng. L41 là nhà lớn che một tháp; ở đây ba toà cùng kiểu xếp bậc thang.

## 3. Kết cấu và vật liệu
- Kit `K97-gates.js`, kiểu `g7uGate97`: gian giữa là cổng vòm cao hai tầng, mỗi mặt dài 4 trụ, hai gian bên xây kín.
- A, B: trụ tầng trệt gạch, ba quả một trụ. C: trụ bê tông, bốn quả một trụ: khác vật liệu, nhìn là biết. Thân bê tông; tầng trên cùng của B và hai tầng trên cùng của C là thép và kính.
- Tầng 1–2 của B và tầng 1–3 của C ốp đá xám, trụ dày 1.4 m (nhìn thấy khác màu): rải bom lên tường tầng thấp không đổ được.
- Luật đế C: `stiff-tip`, `reach 2.1`, `shove 1`, `hold 2.5`, `pierTnt 3.7`. A: như C, `pierTnt 2.8`. B: `weak-tip`, `pierTnt 3` (dồn đủ một trụ là đổ). `u70.bond 1.3`.
- Khối lượng: A 14.9 %, B 34.9 %, C 50.3 %.
- Màu: A vàng cát E3B98C, B cam đất D98F6E, C đỏ gạch B96A5C; vòm cổng ngà, chấn song đỏ 8E3B33, đế đá xám 7A6A68.

## 4. Lời giải
- Đợt 1 (8 TNT): `C:z+` trụ 2 và 3, mỗi trụ 4 quả → 59.4 % (C đổ hết, B mất nửa trên).
- Đợt 2 (10 TNT): `A:z+` trụ 1 và 2 mỗi trụ 3 quả, `B:z+` trụ 2 bốn quả → 91.1 %.
- Còn 8 TNT cho lần đặt lệch.

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 380 / 955 (1333 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.020 m |
| TNT | 26 |
| Lời giải đợt 1 / đợt 2 | 59.4 % / 91.1 % |
| Sai cách (rải bom lên tường cả ba cổng) | 8.7 % (26 TNT) |
| Chơi mù `moi` (`blind 6`, NOISE=1, KEEPHP=1) | 2/6, TB 48.3 %, dùng 25.5 TNT; ván thua 10, 29, 29, 30 % |
| Chơi mù `thuong` | 3/6, TB 53.6 %, dùng 24.3 TNT; ván thua 3, 3, 41 % |
| Chơi mù `gioi` | 3/6, TB 78.7 %, dùng 26.0 TNT; ván thua 41, 73, 75 % |

Cả ba vai 8/18 (44 %). Ván thua sát nút (70–84 %): 2/10.
Tự phá, dồn cả 26 quả vào một trụ: cổng C 0.5 %, cổng A 0.4 %, cổng B 24.5 %. Mối nối gãy lúc vào màn: 0/955.
Quét lối thắng rẻ: 40 chỗ đặt 8 quả (dồn một chỗ hoặc 4 + 4) quanh cổng C, không chỗ nào thắng, cao nhất 62 %. Bắn gộp một đợt `C` 4 + 4 và `B` 4 (12 quả, 46 %) được 84.8 %, dừng ngay dưới ngưỡng thắng; cả lời giải gộp một đợt (18 quả) 95.1 %. Chưa quét riêng A và B.

**Điểm yếu:** phiếu bậc Khó muốn phần lớn ván thua dừng ở 70–84 %. Ở đây chỉ 2/10 ván như vậy; tám ván còn lại dừng dưới 45 % khi cổng sau chưa đổ, vì cổng sau giữ nửa khối lượng của cả màn. Người thua sẽ thấy "còn xa" chứ không thấy "suýt được". Không chỉnh thêm vì đã đạt dải và hết bốn lượt.

## 6. Rủi ro khi sang Unity
- Nếu Unity khó hơn web: hạ `pierTnt` của C về 3 trước (web: cùng A 2.8 thì 11/18 = 61 %), đừng hạ A hay B.
- C ngả về trước phải còn nguyên khối tới lúc chạm B. Mối nối tầng trệt đứt sớm thì C sụp thẳng, B còn đứng cao: kiểm bằng lời giải đợt 1, B phải mất ít nhất 40 %.
- Chân B và C bị che ở góc mở màn là chủ ý; cần thử trên điện thoại xem người chơi có tự xoay máy không.

## 7. Gợi ý vẽ cho Gemini
1. Ba cổng cùng kiểu, khác màu, càng về sau càng đậm; mắt phải đi từ cổng vàng cát lên cổng đỏ gạch.
2. Cổng vòm: viền đá ngà dày, ô kính nửa tròn sáng đèn, chấn song đỏ; đường lát sáng chạy xuyên qua cả ba cổng.
3. Phần đá xám ở chân thô và dày, mạch đá to; thân trên nhẵn, cửa sổ viền ngà.
