# Màn 74 · Double Wall · phiếu (U-301, lô L71–L80)

Bậc **Khó (H)**. Bài **L3**: dọn trước, mở sau. Slot 74. Kiểu nhà mới trong `lv/K74-shell.js`: `g7uStrong74` (tháp bê tông), `g7uShell74` (vỏ gạch hai tầng của toà nhà cũ, dựng trong cùng toà với tháp), `g7uGate74` (nhà gác cổng). Không cơ chế mới, không toà xanh, không thùng đỏ.
**CHƯA ĐẠT, ĐANG DỞ (tạm dừng 01/01 12:50): chơi mù 10/18 = 56 %, dễ hơn dải Khó (30–50 %); vai gioi 6/6 nhưng vai thuong 0/6.** Đo bằng bộ chạy Node (cùng mã game, khớp `lv.sh` từng số ở L78, L79); bản này chưa chạy `lv.sh check`. Đã hết 3 vòng chỉnh sau 11:35.
Bước kế tiếp: (1) hạ chân tháp `gh` 7 → 6.6: theo mã bot, tâm chân ở 3.0 m cao hơn ngưỡng "chân" 0.1 m nên vai thuong và moi chỉ bắn tới khi hết các trụ thấp khác; cả 6 lượt thuong thua ở 15–26 % khi tháp còn đứng. (2) Kéo vai gioi xuống bằng chân nhà gác dày hơn (`pierTnt` 2.6 → khoảng 3.2). (3) Đo lại 18 lượt rồi chạy `lv.sh 74 check` và `export`. Cả ba chưa thử.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Tháp bê tông trắng 62 m mọc lên từ giữa bốn bức tường gạch cũ cao hai tầng; hai nhà gác cổng gạch mái nhọn, tầng trệt là bốn vòm cuốn đá, đứng phía trước |
| Thử đầu tiên | Dồn bom vào chân tường gạch: gạch vỡ toang, tháp không nhúc nhích |
| Vì sao chưa được | Chân tháp đứng cách tường gạch 3.2 m. Bom đặt ngoài tường không tới chân |
| Khoảnh khắc đã mắt | Lượt hai: bom chui qua lỗ vừa mở, cắt hai chân bê tông; cả tháp 62 m ngã qua tường gạch, bổ xuống nhà gác cổng, nhà gác sập theo |
| Vì sao thua sát | Tháp và một nhà gác xuống rồi mà nhà gác kia còn đứng thì dừng ở khoảng 62–74 %. Phải còn bom để dồn vào đúng một trụ của nhà còn lại |
| `ftip` (thua) | **Open the brick, then the legs.** (6 từ) |
| `dud` | "The legs are behind the brick." |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng | Cao |
|---|---|---|---|
| T, tháp bê tông | −5, −1 | 7.2 × 7.2 m | 62 m |
| T, vỏ gạch hai tầng quanh tháp | −5, −1 | 14.4 × 14.4 m, tường 0.3 m, trụ gạch 0.6–0.8 m | 8.4 m |
| G1, nhà gác cổng (hướng ngã x+) | 10.6, −1.6 | 6.2 × 6.2 m | 22.6 m |
| G2, nhà gác cổng (hướng ngã z+) | −5, 11.6 | 6.2 × 6.2 m | 22.6 m |
Góc xa nhất 17.1 m. Tháp ngã về hướng nào cũng chỉ đè được một nhà gác; nhà kia phải bắn riêng.
Khác màn bên: L73 là ngõ sáu nhà máy, L75 là chín ký túc xá thấp. Khác L40, L47 (tháp đứng riêng): ở đây chân tháp bị che hẳn bởi lớp tường thứ hai.

## 3. Vật liệu và bảng màu
Tháp bê tông trắng ngà `#E6E3DB`, gờ xám `#BDB8AC`, khe kính xanh thẫm, đỉnh đồng `#8C5A34`. Vỏ và nhà gác: gạch đỏ `#B2573A`, góc đá kem `#E9DDC3`, mái đá phiến.
Chịu lực: bốn chân tháp 2.2 m `pierTnt 3` (ba tới bốn quả một chân), luật `stiff-tip` cần mất hai chân cạnh nhau, `reach 1.3`, `shove 4`; vỏ gạch không dính tháp (nhóm nối riêng, nhãn tầng từ 1 nên luật nền chỉ tính bốn chân bê tông); chân nhà gác 1.5 m ốp đá, `weak-tip`, `pierTnt 2.6`. Tầng trệt nhà gác không có tường (bốn vòm cuốn): có tường thì tháp đập vào nóc mà nhà gác vẫn đứng.

## 4. Lời giải mẫu (15 TNT, ba lượt)
1. Tường gạch mặt z+: 2 + 2 quả vào hai trụ gạch giữa, mở ba khoang: 1.5 %.
2. Chân tháp mặt z+: 4 + 4 quả. Tháp ngã z+ đè G2: 70.2 %.
3. G1: 3 quả dồn vào một trụ: 90.0 %.
Ngã về x+ thì chỉ tới 84.9 %, thiếu đúng 0.1 điểm vì ba mặt vỏ gạch còn đứng.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 156 | 303 | 30 | 0 gãy, trôi 0.003 m | 1.5 → 70.2 → 90.0 % (4 + 8 + 3) | 4/6 (TB 28.8 TNT) | 0/6 (TB 30.0 TNT) | 6/6 (TB 28.5 TNT) |
Chơi mù có độ lệch tay, vết nứt giữ giữa các đợt, 18 lượt: **10/18 = 56 %** (dải Khó 30–50 %). Không lượt thua nào ở 70–84 %: cả tám lượt thua dừng dưới 29 % vì tháp chưa ngã.

## 6. Tự phá
- Một quả vào tường gạch: khoảng 1 %. Đợt đầu 12 quả của vai gioi: chỉ mở được tường, tháp đứng nguyên (3 %).
- Không thể bỏ qua lớp gạch: chân tháp không lộ ở góc nào khi tường còn nguyên.
- Phần sót hay gặp là một nhà gác và một đoạn tường gạch: đều trống bốn phía, với tới được.

## 7. Rủi ro khi sang Unity
- Vỏ gạch phải giữ nhãn tầng 1–2 và nhóm nối riêng; nếu importer gộp vào tầng 0, luật nền sẽ tính nhầm trụ gạch là chân tháp.
- Mảnh tường gạch rơi vào trong có thể đỡ chân tháp: kiểm tháp vẫn ngã khi mất hai chân.
- Chân tháp ngắn và dày (1.8 × 6 m) dễ vụn tại chỗ trên PhysX: nếu tháp sụp thẳng, thêm `shove 7, shoveAll 1`.

## 8. Gợi ý art
1. Tương phản cũ và mới: bốn bức tường gạch trăm tuổi, cửa vòm viền đá, ôm một tháp bê tông trắng nhẵn; khe giữa hai lớp nhìn thấy từ trên cao.
2. Chân tháp bê tông nên sáng màu để vừa mở tường là nhận ra ngay; gạch vỡ lộ lõi đỏ cam.
3. Hai nhà gác cổng mái đá phiến xanh xám và nâu đỏ, chân ốp đá khối lớn cho thấy rất chắc. Không chữ.
