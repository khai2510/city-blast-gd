# Màn 98 · Old Town · phiếu (U-301)

Bậc: **Nghỉ (R)**, ngay sau màn Khó 97. Không có bài. Web: **đạt** (01/01/2027). Chưa chạy Unity.

## 1. Người chơi thấy gì
- **Cảm giác:** một góc phố cổ: mười hai căn nhà không căn nào giống căn nào, quây quanh quảng trường lát đá có đài nước.
- **Ấn tượng:** cả khu bốn nhà cùng khuỵu một lúc, mái ngói, đầu hồi bậc thang và ống khói đổ chồng lên nhau.
- **Thử đầu tiên:** rải bom dọc các cửa hàng quanh quảng trường. Khu nào gãy hai trụ cạnh nhau là sập cả khu.
- **Có thể thua khi:** dồn hết bom vào một trụ (được 1–1.5 %). Rải bình thường thì gần như luôn thắng.
- **Câu thua (`ftip`):** "Each quarter falls as one." · `dud`: "Two piers side by side!"

## 2. Bố cục (toạ độ web)
| Khu | x | z | Số tầng bốn nhà | Cao |
|---|---|---|---|---|
| A khu trái | −6.7 | +6.7 | 5, 4, 4, 5 | 17–21 m |
| B khu phải | +6.7 | −6.7 | 5, 5, 4, 4 | 17–21 m |
| C khu sau | −6.7 | −6.7 | 6, 5, 5, 6 | 21–26 m |
| Quảng trường | +6.7 | +6.7 | lát đá, đài nước thấp | – |

Mỗi khu 10 × 10 m, chia 2 × 2 nhà, mỗi nhà 5 × 5 m. Phố giữa hai khu rộng 3.4 m. Lưới đều 2 × 2 ô, ô gần máy quay để trống nên thấy đủ ba khu.
Khác màn kề và L40–L50: L97 ba toà xếp hàng dọc, L99 bốn tháp một hàng. L91 là hai dãy phố song song, L95 hai dãy vuông góc; ở đây là các khu khối vuông, nhà quay lưng vào nhau.

## 3. Kết cấu và vật liệu
- Kit `K98-oldtown.js`, kiểu `g7uQuarter98`: bốn nhà chung lưới 3 × 3 trụ gạch, chung `bg`.
- Năm kiểu nhà: khung gỗ trát vữa (`tim`), đầu hồi bậc thang (`step`), mái ngói hai dốc (`tile`), mái bốn dốc (`hip`), mái bằng có vườn (`flat`). Tầng trệt nhà nào cũng là trụ gạch ốp đá và cửa hàng có mái che sọc.
- Nhà khung gỗ dùng cột và sàn gỗ từ tầng 1; các nhà khác gạch. Trụ chung giữa nhà gỗ và nhà gạch là trụ gạch.
- Luật đế: `stiff-tip`, `reach 1.6`, `shove 2`, `pierTnt 1.3`, `hold 0` (nửa xa cũng sập theo). Bond gốc.
- Khối lượng: A 31.4 %, B 32.5 %, C 36.1 %.
- Màu: vàng nghệ, đất nung, kem, hồng đất, xanh rêu nhạt; mái đỏ ngói và xám đá; khung gỗ nâu 6B4630. Không dùng xanh dương để khỏi lẫn nhà xanh.

## 4. Lời giải
- Một đợt, 6 TNT: `A:z+` trụ 1 và 2, `B:x+` trụ 0 và 1, `C:z+` trụ 1 và 2, mỗi trụ một quả → 95.8 %.

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 336 / 837 (2177 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.006 m |
| TNT | 32 |
| Lời giải | 95.8 % |
| Sai cách (rải bom lên tường) | 19.1 % (16 TNT) |
| Chơi mù `moi` (`blind 6`, NOISE=1) | 6/6, TB 95.7 %, dùng 15.5 TNT |
| Chơi mù `thuong` | 6/6, TB 95.2 %, dùng 22.8 TNT |
| Chơi mù `gioi` | 6/6, TB 93.7 %, dùng 24.8 TNT |

Cả ba vai 18/18. Tự phá: dồn cả 32 quả vào một trụ được 1–1.5 %.

## 6. Rủi ro khi sang Unity
- Mảnh trang trí nhiều nhất trong mười màn (2177): đo SetPass ở 1320 px. Cần bớt thì bỏ bồn hoa và chớp cửa sổ trước.
- Cột gỗ tầng trên đứng trên trụ gạch: kiểm đứng yên trên Unity, liên kết gỗ và gạch.
- Đài nước là hình gắn trên đế khu C, không phải khối; mảnh vỡ sẽ xuyên qua nó.
- Nếu Unity khó hơn web: hạ `pierTnt` xuống 1.2 trước khi đụng vào bom.

## 7. Gợi ý vẽ cho Gemini
1. Mười hai căn, mỗi căn một màu và một kiểu mái; tường trát vữa hơi loang, cửa chớp gỗ, bồn hoa dưới cửa sổ.
2. Nhà khung gỗ: dầm nâu sẫm bắt chéo trên nền kem, đọc rõ từ xa; đầu hồi bậc thang viền ngà.
3. Quảng trường lát đá vòng tròn đồng tâm, nước đài phun xanh ngọc nhạt; mái che cửa hàng sọc trắng và đỏ, vàng, xanh rêu.
