# Màn 81 · Lamp Square · phiếu (U-301, lô L81–L90)

Bậc **Thường (N)**, vị trí 81, ngay sau màn Siêu khó L80 (theo nhịp khó mới ngày 01/01, không còn bậc Nghỉ). Bài: không. Slot 81. Kiểu nhà mới `g7uLampHouse81`, `g7uLampPair81`, `g7uLampPlaza81` (file `lv/K81-lamps.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **CHƯA ĐẠT luật lối thắng rẻ: 10 trong 32 quả (31 %, dưới 1/3) thắng được trong một đợt.** Các số khác đạt: dải 15/18 = 83 %, nửa số bom rải ngẫu nhiên cao nhất 25.4 %. Đã áp đúng mức Lead duyệt (`pierTnt` 2.3, trụ 1.4 m), không đổi thêm (01/01, đo với vết nứt giữ giữa các đợt như Unity). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Quảng trường lát đá có cột đèn lớn ở giữa, mười ngôi nhà gạch đứng quanh ba phía, phía camera để trống. Mỗi nhà đội một lồng đèn kính sáng trên mái |
| Thử đầu tiên | Mỗi nhà một quả ở cửa hàng tầng trệt: trụ gạch dày chỉ nứt, chưa nhà nào đổ |
| Khoảnh khắc "à" | Hai quả chồng vào cùng một trụ thì cả nhà ngã về phía đó |
| Khoảnh khắc đã mắt | Cả một cạnh quảng trường ngã ra sân cùng lúc, lồng đèn rơi xuống đá; nhà góc ngã dọc dãy thì kéo theo hai nhà kế |
| Vì sao có thể chưa xong lượt đầu | Rải mỗi nhà một quả thì không nhà nào đổ, và còn một nhà đứng là chỉ được 50–60 % |
| `ftip` (thua) | **Stack two bombs on one leg.** (6 từ) |
| `dud` | "One bomb only cracks a leg!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Hai dãy soi gương qua đường chéo, cùng xuất phát từ góc trong: A chạy +z rồi rẽ +x, B chạy +x rồi rẽ +z.
| Toà | x, z | Mặt bằng | Cao |
|---|---|---|---|
| A1 · B1 | (−12.5, −7.6) · (−7.6, −12.5) | 4.4 × 4.4 | 22.4 m |
| A2 · B2 | (−12.5, 0) · (0, −12.5) | 4.4 × 4.4 | 21.2 m |
| A3 · B3 | (−12.5, 7.6) · (7.6, −12.5) | 4.4 × 4.4 | 19.8 m |
| A4 · B4 (mỗi toà 2 nhà chung tường) | (−4.4, 12.5) · (12.5, −4.4) | 8.8 × 4.4 | 19.4 / 18 m |

Khe giữa hai nhà 3.2 m. Góc xa nhất 17.7 m. Sân tròn bán kính 8.4 m, sáu đèn nhỏ quanh đèn lớn (trang trí, không tính điểm).
Khác màn bên: L80 là khối thép dài, L82 là một toà bậc thang. Khác các màn phố nhà dân khác: L46 là cung chữ V, L51 và L91 là hai dãy thẳng.

## 3. Vật liệu và bảng màu
Tường gạch 4 màu `#B4553D`, `#C98452`, `#9E4A3C`, `#D29B5E`; nẹp góc, gờ kem `#F3EBDC`; mái đá phiến `#5F6872`; mái hiên sọc xanh lá `#3F7A5B`, đỏ `#9C3B3B`, vàng `#C9872F`; kính sáng `#FFDB7A`; lát đá `#E3D6BC`.
Chịu lực: 4 trụ gạch 1.4 m mỗi nhà (trước 1.1 m), mỗi trụ chịu 1.7 quả (`pierTnt` 2.3): một quả chỉ nứt, hai quả là gãy. `weak-tip`, `shove 2`: mất một trụ là nhà ngã về phía đó. Hai mặt phía camera là kính thật. Tầng trên mỗi tầng một khối (`g7uDoHead`) để ngã nguyên nhà rồi vỡ vụn.

## 4. Lời giải mẫu (16 trong 32 quả, hai đợt)
Đợt 1 (8 quả): dãy trái A1, A2, A3, A4, mỗi nhà 2 quả ở trụ mặt +z: 22.6 %.
Đợt 2 (8 quả): dãy sau B1, B2, B3, B4, mỗi nhà 2 quả ở trụ mặt +x: 90.3 %.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Gãy lúc vào màn | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|---|
| 131 | 250 | 32 | 0 | 0 gãy, trôi 0.032 m | 22.6 → 90.3 % (16 quả) | 5/6 | 4/6 | 6/6 |

Cộng 15/18 = 83 % (`blind 6`, dải Thường 70–90 %; đo hai lần ra cùng số). TNT dùng trung bình: moi 29.2, thuong 29.8, gioi 28.2, tức gần hết túi bom.
Các mức đã đo trước đó: chịu dưới một quả (bản gốc) 18/18, `pierTnt` 2.0 cho 17/18, **2.3 cho 15/18 (bản này)**, 2.6 cho 12/18.

## 6. Tự phá
- **Lối rẻ nhất khi cố ý tìm: 10 quả một đợt, 92.2 %** (31 % số bom). Năm nhà, mỗi nhà 2 quả: B1 mặt +x (ngã dọc dãy, kéo B2 và B3), A2 mặt −z, A3 mặt −z, A4 mặt −x, B4 mặt +x. Dây chuyền vẫn còn khi nhà góc ngã đúng dọc dãy: A1 mặt +z 2 quả kéo A2 73 % và A3 72 %, B1 mặt +x kéo B2 73 % và B3 72 %.
- Nửa số bom (16 quả) trong một đợt: `gate.js` 40 cách rải ngẫu nhiên cao nhất 25.4 %, 0 cách thắng. 16 quả của lời giải dồn một đợt: 91.8 %.
- Ai đã biết luật "hai quả một trụ" và đặt đủ tám chỗ thì 16 quả một đợt thắng 25 trong 40 cách đặt. Đây chính là lời giải, chỉ dồn lại một đợt; trong 40 cách đó không cách nào thắng với ít hơn 16 quả.
- Mọi nhà chạm được ngay ở góc mở; không có phần sót ngoài tầm.
- **Ý tưởng chữa (chưa đo):** nới khe giữa các nhà từ 3.2 lên khoảng 3.8 m để nhà góc ngã mà không tới nhà thứ ba. Khi đó cần thêm ít nhất một nhà, tức 12 quả (37.5 %). Góc xa đang ở 17.7 m nên phải kéo hai dãy vào trong, không đẩy ra ngoài.

## 7. Rủi ro khi sang Unity
- Dây chuyền ở hai nhà góc phụ thuộc cách nhà vỡ khi chạm nhà kế (`shatter 5`). Nếu trên Unity nó chạy mạnh hơn thì màn dễ hơn 83 %: đo `blind` lại trước khi chốt bậc.
- Kiểm một quả không hạ được nhà nào, kể cả quả đặt sát giữa hai trụ.
- Mối nối tầng trệt ít (6–8 mối một nhà): nổ chồng 4 quả có thể làm nhà đổ thẳng thay vì ngã. Vẫn thắng, chỉ kiểm nhìn.
- Màu tường là hộp trang trí ốc ngoài thân, không phải `tint` (bản xuất không mang `tint`).

## 8. Gợi ý art
1. Phố đèn lồng lúc chập tối: gạch ấm nhiều màu, kính cửa hàng và lồng đèn trên mái phát sáng vàng.
2. Chân nhà là bốn trụ gạch dày thấy rõ giữa các ô kính; mái đá phiến bốn dốc có cửa sổ mái, mái hiên sọc hai màu, ban công sắt đen mảnh.
3. Sân đá tròn hai tông, cột đèn lớn ở giữa là điểm nhấn; ngoài bãi chỉ trồng bụi thấp.
