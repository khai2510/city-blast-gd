---
name: blast-level-standard
description: Quy trình chuẩn và benchmark thiết kế màn City Blast (Level Design). Đọc trước khi lên ý tưởng, sửa, dựng, kiểm hay báo cáo bất kỳ màn nào; tra nhanh bằng node city-blast/graph/lv.js.
---

# City Blast · Chuẩn thiết kế màn

**Từ 08/12 (D-blast-RULES1): mọi CON SỐ và LUẬT nằm ở `city-blast/levels-gd/RULES.md` — đọc file đó trước, nó thắng mọi số trong skill này.** Skill này chỉ còn là QUY TRÌNH (các bước, lệnh, bẫy kỹ thuật). Cách làm bắt buộc: RULES §10 (một màn một lúc, phiếu Khai duyệt trước, người dựng ≠ người chấm, tối đa 2 vòng chỉnh, báo cáo = bảng cổng §9 có số). Tài liệu cũ (HERO-PROCESS.md, STANDARD-1204.md, LEVEL-PROCESS.md…) đã ghi ARCHIVED.

## 0. Tra nhanh

| Cần | Lệnh |
|---|---|
| Một luật trong file này | `node city-blast/graph/lv.js rule <từ khoá>` |
| Thông tin một màn (toà, vị trí, TNT, bộ dựng, spec/Figma) | `node city-blast/graph/lv.js <slot hoặc tên>` |
| Danh sách màn Level đang sửa | `node city-blast/graph/lv.js list` |
| Cổng 0 (spec + Figma) | `node city-blast/graph/lv.js gate0 [slot]` |
| Cập nhật bảng slot → tên | `BLAST_LIBS=… node city-blast/graph/lv.js slots <game.html>` |
| Hàm, flag, bước build, quyết định | `node city-blast/graph/q.js <từ khoá>` |

## 1. Nguyên tắc

1. Thiết kế từ trải nghiệm của người chơi. Mỗi màn trả lời ba câu trước tiên: **cảm giác** game là gì, **ấn tượng** (khoảnh khắc wow) là gì, **bài học** là gì. Toà nhà, bố cục và con số là hệ quả.
2. Không chia toà chính, toà phụ. Khi cần, chọn một toà làm trục cho camera quay quanh. Số toà, chiều cao và toà nào nổi bật do cảm giác game quyết định.
3. Thiết kế theo chặng, không theo màn rời.
4. Không có khuôn bố cục cố định. Bố cục phải vẽ ra được hướng đổ hoặc thứ tự nổ mà bài học cần.
5. Cổng số là điều kiện cần, không đủ. Màn chỉ xong khi cảm giác, ấn tượng và bài học nhìn thấy được trong game.
6. Duyệt trên giấy trước, dựng sau.
7. Không bỏ bước nào, kể cả khi chạy theo lô hay chạy tự động. Mỗi màn đầu tư công sức cao nhất.

### 1b. Yêu cầu gốc của Khai (benchmark màn 32)

Nguyên văn và ngày ở `city-blast/levels-gd/L32-KHAI-INPUT.md`.

| Chủ đề | Yêu cầu |
|---|---|
| Thời lượng | Một màn chơi khoảng 2 phút. |
| Bài học | Mỗi màn dạy một điều; không áp dụng điều đó thì thua. Dạy giãn ra: sau một bài học, cho 3–4 màn trải nghiệm nó (kèm cảm giác domino, bùng nổ) rồi mới sang bài mới. |
| Đồ sộ | Toà phải to và đồ sộ, không chỉ cao; nhiều lớp, có kết cấu nhìn được bên trong (kính, xoay và zoom để xem từng tầng). Không làm hình trụ trông như đồ chơi. |
| Đổ nhiều nhịp | Đặt yếu tố gãy ở giữa thân (tầng 3, 4, 7, 10…) để toà đổ thành nhiều lần, không chỉ nổ đế. |
| Vật liệu | Thang gỗ < gạch < bê tông cốt thép < thép: TNT tác động giảm dần. Không có vật liệu miễn nhiễm hoàn toàn: hai quả đặt cùng chỗ thì cộng sức phá. Kính không nằm trong thang (chỉ trang trí). Vật liệu và chân đế chọn theo đường độ khó và thời điểm muốn mở, không phải màn nào cũng cứng. |
| Độ khó | Khó vì vật liệu kiên cố và phải tìm cách, không phải vì vài quả đã sập cả toà. Người chơi giỏi vẫn chơi vừa hết bom. |
| Chỉnh độ khó | Dựng công trình trước, chơi thử, xem số; chỉnh độ khó bằng toà bên cạnh và yếu tố xung quanh, không sửa công trình. |
| Bố cục | Có tổ chức; không sát nhau chen chúc, không ngẫu nhiên. Mọi toà đều đầu tư kiến trúc như toà thật. |
| Bom | Màn thường từ 10 TNT (màn 1: 4); có thể thấp hơn 10 với màn dựng theo kiểu màn 32 (màn 32 có 9). |

Chỗ đang mâu thuẫn, chờ Khai chốt:
- Khai (12/11) muốn dựng giống công trình nổi tiếng ("bê nguyên si cái biểu tượng"), rồi cho biến tấu (D-blast-ART-2). Quy định repo lại cấm sao chép công trình thật. File này đang theo "chỉ lấy cảm hứng".
- Khai (12/11) nói không giới hạn số khối (D-blast-NOCAP). Cổng 9 đang giữ ngân sách vật lý: mỗi toà ≤ 270 khối, cả màn ≤ 450, để game không giật.
- Bài học đòn bẩy (quét, chuỗi) gần như luôn làm cổng "3 quả < 50%" trượt.

## 2. Quy trình chuẩn

- **Mọi yêu cầu làm đổi nội dung màn** (thêm bom, thêm toà, đổi bố cục, đổi vật liệu) **là làm lại màn đó từ B1**, từng màn một. Không sửa hàng loạt bằng script đặt toà.
- Cổng chiều cao, bố cục, kiến trúc được đo bằng `lv.js check`, không tự đánh giá bằng mắt rồi bỏ qua.

### Giai đoạn A · Trên giấy, cho cả chặng

| Bước | Làm gì | Đầu ra | Xong khi |
|---|---|---|---|
| A1 | Xếp nhịp cảm xúc cả chặng: học, nối dài, nghỉ, khó, thưởng, tổng kết | bảng nhịp: màn · nhịp · cảm giác chính · kỹ năng mới | mỗi màn một cảm giác chính; luật nhịp ở mục 4.2 đạt |
| A2 | Viết thẻ từng màn theo mục 3, theo thứ tự cảm giác → ấn tượng → bài học → công trình → bố cục | thẻ màn | đủ 10 mục |
| A3 | Vẽ sơ đồ nhìn từ trên của cả chặng trên một hình, các màn đặt cạnh nhau | một hình sơ đồ | thấy rõ vị trí toà, hướng đổ, thứ tự nổ |
| A4 | Kiểm luật chống lặp (mục 4.4) | danh sách đạt/trượt | không trượt luật nào |
| A5 | Gửi Khai duyệt tài liệu chặng; sửa và gửi lại tới khi Khai đồng ý | tài liệu chặng đã duyệt | Khai đồng ý |

### Giai đoạn B · Từng màn một

| Bước | Làm gì | Đầu ra | Xong khi |
|---|---|---|---|
| B1 | Spec | `city-blast/levels-gd/LV/<slug>/1-GD-SPEC.md`: thẻ đã duyệt + kích thước theo mét, số tầng, vật liệu từng phần, tọa độ từng toà | đủ mục |
| B2a | Research công trình: từ thẻ (cảm giác, bố cục, vật liệu chặng, cấu trúc bài học cần) tìm 3–5 công trình hoặc kiểu kiến trúc nổi tiếng hợp dáng (`levels-gd/LANDMARKS.md` + web); ghi dáng tổng thể, số tầng, mái, chi tiết đặc trưng | bảng tham khảo trong spec, có link nguồn | chỉ lấy cảm hứng: không tên thật, không logo, không dựng y hệt |
| B2b | Ghép vật liệu: mỗi phần toà chọn vật liệu engine trông gần bản gốc nhất, trong lịch mở của chặng; chọn bảng màu | bảng phần toà → vật liệu → màu | mọi phần có vật liệu hợp lệ |
| B2c | Brainstorm trên Figma: đưa mặt bằng, tiêu chí cấu trúc, bảng vật liệu vào Figma; dựng 3 phương án mặt đứng mỗi toà; chấm từng phương án theo tiêu chí (cấu trúc bài học, vật liệu, đồ sộ theo chiều cao, hợp cảm giác của thẻ) và tự chọn phương án điểm cao nhất, không chờ Khai chọn | khung 3 phương án + bảng chấm + lý do chọn | đã chọn một phương án, có lý do |
| B2d | Khung Figma chốt `<slot> · <tên> · design` | mặt đứng đúng tỷ lệ, mặt bằng có tọa độ và mũi tên hướng đổ, bảng vai trò từng toà, bảng "vì sao không thắng một lượt"; ảnh lưu `LV/<slug>/<slug>-fig.png` | `lv.js gate0 <slot>` đạt |
| B3 | Dựng vào game theo đúng kiến trúc trong khung Figma đã chốt. Chưa có khung chốt thì không dựng | bộ dựng trong `src/main/wslv-hero.js`, dữ liệu trong `src/main/wslv.js` (TUNE) | ảnh game khớp khung Figma |
| B4 | Chạy `lv.js check <build> <slot> [--fast]` trước tiên (đủ: kiến trúc + bot 10 casual/3 expert + gate.js + dây chuyền + tester.md dòng `TỔNG: người N · thắng lần đầu W/N · phê P/5`; --fast bỏ bot/gate) (cổng kiến trúc: chiều cao, trùng bố cục, bãi, spec+Figma); exit 1 thì dựng lại, không đo tiếp. Rồi kiểm cổng 1–11 (mục 4.3) trong một lượt bằng máy đo và bot (gate.js, dist.js, physprof) | bảng số đo + ảnh | mọi cổng đạt; trượt một cổng là dựng lại (về B3) |
| B5 | Chỉnh bằng một đòn bẩy mỗi lần (vị trí, chiều cao, TNT, góc mở), đo lại bài vừa trượt | bảng độ lệch so với chuẩn | hết độ lệch |
| B5b | Tester AI (agent đóng vai người chơi mới, chỉ nhìn ảnh và chạm qua `city-blast/graph/play.js`) chơi bản thử: khoảng 5 người (tối thiểu 3), tối đa 10; kết quả ghi `LV/<slug>/tester.md` — thiếu file này thì `lv.js check` trượt; không chạy lại khi đã có số | thắng lần đầu, TNT dùng, tỉ lệ thua sát nút | đúng dải của bậc; trượt thì về B5 |
| B6 | Gửi Khai (mục 5), kèm ảnh `LV/<slug>/check-compare.png` (màn trước · màn này · màn sau · màn 32) | gói báo cáo, số tester AI đặt cạnh số bot | — |
| B7 | Khai chơi bản thử và gõ "duyệt" → báo Lead gộp main | — | Khai duyệt |

Xong màn này mới sang màn sau.

## 3. Thẻ màn: các mục bắt buộc

| Mục | Câu hỏi phải trả lời |
|---|---|
| Cảm giác | Người chơi thấy gì trong lúc chơi màn này? |
| Ấn tượng | Khoảnh khắc wow là gì? |
| Bài học | Kỹ năng nào người chơi mang sang màn sau? (màn nghỉ: ghi "không có") |
| Lần thử đầu thất bại | Thua lần đầu, người chơi nhìn thấy nguyên nhân gì mà không cần chữ? |
| Công trình | Kiến trúc thật nào, đúng vật liệu của chặng? |
| Bố cục | Vị trí nào làm bài học xảy ra? Toà nào làm trục camera (nếu có)? |
| Cơ chế | Chỉ cơ chế đã có trong engine; cơ chế nào cần Khai duyệt? |
| Bom và cách thắng | Đúng cách tốn bao nhiêu quả, sai cách tốn bao nhiêu, tổng TNT là bao nhiêu? |
| Cần kiểm tra | Điều gì trên giấy chưa chắc, đo bằng gì? |
| Tester kiểm thêm | Bài riêng nào chứng minh bài học (đúng cách thì thắng, sai cách thì thua)? |

## 4. Benchmark chuẩn

### 4.1 Bậc độ khó

| Bậc | Thắng ngay lần đầu | TNT dùng khi thắng | TNT tối thiểu |
|---|---|---|---|
| Dễ / Thường (cả màn dạy, màn nghỉ) | 80–90% | 70–80% | 10 (màn 1: 4) |
| Khó | 30–50% | khoảng 90% | 10 |
| Siêu khó / Boss | 25–35% | khoảng 90% | 10 |

- Mức qua màn: 85% toà đổ.
- Thua ở màn Khó trở lên: 50–60% số lần thua là thua sát nút (70–84%), không thua xa (dưới 50%); phần lớn lần thắng là thắng sát nút.
- Màn Dễ/Thường: hiếm thua; phần lớn thắng thoải mái, vài lần thắng sát nút 85–90%.
- TNT (Khai 07/12: "thả bom đủ cho đã cái tay, cục nổ hoành tráng"): màn 1–11 theo chặng (gỗ 10–13); **từ màn 12 trở đi trên 20 quả**. Muốn 20+ quả mà vẫn giữ dải thắng và dải TNT dùng thì làm màn to hơn (thêm toà, toà cao hơn), không chỉ cộng bom.
- Làm màn dễ hơn bằng cách làm lời giải dễ tìm hơn. Màn Khó trở lên không cho dư bom.

### 4.1b Đường cong độ khó (Khai 08/12: phải cân nhắc khi làm mọi màn)

Một màn đạt dải của bậc vẫn có thể sai **vị trí trên đường cong**. Trước khi viết thẻ (A1/B1) và khi báo cáo (B6), đặt màn lên đường cong của cả game.

**Khung chung của hybrid-casual puzzle** (Royal Match, SayGames…): răng cưa theo chu kỳ khoảng 10 màn. Khó dần lên → màn Khó / Siêu khó có nhãn → một màn nghỉ để thở. Nguồn và số tham khảo: `levels-gd/CURVE-1208.md`.

**Chỉ số (metric):**

| Chỉ số | Cách tính | Nguồn số |
|---|---|---|
| **D: độ khó** (chỉ số chính) | D = 100 − % thắng ngay lần đầu | bot thường 10 lượt (`bots.js … 10 casual`) + tester AI ≥ 3 người; có cả hai thì lấy tester AI |
| Số lần chơi TB | ≈ 100 / % thắng lần đầu (50% thắng ≈ 2 lần) | suy từ D |
| % TNT dùng khi thắng | TB các lượt thắng | bot thường |
| Tỉ lệ thua sát | % lượt thua đạt 70–84% | bot thường + tester |
| Sập lớn | lượt thắng có một đợt phá ≥ 50% | `lv.js check` |

**Mục tiêu theo bậc** (RULES §2, không đổi số):

| Bậc | Thắng lần đầu | D | Số lần chơi TB | TNT dùng |
|---|---|---|---|---|
| Dạy / Thường / Nghỉ | 80–90% | 10–20 | 1,1–1,25 | 70–80% |
| Khó | 30–50% | 50–70 | 2–3,3 | ≈ 90% |
| Siêu khó / Boss | 25–35% | 65–75 | 3–4 | ≈ 90% |

**"Khó dần lên" được định nghĩa thế này** (nằm trong dải RULES §2, không đổi dải):
1. **Trong một đoạn giữa hai màn Khó/Boss**, các màn Thường đi lên trong dải 10–20. Màn ngay sau Khó/Boss (màn nghỉ) ở đáy dải: D ≈ 10, thắng ~90%, TNT dùng ~70%. Màn ngay trước Khó/Boss ở đỉnh dải: D ≈ 20, thắng ~80%, TNT dùng ~80%.
2. **D của màn Thường không được tụt quá 5 điểm** so với màn Thường liền trước trong cùng đoạn. Bot 10 lượt có sai số khoảng ±10, nên khi lệch thì đo lại hoặc chạy tester AI trước khi kết luận.
3. **Đỉnh là thua sát, không phải vách.** Màn Khó/Boss có 50–60% số lần thua ở 70–84%, không lần nào dưới 50%. D = 100 (không ai qua) là lỗi, không phải "rất khó".
4. **Qua các chặng, dải thắng giữ nguyên.** Cái tăng là độ phức tạp của lời giải (vật liệu cứng hơn, thứ tự nổ, toà xanh), số TNT (> 20 từ màn 12) và độ đồ sộ, không phải tỉ lệ thua.
5. **Thứ tự và bậc của màn** theo ORDER hiện hành. Không tự dời màn (Khai quyết). Nếu nhịp sai (hai màn Khó liền nhau, đoạn Thường quá dài), ghi vào báo cáo cho Khai.

**Kiểm đường cong:**
- Mỗi màn dựng hoặc sửa xong: đo D, đặt vào biểu đồ đường cong ở trang performance (link cố định trong mục 6). Ghi trong báo cáo D của màn đó, D mục tiêu theo vị trí, và độ lệch.
- Cổng 6 chỉ đạt khi D nằm trong dải của bậc **và** đúng chiều lên của đoạn (luật 1–2 ở trên).
- Mỗi lần có số mới: cập nhật bảng và đường cong ở trang performance, cập nhật danh sách màn chưa đạt trong `levels-gd/CURVE-1208.md`.

### 4.1c Bài học: phải khác nhau giữa các màn (Khai 08/12)

Mỗi màn (trừ màn học 1–5 và màn nghỉ) dạy **một** bài trong danh mục dưới đây, để mỗi lần chơi có cảm giác khác. Chữ hiện khi thua (`ftip`) phải nói đúng bài đó. Danh mục đầy đủ + ví dụ: `levels-gd/LESSONS-6-10.md` §2.

| # | Bài học | Cơ chế có sẵn |
|---|---|---|
| L1 | Ngắm hướng đổ (2 chân một bên) | `stiff-tip` |
| L2 | Quét / đổ chùm (toà nặng đè cả dãy) | toà nặng ngã đè |
| L3 | Phá trước, mở sau (dọn lớp trước, đợt sau mới tới toà sau) | nhiều đợt nổ |
| L4 | Phá trên, gỡ dưới (phần trên nặng rơi đè vỡ phần dưới cứng) | `drop7`, đặt bom tầng trên |
| L5 | Thứ tự nổ (toà nào ngã trước) | nổ theo thứ tự đặt |
| L6 | Dồn bom vào chỗ cứng | sức phá cộng dồn |
| L7 | Lái tránh toà xanh | toà xanh |

- Hai màn liền nhau không cùng bài (trừ màn nghỉ). Một bài mới được dùng lại 2–3 màn (có biến tấu) rồi mới sang bài khác.
- Thẻ màn ghi mã bài (L1–L7) ở mục "Bài học"; `lv.js check` so với màn trước/sau.
- Không thêm cơ chế ngoài danh mục khi Khai chưa duyệt (D-blast-NONEW).

### 4.2 Nhịp chặng

- Không hai màn Khó liền nhau. Sau mỗi màn Khó hoặc Boss là một màn nghỉ.
- Hai màn liền nhau không cùng bài học chính, trừ màn nghỉ.
- Màn nghỉ "phá đã tay" dùng nhiều toà cao (khoảng 9–12 toà), không dùng một công trình đơn hay nhiều nhà nhỏ.
- Vật liệu, chướng ngại và booster mở theo lịch mở khoá đã duyệt; không thêm yếu tố mới khi Khai chưa duyệt (D-blast-NONEW).

### 4.3 Cổng bắt buộc (trượt là dựng lại, không ghi chú cho qua)

| # | Cổng | Mức đạt | Công cụ |
|---|---|---|---|
| 0 | Có spec và khung Figma đã chốt trước khi dựng | có cả hai | `lv.js gate0` |
| 1 | Đứng yên | 0 khối gãy, 0% đổ khi chưa nổ | gate.js (`rest`) |
| 2 | 1 quả bất kỳ | không làm đổ toà mà bài học nói cần nhiều quả | thăm dò 1 quả từng chân |
| 3 | 3 quả đặt tốt nhất, một lần nổ | dưới 50% | gate.js |
| 4 | Một nửa số bom, một lần nổ | dưới 85% | gate.js |
| 5 | Bài riêng của thẻ (sai cách) | không đạt 80% | bot hoặc kịch bản riêng |
| 6 | Bot thường, lần đầu (10 lượt); xác nhận lại bằng tester AI ở B5b | đúng dải thắng lần đầu của bậc **và** đúng chiều lên của đường cong (mục 4.1b) | bots.js casual, tester AI, trang performance |
| 7 | TNT dùng khi thắng | đúng dải của bậc; lời giải ngắn nhất 70–80% số TNT (Dễ/Thường) | dist.js expert + lời giải tay |
| 8 | Bãi vàng | mọi toà và mọi vật nằm trong bãi (D-blast-PAD) | check-pad |
| 9 | Vật lý | mỗi toà ≤ 270 khối, cả màn ≤ 450; hash physprof của các màn không đổi giữ nguyên | physprof.js |
| 9b | Chiều cao | toà chính ≥ mức tối thiểu ở mục 4.4 (giữa dải trở lên), mọi toà phụ ≥ mức phụ | `lv.js check` |
| 10 | Hình ảnh | đặt cạnh ảnh màn 32 không thua: kiến trúc thật, chi tiết gắn trên khối; bố cục không trùng kiểu màn trước / sau | `lv.js check` (ảnh check-compare + so bố cục) |
| 11 | Cảm giác | cảm giác, ấn tượng, bài học của thẻ nhìn thấy được trong ảnh/clip | ảnh + mô tả ngắn |

### 4.4 Toà và bố cục

- Đồ sộ bằng chiều cao, không bằng chiều ngang (nới ngang thì camera lùi xa, toà nhỏ đi).
- Chiều cao (đo bằng `lv.js check`: đỉnh khối kết cấu cao nhất của toà, chưa tính mái chóp / trang trí). Toà chính lấy từ **giữa dải trở lên**, không lấy mép dưới:

| Chặng | Toà cao nhất màn (tối thiểu · dải) | Mọi toà khác (tối thiểu) |
|---|---|---|
| Gỗ (màn 1–10) | ≥ 30 m · 25–40 m | ≥ 12 m |
| Gạch (màn 11–20) | ≥ 45 m · 30–60 m | ≥ 15 m |
| Bê tông trở lên | ≥ 60 m · 40–90 m (mốc trên: tháp màn 32, 82 m) | ≥ 15 m |
| Màn "phá đã tay" (9–12 toà cao) | mỗi toà 15–25 m | — |

- Số khối: mỗi toà ≤ 270, cả màn ≤ 450 (cổng 9). Toà cao nhất màn nên có từ 120 khối trở lên (tối đa 270) để đổ ra nhiều mảnh.
- Mọi toà là kiến trúc thật, cân đối, có đầu tư (D-blast-SIDEARCH); không khối hộp xếp sơ sài.
- Công trình là **toà nhà** (nhà ở, văn phòng, khối phố, toà thị chính…), không cần công trình kỹ thuật lạ như két nước, phễu, cần cẩu (Khai 07/12).
- Bố cục có trật tự (trục, góc vuông, đối xứng, hàng, đường chéo đều); không đặt ngẫu nhiên; không đặt "cho vừa chỗ trống".
- Không toà nào che chân toà khác ở góc camera mở màn; góc mở nhìn vào mặt có lời giải.
- Toà đổ theo hướng bài học muốn phải không quét nhầm toà mà bài học chưa cho phá.
- Luật chống lặp: không dùng lại một hình bố cục cho hai màn liền nhau; bỏ một toà mà bài học không đổi thì toà đó thừa.
- Bãi sạch: không đồ rải rác; vật trang trí thẳng hàng với toà.
- Góc camera chung mọi màn (D-blast-CAM-ONE) do scope Game Feel quyết; bố cục phải nằm gọn trong khung đó.

### 4.5 Luật kỹ thuật của engine

- TNT nổ bán kính 3,8 m, sát thương 260; một quả phá một khối gỗ (`wpost` 30 hp) hay gạch (`bk` 105 hp).
- Chân dùng cho bài học cách nhau từ 5 m (tâm đến tâm); gần hơn thì một quả phá hai chân.
- Một quả đặt giữa tường làm gãy cả hai cột hai bên nếu cột cách nhau dưới khoảng 8,6 m; toà cần 2 quả thì tầng trệt để thoáng (chân), không xây tường kín.
- Luật đế theo bài học: "hai chân cạnh nhau thì đổ" dùng `stiff-tip` với `reach 1.6`; toà cần 2 quả dùng `stiff`; toà 1 quả dùng `weak`.
- Màn dựng lại bỏ `hard7` (cách tính % chỉ theo khối lượng).
- Cột tầng trên phải đứng thẳng trên chân tầng dưới; khối phải đặt khít, không thì lún khi đứng yên.
- Phần nặng cao trên 4 chân đổ chỉ vì mất một chân: làm thân trên nhẹ hoặc đổi lưới chân.
- Bot thường nhắm khối thấp nhất theo tâm; tầng trệt cao (tâm trên khoảng 2,8 m) không được nhắm khi có toà thấp hơn. Giữ tầng trệt toà cần nhắm ở khoảng 5 m trở xuống.
- Nhiều toà nhỏ sát nhau đổ dây chuyền: muốn chặn thì dùng `api.ring` và khe từ 4,6 m; muốn chuỗi thì khe ngắn hơn chiều cao toà.
- Toà nằm sát mép khung hình thì bot (và người) khó chạm: giữ trong khung ở góc mở.
- Mái chóp 4 mặt đã vuông với tường; không xoay 45°.

## 5. Gửi Khai

- Mỗi màn một gói: thẻ màn, bảng tham khảo công trình và vật liệu, ảnh Figma đã chốt, ảnh mở màn, ảnh sau đợt nổ đầu, bảng cổng (số đo từng cổng, đạt/trượt), số tester AI, link bản thử.
- Nói rõ cảm giác, ấn tượng, bài học đã đạt chưa. Cái gì chưa làm hoặc chưa đạt thì nói thẳng.
- Tiếng Việt, ngắn, giọng trung tính (xưng "mình", gọi "bạn").
- Xong việc đáng kể thì gửi tóm tắt cho Lead để ghi trạng thái và quyết định.

## 6. Phạm vi và quyền

- Làm trên nhánh `ws-level`; không push lên main, không force-push. Lên main: báo Lead kèm commit và kết quả cổng; Lead gộp khi Khai gõ "duyệt".
- Một link bản thử cố định (publish lại cùng file), nút chọn màn hiện sẵn.
- Một trang performance cố định (bảng số từng màn + đường cong độ khó): https://claude.ai/artifact/AisBAq7pvehDKVrjob3zbz. Chỉ đo lại màn đã đổi sau lần đo trước (Khai 08/12).
- Không tự đổi thứ tự màn hay quyết định đã chốt.
- Cần Khai: tiền, publish/submit, tài khoản/API key, xoá vĩnh viễn, đổi quyết định đã chốt.
- Ngoài scope (camera, cảm giác chạm, art/UI, kinh tế, release): chuyển scope tương ứng hoặc Lead.
- Repo public: không bí mật, không dữ liệu cá nhân; không dùng tên, ảnh, bố cục của game khác.
