# Màn 76 · Leaning Ledger · phiếu (U-301, lô L71–L80)

Bậc **Thường (N)**. Bài **L1**: ngắm hướng đổ. Slot file 76. Kiểu nhà mới trong `lv/K76-ledger.js`: `g7uLedger76` (chồng sổ), `g7uLift76` (tháp thang máy thép), `g7uAnnex76` (toà thấp). Không cơ chế mới, không toà xanh, không thùng đỏ.
**Vị trí trong game: 76** (nhịp khó 01/01 trưa: 76 là Thường, không đổi chỗ).
Trạng thái: **ĐẠT trên web** (01/01 chiều, vết nứt giữ nguyên giữa các đợt như Unity). Bản cũ đo lại được 16/18 nhưng vai giỏi kém vai mới một lượt; siết chân chồng sổ một vòng (một quả → hai quả một chân, đúng với dáng chân 1.8 m rất dày) thì vẫn 16/18 và vai giỏi hơn vai mới. Không bớt bom. Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Toà văn phòng cao 61 m trông như một chồng sổ cái sáu cuốn, cuốn trên nhô ra trước hơn cuốn dưới: nhìn là biết nó đang muốn đổ về phía trước |
| Thử đầu tiên | Bắn vào đầu hồi (gáy sổ) hoặc vào các toà thấp trước mặt |
| Vì sao chưa được | Cắt đầu hồi thì chồng sổ ngã sang bên, chỉ trúng một toà. Hai toà thấp phía trước còn nguyên |
| Khoảnh khắc đã mắt | Cắt hai chân hàng trước: cả chồng sổ 61 m gập về phía nó đang nghiêng, phủ lên cả hai toà thấp |
| Vì sao có thể chưa xong | Chồng sổ chỉ chọn được một hướng: ngã ra trước thì còn toà bên phải, ngã sang phải thì còn hai toà trước. Luôn còn việc cho lượt hai |
| `ftip` (thua) | **Cut the legs it leans on.** (6 từ) |
| `dud` | "See which way it leans." |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Mặt bằng chữ T: thanh ngang là chồng sổ, thân chữ T là tháp thang máy phía sau, nối bằng ba cầu kính (cầu là phần của tháp thang máy, không giữ chồng sổ).
| Toà | x, z | Mặt bằng | Cao |
|---|---|---|---|
| T, chồng sổ | −2, −6.7 | 12 × 5.8 m, mỗi cuốn nhô thêm 0.3 m về z+ | 63 m |
| S, tháp thang máy | −2, −12.9 | 4.4 × 4.4 m | 45 m |
| U1, toà thấp trái | −7.6, 9.4 | 6.4 × 6.4 m | 19 m |
| U2, toà thấp giữa | 1.4, 9.4 | 6.4 × 6.4 m | 19 m |
| U3, toà bốn tầng bên phải | 11, −4.6 | 6.4 × 6.4 m | 24.8 m |
Góc xa nhất 16.9 m. Khác màn bên: L75 là chín ký túc xá thấp, L77 là hai tháp canh và nhà xanh. Khác L45, L47 (tháp thẳng đứng): hướng đổ ở đây đọc được từ chính dáng nhà.

## 3. Vật liệu và bảng màu
Trang sổ kem `#F4ECD8`, bìa vải sáu màu (nâu đỏ `#6B3A30`, lục `#2F6353`, vàng đất `#C28A35`, tím `#5C3B60`, rêu `#46603A`, nâu `#8C5B3B`), chữ vạch vàng `#E0B04C`, kính xanh xám.
Chịu lực: sáu chân bê tông 1.8 m hai hàng, `pierTnt 2` (hai quả một chân), luật `stiff-tip` cần mất hai chân cạnh nhau, `reach 1.5`, `shove 4`; tháp thang máy chân bê tông, thân cột thép giằng chéo; toà thấp và tháp thang máy `weak-tip`, `pierTnt 1.25`; riêng U3 trụ góc tầng trệt 1.5 m có đai đá, `pierTnt 2.6` (ba quả dồn một chỗ).

## 4. Lời giải mẫu (9 TNT, hai lượt)
1. Chồng sổ mặt z+: 2 quả vào chân giữa, 2 quả vào chân phải của hàng trước. Cả chồng gập về z+, phủ U1, U2; đuôi nhà hất đổ luôn tháp thang máy.
2. U3: 3 quả vào trụ góc trước; U1: 2 quả vào trụ góc trước nếu còn đứng.
Người chơi không ngắm được hướng thường phải dùng gần hết 24 quả.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 183 | 377 | 24 | 0 gãy, trôi 0.026 m | 67.9 → 92.2 % (4 + 5) | 5/6 (TB 19.8 TNT) | 5/6 (TB 20.3 TNT) | 6/6 (TB 22.3 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **16/18 = 89 %** (dải Thường 70–90 %). Không ai thắng trong đợt đầu. Hai lượt thua (20 % và 31 %) đều vì rải bom làm chồng sổ chưa ngã, trong khi ba toà thấp đã xuống hết.

## 6. Tự phá
- Một quả vào chân giữa: 0 %. Bốn quả đúng chỗ: 67.9 %, chưa thắng vì còn U3 và phần dưới của hai toà thấp.
- Không có lối thắng rẻ: ở lượt chốt đợt đầu cao nhất 68 %.
- Phần sót là các toà thấp, trống bốn phía, góc nào cũng bắn tới. Không có toà xanh.

## 7. Rủi ro khi sang Unity
- Chồng sổ nghiêng có chủ ý: trọng tâm lệch khoảng 0.75 m về z+, chân hàng trước chịu nặng hơn. Kiểm đứng yên 10 giây trên PhysX trước tiên; nếu lún, giảm bước nhô 0.3 xuống 0.2 m.
- Sáu khối lõi mỗi tầng rất nặng; nếu chân hàng sau gãy trước khi ngã thì tháp sụp thẳng: thêm `shove 7, shoveAll 1`.
- Cầu kính là hình vẽ bám tháp thang máy: kiểm không để lại cầu lơ lửng khi tháp đổ.

## 8. Gợi ý art
1. Chồng sổ cái khổng lồ: bìa vải sáu màu có gân gáy và vạch vàng, mép giấy kem xếp lớp, dải đánh dấu vàng thả xuống mặt trước.
2. Độ nghiêng phải đọc được ngay từ góc mở: bóng đổ giữa các cuốn nên rõ.
3. Tháp thang máy thép sơn xám xanh, sàn vàng, buồng kính sáng đèn; hai toà thấp bê tông kem có giàn thép trên mái. Không chữ.
