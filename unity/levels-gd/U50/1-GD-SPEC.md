# Màn 50 · The Curtain · phiếu (U-301)

Bậc **Siêu khó** (Boss, B), vị trí trong game 50. Bài **L1 lái hướng ngã + L6 dồn bom chỗ cứng**. Slot 50. Hai kiểu nhà mới `g7uCurtain50` (toà rèm), `g7uLodge50` (nhà đá mái vòm) trong `lv/K50-curtain.js`. Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Hai toà cao mỏng xanh chai viền đồng, xếp nếp như rèm sân khấu, đứng vuông góc, chừa một khe hẹp; qua khe thấy ba mái vòm đồng ở sân sau |
| Thử đầu tiên | Đánh hàng cột mảnh có tủ kính sáng ở mặt phố. Rèm đổ ra phố, rất to, nhưng ba nhà đá còn nguyên: dừng ở 70–82 % |
| Vì sao chưa được | Nhà đá trụ rất dày (5 quả một trụ, cần hai trụ cạnh nhau): không đủ bom để phá từng nhà |
| Cách hay | Xoay ra sau: mỗi rèm phía sân chỉ đứng trên hai chân đá đai đồng. Chồng 4 + 4 quả, rèm gập vào sân và đè lên cả ba nhà đá |
| Khoảnh khắc đã mắt | Bức rèm 62 m gập vào trong, ba mái vòm biến mất dưới nó; bức thứ hai khép lại từ bên kia |
| `ftip` (thua) | **Fold both walls inward.** (4 từ) |
| `dud` | "Brass bands need a stack!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Hai rèm ở phía trước làm thành góc vuông, bậc mái thấp dần về phía khe để lộ sân. Ba nhà đá gom ở góc sân phía sau, nằm gọn trong dải ngã của cả hai rèm. Đối xứng gương qua đường chéo nhìn.
| Toà | x, z | Mặt bằng (x × z) | Cao |
|---|---|---|---|
| A rèm trái | −4.3, 10.2 | 15 × 5.8 m | 62 m (bậc 49 / 56 / 62) |
| B rèm phải | 10.2, −4.3 | 5.8 × 15 m | 45 m (bậc 32 / 39 / 45) |
| C nhà đá giữa | −3.5, −3.5 | 6.2 × 6.2 m | 15.8 m |
| E nhà đá trái | −12.6, −7.9 | 4 × 4 m | 20.1 m |
| F nhà đá phải | −7.9, −12.6 | 4 × 4 m | 20.1 m |
Góc xa nhất 18.2 m (bãi bán kính 19 m). Khối lượng: A 44 %, B 31 %, C 10 %, E 7 %, F 7 %. Chỉ còn sót: A = 34 %, B = 52 %, C = 84 %, E = 83 %, F = 83 %.
Khác màn bên: L49 là bốn nhà xoáy quanh một tháp, L51 là phố mười nhà nhỏ, L60 là một tháp giữa bốn cánh. Đây là màn duy nhất có hai bức tường cao mỏng che một sân.

## 3. Vật liệu và bảng màu
Rèm xanh chai `#2F7257` / `#4A9474` / `#1F4D3C`, đồng `#D9A547` / `#9C7430`, chân đá granit `#6E625B` / `#4E4641`, nhà đá `#CDAE94` / `#E6D2BD`, mái đồng xanh `#5FA793` / `#3F7F6E`, tủ kính `#FFCB73`.
Chịu lực: mỗi rèm có mặt phố là 5 cột mảnh 1.0 m (1 quả một cột) và mặt sân là 2 chân đá 2.4 m đai đồng (4 quả một chân, `hpK 3.875`); mất hai trụ gần nhau thì ngã về phía đó (`stiff-tip`, `reach 1.9`, `shove 5`, `shoveAll 1`). Nhà đá: trệt granit 4 trụ dày đai đồng (C 2.1 m, E và F 1.7 m trong nhà 4 m, gần như đặc; `stiff`, `pierTnt 4.7`), tầng trên xây gạch nhẹ nên bị đè là vỡ. Mặt sân của rèm ngoài hai chân chỉ là vách trang trí: không có gì khác đỡ.

## 4. Lời giải mẫu
Đợt 1: 4 + 4 quả ở hai chân đai đồng mặt sân của rèm A (gập vào sân, đè cả ba nhà đá, khoảng 43 %). Đợt 2: 4 + 4 quả ở hai chân của rèm B. Hết 16 trong 30 quả.

## 5. Số đo (web, `KEEPHP=1`: vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 190 | 404 | 30 | 0 gãy, trôi 0.003 m | 43.4 → 87.8 % | 2/6 (TB 29.7 TNT) | 2/6 (TB 28.3 TNT) | 2/6 (TB 28.5 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **6/18 = 33 %** (dải Boss 30–50 %). Ván thua kết thúc trong khoảng 70–84 %: 12/12.
Điểm cuối từng ván: moi 87, 79, 74, 78, 77, 90 · thuong 78, 80, 80, 80, 89, 87 · gioi 84, 81, 88, 80, 81, 85.

## 6. Tự phá
- Một quả đúng chân: 0.1 %. Rải hết bom lên tường ba nhà đá: 7.7 %. Dồn hết bom vào một chân: theo luật không đổ, vì cần cả hai chân (không có lệnh đo riêng). Mỗi rèm là một nhóm riêng nên một điểm không thắng được.
- Đánh ra phố: cả hai rèm đổ mà ba nhà đá còn nguyên, 70–76 %. Người chơi thấy ngay ba mái vòm còn đứng và chữ thua nói cách.
- Không toà xanh. Mặt sân khuất ở góc mở có chủ ý; xoay một lần ra sau là thấy đủ cả hai chân của mỗi rèm.

## 7. Rủi ro khi sang Unity
- Hướng ngã dựa vào hàng cột mặt phố làm bản lề. Nếu đổi số cột phải kiểm lại: bản thử 6 cột làm rèm đứng im trên vách (3.8 %).
- Nếu rèm tựa lại trên hàng cột mà không ngã (L51 từng bị với `hold`): thử `hold 0` và `shove` lớn hơn, đo lại độ nghiêng.
- Lời giải web dừng ở 87.8 %, sát ngưỡng. Nếu Unity ra dưới 88 %: hạ `pierTnt` nhà đá về 4.4 và trụ về 2.0 / 1.6 m (web khi đó 91.2 %, chơi mù 10/18).
- Không tăng trụ nhà đá nữa: bản thử 2.15 / 1.75 m với `pierTnt 5` làm lời giải còn 85.5 %. Không làm cột mảnh mặt phố cứng hơn: bản thử 2 quả một cột làm rèm ngã lệch, chơi mù còn 1/18.
- Giữ trệt nhà đá cao 5.4 m: thấp hơn thì bot không còn coi hai chân rèm là chân (nó chỉ nhắm khối cao hơn chân thấp nhất dưới 0.8 m) và số đo sai hẳn.
- Chồng 4 quả trên Unity có tầm khoảng 6 m: kiểm chồng ở một chân không làm nứt chân kia (hai chân cách nhau 5.4 m).

## 8. Gợi ý art
1. Hai rèm là nhân vật chính: nếp dọc sâu, viền đồng mỗi tầng, khe sáng ấm lúc chạng vạng; bề mặt như kim loại sơn, không như vải.
2. Chân đá đai đồng ở mặt sân phải nổi hẳn so với cột mảnh mặt phố: to gấp đôi, tối hơn, có đai và đinh tán.
3. Ba mái vòm đồng xanh phải đọc được qua khe ngay ở góc mở, vì đó là thứ còn đứng khi đánh sai.

## 9. Trên Unity (build 01/01 23:0x, Claude): KHÔNG nộp, chưa sửa
Xuất `L50.json` từ bản web này (trùng từng byte `/tmp/u301/L50/exp`), chạy ở vị trí 50 trên ws-unity, rồi rút ra (không có trong game).
| Phép đo | Kết quả |
|---|---|
| Đứng yên 10 s | 404/404 mối nối, 0.00 % (1080×1920 và 1320×2868) |
| Khung góc mở | 1080×1920: x 0.21–0.79, y 0.23–0.84; 1320×2868: x 0.15–0.84, y 0.24–0.83 (đạt) |
| Đợt 1 một mình (`play.cs W8`) | 43.9 % (web 43.4 %), không thắng: luật đợt 1 giữ |
| Lời giải 2 đợt (`V8,8`) hai lần | 44.4 → **87.7 %**, 44.7 → 90.6 % (web 87.8 %): thắng 2/2, sát ngưỡng |
| Bot mù 6 × 3, ngắm đúng | moi 6/6, thuong 5/6, gioi 6/6 = **17/18**; gioi thắng cả 6 lượt ngay đợt 1 với 12 quả từ góc sau (91 %) |
| Bot mù 6 × 3, `noise 1` (như `NOISE=1` web) | moi 6/6, thuong 6/6, gioi 6/6 = **18/18** (moi 16.8 / 30 quả, gioi 13.5) |
Quá xa dải Boss 3–5/10. Ván thắng của moi đi 5–11 đợt: vết nứt giữ qua các đợt nên nó đục được nhà đá sau khi rèm đổ ra phố; gioi xoay ra sau và dồn 12 quả lên bốn chân đai đồng trong một đợt. Không sửa theo §7 (hạ `pierTnt` nhà đá làm màn dễ hơn nữa). Lần sửa cần làm khó trên Unity mà lời giải vẫn ≥ 85 %: chân đai đồng cần nhiều quả hơn 12 cho cả hai rèm trong một đợt, và nhà đá không đục được bằng phần bom còn lại.
