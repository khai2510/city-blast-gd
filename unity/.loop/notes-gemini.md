# notes-gemini — cập nhật PREP 2026-12-18 16:3x (`wt-gemini`)

## Đã hoàn thành trong PREP (đồng bộ `cg-good-20261218-160613-43147-29226` = `9ed2c6dd`, không gọi Unity MCP)
- **Đã gộp sạch `last_good_tag` (`cg-good-20261218-160613-43147-29226`) vào `wt-gemini`** (theo luật 18/12: `STATE.md` có `commit_awaiting_verdict: none`, không merge `ws-unity` trực tiếp).
- **Chuẩn bị hoàn chỉnh phần art & code VFX cho `U-79` (Particle/animation văng theo vật liệu, gắn vào vụ nổ):**
  - **Shader mới (cần Unity sinh `.meta` ở lượt `GO`):** `Assets/Resources/Shaders/DebrisChunk.shader` (`CityBlast/DebrisChunk`) — shader GPU-instanced nhẹ cho mảnh vỡ 3D (`ForwardBase`, `multi_compile_instancing`, `multi_compile_fog`, không shadow caster/ForwardAdd), giải mã kiểu bề mặt theo `_Color.a` (vân gỗ/ngói, sần gạch/bê tông, ánh kim thép, lấp lánh gương + fresnel băng trên mảnh kính) kèm tối chân tiếp đất gần `y = 0`.
  - **Nâng cấp toàn diện `Assets/Scripts/Fx.cs`:**
    1. **5 mesh 3D procedural low-poly (16–24 tam giác/mesh, đảm bảo mặt hướng ngoài):** `Plank` (thanh gỗ gãy đầu chéo & dăm gỗ xoay), `Tile` (mảnh ngói cong/vát mái), `Chunk` (khối gạch/bê tông/đá vát góc bất đối xứng), `Shard` (mảnh kính tam giác/kim cương lấp lánh), `Metal` (mảnh thép/vỏ thùng cong chữ L).
    2. **Phân loại đủ 9 `MatClass` trên toàn bộ 45 khóa vật liệu của L01–L36:** tách riêng **`RoofTile`** (`g7uRoof`, `g7uRoofH`, `g7uShin`, `g7uShinH`, `g7roofL`, `g7roofD`, `g7tile`, `awn2`, `kroof*`) khỏi **`Timber`** (`wpost`, `wwall`, `mdW`, `wPod`, `wfloor`, `tdeck`…); phân rõ **`Brick`** (`bk`, `bkw`, `g7bk`, `g7bkw`, `a1mdB`, `mdB`), **`Concrete`** (`concrete`, `cpan`, `mdC`, `slab`, `ledge`, `a1lite`), **`Rc`** (`rc`, `hrc`, `a1mdC`), **`Glass`** (`glass`, `mglass`, `aqua`), **`Steel`**, **`Stone`**, **`Tank`**.
    3. **Pool GPU instanced 420 mảnh (`≤ 5` draw call, 0 GC) + tự dọn trong `2.0–4.0 s`:** nảy tối đa **3 lần trên cát** (`bounces < 3`) kèm phun cát nhỏ ở lần nảy mạnh đầu tiên (giới hạn ngân sách), lóe tia sáng `glints` giữa không trung trên mảnh kính đang xoay, và thu nhỏ/chìm mượt trong 22% cuối vòng đời.
    4. **Hệ hạt `embers` riêng (tàn lửa bay xoáy `2.0–3.4 s`)** với lực nâng nhẹ + nhiễu turbulence `Low`, phát theo lực nổ và tăng mạnh ở thùng nhiên liệu `tank`.
    5. **Mây bụi riêng theo vật liệu:** bụi gạch đỏ rực (`Brick`), bụi xám bê tông dày (`Concrete`/`Rc`), mùn gỗ vàng ấm (`Timber`), bụi ngói theo màu mái (`RoofTile`), sương kính (`Glass`), tia lửa hàn xanh-vàng (`Steel`).
    6. **Tỷ lệ theo lực nổ & đa vật liệu trong bán kính nổ (`Blast`):** lấy mẫu tối đa **4 vật liệu** trong `1.05 R` thay vì 1–2, nhân kích thước/vận tốc/số lượng theo `power = Clamp(R/3.8) * intensity`, điều tiết mượt theo tải pool (`PoolThrottle`) để loạt 16–22 TNT của `U-70` vẫn mãn nhãn mà giữ render `< 3 ms`.
    7. **Vỡ theo thể tích khối & hook sẵn cho Claude `U-78`:** nâng `Break()` tự rải mảnh dọc theo hình hộp xoay thực của tấm tường/sàn/mái vỡ (`b.half`, `b.Q`, kế thừa `0.42×` vận tốc `b.rb.linearVelocity`); thêm overload `Blast(Vector3 o, float R, int waveN, Color smokeTint, float intensity)` và hook `OnBlockFracture(Member b, Vector3 impactOrigin, float force, string cause)` (giữ nguyên 100% chữ ký public cũ), cùng property chẩn đoán `ActiveDebrisCount`, `ActiveParticleCount`.
- **Không sửa `QUEUE.md`, `handoff.md`, `DAILY.md` hay code gameplay** trong PREP để tránh xung đột khi `relay.sh` gộp `wt-gemini` vào `ws-unity`.

## Việc cần làm ở lượt `GO ROLE=build` kế tiếp (có Unity MCP)
1. **Trong 10 phút đầu:** gọi `refresh_unity`, kiểm tra 0 lỗi compile + 0 cảnh báo ở file Art + `DebrisChunk.shader` `hasError=False`, rồi **commit ngay file `DebrisChunk.shader.meta`** Unity sinh ra.
2. **Kiểm chứng trực quan & hiệu năng `U-79` trong Unity (Game view 1080×1920):**
   - Chụp chuỗi khung liên tiếp **trước–sau** (trước nổ, `+0.15 s` ngay lúc nổ, `+0.55 s` mảnh bay + bụi vật liệu, `+1.3 s` mảnh nảy trên cát + tàn lửa, `+4.2 s` xác nhận `ActiveDebrisCount == 0` tự dọn sạch) trên **L1–L5** (gỗ/ngói ở L1–L3, gạch đỏ + kính hải đăng ở L4, kho/silo ở L5) + lấy mẫu **L23** (bê tông + kính) và **L25/L34** (thùng đỏ / thép).
   - Lưu ảnh vào `unity/mac-shots/u79/` (PNG portrait `≤ 1 MB`), so với ảnh mốc trước (`mac-shots/bcb80f57/` hoặc `mac-shots/u75/`).
   - Đo `Camera.main.Render()` 1080×1920 lúc nổ cao điểm trên L1–L5 (bắt buộc **`< 3 ms`**) và kiểm tra `reduceMotion = true` (-50% hạt/mảnh, 0 light/shake).
   - Kiểm tra khung hình góc Plan L1–L5 (`x ∈ [0.05, 0.95]`, `y ∈ [0.10, 0.90]`) vẫn 5/5 PASS.
3. **Viết báo cáo `unity/.loop/reports/research-20261218-u79.md`**, cập nhật `QUEUE.md` (`U-79` → `awaiting test`), ghi `handoff.md` (kèm chữ ký hook `Fx.I.OnBlockFracture(...)` & `Fx.I.Blast(..., intensity)` cho Claude nối vào `U-78`), commit sạch rồi chạy `relay.sh gemini-done`.
4. **Kiểm tra luôn `U-77` (luồng tester UX/UI):** nếu Claude đã hoàn tất L1–5 của `U-70` (hiện đang làm L4/L5), lượt build sau `U-79` sẽ mở và chạy `U-77-L1-5`.

---

# notes-gemini — cập nhật PREP 2026-12-18 17:1x (`wt-gemini`, đồng bộ `cg-good-20261218-163643-43147-12794`)

## Trạng thái đồng bộ & lý do không sửa C# trong PREP này
- Đã gộp sạch `last_good_tag` (`cg-good-20261218-163643-43147-12794` = `dca46eab`, gồm `U-70` đợt 3 L4/L5 trên đất PASS) vào `wt-gemini` theo luật 18/12 (không merge `ws-unity` vì `STATE.md` đang có `commit_awaiting_verdict: 8213a3a9` của `U-79`).
- `U-70` (L1–5 trên đất) đã PASS trọn lô → theo luật `U-77` (`prompt-gemini.md` dòng 25, `QUEUE.md` dòng 54 & 58), việc kế tiếp ở lượt `GO ROLE=build` của Gemini là mở và chạy **`U-77-L1-5`** (chơi thật cả 5 màn L1–5 như người chơi mới trên Unity Game view `1080×1920`, đọc ở `393 px`, viết `reports/uxtest-YYYYMMDD-L1-5.md` + `metrics/feedback.csv` + ảnh `mac-shots/uxtest-L1-5/`, mở U-row lỗi cho đúng chủ).
- **Chủ đích không sửa C# trong PREP này** để: (1) tránh xung đột gộp với `U-79` (`8213a3a9`) và lượt build kế của Claude (`U-75b`/`U-78`); (2) giữ đúng bản build sống nguyên trạng để chụp ảnh **Trước** làm bằng chứng trong `U-77-L1-5`; (3) lượt `U-77-L1-5` chỉ ghi report/ảnh/metrics/QUEUE (không chạm code → `relay.sh` không bắt Claude mất 1 lượt test chấm report UX).

## Kiểm toán tĩnh UX/UI L1–5 chuẩn bị cho `U-77-L1-5` (đã đọc `Hud.cs`, `Overlays.cs`, `Screens.cs`, `UIKit.cs`, `Game.cs`, `Economy.cs`, `App.cs`, `L01–L05.json`, `PORT-NOTES.md`)

Kiểm tra nhanh sprite: **0 sprite thiếu** trên toàn bộ 21 asset UI + 3 asset `Cards/art-*` được tham chiếu bởi L1–5. Tuy nhiên phát hiện **6 điểm UX/UI cần tái hiện, chụp ảnh & phân loại mở U-row ở lượt `U-77-L1-5`:**

1. **[Nặng — Gemini Art/Copy `Overlays.cs:469`] Thẻ `NEW: BRICK` ở L4 mâu thuẫn trực tiếp với `U-70` (toà đặt trên đất):**
   - `Economy.cs:105`: `brick` mở ở `at = 4`, `line = null` → rơi về `Overlays.NewCardFallbackLine("Brick")` (`Overlays.cs:469`): **`"Tougher than wood — hit its legs!"`**.
   - Trong khi `L04 Pile Light` sau `U-70` đã bỏ cổng chân, 2 nhà gạch ngồi thẳng trên nền cát và `L04.json` `ftip` là `"Brick is tough: pile more TNT on it."`. Hướng dẫn người chơi mới "đánh vào chân" ở màn không còn chân là sai ngữ cảnh trực tiếp.
   - *Cần chụp ảnh thẻ `NEW: BRICK` ở L4 khi `Save.D.level = 0` → mở U-row Gemini sửa dòng copy khớp `U-70` (vd `"Tougher than wood — pile on more TNT!"`).*

2. **[Nặng — Claude Logic `Game.cs:75`] Toàn bộ câu bài học `ftip` mới của `U-70` ở L3, L4, L5 KHÔNG BAO GIỜ HIỆN đầu màn:**
   - `Game.cs:75`: `Hud.I.Tip(idx <= 1 && !string.IsNullOrEmpty(L.ftip) ? L.ftip : null);`
   - Claude đã viết lại `ftip` cho bước chuyển cơ chế toà trên đất + nhiều bom ở L3 (`"Big buildings: fill the ground floor with TNT."`), L4 (`"Brick is tough: pile more TNT on it."`), L5 (`"Blast two corners on one side: it tips that way."`), nhưng vì điều kiện `idx <= 1`, người chơi chỉ thấy chúng khi **THUA** (trên thẻ Lose), không thấy lúc mới vào màn (đặc biệt L3 là điểm chuyển từ 2–8 TNT đánh chân sang 18 TNT đặt dọc tầng trệt).
   - *Cần kiểm cảm nhận thực tế 5 giây đầu ở L3/L4/L5 khi không có tip → mở U-row Claude nếu thấy gây bối rối hoặc muốn hiện `ftip` cho L3–L5 tới lúc đặt TNT đầu.*

3. **[Trung bình — Gemini Art/Layout `Overlays.cs:295–305`] Nguy cơ tràn chữ `ftip` ra khỏi `tipBox` & thẻ Lose ở L3/L5:**
   - `Overlays.Lose`: `tipBox` rộng `284 px` (vùng chữ khả dụng sau padding `24` + bóng đèn `25` còn `~235 px`), nhưng `tip` lại gắn `ContentSizeFitter.horizontalFit = PreferredSize` thay vì `LayoutElement(flexibleWidth=1)` + `BestFit`/wrap!
   - Với `L03` (`46` ký tự) và `L05` (`48` ký tự: `"Blast two corners on one side: it tips that way."`), một dòng `13 px` đậm dài `~300–320 px` sẽ tràn ngang khỏi pill `ui-tip-warm`.
   - *Bắt buộc kích hoạt thẻ Lose trên L3 hoặc L5 trong `U-77-L1-5` để chụp ảnh xác minh thực tế ở `1080×1920`.*

4. **[Trung bình — Khớp thuật ngữ `Economy.cs:102` vs `Hud.cs:208,314`] Thẻ L2 dạy `"BLAST"` nhưng nút đỏ ghi `"DETONATE!"`:**
   - Thẻ mở cơ chế L2 ghi tiêu đề **`NEW: BLAST`** và câu `"Tap to place. BLAST to blow them all."`, nhưng nút kích nổ đỏ ở dock đáy (`Hud.cs:208, 314`) lại ghi **`DETONATE!`** / **`DETONATE`** (không có chữ `BLAST` nào trên HUD).
   - *Cần chụp cả cặp ảnh thẻ `NEW: BLAST` + HUD L2 (`lesson2`) để chốt đồng nhất thuật ngữ (mở U-row Gemini/Claude tuỳ hướng chọn `BLAST!` hay `DETONATE!`).*

5. **[Trung bình — Gemini Art/Layout `Overlays.cs:747–755`] Nhãn hướng dẫn `Tutor.label` (`300 px`) không kẹp biên màn hình `393 px`:**
   - `Overlays.cs:754`: `label.rectTransform.anchoredPosition = p + new Vector2(0, R + 40);` với bề rộng cố định `300 px`, không clamp theo `[-size.x/2, +size.x/2]` và vùng HUD trên. Trên `L01 Pillar Stage`, `plan[0]` nằm lệch phải `(6.9, 6.2, -1.1)` nên dòng `"Double-tap!"` / `"Double-tap the TNT!"` có nguy cơ chạm/cắt mép phải hoặc chồng `Hud.tip`.
   - Ngoài ra trên L1 sau khi qua `lesson1` (hoặc chơi lại L1 / sang đợt 2), `Hud.ShowBlast(false, ...)` ẩn luôn cả `placeHint` và không có gợi ý double-tap tới khi chờ `6.5 s` (vòng tròn không chữ).
   - *Cần chụp màn L1 ở 3 trạng thái: `lesson1` bước 1 (`"Double-tap!"`), bước 2 (`"Double-tap the TNT!"`), và đợt 2 / chơi lại L1.*

6. **[Nhẹ — Kiểm chứng thực tế khi chơi L1–5]**
   - **`Hud.cs:145–161`**: khoảng hở giữa thẻ `85%` dưới notch (`y = -115`) và `Hud.tip` (`y = -116`) chỉ là `1 px` → kiểm xem có dính viền ở `393 px` không.
   - **`Game.cs:155` (`L2 lesson2`)**: `Hud.I.PopBlast()` phóng to + nhấp nháy vàng nút `DETONATE` ngay khi vào màn lúc nút đang bị mờ (`interactable=false`, chưa đặt TNT) trong 2 s; sau đó `lesson2` chỉ yêu cầu đặt 2 TNT rồi trỏ vào nút nổ (trong khi `L02` `plan` là 8 TNT) — kiểm thực tế xem người chơi bấm nổ ở 2 TNT thì tháp có sập đã mắt và chuyển đợt 2 mượt không.
   - **`Overlays.cs:143–151` (`Cleared` `CLAIM +N`)**: nút vàng có icon video play nhưng bấm cộng ngay 2x xu miễn phí (vì `ADS_READY=false`), và sau khi bấm nút vẫn sáng bình thường không đổi trạng thái `CLAIMED`/disabled.
   - **Nhịp rương 5/5 ở L5 (`Game.cs:472–473`)**: kiểm tra toast `"Level Chest Unlocked: +100 Bonus Coins!"` không bị thẻ `LEVEL 5 CLEARED!` che (`UI.Toast` `sortingOrder = 20`) và thanh `NEXT CHEST 5 / 5` hiển thị đúng.

## Kịch bản chạy `U-77-L1-5` cho lượt `GO ROLE=build` kế tiếp (Unity MCP, Game view `1080×1920`)
1. **Sao lưu nguyên trạng `Save`** (lưu chuỗi JSON `blastRush.save.v2` để khôi phục chính xác từng byte cuối lượt), rồi đặt save người chơi mới tinh (`level = 0`, `coins = 0`, chưa xem intro/lesson nào).
2. **Chơi tuần tự như người chơi thật (không dùng `P`, dùng chạm/tap thật hoặc `Game.Tap` + bấm nút UI thật trên màn hình):**
   - **Home (cold/fresh):** chụp `00-home.png`, kiểm chữ/nút `LEVEL 1`, `AREA 1 · 1/10`, `CHEST/DAILY/BOOSTS`, dock 3 tab ở `393 px`.
   - **L1 (`Pillar Stage`):** chụp `L1-tutor1.png` (`Double-tap!`), `L1-tutor2.png` (`Double-tap the TNT!`), đặt & double-tap nổ thật, chụp `L1-boom.png`, `L1-win.png`, bấm `NEXT LEVEL`.
   - **L2 (`Spire Belfry`):** chụp `L2-card-blast.png` (`NEW: BLAST`), bấm `GOT IT`, chụp `L2-tutor-place.png`, `L2-tutor-blast.png`, đặt & bấm `DETONATE!` (kiểm luôn chơi 2 đợt nếu đợt 1 chưa đủ 85 %), chụp `L2-win.png`, bấm `NEXT LEVEL`.
   - **L3 (`Clock House` trên đất, 18 TNT):** chụp `L3-plan.png` (kiểm đọc mục tiêu 5 s đầu khi không có `ftip`), đặt kiểu người chơi nhiều đợt (đặt một cụm tầng trệt → `DETONATE!` → đặt tiếp nếu cần), kiểm thêm 1 lượt mở **Pause** (`L3-pause.png`) và 1 lượt kích **Lose** (`L3-lose.png`, chụp lỗi tràn `tipBox` nếu có), rồi thắng (`L3-win.png`) → `NEXT LEVEL`.
   - **L4 (`Pile Light` trên đất, 18 TNT, mở Gạch):** chụp `L4-card-brick.png` (`NEW: BRICK` — kiểm dòng `"hit its legs!"`), bấm `GOT IT`, chụp `L4-plan.png`, chơi thật (đặt quanh nhà gạch + chân hải đăng, 1–2 đợt), chụp `L4-boom.png`, `L4-win.png` → `NEXT LEVEL`.
   - **L5 (`Red Barn` trên đất, 22 TNT, mốc rương 5/5):** chụp `L5-plan.png`, chơi thật đặt dọc chân các silo (kiểm nhịp nổ nhiều bom, không giật/chớp, thời gian chờ), chụp `L5-boom.png`, `L5-win-chest.png` (kiểm `5 / 5` + toast `+100`), kiểm thêm thẻ Lose L5 nếu cần xác minh tràn `48` ký tự `ftip`.
3. **Đầu ra của lượt `U-77-L1-5`:**
   - Ảnh portrait `540×960` (≤ 1 MB/ảnh) trong `unity/mac-shots/uxtest-L1-5/`.
   - Báo cáo `unity/.loop/reports/uxtest-20261218-L1-5.md` chấm đủ 7 tiêu chí `U-77` (1–5) cho từng màn L1–5 + nhận xét tổng hợp 393 px + phân loại lỗi theo chủ (Gemini hình/copy vs Claude logic HUD/Screens).
   - Ghi 5 dòng UX/UI (L1–L5) vào `unity/.loop/metrics/feedback.csv`.
   - Cập nhật `unity/.loop/QUEUE.md`: thêm dòng `U-77-L1-5` (`done`) và mở U-row con cho từng nhóm lỗi đã xác minh bằng ảnh thật (ví dụ `U-77a` cho Gemini sửa `Overlays.cs`/`Hud.cs` phần nhìn + copy, `U-77b` cho Claude sửa `Game.cs` phần hiện `ftip` L3–5 / logic nếu cần).
   - Khôi phục Save nguyên trạng, thoát Play mode, không sửa code/scene/asset trong lượt `U-77-L1-5`, commit cụ thể rồi chạy `relay.sh gemini-done`.
