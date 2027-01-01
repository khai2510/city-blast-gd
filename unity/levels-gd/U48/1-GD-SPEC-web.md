# Màn 48 · Steel Exchange · phiếu bản web mới (U-301, 01/01 chiều)

Bậc **Khó (H)**. Bài **L6 dồn bom vào chỗ cứng**, thêm một nét: **chỗ yếu nằm ở mặt sau**. Slot 48. Hai kiểu nhà mới `g7uTower48`, `g7uExchange48` (file `lv/K48-exchange.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
**Vị trí trong game: 54** (nhịp khó 01/01 trưa: 48 là Thường, 54 là Khó, nên đổi chỗ với Twin Banks; không dựng lại toà). Tên file vẫn theo số 48.
Trạng thái: **ĐẠT trên web** (01/01). Bản này chưa thử trên Unity.
Phiếu cũ (`1-GD-SPEC.md`, §1–§15) giữ nguyên để tra; bản này thay phần bố cục và kết cấu của L48jc.

**Vì sao không chỉ dời tháp B.** Ở L48jc hai tháp nặng gần bằng nhau (45 % và 55 %) và cao ngang nhau, nên hạ được một tháp mới ra khoảng 30 %: mọi ván thiếu một tháp đều là thua xa. Dời B 1,5 m hay đổi ô kính không chữa được chỗ đó, nên tôi đổi B thành một sàn giao dịch thấp. Bản "chỉ dời B" chưa đo (bỏ để đỡ máy lúc quá tải).

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Tháp kính khói 62 m giằng thép, đứng trên hai chân thép và hai trụ đúc; cạnh nó là sàn giao dịch cổ bằng đá, mái vòm kính, đồng hồ ở đầu hồi |
| Thử đầu tiên | Đánh chân tháp, rồi dồn hết phần còn lại vào tường đá mặt phố của sàn giao dịch |
| Vì sao chưa được | Tháp xuống là 72–76 %, nhưng tường đá mặt phố đặc và dày 1,3 m, bao nhiêu bom cũng chỉ sứt |
| Cách hay | Xoay màn: mặt sau của sàn giao dịch là ba trụ bốc hàng sơn vạch vàng. Hai trụ cạnh nhau, mỗi trụ một chồng bốn quả |
| Khoảnh khắc đã mắt | Tháp kính đổ dài sau lưng sàn giao dịch; đợt hai, cả mái vòm kính ngửa ra sau |
| `ftip` (thua) | **Turn around. Hit the back piers.** (6 từ) |
| `dud` | "Not yet. Pile them up!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng (x × z) | Cao | Tầng trệt |
|---|---|---|---|---|
| A tháp kính giằng thép | 4, −10 | 10 × 10 m | 62 m | 8 m: hai chân thép 1,5 m ở góc mặt x− (có thanh giằng chéo), hai trụ đúc 2,6 m mặt x+, sảnh kính tối lùi vào |
| B sàn giao dịch | −8.5, 3.5 | 14 × 8,2 m | 15,4 m, đỉnh vòm 19 m | 6,8 m: mặt phố z+ là MỘT bức tường đá đặc; mặt sau z− đứng trên ba trụ bốc hàng 2,6 m |
Góc xa nhất 18.5 m (bãi bán kính 19 m). Khối lượng: A 72 %, B 28 %. Chỉ còn sót: A = 17 %, B = 73 %.
Khác màn bên: vị trí 53 là ba xưởng gạch song song; vị trí 55 là ba dãy nhà in gầy. Vị trí 57 (cùng chủ đề sắt) là toà gạch che một sảnh cột sắt.

## 3. Vật liệu và bảng màu
Tháp: thép `#475569`, kính khói `#324A5C`, dầm vàng `#E2A832`, trụ đúc `#BDB8AE`. Sàn giao dịch: đá `#D8CAB0`, gờ đá `#E8DCC8`, trụ sau `#B5AEA0` với vạch vàng `#F0B429` và vạch tối `#2B3138`, cửa đồng `#7A5A36`, vòm kính `#6F8C99` sườn thép `#56626E`.
Chịu lực: **mọi chân trong màn đều cần một chồng bốn quả** (`pierTnt 4.1`). A `stiff-tip reach 1.5`, mất hai chân cạnh nhau thì ngã về phía đó. B `stiff reach 1.1`, mất hai trụ sau cạnh nhau thì cả nhà ngửa ra sau, tựa trên tường phố. Tường phố `wallTnt 30`; sàn chỉ gác lên tường nên mối nối ở đó yếu (`rest 0.1`).

## 4. Lời giải mẫu
Đợt 1: 4 + 4 quả ở hai chân thép mặt x− của tháp: tháp ngã dọc −x, qua sân sau. Đợt 2: 4 + 4 quả ở hai trụ vạch vàng cạnh nhau sau sàn giao dịch. Hết 16 trong 34 quả.

## 5. Số đo (web, `KEEPHP=1`: vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 56 | 106 | 34 | 0 gãy, trôi 0.004 m | 73.4 → 96.4 % | 0/6 (TB 34 TNT) | 3/6 (TB 34 TNT) | 3/6 (TB 32 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **6/18 = 33 %** (dải Khó 30–50 %). Ván thua kết thúc trong khoảng 70–84 %: 12/12. Không ai thắng ngay đợt 1.
Điểm cuối từng ván: moi 79, 77, 78, 81, 73, 76 · thuong 76, 98, 99, 77, 78, 99 · gioi 75, 96, 96, 97, 75, 74.
Vai moi không bao giờ xoay màn nên không thấy trụ sau: luôn hạ được tháp rồi dừng ở 73–81 %. Đó đúng là bài của màn.

## 6. Tự phá
- Một quả đúng trụ: 0 %. Một đợt tốt nhất (8 quả, tháp): 73,4 %, chưa thắng.
- Bắn thủng tường phố: cần khoảng 31 quả trên cùng một chỗ, tức gần hết kho: không phải đường tắt.
- Hạ riêng sàn giao dịch: khoảng 15 %.
- Đường thứ hai cho tháp: hai trụ đúc mặt x+ (4 + 4), tháp ngã ra ngoài bãi. Cả hai hướng đều không chạm sàn giao dịch, nên không có cách hạ một được hai.
- Không bực: trụ sau không bị tháp che ở hai góc nhìn phía sau, trước và sau khi tháp đổ.

## 7. Rủi ro khi sang Unity
- Bot Unity không lệch tay: thuong và gioi có thể thắng nhiều hơn. Nếu vượt 50 %: nâng trụ sau lên 3,0 m và `pierTnt 5`; đừng nâng chân tháp.
- `b.j48` trong file kit nhân độ bền mối nối giữa tường phố và sàn với 0,1 (bản web làm lúc vào màn, số đã nằm trong `links[].cap` khi xuất). Kiểm sau khi nhập: hai trụ sau chết thì nhà phải ngửa ra sau, không được treo trên tường.
- Nhóm B có `hold 0`: kiểm nhà ngửa ra thật, không lún thẳng xuống.
- Trụ sau thấp hơn chân tháp 1,2 m. Bot chỉ coi là chân những khối có tâm cao hơn chân thấp nhất dưới 0,8 m: đừng hạ trệt B xuống dưới 6,6 m, nếu không bot sẽ không nhắm vào chân tháp nữa.

## 8. Gợi ý art
1. Mái vòm kính sườn thép và đồng hồ đầu hồi là điểm nhận diện, bắt sáng trời; tường đá mặt phố phải đọc ra là một khối đặc.
2. Trụ sau: bê tông bốc hàng sơn vạch vàng đen, sáng và dễ thấy ngay khi vừa xoay màn.
3. Tháp kính khói, giằng chữ K và dầm vàng giữ như ảnh cũ của L48; hai chân thép tán đinh to hơn mọi thanh giằng.

## 9. Trên Unity (build 01/01 23:2x, Claude): KHÔNG nộp, chưa sửa
Xuất `L48.json` từ bản web này (trùng từng byte `/tmp/u301/L48/exp`), chạy thử ở ws-unity, rồi rút ra (không có trong game).
| Phép đo | Kết quả |
|---|---|
| Đứng yên 10 s | 106/106 mối nối, 0.00 % (1080×1920 và 1320×2868) |
| Khung góc mở | 1080×1920: x 0.25–0.77, y 0.24–0.85; 1320×2868: x 0.20–0.84, y 0.24–0.85 (đạt) |
| Đợt 1 của lời giải, một mình (`play.cs W8`: 4 + 4 ở hai chân thép x−) | **THẮNG 98.4 % ngay đợt 1** (web 73.4 %): tháp đổ kéo luôn B (15/17 khối) |
| Lời giải 2 đợt (`V8,8`) hai lần | 86.2 % ngay đợt 1 (B 12/17); 76.9 → 100 % |
| Bot mù 6 × 3, ngắm đúng | moi 6/6, thuong 6/6, gioi 6/6 = **18/18**; moi thắng với 9–12 quả (3 + 2 + 2 + 2 qua 4 đợt), 9 lượt thắng ngay đợt 1 |
| Bot mù 6 × 3, `noise 1` (như `NOISE=1` web) | **18/18**, moi 10–22 quả, 8 lượt thắng ngay đợt 1 |
Trượt luật đợt 1 (8 quả ≤ 34 / 3 mà thắng) ở mọi bậc, và quá xa dải Khó 3–5/10. Hai chỗ khác web: (1) trên Unity mảnh tháp đổ về −x dội vào hàng trụ sau của B (cách cạnh tháp 4.4 m), nên một đợt hạ được cả hai cụm; (2) bot moi của Unity xoay màn từ L16 (`rotFrom`) và vết nứt giữ qua các đợt, nên nó đục dần trụ sau bằng 2–3 quả mỗi đợt. Bot web vai moi không bao giờ xoay nên 0/6 trên web không nói được gì về màn này. Gợi ý cho lần sửa: B lùi xa khỏi đường đổ của tháp (hoặc tháp đổ +x là lối duy nhất), rồi mới tới trụ sau 3.0 m + `pierTnt 5` như §7.
