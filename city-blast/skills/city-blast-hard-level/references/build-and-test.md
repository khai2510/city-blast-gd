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

## Luật mới và bot riêng (mẫu H6)

Khi bài học cần luật mới (H6: `load7`):
1. Viết luật trong một IIFE riêng của màn trong `engine.js`, bọc các hàm có sẵn (`damage`, `detonateAll`, `failMember`) và chỉ bật khi `L.<luật>` có trong level.json. Không đổi hành vi màn khác.
2. **Chốt trạng thái lúc bấm BLAST** (trong `detonateAll`), giống `drop7`. Đây là cách làm "đặt hết bom một lượt" tự thua mà không cần gợi ý.
3. Ghi log (`L7().log`) mỗi lần luật kích hoạt, để bot và người kiểm đọc được thứ tự sập.
4. Xuất trạng thái cho tester (`LV7.ld7()` ở H6).
5. Viết bot riêng trong `tester.js` (`P7.pyrT(idx, budget, mode)`): mode đúng phải thắng, mode sai phải thua. Nối vào `run.mjs` bằng cờ trong level.json (`pyrTest: true`) để `keepT` chấm cả hai.
6. Mỗi lần thêm toà phụ, cho bot biết hạ toà đó (H6: bước `s` phá hai cột kề nhau mặt ngoài tường sân), nếu không bot kẹt ở dưới 85% và tưởng màn hỏng.

**Toà phụ làm giảm % của toà chính.** H6: không có tường sân thì phá hết kim tự tháp được 65%; thêm hai tường thì chỉ còn 47%. Thêm toà phụ xong phải chạy lại tester và tính lại ngân sách (H6: 16 → 28 TNT).

**Probe nhanh trước khi chạy tester đầy đủ** (`out/probe6.mjs`, mỗi biểu thức một trang mới, khoảng 10 giây): `P7.pyrT(idx,16,'top')`, `'foot'`. Tester đầy đủ mất 1–4 phút, chạy ở nền.

**Ảnh từng đợt:** chạy bot với ngân sách cắt ngắn (2, 6, 10 TNT) và `SHOT=` để có khung giữa chừng; thêm một khung "đánh sai" để chứng minh đánh sai không ra gì.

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
| Khối `isHard7` (hard7i…) đã đổ nhưng chưa vỡ | % kẹt dưới 85 dù toà đã sập | key vỡ khi chạm đất, hoặc chuyển sàn sang `mdC` thường |
| Sàn `a1lite` / `a1mdC` (chống nổ) nằm trong đống đổ | không dọn được, % kẹt | đổi sang `mdC` sau khi dựng (`plain()` ở H6) |
| Script bot thêm vào cuối `tester.js` (IIFE riêng) | `INF` / `T` của IIFE đầu không thấy | dùng `__blast.lv7.info()`, `__blast.test` trực tiếp |
| zsh `env $cfg` | biến không tách, chạy nhầm cấu hình gốc | dùng bash cho script nhiều biến |

## Trước khi gửi Khai

- Ảnh mở màn, ảnh sau đợt nổ đầu (và mỗi bước của đường đúng nếu là màn chuỗi), bản vẽ Figma, bảng số đo theo mẫu ở `criteria.md`.
- `Hxx-SUMMARY.md` ghi thật cả cái chưa đạt (ví dụ: hình ảnh chưa ngang L32, ngân sách có thể siết sau khi người chơi thử).
- Ghi bài học mới vào `LEARNINGS.md` (ngày, màn, một câu vì sao).
- Đăng link test `CDNLd5gsjLaTaPGT7W4pes`. Không đụng W6863.
  - Dựng trang: `CB_BASE=out/base-main.html node -e "import('./build.mjs').then(m=>…m.buildHtml(levels,true)…)"`. `test=true` làm trang mở thẳng vào màn mới.
  - `base-main.html` = bản chính dựng từ `src/` hôm đó (`node src/tools/build-main.js`).
  - Đăng bằng `publish_files` (file khoảng 7 MB), sau `get_artifact` và `list_files`.
- Chưa thêm vào `release/g7-hard-levels.json` cho đến khi Khai chơi thử và OK; ghi `SYNC.md` cho Agents-Game.
