# notes-claude — chuẩn bị ngoài lượt (wt-claude)

## 2026-12-17 ~20:30 PREP: U-18 dọn cảnh báo compile (chưa compile)
- Gộp ws-unity sạch (không xung đột). Report mới nhất `test-20261217-1935.md` PASS; 9263a1e (U-31) đang chờ chấm.
- Việc ready đầu tiên: U-42 chờ U-41 → bỏ; **U-18**. CS0618/CS0414/CS0162/UAC1001 trong MAC-REPORT đã hết (grep không còn). Còn **UAL0010/UAL0013**
  (analyzer `Unity.Analyzers.LongLiving.dll` 6000.7): kiểu có field/auto-property static phải có `AutoStaticsCleanup` hoặc `NoAutoStaticsCleanup`.
- Dự án **tắt domain reload** (`EditorSettings m_EnterPlayModeOptions: 1`). Không attribute = static không bị reset (hành vi hiện tại);
  `NoAutoStaticsCleanup` = cũng không reset → **không đổi hành vi**. (`AutoStaticsCleanup` sẽ reset nhưng cần `partial` và đổi hành vi: không dùng.)
- **Đổi:** thêm `[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]` (tên đầy đủ, không thêm using) trên: `App`, `AudioMan`,
  `Economy`/`Boosters`/`Intros`, `Game`, `LevelData`, `Pointer`, `Save`, `StubHaptics`/`Services`; file chung (không phải phần nhìn): `Hud`, `Screens`, `Overlays`.
  Không đụng `Config` (chỉ `static readonly bool`, cảnh báo cũ không có). Không đụng file art.

### Kế hoạch kiểm U-18 (Unity MCP)
1. Compile **ép biên dịch lại toàn bộ** (analyzer chỉ báo khi file được biên dịch; `if_dirty` có thể không hiện) → Console: 0 lỗi;
   UAL0010/0013 không còn ở file Claude/chung. Nếu báo UAL0019 (attribute đặt trên type) → chuyển attribute xuống từng field static.
   Nếu UAL0010 còn ở kiểu nào sót (vd `Config`, kiểu lồng) → thêm attribute cho kiểu đó.
2. Ghi danh sách cảnh báo còn lại ở file art cho Gemini (dự kiến `Fx`, `UIKit` `C`/`UI`, có thể `CameraRig`/`CityBackdrop`): cùng cách sửa, 1 dòng/attribute.
3. L1–5 P+B vẫn WIN (không đổi hành vi); vào/ra Play 2 lần liền không exception (static giữ như trước).

## 2026-12-17 ~20:00 PREP: U-31 (`423c851`, chưa compile)
- Gộp ws-unity: xung đột `QUEUE.md` (U-13/U-47/U-19) → lấy dòng `awaiting test` của ws-unity, giữ dòng U-33b. Merge `29660f5`.
- Việc ready đầu tiên của Claude: U-42 chờ U-41 (Gemini) → bỏ qua; **U-31**. Không có report FAIL (ce1b225 đang chờ chấm).
- **Chẩn đoán (đọc `/tmp/cb-game.html`, không chạy):** `bondLoad`/`checkBonds`/`impactHit`/`pushBody` của web giống hệt `Sim.cs`.
  Tải bond = độ tách neo × k (k bê tông 3e8 N/m) → **~1.2 mm sai số là đủ đứt kéo bê tông (t 3.5e5)**. Web Rapier:
  `numSolverIterations 12` + `numInternalPgsIterations 4` (`:11493`) = 12 bước con TGS-soft mỗi step 1/60. Unity: 1 lần PGS mỗi step
  (`DynamicsManager m_SolverType: 0`, ProjectSettings ngoài vùng Claude). Nghi chính: sai số khớp sau xung nổ lớn hơn nhiều → đứt dây chuyền
  (U-30: còn 0–12 % bond ở +1 s). Đường đứt phụ: `ImpactHit` đo dv gồm cả lực khớp → member vỡ "impact" → kéo đứt hết bond của nó.
- **Đổi (`Sim.cs`, mặc định = cũ, không đổi lối chơi khi chưa chỉnh):**
  `subSteps` (Simulate(dt/n) × n mỗi step; CrushSensor chia impulse cho `SubDt`), `bondStrength` (nhân mọi sức chịu bond),
  `bondDebounce` + `bondSnap` (đứt khi quá tải n step liền, hoặc ngay khi u ≥ snap), `Bond.over`.
  Đo: `bondBreaks`/`bondBreaks1s` (theo lý do tension/shear/moment/crush/dead), `memberFails`/`memberFails1s` (blast/impact/crush),
  `peakU`, `ProbeBreaks()` → JSON. Đặt lại trong `Clear()`; chỉ đếm khi `live`.

### Kế hoạch kiểm U-31 (Unity MCP, lượt Claude tới)
1. Compile 0 lỗi. Mặc định (1/1/1): L1–5 P+B phải như cũ (± dao động), `ProbeBreaks` cho biết đứt bằng gì trong 1 s đầu → ghi bảng.
   Nếu `fail1s.impact` lớn → nguồn là dây chuyền impact, chỉnh `L.impactMin`/`shatter` trước; nếu `bond1s.tension/shear` lớn → solver.
2. Thử lần lượt trên L2 (nhiều bond nhất) rồi L1–5, cùng cách đo U-30 (`Probe` +1 s/+3 s/cuối, ảnh `mac-shots/u31/`):
   a) `subSteps` 2, 4, 6 (ghi `stepMs` — ngân sách: step ≤ ~4 ms editor ở L2); b) `bondDebounce` 2–3 (snap 3);
   c) `bondStrength` 1.5–3 nếu còn rã. Đích: +1 s còn ≥ 60–75 % bond, big share ≥ 0.2, singles ≈ web; đứng yên trước BLAST (drift 0);
   % mỗi màn vẫn thắng với số TNT của màn (plan web; không thắng → tìm cách đặt mới, ghi lại; không tăng TNT).
3. Chốt giá trị: sửa mặc định trong `Sim.cs` (1 commit), chạy lại L1–5 ×2, report `research-*-u31.md` (bảng như U-30 + cột "U-31") và ảnh.
4. Nếu substep quá đắt: đề xuất Khai đổi ProjectSettings `Solver Type = TGS` (Claude không được sửa ProjectSettings) rồi đo lại subSteps 1–2.
5. Ghi riêng (không làm trong U-31 nếu không cần): Unity không hồi hp mọi khối lúc BLAST như web v10 (notes U-19).

## 2026-12-17 ~19:40 PREP: U-46 (spec, `1120957`) + U-47 (`e155df6`, chưa compile)
- Gộp ws-unity: xung đột `QUEUE.md` dòng U-32/U-33 → giữ U-32 PREP của Claude, U-33 lấy trạng thái `awaiting test` của ws-unity + mô tả "nâng cấp
  hybrid casual" (Khai 18:45). Merge `ba46db1`.
- **U-46 (chỉ tài liệu, không đụng Unity):** sửa 5 spec `unity/levels-gd/U1..U5/1-GD-SPEC.md` + README; thêm `unity/levels-gd/occ45.py`
  (chiếu tia 45°, pitch 0.36, D 60/90/130 + trực giao; `python3 unity/levels-gd/occ45.py` exit 0 = sạch). Spec cũ: U1 6/12 (web) 2/12 (Unity cũ),
  U2 3/4, U3 2/4, U4 5/6, U5 2/8. Mới: tất cả lộ 100 % ở **cả hai dấu góc**.
  Phát hiện ngoài góp ý U-44: **chân vuông ở góc 45° luôn có 1 chân nằm thẳng sau chân chéo đối diện** (tự che) → tháp/silo dùng chân chữ nhật.
  Đổi chính: U1 lưới 4×2 (4.6×6.2), cổng ra sau-phải (cột cổng lộ 8/8 ở góc web, 1/8 ở góc Unity cũ: dựa vào U-12a); U2 chân 6×8, tháp z 10,
  nhà nông z 3.5, bỏ thánh giá, sửa lỗi gõ §8; U3 chân 5.5×7 trước vách 1 m, hội trường 16 m, cánh (±13, 2) 5×7; U4 tháp z +1.5, nhà gạch z −2;
  U5 **vành cung**: kho (0, −9), 4 silo quay mặt vào kho, 11 TNT (mẫu 8, vì trụ kho không lộ trước khi silo đổ: chủ ý).
  U5 nhạy dung sai (±0.5 m / ±2°): builder U-42 phải chạy lại occ45 với toạ độ thật.
- Lượt Claude tới cho U-46: không có gì compile. Việc: Lead duyệt (đối chiếu feedback.csv U-44, đánh `fixed` các dòng U-46), rồi U-41 (Gemini vẽ) đọc spec mới.

### Kế hoạch kiểm U-47 (Unity MCP)
1. Compile 0 lỗi. Đổi duy nhất: `Economy.cs` `IntroDef brick at = 11 → 4`.
2. Save `level = 3`, xoá mark `brick` (`Save.D.intro.RemoveAll(m => m.id == "brick")`): Home → Play L4 → thẻ "New: Brick" hiện **một lần** trước màn
   (chụp `unity/mac-shots/u47/L4-card.png`); thoát, Play lại L4 → không hiện nữa. Save `level = 10`, Play L11 → không có thẻ Brick.
3. Biết trước: L4 hiện tại (bản xuất web "Lighthouse") chưa có khối gạch, nên thẻ Brick ở L4 đứng trước một màn toàn gỗ cho tới khi U-42 thay L1–5
   (QUEUE U-47 đã ghi "các màn 4–10 bản xuất web cũ không đổi"). Save cũ đã qua L4 mà chưa thấy thẻ sẽ không bao giờ thấy (Due chỉ so `at == n`): chấp nhận.
4. Khôi phục save gốc sau khi kiểm.

## 2026-12-17 ~19:00 PREP: U-19 luật layer7 (L18 Watch Keep) — `3ef1e5c`, chưa compile
- Gộp ws-unity: xung đột `QUEUE.md` (U-12/U-13) → giữ dòng U-13 của Claude (PREP 6d4d351), lấy dòng U-12 của Gemini (thêm việc chốt dấu TURN). Merge `21e06df`.
- Thứ tự kiểm lượt tới vẫn: U-30, U-32, U-13 (đã chuẩn bị), rồi U-19. U-31/U-18 cần Unity; U-46 là `proposed` (chờ Lead) → không làm.
- **Web:** khối g7 trong build (`/tmp/cb-game.html:27990-28012`): `damage` bọc layer7 — mọi cause, armor trước (nếu !pierce), cắt ở `l7max/n - l7d`
  mỗi wave, rồi gọi damage gốc với pierce. L18 override `src/main/wslv-lane-b.js:21` → `n = 2`, keys `["hrc"]` (export đã có `rules.layer7`).
  L18 có 4 chân `hrc` (hp 600, armor 0.05) → mỗi chân cần 2 lần BLAST. Web hồi máu mọi khối lúc BLAST (`:13087`) nhưng hrc giữ hư hại (RC_KEEP + layer7).
- **Đổi:** `LevelData` đọc `rules.layer7` → `layer7Keys`, `layer7N` (mặc định 3). `Sim.Damage`: nhánh layer7 trước hit7/armor; `Member.l7max/l7d/l7w`;
  `Sim.wave` do `Game` gán `= wave` lúc vào `Phase.Boom` (Fire) và `Phase.Booster` (Ball/Sky). Spec ghi PORT-NOTES §4 "g7 layer7".
  L1–5 không có layer7 → `layer7Keys == null`, không đổi hành vi (nhánh hit7 L5 giữ nguyên, chỉ thành `else if`).
- **Phát hiện (chưa sửa, ngoài U-19):** Unity không hồi hp lúc BLAST như web v10 → khối thường (không phải RC) bị dồn hư hại qua các wave; web thì hồi đầy.
  Ảnh hưởng wave 2+ ở mọi màn. Đề xuất việc riêng (Lead quyết), có thể gộp vào U-31.

### Kế hoạch kiểm U-19 (Unity MCP)
1. Compile 0 lỗi, không warning mới ở `Sim.cs`/`LevelData.cs`/`Game.cs`.
2. L1–5 P+B: % như `test-20261217-1704` (±3) — xác nhận không đổi (layer7 null).
3. L18 (`App.I.PlayLevel(17)`): đọc `sim.L.layer7N == 2`, `layer7Keys` có `hrc`; 4 member `def.key == "hrc"`.
   Đặt 3–4 TNT sát 1 chân hrc, BLAST: log hp chân đó sau wave 1 = 300 (±1; không chết dù nhiều TNT), wave 2 cùng chỗ → chết. Log `l7d` mỗi wave.
4. Tìm 1 cách thắng L18 (34 TNT, `ftip` "Two legs side by side. Drop it on stone."): gợi ý — 2 chân hrc cạnh nhau của tháp A (keep g7keep, x=-17),
   2 wave mỗi wave 2 chân; rồi kho thuốc nổ (hit7 hard7i, drums) trong sảnh R. Ghi cách đặt + % + số wave vào report; P+B không có plan web (`plan: []`).
5. Console không exception khi vào/thoát L18 (kd 728 mảnh, bồn `tank` trụ U-32).

## 2026-12-17 ~18:30 PREP: U-13 âm thanh như web — `6d4d351`, chưa compile
- Thứ tự lượt tới: U-30 + U-32 (đã chuẩn bị, chờ compile) vẫn kiểm trước; U-13 là việc thứ ba cùng đợt gộp. U-31/U-18 cần Unity → không chuẩn bị được.
- **Nguồn web** (`/tmp/cb-game.html` = bản build đã xuất level, khớp `index.html` ở BUCKETS/mfxClassOf/mfxBreakSnd/sndPan):
  BUCKETS + `take` + `matSnd` (index.html:16682-16716), `failMember`/`mfxBreakSnd` (16405-16413, 14783-14788), MATFX keys (16007),
  MATS alias (build: wpost/wfloor/wwall/g7roofL/g7roofD/g7tile/g7post = timber; bk/bkw/g7bk/g7bkw = brick; md* = concrete),
  `SFX.setSlowmo` (build:2866: LP 900 + 3000 (k - 0.1) Hz, Q 1.4, detune sqrt(k)).
- **Đổi (`AudioMan.cs`):** pool 16 AudioSource con `sfx0..15`, mỗi cái có `AudioLowPassFilter` riêng; `Play` lấy kênh rảnh, hết thì cướp kênh cũ nhất.
  `Sfx(name, vol)` (UI, giữa, không jitter) giữ nguyên chữ ký; thêm `Sfx(name, vol, Vector3 at, jitter = true)` (pan theo x trên màn hình
  `Camera.main`, pitch ±8 %), `Take(bucket)`, `MatSfx(bucket, clip, vol, at)`, đếm `limited`. Tiếng city ngẫu nhiên qua pool (trước đây đổi pitch/pan
  của `sfx` rồi trả về 1 ngay → không có tác dụng). Sting vẫn ở `sfx` (không lọc). AudioListener chuyển sang con `listener` để low-pass nhạc
  (`lp` trên object gốc) chỉ lọc nhạc. Thêm clip tổng hợp `sx_glass` (web glass_shatter; L20/23/31/32 có `mglass`).
- **Đổi (`Game.cs`):** `OnFail` → `BreakSound`: prop im lặng; `crush` → chỉ "thud" qua bucket pancake (web audPancake, không kèm tiếng vỡ — trước đây
  phát cả 2); glass → glass_shatter; lớp wood → beam_snap ("snap"), metal → steel_clang ("clang"), grit → concrete_crack ("crack") + gravel
  (bucket riêng), thud + dầm → debris concrete ("thud" 0.6), còn lại crack. **Theo web: `mdW` (sàn L1–5) là lớp metal → "clang"** (MATS concrete,
  bond steel); `g7roofL` là wood → "snap"; `wpost/wwall` wood → "snap". Boom pan theo vị trí TNT (không jitter). `OnDestroy` trả `SlowMo(1)`.
- **Bỏ qua (ghi lại):** steel_shear (cutter xuyên thép, chưa có ở L1–5), tiếng va chạm `audImpact` (dv > 4.5) và lớp rumble nền, thang ngũ cung xu,
  low-shelf +4 dB khi slow-mo. Đề xuất thành việc riêng nếu Gemini/Khai thấy thiếu.

### Kế hoạch kiểm U-13 (Unity MCP)
1. Compile 0 lỗi, không warning mới ở `AudioMan.cs`/`Game.cs`. Hierarchy: `CityBlast/listener` có AudioListener, 16 con `sfx0..15`; chỉ 1 AudioListener trong scene.
2. L1–5 P+B, đọc Console: **0 cảnh báo "Ran out of virtual channels"** (trước: 612). Ghi `AudioMan.I.limited` cuối mỗi màn.
   Đếm SFX/s: tạm gắn bộ đếm qua execute_code (bọc không được → đếm `pool[i].isPlaying` mỗi frame bằng reflection) — đỉnh tiếng vỡ ≤ ~8/s (+ thud pancake ≤ 5/s, gravel ≤ 1/s).
3. Phân loại: L1–5 phải nghe/đếm được cả "snap" (wpost/wwall/g7roofL), "clang" (mdW), không còn 100 % snap. L11+ (bk) có "crack" + "gravel".
4. Slow-mo TIMBER: đọc `sfx0.GetComponent<AudioLowPassFilter>().cutoffFrequency` ≈ 900 + 3000·0.25 = 1650 Hz khi ts = 0.35, về 22000 sau; pitch ≈ 0.59×jitter.
5. Nhạc vẫn duck/lọc như cũ (lp gốc), sting win/lose rõ; nút UI vẫn có tiếng tap; % kết quả L1–5 không đổi (chỉ đổi âm thanh).

## 2026-12-17 ~18:00 PREP: U-32 dáng toà nhà như web (trang trí + bồn trụ) — chưa compile
- U-30 phía Unity cần Unity MCP (không chuẩn bị thêm được); U-31 là thử vật lý trong Unity → làm U-32 (exporter dở từ phiên trước).
- `daf3b49` exporter: `blocks[].kd` = mảnh trang trí web (`l6KdAdd`, `src/levels6/patch/v10.js:319`): `[g, màu, o, q, s]`
  trong khung member; `kdGeo` = hình gốc của trang (v/n/i, lambert|basic, transparent, shadow); `materials[].hide`.
  Biến `EXPORT_OUT=<dir>` để xuất ra chỗ khác. Chạy: `EXPORT_OUT=/tmp/u32-out NODE_PATH=/tmp/cb-pw/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/export-levels.js /tmp/cb-game.html 1,2,...,36`.
- `4a4cadc` xuất lại 36 màn từ `/tmp/cb-game.html` (16:09). **Đã so 36/36: bỏ kd/kdGeo/hide thì giống hệt file cũ** → vật lý không đổi.
  Levels 6.5 → 10.1 MB. Không màn nào có `hide`. L1 542 mảnh, L2 2142, L29 1609 (nhiều nhất cỡ đó).
- `3d6f379` Unity (`LevelData.cs`, `Sim.cs`): mỗi mảnh là GameObject con của body member (`AddDecor`), localPos/Rot/Scale = o/q/s
  (lật z như mọi thứ khác), không collider → không đổi vật lý/chọn khối. Member chết bị `RemoveBody` hủy → trang trí mất theo;
  rubble giữ body → giữ trang trí (đúng `l6KdWrite`: ẩn khi dead && !rubble). Mảnh vỡ không mang trang trí (như web).
  Mesh: đỉnh (x,y,-z), pháp tuyến (nx,ny,-nz), đảo thứ tự tam giác. Màu phẳng (baseMat, bỏ texture); `basic` (cửa sổ sáng) → `Unlit/Color`.
  Bồn `cyl` (L18/L25…): mesh trụ 14 cạnh trục y, cỡ h*2 (collider vẫn hộp — như cũ).
  **Bỏ qua:** mảnh cỡ 0 (vết nứt theo mức hỏng m14, L18 48 mảnh — chưa port), hình trong suốt `glare` (L20/23/31/32 — cần vật liệu
  trong suốt, việc art U-33). Web nới khung camera mở màn theo đỉnh trang trí (`frameBox`, v10.js:387) — CameraRig của Gemini, chưa đổi.

### Kế hoạch kiểm lượt Claude tới (Unity MCP)
1. Force refresh + compile: 0 lỗi, không warning mới ở `Sim.cs`/`LevelData.cs`. Nếu lỗi tên `KdGeo.i`/`F(...)` mơ hồ thì đổi tên.
2. L1, L2, L5 (+ L18, L25, L34 cho bồn trụ) vào từ Home: Console không lỗi; đếm `kd *` GameObject ≈ số mảnh ở trên (trừ phần bỏ qua).
   Chụp plan cùng góc với `unity/mac-shots/u30/web-L*-plan.png` → `unity/mac-shots/u32/unity-L<n>-plan.png` (≤ 1 MB).
   Nhìn: mảnh không lộn mặt (nếu thấy mặt trong/thủng → bỏ đảo tam giác trong `KdMesh`), không lệch z (mái/viền nằm đúng phía trước),
   cửa sổ `lit` sáng, bồn tròn.
3. L1–5 P+B: % như trước (±3, so `test-20261217-1704`), trang trí đổ theo khối, biến khi khối vỡ. fps editor lúc sập ≥ 55 với L2
   (2142 mảnh). Nếu tụt: gộp trang trí mỗi member thành 1 mesh (CombineMeshes theo vật liệu) — chỉ đổi `AddDecor`.
4. Handoff cho Gemini: chấm ảnh L1–5 + L18/L25/L34 cạnh web; nêu 2 phần để lại (glare trong suốt → U-33, camera frameBox → U-12).

## 2026-12-17 ~17:30 PREP: U-30 đối chiếu web/Unity (L1–5)
- Gộp ws-unity sạch (U-14/U-15 PASS ở `test-20261217-1704`; QUEUE đã ghi done). U-40 chờ duyệt, U-41/42 chờ Figma
  → việc ready kế: **U-30**.
- **Phía web xong** (chạy từ phiên trước, giờ commit `2e125f6`): `unity/mac-shots/u30/web-ref.json` + `web-L{1..5}-{plan,1s,3s,end}.png`.
  Tóm tắt web: trước BLAST drift 0 / vmax 0 / mất 0 bond cả 5 màn. Kết wave (+5.6/+8.1/+6.4/+7.6/+7.6 s):
  bonds còn 16/178, 23/676, 20/625, 9/597, 2/583; mảnh 60 (chạm trần); mảnh lớn nhất 26/11/9/10/8 % khối lượng; plates 50/80/73/27/52.
- Tool `unity/tools/web-ref-collapse.js` **vẫn để untrack**: `.js` ngoài `allowed()` của relay (Claude chỉ `Assets/*`, `unity/*.md`).
  Report sẽ ghi lệnh chạy; cần Lead/Khai cho phép `unity/tools/` thì commit sau.
- **Code `1870320` (chưa compile):** `Sim.cs` thêm `Probe(pct, phase)` → JSON giống `snap()` web (+ `rubble` riêng Unity),
  `ProbePoses()`, `ProbePre(p0, bonds0)`, `ProbeBonds()`. Chỉ đọc, không đổi lối chơi. Dùng hàm `F(float)` static riêng trong Sim
  (MiniJson có extension `F(this object,…)` — gọi không qua đối tượng nên không đụng nhau; nếu compile báo mơ hồ thì đổi tên `Fx2`).

### Kế hoạch lượt Claude tới (Unity MCP)
1. Compile 0 lỗi (Sim.cs). Không cần Gemini chấm gameplay vì không đổi lối chơi, nhưng commit vẫn qua gate như thường.
2. Mỗi màn L1–5 (execute_code, Step, `Time.captureFramerate = 60`): `App.I.PlayLevel(i)` → chờ `Phase.Plan` →
   `game = Object.FindFirstObjectByType<Game>()`, reflection `PlacePlan()` → `probe.plan = sim.Probe(0,"plan")`;
   `p0 = sim.ProbePoses(); b0 = sim.ProbeBonds()`; Step 60 frame → `pre = sim.ProbePre(p0,b0)`; chụp `unity-L<n>-plan.png`.
   Reflection `Blast()` → Step tới khi `firstBlastT >= 0` (field private) và sim.gameT > firstBlastT; ghi `tBlast`.
   Step tới `gameT - firstBlastT >= 1` → Probe + ảnh `1s`; `>= 3` → Probe + ảnh `3s`; tiếp tới khi phase rời Settle/Booster
   (Done/Plan): Probe ngay frame trước = `end`, frame sau = `after`; ảnh `end`. pct = field private `pct` của Game.
   Lưu ý: Unity Step = frame thật có slow-mo/FF (gameT là giờ sim), web dùng step(60)=1 s sim → so theo **gameT từ nổ đầu**.
3. Ảnh: `ScreenCapture` → `Temp/shots`, `sips -Z 960` → `unity/mac-shots/u30/unity-L<n>-{plan,1s,3s,end}.png` (≤ 1 MB).
   Có thể ẩn HUD giống web (web ẩn thẻ kết quả) — nếu không ẩn được thì ghi chú.
4. Report `unity/.loop/reports/research-<YYYYMMDD-HHMM>-u30.md`: bảng web vs Unity mỗi màn (pre drift/vmax/bondsLost;
   bonds/members/frags/pieces/plates/big share+size/pct ở +1 s, +3 s, end; t kết wave), cặp ảnh, rồi danh sách chênh lệch
   xếp theo mức nặng. Thêm phần "web vẽ mà export không có": so `web-L*-plan.png` với `unity-L*-plan.png` (mái, viền, trang trí,
   mesh không phải hộp, cỡ hiển thị ≠ collider) — đọc `unity/tools/export-levels.js` xem xuất những gì. Kết luận làm đầu vào U-31/U-32.
5. Chạy mỗi màn 2 lần nếu kịp (PhysX dao động, nhất là L3). Không sửa vật lý trong U-30.

## 2026-12-17 PREP: U-40 spec L1–5 mới (chỉ tài liệu, không đụng Unity)
- Đã gộp ws-unity (sạch). Việc ready đầu tiên của Claude theo bảng: U-40. U-14/U-15 đã PASS (last_verdict PASS).
- Viết 5 spec + bảng tổng: `unity/levels-gd/README.md`, `unity/levels-gd/U1..U5/1-GD-SPEC.md`
  (Pillar Stage, Spire Belfry, Clock House, Pile Light, Octagon Farm). Giữ nguyên 5 câu báo thua; L1 chạm đúp, L2 thẻ BLAST.
- **Không ghi vào `city-blast/levels-gd/`** như QUEUE U-40 ghi: `relay.sh` FORBID có `city-blast/` → commit sẽ bị trả cả lượt.
  Lead chép sang khi duyệt.
- Cần Lead/Khai: gạch ở slot 4 (Khai 17/12) vs `Economy.cs` IntroDef brick at=11 và RULES LICH-V2 brick 11 (README "Cần quyết" 1).
- Lượt Claude tới: không có code để compile cho U-40. Việc tới: gửi spec cho Lead/Khai duyệt (U-40 xong khi duyệt);
  trong lúc chờ, việc ready kế của Claude là U-30 (đối chiếu web/Unity). Có sẵn file chưa track từ phiên trước:
  `unity/tools/web-ref-collapse.js` + `unity/mac-shots/u30/web-*.png` — lưu ý `unity/tools/*.js` nằm ngoài vùng `allowed()` của relay.sh
  (Claude chỉ được `unity/CityBlastU/Assets/*` và `unity/*.md`): commit file .js đó sẽ bị trả lượt; cần Khai/Lead cho phép hoặc đặt tool chỗ khác.

# (cũ) 2026-12-17 (U-14, U-15)

## U-15 (commit c506936, chưa compile) — rương chỉ tính khi thắng màn mới lần đầu
- `Game.Win`: `firstWin = levelIdx >= Save.D.level` (lấy TRƯỚC khi cập nhật level). firstWin → như cũ (tiến độ +1, 5/5 → +100 + toast).
  Chơi lại màn cũ → không +100, không toast, `chestProg = Save.D.level % 5` (tiến độ hiện tại, không tăng; cùng công thức toast rương ở Home).
- Không đụng `Overlays.Cleared` (phần nhìn). Ca chơi lại khi level chia hết 5 (vd 35/36? → 36%5=1; level=10 → "0 / 5", thanh rỗng): nếu Khai/Gemini
  muốn ẩn hẳn thanh rương khi chơi lại thì ghi việc cho Gemini, logic không cần đổi.
- Kiểm (Unity MCP): (a) save level=36, coins=X: chơi lại L1 thắng → coins = X + WinCoins(L1) + 5×TNT dư (không +100), thẻ "1 / 5", không toast rương;
  (b) save level=10: thắng lại L3 → "0 / 5", không +100; (c) save level=4: thắng L5 lần đầu → "5 / 5", +100, toast; level thành 5;
  (d) save level=5: thắng L6 lần đầu → "1 / 5". Chụp thẻ thắng (a) và (c) vào `unity/mac-shots/u15/`. Compile 0 lỗi mới.
- Lượt tới: kiểm U-14 trước (đã chuẩn bị 90ffe7f), rồi U-15; có thể gộp 1 lượt nếu U-14 PASS nhanh vì 2 việc khác vùng code.

## Trạng thái
- Đã gộp ws-unity (QUEUE có LỘ TRÌNH mới; U-13/14/18/19/20/22 của Claude giờ là `ready`).
- Việc ready đầu tiên của Claude: **U-14**. Đã viết code, commit `90ffe7f` (chưa compile: không có Unity ở PREP).
- Chưa làm U-18 (cần Console sau compile) và U-13 (để lượt sau, giữ 1 việc / 1 lượt kiểm).

## U-14 đổi gì (`Game.cs`, `Sim.cs`)
1. `CheckTimber`: groan có test riêng từ `> 0.05 s` sau nổ đầu, kiểm TRƯỚC TIMBER (không còn nằm trong `else if`).
   TIMBER giữ ngưỡng `0.12 s` như cũ. Cùng frame đủ cả hai → groan rồi TIMBER (giống web `index.html:19464-19475`).
2. FF 3×: chỉ bật khi `slowLeft <= 0 && slowRamp <= 0` (cờ `ffOn` chốt lại), sau đó `ts *= 3` thay vì `ts = 3`
   (web `index.html:20964`, `19367`). `WaveEnd` tắt `ffOn`.
3. `Sim.calmSteps` (mới, `public int`): số bước vật lý liên tiếp có `maxSpeed < 0.5` (reset trong Build). `WaveDone` cộng
   `stableT` theo số bước thật của frame (`stepsThisFrame * L.dt`), không dùng `Time.deltaTime` (bị kẹp 1× khi FF).
4. `WaveDone`: thêm luật web `timberT + 2.5 s && moving < 3` → hết wave (web `index.html:12935-12941`). `timberT` đặt lúc TIMBER,
   một lần mỗi màn như web (`l6TimberT`).

## Kế hoạch kiểm lượt Claude tới (Unity MCP)
1. Compile: 0 lỗi; không thêm warning mới ở `Game.cs`/`Sim.cs`.
2. L1–5 từ Home, web plan + BLAST (P+B), mỗi màn 1–2 lần, log theo `gameT` từ nổ đầu: thời điểm `groan`, `TIMBER`, bật FF, kết wave
   và lý do (stable / timber+2.5 / cap4s / 10s). Cần: groan có ở cả 5 màn (kể cả L4), trước TIMBER; FF không bắt đầu khi còn slow-mo.
3. % kết quả so `test-20261217-1143.md` (và bảng BENCH trong `test-20261217-1249.md`): lệch ≤ ±3 điểm. Kết wave sớm hơn trước là đúng ý
   (web 5.07–8.17 s U); nếu % tụt vì cắt sớm khi nhà còn trượt → xem lại luật timber+2.5 (moving < 3 dùng `MovingCount`).
4. Kiểm 1 màn có wave 2 (vd L3 nếu w1 < 85%): wave 2 không bị kết ngay sau Settle quá sớm vì timberT cũ (web cũng vậy, nhưng ghi lại).
5. Ghi handoff + chuyển U-14 sang chờ Gemini test.

## 2026-12-17 ~19:57 U-31 xong phần L1–5 (`330c45f`), awaiting test
- Chốt subSteps 4, debounce 3, snap 4, strength 1. strength ×2/×3 làm L1 tháp 2 đứng (luật tip giữ chân far) → 35 %. Bảng: `reports/research-20261217-1957-u31.md`.
- Lần đầu PlayLevel sau khi vào Play mode hay kẹt ở Phase.Build 1200 step; gọi lại lần 2 thì vào Plan sau ~50 step.

## 2026-12-17 ~20:4x PREP: U-22 chuẩn bị quét 36 màn (U-31 PASS ở test-20261217-2000)
- Gộp ws-unity sạch. Việc ready của Claude: U-42 chờ U-41 (Gemini) + U-46 chờ Lead → bỏ qua; U-22 (sau U-31) giờ ready.
- Không đổi code game. Thêm công cụ: `unity/tools/u22-levels.py` (bảng nền 36 màn từ JSON, không cần Unity) và
  `unity/tools/u22-sweep.md` (cách chạy + snippet `execute_code` 1 màn/lần gọi, giữ trạng thái qua EditorPrefs `u22.*`,
  plan web ở wave 1, auto-đặt ≤ 4 TNT/wave ở wave sau / màn không plan, ghi dòng vào `u22.rows`).
- Bảng nền: plan web lúc export không thắng 1 wave ở L7, L13, L14, L15, L16, L17, L18 (không plan), L19 (keep), L25, L27.
- Lượt Claude tới (Unity MCP): làm theo `u22-sweep.md` §1–3; snippet chưa compile lần nào → lần gọi đầu thử L1 (biết kết quả ~98 %)
  để sửa lỗi cú pháp/reflection trước khi quét. Mỗi màn read_console lọc Exception. Save sao lưu + khôi phục đúng byte.
  36 màn × ~1–3 lần gọi: có thể không xong 1 lượt → ghi bảng dở vào report, lượt sau chạy tiếp từ màn chưa có dòng.

## 2026-12-17 ~20:53 U-22 quét xong (`a8dc641`), awaiting test
- 31/36 WIN, 0 exception. LOSE: L8 sát ngưỡng, L17/L19 OOPS keep (như web), L33 −9, L35 −35…−47 điểm wave 1 so web → U-22a (proposed).
- Kỹ thuật: driver tự sang màn (EditorPrefs `u22.cur`), 1500 step/lần gọi ≈ 25 s (~17 ms/step); `execute_code replay` chạy được nhưng
  thỉnh thoảng trả `success:false` rỗng dù đã chạy xong: kiểm trạng thái bằng lệnh ngắn. `Save.Load()` tăng `sess`: khôi phục save bằng
  `PlayerPrefs.SetString` sau khi thoát Play, KHÔNG gọi `Load`.

## 2026-12-17 ~21:3x PREP: U-57 bot độ khó trên Unity (chưa compile)
- Gộp ws-unity sạch (`f3e94d2`). Việc ready đầu của Claude: U-40/U-46 chờ Lead, U-42 chờ U-41 → **U-57**.
- File mới (gameplay, Claude): `Assets/Scripts/Editor/BotBench.cs` (+ `Scripts/Editor.meta`, `BotBench.cs.meta` tự tạo GUID).
  Không đụng `Assets/Editor/` (art). Không đổi file game nào (Game/Sim/App giữ nguyên).
- Cách làm: **headless** — bench tự dựng `Sim` riêng (GameObject `BotBenchSim`), bước vật lý bằng `sim.Tick(dt)` một bước/lần,
  không frame, không UI, không ghi save; chép luật wave của `Game` (đếm 0.45 s, TNT cách 0.2 s bám khối, Settle sau n·0.2+0.3 s,
  WaveDone: dud / stableT 0.5 s / TIMBER+2.5 s / 4 s / 10 s; WaveEnd: thắng, OOPS, hết TNT, maxWaves). Blast Power tắt khi chạy
  (`Save.D.upg.power = 0` trong `Tick`, trả lại ở `finally`), TNT = `L.tnt`.
- Camera để "chạm": mỗi màn `App.PlayLevel(i, true)`, Step tới Plan (≥ 12 frame, ≤ 150), chép `Camera.main` sang camera ẩn
  `BotBenchCam`, `GoHome`. Pickable = tia qua tâm khối trên màn hình trúng chính khối đó (web `members().pickable`); bot đặt TNT
  ở điểm tia chạm (R9: bot đặt chính xác). Khoảng cách màn hình 45 px web × `UI.Scale`.
- Port: casual + expert (plan 1, như bots.js luôn gọi attempt 1) từ testers3.js; gate.js (cổng 1 nghỉ 8 s, 3 = cặp chân A + 1
  ngẫu nhiên ×4 và 30 bộ 3 ngẫu nhiên, 4 = 30 bộ nửa số TNT, spread); cổng 2 = oneBomb tester.js (18 ứng viên tầng thấp,
  PASS khi không quả nào làm đổ ≥ 50 % khối lượng một toà — "CHECK" để Lead xem với bài học); cổng 6/7/§8 sập lớn theo lv.js
  (dải BAND, N/R +10 trần cổng 6, TNT dùng = TB lượt thắng của casual + expert); bãi B1 (góc khối > padR + 0.5 m, cả toà xanh).
  Cặp chân cổng 3 giới hạn 12 cặp (chia đều) để đỡ thời gian; tham số `pairCap`.
- Bậc đo (từ % thắng casual): ≥ 80 N · 51–79 N-H · 36–50 H · 30–35 H/SH · 25–29 SH · < 25 <SH.
- Ghi: `unity/.loop/metrics/bots.csv` (1 dòng/màn, cột theo QUEUE U-57 + SapLon/Expert/Spread/Loi), `bots-runs.csv` (mỗi lượt bot/cổng).

### Kế hoạch lượt Claude tới (Unity MCP)
1. Compile: 0 lỗi; không warning mới ở `BotBench.cs`. Lỗi hay gặp có thể: trùng tên biến lambda/foreach (CS0136), `FindAnyObjectByType`.
2. Vào Play, `isPaused = true`. `execute_code`: `return CityBlast.Bench.BotBench.Start("1", 2, 1, false);` rồi `Tick(20)` tới DONE
   → kiểm nhanh: L1 casual phải thắng (U-22: plan web 98 %), log `bots-runs.csv` hợp lý, không exception (`read_console`).
   Nếu `Tick` trả `success:false` rỗng (như U-22) thì gọi `Status()`.
3. So 1 màn với web: L1–5 `Start("1-5", 10, 3, true)`; ghi chênh lệch so `bots.js` web nếu có số cũ (`city-blast/levels-gd/WS-BOT3/`,
   không chạy được web trên Mac thì ghi "chưa so web" cho Lead).
4. Cả 36: `Start("all", 10, 3, true)` — ước tính vài giờ (mỗi lượt ~5–10 s thực); không xong 1 lượt thì lượt sau `Start("<màn còn lại>")`
   (bots.csv nối thêm dòng, không mất). Có thể chạy `gates=false` trước cho cả 36 (cổng 6/7 là ưu tiên), cổng 1–4 sau.
5. Rủi ro cần xem: (a) camera chép lúc Plan có thể chưa đứng yên (rig còn trượt) → pickable khác người chơi một chút;
   (b) `Destroy` trễ khi paused: bench gọi `EditorApplication.Step()` sau mỗi màn để dọn; nếu bộ nhớ tăng nhiều thì thêm Step sau mỗi lượt;
   (c) Score/WaveDone headless phải giống Game: so 1 lượt plan web L1 bằng tay nếu số lạ.
6. Report `reports/bots-<ngày>.md` (bảng bậc spec / bậc đo / cổng), handoff cho Gemini kiểm: compile, chạy lại 1 màn ra cùng số.

## 2026-12-17 PREP: U-50 cổng 0 (`unity/tools/gate0.py`, không cần Unity)
- `python3 -I unity/tools/gate0.py U1` / `U1 U3` / `all`: cần `1-GD-SPEC.md`, `2-ART.md` có mục "Phương án chọn" không trống
  (tiêu đề `#..` hoặc dòng `**Phương án chọn:** …`), ảnh `*-concept`, `*-elevation`, `*-plan` (.png/.jpg/.webp); ảnh > 1 MB chỉ cảnh báo.
- Chạy 17/12: U1–U5 TRƯỢT cả 5 (thiếu 2-ART.md + 3 ảnh: U-41/U-49 của Gemini chưa có) → exit 1. Kết quả này ghi DAILY khi tới lượt.
- Gemini kiểm: chạy `all` sau khi U-49 xong phải ra ĐẠT; thử xoá mục "Phương án chọn" ở 1 file → TRƯỢT.
- U-52 bãi vàng: không code riêng; `BotBench.Start("all", 0, 0, false)` + `Tick` chỉ chép camera + nghỉ 8 s + đo bãi (~10 s/màn),
  bảng vi phạm ở cột `Bai`/`Cong1` của `metrics/bots.csv` → chép vào report U-52.

## 2026-12-17 ~21:4x PREP: U-53 đo luật engine trên Unity (chưa compile)
- Gộp ws-unity (fast-forward `78d1cb4`). Việc ready đầu của Claude: U-42 chờ U-41/U-49, U-57/U-58/U-60 chờ test / việc trước → **U-53** (U-31 PASS test-2000).
- File mới (chỉ Editor, không vào build): `Assets/Scripts/Editor/RuleBench.cs` + `.meta`. Không đổi file game.
- Đo 3 thứ mỗi màn (headless như BotBench, Blast Power 0):
  1. `rules-reach.csv`: tầm giết của 1 TNT theo vật liệu (công thức damage, giống web, tính từ hp thật của khối trong màn): `R·(1−(hp/dmg_eff)^(1/1.1))`.
  2. `rules-legs.csv`: 1 TNT ở mặt ngoài 1 chân tầng trệt (giữa chiều cao, cách mặt 0.18 m như Game.Place); mọi chân khác trong 9 m:
     chết/đứt hết bond ở +0.25 s, đổ ở +3 s, theo khoảng cách tâm–tâm. Tổng kết theo vật liệu: khoảng cách lớn nhất bị mất theo cặp,
     nhỏ nhất còn đứng → thay số web "< 5 m chết theo cặp", "≥ 5.5 m mỗi quả một chân", "4.6 m: 1 quả gãy 2 cột".
  3. `rules-tap.csv`: góc mở màn, % khối tầng trệt mỗi toà nhắm được (tia qua tâm / qua điểm 1 m trên chân trúng chính khối đó).

### Kế hoạch lượt Claude tới (Unity MCP)
1. Compile: 0 lỗi, 0 warning ở `RuleBench.cs` (đã có `NoAutoStaticsCleanup`). Lỗi có thể: CS0136 trùng tên biến, thiếu `using`.
2. Play, `execute_code`: `return CityBlast.Bench.RuleBench.Start("1", 4);` rồi `Tick(20)` tới DONE → kiểm nhanh L1 (cột gỗ 4.6 m theo hàng:
   web nói 1 quả gãy 2 cột → phải thấy neighbour ~4.6 m bị "taken"). Đọc `read_console` lọc Exception.
3. `Start("1-5", 12)` rồi `Start("all", 8)` (~4 s/chân → ~25–40 phút cho 36 màn; chia nhiều lượt Tick được).
4. Report `reports/research-<ngày>-u53.md`: bảng số web cạnh số Unity (tầm, cặp chân, khoảng cách an toàn theo vật liệu, % tầng trệt nhắm được
   từng màn, màn nào < 100 % ở toà chính); đề xuất sửa dòng "Chung" trong `unity/levels-gd/README.md` (B4) — sửa luôn nếu số rõ.
5. Rủi ro: chân bị "taken" vì cả toà sập ngay (mái rơi) chứ không phải tầm nổ → xem cột NearestM và SameBid; nếu lẫn thì thêm lọc
   (chỉ tính Dead025 = chết vì damage) trong report, không cần đổi code. Không xoá `metrics/rules-*.csv` khi commit report.

## 2026-12-17 ~22:0x PREP: U-55 hỗ trợ chạm R9 (chưa compile)
- `Game.cs`: `Tap` gọi `PickAt` (raycast cũ, tách hàm); trượt (không trúng member nào: trời, đất, mảnh vụn) → `SnapPick`: port đúng
  web feel Q2 (`src/levels6/patch/v13-feel.js:218–245` q2Pick): vòng 7.5/15/22 pt × `UI.Scale` (8 điểm rồi 12, lệch góc r·0.26),
  vòng đầu có khối được thì thắng, chia đôi 3 lần về phía ngón tay, chọn khối gần nhất; khối được = không keep, không anchor, không dead.
  Chạm trúng member (kể cả nhà xanh → vẫn "Protected!") không bao giờ bị dời. Web ghi rõ: "phần < 24 pt" không phải luật riêng,
  cột mảnh có vùng 22 pt nhờ luật trượt. Không làm ghost TNT lúc chạm xuống (web có, nhưng R9 không yêu cầu; NONEW).
  Booster Ball/Sky cũng được snap như web (web bọc cả onTap). Bot (BotBench) giữ `Tap` riêng, chính xác như cũ.
### Kế hoạch kiểm (Unity MCP)
1. Compile 0 lỗi, 0 warning mới ở `Game.cs`.
2. L13 và L24 (hoặc màn có cột mảnh ở góc mở màn): `execute_code` lấy `Camera.main.WorldToScreenPoint` tâm 1 cột, chạm (gọi `Tap` qua
   reflection, private) ở cạnh cột lệch ngang 3/5/7 px (×UI.Scale) ra ngoài → mỗi lần thêm 1 TNT trên đúng cột đó; lệch 30 pt → không đặt
   ("Tap a building" không có, chỉ không làm gì như cũ). Chạm lên nhà xanh → vẫn toast Protected.
3. Double tap vẫn nổ (L2+); L1 bài học: chạm trong vòng tutor vẫn đặt được.
4. BotBench `Start("1",2,1,false)` ra cùng số như trước (bot không đi qua `Game.Tap`).
5. Ghi QUEUE U-55 awaiting test + ảnh `mac-shots/u55/`.

## 2026-12-17 ~22:3x PREP: U-58 tab "Bot độ khó" (không đụng Unity)
- Việc ready đầu: U-42 chờ U-41/U-49 (gate0 U1 còn TRƯỢT: thiếu 2-ART + 3 ảnh) → U-58 (U-57 PASS test-20261217-2130).
- File mới `unity/tools/botsheet.py` (Python 3, không thư viện ngoài). Đọc `metrics/bots.csv`, lấy dòng CUỐI mỗi màn, dải theo
  lv.js BAND/tierOf như BotBench (N/R thắng 80–90 (+10), TNT 70–80; H 30–50 / 85–100; SH 25–35 / 85–100).
  Ghi `metrics/sheet-bot-dokho.csv` (17 cột: màn, tên, build, ngày, bậc spec/đo, thắng, dải, TNT, dải, "Lệch dải", lượt, expert, cổng 1, bãi)
  và `reports/bot-curve.svg` (đường thắng lần đầu L1–36 trên nền dải xám, chấm đỏ = lệch). Hiện 36 màn, 32 lệch dải (chủ yếu TNT thừa/thiếu).
- Sheet: máy này không có gws/gcloud/connector ghi Sheet → Lead (có connector) tạo tab "Bot độ khó", dán CSV; biểu đồ:
  `python3 unity/tools/botsheet.py --sheets-json <sheetId của tab>` in thân `spreadsheets.batchUpdate` (COMBO: thắng, dải thấp/cao, cột TNT;
  tô đỏ ô "Lệch dải"). Supervisor 2 tiếng: chạy lại script sau mỗi lượt BotBench rồi dán đè dữ liệu (biểu đồ tự theo).
### Kế hoạch lượt Claude tới
1. Không có C# đổi: không cần compile cho U-58. Chạy `python3 unity/tools/botsheet.py` sau BotBench mới (nếu có) và commit CSV/SVG.
2. Mở `reports/bot-curve.svg` (Read ảnh không đọc SVG; mở bằng trình duyệt/qlmanage) xem nhãn, dải đúng chỗ.
3. Ghi NEEDS_REVIEW 1 dòng cho Lead: "U-58 dữ liệu sẵn, cần dán vào Sheet tab Bot độ khó" nếu Lead chưa làm.

## Supervisor 17/12 23:12: U-55/U-53 bị trả về do Gemini QUÁ HẠN, không phải lỗi code
- Lượt chấm 958763d (21:54–23:09) quá 75 phút; report tạm dòng đầu "VERDICT: FAIL / Đang chấm" nên relay coi là FAIL và trả về cg-pre-20261217-214334.
- Code vẫn còn: `git cherry-pick 5edecad 660d7ab` (U-55 kiểm chạm, U-53 RuleBench 36 màn) ở lượt build kế tiếp, compile lại rồi giao chấm.
- Relay đã đổi (2b36b9b): luân phiên lượt build; Gemini build 23:10 gộp 12 commit wt-gemini.

## 2026-12-17 ~23:1x PREP: U-42 dựng L1–5 mới (xong phần web cả 5 màn, chờ kiểm Unity)
- Report FAIL `test-20261217-2155` là Gemini **quá hạn 75 phút** (report rỗng "Đang chấm…"), không phải lỗi code. ws-unity bị trả về
  `cg-pre-20261217-214334`, nên U-55 (`5edecad`) / U-53 (`660d7ab`) / U-58 không còn trong ws-unity; chúng vẫn ở wt-claude → relay gộp lại.
  Lượt tới cần kiểm lại cả U-55/U-53 (handoff cũ còn đúng) cùng U-42.
- gate0 U1–U5 nay exit 0 (U-49 Gemini xong) → U-42 hết chặn.
- Đường ống (không sửa `city-blast/`): `unity/tools/levelgen/g7u.js` (builder, chèn TRONG closure g7 engine lúc build) + `levels.js` (dữ liệu màn)
  + `build.js` (chèn vào bản web đã build, thay LEVELS[slot-1] sau thứ tự chơi cuối) + `check.js` (Playwright: đứng yên 8 s, plan, 1 TNT,
  sai bài học, bãi, số khối, occ45 trên khối thật). Xuất bằng `unity/tools/export-levels.js` (U-32) như cũ.
  Máy này: `PATH=/tmp/cbu-py/bin:$PATH node src/tools/build-main.js /tmp/cbu-game.html` (Pillow trong venv /tmp/cbu-py), Playwright ở
  `/tmp/cbu-node/node_modules` (NODE_PATH), libs `/tmp/cb-libs/lib`. (/tmp mất khi khởi động lại: README §4 có cách dựng lại.)
- U1 Pillar Stage → `L01.json`: web đứng yên 0 gãy, plan 2 TNT 90.3 %, 1 TNT (cột sau-phải) đổ A 100 % (69.6 %), sai bài học (4 TNT vách điện)
  70.6 % (< 80 RULES gate 5; chưa đạt mức 50 % phiếu tự đặt: gỗ tầm 3.3–3.8 m, 4 quả dồn phá khung điện), occ45 8/8 hai dấu, bãi 17.7/18, cao 30.7 m.
  Lệch phiếu: luật nền `weak-tip` (1 cột là đổ, như L1 cũ) thay vì "1 TNT gãy 2 cột" (U-53: Unity không gãy cặp ở 4.6 m; L1 chạm đúp = 1 quả);
  xà giằng theo x ở 3.2/7.0/10.2 m, theo z chỉ tầng trên (xà z ở 3.2 m che cột sau ở góc 45°); điện đứng trên bệ 1.8 m (TNT giữa vách cách đỉnh cột > 3.8 m).
- U2 Spire Belfry → `L02.json`: đứng yên 0 gãy, plan 8 TNT 91.3 % đợt 1, 1 chân 3 %, 2 chân chéo tháp đứng (A 6 %), 2 chân sau tháp đè nhà thờ
  (B 99 %), sai bài học 31 %, occ45 4/4. Nhà thờ dùng luật `crush` (tip để nửa sau 18 m đứng: plan chỉ 57 %). Ngọn kim nhìn còn bậc thang (U-43).
- U3 Clock House → `L03.json` (ce8da6e): đứng yên 0 gãy, plan 8 TNT 94.5 %, 1 chân 0.7 %, sai bài học (10 TNT rải ≥ 5.5 m trên vách)
  **69.8 %** (< 80 gate 5, chưa đạt 50 % phiếu), occ45 4/4. Lệch phiếu: tháp z 3.0 (phiếu 1.5: khe chân tháp – vách hội trường 2.5 m),
  `pierTnt 1`, khung tháp ×8 hp, hội trường 3 hàng cột.
- U4 Pile Light → `L04.json` (0829ca3): đứng yên 0 gãy, plan 7 TNT 95.4 %, 1 chân 0.4 %, 2 chân không kề 0.6 % (A 4 %), 1 TNT giữa tường gạch
  B 5 %, sai bài học 35.3 %, occ45 6/6, bãi 17.8 / mục tiêu 17.6. **Cổng 3/4 bậc N chưa đạt trên web**: 3 quả tốt nhất 58.3 % (> 50),
  5 quả 88.7 % (≥ 85) → để BotBench Unity đo; nếu Unity cũng vượt: hạ `shove`/khối lượng nhà gạch hoặc nâng hp trụ gạch (`pierTnt 2` đã thử,
  hỏng plan). Ống khói là decor trên mái (làm thành viên đất thì nó đứng một mình sau khi nhà đổ, giữ 1/4 khối lượng).
- U5 Octagon Farm → `L05.json` (436049f): đứng yên 0 gãy, plan 8 TNT 90.7 % (bắn đủ 8 chân trong, đã dò), 1 chân 0.3 %, 1 TNT mỗi silo 1 %,
  2 chân chéo mỗi silo 2 %, 8 TNT ngả ra ngoài 50.3 %, occ45 8/8 cả hai dấu trên khối thật, bãi 17.1/18, 80 thân.
  Lệch phiếu: W/E R 13 chân 5.0 × 5.0, F/G φ ±23 R 16 chân 4.5 × 5.0 (phiếu R 14/15, chân 5.5 / 5.5 × 6.5: sàn chân = hộp bao các chân xoay,
  W và F chồng nhau → nổ tung lúc đứng yên; sàn còn che chân trong ở 45°; dò lưới bằng occ45 trên hình thật). Thân silo = lõi ẩn mật độ 0.7
  gỗ (0.35 thì silo nhẹ, nằm tựa lên mái, kho không sập: plan 39 %); mái kho ẩn mật độ 0.4; trụ tầng gỗ kho hp thường (×4 thì silo không phá được).
  Kho sập bằng va chạm thường (không hit7/dom7 — Unity chưa có dom7). check.js thêm `u42.alt` (đặt TNT thẳng lên chân xoay; `altOnly` thay
  phép thử "sai bài học" vách). Sàn chân silo nhìn là hình vuông thẳng trục dưới chân xoay (U-43 art có thể làm decor tròn/xoay che đi).
### Kế hoạch kiểm lượt Claude (Unity MCP)
0. Gộp lại U-55 (`5edecad`) / U-53 (`660d7ab`) nếu ws-unity chưa có, kiểm như handoff cũ.
1. Compile (U-42 chỉ đổi JSON + tool; không C#). Play L1–L5 từ Home: L1 tay chỉ cột sau-phải (sol[0]), chạm đúp → điện đổ; L2 thẻ BLAST,
   tay 2 chân sau; L5 silo đổ vào kho, kho sập.
2. BotBench `Start("1-5", …)` (U-57): cổng 1 đứng yên 8 s trên vật lý Unity, thắng lần đầu (T 80–90 % L1–2, N L3–5), cổng 3/4 (L4 web
   chưa đạt), bãi (`padR` 18) 0 vi phạm. Ghi bots.csv. Chú ý L5: silo xoay = chân thẳng trục ở vị trí xoay (không có thân xoay), kho phải sập
   bằng va chạm trên PhysX (web 90.7 %); nếu Unity < 85: tăng `CORE_D` (g7u.js) hoặc hạ `ROOF_D`, xuất lại.
3. Ảnh Unity mở màn / sau nổ / kết thúc vào `mac-shots/u42/` (đã có web-L1..L5-open.png để so). Nếu Unity khác web nhiều → ghi số,
   chỉnh `g7u.js` / `levels.js`, `node unity/tools/levelgen/build.js /tmp/cbu-game.html /tmp/cbu-u.html`, `check.js`, xuất lại.

## 2026-12-18 ~00:5x lượt build: kiểm U-42 trên Unity (73789a3)
- L1–L4 mới đạt (bảng trong handoff). L1 chỉ 85.2–86.1 % (web 90.3): cần thêm biên (vd. nhà nhỏ cổng hp/khối lượng, hoặc xà giằng) ở lượt sau.
- L5 Octagon Farm hỏng: silo F/G sụt thẳng đứng (lõi từ y 16.7 → 11), W/E ngả theo trục rồi lướt cạnh kho; kho không sập (44–54 %).
  Đã biết: nhóm BASE W/F/G/E có `decks: []` (web cũng vậy: `v15-base.js:49` chọn deck `floor === f0`, sàn silo là floor 1), nên
  không có shove và luật "no stubs" giết cả 4 chân sau hold + 2.5 s; `Go()` lấy hướng theo trục trội (X hoặc Z), silo đặt chéo thì ngả lệch.
  Hướng sửa (g7u.js g7uStaveSilo): sàn silo floor 0 (để thành deck của nhóm → shove 2 m/s + giữ chân xa), hoặc chân trong thấp hơn/ít hp, rồi check.js + xuất lại.
- **Bẫy thử nhanh:** `App` nạp mọi màn lúc khởi động (`App.cs:68`), sửa JSON trong Play không có tác dụng: phải stop/play lại. Các phép thử
  tạm của lượt này (lõi ×1.6, chân ngoài hp ×10, thêm decks) đã chạy bản gốc nên KHÔNG có kết luận; làm lại sau khi restart Play.

## 2026-12-18 ~01:0x PREP: U-42 L5 Octagon Farm sửa cho PhysX (`687cfc1`, chưa kiểm Unity)
- Gộp ws-unity sạch (e995f50). 346a6d9 chờ chấm; report FAIL mới nhất (`test-20261218-0029`) là phần art của Gemini (CameraRig L1 cũ), không phải việc Claude.
- **Chẩn đoán L5 trên Unity (đọc `Sim.Go` + JSON 436049f, không chạy Unity):**
  1. Nhóm BASE W/F/G/E có `decks: []` (sàn silo floor 1, `setup` chỉ lấy floor === f0) → không shove, "no stubs" không thấy sàn.
     Trên PhysX (bond chắc hơn sau U-31) 2 chân bản lề + sàn đứng như khung cứng suốt `hold` 2.5 s; tới hold + 2.5 s "no stubs" giết cả 4 chân → silo **sụt thẳng** (lõi y 16.7 → 11 ≈ cao chân 6 m: khớp quan sát F/G).
  2. W/E (φ ±60, chân 5×5): trục X, chân ngoài thứ hai có u = −0.27 → hàng "mid" (bị giết lúc 0.4 s) → silo treo trên 1 chân, đổ theo hướng (1, 0.27) → **lướt qua mặt trước kho** (khớp quan sát). F/G (4.5×5) u = ±0.36, sát biên 0.35.
- **Đổi:** `g7u.js` sàn silo floor 0 (deck của nhóm → shove 2 m/s về phía bản lề lúc 0.2 s); `levels.js` chân W/E [5.5, 4.0], F/G [5.0, 4.5], F/G R 16.5
  → u bây giờ W/E ±0.41, F/G ±0.45: 2 chân trong near, 2 chân ngoài far (bản lề) ở cả 4 silo (đã đọc từ JSON xuất). Pair reach 1.3 × gap 4.0/4.5 = 5.2/5.85:
  cặp ngang (trong-trong, ngoài-ngoài) là cặp; cặp dọc 5.5/5.0… F/G cặp dọc 5.0 < 5.85 vẫn là cặp (như cũ).
- Web (`check.js` 5): đứng yên 0 gãy drift 0.013, **plan 89.5 %**, 1 chân 0.3 %, 1 TNT/silo 1 %, chéo 2 %, ngả ra ngoài 49.4 % (kho 7 %), inner 91.5 %, occ45 8/8 hai dấu, bãi 17.0/18, 80 thân.
  Chỉ thử sàn floor 0 mà giữ chân cũ: plan web 41 % (shove theo trục X đẩy W/E lướt qua kho) → phải đổi chân cùng lúc.
  **Phép thử "ngả ra ngoài" hỗn loạn:** vài bố cục gần đó cho 93 % vì chân bản lề bị đá vào trụ gạch kho (kho đổ dù silo đổ ra ngoài). Bố cục đã chọn 49 %; sửa gì thêm phải chạy lại.
  `check.js` alt nay in thêm % đổ từng toà (`[tnt, %, {A,W,F,G,E}]`).
- `L05.json` = **Octagon Farm** (thay Red Barn). Nếu Unity vẫn hỏng: trả lại Red Barn bằng `git show cg-good-20261217-212930-56740-24115:unity/CityBlastU/Assets/Resources/Levels/L05.json`.

### Kế hoạch kiểm lượt Claude (Unity MCP)
1. Compile (không đổi C#). **Stop/Play lại** sau khi gộp (App cache màn lúc khởi động).
2. L5 từ Home: P + B ×3. Đích ≥ 85 % đợt 1 (web 89.5). Nhìn: 4 silo ngả vào kho (không sụt thẳng, không lướt), kho sập. Log `sim` group W/F/G/E: `decks.Count == 1`, `dir` W (1,0) / E (−1,0) / F,G (0,−1).
3. Nếu silo vẫn không ngả kịp trước no-stubs: tăng `shove` '*' 2 → 3 (levels.js `base['*']`) hoặc `hold` 2.5 → 3.5, build + check + xuất lại (lệnh ở mục 23:1x).
   Nếu silo ngả nhưng kho không sập: `CORE_D` 0.7 → 0.9 (g7u.js), chạy lại check (ngả ra ngoài phải < 85).
4. Thử sai bài học trên Unity: 8 TNT chân ngoài (< 85, web 49), 1 chân mỗi silo (~1 %).
5. L1 vẫn sát 85 (85.2–86.1, web 90.3): chưa đổi gì (không có Unity để đo). Ứng viên khi có Unity: `base.A.shove` 2.5 → 3.5 (đẩy hội trường văng xa khỏi đống sàn),
   hoặc hạ mật độ sàn sân khấu; đo `Score` thành phần (massFrac / hFrac) ở cuối để biết phần nào giữ điểm (ảnh end: hội trường nằm nguyên khối trên đống sàn > groundY 1.5).
6. Ảnh `mac-shots/u42/unity-L5-{open,plan,boom,end}.png` (ghi đè bản hỏng), so `web-L5-open.png`.

## 2026-12-18 ~01:3x PREP: không có việc mới chuẩn bị được
- Gộp ws-unity sạch (`f22285c`, chỉ DAILY). 346a6d9 vẫn chờ chấm; report FAIL mới nhất (`test-20261218-0029`) là phần art Gemini.
- Việc Claude: U-42 phần L5 đã chuẩn bị (`687cfc1`, kế hoạch kiểm ở mục 01:0x); biên L1 cần đo trên Unity (web 90.3 ≠ Unity 85) nên không đổi mù.
  Còn lại đều awaiting test / proposed / blocked; U-60, U-62 chờ U-42 xong. Lượt tới: làm theo kế hoạch mục 01:0x.

## 2026-12-18 ~02:3x PREP: U-42 sửa L1/L2 sau FAIL `test-20261218-0139` (`8a4dbd5`, chưa kiểm Unity)
- Gộp ws-unity sạch (`ef61a69`; commit_awaiting_verdict none). FAIL 01:39: L1 Unity 84.5/83.8/85.1/84.7/88.4 (TB 85.3), L2 92.9/84.9/79.3/83.9/98.0 (TB 87.8).
  Luật mới: ≥ 10 lượt Unity, TB ≥ 90, không lượt < 85 cho L1–5.
- **Đo độ dao động trên web:** web tất định, nên `unity/tools/levelgen/spread.js` thêm vận tốc ngang ngẫu nhiên ±0.05 m/s cho mọi thân 1 khung sau BLAST (seed theo lượt).
  Bản cũ 20 lượt: L1 TB 90.1 min 88.1, **L2 TB 79.3 min 54.9 (hai đỉnh ~57 / ~92)**, L3 94.3 / 90.1, L4 95.7 / 93.4, **L5 Octagon 86.4 / 72.8**. Khớp kiểu dao động trên Unity.
- **L2, nguyên nhân:** 6 cột trệt nhà thờ đều chết (ring) nhưng vách gỗ tầng trệt (member, nối bond với sàn) vẫn treo sàn → cả nhà thờ đứng (luật BASE giết cột, không giết vách).
  Sửa `g7uLogChurch` `open1`: tầng trệt chỉ còn cột; vách gỗ = decor bám cột gần nhất. `roofD 0.3` (key `g7uShinH`): mái gable 4 tấm đặc = 51 % khối nhà thờ, nằm chồng 2.6–7 m.
  `base.B` ghi rõ `reach 1.6` (exporter vẫn xuất 1.6 cho Unity; web cho kết quả y hệt). Web: plan 92.3, spread **TB 95.8 min 92.3**, 1 chân 1 %, sai bài học 33 %.
- **L1, nguyên nhân:** sau plan, khối còn lại chủ yếu là 2 bục 1.8 m đặc (31 % khối hội trường) nằm trên đống đổ, tâm 1.6–2.2 > groundY 1.5 (chỉ tính nửa).
  Sửa `g7uStage`: `podT 0.4` (bục rỗng: tấm 0.4 m + 4 vách 0.3 m mỗi nửa), `podD 0.4` (key `wPod`: bắt đầu bằng "w" để Unity `TexFor` ra tx-wood), `deckF0` (sàn sân khấu floor 0
  → thành `decks` của nhóm A; trước `decks: []` ở cả web và Unity nên `shove 2.5` không làm gì). Web: plan 96.0, spread **TB 95.9 min 90.1**, 1 TNT 68.7 % (bản cũ cũng 65–94: thỉnh thoảng 1 TNT thắng),
  sai bài học 66.8 % (< 80; bản cũ 45: bục nhẹ hơn nên 4 TNT trên vách phá thêm). shove 3.5 không hơn.
- **L5 Octagon Farm (chưa sửa):** lõi silo `s = D/√2` (D 5 → nửa 1.75) nằm phẳng trên đất vẫn có tâm > 1.5 → silo đổ chỉ tính nửa; thử lõi mỏng 2.7–2.9 (bù mật độ) thì kho bát giác
  không sập (spread TB 48–79) nên bỏ. Kho sập nhờ va chạm silo = hỗn loạn (như nhà thờ L2). Hướng sau: cho kho sập theo luật (BASE ring + vách gạch kho không chịu lực, như `open1`),
  rồi mới làm lõi mỏng. Unity hiện chạy Octagon Farm (`2a96454`, web plan 89.5); nếu Unity < ngưỡng thì trả Red Barn (`git show cg-good-20261217-212930-56740-24115:unity/CityBlastU/Assets/Resources/Levels/L05.json`, Unity 96.1 TB 5 lượt).
- Gemini (vùng art): `Fx.MatOf` chưa biết key `wPod` (bond steel → hiệu ứng thép); nên thêm `wPod` vào nhóm Timber cạnh `mdW`. `g7uShinH` giống `g7uShin` (Concrete).

### Kế hoạch kiểm lượt Claude (Unity MCP)
1. Compile (không đổi C#). **Stop/Play lại** sau khi gộp (App cache màn lúc khởi động).
2. L1, L2 từ Home P + B **≥ 10 lượt mỗi màn** (BotBench hoặc tay): TB ≥ 90, không lượt < 85. Ghi bảng từng lượt. Nhìn: L1 hội trường trượt khỏi đống cột về phía +x (shove giờ có tác dụng),
   bục rỗng nằm thấp; L2 nhà thờ sập phẳng sau 2 cột góc trước, vách gỗ trang trí biến mất theo cột. Ảnh `mac-shots/u42/unity-L1/L2-{open,plan,boom,end}.png`.
3. Đứng yên 8 s 0 gãy (L1 có thêm 8 vách bục, L2 bỏ 6 vách trệt). Khung hình Plan: toà + khối tính điểm trong x 0.05–0.95, y 0.10–0.90 (L1 lần trước x 0.036 → **sát mép trái**; nếu < 0.05 thì báo/sửa `yaw`/pad hoặc CameraRig là vùng Gemini).
4. L3, L4 cũng đủ 10 lượt (lần trước 5/5 WIN, nhưng P-core L3 có 1 lượt 75.7). L5 Octagon Farm 10 lượt; dưới ngưỡng → trả Red Barn như trên rồi đo 10 lượt.
5. Nếu L1 Unity vẫn thấp: so phần còn lại bằng `Score` (massFrac / hFrac) cuối lượt; ứng viên `podD 0.3`, hoặc bỏ `deckF0`. Lệnh build/kiểm/xuất:
   `node unity/tools/levelgen/build.js /tmp/cbu-game.html /tmp/cbu-u.html && NODE_PATH=/tmp/cbu-node/node_modules node unity/tools/levelgen/check.js /tmp/cbu-u.html 1,2 && NODE_PATH=/tmp/cbu-node/node_modules node unity/tools/levelgen/spread.js /tmp/cbu-u.html 1,2 20 && NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/export-levels.js /tmp/cbu-u.html 1,2`.

## 2026-12-18 ~09:3x PREP: không có việc mới chuẩn bị được
- Gộp `cg-good-20261218-085602-89649-8478` (luật 08:50: chỉ gộp tag good). Xung đột `QUEUE.md` (dòng Claude giữ bản wt, dòng Gemini lấy bản tag; giữ U-62) và
  `handoff.md` (lấy bản tag: handoff Gemini → Claude). Không gộp ws-unity: `f444759a` (U-42 L1–5 đạt luật 18/12, L5 Red Barn) đang chờ chấm.
- Commit sửa trong lượt build (`c0dcd3f8` L1 mái nhẹ + shove 3.5, `35cf1138` L3 shove 3) chỉ có ở ws-unity, chưa ở wt-claude: lượt sau KHÔNG sửa lại L1/L3 từ bản wt.
- Việc Claude: U-42 awaiting test; U-60 chờ U-51 (Gemini, sau U-43) + U-59 phần ảnh game; U-62 chờ U-60; U-58/U-52 chờ Lead. → không có việc ready.
- Lượt tới: nếu U-42 PASS → U-60 khi U-51/U-59 xong; nếu FAIL → sửa theo report (lệnh build/kiểm/xuất ở mục 02:3x). Octagon Farm (L5) để sau, notes mục 02:3x.

## 2026-12-18 ~11:5x BUILD: U-42 sửa sau FAIL test-0954
- Relay trả về cg-pre-091424 làm mất c0dcd3f8 (L1) / 35cf1138 (L3) / L5 Red Barn: đã lấy lại bằng checkout file từ f444759a (c23dc9f). wt-claude chưa có c23dc9f/2ce7cfa: PREP sau chỉ gộp tag good, đừng sửa L1/L2/L3 từ bản wt cũ.
- L2 đuôi < 85: sàn nhà trại D nằm y 3.7 (< standDrop) nên 'đứng', no-stubs bỏ qua -> tường tầng 2 đứng 7.1 m. Sửa base '*' stiff (hold 0). shove riêng không đổi gì trên Unity (cùng chuỗi số).
- Unity tất định theo thứ tự chạy sau khi vào Play: muốn thấy đuôi phải chạy nhiều lượt liên tiếp (L2 lỗi ở lượt thứ 15).
- Bộ chạy: execute_code đăng ký EditorApplication.update + IEnumerator (Step mỗi MoveNext), kết quả ở SessionState cbRes; in khối còn đứng khi < 90.

## 2026-12-18 ~12:0x PREP: không có việc mới chuẩn bị được
- STATE trên ws-unity: `commit_awaiting_verdict: 0db46bb9` (U-42 build 11:5x, sau FAIL test-0954), last_good_tag vẫn `cg-good-20261218-085602-89649-8478`
  (wt đã gộp, "Already up to date"). Không gộp ws-unity (luật 08:50).
- Việc Claude: U-42 awaiting test; U-60 chờ U-51 (Gemini, sau U-43) + U-59 phần ảnh game; U-62 sau U-60; U-58/U-52/U-22a chờ Lead → không có việc ready.
- Bản wt-claude chưa có `c23dc9f`/`2ce7cfa` (L1 roofD 0.25 + shove 3.5, L2 nhà trại stiff, L3 shove 3, L5 Red Barn): lượt sau nếu cần sửa L1–5 thì làm trên ws-unity, KHÔNG từ bản wt.
- Lượt tới: U-42 PASS → U-60 khi U-51/U-59 xong; FAIL → sửa theo report (lệnh build/kiểm/xuất ở mục 02:3x).

## 2026-12-18 ~12:3x PREP: gộp tag good mới, không có việc ready
- STATE ws-unity: `commit_awaiting_verdict: none`, U-42 **PASS** (`test-20261218-1201`: L1 15 lượt TB 93.0 min 90.7, L2 20: 93.0/89.0, L3 20: 95.5/90.8,
  L4 10: 94.4/91.2, L5 Red Barn 10: 95.5/93.1; khung 5/5 lọt). Gộp `cg-good-20261218-115536-89649-8503` vào wt (`4256eac9`); xung đột chỉ `notes-claude.md` (giữ cả hai mục).
  wt-claude giờ đã có `c23dc9f`/`2ce7cfa` → cảnh báo "đừng sửa L1–5 từ bản wt cũ" ở các mục trước hết hiệu lực.
- Việc Claude: U-60 chờ U-43 → U-51 (Gemini, ảnh game khớp bản vẽ) + U-59 phần ảnh game; U-62 sau U-60; U-58/U-52/U-22a chờ Lead;
  U-57 còn "chạy lại L1–5 sau U-42" cần Unity (có thể làm ở lượt Claude nếu không có việc khác: BotBench L1–5 → `metrics/bots.csv`). → không có việc PREP được.
- Lượt tới: nếu không có FAIL và U-51/U-59 chưa xong → U-57 chạy lại bot L1–5 (Unity); khi U-51/U-59 xong → U-60 gói `reports/l1-5-khai-check.md`
  (số Unity lấy từ `test-20261218-1201.md` §2–3, ảnh `mac-shots/u42c/`).

## 2026-12-18 ~12:4x PREP: không đổi, không có việc ready
- STATE: `commit_awaiting_verdict: none`, last_good_tag `cg-good-20261218-115536-89649-8503` đã gộp ("Already up to date").
- Việc Claude như mục 12:3x: U-60 chờ U-51/U-59 (Gemini, sau U-43); U-62 sau U-60; U-58/U-52/U-22a chờ Lead. Lượt Claude tới: U-57 chạy lại bot L1–5 trên Unity nếu chưa có việc khác.

## 2026-12-18 ~15:xx PREP: U-70 đợt 2 — L3 Clock House trên đất, 18 TNT (`5b36632c`, chưa kiểm Unity)
- STATE: `commit_awaiting_verdict: none`, last_good_tag `cg-good-20261218-143032-52172-9886` đã gộp (wt HEAD 2454bba9). Không gộp ws-unity.
- Khai 18/12 14:4x (qua phiên trực tiếp, chưa ghi vào QUEUE ở tag good): L1–L2 giữ chân (dạy "đánh chân"); **từ L3 toà nằm trên đất, chắc hơn, ≥ 15 TNT**;
  làm theo lô 5 màn (xong L1–5 làm tiếp L6–10, không chờ Khai); hết lô Gemini chạy tester UX/UI.
- L3 mới: tháp đồng hồ có tầng trệt vách gỗ (`g7uClockTower` `ground:1, ns:2`), hội trường 8×8 (`g7uHall hx 4 hz 4`), 2 cánh E/D; mọi cột trệt `pierTnt 2`.
  Kho 18 TNT, lời giải 16 (2 quả × 2 cột trước của mỗi toà). Bản chân cũ giữ trong levels.js (`U3legs`) và tag cg-good-20261218-143032.
- Web: plan **96.3 %** (1 đợt), spread 20 lượt **TB 96.5 min 88.3**, đứng yên 0 gãy, 1 TNT 1.6 %, 4 TNT (1/cột, 2 toà) 54 %, **8 TNT (1/cột) 94 %**, 14 TNT lên vách 99.9 %.
  → Chưa đạt ý "ít bom thì không đủ": cột chết do va đập lúc nổ (dv > shatter 8) rồi luật tip kéo cột kề, không phải do hp. Đã thử pierTnt 3, sag 0, bond ×3: gần như không đổi.
  Chấp nhận cho L1–5 (mục tiêu PHÊ, không làm khó); hướng sau nếu Khai muốn bắt buộc ≥ 15: cột nặng hơn (mass) hoặc shatter riêng cho cột.
- `check.js`: `L.u42.phe` → wrong-lesson / occ45 chỉ là thông tin (L3: 16/22 điểm cột bị toà khác che ở góc 45° web; TNT lên vách vẫn thắng nên không chặn).
- `build.js`: hook `L.u70 = {hp, bond}` nhân hp khối / cap bond sau khi dựng (web), exporter xuất số đã nhân → Unity không đổi C#. Chưa màn nào dùng.

### Kế hoạch kiểm lượt Claude (Unity MCP)
1. Compile (không đổi C#). **Stop/Play lại** (App cache màn). L03.json: 120 thân, 245 bond, 4 nhóm base, 591 mảnh trang trí, kho 18.
2. Khung Plan mở màn (Phone 1080×1920): toà + khối tính điểm trong x 0.05–0.95, y 0.10–0.90. Toà trải x −13…+15 (rộng hơn bản chân); nếu tràn: giảm `x` của T/D hoặc yaw.
3. Đứng yên 8 s: 0 gãy. Đặt 16 TNT theo plan (BotBench) **≥ 10 lượt**: TB ≥ 90, ≥ 9/10 thắng đợt 1. Ghi thêm số TNT tối thiểu thắng (thử 8, 12) và thời gian sập.
4. Nhìn cảm giác phê: tháp đổ ngang qua mặt trước hội trường (+x), dây chuyền nhanh. Ảnh `mac-shots/u70/unity-L3-{open,plan,boom,end}.png`.
5. Nếu Unity < ngưỡng: thử `u70: { bond: 0.7 }` hoặc shove 3 trên A/T; nếu quá dễ (8 TNT thắng chắc) vẫn chấp nhận (mục tiêu phê). Lệnh build/kiểm/xuất: mục 02:3x, slot 3.
- Việc tiếp: L4 / L5 lên đất cùng kiểu (chưa làm), rồi report `reports/research-20261218-u65.md` (U-70).

## 2026-12-18 ~16:xx PREP: U-70 đợt 3 — L4 + L5 trên đất (`4362fcbb`, `767017df`, chưa kiểm Unity)
- STATE ws-unity: `commit_awaiting_verdict: bcb80f57` (U-70 đợt 2 L3, Gemini đang chấm) → KHÔNG gộp ws-unity; gộp tag good `cg-good-20261218-151731-89669-24796`.
  Nếu L3 đợt 2 FAIL: sửa L3 trước (lệnh build/kiểm/xuất ở mục 02:3x), rồi mới tới L4/L5 dưới đây.
- **L4 Pile Light** (`levels.js` U4, bản chân giữ `U4legs`): hải đăng bỏ 6 chân cao, ngồi trên tầng trệt có vách (`g7uPileLight ground:1`: 4 cột gỗ trắng
  pierTnt 2, cửa đỏ z+, 6 chân trên r 3.6 + phòng đèn như cũ, cao 25.3 m thay 30). Nhà gạch B/C pierTnt 3 (gạch cứng hơn gỗ = bài học L4).
  Kho 18, lời giải 16 (A:x- 2 cột × 2, B/C:z+ 2 trụ × 3). Câu: ftip "Brick is tough: pile more TNT on it.", dud "Not yet. Brick needs more TNT!".
  Web: plan 98.2, spread 20 lượt TB 97.8 min 87.9, đứng yên 0 gãy; 1 TNT/cột (6) 58 %, 2/cột (12) 45 %, chỉ 2 nhà × 3 (12) 40.7 (nhà gạch đổ 100 %, 2 TNT/trụ chỉ ~20 %).
  78 thân, 138 bond, 341 decor.
- **L5 Red Barn** (màn Unity đang chơi; Octagon Farm giữ `U5octo` chờ Khai): cùng bố cục E02, tầng trệt hở của kho + 4 silo được phủ vách gỗ + cửa
  **làm decor bám cột** (`g7uBarnG`/`g7uSiloG` bọc builder web `wsBarn`/`wsSilo`). Thử vách là member trước: vách sau/hông giữ hàng cột sau → kho 82 %, plan 85.3 → bỏ.
  Cột trệt pierTnt 2 (hp 30 → 433). Kho 22, lời giải 20 (mỗi toà 2 cột trước × 2). ftip "Blast two corners on one side: it tips that way.".
  Web: plan 98.0, spread TB 98.2 min 97.2, đứng yên 0 gãy; 1 TNT/cột (10) vẫn 97.1 (như L3: cột chết do va đập — chấp nhận, mục tiêu phê).
  check.js báo pad fail (far 33.2 > r 30.5, target 29.8 > 17.7) **y hệt bản Red Barn cũ** (bố cục web; Unity khung đã PASS ở test-1201) → không phải lỗi mới.
- Xuất lại L1–L4 sau khi sửa g7u.js: giống hệt từng byte (chỉ L04/L05 đổi). Không đổi C#.
- **Vùng art (Gemini, ghi vào handoff):** `CityBackdrop.cs` slot 4 tô mọi `wwall` màu đỏ (cho phòng đèn) → vách tầng trệt hải đăng (y < 5) sẽ ra đỏ thay vì trắng;
  nên tô `wwall` có `spawn.y < 5` trắng (0xF0EDE5). L5 vách trệt là decor (màu trong kdGeo: kho đỏ 0xB8432F, silo gỗ 0xC58B55, nẹp 0x5E4330, cửa trắng/đỏ).

### Kế hoạch kiểm lượt Claude (Unity MCP)
1. Compile (không đổi C#). **Stop/Play lại** (App cache màn). L04.json: 78 thân / 138 bond / 3 nhóm base / kho 18; L05.json: 267 / 583 / 5 / kho 22, decor 1773.
2. Khung Plan mở màn (Phone 1080×1920) L4, L5: toà + khối tính điểm trong x 0.05–0.95, y 0.10–0.90 (L4 thấp hơn cũ, L5 cùng bố cục cũ đã lọt).
3. Đứng yên 8 s: 0 gãy (L4 có tầng trệt mới; L5 vật lý như cũ + hp cột).
4. **≥ 10 lượt mỗi màn**, luật L3+ (Khai 15:0x): 10/10 thắng trong số đợt cho phép, TB ≥ 90. BotBench theo plan (L4 16 TNT, L5 20); lượt nào đợt 1 < 85 thì đặt TNT còn lại
   vào khối còn đứng rồi BLAST, ghi % đợt 2. Ghi thời gian sập, số khối đổ, ms/bước. Thử thêm 1 TNT/cột để ghi (biết trước: dễ).
5. Nhìn cảm giác phê: L4 hải đăng đổ ngang −x đè nhà B, 2 nhà gạch sụp; L5 kho + 4 silo đổ về phía camera. Ảnh `mac-shots/u70/unity-L4-*`, `unity-L5-*` {open,plan,boom,mid,end}.
6. Nếu Unity < ngưỡng: L4 thử `shove` A 3 hoặc nhà gạch pierTnt 2 + thêm 1 TNT/trụ trong sol; L5 thử `u70: { bond: 0.7 }`. Lệnh: mục 02:3x với slot 4,5.
7. Xong: report `reports/research-20261218-u70.md` thêm mục "đợt 3", handoff Gemini chấm L4/L5 (+ ghi chú màu vách L4 ở trên). PASS cả lô → U-77-L1-5 cho Gemini, rồi U-62 + U-76 (L6–10).

## 2026-12-18 ~16:4x PREP: U-75b + U-78 (code, chưa compile/kiểm Unity)
- STATE ws-unity: `commit_awaiting_verdict: 51924aa3` (U-70 đợt 3 L4/L5, Gemini đang chấm) → KHÔNG gộp ws-unity; gộp tag good `cg-good-20261218-160613-43147-29226`.
  Nếu U-70 đợt 3 FAIL: sửa L4/L5 trước, rồi mới kiểm hai việc dưới.
- **U-75b** (`bfa7f255`): `Game.cs` Fire(): `hitStop 0.06` chỉ ở quả TNT đầu (`k == 0`) thay vì mỗi quả; `Sim.TexKeyFor` thêm `bkw/g7bk/g7bkw/a1mdB` → `tx-brick`
  (chỉ texture gốc trước CityBackdrop skin; KHÔNG đụng `MatK` dòng ~814 vì là hệ số vật lý). hitStop chỉ dừng `sim.Tick(0)`, lịch nổ theo gameT → vật lý không đổi.
- **U-78** (`3661a46c`): file mới `Assets/Scripts/Debris.cs` (lớp thường, không MonoBehaviour) — mảnh vỡ CHỈ HÌNH: không collider/rigidbody, không vào `sim.frags`
  → % điểm, camera khung, vật lý không đổi. Game nối: `OnFail` → `Shatter` (văng ra xa TNT gần nhất trong 2R), `sim.onBoom` (trước đây không ai dùng) → `Spall`
  (khối còn đứng trong bán kính bắn vài mảnh từ mặt gần TNT, ≤ 36/quả), `OnLand` → `Knock` (khối ≥ 0.6 m chạm đất bắn 2–6 mảnh). Tick theo `udt*ts` (theo hitStop/slow-mo/ff),
  vẽ ở `Game.LateUpdate` bằng `Graphics.DrawMeshInstanced` theo material của khối (đã skin), bóng tắt. Vòng 420 mảnh, sống 2.6–4 s, co dần 0.6 s cuối; Reduce motion ×0.5.
  Hình theo vật liệu (`SndOf`): gỗ → thanh ván dọc trục dài của khối; mái/ngói → viên ngói; gạch → viên gạch; bê tông/khác → mảng; kính → mảnh mỏng; thép → tấm.
  Núm MCP: `Debris.mode` (0 tắt = trước U-78), `maxChips`, `density`, `perBreakMax`, `perBlastMax`. `System.Random` riêng (không đụng `UnityEngine.Random`).
  Thêm `Sim.fragCap` (mặc định 4 = y hệt cũ) để thử cách "mảnh vật lý mịn hơn" (8) cho bảng so sánh.

### Kế hoạch kiểm lượt Claude (Unity MCP)
1. `refresh_unity(force, compile)`: 0 lỗi/0 warning mới. **Commit `Debris.cs.meta`** Unity sinh ra. Console sạch sau L1–5.
2. U-75b: L3/L4 (16 TNT) đặt plan, BLAST, ghi `hitStop` > 0 chỉ 1 lần mỗi đợt (log `Time.timeScale==0` theo khung: trước ~16 lần × 60 ms, sau 1 lần).
3. U-78 so 3 cấu hình trên L1–5 (mỗi màn ≥ 3 lượt mỗi cấu hình; luật L1–5 vẫn phải giữ với cấu hình chọn: ≥ 10 lượt, TB ≥ 90):
   A `Debris.mode=0, fragCap=4` (trước), B `mode=1, fragCap=4` (đề xuất mặc định), C `mode=1, fragCap=8`.
   Ghi: % (A và B phải giống hệt trong sai số PhysX vì B không đổi vật lý), ms/bước (`sim.stepMsAvg`), số rigidbody (`sim.BodyCount()`), `debris.Count` đỉnh,
   thời gian vẽ (Camera.Render 1080×1920, chuẩn < 3 ms), ảnh 3 thời điểm (+0.3 s, +1.2 s, +3 s) → `mac-shots/u78/L{n}-{A,B,C}-{t}.png`.
4. Nhìn: tấm tường/ván/mái vỡ ra thành nhiều thanh/viên tung toé; mảnh nảy trên cát và tan sau vài giây; không mảnh nào xuyên lên lơ lửng; texture mảnh không bị kéo giãn.
   Nếu `DrawMeshInstanced` báo lỗi shader (decor vật liệu khác) → `inst=false` rơi về `DrawMesh`; nếu quá ít/nhiều chỉnh `density`/`perBreakMax` rồi sửa mặc định.
   Nếu tấm còn nguyên mà không chết (chỉ đứt bond) vẫn bay nguyên mảng: chỉ có `Knock` khi chạm đất; cân nhắc thêm `Spall` ở `OnLand` lớn hơn hoặc dùng C.
5. Report `reports/research-20261218-u78.md` (bảng A/B/C + ảnh), handoff Gemini chấm; báo Gemini U-79: hook `Sim.onBoom`/`onFail`/`onLand` đã có, `Debris` là điểm gắn
   (Gemini có thể thay mesh/UV mảnh, thêm particle bụi theo `KindOf`).

## 2026-12-18 ~17:0x PREP: gộp tag good + U-76/U-62 phiếu L6–10 (chưa Unity)
- STATE: `commit_awaiting_verdict: none`, U-70 đợt 3 PASS (test-20261218-1641). Gộp `cg-good-20261218-163643-43147-12794` vào wt (sạch, có U-79 của Gemini).
- **Trùng U-78 ↔ U-79 (cần xem ở lượt build):** Gemini U-79 (`c08abb6a`) đã làm pool mảnh vỡ GPU-instanced trong `Fx.cs` (`Fx.I.Break` + `Fx.I.Blast` phát mảnh theo vật liệu,
  `MaxDebris 180`, shader `DebrisChunk`). `Debris.cs` của mình (U-78) cũng phát mảnh ở `OnFail`/`onBoom`/`OnLand` → hai lớp mảnh cùng lúc. Notes Gemini nói có hook
  `Fx.I.OnBlockFracture(...)` nhưng **Fx.cs đã gộp không có hàm đó** (chỉ `Blast(o,R,waveN,tint)` và `Break(p,c,impact)`).
  Kiểm: Camera.Render lúc nổ L4/L5 (16–20 TNT) với `Debris.mode=1` và `=0`; nếu > 3 ms hoặc nhìn rối: giữ `Debris` cho phần "tấm lớn vỡ thành thanh/viên" (Shatter + Knock),
  hạ `Debris.perBlastMax` (Spall) xuống ~12 hoặc tắt Spall vì `Fx.Blast` đã phun mảnh theo vật liệu. Ghi lựa chọn vào report u78 + handoff cho Gemini.
- **U-76/U-62** (`0f9248ab`): 5 phiếu `unity/levels-gd/U6..U10/1-GD-SPEC.md` + bảng README: L6 Leaning Bell (N, quét, 20 TNT), L7 Mill Chimneys (Nghỉ, 24),
  L8 Star Fort (Khó, gạch dồn bom, 22), L9 Wedge Tower (Nghỉ + dạy Wrecking Ball, 20 + Ball), L10 Twin Bridge (dạy nhiều đợt: chợ che chân tháp, 26).
  Tất cả trên đất, gạch có vai, toà chính 45 m (chặng gạch). QUEUE: U-70 done, thêm `U-77-L1-5` và `U-65` (Gemini vẽ 3 PA U6–U10) ready.
  Chưa dựng: cổng 0 cần bản vẽ Gemini. Lượt build có thể làm trước phần không cần bản vẽ: thử dựng nháp U8/U10 bằng `g7u.js` (P.ground) để đo khung 45 m.
- Điểm cần xác minh khi dựng: (1) Wrecking Ball ở L9 có được cấp sẵn gói intro không (`Economy` `wreck` `unlockAt 9`, `packN 3`) — nếu không, ftip/lời giải không được đòi Ball;
  (2) L10 R9 chạm 22 pt có chọn được chân tháp qua chợ không; (3) tháp 45 m có lọt khung y ≤ 0.90 (L4 31 m ở y 0.704).

### Kế hoạch kiểm lượt Claude (Unity MCP) — giữ nguyên mục U-75b/U-78 ở trên, thêm:
1. Sau compile: kiểm Debris + Fx U-79 chạy cùng (trên), chọn mặc định.
2. Không đổi C# ở U-76; chỉ tài liệu + QUEUE.

## 2026-12-18 ~17:2x PREP: U-78 gỡ trùng với U-79 (Fx.cs)
- STATE: `commit_awaiting_verdict: none`, tag good `cg-good-20261218-163643-43147-12794` đã gộp (Already up to date).
- Đọc `Fx.cs` (U-79 Gemini): `Fx.Blast` phun ~11×wk + 4×wk mảnh theo vật liệu từ tâm nổ (MaxDebris 180), `Fx.Break` 4–6 mảnh + bụi, `Fx.Landing` 2–5 mảnh khi weight ≥ 0.85.
  → `Debris.Spall` (36/TNT) trùng `Fx.Blast`, `Debris.Knock` (≤6) trùng `Fx.Landing`; L4/L5 16–20 TNT × 36 = 576–720 > vòng 420 → chip Spall đẩy chip **Shatter** (tấm vỡ thành thanh/viên = cái Khai đòi) ra khỏi vòng.
- Sửa `Debris.cs`: `perBlastMax 36 → 12` (16×12 = 192), núm mới `perLandMax = 3` (Knock trước 6). Shatter giữ nguyên (perBreakMax 12). Không đổi vật lý, không đụng Fx.cs (vùng art).
- Kiểm lượt build (thêm vào mục U-78 trên): L4/L5 nổ, `debris.Count` đỉnh ≤ 420 không tràn trong 1.5 s đầu; nhìn tấm gỗ/mái vẫn vỡ thành thanh/viên; Camera.Render < 3 ms với cả Fx + Debris.
  Nếu vẫn rối: `Debris.perBlastMax = 0` (tắt Spall, để Fx.Blast lo). Nếu quá thưa: trả 24.
- Hết việc PREP được: U-62 chờ U-65 (bản vẽ Gemini); U-46/U-58/U-60 chờ Lead/Khai; U-74 làm cùng U-62.

## 2026-12-18 ~17:4x PREP: không đổi, không có việc ready mới
- STATE: `commit_awaiting_verdict: none`, tag good `cg-good-20261218-163643-43147-12794` đã gộp (Already up to date). Không gộp ws-unity.
- U-75b (`bfa7f255`) + U-78 (`3661a46c`, `fcdef216`) đã chuẩn bị, chờ compile/kiểm lượt build (kế hoạch ở mục 16:4x + 17:2x).
- U-62 chờ U-65 (bản vẽ Gemini, gate0 U6–U10); U-74 làm cùng U-62; U-46/U-58/U-60 chờ Lead/Khai → hết việc PREP.

## 2026-12-18 ~18:3x PREP: U-62 L6 Leaning Bell dựng (web) + xuất L06.json (chưa Unity)
- STATE (ws-unity): `commit_awaiting_verdict: 2a890331` (U-78 build của mình) → KHÔNG gộp ws-unity; gộp tag good `cg-good-20261218-180327-43147-5188` (sạch).
- U-65 (Gemini) xong bản vẽ U6–U10, `gate0.py all` 10/10 ĐẠT → U-62 mở. Làm L6 trước (`93c2c449`).
- Pipeline chạy trong wt (ghi lại vì /tmp mất khi khởi động lại): python3 của PATH (~/.local/bin) không có Pillow → `ln -s /usr/bin/python3 /tmp/cbwt/bin/python3` rồi
  `PATH=/tmp/cbwt/bin:$PATH node src/tools/build-main.js /tmp/cbwt/game.html`; `node unity/tools/levelgen/build.js /tmp/cbwt/game.html /tmp/cbwt/game-u.html 6`;
  `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/check.js|spread.js|../export-levels.js /tmp/cbwt/game-u.html 6`.
- **Lệch phiếu (ghi để Lead/Gemini biết):** luật đổ BASE chỉ đổ theo trục (`Sim.Go`: dir = trục trội), nên dãy phố không chạy chéo (1,0,−1) như phiếu §4 mà chạy dọc **+x**
  (mặt trước z+ của mỗi nhà vẫn lộ ở góc 45°: nhà sau nằm bên phải nhà trước, không đứng trước). **3 nhà** (bỏ E) để mọi khối tính điểm trong 17.7 m (khung). Tháp thẳng, không nghiêng
  vật lý (decor lệch 0.15 m/vòng về +x làm gợi ý). Toạ độ: T (−12.5, 0), B (−0.5, 0) 18 m, C (6.7, 0) 17 m, D (13.9, 0) 16 m, khe tháp–B 5 m.
- Builder mới `g7uBellTower` (g7u.js): tầng trệt đá vuông 8×8 (chân `bk` 3 mỗi mặt x), thân tròn = mỗi vòng 3×3 cột lõi ẩn `g7uBkCore` (gạch × 0.45, hide) + vỏ decor 16 tấm/16 cột vòm/hõm vòm/gờ
  bám cột gần nhất; tầng chuông (3×3 cột) + chuông đồng + mái thấp. Cao 44 m. `g7uBrickHouse` thêm `P.fh` (cao tầng), `P.ns`, `P.awn` (mái hiên sọc) — mặc định giữ nguyên L4.
  `check.js` thêm `u42.occInfo` (occ45 chỉ ghi thông tin, kèm lý do).
- Vì sao như vậy (đo web): n 2 → chân trước chết một mình 0.5 s trước cặp (TNT nổ cách 0.2 s) → tháp nghiêng chéo +x+z trượt khỏi dãy (65 %). **n 1**: mất 1 chân là đổ, phía = phía quả nổ
  (`SideOf`) → TNT mặt x+ chân giữa → đổ +x dọc dãy; TNT mặt z+ → đổ về camera, dãy đứng (bài sai). Lõi 1 khối 6.3 m nằm đất ở y 3.2 bị tính "còn nửa" (score web: P.y < 1.5 mới tính đổ) → 3×3 cột 2.1 m.
- Số web (`check.js` 0 fail): đứng yên 8 s 0 bond; lời giải 4 TNT chân giữa x+ (`sol`) **91.4 %** đợt 1, mọi toà 100 % đổ; spread 10 lượt TB 90.4 min 89.1; 1 TNT 0.4 %, 2 TNT 0.4 %;
  đổ sai phía (4 TNT mặt z+ chân trước-trái) 58 %; rải 12 TNT lên tường B–D 20.4 %; 138 thân / 624 decor; far 18.0 (pad r 18), farT 17.4; occ45 web 8/10 (chỉ chân sau-phải + tấm sau bị B che; chân lời giải lộ).

### Kế hoạch kiểm lượt Claude (Unity MCP) — L6
1. Compile (không đổi C#). Restart Play (level JSON cache). Vào L6 qua `App.PlayLevel(5)`: không lỗi Console; nhìn tháp tròn (vỏ 16 tấm khớp, không hở), dãy 3 nhà mái hiên.
2. **Khung**: Game view Phone 1080×1920 ở Plan: tháp 44 m + D phải trong x 0.05–0.95, y 0.10–0.90. Nếu tràn: hạ `ns` 5→4 (tháp 38 m) hoặc `sh` 6.4→5.6 (levels.js part T), xuất lại.
3. Đứng yên 8 s (BotBench cổng 1): 0 bond gãy — tháp cao trên 6 chân PhysX có thể rung; nếu gãy: tăng `bond` qua `u70` hoặc chân `pw` 1.0→1.2.
4. Lời giải P+B 10 lượt (BotBench, sol 4 TNT chân giữa x+): mục tiêu 10/10 thắng (≤ 3 đợt), TB ≥ 90; ghi % từng toà. Nếu tháp đổ lệch / không tới D: đợt 2 đặt vào D là bình thường
   (từ L3 nhiều đợt OK). Nếu Unity tháp không đổ với 4 TNT (U-53: gạch chắc hơn web): pierTnt 4→3.
5. Bot thường U-57 (cổng 6/7: N 80–90 % thắng lần đầu, TNT dùng 65–80 %): lời giải chỉ 4/20 TNT → bot có thể thắng quá dễ / TNT dùng thấp. Nếu lệch dải: hạ kho 20→14 hoặc u70 hp nhà,
   ghi trước–sau. Cảm giác phê: tháp ngã ~2 s đè B→C→D.
6. Ảnh `mac-shots/u62/L6-{plan,mid,end}.png`; report `reports/research-YYYYMMDD-u62.md`; L7–L10 làm tiếp cùng cách (builder mới + levels.js slot + check/spread + export).
- **L7–L10 (chưa dựng, cần Lead/Gemini xem bố cục):** từ L6 rút ra ràng buộc hình học cho mọi màn "đổ đè": luật BASE chỉ đổ theo trục, người chơi chỉ thấy mặt **x+ / z+**
  (camera web +X+Z), nên toà đổ chỉ đổ được **+x** (phải-xuống màn hình) hoặc **+z** (trái-xuống). Toà bị đè phải nằm cùng hàng phía đó, khe ≥ (nửa sâu toà bị đè − nửa rộng toà đổ + ~1 m),
  và không toà nào gần camera hơn đứng trùng cột màn hình (x − z) với chân lời giải. Phiếu L7 (ống khói trước xưởng, "đổ về sau đè xưởng") cần đổ **−z** = mặt khuất → không làm được
  như bản vẽ PA1. Đề xuất L7: ống khói đứng **bên trái** xưởng/lán cùng hàng z, đổ +x (như L6), hoặc ống khói trước–phải lán, đổ +z lên lán đặt phía trước có lệch ngang; khung 17.7 m chỉ đủ
  ~2 cặp "đổ → bị đè". Cần Lead chốt trước khi dựng L7; L8 (Star Fort), L10 (Twin Bridge) soát lại cùng ràng buộc.

## 2026-12-18 ~19:2x PREP: U-77b (Khai duyệt 19:0x có chỉnh) — code xong, chưa compile
- STATE ws-unity: `commit_awaiting_verdict: e459332d` (U-62 L6 build) → KHÔNG gộp ws-unity; gộp tag good mới `cg-good-20261218-181539-43147-9635` (sạch).
  Dòng duyệt U-77b (`f7d18591`) nằm ở ws-unity, chưa vào tag good → đọc qua `git show`, KHÔNG sửa dòng QUEUE trong wt (tránh xung đột khi relay gộp).
- `90084b04`:
  (1) ftip đầu màn: **không đổi** (Khai: không hiện ở L3–5; `Game.cs:78` vẫn `idx <= 1`).
  (2) `Game.cs`: `ShowBlast(true, …)` mọi màn (trước `levelIdx != 0`). Bài L1 (`lesson1`): "Tap to place TNT!" (ring + dim) trên `PlanHost(0)` →
      nếu lời giải có chân thứ 2 thì "One more TNT!" trên `PlanHost(1)` (để L1 theo bài vẫn thắng đợt 1) → bỏ dim, tay **luân phiên 1.6 s** giữa "Double-tap the TNT!"
      (quả mới nhất) và "Or tap BLAST!" (trỏ nút, `GlowBlast`). Double-tap lên toà vẫn đặt + nổ. Sửa lỗi đặt chồng: trong `lesson1`, chạm chậm (> 0.6 s) lên
      quả TNT đã đặt (≤ 40 pt màn hình) không đặt thêm, chỉ mở double-tap mới. Hàm `BlastScreen()` dùng chung L1/L2 (null khi nút ẩn).
      `Economy.cs`: intro `blast` → `at 1, how "hand"` (hết thẻ "New: BLAST" ở L2; bài L2 đặt 2 TNT → BLAST giữ nguyên). `Save.TUT_V 2 → 3` (save cũ chơi lại bài L1 mới).
  (3) `Overlays.cs`: CLAIM +N → bấm xong chữ `CLAIMED` + `interactable = false`; nút cứu khi thiếu xu: `+1 TNT (150 coins)` (trước "150 coins needed");
      thẻ Win khi rương đầy (`chestProg == 5`, chỉ lần thắng đầu làm đầy): nhãn trái `+100 CHEST!` cam thay "NEXT CHEST".
  Phần nhìn để Gemini U-77a: nhãn `DETONATE` → `BLAST!` (`Hud.cs:208/314`), thẻ BRICK, tipBox Lose, spotlight Tutor.

### Kế hoạch kiểm lượt Claude (Unity MCP) — U-77b
1. Compile 0 lỗi/0 warning mới. Restart Play.
2. Xoá save (hoặc `Save.D.intro` t2l1) → L1 từ Home: nút BLAST hiện ngay (mờ khi chưa đặt), tay trỏ toà 1 → đặt → "One more TNT!" toà 2 → đặt → tay luân phiên TNT ↔ nút BLAST,
   dim tắt. Thử 3 đường: (a) bấm BLAST, (b) double-tap TNT, (c) chạm chậm 2 lần lên TNT (> 0.6 s): **không** có TNT thứ 3, số TNT không giảm. (a)/(b) L1 thắng đợt 1.
   Kiểm nhãn tutor 28 pt không tràn 300 px ("Double-tap the TNT!", "Or tap BLAST!"); ảnh `mac-shots/u77b/L1-{tap,one-more,dbl,blast}.png`.
3. L2: không còn thẻ "New: BLAST" trước màn; bài L2 vẫn chạy (đặt 2 → glow BLAST). L1–L2 thắng đợt 1.
4. Thẻ Win: bấm CLAIM → `CLAIMED`, nút xám, bấm lại không cộng xu. Thắng L5 lần đầu (save level 5) → `+100 CHEST!` + 5/5. Thẻ Lose thiếu xu (`Save.D.coins = 0`):
   nút ghi `+1 TNT (150 coins)` không tràn 264 px (16 pt).
5. BotBench L1–5 1 vòng ngắn: không ảnh hưởng (bench dùng `PlacePlan`, tắt lesson).

## 2026-12-18 ~20:1x PREP: U-62 L7 Mill Chimneys dựng (web) + xuất L07.json (chưa Unity) — `d805251b`
- Phiên PREP trước để dở L7 (g7u.js + levels.js chưa commit) → dựng xong, kiểm web, commit; rồi gộp tag good `cg-good-20261218-194913-47691-22692` (sạch).
  Không gộp ws-unity (ws-unity đang chờ chấm `f788dfe1` U-77b).
- Bố cục (lệch phiếu PA1 như đã ghi 18:3x: ống khói không đổ −z vì mặt khuất): xưởng dệt mái răng cưa M (2 tầng gạch, 2.5, −7.5), ống khói A 42 m trái xưởng đổ **+x** dọc xưởng,
  B 38 m trước-trái đổ +x qua sân, C 34 m phải xưởng đổ **+z** (về camera) lên lán D; lán E sau C. Builder mới `g7uChimney`, `g7uSawMill`; `g7uWing` thêm `P.tw` (màu tường).
  `check.js`: `OCCDBG=1` in tag + toạ độ chân bài học (để đối chiếu id occ45).
- Số web (`check.js` 0 fail): 191 thân / 410 bond / 567 decor; đứng yên 8 s 0 bond; lời giải `sol` 15 TNT (4 A:x+ chân giữa, 4 B:x+ chân giữa, 4 C:z+ góc phải, 3 M:z+ góc trái)
  **95.6 %** đợt 1; spread 10 lượt TB **94.9** min 93.1; 1 TNT 0.4 %; 12 TNT rải sai 13.5 %; far 17.7 (pad 18), farT 17.7 (sát trần 17.7).
  occ45 web: chân lời giải A:77, B:102, C:128, M:3 **đều lộ**; bị che chỉ là chân sau/trong xưởng (sau lán C/D/E) và chân sau ống khói.

### Kế hoạch kiểm lượt Claude (Unity MCP) — L7
1. Compile (không đổi C#). Restart Play (level JSON cache). `App.I.PlayLevel(6)`: 0 lỗi Console; nhìn ống khói tròn (vỏ icyl khớp lõi, dải mối nối), mái răng cưa + bồn nước, lán màu gỗ.
2. **Khung** Phone 1080×1920 ở Plan: ống khói A 42 m (x −11) và lán D (12.25, 5) trong x 0.05–0.95, y 0.10–0.90. Tràn trên → hạ A 42→38, B 38→34, C 34→30 (levels.js `h`), xuất lại.
3. Đứng yên ≥ 8 s: 0 bond gãy (ống khói cao trên 8 chân + lõi hp×8; xưởng `dhp` 2). Gãy → tăng bond qua u70 hoặc `pw` chân.
4. P+B ≥ 10 lượt kiểu đặt–nổ–đặt tiếp (L3+: không cần thắng đợt 1): 10/10 thắng, TB ≥ 90; ghi % từng toà (A, B, C, M, D, E). Nghi ngờ: E (sau C, cuối hàng A) có thể còn đứng
   nếu A đổ ngắn → đợt 2 đặt vào chân E. Unity gạch chắc hơn web (U-53): ống khói không đổ với 4 TNT → `pierTnt` 4→3 hoặc `chp` 8→6.
5. Phê: 3 ống khói ngã dài ~2 s, đè xưởng/lán (TIMBER). Ống khói vỡ vụn tại chỗ thay vì ngã → ghi nhận, giảm `CORE_CH`/hp lõi.
6. Bot U-57 (kho 24, lời giải 15) — ghi TNT dùng; ảnh `mac-shots/u62/L7-{plan,mid,end}.png`; report `reports/research-YYYYMMDD-u62.md` mục L7.
- Tiếp theo (PREP sau): L8 Star Fort, L9, L10 Twin Bridge theo cùng ràng buộc đổ +x/+z.

## 2026-12-18 ~21:1x BUILD (MERGED=7): U-77b sửa FAIL + L7 kiểm Unity
- U-77b FAIL lần 1 (`test-20261218-2010`): bản sửa `51a4308b` của lượt trước đã bị trả về, không có trong wt → sửa lại `ec59bd3d` (`onCharge` theo khối mang TNT, `tutv = TUT_V`).
- L7: bỏ lán E (Unity: ống khói A vỡ vụn trên mái xưởng, không vươn tới E; E đứng 7/9 lượt, TB 87.6). Sau sửa P 10/10 Đ1 TB 97.6, nhiều đợt 5/5 TB 99.6.
- Mẹo đo: Editor bị pause giữa chừng (không lỗi, không rõ ai bật) → driver đứng; đặt `Application.runInBackground = true` và kiểm `EditorApplication.isPaused` mỗi lần poll.
  Screenshot: `ScreenCapture.CaptureScreenshot(<đường tuyệt đối>)` trong Play; `manage_camera` chỉ ghi trong project (dùng `Temp/`). Ảnh 1080×1920 ~2.5 MB → `sips -Z 960`.
- Tiếp theo (PREP): L8 Star Fort, L9, L10 Twin Bridge (ràng buộc đổ +x/+z); bài học L7: toà phụ phải nằm trên đường sập chắc chắn của Unity (ống khói vỡ ở chân, đổ ngắn hơn web).

## 2026-12-18 ~21:4x PREP: U-62 L8 Star Fort dựng (web) + xuất L08.json (chưa Unity) — `6da56165`
- Phiên PREP trước để dở L8 (g7u.js `g7uFortTower`/`g7uFortWall` + levels.js U8 chưa commit) → kiểm web, commit; rồi gộp tag good `cg-good-20261218-204231-47691-4104` (sạch).
  Không gộp ws-unity (đang chờ chấm `9457d52e`).
- Bố cục (lệch phiếu U8 PA a như ràng buộc 18:3x: tháp góc không đổ vào trong / không xoay 20° vì mặt khuất): hàng sau A (−10, −8) – keep T 45 m (2, −8) – B (10.5, −8);
  hàng trước C (−10, 7), D (11, 5); tường trái L (dọc z), tường trước F (dọc x); không tường sau. Tháp tròn 22 m (lõi `g7uChCore` 2×2 × 3 đoạn), keep lõi `g7uBkCore` 3×3 × 6 đoạn.
- Số web (`check.js` 0 fail): 277 thân / 658 bond / 441 decor; đứng yên 8 s 0 bond (drift 0.006); `sol` 20 TNT (4 mỗi chân giữa tầng 0: A z+, C x+, B z+, T x+, D z+)
  **90.4 %** đợt 1, mọi toà ~100 % đổ (phần thiếu là đống gạch nằm > 1.5 m tính nửa + đống keep 5.5 m); spread 10 lượt TB **90.5** min 88.2; 1 TNT 0.3 %; 5 TNT rải tường 2.4 %;
  far 17.6 (pad 18), farT 16.7. occ45 web: chân lời giải A:81, C:142, B:112, T:7, D:174 **đều lộ** (che: chân sau/trong). Thử lõi hẹp (tháp tròn cols 3, keep cols 4): không hơn (90.1/90.9) → giữ.
- Kho 22, lời giải 20: màn Hard đầu tiên, ít dư. Web TB ~90 sát ngưỡng TB ≥ 90.

### Kế hoạch kiểm lượt Claude (Unity MCP) — L8
1. Compile (không đổi C#). Restart Play (level JSON cache). `App.I.PlayLevel(7)`: 0 lỗi Console; nhìn tháp tròn (vỏ icyl khớp lõi, khe bắn tên, mái nón 2 lớp, cờ), keep vuông (tấm tường + khe), tường thành có răng cưa.
2. **Khung** Phone 1080×1920 ở Plan: keep 45 m + cờ (~54 m) và D (11, 5) trong x 0.05–0.95, y 0.10–0.90. Tràn trên → hạ keep `h` 45→38 / `ns` 6→5 (levels.js part T), xuất lại.
3. Đứng yên ≥ 8 s: 0 bond gãy (keep cao, lõi 3×3 hp×8). Gãy → `pw` / bond qua `u70`.
4. P+B ≥ 10 lượt kiểu đặt–nổ–đặt tiếp: 10/10 thắng, TB ≥ 90; ghi % từng toà. Rủi ro TB < 90 (web 90.5): đống gạch dày nằm cao tính nửa. Đòn bẩy: `chp` 8→6 (lõi vỡ vụn hơn khi đập),
   hoặc kho 22→24 để còn bom đợt 2 nếu đợt 1 < 85. Unity gạch chắc hơn web (U-53): tháp không đổ với 4 TNT → `pierTnt` 4→3.
5. Phê: 4 tháp + keep ngã dây chuyền đè tường; keep 45 m ngã ~2–3 s. Màn Hard đầu: U-23 (offer booster trước Hard) chưa làm — chỉ ghi, không thêm.
6. Ảnh `mac-shots/u62/L8-{plan,mid,end}.png`; report `reports/research-YYYYMMDD-u62.md` mục L8. Tiếp: L9, L10 Twin Bridge (PREP sau).

## 2026-12-18 ~21:5x BUILD (MERGED=3): L8 kiểm Unity — đạt, không sửa
- P 10/10 Đ1 TB 97.5; nhiều đợt (chạm `Game.Tap`) 6/6 TB 98.1; 0 bond; khung x .149–.883 y .158–.867.
- Bài học bot: "4 khối thấp nhất của toà" chọn trúng tấm tường `bkw` (hp 40, mặt khuất) → keep không đổ dù 10 TNT. Đo kiểu người chơi nên chạm màn hình
  (`cam.WorldToScreenPoint` tâm chân tầng trệt toà, 4 lần cách 0.5 s, ±30 px) thay vì Place vào khối thấp nhất.
- Editor: `Screen.width` trong callback update trả cửa sổ editor (3420×1868); ảnh `CaptureScreenshot` vẫn 1080×1920. Game time ≈ 1/3 thật khi 20 TNT nổ.
- Tiếp (PREP): L9, L10 Twin Bridge; keep L8 lề kho mỏng — chờ tester.

## 2026-12-18 ~22:3x PREP: U-62 L9 Wedge Tower dựng (web) + xuất L09.json (chưa Unity) — `6516ff3f`
- STATE (ws-unity): `commit_awaiting_verdict: 6c849710` (L8 build của mình) → KHÔNG gộp ws-unity; gộp tag good `cg-good-20261218-211628-30131-599`
  (xung đột notes-claude.md: giữ cả hai mục, `6ac45fd6`). /tmp/cbwt/game.html dựng lại (build-main.js, Pillow qua /tmp/cbwt/bin).
- **Lệch phiếu U9 (ràng buộc đổ +x/+z):** phiếu đặt P1/P2 SAU toà (đầu toà bị Ball đập ra sau đè lên) = mặt khuất, và mặt bằng tam giác nhọn không đổ theo trục.
  Làm: W = tam giác VUÔNG, góc vuông (mũi bo tròn) hướng camera → 2 mặt lộ là mặt trục x+ / z+, cạnh huyền ở sau. Nhà A (spec P1) bên phải W (6.5, −3.5),
  nhà B (P2) trước-trái (−7.5, 9). 4 TNT trụ giữa mặt x+ → W đổ +x đè A; 4 TNT trụ giữa mặt z+ → đổ +z đè B. Nhà còn lại cần 2–3 TNT (weak-tip n1, pierTnt 2).
- Builder `g7uWedge` (g7u.js): bệ vuông 11.6 m (boxSt 3×3 trụ gạch, 16 ô sàn cứng ×4) — **bệ tam giác đã thử: trụ xa duy nhất thành bản lề điểm, toà xoay chéo
  (đỉnh ra sau-phải, chân đá về trước đè B)**; thân = ô lõi ẩn bậc thang (10 ô 2.9 m, i+j ≤ 3) × 6 đoạn 5 m `g7uWgCore` (gạch × 0.15: nặng hơn làm trụ bệ gãy khi đứng yên);
  đầu toà 2 đoạn 4.5 m `g7uWgHead` (× 0.30) **nhóm bond riêng (bg 142), nằm rời** trên thân (cho Ball); decor: tường gạch 2 mặt, cửa sổ khung kem 2 hàng/đoạn,
  gờ kem, mũi trụ tròn, cạnh huyền tấm xoay 45°, cornice, mái vòm xanh + cờ. Cao 45 m (+vòm/cờ ~50 m).
- Số web (`check.js` 0 fail): 159 thân / 325 bond / 700 decor; đứng yên 8 s 0 bond (drift 0.028); `sol` 7 TNT (4 W:x+ giữa, 3 B:z+ góc phải) **94.2 %** đợt 1;
  spread 10 lượt TB **92.9** min 90.9; 1 TNT 0.8 %; rải 12 TNT lên tường 11.5 %; W đổ +z (4 W:z+ giữa) + 3 A:z+ trái 92.8 %; W chỉ đổ +x: A 95 % đổ, B đứng.
  far 17.8 (pad 18), farT 16.6. occ45 web 10/12: bị che chỉ trụ góc trái-trước mặt z+ (sau B) và trụ sau mặt x+ (sau A); trụ lời giải lộ.
- Rủi ro: lời giải chỉ 7/20 TNT (TNT dùng ~35 %, dải R/N 65–80 %); phiếu ghi kho 20 → giữ, bot U-57 đo rồi mới hạ. Ball KHÔNG đo được trên web.

### Kế hoạch kiểm lượt Claude (Unity MCP) — L9
1. Compile (không đổi C#). Restart Play (level JSON cache). `App.I.PlayLevel(8)`: 0 lỗi Console; thẻ UNLOCKED Wrecking Ball hiện (intro at 9) → CLAIM; nhìn toà:
   mặt tam giác khớp (tấm cạnh huyền xoay đúng 45°, không lệch ra ngoài), mũi trụ tròn, vòm xanh ở mũi, bệ vuông có lan can sân thượng phía sau.
2. **Khung** Phone 1080×1920 ở Plan: vòm + cờ (~50 m) và B (−11, 12) trong x 0.05–0.95, y 0.10–0.90. Tràn trên → `ns` 6→5 (levels.js part W), xuất lại.
3. Đứng yên ≥ 8 s: 0 bond gãy; **đầu toà rời** không trượt (PhysX). Trượt → gộp đầu vào bg0 (bỏ `bgSet(n1, bg0 + 1)`) và ghi lại.
4. P+B ≥ 10 lượt (sol 7 TNT): 10/10 thắng, TB ≥ 90; ghi % từng toà. Unity gạch chắc hơn web (U-53): W không đổ với 4 TNT → `pierTnt` 4→3; A không gãy khi W đè → A/B `pierTnt` 2→1.
   Thân nhẹ (× 0.15) — nếu Unity W vỡ tại chỗ / không tới A: tăng `CORE_WG` 0.15→0.2 (kiểm lại đứng yên).
5. Kiểu người chơi nhiều đợt (đặt – BLAST – đặt tiếp) ≥ 5 lượt: thắng 100 %. **Ball** (phiếu §7 cổng 6): CLAIM ×N, bấm Ball, chạm 2 lần vào đầu toà (tầng 38–45 m):
   đầu toà tách, rơi sau toà trong bãi; ghi % sau Ball, rồi TNT thêm → thắng. Ball chỉ quét thấp (không tới 38 m) → ghi, đề xuất hạ đầu (phiếu §8), không sửa code Ball (C#: Game.Ball, pivot 13 m).
6. Bot U-57 (kho 20, sol 7): ghi TNT dùng; nếu < 65 % → đề xuất hạ kho 20→14 (≥ 15 theo luật bom nhiều: giữ 15). Ảnh `mac-shots/u62/L9-{plan,mid,end,ball}.png`; report mục L9.
- Tiếp theo (PREP sau): L10 Twin Bridge (ra mắt nhiều đợt nổ) theo cùng ràng buộc, rồi lô L6–10 xong → `U-77-L6-10` (Gemini UX).

## 2026-12-18 ~23:1x BUILD (MERGED=4): L9 kiểm Unity — đạt, không sửa
- Thẻ Ball UNLOCKED hiện lần đầu; khung x .182–.822 y .199–.816; đứng yên 0/325 bond. P+B 10/10 TB 98.45 (8/10 đợt 1); chạm 4 TNT vào mũi W 6/6 đợt 1 TB 99.65; Ball 1 cú → 99.7 %.
- Cú Ball thứ hai không nhận khi `phase = Booster` (Tap chỉ nhận ở Plan) — hành vi sẵn có, ghi lại.
- Màn quá dễ so với kho 20 (4 TNT thắng) — để U-74/U-80. Tiếp (PREP): L10 Twin Bridge (ra mắt nhiều đợt nổ), rồi lô L6–10 → `U-77-L6-10`.

## 2026-12-18 ~23:3x PREP: U-62 L10 Twin Bridge dựng (web) + xuất L10.json (chưa Unity) — `99f76614`
- Phiên PREP trước để dở L10 (g7u.js `g7uTwinTower`/`g7uSkyBridge`/`g7uMarket`, levels.js U10, check.js/spread.js đọc `L.solW`) → chỉnh, kiểm web, commit;
  rồi gộp tag good `cg-good-20261218-225134-50748-1419` (sạch). Không gộp ws-unity (đang chờ chấm `9f9d955f` L9).
- Bố cục: chợ vòm gạch 2 nửa M (−5.6, 4.5) / N (7.6, 4.5), 13 × 7 m, cao 14 m (2 tầng vòm + mái gỗ nặng `ROOF_MK` 0.8), che chân 2 tháp gạch
  T (−7, −7) / U (7, −9) (cornice 37 m, chóp ~45 m), cầu kính-gỗ B ở 28–32 m cùng nhóm bond 151 với 2 tháp. 26 TNT, waves 3.
- **Lệch phiếu U10:** phiếu cho 2 tháp đổ vào nhau (T2 mặt −x: khuất). Web: T +x vào U → đống gạch cao 9 m, đợt 2 ~88 %; **cả 2 tháp +z** (qua đống chợ, cầu gãy giữa)
  ~96 % → `sol` đợt 2 = 4 TNT `T:z+` giữa + 4 `U:z+` giữa. T +x vẫn thắng (cách khác của người chơi).
- Chỉnh khối lượng: `CORE_TW` 0.16 → **0.07** (chợ ~60 % khối lượng → đợt 1 từ 28.6 lên 36.9 %, phiếu cổng 2 cần ≥ 35). Thử `ROOF_MK` 1.4/2.0 (chợ nặng hơn): chợ đổ ngược đè T ngay đợt 1 / đợt 2 tụt → bỏ.
- Số web (`check.js` 0 fail): 306 thân / 788 bond / 1304 decor; đứng yên 8 s 0 bond (drift 0.002); đợt 1 (8 TNT góc trái trước M, N) **36.9 %**, đợt 2 **95.9 %**;
  1 đợt dồn 20 TNT (chợ + `U:x+` lộ cuối chợ) **39 %** (< 85 ✓ cổng 3); rải tường 48.6 %; 1 TNT 0.5 %; far 17.6 (pad 18), farT 17.0.
  spread 10 lượt (2 đợt) TB **93.5** min 85.4 (2 lượt ~85: còn 10 TNT cho đợt 3). occ45 web: 38/68 chân bị che — chủ ý (chân tháp sau chợ ở Plan, phiếu §4).
- Exporter in "web plan 16 TNT 93.1 % đợt 1": `sol` đặt cả 2 đợt một lần (P của Unity cũng vậy) — chỉ tham chiếu, chân tháp bị chợ che với người chơi.

### Kế hoạch kiểm lượt Claude (Unity MCP) — L10
1. Compile (không đổi C#). Restart Play (level JSON cache). `App.I.PlayLevel(9)`: 0 lỗi Console; nhìn tháp (tường gạch, cửa sổ kem 2 hàng/đoạn, chóp slate 4 mái + cửa mái, chóp nhọn),
   cầu kính (song gỗ, mái slate), chợ (vòm tròn, mái hiên sọc đỏ-trắng ở mặt z+, mái gỗ hai dốc).
2. **Khung** Phone 1080×1920 ở Plan: chóp tháp (~45 m) và góc chợ N (14.1, 8) trong x 0.05–0.95, y 0.10–0.90. Tràn trên → `hc` 37→33 (part T/U), xuất lại.
3. Đứng yên ≥ 8 s: 0 bond gãy (cầu nối 2 lõi nhẹ, mái chợ nặng). Gãy ở chợ → `dhp` M/N 2→3; ở cầu → kiểm nhóm bond 151.
4. **Đo kiểu người chơi nhiều đợt** (luật L3+): đợt 1 chạm 4 TNT góc trái trước M + 4 góc trái trước N, BLAST; đợt 2 chạm 4 chân giữa mặt trước T + 4 U, BLAST; còn thiếu → đợt 3.
   ≥ 10 lượt: **10/10 thắng, TB ≥ 90**; ghi % sau đợt 1 (phiếu ≥ 35, có sập lớn) và từng toà. Unity gạch chắc hơn web (U-53): tháp không đổ với 4 TNT → `pierTnt` T/U 4→3.
   Tháp lõi nhẹ (×0.07): nếu Unity tháp vỡ vụn tại chỗ thay vì ngã → `CORE_TW` 0.07→0.10 (đợt 1 tụt ~31 %: chấp nhận) hoặc `shove` 6→8.
5. **Cổng 3** (không thắng 1 đợt): đặt hết 26 TNT đợt 1 vào thứ thấy được ở Plan (chợ + `U:x+` lộ cuối chợ) → < 85. Chạm được chân tháp qua khe vòm chợ (R9 22 pt) → ghi; phiếu §8: thu khe / chợ cao 16 m.
6. Thẻ "Blast again!" hiện sau đợt 1 lần đầu ở L10 (phiếu cổng 6, logic có sẵn): xác nhận, không sửa code nếu không hiện — ghi lại.
7. Phê: chợ đổ về camera, rồi 2 tháp 45 m ngã cùng hướng, cầu gãy giữa. Ảnh `mac-shots/u62/L10-{plan,w1,w2,end}.png`; report mục L10.
- Tiếp theo: lô L6–10 xong → `U-77-L6-10` (Gemini UX) theo QUEUE.

## 2026-12-18 ~23:5x PREP: U-82 economy theo U-80 (code, chưa compile) — `39c9a569`
- Gộp tag good mới `cg-good-20261218-231133-50748-30212` (Gemini PASS L9): xung đột chỉ ở notes-claude.md, giữ cả 2 mục. L10 (`99f76614`) vẫn chờ Unity (kế hoạch ở mục L10 trên).
- U-74 ở PREP: phần L6–10 đã làm cùng U-62 (gạch L6–10, kho ≥ 15 đi ngang, L10 2 chặng); phần tab "Kế hoạch 100 màn" cần Lead (máy relay không ghi Sheet) → bỏ qua, làm U-82.
- Đổi (`Economy.cs`, `Game.cs`, `Overlays.cs` phần logic, `Screens.cs` phần logic, `Sim.cs`):
  - `Economy.WinCoins` 20 / Hard 50 / Boss 100 (bỏ Coin Bonus). `ChestCoins` 100, `DailyCoins` 100 (Home DAILY + thẻ Shop "+100 Coins every day").
  - `Game.Win`: bỏ `tntBonus`; `Overlays.Cleared` bỏ tham số `tntBonus` và ô "TNT BONUS" (còn 1 ô CLEAR — Gemini chỉnh bố cục nếu cần); CLAIM ×2 = +win pay, không nhân rương (như cũ).
  - Cứu: `RescueCost` 900, `RescueTnt(levelN)` = 3 từ L3, 1 ở L1–2; nút thẻ Lose ghi "+3 TNT"/"+1 TNT", toast "+N TNT!".
  - Booster ×3: Ball 900, Net 750, Sky 900 (Shop + thẻ mua trong màn dùng `packCost`). Bundle 1450, +2 mỗi booster **đã mở**; chưa mở loại nào → nút mờ, "Unlocks at Level 9"; không còn mở sớm Net/Sky qua bundle.
  - Gỡ Upgrades: xoá `UpgDef`/`Economy.Upgrades`/`Level`/`SetLevel`/`Effect`/`PowD/P/R`; `SlowDur` = 0.8 cố định; `stock = L.tnt`; `Sim.Blast` dùng `L.tntDmg/Imp/Radius` gốc. `Save.Upg` giữ trong SaveData chỉ để save cũ đọc được (không ai đọc nữa).
  - `Iap` (mới, chỉ cấu hình, IAP_READY vẫn false): 6 gói xu $1.99=1000 … $99.99=100000, Starter $2.99 (L10+, 48h, 1500 + 2 mỗi booster đã mở), Fail Offer $4.99 (+3 TNT, 1500, 1 Ball), No Ads $7.99.
- Chưa sửa (ngoài phạm vi, ghi cho Lead): mua gói ×3 lẻ ở Shop vẫn đặt `bseen=1` → mua Net/Sky trước L19/L31 là mở sớm (có từ trước). Bundle 1450 khi chỉ mở Ball (+2 Ball) đắt hơn gói Ball ×3 900 — đúng chữ Khai ("chỉ loại đã mở"), có thể cần Khai xem.

### Kế hoạch kiểm lượt Claude (Unity MCP) — U-82
1. Compile: 0 lỗi/0 warning (đổi chữ ký `Overlays.Cleared` — chỉ Game.cs và Stamp gọi; Editor BotBench/RuleBench vẫn dùng `Save.D.upg.power`, vẫn compile).
2. Save sạch (Settings Restart hoặc xoá PlayerPrefs key `blastRush.save.v2` sau khi chép lưu bản gốc, cuối lượt trả lại): L1 thắng → xu +20, thẻ Win chỉ ô CLEAR +20, CLAIM +20 → tổng +40, nút CLAIMED. Thắng L5 lần đầu → +20 +100 rương. Chơi lại L1 → +20, rương không đổi.
3. Lose gần (≤ 15 điểm dưới target) ở L1 và L3 với xu ≥ 900: nút "+1 TNT" / "+3 TNT" giá 900; bấm → xu −900, HUD TNT +1/+3. Xu < 900: nút mờ ghi "+N TNT (900 coins)".
4. Shop: DAILY +100 (Home và Shop); Ball/Net/Sky ×3 giá 900/750/900; Bundle 1450: save level < 9 → mờ, "Unlocks at Level 9", bấm không trừ xu; có Ball → +2 Ball, Net/Sky không mở.
5. Save cũ có `upg.power=8, charge=2`: vào L1 → TNT = L.tnt (không +2); P+B L1–5 vẫn thắng đợt 1 (vật lý như BotBench vì bench đã tắt power). Ảnh thẻ Win/Lose/Shop `mac-shots/u82/`.

## 2026-12-19 ~00:2x BUILD (MERGED=6): L10 sửa + kiểm Unity, U-82 kiểm Unity
- L10 bản xuất cũ: Unity đợt 1 2.7 % (chân góc chợ gạch không chết với 4 TNT). Thử hp/bond M/N lúc chạy rồi sửa nguồn: M/N `pierTnt` 3, T/U `pierTnt` 3 (`4217fa75`). Chợ `pierTnt` 2 làm web dồn 1 đợt thắng 96 % → bỏ.
  Sau sửa 10/10 thắng TB 92.3 (8/10 đợt 2). Đống chợ che chân T → đợt 2 chỉ chạm được U; 2/10 lượt T đứng. Nếu bên chấm chê: lùi T ra sau 1–2 m.
- Driver người chơi: đợt 2+ dò điểm thấp nhất nhìn thấy trên mặt toà (từ điểm `sol` lên 6 m, `PickAt` qua reflection, nhận khi trúng khối cùng `bid`), không chạm mù vào gạch vụn.
  Khi chạy driver mới phải thoát Play (driver cũ chỉ tự gỡ khi `!isPlaying`), không chồng 2 driver.
- U-82 11/11 ✓ (report `research-20261219-u82.md`). Save: chép PlayerPrefs `blastRush.save.v2` ra `/tmp`, cuối lượt ghi lại sau khi thoát Play (vào Play làm `sess` +1).

## 2026-12-19 PREP: U-83 lô L11–15 — phiếu 5 màn (không code)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag cg-good-20261218-231133-50748-30212` đã gộp (Already up to date). wt còn chờ build: L10 (`99f76614`, kế hoạch mục L10) + U-82 (`39c9a569`, kế hoạch mục U-82).
- U-74 bỏ qua như lần trước (phần còn lại là tab Sheet, cần Lead). Việc ready kế: U-83 → viết phiếu `unity/levels-gd/U11..U15/1-GD-SPEC.md` + bảng README, mở **U-88 (gemini)** vẽ 3 PA.
- Bậc theo U-66 cột City Blast: L11 Nghỉ (insight 5: ngắn, ≥ 70 % đợt 1), L12–13 N, **L14 Khó**, **L15 Dạy toà xanh** (intro `keep` at 15 có sẵn). Kho 22/24/24/26/24.
- Landmark: #1 tháp đồng hồ (L11), #5 chùa nhiều tầng mái (L12), #2 Art Deco bậc thang (L13, domino 3 toà), #10 nhà hát vòm (L14); L15 cao tầng có kiến trúc (trạm cứu hoả + tháp phơi vòi) vì #6/#8 cần bê tông (L21).
- Mọi bố cục theo ràng buộc L6–10: đổ theo trục trội, chỉ mặt x+/z+ lộ, đích gần (Unity gạch đổ ngắn). L15: z+ → trường xanh (OOPS, bài sai dễ thấy), x+ → nhà xe (đúng).
- `gate0.py all` giờ 10/15 (U11–U15 thiếu ảnh tới khi U-88 xong) — bình thường; cổng dựng từng màn chạy `gate0.py U<n>`.
- Lượt build Claude tới: không có gì để kiểm trong Unity cho phần này (chỉ tài liệu). Kiểm L10 + U-82 theo 2 kế hoạch trên.

## 2026-12-19 PREP (2): U-23a popup chọn booster trước màn Hard/Boss (code, chưa compile)
- Gộp `cg-good-20261219-002515-50748-7214` (xung đột QUEUE/notes: giữ bản tag cho U-82/U-85/U-87, giữ phiếu U-83 của wt). U-15 hoá ra đã xong (`c506936`) → QUEUE ghi done.
- U-74 bỏ qua (tab Sheet, cần Lead), U-83 chờ Gemini U-88 → việc ready kế: **U-23**, Lead tách: U-23a (popup, làm), U-23b (bắt buộc dùng lần đầu sau thẻ Unlocked, ready).
  Booster Pocket bỏ (Upgrades gỡ ở U-82); spotlight New: đã có; hộp xác nhận web chỉ cho `tnt1` → không port.
- Nguồn web: `city-blast/release/index-hard5-release.html` `bstWants`/`bstPlay` (~18870) + `main/prelevel.js` (~24300).
- Đổi:
  - `Overlays.PreLevel(levelN, boss, onPlay(List<string>), onClose)` (+ `using System.Collections.Generic`, class `PreHandBob`): thẻ ruy băng tím
    "HARD LEVEL N"/"BOSS LEVEL N", "Pick Your Boosters", 3 ô tròn Ball/Net/Sky (số đang có; 0 → "+" mở GetMore; khoá → ic-lock + "Lv.9/19/31";
    chọn → nền vàng + dấu check), nút PLAY `btn-hard`/`btn-boss`, ✕. Tay dạy (ic-hand nhún) trên booster đầu tiên đã mở + có hàng + chưa dạy
    (`Save.D.Intro("pre_<k>").f`), tắt khi chạm bất kỳ ô / PLAY / ✕. Phần nhìn chỉ là khung logic → Gemini làm đẹp sau (ghi U-23 visual).
  - `App`: `failN` theo màn trong phiên, `NoteResult(idx, won)` (thua +1, thắng về 0); `PreWants`: chỉ Hard/Boss, lượt đầu và từ khi đã thua ≥ 2
    (không hiện ở lượt ngay sau thua lần 1). `PlayRun` hiện popup TRƯỚC `EndLevel`/`HideAll`: ✕ → `busy=false`, ở lại màn hình đang có.
    `PlayLevel(idx, retry, noPick=false)`: Pause > Restart, phím r/j, BotBench, RuleBench truyền `noPick=true` (web restart = startLevel, không popup).
  - `Game`: `netOn` tách khỏi `armed` (Ball + Net cùng bật được); `paid` (tín dụng đã trả lúc vào màn) + `Have`/`Spend`; `PrePaid(picks)`:
    trừ 1 mỗi booster chọn (Net không trừ nếu màn không có toà xanh), Ball → armed wreck 2 cú, Net → netOn, Sky → armed sky nếu không chọn Ball.
    `Win`/`Lose` gọi `App.I.NoteResult`. Chip đổi booster tắt sáng chip cũ.
- Kế hoạch kiểm lượt build (Unity MCP):
  1. Compile 0 lỗi / 0 warning mới; Console sạch.
  2. Save level 7 (L8 = Hard đầu), Home PLAY → popup "HARD LEVEL 8", 3 ô khoá Lv.9/19/31, chạm ô khoá → toast; ✕ → còn ở Home, không vào màn;
     PLAY → vào L8 bình thường, không trừ gì. Map node 8 và thẻ Win L7 NEXT cũng hiện popup.
  3. L8 thua 1 lần → Try again: KHÔNG popup; thua lần 2 → Try again: CÓ popup; thắng → lần sau lại có (failN về 0). Pause > Restart: không popup.
  4. Save level 17, Ball 3, Net 0 (L18 Hard): popup có tay trên ô Ball; chạm Ball → chọn (vàng + check), tay tắt và không hiện lại lần sau;
     ô Net (nếu đã mở) số 0 → "+" mở GetMore. PLAY → Ball còn 2, chip Ball sáng, toast "Tap to swing", chạm toà → vung 2 cú, KHÔNG trừ thêm (còn 2).
  5. Chọn Ball + Sky: sau 2 cú Ball, chip Sky bấm được dù kho Sky = 0 (dùng tín dụng), xong kho vẫn như sau lúc vào màn. Net chọn ở màn không có toà xanh → không trừ.
  6. BotBench L1–5 không đổi (benches noPick); L8 qua BotBench không kẹt popup. Lưu/khôi phục save `blastRush.save.v2` như U-82.
- Tester (Gemini) đi từ Home ở màn Hard sẽ gặp popup: bấm PLAY, hoặc gọi `App.I.PlayLevel(idx, true, true)` để bỏ qua.

## 2026-12-19 01:2x BUILD (MERGED=3): U-23a kiểm Unity
- Compile sạch. Popup bản PREP: PLAY đè hàng ô (row top -158 + cao 104 chồng playWrap bottom +52 + cao 70 trong thẻ 330) → `-122` / `+30` (`03083a66`).
- Kế hoạch kiểm 1–6 qua hết (handoff 19/12 01:2x), riêng BotBench L1–5 không chạy lại (benches chỉ thêm `noPick`, L1–5 không Hard).
- Bẫy: gọi `PlayLevel` cùng khung với ✕ bị bỏ qua (busy còn bật tới khung sau) — đúng thiết kế, khi viết driver phải chờ 1 khung.
- Phần nhìn popup → U-23v (Gemini) sau PASS.
## 2026-12-19 PREP (3): U-23b bắt buộc dùng booster lần đầu (code, chưa compile)
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-002515-50748-7214`: Already up to date. Test `test-20261219-0030` PASS (L10 + U-82).
- Việc ready kế: U-74 (Sheet, cần Lead) bỏ qua; U-83 chờ Gemini U-88 → **U-23b**.
- Nguồn web: `release/index-hard5-release.html` intro.js `inForcedWait` / `inTarget` / dim click (~22608–22680).
- Đổi (`Game.cs`, `455d53d6`):
  - `Begin`: `forceKey` = booster có `unlockAt == idx+1`, đã mở, `Intro(k).c == 1 && f == 0` (thẻ Unlocked đã CLAIM, chưa dùng). QuietGrants đặt f=1 nên người chơi đã qua màn không bị ép.
  - `ForcedUse` (mỗi frame ở Plan): chờ 0.6 s (không có tutor khác, không đang armed) → `Tutor.Make("", dim)` radius 30, đích = tâm chip HUD
    (`ChipScreen`), thêm lớp `TapCatch` trong suốt phủ toàn màn (nuốt TNT/drag/BLAST/pause/chip khác). `HandleInput` khi `forcing`: bỏ pinch/wheel/drag (phím bench vẫn chạy).
  - Chạm trong (30+6) pt quanh chip → `EndTutor`, `Chip(k)` (Ball: armed, "Tap to swing"), lưu `f=1`. Chạm ngoài → `forceBlocked++`, không gì xảy ra.
  - Không có chip / hết lượt trong 4 s → bỏ qua và lưu f=1 (không nhốt người chơi). Thoát màn / BLAST bằng phím trước khi chạm → không lưu, lần sau trên màn đó hiện lại.
  - `PlacePlan` (P bench) xoá `forceKey`.
- Kế hoạch kiểm lượt build (Unity MCP):
  1. Compile 0 lỗi / 0 warning mới (lớp `TapCatch` nằm trong Game.cs, chỉ AddComponent lúc chạy nên không cần file riêng); Console sạch.
  2. Lưu save `blastRush.save.v2` ra /tmp. Save level 8 (chưa mở Ball, không intro `wreck`), Home PLAY L9 → thẻ "Wrecking Ball Unlocked" → CLAIM ×2 → vào màn:
     sau camera mở + 0.6 s: màn tối, lỗ sáng + vòng + tay trên chip Ball. Chạm toà / BLAST / Pause / kéo camera: không gì xảy ra (`game.forceBlocked` tăng).
     Chạm chip Ball: tối tắt, toast "Tap to swing", chip sáng; chạm toà → vung 2 cú; Ball còn 1 (2 − 1). `Save.D.Intro("wreck").f == 1`.
  3. Thoát Home trước khi chạm chip (Pause không bấm được → dùng `App.I.GoHome(0)` qua MCP) → vào lại L9: không thẻ, ép lại. Sau khi dùng: vào lại L9 không ép.
  4. Save level 18 có Ball: L19 thẻ Net → ép trên chip Net (chip Ball bên dưới không nhận chạm); chạm Net → toast Safety Net, netOn.
  5. Save đã qua L9 (QuietGrants) → không ép. BotBench / P bench L9 không kẹt. Chụp ảnh lỗ sáng ở 1080×1920 xem tay/vòng không bị cắt mép phải (chip sát mép, rX −10).
  6. Trả save gốc.
- Rủi ro: tay của `Tutor` đặt lệch trái-dưới đích, chip ở mép phải dưới → nếu tay bị che/cắt, Gemini chỉnh phần nhìn (không đổi logic).

## 2026-12-19 PREP (4): U-61a TNT to + 3-2-1 + huy hiệu FF (code, chưa compile) — `cdc91294`
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-002515-50748-7214`: Already up to date.
- Việc ready kế: U-74 (Sheet, cần Lead) bỏ qua; U-83 chờ Gemini U-88; U-23a/b đã code → **U-61a** (Khai chốt 18/12).
- Đối chiếu web `release/index-hard5-release.html`:
  - TNT: `chargeGeoOf` std (5 thỏi r 0.105 dài 0.62) ×1.2, sprite figma 1.5× diện tích → ~0.9 × 1.2 m; `chargeFace`: tối thiểu 34 px (×≤ 2.2). Unity cũ ~0.5 × 0.7 m.
  - `#count` (`jCount`, uilayout HUD): số 3-2-1 ở rãnh trái dưới nút pause, ≤ 52 px, punch 1.3→1 trong 120 ms (tắt khi reduce motion).
  - `#ff`: viên thuốc nâu 75 % + icon tua nhanh, bên phải, khi `fastForward()`.
  - `#undo`, `#chX`: **ẩn** trong bản phát hành (`html.t2 body #undo,html.t2 body #chX{display:none!important}`, ~23963; `html.ui2 body #undo` ~23663) → không port (NONEW). `#blastN` cũng ẩn.
  - (Ghi lại, không làm) web có auto-fuse khi đặt hết TNT (`startCountdown(true)` trong `placeCharge`); Unity không có. Không thuộc U-61a.
- Đổi:
  - `Game.cs`: `CreateTntBundle(out art, out tip)` — các phần nằm dưới con `art` (scale `TNT_K = 2`); root vẫn là điểm gắn (tâm nổ, vòng bán kính, bench KHÔNG đổi).
    `FitArt` mỗi frame: tối thiểu 34 css px (×≤ 2.2), đẩy `art` ra theo pháp tuyến `TNT_BACK·k − 0.18` để lưng bó nằm trên mặt toà. `FuseAt` = đỉnh nắp ngòi (tia lửa sống + lúc đếm).
    `Fire`: `Hud.CountDigit(3,2,1)` theo 3 tick 150 ms, rồi `CountDigit(0)` (không thêm khe 50 ms của web để giữ nhịp bench). `ffOn` → `Hud.FastBadge(true)`, `WaveEnd` → false.
  - `Hud.cs` (file chung, phần logic + khung nhìn tối thiểu cho Gemini làm đẹp): `countT` (Txt 50, trắng viền `C.Ink` 4, neo (36, −66) trong `band`), `ffR` (`ui-pill-dark-trans` 52×30 + 2 `ui-ic-white-playtri`, trên ray booster bên phải).
- Kế hoạch kiểm lượt build (Unity MCP, Game view Phone 1080×1920):
  1. Compile 0 lỗi / 0 warning mới; Console sạch.
  2. L1–L5 P+B (BotBench hoặc P rồi B) — % không đổi so với lần good trước (điểm nổ không đổi; chỉ phần nhìn).
  3. Ảnh Plan L1, L2, L3 sau khi đặt 2–3 TNT: bó TNT đọc rõ ở 393 px, không chìm vào cột, không lơ lửng quá xa mặt (lưng bó sát mặt). Đo cỡ trên màn: cạnh lớn ≥ 34 css px (≥ 77 px ở 1080).
     Cột mảnh (L1/L2): bó to 2× có che chân bên cạnh không — nếu che thì hạ `TNT_K` 1.6–1.8.
  4. Bấm BLAST: số 3 → 2 → 1 hiện dưới nút pause, mỗi số nảy; hết đếm thì số tắt; không đè thanh %, không đè tip L1–2. Chụp 1 khung.
  5. Thắng một màn (L1): sau dấu CLEARED, huy hiệu `>>` hiện bên phải trên ray booster trong lúc tua 3×, tắt khi hiện thẻ Win. Thua → không có huy hiệu ở đợt sau.
  6. Reduce motion bật: số không nảy (vẫn hiện).
  7. Double-tap TNT ở L1 (bài học) vẫn nổ; chạm cột kế bên vẫn đặt quả 2 (U-77b) — TNT không có collider nên không đổi cách chạm.

## 2026-12-19 02:1x BUILD (MERGED=4): U-23b + U-61a kiểm Unity — không phải sửa code
- Compile sạch (chỉ cảnh báo UAL cũ của `McpWatchdog.cs`); Console Play 0 error / 0 warning. Save gốc sao lưu `/tmp/cb-save-backup-0210.json`, trả lại đúng từng byte (gán `Save.D` từ JSON, KHÔNG gọi `Save.Load` vì nó tăng `shop.sess`).
- U-23b: L9 (level 8, chưa mở Ball) → thẻ Unlocked → CLAIM → Plan + ~0.4–0.6 s: tối, lỗ + tay trên chip Ball (`L9-forced.png`). Chạm qua lớp `swallow` ở BLAST / pause / giữa màn: `forceBlocked = 3`, TNT vẫn 20, không pause.
  Chạm chip: `armed = wreck`, 2 cú, `f = 1`; 2 cú vung chỉ trừ 1 Ball (2 → 1). GoHome trước khi chạm → `f` vẫn 0, vào lại: không thẻ, ép lại; `f = 1` → vào lại 8 s không ép. L19: thẻ Net, ép chip Net, chạm chip Ball: `blocked 1`, không armed; chạm Net: `netOn`, f = 1.
  P bench L9 với `c = 1, f = 0`: không ép (PlacePlan xoá forceKey).
- U-61a: P+B từ Home L1–5 + L9: 3-2-1 đủ, số tắt khi hết đếm; FF bật trong lúc tua, tắt lúc Done. Cỡ bó TNT (cạnh lớn, px trên 1080×1920): L1 105, L2 101–108, L3 101–105, L4 98–104, L9 101–110, **L5 58–67** (camera ~230 m, `art` chạm trần 4.4 = 2 × 2.2 như web chargeFace; vẫn đọc rõ, xem `L5-placed.png`). Không chạy kiểm Reduce motion (chỉ đọc code: `!Save.D.rm` mới tween).
- Bẫy driver: callback `EditorApplication.update` đừng `return` khi `game == null` trước các bước chạy lúc đang ở Home (driver kẹt im lặng).

## 2026-12-19 PREP (5): U-61b banner Hard/Boss + nhà bảo vệ + tâm ngắm Ball (code, chưa compile) — `83a46506`
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-002515-50748-7214`: Already up to date.
- Việc ready kế: U-74 (cần Lead/Sheet + đo Unity) bỏ qua; U-83 chờ Gemini U-88; U-23a/b, U-61a đã code → **U-61b**.
- Đối chiếu web `city-blast/release/index-hard5-release.html`:
  - `#hardBan` (startLevel ~17280): mỗi lần vào màn Hard/Boss (cả chơi lại), "⚠ Hard! ⚠" / "⚠ Boss! ⚠", top 24 %, dải tím (Boss cam) mờ 2 mép, chữ 44 px `#FFE27A` viền HardOl/BossOl.
    Bản phát hành ép `fadeOnly` (~1292): hiện đủ 80 % của 1.2 s rồi mờ đi, không phóng to.
  - `#collat`: bản phát hành **ẩn** ở màn chỉ có nhà bảo vệ (`uicKeepTag` ~20171, `fq8h` ~20517; Unity không có `street`).
    Thay vào đó: màn Hard/Boss có nhà bảo vệ → chip kem có khiên cạnh đầu phải thanh % (`#feelRules .k`, Q8: số chỉ hiện khi đã hư, đỏ khi > nửa ngưỡng `keepMax`);
    mọi màn có nhà bảo vệ → nhãn cam "N%" trên từng toà bảo vệ **chỉ khi bị hư** (`.shield`, `html.ui2 .shield:not(.hit){display:none}`). Port đúng hai thứ này.
  - `#bRet` (ballRet ~18172): vòng 72 px viền trắng 4 / mực 3, chữ thập, chấm đỏ, huy hiệu xanh số lượt vung; chạm trượt → tâm dời tới chỗ chạm, đỏ + rung 0.3 s + toast "Tap the building"; ẩn khi đang vung, hiện lại sau khi vung nếu còn lượt; ẩn khi pause.
    Không port gợi ý điểm vung (`ballSuggest`) và nhãn `#bAimTip` (Unity chưa có gợi ý; toast "Tap to swing" giữ như cũ).
- Đổi:
  - `Hud.cs`: `BuildU61b` (banner, chip khiên, lớp nhãn toà, tâm ngắm; sprite dải/vòng sinh bằng code), `HardBanner`, `KeepRules`, `KeepLive`, `KeepTag`, `Reticle`, `RetShake`; nhịp đập 1→1.08 trong 1.2 s (tắt khi Reduce motion) + rung trong `Update`.
    Chữ banner bỏ ký hiệu ⚠ (chưa chắc font headline có glyph) — Gemini thêm icon nếu muốn.
  - `Game.cs`: `Begin` gọi banner / `KeepRules` / `BuildKeepGroups` (gom khối keep chạm nhau ±0.5 m thành 1 toà); `KeepHud` mỗi frame (chữ mỗi 6 frame; hư = chết hoặc dời > 0.9 m như `Sim.Collateral`);
    `RetStep` (bật khi Plan + Ball đang ngắm + còn lượt; điểm mặc định = mặt trước khối đích, y = max(1.4, 0.3 H)); `RetRefuse` khi chạm trượt (miss) hoặc chạm toà bảo vệ; `UseBoosterAt` thêm tham số `screen`; `Pause` ẩn tâm.
- Kế hoạch kiểm lượt build (Unity MCP, Phone 1080×1920):
  1. Compile 0 lỗi / 0 warning mới; Console sạch (kiểm `CS0136` trùng tên biến trong `BuildKeepGroups` nếu có).
  2. L1–L5 P+B không đổi % (không đụng vật lý); không thấy banner/chip/nhãn ở L1–5.
  3. L8 (Hard, `App.I.PlayLevel(7, true, true)`): banner "Hard!" tím hiện ngay khi vào màn, tắt sau ~1.2 s, không chặn chạm; chụp 1 khung. Chơi lại (r) → hiện lại.
     Màn Boss (L30 hoặc màn có `boss`): banner cam "Boss!".
  4. Màn Hard/Boss có nhà bảo vệ (tìm `keep` trong `Resources/Levels/L*.json`, vd L18/L35): chip khiên cạnh phải thanh %, không đè coin pill; nổ làm hư nhà xanh → chip hiện "N%", đỏ khi > nửa `keepMax`.
     Màn thường có nhà bảo vệ: không có chip; khi nhà xanh bị hư → nhãn cam "N%" bám trên toà, đi theo camera; toà không hư → không nhãn.
  5. Ball (save có Ball, vd L9 sau ForcedUse hoặc chip Ball): bật Ball → tâm ngắm ở mặt trước toà, huy hiệu "2"; chạm trời → tâm nhảy tới chỗ chạm, đỏ, rung, toast "Tap the building";
     chạm toà → tâm ẩn khi vung; sau đợt, tâm hiện lại với "1"; hết lượt → tắt. Pause khi đang ngắm → tâm ẩn, Resume → hiện lại. Chạm toà xanh khi ngắm → "Protected! Hands off." + tâm đỏ.
  6. Reduce motion: tâm không đập (vẫn rung khi chạm trượt); banner vẫn mờ dần.

## 2026-12-19 PREP (6): U-83 L11 Clock Spire dựng (web) + xuất L11.json (chưa Unity) — `a59afc49`
- STATE ws-unity `commit_awaiting_verdict: none` → gộp tag `cg-good-20261219-021656-50748-21834` (xung đột QUEUE/notes: lấy dòng U-61a của tag, giữ U-61b PREP; notes giữ cả hai, `f2f7c484`).
- U-88 (Gemini) xong bản vẽ U11–U15, `gate0` 5/5 → U-83 mở. Làm L11 trước. Pipeline như L6 (notes 18/12 18:3x); /tmp/cbwt/game.html (18/12 22:07) dùng lại.
- Builder mới `g7uClockSpire` (g7u.js, cuối file): tầng trệt gạch 3×3 trụ (8 × 9 m), 4 đoạn lõi ẩn 7 m (`P.cols` 4 → cột 1.9 × 2.15 m; `CORE_CS` 0.18 gạch), vỏ decor: tường gạch,
  cửa sổ vòm nhọn khung đá kem, trụ góc đá kem suốt thân, gờ đá; phòng đồng hồ 34–40 m = 1 đoạn lõi `g7uCsHead` (×2 nặng) **nhóm bond riêng `bg0 + 1`** nằm rời trên thân (như đầu L9),
  khối kem phình, 4 mặt đồng hồ viền vàng (`clockFace` của L3); chóp slate (cone chữ nhật) + 4 cửa mái + 4 chóp con `rcone` + chóp vàng (decor) tới ~46 m.
- **Lệch phiếu bố cục** (để chân x+ giữa của tháp lộ ở 45°: cột màn hình x − z = −8 không bị P che): tháp C (−12, 0), dãy ở z −1.5: P (−1, 7 × 8 m, 16 m), Q (6.0, 6.4 × 8, 15 m),
  R (12.8, 6.4 × 8, 15 m). Khe C–P 3.5 m (phiếu 2.5–4.5). Id web 1 chữ: C = tháp, P/Q/R = R1/R2/R3. farT 16.9 (≤ 17.7), far 17.5 (pad 18).
- Số web (`check.js` 0 fail): 167 thân / 356 bond / 668 decor; đứng yên 8 s 0 bond (drift 0.024); `sol` 4 TNT `C:x+` giữa **90.3 %** đợt 1 (C 60 % nằm + 39 % nằm cao, P/Q/R 84–100 %);
  spread 10 lượt TB **89.4** min 85.7 (10/10 ≥ 85); 3 TNT 0.8 % (pierTnt 4); bài sai 4 TNT `C:z+` giữa **57.1 %** (tháp đổ về camera, 3 nhà đứng; phiếu < 60 ✓); rải 11 TNT tường nhà 13.1 %.
  Đã thử: lõi 3×3 (×0.30) 86 %; lõi 4×4 ×0.30 89.6 % nhưng bài sai 62.9; ×0.22 87.8/58.1; chọn ×0.18. occ45 web 12/16: che chỉ là chân/tấm sau mặt x+ và mặt z− (sau P); chân lời giải (C:7 giữa, C:8 trước) lộ.

### Kế hoạch kiểm lượt Claude (Unity MCP) — L11
1. Compile (không đổi C#). Restart Play (level JSON cache). `App.I.PlayLevel(10)`: 0 lỗi Console; nhìn tháp: cửa sổ vòm nhọn khớp mặt, trụ góc kem, 4 mặt đồng hồ không lệch khỏi khối kem,
   chóp slate + 4 chóp con tròn (`rcone` — hình mới trong kdGeo, kiểm có vẽ, không lộn mặt), dãy nhà mái hiên sọc đỏ / xanh dương / xanh lá.
2. **Khung** Phone 1080×1920 ở Plan: chóp ~46 m + R (16, −5.5) trong x 0.05–0.95, y 0.10–0.90. Tràn trên → `hs` 34→30 (levels.js part C), xuất lại.
3. Đứng yên ≥ 8 s: 0 bond gãy; phòng đồng hồ rời không trượt khỏi thân (PhysX). Trượt → gộp vào bg0 (bỏ `bgSet(n1, bg0 + 1)`) và ghi lại.
4. Kiểu người chơi (chạm `Game.Tap` vào chân giữa mặt phải của tháp ×4, BLAST; còn nhà đứng → chạm chân trước nhà đó, BLAST) ≥ 10 lượt: **10/10 thắng, TB ≥ 90**, ≥ 7/10 ≥ 70 % ngay đợt 1 (phiếu cổng 2);
   ghi % từng toà. Unity gạch chắc hơn web (U-53): tháp không đổ với 4 TNT → `pierTnt` C 4→3. Lõi nhẹ (×0.18): nếu Unity tháp vỡ vụn tại chỗ, không tới Q/R → `CORE_CS` 0.18→0.25 (kiểm lại bài sai < 60).
5. Bài sai: 4 TNT chân giữa mặt z+ (trước) → tháp đổ về camera, dãy đứng, < 60 % (phiếu cổng 3; ghi số, không chặn).
6. Phê: tháp ngã ≤ 2.5 s, đập ≥ 2 mái (phiếu cổng 7). Ảnh `mac-shots/u83/L11-{plan,mid,end}.png`; report `reports/research-YYYYMMDD-u83.md` mục L11.
- Tiếp (PREP sau): L12 Tiered Pagoda, L13 Deco Steps, L14 Dome Opera (Khó), L15 Fire Hall (toà xanh) theo cùng ràng buộc đổ +x/+z.

## 2026-12-19 03:1x BUILD (MERGED=5): U-61b + U-83 L11 kiểm Unity
- Compile sạch (chỉ UAL cũ `McpWatchdog.cs`); Console Play 0 error / 0 warning. Save gốc `/tmp/cb-save-backup-0300.json` (654 byte) trả lại đúng từng byte qua `Save.D = FromJson` + `Save.Write` (key `blastRush.save.v2`).
- L1–5 P+B từ Home: 94.4 / 99.9 / 91.9 / 99.2 / 95.1, đều đợt 1; không banner / chip / tâm.
- U-61b: **sửa 2 lỗi** (`9cdf7fa6`): (1) banner tắt ở 0.47 s trên L8: `HardBanner` gọi trong khung dựng màn, cả thời gian dựng rơi vào delta đầu của `UI.Tween` → `BanRun` bỏ 1 khung; sau sửa L8/L28/L30 tắt ở 1.21–1.22 s.
  (2) tâm ngắm hiện lại giữa cú vung: `WaveDone` trả true ngay khi Ball bắt đầu (stableT > 0.5 từ trước, `lastBlastT` cũ) → `WaveEnd` về Plan, `wave++`, toast "Hit what still stands." (= lỗi U-77d mục 2, chưa sửa vì chờ Khai) → thêm cờ `swinging` (đặt trong `Ball`), `RetStep` tắt khi đang vung.
  Kiểm: L28 dời 2 khối keep → chip đỏ "100%" cạnh thanh %, nhãn cam trên toà (`L28-chip.png`); L15 (thường) nhãn "100%", không chip (`L15-keeptag.png`); L9 Ball: tâm "2" ở mặt trước toà, chạm trời → đỏ + rung + toast (`L9-reticle-miss.png`), chạm toà → ẩn suốt cú vung, 1 cú thắng 100 % → tắt ở Done.
  Chưa kiểm: Pause khi đang ngắm, Reduce motion, chạm toà xanh khi ngắm (đọc code: `UseBoosterAt` keep → `RetRefuse`).
- U-83 L11: khung x 0.122–0.862 y 0.161–0.866; đứng yên 9 s 0 bond, drift 0.022. Bản PREP (pierTnt C 4): 10/10 thắng TB 94.0 nhưng **3/10 đợt 1 tháp đứng (2.9 %)**, cần đợt 2.
  → `pierTnt` C 4→3 (`f637f691`): web 92.7 %, spread TB 90.5 min 86.3; Unity 12 + 10 lượt = **22/22 thắng ngay đợt 1**, TB 93.3 / 92.7, min 86.4. Bài sai z+ 4 TNT: 59.8 / 54.7 / 56.7 (< 60).
- **Rủi ro phê (cổng 7 "tháp ngã ≤ 2.5 s" chưa đạt):** đo phòng đồng hồ theo thời gian: chân C gãy hết ≤ 0.7 s nhưng 4 tường trệt `bkw` phía x− / z (skin chỉ chết theo chân GẦN) đỡ sàn `a1mdB` → tháp xoay quanh tường x− như bản lề,
  bò 0.2–1.4 m/0.5 s, TIMBER ~5.5 s, đỉnh < 12 m ~9.4 s (game time từ BLAST). Đã thử `shove` 5 và `hold: 0` (chân xa chết 0.7 s): **không đổi** (tường vẫn đỡ) → trả về.
  PREP tới: builder `g7uClockSpire` — tường tầng trệt thành decor (kd trên chân) hoặc `split`/skin để tường x− chết theo; đo lại web (plan, spread, bài sai) + Unity thời gian ngã. L6 cùng công thức: nên đo luôn.
## 2026-12-19 PREP (7): U-83 L12 Tiered Pagoda dựng (web) + xuất L12.json (chưa Unity) — `fcd9b536`
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-021656-50748-21834`: Already up to date. Report mới nhất `test-20261219-0220` PASS.
- Builder mới `g7uPagoda` (g7u.js, cuối file): tầng trệt gạch 3×3 trụ 9 × 10 m (cột gỗ đỏ, cửa lưới), rồi mỗi tầng: hộp mái ẩn `g7uPgRoof` (×0.45 gạch, nhô 1 m, dày 0.8)
  + mái cong decor `roofC` + lan can, tầng trên = lõi 3×3 cột ẩn `g7uPgCore` (×0.18 gạch, **shatter 5**) rộng 8.0 → 5.2 m; 5 tầng × 7.5 m, chóp đồng 9 vòng tới ~45 m.
  Nhóm thân `grp` [0,0,0,1,1] (trệt + tầng 2 + 3 / tầng 4 + 5). `g7uBrickHouse` thêm `P.open` (tầng trệt chỉ 4 trụ), `P.bell`, `P.rc/rcD`, `P.tw` (mặc định = cũ; L6–L11 không đổi).
- **Lệch phiếu bố cục** (để chân giữa x+ của P lộ ở 45°: H theo phiếu đứng ngay trên tia nhìn): P (−6, −5), H (8, −6.5) 10 × 9 m, B (−6, 9) 7 × 8 m tầng trệt mở + chuông.
  B, H cao 15 m (phiếu 15/16). farT 17.0, far 17.2 (pad (0,−1) r 18). occ45 web 10/16: lời giải (x+ giữa, z+ giữa) lộ; che chỉ là chân/tấm sau.
- Số web: 101 thân / 228 bond / 785 decor; đứng yên 8 s 0 bond (drift 0.013). Lời giải 2 đợt (`solW`): 4 TNT `P:x+` giữa (tháp đổ +x sập H; ~66–68 %) rồi 4 TNT `B:z+` (2 mỗi trụ trước, pierTnt 2):
  **spread 20 lượt TB 93.7 min 90.4**. `sol` = cả 8 trong 1 đợt (P bench Unity) 93.9. Cách khác 4 TNT `P:z+` giữa (đổ lên B) rồi 6 TNT `H:z+` (3 mỗi trụ trước, H stiff n 2 pierTnt 3):
  6 lượt TB 93.3 min 88.7. Rải 1 TNT mỗi chân (8) 2.5 % (pierTnt 4: không gì đổ; phiếu < 70 ✓). 1 TNT 0.9 %.
- Đã thử: nhóm [0,0,1,1,2] → sàn trệt + mái tầng 1 nằm vắt trên hàng chân bản lề (khối tầng 2 nằm dưới mép gần, cao 8 m): P 86 %, spread TB 90.3; shove 4–6 / hold 1 không đỡ;
  H weak-tip làm tháp đè H chỉ đổ 70 %. Mỗi tầng lõi giữ nguyên khối 8 m khi nằm (tính nửa) → shatter 5 cho lõi.

### Kế hoạch kiểm lượt Claude (Unity MCP) — L12 (sau L11 nếu cùng lượt)
1. Compile (không đổi C#). **Restart Play** (App cache màn). `App.I.PlayLevel(11)`: Console 0 lỗi. Nhìn: 5 mái cong đỏ không lệch khỏi hộp, lan can, chóp đồng vòng, `cone` mái chóp xoay 45°,
   chuông trong lầu B (cone + icyl), H tường kem mái đỏ. Nếu `roofC` (kq xoay) lộn mặt / lệch → ghi cho Gemini (U-51), không chặn.
2. **Khung** Phone 1080×1920 ở Plan: chóp ~45 m + B (−9.5, 13) + H (13, −11) trong x 0.05–0.95, y 0.10–0.90. Tràn trên → `th` 7.5 → 7.0 (part P) rồi build + check + xuất lại (lệnh ở cuối).
3. Đứng yên ≥ 8 s: 0 bond gãy; nhóm tầng 4–5 (bg 172) không trượt khỏi mái tầng 3. Trượt → `grp: [0,0,0,0,0]` (part P) và đo lại.
4. Kiểu người chơi nhiều đợt ≥ 10 lượt: chạm `Game.Tap` chân giữa mặt phải P ×4 → BLAST; còn B → 2 TNT mỗi trụ trước B → BLAST (còn đứng gì thì đặt tiếp).
   **10/10 thắng, TB ≥ 90**; ghi % từng đợt + % từng toà. Cách khác (z+ rồi H) ≥ 5 lượt: 5/5 thắng. Bot (U-57) nếu kịp: thắng lần đầu 80–90 %.
   Unity gạch chắc hơn web (U-53): nếu 4 TNT không đổ P → `pierTnt` P 4 → 3. Tầng lõi không vỡ khi đập (shatter đọc từ JSON) → xem `Sim` có dùng `def.shatter` cho member ẩn.
5. Bài sai: 1 TNT mỗi chân trệt P (8) → < 70 % (web 2.5). Phê: tháp ngã ≤ 3 s, H sập trọn, mái tách lớp. Ảnh `mac-shots/u83/L12-{plan,mid,end}.png`; report mục L12.
- Lệnh (worktree, /tmp mất khi khởi động lại: dựng lại theo notes 18/12 18:3x): `node unity/tools/levelgen/build.js /tmp/cbwt/game.html /tmp/cbwt/game-u12.html 12`
  rồi `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/{check.js,spread.js,../export-levels.js} /tmp/cbwt/game-u12.html 12 [20]`.
- Tiếp (PREP sau): L13 Deco Steps, L14 Dome Opera (Khó), L15 Fire Hall (toà xanh).

## 2026-12-19 PREP (8): U-83 L13 Deco Steps dựng (web) + xuất L13.json (chưa Unity) — `0f698be0`
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-021656-50748-21834`: Already up to date.
- Builder mới `g7uDecoTower` (g7u.js, cuối file): tầng trệt gạch 3×3 trụ (cửa sổ kính cao, cửa vàng + tia nắng mặt z+), rồi các bậc `P.tiers = [[đỉnh y, rộng x, sâu z], …]`:
  mỗi bậc chia đoạn ~6 m lõi 3×3 cột ẩn `g7uDcCore` (×0.18 gạch, **shatter 3.5**; `P.light` → `g7uDcCoreL` ×0.7) + vỏ decor (tấm gạch, dải cửa sổ dọc + băng spandrel, trụ gạch nổi, gờ kem),
  gờ bậc lùi = tấm đá ẩn `g7uDcLedge` (×0.45, shatter 5) + decor kem/viền vàng. D1 `crown`: 3 bậc vương miện + tia nắng vàng + kim thép (decor, tới ~53 m). Mỗi toà 1 nhóm bond (`P.grp` để tách bậc nếu cần).
- **Lệch phiếu bố cục** (chân x+ giữa của toà trước phải lộ ở 45°): A = D1 (−10.25, 1.5) 9 × 10 m, B = D2 (0.75, −2) 8 × 9, C = D3 (11.25, −4) 7 × 8 (phiếu: cùng z −3, 10×11 / 9×10 / 8×9).
  Cột màn hình: chân A x+ giữa −7.25 vs góc trước-trái B −5.25; B 6.75 vs C 7.75. Khe 2.5 / 3.0 m. Cao thân 46 / 35 / 28 (phương án khung §7 của phiếu). **Bỏ sạp S** (đồ phụ, chỉ làm thêm 1 đợt dọn).
  farT 16.8, far 17.5 (pad (0, −1) r 18). occ45 web 42/48: che chỉ chân sau x+ (A:6/13/14 sau B, B:89/96/97 sau C); chân bài học A:7, B:90, C:x+ giữa lộ.
- Số web (`check.js` 0 fail): 204 thân / 510 bond / 1039 decor; đứng yên 8 s 0 bond (drift 0.003). Lời giải 4 TNT `A:x+` giữa → domino A→B→C, cả 3 toà ~100 % khối đổ: **spread 20 lượt TB 91.9 min 86.0** (20/20 thắng ngay đợt 1).
  Bài sai: 4 TNT `A:z+` giữa (đổ về camera) 39.9 % (B, C đứng; phiếu < 60 ✓); 2 TNT mỗi toà (6) 2.5 % (phiếu cổng 3 < 60 ✓); 9 TNT tường 5.1 %; 1 TNT 0.8 %. C trước rồi A cùng đợt (7 TNT) 99.4 %.
- Đã thử: lõi không shatter 83.9–89 % (đống nằm >1.5 m tính nửa); shatter 5 86–90; **3.5 + gờ 5** 86–98. Lời giải chỉ 4/24 TNT → bot U-57 có thể "dễ quá" (dải N TNT dùng 70–78 %): để M5 (cân độ khó sau), không chỉnh giờ.

### Kế hoạch kiểm lượt Claude (Unity MCP) — L13 (sau L11, L12 nếu cùng lượt)
1. Compile (không đổi C#). **Restart Play** (App cache màn). `App.I.PlayLevel(12)`: Console 0 lỗi. Nhìn: 3 toà bậc thang 3 sắc gạch, dải cửa sổ dọc khớp mặt (không lệch khỏi lõi), gờ kem ở 2 bậc lùi,
   vương miện + kim D1, cửa vàng mặt z+. Mảnh lõi vỡ đang dùng vật liệu mặc định của `bk` → ghi cho Gemini (CityBackdrop, như L6/L7 `g7uBkCore`/`g7uChCore`), không chặn.
2. **Khung** Phone 1080×1920 ở Plan: kim D1 ~53 m + C (14.75, −8) trong x 0.05–0.95, y 0.10–0.90. Tràn trên → `tiers` A [[26,…],[36,…],[42,…]] hoặc bỏ kim (decor) rồi build + check + xuất lại (lệnh ở cuối).
3. Đứng yên ≥ 8 s: 0 bond gãy (3 toà cao lõi nhẹ trên 9 trụ PhysX); trượt/rung → `chp` hoặc `pw` 1.0 → 1.2.
4. Kiểu người chơi ≥ 10 lượt: chạm `Game.Tap` chân giữa mặt phải A ×4 → BLAST; còn toà nào đứng → 3 TNT chân giữa mặt phải toà đó → BLAST (lặp). **10/10 thắng, TB ≥ 90**; ghi % từng đợt + % từng toà, domino A→B ≥ 7/10 đợt 1.
   Rủi ro Unity (U-53 gạch chắc hơn, L7 đổ ngắn hơn): A không đổ với 4 TNT → `pierTnt` A 4 → 3; A đổ nhưng B không ngã (đứng lì) → `light` B/C thêm `chp` 8 → 5 (hp lõi đích, phiếu §8) — không thu khe < 2.5 m;
   đống cao làm TB < 90 (thắng 85–89) → shatter 3.5 → 3.
5. Bài sai: 4 TNT chân giữa mặt z+ A → < 60 % (web 39.9); 2 TNT mỗi toà → < 60 % (web 2.5). Phê: ≥ 2 toà ngã nối nhau ≤ 4 s. Ảnh `mac-shots/u83/L13-{plan,mid,end}.png`; report mục L13.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/cbwt/game.html /tmp/cbwt/game-u13.html 13` rồi `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/{check.js,spread.js,../export-levels.js} /tmp/cbwt/game-u13.html 13 [20]`;
  probe % từng toà mỗi đợt: `/tmp/cbwt/p13/probe.js <html> 13 <n>` (W2='[[…],[…]]' thay solW).
- Tiếp (PREP sau): L14 Dome Opera (Khó), L15 Fire Hall (toà xanh).

## 2026-12-19 04:0x BUILD (MERGED=4): U-83 L12 + L13 kiểm Unity — `e22c00c8`
- Compile sạch (không đổi C#). Driver Play + `EditorApplication.update` (gọi `Game.Place` riêng từng TNT theo `plan`, đợt sau đặt phần plan còn lại / fallback 3 TNT chân thấp nhất x+ toà còn đứng). Save 654 byte trả lại khớp.
- L11 mốc 10/10 đợt 1 TB 93.8. **L12** khung x 0.073–0.915 y 0.194–0.865; đứng yên 0 bond; 2 đợt (P x+ rồi B) 10/10 thắng TB 97.4, 4/10 thắng ngay đợt 1. **L13** khung x 0.163–0.846 y 0.179–0.868; đứng yên 0 bond; 4 TNT A x+ 20/20 thắng đợt 1 TB 92.3/92.4 min 89.6, domino A→B→C mọi lượt.
- **Không đổi gì** (số đạt luật L3+). Chưa đo bài sai L12/L13 và cách khác L12 (z+ rồi H).
- **Rủi ro phê chung L11–13**: tháp bò ~2 s mới nghiêng, ngã 6.5–9 s. L13: 4 TNT chân giữa x+ chỉ giết trụ 7 (+ 2 tấm `bkw` x+); trụ góc x+ 6/8 cách 4.5 m > R 3.8 còn hp 798 → tháp tựa 8 trụ.
  PREP tới (builder chung g7u.js): đưa trụ góc x+ vào bán kính TNT chân giữa (nhịp ≤ 3.4 m / lưới 3×2 / `weak` / split) cho L11, L12, L13; đo lại web (plan, spread, bài sai) rồi Unity (thời gian ngã + 10 lượt).
## 2026-12-19 PREP (9): U-83 L14 Dome Opera (Khó) dựng (web) + xuất L14.json (chưa Unity) — `0fe0ee3c`
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-021656-50748-21834`: Already up to date. Report mới nhất `test-20261219-0220` PASS.
- Builder mới (g7u.js, cuối file): `g7uDomeOpera` — tầng trệt gạch 3×3 (8 trụ, góc pw 1.6 / giữa 1.4, cao 8 m, vòm cửa cuốn), thân 8–18 m = 2 đoạn lõi 5×5 cột ẩn `g7uDoCore`
  (×0.18 gạch, shatter 3.5) + vỏ kem/cửa sổ/pilaster + lan can; trống 18–30 m = 2 đoạn lõi 4×4 (hình vuông trong vòng Ø13) + 16 panel, 16 cột, 8 cửa sổ; **vòm = nhóm riêng bg0+1**
  (3×3 cột `g7uDoHead` ×0.45 shatter 5 + 1 cột đỉnh), decor `dome` Ø13 + 8 sườn + vòng vàng trên cột giữa; đèn lồng tới ~46 m. `g7uPortico` — sảnh 2 tầng × 7 m, 4 trụ dọc x, cột đôi trắng tầng 2, lan can, attic.
  Cánh A/B = `g7uBrickHouse` tường kem + mái slate.
- **Lệch phiếu bố cục** (phiếu: F sát mặt z+ của V 0.5 m, W2 sát mặt x+ → mọi trụ V bị che ở 45°): V (−1, −6) 13×14; F (−3, 8) **9×6** (phiếu 18×7), cách V 4 m và lệch trái để mép phải
  ở trái tia nhìn của trụ giữa mặt z+ V (cột màn hình −3.5 vs −1.3); A (W1) (−12, 5) 5×7 trước-trái F; B (W2) (12.25, −6) 5×7 bên +x lùi (mặt trước 4 m sau tia nhìn trụ giữa x+ V, luật L6).
  occ45 web: lộ V z+ giữa/phải (V:5, V:8), V x+ trước/giữa (V:8, V:7), A z+ trái (A:154), B z+ trái (B:177); che có chủ ý: V z+ trái + A z+ phải sau F, V x+ sau sau B. farT 17.5.
- Base: V `stiff-tip` **reach 1.2** (chỉ 2 trụ kề trên cùng mặt; z+ giữa + x+ giữa không thành cặp), pierTnt 4, shove 2.5, sag (trụ đầu tiên mất → vỡ tấm tường cạnh nó: gợi ý "đánh thêm ở đây");
  F stiff-tip pierTnt 2; A, B weak-tip pierTnt 3 (3 TNT 1 góc → đổ về phía TNT).
- Số web (`check.js` 0 fail): 198 thân / 514 bond / 719 decor; đứng yên 8 s 0 bond (drift 0.023). Lời giải `solW`: đợt 1 = 4 TNT `V:z+` giữa + 4 `V:z+` phải + 3 `A:z+` trái
  (vòm đổ +z đè trọn F; B đứng: 68.8–78 %), đợt 2 = 3 `B:z+` trái → **spread 20 lượt TB 95.8 min 89.3 (20/20 thắng)**; `sol` (cả 14 một đợt, P bench Unity) 94.3.
  Cách khác: 4+4 `V:x+` trước+giữa + 3 A (vòm đổ +x đè B, F đứng 77.9) rồi 2+2 `F:z+` → 99.4. Sai: z+ giữa + x+ giữa ×4 (không kề) 2.9 %; 3+3 trên 2 trụ kề 1.1 %;
  1 TNT mỗi trụ V lộ + 8 TNT cột F 9.3 %; F + 2 cánh trước (12 TNT) 17.2 % (F ≈ 9 %, phiếu ~15); tường F + cánh (12 TNT, `wrong`) 11.2 %.
- Độ khó: V "được ăn cả": đổ (≥ 90 %) hoặc đứng (< 20 %); lời giải chỉ 14/26 TNT (phiếu gate 3 "TNT dùng khi thắng 85–100 %" chưa đạt trên web). Chỉnh sau khi có bot Unity, không bóp kho:
  bot thường > 50 % → V pierTnt 4 → 5; < 30 % → reach 1.2 → 1.6 (cặp chéo z+ giữa + x+ giữa cũng đổ) hoặc pierTnt 4 → 3.

### Kế hoạch kiểm lượt Claude (Unity MCP) — L14 (sau L11–L13 nếu cùng lượt)
1. Compile (không đổi C#). **Restart Play** (App cache màn). `App.I.PlayLevel(13)`: Console 0 lỗi; vignette màn Khó hiện. Nhìn: vòm xanh đồng (shape `dome` — lần đầu dùng trong kdGeo: kiểm có vẽ,
   không lộn mặt/ngược trục y), 8 sườn sẫm bám mặt vòm, đèn lồng, trống tròn cột trắng, sảnh F cột đôi + lan can, 2 cánh mái slate. Lõi vỡ dùng vật liệu mặc định `bk` → ghi cho Gemini, không chặn.
2. **Khung** Phone 1080×1920 ở Plan: đèn lồng ~46 m + B (14.75, −9.5) + A (−14.5, 8.5) trong x 0.05–0.95, y 0.10–0.90. Tràn trên → `dh` 12 → 10 hoặc `bh` 18 → 16 (part V), build + check + xuất lại.
3. Đứng yên ≥ 8 s: 0 bond gãy; vòm (bg 192) không trượt khỏi trống; thân 5×5 lõi nhẹ trên 8 trụ PhysX không võng. Trượt → gộp vòm vào bg0 (bỏ `bgSet(n1, bg0 + 1)`), đo lại.
4. Kiểu người chơi nhiều đợt ≥ 10 lượt: chạm `Game.Tap` chân giữa mặt z+ V ×4 + chân góc phải mặt z+ V ×4 + góc trái mặt z+ A ×3 → BLAST; còn B → 3 TNT góc trái mặt z+ B → BLAST
   (còn đứng gì thì đặt tiếp). **≥ 9/10 thắng, TB ≥ 88** (phiếu gate 5, màn Khó); ghi % từng đợt + % từng toà. Unity gạch chắc hơn web (U-53): 4 TNT không gãy trụ V → kiểm hp trụ (pierTnt đọc từ JSON),
   nếu đúng là PhysX/bond → `pierTnt` V 4 → 3 (ghi lại). Đống trống/vòm cao làm TB < 88 → `HEAD_DO` shatter 5 → 4 / lõi 3.5 → 3.
5. Bot (U-57) ≥ 10 lượt: thắng lần đầu **30–50 %** (nhắm 45–50), TNT dùng khi thắng; sai dải → chỉnh như mục "Độ khó" trên. Bài sai: 26 TNT rải tường F + cánh < 85 % (web 11–17).
   1 TNT mỗi trụ V: V không đổ. Ball 1 cú vào vòm < 60 % (vòm chỉ lắc).
6. Phê: vòm rơi nguyên khối rồi vỡ khi chạm đất, đè F, ở 10/10 lượt lời giải. Ảnh `mac-shots/u83/L14-{plan,mid,end}.png`; report `reports/research-YYYYMMDD-u83.md` mục L14.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/cbwt/game.html /tmp/cbwt/game-u14.html 14` rồi `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/{check.js,spread.js,../export-levels.js} /tmp/cbwt/game-u14.html 14 [20]`;
  probe % từng toà mỗi đợt: `/tmp/cbwt/p14/probe.js <html> 14 <n>` (W2='[[…],[…]]' thay solW).
- Tiếp (PREP sau): L15 Fire Hall (toà xanh).

## 2026-12-19 PREP (10): U-83 L15 Fire Hall (Dạy toà xanh) dựng (web) + xuất L15.json (chưa Unity) — `bb9ab25f`
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-021656-50748-21834`: Already up to date. Report mới nhất PASS.
- Builder mới (g7u.js, cuối file): `g7uFireHall` — trạm 2 tầng gạch đỏ × 6 m (boxSt 3×4 trụ: mặt x+ có 4 trụ = 3 cửa xe vòm kem, cửa đỏ sẫm có nẹp ngang; mặt khác 2 cửa sổ/gian),
  tháp phơi vòi 12→39 m = 3 đoạn lõi 3×3 cột ẩn `g7uFhCore` (×0.18 gạch) trong 5.8×6.2 + vỏ gạch, 2 cửa sổ hẹp/mặt/tầng, gờ kem mỗi đoạn (3 tầng), trụ góc sẫm;
  **lầu chuông = nhóm riêng bg0+1** (3×3 cột `g7uFhHead` ×0.36, 39→42.5) + ban công lan can kem, chuông đồng, chóp slate + quả cầu tới ~46 m.
  Nhà xe P/Q (G1/G2 phiếu) = `g7uBrickHouse` gạch đỏ mái ngói đỏ nâu. Trường K = `keeps: [keep6]` (khối `kwall`… `keep: true`, mái trường + tháp chuông nhỏ có sẵn), `keep.name` "the school", `keepMax` 0.05.
- **Lệch phiếu bố cục** (góc xa nhất trong bảng phiếu cách tâm bãi 19.8 m, không phải 17.3): T (−9, −5) 8×9; P (3.5, −6.5) 7×8; Q (10.7, −6.5) 6.4×8 (hàng nhà xe lùi 1.5 m để tia nhìn trụ x+ đi trước P);
  K (−8, 8) **4×3 gian = 8.7×6 m** (phiếu 12×7), cao ~11 m (3 tầng + mái trường); khe mặt z+ T – K 5.5 m (phiếu 7.5); TNT lời giải cách K 10 m. Bãi tâm (0, 0) r 18: far 17.7, farT 17.4.
  occ45 web: x+ lộ T:8/9/10 (trụ sau T:7 sau P, không dùng), z+ lộ giữa + phải, z+ trái sau trường (bài sai vẫn dễ đặt).
- Base: T `stiff-tip` **n 1** pierTnt 4 shove 2.5 (như L11); P/Q `*` stiff-tip reach 1.6 pierTnt 3.
- Số web (`check.js` 0 fail): 162 thân / 324 bond / 628 decor; đứng yên 8 s 0 bond (drift 0.023). Lời giải `sol` = 4 TNT `T:x+` [2] (trụ giữa-sau) → tháp đổ +x đè P, Q:
  **spread 20 lượt TB 90.4 min 87.3 (20/20 thắng đợt 1), trường 0 %**; `solW` đợt 2 = 2+2 TNT `Q:z+` [0]/[1] (cho Unity nếu Q còn đứng). `T:x+` [1] 86–88.8; trụ góc `x+` [0] vẫn đổ +x 87–90.
  **Sai**: 4 TNT `T:z+` [1] → đổ +z đè trường: 53 %, **trường hỏng 16.7 % → OOPS**; 8 TNT z+ 55 % / 19.4 %; 2 x+ + 2 z+ (chia đôi) 1.8 % (không trụ nào gãy); tường T 8 TNT 9.5 %.
- Độ khó: dễ như L11 (4/24 TNT thắng đợt 1); phiếu muốn TNT dùng 70–80 %. Không bóp kho trước khi có bot Unity: bot thường thắng lần đầu > 90 % → T pierTnt 4 → 5; < 80 % (bot đổ +z) → ghi, không đổi (đó là bài học).

### Kế hoạch kiểm lượt Claude (Unity MCP) — L15 (sau L11–L14 nếu cùng lượt)
1. Compile (không đổi C#). **Restart Play** (App cache màn). Save có `level ≥ 14`; `App.I.PlayLevel(14)`: Console 0 lỗi; thẻ **"New: Blue Building"** hiện 1 lần (intro `keep` at 15), lần 2 không.
   Nhìn: trường xanh (shader keep), mái trường + tháp chuông nhỏ; trạm 3 cửa xe vòm mặt x+ (bên phải màn), tháp, lầu chuông + chóp slate. Lõi `g7uFhCore` vỡ dùng vật liệu mặc định → ghi cho Gemini nếu xấu.
2. **Khung** Phone 1080×1920 ở Plan: chóp ~46 m + Q (14.1, −10.7) + trường (−13, 11.7) trong x 0.05–0.95, y 0.10–0.90. Tràn trên → `th` 39 → 36 (part T: `th: 36`), build + check + xuất lại.
3. Đứng yên ≥ 8 s: 0 bond gãy; trường hỏng 0 %; lõi tháp trên sàn tầng 2 (sàn 8×9 trên 10 trụ) không võng/trượt. Võng → `chp` hoặc sàn `d.hp ×4 → ×8`, đo lại.
4. Lời giải nhiều đợt ≥ 10 lượt: `Game.Tap` trụ giữa-sau mặt x+ T ×4 (world ≈ (−5, 1.9, −6.33)) → BLAST; còn Q/đống thì đặt tiếp (Q:z+ 2+2) → BLAST.
   **10/10 thắng, TB ≥ 90, trường hỏng ≤ 2 % mọi lượt** (phiếu cổng 2); ghi % từng đợt + trường %. Unity gạch chắc hơn web (U-53): 4 TNT không gãy trụ → `pierTnt` T 4 → 3 (ghi lại).
   Mảnh văng (Spall/Knock) làm trường > 2 % → dời K ra z 9 (kiểm far ≤ 18.5) hoặc K sang x −9.
5. Bài sai ≥ 5 lượt: 4 TNT trụ giữa mặt z+ T (world ≈ (−9, 1.9, −0.5)) → BLAST: **5/5 "OOPS!"** (trường > 5 %), thẻ thua nêu "the school". Không OOPS (tháp đổ ngắn) → K z 8 → 7 (khe 4.5).
6. Bot (U-57) ≥ 10 lượt: thắng lần đầu 80–90 %, TNT dùng; bot không biết tránh keep → ghi, không chặn (phiếu cổng 4).
7. Phê: tháp 45 m ngã +x đè P (và Q) ở 10/10 lượt lời giải, trường không sứt. Ảnh `mac-shots/u83/L15-{plan,mid,end,oops}.png`; report `reports/research-YYYYMMDD-u83.md` mục L15.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/cbwt/game.html /tmp/cbwt/game-u15.html 15` rồi `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/{check.js,spread.js,../export-levels.js} /tmp/cbwt/game-u15.html 15 [20]`;
  probe % từng toà + trường (`K`) mỗi đợt: `/tmp/cbwt/p15/probe.js <html> 15 <n>` (W2='[[…]]' thay solW).
- Lô L11–15 dựng web xong (chưa Unity cả 5). Tiếp: kiểm Unity L11→L15 ở lượt build; rồi Gemini tester UX/UI lô L11–15 (U-77); PREP sau: phiếu lô L16–20.

## 2026-12-19 05:2x BUILD (MERGED=4): U-83 L14 + L15 kiểm Unity — `50ccfcf6`
- Compile sạch (không đổi C#). Driver như 04:0x (+ ghi khối keep bị hại theo thời gian, khối tràn khung). Save 654 byte trả lại khớp. Report `reports/research-20261219-u83-L14-15.md`.
- **L14 đạt, không sửa**: khung x 0.107–0.905 y 0.182–0.781; đứng yên 0 bond; solW 10/10 thắng TB 99.2 (8/10 thắng ngay đợt 1, B đổ theo); bài sai z+ giữa + x+ giữa 0.7 %. Dễ hơn web → chờ bot U-57 (> 50 % thì V pierTnt 4 → 5).
- **L15 chưa đạt**: bản PREP tràn khung trái (x −0.008, mái trường #155: camera bỏ keep khi lấy khung, web cũng vậy) + 3/20 OOPS (1–2 kính `kwin` = 2.8 %/ô, keepMax 5 %) + 1–2/10 tháp không đổ.
  Đã đổi (levels.js U15): trường (−8, 8) 4×3 → (−5, 8) **4×2** gian (khung 0.060–0.798), T pierTnt 4 → 3. Web 0 fail, spread TB 90.1 min 86.5. Unity 10 lượt: tháp đổ đợt 1 10/10 nhưng **8/10 thắng, TB 87.5**:
  2 OOPS do tháp ngã chéo về +z trúng trường ở 9–10 s. (Bản trung gian (−5, 7) pierTnt 4: 8/10, 2/10 tháp không đổ, kính trúng mảnh ở 1.5 s.)
- PREP tới (L15): hướng ngã của tháp (đo yaw ngã web/Unity; TNT trụ sau [3], shove/hold, lầu chuông lùi −z); TB đợt 1 (P/Q còn 5–20 %: P/Q pierTnt 3 → 2 hoặc khe nhỏ hơn); giữ trường x − z ≥ −19, khe ≥ 5 m. Đo Unity ≥ 10 lượt + bài sai OOPS ≥ 5 + thẻ "New: Blue Building".
## 2026-12-19 04:0x BUILD (MERGED=4): U-83 L12 + L13 kiểm Unity — `e22c00c8`
- Compile sạch (không đổi C#). Driver Play + `EditorApplication.update` (gọi `Game.Place` riêng từng TNT theo `plan`, đợt sau đặt phần plan còn lại / fallback 3 TNT chân thấp nhất x+ toà còn đứng). Save 654 byte trả lại khớp.
- L11 mốc 10/10 đợt 1 TB 93.8. **L12** khung x 0.073–0.915 y 0.194–0.865; đứng yên 0 bond; 2 đợt (P x+ rồi B) 10/10 thắng TB 97.4, 4/10 thắng ngay đợt 1. **L13** khung x 0.163–0.846 y 0.179–0.868; đứng yên 0 bond; 4 TNT A x+ 20/20 thắng đợt 1 TB 92.3/92.4 min 89.6, domino A→B→C mọi lượt.
- **Không đổi gì** (số đạt luật L3+). Chưa đo bài sai L12/L13 và cách khác L12 (z+ rồi H).
- **Rủi ro phê chung L11–13**: tháp bò ~2 s mới nghiêng, ngã 6.5–9 s. L13: 4 TNT chân giữa x+ chỉ giết trụ 7 (+ 2 tấm `bkw` x+); trụ góc x+ 6/8 cách 4.5 m > R 3.8 còn hp 798 → tháp tựa 8 trụ.
  PREP tới (builder chung g7u.js): đưa trụ góc x+ vào bán kính TNT chân giữa (nhịp ≤ 3.4 m / lưới 3×2 / `weak` / split) cho L11, L12, L13; đo lại web (plan, spread, bài sai) rồi Unity (thời gian ngã + 10 lượt).

## 2026-12-19 PREP (11): U-83 L11–L13 tầng trệt mở (web + JSON, chưa Unity) — `ee29e56e`
- STATE `commit_awaiting_verdict: none`, report mới nhất `test-20261219-0452` PASS; wt đã có `cg-good-20261219-045230-50748-18786` (merge f920a62d), không merge thêm.
- Vì sao: Unity L11–13 tháp bò ~2 s rồi ngã 6.5–9 s (cổng phê ≤ 3–4 s). Luật tip giết trụ gần (+ tường kề) rồi 0.4 s sau hàng giữa, nhưng các tấm tường `bkw`
  bên hông giữa hàng giữa và hàng xa vẫn là member → làm vây cạnh bản lề giữ tháp (bẫy giống L5 barn).
- Đổi (g7u.js): `openSkin(g, tw)` — boxSt tầng trệt dựng `skin:"open"` cho `g7uClockSpire` (L11), pagoda (L12), deco (L13); tấm tường thành **decor** (kd box) gắn
  vào trụ góc gần nhất, trả stand-in `{spawn, half, a1face, g7uHost}` để code trang trí tường cũ (`onF`/dressWall: cửa, cửa sổ, gờ) vẽ lên trụ host. Lõi L11
  `g7uCsCore` thêm `shatter: 2.5`. check.js: toà bài học không có tường member → bài sai tường chỉ ghi warn (info), đo bằng probe.
- Web (`/tmp/cbwt/game-n.html`, tfall.js = góc nghiêng max của khối cao > 18 m mỗi 0.5 s):
  | Màn | 45° cũ → mới | spread 20 lượt cũ → mới | check |
  |---|---|---|---|
  | L11 | 6.0 → 5.5 s | TB 89.4 min 85.7 → **95.0 min 86.1** | 0 fail, đứng yên 0 bond |
  | L12 | 5.0 → 5.0 s (đợt 1) | TB 93.7 min 90.4 → **97.1 min 93.6** (2 đợt) | 0 fail, 0 bond |
  | L13 | 7.5 → **4.5 s** | TB 91.9 min 86 → **98.9 min 95.6** | 0 fail, 0 bond; thân 204 → 180 |
  Bài sai (probe, 1 lượt): L11 z+ 4 TNT 59 % (cũ 59.5); L12 z+ rồi H 68.6 → 98.4 (cũ 63.4 → 93.1); L13 z+ 43 % (cũ 39.9); rải 8 quả L12 0 %.
- Rủi ro: L13 có thể quá dễ (98.9) — phê là mục tiêu, giữ; web 45° vẫn > 4 s ở L11/L12: chờ số Unity. Skin Gemini (U-43) cho `bkw` tầng trệt L11–13 không còn
  áp (tường giờ là decor màu web `tw`) → nhìn ảnh Plan so với `mac-shots/u43-L12/L12-plan.png`, `u43-L13/L13-plan.png`; lệch nhiều thì mở dòng cho Gemini, không sửa art.

### Kế hoạch kiểm lượt Claude (Unity MCP) — L11–L13 sau tầng trệt mở
1. Compile (không đổi C#). **Restart Play** (App cache màn). Console 0 lỗi; L11/L12/L13 load: số thân 159 / 93 / 180.
2. Đứng yên ≥ 8 s mỗi màn: 0 bond gãy (tầng trệt chỉ còn trụ: kiểm sàn tầng 2 không võng, tháp không lún). Gãy → `pw` trụ 1.0 → 1.2 hoặc sàn `mdB` hp ×2.
3. **Thời gian ngã**: lời giải đợt 1 (`L.solW[0]` / sol) → đo t lúc tháp nghiêng 45° (góc max khối cao > 18 m) ≥ 5 lượt/màn. Mốc cũ Unity: 45° ở 6–7 s (L11–13),
   1° ở 2 s. Đích ≤ 4 s. Vẫn > 5 s → thử trụ góc x+ vào bán kính TNT (nhịp `nx/nz` 3 → 2 hoặc `pw` nhỏ hơn) ở PREP sau, ghi số.
4. 10 lượt mỗi màn theo luật L3+ (đặt – BLAST – đặt tiếp): **10/10 thắng, TB ≥ 90**; ghi % đợt 1. L12 2 đợt (P x+ rồi B), L11/L13 4 TNT x+.
5. Khung Phone 1080×1920 ở Plan (x 0.05–0.95, y 0.10–0.90) — không đổi hình bao, chỉ đo lại cho chắc.
6. Nhìn ảnh Plan/mid/end L11–13 (`mac-shots/u83/L1{1,2,3}-open-{plan,mid,end}.png`): tầng trệt còn tường (decor) nhìn liền, không thấy hở; tường decor bay theo trụ góc khi sập.
   Report `reports/research-YYYYMMDD-u83.md` mục "L11–13 tầng trệt mở". Rồi kiểm L14, L15 (PREP (9), (10)).
- Lệnh: `node unity/tools/levelgen/build.js /tmp/cbwt/game.html /tmp/cbwt/game-n.html` rồi `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/{check.js,spread.js,../export-levels.js} /tmp/cbwt/game-n.html <slot> [20]`;
  thời gian ngã web: `node /tmp/cbwt/tfall/tfall.js <html> <slot> <bid C|P|A>`.

## 2026-12-19 06:2x BUILD (MERGED=3): U-83 L11–L13 tầng trệt mở kiểm Unity — không sửa
- Compile ép lại sạch, không đổi C#. Restart Play. Kế hoạch PREP (11) mục 1–6 qua hết: đứng yên 8 s 0 bond (159/93/180 thân), 10 lượt/màn 10/10 thắng
  (TB 98.4 / 97.9 / 99.7), 45° ở 3.5–5.7 s (cũ 6–9 s, chưa chắc ≤ 4 s), khung không đổi. Report `reports/research-20261219-u83-L11-13-open.md`.
- Driver: `Game.Place`/`Blast`/`PlacePlan` private → reflection; `App.game` private. `ScreenCapture` ra 1080×1920 → `sips -z 960 540`.
- PREP tới nếu muốn ngã ≤ 4 s: trụ góc x+ trong bán kính TNT chân giữa (1° vẫn ~1.8 s).
## 2026-12-19 PREP (12): U-83 phiếu lô L16–20 (chỉ tài liệu, không đụng Unity)
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-045230-50748-18786`: Already up to date. Lô L11–15 dựng web xong, chờ kiểm Unity ở lượt build (PREP (9)–(11)) → việc PREP kế: phiếu lô 3.
- 5 phiếu `unity/levels-gd/U16..U20/1-GD-SPEC.md` + bảng README: L16 Terminus Hotel (Dạy xoay: đích sau lưng −z / −x), L17 Brewery Yard (N, +x hoặc −z đúng, +z quán xanh OOPS),
  L18 Gate Keep (Khó, giữ `layer7` n 2 trên 4 trụ góc — port U-19 — bỏ hit7/hard7), L19 Granary Wharf (Dạy Net: mảnh vụn văng về bệnh viện xanh sát lối đi 3.5 m), L20 Twin Spire Minster (Boss đầu: 2 tháp phải ngửa −z đè lòng nhà thờ, trường xanh trước mặt z+).
  Kho 22/24/28/22/30. LANDMARKS 1–10 hết → nhánh toà cao tầng kiến trúc rõ.
- **Phát hiện khi đọc code:** (1) intro `moment` (`rotate` L16, `steps` L10) không bao giờ hiện: `Intros.Due` chỉ lấy new/unlock → mở `U-92` (proposed, cùng gốc U-77d (1)).
  (2) vuốt xoay không khoá theo màn (`CameraRig.DragEnd`), nên bài xoay chơi được ngay. (3) BotBench chỉ chạm từ góc mở màn → L16/L17/L20 bot sẽ dưới dải → mở `U-93` (ready, công cụ Editor).
  (4) Net (`Game.NetUp`) chỉ thêm BoxCollider, chưa thấy hình lưới → L19 cần Gemini kiểm phần nhìn (phiếu U19 §8). (5) L18 cần dấu hiệu trụ nứt sau đợt 1 (tint hỏng) → phần art.
- `gate0.py all` giờ 15/20 (U16–U20 thiếu bản vẽ: bình thường, chờ `U-91` Gemini).
### Lượt build Claude
- Không có gì compile cho phiếu. Vẫn làm kế hoạch PREP (11) (L11–L13 tầng trệt mở) → PREP (9) L14 → PREP (10) L15 trên Unity trước.
- Nếu còn thời gian / chờ U-91: làm `U-93` (BotBench 4 góc) — cần Unity để kiểm nên không viết mù ở PREP.

## 2026-12-19 PREP (13): U-93 BotBench chạm ở 4 góc ¼ vòng (chưa compile) — `b191aa6b`
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-045230-50748-18786`: Already up to date. Report mới nhất `test-20261219-0452` PASS.
- Việc ready: U-74 (Sheet, cần Lead) bỏ qua; U-83 lô L16–20 chờ Gemini `U-91` (3 PA) → **U-93** (chỉ `Assets/Scripts/Editor/BotBench.cs`, công cụ Editor, không vào game).
- **Đổi:**
  - Lúc chép camera mở màn: thêm 3 camera `BotBenchCam1..3` = camera mở màn xoay +90° / 180° / −90° quanh trục đứng qua điểm nhìn của `CameraRig`
    (`Lerp(pivot, heroXZ, tiltK)`, đọc field private bằng reflection; thiếu field → cảnh báo + lấy điểm trên vệt nhìn gần tâm bãi nhất).
    Đúng công thức `CameraRig.Apply` khi vuốt (`baseYaw ± π/2, π`, cùng pitch/khoảng cách/lens shift; `FitAll` đã tính khung cho cả 4 mặt).
  - `Members(int[] views)`: mỗi khối lấy góc đầu tiên trong danh sách mà tia qua tâm trúng nó trước (pickable = hợp các góc); `Mem.view`; `Tap(w, view, s)`;
    `Spaced` chỉ so khoảng cách màn hình khi cùng góc; `EvenPick` xếp theo (góc, x).
  - `BotRun`: `rot = level ≥ BotBench.rotFrom` (mặc định 16; `Stop()` trả về 16, `Start` giữ giá trị đặt trước như các biến U-70). Không `rot` → y như cũ
    (chỉ góc 0, không gọi thêm `Rnd`, log cũ) ⇒ **L1–15 không đổi số**. Có `rot`: expert hợp 4 góc (thứ tự 0, +90, −90, 180);
    casual đợt 1 góc mở; sau đợt 1 < 60 % (hoặc góc hiện tại không còn gì để chạm) chọn `BestView` = góc có nhiều khối đứng sát đất (anchorY < y0 + 0.8) chạm được nhất
    (không còn gì đứng → nhiều khối đống nhất), góc hiện tại thắng khi hoà, 3 góc kia xét theo thứ tự ngẫu nhiên theo seed; chọn lại trước mỗi đợt sau.
  - Log lượt: `"<đặt>v<các góc>=<%>"` (vd `4v0=48 5v2=93`); GhiChu `bots-runs.csv` thêm ` rot`. `WriteLevel` vẫn đọc số sau `=`.

### Kế hoạch kiểm lượt Claude (Unity MCP) — U-93
1. Compile 0 lỗi / 0 warning mới ở `BotBench.cs` (C# 6: `const BindingFlags` cục bộ, unbox `(Vector3)fp.GetValue(rig)`).
2. **Không hồi quy**: `BotBench.Start("1-5", 10, 3, false)` → `bots.csv` L1–5 casual/expert khớp lượt bench trước (cùng build: cùng seed nên trùng từng lượt; khác build thì ± dao động). Log không có `v`.
3. **Góc xoay đúng**: Play L16 nếu đã có (chưa có → L11 hoặc L15), `BotBench.rotFrom = 1; Start("11", 0, 0, false)` rồi dừng ngay sau stage `probe`, hoặc gọi tay:
   đặt `cams[v].enabled = true` lần lượt (reflection `BotBench.cams`), chụp Game view → `mac-shots/u93/L11-v{0..3}.png`. So với vuốt tay trong Game (`CameraRig.DragBegin/DragEnd` ±200 px):
   ảnh phải trùng góc (lệch < 1 px tâm). Lệch → kiểm `pivot` reflection (field đổi tên?) và dấu góc (`VIEW_DEG` +90 = vuốt trái hay phải: thứ tự không quan trọng, chỉ cần 4 góc đúng).
4. `rotFrom = 1; Start("11,15", 10, 3, false)`: log casual có lượt đổi góc khi đợt 1 < 60 %; expert có `v` khác 0 ở màn có chân che. L15: bài sai z+ chạm được từ góc mở như trước.
   Ghi số so với `rot` tắt (cùng màn) vào report `reports/research-YYYYMMDD-u93.md`. Rồi khi có L16/L17/L20: đo theo cổng phiếu (L16 80–90 %, L20 25–35 %).
5. Chi phí: `BestView` gọi `Members` 4 lần/đợt (raycast mỗi khối) → ghi ms/đợt ở màn nhiều khối (L13 180 thân + decor không tính); > 50 ms thì chỉ xét khối `Tgt`.

## 2026-12-19 08:1x BUILD (MERGED=3): U-93 compile + kiểm Unity — xong
- Lỗi compile PREP: `axis` là `Vector2` (`LookXZ`), dùng `.z` → sửa `.y` (`ec37097a`).
- L1–5 rot tắt: chép tạm BotBench cũ (`49daa6b6^1`) chạy cùng build → 70/70 lượt trùng `u93-norot`. Cách so này dùng lại được khi đổi bench.
- 4 góc khớp vuốt thật 0.00 px (L11, L15): driver `EditorApplication.update` gọi `DragBegin/DragMove/DragEnd` (+400 px, cần DragMove để bật dragH), chờ 150 frame.
- `rotFrom = 1` L11/L15: xem report `research-20261219-u93.md`. L15 góc mở bot thua OOPS 9/10 → bằng chứng U-77f.
- BotBench (Step()) chạy nhanh lại: ~20 s cho 5 màn × 13 lượt. Save: `sess` tăng khi Play; sao lưu `PlayerPrefs` trước, trả về sau.
## 2026-12-19 PREP (14): không có việc mới để chuẩn bị
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-045230-50748-18786`: Already up to date.
- Việc ready của Claude: U-74 (phần còn lại là tab Sheet, cần Lead) bỏ qua; U-83 lô L16–20 chờ Gemini `U-91` (3 PA, gate0); U-93 code xong (`b191aa6b`, chờ compile ở lượt build);
  U-92 / U-77d / U-42b còn `proposed` (chờ Khai/Lead) → hết việc PREP.
- Lượt build Claude: giữ kế hoạch PREP (11) L11–L13 → (9) L14 → (10) L15 trên Unity, rồi (13) U-93.

## 2026-12-19 PREP (15): không đổi so với PREP (14)
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-045230-50748-18786`: Already up to date. U-91 (Gemini) chưa có bản vẽ U16–U20; U-93 chờ compile; U-74/U-92 chờ Lead/Khai → hết việc PREP.

## 2026-12-19 09:2x BUILD (MERGED=2, chỉ notes): U-77f đo Unity — chưa đạt, không đổi game
- MERGED 2 commit chỉ notes (PREP 14/15) → không có gì compile; lấy việc ready đầu: **U-77f**. Report `reports/research-20261219-u77f.md`.
- OOPS L15 4/35 lượt ở mọi dy (−0.4…+1.6 m) dọc trụ `bk 8`: không do độ cao. Dời trường A (−8, 5.5) 3×2 / B (−4.5, 9.5) 3×2: vẫn OOPS (mảnh trạm z+ ở 10 s; đoạn tháp 16.5 m lăn ở 29 s) → `git checkout` trả levels.js + L15.json.
- **Bẫy:** sửa L15.json xong phải `refresh_unity(force)` TRƯỚC khi vào Play (không thì Resources còn JSON cũ, dù đã restart Play) — lần đo 20 lượt đầu bị đo nhầm bản cũ.
- Driver: `App.PlayLevel(14, true, true)` (retry=true bỏ thẻ intro đang chờ bấm — không có thì `game` null mãi), `EditorApplication.update`, cờ dừng `/tmp/u77f.stop`.
- PREP tới cho U-77f: (a) sol trụ sau `T:x+ [3]` (đo yaw ngã), (b) lõi `g7uFhCore` đoạn giữa liền hơn, (c) sau U-89 dời trường x ≤ −12; cổng 20 lượt 5 độ cao 0 OOPS + bài sai z+ vẫn OOPS.
## 2026-12-19 PREP (16): không đổi so với PREP (15)
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-045230-50748-18786`: Already up to date. Report mới nhất vẫn `test-20261219-0452` PASS.
- U16–U20 vẫn chỉ có phiếu (chưa có bản vẽ U-91 của Gemini); U-93 / U-23a chờ compile ở lượt build; U-74 chờ Lead; U-46/U-58 chờ duyệt → hết việc PREP.

## 2026-12-19 PREP (17): không đổi so với PREP (16)
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-045230-50748-18786`: Already up to date. Report mới nhất vẫn `test-20261219-0452` PASS.
- U-91 (Gemini) chưa có bản vẽ U16–U20; U-93 / U-23a chờ compile ở lượt build; U-74 chờ Lead; U-46/U-58 chờ duyệt → hết việc PREP.

## 2026-12-19 13:4x BUILD (MERGED=1, chỉ notes): U-77f thử trường (−10, 8.6) — chưa đạt, không đổi game
- 17/20 thắng (OOPS đợt 1 run dy +1.12 36 %; 2 OOPS đợt 2 do driver đặt 4 TNT lên khối thấp nhất). Trả bản cũ. Report §4.
- Bài sai: chọn host theo "trụ tầng 0 mặt gần trường, x gần −9" ra **host 6 (dầm y 2.8) — sai**; dùng thẳng **host 14** như lượt 11:xx.
- Lượt 11:xx (không report, `/tmp/u77f-out/L15.json`): trường (−6, 14) → 20/20, 0 OOPS, nhưng bài sai 1/5 OOPS.
- Tiếp (PREP hoặc lượt sau): ghi yaw ngã đỉnh tháp + khối đầu tiên trúng trường mỗi lượt; thử trường z 11–12; cổng 20 lượt + 5 bài sai host 14 (≥ 4/5 OOPS).
- Driver code: lịch sử `execute_code` (st 0 PlayLevel(14,true,true) → st 1 chờ Plan 90 frame → st 2 Place+Blast → st 3 chờ Done / wave mới). ~11–17 s game mỗi lượt.
## 2026-12-19 PREP (18): không đổi so với PREP (17)
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-045230-50748-18786`: Already up to date. Report mới nhất vẫn `test-20261219-0452` PASS.
- U16–U20 vẫn chỉ có phiếu (U-91 Gemini chưa vẽ); U-93 chờ compile ở lượt build; U-74 chờ Lead; U-40/U-46/U-58/U-76 chờ duyệt/Gemini → hết việc PREP.

## 2026-12-19 PREP (19): không đổi so với PREP (18)
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-045230-50748-18786`: Already up to date. Handoff vẫn U-43 L12/L13 (Gemini, art).
- U-91 (Gemini) chưa có bản vẽ U16–U20; U-93 / U-23a chờ compile ở lượt build; U-74 chờ Lead; U-46/U-58 chờ duyệt → hết việc PREP.
## 2026-12-19 13:5x BUILD (MERGED=1, chỉ notes): U-77f thử trường (−5.5, 11.5) + chẩn đoán — không đổi game
- Bài sai host 14 chỉ 1/5 OOPS, lời giải 18/20 → trả bản cũ. Đỉnh tháp đổ +x 20/20 (yaw ±1°): không phải tháp lệch.
- Thủ phạm (12 lượt bản hiện tại, 3 chạm ở 26–29 s): đoạn lõi `g7uFhCore` 9 m hàng trước `i45` / `i48` (web p (−10.8|−9.0, 16.5, −3.07)) gãy rời rồi lăn về trường. Report §5.
- PREP kế: giữ đoạn lõi 12–21 m dính thân (bond giữa đoạn ×2 hoặc hp ×2 riêng hàng z −3.07/−4.99) trong `levelgen` U15/g7u, check web; lượt build đo 20 lượt + 5 bài sai.
- Driver: Unity ở nền bị bóp nhịp → `Application.runInBackground = true` + `EditorApplication.QueuePlayerLoopUpdate()` trong update. Lượt chạy ~12–15 s game.

## 2026-12-19 PREP (19): không đổi so với PREP (18)
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-045230-50748-18786`: Already up to date. Handoff vẫn U-43 L12/L13 (Gemini, art).
- U-91 (Gemini) chưa có bản vẽ U16–U20; U-93 / U-23a chờ compile ở lượt build; U-74 chờ Lead; U-46/U-58 chờ duyệt → hết việc PREP.
## 2026-12-19 14:4x BUILD (MERGED=1, chỉ notes): U-83 L16 Terminus Hotel dựng + kiểm một phần — `b7e86cce`, `20f957b8`
- Pipeline /tmp/cbwt còn (game.html 18/12). `g7uClockSpire` + `P.mansard`; slot 16 T (5,6) / S (5,−8) 10×8 (phiếu 20×8 ở x −2: S chỉ đổ 32 %) / B (−9,5). Report `reports/research-20261219-u83-L16.md`.
- pierTnt T 3: Play thật 2 lượt 73→100 (T+S 100, B 0–2); BotBench casual 6/10. → 2: casual 10/10, TNT dùng 97 %; web vẫn đạt.
- **Player loop Unity đứng khi editor ở nền** (frameCount không tăng; editor update vẫn ~7 Hz). Thoát/vào Play, focus GameView, QueuePlayerLoopUpdate, `caffeinate -u`: không ăn. BotBench vẫn chạy (tự bước Sim).
- Headless lời giải (reflection BotBench `Fresh/Place/FireWave`, Step1×30 trước khi đặt): T đổ chéo đè cả B, 8/8 trụ chết, S 71–90 % — cả với hp trụ cũ → headless ≠ Play thật cho màn đổ đè. Chưa tìm nguyên nhân.
- Tiếp: đo 10 lượt P+B Play thật L16 + khung (Unity ở trước); nếu đợt 1 < phiếu, thử S hz 4→5 hoặc dời S z −7. Rồi L17 Brewery Yard.
## 2026-12-19 PREP (20): U-92 code (`0d6a334f`, chưa compile) + gộp `cg-good-20261219-143858-94680-23202`
- STATE ở ws-unity: `commit_awaiting_verdict: e938e30c` (L16 của mình) → KHÔNG gộp ws-unity; chỉ gộp tag tốt mới (xung đột notes-claude: giữ cả hai đoạn, `9017b695`).
- Lấy **U-92** (ready, Khai duyệt 09:3x; L16 dạy xoay cần thẻ này). Không đụng levels.js / L16–17 để khỏi xung đột với `b7e86cce`/`20f957b8` đang chờ chấm.
- Đổi: `Economy.cs` `IntroDef.upto` + `Intros.MomentDue/MomentDone` (steps mode `wave` L10–14, rotate mode `swipe` L16–19); `Hud.cs` getter `TntRect`;
  `Overlays.cs` class `Moment` (pill kem, `CanvasGroup.blocksRaycasts=false`, swipe có tay `ic-hand` lắc ±70 px); `Game.cs` `Moments()` trong Update,
  `Turned()` (drag trong Plan rồi yaw camera lệch > 30° trong 1.2 s = người chơi xoay → lưu `rotate.f`, mọi màn), WaveEnd đặt `stepDef` (TNT đã nổ + còn TNT; thay toast "Hit what still stands."), Blast xoá `stepDef` chưa hiện.
- **Kiểm ở lượt build:** (1) compile 0 lỗi. (2) Save xoá `rotate`/`steps`; `App.PlayLevel(15)` L16: sau ~0.8 s ở Plan pill "Swipe to turn" + tay; chạm/đặt TNT vẫn được qua pill;
  vuốt ngang 1/4 vòng → pill tắt, `Save.D.Intro("rotate").f == 1`; vào L17 không hiện. 12 s không vuốt → tắt, `f == 0`, L17 hiện lại; L20 không hiện.
  (3) L10 (`PlayLevel(9)`): đặt ít TNT, BLAST chưa đủ → pill "Blast again!" trên ô TNT (không trùng toast), ô TNT nhún 1.6 s; đặt 1 TNT → BLAST sáng; BLAST → `steps.f == 1`, không hiện lại.
  (4) Hard/Boss: không hiện. (5) Ảnh Phone 1080×1920 vị trí pill (ô TNT ở dock trái; pill phải trong màn, không che BLAST). (6) BotBench L1–5 không đổi (moment không chạm Sim).
- Phần nhìn (viền mực, lip, font Lilita, ảnh tay vuốt) → việc art cho Gemini sau khi PASS.

## 2026-12-19 PREP (21): U-77f code (`368e488d`, chưa compile) — L15 `rules.rubble7`
- STATE `commit_awaiting_verdict: none`, tag `cg-good-20261219-143858-94680-23202` đã gộp. U-92 đã PREP (20). Lấy **U-77f** (ready; hướng (b) report §5).
- **Thử (b) bond lõi ×2 trên web trước (bỏ, không commit):** hook `u70.keys` nhân cap 54 bond `g7uFhCore`↔`g7uFhCore`. Probe 8 lượt (`/tmp/cbwt/dbg/u77f-core.js`):
  bản cũ còn 2–17 bond lõi, 8–18/27 đoạn lõi chết; ×2 gần như y hệt (1–17, 11–24 chết) và tệ hơn: 1 lượt trường xê dịch 5/37, khối lõi cách trường 3.8 m (cũ ≥ 6.8).
  ⇒ đoạn lõi **chết do va chạm khi tháp nằm xuống** (shatter 8), không do bond. Ở Unity khi hết ngân sách mảnh (`maxFrag`), thân chết do impact
  ở lại nguyên khối không bond (`Sim.Fragment` → `rubble`) — chính đoạn 9 m lăn về trường lúc 26–29 s.
- **Đổi:** luật màn mới chỉ Unity `rules.rubble7 = {ang 2, lin 0.3, len 3}` (web bỏ qua): `levels.js` U15 → `export-levels.js` (thêm `rubble7` vào danh sách rules)
  → `L15.json` (xuất lại, chỉ khác `rules`) → `LevelData` (`rubbleAng/Lin/Len`) → `Sim.Fragment` nhánh rubble: thân dài ≥ len được `angularDamping`/`linearDamping`.
  Màn khác không có luật → không đổi gì (L1–5 bench giữ nguyên).
- Web check L15 0 fail, plan 87 % (= webResult cũ), đứng yên 0 bond.
- **Kiểm ở lượt build:** (1) compile 0 lỗi; refresh + restart Play (JSON cache). (2) Driver U-77f cũ (notes 13:5x: `PlayLevel(14,true,true)`, `runInBackground`,
  `QueuePlayerLoopUpdate`), lời giải `L.plan` dy −0.4/0/+0.6/+1.12/+1.6 × 4 = **20 lượt: 0 OOPS, 20/20 thắng**; ghi số `rubble` thân dài + khối gần trường lúc 30 s.
  (3) **Bài sai host 14** (4 TNT mặt trước, phía trường) 5 lượt: **≥ 4/5 OOPS** (rubble7 không được làm mất bài học). (4) % đợt 1 không tụt (TB cũ ~86–88).
  (5) Nếu vẫn OOPS do rubble: thử ang 4 / lin 0.6; do mảnh nhỏ (frag) hay đoạn còn sống → ghi lại, hướng khác (lõi hp ×2 hoặc ép tách rubble ≥ len thành 2–3 khúc).
  Không đạt sau 2 thử → revert `368e488d`, ghi report §6.

## 2026-12-19 16:1x BUILD (MERGED=5): U-92 kiểm Unity đạt + sửa chữ pill; U-77f rubble7 chưa đạt → revert
- Compile 0 lỗi. U-92: đủ các bước kế hoạch PREP (20) (xem handoff). Sửa: chữ pill mực trên sprite navy không đọc được → trắng (`a4cec3b1`).
- U-77f rubble7: lời giải L15 5 lượt Play thật: W 87.7 / 86.4 (trường 2.8 % ≤ keepMax 5 %) / 90.4, đợt 2 81.5, OOPS 83 % trường 50 % → `git revert 368e488d` (`f7b20751`). Gác tới sau L30.
- **Bẫy:** `manage_camera screenshot` trong Play để editor **pause** → player loop "đứng" (frameCount không tăng) — không phải do ở nền. `EditorApplication.isPaused = false` là chạy lại;
  chụp trong Play dùng `ScreenCapture.CaptureScreenshot(absPath)` trong callback. Sau pause dài, `udt` khổng lồ làm moment/turn-check hết giờ ngay (chỉ là hiện vật khi test).
- Driver P+B nhiều màn (1 callback, hàng đợi idx, `PlacePlan` + `Blast`, ghi `SessionState "drv"`) chạy nền ~15–33 s/lượt với `QueuePlayerLoopUpdate` + bỏ pause.
## 2026-12-19 PREP (22): U-61c TNT như web (code, chưa compile) — `e35ba57d`
- STATE `commit_awaiting_verdict: none`; tag `cg-good-20261219-143858-94680-23202` đã gộp (Already up to date). U-92 (20), U-77f (21) đã PREP → lấy **U-61c** (ready, Khai 09:1x).
- **Web thật (đã đọc `index.html`):** `fdChargeModel` = THREE.Sprite ảnh `FD_IMG.tnt` 387×595, cao `sqrt(bs.x·bs.y·1.5/asp)` với bs = khung trước `chargeGeoOf std ×1.2` (0.792×0.744) → 0.758×1.166 m;
  `main/look.js` thêm viền trắng (quad ×1.14, giãn alpha 0.034 uv, 12 mẫu) → **0.864×1.329 m**; `chargeFace` tối thiểu 34 px (×2.2 trần).
  **Khác mô tả QUEUE:** web hiện KHÔNG còn `depthTest` tắt — `main/occlude.js` (Owner 14/11) bật depth test + kéo độ sâu về camera 0.6 × chiều cao (TNT sau toà thì bị che). Port theo web thật.
  Đèn xanh: sprite web không nhấp nháy (CBLINK chỉ ở model 3D cũ) → không thêm. `cutter`/`cluster`: Unity chưa có loại bom này → không tách.
- **Đổi:** `unity/tools/u61c_tnt.py` (python thuần + `sips`) tạo `Assets/Resources/Charges/tnt.png` 441×678 (viền trắng nướng sẵn, texel trong suốt = trắng) và ghi đè `UI/ic-tnt.png` 256×256 (cùng hình, không viền, như chip web `--ul-ic-tnt`; giữ `.meta` cũ).
  `Game.cs`: `CreateTntBundle` = root + quad `art` (Sprites/Default, queue 3050, không bóng/collider) + con `fuse` ở đỉnh vòng dây (0.045, 0.42);
  `FitArt` mỗi khung: quay theo `cam.rotation`, k 34 px, kéo về camera `0.6·TNT_H·k·scale` và co cùng tỉ lệ (giữ chỗ + cỡ trên màn); gọi thêm ở `Camera.onPreCull` (không trễ 1 khung khi xoay);
  `FuseAt` = vị trí `fuse`. Bỏ `strapMat`/`fuseMat` (thừa). Điểm nổ, vòng bán kính, luật, bench: không đổi.
- **Kiểm ở lượt build:** (1) compile 0 lỗi/0 cảnh báo; `Charges/` + `tnt.png` có `.meta` mới do Unity tạo → **commit `.meta`** (thư mục Charges không thuộc `CityBlastAssetPipeline` → Default, có mipmap).
  (2) L1, L5, L11: đặt TNT, ảnh Phone 1080×1920 cạnh `index.html` (web) cùng góc: cùng hình, viền trắng, cỡ trên màn (đo px chiều cao: web ~ Unity ±15 %); ≥ 34 px ở màn xa (L5).
  (3) Xoay camera ra sau toà: TNT mặt kia bị toà che; ở mặt gần: không bị mặt tường cắt nửa. Nếu bị cắt → tăng `TNT_PULL` 0.8.
  (4) Tia lửa ngòi ra ở đỉnh vòng dây (Plan + đếm 3-2-1); nếu lệch chỉnh `TNT_FUSE`. (5) Mép ảnh không viền đen/nháy răng cưa khi nhỏ (nếu có: bật mipmap/aniso cho `tnt.png` trong importer).
  (6) Icon HUD dock + thẻ Lose (`Overlays` 736/782) hiện hình mới, không méo (ảnh vuông 256). (7) BotBench L1–5 P+B: số không đổi (chỉ phần nhìn) — đợt 1 thắng như trước.
- Không đạt phần hình (viền/kích cỡ) thì chỉnh hằng số, không đổi luật. Phần nhìn tinh (đèn, bóng) nếu Khai muốn thêm → Gemini sau PASS.

## 2026-12-19 PREP (23): U-97 tester mù 3 trình độ trong BotBench (code, chưa compile) — `266b5b8c`
- STATE `commit_awaiting_verdict: none`; gộp `cg-good-20261219-143858-94680-23202`: Already up to date. U-92 (20), U-77f (21), U-61c (22) đã PREP; U-74 chờ Lead → lấy **U-97** (ready, Khai 11:4x).
- **Đổi (chỉ `Editor/BotBench.cs`, không đổi màn/game):**
  - `BotBench.StartBlind("1-15", 10, null)`: chỉ 3 hồ sơ mù × 10 lượt/màn (không casual/loigiai/cổng 2–4; vẫn chụp camera + cổng 1 nghỉ 8 s).
    `Start(...)` 9 tham số có `blindRuns`; bản 4/8 tham số cũ không đổi hành vi (blind 0).
  - Hồ sơ mù chỉ dùng thứ trên màn hình: khối chạm được ở góc đang nhìn, độ cao, toà nào to/cao, vật liệu cứng (`IsHard`). Không `plan`, không bid `"A"`.
    `moi`: góc mở, đợt 1 ~60 % B (×0.85–1.15) rải đều chân tầng trệt toà to nhất (thể tích đứng), sau đó dồn hết lên cái còn đứng (như casual);
    chỉ xoay khi đợt 1 < 60 % VÀ màn ≥ `rotFrom` (16, đã có thẻ "Swipe to turn"), hoặc khi góc này hết chỗ chạm.
    `thuong`: mỗi đợt `BestView` (nhiều chân đứng nhất), quota `max(3, ⌈0.4B⌉)` (đợt cuối được phép: hết), dồn 3 hoặc 4 quả/chân, ưu tiên chân toà to nhất.
    `gioi`: mỗi đợt chọn toà cao nhất đang đứng (tránh khối < 2.8 m cạnh toà xanh), khối đáy (≤ 3.2 m) cứng trước → thấp → to; khối đã bom mà còn đứng xếp cuối (nhớ);
    xoay sang góc chạm được nhiều đích nhất (`GioiView`); dồn 4 quả/khối, quota `max(4, ⌈0.4B⌉)` nhưng giữ ≥ 3 quả (trừ khi còn ≤ 3 / đợt cuối).
  - `expert` → `loigiai` (nhãn `Bot` trong `bots-runs.csv`, `stage`); cột `Expert` của `bots.csv` giữ tên cũ. Cổng 7 không báo "FAIL no win" khi không chạy casual/loigiai.
  - Mọi lượt bot: `GhiChu` thêm `tg <s>` = thời gian vật lý từ lúc vào Plan tới kết quả + 1.5 s/lần chạm + 1 s/¼ vòng xoay.
  - File mới `unity/.loop/metrics/bots-blind.csv` (1 dòng/màn × hồ sơ): Luot, Thang, Thua, TiLeThang, ThangDot1, PctTB, TNTDungTB, TNTConTB, DotTB, TgTB, KQ (`W2 W1 L-OOPS …`). `Status()` in thêm 3 dòng/màn.
- **Kiểm ở lượt build:** (1) compile 0 lỗi/0 cảnh báo mới ở BotBench (C# 6; tên biến lambda/foreach đã rà).
  (2) Play, `EditorApplication.isPaused = true`, `return CityBlast.Bench.BotBench.StartBlind("1", 2, null);` + `Tick(20)` tới DONE: 6 dòng `bots-runs.csv` Bot moi/thuong/gioi có `tg`, 3 dòng `bots-blind.csv`.
  Nhìn log: thuong có `Used` chia hết cho 3/4 mỗi đợt (dồn), gioi có `v<góc>` đổi và còn ≥ 3 TNT sau đợt 1 khi B ≥ 8.
  (3) Hồi quy: `Start("1-5", 10, 3, true)` L1 vẫn chạy, nhãn `loigiai`, số casual như cũ (cùng seed → cùng Pct).
  (4) Chạy thật: `StartBlind("1-15", 10, null)` (ưu tiên chạy trước `"8,14"`), 30 lượt/màn → report `reports/research-<ngày>-u97.md`: bảng màn × hồ sơ (thắng/thua, tỉ lệ, đợt 1, TNT dùng/còn, đợt, tg) so dải bậc tab "Kế hoạch 100 màn"; KHÔNG đổi màn.
  (5) Nếu hồ sơ nào "stuck"/"no target" nhiều (> 2/10 một màn): ghi màn + góc, chỉnh luật chọn trong bench (không đổi màn).

## 2026-12-19 PREP (24): U-77d bóng phá + Fx.Clear (code, chưa compile) — `eec0f939`
- Lấy **U-77d** (ready, Khai 09:0x). Mục (1) "Blast again!" L10 đã nằm trong U-92 (`0d6a334f`). Mục (3a) nhãn khoá booster Shop: **đã có** (`Screens.cs:1138` `UNLOCKS LV.<n>` + Bundle "Unlocks at Level", Gemini U-102) → không sửa `Screens.cs` (Gemini đang sửa, tránh xung đột).
- **Đổi:** `Game.cs` Update: `WaveDone()` không xét khi `swinging` — trước cú va `lastBlastT` là của đợt cũ nên `t > 4 && moving < 3` kết thúc đợt ngay giữa cú vung (toast "Hit what still stands." + về Plan). Ball cuối cú vung vẫn đặt `stableT = 0`, `dudChecked = true`.
  `Game.Ball`: dây xích `LineRenderer` (Sprites/Default, `#2A2C31`, 0.16 m, con của Game) pivot→bóng mỗi khung lúc vung + kéo lên; lúc va `Fx.I.Chips(hit, #E8CFA6, 1.6)` + `Fx.I.SettleCloud(hit, 2.5)`; cuối huỷ dây + material.
  `App.EndLevel`: `Fx.I.Clear()` (vết cháy/mảnh màn cũ không còn sau thẻ Unlock / Home).
- **Kiểm ở lượt build:** (1) compile 0 lỗi. (2) L9 (`PlayLevel(8)`, Ball bị ép): chạm toà → bóng vung có dây nối từ trên xuống, lúc va có mảnh + bụi; KHÔNG hiện "Hit what still stands." trong lúc vung/kéo lên; sau khi bóng biến mất ~1 s mới kết thúc đợt (về Plan + toast nếu chưa đủ, hoặc Win).
  Cú vung thứ 2 (ballSwings 2) cũng vậy. Chụp `mac-shots/u77d/L9-ball-*.png`. (3) Thắng L9 → thẻ Unlock Ball → vào L10: không còn vết cháy/mảnh L9. (4) BotBench L1–5 không đổi (bench không chạy Game).
- Phần nhìn dây xích (mắt xích thật, bóng) nếu Khai muốn → Gemini sau PASS.

## 2026-12-19 PREP (25): gộp `cg-good-20261219-161028-77174-16638` — hết việc PREP
- STATE ws-unity `commit_awaiting_verdict: none` → gộp tag mới (xung đột chỉ notes-claude: giữ cả hai, `cb2009cf`). Tag đã có U-92 + revert U-77f (`f7b20751`, gác tới sau L30).
- Chờ lượt build Claude (chưa vào ws-unity): **U-61c** (22, `e35ba57d`), **U-97** (23, `266b5b8c`), **U-77d** (24, `eec0f939`) — kế hoạch kiểm ở từng mục trên. Thứ tự gợi ý: compile một lần, U-77d (nhanh) → U-61c (ảnh) → U-83 L16 (10 lượt P+B + khung) → U-97 chạy `StartBlind("8,14", 10, null)` rồi `"1-15"`.
- Còn lại: U-83 L17 chờ L16 PASS (Lead: mỗi màn PASS làm màn kế); U-74 chờ Lead.

## 2026-12-19 16:5x–17:2x BUILD (MERGED=8): compile PREP + L16 chốt + L17 dựng (Unity 8/10, chưa chốt)
- Compile 0 lỗi; `.meta` Charges (`eace2e74`). U-61c/U-97/U-77d không đo dài (Lead).
- L16 Play thật 10/10 (TB 96.3, 6/10 đợt 1); khung x 0.13–0.88 y 0.14–0.72.
- L17 (`64320931`, `2c887066`): `g7uClockSpire P.copper`, `g7uBrickHouse P.vents`. Keep web chỉ `school | hospital` (`l6KeepTypes`).
  check.js `farT` đo từ gốc (0,0) ≤ 17.7, `far` từ tâm pad ≤ r + 0.5. Màn nhiều đợt: `u42.multi { w1min, w1max }`.
  Probe riêng `/tmp/cbprobe/probe.js <html> <slot> '<waves json>' [N]` (pct, coll = `__v5.metrics().coll`, phase, tâm từng toà) — không trong repo.
- **Unity ≠ web ở L17:** thân tháp (cột `g7uCsCore` đoạn 16–23 m) vỡ khi đập nóc nhà ủ 15 m sát chân và văng về trước 6–9 m / đổ chéo.
  K khe 3.5 m: OOPS 2/2; K (−6, 11.5): 3/7 OOPS; K 4 tầng rộng 10 m (−4, 13.5): 8/10 thắng; lời giải trụ sau [2]: 2/4 OOPS (bỏ).
  Tiếp: M1 lùi x 9.5 (khe 5.5) → K sang −x → shove T 1.5 → chp thân 12. Report `research-20261219-u83-L16-L17.md` §4.
- Driver P+B (execute_code, history replay được trong cùng phiên Unity): hàng đợi `{lv, runs}`, đợt 1 `plan[0..3]`, đợt 2 `plan[4..7]` nếu host còn đứng, không thì 4 TNT khối đứng thấp nhất toà nhiều khối nhất; ghi `SessionState "drv"`.
  Cần `Application.runInBackground = true` + `osascript activate Unity`, không thì ~1 khung/giây. Game view chọn size qua reflection `GameViewSizes`/`GameView.selectedSizeIndex` (idx 7 = Phone 1080x1920).

## 2026-12-19 PREP (26): gộp `cg-good-20261219-164140-77174-16` — hết việc PREP
- STATE ws-unity `commit_awaiting_verdict: d72e578a` (build U-83 L16 chốt / L17 WIP) → KHÔNG gộp ws-unity; chỉ gộp tag good mới (không xung đột).
- Việc Claude ready: **U-83 L17** cần commit `64320931`/`2c887066` (chưa chấm, chưa vào tag) + đo Unity (thân tháp vỡ khi đập nóc M1, 2/10 đổ chéo đè toà xanh) → không làm được ở PREP.
  U-74 chờ Lead; U-94a / U-102 logic sau L30; U-98 blocked. → dừng, chờ lượt build.
- Lượt build kế (theo Lead 16:4x): sửa L17 trên Unity theo report `research-20261219-u83-L16-L17.md` §4 tới 10/10 + khung, rồi L18.

## 2026-12-19 PREP (27): không có việc mới — dừng
- STATE `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261219-164140-77174-16`: gộp → Already up to date.
- QUEUE không đổi so với PREP (26): việc Claude ready duy nhất là **U-83 L17**, cần đo trên Unity (L17 sửa theo `research-20261219-u83-L16-L17.md` §4) → để lượt build. U-98 blocked; U-99b/c, U-100d proposed (chờ Khai); U-84 chờ L30.

## 2026-12-19 PREP (28): gộp `cg-good-20261219-181612-52640-4036` — hết việc PREP
- STATE ws-unity: `commit_awaiting_verdict: e604439c` (build U-83 L17: M1 x 9.5, toà xanh (−8, 9), Unity 18/20, chưa chốt) → KHÔNG gộp ws-unity; chỉ gộp tag good mới (xung đột notes-claude: giữ cả hai, `aff14afc`).
- Việc Claude ready: U-61c / U-97 / U-77d đã có code (PREP 22–24, compile ở build 16:5x), còn đo Unity. U-83 L17 đang chờ chấm, sửa tiếp cần Unity. U-74 chờ Lead; U-94a sau L30; U-98 blocked. → dừng, chờ lượt build.

## 2026-12-19 18:2x–18:5x BUILD (MERGED=3, chỉ notes): U-83 L17 18/20 trên Unity — `6f13f4ba`, chưa chốt
- Compile force: 0 lỗi. L17: M1 x 9.5 + K (−8, 9) → Unity 18/20 (trước 8/10), web 0 fail, bài sai z+ OOPS 3/3, khung đạt. Bỏ: shove 1.5, K (−5.5, 12), chp 12. Report §5.
- Driver P+B (execute_code, codedom C# 6): closure trên `EditorApplication.update`, `SessionState drv_n/drv_lv/drv`, reflection `App.game`, `Game.Place/Blast/wave`; ~15 s/lượt khi Unity ở trước (`osascript activate`).
  Đổi `L17.json` → thoát Play, `ImportAsset` force, vào Play lại. Save gốc chép `/tmp/cb-save-bak-1819.json`, khôi phục cuối lượt.
- Lượt kế: (e) lời giải trụ giữa + trụ sau, (f) `hs` 29, (g) `cols` 3; mỗi bản 20 lượt; đạt 10/10 hai lần liền mới chốt, rồi L18.

## 2026-12-19 19:1x–19:4x BUILD (MERGED=3, chỉ notes): U-83 L17 thử (e') + K (−7, 12) — không bản nào hơn, giữ `6f13f4ba`
- Compile force 0 lỗi. Driver P+B dựng lại (history execute_code trống sau khởi động lại MCP): xem report §6. **z Unity = −z JSON**: đặt bom tự tay phải lật z (hoặc dùng `g.L.plan`, đã lật).
- (e') 5/7, K (−7, 12) cx 4: 14/18 OOPS nặng; mốc 9/10 (gộp 27/30). Lượt kế: (f) hs 29 / (g) cols 3 / (h) toà xanh 3 tầng, 20 lượt mỗi bản.
- Pipeline web: `node unity/tools/levelgen/build.js /tmp/cb-game.html /tmp/game-u.html 17`, `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/check.js …`, probe `/tmp/cbprobe/probe.js`, export `unity/tools/export-levels.js` (cùng NODE_PATH).
## 2026-12-19 PREP (29): không có việc mới — dừng
- STATE `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261219-185222-31048-7830` đã gộp sẵn (`1ad71995`).
- Việc Claude ready: **U-83 L17** (18/20, còn hướng e/f/g) cần đo Unity → lượt build. U-61c / U-97 / U-77d có code, chờ đo. U-74 chờ Lead; U-94a sau L30; U-98 blocked.

## 2026-12-19 PREP (30): không có việc mới — dừng
- Tag `cg-good-20261219-185222-31048-7830` đã gộp; STATE và QUEUE không đổi so với PREP (29). Việc Claude ready (U-83 L17 hướng e/f/g; đo U-61c / U-97 / U-77d) đều cần Unity → lượt build.

## 2026-12-19 PREP (31): không có việc mới — dừng
- Tag `cg-good-20261219-185222-31048-7830` đã gộp (Already up to date). ws-unity có thêm `59b3ebab`/`fc69df6c` (U-83 L17 (g)/(i) chỉ đo, chưa vào tag) → không gộp.
- U-83 L17 chờ Lead chọn hướng (bỏ toà xanh hoặc hạ tháp ~30 m, report §8). U-61c / U-97 / U-77d chờ đo Unity. U-74 chờ Lead; U-94a sau L30; U-98 blocked → lượt build.

## 2026-12-19 PREP (32): `U-83` L18 Gate Keep dựng web + xuất `L18.json` (`0edad361`, chưa Unity)
- STATE `commit_awaiting_verdict: none`, tag `cg-good-20261219-185222-31048-7830` đã gộp. Lead 16:4x cho PREP chuẩn bị levelgen L17–L20 → làm L18 (L17 chờ Lead chọn hướng, cần Unity).
- Đổi: `g7u.js` `g7uClockSpire` thêm `P.gate` (chỉ khi có cờ; L11/L16/L17 không đổi): 2×2 trụ góc `pw` 3 m key riêng `g7uGkPier`, xà `dk` 1.2, vòm nhọn + song sắt (decor), thân đá, lỗ châu mai + răng cưa thay mặt đồng hồ.
  `levels.js` slot 18: T (0, −2) 10×8, gh 13, hs 34 hh 5 rh 7; G1 (−11.5, −2) / G2 (11.5, −2) 7×10 ns 3 fh 4.2; `layer7 {keys [g7uGkPier], n 2}`, `rcKeep` (vết nứt web), base T `force: 1` (key không thuộc ladder), 28 TNT.
- Lời giải 3 đợt (15 TNT): 3+3 TNT hai trụ x+ → BLAST (nứt, 1.1 %) → lặp → T đổ +x đè G2 (73 %) → 3 TNT G1:z+ [1] → 98.8 %.
  Web: check 0 fail, đứng yên 0 bond, far 16.4 (pad 18), spread 20 TB 98.6 min 93.9. 1 đợt rải 28 TNT (4 trụ + 2 nhà gác) 8.8 % (trụ chỉ nứt).
  Cách khác: 6 TNT chỉ trụ x+ trước ×2 đợt + G1 → 99.1; đổ z+ (trụ trước) ra quảng trường 64.5 rồi G1 + G2 → 98.7 (18 TNT) → khó chỉ ở "nổ lại cùng trụ", không ép hướng.
  occ45 (info): ở 45° G2 (web) / G1 (unity-old) che trụ sau; trụ x+ trước lộ.
- Lượt build kiểm trên Unity (refresh force + vào Play lại vì JSON cache):
  1. Compile (không đổi C#). Mở L18 từ Home: dáng tháp cổng, vòm xuyên z, khung Plan x 0.05–0.95 y 0.10–0.90.
  2. `layer7`: sau đợt 1 trụ x+ còn ≈ ½ hp (Sim l7max/l7d), đợt 2 gãy; `waves` 3 = đúng 3 đợt của lời giải (đợt rải là thua) — xem có cần nới.
  3. Dấu hiệu nứt: Unity chưa port `rcKeep` (web lane D) → sau đợt 1 trụ trông y nguyên? Nếu vậy ghi việc art Gemini (tint/nứt theo `hp/l7max` cho key layer7), phiếu §8.
  4. P+B 3 đợt ≥ 10 lượt (lời giải mẫu ≥ 9/10, TB ≥ 88); bot thường/mù `U-97` nhắm 30–50 % thắng lần đầu. Bot > 50 %: pierTnt 3 → 4; < 30 %: hạ pierTnt hoặc thêm đợt.
- Pipeline: `node unity/tools/levelgen/build.js /tmp/cbwt/game.html /tmp/cbwt/game-u18.html 18`; probe từng đợt `/tmp/cbwt/probe/probe.js` (WAVES=json).

## 2026-12-19 PREP (33): `U-83` L19 Granary Wharf dựng web + xuất `L19.json` (`4c631af3`) + sửa `NetUp` (`5eaee227`) — chưa Unity
- Tag `cg-good-20261219-185222-31048-7830` đã gộp (Already up to date). L18 xong ở PREP (32) → làm L19 (Lead: PREP chuẩn bị levelgen L17–L20).
- **`Game.cs` `NetUp` (C#, cần compile):** trước đây mỗi khối keep có một rào 2.4 m dựng ở `y 1.2` (mặt đất). Rào của các khối phía xa, và của các khối tầng trên, mọc ngay trong toà xanh, nên collider tĩnh có thể đẩy tầng trệt (làm hỏng K ngay khi BLAST).
  Bản mới: gom khối keep thành từng toà (Bounds giãn 1 m chạm nhau thì gộp, kể cả `kbase`), mỗi toà một rào 2.4 × 0.3 m, cách mặt toà quay về bãi 0.75 m, dài hơn mặt đó 1 m. Mặt chọn theo `|dz|·ex ≥ |dx|·ez` (toà dài lộ mặt dài). Chỉ có collider, chưa có hình (như cũ).
- `g7u.js`: `g7uClockSpire` `P.hoist` (cửa bốc hàng gỗ trên cột giữa z+ mỗi đoạn; phòng đỉnh: cửa sập gỗ z+, lỗ thông gió tròn 3 mặt còn lại; mái hồi đá đen dọc z + chòi cần trục: dầm, ròng rọc, dây, bao hạt; bỏ tháp chuông nhọn/chóp nhỏ/chóp vàng). `g7uBrickHouse` `P.brittle` (key `g7uGwPier`/`g7uGwWall` = gạch shatter 3.5). Cả hai chỉ bật khi có cờ: L11/L15/L16/L17/L18 không đổi.
- `levels.js` slot 19: T (−11, −3) 8×9 cols 3 hs 33 hh 5 rh 7; W1 (0, −4) 8×10, W2 (9, −4.5) 7×9, ns 3 fh 5 brittle; K keep6 (2, **6**) floors 3 cx 5 cz 2 "the hospital" (lối đi W1–K **2.7 m**; phiếu ghi 3.5); pad (0, −1) r 18; `'*'` base `force: 1` (key cột kho không thuộc ladder); 22 TNT; ftip = bài học phiếu.
- Web (không có Net, vì web `netPlan` chỉ dựng rào theo trục x): check 0 fail, đứng yên 0 bond, far 17.3 (pad 18). Lời giải 4 TNT T:x+ [1] cho 98.5 % ở đợt 1, rải 20 lượt TB 96.9, thấp nhất 94.4 (20/20 thắng đợt 1). Đổ sai z+ (4 TNT) 51 %, K 0 %. Cột trước x+ [0] 3 lượt: 1/3 K 3 %.
  **K không Net trên web ≈ 0 %** (lối đi 3.7 m: 0/10; 2.2 m: 0.3 % ở 3/8) → web không tái hiện được mảnh văng. Phải đo trên Unity (maxFrag 60).
- Lượt build kiểm trên Unity (refresh force + vào Play lại vì JSON cache):
  1. Compile `NetUp`. Mở L19 từ Home: thẻ Unlocked Safety Net (`IntroDef net at 19`) hiện 1 lần, chip Net sáng, bấm BLAST dựng rào. Đếm GameObject "net" = 1, nằm ở z ≈ 6 − 2.3 − 0.75 ≈ 2.95, x ≈ −4.9…8.9. Toà xanh K 0 % sau 8 s đứng yên khi rào đã dựng (rào cũ có làm hỏng không thì so trên L15/L17 nếu tiện).
  2. Khung Plan x 0.05–0.95 y 0.10–0.90 (tháp 45 m + K). Dáng tháp nâng hạt: chòi cần trục nhô z+, cửa gỗ dọc thân.
  3. P+B lời giải 4 TNT T:x+ [1] **có Net** ≥ 10 lượt: 10/10 thắng, TB ≥ 90, K ≤ 1 %. **Không Net** ≥ 10 lượt: đích K TB 1–5 %, OOPS 2–4/10.
     Không Net mà K luôn 0 %: thu lối đi (K z 6 → 5.5 → 5), hoặc W hs cao hơn (ns 3 → 4). Luôn OOPS: nới (K z 6 → 7). Có Net mà K > 1 %: hạ W ns 3 → 2 (phiếu §8). Không đổi chiều cao rào.
  4. Bot thường (U-57) 80–90 % thắng lần đầu. Gemini kiểm phần nhìn của rào (hiện chỉ có collider, không thấy lưới thì người chơi không hiểu bài học → mở việc art, phiếu §8).
- Pipeline: `node unity/tools/levelgen/build.js /tmp/cbwt/game.html /tmp/cbwt/game-u19.html 19`; đo K từng lượt `/tmp/cbwt/p19/kp.js` (WAVES=json), biến thể `/tmp/cbwt/p19/var.js <tên> '<js sửa L>'`.

## 2026-12-19 PREP (34): `U-83` L20 Twin Spire Minster dựng web + xuất `L20.json` (`0d117c07`), sửa selector bid chữ+số, xuất lại plan L17/L18/L19 (`acb64744`) — chưa Unity
- STATE `commit_awaiting_verdict: none`, tag `cg-good-20261219-185222-31048-7830` đã gộp (Already up to date). Hai commit trên làm ở phiên PREP trước, lúc đó chưa kịp ghi notes; phần này ghi bù kế hoạch kiểm.
- **Lỗi đã sửa (`build.js`, chỉ công cụ web):** selector theo toà `"<bid>:<sel>"` chỉ nhận bid một chữ, nên `"M2:z+"`, `"G1:z+"`, `"W2:z+"`, `"W1:z-"` rơi về selector thường (lấy cột z nhỏ nhất của MỌI toà) → `plan` trong JSON đặt TNT sai toà. Giờ nhận `[A-Z][0-9]*`.
  Xuất lại: L17 `plan` 8 (đợt 2 giờ đúng M2 z+), web 99.4 %; L18 `plan` 15 (G1:z+ đúng), web 99.5 %; **L19 `plan` chỉ còn đợt 1 (4 TNT T:x+ [1])**, web 96 %: 7 TNT trong một đợt (khi W2:z+ đã đúng toà) làm OOPS bệnh viện trên web.
  ⚠ Số Unity L17 18/20 và 3/5 ở `test-20261219-1854` đo bằng `plan[4..7]` CŨ (đợt 2 đặt sai toà). Đo lại L17 bằng plan mới trước khi so.
- **L20 Twin Spire Minster (Boss đầu, `boss: true`, tier B, 30 TNT, `waves` 3, không thẻ giới thiệu):** 2 tháp đá kem 46 m (`g7uClockSpire` `P.minster`: cửa sổ nhọn tầng chuông, chóp đá đen thanh có gờ; W1 mang mặt tiền `P.rose`: bình phong, cổng giữa, cửa sổ hoa hồng) W1 (−5, 2) / W2 (5, 2); lòng nhà thờ gạch N (0, −10) 12×13 ns 4 (`g7uBrickHouse` `P.nave`: nóc dọc z, trụ bay); trường xanh K `keep6` (0, **14.5**) 4 tầng.
  Cờ `minster`/`rose`/`nave` chỉ bật ở L20: L11/L15–L19 không đổi hình.
  Bài: mặt đẹp z+ (nhìn thấy trước) là bẫy, đổ tháp lên trường = OOPS. Đúng là mặt sau z− (phải xoay camera): 4 TNT trụ giữa z− mỗi tháp → 2 chóp ngửa về sau đè lòng nhà thờ. Chỉ 1 tháp: lòng nhà thờ còn một nửa (suýt thắng).
  Web: check 0 fail; lời giải 8 TNT z− hai tháp (đợt 1) 96.8 %, rải 20 lượt TB 96.6, thấp nhất 94.7, K 0; đổ sai z+ OOPS 4/5. 12 TNT (thêm 4 TNT trụ hông N) trong một đợt → OOPS trường 1/5, nên `sol` = chỉ đợt 1 (`solW` giữ 2 đợt: đợt 2 = N:x± [0]).
- Lượt build kiểm trên Unity (refresh force + vào Play lại vì JSON cache):
  1. Compile (lượt này 0 đổi C#; `NetUp` từ PREP 33 vẫn chờ compile). Console sạch.
  2. **L17:** chơi lại bằng `plan` mới (đợt 1 = `plan[0..3]` trụ giữa x+ của T, đợt 2 = `plan[4..7]` M2 z+ đúng toà) ≥ 10 lượt; ghi số, so với 18/20 cũ (đo bằng plan sai). Nếu 10/10 hai lần liền → chốt.
  3. **L18 / L19:** theo PREP (32)/(33) ở trên; L19 `plan` giờ chỉ 4 TNT (đợt 1), đợt 2 W2:z+ người chơi tự đặt nếu cần.
  4. **L20:** mở từ Home → thẻ chọn booster Boss (`Overlays.PreLevel` boss), băng Boss + chip toà xanh (`KeepRules`). Khung Plan Phone 1080×1920: 2 chóp 46 m + trường z 14.5 trong x 0.05–0.95, y 0.10–0.90 (Plan nhìn từ z+, mặt tiền phía trước).
     Dáng: mặt tiền + cửa sổ hoa hồng giữa hai tháp, trụ bay dọc lòng nhà thờ, không mảnh nào lơ lửng; bond đứng yên 8 s = 0 gãy.
     P+B `plan` (8 TNT z− hai tháp, đợt 1) ≥ 10 lượt: 10/10 thắng, TB ≥ 90, K ≤ 5 % (`keepMax` 0.05). Đổ sai z+ 4 TNT/tháp ≥ 5 lượt: phải OOPS đa số. Một tháp: không đạt 85 %.
     Driver P+B chạm theo `plan` (vị trí thế giới) nên mặt sau đặt được không cần xoay; bot mù (U-97) chỉ chạm từ góc mở màn → thấp, đúng ý Boss (cổng phiếu L20 25–35 %), ghi số, không sửa vì thế.
     Lệch: Unity K > 5 % ở lời giải → dời K z 14.5 → 16 (pad r 18 còn chỗ?) hoặc giảm `shove` W 2.5 → 2; không đạt 85 % → `pierTnt` W 4 → 5. Đổ sai z+ không OOPS → K z 14.5 → 13.
- Pipeline: `node unity/tools/levelgen/build.js /tmp/cbwt/game.html /tmp/cbwt/game-u20.html 20`; probe `/tmp/cbwt/p20*/`.

## 2026-12-19 PREP (35): gỡ xung đột wt-claude ↔ ws-unity (`5c485e60`) — lý do các lượt Claude 22:xx "skip"
- STATE `commit_awaiting_verdict: none`. Gộp tag mới `cg-good-20261219-212501-22657-25707` → xung đột `levels.js`, `g7u.js`, `L18.json`: L18 Gate Keep có **hai bản dựng song song** (PREP 32 `P.gate` 2×2 trụ, vs lượt build `2db6868a`/`ef8562d5` `P.pierKey` 9 trụ đã PASS + skin `U-43` slot 18 dựa trên nó).
- Gỡ: **giữ bản ws-unity cho L18** (khối, `pierKey`, rules, lời thoại); bỏ đường `P.gate` (K18, `MEMBERS.g7uGkPier` tĩnh, vòm, lỗ châu mai). Giữ L19/L20 + màu đá `P.minster` (`tw/tp/td` qua `wc`).
- Xuất lại kiểm: **khối L17/L18/L19/L20 trùng hệt** bản trước gộp (diff JSON chỉ khác `plan`/`web`). L18 chỉ đổi `plan` đợt 3: G1:z+ giờ là trụ mặt trước G1 (i 57, z 3) thay vì mặt sau (i 56, z −7) — nhờ sửa selector ở `acb64744`; web 95.9 % (trước 97.5).
- `git merge-tree ws-unity HEAD` sạch → relay gộp được.
- Lượt build kiểm thêm (ngoài PREP 33/34): L18 P+B 3 đợt bằng `plan` mới (đợt 3 = `plan[6..8]` G1 trước) vài lượt, xác nhận vẫn thắng như `test-20261219-2125` (Đ2 81.3 %). Skin slot 18 không đổi (khối không đổi). Bỏ qua mục L18 ở PREP (32) — bản `P.gate` không còn.

## 2026-12-19 22:3x–23:3x BUILD (MERGED=10, PREP 32–35): compile + đo Unity L17–L20, 0 đổi code
- Compile force 0 lỗi (`NetUp` đã vào). Driver P+B mới: report `research-20261219-u83-L17-L20-unity.md` §1 (có `drv_net`; screenshot làm editor Pause → `isPaused = false`).
- L17 6/10 (plan đúng). L18 2/5 thắng Đ2, 3/5 chưa xong (G1 chết trước Đ3). **L19 0/10 không Net, 1/5 có Net; L20 1/5**: toà đổ cả khối lên K, hướng đổ Unity ngẫu nhiên (TNT gần tâm trụ). Thử L19 K z 8.5: 1/5 → trả lại.
- Lượt kế: L20 TNT mép z− trụ / thêm trụ; L19 W ns 2 hoặc K z ≥ 11; L18 plan Đ3 trỏ khối còn đứng. Mỗi bản ≥ 10 lượt.

## 2026-12-19 PREP (36): `U-83` L17 dựng lại theo concept (2) của Lead — tháp 30 m (`db413ebd`, chưa Unity)
- STATE `commit_awaiting_verdict: none`, tag `cg-good-20261219-212501-22657-25707` đã gộp (Already up to date). Report mới nhất `test-20261219-2125` PASS (L18 skin).
- QUEUE U-83: Lead 20:4x chọn hướng (2) cho L17, "chấm L18 xong → dựng lại L17 trong PREP". Làm việc đó.
- **Đổi:** `levels.js` L17 T = `g7uBrickHouse` (hx 4 hz 4.5 fh 5 **ns 5** → tường 25 m + mái 5 = **30 m**; `tw` gạch đỏ, mái `rc/rcD` đồng xanh, `vents [0]`), cùng chỗ (−4, −2), base T giữ `stiff-tip n 1 shove 2.5 pierTnt 3`. M1/M2/K/pad/24 TNT không đổi.
  Đợt 2 lời giải: 4 → **8 TNT quanh M2** (`M2:z+ [0]×2 [1]×2`, `M2:x+ [0]×2`, `M2:x- [0]×2`). Lý do: điểm = 0.6 khối lượng + 0.4 (1 − cao còn đứng / cao toà cao nhất); toà cao nhất giờ 30 m (trước 45), nên mẩu trụ M2 còn đứng mất nhiều điểm hơn (4 TNT chỉ z+: 1/20 dưới 85).
  `L17.json` xuất lại: 137 khối / 261 bond (trước 177 / 357), `plan` 12 (đợt 1 = `plan[0..3]` T:x+ [1]; đợt 2 = `plan[4..11]`). Phiếu U17 thêm ghi chú đổi concept.
- **Web (`/tmp/cbwt/p17/final.html`):** check 0 fail; đứng yên 0 bond; far 17.8 (pad 18), farT 16.6; plan 63.5 → 95.9; spread 20 **TB 92.4 min 85.2, 20/20 thắng 2 đợt**; K **0 %** ở đường +x (6 lượt) và đường −z (T:z- rồi M1:x-, 94–95 %).
  Sai z+ 4 TNT: OOPS 4/5 (K 5.4–94.6 %). Ca xấu giống lỗi Unity cũ: trụ góc trước T:x+ [0] ×4 đổ chéo +x+z → 62–98 %, K ≤ 0.2 %. Rải 12 TNT quanh chân hoặc 6 TNT cả mặt x+: tháp không đổ (4–7 %).
  Thử và bỏ: M2 `brittle` (TB 77), M1+M2 brittle (79), `*` pierTnt 1 (92.3 nhưng min 82), đợt 3 thêm (không chạy vì ≥ 85 là xong màn).
- **Skin:** `CityBackdrop` L17 (`isBreweryYard`) tô T theo key `g7uCsCore`/`g7uCsHead` (khối ClockSpire) → không còn khối đó; T giờ ăn nhánh skin chung theo bid (dòng ~2203). Việc art Gemini: skin lại T (gạch nhà ủ + mái đồng), không chặn đo gameplay.

### Kế hoạch kiểm L17 (lượt build Claude, Unity MCP; refresh force + vào Play lại vì JSON cache)
1. Compile (0 đổi C#). Mở L17 từ Home: tháp gạch 30 m mái xanh, M1 phải, M2 sau, toà xanh trước-trái; khung Plan Phone 1080×1920 trong x 0.05–0.95 y 0.10–0.90. Đứng yên 8 s: 0 bond gãy, K 0 %.
2. **P+B 20 lượt** (Lead): đợt 1 `L.plan[0..3]`, đợt 2 `plan[4..11]` (M2 còn chỗ; không thì 8 khối M2 đứng thấp nhất). Đích **20/20 thắng, TB ≥ 90, K ≤ 5 %**, ghi số OOPS + % đợt 1 + vùng sụp (mảnh T xa nhất về phía K).
3. Bài sai 4 TNT T:z+ [1] ≥ 5 lượt: phần lớn OOPS. Đường −z (xoay) 5 lượt: thắng, K ≤ 2 %.
4. Lệch: còn OOPS ở đường đúng → hạ T ns 5 → 4 (25 m) trước, rồi K (−8, 9) → (−9, 10) (pad); không đạt 85 sau đợt 2 → đợt 2 thêm `M2:z- [0]`. Không thắng nổi đợt 1 tháp (T đứng) → T pierTnt 3 → 2.
   Sau 2 lượt build vẫn < 10/10 → hướng (1) của Lead (bỏ toà xanh) + ghi NEEDS_REVIEW.
5. Bot thường/mù (U-97) chỉ ghi số, không chặn (Lead: đo dài sau L30).
- Pipeline: `node /tmp/cbwt/p17/var.js <tên> '<js sửa L>'` (slot 17 → `/tmp/cbwt/p17/<tên>.html`), `kp.js` đo K: `/tmp/cbwt/p19/kp.js`, chỗ còn đứng: `/tmp/cbwt/p17/probe2.js`.
- Sau commit: ws-unity có lượt build `b0e52c9a` (đang chấm, chưa vào tag → không gộp): L17 bản 45 m đo bằng plan đúng **6/10**, và "hướng đổ Unity ngẫu nhiên khi TNT gần tâm trụ" (L19/L20). Bản 30 m này thay L17 đó; nếu đường +x vẫn đổ lệch, thử đặt TNT về mép x+ của trụ giữa (driver chạm theo `plan`, xem report `research-20261219-u83-L17-L20-unity.md` §1) trước khi đổi bố cục.
- `git merge-tree ws-unity HEAD`: xung đột **chỉ `notes-claude.md`** (hai bên cùng nối cuối file sau PREP 35) → lượt build (WTCONFLICT=1) giữ cả hai đoạn: BUILD 22:3x của ws-unity rồi PREP (36) này.
- Commit phiếu **U21 Pilotis Tower** (`7cc24e65`, viết ở phiên PREP 22:2x, chưa commit) + README bảng lô L21–25 (mới L21). Chỉ tài liệu, không có gì compile. Gemini (đang idle chờ phiếu U21–25) có thể vẽ 3 PA U21. L22–L25 chưa viết: để PREP sau, ưu tiên sau khi L17/L19/L20 đạt trên Unity (Lead: lô trước PASS mới làm lô kế).
## 2026-12-19 23:3x – 20/12 00:4x BUILD (MERGED=5, PREP 36): L17 concept (2) đo Unity, dời toà xanh (`06b0227f`)
- Compile force 0 lỗi. Driver P+B 20 lượt (report `research-20261220-u83-L17-unity.md`): bản PREP 36 16/20, **2 OOPS Đ1**; T ns 4: Đ1 ~46 %, bỏ; **K (−9, 10) + pad r 19: 16/20 thắng TB 94.1, 0 OOPS, K 0 % 20/20**, 4 lượt quá plan ở 64–71 % (còn TNT). Khung đạt.
- Lượt kế (L17): đo bài sai 4 TNT T:z+ (còn OOPS không?) + đường −z; driver thêm đợt 3 thông minh hơn (chân phần còn đứng cao nhất, 4 TNT dồn 1 trụ) để xác nhận 4 lượt quá plan xong được. Rồi L19/L20 theo report 19/12 §4.
- ⚠ `execute_code replay` theo index: history đánh số cả lệnh đọc trạng thái → replay nhầm driver làm chạy 2 driver cùng lúc. Đọc trạng thái bằng `execute` mới.

## 2026-12-20 PREP (64): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- Repo chính lúc 11:01: QUEUE/handoff vẫn 09:49, NEEDS_REVIEW 08:41, report mới nhất vẫn U-97/U-61c/U-77d → không việc Claude ready; dừng.

## 2026-12-20 PREP (63): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- Repo chính lúc 10:57: QUEUE/handoff vẫn 09:49, report mới nhất vẫn U-97/U-61c/U-77d → không việc Claude ready; dừng.

## 2026-12-20 PREP (62): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- Repo chính lúc 10:52: QUEUE/handoff vẫn 09:49, NEEDS_REVIEW 08:41, report mới nhất vẫn U-97/U-61c/U-77d → không việc Claude ready; dừng.

## 2026-12-20 PREP (61): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- Repo chính lúc 10:47: QUEUE/handoff vẫn 09:49, NEEDS_REVIEW 08:41, report mới nhất vẫn U-97/U-61c/U-77d → không việc Claude ready; dừng.

## 2026-12-20 PREP (60): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- Repo chính lúc 10:42: QUEUE/handoff vẫn 09:49, NEEDS_REVIEW 08:41 (Lead chưa trả lời L19 a–d / L17), report mới nhất vẫn U-97/U-61c/U-77d (chờ Gemini test) → không việc Claude ready; dừng.

## 2026-12-20 PREP (59): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- Repo chính lúc 10:37: QUEUE/handoff vẫn 09:49, report mới nhất vẫn U-97/U-61c/U-77d (chờ Gemini test); U-83 chờ Lead (L17 chấm, L19 a–d), U-74 chờ Lead, U-98 blocked, U-94a sau L30 → không việc Claude ready; dừng.

## 2026-12-20 PREP (58): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff repo chính vẫn bản 09:49, report mới nhất U-97/U-61c/U-77d (awaiting test Gemini) → không việc Claude ready; dừng, chờ chấm.

## 2026-12-20 PREP (57): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- Repo chính: STATE 06:33, QUEUE/handoff 09:49, report mới nhất vẫn U-97/U-61c/U-77d (chờ Gemini test); U-83 chờ Lead (L17 chấm, L19 a–d), U-74 chờ Lead, U-98 blocked, U-94a sau L30 → không việc Claude ready; dừng.

## 2026-12-20 PREP (56): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- Repo chính lúc 10:17: handoff vẫn 09:49, report mới nhất vẫn U-97/U-61c/U-77d (chờ Gemini test); U-83 chờ Lead → không việc Claude ready; dừng.

## 2026-12-20 PREP (55): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- Handoff repo chính vẫn bản 09:49 (U-97/U-61c/U-77d chờ Gemini test), STATE 06:33, report mới nhất vẫn U-97; U-83 chờ Lead → không việc Claude ready; dừng.

## 2026-12-20 PREP (54): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff repo chính vẫn bản 09:49, report mới nhất vẫn U-97/U-61c/U-77d (awaiting test Gemini); U-83 chờ Lead (L17 chấm, L19 a–d) → không việc Claude ready; dừng.

## 2026-12-20 PREP (53): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff repo chính vẫn bản 09:49, report mới nhất vẫn U-97/U-61c/U-77d (awaiting test Gemini) → không việc Claude ready; dừng, chờ chấm.

## 2026-12-20 PREP (52): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff repo chính vẫn bản 09:49 (đã đọc ở PREP 51), report mới nhất U-97/U-61c/U-77d (đều awaiting test của Gemini) → không việc Claude ready; dừng, chờ chấm.

## 2026-12-20 PREP (51): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff repo chính 09:49: chỉ thêm U-97 → awaiting test (build 09:4x, 0 đổi game), handoff giao Gemini test U-97 + U-61c + U-77d. Còn lại như PREP 50 (U-83 L17 `b` awaiting test, L19 chờ Lead; U-74 chờ Lead; U-94a sau L30; U-98 blocked; U-77h/U-103/U-104 proposed) → dừng, chờ chấm.

## 2026-12-20 PREP (50): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE repo chính 09:36 chỉ đổi trạng thái: U-61c (09:3x) và U-77d (09:0x) → awaiting test; handoff 09:36 giao Gemini test cả hai. Còn lại như PREP 48 (L19 chờ Lead, U-74 chờ Lead, U-98 blocked, U-77h/U-103/U-104 proposed) → dừng, chờ chấm.

## 2026-12-20 PREP (49): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE.md / handoff.md / reports repo chính vẫn bản 09:05 (đã đọc ở PREP 48) → không việc Claude ready mới; dừng, chờ lượt build.

## 2026-12-20 PREP (48): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` (đã gộp ở PREP 45; `git merge` → Already up to date).
- QUEUE repo chính (09:05) không đổi: U-83 L17 `b` awaiting test, L19 chờ Lead (a–d); U-77d awaiting test; U-61c / U-97 có code, chờ đo Unity; U-74 chờ Lead; U-94a sau L30; U-77h/U-103/U-104 proposed; U-98 blocked → dừng, chờ lượt build.

## 2026-12-20 PREP (47): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` (đã gộp ở PREP 45) → không gộp gì.
- QUEUE repo chính: U-77d awaiting test (build 09:0x, ở ws-unity, chưa vào tag); U-83 L19 chờ Lead (a–d); U-97 có code, chờ đo Unity; U-74 chờ Lead; U-77h/U-103/U-104 proposed; U-98 blocked → dừng, chờ lượt build.

## 2026-12-20 PREP (46): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` (đã gộp ở PREP 45) → không gộp gì.
- Việc Claude: U-83 L17 bản `b` awaiting test, L19 chờ Lead; U-97 có code (PREP 23), chờ đo Unity; U-74 chờ Lead; U-77h/U-103/U-104 proposed; U-98 blocked → dừng, chờ lượt build.

## 2026-12-20 PREP (45): gộp `cg-good-20261220-061454-780-1506`, không có việc chuẩn bị mới (0 đổi game)
- STATE repo chính: `commit_awaiting_verdict: none`, tag mới `cg-good-20261220-061454-780-1506` → gộp, không xung đột (L17 bản `b` + uxtest L16–20 của Gemini + R&D hiệu năng). ws-unity có `U-77d` build (`89569d90`) chưa vào tag → wt chưa có, không làm lại.
- Việc Claude: U-83 L19 vẫn chờ Lead (a–d, dự phòng `/tmp/cbwt/exp-p42/`); L17 bản `b` đang awaiting test. `U-77h` (chip `"+"` PreLevel, từ uxtest L16–20) và `U-103`/`U-104` còn `proposed` → chờ Khai. U-74 chờ Lead; U-94a sau L30; U-98 blocked. → dừng, chờ lượt build.

## 2026-12-20 PREP (44): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-043649-780-7337` (đã gộp ở PREP 42) → không gộp gì.
- NEEDS_REVIEW L19 (03:5x) chưa có Lead trả lời. Dự phòng vẫn còn: `/tmp/cbwt/exp-p42/{a,b,c,d}/L19.json`, `/tmp/cbwt/exp-p43/{o,a,b,c}/L17.json`.
- Lượt build kế: theo kế hoạch kiểm PREP 43 (L17) và PREP 42 (L19, chỉ khi Lead đã chọn hướng). L21 chờ lô L16–20 PASS.

## 2026-12-20 PREP (43): 3 bản dự phòng L17 theo report −z (U-83, chỉ /tmp, 0 đổi game)
- STATE: `last_good_tag` vẫn `cg-good-20261220-043649-780-7337` (đã gộp ở PREP 42) → không gộp gì. ws-unity có build 05:4x (`e1ea28c4`, đo L17 −z, 0 đổi game) chưa vào tag.
- L19 (hướng a–d) và L17 (dịu hay giữ) đều chờ Lead (NEEDS_REVIEW 03:5x, 05:5x). Như PREP 42 cho L19, xuất sẵn L17 theo 2 đề xuất của report `research-20261220-u83-L17-negz-unity.md` §3, nền bản hiện tại (`06b0227f`; xuất lại bản gốc trùng từng byte `L17.json` → pipeline đúng):
  | bản | đổi | web check | plan Đ1 / Đ2 | spread 20 (TB / min) |
  |---|---|---|---|---|
  | `a` | K (−9, 10) → (−10, 12), pad r 19 → **21** (far 21.1; r 19 fail) | 0 fail, đứng yên 0 | 63.3 / 94.5 | 90.7 / 85.2 |
  | `b` | T `shove` 2.5 → 6 + `shoveAll: 1` (như L19/L20) | 0 fail, đứng yên 0 | 64.9 / 96.8 | 89.4 / 85.6 |
  | `c` | a + b | 0 fail, đứng yên 0 | 63.8 / 86.6 | 90.2 / 83.3 |
  File `/tmp/cbwt/exp-p43/<a|b|c>/L17.json` (web `/tmp/cbwt/pv/p43<x>.html`; gốc `exp-p43/o`). Web tất định: chỉ chứng minh "không hỏng", không đo được ngọn T văng.
### Kế hoạch kiểm (lượt build, chỉ khi Lead chọn "dịu L17")
1. Chép `/tmp/cbwt/exp-p43/<x>/L17.json` đè `Assets/Resources/Levels/L17.json`, refresh force + vào Play lại (JSON cache).
2. Khung Plan Phone 1080×1920: `a`/`c` dời K 2 m về camera + pad r 21 (camera lùi) → đo y dưới ≥ 0.10, x 0.05–0.95; toà T/M có nhỏ quá không (ảnh).
3. P+B đường chính T:x+ ≥ 10 lượt (đích 10/10, TB ≥ 90, K ≤ 5 %) + đường −z ≥ 10 lượt (OOPS 0, K chạm Đ1 bao nhiêu lượt; trước 5/12) + bài sai T:z+ ≥ 5 lượt (phải OOPS đa số, giữ bài học toà xanh). Driver dự phòng như report −z §1.
4. Thứ tự: `b` (không đổi bố cục/khung) → `a` → `c`. Đạt → sửa `levels.js` U17 khớp (`base.T: shove 6, shoveAll 1` / `keeps[0] x −10 z 12`, `pad.r 21`), xuất lại (phải trùng byte file /tmp), commit `unity: [U-83] L17 …`, cập nhật comment màn; `b`/`c` thêm NEEDS_REVIEW (lệch web↔Unity có chủ đích như L20).

## 2026-12-20 PREP (42): gộp `cg-good-20261220-043649-780-7337` + 4 bản dự phòng L19 theo 4 hướng Lead (chỉ /tmp, 0 đổi game)
- STATE repo chính: `commit_awaiting_verdict: none` → gộp tag (U-43 rào Net 3D + skin L19 của Gemini). Không xung đột. Bản đo L17 bài sai/−z (`45a0a62f`) còn ở ws-unity, chưa vào tag → wt chưa có.
- NEEDS_REVIEW L19 (03:5x) chưa có Lead trả lời. Để lượt build khỏi mất thời gian dựng, xuất sẵn cả 4 hướng report `research-20261220-u83-L19-unity-b2.md` §3 trên nền bản chính `s6allk10` (`f6100b14`: T shove 6 + `shoveAll`, K z 10, kho ns 2):
  | bản | đổi | web check | plan | kp có Net 4 lượt (pct / K %) |
  |---|---|---|---|---|
  | `a` | K `floors` 3 → 2 (124 khối / 237 bond) | 0 fail, đứng yên 0 | 98.2 | 95.8–98.5 / ≤ 0.4 |
  | `b` | T `hs` 33 → 25 (đỉnh T 38 → 30 m) | 0 fail, đứng yên 0 | 95.0 | 92.9–96.3 / 0 |
  | `c` | K z 10 → 12, pad r 18 → 19 | 0 fail, đứng yên 0 | 98.3 | 97.5–98.7 / ≤ 0.3 |
  | `d` | W1/W2 bỏ `brittle` | 0 fail, đứng yên 0 | 97.6 | 97.6–98.7 / ≤ 0.3 |
  File: `/tmp/cbwt/exp-p42/<a|b|c|d>/L19.json` (web: `/tmp/cbwt/pv/p42<x>.html`). Web tất định nên không phân biệt được OOPS; chỉ chứng minh "không hỏng".
### Kế hoạch kiểm (lượt build, chỉ khi Lead đã chọn hướng L19; chưa chọn thì làm L17/L18 như PREP 41)
1. Chép `/tmp/cbwt/exp-p42/<x>/L19.json` đè `Assets/Resources/Levels/L19.json`, refresh force + vào Play lại (JSON cache).
2. Khung Plan Phone 1080×1920: `c` dời K 2 m về camera → đo y dưới ≥ 0.10; `b` đo lại x/y (tháp thấp hơn).
3. P+B `plan` có Net ≥ 10 lượt (đích 10/10, TB ≥ 90, K ≤ 1 %), không Net ≥ 5 lượt (ghi OOPS). Ghi nguồn đập K như report b2.
4. Đạt → sửa `levels.js` L19 khớp (a: `keeps[0].floors: 2`; b: `T.hs: 25`; c: `keeps[0].z: 12`, `pad.r: 19`; d: bỏ `brittle: 1` ở W1/W2), xuất lại bằng exporter (phải trùng byte file /tmp), commit `unity: [U-83] L19 …`, cập nhật comment màn.
5. Lead cho phép thử nhiều hướng: thứ tự `c` → `d` → `a` → `b` (ít đổi concept nhất trước; `b` đổi dáng tháp → cần Gemini xem lại skin).

## 2026-12-20 PREP (41): gộp `cg-good-20261220-034615-780-636`, không có việc chuẩn bị được (0 đổi game)
- STATE repo chính: `commit_awaiting_verdict: none` → gộp tag (L19 `s6allk10` 17/20 đã PASS chấm, Gemini xác nhận 25/30). Không xung đột. Đoạn này đặt trước PREP 40 để không đụng đoạn BUILD ws-unity nối cuối file.
- Việc Claude: U-83 L19 chờ Lead chọn concept (NEEDS_REVIEW 03:5x); L17 bài sai T:z+ / đường −z và L18 đợt dự phòng driver đều cần Unity → lượt build. Còn lại như PREP 40.
- Lượt build kế: compile, rồi L17 (bài sai T:z+ ≥ 5 lượt, đường −z 5 lượt) và L18 (driver thêm đợt "khối chủ còn đứng thấp nhất"); L19 chỉ làm khi Lead đã chọn.

## 2026-12-20 PREP (40): gộp `cg-good-20261220-030043-780-24100`, không có việc chuẩn bị được (0 đổi game)
- STATE repo chính: `commit_awaiting_verdict: df6e240a` (L19 `s6allk10` 17/20, NEEDS_REVIEW) → KHÔNG gộp ws-unity; gộp tag tốt mới (U21 bản vẽ, skin L17 v2/L20, `_Crack` v2 của Gemini). Không xung đột. Đoạn này đặt trước PREP 39 để không đụng đoạn BUILD 03:1x ws-unity nối cuối file.
- Việc Claude: U-83 L19 chờ Lead (concept); L17 bài sai T:z+ / đường −z và L18 đợt dự phòng driver đều cần Unity → lượt build. U-61c / U-97 / U-77d có code, chờ đo. U-74 chờ Lead; U-94a sau L30; U-98 blocked. L21 (U21 gate0 đạt) chờ lô L16–20 xong (Lead: lô trước PASS mới làm lô kế).
- Lượt build kế: compile (đã có C# Gemini `CityBackdrop.cs`/`Fx.cs`/shader từ tag), rồi theo đoạn BUILD 03:1x.

## 2026-12-20 PREP (39): gộp `cg-good-20261220-021024-780-10309` + dự phòng L19 `shoveAll` (chỉ /tmp, 0 đổi game)
- STATE repo chính: `commit_awaiting_verdict: none` → gộp tag (L20 `shoveAll` 10/10 đã PASS). Không xung đột. wt giờ có cả `export-levels.js shoveAll` và L19 bản PREP 38 (`5cadab82`).
- Xuất lại L19 bằng exporter mới: **trùng từng byte** với `L19.json` PREP 38 (`shoveAll` không bật ở L19) → không cần commit JSON.
- **Dự phòng mới** (`/tmp/cbwt/exp-p39/<tên>/L19.json`, kho ns 2 như bản chính, nhóm T 46 deck):
  `s6all` = T `shove` 6 + `shoveAll: 1`, K z 8.5 (web plan 97.9 %); `s6allk10` = như trên + K z 10 (web plan 98.0 %).
  Chọn bản nào thì sửa `levels.js` L19 `base.T` (`shove: 6, shoveAll: 1`, và K z nếu k10) cho khớp, xuất lại, commit; ghi NEEDS_REVIEW như L20 (lệch web↔Unity có chủ đích).
### Kế hoạch kiểm L19 (thay bước 3 của PREP 38)
1–2 như PREP 38 (bản chính, có Net ≥ 10 lượt, đích 10/10 TB ≥ 90 K ≤ 1 %).
3. Còn OOPS có Net → thứ tự: `s6all` → `s6allk10` → `/tmp/cbwt/exp-p38/k10n2` (không shoveAll). Mỗi bản ≥ 10 lượt có Net + khung Plan (K z 10 dời về camera: đo y dưới ≥ 0.10). Ghi `frags` vùng K mỗi OOPS.
4. Vẫn không đạt → NEEDS_REVIEW concept L19 (Lead: 2 lượt build không đạt). Rồi L17 bài sai T:z+ / đường −z (việc tồn).

## 2026-12-20 PREP (38): `U-83` L19 kho thấp + toà xanh xa (`5cadab82`, chưa Unity) — đặt trước PREP 37 để không đụng đoạn ws-unity nối cuối file
- ws-unity có build `9f43711b` chờ chấm (L20 `shoveAll` 10/10) → KHÔNG gộp ws-unity/tag mới. wt chưa có `shoveAll` của `export-levels.js`; L19 bản này không dùng nó.
- Theo report `research-20261220-u83-L19-L20-unity.md` §3 hướng (a): OOPS L19 là K bị kho đổ xô/đè qua lối ~3 m, Net không cứu.
- **Đổi:** `levels.js` L19 W1/W2 `ns` 3 → **2** (15 m), K z 6 → **8.5** (lối ~5.5 m). T, TNT 22, `plan` (4 TNT T:x+ [1]) giữ. `L19.json` xuất lại: 133 khối / 253 bond.
- **Web:** check 0 fail, đứng yên 0 bond, far 17.9 (pad 18); plan 99.6 %; spread 20 TB 98.0 min 96.2; kp 4 lượt K 0–0.3 %.
- **Dự phòng** `/tmp/cbwt/exp-p38/k10n2/L19.json`: K z **10** + ns 2 (web plan 94.9, spread 20 TB 97.4 min 92.2). Chép đè vào `Assets/Resources/Levels/` khi bản chính còn OOPS; chọn thì sửa `levels.js` K z cho khớp rồi commit.
### Kế hoạch kiểm L19 (lượt build Claude; refresh force + vào Play lại vì JSON cache)
1. Compile (0 đổi C#). Khung Plan Phone 1080×1920: K dời 2.5 m về phía camera → đo y dưới ≥ 0.10 (x 0.05–0.95).
2. P+B `plan` **có Net** ≥ 10 lượt: đích 10/10 thắng, TB ≥ 90, K ≤ 1 %. **Không Net** ≥ 10 lượt: ghi OOPS (phiếu muốn 2–4/10; 0/10 cũng chấp nhận được nhưng ghi lại: bài Net yếu).
   Ghi mỗi OOPS: K dời hướng nào, có khối T/W trên nền K không, đếm `frags` trong vùng K (report §3 (b)).
3. Còn OOPS có Net → dự phòng `k10n2`; vẫn còn → T `shove` 6 + `shoveAll` (sau khi `9f128e09` vào wt) hoặc kho bỏ `brittle`. Không đạt sau lượt này → NEEDS_REVIEW concept L19.
4. Sau L19: L17 bài sai T:z+ ≥ 5 lượt + đường −z 5 lượt (việc tồn).

## 2026-12-20 PREP (37): `U-83` L19/L20 chống đổ ngược về toà xanh (`e886dfc9`, chưa Unity)
- STATE (repo chính): `commit_awaiting_verdict: 3756d9db` (L17 dời K, chờ Gemini chấm) → KHÔNG gộp ws-unity; gộp tag `cg-good-20261219-230239-780-9636` (`9228cd21`, xung đột chỉ notes: giữ cả đoạn BUILD 22:3x và PREP 36). L17 không đụng (đang chờ chấm).
- **Chẩn đoán (đọc `Sim.cs` Blast/Push/Go):** `Push` cho mọi khối trong bán kính một xung hướng ra xa TNT. TNT ở mặt z− (L20) / x+ (L19) của trụ nên xung đẩy thân tháp về **phía ngược** hướng đổ đúng (L20: về +z = về K), còn `shove` của luật tip (+ 0.2 s, chỉ vào deck) đẩy hướng đúng. Hai lực ngang ngửa → hướng đổ phó mặc nhiễu PhysX (đúng như report `research-20261219-u83-L17-L20-unity.md` §3). Web tất định, kể cả thêm nhiễu vận tốc ±0.5 m/s mọi khối sau BLAST (`/tmp/cbwt/p20/kpj.js`, `JIT=1.0`) vẫn 6/6 đúng hướng K 0 → web không tái hiện, chỉ kiểm "không hỏng".
- **Đổi (`levels.js` + xuất lại JSON):**
  - L20: W1/W2 `shove` 2.5 → **4** (JSON chỉ đổi `groups[].shove`, khối/bond/plan y nguyên). Web plan 98.8 %, spread 20 TB 97.1 min 95.8, K 0; đổ sai z+ 4 TNT/tháp: OOPS 3/3.
  - L19: T `shove` 2.5 → **4**, T z −3 → **−4.5** (thẳng hàng hai kho, xa K thêm 1.5 m; plan dời theo). Web plan 98 %, spread 20 TB 96.8 min 94.2, far 17.9 (pad 18).
- **Dự phòng đã xuất sẵn** (`/tmp/cbwt/exp-p37/<tên>/Lxx.json`, chép đè vào `Assets/Resources/Levels/` rồi refresh force + vào Play lại; nếu chọn thì sửa `levels.js` cho khớp rồi commit):
  `v20s6` (W shove 6, web 98.5 %), `v20n3` (lòng nhà thờ N ns 4 → 3, thấp ~5.5 m, shove 4; web 98.2 %, 188 khối), `v19wn2` (kho W ns 3 → 2 + T như bản chính; web 96.5 %, 133 khối).
### Kế hoạch kiểm (lượt build Claude, Unity MCP; refresh force + vào Play lại vì JSON cache)
1. Compile (0 đổi C#). Console sạch.
2. **L20** P+B `plan` (8 TNT z− hai tháp, Đ1) ≥ 10 lượt: đích 10/10 thắng, TB ≥ 90, K ≤ 5 %. Ghi hướng ngọn mỗi tháp (z Unity dương = đúng, về nhà thờ). Đổ sai z+ ≥ 5 lượt: phải OOPS đa số.
   Còn OOPS → thử `v20s6`; vẫn OOPS mà tháp ngả về sau rồi bật lại (đè lòng nhà thờ không sập) → `v20n3`. Mỗi bản ≥ 10 lượt.
3. **L19** P+B `plan` (4 TNT T:x+ [1]) **không Net** ≥ 10 lượt và **có Net** ≥ 5 lượt. Đích phiếu: có Net 10/10, K ≤ 1 %; không Net K 1–5 %, OOPS 2–4/10. Ghi T đổ lệch z hay kho bị đẩy sang K.
   Kho vẫn ngã sang K → `v19wn2`. Khung Plan L19 (T dời 1.5 m về −z JSON) vẫn trong x 0.05–0.95 y 0.10–0.90.
4. Nếu `shove` 4 cứu được L19/L20 thì L17 (nếu còn OOPS sau chấm) dùng cùng cách: T `shove` 2.5 → 4 trước khi dời bố cục.
5. L18: driver thêm đợt dự phòng "khối chủ còn đứng thấp nhất" thay vì sửa `plan` (report §4).
- Pipeline: `node /tmp/cbwt/pv/var.js <slot> <tên> '<js sửa L>'` → `/tmp/cbwt/pv/<tên>.html`; check/spread/export như cũ với `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib`; tâm khối sau đổ `/tmp/cbwt/p20/dir.js`.

## 2026-12-20 01:1x – 03:3x BUILD (MERGED=3, PREP 37): L20 đạt Unity 10/10 (`9f128e09`), L19 chưa (trả lại)
- Compile force 0 lỗi. Driver P+B viết lại (history `execute_code` trống; `SessionState drv_*` còn số cũ L17 → đặt lại trước). Report `research-20261220-u83-L19-L20-unity.md`.
- **L20:** PREP 37 (shove 4) 2/10. Chẩn đoán: tháp sụp tại chỗ, tầng chuông rơi ngược lên trường; `shove` web chỉ đẩy 1 deck y 5.7. Sửa: `export-levels.js` `shoveAll` (thêm khối trên deck vào `decks`, chỉ Unity) + shove 6 + trường z 16 + pad 19 → **10/10 TB 99.4 K ≤ 2.2**, bài sai 5/5 OOPS, khung đạt. Lệch web↔Unity có chủ đích → ghi NEEDS_REVIEW cho Lead.
- **L19:** PREP 37 không Net 2/8; + shoveAll không Net 1/10, có Net 3/9; + kho ns 2 có Net 3/10 → trả lại hết. Không khối T/W nào nằm trên nền trường khi OOPS → trường bị xô/đập (khe kho–trường ~3 m), Net không cứu. Lượt sau: K z 8.5 + kho ns 2; đếm `frags` vùng K; kho không giòn / shove kho x+. 2 lượt nữa không đạt → NEEDS_REVIEW concept.

## 2026-12-20 03:1x – 03:5x BUILD (MERGED=4, PREP 38/39): L19 `s6allk10` 17/20 (`f6100b14`), chưa đạt → NEEDS_REVIEW
- Compile force 0 lỗi. Driver P+B có Net viết lại (history trống), đo nguồn đập K bằng khoảng cách collider. Report `research-20261220-u83-L19-unity-b2.md`.
- PREP 38 2/10; `s6all` 10/16 (tường tầng 2 z+ của W1 đổ vào K); **`s6allk10` 17/20** (deck T / gạch rơi K tầng 2–3, trên Net) → commit, `levels.js` khớp, xuất lại trùng byte. Khung đạt.
- Lượt sau: chờ Lead chọn concept L19 (NEEDS_REVIEW). Không chờ được thì L17 bài sai T:z+ / đường −z, L18 đợt dự phòng driver.

## 2026-12-20 04:47–05:15 BUILD (MERGED=4, PREP 41): L17 bài sai/−z + L18 đợt dự phòng đo Unity (0 đổi game)
- Compile force 0 lỗi. Driver P+B viết lại (reflection `Place`/`Blast`/`wave`/`pct`/`coll`, `EditorApplication.update`, delegate giữ ở `AppDomain.SetData("drv")`). Report `research-20261220-u83-L17-L18-unity.md`.
- **L17:** sai z+ (4 TNT chân T (−7.55, 2.05) mặt z+) **6/6 OOPS Đ1** K 60–77.5 %. Đường −z (chân (−7.55, −6.05) mặt z−) 3 thắng 93–99 %, **2 OOPS** (K đã 5.0 % sau Đ1), 1 chưa xong (dự phòng dồn 1 khối M1 yếu).
- **L18:** `plan` 3 đợt + dự phòng → **6/6 thắng** TB 94.3, Đ1 0.6 % (layer7), không cần sửa màn.
- Lượt sau: L17 −z đo nguồn chạm K ≥ 10 lượt (khoảng cách collider); L19 chờ Lead.

## 2026-12-20 05:3x – 05:5x BUILD (MERGED=2, PREP 42): L17 đường −z nguồn chạm K (0 đổi game)
- Compile force 0 lỗi. L19 Lead chưa chọn → không đụng. Driver P+B viết lại (reflection `Place`/`Blast`/`wave`, `EditorApplication.update`, `AppDomain.SetData("drv")`), dò khối K hỏng mỗi khung + khối sống gần nhất. Report `research-20261220-u83-L17-negz-unity.md`.
- **L17 −z 12 lượt:** 9 thắng TB 95.6, 1 OOPS (K 85 % Đ1), 2 hết TNT (dự phòng driver yếu). K chạm Đ1 5/12; nguồn luôn ngọn T (spawn y 17–25 m). Gộp 18 lượt: 12 W / 3 OOPS.
- Lượt sau: chờ Lead (L19 hướng a–d; L17 dịu: K → (−10, 12) hoặc T shove 4–6 + `shoveAll`). PREP có thể xuất sẵn 2 bản L17 này vào /tmp để lượt build chỉ đo.

## 2026-12-20 06:0x – 06:2x BUILD (MERGED=1, PREP 43): L17 bản `b` đạt Unity (`6f033c27`)
- Compile force 0 lỗi. Lead chưa chọn L17/L19; đo `b` vì không đổi bố cục/khung/độ khó thiết kế, chỉ bỏ OOPS ngẫu nhiên. Report `research-20261220-u83-L17-b-unity.md`.
- Bẫy: chép JSON sau khi refresh → Play vẫn nạp bản cũ (3 lượt đầu là bản cũ). Luôn chép → refresh force → Play.
- **T:x+ 10/10 TB 96.9; −z 12/12 TB 95.8; K 0 % sau Đ1 cả 22; z+ OOPS 6/6.** `levels.js` U17 khớp, xuất lại trùng byte. NEEDS_REVIEW (`shoveAll`).
- Lượt sau: chờ chấm L17; L19 chờ Lead (a–d), `a`/`c` của L17 không cần.

## 2026-12-20 PREP (65): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- Repo chính: QUEUE/handoff vẫn 09:49, NEEDS_REVIEW 08:41, report mới nhất vẫn U-97/U-61c/U-77d. Claude ready: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (awaiting test / L19 chờ Lead) → không việc chuẩn bị được; dừng.

## 2026-12-20 11:1x PREP (66): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff vẫn 09:49, NEEDS_REVIEW 08:41, report mới nhất vẫn U-97/U-61c/U-77d. Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (chờ chấm L17 / L19 chờ Lead) → dừng.

## 2026-12-20 PREP (67): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff vẫn 09:49, NEEDS_REVIEW 08:41, reports 09:49 → như PREP (66). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (chờ chấm L17 / L19 chờ Lead) → dừng.

## 2026-12-20 PREP (68): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff vẫn 09:49, report mới nhất vẫn U-97/U-61c/U-77d → như PREP (67). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (chờ chấm L17 / L19 chờ Lead) → dừng.

## 2026-12-20 PREP (69): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff vẫn 09:49, NEEDS_REVIEW 08:41, report mới nhất vẫn U-97/U-61c/U-77d → như PREP (68). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (chờ chấm L17 / L19 chờ Lead) → dừng.

## 2026-12-20 11:3x PREP (70): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff vẫn 09:49, NEEDS_REVIEW 08:41, report mới nhất vẫn U-97/U-61c/U-77d → như PREP (69). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (chờ chấm L17 / L19 chờ Lead) → dừng.

## 2026-12-20 11:3x PREP (71): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff vẫn 09:49, NEEDS_REVIEW 08:41, report mới nhất vẫn U-97/U-61c/U-77d → như PREP (70). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (chờ chấm L17 / L19 chờ Lead) → dừng.

## 2026-12-20 11:4x PREP (72): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff vẫn 09:49, LOOP-CG không khác wt, report mới nhất vẫn U-97/U-61c/U-77d → như PREP (71). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (chờ chấm L17 / L19 chờ Lead) → dừng.

## 2026-12-20 11:4x PREP (73): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff/reports vẫn 09:49, NEEDS_REVIEW 08:41 → như PREP (72). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (chờ chấm L17 / L19 chờ Lead) → dừng.

## 2026-12-20 11:5x PREP (74): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff/reports vẫn 09:49 → như PREP (73). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (L17 chờ chấm / L19 chờ Lead) → dừng.

## 2026-12-20 11:5x PREP (75): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff vẫn 09:49, reports vẫn U-97/U-61c/U-77d → như PREP (74). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (L17 chờ chấm / L19 chờ Lead) → dừng.

## 2026-12-20 12:0x PREP (76): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff/reports vẫn 09:49 → như PREP (75). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (L17 chờ chấm / L19 chờ Lead) → dừng.

## 2026-12-20 12:1x PREP (77): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff/reports vẫn 09:49 (ws-unity: U-61c/U-97/U-77d awaiting test) → như PREP (76). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (L17 chờ chấm / L19 chờ Lead) → dừng.

## 2026-12-20 12:2x PREP (78): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff/reports vẫn 09:49 (U-61c/U-97/U-77d awaiting test) → như PREP (77). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (L17 chờ chấm / L19 chờ Lead) → dừng.

## 2026-12-20 12:3x PREP (79): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- QUEUE/handoff/reports trên ws-unity vẫn 09:49–09:50 (U-61c/U-97/U-77d awaiting test) → như PREP (78). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (L17 chờ chấm / L19 chờ Lead) → dừng.

## 2026-12-20 12:4x PREP (80): không có việc chuẩn bị mới (0 đổi game)
- STATE (06:33): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- ws-unity: QUEUE/handoff/reports vẫn 09:49–09:50 (commit mới nhất 12:21 chỉ là nhật ký lượt) → như PREP (79). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (L17 chờ chấm / L19 chờ Lead) → dừng.

## 2026-12-20 12:5x PREP (81): không có việc chuẩn bị mới (0 đổi game)
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- ws-unity: QUEUE/handoff/reports vẫn 09:49–09:50 (12:25 Gemini skip mcp-down, 12:26 chỉ nhật ký lượt) → như PREP (80). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (L17 chờ chấm / L19 chờ Lead) → dừng.

## 2026-12-20 13:0x PREP (82): không có việc chuẩn bị mới (0 đổi game)
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- ws-unity: QUEUE/handoff/reports vẫn 09:49–09:50 (12:30 Gemini skip mcp-down, 12:31 chỉ nhật ký lượt) → như PREP (81). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (L17 chờ chấm / L19 chờ Lead) → dừng.

## 2026-12-20 13:1x PREP (83): không có việc chuẩn bị mới (0 đổi game)
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- ws-unity: QUEUE/handoff/reports vẫn 09:49–09:50 (12:35 Gemini skip mcp-down, 12:36 chỉ nhật ký lượt) → như PREP (82). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (L17 chờ chấm / L19 chờ Lead) → dừng.

## 2026-12-20 13:2x PREP (84): không có việc chuẩn bị mới (0 đổi game)
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- ws-unity: QUEUE/handoff/reports vẫn 09:49–09:50 (12:40 Gemini skip mcp-down, 12:41 chỉ nhật ký lượt) → như PREP (83). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (L17 chờ chấm / L19 chờ Lead) → dừng.

## 2026-12-20 13:3x PREP (85): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- ws-unity: QUEUE/handoff/reports vẫn 09:49–09:50 (U-61c/U-97/U-77d awaiting test); mới chỉ có 12:46 `NEEDS_REVIEW automation Gemini không nạp MCP` (hạ tầng, ngoài vùng Claude) → như PREP (84). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (L17 chờ chấm / L19 chờ Lead) → dừng.

## 2026-12-20 13:4x PREP (86): không có việc chuẩn bị mới (0 đổi game)
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- ws-unity: chỉ thêm 12:50 Gemini skip mcp-down + nhật ký lượt; QUEUE/handoff/reports vẫn 09:49–09:50 → như PREP (85). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (L17 chờ chấm / L19 chờ Lead) → dừng.

## 2026-12-20 13:5x PREP (87): không có việc chuẩn bị mới (0 đổi game)
- STATE: `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261220-061454-780-1506` → `git merge` Already up to date.
- ws-unity: không commit mới từ 13:40; QUEUE/handoff/reports vẫn 09:49–09:50 → như PREP (86). Claude: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (L17 chờ chấm / L19 chờ Lead) → dừng.

## 2026-12-20 14:0x PREP (88): không có việc chuẩn bị mới (0 đổi game)
- STATE (ws-unity): `commit_awaiting_verdict: 8f3c42f9` (U-83 L21 Pilotis Tower, build Claude 13:27) → KHÔNG merge ws-unity; `git merge cg-good-20261220-061454-780-1506` Already up to date.
- ws-unity mới: test-20261220-1315 PASS (U-77d/U-61c/U-97 → done); U-83 L21 awaiting test. Claude còn: U-74 (chờ Khai xem U-70), U-94a (sau L30), U-83 (L21 chờ chấm; L22 nên đợi verdict L21 để không chồng commit chưa chấm) → dừng.

## 2026-12-20 14:1x PREP (89): U-107 thùng đỏ nổ thứ cấp — code xong, chờ compile/kiểm (commit `3416a2e5`)
- Merge `cg-good-20261220-132815-1192-6673` (L21 PASS) vào wt; ws-unity đang chờ chấm `40fd5fad` (chỉ tài liệu) → không merge ws-unity.
- Web (`city-blast/pipeline7/base-1811.html`): `failMember` 14800–14802 (`def.volatile` → `p = b.P` trước fragment, `later(0.12 + 0.11*fuelQueue++, cookOff)`), `cookOff` 14805 (`blast(p, {std, dmg 200, radius 3.0, imp 6000}, noUpg, cause "fuel")`), nhánh fuel trong `blast()` 14953 (rung nhẹ trauma +0.22, flash/ring nhỏ đỏ, bụi đen, tiếng `fuel_cookoff`, KHÔNG hitStop/screenFlash). Thùng không ra mảnh (đã có ở Unity `Fragment`).
- Đổi `Sim.cs`: tách lõi `Blast` thành `Boom(origin, dmg, I0, R)` (TNT gọi với `L.tnt*`, giữ `firedAt`/`firstBoomT`/`onBoom` như cũ — hành vi TNT không đổi); thêm `CookOffLater` gọi trong `FailMember` + `FailRaw` (lấy `b.P` trước `Fragment`), `CookOff` → `Boom(p, 200, 6000, 3.0)` + `onFuel`; `fuelQueue`/`fuelBooms` về 0 ở `Clear()`; không nổ khi `!live` (pre-settle). Cook-off không thêm vào `firedAt` (chỉ TNT).
- Đổi `Game.cs`: `sim.onFuel = OnFuel` → `debris.Spall`, `Fx.I.Blast(o, R*0.55, 1, #3A3433, 0.6)`, `rig.SmallBoom(0.22)`, `Sfx("boom", 0.45)`, haptic `boom`; không hitStop/flash/caption.
- Kiểm lượt build: (1) `refresh_unity` force 0 lỗi; (2) L25 (đang là màn cũ có 4 thùng) 1 TNT sát thùng → thùng nổ sau ~0.12 s, thùng kề nổ chuỗi (đọc `sim.fuelBooms`), nhìn fx/tiếng; (3) hồi quy L1–5 P+B từ Home (0 thùng → không đổi); (4) **màn khác có thùng: L26 (3), L27 (3), L28 (7), L34 (4)** — trước đây thùng chỉ biến mất, giờ nổ: đo lại BotBench/P+B các màn này trước–sau, lệch nhiều thì ghi report (đây là sửa cho đúng web, không chỉnh số). (5) Kiểm Game không chốt hết đợt trước khi cook-off muộn nổ (hàng 7 thùng: trễ tới ~0.8 s).
- NEEDS_REVIEW (đề xuất): Unity chưa có tiếng `fuel_cookoff` ("fwoomp" mềm, không tiếng nổ giòn) → tạm `boom` 0.45; nếu cần tiếng riêng là việc AudioMan (Claude) hoặc Gemini (âm/art) — Lead chọn.

## 2026-12-20 14:2x PREP (90): U-77h huy hiệu chip booster — code xong, chờ compile/kiểm (commit `3cbc0fb7`)
- Merge `cg-good-20261220-134850-1192-18102` (U-83 phiếu L22–25 PASS) vào wt. U-107 (`3416a2e5`) vẫn chờ compile/kiểm như PREP (89). L22–25: `gate0 U22..U25` 0/1 (chờ Gemini U-106) → chưa dựng. U-100d đụng `ProjectSettings/` → không làm ở PREP (lượt build, có Unity).
- Đổi `Game.cs`: `PrePaid` vẽ chip bằng `Have(k)` (kho + `paid[k]`) thay `Boosters.Stock(k)`; trong `Chip()` nhánh Net và chip `armed` cũng `Have()`; dấu `Save.D.Intro(key).f = 1` dời lên trước nhánh `net` (trước đây Net trả sớm, không lưu dấu). Các chỗ vẽ sau `Spend` (NetUp, Ball hết lượt, Sky) giữ `Stock` vì phần trả trước đã tiêu → `Have == Stock`.
- Kiểm lượt build (Khai cần TRƯỚC/SAU): (1) `refresh_unity` force 0 lỗi; (2) chụp TRƯỚC trên ws-unity cũ hoặc dựng lại từ ảnh `L20-boss-banner.png`/`L20-ball-swing.png` → `unity/mac-shots/u77h-demo/before-*.png`; (3) đặt kho Ball = 1, vào L20 (Boss) chọn Ball ở PreLevel → chip vàng hiện `1` (không phải `+` xanh) → `after-*.png` cùng góc; lặp với Net (màn có keep, vd L19) và Sky; (4) vung đủ 2 lượt Ball → chip về kho thật (0 → `+`, đúng); (5) Net: xoá save, bấm chip Net một lần ở L19 → `Intro("net").f == 1`, lần sau không ép bấm lại; (6) hồi quy L1–5 P+B. Ghi đường dẫn ảnh vào DAILY, trạng thái U-77h → "chờ Khai xem trước/sau".

## 2026-12-20 15:0x PREP (91): U-110 TNT lơ lửng / bị che — code xong, chờ compile/kiểm (commit `468c1ea6`)
- STATE ws-unity: `commit_awaiting_verdict: 53b414b1` (U-107/U-77h) → KHÔNG merge ws-unity; merge `cg-good-20261220-143602-1192-22935` vào wt. QUEUE mới (a32d91e4, chưa vào wt): U-110 ƯU TIÊN, U-109 ready (Claude).
- Nguyên nhân lơ lửng (đọc code): `PickAt` raycast trúng **BoxCollider** của member (`Sim.MakeBody`, collider luôn là hộp `h*2`), còn hình người chơi thấy có thể nhỏ hơn hộp: vòm/mái cong/mái prism (decor `kd`, `def.hide` tắt mesh hộp), thùng trụ `cyl`. Chạm vào góc hộp trống → TNT ngồi trên mặt hộp vô hình = lơ lửng.
- Đổi `Game.cs`: `Tap` gọi `SitOnLook(m, ref point, ref normal)` trước `Place`: (a) tia camera→điểm chạm, lấy mặt hiện hình đầu tiên của chính member (raycast tam giác Möller–Trumbore trên mọi `MeshFilter` con có `MeshRenderer.enabled`, mesh readable, cache đỉnh/tam giác theo Mesh; pháp tuyến qua ma trận nghịch-chuyển vị, quay về phía nhìn); (b) tia trượt hình → tia từ điểm chạm về tâm bounds hình; (c) không có mesh hiện → giữ như cũ. Chỉ chạm của người chơi; `PlacePlan` (P+B) và `BotBench.Place` KHÔNG đổi → số bench không đổi. Không thêm collider (vật lý không đổi).
- Bị che: thêm quad `ghost` con của `art` (theo FitArt), vật liệu `MakeTntGhostMat()` = `UI/Default`, ảnh tnt, màu `(1,0.42,0.36,0.5)`, `unity_GUIZTestMode=Always`, queue 3049 (ngay trước ảnh thật 3050): TNT nhìn thấy → ảnh thật phủ kín bóng (không đổi gì); phần bị khối che → chỉ còn bóng đỏ mờ. Không raycast mỗi khung. Hình là placeholder cho U-111 (Gemini thay material/shader, logic giữ ở Claude). `UI/Default` không tìm thấy → không có bóng (an toàn).
- Kiểm lượt build: (1) `refresh_unity` force 0 lỗi; (2) L14 vòm + L8 + L21: chạm 20 điểm khó (đỉnh vòm, mép vòm sát góc hộp, mái prism, cạnh khối, thùng trụ L25) → đo khoảng cách `charge.world` tới mesh hiện (≤ 0.18 m + ε), 0 quả lơ lửng; chụp trước (ws-unity cũ / revert tạm) / sau vào `unity/mac-shots/u110-demo/`; (3) xoay camera ra sau toà → bóng đỏ mờ hiện đúng chỗ TNT, nhìn thẳng thì TNT y như cũ (so ảnh L1–5 Plan trước/sau: không viền đỏ quanh ảnh tnt; nếu mép mềm lộ đỏ → hạ alpha bóng hoặc dùng `_Cutoff`); bóng không đè HUD; (4) Count 3-2-1/nổ: bóng mất cùng TNT; (5) hồi quy L1–5 P+B (không đổi vì PlacePlan không qua SitOnLook) + chạm tay L1 bài học (double-tap vẫn nổ); (6) build iOS: kiểm `UI/Default` có trong Always Included Shaders (mặc định có), không thì thêm qua Lead (ProjectSettings ngoài vùng PREP). (7) Profiler: 1 lần chạm trên member decor lớn (L20/L21) < 2 ms.

## 2026-12-20 15:2x PREP (92): U-109 haptic web → Unity — code xong, chờ compile/kiểm (commit `6c341e23`)
- Nguồn web: `index.html` "haptics2 facade" (= `src/haptics2/haptics2.js`, thiết kế `docs/HAPTICS-V2.md`) + glue (`src/haptics2/glue.js`). Bảng `HAP`/`LADDER_HAP` trong `pipeline7/base-1811.html` là mẫu `navigator.vibrate` cũ của SFX — trên web đã bị facade chặn (facade giữ `navigator.vibrate`, "SFX hap patterns are inert"), nên port theo facade. iOS web đi đường Capacitor `impact/selection/notification` = `UIImpactFeedbackGenerator` & co → plugin dùng đúng các generator đó, KHÔNG cần Core Haptics để giống web (NEEDS_REVIEW nếu Khai vẫn muốn Core Haptics).
- File mới: `Assets/Scripts/Haptics.cs` (`WebHaptics : IHaptics`, bảng 50 sự kiện giữ nguyên số: pri/cd/cdKey/focus/solo/cap/capGroup mat 4/s/perWave/absorbs/afterFocus/rumble ≤300 ms khi Reduce motion; ngân sách 10 hit/s, pri≥3 tối đa 8, cách ≥40 ms, nudge ≤2×40 ms; Runner ẩn DontDestroyOnLoad tick mỗi khung, vào nền huỷ hit đã hẹn), `Assets/Plugins/iOS/CBHaptics.mm` (`cbHapImpact/Selection/Notify`), Android `Vibrator` theo `WEB_MS` (L10 M20 H40 S6 OK[15,50,25] W[25,60,25,60,20]), Editor chỉ ghi `Log` (bật `WebHaptics.Verbose` để in). `IHaptics` thêm `Play(evt, lv, delayMs, stretch)`, `Cancel`, `NewWave`, `Reset`; `StubHaptics` bỏ.
- Bảng map Unity ↔ web (glue):
  | chỗ Unity | trước | nay (web) |
  |---|---|---|
  | `Game.Begin` | — | `Reset()` (hg level), Hard/Boss banner → `hard_intro` |
  | `Game.Place` | `stacked`/`place_tnt` (không có trong bảng) | `place_tnt` / `place_stack` / `place_stack3` (TNT chưa nổ trong 1.5 m) |
  | chạm toà giữ (TNT, Ball, Sky) | `protected_warn` | `protected_tap` |
  | BLAST không có TNT | — | `invalid` |
  | `Fire` | `blast_press` | `blast_press` + `NewWave` + nhóm chồng (union 1.5 m) |
  | nổ | `boom_first` / `boom` (không có trong bảng) | `boom_first` (+25 ms) hoặc `boom_stack_head`; đầu nhóm khác `boom_stack`; còn lại `boom_follow` M, L từ quả thứ 4 |
  | thùng đỏ (U-107) | `boom` | `fuel_cookoff` |
  | vỡ khối (BreakSound, khi Boom/Settle/Booster) | — | `mat_wood/steel/brick/glass`, nghiền → `pancake` (H nếu đáy < 6 m; Unity không có `floor`) |
  | toà giữ bị hại > ½ hạn mức | — | `protected_warn` 1 lần/đợt |
  | groan / timber / timber_catch / pass_cross | như cũ | như cũ |
  | về Plan đợt sau | — | `wave_ready` |
  | Rescue +TNT | — | `rescue` |
  | chọn booster | — | `booster_arm` |
  | Ball | — | `ball_swing`, `ball_impact` / `ball_impact_steel` |
  | Sky | — | `sky_marker`, `sky_impact` |
  | xu bay (Overlays, App) | tick mỗi xu | tick xu lẻ 1,3,5… (< n−1), `coin_last` |
  | thua | `lose` | `lose` / `lose_rule` (OOPS) |
  | nút Play Home | `ui_tap` | `play_tap` (ui_tap chờ 1 khung để bị thay, như "claim" 25 ms của web) |
  | công tắc Vibration | — | bật → `toggle_on`, tắt → huỷ hết |
  - Không port (Unity không có hook/tính năng): `protected_near` (web toast "Careful…" khi vòng nổ chạm toà giữ), `street_warn`, `auto_fuse`, `combo_tier`, `tutorial_ok`, `remove`, `mat_concrete` từ va chạm mạnh. Mảnh xu debris khi rơi vẫn `coin_tick` (cap 8).
- Kiểm lượt build: (1) `refresh_unity` force 0 lỗi; commit `.meta` mới của `Haptics.cs`, `Plugins/`, `Plugins/iOS/`, `CBHaptics.mm` (import: chỉ iOS); (2) Play L1 P+B và L8, đọc `((WebHaptics)Services.Haptics).Log` + `Drops` qua `execute_code`: thứ tự `blast_press H/M/H` → `boom_first H,H,M,L` (~25 ms sau nổ) → `boom_follow`… → `timber H H H` cách 80 ms, ≤10 hit trong 1 s bất kỳ, không hit nào trong cửa sổ solo TIMBER; (3) Settings tắt Vibration → Log không thêm; bật → `toggle_on`; (4) L20 Ball / Sky (nếu có) có `ball_*`/`sky_*`; (5) build iOS (chỉ khi Lead/Khai cho): Xcode compile `CBHaptics.mm` 0 lỗi, `UIKit` sẵn; Android: manifest còn `VIBRATE`; (6) hồi quy L1–5 P+B 5/5 (haptic không đổi vật lý).

## 2026-12-20 15:4x PREP (93): U-83 L22 Shell Hall — dựng web + xuất xong, chờ đo Unity (commit `020ad3a5`)
- Merge `cg-good-20261220-145426-1192-1113` (U-107/U-77h PASS) vào wt. U-106 xong (`gate0 25/25`) → L22 mở khoá. U-110 (`468c1ea6`), U-109 (`6c341e23`) vẫn chờ compile/kiểm như PREP (91)/(92).
- Dựng (`unity/tools/levelgen/g7u.js`, `levels.js` slot 22, phiếu `unity/levels-gd/U22`, PA1):
  - **T** tháp khách sạn = `g7uPilotis` thêm `P.bal` (dải ban công + kính ngang thay lưới lam, mái có khung biển TRỐNG; màu K22). Mặc định giữ nguyên → **L21 xuất lại giống từng byte** (đã `cmp`). (−7, −4), 9 × 13 m, tầng trệt 6 m, 2×3 cột bê tông, `stiff-tip reach 1.1 pierTnt 2 shove 3` (như L21).
  - **S** `g7uShellHall` (mới): bệ 4 m khung mở 3×3 trụ bê tông (tường là decor qua `openSkin`, sàn hp ×0.5), 3 vỏ sò = lõi ẩn `g7uShCore` (bê tông ×0.14, shatter 3) mặc `dome` trắng nghiêng +x + dome kính bên trong. (8, −5), `weak-tip pierTnt 2`. Bản đầu bệ là tường `cpan` → T đè xong bệ còn đứng (S 46 %); khung mở → S 100 %.
  - **F** `g7uFerry` (mới): tầng trệt 4×2 cột bê tông mở 5.5 m, tầng gạch 7 m (tường `bkw` + dải kính), 5 mái răng cưa `prism` (decor). (−4, 11.5), 12 × 6 m, `stiff-tip reach 1.6 pierTnt 3 shove 2`.
  - **Lệch phiếu (cần Lead biết):** phiếu ghi F `BaseRule n 3` — web chỉ có n 1/2 (`BASE` levels6 v15), nên giữ giá 6 TNT bằng **pierTnt 3 × 2 cột kề** (không thêm tính năng). F thu từ 16 × 7 (−4, 12) → 12 × 6 (−4, 11.5) và T z −3 → −4: (a) góc mục tiêu xa nhất ≤ 17.7 m (bản 16 m: 19.6 m FAIL), (b) cột trước x+ của T (T:6) bị F che ở góc 45° khi F lệch +x.
  - **`wslv: 1` trong level:** web có màn cũ cũng tên "Shell Hall"; `main/wslv.js` vá theo TÊN (sol `A:z+` + 2 toà giữ keep6 trường/bệnh viện) → cờ này bỏ qua. Màn khác sau này trùng tên web cũ cũng phải đặt cờ này.
- Web (`check.js` / `spread.js` / probe): 118 khối, 255 bond, đứng yên 8 s 0 bond; khối lượng T 82 · S 7 · F 11 %; **đợt 1 (4 TNT T) 78.1 % thua sát** (T 100, S 100, F 0 — đúng bài "chừa bom cho F"); **đợt 2 (3+3 TNT F:z+ [1],[2]) 96.3 %**; spread 20 lượt (2 đợt) TB **95.2** min **91.3**; 1 TNT mỗi cột T x+ & F z+ (7 TNT) **0 %**; dồn 16 vào T + 6 rải F **79.7 % thua** (dải 75–84 ✓); 2+2 trên F (pierTnt 3) F không đổ; occ45 "web": cột bài học T:5/T:6 lộ, F z+ lộ hết; "unity-old": T:6 bị F che (thông tin, như L21).
- Lời giải mẫu 10 TNT / 22 (45 %); phiếu ghi mẫu 14–16 gồm cả phí thử của người chơi — bot thường trên Unity sẽ nói dải TNT dùng thật.
- **Kiểm lượt build (Unity):** (1) `refresh_unity` force (L22.json mới, không đổi C#) + restart Play (level JSON cache); (2) khung Plan Phone 1080×1920: T 60 m + S + F trong x 0.05–0.95, y 0.10–0.90 (F đặt +z gần camera — nếu tràn đáy/trái thì dời F z 11 hoặc pad); (3) đứng yên 8 s 0 bond; (4) 1 TNT/cột (7) < 30 %; (5) P+B ≥ 10 lượt nhiều đợt (BotBench `solW`: đợt 1 T 4, đợt 2 F 6): 10/10 thắng, TB ≥ 90; (6) bẫy dồn 16 vào T → 75–84 %; (7) bot thường ≥ 10: 80–90 % thắng lần đầu, TNT dùng (báo số); nếu > 90 % → F pierTnt 3 → 4 (8 TNT), < 80 % → F `reach` / khoảng cột trước khi đổi pierTnt; (8) occ45 Unity góc mở: T:5/T:6 và F z+ [1]/[2] phải thấy được; (9) phê: T đổ nguyên khối đè vỡ 3 vỏ sò, F khuỵu ra bến; perf đỉnh render < 3 ms; (10) hồi quy L1–5 P+B. Skin `CityBackdrop` slot 22 (chưa có nhánh) là việc Gemini U-43 sau PASS.

## 2026-12-20 16:3x PREP (94): U-83 L23 Teal Curtain — dựng web + xuất xong, chờ đo Unity (commit `2342f3de`)
- Không merge gì mới (wt đã có `cg-good-20261220-145426-1192-1113`). U-110 (`468c1ea6`), U-109 (`6c341e23`), L22 (`020ad3a5`) vẫn chờ kiểm như PREP (91)–(93). U-100d bỏ qua ở PREP: chỉ sửa `ProjectSettings/` (ngoài vùng PREP) → làm ở lượt build nếu Lead cho.
- Dựng (`g7u.js`, `levels.js` slot 23, phiếu `unity/levels-gd/U23`, PA1):
  - **G** = `g7uPilotis` thêm `P.gx/gz/split` (lưới cột, mặc định 2×3 / [1,1]) + `P.curt` (K23: sảnh kính tối lùi 1.6 m, vách kính xanh ngọc mỗi ô lõi + nan đứng ~2 m + cột góc nhôm + băng nhôm mỗi 4 tầng 3.1 m, đỉnh vát lên −x 3.2 m + giàn đèn `lit`). (0, −6), 16 × 10 m, tầng trệt 7 m, 4×2 cột 1.4 m (x −7.3/−2.4/2.4/7.3, cách 4.9 m), thân tới 60.5 m, đỉnh ~64 m. Mặc định giữ nguyên → **L21, L22 xuất lại giống byte** (đã `cmp`).
  - **A, B** = `g7uBrickHouse` thêm `P.flat` (mái bằng decor: tấm, lan can, 2 hộp máy) + `brittle` (như L19), 3 tầng × 5 m = 15 m, tường gạch `#C8684A`, quoin kem, mái kem; A (−5.6, 9) 7 × 10 m, B (2.8, 9) 7.2 × 10 m.
  - **Lệch phiếu (Lead cần biết):** (1) `BaseRule n 3` không có trên web (n 1/2) → `stiff-tip reach 1.1` (chỉ 2 cột KỀ cùng hàng) `pierTnt 3` → 6 TNT/đợt như phiếu; (2) A, B hẹp hơn và lệch trái (phiếu A −6 / B 6.5, 9 m): bản phiếu thì B che cột bài học z+[2] ở góc 45° và góc B 17.8 m > 17.7; bản đầu A (−6.6) chỉ sập 59 %; (3) `brittle` → trụ A/B key `g7uGwPier` nên web KHÔNG gắn luật tip cho A/B ("1 base groups"): A/B chỉ vật lý; 1 TNT mỗi trụ trước × 2 → A/B 100 %; 2 TNT 1 trụ → 11 %.
- Web: 115 khối, 245 bond, đứng yên 8 s 0 bond; khối lượng G 85 · A 8 · B 8 %; **lời giải đợt 1 (3+3 G:z+[2],[3]) 93.7–99.8 %** (G 100, A 70–95, B 61–100); spread 20 TB **92.3** min **86** (20/20 ≥ 85); cặp z+[0][1] 91–99 %, [1][2] 94.8 %; **bài sai**: cột cách 1 ([1][3], [0][2]) 0.8 %, góc (z+[3] + z−[3]) 0.8 %, 1 TNT × 8 cột 0 %, 2 TNT × 4 cột z+ 0 % (pierTnt 3 — bẫy "rải"), rải 24 khắp nơi 6–10 %, 2 cột kề mặt sau z− → đổ −z 78 % thua (bãi trống); 3 rồi 3 ở 2 đợt (cột chết đợt trước vẫn tính cặp) 82 % → đợt dọn. **Lưu ý:** 2 TNT/cột đợt 1 + 1 TNT/cột đợt 2 → 0 % (máu không cộng dồn đủ trên web) — xem Unity có giống không; bot casual có thể kẹt ở đây.
- occ45 góc "web": lộ G:5–8 (z+[2] = G:6, z+[3] = G:8, + hàng sau x+); z+[0]/[1] khuất sau B (occInfo, có chủ đích); "unity-old" 4/8 (thông tin).
- **Kiểm lượt build (Unity):** (1) `refresh_unity` force (C# không đổi; L23.json mới) + restart Play (cache JSON); (2) **khung Plan Phone 1080×1920**: G 64 m + A + B trong x 0.05–0.95, y 0.10–0.90 — đỉnh 64 m là cao nhất tới nay (L21 60 m đo y 0.88); tràn → `hs 60.5 → 57.4` (bớt 1 tầng) / `crown 3.2 → 2`, báo Lead; (3) đứng yên 8 s 0 bond (tháp 64 m, sàn đế); (4) bài sai: cột cách [1][3] / góc / 2 TNT × 4 cột → G không đổ (< 45 %); (5) P+B ≥ 10 lượt nhiều đợt (`solW`: đợt 1 6 TNT G:z+[2][3], đợt 2 dọn A/B 4): 10/10 thắng, TB ≥ 90; nhớ z Unity = −z JSON khi tự đặt bom; (6) bot thường ≥ 10: 80–90 % thắng lần đầu, báo TNT dùng (phiếu 67–80 %); > 90 % → `pierTnt 4` (8 TNT); < 80 % → reach 1.6 / xem bẫy 2+1; (7) occ45 Unity góc mở: z+[2]/[3] thấy và chạm đặt được; (8) phê: G gập nguyên khối về +z đè A + B, kính (Fx kính là việc Gemini nếu thiếu); perf đỉnh render < 3 ms (506 decor); (9) hồi quy L1–5 P+B. Skin `CityBackdrop` slot 23 là việc Gemini sau PASS.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u23.html 21,22,23`, `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/{check.js,spread.js,../export-levels.js} /tmp/game-u23.html 23 [20]`; probe `/tmp/cbprobe23/probe.js <html> 23 q1.js` (bài sai từng toà).

## 2026-12-20 16:5x PREP (95): sửa FAIL `08c47617` (U-110 lõi ẩn L22) — code xong, chờ compile/kiểm (commit `d213dbc4`)
- STATE ws-unity: `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261220-153751-1192-12395` → merge tag đó vào wt (`548ad85d`). Lô build `08c47617` bị Gemini FAIL (`reports/test-20261220-1625.md`) và trả về `cg-pre-20261220-155757`: U-109, L22 khung/P+B, L1–5, bóng ghost, L8/L25 đều PASS; chỉ lỗi U-110 lõi ẩn L22. Các commit PREP (U-110 `468c1ea6`, U-109 `6c341e23`, L22 `020ad3a5`, L23 `2342f3de`) vẫn trong wt, sẽ gộp lại. Cherry-pick `.meta` của lượt build (`d14d1e92` → `f2c4e6d4`: `Haptics.cs`, `Plugins/`, `Plugins/iOS/`, `CBHaptics.mm` chỉ iOS) để GUID giữ nguyên.
- Nguyên nhân (đúng như Gemini): `SitOnLook` thoát sớm khi khối không có mesh hiện riêng; L22 vỏ sò có 12 lõi `g7uShCore` (`def.hide`) mà chỉ 2 lõi mang `kd` dome → 10 lõi bị bỏ qua, TNT lơ lửng tới 2.6 m.
- Đổi `Game.cs`: `SitOnLook(ref Member m, …)` trả `bool`. Khối không có mesh hiện → `LookBuilding(m)`: gom mesh hiện của mọi khối cùng `bid` (sống, không anchor/keep); (a) tia camera như cũ; (b) tia từ điểm chạm về **tâm hộp của chính lõi** (trong vỏ), tầm `dc + 0.25·span` (không vươn tới tường xa của toà); trúng mặt của khối q → TNT gắn vào **q** (khối vẽ mặt đó, đi cùng hình khi đổ). Cả hai trượt → `false` → `Tap` không đặt gì (chạm khoảng không cạnh vỏ, như raycaster mesh của web). Khối có mesh riêng: y như cũ. Cả toà không có mesh nào: y như cũ. `LookHit` thêm `out bestI`; `lookOwn` song song `lookMf`. `PlacePlan`/BotBench không đổi.
- Kiểm lượt build: (1) `refresh_unity` force 0 lỗi; (2) L22 lặp đúng ca Gemini: `App.PlayLevel(21,true,true)`, `Game.Tap(676,822)` → TNT nằm trên dome (≤ 0.18 m + ε tới mesh hiện) hoặc không đặt; quét lưới 20×36 như Gemini, đo khoảng cách tới **mọi** mesh hiện trong cảnh (không chỉ mesh của khối trúng): 0 điểm > 0.30 m; đếm số chạm bị từ chối (nếu > ~30 % số chạm vỏ sò → nới r2 hoặc thêm tia về tâm bounds mesh toà); (3) L8 mái chóp, L25 thùng: như lượt trước (không đổi đường mesh riêng); (4) L14/L21/L23 vài chạm thường: không bị từ chối nhầm; (5) bóng ghost, U-109, L1–5 P+B hồi quy như `test-20261220-1625.md`; (6) chú ý: TNT đổi host sang khối vẽ dome → `stacked` và `pierTnt` đếm theo host mới (S là `weak-tip pierTnt 2` trên trụ bệ, lõi vỏ không phải trụ → không ảnh hưởng luật).
- L22 còn mở (report build `research-20261220-u109-u110-u83L22-unity.md` §5): trên Unity T sụp tại chỗ rồi đổ về camera đè nát cả S và F → bài "chừa bom cho F" mất (dễ hơn phiếu). Chưa sửa ở PREP (cần đo Unity: web đổ +x đúng). Lượt build: thử dời F xa vùng sụp (z 11.5 → 14, giữ khung) hoặc tăng `shove` +x cho T, đo `w2` F còn ≥ 80 % sau đợt 1.

## 2026-12-20 17:0x–17:3x BUILD (MERGED 14): kiểm U-110 sửa FAIL, U-109, L22, L23 trên Unity
- Compile 0 lỗi. U-110 lõi ẩn L22: ca Gemini 2.642 → 0.000 m, lưới 0 điểm > 0.30 m. L23 đạt không sửa (P+B 10/10 Đ1 TB 96.1, bài sai ≤ 0.8 %, bot thường 8/10, khung y ≤ 0.879). L22: T đè F 6/6 → `shove 6 + shoveAll` (`99638485`), P+B 10/10 TB 98.8, 7/10 giữ F, bot thường 8/10; đợt 1 = 84.9 % sát ngưỡng → NEEDS_REVIEW. L1–5 10/10 + BotBench 50/50. Report `reports/research-20261220-u110-u109-u83L22-L23-unity.md`.
- Driver P+B lượt này: execute_code (codedom) closure trên `EditorApplication.update`, delegate ở `AppDomain.SetData("drv")`, log `SessionState "drv"`; cấu hình `lv:runs:split[:hosts]` (split = số TNT plan đợt 1; hosts = chỉ số khối cho bài sai, đặt tại tâm khối lệch 0.5 m về camera). Sau thoát Play phải gửi lại code (domain reload); trong cùng phiên dùng `execute_code replay`.
- Game view: trong execute_code `Screen.width` là cửa sổ editor; dùng `cam.pixelWidth/Height` (1080×1920). BotBench.Start để editor Pause: gọi `EditorApplication.isPaused = false` sau đó, và tải lại màn trước khi đo Plan (Pause giữa Build → toà sập 1/255 bond khi bỏ Pause).
- Lượt build kế: U-111 nối `CityBlast/TntXray` vào bóng TNT (`MakeTntGhostMat`, cách 2 `_VisibleStrength 0`), ảnh L14 xoay + L1–5 nhìn thẳng; rồi L24 Civic Steps (PREP dựng web trước).
## 2026-12-20 17:5x PREP (96): U-83 L24 Civic Steps — dựng web + xuất xong, chờ đo Unity (commit `55516792`)
- Không merge gì mới (wt đã có `cg-good-20261220-153751-1192-12395`, STATE `commit_awaiting_verdict: none`). U-110 sửa FAIL (`d213dbc4`), U-109, L22, L23 vẫn chờ kiểm như PREP (91)–(95).
- Dựng (`g7u.js`, `levels.js` slot 24, phiếu `unity/levels-gd/U24`, PA1):
  - **C** = `g7uPilotis P.civic` (K24): (3, 0), 10 × 14 m, tầng trệt 7 m trên **3 × 4 cột** bê tông (10 cột chu vi; hàng x− 4 cột z −6.3/−2.1/2.1/6.3), lõi ẩn tới 57 m + mái đua dày 2.8 m (decor) → đỉnh ~60 m, đồng hồ trơn mặt x+ (`clockFace`, không số/tên). Tường đặc z+ / z− / x+ tầng trệt là **decor gắn vào cột gần nhất theo nửa nhịp** (chạm tường = TNT lên cột đó, như raycast web); mặt x− hở, sảnh tối lùi 1.6 m.
  - **S** bệ cầu thang đá = `P.steps [6, 9, 10, 3]`: 3 bậc × 3 khúc (9 khối `g7uStep`, đá rỗng ×0.2, shatter 4), x 8–14, z ±9, cao 10 m, **thuộc C, nhóm bond riêng `296`** (không dán vào C). Luật đế web lấy chúng làm **skin tầng trệt của C** (`groups[C].skin` = 9, đã kiểm trong JSON) → khi sàn C đổ, S bị nghiền theo (không còn mẩu 10 m ăn điểm chiều cao). S che hết hàng cột x+.
  - **O1** (−12.5, 0) 7 × 7 m 18 m, **O2** (−9, 7.5) 7 × 7 m 16 m = `g7uPilotis P.office` (K24o, 2 × 2 cột 1 m, sảnh kính, mái đua mỏng). Mặc định builder giữ nguyên → **L21/L22/L23 xuất lại giống byte** (đã `cmp`; skin mặc định đổi `K21.*` → `KP.*`, với L21 KP = K21).
  - Luật đế: C `stiff-tip reach 1.1 shove 3 pierTnt 3` (2 cột KỀ cùng hàng = 6 TNT), O1/O2 `stiff-tip reach 1.6 pierTnt 3`. Stock 24, tier H, 3 đợt.
- **Lệch phiếu (Lead cần biết):** (1) `BaseRule n 3` không có trên web → `pierTnt 3 × 2 cột kề` như L22 F / L23; (2) **camera Unity xoay theo nấc ¼ vòng (chỉ 4 góc chéo, `CameraRig` swipe)**: bố cục phiếu O1 (−11, −4) / O2 (−11, 7) che **cả hai** góc chéo sau (occ45 lật trục: 0/4 cột x− thấy ở −x+z và −x−z) → bài học không nhìn thấy. Dời O1 ra sau thẳng hàng tâm (−12.5, 0), O2 (−9, 7.5): **góc −x−z thấy 3/4 cột x− (cặp bài học [1][2] lộ)**, góc −x+z bị O che (có chủ đích, 1 góc sau là đủ); (3) đỉnh 60 m thay 62 (khung: L21 60 m đo y 0.88); (4) "TNT dùng ~90 %" của phiếu không đạt: đường đúng 6/24 TNT thắng ngay đợt 1 (cú "phê" thưởng cho người tìm ra mặt sau); độ khó nằm ở đường sai tốn bom (dưới).
- Web (`check.js` / `spread.js` / probe `/tmp/cbprobe24/q2.js`): 122 khối, 257 bond, đứng yên 8 s 0 bond (drift 0.011); khối lượng C 85 (gồm S) · O1 8 · O2 7 %; **lời giải đợt 1: 3+3 TNT C:x− [1][2] → 96.6–98.3 %** (C 100, O1 88, O2 100); spread 20 TB **99.0** min **96.5**; **bài sai:** cặp z+ (thấy ngay lúc mở) → C đổ +z ra đường **78.2 %** (O còn nguyên), rồi O1+O2 x− 3+3 mỗi toà (12) → 99.4 % (đường sai thắng được với 18 TNT, dư 6); **12 TNT vào bệ đá S → 4.7 %**, rồi z+ 6 → 77.9 %, rồi 6 cho 1 toà O → **84.2 % thua sát** (đúng "hết bom cho 2 khối sau"); rải 24 mặt thấy được 1 đợt (12 bệ + 12 z+) **78.2 %**; 2 góc z+ (không kề) 2.2 %; 2 TNT × 2 cột x− **0 %**; O trước C: 6 TNT O2 → 4 %. Exporter ghi `web` dừng ở pha `settle` sau 12 s (O lắc lâu) — chỉ là bản ghi, check 14 s ra `done`.
- **Kiểm lượt build (Unity):** (1) `refresh_unity` force (C# không đổi; L24.json mới thay "Library") + restart Play (cache JSON); (2) **khung Plan Phone 1080×1920**: C ~60 m + S + O1 + O2 trong x 0.05–0.95, y 0.10–0.90; tràn → `hs 57 → 54` / `cor 2.8 → 2`, báo Lead; O1 nằm sau C ở góc mở (xem có lộ mép không — phiếu §8); (3) đứng yên 8 s 0 bond; (4) **xoay ¼ vòng ×2 tới góc −x−z** (trong Unity là góc khác dấu do mirror z — tìm góc thấy hàng cột trần): cột [1][2] thấy và chạm đặt được; đếm cột thấy ở cả 4 góc; (5) P+B ≥ 10 lượt nhiều đợt (`solW`: đợt 1 6 TNT C:x− [1][2], đợt 2 O1/O2 x− 12): 10/10 thắng, TB ≥ 90; nhớ z Unity = −z JSON; (6) Unity luật đế: S (skin) bị nghiền khi sàn C đổ (đếm 9 khối `g7uStep` chết / rơi sau đợt 1; còn đứng → điểm mất ~7 %); (7) bài sai: cặp z+ → < 85 % sau đợt 1; 12 vào bệ + z+ + 6 → < 85 %; (8) **bot thường 4 góc (U-93) ≥ 10: dải Khó 30–50 % thắng lần đầu**; > 50 % → stock 24 → 22 hoặc O pierTnt 4 (đường sai 6 + 16); < 30 % → nới che O2 (z 7.5 → 8.5) hoặc thêm cửa vòm hông z− (phiếu §8); bot không xoay (moi) phải thua 60–84 %; (9) phê: C ngả −x nguyên khối đè O1 + O2, bậc đá vỡ; perf đỉnh render < 3 ms (826 decor — nhiều nhất tới nay: đếm draw call); (10) hồi quy L1–5 P+B. Skin `CityBackdrop` slot 24 là việc Gemini sau PASS.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u24.html 21,22,23,24`, `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/{check.js,spread.js,../export-levels.js} /tmp/game-u24.html 24 [20]`; probe `/tmp/cbprobe24/probe.js <html> 24 q2.js` (bài sai), `q3.js` + occ45 lật trục (che góc sau).

## 2026-12-20 18:xx PREP (97): U-83 L25 Tram Depot — dựng web + xuất xong, chờ đo Unity (commit `279f4d37`)
- STATE `commit_awaiting_verdict: none`, `git merge cg-good-20261220-153751-1192-12395` → đã cập nhật (không có gì mới). U-110 sửa FAIL (`d213dbc4`), U-109, L22, L23, L24 vẫn chờ kiểm như PREP (91)–(96). U-107 (thùng nổ Unity) đã PASS → L25 đo được.
- Dựng (`g7u.js`, `levels.js` slot 25, phiếu `unity/levels-gd/U25`, PA1):
  - **D** = `g7uPilotis P.tram` (K25): (−8, 0), 9 × 9 m, **2 × 2 cột** bê tông 1.4 m cao 10 m, lõi ẩn 5 đoạn tới 52 m, lưới lam, đồng hồ trơn x+ và z+, mái: lan can + 4 chân + **bể nước vuông 6.2 × 8 m** (decor) → đỉnh ~62 m. `stiff-tip reach 1.1 shove 3 pierTnt 2` (như L21).
  - **Thùng đỏ** = khối `tank` của web (prop, volatile, `bond none`, luật đế bỏ qua prop) do part thêm (`P.drums`, hàm `drums()`), **1.6 × 2.0 m** (web `L.tanks` 0.9 × 1.2; ART muốn r ≥ 1.1 nhưng chính toạ độ cụm của ART cách nhau 1.5 m → chọn đường kính 1.6). D: 2 cặp sát 2 cột x+ (tâm x −2.1, z ±2.95 / ±4.65, khe tới cột 0.6 m). R: 1 cặp ở trụ x+ z+ (z 15.4). Thùng mang `bid` D / R (L25 cũ: `null`) — Unity bỏ qua prop ở điểm / khung / Debris; `LookBuilding` (U-110) có gom mesh thùng nhưng tia chỉ quanh lõi ẩn ≥ 10 m nên không với tới.
  - **Y** = `g7uBrickHouse P.saw 3` (mái răng cưa prism + kính xanh, cửa vòm tối z+/x+), `brittle` (như L19/L23: không luật đế, chỉ vật lý), 10 × 8.5 m, 12 m + răng cưa 3.6 m. **R** = `g7uBrickHouse` 9 × 6 m, 2 tầng + mái hồi 5 m = 15 m, `weak-tip pierTnt 2`.
  - `wslv: 1` (web có màn cũ "Tram Depot": `wslv.js` thay cả màn theo tên — bản đầu xuất ra màn cũ 416 khối).
  - **Lệch phiếu (Lead cần biết):** Y (10.5, −2.75) thay vì 12 × 16 ở (7, −2), R (−5.5, 11) 9 × 6 thay vì (−6, 12) 12 × 6: occ45 góc "web" — Y phiếu che cột x+ z− + 2 thùng, R che cột x+ z+; góc R phiếu cách gốc 19.2 m > 17.7. Bản mới: occ45 "web" chỉ che hàng x− (chủ ý). Khối lượng D 75 · Y 14 · R 11 % (phiếu 50/32/18).
- Web (`check.js` 0 fail / `spread.js` / probe `/tmp/cbprobe25/q1.js`, `q2.js`): 74 khối, 132 bond, đứng yên 8 s 0 bond (drift 0.004); **lời giải đợt 1 = 3 TNT** (1 mỗi cột x+ D + 1 trụ R cạnh thùng) → 6 thùng nổ, **92 %** (D 100, Y 62, R 100); spread 20 TB **89.7** min **85.7** (20/20 ≥ 85); 1 TNT 1 cột x+ → 2 thùng nổ, D đứng (1.3 %); không dùng thùng: cặp z+ 2+2 → D đổ +z đè R 81 % (thắng đợt 2); cặp x− 2+2 → D đổ −x ra bãi trống 70.6 %; 1 TNT × 4 cột 76.6 %; D rồi R ở 2 đợt 92.5 %; Y trước rồi D 100 %. Màn dạy (`noForce`): mọi đường đều thắng trong 2 đợt.
- Lời giải mẫu 3 / 22 TNT (14 %) — thấp hơn phiếu (8–10): thùng làm phần lớn việc (như L21 §5 "miễn nếu thùng làm phần lớn việc — báo số"). Nếu bot thường > 90 % thắng lần đầu (dự kiến): phiếu §8 — bỏ cụm thùng R trước khi đổi kho.
- **Kiểm lượt build (Unity):** (1) `refresh_unity` force (C# không đổi; L25.json mới thay bản cũ) + restart Play (cache JSON); (2) **khung Plan Phone 1080×1920**: D ~62 m + Y + R + 6 thùng (CameraRig bỏ prop khi lấy khung — cặp thùng R ở z 15.4 nằm ngoài mép R 1.4 m: đo riêng) trong x 0.05–0.95, y 0.10–0.90; tràn → `hs 52 → 49` / `tank [6.2, 6]`, báo Lead; (3) đứng yên 8 s 0 bond, **0 thùng tự nổ** (`fuelBooms == 0`); (4) thẻ "New: Barrels" hiện trước màn (Economy `barrels` at 25, noForce) — phiếu §8: câu gợi ý "Blast one to trigger a chain boom!" trái luật tự khám phá → ghi cho Lead/Gemini, không sửa ở đây; (5) 1 TNT cạnh 1 cặp thùng D → 2 thùng nổ ≤ 0.3 s (`fuelBooms` 2), cột gãy?; (6) P+B ≥ 10 lượt nhiều đợt (`solW`: đợt 1 3 TNT, đợt 2 Y 2): 10/10 thắng, TB ≥ 90; (7) không dùng thùng (cặp z+ 2+2) ≥ 5 lượt vẫn thắng trong số đợt; (8) bot thường ≥ 10: 80–90 % thắng lần đầu, TNT dùng (báo số); (9) phê: chuỗi 6 thùng nổ đỏ to, D đổ +x nguyên khối 10/10 (nếu Unity D chỉ sụp tại chỗ như L22: thử `shove` 3 → 5 / `shoveAll`, rồi báo).
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u25.html 21,22,23,24,25`, `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/{check.js,spread.js,../export-levels.js} /tmp/game-u25.html 25 [20]`; probe `/tmp/cbprobe25/probe.js <html> 25 q2.js`.

## 2026-12-20 18:4x–19:1x BUILD (MERGED 4): kiểm L24 Civic Steps + L25 Tram Depot trên Unity — đạt, không sửa
- Compile 0 lỗi. L24 khung x 0.177–0.827 y 0.150–0.868, đợt 1 6 TNT C:x− 10/10 TB 99.9; bot mù moi 10/10 · thường 6/10 · giỏi 10/10. L25 khung x 0.205–0.799 y 0.211–0.877, fuelBooms 0 lúc đứng yên, P+B 3+2 10/10 TB 95.3 (7/10 đợt 1); bot mù 10/10 cả 3. L1–5 5/5. Report `reports/research-20261220-u83-L24-L25-unity.md`; NEEDS_REVIEW độ khó L24/L25.
- `L.plan` của L24 = 18 TNT (C 6 + O1 6 + O2 6), không phải 6: đo bài học bằng split 6 (driver cfg `lv:runs:split`, đợt 2 đặt phần còn lại).
- Driver: phải gọi `EditorApplication.QueuePlayerLoopUpdate()` mỗi editor update khi Unity ở nền (không có thì ~1 fps, 1 lượt > 3 phút); có thì ~6 fps, ~40 s/lượt.
- Chưa đo (lượt sau / Gemini): bài sai L24 (cặp z+, 12 vào bệ S) trên Unity, 9 khối bậc S bị nghiền, xoay góc −x−z bằng tay, draw call L24; thẻ "New: Barrels".
- Lượt kế: chờ chấm L24/L25; PASS → thêm `U-77-L21-25 | gemini | ready`, rồi phiếu + dựng lô L26–30 (PREP).
## 2026-12-20 19:xx PREP (98): U-85c nối bộ âm web (`0a5caf3c`) + U-112 L14-v2 bản thử (`55c76dbb`) — chưa compile/đo Unity
- STATE `commit_awaiting_verdict: none`, wt đã chứa `cg-good-20261220-153751-1192-12395` → không có gì để merge. U-110 sửa FAIL (`d213dbc4`), U-109, L22–L25 vẫn chờ kiểm như PREP (91)–(97).
- **U-85c (`0a5caf3c`):** chép 19 `sx_*.wav` (bản Gemini xuất, `run/web-sfx-u85c/`, md5 trùng bản `.wt/gemini`) vào `Assets/Resources/Audio/`; `AudioMan.Awake`: sau `Synth()` duyệt `clips` key `sx_*`, `Resources.Load<AudioClip>("Audio/" + k)` có thì thay (Synth là dự phòng). Chưa có `.meta`.
  **Kiểm:** (1) `refresh_unity` force → Unity sinh 19 `.meta` → commit chúng; đặt importer theo report Gemini §1.3 (Vorbis 0.70; `DecompressOnLoad` < 1 s, `CompressedInMemory` ≥ 1 s; mono giữ) — không bắt buộc; (2) Play: `AudioMan.I` có 19 clip `sx_*` là clip asset (không phải `AudioClip.Create`: tên clip = tên file, `clip.loadType`), Console 0 lỗi; (3) chơi L1 nghe tap / place / đếm / nổ / sập / xu / sao (so `demo-web-collapse-unity-mix.wav`); quá to/nhỏ thì ghi lại, không sửa `vol` trong `Game.cs` ở lượt này; (4) L1–5 P+B hồi quy (âm không đổi vật lý).
- **U-112 L14-v2 (`55c76dbb`), `Assets/Resources/Levels/L14v2.json` (L14.json KHÔNG đổi; `LevelData.Slots` bỏ qua "14v2"):**
  - V = `g7uDomeOpera` (0, 0), 13 × 13 m, `cl 3 cs 1.3`: tầng trệt 8 m = **4 cụm trụ góc, mỗi cụm 3 × 3 cột gạch `bk` 1.28 m** (cụm 3.9 m, hp 70 như gạch thường), 4 cửa vòm mở 5.2 m (chỉ có dải đầu vòm trắng là decor trên sàn), `chp 1` (lõi thân/trống/vòm hp 70 thay ×8), `dkK 1` (sàn 600 thay ×4). Luật đế V **`none`** (physics quyết). Thân + trống + vòm như v1 (đỉnh 40.3 m).
  - 4 dãy nhà gạch N / E / S / W (`g7uBrickHouse` 18.1 × 5 m, 2 tầng 5 m, mái bằng, `nx|nz 5`, `weak-tip shove 1.5`, **không pierTnt**) xếp **chong chóng** cách mặt V 0.3 m, mỗi dãy chạy quá 1 góc 5.3 m. **Lệch U-112 "4 toà ở 4 góc":** camera luôn nhìn chéo nên thấy 2 mặt của mỗi cụm góc — nhà ở góc chỉ che mặt hướng về góc đó (camera xoay ¼ vòng thấy ngay mặt kia). Nhà theo mặt, dài hơn mặt, che cả 2 cụm của mặt đó (và cửa vòm) với cả hai camera nhìn thấy mặt đó.
  - Lý do cụm 3 × 3: TNT 260 dmg, R 3.8, falloff `(1 − d/R)^1.1`, armor 0.1 → giết gạch 70 trong ~2.53 m. TNT trên mặt cụm giết 2 hàng gần (6/9), hàng sau (d ≈ 2.8 m) còn ~16 hp → **2 TNT/cụm** (chồng 1 đợt hoặc thêm sau khi thấy còn gì). Dày thật = tốn bom thật, không HP ẩn.
  - Web (`check.js` 0 fail, `spread.js`, probe `/tmp/cbprobe14v2/q1.js`, `q2.js`): 305 khối, 834 bond, đứng yên 8 s 0 bond (drift 0.022); khối lượng V 2150 t, mỗi dãy 312 t; occ45 **0/36 viên trụ lộ ở cả 2 dấu góc**; `solW` 3 đợt: E 2 TNT (5.2 %, V đứng) → cụm x+ 2 + 2 (70.7 %: vòm ngã +x đè N, S; 2 cụm x− còn là gốc 8 m, V 72 %) → cụm x− 2 + 2 + W 2 (**94.7 %**) = 12/20 TNT; spread 20 (jitter đợt 1, đợt sau theo `solW`) TB **94.1** min **86.4** (20/20); P bench (cả 12 một lúc) 98.1 %; bài khác: dọn N + E rồi 3 cụm rồi phần còn lại 96 % (13 TNT, 3 đợt); dọn 4 dãy (8) rồi 8 vào 4 cụm **98.9 % 2 đợt** (16 TNT); E rồi 1 TNT/cụm x+ → vòm đứng 17.3 %, thêm 1/cụm → 71.7 % (cần đợt 4); 1 cụm 2 TNT → V 10 % (vòm đứng trên 3 cụm); 8 TNT 1 đợt trên 2 dãy thấy được (N, E) 16 %; rải 20 TNT lên tường 4 dãy 30.7 %. TNT ở góc cụm (+,+) giết luôn trụ dãy N cạnh đó (cách ~2 m): phụ, "phê".
  - Công cụ: `levels-v2.js` (biến thể, `VARIANT=L14v2 node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u14v2.html 14`), xuất `EXPORT_OUT=/tmp/exp14v2 … export-levels.js /tmp/game-u14v2.html 14` rồi chép `L14.json` → `Levels/L14v2.json`. g7u.js: `g7uDomeOpera` `P.cl/cs/dkK`, `g7uBrickHouse` `P.nx/nz/split` (mặc định cũ: L14, L23 xuất lại giống byte). C#: `LevelData.LoadRes(string)` (Load(slot) gọi nó, hành vi cũ).
  - **Kiểm lượt build (Unity):** (1) compile 0 lỗi; `LevelData.Slots` không có 14v2 (vẫn 25 màn); (2) nạp: `execute_code` reflection `App.I` field `data` (`Dictionary<int, LevelData>`, private) `[13] = LevelData.LoadRes("Levels/L14v2")` rồi `App.PlayLevel(13, true, true)`; trả lại `LevelData.Load(14)` cuối lượt (hoặc restart Play); (3) **khung Plan** Phone 1080×1920: V 40 m + 4 dãy (23.6 m vuông) trong x 0.05–0.95, y 0.10–0.90; (4) đứng yên 8 s 0 bond (36 cột gạch cao 7.5 m hp 70: xem có tự gãy do va chạm/lún không); (5) **nhìn cụm trụ**: ở cả 4 góc xoay, cụm có bị che hết không (đếm viên chạm đặt được); TNT đặt lên dãy nhà không "lọt" xuống cụm; (6) cụm 1 TNT: còn đúng hàng sau (3 viên) như web? Unity physics có làm cụm gãy hết do sàn đè không? (7) P+B ≥ 10 lượt nhiều đợt theo `solW` (z Unity = −z JSON khi tự đặt): 10/10 thắng, TB ≥ 90; **vòm có ngã khi mất 2 cụm một mặt không** (luật `none`: nếu Unity sụp tại chỗ/không đổ → thử bond V `u70` thấp hơn hoặc trả về `stiff-tip` chỉ trên 4 viên góc — báo Lead, không tự đổi luật chung); (8) bot mù 3 trình độ ≥ 10 lượt mỗi loại (so v1: moi 0/10 · thường 0/10 · giỏi 10/10; đích dải H 30–50 % chung, người mới có cửa); (9) ảnh trước/sau + video vòm đổ `mac-shots/u112-L14v2/`, report `research-*-u112-L14v2.md` so v1 (HP ẩn 798 vs 70, số TNT, đợt, bot), trạng thái "chờ Khai xem" — **không thay L14.json**; (10) perf: 305 khối / 1168 decor (v1 198 / 719): đỉnh step + render.

## 2026-12-20 20:xx PREP (99): U-83 phiếu L26–30 — xong, chờ Gemini `U-113` bản vẽ (commit `e0561dde`)
- STATE `commit_awaiting_verdict: none`; `git merge cg-good-20261220-153751-1192-12395` → đã cập nhật. Mọi việc ready khác của Claude đã chuẩn bị xong ở PREP (91)–(98), chờ Unity: U-110 sửa FAIL (`d213dbc4`), U-109, L22–L25, U-85c, U-112. U-100d chỉ sửa `ProjectSettings/` → bỏ qua ở PREP.
- Làm: `unity/levels-gd/U26..U30/1-GD-SPEC.md` + README bảng L26–30 + dòng QUEUE `U-113` (Gemini, 3 PA mỗi toà, `gate0.py U26..U30`). Chỉ là phiếu: 0 đổi code, 0 đổi `Lxx.json`.
  L26 Harbour Control (N, 24, toà xanh +z, đổ +x) · L27 Crown Exchange (N, 24, vương miện đua +x, sảnh kính bẫy rải) · L28 Tank Farm (Khó, 28, nhà bơm che khoang thùng, tháp nước bẫy đổ đè nhà xanh) · L29 Car Park Tower (Nghỉ, 22, domino sàn nhà xe) · L30 Lift Bridge (Boss, 30, T1 thùng +x, T2 mặt khuất −x, nhà xanh +z).
- Hai điều đọc từ code, áp vào phiếu: (1) `Sim.Boom` bỏ khối `keep` (`Sim.cs:820`) → thùng/TNT nổ cạnh toà xanh không gây OOPS; toà xanh chỉ hỏng do va chạm → bẫy phải là khối đổ đè. (2) Sát thương nổ chỉ tính theo khoảng cách (không bị tường chặn): TNT r 3.8 m (`LevelData.cs:178`), thùng r 3.0 / dmg 200 / imp 6000 (`Sim.cs:798`) → thùng phải sát cột (≤ 0.5 m) mới gãy cột; "tường chắn" chỉ chắn chạm.
- Lượt build (khi gate0 U26 đạt): dựng L26 theo phiếu; đo trước khung Plan (L30 hai tháp 62 m dễ tràn), rồi các cổng §7 từng phiếu. Không dựng trước L22–25 xong đo.

## 2026-12-20 20:0x–20:4x BUILD (MERGED 5): U-85c + U-112 L14v2 đo Unity
- Compile lỗi CS0136 do PREP (98): `LoadRes(string res)` trùng local `res` ở `LevelData.cs:232` → đổi tên `path` (`597dc9a2`). Bài học: PREP không compile được thì tránh tên tham số trùng local trong thân hàm.
- U-85c: 19/19 clip `sx_*` nạp từ file (`AssetDatabase.Contains`), `.meta` đã commit. Chưa nghe bằng tai.
- L1–5 P+B 23/24 Đ1 (L1 1 lượt lẻ 81.7 %). L14v2: khung PASS, 834/834 bond, solW 11/11 TB 94.0 (Unity 4–13 → 76–91 → 91–100; 5/11 thắng Đ2, web cần Đ3).
- Bot mù L14v2 (`BotBench.levelRes = "Levels/L14v2"; levelResSlot = 14;` + `App.data[13] = LoadRes(...)`, `StartBlind("14", 10, "u112-L14v2")`, Tick(25) ×2 ~1 phút): mới 1/10 · thường 0/10 · giỏi 10/10 (Đ1 9/10, `11v2` = 11 TNT ở view 2 = xoay 180°).
- Driver P+B lượt này: closure `EditorApplication.update` (codedom), jobs `SessionState "drvJobs"` = `idx:runs:split1,split2..:variant`, log `SessionState "drvLog"` (% sau mỗi đợt); vị trí plan đợt sau = toạ độ cục bộ khối chủ lúc Plan. Ảnh: `cam.Render` vào RT 540×960 (không ScreenCapture).
- **Lượt kế U-112:** (1) ảnh L14v2 ở view 2 (xoay 180°) + đếm viên cụm lộ ở cả 4 góc Unity (z lật → chong chóng đổi chiều so với occ45 web); (2) che góc lộ (dãy nhà chạy quá cả 2 góc / khối góc) và xem hạ dãy nhà 1 tầng cho mới/thường có cửa; (3) đo lại solW ≥ 10 + bot mù; đích dải H 30–50 % chung. Bench thấy stock 26 (JSON 20): tra.
## 2026-12-20 20:xx PREP (100): hết việc chuẩn bị được — dừng
- STATE `commit_awaiting_verdict: none`; `git merge cg-good-20261220-153751-1192-12395` → đã cập nhật.
- Việc ready của Claude: U-110 sửa FAIL, U-109, L22–L25 (U-83), U-85c, U-112 đã chuẩn bị ở PREP (91)–(98), chờ compile/đo Unity. U-83 L26 chờ Gemini `U-113` (U26 mới có `1-GD-SPEC.md`, chưa có bản vẽ / gate0). U-94a / U-103 / U-104 ghi "SAU L30". U-100d chỉ sửa `ProjectSettings/` (ngoài vùng PREP).
- Lượt build: làm theo thứ tự kiểm ở PREP (95) U-110 → (92) U-109 → (93)–(97) L22–L25 → (98) U-85c, U-112.

## 2026-12-20 21:xx PREP (101): U-48 sửa lộn mặt `prism` — bản thử sau cờ, chưa compile
- STATE `commit_awaiting_verdict: none`; `git merge cg-good-20261220-153751-1192-12395` → đã cập nhật.
- Kiểm toán lại 36 `L*.json`: chỉ `prism` có thể tích âm (−0.5, 8 tam giác, normal hướng vào trong), có ở 13 màn: L03 L05 L22 L25 L27 L29–L36. **L13 / L15 hiện KHÔNG dùng `prism`** (kdGeo L13: box/ibox/cone/icyl/sph) → ảnh trước/sau chụp ở L3 (Red… mái nhà) và L5, thêm L22 nếu có mái.
- Code (`Sim.cs`): cờ tĩnh `Sim.fixInsideOutDecor = false` (mặc định TẮT = hành vi cũ, vì Khai muốn "sửa thử, chưa merge khi chưa duyệt"). Bật: `KdMesh` tính thể tích có dấu của hình gốc (khung web); `vol < −1 % thể tích hộp bao` → giữ thứ tự tam giác gốc (gương z đã tự đảo winding) và đảo dấu normal. Hình khác không đổi (thể tích dương). Cache `kdMeshes` xoá mỗi lần dựng màn → đổi cờ rồi chơi lại màn là đủ.
- **Kiểm lượt build:** (1) compile 0 lỗi; (2) L3 Plan: chụp cận mái/đầu hồi `prism` với cờ tắt → `unity/mac-shots/u48-prism/before-L03.png`; `execute_code` `CityBlast.Sim.fixInsideOutDecor = true` (kiểm namespace thật) + chơi lại L3 → `after-L03.png`; lặp L5 (và L22); (3) nhìn: sau = mặt ngoài mái/đầu hồi đặc, sáng đúng hướng đèn; trước = thấy mặt trong/xuyên. Nếu "sau" tối ngược sáng → normal đảo sai, ghi lại; (4) Console 0 lỗi; (5) ghi đường dẫn ảnh vào DAILY, QUEUE U-48 → "chờ Khai xem demo". Khai duyệt → đổi mặc định cờ thành `true` (1 dòng). Không đổi vật lý (decor không có collider).

## 2026-12-20 22:xx PREP (102): hết việc chuẩn bị được — dừng
- STATE `commit_awaiting_verdict: none`; `git merge cg-good-20261220-153751-1192-12395` → đã cập nhật (không có gì mới).
- QUEUE: U-02..U-07 còn ghi `ready` ở bảng LOOP-CG §7 dòng 112–117 nhưng đã đóng 17/12 (`5bb9d6d9` "close U-02/03/05/06/07", U-04 `a94ebab4`) — lượt build nên sửa trạng thái bảng (LOOP-CG nằm trong city-blast/, ngoài vùng PREP).
- Lượt build giữ thứ tự kiểm: U-110 → U-109 → L22–L25 → U-85c, U-112 → U-48 (PREP 101).

## 2026-12-20 23:xx PREP (103): hết việc chuẩn bị được — dừng
- STATE `commit_awaiting_verdict: none`; `git merge cg-good-20261220-153751-1192-12395` → Already up to date (tag vẫn là bản 15:37, không có PASS mới).
- Việc ready của Claude không đổi: U-110, U-109, U-112, U-83 (L22–25 chờ đo; L26 chờ Gemini `U-113`, `U26/` mới có `1-GD-SPEC.md`), U-85c, U-48 đều đã chuẩn bị ở PREP (91)–(101). U-94a / U-103 / U-104 "SAU L30"; U-100d chỉ `ProjectSettings/`.
- Lượt build giữ thứ tự kiểm: U-110 → U-109 → L22–L25 → U-85c, U-112 → U-48.

## 2026-12-21 01:xx PREP (104): U-83 L26 Harbour Control dựng (`8ebc2056`) — web đạt, chưa compile/đo Unity
- STATE `commit_awaiting_verdict: none`; wt đã chứa `cg-good-20261220-235652-1192-7343` (merge `62e507b0`). Gemini `U-113` U26 xong (PA1, `2-ART.md`). Phiên PREP trước để dở `g7u.js` + `levels.js` chưa commit → kiểm lại, sửa B, xuất, commit.
- g7u.js: `g7uPilotis P.harb` (`harbCrown`: buồng kính = 1 member nhẹ `g7uHbCab` density ×0.10, hp × `P.chp` 8, đua `ov` 1.5 m, cao `ch` 7, radar/đèn decor); `g7uBrickHouse P.ctr` (`ctrs`: container member `g7uCtr` 220 kg/m³ hp 60, mỗi tầng 2.5 m, gân decor) thay 2 hộp kỹ thuật mái. Màn khác không dùng 2 cờ này → không đổi.
- Màn (levels.js `U26`): H (−6, −7.25) 9 × 8 m, cột 2 × 2 cao 9 m `pierTnt 2`, đỉnh 61 m; K1 (7, −8.5) 10 × 7.5 m 2 tầng + 5 container (2 chồng 2 tầng); K2 (4, 9.75) 6 × 6 m 3 tầng + 2 container; B keep6 (−7, **12.5**). 142 khối, 290 bond, 601 decor, far 18.2 ≤ 19.
- **Lệch phiếu (Lead cần biết):** vị trí khác bảng §4 (H lùi −z, K2 sang +z cạnh B, B (−7, 12.5) thay (−6, 15)); khối lượng H 80 · K1 10 · K2 9 % (phiếu 52/28/20); H đổ +x chỉ phủ K1, K2 cần đợt 2 riêng (4 TNT cặp z+ của K2). **Lời giải mẫu 8 / 24 TNT** (phiếu 17–19): đợt 1 4 TNT cặp x+ H → 83.7 % (thua sát, H 100 K1 100), đợt 2 4 TNT K2 → 99.7 %. Nếu bot thường thắng lần đầu > 90 % → siết bằng kết cấu (K2 nặng hơn / thêm cột), không bớt bom.
- Sửa lượt này: B z 9.75 → 12.5. Bản cũ: spread 20 có 3/20 B bị hỏng 23 % (mẩu thân tháp dưới cùng lăn về −x +z sau khi đổ) → OOPS ngay ở lời giải đúng. Bản mới spread 20 TB **99.2** min **96.8** (20/20).
- Web (`check.js` 0 fail, probe `/tmp/cbprobe26/q1.js q9.js q12.js q13.js`): đứng yên 0 bond (drift 0.003); 1 TNT 1 cột x+ → 0 %; cặp z+ 2+2 → **OOPS 93.5 %** (cổng 3); 1 TNT 1 cột z+ → 0 %, không OOPS (cổng 4); cặp x− 2+2 → 75 % (H đổ −x, cần thêm đợt); 3 TNT x+ (2 + 1) → 94.6 % thắng 1 đợt; K2 trước rồi H → 98.9 %. occ45 "web" 4/8 cột H bị K1/K2 che (hàng x− + cột x+ sau, chủ ý: cặp bài học x+ [0]/[1] lộ).
- **Kiểm lượt build (Unity):** (1) `refresh_unity` force (C# không đổi, L26.json mới thay "Rail Terminus") + restart Play (cache JSON); (2) **khung Plan Phone 1080×1920**: H 61 m + K1 + K2 + B trong x 0.05–0.95, y 0.10–0.90 (B dời z 12.5: đo kỹ mép B); tràn → hạ `hs 54 → 50` hoặc kéo B về z 11.5, báo; (3) đứng yên 8 s 0 bond (container nhẹ trên mái: không tự trượt rơi?); (4) P+B ≥ 10 lượt `solW` (đợt 1 H:x+ 2+2, đợt 2 K2:z+ 2+2; z Unity = −z JSON khi tự đặt): 10/10 thắng, TB ≥ 90, **B ≤ 2 %** — xem mẩu thân tháp có lăn về B như web cũ không; (5) bài sai cặp z+ ≥ 5: ≥ 4/5 OOPS; 1 TNT z+ ≥ 5: 0 OOPS; (6) bot mù 3 trình độ ≥ 10 (thường đích 80–90 % thắng lần đầu), TNT dùng; (7) phê: H đổ +x nguyên khối, buồng kính đập K1, container văng; nếu Unity H chỉ sụp tại chỗ → `shove` 3 → 5; nếu H đổ ngắn không tới K1 → dời K1 −x 1 m; (8) perf 142 khối / 601 decor.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u26.html 26`; `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/{check.js,spread.js} /tmp/game-u26.html 26 [20]`; `EXPORT_OUT=/tmp/exp26e … unity/tools/export-levels.js /tmp/game-u26.html 26` → chép `CityBlastU/Assets/Resources/Levels/L26.json`.

## 2026-12-21 01:xx PREP (104 tiếp): U-83 L27 Crown Exchange dựng (`ef8bd287`) — web đạt, chưa compile/đo Unity
- Gemini `U-113` U27 đã có (PA1). g7u.js: `g7uPilotis P.xch` (`xchCrown`: vương miện = 1 member bê tông đặc `g7uXcCrown` density `CROWN_D` 0.4 × bê tông (lõi thân 0.16), rộng `sx + ov`, tâm lệch +x `ov/2`, cao `ch`, hp × 8; decor khối, gờ đáy tối, khe cửa đứng, cột ăng-ten); `g7uBrickHouse P.glz` (`glzF`: tường giòn mặc kính xanh + đố trắng, bỏ quoin; `P.tp` màu trụ). Mặc định cũ không đổi: xuất lại L21–L26 giống byte.
- Màn (`U27`): X (−9, −1) 9 × 10 m trên **2 × 3 cột** 2 m (8 m, `pierTnt 2`), thân 54 m + vương miện 10 m đua **+5 m** (vương miện = 40 % khối lượng X); G sảnh kính (5, −3.5) 14 × 9 m 2 × 6 m `brittle glz`; A nhà phụ (10, 7) 6 × 6 m, 22 m (`g7uPilotis office`, `pierTnt 2`). 92 khối, 195 bond, 571 decor, far 17.2 / farT 16.4. Pad `dz 3`.
- **Lệch phiếu (Lead cần biết):** (1) bố cục phiếu §4 (G ngay +x của X, A (10, 11)) làm G che cột x+ z− và A che cột x+ z+ ở góc mở (occ45 web 1/4) + góc A 20.5 m > 17.7 → X dùng 3 cột mỗi mặt x (gz 3), G lùi −z (z −8..1), A (10, 7) 6 × 6 → occ45 web **5/6** (chỉ cột x+ z− sau G, chủ ý); (2) khối lượng X 83 · G 9 · A 8 % (phiếu 58/24/18); (3) A cao 22 m (phiếu 16): với 16 m đợt 1 đã thắng sát 85.1 % (điểm chiều cao A thấp), 22 m → đợt 1 81.6 % thua sát; (4) lời giải 8 / 24 TNT (phiếu 17–19) như L26.
- Web (`check.js` 0 fail, probe `/tmp/cbprobe27/q1.js`): đứng yên 0 bond (drift 0.028); lời giải đợt 1 `X:x+` [0],[1] 2+2 → 81.6 % (X 100, G 100, vương miện bay tới x ≈ 40), đợt 2 `A:x+` 2+2 → **99.8 %**; spread 20 TB **96.9** min **92.9**; AMP 0.3 × 10 TB 97.2 min 94.5. Bài sai: x+ 1 TNT/cột → 0.4 %; x+ 2 + 1 → 1.4 %; x− 3+3 → 74.5 % (X đổ −x, không "chênh vênh" như phiếu dự — §8 chấp nhận); x− 2+2 → 73.9 %; z+ 2+2 → 2 % (X đứng); **rải 24 TNT vào G + chân z+ X → 6.2 %** (cổng 4); A trước rồi X → 99.4 %.
- **Kiểm lượt build (Unity):** (1) refresh force + restart Play (L27.json mới thay "Tock Yard"); (2) **đứng yên 8 s 0 bond — vương miện đua 5 m có làm X tự nghiêng / gãy cột x+ không** (phiếu §8: nếu có → `ov 5 → 3.5` hoặc `CROWN_D 0.4 → 0.3`, không giằng ẩn); (3) khung Plan Phone 1080×1920: X 64 m + vương miện đua + G + A trong x 0.05–0.95, y 0.10–0.90; (4) P+B ≥ 10 `solW` (z Unity = −z JSON): 10/10 thắng, TB ≥ 90; đợt 1 phải < 85 (nếu Unity đợt 1 thắng ngay > 5/10 → báo, A cao thêm/xa hơn); (5) x− 3+3 ≥ 5 lượt: ghi hướng đổ; rải 24 vào G ≥ 3: < 85; (6) bot mù 3 trình độ ≥ 10 (thường đích 80–90 %); nếu > 90 % → phiếu §8 `pierTnt 3` ở X; (7) phê: X gập +x nguyên khối, G vỡ dải; (8) perf.

## 2026-12-21 PREP (105): U-83 L28 Tank Farm dựng (`cd08195b`) — web đạt, chưa compile/đo Unity
- g7u.js: `g7uPilotis P.ind` (bảng màu `K28`, `indDress`: 2 ống đứng mặt z+, sàn lưới + lan can vàng ở 24/40/54 m, decor) + `drums(P)` trong khoang; `g7uBrickHouse P.wtk` (bồn nước tròn 4 chân trên mái bằng, decor) + `drums(P)` ở nhánh mái bằng; mới `g7uFuelTank` (bồn tròn: 3 lõi vuông nội tiếp ẩn, member `g7uTkCore` 0.5 × bê tông / `g7uTkCoreL` 0.2 khi `P.lite`, hp × `P.chp`; decor trụ, đai, vòm thấp, thang xoắn). Mặc định cũ không đổi: **xuất lại L21–L27 giống byte**.
- Màn (`U28`): P (−8, −2) 10 × 10 m, 2 × 2 cột 2 m cao 8 m, **pierTnt 2.7** (vẫn cần 3 TNT/cột đánh thẳng; 3 thì 3/20 lượt jitter cột x+ còn ~0 hp sau chuỗi thùng → P đứng); **6 thùng** (3 quanh góc trong mỗi cột x+); W nhà bơm (0.6, −2) 2 × 9 m 5 m; T1 (8, **−2**) Ø 9 16 m nhẹ; T2 (8.5, 8) Ø 8 14 m; WT (**−1**, 12) 3 × 3 m **9 m** + bồn nước, 2 thùng bẫy phía **−x** (về B); B keep6 (−8, **12.5**). 105 khối, 171 bond, 742 decor, far 16.9 ≤ 19.
- **Lệch phiếu (Lead cần biết):** (1) 6 thùng thay 4 (4 không đủ gãy cột); (2) T1 z −5 → −2 (−5: P đổ +x sượt mép, T1 0 %); (3) thùng bẫy ở mặt −x của WT (phiếu: x+) — đổ do mất chân phía B, không nhờ lực đẩy; WT 9 m (phiếu 12: 12 m bẫy web 5/6 nhưng WT đứng lại làm mất điểm chiều cao, lời giải TB 87.9); (4) khối lượng P 73 · T2 14 · T1 8 · W 2 · WT 2 %; (5) lời giải 11 / 28 TNT (phiếu 24–26).
- Web (`check.js` 0 fail, probe `/tmp/cbprobe28/q1,q6,q9,q11.js`): đứng yên 0 bond (drift 0.004); `solW` W 3 → 0.5 % (0 thùng nổ, cổng 3) → khoang 2 → 80.9 % (P 100, T1 67) → T2 z+ 2 + x+ 2 + T1 2 → **92.8 %**; spread 20 TB **91.2** min **88.8** (20/20); đánh thẳng cột x+ 2+2 hoặc 3+3 → ~80 % (TNT trên mặt cột cũng châm thùng — trong Unity W che mặt đó); bẫy (TNT ngay thùng WT): OOPS 2/6 cách châm trên web.
- **Kiểm lượt build (Unity):** (1) refresh force + restart Play (L28.json mới thay "Dome Works"); (2) đứng yên 8 s 0 bond, 0 thùng tự nổ (thùng khoang sát cột); (3) khung Plan Phone 1080×1920: P 62 m + T1 + T2 + B + WT trong x 0.05–0.95, y 0.10–0.90; (4) **cổng 3**: 3 TNT trên mặt ngoài W ≥ 5 lượt → `fuelBooms` 0; (5) P+B ≥ 10 `solW` (z Unity = −z JSON): 10/10 thắng, TB ≥ 90, B ≤ 2 %; xem P có đè T1 không; (6) **bẫy** ≥ 5: 1 TNT cạnh thùng WT → OOPS ≥ 4/5 (Unity thùng imp 6000 mạnh hơn web); không đạt → WT `ns 3` (12 m, đã thử web: bẫy 5/6, lời giải TB ~88 — cần thêm TNT dọn WT) hoặc dời WT −x 0.5 m; (7) occ45 / chạm: từ `q0` có chạm được chân cột x+ hay thùng khoang khi W còn không (phải bị W che, phần cột trên W 3 m chạm được nhưng xa thùng); (8) bot mù 3 trình độ ≥ 10 (Khó: thường 30–50 % thắng lần đầu; > 50 % → pierTnt 2.7 → 3.5 ở P); (9) phê: chuỗi 6 thùng, P đổ nguyên khối +x; (10) perf 105 khối / 742 decor.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u28.html 28`; `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/{check.js,spread.js} /tmp/game-u28.html 28 [20]`; `EXPORT_OUT=/tmp/exp28 … unity/tools/export-levels.js /tmp/game-u28.html 28` → chép `Levels/L28.json`.

## 2026-12-21 02:xx PREP (106): U-83 L29 Car Park Tower dựng (`b8894c34`) — web đạt, chưa compile/đo Unity
- STATE `commit_awaiting_verdict: none`; `git merge cg-good-20261221-015152-1192-22220` → Already up to date.
- g7u.js: mới `V5_PARTS.g7uCarPark` (P.ns sàn bê tông hở `H.boxSt skin "open"`, P.nx × P.nz cột chu vi P.cw, sàn chia P.split; decor: vỏ cột tròn, lan can thấp mép sàn, vạch ô đỗ, xe đồ chơi màu (decor, không vật lý), dốc xoắn tròn P.ramp ngoài đầu x+); `g7uPilotis P.band` (bảng `K29`, `bandF`: dải cửa băng tối xen dải bê tông sáng mỗi ~3.3 m, `bandCrown`: hộp kỹ thuật 5.8 × 3 m, lan can, cột ăng-ten). Mặc định cũ không đổi: **xuất lại L27, L28 giống byte**.
- Màn (`U29`): O (−10, 0) 9 × 9 m, 2 × 2 cột 2 m cao 8 m `pierTnt 2`, lõi 9 đoạn tới 57 m (+ hộp mái decor ≈ 60.4 m); C (5.5, 0) 16 × 11 m, 6 sàn × 3 m, 4 × 3 cột 0.8 m, sàn chia 3, `weak-tip`, dốc R 2 ngoài đầu x+; V ki-ốt (4, 11) 5 × 4 × **3.5 m** (brick flat). 131 khối, 276 bond, 804 decor, far 16.6 ≤ 19. 22 TNT, lời giải 4 (một đợt).
- **Lệch phiếu (Lead cần biết):** C dài 16 (phiếu 18; §8 cho 16) để dốc xoắn nằm trong bãi; V 3.5 m (phiếu 6: V luôn đứng, 6 m ăn ~5 điểm chiều cao); xe = decor; khối lượng O 75 · C 23 · V 2 % (phiếu 50/45/5); lời giải 4 / 22 TNT (phiếu 15–17: màn nghỉ, 1 đợt là đủ — TNT dùng khi thắng sẽ thấp hơn dải 70–80 %, cổng 4 sẽ lệch).
- Web (`check.js` 0 fail, probe `/tmp/cbprobe29/q1.js q2.js`): đứng yên 0 bond (drift 0.004); lời giải đợt 1 **92.9 %** (O 100, C 100, **18/18 sàn sập**); spread 20 TB **92.4** min 84.5; AMP 0.3 × 10 TB 92.3 min 88; 3 TNT x+ → 1.6 %; O z+ 2+2 → 70.5 % (O đổ, C đứng); 8 TNT C trước → 14.4 % rồi lời giải → 93.8. Trần ~95 do đống lõi O chất cao sau C (điểm chiều cao); `chp`, shove 1.5/6, ns 5/7 không đổi được.
- **Kiểm lượt build (Unity):** (1) refresh force + restart Play (L29.json mới thay "Car Park" web cũ); (2) đứng yên 8 s 0 bond — sàn mỏng C 0.4 m trên cột 0.8 m có võng/gãy không; (3) khung Plan Phone 1080×1920: O 60 m + C + dốc (decor, x tới ≈ 17.7) + V trong x 0.05–0.95, y 0.10–0.90 (tràn → dời cụm x −1); (4) P+B ≥ 10 lời giải (`O:x+` [0],[0],[1],[1]): 10/10 thắng, TB ≥ 90, ≥ 7/10 thắng đợt 1; cổng 7 phê: ≥ 5/6 tầng C sập trong ≤ 3 s sau va chạm; (5) nếu Unity TB < 90 vì đống lõi O → thử `ns 9 → 12` hoặc O shove 6 + shoveAll (như L26); (6) nhìn: dải cửa ngang, xe màu, dốc xoắn đọc được ở 393 px; (7) Console 0 lỗi, L1–L5 hồi quy không đổi (chỉ JSON L29).
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u29.html 29`; `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/{check.js,spread.js} /tmp/game-u29.html 29 [20]`; `EXPORT_OUT=/tmp/exp29 … unity/tools/export-levels.js /tmp/game-u29.html 29` → chép `Levels/L29.json`.
- PREP sau: L30 Lift Bridge (Boss) chưa làm. Cần trước: (a) nhịp S + dầm đỉnh nối 2 toà T1–T2 — g7u hiện dựng từng part riêng, chưa có bond giữa 2 part → hoặc làm S thành decor/member tự đứng trên 2 trụ riêng, hoặc gộp T1+S+T2 thành 1 part; (b) ốp đá chân T2 mặt +z/+x là khối thật (chắn TNT); (c) 4 thùng chân x+ T1 dùng `drums(P)` sẵn có (như L28).

## 2026-12-21 03:xx PREP (107): U-83 L30 Lift Bridge (Boss) dựng (`7e2185bc`) — web đạt, chưa compile/đo Unity
- Git không sạch lúc vào (phiên PREP trước để dở L30 trong `g7u.js` + `levels.js`) → không merge tag; rà lại, chỉnh, xuất, commit. STATE `commit_awaiting_verdict: none`, tag `cg-good-20261221-015152-1192-22220` đã có trong wt.
- g7u.js: `g7uPilotis P.lift` (bảng `K30`, `liftF` mặt bê tông trơn + 2 khe cửa/mặt + trụ góc; `liftCrown` buồng máy mái dốc đỏ sẫm, 2 bánh đối trọng tròn, cột đèn; `liftGirder` dầm đỉnh = decor gắn T1 (member sẽ buộc T2 theo T1); `liftClad` ốp đá chân = member `g7uLbStone` (density 0.35 × đá, `ns` để selector "T2:x+" bỏ qua), nhóm bond riêng `bg0 + 5`, chỉ bond nhau + đất); mới `V5_PARTS.g7uLiftSpan` (sàn S = member `g7uLbDeck` nhóm T1 (bond yếu mặt z+ T1) + gờ đá đỡ đầu kia nhóm T2: sàn chỉ GÁC lên gờ → T1 đổ kéo S rơi, không kéo T2). Mặc định cũ không đổi: **xuất lại L21, L24, L26–L29 giống byte**.
- Màn (`U30`): T1 (−5, −8) 8 × 8, 2 × 2 cột 9 m pierTnt 3, lõi tới 56 m (+ buồng máy ≈ 62), 4 thùng (2 cặp sát 2 cột x+); T2 (−3, 5.5) 8 × 8, 2 × 3 cột pierTnt 3, **ốp đá x+ / z+ dày `ct 2.6`**; S (−4, −1.25) 6 × 5.5 m ở 14 m; Y xưởng gạch (9.5, −9.5) 6 × 6 3 tầng; Q kho bê tông (−12, 5.5) 5 × 8 15 m; B keep6 (0, 15.5). 161 khối, 293 bond, 639 decor, far 20.1 / farT 17.7, pad r 20. 30 TNT.
- **Lệch phiếu (Lead cần biết):** (1) vị trí: T1/T2 khe 5.5 m (§8 cho 5), Y 6 × 6 lùi về −z (phiếu Y che cột x+ + thùng T1 ở góc mở), Q 5 × 8, B (0, 15.5); góc phiếu 18.6/19.0 m > 17.7; (2) dầm đỉnh decor; (3) **ốp đá 2.6 m** (phiếu "dày"): ct 1.5 → chỉ 9 TNT lên đá x+ là T2 đổ +x, thắng 85.1 % ở đợt 2 với 13 TNT, không cần xoay (phá bài học); ct 2.2 → 1 lượt lời giải OOPS k 7.4 ngay đợt 1; ct 2.6 → x+ 9/12/15 TNT: T2 chỉ hạ 10 %; (4) lời giải **10 / 30 TNT** (phiếu 26–28): mảnh còn lại tự sập, không cần đợt dọn — cổng 8 (TNT dùng khi thắng 85–100 %) sẽ lệch như L26–L29; nếu Lead muốn ép dùng bom thì siết bằng kết cấu (Q chắc hơn / pierTnt T2 x− 3 → 4), không bớt bom.
- Web (`check.js` 0 fail): đứng yên 0 bond (drift 0.004); `solW` đợt 1 `T1:x+` [0][0][1][1] (TNT cạnh thùng, 4/4 thùng nổ) → 24.7 % (T1 100, S 100, Y 92, T2 0 — cổng 3 đạt), đợt 2 `T2:x−` [1]×3 + [2]×3 → **97.7 %** (T2 100, Q 100, k 0); spread 20 TB **97.2** min **92.0** (20/20). Bài sai (probe `/tmp/cbprobe30/q8.js q9.js`): z+ đá 9/12/15 → T2 ≤ 9 %, k 3.7; x+ đá 26 → 30.7 %; x+ đá thấp 26 → T2 đổ, **k 18.5 OOPS**; 13 x+ + 13 z+ → k 7.4 OOPS; 4 + Q 6 + đá 20 → 31.5 %. Exporter (10 TNT 1 đợt) 94.6 %.
- **Kiểm lượt build (Unity):** (1) refresh force + restart Play (L30.json mới thay "Lift Bridge" web cũ 6 TNT); (2) **đứng yên 8 s**: 0 bond, 0 thùng tự nổ (thùng sát cột), **S không rơi** (sàn gác trên gờ đá — nếu trượt: gờ `cl 1.0 → 1.5`), ốp đá không đổ; (3) **khung Plan Phone 1080×1920**: T1 + T2 62 m + S + Y + Q + B + thùng trong x 0.05–0.95, y 0.10–0.90 (far 20.1: dễ tràn; tràn → kéo Y/Q vào 1 m, rồi hạ `hs 56 → 52`); (4) P+B ≥ 10 `solW` có xoay (z Unity = −z JSON khi tự đặt; đợt 2 đặt ở mặt x− T2, cột giữa [1] và cột z− [2] — [0] gần B): 10/10 thắng, TB ≥ 90, B ≤ 2 %; (5) cổng 3: sau đợt 1 T2 còn đứng ≥ 9/10 (S rơi không kéo T2); (6) cổng 4: TNT đá z+ T2 ≥ 5 lượt → OOPS hoặc < 80 %; đá x+ 9–15 TNT → T2 không đổ (đá Unity có chắn như web không? nếu không: `CLAD_D 0.35 → 0.6` hoặc `ct 3`); (7) rải 30 TNT 1 đợt từ q0: không thắng; (8) bot mù 3 trình độ ≥ 10 (Boss: thường 25–35 % thắng lần đầu; > 35 % → pierTnt cột x− T2 3 → 4; < 25 % → B z 15.5 → 16.5); (9) phê: chuỗi 4 thùng, T1 ngả +x đè Y, S rơi, T2 đổ −x đè Q; (10) perf 161 khối / 639 decor; Console 0 lỗi; hồi quy L1–L5 (chỉ đổi JSON L30).
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u30.html 30`; `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/{check.js,spread.js} /tmp/game-u30.html 30 [20]`; `EXPORT_OUT=/tmp/exp30f … unity/tools/export-levels.js /tmp/game-u30.html 30` → chép `Levels/L30.json`.
- Lô L26–L30 (U-83) đã dựng đủ trên web; tất cả chờ đo Unity theo thứ tự L26 → L30.

## 2026-12-21 04:xx PREP (108): hết việc chuẩn bị được — dừng
- STATE `commit_awaiting_verdict: none`; `git merge cg-good-20261221-015152-1192-22220` → Already up to date. wt còn 13 commit L26–L30 (U-83) chưa vào ws-unity, chờ lượt build đo Unity.
- QUEUE việc Claude `ready`: U-109, U-110 đã có trong tag tốt (`6c341e23`, `468c1ea6`, `d213dbc4`) — bảng chỉ chưa đổi trạng thái (chờ Khai thử TestFlight). U-94a / U-103 / U-104 ghi "SAU L30": L30 mới đạt trên web, chưa đo Unity → chưa làm (không chồng sửa `Sim.cs` lên 5 màn chưa đo). U-100d chỉ `ProjectSettings/` (ngoài vùng PREP).
- Lượt build: đo L26 → L30 theo kế hoạch PREP (104)–(107). L30 PASS thì PREP sau làm U-103 → U-104.

## 2026-12-21 09:5x PREP (109): U-83 sửa L30 (FAIL `test-20261221-0912`) + L28 (OOPS 9/20) — web đạt, CHƯA đo Unity
- STATE `commit_awaiting_verdict: none`; đã gộp tag `cg-good-20261221-040430-1192-27267` (không xung đột). Chỉ đổi dữ liệu (`levels.js`, `L28.json`, `L30.json`); 0 C#, `g7u.js` không đổi, xuất lại L26 giống byte.
- **L30 (`32ca68c7`)** — nguyên nhân (đọc số đo + hình học, chưa thấy tận mắt trong Unity): mặt ốp đá z+ của T2 chỉ cách B 1.4 m; T1/T2 còn `shove 3`, không `shoveAll` (lỗi "lõi vụn tại chỗ" như L26/L28). Đổi:
  | | Cũ | Mới (web) |
  |---|---|---|
  | T1 / T2 | (−5, −8) / (−3, 5.5) | (−4, −8) / (−5, 5.5): lệch ngang, ở q0 lộ nhịp S + dầm đỉnh (góp ý Gemini §4.1) |
  | shove | 3 / 3 | 6 / 8 + `shoveAll` (chỉ Unity) |
  | pierTnt T1, T2 | 3 | 2.7 (vẫn 3 TNT/cột) |
  | B | (0, 15.5) | (9.3, 13.3): sau lưng hướng đổ −x của T2, ~21 m khỏi trục đổ T1 |
  | Y / Q | (9.5, −9.5) / (−12, 5.5) 5×8×15 | (9.4, −9) / (−13.75, 4.6) 4.5×6×**19** (khe T2–Q phải ≥ 2.5 m: 1.95 → T2 đứng 7/20) |
  | ốp đá | 2.6 | **3.0** |
  | pad | (−1, 2) | (−0.15, 0.1) r 20 |
  Web `check.js` 0 fail, far 20.3 / farT 17.7; `solW` 25.3 → 99.4; spread 30 TB 96.1 min 92.2; AMP 0.5 × 20 TB 95.7 min 92.3; B 0 %. Không xoay camera: 4 TNT T1 + 26 x+ ≤ 33 %, 4 + 26 z+ → 82.6 % và B 85 % (OOPS). Đánh T2 trước rồi T1: 99.8 % (thứ tự nào cũng được).
- **L28** — B (−8, 15) → (−11.5, 15.5), WT (−1, 14.5) → (−4.5, 15), pad (−1.7, 3.2): ra khỏi luồng mảnh ±z của P (cách đã đạt ở L26). Web 0 fail, spread 20 TB 90.7 min 86.5 (trước 91.4 / 89), bẫy WT như cũ (2/6). Đã thử lõi P `shatter 7`: đống cao, TB 88–89 → bỏ.
- **Rủi ro:** web không có `shoveAll` và không tái hiện mảnh văng của Unity (web B 0 % cả ở bản đã FAIL) → web đạt KHÔNG chứng minh hết OOPS; phải đo Unity.
### Kế hoạch kiểm (lượt build, L30 trước)
1. `refresh_unity(force)` + restart Play (App nhớ JSON); compile 0 lỗi.
2. **L30**: đứng yên ≥ 10 s 0 bond (287), S không rơi; khung Plan x 0.05–0.95, y 0.10–0.90 (B gần camera hơn → xem mép dưới; Q cao 19).
3. L30 `solW` ≥ 20 lượt: 100 % thắng, TB ≥ 90, B ≤ 5 %; T2 đứng sau Đ1 ≥ 19/20; P+B (10 TNT 1 đợt) ≥ 10. Ghi hướng mảnh trúng B nếu còn OOPS.
   Nếu Đ1 vẫn kéo sập T2: `clad` thêm `'z-'` (chắn mảnh T1; thử web ở bản ct 2.6: 0 fail, TB 95.5 min 89.2). Nếu T2 văng vào B: T2 shove 8 → 10, hoặc bỏ `shoveAll` ở T1 để so.
4. L30 cổng sai: đá z+ / x+ 9–15 TNT T2 không đổ; rải 30 từ q0 không thắng (2 lượt trở lên).
5. **L28** `solW` ≥ 20 lượt (Gemini yêu cầu ≥ 20): thắng 20/20, 0 OOPS, fuel = 6 (WT không bị châm); khung Plan. Còn OOPS → phương án hai B (−13.5, 14), WT (−6.5, 13.5), pad (−2, 3) (web 91.1 / min 86.5). Bẫy WT ≥ 5 lượt.
6. Hồi quy L1–L5 P+B; sao lưu/khôi phục save.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u30.html 30` → `check.js` / `spread.js` → `EXPORT_OUT=/tmp/exp30g node unity/tools/export-levels.js /tmp/game-u30.html 30` (cần `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib`).
- Thứ tự với bên kia: Khai đặt U-118 (Gemini quay cảnh vỡ) lên trước L28/L30. U-94a / U-103 / U-104 vẫn chờ L30 PASS. Gemini chưa skin L28/L30 tới khi chốt; khi skin L30 lưu ý vị trí tháp đã đổi.

## 2026-12-21 12:1x PREP (110): U-83 L30 lấy lại bản sửa đã đo Unity lượt 10:05 + bench headless nhiều đợt cho L28
- STATE lúc vào: `commit_awaiting_verdict: e05cfe0f` (của Claude) → KHÔNG merge. **`e05cfe0f` chưa có bản sửa L30 dưới đây** (lượt build 10:05–11:59 mất mạng, chưa commit; 5 file dở ở `run/leftovers/20261221-100514-1192-24230-claude`). Nếu Gemini chấm FAIL L30 vì OOPS / T2 đổ ở Đ1 thì lỗi đó đã được sửa ở commit dưới.
- **L30 (`cd090aec`)**, lấy từ leftovers, dựng + xuất lại trong wt giống từng byte; L28, L29 xuất lại cũng giống byte. Nguyên nhân đo trên Unity:
  | Lỗi | Nguyên nhân | Sửa | Số (100 lượt headless Đ1 mỗi mức) |
  |---|---|---|---|
  | T2 đổ theo ở Đ1 | nhịp S khít giữa 2 tháp, húc T2 khỏi cột đúng lúc S vỡ | S `gap 1.0` (đầu T2, decor vẫn phủ kín) + gờ đá `cl 2.0` | 9–14 → **0** |
  | mảnh vào vùng B | T1 `shove 6` để lõi bung ngang | T1 `shove 20` | 45 → 12 (shove 12) → 5 (16) → **1** (20) |
  Ốp đá thêm mặt `z-` của T2: không giúp (14/100) → bỏ.
- **Play thật của đúng bản này (1080×1920):** đứng yên 10 s 287/287 bond, 0 thùng; khung x 0.197–0.812, y 0.145–0.878; `solW` **9 thắng (96.7–100 %, k ≤ 3.7) + 1 lượt driver hết giờ 120 s khi còn đang sập (20.3 %, k 0): không tính được**, phải đo bù; P+B 5/5 thắng (99.9–100, k 0; lượt cuối cũng hết giờ nhưng đã đủ điểm). T2 đứng sau Đ1 9/9 lượt xong.
- **Web:** check 0 fail; plan 24.8 → 92.2; spread 20 TB 93.5 min 88.4. Đánh T2 từ mặt trước, không xoay (đá z+ 9/14/20/26, đá x+ 9, viên góc 9/20, trộn 26; vài bài thêm Q 6): T2 chỉ hạ 6–12 %, tổng ≤ 34 %.
- **Sửa số cũ:** probe `z+` của PREP (109) lọc sai với đá 3 m (chọn đá x+, gắn TNT vào khe giữa hai viên, người chơi không chạm được) → số "4 + 26 z+ → 82.6 %, B 85 % OOPS" ở (109) và trong chú thích `levels.js` KHÔNG dùng. Spec cổng 4 vẫn đạt theo vế "< 80 %", không phải nhờ OOPS (B đã dời xa).
- **Bench mới `unity/tools/bench/`** (dán thân file vào `execute_code`, ngoài Assets): `play.cs` = driver Play thật đã chạy hôm nay; `waves.cs` = headless đủ các đợt, đếm WIN/OOPS/LOSE + toà nào đổ sau Đ1. **`waves.cs` CHƯA compile / chưa chạy lần nào** — chạy thử `30 T1 - 20` trước, phải khớp Play thật rồi mới tin.
- **L28:** dữ liệu không đổi so với (109). Nghi cùng lỗi lõi bung ngang như T1 của L30 (P đang `shove 6`). Web đã lọc trước P shove 12 / 16 / 20: check 0 fail, spread 20 TB 91.4 / 91.8 / 91.2, min 89.7 / 88.1 / 87.9 → mức nào cũng dùng được phía web; web không thấy mảnh văng nên phải chọn bằng Unity.
### Kế hoạch kiểm (lượt build)
1. `mkdir -p /tmp/cbm`; sao lưu save; `refresh_unity(force)`, 0 lỗi, restart Play. L30.json phải có 161 khối / 287 bond, T1 shove 20.
2. `waves.cs`, `/tmp/cbm/var.txt`: `30 T1 - 100`, rồi `28 P 6 100`, `28 P 12 100`, `28 P 16 100`, `28 P 20 100`. Mẻ nhỏ (Unity từng treo ở mẻ lớn lúc 10:16).
3. L28: chọn shove ít OOPS nhất; khác 6 → sửa `levels.js` (U28 `base.P.shove`), build → check → xuất → chép `L28.json`. Mọi mức còn > 2/100 OOPS → phương án B ở (109) mục 5.
4. Play thật (`play.cs`): L30 `30:S` ≥ 20 + `30:P` ≥ 10; L28 `28:F`, `28:S` ≥ 20, bẫy WT ≥ 5. Cổng: 100 % thắng, TB ≥ 90, k ≤ 5.
5. L30 bài sai trên Unity: `30:Z9 30:Z15 30:X9 30:X15 30:R30` → không thắng. Nhìn khe 1 m ở nhịp S (`/tmp/cbm/f30-*.png`): decor phải che kín.
6. Hồi quy L1–L5 P+B; khôi phục save; **commit L30 ngay khi đạt, trước khi đo L28** (mạng rớt là mất cả lượt).
- U-83 đang FAIL 3/5: nếu `e05cfe0f` FAIL nữa là 4/5 → chỉ giao khi mục 4 đủ số. U-94a / U-103 / U-104 vẫn chờ L30 PASS; U-100d ngoài vùng PREP.

## 2026-12-21 13:xx PREP (111): U-83 sau FAIL `test-20261221-1201` (`e05cfe0f`) — bản sửa L30 đã có sẵn, L28 CHỐT; kế hoạch dưới đây thay kế hoạch của (110)
- STATE repo chính: `commit_awaiting_verdict: none`, tag tốt vẫn `cg-good-20261221-040430-1192-27267` (đã có trong wt) → không cần gộp. `git merge-tree ws-unity HEAD`: không xung đột.
- **L30:** FAIL chấm đúng bản (109), chưa có `cd090aec`. Hai lỗi Gemini đo trùng với hai lỗi `cd090aec` nhắm sửa: T2 đổ ở Đ1 (2/20) → khe S 1 m + gờ đá; mảnh T1 trúng B ở Đ1 (6/20 chạm, 4/20 OOPS) → T1 shove 20 (mảnh vào vùng B 45 → 1 / 100 lượt headless). Không theo gợi ý ốp `z-` (đo rồi: vẫn 14/100) và hạ T1 shove 6 → 3.5 (chưa đo 3.5, nhưng số đo 6 → 20 cho thấy càng cao càng ít mảnh). Chưa thử riêng việc bỏ `shoveAll` ở T1.
- **L28: Gemini đo 20/20 thắng, 0 OOPS, TB 94.5 với P shove 6 → GIỮ NGUYÊN `L28.json`; bỏ phần L28 ở mục 2 và cả mục 3 của (110).**
- **Bench:** `play.cs` và `waves.cs` (cả bản sửa dưới đây) biên dịch ngoài Unity bằng csc đi kèm Unity, C# 6: 0 lỗi, 1 cảnh báo CS0618. Sửa `waves.cs`: mỗi khung hình 1 lượt + ép player loop chạy, vì `Destroy` khối của lượt cũ chờ player loop (nghi là lý do Unity treo ở mẻ lớn 10:16, chưa chứng minh). `waves.cs` vẫn CHƯA chạy lần nào.
- **Dự phòng vị trí B của L30** (chỉ đo web, KHÔNG áp vào `levels.js`; web không thấy mảnh văng của Unity nên không chứng minh hết OOPS). Mỗi vị trí 20 lượt spread:
  | B (x, z) | check | far | plan | spread TB / min |
  |---|---|---|---|---|
  | (9.3, 13.3) đang dùng | đạt | 20.3 | 92.2 | 93.5 / 88.4 |
  | **(6.5, 15.0)** thử trước | đạt | 20.1 | 92.2 | 93.1 / 88.5 |
  | (4.5, 15.8) thử sau (gần ốp đá z+ của T2 hơn) | đạt | 19.8 | 95.9 | 93.9 / 88.5 |
  | (7.5, 15.0) | **FAIL** | 20.6 | 92.9 | 93.1 / 88.6 |
### Kế hoạch kiểm (lượt build)
1. Sao lưu save; `mkdir -p /tmp/cbm`; `refresh_unity(force)`, 0 lỗi, restart Play. L30: 161 khối / 287 bond, T1 shove 20.
2. `waves.cs`: `30 T1 - 20` trước (khớp Play thật mới tin), rồi thêm mẻ nhỏ tới đủ 100. Có > 1/100 OOPS hoặc T2 đổ sau Đ1 → thử B (6.5, 15.0): sửa `keeps` của U30 → build → check → xuất → chép `L30.json`, đo lại khung Plan.
3. Play thật L30: `30:F`, `30:S` ≥ 20, `30:P` ≥ 10: 100 % thắng, TB ≥ 90, k ≤ 5, T2 đứng sau Đ1 ≥ 19/20. Lượt driver hết giờ KHÔNG tính, đo bù. Khung Plan; bài sai `30:Z9 30:Z15 30:X9 30:X15 30:R30` → không thắng; nhìn khe 1 m ở nhịp S.
4. L28: hồi quy ngắn `28:S` ≥ 5. L1–L5 P+B. Khôi phục save.
5. **Commit L30 ngay khi mục 3 đủ số; chưa đủ thì KHÔNG giao:** U-83 đang 4/5 FAIL (`run/fails.tsv`), thêm một FAIL là khoá chờ Khai.
- U-94a / U-103 / U-104 vẫn chờ L30 PASS; U-100d là `ProjectSettings/`, ngoài vùng PREP. Hết việc chuẩn bị được.

## 2026-12-21 14:29 PREP (112): U-103 rò GPU, U-104 nạp màn, U-94a phần còn thiếu — code xong, CHƯA chạy trên Unity
- STATE: `commit_awaiting_verdict: 2884dea0` (U-83 L30 + L28 của Claude). Chỉ merge tag tốt `cg-good-20261221-133027-1192-23475` vào wt, không lấy `2884dea0`. L26–30 không còn gì để dựng nên làm các việc "SAU L30".
- **Biên dịch ngoài Unity** (csc + `Assembly-CSharp.rsp` của Unity, nguồn wt): game 0 lỗi 0 cảnh báo; `bench/load.cs` (C# 6) 0 lỗi, 1 cảnh báo CS0618.
- **Nếu `2884dea0` FAIL:** U-83 thành 5/5, bị khoá chờ Khai. wt không có commit U-83 nào chưa vào ws-unity nên không phải revert gì; ba việc dưới đây không phụ thuộc L30.
### U-103 (`6c2d0612`, `Sim.cs` + `Game.cs`)
- Material của Sim, mesh trụ, 4 material của Game (TNT, bóng TNT, vòng nổ + texture 128, đỏ): tạo 1 lần, dùng chung cả phiên. Mesh hộp, mesh decor, PhysicsMaterial: huỷ trong `Sim.OnDestroy`.
- Material KHÔNG huỷ theo màn vì `CityBackdrop.fragMatCache` (sống cả phiên) lấy chính chúng làm khoá: huỷ rồi tạo lại thì cache đó phình thêm mỗi màn. Trần: 326 màu decor + 68 cặp (loại, màu) khối cho cả L1–36.
- Kèm theo: rời màn giữa cú vung Ball / Sky thì quả bóng / bom nằm lại trong cảnh (object không có cha) → giờ là con của màn.
- Chưa đụng: `Hud.VigTex` (U-105, Gemini).
### U-104 (`75f34767`, `Sim.cs`): KHÔNG gộp mesh như QUEUE ghi
- Đếm từ JSON: decor đang vẽ theo nhóm instancing (hình, màu): L5 **28**, L10 **19**, L20 34. Gộp theo (khối, màu) thành mesh riêng: L5 **453**, L10 **694**, L20 391, không instancing được → draw call tăng. `CityBackdrop` còn đổi skin / kính / vết nứt từng mảnh theo tên `kd box`, màu, kích thước.
- Đã làm: mảnh đầu của mỗi hình tạo như cũ, các mảnh sau `Instantiate` từ nó; khoá material là số thay chuỗi. Cây object, tên, thứ tự, vật liệu giữ như cũ. Tắt để so: `Sim.cloneDecor = false`.
- `Sim.msBodies / msDecor / msBonds / msSettle`: ms từng chặng của lần Build cuối. Report 20/12 suy ra decor chiếm ~79–85 % bằng phép trừ, chưa đo riêng. **Chưa biết có đạt < 60 ms không.**
### U-94a (`App.cs`, `Game.cs`)
- Đã có từ trước: Hold to See, phụ đề "Boosters unlock at Lv.9", xu đếm tăng (thắng, rương, thua, Home). Không sửa.
- Mới: (a) chạm hụt khi đặt TNT, lần 2 trong 4 s → "Tap the building" (không hiện trong bài học, khi hết TNT, khi double-tap). (b) Dựng màn trước, 0.6 s sau mới hiện thẻ Unlock/New (đổi thứ tự INTROFIRST của web, theo Khai 19/12); lúc chờ khoá chạm và Pause; nhận booster xong dựng lại HUD vì `Hud.Build` bỏ chip còn khoá.
### Kế hoạch kiểm (lượt build; sao lưu save trước)
1. `refresh_unity(force)`, 0 lỗi; restart Play.
2. `bench/load.cs` → `/tmp/cbm/load.txt`: Material / Mesh / Texture2D / PhysicsMaterial / GameObject **delta 0** sau 10 lượt nạp; bảng ms cũ / clone L5, L8, L10, L20, L30. Texture2D còn tăng ~1 mỗi lượt → đó là `Hud.VigTex`.
3. PlayLevel vẫn > 60 ms: xem chặng lớn nhất (bonds? settle? hay phần ngoài Sim: HUD, nền) rồi mới sửa tiếp. Clone không nhanh hơn thì bỏ, báo Lead sửa mục tiêu U-104.
4. Hình: L5, L10, L20 chụp cùng góc với `cloneDecor` true / false → giống nhau; kính, skin, vết nứt còn đủ. Đổi màn 5 lần: không khối hồng / mất mesh; Home → Play lại; restart Play (không domain reload) → không hồng.
5. L1–5 P+B thắng Đ1; đứng yên 10 s L5, L10 (vật lý không đổi).
6. Ball L9: vung bình thường; rời màn giữa cú vung → không còn bóng trong cảnh.
7. U-94a với save thử: L4 (New: Brick), L9 và L19 (Unlock): thấy toà ~0.6 s → thẻ → đóng → chip mới có số 2 → bước ép bấm chạy; Pause / chạm trong 0.6 s không có tác dụng; chơi lại không hiện thẻ. Chạm nền trống 2 lần chậm → báo chữ; double-tap nền → chỉ reset góc nhìn.
8. Khôi phục save. Giao từng mã riêng trong handoff để một mã FAIL không kéo mã khác.
- QUEUE cần Lead dọn: U-109, U-110 vẫn ghi `ready` dù đã nằm trong tag tốt. U-100d là `ProjectSettings/`, ngoài vùng PREP. Hết việc ready chuẩn bị được.

## 2026-12-21 16:2x PREP (115): gộp `cg-good-20261221-155716-1192-6838`, sửa `play.cs` — ĐỌC TRƯỚC, rồi làm theo kế hoạch kiểm ở (114)
- U-103 / U-104 / U-94a đã PASS (`test-20261221-1559`). So với tag, wt chỉ còn U-83b: `L28.json`, `L30.json`, `levelgen/{g7u.js,levels.js}` (vẫn đúng từng byte bản `2884dea0`), `bench/{play.cs,waves.cs}` và notes.
- **`play.cs` khác `2884dea0` 2 dòng:** lấy Game qua `App.game` (như `load.cs`) thay `FindFirstObjectByType`. Lý do: chạy lặp cùng một màn (`28:S` ×10), nhánh `Done` không có độ trễ nên có thể đọc trúng Game cũ chưa huỷ và ghi kết quả lượt trước thêm lần nữa. Đọc code thấy có thể xảy ra; CHƯA chứng minh nó đã xảy ra ở các mẻ cũ, nên số OOPS cũ (L30 ~1/20, L28 ~1/26) chỉ là mốc gần đúng. `waves.cs` không dính (chỉ hỏi có Game hay không).
- Biên dịch ngoài Unity (csc của Unity, nguồn wt sau gộp): game 0 lỗi 0 cảnh báo; `play.cs`, `waves.cs`, `load.cs` ở C# 6: 0 lỗi, `waves.cs` còn 1 cảnh báo CS0618 cũ. CHƯA chạy trên Unity.
- Bổ sung cho kế hoạch (114): ở `/tmp/cbm/out.txt`, hai dòng liền nhau giống hệt mọi số lẻ = nghi ghi trùng → bỏ dòng đó, đo bù. Câu "không lấy `b1331de9`" ở (114) hết hiệu lực.
- QUEUE cần Lead dọn: U-109, U-110 đã ở trong tag tốt mà vẫn ghi `ready`; U-103, U-104, U-94a đã PASS mà vẫn ghi `awaiting test`. U-100d là `ProjectSettings/`, ngoài vùng PREP. Hết việc ready chuẩn bị được.

## 2026-12-21 16:xx PREP (114): U-83b đưa L28 + L30 của `2884dea0` trở lại (`3d290701`) — CHƯA chạy trên Unity với code mới; ĐỌC TRƯỚC (113)
- Khai 21/12 15:4x mở riêng U-83b để review; `U-83` vẫn khoá, KHÔNG chỉnh hình học hay lực đẩy.
- Sáu file lấy đúng từng byte từ `2884dea0`: `L28.json`, `L30.json`, `levelgen/{g7u.js,levels.js}`, `bench/{play.cs,waves.cs}`. Từ đó tới nay chỉ commit revert `d5bb926b` chạm vào chúng nên không đè gì mới. Bản này ĐÃ có T2 `shove 20` (`b07c29fb`); câu "git revert commit revert" ở (113) hết hiệu lực, đừng làm.
- Đã gộp `cg-good-20261221-153511-1192-20523`, không lấy `b1331de9` (đang chờ chấm).
- Biên dịch ngoài Unity (csc của Unity): game 0 lỗi 0 cảnh báo; `play.cs`, `waves.cs` 0 lỗi, mỗi file 1 cảnh báo CS0618 cũ. Không chạy lại web check (dữ liệu không đổi so với lần đã đo).
- **Khác lúc đo `2884dea0`:** `Sim.cs` có thêm U-103/U-104 (material chung, clone decor). Đọc diff: không đổi khối, bond, lực, settle. Vẫn phải nhìn decor L28/L30 trên Unity.
### Kế hoạch kiểm (lượt build, làm ĐẦU; sao lưu save trước)
1. `refresh_unity(force)`, 0 lỗi; vào Play lại (JSON cache). Xác nhận nạp đúng: L28 105 khối / 171 bond / 28 TNT / plan 11; L30 161 / 287 / 30 / plan 10.
2. `play.cs`, `/tmp/cbm/jobs.txt`: `28:F 30:F` (đứng yên 10 s: đủ bond, 0 thùng nổ, 0 điểm; dòng này in luôn khung Plan). Mốc khung cũ: L28 x 0.188–0.795 y 0.179–0.875; L30 x 0.197–0.812 y 0.145–0.878.
3. Lời giải: `28:S` ×10, `30:S` ×10, `30:P` ×3. **OOPS hiếm đã biết không phải FAIL, chỉ ghi số**: L30 khoảng 1/20 (Đ2, đá ốp T2 văng), L28 khoảng 1/26 (thùng bẫy WT). Cao hơn hẳn mức đó → nghi U-104, đo lại với `Sim.cloneDecor = false` trước khi giao.
4. Chụp L28, L30: plan, giữa sập, kết quả. Không khối hồng, không mất decor.
5. L1–5 P+B + khung; Console sạch; khôi phục save.
6. Report ghi tỉ lệ thắng / OOPS từng màn; handoff chép lại "Chuẩn chấm riêng" của U-83b trong QUEUE để Gemini không chấm theo cổng 100 %. Sau PASS: Gemini làm U-43 skin + U-45 chơi mù L28, L30.
- Hết việc ready chuẩn bị được: U-109, U-110 đã ở trong tag tốt (QUEUE cần Lead dọn), U-100d là `ProjectSettings/` ngoài vùng PREP.

## 2026-12-21 15:xx PREP (113): U-83 bị khoá (FAIL 5 lần) → đã revert khỏi wt; đọc mục này TRƯỚC (112)
- `test-20261221-1429` FAIL `2884dea0`: L30 1/20 OOPS ở Đ2 (đá ốp T2 #71/#75 văng qua khe 3.62 m trúng B), L28 1/6 OOPS ở Đ2 (2 thùng bẫy WT bị châm). QUEUE: U-83 "blocked — cần Khai review". KHÔNG làm tiếp tới khi Khai gỡ.
- **Sửa câu sai ở (112)** ("không phải revert gì"): relay đưa ws-unity về trước lần gộp, nên các commit U-83 của wt lại thành chưa gộp. Đã revert `7e2185bc 32ca68c7 70d8e154 cd090aec 9802b82c 6926e0ba` trong 1 commit; notes giữ nguyên. `Levels/`, `tools/levelgen/` khớp tag `cg-good-20261221-133027-1192-23475`; L28/L30 là bản của tag.
- **Khi Khai gỡ khoá:** `git revert` chính commit revert này để lấy lại L28/L30 + `play.cs`, `waves.cs`. Bản bị chấm còn có `T2 shove 20` của lượt build (`b07c29fb`), KHÔNG có trong wt. Gợi ý của Gemini, chưa đo: L30 dời B thêm +2..3 m về +x (hoặc ra khỏi dải z của đá ốp); L28 tách 2 thùng bẫy WT ra xa hơn.
### Lượt build kế: chỉ còn U-103 → U-104 → U-94a
- Kiểm theo mục "Kế hoạch kiểm" ở (112), đổi: `play.cs` không còn → L1–5 P+B dùng BENCH sẵn có; số `load.cs` ở L30 là của L30 trong tag, chỉ để so cũ / clone.
- Hàng đợi ghi ba việc này "SAU L30"; L30 đang khoá, theo luật "làm việc ready kế tiếp" thì làm được. Lead không đồng ý thì ghi lại QUEUE.
- Chưa có gì trong ba việc này chạy trên Unity. U-109, U-110 đã ở trong tag tốt (QUEUE cần dọn); U-100d là `ProjectSettings/`, ngoài vùng PREP. Hết việc chuẩn bị được.

## 2026-12-21 16:0x BUILD: U-103 / U-104 / U-94a đã chạy trên Unity (kết quả của kế hoạch 112/113)
- U-103 đạt; U-94a đạt; U-104: clone nhanh hơn 1–4 ms decor, tổng vẫn 120–174 ms. Thủ phạm: `CameraRig.SolvePivotAndDist` (→ `U-104b`) và settle.
- **Bẫy:** `Sim.subSteps` = 4, nên 1 `Step` = 4 lần `Simulate`. Settle 60 bước = 240 lần mô phỏng thật; đã thử bỏ vòng đọc vận tốc lúc settle: không nhanh hơn, đã trả lại.
- **Bẫy bench:** `FindFirstObjectByType<Game>` ngay sau `PlayLevel` có thể trả Game cũ (Destroy cuối khung hình) → `load.cs` giờ đọc `App.game`.

## 2026-12-21 17:xx PREP (116): U-127a, U-122, U-124 + U-126, U-121a — CHƯA chạy trên Unity; ĐỌC MỤC NÀY TRƯỚC
- Đã gộp `cg-good-20261221-164050-1192-23855`. `c322be89` (U-83b) đang chờ chấm nên KHÔNG gộp ws-unity. QUEUE mới đọc bằng `git show ws-unity:unity/.loop/QUEUE.md`.
- Biên dịch ngoài Unity (csc của Unity, nguồn wt): game 0 lỗi 0 cảnh báo; Editor 0 lỗi (10 cảnh báo UAL cũ ở `McpWatchdog`, `IconV5bStudio`); `play.cs`, `tapgrid.cs`, `waves.cs` ở C# 6: 0 lỗi. Mọi con số dưới đây là tính hoặc đọc code, chưa đo.
- **Bốn commit độc lập.** Một việc hỏng thì revert riêng commit đó, đừng giữ cả lô. `Volley.cs` là file mới: refresh để Unity sinh `.meta` rồi commit `.meta`.

### U-127a: L14 = bản v2
- `L14.json` = nội dung `L14v2.json` (guid cũ giữ), xoá `L14v2.json` + `.meta`. `levels.js` slot 14 lấy `U14v2`; dữ liệu slot 14 mà `build.js` chèn vào trùng từng byte bản v2 cũ. Lùi lại: `VARIANT=L14v1`. `play.cs` có `14:S` (3 đợt 2 / 4 / 6 TNT).
- Kiểm: Home → L14: 305 khối / 834 bond / 20 TNT. Lượt U-112 từng thấy kho 26 dù JSON 20: xem HUD ghi đúng 20 chưa. `14:F`, `14:S` ×10 (≥ 9 thắng), khung, chơi lại, thắng, thua; L13 và L15 nạp như cũ. Bot mù gần 0/10 và đường tắt góc 180° là lỗi đã biết (U-127b), không FAIL.

### U-122: chạm theo hình đang vẽ (`Game.cs`)
- `Tap` → `Aim`: (1) mesh vẽ gần camera nhất của mọi khối sống, nhà xanh và đế cũng che; (2) không có thì collider + `SitOnLook` như cũ; (3) hụt hoặc trúng đế → `SnapPick` 22 pt, cũng dò theo hình vẽ. Trúng nhà xanh vẫn "Protected!".
- Chạm hụt trên toà: luôn có tiếng + rung nhẹ (cả khi đang có bài học, cả khi hết TNT); L2 thêm chữ "Tap the building" ở lần hụt thứ 2. Giữ > 0.5 s vẫn tính là chạm; chạm nhanh trượt tới 18 pt vẫn tính.
- Bot và `PlacePlan` không đi qua đường này. Không đổi collider, HP.
- Kiểm: `bench/tapgrid.cs` (chưa chạy lần nào), `/tmp/cbm/tap.txt` = `12 2` trước, đúng rồi mới `12 1 2 3 … 30`. In % mới / % cũ, lệch > 0.05 m, ms. Đích ≥ 99 %, ≤ 8 ms. Nếu ms cao: thủ phạm khả dĩ là `CollectSeen` (gom ~2000 renderer mỗi lần chạm) hoặc 32 tia của `SnapPick`.
- Xem bằng mắt: tấm một mặt quay lưng với camera có chặn chạm không (phép thử của Game tính hai mặt; `tapgrid` dùng MeshCollider một mặt nên sẽ lộ ra). Chạm thật L2; kéo xoay và chụm hai ngón vẫn như cũ.

### U-124 + U-126: `Volley.cs` (Game, BotBench, `waves.cs` dùng chung)
- 1–3 quả giữ 0.2 s. Từ 4 quả: 0.12, 0.12, rồi ngắn dần. Từ quả đầu tới quả cuối, giờ game: bản A (mặc định) 12 quả 0.70 s, 20 quả 1.06 s, 30 quả 1.20 s; bản B 0.81 / 1.29 / 1.70 s; cũ 2.2 / 3.8 / 5.8 s. Ở 30 quả bản A khoảng cách còn 0.034 s, ngắn hơn 0.04 trong phiếu, vì trần 1.3 s.
- Khối giữ bom mất → quả đó nổ ngay tại chỗ, cách nhau 0.05 s; nhiều quả cùng mất thì 1–2 quả mỗi bước vật lý. **Giới hạn đã biết:** hơn ~12 quả mất khối cùng lúc thì quả cuối chờ quá 0.1 s (20 quả ~0.17 s), vì trần 2 quả/bước.
- TIMBER và slow 85 % chờ quả cuối. Loạt ≥ 4 quả: khựng hình, rung màn, tiếng, haptic mạnh nhất ở quả cuối; tối đa 5 tiếng nổ cùng lúc.
- Booster phá mất khối đang giữ bom (pha Plan) → bom đó nổ ngay (`LostCharges`).
- **Sửa kèm một lỗi, ghi vào handoff:** `WaveEnd` tính thua khi kho = 0 dù còn TNT đã gắn chưa nổ (đặt hết bom rồi dùng Ball/Strike là thua). Giờ còn bom trên toà thì chưa thua.
- So trước/sau không cần đổi code: `CityBlast.Volley.plan = '0'` + `Volley.chain = false` (nhịp cũ), `'A'`, `'B'`.
- Kiểm: L1–5 P+B ≥ 10 lượt mỗi bản, lệch ≤ 2 điểm; L6–30 lời giải 2 lượt/màn, 0 OOPS mới (L28 mốc 9/50, L30 0/13 theo U-83b); số lần nổ = số bom; giờ thật L2, L5, L14, L20, L28; fps ≥ 50. Thử bản A trước; A lệch thì B; cả hai lệch thì dừng, ghi số cho Khai. Không bù bằng HP/collider. Bot mù và `bots*.csv` cũ đo ở nhịp 0.2 s, không so thẳng với số mới.
- Thử tay: đặt hết TNT rồi dùng Ball ở L9; Ball đánh trúng khối đang giữ bom; thoát màn giữa loạt nổ.

### U-121a: chất lượng ảnh (`App.cs`)
- MSAA 4x + `allowMSAA`, aniso ForceEnable, `lodBias` ≥ 1.5, đặt sau khi tạo camera nên mọi mức chất lượng như nhau. Đọc cấu hình: `resolutionScalingMode 0`, không RenderTexture, không SetResolution → render đúng độ phân giải máy.
- Kiểm: `QualitySettings.SetQualityLevel(2)` TRƯỚC khi Play, đọc lại `antiAliasing == 4`; ảnh cắt 100 % trước/sau ở 1179×2556 và 1320×2868 → `mac-shots/u121a/`; fps không giảm quá 10 %. FPS máy thật chưa đo. Cuối lượt trả mức 5, xem `git status` không dính `ProjectSettings/`.

### Còn lại, chưa làm
- U-134 (bộ chụp UX), U-129a (monetization), U-125b, U-130a, U-127b. Dừng ở đây để lô chưa đo không quá lớn; PREP sau làm U-134 rồi U-129a.
- U-100d là `ProjectSettings/`, ngoài vùng PREP.

## 2026-12-21 17:5x PREP (117): U-129a, U-134 — CHƯA chạy trên Unity; ĐỌC SAU mục PREP (116)
- Đã gộp `cg-good-20261221-171225-1192-16262` (U-83b PASS), không xung đột. Lô chờ kiểm giờ có 7 việc: 5 việc ở mục (116) + 2 việc dưới. Mỗi việc một commit, hỏng thì revert riêng.
- Biên dịch ngoài Unity (csc của Unity, nguồn wt): game 0 lỗi 0 cảnh báo (cả bản có và không có define `UNITY_EDITOR`); Editor 0 lỗi; `iap.cs`, `uxtour.cs` ở C# 6: 0 lỗi. Chưa số nào dưới đây là số đo.
- `Store.cs` là file mới (cùng `Volley.cs`): refresh để Unity sinh `.meta` rồi commit `.meta`.

### U-129a: mua hàng và nhận thưởng (`Store.cs` mới, `Services.cs`, `Economy.cs`, `Screens.cs`, `Overlays.cs`, `App.cs`, `Game.cs`)
- **Lỗi gốc:** quà nằm trong hàm của nút bấm. App đóng, hoặc phụ huynh duyệt sau, là trả tiền mà không có quà. Giờ mọi giao dịch đã trả tiền đi qua `Store.Deliver(sku, mã giao dịch)`: quà tính theo mã sản phẩm, lưu quà và mã giao dịch trong một lần ghi, mã đã có thì không cộng nữa.
- `IIAP` đổi hợp đồng: `Deliver`, `BuyResult` (Ok / Cancel / Fail / Pending), `Restore(ok, owned)`. U-129b viết Unity IAP theo hợp đồng này: chỉ báo xong giao dịch với store khi `Deliver` trả về true.
- Không có quảng cáo thưởng sẵn sàng → ẩn nút ×2, không cho xu. **L1–4 trước đây luôn ×2 miễn phí, giờ mất hẳn** (quảng cáo thưởng mở từ L5). Người chơi mới ít hơn tối đa 20 xu/màn. Ghi vào handoff để Khai biết.
- Booster chưa mở: "UNLOCKS AT LV.N", nút xám "LV.N", không bán (trước mua là mở khoá sớm). Demolition / Mega cũng khoá khi chưa có booster nào.
- Giá: store có giá thì dùng giá store, chữ dài tự co. `$x.xx` chỉ hiện ở Editor và bản development. **Bản TestFlight chưa có SDK sẽ hiện "—" ở mọi nút giá, và thẻ thua thiếu xu không còn gói $4.99** (bấm vào cũng chỉ báo Store unavailable). Khai muốn thấy đủ luồng trên máy thì cần `CB_TEST_STORE` của U-129b.
- Rescue Pack đến muộn (thẻ thua đã đóng): 3 TNT đổi thành 900 xu, đúng giá một lần cứu. Đây là lựa chọn của Claude, không có trong phiếu → ghi NEEDS_REVIEW.
- Quảng cáo SDK trả lời 2 lần: chỉ tính lần đầu. Interstitial: đọc lại code, chỉ gọi từ thẻ thắng và dừng khi có Remove Ads; không phải sửa.
- Kiểm: Play, đứng ở Home, chạy `bench/iap.cs` → phải trả `OK`. Bảng: 12 món × 7 kiểu kết thúc (xong, trả lời 2 lần, huỷ, lỗi, chờ duyệt, giao muộn, app chết), restore, bản không SDK, Shop ở L4 và L11. FAIL thì xem `/tmp/cbm/iap.txt`.
- Kiểm tay: Shop ở L4 / L11 / L20 (nút khoá, giá không tràn); thẻ thua thiếu xu mua gói rồi chơi tiếp được, ví cộng đúng 1 500; mua 1 000 xu trên thẻ thua thì nút cứu đổi sang trả xu; thắng L3 (không ×2, NEXT ở giữa) và L6 (×2 giả lập +20 đúng 1 lần); L1–5 P+B như cũ.
- Xem bằng mắt: giá "1.234.000 ₫" có hiện được ký tự ₫ với font Barlow không (`Services.IAP = new MockIAP()` rồi mở Shop).
- Chưa làm, thuộc việc khác: `IapCatalogExporter` vẫn chép tay số của `Economy.cs` (U-129b); quà ngày ăn gian được bằng đổi giờ máy (U-133).

### U-134: `bench/uxtour.cs`, 25 ảnh
- Chạy ở **Edit mode** (tự vào và thoát Play). Chờ `DONE` ở `/tmp/cbm/uxtour.txt`. Ra `unity/mac-shots/uxtour/*.jpg` 660×1434 + `index.md`.
- Tự đổi Game view 1320×2868, quality 2, save tạm; xong trả lại hết. Nếu Unity chết giữa chừng, save thật nằm ở `/tmp/cbm/uxtour-save.txt` và script không chịu chạy lại cho tới khi khôi phục.
- Thẻ thua, chơi tiếp và OOPS được gọi thẳng với % đặt tay (sau một vụ nổ thật); thẻ thắng L5 là thắng thật. Vùng an toàn chỉ áp cho cột UI, chưa áp cho khung hình 3D.
- Kiểm: đủ 25 ảnh, 0 lỗi Console, `save same True`, ≤ 90 s, `git status` không dính `ProjectSettings/`. Nhìn từng ảnh xem có đúng tên màn hình không; ảnh 18 và 19 có thể phải chỉnh giây (0.62 / 0.85).
- Luật "người chấm chạy lại nếu bộ ảnh cũ quá 3 giờ" phải nằm trong `prompt-*.md`, ngoài vùng của Claude → nhắc Lead ở NEEDS_REVIEW.

### Còn lại, chưa làm
- U-125b, U-135, U-130a, U-127b, U-129b. Dừng ở đây: 7 việc chưa đo đã là nhiều cho một lượt build 50 phút. Nếu không kịp, thứ tự kiểm: U-127a, U-122, U-124 + U-126, U-121a, U-129a, U-134.

## 2026-12-21 20:xx PREP (118): gỡ xung đột wt-claude, U-127b dựa trên số đo sai — ĐỌC TRƯỚC khi làm U-127b
**1. Nhánh wt-claude.** 6 commit U-130a / U-132 / U-133 và phần dở U-125b đã có trong `ws-unity` dưới mã khác, rồi được sửa tiếp; giữ ở wt thì lượt gộp kế xung đột 8 file. Đã commit phần dở U-125b (trùng `749aef34`) rồi revert cả 7 trong wt. Ngay sau revert, `git merge-tree` ra đúng cây của `ws-unity`. Việc "so từng chỗ sửa dở" ở U-149 coi như xong: không có gì mới để giữ. Đã gộp `cg-good-20261221-174417-1192-19722`.

**2. U-127b: lỗi (2) và (3) trong phiếu là số đo của L14 CŨ, không phải v2.**
- Lỗi trong `BotBench.Start()`: nó gọi `Stop()`, `Stop()` xoá `levelRes`, nên lần đo "u112-L14v2" 20/12 20:38 đã nạp `L14.json` lúc đó (v1). Bằng chứng: kho 26 (v2 là 20); chuỗi kết quả cùng dạng lần đo v1 09:43 (`7v0=4`, `11v0=9 11v0=15 4v0=18`, `11v2=99`).
- Vậy v2 CHƯA từng được bot mù đo trên Unity. "Đường tắt góc 180° bằng 11 TNT" và "mới gần 0/10" không áp cho v2. Lời giải 11/11 và 10/10 của v2 (chơi thật) không đi qua BotBench, vẫn đúng.
- Dò tia trên khối của `L14.json` (4 góc, camera 60–150 m, bước 0.5 m): 0 viên trụ lộ.
- Đã sửa `BotBench.Start()` giữ `levelRes` / `levelResSlot`. CHƯA compile.
- Mới: `tools/levelgen/blind.js`, 3 bot mù trên bản web (gần đúng, chỉ để so các bản với nhau). Chạy v1 ra lại dạng Unity: mới `7v0=4`, giỏi chọn góc 180°.

| Web | mới | thường | giỏi | thắng đợt 1 |
|---|---|---|---|---|
| v1 (cũ), 6 lượt | 0/6 | 1/6 | 0/6 (Unity 10/10) | 0 |
| **v2 (đang trong game)**, 10 lượt | 10/10 | 0/10 | 10/10 | 0 |
| thử nhà 1 tầng cao 8 m, 4 màu, 10 lượt | 8/10 | 0/10 | 0/10 | 0 |

  Bot web gần như lặp lại y nhau giữa các lượt, nên 10/10 không phải tỉ lệ thắng 100 %. Unity và web lệch nhau ở v1 (giỏi), đừng đọc thành số Unity.
- Bản 1 tầng: lời giải 10 lượt TB 86.8, thấp nhất 84.0 (rớt chuẩn). KHÔNG giữ trong code. Nhà 1 tầng 5 m chưa thử: camera chỉ chúc ~21°, nhà 5 m để lộ phần trên của trụ 7.5 m.
- `L14.json` KHÔNG đổi.

**Lượt build:** (1) compile; (2) `BotBench.StartBlind("14", 10, "L14v2-that")`, `Tick(25)` tới DONE; dòng trong `bots-runs.csv` phải ghi kho 20; (3) có số thật rồi mới quyết: không ai thắng đợt 1 và đủ dải thì đề nghị Lead đóng mục (2), (3), chỉ còn (1) "4 toà nhỏ dáng khác nhau" là việc hình; chưa đạt thì chỉnh theo số mới, so bằng `blind.js` trước. (4) Ghi NEEDS_REVIEW để Lead và Khai biết số L14 v2 cũ bị sai.
- Các lần khác từng dùng `levelRes` cũng nghi sai như vậy; tìm trong metrics trước khi trích lại.

**3. Còn lại.** U-149 cần Unity, làm đầu lượt. U-109, U-110 vẫn ghi `ready` trong QUEUE dù code đã xong (PREP 91, 92, 95) → nhờ Lead cập nhật. U-100d là `ProjectSettings/`, ngoài vùng PREP.

## 2026-12-21 21:xx PREP (119): bộ đo cho U-149 mục (2), (3), (4) — CHƯA chạy trên Unity
- KHÔNG gộp gì: `d90a83aa` đang chờ chấm; tag tốt mới nhất trong STATE (`cg-good-20261221-174417-1192-19722`) đã có sẵn trong wt. Code cần đo chỉ có ở `ws-unity`, nên lượt này chỉ thêm 2 file mới, không sửa file game nào.
- Biên dịch ngoài Unity (csc của Unity, nguồn `ws-unity` lúc `f898da3c`): game 0 lỗi, 1 cảnh báo có sẵn (`Overlays.cs` 1212, biến `syncStepUi` không dùng); `wallet.cs`, `fxcost.cs` ở C# 6: 0 lỗi, 0 cảnh báo. Chưa có số đo nào.

### `bench/wallet.cs`: mục (2) ví và (3) Reduce Motion
- Cách chạy: Play, đứng ở Home, chạy file, chờ `DONE` ở `/tmp/cbm/wallet.txt` (ước chừng 8–10 phút theo thời lượng các ca). Ảnh các màn khi bật Reduce Motion: `/tmp/cbm/wallet-*.png`.
- Phần ví: thắng lại màn cũ, rương 5/5, chuỗi 3/5/7, Boss, ×2, chạm bỏ qua ở 5 thời điểm, chạm 3 lần mở rương, SKIP, rời thẻ giữa lúc xu bay, NEXT; quà ngày 1/6/7, mở từ Shop, bỏ qua ở 21 thời điểm. Ca chính chạy cả khi bật Reduce Motion. Số mong đợi gõ tay.
- Mỗi ca so: save, save trên đĩa, ví trên thẻ (không tụt, không vượt save), số `+N`, vạch rương, rồi ví ở Home hoặc HUD màn sau.
- Phần Reduce Motion: dòng `MOVE rm1 …` liệt kê thứ còn chuyển động, để đọc và xét, không tự tính là FAIL. `rm0` là đối chứng, phải thấy chuyển động.
- Thắng bằng cách gọi thẳng `Game.Win()` với 95 %, không chơi cú nổ. Dòng cuối có số lần chạm không đi qua EventSystem kèm thứ nằm đè lên nút: đọc dòng đó, một nút bị che cũng là lỗi.
- Script chết giữa chừng thì save thật nằm ở `/tmp/cbm/wallet-save.txt` và script không chịu chạy lại tới khi khôi phục (`fxcost-save.txt` cũng vậy).

### Lỗi thấy khi đọc code, dự đoán `wallet.cs` sẽ bắt được
- `Screens.DailyGiftCeremonyRoutine`: chạm bỏ qua đúng khung hình có một đồng xu vừa tới ví thì ví ở Home hiện THIẾU xu tới lần làm mới sau. Save vẫn đúng. Lý do: đoạn bỏ qua ghi số đúng trước, rồi trong cùng khung hình hàm của đồng xu ghi đè số cũ (`Destroy` chỉ xoá ở cuối khung). Shop không bị vì `LateUpdate` ghi lại mỗi khung.
- Sửa 1 chỗ, trong `UI.Run(UI.Tween(0.36f, u => {` của `Screens.cs`: `if (crt == null) return;` → `if (skip || crt == null) return;`. Chưa sửa ở wt vì wt chưa có hàm này. Chạy `wallet.cs` TRƯỚC khi sửa để có bằng chứng, sửa xong chạy lại. Ca `daily 6, skip at …` không FAIL lần nào thì vẫn nên sửa, nhưng ghi là chưa tái hiện được.
- `UI.Bump` không xét Reduce Motion: bấm ×2 thì số `+N` và ví vẫn nảy. Dự đoán có dòng `MOVE rm1 win-x2`. `UIKit.cs` là file art → nếu cần sửa thì giao Gemini.
- Nhỏ: chạm lên thẻ thắng sau khoảng 0.8 s không bỏ qua được gì; chạm trong khoảng 0.8–1.4 s ở màn 5/5 làm rương trên thẻ hiện đã mở trước cảnh mở rương. Không sai số xu.

### `bench/fxcost.cs`: mục (4) khung hình
- Đặt Game view 1320×2868 trước, Play, đứng ở Home, chạy, chờ `DONE` ở `/tmp/cbm/fxcost.txt` (~3 phút). Tự đặt quality 2 và bỏ giới hạn fps, xong trả lại; vẫn xem `git status` không dính `ProjectSettings/`.
- Home, L14 lúc đặt bom, thẻ thắng L5, L20: đo 3 lượt có hiệu ứng xen 3 lượt tắt hiệu ứng. Cú nổ L14 chỉ có số tuyệt đối.
- **"Tắt hiệu ứng" không phải "bản trước".** Nó cho biết giá của hiệu ứng menu/thẻ thắng. Phiếu đòi trước/sau: muốn đúng thì chạy cùng file trên bản `cg-good-20261221-174417` (đã biên dịch được với bản đó) và so cột `on`; guồng cấm checkout nên cần Lead sắp. Không có thì ghi rõ là chỉ đo có/tắt.
- Đây là số Editor, không phải số iPhone. Vượt 10 % thì ghi lỗi như phiếu.

### Thứ tự lượt build
1. Verdict của `d90a83aa` FAIL thì sửa trước. 2. `wallet.cs` → sửa `Screens.cs` → chạy lại. 3. `fxcost.cs`. 4. Ghi `reports/research-*-u149.md` phần 2, đóng U-149.
- Việc Claude còn lại: U-127b chờ Lead xem lại đề bài; U-100d là `ProjectSettings/`, ngoài vùng PREP; U-109, U-110 vẫn ghi `ready` dù code đã xong → nhờ Lead cập nhật.

## 2026-12-21 21:xx PREP (120): U-149 sửa ví ở quà ngày + `clip.cs` thu tiếng — CHƯA chạy trên Unity
- Đã gộp `cg-good-20261221-205901-27824-4966` (`d90a83aa` PASS). Biên dịch ngoài Unity trên cây này: game 0 lỗi, 1 cảnh báo có sẵn (`Overlays.cs` 1212); `clip.cs`, `wallet.cs`, `fxcost.cs` ở C# 6: 0 lỗi (`clip.cs` 1 cảnh báo có sẵn, biến `blastAt`).
- **`Screens.DailyGiftCeremonyRoutine`:** `if (crt == null) return;` → `if (skip || crt == null) return;`. Thay cho kế hoạch "chạy `wallet.cs` trước rồi mới sửa" ở PREP 119: sửa sẵn để lượt build khỏi biên dịch thêm một lần.
  - Lỗi này mới thấy khi đọc code, CHƯA tái hiện. Báo cáo phải ghi đúng như vậy. Muốn có bằng chứng: tạm bỏ `skip ||`, chạy các ca `daily 6, skip at …`, trả lại, chạy lại.
- **`clip.cs` (tiếng cho U-126):** bỏ Mute Audio ít nhất 4 s trước khi quay (trước: cùng khung hình). Dòng kết quả thêm: đồng hồ DSP chạy bao nhiêu giây, Unity có ở trước không, game có tắt tiếng không, số mẫu thu được, `NO SOUND` nếu câm. Đây là thử theo gợi ý của Gemini, chưa biết có hết câm không.
  - Thử 1 clip trước: `/tmp/cbm/clip.txt` = `14 A 1 /tmp/cbm/L14-tieng.mp4`. Vẫn câm thì thêm dòng đầu `front` (đưa Unity lên trước, chiếm bàn phím trong lúc quay). Vẫn câm nữa thì ghi NEEDS_REVIEW và dừng, không dò thêm; có tiếng thì quay lại 4 clip `u124`.

### Thứ tự lượt build
1. Compile. 2. `wallet.cs` (cách chạy và cách đọc: PREP 119). 3. `fxcost.cs`. 4. `clip.cs`. 5. Ghi phần 2 vào báo cáo U-149, cập nhật QUEUE.
- Không chuẩn bị được thêm: U-127b chờ Lead viết lại đề bài; U-100d là `ProjectSettings/`; U-109, U-110 code đã xong mà QUEUE vẫn ghi `ready`.

## 2026-12-21 22:xx PREP (121): đã gộp tag tốt mới nhất, KHÔNG có việc code nào chuẩn bị được
- Gộp `cg-good-20261221-213540-27824-19835` (`U-150`, `U-105`, `U-38`), không xung đột. KHÔNG gộp `ac387412` (`U-149` phần 2) vì đang chờ Gemini chấm. Không sửa file game nào, chưa compile lại.
- Các dòng của Claude còn ghi `ready` trong QUEUE, đã rà từng dòng:
  - `U-109`, `U-110`: code đã vào từ 20/12 (`6c341e23`; `468c1ea6`, `d213dbc4`). QUEUE ghi trễ, nhờ Lead cập nhật.
  - `U-100d`: chỉ sửa `ProjectSettings/`, ngoài vùng được phép. Cần Lead/Khai làm hoặc cho phép riêng.
  - `U-127b`: chờ Lead viết lại đề bài (NEEDS_REVIEW 21/12 21:0x). Chưa làm trước mục (1) dáng 4 toà: đổi dáng là đổi độ khó, mà mục tiêu độ khó đang chờ viết lại.

### Lượt build kế
1. `ac387412` FAIL thì sửa trước (chỉ 2 chỗ trong `Screens.cs`: cụm PLAY khi có chuỗi, `skip ||` ở quà ngày). 2. PASS mà QUEUE chưa đổi thì không có việc build; chờ Lead chốt `U-127b` hoặc Khai chọn `U-98`, `U-146`.

## 2026-12-21 22:xx PREP (122): U-135 mục (6), (7) — code xong, CHƯA chạy trên Unity
- Đã gộp `cg-good-20261221-220755-27824-17481` (`ac387412` PASS), không xung đột. Đề bài (6), (7) lấy từ QUEUE của `ws-unity` (`087c66c8`, chưa có trong tag); QUEUE ở wt chưa có, không sửa ở đây để khỏi xung đột.
- Biên dịch ngoài Unity (csc của Unity, nguồn wt): game 0 lỗi, 1 cảnh báo có sẵn (`Overlays.cs` `syncStepUi`); `bench/tntgroup.cs` ở C# 6: 0 lỗi. Chưa có số đo hay ảnh nào.
- **(6) `Game.GroupTnt` + `Hud.TntCount`:** TNT cách nhau dưới 24 pt trên màn (điểm đặt, đo mỗi khung hình) chung một hình, nhãn "×N" góc trên phải. Hình được giữ là quả gần camera nhất. Xoay camera thì tự tách/gộp lại; đã gộp thì quá 28 pt mới tách, để khỏi nháy. Quả đứng riêng KHÔNG có nhãn (tính là 1). Hình bị gộp không toé lửa.
  - Chỉ là phần nhìn: kho, điểm nổ, vòng nét đứt dưới đất, nhịp nổ không đổi. Trong loạt nổ, số trên nhãn giảm dần theo quả đã nổ.
  - Nhãn là viên đỏ đơn giản; Gemini chỉnh phần nhìn nếu cần.
- **(7) một câu mỗi lúc:** bỏ toast "Net ready!" (nút Net và `ArmNet` ở TRY AGAIN), bỏ luôn "Tap to swing" / "Tap a building" khi bật Ball / Strike (nút và booster chọn trước màn). Dòng trên dock đã nói cùng ý ("Tap building to swing!" / "to strike!") và mất ngay khi chạm toà; Ball còn 1 lượt vung thì dòng đó hiện lại.
  - Khác câu chữ phiếu: phiếu ghi "xoá ngay" toast, ở đây toast không còn hiện, vì để lại thì lúc vừa bật vẫn có hai câu. Giữ toast "Safety Net off" khi tắt lưới.

### Kiểm ở lượt build (theo `TESTER.md`, không đụng kết cấu)
1. Compile, Console 0 lỗi.
2. `bench/uxtour.cs`, xem ảnh 07, 08, 17, 18, 19: ảnh 08 thấy nhãn ×N rõ; 17 chỉ có dòng "Net armed — place TNT!"; 19 không còn "Tap a building".
3. L14 đặt 20 quả rồi chạy `bench/tntgroup.cs` (chỉ đọc): cần `sum 20 OK` và `closest pair … OK`. Xoay camera ~90° chạy lại.
4. Đặt chồng 3 quả một chỗ: nhãn ×3, nảy khi thêm quả (Reduce Motion: không nảy). BLAST: số giảm dần, nổ hết không còn nhãn sót. Bị thua rồi cứu: nhãn đúng với quả còn lại. Nhãn không đè nút BLAST / booster.
5. Ball: bật → 1 dòng ở dock; vung lần 1 → dòng ẩn lúc vung rồi hiện lại; lần 2 → mất hẳn. L9 (bài ép dùng Ball) vẫn hiểu phải chạm toà khi không còn toast.
6. Mục (5) của phiếu vẫn CHƯA làm, cần Unity: % phá sau 1 quả Ball (2 lần vung) ở L9, L14, L20, mỗi màn 1 lượt, ghi báo cáo; không đổi lực.
7. Cập nhật QUEUE U-135 → awaiting test.
- Việc khác của Claude không đổi so với PREP 121 (`U-127b` chờ Lead, `U-100d` ngoài vùng, `U-109`/`U-110` đã xong). `U-146`, `U-157`, `U-98` chờ Khai.

## 2026-12-21 PREP (123): gộp tag tốt mới, không còn việc chuẩn bị được
- `wt-claude` đi thẳng tới `cg-good-20261221-232949-27824-29176`, không xung đột; không còn commit code riêng chờ gộp. U-135 (6), (7) đã nằm trong tag.
- Rà lại diff `47969d6a` (chỉ đọc mã): không thấy lỗi. `charges` không bị gỡ lẻ trong màn nên nhãn ×N không bị bỏ sót khi danh sách đổi.
- Không có việc `ready` làm được: `U-127b` chờ Lead viết lại đề bài; `U-100d` chỉ sửa `ProjectSettings/`, chờ Lead/Khai làm tay; `U-83` blocked; `U-98`, `U-146`, `U-157` và lực Wrecking Ball chờ Khai (`NEEDS_REVIEW.md`).
- Lượt build kế: không có gì phải compile hay kiểm từ PREP này.

## 2026-12-22 00:xx PREP (124): gộp tag tốt mới, không còn việc chuẩn bị được
- `wt-claude` đi thẳng tới `cg-good-20261222-000743-27824-20106` (art L28, L30 của Gemini), không xung đột. Không sửa file game nào.
- QUEUE không có việc Claude nào làm được: `U-127b` ghi `ready` nhưng chờ Lead viết lại đề bài; `U-100d` chờ Lead/Khai làm tay; `U-83`, `U-98` blocked; `U-146`, `U-157` và `U-160` (mới, 21/12 23:47) chờ Khai duyệt.
- Lượt build kế: không có gì phải compile hay kiểm từ PREP này.

## 2026-12-22 02:xx PREP (125): U-172 mẹo khi thua đúng lý do — code xong, CHƯA compile, CHƯA chạy trên Unity
- Tag tốt mới nhất đã có sẵn trong nhánh. `37f33f6e` (`U-127b`) đang chờ chấm nên KHÔNG gộp. Hai bên cùng sửa `levels.js` nhưng khác dòng.
- **(1) `Overlays.cs` ~1585:** thua vì hỏng nhà xanh (OOPS) ở MỌI màn hiện "Tip the tower away from the blue building."; trước chỉ dưới L19. Thua thiếu % vẫn hiện `ftip`.
- **(2)** Chữ "clinic" chỉ có ở `ftip` L26, đã bỏ. Tên trong `keepName` không hiện cho người chơi nên giữ nguyên.
- **(3) `ftip` L19–L30:** đối chiếu với ảnh góc mở màn (L24, L25 chưa mở ảnh, chỉ so với lời giải) và lời giải trong `levels.js`. Sửa cả JSON lẫn `levels.js`, chỉ đổi câu chữ, không xuất lại màn:

| Màn | Cũ | Mới | Vì sao |
|---|---|---|---|
| L19 | Rubble flies. Raise the Safety Net before you BLAST. | Tip the tall tower along the red houses. | câu cũ là mẹo nhà xanh, sai khi thua thiếu % |
| L20 | Drop both spires back onto the nave. Turn the view. | Turn the view. Drop both towers back onto the red hall. | "nave" khó hiểu |
| L22 | Two jobs. Keep TNT for the ferry hall. | Two jobs. Save TNT for the red building on legs. | không nhận ra nhà phà |
| L26 | Drop the tower on the sheds, not the blue clinic. | Drop the tower onto the containers. | thứ nhìn thấy là container |
| L28 | Open the pump house first. Then light the drums inside. | Turn the view. Blast the red drums under the tall tower. | nhà bơm bị bồn che ở góc mở màn; "tall" để khỏi nhầm tháp nước cạnh nhà xanh |
| L30 | Two towers, two ways down. Turn the view for the far one. | Blast the red drums. Then hit the stone tower from behind. | câu cũ chỉ sai toà: toà phải xoay là toà đế đá GẦN camera |

- Giữ nguyên L21, L23, L24, L25, L27, L29. Câu dài nhất 58 ký tự. Câu cũ còn trong `levels-gd/U*/1-GD-SPEC.md`, chưa sửa.

### Kiểm ở lượt build (chỉ đổi chữ, không cần chơi lại 10 lượt)
1. `refresh_unity` (force), compile, Console 0 lỗi; khởi động lại Play vì JSON màn được nạp một lần.
2. Thẻ OOPS ở L19, L26, L30: hiện mẹo nhà xanh. L19 trở lên có thêm dòng bật lưới: xem không đè nhau.
3. Thẻ thua thiếu % ở L19, L20, L22, L26, L28, L30: hiện câu mới, gọn 2 dòng.
4. L28: đi đúng theo câu mới (xoay, đặt TNT cạnh thùng đỏ dưới toà cao mà KHÔNG phá nhà bơm trước) 1 lượt. Không ăn thì đổi câu; ghi kết quả.
5. Chép bảng trên vào báo cáo; QUEUE `U-172` → awaiting test.
- Việc khác: `U-173` và các việc proposed chờ Khai; `U-100d` ngoài vùng.

## 2026-12-22 PREP (126): gộp tag tốt mới, U-172 đã sẵn sàng cho lượt build
- Gộp `cg-good-20261222-015235-27824-11891` (`U-127b` L14 v3, PASS) vào `wt-claude`, không xung đột. Không sửa thêm file game nào.
- Rà lại `U-172` sau khi gộp: khác tag chỉ ở `Overlays.cs`, 6 JSON màn (L19/20/22/26/28/30), `levels.js` và notes; `node --check` sạch; `ftip` L14–L30 trong JSON khớp bộ dựng màn. CHƯA compile, CHƯA chạy trên Unity.
- Lượt build kế: làm đúng mục "Kiểm ở lượt build" của PREP 125 ở trên. Sau đó QUEUE không còn việc Claude nào `ready`; `U-146`, `U-157`, `U-173` chờ Khai, `U-100d` chờ Lead/Khai làm tay.

## 2026-12-22 PREP (127): gộp tag tốt mới, không còn việc chuẩn bị được
- Gộp `cg-good-20261222-023351-27824-19905` (`U-171`, `U-127c`, PASS) vào `wt-claude`, không xung đột. Không sửa file game nào. KHÔNG gộp `ws-unity` vì `f505825d` (`U-172`) đang chờ Gemini chấm.
- `Assets/Scripts` và `Resources/Levels` ở đây giống hệt `ws-unity`; `ws-unity` chỉ có thêm bench `u172.cs`, `u172b.cs`.
- QUEUE không có việc Claude nào `ready`: `U-83` blocked, `U-98` chờ chọn hướng; `U-146`, `U-157`, `U-173` chờ Khai; `U-100d` chờ Lead/Khai làm tay; `U-77f`, `U-94b` để sau.
- Lượt build kế: không có gì phải compile hay kiểm từ PREP này. `U-172` FAIL thì sửa theo báo cáo trước. Code của `U-172` vẫn nằm trong `wt-claude`, nên nếu `ws-unity` bị quay lui thì lần gộp sau sẽ đưa nó vào lại: phải sửa cùng lượt đó.

## 2026-12-22 PREP (128): U-172 đã PASS, không còn việc chuẩn bị được
- Gộp `cg-good-20261222-024243-27824-30103` (`U-172`, PASS `test-20261222-0245.md`) vào `wt-claude`, không xung đột. Không sửa file game nào. So với `ws-unity` chỉ còn khác `notes-claude.md` và `notes-gemini.md`.
- Dặn dò về `U-172` ở PREP 127 (quay lui, sửa nếu FAIL) hết hiệu lực. Dòng `U-172` trong QUEUE vẫn ghi `awaiting test`: Lead đổi thành `done`, đừng làm lại.
- QUEUE không có việc Claude nào `ready`: `U-83` blocked; `U-98` chờ chọn hướng; `U-146`, `U-157`, `U-161`, `U-173` chờ Khai; đường tắt L28 (thắng với 5 và 9 TNT) chờ Khai chơi thử, xem NEEDS_REVIEW.
- Lượt build kế: không có gì phải compile hay kiểm từ PREP này.

## 2026-12-22 PREP (129): không có việc `ready`; chẩn đoán lỗi `%` kẹt ở L10 (chỉ đọc mã, CHƯA sửa, CHƯA tái hiện)
- Tag tốt mới nhất `cg-good-20261222-024243-27824-30103` đã có sẵn trong `wt-claude`, không gộp gì. QUEUE đọc từ `ws-unity` (`ed4e1b28`): `U-180`, `U-181` là của Gemini; `U-182`, `U-146`, `U-157`, `U-173` chờ Khai; `U-100d` ngoài vùng; `U-83`, `U-98` blocked.
- **Lỗi Gemini báo (`reports/u141-20261222-L14-L10-L11.md`, L10 `moi #2`): toà đổ sau khi đã về `Plan`, `%` đứng ở 49,8.** Chưa có mã U, đề nghị Lead mở phiếu.
  - Vì sao `%` kẹt: `sim.Tick` vẫn chạy ở `Plan` (`Game.cs:226`), nhưng `pct`/`coll` chỉ tính lại ở `Boom`/`Settle`/`Booster` (`Game.cs:252`), và thắng/thua chỉ xét trong `WaveEnd`.
  - Vì sao hết đợt sớm (suy từ mã): `WaveDone` (`Game.cs:1062–1063`) coi là xong khi dưới 3 khối chạy nhanh hơn 1 m/s (`Sim.MovingCount`). Toà nghiêng chậm có mọi khối dưới 1 m/s nên lọt. Nhánh `t > 10` thì kết thúc dù còn khối đang rơi.
  - **Có thể nặng hơn báo cáo:** nếu đó là quả TNT cuối, `WaveEnd` gọi `Lose` ngay (`Game.cs:1073`), nên toà đang đổ vẫn bị xử thua. Chưa thấy lượt nào ghi lại, cần thử.
- **Cách sửa đề xuất (nhỏ, không đổi vật lý):**
  1. Ở `Plan`, khi thế giới còn động: tính lại `pct`, `coll` và thanh `%`. Khi đã yên (`calmSteps` đủ 0,5 s) mà `pct >= target` và `coll <= keepMax` thì gọi `Win()`. Không chạy khi đang có bài dạy, đang vung Ball hoặc thẻ đang mở.
  2. Trước khi `Lose` vì hết TNT: nếu còn khối đang rơi hoặc nghiêng thì chờ thêm, có trần khoảng 3 s, rồi tính lại.
  3. Lead cần chốt: toà đổ muộn ở `Plan` đè hỏng nhà xanh quá mức thì xử OOPS ngay hay để tới đợt sau.
- Không nên siết ngưỡng chung trong `WaveDone`: đổi nhịp mọi màn, và `BotBench.cs` có dùng `MovingCount` nên số đo bot cũ có thể hết so được.
- Kiểm khi làm: L10 lặp lại kiểu chơi `moi #2` (hạ tháp phải, rồi dọn nhà chợ); 1 lượt mà toà đổ sau quả TNT cuối; L1, L14 không đổi nhịp hết đợt.
- Lượt build kế: không có gì phải compile hay kiểm từ PREP này.

## 2026-12-22 PREP (130): vẫn không có việc `ready`
- `wt-claude` đã có tag tốt mới nhất `cg-good-20261222-024243-27824-30103` (`git merge` báo đã cập nhật). QUEUE ở `ws-unity` (`e01f6c64`): không có dòng Claude nào `ready` hay FAIL; lỗi `%` kẹt ở L10 (PREP 129) vẫn chưa có mã U. Không sửa file game nào.
- Lượt build kế: không có gì phải compile hay kiểm từ PREP này. Có phiếu cho lỗi L10 thì làm theo đề xuất ở PREP 129.

## 2026-12-22 PREP (131): gộp tag tốt mới, vẫn không có việc `ready`
- Gộp `cg-good-20261222-045704-27824-13902` (`U-180`, `U-181` của Gemini, PASS `test-20261222-0457.md`) vào `wt-claude`, không xung đột. Không sửa file game nào.
- QUEUE ở `ws-unity` (`482335ad`): không có dòng Claude nào `ready` hay FAIL. `U-182` (OOPS tự tiêu Safety Net) mới ở mức `proposed`, chờ Khai. Lỗi `%` kẹt ở L10 (PREP 129) vẫn chưa có mã U.
- Lượt build kế: không có gì phải compile hay kiểm từ PREP này.

## 2026-12-22 PREP (132): không có việc `ready`
- `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261222-045704-27824-13902` (đã gộp ở PREP 131, `Already up to date`).
- QUEUE ở `ws-unity` (`8f4b7257`): không có dòng Claude nào `ready` hay FAIL; `U-182` vẫn `proposed` chờ Khai. Không sửa file game nào.
- Lượt build kế: không có gì phải compile hay kiểm từ PREP này.

## 2026-12-22 PREP (133): không có việc `ready`
- `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261222-045704-27824-13902` (`Already up to date`).
- QUEUE ở `ws-unity` (`f87e60d4`): không có dòng Claude nào `ready` hay FAIL. `U-182` vẫn `proposed` chờ Khai; `U-183` mới là của Gemini. Lỗi `%` kẹt ở L10 (PREP 129) vẫn chưa có mã U. Không sửa file game nào.
- Lượt build kế: không có gì phải compile hay kiểm từ PREP này.

## 2026-12-22 PREP (134): không có việc `ready`
- `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261222-045704-27824-13902` (đã gộp ở PREP 131).
- QUEUE ở `ws-unity` (`0143e4ef`): không có dòng Claude nào `ready` hay FAIL. Lỗi `%` kẹt ở L10 (PREP 129) vẫn chưa có mã U. Không sửa file game nào.
- Lượt build kế: không có gì phải compile hay kiểm từ PREP này.

## 2026-12-22 PREP (135): U-185 OOPS — mảnh nhỏ không tính (code xong, chưa compile)
- QUEUE ở `ws-unity` (`2d8dd0d1`) có việc mới Khai duyệt 22/12 09:1x: thứ tự Claude U-185 → U-186 → U-184 → U-182 → U-98 → U-188. PREP này làm U-185.
- Đổi (`Sim.cs`, `Game.cs`):
  - Mỗi member nhà xanh có `kg` (nhóm nhà: chân chạm nhau, lề 0.5 m — cùng luật `Game.BuildKeepGroups`) và `KeepSensor` (OnCollisionEnter/Stay → `Sim.KeepContact`). Mảnh vỡ nhà xanh thừa hưởng `kg`.
  - Nhà xanh bị **đánh dấu "trúng khối lớn"** khi va với member/mảnh không phải nhà xanh, không anchor, cạnh dài nhất ≥ `Sim.keepBigEdge = 1.2 m`, tốc độ tương đối ≥ `Sim.keepHitVel = 0.3 m/s`; hoặc bị một nhà xanh khác đã trúng khối lớn đè vào. Chỉ khi `sim.live` (không tính lúc pre-settle).
  - `Collateral()` và thẻ % từng nhà (`Game.cs` KeepTag) dùng `Sim.KeepHurt(b)`: hỏng (chết hoặc dời > 0.9 m) **và** nhà đã bị đánh dấu. Mảnh nhỏ một mình làm xê dịch/vỡ → 0 %, không OOPS. Vật lý không đổi.
  - Cờ tắt: `Sim.keepSmallRubble = false` → như cũ (để đo trước/sau trên cùng build).
- Lượt build kiểm:
  1. Compile 0 lỗi (lớp mới `KeepSensor` nằm trong `Sim.cs`, thêm bằng AddComponent như `CrushSensor`).
  2. L15: lặp 2 lượt giỏi đánh ngược hướng thua 5.6 % (`reports/u141-20261222-L09-L15-L01-L02.md`) → không OOPS; đổ thẳng tháp vào trường → vẫn OOPS.
  3. L19, L28, L30: bot 10 lượt `keepSmallRubble=false` rồi `true`, ghi số OOPS trước/sau; ghi ngưỡng 1.2 m / 0.3 m/s vào report `reports/research-20261222-u185.md`.
  4. Rủi ro cần nhìn: (a) toà lớn nghiêng chậm (< 0.3 m/s) đẩy nhà xanh → không đánh dấu (khó xảy ra, xem log nếu có); (b) khối lớn chạm sẵn nhà xanh từ lúc dựng mà rung nhẹ khi nổ → đánh dấu sớm (= hành vi cũ, không tệ hơn); (c) mảnh 1.2–1.5 m (mảnh của tường lớn) vẫn tính là lớn — nếu L15/L28 còn OOPS oan vì loại này thì nâng `keepBigEdge` (đổi qua MCP, không cần sửa code).
  5. L1, L14 không có nhà xanh / nhịp không đổi; Console 0 lỗi.

## 2026-12-22 PREP (135, tiếp): U-186 toà đổ muộn (code xong, chưa compile)
- Đổi (`Game.cs` hết): 
  1. `WaveEnd` về `Plan` thì bật `planLive`; mỗi khung ở `Plan` (không vung Ball, không volley) `PlanLive()` tính lại `pct`/`coll`, thanh %, `rig.standingH`. `coll > keepMax` → `Lose("OOPS!")` ngay (Khai chốt). Yên (calmSteps ≥ 0.5 s, hoặc > 3 s từ lúc về Plan và < 3 khối nhanh như `WaveDone`) → tắt `planLive`; đạt đích thì `Win()` (chờ nếu thẻ bài dạy `tutor` đang mở).
  2. `WaveEnd` khi hết TNT/hết đợt mà thế giới chưa yên (calmSteps < 0.5 s): ở lại Settle chờ, trần 3 s tính từ lần gọi đầu sau BLAST cuối (`loseWaitT`), rồi xét lại (có thể thành Win).
  - Không đổi `WaveDone`, `MovingCount`, vật lý; BotBench không đi qua đường này.
- Lượt build kiểm:
  1. Compile 0 lỗi.
  2. L10 lặp kiểu `moi #2` (`reports/u141-20261222-L14-L10-L11.md`: hạ tháp phải, rồi dọn nhà chợ) → % chạy tiếp >85 % và thắng không cần đợt mới.
  3. Một lượt toà đổ sau quả TNT cuối (đặt hết TNT ở chân sao cho toà nghiêng chậm) → không bị xử thua oan.
  4. Một lượt toà đổ muộn đè nhà xanh (L15 hoặc L28) → OOPS ngay ở Plan.
  5. L1, L14: nhịp hết đợt không đổi (đo thời gian từ BLAST tới thẻ Win/"Hit what still stands"), bài dạy L1–L2 vẫn chạy; Console 0 lỗi.

## 2026-12-22 PREP (136): không có việc ready
- STATE: commit_awaiting_verdict none, last_good cg-good-20261222-045704-27824-13902 → merge: Already up to date.
- QUEUE: không có việc claude ở trạng thái `ready` (còn lại awaiting test / proposed / chờ Khai / blocked / parked). U-185, U-186 code xong ở PREP 135, chờ lượt build compile + kiểm theo kế hoạch trên.

## 2026-12-22 PREP (137): không có việc ready
- STATE: commit_awaiting_verdict none, last_good cg-good-20261222-045704-27824-13902 → merge: Already up to date.
- QUEUE: vẫn không có việc claude `ready`. Handoff mới của Gemini (U-180 mảnh vỡ bê tông, U-181 4 mục UX) chờ Claude test ở lượt build (TESTER.md mục 3, đi 1 lần) cùng kế hoạch kiểm U-185/U-186 ở trên.

## 2026-12-22 PREP (138): không có việc ready
- STATE: commit_awaiting_verdict none, last_verdict PASS, last_good cg-good-20261222-045704-27824-13902 → merge: Already up to date.
- QUEUE: không có việc claude `ready` (còn lại xong / awaiting test / để sau / gộp / dropped). Lượt build: compile + kiểm U-185, U-186 theo kế hoạch PREP 135 ở trên, cùng test handoff U-180/U-181 của Gemini.

## 2026-12-22 PREP (139): không có việc ready
- STATE: commit_awaiting_verdict none, last_good cg-good-20261222-045704-27824-13902 → merge: Already up to date.
- QUEUE: vẫn không có việc claude `ready` (awaiting test / chờ Khai / parked / dropped / gộp; U-58 chờ Lead dán Sheet). Lượt build: compile + kiểm U-185, U-186 theo kế hoạch PREP 135, cùng test handoff U-180/U-181 của Gemini.

## 2026-12-22 PREP (140): không có việc ready
- STATE: commit_awaiting_verdict none, last_good cg-good-20261222-045704-27824-13902 → merge: Already up to date.
- QUEUE: không có việc claude `ready`. Lượt build: compile + kiểm U-185, U-186 theo kế hoạch PREP 135, cùng test handoff U-180/U-181 của Gemini.

## 2026-12-22 PREP (141): U-189 (code xong, chưa compile) — và lỗi lấy STATE
- **Lỗi các PREP 136–140:** đọc `STATE.md` trong wt (cũ, tag 04:57) nên merge mãi "Already up to date" và tưởng không có việc. STATE thật ở `ws-unity`
  (`git show ws-unity:unity/.loop/STATE.md`): commit_awaiting_verdict none, last_good `cg-good-20261222-192213-27824-11708` → đã merge sạch (không xung đột).
  Từ nay PREP đọc STATE/QUEUE ở `ws-unity` (chỉ đọc), merge đúng tag ghi ở đó.
- QUEUE (sau merge): Claude ready = U-184 (L28, sau U-186), U-189 (sau U-186), U-182, U-98, U-188. U-185/U-186 awaiting test (`dad59ce7`).
  U-184 cần đo bot/chơi mù trên Unity → để lượt build. PREP này làm **U-189** (thuần code).
- **U-189 đổi (`Game.cs`, `25f9190b`):** `HideToast()` (tìm con `"toast"` của `UI.root`, SetActive false) gọi ở đầu `Fire()` (vào Phase.Count) và ngay sau
  vòng 3-2-1 trước `CountDigit(0)`. Không cần chặn toast mới trong Count/Boom ở Game: `Tap()` chỉ chạy ở Plan, `WaveDone()` ("Didn't budge") chỉ ở Settle/Booster.
  Toast cũ là thủ phạm (sống 1,6 s + mờ 0,3 s > đếm 0,45 s). Coroutine mờ của UIKit chạy tiếp, chỉ tắt lại; `UI.Toast` sau đó hiện bình thường.
- **Phần còn lại của U-189 (toast thu hẹp ~60 % rộng)** nằm trong `UIKit.cs` (vùng art, Gemini): rộng cố định 348 / maxW 316 → cần Lead tách thành việc
  Gemini (vd "U-189b: pill co theo `preferredWidth` + 32, tối đa ~60 % `UI.Size.x`, tối thiểu ~160"). Claude không sửa UIKit.

### Kế hoạch kiểm U-189 (lượt build)
1. Compile 0 lỗi.
2. L20 và L26: chạm nhà xanh (toast "Protected! Hands off.") rồi bấm BLAST ngay → ảnh lúc số 3/2/1: không có toast, số đếm rõ. Lặp với double-tap.
3. Sau đợt nổ: "Hit what still stands." / "Didn't budge" vẫn hiện bình thường; chạm nhà xanh ở Plan đợt 2 vẫn ra toast.
4. Cùng lượt: compile + kiểm U-185, U-186 (kế hoạch PREP 135) nếu chưa chấm; sau đó U-184 (L28) theo QUEUE/TESTER.md.

## 2026-12-22 PREP (142): U-182 Safety Net = vòm (code xong, chưa compile)
- STATE (đọc ở `ws-unity`): commit_awaiting_verdict `7babe307` (U-189) → KHÔNG merge ws-unity; merge last_good `cg-good-20261222-195250-27824-17383` (sạch).
- QUEUE: thứ tự Claude U-184 → U-182 → U-98 → U-188 … U-184 (L28) cần đo bot/chơi mù trên Unity → để lượt build. PREP này làm **U-182** (thuần code, hướng Khai chốt 22/12).
- **Đổi (`537b5414`):**
  - `Sim.SetKeepShield(bool)` + `Sim.KeepShield` (chỉ đọc, cho U-187 vẽ vòm). Bật: mọi member nhà xanh còn sống, không anchor → `isKinematic` (đứng yên tại chỗ; Continuous/ContinuousDynamic tạm đổi sang ContinuousSpeculative, trả lại khi tắt). Trong lúc bật: `Damage`, `FailMember` (crush/impact/shatter) bỏ qua nhà xanh; `Push` bỏ qua nhà xanh (không lực, không đánh dấu "trúng blast"); `KeepContact` không đánh dấu. → `KeepHurt` = false, không OOPS, % từng nhà 0.
  - `Game.NetUp()`: `Spend` rồi `sim.SetKeepShield(true)`. Rào 2,4 m vẫn tạo object `"net"` (để `CityBackdrop` còn vẽ dấu hiệu tới khi U-187) nhưng `BoxCollider.enabled = false` → không chặn vật lý, không ăn tap.
  - `Game.NetDown()` gọi đầu mỗi `Blast()` (trước `NetUp`): vòm của BLAST trước sống **tới BLAST sau** (gồm cả toà đổ muộn lúc Plan — U-186), rồi tắt + xoá object `"net"`. Level mới = Sim mới nên không rò.
  - Ô OOPS tích sẵn giữ nguyên (Khai chưa đổi).
### Kế hoạch kiểm U-182 (lượt build)
1. Compile 0 lỗi; Console 0 warning về kinematic/collisionDetectionMode khi bật lưới.
2. L19, L20, L28: bật lưới, đặt TNT sát / hạ toà thẳng vào nhà xanh → 0 OOPS, nhà xanh đứng nguyên (log `Sim.keepHitLog` không có dòng mới trong đợt đó); mảnh/toà dội ra như va tường.
3. Cùng chỗ đặt, tắt lưới → OOPS như cũ.
4. Đợt sau không bật lưới: nhà xanh hết đóng băng (rb.isKinematic false), mảnh tựa lên không gây OOPS oan (vận tốc thấp); object `"net"` biến mất.
5. Bài dạy L19 (Net intro) vẫn chạy; OOPS → TRY AGAIN có tích → BLAST tiêu 1 lưới và bật vòm.
6. Nhắn Gemini (handoff): U-187 đọc `sim.KeepShield` để hiện/tắt vòm; object `"net"` là dấu cũ, có thể bỏ khi có vòm.

## 2026-12-22 PREP (143): U-98 L8 siết bằng kết cấu (xuất JSON xong, chưa đo Unity)
- STATE (`ws-unity`): commit_awaiting_verdict none → merge last_good `cg-good-20261222-200140-27824-24695` (sạch). U-182 (`537b5414`) vẫn trong wt chờ build.
- QUEUE: U-184 cần đo Unity → để lượt build; U-182 xong ở PREP 142; làm **U-98** (Khai 22/12: "siết L8 bằng kết cấu, giữ số bom; thêm vài chỗ cứng hơn ở mặt trước và sau toà").
- Chẩn đoán (`reports/u141-20261222-L06-L07-L08.md`): người mù thắng 9/10 vì dồn 6–10 TNT vào mặt hướng sân (z+) của tháp giữ T → T 45 m đổ kéo cả pháo đài. Bot mù web (`blind.js`) 0/10 như Unity → không dùng làm thước.
- **Đổi (`46200f7f`):** `g7uFortTower` nhận `hard: { rows: 'z', k: 2 }`: hàng trụ trệt mặt trước (z+) và sau (z−) của T, cả góc (6/8 trụ) **ốp đá sáng cả chiều cao + 2 vạch** (nhìn thấy là cứng) và hp ×2 (798 → 1596 ≈ 8 TNT/trụ). Hai trụ giữa x+ / x− giữ gạch 4 TNT → lời giải `T:x+` giữa vẫn đổ T đè B. hp nhân ở `build.js` (thẻ `b.hpK`, sau luật đế `pierTnt`) nên vào JSON; Unity đọc `hp` từng khối, **không đổi C#**. Diff JSON: 6 khối T đổi hp + 18 mảnh trang trí (kd 441 → 459), số khối/bond/group không đổi. 22 TNT giữ nguyên.
- Web 22/12 (probe, vật lý web — chỉ để so trước/sau):

| Cách đặt | Trước | Sau |
|---|---:|---:|
| Lời giải 20 TNT | 90.4 % | 90.4 % |
| 6 TNT góc/giữa mặt sân T + 2 D (giống `gioi #1`) | 45.7 / 46.6 % (T đổ) | 0.5 / 0.6 % |
| 10 TNT rải mặt trước T + 2 C (`moi #2`) | 45.8 % | 0.6 % |
| 3 giữa trước + 3 góc trước x+ (`gioi #3`) | 52 % | 0.6 % |
| 4 / 5 TNT trụ giữa x+ | 49.5 / 51.2 % | như cũ |
| 8 TNT một trụ mặt trước | 55.9 % | 44.9 % (vẫn đổ được) |
  check.js: stand 0/0, plan 90.4, fails []. Đường "3 TNT mỗi tháp góc" (`moi #3`) không đụng (web không đổ tháp góc với 3 quả; Unity người thật đổ được).
### Kế hoạch kiểm U-98 (lượt build, Unity)
1. refresh_unity(force) + restart Play (JSON level cache). Compile 0 lỗi (không đổi C#).
2. L8 đứng yên 8 s: 0 bond mất / 0 khối chết. Ảnh góc mở màn: trụ ốp đá ở mặt trước T nhìn rõ khác trụ gạch giữa x+; khung trong x 0.05–0.95, y 0.10–0.90.
3. BotBench P (lời giải `L.sol`) ≥ 85 % đợt 1 (cũ 10/10, TB 97.5 %). Rồi `StartBlind("8", 10, "u98-stone")` ghi `bots-runs.csv`.
4. TESTER.md: sửa kết cấu → **3 lượt chơi mù** (moi/thuong/gioi). Đích U-98: mù 30–50 % (≈1/3 trong 3 lượt OK), giỏi ≥ thường ≥ mới, không lỗi che/chạm.
5. Nếu quá khó (0/3 và không ai tìm ra trụ gạch x+): hạ `k` 2 → 1.6 trong `levels.js` (T.hard.k), build lại theo lệnh notes cũ, xuất `L08.json`. Nếu vẫn dễ (3/3 thắng đợt 1): thêm `hard` cho mặt sân tháp góc C/D. Quá 2 thử không đạt → trả bản cũ (`git show 46200f7f^:…/L08.json`), ghi đề xuất.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u8h.html 8`; `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/check.js /tmp/game-u8h.html 8`; `EXPORT_OUT=/tmp/exp8h … node unity/tools/export-levels.js /tmp/game-u8h.html 8`; probe kịch bản `/tmp/p143/sc.js` qua `/tmp/cbprobe25/probe.js`.

### U-188 (L9) — chỉ dò web ở PREP 143, không sửa
- Web (`/tmp/p143/sc9.js`): lời giải 94.2 %; 1 TNT mũi nêm (x+ / z+) 0.8 %, 2 TNT 0.8 %, 1–2 TNT trụ giữa 0.8 %, 4 TNT trụ giữa 72.6 %; chỉ 8 TNT vào 2 nhà 14.7 % (tháp W 0 % đổ). Trụ nêm 798 hp (≈ 4 TNT).
  → Trên web nêm **không** mong manh. Báo cáo người chơi (1 TNT chân mũi → 100 %, chỉ nổ 2 nhà → 99.8 %) là chuyện **vật lý Unity**: lượt build cần dò trên Unity trước khi sửa màn
  (đứng yên lâu hơn 8 s có tự nghiêng không? 1 TNT mũi: trụ nào chết, có phải luật tip `n 1` của nhóm W bắn do trụ chết vì va chạm/crush chứ không phải TNT? bond thân/vương miện có gãy dây chuyền?).
  Dò ra nguyên nhân rồi mới chọn: tăng hp trụ mũi (thẻ `hpK` như U-98) hay sửa luật/kết cấu.

## 2026-12-22 PREP (143, tiếp): U-146 bốn chỗ giá (code xong, chưa compile)
- U-188 cần Unity (xem trên) nên làm tiếp U-146 (Khai duyệt (1)–(4), Piggy $2.99). Phần "UX vòng 7" (rương 2 dòng lặp, rương thêm booster) còn proposed → không làm.
- **Đổi (`1b2a037d`):**
  1. `Overlays.Lose` bước 1: có quảng cáo (`levelN >= RewardedFromLevel && RewardedAvailable`) → **FREE +N TNT** là nút xanh chính (y −24); đủ xu thì thêm nút phụ vàng nhỏ **"Play On 🪙900"** 220×40 ở y −86 (`rbWrap` 128 cao), `lc.rescue` = nút phụ. Không có quảng cáo → Play On xanh chính như cũ. Bước 2 (Play On sau TRY AGAIN) không đổi.
  2. `Overlays.Cleared`: `x2Pay = totalCoins + chestPay` — nút 2x nhãn "+120 More" khi rương mở ở lượt thắng này, cộng/track/bay xu `x2Pay`; số lớn `cn` vẫn là xu thắng ×2.
  3. `Iap.Piggy.usd` 1.99 → **2.99**; `IapCatalogExporter` Piggy Usd 2.99, ApplePriceTier 3 (cần xuất lại catalog/ASC khi lên store).
  4. `DailyGiftConfig.Coins[0]` 40 → **100**; `MidBoosterDay 3`: ngày 3 trả 60 xu **và** 1 booster (`PickDailyBooster`, chưa mở booster nào → chỉ xu). Ô ngày 3 ghi "+60 +1 Ball" (best fit 10–15); `DailyRewardLabel` ra "+60 Coins +1 Ball". Claim cũ đã cộng cả xu lẫn booster nên không đổi.
### Kế hoạch kiểm U-146 (lượt build)
1. Compile 0 lỗi (C# 6: không dùng gì mới).
2. Thua ở level ≥ `RewardedFromLevel`, xu ≥ 900: thấy FREE +3 TNT xanh trên, "Play On 900" vàng nhỏ dưới, không chồng banner Special Offer; bấm từng nút đều chơi tiếp đúng (+TNT, trừ 900 chỉ ở nút phụ). Xu < 900: chỉ FREE. Tắt quảng cáo (mock không sẵn) + xu ≥ 900: Play On xanh chính như cũ.
3. Thắng level mở rương (L5, L10…) lần đầu: nút 2x ghi "+120 More" (Normal), xem xong ví +120, toast "+120 Bonus Coins!". Level không mở rương: "+20 More" như cũ.
4. Shop: Piggy hiện $2.99 (Sandbox).
5. Quà ngày: save mới → ô ngày 1 "+100", ngày 3 "+60 +1 Ball" khi đã mở Ball (L9+), claim ngày 3 cộng 60 xu + 1 Ball.
- **Nhắn Gemini (handoff, phần nhìn):** nút phụ Play On (sprite/cỡ), icon ô ngày 3 (đang là xu, nên ghép xu + booster), popup nhận quà ngày 3 (số lớn chỉ "+60", nên thêm dòng "+1 Ball").

## 2026-12-22 PREP (143, tiếp): U-157
- **(2) xong (`Screens.cs` lưới gói xu):** bỏ `ShopBadge "Popular"` và viền/nút vàng ở gói idx 2 ($9.99); chỉ gói idx 5 giữ "Best Value" (đúng theo xu/$). Kiểm lượt build: compile, Shop → gói $9.99 thẻ thường, nút xanh, không nhãn.
- **(1) chưa làm:** Khai duyệt nhưng mục này phải **đo trước** (bot thua ở 40 / 60 / 78 % + 3 TNT thì thắng bao nhiêu) rồi mới chọn (a) thêm TNT theo độ thiếu hay (b) thiếu > ~25 % thì TRY AGAIN là nút chính, ẩn gói tiền thật. Lượt build đo bằng BotBench, ghi report, rồi code theo số.

## 2026-12-22 PREP (144): U-173 (code xong, chưa compile)
- Gộp `cg-good-20261222-203145-27824-30112` (không gộp ws-unity: `c1a4d519` đang chờ chấm). U-157(1) và U-188 cần Unity đo trước → làm U-173 (ready kế).
- **Đổi (`1986b0bb`):**
  1. `Iap.RescueMega.coins` 0 → **1500** (giao qua `Store.Grant` như mọi gói: ví +1500 +900 giá cứu + 2 mỗi booster đã mở). `IapCatalogExporter` Coins 1500 + mô tả. `tools/bench/iap.cs` rescue_mega đích `c3100 b330`.
  2. `Iap.ItemsLine(d)` mới: "+1,500 Coins + 2 Ball + 2 Net" theo đúng `Grant` (chỉ booster đã mở). Banner thẻ thua dùng cho dòng phụ + `rewSummary` (thay "+2× Boosters"). Hình banner Mega giờ là TNT + xu (nhánh `fo.coins > 0`), không vẽ icon booster nữa.
  3. `Screens.CheckHomeOffer`: gói Timed tự mở khi `Save.D.level % 10 == 0` (vừa hạ Boss L10/20/30, không sau thua) → `AreaCompleteThenOffer`: màn phủ tối "AREA N COMPLETE!" (40, nảy 0.6→1.08→1) + "Area N+1 is open", 1,2 s (`AreaCompleteSecs`), chạm bỏ qua, rồi `ShowOfferModal`. Piggy / quà ngày không đổi.
### Kế hoạch kiểm U-173 (lượt build)
1. Compile 0 lỗi (C# 6).
2. `tools/bench/iap.cs` qua execute_code → OK (rescue_mega c3100 b330).
3. L28 (Ball + Net mở) thua → trang 2 Mega: dòng phụ "+1,500 Coins + 2 Ball + 2 Net" vừa khung (best fit ≥ 10), không chồng giá. L31+ có Strike: 3 booster vẫn đọc được? Quá dài thì rút "+1,500 Coins + 2 each Booster".
4. Save beaten 19 → thắng L20 → Home: thấy "AREA 2 COMPLETE!" ~1,2 s rồi popup Builder Offer; lần 2 chạm ngay → popup hiện liền. beaten 29→30: "AREA 3" + Master Offer. Về Home sau thua / level thường: không có màn phủ. Coin bay `PayFly` không bị kẹt sau màn phủ.
5. `IapCatalogExporter` chạy không báo mismatch.
- **Nhắn Gemini (phần nhìn):** màn "AREA N COMPLETE!" là chữ trơn trên nền tối — có thể thêm sunburst/sprite; banner Mega có thể vẽ thêm icon booster cạnh xu.

## 2026-12-22 PREP (145): U-161 Wrecking Ball PA1 (code xong, chưa compile)
- Gộp `cg-good-20261222-205153-27824-16712` (STATE: commit_awaiting_verdict none). U-173 đã PASS ở `c1a4d519`. U-157(1), U-188 cần Unity đo trước; U-184 chờ U-186 → làm U-161 (ready kế, Khai chọn PA1).
- **Đổi (`26bee4e1`):**
  1. `Game.Ball`: `CapsuleHit` dmg 360 → **600**, R 3.5 → **2.6**, maxKills 60 → **14**; `Drive(a0, camF)` 9000 → **4500** (Drive thứ hai 1600 và `Loosen` giữ nguyên). Gạch `bk` 798 hp vẫn không vỡ vung 1 (600×1.15 = 690) — chỉ lõi 560 vỡ.
  2. `Game.RetDefault`: chọn **toà chính** theo `d.bid` (đỉnh cao nhất; chênh ≤ 1 m thì toà nhiều khối phá được hơn), điểm nhắm ở 0.4 chiều cao toà, mặt hướng camera; rồi lấy khối **phá được** (`Sim.Breakable` = `MatK > 0`, tức không steel) gần điểm đó nhất mà `PickAt` ở mặt trước thật sự trúng nó (thử 16 khối), trả điểm chạm. Không tìm được → điểm nhắm thô.
  3. `Sim.Breakable(Member)` public mới (bọc `MatK`).
### Kế hoạch kiểm U-161 (lượt build)
1. Compile 0 lỗi (C# 6).
2. Tâm mặc định (ảnh + `PickAt`): L14 phải trúng `V` (vòm, không `a1mdB`/steel); L09 trúng `W`; L20 trúng `W2` hoặc `W1` (không keep). Ghi toạ độ/khối.
3. Đo lại như `research-20261222-0105.md` (1 Ball = 2 vung, 0 TNT, góc `q0`), tối thiểu: L09 tâm mặc định ×3 (đích: **vẫn thắng** — nếu 0/3 thì nâng Drive 4500 → 6000 hoặc dmg); L14 tâm mặc định ×3 (đích 35–55 %); L20 mid ×3 + split ×3 (đích vung 1 > 0 %, split > 0 %, OOPS ít hơn 5/6). Ghi bảng trước/sau 3 màn vào report.
4. Mục tiêu PA1: thường 50–75 % (L9 có thể 70–90 %), Khó/Boss 35–55 %. Lệch xa → chỉnh dmg/R/maxKills/Drive ngay trong lượt (ghi số).
5. Kiểm L9 bài dạy Ball (nếu có tutorial) vẫn chạy; Console sạch.

## 2026-12-22 ~22:25 BUILD: kiểm PREP 144–145 (U-173, U-161) sau gộp `c1aede6c`
- U-173 đạt (iap OK 347, AREA COMPLETE đúng); sửa thêm: dòng món thẻ thua xuống dòng giữa món → ngắt 2 dòng xu / booster (`02966832`).
- U-161 đạt tiêu chí QUEUE nhưng Ball yếu ở L14 (5.2 %) / L20 (2.5 %). Đã thử và bỏ: giữ tâm ở hốc vung 1 (chạm vào khoảng trống → vung bị từ chối), R 3.2/maxKills 24 (L20 OOPS 93–98 %). Ghi `U-161b` proposed. Bench `tools/bench/u161.cs` (cần `safety_checks=false` vì xoá file /tmp/cbm).
- Lượt tới: U-203 (Khai: ưu tiên cao, trước U-200).

## 2026-12-22 PREP (146): U-203 TNT chồng cùng chỗ + nổ mạnh hơn (code xong, chưa compile)
- Gộp `cg-good-20261222-214951-27824-8470` (không gộp ws-unity: `ec0881af` U-173/U-161 đang chờ chấm). U-203 Khai đặt ưu tiên cao, trước U-200.
- **Đổi (`f985c934`):**
  1. `Game.Charge.stack` mới = TNT đầu của chồng. `Place`: chồng khi **cùng khối chủ + cách < 0.6 m** (đúng tiêu chí `stacked` cũ xếp hình); haptic `place_stack`/`place_stack3` theo số quả của chồng (bỏ "bất kỳ quả nào trong 1.5 m"). Chồng chỉ có **1 vòng đất** (ở quả đầu), bán kính `tntRadius × Sim.StackR(N)`, phóng to mỗi lần thêm; `Fx.PlaceRing` theo bán kính mới.
  2. `GroupTnt` (U-135(6)): bỏ gộp theo khoảng cách màn hình 24 pt. Chỉ quả của một chồng ẩn vào hình quả đầu với nhãn ×N; hai chỗ khác nhau luôn 2 hình (có thể nằm sát nhau khi xoay — Khai chọn vậy).
  3. `Fire`/`LostCharges` → `Stacks(wv)`; `StartVolley(List<List<Charge>>)`: **1 lượt Volley = 1 chồng**, nổ 1 vụ `Sim.Blast(tâm trung bình, N)`. `Fx.Blast` R × StackR (Fx tự to theo R), `rig.Boom` × StackR, âm boom ×StackR (trần 1). `big` (≥4) giờ đếm số chồng, không đếm quả.
  4. `Sim.Blast(origin, n)`: R × N^0.34 (×2 **1.27**, ×3 **1.45**), lực × N^0.85 (×2 **1.80**, ×3 **2.54**), dmg × N (trong R cũ không yếu hơn N vụ cũ về sát thương); N trần `STACK_MAX` 6. `Blast(origin)` = n 1 (Ball/RuleBench không đổi). Cố ý lệch vật lý web (Khai quyết).
  5. `Volley.stack` (static, mặc định true): false = N vụ riêng như trước → để bench A/B. BotBench `Place`/`FireWave` theo đúng luật mới.
  6. `tools/bench/u203.cs` (mới, khung runner của u135): L14 ×2/×3 cùng chỗ, hai mặt đối nhau của 1 khối, xoay 90/180; rồi L3 và L14 "chồng 3 ở plan[0] + 1 quả mỗi chỗ plan khác" với stack ON vs OFF → %. `tntgroup.cs`: bỏ kiểm cặp gần nhất 24 pt (không còn là luật). `u135.cs`/`u172*.cs` cũ vẫn in "closest pair WRONG" — bỏ qua dòng đó.
### Kế hoạch kiểm U-203 (lượt build)
1. Compile 0 lỗi (C# 6) — chú ý `Game.cs` lambda trong `StartVolley` (biến `s`, `at`, `kr`), `BotBench.FireWave` (`all`/`wv` list lồng).
2. Chạy `tools/bench/u203.cs`: (a) ×2 → "1 put on a stack, pictures x2, ring R ≈ 1.27×tntRadius"; ×3 → x3, R ≈ 1.45×; (b) hai mặt: 0 put on a stack, 2 hình x1 (nếu khối mỏng < 0.6 m thì bench in khoảng cách — chọn khối khác); xoay vẫn 2 hình; (c) % L3/L14 ON ≥ OFF; ghi bảng vào report, ảnh `a-x2`/`b-x3`/`f-L14-boom` vs `-off` làm ảnh ×1 vs ×2.
3. Nếu chồng làm OOPS nhà xanh / văng quá xa ở L3 (L1–5 phải PHÊ, không bắn tung keep): hạ mũ lực 0.85 → 0.75 hoặc giữ, ghi số cuối vào handoff + QUEUE.
4. L1–L5 chơi mù nhanh 3 lượt/màn (luật QUEUE U-203) — thắng như cũ; L1 bài dạy (`lesson1` không cho chồng) không đổi.
5. BotBench nhanh 1 màn có bot `gioi` chồng 4 quả/chân (vd L8 hoặc L14) để thấy độ khó lệch bao nhiêu so với `metrics/` cũ; lệch lớn → ghi NEEDS_REVIEW (không sửa JSON L01–L36, Khai đang khoá).
6. uxtour 27/27 không đụng (không kiểm 24 pt).

## 2026-12-22 PREP (147): U-200 L37 Office Row (web dựng + JSON xuất, chưa vào Unity)
- Gộp `cg-good-20261222-221540-27824-14644` (STATE: commit_awaiting_verdict none); xung đột chỉ ở notes-claude.md (giữ cả hai đoạn). U-203 đã code ở PREP 146 (chờ lượt build). Việc ready kế: U-200.
- **Đổi:**
  1. `unity/levels-gd/README.md`: bảng nhịp L37–45 (N H R B R N N H R, bài học/catalog U-99 từng màn, TNT kho) — đề xuất, Lead/Khai xem.
  2. `unity/levels-gd/U37/1-GD-SPEC.md`: phiếu L37 (bài L2 quét/domino; #08 nhẹ + #01 cột bê tông 3 quả). **Chưa có 2-ART.md** (P2/P3 cổng 0): dựng trước phần gameplay để lượt build đo được; Gemini vẽ 3 PA rồi builder đổi trang trí.
  3. `unity/tools/levelgen/levels.js` U37 (slot 37): tháp T 64 m (`g7uPilotis` K21, 2×2 cột, pierTnt 3) + dãy O1–O3 (`P.office`, 30/26/22 m, pierTnt 2) lệch z −6.5 m. 24 TNT, 3 đợt, lời giải 3+3 ở T:x+.
  4. `Resources/Levels/L37.json` (xuất bằng `export-levels.js`, 96 khối, 176 bond, 1026 decor). **Chưa có `.meta`** — Unity tạo khi refresh; nhớ `git add` file meta ở lượt build. `LevelData.Slots` tự thấy L37 (không đổi code); hết L37 → "More levels soon" như cũ.
- Web: đứng yên 0 bond; lời giải 88.2 % đợt 1; spread 20 TB 92.9 min 88.2; 2–5 TNT ở T:x+ ≤ 1.1 %; 12 TNT dãy trước 19.7 → lời giải 95.6; occ45 web 4/4; far 18.4 / farT 17.4.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u37.html 37`; `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/{check.js,spread.js} /tmp/game-u37.html 37 [20]`; probe `/tmp/cbprobe37/q1.js` qua `/tmp/cbprobe25/probe.js`; `EXPORT_OUT=/tmp/exp37 … export-levels.js /tmp/game-u37.html 37`.
### Kế hoạch kiểm U-200/L37 (lượt build, sau U-203 vì chồng TNT đổi sức nổ)
1. refresh_unity(force) → `L37.json.meta` sinh ra; restart Play (level cache). Map/Home có nút L37 sau L36; Console sạch.
2. Đứng yên 8 s: 0 bond gãy.
3. Lời giải 3 + 3 ở hai cột x+ của T (Unity: mỗi cột 1 chồng ×3 theo U-203) ≥ 10 lượt: ≥ 9/10 thắng, TB ≥ 88 %; ghi O1/O2/O3 % đổ. Nếu **một** chồng ×3 gãy cả hai cột (R 1.45×, cột tâm–tâm 7 m) → ghi lại, không sửa trong lượt (bài vẫn ổn cho Thường).
4. 2 + 2 ở T:x+ → T không đổ (bê tông cần 3). Mặt z+ 3 + 3 → T đổ ra bãi trống, dãy còn (đợt 2 thắng được).
5. Khung Plan Phone 1080×1920: T 64 m + O3 (x 13 web, mép 15.5) trong x 0.05–0.95, y 0.10–0.90 — ghi số. Tràn → hạ T 64 → 60 m trước, không đổi bố cục.
6. Chơi mù 10 lượt 3 vai (TESTER.md): đích 8–9/10 thắng lần đầu (Thường). Quá dễ (10/10 đợt 1 bằng ≤ 6 TNT) → O pierTnt 2 → 3; quá khó → T pierTnt 3 → 2.7.
7. Báo Gemini: L37 cần 3 PA art (spec §3) + `2-ART.md`; trang trí T/O đang dùng lại mặt L21/L24.
- Lượt PREP sau: L38 (phiếu + dựng) theo bảng README; L40 cần U-99c (sàn chuyển tầng) thử trước.

## 2026-12-22 PREP (148): U-200 L38 Braced Tower (web dựng + JSON xuất, chưa vào Unity)
- Gộp `cg-good-20261222-224358-27824-29038` (không gộp ws-unity: `b09c5fa2` U-203/L37 đang chờ chấm). Bỏ qua U-99b/c, U-184/188/197 (Khai khoá L01–36); việc ready kế: U-200 → L38.
- **Đổi (`69f41dc0`):**
  1. `g7u.js` builder mới `V5_PARTS.g7uBraced` (không đụng `g7uPilotis`): tầng trệt 8 m = **1 khối thép** x− (1 × 7 × 10 m, hp = 8 TNT qua `api.perTnt`, cột góc/giằng X/đai là decor) + **1 trụ bê tông 2.6 m** giữa mặt x+ (hp = 4 TNT, `P.ptnt`); sàn chuyển hp ×4; 8 đoạn lõi `g7uPtCore`; giằng X thép decor trên x−/z+/z−, lam bê tông trên x+.
  2. `levels.js` slot 38: T (−9, 3) 66 m · H band (5.5, 3) 26 m · K bal (6, −11) 32 m; base T `'none'` (vật lý thuần; Unity `Sim.cs:806` bỏ qua "none"), H/K stiff-tip pierTnt 2. 26 TNT, lời giải 4 trụ + 2 + 2 K:x+.
  3. `Resources/Levels/L38.json` (76 khối, 140 bond, 763 decor). **Chưa có `.meta`** — nhớ `git add` meta ở lượt build.
  4. Phiếu `unity/levels-gd/U38/1-GD-SPEC.md`; README bảng nhịp dòng 38.
- Web: đứng yên 0; lời giải 99.4 %; spread 20 TB 98.2 min 86.8; trụ 3 TNT 0 / 4 TNT 72.1 (đè H 91 %); khung thép 4/6/8 → 0/0/61.7 (đổ −x); rải 2×4 mặt 0; bot mù web moi 0/4, thuong 4/4 (26 TNT), gioi 4/4 (22); occ45 1/1.
- Bẫy đã gặp: thép web `armor 0.25` (2 TNT gãy cột thép 1 m) và 2 cột thép + tấm thép rời → 3 TNT ở một cột thép đẩy văng cột, T đổ −x. Gộp thành 1 khối thép có hp riêng.
### Kế hoạch kiểm U-200/L38 (lượt build, sau khi U-203 + L37 PASS)
1. refresh_unity(force) → `L38.json.meta`; restart Play (level cache). Map có nút L38 sau L37; Console sạch.
2. Đứng yên 8 s: 0 bond gãy — chú ý trụ bê tông x+ một mình đỡ nửa tháp (PhysX có thể nghiền khác Rapier); lún/nghiền → tăng `pw` 2.6 → 3.0 hoặc hạ T `hs`.
3. Chồng ×3 ở trụ → T đứng; chồng ×4 → T đổ +x lên H. Nếu ×3 đã gãy (Unity dmg ×3 + falloff khác) → `ptnt` 4 → 4.5 trong levels.js, xuất lại.
4. Lời giải ≥ 10 lượt: ≥ 9/10 thắng, TB ≥ 88. 8 TNT (2 chồng ×4) khung thép → T đổ −x, không thắng đợt 1.
5. Khung Plan Phone 1080×1920: T 66 m + K (z −14 web, Unity z +14) trong x 0.05–0.95, y 0.10–0.90 — ghi số; tràn → T 66 → 62 m.
6. Chơi mù 10 lượt 3 vai (TESTER.md): đích Khó 3–5/10 thắng lần đầu, thua phần lớn sát. `moi` web 0/4: nếu Unity cũng ~0 → `ptnt` 4 → 3 (ghi lại).
7. Báo Gemini: L38 cần 3 PA art (spec §3) + `2-ART.md`; H/K đang mượn mặt L29/L22.
- Lượt PREP sau: L39 Block Party (Nghỉ, 9–12 toà 15–25 m) theo bảng README.

## 2026-12-23 ~00:30 BUILD: kiểm PREP 148 (U-200 L38) sau gộp `616c6a6e`
- Compile 0 lỗi; `L38.json.meta` sinh. Đứng yên 0; lời giải 11/11 đợt 1 TB 97.2; khung x 0.241–0.737 y 0.226–0.868.
- **Quá dễ:** mù 11/12 (moi 4/4 với 11 TNT nhỏ giọt), hp×1.3 vẫn 12/12. Chồng ×4 ở trụ thắng đợt 1 (web 72 %); 8 TNT thép: T ngả **+x** (web −x) và thắng 2/3.
- H/K tầng trệt 4 cột trần (trái U-211). Không sửa trong lượt (cần dựng lại web). Kế hoạch PREP sau: xem `reports/build-20261223-u200-L38.md` §"Không sửa".
- Bench: `play.cs` + mode `C<n>` (TNT chồng ở plan[0] trên block 2) / `K<n>` (mặt x− block 1) — chỉ chạy tạm ở /tmp, chưa đưa vào tools/bench.

## 2026-12-23 PREP (149): U-216 cổng M6 (offline xong; phần vật lý cần Unity) + L39 WIP
- Gộp `cg-good-20261223-001214-27824-1312` (không gộp ws-unity: `a552d4b1` U-200/L38 đang chờ chấm). Việc ready: U-216 ("làm ngay sau U-203, trước U-200 tiếp"); U-188/206–209/212 bỏ qua (L1–36, Khai đang sửa ở cb-khai).
- **Đổi (`47e49997`):**
  1. `unity/tools/m6gate.py` (mới, Python, không cần Unity): mỗi `Resources/Levels/L*.json` → (a) **cột trần**: tầng chạm đất ≤ 8 khối và < 30 % chu vi có tường ở tầng trệt (tấm mỏng khối hoặc decor box/ibox); luật U-211 cửa sổ 5 màn từ L7 ≤ 1 màn toà chính như vậy; (b) khối **rời** (không gì đỡ, không bond) / **treo** (có bond); (c) **lệch** bố cục (trọng tâm toà phụ so với toà chính / bán kính cảnh, ⚠ > 0.7); (d) **chữ**: mọi `UI.Toast(...)` + hint/ftip > 6 từ. Exit 1 khi màn ≥ 37 vi phạm (cột trần / khối rời). `--md` ghi bảng.
  2. `unity/tools/bench/m6phys.cs` (MCP execute_code, giống `hang.cs`): job `lv:S[:bid]` — ở Plan cho mọi khối tầng trệt phía +x (40 % ngoài) của toà nặng nhất `FailMember("blast")`, xem 8 s: `SLIDE` (dịch > 1.5 m trước khi nghiêng 10°) / `WRONGSIDE` (đổ về −x) / `OK`; job `lv:T[:bid][:n]` — n TNT mặt +x khối gần 5/6 cao, BLAST, `lowKeep` % khối lượng 2/3 dưới còn đứng.
  3. `TESTER.md` §7: tester chạy m6gate mỗi lượt đụng level/chữ; m6phys khi đổi Sim.cs hoặc toà mới.
- **Hiện trạng (m6gate, chưa sửa màn):** toà chính trên cột trần: L1, L21, L22, L23, L25, L26, L27, L28, L29, L32, L37 (T + O1–O3) → từ L21 tới L29 vi phạm liên tục (đưa vào phần rà L7–36 của U-211). Khối rời: 0 ở mọi màn. Toast > 6 từ: 2 (`Screens.cs:2208` bundle, `Store.cs:257`); ftip > 6 từ: gần hết L1–38 (chờ U-213). L38 T (khung thép + trụ) độ phủ 41 % → không tính cột trần.
- **L39 WIP (`4b54be53`)**: slot 39 `levels.js` + `g7uBrickHouse P.gn` (từ PREP trước, chưa commit). Chưa build web / check / xuất JSON / phiếu U39. ftip/dud rút ≤ 6 từ.
### Kế hoạch kiểm U-216 (lượt build)
1. Không đổi code game → không cần compile lại vì U-216; chạy `python3 -I unity/tools/m6gate.py --md unity/.loop/reports/<report>-m6gate.md`, so bảng với ghi chú trên.
2. Unity Play, backup save, ghi `/tmp/cbm/m6phys-jobs.txt` = `5:S 21:S 29:S 37:S 38:S 14:T 21:T 28:T 37:T\n`, chạy `m6phys.cs`, đợi DONE. Kỳ vọng: S ở toà 4 chân (L21/L29/L37) nghiêng/đổ về +x, không SLIDE; nếu `NOSIDE` → nới 0.6 hx; nếu SLIDE nhiều ở toà cột trần → ghi U-216 kết quả + đề xuất (không sửa Sim).
3. Bảng S/T 36 màn cho QUEUE "chạy trên L1–36 ra bảng hiện trạng": chạy `1:S … 36:S` (≈ 12 s/màn) và `1:T … 36:T`; ghi vào report, không sửa màn.
4. Nếu Unity build lỗi vì `m6phys.cs`: không thể (ngoài Assets).
- Lượt PREP sau: L39 (build web, check/spread, xuất JSON, phiếu), rồi U-217.

## 2026-12-23 PREP (150): U-200 L38 Braced Tower v2 (web dựng lại + JSON xuất, chưa vào Unity)
- Gộp `cg-good-20261223-002712-27824-17476` (STATE `commit_awaiting_verdict: none`; xung đột chỉ ở notes này, giữ cả hai phần). Việc chọn: U-200 (QUEUE: "PREP sau dựng lại L38 … trước khi làm L39"); U-216 phần offline đã xong ở PREP 149.
- **Đổi (`fcd6bb09`):** `g7u.js` thêm `groundWall` + cờ `P.gwall` cho `g7uPilotis` (tường/kính cửa hàng TRANG TRÍ trên cột, vật lý không đổi); `levels.js` U38: K khe 6 → 11.5 m khỏi dải đổ của T, cả cảnh dời (+2, +4.5) (T (−7, 7.5), H (7.5, 7.5), K (5, −12), pad r 18), `ftnt` 8 → 11, H/K `gwall`, ftip/dud ≤ 6 từ; `L38.json` xuất lại (76 khối, 140 bond, 817 decor; meta giữ nguyên guid). Phiếu `levels-gd/U38/1-GD-SPEC.md` §9.
- Web: đứng yên 0; lời giải 98.2; spread 20 TB 98.0 min 86.8; trụ ×4 = 72.1 (K đứng → không thắng đợt 1); thép 10 = 0, 11 = 61.7 (−x); mù web moi 0/4, thuong 4/4 (26 TNT), gioi 4/4 (22). m6gate L38 sạch.
### Kế hoạch kiểm U-200/L38 v2 (lượt build)
1. refresh_unity(force) + restart Play (level cache). Console sạch. L38 mở được.
2. Đứng yên 10 s: 0 bond gãy (K/H tường chỉ là decor: không đổi vật lý).
3. Lời giải (4 trụ + 2 + 2 K:x+) ≥ 10 lượt: ≥ 9/10 thắng, TB ≥ 88. `play.cs` mode `C4` (chồng ×4 ở trụ, không K): **không được thắng đợt 1** — T + H ~72 %, K phải còn đứng (bản cũ K bị quét). Nếu K vẫn đổ do mảnh văng → ghi khoảng cách, đề xuất K z thêm −2 (farT sẽ vượt 17.7 → phải thu T hs).
4. `K8` (8 TNT khung thép): T không đổ (ftnt 11). `K11`: T đổ −x, không thắng.
5. Khung Plan Phone 1080×1920: cảnh đã dời (+2, +4.5) web = Unity (+2, −4.5); ghi x/y min–max, ngưỡng 0.05–0.95 / 0.10–0.90. Ảnh Plan: tầng trệt H/K phải đọc là tường + kính, không còn 4 chân.
6. Chơi mù 10 lượt 3 vai (TESTER.md): đích Khó 3–5/10. Nếu vẫn ≥ 9/10 (moi nhỏ giọt): ghi số, KHÔNG bớt bom; hướng tiếp: K pierTnt 2 → 3 (phiếu §8).
7. `python3 -I unity/tools/m6gate.py` → L38 không cột trần.
- Lượt PREP sau: L39 Block Party (build web, check/spread, xuất JSON, phiếu U39), rồi U-217.

## 2026-12-23 PREP (151): U-200 L39 Block Party (web + JSON) + L37 tầng trệt có tường (U-211)
- **Không gộp gì:** STATE `commit_awaiting_verdict: 81671acf` (L38 v3 + U-216) và `last_good_tag` (`cg-good-20261223-002712…`) đã có trong wt. Phần còn mở của L38 (a) chồng ở mặt thép xô tháp, (b) S trượt 6.2 m **chưa làm**: cùng dòng `U38` mà 81671acf sửa (K pierTnt 3, ftnt 14) → làm sau khi 81671acf có kết quả chấm, trên bản v3.
- **Đổi (`b85f81d7`):**
  1. L37: `gwall` (tường/kính TRANG TRÍ trên cột, vật lý không đổi) cho T (`shop z+, x+`) và O1–O3 (`shop z+`); ftip → "Tip the tower into the row." (6 từ). Web lời giải vẫn 88.2, đứng yên 0. `L37.json` xuất lại (meta giữ). m6gate: L37 hết cột trần.
  2. L39: hoàn chỉnh WIP (hx 2.6 hz 2.9, C1 5 tầng, lời giải 1 TNT/dãy, đợt 2 dọn gốc), ftip "Topple the tallest block first." (5). `L39.json` **mới, chưa có .meta** (414 khối, 920 bond, 1441 decor). Phiếu `levels-gd/U39/1-GD-SPEC.md`, README dòng 37/39.
- Web L39: đứng yên 0; lời giải 3 TNT 92.8 % đợt 1; spread 20 TB 90.1 min 85.2; wrong 11.7; **bot mù web moi 4/4, thuong 1/4, gioi 0/4** (dồn 3–4 quả/trụ vào dãy C phía camera, toà đổ ra phố trống +z). brittle 1 tệ hơn → giữ 0. m6gate exit 0, L37–39 sạch.
- Chưa làm (c) L37 "1 TNT ở 5/6 cao thắng 92.7 %": là vật lý Unity (U-210 đang hoãn), web không đo được; chỉ ghi lại.
### Kế hoạch kiểm (lượt build)
1. refresh_unity(force) → sinh `L39.json.meta`, nhớ `git add`; restart Play (level cache). Map có nút L39 sau L38; Console sạch.
2. L37: Plan ảnh tầng trệt T/O1–O3 là tường + kính (không còn 4 chân); lời giải 6 TNT T:x+ vẫn thắng (đổi decor thôi, 1–2 lượt đủ).
3. L39: đứng yên 10 s 0 bond gãy; lời giải 3 TNT (A1/B1/C1 x+ trụ giữa) ≥ 9/10 đợt 1; khung Plan Phone 1080×1920 9 toà trong x 0.05–0.95, y 0.10–0.90 (far 17.3) — ghi số.
4. L39 chơi mù 10 lượt 3 vai (TESTER.md), đích Nghỉ ≥ 8/10 thắng lần đầu. Nếu < 8/10 (như bot web): sửa theo phiếu §8 — (a) dãy A cao nhất, C thấp nhất để đổ +z cũng dây chuyền; (b) khe phố 9.5 → 8.5; không bớt bom. Sửa kết cấu thì 3 lượt.
5. `python3 -I unity/tools/m6gate.py` exit 0; m6phys `39:S` (toà mới): không SLIDE/WRONGSIDE.
6. Báo Gemini: L39 cần 3 PA art (phiếu §3) + `2-ART.md`.
- Lượt PREP sau: L38 (a)(b) trên bản v3 (khi 81671acf có kết quả), rồi L40 (cần U-99c thử trước).

## 2026-12-23 PREP (152): sửa FAIL `test-20261223-0125` (81671acf: L38 v3 + U-216, chặn vì `38:S SLIDE`)
- Không gộp gì: STATE `commit_awaiting_verdict: none`, `last_good_tag` `cg-good-20261223-002712…` đã có trong wt. ws-unity bị trả về `cg-pre-20261223-010150` → mất lô build (86414b32 gộp PREP 149–150, 802ae727 L38 v3, 0ef4e7d4 report). wt vẫn giữ PREP 149–151; lượt này lấy lại phần v3.
- **Đổi:**
  1. `749157e6` [U-200]: `levels.js` U38 v3 (K pierTnt 3, ftnt 14, lời giải 4 + 3 + 3), `L38.json` xuất lại (cmp = byte của `802ae727`), metrics, `mac-shots/u200-L38v3/plan.jpg`, report build 01:05 + bảng m6gate.
  2. `15d8c52e` [U-216]: **`m6phys.cs` S v2.** Gốc FAIL là thước đo sai: luật cũ "tâm thân trên dịch > 1.5 m trước khi nghiêng 10°" — toà cao đổ CỨNG quanh mép chân thì tâm đã dịch hc·sin10° + hx(1−cos10°): L38 T **5.11 m**, L37 4.93, L21 4.51, L29 4.32, L5 2.49 (tính từ JSON). Gemini đo L38 2.72 m < 5.11 → số đó không chứng minh trượt; L21/L29 "OK" cũ chỉ vì toà vụn ra (góc từng khối lên nhanh). Nay: **chân** = khối thân trên có đáy trong max(1.5, 10 % chiều cao thân trên) từ đỉnh tầng trệt (L38: sàn + đốt 1, 5 khối, hf 3.7 m); slide = dịch ngang tâm chân − hf·sin(t) − hxF(1−cos t) (t = góc chân). SLIDE khi slide > 1.5 m lúc thân trên tới 10° (hoặc không tới 10° mà slideMax > 1.5). In thêm `footSlideAt10 footSlideMax foot hf comAt10 rigidAt10`. Bỏ `QueuePlayerLoopUpdate` (Gemini: gây lỗi "PlayerLoop gọi lồng"; chỉ `runInBackground` là chạy). TESTER §7 ghi cách đọc mới.
- L39 ftip đã là "Topple the tallest block first." (5 từ) từ PREP 151 (góp ý §5.4 của report đã xong). ftip L37/L38/L39 = 6/6/5 từ. m6gate exit 0.
### Kế hoạch kiểm (lượt build) — làm theo thứ tự
1. refresh_unity(force) → `L39.json.meta` (git add); restart Play (level cache). Console sạch. Map: L38, L39 mở được.
2. **m6phys v2** (backup save trước): jobs `5:S 21:S 29:S 37:S 38:S 39:S`. Kỳ vọng L38: `rigidAt10` ≈ 5.1, `comAt10` cỡ 2.7–6, `footSlideAt10` < 1.5 → OK(tipped). Console phải 0 lỗi (không còn PlayerLoop). Ghi bảng cũ/mới vào report.
   - **Nếu L38 `footSlideAt10` > 1.5 (chân trượt thật khỏi đầu khung thép):** sửa kết cấu trong lượt: `g7uBraced` thêm `P.np` = 2 trụ bê tông ở hai góc x+ (z ±(hz − pw/2)), mỗi trụ hp theo `ptnt`; lời giải đổi 2 + 2 trụ; xuất lại L38, chạy lại 38:S + lời giải 3 lượt (luật 10–3–1).
   - Nếu L5/L37 SLIDE theo đo mới: chỉ ghi (L5 khoá, L37 sửa ở PREP sau cùng lỗ "1 TNT đỉnh").
3. L38 v3 (đã đo ở build 01:05, không đổi vật lý ngoài v3): chỉ 1 lượt lời giải 4 + 3 + 3 xác nhận còn thắng đợt 1; khung Plan như cũ.
4. L37 (tường trang trí tầng trệt, PREP 151): ảnh Plan + 1–2 lượt lời giải. L39: theo kế hoạch PREP 151 (đứng yên, lời giải ≥ 9/10, khung, mù 10 lượt 3 vai đích ≥ 8/10).
5. Bảng S/T L1–36 (xong-khi của U-216): `1:S … 36:S`, `1:T … 36:T` → report, không sửa màn.
6. `python3 -I unity/tools/m6gate.py --md …` exit 0.
- Handoff cho Gemini phải nói rõ: thước đo S đã đổi (lý do + số rigidAt10) để bên chấm không đọc theo luật cũ.
- Lượt PREP sau: L38 (a) chồng TNT xô tháp ở mặt thép (đề xuất thép sang mặt z), L37 lỗ "1 TNT ở 5/6 cao", rồi L40.

## 2026-12-23 PREP (153): sửa FAIL `test-20261223-0236` (lô 1434f876: chặn chỉ vì `39:S WRONGSIDE`)
- Không gộp gì: STATE `commit_awaiting_verdict: none`, `last_good_tag` `cg-good-20261223-015648…` đã có trong wt (a2e62f61). Lô FAIL (PREP 149–152: U-216, L37 tường trệt, L38 v3, L39) vẫn nằm trong wt, build sau gộp lại.
- WIP chưa commit tìm thấy đầu lượt (levels.js 02:53, PREP trước bị ngắt): L41 Harbour Hall → commit `5d594b81` (WIP, chỉ levels.js, `T` đang là `g7uClockSpire` dù chú thích ghi g7uBrickHouse — xem lại khi làm L41); **bỏ** hunk U16 `T.pierTnt 2 → 3` (L1–36 đang khoá chờ Khai, không rõ lý do) — nếu cần: dòng `base: { T: { preset: 'stiff-tip', n: 1, shove: 2.5, pierTnt: 3 }` ở U16.
- **Gốc FAIL (đọc report §2b + ảnh 09/10):** 4 toà WRONGSIDE (A1, B1, A2, B2) đều có toà kề cách 4.3 m phía +x; C1 cùng dãy kiểu mà OK. Ảnh B1 1.5 s: đỉnh ngả +x tựa vào B2, B2 không đổ; sau đó chân thân trên văng −x như cái thang dựa tường → tâm khối lượng cuối −2.1…−2.8 m dù toà đã đổ về +x. A1 5 lần cho dx +9.5 / +3.0 / −2.1 / −0.2 / +0.7: hỗn loạn do va chạm, không phải toà tự đổ ngược. Đo ở 8 s có hàng xóm = đo va chạm.
- **Đổi (`06f45d8e`) `m6phys.cs` S v3:** job `S` gỡ mọi khối của toà khác (không phải anchor) khỏi thế giới trước khi cắt chân (`dead`, `BreakLink`, `Sim.RemoveBody` qua reflection — không mảnh vụn, không onFail), dòng đầu in `othersRemoved`. WRONGSIDE = `dx` cuối < −0.5 **hoặc** `lean10` < 0 (trục đứng thân trên, trung bình theo khối lượng, ngả −x lúc tới 10°) — chặt hơn v2. Job `Sn` = v2 giữ hàng xóm, in `ref-…`, không FAIL. In thêm `topDx` (nửa trên) / `footDx` (chân): cái thang = `topDx` > 0, `footDx` < 0. TESTER §7 ghi cách đọc.
- L39 levels/JSON KHÔNG đổi.
### Kế hoạch kiểm (lượt build)
1. Compile/Console sạch (m6phys ngoài Assets). refresh_unity(force) + restart Play.
2. Backup save. Jobs: `39:S 39:S 39:S 39:S:A2 39:S:A3 39:S:B1 39:S:B2 39:S:B3 39:S:C1 39:S:C2 39:S:C3 39:Sn:B1 39:Sn:A2 38:S 37:S` (S lặp A1 3 lần vì lần trước dao động). Kỳ vọng: S toàn `OK(tipped)`, `othersRemoved` > 0, `lean10` > 0; `Sn:B1` ra `topDx` > 0 & `footDx` < 0 (xác nhận cái thang). Console 0 lỗi (RemoveBody qua reflection).
   - **Nếu `S` một mình vẫn WRONGSIDE ở L39** (toà tự đổ ngược): đó là kết cấu thật → sửa L39 trong lượt: `gn` 3 → 4 hoặc hx 2.6 → 2.3 (toà mảnh hơn ngả rõ hơn), xuất lại L39.json, chạy lại 39:S + lời giải 3 lượt (luật 10–3–1). Không bớt bom.
   - Nếu `ref-` của Sn cho thấy toà tựa vào hàng xóm mà không đổ (B1→B2): chỉ ghi; màn Nghỉ đã 10/10 mù.
3. L37, L38 v3, L39 phần còn lại đã ĐẠT ở `test-20261223-0236`, không đổi → không chạy lại (TESTER: không chạy lại thứ không đụng tới); chỉ 37:S/38:S với v3 để chắc thước đo mới không làm hỏng toà đã OK.
4. `python3 -I unity/tools/m6gate.py` exit 0. Bảng S/T L1–36 (xong-khi U-216) nếu còn thời gian.
- Handoff cho Gemini: nói rõ S v3 chạy toà một mình + lý do (cái thang) + WRONGSIDE chặt hơn (lean10), để bên chấm không đọc theo v2.
- Lượt PREP sau: L38 (a) chồng TNT mặt thép, L37 lỗ "1 TNT 5/6 cao", L40 (cần U-99c), L41 tiếp WIP.

## 2026-12-23 PREP (154): U-208 L26/L30 toà trượt ngang khi mất trụ một bên (M0, ngoại lệ khoá L1–36)
- Đầu lượt: WIP chưa commit (levels.js 03:41, PREP 154 lần trước bị ngắt) = L41: T đổi g7uClockSpire → g7uBrickHouse 8 tầng, bỏ S1/S2 → commit WIP. STATE `commit_awaiting_verdict: none` → gộp `cg-good-20261223-033010-27824-21039` (xung đột QUEUE dòng U-200: giữ bản wt, có thêm ghi chú art P2 + UX vòng 10).
- Chọn U-208 (QUEUE: "sau U-203, trước U-188", U-188 "trước U-200"; U-203 đã build chờ chấm).
- **Gốc:** `Sim.Go` (luật tip v15, như web) lúc 0.2 s cộng `+shove` m/s theo hướng đổ vào MỌI sàn (`decks`); với `shoveAll` (Unity-only, L17/L19/L20/L22/L26/L28/L30 …) decks = cả toà trên tầng trệt. Vận tốc đều cho cả khối = tịnh tiến thuần → toà trượt trên nền/trụ thay vì xoay. L26 H shove 8, L30 T1/T2 shove **20**. Khớp bảng S v4: SLIDE L1 L2 L16 L17 L19 L26 L28 (footSlideAt10 L26 6.8, L28 5.5, L19 7.1). Với decks-only (toà phụ shove 1.5), sàn bị kéo trượt khỏi toà → căng bond.
- **Đổi (`Sim.cs`, hàm mới `Shove(G)`):** `shoveMode = 1` (static, chỉnh qua MCP): cùng động lượng ngang như cũ (Σ khối sàn × shove) nhưng trao dưới dạng **xoay cứng cả toà** (mọi khối cùng bid, trừ trụ, tâm ≥ đỉnh trụ − 0.5 m) quanh **bản lề = mép xa của tầng trệt (−dir) ở cao độ đỉnh trụ**: v += ω × (P − bản lề), angularVelocity += ω; ω = shove·Σm_sàn / Σ(m·h), trần `shoveWMax = 1` rad/s. Tính offline từ JSON: ω L26 H 0.35, L30 T 0.85, L19/L20 T 0.33, đa số toà phụ 0.15–0.4; L28 W 7.5 → trần 1. `shoveMode = 0` = hành vi cũ (A/B). `Sim.shoveLog` ghi lần xoay cuối "bid w hc n mDeck".
- KHÔNG đổi JSON/levels.js. Đổi chung vật lý → ảnh hưởng mọi màn có luật tip (L1–L39).
### Kế hoạch kiểm (lượt build) — theo thứ tự
1. refresh_unity(force) + compile sạch (C# 6), Console 0 lỗi.
2. **L26 trước/sau** (cùng cách đặt bom Khai mô tả: nhiều TNT vào 2 trụ cùng một bên của H): chạy `Sim.shoveMode=0` rồi `=1`, chụp 3–4 khung (0.5/1/2/4 s) hoặc GIF. Đạt: mode 1 toà gãy và đổ nghiêng về phía mất trụ, chân không trượt nguyên khối (đo dịch ngang tâm chân thân trên < 1.5 m lúc nghiêng 10°). Đọc `Sim.shoveLog`. **L30** T1/T2 như vậy.
3. `m6phys` S v4 mode 1: `1:S 2:S 16:S 17:S 19:S 26:S 28:S 29:S 30:S 21:S 4:S 9:S 33:S` — so bảng `build-20261223-0330` §3b: kỳ vọng SLIDE giảm (L26/L28/L19/L16 hết SLIDE). Ghi bảng cũ/mới.
4. Nếu toà đổ quá chậm/yếu ở mode 1 (đứng lại trên bản lề, % tụt): thử `shoveWMax` 1.5 hoặc nhân ω (đổi trong code thành knob `shoveRotK`), KHÔNG quay về tịnh tiến. Nếu đổ ngược/không đổ ở toà phụ decks-only: ghi bid + ω.
5. Hồi quy (luật 10–3–1, sửa vật lý = sửa kết cấu → 3 lượt): L1–L5 bot/lời giải 3 lượt/màn còn thắng đợt 1 (phê); L26 chơi mù 10 lượt 3 vai (mục tiêu ≥ 7/10, đang 3/10); L30 + L4 L9 L21 L33 3 lượt mỗi màn; L37–L39 lời giải 1 lượt. Màn nào tụt rõ → ghi, đề xuất trong report (L1–36 không sửa JSON; chỉnh ω/shove chung trước).
6. `python3 -I unity/tools/m6gate.py` exit 0.
- Handoff cho Gemini: nói rõ đây là đổi vật lý chung (cú xô tip = xoay quanh bản lề, không tịnh tiến), A/B bằng `Sim.shoveMode`.
- Lượt PREP sau: U-188 (L9 hai nửa), rồi U-200 tiếp (L41 WIP: sửa chú thích/pattern sau khi bỏ S1/S2, build web + JSON).

## 2026-12-23 PREP (155): U-188 L9 Wedge Tower hai nửa (Khai 22/12 22h, ngoại lệ khoá L1–36)
- Đầu lượt: STATE `commit_awaiting_verdict: c069d83b` (U-208 build của Claude) → KHÔNG gộp ws-unity; gộp `last_good_tag` `cg-good-20261223-035224-27824-6009` (xung đột QUEUE: U-200 giữ bản wt, U-199 lấy bản tag) → `6ddf9dff`.
- Chọn U-188 (QUEUE: sau U-203, trước U-200; U-208 đã build chờ chấm).
- **Đổi (`2a9207bd`):** `g7u.js` `g7uWedge` thêm `P.twin` (m): nửa sau = chính cái nêm xoay 180° quanh tâm bệ (ảnh đối xứng điểm: mọi x, z → −Lp − v), hai cạnh huyền song song cách 2.2 m = khe nhìn xuyên (vỏ lưng/phào lưng mỏng hơn khi twin). Bệ vuông Lp = L + g/√2 = 13.2 m, 3×3 trụ, `pw` 1.0 → 1.2. Ô lõi trên đường chéo (trước đây nửa ô thò ra sau cạnh huyền) → hộp 1/4 ô ở góc trong, để không có collider ẩn trong khe. Hai thân dính bệ (bg 141), mỗi mái rời một nhóm (141+1 = 142 nửa trước, `bgB` 145 nửa sau). Tỉ trọng lõi `g7uWgCore/Head` ×0.57 khi twin (tổng ≈ nêm cũ; giữ tên vật liệu vì `CityBackdrop.cs`/`Fx.cs` dò đúng tên). Tâm khối = tâm bệ (nêm cũ lệch về mũi → 1 TNT mũi hoặc nổ 2 nhà là đổ, U-141). Cả cảnh dời (+2, +2) để nửa sau nằm trong vòng 17.7 m. `levels.js` U9: lời giải 4 TNT trụ giữa x+ + 3 B + **2 A:z+ trụ giữa** (tháp rộng hơn rơi hụt nửa xa của A: A 71 %).
- Web (Rapier): đứng yên 0; lời giải 94.3 %, spread 10 lượt TB 93.4 min 92.6; 1 TNT mũi 1 %, 2 TNT mũi 1 %, 3 TNT trụ giữa 1 %; 4 TNT trụ giữa x+ đổ cả tháp 73.8 % (A 100 %); 4 TNT trụ giữa z+ 71.6 %; chỉ nổ 2 nhà 15.6 % (cũ trên Unity 99.8 %); wrong 11.3 %. check.js 0 fail. m6gate exit 0. L09.json xuất lại (exporter tái tạo bản cũ đúng byte trước khi đổi — đã cmp).
- **Lưu ý Khai:** Khai đang sửa L1–36 ở bản Unity riêng (cb-khai). L09.json ở đây đổi hẳn (239 khối, 518 bond); khi Khai chép JSON về ws-unity thì L09 của Khai sẽ đè/xung đột → báo Khai trong handoff/NEEDS_REVIEW.
### Kế hoạch kiểm (lượt build)
1. refresh_unity(force) + restart Play (level JSON cache). Console 0 lỗi. Không đổi C#.
2. **Ảnh trước/sau cho Khai** (xong-khi của U-188): Plan mở màn L9 (Phone 1080×1920 và 1320×2868 quality iPhone), + 1 ảnh xoay q1/q2 cho thấy khe nhìn xuyên giữa hai nửa; ảnh "trước" lấy `uxtour`/`mac-shots` cũ của L9. Kiểm khe nhìn xuyên thật (không có mảng che: phào lưng, mái attic). Khung: toà + 2 nhà trong x 0.05–0.95, y 0.10–0.90 (cảnh dời +2,+2 và toà sâu hơn — CameraRig tự lấy khung, đo số).
3. Đứng yên 10 s: 0 khối chết/rơi (tháp nặng gấp đôi trên bệ; nếu trụ/sàn bệ nứt → tăng `pierTnt` W hoặc hạ `TWIN_WG` 0.57 → 0.5 trong g7u.js, xuất lại).
4. Lời giải (bot `plan` của JSON) 3 lượt: thắng đợt 1 (≥ 85 %). Nếu PhysX không đổ tháp với 4 TNT trụ giữa: ghi % và thử `W.shove` 2.5 → 3 (levels.js base) trước, không bớt cấu trúc.
5. Mục tiêu U-188: **1 TNT ở chân mũi không còn thắng** (thử 1 TNT trụ mũi x+, 1 TNT trụ mũi z+, 1 TNT góc mũi), **chỉ nổ 2 nhà không thắng**, **Ball 1 cú vào mái vẫn phá rõ** (ảnh, % sau cú). Chơi mù 3 lượt (1 moi, 1 thuong, 1 gioi theo TESTER.md) ≥ 2/3 thắng — màn giới thiệu Ball phải dễ.
6. Nếu U-208 (cú xô xoay, `Sim.shoveMode`) đã PASS và nằm trong bản: đo với mode mặc định; nếu chưa: đo cả hai mode cho chắc.
7. `python3 -I unity/tools/m6gate.py` exit 0.
- Handoff cho Gemini: L9 đổi kết cấu (hai nửa, khe 2.2 m), art giữ tên vật liệu nên skin như cũ; nhờ Gemini nhìn khe và nửa sau có đẹp/đủ cửa sổ (mặt -x/-z của nửa sau nay quay ra sau, bệ có cửa kính cả 4 mặt).
- Lượt PREP sau: U-206 (L12 nhà kiểu chùa) hoặc U-200 tiếp (L41 WIP).

## 2026-12-23 PREP (156): U-206 L12 nhà phụ kiểu chùa (Khai 22/12 22h, ngoại lệ khoá L1–36)
- Đầu lượt: STATE `commit_awaiting_verdict: none` → gộp `last_good_tag` `cg-good-20261223-041807-27824-2399` (xung đột QUEUE: U-188 giữ bản wt, U-204 lấy bản tag có "UX vòng 11", bỏ dòng U-199 "proposed" trùng) → `4e0750f9`.
- U-188 (L9 hai nửa, `2a9207bd`) vẫn chờ build; chọn U-206 (QUEUE: sau U-188).
- **Đổi (`e6f93392`):** `g7u.js` `g7uBrickHouse` thêm `P.pg` (chỉ trang trí, bảng màu như K12 của chùa): mỗi trụ bọc hộp sơn đỏ `0x9A2E24` + đế đá + khối đấu gỗ; tường: khung + cửa song gỗ (tầng trệt mặt z+ là cửa tối, còn lại cửa sổ gỗ), dầm đầu tường, bậu đá; giữa 2 tầng: mái váy cong (`roofC` ov 0.9) + lan can; trên đỉnh: mái cong dưới (ov 1.2) + gác lửng trát kem cột đỏ + mái cong trên + bờ nóc, hai đầu hất lên, chóp vàng. `gable(..., bare)` mới: chỉ khối, không mặt ngói. 4 tấm mái gable mỗi nhà giữ nguyên kích thước/khối lượng/tầng, chỉ đổi key `g7uShin` → `g7uShinPg` (= g7uShin + `hide:true`). `levels.js` L12: H, B `pg: 1`; B thêm `tw` kem (màu tường).
- Đối chiếu JSON cũ/mới: 93 khối, 204 bond, links giống hệt; 0 khác ngoài `kd`/`key` (8 tấm mái H/B); materials: `g7uShin` → `g7uShinPg` chỉ khác `hide`. Decor 793 → 1331 mảnh. Web: đứng yên 0, plan 95.9 %. Ảnh web `unity/mac-shots/u206/web-L12-after.png`.
- **Lưu ý:** L12 nằm trong khoá L1–36 (Khai đang sửa ở cb-khai): khi Khai chép JSON về, L12.json đè nhau → báo Khai trong handoff/NEEDS_REVIEW (chỉ khác decor + key mái).
### Kế hoạch kiểm (lượt build)
1. refresh_unity(force) + restart Play (level JSON cache). Console 0 lỗi. Không đổi C#.
2. Ảnh L12 trước/sau ở góc Plan mở màn (Phone 1080×1920 + quality iPhone 1320×2868); ảnh "trước" lấy `uxtour/` hoặc `mac-shots/` cũ có L12. Xem: 8 tấm mái ẩn thật (Sim.cs `def.hide → mr.enabled = false`), không còn bậc mái gable lộ ra dưới mái cong; skin Unity `CityBackdrop.cs` nhánh `isTieredPagoda`: tường `bkw` H/B đang `tx-brick` — nếu nhìn ra gạch mà không phải trát kem thì ghi cho Gemini (art), KHÔNG sửa CityBackdrop.
3. Kiểm nhanh: đứng yên 10 s 0 khối chết/rơi; không mảnh decor lơ lửng (mái váy, lan can, gác lửng theo khối chủ). Lời giải (plan) 3 lượt (luật 10–3–1: decor-only nhưng mái đổi key) thắng; chơi mù 3 lượt vẫn thắng (xong-khi U-206).
4. Đặt TNT lên mái H/B (khối ẩn): TNT phải nằm trên mặt mái cong nhìn thấy (`SitOnLook` U-110), không lơ lửng. Mảnh vỡ mái (Debris.cs, hide → lấy màu decor) không trắng/xám lạ.
5. occ45 (check.js, chỉ ghi): web 6/8 như trước; xác nhận trụ bài học P x+ giữa / z+ giữa vẫn nhìn thấy (mái H/B nay chìa 1.2 m).
6. `python3 -I unity/tools/m6gate.py` exit 0.
- Handoff cho Gemini: L12 H/B nay kiểu chùa (decor), nhờ rà skin: tường H/B trát kem thay gạch, mái decor đỏ đồng bộ chùa giữa (nhánh `g7uShin` của L12 trong CityBackdrop nay không còn khớp vì khối mái ẩn).
- Lượt PREP sau: U-207 (L14 Dome Opera) hoặc U-200 tiếp (L41 WIP).

## 2026-12-23 PREP (157): U-207 L14 Dome Opera v4 (Khai 22/12 22h, ngoại lệ khoá L1–36)
- Đầu lượt: STATE `commit_awaiting_verdict: cb0e5b3d` (build U-188/U-206 của Claude) → KHÔNG gộp ws-unity; gộp `last_good_tag` `cg-good-20261223-050654-27824-4960` (xung đột QUEUE: U-188 giữ bản wt, U-204 lấy bản tag) → `598fc334`.
- U-188, U-206 đã build chờ chấm; chọn U-207 (QUEUE: sau U-206).
- **Đổi (`47c17bd8`):** `levels-v2.js` thêm `U14v4` (slot 14 trong `levels.js` trỏ về v4; quay lại: `VARIANT=L14v3`). (1) V +1 đoạn thân 5.5 m: `nb 3, bh 23.5, dy 35.5` (trống + vòm giữ nguyên, chỉ nâng); đỉnh lõi 40.3 → 45.8 m, đèn lồng ~52 m. Cụm trụ giữ v3 (gần 4×4, hai bên 3×3, sau 2×2). (2) 4 nhà thành **2 dãy phố đối xứng qua đường chéo camera mở màn**: dãy z+ = N (2.4, 11) + W (−6.4, 11), dãy x+ = E (11, 2.4) + K (11, −6.4); mỗi nhà 6.8 × 5.4 m, 2 tầng 5.5 m, lưới 4×3 trụ; cặp trong N/E mái dốc (giữ màu đỏ / xanh lá + mái hiên), cặp ngoài W/K mái bằng (kem / xanh dương). Góc trước (+x,+z) bỏ nhà K cũ → sân trống, thấy một phần cụm gần dày; cụm hai bên khuất nửa sau dãy phố; mặt sau V vẫn hở (bài học xoay tìm trụ mỏng như v3). Cả 4 nhà `preset none` (W cũ `weak-tip`). Id K/N/E/W và màu giữ nên nhánh `isDomeOpera` trong CityBackdrop.cs vẫn khớp theo bid.
- Web (Rapier): đứng yên 0 / 0 khối / drift 0.023; lời giải 2 đợt `[S2 12 TNT dọn 4 nhà, S1 8 TNT mặt sau V]` 18.6 → 85.7, spread 10 lượt TB 85.8 min 84.6 (v3 cùng đo: TB 83.3 min 81.3); 1 TNT 0.8 %; sai cách 12.3 %; pad far 17.1 / farT 16.8 (v3 18.9 > 17.7, đang trượt cổng pad); 340 khối, 887 bond; occ45 web 14/38 trụ thấy được từ góc mở (v3 0/38). Bot mù web 6 lượt/vai: moi 6/6 (17.2 TNT), thuong 0/6, gioi 0/6 — v3 cùng đo 5/6, 0/6, 0/6 (web không khớp Unity: v3 Unity người thật 3/10, moi 0/4; chỉ dùng để so hai bản). m6gate exit 0. Exporter tái tạo L14.json cũ đúng byte trước khi đổi (đã cmp).
- **Lưu ý Khai:** L14 trong khoá L1–36 (Khai sửa ở cb-khai) → khi chép JSON về, L14.json đè nhau; báo trong handoff/NEEDS_REVIEW.
### Kế hoạch kiểm (lượt build)
1. refresh_unity(force) + restart Play (cache JSON). Console 0 lỗi. Không đổi C#.
2. Ảnh L14 trước/sau góc Plan mở màn (Phone 1080×1920 + quality iPhone 1320×2868); "trước" = `uxtour/06-level-start.jpg`. Khung: mọi khối tính điểm trong x 0.05–0.95, y 0.10–0.90 (tháp cao hơn ~5.5 m — đo đỉnh vòm + đèn lồng; ra ngoài → ghi số, CameraRig tự lấy khung, không sửa JSON). Xem: 4 nhà đều nhìn thấy, không nhà nào che hết chân tháp.
3. Đứng yên 10 s: 0 khối chết/rơi (thân V nặng thêm 1 đoạn lõi trên cụm 2×2; nếu cụm sau nứt/lún trên PhysX → thử `bh 22` trước (đoạn thân thấp hơn, nhẹ hơn); không đổi `CORE_DO` (dùng chung); tăng `clc` cụm sau 2 → 3 là đổi độ khó, ghi trước khi làm).
4. Lời giải (plan) 3 lượt: kỳ vọng sát 85 như web; nếu < 85 cả 3 lượt thì ghi số, không nới (màn Hard, lời giải tay của tester mới là thước).
5. **Chơi mù 10 lượt 3 vai (TESTER.md, sửa kết cấu/độ khó → đủ 10):** dải Hard 30–50 % (v3 đang 3/10). Lệch dễ (≥ 6/10) → đòn bẩy theo thứ tự: `tntStart/charges` 20 → 18; hoặc cụm gần 4×4 → 5×5 (clc). Lệch khó (≤ 2/10) → W/K về `weak-tip`. Mỗi lần một đòn bẩy, 3 lượt.
6. `python3 -I unity/tools/m6gate.py` exit 0.
- Handoff cho Gemini: L14 đổi bố cục (4 nhà 2 dãy đối xứng, V cao hơn 1 đoạn thân); id/màu giữ, nhờ rà skin thân V đoạn mới (pilaster/cửa sổ tự sinh) và mái N/E.
- Lượt PREP sau: U-209 (L27 chóp vương miện) hoặc U-212 (L30 thêm toà bên) / U-200 tiếp (L41 WIP).

## 2026-12-23 PREP (158): U-188 sửa sau FAIL `test-20261223-0542` (Gemini chấm `cb0e5b3d`)
- Đầu lượt: STATE `commit_awaiting_verdict: none`, `last_verdict: FAIL` (lô U-188 + U-206 của Claude; ws-unity trả về `cg-pre-20261223-051334-27824-7524`), `last_good_tag` = `cg-good-20261223-050654-27824-4960` đã nằm trong wt (merge `598fc334`) → không cần gộp. fails.tsv: U-188 1, U-206 1.
- Lý do FAIL (chỉ U-188; U-206 L12 đạt hết, kể cả SitOnLook + mù 3/3): (1) Ball 1 cú vào đỉnh 1.4 %, 2 cú 2.2–3.0 % (xong-khi "Ball 1 cú vẫn phá rõ"); (2) `m6phys 9:S:W` SLIDE/WRONGSIDE 3/3 (`shoveLog "W flat share 0.11 v 2.5"`: cú đẩy sàn bệ phẳng của web). Bản sửa PhysX của lượt build (`25330f09`: wg 0.35, B z 12.2) đã mất khi ws-unity bị trả về → lấy lại tay trong wt.
- **Chẩn đoán Ball (đọc code, không chạy):** `Game.Ball` → `Sim.CapsuleHit(dmg 600, rc 1.3, R 2.6, ry 1.3, maxKills 14, pierce)`; ô đỉnh `g7uWgHead` hp 70 × chp 8 = **560** → chỉ ô nằm trong 1.3 m quanh đường vung (f = 1) chết, ra ngoài f < 0.93 là sống → 1–4 ô. Đẩy `Drive 4500` không lay nổi mũ ~100 t, và mũ nửa trước bị nửa sau chặn (khe vuông góc hướng camera). `9:T:W` (1 TNT ở mũ) cho 99.3 % → giết được ô mũ là đủ kéo dây chuyền.
- **Đổi (`93e9048e`, chỉ levelgen + L09.json, không C#):**
  1. `g7u.js` `g7uWedge`: `P.wg` (như 25330f09) + `P.chpH` = hệ số hp riêng cho ô mũ (mặc định = chp). `levels.js` U9 W: `wg: 0.35, chpH: 4` → ô mũ **280 hp**: cú Ball giết mọi ô mũ trong ~2 m quanh đường vung (600·f ≥ 280 ⇔ f ≥ 0.47), tối đa 14.
  2. U9 base W: `shoveAll: 1` (Unity-only như L17/L19/L20/L26/L30) → `Sim.Shove` mode 2 thấy mDeck = cả toà → xoay quanh hàng trụ xa (w ≈ 2.5/hc ≈ 0.15–0.2 rad/s) thay vì đẩy sàn bệ ra khỏi chân tháp. JSON: group W decks 1 → 176 (8 piers).
  3. Nhà B `z 11 → 12.2` (như 25330f09).
- Web: đứng yên 0 / 0 / drift 0.024; plan **94.9 %**; 1 TNT 1.2 %; wrong 14.5 %; far 17.9 / farT 17.7; check.js 0 fail. m6gate exit 0. Exporter tái tạo L09.json cũ đúng byte trước khi đổi (cmp). JSON: 239 khối / 518 bond, mũ 40 ô hp 280, lõi 120 ô hp 560.
### Kế hoạch kiểm (lượt build)
1. refresh_unity(force) + restart Play (cache JSON). Console 0 lỗi. Không đổi C#.
2. **Ball (xong-khi):** qua đường người chơi (`Chip("wreck")` + `Tap`) vào mũ ở góc mở màn (như tester: (0.50, 0.77)) và vào điểm reticle: ghi số ô chết, % sau 5 s, ảnh. Đạt: 1 cú phá rõ (mũ thủng/rơi, kỳ vọng ≥ 15–20 % nếu kéo dây chuyền như `9:T`; tối thiểu một mảng mũ rõ). Nếu vẫn < 5 %: hạ `chpH` 4 → 3 (210 hp: giết tới ~2.2 m), xuất lại; nếu mũ thủng nhưng không rơi: ghi, đề xuất cho Lead (không sửa Ball chung — đổi cảm giác booster mọi màn).
3. **`m6phys` `9:S:W` 3 lượt + `9:T:W`:** đạt = OK(tipped) cả 3 (`shoveLog` phải là `W w … hc … n …`, không còn `flat share`). Nếu vẫn SLIDE: thử `shove` W 2.5 → 4 (w tăng), ghi footSlideAt10.
4. Hồi quy U-188 (như lượt build 0535): đứng yên 10 s 0 rơi; lời giải (plan) 3 lượt WIN đợt 1 (shoveAll đổi hướng đổ: kiểm tháp vẫn đổ +x lên A); 1 TNT mỗi trụ W (8 trụ) không thắng; chỉ nổ 2 nhà không thắng; 1 TNT ở mũ ghi số (T, chỉ ghi). Mù 3 lượt (moi/thuong/gioi) ≥ 2/3.
5. Khung Plan 1080×1920 (như cũ x 0.185..0.817, y 0.236..0.875). `python3 -I unity/tools/m6gate.py` exit 0.
6. Lô này còn U-206 (L12, đã đạt ở `test-0542`, không đổi) và U-207 (L14 v4, `47c17bd8`, kế hoạch kiểm ở PREP 157 bên trên): kiểm theo kế hoạch đó. Nếu U-188 vẫn không đạt Ball sau bước 2 → `git revert 93e9048e 2a9207bd` trong lượt build để U-206/U-207 lên được (ghi rõ trong report), U-188 quay lại PREP.
- Góp ý tester (không làm lượt này): ở góc mở màn khe 2.2 m nằm chéo, khuất → tháp trông như một khối. Muốn thấy khe ngay thì phải lật nêm (khe dọc hướng nhìn) = đổi kết cấu + lời giải → hỏi Lead/Khai trước.

## 2026-12-23 PREP (159): U-209 L27 chóp vương miện (Khai 22/12 22h, ngoại lệ khoá L1–36)
- Đầu lượt: STATE `commit_awaiting_verdict: 50b19881` (build U-206/U-207 của Claude) → KHÔNG gộp ws-unity; gộp `last_good_tag` `cg-good-20261223-060308-27824-2293` (không xung đột) → `76160c20`. Không có report FAIL mới cho việc Claude; U-206/U-207 đang chờ chấm → chọn U-209 (QUEUE: sau U-207).
- Ảnh gốc `mac-shots/f218d883/L27-plan.png`: chóp xám tối + đai tối chìa ra mọi phía → đọc như cái nắp úp.
- **Đổi (`f2d49e94`, chỉ levelgen + L27.json, không C#):** `g7u.js` `xchCrown` + hàm mới `xchBrackets` khi `P.brk` (U27 X: `brk: 4`). Khối `g7uXcCrown` giữ nguyên hộp/khối lượng/hp/vị trí → bài học (đỉnh nặng lệch +x) và độ khó không đổi. Chỉ decor:
  1. Đai chân + gờ đỉnh sát mặt thân ở x−/z± (bỏ viền chìa 0.3–0.4 m mọi phía); dải tối (`crownD`) chỉ còn là soffit dưới phần đua +x.
  2. 4 công-xon chéo bê tông (`kq` xoay quanh z) từ mặt x+ của thân (~5 m dưới chóp, có bản đế tối) lên mép phần đua, mỗi cái có dầm đỡ ngang ngay dưới chóp.
  3. Đỉnh thu 2 bậc trên trục thân (7.8 × 8.8 rồi 5.2 × 6.2 m, gờ sáng) + 4 chóp nhỏ góc + cột tín hiệu ngắn đèn đỏ (thay hộp kỹ thuật + cột cũ). Đỉnh cao nhất ~+4.4 m trên mặt chóp (cũ ~+3.1 m): khung cao thêm ~1.3 m.
- Màu decor dùng lại K27 `crown/crownD/lite` → skin Gemini trong `CityBackdrop.cs` (`isCrownExchange`, retint theo màu) vẫn bắt. Decor gắn vào khối chóp nên rơi theo chóp.
- Web: exporter tái tạo L27.json cũ đúng byte trước khi đổi (cmp). Sau: 92 khối / 195 bond / links y hệt, chỉ `kd` khối 38 đổi (38 → 58 mảnh, tổng decor 571 → 591). check.js: đứng yên 0 / 0 / drift 0.028, plan 99.5, fails []. m6gate exit 0. Ảnh web `mac-shots/u209/web-L27-crown-{before,after}.png`, `web-L27-start-after.png`.
### Kế hoạch kiểm (lượt build)
1. refresh_unity(force) + restart Play (cache JSON). Console 0 lỗi. Không đổi C#.
2. Ảnh L27 trước/sau góc Plan mở màn (Phone 1080×1920 + quality iPhone 1320×2868); "trước" = `mac-shots/f218d883/L27-plan.png`. Nhìn: chóp không còn viền chìa mọi phía, công-xon dưới phần đua +x thấy được ở góc mở, đỉnh bậc thu. Nếu công-xon bị skin tô sai màu (retint theo màu `crown`) → ghi việc art cho Gemini, không sửa C#.
3. Khung: X 64 m + đỉnh bậc (cao hơn ~1.3 m) trong x 0.05–0.95, y 0.10–0.90 (CameraRig tự lấy khung).
4. Kiểm nhanh: đứng yên 10 s 0 khối chết/rơi; không mảnh decor lơ lửng (công-xon, đỉnh bậc theo khối chóp); khi tháp đổ, công-xon đi cùng chóp (chấp nhận được: decor của chóp).
5. Lời giải (plan) 3 lượt thắng; chơi mù 3 lượt (TESTER.md: decor-only → 3 lượt) vẫn thắng (xong-khi U-209). Đặt TNT lên đỉnh chóp: TNT nằm trên mặt nhìn thấy (`SitOnLook`), không lơ lửng trên khoảng hở giữa bậc thu và mép chóp.
6. `python3 -I unity/tools/m6gate.py` exit 0.
- Handoff cho Gemini: L27 chóp đổi decor (đai/gờ sát thân, soffit tối, 4 công-xon, đỉnh 2 bậc); nhờ rà skin công-xon + bậc đỉnh.
- Lượt PREP sau: U-212 (L30 thêm toà bên, sau U-208) hoặc U-200 tiếp (L41 WIP).

## 2026-12-23 BUILD 07:0x: gộp PREP 155–159 → U-206 + U-209 lên chấm; U-188, U-207 gỡ
- U-188: lô gộp mang lại `2a9207bd`/`93e9048e` (đã gỡ ở build 06:06, mất khi ws-unity bị trả về) → revert lại. **PREP sau phải revert 2 commit đó trong wt** (hoặc làm bản Ball mới trên nền revert), kẻo lượt build sau lại gộp về.
- U-207: thử cụm sau 3×3 (`clc [3, 3, 3, 4]`, không commit) — góc sau chắc (B4–B10 ≤ 3.9 %), nhưng **mặt x− Unity** (= hàng ngoài cụm bên 3×3 + cụm sau) 5 TNT → 77 % (`play.cs Q5`). **Unity z ngược web**: cụm sau web (−x, −z) = Unity (−x, +z); lời giải S1 `V:x-` 0..2 nằm trên cụm bên, 3..4 + `V:z-` trên cụm sau. v4 đã revert trong ws-unity (`47c17bd8`); wt vẫn còn → PREP sau revert trong wt hoặc làm tiếp trên đó. Hướng: dày cả mặt sau + hông-sau (clc cụm bên phía sau 4, hoặc `xw` kín) / hạ trọng tâm V; đích `Q4–Q8` < ~40 % trước khi mù 10.

## 2026-12-23 PREP (160): U-207 L14 v5 sau FAIL `test-20261223-0615` (mù 6/10) + gỡ thử cụm sau 3×3 ở lượt build 07:0x
- Đầu lượt: STATE `commit_awaiting_verdict: b71bd85c` → KHÔNG gộp ws-unity; `last_good_tag` `cg-good-20261223-060308` đã nằm trong wt. Cây có sửa dở của một PREP trước (v5 chưa đo): đo lại, sửa, commit.
- **Vướng gộp:** wt còn v4 (`47c17bd8`), ws-unity đã revert (`eda47988`, chưa vào tag nào). Sửa cùng dòng `levels.js` / `levels-v2.js` / `L14.json` (1 dòng) / `play.cs` (mode B/Q ở `05409c2d`) sẽ xung đột, relay chỉ tự gỡ tài liệu → bỏ lượt. Nên: v4 + v5 nằm trong **file mới `levels-v3.js`**, `levels.js` chỉ thêm 2 dòng cuối (`module.exports[14] = require('./levels-v3.js').U14v5`); `levels-v2.js` không đụng. `git merge-tree ws-unity HEAD` sạch; bản gộp dựng L14 giống hệt dữ liệu.
- **Đổi (`1099b861`):** U14v5 = v4 + cụm trụ hai bên `clc [2, 4, 4, 4]` (hai bên 3×3 → 4×4; gần 4×4, sau 2×2 giữ) + 4 nhà K/N/E/W về `weak-tip` (base chỉ còn `V: none`). `g7u.js` `nOfC`: vòm trắng trên mỗi ô cửa lấy cỡ/tâm theo hai cụm hai đầu mặt (chỉ decor; v3 cũng đổi decor vòm nếu xuất lại).
- Web (Rapier): đứng yên 0 / 0 / drift 0.022; 354 khối / 939 bond; pad far 17.1 / farT 16.8; lời giải 4 đợt `[H4 1 TNT/nhà, V:x- 6, 4, 6]` = 14.5 / 19.9 / 81.7 / **89.7**; spread 10 TB **89.8** min 86.7; check.js 0 fail. Độ khó: 5–8 TNT mặt sau 1 đợt **6.6 %** (v4: 4 TNT 61.5 %), 12 TNT x−+z− 1 đợt 9.9 %; 2 đợt mặt sau (10) ~V 74 %; 16 TNT hai mặt trước dày 27.8 %. Thắng cần ≥ 3 lần nổ mặt sau (~16 TNT) → phung phí > 4 TNT là thua.
- **Lượt build cần làm sau khi relay gộp:**
  1. **Xuất `L14.json`** (không commit trong PREP vì xung đột): `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u14.html 14` rồi `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/export-levels.js /tmp/game-u14.html 14` (ghi thẳng `Resources/Levels/L14.json`; nếu báo màn sửa tay thì dừng, hỏi). Kỳ vọng: 354 bodies, 939 bonds, 1350 decor; "web plan 20 TNT" một đợt = 19.9 % là bình thường (plan phẳng, đợt 3–4 cần chọn lại hàng trong). Bản thử `/tmp/p160/x5/L14.json`. Commit JSON.
  2. **`git apply unity/tools/bench/u207-play.patch`** (patch trên play.cs của ws-unity có B/Q): L14 S = 4 đợt `[0..3] [4..9] [10..13] [14..19]`; ở S, khối plan đã chết → thay bằng upright sống gần nhất cùng toà cùng độ cao (như web chọn lại hàng trong); Q<n> = plan từ 4 (mặt x− của v5). Không áp được (ws-unity bị trả về) → sửa tay theo patch. Xoá file patch sau khi áp.
  3. refresh_unity(force) + restart Play (cache JSON). Console 0 lỗi. Không đổi C# trong Assets.
  4. Đứng yên 10 s 0 rơi (nhà weak-tip: xem có nhà tự nghiêng không). Khung Plan 1080×1920 + 1320×2868 (như v4: x 0.159..0.841, y 0.212..0.860).
  5. Lời giải `14:S` ×3: đạt ≥ 85 ở đợt cuối. Nếu Unity < 85 vì V còn gốc đứng: ghi số, thử đợt 4 thêm 2 TNT (plan còn 0 dư) — không nới.
  6. Độ khó mặt sau (Unity dễ đổ hơn web): `14:Q4`, `14:Q6`, `14:Q8`, `14:B4`, `14:B8` — đích < 8 TNT mặt sau một đợt ≤ ~40 %. Nếu Q6 ≥ 70 % (như v4) thì 4×4 vẫn yếu trên PhysX → ghi, không đưa lên chấm.
  7. Chơi mù 10 lượt 3 vai (TESTER.md, đổi kết cấu): dải Hard 30–50 % (3–5/10). Lệch khó (≤ 2/10): `tntStart`/`charges` 20 → 22 trước (luật không bớt bom; thêm bom được). Lệch dễ (≥ 6/10): cụm sau 2×2 → 3×3 (`clc [3, 4, 4, 4]`).
  8. Nhìn: vòm trắng các ô cửa khớp cụm (không chồng lên gạch), 4 nhà weak-tip đổ gọn; `python3 -I unity/tools/m6gate.py` exit 0.
- Lưu ý Khai: L14 trong khoá L1–36 (cb-khai) → L14.json đè nhau khi Khai chép về; ghi NEEDS_REVIEW ở lượt build.
- QUEUE chưa ghi (đang có commit chờ chấm); lượt build ghi U-207 = built.

## 2026-12-23 BUILD 12:0x: U-207 v5 đo Unity → gỡ (revert 1099b861 e1c62de9 05b3c45d), blocked chờ Khai
- Đạt: đứng yên 939/939, khung x 0.159..0.841 y 0.212..0.860, `14:S` 3/3 WIN 87–98, `Q4/6/8` 5/9/12 %, `B4/6/8` ≤ 2 %. Không đạt: BotBench mù 4×3 = 12/12 (moi 12.8 TNT qua 4 đợt chỉ ở góc mở màn): hư hại dồn nhiều đợt hạ V. `clc [3,4,4,4]` 12/12; nhà `none` 12/12 (nhưng dùng 18–20 TNT).
- PREP sau: wt-claude còn `1099b861` → gộp `last_good_tag` (sau khi lượt này PASS) sẽ gỡ nó; KHÔNG làm U-207 tới khi Khai gỡ blocked (NEEDS_REVIEW 23/12 12:2x).
## 2026-12-23 PREP (161): U-212 L30 thêm toà bên (Khai 22/12 22h, ngoại lệ khoá L1–36)
- Đầu lượt: STATE `commit_awaiting_verdict: cce747a6` (build U-223 + U-188) → KHÔNG gộp; wt không có commit nào ngoài ws-unity (không có U-207 để revert). Cây còn sửa dở chưa commit của một PREP U-188 trước (mũ L9 `hs 4 / hh 2.25 / bkH 0.03`, `build.js` b.bondK) — đã bị U-223 (Ball mới) thay → **không đưa vào**: cất thành `unity/tools/bench/u188-crown-bkH.patch` (chỉ levelgen; `git apply` rồi xuất lại L09 nếu Ball U-223 vẫn không phá mũ), cây trả về HEAD.
- Việc: U-212 (U-211 là luật, phần rà L7–36 chờ U-210 parked; U-208 đã built nên U-212 làm được).
- **Đổi (chỉ levelgen + L30.json + bench play.cs, không C# Assets):** thêm toà **P** = tiệm gạch nhỏ 2 tầng (`g7uBrickHouse` hx 2.25 hz 1.75 fh 4.5, mái gable, mái hiên sọc xanh mặt z+, tầng trệt tường thật — đúng U-211) ở web (−2.5, 15.0), trước mặt đá z+ của T2 (khe 0.75 m). Ở góc mở màn Unity (z ngược): P đứng **trước-trái** (lateral −12.4, Y +13) → đối xứng với Y, che chân T2 như Y che chân T1. Ngoài mọi vệt đổ (T1 +x, T2 −x; T2 đổ sai +z không tới B, cách 6 m); góc xa 17.3 m (< 17.7). `weak-tip`, pierTnt 2: 4 TNT mặt z+ đổ hẳn (2 TNT 16 %). Lời giải 14/30 TNT: đợt 1 = 4 T1 + 4 P, đợt 2 = 6 T2 (cũ 10).
- Web: đứng yên 0 / 0 / drift 0.012; plan 25.3 → **92.0**; nhiễu 10 lượt TB **93.6** min 88.9 (cũ 93.5 / 88.4); T2 không đổ theo đợt 1 (10/10); 0 OOPS; check.js fails []; m6gate exit 0. 184 khối / 331 bond / 689 decor (cũ 161 / 287 / 623). P = 2.6 % khối lượng. Ảnh web (camera web dấu khác Unity: P nằm giữa) `unity/mac-shots/u212/web-L30-start-{before,after}.png`.
- `unity/tools/bench/play.cs`: đợt L30 `[0..7] [8..13]` (cũ `[0..3] [4..9]`).
### Kế hoạch kiểm (lượt build)
1. refresh_unity(force) + restart Play (cache JSON). Console 0 lỗi.
2. Ảnh L30 trước/sau góc Plan mở màn (Phone 1080×1920 + 1320×2868); "trước" = `mac-shots/u43-L28-L30/L30-after-plan.png`. Nhìn: P trước-trái, cân với Y, không che hết thùng đỏ/cột x+ T1. Khung: mọi khối tính điểm (cả P) trong x 0.05–0.95, y 0.10–0.90. Nếu P lệch xấu (quá gần camera, che cả đáy T2): dời z 15 → 14.5 hoặc x −2.5 → −3.5 rồi xuất lại.
3. Đứng yên 10 s 0 rơi (P cách đá 0.75 m).
4. `play.cs` `30:S` 3 lượt: thắng ≥ 85 ở đợt 2, P đổ ở đợt 1, mảnh P không vào hộp B (không OOPS). Nếu 4 TNT không đổ P trên PhysX: ghi số, thử pierTnt 2 → 1.5.
5. Chơi mù 10 lượt 3 vai (TESTER.md, đổi kết cấu): dải Boss 6–8/10, người giỏi thắng nhiều nhất. Lệch khó: thêm TNT 30 → 32 (không bớt bom).
6. `python3 -I unity/tools/m6gate.py` exit 0. Ghi NEEDS_REVIEW: L30.json trong khoá L1–36 (cb-khai) đổi theo U-212.
- Handoff Gemini: L30 có toà mới P (gạch mặc định K4 + mái hiên xanh); `CityBackdrop.cs` `isLiftBridge` có thể cần skin P cùng kiểu Y.

## 2026-12-23 PREP (162): U-223 sửa sau FAIL `test-20261223-1240` (Net không bật khi vung Ball)
- Đầu lượt: STATE `commit_awaiting_verdict: none`, `last_good_tag` `cg-good-20261223-080416-27824-1930` đã trong wt (merge: already up to date). Report FAIL mới nhất là U-223 (U-188 L9 hai nửa ĐẠT trong cùng report) → sửa U-223 trước.
- ws-unity bị trả về `cg-pre-20261223-122235`, nên U-223 (`64a42d4e`) không còn ở đâu: áp lại vào wt bằng `git show 64a42d4e | git apply` → `f7c781f8` (y hệt). U-188 `c82082c9` vẫn trong wt (đã đạt).
- **Sửa (`d2770bc8`, Game.cs `UseBoosterAt`):** `if ((armed == "wreck" || armed == "sky") && netOn) { NetDown(); NetUp(); }` trước khi chạy Ball/Sky. Giống `Blast()`: Net đã bật thì bị tiêu 1 và dựng vòm (`sim.SetKeepShield(true)`) ngay cú Ball/Strike; vòm đang có (BLAST trước, hay cú Ball 1 → cú 2) giữ nguyên, chỉ hạ ở BLAST sau (như cũ). Ball + Net chọn sẵn ở PreLevel (`PrePaid` đặt `netOn`) cũng chạy qua đây.
- Không đổi: lực/hướng Ball (`BallDrive`), lõi `g7uPtCore` 1040 HP > `BallDmg` 650 (L28 nhắm giữa `P` 0 % — đó là việc U-224/U-225 theo vật liệu, không làm ở đây).
### Kế hoạch kiểm (lượt build)
1. Compile + Console 0 lỗi/warning.
2. Đúng kịch bản FAIL: `L20_W2_NET` (bật chip Net, Ball 2 cú `(0.52,0.52);(0.52,0.44)`) và `L28_Pup_NET` (`(0.50,0.72);(0.50,0.64)`): kỳ vọng `sim.KeepShield == true` ngay sau cú 1, `keepHit` 0 %, không OOPS; chip Net tụt 1 (đúng 1 lần cho cả 2 cú). Thêm: Net + Sky Strike trên L20 → vòm lên, 0 OOPS.
3. Net chọn sẵn ở PreLevel (Hard/Boss: L28) + Ball → cùng kết quả, `paid["net"]` tiêu đúng 1.
4. Không Net: ghi lại `L20_W2_noNet`, `L20_ctr_noNet`, `L28_Pup_noNet` (đợt trước OOPS 77–91 %: bóng không chạm nhà xanh, tháp đổ về nó). Coi là hệ quả kết cấu (L20 ftip: "Drop both towers back onto the red hall") như TNT đặt sai mặt — chỉ ghi số. Nếu Lead/Gemini đòi 0 OOPS cả khi không Net: thử `BallDrive` 4500 → 6500 (đẩy mạnh hơn theo `camF` = về phía sau) rồi đo lại 3 kịch bản; không đổi cơ chế khác.
5. Hồi quy U-223 như report trước (L9 SC0/SC1/SC2, L14 dome) + U-188 L9 (đã đạt, không chơi mù lại: không đổi level). `python3 -I unity/tools/m6gate.py` exit 0.
- Handoff Gemini: U-223 cơ chế + Net; sau PASS là phần art bóng to (report §5).
## 2026-12-23 BUILD 13:3x: U-223 Net + U-212 L30 + U-188 (MERGED=6)
- U-223 Net đạt (chip, PreLevel, Sky) — L20/L28 0 OOPS, tiêu 1 Net; không Net vẫn OOPS (chỉ ghi số). Hồi quy L9/L14 khớp.
- U-212: P `weak-tip` trượt cổng `30:S:P` (WRONGSIDE 2/3, vỡ vụn, chân văng −x) → `stiff-tip` 3/3 OK; mù 30 TNT 16/30 → 32 TNT 21/30 (moi 10, thuong 2, gioi 9). `thuong` thua y như trước U-212 (OOPS đợt 2 sau xoay).
- Bench Net dùng bản /tmp của `ball.cs` (thêm trường job thứ 4 `net`); chưa đưa vào repo.

## 2026-12-23 PREP (163): U-224 Sky Strike theo vật liệu (màn bê tông)
- Đầu lượt: STATE `commit_awaiting_verdict: 2f6cab06` (build U-223 + U-212) → KHÔNG gộp; wt không có commit ngoài ws-unity. Report FAIL mới nhất (U-223, test-1240) đã sửa ở PREP 162 và đang chờ chấm. Việc ready đầu tiên làm được không cần Unity: U-224 (U-99b/c gộp với L31–36, U-184 sau U-186, U-188 đã đạt, U-216 còn bảng T cần Unity, U-222 cần kiểm save thật).
- **Đổi (`Game.cs` `Sky`, `Sim.cs` `HardestNear` mới, không đổi giá/Fx):**
  - roof = đỉnh cột đích, bỏ `keep`/`prop` (audit: L33 keep chiếm roof).
  - `HardestNear(top, top − 7.5s, 1.4)` = hp gốc (`d.hp`) lớn nhất của khối phá được (không thép/keep/prop) trong lõi cú cũ. **> 780** (lõi bê tông `g7uPtCore` 1040, L21–30/L37–38) → dmg = 1.1 × hp (1144), lõi `rc` = 1.5 × nửa bề ngang khối mái (kẹp 1.4–3.6 m), `R = rc + 1.8`, sâu = max(7.5s, 0.3 × cao toà `bid` của khối bấm). **≤ 780** → giữ đúng số web (780 / 1.4 / 3.2 / 7.5s): L1–20, L31–36, L39 không đổi.
  - `Game.lastSkyKills/Dmg/Depth/Rc` cho bench. Phạt thép 0.45 (`clang`) giữ nguyên (mái thép chỉ ở L32/L34/L39, khối mềm).
- Ước tĩnh (không vật lý, `unity/tools/bench/u224-static.py 0.3 1.5 1.1`, bấm đỉnh khối cao nhất): cũ 0 % mọi màn bê tông → mới L21 15.8, L24 6.7 (bấm tốt nhất 15.0), L28 36.3, L30 6.7 (tốt nhất 10.1), L37 26.8, L38 28.4, L25–29 24–47 %. Chưa tính phần trên sập/Loosen/Drive.
### Kế hoạch kiểm (lượt build)
1. Compile + Console 0 lỗi (C# 6; `HardestNear` dùng `MatK`/`NearestPoint`/`NearestOnSeg` private static cùng lớp).
2. Bench `unity/tools/bench/u224.cs` (execute_code, Edit mode, như u161): L21/24/28/30/37/38 × {top, plan} + đối chứng L20/L31/L35 top. Ghi kills/dmg/depth/rc, % sau 1.5 s và khi yên, keep %, OOPS. Kết quả `/tmp/cbm/u224.txt`, ảnh `/tmp/cbm/u224/` → chép vào `mac-shots/u224/`.
3. Đích (QUEUE): 1 Strike trên L21/L24/L28/L37 ≥ 15 % (ít nhất 1 trong 2 điểm nhắm), 0 OOPS do Strike. L20/L31/L35 phải y như trước (lastSkyDmg 780, rc 1.4).
   - Thiếu (L24/L30 rộng 3×3): tăng sâu 0.3 → 0.35 hoặc trần rc 3.6 → 4.2, đo lại; **không** đụng giá.
   - Thừa (> 45 % hay thắng thẳng màn 1 cú) hoặc OOPS: hạ 0.3 → 0.25.
4. GIF/ảnh trước/sau L24 + L37 cho QUEUE. Không cần chơi mù (không đổi màn); Sky mở Lv.31 nên L21–30 chỉ khi chơi lại.
5. `python3 -I unity/tools/m6gate.py` exit 0.
- Handoff Gemini: Sky trên bê tông giờ phá cột rộng ~3.5 m sâu ~17–20 m; VFX `EmitSkyImpactVfx` vẫn ở đỉnh (việc art Đề xuất 3 của audit, nếu muốn cột bụi theo chiều sâu).

## 2026-12-23 PREP (164): U-222 Starter chồng sau thẻ thua/OOPS
- Đầu lượt: STATE `commit_awaiting_verdict: 18a68462` (U-224) → KHÔNG gộp ws-unity; gộp `cg-good-20261223-132935-27824-25902` (35 commit, xung đột chỉ notes-claude.md, giữ cả hai phần). U-224 đang chờ chấm, không FAIL mới. Việc ready kế: U-99b/c gộp với L31–36, U-184 sau U-186 (chưa chấm), U-188 cần Unity, U-211 sau U-210 (parked), U-216 cần Unity → **U-222**.
- **Điều tra (đọc code):** `offerModal`, `areaDone` ("AREA N COMPLETE!"), `dailyModal` nằm trên `UI.root`, không dưới `home`; `Screens.HideAll()` (gọi từ `App.PlayRun`, ShowMap, ShowShop, ShowHome) chỉ đóng `chestModal` + ẩn 4 màn → thẻ chào ở lại suốt màn chơi. Luồng thật: `ShowOfferModal` chỉ gọi từ Home (CheckHomeOffer sau GoHome/App.Start, chip Home), có blocker toàn màn → người chơi không bấm Play được khi thẻ đang mở ⇒ luồng thật **không** ra ảnh này; ảnh 06/07 là do bộ chấm (`test-20261223-0352` §18 tự ghi: save tạm `starter=false`, không đóng `offerModal` như uxtour). Vẫn chặn cho chắc: thẻ chào không được sống qua chuyển màn.
- **Đổi (`Screens.cs` `HideAll`):** đóng `offerModal` (+ xoá timer offerModal*), `areaDone`, `dailyModal` như bấm ✕. Gói vẫn ở chip Home / Shop; không đổi thời điểm/điều kiện chào (U-220h). `AreaCompleteThenOffer` tự `yield break` khi `ov` bị huỷ.
### Kế hoạch kiểm (lượt build)
1. Compile + Console 0 lỗi.
2. Save thật vừa thắng L9 (starter chưa hiện): GoHome → Starter tự mở → ✕ → Play L10 → thua: thẻ thua sạch. Lặp lại kiểu bộ chấm: để Starter mở, gọi `App.I.PlayLevel(13)` từ execute_code → `UI.root.Find("offerModal") == null` sau 1 khung, thẻ thua/OOPS L14/L15 không còn ruy băng Starter phía sau (chụp như `mac-shots/a7a87218/06,07`).
3. Thắng L10 (Area 1 Boss) có gói theo giờ: "AREA 1 COMPLETE!" 1.2 s rồi gói mở (không đổi); chip Home + Shop còn gói; Daily gift mở/✕/claim vẫn như cũ.
4. uxtour chạy lại 0 lỗi (nó `drop("offerModal")` sẵn, không cần sửa).

## 2026-12-23 PREP (164b): U-225 "AREA N COMPLETE!" tách khỏi gói + pill Area kẹp màn cuối
- **Đổi:**
  - `Game.Win`: thắng lần đầu L10/20/30/40 (`(idx+1) % 10 == 0`, `firstWin`) → `Screens.I.areaPending = (idx+1)/10`.
  - `Screens.CheckHomeOffer`: `!afterLoss && areaPending > 0` → `AreaCompleteThen(area, pick)` (đổi tên từ `AreaCompleteThenOffer`) rồi `ShowHomePick(pick)` (gói Timed/Piggy hoặc quà ngày, như cũ; không có gì thì chỉ ăn mừng). `areaPending` xoá sau khi dùng và trong `App.PlayRun` (Win > Next đi thẳng L11: không hiện muộn ở lần về Home sau). Không lưu save (mở lại app không hiện lại). `OfferTiming` không đổi.
  - Dòng phụ: màn cuối của build (area*10 ≥ levels.Count) → "More levels soon" thay "Area N+1 is open".
  - Pill Home: `pillLv = min(Save.D.level, levels.Count − 1)` → hết 39 màn hiện "Area 4 · 9/10" (L39) thay "10/10". Nhãn nút Play / CTA Map "Level 40" chưa đụng (thuộc U-226, chờ Khai).
### Kế hoạch kiểm (lượt build)
1. Compile 0 lỗi (C# 6).
2. Save level 9, `starter` đã hiện (không có gói nào chờ): thắng L10 → Home: "AREA 1 COMPLETE!" 1.2 s (bấm tắt được), sau đó không thẻ nào; pill "Area 2 · 1/10". Lặp với save mới tinh (Starter chưa hiện): ăn mừng rồi Starter (giữ U-173(2)).
3. Thắng L20 (Builder Offer) / L30 (Master): ăn mừng rồi gói, như trước. Thắng L10 rồi Next → L11 → Home: KHÔNG ăn mừng. Thua về Home: không ăn mừng. Chơi lại L10 đã qua → Home: không ăn mừng.
4. Save level 39 (đủ 39 màn): pill "Area 4 · 9/10"; nếu có L40 trong build thì thắng L40 → "AREA 4 COMPLETE!" + "More levels soon".
5. Kết hợp U-222: trong lúc ăn mừng không vào màn được (blocker); `HideAll` huỷ `areaDone` → coroutine dừng, không mở gói đè lên màn.

## 2026-12-23 PREP (165): U-198 gói xu lớn
- Đầu lượt: STATE `commit_awaiting_verdict: none`, gộp `cg-good-20261223-141646-27824-5074` (xung đột chỉ notes-claude.md, giữ phần PREP 164/164b). Việc ready kế sau U-222/U-225 (đã PREP): U-99b/c (gộp L31–36), U-184 sau U-186, U-188/U-216 cần Unity, U-211 sau U-210 (parked), U-217 sau U-216 → **U-198**.
- Code cũ đã có $49.99/40,000 và $99.99/100,000 từ U-82, nên "thêm 3 gói lớn $29.99/$54.99/$99.99" = thêm 2 bậc, bỏ $49.99 (sát $54.99).
- **Đổi:**
  - `Economy.cs` `Iap.Coins` (7, theo giá tăng dần): coins_1..4 như cũ; `coins_5` Super $29.99 / 24,000; `coins_6` Giant $54.99 / 48,000; `coins_7` Mega $99.99 / 100,000. Xu/$ 503 → 561 → 621 → 700 → 800 → 873 → 1000.
  - `Screens.StoreSku`: coins_5 → `.coins.24000`, coins_6 → `.coins.48000`, coins_7 → `.coins.100000` (SKU $99.99 không đổi).
  - Shop lưới gói xu: viền vàng + "Best Value" = gói cuối (`Iap.Coins.Length - 1`, trước đây cứng `idx == 5`); hàng cuối 1 thẻ thêm ô trống `coinPad` để thẻ giữ nửa bề rộng.
  - `Editor/IapCatalogExporter.cs`: 2 SkuSpec mới khớp Economy (tier 30 / 51). `tools/bench/iap.cs`: số mong đợi coins_5 c24700, coins_6 c48700, coins_7 c100700.
  - NEEDS_REVIEW: Product ID mới cho Lead/Khai.
### Kế hoạch kiểm (lượt build)
1. Compile 0 lỗi (C# 6).
2. Shop (Sandbox): mục Coin Packs 4 hàng: 1,000 $1.99 | 2,800 $4.99 / 6,200 $9.99 | 14,000 $19.99 / 24,000 $29.99 | 48,000 $54.99 / **100,000 $99.99 thẻ vàng + Best Value**, thẻ cuối nửa bề rộng, bên phải trống. Giá vừa nút (`FitPrice`), không tràn. Chụp 1320×2868.
3. Mua giả $54.99 → +48,000 xu, toast đúng. Coin shortage (thiếu > 48,000) gợi ý gói $99.99; thiếu 20,000 gợi ý $29.99.
4. Bench `unity/tools/bench/iap.cs` (execute_code) → "OK n", 0 FAIL (số sản phẩm 17).
5. Menu CityBlast/Export Unity IAP Catalog (U-102) → 0 lỗi "Economy.Iap mismatch".

## 2026-12-23 PREP (166): U-157(1) đo trước "+3 TNT khi còn thiếu nhiều" (bench, không đổi game)
- Đầu lượt: STATE `commit_awaiting_verdict: d8a768e7` (build U-198) → KHÔNG gộp ws-unity; `last_good_tag` `cg-good-20261223-141646-27824-5074` đã có trong wt. Không có report FAIL mới cho việc của Claude (FAIL `a66bb391` là Claude chấm việc Gemini).
- Chọn việc: U-200 bước kế là L40 Twin Stage = cần U-99c (sàn chuyển tầng, PhysX) thử trên Unity trước, L41 đứng sau L40 → không làm được ở PREP; U-217/U-218 xếp sau U-216 (còn bảng T L1–36 cần Unity); U-197 sau U-184 (sau U-186 chưa chấm); U-211(2) sau U-210 (hoãn) → **U-157 (1)**: "đo trước bằng bot mức 40/60/78 % thêm 3 TNT thì thắng bao nhiêu, rồi chọn (a)/(b)". Chưa chọn (a)/(b): cần số Unity rồi Khai/Lead chọn.
- **Đổi (`a897e328`, chỉ `Editor/BotBench.cs`, không đổi game):** `BotBench.rescueTnt` (0 = tắt; −1 = `Economy.RescueTnt`, +3 từ L3). Trong `BlindRun`: hết TNT hoặc hết đợt mà không OOPS (đúng `Game.Lose canRescue`) → 1 lần Play On như `Game.DoRescue`: stock += 3, wave++, chơi tiếp; log thêm token `+3`. `r.rescAt` = % lúc thua; `r.used`/`r.B` tính cả 3 quả thêm. `bots-runs.csv` GhiChu thêm `resc <%> -> <% cuối> W|L`; `bots-blind.csv` KQ token thêm `r`; summary thêm dòng `rescue <50 a/b 50-70 c/d 70-85 e/f (no rescue: n)` mỗi vai. `Stop()` reset; `Start` giữ biến thể như tntOverride.
### Kế hoạch kiểm (lượt build)
1. Compile 0 lỗi (C# 6; biến mới `extra`, `add`, `rr/rSb/rLo/rHi/rNm/rBin/k` không trùng tên trong phạm vi).
2. Hồi quy: `BotBench.StartBlind("9", 2, "u157-off")` không đặt rescueTnt → KQ không có `r`, GhiChu không có `resc` (y như trước).
3. Đo (Play, `EditorApplication.isPaused` được): `CityBlast.Bench.BotBench.rescueTnt = -1; return CityBlast.Bench.BotBench.StartBlind("8,14,18,20,24,26,28,30,38", 10, "u157-resc");` rồi `Tick(20)` tới DONE. Build tag `u157-resc` để tách khỏi số mù chuẩn trong bots-blind.csv. Nhiều màn thắng ngay (Nghỉ) thì ít lượt được cứu → thêm màn Khó/Boss nếu nhóm nào < 5 lượt.
4. Report: bảng theo nhóm % lúc thua (<50 ≈ mức 40, 50–70 ≈ 60, 70–85 ≈ 78) → tỉ lệ thắng sau +3, tách moi/thuong/gioi; ví dụ vài dòng `resc`. Đề xuất (a) cho nhiều TNT hơn khi thiếu nhiều, hay (b) thiếu > ~25 % thì TRY AGAIN là nút chính, không hiện gói tiền thật — **để Khai/Lead chọn**, không sửa Overlays/Game trong lượt này.

## 2026-12-23 PREP (167): U-228 chặn phát hành iOS (logic) — `2d0cbfbe`, chưa compile
- Đầu lượt: STATE `commit_awaiting_verdict: none` → gộp `cg-good-20261223-150128-27824-4184` sạch. U-157(1) (`a897e328`/`1c9d1d6c`) vẫn chờ lượt build (chưa vào ws-unity). Việc chọn: **U-228** (M7, ưu tiên 1).
- **Phát hiện chính:** repo KHÔNG có `com.unity.purchasing` (Packages/manifest.json) → `UNITY_PURCHASING` không định nghĩa → bản Release: `Store.Live = false`, `Sandbox = false` (không `CB_TEST_STORE`, `scriptingDefineSymbols: {}`). Trước sửa: Shop vẫn vẽ mọi gói IAP với giá "—", bấm thì "Store unavailable", chân Shop "Store not connected", Remove Ads/Starter vẫn hiện. Quảng cáo: `Services.Ads = StubAds` → `RewardedAvailable() = false` → nút ▶ (x2, Free +TNT, ▶+1 chip, booster miễn phí) ĐÃ ẩn sẵn, interstitial mock không chạy (`AllowMockAds = Sandbox`). Thẻ thua không có gì để cứu thì tự sang bước 2 (Try Again); Get More có X + "Not Now".
- **Đổi (`Store.cs`, `Screens.cs`, `Overlays.cs`, `Game.cs`, `tools/bench/iap.cs`):**
  - `Store.Sellable(id)`: Live → store có giá (`PriceLabel` khác rỗng; SKU thiếu/bị từ chối trên ASC thì ẩn); không Live → `Sandbox`. `Store.AdsToRemove` (SDK quảng cáo thật hoặc mock), `NoAdsForSale` (= chưa mua && AdsToRemove && Sellable), `CanRestore` (Live || Sandbox), `SellableOnly(ids)`.
  - Shop: thẻ offer theo giờ, Remove Ads (trừ khi đã sở hữu), Piggy, Bundle IAP (`BuildIapBundleRow`), Coin Packs (lọc theo Sellable, không còn gói nào thì bỏ cả tiêu đề) — chỉ vẽ khi bán được. Booster Bundle bằng xu + Booster xu + Daily Gift giữ nguyên. Chân Shop: chỉ khi `CanRestore`; dòng "Sandbox Mock IAP" chỉ khi Sandbox && !Live; bỏ "Store connected"/"Store not connected".
  - Home: chip Starter/Builder/Master + `ShowOfferModal` chặn khi không Sellable; ô No Ads chỉ khi `NoAdsForSale`. Mock interstitial: nút REMOVE ADS chỉ khi `NoAdsForSale`.
  - Thẻ thua: gói cứu lọc `SellableOnly` (cả ở `Game.Lose` và `Overlays.Lose`); "+" ở ví thẻ thua chỉ khi gói xu nhỏ nhất bán được. Get More: thẻ gói xu chỉ khi Sellable.
  - Settings: thêm nút "Restore Purchases" (giữa vạch chia và Reset Progress) khi `CanRestore`.
  - Không đổi giá, luật, nhịp offer (OfferTiming không đụng).
- **Ngoài vùng Claude / cần Lead–Khai (ghi vào report lượt build):**
  - (3) Muốn BÁN thật trên bản phát hành: phải thêm `com.unity.purchasing` 4.x (Packages/ — cấm agent) + sản phẩm trên App Store Connect. Không thêm thì bản phát hành = không IAP, không quảng cáo (luồng vẫn chơi được: chỉ xu trong game).
  - (4) Tên app/version/build: `/Users/khaile/cb-tf/.../Editor/TFBuild.cs` đặt `productName = "City Blast!"`, `bundleVersion = "1.0.0"`; build number qua `TF_BUILD` → lần tới ≥ **104**. Repo vẫn `productName: CityBlastU` (ProjectSettings, cấm agent) — chỉ ảnh hưởng nếu build không qua TFBuild.
  - Privacy Policy trong Settings: cần URL từ Khai (chưa làm, không tự bịa link).
  - (5) Khởi động lại giữa mua: đã có `Store.Deliver` theo txn + `waitingAt` (U-129a/U-147), bench iap mục killed/late/twice phủ; bản không store thì không có mua.
### Kế hoạch kiểm (lượt build, Unity MCP)
1. Compile 0 lỗi, Console 0 lỗi.
2. Bench `unity/tools/bench/iap.cs` (execute_code, Play, ở Home) → "OK n", 0 FAIL, save same: True. Mục mới: `release shop at level 11` = `iap 0 $LL …`, `release flags` = `sell False noads False restore False rescue 0`, `sandbox flags` = `sell True noads True restore True`. Bảng "shop at level 4/11" giờ chạy ở sandbox (asRelease=false) — số mong đợi cũ giữ.
3. Editor (Sandbox) không đổi: Shop đủ Starter/Remove Ads/Piggy/Bundles/7 Coin Packs + Restore + dòng Sandbox; Settings có Restore Purchases, Reset Progress không bị đẩy tràn panel (1320×2868). Chụp.
4. Giả lập Release: execute_code `CityBlast.Store.asRelease = true;` rồi mở Shop, Settings, thua L12 với 0 xu và 900 xu, Get More (bấm booster khi thiếu xu), Home sau L15 → chụp: không thẻ giá "—", không Remove Ads, không chân Shop, không "+" ví thẻ thua, thẻ thua có Try Again rõ (0 xu) / Play On 900 (900 xu), nút canh giữa; Get More còn X + Not Now. Xong trả `asRelease = false`.
5. L1–5 không đụng (không chơi lại).

## 2026-12-23 PREP (168): U-228(6) lỗi logic U-227 C4/C7/C8 — `75ffdf29`, chưa compile
- Đầu lượt: STATE `commit_awaiting_verdict: 7598de07` (build U-228 + U-157(1)) → KHÔNG gộp ws-unity; gộp `cg-good-20261223-152027-27824-21923` sạch. Việc chọn: U-228 mục (6) "sửa các lỗi logic U-227 chuyển sang" (`reports/research-20261223-u227-release-qa.md` §4) — C1/C2/C3/C5(Restore)/C6 đã nằm trong `2d0cbfbe`; còn C4, C7, C8, C9.
- **Đổi (`App.cs`, `Screens.cs`):**
  - C4: `App.InLevel` (= `busy || game != null`). `Screens.CheckHomeOffer` thoát sớm (chỉ `Refresh`) khi `!HomeVisible || InLevel` — KHÔNG gọi `OfferTiming.OnHome`, nên lượt chào không bị tiêu, chờ lần về Home sau. `ShowHomePick` cũng chặn (sau "AREA N COMPLETE!"). U-222 `HideAll` vẫn đóng thẻ khi rời Home. Không đổi thời điểm/điều kiện chào.
  - C8: `App.PreWants` = false khi chưa booster nào `Unlocked` (L8 Hard: không còn thẻ 3 ô khoá).
  - C7: `Screens.PastLast` (`Save.D.level >= levels.Count`): nút Play Home "More Soon" (thay "Level 40"), CTA Map "More Soon", nút rương "More Levels Soon". Bấm vẫn như cũ (App.PlayLevel → Map + toast "More levels soon").
  - C9(a) không đổi: HUD chỉ vẽ booster `Unlocked` (bseen) — luồng thật chỉ bật ở L9/L19/L31 hoặc QuietGrants; save dựng tay có bseen mới ra ảnh. C9(b) thua xa mời +3 TNT: chờ Khai (U-157 (a)/(b), U-220(a)). C5 Privacy Policy: cần URL của Khai. C10 kinh tế: chờ Khai.
### Kế hoạch kiểm (lượt build)
1. Compile 0 lỗi (C# 6).
2. C4: save có quà ngày chưa nhận: vào Play rồi gọi `App.I.PlayLevel(0)` ngay trong lúc studio card (execute_code trước khi Studio xong) → khi vào màn không có `dailyModal`/`offerModal` trên `UI.root`; về Home → quà ngày tự mở như cũ. Luồng thường: thua/thắng về Home vẫn mở Starter/quà ngày như trước (không đổi OfferTiming).
3. C8: save level 7 (chưa Ball): Play L8 Hard → vào thẳng màn, không PreLevel. Save level 9+ (Ball mở): L14/L20 → PreLevel như cũ (lần đầu, và từ lần 3 sau 2 thua).
4. C7: save `level = 39` (build 39 màn): Home nút "More Soon" vừa nút (1320×2868 + 1080×1920), Map CTA "More Soon" không tràn (ContentSizeFitter, nút 246), bấm → Map + toast. Pill "Area 4 · 9/10" (U-225).
5. Bench iap chạy lại → OK (không đụng Store).
- **Build 23/12 16:0x (MERGED=3): kiểm xong** C4/C7/C8 như kế hoạch (ảnh `mac-shots/u228-6/`), không sửa thêm code. Bench iap bỏ (không đụng Store). Booster key Ball là `wreck` (không phải `ball`).

## 2026-12-23 PREP (169): U-228 UX vòng 13 — TNT chưa nổ (L14) + Continue thiếu xu — `f5327223`, chưa compile
- Đầu lượt: STATE `commit_awaiting_verdict: bc772093` (U-228(6)) → KHÔNG gộp ws-unity; gộp `cg-good-20261223-153544-27824-15781` sạch. Mục mới U-228 từ `36ec9bca` (UX vòng 13, chỉ có ở ws-unity, đọc bằng git show).
- **TNT chưa nổ khi BLAST xám (`uxtour/09-exploding.jpg`, L14):** đọc code, KHÔNG có đường bỏ sót. `Blast` đưa mọi TNT chưa nổ vào một `Volley`; `Volley.Step` bắn mỗi quả đúng 1 lần (`done[]`, `left`), tự hẹn lại qua `sim.Later` tới khi `left == 0`. Win/Lose chỉ gọi từ `WaveEnd` / `PlanLive`, cả hai chặn khi `Volleying`; `HideOrphanCharges` chỉ ẩn ở Done (sau loạt). L14 có 20 TNT → Volley A: 0.12, 0.12 rồi ×0.72 tới sàn 0.045 ≈ 1.1 s cả loạt; ảnh chụp 0.55 s sau Boom (uxtour.cs:65) nên ~12 quả còn chờ lượt = đúng nhịp U-126. Không sửa game.
- **Continue thiếu xu (`uxtour/15-continue-pack.jpg`):** bước 1 khi không đủ 900 xu, không quảng cáo, chỉ có gói → ô cứu trống 24 pt, thoát chỉ bằng X đỏ. Đổi (`Overlays.Lose`, nhánh `else` của `refreshRescueSlot`): ô 44 pt có nút chữ "No Thanks" (kiểu "Not Now" của Get More, 200×44, nền trong suốt) làm đúng việc của X (bước 2 Try Again, `onDecline`). Bản Release (không gói bán được) vẫn tự sang bước 2 như `2d0cbfbe`.
### Kế hoạch kiểm (lượt build)
1. Compile 0 lỗi (C# 6; `noBtn` dùng biến cục bộ `inStep2/step2PlayOn/lastWalletCoins/onDecline/refreshRescueSlot` có sẵn trong `Lose`).
2. Bench `unity/tools/bench/tntleft.cs` (execute_code, Play): L14 save có 20 TNT, đặt hết (như uxtour `place(99, true)`), `Blast` → gọi lúc 0.5 s: `volley True waiting > 0 | in volley (normal)`; gọi lại khi phase Settle/Plan/Done: `left after volley 0 OK` (unfired 0). Lặp 1 lần L20 (TNT + Ball cướp khối có TNT: `LostCharges`).
3. Thua L12 với 0 xu ở Sandbox (gói cứu bán được): bước 1 có gói dưới thẻ + "No Thanks" giữa thẻ (không chồng lên gói, không tràn) ở 1320×2868 và 1080×1920; bấm → bước 2 Try Again, 1 tiếng tap. 900 xu: vẫn nút Play On như cũ (không có No Thanks). Chụp `mac-shots/u228-13/`.
4. Bench iap chạy lại → OK (không đụng Store). Không chơi L1–5.

## 2026-12-23 PREP (170): không có việc mới làm được ngoài Unity
- Đầu lượt: STATE `commit_awaiting_verdict: none` → gộp `cg-good-20261223-155433-27824-17674` (U-228(6) PASS, `test-20261223-1601`); xung đột chỉ notes-claude.md, giữ cả hai phần (dòng "Build 23/12 16:0x" về PREP 168, PREP 169 sau đó) → `e2df394a`.
- wt còn 2 commit chưa vào ws-unity: `f5327223` + `5df96793` (U-228 UX vòng 13: No Thanks thẻ Continue + bench `tntleft.cs`) — kế hoạch kiểm ở PREP 169, giữ nguyên.
- Rà QUEUE việc Claude: U-228 các mục (1)–(7) đã PREP/kiểm xong (chỉ còn vòng 13 chờ build); U-222/U-225 đã làm (`940c1c06`/`7dff298e`, dòng QUEUE chưa cập nhật); U-184/U-197 sau U-186 (chưa chấm) và Khai đang khoá L1–36; U-188/U-216 bảng T cần Unity; U-200 L40 cần thử U-99c trên Unity; U-211(2) sau U-210 (hoãn); U-217/U-218 sau U-216; U-99b/c gộp L31–36 (khoá); U-220/U-226/U-161b/U-221 proposed chờ Khai/Lead. → Dừng PREP.
- Lượt build kế: kiểm PREP 169 (U-228 vòng 13), rồi U-216 bảng T L1–36 nếu còn giờ.

## 2026-12-23 PREP (171): không có việc mới làm được ngoài Unity
- Đầu lượt: STATE `commit_awaiting_verdict: 8fdc4136` (build U-228 vòng 13 + U-227 Gemini) → KHÔNG gộp ws-unity; gộp `cg-good-20261223-162712-27824-9489` sạch → `955c2e83`. wt không còn commit ngoài ws-unity.
- QUEUE từ PREP 170 chỉ đổi dòng U-227/U-228 (awaiting test). Rà lại việc Claude như PREP 170: không có việc ready làm được không cần Unity; M7 đóng băng tính năng (U-217/U-218 là khung mới, để sau phát hành). → Dừng PREP.
- Lượt build kế: kiểm U-227 theo handoff §3 (Goal 85 %, chữ khen theo %, nút xu xanh dương, Piggy "Min 1,500", bench iap), rồi U-216 bảng T L1–36 nếu còn giờ.

## 2026-12-23 PREP (172): không có việc mới làm được ngoài Unity
- Đầu lượt: STATE `commit_awaiting_verdict: none` → gộp `cg-good-20261223-164111-27824-4306` sạch (U-228 vòng 13 PASS, `test-20261223-1645`) → `6dede2c7`. wt không còn commit ngoài ws-unity.
- QUEUE từ PREP 171 chỉ đổi dòng U-228 (awaiting test, build 16:4x). Rà lại việc Claude như PREP 170/171: không có việc ready làm được mà không cần Unity; M7 đang đóng băng tính năng. → Dừng PREP.
- Lượt build kế: kiểm U-227 theo handoff của Gemini nếu còn chờ, rồi U-216 bảng T L1–36 nếu còn giờ.

## 2026-12-23 PREP (173): không có việc mới làm được ngoài Unity
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261223-164111-27824-4306` — đã gộp ở PREP 172, không có tag mới. wt không còn commit ngoài ws-unity.
- QUEUE trên ws-unity từ PREP 172 chỉ đổi dòng U-216 (build 17:0x bảng T L1–36, chỉ đo, `reports/build-20261223-1702-u216-t.md`; phần (2)/(3) còn lại cần Unity và chờ Khai xem NEEDS_REVIEW). U-217/U-218 là khung mới, M7 đóng băng tính năng → để sau phát hành. Việc khác như PREP 170–172. → Dừng PREP.
- Lượt build kế: kiểm U-227 theo handoff của Gemini nếu còn chờ; U-216 phần (2) chỉ khi Khai đã trả lời NEEDS_REVIEW.

## 2026-12-23 PREP (174): không có việc mới làm được ngoài Unity
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261223-164111-27824-4306` (đã gộp ở PREP 172). Không có tag mới, wt không có commit ngoài ws-unity.
- QUEUE trên ws-unity không đổi so với PREP 173 (chỉ dòng U-216 built 17:0x, đã ghi). Việc Claude ready còn lại đều cần Unity, đang chờ việc trước, chờ Khai (NEEDS_REVIEW U-216), hoặc là khung mới (U-217/U-218, M7 đóng băng tính năng). → Dừng PREP.
- Lượt build kế: như PREP 173 (U-227 theo handoff Gemini nếu còn chờ; U-216 phần (2) chỉ khi Khai đã trả lời NEEDS_REVIEW).

## 2026-12-23 PREP (175): không có tag mới, không có việc làm được ngoài Unity
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261223-164111-27824-4306` (`git merge` → Already up to date). wt không có commit ngoài ws-unity.
- QUEUE/handoff trên ws-unity không đổi so với PREP 174 (U-216 built 17:0x bảng T, chỉ đo; NEEDS_REVIEW chờ Khai). → Dừng PREP.
- Lượt build kế: như PREP 173–174.

## 2026-12-23 PREP (176): không có tag mới; U-216 phần (2)/(3) thật ra đã có (m6gate.py)
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261223-164111-27824-4306` (đã có trong wt). ws-unity từ PREP 175 chỉ thêm nhật ký lượt (idle). wt không có commit ngoài ws-unity.
- Dòng QUEUE U-216 ghi "phần (2) màn/(3) chữ chưa làm" là **cũ**: `unity/tools/m6gate.py` đã làm cả hai (cột trần U-211 + cửa sổ 5 màn, rời/treo, lệch bố cục; toast/ftip > 6 từ) và tester chạy nó từ `test-20261223-0236`. Chạy lại ở PREP: exit 0, chặn: không có. Hiện trạng L1–36 (không chặn vì khoá): cửa sổ cột trần vi phạm L21–29 + L32 (toà chính trên 4–8 chân trần ở L21/22/23/25/26/27/28/29/32); lệch > 0.7 ở L1 (0.73), L24 (0.75); 33 ftip > 6 từ; 5 toast > 6 từ (Screens.cs:2258, Store.cs:171/190/197/279).
- → Lượt build kế: cập nhật dòng QUEUE U-216 thành "(1) bảng S/T xong, (2)/(3) = m6gate.py đã chạy trong test; chỉ còn chờ Khai (NEEDS_REVIEW U-210, U-213 chuẩn chữ)"; dán bảng m6gate L1–36 vào report nếu Lead cần. Không có code mới để compile.

## 2026-12-23 PREP (177): không có tag mới, không có việc làm được ngoài Unity
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261223-164111-27824-4306` (đã có trong wt). wt không có commit ngoài ws-unity.
- ws-unity từ PREP 176 chỉ thêm `112324e9` (dòng QUEUE U-216 đã sửa theo PREP 176: chỉ chờ Khai) + nhật ký lượt. Việc Claude còn lại như PREP 170–176 (cần Unity / chờ Khai / khung mới M7 đóng băng). → Dừng PREP.
- Lượt build kế: không có code mới để compile; chờ Khai trả lời NEEDS_REVIEW (U-210, U-213).

## 2026-12-29 PREP (178): U-229 IAP thật iOS 1.0 — phần làm được ngoài Unity
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20261223-164111-27824-4306` (Already up to date). ws-unity có thêm `37ed2599` (Khai: cài `com.unity.purchasing` 4.15.1, define `UNITY_PURCHASING`, `App.cs` `#if UNITY_PURCHASING && !UNITY_EDITOR`) + `07a77122` (dòng QUEUE U-229) — chưa nằm trong tag nên KHÔNG gộp; relay gộp khi tới lượt.
- Commit `f641ab14`:
  - `Services.cs` `UnityIapProvider.Purchase`: sản phẩm `WithID` null / `!availableToPurchase` → Fail "This item is currently unavailable." ngay, không mở sheet; `ProcessPurchase`: deliver false → log `unity_iap_kept_open`, vẫn trả `Pending` (giao lại lần mở sau); checkout vẫn Ok → Store.Buy hiện "Payment received. Your items are on the way." + MarkWaiting, không "thanks". Comment phiên bản 4.15.
  - `Store.cs`: `NotSoldLive(id)` = `no_ads` / `fail_offer`; `Sellable` khi Live luôn false cho 2 gói này (dù ASC có trả giá). Sandbox Editor không đổi.
  - `Screens.cs` Settings: hằng `PrivacyPolicyUrl` / `SupportUrl` = "" (Khai gửi sau); có URL thì hiện pill "Privacy Policy"/"Support" (2 nút 114×40 cạnh nhau, 1 nút 236×40) dưới "Reset Progress", `Application.OpenURL`. Trống = không vẽ gì (Settings y như cũ).
  - `MockIAP.unlisted` (HashSet sku không có giá) + bench `iap.cs` thêm 1 check "live 1.0 sellable" → mong `OK 371`.
- Rà API (không có package ở wt để đọc, cần xác nhận khi compile): `IDetailedStoreListener`, `PurchaseFailureDescription(string, reason, string)`, `IAppleExtensions.RestoreTransactions(Action<bool,string>)`, `RegisterPurchaseDeferredListener` đều có trong 4.x tới 4.15. KHÔNG thêm `UnityServices.InitializeAsync` (4.x chỉ cảnh báo khi chưa init UGS; thêm vào có thể treo init nếu project chưa link) — nếu log iPhone báo lỗi thật (không chỉ warning) thì thêm sau.
- Kế hoạch kiểm lượt build (sau khi relay gộp, có `37ed2599`):
  1. Compile Editor sạch (0 lỗi/cảnh báo mới). Đổi Build Target iOS **chỉ để compile-check** nếu được (code `UnityIapProvider` chỉ compile khi `UNITY_PURCHASING && !UNITY_EDITOR` ở App.cs, nhưng class trong Services.cs compile cả Editor vì define có ở Standalone) → xem Console có lỗi API 4.15 không.
  2. `tools/bench/iap.cs` → `OK 371`, save same True.
  3. Settings: không có nút Privacy/Support (URL trống); thử tạm đặt URL (không commit) xem 2 nút canh đúng, ≥ 44 pt vùng bấm, rồi trả "".
  4. Mục (5) ảnh nộp Apple `mac-shots/u229-iap/` 1320×2868: dùng Editor sandbox (`Store.asRelease=false`), nhưng footer "Sandbox Mock IAP" phải ẩn khi chụp — xem `Screens.cs:2423` (status line chỉ Editor/TEST) → chụp với cờ ẩn dòng chân hoặc cắt ảnh trên dòng đó; tên file theo product ID (`hitmaker.puzzlecity.cityblast.coins.1000.png`, …), 15 gói (không noads/failoffer).
  5. Report liệt kê (1)–(5) ĐẠT/không; ghi thiếu URL Privacy/Support cho Khai (Apple bắt buộc Privacy Policy URL trên ASC).

## 2026-12-29 PREP (179): đang chờ chấm, không merge, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: b149958d` (build U-229 17:10) → theo luật KHÔNG gộp ws-unity/tag vào wt. `last_good_tag` vẫn `cg-good-20261223-164111-27824-4306`. wt không có commit ngoài ws-unity (2 commit PREP 178 đã gộp ở `25d3f2d8`).
- U-229 đã build, chờ Gemini chấm + chờ URL Privacy/Support của Khai. U-99b/U-99c (L31–36) vướng M7 đóng băng; các việc Claude khác cần Unity hoặc chờ Khai. → Dừng PREP.
- Lượt build kế: nếu U-229 FAIL thì sửa theo report; PASS thì chỉ cập nhật QUEUE. Không có code mới để compile.

## 2026-12-29 PREP (180): U-229 PASS, đã gộp tag, không có việc mới ngoài Unity
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-170520-1292-10684` (PASS `b149958d`, `test-20261229-1710.md`) → đã `git merge` tag vào wt (`cef05cd7`, không xung đột).
- U-229: (1)–(5) đạt theo bên chấm; còn chờ Khai URL Privacy/Support (hằng `PrivacyPolicyUrl`/`SupportUrl` trong `Screens.cs`) + `buildNumber` > 103 (ProjectSettings, ngoài vùng Claude; đã ở NEEDS_REVIEW). U-230 (phần nhìn Gemini, proposed — cần Khai) xong thì chạy lại `tools/bench/u229shots.cs` để cập nhật 15 ảnh.
- Việc Claude khác: cần Unity, chờ Khai, hoặc vướng M7 đóng băng tính năng (U-217/U-218 khung mới; U-222/U-225 là sửa UX nhưng cần đo trong Unity). → Dừng PREP.
- Lượt build kế: cập nhật dòng QUEUE U-229 → "done (PASS `cg-good-20261229-170520-1292-10684`), còn chờ URL Khai". Không có code mới để compile.

## 2026-12-29 PREP (181): đang chờ chấm, không merge, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: f6f8ecc4` (U-229 gắn URL Privacy/Support, build 18:1x) → theo luật KHÔNG gộp ws-unity/tag vào wt. `last_good_tag: cg-good-20261229-174037-1292-17076` (U-230 Gemini) chưa có trong wt, relay sẽ gộp.
- Việc Claude ready (U-222, U-225) cần đo trong Unity + M7 đóng băng; còn lại chờ Khai/awaiting test. → Dừng PREP.
- Lượt build kế: U-229 FAIL thì sửa theo report; PASS thì cập nhật dòng QUEUE U-229 (còn `buildNumber` > 103 ở NEEDS_REVIEW). Không có code mới để compile.

## 2026-12-29 PREP (182): U-229 URL PASS, đã gộp tag, không có việc mới ngoài Unity
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-181243-1292-24809` (PASS `f6f8ecc4`, `test-20261229-1815.md`: iap `OK 372`, Settings đủ 4 nút, 0 lỗi) → đã `git merge` tag vào wt (không xung đột).
- U-229: còn `buildNumber` > 103 (ProjectSettings, ngoài vùng Claude, NEEDS_REVIEW). Việc Claude ready khác (U-222, U-225, U-184, U-197…) cần đo trong Unity hoặc vướng M7 đóng băng tính năng. → Dừng PREP.
- Lượt build kế: cập nhật dòng QUEUE U-229 → "done (PASS `cg-good-20261229-181243-1292-24809`), còn buildNumber chờ Khai". Không có code mới để compile.

## 2026-12-29 PREP (183): không đổi so với PREP 182, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-181243-1292-24809` → `git merge` tag: "Already up to date". ws-unity chỉ thêm handoff/QUEUE U-229 done (lượt build 19:0x không code mới), chưa có tag mới.
- Việc Claude ready (U-222, U-225, U-184, U-188, U-197, U-200, U-211, U-217/218, U-99b/c) vẫn cần đo trong Unity, chờ việc trước, hoặc vướng M7 đóng băng tính năng. → Dừng PREP.
- Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (184): U-233 (ready, Khai duyệt) — đã code
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-181243-1292-24809` → merge tag "Already up to date". ws-unity có `60cb04c6` Khai duyệt U-232 (gemini) + U-233 (claude) ready.
- Commit `unity: [U-233] …` (chỉ trong vùng Claude + đúng phạm vi Khai ghi; KHÔNG đụng ProjectSettings/Packages):
  1. `App.cs:74`, `Sim.cs:175`, `Game.cs:692`: `Shader.Find("CityBlast/HybridCasualToy") ?? Resources.Load<Shader>("Shaders/HybridCasualToy")` (cùng cách `Fx.FindShader`). Fallback `Toy.mat`/`Standard` giữ nguyên.
  2. `Resources/Charges/tnt.png.meta`: thêm khối `buildTarget: iOS` `overridden: 1`, `textureFormat: 50` (ASTC_6x6, ảnh 441×678 ≥ 256 px như luật pipeline U-90), `maxTextureSize: 1024`, `textureCompression: 2`, `compressionQuality: 100` — chép khuôn `UI/tx-grass.png.meta`. Không sửa `CityBlastAssetPipeline.cs` (Editor/ là vùng art); Charges/ không nằm trong postprocessor nên override sửa tay không bị ghi đè.
- Kiểm ở lượt build (Unity MCP):
  - refresh + ép compile: 0 lỗi, Console 0 Error.
  - Inspector/`TextureImporter.GetPlatformTextureSettings("iPhone")` của `Assets/Resources/Charges/tnt.png`: overridden=True, format=ASTC_6x6, max 1024. Nếu Unity ghi lại meta (thêm trường/serializedVersion) thì commit meta đó. Chạy audit pipeline (dòng log `iOS=x/total`) nếu có menu: mong 160/160.
  - Play L1: nhà/khối + lõi TNT vẫn shader `CityBlast/HybridCasualToy` (`baseMat.shader.name`), TNT đặt được, nhìn như cũ.
  - Phần còn lại của U-233 (bundleId/productName/buildNumber/launch screen) Khai ghi do script build supervisor đặt → chỉ ghi số đo vào report, không sửa.

## 2026-12-29 PREP (185): đang chờ chấm U-233, không merge, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: 9922da4d` (U-233 build, đã kiểm Unity MCP ở `84665e40`) → theo luật KHÔNG gộp ws-unity/tag vào wt. `last_good_tag: cg-good-20261229-191545-1292-28457` (U-232/U-234 Gemini) chưa có trong wt, relay sẽ gộp. 2 commit PREP 184 đã vào ws-unity (`1162a1a4`).
- Việc Claude ready khác (U-222, U-225, U-184, U-197, U-99b/c…) vẫn cần đo trong Unity hoặc vướng M7 đóng băng tính năng. → Dừng PREP.
- Lượt build kế: U-233 FAIL thì sửa theo report; PASS thì cập nhật dòng QUEUE U-233 (phần bundleId/buildNumber do script build supervisor). Không có code mới để compile.

## 2026-12-29 PREP (186): U-233 PASS, đã gộp tag, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` (PASS `9922da4d` U-233) → đã `git merge` tag vào wt (không xung đột; kèm U-232/U-234 Gemini).
- U-235 (claude) mới ở QUEUE nhưng là proposed — cần Khai (đổi luồng bán/quà) → không làm. Việc ready khác (U-222, U-225, U-184, U-188, U-197, U-200, U-211, U-217/218, U-99b/c) vẫn cần đo trong Unity, chờ việc trước, hoặc vướng M7 đóng băng tính năng. → Dừng PREP.
- Lượt build kế: cập nhật dòng QUEUE U-233 → "done (PASS `cg-good-20261229-192209-1292-27370`)"; bundleId/productName/buildNumber do script build supervisor. Không có code mới để compile.

## 2026-12-29 PREP (187): không đổi so với PREP 186, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date"). ws-unity sau tag chỉ có sổ sách loop (QUEUE U-233 done, DAILY, notes), không có việc mới.
- Việc Claude ready (U-222, U-225, U-184, U-188, U-197, U-200, U-211, U-217/218, U-99b/c) vẫn cần đo trong Unity, chờ việc trước, hoặc vướng M7 đóng băng tính năng; U-235 proposed — cần Khai. → Dừng PREP.
- Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (188): không đổi so với PREP 187, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt. ws-unity sau tag chỉ có sổ sách loop (QUEUE U-232/U-233/U-234 done, DAILY, notes).
- Việc Claude ready còn lại vẫn cần đo trong Unity / chờ việc trước / vướng M7 đóng băng; U-235 proposed — cần Khai. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (189): không đổi so với PREP 188, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date"). ws-unity sau tag chỉ có sổ sách loop (DAILY, QUEUE, notes).
- U-235 vẫn proposed — cần Khai; việc Claude ready còn lại cần đo trong Unity / chờ việc trước / vướng M7 đóng băng. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (190): không đổi so với PREP 189, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date"). ws-unity sau tag chỉ có sổ sách loop (DAILY, QUEUE U-232/233/234 done, notes-gemini).
- U-235 vẫn proposed — cần Khai; việc Claude ready còn lại cần đo trong Unity / chờ việc trước / vướng M7 đóng băng. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (191): không đổi so với PREP 190, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date"). ws-unity sau tag chỉ có sổ sách loop (QUEUE U-232/233/234 done, nhật ký lượt, idle).
- U-235 vẫn proposed — cần Khai; việc Claude ready còn lại cần đo trong Unity / chờ việc trước / vướng M7 đóng băng. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (192): không đổi so với PREP 191, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date"). ws-unity sau tag chỉ có sổ sách loop (QUEUE U-232/233/234 done, nhật ký lượt, idle).
- U-235 vẫn proposed — cần Khai; việc Claude ready còn lại cần đo trong Unity / chờ việc trước / vướng M7 đóng băng. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (193): không đổi so với PREP 192, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date").
- U-235 vẫn proposed — cần Khai; việc Claude ready còn lại (U-184 sau U-186, U-99b/c gắn L31–36, U-197 sau U-184, U-200…) cần đo trong Unity / chờ việc trước / vướng M7 đóng băng. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (194): không đổi so với PREP 193, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date"). ws-unity sau tag chỉ có sổ sách loop (QUEUE U-232/233/234 done, DAILY, notes-gemini).
- U-235 vẫn proposed — cần Khai; việc Claude ready còn lại cần đo trong Unity / chờ việc trước / vướng M7 đóng băng. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (195): không đổi so với PREP 194, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date"). ws-unity sau tag chỉ có sổ sách loop (DAILY, QUEUE, notes).
- U-235 vẫn proposed — cần Khai; việc Claude ready còn lại cần đo trong Unity / chờ việc trước / vướng M7 đóng băng. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (196): không đổi so với PREP 195, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date"). ws-unity sau tag chỉ có sổ sách loop (DAILY, QUEUE, notes).
- U-235 vẫn proposed — cần Khai; việc Claude ready còn lại cần đo trong Unity / chờ việc trước / vướng M7 đóng băng. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (197): không đổi so với PREP 196, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date"). ws-unity sau tag chỉ có sổ sách loop (DAILY, QUEUE U-232/233/234 done, notes).
- U-235 vẫn proposed — cần Khai; việc Claude ready còn lại cần đo trong Unity / chờ việc trước / vướng M7 đóng băng. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (198): không đổi so với PREP 197, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date"). ws-unity sau tag chỉ có sổ sách loop (nhật ký lượt, gemini idle); QUEUE không đổi.
- U-235 vẫn proposed — cần Khai; việc Claude ready còn lại cần đo trong Unity / chờ việc trước / vướng M7 đóng băng. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (199): không đổi so với PREP 198, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date"). ws-unity sau tag chỉ có sổ sách loop (nhật ký lượt, idle); QUEUE không đổi.
- U-222/U-225 đã làm (`940c1c06`/`7dff298e`, dòng QUEUE chưa cập nhật); U-235 proposed — cần Khai; việc Claude ready khác cần đo trong Unity / chờ việc trước / vướng M7 đóng băng. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (200): không đổi so với PREP 199, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date"). ws-unity sau tag chỉ có sổ sách loop (DAILY, QUEUE U-222/225/232/233/234 done, notes).
- U-235 vẫn proposed — cần Khai; việc Claude ready khác cần đo trong Unity / chờ việc trước / vướng M7 đóng băng. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (201): không đổi so với PREP 200, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date"). ws-unity sau tag chỉ có sổ sách loop (DAILY, QUEUE U-222/225/232/233/234 done, notes).
- U-235 vẫn proposed — cần Khai; việc Claude ready khác cần đo trong Unity / chờ việc trước / vướng M7 đóng băng. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (202): không đổi so với PREP 201, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date"). ws-unity sau PREP 201 chỉ có sổ sách loop (DAILY, QUEUE U-222/225/232/233/234 done, notes-gemini).
- U-235 vẫn proposed — cần Khai; việc Claude ready khác (U-99b/c, U-184, U-188, U-197, U-200, U-211, U-217/218) cần đo trong Unity / chờ việc trước / vướng M7 đóng băng. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (203): không đổi so với PREP 202, không có việc mới
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-192209-1292-27370` → đã có trong wt (merge "Already up to date"). ws-unity sau PREP 202 chỉ có sổ sách loop (DAILY, QUEUE, notes-gemini).
- U-235 vẫn proposed — cần Khai; việc Claude ready khác (U-99b/c, U-184, U-188, U-197, U-200, U-211, U-217/218) cần đo trong Unity / chờ việc trước / vướng M7 đóng băng. → Dừng PREP. Lượt build kế: không có code mới để compile.

## 2026-12-29 PREP (204): U-236 L40 Twin Stage — dựng web + L40.json (`722dfa27`)
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: 6c0975eb` → KHÔNG merge. wt có bản nháp L40 chưa commit (21:12–21:16, viết trước phiếu `c3bee342`, bố cục lệch phiếu) → viết lại theo phiếu `levels-gd/U40/1-GD-SPEC.md` (chỉ có trên ws-unity, đọc bằng `git show c3bee342:…`; KHÔNG thêm phiếu vào wt để tránh xung đột add/add).
- **Đổi gì:** `g7u.js` `g7uPilotis` thêm `P.xfer = { k, y, h, dk, pw, tnt, inset, uh, col, colL, frame }` (không có `xfer` thì giống hệt cũ: L21/L30 xuất lại 67/184 khối khớp từng khối). `levels.js` U40 theo phiếu §4: T (−4, −2) 12×12, tầng trệt 6 m 4 trụ góc 2.4 m tường trang trí (`gwall` shop z+/x+), đế 6–24 m = **khung cột mảnh 3×3/tầng** (`xfer.frame`, nửa rộng 0.55 < 0.6 → luật crush), tầng kỹ thuật 24–28 m **4 trụ 1.4 m lùi 1 m** (2 TNT/trụ, floor 4: `T:x+`/`T:x-` 4 i), sàn chuyển 28–31 m (hp ×4, băng đồng đua 0.5 m: decor), nửa trên 9×9 31–64 m (4 đoạn, floor 5–8). S (−4, 11) 11×6 20 m `band`. K keep6 (10, −2) loại school "the library", cao 12.4 m (phiếu ghi 9). Base T `stiff-tip pierTnt 4` (phiếu ghi 3, nhưng §7.2 muốn 3 TNT không gãy trụ: pierTnt 3 thì 3+3 z+ thắng 93.8 % một đợt). `L40.json` 109 bodies / 189 bonds / 711 decor, chưa có `.meta` (Unity tạo khi import: commit nó lúc build).
- **Lệch phiếu:** (1) bỏ lõi 2×2 ở tầng kỹ thuật (lõi đỡ sàn chuyển thì #13 không xảy ra); (2) đế là khung thay cho lõi đặc: lõi đặc thì nửa trên rơi lên đế rồi trượt +x qua K, rơi khỏi pad (50 %, phase done); khung thì nửa trên đè nát đế từng tầng (đúng "wow" phiếu §6); (3) đế pierTnt 4; (4) chưa có bản vẽ Gemini (U-237): màu tạm K21 + băng đồng `#7B5D3F`/`#C8B08E`.
- **Số web** (`check.js` exit 0): đứng yên 0 bond / 0 chết / trôi 0.013; đợt 1 (2 TNT × 4 trụ tầng kỹ thuật) 63.6 % → đợt 2 (4+4 T chân z+, 2+2 S z−) **94.6 %**, 20/32 TNT; K nguyên. Probe (`/tmp/p40/s4.js`, mất khi khởi động lại): chân x+ 3+3 = 0 % (đế lì); **x+ 4+4 = OOPS, K hỏng 81 %**; z+ 4+4 = 94.1 % một đợt (đường thắng thứ hai: ngã lên S); chỉ cặp trụ kỹ thuật x+ = 60.5 % ngã +x (K 2 %); cặp z+ = 80 %; 1 TNT/trụ = 0 %. Exporter: cả 20 TNT lời giải trong MỘT đợt = 93 % (không phải cổng, lưu ý cho dải Boss). Bot mù web (`blind.js`, gần như không đổi giữa seed): pierTnt 4 → moi 0/10, thường 10/10, giỏi 10/10 (26 TNT dồn chân đế ở góc 180°); pierTnt 5 → 0/30. Web chỉ để so sánh, TESTER.md quyết.
- **Lượt build cần kiểm trong Unity (phiếu §7):**
  1. Compile 0 lỗi (không đổi C#). refresh_unity(force) + restart Play (JSON cache). L40 hiện trong danh sách (Slots tự quét); Map/Home: hết L39 → L40, hết L40 → "More Soon".
  2. Đứng yên 8 s: 0 vỡ — chú ý khung cột 1.1 m của đế trên PhysX (có thể sụt dưới 33 m nửa trên: nếu sụt thì tăng `frame.pw` 1.1→1.15, vẫn < 1.2 để crush).
  3. #13 trên PhysX: 8 TNT ở 4 trụ tầng kỹ thuật → nửa trên rơi thẳng (xoay < 15°), đè vỡ đế; đo 5 lượt. Trượt +x qua K / đế không vỡ (< 30 %) → phương án dự phòng README (#01 + #05 + #06), ghi NEEDS_REVIEW.
  4. 1 TNT không gãy trụ kỹ thuật, 2 gãy; 3 TNT không gãy trụ góc chân đế; x+ 4+4 → OOPS ≥ 8/10.
  5. Khung Plan 1080×1920: T 64 m + K + S trong x 0.05–0.95, y 0.10–0.90.
  6. Lời giải ≥ 9/10; chơi mù 10 lượt 3 vai: Boss 3–4/10 — lệch thì sửa kết cấu (pierTnt đế 4↔5, khe T–K), không bớt bom; `m6gate` exit 0; Console 0 lỗi; ảnh `mac-shots/`, `runs.csv`.
- Lệnh: `PATH=/tmp/cbu-py/bin:$PATH node src/tools/build-main.js /tmp/game.html`; `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u40.html 40`; `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/check.js /tmp/game-u40.html 40`; `… node unity/tools/export-levels.js /tmp/game-u40.html 40`.
- Kế (PREP sau): phiếu L41 (U-236 thứ tự 40 → 49; L41 Harbour Hall đã có builder U41 trong levels.js nhưng chưa có phiếu theo lô mới).

## 2026-12-29 PREP (205): U-236 L41 Harbour Hall — phiếu (`70864738`) + dựng web + L41.json (`7aba76c4`)
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-212021-1292-29387` → `git merge <tag>` (`c90ee2fd`: gồm 6c0975eb PASS + U-237 tham khảo Gemini).
- **Phiếu** `levels-gd/U41/1-GD-SPEC.md` theo thẻ README L40–49 + `u237` §3.2 (PA1): Nghỉ, 24 TNT, tháp cảng 60 m (tầng trệt có tường, U-211) đổ +x dọc đại sảnh vòm thấp; thay builder U41 cũ của U-200 (tháp gạch 45 m).
- **Đổi gì (builder):** `g7u.js` `g7uMarket` thêm `P.open` (vòm mở: không khối tường, diềm vòm/góc vòm/bó vỉa là trang trí trên trụ) + `P.vault` (mỗi khoang một tấm mái `g7uRoofK` + vòm `cyl` xoay 90° quanh x + sườn); `g7uMarket` nhận `P.tw/P.tp`; `g7uPilotis` `P.pal` (ghi đè màu bảng, `BANDK` cho `bandF/bandCrown`). Không cờ → như cũ: **L10/L29/L40 xuất lại khớp từng byte** (git status sạch sau export).
- **L41:** T `g7uPilotis band` 9×9, 2×2 trụ 2.0 m cao 6 m, `gwall shop x+/z+`, bảng gạch–kem–đồng ngọc, (−11, 0); H `g7uMarket` 19×10, 1 tầng 9 m, 5×2 trụ, 4 khoang, mái 1.6 m, (6.8, 0). `L41.json` 61 bodies / 116 bonds / 424 decor, chưa có `.meta` (Unity tạo khi import: commit nó lúc build).
- **Lệch phiếu (do đo, ghi trong phiếu §5):** H 1 tầng 9 m (2 tầng: tầng trên đứng, 84.7 %); H vòm mở + 4 khoang + 19 m ở x 6.8 (tường kín / 5 khoang: tường hay trụ H chắn đường nhìn 45° tới trụ T x+ z−, occ45 web 3/4); mái 1.6 m (sai hướng 82.5 → 77.3 %).
- **Số web** (`check.js` exit 0): đứng yên 0 bond; occ45 web 4/4 + unity-old 4/4; lời giải 2+2 T x+ **94.9 %** một đợt; spread 20: TB 95.5 min 89.2; 3 TNT 1.2 %; T z+ 2+2 77.3 → dọn H 94.1; đánh H trước 12.4 → T 92.3. Bot mù web: mới 0/10 (TB 15.2; mốc L29 mới 0/10 TB 0.6), thường 10/10, giỏi 10/10.
- **Lượt build cần kiểm trong Unity:**
  1. Compile 0 lỗi (không đổi C#). refresh_unity(force) + restart Play (JSON cache). L41 hiện trong danh sách; hết L40 → L41, hết L41 → "More Soon".
  2. Đứng yên 8 s: 0 vỡ — chú ý H vòm mở chỉ có 10 trụ gạch 0.7–0.9 m đỡ 4 tấm mái 1.6 m nặng (nếu sụt trên PhysX: mái 1.6 → 1.2, hoặc trụ `mw` 0.7 → 0.9).
  3. Lời giải 10 lượt P+B: 10/10 thắng, TB ≥ 90, ≥ 7/10 đợt 1; 4/4 khoang sập ≤ 3 s sau va chạm. 1 TNT/trụ T không gãy.
  4. Nhìn: vòm `cyl` xoay đúng (trục theo z, nửa dưới chìm trong tấm mái/không lòi vào lòng sảnh quá xấu); 2 trụ x+ T thấy qua vòm mở ở góc Plan; màu `P.pal` (gạch `#C9785B`, kem, mái đồng ngọc) không lẫn màu nhà xanh.
  5. Khung Plan 1080×1920: T 60 m + H (mép x+ 16.3) trong x 0.05–0.95, y 0.10–0.90.
  6. Chơi mù 10 lượt 3 vai (Nghỉ 8–9/10); `m6gate` exit 0; Console 0 lỗi; ảnh `mac-shots/`, `runs.csv`.
- Chưa có bản vẽ Gemini (U-237: `2-ART.md` 3 PA U41) — `gate0.py U41` sẽ chưa qua; dựng trước theo luật QUEUE "khi chờ bản vẽ thì dựng web màn kế", art chỉ đổi trang trí.
- Kế (PREP sau): phiếu L42 Back Court (Thường, #04 + #03, màn duy nhất có cột trần mặt sau).

## 2026-12-29 PREP (206): U-236 sửa L41 `41:S` (`4eadec00`) + L40 dự phòng #01 + #05 + #06 (`175e0643`)
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: c5141121` (handoff build U-236, dự kiến FAIL đúng luật: L40 3/10, `41:S`) → KHÔNG merge ws-unity; `git merge cg-good-20261229-215005-1292-32491` (U-237 bản vẽ U40 của Gemini). NEEDS_REVIEW L40 đã có trên ws-unity (dòng 22:2x), wt không sửa NEEDS_REVIEW để tránh xung đột.
- **L41:** T `shove 3 → 6 + shoveAll` (lỗi L26/L28/L30: shove 3 không shoveAll → thân vỡ vụn tại chỗ). JSON: nhóm T decks 37 (cả thân). Web: đứng yên 0, lời giải 96.5 % một đợt, occ45 4/4. Không đổi khối/bố cục.
- **L40 (dự phòng, phiếu `U40/1-GD-SPEC.md` §8):** bỏ `xfer`. T (−1, −4) 12×12×64 `pierTnt 4` + `shove 6 shoveAll`; S (−12.5, 2) 6×10×24 `pierTnt 3` = cụm riêng (#06) phía x− của T, cách dải đổ +z 2.5 m; K (12.5, −4) mặt x+ (#05). ftip "Pile bombs on one side." JSON 89 bodies / 157 bonds; `.meta` L40 giữ (cùng tên file).
  Web: lời giải T z+ 4+4 → 76.9 % → S z+ 4+4 → 99.7 % (16/32); T x+ 4+4 → OOPS (K 67 %); 3+3 / 2+2×2 → 0 %; chỉ S 7.7 %; xoay T x− 4+4 → 91.2 % một đợt (đè S, lối tắt). Bot mù web mới 0/10, thường 10/10, giỏi 10/10 (chỉ so sánh).
- **Lượt build cần kiểm trong Unity:**
  1. Compile 0 lỗi (không đổi C#). refresh_unity(force) + restart Play (JSON cache).
  2. `m6phys 41:S` ≥ 3 lượt: OK(tipped) mọi lượt; L41 lời giải lại 5 lượt (≥ 90 %, đợt 1). Nếu vẫn vỡ vụn: shove 6 → 8 (như L30 T2).
  3. L40 đứng yên 10 s: 0 bond vỡ. Khung Plan 1080×1920: T 64 m + S (mép x −15.5) + K (mép x 15.5) trong x 0.05–0.95, y 0.10–0.90 — S/K dời ra xa hơn bản cũ, đo kỹ.
  4. L40 lời giải 10 lượt: T z+ 4+4 đổ +z không quệt S (S còn ≥ 90 %) và K 0 %; đợt 2 S z+ 4+4 → ≥ 85 %. ≥ 9/10 thắng.
  5. L40 bẫy: T x+ 4+4 → OOPS ≥ 8/10 (K bị thân tháp đè); 3 TNT/trụ T không gãy; `40:S` OK(tipped) (shoveAll); `40:T` (1 TNT trên cao) phải < 85 (lần trước 70 % ở bản #13).
  6. Chơi mù 10 lượt 3 vai (TESTER.md): Boss 3–4/10. Dễ quá → T `pierTnt` 4 → 5; khó quá → S `pierTnt` 3 → 2. Không bớt bom.
  7. `m6gate` exit 0, Console 0 lỗi, ảnh `mac-shots/`, `runs.csv`; Map hết L39 → L40 → L41 → "More Soon".
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u40.html 40`; `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/check.js /tmp/game-u40.html 40`; probe `/tmp/p40/probe.js <html> 40 /tmp/p40/plans.json` (mất khi khởi động lại).
- Kế (PREP sau): phiếu L42 Back Court (Thường, #04 + #03, màn duy nhất có cột trần mặt sau).

## 2026-12-29 PREP (207): U-240 sửa trước iOS 105 (`51bbe7f0`, CHỈ `Assets/Scripts`)
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261229-215005-1292-32491` → đã có trong wt (`0aebc1d6`), không merge thêm. QUEUE: U-240 ready, ƯU TIÊN 1 trước U-236 → làm U-240.
- **Commit riêng** `51bbe7f0` (6 file Scripts: App, Game, Overlays, Pointer, Screens, Store; 0 level/art/ProjectSettings). Thử `git merge-tree --merge-base 51bbe7f0~1 cg-good-20261229-192209-1292-27370 51bbe7f0` → sạch (supervisor cherry-pick sang tag 104 dựng 105 được). Lưu ý: U-238 (Gemini) sửa `Overlays.cs:1412`, khác chỗ.
- **Đổi gì:**
  1. `App.PlayRun`: ✕ ở bảng booster → nếu `game` đang `Phase.Done` và `!game.CardOpen` (thẻ thắng đã huỷ bởi Next) thì `GoHome(0)`. `Game.CardOpen = LoseOpen || clearR || pauseR`. Thẻ thua (không tự huỷ khi Retry/Skip), Home, Map: như cũ. Get More / thiếu xu là lớp chồng trên bảng, không huỷ bảng.
  2. Settings bỏ hàng "Confirm Boosters" (`Save.D.bconf` giữ field cho save cũ).
  3. `lastLv = levelN >= levels.Count` trong `Overlays.Cleared`: nút "Home" + icon `ui-ic-white-home`, bấm gọi `onHome` (qua interstitial như cũ); không "1 more to open!". Home: `PastLast` → popup rương "More levels soon", nhãn tiến độ chỉ "4/5", vàng/nhấp nháy 4/5 tắt (`SyncHomeChestProgress` + `LateUpdate`).
  4. `Store.Waiting = !Sandbox && IAP thật (không StubIAP)`: Shop không có gói xu nào bán được → tiêu đề "Coin Packs" + dòng `storeWait` "Store is loading. Check your connection."; thẻ thiếu xu cũng có dòng đó thay chỗ gói. Store trả lời (`OnInitialized`) thì Shop tự vẽ lại (`WalletChanged`). Buy/Restore live: toast "Contacting the App Store..." ngay khi bấm. Bản không SDK (StubIAP) giữ đúng U-228: không dòng trạng thái (bench `release shop` `iap 0` không đổi).
  5. `Pointer.Key` trả false ngoài `UNITY_EDITOR || DEVELOPMENT_BUILD`.
- **Lượt build cần kiểm trong Unity (ảnh từng đường, `mac-shots/u240/`):**
  1. Compile 0 lỗi, Console 0 lỗi.
  2. (1) Save level 13, thắng L13 (lời giải hoặc bench) → Next Level → bảng Hard L14 → ✕ → về Home (không kẹt); lặp từ thẻ thua L14 (thua 2 lần để bảng hiện lại) → Retry → ✕ → thẻ thua còn; Home Play → ✕ → ở Home; Map → ✕ → ở Map. Đường Get More (booster hết) → thiếu xu → ✕ hai lớp → bảng còn, Play chạy.
  3. (2) Settings: không còn "Confirm Boosters", khung không hở.
  4. (3) Save level = số màn − 1 (hiện 41 với L40/L41 trong build; 104/105 là 39), thắng màn cuối: nút "Home" có icon nhà → Home; rương 4/5: không "1 more to open!". Home: rương không nhấp nháy, popup "More levels soon", nút "More Levels Soon".
  5. (4) Editor: `Store.asRelease = true` + `Services.IAP = new MockIAP { online = false }` → Shop có "Coin Packs" + dòng loading, thẻ thiếu xu có dòng loading; `online = true` → gói hiện lại, bấm mua thấy toast "Contacting the App Store...". Trả `asRelease`/IAP về như cũ sau khi đo.
  6. `bench/iap.cs` OK (số check không đổi), `m6gate` exit 0.
- Kế (PREP sau): U-236 phiếu L42 Back Court.

## 2026-12-29 PREP (208): U-236 L42 Back Court — phiếu + dựng web + `L42.json` (`c99a9aa3`)
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: c28d1dc7` (handoff U-240 + U-236 L40/L41 của Claude, chờ Gemini chấm) → KHÔNG merge ws-unity; `git merge cg-good-20261229-224746-1292-11981` (U-238/U-239/U-237 U41 của Gemini). U-240 đã làm (PREP 207, đang chờ chấm) → làm tiếp U-236 L42.
- **L42 (Thường, #04 + #03, màn cột trần duy nhất của L40–49):** T toà lưu trữ 10 × 8 × 59 m (+ mái) ở (0, 1.5), 2 × 2 cột bê tông `gh 9`, tường trang trí chỉ mặt x+ / z+ (`gwall.faces`, mới), `stiff-tip pierTnt 2 shove 6 shoveAll`; F nhà gác 9 × 4 × 10 m ở z 11 (chắn hàng z+); W1 / W2 cánh 7 × 9 m (20 / 18 m) ở (∓4.5, −10), ngõ 2 m thẳng tâm. ftip "The weak side is behind.", dud "Not yet. Turn the view!".
  Web: đứng yên 0; lời giải 2 + 2 ở `T:z-` [0] / [1] **93.2 %** một đợt (spread 20: TB 92.5, min 88.5); sai hướng x+ 64.8 / z+ 64.1 / x− 66.2 %; 1 TNT/cột 0 %. Bot mù web mới 0/10, thường 10/10, giỏi 10/10 (chỉ so). `m6gate` exit 0 (T: 4 chân, 28 % → cột trần; cửa sổ ok). Builder `o.faces`: L24/L37/L40/L41 xuất lại khớp từng byte.
- **Lượt build cần kiểm trong Unity:**
  1. Compile 0 lỗi (không đổi C#). `refresh_unity(force)` + restart Play (JSON cache). Unity tự tạo `L42.json.meta` → commit kèm.
  2. L42 đứng yên 10 s: 0 bond vỡ. `m6phys 42:S` ≥ 3 lượt OK(tipped) (T đã shoveAll như L41).
  3. Khung Plan 1080×1920: T 62 m + F (mép z 13) + W1/W2 (mép z −14.5, x ±8) trong x 0.05–0.95, y 0.10–0.90.
  4. Lời giải 10 lượt (xoay ½ vòng, 2 + 2 ở 2 cột z−): ≥ 9/10 thắng, TB ≥ 90, ≥ 7/10 đợt 1. Hay trượt một cánh (web: lệch về W1) → dời W1/W2 về z −9.5 hoặc tháp hx 5 → 5.5; không bớt bom.
  5. Sai hướng x+ / z+ 2 + 2 (3 lượt mỗi hướng): < 80 % đợt 1.
  6. Chơi mù 10 lượt 3 vai (TESTER.md): Thường ≥ 8/10. Mặt sau phải nhìn thấy khi xoay (ngõ 2 m giữa W1/W2 cho thấy lõi; cột góc thấy ở góc ±90°): chụp ảnh 4 góc.
  7. `m6gate` exit 0, Console 0 lỗi, ảnh `mac-shots/`, `runs.csv`; Map hết L41 → L42 → "More levels soon" (U-240 nút Home màn cuối).
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u42.html 42`; `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/check.js /tmp/game-u42.html 42`; probe `/tmp/p42/probe.js <html> 42 /tmp/p42/plans.json`, biến thể `/tmp/p42/vs.sh` (mất khi khởi động lại).
- Kế (PREP sau): phiếu L43 Fuel Yard (Thường, #09 thùng đỏ lõi, tầng trệt có tường).

## 2026-12-29 PREP (209): U-236 sửa FAIL `test-20261229-2314` (L40 `40:S` WRONGSIDE 2/3, L41 `41:S` SLIDE 2/3 + WRONGSIDE 1/3) — `077feef3`
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_verdict: FAIL`, `last_good_tag: cg-good-20261229-224746-1292-11981` → đã có trong wt (`57294afa`), không merge thêm. `fails.tsv`: U-236 = 2, U-240 = 1 (U-240 tự nó ĐẠT 5/5, bị FAIL vì đi chung lô). Các commit U-240 / L40 / L41 / L42 vẫn nằm trong wt (ws-unity đã trả về cg-pre), lượt build gộp lại.
- **Gốc (đọc số):** tháp nào qua `S` với shoveAll cũng có trụ tầng trệt MẢNH (rộng / cao: L17 0.20, L22 0.28, L26 0.26, L28 0.29, L30 T1 0.25); hai tháp trượt có trụ to và thấp (L40 2.4 / 5 = 0.48, L41 2.0 / 5 = 0.40). Cap uốn mối nối thân / tải tĩnh thì như nhau (~4–6 ở mọi tháp) nên không phải thân yếu. Giả thuyết: trụ to thấp → mảnh vụn trụ +x (60 % cỡ) chất cao dưới phía gần, sàn rơi ngắn rồi đập lên đống vụn (lõi `g7uPtCore` shatter 3.5 m/s) → 1/3 dưới vỡ bung (ảnh Gemini `L41-mid.png`), thân bật ngược −x (`lean10 −0.17`, `maxTilt 17–22`). Chưa chứng minh trên PhysX: lượt build phải đo.
- **Đổi (`077feef3`):** L40 T `gh 6 → 8`, `pw 2.4 → 2.0` (trụ 7 m, 0.29 = L28 P); L41 T `gh 6 → 8`, `ns 9 → 7` (đoạn lõi 5.7 → 7.0 m, ít mối nối hơn). Không đổi bố cục, TNT, pierTnt, shove, toà khác. JSON: L40 89 bodies / 157 bonds; L41 53 / 100 (trước 61 / 116). Web `check.js` exit 0: đứng yên 0; L40 lời giải 76.7 → 96.6 % (trước 76.9 → 99.7); L41 95.3 % một đợt, occ45 4/4. `m6gate` exit 0. L42 (trụ 8 m / 2.0 = 0.25) không đổi.
- **Lượt build cần kiểm trong Unity (theo thứ tự, dừng sớm nếu hỏng):**
  1. Compile 0 lỗi (không đổi C#). `refresh_unity(force)` + restart Play (JSON cache). L42.json.meta Unity tạo → commit kèm.
  2. **`m6phys 40:S` ×3, `41:S` ×3, `42:S` ×3** (ngay sau compile, trước khi chơi). Đạt = 3/3 `OK(tipped)` mỗi màn. Ghi `dead n/N`, `maxTilt`, `lean10`, `footSlideAt10`, shoveLog.
     - Vẫn WRONGSIDE / SLIDE: chụp 0.5 / 1.0 / 1.5 s để xem thân vỡ ở đâu. Nếu đúng là vụn trụ đỡ phía gần → thử tiếp gh 8 → 9 (L42 9 đang thế nào thì so); nếu vỡ ở giữa thân → ns L40 7 → 6; nếu chân trượt khi thân còn nguyên → shove 6 → 4 (L41 w 0.24 cao nhất nhóm). Mỗi lần đổi: `levels.js` → build.js → export-levels.js → refresh + restart → 3 lượt S. Tối đa 2 vòng/màn; không đạt thì GỠ màn đó khỏi lô (revert JSON về `cg-good`/bỏ L4x khỏi build) để U-240 + màn còn lại đi được, ghi NEEDS_REVIEW.
  3. Đứng yên 10 s: 0 bond vỡ (L40 trụ mảnh hơn 2.4 → 2.0 đỡ 3.3 kt: để ý sụt). Khung Plan 1080×1920 đủ T / S / K / H trong x 0.05–0.95, y 0.10–0.90.
  4. L40 lời giải 3 lượt (luật 10–3–1, sửa kết cấu): T z+ 4+4 đổ +z không quệt S, K 0 %; đợt 2 S. Bẫy x+ 4+4 vẫn OOPS. 4 TNT/trụ vẫn gãy (trụ nhỏ hơn: hp theo pierTnt nên không đổi, nhưng kiểm).
  5. L41 lời giải 3 lượt: 2+2 T x+ đợt 1 ≥ 90 %.
  6. Chơi mù: L40 10 lượt 3 vai (Khó 3–5/10, lần trước 2/10 do lật ngược ngẫu nhiên — nếu S ổn mà vẫn < 3 thì S `pierTnt 3 → 2`; không bớt bom); L41 3 lượt (Nghỉ, lần trước 10/10); L42 10 lượt (Thường ≥ 8/10, màn mới).
  7. U-240 (`51bbe7f0` + `0b6c4d46`) đã ĐẠT 5/5 ở `test-20261229-2314`: không cần kiểm lại ngoài compile + `bench/iap.cs`. Handoff nói rõ U-240 commit riêng cho cherry-pick iOS 105 (Gemini gợi ý tách lượt). Nếu L40/L41 không kịp đạt: đưa U-240 vào ws-unity trước, tách L4x ra (xem bước 2).
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u40.html 40`; `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/check.js /tmp/game-u40.html 40`; `… node unity/tools/export-levels.js /tmp/game-u40.html 40` (thay 41/42).
- Kế (PREP sau, chỉ khi lô này PASS): phiếu L43 Fuel Yard.

## 2026-12-30 PREP (210): U-236 phiếu L43 Fuel Yard (chỉ phiếu, chưa dựng web / JSON)
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: e359df5a` (lượt tách U-240 cho iOS 105, chờ Gemini chấm) → KHÔNG merge. `last_good_tag` cg-good-20261229-224746 đã có trong wt. U-240 awaiting test → việc ready của Claude: U-236.
- L40/L41 (sửa trụ `077feef3`) + L42 vẫn nằm trong wt, chưa build lại (ws-unity đã gỡ ở `fc936d6a`). **Khi cg-good có `fc936d6a` vào wt: `git revert fc936d6a` để giữ U-236** (QUEUE U-240).
- **Phiếu `unity/levels-gd/U43/1-GD-SPEC.md`:** Thường, L5 thứ tự + #09. T1 tháp năng lượng 62 m (10 × 10, pierTnt 2.7, shoveAll, 7 thùng một hàng dọc mặt x+ trong kính) → khe 2 m → T2 tháp bồn 36 m (9 × 8, 5 thùng) → bãi trống +x. Đúng: T2 trước rồi T1 (2 TNT). Sai: T1 trước → tựa vào T2, đứng chống (mục tiêu < 75 %). Cơ chế thùng (Sim.cs U-107): hp 16 × dmg 2.6, nổ phụ 200 / r 3.0, trễ 0.12 + 0.11 × hàng → khe mép–mép 0.5 m nổ chắc.
- gate0 U43: phần phiếu đủ, chỉ thiếu `2-ART.md` + ảnh (Gemini U-237).
- **Rủi ro chính cần đo khi dựng web:** T1 đẩy đổ luôn T2 (domino) → sai thứ tự vẫn thắng. Đòn bẩy trong phiếu §5.1; không đạt 2 vòng → ghi NEEDS_REVIEW.
- **Lượt build:** không có gì của L43 để kiểm (không JSON). Ưu tiên vẫn là kế hoạch PREP 209 (L40/L41 `m6phys S`, L42).
- Kế (PREP sau, chỉ khi lô L40–L42 qua chấm): dựng web L43 (`levels.js` U43, `drums` trên `g7uPilotis` + `gwall`; kiểm `ind` + `gwall` đi chung được), đo bẫy thứ tự trước tiên.

## 2026-12-30 PREP (211): gộp cg-good U-240, revert `fc936d6a`, L43 dựng web (chưa JSON)
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_verdict: PASS` (U-240 riêng iOS 105, `test-20261230-0031`), `last_good_tag: cg-good-20261230-002646-1292-10441` → `git merge` tag (`12d341b4`).
- **`3f7f115e` = revert `fc936d6a`** (theo QUEUE U-240): wt có lại `L40/L41/L42.json`, phiếu U40–U42, `g7u.js` / `levels.js` U-236. Đã so: các đường này khớp từng byte với wt trước merge (`5de2b382`), tức L40/L41 là bản sửa trụ PREP 209 (`077feef3`). `gate0` U40 / U41 ĐẠT (U41 35/35 trở lại); U42 còn thiếu art (Gemini U-237). `m6gate` exit 0.
- **L43 (`120bca55`, chỉ web, KHÔNG JSON, không vào build):** thùng một mình không gãy trụ (1 thùng 130–200 hp so với 1 TNT ≈ 210) → lời giải mẫu là 1 TNT cạnh mỗi trụ x+ (4), như L28. Web: đứng yên 0, lời giải 100 % đợt 1. **Bẫy thứ tự không có:** T1 trước thì đè nát T2, 90.8 % thắng; hai vòng đòn bẩy cho 88.6–94.5 %. Đã ghi NEEDS_REVIEW (a/b/c) và phiếu U43 "Trạng thái PREP 211". **Không làm tiếp L43 tới khi Lead chọn hướng.** Probe: `/tmp/p43/probe.js <html> 43 /tmp/p43/pl2.json`, biến thể `/tmp/p43/var.py <tên>` (ghi đè levels.js, nhớ chép lại `/tmp/p43/levels.base.js`).
- **Lượt build cần kiểm trong Unity:** đúng như kế hoạch PREP 209 (L40 / L41 `m6phys S` ×3 trước tiên, rồi L42), không có gì thêm. Lưu ý:
  1. Sau khi relay gộp, ws-unity có lại `L40/L41/L42.json` (đã bị gỡ ở `fc936d6a`): `refresh_unity(force)` + restart Play; Unity tạo `.meta` cho 3 JSON → commit kèm. `App.I.levels.Count` phải bằng 42.
  2. Màn cuối là L42: thắng L42 → nút Home (U-240), rương "More levels soon".
  3. U-240 đã PASS ở `cg-good-20261230-002646`, không cần kiểm lại ngoài compile + `bench/iap.cs`.
  4. iOS 105 dựng từ tag riêng; lô này không đụng bản phát hành.
- Kế (PREP sau): nếu lô L40–L42 PASS và Lead chưa trả lời về L43 → phiếu L44 Arcade Front (Thường, L3 phá trước mở sau), không chờ.

## 2026-12-30 PREP (212): gộp cg-good U-237 (bản vẽ U42/U43), ghi PA1 vào phiếu U40–U43
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: b08bd218` (build U-236 lô L40–L42 của Claude, chờ Gemini chấm) → KHÔNG merge ws-unity; `git merge cg-good-20261230-005754-1292-7478` (chỉ art U-237 U42/U43 của Gemini). `fails.tsv` không đổi.
- Việc: Gemini (QUEUE U-237) chờ Claude gộp `2-ART.md` vào phiếu U41/U42/U43. Đã ghi PA1 đã chọn ở §3 + dòng "Trạng thái PREP 212" (U40 chỉ đổi tiêu đề §3). So hex `2-ART.md` PA1 với `P.pal` trong `levels.js` L41/L42/L43: **đã khớp**, không đổi `levels.js`, không xuất lại JSON. `gate0 all` 37/37.
- **Lượt build cần kiểm trong Unity:** không có gì mới (chỉ đổi .md). Giữ kế hoạch handoff `b08bd218` (chơi mù L40/L42, L41 3 lượt).
- Kế (PREP sau): nếu lô L40–L42 PASS và Lead chưa trả lời L43 → phiếu L44 Arcade Front. Lô đang chờ chấm nên PREP này chưa mở L44 (tránh dồn việc khi lô có thể FAIL).

## 2026-12-30 PREP (213): U-236 sửa FAIL `test-20261230-0122` (L41 `41:S` WRONGSIDE 1/6, L42 `42:S` SLIDE 1/6)
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_verdict: FAIL`, `last_good_tag: cg-good-20261230-005754-1292-7478` (đã có trong wt, merge "Already up to date"). `fails.tsv` U-236 = **3** (còn 2 lần trước khi blocked).
- Bản sửa L40 `gh 8 → 10` (`5010ce5e`, làm trong lượt build, đã đo 40:S 8/8) **mất khỏi ws-unity khi trả về cg-pre** và chưa từng có trong wt → áp lại trong wt (JSON khớp `5010ce5e` từng khoá trừ `hard/boss`), kèm 3 `.meta` L40–L42 lấy từ `5010ce5e` (giữ GUID).
- **Đổi gì (`levels.js` → build.js → export-levels.js):**
  1. L40: T `gh 10`; cờ `boss: true` thay `hard: true` (phiếu ghi Boss; HUD/Map trước hiện "Hard"; Economy boss = WinCoinsBoss). JSON `"hard":false,"boss":true`.
  2. L41: T `gh 8 → 10` (như L40). Web: đứng yên 0, lời giải 98.7 % một đợt, occ45 4/4. 53 bodies / 100 bonds.
  3. L42: T `shove 6 → 5` (chỉ Unity). Đã thử `gh 9 → 10 / 11`: web lời giải tụt 93.2 → 66.7 % → bỏ, giữ cột 9 m. Web 93.2 % không đổi.
  - `check.js` 40/41/42 exit 0, `m6gate` exit 0.
- **Lượt build cần kiểm trong Unity (dừng sớm nếu hỏng):**
  1. `refresh_unity(force)` + restart Play; Console 0 lỗi; `levels.Count = 42`; `.meta` L40–L42 không bị Unity đổi GUID.
  2. `m6phys 41:S` ×6 và `42:S` ×6: mọi lượt OK(tipped) (luật §7). Nếu L42 vẫn SLIDE: thử `shove 4`; nếu chuyển sang WRONGSIDE/vỡ tại chỗ → trả về 6 và thử `reach 1.25 → 1.1` (KHÔNG đổi gh: hỏng lời giải web). Nếu L41 vẫn WRONGSIDE: thử `ns 7 → 6`.
  3. `40:S` ×3 (chỉ xác nhận, vật lý không đổi) + HUD L40 hiện "Boss · Lv.40".
  4. Đứng yên 10 s 0 bond vỡ cả 3 màn; khung Plan 1080×1920 trong 0.05–0.95 / 0.10–0.90 (L41 tháp T thấp hơn đỉnh? hs giữ 57 nên không đổi khung).
  5. Chơi mù: L41, L42 là sửa kết cấu → 3 lượt mỗi màn (TESTER 10–3–1); L40 vật lý giống bản đã chơi 3/10 → không chạy lại 10 lượt.

## 2026-12-30 PREP (214): không có việc chuẩn bị — dừng
- STATE (ws-unity) `commit_awaiting_verdict: 427e9e78` (build U-236 lô L40–L42 sau sửa shove, chờ Gemini chấm) → KHÔNG merge. `ws-unity..wt-claude` rỗng (PREP 210–213 đã gộp hết). `fails.tsv` U-236 = 3.
- Việc `ready` khác của Claude (U-184/188/197/211/217/218) đều thuộc diện đóng băng M7 (chỉ U-236/U-237 được làm). L44 chưa mở: như PREP 212, chờ lô L40–L42 qua chấm (tránh dồn việc nếu FAIL lần 4).
- Lượt build: không có gì mới từ PREP này; theo handoff `427e9e78`.
- Kế: lô PASS → phiếu L44 Arcade Front (L43 vẫn chờ Lead, NEEDS_REVIEW). Lô FAIL → sửa theo report trước, lưu ý U-236 sẽ = 4 (FAIL thêm lần nữa là blocked).

## 2026-12-30 BUILD 02:3x (MERGED=8): U-236 L40–L42 sửa shove sau FAIL `test-20261230-0122`
- Bản PREP 213 trên Unity: `41:S` 12/12 OK (gh 10 đạt). `42:S` shove 5 **WRONGSIDE 3/12** (tệ hơn shove 6). `40:S` SLIDE 1/6 (1.99 m) dù vật lý y bản 8/8 → số trượt L40 sát ngưỡng, phải có biên.
- Quét trên Unity bằng ghi đè `GroupData.shove/reach` trong bộ nhớ (biến thể m6phys, job `42:S:::sh8:re1.1`): 42 sh7 6/6, sh8 6/6 (trượt ≤ 0.57), sh6+re1.1 6/6 (trượt 1.37–1.49, bỏ); 40 sh7 6/6. Quy luật: vòng quay `w ≥ 0.26` thì tháp shoveAll cao 57–64 m đổ chắc (L41 0.26, L40 0.26, L42 0.32).
- Chốt `a3a53fcf`: L40 T shove 7, L42 T shove 8 (levels.js + export, chỉ `groups[T].shove` đổi). Xác nhận sau export: 42:S 6/6, 40:S 6/6, 41:S 3/3.
- PREP sau: nếu lô PASS và Lead chưa trả lời L43 → phiếu L44 Arcade Front (như PREP 211). Nếu FAIL ở m6phys lần nữa (fails U-236 sẽ = 4): tăng biên tiếp (L40 shove 8) thay vì đổi gh.

## 2026-12-30 PREP (215): phiếu L44 Arcade Front (U-236), chỉ phiếu
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261230-022609-1292-32669` → `git merge` tag đó (xung đột `notes-claude.md`: giữ cả PREP 214 và BUILD 02:3x). Lô L40–L42 PASS (`test-20261230-0229`). `fc936d6a` (gỡ U-236 của lượt U-240) đã nằm trong lịch sử nhưng L40–L42.json vẫn có ở HEAD (bản sửa sau đã đưa lại) → không cần `git revert`.
- Việc: `unity/levels-gd/U44/1-GD-SPEC.md` (Thường, L3 phá trước mở sau, #03). T tháp bách hoá Art Deco 62 m 8 × 8 (`g7uPilotis gh 10 pw 2.0`, tường tầng trệt, `shove 7 + shoveAll` như L40) ở (−7, −6.5); A dãy thương xá **hai tầng có tường** 25 × 7 × 15 m (+ mái 3) ở (0.5, 3.5), khe 2.5 m, dài vượt T về +x để che cả mặt x+ của T ở góc 45° (tính ở §4: trụ x+ z− khuất tới h ≈ 10.5 > gh 10). 28 TNT, lời giải ≈ 3 + 4 (2 đợt). Cần `P.awn` (màu mái hiên) cho `g7uMarket` khi dựng web.
- `gate0 all` 37/38: U44 TRƯỢT chỉ vì chưa có `2-ART.md` + ảnh (Gemini U-237 vẽ theo u237 §3.5 PA1) — như U43 lúc PREP 210.
- **Lượt build cần kiểm trong Unity:** không có gì (chỉ .md). Không cần compile.
- Kế (PREP sau): dựng web L44 (`levels.js` U44 + `P.awn`), đo §5.1–5.4 (occ45 0/4 trụ T lộ, đợt 1 dọn A ngả +z, đợt 2 T ≥ 90 %); CHƯA xuất `L44.json` khi L43 còn NEEDS_REVIEW (slot theo thứ tự). Phiếu L45 Glass Keep (Khó) có thể viết song song.

## 2026-12-30 PREP (216): dựng web L44 Arcade Front (U-236), chưa JSON
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: a139f842` (handoff chỉ tài liệu U44), `last_good_tag: cg-good-20261230-030645-1292-20218` (skin U-237 L40–L42 PASS) → `git merge` tag đó (xung đột `notes-claude.md`: giữ phía wt, có đủ PREP 214 / BUILD 02:3x / PREP 215). Không merge ws-unity.
- Đổi gì (chỉ `unity/tools/levelgen/`, web): `levels.js` thêm `U44` (slot 44, Thường); `g7u.js` `g7uMarket` thêm `P.awn` (2 sọc mái hiên) + `P.roof` (ngói, sống mái) — chỉ decor, không truyền thì giữ `K10.awnR/awnW` + `K10.roof/roofD` như L6–L10 (L10 / L41 JSON không đổi vì không xuất lại).
- Số web (`check.js 44` exit 0, fails []): 96 bodies / 223 bonds; T 58 % / A 42 %; đứng yên 0; plan [21.5, 97.1]; spread 20 TB 97.5 min 95.0; occ45 web 0/4 trụ T lộ (`u42.legs ['T']` + `occInfo`: info, không chặn). Đường tắt xoay camera 99 %; T:z+ trước (A còn đứng) 85.5 % — sát ngưỡng, cần xem trên Unity (lách được chỉ khi xoay camera).
- **KHÔNG xuất `L44.json`**: L43 còn NEEDS_REVIEW, slot theo thứ tự. Lượt build: không có gì cần compile (JS tool + .md); không đụng Unity.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u44.html 44`; `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/check.js /tmp/game-u44.html 44`; probe `/tmp/p44/probe.js <html> 44 /tmp/p44/plans.json` (mất khi khởi động lại).
- Kế: khi Lead chốt L43 (hoặc cho L44 vào slot 43) → xuất JSON L44, Unity `m6phys 44:S` ×6 (T shove 7 + shoveAll, gh 10 như L40), khung Plan, chơi mù 10 lượt. Song song: phiếu L45 Glass Keep (Khó).

## 2026-12-30 PREP (217): phiếu L45 Glass Keep (U-236), chỉ phiếu
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261230-031437-1292-14621` → `git merge` tag đó (xung đột `notes-claude.md`: giữ phía wt, bỏ bản PREP 214 trùng). Không merge ws-unity. L43 vẫn NEEDS_REVIEW (Lead chưa trả lời); `1baaecbe` (web L44) còn trong wt, chưa vào ws-unity.
- Việc: `unity/levels-gd/U45/1-GD-SPEC.md` (Khó, L7 lái tránh). **#05 + #07, không `layer7`** (lỗi L18: rải bom tầng trệt lách `layer7`, curve-review 16–20 §3.3; README cho dự phòng #07). G tháp kính 64 m `g7uPilotis P.curt gx 3 gz 2` (15 × 9, 6 trụ, `reach 1.1 pierTnt 3`, `gh 10 pw 2.0`, gwall x+/z+, Unity `shove 7 + shoveAll`) ở (−4, −6); K nhà xanh 6 × 6 × 6 m sát mặt x+ (khe 3 m, nằm trọn dải đổ +x); A văn phòng thấp 15 m trước nửa x− (dải +z); B toà góc 15 m ở (8, 10.5) ngoài cả hai dải (thiếu B ≈ 82 % thua sát). Bẫy: trụ góc x+ z+ gần camera + trụ kề mặt x+ → OOPS; cặp đúng: z+ giữa + z+ góc. Lời giải ≈ 6 + 4 / 30.
- `gate0 U45` TRƯỢT chỉ vì chưa có `2-ART.md` + 3 ảnh (Gemini U-237 theo u237 §3.6 PA1) — như U44 lúc PREP 215.
- **Lượt build cần kiểm trong Unity:** không có gì (chỉ .md). Không cần compile.
- Kế (PREP sau): dựng web L45 (`levels.js` U45), đo §5.1–5.9 (occ45 trụ x+ z− phải lộ một phần; cặp bẫy ≥ 5/5 OOPS; rải 1 quả/trụ không đổ). Chưa xuất `L44/L45.json` khi L43 còn NEEDS_REVIEW. Song song: phiếu L46 Night Market (Nghỉ).

## 2026-12-30 PREP (218): dựng web L45 Glass Keep (U-236), chưa JSON
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261230-032938-1292-19286` (gộp sau commit này). Không merge ws-unity. L43 vẫn NEEDS_REVIEW.
- Đổi gì (chỉ `unity/tools/levelgen/levels.js`, web): thêm `U45` (slot 45, Khó). So với phiếu: **B dời (8, 10.5) 5×5 → (−14, 4) 4×4** (ở chỗ cũ B che trụ z+ [giữa]/[x+] ở góc mở, occ45 2/6 → 4/6). K giữ `floors 3` (thử `floors 2`: bẫy x+ hết OOPS).
- Số web (`check.js 45` exit 0, fails []): 147 bodies / 296 bonds; đứng yên 0; far 17.3; lời giải đợt 1 81.8 % → đợt 2 99.9 %; spread 20 TB 95.9 min 90.4; bẫy x+ K hỏng 59 % (OOPS); rải 1 quả/trụ G 0 %; cặp không kề 2.8 %. Số ghi ở phiếu §4b.
- **KHÔNG xuất `L45.json`** (L43 NEEDS_REVIEW, slot theo thứ tự). Lượt build: không có gì cần compile (JS tool + .md).
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u45.html 45`; check/spread với `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib`; probe `/tmp/p45/probe2.js <html> 45 /tmp/p45/plans6.json` (mất khi khởi động lại). Lưu ý `/tmp/p45/sweep.py` chép `levels.base.js` đè lên `levels.js` khi chạy xong.
- Khi xuất JSON (sau khi Lead chốt L43): Unity `m6phys 45:S` ×6 (G shove 7 + shoveAll, nhịp x 7.5 m), bẫy x+ ×5 OOPS, khung Plan (B ở x− xa: far 17.3), chơi mù 10 lượt.
- Kế: phiếu L46 Night Market (Nghỉ).

## 2026-12-30 PREP (219): phiếu L46 Night Market (U-236), chỉ phiếu
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: 438f2676` (handoff U-236 web L45, chỉ JS/.md), `last_good_tag: cg-good-20261230-035236-1292-12904` → `git merge` tag đó (không xung đột). Không merge ws-unity. L43 vẫn NEEDS_REVIEW. QUEUE không ghi (đang có commit chờ chấm).
- Việc: `unity/levels-gd/U46/1-GD-SPEC.md` (Nghỉ, phá đã tay, 26 TNT). Vòng cung = **chữ L bo tròn** ôm quảng trường, mở về camera: gian góc C0 25 m ở (−9.2, −9.2), cánh sau B1–B4 (dọc +x, 22/20/17/15 m) và cánh trái L1–L4 (dọc +z, đối xứng), gian 4 × 4.4 m mái dốc `g7uBrickHouse gn 3 weak-tip pierTnt 1 shove 1.5`, khe 1.0–1.8 m, cánh cong vào ≤ 0.9 m/gian. Lời giải 2 TNT: C0 trụ x+ góc → cánh B; L1 trụ z+ góc → cánh L. Lý do không cung tròn thật: toà ngã theo trục, cung R 11 m đổi hướng ~30°/gian → dây chuyền đứt sau 2 gian (ghi ở phiếu).
- Builder cần: `P.awnFace` (mái hiên mặt x+ cho cánh L; mặc định z+ giữ byte L6–L10/L39).
- `gate0 U46` TRƯỢT chỉ vì chưa có `2-ART.md` + ảnh (Gemini U-237 theo u237 §3.7 PA1) — như U44/U45 lúc viết phiếu.
- **Lượt build cần kiểm trong Unity:** không có gì (chỉ .md). Không cần compile.
- Kế (PREP sau): dựng web L46 (`levels.js` U46, chạy `check.js 46` + spread 20 + occ45); rủi ro chính: khe hẹp làm gian **tựa** mà không đổ (sửa theo §5: shove 2.5 → nới khe/7 gian → NEEDS_REVIEW). Chưa xuất `L44–L46.json` khi L43 còn NEEDS_REVIEW. Song song: phiếu L47 Crown Tower (Thường, #11).

## 2026-12-30 PREP (220): sửa FAIL U45 chữ + dựng web L46 Night Market (U-236), chưa JSON
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_verdict: FAIL` (`test-20261230-0359`, Gemini chấm `438f2676`), `last_good_tag: cg-good-20261230-035236-1292-12904` (đã có trong wt). wt không sạch (L46 web dở của PREP 219) → **không merge**. `run/fails.tsv`: **U-236 = 4** — thêm 1 FAIL nữa là blocked, lượt build phải sạch.
- `64043bbc` (sửa FAIL): `levels.js` U45 `ftip` → "Tip away from the blue house." (6 từ), `dud` → "Not yet. Two legs together!" (5 từ). Rà máy mọi `tip/dud/ftip/hint` L40–L46: tất cả ≤ 6 từ. Phiếu U45 §1/§2/§4 đồng bộ theo báo cáo §4: B 4 × 4 × 22 m, K `floors 3` 10.5 m, tia 45° G:5 chỉ lộ ngọn trụ ~1.1–1.6 m (cần đo ở 393 px khi lên Unity).
- `c575d94e` (L46 web): 9 gian khe 1.0–1.8 m → dây chuyền đứt sau 1 gian (27.7 %; shove 2.5 không đỡ) → dự phòng (b) phiếu §5: **7 gian, khe 3.0 m, mũi cánh 4 tầng**, **NEEDS_REVIEW 9 → 7 gian** (thẻ README 9–12). Lời giải 4 / 26 ở trụ góc [0] của C0:x+, L1:z+, B2:x+, L2:z+ (2 quả: spread đợt 1 TB 66 min 49 — không dùng). `check.js 46` exit 0, fails []; plan 95.7; spread 20 (đợt 1) TB 95.9 min 88.7; đứng yên 0; far 17.5 / farT 17.2; occ45 4/4 trụ lời giải lộ. C0 24.5 m thấp hơn B1/L1 26 m (C0 cao hơn làm spread tệ đi) — ghi phiếu §4c. `g7u.js` `P.awnX` (mái hiên mặt x+, decor, chỉ U46 dùng).
- `gate0 all` 39/40: U46 TRƯỢT chỉ vì chưa có `2-ART.md` + ảnh (Gemini U-237, vẽ theo **§4c 7 gian**) — như U44/U45 lúc mới có phiếu. `m6gate` exit 0.
- **Lượt build cần kiểm trong Unity:** không có gì (JS tool + .md, 0 đổi `unity/CityBlastU/`). Không cần compile.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u46.html 46`; check/spread với `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib`; spread chỉ đợt 1: `/tmp/p46/lg1/spread1.js` (spread.js có tính cả đợt dọn của solW); probe `/tmp/p46/probe.js` (mất khi khởi động lại).
- Kế: khi Lead chốt L43 → xuất JSON L44/L45/L46 theo thứ tự, Unity `m6phys` từng màn; L46 Unity cần đo kỹ dây chuyền (PhysX khác web, spread web min 88.7 là sát). Song song: phiếu L47 Crown Tower (Thường, #11).

## 2026-12-30 PREP (221): phiếu L47 Crown Tower (U-236), chỉ phiếu
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: 404e57a1`, `last_verdict: PASS`, `last_good_tag: cg-good-20261230-042612-1292-15583` → `git merge` tag đó (không xung đột). Không merge ws-unity. L43 vẫn NEEDS_REVIEW. QUEUE không ghi (đang có commit chờ chấm). `fails.tsv` U-236 = 4: lượt build phải sạch.
- Việc: `unity/levels-gd/U47/1-GD-SPEC.md` (Thường, L2 quét, #11). Tháp T 7 × 9 × 64 m (`g7uPilotis P.xch` 2 × 2 trụ `pierTnt 3`, hộp đỉnh đua +x 4.5 m) ở (−10, −3); ba nhà trưng bày D1–D3 25/22/18 m cách tháp **11 m**, xếp chéo (+2.5 m z mỗi nhà) trong dải đổ +x. Khác L27: 3 đích xa thay 1 sảnh sát chân; khe 11 m để cả 2 trụ x+ lộ ở góc mở. Lời giải 6 (+2 dọn D3) / 26. Bẫy: mặt z+ ra bãi trống ≈ 84 % (thua sát), mặt x− bị vương miện ghì.
- Builder cần (khi dựng web): `xchCrown` đọc `P.pal` (decor, mặc định `K27` giữ byte L27).
- `gate0 U47` TRƯỢT chỉ vì chưa `2-ART.md` + ảnh (Gemini U-237 theo u237 §3.8 PA1). `m6gate` exit 0.
- **Lượt build cần kiểm trong Unity:** không có gì (chỉ .md). Không cần compile.
- Kế (PREP sau): dựng web L47 (`levels.js` U47, `check.js 47`, spread 20, occ45); rủi ro: đứng yên (tháp mảnh + đua 4.5 m), quét chạm D3 ≥ 7/10, `far` sát 17.7. Chưa xuất JSON L44–L47 khi L43 NEEDS_REVIEW. Song song: phiếu L48 Steel Exchange (Khó).

## 2026-12-30 PREP (222): dựng web L47 Crown Tower (U-236), chưa JSON
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261230-043330-1292-5837` (đã gộp ở `7d07735d`). wt có L47 web dở → làm tiếp, không merge thêm. L43 vẫn NEEDS_REVIEW.
- `26314193`: `levels.js` U47 (slot 47, Thường, 26 TNT, lời giải 6 + 4 dọn D3); `g7u.js` `xchCrown`/`xchBrackets` đọc `P.pal` (+ `crownL` gờ), không có `P.pal` giữ `K27` (L27 như cũ; L27.json không xuất lại).
- Số web (chi tiết phiếu U47 §8): check exit 0, đứng yên 0, occ45 4/4; đợt 1 88.5 %; spread đợt 1 TB 90.6 min 81.4, cả 2 đợt TB 93.5 min 85.9; chạm D3 16/20; 1 quả/trụ đứng. Lệch: z+ 69.8 % (dưới 75–85), **x− T đổ hẳn về −x** (phiếu muốn ghì) — đo lại trên Unity.
- **Lượt build cần kiểm trong Unity:** không có gì (JS tool + .md, 0 đổi `unity/CityBlastU/`). Không cần compile.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u47.html 47`; check/spread như PREP 220; probe `/tmp/p47/probe.js <html> 47 /tmp/p47/plans.json`, chạm D3 `/tmp/p47/d3.js <html> 47 20` (mất khi khởi động lại).
- `gate0 U47` vẫn TRƯỢT chỉ vì chưa `2-ART.md` + ảnh (Gemini U-237).
- Kế: phiếu L48 Steel Exchange (Khó). Khi Lead chốt L43 → xuất JSON L44–L47 theo thứ tự, Unity `m6phys` từng màn (L47: `47:S` ×6, mặt x− ×5).

## 2026-12-30 PREP (223): phiếu L48 Steel Exchange (U-236), chỉ phiếu
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: 150cbdea`, `last_verdict: PASS`, `last_good_tag: cg-good-20261230-045709-1292-30306` → `git merge` tag đó (`e86be374`, không xung đột). Không merge ws-unity. L43 vẫn NEEDS_REVIEW. QUEUE không ghi (đang có commit chờ chấm).
- Việc: `unity/levels-gd/U48/1-GD-SPEC.md` (Khó, L6 dồn bom, #10 + #01 + #06, 32 TNT). A tháp giằng thép `g7uBraced` (L38, vật lý y hệt: thép `ftnt 14`, 1 trụ `ptnt 4`) 10 × 10 × 62 m ở (4, −10), chỉ ngã +x (phải màn hình); B toà bê tông `g7uPilotis P.band + P.pal` 15 × 9 × 58 m ở (−8.5, 1), 3 × 2 trụ `pw 2.6`, `stiff-tip reach 1.1 pierTnt 4 shove 7 shoveAll`, ngã +z (trái màn hình) → hai tháp mở chữ V. Hai dải đổ không giao nhau (#06). Lời giải 12/32 một đợt: A:x+ ×4 + B:z+ [x+] ×4 + [giữa] ×4.
- B rộng 15 m (không 12): `boxSt` đặt trụ cách (2hx − pw)/(nx − 1); 12 m → 4.7 m, một chồng ×4 có thể gãy trụ kề; 15 m → 6.2 m.
- Rủi ro ghi ở phiếu §4c: bỏ một cụm ≈ 30–33 % (thua xa, không thua sát) — đúng thẻ README nhưng lệch "không thua < 50 %" của RULES Khó; núm: `ftnt 14 → 11` hoặc NEEDS_REVIEW, không thêm toà thấp.
- Builder cần: `g7uBraced` đọc `P.pal` + `P.chev` (giằng chữ K, decor; mặc định giữ byte L38).
- `gate0 U48` TRƯỢT chỉ vì chưa `2-ART.md` + ảnh (Gemini U-237 theo u237 §3.9 PA1). `m6gate` exit 0.
- **Lượt build cần kiểm trong Unity:** không có gì (chỉ .md). Không cần compile.
- Kế (PREP sau): dựng web L48 (`levels.js` U48, `check.js 48`, spread 20, occ45, các bài §5). Chưa xuất JSON L44–L48 khi L43 NEEDS_REVIEW. Song song: phiếu L49 Spiral Row (Nghỉ).

## 2026-12-30 PREP (224): dựng web L48 Steel Exchange (U-236), chưa JSON
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_verdict: PASS`, `last_good_tag: cg-good-20261230-050102-1292-12921` → `git merge` tag đó (`e41145a4`, không xung đột). Không merge ws-unity. L43 vẫn NEEDS_REVIEW.
- `2e5139dd`: `levels.js` U48 (slot 48, Khó, 32 TNT, lời giải 12 một đợt: A:x+ ×4 + B:z+ [x+] ×4 + [giữa] ×4); `g7u.js` `g7uBraced` đọc `P.pal` (+ `K.beam` dầm sàn vàng) và `P.chev` (giằng chữ K, gusset lên đỉnh) — decor; không có `P.pal`/`P.chev` thì y như cũ (L38 giữ K38, L38.json không xuất lại). Phiếu U48 §9 ghi số.
- Số web: check exit 0, fails []; 80 bodies; đứng yên 0; lời giải 100 %; spread 20 TB 99.0 min 89.1; far 18.5 / farT 17.5; occ45 web 7/7. Bài §5 đều đúng phiếu: A ×3 đứng / ×4 ngã +x; B 3+3 đứng, cặp không kề đứng, 1 quả/trụ đứng; bỏ một cụm 29–33 %; 2 đợt 29.4 → 100. **Lệch:** thép A ×14 làm A ngã **−x** (không chạm B, 27.9 %) — như L38 web; đo lại trên Unity.
- `gate0 U48` TRƯỢT chỉ vì chưa `2-ART.md` + ảnh (Gemini U-237). `gate0 all` 41/42, `m6gate` exit 0.
- **Lượt build cần kiểm trong Unity:** không có gì (JS tool + .md, 0 đổi `unity/CityBlastU/`). Không cần compile.
- Khi xuất JSON (sau L43–L47): Unity `m6phys 48:S` ×6 cho B (shove 7 + shoveAll, nhịp x 6.2 m, trụ pw 2.6: xem `w ≥ 0.26`), A pier ×4 / ×3, thép 8/11/14 (hướng ngã), khung Plan (hai tháp 62 + 58 m; tràn y thì `hs 58 → 55` B), chơi mù 10 lượt (dải Khó 3–5/10; đếm thua do bỏ một cụm).
- Kế: phiếu L49 Spiral Row (Nghỉ).

## 2026-12-30 BUILD 06:0x (MERGED=0): dựng web L49 Spiral Row (U-236), chưa JSON
- `bf5330cb`: `levels.js` U49 (slot 49, Nghỉ, 26 TNT, 5 toà theo phương án (a) của phiếu §0); `g7u.js` `lantCrown` cho `g7uPilotis P.band + P.lant` (decor; không có `P.lant` thì `bandCrown` như cũ: L29/L41/L48 không đổi).
- Số web (phiếu U49 §9): check exit 0, 273 bodies, đứng yên 0, far 16.9; lời giải 98.3 %; spread 20 TB 97.7 min 91.6. Lệch phiếu đã sửa: tháp cần cặp trụ x+ 3+3 (8/26, không phải 5); S1 trụ góc x+ là `[0]`; W2/S2 `shove 2.5` (1.5 thì W2 đứng 5 %).
- Rủi ro: tháp trước → nhà ngoài không còn đẩy đổ nhà trong; đợt 2 cả 4 nhà thì 98.1 %. Nhà trong đứng với 1–2 quả một mình. Đo mù Unity rồi mới chỉnh (`brittle 1` / `gn 2` nhà trong).
- **Lượt build cần kiểm trong Unity:** không có gì (JS tool + .md). Không cần compile.
- Kế: lô L40–L49 đủ phiếu + web (trừ L43 chờ Lead). Chờ Lead chốt L43 → xuất JSON L43–L49 theo thứ tự, Unity `m6phys` từng màn.

## 2026-12-30 PREP (225): không có việc chuẩn bị được
- Đầu lượt: wt có bản nháp L49 web chưa commit (`levels.js` U49 + `g7u.js` `bandCrown P.lant`), cũ hơn bản đã vào ws-unity (`bf5330cb`/`2f381abe`, lời giải 8/26) → lưu `/tmp/wt-claude-l49-draft-stale.patch`, gỡ khỏi wt (tránh xung đột khi relay gộp).
- STATE (ws-unity) `commit_awaiting_verdict: 4774840f` → không merge ws-unity; `git merge cg-good-20261230-054727-1292-7546` (không xung đột, có phiếu U49).
- U-236: đủ 10/10 phiếu, web L40–L49 xong; bước kế (xuất JSON L43–L49 + Unity) chờ Lead chốt L43 (NEEDS_REVIEW 30/12 01:xx) và L46 (7 gian). Việc Claude khác: đóng băng M7 / khoá L1–36.
- **Lượt build cần kiểm trong Unity:** không có gì (wt không đổi code).

## 2026-12-30 PREP (226): không có việc chuẩn bị được
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261230-055921-1292-2049` → `git merge` tag đó; xung đột chỉ ở `notes-claude.md` (giữ cả hai mục), commit `0bf01c78`.
- U-236: web L40–L49 + phiếu xong; bước kế (xuất JSON L43–L49 + Unity `m6phys`) vẫn chờ Lead chốt L43 (NEEDS_REVIEW 30/12 01:xx) và L46 (7 gian, 04:3x). Việc Claude khác: đóng băng M7.
- **Lượt build cần kiểm trong Unity:** không có gì (wt không đổi code).

## 2026-12-30 PREP (227): không có việc chuẩn bị được
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261230-061802-1292-12898` → `git merge` tag đó (`e03b8a9a`, không xung đột; có art U49 của Gemini, gate0 43/43).
- U-236: vẫn chờ Lead chốt L43 (NEEDS_REVIEW 30/12 01:xx) và L46 (04:3x) mới xuất được JSON L43–L49 theo thứ tự. Việc Claude khác vẫn đóng băng theo M7.
- **Lượt build cần kiểm trong Unity:** không có gì (wt không đổi code).

## 2026-12-30 PREP (228): không có việc chuẩn bị được
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261230-061802-1292-12898` — đã gộp ở PREP 227 (`git merge` → Already up to date).
- U-236: NEEDS_REVIEW chưa có quyết định mới cho L43 (01:xx) và L46 (04:3x) → chưa xuất JSON L43–L49. Việc Claude khác vẫn đóng băng theo M7.
- **Lượt build cần kiểm trong Unity:** không có gì (wt không đổi code).

## 2026-12-30 PREP (229): không có việc chuẩn bị được
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261230-061802-1292-12898` — đã gộp (`git merge` → Already up to date).
- U-236: NEEDS_REVIEW vẫn chưa có quyết định cho L43 (01:xx) và L46 (04:3x) → chưa xuất JSON L43–L49. Việc Claude khác vẫn đóng băng theo M7.
- **Lượt build cần kiểm trong Unity:** không có gì (wt không đổi code).

## 2026-12-30 PREP (230): không có việc chuẩn bị được
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261230-061802-1292-12898` — đã gộp (`git merge` → Already up to date).
- U-236: NEEDS_REVIEW vẫn chưa có quyết định cho L43 (01:xx) và L46 (04:3x) → chưa xuất JSON L43–L49. Việc Claude khác vẫn đóng băng theo M7.
- **Lượt build cần kiểm trong Unity:** không có gì (wt không đổi code).

## 2026-12-30 PREP (231): không có việc chuẩn bị được
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261230-061802-1292-12898` — đã gộp (`git merge` → Already up to date).
- U-236: NEEDS_REVIEW vẫn chưa có quyết định cho L43 (01:xx) và L46 (04:3x) → chưa xuất JSON L43–L49. Việc Claude khác vẫn đóng băng theo M7.
- **Lượt build cần kiểm trong Unity:** không có gì (wt không đổi code).

## 2026-12-30 PREP (232): không có việc chuẩn bị được
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261230-080435-1292-25551` — đã gộp (`git merge`, mang U-249 UI về).
- U-236: NEEDS_REVIEW vẫn chưa có quyết định cho L43 (01:xx) và L46 (04:3x) → chưa xuất JSON L43–L49. Việc Claude khác vẫn đóng băng theo M7.
- **Lượt build cần kiểm trong Unity:** không có gì (wt không đổi code).

## 2026-12-30 PREP (233): không có việc chuẩn bị được
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20261230-080435-1292-25551`, đã gộp từ trước (HEAD chứa tag, không cần merge).
- U-236: NEEDS_REVIEW vẫn chưa có quyết định cho L43 (01:xx) và L46 (04:3x), nên chưa xuất JSON L43–L49. Các việc Claude khác vẫn đóng băng theo M7 (U-247 proposed, chờ Khai).
- Ghi chú: relay ghi MCP CityBlastU rớt nhiều lần 09:02–10:44 (NEEDS_REVIEW). Đầu lượt build cần kiểm MCP đã nối lại chưa.
- **Lượt build cần kiểm trong Unity:** không có gì (wt không đổi code).

## 2026-12-30 PREP (234): không có việc chuẩn bị được
- Đầu lượt: STATE (ws-unity) `commit_awaiting_verdict: 3c78ff70` (L43 Fuel Yard chờ Gemini chấm mù) → KHÔNG gộp ws-unity; wt đã chứa `last_good_tag: cg-good-20261230-080435-1292-25551`.
- U-236: Lead đã chọn hướng (30/12 11h: L43 a, L46 7 gian, L49 a); L43 đang chờ chấm. Thứ tự "từng màn một" → L44.json chỉ vào sau L43 PASS, nên không đặt L44.json vào Resources ở wt.
- Định xuất sẵn L44 ra chỗ tạm: `build.js /tmp/game.html /tmp/game-u44p.html 44` chạy được, nhưng `check.js` / `export-levels.js` lỗi `Cannot find module 'playwright'` (môi trường PREP không có playwright; `npm root -g` chỉ có @google). Không cài thêm gói.
- **Lượt build kế:** nếu L43 PASS → xuất L44 Arcade Front (`build.js … 44`, `check.js … 44`, `EXPORT_OUT` export, `Resources/Levels/L44.json` + .meta) rồi Unity `m6phys`/khung/lời giải theo cổng U-236. Nếu L43 FAIL → sửa L43 trước. Lưu ý: levels.js ở ws-unity có thêm dòng shove T1 6→8 của L43 (b557dab2), wt chưa có — không sửa levels.js trong wt để tránh xung đột.
- **Lượt build cần kiểm trong Unity:** không có gì (wt không đổi code).

## 2026-12-30 PREP (235): không có việc chuẩn bị được
- Đầu lượt: STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 Fuel Yard chờ Gemini chấm mù) → KHÔNG gộp ws-unity.
- U-236: L44 chỉ vào sau L43 PASS; PREP không có playwright nên không chạy được check/export. Việc Claude khác vẫn đóng băng theo M7.
- **Lượt build kế:** như PREP 234 (L43 PASS → xuất L44 Arcade Front; FAIL → sửa L43 trước).
- **Lượt build cần kiểm trong Unity:** không có gì (wt không đổi code).

## 2026-12-30 PREP (236): không có việc chuẩn bị được
- Đầu lượt: STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 Fuel Yard chờ Gemini chấm mù) → KHÔNG gộp ws-unity; wt đã chứa `last_good_tag: cg-good-20261230-080435-1292-25551`.
- U-236: L44 chỉ vào sau L43 PASS; PREP không có playwright nên không chạy check/export được. Việc Claude khác vẫn đóng băng theo M7.
- **Lượt build kế:** như PREP 234 (L43 PASS → xuất L44 Arcade Front; FAIL → sửa L43 trước).
- **Lượt build cần kiểm trong Unity:** không có gì (wt không đổi code).

## 2026-12-30 PREP (237): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp; wt đã chứa `cg-good-20261230-080435-1292-25551`. Chưa có report mới sau test-20261230-0804.
- **Lượt build kế / cần kiểm:** như PREP 234–236 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (238): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ Gemini chấm) → KHÔNG gộp; wt đã chứa `cg-good-20261230-080435-1292-25551`. Report mới nhất vẫn test-20261230-0804.
- **Lượt build kế / cần kiểm:** như PREP 234–237 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (239): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp; wt đã chứa `cg-good-20261230-080435-1292-25551`. Report mới nhất vẫn test-20261230-0804.
- **Lượt build kế / cần kiểm:** như PREP 234–238 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (240): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ Gemini chấm mù) → KHÔNG gộp; wt đã chứa `cg-good-20261230-080435-1292-25551`. QUEUE không đổi từ PREP 239.
- **Lượt build kế / cần kiểm:** như PREP 234–239 (L43 PASS → xuất L44 Arcade Front; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (241): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp; wt đã chứa `cg-good-20261230-080435-1292-25551`. Report mới nhất vẫn test-20261230-0804.
- **Lượt build kế / cần kiểm:** như PREP 234–240 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (242): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp; wt đã chứa `cg-good-20261230-080435-1292-25551`. Report mới nhất vẫn test-20261230-0804; QUEUE ws-unity chỉ thêm U-250 (gemini) + U-249 done.
- **Lượt build kế / cần kiểm:** như PREP 234–241 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (243): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp; wt đã chứa `cg-good-20261230-080435-1292-25551`. Report mới nhất vẫn test-20261230-0804.
- **Lượt build kế / cần kiểm:** như PREP 234–242 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (244): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp; wt đã chứa `cg-good-20261230-080435-1292-25551`.
- **Lượt build kế / cần kiểm:** như PREP 234–243 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (245): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp; wt đã chứa `cg-good-20261230-080435-1292-25551`. Report mới nhất vẫn test-20261230-0804.
- **Lượt build kế / cần kiểm:** như PREP 234–244 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (246): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp; wt đã chứa `cg-good-20261230-080435-1292-25551`. Report mới nhất vẫn test-20261230-0804.
- **Lượt build kế / cần kiểm:** như PREP 234–245 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (247): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp; wt đã chứa `cg-good-20261230-080435-1292-25551`. Report mới nhất vẫn test-20261230-0804.
- **Lượt build kế / cần kiểm:** như PREP 234–246 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (248): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp; wt đã chứa `cg-good-20261230-080435-1292-25551`.
- **Lượt build kế / cần kiểm:** như PREP 234–247 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (249): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp; wt đã chứa `cg-good-20261230-080435-1292-25551`. Không có việc ready mới của Claude.
- **Lượt build kế / cần kiểm:** như PREP 234–248 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (250): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp; wt đã chứa `cg-good-20261230-080435-1292-25551`. ws-unity chỉ thêm nhật ký lượt gemini (tới 15:25).
- **Lượt build kế / cần kiểm:** như PREP 234–249 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (251): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp. Report mới nhất vẫn test-20261230-0804; ws-unity chỉ thêm nhật ký lượt gemini.
- **Lượt build kế / cần kiểm:** như PREP 234–250 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (252): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp. ws-unity chỉ thêm nhật ký lượt gemini (`f5272876`).
- **Lượt build kế / cần kiểm:** như PREP 234–251 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (253): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp. Report mới nhất vẫn test-20261230-0804; ws-unity chỉ thêm nhật ký lượt gemini (`8b904ef4`).
- **Lượt build kế / cần kiểm:** như PREP 234–252 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (254): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp. ws-unity chỉ thêm nhật ký lượt gemini (`32595dd6`).
- **Lượt build kế / cần kiểm:** như PREP 234–253 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (255): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp. QUEUE không đổi từ 11:36; ws-unity chỉ thêm nhật ký lượt gemini (`51595611`).
- **Lượt build kế / cần kiểm:** như PREP 234–254 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (256): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp. ws-unity chỉ thêm nhật ký lượt gemini (`bf5db450`).
- **Lượt build kế / cần kiểm:** như PREP 234–255 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (257): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp. ws-unity chỉ thêm nhật ký lượt gemini (`54bffff8`).
- **Lượt build kế / cần kiểm:** như PREP 234–256 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (258): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp. ws-unity đầu ở `f9e104ec`.
- **Lượt build kế / cần kiểm:** như PREP 234–257 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (259): không có việc chuẩn bị được
- STATE (ws-unity) vẫn `commit_awaiting_verdict: 3c78ff70` (L43 chờ chấm) → KHÔNG gộp. ws-unity đầu ở `766c6030` (chỉ nhật ký lượt gemini).
- **Lượt build kế / cần kiểm:** như PREP 234–258 (L43 PASS → xuất L44; FAIL → sửa L43). wt không đổi code.

## 2026-12-30 PREP (260): U-236 bị chặn, không có việc chuẩn bị được
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_verdict: FAIL` (`reports/test-20261230-1750.md`: L43 `43:S:T2` SLIDE 2/6, footSlideAt10 2.42/6.90 m; nguyên nhân Gemini nêu: `base.T2` của U43 thiếu `shoveAll: 1`, levels.js:1296). ws-unity đã trả về `cg-pre-20261230-112301-1312-15303`.
- QUEUE: **U-236 = "blocked — cần Khai review (FAIL 5 lần)"** → KHÔNG sửa L43 ở PREP này. wt không chứa commit L43 (`53e2813f`/`b557dab2`/`3c78ff70` không nằm trong wt) → không cần `git revert`. `last_good_tag` `cg-good-20261230-080435-1292-25551` đã nằm trong wt → không gộp.
- Việc ready khác của Claude: thuộc L01–L36 (Khai đang tự sửa) hoặc tính năng mới (U-217/U-218) → đóng băng M7. Không làm.
- **Khi Khai gỡ U-236:** sửa gọn L43 = `T2: { …, shove: 3, shoveAll: 1, … }` (cân nhắc shove 3 → 6 như T1/L28; trụ T2 pw 1.8 / gh 6 = 0.30, mảnh như các toà shoveAll đã đạt), lấy lại T1 shove 8 (`b557dab2`), xuất L43.json, kiểm Unity `m6phys 43:S:T1` + `43:S:T2` mỗi toà ≥ 6/6 OK(tipped) với footSlideMax < 1.5, đứng yên 0, khung, `check.js 43` exit 0.

## 2026-12-30 PREP (261): U-236 vẫn bị chặn, không có việc chuẩn bị được
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_verdict: PASS` → đã gộp `last_good_tag` `cg-good-20261230-182434-1312-17550` (lượt art U-237/U-250 của Gemini, không xung đột).
- QUEUE: U-236 vẫn **"blocked — cần Khai review (FAIL 5 lần)"** (sau lần mở khoá 30/12 11h) → không sửa L43. wt không chứa commit L43 → không cần `git revert`.
- Việc ready khác của Claude (U-184/U-188/U-197/U-211 thuộc L01–L36 Khai đang tự sửa; U-217/U-218 tính năng mới M6) → không làm.
- **Khi Khai gỡ U-236:** như PREP 260 (L43 `T2` thêm `shoveAll: 1`, cân nhắc shove 3 → 6; lấy lại T1 shove 8; xuất L43.json; kiểm `m6phys 43:S:T1`/`43:S:T2` ≥ 6/6 tipped, footSlideMax < 1.5, đứng yên 0, khung, `check.js 43` exit 0).

## 2026-12-30 PREP (262): U-236 vẫn bị chặn, không có việc chuẩn bị được
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_good_tag` `cg-good-20261230-182434-1312-17550` đã nằm trong wt → không gộp gì mới.
- QUEUE: U-236 vẫn "blocked — cần Khai review (FAIL 5 lần)"; wt không chứa commit L43 → không cần revert. Việc ready khác của Claude vẫn thuộc L01–L36 (Khai tự sửa) hoặc tính năng mới → không làm.
- **Khi Khai gỡ U-236:** như PREP 260.

## 2026-12-30 PREP (263): U-236 vẫn bị chặn, không có việc chuẩn bị được
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_good_tag` `cg-good-20261230-182434-1312-17550` đã nằm trong wt → không gộp gì mới.
- QUEUE: U-236 vẫn "blocked — cần Khai review (FAIL 5 lần)"; việc ready khác của Claude thuộc L01–L36 (Khai tự sửa) hoặc tính năng mới (đóng băng M7) → không làm.
- **Khi Khai gỡ U-236:** như PREP 260.

## 2026-12-30 PREP (264): U-236 vẫn bị chặn, không có việc chuẩn bị được
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_good_tag` `cg-good-20261230-182434-1312-17550` đã có trong wt (merge: Already up to date).
- QUEUE: U-236 vẫn "blocked — cần Khai review"; việc ready khác của Claude thuộc L01–L36 (Khai tự sửa) hoặc tính năng mới (đóng băng M7) → không làm.
- **Khi Khai gỡ U-236:** như PREP 260.

## 2026-12-30 PREP (265): gộp cg-good 19:00, U-236 vẫn bị chặn, không có việc chuẩn bị được
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_good_tag` `cg-good-20261230-190005-25430-552` → đã gộp vào wt (`f29a326c`, art U-251 của Gemini, không xung đột).
- QUEUE: U-236 vẫn "blocked — cần Khai review"; U-252 "proposed — cần Khai" (luồng mới). Việc ready khác của Claude thuộc L01–L36 (Khai tự sửa) hoặc tính năng mới (đóng băng M7) → không làm.
- **Lượt Claude kế:** chấm U-251 theo handoff §3 (compile/Console 0 lỗi, diff chỉ art/nhìn, đi qua 1 lần PastLast/Boss L20–L40/Unlock-GetMore-Shop ở 1080×1920 & 1320×2868).
- **Khi Khai gỡ U-236:** như PREP 260.

## 2026-12-30 PREP (266): U-236 vẫn bị chặn, không có việc chuẩn bị được
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_good_tag` `cg-good-20261230-190005-25430-552` đã có trong wt (merge: Already up to date).
- QUEUE: U-236 vẫn "blocked — cần Khai review"; U-252 "proposed — cần Khai". Việc ready khác của Claude thuộc L01–L36 (Khai tự sửa) hoặc tính năng mới (đóng băng M7) → không làm.
- **Khi Khai gỡ U-236:** như PREP 260.

## 2026-12-30 PREP (267): U-236 L43 — Khai gỡ chặn 20h, T2 thêm shoveAll
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_good_tag` `cg-good-20261230-190005-25430-552` đã có trong wt (Already up to date).
- **Đổi gì:** lấy lại bản `3c78ff70` của `levels.js` (U43 T1 `shove 8 shoveAll 1`, ftip/dud chuỗi thùng), `L43.json` + `.meta`, phiếu U43; thêm **`base.T2 shoveAll: 1`** (giữ shove 3 theo QUEUE). Xuất lại `L43.json` bằng `export-levels.js` (khác bản `3c78ff70` đúng 1 chỗ: `groups[T2].decks` 1 → 17 sàn). `check.js 43` exit 0: fails 0, lời giải 100 % đợt 1, đứng yên 0, far 16.2.
- **Lượt build kiểm trong Unity:** refresh_unity(force) + restart Play; Console 0 lỗi; `m6phys 43:S:T1` và `43:S:T2` mỗi toà ≥ 6/6 OK(tipped), footSlideMax < 1.5 m (FAIL cũ `test-20261230-1750`: T2 SLIDE 2/6); đứng yên 0 bond; khung Plan 1080×1920 trong x 0.05–0.95 y 0.10–0.90; lời giải 4 TNT; chơi 3 lượt (TESTER §3). Nếu T2 vẫn SLIDE: thử T2 shove 3 → 6 (như T1 cũ/L28), xuất lại, đo lại (tối đa 2 vòng).
- Kính tầng trệt đục che thùng đỏ (report 17:50 mục 12) → ghi cho U-237 (Gemini).
- PASS rồi mới làm L44 (`build.js … 44` → check → `EXPORT_OUT` export → `Resources/Levels/L44.json` + .meta → Unity), từng màn tới L49, m6phys cho MỌI toà trước khi nộp.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u43.html 43`; `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/check.js /tmp/game-u43.html 43`; export cùng env với `EXPORT_OUT=/tmp/exp43`.
- Máy ảo (PREP 267): 5 lượt L1–L2 bản 105, ghi `run/emu/plays.csv` + 2 dòng `bugs.md`: L1 lượt đầu thua 70 % (4 TNT tháp lớn theo gợi ý, nhà nhỏ còn), L2 thua 2/3 (70/69 %, luôn còn 1 cánh nhà nhỏ). Không sửa (L1–L42 khoá); kế tiếp chơi từ L3.

## 2026-12-30 PREP (268): U-236 L43 chờ chấm, so tĩnh JSON sửa tay
- STATE (ws-unity): `commit_awaiting_verdict: 5e5b076d` → KHÔNG gộp gì vào wt.
- Đã thử chạy lại export L43 trên bản ws-unity (`git archive ws-unity` ra `/tmp/u236ws2`, build → `/tmp/game-u43ws.html`): `export-levels.js` lại treo `page.waitForFunction` 120 s (load ~42). Chưa chạy được `check.js 43`.
- So tĩnh thay thế: `levels.js` wt→ws-unity chỉ đổi `U43.base.T2.shove 3 → 6` (+2 dòng chú thích); `L43.json` so cấu trúc chỉ khác `groups[1].shove 3 → 6`; `export-levels.js:84` ghi thẳng `shove: G.sp.shove` → bản sửa tay **khớp** thứ export sẽ ra. Không cần sửa gì.
- Còn nợ: `check.js 43` (web) với shove 6 khi máy nhẹ (web game cũng đọc shove → lời giải web có thể đổi; cổng chính vẫn là Unity m6phys 6/6 đã đạt). Lệnh: `cd /tmp/u236ws2 && NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/check.js /tmp/game-u43ws.html 43`.
- PASS rồi: L44 như PREP 267.

## 2026-12-30 PREP (269): U-236 L45 Glass Keep — xuất sẵn JSON (chờ L44 chấm)
- STATE (ws-unity): `commit_awaiting_verdict: c8eae146` (L44) → KHÔNG gộp ws-unity; chỉ gộp `cg-good-20261230-204949-65261-7825` (L43 PASS) vào wt, không xung đột.
- **Đổi gì:** `Resources/Levels/L45.json` (+ `.meta` guid mới `d6d9eae9…`), xuất nguyên bản web `U45` (`levels.js` không đổi). Web `check.js 45` exit 0, fails []: 147 bodies / 296 bonds, đứng yên 0 (drift 0.003), far 17.3, plan 99.9 %; occ45 web 4/6 (G:2 sau A, G:5 sau K — cố ý, phiếu §4). JSON: 30 TNT, target 0.85, tier H, keep "the clinic", group G `reach 1.1 shove 7`, shoveAll đã gộp vào `decks` (43 khối), plan 10 TNT (idx 0–5 = G:4 ×3 + G:6 ×3, idx 6–9 = B).
- wt chưa có L44.json (nằm ở ws-unity, commit `8738a6e1`); khi relay gộp sẽ đủ L44 + L45. **Nếu L44 FAIL:** sửa L44 trước; L45 có thể giữ hoặc tạm `git rm` để Map vẫn dừng sau L44 tuỳ handoff.
- **Không sửa `play.cs`** (dòng `W` ở ws-unity đã đổi cho L44 → sửa ở wt sẽ xung đột). Lượt build thêm vào đầu chuỗi: `lv == 45 ? new[]{ new[]{0,1,2,3,4,5}, new[]{6,7,8,9} } : `.
- **Lượt build kiểm trong Unity (phiếu U45 §5/§7):** refresh_unity(force) + restart Play; Console 0/0; `m6phys 45:S` (G) ≥ 6/6 OK(tipped), đo w ≥ 0.26 (nhịp x 7.5 m); đứng yên 10 s 0 bond; lời giải 2 đợt 10/10 WIN TB ≥ 90, 0 OOPS; cặp bẫy x+ [z+]+[z−] ≥ 5/5 OOPS; rải 1 quả × 6 trụ → G đứng; khung Plan 1080×1920 (G 64 m + A + B + K) trong x 0.05–0.95 y 0.10–0.90; trụ G:5 (x+ z−) có chạm được ở 393 px không; `m6gate` exit 0; Map hết L44 → L45 → "New Levels Soon".
- Lệnh web: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u45.html 45`; `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/check.js /tmp/game-u45.html 45`; export cùng env + `EXPORT_OUT=/tmp/exp45b`.
- Máy ảo (PREP 269): L11 thuong / L12 gioi / L13 moi đều WIN lượt 1 (99/94/99 %, dư 15/12/14 TNT) + ghi bù dòng L10 (đã thắng 99 % ở phiên trước, không log). 1 dòng bugs.md: "Saved in Piggy Bank +150" đứng yên ở mọi thẻ thắng L10–L13. Kế tiếp vòng 1 từ L14 (vai thuong). Đã trả máy.

## 2026-12-30 PREP (271): U-236 L45 — nhà A dời vào giữa dưới tháp G, xuất lại, đưa lại vào game
- STATE (ws-unity): `commit_awaiting_verdict: none` → đã gộp `cg-good-20261230-223650-65261-17116` (build 22:4x rút L45, không xung đột). Commit sửa dở của PREP 270 (`levels.js`) gộp ở `a974ce4e`.
- **Chẩn đoán (từ `reports/build-20261230-u236-L45.md`):** G (x −11.5..3.5) ngã z+ lên A, nhưng A cũ chỉ nằm dưới nửa x− của G (x −11.5..−2.5) → nửa x− chạm mái A, nửa x+ rơi xuống đất → thân/chân G xoay và lăn +x sang K.
- **Đổi gì:** `U45` A `x −7 → −4.5`, `hx 4.5 → 4.0` (x −8.5..−0.5, G chìa 3 m mỗi bên… x− 3 m / x+ 4 m). Web `check.js 45` exit 0, fails []: đứng yên 0 (drift 0.003), plan 99.9 %, far 17.3, occ45 web 4/6 y như PREP 269. Xuất lại `L45.json` (`7d30c60c`, `.meta` giữ guid `47edf83c`); so với bản 47edf83c chỉ khác `blocks` (A) + `links` (bond A), không đổi plan/TNT 30/keep/group G.
- `play.cs` không đổi (đợt L45 `{0..5},{6..9}` và mode K/N/U đã có ở ws-unity).
- **Lượt build kiểm trong Unity:** refresh_unity(force) + restart Play; Console 0/0; Map hết L44 → L45 → "New Levels Soon".
  1. Lời giải mẫu (S) **10/10 WIN, 0 OOPS** — bài đã FAIL (3/10). Xem ảnh giữa đợt 1: chân G có còn bật +x không.
  2. Bẫy K (x+ [z+]+[z−] 3+3) vẫn ≥ 5/5 OOPS (A dời +2.5 m không chạm phía K).
  3. N/U: G đứng. Đứng yên 10 s 0 bond. Khung Plan 1080×1920 x 0.05–0.95 y 0.10–0.90. `m6phys 45:S` ≥ 6/6 tipped, footSlideMax < 1.5. `m6gate` exit 0. Chơi 3 lượt (TESTER §3).
  - **Nếu vẫn OOPS:** (a) `gwall` G bỏ `x+` (chỉ `z+`) — mảnh kính x+ văng sang K; (b) `gh 10 → 8` hoặc `pw 2.0 → 2.4`; sửa ở `levels.js`, build/check/xuất lại như dưới (tối đa 2 vòng), không đạt thì `git rm` L45 lại như 22:4x.
- Lệnh: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/game-u45.html 45`; `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/levelgen/check.js /tmp/game-u45.html 45`; xuất: cùng env + `EXPORT_OUT=/tmp/exp45d node unity/tools/export-levels.js /tmp/game-u45.html 45` (script ở `unity/tools/`, không phải `levelgen/`).
- Máy ảo (PREP 271): L17 thuong / L18 gioi / L19 moi / L20 thuong đều WIN lượt 1 (100/100/94/98 %; dư 12/9/2/18 TNT). L20 Boss thắng đợt 1 chỉ 12/30 TNT (dễ hơn L18 Hard). L19: vòm Net mất sau đợt 1, không báo. 1 dòng bugs.md: hộp thoại ANR "isn't responding" trên thẻ thắng L16 (có thể do máy ảo chậm). Kế tiếp vòng 1 từ L21 (vai gioi). Đã trả máy.

## 2026-12-30 PREP (272): U-256 phần (2) — thẻ thua nói nhà còn đứng + vòng sáng khi Hold to See
- STATE (ws-unity): `commit_awaiting_verdict: 35de9475` → KHÔNG gộp ws-unity; chỉ gộp `cg-good-20261230-230503-65261-7481` (không xung đột). Lưu ý: wt còn `7d30c60c` (thêm L45.json) nhưng ws-unity đã `git rm` sau đó → gộp không đưa L45 lại.
- Chẩn đoán tĩnh: L1 `plan` = 2 TNT (A blk 7, B blk 93), tutor chỉ A rồi B rồi BLAST. L2 `plan` 8 TNT trên 4 nhà (A 1,2 / C 69,71 / D 92,94 / B 41,44) nhưng **tutor L2 chỉ chỉ plan[0], plan[1] (đều nhà A) rồi BLAST** (`Game.cs` Lessons, lesson2) → B/C/D không được chỉ: khớp "luôn còn 1 cánh nhà nhỏ". Chưa sửa tutor (cần tái hiện bước (1) trên Unity trước).
- **Đổi gì (`97cc4d70`):** `Game.Lose` khi `reason == null` (hết TNT, không OOPS) gọi `StillStanding`: theo `bid`, khối không anchor/keep/prop, đứng (`Sim.Standing` + chưa bị hạ xuống đất như `Score`) ≥ 50 % khối lượng nhà → nhà đứng nhiều nhất. Có → thẻ thua thay `ftip` bằng "One building is still standing." (1 nhà: "The building is still standing."); giữ Hold to See → `Tutor` không dim, không tay (`noHand`), tự huỷ sau 1.5 s (`life`), vòng bao hộp chiếu màn hình của phần còn đứng (radius 40–260). Thả tay / thẻ huỷ → tắt vòng. `Tutor` nay huỷ Texture2D + Sprite vòng ở OnDestroy (trước đây rò mỗi lần Make). `Overlays.Lose` thêm 3 tham số tuỳ chọn cuối (`standLine, onSeeDown, onSeeUp`): `bench/iap.cs` không đổi.
- **Lượt build kiểm trong Unity:** compile 0 lỗi/0 cảnh báo; `bench/iap.cs` OK; m6gate 0.
  1. (1) của U-256: L1 làm theo tay chỉ, thêm 2 TNT vào tháp lớn → thua ~70 %? L2 theo tay 2 TNT nhà A + BLAST, rồi tiêu hết TNT → nhà nào còn? Ghi số.
  2. Thẻ thua L1/L2 khi còn nhà: dòng chữ đúng, không tràn ở 1080×1920 và 1320×2868; giữ Hold to See: vòng hiện đúng nhà còn đứng, mất sau 1.5 s hoặc khi thả; OOPS (L15+) không đổi; thua mà không nhà nào còn ≥ 50 % → vẫn hiện `ftip` như cũ.
  3. Console 0/0, không vòng sót sau Try Again / Home / Rescue.
  - Sau đó (3): 10 lượt vai mới L1, L2 (TESTER). < 9/10 → sửa tutor L2 chỉ thêm 1 TNT ở nhà khác trước BLAST hoặc thêm TNT (L1 ≤ 6, L2 ≤ 12) trong JSON, đo lại.
- Phần nhìn vòng sáng (viền nhà thật thay vòng tròn) → Gemini sau khi PASS.

## 2026-12-30 PREP (273): U-257 bước L33 — hard7, TNT 15, tên mới
- STATE (ws-unity): `commit_awaiting_verdict: none` → gộp `cg-good-20261230-234320-65261-6016` (không xung đột). U-256 phần (2) đã chuẩn bị ở PREP 272 (`97cc4d70`, xem trên), chưa có lượt build.
- **Đổi gì (`41d1567c`, chỉ `L33.json`, sửa tay 3 chỗ, L33 không có trong `levels.js`):** `rules {}` → `{"hard7":true}` (`LevelData` chỉ xét `Has("hard7")`; L33 không có khối cờ hard7 nên `Sim.Score` tính thuần khối lượng đã xuống đất, bỏ phần chiều cao → cột bê tông 4.46 m không còn giữ trần 83.12 %); `stock.tnt` 12 → 15; `name` "Shell Hall" → **"Shell Pier"** (trùng L22). **Tên phải còn chữ "Shell":** `CityBackdrop.cs:2405` chọn skin mái L33 bằng `slot == 33 && name chứa "Shell"`; không đụng file art. `m6gate` exit 0 (tĩnh).
- Cố ý chỉ làm L33: U-257 làm từng level, các level khác (L35 → L32 → L36 → L34 → L31) để lượt sau, không gộp chưa đo.
- **Lượt build kiểm trong Unity (sau U-256 theo thứ tự QUEUE, hoặc cùng lượt nếu Lead cho):** refresh_unity(force) + restart Play (JSON được cache).
  1. Thẻ trước màn/Map hiện "Shell Pier", cảnh L33 vẫn có mái/HVAC của U-192 (skin chạy), L22 không đổi.
  2. Lời giải mẫu `plan` (3 TNT) + sập phẳng: điểm ≥ 85 % (research: 98.9 % mass → WIN); in `Score` trước/sau để ghi số. Đứng yên 10 s 0 bond; khung Plan đủ.
  3. 10 lượt mù 3 vai (TESTER): cần ≥ 85 % thắng, không vai nào 0 thắng. TNT hiển thị bắt đầu 15.
  4. Nếu hard7 làm màn quá dễ (thắng ở đợt 1 với ≤ 5 TNT ở mọi vai): vẫn đúng bậc Nghỉ ở vị trí 34 (`plan-3010` report dòng 163, dải 85–95 %), ghi số, không tự hạ TNT.
- Máy ảo (PREP 273): L24 gioi WIN 100 % đợt 2 (đợt 1 TNT trên tầng kính thấp → 0 %, không vỡ gì), dư 12/24 — Hard thắng lượt đầu dư 50 %; L25 moi WIN đúng 85 % (nhà gạch phải còn khung cột + mái), near-loss. Không lỗi mới. Kế tiếp L26 vai thuong. Đã trả máy.

## 2026-12-31 PREP (274): U-257 bước L35 — lõi A đổ theo vỏ, TNT 28
- STATE (ws-unity): `commit_awaiting_verdict: c1a387c3` (U-256 + L33 chờ Gemini chấm) → KHÔNG gộp ws-unity; chỉ gộp `cg-good-20261231-000545-65261-23240` (không xung đột).
- **Chẩn đoán tĩnh (Python trên L35.json, công thức `Sim.Boom`: dmg 260 × (1 − d/3.8)^1.1, armor 0):** TNT dính mặt ngoài một tấm `cpan` tầng trệt (chỗ người chơi chạm được) gây cho 2 cột hai bên: F 210–214, R 163–166, D 177–179 (cột `concrete` hp 130 → vỡ), nhưng **A chỉ 140 (tấm mặt dài) / 176 (tấm hông) trên cột `rc` hp 220 → không vỡ**. Khớp R&D: sau `L.plan` A còn 30.5 % (73/85), A = 35.7 % điểm, 0/8 cột `rc` chạm thẳng được. Phần R còn 13–20 % do **2 cột trong** `i 99/100` (x ±2.5, z 0), không nằm sau tấm nào, TNT từ ngoài không tới (> 3.8 m).
- **Đổi gì (`299aa8a8`, chỉ `L35.json`, sửa chuỗi không định dạng lại):** 8 khối `rc` (A tầng trệt) `hp 220 → 130` + `materials.rc.hp 220 → 130` (`rc` chỉ dùng ở đó; `kwin` hp 220 giữ nguyên); `stock.tnt 24 → 28`. Không đổi khối/links/plan/tên/luật (`hard7` giữ). `m6gate` exit 0. Màu `rc` vẫn tối hơn (không thêm HP ẩn, chỉ bớt).
- **Lượt build kiểm trong Unity (sau khi L33 PASS):** refresh_unity(force) + restart Play.
  1. HUD TNT 28. Đứng yên 10 s 0 bond (cột A yếu hơn: xem tháp A 22 m có tự sụp không — nếu có: hp 130 → 170, vẫn < 176 tấm hông, ghi số).
  2. 1 TNT trên mặt ngoài tấm `cpan` A (i 10 hoặc 12, mặt z−5.5 nhìn từ q0 nếu chạm được; không thì tấm hông 14/15) → 2 cột `rc` bên cạnh vỡ? Ghi hp còn.
  3. Lời giải người chơi (chạm qua màn hình, không đặt xuyên vỏ): đợt 1 ~6 TNT vỏ F + R, đợt 2 ~8 TNT vỏ A (+Net) → ghi %, số TNT dư. Nếu được thì cập nhật `plan` theo điểm chạm thật (lượt build, đo trên Unity).
  4. 10 lượt mù 3 vai (TESTER): mục tiêu **3–5/10 thắng, thua sát là chính** (L35 Khó); OOPS ≤ 2/10.
  - **Nếu < 3/10 vì R còn đứng:** bỏ 2 cột trong R `i 99, 100` (xoá khối + links + đánh lại chỉ số, cập nhật `plan` i và `counts`) — làm ở lượt sau, không gộp chưa đo. **Nếu > 5/10 hoặc thắng đợt 1:** TNT 28 → 26 trước, không đụng hp.
- Máy ảo (PREP 274): `emu.sh take claude` → BUSY (gemini đang giữ, tới L29) → bỏ qua, không chờ.

## 2026-12-31 PREP (275): U-257 bước L32 — nhà gạch B ra khỏi bóng S, TNT 15
- STATE (ws-unity): `commit_awaiting_verdict: cc18f5aa` (L35 chờ Gemini chấm) → KHÔNG gộp ws-unity, không gộp tag (wt đã có `cg-good-20261231-003111…` qua relay; `git log ws-unity..HEAD` rỗng trước commit này).
- **Chẩn đoán tĩnh:** camera q0 nhìn từ web +X/+Z (pitch 0.36). Python raycast xấp xỉ (AABB, focusY = 0.44·maxY, D 40/55, mẫu 18 điểm trên mặt +x/+z, bỏ che của chính B) cho **6/13 khối tầng trệt B nhìn thấy** = khớp đo Unity research-20261230-0200 (6/13, 54 % bị S che). Dời B theo (−x, −z) là gần như dọc trục nhìn → khung ngang gần như không đổi (x−z chỉ dịch −1 m). dx −4, dz −3 → **13/13** (dx −4 riêng: 10/13). Script ở `/tmp/l32sim/occ2.py` (không commit).
- **Đổi gì (`32b32d25`, chỉ `L32.json`, ghi lại bằng json compact, round-trip giống hệt trước khi sửa):** 28 khối `bid B` (i 106–133) `p`/`spawn` x −4, z −3 (web); `groups[B].c` −10.4,−3.65 → −14.4,−6.65; `plan` i 108 → p [−17.3, 1.1548, −3.85]; `stock.tnt` 13 → 15. Links là anchor cục bộ, 0 link nối B với toà khác → không đổi. B cách A 3.9 m (x), cách S ≥ 2.7 m. C không đổi (mất đối xứng trái/phải, chấp nhận). `m6gate` exit 0.
- **Lượt build kiểm trong Unity (sau khi L35 xong):** refresh_unity(force) + restart Play (JSON cache).
  1. HUD TNT 15. Đứng yên 10 s 327/327 bond. **Khung Plan 1080×1920**: x 0.05–0.95, y 0.10–0.90 (trước: x 0.237–0.935 — mép phải sát, ghi số mới). Bãi/backdrop không cắt B (CityBackdrop tự lấy lotR theo khối; tấm pad vuông ±21.2 m quanh (0, 3.75) vẫn phủ góc B −19.6/−11.45).
  2. Raycast q0 như research §3.3: khối tầng trệt B (y < 4 m) nhìn thấy ≥ 11/13 (ghi số).
  3. `L.plan` 5 TNT → WIN (trước 100 %), ghi %.
  4. 10 lượt mù 3 vai (TESTER), mục tiêu QUEUE **8–9/10**. Nếu ≥ 10/10 dư nhiều TNT ở mọi vai → TNT 15 giữ (luật ≥ 15), ghi số. Nếu < 8/10 vì B vẫn còn → xem ảnh lúc dừng, đo lại che (có thể A che từ q0 sau khi dời — mô hình nói không).
- Kế tiếp U-257 sau L32: L36 (TNT 21 → 24, gom khối) → L34 → L31.
- Máy ảo (PREP 275, bản 105): L33 gioi lượt 4 **WIN 99 %** đợt 2 dư 4/12 (4 cột mặt dài → 72 %; nhà gỗ + mảng tường xám đứng cạnh → 99 %; 3 lượt trước của gemini kẹt 82–83 % vì mảng tường đó còn). L34 moi WIN 97 % đợt 1 dư 6/13 (đúng bậc nghỉ). L35 thuong LOSE 55 %, gioi LOSE 42 %: vỏ ăn hết đợt 1 (9–10 %), tháp A không chạm được từ góc nào (góc thấy A thì 2 nhà xanh kẹp) — đúng chẩn đoán PREP 274. Không lỗi mới. Kế tiếp: L35 vai moi lượt 3. Đã trả máy.

## 2026-12-31 PREP (276): U-257 L35 vòng sửa 2 — bỏ 4 cột lõi nhà hát R
- STATE (ws-unity): `commit_awaiting_verdict: none`, last FAIL (L35 `cc18f5aa`, U-257 fails 1) → gộp `cg-good-20261231-003111-65261-24245` vào wt, không xung đột. wt còn `299aa8a8` (rc 130 + TNT 28, chưa vào ws-unity vì bị trả về cg-pre) → giữ, theo hướng Supervisor "sửa tiếp trên bản rc 130 + TNT 28, mỗi lần một thứ".
- **Chẩn đoán:** chấm `cc18f5aa` 0 Net 0/7, 5 lượt hết TNT 72–82 %, "nhà hát giữa (R) còn đứng / tường cuối nhà giữa còn đứng". R = 29.7 % điểm. R có 4 cột lõi `concrete` 0.9 m (i 99/100 tầng trệt, 131/132 tầng 1, x ±2.5 z 0) cách mọi tấm vỏ ≥ 4.85 m > bán kính 3.8 → TNT từ ngoài không tới; lượt chơi 30/12 cũng ghi "trụ lõi hội trường cực dày chặn ở 67 %", "6 TNT vào 4 cột lõi vẫn 73 %". Cột lõi + hàng cột sau (z −4.58, chỉ chạm từ q2) giữ sàn thép a1mdC/a1lite khi hàng trước gãy.
- **Đổi gì (`fe184e69`, chỉ `L35.json`, json compact round-trip giống hệt):** xoá khối 99, 100, 131, 132 + 26 links nối chúng; đánh lại chỉ số (i > 99 −2, i > 131 −4); `plan` i → [3,5,89,91,93,95,149,151,163,258,260,264] (đã kiểm cùng khối/p cũ); `counts` 362 khối / 815 links, kd 664 (cột không có decor). Không đổi rc 130, TNT 28, plan p, tên, luật, keep. `m6gate` exit 0; `gate0 all` 43/43. `bench/l35.cs` chọn theo bid → không phải sửa.
- **Lượt build kiểm trong Unity:** refresh_unity(force) + restart Play (JSON cache).
  1. Console 0/0; HUD TNT 28; **đứng yên 10 s 815/815 bond** — sàn 103/104 (giữa, nay chỉ treo bằng bond thép sàn–sàn + cột 92/93/124/125) không võng/rơi. Nếu tự sụp: trả lại 2 cột tầng trệt (chỉ bỏ 131/132), đo lại.
  2. Khung Plan 1080×1920 không đổi (R không đổi vỏ).
  3. Lời giải H (`bench/l35.cs` F+R rồi A+Net) → ghi %; thêm: 3 TNT vỏ trước R + 2 vỏ hông → R còn bao nhiêu % (trước: kẹt).
  4. 10 lượt mù 3 vai, **đo riêng 0 Net và 1 Net** (Supervisor). Mục tiêu 3–5/10 thắng, thua sát; OOPS ≤ 2/10. Nếu > 5/10 hoặc thắng đợt 1 → TNT 28 → 26. Nếu OOPS thành kiểu thua chính (R đổ không còn cột lõi có thể đổ ngang sang bệnh viện z −5.5): xem hướng (a) báo cáo build L35 (thu R x ±7.5 → ±6.5) ở vòng sau; TESTER: vòng sửa này là vòng 2 → không đạt thì NEEDS_REVIEW cho Khai.
- Máy ảo (PREP 276, bản 105, chưa có sửa nào): L35 moi lượt 3 LOSE 60 % (đợt 2: vỏ cánh giữa R rơi hết mà sàn **vẫn đứng trên cột trong** 39 % — ảnh `run/emu/shots/c-046`, đúng chỗ `fe184e69` bỏ; phải đánh thẳng 8 TNT vào cột trong mới đổ). L35 thuong lượt 4 (Strike) OOPS ở 82 %: R đổ đợt 2 (57 %), 9 TNT chân trước tháp A → A sụp tại chỗ, tràn mép phải lên bệnh viện (`c-057`) = đúng chẩn đoán OOPS của build L35. → Sau khi bỏ cột lõi, R hết là nút chặn, **OOPS ở đợt A sẽ thành kiểu thua chính**; lượt build nên đo luôn hướng (a) (thu R) hoặc cho A ngã +z (chân sau A rc 130 → mạnh hơn chân trước?) nếu OOPS > 2/10 — mỗi lần một thứ. 1 dòng bugs.md (Strike nuốt chạm). Kế tiếp máy ảo: L35 gioi lượt 5 (có thể dùng booster). Đã trả máy.

## 2026-12-31 PREP (277): U-257 bước L36 + L34 (chuẩn bị, chưa đo Unity)
- STATE (ws-unity): `commit_awaiting_verdict: 1e94682a` (L35 vòng 2 + L32 chờ Gemini chấm) → KHÔNG gộp ws-unity; gộp `cg-good-20261231-032921-65261-15831` (U-267/U-268 art, không xung đột).
- **L36 Harbour Crane (`1a13ac81`, chỉ `L36.json`, json compact round-trip giống hệt):** chẩn đoán: 8 toà rời rải x ±26 m; F/G (15.3 % điểm mỗi toà, cao nhất) cách mọi toà > 6 m (AABB 3D bỏ tấm `base`) → không ăn lây; lượt mù 30/12 thua 56–70 % đều "sót 1 kho / 6–7 toà rải rộng". Đổi: 38 khối F `p`/`spawn` x +7 z −2 (web), G x −7 z −2; `groups[F/G].c` → (∓16, 2); `plan` i 202/204/240/242 dời theo; `stock.tnt` 21 → 24. D/E không dời (đã cách B/C 1.8 m, có 4 link B–D/C–E). Khe mới B–F = C–G 2.15 m, A–B 2.6, S–B 5.8; bề ngang khối ±26 → ±20 m (khung to hơn). Tấm `base` F chồng mép tấm B (đã có kiểu chồng A–B từ trước). `m6gate` 0.
- **L34 Rivet Depot (`032c35c9`):** chỉ `stock.tnt` 13 → 15.
- **Lượt build kiểm (sau khi L35/L32 có chấm):** refresh_unity(force) + restart Play.
  1. L36: HUD 24; đứng yên 10 s 596/596 bond; tấm nền F/B chồng có nhấp nháy (z-fight) không — có thì báo Gemini/CityBackdrop, không đổi vật lý. Khung Plan 1080×1920 x 0.05–0.95, y 0.10–0.90 (ghi số, trước/sau). `L.plan` 12 TNT → WIN?
  2. L36: 10 lượt mù 3 vai, mục tiêu **≥ 9/10** (màn Nghỉ, mở Thép ở vị trí 33). Nếu vẫn < 9/10 vì sót toà xa: dời D/E (x ±2.5, z −1.5 → cách B 1.5 m) vòng sau.
  3. L34: HUD 15; mù 10 lượt, mục tiêu ≥ 85 % (trước 10/10 với 13).
- **L31 Star Dome (`git log -1 L31.json`, json compact round-trip giống hệt):** chẩn đoán (raycast AABB, cam q0 web +X/+Z, pitch 0.36, D 55, như PREP 275): hàng trước D-B-A-C-E phủ kín trục ngang màn hình u = (x−z)/√2 từ −16.8 tới +16.8 → F (u +2.8, sau vòm A) chỉ lộ phần trên (0.66 khối lượng nhìn thấy, tầng trệt 2/8 khối), G (u +15.6, sau E/C) **0.0**. Đổi `yaw` không giúp (CameraRig làm tròn 90°, mở màn luôn chéo; yaw ±90 làm A/B hoặc F khuất). Đổi: F x −13 z +20 → tâm (−22, 7) (trước-trái, cách D 1.5 m), G x +13 z +6 → (22, −7) (cách E 1.5 m); 38+38 khối p/spawn, `groups.c`, `plan` i 221/223/259/261 dời theo. 0 link F/G nối toà khác. Mô hình sau: F 1.0, G 0.79, A/B/C/D/E không tụt (0.92/0.68/1.0/0.91/1.0). **Giá phải trả:** bề ngang u ±16.8(+4) → ±24.6 → khung mở màn rộng hơn ~40 %, toà nhỏ hơn trên màn hình. TNT 19 giữ, `hard7` giữ. `m6gate` 0.
- **Lượt build kiểm L31:** HUD 19; đứng yên 10 s 638/638; **khung Plan** (ghi số, toà to bao nhiêu px so với trước); raycast q0 F/G tầng trệt nhìn thấy (ghi số); `L.plan` 14 TNT → WIN?; 10 lượt mù 3 vai, mục tiêu **8–9/10**, vai mới không xoay vẫn phải thấy 2 tháp xám. Nếu khung nhỏ quá (chạm được nhưng toà < ~60 % bản cũ): thay bằng chỉ dời G (F giữ sau vòm) rồi đo lại — mỗi lần một thứ. Vị trí mới 37 (plan-3010 đường B) không đổi gì ở đây.
- Máy ảo (PREP 277): `emu.sh take claude` → BUSY (gemini đang giữ, tới L37) → bỏ qua, không chờ.

## 2026-12-31 PREP (278): U-261 chào gói đúng lúc + nhóm N1–N7 (code, chưa compile)
- STATE (ws-unity): `commit_awaiting_verdict: db5b2f8a` (U-257 L32/L36/L34/L31 chờ Gemini chấm) → KHÔNG gộp ws-unity; wt đã có `cg-good-20261231-032921…`. U-257 hết bước PREP được, U-258 "sau U-257" → làm U-261 (ready, không phụ thuộc).
- **`aeda3ece` Next qua Home:** `Game.Win` — thắng LẦN ĐẦU L10/L20/L30 (`Economy.NextViaHomeLevels`, `OfferConfig.NextViaHome`) thì Next = `GoHome(0,false)` → "AREA N COMPLETE!" (areaPending có sẵn) rồi `OnHome` chọn Starter/Builder/Master. Nhãn nút vẫn "Next Level". Không đổi điều kiện mở gói (Starter afterLevel 9, Builder 20, Master 30).
- **`a3d6ee86` nhóm + trần (số trong `Economy.cs` khối U-261, OfferConfig đọc lại):**
  - `OfferState` thêm trường (save cũ = 0/false, không migrate): piggyAsked, firstDay/lastSeenDay, popSess/popDay/popsToday, backDay/noSellSess, freeRescueUsed, loseLv/nearN, losePack*. `OfferCtx` thêm sess, livePays/lastPayT/paidUsd (đọc `shop.txn` "live:<sku>:<unix>#…" ở `Screens.LivePays`), buying (`Store.AnyWaiting` mới).
  - `OnHome` → `PackPopOk`: đang chờ duyệt mua → không; phiên quà quay lại (N7) → không; 1 gói tự bật/phiên; 2/ngày; N5 (đúng 1 lượt mua thật) 72 giờ không tự bật; N6 (≥3 lượt hoặc ≥ $20) cách 3 ngày, còn lại cách 1 giờ như cũ. Heo đất: mời 1 lần khi ≥ 3.000 (piggyAsked, đập heo thì đặt lại) + khi đầy như cũ.
  - Thẻ thua: `NoteLoss` (chuỗi thua sát ≥ 70 % cùng màn), `FreeRescue` (N1: 1 lần/đời, L5+, ≥ 70 %, không OOPS, còn cứu được; tính là đã dùng khi HIỆN), `Rescue(ref s, …)`: gói chỉ khi ≥ 70 %, không ở `RescuePackOffLevels` {32,33,35,36}, không ở phiên N7, tối đa 2 thẻ có gói/phiên, 4/ngày; từ lần thua sát thứ 2 liên tiếp cùng màn: Mega $5.99 trang đầu. `NoteWin` xoá chuỗi.
  - `Overlays.Lose` thêm `freeRescue, onRescueFree` (tham số cuối, mặc định false): Step 1 nút xanh "Free +N TNT" (icon TNT, không quảng cáo, không giá) đứng trước mọi nhánh khác; `Game.RescueFree` → `DoRescue(true,"free")` (analytics via "free", không trừ xu).
  - `App.Start` → `BackGift()` sau Studio: `OnSession` (vắng ≥ 3 ngày, ≥ 1 level đã thắng, ≤ 1 lần/14 ngày) → +200 xu + 1 booster đầu tiên đã mở, toast "Welcome back! +200 Coins + 1 Ball", PayFly; phiên đó không tự bật gói, thẻ thua không gói.
  - **Lệch so với phiếu (ghi cho Lead):** gói ở thẻ thua quá trần thì **ẩn hẳn** (phiếu: "thu thành một dòng"); chưa làm N6 đổi thứ tự Shop và "bấm đóng cùng gói 2 lần"; N3b/N4 dùng luồng có sẵn (Net khi OOPS, gói xu nhỏ nhất khi thiếu xu). L32/L36 nếu PASS ở lượt chấm `db5b2f8a` thì bỏ khỏi `RescuePackOffLevels`.
- **Lượt build kiểm trong Unity:**
  1. Compile + Console 0/0 (C#: `in`/`ref` struct field `ref Save.D.shop.offer`, `Array.IndexOf`). `tools/bench/iap.cs` vẫn OK (Overlays.Lose dùng tham số mặc định).
  2. `tools/bench/u261.cs` (execute_code, logic thuần, không đụng save) → `OK 34`. FAIL dòng nào thì sửa logic, không sửa số mong đợi trừ khi bench sai.
  3. Save giả (backup PlayerPrefs trước, trả lại sau): (a) level 9, thắng L10 → Next → Home: AREA 1 COMPLETE rồi Starter; (b) level 19 có Ball+Net, thắng L20 → Builder (Starter done); (c) thẻ thua L12 ở 75 % → 2 trang gói; 65 % → không gói; L33 75 % → không gói; (d) save mới level 4, thua L5 ở 72 % → nút "Free +3 TNT", bấm → +3 TNT chơi tiếp, coins không đổi; thua lần nữa → không còn nút free; (e) `shop.offer.lastSeenDay` = hôm nay − 4, restart Play → toast Welcome back, +200 xu, không gói tự bật. Ảnh thẻ thua (c)(d).
  4. Không quá 1 gói tự bật/phiên: về Home 3 lần trong 1 phiên với gói đến hạn → chỉ 1 thẻ.
  5. m6gate 0.
- Máy ảo (PREP 278, bản 105, vòng 2): Home tự mở Daily Gift ngày 1 (+100), không gói nào tự bật. L36 thuong WIN 92 % đợt 2 dư 2/21 (đợt 1 37 %: 4 toà ngoài sập, còn tháp cam sau + cần cẩu + khối gạch); L34 gioi WIN 90 % ngay đợt 1 dư 4/13 (luật TNT ≥ 15 làm L34 dễ hơn nữa — xem số mù lượt chấm, có thể cần kết cấu chắc hơn nếu > 9/10 thắng đợt 1); L32 moi WIN 87 % đợt 1 dư 5/13, còn mảng tường nhà gạch sau-trái (chỗ B bị S che). Chơi lại level cũ vẫn +20 xu (đúng luật hiện tại). Đã trả máy.

## 2026-12-31 PREP (279): U-270 L35 — script 2 bước (nhà xanh ra xa, vỏ F bằng gạch)
- STATE (ws-unity): `commit_awaiting_verdict: a2015997` (U-257 L31 + U-261 chờ chấm) → KHÔNG gộp ws-unity; wt đã có `cg-good-20261231-032921…`. U-257 đang chờ chấm → làm U-270 (ready, "ngay sau U-257").
- **Không sửa thẳng `L35.json`:** wt đang ở vòng 2 (`fe184e69`), ws-unity đã trả L35 về cg-good (`16c6a5b3`); file một dòng → sửa ở đây thì relay gộp xung đột. Thay bằng `unity/tools/u270_l35.py` (đọc nền `git show fe184e69:L35.json`, chạy lại không cộng dồn; không tham số = ghi lại đúng nền, round-trip giống hệt đã kiểm).
- **Bước `keep`:** 87 khối hai nhà xanh x ±4 m (p + spawn). Khe x: A 2.54 → 6.54 m, R 0.54 → 4.54 m (phiếu: ≥ 3 m). 0 link keep–toà khác. Nhà xanh x ±12.54..±19.86 (trước ±8.54..±15.86) → CameraRig gồm keep sẽ lùi xa (|u| xa nhất ước 19.9 → 22.7, ~14 % rộng hơn).
- **Bước `brick`:** F 48 cột `concrete` (hp 130, armor 0) → `bk` (hp 70, armor 0.1 = hp hiệu dụng 78), 48 tấm `cpan` (60) → `bkw` (40 → 44); vật liệu chép y hệt L4+ (người chơi học gạch ở L4), màu đỏ/cam, `TexKeyFor` tự cho `tx-brick` (không đụng art). Bán kính 1 TNT phá cột: 1.77 → 2.53 m. Bond vẫn concrete → links không đổi. Khối lượng vỏ F 513 → 411 t → F 29.0 → 25.4 % điểm. Sàn F giữ. `m6gate` 0 chặn (keep+brick).
- **Lượt build (sau khi relay gộp, a2015997 đã có chấm):** mỗi lần một thứ, commit riêng `[U-270]`, chỉ L35:
  1. `python3 -I unity/tools/u270_l35.py keep` → refresh_unity(force) + restart Play. Console 0/0; HUD 28; đứng yên 10 s 815/815; khung Plan 1080×1920 (trước all x 0.084..0.934 y 0.256..0.723) — ghi số, toà A/R to bao nhiêu so với trước. Đo mảnh R văng ngang: đánh sập R (bench l35 F+R) → max |x| mảnh R + k% nhà xanh (phiếu: dời 1.5 m trước không đổi OOPS). Nếu nhà xanh lệch khỏi bãi/đường (CityBackdrop lotR tự theo khối) → báo Gemini.
  2. `python3 -I unity/tools/u270_l35.py keep brick` → F đỏ gạch nhìn rõ ở Plan; đứng yên 10 s (F nhẹ hơn, cột yếu hơn: xem sàn a1lite tầng 2–3 có tự sập không; có thì cột góc 0.5 giữ concrete, ghi số); 3 TNT chân F → F còn bao nhiêu %.
  3. 10 lượt mù 3 vai × (0 Net, 1 Net): 1 Net 3–5/10, gioi ≥ moi, thua chủ yếu thiếu % không phải OOPS; m6phys/m6gate. Quá dễ (> 5/10 ở 1 Net) → lùi brick chỉ cho cột (tấm giữ cpan) trước, không đổi TNT 28.
  - Đây là vòng 3 của L35 theo lệnh Khai (U-270), không phải lặp tự ý.

## 2026-12-31 PREP (279) tiếp: U-262 (code, chưa compile)
- **(3) chạm đúp `Game.Tap`:** luật "chạm thứ hai phải trúng TNT chưa nổ" (U-77b, trước chỉ bài học L1) áp cho mọi level: `dbl = dblRaw && onCharge` (onCharge: trúng khối đang mang TNT / cách TNT < 0.8 m, hoặc không trúng khối thì cách TNT trên màn hình < dpMax). Ngưỡng thời gian/khoảng cách giữ nguyên (0.3 s / 24 pt; L1 0.4 s; bài học 0.6 s / 40 pt). Chạm đúp xuống đất trống (không gần TNT) vẫn đặt lại khung (`dblRaw`) — trước đây nếu có TNT thì nổ; nay không nổ. Chạm lại chậm cùng khối vẫn chồng TNT (U-203) như cũ.
- **(1) thẻ thua bước 1:** Play On 900 luôn hiện khi còn cứu được (không OOPS) và có gói xu bán được đủ bù (`Overlays.CoinPackFor`: gói nhỏ nhất `Store.Sellable` có coins ≥ thiếu; thiếu ≤ 900 → luôn Mini 1.000). Bấm: đủ xu → cứu như cũ; thiếu → `BuyInline` gói đó → xu bay vào ví, thẻ làm mới, bấm lại để cứu (KHÔNG tự trừ xu). `lc.rescue` chỉ gán khi đủ xu (bot/bench gọi nút cứu không bị mở mua). Nhánh có quảng cáo: nút phụ vàng cũng luôn hiện. "No Thanks" chỉ còn khi không bán được gói xu và không có quảng cáo.
- **(2) nhắc chuỗi thắng:** `Overlays.Lose(..., int streakN = 0)`; Game truyền `Save.D.shop.streak.count` khi `Streak.LoseLine` khác null (đang có chuỗi ≥ ShowFrom, màn mới, chưa thua chuỗi). Ở bước 1, bấm X / No Thanks / Home lần đầu → hộp `StreakWarn` "Lose your N-win streak?" / "Continue this level to keep it." / nút xanh **Keep It** (đóng hộp, ở lại bước 1) / chữ **Give Up Streak** (đi tiếp đúng việc vừa bấm). Mỗi thẻ thua chỉ hỏi 1 lần; không chuỗi / OOPS / hết cứu → như cũ.
- **Lượt build kiểm (sau U-270 hoặc cùng lượt nếu Lead cho; code tách khỏi JSON L35):**
  1. Compile 0 lỗi (C# 6: không dùng `is T x` mới; có `out var` như code cũ). Console 0/0. `bench/iap.cs`, `bench/u261.cs` vẫn OK (tham số mới mặc định).
  2. Chạm: L5 (hoặc L8) 20 lần đặt nhanh 2 TNT vào 2 khối sát nhau (< 24 pt, < 0.3 s) → 0 lần nổ sớm, đủ 2 TNT; chạm đúp lên TNT vừa đặt → nổ (đủ 5/5); chạm đúp đất trống → khung về mặc định, không nổ. L1 bài học không đổi (bot L1 10/10).
  3. Thẻ thua (ảnh 1080×1920): (a) xu ≥ 900 → Play On như cũ; (b) xu 300, không quảng cáo → Play On 900 hiện, bấm → mua Mini (sandbox) → +1.000, bấm lại → +3 TNT; (c) chuỗi 3 thắng (save giả `shop.streak.count 3`, màn mới) → bấm X → hộp "Lose your 3-win streak?"; Keep It → vẫn bước 1; X lần 2 → thẳng bước 2; Home ở bước 1 cũng hỏi (lần đầu). Không chuỗi → không hộp.
  4. m6gate 0.

## 2026-12-31 PREP (279) tiếp: U-271 Get Safety Net (code, chưa compile)
- `Overlays.Lose`, thẻ OOPS (bước 2): ô nút Net giờ hiện khi `isOops && levelN >= 19 && Boosters.Unlocked("net")` (`showOopsNetSlot`), dựng bằng `buildNet()`: còn Net → y như cũ ("Use Safety Net", "· N owned", gọi `onRetryNet`); hết Net → cùng chỗ, cùng nút teal 292×58, chữ **"Get Safety Net"** / "Protects the blue building · none left", bấm → `GetMore(Boosters.Get("net"), …)` có sẵn (giá/gói không đổi, CoinShortage như cũ). Mua xong → `buildNet()` dựng lại thành "Use Safety Net" + dòng tip "Raise the Safety Net…"; đóng không mua → thẻ OOPS giữ nguyên. Try Again xanh vẫn là nút chính. Không tự mở, không tự mua.
- **Lượt build kiểm:** compile 0; ảnh 1080×1920 + 1320×2868 thẻ OOPS L19+: (a) Net 0 → "Get Safety Net"; (b) bấm → GetMore Net, mua (xu ≥ giá) → xu trừ đúng 1 lần (`TrackCoins` 1 dòng), thẻ thành "Use Safety Net · 3 owned", bấm → chơi lại có Net; (c) GetMore đóng X → thẻ còn nguyên, Net 0, chuỗi không mất; (d) còn Net → như cũ; (e) L < 19 → không ô Net. Thiếu xu → CoinShortage → mua xu → GetMore mở lại → mua → nút thành Use.
- Máy ảo (PREP 279, bản 105, vòng 2): L31 thuong WIN 98 % đợt 2 dư 5/19 (đợt 1 65 %: hàng trước đổ thì 2 tháp xám sau lộ ra — với vai thường F/G sau vòm không làm kẹt; U-257 dời F/G vẫn nên đo khung). L37 gioi WIN 96 % đợt 3 dư 4/24: đợt 1 bảy TNT dọc tầng trệt kính → 0 %, không vỡ, không vết cháy (1 dòng bugs.md, cùng kiểu DG-3); chồng ×3 hai góc → tháp ngã trái ra khỏi bãi. Đã trả máy.

## 2026-12-31 PREP (280): U-258 bước 1 — danh sách thứ tự level, khoá điểm theo slot (code, chưa compile)
- STATE (ws-unity): `commit_awaiting_verdict: 96a1e419` (U-262/U-271 chờ chấm) → KHÔNG gộp. U-257: L33/L32/L36/L34/L31 đã ĐẠT (test-0406/0450/0611), L35 tách sang U-270 (script sẵn, chạy ở lượt build) → U-258 bước 1 không còn phải chờ. Dòng QUEUE U-257 cũ ("đang ở bước L35") nên đổi thành done khi Lead rà.
- **Đổi gì (chơi y hệt trước, `Order = null`):**
  - `LevelData`: `Order` (vị trí → số file; null = mọi Lxx theo số, đúng thứ tự bản 105; slot thiếu file thì đường dừng ở đó), `FileSlots` (file theo số), `Slots` (theo thứ tự chơi, App nạp như cũ), `SlotAt(levelN)`, `IndexOfSlot(slot)`. Không đổi tên JSON; CityBackdrop/Fx vốn chọn theo `L.slot` → không đụng.
  - `Save`: `cv` 6 → 7. Save cv 6 (bản 105): `best`/`bp` khoá chỉ số i → khoá `FileSlots[i]` (khoá ngoài tầm bỏ); `level`/xu/khác giữ nguyên. cv khác 6/7 → xoá điểm như luật cũ.
  - `Game.Win`: `bp` ghi theo `L.slot`. Analytics `level_start`/`level_end` (thắng, thua)/`level_continue`/`prelevel_pick` + `offer_show` (thẻ thua) thêm `slot` (giữ `level` = vị trí).
  - `Overlays.KeepSpriteForLevel`: levelN (vị trí) → `LevelData.SlotAt` rồi mới so `g.L.slot` / `LevelData.Load`.
  - `OfferTiming.Rescue(..., int slot = 0)`: danh sách tắt gói cứu (`RescuePackOffLevels`, tên file) so theo slot khi có; Game truyền `L.slot`. Bench u261 cũ không truyền → như cũ.
  - Không đổi: mốc theo vị trí (lesson L1/L2, Intros/booster mở, gói từ L9, quảng cáo, khu 10 màn, Streak, OfferTiming). Bench/m6gate vẫn mở theo vị trí (`PlayLevel(n-1)`), giống slot khi Order null; bước 2 cần `IndexOfSlot`.
- **Lượt build kiểm:**
  1. Compile 0 lỗi (C# 6; `System.Array` viết đủ vì LevelData không `using System`). Console 0/0.
  2. Play → MCP execute_code `unity/tools/bench/u258.cs` → `OK 18` (save giả cv 6: bp idx 0/30 → slot 1/31, ngoài tầm bỏ, level/xu giữ, nạp lại không dời khoá; Rescue theo slot). Bench tự trả save gốc.
  3. `tools/bench/iap.cs`, `tools/bench/u261.cs` vẫn OK; chơi L1 → L2 qua Next, Home map đúng tên/thứ tự; OOPS L20 vẫn ảnh keep đúng (hospital/school); m6gate 0.
  4. Rủi ro: nếu tập file bản 105 khác tập file bây giờ ở giữa dãy (không phải chỉ thêm cuối) thì ánh xạ chỉ số → slot lệch. Hiện L01–L44 liền nhau, 105 có L01–L36+ → không lệch.
- Ghi cho U-261: L32/L36 đã PASS (0450) → có thể bỏ khỏi `RescuePackOffLevels` (việc U-261, chưa đổi ở đây).
- Máy ảo (PREP 280, bản 105, vòng 2): L38 Hard moi WIN 97 % ngay đợt 1, chỉ 7/26 TNT (3 chân tháp đen + 2+2 hai tháp nhỏ; tháp đen đổ đè đường sau-phải) → khớp U-260 "quá dễ"; L39 thuong WIN 99 % đợt 2 dư 8/26 (đợt 1 31 %: 5 toà trước). Đã trả máy.

## 2026-12-31 PREP (281): U-273 bỏ cứu miễn phí + U-263 booster trước màn +3 TNT (code, chưa compile)
- STATE (ws-unity): `commit_awaiting_verdict: ffe8be84` (U-270 L35 chờ Gemini chấm) → KHÔNG gộp ws-unity; đã gộp `cg-good-20261231-084314-65261-21019` (fast-forward). U-270 đang chấm → làm U-273 (handoff ghi ready), rồi U-263 (ready, "sau U-262" — U-262 done).
- **`649c9ee5` U-273:** xoá `OfferTiming.FreeRescue`, `Economy.FreeRescueFromLevel`/`OfferConfig.FreeRescueFromLevel`, `Game.RescueFree`, tham số `via` của `DoRescue` (chỉ "free" dùng). `Game.Lose` không còn tính free; gói cứu luôn đi qua `OfferTiming.Rescue` (trần cũ). Gọi `Overlays.Lose(..., onSeeUp, streakN: …)` (named arg) → `freeRescue` = false mặc định. Save giữ `freeRescueUsed` (không dùng).
  - **CỐ Ý không sửa `Overlays.cs`** (Gemini U-274 đang làm lại thẻ thua, tránh xung đột): nhánh "Free +N TNT" và 2 tham số `freeRescue`/`onRescueFree` của `Overlays.Lose` giờ là code chết. Sau khi U-274 PASS: xoá 2 tham số + nhánh `if (freeRescue && !inStep2)` (~dòng 1923) và `freeRescue ||` ở `hasInitialStep1`/`canShowStep1` — hoặc ghi cho Gemini bỏ luôn khi dựng thẻ mới.
  - Bench `u261.cs`: ca N1 thay bằng "no FreeRescue" (reflection: không còn method/const) + "first near loss L12 packs" = `2 usedFalse`. Tổng vẫn 34 → mong `OK 34`.
- **`5fc0368a` U-263 (+3 TNT, mở ở vị trí 12):**
  - `Boosters.Tnt3` (key `tnt3`, icon `ic-tnt3`, art `art-tnt3` — Gemini đã vẽ ở `198b6df9`), `unlockAt 12`, **không nằm trong `Boosters.All`** (nên không có chip HUD, Shop, Bundle, gói, quà ngày, quà quay lại, Daily Gift). `Boosters.Pick` = [tnt3, wreck, net, sky] cho bảng trước màn; `Boosters.Get` tìm trong Pick. `Economy.PreTnt = 3`.
  - `Intros`: `tnt3` at 12 `unlock` → L12 (Thường) hiện thẻ "New Booster! +3 TNT", "Claim ×2" (+2, bseen). `App.PlayRun`: claim xong → `game.PrePaid(["tnt3"])` ngay (stock +3, HUD, toast "+3 TNT!", kho 2 → 1), `Intro("tnt3").f = 1`. Không HUD rebuild/FindForced cho tnt3. L12 JSON không đổi (màn mở không tăng khó). Thử lại L12 (retry) không hiện thẻ nữa.
  - `Game.PrePaid`: `tnt3` trừ 1 kho, `stock += PreTnt`, không ghi `paid`. Analytics `prelevel_pick` có `tnt3` (cả ở L12 lúc tự dùng).
  - `Overlays.PreLevel` (chỉ Hard/Boss như cũ, `App.PreWants` không đổi): 4 ô, +3 TNT bên trái; mỗi ô nằm trong node `s-<key>` scale 0.9, cách 74 pt (3 ô thì như cũ 96 pt/1.0 — hiện luôn 4). `lvPill` 80 pt khi 4 ô. Hết kho tnt3: badge xanh navy "0", bấm → toast "No +3 TNT left" (KHÔNG mở GetMore: giá chưa duyệt). Bàn tay dạy `pre_tnt3` lần đầu có kho.
  - `QuietGrants` đi qua Pick → save 105 đã qua L12 được +2 tnt3 im lặng lúc mở app.
  - "Next: +3 TNT at Lv.12" (TryNextUnlock) tự có ở L9–11.
- **Lượt build kiểm (Unity):**
  1. Compile 0 lỗi / Console 0 (C# 6: named arg `streakN:` OK; `Boosters.Pick` khởi tạo sau `All` — đúng thứ tự khai báo static).
  2. Play → `tools/bench/u261.cs` → `OK 34`; `tools/bench/u263.cs` → `OK 10` (tự trả save); `tools/bench/iap.cs` OK; `u258.cs` OK 18.
  3. U-273: save giả level 4, thua L5 ở ~72 % → thẻ thua KHÔNG có "Free +3 TNT", có Play On 900 (U-262). Ảnh 1080×1920.
  4. U-263 (save giả, backup PlayerPrefs trước, trả sau): (a) level 11 (đã thắng L11) → Play L12: thẻ +3 TNT, Claim ×2 → HUD TNT = L12.tnt + 3, toast, `bst.tnt3` = 1; (b) thắng/thua L12, chơi lại L12 → không thẻ, TNT như cũ; (c) L14 Hard: bảng trước màn 4 ô vừa khay 298 pt (ảnh 1080×1920 + 1320×2868: không chồng chữ "Ball"/"Tap to Use"/"Net · Lv.19"), bàn tay trên ô +3 TNT; chọn → vào màn TNT +3, kho 0; (d) mở lại L14 bảng: ô +3 TNT "0", bấm → toast, không GetMore; (e) L10 Boss (tnt3 chưa mở): ô khoá "+3 TNT · Lv.12"; (f) save level 20 chưa có tnt3 → restart Play → kho tnt3 = 2 (quiet). Shop/HUD trong màn không có +3 TNT.
  5. Ô 4 tile chỉ là bố cục tạm: nếu chật thì ghi cho Gemini chỉnh phần nhìn (không đổi logic).
  6. m6gate 0.
- Máy ảo (PREP 281, bản 105, vòng 2, L14 Dome Opera Hard 20 TNT, 3 lượt, không booster): gioi LOSE 22 % (xoay 90°, dồn chân tháp), moi LOSE 75 % (thua sát: rải thân tháp → vỏ bong lộ lõi, đợt 2 bốn TNT vào lõi → tháp + vòm sập), thuong LOSE 14 %. Ba nhà trước mất tường tầng trệt vẫn đứng trên cột. Lõi tháp chịu lực chỉ thấy sau khi vỏ bong → kết quả lệch theo may (14–75 %). Ca 75 % đúng chỗ +3 TNT (U-263) có ích; hai ca 14–22 % thì +3 TNT không cứu được. Thẻ thua không có gói (máy ảo không bán). Sau 2 thua bảng trước màn hiện lại (đúng `failN ≥ 2`). Đã trả máy.

## 2026-12-31 PREP (282): U-270 vòng 4 (L35) + U-277 ẩn Net (code, chưa compile)
- STATE (ws-unity): `commit_awaiting_verdict: 5eb2b655` (U-273/U-263 chờ Gemini chấm) → KHÔNG gộp. wt đã có `cg-good-20261231-084314-65261-21019`.
- **`002e218d` U-270 L35 vòng 4** (chấm FAIL `test-20261231-0942`: keep+brick 1 Net 8/10, 0 Net 5/7, 0/17 thua vì thiếu %, F sập 5–6 TNT): `u270_l35.py keep bkcol` = nền `fe184e69` + 87 khối nhà xanh x ±4 m + chỉ 48 cột F `concrete → bk`; 48 tấm F giữ `cpan` (hp 60). So với bản FAIL `ffe8be84`: khác đúng 48 tấm (bkw → cpan) + không còn vật liệu `bkw`; 362 khối / 815 link, TNT 28, target 0.85, keepMax 0.05, hard7 như cũ. F = 26.6 % khối lượng tính điểm (bản FAIL 25.4 %, gốc 29.0 %). JSON đã commit thẳng (L35 ở wt = ws-unity = cg-good trước khi sửa → không xung đột).
- **Lượt build U-270** (một level, commit riêng; Gemini chấm):
  1. refresh_unity(force) + restart Play. Console 0/0; HUD 28; đứng yên 10 s 815/815; khung Plan 1080×1920 (bản FAIL: all x 0.079..0.934 y 0.270..0.700).
  2. Cột F đỏ, tấm kem: nhìn ở Plan vẫn thấy F khác A/R. 3 TNT chân F → F còn bao nhiêu % (bản FAIL: 5–6 TNT là sập hết; mong ~7–9).
  3. Chơi mù 3 lượt (TESTER §3) trước khi nộp; Gemini chơi 10 lượt 3 vai × (0 Net, 1 Net): 1 Net 3–5/10, gioi ≥ moi, thua chủ yếu thiếu %; m6phys/m6gate.
  4. Vẫn quá dễ → bước sau (chưa làm): giữ cpan cho cột góc F hoặc bỏ bk hẳn rồi thử TNT 26, hỏi Lead trước khi đổi TNT.
- **`19e4573a` U-277 ẩn Safety Net ở level không có nhà xanh:**
  - `LevelData.HasKeep` (khối keep không anchor, đúng luật `Sim.keepCount`). Level có: 15, 17, 19, 20, 26, 28, 30, 33, 35, 40 (đúng QUEUE).
  - `Hud.Build`: level không keep → không dựng chip Net. `bi` vẫn đếm Net nên Ball (phải dưới) và Strike (phải trên) giữ chỗ, ô trái trống; `CameraRig.CurrentChipMask` đọc `chips` → hasLeft false đúng hình. `ChipState("net")` tự bỏ qua khi không có chip.
  - `Overlays.PreLevel(..., bool hasKeep = true)`: bỏ ô Net (cả ô khoá "Net · Lv.19"), các ô còn lại dùng `(i - (n-1)/2)·gap` → canh giữa; 3 ô thì gap 96 / scale 1 (như trước U-263), 4 ô 74 / 0.9. `picks.Remove("net")` mỗi lần render; bàn tay dạy và "Select Boosters" chỉ xét ô còn lại. `App.PlayRun` truyền `data[idx].HasKeep`. `Game.PrePaid` vốn bỏ Net khi `keepCount == 0`.
  - (3) gói mời: Net lẻ chỉ được gợi ở chip HUD hết hàng (GetMore), ô bảng trước màn và ô OOPS (U-271, chỉ khi OOPS = có nhà xanh) → cả ba đã hết ở level không keep. Gói cứu thẻ thua (mọi booster đã mở) giữ nguyên theo "không đổi món trong gói". Không đổi giá/kho/Shop/L19/thẻ mở/OOPS.
- **Lượt build U-277** (sau U-270, hoặc cùng lượt nếu Lead cho; code tách khỏi JSON):
  1. Compile 0 lỗi / Console 0 (C# 6: chỉ property + List, không cú pháp mới).
  2. Play → MCP execute_code `unity/tools/bench/u277.cs` → `OK 2` (HasKeep đúng danh sách). `iap.cs`, `u261.cs`, `u263.cs` vẫn OK.
  3. Save giả level 40 (Net, Ball, Strike đã mở, có kho; backup PlayerPrefs, trả sau): L14, L31, L36–L39: HUD 0 chip Net (Ball phải dưới, Strike phải trên nếu đã mở), bảng trước màn Hard (L14, L38…) 3 ô +3 TNT/Ball/Strike canh giữa; ảnh 1080×1920 + 1320×2868. L19, L20, L35: chip Net như cũ, bật được, bảng có 4 ô; Net trừ kho đúng 1 khi BLAST. Kho Net trước/sau không đổi ở level không keep.
  4. Khung camera L31/L36 có thể rộng hơn chút do không còn chip trái (CameraRig keep-out) — đo, ghi số, không FAIL nếu vẫn trong 0.05–0.95 / 0.10–0.90.
  5. m6gate 0.
- Máy ảo (PREP 282, bản 105, vòng 2, 4 lượt): L13 gioi WIN 99 % đợt 1 dư 12/24 (4 TNT chân mỗi tháp; HUD bản 105 có ô Net bên trái dù L13 không có nhà xanh — đúng U-277, ảnh `c-p282-10`). L5 moi WIN 99 % đợt 2 dư 8/22 (silo đổ 67 % đợt 1, kho đỏ mất mái đứng trên chân). L6 thuong LOSE 78 % sau 3 đợt: tường tầng trệt bay hết, tháp và nhà gạch đứng trên cột (như L14); 4 TNT vào cột tháp không đổ, thêm 2 mới đổ. Gợi ý thẻ thua "Drop the tall tower onto the row." đúng chỗ. Đã trả máy.

## 2026-12-31 12:2x BUILD (MERGED=0): U-260 L38 Braced Tower: đo mốc + 2 biến thể, CHƯA nộp (levels.js trả về cũ, L38.json không đổi)
- Đường dựng: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/u260/game-<tag>.html 38` + `EXPORT_OUT=/tmp/u260/<tag> NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/export-levels.js …` (~25 s). Bản `ref` = `L38.json` đang có, trùng từng byte.
- Đo Unity: chép JSON vào `Resources/Levels/L38v.json` (bỏ khi xong), `BotBench.levelRes = "Levels/L38v"; levelResSlot = 38; StartBlind("38", 4, tag)`, Tick(25) xong 12 lượt. Số trong `metrics/bots-runs.csv` tag `u260-base/a/b`.
| bản | T trụ x+ | K cột | moi | thuong | gioi | thua |
|---|---|---|---|---|---|---|
| base (hiện tại) | pw 2.6, ptnt 4 | pw 1.2, pierTnt 3 | 4/4 (15 TNT) | 4/4 (22) | 4/4 (22) | — |
| a | pw 3.2, ptnt 6 | pw 1.6, pierTnt 5 | 1/4 | 4/4 | 4/4 | 75.8, 16.7, 16.9 |
| b | pw 3.0, ptnt 5 | pw 1.8, pierTnt 6 | 2/4 | 3/4 | 4/4 | 72.6, 17.3, 17.0 |
- Cách bot thắng: đợt 1 ~11 TNT rải H/K (K đổ, 15–17 %), đợt 2 ~11 TNT: 5–6 vào trụ T + phần còn lại K → 96–100 %. Bot dồn 11 quả/đợt nên chỉ nâng số TNT/trụ thì thường/giỏi vẫn thắng, còn moi thì **thua xa 17 % (T còn đứng)**: sai dải "thua sát 70–84 %".
- Hướng cho lượt sau (một đòn bẩy mỗi lần): giữ trụ T dễ tìm (ptnt 4–5, có thể dày hơn cho thấy "chỗ dồn bom"), làm phần sau khi T đổ còn thiếu: H không bị T đè hết (H phải có bom riêng) và/hoặc K hai cột cần 2 chồng; mục tiêu lời giải ~22–24/26 để rải thì hết bom ở 72–80 % (T đổ, K/H còn đứng). Cập nhật `sol` (U38w1 hiện là 4 T + 3 + 3 K) theo bản mới. Đã thử `pz` (biến thể /tmp/game-u38b/k4 có trước lượt này): `g7uBraced` không đọc `P.pz`, tức không có tác dụng.

## 2026-12-31 PREP (283–284): U-260 L38 — 4 biến thể để đo trên Unity (L38.json KHÔNG đổi, slot 38 vẫn v3)
- STATE (ws-unity): `commit_awaiting_verdict: none` → đã gộp `cg-good-20261231-121500-42210-24850`. Lượt build 12:2x (`88f14d6a`, ở ws-unity) ghi `g7uBraced` không đọc `P.pz`: đúng, phần đọc `P.pz` nằm ở wt chưa commit; nay đã commit `4ecd7e70` (không `P.pz` = y như cũ, L48 không đổi).
- **Biến thể** (`levels.js` cuối file, `VARIANT=<tên>`; bản web dựng ở `/tmp/u260c/game-<tên>.html`, probe `/tmp/u260c/tools/probe.js`):
| tên | T (tháp 66 m) | H (sàn giao dịch) | K (khách sạn) | lời giải |
|---|---|---|---|---|
| v3 (đang có) | 1 trụ x+ giữa, 4 TNT, đổ đè H | trên đường đổ của T | 2 cột pw 1.2, 3 TNT | 4 + 3+3 = 10/26 |
| **L38h1** (đo trước) | như v3 (dễ tìm) | dời z 7.5 → −2.5 (T đổ xuống đất trống), cột pw 1.4, 3 TNT | cột pw 1.5, 4 TNT | 4 + 3+3 + 4+4 = 18/26 |
| L38hk | 2 trụ x+ (`pz` 3.4), 4 TNT mỗi trụ | như h1 | như h1 | 4+4 + 3+3 + 4+4 = 22/26 |
| L38p2 | 2 trụ | như v3 | như v3 | 14/26 |
| L38k4 | 2 trụ | như v3 | pw 1.5, 4 TNT | 16/26 |
- Số web (vật lý web cứng hơn Unity, chỉ để so; bản gốc web moi 0/4 còn Unity 4/4): h1 riêng T 1 trụ ×4 = 63.6 % (×3 = 0); T+K 75 %, T+H 72.6 %, đủ 99.4 %; H một chồng 6 = 0.3 %, K một chồng 8 = 0.3 % → H, K cần mỗi cột một chồng. hk: T 2 trụ ×4 = 64 (đôi khi một lượt T còn đứng → 9 %: 2 trụ ×4 sát ngưỡng), T+K 75, T+H 73, đủ 99.8. Đứng yên 8 s: 0 link mất, trôi ≤ 0.007 m, cả 4 bản. Bot mù web (4 lượt/vai, gần như tất định): base moi 0 / thuong 4 / gioi 4; p2 0/0/4; k4 0/0/0 (gioi 72 %); hk 0/0/0 (gioi 64); h1 0/4/0 (thuong 100 % trên 26 TNT, gioi 64 %).
- Lý do đo h1 trước: ghi lượt build 12:2x — nâng TNT trụ T làm moi thua xa 17 % (T còn đứng). h1 giữ T như cũ (dễ tìm, 4 TNT, đổ 64 %), phần còn thiếu nằm ở H + K (độ chắc nhìn thấy: cột dày hơn), thiếu một trong hai dừng 73–75 % = dải thua sát. Khoảng dư 8 TNT; Unity mềm hơn web nên có thể còn dễ → khi đó đo hk (22/26).
- **Lượt build (Unity) kiểm:**
  1. Dựng: `VARIANT=L38h1 node unity/tools/levelgen/build.js /tmp/game.html /tmp/u260/game-h1.html 38` rồi `EXPORT_OUT=/tmp/u260/h1 NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/export-levels.js /tmp/u260/game-h1.html 38` (chạy ở thư mục ws-unity; `/tmp/u260/mk.sh` không đọc VARIANT). Bản h1: 76 khối / 140 link như v3.
  2. Đo như 12:2x: chép vào `Resources/Levels/L38v.json`, `BotBench.levelRes = "Levels/L38v"; levelResSlot = 38; StartBlind("38", 4, "u260-h1")`. Mong: thắng 3–5/12, thua 70–84 %, không lượt nào < 50 %. Nếu ≥ 9/12 thắng → đo `L38hk`; nếu moi thua xa (T đứng) → quay về h1 và hạ H/K 1 TNT.
  3. Bản được chọn: xuất đè `L38.json` thật (bỏ EXPORT_OUT), đổi slot 38 trong `levels.js` sang biến thể đó (thay `U38` bằng tham số của nó, cập nhật `pattern`/`sol`), refresh_unity(force) + restart Play; đứng yên 10 s; **khung Plan 1080×1920: H dời sang z −2.5 nên đo lại x 0.05–0.95 / y 0.10–0.90**; ftip "Steel holds. Pile TNT on concrete." vẫn đúng. Chơi mù 3 lượt (TESTER §3) trước khi nộp; Gemini 10 lượt 3 vai.
- Máy ảo (PREP 284, bản 105, vòng 2, 2 lượt): L7 gioi WIN 100 % đợt 2 nhưng dư 0/24 (đợt 1 ba TNT mỗi bệ ống khói chỉ đổ ống phải 14 %, đợt 2 năm TNT mỗi bệ mới đổ hai ống còn lại). L8 Hard moi WIN 99 % ngay đợt 1, 12/22 TNT rải thân tháp (tháp vuông cao gãy đè cả cụm) — Hard quá dễ với người mới ở bản 105 (U-98 cũ: bot mù 0/10 rồi hp×0.75). Đã trả máy.

## 2026-12-31 PREP (285): gộp `cg-good-20261231-124846-42210-15529` + U-264 phiếu kính che lõi (chưa code)
- STATE (ws-unity): `commit_awaiting_verdict: c769d4d7` → KHÔNG gộp ws-unity; đã gộp tag `cg-good-20261231-124846-42210-15529` (xung đột chỉ ở notes-claude.md, giữ cả hai phần: `ef3064e7`).
- U-260: biến thể L38h1/hk/p2/k4 đã sẵn (PREP 283–284, `4ecd7e70`/`4e6730ca`) → việc còn lại cần Unity (đo mù 12 lượt, xem mục PREP 283–284 ở trên). Lượt build Claude làm U-260 trước.
- **`4f8f51a4` U-264 phiếu** `unity/levels-gd/U264/1-GD-SPEC.md`: kính = khối `glass` thật (hp 14) **cách lõi khe 3.0 m** (nổ không có che chắn: kính sát lõi thì vô dụng; bảng sát thương lên lõi theo khe/chồng ở §1), vẽ trong suốt (Gemini), chạm vào kính → TNT trên kính (U-122 đã đúng, không sửa luật chạm). Thùng đỏ cháy trong 3.7 m → L43 cần g 4.0 ở mặt z+ T1. L45: G 2×2 trụ (hết xoay sàn), K ra sau x+, sảnh kính 4 mặt. L50 Boss phiếu đủ mục. Rủi ro: L43 đã PASS → đề xuất thay bằng L44 cho Lead chọn (§6).
- Bước kế (PREP, web): `g7uPilotis P.gcov` + bộ chọn `<bid>:gcov` + check "bom lên kính 1 đợt → lõi đứng" — làm sau khi U-260 có số Unity (một việc level mỗi lần).

## 2026-12-31 14:2x BUILD (MERGED=3, chỉ tài liệu U-264): U-260 L38 đo Unity h1 / hk / h2 — CHƯA nộp (L38.json + slot 38 vẫn v3)
- Cách đo như 12:2x, thêm: đặt `App.data[37]` = `LevelData.LoadRes("Levels/L38v")` (reflection) để camera mở màn đúng bản thử; `refresh_unity(force, assets)` trong Play đủ để nạp lại L38v. File thử đã xoá. Số ở `metrics/bots-runs.csv` tag `u260-h1/hk/h2`. Console 0/0, đứng yên 0 chết cả ba.
| bản | moi | thuong | gioi | thua |
|---|---|---|---|---|
| h1 (T 1 trụ, H z −2.5 pw 1.4 ×3, K pw 1.5 ×4) | 2/4 | 3/4 | 4/4 | 16.6, 17.2, 17.2 (T đứng) |
| hk (T 2 trụ pz 3.4) | 4/4 (2 lượt chỉ 3–4 TNT → 95 %) | 4/4 | 4/4 | — |
| h2 (= h1, H ×4, K ×5; mới thêm vào levels.js) | 1/4 | 4/4 | 4/4 | 0.6, 8.6, 9.3 (moi rải đều, không gì đổ) |
- Đọc số: trên Unity, T đổ là ~100 % (gioi 11 TNT đợt 1 → 91 %; thuong đợt 2 → 94–100 %) dù H đã dời khỏi đường đổ → H/K không tự giữ được phần còn lại; tăng TNT trụ H/K chỉ làm moi thua xa hơn, thuong/gioi không đổi. hk dễ hơn hẳn: 2 trụ pz 3.4 yếu hơn 1 trụ giữa (moi 3 TNT ở góc mở màn → 95 %) — bỏ hướng 2 trụ.
- Kiểu thua có hai loại, cả hai sai dải: (a) T còn đứng 0–17 % (moi rải đều tầng trệt, không chồng 4 lên trụ x+); (b) không có ca 70–84 %.
- Hướng cho lượt sau (một đòn bẩy, cần PREP web trước): (1) tách xa H/K khỏi T (không chỉ đổi z của H; đo xem cái gì kéo H/K đổ khi T ngã: va chạm hay link nền) để T đổ ≈ 60–65 % như web; (2) chỉ khi (1) đúng mới chỉnh TNT trụ H/K; (3) để moi tìm được trụ T: trụ x+ cần thấy rõ từ góc mở màn (moi "3v0=0" rồi xoay sang v3/v2). Nếu (1) không làm được trên Unity thì đề xuất Lead nhận L38 ở mức Thường/Khó-nhẹ (U-260 "Xong khi" không đạt bằng chỉnh số).

## 2026-12-31 PREP (286–287): gộp `cg-good-20261231-142238-64293-5160` + U-260 biến thể L38s (H/K tách khỏi T, chưa đo Unity)
- STATE (ws-unity): `commit_awaiting_verdict: none` → gộp tag `cg-good-20261231-142238-64293-5160` (`5edbf626`; xung đột levels.js + notes, giữ cả hai phần: L38s của PREP 286 + L38h2 của lượt build 14:2x).
- **`ec1986aa` + commit này: `VARIANTS.L38s`** (cuối `levels.js`; slot 38 vẫn v3, `L38.json` không đổi): T như v3 (1 trụ x+ ×4, đổ +x dọc z 2.5..12.5). H dời (−6, −9), đổ −z (cột mặt z−, ×3 mỗi cột); K dời (7, −8), đổ +x (cột mặt x+, ×4). Cả hai cách dải đổ của T 7.5 m, H x −10..−2 / K x 3.5..10.5 cách nhau 5.5 m. Lời giải 4 + 3+3 (`H:z-`) + 4+4 (`K:x+`) = 18/26.
- Web (`/tmp/u260c/game-L38s.html`, probe/check/blind): đứng yên 0 (trôi 0.007), far 18.3 (pad r 18 + 0.5 → đạt) / farT 17.3, plan 99.4. T ×4 riêng **63.4 %, H 17/17 và K 21/21 nguyên** (T đổ không chạm H/K); T ×3 = 0; T+H 72.6, T+K 74.8 (đúng dải thua sát); H riêng 9.3, K riêng 8.0; H 2+2 = 0, K 3+3 = 0. Bot mù web: moi 0/4 (0 %), thuong 4/4 (26 TNT), gioi 0/4 (**72.9 %**, thua sát).
- Đã thử và bỏ **L38s3** (H/K 3 cột mỗi mặt đổ, pierTnt 3): web H/K vẫn đổ khi mất 2/3 cột, gioi dễ hơn (4/4, 22) → cột thứ ba không phải đòn bẩy.
- Đọc lại số Unity 14:2x: `thuong` đợt 1 (11 TNT) đã ra 15–17 % = đúng phần khối lượng H+K (T 72 %, H 15 %, K 13 %) khi T còn đứng → trên Unity **H và K đổ với ít TNT hơn pierTnt** (h2: H ×4, K ×5 vẫn đổ cả hai bằng 11). Tức "T kéo H/K" chưa chắc là nguyên nhân chính; L38s loại được nguyên nhân đó, phần "H/K mềm" phải đo riêng trên Unity.
- Điểm Unity = 0.6 khối lượng + 0.4 (1 − cao còn đứng / 66): chỉ T đổ = 0.43 + 0.21 ≈ 64 %; T + H (K 32 m còn) ≈ 73 %; T + K (H 26 m còn) ≈ 75 %; T đứng thì tối đa ≈ 17 %. Dải 70–84 % chỉ có khi T đổ + thiếu bom cho một trong H/K.
- **Lượt build (Unity) kiểm U-260:**
  1. Dựng (ở thư mục ws-unity): `VARIANT=L38s node unity/tools/levelgen/build.js /tmp/game.html /tmp/u260/game-s.html 38`, rồi `EXPORT_OUT=/tmp/u260/s NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/export-levels.js /tmp/u260/game-s.html 38`. Mong 76 khối / 140 link.
  2. Đo như 14:2x: chép vào `Resources/Levels/L38v.json`, `App.data[37] = LevelData.LoadRes("Levels/L38v")` (reflection), `BotBench.levelRes = "Levels/L38v"; levelResSlot = 38; StartBlind("38", 4, "u260-s")`. Console 0/0, đứng yên 0 chết.
  3. **Trước bot, đo tay 6 kế hoạch một đợt** (đặt đúng chồng, z Unity = −z JSON): T×4, T×3, H 3+3, H 2+2, K 4+4, K 3+3 → % và toà nào còn đứng. Câu hỏi: (a) T ×4 có còn ≈ 60–65 % và H/K nguyên không (nếu H/K đổ theo → va chạm/mảnh, không phải link: L38 0 link giữa các toà); (b) H/K cần bao nhiêu TNT một chồng trên Unity (web: H 3+3, K 4+4).
  4. Quyết định: thắng mù 3–5/12, thua 70–84 % → nộp L38s (bước 5). Nếu (3b) H/K đổ với 2+2 → đòn bẩy kế: `pierTnt` H 3→4 / K 4→5 trên chính L38s (H/K đã tách, khác h2) và đo lại; vẫn 22/26 thắng dễ → ghi đề xuất Lead nhận L38 ở mức Khó-nhẹ (không đạt "Xong khi" bằng chỉnh số).
  5. Bản được chọn: xuất đè `L38.json` thật (bỏ EXPORT_OUT); đổi slot 38 trong `levels.js` sang L38s (parts + `U38hkbase` + `sol` 18 TNT, cập nhật `pattern`: H/K đứng riêng, đổ ra đất trống); refresh_unity(force) + restart Play; đứng yên 10 s; **khung Plan 1080×1920**: H góc (−10, −13) và K góc (10.5, −11) mới → đo x 0.05–0.95 / y 0.10–0.90; ftip vẫn đúng; chơi mù 3 lượt (TESTER §3) rồi Gemini 10 lượt 3 vai.
- Máy ảo (PREP 287, bản 105, vòng 2, 4 lượt): L9 thuong WIN 99 % đợt 1 dư 10/20 (màn đang dở 8 TNT của phiên trước → Restart); L10 Boss gioi WIN 94 % đợt 2 dư 10/26 (hai tháp đổ về phía camera chứ không lên sảnh dù bom ở mặt trái); L11 moi WIN 100 % đợt 1 dư 12/22 (rải 1 TNT mỗi chỗ); L12 thuong WIN 100 % đợt 2 dư 6/24 (đợt 1 18 %: nhà trái mất tường đứng trên cột đỏ). L8–L13 ở bản 105 đều dư ≥ 25 % TNT. Đã trả máy.

## 2026-12-31 15:1x BUILD (MERGED=5, PREP 286–287): U-260 L38 đo Unity L38s + L38s2 — CHƯA nộp (L38.json + slot 38 vẫn v3)
- Cách đo: driver `/tmp/cbm/play38.cs` (= `tools/bench/play.cs` + mode `I<a-b_c-d>` = chỉ các mục plan đó, một đợt; đổi `App.data[37]` sang `Levels/L38v` trước `PlayLevel`). Bot mù như 14:2x. File thử đã xoá, save khôi phục từ bản sao.
- **Đo tay L38s một đợt (Unity):** đứng yên 10 s 140/140 link; khung Plan x 0.222–0.732 y 0.255–0.861 (đạt). T×4 **94.7 % WIN** (H 13/17, K 17/21 đổ theo) lần 2 **70.1 %** (H 11/17, K 0); T×3 0; H 3+3 8.9 (H đổ hết); H 2+2 0; K 4+4 8.0; **K 3+3 8.0** (K mềm hơn web); đủ 18 = 99.8.
- **Ảnh `unity/mac-shots/u260s/L38s-T4-*.jpg`:** trên Unity T **không ngã nguyên khối +x như web mà sụp đứng tại chỗ** (giữa đợt: thân trên tụt thẳng xuống, khung đen gãy ở chân), đống mảnh bung ra mọi phía và đè H (đứng ngay cạnh T trong góc camera) — đôi khi cả K. Tách H/K 7.5 m khỏi *dải đổ* không giúp vì T không đổ theo dải.
- Bot mù (tag `u260-s`, `u260-s2` trong `metrics/bots-runs.csv`):
| bản | moi | thuong | gioi | thua |
|---|---|---|---|---|
| L38s (H×3, K×4, 18/26) | 4/4 | 4/4 | 4/4 | — (gioi 11 TNT đợt 1 → 61–80 %) |
| L38s2 (H×4, K×5, 22/26) | 2/4 | 3/4 | 4/4 (3 lượt thắng đợt 1 bằng 11 TNT, 86–100 %) | 8.3, 17.2, 16.6 (T đứng) |
- Kết luận: trên Unity, ai làm T đổ là thắng (mảnh T kéo H/K); ai không làm T đổ thì thua xa ≤ 17 %. Dải 70–84 % gần như không có ở bất kỳ bản nào đã đo (v3, h1, hk, h2, s, s2: 6 bản, 72 lượt). Chỉnh số TNT trụ H/K không phải đòn bẩy. Còn lại hai hướng, cả hai cần Lead: (A) đổi cách T đổ trên Unity (T sụp đứng thay vì ngã: chỉnh kết cấu/giằng chân T hoặc vật lý chung — vật lý chung là cấm sửa riêng một màn), hoặc (B) nhận L38 là Thường/Khó-nhẹ và bỏ "Xong khi" 3–5/10 của U-260. Đề xuất (B) để guồng sang U-263; ghi NEEDS_REVIEW.

## 2026-12-31 PREP (288–289): U-264 sảnh kính `g7uPilotis P.gcov` (web) + L45g vào slot 45 web + biến thể L43g — CHƯA xuất JSON
- STATE (ws-unity): `commit_awaiting_verdict: none` → gộp tag `cg-good-20261231-153619-64293-19369` (sạch). PREP 288 bị ngắt trước khi commit: code đã rà lại và commit `unity: [U-264] g7uPilotis P.gcov …`; `001e464b` slot 45 = `U45g`.
- **Code (`g7u.js`, chỉ thêm; không `gcov` = y như cũ, kể cả base):** `P.gcov = { g 3.0, h gh, faces 4, pane 1.8, t 0.2, roof 1, bg bg0+7 }`. Tấm kính `MEMBERS.g7uGcov` (= glass, density 500, hp 14), mái `g7uGcovR` 0.15 m trên khe (cách toà 0.05), nhóm bond riêng (`b.bgFix`, `bgSet` không đè), không dán vào toà. Base nới `g + 0.7` dưới mặt có kính. Bộ chọn: `"<bid>:z+"` **floor 99** = tấm kính mặt z+ theo x tăng (`x+` theo z giảm); floor 0 / luật chân không thấy kính. Kính mang bid của toà (L45g: `G/glass` 74 khối, 85 t, cao 10.1).
- **L45g = slot 45** (`levels.js` cuối file): G 2×2 trụ pw 2.4 pierTnt 3, sảnh kính 4 mặt g 3.0 cao 10; K (12, 1); B (−12.5, 7.5); cả cảnh dời (+1, +3). Lời giải: đợt 1 `G:z+` 99 [2] + [9] (2 TNT mở kính trước 2 trụ z+), đợt 2 3+3 `G:z+` 0 [0]/[1], đợt 3 B = 12/30.
  - Web `check.js 45`: fails [], 205 khối / 427 link, đứng yên 0 link mất (trôi 0.004), far 18.1 / farT 17.3 (pad 19), plan 1.4 → **90.2 %** (G 0/33, kính 21/74 còn đứng, K 31/31 nguyên).
  - Probe (`/tmp/u264/tools/probe2.js`, REP 2 giống hệt): **3+3 lên kính trước trụ một đợt → 5.1 %, G 33/33 đứng; 6+6 lên kính → 5 %**; 3+3 lên kính rồi 3+3 trụ → 86.3; bẫy x+ (mở kính x+ rồi 3+3 hàng x+) → **collateral (OOPS)**, K 19/31. Lưu ý: `solve` đặt thẳng lên trụ (bỏ qua kính) nên plan "3+3 trụ một đợt" ra 79.7 — không phải cách người bấm.
  - Bot mù web (`blind.js 45 4`): moi 0/4 (8.7 %, rải 1–2 quả, không bao giờ chồng 3), thuong 0/4 (7.7 %, mỗi đợt một mặt kính khác), gioi 0/4 (**76.8 %**, đúng dải thua sát). Web chỉ để so; moi/thuong thua xa là rủi ro "thua chủ yếu 70–84" → đo Unity trước khi chỉnh.
- **L43g (biến thể, slot 43 + L43.json KHÔNG đổi):** T1 sảnh kính chỉ mặt z+, g 4.0, cao 8 (= gh). Web `check.js 43` (`VARIANT=L43g`): fails [], 79 khối / 126 link, đứng yên 0, far 17.1, plan **94.4 %** (bản gốc 99.6: 6/12 tấm kính còn đứng). Probe: lời giải cũ x+ 4 TNT **94.4 WIN**; 1 TNT mỗi tấm kính z+ (6) → 0.2 %, kính vỡ hết, **thùng không cháy**; mở kính rồi 3+3 trụ z+ T1 → 60 % (T1 đổ, T2 còn). Bot mù web: moi 0/4 (19 %, = bản gốc 0/4 19 %), thuong 3/4 (gốc 4/4), gioi 4/4 (gốc 4/4).
- **Lượt build (Unity) kiểm U-264 / U-236 L45 — một màn mỗi lượt, L45 trước:**
  1. Dựng ở thư mục ws-unity: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/u264/game-45.html 45` (không cần VARIANT nữa), `EXPORT_OUT=/tmp/u264/exp45 NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/export-levels.js /tmp/u264/game-45.html 45`. Mong 205 khối / 427 link, TNT 30, plan 12 TNT 3 đợt, material key `g7uGcov` / `g7uGcovR` có `glass: true`.
  2. Đo trước bằng `Resources/Levels/L45v.json` + `App.data` reflection như U-260 (L45 chưa có trong game: thêm slot 45 thật chỉ khi đạt). Kính vẽ đục (chưa có shader trong suốt — Gemini) → chỉ đo vật lý: đứng yên 10 s 0 link mất ở kính; lời giải mẫu **2 lô × 10 = 20/20 WIN, 0 OOPS**; 3+3 lên kính một đợt → G đứng; bẫy x+ → OOPS ≥ 5/5; m6phys `45:S:G` 6/6 OK(tipped); khung Plan 1080×1920 (base nay x −14.2..8.2 z −11.2..5.2 web, K ra (12, 1)): x 0.05–0.95 / y 0.10–0.90.
  3. Chạm: bấm vào kính → TNT nằm trên kính (Game.Aim lấy mặt vẽ gần nhất, không sửa); đợt 2 bấm trụ qua chỗ kính vỡ ≥ 9/10 (mảnh kính là vật che, U-142 — nếu chặn thì ghi, không đổi luật).
  4. Bot mù `StartBlind("45", 4, "u264-45")`: mong 3–5/12, thua 70–84 %. Nếu moi/thuong thua xa ≤ 15 % như web → đòn bẩy một cái: kính chỉ 2 mặt nhìn từ góc mở màn + mặt sau (bỏ `x-`?) KHÔNG được (phiếu §1: xoay lộ trụ) → thay bằng pierTnt 3 → 2.5 cho G và đo lại; ghi NEEDS_REVIEW nếu vẫn sai dải.
  5. Đạt → xuất đè `Resources/Levels/L45.json` (+ .meta), số màn 44 → 45 (kiểm Map/Home/"màn cuối" như U-236), Gemini vẽ kính trong suốt (`def.key` bắt đầu `g7uGcov`, alpha 0.30–0.40, ZWrite off, không đổ bóng) trước khi Khai xem.
  6. **L43g sau L45**, khi kính trong đã có: thêm `IntroDef { id = "glass", at = 43, how = "new", title = "Glass", mode = "noForce" }` (`Economy.cs`) + `NewCardFallbackLine` glass → null (không giảng) + art `card-glass` (Gemini) — CHƯA thêm trong PREP (L43 hiện chưa có kính, thẻ sẽ sai). L43 đã PASS → đổi slot 43 = U43g, xuất lại L43.json, đo lại 10 lượt TESTER (vai mới ≥ 9/10), m6phys `43:S:T1/T2` 6/6, khung (base T1 nới 4.7 m ở z+).
- Máy ảo (PREP 289, bản 105, vòng 2, 2 lượt): L13 gioi WIN 99 % đợt 3 dư 9/24 (chạm lặp cùng chỗ = double-tap nổ sớm sau 5 TNT → vẫn 64 %; 3 TNT rời chân tháp phải = 0; chồng 4 + 3 hai góc → 99). L14 Hard moi LOSE 22 % (rải 12 + 8, tháp vòm đứng; thẻ Continue +3 TNT 900 xu; gợi ý "Spin the view — some legs are thinner.") — Hard đúng kiểu với người rải. Đã trả máy.

## 2026-12-31 17:3x BUILD (MERGED=5, PREP 288–289): U-264 L45g đo Unity — CHƯA ĐẠT, không đưa vào game
- Xuất khớp PREP (205/427, 30 TNT, `glass: true`). Đo bằng `L45v.json` + thêm slot 45 vào `App.levels`/`App.data` trong Play (reflection: `data[n] = L; levels.Add(new CityBlast.LevelInfo{slot=45,…})`). File thử đã xoá. `tools/bench/play.cs`: L45 S = đợt `[0,1]/[2..7]/[8..11]`, mode `G<n>` = n TNT lên mỗi tấm kính plan[0], plan[1] một đợt.
- Đứng yên 427/427; khung x 0.239–0.721 y 0.213–0.878. **Lời giải mẫu 1/10 WIN, 9/10 OOPS** (KEEP 5–21/31). G3 (3+3 lên kính) → 8.3 % G đứng (đạt ý kính) nhưng A/B đổ theo. G6 → OOPS. K +3 m x: 2/10; K +6 m x: 3/10.
- Ảnh `mac-shots/u264-45/`: tháp G 61 m sụp tại chỗ như L38 trên Unity, mảnh văng rộng, đè K. Dời K không phải đòn bẩy. Hướng PREP (Lead chọn, NEEDS_REVIEW 17:4x): (a) G thấp ~30–35 m + K ra sau x+ ≥ 6 m; (b) K sang z− (sau lưng G), đo m6phys `45:S:G` trước; (c) bỏ K khỏi L45. Report `reports/build-20261231-u264-L45g.md`.

## 2026-12-31 PREP (290): U-264 / U-236 L45 — biến thể web cho ba hướng Lead (17:4x), slot 45 vẫn L45g, chưa xuất JSON
- STATE (ws-unity): `commit_awaiting_verdict: d68cc83c` → KHÔNG gộp (tag `cg-good-20261231-153619-64293-19369` đã có trong wt).
- U-264 / U-236 vẫn "chờ Lead chọn (a)/(b)/(c)"; PREP chỉ dựng sẵn biến thể để lượt build đo ngay hướng được chọn. **`8190a74c`** (`levels.js`, sau L43g):
  - **L45ga** = hướng (a): G thân 61 → 30 m (`hs 30, ns 4`), K (12, 1) → (14, 1) (góc xa 18.3 < pad 19.5).
  - **L45gc** = hướng (c): bỏ K (`keeps`/`keep`/`keepMax` xoá), `ftip 'Glass first.'`.
  - Hướng (b) (K sau lưng G, z−) **không đặt được**: base G tới z −11.2, K cách 6 m sẽ ở z ≈ −21, góc ≈ 24.6 m > pad 19.5 (dời cả cảnh +z thì A/dải đổ ra khỏi khung) → nếu Lead chọn (b) cần thu nhỏ cảnh, báo lại.
- Web (`/tmp/u264p/game-L45g{a,c}.html`; `check.js 45`; `probe2.js` REP 2 giống hệt; kế hoạch `/tmp/u264p/plans.json`):
| bản | khối / link | đứng yên | far / farT | lời giải S (3 đợt) | 3+3 lên kính 1 đợt | bẫy x+ (mở kính x+ rồi 3+3 trụ x+) |
|---|---|---|---|---|---|---|
| L45g (cũ, PREP 289) | 205 / 427 | 0 | 18.1 / 17.3 | 90.2 (K 31/31) | 5.1, G đứng | OOPS, K 19/31 |
| L45ga | 193 / 403 | 0 (trôi 0.004) | 18.3 / 17.3 | 2.3 → 62.8 → **84.4** (kính 16/74 còn đứng, K 31/31) | **8.9, G 21/21 đứng** | 56.1, **K 31/31 nguyên** (bẫy hết là bẫy) |
| L45gc | 173 / 374 | 0 (trôi 0.004) | 18.1 / 17.3 | 1.4 → 82.9 → **83.0** (B đã đổ ở đợt 2, kính 21/74 còn) | **5.0, G 33/33 đứng** | 77.3 (A/B đứng) |
- Đọc số: (1) bài kính giữ ở cả hai (bom lên kính → G đứng). (2) Lời giải web hụt 85 chỉ vì kính còn đứng 10 m (phần cao trong điểm: G thấp 30 m → kính đứng phạt nặng hơn) — Unity L45g lời giải ra 91–100 % (kính vỡ nhiều hơn), nên chưa chỉnh; người chơi còn 18–20 TNT để dọn. (3) L45ga trên web: G 43 m ngã x+ không tới K ở (14, 1) → nhà xanh không còn chặn "đường dễ" (bài U-99 #05 mất), tức (a) trên web gần bằng (c) có K làm cảnh. Trên Unity phải đo lại vì mảnh văng rộng hơn web.
- **Lượt build (Unity), CHỈ sau khi Lead chọn, một bản:**
  1. Dựng ở thư mục ws-unity: `VARIANT=L45ga` (hoặc `L45gc`) `node unity/tools/levelgen/build.js /tmp/game.html /tmp/u264p/game-45.html 45`, rồi `EXPORT_OUT=/tmp/u264p/exp NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/export-levels.js /tmp/u264p/game-45.html 45`. Mong ga 193 / 403, gc 173 / 374; gc: `keepName null`, 0 khối keep.
  2. Đo như build 17:3x (`L45v.json` + `App.levels`/`App.data` reflection, driver `tools/bench/play.cs` mode S / G3 / G6): đứng yên 10 s 0 link mất; khung Plan 1080×1920 x 0.05–0.95 / y 0.10–0.90 (ga: K góc x 17.7); **lời giải mẫu 2 lô × 10: ga 20/20 WIN 0 OOPS; gc 20/20 WIN** (≥ 85 % trên Unity; nếu < 85 vì kính đứng → thêm đợt dọn kính vào `solW`, không đổi kính); G3 → G đứng; ga thêm bẫy x+ ×5 (ghi K hỏng bao nhiêu — 0 OOPS thì bẫy mất, báo Lead).
  3. Bot mù `StartBlind("45", 4, "u264-45ga|gc")`: mong 3–5/12, thua 70–84 %. Đạt → xuất đè `L45.json`, đổi `module.exports[45]` sang bản đó, số màn 44 → 45 (Map/Home/"màn cuối" như U-236), Gemini vẽ kính trong suốt (`g7uGcov*`).
- Máy ảo (PREP 290): `emu.sh take claude` → DOWN (cbtest không chạy) → bỏ qua, không mở máy.

## 2026-12-31 PREP (291): gộp `cg-good-20261231-174650-64293-12473`, không có việc code mới
- STATE (ws-unity): `commit_awaiting_verdict: 59e355c3` → không gộp ws-unity; đã gộp tag tốt `cg-good-20261231-174650-64293-12473` (xung đột `notes-claude.md`: giữ cả mục BUILD 17:3x của ws-unity và mục PREP 290, BUILD đặt trước).
- U-264 / U-236 vẫn "chờ Lead chọn (a)/(b)/(c)" (NEEDS_REVIEW 17:4x chưa có trả lời). Biến thể web L45ga/L45gc đã có từ PREP 290 (`8190a74c`); kế hoạch kiểm Unity giữ nguyên như mục PREP 290 ở trên. Phiếu L50 đã nằm trong `levels-gd/U264/1-GD-SPEC.md`.
- Việc ready khác của Claude (U-99b/c, U-184, U-188, U-197, U-211, U-217/218): như PREP trước — thuộc L01–L36 Khai tự sửa / chờ việc trước / tính năng mới → không làm.
- Lượt build kế: không có code mới để compile; chỉ làm L45 khi Lead đã chọn hướng.
- Máy ảo (PREP 291): `emu.sh take claude` → DOWN (cbtest không chạy) → bỏ qua, không mở máy.

## 2026-12-31 18:0x BUILD (MERGED=1, PREP 290): L45ga / L45gc đo Unity — CHƯA nộp
- Xuất `VARIANT=L45ga|L45gc build.js … 45` + export → `/tmp/u264/L45ga|L45gc/exp/L45.json` (193/403, 173/374). Đo bằng `Levels/L45a|L45c.json` (đã xoá) + slot 45 reflection. Driver: thân `play.cs` + chế độ C (đợt 3–5 hết plan → 4 TNT lên khối không keep còn đứng thấp nhất). Gọi hai lô `StartBlind` trong một lệnh MCP làm hỏng lô sau (rest 86 %): mỗi lô một lệnh.
- L45ga: mẫu S/C 10 WIN / 6 OOPS / 4 dừng do hết plan (20 lượt); mù 1/12, 11/12 OOPS. L45gc: mẫu C 10/10 WIN đợt 2 (8 TNT); G3 → 8 %, G đứng; mù 11/12; t20 9/12; t16 4/12 (moi/thuong 9 %). Số `metrics/bots-runs.csv` tag `u264-45ga`, `u264-45gc`, `-t20`, `-t16b`.
- Đọc: G sụp tại chỗ trên Unity (như L38) → có nhà xanh là OOPS, không có thì nhị phân (đổ = thắng, đứng = 9 %). Đề xuất Lead: (c) mức Thường/Khó-nhẹ. Nếu Lead nhận: PREP đổi slot 45 = U45gc (tier/hard theo Lead, TNT theo Lead: 30 hoặc 20), build xuất L45.json + số màn 44 → 45 (Map/Home/màn cuối như U-236), đo TESTER 10 lượt, rồi Gemini vẽ kính trong.

## 2026-12-31 PREP (292): gộp `cg-good-20261231-181057-6750-10912`, không có việc code mới
- STATE (ws-unity): `commit_awaiting_verdict: none` → gộp tag tốt `cg-good-20261231-181057-6750-10912` (xung đột `notes-claude.md`: giữ mục PREP 290/291 của wt và mục BUILD 18:0x của ws-unity).
- U-264 / U-236 L45: build 18:0x đã đo L45ga (trượt, OOPS) và L45gc (0 OOPS, quá dễ, mù 11/12); NEEDS_REVIEW 18:0x đề xuất (c) + Thường/Khó-nhẹ — **chưa có trả lời Lead** → PREP không đổi slot 45, không xuất JSON.
- Việc ready khác của Claude (U-99b/c, U-184, U-188, U-197, U-211, U-217/218): như PREP 291 — L01–L36 Khai tự sửa / chờ việc trước / tính năng mới → không làm.
- Lượt build kế: không có code mới để compile. Khi Lead nhận (c): PREP đổi `module.exports[45]` = U45gc (tier/TNT theo Lead), build xuất L45.json + số màn 44 → 45, đo TESTER 10 lượt.
- Máy ảo (PREP 292): `emu.sh take claude` → DOWN (exit 4) → bỏ qua, không mở máy.

## 2026-12-31 PREP (293): gộp `cg-good-20261231-183506-6750-5489`, không có việc code mới
- STATE (ws-unity): `commit_awaiting_verdict: none` → gộp tag tốt `cg-good-20261231-183506-6750-5489` (U-279 K1 lượt 1 của Gemini; xung đột `notes-claude.md`: giữ bản wt — mục BUILD 18:0x đã có, thêm PREP 292).
- U-264 / U-236 L45: QUEUE "chờ Khai chọn độ khó L45 (18:1x)" → PREP không đổi slot 45, không xuất JSON.
- Việc ready khác của Claude (U-99b/c, U-184, U-188, U-211, U-217): như PREP 292 → không làm.
- Lượt build kế (Claude): không có code mới; kiểm U-279 theo handoff §4 (compile, `iap.cs` OK 372, ảnh/bấm thẻ Continue/StreakWarn/Not Quite/OOPS/PreLevel ở 1080×1920 và 1320×2868).
- Máy ảo (PREP 293): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2026-12-31 PREP (294): gộp `cg-good-20261231-190941-6750-20923`, không có việc code mới
- STATE (ws-unity): `commit_awaiting_verdict: 4cf419a4` → không gộp ws-unity; gộp tag tốt `cg-good-20261231-190941-6750-20923` (U-280 K1 lượt 2 của Gemini, PASS 19:09; xung đột `notes-claude.md`: giữ bản wt — mục BUILD 18:0x đã có, giữ PREP 293).
- U-264 / U-236 L45: QUEUE vẫn "chờ Khai chọn độ khó L45 (18:1x)", NEEDS_REVIEW chưa có trả lời → PREP không đổi slot 45, không xuất JSON.
- Việc ready khác của Claude (U-99b/c, U-184, U-188, U-211, U-217/218): như PREP 293 → không làm.
- Lượt build kế (Claude): không có code mới để compile. Góp ý report 19:09 (`WinNextTapGuard` để 2 `onClick` cùng frame gọi `onNext` 2 lần, có từ U-253) chưa có mã U → không sửa trong PREP.
- Máy ảo (PREP 294): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2026-12-31 19:3x BUILD (MERGED=2, chỉ notes PREP 293): U-286 hướng dẫn người mới — nộp chấm
- `03177638` + `f29248c8`: vào thẳng L1–L3 khi `Save.D.level < 3` (`App.DirectStart`), L1 chỉ "Tap BLAST!", bài chạm đúp `t2dbl` ở L3 (nhường nhắc vuốt xoay), thanh `unlockProg` trên thẻ thắng (`Intros.UnlockProgress`). Ảnh `mac-shots/u286/`. Gemini tô thanh = U-286g (sau PASS).
- Kế: U-264 L45 = L45gc (Khai 19:2x: không nhà xanh, 20 TNT, Thường) → PREP đổi `module.exports[45]`, build xuất L45.json + số màn 44 → 45; rồi U-288, U-283.

## 2026-12-31 PREP (295): gộp `cg-good-20261231-193112-6750-26102`; U-264 L45 = L45gc Thường 20 TNT (`c4c6a0ac`), U-288 thẻ thua (`fb5b67b2`)
- STATE (ws-unity): `commit_awaiting_verdict: 4a9d5b13` (U-290) → không gộp ws-unity; gộp tag tốt `cg-good-20261231-193112-6750-26102` (U-286 PASS; xung đột `notes-claude.md`: bỏ bản lặp mục BUILD 18:0x, giữ PREP 294 + BUILD 19:3x).
- **U-264 / U-236 L45 (`c4c6a0ac`)** theo Khai 19:2x: `levels.js` `U45n` = `U45gc` + `tier 'N'`, `charges/tntStart 20`, pattern "normal"; `module.exports[45] = U45n` (VARIANT `L45n`). Xuất `Resources/Levels/L45.json` (+ `.meta` GUID cũ `d6d9eae9…` từ `7d30c60c`). So với bản đo build 18:0x (`/tmp/u264/L45gc/exp/L45.json`) chỉ khác `stock/tntStart 20`, `tier N`, `hard false` (173 khối / 374 link y hệt). `check.js 45`: đứng yên 0 mất (trôi 0.004), far 18.1 / farT 17.3 < pad 19, lời giải web 1.4 → 82.9 → 83.0 (fail duy nhất "plan wave 3 83 < 85", đã biết: kính đứng trên web; Unity 18:0x mẫu C 10/10 WIN đợt 2 với 8 TNT). Tên vẫn "Glass Keep" (Gemini skin có thể bám tên; không có nhà xanh — nếu Lead muốn đổi tên thì báo). Số màn tự lên 45 (LevelData.FileSlots quét Resources), L45 = Khu 5 · 5/10.
  - **Kiểm lượt build:** refresh_unity(force) + restart Play (memory: App cache level); compile 0; Map/Home thấy 45 màn, L44 thắng → Next vào L45 (không banner Hard, HUD 20 TNT); đứng yên 10 s 0 link; khung Plan 1080×1920 x 0.05–0.95 y 0.10–0.90; lời giải mẫu `tools/bench/play.cs` L45 mode C/S 10/10 WIN (≥ 85 %); tester mù TESTER.md 10–3–1 (Thường: không mục tiêu 3–5/12, chỉ ghi số); `m6gate` exit 0; `m6phys 45:S` nếu cổng còn dùng. Ảnh `mac-shots/u264-45n/`. Sau đó báo Gemini U-237 skin L45.
- **U-288 (`fb5b67b2`, `Overlays.cs`)**, không đổi giá/TNT/số lần cứu:
  1. `StreakWarn(..., Action onPlayOn = null)`: đủ xu (`coins ≥ RescueCost`) → nút xanh "keep" hiện "Play On [xu] 900" (cỡ như nút Continue + sheen), bấm: đóng thẻ, `restoreBehind`, gọi `onPlayOn` = `Hud.Hide(false); onRescue()` (đúng nhánh đủ xu của `playOnTap`) → `Game.DoRescue` trừ 900 MỘT lần, xoá thẻ Lose (`lose = null` chặn lần 2; thêm cờ `keepUsed`). Thiếu xu → "Keep Playing" như cũ (về thẻ Continue). Chuỗi không mất vì không gọi `onGiveUp`.
  2. `refreshRescueSlot`: `rvFirst = playOnOk && !afford && showFreeRv && !inStep2` → nút "Free +N TNT" lớn xanh lá (`buildFreeRvBtn(0, priBtnW, priBtnH, green)`) ở trên, nút "rescue" xanh dương nhỏ 308×70k "Play On [xu] 900" (900 đỏ) ở dưới (vẫn `playOnTap` → mua gói xu inline), "Need N more" dưới nút nhỏ; `lc.rescue = null`. Đủ xu / không quảng cáo → nhánh cũ nguyên.
  - **Kiểm lượt build:** compile 0 lỗi/cảnh báo; `bench/iap.cs` OK 372 (không SDK → không RV, không đụng nhánh mới); 4 ca thẻ thua × ảnh 1080×1920 + 1320×2868: (a) đủ xu, có chuỗi → X → "Lose Your Streak?" nút Play On 900 → bấm: ví −900 đúng một lần (chạm đúp nhanh 2 lần, ví vẫn −900), +3 TNT, chơi tiếp, `Save.D.shop.streak` còn nguyên; (b) thiếu xu → Keep Playing → về Continue; (c) thiếu xu + MockAds RV sẵn (L ≥ `MockAds.RewardedFromLevel`) → Free +3 TNT lớn trên, 900 nhỏ dưới, không đè "Need N more"/offer strip (cả `compactStack` khi có offer); (d) đủ xu + RV → như cũ. Màn ngắn (`shortScr`) xem chữ không tràn.
- **U-283 (đọc tĩnh, chưa sửa):** `App` gọi `game.PrePaid(picks)` ngay sau `game.Begin` cùng frame khi không có thẻ giới thiệu (L14 Hard: `Intros.Due` trả rỗng) → `armed = "wreck"`, `RefreshChips` → `chipLive` có wreck → hint "Tap to Swing". Không thấy chỗ nào xoá `armed`/`chipLive` sau đó (Hud.Build chạy trong Begin, trước PrePaid). Lượt build: chạy đúng luồng L14 (Ball stock > 0, chọn ở PreLevel, Play), đọc `game.armed`/`Hud.chipLive`/`placeHintT.text` ngay frame vào màn và sau 2 s; làm cả Net ở L20. Nếu đúng như đọc → ảnh test chụp lúc `FlashTransition`/PreLevel còn mở, ghi kết luận, đóng việc.
- Máy ảo (PREP 295): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2026-12-31 19:5x BUILD (MERGED=2, chỉ notes PREP 294): U-290 khối bị thương giữ màu — nộp chấm
- `4ce804eb`: `Sim.Damage` chỉ đặt `damagedVis`, bỏ pha nâu 36 %; `Sim.Fragment` mảnh `color = b.color`. Đo `unity/tools/bench/u290.cs`: L40/L41/L8/L21 ΔE 0.00, mass không đổi.
- Mảnh: `CityBackdrop` thay vật liệu ở khung sau (`blockMatByData` = lõi) → U-289 Gemini. Còn `TexKeyFor` tường to `tx-target-win` vs mảnh `tx-concrete` (chỉ lộ nếu CityBackdrop không thay) — chờ U-289 báo nếu cần.
- Kế: U-291 (âm thanh, Khai đã xếp "sau U-286/U-290, trước U-288"), rồi U-288, U-264 L45, U-283.

## 2026-12-31 PREP (296): gộp `cg-good-20261231-195000-6750-20912`; U-291 âm thanh (`22268767`)
- STATE (ws-unity): `commit_awaiting_verdict: e6a9092b` → không gộp ws-unity; gộp tag tốt `cg-good-20261231-195000-6750-20912` (U-290 PASS; xung đột `notes-claude.md`: bỏ bản lặp BUILD 18:0x / 19:3x, thêm BUILD 19:5x sau PREP 295).
- **U-291 (`22268767`)**, theo `run/audio-3112/spec.md` + `levels.csv` (không có `picks.json`):
  - `AudioMan.cs`: MỘT bảng `SOUNDS` (id, file `Resources/Audio/<file>`, dB thêm, clip cũ dự phòng). File đã cân sẵn → dB = 0 trừ `chime` −9 (file −14.9 → −23.9; pass + chime cùng lúc −16.24 ≤ −16), `play` −3 (cùng file nhạc với `menu`), `dust` −4.4 (âm cũ, không có trong csv). Thiếu file → `Debug.LogWarning("[AudioMan] missing …")` một lần + phát clip cũ; id lạ → cảnh báo (không câm lặng lẽ). `Sfx/Sting/Boom/TimberVoice/Music` đều qua `Get(id)`; caller chỉ còn hệ số thay đổi theo lực/số (Boom 0.55 kr trong loạt dài, kính `panes`, xu cuối 1 / xu khác 0.57, tick 3-2 pitch 0.667 như tick 784 / tickHi 1175 cũ). Bỏ hết hằng 0.4/0.5/0.6/0.8/0.9 ở 54 chỗ gọi `Sfx("tap"|"coin"|"star"|"upgrade", x)`.
  - Nhạc: `mus_blueprint.wav` (= `game/menu.wav`; `play.wav` đúng bằng menu × 0.708, nên một file, đỡ 14.5 MB). Meta: Streaming, Vorbis q 0.7, loop do `AudioSource.loop`. `Music()` cùng clip → không phát lại từ đầu, chỉ đổi mức (vào màn nhạc chạy tiếp, nhỏ đi 3 dB trong ~0.4 s). Duck 0.25 và low-pass slow-mo giữ nguyên.
  - Sự kiện: nổ — chồng `boom_stack`, quả đầu (và quả cuối loạt dài) `boom_first`, còn lại `boom_follow`, cap 5 giọng tính chung 3 clip nổ; thùng đỏ (`OnFuel`) `boom_stack`; đặt TNT `place`, dồn bom (sn ≥ 2) `place_stack`; vỡ gạch `brick`, trụ gạch (`IsPier`: cao hơn rộng hoặc key `colm`/`*pier*`) `brick_break`, + `rubble` (bucket gravel); bê tông `concrete`; gỗ `wood`; gỗ rơi chạm đất `wood_knock` (`OnLand`, bucket mới 3/s burst 2, bỏ prop); thép `steel`; sàn đè `pancake`; Ball `ball` (mẫu A, cả CLANG); Sky `sky`; vượt 85 % `pass` + `chime` (CheckPass, một lần mỗi lượt chơi); OOPS `Sting("oops")` (duck 2.2 s) thay `lose`; giọng Timber `voice` −17. Ngẫu nhiên phố chỉ còn horn/birds (−28..−20 dB như cũ). Xoá `menu.mp3`, `play.mp3`, `beep/crane/pigeon.mp3` (+ meta). Clip cũ `sx_*.wav`/`win.mp3`… giữ làm dự phòng.
  - 34 wav mới + meta GUID mới (`normalize 0`, SFX DecompressOnLoad Vorbis q1 preload 1).
  - Đo tĩnh: `python3 unity/tools/audio/u291-check.py` → 34/34 hàng lệch ≤ 1.5 dB so với `muc_dich_LUFS` (xa nhất press −20.0/−19, rubble −25.2/−26 — đúng cột `muc_do_duoc` của csv), pass+chime −16.24, exit 0.
  - **Kiểm lượt build:** refresh_unity(force) → compile 0 lỗi/cảnh báo; Play: Console KHÔNG có dòng `[AudioMan] missing`/`unknown sound id` (nếu có: file chưa import → đọc tên); đọc qua reflection `AudioMan.I` dict `clips`: mỗi id trong `SOUNDS` có clip tên đúng `file` (không phải clip cũ). Import `mus_blueprint.wav`: Inspector Streaming/Vorbis, thời lượng 165.05 s; nghe/đo chỗ nối lặp (đặt `time` = 164 s, nghe qua 0 s, không tách). Công tắc Sound tắt → không SFX, Music tắt → nhạc 0; bật lại đúng. Home → Play: nhạc không phát lại từ đầu, nhỏ đi. Đo mức phát ra (tuỳ chọn): `OnAudioFilterRead` trên listener hoặc `AudioListener.GetOutputData` khi phát từng id một ở volume 1 → so `levels.csv` ±1.5 dB (số tĩnh đã đạt; Unity phát tuyến tính, pan 0). Quay 1 màn L3 (đặt, dồn bom, 3-2-1, nổ đầu/theo/chồng, gạch/gỗ, TIMBER, vượt 85 % chuông, Win) + 1 màn nhà xanh tới OOPS (chuông trường) — `mac-shots/u291/` (video/ghi âm nếu có công cụ; tối thiểu log id phát ra theo thời gian). Bench `iap.cs` OK 372 (Overlays đổi chỗ gọi âm). Sau đó U-288, U-264 L45, U-283 như PREP 295.
- Việc ready khác: U-288, U-264 đã chuẩn bị ở PREP 295 (`fb5b67b2`, `c4c6a0ac`, chưa vào ws-unity); U-283 cần Unity; U-99b/c, U-184, U-188, U-197, U-211, U-217/218 như PREP 295 → không làm.
- Máy ảo (PREP 296): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2026-12-31 PREP (297): sửa FAIL U-264 L45 (`5f59dedc`); U-288 + U-291 vẫn chờ build
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_verdict: FAIL` (`test-20261231-2025`, chấm `e6a9092b` = U-264 L45 + U-288), ws-unity trả về `cg-pre-20261231-200318…`. Tag tốt `cg-good-20261231-195000-6750-20912` đã nằm trong wt (PREP 296) → không gộp gì.
- Report: **U-288 ĐẠT sạch** (5 ca × 2 cỡ, chạm đúp −900 một lần, `iap.cs` OK 372) → nộp lại nguyên `fb5b67b2`. **U-264 FAIL**: tester mù 4 WIN / 3 LOSE ở 7 lượt; 2 lượt thua G + A sập hết, toà góc B 36/36 còn đứng khi hết 20 TNT (82.0 / 83.7 %); 1 lượt G đứng (8.5 %).
- **Sửa U-264 (`5f59dedc`)**: `levels.js` `U45nparts` dời B +2 m x (−12.5 → −10.5, x −12.5 … −8.5: lọt 2 m dưới thân G x −10.5 … 4.5, cách A 1 m, z 5.5 … 9.5 ngoài nền kính G 5.2). **Giữ 20 TNT** (Khai 19:2x) — report đề xuất 24–26 TNT, không tự đổi số Khai đã chốt. Web `check.js 45` fails [], đứng yên 0 link, far 18.1/farT 17.1 < 19, lời giải 1.6 → 86.2 % (trước 83.0). L45.json xuất lại: 173/374 y hệt, chỉ 37 khối B đổi `p/spawn` x, `plan` 4 điểm B; `.meta` giữ. Phiếu `levels-gd/U45/1-GD-SPEC.md` thêm mục sửa.
- **Kiểm lượt build (U-264):** refresh_unity(force) + restart Play; compile 0; đứng yên 10 s 374/374; khung Plan 1080×1920 (B gần tâm hơn, không lo ra ngoài); `m6phys 45:S` (B đổi chỗ, G/A như cũ); lời giải mẫu `play.cs` mode C 10/10 WIN; **xem lúc G sập tại chỗ có đè B không** (đếm B còn/36 ở 5 lượt mẫu); `occ45` unity-old báo B che một phần G:3 → nhìn ảnh Plan xem trụ trước còn thấy sau kính không; tester mù TESTER.md 10 lượt 3 vai (Thường ≥ 8/10). Vẫn thua vì B còn: thử B thêm +1 m (kiểm không dính A); thua vì hết bom ở kính → NEEDS_REVIEW xin Khai 24 TNT.
- Thứ tự lượt build theo QUEUE: U-291 (`22268767`, làm trước mọi việc — kế hoạch kiểm ở PREP 296), U-288 (`fb5b67b2`, nộp lại), U-264 (`c4c6a0ac` + `5f59dedc`), U-283 (cần Unity, đọc tĩnh ở PREP 295).
- Việc ready khác (U-99b/c, U-184, U-188, U-197, U-211, U-217/218): như PREP 295 → không làm.
- Máy ảo (PREP 297): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2026-12-31 21:2x BUILD (MERGED=11): U-291 + U-288 nộp chấm; U-264 L45 rút (revert)
- Relay gộp cả U-264 (`c4c6a0ac`, `5f59dedc`) dù QUEUE (Lead 20:5x) bắt L45 đi lượt riêng sau U-291 + U-288 và đổi hướng sửa (hạ B 25–30 %, bớt kính mặt trước) → revert `93141ad1` + `9e87db2a` trên ws-unity. Khi tag tốt có 2 revert này vào wt, PREP làm lại L45 từ `c4c6a0ac` (revert-the-revert `9e87db2a` rồi sửa B/kính; KHÔNG lấy lại `5f59dedc`).
- U-291 kiểm: SOUNDS 39/39 đúng file, 0 cảnh báo missing, mức sau import ≤ 0.17 dB, nhạc lặp/Home→Play/công tắc đúng, L3 WIN + L15 OOPS log âm (`mac-shots/u291/`). U-288: 4 ca 1080 (`mac-shots/u288-2112/`), `iap.cs` OK 372.
- Ghi nhận: pass + chime có thể vang trước thẻ OOPS khi nhà xanh đổ cùng đợt (hành vi pass cũ, chỉ thêm âm) — chưa có mã U.

## 2026-12-31 PREP (298): U-264 L45r làm lại theo hướng Lead 20:5x (`f59d0393`) — LƯỢT RIÊNG, sau khi U-291 + U-288 có phán quyết
- STATE (ws-unity): `commit_awaiting_verdict: e5fb1a5b` (U-291 + U-288) → không gộp ws-unity; tag tốt `cg-good-20261231-195000-6750-20912` đã nằm trong wt → không gộp gì.
- ws-unity đã revert `c4c6a0ac` + `5f59dedc` (`9e87db2a`, `93141ad1`): không còn L45.json, `levels.js` hết U45n, slot 45 = U45g. Để relay gộp **không xung đột** (sửa L45.json trong wt = modify/delete; sửa đuôi U45n = đè lên hunk revert), PREP này **chỉ thêm một khối tự đứng `U45r` + `VARIANTS.L45r`** ngay sau dòng `VARIANTS.L45gc` (cách hunk revert 2 dòng). `git merge-tree ws-unity HEAD` sạch; `node --check` bản gộp OK; bản gộp: slot 45 vẫn `U45g`, chưa có L45.json → lượt build làm 2 việc dưới.
- **L45r** = L45gc (Khai 19:2x: Thường, 20 TNT, không nhà xanh) + đúng 2 đổi Lead:
  1. B thấp hơn: `ns 4 → 3`, `fh 5.5 → 5.2` (22 → 15.6 m, −29 % cao và khối; 36 → 27 khối). Thua 82.0 / 83.7 % của report là G + A sập, B còn đứng: phần chiều cao (0.4 × 22/61) mất 14.4 điểm. Nay G + A sập, B đứng = 0.6 × (1 − 0.0432) + 0.4 × (1 − 15.6/61) = **87.2 %** (từ JSON xuất).
  2. Kính ít tấm, tấm to: `gcov.pane 1.8 → 3.6` (74 → 38 tấm kể cả mái). TNT vỡ mọi tấm kính có điểm gần nhất ≤ ~3.7 m (260 × 2.2 × (1 − d/3.8)^1.1 ≥ hp 14) → 1 quả = tấm của nó + 2 tấm bên (~10.8 m). Mặt x+ (bên phải góc mở màn, 14.6 m) còn 4 tấm: 1 quả ở tấm giữa lộ cả 2 trụ x+, 2 quả mở hết; mặt z+ 6 tấm 3.5 m. Kính vẫn che mọi trụ (ftip "Glass first." giữ).
  - Lời giải: `G:z+` floor 99 [1] / [4] (tấm trước 2 trụ z+), rồi 3 + 3 hai trụ z+, rồi dọn B (thường bỏ qua).
- Web (`/tmp/u264r/`): `check.js 45` exit 0, fails [] — 128 khối / 270 link (trước 173 / 374), đứng yên 0 link (trôi 0.003), far 18.1 / farT 17.3 < 19, lời giải **4.8 → 86.5 %** (bản c4c6a0ac 1.4 → 82.9 → 83.0). Bot mù web 6/vai (chỉ để so, cùng hạt): gioi bản gốc 0/6 (83.0), chỉ hạ B 0/6 (84.1), **L45r 6/6 (85.7)**; moi / thuong 0/6 ở cả 3 bản (bot web yếu, Unity 18:0x mù 11/12 với L45gc 30 TNT).
- JSON đã xuất sẵn: `/tmp/u264r/exp/L45.json` (126 KB, 128/270, stock 20, tier N, hard false, keepName null, 38 tấm `g7uGcov*` glass true).
- **Lượt build (U-264, LƯỢT RIÊNG — không đi cùng việc khác):**
  1. Sau khi relay gộp: `levels.js` dòng cuối `module.exports[45] = U45g;` → `module.exports[45] = U45r;` (thêm 1 dòng chú thích PREP 298). Dựng ở thư mục ws-unity: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/u264r/game-45s.html 45` + `EXPORT_OUT=unity/CityBlastU/Assets/Resources/Levels NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/export-levels.js /tmp/u264r/game-45s.html 45` (hoặc chép `/tmp/u264r/exp/L45.json` nếu `cmp` trùng). `.meta`: `git show c4c6a0ac:unity/CityBlastU/Assets/Resources/Levels/L45.json.meta > …/L45.json.meta` (GUID `d6d9eae9…`).
  2. refresh_unity(force) + **restart Play** (App cache level); compile 0; Map/Home 45 màn, L44 thắng → Next vào L45 (HUD 20 TNT, không Hard, không Net).
  3. Đứng yên 10 s 270/270; khung Plan 1080×1920 x 0.05–0.95 y 0.10–0.90; `m6phys 45:S` (B thấp hơn: xem OK(tipped)/stood, 0 SLIDE); `m6gate` 0.
  4. Kính: đặt 1 TNT lên tấm x+ giữa ở góc mở màn → đếm tấm vỡ + chụp ảnh thấy 2 trụ x+; 1 + 1 trên z+ [1]/[4] → trụ z+ lộ. Tấm 3.6 × 10 m đứng yên không đổ khi chưa nổ (trong bước 3).
  5. Lời giải mẫu `bench/play.cs` mode C 10/10 WIN; ca "G + A sập, B đứng" đo % thật (mong ~87).
  6. Tester mù TESTER.md 10 lượt 3 vai (Thường ≥ 8/10). Thua do B → B thêm `fh 5.2 → 4.8`; thua do G đứng sau kính → ghi tấm còn đứng, NEEDS_REVIEW (không tự cộng TNT: Khai chốt 20).
  7. Phiếu `levels-gd/U45/1-GD-SPEC.md`: thêm mục "L45r (PREP 298)" ở lượt build (PREP không sửa để khỏi xung đột với revert).
- Máy ảo (PREP 298): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2026-12-31 PREP (299): U-283 bench `tools/bench/u283.cs` (chưa sửa code game)
- STATE (ws-unity): `commit_awaiting_verdict: d5f4dde8` (U-264 L45r, lượt riêng) → không gộp ws-unity; tag tốt `cg-good-20261231-213229-6750-27126` đã nằm trong wt → không gộp gì.
- Việc ready đầu tiên của Claude không bị chặn: **U-283** (cần Unity). Đọc tĩnh lần 2 (sau PREP 295), luồng đúng trên giấy: `App.PlayRun` → `Overlays.PreLevel` (Hud.Hide(true); nút "play" gọi `Motion.FlashTransition()` rồi `done`) → `EndLevel` → `Game.Begin` (phase Build, `HudUp` → `Hud.Build` xoá `chipLive`, `RefreshChips`) → cùng frame `game.PrePaid(picks)` (Hard/Boss: `Intros.Due` rỗng nên không có nhánh thẻ) → `armed = "wreck"`, `ballSwings 2`, `paid.wreck 1`, Stock −1, `RefreshChips` → `Hud.ChipState(live)` → `chipLive` có wreck. Không chỗ nào xoá `armed`/`paid` trước lần vung đầu (chỉ `Chip()` bấm lại, `UseBoosterAt` sau 2 vung). `RefreshPlaceHint` ẩn dòng dock khi phase ≠ Plan (Build ~ tới 2.5 s), khi `Moment.ActiveDockHint` hoặc `tutor` → trong lúc Build chỉ thấy ô Ball sáng, không thấy chữ; khi vào Plan dòng = "Tap to Swing". Nghi ảnh test 18:35 chụp lúc lớp `sceneTransition` (FlashTransition) / thẻ chọn còn che hoặc trước khi Game mới dựng.
- **Lượt build (U-283):** compile 0 (không đổi C#); Play, Home trên màn hình; chạy body `unity/tools/bench/u283.cs` bằng execute_code → chờ `/tmp/cbm/u283.txt` có `DONE`. Bench tự: cho 2 Ball / 2 Net (bseen 1), PlayLevel L14 (Hard) bấm `t-wreck` + `play`, ghi `armed/paid/ballSwings/netOn/Stock/chipLive/hint/hintOn/dockMoment/tutor/flash` ở frame đầu có Game, frame Plan đầu, Plan + 2 s (+ ảnh `/tmp/cbm/u283-<lv>-*.png`); vung 2 lần bằng `Game.Tap` (mong: Stock chỉ −1, `armed null` sau vung 2); L20 (Boss) bấm `t-net` + `play`, 1 TNT plan[0] + Blast (mong: `paid.net 1 → 0`, Stock −1 tổng, `dome True`). Trả save Khai (PlayerPrefs + Save.D) cuối bench.
  - Nếu Plan + 2 s có `armed=wreck chipLive=[wreck] hint="Tap to Swing" hintOn=True` → kết luận "ảnh test chụp trước/che bởi chuyển cảnh", chép số + ảnh vào `mac-shots/u283/`, đóng việc (không sửa code).
  - Nếu `armed` hoặc `chipLive` trống ở Plan → lỗi thật: tìm chỗ xoá (đặt Debug.Log tạm ở setter / `Hud.Build` gọi lại sau PrePaid), sửa không đổi luật/số; chạy lại bench.
  - Lỗi tên field/type khi execute_code (bench viết không compile được ở PREP): sửa tên theo `Game.cs`/`Hud.cs`, không đổi logic.
- Máy ảo (PREP 299): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2026-12-31 22:0x BUILD (U-264 L45r, lượt riêng) — `2f11cf58`, `b532d712`, `fc62940b`
- Slot 45 = U45r, L45.json xuất lại (trùng `/tmp/u264r/exp`), `.meta` GUID d6d9eae9. Unity: đứng yên 270/270, khung trong, m6phys G/A/B OK(stood), lời giải 6/6, mù 3/3 (moi 95.8 đợt 1 với 5 TNT → có thể dễ; ghi cho Lead, không tự sửa).
- Bộ lái chạm thật (load / tap x y / blast / drag / shot / state qua `/tmp/cbm/cmd.txt`) viết tại chỗ trong execute_code, chưa lưu thành file bench.

## 2026-12-31 PREP (300): U-236 L46 Night Market — dựng lại web + xuất thử JSON (chưa vào Resources)
- STATE (ws-unity): `commit_awaiting_verdict: none`, PASS → gộp `cg-good-20261231-220134-6750-503` (xung đột chỉ ở notes-claude.md, giữ cả hai) `a8329a47`.
- Việc ready đầu: **U-283** — bench `tools/bench/u283.cs` đã có từ PREP 299, cần Unity, PREP không làm thêm được. Việc kế: **U-236** — L45 PASS (`test-20261231-2205`, 8/10) → L46.
- L46 (`levels.js` U46, không đổi từ PREP 220): `build.js /tmp/game.html /tmp/u236-46/game-46.html 46` + `check.js` (cần `NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib`) → exit 0, fails [], 343 / 728, đứng yên 0 (drift 0.004), plan 95.7, one 33.4 (C0), wrong 10.5, far 17.5 / farT 17.2. Xuất thử `EXPORT_OUT=/tmp/u236-46/exp node unity/tools/export-levels.js /tmp/u236-46/game-46.html 46` → `L46.json` 288 KB (stock 26, tier R, hard/boss false, keepName null, ftip "Start at the tall corner.", 1125 mảnh decor, plan 4 TNT). Phiếu U46: thêm dòng trạng thái PREP 300.
- **Lượt build — làm U-283 trước (không đổi C#). L46 đi cùng lượt được nếu U-283 chỉ ra kết luận/tài liệu; nếu U-283 phải sửa code thì L46 để lượt riêng sau** (FAIL một việc sẽ kéo theo việc kia).
  1. Ở thư mục ws-unity: `build.js /tmp/game.html /tmp/u236-46/game-46.html 46`, rồi `EXPORT_OUT=unity/CityBlastU/Assets/Resources/Levels … export-levels.js /tmp/u236-46/game-46.html 46` (hoặc chép `/tmp/u236-46/exp/L46.json` nếu `cmp` trùng). `.meta`: L46 chưa từng có trong git → để Unity tạo, commit cả `.meta`.
  2. refresh_unity(force) + **restart Play** (App cache level); compile 0; App 46 màn; Home(lv=45) = "Level 46", Home(lv=46) = "New Levels Soon"; thắng L46 → nút "Home". HUD 26 TNT, không Hard/Net/nhà xanh.
  3. Đứng yên 10 s 728/728 (C0 mái ngói nặng, gian 4 m × 24–26 m: xem có tự nghiêng); khung Plan 1080×1920 cả 7 gian trong x 0.05–0.95 y 0.10–0.90 (mũi B3/L3 gần camera: mép trái/phải/dưới); `m6phys 46:S` (C0, B1, L1) 0 SLIDE / 0 WRONGSIDE; `m6gate` 0; `gate0` U46.
  4. Lời giải mẫu `bench/play.cs` (plan trong JSON: trụ góc [0] `C0:x+`, `L1:z+`, `B2:x+`, `L2:z+`) 10/10 WIN, TB ≥ 90, ≥ 7/10 thắng đợt 1, mỗi cánh đổ hết ≥ 9/10. PhysX khác web: spread web min 88.7 là sát → nếu dây chuyền đứt giữa cánh (gian bị tì vỡ tại chỗ) thì thứ tự sửa theo phiếu §5: `shove` 1.5 → 2.5, rồi xem lại khe; KHÔNG bớt bom.
  5. Phê (§7 #6): đo thời gian mỗi cánh đổ hết sau cú nổ (≤ 3 s); fps/physAvg lúc sập (343 khối; L39 414 khối đang chạy được).
  6. Tester mù TESTER.md 10 lượt 3 vai, Nghỉ: thắng lần đầu 8–9/10. Ghi số TNT dư khi thắng (26 bom, lời giải 4 → chắc dư nhiều; màn Nghỉ nên chấp nhận).
  7. Phiếu U46: thêm mục "Unity (build)" với số đo; QUEUE U-236; ảnh `mac-shots/u236-46/`; dòng `metrics/runs.csv`.
- Máy ảo (PREP 300): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2026-12-31 PREP (301): U-236 L47 Crown Tower — dựng lại web + xuất thử JSON (chưa vào Resources)
- STATE (ws-unity): `commit_awaiting_verdict: 4beb356e` (Claude build U-283 + U-292) → không gộp ws-unity; gộp tag tốt `cg-good-20261231-230937-6750-7964` (Gemini U-284/U-289/U-285, sạch, không xung đột).
- Việc ready đầu: U-283 + U-292 đang chờ chấm; U-236 L46 đã chuẩn bị ở PREP 300 → việc kế **L47** (`levels.js` U47, không đổi từ PREP 222).
- Web: `build.js /tmp/game.html /tmp/u236-47/game-47.html 47` + `check.js … 47` (`NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib`) → exit 0, fails [], 151 / 320, đứng yên drift 0.012, plan 98.4 (đợt 1), one 0 % (1 quả/trụ: T đứng), occ45 web 4/4 + unity-old 4/4, far 18.0 / farT 17.5. Warn info: tầng trệt T là shop (tường x+/z+), không phải tường lesson.
- Xuất thử `EXPORT_OUT=/tmp/u236-47/exp … export-levels.js /tmp/u236-47/game-47.html 47` → `L47.json` 156 KB (tntStart 26, tier N, hard/boss false, keepName null, ftip "Blast under the heavy top.", 767 mảnh decor, plan 10 TNT: 3 + 3 ở `T:x+` [i 4] / [i 3], 2 + 2 ở D3 [i 116] / [i 118]). Phiếu U47: dòng trạng thái PREP 301.
- **Lượt build — L47 CHỈ sau khi L46 có PASS** (slot theo thứ tự; L46 làm theo kế hoạch PREP 300). Nếu L46 FAIL thì sửa L46, L47 đợi.
  1. Ở thư mục ws-unity: `build.js /tmp/game.html /tmp/u236-47/game-47.html 47`, rồi `EXPORT_OUT=unity/CityBlastU/Assets/Resources/Levels … export-levels.js /tmp/u236-47/game-47.html 47` (hoặc chép `/tmp/u236-47/exp/L47.json` nếu `cmp` trùng). `.meta`: L47 chưa có trong git → để Unity tạo, commit cả `.meta`.
  2. refresh_unity(force) + **restart Play** (App cache level); compile 0; App 47 màn; Home(lv=46) = "Level 47", Home(lv=47) = "New Levels Soon"; thắng L47 → nút "Home". HUD 26 TNT, không Hard/Net/nhà xanh.
  3. Đứng yên 10 s 151/151 (rủi ro chính: hộp đồng đua 4.5 m `ov 4.5` trên tháp 7 × 9 m tự kéo nghiêng — lệch thì `ov 4.5 → 4.0`); khung Plan 1080×1920: T 64 m + hộp + D1–D3 trong x 0.05–0.95 y 0.10–0.90 (dãy dài theo x, D3 ở x ≈ 17: xem mép phải; tràn thì thu khe D–D, không hạ tháp); `m6phys 47:S` (T phải OK(tipped) 6/6; chỉ ngồi xuống → `shove 3 → 5` + `shoveAll`); `m6gate` 0; `gate0` U47.
  4. Lời giải mẫu `bench/play.cs` 10/10 WIN, TB ≥ 90; đếm lượt T chạm D3 ≥ 7/10 (§5.6); đợt 1 ≥ 85 % ở phần lớn lượt.
  5. Bẫy (§7 #3): z+ 3 + 3 ở `T:z+` 5 lượt (mong 70–85 %, không thắng đợt 1 ≥ 4/5); x− 3 + 3 5 lượt — web T đổ hẳn về −x (69.8 %, lệch phiếu): ghi % Unity, chỉ khi x− THẮNG đợt 1 mới thử `ov 4.5 → 5.0` (đo lại §5.1 + lời giải). Thua là đủ cho Thường.
  6. Tester mù TESTER.md 10 lượt 3 vai; Thường ≈ 8/10 thắng lần đầu. Dễ quá (10/10 và z+ vẫn thắng) → dãy D `z −1` hoặc `pierTnt 3 → 4`; khó quá (≤ 6/10) → khe T–D1 11 → 9 m (đo occ45). KHÔNG bớt bom.
  7. Phiếu U47 mục "Unity (build)" có số; QUEUE U-236; ảnh `mac-shots/u236-47/`; dòng `metrics/runs.csv`.
- Ghi cho Lead: `2-ART.md` của U47 đã có (Gemini); màu trong `levels.js` U47 vẫn là bản PREP 222 (ngà / đồng-nâu / sa thạch) — đổi màu là việc art, PREP không đụng.
- **L48, L49 (cùng PREP 301, chỉ đo web, không sửa `levels.js`):** `check.js 48` exit 0, 80 / 158, drift 0.013, plan 100, occ45 web 7/7, unity-old 6/7 (A:2 sau B — như PREP 224); `check.js 49` exit 0, 273 / 596, drift 0.027, plan 98.3, occ45 web 24/36. Xuất thử `/tmp/u236-48/exp/L48.json` (32 TNT, plan 12) và `/tmp/u236-49/exp/L49.json` (26 TNT, plan 8). Lưu ý: log export L48 ghi web plan `phase settle, final 0, result null` (bộ chạy plan của export dừng lúc còn settle; check.js cùng bản đo 100 %) → JSON vẫn đủ plan, lượt build đo lời giải bằng `bench/play.cs`, không dựa số web trong log export. L49 §0 còn NEEDS_REVIEW → không xuất vào game trước khi có trả lời. Thứ tự vẫn L46 → L47 → L48 → L49, mỗi màn sau PASS màn trước.
- Máy ảo (PREP 301): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2026-12-31 23:4x BUILD (MERGED=5): U-283 done (không lỗi), U-292 nộp chấm (`eea99353`)
- U-283: bench chạy được sau khi sửa `Object` mơ hồ (codedom); kết luận ảnh test chụp trước Plan. U-292: L1 vòng 2 dời dọc trụ (65.6 pt), thẻ mẹo theo cờ `tipL<n>` ghi lúc thua, L3 huỷ Moment ngay + `Tutor.Boxed()`.
- Ghi chú: `Screen.width` trong `EditorApplication.update` báo cỡ cửa sổ editor (2412×1318), ảnh/camera vẫn 1080×1920 — đo bằng `Camera.main`/ảnh, không dùng Screen.
- Kế tiếp theo QUEUE: U-293 (âm thanh lượt 2), rồi L46 (`/tmp/u236-46/`, PREP 300).

## 2026-12-31 PREP (302): U-293 âm thanh lượt 2 — code + bench (`4cfee60c`), chưa compile
- STATE (ws-unity): `commit_awaiting_verdict: none`, last_good `cg-good-20261231-233235-6750-23265` → gộp tag (xung đột chỉ ở notes-claude.md, giữ cả hai, `c7c27220`).
- Việc ready đầu: U-293 (U-283 + U-292 đã PASS `4beb356e`). File Khai chọn KHÔNG đổi (Resources/Audio nguyên).
- Đổi gì:
  1. **`Scripts/AudioLimiter.cs` (MỚI, phần gameplay âm thanh như AudioMan):** MonoBehaviour `OnAudioFilterRead` gắn trên object `listener` (con của AudioMan) = bus chính (nhạc + mọi hiệu ứng). Nhìn trước 1.5 ms (72 mẫu @48k, deque min), gain nhắm −2 dBFS, nhả 120 ms, soft clip từ −1.5 dBFS không vượt −1 dBFS. Dưới ngưỡng: đi thẳng (chỉ trễ 1.5 ms). Đồng hồ cho bench: `peakIn/peakOut/minGain/overs`, `on=false` để đo "trước". Lý do: mọi file sx2_* đỉnh −1 dBFS (đo python: boom_first/brick_break/concrete/place/press/sky đều −1.00) → chồng 2 quả là vượt 0 dBFS.
  2. **`AudioMan.cs`:** nhạc hạ theo dB −12 dB (= 0.25 cũ) vào 80 ms / ra 600 ms (cũ: MoveTowards tuyến tính 0.4 s hai chiều); công tắc Music 0.15 s; menu→play (cùng bài, −3 dB) trượt 0.8 s thay vì bậc; tắt Sound → `StopEffects()` dừng pool + sfx + voice ngay frame đó; `Boom()` khi đủ 5 giọng thì bỏ quả **nhỏ nhất** (cũ: cũ nhất = quả đầu to nhất bị cắt); `Play()` không lấy giọng đang giữ (`poolKeep`: nổ âm lượng 1 = quả đầu/cuối/thùng đỏ) trừ khi cả 16 đều giữ; vật liệu `MAT` (brick+brick_break, wood+wood_knock, concrete+pancake, glass, steel, rubble): tối đa 3 lần bắt đầu/150 ms mỗi loại, tông theo vòng `MAT_PITCH` (1, 1.045, 0.97, 1.07, 0.945, 1.02, 0.93, 1.055) × ±1 % thay cho random ±8 %; đếm `matDropped`.
  3. **`Game.cs`:** rung nổ đầu khi là chồng (`boom_stack_head`) bỏ trễ 25 ms (file boom_stack đỉnh ở 2–5 ms; boom_first −3 dB ở 26 ms → giữ 25 ms); âm mới cho sự kiện câm: Net bật (`NetUp`) = `upgrade` 0.8; Ball vung = `press` 0.7 pitch 0.8; Strike rơi (lúc marker) = `tick` pitch 0.75. **Đây là chọn của Claude, chưa nghe được** — lượt build nghe thử, không hợp thì đổi id (chỉ dùng âm có sẵn).
  4. **`Screens.cs` / `Overlays.cs` (phần logic):** Sound/Music trong Settings và thẻ Pause `Save.Write()` ngay khi gạt (cũ: thẻ Pause không lưu); quà ngày (`ClaimDailyGiftNow`) thêm `star` trước `coin`.
  - Soát sự kiện (4): thùng đỏ `boom_stack` ✓, mở rương/quà `star` ✓ (Overlays 795/1411), mở khoá `unlock`/`new` ✓, xu bay `coin` ✓, hết bom = thẻ thua `lose` ✓, Strike đập `sky` ✓, Ball đập `ball` ✓; thiếu: Net bật, Ball vung, Strike rơi → đã thêm (mục 3).
  - (5) iOS: `ProjectSettings.asset` `muteOtherAudioSources: 0` (Ambient, nhạc máy người chơi không bị tắt) — giữ nguyên, PREP không đụng ProjectSettings. Xuống nền/quay lại: Unity tự dừng/tiếp AudioSource; `App.OnApplicationPause` không đụng âm → kiểm trên máy nếu có.
- **Lượt build kiểm:**
  1. refresh_unity(force), compile 0 lỗi; Unity tạo `AudioLimiter.cs.meta` → commit kèm. Console 0 (không cảnh báo "class not in file" vì tên file trùng).
  2. Play, chạy `unity/tools/bench/u293.cs` (execute_code; kết quả `/tmp/cbm/u293.txt`, DONE cuối). Bảng trước (limiter off) / sau (on) cho L8, L15, L31, L41: cần **out ≤ −1.00 dBFS** ở run "on", GetOutputData ≤ −1 dBFS; FPS run on ≈ run off (chênh < 2 fps); duck −11 dB trong ~80–150 ms sau BLAST (Duck gọi ở 3-2-1 xong), về −1 dB ~600 ms sau khi hết hạn duck. Nếu `placed` = 0 ở màn nào (plan rỗng) → thay màn đó bằng màn có plan, ghi lại.
  3. Switch: "voices playing after" = 0; Music off < 0.01 trong ≤ 200 ms; Music on lại volume > 0 và đang chạy.
  4. Nghe 1 lượt L8 + một màn có Ball/Strike/Net (L14 Hard chọn Ball, L20 Boss chọn Net): ba âm mới không chói/không lạc; thấy sai → đổi id/âm lượng ở 3 dòng `U-293` trong `Game.cs`.
  5. Ghi bảng đỉnh/mức + danh sách sự kiện → âm vào report build, QUEUE U-293.
- Rủi ro: (a) OnAudioFilterRead trên listener thêm DSP trên luồng audio — rất nhẹ (~100k phép/1024 mẫu) nhưng xem `Audio` trong Profiler nếu FPS tụt; (b) trễ 1.5 ms toàn bộ âm — không nghe ra; (c) nếu limiter làm nổ "dẹt" quá (min gain < −8 dB), hạ âm lượng `boom_follow` trong Boom (0.55 kr → 0.45 kr) thay vì nới trần.
- Máy ảo (PREP 302): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2027-01-01 00:3x BUILD (MERGED=8): U-293 nộp chấm
- Compile 0; bench u293 sửa (đặt bom → chờ 2.5 s → BLAST; lần đầu +19.6 dBFS là 12 tiếng `place` trùng pha do đặt 22 TNT trong 1 frame). BLAST: off +0.9…+5.5 → on −1.92…−1.97 dBFS, nén ≤ 5.8 dB.
- Editor đang `audioMasterMute = True` → `GetOutputData` luôn 0; đo bằng đồng hồ `AudioLimiter` (trên luồng audio). Đừng bật tiếng lúc đêm.
- Ball vung / Net / Strike: âm mới phát đúng lúc (bộ ghi giọng). Chưa nghe bằng tai.
- Kế tiếp theo QUEUE: L46 (`/tmp/u236-46/`, PREP 300), lượt riêng.

## 2027-01-01 PREP (303): U-236 L47 → L47k (thêm nhà xanh theo Lead), kế hoạch kiểm L48
- STATE (ws-unity): `commit_awaiting_verdict: b789e2c1` (U-293 build của Claude) → KHÔNG gộp ws-unity; gộp tag tốt `cg-good-20270101-000023-6750-10138` (Gemini U-287 + U-286g, sạch, không xung đột).
- Việc ready: U-293 đang chờ chấm; U-236 L46 (PREP 300) và L47 (PREP 301) đã chuẩn bị. Soát lại lệnh Lead 31/12 22:4x: "ít nhất một trong L46–L48 có nhà xanh" — cả ba bản xuất thử ở `/tmp/u236-4x/exp` đều `keepName null` (L46 Nghỉ, L47 phiếu cũ ghi "không toà xanh vì L45 vừa dùng" — nhưng L45 cuối cùng = L45r KHÔNG nhà xanh; L48 Khó #06 hai cụm). → chọn L47 (mẫu L26: tháp phải ngã +x lên dãy, nhà xanh ở bãi trống z+).
- Đổi (`levels.js`, chỉ web/levelgen): `U47k` = U47 + `keeps [keep6 'the school' x −12 z 11 floors 3 cx 3 cz 2]` + `keepMax 0.05` + pad `(−0.5, 1.5) r 20` (góc xa của trường 20.6 m từ gốc; farT các đích không đổi 17.5) + occInfo. `module.exports[47] = U47k`; `VARIANT=L47n` = U47 cũ (build trùng byte `/tmp/u236-47/game-47.html`). Không đổi U46/U48, không đổi code Unity.
- Web (`/tmp/u236-47k/`): `check.js 47` exit 0, fails [], 188 / 381, drift 0.012, plan 96.1 (đợt 1), far 19.2, occ45 web 3/4 (T:2 = trụ x− z+ (−15.5, 3.5) khuất sau trường: mặt sai, chỉ ghi) / unity-old 4/4. Spread 20 (bản sửa `/tmp/p47k-tool/spreadk.js` có cờ chạm nhà xanh): TB 92.2 min 85.4, 20/20 thắng, 0 lượt chạm trường (U47 cùng công cụ: 93.5 / 85.9). Bẫy (`/tmp/p47k-tool/probe.js`): z+ 3 + 3 → **OOPS** 68.5 % (trường hỏng 78 %); x+ [0] ×3 + z+ [0] ×3 (trụ x− z+) → OOPS 69.4 %; x− 3 + 3 → 69.8 % không OOPS (như U47). Ghi chú: trên web U47 cũ bẫy z+ cũng chỉ 69.8 % (phiếu ước 84 %).
- Xuất thử `EXPORT_OUT=/tmp/u236-47k/exp … export-levels.js /tmp/u236-47k/game-47k.html 47` → `L47.json` 185 KB (188 khối, 37 khối keep, keepName "the school", tier N, 26 TNT, plan 10 = 3 + 3 `T:x+` [i 4] / [i 3] + 4 dọn D3). Thẻ thua / Hold to See chọn `card-keep-school` theo keepName (Overlays.KeepSpriteForLevel), không cần sửa code.
- **Lượt build L47 (vẫn CHỈ sau L46 PASS) — thay bước 1–6 của PREP 301 như sau:**
  1. Ở ws-unity: `build.js /tmp/game.html /tmp/u236-47/game-47.html 47` (giờ ra L47k), `EXPORT_OUT=unity/CityBlastU/Assets/Resources/Levels … export-levels.js … 47`; `cmp` với `/tmp/u236-47k/exp/L47.json`. `.meta` để Unity tạo.
  2. refresh_unity(force) + restart Play; HUD 26 TNT, **có ô Net** (U-277: có keep), bảng trước màn có ô Net; không Hard.
  3. Đứng yên 10 s 188/188 (trường 37 khối không lún/không nứt); khung Plan 1080×1920: T 64 m + D1–D3 + **trường** trong x 0.05–0.95 y 0.10–0.90 (trường ở gần camera, phía dưới-trái: xem mép dưới; tràn thì dời trường `x −12 → −11` trước, không hạ tháp).
  4. Lời giải `bench/play.cs` 10/10 WIN, TB ≥ 90, **0 OOPS** (rủi ro chính như L26 20–21/12: lõi T nảy ngược về phía trường; có OOPS → trường `z 11 → 12.5` + pad dz 2, hoặc `shove 3 → 5 + shoveAll` (L26 dùng 8)); T chạm D3 ≥ 7/10.
  5. Bẫy: z+ 3 + 3 5 lượt → mong OOPS ≥ 4/5; x− 3 + 3 5 lượt → ghi %. 1 quả/trụ → T đứng, không OOPS.
  6. Tester mù TESTER.md 10 lượt 3 vai; Thường ≈ 8/10. **Khó quá (≤ 6/10) vì OOPS** → lùi `VARIANT=L47n` (bản không nhà xanh, đã đo PREP 301) rồi ghi NEEDS_REVIEW cho Lead "L46–L48 không màn nào có nhà xanh"; khó quá vì lý do khác → như PREP 301 mục 6. KHÔNG bớt bom.
  7. Phiếu U47 mục Unity có số; QUEUE U-236 ghi "L47 = L47k (nhà xanh, Lead 22:4x)".
- **Lượt build L48 (sau L47 PASS; phiếu `U48/1-GD-SPEC.md` §5/§7 đã đủ bài, dưới đây là thứ tự Unity):**
  1. `build.js … 48` + export như L47; `cmp` với `/tmp/u236-48/exp/L48.json` (97 KB, 80 khối, 32 TNT, tier H, hard true, plan 12 = 4 ở A [i 2] + 4 B [i 42] + 4 B [i 40]). Log export ghi plan `phase settle` (xem PREP 301) → đo lời giải bằng `bench/play.cs`, không dựa log.
  2. restart Play; App 48 màn; băng HARD; HUD 32 TNT, không ô Net (không keep).
  3. Đứng yên 10 s 80/80 (A như L38: khung thép + 1 trụ; B 6 trụ `pw 2.6`); khung Plan: A 62 + B 58 trong x 0.05–0.95 y 0.10–0.90 (tràn y → B `hs 58 → 55`, không dời toà).
  4. `m6phys 48:S` B OK(tipped) 6/6 (`shove 7 + shoveAll`); `m6gate` 0; gate0 U48.
  5. Lời giải 10/10 WIN TB ≥ 90; 2 đợt (A 4 rồi B 4 + 4) đợt 2 ≥ 95.
  6. Bẫy 5 lượt mỗi bài: A trụ ×3 → A đứng; B 3 + 3 → B đứng; B không kề (z+ [x−] + [x+]) → B đứng (`reach 1.1 → 1.0` nếu đổ); thép A 14 → ghi % và hướng ngã (web −x, Unity L38 +x).
  7. Mù 10 lượt 3 vai: Khó 3–5/10; ghi số thua ≈ 30 % (bỏ một cụm) và số thua vì đốt thép. Lệch dải: §7 phiếu (dễ → `pierTnt 4 → 5` + `pw 3.0`; khó → `ftnt 14 → 11` hoặc NEEDS_REVIEW). KHÔNG bớt bom.
- L49: §0 vẫn NEEDS_REVIEW → không xuất.
- Máy ảo (PREP 303): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2027-01-01 PREP (304): U-236 L49 — gỡ "§0 NEEDS_REVIEW" ghi nhầm, kế hoạch build L49
- STATE (ws-unity): `commit_awaiting_verdict: cb458a72` (L46 build của Claude) → KHÔNG gộp ws-unity; wt đã ở tag tốt mới nhất `cg-good-20270101-002043-6750-14576` (HEAD `9faf0d4d`), không gộp gì.
- Việc ready: U-236. L46 chờ chấm; L47k (PREP 303) và L48 (PREP 301/303) đã có kế hoạch build. U-197 là việc dự phòng "khi U-236 kẹt" (cần Unity để đo lại trước) → chưa làm.
- **L49 §0 không còn chờ:** QUEUE U-236 ghi "HƯỚNG ĐÃ CHỌN 30/12 11h … L49 = (a) 5 toà, `far` giữ ≤ 17" (NEEDS_REVIEW dòng 30/12 05:4x cũng có "[ĐÃ CHỌN 30/12 11h]"). PREP 301 ghi "§0 vẫn NEEDS_REVIEW" là nhầm. Đã sửa dòng trạng thái + §8 phiếu `U49/1-GD-SPEC.md`; sửa thêm câu §8 "tháp đổ trọn chỉ với 1 trụ góc" (trái với §9: 1 trụ góc ×3 → tháp đứng 2–7 %, cần cặp 3 + 3).
- Web: `build.js /tmp/game.html /tmp/u236-49b/game-49.html 49` **trùng byte** `/tmp/u236-49/game-49.html` (PREP 301) → `check.js 49` exit 0, 273 / 596, drift 0.027, plan 98.3, spread 97.7 / 91.6 vẫn đúng. Bản xuất thử `/tmp/u236-49/exp/L49.json` (273 khối, 26 TNT, tier R, keepName null, ftip "Start from the smallest house."). Màu U49 trong `levels.js` khớp `2-ART.md` PA1 (#CE7E5E / #E3B463 / #E8C890 / … / chóp #499488). Không đổi `levels.js`, không đổi C#.
- **Lượt build L49 (CHỈ sau L48 PASS, một màn một lượt):**
  1. Ở ws-unity: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/u236-49/game-49.html 49`; `EXPORT_OUT=unity/CityBlastU/Assets/Resources/Levels … export-levels.js /tmp/u236-49/game-49.html 49`; `cmp` với `/tmp/u236-49/exp/L49.json` (nếu `/tmp` mất sau khởi động lại: dựng lại như trên, xuất ra `/tmp/u236-49/exp` trước rồi so với bản trong Resources). `.meta` để Unity tạo, commit kèm.
  2. refresh_unity(force) + restart Play (App cache level) → App 49 màn; Home sau L48 = "Level 49", sau L49 = "New Levels Soon"; Map khu 5 đủ 10 ô L40–L49. HUD 26 TNT, không ô Net (không keep), không băng HARD.
  3. Đứng yên 10 s: 596/596 bond (S2 4 × 36 m mảnh, tháp đội chóp đèn lồng). Khung Plan 1080×1920: tháp 60 m (mép trên) + W1 / S1 (mép trái/phải) trong x 0.05–0.95 y 0.10–0.90; đo thêm 1320×2868. Tràn mép trên → báo, KHÔNG hạ tháp trong lượt build (ghi để PREP sau sửa ở web).
  4. `m6phys 49:S` T OK(tipped) không SLIDE / WRONGSIDE (T có `shoveAll`); `m6gate` 0; gate0 U49.
  5. Lời giải `bench/play.cs` ≥ 10 lượt: 10/10 WIN, TB ≥ 90, ≥ 7/10 thắng đợt 1, mỗi cánh 2/2 nhà đổ ≥ 9/10. **Rủi ro chính = chuỗi thấp → cao**: W2/S2 (`shove 2.5`) chỉ tựa vào lưng tháp không đổ. Đứt → (a) `shove 2.5 → 3.5` ở W2/S2 trong `levels.js`, xuất lại; (b) W2 28 → 24, S2 36 → 30. KHÔNG bớt bom.
  6. Bẫy 3 lượt mỗi bài: T 3 quả một trụ góc → T đứng (đúng web); T cặp z+ 3 + 3 → ghi hướng ngã; "tháp trước, đợt 2 cả 4 nhà" → thắng (web 98.1 %).
  7. Mù TESTER.md 10 lượt 3 vai (moi 4, thuong 3, gioi 3): Nghỉ 8–9/10. Ghi số lượt người chơi dồn ≥ 3 quả vào một trụ tháp (web: tháp đứng). < 8/10 → nhà trong `pierTnt 1 + brittle 1` hoặc `gn 2` (phiếu §9), không bớt bom; > 9/10 → giữ (màn Nghỉ kết lô, §8).
  8. Phiếu U49 mục Unity có số; QUEUE U-236; ảnh `mac-shots/u236-49/`; dòng `metrics/runs.csv`.
- Máy ảo (PREP 304): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2027-01-01 PREP (305): không có việc code mới; L47k sẵn sàng build
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20270101-004652-6750-23047` (L46 PASS, `test-20270101-0050`: mù 10/10, 0 OOPS, dư trung vị 18 TNT — trên dải Nghỉ 8–9/10, Gemini gợi ý 18–20 TNT: chỉ ghi để Lead quyết, KHÔNG bớt bom). Gộp tag đó vào wt (sạch, `13bdb2b1`).
- Lượt build kế của Claude = **L47 = L47k** theo đúng 7 bước PREP 303 (`levels.js` vẫn `module.exports[47] = U47k`; `/tmp/u236-47k/exp/L47.json` + `game-47k.html` / `game-47n.html` còn). Sau đó L48 (PREP 301/303), L49 (PREP 304); `/tmp/u236-48/exp/L48.json`, `/tmp/u236-49/exp/L49.json` còn.
- Lượt build L46 PASS → lượt build L47 sửa dòng QUEUE U-236 ("L46 PASS 00:50, mù 10/10 dư 18") — PREP không ghi QUEUE để khỏi xung đột.
- Việc khác đã soát, không chuẩn bị được ở PREP: U-197 (Lead: "đo lại trước ở bản hiện tại" → cần Unity; PLAN-1.1 đã bỏ phần L18: "L18 bỏ nhãn Khó, không làm lại kết cấu" → U-197 chỉ còn L24/L19/L15); U-258 bước 2 chờ U-259 (Gemini, chưa làm) — không commit `Order` sớm vì relay gộp wt vào ws-unity ở lượt build.
- Ghi cho Lead: PLAN-1.1 "47←48, 48←49, 49←47" → khi U-258 bước 2 bật, file L47 (Thường, phiếu ghi "trước L48 Khó") chơi ở vị trí 49, file L48 (Khó) ở vị trí 47; phiếu U47/U48/U49 viết theo số file. Không đổi gì, chỉ ghi.
- Máy ảo (PREP 305): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2027-01-01 PREP (306): chờ chấm L47, không có việc code mới
- STATE (ws-unity): `commit_awaiting_verdict: 0a2b1668` (L47 build của Claude, Gemini đang chấm) → KHÔNG gộp; wt giữ ở `7b90e247` (tag tốt `cg-good-20270101-004652-6750-23047`). FAIL gần nhất (`test-20270101-0140`, shop art `3a273764`) là việc của Gemini, không phải của Claude.
- Lượt build kế của Claude: nếu L47 PASS → L48 (PREP 301/303), rồi L49 (PREP 304), mỗi lượt một màn. Nếu L47 FAIL kiểu "ngã đúng về phải mà mảnh văng ngược tới trường" ≥ 3 lượt → theo handoff: lùi bản `L47n` (không nhà xanh, `/tmp/u236-47k/game-47n.html`) hoặc dời trường xa hơn trong `levels.js`; KHÔNG bớt bom.
- Máy ảo (PREP 306): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2027-01-01 PREP (307): U-236 L47 sửa sau FAIL `test-20270101-0232` (build `0a2b1668`, mù 0/3, 3 OOPS)
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20270101-004652-6750-23047` (đã gộp ở PREP 305) → không gộp gì. Các commit L47 của build (`75544d46`, `7ff18510`, `1268a30c`, `0a2b1668`) đã bị trả khỏi ws-unity, chỉ còn ở `loop-keep/0a2b1668`; số Unity của `7ff18510` (shove 8 + shoveAll, trường z 16, pad `(−0.5, 2) r 22`) chép tay vào `levels.js` U47k.
- Lỗi gốc (report §4): kính x+ tầng trệt phủ khe rỗng 5.0 m giữa 2 trụ x+; chạm ở z ≈ 0 gắn TNT cách hộp trụ 2.1 m → ×3 chỉ 459 < hp 640 → 1 trụ, không cặp, T sụp tại chỗ đè trường. Phụ: mặt z+ (trường) cũng kính shop → nhầm mặt ở q3.
- `7b5680b0` (chỉ `levels.js` + phiếu U47): T `gz 2 → 3` (trụ giữa z 0 mỗi mặt x, khe 1.5 m, ≤ 0.75 m tới trụ: ×3 = 664 ≥ 640), `reach 1.5 → 2.1` (gap 3.5: hai góc x+ cách 7.0 ≤ 7.35 vẫn cặp), `gwall.shop ['x+']` (z+ thành tường bê tông). Lời giải 2 góc x+ `[0]`/`[2]`. 26 TNT, pierTnt 3 giữ nguyên. Không đổi C#. L47n (`VARIANT=L47n` = U47 gốc) vẫn là T 2 × 2 cũ: cùng lỗi khe, đừng lùi về nó mà không sửa T.
- Web `/tmp/u236-47m/game-47m.html`: check exit 0, 202 / 417, drift 0.019, plan 92.7, far 22.3 (r 22), occ45 6/6; spread 20 TB 90.9 min 85.5; bài thêm (`/tmp/u236-47m/tools/probe.js`): góc z+ + giữa 87.7 ✓, góc z− + giữa 88.4 ✓, giữa ×3 T đứng, 1 quả/trụ 0 %, 2 + 2 góc 0 %, z+ 3 + 3 OOPS (trường 94 %), x− 3 + 3 4.2 % không OOPS. Xuất thử `/tmp/u236-47m/exp/L47.json` (196 KB, group T 6 trụ, gap 3.5, reach 2.1, shove 8).
- **Lượt build L47 (lần 2):**
  1. Ở ws-unity: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/u236-47m/game-47m.html 47`; `EXPORT_OUT=unity/CityBlastU/Assets/Resources/Levels NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/export-levels.js /tmp/u236-47m/game-47m.html 47`; `cmp` với `/tmp/u236-47m/exp/L47.json`. `.meta` giữ GUID cũ: `git show 75544d46:unity/CityBlastU/Assets/Resources/Levels/L47.json.meta > …/L47.json.meta`.
  2. refresh_unity(force) + compile, restart Play → App 47 màn; Home(lv=46) "Level 47", Home(lv=47) "New Levels Soon". HUD 26 TNT, Net có, `keepMax 5 %`.
  3. Đứng yên 10 s 417/417 bond (6 trụ). Khung Plan 1080×1920 + 1320×2868 (trường z 16 đã đo ở build trước: x 0.198–0.770). Ảnh mở màn: mặt z+ tầng trệt giờ là tường bê tông, x+ còn kính.
  4. **Đúng bài lỗi report:** `Game.Tap` thật ở q0: ×3 `(435, 600)` + ×3 `(500, 640)` (thuong-1) và ×2 `(435,600)` + 1 `(468,620)` + ×2 `(500,640)` (moi-1) → ghi `Game.Aim` trụ nào, khoảng cách tới hộp trụ (muốn ≤ 0.8 m), T phải ngã +x (`T_dxAll` ~30 m), 0 OOPS. Mỗi bài 3 lượt. Quét `tools/bench/tapgrid.cs` (nếu chạy được) trên mặt x+ tầng trệt: mọi điểm chạm ≤ 0.8 m tới trụ.
  5. `m6phys 47:S` T (giờ 3 trụ x+ trong dải ngoài) OK(tipped) 3/3, D1–D3 như trước; `m6gate` 0; `gate0 U47`.
  6. Lời giải mẫu ≥ 10 lượt: ≥ 9/10 WIN, 0 OOPS. Bẫy z+ 3 + 3 → OOPS (đúng thiết kế); giữa ×3 → T đứng; góc + giữa 3 + 3 → thắng.
  7. Mù bên dựng 3 lượt (moi/thuong/gioi) qua `Game.Tap`, có xoay q3: ghi OOPS kiểu (a)/(b). Kiểu (b) còn → KHÔNG nộp; thử (i) `pierTnt 3 → 2.6` chỉ cho T (cả ba trụ x+ vẫn cần ×3 ở mặt, hp = per × 2.2 ≈ 541; ×2 sát trụ 520 vẫn không cắt) hoặc (ii) shove 8 → 10; ghi số. Không bớt bom.
  8. Phiếu U47 mục Unity, QUEUE U-236, `runs.csv`, ảnh `mac-shots/u236-47b/`, handoff ghi rõ cho Gemini: lần này kiểm lại đúng 2 bài chạm của `test-20270101-0232`.
- Máy ảo (PREP 307): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2027-01-01 PREP (308): chờ chấm L47p, không có việc code mới
- STATE (ws-unity): `commit_awaiting_verdict: 5edf8501` (build L47 = L47p của Claude: U47 gốc + sửa tháp PREP 307, `0a8edf53`) → KHÔNG gộp; `last_good_tag` mới `cg-good-20270101-025902-6750-23210` sẽ gộp ở PREP sau khi hết chờ chấm. wt giữ ở `9e4fb84a`.
- Lượt build kế của Claude: L47 PASS → L48 (PREP 301/303, `/tmp/u236-48/exp/L48.json`), rồi L49 (PREP 304, `/tmp/u236-49/exp/L49.json`), một màn một lượt. L47 FAIL → đọc report mới; L47p đã bỏ nhà xanh, nên hướng còn lại là dời trường xa hơn trong `levels.js` hoặc `pierTnt`/shove theo bước 7 PREP 307; KHÔNG bớt bom.
- Máy ảo (PREP 308): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2027-01-01 PREP (310): U-236 L48 = L48k (bệnh viện xanh an toàn ở góc sau), xong phần web
- STATE (ws-unity): `commit_awaiting_verdict: c0327d5c` (U-295 L2 của Claude, Gemini đang chấm) → KHÔNG gộp; wt giữ ở `e511c0e9`.
- PREP 309 bị ngắt giữa chừng, để lại `levels.js` chưa commit (U48k) với chú thích sai hướng ("góc −x −z"; thật ra bệnh viện ở x 16 z 14 = góc +x +z, giữa hai hướng ngã đúng). Đã sửa chú thích, đặt `module.exports[48] = U48k`, ghi phiếu `U48/1-GD-SPEC.md` §10.
- Web: `/tmp/u236-48k2/game-48k.html` (khác bản PREP 309 chỉ ở chữ occInfo), `check.js 48` exit 0, plan 100, drift 0.013, far 21.3 / padR 22. Probe 14 bài: **keep 0 % ở cả 14**, lời giải cách bệnh viện ≥ 15 m → đạt điều kiện QUEUE "nhà xanh ở L48 chỉ khi đứng ngoài tầm văng". Xuất thử `/tmp/u236-48k2/exp/L48.json` (119 KB, 32 TNT, keep 31 khối, plan 12). Log export vẫn ghi `phase settle` như PREP 301 → đo lời giải bằng `bench/play.cs`.
- Không đổi C#.
- **Lượt build L48 (sau khi U-295 có phán quyết; thay bước 1–3 của PREP 301/303):**
  1. Ở ws-unity: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/u236-48k2/game-48k.html 48`; `EXPORT_OUT=unity/CityBlastU/Assets/Resources/Levels NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/export-levels.js /tmp/u236-48k2/game-48k.html 48`; `cmp` với `/tmp/u236-48k2/exp/L48.json`. `.meta` để Unity tạo, commit kèm. (`/tmp` mất → dựng lại như trên.)
  2. refresh_unity(force) + restart Play → App 48 màn; Home(lv=47) "Level 48", Home(lv=48) "New Levels Soon"; băng HARD; HUD 32 TNT, **có ô Net** (giờ có keep), `keepMax 5 %`.
  3. Đứng yên 10 s: mọi bond còn (web 211). Khung Plan 1080×1920 + 1320×2868: A 62 + B 58 **và bệnh viện** (U-89 keep vào khung) trong x 0.05–0.95 y 0.10–0.90. Tràn → chỉnh `pad` trước, rồi `hs` của B 58 → 55; KHÔNG dời toà. Ảnh mở màn: bệnh viện ở phía sau, không che trụ A x+ / B z+ (nếu ra phía trước che trụ thì Unity lật trục khác web: báo, lùi `L48n`).
  4. `m6phys 48:S` B OK(tipped) 6/6; `m6gate` 0; `gate0 U48`.
  5. Lời giải `bench/play.cs` 10 lượt: 10/10 WIN TB ≥ 90, **0 OOPS, % keep hỏng 0**; ghi khoảng cách mảnh gần nhất tới bệnh viện.
  6. Bẫy 3 lượt mỗi bài (TESTER: sửa kết cấu 3 lượt): B z+ [0]+[1], B x+ cặp, A thép ×14 → ghi % và có chạm bệnh viện không. Chạm ở bài SAI thì được (OOPS là hậu quả đúng); chạm ở lời giải / bài đúng → lùi `L48n` theo Lead, ghi lý do.
  7. Mù 10 lượt 3 vai (TESTER.md): Khó 3–5/10; ghi số OOPS. KHÔNG bớt bom. Phần còn lại như PREP 303 bước 6–7.
  8. Phiếu U48 §10 thêm số Unity, QUEUE U-236, `runs.csv`, ảnh `mac-shots/u236-48/`.
- Máy ảo (PREP 310): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2027-01-01 PREP (311): U-295 PASS, lượt build kế = L48 (L48k), không có việc code mới
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20270101-041135-6750-13075` (U-295 PASS, `test-20270101-0415`). Gộp tag đó vào wt (sạch, `4623d325`).
- Lượt build kế của Claude = **L48 = L48k** theo đúng 8 bước PREP 310 (`levels.js` `module.exports[48] = U48k`; `/tmp/u236-48k2/game-48k.html` + `/tmp/u236-48k2/exp/L48.json` còn, `/tmp/game.html`, `/tmp/cbu-node/node_modules`, `/tmp/cb-libs/lib` còn). Sau L48 PASS → L49 (PREP 304; `/tmp/u236-49/game-49.html` + `exp/L49.json` còn), một màn một lượt.
- Lượt build L48 sửa dòng QUEUE U-236 (ghi "L47 PASS 03:43", U-295 PASS 04:15) — PREP không ghi QUEUE.
- Việc ready khác của Claude đã soát (U-184, U-188, U-197, U-211, U-217/218): không có việc nào bị FAIL đang chờ sửa; U-197 cần đo trên Unity trước, là dự phòng khi U-236 kẹt.
- Máy ảo (PREP 311): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2027-01-01 PREP (312): chờ chấm L48n, lượt build kế = L49, không có việc code mới
- STATE (ws-unity): `commit_awaiting_verdict: 8c789284` (build L48n của Claude, Gemini chấm). `last_good_tag` mới `cg-good-20270101-044445-6750-4283` (đã chấm PASS) → gộp tag vào wt (sạch, `1cd5d111`); KHÔNG gộp ws-unity.
- L48 = L48n (lượt build 05:0x bỏ nhà xanh bệnh viện vì trúng mảnh ở B x+ cặp / A thép ×14). L48n PASS → lượt build kế = **L49 theo đúng 8 bước PREP 304** (`/tmp/u236-49/game-49.html` + `/tmp/u236-49/exp/L49.json` còn; L49 không có nhà xanh nên bài học L48k không áp vào). L48n FAIL → đọc report mới, sửa L48n trước L49.
- Không đổi `levels.js`, không đổi C#.
- Máy ảo (PREP 312): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2027-01-01 PREP (313): U-236 L48 = L48h sau FAIL `test-20270101-0530` (L48n mù 6/6 WIN, quá dễ cho Khó)
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_good_tag` vẫn `cg-good-20270101-044445-6750-4283` (đã gộp PREP 312) → không gộp gì. `fails.tsv` U-236 = 2 (chưa chặn). Các commit build L48n (`a66f86bf..8c789284`) đã bị trả khỏi ws-unity; phần `levels.js` (chú thích L48k trượt) + phiếu §11 chép lại vào wt.
- Lỗi gốc (công thức `Sim.Blast` U-203, phiếu U48 §12): trụ T TNT hp = per × (T − 0.4), chồng N sát mặt ~0.97 N per → ×(T−1) để trụ còn 10–20 % hp, cú xô làm nốt; sảnh kính tối của A là decor của sàn chuyển, ×5 ở đó gây ~94 % hp trụ A.
- `4c563c20` (chỉ `levels.js` + phiếu U48 §11–12): `U48h` A trụ `pw 3.2 ptnt 5.8`, B 6 trụ `pw 3.0 pierTnt 5.8 shove 9`; lời giải ×6 + ×6 + ×6 = 18/32. Biến thể `L48h5` (B 4.8, 16/32, nếu quá khó), `L48h28` (B pw 2.8 xô 7, nếu m6phys B trượt). Không đổi C#.
- Web: check exit 0, đứng yên drift 0.011, lời giải 99.5, spread 20 TB 99.5; A ×5 = 0, B 5+5 = 0, bài thắng đợt 1 của tester (4+4+4; A×3 + B 4+4) = 0 %, B x+ cặp 6+6 = 34.1 (A không bị chạm).
- **Lượt build L48 (thay bước 1–3 của PREP 310):**
  1. Ở ws-unity: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/u236-48h/game-48h.html 48`; `EXPORT_OUT=unity/CityBlastU/Assets/Resources/Levels NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/export-levels.js /tmp/u236-48h/game-48h.html 48`; `cmp` với `/tmp/u236-48h/exp-48h/L48.json`. `.meta` giữ GUID cũ: `git show 8c789284:unity/CityBlastU/Assets/Resources/Levels/L48.json.meta > …/L48.json.meta`.
  2. refresh_unity(force) + restart Play → App 48 màn; Home(lv=47) "Level 48" Hard, Home(lv=48) "New Levels Soon"; HUD 32 TNT, không ô Net. Đứng yên 10 s 158/158. Khung Plan 1080×1920 + 1320×2868 (trụ to hơn, toà không đổi: như L48n x 0.23–0.78).
  3. **Đúng bài lỗi report bằng `Game.Tap` thật ở q0** (3 lượt mỗi bài, ghi % và trụ nào gãy):
     - `(735, 480)` ×3, ×4, ×5 → A **đứng**; ×6 → A ngã +x. (×5 đôi khi đổ = chấp nhận, ghi số; ×4 đổ → trụ A `pw 3.2 → 3.6` (nặng hơn, xô yếu đi), KHÔNG nâng `ptnt` quá 5.8: `STACK_MAX 6`, hp 5.8 = 1330 là mức cao nhất mà ×6 còn gãy khi đặt cách mặt 0.6 m.)
     - `moi-2`: ×5 `(585,500)` + ×5 `(660,485)` + ×2 `(620,620)` → A **đứng**.
     - `gioi-1`: ×4 `(445,460)` + ×4 `(535,505)` + ×4 `(735,480)` → **không** toà nào đổ; `gioi-2`: ×3 A + ×4+×4 B → không đổ.
     - B 6+6 ở cặp kề z+ → B ngã +z; 5+5 → B đứng.
  4. `m6phys 48:S:A` / `48:S:B` OK(tipped) (B xô 9: xem `footSlideMax`; SLIDE / WRONGSIDE → dùng `VARIANT=L48h28` xuất lại, đo lại); `m6gate` 0; `gate0 U48`.
  5. Lời giải `bench/play.cs` 10 lượt: ≥ 9/10 WIN TB ≥ 90.
  6. Mù bên dựng 3 lượt (moi/thuong/gioi) bằng `Game.Tap`, hoặc `BotBench.StartBlind("48", 4, "u236-48h")` như U-260 (12 lượt): đích 3–5/10. Bot ≥ 9/12 → KHÔNG nâng `ptnt`/`pierTnt` trên 5.8 (6.5 → hp 1500 > ×6 1435: một chồng không bao giờ gãy, phải hai chồng = luật mới ẩn); ghi số, đề xuất Lead (vd. B `reach 1.1 → 1.0`). Bot ≤ 2/12 → `VARIANT=L48h5`. Không bớt bom.
  7. Phiếu U48 §12 thêm số Unity, QUEUE U-236, `runs.csv`, ảnh `mac-shots/u236-48h/`, handoff cho Gemini kiểm lại đúng các bài thắng của `test-20270101-0530`.
- Máy ảo (PREP 313): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2027-01-01 PREP (314): chờ chấm L48h2, lượt build kế = L49, không có việc code mới
- STATE (ws-unity): `commit_awaiting_verdict: 830153b5` (build L48h2 của Claude, Gemini chấm). `last_good_tag` mới `cg-good-20270101-060803-6750-8900` (U-296/U-237 art của Gemini, PASS `test-20270101-0608`) → gộp tag vào wt (sạch, `75e4a0bd`); KHÔNG gộp ws-unity.
- L48h2 là lần sửa thứ 2 theo Lead 06:0x ("tối đa 2 lần sửa, vẫn lệch thì ghi số và sang L49"; build đã ghi NEEDS_REVIEW bot mù 8/12) → dù L48h2 PASS hay FAIL, lượt build kế của Claude = **L49 theo đúng 8 bước PREP 304**, trừ khi Lead ghi hướng khác cho L48 trong QUEUE.
- Soát lại: `build.js /tmp/game.html … 49` từ `levels.js` hiện tại **trùng byte** `/tmp/u236-49/game-49.html`; xuất lại `/tmp/u236-49c/exp/L49.json` **trùng byte** `/tmp/u236-49/exp/L49.json` (273 khối, 596 bond, 26 TNT, plan 98.3). Không đổi `levels.js`, không đổi C#.
- Máy ảo (PREP 314): `emu.sh take claude` → DOWN (exit 4) → bỏ qua.

## 2027-01-01 PREP (315): U-236 L48 = L48j, lượt sửa CUỐI theo Lead 07:0x (sau FAIL `test-20270101-0640`, L48h2 mù 10/10)
- STATE (ws-unity): `commit_awaiting_verdict: none`, `last_verdict: FAIL`, `last_good_tag` vẫn `cg-good-20270101-060803-6750-8900` (đã gộp PREP 314) → không gộp gì. `levels.js` U48h2 (`e8cc7408`, đã bị trả khỏi ws-unity) chép lại vào wt; phiếu U48 §13 lấy lại từ `830153b5`.
- Lỗi gốc: `Sim.Push` đẩy theo diện tích mặt → trụ A to nhận lực lớn; mối nối chân A (đế–trụ `m 5.3e6`, trụ–sàn `1.06e7`, sàn–lõi `2.56e7`) yếu hơn thép–sàn (`1.26e8`) ~10–25 lần → đứt khi trụ còn sống.
- `d82504a4`: `build.js` thêm `L.jointK` (nhân t/s/m mối nối trong 1 toà, tầng ≤ floorMax, bỏ key trong skip; chạy trong hook u70 sau khi dựng màn, nên check/spread/export đều thấy). `levels.js` `module.exports[48] = U48j` = U48h2 + `jointK [{A, floorMax 0, k 8, skip steel}]`. JSON khác `830153b5` đúng 8 mối nối (đế–trụ ×2, trụ–sàn ×2, sàn–lõi ×4). Không đổi C#, 32 TNT, lời giải 24/32.
- Web: check exit 0, plan 99.5, drift 0.004. **Nhân mối nối B thì B không đổ** (B ×8 34.3 %, B ×3 82.2 %, chỉ đế–trụ B ×8 82.2 %) → B giữ nguyên; ý (2) "tách kính B" không làm được bằng dữ liệu (xem phiếu §14), ghi cho Lead.
- **Lượt build L48 (thay bước 1–3 của PREP 313):**
  1. Ở ws-unity: `node unity/tools/levelgen/build.js /tmp/game.html /tmp/u236-48j/game-48j.html 48`; `EXPORT_OUT=unity/CityBlastU/Assets/Resources/Levels NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/export-levels.js /tmp/u236-48j/game-48j.html 48`; `cmp` với `/tmp/u236-48j/exp-L48j/L48.json`. `.meta` giữ GUID cũ: `git show 830153b5:unity/CityBlastU/Assets/Resources/Levels/L48.json.meta > …/L48.json.meta`. (`/tmp` mất: dựng lại như trên; so với JSON `830153b5` phải chỉ khác 8 mối nối chân A và `web`.)
  2. refresh_unity(force) + restart Play → 48 màn, Home lv47 "Level 48" Hard, lv48 "New Levels Soon"; đứng yên 10 s 160/160; khung như L48h2 (không đổi hình).
  3. **`m6phys 48:S:A` PHẢI OK(tipped)** (khung thép không nhân: bản lề giữ như cũ). A treo trên khung / không lật → `VARIANT=L48j4` xuất lại, đo lại. `48:S:B` như cũ.
  4. Đúng bài của Lead, `Game.Tap` thật ở q0, **mỗi bài 2 lần**, ghi %, `bondBreaks1s`, `memberFails1s`: A `(735,480)` ×4, ×5 → A đứng; gioi-1 `(445,460)×4 + (535,505)×4 + (735,480)×4` → A đứng; gioi-2 `(735,480)×3 + (445,460)×4 + (535,505)×4` → A đứng; thép `(585,500)×10` → A đứng; moi-3 `(325,515)×3 (400,480)×3 (485,480)×3 + (630,640)×3` → A đứng (ghi B: đổ thì ghi trụ nào chết trong `memberFails1s`). Lời giải A ×6 + ×6 → A đổ.
     - Vẫn đứt mối nối chân (moment/shear) khi trụ sống → `VARIANT=L48j16`. Đứt ở mối nối lõi–lõi tầng trên (kính trên A ×3 làm gãy thân) → `VARIANT=L48jc`.
     - A đứng khi MỘT trụ chết (×6 một trụ) là đúng ý: cần cả 6 + 6.
  5. `m6gate` 0; `gate0 U48`; lời giải `bench/play.cs` ≥ 9/10 WIN TB ≥ 90.
  6. Mù ≥ 8 lượt đủ 3 vai (`BotBench.StartBlind("48", 3, "u236-48j")` hoặc `Game.Tap`): **3–5/10 mới nộp.** **Vẫn lệch → KHÔNG nộp L48** (Lead 07:0x): `git rm` khỏi lượt / không commit L48.json, cất nháp (`/tmp/u236-48j/` + ghi số vào phiếu §14), báo Lead trong NEEDS_REVIEW (kèm câu hỏi kính B), rồi làm **L49 theo 8 bước PREP 304** (`/tmp/u236-49/game-49.html` + `exp/L49.json`; nếu game cần số liền nhau thì L49 dùng slot 48: xuất `levels.js` 49 vào `slot 48` cần sửa `slot` + `name` tay, hỏi Lead trước).
  7. Nộp được: phiếu U48 §14 thêm số Unity, QUEUE U-236, `runs.csv`, ảnh `mac-shots/u236-48j/`, handoff cho Gemini chạy lại đúng các bài thắng của `test-20270101-0640`.
- Máy ảo (PREP 315): giữ được (lần đầu sau nhiều PREP DOWN). App trên máy ảo mới hơn 105 (Map có L40 Boss, L41 khoá). 2 lượt L35 (bản L35 mới): thuong OOPS (chồng ×5 sát tháp đồng hồ xanh), gioi xoay 90° → WIN dùng hết 28/28, 3 đợt. Lỗi: nút Map "Level 40" mở Lv.35 (`run/emu/bugs.md`). Đã trả máy.

## 2027-01-01 PREP (316): U-303 (5 mục) + U-310 (L2 dạy nổ nhiều lần), chưa compile
- STATE lúc vào: chờ chấm `672b35e0` → không gộp. Giữa phiên relay mở PREP thứ hai (claude-9f) trong cùng wt: nó gộp `cg-good-20270101-105514-66500-1825` (`7e76260b`, có U-300, L49, L51) và làm U-303 (3) `ac26ff89` (App.cs). Chia việc: claude-9f làm U-217 (file mới + Services/App) và gửi `want` cho cả cụm; phiên này làm U-303 (1)(2)(4a)(4b)(5) + U-310 (Game.cs, Hud.cs, bench u310).
- **U-303, lượt build:** bench `unity/tools/bench/u303.cs` (chưa chạy, danh sách việc mặc định trong đầu tệp), đọc `/tmp/cbm/u303.txt`:
  - (1) `8c143679` `ballLeft`: `swap:26:2` / `26:1` / `45:1` → "OK one use spent"; kho 1: sau cú 1 chip hiện `1`, bấm lại Ball không mở Get More.
  - (2) `91092723`: `coins:26:wreck`, `coins:20:net` → "OK" (chữ xu HUD = `Save.D.coins` ngay khi mua).
  - (3) `ac26ff89` (claude-9f): Back Android đóng thẻ Get More và Daily Gift (ghi chú của claude-9f).
  - (4a) `2f970044`: `dent:26:0.4`, `dent:45:0.4` → `dents` > 0 ở cú giữa tháp (trước 0, không thấy gì); xem ảnh `-hit025` / `-hit060`: mảnh vụn màu khối phải thấy rõ ở 1080; FPS không tụt. Muốn thêm vết nứt thì là việc art (U-108 đang tắt lớp nứt): gợi ý Gemini "U-108b nứt ở khối mất ≥ 10 % hp".
  - (4b) `05a3df61` tâm ngắm Ball mặc định ở chân toà chính (`RetAimH` 0.1, `RetAimSide` 0): `aim:9:*`, `aim:14/20/26/45:*` → chọn cặp `RetAimH/RetAimSide` cho điểm 2 cú cao nhất (L9 trước 1 %); cặp 0.4/0 thắng thì trả mặc định về 0.4. Ảnh `-aim`: tâm ngắm trên chân toà, không bị toà thấp che (log `aim y`).
  - (5) `1c182f09` bỏ xu lẻ khi khối rơi (`Game.DebrisCoins = false`, PORT-NOTES D13): L20 sập không còn đồng xu bay lên ví; xu thắng (thẻ CLEARED) và Home vẫn bay.
- **U-310 (Game.cs `Again*`, Hud.cs `CallTnt` + giữ dòng "Tap to place TNT"):** sau lần nổ TNT đầu ở L2 chưa đủ, còn TNT: (a) đứng yên (calm 0.3 s, tối đa 1.5 s) → viên thuốc trên dock `"<stock> TNT left. Blast again!"` 1.2 s, số TNT nảy 1 nhịp + sáng vàng, chạm bỏ qua; (b) tay chỉ từng chỗ đặt của `L.plan` trên toà còn đứng thật (≥ 35 % khối lượng đứng), toà nhiều khối lượng đứng trước, chữ `Hit what's left!`; (c) tay chỉ BLAST `Tap BLAST!` (GlowBlast) khi còn TNT trong kho; (d) nổ lần 2 chưa đủ → viên "Blast again!" (IntroDef `steps`) một lần. Đánh dấu `t2again` + `steps` ở lần BLAST thứ hai (kể cả tự bấm, nổ đúp); thắng ngay đợt 1 / thắng vì sập muộn / Restart / tắt app trước lần nổ 2 → không đánh dấu, lần sau dạy lại. Booster giữa bài: bài tạm ẩn, quay lại chỗ (b) không có viên thuốc. Không đổi TNT, kết cấu, ngưỡng.
  - **Số của L2 (quyết định số chỗ):** ảnh Lead `107-r1/m6.jpg`: sau lần nổ 1 (chân A 1, 2) tháp A VÀ nhà phải D đổ, còn B (nhà lớn sau) + C (nhà trái), 42 %. Khối lượng A 22 %, B 34 %, C 22 %, D 22 %; `Sim.BaseRule` n=2 cần 2 trụ chết mỗi toà, trụ cách nhau 6.3–8.3 m, TNT với 3.8 m (rơi (1−d/R)^1.1, wpost 30 hp, dmg ×1.1) → 1 quả không hạ được toà nào. Lần nổ 2 = B 41 + 44, C 69 + 71 = **4 TNT, còn 4** (QUEUE ≥ 3). QUEUE ghi "2 chỗ / 2–3 quả": không tới 85 % được (chỉ B ≈ 58 %) → **báo Lead**: tay chỉ 4 chỗ. (Cách 3 quả: 1 quả giữa tường trước C giết cả 69 + 71 chỉ khi lệch ≤ 0.5 m, tay người không chắc → không dùng.)
  - Static cho bench: `AgainMax 4`, `AgainKeep 3`, `AgainStandK 0.35`, `AgainPillT 1.2`, `AgainNear 1.6`; `lastAgainSpots`, `AgainStep`.
- **U-310, lượt build:**
  1. compile 0 lỗi (Game.cs, Hud.cs); `refresh_unity(force)` + restart Play.
  2. `unity/tools/bench/u310.cs` ở Game view 1080×1920 (mặc định 18 việc), đọc `/tmp/cbm/u310.txt`. Phải có:
     - `hand` ×10: pill `"8 TNT left. Blast again!"`, `spots B41,B44,C69,C71 (4)`, mỗi tap `placed`, `blast2 with stock 4`, `END … phase Done` thắng ≥ 85 %, `t2again 1 steps 1`. Chưa tới 85 % (ví dụ D còn mẩu cao) → ghi số, thử `AgainStandK 0.2` / `AgainMax 5` (job file), chưa được thì báo Lead, không đổi màn.
     - `max:2`, `max:3`: ghi số (đoán: chỉ B, không thắng, ra "Blast again!" một lần).
     - `off:*`: mỗi việc tới `phase Done`, không `STUCK` / `ERR`; `off:idle` "hand up"; `off:blast0` toast "Tap a building" rồi vẫn theo tay được.
     - `restart`: `RESTART at step 3 … t2again 0`, lần chơi mới có lại pill + spots, END thắng.
     - `won1`: thắng đợt 1, `spots -1`, `step 0`, `t2again 0`.
  3. Nhìn tay (Play, 1080×1920 rồi 1320×2868, ảnh từng bước `mac-shots/u310/`): viên thuốc ngay trên ô TNT của dock (mũi nhọn chỉ số), số nảy ≤ 1.12× không chạm BLAST; không cùng lúc với "Tap to place TNT", "Hit what still stands.", "Tap the building", "Swipe to turn"; vòng tay ở chân trụ trước-trái của B trước; "Tap BLAST!" (bàn tay che chữ là việc U-306 của Gemini). Reduce Motion: không nảy, chỉ sáng.
  4. L10: save đã học ở L2 (`steps` f=1), nổ TNT chưa đủ → chỉ toast "Hit what still stands.", không có viên "Blast again!"; save chưa học (`steps` 0) → viên thuốc như cũ.
  5. Tester theo `TESTER.md` (việc Gemini): 10 lượt L2 theo tay (3 vai) 10/10 thắng ở lần nổ 2 còn ≥ 3; 3 lượt trái tay không kẹt; 3 tester mù sau L2 tự nổ ≥ 2 lần ở L3 khi chưa đủ.
- Gửi Gemini (handoff): `Hud.CallTnt` (vàng `#FFF4B8`, 2 × `Motion.PopIn`) là chỗ nhìn, chỉnh màu/nhịp được, không đổi luồng.

## 2027-01-01 PREP (317): U-303 (3) + U-217 (đo sự kiện ghi tệp trong máy), chưa compile
- Cùng lúc với PREP 316 (phiên kia làm U-303 (1)(2)(4a)(4b)(5) + U-310; phiên này làm U-303 (3) + U-217 và gửi `want` cho cả cụm). Đã gộp `cg-good-20270101-105514-66500-1825` (`7e76260b`) khi STATE chờ chấm `none`.
- Thứ tự kiểm ở lượt build: compile một lần cho cả cụm → `u303.cs` → `u310.cs` (ghi chú PREP 316) → U-303 (3) dưới đây → `u217.cs`.
- **U-303 (3) `ac26ff89` (App.cs `OnBack` / `CloseX`):** Back bỏ qua thẻ đang đóng dần (tên bắt đầu `_`: `_closing_…` của `Motion.ModalClose` 0.14 s, `_old…` chờ Destroy) để tới thẻ bên dưới; ✕ kiểm bằng `IsInteractable()` (đọc cả CanvasGroup) thay vì cờ `interactable`. Get More ("closeX" ui-k-btn-x + "close" Not Now) và Daily Gift ("close") vốn đã được `CloseX` nhận; không đổi gì ở Overlays / Screens.
  1. Play, vào L20 (Ball đã mở), mở thẻ Get More: như việc `coins:26:wreck` của `u303.cs`, hoặc qua MCP `CityBlast.Overlays.GetMore(CityBlast.Boosters.Get("wreck"), null)` (Editor có RV giả nên chip Ball ở kho 0 có thể mở quảng cáo giả thay vì Get More). `CityBlast.App.I.OnBack()` (hoặc phím Esc trong Game view) → thẻ đóng như bấm ✕, vẫn ở màn, không mở Pause.
  2. Get More mở trên Need More Coins (xu 0, bấm mua trong Get More): Back lần 1 đóng thẻ trên cùng; gọi `OnBack()` lần 2 ngay trong 0.14 s đó (cùng lệnh MCP, 2 lần liền) → tới thẻ bên dưới, không bấm lại ✕ của thẻ đang mờ; không lỗi Console.
  3. Home, quà ngày còn (Daily Gift tự mở hoặc bấm nút quà) → `OnBack()` → thẻ đóng như ✕; `OnBack()` lần nữa ở Home → không gì xảy ra trong Editor (Android: về nền).
  4. Thẻ không có ✕ (CLEARED, thẻ thua, bài học) vẫn giữ Back như U-300 (2).
- **U-217 (Lead 01/01: bản store chưa gửi sự kiện nào):** `2234fa80` (Analytics.cs + .meta mới, Services.cs, App.cs), `269b9d51` (Game.cs), `89c9967c` (`unity/docs/analytics-events.md`, bench `unity/tools/bench/u217.cs`).
  - Khung: `Services.Analytics = new LocalAnalytics()` ở mọi bản → `AnalyticsLog.Write`: mỗi sự kiện 1 dòng JSON vào `persistentDataPath/analytics/events.jsonl` (quá 1 MB → `events.1.jsonl`), thêm trường chung `t, ev, seq, build, bguid, platform, country, day_since_install, session_n`; `level_start` thêm `try_n` (PlayerPrefs riêng `cityblast.analytics.tries`), `level_end` / `level_quit` thêm `sec`, `try_n`. Tự gửi `session_start` (cold / back ≥ 30 s), `session_resume`, `session_end` (AnalyticsPump trên object App: `OnApplicationPause` / `OnApplicationQuit`), `error` (10 lỗi khác nhau đầu mỗi lần chạy, đường dẫn thay `<path>`), `low_fps` (< 20 fps 5 s trong màn, 1 lần mỗi lượt). Dòng `[analytics] …` trên Console giữ như cũ ở bản debug. Không mạng, không SDK, không id máy. `AnalyticsLog.Forward` = chỗ cắm SDK sau (U-218).
  - Game.cs: `level_end` + `tnt_used`, `tnt_left`, thua + `fail_reason` (`oops` / `out_of_tnt` / `waves`, theo WaveEnd); `level_quit` (Pause > Restart / Home, `how`); `booster_use` trong `Spend` (Ball cú vung đầu, Sky, Net) + `tnt3` ở PrePaid, `source` `pick` / `stock`; `tutorial_step` (`Game.Tut`, mỗi tên 1 lần / lượt) ở L1, L2, U-310, L3, moment `rotate` / `steps`, forced use; `level_continue via` thêm `iap` (gói mua ở thẻ thua).
  - App.Awake: `GameClock.Read(); AnalyticsLog.Begin(gameObject);` ngay sau `Save.Load()` (đọc đồng hồ thêm 1 lần, không dời gì: `GuardedClock.Read` 2 lần liền cộng 0).
  1. Compile 0 lỗi. Chỗ dễ vấp: `[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]` trên `static class AnalyticsLog` (như `GameClock`); cảnh báo UAL0010 / UAL0013 nếu sót static nào trong `ResetStatics` (đã liệt kê hết: buf, line, counts, tries, errSeen, các chuỗi, cờ, số); `AndroidJavaClass` chỉ trong `#if UNITY_ANDROID && !UNITY_EDITOR`; `AnalyticsPump` nằm trong Analytics.cs (MonoBehaviour khác tên tệp, thêm bằng AddComponent như `Moment`, `KeepSensor`).
  2. `refresh_unity(force)` + restart Play. Console đầu tiên: `[analytics] session_start kind=cold`. Vào L1: `[analytics] level_start level=1 slot=1 retry=False try_n=…`.
  3. Chạy `unity/tools/bench/u217.cs` (Home trên màn), đọc `/tmp/cbm/u217.txt`: phải `RESULT pass N fail 0` rồi `DONE`. Rồi `python3 -c "import json;[json.loads(l) for l in open('/tmp/cbm/u217-lines.jsonl')];print('json ok')"` → `json ok`. FAIL thì ghi dòng FAIL + dòng JSON đi kèm (bench in ra).
     Đoán trước: `l1_more` có khi L1 còn TNT sau quả 1 (bench chỉ ghi, không chấm). Việc `rotate` dời tệp Editor sang `events.1.jsonl` (dòng của lần kiểm nằm ở đó).
  4. Nhìn nhanh khi chơi tay 1 lượt L2 theo bài U-310: tệp có `tutorial_step` `l2_place`, `l2_blast`, `l2_done`, `again_pill`, `again_spots`, `again_blast`, `again_done` đúng thứ tự; `level_end` cuối `res win`, `tnt_left` = số TNT trên dock lúc thắng.
  5. Hiệu năng: `AnalyticsPump.Update` chỉ cộng số (không cấp phát); ghi đĩa ≤ 1 lần / 5 s hoặc ở `level_end`. FPS L26 (nặng) trước / sau như cũ trong Editor 1080×1920 là đủ.
  6. Không cần tester cho U-217 (không đổi cách chơi, không đổi hình). Máy ảo Android (việc Gemini, không bắt buộc cho PASS): bản Development → `adb pull /sdcard/Android/data/<package>/files/analytics/events.jsonl`, `platform android`, `country` có 2 chữ.
  - Chưa làm (ghi trong tài liệu): `ad_revenue` (cùng SDK quảng cáo, U-218), `install_source` (cần thư viện Play Install Referrer + thử link thật), gửi thật (GameAnalytics: Khai tạo tài khoản, key ngoài git).
  - Báo Lead: (a) UA-PLAN ghi `via` coin / ad / iap; giữ tên cũ `coins`, thêm `iap`. (b) Thua → mua cứu → kết thúc: 1 lượt có 2 `level_end` cùng `try_n`; kết quả lượt = dòng cuối (tài liệu §4). (c) `country` là vùng của cài đặt máy, iOS có thể trống tới khi có SDK.

## 2027-01-01 PREP (318): U-315 gửi sự kiện lên GameAnalytics (REST API v2, TẮT mặc định), chưa compile trong Unity
- STATE lúc vào: chờ chấm `5229b758` → không gộp. Giữa phiên `5229b758` PASS (`test-20270101-1315`), STATE `none` → sau khi commit U-315 đã gộp `cg-good-20270101-131148-61157-10101` (`0c324410`, sạch; chỉ Game.cs + bench u303/u310 của lượt trước, không đụng Analytics/App/Services).
- Commit: `ef5b9584` (Assets/Scripts/GameAnalyticsSink.cs + .meta mới, App.cs 1 dòng, Assets/Resources/.gitignore `GaKeys.*`), `da6ed5e2` (bench `unity/tools/bench/u315.cs`, `unity/tools/ga-keys-check.sh`, `unity/docs/analytics-events.md` §1 §4 §5 §6).
- Làm gì: `GameAnalyticsSink : IAnalytics` gắn làm `AnalyticsLog.Forward` trong `App.Awake` NGAY TRƯỚC `AnalyticsLog.Begin` (`GameClock.Read(); GameAnalyticsSink.Attach(gameObject); AnalyticsLog.Begin(gameObject);`). Gọi thẳng Collection API (init + events, gzip, HMAC-SHA256 trên byte gửi đi), không SDK, không đụng Packages/. Bảng chuyển sự kiện: docs §5.4. Chỉ bật ở bản iOS / Android có `Resources/GaKeys.json` và (`ReleaseOn`, đang false, hoặc bản Development có `"dev": true`); Editor KHÔNG BAO GIỜ gắn (thân `Attach` nằm trong `#if !UNITY_EDITOR`). Hàng đợi RAM + `persistentDataPath/analytics/ga-queue.txt` (chỉ nối thêm) + mốc đã gửi `cityblast.ga.acked` (PlayerPrefs): tắt app / mất mạng không mất, không gửi trùng. `GameAnalyticsPump` (MonoBehaviour trong cùng tệp, như AnalyticsPump) gọi `Tick` mỗi Update, gửi thêm 1 lần khi về nền. `FakeGaServer` (chỉ `#if UNITY_EDITOR`) = máy chủ giả của bench: kiểm HMAC, gzip, JSON, trường chung, từng category.
- Đã kiểm trong PREP (không có Unity, không MCP):
  - Biên dịch GameAnalyticsSink.cs bằng Roslyn trong bộ cài Unity (`Unity.app/Contents/Resources/Scripting/DotNetSdk/dotnet` + `sdk/10.0.303/Roslyn/bincore/csc.dll`), `-langversion:6 -warn:4`, tham chiếu `Scripting/Managed/UnityEngine/UnityEngine.*Module.dll` + `Managed/Bootstrap/Unity.Scripting.dll` + `NetStandard/ref/2.1.0/netstandard.dll`, có và không `-define:UNITY_EDITOR`: 0 lỗi, 0 cảnh báo.
  - Thân bench u315.cs (bọc thành hàm, biên dịch C# 6) chạy trên .NET 10 với lớp giả UnityEngine/UnityEditor (PlayerPrefs bằng từ điển, không mạng): **86 / 86 PASS** ở 14 việc (gate, init, map, offline, kill, inflight, retry, bad400, size413, auth401, disabled, offinit, cap, perf); không chạy được `web`, `live` (cần Unity). Số đo trên .NET: Event() 1.2 µs, 1 lô 100 sự kiện 0.13 ms, 1000 Tick rảnh +0 B. Bộ dựng ở `/tmp/cb315c/build.sh` (ngoài repo, có thể đã bị xoá).
  - `ga-keys-check.sh` với khoá thật: 4 giá trị, 0 chỗ trong repo (tệp, chưa add, stage, 568 commit mọi nhánh từ 31/12), `GaKeys.json` + `.meta` bị git bỏ qua nhờ `Assets/Resources/.gitignore`. Thử khoá giả đặt trong tệp chưa add: `FOUND`, exit 1 (đã xoá tệp thử).
- **Chưa đọc được tài liệu chính thức** (WebSearch / WebFetch bị chặn ở phiên chuẩn bị; không lách bằng curl). Viết theo REST API v2 nhớ được. Các điểm cần xác nhận: docs §5.7 (Sink âm; 400 = phần đúng đã nhận; `os_version` `ios 17.5.1`; `device` đổi `,` thành `.`; `attempt_num` chỉ ở Complete; không `ios_idfv`; không `engine_version`).
- **Lượt build (Claude, Unity MCP):**
  1. Nếu lượt build đọc được web: đọc trang Collection API / REST API của GameAnalytics (init, events, default annotations, user, session_end, progression, design, business, resource, error), đối chiếu 7 điểm trên. Sai chỗ nào thì sửa `GameAnalyticsSink.Map / StartSession / Device` và `FakeGaServer.Check` cho khớp, chạy lại bench. Không đọc được: để Lead kiểm thật (mục Báo Lead (a)).
  2. `refresh_unity(force)` + compile: 0 lỗi, 0 cảnh báo (UAL0010/0013: static của `WebTransport`, `GameAnalyticsSink`, `FakeGaServer` đã có `NoAutoStaticsCleanup` + `ResetStatics`). Restart Play.
  3. Home trên màn: chạy `unity/tools/bench/u315.cs` (loader reflection như mọi bench), đọc `/tmp/cbm/u315.txt` → `RESULT pass N fail 0` + `DONE`. Đoán trước: như PREP 86 check + `web` 2 check (`http://127.0.0.1:9`: bị `insecureHttpOption` chặn → status 0 `InvalidOperationException` ngay, hoặc cổng đóng → status 0; lần post thứ 2 status 0 ngay) + `live` (L1 có bài: sự kiện đầu `user`, `Start:L001`, `Complete:L001` attempt 1, `tutorial:l1_*`, 0 problem, `Forward` trả về null). `perf` trên Mono: Event() < 50 µs, lô 100 < 30 ms, 1000 Tick rảnh < 16 KB (Profiler đo cả luồng khác, thường 0). Gói mẫu: `/tmp/cbm/u315-map.json` (`python3 -I -c "import json;json.load(open('/tmp/cbm/u315-map.json'));print('json ok')"`).
  4. Bench xong thì không còn `cityblast.gabench.*` trong PlayerPrefs, không còn `/tmp/cbm/ga-bench`; save như cũ (bench trả về cả khi lỗi).
  5. `bash unity/tools/ga-keys-check.sh` trong `/Users/khaile/cb-unity` → `OK`, exit 0. QUEUE đòi thêm `.git/info/exclude`: `grep -q GaKeys /Users/khaile/cb-unity/.git/info/exclude || echo 'GaKeys.*' >> /Users/khaile/cb-unity/.git/info/exclude` (lớp thứ hai; `.gitignore` trong Assets/Resources đã chặn).
  6. Chơi tay L1 trong Editor: Console không có dòng `[ga]`, `CityBlast.WebTransport.Requests` = 0, `CityBlast.GameAnalyticsSink.Current` null, không có `ga-queue.txt` cạnh `events.jsonl`. FPS như trước (Editor không chạy sink).
  7. Không cần tester chơi (không đổi cách chơi, không đổi hình, bản store vẫn không gửi gì).
- **Báo Lead (handoff):**
  (a) Kiểm thật một lần trước khi bật: bản Development (Xcode cài thẳng, hoặc APK Development trên máy ảo của Gemini) có `Assets/Resources/GaKeys.json` với `"dev": true`, chơi L1–L2, xem GameAnalytics > Realtime (người chơi, phiên, `Start:L001`, `Complete:L001`). Log Xcode / logcat có `[ga] ... 400: <text>` thì dán dòng đó cho Claude (dòng này không có khoá). Hoặc cho phép bench đặt `SANDBOX = true` (26 sự kiện giả tới sandbox công khai của GameAnalytics bằng khoá demo của họ).
  (b) Chép khoá vào bản sao build, không in khoá: `python3 -I -c "import json,sys;d=json.load(open(sys.argv[1]));d['dev']=True;json.dump(d,open(sys.argv[2],'w'))" ~/cb-keys/gameanalytics.json <bản sao>/unity/CityBlastU/Assets/Resources/GaKeys.json` (bỏ `d['dev']=True` cho bản store). `GaKeys.*` đã nằm trong `.gitignore` của Assets/Resources. Bản sao là repo git thì chạy `ga-keys-check.sh` ở đó trước khi commit gì.
  (c) `ReleaseOnDefault` thành true (1 dòng, việc của Claude) chỉ khi Khai đã sửa App Privacy + Data safety (bản nháp docs §5.5), chính sách riêng tư nhắc GameAnalytics, xem lại hỏi đồng ý ở EU. Nút tắt trong Settings: chưa làm, chờ Khai duyệt.
  (d) Phiên GameAnalytics = mỗi lần ở tiền cảnh (về nền là `session_end`, như SDK của họ), nên số phiên trên GameAnalytics nhiều hơn số `session_start` của tệp (tệp gộp lần về nền < 30 s). Thua, về nền ngay ở thẻ thua, quay lại Play On rồi thắng: đã gửi Fail lúc về nền, Complete sau đó có `attempt_num` 2 (hiếm, chấp nhận).

## 2027-01-01 PREP (319): U-310 sửa chỗ tay chỉ (vẫn TẮT), 2 việc chép của Gemini (U-314), chưa compile trong Unity
- STATE lúc vào: chờ chấm `63261dc7` (U-315) → chỉ gộp `cg-good-20270101-141651-61157-19832` (`6c4bb775`); giữa phiên U-315 PASS → gộp `cg-good-20270101-143633-61157-508` (`d5190f2f`), đều sạch.
- Commit: `71feba4d` (U-310: `Game.cs` + bench `u310.cs`), `32d04275` (U-314: `unity/tools/bench/resaudit.cs` chép nguyên từ `run/product-loop/`), `e53ed097` (U-314: `Resources/Charges/tnt.png` = `tnt-clean.png`, cùng hình 441×678, mép mượt; `.meta` giữ GUID).
- **U-310 đổi gì** (`Game.AgainOn` vẫn `false`):
  - Mỗi chỗ tay chỉ giờ là chỗ ngón tay chạm TỚI được: `AgainReach` thử chạm (gọi `Aim` như `Tap`) ở 7 độ cao của trụ (cách chân và đỉnh 0.4 m, gần độ cao điểm plan trước); không được thì thử phần bên cạnh trụ (≤ 0.8 × `AgainKillR`, gần nhất trước, tối đa 10) mà TNT đặt ở đó vẫn phá được trụ. `AgainKillR` tính theo `Sim.Boom` (260 × (1 − d/3.8)^1.1 × dmg vật liệu, trừ giáp, so hp hiện tại × 1.3): trụ gỗ L2 = 3.2 m. Chỗ nằm dưới HUD (dock, chip booster, thanh trên) bị loại bằng `EventSystem.RaycastAll`, lề màn 4 %.
  - Trụ không chạm tới được → `AgainStandIn`: trụ khác cùng nhóm (`baseG.piers`) gần nhất, chạm tới được, và vẫn làm đổ nhà (`Sim.BaseRule`: có trụ khác đã gãy hoặc sẽ đặt TNT trong `reach × gap`; B: 13.3 m → thay B44 bằng B43 rồi B40; C/D: 10.1 m). Không có → bỏ cả nhà đó, lấy nhà kế (`AgainDrops` kiểm lại cả nhà).
  - Chạm trong vòng tay (`Tutor.Inside`) thì chỗ đó tính là xong (`againDone`), TNT rơi đâu cũng vậy → không bao giờ kẹt một chỗ.
  - `AgainSee`: cứ 0.5 s khi camera đứng yên và không có ngón tay, chạm thử lại chỗ đang chỉ; bị che (gạch trượt vào, người chơi xoay) → tìm lại trên trụ đó, rồi trụ thay; không có → bỏ chỗ đó, tay sang chỗ kế.
  - Viên thuốc `N TNT left. Blast again!` mờ hết (`Moment.Out` 0.25 s, chờ tối đa 0.4 s) rồi mới hiện `Hit what's left!`; `HoldPlaceHint` giữ `Tap to place TNT` tắt cả lúc mờ.
  - Chỗ được phủ khi có TNT sống trên trụ, trong 1.6 m quanh chỗ, hoặc đủ gần để phá trụ (`AgainKills`).
  - Bench `u310.cs`: cột `pick [...]` (vd `B41 B44>B47 C69 C71`, `B44=B43` là trụ thay, `skip(B44!,…)` là bỏ nhà, `see(…)` / `drop(…)` là lần kiểm 0.5 s) và `placed on <phần>` mỗi lần chạm.
- Đã kiểm trong PREP (không Unity): biên dịch toàn bộ `Assets/**/*.cs` (trừ `Editor/`) bằng Roslyn của Unity 6000.7.0f1 (`/tmp/cb319c/build.sh`, C# 9 như Unity, tham chiếu `Managed/UnityEngine/*.dll` + `Library/ScriptAssemblies` của repo chính) cho Editor / iOS / Android: **0 lỗi, 0 cảnh báo**; riêng `Game.cs` ở `-langversion:6`: 0 lỗi.
- **Lượt build (Claude, Unity MCP):**
  1. `refresh_unity(force)` → compile 0 lỗi, 0 cảnh báo; Console sạch. `Resources/Charges/tnt.png` được import lại (nếu `.meta` đổi thì commit `.meta`, việc U-314). Nhìn TNT trên L1 một lần (cùng hình, mép mượt, không viền trắng).
  2. Home trên màn, Game view 1080×1920: chạy `unity/tools/bench/u310.cs` (loader reflection), chờ `DONE` ở `/tmp/cbm/u310.txt`. Đạt: 10/10 dòng `hand` có `END … phase Done` thắng ở lần nổ 2 (pct ≥ 85) và `stock` ≥ 3, mọi `tap` đều `placed on B…/C…` (không `NOT PLACED`), không `TOO MANY TAPS` / `STUCK?` / `TIMEOUT`; `off:*`, `restart`, `won1`, `max:2`, `max:3` không kẹt; `won1` spots −1 step 0. Đọc cột `pick` để biết B44 được chạm thẳng, qua phần bên cạnh (`>`), hay thay trụ (`=`).
  3. Nếu thắng < 10/10: xem `END pct` + `pick`. Thua vì D còn đứng (A+B+C đổ mà chưa tới 85 %) → thử `AgainMax = 5` (bench `max:5`, vẫn còn 3 TNT) hoặc đưa D vào khi B phải thay trụ; ghi số, không đổi TNT / kết cấu / ngưỡng (QUEUE cấm).
  4. Đạt 10/10 → đổi `Game.AgainOn = true` (1 dòng, commit riêng), chạy lại `u310.cs` với `hand` ×3 để chắc, chụp từng bước 1080 và 1320 (`/tmp/cbm/u310-*-*.png` → `mac-shots/u310/`), kiểm trên ảnh: viên thuốc biến mất trước khi chữ `Hit what's left!` hiện; tay không đè chữ.
  5. Tester (TESTER.md mục 3, logic + bài dạy): 3 lượt mù sau L2 ở L3 (tự nổ ≥ 2 lần khi chưa đạt) là việc bên chấm.

## 2027-01-01 PREP (319, tiếp): gộp xưởng màn + U-318 nhịp khó (bảng thứ tự, L8 L14 L18 Thường), chưa compile trong Unity
- Gộp `wt-levels` (`c59ecd91`, 64 commit xưởng, chỉ `unity/tools/levelgen/lv/` + `unity/levels-gd/`). Xung đột `lv/L51.js`, phiếu U51, U53: lấy bản xưởng (L51 mới đã gồm `hold 0` của build 10:2x, nay `hold 0` mọi nhà + trụ 1.45 m + 36 TNT, bậc Thường; bản này chưa vào Unity, game vẫn chạy L51.json bản Nghỉ).
- Commit U-318: `2584a106` (bảng thứ tự `LevelData.Order` + bench `u318.cs`, sửa `u258.cs`), `69dd2bf8` (L8 L14 L18 Thường, L8 28 TNT; `levels.js` U8 U18 + `levels-v2.js` U14v3 theo), `1cabf297` (bench cần màn Khó dùng L24: `wallet.cs`, `u283.cs`, `uxtour.cs`, `resaudit.cs`).
- **Đổi gì:**
  - `LevelData.Order` = 1–26, **28, 27**, 29–33, **35, 34**, 36, **38, 37**, 39–47, 49, 51. Vị trí 27 / 34 / 37 = Khó (L28 Tank Farm, L35 Grand Stage, L38 Braced Tower); 28 / 35 / 38 = L27 / L34 / L37 (Thường). Không vị trí nào có thẻ vật liệu hay mở booster bị đổi. Lần dùng đầu theo vị trí mới: gạch 4, nhà xanh 15, bê tông 21, thùng đỏ 25 (L28 ở 27 vẫn sau thẻ 25), thép 36 (L38 ở 37).
  - `Slots`: file không có trong `Order` giờ chơi sau cùng (theo số) thay vì bị bỏ, trừ khi danh sách gặp slot thiếu file (đường dừng ở đó như U-258). Vị trí 48–60 của xưởng chưa có file trong game nên chưa ghi vào `Order` (thứ tự đã chép trong chú thích); đưa L54 / L50 vào thì sửa `Order` cùng commit.
  - JSON L08 / L14 / L18: `tier` N, `hard` false → nhãn, xu thắng (50 → 20), thẻ chọn booster trước màn, banner + nhạc Khó đi theo. L8 `stock` / `tntStart` 22 → 28 (số đầu, lượt build chốt).
  - Tác dụng phụ đã xem: L14 giờ có thể hiện bài "Blast again!" (wave, L10–14) nếu người chơi chưa xong bài đó (`MomentDue` bỏ qua màn Khó). L8 không có thẻ chọn booster như trước (trước đây cũng không vì chưa mở booster nào).
  - Save cũ: `Save.D.level` là vị trí → số màn đã qua giữ nguyên (QUEUE đồng ý). Người đang dừng ở đúng 27 / 34 / 37 sẽ thấy vị trí đó "đã qua" (slot khác) và màn kế là màn đã thắng; điểm cao nhất theo slot nên không lẫn.
- Đã kiểm trong PREP (không Unity): Roslyn `Assets` editor / iOS / Android 0 lỗi 0 cảnh báo; thân bench `u318.cs` biên dịch ở C# 6, `u258` `wallet` `u283` `uxtour` `resaudit` ở C# 9 (bọc trong một hàm, tham chiếu bản dịch runtime, `/tmp/cb319c/benchchk.sh`); mô phỏng Python đường chơi + bậc + vật liệu trên JSON: đúng như bench mong (Khó 24, 27, 34, 37; Siêu khó 20, 30, 40; vật liệu đều sau thẻ).
- **Lượt build (Claude, Unity MCP):**
  1. `refresh_unity(force)` → compile 0 lỗi 0 cảnh báo; **restart Play** (App giữ JSON từ lúc mở).
  2. `u318.cs` → `OK` (bảng vị trí ở `/tmp/cbm/u318.txt`). `u258.cs` → `OK`. `wallet.cs` → `DONE`, không FAIL (2 ca mới `L24 Hard`). `iap.cs` → như lần trước (QUEUE: "iap.cs không tụt"). `u283.cs` → `24:wreck` và `20:net` armed đúng.
  3. Nhìn: City Map với save `level` 26 → nhãn Khó ở 27, không ở 28; Siêu khó 30. `PlayLevel(26)` → thẻ chọn booster (Khó); `PlayLevel(27)` → không thẻ. Ảnh 1080 vào `mac-shots/u318/`.
  4. **L8 đo mù** (rescue tắt như đợt u197): `BotBench.StartBlind("8", 10, "u318-L8t28")`. ≥ 27/30 → chốt 28. Thiếu → `BotBench.tntOverride = 32` rồi 36 (cùng lệnh, tag `u318-L8t32` / `t36`). Ở 36 vẫn thiếu (chắc do vai moi rải đều, không dồn bom: U-98 19/12 casual 0/10 ở L8) → bớt lớp cứng: bỏ `hard: { rows: 'z', k: 2 }` ở phần T của U8 (`levels.js`; 6 trụ ốp đá 1595 → 798 hp, ốp đá là decor nên phải xuất lại chứ không sửa hp trong JSON), xuất L8 (`build.js` + `export-levels.js`, như U-264), đo lại ở TNT thấp nhất đạt. Chốt số → sửa cả `levels.js` U8 `charges` / `tntStart` lẫn `L08.json` `stock` / `tntStart`. Lời giải mẫu L8 (20 quả) vẫn thắng; toà không đổi nên khung không đổi.
  5. **Đuôi 9:** `StartBlind("9,29,39", 10, "u318-t9")` → mỗi màn ≥ 27/30. Vị trí 49 = L51 đã 30/30 (`u301-51h0`). Vị trí 19 (L19 Granary Wharf) 23/30, thua toàn OOPS: bot không có Lưới, còn người chơi lần đầu ở L19 luôn có Lưới (thẻ mở + bắt dùng). Đo lại một lần cho số mới; dưới 27/30 thì báo Lead (sửa kết cấu L19 là việc thiết kế màn), không tự đổi toà.
  6. Còn thời gian: `StartBlind` các vị trí "chưa đo" ở bảng dưới (~1 phút / màn, 30 lượt) để đủ cột bot mù. Ghi chú: cột `Level` trong `bots-blind.csv` là **vị trí** (27 giờ là L28).
  7. Báo cáo: bảng 50 vị trí (số mới), đề xuất 44 / 47, cờ vị trí 20.
  8. Tester: L14, L18 chỉ đổi nhãn (không chơi lại, TESTER.md); L8 đổi TNT → 3 lượt; đổi chỗ 27/28, 34/35, 37/38 không đổi cách chơi từng màn.
- **Đề xuất cho Lead (QUEUE U-318 (3)) và cờ lệch:**
  - **47:** đổi chỗ 47 ↔ 48 với **L48 Steel Exchange** (xưởng, Khó; đã đo Unity 01/01 09:19 ở 32 TNT: moi 0/10, thuong 3/10, gioi 6/10 = 9/30, vai thuong 30 % nằm trong dải Khó 30–50 %; bản xưởng nay 34 TNT, phải đo lại). L47 Crown Tower về 48 (thay L54 Twin Banks trong kế hoạch xưởng); vị trí 54 (Khó) nhận **L64 Triple Core** (xưởng, Khó, web mù 9/18); L54 sang một vị trí Thường sau 60. Cùng kiểu "đổi chỗ với màn bên cạnh" như 27 / 34 / 37.
  - **44:** đổi chỗ 44 ↔ 45: **L45 Glass Keep** là màn thiết kế Khó (phiếu U45), bản Khó 16 TNT đo mù 4/12. Cần Khai đồng ý vì 31/12 19:2x Khai chọn L45 Thường; làm khó lại bằng kết cấu, không bớt bom. Giữ L45 Thường thì lấy một màn Khó xưởng (L67 Steel Veil) vào 44 cũng phải dời L44 Arcade Front đi, tốn hơn.
  - **Cờ vị trí 20:** đang Siêu khó (L20 Boss, xu 100, bot mù 4/30 thua toàn OOPS); hai đối thủ là **Khó** ở 20, Siêu khó đầu tiên ở 30. Theo đúng curve thì L20 thành Khó (`hard` true, `boss` false: xu 100 → 50, không banner Siêu khó) và nới về dải Khó. QUEUE (1)–(4) không ghi việc này nên chưa đổi: chờ Lead.
  - Ngoài U-318, ghi để Lead xếp việc: nhiều màn Thường / Dạy / Nghỉ dưới dải 80–90 %: L6 18/30, L7 19/30, L10 23/30, L11 24/30, L15 16/30, L26 17/30.
- **Bảng 50 vị trí** (bot mù mới nhất theo tên màn trong `bots-blind.csv`; L8 đo ở 22 TNT; cột curve chỉ ghi vị trí đối thủ có Khó / Siêu khó và đuôi 9):
| Vị trí | Slot | Tên | Bậc (file) | Curve đối thủ | TNT | Bot mù mới nhất | Lần đo |
|---|---|---|---|---|---|---|---|
| 1 | L1 | Pillar Stage | Dạy |  | 4 | 3/3 (moi 1/1, thuong 1/1, gioi 1/1) | u203-on 2026-12-22 |
| 2 | L2 | Spire Belfry | Dạy |  | 10 | 3/3 (moi 1/1, thuong 1/1, gioi 1/1) | u203-on 2026-12-22 |
| 3 | L3 | Clock House | Dạy |  | 18 | 3/3 (moi 1/1, thuong 1/1, gioi 1/1) | u203-on 2026-12-22 |
| 4 | L4 | Pile Light | Thường |  | 18 | 3/3 (moi 1/1, thuong 1/1, gioi 1/1) | u203-on 2026-12-22 |
| 5 | L5 | Red Barn | Thường |  | 22 | 3/3 (moi 1/1, thuong 1/1, gioi 1/1) | u203-on 2026-12-22 |
| 6 | L6 | Leaning Bell | Thường |  | 20 | 18/30 (moi 7/10, thuong 10/10, gioi 1/10) | bfd51b47 2026-12-20 |
| 7 | L7 | Mill Chimneys | Nghỉ |  | 24 | 19/30 (moi 3/10, thuong 6/10, gioi 10/10) | bfd51b47 2026-12-20 |
| 8 | L8 | Star Fort | Thường |  | 28 | 20/30 ở 22 TNT (moi 2/10, thuong 8/10, gioi 10/10) | u157-resc 2026-12-23 |
| 9 | L9 | Wedge Tower | Nghỉ | rất dễ | 20 | 6/6 (moi 2/2, thuong 2/2, gioi 2/2) | u157-off 2026-12-23 |
| 10 | L10 | Twin Bridge | Dạy |  | 26 | 23/30 (moi 10/10, thuong 8/10, gioi 5/10) | bfd51b47 2026-12-20 |
| 11 | L11 | Clock Spire | Nghỉ |  | 22 | 24/30 (moi 10/10, thuong 10/10, gioi 4/10) | bfd51b47 2026-12-20 |
| 12 | L12 | Tiered Pagoda | Thường |  | 24 | 28/30 (moi 10/10, thuong 9/10, gioi 9/10) | bfd51b47 2026-12-20 |
| 13 | L13 | Deco Steps | Thường |  | 24 | 30/30 (moi 10/10, thuong 10/10, gioi 10/10) | bfd51b47 2026-12-20 |
| 14 | L14 | Dome Opera | Thường |  | 20 | 29/30 (moi 10/10, thuong 9/10, gioi 10/10) | u157-resc 2026-12-23 |
| 15 | L15 | Fire Hall | Dạy |  | 24 | 16/30 (moi 7/10, thuong 5/10, gioi 4/10) | u197-0101b 2027-01-01 |
| 16 | L16 | Terminus Hotel | Dạy |  | 22 | chưa đo |  |
| 17 | L17 | Brewery Yard | Thường |  | 24 | chưa đo |  |
| 18 | L18 | Gate Keep | Thường |  | 28 | 30/30 (moi 10/10, thuong 10/10, gioi 10/10) | u197-0101 2027-01-01 |
| 19 | L19 | Granary Wharf | Dạy | rất dễ | 22 | 23/30 (moi 8/10, thuong 6/10, gioi 9/10) | u197-0101 2027-01-01 |
| 20 | L20 | Twin Spire Minster | Siêu khó | Khó **lệch** | 30 | 4/30 (moi 3/10, thuong 1/10, gioi 0/10) | u157-resc 2026-12-23 |
| 21 | L21 | Pilotis Tower | Dạy |  | 22 | chưa đo |  |
| 22 | L22 | Shell Hall | Thường |  | 22 | 27/30 (moi 7/10, thuong 10/10, gioi 10/10) | 41fb3c69 2026-12-20 |
| 23 | L23 | Teal Curtain | Thường |  | 24 | 28/30 (moi 9/10, thuong 9/10, gioi 10/10) | 41fb3c69 2026-12-20 |
| 24 | L24 | Civic Steps | Khó | Khó | 24 | 24/30 (moi 6/10, thuong 8/10, gioi 10/10) | u197-0101 2027-01-01 |
| 25 | L25 | Tram Depot | Dạy |  | 22 | 30/30 (moi 10/10, thuong 10/10, gioi 10/10) | u83-L24-L25-b10 2026-12-20 |
| 26 | L26 | Harbour Control | Thường |  | 24 | 17/30 (moi 7/10, thuong 6/10, gioi 4/10) | u157-resc 2026-12-23 |
| 27 | L28 | Tank Farm | Khó | Khó | 28 | 12/30 (moi 6/10, thuong 0/10, gioi 6/10) | u157-resc 2026-12-23 |
| 28 | L27 | Crown Exchange | Thường |  | 24 | chưa đo |  |
| 29 | L29 | Car Park Tower | Nghỉ | rất dễ | 22 | chưa đo |  |
| 30 | L30 | Lift Bridge | Siêu khó | Siêu khó | 32 | 23/30 (moi 9/10, thuong 7/10, gioi 7/10) | u157-resc 2026-12-23 |
| 31 | L31 | Star Dome | Thường |  | 21 | chưa đo |  |
| 32 | L32 | The Bullet | Thường |  | 15 | chưa đo |  |
| 33 | L33 | Shell Pier | Nghỉ |  | 15 | chưa đo |  |
| 34 | L35 | Grand Stage | Khó | Khó | 28 | chưa đo |  |
| 35 | L34 | Rivet Depot | Thường |  | 15 | chưa đo |  |
| 36 | L36 | Harbour Crane | Nghỉ |  | 24 | chưa đo |  |
| 37 | L38 | Braced Tower | Khó | Khó | 26 | 9/12 (moi 2/4, thuong 3/4, gioi 4/4) | u260-s2 2026-12-31 |
| 38 | L37 | Office Row | Thường |  | 24 | 11/12 (moi 3/4, thuong 4/4, gioi 4/4) | u200-L37 2026-12-22 |
| 39 | L39 | Block Party | Nghỉ | rất dễ | 26 | chưa đo |  |
| 40 | L40 | Twin Stage | Siêu khó | Siêu khó | 32 | chưa đo |  |
| 41 | L41 | Harbour Hall | Nghỉ |  | 24 | chưa đo |  |
| 42 | L42 | Back Court | Thường |  | 26 | chưa đo |  |
| 43 | L43 | Fuel Yard | Thường |  | 26 | chưa đo |  |
| 44 | L44 | Arcade Front | Thường | Khó **lệch** | 28 | chưa đo |  |
| 45 | L45 | Glass Keep | Thường |  | 20 | bản Khó cũ 16 TNT: 4/12 (moi 0/4, thuong 0/4, gioi 4/4); L45r chưa đo | u264-45gc-t16b 2026-12-31 |
| 46 | L46 | Night Market | Nghỉ |  | 26 | chưa đo |  |
| 47 | L47 | Crown Tower | Thường | Khó **lệch** | 26 | chưa đo |  |
| 48 | L49 | Spiral Row | Nghỉ |  | 26 | 30/30 (moi 10/10, thuong 10/10, gioi 10/10) | u236-49s7 2027-01-01 |
| 49 | L51 | Lantern Street | Nghỉ | rất dễ | 32 | 30/30 (moi 10/10, thuong 10/10, gioi 10/10) | u301-51h0 2027-01-01 |
| 50 | (L50 xưởng) | The Curtain | Siêu khó | Siêu khó | 30 | chưa vào game | |

## 2027-01-01 PREP (320): U-310 (b) vòng tay 2 + U-325 (chạm nhanh, cảnh báo chuỗi) + U-323 (hết TNT còn booster), chưa compile trong Unity
- STATE lúc vào: chờ chấm `0b0bbae0` → chỉ gộp `cg-good-20270101-154143-61157-7057` (`b071fc27`); giữa phiên `0b0bbae0` PASS → gộp `cg-good-20270101-164933-61157-1871` (`19357351`), đều sạch.
- Commit: `e0fb0ea2` (U-310 (b): `Game.cs`, bench `u310.cs`, `docs/analytics-events.md`), `e4d195d1` (U-325: `Game.cs`, `Streak.cs`, `Overlays.cs`, bench `u325.cs`), `dc67a8f5` (U-323: `Game.cs`, `Hud.cs`, `Overlays.cs`, bench `u323.cs`).
- **U-310 (b) đổi gì** (`Game.AgainOn` VẪN `false`, lượt build bật khi bench đạt): sau nổ 2 chưa đủ mà còn TNT → vòng 2 (`againRound` 2, `AgainRounds = 2`): tay lại chỉ chỗ GIỜ chạm tới được (cùng `StartAgainSpots` / `AgainReach` / `AgainStandIn` của PREP 319), không có viên thuốc dock lần 2, giữ lại 2 TNT (`AgainKeep2`; nếu kho ít thì vẫn chỉ tối đa `min(stock, 2)` chỗ), rồi tay lên BLAST; vòng cuối chưa đủ → viên `Blast again!` một lần như cũ. Vòng 2 không có chỗ nào → thẳng viên `Blast again!`. Bước analytics mới `again2_spots`, `again2_blast`, `again2_done*` (đã ghi vào `docs/analytics-events.md`). `lastAgainSpots2` cho bench.
- **U-325 đổi gì:** (1) `HandleInput`: ngón thứ hai chỉ "lên cò" chụm (`pinchArmD`); chụm bắt đầu khi khoảng cách đổi > `PinchSlop` 12 pt và ≥ `PinchMinD` 40 pt, tính từ khoảng cách lúc đó (khung không nhảy); dưới 40 pt coi như 40 (`Pinch(max(d, minD))`). Trước khi chụm, ngón 2 là một chạm riêng (`Tap2`, cùng luật trượt 18/10 pt như ngón 1), đặt TNT khi nhấc. Ngón 1 đang kéo xoay mà chụm bắt đầu → `DragEnd` như kéo thường. `Game.FakePts` (hàng khung ngón giả cho bench, xoá ở `ResetStatics`). (2) `Pause > Home / Restart`: nếu rời lúc này làm mất chuỗi đang hiện (`Streak.LostByLeaving`: màn mới ≥ 6, lượt đã tiêu bằng BLAST/Ball/Strike, chưa thắng, chuỗi ≥ 2) → thẻ `Lose Your Streak?` có sẵn (`Overlays.StreakWarn` qua `PauseStreakWarn`) đè lên thẻ Pause, giấu khung Pause; `Keep Playing` về lại thẻ Pause (vẫn pause), `Give Up Streak` đi tiếp (Home: `LeaveStreak`; Restart: `Streak.Begin` gãy chuỗi như cũ). Không có gì mất thì đi thẳng như cũ. Không thêm chữ, không đổi luật chuỗi. Nút Back Android khi thẻ cảnh báo đang lên: không làm gì (giống thẻ cảnh báo trên thẻ Thua hiện nay).
- **U-323 đổi gì:** hết TNT (kho 0, không TNT sống), còn lượt, còn Ball (có lượt dùng / trả trước / còn nhát Ball nợ) hoặc Strike, chip đang hiện: `WaveDone` kết thúc đợt khi thế giới gần yên (< 3 vật > 1 m/s) được `BoostStill` 1 s thời gian game (thay vì chờ mốc 4 s / 10 s rồi thêm U-186 3 s); `WaveEnd` không Thua mà về Plan như mọi đợt (`wave++`, `planLive`: toà đổ chậm vẫn tính, đạt 85 % vẫn thắng), rồi `BoostStart`: chip lắc mỗi 1.6 s (`Hud.Wiggle`), vòng + tay trên chip như bắt dùng lần đầu (`Tutor.chipSpot`: vị trí tay của `isBoostSpot`, không tối màn, không nuốt chạm; node tên `boostRing` để dòng dock vẫn hiện), dòng dock = câu của booster (`Smash a whole chunk.` / `Drop it from the sky.`, `Hud.RefreshPlaceHint` đọc `Game.BoostKey`). Không dùng trong `BoostWait` 6 s (đếm lại từ 0 khi bấm chip lên cò; dừng đếm khi ngón tay đang chạm, bài dạy khác đang chỉ, hoặc pause) → chờ thế giới yên 0.5 s (tối đa `BoostCalmMax` 3 s nữa, như U-186) → `wave--`, `Lose(null)`: thẻ như cũ (kể cả luật U-307(c) < 50 %). Không mất booster, không đổi luật thắng thua, không sự kiện mới; `level_end` giữ số đợt cũ. Sau nhát Ball 1 (còn nhát 2 nợ, Ball vẫn lên cò) → đợt sau lại nhắc, dòng dock `Tap to Swing`.
- Đã kiểm trong PREP (không Unity): Roslyn `Assets` editor / iOS / Android 0 lỗi 0 cảnh báo (`/tmp/cb320c/build.sh <Assets> <đích>`); C# 6: chỉ 17 lỗi `in` có sẵn trong file khác, 0 lỗi mới; thân bench `u310.cs`, `u325.cs`, `u323.cs` biên dịch ở C# 6 (`/tmp/cb320c/benchchk.sh`). Một agent rà độc lập 3 commit (kết quả ghi dưới nếu có sửa).
- **Lượt build (Claude, Unity MCP), theo thứ tự:**
  1. `refresh_unity(force)` → compile 0 lỗi 0 cảnh báo; **restart Play**; Console sạch.
  2. Game view 1080×1920, Home trên màn. `u310.cs` (loader reflection, chờ `DONE` ở `/tmp/cbm/u310.txt`, ~2–4 phút). Đạt: 10/10 dòng `hand` có `ROUND 2 spots …` rồi `END … phase Done` thắng ở nổ 3 (`wave 3`, pct ≥ 85) với `stock` ≥ 2; không `NOT PLACED` / `TOO MANY TAPS` / `STUCK?` / `TIMEOUT`; `off:*`, `off2:*`, `restart`, `won1` (spots −1, step 0), `rounds1` (sau nổ 2 chỉ viên thuốc), `max:2`, `max:3` không kẹt. Chưa đạt: đọc `pick [... r2: ...]` (vòng 2 chỉ chỗ nào), `spots2`; nếu vòng 2 thiếu chỗ cho nhà B → thử `AgainKeep2 = 1` (bench `/tmp/cbm/u310-jobs.txt` + sửa static qua execute_code) rồi ghi số, không đổi TNT / kết cấu / ngưỡng.
  3. Đạt 10/10 → `Game.AgainOn = true` (1 dòng, commit riêng `unity: [U-310] bật …`), compile, chạy lại `hand` ×3; chụp từng bước ở 1080×1920 và 1320×2868 (`u310-hand-*-{1pill,2spot,3after1,4blast,6spot2,7after1r2,8blast3,5end}.png` → `mac-shots/u310/`, cho Lead gửi Khai). Soi: viên thuốc tắt trước `Hit what's left!`; tay không đè chữ; vòng 2 không có viên thuốc dock.
  4. `u325.cs` → dòng cuối `OK n`. 10 dòng `tap2:40px:*` đều `framing unchanged` + `2 TNT placed, no BLAST`; `pinch:out` zoomT giảm, `pinch:in` tăng, và chạm thường sau đó đặt 1 TNT; `jump:*` khung không đổi; `streak:4:home|restart`: cảnh báo lên, `Keep Playing` về Pause, bấm lại → cảnh báo, `Give Up Streak` → Home / chơi lại với chuỗi 0; `streak:0:home`, `streak:4:noblast`, `streak:4:old` đi thẳng. Ảnh `/tmp/cbm/u325-streak_4_home-warn.png` → `mac-shots/u325/` (soi: thẻ cảnh báo đủ chữ, khung Pause ẩn, không lộ nút ✕ phía sau). Nếu `tap2` FAIL vì `none found` (không có cặp chỗ 40 px cách ≥ 1.2 m): thử `IDX` khác trong bench (L12), ghi lại. Thêm một lần chạm thật bằng chuột: kéo xoay vẫn xoay, cuộn chuột vẫn zoom.
  5. `u323.cs` → `OK n`. `ball`/`sky`: `shown <= 2 s (game) after still`, ring + dòng dock đúng, `no card before BoostWait`, `the card <= 8 s after still`, `no booster lost`; `none`: thẻ ≤ 8 s sau khi yên, không về Plan; `use`: lên cò thì vòng tắt + dòng `Tap to Swing`, vung xong kho 2 → 1, đợt sau nhắc lại nhát nợ, kết thúc Done; `slow`: không thẻ khi gạch còn trượt, thẻ ≤ 2 s sau khi dừng; `pause`: đồng hồ dừng khi pause. Nếu `a loss with one TNT` FAIL (1 TNT thắng L13): đổi `IDX` trong bench. Ảnh `/tmp/cbm/u323-ball-0-shown.png`, `u323-sky-1-shown.png` ở 1080 và 1320 → `mac-shots/u323/` (soi: tay nằm trên chip, không che số đỏ; dòng dock không đè chip/BLAST).
  6. Bench cũ: `u303.cs` (vung Ball khi kho TNT còn đầy) và `u307c.cs` (gọi `Lose` thẳng) không đi qua nhánh U-323; `u236tap.cs` / `tapgrid.cs` đi qua `Tap` (U-325 không đổi `Tap`, chỉ đổi đường vào) — chạy lại `u236tap.cs` nếu kịp. Bot (`BotBench`) không dùng booster nên không đổi.
  7. Tester (TESTER.md mục 3): U-310 logic + bài dạy (L2, 3 lượt theo tay + 3 lượt trái tay); U-325 chức năng (L13 hai chạm nhanh, Pause > Home với chuỗi); U-323 chức năng (một màn ≥ L9 chơi tới hết TNT khi còn Ball: nhắc, dùng được, không dùng thì thẻ). Không chạy lại màn không đụng tới.

## 2027-01-01 PREP (320, tiếp): sửa theo bản rà độc lập + U-312 (a)(c), chưa compile trong Unity
- Commit thêm: `6fe239e1` (U-325: ngón 1 đang kéo thì lúc chụm bắt đầu `DragEnd(downPos)` = thả ở chỗ bắt đầu, vì `DragEnd` của Gemini U-321 quay 1/4 khi vuốt nhanh > 14 pt), `eb3658b3` (sửa theo bản rà), `27f21de2` (U-312).
- **Bản rà (agent đọc độc lập 3 commit PREP 320) tìm ra, đã sửa ở `eb3658b3`:**
  1. **Nặng (U-325):** ngón tay nhấc lên lúc game không đọc chạm (thẻ Pause, `introHold`) không bao giờ gửi "ended" → `downId` chết; từ đó mọi chạm mới bị coi là ngón 2 (không kéo xoay được) và `BoostStep` của U-323 chờ mãi (`downId != MinValue`). Sửa: đầu `HandleInput`, id nào không còn trong các ngón đang chạm (`Pointer.Read` liệt kê cả ngón đứng yên) thì quên; đang kéo thì `DragEnd(downPos)`.
  2. U-325: chụm gắn với đúng hai id ngón (`pinchA/B`); cặp khác (một ngón nhấc, ngón thứ ba xuống ở khung sau) thì lên cò lại từ khoảng cách của cặp mới; đang chụm mà đổi ngón thì `PinchBegin` lại (khung không nhảy).
  3. U-323: hết giờ chờ lúc Ball/Strike đang lên cò → `Lose` với `armed` còn đó → Play On xong chạm đầu tiên vung Ball, mất một lượt booster. Sửa: `DoRescue` hạ cò (`armed = null`, `RefreshChips`); lượt trả trước / nhát nợ vẫn giữ, bấm chip là lên lại.
  4. U-323: đang chờ mà bấm chip 0 lượt → thẻ `Get More` / quảng cáo mở, 6 s sau thẻ Thua đè lên. Sửa: `CardOver()` (`getmore`, `coinShortage`, `iapMockModal`, `mockAdModal`, `MockAds.RewardedBusy`, `Store.AnyWaiting`) → đồng hồ dừng và đếm lại từ 0 khi đóng.
  5. U-323: thắng/OOPS muộn trong lúc chờ làm `level_end` báo thừa 1 đợt. Sửa: `BoostOver()` trong `Win`/`Lose` trả lại đợt `WaveEnd` mở cho booster nếu booster chưa dùng (bỏ `wave--` riêng trong `BoostStep`).
  - Bench thêm: `u325` job `swap` (3 chạm nhanh A, B, C; cặp đổi khi A nhấc → +3 TNT, khung không đổi), `dead` (ngón đặt lên, Pause, nhấc lúc pause, Resume → `downId` trống; kéo 120 pt → quay đúng 1/4, không TNT); `u323` job `armed` (thẻ không sớm hơn `BoostWait` sau khi lên cò; Play On hạ cò; chạm = 1 TNT, kho Ball giữ nguyên), `card` (Get More mở 8 s: không thẻ Thua; đóng bằng ✕: thẻ ≥ `BoostWait` sau đó), mọi job ra thẻ Thua: `wave` = đợt của BLAST (job `use`: +1).
- **U-312 (a)** (`Overlays.StreakWarn`): thẻ `Lose Your Streak?` có nút ✕ riêng (`closeX`, `ui-k-btn-x`, góc phải trên như thẻ Pause) → về lại thẻ nó che (`Continue?` hoặc thẻ Pause), dù đủ hay thiếu xu; không trừ xu, không mất lượt (như `Keep Playing`); nút Back Android đi đúng đường đó (trước đây Back không làm gì trên thẻ này). Chữ tiêu đề chừa chỗ cho ✕: lề hai bên 80 pt (best fit, min 24) — **cần soi 1:1 ở 1080 và 1320**: tiêu đề không chạm ✕, không quá nhỏ; nếu xấu thì báo Gemini chỉnh phần nhìn (vùng của Gemini), logic giữ nguyên. Sau khi quay lại, bấm X của `Continue?` lần nữa → thẳng bước Try Again (cảnh báo 1 lần mỗi thẻ, như `Keep Playing` xưa nay).
- **U-312 (c)** (`OfferTiming.OnHome`): quà ngày miễn phí đi TRƯỚC gói; gói tới hạn tự mở ở lần về Home sau (cùng phiên được; trần 1 gói/phiên chỉ đếm gói); mỗi lần về Home vẫn tối đa 1 thẻ. `u261.cs` không đặt `giftReady` nên không đổi kết quả. `docs/offers-wiring.md` cập nhật.
- Kiểm trong PREP: Roslyn editor / iOS / Android 0 lỗi 0 cảnh báo; C# 6 không lỗi mới; `benchchk` `u312.cs`, `u323.cs`, `u325.cs` qua.
- **Lượt build, thêm vào các bước của mục PREP 320 ở trên:**
  - Bước 4 (`u325.cs`): thêm `swap` và `dead` phải `ok`; `dead` mà FAIL `the resting finger is the first finger` = chỗ đặt ngón (0.5, 0.42 màn) rơi vào UI → đổi chỗ trong bench.
  - Bước 5 (`u323.cs`): thêm `armed`, `card`, dòng `the wave reported` đều `ok`.
  - Bước mới: `u312.cs` (Home trên màn; tự đổi Game view 1080×1920 rồi 1320×2868 và trả lại cỡ cũ) → `OK n`. 7 dòng `logic …` đúng; `warn:coins|short|noads|back`: `Continue? first`, cảnh báo đè, nút xanh đúng (Play On 900 / Keep Playing), có ✕; ✕ (hoặc Back) → về `Continue?`, `Hold to See` hiện lại, `rescueRv` có (không có ở `noads`), xu + chuỗi + lượt không đổi; X lần nữa → Try Again, chuỗi 0. `pause:x`: ✕ và Back đều về thẻ Pause (vẫn pause, chuỗi giữ), `Give Up Streak` → Home, chuỗi 0. `home:newday` daily → pack:starter → none; `sameday` pack:starter → none; `bought` daily → none; `loss` daily → none → pack:starter. Ảnh `/tmp/cbm/u312-*-{warn,back,pausewarn,arrival1,arrival2}.png` ở cả hai cỡ → `mac-shots/u312/` (soi ✕ + tiêu đề, thứ tự thẻ Home).
  - Bench cũ nên chạy lại vì `OfferTiming.OnHome` đổi thứ tự: `u261.cs` (OK 32), `iap.cs` (không tụt 372).
  - Tester (TESTER.md mục 3, chức năng): U-312 một lượt: thua sát L≥6 có chuỗi ≥ 2, đủ 900 xu → X → cảnh báo → ✕ → xem QC miễn phí được; mở app ngày mới ở L≥10 chưa mua Starter: Daily Gift trước, Starter ở lần về Home sau.

## 2027-01-01 BUILD (PREP 320, MERGED=10): U-310 (b) bật, U-325, U-323, U-312 (a)(c) — xong, YIELD 19:2x
- Commit lượt build: `29f7e993` (U-310 AgainTapAt), `b6c0076f` (U-310 `AgainOn = true`), `0e260ab4` (U-323 không toast "Didn't budge" khi còn booster + bench), `5f8b4414` (U-312 tiêu đề 1 dòng + bench). Báo cáo `reports/build-20270101-u310-u325-u323-u312.md`.
- Bài học bench: (1) `u323` mở màn phải phá được khối (mọi khối L13 ≥ 560 hp; 1 TNT = không gì vỡ); 3 TNT ở B77 sập cả màn, ở C171 thì ~10 %, khoảng 1/8 lần sập hết nên job được chạy lại. (2) Đẩy mảnh để "trượt chậm" phải tắt trọng lực + va chạm, nếu không nó dừng ngay trong khung (`maxSteps = 2`/khung). (3) `Screen.width` trong `EditorApplication.update` là cửa sổ editor (2412×1318), không phải Game view: đặt tên ảnh theo cỡ mình đã đặt. (4) CodeDom (C# 6) gọi hàm có tham số `in` phải viết `ref` (như `u261.cs`). (5) `CardTxt` có `verticalOverflow = Overflow`: best fit không thu chữ theo chiều cao; tiêu đề cần một dòng thì đặt `Truncate`.
- Còn mở: `u310` 1080 chưa chạy lại sau `29f7e993` (đã nhờ tester). Việc Claude kế: `U-319`.

## 2027-01-01 PREP (321): U-319 mạng (tim) + bench U-328 (thang TNT L7), chưa compile trong Unity
- Gộp tag `cg-good-20270101-181127-61157-7499` (`a14f11dc`) rồi `cg-good-20270101-193231-61157-20798` (`6527b323`), không xung đột; không gộp thẳng ws-unity.
- Commit: `d6a7636c` U-319 (code + docs + bench `u319.cs`), rồi commit bench (`u319.cs` cỡ Game view + `lose0` + `noads`, `u328.cs`) và notes này.
- Đã kiểm trong PREP (không Unity): Roslyn `Assets` editor / iOS / Android exit 0, không cảnh báo (cả sau khi gộp tag mới); dòng thêm ở C# 6: 0 lỗi (`/tmp/cb321c/c6/run.py`); thân `u319.cs` biên dịch ở C# 6 và 9; `u328.cs` ở C# 6 và 9 với `Assembly-CSharp(-Editor).dll` thật của Unity (cần BotBench).
- **U-319 đổi gì:**
  - `Lives.cs` (mới, logic thuần như `Streak.cs`): `LivesConfig` (bật/tắt, 5 mạng, 30 phút, từ L20, Refill 900 xu; `Apply` cho cấu hình từ xa U-218, `Reset`), `LivesState` trong save (`lost`, `owe`, `next`; save cũ = đầy), `Tick` chống lùi giờ (chờ tối đa 1 chu kỳ, không âm), `Spend` / `Won` / `Settle` / `Refill` / `AddOne`, `Clock` ("28:24", "1:02:03").
  - Lượt mắc nợ 1 mạng ở lần nổ đầu (`Game.TrySpent`, chỉ khi `Lives.Active`); thắng thì xoá nợ (`Game.Win`); rời màn (`App.EndLevel` → `App.SettleTry`) hoặc mở lại app (`App.Awake` "relaunch") thì lấy mạng. Nên: Play On luôn đến trước, Play On rồi thắng không mất, mỗi lượt tối đa 1.
  - `App.Gate` / `App.Play`: mọi nút Play (Home, thẻ rương, City Map nút màn + Play, Next của thẻ thắng, Try Again / Next Level / Use Safety Net của thẻ thua, Pause > Restart) hết mạng thì mở `Overlays.MoreLives`; ✕ ở lại chỗ cũ (thẻ thắng đã đóng thì về Home). `PlayLevel` không hỏi (bench, phím dev, vào thẳng L1–L3).
  - `Overlays.MoreLives`: tim + số, "Next life in mm:ss" (`LivesTicker`), `Refill` 900 (thiếu xu: thẻ thiếu xu, mua xong quay lại), `Free +1` chỉ khi `MockAds.RewardedAvailable()`. Viên mạng Home (`home/col/livesPill`) tạm dưới logo, ẩn trước L20.
  - Sự kiện `life_lost` / `lives_out` / `lives_card` / `lives_refill` / `life_ad` + GameAnalytics `lives:*`, ghi ở `docs/analytics-events.md`.
- **Cách hiểu đặc tả (báo Lead khi viết báo cáo):**
  1. "Từ L20" = từ khi tới L20 (`Save.D.level ≥ 19`), kể cả chơi lại màn cũ: người đang ở L20 chơi lại L5 cũng theo luật mạng.
  2. Mạng mất lúc rời lượt, không phải lúc bấm "No thanks": kết quả như QUEUE (Play On đến trước, tối đa 1 mỗi lượt); Play On hiện lại ở bước 2 khi ví đổi vẫn cứu được mạng. Bỏ app ở thẻ thua: mất khi mở lại.
  3. Viên Home tạm dưới logo vì thanh trên không còn chỗ; U-320 (Gemini) đưa nó cạnh ví và làm hình.
  4. `Free +1` theo cùng luật với các chỗ quảng cáo khác: Editor và bản thử (`CB_TEST_STORE`) có quảng cáo giả; bản store chỉ hiện khi `Services.RewardedOn` và SDK sẵn sàng (hiện tắt).
  5. Đồng hồ của mạng vừa mất tính từ lần nổ đầu của lượt (`LivesState.at`), không từ lúc rời thẻ: tắt app 3 giờ sau khi nổ thì mở lại mạng đó đã về; ngồi ở thẻ thua 2 phút rồi Try Again thì viên Home còn ~27:xx. (Bản rà độc lập: hồi theo giờ thật kể cả khi tắt app.)
  6. More Lives mở từ một nút Play mà có mạng về trong lúc mở: số trên tim đổi, bấm Refill thì vào màn luôn, không trừ xu (U-320 có thể đổi nút đó thành Play). Từ viên Home thì Refill luôn là đầy 5.
- **Lượt build: kế hoạch kiểm U-319 (Unity MCP)**
  1. `refresh_unity(force)` → Console 0 lỗi, không cảnh báo mới; **restart Play**. Kiểm Home đang hiện.
  2. **Save Editor:** các bench cũ BLAST mà không trả save (`play.cs`, `u135`, `u172b`, `u203`, `u229shots`, `u236tap`, `u256`, `uxtour`, ...) từ L20 giờ tốn mạng. Home Play mở More Lives là đúng luật, không phải lỗi. Gỡ: Refill, hoặc `CityBlast.Save.D.lives = new CityBlast.LivesState(); CityBlast.Save.Write();`, hoặc `CityBlast.LivesConfig.On = false` cho phiên bench.
  3. `u319.cs` qua loader reflection → `/tmp/cbm/u319.txt` `OK 112` rồi `DONE` (98 dòng ở 1080, 14 ở 1320). Bench tự đổi Game view 1080×1920 rồi 1320×2868 và trả lại cỡ cũ; trả save, `LivesConfig`, `Store.asRelease`. Chậm nhất là `out5` (5 lượt thua L20). Job lỗi: đọc dòng `FAIL`/`ERR`, chạy lại riêng bằng `/tmp/cbm/u319-jobs.txt` (vd `size:1080x1920 out5`).
  4. Ảnh `/tmp/cbm/u319-{card-lose,card-home,card-noads,home,card-pill}-{1080x1920,1320x2868}.png` → `mac-shots/u319/`. Soi: viên mạng không đè logo, rail, hex rương ở cả hai cỡ (thử thêm 1 cỡ thấp nếu Home có `compactH`); chữ "Next life in 28:24" và "Need N" không tràn; thẻ không có `Free +1` vẫn cân.
  5. Chạy lại bench có luồng thẻ thua / Pause / Home Play: `iap.cs` (không tụt 372), `u261.cs` (OK 32), `u312.cs`, `u323.cs`, `u325.cs`. Save của chúng dưới L20 hoặc đầy mạng thì không đổi kết quả.
  6. Tay một lượt ở 1080: save L20, thua → thẻ thua (chưa mất) → Try Again → viên Home 4 + ~30:00; Pause > Home trước khi nổ không mất. **Tắt app thật:** L20 BLAST rồi thoát Play giữa màn, vào lại Play → Home 4 mạng, `events.jsonl` có `life_lost` `how` `relaunch` (bench chỉ gọi `SettleTry("relaunch")`, không chạy lại `App.Awake`).
  7. Tester (TESTER.md): U-319 là luật hệ thống, không đổi màn: một lượt chức năng (L20 thua, 5 lần → More Lives, Refill 900, Free +1 giả, thoát trước nổ không mất). Không chạy lại màn.
- **Cho U-320 (Gemini, hình):**
  - Node: `home/col/livesPill` (`ic` tim, `ic/n` số, `tm` "Full" / đồng hồ, `plus`); thẻ `moreLives`, trong `col/panel`: `ribbon`, `closeX`, giếng kem có `heart` (số `n` trên tim) và `tm`, `buyWrap` (`refill`, `need` khi thiếu xu), `rvWrap/lifeAd`; `LivesTicker` trên gốc thẻ. Bench `u319.cs` tìm theo các tên này: đổi tên thì sửa bench cùng commit.
  - Đọc số: `Lives.Left(ref Save.D.lives, GameClock.Now)` (mạng cho lượt mới), `Lives.SecsToNext(...)` (0 = đầy), `Lives.Clock(secs)`. Gọi `GameClock.Read()` trước.
  - Tim vỡ −1 ở thẻ thua: khi `Save.D.lives.owe != 0 && Lives.Active(Save.D.level)`, rời thẻ này sẽ mất 1 mạng.
  - Chữ đang dùng (≤ 6 từ): "More Lives", "Next life in mm:ss", "Lives are full!", "Lives full!", "+1 Life!", "Watch full ad for +1 Life", "Refill", "Free +1", "Full", "Need N".
- **U-328 (lượt build kế, mỗi lượt một màn, L7 trước; chỉ thêm TNT, không đổi toà):**
  1. `u328.cs` qua loader (Home, không mở màn) → thang `BotBench.StartBlind("7", 10, "u328-L7t<tnt>")` ở `tntOverride` 24, 28, 32, 36, 40, 44, không cứu (như u318 L8). Dừng ở mức đầu tiên đạt ≥ 27/30 và mỗi vai ≥ 8/10; mức dưới trượt cách ≥ 4 thì chạy thêm mức giữa. Kết quả `/tmp/cbm/u328.txt` (`7 KEEP t<n>`); hàng vào `metrics/bots-*.csv`. Mỗi mức ~1 phút. Dừng giữa chừng: ghi `stop` vào `/tmp/cbm/u328-stop.txt`.
  2. Luật đợt 1: lời giải mẫu L7 = 15 TNT (`L07.json` `plan`). `play.cs` job `7:P` (cả lời giải một lần BLAST): thắng đợt 1 thì mức TNT phải < 45 (15 > 1/3). L8 cần 28 → 38 mới đạt, nên L7 có thể cần tới 40+.
  3. Chốt: `L07.json` `stock.tnt` + `tntStart`; `unity/tools/levelgen/levels.js` U7 (dòng `charges: { tnt: 24 }, tntStart: 24`, ~266) theo, kèm chú thích số đo như U8. Đo lại với file (không override, tag `u328-L7-json`). Khung không đổi vì toà không đổi.
  4. L6 (20 TNT, lời giải 4 quả) và L39 (26 TNT, lời giải 3 quả): lời giải dùng ≤ 1/3 TNT ngay bây giờ. Nếu `6:P` / `39:P` thắng đợt 1 thì luật "không thắng đợt 1 bằng ≤ 1/3 TNT" đã trượt trước khi thêm TNT, và thêm TNT làm tỉ lệ thấp hơn nữa: báo Lead trước khi sửa (L39 ở vị trí 39 phải rất dễ).
  5. Tester: sửa độ khó → 3 lượt L7 (TESTER.md).
- **U-301 (sau U-328 nếu còn giờ): L48 Steel Exchange (Khó) + L50 The Curtain (Siêu khó) vào game, lấp hai vị trí phải có trước bản phát hành.**
  - Gộp `wt-levels` (`9f0e0617`, chỉ `lv/` + phiếu). Dựng lại ở PREP: `build.js /tmp/game.html /tmp/u321/game-<n>.html <n>` + `check.js` (`NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib`): **L48** exit 0, fails [], 56 khối / 106 mối, cao A 62 / B 15.4, đứng yên drift 0.004, lời giải 2 đợt 73.4 → 96.4 % (đợt 1 8 TNT 73.4 %: không thắng đợt 1), 34 TNT; **L50** exit 0, fails [], 190 / 404, đứng yên 0.003, lời giải 43.4 → 87.8 % (sát ngưỡng, phiếu U50 §7 có cách nới), sai chỗ 14 TNT 7.7 %, 30 TNT. Xuất thử `/tmp/u321/exp/L48.json` (82 KB), `L50.json` (242 KB): trùng từng byte bản xưởng `/tmp/u301/L48|L50/exp/`. occ45 góc Unity cũ: L48 3/7, L50 12/24 (chân A / B che nhau): phải đo chạm được trên Unity.
  - **Vị trí (hỏi Lead trước khi nộp):** L50 → 50 (Siêu khó, đúng curve). L48 là Khó: curve Khai duyệt 13:4x cần Khó ở 47 → đề xuất bảng `Order` `… 45, 46, 48, 47, 49, 50, 51` (L48 ở 47, L47 Crown Tower Thường sang 48; đuôi 9 = L49 rất dễ giữ ở 49). Chú thích `Order` còn ghi kế hoạch xưởng cũ (48 L54, 54 L48): sửa chú thích cùng commit.
  - Lượt build, mỗi màn một commit (JSON + `.meta` Unity tạo + dòng `Order` + phiếu §9): ở ws-unity xuất thật `EXPORT_OUT=unity/CityBlastU/Assets/Resources/Levels … export-levels.js /tmp/u321/game-<n>.html <n>` rồi `cmp` với `/tmp/u321/exp`; `refresh_unity(force)` + restart Play; đứng yên 10 s; khung 1080×1920 và 1320×2868 (x 0.05–0.95, y 0.10–0.90); lời giải 2/2 (`play.cs` `<vị trí>:P`); mù 6 lượt × 3 vai (Khó / Siêu khó: 3–5/10, phần lớn thua ở 70–84 %); tester Gemini 10 lượt quyết bậc. Trượt thì `REJECT` riêng màn đó.
  - **Lô sau (U-301): L52 Corner Bakery, L53 Mill Lofts (Thường, vị trí 52 / 53)**, bản xưởng đã chỉnh sau lần KHÔNG nộp 10:2x (bot Unity 30/30). Dựng + `check.js` ở PREP: **L52** exit 0, 181 khối / 412 mối, drift 0.003, lời giải đợt 1 **4 TNT → 66.5 %** rồi 98.6 %, 28 TNT, cả lời giải 1 đợt 16 TNT 98.8 %; **L53** exit 0, 183 / 432, drift 0.007, đợt 1 **6 TNT → 60.9 %** rồi 88.2 %, 30 TNT, cả lời giải 1 đợt 12 TNT 88.3 % (sát ngưỡng), sai chỗ 3 TNT 0.5 %. Xuất thử `/tmp/u321/exp/L52.json`, `L53.json`: trùng bản xưởng. Luật Lead 11:10 cho màn Thường: nộp nếu bot Unity mù ≥ 20/30 và lời giải không thắng đợt 1 bằng ≤ 1/3 TNT (web: đợt 1 dùng 4/28 và 6/30 mà không thắng); trên Unity đo lại đợt 1 bằng đúng các quả đầu của `plan` (4 / 6), `play.cs` chưa có chế độ này. Tester Gemini 10 lượt quyết bậc. Vị trí 54 theo curve là Khó: L54 xưởng giờ là Thường, cần Lead chọn màn Khó cho 54.

## 2027-01-01 BUILD (PREP 322, MERGED=20): U-328 L7 xong, BotBench.noise, L48 / L50 không nộp — YIELD 23:3x
- PREP 322 không để lại ghi chú (bị dừng lúc 22:32 giữa chừng `DG-3` R1: ảnh cắt ở `/tmp/dg3r1/`, chưa có `R1.md`). Phần gộp kiểm xong: compile 0/0, `Order` giữ thứ tự 49 màn, `play.cs` `size:` / `W` / `V` và `u301blind.cs` chạy.
- `a6c56acd` U-328 L7 24 → 30 TNT (bot mù file 30/30). **Lượt build kế của U-328: L6 (20 TNT, lời giải 4 quả), rồi L39 (26 TNT, lời giải 3 quả)**, mỗi lượt một màn. Thang `u328.cs`; đo lại bằng file với `u301blind.cs` (job `"<vị trí> 10 <tag>"`) ở phiên Play mới: PhysX lệch theo phiên, cùng mức có thể ra 29/30 rồi 27/30, nên chọn mức có khoảng an toàn. Luật đợt 1: lời giải 4 quả (L6) và 3 quả (L39) đã ≤ 1/3 TNT từ trước (xem PREP 321 mục 4): báo Lead trước khi sửa nếu `6:P` / `39:P` thắng đợt 1.
- `ee4a955a` `BotBench.noise = 1` = `NOISE=1` của `blind.js`; `u301blind.cs` trường thứ 4 mỗi dòng.
- `74b200b4` L48 / L50 không nộp, số ở phiếu §9 và NEEDS_REVIEW 23:3x (bot web vai moi không xoay; L48 tháp đổ −x kéo B). JSON đã xuất để ở `/tmp/cbm/b323-drafts/` (L48 `.meta` giữ GUID cũ `a1e59121…`). Chờ xưởng sửa / Lead chọn thước đo trước khi dựng lại.
- Cách bench trong lượt này: sao lưu save (`/tmp/cbm/save-b323.json`), `LivesConfig.On = false` trong phiên `play.cs` (bench thắng/thua ở vị trí ≥ 20), trả save bằng `Save.D = FromJson` + `Save.Write()`, bật lại mạng. Chạy BotBench ở phiên Play KHÔNG có callback `play.cs` (callback đó bỏ dừng Editor mỗi khung).

## 2027-01-01 PREP (01/01 23:06): U-301 lô 15 màn L51–L69 (JSON xưởng, chưa đo Unity) + bench `play.cs` + U-344 (3 mục), chưa chạy trong Unity
- Gộp tag `cg-good-20270101-220701-61157-27684`, `wt-levels` (`f33245e1`, phiếu U92 + sửa chờ của `blind.js`), rồi tag `cg-good-20270101-230600-61157-17511` (`16082a35`: L7 30 TNT, `BotBench.noise`, L48 / L50 §9). Không gộp thẳng ws-unity. STATE lúc gộp: `commit_awaiting_verdict: none`.
- Kiểm trong PREP (không Unity): Roslyn `Assets` editor / iOS / Android exit 0, không cảnh báo, **có cả `ENABLE_LEGACY_INPUT_MANAGER`** (dự án để Active Input Handling = Both; bộ cũ `/tmp/cb321c/build.sh` không có define này, bản mới `/tmp/cb344c/build.sh`); dòng thêm ở C# 6: 0 lỗi; thân bench `u344.cs`, `u344back.cs`, `play.cs`, `uxtour.cs` biên dịch ở C# 6 (`/tmp/cb344c/benchchk.sh`). `m6gate.py` trên worktree: exit 0 (L63 "treo" 11 khối có mối: mái đua / ban công, xem ảnh; L68 toà chính M 6 chân 0 % tường: "ok" trong cửa sổ 5 màn).
- **Commit (mỗi màn một commit: JSON + `.meta` mới, KHÔNG có dòng `Order`)**: công cụ `09a8092a` `3e1ef10e` (`tools/levelgen/u301add.py`: chép JSON xưởng `run/plan-3010/levels/json/L<n>.json`, kiểm slot / số khối / TNT / plan, `.meta` giữ GUID cũ nếu có); lô 1 `8dacce10` L54, `ad4dd6ef` L51 (thay bản Nghỉ), `1a6ae9a4` L52, `6556b3d1` L53, `94158dc3` L58, `1fd52068` L56, `e2a8b371` L59, `cde49979` L55; bench `d1de4f19` `play.cs`; lô 2 `59895260` L61, `df5cdd9c` L62, `f41ed89d` L63, `f7a77d87` L65, `0ed1229b` L66, `4f173de3` L68, `f0849ae4` L69; U-344 `c53be6af` (1), `c5449cbf` (2), `1f8d710a` (3), `77d5fa91` (u344.cs 2 lượt / màn), `d5c8f62a` (2) sửa theo bản rà độc lập (PREP 02/01), `4f779254` (2) dựng lại theo bản rà thứ hai; U-340 `baa6298c` (phần `Game.cs`).
- **Vì sao không có dòng `Order`**: hai dòng `Order` kề nhau ở hai commit thì không revert riêng được (thử ở `/tmp/revtest1`: "patch failed"), mà `drop_rejected` của relay revert từng commit. Lead 23:2x: giữ chỗ trống như `thu-tu-*.md`, chốt `Order` MỘT lần khi đủ màn. Nên lúc này các màn mới chơi SAU vị trí 49 theo số file (LevelData.Slots, U-318). Bản JSON giống từng byte bản xưởng `/tmp/u301/L<n>/exp/`.
- **Vị trí sau khi gộp** (`play.cs` in dòng `map` đầu `/tmp/cbm/out.txt`: đối chiếu trước khi đọc số): 48 = L49, 49 = L51, 50 = L52, 51 = L53, 52 = L54, 53 = L55, 54 = L56, 55 = L58, 56 = L59, 57 = L61, 58 = L62, 59 = L63, 60 = L65, 61 = L66, 62 = L68, 63 = L69. Vị trí đích (xưởng, `thu-tu-48-60.md`, `thu-tu-61-70.md`): 48 L54, 49 L49, 50 L50, 51 L51 … 53 L53, 54 L48, 55 L58, 56 L56, 57 L57, 58 L59, 59 L55, 60 L60, 61–70 = L61–L70 (Lead 23:2x muốn L48 ở 47: Lead chốt khi viết `Order`). **Tạm thời vị trí 49 (đuôi 9, rất dễ) là L51 bản Thường**: hết khi chốt `Order`; không phát hành bản nào trước đó (TestFlight chỉ khi đủ L1–L100).
- **Bảng màn** (bậc, khối, TNT, `solW` của `lv/L<n>.js`, mù web KEEPHP=1 `tien-do.csv` moi / thuong / gioi, điều phải xem trên Unity):

  | File | Bậc | Khối | TNT | solW | Web mù | Xem trên Unity |
  |---|---|---|---|---|---|---|
  | L51 Lantern Street | Thường | 272 | 36 | 12+6 | 6/6 4/6 6/6 | skin Gemini `f362a71b` còn ăn (cùng kind `g7uLantern51`): một ảnh; nhóm `hold 0` tụt xuống rồi đứng |
  | L52 Corner Bakery | Thường | 181 | 28 | 4+12 | 12/12 5/12 11/12 | đợt 1 (4 quả) không thắng |
  | L53 Mill Lofts | Thường | 183 | 30 | 6+6 | 11/12 7/12 11/12 | lời giải sát ngưỡng (web 88 %) |
  | L54 Twin Banks | Thường | 111 | 30 | 8+8 | 6/6 3/6 6/6 | `hold 0` |
  | L55 Garden Flats | Rất dễ | 274 | 32 | 5 | 6/6 6/6 6/6 | rest: mù ≥ 27/30 |
  | L56 Opera Steps | Thường | 199 | 32 | 4+8 | 6/6 4/6 6/6 | nhóm tháp T trên đế S |
  | L58 Paper District | Thường | 345 | 32 | 8+6 | 3/6 6/6 6/6 | dây domino, nhóm nền |
  | L59 Red Cellar | Thường | 165 | 32 | 3+8 | 5/6 5/6 6/6 | hàng thùng đỏ nổ lan tới chân văn phòng |
  | L61 Morning Market | Thường | 328 | 34 | 20 | 6/6 2/6 5/6 | vai thường yếu trên web; kính vỡ |
  | L62 Ribbon House | Thường | 106 | 24 | 10 | 6/6 4/6 5/6 | lối rẻ: 4 + 4 quả vào 2 cột mảnh nhà B (khối 29, 30) web thắng 90 % |
  | L63 Quiet School | Thường | 157 | 24 | 10 | 5/6 4/6 6/6 | 11 khối treo (ảnh); OOPS nhà xanh trường học; mảnh vụn |
  | L65 Painter's Row | Thường | 378 | 36 | 10+16 | 6/6 4/6 6/6 | kính vỡ |
  | L66 Stair Hotel | Thường | 60 | 22 | 12 | 6/6 3/6 6/6 | đổ chậm: thời gian chờ cuối đợt |
  | L68 Archive Block | Thường | 198 | 26 | 8+8 | 6/6 3/6 5/6 | số tầng, cột bấm được; 6 chân trần (gate ok) |
  | L69 Harbour Lodgings | Rất dễ | 324 | 34 | 6 | 6/6 6/6 6/6 | rest: mù ≥ 27/30 |

- **Lượt build: thứ tự** (U-344 "làm cùng lượt màn, không tách lượt"): (A) compile + U-344, (B) đo 15 màn, (C) báo cáo. Trước hết `refresh_unity(force)` → Console 0 lỗi, **restart Play** (JSON màn được cache). Sao lưu save (`/tmp/cbm/save-b<lượt>.json`), `CityBlast.LivesConfig.On = false` cho phiên bench, trả save + bật lại mạng khi xong. BotBench chạy ở phiên Play KHÔNG có callback `play.cs`.
- **(A) U-344, kiểm:**
  1. `u344back.cs` (loader reflection, Home, không mở màn) → `/tmp/cbm/u344back.txt` `OK 8` (daily, chest, getmore, coins, streak 2, twice 2; dòng `skip twice` khi máy tải làm hai khung cách > 0,2 s thì không tính). Bench thêm một bàn phím MỚI (`InputSystem.AddDevice<Keyboard>`) và gửi Escape xuống + nhả trong cùng một lần cập nhật: đúng ca Android (lần đọc đầu trên thiết bị mới bỏ sót). Nó dùng BẢN SAO `InputSettings` (mọi input vào Game view, bỏ qua focus) và trả lại bản gốc: không đụng asset dự án.
  2. Tay trong Editor: Get More mở, bấm Esc một lần ở Game view → chỉ Get More đóng (hai đường Input System + Input Manager cùng thấy, chặn 0,3 s).
  3. `u344.cs` (Home, không mở màn), job mặc định `31-51 2 shadow` (42 lượt; máy rảnh ~15 phút, máy tải nặng (~4 khung/s trong màn, thế giới chạy ~1/7 giờ thật) tới ~100 s / lượt: đọc thời gian vài dòng đầu, chậm thì chia `31-41 2 shadow` / `42-51 2 shadow` hai lần gọi): mỗi dòng `full` (chờ cũ) và `early` (lúc luật mới giữ). Đạt: dòng `batch`: **p95 new ≤ 8 s (game) và CHANGED 0**. Ghi cả số real (máy tải). CHANGED > 0: đọc dòng đó (màn, kiểu đặt), làm `LoseSettled` chặt hơn (vd thêm điều kiện), chạy lại; KHÔNG nộp khi còn CHANGED. Rồi `32,45,49 2 on` (luật chạy thật: thẻ đến ở `early`, không lỗi Console). p95 > 8 s mà CHANGED 0: xem lượt nào chậm (thường do vẫn có khối trên mặt đất đang chạy, tức là toà còn đổ: đúng luật), báo số, không nới luật.
     **Bổ sung PREP 02/01 (`d5c8f62a` rồi dựng lại ở `4f779254` sau bản rà độc lập thứ hai; mô tả đủ ở khối chú thích trên `earlyLose` trong `Game.cs`):** luật giờ tính THEO TOÀ (bid). Một toà "lỏng" (coi như đổ hết trong cận trên của điểm) khi: một phần còn đứng / đổ nửa chưa nằm yên (điểm nhanh nhất > `LoseRestV` 0,05 m/s), hoặc phần sát ngưỡng (đổ nửa, nghiêng > 20°, lún > 1 m) còn thức; mảnh chạy > `LoseMoveV` 0,25 m/s (0,1 với phần sát ngưỡng) tới được một phần của nó (cỡ + 1,5 s × tốc độ + 0,5 m); trụ đế của nhóm chưa đổ nằm dưới đất mà còn thức hoặc có mảnh > 0,1 m/s tới được (vỡ nó là lật toà, `Sim.BaseRule`); ngân sách mảnh gần đầy mà có mảnh nhanh hơn nửa `impactMin` và toà có phần đã lún. Vùng một toà lỏng có thể đổ tới = hộp chân toà nở thêm chiều cao của nó: toà khác trong vùng cũng lỏng; nhà xanh hoặc thùng trong vùng thì DỪNG. Cận trên (toà lỏng coi như đổ, toà khác giữ như bây giờ) phải < target và cùng phía ngưỡng Play On 50 % / gói 70 % với điểm hiện tại. Nhà xanh (khi không có Lưới): không mảnh nào nhanh hơn 0,15 m/s; mảnh > 0,1 m/s không tới được (+1 m); đếm cả mảnh đang thức đã trôi > 0,6 m là hỏng; đếm thêm KHÔNG qua cổng U-185 (mảnh bị mảnh nhỏ đẩy): nếu cách đếm đó vượt mức cho phép thì phải chờ mọi thứ nằm yên. Thùng (prop): nằm yên, mảnh > 0,1 m/s không tới được. Mỗi dòng `u344.txt` có `why`: `held`, `ok` (đã yên, chưa đủ `LoseHold`), `none` (luật không chạy), hoặc lý do cuối: `timer`, `oops`, `hard7`, `keep moves`, `drum moves`, `falling`, `near keep`, `near drum`, `loose near keep`, `loose near drum`, `keep limit`, `keep latent`, `score`, `pct may cross`; rồi `| info bound … now … loose a/b movers … piers … awake` (số của lần kiểm cuối).
     - **Lô có nhà xanh / thùng (nửa OOPS của luật; lô 31–51 chỉ có L40 và L34/L43 thùng):** `15,17,19,20,25,26,27,30,56,59 3 shadow` (30 lượt; nhà xanh: vị trí 15 17 19 20 26 27 (=L28) 30 59 (=L63); thùng: 25, 27, 30, 56 (=L59); L33 / L35 là hard7, luật không chạy). Đạt: **CHANGED 0** (nhất là không lượt nào `held` rồi ra `OOPS`). Máy tải: chia hai lần gọi. Bản rà thứ hai nói 42 lượt là bằng chứng mỏng cho luật "không bao giờ": còn giờ thì chạy thêm `31-51 2 shadow` lần hai (seed giống, PhysX lệch theo phiên) và ghi tổng.
     - **p95 > 8 s mà CHANGED 0:** đếm `why` / `info` của các lượt LOSE chậm. `score` với `loose` lớn: toà chưa ngủ (thử `LoseRestV=0.08`); `pct may cross`: điểm sát 50 / 70 % (đúng luật, không nới); `falling` / `near …` / `keep …`: đúng luật, không nới. Núm trong job, KHÔNG cần compile: vd `31-51 2 shadow LoseRestV=0.08` (tên núm: `LoseAfter LoseHold LoseRestV LoseStillV LoseFallV LoseFallW LoseMoveV LoseKeepV LoseReachT LosePad LoseKeepPad LoseKeepCreep LoseEdgeDrop LoseEdgeTilt`; bench trả giá trị gốc khi xong, `LoseDefaults` cũng đặt lại mỗi lần Play). Chỉ đổi mặc định trong `Game.cs` khi lô có núm đó đạt **cả** p95 ≤ 8 s **và** CHANGED 0 trên `31-51` + lô nhà xanh; ghi số hai lô vào report.
  4. Hồi quy: `u323.cs` (hết TNT còn booster: luật mới không được chen vào khi còn booster dùng được) giữ `OK`; `u312.cs` (Back ở thẻ cảnh báo chuỗi) giữ `OK`.
  5. `uxtour.cs` (Edit mode, tự vào Play) → `DONE`; `01-home.jpg` là Home trống, `00-home-offer.jpg` là gói tự chào, `02-daily-gift.jpg` là quà ngày. Ảnh tự ghi vào `mac-shots/uxtour/`.
  6. Gemini / tester (TESTER.md, luật hệ thống, không đổi màn): máy ảo mở app nguội, Back lần đầu trên Chest, Need More Coins, Get More, Lose Your Streak, Daily Gift: 5/5 đóng ngay; L32 hết TNT không booster: Continue? ≤ 8 s sau nổ cuối. Lưu ý từ bản rà độc lập (chỉ máy thật / máy ảo kiểm được, bench không thử): nếu Android gửi phím Back đầu tiên trước khi Input System có thiết bị bàn phím, Input System bỏ sự kiện đó và chỉ đường Input Manager cũ (`Input.GetKeyDown(Escape)`, GameActivity) bắt được; nên tester thử Back lần đầu **ngay sau khi mở app nguội** (chưa chạm màn hình), ghi riêng kết quả lần này. Back lần hai trong 0,3 s bị bỏ (chủ ý, chống đóng hai thẻ).
- **(B) U-301, 15 màn, đo bằng `play.cs` (job gọi theo số file `L<n>`, tự tìm vị trí):**
  1. Đứng + khung: `size:1080x1920 L51:F:u301-51 L52:F L53:F L54:F L55:F L56:F L58:F L59:F L61:F L62:F L63:F:u301-63 L65:F L66:F L68:F:u301-68 L69:F size:1320x2868 L51:C L52:C L53:C L54:C L55:C L56:C L58:C L59:C L61:C L62:C L63:C L65:C L66:C L68:C L69:C`. Đạt: sau 10 s `stand bonds` = `b` lúc mở (không tụt), điểm ~0; khung x 0.05–0.95, y 0.10–0.90 ở cả hai cỡ.
  2. Lời giải 2/2: `L51:V12,6 L51:V12,6 L52:V4,12 L52:V4,12 L53:V6,6 L53:V6,6 L54:V8,8 L54:V8,8 L55:P L55:P L56:V4,8 L56:V4,8 L58:V8,6 L58:V8,6 L59:V3,8 L59:V3,8 L61:P L61:P L62:P L62:P L63:P L63:P L65:V10,16 L65:V10,16 L66:P L66:P L68:V8,8 L68:V8,8 L69:P L69:P` → mỗi dòng `WIN`.
  3. Luật đợt 1 (Thường: lời giải không thắng đợt 1 bằng ≤ 1/3 TNT): `L51:W12 L52:W4 L53:W6 L54:W8 L56:W4 L58:W8 L59:W3 L65:W10 L68:W8` → không dòng nào `WIN`. Chỉ ghi: `L61:W11 L62:W8 L63:W8 L66:W7`. Lối rẻ L62: `L62:H29x4+30x4` (4 + 4 quả trên mặt quay về camera của hai cột mảnh khu B) → `WIN` thì L62 trượt luật đợt 1 (8/24 TNT): REJECT riêng L62, báo xưởng.
  4. Mù: `u301blind.cs`, dòng `49-63 10 u301-b<lượt>` (noise 0, vị trí = bảng trên) → Thường ≥ 20/30, rất dễ (L55 vị trí 53, L69 vị trí 63) ≥ 27/30. Chỉ ghi: `49-63 6 u301-b<lượt>n1 1` (noise 1 để so với web). PhysX lệch theo phiên (27–30/30 cùng mức): màn sát ngưỡng chạy lại ở phiên Play mới trước khi kết luận.
  5. `m6phys.cs` `49:S 50:S 51:S 52:S 53:S 54:S 55:S 56:S 57:S 58:S 59:S 60:S 61:S 62:S 63:S` (toà nặng nhất; job theo VỊ TRÍ) → không SLIDE / WRONGSIDE.
  6. Ảnh: `u301-51` (skin L51), `u301-63` (khối treo), `u301-68` (cột) + ảnh giữa đợt (`-w1mid`) của L56, L58, L59, L66 (xem nhóm `hold 0`, domino, thùng đỏ, đổ chậm) → `mac-shots/u301/`.
  7. Màn trượt một cổng: `git revert --no-edit <sha>` commit của màn đó trong lượt (xem bảng commit), ghi số vào phiếu §9 / NEEDS_REVIEW; không tự dựng lại màn (xưởng sửa). Màn đạt hết: giữ; tester Gemini 10 lượt / màn quyết bậc (TESTER.md).
- **Bổ sung PREP 02/01 ~00:4x — U-340 phần `Game.cs` (`baa6298c`, Gemini nhờ trong QUEUE vì relay chặn Gemini sửa `Game.cs`):** xoá hẳn `CreateGroundBlastRing`, `MakeDashedRingMat`, `radiusRingMat`, trường `Charge.ringGo` và mọi chỗ gọi (dọn màn, bám TNT, ẩn TNT mồ côi, lúc nổ). Giữ `Fx.PlaceRing` (xung vàng / cam lúc đặt, không phải vòng trắng), tầm nổ, sát thương, chỗ dính. `u203.cs` thôi đọc `ringGo` (nếu không sẽ lỗi null). Gộp thử `ws-unity` + wt (`git merge-tree`, cây `53e122d9`): sạch, Roslyn 3 nền exit 0 (một cảnh báo CS0649 `Screens.ShopItemTile.subLabel` phía Gemini, không phải của Claude). **Còn lại cho Gemini:** nhánh `if (go.name == "TntBlastRing")` trong `Fx.cs` (`681f7b4d`) giờ không bao giờ khớp: Gemini xoá nó để đạt "grep `TntBlastRing` = 0" của U-340. Kiểm trong lượt build: L1, L2, L14, L20 đặt 1, 3 quả và hết TNT → 0 vòng trắng dưới đất (xung cam lúc đặt vẫn có); L2 đặt rồi gỡ TNT, chơi lại màn không lỗi; Console 0/0.
- **Báo Lead (chưa làm được ở PREP):** (a) `m6gate` chặn L76 (T 6 chân 13 %), L77 (A 4, 0 %), L79 (T 4, 0 %), L80 (T 4, 0 %) theo U-211 (cột trần trong cửa sổ 5 màn): xưởng phải thêm tường tầng trệt trước khi đưa vào; (b) L81–L100 (trừ 89, 91, 95, 98): `plan` trong JSON chỉ có đợt 1, nên `play.cs` không chạy được cả lời giải: cần công cụ xuất `solW` (đọc `game.html` của xưởng) trước khi đo trên Unity; (c) Khó / Siêu khó (L48, L50, L57, L60, L64, L67, L70, L74, L77) chưa đưa vào, theo thứ tự Lead (Thường / Nghỉ trước), luật noise 1, 6×3.

## 2027-01-02 01:2x BUILD (MERGED=34, PREP 01/01 23:06 + 02/01): U-344 (1)(3) nộp, (2) rút; U-340 Game.cs; F089; U-301 nộp 5 / gỡ 10 — YIELD 02:16
- Số đủ: `reports/build-20270102-u344-u301.md`. Handoff: `handoff.md`.
- **U-344(2) rút (`05389487`)**: `u344.cs 31-51 2 shadow` 42 lượt / 18 thua, CHANGED 0, p95 13.03 s = chờ cũ; lô nhà xanh 10 lượt CHANGED 0. Lượt chậm: `falling` (L38 r1, L39 r0), `timer` (L39 r1), `score` với mọi toà lỏng (L42 r1, L51 r0, L53 r0), `ok` dao động (L46 r0). **Làm lại ở PREP (một commit):** bản vá ròng `git diff befb41f2 6233f013 -- Game.cs Sim.cs` áp sạch lên HEAD, NHƯNG bỏ hunk dòng 40 (`ResetStatics`, dính U-340) và đặt reset vào một hàm `[RuntimeInitializeOnLoadMethod]` riêng cạnh `LoseDefaults` (bản đã bỏ hunk: `/tmp/cbm/u344n2.patch`, mất khi máy khởi động lại). Trước khi đổi luật: in chi tiết vật gây `falling` (y, v, w, R) và tốc độ điểm nhanh nhất của từng toà lỏng khi `LoseDiag`; thử núm `LoseRestV=0.08`, `LoseFallW=0.5` (không cần compile) trên `31-51 2 shadow` + lô nhà xanh; chỉ nộp khi p95 ≤ 8 s và CHANGED 0.
- **Vì sao tách U-340:** relay gỡ REJECT bằng `git apply -R` từng commit; `c5449cbf` (U-344) và `baa6298c` (U-340) cùng sửa dòng `ResetStatics` nên không việc nào gỡ riêng được. Kiểm gỡ riêng bằng **bash** (zsh không tách `$fs`): mỗi commit → `git diff --binary c^ c -- "${fs[@]}" | git apply -R --check --index`.
- **U-301:** 15 màn đo trên Unity: 5 đạt hết cổng. Trượt nhiều nhất ở luật đợt 1 (`W<k>`: 5 màn) và m6phys S (L58, L68): xưởng nên chạy `W<k>` với k = ⌊TNT/3⌋ và m6phys trên bản web/Unity trước khi giao. Bot mù Unity (noise 0) vẫn 29–30/30 ở mọi màn Thường trừ L63.
- Bench: `u344back.cs` sửa trả cài đặt Input System (`9f18bb85`); bench tạm U-340 / F089 ở `/tmp/cbm/u340chk.cs` (không vào repo).

## 2027-01-02 PREP (02/01 02:2x–04:xx): U-301 lô 17 màn L71–L99 (JSON xưởng, chưa đo Unity) + `solw.js` / `play.cs` Y; U-344(2) chưa xong trong PREP này (commit ở mục PREP 02/01 05:xx)
- **Đã chạy:** (B) ở lượt build 02/01 04:49–05:45 (MERGED=31): nộp 5 (L78 `417cde1f`, L81 `838e6af4`, L85 `2097f3ad`, L89 `d5577e58`, L91 `64277c41` = vị trí 53–57), gỡ 12 (mỗi màn một commit revert); số ở `reports/build-20270102-u301-L71-L99.md`. Lượt đó không ghi notes-claude.md. (C) U-328 L6 chưa chạy: vẫn dùng kế hoạch dưới.
- Gộp: tag `cg-good-20270102-010719-61157-5837` (`584822a3`), `wt-levels` (`46a1baa1`, rồi `468466d9` lấy bản L72 `a8a055b7`), rồi tag `cg-good-20270102-022114-61157-23569` (`93943149`, sau PASS `4a8a724a`: L53 bị REJECT). Không gộp thẳng ws-unity (lúc đầu PREP `4a8a724a` còn chờ chấm). `wt-levels` còn `9a3edc7d` L77 / `50c2d1f0` L84 (Khó, xưởng ghi "chưa đạt"): không gộp.
- Kiểm trong PREP (không Unity): Roslyn `/tmp/cb344c/build.sh` editor / iOS / Android exit 0 với Game.cs + Sim.cs mới, 0 cảnh báo ở hai tệp; langversion 6: 0 lỗi ở Game.cs / Sim.cs (lỗi C# 7 chỉ ở tệp khác, có sẵn). `play.cs` (mode Y) qua `benchchk.sh` C# 6 exit 0. `m6gate.py` trên cây thử ws-unity + 17 màn (`/tmp/cbp/m6a`): exit 0, "Chặn: không có" (L88: 11 khối "treo", xem ảnh).
- **Commit** (mỗi màn một commit: JSON + `.meta` GUID mới, KHÔNG dòng `Order`; JSON giống từng byte bản xưởng `/tmp/u301/L<n>/exp/`): công cụ `c9772e19` (`tools/levelgen/solw.js`, `play.cs` mode Y, `u301add.py --note`), `03a278ed` (`tools/bench/solw/`: kế hoạch Y 17 màn + `probes.js`); màn `2f51f519` L71, `1ef1bce2` L72, `f51b3fd1` L73, `e5a32d6c` L75, `417cde1f` L78, `838e6af4` L81, `9f823b9a` L82, `e3c7b555` L83, `2097f3ad` L85, `1bb5483f` L86, `1f3cf1fd` L88, `d5577e58` L89, `64277c41` L91, `1c932e81` L92, `d598780b` L93, `111ab077` L98, `acb623ba` L99; U-344(2): mục PREP 02/01 05:xx.
- **Không đưa vào:** L76, L79 (`m6gate` chặn: cột trần tầng trệt trong cửa sổ 5 màn, JSON xưởng chưa đổi từ 01/01 16:51); L95, L96 (xưởng "chưa đạt"); Khó / Siêu khó L48 L50 L57 L60 L64 L67 L70 L74 L77 L80 L84 L87 L90 L94 L97 L100 (Lead: Thường / Nghỉ trước); 11 màn xưởng đang sửa sau Unity trả (L52 L53 L54 L56 L58 L59 L62 L63 L65 L66 L68).
- **Vị trí sau khi gộp** (ws-unity 52 màn + 17; màn ngoài `Order` chơi sau 49 theo số file): 50 = L55, 51 = L61, 52 = L69, **53 = L71, 54 = L72, 55 = L73, 56 = L75, 57 = L78, 58 = L81, 59 = L82, 60 = L83, 61 = L85, 62 = L86, 63 = L88, 64 = L89, 65 = L91, 66 = L92, 67 = L93, 68 = L98, 69 = L99**. Đối chiếu dòng `map` đầu `/tmp/cbm/out.txt` trước khi đọc số (job `play.cs` theo số file nên không lệch; `u301blind` / `m6phys` / `u344` theo VỊ TRÍ). Đuôi 4 / 7 / 0 (Khó) và 9 (rất dễ) chưa khớp bậc: hết khi Lead viết `Order`; không phát hành trước đó.
- **Bảng màn** (bậc, khối, TNT, `solW`, mù web `tien-do.csv` moi / thuong / gioi, phép thử đợt 1 trên web bằng `solw.js`, điều phải xem trên Unity theo phiếu §6/§7):

  | File | Bậc | Khối | TNT | solW | Web mù | Web đợt 1 (≤ 1/3 TNT) | Xem trên Unity |
  |---|---|---|---|---|---|---|---|
  | L71 Tailor Street | Thường | 297 | 32 | 10+8 | 5/6 5/6 6/6 | w10 34.8 % | nhà hẹp 19 m: đứng 10 s; mái bậc ở góc thấp |
  | L72 Observatory Hall | Thường | 188 | 26 | 6+14 | 4/6 6/6 6/6 | w6 54.6, w8 55.4, **cheap8 90.2 % THẮNG**, cheap7a 84.4, cheap7b 84.2 | hành lang mảnh (như L40): đếm mối gãy lúc vào màn; đỉnh tháp nghiêng 5 cm trên web |
  | L73 Fuse Alley | Thường | 351 | 28 | 1+6+6 | 6/6 3/6 6/6 | w7 80.8 (sát), w9 46.2 | 15 thùng nổ nối đuôi: khung hình, hiệu ứng; **đợt 3 phải chọn lúc đợt bắt đầu (`Y~`)** |
  | L75 Student Yards | Thường | 369 | 32 | 10+8 | 6/6 4/6 6/6 | w10 42.1 | kính tầng trên: số mảnh, fps |
  | L78 Copper Quarter | Rất dễ | 313 | 32 | 5 | 6/6 6/6 6/6 | — | mối nối tự sinh (khe 2 cm) phải có: 707 mối; mái đồng không lơ lửng |
  | L81 Lamp Square | Thường | 131 | 32 | 9+9 | 4/6 4/6 5/6 | w9 24.5, w10 25.8 | dây chuyền nhà góc (`shatter 5`) mạnh hơn thì dễ: xem số mù |
  | L82 Terrace Ministry | Thường | 165 | 30 | 13+6+3 | 5/6 5/6 4/6 | w10 48.8 (one 18: 67.9) | W, N sát tháp 0.6 m: tháp ngã có bị đỡ lại |
  | L83 Long Gallery | Thường | 128 | 30 | 12+7 | 5/6 3/6 5/6 | w10 36.5 (one 15: 76.1) | C tựa A lâu hơn?; phiếu: lối 14 quả 93.6 % (> 1/3, chỉ ghi) |
  | L85 Weaver Blocks | Thường | 133 | 32 | 6+9 | 5/6 2/6 6/6 | w6 24.5, w10 34.8 | 2 quả không hạ cụm đá, 3 quả thì hạ |
  | L86 Clock Arcade | Thường | 111 | 26 | 10+3 | 4/6 5/6 6/6 | w8 51.3 (one 13: 73.0) | nhà vòm ngã qua phố 9.2 m đè nhà đối diện; đồng hồ không tách; phiếu: lối 13 quả 100 % (50 %, chỉ ghi) |
  | L88 Safe Harbour | Thường | 133 | 26 | 6+8 | 5/6 4/6 6/6 | w6 66.1, w8 67.1 (one 13: 76.0) | **bệnh viện (nhà xanh): lời giải 10 lượt, > 1/10 chạm là REJECT**; 11 khối treo (ảnh) |
  | L89 Riverside Flats | Rất dễ | 121 | 32 | 6 | 6/6 6/6 6/6 | — | chân nhà trượt thay vì ngã (chỉ nhìn); lớp nước không nhấp nháy |
  | L91 Confetti Row | Rất dễ | 273 | 26 | 5 | 6/6 6/6 6/6 | — | dãy 28 m một nhóm: nửa dãy ngã vẫn ổn |
  | L92 Split Tower | Thường | 308 | 26 | 6+3 | 6/6 3/6 6/6 | w6 76.0, w8 77.1, **cheapB12 88.8 % THẮNG**, cheapB01 66.1, cheapB02 76.0, cheapA44 76.9 | A phải tì vào B; mảnh tháp văng trúng cánh đế thì đợt 1 thắng |
  | L93 Court of Bricks | Thường | 262 | 28 | 4+6 | 5/6 3/6 5/6 | w4 21.1, w9 21.9 | trụ toà án 3 quả; phiếu: 7 quả 79.5–81.7 % |
  | L98 Old Town | Thường | 336 | 32 | 12 | 5/6 3/6 5/6 | w10 38.2 | 2321 mảnh trang trí: SetPass / fps ở 1320 px; gỗ trên đá đứng yên |
  | L99 The Overture | Thường | 242 | 28 | 6+6 | 4/6 5/6 6/6 | w6 71.8, w9 72.4 | lời giải đợt 2 dư 1.7 điểm; D giữ bản lề 5.5 s (`force`, `hold`) |

- **Web, `solw.js` (PREP này):** 17/17 trang khớp JSON (số khối, lệch vị trí 0.0000 m). Lời giải chọn lúc vào màn ("sol") và chọn lúc mỗi đợt bắt đầu ("sol~") cho cùng khối và cùng điểm ở 16 màn; **L73 khác ở đợt 3**: bản chọn lúc vào màn dừng 39.8 %, bản "sol~" 3.1 → 39.8 → 92.3 % WIN (khối đích của đợt 3 đã chết khi tới lượt). Vì vậy L73 đo bằng `Y~`, không dùng `V1,6,6`. Hai lối rẻ thắng ngay trên web (tất định, chạy lại vẫn vậy): **L72 cheap8** (A mặt x− trụ 1 ×4 rồi B mặt z− trụ 0 ×4, 8/26) 90.2 %; **L92 cheapB12** (B mặt x− trụ 1 và 2, 4 + 4, 8/26) 88.8 % (phiếu §5 đã ghi "tuỳ mảnh văng, phải thử lại trên Unity").
- **(B) U-301, đo trên Unity** (sau U-344(2); trước hết `refresh_unity(force)`, Console 0 lỗi, **restart Play** vì JSON màn được cache; sao lưu save, `LivesConfig.On = false` cho phiên bench, trả lại khi xong):
  0. `mkdir -p /tmp/cbm/solw && cp unity/tools/bench/solw/L*.txt /tmp/cbm/solw/` (kế hoạch mode Y; mất thì chạy lại `solw.js` theo đầu `tools/bench/solw/probes.js`).
  1. **Lối rẻ trước (rẻ nhất, quyết nhanh):** `L72:Ycheap8 L72:Ycheap7a L72:Ycheap7b L92:YcheapB12 L92:YcheapB01 L92:YcheapB02 L92:YcheapA44`. Dòng nào `WIN` → REJECT màn đó ngay (`git revert --no-edit 1ef1bce2` L72 / `1c932e81` L92), báo xưởng, bỏ các bước sau của màn đó.
  2. Đứng + khung: `size:1080x1920 L71:F L72:F L73:F L75:F L78:F L81:F L82:F L83:F L85:F L86:F L88:F:u301-88 L89:F L91:F L92:F L93:F L98:F L99:F size:1320x2868 L71:C L72:C L73:C L75:C L78:C L81:C L82:C L83:C L85:C L86:C L88:C L89:C L91:C L92:C L93:C L98:C L99:C`. Đạt: sau 10 s số mối = lúc mở (L78 phải là 707), điểm ~0; khung x 0.05–0.95, y 0.10–0.90 ở cả hai cỡ. L98: ghi SetPass / fps ở 1320.
  3. Luật đợt 1 (Thường: không thắng đợt 1 bằng ≤ 1/3 TNT): `L71:Yw10 L72:Yw6 L72:Yw8 L73:Yw7 L73:Yw9 L75:Yw10 L81:Yw9 L81:Yw10 L82:Yw10 L83:Yw10 L85:Yw6 L85:Yw10 L86:Yw8 L88:Yw6 L88:Yw8 L92:Yw6 L92:Yw8 L93:Yw4 L93:Yw9 L98:Yw10 L99:Yw6 L99:Yw9` → không dòng nào `WIN` (L73 `Yw7` web 80.8 %: sát, xem kỹ). Chỉ ghi (> 1/3 TNT, được phép): `L82:Yone L83:Yone L86:Yone L88:Yone`.
  4. Lời giải 2/2: `L71:V10,8 L71:V10,8 L72:V6,14 L72:V6,14 L73:Y~:u301-73 L73:Y~ L75:V10,8 L75:V10,8 L78:P L78:P L81:Y:u301-81 L81:Y L82:Y L82:Y L83:Y L83:Y L85:Y L85:Y L86:Y:u301-86 L86:Y L88:Y L88:Y L89:P L89:P L91:P L91:P L92:Y L92:Y L93:Y L93:Y L98:P L98:P L99:Y L99:Y` → mỗi dòng `WIN`. Ảnh giữa đợt: L73 dây thùng, L81 dây chuyền nhà góc, L86 đồng hồ khi tháp ngã.
  5. L88 bệnh viện: thêm 8 lượt `L88:Y` (đủ 10 cùng bước 4) → đếm lượt OOPS / nhà xanh bị chạm; > 1/10 → REJECT `1f3cf1fd` (xưởng dời bệnh viện 1 m ra góc).
  6. Mù: `u301blind.cs`, dòng `53,54,55,56,57,58,59,60,61,62,63,64,65,66,67,68,69 10 u301-b<lượt>` (noise 0) → Thường ≥ 20/30, rất dễ (57 = L78, 64 = L89, 65 = L91) ≥ 27/30; cột `wave-1 wins` của màn Thường: lượt thắng đợt 1 nào dùng ≤ 1/3 TNT là trượt luật đợt 1 (như L53 ở vòng chấm trước). Máy tải: chia hai dòng. Chỉ ghi: cùng danh sách vị trí với `6 u301-b<lượt>n1 1` (noise 1, để so với web).
  7. `m6phys.cs` `53:S 54:S 55:S 56:S 57:S 58:S 59:S 60:S 61:S 62:S 63:S 64:S 65:S 66:S 67:S 68:S 69:S` → không SLIDE / WRONGSIDE. Thêm `53:T … 69:T` (1 quả ở 1/3 trên; Gemini chấm L53 bằng số này): ghi `lowKeep` / `score`; score > 50 % ở màn Thường thì ghi là rủi ro trong report (Gemini có thể REJECT).
  8. Màn trượt một cổng: `git revert --no-edit <sha>` commit của màn đó (bảng commit trên), ghi số vào report + phiếu §9 cho xưởng; không tự dựng lại màn. Đạt hết: giữ; tester Gemini 10 lượt / màn quyết bậc (TESTER.md).
- **Báo Lead / xưởng:** (a) L72 và L92 có lối rẻ 8/26 TNT thắng đợt 1 trên web (số trên): nếu Unity cũng thắng thì xưởng phải chặn (L72 phiếu §6 đã dự "lối 7 quả có thể thắng lại"; L92 phiếu §6 "dời cánh đế ra trước thêm 1 m"); (b) L73: lời giải đợt 3 phải chọn lúc đợt bắt đầu (kế hoạch JSON chọn lúc vào màn thì hỏng), công cụ đo Unity đã có (`Y~`); (c) L76, L79 vẫn bị `m6gate` chặn (cột trần); (d) `Order` chưa chốt: 17 màn chơi ở 53–69 theo số file.
- **(C) U-328 L6, chỉ khi (A) + (B) xong mà còn giờ (QUEUE: mỗi lượt một màn, chỉ thêm TNT, không đổi toà):** L6 Leaning Bell 20 TNT, lời giải 4 quả (`L06.json` `plan`). (1) Trước: `play.cs` `L6:P` (cả lời giải một BLAST). WIN thì luật đợt 1 ("lời giải không thắng đợt 1 bằng ≤ 1/3 TNT") đã trượt từ trước (4/20) và thêm TNT càng hạ tỉ lệ: DỪNG, ghi số, báo Lead trong report (PREP 321 mục 4), không sửa L6. (2) Không WIN: `u328.cs` job `6 20,24,28,32,36` (thang như L7: mức đầu tiên ≥ 27/30 và mỗi vai ≥ 8/10; mức dưới trượt cách ≥ 4 thì chạy mức giữa; `/tmp/cbm/u328.txt` dòng `6 KEEP t<n>`). (3) Chốt: `L06.json` `stock.tnt` + `tntStart`, và `unity/tools/levelgen/levels.js` `U6` (`charges` / `tntStart`, ~dòng 222) kèm chú thích số đo như U7 / U8; đo lại bằng file ở phiên Play mới (`u301blind.cs` dòng `6 10 u328-L6-json`; PhysX lệch theo phiên, chọn mức có khoảng an toàn). Một commit `unity: [U-328] L6 …`. Tester: 3 lượt L6 (TESTER.md, sửa độ khó). L39 để lượt sau.

## 2027-01-02 PREP (02/01 05:xx–06:xx): U-344(2) thua sớm làm lại thành MỘT commit `08703933` — ĐÃ THAY bằng `890e327d` (mục PREP 06:xx–07:xx ngay dưới; kế hoạch kiểm dưới đây áp cho `890e327d`), chưa chạy trong Unity
- **Lúc vào:** wt còn bản U-344(2) làm dở của PREP trước (chưa commit; lượt build 04:49 đã ghi trong handoff) → không gộp gì lúc đầu. STATE: `commit_awaiting_verdict: 4ec52396` (lô L71–L99, Gemini đang chấm) → KHÔNG gộp ws-unity; chỉ gộp `last_good_tag` khi status sạch (mục Gộp dưới).
- **Commit `08703933`** (`Game.cs`, `Sim.cs`, `tools/bench/u344.cs`; nền `4f779254` đã rút ở build 01:2x + bản rà thứ ba PREP 03:xx + bản rà thứ tư PREP này). Đổi so với `4f779254` (chi tiết ở đầu `LoseSettled`, `Game.cs` ~dòng 1788–1864):
  1. Rà thứ ba: lọc rung (khối rung trong chồng có mối không ngủ: tốc độ trung bình từ 2 tư thế `LoseSnap` lưu 0.08–0.6 s trước, `LoseJitter` / `LoseJitterV`); phần sát ngưỡng chỉ tính là đổ trong cận trên (không còn làm cả toà "loose", trừ trụ đế: `LoseMargLoose 0`); vật đang rơi không chặn luật nữa mà thành mảnh chạy có tầm theo độ cao (`LoseFallH`); hard7 theo `Sim.Score` (`LoseHard7`). `Sim.cs` (chỉ thêm, không đổi vật lý): `Member.lsP0 lsP1 lsQ0 lsQ1 lsHP lsHQ crushMax` (mới; `lastHit` có sẵn từ `ImpactHit`), `Bond.uMax` (đỉnh tải mối giữa hai lần kiểm, ghi ở `CheckBonds`), `crushMax` ghi ở `CrushSensor`, `PendingTimers` / `NextTimerAt`.
  2. Rà thứ tư (PREP này): đỉnh tải mối / lực đè giữa hai lần kiểm (`LoseBondU 0.8`, `LoseCrushF 0.5`); trôi trong lúc giữ (`LoseDrift 0.02 m`, `LoseDriftDeg 0.5°`) và chiếu tốc độ trôi tới hết chờ cũ (`LoseOldWait` 13 s sau BLAST cuối) phải còn trong `LoseEdgeDrop` / `LoseEdgeTilt`; va chạm từ lần kiểm trước (`Member.lastHit > lsChkT`, `LoseHit 1`); mảnh trượt chậm gần nhà xanh / thùng (`LoseGuardV 0`: mọi mảnh chưa yên); ngân sách mảnh theo số khối có thể vỡ (phần còn đứng của toà loose + khối đang chạy + 1) và phần tựa lên mảnh có thể bị `FreeFragSlots` xoá (`OnFrag` → lý do `b`); cận dưới `lo` (phần có thể dựng lại, phần nằm sát vạch đất có thể bị đẩy qua: `DownMayRise`); dòng "còn đứng" và vòng sáng không đổi; vạch "So Close!" (PASS − 0.10); **cổng "toà còn đang đổ"**: khối hoặc mảnh trên vạch đất 1.5 m nhanh hơn `LoseShowV` 1 m/s → "falling" (QUEUE U-344: "không cắt lúc toà còn đang đổ"; Lead chọn nhìn thấy trước p95); thẻ sau Play On không còn vạch Play On (`LoseCard` theo `rescued`); `Lose()` lưu `loseEndCard` cho bench (bench không tự đoán thẻ nữa).
  3. `u344.cs`: núm mới qua tên `Lose*`; chế độ `rshadow` / `ron` (thẻ thua đầu tiên có Play On thì nhận miễn phí qua `Game.RescueAd`, đặt TNT mới bừa, BLAST; dòng gắn `[rescued]`).
- **Kiểm trong PREP (không Unity):** Roslyn `/tmp/cb344c/build.sh` editor / iOS / Android exit 0, 0 lỗi, 1 cảnh báo có sẵn (`Screens.cs(353)` CS0649, không phải tệp này); langversion 6: 0 lỗi ở `Game.cs` / `Sim.cs`; `benchchk.sh u344.cs` (C# 6) exit 0; gỡ riêng (`/tmp/cbp/sep/sep.sh`: merge-tree với ws-unity rồi `git apply -R --check` từng commit): `08703933` gỡ được một mình. Một bản rà độc lập chạy sau commit (kết quả ở mục dưới nếu có sửa).
- **Vị trí chơi (ws-unity, 57 màn):** 1–47 theo `Order` (27 = L28, 28 = L27, 34 = L35, 35 = L34, 37 = L38, 38 = L37), 48 = L49, 49 = L51, 50 = L55, 51 = L61, 52 = L69, 53 = L78, 54 = L81, 55 = L85, 56 = L89, 57 = L91. Nhà xanh: vị trí 15 17 19 20 26 27 30 33 34 40; thùng: 25 27 30 35 43; hard7: 31 33 34 (không khối nào cờ `hard7`: nhánh "thành viên cứng" chưa được bench thử). Đối chiếu dòng `map` đầu `/tmp/cbm/u344.txt` trước khi đọc số.
- **Kế hoạch lượt build (Unity MCP):**
  0. `refresh_unity(force)`, Console 0 lỗi 0 cảnh báo mới; vào Play, Home trên màn hình. Bench tự sao lưu / trả save, `LivesConfig.On`, cờ Game. Nạp bằng loader reflection (memory `bench-loader-reflection`).
  1. `u344.cs`, `/tmp/cbm/u344-jobs.txt` mỗi lần một dòng (máy tải thì chia đôi): `31-41 2 shadow`, `42-51 2 shadow` → **đạt: CHANGED 0 và p95 new ≤ 8 s (game)** gộp hai dòng (QUEUE: "L31–L51 p95 ≤ 8 s, không ván nào đổi kết quả"). Ghi đếm `why` của các lượt không giữ (falling / score / keep… / budget…).
  2. Nhà xanh + thùng: `15,17,19,20,25,26,27,30,33,34,35,40,43 3 shadow` → CHANGED 0 (OOPS sau khi luật giữ = CHANGED = hỏng).
  3. Đường Play On: `31-41 1 rshadow`, `42-51 1 rshadow` → các dòng `[rescued]` CHANGED 0; thẻ sau Play On không có nút Play On lần hai.
  4. Chạy thật: `32,45,49 2 on` → thẻ mở ≤ 8 s sau BLAST cuối; chụp một ảnh thẻ `Continue?` ở L32 lúc mở (xem không có toà nào còn đang đổ trong ảnh).
  5. p95 > 8 s: đọc `why`, thử núm từng cái một trên `31-51 1 shadow` kèm lô nhà xanh `15,17,19,20,25,26,27,30,33,34,35,40,43 1 shadow`: `LoseShowV=2`, `LoseRestV=0.08`, `LoseJitterV=0.8`, `LoseGuardV=0.1`, `LoseHit=0`, `LoseBondU=100,LoseCrushF=100`, `LoseAccel=0`, `LoseBudget=0` (hai núm cuối: bản rà thứ năm). Núm chỉ được nhận khi cả hai lô CHANGED 0; đổi mặc định trong `LoseDefaults` bằng một commit `unity: [U-344] (2) núm …` trên `890e327d` (REJECT U-344 gỡ cả hai, mới trước: `REJECT: <commit núm>` rồi `REJECT: 890e327d`). `LoseShowV` lên 2 thì chụp lại ảnh bước 4 (Lead: không cắt lúc toà đang đổ).
  6. Sau hai vòng núm vẫn p95 > 8 s hoặc CHANGED > 0: `git revert --no-edit 890e327d` (và commit núm nếu có; KHÔNG đụng `08703933` / `5758a557`: cặp đó tự triệt nhau), rút (2) lần nữa, ghi số + `why` vào report cho PREP sau.
  7. Hồi quy (cùng đường WaveEnd / Lose): `u323.cs` (hết TNT còn booster → thẻ không mở sớm) và `u312.cs` OK; `u344back.cs` không đụng (bỏ qua).
- **Chưa thử được bằng bench (ghi vào report):** lưới Safety Net (bench không dùng booster: mảnh nhà xanh dưới lưới tính là mảnh rơi); thành viên hard7 có cờ (không màn nào có); màn có `layer7` (L18, vị trí 18) nằm ngoài lô.

## 2027-01-02 PREP (02/01 06:xx–07:xx): U-344(2) = MỘT commit `890e327d` (thay `08703933`), U-350 (a) L15 `d1281c9e`, U-350 (b) L24 `b86311a5` — chưa chạy trong Unity
- **Lúc vào:** status sạch, STATE `commit_awaiting_verdict: 4ec52396` (lô L71–L99 chờ Gemini) → KHÔNG gộp ws-unity; gộp `last_good_tag` `cg-good-20270102-043758-61157-17339` (`d5ce08df`, chỉ art / mac-shots, không xung đột). `wt-levels`: không màn mới "đạt" (chỉ `ugate.js` / `simhost.js`, L77 / L84 "chưa đạt") → không gộp.
- **U-344(2) bản rà thứ năm → MỘT commit `890e327d`.** Bản rà độc lập (agent) sau `08703933` không thấy lỗi thẳng; sửa các điểm nó nêu (W1 `DownMayRise` / `LoUp` chỉ một phía + cận dưới `lo` theo `spawn.y − standDrop`; W2 phần sát ngưỡng có gia tốc `LoseAccel`; W3 tầm mảnh theo độ cao chỉ cho vòng nhà xanh / thùng (`MoverAt(..., high)`); W4 ngân sách `LoseBudget` (đếm trùng `lsCnt`, mọi khối trong tầm một khối chạy > 0.5 × impactMin) + `OnFrag` khối đã lún; W5 cổng "falling" theo điểm nhanh nhất; trôi khi giữ tính cả khối ngủ; nhà xanh tiềm ẩn gồm cả mảnh ≥ `keepFragMass`; `u344.cs`: chỉ cứu khi còn chỗ đặt TNT, `wCap`). Các sửa này đè đúng dòng của `08703933` → hai commit sẽ không gỡ riêng được, nên: `5758a557` = revert `08703933`, `890e327d` = toàn bộ U-344(2) mới (Game.cs, Sim.cs, u344.cs) trong một commit.
  - **REJECT U-344(2): chỉ ghi `REJECT: 890e327d`.** KHÔNG ghi `08703933` hay `5758a557` (cặp tự triệt; gỡ một mình cái nào cũng hỏng patch → cả lượt FAIL). Đã thử bằng `/tmp/cbp/sep/sep.sh` trên merge-tree với ws-unity: `890e327d`, `d1281c9e`, `b86311a5`, `e4cc2943` gỡ riêng được từng cái và theo mọi thứ tự ghép (`b86311a5`+`d1281c9e`, `d1281c9e`+`b86311a5`, cả ba, `b86311a5`+`890e327d`).
  - **Kiểm trong PREP:** Roslyn `/tmp/cb344c/build.sh` editor / iOS / Android exit 0 (1 cảnh báo có sẵn `Screens.cs(353)`); C# 6 (`build6.sh`): 0 lỗi ở `Game.cs` / `Sim.cs` (17 lỗi C# 7 có sẵn ở DailyGift7 / OfferTiming / Streak / UIKit, không phải tệp này); `benchchk.sh u344.cs` exit 0.
  - **Kế hoạch kiểm:** như mục PREP 05:xx ngay trên (đã sửa thành `890e327d`, thêm núm `LoseAccel=0` / `LoseBudget=0` vào danh sách A/B). Nhắc: chế độ `on` / `ron` luôn in CHANGED 0 (luật giữ là luật thật), chỉ `shadow` / `rshadow` thử kết quả.
- **U-350 (a) L15 Fire Hall `d1281c9e`** (phiếu `levels-gd/U15/1-GD-SPEC.md` §9): hàng trụ mặt z+ của trạm (3 trụ, cả hai góc) ốp đá + máu × 3 (`hpK`, 576 → 1728); trụ cửa xe x+ vẫn gạch 3 TNT. `L15.json` chỉ đổi 3 trụ i4 / i6 / i10 (máu, +3 decor mỗi trụ). Web: check.js exit 0, m6gate không chặn. Biến thể: `L15b` (trường z 8 → 10), `L15c` (T shove 6 + shoveAll), đường lui `L15o` (= `L15.json` cũ từng byte).
- **U-350 (b) L24 Civic Steps `b86311a5`** (phiếu `levels-gd/U24/1-GD-SPEC.md` §9): cột tầng trệt C 1.4 → 2.2 m, `pierTnt` 3 → 8 (máu 1871); mọi cột có tường cưỡi lên (ba mặt tường + hai góc x−) × 3 (`wallK`, 5614); mối chân C × 4 (`jointK`, như L48j; chân nền–cột ×9.9 gồm cả diện tích). Chỉ hai cột trần giữa mặt x− (i2, i3) là cặp bài học. Tính tay theo `Sim.Boom` + chồng U-203: 8 TNT chia cách nào cũng không gãy cả hai (tốt nhất chồng 6 trong khe 1.7 m + 2 ≈ 1766 < 1871), 9 thì gãy (6 + 3 ≈ 1995). Lời giải 7 + 7 = 14/24 (Unity: 7 một chỗ = chồng 6, thừa 1). Web: check.js exit 0 (đứng yên 0 gãy, trôi 0.011, bãi 17.3 / 19, plan 98.6 %), m6gate không chặn (`lệch 0.75 ⚠` có sẵn: O1 / O2 cùng phía x−). Biến thể: `L24b` (`pierTnt` 9.5), `L24c` (tường × 2), đường lui `L24o` (= `L24.json` cũ từng byte). Điểm: C sập + O1 còn O2 đứng 83 %, C + O1 84.9 %, cả ba 100 % (C là 86 % khối lượng: thua ở bản này gần như luôn là thua xa, đã ghi "còn hở" trong phiếu).
- **Kế hoạch lượt build cho U-350 (Unity MCP, sau hoặc xen với U-344(2)):**
  0. `refresh_unity(force)` + DỪNG rồi vào lại Play (JSON màn được cache lúc mở app, memory `unity-level-json-cached`). Console 0 lỗi mới.
  1. Mỗi màn (vị trí 15 = L15, 24 = L24): đứng yên 10 s (0 link mất); khung Plan 1080×1920 và 1320×2868: mọi toà + nhà xanh trong x 0.05–0.95, y 0.10–0.90, ghi số; ảnh trước / sau (trước: `mac-shots/rd-20261221/03-L24-hard-plan.png` + `u43-L24-L25/L24-after-rear.png`, ảnh L15 cũ trong `mac-shots`; sau: Plan + mặt sau q2 mới, L24 thấy rõ cột béo) → `mac-shots/u350/`.
  2. `play.cs` `L15:P` và `L24:P` (lời giải) → thắng; ghi %, TNT, đợt (L15 web thắng đợt 1 bằng 4/24: báo số Unity, không phải lỗi mới).
  3. `m6phys.cs` `24:S`, `24:T` (toà sửa kết cấu: cột béo + jointK; S `SLIDE` / `WRONGSIDE` = FAIL; so dòng `ref` cũ nếu có). L15 chỉ đổi máu 3 trụ: S không cần, T ghi số.
  4. Bot mù: `u301blind.cs` dòng job `15,24 10 u350` (3 vai × 10). Đọc: L15 `moi` có OOPS không (cổng Lead: 7–9/10, người mới ≥ 2/4); L24 tổng (cổng Lead 3–5/10 theo lượt mù Gemini; bot là số tham khảo) và **dòng thắng đợt 1 với ≤ 8 TNT phải = 0** (xem `TNTDungTB` / từng lượt trong `bots-*.csv`). Thêm cho L24 một ván tay: chồng 6 vào khe giữa hai cột giữa sau lưng (chạm sảnh tối) + 2 → KHÔNG được đổ; + 3 nữa → đổ (kiểm số tính tay). Và 6 + 6 vào tường mặt trước z+ (hai cột cạnh nhau) → không đổ.
  5. Quyết định theo phiếu (mỗi màn tối đa 3 biến thể): L15 còn OOPS do mảnh lăn → `L15b`; do tháp vặn → `L15c`. L24 bot > 5/10 hoặc có thắng đợt 1 ≤ 8 → `L24b`; < 3/10 → `L24c`. Xuất biến thể: `VARIANT=<tên> node unity/tools/levelgen/build.js /tmp/game.html /tmp/u350/<tên>.html <slot>` rồi `EXPORT_OUT=<thư mục> NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib node unity/tools/export-levels.js /tmp/u350/<tên>.html <slot>` (bản dựng web `/tmp/game.html` cần có; ở ws-unity dùng đúng đường dẫn thư mục đó), chép JSON đè `Resources/Levels/Lxx.json` trong MỘT commit mới `unity: [U-350] …` + sửa slot trong `levels.js` cùng commit. Quá 3 biến thể vẫn trượt: `git revert --no-edit d1281c9e` (L15) / `b86311a5` (L24), báo số.
  6. Tester 3 lượt mỗi màn theo TESTER (sửa kết cấu: 3 lượt, vai moi / thuong / gioi); lượt mù 10 lần là việc của Gemini ở lượt chấm.
  7. REJECT riêng từng màn được: `REJECT: d1281c9e` (L15) / `REJECT: b86311a5` (L24), không đụng nhau.
- **Việc ready còn lại cho PREP sau:** U-328 L6 (kế hoạch (C) ở mục PREP 02:2x), U-348 Wrecking Ball tháp bê tông, U-343 (sau L100), U-258 bước 2 (cùng lúc chốt Order), U-301 màn xưởng mới khi "đạt".

## 2027-01-02 07:25 BUILD (MERGED=8, PREP 02/01 05:xx–07:xx): U-344(2) rút lần hai, U-350 (a) L15 nộp / (b) L24 rút, U-328 L6 nộp — YIELD 08:15
- Số đủ: `reports/build-20270102-u344-u350-u328.md`. Handoff: `handoff.md`.
- **U-344(2) rút (`82ad1655` gỡ `890e327d`)**: CHANGED 0 nhưng giữ 0 lượt (`31-41 2 shadow` 22 lượt / 8 thua, p95 13.03 s; núm nới hết 8 lượt / 5 thua, p95 12.55 s). `Game.cs` / `Sim.cs` / `u344.cs` = cg-good. **Không làm lại ở PREP khi Lead chưa chọn hướng** (NEEDS_REVIEW 08:2x: (a) bỏ 3 s U-186 khi không gì còn rơi nhanh, (b) đo theo thời gian thật trên máy ảo, (c) đóng (2)).
- **U-350 (a) L15 `d1281c9e`**: A 19/30 bot mù (moi 9, thuong 3, gioi 7); b (trường lùi) 15/30, c (shove) 16/30, cũ 16/30. Đã đủ 3 bản: nếu Gemini chấm trượt thì KHÔNG thử bản thứ tư, giữ bản cũ và báo Lead (QUEUE U-350). Chỗ yếu: thuong chồng 3–4 ở chân nhìn thấy, tháp đổ vào trường. Phiếu U15 không sửa trong lượt này (để `d1281c9e` gỡ riêng được).
- **U-350 (b) L24 rút (`0cc5f505` gỡ `b86311a5`)**: A / d / e đều 0/30; định nghĩa d / e = A + `parts C.wallK` 1.5 / 1.25 (bản `levels.js` có d / e ở `/tmp/u350/levels-with-L24de.js`, mất khi máy khởi động lại). Chờ Lead.
- **U-328 L6 `3faff1f4`**: 24 TNT, 29/30 ở hai phiên Play. Lượt U-328 kế: **L39** (26 TNT, lời giải 3 quả): thang `u328.cs` như L6, đo lại bằng file ở phiên Play mới; báo Lead trước nếu `39:P` thắng đợt 1.
- Cách bench: save sao lưu `/tmp/cbm/u350-save-backup.txt`, `LivesConfig.On = false`, trả save bằng `Save.D = FromJson` + `Save.Write()`; dừng `u344.cs` giữa chừng bằng file `/tmp/cbm/u344-stop.txt` (bench tự trả save). Gỡ riêng kiểm bằng `/tmp/cbsep/sep2.sh` (index tạm, `git apply -R --check --cached`, chạy bằng bash). Xuất JSON bằng Playwright khi máy tải cao (load ~49) có thể TimeoutError: chạy lại là được.

## 2027-01-02 PREP (02/01 08:2x–09:xx): U-352 L1 chạm đầu ngón `665bc16e` (MỘT commit, thay `5ea5ef9c`) + bench `u352.cs`; `tools/prepcc.sh`; U-301 L65 lần hai `883c893c`; U-347 L30 `55af4299` + L28 `a0b67a75`; U-328 L39 (chỉ kế hoạch) — chưa chạy trong Unity
- **Lúc vào / gộp:** status sạch; STATE `commit_awaiting_verdict: ae4dac38` → không gộp ws-unity; gộp tag `cg-good-20270102-071129-61157-27865` (`32a2336a`). Gỡ trong wt hai commit mà lượt build 07:25 đã rút, để lượt gộp sau không kéo lại (kể cả khi ae4dac38 FAIL và ws-unity quay về cg-pre): `cfb3a31d` (trùng từng byte `0cc5f505`, gỡ `b86311a5` L24 A) và `16491a69` (trùng `82ad1655`, gỡ `890e327d` U-344(2)). Gộp `wt-levels` (`40ff0ad3`: chỉ levelgen + phiếu; L52 L53 L54 L56 L58 L59 L62 L63 L66 L68 "not accepted", L65 sửa sau Unity). Sau đó STATE PASS ae4dac38 (REJECT `d1281c9e` L15, giữ `3faff1f4` L6) → gộp tag `cg-good-20270102-082144-61157-6971` (`a33dbe36`). KHÔNG gộp `wt-kts` (nhánh xưởng của Lead, xung đột `blind.js` / `levels.js`): U-347 chỉ chép JSON.
- **Kiểm trong PREP (không Unity): `unity/tools/prepcc.sh`** (mới, `55c26d94` + `575613a8` + `03fba23d`): Roslyn của app editor + DLL UnityEngine / UnityEditor; UGUI và Input System dựng từ gói có sẵn của editor vào `/tmp/prepcc/<ver>` (lần đầu ~95 s, sau đó dùng lại). Biên dịch `Assets/Scripts` bản player, `UNITY_IOS`, `UNITY_ANDROID`, `UNITY_EDITOR`; script Editor (trừ McpWatchdog); thân bench bọc trong một hàm như execute_code, soát ở **C# 6** (`03fba23d`, sau bản rà: C# 9 đã để lọt CS0136 ở bench cũ; Assets vẫn C# 9 vì tệp cũ có C# 7). `PREPCC_SA=<thư mục ScriptAssemblies>` thì thêm nhánh `UNITY_PURCHASING` (DLL IAP ngoài worktree nên không mặc định). Cách gọi: `[PREPCC_SA=…] unity/tools/prepcc.sh [--wt <root>] [bench.cs …]`, exit 1 khi có lỗi. Kết quả PREP này: 0 lỗi ở mọi bản; bench C# 6: `u352.cs` (mới), `u292.cs`, `play.cs`, `u301blind.cs`, `u328.cs`, `m6phys.cs` 0 lỗi, `u352.cs` của `5ea5ef9c` báo CS0136 (đúng: bản rà thấy); cảnh báo có sẵn (không phải của commit này): `Screens.cs(353)` CS0649, `LevelEditorPlay.cs(19)` CS0169, CS0618 trong `u292.cs`. C# 6 (`-langversion:6`) các dòng đổi trong `Game.cs`: 0 lỗi. Không thay compile thật trong Unity.
- **U-352 (`665bc16e`: `Game.cs` + `tools/bench/u352.cs`)** — QUEUE "ready, ưu tiên" (tester vòng 1 bản 110). Bản đầu `5ea5ef9c`; bản rà độc lập (agent, chỉ đọc) không thấy lỗi chắc ở `Game.cs`, nêu 4 điểm đã sửa: (1) `u352.cs` không qua C# 6 (tham số lambda `k` trùng biến `k`: CS0136); (2) phép chạm đúp `tnt1` qua được mà không thử gì khi máy < ~3 khung/s (hai cú chạm không kiểm khoảng cách); (3) "TNT 2 trên phần của vòng" chỉ so với `lessonRingM`, là chính phần mà sửa đặt vào; (4) có từ trước, hiếm: ở bước 0 hai ngón nhấc cùng một khung trong vòng đầu → cú thứ hai là chạm đúp TNT 1 → nổ với 1 TNT. Vì bench và `Game.cs` cùng nằm trong `5ea5ef9c`, sửa riêng thì không gỡ riêng được: `5263fa74` gỡ `5ea5ef9c` rồi `665bc16e` là toàn bộ U-352 (như U-344(2) `5758a557` / `890e327d`). Bản rà ghi thêm (đúng U-286, không đổi): chạm đúp nhanh vào tay ở "One more TNT!" nay đặt TNT 2 rồi nổ luôn (như chạm đúp đúng phần của vòng trước giờ); trước bản sửa, hai cú chạm đầu ngón không làm gì.
  - **Nguyên nhân:** ở bước 1 "One more TNT!" của L1, đầu ngón tay lệch tâm vòng ~13 pt (Tutor: gốc tay ở vòng + (−10, −14) pt; `ic-hand.png` 384 px: đệm ngón ~5 pt, đỉnh ~7.5 pt trên gốc) và hai cột plan đứng cạnh nhau trên màn, nên chạm đầu ngón trúng cột tháp đang mang TNT 1 → `onCharge` → luật U-77b (`lesson1 && onCharge` → `return`) nuốt cú chạm, không tiếng.
  - **Sửa:** `LessonRingTap` (trong `Tap`, ngay sau chặn bước 0): khi L1 đang xin TNT (bước 0 chưa có quả, bước 1 có đúng 1 quả chưa nổ), cú chạm ở bất cứ đâu trong vòng tay (`Tutor.Inside`: (40 + 16) × UI.Scale) đặt TNT vào chỗ của vòng: `Aim` tại tâm vòng; trúng đúng phần của vòng thì đặt ở đó, không (phần khác vẽ đè) thì đặt trên phần của vòng, ở mặt quay về camera trên đường đó (`Collider.Raycast`; không trúng thì tại điểm vòng, pháp tuyến −forward). Chạm gần một TNT chưa nổ hơn tâm vòng → trả về false (Tap xử lý như cũ: là chạm TNT). `lessonRingM` / `lessonRingL` đặt lúc vào Plan (bước 0) và lúc sang bước 1, xoá khi sang bước 3 và khi vào màn. Luật U-77b ở bước 1 nay có `DullTap` (tiếng chạm hụt) thay vì im. Không nổ sớm: `dbl` tắt ở bước 1 (U-292(1)) và nay cả bước 0 (`lessonStep <= 1`, điểm rà (4)); tay và vòng như đã duyệt.
  - **Kế hoạch kiểm lượt build:**
    1. `refresh_unity(force)` → Console 0 lỗi, 0 cảnh báo mới.
    2. Play, Home. `u352.cs` qua loader reflection (`ExecuteCode.CompileAndExecute` đọc `File.ReadAllText(<repo>/unity/tools/bench/u352.cs)`, memory bench-loader-reflection) → chờ `DONE` trong `/tmp/cbm/u352.txt`, cần `OK n`. Job mặc định: `tip:1080x1920`, `tip:1080x2400`, `tip:1320x2868`, `tip:1320x2868:top`, `tip:1080x2400:pivot`, `tnt1`, `edge:0` … `edge:7` (file job `/tmp/cbm/u352-jobs.txt` để chạy lẻ). Dòng "step 1 … lands on" ghi phần `Aim` trúng ở đầu ngón (bản cũ: cột tháp mang TNT 1) để xác nhận nguyên nhân. Phép kiểm TNT 2 (độc lập với `lessonRingM`): trên toà của plan post 1, không phải phần mang TNT 1, cách tâm vòng (tutor vẽ) < 24 pt; TNT 1: trên plan post 0, < 24 pt. `tnt1`: chạm đúp xếp 4 khung liền, dòng "the two taps … are a double tap" phải `ok` (khoảng cách < 0.6 s theo `Game.lastTapT`); máy tải quá (FAIL dòng này, "gap …") thì chạy lại `tnt1` lúc máy rảnh (`/tmp/cbm/u352-jobs.txt` = `tnt1`), không tính là lỗi code. `FAIL`: đọc dòng đó, sửa, chạy lại. Chép 3 ảnh (`/tmp/cbm/u352-<k>-<n>.png`: 1080×1920 bước 1 trước / sau chạm, 1320×2868) vào `mac-shots/u352/`.
    3. Hồi quy: `u292.cs` → `DONE`, không FAIL (L1: vòng 2 cách TNT 1 ≥ 60 pt, chạm đúp TNT 1 ở bước 1 không nổ, thắng; L2, L3 như cũ).
    4. Tay (chuột ở Game view = chạm thật): save mới (xoá `t2l1`), L1 ở 1080×1920, 1080×2400, 1320×2868: bước 1 bấm đúng đầu ngón → TNT 2 hiện ở vòng, sang "Tap BLAST!"; bấm đúp TNT 1 ở bước 1 → không nổ, có tiếng chạm hụt; BLAST → thắng.
    5. Tester (TESTER.md, UI / logic: thử chức năng + một màn tới thẻ kết quả): L1 mở mới 3 lần ở 1320×2868 và 1 lần ở 1080×1920, chạm đầu ngón ở bước 1 → 4/4 đặt được; L1–5 khác không chạy lại.
    6. REJECT: **chỉ ghi `REJECT: 665bc16e`** (gỡ riêng được). KHÔNG ghi `5ea5ef9c` hay `5263fa74` (cặp tự triệt, gỡ một cái là hỏng patch → cả lượt FAIL).
- **U-301 L65 Painter's Row lần hai (`883c893c`: JSON + `.meta` GUID cũ `fc2a2d53`; `0ad14c34`: kế hoạch Y `tools/bench/solw/L65.txt`)** — bản xưởng `1aab2873` sau khi Unity trả (W10 thắng 90.2 %): mỗi nhà 3 quả (hàng trước `pierTnt` 1.5 → 2.9, cột 0.85 → 1.2 m; hàng sau 3.6 → 3.2), ngõ 2.0 → 2.6 m. 378 khối, 647 mối, 36 TNT, lời giải plan 15 + 12. Vị trí 52 (đuôi 2 = Thường, khớp). JSON giống từng byte `run/plan-3010/levels/json/L65.json` = bản trạm đo. `m6gate` exit 0 (không cột trần, 0 rời / treo, lệch 0.43).
  - **Trạm Unity headless 08:28** (`do-unity/0102-082804-b`, `--nhanh`, ĐẠT): lời giải 3/3 (99.5, 87.6, 99.6; một lượt thắng ngay đợt 1 bằng 15 quả > 12: được phép), lối ≤ 12/36: Yauto1 64.8 / 49.7, Yauto2 48.1 / 42.7, Yw12 41.1; quét 16 lối: 2 lối thắng trong quét (99.7 / 90.4) nhưng Game chơi lại (= auto1 / auto2) thua; m6phys S OK(tipped) ×2, T 4.1. Web: mù 13/18. **Chưa có bot Unity.** Phiếu U65 chưa ghi số bản mới (việc xưởng).
  - **Kế hoạch đo** (trước hết `refresh_unity(force)`, Console 0, **vào lại Play** vì JSON màn được cache; sao lưu save, `LivesConfig.On = false` cho bench, trả lại khi xong):
    0. `mkdir -p /tmp/cbm/solw && cp unity/tools/bench/solw/L*.txt /tmp/cbm/solw/`. Đối chiếu dòng `map` đầu `/tmp/cbm/out.txt`: 50 = L55, 51 = L61, **52 = L65**, 53 = L69, 54 = L78, 55 = L81, 56 = L85, 57 = L89, 58 = L91.
    1. Lối rẻ trước: `play.cs` `L65:Yauto1 L65:Yauto1 L65:Yauto1 L65:Yauto2 L65:Yauto2 L65:Yauto2 L65:Yauto3 L65:Yw12` → không dòng nào `WIN`; dòng 75–85 % chạy thêm 3 lượt. Có `WIN` → `git revert --no-edit 883c893c`, báo xưởng, bỏ các bước sau.
    2. Đứng + khung: `size:1080x1920 L65:F:u301-65 size:1320x2868 L65:C` → sau 10 s 647 mối, điểm ~0; khung x 0.05–0.95, y 0.10–0.90 (trạm 1885×4096: x 0.100–0.925, y 0.271–0.766).
    3. Lời giải 3/3: `L65:Y L65:Y:u301-65s L65:Y` → 3 dòng `WIN` (ảnh giữa đợt 2: hàng sau ngả vào ngõ).
    4. `m6phys.cs` `52:S 52:T 52:T 52:T` → không SLIDE / WRONGSIDE; T xấu nhất ≤ 50 (30–50 ghi "để ý").
    5. Bot mù `u301blind.cs`: `52 6 u301-L65n1 1` (noise 1, 6 × 3: Thường ≥ 12/18, skill cb-level-factory §3) rồi `52 10 u301-L65` (noise 0, 10 × 3: ≥ 20/30; cột `wave-1 wins` với ≤ 12 TNT phải 0). 378 khối (nặng nhất lô): ghi fps lúc đổ ở 1320×2868.
    6. Trượt một cổng → `git revert --no-edit 883c893c` (`0ad14c34` là công cụ, giữ được), ghi số vào report cho xưởng; không tự dựng lại màn. Đạt: tester Gemini 10 lượt / 3 vai.
- **U-347 (Khai 01/01 23:1x, xưởng `wt-kts`, web xong 02/01 00:30): L30 `55af4299`, L28 `a0b67a75`** (tối đa 2 màn một lượt, thứ tự L30, L28, L26, L45; L26 / L45 lượt sau): chép `run/plan-3010/levels/json/kts/L<n>.json` đè bản trong game (.meta giữ). JSON trong game của cả 4 màn không đổi từ điểm tách `wt-kts` (`221692ce`) nên không mất sửa nào. `levels.js` của bản mới ở `wt-kts` (Lead gộp).
  - L30 Lift Bridge (Siêu khó, vị trí 30): Y → E1 nhà tời (9.4, −8.0), P → E2 nhà điều khiển (−4.0, 14.7), bỏ 4 khối `g7uShin` (và vật liệu), thêm nền sân U; lời giải 14 quả đổi chỗ; T1, T2, S, Q, thùng đỏ, 32 TNT, ftip giữ. **Da:** `CityBackdrop.cs` ~5511 / ~5544 chỉ có nhánh `bid == "Y"` / `"P"` của bản cũ → E1 / E2 ra da mặc định: QUEUE giao Gemini ("L30 da cho E1, E2, sân U và mảnh vỡ"), không phải lỗi commit này. Bench gọi `Y` / `P` của L30 (vd `m6phys 30:S:P`) → đổi sang `E1` / `E2`.
  - L28 Tank Farm (Khó, vị trí 27): WT (−4.5, 15) → (8, −11), T2 x 8.5 → 8.0, nền U; mất bẫy "WT đổ đè nhà xanh". Web: bot 11/18 → 13/18 (thuong 1 → 5).
  - **Kế hoạch đo (QUEUE: "đo bản cũ và mới cùng cách trên Unity"):**
    1. Bản cũ, tạm (không commit): `git show cg-good-20270102-082144-61157-6971:unity/CityBlastU/Assets/Resources/Levels/L30.json > unity/CityBlastU/Assets/Resources/Levels/L30.json`, cùng cách cho `L28.json`; `refresh_unity(force)`, thoát rồi vào lại Play. Đo: `play.cs` `L30:P L30:P L28:P L28:P` + ảnh Plan 1320 bản cũ; `u301blind.cs` `30,27 6 u347-old-n1 1`.
    2. Trả bản mới: `git show HEAD:<đường dẫn> > <đường dẫn>` cả hai, `git status` phải sạch; refresh, vào lại Play. Cùng job: `play.cs` `L30:P L30:P L30:P L28:P L28:P L28:P` (lời giải 3/3), `size:1080x1920 L30:F:u347-30 L28:F:u347-28 size:1320x2868 L30:C L28:C` (đứng 10 s, khung); `u301blind.cs` `30,27 6 u347-new-n1 1`; `m6phys.cs` `30:S 27:S 30:T 27:T`.
    3. Cổng: **L28 mới dễ hơn cũ quá 3/18 → `git revert --no-edit a0b67a75`**, trả xưởng. L30: bot không lùi (Siêu khó 5–9/18), nhà xanh không bị đè nhiều hơn, T1 ngả +x có đè E1 như từng đè Y. L28: hai thùng đỏ cạnh WT nổ không kéo T1 / P đổ sớm (ảnh giữa đợt).
    4. Ảnh trước / sau (QUEUE) → `mac-shots/u347/`.
    5. **Không kịp trong lượt → `git revert --no-edit a0b67a75` rồi `55af4299` trước khi yield** (không để màn chưa đo sang lượt chấm). Tester: 3 lượt mỗi màn (TESTER: đổi kết cấu / bố cục).
- **U-328 L39 Block Party (chỉ kế hoạch; không commit trong PREP):** 26 TNT, bậc R (rất dễ, vị trí 39), 414 khối; lời giải 3 quả (A1, B1, C1 mặt x+, domino), web 92.8 % ngay đợt 1. Bot mù Unity 01/01 16:35 (`u318-t9`): moi 10/10 (TB 11.2 TNT), thuong 2/10 (hết TNT, TB 66.7 %), gioi 7/10 → 19/30.
  1. `play.cs` `L39:P L39:P` → ghi. Dự thắng đợt 1 (3/26 < 1/3): L39 bậc R nên luật lối rẻ đợt 1 không áp (skill cb-level-factory §3: chỉ Thường / Khó / Siêu khó); ghi vào report cho Lead (lượt 07:25 dặn báo), không dừng.
  2. `u328.cs` job `39 30,34,38,42` (`/tmp/cbm/u328-jobs.txt`) → dòng `39 KEEP t<n>` (mức đầu ≥ 27/30 và mỗi vai ≥ 8/10; mức dưới trượt cách ≥ 4 thì chạy mức giữa). Mỗi mức 30 ván (~20–40 phút ở máy tải).
  3. Chốt: `L39.json` `stock.tnt` + `tntStart`; `levels.js` `U39` `charges: { tnt: n }, tntStart: n` (~dòng 1169) kèm chú thích số đo như `U6` (~dòng 234). Đo lại bằng file ở phiên Play mới: `u301blind.cs` `39 10 u328-L39-json` → ≥ 27/30, mỗi vai ≥ 8/10. Một commit `unity: [U-328] L39 …`. Tester: 3 lượt L39 (sửa độ khó).
- **Thứ tự lượt build** (máy tải ~4 khung/s trong màn: giờ có thể gấp 2–3): (1) compile + U-352 (~20 phút); (2) L65 (~45 phút); (3) U-328 L39 (~1–2 giờ); (4) U-347 L30 + L28 (~1,5 giờ). Không kịp phần nào thì gỡ commit của phần đó trước khi yield (L65 `883c893c`; L30 `55af4299`, L28 `a0b67a75`); U-352 và công cụ giữ.
- **REJECT gỡ riêng được** (thử trên cây `git merge-tree --write-tree ws-unity HEAD` bằng `/tmp/cbsep/sep3.sh`, bash, index tạm): `665bc16e`, `883c893c`, `0ad14c34`, `55af4299`, `a0b67a75`, `03fba23d` từng cái và theo nhiều thứ tự ghép. `5ea5ef9c` / `5263fa74`: cặp tự triệt, không gỡ lẻ (không ghi). `prepcc.sh` (công cụ, không vào game): `575613a8` chỉ gỡ được sau `03fba23d`, `55c26d94` sau cả hai: nếu cần thì ghi `03fba23d 575613a8 55c26d94` theo thứ tự đó.
- **Báo Lead (không làm ở PREP):** (a) trạm headless 08:40 / 08:43 đo L85 (đã trong game, vị trí 56 sau khi L65 vào, đã PASS): `Yw10` 1/14 thắng 88.4 %, S SLIDE 1/10 (ngưỡng skill: không lối nào ≥ 85 %); (b) L54, L66 vẫn trượt lối rẻ đợt 1 trên trạm (chưa đưa vào); (c) U-350 (a) L15: đủ 3 bản, Gemini REJECT `d1281c9e` → giữ bản cũ, chờ Lead (dòng QUEUE U-350 còn ghi "awaiting test"); (d) L6:P Gemini đo 3/5 thắng đợt 1 với 4/24 (có sẵn từ trước, không do `3faff1f4`).
- **Việc ready còn lại (PREP sau, KHÔNG làm trong lượt build tới vì lượt đã kín ~3,5–4,5 giờ):** U-347 L26 / L45 (lượt sau, tối đa 2 màn một lượt; JSON `json/kts/L26.json` thêm 6 container `crate` + nền U, ftip "Drop the tower onto the sheds."; L45 nền U, lời giải đổi chỗ); U-328 các màn còn thiếu TNT nếu Lead thêm; U-354 chấm màn Gemini khi `cho-do/` có JSON; **U-348 Wrecking Ball tháp bê tông** (QUEUE: sau khi L51–L69 vào game). Bản đồ code cho U-348: `Game.Ball` (~2420: cung 14 m, `BallDmg 1150`, `BallRc 3.0`, `BallR 4.6`, `BallHeavyHp 700`, `BallHeavyMax 1`, đều là static để bench quét không cần compile) → `Sim.SweepHit` (~1144: mỗi phần bị đánh một lần ở điểm gần nhất, `hit = dmg × f × MatK × energy`; phần "nặng" ≥ 700 máu chỉ được vỡ `heavyLeft` cái, còn lại móp tới 1 máu: đây là lý do cú 1 ở L26 / L29 / L40 / L45 chỉ 0–1.9 %). Hướng đề xuất (cần Unity để chỉnh): thay giới hạn ĐẾM khối nặng bằng giới hạn KHỐI LƯỢNG theo lõi đường bóng: phần nằm trong lõi (`dist ≤ BallRc`) vỡ hết dù vật liệu gì (trừ thép), theo thứ tự gần trước, tới khi tổng khối lượng vỡ đạt `BallCarveMax` (núm, thử 12–25 % khối lượng toà bị đánh); phần ngoài lõi / quá ngân sách móp như bây giờ; trụ đế (`groups[].piers`, tầng chạm đất) tính gấp đôi vào ngân sách để một cú không cắt hết chân. Bench: `u334.cs` (đã có: màn · xoay · zoom · cỡ · số cú) cho L20 L26 L29 L40 L45 × 2 góc, đích QUEUE: cú 1 hạ 10–35 %, hai cú < 60 % ở tháp cao, cú 1 không sập cả tháp; ảnh dải 6 khung. NEEDS_REVIEW 01/01 22:1x (A/B/C của U-334) vẫn mở: U-348 là đích mới của Lead cho cùng chuyện, báo trong report khi làm.

## 2027-01-02 10:04 BUILD (MERGED=34, PREP 02/01 08:2x–09:xx): U-352 nộp, U-351 chép, U-347 L30 nộp / L28 rút, U-301 L65 rút, U-328 L39 nộp — YIELD 10:54
- Số đủ: `reports/build-20270102-u352-u347-u328.md`. Handoff: `handoff.md`.
- **U-352 `665bc16e` + `eadea8fc`**: `u352.cs` so `pct` (0–1) với 85 → 6 FAIL giả ở dòng thắng; `eadea8fc` sửa (so `L.target` / `L.keepMax`), chạy lại OK 20. REJECT phải ghi cả hai (gỡ mình `665bc16e` hỏng patch `u352.cs`).
- **U-351 `0da6e48c`**: chép `run/product-loop/u351-uxtour.cs`; `prepcc.sh` bọc bench không có `using System.Linq` → LINQ `Count(…)` báo CS1955 giả (bản `uxtour.cs` cũ cũng vậy): dùng `List.FindAll(…).Count` trong bench, hoặc thêm `System.Linq` vào `prepcc.sh` ở PREP sau.
- **U-301 L65 rút (`9f33eec3`)**: `Yauto2` 12/36 thắng đợt 1 89.8 % (lượt khác 48.2 / 62.4). Trả xưởng.
- **U-347 L30 `55af4299` nộp**: cũ 41/78 → mới 37/78 (thuong 9 → 3 /26), noise 1 OOPS 13/48 → 12/48; E2 đổ không chạm nhà xanh. Có từ trước ở cả hai bản: 1 TNT ở đỉnh T2 (khối 65) sập tháp ≥ 85 % 2/9 (m6phys T), trong game 0/6 thắng nhưng đỉnh rơi đè nhà xanh → báo Lead.
- **U-347 L28 rút (`d6756270` gỡ `a0b67a75`)**: chưa đo. **PREP sau (khi STATE cho gộp): `git revert --no-edit d6756270` trong wt-claude** để lượt build kế đo L28 cũ / mới theo kế hoạch PREP 08:2x (bước 1–5, cổng "dễ hơn cũ quá 3/18 thì trả xưởng"). Rồi L26, L45 (một màn đổi bố cục mỗi lượt).
- **U-328 L39 `3cff441f` nộp**: 26 → 32 (thang 30 26/30, 32 29/30, 34 29/30; file 29/30). Lời giải 3 quả thắng đợt 1 như cũ (bậc R).
- Cách đo nhanh lượt này (máy tải ~12): BotBench mù 18 lượt L30 ~40 s, 30 lượt L39 ~70 s; `play.cs` một lượt L30 ~20 s. Save sao lưu `/tmp/cbm/build1005-save-{pp,d}.txt`; nhớ trả save TRƯỚC khi thoát Play (ngoài Play thì `PlayerPrefs.SetString(key, pp)`). Kiểm gỡ riêng như relay: `/tmp/cbsep/sep4.sh <sha…>` (index tạm từ HEAD, mới tới cũ, bỏ tài liệu).

## 2027-01-02 PREP (02/01 11:0x–…): U-301 chín màn của `san-sang.md` (L50 L53 L54 L56 L59 L72 L75 L95 L96) + kế hoạch Y — chưa chạy trong Unity
- **Lúc vào / gộp:** status sạch; STATE ws-unity `commit_awaiting_verdict: 3b767f1a` (build Claude 10:57, Gemini đang chấm) → KHÔNG gộp ws-unity; gộp tag `cg-good-20270102-094715-61157-3119` (`3f80bd58`), rồi `wt-levels` (`a89643e0`: `eddfb297` ugate bom chồng, `6493c117` L54 sửa). KHÔNG gộp wt-levels2/3/4 (ngoài lệnh PREP; wt-levels3 xung đột phiếu `U53/1-GD-SPEC.md`): nguồn levelgen của các màn này nằm ở đó, Lead gộp; JSON lấy từ `run/plan-3010/levels/json/`, sha256 khớp từng dòng `san-sang.md`. `bae9cb03` gỡ L65 trong wt (trùng `9f33eec3` của ws-unity) để nếu 3b767f1a FAIL, lượt gộp sau không kéo L65 lại. **L28 (U-347):** `d6756270` (gỡ L28) chưa có trong wt nên chưa revert được ở PREP → lượt build làm (mục cuối).
- **Commit (mỗi màn một commit, chỉ JSON + .meta, gỡ riêng được):** L50 `c0b18d07` (GUID mới), L53 `6e8c3d77` (GUID cũ `8c5b59d3`), L54 `31f85e08` (`3e02efe6`), L56 `76605162` (`5c13e662`), L59 `ed31f316` (`5b429b56`), L72 `1c075ce5` (`c659334b`), L75 `e736c9e9` (`8e024e80`), L95 `a64cf4f2` (mới), L96 `cf61f56b` (mới). Công cụ: `2bc4fd51` `tools/bench/solw/L<n>.txt` ×9 (sol + w<k> + auto1-3 của lần trạm ĐẠT; lối của lần quét khác cùng JSON đổi tên auto4-6 vì play.cs gộp mọi dòng cùng tên — trạm `0102-104136-c` ghi hai bộ auto1-3 cho L56; giữ probe tay rA/rB L50, rT/rS/rO/rP/rR L96, sat* L54, web1/web2 L56; L72.txt cũ 188 khối thay hẳn). `m6gate` (wt): exit 0, Chặn: không có; L50 E / F trên cột trần nhưng không phải toà chính; L54 lệch 0.72 (cảnh báo). ftip 9 màn ≤ 6 từ (L56 / L59 / L95 đúng 6).
- **Vị trí khi cả 9 vào** (Order dừng ở 51, file sau xếp theo số): 48 L49 · 49 L51 · **50 L50** · 51 L53 · 52 L54 · 53 L55 · 54 L56 · 55 L59 · 56 L61 · 57 L69 · 58 L72 · 59 L75 · 60 L78 · 61 L81 · 62 L85 · 63 L89 · 64 L91 · 65 L95 · 66 L96. Nhãn Khó / Siêu khó đọc từ JSON (`L.hard` / `L.boss`), không theo vị trí; nhịp khó theo vị trí lệch (54 Khó ← L56 Thường, 57 Khó ← L69 rất dễ, 60 Siêu khó ← L78 rất dễ): chờ Lead chốt Order (U-258 bước 2), không sửa ở đây.
- **Kế hoạch đo lượt build** (máy tải: trước hết `refresh_unity(force)`, Console 0 lỗi; vào Play MỚI vì JSON màn được cache; sao lưu save, `LivesConfig.On = false`, trả lại khi xong; mỗi bench qua loader reflection):
  0. `mkdir -p /tmp/cbm/solw && cp unity/tools/bench/solw/L*.txt /tmp/cbm/solw/`. Đọc dòng `map` đầu `/tmp/cbm/out.txt`, đối chiếu bảng vị trí trên; m6phys và u301blind dùng VỊ TRÍ, play.cs dùng `L<slot>`. Đo hết với cả 9 màn trong game, gỡ màn trượt ở cuối (gỡ giữa chừng làm vị trí đổi).
  1. **Lối rẻ trước** (`play.cs`, 1080×1920, mỗi job 1 lượt; dòng nào 75–85 % chạy thêm 2 lượt; 1 WIN / 3 thì chạy tới 10, ≥ 2/10 trượt; ≥ 2/3 WIN trượt): `L50:Yw10 L50:Yauto1 L50:Yauto2 L50:Yauto3` · `L53:Yw10 L53:Yauto1 L53:Yauto1 L53:Yauto1 L53:Yauto2 L53:Yauto3 L53:Yauto4 L53:Yauto5 L53:Yauto6` (trạm Yauto1 61.4) · `L54:Yw11 L54:Yauto1 L54:Yauto2 L54:Yauto3 L54:Yauto4 L54:Ysat2b` · `L56:Yw10 L56:Yauto1 L56:Yauto2 L56:Yauto3 L56:Yauto4 L56:Yauto5 L56:Yauto6 L56:Yweb1 L56:Yweb1 L56:Yweb1 L56:Yweb2` (trạm Yweb1 0/10, cao nhất 84.5) · `L59:Yw11 L59:Yauto1 L59:Yauto2 L59:Yauto3` · `L72:Yw10 L72:Yauto1 L72:Yauto2 L72:Yauto3` (trạm quét 83.8) · `L75:Yw10 L75:Yauto1 L75:Yauto2 L75:Yauto3 L75:Yauto4 L75:Yauto5 L75:Yauto6` · `L95:Yw10 L95:Yauto1 L95:Yauto1 L95:Yauto1 L95:Yauto2 L95:Yauto3` (trạm Yauto1 79–80) · `L96:Yw10 L96:Yauto1 L96:Yauto2 L96:Yauto3`. Màn trượt: bỏ các bước sau của nó, cuối lượt `git revert --no-edit <sha màn>`, ghi số cho xưởng (`san-sang.md` không sửa: của Lead).
  2. **Đứng + khung:** `size:1080x1920` rồi `L<n>:F` cho mỗi màn còn lại (10 s: mối không đổi — L50 410, L53 182, L54 234, L56 181, L59 244, L72 344, L75 789, L95 502, L96 771 theo trạm; điểm ~0), rồi `size:1320x2868` + `L<n>:C`. Khung: x 0.05–0.95, y 0.10–0.90 (trạm 1080: L75 x 0.066–0.934, L72 0.074–0.926, L56 0.072–0.900 sát mép nhất).
  3. **Lời giải 3/3:** `L<n>:Y` ×3 mỗi màn (một ảnh giữa đợt cho mỗi màn: `L<n>:Y:u301-<n>`); 3 WIN. L54 lời giải 20/35 thắng ngay đợt 1 là được (> 1/3).
  4. **m6phys:** `<pos>:S <pos>:T <pos>:T <pos>:T` mỗi màn (vị trí theo map) → không SLIDE / WRONGSIDE; T xấu nhất ≤ 50 (L72 trạm 38.4: để ý). **L96: S mặc định (toà T) NOSIDE** (không có chân +x, như trạm): chạy thêm `66:S:S 66:S:R` để xem; NOSIDE cả ba thì ghi số, xem ảnh giữa đợt bước 3 (khối vườn đổ về phía bị nổ), không coi là FAIL.
  5. **Bot mù** `u301blind.cs`, một dòng `50,51,52,54,55,58,59,65,66 6 u301-san-n1 1` (noise 1, 6 × 3 vai): Thường ≥ 12/18, L50 (Siêu khó) 5–9/18; cột `wave-1 wins` phải 0 với ≤ 1/3 TNT (xem TNT của lượt thắng đợt 1 trong `metrics/bots-runs.csv`). Lệch đúng 1 ván khỏi dải → thêm 18 ván (`… 6 u301-san-n1b 1` cho màn đó), xét gộp 36 ván một lần (skill cb-level-factory, bản ws-unity 27e8fbd1).
  6. Cuối: màn trượt → `git revert --no-edit <sha>` (mỗi màn một commit, từ mới tới cũ), vào Play mới, chạy lại `L<n>:C` cho một màn còn lại để xác nhận map; màn đạt → handoff ghi "đã vào game <sha>" cho Lead (Lead ghi `san-sang.md`). Tester (Gemini, TESTER.md): màn mới 10 lượt / 3 vai mỗi màn (Thường 7–9/10; L50 Siêu khó 3–5/10), dừng sớm theo 2b.
  7. **Thời lượng dự tính** (máy ~4 khung/s): lối rẻ ~55 job ~40 phút, đứng / khung ~10 phút, lời giải 27 job ~30 phút, m6phys ~10 phút, bot ~10 phút → ~1,5–2 giờ. Không kịp: gỡ các màn chưa đo đủ trước khi yield (không để màn chưa đo sang lượt chấm).
- **REJECT gỡ riêng được:** mỗi màn một commit chỉ chứa `L<n>.json` + `.meta` → `REJECT: <sha>` từng màn. `2bc4fd51` (solw) là công cụ, không cần gỡ.
- **Sau 9 màn, cùng lượt nếu còn giờ — U-347 L28:** sau khi relay gộp, `git log --oneline -1 -- unity/CityBlastU/Assets/Resources/Levels/L28.json`: nếu là `d6756270` (bản cũ) thì `git revert --no-edit d6756270` (L28 mới của `a0b67a75` trở lại) rồi đo cũ / mới như kế hoạch PREP 02/01 08:2x (mục U-347, bước 1–5; cổng: L28 mới dễ hơn cũ quá 3/18 bot noise 1 → gỡ lại). Không kịp thì không revert.

## 2027-01-02 PREP (02/01 11:2x–11:5x, tiếp): U-357 (1)(4) code, (2)(3) bench + giả thuyết; gộp tag mới; U-347 L28 đưa lại — chưa chạy trong Unity
- **Gộp:** STATE ws-unity 11:3x `commit_awaiting_verdict: none`, `last_good_tag: cg-good-20270102-105859-61157-1841` → gộp tag (`97c71fe3`). Xung đột: `notes-claude.md` (giữ cả hai, build 10:04 trước rồi PREP 11:0x); `L50.json.meta` (git tưởng L65.meta đổi tên thành L50.meta: giữ bản HEAD, GUID `2cd08fc6…`; L65 cả hai bên đã gỡ). Vị trí sau gộp đúng bảng PREP 11:0x (48 L49 … 50 L50 … 65 L95 · 66 L96).
- **Commit mới (mỗi cái gỡ riêng được: `/tmp/cbsep/sep3.sh` trên cây `merge-tree ws-unity HEAD`, từng cái và cả 13 cùng lúc, OK):**
  - `685146b6` **U-357(1)** `Game.cs` + `tools/bench/u357.cs`: từ Play On (DoRescue) không chạm nào vào phố (tap / kéo / pinch) tới khi `RescueTapGap` = 0.45 s không còn ngón nào của chuỗi (chuỗi = các cú bắt đầu trong lúc chặn; ngón đặt sẵn từ trước không giữ chặn). Nguyên nhân: DoRescue xoá thẻ ngay trong khung của cú chạm → cú sau đặt TNT, cú sau nữa là double tap trên quả đó → Blast cắt hold còn 2.
  - `6e325ebe` **U-357(4)** `Screens.cs` + `tools/bench/u357home.cs`: sau màn cuối (PastLast) pill Home chỉ "Streak N", tắt xu (đúng kiểu có sẵn khi bộ rương xong). Chỉ logic.
  - `e30cf96a` **U-357(3)** chỉ bench `tools/bench/u357sky.cs` (chưa sửa code, chờ số).
  - `316728cb` **U-347 L28** đưa lại (revert `d6756270`, trùng byte `a0b67a75`, sha256 `73442e950874`).
  - (từ PREP 11:0x) U-301 chín màn `c0b18d07` `6e8c3d77` `31f85e08` `76605162` `ed31f316` `1c075ce5` `e736c9e9` `a64cf4f2` `cf61f56b`, solw `2bc4fd51`.
- **Thứ tự lượt build** (Lead gap: màn `san-sang.md` trước): (0) `refresh_unity(force)`, Console 0 lỗi (Game.cs, Screens.cs đổi; `prepcc.sh` OK cả 3 bench mới); (1) U-357(1)(4) ~10 phút; (2) U-301 chín màn theo PREP 11:0x ~1,5–2 giờ; (3) U-357(2)(3) đo ~25 phút; (4) U-347 L28 ~45 phút. Không kịp: gỡ màn chưa đo (từng commit) và `316728cb` trước khi yield; bench không cần gỡ.
- **(1) `u357.cs`** (vị trí 7, 1.000 xu, bấm đúng nút Play On thật của thẻ qua `LoseCard.rescue.onClick`, ngón qua `Game.FakePts` từng khung): job mặc định `tight:10 human:10 rest:10 slow:0` → `/tmp/cbm/u357.txt` phải `OK n`. Mỗi job: sau Play On không thẻ, Plan, stock 3, hold 3 cả Save.D lẫn PlayerPrefs; 10 chạm → 0 TNT, 0 nổ, stock 3, hold đĩa 3; chặn tắt 0.45–0.85 s sau khung cuối của chuỗi (kể cả khi có ngón đặt sẵn: job rest); một chạm sau đó đặt 1 TNT (stock 2); `Save.Load()` + PlayLevel → stock = TNT màn + 3. Dòng "one burst for the guard" FAIL = máy quá chậm (khe giữa hai khung ≥ 0.45 s): chạy lại lúc máy rảnh, đừng tăng `RescueTapGap`. Tester (QUEUE): chạm dồn 10 lần trên máy ảo/phone, 0 TNT, tắt app giữa chừng vẫn đủ 3.
- **(4) `u357home.cs`**: `normal` (vị trí 20: "Streak 2 · +40" + xu) và `past` (level = số màn: "Streak 2", không xu, nút "New Levels Soon") → `OK 2`; ảnh `/tmp/cbm/u357home-{normal,past}.png` → `mac-shots/u357/` (ảnh "trước" là ảnh tester 109/110: "Win Streak 2 · 1 more: +40").
- **(2) Ball 0 % (chỉ đo, KHÔNG sửa luật trừ quả; gửi Lead kết luận):** giả thuyết từ code + số cũ: **không phá nổi, không phải vung trượt hay % chưa tính.** U-334: một cú vung phá tối đa `BallHeavyMax` = 1 khối nặng (≥ `BallHeavyHp` 700), các khối nặng khác nó đập chỉ còn 1 hp; cú 2 (được nợ, miễn phí) mới phá. U-303(4) đã đo: 0.4 H cú 1 L26 0 %, L45 0 % (cú 2: 77.9 / 79.1); chân tháp 0.1 H L26 3.3 → 5.2, L45 0.2 → 2.3. Khối không prop: L40 44/48 nặng, vị trí 27 (L28 bản 110) 24/60, L41 28/46 — so với L9 8/216, L12 8/85 (một cú gần xong màn). Trả tiền ở cú 1 (U-303(1)); chip hiện kho (−1), chỉ hiện cú nợ khi kho = 0 → đọc như "mất 1 Ball được 0 %". **Đo:** `u303.cs` job file `/tmp/cbm/u303-jobs.txt`: `dent:40:0.4 dent:40:0.1 aim:40:0.4:0 aim:40:0.1:0 dent:41:0.1 aim:41:0.1:0 swap:40:2 swap:40:1` + vị trí 27 hai bản (bản 110 lúc L28 cũ đang nạp ở bước U-347 1 bên dưới, bản mới ở bước 2): `dent:27:0.4 dent:27:0.1 aim:27:0.4:0 aim:27:0.1:0`. Đọc: `e 1.00` + kills 0 + dents 0 = vung trượt; `e < 1`, kills ≤ 1, dents ≥ 1, score ~0 = không phá nổi; kills > 1 mà score ~0 = chưa đổ / % chưa tính. **Gửi Lead** (report §U-357(2), kèm số): nguyên nhân + các hướng cho Lead chọn, không tự làm: (a) chip hiện cú còn nợ sau cú 1 (vd "1 swing left" hoặc giữ số tới cú 2) — chỉ hiển thị; (b) trả tiền ở cú 2 hoặc hoàn lượt khi cú 1 < X % — đổi luật trừ; (c) cú 1 phá 2 khối nặng — đổi sức phá U-334 (Khai duyệt lực: cần Khai).
- **(3) Strike L30 (đo trước, sửa sau khi có số):** ghi tester `run/release-gate/110.md` vòng 2 #5: "Strike rơi vào trụ bê tông còn sót, không phá gì (82 % → 82 %) mà vẫn trừ 1 (1 lần). Ở L45 Strike trúng chỗ bấm". Code: `Game.Sky` thả ở TÂM khối được bấm (`m.P` x/z), mái = khối sống cao nhất có tâm trong ±2 m quanh tâm đó (toà nào cũng được); Tap cho Strike: Aim, không có thì `PickAt` (lấy cả nền). `Sim.CapsuleHit`: khối gặp đầu là thép (`MatK` 0) khi chưa phá gì → cả đòn × 0.45; `HardestNear` bỏ qua thép. L30 mỗi tháp: 4 chân concrete 566 hp, sàn thép `a1mdC` 2400 hp (8×1×8 m, tâm = tâm tháp) dưới 2×2 cột lõi `g7uPtCore` 1040 hp × 6 tầng. Giả thuyết: (i) bấm khối to / nằm đổ / nền → Strike rơi ở tâm nó, mái bắt cột còn sót bên cạnh (AWAY / OTHER); (ii) gặp sàn thép trước → đòn × 0.45 = 515 < 1040, không vỡ gì (STEEL); (iii) vỡ được chân 566 nhưng khối lượng nhỏ nên % gần như đứng yên. **Đo:** `u357sky.cs` job mặc định `scan:30:0 scan:30:4 fire:30:8:worst fire:30:8:tall fire:30:14:worst fire:30:14:tall scan:45:0 fire:45:0:tall` (k = số quả đầu của plan 14 quả nổ trước) → `/tmp/cbm/u357sky.txt`: dòng `sky AWAY/OTHER/BASE/STEEL` cho biết bấm đâu thì rơi đâu; dòng `fire` cho % +2/+6 s, `lastSky*`, kho Strike, hp từng khối quanh trục trước → sau. Nếu thấy (i): sửa nhỏ là lấy x/z từ điểm bấm kéo vào trong mặt bằng khối (giữ cách tìm mái), đo lại `scan/fire` L30 + bộ U-224 (L21 L24 L28 L37 L45: không tụt %); (ii): ghi cho Lead (đòn Strike do U-224 chỉnh, không tự đổi); (iii): ghi cho Lead (luật trừ lượt khi % không đổi là luật, cần Lead). Mỗi sửa một commit.
- **U-347 L28 (bản mới vào lại ở `316728cb`)** theo PREP 08:2x bước 1–5, chỉ L28 (L30 đã nộp): 1. bản cũ tạm: `git show cg-good-20270102-105859-61157-1841:unity/CityBlastU/Assets/Resources/Levels/L28.json > unity/CityBlastU/Assets/Resources/Levels/L28.json`, refresh, vào lại Play; `play.cs` `L28:P L28:P` + ảnh Plan 1320; `u301blind.cs` `27 6 u347-old-n1 1`; `u303.cs` 4 job vị trí 27 ở trên. 2. trả bản mới `git show HEAD:… > …`, `git status` sạch, refresh, vào lại Play: `play.cs` `L28:P ×3`, `size:1080x1920 L28:F:u347-28 size:1320x2868 L28:C`, `u301blind.cs` `27 6 u347-new-n1 1`, `m6phys.cs` `27:S 27:T`, `u303.cs` vị trí 27. 3. cổng: mới dễ hơn cũ quá 3/18 → `git revert --no-edit 316728cb`, trả xưởng; hai thùng đỏ cạnh WT không kéo T1 / P đổ sớm (ảnh giữa đợt). 4. ảnh trước/sau → `mac-shots/u347/`. 5. không kịp → `git revert --no-edit 316728cb` trước khi yield. Tester 3 lượt.
- **Thêm cho (2):** lỗi này cùng gốc với **U-348** (QUEUE: "Wrecking Ball ở tháp bê tông: cú đầu như không phá gì. L45 1.5 %, L40 1.6 %, L29 0 %… cú 1 hạ 10–35 %", ready sau khi L51–L69 vào game). Nên khi gửi Lead: đề nghị sửa qua U-348 (sức phá mỗi cú, giữ đường vung / cỡ / số Ball / giá), không đổi luật trừ quả; nếu Lead muốn vá sớm trước U-348 thì chỉ phần hiển thị (chip hiện cú còn nợ). `u303.cs` đã có sẵn, không cần bench mới. `u357.cs` không cần tắt tim: PlayLevel không hỏi tim (App.Gate mới hỏi) và bench không BLAST nên không mất lượt.
- **Chưa làm ở PREP này:** U-350 L15 (bố trí lại nhà xanh, 3 biến thể): cần `lv.sh 15 check` (web) và trạm đo Unity cho từng biến thể; lượt build này đã kín ~3,5 giờ → để PREP sau. Ghi chú hướng: thẻ U15 §4 đặt trường ở hướng ngã z+ (mặt nhìn thấy) làm bài học; Lead 09:1x đổi: trường ra khỏi mọi hướng ngã và tầm gạch văng của mặt x+ / z+ (gồm chéo +x+z); chỗ còn lại là phía −x (chỉ ngã về đó khi đánh mặt x− khuất) hoặc −z, giữ góc xa ≤ 17,7 m tâm pad (có thể dời cả cụm T/P/Q).

## 2027-01-02 BUILD 12:07–13:1x (MERGED=24, gap san-sang.md, YIELD 13:09) — kết quả cho PREP sau
- **Vào game (awaiting test):** L53 L54 L56 L59 L75 L95 L96 (PREP) + mới L57 `8cc2f66c`, L65 `43d3ef99`, L71 `d7e985e6`, L73 `71dda1b4` (JSON `run/plan-3010/levels/json/`, sha256 khớp san-sang.md; .meta dùng lại GUID cũ của L65/L71/L73). solw 4 màn mới `b17c1744` (trạm: L57 0102-104950-b; L65 0102-104538-b + 0102-111043; L71 0102-110402-b + 0102-100038-b; L73 0102-114957-b + 0102-120109-b).
- **Gỡ L50** `47d69f0e`: bot n1 10/18 + 10/18 = 20/36 (Siêu khó 10–18/36). Trả xưởng.
- **L28 (U-347):** `316728cb` rút lại bằng `039b79dd` (chưa đo). PREP sau: `git revert --no-edit 039b79dd` trong wt để lượt build kế đo (kế hoạch PREP 08:2x).
- **U-357:** (1)(4) kiểm OK (report §2). (2)(3) chưa đo: kế hoạch PREP 11:2x còn nguyên.
- Tốc độ lượt này (load 9–19): play.cs lối rẻ ~12–25 s/job, lời giải ~20–35 s, m6phys 41 job ~8 phút, bot 12 màn × 18 ~6 phút. Cả gap 12 màn ~55 phút.
- **Lỗi của tôi, đừng lặp:** `EditorApplication.update = null` xoá mọi callback của editor (MCP, McpWatchdog). Sửa bằng `EditorUtility.RequestScriptReload()` ngoài Play. Chỉ dùng `update -= cb`; bench tự gỡ khi thoát Play.

## 2027-01-02 PREP (02/01 13:14–…): U-301 lô 2 của `san-sang.md` (vé gap Lead 13:21) — bảy màn L62 L66 L68 L76 L79 L83 L92 L93 (L82 gỡ lại) + kế hoạch Y — chưa chạy trong Unity
- **Lúc vào / gộp:** status sạch; STATE ws-unity `commit_awaiting_verdict: 8b0cc40b` (build Claude 12:07, Gemini chấm từ 13:14) → KHÔNG gộp ws-unity; gộp tag `cg-good-20270102-115623-61157-16835` (`2b0ce7b7`, không xung đột: build Gemini U-356 mái L33). `039b79dd` (rút L28) chỉ có ở ws-unity → chưa revert được ở PREP (xem mục U-347 dưới).
- **`san-sang.md` đổi ba lần trong PREP (đọc lại trước khi đo):** 13:2x thêm L68 L76 L79 L83; L86 KHÔNG NHẬN; L73 giữ bản đang có (71dda1b4) tới khi Gemini xoay xong; **L82 "CHỜ CHƠI LẠI LỐI RẺ (Lead 13:35), chưa gộp"** → đã commit `09dcf8e0` rồi gỡ `2eb2374a` (cặp tự triệt tiêu, JSON + solw L82 vẫn sẵn). Lead nhận L82 thì `git revert --no-edit 2eb2374a` rồi đo như các màn dưới (solw `L82.txt` đã là bản trạm 0102-122427-c).
- **Commit (mỗi màn một commit chỉ `L<n>.json` + `.meta`, JSON giống từng byte `run/plan-3010/levels/json/`, sha256 khớp dòng `san-sang.md` và JSON trạm đã đo):** L62 `6bf98225` (GUID cũ a329e448), L66 `b0d3afde` (c1af287b), L68 `5f6bb8ad` (f70a43f3), L76 `0a022308` (mới 7267626a), L79 `fe5d9cd3` (mới 63c9c9e1), L83 `7c015a84` (46913a5f), L92 `ae2c2c72` (99f2291e), L93 `b0d872a0` (425f9df3). Công cụ: `a57e643e` + `430ceed4` `tools/bench/solw/L<n>.txt` (sol, w<k>, auto của lần trạm ĐẠT; thay bản cũ sai khối của L82 L83 L92 L93). Gỡ riêng (`/tmp/cbsep/sep3.sh` trên `merge-tree ws-unity HEAD`): từng cái và cả tám cùng lúc OK; `merge-tree` không xung đột. `m6gate` trên cây gộp thử (76 màn): exit 0, Chặn: không có; L68 toà chính M (và N) trên 6 cột trần 0 % tường, cửa sổ 5 màn ok; L66 lệch 0.73 (cảnh báo). ftip đều ≤ 6 từ.
- **Vị trí khi cả lô 8b0cc40b và tám màn này vào** (Order dừng ở 51): 50 L53 · 51 L54 · 52 L55 · 53 L56 · 54 L57 · 55 L59 · 56 L61 · **57 L62** · 58 L65 · **59 L66** · **60 L68** · 61 L69 · 62 L71 · 63 L73 · 64 L75 · **65 L76** · 66 L78 · **67 L79** · 68 L81 · **69 L83** · 70 L85 · 71 L89 · 72 L91 · **73 L92** · **74 L93** · 75 L95 · 76 L96 (76 màn). Commit L92 / L93 ghi vị trí 70 / 71 là trước khi thêm bốn màn 13:2x: số đúng là 73 / 74. Gemini REJECT màn nào của 8b0cc40b thì vị trí dịch: đọc dòng `map` đầu `/tmp/cbm/out.txt`.
- **Để Lead xem (không chặn đo):** (a) **L92 và L93 (đều của Gemini) cùng bố cục chong chóng một toà giữa + bốn toà cách ~14 m và cùng bài "gạch 2 quả, đá 3 quả"** (chữ dud giống hệt "Brick takes two, stone takes three!"; ftip "Twin stone towers take three bombs." / "Stone piers need three bombs."), đứng liền nhau (73–74 bây giờ, 92–93 nếu Order theo số) → trái luật "hai màn liền nhau không cùng bố cục, không cùng bài học"; L85 "Stone feet need three bombs." và L83 (năm nhà chong chóng) cũng gần. Đề nghị: khi chốt Order (U-258 bước 2) tách L92 / L93 xa nhau, hoặc Gemini đổi bài của một màn. (b) L79 san-sang ghi "vị trí chơi 78": theo số file nó ở 67; chờ Order. (c) Nhịp theo vị trí lệch như lô 1 (57 Khó ← L62 Thường, 60 Siêu khó ← L68 Thường, 64 Khó ← L75, 67 Khó ← L79, 70 Siêu khó ← L85 …): nhãn Khó / Siêu khó đọc từ JSON, không theo vị trí; chờ Order.

### Kế hoạch đo lượt build (gap Lead: tám màn trước, rồi U-357(2)(3), rồi U-347 L28)
Máy tải: trước hết `refresh_unity(force)`, Console 0 lỗi (code game chỉ đổi ở `17d50898` U-357(3): công tắc TẮT, Sky y hệt cũ — mục PREP 14:xx dưới; `prepcc.sh` OK); vào Play MỚI (JSON màn được cache); sao lưu save, `LivesConfig.On = false`, trả lại TRƯỚC khi thoát Play; mỗi bench qua loader reflection (memory bench-loader-reflection: không `update = null`).
0. `mkdir -p /tmp/cbm/solw && cp unity/tools/bench/solw/L*.txt /tmp/cbm/solw/`. Đọc dòng `map` đầu `/tmp/cbm/out.txt`, đối chiếu bảng vị trí trên; m6phys và u301blind dùng VỊ TRÍ, play.cs dùng `L<slot>`. Đo hết với cả tám màn trong game, gỡ màn trượt ở cuối (gỡ giữa chừng làm vị trí đổi).
1. **Lối rẻ trước** (`play.cs`, 1080×1920, mỗi job 1 lượt; dòng nào 75–85 % chạy thêm 2 lượt; 1 WIN / 3 thì chạy tới 10, ≥ 2/10 trượt; ≥ 2/3 WIN trượt): `L62:Yw10 L62:Yauto1 L62:Yauto2 L62:Yauto3` · `L66:Yw11 L66:Yauto1 L66:Yauto1 L66:Yauto2 L66:Yauto2 L66:Yauto3 L66:Yauto4 L66:Yauto5` (auto1 / auto2 là hai lối "thắng khi quét" 89.1 / 88.4, trạm chơi lại 0/10) · `L68:Yw11 L68:Yauto1 L68:Yauto1 L68:Yauto2 L68:Yauto3 L68:Yauto4 L68:Yauto4 L68:Yauto5 L68:Yauto5 L68:Yauto6 L68:Yauto6 L68:Yauto6` (**auto6 chưa từng chơi lại**; auto1 / 4 / 5 / 6 đều "thắng khi quét" 85–92) · `L76:Yw10 L76:Yauto1 L76:Yauto2 L76:Yauto3` · `L79:Yw11 L79:Yauto1 L79:Yauto2 L79:Yauto3` · `L83:Yw11 L83:Yauto1 L83:Yauto2 L83:Yauto3` · `L92:Yw9 L92:Yauto1 L92:Yauto2 L92:Yauto3 L92:Yauto4 L92:Yauto5 L92:Yauto6` · `L93:Yw9 L93:Yauto1 L93:Yauto2 L93:Yauto3 L93:Yauto4 L93:Yauto5`. Số trạm để so: L62 ≤ 36.1 (quét 54.2), L66 ≤ 30.7, L68 ≤ 33.2, L76 34.4 (quét 62.9), L79 ≤ 42.2 (quét 67.4), L83 25.8, L92 44.4 (quét 50.6), L93 39.8 (quét 51.7). Màn trượt: bỏ các bước sau của nó, cuối lượt `git revert --no-edit <sha màn>`, ghi số cho xưởng (`san-sang.md` không sửa: của Lead).
2. **Đứng + khung:** `size:1080x1920` rồi `L<n>:F` mỗi màn (10 s: mối không đổi — L62 121, L66 128, L68 315, L76 165, L79 144, L83 220, L92 146, L93 125; điểm ~0), rồi `size:1320x2868` + `L<n>:C`. Khung x 0.05–0.95, y 0.10–0.90 (trạm 1080: L92 x 0.065–0.880, L93 0.065–0.879, L83 0.068–0.905, L62 0.087–0.917 sát mép nhất).
3. **Lời giải 3/3:** `L<n>:Y` ×3 mỗi màn (một ảnh giữa đợt mỗi màn: `L<n>:Y:u301-<n>`); 3 WIN. Sát 85 ở trạm: L66 87.2, L92 86.6, L93 87.7 (nhịp thật 88.6), L76 92.0. L92 / L93 có `Y~` (sol~) nếu `Y` hụt một lượt thì chạy `L<n>:Y~` ×2 để phân biệt lệch đặt với mép gãy.
4. **m6phys:** `<pos>:S <pos>:T <pos>:T <pos>:T` mỗi màn (vị trí theo map) → không SLIDE / WRONGSIDE; T xấu nhất ≤ 50 (trạm: L62 ≤ 9.6, L66 0, L68 0, L76 ≤ 6.1, L79 ≤ 5.1, L83 ≤ 5.9, L92 4.5, L93 11.9). L68: S từng SLIDE 1/3 ở nhịp nhanh của trạm → chạy `60:S` ×3. L66 / L79 S "OK(stood)" ở trạm (không đổ): không phải lỗi.
5. **Bot mù** `u301blind.cs`, một dòng `57,59,60,65,67,69,73,74 6 u301-lo2-n1 1` (vị trí theo map; noise 1, 6 × 3 vai): Thường ≥ 12/18; `wave-1 wins` chỉ được khi lượt đó dùng > 1/3 TNT (xem `metrics/bots-runs.csv`; L66 ở trạm có 3 lượt đợt 1 với 12–14/34 = được). Trạm: L62 18, L66 18, L68 18, L76 14, L79 18, L83 18, L92 18, L93 17. Lệch đúng 1 ván khỏi dải → thêm 18 ván cho màn đó, xét gộp 36 ván một lần.
6. Cuối: màn trượt → `git revert --no-edit <sha>` (mỗi màn một commit, từ mới tới cũ), vào Play mới, `L<n>:C` một màn còn lại để xác nhận map; màn đạt → handoff ghi "đã vào game <sha>" cho Lead. Tester (Gemini, TESTER.md): màn mới 10 lượt / 3 vai (Thường 7–9/10), dừng sớm theo 2b.
7. **Thời lượng** (máy ~4 khung/s): lối rẻ ~52 job ~40 phút, đứng / khung ~12 phút, lời giải 24 job ~25 phút, m6phys ~35 job ~12 phút, bot ~10 phút → ~1,7 giờ. Không kịp: gỡ màn chưa đo đủ trước khi yield.
- **REJECT gỡ riêng được:** `REJECT: <sha>` từng màn (bảng commit trên). `a57e643e` / `430ceed4` (solw) là công cụ, không cần gỡ; cặp `09dcf8e0` / `2eb2374a` không REJECT riêng.
- **Sau tám màn, nếu còn giờ:** U-357(2)(3) đo theo PREP 11:2x (bench `u303.cs`, `u357sky.cs` có sẵn, ~25 phút), rồi **U-347 L28**: sau khi relay gộp, `git log --oneline -1 -- unity/CityBlastU/Assets/Resources/Levels/L28.json` là `039b79dd` (bản cũ) thì `git revert --no-edit 039b79dd` (bản mới của `316728cb` trở lại) và đo cũ / mới theo PREP 08:2x bước 1–5 (cổng: dễ hơn cũ quá 3/18 bot noise 1 → gỡ lại); không kịp thì KHÔNG revert.

## 2027-01-02 PREP (02/01 14:xx, tiếp): U-357(3) Strike rơi đúng chỗ bấm — code `17d50898` (công tắc TẮT, Sky y hệt cũ) + bench đo cũ / mới — chưa chạy trong Unity
- **Đổi gì (`17d50898`, một commit: `Game.cs` + `tools/bench/u357sky.cs`):** `Game.SkyTop(sim, m, tap, out roofB)` (static, dùng chung cho `Sky` và bench) trả chỗ thả x/z + mái; `Sky(m, s, tap)` nhận điểm bấm từ `UseBoosterAt` (caller duy nhất). Hai công tắc static, **mặc định false = cùng công thức, cùng thứ tự duyệt khối như trước** (đọc diff: nhánh cột cứng, bomb, CapsuleHit không đổi):
  - `SkyAtTap`: bấm nền (`anchor`, khi Aim không bắt được gì mà PickAt lấy nền) → thả ở chỗ bấm (cũ: tâm nền = giữa bản đồ); bấm khối mà chỗ bấm cách tâm khối > `SkyAwayMax` 2,5 m (sàn rộng, cột nằm, gạch đổ) → thả ở chỗ bấm kẹp vào hộp khối (cũ: tâm khối); bấm cột / tường (tâm gần) → như cũ.
  - `SkyRoofOwn`: mái tìm trong toà của khối được bấm trước (`d.bid`), không có mới tới toà khác như cũ (cũ: toà nào gần ±2 m cũng được → trụ sót của toà khác).
  - `prepcc.sh unity/tools/bench/u357sky.cs`: player / iOS / Android / Editor 0 lỗi, bench C# 6 0 lỗi. Gỡ riêng (`sep3.sh` trên `merge-tree ws-unity HEAD`): OK.
- **Bench `u357sky.cs` (đã sửa theo code mới):** `skyPlan` gọi thẳng `Game.SkyTop` (hết chép công thức chỗ thả); job `knob:<old|tap|own|both>[:<SkyAwayMax>]` giữa các job màn; `fire:<pos>:<k>:same` = bấm lại đúng điểm màn hình của `fire:<pos>:<k>:worst` gần nhất (cùng chỗ bấm, công tắc khác); dòng đếm mỗi lần nhìn `N distinct … [AtTap, RoofOwn]: a AWAY, o OTHER, b BASE, s STEEL`; dòng `fire` in toạ độ viewport + công tắc + khoảng cách chỗ thả ↔ chỗ bấm. Hết lượt (cả khi lỗi) trả lại save, `LivesConfig.On` và cả ba công tắc. Job mặc định: `knob:old scan:30:0 scan:30:4 fire:30:8:worst fire:30:8:tall fire:30:14:worst fire:30:14:tall scan:45:0 fire:45:0:tall knob:both scan:30:0 scan:30:4 fire:30:8:same fire:30:8:worst fire:30:14:same fire:30:14:tall scan:45:0 fire:45:0:tall` (~18 job, ~12 phút).
- **Kiểm ở lượt build (thay mục (3) của PREP 11:2x; sau tám màn lô 2 nếu còn giờ):**
  1. Console 0 lỗi sau `refresh_unity(force)`. Công tắc TẮT nên tám màn / tester không bị ảnh hưởng.
  2. Chạy `u357sky.cs` (job mặc định) → `/tmp/cbm/u357sky.txt`. Đọc phần `knob:old`: có dòng `sky AWAY` / `OTHER` trên L30 sau 4–14 quả không, `fire … worst` có `kills 0` / % không đổi không → xác nhận (i). Thấy STEEL mà không AWAY/OTHER → là (ii) (đòn × 0.45 qua sàn thép): **không bật công tắc**, ghi Lead như PREP 11:2x. % không đổi dù kills > 0 → (iii), ghi Lead.
  3. Phần `knob:both`: số AWAY phải về 0 ở mọi lần nhìn (nền: thả đúng chỗ bấm; khối tâm xa: chỗ bấm nằm trên mặt khối nên kẹp vào hộp gần như không dời; tâm gần ≤ 2,5 m thì không tính AWAY). Còn dòng AWAY nào thì đọc dòng đó (điểm bấm rơi trên decor lòi xa ngoài hộp khối?) trước khi bật. OTHER chỉ còn khi toà được bấm không còn khối nào trong ±2 m chỗ thả. `fire:30:8:same` / `fire:30:14:same` (cùng chỗ bấm với cũ) phải phá được (kills > 0, % tăng) hoặc rơi đúng chỗ bấm (dòng fire `0.0 m from the tap` với nền / sàn). L45 `fire:45:0:tall` cũ / mới gần như nhau (tester: L45 trúng chỗ bấm).
  4. Không tụt ở bộ U-224 (Strike trên tháp cứng, file L21 L24 L28 L37 L45 = **vị trí** 21 24 27 38 45 theo `LevelData.Order`: 27 ↔ 28 và 37 ↔ 38 đổi chỗ): job file `/tmp/cbm/u357sky-jobs.txt` = `knob:old fire:21:0:tall fire:24:0:tall fire:27:0:tall fire:38:0:tall fire:45:0:tall knob:both fire:21:0:tall fire:24:0:tall fire:27:0:tall fire:38:0:tall fire:45:0:tall` (`tall` = tâm khối cao nhất, bấm cột nên thường như cũ; dòng `==` in tên + slot màn để chắc đúng file): % +6 s mới ≥ cũ − 3 điểm mỗi màn, không OOPS mới (phase). Số cũ U-224 để so (ghi trong `Game.cs` cạnh `SkyHardBurst`): L24 15.6, L21 21, L28 41, L37 35 (L28 bản nào đang nạp: ghi rõ, U-347).
  5. Đạt 2–4 → commit nhỏ riêng "unity: [U-357] (3) bật SkyAtTap + SkyRoofOwn" chỉ đổi hai giá trị mặc định thành `true` (chỉ bật cái nào có số: `tap` / `own` riêng nếu một cái gây tụt), chạy lại job mặc định một lần xác nhận (phần `knob:old` giờ là công tắc tắt thủ công). Tester (QUEUE U-357(3)): L30 sau 2 đợt, bấm Strike lên sàn / mảnh / khoảng trống cạnh trụ sót → rơi đúng chỗ bấm; L45 như cũ. Không đạt / không kịp → để công tắc TẮT (commit `17d50898` vô hại), ghi số cho Lead.
- **REJECT:** `REJECT: 17d50898` gỡ được riêng (bench quay về bản `e30cf96a` khớp code cũ). Commit bật công tắc (nếu có) gỡ riêng trước nó.

## 2027-01-02 PREP (02/01 14:xx, tiếp): **U-360 TRƯỚC NHẤT** (vé gap Lead 1798871644: "bỏ chạm đúp để nổ, chồng TNT ×2 ×3 chuẩn", Khai 13:50) — code `0a664ab6` — chưa chạy trong Unity
- **Thứ tự lượt build (vé gap mới):** (0) `refresh_unity(force)`, Console 0 lỗi (Game.cs đổi ở `17d50898` U-357(3) công tắc TẮT và `0a664ab6` U-360; `prepcc.sh` OK); (1) **U-360** mục này (~20 phút); (2) tám màn lô 2 theo mục PREP 13:14 (~1,7 giờ); (3) U-357(2)(3) theo mục PREP 14:xx; (4) U-347 L28 nếu còn giờ.
- **QUEUE chưa có dòng U-360** lúc PREP (ap206 của Lead chờ khe ghi U-359..361); làm theo vé gap + HANDOFF-lead 13:50. Đọc dòng U-360 khi relay gộp: khác ý dưới đây thì sửa theo QUEUE.
- **Đổi gì (`0a664ab6`, một commit: `Game.cs` + `tools/bench/u360.cs`):**
  - `Tap`: chạm đúp không còn nổ (bỏ `Blast()` trong Tap; BLAST / phím b vẫn nổ). Chạm đúp trên nền trống vẫn `rig.ResetFraming()`.
  - Chồng TNT: cũ chỉ chồng khi điểm ngón tay trên khối cách quả cũ < 0,6 m cùng khối; hình TNT 0,86 × 1,33 m (×k tới 2,2 cho đủ 34 pt) vẽ đè lên khối trước nó → chạm đầu / mép hình ra quả thứ hai **lệch bên cạnh** hoặc sang khối / toà khác (nghi đây là "bị lệch" của Khai; cùng với chạm đúp nhanh để chồng lại thành NỔ). Mới: `TntUnder(screen)` = quả đầu chồng có hình (4 góc quad `art` chiếu lên màn hình) chứa ngón ± `TntTapPad` 6 pt, gần tâm nhất → `PlaceOnTnt` thêm một quả đúng chồng đó, y như chạm trúng điểm + mặt của nó (`PlaceTnt(host, world − n·0.18, n, head)`, cùng độ lệch U-203) → nổ y như plan N quả một điểm; `BotBench.Place` không đổi nên **số đo màn không đổi**. Chạm ngoài hình: Aim như cũ.
  - `Place(m, point, normal)` giữ chữ ký (nhiều bench gọi `GetMethod("Place")`), thân sang `PlaceTnt(..., onto)`; `Charge.nrmL` (pháp tuyến mặt trong hệ khối).
  - Bài L1 (U-77b / U-352): chạm vào TNT 1 (cả trên hình) vẫn không chồng; bước "Tap BLAST!" chạm TNT không nổ nữa (chỉ BLAST).
  - **Gỡ bài L3 U-286 "Double-tap the TNT!"** (vòng 4 s trên quả đầu): dạy cử chỉ không còn; chạm đúp giờ là ×2. ×2 sẽ dạy ở L1 mới (U-361). Dấu `t2dbl` cũ trong save vô hại.
- **Kiểm ở lượt build:**
  1. `u360.cs` (job mặc định 19 job, ~3 phút) ở **1080×1920** rồi **1320×2868** → `/tmp/cbm/u360.txt` phải `OK n`. Dòng `old:` ở job `pic:*` cho biết luật cũ ra gì cùng cú chạm đó (mong thấy `BESIDE` / `OTHER` ở top / bot / tr = lỗi Khai thấy). `out` = chạm cạnh hình vẫn theo Aim. Ảnh `/tmp/cbm/u360-<job>.png` (×2 / ×3 một hình, nhãn ×N) → chép 2–3 ảnh vào `mac-shots/u360/`.
  2. Hồi quy: `u352.cs` (L1: chạm đúp TNT 1 ở "One more TNT!" không nổ, TNT 2 đúng cột, BLAST thắng) → OK như cũ; `u325.cs` job `tap2:*` / `swap` (hai chạm nhanh hai chỗ = 2 TNT, không BLAST) → OK. `u292.cs` bước L3 "dbl" (chờ hình bài double-tap) **sẽ khác: đúng ý, không chạy**. Bot / trạm đo không qua Tap: không cần đo lại màn.
  3. Tay trong Game view 1320×2868, L13: đặt 1 quả, chạm đầu hình → ×2 một hình; chạm nhanh 2 lần chỗ khác → ×2, 3 lần → ×3, không nổ; BLAST nổ đủ. 
  4. Tester (Gemini, TESTER.md: việc cảm giác chạm → 1 lượt): trên cỡ phone chồng ×2 ×3 bằng chạm lại vào quả (bất kỳ chỗ nào trên hình) và chạm nhanh 2–3 lần; không lần nào tự nổ; chỉ BLAST nổ; L3 không còn chữ "Double-tap".
- **Để Lead xem (không chặn):** (a) nếu "lệch" của Khai là nhãn ×N lệch khỏi quả: đó là `Hud.LayoutTntTags` (U-246, phần hình của Gemini), commit này không đụng; (b) tâm nổ của chồng = trung bình các quả (U-203: mỗi quả trên cao hơn 0,22 m) — giữ nguyên để khớp BotBench / số đo màn; muốn nổ đúng tâm hình thì phải đổi cả Game lẫn BotBench và đo lại màn; (c) L3 mất bài double-tap: muốn một câu tạm tới khi có U-361 (vd "Tap the TNT again!") thì ghi QUEUE.
- **REJECT:** `REJECT: 0a664ab6` gỡ riêng được (`sep3.sh` OK; trả lại chạm đúp nổ, bài L3, chồng kiểu cũ). Không dính `17d50898` (khác đoạn code).

## 2027-01-02 PREP (02/01 14:1x, tiếp): lô 2 thu lại còn **L62 L66 L83 L92** (Lead 14:10 `san-sang.md`: "GỘP ĐƯỢC NGAY"); L68 L76 L79 L93 gỡ tạm — THAY phần tám màn của mục PREP 13:14
- **Gỡ tạm (mỗi màn một commit, đưa lại bằng `git revert --no-edit <sha gỡ>` khi dòng Lead cuối `san-sang.md` cho phép):** L79 `b6b1f567` (gỡ fe5d9cd3), L76 `50859c32` (gỡ 0a022308), L68 `9861a4a9` (gỡ 5f6bb8ad), L93 `7e3daa92` (gỡ b0d872a0). L82: Lead "KHÔNG NHẬN" (lối 10/32 thắng đợt 1 5/10) — cặp `09dcf8e0`/`2eb2374a` đã tự triệt tiêu; `solw/L82.txt` chỉ là công cụ. Vé gap mới 1798873246: "U-360 TRƯỚC NHẤT, rồi lô 2: L62 L66 L83 L92 ngay; L68 L76 L79 L93 chỉ khi dòng Lead cuối file cho phép".
- **Còn vào game ở lô 2:** L62 `6bf98225`, L66 `b0d3afde`, L83 `7c015a84`, L92 `ae2c2c72` (JSON giống từng byte bản Lead ghi, sha như mục 13:14).
- **Vị trí** (cây gộp thử `merge-tree ws-unity HEAD`, 72 màn, khi cả lô 1 của 8b0cc40b vào): 50 L53 · 51 L54 · 52 L55 · 53 L56 · 54 L57 · 55 L59 · 56 L61 · **57 L62** · 58 L65 · **59 L66** · 60 L69 · 61 L71 · 62 L73 · 63 L75 · 64 L78 · 65 L81 · **66 L83** · 67 L85 · 68 L89 · 69 L91 · **70 L92** · 71 L95 · 72 L96. Gemini REJECT màn nào của 8b0cc40b thì vị trí dịch: đọc dòng `map` đầu `/tmp/cbm/out.txt`. L92 không còn đứng cạnh L93 (chờ) → hết chuyện hai màn liền nhau cùng bố cục / bài trong lô này.
- **Kế hoạch đo (thay bước 1–5 của mục 13:14; bước 0, 6 giữ nguyên):**
  1. **Lối rẻ, mỗi lối 3 ván** (Lead 13:30 / LEAD-NOTES: "từ giờ luôn 3 ván, ngưỡng giữ nguyên": 0/3 qua, từ 2/3 trượt, đúng 1/3 thì tới 10 ván, từ 2/10 trượt): mỗi job dưới ×3 — `L62:Yw10 L62:Yauto1 L62:Yauto2 L62:Yauto3` · `L66:Yw11 L66:Yauto1 L66:Yauto2 L66:Yauto3 L66:Yauto4 L66:Yauto5` · `L83:Yw11 L83:Yauto1 L83:Yauto2 L83:Yauto3` · `L92:Yw9 L92:Yauto1 L92:Yauto2 L92:Yauto3 L92:Yauto4 L92:Yauto5 L92:Yauto6` (21 lối × 3 = 63 ván, ~45 phút). Số trạm để so: L62 ≤ 36.1 (quét 54.2), L66 ≤ 30.7 (hai lối quét 89.1 / 88.4 = auto1 / auto2, trạm chơi lại 0/10), L83 25.8 (quét 26.2), L92 44.4 (quét 45.4).
  2. **Đứng + khung:** `size:1080x1920` `L62:F L66:F L83:F L92:F` (mối không đổi: 121, 128, 220, 146; điểm ~0), rồi `size:1320x2868` `L62:C L66:C L83:C L92:C`; khung x 0.05–0.95, y 0.10–0.90 (trạm 1080: L92 x 0.065–0.880, L83 0.068–0.905, L62 0.087–0.917, L66 0.094–0.918).
  3. **Lời giải 3/3:** `L62:Y ×3`, `L66:Y ×3`, `L83:Y ×3`, `L92:Y ×3` (ảnh giữa đợt `L<n>:Y:u301-<n>` một lần mỗi màn); sát 85 ở trạm: L66 87.2, L92 86.6 → nếu hụt một ván thì `L<n>:Y~ ×2`.
  4. **m6phys:** `57:S 57:T 57:T 57:T 59:S 59:T 59:T 59:T 66:S 66:T 66:T 66:T 70:S 70:T 70:T 70:T` → không SLIDE / WRONGSIDE, T xấu nhất ≤ 50 (trạm: L62 ≤ 9.6, L66 0, L83 ≤ 5.9, L92 4.5). L66 S "OK(stood)" ở trạm: không phải lỗi.
  5. **Bot mù** `u301blind.cs` một dòng `57,59,66,70 6 u301-lo2-n1 1` (noise 1, 6 × 3 vai): Thường ≥ 12/18 (trạm 18, 18, 18, 18); `wave-1 wins` chỉ được khi ván đó dùng > 1/3 TNT (L66 trạm: 3 ván đợt 1 với 12–14/34 = được).
  - Thời lượng ~1,3 giờ. Màn trượt: `git revert --no-edit <sha màn>` cuối lượt (từ mới tới cũ), số cho xưởng; `san-sang.md` là của Lead, không sửa.

## 2027-01-02 PREP (02/01 14:3x, tiếp): U-348 Ball ở tháp bê tông — công tắc `a38b5db9` (TẮT = y hệt U-334) + `u334.cs` dòng `set` — chưa chạy trong Unity; đo ở lượt build SAU U-360 / lô 2 / U-357 (lượt này không kịp thì để nguyên, vô hại)
- **Đổi gì:** `Sim.SweepHit(..., heavyDentK = -1, spareColumns = false)` + `Game.BallHeavyDentK = -1f`, `Game.BallSpareColumns = false`. Mặc định cùng phép tính cũ (đọc diff: `held = heavy && heavyLeft[0] <= 0` khi tắt). `heavyDentK ≥ 0`: khối nặng (≥ `BallHeavyHp` 700) không được phá chỉ nhận K × đòn (không dưới 1 hp) thay vì bị ép còn 1 hp — gốc của "cú 2 sập hết" (U-334: 8–11 khối còn 1 hp → L45 87 %). `spareColumns`: cột nặng (nửa cao ≥ 1,5 nửa rộng) không vỡ trong một cú; cap `BallHeavyMax` dành cho sàn / dầm / tường bóng gặp trước → "xúc một mảng tường và sàn đúng đường bóng", cột đứng. Cùng gốc với **U-357(2)** (Ball 0 %): báo Lead khi có số.
- **Đo (vị trí = số file: 20 26 29 40 45 không đổi chỗ trong Order), job file `/tmp/cbm/u334-jobs.txt`, mỗi dòng `<pos> <rot> 0 - - 2`, rot 0 và 1 (hai góc):**
  1. Gốc (TẮT): `20 0 0 - - 2` `20 1 0 - - 2` `26 0 …` `26 1 …` `29 0 …` `29 1 …` `40 0 …` `40 1 …` `45 0 …` `45 1 …` (10 job).
  2. Quét (mỗi dòng `set` rồi lại 10 job trên): `set BallHeavyDentK=0.5` · `set BallHeavyMax=3 BallSpareColumns=1 BallHeavyDentK=0.5` · `set BallHeavyMax=5 BallSpareColumns=1 BallHeavyDentK=0.5` · `set BallHeavyMax=3 BallSpareColumns=1 BallHeavyDentK=0.35`. ~50 job ≈ 20 phút. Đọc mỗi dòng: `sw1 … @6s` (cú 1), `sw2 … @6s` (hai cú), `kills`, `[x rc:… | d …]` (vỡ / lõm theo loại).
  3. Cổng QUEUE: cú 1 hạ **10–35 %** cả 5 màn × 2 góc; hai cú **< 60 %** ở tháp cao (L29 L40 L45); cú 1 không sập cả tháp. Không bộ nào đạt với SpareCol=1 (tường / sàn ít khối lượng) → thử `BallSpareColumns=0 BallHeavyMax=2 BallHeavyDentK=0.35`, rồi ghi số cho Lead (không tự đổi BallDmg / cỡ / đường vung: Khai đã duyệt).
  4. Bộ đạt: dải 6 khung cú 1 (`45 0 0 u348a - 2`, `40 1 0 u348b - 2` → `/tmp/cbm/u334-u348a-1..6.png`, ghép bằng `u334strip.cs`) → `mac-shots/u348/`; `u303.cs` job `dent:40:0.4 dent:45:0.4` xem mảnh lõm vẫn bắn (U-303(4)).
  5. Bật = commit nhỏ riêng chỉ đổi mặc định (`BallHeavyMax`, `BallHeavyDentK`, `BallSpareColumns`) — gỡ riêng trước `a38b5db9`. Bot / trạm không dùng Ball: không đo lại màn. Tester: Ball ở L20 L26 L29 L40 L45, mỗi cú thấy mảng tường / sàn rơi, cú 1 không thắng ngay.
- **REJECT:** `REJECT: a38b5db9` gỡ riêng được (`sep3.sh` OK).

## 2027-01-02 PREP (02/01 14:2x, tiếp): lô 2 = **tám màn Lead 14:15: L62 L66 L76 L79 L83 L92 L93 L99** ("lối rẻ đã kiểm đủ, GỘP ĐƯỢC NGAY") — THAY mục 14:1x (bốn màn) và bước 1–5 của mục 13:14; L68 vẫn gỡ (Lead 14:15: TRƯỢT, 11 quả thắng đợt 1 3/3) — chưa chạy trong Unity
- **Commit trong game (mỗi màn một commit, JSON giống từng byte `run/plan-3010/levels/json/`, sha256 khớp `san-sang.md`):** L62 `6bf98225` · L66 `b0d3afde` · L76 `61313495` (đưa lại = revert `50859c32`) · L79 `98941b7b` (revert `b6b1f567`) · L83 `7c015a84` · L92 `ae2c2c72` · L93 `146b1433` (revert `7e3daa92`) · **L99 `6b0f9dd8` (mới: The Overture của Gemini, wt-levels-g b64a5dfa, sha 9ff8025991fc, 71 khối, 28 TNT; GUID meta cũ c998b8a6 của `acb623ba`, không trùng)**. Công cụ: `afd185b4` `tools/bench/solw/L99.txt` = solw trạm 0102-135919-c (thay bản 242 khối cũ). L68 giữ gỡ `9861a4a9`.
- **REJECT gỡ riêng được:** `REJECT: <sha>` theo bảng trên; với L76 / L79 / L93 là commit ĐƯA LẠI (`61313495` / `98941b7b` / `146b1433`), không phải bản gốc (gốc + revert đã tự triệt tiêu). `sep3.sh` trên `merge-tree ws-unity HEAD`: từng commit, cả tám cùng lúc, và cả tám + ba code (`a38b5db9` `0a664ab6` `17d50898`) đều OK. `merge-tree` chỉ xung đột `notes-claude.md` (hai bên cùng nối đuôi: relay gộp union).
- **`m6gate` trên cây gộp thử (76 màn):** exit 0, Chặn: không có. Cảnh báo: L99 ftip "Back stone organ piers take three bombs." 7 từ (> 6, chuẩn U-213; JSON giữ nguyên byte vì đã đo); L66 lệch 0.73.
- **Vị trí** (`LevelData.Order` dừng ở 51, file còn lại theo số; khi cả lô 1 của 8b0cc40b còn): 50 L53 · 51 L54 · 52 L55 · 53 L56 · 54 L57 · 55 L59 · 56 L61 · **57 L62** · 58 L65 · **59 L66** · 60 L69 · 61 L71 · 62 L73 · 63 L75 · **64 L76** · 65 L78 · **66 L79** · 67 L81 · **68 L83** · 69 L85 · 70 L89 · 71 L91 · **72 L92** · **73 L93** · 74 L95 · 75 L96 · **76 L99**. Gemini REJECT màn nào của 8b0cc40b thì dịch: đọc dòng `map` đầu `/tmp/cbm/out.txt` trước khi chạy m6phys / bot (hai bench này dùng VỊ TRÍ; `play.cs` dùng `L<slot>`).
- **Để Lead xem (không chặn đo):** (a) L92 và L93 lại đứng liền nhau (72–73), cùng bố cục một toà giữa + bốn toà ~14 m và cùng bài "gạch 2 quả, đá 3 quả" (mục 13:14 (a)); **L99 cũng cùng bộ khối (a1md / g7uDoHead / g7uShin), cùng bài (A E gạch 2 quả, B C D bê tông 3 quả), năm toà một vòng bán kính ~13–15 m như L93** — không liền nhau (76) nên không trái luật, nhưng 3 trong 5 vị trí cuối cùng một bài: khi chốt Order (U-258 bước 2) nên tách, hoặc Gemini đổi bài một màn. (b) Nhãn bậc đọc từ JSON, vị trí tạm lệch nhịp (57 Khó ← L62 Thường, 59 rất dễ ← L66, 64 Khó ← L76): chờ Order. (c) L99 ftip 7 từ: muốn ≤ 6 từ thì sửa ở xưởng và đo lại sha (đổi chữ không đổi vật lý nhưng sha khác `san-sang.md`).

### Kế hoạch đo lượt build (sau U-360; bước 0 và 6 của mục 13:14 giữ nguyên: copy solw, Play mới, sao lưu save, `LivesConfig.On = false`)
Thứ tự theo giá trị / thời gian (hết giờ thì màn chưa đo đủ `git revert --no-edit <sha>` trước khi yield, từ mới tới cũ):
1. **Đứng + khung:** `size:1080x1920` `L62:F L66:F L76:F L79:F L83:F L92:F L93:F L99:F` (10 s, mối không đổi: 121, 128, 165, 144, 220, 146, 125, **120**; điểm ~0), rồi `size:1320x2868` + `L<n>:C` tám màn; khung x 0.05–0.95, y 0.10–0.90 (trạm 1080: L92 x 0.065–0.880, L93 0.065–0.879, L83 0.068–0.905, L62 0.087–0.917, L66 0.094–0.918, **L99 x 0.083–0.917 y 0.331–0.674**).
2. **Lời giải 3/3:** `L<n>:Y` ×3 mỗi màn (ảnh giữa đợt `L<n>:Y:u301-<n>` một lần mỗi màn). Sát 85 ở trạm: L66 87.2, L92 86.6, L93 87.7 (thật 88.6), **L99 87.5 nhịp nhanh (thật 5/5 100)**, L76 92.0. Hụt một ván → `L<n>:Y~` ×2 (L92 L93 L99 có `sol~`) để tách lệch đặt với mép gãy.
3. **Lối rẻ** (Lead 14:15: trạm đã chơi lại đủ 3 ván mỗi lối → ở Editor chính mỗi lối **1 ván**, trừ hai lối quét ≥ 60 chơi 3 ván theo luật 14:05; ván nào ≥ 75 hoặc WIN thì thêm 2 ván, rồi luật 0/3 qua · ≥ 2/3 trượt · đúng 1/3 → 10 ván, ≥ 2/10 trượt): `L62:Yw10 L62:Yauto1 L62:Yauto2 L62:Yauto3` · `L66:Yw11 L66:Yauto1 L66:Yauto2 L66:Yauto3 L66:Yauto4 L66:Yauto5` · `L76:Yw10 L76:Yauto1 L76:Yauto1 L76:Yauto1 L76:Yauto2 L76:Yauto3` · `L79:Yw11 L79:Yauto1 L79:Yauto1 L79:Yauto1 L79:Yauto2 L79:Yauto3` · `L83:Yw11 L83:Yauto1 L83:Yauto2 L83:Yauto3` · `L92:Yw9 L92:Yauto1 L92:Yauto2 L92:Yauto3 L92:Yauto4 L92:Yauto5 L92:Yauto6` · `L93:Yw9 L93:Yauto1 L93:Yauto2 L93:Yauto3 L93:Yauto4 L93:Yauto5` · `L99:Yw9 L99:Yauto1 L99:Yauto2 L99:Yauto3` (42 ván, ~30 phút). Số trạm để so: L62 ≤ 36.1 (quét 54.2), L66 ≤ 30.7 (quét 89.1 / 88.4 = auto1 / auto2, trạm chơi lại 0/10), L76 34.4 (quét 62.9 = auto1), L79 ≤ 42.2 (quét 67.4 = auto1), L83 25.8, L92 44.4 (quét 50.6), L93 39.8 (quét 51.7), **L99 ≤ 41.7 (Yw9 39.2 / 38.1 / 41.7; quét 46.6 / 42.4 / 39.6 = auto1–3, 0 thắng)**.
4. **m6phys:** `57:S 57:T 57:T 57:T 59:S 59:T 59:T 59:T 64:S 64:T 64:T 64:T 66:S 66:T 66:T 66:T 68:S 68:T 68:T 68:T 72:S 72:T 72:T 72:T 73:S 73:T 73:T 73:T 76:S 76:T 76:T 76:T` (vị trí theo map) → không SLIDE / WRONGSIDE; T xấu nhất ≤ 50 (trạm 10 lượt: L62 ≤ 9.6, L66 0, L76 ≤ 6.1, L79 ≤ 5.1, L83 ≤ 5.9, L92 4.5, L93 11.9, **L99 5.3**; L99 S trạm "OK(tipped)" ×3). L66 / L79 S "OK(stood)" ở trạm: không phải lỗi.
5. **Bot mù** `u301blind.cs` một dòng `57,59,64,66,68,72,73,76 6 u301-lo2-n1 1` (noise 1, 6 × 3 vai): Thường ≥ 12/18 (trạm 18, 18, 14, 18, 18, 18, 17, **18 (đợt 1: 0)**). `wave-1 wins` chỉ được khi ván đó dùng > 1/3 TNT (`metrics/bots-runs.csv`). Lệch đúng 1 ván khỏi dải → thêm 18 ván màn đó, xét gộp 36 ván một lần. L76 14/18 ở trạm là sát nhất.
- Thời lượng: đứng / khung ~15 phút, lời giải 24 ván ~25 phút, lối rẻ ~30 phút, m6phys 32 job ~12 phút, bot ~12 phút → ~1,6 giờ (cộng U-360 ~20 phút trước). Màn đạt → handoff "đã vào game <sha>" cho Lead; tester Gemini (TESTER.md) màn mới 10 lượt / 3 vai, Thường 7–9/10.

## 2027-01-02 PREP (02/01 16:19–…): U-301 lô 3 = 14 màn `san-sang.md` (L48 L50 L52 L57 L58 L63 L68 L72 L74 L82 L84 L86 L87 L88) + đề xuất Order 48–92 + `uxtour.cs` — chưa chạy trong Unity
- **Lúc vào / gộp:** status sạch; STATE ws-unity `commit_awaiting_verdict: 7b735fd6` (build Claude 15:00, Gemini chấm từ 16:19) → KHÔNG gộp ws-unity; gộp tag `cg-good-20270102-144320-61157-5794` (`78f91789`), rồi `wt-levels` (`b03a7814`, chỉ `tools/levelgen/lv/`). `c995b944` (Order 50–78), `16b3d070` (rút L28), L64 / L67 / L94 chỉ có ở ws-unity (chờ chấm) → Order và L28 để lượt build (mục dưới).
- **Commit (mỗi màn một commit chỉ `L<n>.json` + `.meta`, JSON giống từng byte `run/plan-3010/levels/json/`, sha256 khớp dòng `san-sang.md`):** L48 `c4aeb8cb` · L50 `dd3e4e3d` · L52 `8b8ea8cc` · L57 `08e683a1` (Clay Beacon: trạm đo dưới tên L64k; JSON khác bản đo chỉ ở slot + ftip) · L58 `b8241bbb` · L63 `04600cc1` · L82 `67d54b86` · L84 `2486547c` · L86 `b928ae7a` · L87 `c103c25d` (Copper Avenue: trạm L67k, khác chỉ ở slot) · L88 `f4b33423` · L68 `0963ddf4` · L72 `892b3d4a` · L74 `f91f1821` (Marble Steps = L74k). GUID: dùng lại GUID cũ của đúng đường dẫn (u301add.py), L74 L84 L87 GUID mới; cây gộp thử `merge-tree ws-unity HEAD` 0 GUID trùng. Công cụ: solw `58230819` (11 màn) + `f4e007d4` (L68 L72 L74), `uxtour.cs` `5d9bbafb` (mục cuối).
- **Kiểm ở PREP:** `merge-tree ws-unity HEAD` không xung đột; `/tmp/cbsep/sep3.sh` từng commit và cả 14 màn + solw cùng lúc OK; `m6gate` trên cây gộp thử (92 file): exit 0, Chặn: không có (L63 toà chính Q trên 6 cột, phủ tường 20 %, cửa sổ 5 màn ok; lệch ≤ 0.67; ftip đều ≤ 6 từ).
- **Vị trí khi chỉ có commit JSON** (Order `c995b944` dừng ở 78; file ngoài danh sách chơi sau, theo số): 79 L48 · 80 L50 · 81 L52 · 82 L57 · 83 L58 · 84 L63 · 85 L68 · 86 L72 · 87 L74 · 88 L82 · 89 L84 · 90 L86 · 91 L87 · 92 L88 (nếu Gemini REJECT màn nào của lô 2 thì dịch lên: đọc dòng `map` đầu `/tmp/cbm/out.txt`). m6phys / u301blind dùng VỊ TRÍ, play.cs dùng `L<slot>`.

### Kế hoạch đo lượt build (14 màn; bước 0 như các lô trước: `refresh_unity(force)`, Console 0 lỗi, vào Play MỚI, sao lưu save, `LivesConfig.On = false`, trả lại trước khi thoát Play; bench qua loader reflection, không `update = null`)
0. `mkdir -p /tmp/cbm/solw && cp unity/tools/bench/solw/L*.txt /tmp/cbm/solw/`; đọc dòng `map`, đối chiếu bảng vị trí trên.
1. **Đứng + khung:** `size:1080x1920` + `L<n>:F` mỗi màn (mối không đổi: L48 176 · L50 410 · L52 584 · L57 524 · L58 272 · L63 239 · L68 315 · L72 404 · L74 (trạm không ghi) · L82 220 · L84 284 · L86 124 · L87 516 · L88 245; điểm ~0), rồi `size:1320x2868` + `L<n>:C`. Khung x 0.05–0.95, y 0.10–0.90; sát mép ở trạm 1080: **L58 x 0.069–0.931**, L63 0.076–0.924, L88 0.086–0.923, L72 0.109–0.927.
2. **Lời giải 3/3:** `L<n>:Y` ×3 mỗi màn (ảnh giữa đợt `L<n>:Y:u301-<n>` một lần mỗi màn). Sát 85 ở trạm: **L84** (nhanh 86.4, thật 87.7–87.8; lượt 86–88 là thắng ngay ở đợt 2 với 16 quả: vẫn là thắng), **L87** (thật 86.2–88.0), **L74** (thật 88.3–89.1), L57 (89.2–90.2), L50 (90–92). Hụt một ván → chạy thêm 2; 2/5 hụt là trượt.
3. **Lối rẻ** (như lô 2: mỗi lối 1 ván; lối quét ≥ 60 của trạm chơi 3 ván; ván nào ≥ 75 hoặc WIN thì thêm 2 ván; rồi 0/3 qua · ≥ 2/3 trượt · đúng 1/3 → 10 ván, ≥ 2/10 trượt): `L48:Yw11 ×3` (64.6) `L48:Yauto1 … Yauto5` · `L50:Yw10 L50:YrA L50:YrB L50:Yauto1 … Yauto7` · `L52:Yw11 L52:Yauto1 … Yauto5` · `L57:Yw8 L57:Yauto1 L57:Yauto2 L57:Yauto3` · `L58:Yw11 L58:Yauto1 … Yauto4` · `L63:Yw11 L63:Yauto1 L63:Yauto2 L63:Yauto3` · **`L68:Yw11 L68:Yr4a L68:Yr4b ×3 L68:Yr4c L68:Yauto1 … Yauto4`** (Lead 16:40: lối 11 quả r4b từng 78.3 khi N ngã quệt M) · `L72:Yw10 L72:Yauto1 L72:Yauto2 L72:Yd11x L72:Yd11z L72:Yd10a L72:Yd10b L72:Yd10c L72:Yd10d` · `L74:Yw8 ×3 L74:Yauto1 ×3 L74:Yauto2 L74:Yauto3` (quét 64.5) · `L82:Yw10 L82:Yauto1 … Yauto4` · **`L84:Yw10 L84:Yauto1 ×3 L84:Yauto2 ×3 L84:Yauto3 L84:Yauto4`** (trạm 69.8 / 75.5) · `L86:Yw9 L86:Yauto1 L86:Yauto2 L86:Yauto3` · `L87:Yw8 L87:Yt3 L87:Yt3r2 ×3 L87:Yauto1 ×3 L87:Yauto2 L87:Yauto3` · `L88:Yw9 L88:Yauto1 … Yauto5` (~75 ván, ~25 phút ở ~20 s/ván). Số trạm để so ở thân commit từng màn.
4. **m6phys:** `<pos>:S <pos>:T <pos>:T <pos>:T` mỗi màn theo map → không SLIDE / WRONGSIDE; T xấu nhất ≤ 50 (trạm: **L63 ≤ 29.3 (để ý)**, L72 ≤ 15.0, L82 ≤ 8.1, L88 ≤ 7.6, L86 4.0, còn lại ≤ 0.4). L57 / L74 / L87 / L50 S "OK(stood)" ở trạm: không phải lỗi.
5. **Bot mù** `u301blind.cs` một dòng `<14 vị trí theo map> 6 u301-lo3-n1 1` (noise 1, 6 × 3 vai): Thường ≥ 12/18 (trạm: L52 **13 (mới 1/6, sát)**, L88 14, L86 17, L58 / L63 / L68 / L72 / L82 18); Khó 6–11/18 (L48 **11 (mép trên)**, L57 8, L74 10 / 9, L84 10, L87 8); **L50 Siêu khó 5–9/18** (Lead 15:50: 10/18 thì thêm 18 ván, gộp ≤ 18/36 mới nhận). `wave-1 wins` chỉ được khi ván đó dùng > 1/3 TNT (`metrics/bots-runs.csv`; L72 trạm có 1 ván đợt 1, chơi lại 0/3). Lệch đúng 1 ván khỏi dải → thêm 18 ván màn đó, xét gộp 36 ván một lần.
6. **Soi ảnh:** L52 mảnh vỡ toà góc (Lead 16:10) trong ảnh giữa đợt bước 2; L57 / L87 / L74 nhà phụ đổ theo tháp hay không (bảng ghi %).
7. Cuối: màn trượt → `git revert --no-edit <sha>` (mỗi màn một commit, từ mới tới cũ); rồi **MỘT commit Order** (mục dưới, bỏ dòng của màn đã gỡ), vào Play mới, `map` khớp; handoff ghi "đã vào game <sha>" cho Lead. Thời lượng: đứng / khung ~20 phút, lời giải 42 ván ~20 phút, lối rẻ ~25 phút, m6phys 56 job ~12 phút, bot 14 × 18 ~8 phút → ~1,5 giờ. Không kịp: gỡ màn chưa đo đủ trước khi yield.
- **REJECT gỡ riêng được:** `REJECT: <sha>` từng màn theo danh sách trên. solw `58230819` / `f4e007d4` và `uxtour.cs` `5d9bbafb` là công cụ, không cần gỡ.

### Đề xuất Order 48–92 (commit riêng SAU phán quyết đo; thay khối `Order` từ dòng "49, // 48 L49" tới hết của `c995b944`)
Theo dòng Lead: L50 ở 50 (15:50), L48 57 / L57 64 / L84 84 (14:15), L87 67 (16:15), L74 74 (16:55); khe Khó 77 / 87 và Siêu khó 60 / 70 / 80 / 90 chưa có màn → Thường; tận cùng 9 = màn nghỉ (L69 L78 L89 L91), L55 nghỉ ở 53 ngay trước Khó 54. Ràng buộc (kiểm bằng phép tìm, 0 vi phạm): mười màn sân L58 L62 L63 L64 L67 L83 L86 L92 L93 L99 cách nhau ≥ 3; L92 / L93 / L99 (cùng bài "gạch 2, đá 3") ở 72 / 78 / 86; nhóm khối đều L72 L82 L83 L86 L88 không liền nhau; L58 / L82 / L88 không cạnh L84, L82 không cạnh L87; L52 / L54 / L66 / L68 không liền nhau; L64 / L67 không ở 64 / 67; màn cũ của `c995b944` lệch ít nhất (màn mới phần lớn ở 82–92).
```
            49,   // 48 L49 Spiral Row (rest)
            51,   // 49 L51 Lantern Street
            50,   // 50 L50 The Curtain (Siêu khó)
            53,   // 51 L53 Mill Court
            54,   // 52 L54 Twin Banks
            55,   // 53 L55 Garden Flats (rest)
            94,   // 54 L94 Steel Lattice (Khó)
            56,   // 55 L56 Opera Steps
            59,   // 56 L59 Red Cellar
            48,   // 57 L48 Steel Exchange (Khó)
            62,   // 58 L62 Ribbon House (yard)
            69,   // 59 L69 Harbour Lodgings (rest)
            61,   // 60 L61 Morning Market
            65,   // 61 L65 Painter's Row
            64,   // 62 L64 Six Cores (yard)
            66,   // 63 L66 Stair Hotel
            57,   // 64 L57 Clay Beacon (Khó)
            67,   // 65 L67 Steel Veil (yard)
            71,   // 66 L71 Tailor Street
            87,   // 67 L87 Copper Avenue (Khó)
            83,   // 68 L83 Long Gallery (yard)
            78,   // 69 L78 Copper Quarter (rest)
            73,   // 70 L73 Fuse Alley
            75,   // 71 L75 Student Yards
            92,   // 72 L92 Split Tower (yard)
            81,   // 73 L81 Lamp Square
            74,   // 74 L74 Marble Steps (Khó)
            86,   // 75 L86 Clock Arcade (yard)
            76,   // 76 L76 Ledger Court
            85,   // 77 L85 Weaver Blocks
            93,   // 78 L93 Court of Bricks (yard)
            89,   // 79 L89 Riverside Flats (rest)
            79,   // 80 L79 Press Row
            95,   // 81 L95 Festival Blocks
            58,   // 82 L58 Paper District (yard)
            96,   // 83 L96 Hanging Gardens
            84,   // 84 L84 Four Keys (Khó)
            52,   // 85 L52 Corner Bakery
            99,   // 86 L99 The Overture (yard)
            88,   // 87 L88 Safe Harbour
            68,   // 88 L68 Archive Block
            91,   // 89 L91 Confetti Row (rest)
            82,   // 90 L82 Terrace Ministry
            63,   // 91 L63 Quiet School (yard)
            72,   // 92 L72 Observatory Hall
```
Chú thích đầu khối (thay đoạn "U-301 lô 2 …" của `c995b944` hoặc thêm sau nó): "U-301 lô 3 (Lead 02/01 14:15–16:55, san-sang.md): Hard L94 54, L48 57, L57 64, L87 67, L74 74, L84 84; Super Hard L50 50; the Hard 77 / 87 and Super Hard 60 / 70 / 80 / 90 slots have no level yet (Thường there); tail 9 rest; look-alike yards 3+ apart, L92 L93 L99 (one lesson) 6+ apart; the even-block kind (L72 L82 L83 L86 L88) never next to each other, L58 / L82 / L88 not next to L84, L82 not next to L87". Một màn bị gỡ thì bỏ đúng dòng của nó (các màn sau dồn lên một); kiểm lại ba ràng buộc "không liền nhau" quanh chỗ hở trước khi commit (vd gỡ L81 ở 73 thì L92 72 và L74 74 liền nhau: không sao, L74 không phải sân).

### U-347 L28 (Lead 16:20, HANDOFF-lead: "L28 mới: Lead quyết nhận, gộp lượt Claude kế")
Sau khi relay gộp: `git log --oneline -1 -- unity/CityBlastU/Assets/Resources/Levels/L28.json` là `16b3d070` (bản cũ, sha256 `a932ba111c68`) → `git revert --no-edit 16b3d070` (bản mới `73442e950874` trở lại, số đã đủ: bot n1 20/36 = 10/18 trong dải Khó). Nếu lượt chấm 7b735fd6 FAIL cả lượt (ws-unity về cg-pre) thì L28 trong wt đã là bản mới: không làm gì. Vào Play mới, `play.cs L28:P` một ván xác nhận.

### Để Lead xem (không chặn đo)
(a) **L57 Clay Beacon, L87 Copper Avenue, L74 Marble Steps (Khó ở 64 / 67 / 74) cùng ftip "Stack bombs on one pier."**; L57 và L87 còn cùng bộ khối (tháp T 113 khối + ba nhà P Q R 37 khối, 228 khối, 26 TNT), chỉ khác cách xếp. Không liền nhau nên không trái luật, nhưng ba màn Khó trong 10 vị trí cùng một bài: đổi ftip một hai màn ở xưởng (đổi chữ thì sha khác, phải ghi lại san-sang), hoặc xếp xa hơn khi có Khó 77 / 87. (b) L72 / L82 / L86 ftip cùng khuôn "One … at a time." (dome / block / building); L82 ở 90, L86 ở 75, L72 ở 92 theo đề xuất. (c) Sau 81 ("sau tròn chục") đề xuất đặt L95; luật "màn ngay sau tròn chục lấy nhóm Thường dễ nhất" (chỉ ghi ở U-343) chưa áp cho đường chính.

### `uxtour.cs` (`5d9bbafb`, ghi chú handoff Gemini 14:42)
Ảnh `shortage-vnd` ở 1320 (Pass 2): ví còn 1240 từ bước chuỗi thắng nên U-358 không mở thẻ → đặt ví 640 như Pass 3/4. `prepcc.sh unity/tools/bench/uxtour.cs`: OK (C# 6). Không cần chạy ở lượt build trừ khi có việc Shop / ví.

## 2027-01-02 PREP (02/01 17:xx): U-343 chơi tiếp sau màn cuối = `af100c08` (công tắc `LevelLoop.On`, mặc định TẮT)
QUEUE ghi U-343 "ready sau U-301 (L100 PASS), TRƯỚC bản TestFlight 100 màn": code viết theo N, để sẵn sau công tắc. **TẮT thì game y như cũ** (past the last level vẫn "New Levels Soon" / "More levels soon"); BẬT là một commit riêng một dòng (`OnDefault = true`), chỉ làm khi Lead cho (sau L100 PASS hoặc sớm hơn nếu Lead muốn).

### Đổi gì (một commit, gỡ riêng được)
- `LevelLoop.cs` (mới, `.meta` guid `4c2b2178…`): luật thuần (`Path`, `TierAt`, `Pick`, `Resolve`, `Begin`, `Won`) + phần game (`Bind`, `IndexAt`, `SlotAt`, `PositionOf`, `Started`, `NoteWin`). Bậc của p: đuôi 4/7 Khó, tròn chục Siêu khó, đuôi 9 nghỉ (JSON tier `R`), đuôi 1 = nhóm Easy, còn lại Thường. Nhóm của màn lấy từ chính màn (boss / hard / tier R / còn lại); màn ở vị trí 1–20 không lặp. Easy = 1/6 số màn Thường, lấy các màn Thường đầu đường chơi (đường 92 màn: L21 L22 L23 L25 L26 L27 L31 L32). Nhóm rỗng thì mượn nhóm kế (`Fallback`).
- Mỗi nhóm đi theo vòng (đủ cả nhóm mới lặp), trong vòng bỏ qua màn đã chơi trong 15 vị trí gần nhất, không bao giờ hai vị trí liền nhau cùng màn. Màn chưa thắng bao giờ (`Save.D.bp` không có) phát trước, theo thứ tự đường chơi, ở vị trí kế cùng nhóm. Đây là mục (7): bản mới thêm màn, hay Order đổi làm người chơi bỏ sót màn.
- Save: `SaveData.loop` (`LoopState`: seed, at/slot = màn lượt đầu của vị trí đang chơi, giữ tới khi thắng; wonAt/wonSlot = 40 vị trí thắng gần nhất; used = vòng hiện tại). Save cũ không có trường này → tạo khi cần, seed rút lần đầu cần một vị trí sau màn cuối.
- App: `Info(idx)`, `Past(idx)` (thay `idx >= levels.Count` ở `Play` / `PlayLevel`), `PlayRun` dùng `ri` cho `levels` / `data`, gọi `LevelLoop.Started` trước `game.Begin`; `LevelInfo.tier`; `LevelLoop.Bind(levels)` sau khi đọc màn. Game.Win: `NoteWin` ngay sau khi `Save.D.level` tăng (firstWin). LevelData.SlotAt hỏi loop trước. Screens: `PastLast` false khi bật; Map vẽ tới `Save.D.level + 2`, nút nhãn màn lấy `App.Info`, khoá Map có slot màn đang chơi; thẻ Area "Area k+1 is open!". Overlays Win: "Next" (không "Home"). Economy `booster_refund.level` = vị trí. Sự kiện mới `loop_level` (docs/analytics-events.md §3).
- TẮT = như cũ: mọi chỗ có nhánh `LevelLoop.On ?` giữ nguyên biểu thức cũ; `LevelLoop.SlotAt` / `PositionOf` trả 0; `Started` / `NoteWin` về ngay. Chỉ khác: JSON save có thêm khối `"loop":{…}` rỗng.

### Đã kiểm ở PREP
- `prepcc.sh unity/tools/bench/u343.cs`: OK (Assets 4 cấu hình, Editor, bench C# 6) trên wt và trên cây gộp thử `merge-tree ws-unity HEAD` (chỉ xung đột `notes-claude.md`, relay gộp union). `sep3.sh af100c08`: gỡ riêng được; cả 18 commit chưa vào ws-unity gỡ cùng lúc cũng được.
- Chạy luật thật ngoài Unity (`/tmp/cbprep/u343h`: `GameP.dll` của prepcc + dotnet của Unity, job A/B y như bench): đường 92 màn (Order 1–47 + đề xuất 48–92) 20 hạt × 500 vị trí **23/23 đạt**: 100 % đúng nhóm, 0 lần liền nhau, lặp sớm nhất Thường 16 / Khó 17 / Easy 20 / Siêu khó 20 / nghỉ 20 vị trí (trung bình 75 / 50 / 79 / 30 / 115), vòng đủ, cùng hạt cùng dãy. 200 hạt × 3000 vị trí và đường 78 màn cũng đạt. B (100 → 120): người ở 95 / 100 / 101 chơi 101–120 đúng thứ tự, lặp từ 121; người đã thử màn lặp ở 101 giữ màn đó, L101 ra ở 122; người ở 130: 20 màn mới ra đúng vị trí đầu tiên của nhóm từ 130, mỗi màn một lần (xong ở 153). Bản rất nhỏ (N = 3, 20, 21, 25) không lỗi.
- Siêu khó hiện chỉ có 3 màn (L30 L40 L50): mỗi màn quay lại sau khoảng 30 vị trí, tới khi có L60/70/80/90/100.

### Kế hoạch lượt build (Unity MCP)
1. refresh_unity + console 0 lỗi (file mới `LevelLoop.cs`: Unity giữ `.meta` có sẵn, không sinh guid mới).
2. Hồi quy khi TẮT: `u258.cs` (SlotAt(999) = 999…), `u357home.cs` (past: "New Levels Soon", "Streak 2"), `u319.cs` (mạng) → như trước.
3. `u343.cs` (loader reflection): A, B, C → `OK n` trong `/tmp/cbm/u343.txt`; soi `/tmp/cbm/u343-map.png`: nút N+1 (đã xong, nhãn tên màn gốc), N+2 (đang chơi), N+3 (khoá), Hard/Boss đúng bậc. Bench tự bật/tắt `LevelLoop.On` và trả save.
4. Chơi thật với `CityBlast.LevelLoop.On = true;` (execute_code, chỉ trong phiên): save ở cuối (level = N) → Home "Level N+1", chơi thắng; một lượt thua → Try Again cùng màn; thoát Play mode / vào lại → cùng màn ở cùng vị trí; một vị trí Khó (thẻ chọn booster, nhãn Hard, xu Hard) và một vị trí Siêu khó (Boss, không quảng cáo xen trước Boss); Map vẽ tiếp, Rương "Play" (không "View Map"), thẻ Area ở vị trí tròn chục "Area k+1 is open!"; mạng (U-319) và iap không đổi.
5. Không bật mặc định trong lượt này; ghi số vào report, để Lead quyết `OnDefault = true` (commit riêng).

### Để Lead xem
(a) "Nhóm Thường dễ nhất" (đuôi 1) hiện là 1/6 màn Thường đầu đường chơi (L21–L32, trừ Khó); nếu Lead muốn danh sách tay (theo số đo bot) thì thay `Path` ở một chỗ. (b) Màn tier `T` ở vị trí ≥ 21 (L21, L25) tính là Thường; màn tier `R` tính là nghỉ dù đang đứng ở vị trí không đuôi 9 (L33 L36 L41 L46 L55 …). (c) Map chơi lại một vị trí lặp cũ hơn 40 vị trí sẽ ra một màn cùng nhóm rút từ hạt giống (không còn bản ghi), số vị trí và phần thưởng không đổi.
## 2027-01-02 BUILD 15:00–16:17 (MERGED=36, gap U-360 → U-362 → lô 2; YIELD 16:1x cho Gemini) — kết quả cho PREP sau
- **U-360** (`0a664ab6` + `2f56864a`) awaiting test: `u360.cs` 485/497 ok ở 1080 + 1320; 12 FAIL đều là `adj` ở L45 kéo xa hết cỡ (cột chạm nhau cách 17,6–18,2 pt < TntTapR 22): chọi với lưới 20 pt, không bán kính nào đạt cả hai → chờ Lead (phương án: tầm co theo zoom). `u352` OK 36 (xoá `/tmp/cbm/u352-jobs.txt` cũ để chạy đủ edge:0..7), `u325` tap2 + swap OK 12.
- **U-362** (`b3cd40cf`) awaiting test: `u362.cs` OK 30. Ảnh u362 ghi tên theo `Screen.width` của editor (2412x1318) nên bản 1320 bị bản 1080 ghi đè: sửa tên ảnh theo `Camera.main.pixelWidth` nếu cần cả hai.
- **Lô 2** 11 màn đạt (bảng report §3), L64 `58ffa9d0`, L67 `1cd046ca`, L94 `08aecd75` (GUID mới) + solw `7613e89a`. **Order `c995b944`**: 50–78 theo dòng Lead 14:15, slot thiếu file thì BỎ QUA (không cắt đường nữa). Màn mới sau này: commit JSON riêng (chơi ở cuối), rồi MỘT commit Order riêng sau khi có phán quyết (u301add.py docstring vẫn đúng).
- **L86 bố cục mới** (1e8a3d49, sha 424442e724c3, phiên trạm 0102-145043) có trong san-sang.md nhưng không trong vé gap → chưa đưa vào. Vào thì: JSON riêng + dòng Order (không liền L83 / L99, cùng kiểu "sân").
- **L28** bản mới rút lại `16b3d070`: bot n1 mới 20/36 vs cũ 7/36 (cũ thua OOPS, 3,5/18 dưới dải Khó). Lead quyết; nhận thì `git revert 16b3d070`, số đã đủ.
- **Chưa đo, công tắc TẮT:** U-357(3) `17d50898` (kế hoạch PREP 14:xx), U-348 `a38b5db9` (kế hoạch PREP 14:3x).
- Tốc độ (load 21–24): play.cs 129 job ~30 phút (F ~12 s, Y ~25 s, lối rẻ ~15 s), m6phys 47 job ~6 phút, bot 11 màn × 18 = 339 s, L28 18 ván 22 s.

## 2027-01-02 BUILD 18:07–22:0x (MERGED=45, lô 3 + U-343 + U-347; máy ngủ 19:49–21:11; YIELD 21:57) — kết quả cho PREP sau

- Report: `reports/build-20270102-u301-lo3.md`; handoff có bảng sha và hướng dẫn REJECT.
- Game 97 màn. Order `7ab2da03` (order48.py `0a445476`, FIXED thêm 87: 102). Ô 60 là L100 Crown Court (tạm); ô 50 là L53 và ô 77 là L81 (Thường tạm). Chưa đủ 100 nên chưa TestFlight.
- Editor gỡ các màn sau; trạm đang làm lại:
  - L60 The Citadel: 19/36.
  - L77 Crate Tower: 23/36. Bản siết `json/L77-crate2.json` (ba7ca771, trạm 15/36) đã có sẵn: lượt sau thêm bằng `u301add.py --src <dir có L77.json> 77`, solw ở `do-unity/solw/L77-crate2.txt`.
  - L98 Chapel Watch: 23/36.
  - The Grand Shore (đã thử ở ô 60): 5/36.
  - L50 The Cascade: bom thật 4/10 SLIDE. Lưu ý phép B: `z+` là z Unity, ngược dấu web, nên muốn bom ở mặt người chơi thấy thì dùng `z-`.
- Luật 72 ván (Lead 21:4x): màn cách mép dải ≤ 2 ván thì đo thêm một lượt 36 ván hạt 13–24 và chốt theo tổng (Khó 24–44, Siêu khó 20–36). `u301blind.cs` không có tham số hạt, nên chạy 24 ván mỗi vai rồi lấy hạt 13–24 từ `bots-runs.csv`. Nếu muốn thêm tham số, sửa ở `tools/bench`.
- Còn nợ:
  - Chạy m6phys ở Editor cho L102 (trạm S 5/5).
  - Mở Play đọc `map` sau `7ab2da03`.
  - Lead đang rà bom thật cho 12 màn Khó / Siêu khó; màn nào SLIDE thì gỡ riêng.
  - L73x tạm dừng.
- `.wt/claude` có sửa order48.py chưa commit (thêm 70:70, 100:100), sẽ đụng với `0a445476` khi PREP gộp cg-good: lấy bản ws-unity.
- Việc kế của Claude (Lead): U-361 (Khai vừa duyệt L1, L2 mới).

## 2027-01-02 PREP (02/01 21:xx–23:0x): **U-361** L1 mới + bài dạy L1 (hết bằng "Your turn!"), L2 mới, L1–L3 bỏ chữ dạy cũ, ftip L1/L2 ≤ 6 từ — chưa chạy trong Unity
Gộp tag `cg-good-20270102-215930-61157-13835` (sạch, `ba23a04e`). Vé: QUEUE U-361 (Lead ghi toạ độ dạy 21:3x, Khai duyệt hình L1, L2). `prepcc.sh` OK (Assets 4 cấu hình, Editor, bench `u361` / `u217` C# 6) trên cây đã gộp; `m6gate` exit 0, L1 / L2 hết cờ chữ dài.

### Commit (gỡ: `/tmp/cbsep/sep3.sh` trên `merge-tree ws-unity HEAD`)
| sha | việc | gỡ |
|---|---|---|
| `3813df5a` | L01.json = `run/plan-3010/levels/json/L01-moi.json` (e1473f1a) + nguồn xưởng (c9540592, af4ba60c, 11451b0f: `g7u.js`, `lv/K01-temples.js`, `lv/L1.js`, phiếu U1) + **bài dạy L1 mới** (Game.cs) + bỏ IntroDef `rotate` (Economy.cs) + `AgainOn = false` + docs/analytics-events.md + bench `u361.cs` | cùng `f614fc54`: **`f614fc54 3813df5a`** (một mình thì không gỡ được: cùng dòng JSON / `lv/L1.js`) |
| `fbd5c65f` | L02.json = `L02-moi.json` (54b1b28e) + `lv/K02-belfry.js`, `lv/L2.js`, phiếu U2 (xưởng d3e4ce19) | cùng `39c8a53a`: **`39c8a53a fbd5c65f`** |
| `04db1d0b` | bỏ dòng "Tap to place TNT" trên dock (Hud.RefreshPlaceHint nhánh thường, trước chỉ hiện ở L1–L3) và toast "Hit what still stands." (Game.WaveEnd, L1–L3) | một mình OK |
| `f614fc54` | L1 ftip "Posts hold it up. Stack TNT on one." (8 từ) → **"Posts hold it up. Stack TNT!"** (6); chỉ trường ftip (so từng trường), sha256 → 226b06cb | một mình OK (về chữ 8 từ) |
| `39c8a53a` | L2 ftip "Break two tower posts on the same side." (8) → **"Break two posts on one side."** (6); sha256 → 8f5f9904 | một mình OK |
| `6dad8c4c` | bench `u217.cs` job l1: save level 0, hai đợt của lời giải (3 quả dạy, BLAST, "Your turn!", 4 quả chùa lớn), kiểm thêm `l1_x2`, `l1_turn` | một mình OK |
| `5a64b11e` + `081ab879` | U-301 L90 vào lại với ftip 5 từ, rồi **revert** vì U-301 bị chặn (dưới) — cặp tự triệt, đừng REJECT lẻ | cặp |
Cả bộ gỡ một lần (mới tới cũ) OK. Ftip mới của TESTER §7: chữ mới/sửa > 6 từ là FAIL, nên hai ftip xưởng 8 từ được rút (luật 24 giờ cho chữ: Lead/Khai đổi câu được, chỉ sửa trường ftip).

### Bài dạy L1 (Game.cs) — làm gì
- Bật khi: màn 1 (idx 0), `Save.D.level == 0`, mark `t2l1` chưa có. Mark đặt ở BLAST của bài (thoát giữa chừng → chơi lại là bài mới từ bước 0). Người đã qua L1 (level ≥ 1) hay đã xong bài: không dạy. Settings "Restart from Level 1" xoá cả hai → thấy lại bài.
- `LessonStart()` ở EnterPlan kiểm plan (0 và 1 cùng cột B, 2 ở cột khác): sai thì LogWarning, không có bài (màn chơi như thường).
- Bước (mỗi bước một dòng ≤ 4 chữ, tay + vòng của Tutor):
  0 "Tap to place TNT!" vòng ở cột B (plan 0, web (−9.80, 1.75, 10.20)) → 1 "Tap again for ×2!" vòng trên TNT 1 → (2) nếu mặt C chưa quay về camera: viên "Swipe to turn" (Moment), không vòng, **không hẹn giờ**, tới khi camera đứng yên 0.3 s với mặt C dot > 0.2 → 3 "One more TNT!" vòng ở mặt C đang quay về camera (mặt z− (−4.10, 1.75, −15.48) của plan, hoặc mặt x− (−4.475, 1.75, −15.10) tính từ tâm toà C) → 4 "Tap BLAST!" (dim tắt, BLAST sáng + glow) → BLAST → về Plan: viên "Your turn!" trên dock (`YourTurnT` 1.6 s hoặc tới lần chạm đầu), rồi hết chữ.
  Bước 3 về lại 2 nếu người chơi quay ngược (dot < −0.2 trong 0.3 s).
- Trong bài (bước 0–4): chạm trong vòng (bán kính + 16 pt) đặt đúng quả của bước (bước 1 chồng lên TNT 1, kể cả chạm trúng hình TNT); chạm chỗ khác không đặt gì (DullTap trên toà; chạm đúp nền trống 0.6 s / 40 px = đặt lại khung). Kéo xoay, chụm zoom tự do. BLAST xám tới bước 4.
- Analytics `tutorial_step`: `l1_place`, `l1_x2`, `l1_swipe` (chỉ khi hiện), `l1_more`, `l1_blast`, `l1_done`*, `l1_turn`*.
- L2 / L3: không còn bài (IntroDef `rotate` bỏ, `AgainOn` tắt, không dòng dock, không toast). "Blast again!" ở L10–14 (IntroDef `steps`) giữ. Thẻ vật liệu / booster giữ.

### Kế hoạch lượt build (Unity MCP)
1. `refresh_unity` (force) + Console 0 lỗi; **khởi động lại Play** (App giữ màn đã đọc lúc mở).
2. Khung: góc Plan mở màn 1080×1920, L1 và L2: toà chính + mọi khối tính điểm trong x 0.05–0.95, y 0.10–0.90 (C của L1 khuất sau chùa lớn là chủ ý, vẫn phải nằm trong khung). Ghi số.
3. `u361.cs` (execute_code đọc file, như `bench-loader-reflection`): danh sách mặc định (new 1080 r/l, 1320 r/l, new 1080 r/l với seed 5/6 = vai mới chơi tiếp tới thắng, quit:1..4, reopen, won, l2, l3) → `/tmp/cbm/u361.txt` "OK n"; ảnh `/tmp/cbm/u361-<job>-<n>.png` mỗi bước. Soi: dấu "×" hiện đúng (LilitaOne), viên "Your turn!" trên dock không che số TNT / BLAST, vòng ở mặt C đúng phía sau khi kéo trái và kéo phải.
4. Số của vé: "% còn 20–35 sau bài dạy" — xưởng đo 18,7–20,4 (phiếu U1 §6). Bench ghi `meter` riêng (dòng có thể FAIL vì số của màn, không phải code): báo Lead, không sửa màn ở lượt build.
5. Phiếu U1 §6 "còn phải đo": 6 ván vai mới sau bài dạy có mảnh vỡ thật → chính là job `new:…:<seed>` (thêm seed 1–4 nếu cần đủ 6: `/tmp/cbm/u361-jobs.txt`).
6. TESTER: L1 10 lượt 3 vai (màn + bài mới), L2 10 lượt (màn mới), L3 đi qua 1 lần (chỉ bớt chữ).
7. Hồi quy: `u217.cs` (job l1 mới), `u360.cs` (lv:1 dùng L1 mới, đặt `t2l1`: đo luật chạm, không phải bài), `uxtour.cs` (đặt sẵn `t2l1`). **Bench cũ không còn đúng (đừng chạy, hoặc FAIL là dự tính):** `u292.cs`, `u352.cs` (bài L1 cũ), `u295.cs` (vuốt L2/L3), `u310.cs` (tay L2 cũ, bật `AgainOn`).

### Để Lead xem
(a) 20–35 % của vé vs 18,7–20,4 % đo ở trạm. (b) Hai ftip rút (L1, L2) — đổi câu thì chỉ sửa trường ftip. (c) Bước vuốt không hẹn giờ (viên ở đó tới khi xoay). (d) Người ở level 0 đã xong bài cũ (`t2l1`) không thấy bài mới. (e) L3 ftip "Big buildings: fill the ground floor with TNT." 8 từ là chữ cũ (cảnh báo, không đổi).
(f) **U-301 bị relay chặn 22:47 (FAIL 5 lần, `7eaef7e6`)**: theo luật 18/12 không làm tiếp. L90 sửa ftip đã sẵn ở `5a64b11e` (JSON xưởng 2f74b5a1 chỉ đổi ftip "Iron: break two neighbour legs.", sha256 25ccd339, `.meta` GUID 7e7f04c7), đã revert `081ab879`: Khai gỡ chặn thì `git cherry-pick 5a64b11e`. L77-crate2 (ba7ca771) và L60-citadel2 (6ccca5cf) Lead cho gộp "cùng U-361" (22:37) nhưng cũng là U-301: **chưa đưa vào**. Thứ tự Siêu khó Lead 22:55 chờ Cascade b2. Nguồn xưởng `wt-levels5` `lv/L90t.js` / `L90k.js` còn ftip 7 từ.

## 2027-01-02 PREP (02/01 23:0x–23:3x, tiếp): **U-364** công tắc `Sim.fragEvictMode` (TẮT) + bench `u364.cs`; **U-365** (b) bench `u365.cs` — chưa chạy trong Unity
`prepcc.sh` OK (Assets 4 cấu hình, Editor, bench `u364` / `u365` C# 6). Mỗi commit gỡ riêng được (`sep3.sh`).

### U-364 — `e96d7fba` (Sim.cs, mặc định 0 = y như cũ) + `c84b76f9` (bench)
- **Đọc code (chưa đo, vé dặn "kiểm trước"):** Ball đánh bằng cause "blast" (`SweepHit` → `Damage` → `FailMember` → `Fragment`). Tấm mái `g7uRoofK` 13 × 1,17 × 7 m ra 4 mảnh (fragCap 4), 3 tấm mỗi nhà → 12 mảnh nằm trên trần thép `a1mdB` (y 10,3, steel, armor 0.7) — khớp notes-gemini 338. L10 `maxFrag` 60, `BallMaxKills` 40 / cú, tới 4 mảnh / khối → ngân sách hết trong một cú. Thiếu chỗ: `FreeFragSlots` lượt 1 đuổi mảnh nằm yên > 1 s, **cũ nhất trước** (mảnh mái cú 1), CityBackdrop `HandleEvictedVisual` case 3 (có khối sống đỡ bên dưới) cho tan 0,48 s; lượt 2 mọi mảnh > 1 s; vẫn thiếu thì khối "blast" hoá bụi (`RemoveBody`, bóng ma tan), khối "impact" giữ làm một thân rubble. Mảnh mái cú 2 nằm yên trên trần N rất nhanh, qua 1 s là thành ứng viên khi khối khác còn vỡ tiếp → khớp "cả mái M và N biến mất trong ≤ 1,4 s".
- **Mode 1:** cùng tập ứng viên của mode 0 (mảnh > 1 s hoặc không còn thân), cùng số mảnh đuổi, cùng `maxFrag`, không đổi luật bụi / rubble; chỉ xếp theo cái mắt mất: không thân → nằm yên trên đất (đáy ≤ `L.groundY` + 0,4 m, đúng ngưỡng case 1 của CityBackdrop: nướng vào đống đổ tĩnh, vẫn thấy) → đang bay (rơi tiếp kiểu chỉ-nhìn rồi nướng) → nằm yên trên cao (tan); cùng hạng: kính trước, cũ trước. `Score` chỉ đọc `blocks` (không đọc mảnh) nên điểm không đổi trực tiếp; vật lý có thể khác ở một chỗ: mode 1 có thể đuổi một mảnh đang bay trước một mảnh nằm yên trên cao (mode 0 ngược lại), mảnh bay có va chạm và vào phép "đã yên" → phải đo.
- **Kế hoạch lượt build:**
  1. `u364.cs` danh sách mặc định (mode 0 / 1: ret → i101 ở 1080 có ảnh `m0` / `m1`, lặp không ảnh, 1320 ret → ret, i101 → ret) → `/tmp/cbm/u364.txt`; mỗi cú: `hit@` (giây từ lúc bấm tới lúc chạm), `kills`, `ev G/A/E` (và riêng mái), `dust` (và riêng tấm mái), `peak`/60, `ms` mean/max, mái `M a+b N c+d` (tấm còn + mảnh còn) ở `@0.7 @1.4 @2.6`.
  2. **Mode 0 phải tái hiện lỗi** (cú 2: `roof E` > 0, `@1.4` mái còn ít). Không tái hiện thì KHÔNG sửa, báo Lead kèm số.
  3. Mode 1 đạt khi: cú 2 `roof E` = 0, mảnh mái còn ở cả ba mốc (ảnh `m1` soi 1:1: rơi / nằm tự nhiên), `peak` ≤ 60, `ms` không tệ hơn mode 0 quá nhiễu, `end` / phase như mode 0 ± nhiễu.
  4. Lời giải + bot L10 hai mode: execute_code `CityBlast.Sim.fragEvictMode = 0;` (rồi `= 1;`, static giữ qua các lần gọi) trước `play.cs` L10:P ×3 và bot (`u301blind.cs` L10 hoặc BotBench 18 ván) → bảng so.
  5. Đạt → MỘT commit riêng đổi mặc định `fragEvictMode = 1` (một dòng) + số vào report. Không đạt → để 0, báo Lead: phương án còn lại ở phần nhìn (case 3 của CityBackdrop, vùng Gemini) hoặc luật bụi. Không đụng màu mái (U-353).

### U-365 — (a) đã xong ở `5d9bbafb`; (b) `fed29184` bench `u365.cs`
- `shoot <tag> [pos…]` (Play): L1 L5 L10 L12 L44 mặc định, Plan, camera yên 0,5 s, render Camera.main vào 1080×1920 (chỉ khung 3D) → `/tmp/cbm/u365/<tag>/L<pos>.png`. `cmp <A> <B> [pos…] [thr=12]`: % điểm ảnh lệch > 12, màu vùng đổi A → B, khung vùng đổi, mặt nạ PNG.
- Lượt build (nếu kịp): `shoot base`, `shoot base2` (cùng bản) rồi `cmp base base2` = nền nhiễu, ghi số vào report. Commit đụng `Resources/Shaders` sau này: quy trình A/B ở đầu file.
