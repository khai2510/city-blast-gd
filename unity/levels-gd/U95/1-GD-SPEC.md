# Màn 95 · Festival Blocks · phiếu (U-301)

Bậc: **Nghỉ (R)**, ngay sau màn Khó L94. Bài: không. Web: **đạt** (01/01/2027). Chưa chạy Unity.

## 1. Người chơi thấy gì
- **Cảm giác:** quảng trường ngày hội. Mười toà gạch sơn màu, mặt kính sáng đèn, trên mái có lều và giàn cây.
- **Ấn tượng:** hai dãy nhà cùng ngả vào quảng trường từ hai phía và chồng lên nhau.
- **Thử đầu tiên:** bắn hai trụ bất kỳ của một dãy. Cả dãy đổ vào quảng trường, được 23–37 %.
- **Điều tự khám phá:** góc trong là nơi hai dãy gặp nhau. Mỗi dãy hai quả ở góc đó thì cả hai cùng đổ.
- **Câu thua (`ftip`):** "Drop both rows into the square." · `dud`: "Two piers side by side!"

## 2. Bố cục (toạ độ web)
| Dãy | Tâm (x, z) | Mặt bằng (x × z) | Số toà | Cao |
|---|---|---|---|---|
| A dọc trục x | (+1.1, −8.6) | 24.6 × 5.2 m | 6 | 20–26 m |
| B dọc trục z | (−8.6, +2.7) | 5.2 × 16.4 m | 4 | 20–26 m |

Hai dãy vuông góc, ôm một quảng trường trống. Nhìn từ góc mở màn (45°) cả cụm là một hình thoi, hai mặt kính đều lộ hết chân. Bãi (0, 0) r 18, góc xa nhất 17.5 m.
Khác màn kề và L39–L50: L91 là hai dãy song song ngã cùng hướng, L39 lưới 9 toà, L46 cung 7 gian. Ở đây hai dãy ngã chéo nhau vào một chỗ.

## 3. Kết cấu và vật liệu
- Kit `K95-festival.js`, kiểu `g7uFest95`: trụ gạch 0.9 m dùng chung giữa hai toà, mặt quảng trường bằng kính, mặt sau tường gạch, sàn gạch thép, mái nhẹ có lều hoặc giàn cây.
- Luật đế: `stiff-tip` với `hold 0`, `reach 1.6`, `shove 2`, `pierTnt 1.3`. Mất hai trụ cạnh nhau thì cả dãy đổ.
- Màu: gạch C8553D, vàng F2C14E, xanh lá 8FBF8A, cam E58F65, hồng D9667B, kem F4E1B5. Viền trắng ngà FFF9EC. Không dùng xanh dương.

## 4. Lời giải
4 TNT, một đợt: `A:z+` trụ 1, 2 và `B:x+` trụ 4, 5, mỗi trụ một quả (góc trong) → 96.3 %.

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 256 / 610 (988 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.004 m |
| TNT | 26 |
| Lời giải đợt 1 | 96.3 % |
| Chơi mù `moi` (`blind 6`, NOISE=1) | 6/6, TB 97.8 %, dùng 11.8 TNT |
| Chơi mù `thuong` | 6/6, TB 97.8 %, dùng 21.3 TNT |
| Chơi mù `gioi` | 6/6, TB 98.6 %, dùng 19.8 TNT |

Tự phá: dồn hết bom một trụ không đổ dãy nào. Một quả rời chỉ lún tường (0.9 %).

## 6. Rủi ro khi sang Unity
- Cú đổ đôi cần cả hai trụ góc của dãy B gãy trước khi dãy A đè xuống. Unity lệch nhịp thì B có thể chỉ gãy nửa đầu (web bản trước 55 %); khi đó vẫn còn 22 TNT cho đợt hai.
- `hold 0` là bắt buộc: có bản lề thì nửa xa của dãy đứng lại khi dãy ngã dọc.
- Sàn tầng trệt kéo cả dãy: đo liên kết gạch ở trụ chung.

## 7. Gợi ý vẽ cho Gemini
1. Mỗi toà một màu gạch sơn, khung kính trắng, mái hiên sọc hai màu chạy liền dưới tầng hai.
2. Lều hội trên mái có chóp vàng; dây đèn nối lều này sang lều kia, đừng che mặt kính.
3. Quảng trường lát hình thoi hai tông cát; để trống giữa sân, không đồ rải rác.
