---
name: cb-level-factory
description: Cách làm một màn City Blast từ thẻ tới lúc đạt trên Unity (L48–L100), gồm luật, lệnh, cổng đo, lỗi đã gặp và cách sửa. Đọc trước khi thiết kế, dựng, sửa hay chấm bất kỳ màn nào. Use when designing, fixing or measuring a City Blast level.
---

# Xưởng màn City Blast

Viết cho cả Claude và Gemini. Người dựng không tự chấm màn của mình. Repo công khai: không tên đối thủ, không khoá, không dữ liệu cá nhân.

## 1. Điều quan trọng nhất (rút từ 02/01/2027)
1. **Chỉ số Unity mới kết luận được đạt.** Cổng web (`ugate.js`) và bot web chỉ để loại sớm. L54 web 25,7 và L66 web 1,9 đều "qua", nhưng Unity thắng ngay đợt 1 với ≤ 1/3 TNT (91 và 100). Lô L71–L99: 17 màn đạt web, Unity trả 12.
2. **Đo Unity ngay từ biến thể đầu**, đừng làm đẹp xong mới đo.
3. **Không để một cú ngã ăn quá nửa màn.** L53 L56 L59 L62: một cụm ngã được 55–75 % điểm. Chân mỏng thì thắng rẻ, chân dày thì bot không thắng nổi; chỉnh chân không cứu được. Phải chia lại khối lượng.
4. **Lời giải phải chắc.** L71, L75, L86 có lúc thắng lúc không. Chạy 3 lượt, thắng cả 3.

## 2. Luật màn
- Khó đến từ kết cấu nhìn thấy được: dày hơn, vật liệu cứng hơn, nhiều lớp, thứ tự nổ. Không HP ẩn, không bớt TNT để làm khó. Từ L12: trên 20 TNT.
- Toà là nhà thật, đứng trên đất, tầng trệt hợp lý. Không 4 cột chân cà kheo.
- Hai màn liền nhau không cùng bố cục, không cùng bài học. Mọi toà chạm được ở góc mở hoặc sau một lần xoay.
- Nhà xanh (phải giữ): đặt bừa phía trước không được quật trúng nó ngay đợt 1.
- Bậc theo vị trí: từ 51, số tận cùng 4 và 7 là Khó, tròn chục là Siêu khó, tận cùng 9 là rất dễ, còn lại Thường.
- Khối vật lý: mỗi toà ≤ 270, cả màn ≤ 450.

## 3. Ngưỡng đạt trên Unity
| Phép đo | Đạt khi |
|---|---|
| Đứng yên | 0 mối gãy, 0 % đổ |
| Lời giải (S) | thắng 3/3 lượt |
| Lối rẻ đợt 1, ≤ 1/3 TNT (Thường, Khó, Siêu khó) | không lối nào ≥ 85 %; sát 75–85 thì lặp 3 lượt |
| Một quả ở 1/3 trên (T), 3 lượt, lấy xấu nhất | ≤ 50; 30–50 là "để ý" |
| m6phys | không SLIDE, không WRONGSIDE |
| Bot mù noise 1, 6 lượt × 3 vai | Thường ≥ 12/18 · Khó 6–11 · Siêu khó 5–9 · rất dễ gần như thắng hết |
Sau đó trong game: 10 lượt tester (Thường 7–9/10).

## 4. Quy trình
1. **Thẻ** `unity/levels-gd/U<n>/1-GD-SPEC.md` (mẫu tốt: U81, U85). Bắt buộc có bảng: từng toà · khối lượng % điểm · chân · số TNT cần · hướng ngã · ngã trúng ai. Cộng thử: cách rẻ nhất với 1/3 TNT được bao nhiêu %? Trên 60 % thì vẽ lại, đừng dựng.
2. **Dựng** `unity/tools/levelgen/lv/L<n>.js` (bố cục, `tntStart`, `base.pierTnt`, `sol`, `solW`) và `K<n>-<tên>.js` (kiểu nhà). Mẫu: `L85.js`, `K85-weavers.js`.
3. **Kiểm web** trong thư mục `unity/tools/levelgen/lv`: `bash lv.sh <n> build`, `check` (đứng yên, lời giải), `export` (JSON ra `/tmp/u301/L<n>/exp/`). Không cần chờ `ugate.js` hay `blind`.
4. **Đo Unity** (không cần Unity của guồng): `/Users/khaile/cb-do2/do.sh --nhanh <n hoặc đường_dẫn.json>`; qua rồi mới bỏ `--nhanh` để chạy bot. Trạm dùng chung, tối đa 2 màn một lần; đang bận thì chờ, không xoá khoá. Ai không chạy được lệnh này thì để JSON vào `unity/.loop/run/plan-3010/levels/cho-do/`, Lead đo và ghi kết quả vào `do-unity/ket-qua-tong.md`.
5. **Sửa**: tối đa 3 biến thể một thiết kế, mỗi biến thể đổi một thứ. Hết 3 thì ghi "chưa đạt" kèm số, đổi thiết kế.
6. **Nộp**: mỗi màn một commit tách riêng (gỡ được mà không đụng màn khác), ghi số đo vào thẻ. Đưa vào game là việc của lượt Claude.

## 5. Bệnh và thuốc
| Thấy gì | Vì sao | Sửa |
|---|---|---|
| Thắng đợt 1 với ≤ 1/3 TNT | một toà kéo toà khác, hoặc toà quá nặng điểm | giãn khe lớn hơn tầm ngã, đổi trục ngã ra chỗ trống, chia điểm đều |
| Qua lối rẻ nhưng bot thua hết | chân quá dày, hoặc chỉ một cách thắng | trộn chân: vài toà 2 quả, vài toà 3 quả (như L85) |
| Lời giải lúc được lúc không | số quả đúng ngay mép gãy | thêm 1 quả dự phòng mỗi chân, hoặc hạ nhẹ `pierTnt` |
| 1 quả trên cao làm sập | thân trên nặng trên chân mảnh | thân trên nhẹ hơn, chân bè rộng |
| Toà trượt thay vì ngã | chân ngắn, đáy rộng | cao chân hơn, `weak-tip` hoặc `stiff-tip` |
| OOPS ngay đợt 1 | nhà xanh nằm trên đường ngã | dời nhà xanh hoặc xoay trục ngã |
| Thùng đỏ quyết định cả ván | thùng nổ dây chuyền | bớt thùng, để xa chân chịu lực |

## 6. Giới hạn máy
Mỗi người một tiến trình mô phỏng, `nice -n 10`; trình duyệt cả máy tối đa 2 (`lv.sh` tự giữ). Không tắt tiến trình của người khác.

## 7. Cập nhật 02/01 (số Unity, mẫu còn nhỏ)
Phần lớn màn bị trả vì ít quả hạ được hơn nửa điểm (một cú ngã lớn, hoặc hai ba cú ngã kéo nhau); chỉnh chân hiếm khi cứu được. Tính trước số quả ít nhất để qua nửa điểm; dưới 1/3 TNT thì vẽ lại. Bom chồng nổ rộng hơn: hai chân hoặc hai nhà gần nhau có thể hỏng cùng một chồng (L65 chín nhà, ngõ hẹp, trượt vì vậy; bản ngõ rộng đang đo).
Số trên giấy chưa đủ: L96 giấy 32–40 % nhưng Unity 88,6 % khi bắn hai toà, nghi toà thứ ba đổ theo (chưa xác nhận nguyên nhân). Bản mới nào cũng nên bắn riêng từng toà trên Unity, ghi % thật và toà nào đổ theo.
Chồng bom: Unity gộp N quả cùng chỗ thành một vụ nổ (sát thương × N, tầm × N^0,34, đẩy × N^0,85); web cũ nổ từng quả nên báo nhẹ hơn thật (L54 web 25,7, Unity 87–91). Toà cao trên chân thưa (L66) web không đoán được: luôn đo Unity.
Lối rẻ: 0/3 qua, từ 2/3 trượt, đúng 1/3 thì chạy tới 10 lượt, từ 2/10 trượt. ĐẠT ở nhịp nhanh (DO_CLOCK=fixed) phải xác nhận lời giải + m6phys S 5 lượt bằng DO_CLOCK=real.
Gọi trạm qua hàng chờ: `/Users/khaile/cb-do/hang.sh [--nhanh] <tối đa 2 màn>` (thay cho gọi thẳng do.sh): tới trước chạy trước, tự chọn trạm rảnh. Bố trí: đặt các khối chéo nhau để một toà ngã theo trục phố nào cũng không chạm toà kia (L54 bản mới qua đo nhanh nhờ vậy).
`shove` không kèm `shoveAll: 1` trên Unity chỉ đẩy phần sàn (2–4 % khối lượng nhà gạch): nhà mất trụ vẫn đứng hoặc ngã sai phía. Thêm `shoveAll: 1` khi lời giải không ổn định, rồi đo lại lối rẻ.
Trước khi nhận một màn: T (một quả trên cao) đo 10 lượt, một lượt > 50 là trượt; 3 lượt không đủ tin (L83 48 rồi 59, L74 0 rồi 61). Bot lệch đúng 1 ván khỏi dải thì đo thêm 18 ván và xét gộp 36 ván theo cùng tỉ lệ, chỉ một lần.
Máy đầy tải (02/01 11:30, CPU 85 %): trên web chỉ chạy build và kiểm đứng yên; không chạy quét lối rẻ hay bot web (ug.js, x.js, blind), vì Unity mới là số quyết định. Bản mới luôn đo `--nhanh` trước, qua rồi mới xếp lượt đo đủ.
Khoảng cách tim hai nhà cạnh nhau phải lớn hơn khoảng nửa chiều cao nhà, hoặc đặt chéo: L62 nhà cao 23,6 m, tim cách 7,9 m nên ngã là đè nhà bên, trượt cả 3 lần.
Giới hạn 3 biến thể: chỉ tính bản khác kết cấu đã đo trên Unity; phác trên web và đổi TNT không tính. Bản thứ 3 trượt là dừng, vẽ lại bố cục (vẽ lại thật thì đếm lại từ đầu).
Lời giải cũng là một lối: nếu các đợt đầu của lời giải ≤ 1/3 TNT mà đã thắng thì tính là lối rẻ, cùng ngưỡng (L48, L70 dính).
Trước khi xếp đo, xem ảnh tĩnh ở góc mở: mỗi nhà phải lộ trọn bề ngang ít nhất một chân cần đặt TNT. Đổi chỗ đứng sau khi đã đo là tốn một bản (L64, L67).
Màn Khó, Siêu khó với 5–6 nhà đều nhau thường QUÁ DỄ (L60 12/18, L74 16/18, L87 16/18): bot giỏi mỗi đợt dồn 12 quả thành 3 chồng 4 quả, mỗi chồng hạ một nhà. Cho 1–2 nhà phải mất HAI chân cạnh nhau mới ngã, nhìn là biết (chân sắt, đai đồng, mái khác màu); TNT giữ nguyên. Màn Khó đo bot ngay sau đo nhanh, trước các lượt nhịp thật.
Màn Khó / Siêu khó bản mới: `NHANH_BOT=1 /Users/khaile/cb-do/hang.sh --nhanh <json>` đo nhanh kèm 18 ván bot; bot vào dải rồi mới xếp đo đủ.
Nhà cần hai chân: pierTnt khoảng 3.8 khi hai chân cách 3,1 m từ tim (tính theo Sim.cs, chưa đo; 3.6 chỉ dư 8 điểm độ bền, chân gần hơn thì phải cao hơn) hoặc chân cách xa, vì ở 2.6 một chồng 4 quả gãy luôn chân bên (L67 bot 18/18).
Đo lối rẻ (từ 02/01 13:30): mỗi lối luôn chơi 3 ván độc lập, không chỉ khi ván đầu ≥ 75. 0/3 qua, 1/3 chơi đủ 10, từ 2/3 hoặc 2/10 trượt. Lý do: 14/48 nhóm ván đầu < 60 về sau có ván thắng (L77 20 → 89,6).

## Màn Khó / Siêu khó (a2b2, sửa 02/01 14:45)
Một toà phải giữ 50–60 % khối lượng, các nhà phụ 10–15 % mỗi nhà, nhìn là biết toà nào chính. Bằng chứng: L94 bản 2 (56 / 15 / 15 / 15, bot 10/18, đạt đủ). Chia đều thì quá dễ: năm nhà bằng nhau (L60 L74 L87 L97) bot 15–17/18; hai tháp bằng nhau 29 % + ba nhà 14 % (L87 bản 3) vẫn 14/18; hai toà lớn 47 / 31 % + ba nhà 8 % (L57 bản 4) 13/18. Mới có một màn đạt theo mẫu này, chưa phải chứng minh; L90 (27 / 25 / 22 %, bot 9/18) là cụm nhà liền nhau, không phải ví dụ cho luật. Toà chính phải phá đúng hai chỗ mới đổ, một chồng 4 quả không đủ, hai chỗ đó nhìn thấy được. Mỗi nhà phụ cần một chồng 4 quả. Hạ toà chính thôi thì chưa đủ 85 %. Kiểm ở lượt nhanh: 12–15 quả đầu của bot thường và giỏi từ 35 điểm trở lên thì gần như chắc quá dễ; dưới 30 thì CHƯA đủ để kết luận (L87 bản 3 được 9–26 điểm mà vẫn 14/18), phải chạy đủ 18 ván. Đừng đi quá: L70, L80 bot 4/18 là hơi khó. Màn Thường vẫn dùng kiểu 5–6 nhà đều nhau; màn Khó quá dễ mà các cổng khác tốt thì bỏ cờ Khó, đo đủ theo bậc Thường.
Từ 02/01 14:05: chơi lại 3 ván cho cả ba lối quét cao nhất nếu ≥ 60 (L82 quét 68,6 nhưng chơi thật thắng 5/10).
T > 50 (02/01): L72 (52,3) và L90 (bản 2: 58, bản 3: 57) rớt vì đầu tháp nặng nằm trên tầng hở hoặc cột mảnh. Giữ thân tháp đều từ chân tới đỉnh như L94 (T 0,2). Màn có tháp giữ phần lớn điểm thì chạy đủ 10 lượt T trước.
KN-blocks.js chỉ hợp nhà thấp: mỗi tầng một khối nặng mà bền 70, 1 quả gần đỉnh phá cả tháp (L60 bản 3: T 53,6–70,9). Tháp cao phải có lõi g7uPtCore gx gz = 2, độ bền tầng và sàn như L57.
Tháp 59 m văng mảnh rộng (L60 mới, 02/01): nhà xanh cách mặt tháp 7 m, ngoài hướng ngã, vẫn bị hỏng. Giữ ≥ 14 m; tháp 44–48 m; không đặt nhà phụ trên đường ngã vì nó bị phá miễn phí.
Bố cục lặp (Lead 02/01): L62 L64 L67 L83 L86 L92 L93 L99 đều là 5–6 khối gần bằng nhau quanh một sân. Màn mới phải khác hẳn: dãy bậc thang, nhà nối cầu, một khối dài, toà chữ L / U, phố một bên, cao thấp xen kẽ.
Màn thứ hai theo mẫu một toà chính (02/01 15:17, `do-unity/0102-151747-c`, đạt đo đủ): L64k tháp 46 m giữ 52 %, ba nhà 17 m mỗi nhà 16 %, 26 TNT: bot 8/18 cả hai lượt (0/3/5 và 0/4/4), lối rẻ cao nhất 56, T 10 lượt ≤ 0,2. Tháp: một tiết diện từ chân tới đỉnh, khung thép như K94, không tầng hở, nóc là hình vẽ trên khối nhẹ (`lv/KT-keep.js`, nhánh wt-levels3). Ba nhà đứng chéo góc tháp, ngoài cả bốn dải ngã, mép nhà cách dải khoảng 2,6 m: tháp ngã chỉ làm hỏng 4–5/37 khối của một nhà. Trụ tháp `pierTnt` 3, `stiff-tip`; trụ nhà `pierTnt` 3.7, `weak`.
Chỗ chưa tốt: vai mới trung bình 11 %, vì rải mỗi trụ một quả thì không gì gãy (L94 vai mới cũng 0/6). Lead 02/01: màn sau cho một nhà phụ trụ mảnh hơn nhìn thấy được, gãy với 2 quả, để người rải bom vẫn hạ được một nhà; `ftip` nói đúng cách, ngắn.
Nhà phụ phải cách dải ngã của toà chính xa hơn 3 m, tốt nhất đứng ngang hông hoặc phía sau (L57k bản 1, 02/01: cách 2–3 m thì toà chính ngã làm hỏng 5–12/12 khối, bot 13/18, quá dễ).
Nhà phụ không được là các tầng nguyên khối mềm (độ bền 70): tháp chạm vào là vỡ cả tầng (L57k bản 2, 02/01: bot 14/18, 3 ván thắng đợt 1). Chia thành nhiều khối nhỏ có khung thép nhìn thấy được như Clay Beacon (37 khối), đặt chéo góc, ngoài mọi dải ngã kể cả ngã chéo. Không tăng độ bền mà hình vẫn như cũ.
Tháp chính màn mới: thân cứng phải nhìn ra là thép (cột góc, giằng, đai từng tầng) như Clay Beacon; không dùng lõi g7uPtCore 1040 giấu bên trong (24 màn cũ giữ nguyên).
Nhà phụ phải cách dải ngã của toà chính ≥ 4 m (02/01, cùng màn L67k, cao ốc dẹt 45 m): cách 2–3 m thì cú ngã phá tới 27/37 khối nhà bên; dời ra 4,2–5 m còn 0/37 ở cả 6 lượt hạ cao ốc.
Chân toà chính còn đứng sau khi ngã làm mất khoảng 10 điểm chiều cao (T còn 8–9/113 khối, màn dừng ở 83–87): lời giải nên để sẵn một đợt dự phòng bắn vào hàng chân còn lại.
Trụ tháp 3,5 (cần 4+4 quả) quá tay: bot 4/18; 3,0 (3+3 quả) như Clay Beacon cho 8/18 (02/01).

- **Siêu khó phải có `boss: true` trong JSON** (02/01): game không đọc nhãn `tier`, chỉ đọc hai cờ `hard` và `boss`. Thiếu `boss` thì màn hiện là Khó và trả thưởng Khó. Soát cờ này ở mọi màn 50 60 70 80 90 100 trước khi gộp.
Siêu khó theo mẫu một toà chính (02/01 chiều, trạm): L60 The Citadel đạt, L70 The Grand Shore đạt, đều tháp `g7uKeep` 46–52 m giữ 56 %, T 0,2–0,3, lối rẻ ≤ 58. Nhà phụ thấp 2–3 tầng, chéo góc; khe ≥ 4 m thì web tám kiểu ngã hư 0 %.
Trụ tháp là núm chỉnh bot: `pierTnt` 3,0 (3 + 3 quả) cho 10/18 ở L60; 3,5 (4 + 4 quả) cho 4/18 ở L70 và màn 90. Mẫu còn nhỏ, màn khác nhau cả số nhà và TNT. Đổi số này thì vẽ trụ mảnh hoặc dày theo.
Nhà thấp cần hai chân: dùng 4 trụ (`nn: 2`) và base `stiff` (`hold` 0). `stiff-tip` giữ bản lề 2,5 giây nên nhà thấp chỉ nghiêng rồi đứng lại, hạ được 33–42 % (web).
Kiểm nhanh tám kiểu ngã và T trên web trong một trình duyệt, khoảng 2–3 phút, trước khi xếp đo.
Màn Siêu khó phải có `boss: true`: game đọc cờ `boss`, không đọc `tier`.
Ván bot thêm phải chốt trước hạt giống và dải; số của hạt giống đã thấy không tính lại.

## Bot và độ khó Siêu khó (wt-levels4, 02/01, log trạm)
Nguồn: L80 Iron Parliament ba bản (28, 32, 30 TNT; bot 11, 11, 10/18), L100 Crown Court (26 TNT; 7 và 8/18), L70 Archway Tower (26 TNT: 3/18; 30 TNT: 7/18). Mẫu nhỏ: ba thiết kế, mỗi vai 6 ván một lượt. "Chính / phụ" = quả đặt vào toà chính / nhà phụ.

| Vai | Quả mỗi đợt | Số đợt | Đợt 1, L80 | Đợt 1, L100 | Đợt 1, L70 |
|---|---|---|---|---|---|
| mới | 4–5, hầu như rải từng quả | 5,5–7 | chính 2, phụ 3, 1 điểm | chính 2, phụ 3, 1 điểm | chính 3, phụ 3, 1 điểm |
| thường | 9–11, chồng 3–4 | 2,7–3 | chính 6–7, phụ 5–6, 39–61 điểm | chính 7, phụ 4, 22 điểm | chính 2, phụ 9, 9–10 điểm |
| giỏi | 7–10, chồng 3–4 | 2,7–3,8 | chính 10–12, phụ 0–3, 44–51 điểm | chính 10, phụ 0–1, 51 điểm | chính 7–8, phụ 3–4, 22–48 điểm |

- Cả ván, bot thường dồn vào toà chính 25–34 % số quả ở L80, 50 % ở L100, 34–44 % ở L70. Tỉ lệ này một mình không đoán được thắng thua.
- Số quả đã dùng đến hết đợt đầu tiên tổng điểm ≥ 40: bot thường 12–17 ở L80 (thắng 4–5/6), 18 ở L100 (2/6), 26–28 ở L70 (0–2/6; có ván không tới). Bot giỏi 11–17 quả ở cả ba màn, thắng 5–6/6; riêng L70 với 26 quả chỉ 3/6.
- Vậy ở ba màn này, chỗ tách dễ và khó là vai thường tới mốc 40 điểm sớm hay muộn. Vai giỏi gần như luôn thắng, vai mới gần như luôn thua. Đọc đợt 1 của vai thường trước: từ khoảng 40 điểm là dấu hiệu dễ, 10–22 điểm là vùng hai màn đạt. Chỉ là tương quan: L80 bản 30 quả có 61 điểm mà 36 ván khác nhau vẫn ra 17/36, trong dải. Kết luận bằng BOTS=12.
- Thêm TNT chưa chắc làm bot dễ thắng: L80 28, 32, 30 quả đều 10–11/18 (kết cấu có đổi kèm); L70 26 lên 30 quả thì 3 lên 7/18.
- **Hạt giống:** mỗi vai chạy hạt 1..BOTS (mặc định 6), nên đo lại với BOTS=6 chỉ là chơi lại đúng 18 ván cũ (L50, L77, L80, L100 đều vậy), không được cộng gộp. "Đo thêm" (Lead 02/01) = một lượt mới `BOTS=12 BOTS_ALWAYS=1 NHANH_BOT=1 hang.sh --nhanh <json>`: 36 ván khác nhau, kiểm đầu ra có "/36". Chốt dải trước khi đo, chỉ tính lượt này: Thường ≥ 24, Khó 12–22, Siêu khó 10–18 trên 36.

Bài học màn 90 Grand Terminal (02/01 tối, `do-unity/0102-184559-c`): tăng chân cả ba nhà thấp đưa bot từ 12/18 xuống 19/36; tăng riêng chân ga thêm một nấc không thấy đổi (18/36 ở cả hai bản khi đếm một lượt BOTS=12). Bot web khắt hơn trạm (web 4/18, trạm 9–10/18 cùng bản): chỉ dùng web để so các mức với nhau. Kiosk 2,9 → 3,5 làm bot web tụt còn 2/36 và lời giải mẫu hỏng vì 3 quả không còn đủ: đừng vượt mốc 3 quả / 4 quả khi chỉ muốn khó thêm chút ít. Nhà dài hai hàng chân: lời giải đánh hai chân giữa ở mặt dài, không đánh đầu hồi (100 % so với 82 %).

Bài học màn 73 Fuse Alley (02/01 tối, `do-unity/0102-193231`, `0102-193327-c`): **S WRONGSIDE có thể do thế hoà làm tròn, không phải do kết cấu.** Nhà bốn trụ góc: trụ mất đầu tiên cách tâm bằng nhau theo x và z (sau khi chia nửa cạnh), không có bom trong 2,5 m thì `Go` / `SideOf` (Sim.cs) chọn hướng theo sai số float. L73 A1 ở x −14,00 luôn đổ theo z, còn S chờ +x.
- Dấu hiệu: `lean10` gần 0 (0,00–0,01) dù nhà vẫn đổ. Ngã đúng về +x thì `lean10` khoảng 0,17–0,18.
- Đừng sửa tường hay `shove` trước: thử trên L73, `lean10` vẫn 0,00. Dịch nhà 2 cm là đủ (S 3/3 nhanh, 5/5 nhịp thật).
- Dịch toạ độ chỉ làm phép S đọc đúng. Phải kèm phép thử bom thật: đặt quả vào các trụ lộ ở góc mở, 10 lượt nhịp thật, ngã về phía có bom ≥ 9/10, không SLIDE.
- Lời giải phải chia đúng đợt: tệp L73.txt cũ ghi cả 15 quả vào đợt 1 nên rớt 84,0. Đợt dự phòng nhắm vào phần còn đứng (trụ xa), không nhắm thân trên: thân vỡ rồi thì không đặt được quả nào.

### Bot sát mép dải (Lead 02/01)
Một lượt 36 ván có sai số khoảng ±3 ván; bảy cặp trạm–Editor lệch cả hai chiều. Khi dựng, nhắm giữa dải (Khó 15–19, Siêu khó 12–16). Kết quả cách mép ≤ 2 ván, trong hoặc ngoài: thêm đúng một lượt 36 ván hạt 13–24 và chốt theo tổng 72 (Khó 24–44, Siêu khó 20–36). Chạy lại cùng hạt không tính là lượt mới. Không có lượt thứ ba.

### Phép bom thật và trục z (02/01)
z của file màn và lời giải (web) ngược dấu z của Unity. Mặt "z+" trong m6phys là Unity: đặt nhầm là dán bom vào mặt sau trụ và đọc sai hướng ngã. Dùng `/Users/khaile/cb-do/bom-that/do-bom.sh`, đặt theo đúng toạ độ lời giải. Màn Khó / Siêu khó: 10 lượt nhịp thật, ≥ 9/10 ngã về phía bom, 0 lượt trượt thật.
Trượt thật (Lead 02/01 tối), đọc lúc nghiêng 10°: b > 1,5 m (tâm các chân CÒN SỐNG dời), hoặc một chân sống dời > 1,5 m sau khi trừ phần xoay. Chỉ dùng khi chân sống ≥ 25 % khối lượng; dưới mức đó thì xem d-trace.txt (0,1 s) của phiên. "Chân" là các khối ngay trên tầng trệt, không phải trụ trệt. Không làm tròn: L97 có 1 lượt 1,52 m là trượt.
Nhãn SLIDE của m6phys dựa vào a (tâm chân sống so với tâm MỌI chân lúc đầu), nên chân vỡ một phía làm tâm nhảy dù không có gì trượt. Năm lượt SLIDE giả: L74 a 1,68 / 1,75, b 0,03 / 0,00, chân sống 71 %; L87 a 1,91 / 3,51 / 3,52, b 0,00–0,03, chân sống 65 / 49 / 49 %; một chân dời nhiều nhất 0,82 m. Trượt thật để so: L50 gốc b 1,28–1,70, chân sống 97–98 %, một chân dời 2,13–2,73 m.
`bang.py` in bảng từng lượt theo luật này. Lời giải phải chia đúng đợt (`<màn>.waves.json`); trạm dừng khi cả lời giải nằm trong một đợt > 1/3 TNT.

### Lối chồng quả giữa thân tháp (02/01)
Chapel Watch: bốn quả vào MỘT khối thân ở độ cao 15 m làm cả tháp đổ; 10/30 quả thắng 2/10. Phép T (một quả) và quét lối rẻ không thấy. Mọi màn có một tháp giữ nhiều điểm: thử 4 quả lên từng khối thân giữa tháp, phần còn lại của 1/3 TNT vào toà phụ, 10 lượt cho khối xấu nhất. Trượt khi thắng ≥ 2/10 với ≤ 1/3 TNT.

### Toà chính trượt chân hoặc ngã chậm: xem dòng `shove` trong m6phys (02/01, The Cascade)
`flat share 0.03 v 1.5` nghĩa là lực xô chỉ áp vào 3 % khối lượng toà. Với The Cascade, áp cả thân (`shoveAll: 1`, shove 5) đưa trượt chân từ 1,25–1,93 m về 0,00 và ngã nhanh hơn; tăng mối chân trụ sau ×3 không giúp. Phần khối lượng nhỏ tự nó không phải lỗi (L57, L80, L90 vẫn ngã 10/10): đo bom thật trước, sửa sau. Khi đo bản thử, đặt `L<n>.waves.json` cạnh JSON, không thì trạm có thể lấy `tools/bench/solw/L<n>.txt` và nổ mọi quả trong một đợt.

### Mảnh chân bong và rơi không phải chân sống (luật Lead 02/01 tối)
Mảnh chân đứt HẾT mối VÀ đã rơi ≥ 1,0 m so với vị trí đầu thì không tính là chân sống, ở cả hai chỗ: phép dời > 1,5 m và tỷ lệ khối lượng chân sống ≥ 25 %. Sau khi bỏ mảnh đó, tỷ lệ dưới 25 % thì ghi "không kết luận", không ghi đạt. Thiếu một trong hai điều kiện (còn mối, hoặc rơi < 1,0 m, hoặc trace không ghi độ cao và mối) thì vẫn tính là chân sống. Trace cũ của bom-that chỉ ghi độ dời ngang. Ví dụ L97 (0102-232455-b, 12 lượt): tấm sàn góc trước đứt hết mối và rơi 2,4–3,2 m ở 8 lượt, còn ba mối với cột tầng trên ở 3 lượt, vỡ ở 1 lượt; tỷ lệ chân sống từ 58–73 % còn 40–73 %.
