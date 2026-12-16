# Phát triển ý tưởng: từ bài học đến toà nhà

Thứ tự nghĩ là **bài học → cơ chế → công trình → kết cấu → vai các toà → bố cục → khoảnh khắc**. Không bắt đầu bằng "toà đẹp nào", vì toà đẹp mà không dạy gì sẽ thành "nổ chân rồi đổ", cái Khai gọi là nghèo.

## Bước 1. Một câu bài học

Viết đúng một câu: người chơi học được **kỹ năng** gì. Không trùng bài học của màn khác trong gói.

| Màn | Bài học |
|---|---|
| H1 | Làm rơi trước, phá sau |
| H2 | Ngắm hướng đổ để khởi động một chuỗi |
| H3 | Giữ toà xanh: mở đường từng ít một, cho tháp đổ ra xa |
| H4 | Domino: đổ đúng đầu, đúng thứ tự, ra xa toà xanh |
| H5 | Bóc vỏ thấy lõi; lõi phải đục qua nhiều lần nổ |
| (dự kiến H6) | Tổng hợp: kíp nổ giới hạn, toà xanh, khối phải rơi trước |

Nguồn độ khó (ngoài số bom), chọn 1–2 cái làm trục của bài học:
1. **Đọc kết cấu**: khối nào chịu lực, khối nào chỉ để che.
2. **Thứ tự**: cái gì trước, cái gì sau.
3. **Hướng**: đổ về đâu.
4. **Ràng buộc**: toà xanh, số bom mỗi lần nổ.
5. **Thứ tự nổ trong một lần BLAST**: quả đặt trước nổ trước, cách 0,2 giây.
6. **Phản ứng dây chuyền**: nhắm vào chỗ khởi động chuỗi thay vì phá từng toà.

## Bước 2. Cơ chế làm cho bài học thành "luật vật lý"

| Bài học muốn dạy | Cơ chế | Người chơi thấy gì khi làm sai |
|---|---|---|
| Phải làm rơi trước | `drop7` (khối nặng gần như miễn nhiễm TNT khi còn ở chỗ cũ; xét lúc bấm BLAST) | bom lên két trên cao không làm gì |
| Phải nổ nhiều lần | `layer7` / `hrc` (mỗi lần nổ bóc 1 nấc, hư hại giữ lại) | trụ nứt, lộ thép, chưa gãy |
| Phải dùng toà này đè toà kia | `hit7` (TNT không phá; chỉ vỡ khi bị khối nặng đổ đè) | bom lên trụ đá chỉ có bụi |
| Phải ngắm hướng | luật nghiêng `M14.api.tip` (phá 2 chân cạnh nhau thì đổ về phía đó; dùng `nx:3, nz:3`) | tháp đổ sai chỗ, toà đích còn nguyên |
| Phải tránh | toà xanh `keep6` (hư > 5% là thua) | mảnh văng vào bệnh viện |
| Domino | `dom7` (nhà đang nghiêng chồm qua nhà kế thì nhà kế gãy chân phía xa, đổ cùng chiều) | chuỗi chạy sai về phía toà xanh |
| Lõi chịu lực | vỏ mềm + lõi `core7` / `hrc` | phá kính, cột ngoài mãi mà toà vẫn đứng |
| Giới hạn | `cap7` (tối đa n quả mỗi lần nổ) | dùng làm dự phòng: hơi "luật game" |

Cơ chế nền cho mọi màn: **khối rời** (`bg` riêng mỗi phần) để toà sụp từng bậc thay vì đổ ào một lần. Toà chính ≥ 5 tầng phải tách ít nhất hai khối.

## Bước 3. Chọn công trình từ bài học

Hỏi: **kiến trúc thật nào tự nhiên đã có cái kết cấu mà bài học cần?** Khi kiến trúc khớp với bài học, người chơi "đọc" được bài học từ dáng toà mà không cần chữ.

| Bài học | Kết cấu cần | Công trình hợp (cảm hứng, không sao chép) |
|---|---|---|
| Rơi trước, phá sau | nhiều tầng mái nặng chồng lên nhau | chùa nhiều tầng mái (H1 Five Eaves) |
| Ngắm hướng + chuỗi | tháp cao cạnh một toà dài đồ sộ | pháo đài: tháp canh, Đại sảnh, tháp cổng (H2 Watch Keep) |
| Giữ toà xanh, mở đường | toà chính bị các khối khác che chân | nhà hát: sảnh, khán phòng, tháp sân khấu trên một trục (H3 Grand Stage) |
| Domino | một dãy nhà hẹp, cao, khe đều | phố cổ bên kênh (H4 Canal Row) |
| Vỏ và lõi | mặt dựng mỏng, lõi bê tông giữa | tháp văn phòng kính có lõi (H5 Glass Spine) |
| Dỡ từ trên xuống | nhiều bậc, bậc dưới bị bậc trên đè | kim tự tháp bậc có đền trên đỉnh (H6 Sun Steps) |

Nguồn: `levels-gd/LANDMARKS.md` (10 dáng công trình, mỗi dáng ghép với một mẫu độ khó). Trước khi chốt:
- kiểm không trùng landmark đã có trong game (F01 tháp đồng hồ, F02 tháp nghiêng, F04 đĩa bay, F07 tháp đôi, F16 Art Deco, F24 toà bàn là…). H1 từng bỏ tháp đồng hồ vì trùng F01;
- chỉ lấy dáng và vật liệu; tên, tỷ lệ, chi tiết là của mình.

**Chống trùng (bắt buộc từ H6, 13/12).** Trước khi đưa phương án cho Khai:
1. Lập danh sách tên mọi màn đang có trong game, cả easy (E), old (O), hard (H) và landmark F: đọc trường `name` trong `release/g7-*-levels.json`, các `levels-gd/*/1-GD-SPEC.md` đang làm dở, và các landmark F trong `levels-gd/LANDMARKS.md`. Lệnh nhanh:
   ```bash
   python3 -c "import json,glob;[print(f.split('/')[-1],[x['name'] for x in json.load(open(f))]) for f in glob.glob('city-blast/release/g7-*-levels.json')]"
   ```
2. Mỗi phương án: so **loại công trình** (đài thiên văn, tháp nước, tháp đôi…) chứ không chỉ so tên. Cùng loại công trình là trùng, dù khác tên.
3. Chỉ đưa Khai 3 phương án đã qua bước 1–2, mỗi phương án một bài học khác các màn đã có.

Bài học rút ra ở H6: lần đầu đưa "tháp quật đổ sảnh" (trùng H2), rồi "đài thiên văn" (trùng E05 Star Dome) và "tháp nước" (trùng E09 High Cistern), vì chỉ nhớ danh sách thay vì đọc file. Khai phải hỏi lại "hướng toà nhà này đã từng làm rồi". Đọc file trước, đừng đoán.

## Bước 4. Kết cấu theo bài học (chỗ đặt độ khó)

- **Độ khó đặt ở đúng chỗ của bài học, chỗ khác để dễ.** H1: 4 trụ góc sảnh là `hrc`, trụ giữa `rc`; các tầng trên gỗ, mỗi trụ 1 TNT.
- `hrc` (bê tông 3 nấc) **chỉ ở chân, chỉ ở trụ góc**. Đặt khắp chân thì 12 bom chỉ được 3%: "đế dày không nhích".
- Phần trên dùng vật liệu thường để giữ cảm giác đổ.
- Khối nặng (két, bể nước, chuông, chóp) làm "trần": chặn dồn chân vượt 80%. Phần khối nặng ≥ 30% khối lượng thì allFoot khó vượt ngưỡng.
- Khối nặng phải nằm **trên cao hoặc nhìn thấy được**, và rơi vào trong cảnh. Giấu sau tường hay lăn ra khỏi khung hình thì máy chơi (và người) kẹt.
- Quy mô toà chính: 25–45 m, 120–400 khối (chuẩn 04/12 cho tháp: 70–90 m). Hero ≤ 270 khối vật lý, cả màn ≤ 450.

## Bước 5. Vai các toà phụ (chọn 2–4 vai)

| Vai | Làm gì cho bài học | Ví dụ |
|---|---|---|
| Lá chắn | che chân toà chính; phá xong mới tới | H1 cổng tam quan; H3 sảnh và khán phòng |
| Quà | thùng đỏ sau lá chắn: thưởng cho việc đọc đúng thứ tự | H1 3 thùng sau cổng |
| Toà đích | phải đổ toà khác lên mới vỡ; đồ sộ để cú đè đáng xem | H2 Đại sảnh 18 × 11 m |
| Mắt xích | một bước trong chuỗi domino | H4 các nhà phố |
| Toà cứng | khó, có khối nặng tính đến khi vỡ | H1 lầu chuông |
| Toà dễ | gỗ, nhẹ, ở rìa | H1 quán trà |
| Toà xanh | sai hướng là trúng, nhưng không chắn đường đổ đúng | H3, H4 bệnh viện, trường học |
| Bối cảnh bị đè | tạo cảnh wow khi toà chính sập | H5 hai nhà kính |
| Bất ngờ giấu | kho thuốc súng trong sảnh, nhìn ngoài không thấy | H2 |

Toà phụ **không lặp câu đố của toà chính**. H5 v1 cho nhà kính cũng có lõi, nên tốn bom gấp ba mà không dạy thêm gì; đã đổi về nhà kính thường.

## Bước 6. Bố cục có trật tự

- Một trục, xếp theo kiến trúc thật của công trình.
- Cặp toà phụ và toà xanh đối xứng: cùng cỡ, cùng chiều cao, cùng khoảng cách, mép thẳng hàng. Ba cỡ: toà chính 100%, cặp phụ 50–60%, toà thứ ba khoảng 30%.
- Nhịp đều: cùng bề ngang, khe đều, chiều cao đổi đều từng bậc.
- Camera gần chính diện (yaw khoảng 0.08–0.12); toà xanh lộ ra ở góc mở màn.
- **Khoảng cách do vật lý quyết định, rồi mới làm cho đều**:
  - khe giữa các nhà ≥ 2.5 m để chân giữa chạm được;
  - tầm với của 1 TNT là 3.8 m: chân cách nhau < 5 m chết theo cặp;
  - domino: chiều cao nhà > khoảng cách tới nhà kế, nhưng < khoảng cách nhảy qua quảng trường;
  - toà xanh đủ gần để đổ sai là trúng (H3: 3.5 m cạnh tháp 22 m).
- "Đồ sộ" là cao, không phải rộng. Toà rộng làm camera lùi xa, trông nhỏ đi. Cảnh nên ≤ 35 m bề ngang.

## Bước 7. Viết kịch bản khoảnh khắc trước khi dựng

Trong spec, viết hai đoạn trước khi dựng gì:
- **Khoảnh khắc nhận ra** (2–3 điều người chơi tự phát hiện qua thất bại có thông tin).
- **Chuỗi wow** (một lần nổ đúng → các sự kiện nối nhau, đánh số).

Rồi viết **bảng tester**: bài riêng nào chứng minh đúng thì thắng, sai thì thua. Nếu không viết được bài riêng cho bài học, bài học chưa đủ rõ: quay lại Bước 1.

## Mẫu spec (`Hxx/1-GD-SPEC.md`)

```
# Màn N: "<Tên>", <bài học ngắn> (bước 1, GD)
**Bài học:** <một câu>
**Cảm hứng:** <dáng công trình, mục # trong LANDMARKS>. Chỉ lấy cảm hứng.
## Hình khối (trục, kích thước m, số tầng)
| Toà | Vị trí | Kích thước | Kết cấu (vật liệu, cơ chế) | Vai |
## Khoảnh khắc nhận ra (không chữ, không mũi tên)
1. … 2. … 3. …
## Wow
<một lần nổ đúng → chuỗi sự kiện>
## Tester
| Bài | Ngưỡng |   (oneBomb / oneWave / foot + bài riêng: đúng thắng, sai thua) + Bậc
```
