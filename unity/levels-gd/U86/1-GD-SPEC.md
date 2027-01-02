# Màn 86 · Clock Arcade · phiếu (U-301, lô L81–L90)

Bậc **Thường (N)**, vị trí 86. Bài **L3 dọn trước mở sau + L2 đổ chùm**. Slot 86. Kiểu nhà mới `g7uClock86`, `g7uArcade86`, `g7uArcadeCourt86` (file `lv/K86-clock.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **đạt trên web** theo các cổng của dự án (01/01, bố cục dựng lại: phố chợ rộng). **Còn hở:** cố ý tìm thì đúng nửa số bom (13 trong 26 quả) thắng được trong một đợt (mục 6). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Tháp đồng hồ gạch mật ong 57 m đứng ở đầu một con phố chợ rộng. Hai bên phố là hai nhà vòm cao 25 m, cuối phố là một dãy chợ thấp. Mặt trong của hai nhà vòm, phía lòng phố, không góc nào thấy rõ |
| Thử đầu tiên | Đánh hai nhà vòm và dãy chợ ở gần: đổ hết ba nhà mà tháp còn đứng thì chỉ khoảng 30 % |
| Khoảnh khắc "à" | Tháp xuống trước thì lòng phố mở ra: ba quả ở chân trong của một nhà vòm đẩy nó ngã qua phố, đè luôn nhà kia |
| Khoảnh khắc đã mắt | Tháp nằm dọc con phố, mặt đồng hồ rơi giữa chợ; rồi hai nhà vòm đập vào nhau qua lòng phố |
| `ftip` (thua) | **One house can topple the other.** (6 từ) |
| `dud` | "The tower hides the street feet!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng (x × z) | Cao | Khối lượng |
|---|---|---|---|---|
| T tháp đồng hồ | (−10.2, 0) | 8.8 × 8.8 m | 57 m | 50 % |
| S nhà vòm trước | (−0.4, 7.4) | 5.4 × 5.6 m | 25 m | 16 % |
| N nhà vòm sau | (−0.4, −7.4) | 5.4 × 5.6 m | 25 m | 16 % |
| E dãy chợ cuối phố | (7.7, 0) | 5.6 × 12 m | 14.5 m | 18 % |

Lòng phố rộng 9.2 m. Khe T–S, T–N 2.7 m theo x. Góc xa nhất 15.2 m. Sạp chợ, cây, lát đá là trang trí.
Hai chân tháp phía phố thấy qua khe giữa tháp và nhà vòm, mỗi góc nhìn một chân. Chân trong của S và N khuất ở cả bốn góc khi tháp còn đứng (đã dò tia: không góc nào thấy được điểm nào của mặt trong).
Khác màn bên: L85 là sáu cụm nhà dệt; L87 là tháp kho bạc sau nhà gác. Khác L83 (hai cặp đẩy nhau riêng): ở đây hai nhà đối diện nhau qua phố và chỉ đẩy được nhau sau khi tháp xuống.

## 3. Vật liệu và bảng màu
Gạch mật ong `#D3A057` (tháp, dãy chợ), gạch đất `#C07A4A` (hai nhà vòm), đá kem `#E1D5BD`, nẹp trắng `#F6EFE1`; mái đồng lục `#5E9C86`; bạt lục và đỏ `#B4483A`; mặt đồng hồ trắng ngà `#FBF7EC`.
Chịu lực: T trụ bê tông ốp đá 2.1 m (`stiff-tip`, mất hai trụ cùng một mặt thì ngã về mặt đó, `pierTnt` 3.4: 3 + 3 quả ở hai trụ kề nhau); E trụ gạch 1.7 m (`weak-tip`, `pierTnt` 3.4: ba quả một trụ); S, N trụ gạch 1.5 m (`weak-tip`, `pierTnt` 2.6: ba quả một trụ).

## 4. Lời giải mẫu (13 trong 26 quả, hai đợt)
Đợt 1 (10 quả): T mặt +x, 3 + 3 quả ở hai chân phía phố, tháp nằm dọc phố; E mặt +x, 4 quả ở trụ giữa: 63.5 %.
Đợt 2 (3 quả): S mặt −z (chân trong, vừa lộ ra), 3 quả: S ngã qua phố đè N: 97.3 %.
Đường khác: mỗi nhà vòm 3 quả ở chân ngoài, tổng 16 quả.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Gãy lúc vào màn | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|---|
| 111 | 224 | 26 | 0 | 0 gãy, trôi 0.002 m | 63.5 → 97.3 % (13 quả) | 4/6 | 5/6 | 6/6 |

Cộng 15/18 = 83 % (`blind 6`, dải Thường 70–90 %), không ai thắng ở đợt 1. TNT dùng trung bình: moi 25.2, thuong 22.5, gioi 20.2. Ba lượt thua: hai lượt ở 72–74 %, một lượt ở 21 % (tháp còn đứng khi hết bom).
Bốn lần chỉnh: (1) chợ đứng trước tháp, trụ rất dày: 2/18, quá khó; (2) phố rộng, hai nhà vòm dài 6.4 m: 15/18 nhưng chân trong lộ ngay từ đầu, 13 quả một đợt là thắng; (3) dời hai nhà sát tháp để giấu chân trong: 11/18 vì che luôn chân tháp; (4) hai nhà vòm ngắn lại 1 m: bản cuối.

## 6. Tự phá (đo trên vật lý web)
- Quét lối thắng rẻ: dồn 8 quả vào từng khối của bốn toà và 4 + 4 quả vào hai trụ gần nhau, tổng 169 lần thử, **không lần nào thắng**; cao nhất 56.3 % (8 quả ở vách giữa hai chân tháp phía phố).
- Nửa số bom (13 quả) trong một đợt: cổng `gate.js` với 40 cách rải ngẫu nhiên cao nhất 53.3 %; tháp 6 quả cộng 7 quả dồn ở một mặt bất kỳ nhìn thấy được của S, N, E (78 cách), rồi tháp 6 + chợ 4 cộng 3 quả (78 cách): không cách nào thắng, cao nhất 73 %.
- **Lối rẻ nhất khi cố ý tìm:** đúng 13 quả, đặt đúng bốn chỗ (4 quả ở vách giữa hai chân tháp mặt +z, 3 quả ở một chân của mỗi nhà thấp) thì một đợt đổ hết, 100 %. Bot không lượt nào làm được. Nếu muốn chặn (chưa đo): cho chân chợ E chịu bốn quả thay vì ba, lối rẻ nhất lên 14 quả, quá nửa số bom.
- Hạ riêng tháp: 50–52 %. Hạ riêng ba nhà thấp: khoảng 30 %, tháp còn đứng.
- Chân trong của S mà lộ từ đầu thì 13 quả một đợt được 94 %: vì vậy hai nhà vòm ngắn lại để tháp và nhà đối diện che kín mặt trong.
- Hay bực nhất: đánh ba nhà thấp trước, tới lúc còn 5–6 quả thì tháp không đổ nữa. `dud` và `ftip` nói về tháp và hai nhà vòm.

## 7. Rủi ro khi sang Unity
- Nhà vòm ngã qua phố rộng 9.2 m phải đè được nhà đối diện: kiểm trước tiên một lượt đợt 2. Nếu nhà kia đứng lại thì kéo hai nhà gần nhau thêm 1 m.
- Chân trong của S, N phải khuất khi tháp còn đứng, trên khung máy thật (góc nghiêng camera 0.36): nếu lộ thì 13 quả một đợt thắng ngay (94 %).
- Mặt đồng hồ là trang trí gắn trên đốt trên cùng: kiểm không tách khỏi tháp khi ngã.

## 8. Gợi ý art
1. Phố chợ gạch buổi chiều: vòm cuốn đều nhịp, bạt che sọc hai màu, đèn trong vòm ấm.
2. Tháp đồng hồ gạch mật ong nẹp trắng, mặt đồng hồ bốn phía, chóp đồng lục; vòm chân tháp mở thẳng ra lòng phố.
3. Lòng phố lát đá sáng dẫn mắt từ vòm chân tháp ra dãy chợ cuối phố; sạp chợ thấp, cây nhỏ giữa phố.

## 9. Số Unity (build 02/01 04:5x–05:5x, JSON xưởng trùng byte, `play.cs` / `m6phys.cs` / `u301blind.cs`; KHÔNG nộp, gỡ trong lượt, số đủ ở `unity/.loop/reports/build-20270102-u301-L71-L99.md`)
- Vị trí 62, commit màn `1bb5483f`. Đứng yên 10 s: 224 / 224. Khung 1080×1920 x 0.301–0.707, y 0.222–0.856; 1320×2868 x 0.255–0.755, y 0.222–0.862 (đạt).
- Lời giải `Y`: **thắng ngay đợt 1 cả hai lượt với 10/26** (86.2 %, 94.8 %; > 1/3 nên theo chữ chưa trượt). `Yw8` LOSE 69.9 %. `m6phys 62:S` T OK(tipped); `62:T` điểm 0.0. Bot mù noise 0: 30/30, không lượt nào thắng đợt 1; noise 1 (chỉ ghi): **moi 2/6 (TB 49 %)**, thuong 6/6, gioi 6/6.
- **Trượt luật đợt 1 bằng lối rẻ 8/26 (≤ 1/3), đặt ở mặt nhìn thấy từ camera:** chân tháp T (khối 6, 7) 3 + 3 và E (khối 92) 2: **WIN 92.0 %**, lần 2 LOSE 70.7 %. Tháp cần đúng 3 + 3 (2 + 2 hay 3 + 2: tháp chỉ 3–4/37, 8.5–11.9 %); khi tháp ngã thì N, S, E đổ theo.
- Gợi ý: nhà bị tháp đè (N, S, E) phải còn đứng phần lớn sau cú ngã (hiện E 17–21/25, N 17–18/22, S 2–20/22 tuỳ lượt); hoặc tháp cần nhiều quả hơn. Vai moi lệch tay thua ở ~49 %: xem luôn.
