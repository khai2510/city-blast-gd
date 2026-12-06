# City Blast! — UX/UI brief (release candidate rel.html, 05/12/2026)

Phạm vi: chỉ UI/UX (HUD, nút, panel, icon, chữ, bố cục, luồng giữa màn, phản hồi). Không đụng level 3D, camera, nền đất, luật chơi.
Giữ nguyên hướng mỹ thuật: P1 "toy-box" tươi sáng, tiêu đề Bebas Neue, chữ thân Barlow, cảnh nền Home giữ nguyên.
Ảnh gốc: `qa/raw/i15-rel-*`, `qa/r1/raw/i15-rel-*` (iPhone 15, 393×852 CSS, DPR 2), SE để đối chiếu. Lỗi QA (r0/r1/r2) không nhắc lại ở đây trừ khi một đề xuất tiện tay giải quyết luôn.

Mockup "SAU" được làm bằng cách **tiêm CSS (+ vài dòng JS chỉ để đổi chữ / thêm 1 thẻ span)** vào bản rel.html đang chạy rồi chụp lại bằng Playwright; riêng màn Thắng (09) vẽ bằng PIL. Các đoạn CSS bên dưới là bản nháp chạy được trên build hiện tại (selector đã thắng các rule `!important` sẵn có), **không phải code để merge nguyên văn**: khi làm thật nên sửa thẳng vào stylesheet gốc và bỏ các selector lặp `#id#id`.
Script dựng lại mọi mockup: `ux/work/h.js <i15|se> <state> <out.png> [css] [js]`; ghép ảnh: `ux/work/compose.py`.

Cách đọc: **P1** = nên làm trước khi phát hành; **P2** = bản cập nhật kế tiếp; **P3** = khi có thời gian. **S** ≤ ½ ngày, **M** 1–2 ngày, **L** > 2 ngày.
"**New element — needs approval**" = thêm thứ game chưa có, phải chờ Owner duyệt.

Nguyên tắc chung (dùng khung STYLE/CHECK: nhất quán, thứ bậc, dễ đọc):
- Một chức năng = một biểu tượng ở mọi màn (bánh răng = Cài đặt, II = Tạm dừng, ← = quay lại, X = đóng popup).
- Tab là điều hướng cố định: không đổi tên, không đổi chỗ, không biến thành popup.
- Mỗi màn có đúng 1 nút chính (xanh lá / tím Hard); nút phụ dùng màu xanh dương hoặc chữ gạch chân.
- Trạng thái không chỉ dựa vào màu (bật/tắt, đủ/không đủ xu, đang chọn).
- Chữ: Bebas cho nhãn ngắn ≤ 3 từ; câu hướng dẫn luôn Barlow 800, ≥ 15 px.

---

## 1. Home

**Mục tiêu với người chơi:** vào trận tiếp theo trong 1 chạm; thấy mình đang ở đâu (level, xu); biết còn có Bản đồ và Nâng cấp.

**Đang tốt:** nút PLAY to, nằm trong vùng ngón cái; cảnh công trường + biển "LEVEL 20" trên cần cẩu rất có chủ đề; HUD trên gọn (avatar, xu, bánh răng).

**Top 3 vấn đề**
1. **Bản đồ không nằm trong thanh tab.** Nút MAP là một bong bóng nổi giữa cảnh (dễ lẫn vào đồ hoạ), trong khi thanh tab chỉ có Home | Upgrades. Khi vào Map, ô tab đầu tiên tự đổi thành "MAP" (cùng chỗ với HOME) → người chơi mất mốc "tab nào là tab nào". Game cùng thể loại thường có thanh tab cố định 3–5 ô, Home ở giữa.
2. **Level hiện 2 lần** (biển cần cẩu "LEVEL 20" và dòng phụ "LEVEL 20" dưới PLAY) → tốn chỗ, không thêm thông tin.
3. **Thanh tab cao ~100 pt nhưng nội dung chỉ ~55 pt**, nửa dưới là mảng xanh đậm trống; tab chưa chọn là chữ nhỏ 15 px; chấm đỏ trên Upgrades không nói nghĩa (chỉ "có gì đó").

**Đề xuất**
- Thanh tab 3 ô cố định: **Upgrades | Home | Map**, Home ở giữa, ô được chọn dùng pill vàng như hiện tại. Bỏ bong bóng MAP nổi. Phần tử `#toMap` đã có sẵn trong DOM (đang ẩn) và lưới tab vốn được thiết kế 3 cột (Shop · Home · Upgrades) → công sức thấp. (Mockup 02.)
- Biển cần cẩu giữ "LEVEL 20"; dòng phụ dưới PLAY đổi thành thông tin khác hoặc bỏ (ví dụ "Downtown 9/10" — tiến độ khu). 
- Chấm đỏ trên Upgrades chỉ hiện khi **có ít nhất 1 món mua được**, kèm số (ví dụ "2").
- Giảm chiều cao phần trống dưới tab (giữ safe-area 34 pt, bớt padding).

**Ưu tiên / công sức:** tab 3 ô **P1 / M** · level trùng **P3 / S** · chấm đỏ có số **P3 / S**

```css
/* P: 3-tab bar — Upgrades | Home | Map; Home centred, Map leaves the floating bubble */
html body nav#ulTabs#ulTabs{grid-template-columns:repeat(3,minmax(0,1fr))!important;grid-template-areas:none!important;column-gap:0!important}
#ulTabs > .ulTab{grid-column:auto!important;grid-row:1!important;width:auto!important;justify-self:stretch!important}
#toShop{order:1}#toHome{order:2}#toMap{order:3}
#toMap.mk{display:flex!important}
#uicMapB{display:none!important}
#ulTabs .ulTab:not(.on) span:last-of-type{color:#fff}
```

---

## 2. City Map

**Mục tiêu:** thấy mình đi được bao xa, khu nào đang chơi, khu nào sắp mở; chạm PLAY để chơi tiếp.

**Đang tốt:** bản đồ minh hoạ đẹp, node hiện tại có avatar + vòng xanh nổi bật; node Hard màu tím phân biệt rõ; nút PLAY lặp lại ở dưới.

**Top 3 vấn đề**
1. **Header chồng chéo:** biển khu vực trong thế giới ("SKYLINE / UNLOCK AT LV 21") trôi lên ngay dưới ribbon CITY MAP và cạnh túi xu → 3 khối chữ dồn vào 1 góc, đọc như một header lộn xộn. Header không có nền riêng.
2. **Không có "tôi đang ở đâu" cố định:** tiến độ khu ("DOWNTOWN 9/10") chỉ là biển trong bản đồ, cuộn đi là mất. "9/10" không nói là 9/10 cái gì.
3. **Hai lối quay lại** (nút ← và tab Home) + ô tab bị đổi tên thành "MAP" (xem Home #1). Node đã qua chỉ có số, không có phản hồi kết quả (sao / điểm) → node cũ không có lý do để chạm lại.

**Đề xuất**
- Dải header nền đặc (xanh đậm → trong suốt) để biển trong bản đồ trượt **xuống dưới** header. (Mockup 06.)
- Chip cố định dưới tiêu đề: "DOWNTOWN ▮▮▮▮▮ 9/10", cùng hàng với túi xu.
- Khi đã có tab Map: bỏ nút ←, tab Map sáng.
- *New element — needs approval:* 1–3 sao trên node đã qua (theo % đổ). Chỉ đề xuất, không làm khi chưa duyệt.

**Ưu tiên / công sức:** header + chip **P2 / M** · bỏ nút ← (đi cùng tab) **P2 / S** · sao trên node **P3 / L (cần duyệt)**

```css
/* MAP-1: a solid header zone: world signs slide UNDER it instead of colliding with the title */
html body #cityMap .mkHeadBg{position:fixed;left:0;right:0;top:0;height:205px;z-index:20;pointer-events:none;
  background:linear-gradient(#1f3f9e 0,#2754c0 80%,rgba(39,84,192,.0) 100%)}
html body #cityMap .cmTop{z-index:21!important}
/* MAP-2: sticky "where am I" chip: current zone + progress bar, next to the coin pill */
html body #cityMap .mkZone{position:fixed;left:14px;top:120px;height:37px;z-index:22;display:flex;align-items:center;gap:8px;padding:0 12px 0 10px;border-radius:19px;
  background:#fff8e1;box-shadow:inset 0 0 0 2.5px #24336e,0 3px 0 #141d4d;font:400 19px/1 "Bebas Neue",var(--fd);color:#24336e;letter-spacing:.4px}
html body #cityMap .mkZone .bar{display:block;flex:none;width:70px;height:10px;border-radius:5px;background:#d9cdb3;overflow:hidden;box-shadow:inset 0 0 0 1.5px #24336e}
html body #cityMap .mkZone .bar i{display:block;height:100%;width:90%;background:linear-gradient(#8ee04e,#3aa81c)}
html body #cityMap .mkZone small{font:800 13px/1 Barlow,var(--fn);color:#5e5448}
```

---

## 3. Booster picker (trước trận)

**Mục tiêu:** chọn nhanh booster mang vào trận, hiểu mỗi cái làm gì, biết mình còn bao nhiêu.

**Đang tốt:** ribbon tím Hard rõ; trạng thái đang chọn (vòng vàng + dấu tick) và số lượng (badge cam) đúng quy ước thể loại; nút PLAY tím đồng bộ màu Hard.

**Top 3 vấn đề**
1. **Không có tên booster.** Ba hình tròn chỉ có icon; người mới không phân biệt "Ball / Net / Strike" và không biết tác dụng.
2. **Ô chưa có booster bị làm mờ** (icon nhạt + dấu "+" xanh) → trông như **bị khoá**, trong khi thực ra là "mua thêm". Không có giá. Ở save mới, cả 3 ô đều mờ → màn hình trông như không chọn được gì.
3. **Không nói vì sao màn này đặc biệt:** chữ "⚠ Hard! ⚠" (`#bpHard`) đang ẩn; "PICK YOUR BOOSTERS" nhỏ, nằm giữa khoảng trống lớn.

**Đề xuất**
- Tên ngắn (Bebas 19 px) dưới mỗi ô. (Mockup 03.)
- Ô trống hiện **đủ màu**, góc trên phải là pill giá vàng (xu + số) thay cho dấu "+".
- Một dòng Barlow mô tả booster đang chọn ("Wrecking Ball: Aim. Tap. Smash." — dùng sẵn `BOOST[k].line`).
- Bật lại dòng Hard dưới ribbon dạng 1 chip nhỏ.

**Ưu tiên / công sức:** **P1 / S**

```css
/* PICK-1: every tile is named; PICK-2: an empty tile is full colour with its price, not ghosted; PICK-3: one line says what the picked booster does */
html body #bPick #bpTiles{margin-bottom:44px!important}
html body #bPick .bpt{position:relative;overflow:visible!important}
html body #bPick .bpt .bpName{position:absolute;left:50%;top:calc(100% + 6px);transform:translateX(-50%);white-space:nowrap;
  font:400 19px/1 "Bebas Neue",var(--fd);letter-spacing:.4px;color:#2b2140}
html body #bPick .bpt.empty img,html body #bPick .bpt.empty .preArt{opacity:1!important;filter:none!important}
html body #bPick .bpt.empty .bn.plus{display:none!important}
html body #bPick .bpt .bpPrice{position:absolute;right:-10px;top:-8px;display:flex;align-items:center;gap:3px;padding:3px 8px 2px 4px;border-radius:14px;
  background:linear-gradient(#ffe27a,#f6b81c);box-shadow:inset 0 0 0 2px #2b2140,0 2px 0 #2b2140;font:400 18px/1 "Bebas Neue",var(--fd);color:#2b2140}
html body #bPick .bpt .bpPrice i{width:16px;height:16px;border-radius:50%;background:radial-gradient(circle at 40% 35%,#fff3a8,#f0b10f 60%,#b77800);box-shadow:inset 0 0 0 1.5px #8a5a00}
html body #bPick .bpDesc{margin:-4px 0 16px;font:800 15px/1.25 Barlow,var(--fn);color:#5e5448;text-align:center}
html body #bPick .bpDesc b{color:#2b2140}
```

---

## 4. In-level HUD

**Mục tiêu:** biết còn bao nhiêu TNT, mục tiêu là gì, booster nào dùng được, và tạm dừng.

**Đang tốt:** ô TNT to, đọc từ xa; BLAST! là nút chính rõ ràng, trạng thái tắt/bật khác nhau; các nút đều ≥ 44 pt.

**Top 3 vấn đề**
1. **Nút Tạm dừng là bánh răng.** Ở Home bánh răng = Cài đặt; trong trận cùng icon lại mở "PAUSED". Người chơi tìm nút pause sẽ không nhận ra, người muốn chỉnh tiếng thì bất ngờ bị dừng trận.
2. **Mục tiêu không hiện khi đang lên kế hoạch.** Thanh % + mốc 85% chỉ xuất hiện sau khi nổ (rule `html.sfl … #meter{visibility:hidden}`), nên người chơi đặt TNT mà không biết cần làm đổ bao nhiêu. Lần đầu biết "85%" là trên thẻ thua.
3. **Booster chỉ có icon** trong vòng tròn nhỏ (nhãn `.bl` "Ball / Net / Strike" có sẵn nhưng đang ẩn); bố cục 2 trái + 1 phải không cân; dấu "+" xanh không nói là "mua".

**Đề xuất**
- Icon **II** cho `#pauseBtn` (cùng đĩa xanh viền vàng). (Mockup 01.)
- Hiện thanh mục tiêu khi lên kế hoạch, chữ "GOAL 85%" thay cho "0%". **Lưu ý:** việc ẩn thanh này có vẻ là quyết định cố ý (class `sfl`) → cần Owner xác nhận. Phương án nhẹ hơn: chỉ ghi "Goal 85%" vào pill Level.
- Bật nhãn tên dưới chip booster.

**Ưu tiên / công sức:** icon pause **P1 / S** · mục tiêu khi lên kế hoạch **P1 / S (cần Owner xác nhận)** · nhãn booster **P2 / S**

```css
/* HUD-1: pause glyph instead of the gear (the gear means Settings on Home) */
html.gem.fx3e body button#pauseBtn#pauseBtn svg{display:none!important}
html.gem.fx3e body button#pauseBtn#pauseBtn::before{border-radius:50%!important;
  background:linear-gradient(90deg,transparent 17px,#fff 17px 25px,transparent 25px 29px,#fff 29px 37px,transparent 37px) center/54px 24px no-repeat,
             radial-gradient(circle at 50% 35%,#5a6fd0,#24327f 72%)!important;
  box-shadow:inset 0 0 0 2.5px #f2c84b,inset 0 -5px 0 rgba(0,0,0,.18),0 3px 0 #141d4d!important}
/* HUD-2: the goal is on screen while planning (meter at 0 % with its PASS 85% tag) */
html.sfl body #top#top#top #meter#meter#meter{visibility:visible!important;opacity:1!important}
/* HUD-3: booster chips say what they are */
html body #bbar .bst .bl{display:block!important;position:absolute;left:50%;bottom:-13px;transform:translateX(-50%);
  font:400 14px/1 "Bebas Neue",var(--fd);letter-spacing:.5px;color:#fff;background:#24336e;padding:3px 7px 2px;border-radius:8px;white-space:nowrap;
  -webkit-text-stroke:0;text-shadow:none;box-shadow:0 2px 0 rgba(0,0,0,.25)}
html.sfl body #top#top#top #meter#meter#meter #mFill{opacity:0}
html body #bbar .bst[data-k=sky] .bl{left:auto;right:2px;transform:none}
```

---

## 5. Tutorial (L1 "Double-tap!")

**Mục tiêu:** dạy hành động đầu tiên trong < 5 giây, không chữ thừa.

**Đang tốt:** làm tối cảnh + vòng vàng chiếu vào trụ + bàn tay "tap-tap" là cách làm chuẩn của thể loại; chỉ trụ được chiếu mới nhận chạm.

**Top 3 vấn đề**
1. **Nhãn chỉ có "DOUBLE-TAP!"** — nói cách chạm nhưng không nói chạm **vào đâu** và **để làm gì**. Nhãn lại nằm *trên* trụ, lệch khỏi bàn tay, không có đuôi chỉ.
2. **Các chip booster (đang khoá, có dấu "+") vẫn hiện ở L1**, ở góc dưới, cạnh tranh sự chú ý với bài học đầu tiên.
3. **Không có mục tiêu của màn** ("làm đổ 85%") ở bất kỳ đâu trong L1.

**Đề xuất**
- Bong bóng 2 tầng: "DOUBLE-TAP THE GLOWING POST" (Bebas) + "Your TNT goes here." (Barlow), có đuôi chỉ vào bàn tay. (Mockup 08.) *Câu chữ cần người làm game kiểm tra lại cho đúng cơ chế.*
- Ẩn `#bbar` trong L1 (body đã có class `inL1`).
- Dải mục tiêu ngắn dưới HUD: "Goal: bring down 85%" (lấy `L.target`).

**Ưu tiên / công sức:** **P1 / S**

```css
/* TUT-1: the bubble says WHAT to tap and WHY, and its tail points at the hand */
html body #t2Lbl#t2Lbl{visibility:hidden!important}
html body .mkBub{position:fixed;left:12px;top:366px;z-index:40;padding:10px 16px 11px;border-radius:18px;background:#fff8e1;border:3px solid #2b2140;box-shadow:0 4px 0 #2b2140;
  font:400 26px/1 "Bebas Neue",var(--fd);color:#2b2140;letter-spacing:.4px}
html body .mkBub small{display:block;margin-top:4px;font:800 14.5px/1.2 Barlow,var(--fn);color:#5e5448;letter-spacing:0}
html body .mkBub::after{content:"";position:absolute;left:64px;bottom:-14px;width:20px;height:20px;background:#fff8e1;border-right:3px solid #2b2140;border-bottom:3px solid #2b2140;transform:rotate(45deg)}
/* TUT-2: nothing else competes with the very first tap: booster chips stay hidden in Level 1 */
html body.inL1 #bbar .bst{display:none!important}
/* TUT-3: a short goal strip under the HUD */
html body .mkGoal{position:fixed;left:50%;top:100px;transform:translateX(-50%);z-index:30;padding:7px 14px 6px;border-radius:14px;background:#24336e;color:#fff;
  font:400 19px/1 "Bebas Neue",var(--fd);letter-spacing:.6px;white-space:nowrap;box-shadow:0 3px 0 #141d4d}
html body .mkGoal b{color:#ffd23f;font-weight:400}
```

---

## 6. Pause

**Mục tiêu:** tiếp tục chơi nhanh nhất có thể; thỉnh thoảng chơi lại / về Home / tắt tiếng.

**Đang tốt:** ribbon PAUSED đồng bộ; Restart/Home có icon + chữ; công tắc lớn, dễ chạm.

**Top 3 vấn đề**
1. **RESUME — hành động phổ biến nhất — nằm cuối thẻ**, sát Restart/Home (QA đã ghi chuyện chạm nhầm). Thói quen thể loại: Resume to, nằm trên cùng/giữa.
2. **Thẻ quá cao** vì lặp lại 4 hàng của Cài đặt → che chip booster và một phần BLAST (QA r2 #18, trên SE còn nặng hơn).
3. **Không biết đang dừng ở level nào**; "Reduce motion" là cài đặt hệ thống, không cần ở giữa trận.

**Đề xuất**
- Thứ tự: Level 2 → **RESUME** (xanh lá, to) → Restart | Home (xanh dương) → một hàng 3 nút tròn Sound / Music / Vibration (trạng thái tắt = xám + gạch chéo). Danh sách đầy đủ để ở Cài đặt. (Mockup 07.) Thẻ thấp đi ~30 %, giải luôn lỗi che HUD trên SE.
- Lối tắt nhỏ "More settings" mở Cài đặt nếu cần.

**Ưu tiên / công sức:** **P2 / S**

```css
/* PAUSE-1: Resume first and biggest; Restart / Home below as secondary */
html body #pauseM .bcard{display:flex!important;flex-direction:column}
html body #pauseM .bhead{order:0}
html body #pauseM .mkLv{order:1;text-align:center;margin:-6px 0 10px;font:400 20px/1 "Bebas Neue",var(--fd);letter-spacing:1px;color:#8a7a66}
html body #pauseM #pmResume{order:2;margin-top:0!important}
html body #pauseM .pmRow2{order:3;margin-top:12px!important}
/* PAUSE-2: audio as one row of round icon toggles; the full list stays in Settings */
html body #pauseM .polRows{display:none!important}
html body #pauseM .mkTogs{order:4;display:flex;justify-content:center;gap:18px;margin:16px 0 4px}
html body #pauseM .mkTogs button{width:58px;height:58px;border-radius:50%;border:0;display:grid;place-items:center;position:relative;
  background:radial-gradient(circle at 50% 35%,#5a6fd0,#24327f 72%);box-shadow:inset 0 0 0 2.5px #f2c84b,0 3px 0 #141d4d}
html body #pauseM .mkTogs button svg{width:30px;height:30px;color:#fff;stroke:#fff}
html body #pauseM .mkTogs button.off{background:radial-gradient(circle at 50% 35%,#c9c2b4,#8d8576 72%);box-shadow:inset 0 0 0 2.5px #6f6658,0 3px 0 #4a4438}
html body #pauseM .mkTogs button.off::after{content:"";position:absolute;width:44px;height:4px;background:#e2541b;border-radius:2px;transform:rotate(-45deg);box-shadow:0 0 0 2px #fff}
```

---

## 7. Settings

**Mục tiêu:** đổi tiếng/rung/chuyển động; hiếm khi chơi lại từ đầu.

**Đang tốt:** hàng công tắc to, icon rõ, ribbon đồng bộ; xoá tiến độ có bước xác nhận (chữ đỏ, nói rõ mất gì).

**Top 3 vấn đề**
1. **Trạng thái công tắc chỉ dựa vào màu** (xanh lá / xám trên nền kem) — xám-trên-kem độ tương phản thấp; người mù màu đỏ–lục khó phân biệt. Chữ ON/OFF đã có trong DOM (`.sw`) nhưng bị ẩn.
2. **"Confirm boosters" khó hiểu** (xác nhận cái gì, khi nào?).
3. **"Restart from Level 1" nằm sát DONE**, trông như một link thường, không tách khỏi nhóm cài đặt vô hại.

**Đề xuất**
- Hiện chữ ON/OFF ngay trong rãnh công tắc. (Mockup 10.)
- Đổi chữ: "Ask before boosters" (hoặc thêm 1 dòng phụ nhỏ "Asks before a booster is used").
- Vạch ngăn + chữ đỏ "Start over from Level 1…" (dấu … = sẽ có bước xác nhận).

**Ưu tiên / công sức:** **P3 / S**

```css
/* SET-1: switches say ON / OFF in words (state is not colour-only) */
html body #settings .tog .sw{position:relative}
html body #settings .tog .sw .mkSt{position:absolute;right:9px;top:50%;transform:translateY(-46%);font:400 14px/1 "Bebas Neue",var(--fd)!important;letter-spacing:.5px;color:#6f6658;z-index:2;text-indent:0;font-size:14px!important}
html body #settings .tog:not(.off) .sw .mkSt{right:auto;left:9px;color:#fff}
html body #settings .tog{position:relative}
/* SET-2: the destructive action is set apart and coloured as such */
html body #settings .mkSep{height:2px;margin:12px 6px 10px;background:repeating-linear-gradient(90deg,#d9c9a8 0 8px,transparent 8px 14px)}
html body #settings #setReset#setReset{color:#c4441b!important;text-decoration:none!important;font:800 15px/1 Barlow,var(--fn)!important}
html body #settings #bconfTog{white-space:nowrap;text-align:left;justify-content:flex-start}
```

---

## 8. Upgrades shop

**Mục tiêu:** tiêu xu vào nâng cấp vĩnh viễn; hiểu mỗi lần mua được gì; quay lại chơi.

**Đang tốt:** hàng thẻ rõ (icon – tên – trước→sau – giá); món chưa đủ tiền bị nhạt đi; nút PLAY ngay trong shop rút ngắn vòng lặp.

**Top 3 vấn đề**
1. **Upgrades là một tab nhưng mở như popup toàn màn**: thanh tab biến mất, thay bằng nút X ở góc trái (picker dùng X góc phải, Map dùng ←). Ba kiểu "thoát" khác nhau cho ba màn ngang hàng.
2. **Chấm cấp độ gần như vô hình** (kem nhạt trên kem), không có "Lv 0/8" bằng chữ → không thấy mình còn bao xa tới max.
3. **Món chưa đủ xu chỉ bị mờ**, không nói thiếu bao nhiêu → trông như bị lỗi / bị khoá. Thêm: PLAY + viền dày chiếm ~12 % chiều cao, đè hàng cuối; dòng "Permanent. Paid with coins only." đọc như chú thích pháp lý; tiêu đề "UPGRADES" là chữ trơn trong khi các panel khác dùng ribbon.

**Đề xuất**
- Giữ thanh tab khi ở Upgrades (tab Upgrades sáng), bỏ X; PLAY gọn (220×58) nổi trên tab, có dải mờ chuyển màu phía sau. (Mockup 05.)
- Chấm cấp có viền, chấm đã mua màu cam; badge "LV 0/8" dưới icon; khi max: "MAX" thay cho giá.
- Món chưa đủ xu: giá vẫn đọc rõ (xám) + dòng đỏ "Need 190 more".
- Dòng phụ đổi thành chữ trắng trơn, ngắn hơn ("Upgrades are forever.").

**Ưu tiên / công sức:** tab bar ở Upgrades **P1 / M** (làm cùng Home #1) · chấm cấp + "Need N more" **P2 / S**

```css
/* SHOP-1: Upgrades is a tab, so the tab bar stays and the X goes; PLAY becomes a compact button above the bar */
html body #shopBack{display:none!important}
html body #ulTabs.mkShop{z-index:60!important}
html body #shop #shopPlay{position:fixed!important;left:50%!important;transform:translateX(-50%)!important;bottom:118px!important;width:220px!important;height:58px!important;min-height:0!important;z-index:61}
html body #shop #ups{padding-bottom:190px!important}
/* SHOP-2: level pips you can actually see, plus "Lv n/max" in words */
html body #shop .pip2 i{background:#fff!important;box-shadow:inset 0 0 0 2px #cdb894!important;width:14px!important;height:14px!important;border-radius:50%!important}
html body #shop .pip2 i.on{background:linear-gradient(#ffcf4a,#f08a1c)!important;box-shadow:inset 0 0 0 2px #9c4f0a!important}
html body #shop .up2 .ic2{position:relative;overflow:visible!important}
html body #shop .up2 .ic2::after{content:attr(data-lv);position:absolute;left:50%;bottom:-6px;transform:translateX(-50%);white-space:nowrap;padding:3px 7px 2px;border-radius:9px;
  background:#24336e;color:#fff;font:400 14px/1 "Bebas Neue",var(--fd);letter-spacing:.5px}
html body #shop .pip2{display:flex!important;align-items:center;gap:4px}
/* SHOP-3: a price you cannot pay yet says how much is missing instead of just fading */
html body #shop .pb2.cant{opacity:1!important;filter:saturate(.25) brightness(1.05)!important}
html body #shop .up2 .mkNeed{position:absolute;right:14px;bottom:8px;font:800 12.5px/1 Barlow,var(--fn);color:#c4441b}
html body #shop .up2{position:relative}
html body #shop #sh2UpSub{background:none!important;box-shadow:none!important;color:#fff!important;font-weight:700!important}
html body #shop::after{content:"";position:fixed;left:0;right:0;bottom:0;height:230px;background:linear-gradient(rgba(38,104,214,0),#2a6ad6 45%);z-index:59;pointer-events:none}
```

---

## 9. Win / Lose result

### Lose ("NOT YET!")
**Mục tiêu:** hiểu vì sao thua, thử lại ngay, (tuỳ chọn) về Home.

**Đang tốt:** ribbon "NOT YET!" mềm mỏng; thanh % với mốc 85% rất trực quan; TRY AGAIN là nút chính duy nhất.

**Top 3 vấn đề**
1. **Không có lời nói kết quả.** `result.why` ("Only 6% down — the job needs 85%") có sẵn nhưng không hiện; thẻ không ghi level.
2. **Gợi ý khó hiểu:** "Two feet side by side. Then BLAST." — "feet" là gì? Câu gợi ý trông như chữ thường, không có dấu hiệu "đây là mẹo".
3. **Lối ra duy nhất ngoài TRY AGAIN là icon Home ở góc phải trên**, xa thẻ, dễ bỏ sót.

**Đề xuất** (Mockup 04)
- Dưới ribbon: "LEVEL 2" (nhỏ) + "6% DOWN · THE JOB NEEDS 85%" (Bebas 30, phần % màu cam).
- Gợi ý trong ô TIP (badge tròn vàng + câu Barlow 800, có từ khoá in đậm), câu cụ thể theo level — *nội dung câu cần game designer viết lại cho từng level.*
- Link phụ "Back to Home" dưới TRY AGAIN.
**Ưu tiên / công sức:** **P1 / S** (copy theo level: M)

```css
/* LOSE-1: say where you are and how far you got, in words */
html body #result .card .mkLv{margin:-8px 0 6px;font:400 20px/1 "Bebas Neue",var(--fd);letter-spacing:1px;color:#8a7a66;text-align:center}
html body #result .card .mkWhy{margin:0 0 8px;font:400 30px/1.05 "Bebas Neue",var(--fd);color:#2b2140;text-align:center}
html body #result .card .mkWhy em{font-style:normal;color:#e2541b}
/* LOSE-2: the tip reads as a tip (icon + tinted box), one clear sentence */
html body #result#result #rTip#rTip{display:flex!important;align-items:center;gap:10px;text-align:left!important;background:#fff1c9;border:2px solid #f3cf6b;border-radius:14px;
  padding:9px 12px!important;margin:10px 0 14px!important;height:auto!important;min-height:0!important;font:800 15px/1.25 Barlow,var(--fn)!important;color:#3b2f22!important}
html body #result#result #rTip#rTip::before{content:"TIP";flex:none;display:grid;place-items:center;width:40px;height:40px;border-radius:50%;
  background:radial-gradient(circle at 40% 35%,#ffe27a,#f6a91c);box-shadow:inset 0 0 0 2px #2b2140;font:400 17px/1 "Bebas Neue",var(--fd);color:#2b2140}
/* LOSE-3: a quiet way out inside the card */
html body #result .card .mkHome{display:block;margin:12px auto 0;background:none;border:0;font:800 17px/1 Barlow,var(--fn);color:#24336e;text-decoration:underline;text-underline-offset:3px}
```

### Win (không có thẻ, tự về Home sau ~2 s — giữ nguyên quyết định này)
**Mục tiêu:** cảm giác "làm được rồi!", thấy phần thưởng, biết bước tiếp theo.

**Đang tốt:** "CLEARED!" + pháo giấy + xu bay về túi là phản hồi tốt; về Home tự động giữ nhịp nhanh.

**Top 3 vấn đề**
1. **Khoảng chết ~1,5 s:** sau "CLEARED!" màn hình chỉ còn bãi đất trống, HUD biến mất → người chơi không chắc đã thắng hay đang chờ gì.
2. **Phần thưởng "+N" nhỏ**, đặt sát túi xu ở góc, dễ lỡ.
3. **Về Home không có "nối tiếp":** biển level nhảy từ 3 lên 4 mà không có hiệu ứng; người chơi phải tự tìm PLAY.

**Đề xuất** (Mockup 09, vẽ PIL)
- Trong ~2 s chờ: băng rôn xanh "LEVEL 3 CLEAR!" giữa màn + chip xu "+3" to + "Next: Level 4". Không thêm nút, không chặn luồng tự về Home.
- Khi về Home: biển cần cẩu lật 3→4 và PLAY nảy 1 lần.
**Ưu tiên / công sức:** **P2 / M**

---

## Ghi chú cho iPhone SE (375×667)
- Pause rút gọn (mục 6) giải luôn chuyện thẻ che BLAST trên SE.
- Cài đặt trên SE: thay vì scale 0.88 (gây vạch 9-slice + nút < 44 pt), bỏ hàng "Reduce motion" khỏi danh sách chính hoặc giảm padding hàng — các đề xuất mục 7 không làm thẻ cao thêm.
- Thanh tab 3 ô: nhãn dài nhất "UPGRADES" vẫn vừa 125 pt/ô.

## Danh sách "New element — needs approval"
- Sao (1–3) trên node bản đồ đã qua.
- Số đếm trên chấm đỏ của tab Upgrades (nếu Owner coi là tính năng mới).
- (Không đề xuất cửa hàng xu / nút "+" cạnh túi xu — đang là "coming soon", để Owner quyết.)
