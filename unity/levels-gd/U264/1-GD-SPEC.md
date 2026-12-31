# U-264 · Kính che lõi · phiếu cơ chế + L43 (dạy) + L45 (dùng) + L50 Boss (PREP 285, 31/12)

Khai duyệt 30/12 23:0x (QĐ 6, `PLAN-1.1.md`: "kính che lõi 43"). Việc này **chỉ PREP** cho tới khi bản thử web đạt; phiếu này là bước 1.
Không HP ẩn, không luật nổ mới: kính là **khối vật lý thật** (vật liệu `glass` đã có, hp 14, bond glass) đặt **cách lõi một khe**, vẽ
**trong suốt** để người chơi thấy lõi phía sau. Chạm vào kính thì TNT nằm trên kính (đúng luật chạm U-122: mặt vẽ gần nhất), nổ đợt 1
làm kính vỡ, đợt 2 mới đặt được lên lõi. Bài học tự thấy, không nói trước (luật "để người chơi tự khám phá").

## 1. Cơ chế (số từ code hiện có)
- Nổ (Unity `Sim.Boom` = web `blast()`): sát thương `260 · n · (1 − d/R)^1.1`, `R = 3.8 · n^0.34` (n = số quả chồng, tối đa 6),
  `d` = khoảng tới điểm gần nhất của khối. **Không có che chắn**: kính sát lõi thì nổ trên kính vẫn phá lõi → kính phải **cách lõi một khe**.
- 1 TNT tiếp xúc trụ ≈ 210 hp (L43 T1: pierTnt 2.7 = hp 566). Sát thương lên lõi khi TNT nằm trên kính, đổi ra "số TNT tương đương"
  (khe g = mặt ngoài kính → mặt trụ):

| khe g (m) | 1 quả | chồng 2 | chồng 3 | chồng 6 |
|---|---|---|---|---|
| 2.0 | 0.54 | 1.37 | 2.26 | 5.13 |
| 2.5 | 0.38 | 1.11 | 1.91 | 4.56 |
| **3.0** | **0.22** | 0.84 | 1.57 | 4.01 |
| 3.5 | 0.08 | 0.59 | 1.23 | 3.46 |
| 4.0 | 0.00 | 0.35 | 0.90 | 2.92 |

- Kính hp 14: một quả vỡ mọi tấm kính trong 3.5 m → **1 TNT mở được ~2 ô kính** (ô 1.6–2 m).
- Chọn **g = 3.0 m, lõi pierTnt ≥ 3**: rải 1 quả/ô kính gần như không đụng lõi (0.22), chồng 3 trên kính vẫn chưa đổ lõi (1.57 < 3);
  chồng 6 trên kính thì qua được (4.0) = cách "lì" tốn gấp đôi, chấp nhận ở màn Khó.
- **Thùng đỏ** (`tank` hp 16, dmg ×2.6) cháy khi sát thương > 0.024 · 260 → mọi thùng trong **3.7 m** của 1 quả. Thùng sau kính mà khe < 3.7 m
  thì kính không che được gì → ở màn có thùng, thùng phải cách kính ≥ 4 m hoặc không đặt kính trước thùng.
- Kính phải **kín các mặt nhìn được và có mái kính trên khe**: camera nhìn từ trên (~30°) thấy trụ qua mép trên tường kính
  (`gh − g·tan30° ≈ gh − 1.7 m`). Xoay góc (vuốt) không được lộ trụ trần → vòng kính quanh cả 4 mặt (hoặc mặt hở là mặt bị toà khác che hẳn).

## 2. Việc cần làm (theo thứ tự)
### 2a. Web (`unity/tools/levelgen/g7u.js`, chỉ thêm, `city-blast/` không ghi) — PREP sau
- `g7uPilotis P.gcov = { g: 3.0, h: <cao, mặc định gh>, faces: ["x+","z+","x-","z-"], pane: 1.8, roof: 1 }`: một **sảnh kính** quanh tầng
  trệt: mỗi mặt là dãy tấm kính đứng (key mới `g7uGcov` = `Object.assign({}, MEMBERS.glass, { color: <ngọc lam nhạt> })`, dày 0.2, rộng
  `pane`), đứng trên `base` (base nới thêm `2g`), dán bond `glass` với base và với tấm bên cạnh; mái kính nằm ngang ở `y = h` phủ khe, dán
  với đỉnh tường kính. **Không dán với trụ/sàn toà** (toà đổ không bị kính níu; kính không gánh tải).
- Bộ chọn mặt `"<bid>:gcov"` (`v5Select`, như `"<bid>:x+"`) để `sol` đặt TNT lên kính đợt 1: `['tnt','G:gcov',0,i]`.
- `check.js`: đứng yên 8 s 0 link mất ở kính; lời giải 2 đợt (đợt 1 kính, đợt 2 lõi) thắng; **bài "kính chặn"**: đặt đúng lời giải lõi
  nhưng lên kính trong một đợt → lõi còn đứng (≤ 10 % toà), đo bằng probe như U-260.
- Exporter: không cần đổi (vật liệu `glass` có cờ `glass`; key mới đi theo `materials`).

### 2b. Unity (lượt build, sau khi web đạt)
- **Vẽ trong suốt** (phần nhìn → Gemini, `HybridCasualToy` hoặc shader riêng): `def.key` bắt đầu bằng `g7uGcov` → vật liệu kính trong
  (alpha 0.30–0.40, ZWrite off, renderQueue 3000, không đổ bóng, viền khung sáng để vẫn "đọc" là mặt cứng). Lõi sau kính phải đọc rõ
  ở 393 px trên iPhone Quality Medium (memory: iPhone không MSAA).
- Claude (gameplay), không thêm luật: (1) `Sim.Mat`/`TexKeyFor` không cache chung kính trong với kính đục (`cacheKey` theo key);
  (2) `CityBackdrop` cửa sổ dán mặt (dòng ~6061) bỏ qua vật liệu trong suốt — đã có; (3) `Game.Aim`: kính được vẽ → TNT nằm trên kính,
  không cần sửa; kiểm `SnapPick` không "nhảy" qua kính vào trụ (SeenAt lấy mặt vẽ gần nhất trước — đúng); (4) `Intros`: `glass` at 43
  `how = "new"`, `title = "Glass"`, `mode = "noForce"` như `steel`/`barrels` (thẻ chỉ gọi tên, không giảng); (5) mảnh kính đợt 1 còn nằm
  trong khe có thể che chạm đợt 2 (`frags` là vật che, U-142) → đo: chạm trụ đợt 2 được ≥ 9/10 lần.

## 3. L43 Fuel Yard — chỗ dạy (Thường, không thể thua vì kính)
- L43 đang PASS (`cg-good-20261230-204949`), thùng đỏ trong khoang trụ x+ của T1/T2. **Không đặt kính trước thùng** (§1: thùng cháy qua kính).
- Thùng nằm sát **cả hai** mặt nhìn được (T1 `drums` có [2.1, 4.0] ở mặt z+ và 3 thùng ở mặt x+; T2 [1.8, ±3.0] ở z+): mép thùng cách
  mặt ngoài toà ~0.2 m → kính g 3.0 cách thùng 3.2 m < 3.7 = nổ trên kính vẫn châm thùng, kính không che.
- Đề xuất: sảnh kính `P.gcov` chỉ ở **mặt z+ của T1**, **g 4.0** (kính → mép thùng 4.2 m > 3.7; lõi nhận 0.00 / chồng 3: 0.90), cao 6 m,
  mái kính. Mặt x+ (thùng) để như cũ. Người chơi bấm vào kính z+ → kính vỡ tung, trụ + thùng lộ ra; bấm x+ → chuỗi thùng như cũ.
  26 TNT, lời giải 4 → dư 22: **không thể thua vì kính**. Base T1 nới 4 m ở z+ → đo lại khung.
- Cổng: L43 ≥ 9/10 (TESTER 10–3–1, vai mới); lời giải cũ (4 quả x+) vẫn thắng đợt 1; m6phys `43:S:T1/T2` 6/6; khung Plan đo lại (base
  nới 3 m ở z+).

## 4. L45 Glass Keep — chỗ dùng (vị trí 44, Khó, 30 TNT)
- Kết cấu cũ trượt 2 lần (`reports/build-20261230-u236-L45.md`, `…-L45b.md`): sàn G xoay khi ngã do cặp trụ z+ không đối xứng → trụ hàng xa
  #5 tựa vào nhà xanh K → OOPS 13/24. Sửa cùng bản (theo gợi ý 1 của L45b):
  1. G `gx 3 → 2` (2 × 2 trụ, mỗi trụ dày hơn `pw 2.0 → 2.4`, pierTnt 3): bài "hai trụ cạnh nhau" thành **cả hàng z+** → ngã thẳng, không xoay.
  2. K dời ra sau đầu x+ (web x 11, z −2) — vẫn trong dải ngã x+ để bẫy (hàng x+) còn OOPS ≥ 5/5, nhưng không ngang hàng trụ xa.
  3. **Sảnh kính `P.gcov` quanh cả 4 mặt G**, g 3.0, cao = gh 10 m, mái kính: đợt 1 phải mở kính (2–3 quả ở mặt z+), đợt 2 dồn 3 + 3 vào
     2 trụ z+. Lời giải 3 + 6 = 9, bom còn dư cho A/B (4) → 13/30; rải 1 quả/chỗ mở kính rồi rải thân tháp thì hết bom ở 70–80 %.
- Cổng: lời giải mẫu **10/10 WIN, 0 OOPS, đo 2 lô 10** (L45b dao động lớn giữa lô); bẫy x+ 5/5 OOPS; "bom lên kính" 1 đợt → G đứng;
  đứng yên 10 s; khung Plan; m6phys mọi toà; mù 3 lượt rồi Gemini 10 lượt 3 vai: 3–5/10, thua chủ yếu 70–84 %.

## 5. Phiếu L50 Boss (Boss 50: Net + Strike + Thép + kính)
| mục | nội dung |
|---|---|
| Tên / bậc | **Harbour Crown** (tạm), Boss, vị trí 50, 34 TNT, target 0.85, keepMax 0.05 |
| Cảm giác | Tháp cảng 70 m khung thép, chân trong sảnh kính lớn; sát bên là trạm cứu hộ xanh (nhà xanh); phía trước bãi container thấp |
| Kết cấu | T `g7uPilotis` 2 × 2 trụ bê tông dày (pierTnt 3) + **khung thép** ở 2 đoạn giữa (như L38 `g7uBraced`: thép đứng, chỉ gãy khi trụ bê tông dưới gãy); sảnh kính `P.gcov` 4 mặt (g 3.0) |
| Nhà xanh | K cạnh mặt x+ của T, cách 4 m: ngã sai (x+) là OOPS → **Net** có ích nếu người chơi muốn thử bên x+ |
| Strike | Mái T có đỉnh thép nhọn: Strike vào đỉnh bẻ 1 đoạn thép trên (≈ 10–15 %, như L37–42 35–45 %) — booster phụ, không bắt buộc |
| Lời giải | đợt 1: 3 quả mở kính z+ (+ 2 quả container); đợt 2: 3 + 3 hai trụ z+ → T ngã z+ xuống bãi; đợt 3: dọn → ~14/34 |
| Bẫy | (a) bom lên kính đợt 1 mà không đợt 2 → T đứng; (b) hàng x+ → T đè K (OOPS); (c) bom vào thép → không gì (Thép 33 đã dạy) |
| Không có | thùng đỏ (tránh lẫn với kính, §1), HP ẩn, cơ chế mới ngoài kính |
| Cổng | như L45 + Net 1 lượt: K 0 OOPS khi Net bật và đánh bẫy (b); Strike đo % ghi lại; Boss: 2–4/10 thắng không booster, thua 70–84 % |
| Ảnh | Gemini vẽ concept/plan/elevation như U45 sau khi web đạt |

## 6. Rủi ro / cần Lead chọn
- L43 đã PASS: thêm kính là đụng lại một màn xong → cần đo lại 10 lượt (TESTER) và L43 sẽ bị chặn gói cứu tới khi PASS lại (PLAN-1.1).
  Phương án khác: dạy kính ở L44 Arcade Front (Thường, đã có "phá mặt trước rồi đánh lại" = cùng nhịp 2 đợt) — ít rủi ro hơn với thùng.
- Kính trong suốt là việc shader (Gemini): chưa có thì bản thử Unity dùng kính đục tạm, chỉ đo được vật lý, chưa đo được "hiểu trong 1 lần nhìn".
