# Màn 81 · Lamp Square · phiếu (U-301, lô L81–L90)

Bậc **Thường (N)**, vị trí 81, ngay sau màn Siêu khó L80 (theo nhịp khó mới ngày 01/01, không còn bậc Nghỉ). Bài: không. Slot 81. Kiểu nhà mới `g7uLampHouse81`, `g7uLampPair81`, `g7uLampPlaza81` (file `lv/K81-lamps.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web (02/01).** Chơi mù 13/18 = 72 % (dải 70–90 %), lối rẻ 10 quả không còn. Sửa bằng kết cấu thấy được: hai nhà góc A1, B1 đứng trên **trụ đá thô 1.6 m, ba quả một trụ** (trước là trụ gạch như các nhà khác); không bớt bom, không đổi bố cục. Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Quảng trường lát đá có cột đèn lớn ở giữa, mười ngôi nhà gạch đứng quanh ba phía, phía camera để trống. Mỗi nhà đội một lồng đèn kính sáng trên mái |
| Thử đầu tiên | Mỗi nhà một quả ở cửa hàng tầng trệt: trụ gạch dày chỉ nứt, chưa nhà nào đổ |
| Khoảnh khắc "à" | Hai quả chồng vào cùng một trụ gạch thì cả nhà ngã về phía đó; hai nhà góc chân đá cần ba quả |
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
Chịu lực: 4 trụ gạch 1.4 m mỗi nhà, `pierTnt` 2.3: một quả chỉ nứt, hai quả là gãy. Hai nhà góc A1, B1: 4 trụ đá thô nhạt màu 1.6 m, bốn lớp đá mạch sâu (`stone`, khoá `concrete`), `pierTnt` 3.3: ba quả mới gãy. Nhà góc ngã dọc dãy thì kéo hai nhà kế, nên đây là chỗ đáng cứng nhất. `weak-tip`, `shove 2`: mất một trụ là nhà ngã về phía đó. Hai mặt phía camera là kính thật. Tầng trên mỗi tầng một khối (`g7uDoHead`) để ngã nguyên nhà rồi vỡ vụn.

## 4. Lời giải mẫu (18 trong 32 quả, hai đợt)
Đợt 1 (9 quả): dãy trái, trụ mặt +z: A1 3 quả, A2, A3, A4 mỗi nhà 2 quả: 24.5 %.
Đợt 2 (9 quả): dãy sau, trụ mặt +x: B1 3 quả, B2, B3, B4 mỗi nhà 2 quả: 91.1 %.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Gãy lúc vào màn | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|---|
| 131 | 250 | 32 | 0 | 0 gãy, trôi 0.032 m | 24.5 → 91.1 % (18 quả) | 4/6 | 4/6 | 5/6 |

Cộng 13/18 = 72 % (`blind 6`, vai mới biết xoay như BotBench; bản trước 15/18). TNT dùng trung bình: moi 30.5, thuong 32, gioi 28.7. Năm ván thua: 84.7, 83.4, 57.1, 56.9, 48.3 %.

## 6. Tự phá
- **Không còn lối rẻ:** đo lại 12 cách đặt 10 quả mạnh nhất của bản cũ: cao nhất 47.6 %; dò thêm 115 cách 10 quả: cao nhất 38.9 %, 0 cách thắng. Nhà góc gãy dọc dãy vẫn kéo hai nhà kế 73 %, nhưng tốn ba quả.
- Nửa số bom (16 quả) trong một đợt: 40 cách rải ngẫu nhiên cao nhất 17.7 %, 0 cách thắng.
- Mọi nhà chạm được ngay ở góc mở; không có phần sót ngoài tầm.

## 7. Rủi ro khi sang Unity
- Dây chuyền ở hai nhà góc phụ thuộc cách nhà vỡ khi chạm nhà kế (`shatter 5`). Nếu trên Unity nó chạy mạnh hơn thì màn dễ hơn 83 %: đo `blind` lại trước khi chốt bậc. Nếu vẫn quá dễ: đổi chân cặp nhà cuối dãy A4, B4 sang đá (`stone`).
- Trụ đá nhà góc là khoá `concrete` đứng dưới tường gạch: kiểm đứng yên 10 giây.
- Kiểm một quả không hạ được nhà nào, kể cả quả đặt sát giữa hai trụ.
- Mối nối tầng trệt ít (6–8 mối một nhà): nổ chồng 4 quả có thể làm nhà đổ thẳng thay vì ngã. Vẫn thắng, chỉ kiểm nhìn.
- Màu tường là hộp trang trí ốc ngoài thân, không phải `tint` (bản xuất không mang `tint`).

## 8. Gợi ý art
1. Phố đèn lồng lúc chập tối: gạch ấm nhiều màu, kính cửa hàng và lồng đèn trên mái phát sáng vàng.
2. Chân nhà là bốn trụ gạch dày thấy rõ giữa các ô kính; mái đá phiến bốn dốc có cửa sổ mái, mái hiên sọc hai màu, ban công sắt đen mảnh.
3. Sân đá tròn hai tông, cột đèn lớn ở giữa là điểm nhấn; ngoài bãi chỉ trồng bụi thấp.
