# City Blast: bài học khi làm màn khó (cập nhật 20/11)

File này là **bộ nhớ chung** của mọi máy và mọi agent làm màn City Blast:
- **Đọc hết trước khi làm.**
- Xong việc thì **ghi thêm** bài học mới vào cuối mục liên quan (ngày, màn, một câu vì sao).
- Chi tiết quy trình nằm ở `levels-gd/LEVEL-PROCESS.md`. Cơ chế độ khó nằm ở `levels-gd/DIFFICULTY-MECHANICS.md`.

## 1. Mục tiêu của Khai cho màn khó

- Không thắng được bằng: **1 quả bom**; **dồn hết bom ở chân**; **đặt hết bom rồi bấm BLAST một lần**.
- Mỗi màn dạy **một kỹ năng khác nhau**. Câu chuyện chung: **nổ từ từ, mỗi lần nổ có mục đích**.
- Chất lượng ngang L32 "Sky Saucer": công trình có dáng, chi tiết, nội thất, phá vỏ thì thấy bên trong.
- **Không gợi ý**: không mũi tên, không câu nhắc lúc mở màn, không toast. Chỉ có câu báo khi thua: ≤ 9 chữ, nói nguyên tắc, không chỉ chỗ.
- **Toà phụ đồ sộ** (10–25 m, có chi tiết), không phải mấy khối nhỏ.
- Mỗi màn có ít nhất **một chuỗi phản ứng (wow)** và **một khoảnh khắc nhận ra**.
- **Bố cục có trật tự** (góp ý Màn 3):
  - xếp theo kiến trúc thật của công trình (nhà hát: sảnh, khán phòng, tháp trên một trục);
  - toà phụ và toà xanh đối xứng hoặc thẳng hàng: cùng cỡ, khoảng cách bằng nhau, mép thẳng với tường toà chính;
  - camera gần chính diện;
  - không bao giờ đặt "cho vừa chỗ trống".
- Công trình: **lấy cảm hứng, không sao chép** (`levels-gd/LANDMARKS.md`). Không trùng các landmark đã có trong game.

## 1b. Toà phụ và bố cục: luật cụ thể (rút ra từ H2–H5, góp ý Khai 20/11)

**Chất lượng toà phụ**
- Toà phụ **cùng chuẩn với toà chính**: builder riêng, kết cấu thật (cột, sàn, vách), mái thật, cửa và đèn, có **nội thất** để phá vỏ thì có cái để thấy (H3: màn nhung đỏ, ghế, đèn chùm; H2: bàn ghế trong Đại sảnh). Không dùng hộp xếp chồng.
- **Mỗi toà phụ một vai**: đích của chuỗi (H2 Đại sảnh), lá chắn che chân an toàn (H3 sảnh và khán phòng), mắt xích domino (H4 dãy nhà), bối cảnh bị chuỗi đè (H5 nhà kính). Không có toà nào chỉ để lấp chỗ.
- **Toà phụ không lặp câu đố của toà chính.** H5 v1: hai nhà kính cũng có lõi giấu trong bệ, nên tốn bom gấp ba mà không dạy thêm gì. Đã đổi thành nhà kính thường, dễ phá.
- Mái và đầu hồi phải là **khối thật**; decor nằm sát, trong đường bao của khối nó gắn vào (xem mục 5 "mái lơ lửng").

**Bố cục**
- **Một trục**, xếp theo kiến trúc thật: nhà hát thì sảnh, khán phòng, tháp sân khấu; tháp kính thì bệ đến thân rồi vương miện; dãy phố thì tháp ở giữa quảng trường.
- **Đối xứng qua trục**: toà xanh và toà phụ thành cặp **cùng cỡ, cùng chiều cao, cùng khoảng cách** (H3: bệnh viện và trường học hai bên tháp, cùng 4 tầng, cách 3.5 m; H4: trường học và bệnh viện hai đầu; H5: hai nhà kính giống hệt nhau).
- **Mép thẳng hàng**: mặt tiền một dãy thẳng một hàng; mép trước toà xanh thẳng với tường sau khán phòng (H3).
- **Nhịp đều**: cùng bề ngang, khe đều. Chiều cao đổi đều từng bậc (H4: 5, 4, 3 tầng về phía tháp; mỗi nhà khác nhà bên một tầng).
- **Camera gần chính diện** (`yaw` khoảng 0.08–0.12) để thấy trục. Toà xanh phải **lộ ra ở góc mở màn**: thu hẹp toà chính (H3: sảnh 16 m thay vì 22 m) hoặc đặt toà xanh ra ngoài bề ngang toà chính.

**Khoảng cách do vật lý quyết định, rồi mới làm đều**
- **Khe giữa các nhà ≥ 2.5 m** để chân giữa chạm được (khe 1–2 m: chân giữa bị chân góc che từ mọi góc).
- **Domino**: chiều cao nhà > khoảng cách tới nhà kế (để chạm), nhưng < khoảng cách nhảy qua quảng trường (để chuỗi dừng đúng chỗ). H4: nhà 14 m, khe tới tháp 4 m, qua quảng trường 13 m.
- **Toà xanh**: đủ gần để đổ sai hướng là trúng (H3: 3.5 m cạnh tháp 22 m), nhưng không đứng chắn đường đổ đúng.
- **Chân an toàn**: phải bị che từ **cả 4 góc xoay camera**, không chỉ góc mở màn. Lấp khe nhìn trộm bằng cách cho mép toà khác thẳng hàng (H3: dịch toà xanh lên thẳng tường sau khán phòng).

**Kiểm bằng mắt trước khi chạy tester**: `shotlv.mjs` (ảnh mở màn), `closeup.mjs` (cận cảnh mái, khe hở), bản vẽ Figma có ghi "1 m = N px".

## 2. Quy trình 4 bước (mỗi màn một lượt, xong màn nào gửi Khai màn đó)

1. **GD spec** (`Lxx/1-GD-SPEC.md`): bài học, hình khối, vật liệu, vai từng toà, khoảnh khắc nhận ra, wow, bảng tester.
2. **Figma** (file "City Blast — Level Designs", `lPChMUu7HoLizIXGtMa5uj`): mặt bằng, mặt đứng, khung "How it plays". Mũi tên chỉ có trên bản vẽ, không có trong game.
3. **Builder** (`pipeline7/engine.js`, mỗi màn một khối `V5_PARTS.g7…`) và `Lxx/make-level.mjs` sinh ra `level.json`.
4. **Tester**: lệnh `LEVEL_JSON=../levels-gd/Lxx/level.json node run.mjs`. Đạt hết thì ghép gói, lên link test, gửi ảnh, viết `Lxx-SUMMARY.md`.

## 3. Tester: đo gì, khi nào là đạt

| Bài | Ngưỡng đạt |
|---|---|
| oneBomb (quả tốt nhất) | < 70% |
| allFoot (toàn bộ bom ở chân, 1 lần) / footOnly (6 quả mỗi đợt, chỉ chân) / oneWave (hết bom, 1 lần) | < 80%, **hoặc** làm hư toà xanh > 5% |
| Bài riêng của màn (aim / keepRoutes / seqRoutes) | đường đúng thắng, đường sai thua |
| Bom dư của đường đúng | N ≥ 2, H/SH ≥ 1 |

- **`reach4`**: chỉ đặt bom vào khối mà ngón tay chạm được từ 1 trong 4 góc camera (vuốt xoay 90°). Một khối tính là chạm được nếu tâm **hoặc** một điểm sát mặt khối là thứ đầu tiên dưới ngón tay. Chỉ xét tâm thì quá khắt khe: chân giữa nằm giữa hai vách luôn bị coi là "không chạm được".
- Máy chơi "mù" (`fair`) không biết toà xanh hay hướng đổ. Ở màn có bài riêng, nó thua là đúng.
- Máy dọn dẹp tốn bom hơn người, nên khi đo "bom dư" phải nhớ điều này.

## 4. Cơ chế trong `engine.js` (bật bằng trường của level)

| Trường | Tác dụng | Màn |
|---|---|---|
| `drop7 {keys}` | khối phải **rơi trước** rồi mới phá được (xét lúc bấm BLAST) | 1 |
| `layer7 {keys, n}` | mỗi lần nổ chỉ bóc **1 nấc**; hrc cần 3 lần nổ. Đặt thêm bom trong cùng một lần nổ không bóc thêm nấc nào | 2, 4 |
| `cap7` | tối đa n quả mỗi lần nổ | |
| `hit7 {keys, armor, f, reach, fuel, drums}` | TNT không phá được, chỉ vỡ khi **bị toà khác đổ đè**; thùng thuốc súng bị đè thì nổ | 2 |
| `keeps:[keep6]` + `keep` | toà xanh (bệnh viện, trường): hư > 5% là thua | 3, 4 |
| `dom7 {parts}` | **domino**: nhà đang nghiêng (đỉnh lệch > 1.5 m theo hàng, còn cao > 35%) chồm qua nhà kế bên thì nhà đó gãy chân phía xa và đổ cùng chiều | 4 |
| `keepRoutes` / `seqRoutes` | bài riêng của tester: chuỗi bước (dỡ phần che, nghiêng phần nào, về hướng nào) | 3 / 4 |
| tip rule (`M14.api.tip`) | phá 2 chân cạnh nhau thì toà đổ về phía đó | mọi màn |

Đã sửa thêm: **bom bám theo khối** nó được đặt lên khi toà sập; khối vỡ thì bom rơi xuống đất. **Bỏ vòng đỏ** quanh bom.

## 5. Lỗi đã gặp và cách tránh (đọc kỹ)

- **Tầng trên lơ lửng 0.42 m** (`y += t`) làm cột chết ngay lúc dựng. Tầng phải đặt sát mặt sàn.
- **Đường cong phẳng** (12 bom vẫn 3%): mọi cột đều hrc. Cột giữa dùng `rc`, chỉ cột góc dùng hrc.
- **drop7 v1 vẫn thắng trong 1 lần nổ**: khối rơi giữa loạt nổ. Phải xét trạng thái **lúc bấm BLAST**.
- **Thùng thuốc súng không nổ**: đặt ở tầng trệt thì bị vùi. Đặt ở tầng trên cùng thì sàn sụp, thùng rơi mạnh và nổ.
- **Tip rule chia 8 hướng** (góc, giữa, góc trên mỗi mặt). Nếu một mặt chỉ có 2 chân góc thì toà **không bao giờ nghiêng** về mặt đó. Luôn dùng `nx:3, nz:3`.
- **Chân giữa nằm trong khe hẹp** (≤ 2 m) bị chân góc phía trước che đúng một đường nhìn. Dùng khe ≥ 2.5 m và `reach4` có lấy mẫu điểm sát mặt.
- **Toà xanh bị toà khác che** ở góc camera mở màn: thu hẹp toà chính hoặc đặt toà xanh lộ ra hai bên.
- **Domino quá nhạy**: mảnh vách bay sang cũng kích hoạt chuỗi, 1 bom làm sập 99%. Chỉ tính khi **đỉnh nhà còn nguyên** nghiêng **theo hàng** (|dx| > |dz|), còn cao > 35% chiều cao ban đầu, và đã chồm qua mép nhà kế bên.
- **Tháp đổ ra trước trôi sang ngang** kích hoạt dãy bên cạnh: thêm điều kiện |dx| > |dz|.
- **Nhà cuối dãy nhảy qua quảng trường**: chiều cao nhà phải nhỏ hơn khoảng cách tới dãy bên kia, nhưng lớn hơn khoảng cách tới tháp giữa.
- **hit7 phá nhầm chân đá** khi mảnh vỡ rơi gần. Ở màn domino đặt `hit7.f = 0`.
- **Kẽ hở "nổ một lần"**: hai chuỗi cùng đổ vào một lúc kẹp tháp đứng yên mà vẫn thắng. Chân nhà khởi động phải là hrc (cần nhiều lần nổ).
- **Bộ test treo**: không có lệnh `timeout` trên Mac. Dùng `perl -e 'alarm 2700; exec @ARGV' node run.mjs`. **Không chạy 2 Chrome headless song song**: chậm và dễ treo.
- **Đồng bộ (20/11):** máy ảo đã sửa `cdp.mjs`, còn Mac lại copy từ thư mục cũ sang repo nên suýt ghi đè sửa đổi đó. Từ nay **làm thẳng trong repo** (Mac: `~/Desktop/games/blast/{levels-gd,pipeline7}` là symlink vào repo) và **`git pull --rebase` trước mỗi lần push**. Tester trên Linux: `CHROME=<đường dẫn chromium>` (máy ảo: `/opt/pw-browsers/chromium-1243/chrome-linux64/chrome`).
- **Máy ảo Linux không tải được three.js và rapier (20/11, E01):** proxy chặn cdnjs và jsdelivr, nên trang game không có `__blast`. Sửa trong `cdp.mjs`: đặt `CB_LIBS=<thư mục>` có `three-r128.min.js` và `rapier3d-compat-0.19.3.mjs`, cdp sẽ chặn hai request CDN và trả file local (DevTools `Fetch`). Không đặt `CB_LIBS` thì chạy như cũ (Mac). Trên máy ảo dùng `timeout 2700` thay cho perl alarm.
- **Sàn hero chống nổ (`a1mdC`, do `boxSt` tự đổi `mdC`) nằm trong đống đổ nát thì không bom nào phá được** (E01 lượt A: máy chơi kẹt ở 82–84% dù có 40 TNT, vì sàn nằm cao hơn 1.5 m vẫn bị tính một nửa). Màn dễ: đổi sàn về `mdC` thường và bật `drop7 {keys:['mdC']}`. Sàn còn đứng thì miễn nhiễm TNT, nên bom vào mặt tiền chỉ được 2%; sàn đã rơi thì 1 TNT là vỡ.
- **Chân còn đứng bị đống đổ nát che** thì không chạm được từ góc mở màn, nhưng vẫn bị tính đủ khối lượng. Máy chơi không bao giờ nhắm tới chúng (pha "heap" chỉ nhắm khối đã đổ). Giữ chân nhẹ (E01: trụ 1.05 m) để chân sót lại không giữ % ở dưới ngưỡng.
- **Mái lơ lửng (Khai 20/11, Màn 4):**
  - Lỗi: mái dốc và đầu hồi cao hơn 3 m chỉ là decor gắn vào sàn trên cùng nên trông hở ngay lúc mở màn, và nhô ra không trung khi nhà đổ.
  - Luật mới: **mái là một khối thật** (tầng áp mái, `wwall`), còn decor mái phải **nằm sát, trong đường bao của khối nó gắn vào**. Không để decor lớn chìa ra khỏi khối chủ.
  - Kiểm bằng `pipeline7/closeup.mjs` (camera cận cảnh) và `floatcheck.mjs` (khe hở tĩnh). Dùng `hangcheck.mjs` để tìm khối còn treo trên cao sau khi nổ.
- **Lõi nhiều tầng (Màn 5):** trụ lõi tầng trên mà dùng `rc` (khối cứng) thì nằm trong đống đổ nát vẫn bị tính là "còn đứng", nên không thắng nổi. Còn dùng bê tông thường thì 1 lần nổ cắt ngang thân tháp là xong. Giải pháp là key `core7`: bóc 1 nấc mỗi lần nổ (layer7) nhưng tính là đã đổ khi rơi xuống.
- `T.chargeHosts` không tồn tại; dùng `__blast.chargeHosts()`, `__blast.members()`, `__blast.test.pickAt(x, y)`.
- **Thư mục repo dùng chung (20/11, gói dễ):** máy ảo có nhiều agent cùng làm trong `/home/user/city-blast-gd` (agent tích hợp bản chính để sửa dở trong `src/` và build đọc thẳng `city-blast/pipeline7/engine.js` trong thư mục đó). **Không checkout nhánh khác trong thư mục chung.** Làm màn trong worktree riêng: `git worktree add <thư mục> level/<nhánh>`.
- **`hit7.armor: 0` không có nghĩa là "TNT phá bình thường"** (E02/E06): engine viết `L.hit7.armor || 0.97`, nên 0 bị đổi thành 0.97 và khối hit7 miễn nhiễm TNT. Muốn khối vừa bị toà đổ đè phá, vừa bị TNT phá: đặt `armor: 0.001`. Lưu ý thêm: khối đang rơi mà có key nằm trong `hit7.keys` thì không tính là "vật đè", nên toà đổ và toà bị đè phải khác key (E06: gạch ống khói dùng key riêng `g7bk` / `g7bkw`).
- **Khối nặng (hard7v) giấu trong toà còn đứng làm máy chơi kẹt** (E06 lượt đầu: nồi hơi đặt trong nhà lò). Máy chơi đánh "chân" là khối thấp nhất, tức là nồi hơi nằm sau tường, nên không chạm được và kẹt ở 47–50% với 40 TNT. Khối nặng phải đặt trên cao hoặc nhìn thấy được (két nước trên mái).
- **Cảnh rộng quá ~35 m thì chân nhỏ trên màn hình** (E06 hai ống khói, 42 m): quả bom (sprite ≥ 34 px) che luôn chân bên cạnh, lần chạm sau chọn trúng quả bom chứ không đặt quả mới. Người chơi thật cũng bị vậy. Giữ cảnh ≤ 35 m hoặc chân cách nhau ≥ 3 m.
- **Mái gỗ nhẹ rơi xuống còn nguyên tấm che mất khối nặng** (E03 lượt D: máy chơi còn 11 TNT mà không chạm được két nước nằm dưới tấm mái). Mái kho xe điện dùng key `g7roofD` (vỡ khi chạm đất, `shatter` 3.5).
- **allFoot trúng cả khối nặng đang rơi** (E03): bom trong một lần nổ nổ cách nhau 0,2 giây, nên với 17+ quả, mấy quả cuối trúng két nước vừa rơi xuống chân và làm vỡ nó. Cách giữ allFoot < 80%: phần khối nặng ≥ 30% khối lượng, ngân sách sát.
- **Probe lỗi giữa chừng để lại Chrome mồ côi** (20/11, `curveprobe.mjs` gặp exception trước `proc.kill()`): vòng chờ "chỉ một Chrome" của mọi agent kẹt theo. Thấy Chrome chạy lâu mà không có node nào của mình thì kiểm `--user-data-dir` rồi kill đúng tiến trình đó.
- **Khối nặng rơi ra ngoài khung hình thì máy chơi kẹt** (E04: nắp đá nặng trên nhà cân ở mép cảnh lăn ra ngoài, máy chơi dừng ở 83–84% còn 26 TNT). Khối nặng phải nằm ở giữa cảnh hoặc rơi vào trong.
- **Màn dạy luật nghiêng không đạt được "không nhảy quá 40 điểm"** (E02): 1 bom ở chân thì 1%, 2 bom cạnh nhau thì cả tháp đổ (56%). Cú nhảy đó chính là bài học. Muốn đạt thì phải thêm rất nhiều khối nặng (+8 TNT dọn dẹp). Chờ Khai quyết.
- **Old polish (22/11, Agents-Game): tutorial and early levels.** (1) A rebuilt level REPLACES its old level in place (`release/g7-old-levels.json`, `LV7O.isO`, `?oldlv=1` = the old one): the slot, save, seed, intro card and L1 / L2 hand stay, because they key on the old level's index; the hand and the material spotlight read `L.sol`, so every rebuild carries one. (2) Normal levels open front-on (`sflay.js` S6): only the front row of legs can be tapped before the rotate lesson, so a main building always falls TOWARDS the camera; its chain target ("landing") stands in front on the axis. (3) A squat hero (height < ~3× its base) does not fall over: the near piers go, it drops the storey height and sits (O02 / O03 / O10 run A). Slender heroes (≥ 3.5×) and the BASE `shove` (2.5 m/s, an existing option) lay it down across a landing 4 m in front, low enough (≤ 4 m) that the legs stay in view. (4) `boxSt` / `octSt` decks come out as A1's blast-proof hero floors (mdC → a1mdC): the g7o builders turn them back to plain floors after building (E01 lesson). (5) The fair bot spends up to 3 TNT a building a blast, so a 4-building scene needs ~12 TNT for the bot; at the tutorial budget (5, D-blast-K2) it only wins if the main building's fall takes the others (O01), and with 2 buildings the base score's height term makes one bomb win (oneBomb 88–100 %). (6) Before the dark card (slot 17) there is no heavy piece that counts until broken, so "all TNT at the foot" wins on every early level (allFoot 88–100 %): reported, not enforced, until 17 (OLD-POLISH.md).
- **/dev/shm fills up with headless profiles (22/11, Agents-Game):** `pipeline7/cdp.mjs` makes a `cb-headless-*` profile per launch in TMPDIR and never deletes it; with TMPDIR=/dev/shm, 182 of them held 7.1 GB of the shared memory and the kernel started killing processes. Clean the ones no running Chrome uses (`ps -eo args | grep user-data-dir`) and older than 10 min.
- **Camera on a turn and the hard camera (23/11, Agents-Game, CAM-HARD):** the engine's `refit()` fits every face again on a turn (`dist = fitDist(frameBox(), yaw)`), so a lot that is wider than it is deep zooms in and out by itself. L45: 132 → 83 m; L13: 91 → 34 m, a close-up of one pier. The Mac's hard levels do it too (H4: 141 → 263 m), but their lots are mostly near-square, so it shows less. `hard7` was on E01–E10, O17 and O18 only; the other rebuilt old levels opened front-on (sflay S6). Now `frame.js` F6 gives every easy level and every rebuilt old level the hard opening (level yaw, 14.9°, whole lot) centred on the main building, with **one distance for the four faces** (the largest that any face needs, sway included). Hard levels are unchanged. `?camhard=0` = as before. On a lot that is not symmetric about the main building (L4, L46, L51) this opens 1.5–1.7× farther, so build new lots symmetric about the hero, as the hard levels are (`levels-gd/CAM-HARD/CAM-HARD.md`).

## 6. Trạng thái các màn khó (20/11). Mã H1–H5 không phải vị trí; vị trí do Agents-Game (main) quyết định

| Mã | Tên | Bài học | Trạng thái |
|---|---|---|---|
| H1 | Five Eaves (chùa 5 mái) | làm rơi trước, phá sau | PASS, 37 TNT, Khai duyệt |
| H2 | Watch Keep | ngắm hướng đổ, chuỗi đè sảnh, kho thuốc súng | PASS, 25 TNT |
| H3 | Grand Stage (nhà hát) | giữ toà xanh: dỡ sảnh và khán phòng, tháp đổ dọc trục | PASS, 24 TNT, bố cục v2 đối xứng |
| H4 | Canal Row (dãy nhà phố) | domino đối xứng: phá tháp giữa trước, đẩy hai dãy vào trong | PASS, 21 TNT, SH; mái là khối thật |
| H5 | Glass Spine (tháp kính lõi bê tông) | bóc vỏ bệ, đục lõi 3 lần nổ | PASS, 26 TNT, SH |
| E01 | Long Legs (gói dễ, toà ở nâng trên cột) | đánh vào chân; chuỗi: khối đầu đổ, thùng đỏ nổ, nhà câu lạc bộ sập | PASS, 19 TNT, N, nhánh `level/easy-pack`; kế hoạch E02–E10 ở `levels-gd/EASY-PACK.md` |
| E03 | Tram Depot (gói dễ, slot 4, FEEL: kho xe điện 3 gian, 2 trạm tín hiệu) | thùng đỏ nổ miễn phí: 1 TNT cạnh thùng, 11 thùng nổ dây chuyền dọc mặt tiền, 3 gian đổ về trước; két nước trên mái rơi nguyên và vẫn tính | PASS (thanh gói dễ), 19 TNT, N, lượt H và I; oneBomb 51%, allFoot 72%, đường cong nhảy tối đa +31 |
| E02 | Shot Tower (gói dễ, slot 6, TEACH: tháp bắn chì trên 8 chân, 2 kho hàng gỗ hai bên) | phá 2 chân cạnh nhau thì tháp đổ về phía đó; đổ sang bên thì đè bẹp kho; đổ ra trước thì rơi xuống bãi trống | PASS thanh gói dễ trừ đường cong (1 → 2 bom: +54, chờ Khai), 23 TNT, N |
| E06 | Boiler Stack (gói dễ, slot 7, COMBINE: ống khói gạch trên 8 chân cạnh nhà lò hơi) | chân + hướng đổ: mở phía nhà lò thì ống khói nằm dọc mái, 1 cú đổ phá 2 toà (48% so với 33%) | PASS (thanh gói dễ), 17 TNT, N, lượt B và C; đường cong nhảy tối đa +32 |
| E04 | Market Hall (gói dễ, slot 9, TEACH: chợ gỗ 3 gian sau dãy vòm gạch, 2 nhà cân) | gỗ đổ dễ, gạch là lá chắn: 1 TNT vào gỗ gập cả gian, 1 TNT vào gạch chỉ mất một trụ; mái ngói rơi nguyên và vẫn tính | PASS (thanh gói dễ), 19 TNT, N, lượt I và J; đường cong nhảy tối đa +26 |

- **21/11 (Khai quyết):** H4 và H5 giữ bản 20/11. Bản sửa của Mac (`a7c92bf`: luật `dom7` chỉ tính nhà đã gãy chân; H5 nhà kính 2 tầng, 27 TNT) đã revert. Trên base bản chính, `run.mjs` cho H4 và H5 FAIL như trước; không tự sửa lại khi Khai chưa yêu cầu.

Link test (artifact, private): https://claude.ai/artifact/CDNLd5gsjLaTaPGT7W4pes. Không sửa artifact chính W6863… khi chưa có OK của Khai.

- **20/11 (Agents-Game):** H1–H5 đã vào bản chính (bước `g7-hard`, `dde36bb`), base mới = `src/` (floormen 20/11). Vị trí: H2 = 4, H3 = 6, H1 = 8, H4 = 10, H5 = 12, màn cũ xen giữa (SYNC.md). `run.mjs` trên base mới: H1–H3 PASS, H4 FAIL (cả trên base-1811), H5 FAIL 83% (PASS trên base-1811). Bài học: chạy tester trên đúng base sẽ đăng; và không chuyển nhánh trong thư mục repo người khác đang dùng (một lần build đã đọc nhầm engine.js của nhánh khác).
- **22/11 (Agents-Game, old polish):** 12 early slots rebuilt to the easy-pack bar and wired in place of their old levels (`levels-gd/OLD-POLISH.md`, `?oldlv=1` = the old ones): 1 O01 Ranger Lookout · 4 O04 Fire Station · 5 O05 Valley Station · 6 O06 Harbour Crane · 7 O07 Pit Head · 9 O09 Floodlit Stand · 10 O10 Pier Pavilion · 12 O12 Drive-in · 13 O13 Monorail Station · 15 O15 Gas Works · 17 O17 Car Park · 18 O18 Roadside Motel. Built, not wired: O02 / O03 (tutorial TNT vs the fair bot, Khai), O14, O19 (misses).
- **Old polish batch 2 (23/11, Agents-Game, D-blast-LAUNCH / D-blast-L50 / D-blast-PAD):** (1) Converting a later material to an earlier one is safest as a re-key AFTER the builder ran (`P.conv` in the level data: `steel → concrete`, `rc → concrete`, `mdS → mdC`), re-tinted to the new material's colour; a painted (blue-grey) concrete member reads as steel, so tints follow the key. (2) Concrete or timber in place of steel makes the frame drop in place instead of tipping (O15: expert plan 83 % → the landing moved in and took its own TNT). (3) The fair bot spends 3 TNT a building a wave, so a 4–5 building scene needs ≥ 3 × buildings + 2 TNT for "spare ≥ 2" (O25 / O26 / O29 / O34 went to 14–20); more TNT can make the bot use more, so step it one at a time. (4) Without heavy pieces (launch 50) a block that lands whole counts as down: "blast again" levels before 50 need a reach rule, not a tough block (O14 V3 still won in one blast). (5) One TNT reaches 3.8 m: a glass pane between two concrete posts takes both posts (O04B oneBomb 69 %). (6) `flock /dev/shm/chrome.lock` is not FIFO and a full camera sweep holds it 25–30 min: run tuning with `QUICK=1`, look shots only after a pass.

- **Polish without touching difficulty = decor that rides members already there (28/11, Agents-Game, POLISH2):** the dull side buildings were the ten old levels still on the generic `mass` block (bare frames, blank walls, no roof); a dress applied AFTER the builder (`src/main/polish2.js`: windows / shopfronts on wall panels, a band on every slab edge, parapets, pitched roofs ≤ 3.4 m and roof furniture on the top slabs, paving / fences / trees on the anchored base) adds no body, so the physprof hash of every touched slot is identical and no gate has to be re-tuned. Keep openings open (a decor pane over an open bay sends the tap to a member the player cannot see), host every piece on the member it sits on (it goes when that member goes), and keep ground pieces inside the pad radius (`__blast.polish2.rmax`).

## 7. Chia việc giữa máy chủ (Mac) và máy ảo

- **Repo này là nguồn sự thật.** Bắt đầu phiên thì `git pull`. Xong một việc thì commit và push (không force).
- **Mỗi máy một màn, một thư mục `levels-gd/Lxx/`.** Không sửa thư mục màn của máy kia.
- `engine.js` và `tester.js` là file chung. Sửa thì đặt khối mới vào **đúng vị trí đánh dấu** (trước `// ---- levels ---` và trước `window.P7 = {`), commit sớm, ghi một dòng vào mục 5.
- Gợi ý:
  - Mac: thiết kế, Figma, chốt bản lên link test.
  - Máy ảo: chạy bộ test nặng (mỗi lần 4–11 phút, chỉ 1 Chrome), làm song song màn tiếp theo trên nhánh `level/Lxx`.

## 8. Gói dễ đợt 2: E05, E07–E10 (22/11, Agents-Game)

| Mã | Tên | Bài học | Trạng thái |
|---|---|---|---|
| E05 | Star Dome (đài thiên văn: trống gạch 8 cạnh, vòm, trụ kính thiên văn) | phá vỏ trước, lõi sau: trụ `hard7p` không chạm được khi trống còn đứng | PASS, 22 TNT, N; đường cong tối đa +6 |
| E07 | Bathhouse (nhà tắm công cộng mái vòm, 2 dãy cột, trường học xanh) | giữ toà xanh (nhẹ): nghiêng về phía trường là thua, nổ nhỏ phía trước thì vòm rơi tại chỗ | PASS, 18 TNT, N; đường cong +40 (đúng ngưỡng) |
| E08 | Grain Elevator (nhà đầu silo bê tông, 2 × 2 silo, nhà cân) | góc bê tông cốt thép `hrc` phải đánh nhiều lần: 5 % → 5 % → 61 % | PASS, 20 TNT, N |
| E09 | High Cistern (tháp nước gạch, bồn sắt trên giá thép) | làm rơi trước (nhẹ): bom vào bồn trên cao 0 %, rơi rồi 1 bom +27 | PASS, 20 TNT, N |
| E10 | Rail Terminus (nhà ga đầu mối + nhà chờ tàu, thùng đỏ, trường học) | tổng hợp: chân, hướng, thùng đỏ, toà xanh | PASS, 14 TNT, N |

- **TNT với tới 3,8 m.** Lõi giấu trong vỏ mà nằm trong 3,8 m của cột vỏ thì bom vào vỏ làm nứt lõi luôn (E05 lượt 1–2: allFoot 83–90 %). Lõi mảnh và đặc (`hard7p` = `hard7v` 7 800 kg/m³), cách mặt ngoài cột vỏ hơn 3,8 m, đứng trên bệ đá (anchor) để bài "foot" không coi nó là chân.
- **Khối nặng đặt sát sàn trên cao**: bom vào khối đó làm vỡ tầng ngay dưới (E09: 3 TNT vào bồn làm sập tầng trên cùng, bồn rơi 2–3,6 m và thành "đã rơi"). Kê khối nặng lên giá thép 1,6 m và dùng cột RC bọc gạch (`g7bk`) cho các tầng trên.
- **Khối nặng rơi từ 24 m vỡ khi chạm đất** (E08: mái nặng `hard7v`, `fail hard7v impact fell24.4`) và thành điểm miễn phí. Đặt khối nặng thấp hơn (thùng chứa trong tầng trên cùng) thay vì làm mái nặng.
- **Đường cong của màn dạy luật nghiêng**: khi toà chính là phần lớn khối lượng, 1 → 2 bom nhảy +47…+52 (E07, E10). Giảm bằng cách làm toà chính nhẹ đi (mặt kính thay tường gạch) và toà phụ nặng hơn (tường hậu gạch, mái ngói nặng), không đụng luật.
- **Lô gọn ≤ ≈ 24 m, rộng và sâu gần bằng nhau** (Lead 22/11: bước khung camera của bản chính coi màn có `hard7` như màn khó và mở xa). Chụp ảnh duyệt ở 393 × 852.
- **Kết quả máy chơi `fair` lệch theo phiên**: E05 đứng một mình thắng ở 20 TNT, chạy chung 10 màn thì cần 22. Đặt ngân sách theo lần chạy chung (bản chính).
- `run.mjs` in FAIL cho E05 / E07 chỉ vì oneWave (91–100 %), như E03 / E04 / E06: với màn dễ chỉ báo.
- **Hover after the legs go (23/11, HOVER-1123, U-4 on E05 / E08):** (1) a hidden core that reaches the roof holds the roof up when the shell's ground storey goes, and the rest of the shell hangs from the roof by its bonds: the player sees a floating dome. Stop a hidden core short of what it would carry (E05 `coreGap` 1.2 m). (2) Mixing `rc` and `hrc` piers on one storey: one blast kills the `rc` ones and leaves the `hrc` ones at stage 2 (rebar cage, from the TNT next to them), so the house stands on what looks like nothing. Put every pier of a repeated-hits storey on `hrc` (E08 middles). (3) A stacked drum that drops ~1.7 m onto its broken lower drum leans on the next stack unless it breaks on landing: per-member `shatter` 2.5 (E08 silos). (4) `__blast.m14.breaks()` is only filled with `?debug=1`.
- **Hard-level camera and the sand pad (23/11, Agents-Game, CAM-ALL / PAD):** (1) Measured per frame, no hard level turns by itself: the opening holds the level's own yaw (only the ±3.4° idle sway), pitch 14.9°, a 1 s ease-out zoom-in from 1.22×; 45° is only passed during a 90° swipe. The front → 45° turn is a new behaviour (Lead D-blast-PAD), `?cam45=0` = off. (2) The yellow pad is the base `lot` mesh, centred at world (0, 0) on every level; with the Figma ground its edge is drawn in WORLD space (`LA_LOT.r` 25 m ± 1.45 m wobble), so `L.lotK` (mesh scale) never changed the visible pad. Widening goes through a shader uniform, and the lawn ring / back road (3.5 m behind the edge) must move with it. (3) Holding the whole ×1.2 pad (≈ 64 m) in a 393 px width puts the camera about 2× farther (median 2.04×): buildings read small. (4) check-camhard: read the end yaw ≥ 2.5 s after the turn, because the engine damps `yaw` (0.5 s) and lags 15–20° at the turn's end. (5) `/dev/shm/chrome.lock` is shared by every agent: long checks wait 10–40 min for the lock; build from a clean `git worktree` when other agents have uncommitted work in the shared checkout.
- **Camera fit vs the pad (24/11, Agents-Game, CAM-ZOOM):** fit the camera to what the player taps (the buildings), never to scenery like the sand pad: holding the ×1.2 pad cost 2× the distance. Hold the pivot mid-screen and fit the lot symmetrically round it; lots 3–9 m off the pad centre (old levels) still cost 1.2–1.9× vs a hero close-up. "A touch stops the turn" must stop the DAMPED yaw too (set the target to the current `yaw` minus the idle sway, zero `yawSp`), or the view drifts ~15° after the touch and a quick double tap misses.
- **SLOTS-50 easy conversions and E11–E15 (23/11, Agents-Game, `levels-gd/EASY-PACK.md` "SLOTS-50"):** (1) Without heavy pieces and drop7 the easy levels lose what kept one TNT and "all at the foot" low: a full-length drum row then wins with one TNT (E03 82 %: split the drums into groups), and a bomb on a shaft wall breaks the floor over the legs (E02 75 %: give that deck the brick-clad kit key, `deck0Key g7bk`). (2) Plain brick legs (`bk`) with < 2.5 m between them: one TNT takes two neighbours (brick reach 2 m) and the tip rule fires on one bomb (E02 84 %); the kit's brick-clad member `g7bk` (as the E06 / E10 shafts) keeps one leg per TNT. (3) Steps without heavy pieces: a block that rides down whole is only a second blast if it still stands after landing; the soft score counts anything that dropped > 1.2 m and lies below 1.5 m as cleared, so a light upper block that lands low is "done" (E11, E15 one blast). What worked: a set-back upper block on a pancaking lower block (E12, `hold -1`), a steel frame on concrete bases with concrete decks (E14), a landing that hides the legs (E13). (4) A steel deck (`mdS`) is a hard member TNT cannot clear: a steel-and-glass house with steel decks left the fair bot stuck at ~70 % with 40 TNT (E14 first run): concrete decks on steel columns. (5) The fair bot ignores occlusion (`P7tap` false): a shield in front does not force a second blast by itself. (6) Never edit a bash chain script while it runs (bash reads ahead: run4 silently skipped five gates); queue a new script instead. (7) With the Chrome lock busy, one session per level (`gate.mjs`: rest + pad + calibration + fair + bars + curve + shots) costs one lock wait instead of five.
- **Headless double taps lie at low fps (24/11, Agents-Game, FIX-1124):** CDP `Input.dispatchTouchEvent` waits for the renderer's ack, so two taps sent 140 ms apart reach the game with event times 730–860 ms apart at 6–12 fps and read as two slow taps. Pass explicit `timestamp`s to test a double tap. Anything that teaches a tap (ring, hand, card spotlight) must wait for the opening camera (`__blast.frame.opening()`) and hold the idle sway, or its target slides.
- **Headless perf numbers and "nothing moved" (24/11, Agents-Game, PERF-1124):** (1) SwiftShader frame time is ~95 % GPU fill (hide the canvas and the same page runs at 60 fps): compare builds by fps ratio only, and read JS / physics ms from an in-game probe (`window.__blastPerf.meter`, `?fps=1`), never from frame time. (2) The engine refreshes a body's `sleeping` flag only inside a physics step, so once stepping stops (result card) every debris piece was re-uploaded and the shadow map redrawn every frame; test "did the pose change" (step count + alpha + pose), not the stale flag. (3) The camera's damped eases never stop in float64: a "same frame" test needs a tolerance on matrices and must compare with the last DRAWN frame so drift cannot add up. (4) `warmUp()` runs before later patches re-key materials (onBeforeCompile / customProgramCacheKey): re-run it after the last patch, and `initTexture` big images when they decode, or the first TNT / BLAST pays the compile and the upload. (5) Low-fps headless taps arrive 0.6 s+ apart: a "5 quick taps" test needs a 3 s window there.
- **Silent refusals and "stop where it is" (25/11, Agents-Game, FIX-1125):** (1) uiclean mutes `toast()` in a level (NUDGE whitelist only), so every engine refusal message (Ball "Can't reach that spot…", "Too close to…", "Blocked…") was invisible; a booster flow that can refuse must write its reason to a visible element (aim tip / `#toast` directly). (2) Never clear a prompt (ring, tip, `ballSug`) before the action is accepted: bstTap cleared the aim prompt first, so one refused tap left a red ring on a refused spot and the Ball could never swing again. (3) A "touch stops the camera" rule leaves the view between poses for the whole level (UX-98); finish the move fast (same ease, 0.2 s) and drop only the tap that was aimed at the moving view. (4) `ballLive` holds until the building settles (up to 6 s game time after the hit, ball already out of view): any wait that swallows taps needs words.
- **A state that has no exit stays forever (26/11, Agents-Game, FIX-1126):** FX25 put the Ball ring back after a *counted* refusal only; the no-member path (sky, grass, a protected building the pick skips) counts nothing, so its red ring never reset. When a fix restores state "after X", list every path that sets the state (here `ballRet(…, bad)`), not only the one in the bug report. Same round: a booster can work and still read as broken when its only words go through the muted `toast()` (Safety Net), and an armed overlay must check the phase (BLAST), not only the armed flag.
- **A position read before the camera settles is a tap on nothing (27/11, Agents-Game, FIX-1127):** after a BLAST the camera eases back for 1–2 s (much longer at headless fps). A test that reads `members()` sx / sy and taps at once hits empty ground ("Tap a building") and reports "taps can't place on the rubble" (GD-109 on 54); read positions after `frame.state().settled` (or ≥ 2.5 s), then tap. Also check the tester's own filters (`standing` only in wave 2) before calling a level stuck.
- **Doubling a DOM effect: spread the start, pool the nodes (28/11, Agents-Game, FX28):** 308 WAAPI pieces started in one call cost 9.1 ms of JS in the win frame (the old 154 cost 4.5 ms); starting each burst at its own turn (a timer per burst, WAAPI delays inside it) and taking the `<i>` nodes from a `display:none` pool made at level start brought the worst win frame to 2.0 ms with twice the pieces. Judge DOM effect cost with the 3D canvas hidden (rAF intervals) plus the call's own ms, not the headless frame time; colour-changing trails (`background` keyframes) are not compositor-only, so leave them out.
- **"Chớp" = flicker, find it with frame reversals, not fps (28/11, Agents-Game, FLICK-1128):** read every frame the game's loop draws (readPixels right after its render) and mark pixels whose brightness goes up then down by > 48 over three frames (`levels-gd/FLICK-1128/flickprobe.js`): smooth motion never reverses, z-fighting / crawl do. The visible one was decor exactly coplanar with a member (H5 podium rim top = deck top, 339 tied faces on H5, 2 109 on H4); a decor box must never share a plane with its host or a neighbour (sit it ≥ 1 cm proud or inside), and a far camera (125–266 m on hard levels) needs a near plane that follows it (`flick.js` C2), or 24-bit depth only resolves ~3.5 mm.
- **"Swipe" is a promise about the other sides: check them first (28/11, Agents-Game, FIX-1128):** a per-side hint ("Street side · swipe") must be computed against all four sides before it offers a swipe (55: four red rings in a row, GD-114); the aim camera for any side is a pure function (`ballAimCam()` with `ballYaw` set), so the check costs no camera move. Same round: a regex guard on a level's own line must match the singular too (`/heavy piece/i`, GD-115), and a clamp that runs in its own rAF lags one frame behind a text change made in a later rAF callback (UX-119): run it from a MutationObserver, which fires before paint.
- **Two buildings "side by side" means side by side in the 45° opening, not on the x axis (28/11, Agents-Game, L1TWIN):** every easy / rebuilt level opens at yaw 45° (frame.js, D-blast-PAD), so two mills on the x axis stood one behind the other and the L1 spotlight sat on a leg half hidden by the twin. Put a pair on the other diagonal, (−d, +d) and (+d, −d), and turn anything that must face the player (sails, `syaw`) by 45°. Also: the L1 lesson as labelled spends 2 TNT (the double tap on the TNT stacks one before it blasts), and a level that needs two blasts gives `solW` so the R-11 tool plays it as the player does.
- **Moving a card earlier: move only what needs no 3D, carry the rest (28/11, Agents-Game, INTROFIRST):** the intro card now shows on the `bstPlay` tap (Home / map / result / Shop), before `startLevel`; what points INTO the level (material spotlight, a booster's forced first use) still waits for the opening camera. A claimed booster is never re-queued by `inQueue` (`s.c`), so its forced use has to be carried into the level explicitly (`inPreCarry`), or it is silently lost. The wrap of a shared entry (`bstPlay`) must be the OUTERMOST one (polish, last main step), or the inner wrappers (prelevel sheet title, shop pocket) run against a deferred call. Bring `playIn`-style test helpers along: a check that taps Play and waits for `plan` hangs forever on a card that is now on Home.
- **A test that taps a member must wait for its screen point, not the frame ease (28/11, Agents-Game, R22C1):** check-r22 C1 failed now and then (refit null, fillW 0.857, TNT still 6): after `frame.state().easing` is false the inner camera still pans ~100 px for ~3 s at the harness' 5-8 fps (same on `?introfirst=0`, so not INTROFIRST), the thin post read at a fixed 1.5 s was tapped after it slid away, no charge went down, BLAST did nothing and the untouched opening was measured. Now: tap once the point is still across two reads, check `state().placed` rose, wait for the blast to leave `plan` before waiting for `plan`.
- **A screen point is not a visible point (29/11, Agents-Game, FIX-1129):** a spotlight / label placed from a member's projected centre or an element's layout box can land on what covers it: L7's keep ring sat on the arch pier (the keep roof was behind it), and the W1 "+N" gap from `#feelStamp`'s layout box still touched the tilted, shadowed words. Check with the game's own `pick()` at the pixel (intro.js `inTarget`), and measure drawn text with a Range at the animation's rest time (`anim.currentTime = t`, read, put back in the same task). `standing()` + `L6_KD` dress boxes give a building's real silhouette (mill sails) for camera fits.
