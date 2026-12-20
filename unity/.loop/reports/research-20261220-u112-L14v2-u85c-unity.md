# U-112 L14-v2 (bản thử) + U-85c bộ âm web — đo trên Unity · Claude build 20/12 20:0x–20:4x

Lượt build MERGED=5 (PREP 98–99: `0a5caf3c` U-85c, `55c76dbb` U-112, `e0561dde` phiếu L26–30, notes). Unity `6000.7.0f1`, `CityBlastU@8800f02d545ec9b8`, Game view Phone 1080×1920.

## 1. Compile
- `refresh_unity(force)` lần 1: **lỗi CS0136** `LevelData.cs:232` — tham số mới `LoadRes(string res)` trùng tên biến local `res` (kết quả web) trong cùng hàm. Sửa: đổi tên tham số → `path` (`597dc9a2`). Compile lại: **0 lỗi**; chỉ còn 4 cảnh báo UAL0010/0013 cũ ở `Assets/Editor/McpWatchdog.cs` (ngoài vùng).
- Unity sinh `.meta` cho 19 `sx_*.wav` + `L14v2.json` → đã commit (`597dc9a2`). Importer để mặc định (report Gemini §1.3 gợi ý Vorbis 0.70 — không bắt buộc, chưa đặt).
- `LevelData.Slots` không có "14v2" (vẫn 25 màn; L14.json không đổi).

## 2. U-85c — bộ âm web
- Play: `AudioMan.clips` có **19/19 clip `sx_*` là asset** (`AssetDatabase.Contains` = true, không phải clip `Synth()`), tổng 32 clip. Console 0 lỗi suốt lượt (≈ 25 lượt chơi).
- Chưa nghe bằng tai (lượt chạy không người, editor ở nền): Khai/Gemini nghe so với `run/web-sfx-u85c/demo-web-collapse-unity-mix.wav`.

## 3. Hồi quy L1–L5 (P+B, driver `execute_code`: plan của màn đặt hết đợt 1 → BLAST)

| Màn | Lượt (% · đợt) | Thắng Đ1 | Khung Plan (mọi renderer khối không phải anchor/prop) | Bond @Plan |
|---|---|---|---|---|
| L1 | 94.15, **81.70 (Đ1 thua, chưa đặt tiếp)**, 97.96, 99.15, 98.24, 97.09, 96.84, 97.65 | 7/8 | x 0.069–0.912 · y 0.222–0.789 | 254/254 |
| L2 | 96.67, 100, 99.16, 98.04 | 4/4 | x 0.099–0.846 · y 0.199–0.736 | 205/205 |
| L3 | 100, 100, 100, 99.83 | 4/4 | x 0.111–0.915 · y 0.250–0.739 | 245/245 |
| L4 | 95.70, 100, 100, 100 | 4/4 | x 0.168–0.930 · y 0.250–0.704 | 138/138 |
| L5 | 99.42, 94.08, 96.88, 99.40 | 4/4 | x 0.190–0.932 · y 0.345–0.644 | 583/583 |

- Lượt này không đổi vật lý/JSON L1–5 (chỉ âm + hàm nạp); L1 81.7 % là 1 lượt lẻ (luật: 1 lượt lẻ không tự là FAIL), 6 lượt L1 sau đều 96.8–99.2 %. Khung đo theo bounds renderer nên rộng hơn cách đo của test-1955 một chút; vẫn trong 0.05–0.95 / 0.10–0.90.

## 4. U-112 L14-v2 trên Unity (L14.json không đổi; nạp `App.data[13] = LevelData.LoadRes("Levels/L14v2")`)
- **Khung Plan:** x **0.093–0.907**, y **0.122–0.862** — PASS. **Đứng yên:** 834/834 bond tại Plan (sau ≥ 40 frame), cả 11 lượt.
- **Lời giải mẫu `solW` (E 2 → cụm x+ 2+2 → cụm x− 2+2 + W 2), 11 lượt:** **11/11 thắng**, TB **94.0 %**.
  | Lượt | Đ1 | Đ2 | Cuối |
  |---|---|---|---|
  | lô 1 (chưa log đợt) | – | – | 99.11 (Đ3), 98.60 (Đ2) |
  | r0 | 4.3 | 79.2 | 99.62 (Đ3) |
  | r1 | 7.0 | 82.1 | 91.43 (Đ3) |
  | r2 | 4.5 | 76.2 | 95.18 (Đ3) |
  | r3 | 4.3 | **87.51 thắng Đ2** | |
  | r4 | 12.7 | **88.35 thắng Đ2** | |
  | r5 | 4.3 | **87.23 thắng Đ2** | |
  | r6 | 5.8 | **90.97 thắng Đ2** | |
  | r7 | 4.2 | 82.2 | 99.81 (Đ3) |
  | ảnh | 4.3 | 81.0 | 99.57 (Đ3) |
  Web: 5.2 → 70.7 → 94.7. **Unity dễ hơn web ở đợt 2**: 4 cụm x+ (8 TNT tổng) đổ vòm 76–91 %, 5/11 lượt thắng luôn ở đợt 2 (web cần đợt 3). "skip" = 1–2 TNT đợt 3 không đặt vì khối chủ đã vỡ (không ảnh hưởng thắng).
- **Bot mù (BotBench `StartBlind("14", 10)`, bản v2, `metrics/bots-blind.csv` build `u112-L14v2`):**
  | Bot | v2 | L14 cũ (QUEUE U-112) |
  |---|---|---|
  | mới | **1/10** (đợt 1 0) · TB 27.7 % · 25.9/26 TNT | 0/10 |
  | thường | **0/10** · TB 18.6 % · 26/26 TNT | 0/10 |
  | giỏi | **10/10** (**đợt 1 9/10**) · TB 97.4 % · 12.1 TNT | 10/10 |
  Chưa đạt đích U-112 (dải H 30–50 % chung, người mới có cửa): mới/thường gần như không thắng, giỏi thắng quá dễ.
- **Rò "cụm bị che" ở góc xoay 180°:** giỏi thắng đợt 1 bằng **11 TNT ở view 2 (xoay 180°)** (`bots-runs.csv`: `"11v2=100"`, `"11v2=91"`, `"11v2=99"` …). Bản web kiểm occ45 ở 2 dấu góc; Unity có 4 góc chéo và **z Unity = −z JSON** nên chong chóng đổi chiều: nghi ở góc 180° (Unity) một/hai cụm lộ qua khe giữa đầu dãy nhà và góc vòm. Cần ảnh từ view 2 để xác nhận (lượt sau) — nếu đúng: kéo dãy nhà chạy quá **cả hai** góc hoặc thêm khối góc che, rồi đo lại occ45 cả 4 góc (lật z).
- **Mới/thường:** 26 TNT gần hết vào dãy nhà (nhìn thấy) mà không tới cụm → 19–28 %. Hướng chỉnh (đề xuất, chưa làm): bớt 1 tầng dãy nhà (5 m) để cụm trụ lộ phần trên sau khi dãy sập, hoặc tăng stock.
- Bench thấy stock **26** (JSON `tnt 20`): BotBench cộng TNT thưởng/nâng cấp như bản chơi? — ghi lại, chưa tra.
- **Ảnh** `unity/mac-shots/u112-L14v2/` (540×960, ≤ 770 KB): `w1-plan` (Plan mở màn: 4 dãy gạch che kín đế vòm), `w1-mid`, `w2-plan`, `w2-mid`, `w3-plan` (vòm đã đổ), `w3-mid`, `result`. Chưa có video.

## 5. Công cụ đổi
- `BotBench.levelRes` / `levelResSlot` (Editor): bench một file màn thử ở slot của nó (`Stop()` đặt lại). Đặt kèm `App.data[idx]` để camera mở màn đúng bản thử.

## 6. Cuối lượt
- Edit mode, không Pause; save `blastRush.save.v2` khôi phục 835 byte `exact=True`.

## Kết luận
- Compile: sửa 1 lỗi do PREP (CS0136), giờ sạch. U-85c nối đúng (19/19 clip file). L1–L5 không hồi quy (23/24 thắng Đ1, 1 lượt lẻ L1).
- U-112 L14-v2: khung, đứng yên, lời giải mẫu đạt (11/11, TB 94.0). **Độ khó chưa đạt đích**: bot mới/thường 1/10 · 0/10, giỏi 10/10 và 9/10 ngay đợt 1 qua góc 180° → cần 1 vòng chỉnh (che góc 180°, hạ dãy nhà) trước khi đưa Khai xem.
