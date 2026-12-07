# Dựng và kiểm một màn khó

## Dựng trong game

1. **Builder riêng** cho toà chính và từng toà phụ: khối `V5_PARTS.g7…` trong `city-blast/pipeline7/engine.js`. **Không dùng** bộ sinh khối chung `l6Mass`, vì nó chỉ ra hộp xếp chồng.
   - Bộ công cụ:
     - `A1.h.boxSt` / `octSt`: một tầng gồm trụ, sàn, vách, kính;
     - `kq`, `bar`, `ring`, `near`, `rng`: trang trí;
     - `M14.api.mat`, `floors`, `rcDecor` (vết nứt 3 nấc), `tip` (luật nghiêng), `floorIn` (nội thất);
     - `l6KdAdd`: gắn trang trí lên khối.
   - **Khối vật lý** = trụ, sàn, vách, kính, mái nặng.
   - **Trang trí** = mọi thứ còn lại (mái cong, góc vểnh, lan can, đèn, cửa, nội thất), gắn lên khối vật lý nên rơi và vỡ cùng khối.
   - **Mái là khối thật** (tầng áp mái `wwall`). Decor mái nằm sát, trong đường bao của khối chủ.
2. **Tách khối**: mỗi tầng hoặc phần đổ riêng được một nhóm liên kết riêng (`bg`).
3. **Bật cơ chế** hợp bài học trong dữ liệu màn: `drop7`, `layer7`, `cap7`, `hit7`, `dom7`, `keeps`, `core7`.
4. **`Hxx/make-level.mjs` → `level.json`**, gồm:
   - tên, `tier`, `parts`, `tanks`, `keeps`, cơ chế;
   - `tip`: ≤ 9 chữ, nói nguyên tắc, không chỉ chỗ;
   - `tntStart`.

   File release ghi `charges.tnt = tntStart + 1`.
5. Thêm màn vào gói release (`city-blast/release/g7-hard-levels.json`, xem `release/INTEGRATE.md`). Agents-Game ghép vào bản chính qua bước `g7-hard`.

## Kiểm

Tất cả lệnh chạy trong `city-blast/pipeline7/`:

```bash
LEVEL_JSON=../levels-gd/Hxx/level.json perl -e 'alarm 2700; exec @ARGV' node run.mjs > ../levels-gd/Hxx/run-a.log
node curveprobe.mjs ../levels-gd/Hxx/level.json
node wave1probe.mjs ../levels-gd/Hxx/level.json <TNT>
node shotlv.mjs out/index-test.html ../levels-gd/Hxx/shot-open.png
node closeup.mjs <levels.json> <k> "x,y,z,d,yaw,pitch" out.png
node floatcheck.mjs <levels.json>
SHOT=1 node hangcheck.mjs <levels.json> 14
N=5 node packcheck.mjs <html>
```

Lệnh `run.mjs` là tester đầy đủ, in PASS/FAIL; các lệnh còn lại lần lượt cho:
- `curveprobe.mjs`: đường phản ứng;
- `wave1probe.mjs`: một lượt;
- `shotlv.mjs`: ảnh mở màn;
- `closeup.mjs`: soi mái, khe hở;
- `floatcheck.mjs`: decor lơ lửng;
- `hangcheck.mjs`: khối treo sau nổ;
- `packcheck.mjs`: khối chết lúc dựng.

- **Chạy tester trên đúng base sẽ đăng.** `build.mjs` đọc `CB_BASE`. Base của bản chính: `KEEP=<dir> node src/tools/build-main.js /tmp/x.html`, lấy file trung gian ngay trước bước `g7-hard`. H4 và H5 từng PASS trên base cũ và FAIL trên base bản chính.
- **Chỉ một Chrome headless mỗi lúc.** Mac không có `timeout`, dùng perl alarm. Probe lỗi giữa chừng để lại Chrome mồ côi: kiểm `--user-data-dir` rồi kill đúng tiến trình.
- Vật lý không tất định: một bài chạy trước trong cùng trang làm đổi kết quả bài sau. Tái hiện lỗi bằng probe có chạy bài trước (kiểu `PRE=1`).
- Máy ảo Linux: `CHROME=<đường dẫn chromium>`, `CB_LIBS=<thư mục>` (three.js và rapier local), `timeout 2700`.

## Bẫy đã gặp (kiểm trước khi chạy tester)

| Lỗi | Dấu hiệu | Cách tránh |
|---|---|---|
| Tầng trên hở so với sàn dưới (0.42 m) | cả tầng rơi và vỡ lúc dựng | đặt tầng sát mặt sàn; `probe4.mjs` đứng yên 8 giây |
| Mọi cột đều `hrc` | 12 bom vẫn 3% | chỉ trụ góc `hrc`, trụ giữa `rc` |
| `drop7` xét lúc trúng bom | một lượt vẫn thắng 92% | xét trạng thái **lúc bấm BLAST** |
| Thùng thuốc súng ở tầng trệt | bị vùi, không nổ | đặt tầng trên cùng: sàn sụp, thùng rơi mạnh mới nổ |
| Luật nghiêng thiếu chân giữa | toà không bao giờ nghiêng về một mặt | luôn `nx:3, nz:3` |
| Chân giữa trong khe ≤ 2 m | không chạm được từ mọi góc | khe ≥ 2.5 m, `reach4` lấy mẫu sát mặt |
| Domino quá nhạy | mảnh vách bay sang làm 1 bom sập 99% | chỉ tính khi đỉnh còn nguyên, nghiêng theo hàng (\|dx\| > \|dz\|), còn cao > 35%, đã chồm qua mép |
| Nhà cuối dãy nhảy qua quảng trường | chuỗi chạy quá đích | chiều cao < khoảng cách tới dãy kia |
| `hit7` phá nhầm khi mảnh rơi gần | chân đá vỡ vì vụn | ở màn domino đặt `hit7.f = 0` |
| `hit7.armor: 0` | khối thành miễn nhiễm (engine đổi 0 thành 0.97) | muốn TNT vẫn phá: `armor: 0.001`; toà đè và toà bị đè khác key |
| Hai chuỗi cùng kẹp tháp | "nổ một lần" vẫn thắng | chân nhà khởi động là `hrc` (cần nhiều lần nổ) |
| Lõi tầng trên bằng `rc` | nằm trong đống đổ vẫn tính "còn đứng" | key `core7`: bóc 1 nấc mỗi lần nổ, tính đã đổ khi rơi |
| Bom treo giữa không trung khi toà sập | bom lơ lửng | engine đã sửa: bom bám khối được đặt lên, khối vỡ thì bom rơi |
| Khối nặng giấu sau tường / lăn khỏi khung | máy chơi kẹt ở 47–84% | khối nặng trên cao, nhìn thấy, rơi vào trong cảnh |
| Toà nặng trên cột gỗ | cột bị nghiền ở mối nối | giảm khối lượng phía trên |
| Cảnh rộng > 35 m | bom (≥ 34 px) che chân bên cạnh | cảnh ≤ 35 m hoặc chân cách ≥ 3 m |
| Toà cao đổ ngang quét cặp toà phụ | hiệu ứng không mong muốn | đặt cặp phía sau theo đường chéo |
| Mái gỗ rơi nguyên tấm che khối nặng | không chạm được két | mái dùng key vỡ khi chạm đất (`g7roofD`) |
| Không chuyển nhánh trong thư mục repo người khác đang dùng | build đọc nhầm engine | làm trong worktree riêng |

## Trước khi gửi Khai

- Ảnh mở màn, ảnh sau đợt nổ đầu (và mỗi bước của đường đúng nếu là màn chuỗi), bản vẽ Figma, bảng số đo theo mẫu ở `criteria.md`.
- `Hxx-SUMMARY.md` ghi thật cả cái chưa đạt (ví dụ: hình ảnh chưa ngang L32, ngân sách có thể siết sau khi người chơi thử).
- Ghi bài học mới vào `LEARNINGS.md` (ngày, màn, một câu vì sao).
- Đăng link test `CDNLd5gsjLaTaPGT7W4pes`. Không đụng W6863.
