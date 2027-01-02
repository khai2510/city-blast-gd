# Màn 88 · Safe Harbour · phiếu (U-301, lô L81–L90)

Bậc **Thường (N)**, vị trí 88 (trước là 89; đổi chỗ với Riverside Flats ngày 01/01 theo nhịp khó mới). Bài **L7 tránh nhà xanh + L2 đổ chùm**. Slot 88. Kiểu nhà `g7uHarbour89`, `g7uQuay89`, `g7uBasin89` (file `lv/K89-harbour.js`, giữ tên kiểu cũ). Có một bệnh viện xanh (`keep6`), không thùng đỏ.
Trạng thái: **ĐẠT trên web** theo các cổng của dự án (01/01, đo với vết nứt giữ giữa các đợt như Unity, tính cả luật nhà xanh). **Còn hở:** cố ý tìm thì 12 trong 26 quả thắng được trong một đợt (mục 6). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Cảng nhỏ: tháp trụ sở trắng 60 m có đèn hiệu trên đỉnh, toà phụ 34 m bên trái, hai nhà kho bến bên phải, bến nước có thuyền ở giữa. Bệnh viện xanh ở góc trái gần camera, đứng chếch trước toà phụ |
| Thử đầu tiên | Bắn toà phụ ở mặt trước vì gần và thấp: nó ngã về phía bệnh viện |
| Khoảnh khắc "à" | Cho tháp ngã ngang sang trái: nó đè luôn toà phụ, cách bệnh viện cả một khoảng sân |
| Khoảnh khắc đã mắt | Tháp trắng nằm đè toà phụ, đèn hiệu văng ra mép bến |
| `ftip` (thua) | **Never push it toward the blue.** (6 từ) |
| `dud` | "Lay the tower on its annex!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng | Cao | Khối lượng |
|---|---|---|---|---|
| T tháp trụ sở | (2.4, −7.6) | 8 × 8 m | 60 m | 50 % |
| M toà phụ | (−7.2, −7.8) | 6.8 × 6.8 m | 34 m | 24 % |
| H1, H2 nhà kho bến | (11.0, −7.6), (11.0, 2.6) | 5.2 × 7.2 m | 14 m | 13 % mỗi nhà |
| Bệnh viện xanh | (−12.9, 8.4) | 2 × 3 nhịp, 3 tầng | 10 m | không tính điểm |

Hai kho cách nhau 3 m: chồng ba, bốn quả chỉ hạ được một kho. Góc xa nhất 17.6 m. Bến nước, thuyền, cọc neo là trang trí.
Khác màn bên: L87 là tháp kho bạc sau nhà gác; L89 là hai dãy chung cư bên sông. Khác L45, L63 (nhà xanh sát hoặc sau toà chính): ở đây nhà xanh ở góc xa, chỉ nằm trên một đường ngã sai.

## 3. Vật liệu và bảng màu
Thép trắng `#F1EFE8`, xám `#C4C6C2`, khung chéo thép `#59666C`; vạch cam `#E07A35` ở tháp, lục `#4F8F7C` ở toà phụ; gạch kho `#B0543E`; kính xám lục `#58706E`; nước bến lục xám `#7FAE9F`. Xanh dương chỉ có ở bệnh viện.
Chịu lực: T tám trụ 1.9 m bọc đai thép (`stiff-tip`, mất hai trụ kề nhau thì ngã, `pierTnt` 2.8: ba quả một trụ); M như vậy, trụ 1.7 m, `pierTnt` 2.4 (ba quả); kho bến trụ gạch 1.65 m (`weak-tip`, một trụ, `pierTnt` 3.35: ba quả ở trụ giữa là đổ, ở trụ góc thì mới nứt).

## 4. Lời giải mẫu (14 trong 26 quả, hai đợt)
Đợt 1 (6 quả): T mặt −x, 3 + 3 quả ở hai trụ kề nhau: tháp ngã sang trái, đè toà phụ: 66.1 %.
Đợt 2 (8 quả): mỗi kho 4 quả ở trụ giữa mặt +x: 89.6 %.

## 5. Số đo (web, bot có lệch tay, vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Gãy lúc vào màn | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|---|
| 133 | 267 | 26 | 0 | 0 gãy, trôi 0.002 m | 66.1 → 89.6 % (14 quả) | 5/6 | 4/6 | 6/6 |

Cộng 15/18 = 83 % (`blind 6`, dải Thường 70–90 %), đã tính vỡ nhà xanh quá 5 % là thua; không ai thắng ở đợt 1, không lượt nào thua vì nhà xanh. TNT dùng trung bình: moi 24.5, thuong 23.8, gioi 21.7. Ba lượt thua ở 76–80 % (còn một kho hoặc một đốt tháp).
Bản trước 11/18 vì sáu lượt toà phụ văng mảnh vào bệnh viện. Năm lần chỉnh (quá mức bốn lần cho phép một lần): (1) kho dày hơn, dừng giữa chừng; **(2) dời toà phụ 1 m vào trong, bệnh viện 0.5 m ra ngoài, hai kho tách thêm 2.4 m: 15/18 (bản này)**; (3) hai kho cách 4 m: 13/18 nhưng vai giỏi 3/6, kém người mới 5/6; (4) thêm lực đẩy kho: 16/18 nhưng bom của lời giải dồn một đợt đã 86.2 %, hỏng cổng `check`; (5) tháp và kho cần bốn quả: 6/18, người mới 0/6, quá khó.

## 6. Tự phá (đo trên vật lý web)
- Quét lối thắng rẻ: 182 cách (8 quả ở một chỗ, 4 + 4 quả ở hai cột kề nhau, mọi mặt nhìn thấy được, cao tới 60 m): không cách nào thắng, cao nhất 71.8 %.
- Nửa số bom (13 quả) trong một đợt: `gate.js` 40 cách rải ngẫu nhiên cao nhất 72.2 %; bom của lời giải dồn một đợt 12 quả 75.3 %, 13 quả 76 %; tháp 6 quả cộng 7 quả dồn ở một mặt kho: 3 trong 54 mặt thắng (85.8–87.8 %).
- **Lối rẻ nhất khi cố ý tìm: mỗi toà một chồng 3 quả đúng chỗ, 12 quả một đợt.** Trộn 45 cách từ các chỗ hạ được toà thì 21 cách thắng, cao nhất 99.5 %. Gốc là 3 quả dán ở tấm vách giữa hai trụ của tháp phá cả hai trụ (7 trong 25 mặt), tháp đổ ngay 63.6 %. Bot 18 lượt không lượt nào gặp. Nếu muốn chặn (chưa đo): trụ tháp nay chịu 2.4 quả, hai trụ cách nhau 1.9 m; cho trụ chịu 2.7–2.8 quả và dày thêm 0.1 m, để 3 quả phải áp sát từng trụ.
- Cú bẫy: toà phụ 3 + 3 quả ở mặt trước thì ngã về phía bệnh viện, vỡ 14–38 % nhà xanh, thua ngay. Đúng ý bài.
- Đẩy tháp sang trái ở cặp trụ giữa và trước: 66–71 %, bệnh viện không mất mảnh nào. Tháp ngã thẳng ra trước: 45 %, cũng an toàn.
- Hay bực nhất: kho bến mất một trụ góc thì còn đứng (26 %), dừng ở 79–80 %; hai trong ba lượt thua là vậy.

## 7. Rủi ro khi sang Unity
- Mảnh văng về nhà xanh là lỗi đã gặp ở L45: chạy lời giải 10 lượt, đếm số lượt bệnh viện bị chạm trước khi xét độ khó. Nếu quá 1/10 thì dời bệnh viện thêm 1 m ra góc.
- Toà phụ có thể ngã chéo về trước khi tháp đè lệch: nếu gặp, dời toà phụ thêm 1 m về −z.
- Tháp đè lên toà phụ rồi nằm lại ở khoảng 8–12 m: kiểm điểm đợt 1 còn trên 60 % như web.
- Khung chéo thép ngoài thân là trang trí, không chịu lực: kiểm không lơ lửng khi lõi vỡ.

## 8. Gợi ý art
1. Cảng buổi sáng: tháp trắng khung chéo thép ngoài, vạch cam mảnh, đèn hiệu trên đỉnh là điểm nhấn.
2. Kho bến gạch đỏ mái vòm, cửa kéo cao hai màu; bến nước lục xám, hai thuyền nhỏ có buồm kem.
3. Bệnh viện là vật xanh dương duy nhất trong màn, để trống sân quanh nó cho mắt thấy khoảng cách an toàn.

## 9. Số Unity (build 02/01 04:5x–05:5x, JSON xưởng trùng byte, `play.cs` / `m6phys.cs`; KHÔNG nộp, gỡ trong lượt, số đủ ở `unity/.loop/reports/build-20270102-u301-L71-L99.md`)
- Vị trí 63, commit màn `1f3cf1fd`. Đứng yên 10 s: 267 / 267. Khung 1080×1920 x 0.233–0.772, y 0.213–0.851; 1320×2868 x 0.184–0.822, y 0.225–0.842 (đạt).
- Luật đợt 1: `Yw6` LOSE 75.3 % (bệnh viện hỏng 3.4 %), `Yw8` **OOPS** 75.6 % (bệnh viện hỏng 27.6 %). `Yone` (13/26, chỉ ghi) WIN 93.6 %.
- `m6phys 63:S` T OK(tipped); **`63:T` (1 quả ở 1/3 trên tháp T): lowKeep 39.5, điểm 62.0 %**.
- **Lời giải `Y` 10 lượt: 5 WIN (một lượt bệnh viện hỏng 3.4 %), 5 OOPS ngay đợt 1** (hỏng 6.9 / 10.3 / 51.7 / 55.2 / 89.7 %): đợt 1 (T mặt −x 3 + 3) làm T và M đổ, mảnh vào bệnh viện. Cổng PREP "> 1/10 lượt chạm là trượt": 6/10.
- Gợi ý (PREP): dời bệnh viện 1 m ra góc, ngoài tầm đổ của T + M trên Unity; tháp T sập 62 % với 1 quả ở trên cao là quá dễ cho Thường.
