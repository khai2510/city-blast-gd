# U-117d (Bước 1) — Bảng ngôn từ City Blast (Copy Deck chờ Khai duyệt)

- **Ngày soạn:** 2026-12-21 (chuẩn bị trong `wt-gemini` trên nền `cg-good-20261221-040430-1192-27267`)
- **Trạng thái:** **Bước 1 hoàn tất — CHƯA thay chuỗi trong game**, chờ Khai duyệt bảng chữ trước khi triển khai Bước 2 (Gemini: phần nhìn; Claude: dữ liệu màn, luồng & popup).
- **Nguồn đối chiếu:** Bài học từ **Đối thủ A** (§7), kiểm toán toàn bộ chuỗi hiển thị trong `Screens.cs`, `Overlays.cs`, `Hud.cs`, `Game.cs`, `Economy.cs`, `App.cs`, `L01–L30`.
- **Phạm vi kiểm tra công khai:** 0 tên / 0 URL / 0 câu chép nguyên văn của game khác.

---

## 1. Tám luật ngôn từ áp dụng xuyên suốt

| # | Luật | Quy ước cụ thể cho City Blast |
|---|---|---|
| 1 | **Ít chữ lúc chơi, cá tính dồn vào lúc chờ** | Trong màn chỉ giữ số TNT, `%` và 1 câu ngắn khi cần. Cá tính đội phá dỡ dồn vào **thẻ vào màn** (tên công trình + 1 câu đùa 5–9 từ) và thẻ mở khoá. |
| 2 | **Title Case cho tiêu đề & nút** | Bỏ `.ToUpperInvariant()` đại trà ở ribbon, tiêu đề, nút, moment pill. **CHỮ HOA toàn bộ** chỉ dùng cho tiếng nổ 1 từ (`BLAST!`, `TIMBER!`, `SMASH!`, `CLANG!`, `STRIKE!`) và ký hiệu viết tắt (`TNT`, `Lv.`). |
| 3 | **Nút = động từ 1–2 từ, giá nằm trong nút** | `Play`, `Play On 900`, `Free +3 TNT`, `Try Again`, `Continue`, `Resume`, `Restart`, `Claim`, `Done`, `Reset`, `Restore`. Không viết câu dài trên nút. |
| 4 | **Số thay chữ** | `+3`, `x2`, `4/5`, `Lv.9`, `1 more` (thay vì `"One more"`, `"two"`, `"extra"`). |
| 5 | **Lời mời bán = lợi ích + phạm vi** | Nói thẳng được gì + dùng cho đâu (`Add +3 TNT for this level!`, `x2 Coins`, `+3 TNT now + 1,500 Coins for this level`). Không nói quy trình (`"Watch full ad..."`). |
| 6 | **Không dùng từ tiêu cực** | Bỏ `Out of TNT!`, `OOPS!`, `Fail`, `Lose`, `Didn't budge`. Hết TNT → `Continue?`; chạm nhà xanh → `Watch the Blue!`; bom xịt → `Try a lower spot!`. |
| 7 | **Khẩn cấp chỉ ở chỗ kiếm tiền** | `Limited Time` chỉ đặt trên nút xem quảng cáo `x2 Coins` ở màn thắng; đồng hồ `Limited 48h` chỉ đặt trên Starter Pack trong Shop. Không tạo cảm giác giục giả ở Home/Daily/Chest. |
| 8 | **Mỗi khoảnh khắc 1 câu duy nhất + giá địa phương** | Gom 7 biến thể đặt/nổ về đúng 1 câu chuẩn cho mỗi hành động. Giá IAP lấy từ store theo tiền địa phương (`Services.IAP.PriceLabel`), không cứng `$4.99` (phối hợp `U-117c`). |

**Điểm mạnh của City Blast giữ nguyên (chỉ chỉnh viết hoa & giới hạn hiển thị):**
- `"So Close!"` + `"Only {N}% short of 85%!"` (tạo động lực sát nút).
- `"Hold to See"` (giữ để soi đống đổ nát sau thua).
- `"Next Chest {N}/5"` (mốc rương rõ ràng).
- Tiếng nổ `"TIMBER!"`, `"SMASH!"`, `"CLANG!"`, `"STRIKE!"` (điểm cộng riêng của mình; Bước 2 giới hạn **`≤ 1` lần/đợt nổ**, không đè lên thanh `%`).

---

## 2. Bảng thuật ngữ chốt (Glossary)

| Khái niệm | Đang lệch trong game | Thuật ngữ chốt | Ghi chú nhất quán |
|---|---|---|---|
| Tiền mềm | `Coins` / `coins` / `COINS` | **Coins** (Title Case; viết thường `coins` chỉ trong câu mô tả thường) | Kiểm tra đồng nhất biểu tượng xu vàng `ic-coin-gold` (không lẫn icon sao). |
| Thuốc nổ chính | `TNT` | **TNT** | Luôn viết hoa `TNT`; khi đi với số: `+3 TNT`, `1 TNT`. |
| Vật phẩm hỗ trợ | `BOOSTS` (Home) vs `BOOSTERS` (Shop/Lose/PreLevel) | **Boosters** | Đổi nhãn Home `BOOSTS` → `Boosters` (`Screens.cs:581`) cho khớp 100 % toàn game. |
| Booster 1 (Lv.9) | `Wrecking Ball` / `Ball` | **Wrecking Ball** (ngắn: **Ball**) | Thẻ/Shop dùng tên đầy đủ; dòng gói gọn dùng `+1 Ball`. |
| Booster 2 (Lv.19) | `Safety Net` / `Net` | **Safety Net** (ngắn: **Net**) | Nhất quán tên gọi ở Unlock, HUD, Shop, PreLevel. |
| Booster 3 (Lv.31) | `Sky Strike` / `Strike` | **Sky Strike** (ngắn: **Strike**) | Nhất quán tên gọi ở Unlock, HUD, Shop, PreLevel. |
| Nhà bảo vệ (Lv.15+) | `Blue Building` / `blue building` / `blue` | **Blue Building** | Luôn viết hoa 2 chữ đầu để thành danh từ nhận diện rõ. |
| Rương 5 màn | `CHEST` / `Level Chest` / `NEXT CHEST` | **Level Chest** (nhãn nút: **Chest**; tiến độ: **Next Chest**) | Mốc 5/5: `Chest Ready! +100 Coins`. |
| Quà hàng ngày | `DAILY` / `DAILY FREE GIFT` / `Daily Gift` | **Daily Gift** (nhãn nút Home: **Daily**) | Bỏ chữ `FREE` thừa ở tiêu đề (nút đã ghi `Free`). |
| Cụm 10 màn | `AREA 1 · 1/10` | **Area {A} · {i}/10** | Bỏ chữ hoa toàn bộ. |
| Bậc màn | `LEVEL N` / `HARD LEVEL N` / `BOSS LEVEL N` | **Level {N}** · **Hard Level {N}** · **Boss Level {N}** | Tag ngắn: `Hard`, `Boss`; viết tắt cấp mở khoá: `Lv.{N}`. |
| Gỡ quảng cáo | `NO ADS` / `REMOVE ADS` / `Remove Ads` | **Remove Ads** (nút góc Home gọn: **No Ads**) | Nút nhỏ 72 px ở Home giữ `No Ads` 2 từ ngắn; tiêu đề thẻ Shop/Modal dùng `Remove Ads`. |
| Gói cứu thua | `Fail Offer` (`Economy.cs:54`) / `KEEP PLAYING PACK` (`Overlays.cs:840`) | **Keep Playing Pack** | Bỏ hẳn chữ `Fail` trong cả `Economy.cs` lẫn UI. |
| Gói tiết kiệm xu | `PIGGY BANK` | **Piggy Bank** | Trạng thái: `Full!` / `Ready` / `Min {N}`. |

---

## 3. Bảng chữ theo từng khoảnh khắc (Chuỗi hiện tại → Chuỗi mới)

> Cột **Bước 2** ghi rõ chủ file khi Khai duyệt: **Gemini** (phần nhìn `Screens.cs`/`Overlays.cs`/`Hud.cs`), **Claude** (logic/dữ liệu `Game.cs`/`Economy.cs`/`App.cs` + nối luồng 2 bước `U-117c` & thẻ vào màn).

### 3.1 Mở app & Home & City Map

| Khoảnh khắc | Vị trí (`file:dòng`) | Chuỗi hiện tại | Chuỗi mới đề xuất | Lý do áp luật | Bước 2 |
|---|---|---|---|---|---|
| Splash thương hiệu | `Screens.cs:252` | `S  T  U  D  I  O` | `S  T  U  D  I  O` *(giữ nguyên)* | Là phần đồ hoạ logo HitMaker đã duyệt (`U-100a`/`U-100e`). | Giữ |
| Home — thanh khu vực | `Screens.cs:533, 632` | `AREA {a}  ·  {i}/10` | `Area {a} · {i}/10` | Luật 2 (Title Case). | Gemini |
| Home — 4 nút cạnh | `Screens.cs:569, 570, 580, 581` | `CHEST` / `NO ADS` / `DAILY` / `BOOSTS` | `Chest` / `No Ads` / `Daily` / `Boosters` | Luật 2 (Title Case) + chốt thuật ngữ `Boosters`. | Gemini |
| Home — nút chính | `Screens.cs:591, 638` | `LEVEL {n}` | `Level {n}` | Luật 2 (Title Case). | Gemini |
| Home — mũ nút chính | `Screens.cs:601, 639` | `PLAY` / `HARD` / `BOSS` | `Play` / `Hard` / `Boss` | Luật 2 + 3 (Title Case, 1 từ). | Gemini |
| Home — pill thưởng Hard/Boss | `Screens.cs:616, 654` | `+{c} COINS` | `+{c} Coins` | Luật 2 + 4. | Gemini |
| Home — thanh tab đáy | `Screens.cs:761` | `SHOP` / `HOME` / `MAP` | `Shop` / `Home` / `Map` | Luật 2 (Title Case, tăng viền ở `U-117a`). | Gemini |
| Home — toast chạm rương | `Screens.cs:729` | `Level Chest: {p}/5 levels cleared (+100 coins at 5/5!)` | `Level Chest: {p}/5 — +100 Coins at 5/5!` | Ngắn gọn, ưu tiên số + lợi ích (Luật 4). | Gemini |
| Home — toast hết màn | `App.cs:115` | `More levels soon` | `More levels coming soon!` | Ấm áp, tự nhiên hơn. | Claude |
| City Map — ribbon | `Screens.cs:992` | `CITY MAP` | `City Map` | Luật 2. | Gemini |
| City Map — tag node | `Screens.cs:922` | `HARD` / `BOSS` | `Hard` / `Boss` | Luật 2. | Gemini |
| City Map — nút chơi | `Screens.cs:1010` | `LEVEL {n}` | `Level {n}` | Luật 2. | Gemini |

### 3.2 Thẻ vào màn (MỚI) & Popup trước màn Hard/Boss

| Khoảnh khắc | Vị trí (`file:dòng`) | Chuỗi hiện tại | Chuỗi mới đề xuất | Lý do áp luật | Bước 2 |
|---|---|---|---|---|---|
| **Thẻ vào màn (L1–30)** | *Mới — `Overlays.cs` + `LevelData.cs`* | *(Chưa hiện tên công trình & câu đùa)* | **`{Building Name}`** + **`{1 câu đùa 5–9 từ}`** *(xem §4)* | Luật 1: dồn cá tính đội phá dỡ vào lúc vào màn/trước màn, không spoil lời giải. | Claude + Gemini |
| Popup trước màn — ribbon | `Overlays.cs:1355` | `HARD LEVEL {n}` / `BOSS LEVEL {n}` | `Hard Level {n}` / `Boss Level {n}` | Luật 2. | Gemini |
| Popup trước màn — thưởng | `Overlays.cs:1387` | `REWARD +{c} COINS` | `Reward +{c} Coins` | Luật 2 + 4. | Gemini |
| Popup trước màn — phụ đề | `Overlays.cs:1394` | `Pick Your Boosters` / `Boosters unlock at Lv.9` | `Select Boosters:` / `Boosters unlock at Lv.9` | Ngắn gọn, khớp hành động chọn. | Gemini |
| Popup trước màn — nút chơi | `Overlays.cs:1405` | `PLAY` | `Play` | Luật 2 + 3 (động từ 1 từ; màu xanh lá ở `U-117b`). | Gemini |
| Popup trước màn — ô khoá | `Overlays.cs:1452` | `Lv.{n}` | `Lv.{n}` *(giữ nguyên)* | Đã ngắn gọn, đúng Luật 4. | Giữ |
| Popup trước màn — toast khoá | `Overlays.cs:1436`, `Game.cs:983` | `Unlocks at Level {n}` | `Unlocks at Lv.{n}` | Luật 4 (thống nhất `Lv.{n}`). | Gemini + Claude |

### 3.3 Đang chơi — HUD, Hướng dẫn & Tương tác (Gom 7 biến thể → 1 câu chuẩn/khoảnh khắc)

| Khoảnh khắc | Vị trí (`file:dòng`) | Chuỗi hiện tại | Chuỗi mới đề xuất | Lý do áp luật | Bước 2 |
|---|---|---|---|---|---|
| HUD — nhãn màn trên cùng | `Hud.cs:142` | `LEVEL {n}` / `HARD · LV {n}` / `BOSS · LV {n}` | `Level {n}` / `Hard · Lv.{n}` / `Boss · Lv.{n}` | Luật 2 + 4. | Gemini |
| HUD — nút nổ | `Hud.cs:236, 429` | `BLAST!` / `BLAST` | `BLAST!` *(khi sẵn sàng)* · `BLAST` *(chưa đặt)* | Ngoại lệ Luật 2: tiếng nổ 1 từ giữ CHỮ HOA. | Giữ |
| HUD — banner đầu màn Hard/Boss | `Hud.cs:560, 583` | `Hard!` / `Boss!` + `+50 COINS` / `+100 COINS` | `Hard!` / `Boss!` + `+50 Coins` / `+100 Coins` | Giữ Title Case của banner; sửa `COINS` → `Coins`. | Gemini |
| HUD — gợi ý đáy (Plan) | `Hud.cs:212, 385` | `Tap building to place TNT` | `Tap to place TNT` | **Chốt 1 câu duy nhất cho đặt TNT** (Luật 8). | Gemini |
| HUD — gợi ý đáy (Ball armed) | `Hud.cs:370` | `Tap building to swing!` | `Tap to Swing` | **Chốt 1 câu duy nhất cho Ball** (khớp `Game.cs:999,1075`). | Gemini |
| HUD — gợi ý đáy (Strike armed) | `Hud.cs:374` | `Tap building to strike!` | `Tap to Strike` | **Chốt 1 câu duy nhất cho Strike** (khớp `Game.cs:1000,1076`). | Gemini |
| HUD — gợi ý đáy (Net armed) | `Hud.cs:379` | `Net armed — tap BLAST!` / `Net armed — place TNT!` | `Net Ready — Tap BLAST!` / `Net Ready — Place TNT` | Tự nhiên hơn `"armed"`, Title Case. | Gemini |
| HUD — tua nhanh | `Hud.cs:267` | `3×` | `3×` *(giữ nguyên)* | Số thay chữ (Luật 4). | Giữ |
| HUD — tiếng nổ / va chạm | `Game.cs:763, 1117, 1143` | `TIMBER!` / `SMASH!` / `CLANG!` / `STRIKE!` | `TIMBER!` / `SMASH!` / `CLANG!` / `STRIKE!` *(giữ nguyên; **≤ 1 lần/đợt**)* | Ngoại lệ Luật 2 + chống trùng đè `%`. | Claude (cap ≤ 1) |
| L1 Tutor — bước 1 | `Game.cs:333` | `Tap to place TNT!` | `Tap to place TNT` | Gom về đúng 1 câu đặt TNT chuẩn (Luật 8). | Claude |
| L1 Tutor — bước 2 | `Game.cs:353` | `One more TNT!` | `Place 1 more TNT` | Luật 4 (số `1` thay chữ `"One"`). | Claude |
| L1 Tutor — bước 3 (luân phiên) | `Game.cs:367, 371` | `Or tap BLAST!` / `Double-tap the TNT!` | `Tap BLAST!` / `Double-tap TNT` | Ngắn gọn, bỏ `"Or"` / `"the"`, đúng Luật 8. | Claude |
| Moment pill — L10–14 nhiều đợt | `Economy.cs:95`, `Overlays.cs:1573` | `BLAST AGAIN!` *(bị `.ToUpperInvariant()`)* | `Blast Again!` *(bỏ `.ToUpperInvariant()`)* | Luật 2 (Title Case). | Gemini |
| Moment pill — L16–19 xoay | `Economy.cs:98`, `Overlays.cs:1573` | `SWIPE TO TURN` *(bị `.ToUpperInvariant()`)* | `Swipe to Turn` *(bỏ `.ToUpperInvariant()`)* | Luật 2 (Title Case). | Gemini |
| Toast — chạm hụt / chưa đặt bom | `Game.cs:327, 691` | `Tap the building` / `Tap a building` | `Tap the Building` | Gom 2 biến thể thành 1 câu chuẩn (Luật 8). | Claude |
| Toast — nổ chưa đủ, còn đợt | `Game.cs:912` | `Hit what still stands.` | `Keep Blasting!` | Tích cực, ngắn gọn, đồng bộ nhịp với `Blast Again!`. | Claude |
| Toast — bom không xê dịch | `Game.cs:888` | `Didn't budge. Try another spot.` | `Try a lower spot!` | Luật 6: bỏ phủ định tiêu cực `"Didn't budge"`. | Claude |
| Toast — vừa nhận cứu trợ TNT | `Game.cs:965` | `+{n} TNT! Tap the building` | `+{n} TNT Ready!` | Ngắn gọn, HUD đã hiện `Tap to place TNT`. | Claude |
| Toast — bật/tắt Safety Net | `Game.cs:992` | `Safety Net up on BLAST · catches rubble, not buildings` / `Safety Net off` | `Safety Net Ready` / `Safety Net Off` | Cắt câu giải thích dài 55 ký tự trong lúc chơi (Luật 1). | Claude |
| Toast — bật Net ở màn không nhà xanh | `Game.cs:1006` | `Nothing to protect on this level` | `No Blue Building here` | Thuật ngữ chốt `Blue Building`, ngắn hơn. | Claude |
| Toast — bật Ball / Strike | `Game.cs:999, 1000, 1075, 1076` | `Tap to swing` / `Tap a building` | `Tap to Swing` / `Tap to Strike` | Khớp 100 % với gợi ý đáy HUD (Luật 8). | Claude |
| **Chạm nhà xanh** (toast) | `Game.cs:532, 1082` | `Protected! Hands off.` | `Keep Blue Safe!` | Tích cực, nhắc thẳng màu `Blue` dễ hiểu trong <1 s. | Claude |

### 3.4 Màn kết thúc — Chạm nhà xanh / Hết TNT / Lời mời bán

| Khoảnh khắc | Vị trí (`file:dòng`) | Chuỗi hiện tại | Chuỗi mới đề xuất | Lý do áp luật | Bước 2 |
|---|---|---|---|---|---|
| Ribbon — chạm nhà xanh | `Game.cs:904`, `Overlays.cs:603` | `OOPS!` | `Watch the Blue!` | Luật 6: bỏ `OOPS!`, gọi rõ nguyên nhân. | Claude + Gemini |
| Pill lý do — chạm nhà xanh | `Overlays.cs:657` | `Blue Building Damaged!` | `Keep the Blue Building standing!` | Luật 6: chuyển từ báo lỗi sang hướng dẫn tích cực. | Gemini |
| Ribbon — hết TNT (sát nút ≤10 %) | `Overlays.cs:603` | `SO CLOSE!` | `So Close!` | Luật 2 (Title Case) + giữ điểm mạnh của mình. | Gemini |
| Ribbon — hết TNT (chưa sát) | `Overlays.cs:603` | `OUT OF TNT!` | `Continue?` | Luật 6: bỏ `"OUT OF TNT!"` tiêu cực. | Gemini |
| Nhãn màn & thưởng | `Overlays.cs:623, 636` | `LEVEL {n}` · `HARD · +{c}` / `BOSS · +{c}` | `Level {n}` · `Hard · +{c}` / `Boss · +{c}` | Luật 2. | Gemini |
| Dòng sát ngưỡng | `Overlays.cs:705` | `Only {s}% short of 85%!` | `Only {s}% short of 85%!` *(giữ nguyên)* | Điểm mạnh đã chuẩn Title/Sentence + số rõ. | Giữ |
| **Lời mời cứu bằng xu** (nút chính bước 1 `U-117c`) | `Overlays.cs:808, 820` | `+{n} TNT` + pill `900` | `Play On {cost}` *(kèm phụ đề trên nút/thẻ: `Add +{n} TNT for this level!`)* | Luật 3 + 5: nút động từ + giá trong nút, lợi ích + phạm vi rõ. | Gemini + Claude |
| **Lời mời cứu bằng quảng cáo** | `Overlays.cs:760, 764, 783` | `FREE +{n} TNT` · toast `Watch full ad for +{n} Free TNT` | Nút: `Free +{n} TNT` · phụ đề: `Add +{n} TNT for this level!` · toast huỷ: `Finish video for +{n} TNT` | Luật 2 + 5 (nhấn lợi ích, bỏ `"Watch full ad"` cứng nhắc). | Gemini |
| **Gói bán khi thua (IAP)** | `Economy.cs:54`, `Overlays.cs:834, 840, 869, 871` | `Fail Offer` / `KEEP PLAYING PACK` / `+{n} TNT · KEEP GOING!` / `+{c} Coins + 1 Ball` / `$4.99` | Tiêu đề banner: `Special Offer` · lợi ích: `Free +{n} TNT for this level!` · kèm `+1,500 Coins` (+ `1 Ball`) · giá: `{localPrice}` | Luật 5 + 6 + 8: bỏ `Fail`, nói rõ lợi ích + phạm vi `"for this level"`, lấy giá địa phương (`U-117c`). | Claude + Gemini |
| Dải booster trên thẻ thua | `Overlays.cs:898` | `BOOSTERS` | `Boosters` | Luật 2. | Gemini |
| Nút chơi lại (Bước 2 sau khi đóng `X` ở `U-117c`) | `Overlays.cs:940` | `TRY AGAIN` | `Try Again` | Luật 2 + 3. | Gemini |
| Bỏ qua màn đã thắng | `Overlays.cs:950` | `Skip for Now` | `Skip` | Luật 3 (1–2 từ). | Gemini |
| Soi lại bãi đổ | `Overlays.cs:963, 969–971, 1520` | `HOLD TO SEE` · khi giữ: `Blue Building hit · protect blue!` / `{p}% · need 85%` | `Hold to See` · khi giữ: `Keep Blue Building safe!` / `{p}% · Goal 85%` | Luật 2 + giữ điểm mạnh `Hold to See`. | Gemini |

### 3.5 Màn Thắng (Win)

| Khoảnh khắc | Vị trí (`file:dòng`) | Chuỗi hiện tại | Chuỗi mới đề xuất | Lý do áp luật | Bước 2 |
|---|---|---|---|---|---|
| Dấu đóng pha 1 | `Overlays.cs:241` | `CLEARED!` | `Well Done!` *(hoặc `Level Cleared!` ngoài khung ở `U-117b`)* | Khen 2 từ ấm áp, Title Case (Luật 2). | Gemini |
| Tiêu đề thẻ thắng | `Overlays.cs:297` | `LEVEL {n} CLEARED!` | `Level {n} Cleared!` | Luật 2 (Title Case). | Gemini |
| Pill thưởng Hard/Boss | `Overlays.cs:311` | `HARD REWARD · +{c}` / `BOSS REWARD · +{c}` | `Hard Reward · +{c}` / `Boss Reward · +{c}` | Luật 2. | Gemini |
| Tiến độ rương | `Overlays.cs:340, 343` | `NEXT CHEST` / `+100 CHEST UNLOCKED!` · `{p} / 5` | `Next Chest` / `Chest Ready! +100` · `{p}/5` | Luật 2 + 4 (giữ `Next Chest`). | Gemini |
| Toast mở rương 5/5 | `Game.cs:930` | `Level Chest Unlocked: +100 Bonus Coins!` | `Level Chest! +100 Coins` | Ngắn gọn 1 dòng dải trời. | Claude |
| Pill hẹn mở khoá kế | `Overlays.cs:33, 39` | `Next unlock: {nm} at Lv.{at}` | `Next: {nm} at Lv.{at}` | Gọn hơn ở màn 393 px, giữ đủ thông tin. | Gemini |
| **Nút quảng cáo nhân xu** | `Overlays.cs:407, 408, 419, 422, 440` | Nút: `×2 +{c}` → `CLAIMED` · toast: `2x Bonus Claimed: +{c} extra coins!` / `Watch full ad to claim 2x bonus` | Nhãn trên nút: **`Limited Time`** · Nút: **`x2 Coins`** *(hoặc `x2 +{c}`)* → `Claimed` · toast: `+{c} Bonus Coins!` / `Finish video for x2 Coins` | Luật 5 + 7: khẩn cấp `Limited Time` đặt đúng chỗ kiếm tiền; lợi ích trực diện `x2 Coins` (giữ bội `x2`, đổi `x3` chờ Khai chốt economy). | Gemini |
| Nút đi tiếp | `Overlays.cs:453` | `NEXT LEVEL` | `Continue` *(hoặc `Next Level` — Title Case)* | Luật 2 + 3 (khuyến nghị `Continue` 1 từ ngang kích thước nút `x2 Coins` ở `U-117b`). | Gemini |

### 3.6 Thẻ Mở Khoá & Thẻ Giới Thiệu Vật Liệu / Cơ Chế

| Khoảnh khắc | Vị trí (`file:dòng`) | Chuỗi hiện tại | Chuỗi mới đề xuất | Lý do áp luật | Bước 2 |
|---|---|---|---|---|---|
| Thẻ New — ribbon | `Overlays.cs:1091` | `NEW: {NAME}` | `New: {Name}` | Luật 2 (Title Case; không bị tràn ribbon ở `New: Blue Building`). | Gemini |
| Thẻ New — dòng mô tả | `Overlays.cs:1060–1065` | Brick/Concrete/Barrels: *(trống)* · Blue Building: `Protect it — keep it standing!` · Steel: `Super strong — break the joints!` · mặc định: `Tap to place, then BLAST!` | Brick/Concrete/Barrels: *(giữ trống theo luật không spoil của Khai)* · Blue Building: `Keep it standing!` · Steel: `Extra tough!` *(không spoil "break the joints")* · mặc định: `Tap to place TNT` | Luật 1 + 8 + luật không nhắc lời giải của Khai. | Gemini |
| Thẻ New — nút đóng | `Overlays.cs:1126` | `GOT IT` | `Continue` *(hoặc `Got It`)* | Luật 2 + 3. | Gemini |
| Thẻ Unlock Booster — ribbon & phụ đề | `Overlays.cs:1160, 1177` | `{NAME}` *(ALL CAPS)* + `UNLOCKED!` | `New Booster!` *(ribbon)* + `{Name}` *(dưới hình)* | Luật 2, tránh lặp 2 chữ hoa to cạnh nhau. | Gemini |
| Thẻ Unlock Booster — mô tả 1 dòng | `Economy.cs:68–70` | `Smash a whole chunk.` / `Catches flying rubble.` / `Drop it from the sky.` | `Smash a whole chunk!` / `Catches flying rubble!` / `Drop a blast from above!` | Giữ ngắn 3–5 từ, giàu năng lượng. | Claude |
| Thẻ Unlock Booster — nút nhận | `Overlays.cs:1189` | `CLAIM ×2` | `Claim x2` | Luật 2 + 3 + 4. | Gemini |
| Popup mua thêm Booster (`GetMore`) | `Overlays.cs:1225, 1293, 1296, 1300, 1313, 1323, 1331` | `{NAME}` · `+1 FREE` · `Free +1 used this level` · `Not now` · toast `Watch full ad for +1 {name}` / `+{n} {name} (Ad Reward)!` | `{Name}` *(Title Case)* · nút RV: `Free +1` · đã dùng: `Used for this level` · đóng: `Not Now` · toast: `Finish video for +1 {name}` / `+1 {name}!` | Luật 2 + 3 + 5 (bỏ `(Ad Reward)` kỹ thuật). | Gemini |

### 3.7 Quà Ngày, Cửa Hàng (Shop), Cài Đặt & Tạm Dừng

| Khoảnh khắc | Vị trí (`file:dòng`) | Chuỗi hiện tại | Chuỗi mới đề xuất | Lý do áp luật | Bước 2 |
|---|---|---|---|---|---|
| Quà ngày — toast nhận / đã nhận | `Screens.cs:735, 741` | `Daily Gift: +100 Coins!` / `Daily gift claimed! Come back tomorrow.` | `Daily Gift: +100 Coins!` / `Claimed today — see you tomorrow!` | Nhẹ nhàng, thống nhất `Daily Gift`. | Gemini |
| Shop — ribbon & tiêu đề mục | `Screens.cs:1219, 1227, 1384, 1434, 1499` | `SHOP` · `SPECIAL OFFERS` · `BUNDLES` · `BOOSTERS` · `COIN PACKS` | `Shop` · `Special Offers` · `Bundles` · `Boosters` · `Coin Packs` | Luật 2 (Title Case). | Gemini |
| Shop — Daily Gift | `Screens.cs:1241, 1242, 1246` | `DAILY FREE GIFT` · `+100 Coins every day` · `FREE` / `CLAIMED` | `Daily Gift` · `+100 Coins every day` · `Free` / `Claimed` | Luật 2 + bỏ chữ `FREE` trùng. | Gemini |
| Shop — Starter Pack | `Screens.cs:1257, 1273, 1277, 1280, 1759` | `STARTER PACK` · `LIMITED 48H` · `ENDS {t}` / `ENDED` · `{c} Coins + 2× each unlocked Booster` | `Starter Pack` · `Limited 48h` · `Ends {t}` · `{c} Coins + 2× Boosters` | Luật 2 + 7 (giữ đồng hồ vì là gói IAP). | Gemini |
| Shop — Remove Ads | `Screens.cs:573, 576, 1310, 1311, 1317, 1323`, `Overlays.cs:2157–2163` | `REMOVE ADS` · `No popup ads forever!` / `Active — popup ads removed` · `OWNED` · `Remove Ads activated!` | `Remove Ads` · `No pop-up ads forever` / `Active` · `Owned` · `Ads Removed!` | Luật 2 + gọn chữ. | Gemini |
| Shop — Piggy Bank | `Screens.cs:1350, 1351, 1362, 1366, 1376, 1378` | `PIGGY BANK` · `{p} / {cap} Coins saved` · `FULL!` / `READY` · `{min} MIN` · toast `Clear levels to fill Piggy Bank...` | `Piggy Bank` · `{p}/{cap} Coins` · `Full!` / `Ready` · `Min {min}` · toast `Clear levels to fill ({p}/{min})` | Luật 2 + 4. | Gemini |
| Shop — Bundles & Coin Packs | `Screens.cs:1387, 1389, 1408, 1409, 1411, 1416–1420, 1463, 1470, 1479, 1545–1546` | `DEMOLITION PACK` / `MEGA PACK` / `BOOSTER BUNDLE` · `POPULAR` / `BEST VALUE` / `COIN DEAL` · `OWNED: {n}` / `UNLOCKS LV.{n}` · `Not enough coins` | `Demolition Pack` / `Mega Pack` / `Booster Bundle` · `Popular` / `Best Value` / `Coin Deal` · `Owned: {n}` / `Lv.{n}` · `Need More Coins` | Luật 2 + 4 + 6. | Gemini |
| Shop — Khôi phục giao dịch | `Screens.cs:1557, 1736, 1743, 1748, 1749` | `RESTORE PURCHASES` · `Purchases restored (No Ads active)!` / `No prior purchases found.` / `Store unavailable — please try again later.` | `Restore Purchases` · `Purchases Restored!` / `No purchases to restore` / `Store unavailable. Try again soon.` | Luật 2 + gọn gàng. | Gemini |
| Cài đặt (Settings) | `Screens.cs:1078, 1095–1103, 1111, 1133, 1187, 1190, 1194, 1197` | `SETTINGS` · `Sound`/`Music`/`Vibration`/`Booster confirmation`/`Reduce motion` · `DONE` · `Restart from Level 1` · `CANCEL` / `RESET` | `Settings` · `Sound`/`Music`/`Vibration`/`Confirm Boosters`/`Reduce Motion` · `Done` · `Reset Progress` · hộp xác nhận: `Reset All Progress?` / `Levels, Coins, and Boosters will reset.` / `Cancel` / `Reset` | Luật 2 + 3 + thuật ngữ chốt. | Gemini |
| Tạm dừng (Pause) | `Overlays.cs:1001, 1018–1022, 1031, 1033, 1038` | `PAUSED` · `RESTART` / `HOME` / `RESUME` | `Paused` · `Restart` / `Home` / `Resume` | Luật 2 + 3. | Gemini |

### 3.8 Chuỗi thử nghiệm / Sandbox (Kiểm tra tách khỏi bản phát hành)

Các chuỗi sau **chỉ tồn tại cho QA/Editor/Mock** và **KHÔNG bao giờ được xuất hiện trên bản TestFlight/App Store phát hành**:
- `Screens.cs:1562, 1672, 1689, 1693, 1705, 1722, 1748–1749`: `"Sandbox Mock IAP · No real charge"`, `"SANDBOX IAP"`, `"SIMULATE BUY"`, `"[Mock] ..."`.
- `Overlays.cs:151, 174, 188, 1957, 1969, 1993, 2013, 2112, 2124, 2135`: `"SANDBOX AD"`, `"REWARDED · ..."`, `"INTERSTITIAL · POST-WIN · LV.{n}"`, `"COMPLETE AD"`.
- **Lưu ý Bước 2:** Khi gắn SDK thật / build phát hành (`!UNITY_EDITOR && !DEVELOPMENT_BUILD`), xác minh toàn bộ nhánh Mock bị chặn và `footNote` ở Shop chỉ hiện `"Secure store checkout"` (hoặc ẩn hẳn).

---

## 4. 30 câu thẻ vào màn L1–L30 (Tên công trình + 1 câu đùa đội phá dỡ)

- **Quy chuẩn kiểm tra:** Đủ `30/30` màn (`L01–L30`); mỗi câu **`6–7` từ** (nằm gọn trong khung **5–9 từ**); tiếng Anh tự nhiên; đậm chất đội phá dỡ thành phố; **0 nhắc lời giải** (không nhắc chân/cột/xoay/lưới/thùng đỏ/toà xanh/đợt 2); **0 chép câu của Đối thủ A**.
- **Cách hiển thị đề xuất (Bước 2):** Hiện ngắn `~1.8–2.2 s` lúc chuyển cảnh vào màn (hoặc ngay dưới ribbon popup Trước màn ở màn Hard/Boss, chạm để bỏ qua nếu muốn).

| Màn | Bậc | Tên công trình (`LevelData.name`) | Câu đùa đội phá dỡ (5–9 từ) | Số từ |
|---|---|---|---|---|
| L01 | T | **Pillar Stage** | Hard hats on. First job starts now. | 7 |
| L02 | T | **Spire Belfry** | Time to ring out the old bell. | 7 |
| L03 | N | **Clock House** | Looks like somebody's time is finally up. | 7 |
| L04 | N | **Pile Light** | Last shift for the old coastal beacon. | 7 |
| L05 | N | **Red Barn** | Pack the hay. This barn is retiring. | 7 |
| L06 | N | **Leaning Bell** | It already started leaning. We just help. | 7 |
| L07 | N | **Mill Chimneys** | No more smoke from these old stacks. | 7 |
| L08 | **Hard** | **Star Fort** | Thick walls. Big job. Bring extra grit. | 7 |
| L09 | N | **Wedge Tower** | Sharp angles, big drop, clean new skyline. | 7 |
| L10 | N | **Twin Bridge** | Two spans, one crew, zero traffic left. | 7 |
| L11 | N | **Clock Spire** | Strike twelve, then clear the whole square. | 7 |
| L12 | N | **Tiered Pagoda** | Five roofs up, one smooth sweep down. | 7 |
| L13 | N | **Deco Steps** | Vintage glamour meets modern demolition day. | 6 |
| L14 | **Hard** | **Dome Opera** | Final curtain call for the grand hall. | 7 |
| L15 | N | **Fire Hall** | Old station out. Keep the block tidy. | 7 |
| L16 | N | **Terminus Hotel** | Last guests checked out. Wrecking crew in. | 7 |
| L17 | N | **Brewery Yard** | Last call at the yard. Clear house. | 7 |
| L18 | **Hard** | **Gate Keep** | Medieval stone meets a very busy morning. | 7 |
| L19 | N | **Granary Wharf** | Empty the docks and watch the dust. | 7 |
| L20 | **Boss** | **Twin Spire Minster** | Two giant spires. One legendary crew finish. | 7 |
| L21 | N | **Pilotis Tower** | Modern concrete, classic wrecking crew attitude. | 6 |
| L22 | N | **Shell Hall** | Great acoustics for a really loud morning. | 7 |
| L23 | N | **Teal Curtain** | Shining glass facade, ready for a makeover. | 7 |
| L24 | **Hard** | **Civic Steps** | City hall approved the permit this morning. | 7 |
| L25 | N | **Tram Depot** | End of the line for line five. | 7 |
| L26 | N | **Harbour Control** | Cranes up, crew ready, harbour tower down. | 7 |
| L27 | N | **Crown Exchange** | The market just closed. Clear the floor. | 7 |
| L28 | **Hard** | **Tank Farm** | Industrial strength job. Handle with serious care. | 7 |
| L29 | N | **Car Park Tower** | All cars cleared out. Lot closes permanently. | 7 |
| L30 | **Boss** | **Lift Bridge** | Final bridge goes down. Big boss day. | 7 |

---

## 5. Câu hỏi chốt nhanh cho Khai trước khi chạy Bước 2

1. **Nút đi tiếp màn thắng:** Khai thích **`Continue`** (1 từ gọn, cân xứng nút `x2 Coins`) hay giữ **`Next Level`** (Title Case)?
2. **Thẻ vào màn L1–30:** Hiện dạng dải tiêu đề nhỏ tự mờ sau `2.0 s` lúc camera mở màn (`CameraRig.Opening`, không làm chậm người chơi), hay thẻ chắn ngắn chạm để đóng? *(Khuyến nghị: dải tiêu đề tự mờ đồng bộ nhịp `Opening` 1.8 s — không thêm thao tác bấm.)*
3. **Bội số nút quảng cáo màn thắng:** Bảng trên giữ nguyên **`x2 Coins`** theo economy hiện tại (chỉ thêm nhãn `Limited Time`); nếu Khai muốn đổi lên `x3 Coins` thì sẽ chốt riêng ở phần economy.
4. **Hàng chữ trong `L1–L30`:** Có câu nào Khai muốn đổi giọng vui/ngầu hơn không? Duyệt xong là Gemini + Claude áp ngay ở Bước 2.
