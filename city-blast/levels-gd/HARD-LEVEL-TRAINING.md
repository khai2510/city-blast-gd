# Huấn luyện: làm màn khó City Blast (quy trình và tiêu chuẩn đến 13/12/2026)

Tài liệu này gom lại mọi thứ đã làm và đã chốt về màn khó, từ H1 (20/11) đến nay: cách nghĩ, quy trình từng bước, tiêu chuẩn đạt, và các quyết định của Khai.
- Viết cho Agents-Game và bất kỳ ai làm màn mới.
- Đọc hết trước khi làm. Chi tiết kỹ thuật nằm trong các file nguồn ở mục 8.

---

## 1. Màn khó là gì (tư tưởng)

- **Một màn khó dạy một kỹ năng.** Khó vì phải nghĩ, không phải vì thiếu bom.
- Câu chuyện chung của cả gói: **nổ từ từ, mỗi lần nổ có mục đích.** Mỗi màn thêm một lý do vì sao phải từ từ.
- Mỗi màn phải có:
  - **khoảnh khắc nhận ra**: lần thử đầu thất bại nhưng có thông tin, người chơi tự thấy nguyên nhân mà không cần chữ hay mũi tên;
  - **khoảnh khắc wow**: một lần nổ đúng gây ra chuỗi ≥ 2 sự kiện nối nhau;
  - **cảm giác đổ toà**: toà vẫn phải sập lớn, vỡ thành mảng nhận ra được (đó là cái hay của game);
  - **hình ảnh ngang L32** "Sky Saucer", màn chuẩn để so.
- Không bao giờ được thắng bằng:
  - 1 quả bom;
  - dồn hết bom vào chân;
  - đặt hết bom rồi bấm BLAST một lần.

Các bài học đã dùng (màn mới phải chọn bài khác, hoặc biến thể rõ ràng):

| Màn | Bài học | Công trình |
|---|---|---|
| H1 Five Eaves | làm rơi trước, phá sau | chùa nhiều tầng mái |
| H2 Watch Keep | ngắm hướng đổ, khởi động chuỗi | pháo đài: tháp canh, đại sảnh |
| H3 Grand Stage | giữ toà xanh, mở đường từng ít | nhà hát trên một trục |
| H4 Canal Row | domino theo thứ tự | dãy nhà phố bên kênh |
| H5 Glass Spine | bóc vỏ rồi đục lõi | tháp kính có lõi bê tông |
| H6 Sun Steps | dỡ từ trên xuống | kim tự tháp bậc (đang chờ Khai chơi) |

---

## 2. Ai làm gì

- **Khai** chọn hướng (trong 3 phương án), chơi thử, quyết. Quyết định của Khai về một màn thì giữ nguyên, không tự sửa lại (21/11: H4, H5 giữ bản 20/11).
- **Người làm màn** (Mac, hoặc Agents-Game khi tự làm): spec, Figma, dựng, tester, ảnh, báo cáo, đăng link test.
- **Agents-Game** quyết vị trí màn trong game, ghép vào bản chính và đăng.
- **Bản chính W6863 chỉ đăng khi Khai OK.** Link test chung của màn khó: `CDNLd5gsjLaTaPGT7W4pes`.
- File nào thuộc ai: xem `OWNERS.md`. Cần bên kia làm gì thì ghi `SYNC.md`. `LEARNINGS.md`, `SYNC.md`, `CLAUDE.md` chỉ thêm vào cuối.

---

## 3. Quy trình (mỗi màn một lượt, xong màn nào gửi Khai màn đó)

### Bước 0. Chuẩn bị
- `git pull --rebase`.
- Đọc `city-blast/CLAUDE.md`, `LEARNINGS.md` (hết), và tài liệu này.
- Tra nhanh hàm hay cơ chế: `node city-blast/graph/q.js <từ khoá>`.

### Bước 1. Ý tưởng (trước khi vẽ hay code)
1. **Viết bài học thành một câu.** Ví dụ: "làm rơi trước, phá sau", "dỡ từ trên xuống".
2. **Biến bài học thành luật vật lý** (mục 5): làm sai thì thất bại, và nhìn được vì sao.
3. **Chọn công trình có kết cấu chính là bài học.** Người chơi "đọc" được bài học từ dáng toà.
4. **Chống trùng (bắt buộc):**
   - đọc tên mọi màn đã có trong `release/g7-*-levels.json`, các spec đang làm dở, và `LANDMARKS.md`;
   - so **loại công trình**, không chỉ so tên (đài thiên văn đã có ở E05, tháp nước ở E09, tháp đôi ở Sister Spires);
   - chỉ lấy cảm hứng: không tên thật, logo, chi tiết nhận diện, tỷ lệ chính xác.
5. **Đưa Khai 3 phương án** đã qua bước 4, mỗi phương án gồm: bài học, công trình, khoảnh khắc wow. Khai chọn một.

### Bước 2. Spec (`levels-gd/<mã>/1-GD-SPEC.md`)
- Bài học, cảm hứng, luật, bảng hình khối (kích thước m, số tầng, kết cấu, vai từng phần).
- **Vai từng toà phụ** (2–4 vai): khiên, quà (thùng đỏ), phần khó, phần dễ, toà xanh cần giữ. Không có toà nào chỉ để lấp chỗ.
- Khoảnh khắc nhận ra, khoảnh khắc wow, vì sao không thắng được một lượt.
- Bài test riêng của màn: đường đúng là gì, đường sai là gì.

### Bước 3. Bản vẽ Figma
- Mặt đứng đúng tỷ lệ, bảng vai trò, bảng "vì sao không thắng một lượt", mặt bằng có hướng đổ.
- Chụp lưu `<mã>/<tên>-fig.png`.

### Bước 4. Dựng trong game
- Builder riêng `V5_PARTS.g7…` trong `pipeline7/engine.js`. Không dùng bộ sinh hộp chung.
- **Khối vật lý** = trụ, sàn, vách, kính, mái nặng. **Trang trí** = mọi thứ còn lại, gắn lên khối vật lý nên rơi và vỡ cùng.
- Mỗi phần đổ riêng là một nhóm liên kết riêng (`bg`).
- `make-level.mjs` → `level.json`: tên, tier, parts, cơ chế, `tntStart`, câu báo khi thua.
- Mở màn xem đứng yên 8 giây: không khối nào chết hay xê dịch.

### Bước 5. Kiểm
- Tester đầy đủ `pipeline7/run.mjs` (1–4 phút, chạy ở nền) và bài riêng của màn.
- Chấm bằng mắt: ảnh mở màn, ảnh sau từng đợt nổ của đường đúng, một ảnh đánh sai.
- **Gate trượt thì dựng lại, không ghi chú cho qua** (Khai 04/12: "đợt này rất hời hợt").

### Bước 6. Gửi Khai
- Đăng link test, gửi: ảnh mở màn, ảnh từng đợt, bản vẽ Figma, bảng số đo (mẫu ở mục 7).
- Viết `<mã>-SUMMARY.md`, ghi thật cả cái chưa đạt. Ghi bài học mới vào `LEARNINGS.md`.
- **Khai chơi là vòng cuối.** Ngân sách TNT chỉnh sau vòng này. Chỉ thêm vào `release/g7-hard-levels.json` khi Khai OK.

---

## 4. Tiêu chuẩn đạt

Thiếu một mục là trượt.

### 4.1 Chống ăn gian (tester)

| Bài | Người chơi giả lập | Ngưỡng |
|---|---|---|
| `oneBomb` | thử 18–20 vị trí, giữ quả tốt nhất | < 70% |
| `lazy` | 4 TNT ở chân toà chính | thua |
| `allFoot` | toàn bộ TNT ở chân mọi toà, nổ một lần | < 80% |
| `footOnly` | chỉ đánh tầng sát đất, nhiều đợt | < 80% |
| `oneWave` | hết TNT trong một lần BLAST | < 80% |
| 3 TNT tốt nhất, một lần nổ | mọi cặp chân trong 5.5 m + 1 quả, và 30 kế hoạch ngẫu nhiên | < 50% |
| Một nửa ngân sách | 30 kế hoạch | < 85% |

Ở màn có toà xanh: "< 80%, hoặc toà xanh hư > 5%".
Bom chỉ được đặt vào khối ngón tay chạm được từ 1 trong 4 góc xoay camera (`reach4`).

### 4.2 Bài riêng chứng minh bài học
**Đúng cách thì thắng, sai cách thì thua.**

| Kiểu bài học | Bài riêng |
|---|---|
| Ngắm hướng đổ | đổ đúng hướng thắng; 3 hướng còn lại < 80% |
| Giữ toà xanh | đường đúng thắng, toà xanh hư ≤ 5%; đổ về toà xanh thì thua |
| Domino | thứ tự đúng thắng; bắt đầu sai đầu dãy thì thua |
| Vỏ và lõi | bóc vỏ rồi đục lõi thì thắng; chỉ phá vỏ thì thua |
| Dỡ từ trên xuống | từ trên xuống thắng; từ chân lên thua |

Bot "mù" (`fair`) thua ở màn có bài riêng là bình thường. Nếu nó thắng thì ghi rõ: màn khó nhưng công bằng.

### 4.3 Ngân sách và nhịp (STANDARD-1204, Khai 04/12)

| Tier | Người chơi thắng lần đầu | TNT dùng khi thắng | TNT tối thiểu | Số đợt nổ |
|---|---|---|---|---|
| Hard | 30–50% | khoảng 90% | 10 | ≥ 3 |
| Super Hard / Boss | 25–35% | khoảng 90% | 10 | ≥ 3 (thường 5–12) |

- Đường đúng của bot thắng và **dư ≥ 1 TNT**. Bot dọn dẹp tốn bom hơn người.
- **Đường phản ứng tăng dần**: 1, 2, 3, 4, 6, 8, 12 bom ở chân thì nhích đều, không nhảy quá 40 điểm giữa hai mức liền nhau.
  - Kiểu "vách đứng" (1–4 bom gần 0%, rồi vọt 40–60%) là cái Khai chê nhất: "đế dày, bom không nhích".
  - Ngoại lệ: màn dạy luật nghiêng, khi cú nhảy chính là bài học. Phải ghi rõ để Khai quyết.
- **Cảm giác gần thua**: 50–60% lần thua là thua sát (70–84%); không có lần thua xa (< 50%).
- Bot dao động giữa các seed: chạy hai lần trước khi chốt ngân sách.
- Không hai màn Hard liền nhau; sau mỗi màn Hard hay Boss có một màn nghỉ (việc của Agents-Game khi xếp vị trí).

### 4.4 Hình ảnh và bố cục (chấm bằng mắt, đặt cạnh L32)
- **Toà chính đồ sộ, là kiến trúc thật**: tầng, cột, kính, chi tiết, nội thất; không phải hộp xếp chồng. Tháp 70–90 m; toà chính khoảng 150–430 khối.
- **Toà phụ**: cặp toà phụ cao 50–60% toà chính, toà thứ ba khoảng 30%. Mỗi toà một vai và cũng là kiến trúc thật.
- **Bố cục có trật tự**: một trục, đối xứng, mép thẳng hàng, nhịp đều. Không đặt "cho vừa chỗ trống". Mọi thứ nằm trong bãi vàng.
  - Toà chính ở giữa. Cặp toà phụ đối xứng phía sau theo đường chéo (để toà chính đổ ngang không quét trúng). Toà thứ ba trên trục.
  - Không xếp hàng dọc theo hướng camera (toà trước che chân toà sau). Bậc so le.
  - Đồ sộ là cao, không phải rộng: toà rộng làm camera lùi xa, trông nhỏ đi.
- **Đọc được từ góc mở màn**: chỗ của bài học (chân cần đánh, lõi, toà đích) nằm ở mặt camera nhìn vào, to ít nhất bằng đầu ngón tay trên màn hình 393 px.
- Sau khi toà chính sập, phần còn lại phải dễ đọc; người giỏi dọn mỗi toà phụ tốn tối đa 1–2 TNT.
- Decor không lơ lửng; mái là khối thật.
- Giới hạn vật lý: toà chính ≤ 270 khối, cả màn ≤ 450.

### 4.5 Khoảnh khắc (chấm bằng ảnh từng đợt)
- Ít nhất một chuỗi phản ứng (ví dụ H2: tháp đè sảnh, sảnh sụp lan, kho thuốc súng nổ, tháp cổng đổ).
- Ít nhất một thất bại có thông tin: bom vào đá chỉ ra bụi; trụ nứt mà chưa gãy; đổ sai hướng và toà đích còn nguyên.

### 4.6 Luật cứng
- **Không gợi ý**: không mũi tên, không câu nhắc lúc mở màn, không toast chỉ chỗ. Chỉ có câu báo khi thua: ≤ 9 chữ, nói nguyên tắc ("Take it apart from the top.").
- Không sao chép công trình thật; không trùng loại công trình đã có trong game.
- Không chạy 2 Chrome headless cùng lúc. Không force-push. Không sửa file của bên kia.

---

## 5. Hộp công cụ cơ chế (luật vật lý đã có)

| Cơ chế | Làm gì | Dùng ở |
|---|---|---|
| `tip` | hai chân cạnh nhau gãy thì toà đổ về phía đó | H2, toà phụ |
| `ring` | hai cột kề nhau trên vòng gãy thì tầng sụp tại chỗ (không domino sang bên) | toà nhỏ cạnh nhau |
| `drop7` | khối nặng không ăn TNT cho đến khi rơi; trạng thái chốt lúc bấm BLAST | H1, mái đền H6 |
| `layer7` | phải bóc lớp ngoài trước | H5 |
| `hit7` | khối chỉ vỡ khi bị va; `drums`: thùng đỏ bị khối > 2 t đè thì nổ | H2, H6 |
| `dom7` | domino theo thứ tự | H4 |
| `keeps` | toà xanh phải giữ | H3 |
| `core7` / `hard7` | lõi cứng; `hard7` tính điểm theo khối cứng còn đứng | H5 |
| `load7` | bậc không ăn TNT khi bậc trên còn đứng | H6 |

**Mẹo chắc nhất để "một lượt" không thắng:** luật mới chốt trạng thái lúc bấm BLAST. Một lần nổ chỉ mở được một bước.

Khi cần luật mới:
- viết trong khối riêng của màn, bật bằng cờ trong `level.json`, không đổi hành vi màn khác;
- ghi log mỗi lần luật kích hoạt;
- viết bot riêng trong `tester.js` (đường đúng thắng, đường sai thua);
- mỗi lần thêm toà phụ, dạy bot cách hạ toà đó.

---

## 6. Lỗi hay gặp (đọc trước khi dựng)

| Lỗi | Hậu quả | Cách tránh |
|---|---|---|
| Hai chân cách nhau < 5 m | 1 TNT (tầm 3.8 m) giết cả cặp | chân của bài học cách ≥ 5 m |
| Khối nặng giấu sau tường, hoặc lăn khỏi khung | bot kẹt ở 47–84% | khối nặng ở trên cao, nhìn thấy, rơi vào trong cảnh |
| Khối cứng đã đổ nhưng chưa vỡ, sàn chống nổ trong đống đổ | % kẹt dưới 85 dù toà đã sập | key vỡ khi chạm đất; sàn đổi về `mdC` thường |
| Toà phụ chiếm nhiều khối lượng | % của toà chính tụt (H6: từ 65 xuống 47) | chạy lại tester, tính lại ngân sách |
| Toà cao đổ ngang | quét cặp toà phụ | cặp đặt phía sau theo đường chéo |
| Nhiều toà nhỏ cạnh nhau | domino ngoài ý muốn | luật `ring`, khoảng cách 4.6 m |
| `level.json` cũ còn `"*":"weak"` | mất một chân là đổ | bài "hai chân cạnh nhau" dùng `stiff-tip` |
| Đề xuất công trình theo trí nhớ | trùng màn đã có, Khai phải hỏi lại | đọc file danh sách trước |
| Ghi chú cho qua thay vì dựng lại | Khai: "rất hời hợt" | gate trượt là dựng lại |

---

## 7. Bảng báo cáo mẫu (cuối `<mã>-SUMMARY.md`)

| Bài | Kết quả | Ngưỡng | Đạt? |
|---|---|---|---|
| 1 bom tốt nhất | | < 70% | |
| Dồn chân / chỉ chân | | < 80% | |
| Một lượt | | < 80% | |
| 3 TNT tốt nhất / nửa ngân sách | | < 50% / < 85% | |
| Đúng cách | %, toà xanh %, TNT dùng/có, số đợt | thắng, dư ≥ 1 | |
| Sai cách (từng kiểu) | | thua | |
| Bot mù | | thua (hoặc ghi lý do) | |
| Đường phản ứng | 1/2/3/4/6/8/12 | không nhảy > 40 | |
| Hình ảnh | ảnh mở màn + từng đợt, đặt cạnh L32 | | |
| Chưa đạt | ghi thật | | |

---

## 8. Nguồn chi tiết

- Skill đầy đủ (cách nghĩ, cách dựng, tiêu chí, 6 màn mẫu): `city-blast/skills/city-blast-hard-level/`.
- Quy trình bốn bước và cơ chế: `levels-gd/LEVEL-PROCESS.md`.
- Chuẩn tier và phương pháp L32: `levels-gd/STANDARD-1204.md`, `levels-gd/HERO-PROCESS.md`, `levels-gd/BENCHMARK-L32.md`.
- Ví dụ từng màn: `levels-gd/L01`–`L06` (spec, make-level, summary).
- Bài học tích luỹ: `LEARNINGS.md`.
