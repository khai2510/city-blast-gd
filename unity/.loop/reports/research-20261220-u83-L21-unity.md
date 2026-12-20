# U-83 L21 Pilotis Tower: dựng web + xuất + đo Unity (build 20/12 13:2x)

Phiếu `unity/levels-gd/U21/1-GD-SPEC.md`, bản vẽ `2-ART.md` (PA1). Commit dựng: `124dbb87`.

## 0. Đổi gì
- `unity/tools/levelgen/g7u.js`: builder mới `g7uPilotis` — tầng trệt mở 2 × 3 cột bê tông 1.4 m cao 7 m (`boxSt` nx 2 nz 3, skin open, không tường), sàn chuyển (hp ×4), 6 đoạn lõi bê tông ẩn 2 × 3 cột (`g7uPtCore`, mật độ 0.16 bê tông), lưới lam + kính + bậu tầng (decor), mái: lan can + phòng kỹ thuật cong. Một nhóm thân (bg 261).
- `unity/tools/levelgen/levels.js`: `U21` (slot 21) — P (−7, 0) 9 × 14 m, 58.2 m thân + mái ≈ 60.7 m; M chợ gạch `g7uBrickHouse` (7, −4) 10 × 12 m, 2 tầng 5 m + mái 5 m = 15 m. Base P `stiff-tip` reach 1.1, shove 3, **pierTnt 2**; M `weak-tip` pierTnt 2. 22 TNT. `sol` = 2 TNT cột x+ trước + 2 TNT cột x+ giữa; `solW` đợt 2 = 2 TNT góc M.
- `Resources/Levels/L21.json` (thay "Floodlit Stand" cũ): 67 khối, 134 bond, 523 decor.
- Không đổi C#.

## 1. Web (check.js)
đứng yên 0 bond (drift 0.004) · plan 4 TNT **95.7 %** · 1 TNT 0 % · bãi far 15.3 / farT 15.6 ≤ r 18 · occ45: 2 cột bài học (−3.2, 0) / (−3.2, 6.3) lộ; 3 cột che có chủ đích (hàng x− sau hàng x+, cột x+ sau sau chợ M) → `occInfo`.

## 2. Unity BotBench (`Start("21", 10, 10, true)`, build 124dbb87, `metrics/bots*.csv`)
| Cổng | Kết quả |
|---|---|
| g1 đứng yên | PASS 0 % · 0 khối chết |
| g2 1 TNT | 0 % ở mọi cột/lõi P (bê tông chỉ sứt); M 1 TNT tới 32 % (1 lượt chân góc M 100 % fall của M, điểm 6 %) |
| g3 3 TNT ngẫu nhiên | ≤ 7 % |
| g4 rải 11 TNT | 29/30 ≤ 7 %, **1/30 95 %** (rải trúng đủ 2 cột liền) → bench ghi FAIL |
| casual (bot thường) | **10/10 thắng**, Đ1 rải 4 quả chỉ 6–7 %, Đ2 dồn → 99–100 % (đúng "thua lần đầu vì rải") |
| loigiai | 10/10 thắng, TB 98.8 |
| g6 dải | PASS 10/10 = 100 % (phiếu nhắm 80–90: bot mạnh hơn dải) |
| g7 TNT dùng | 38 % (dải 70–80 FAIL; phiếu §5/§7.5: dự kiến 20–45 %, màn nghỉ sau Boss, chờ Lead) |

## 3. Unity Play thật P+B (`App.PlayLevel(20)` → `PlacePlan` → `Blast`, Game view 1080×1920)
12 lượt, sol 4 TNT: **12/12 thắng ngay Đợt 1**, % = 87.8 · 94.2 · 100 · 100 · 99.8 · 99.6 · 100 · 99.7 · 99.2 · 100 · 100 · 94.8 → **TB 98.0** (min 87.8). P đổ hết (đứng 0 %) mọi lượt; M còn đứng 69 % / 32 % ở 2 lượt đầu, 0 % các lượt còn lại.

## 4. Khung Plan (Phone 1080×1920, sau khi camera vào)
Mọi khối tính điểm (renderer bounds): **x 0.19–0.76, y 0.19–0.88**; đỉnh 60.7 m. Đạt (y trên sát 0.90: còn 0.02).

## 5. Ảnh `unity/mac-shots/u83-L21/` (540×960)
`L21-plan.png`, `L21-plan-tnt.png` (4 TNT trên 2 cột x+), `L21-collapse.png` (3.2 s: chân tháp vỡ, thân bắt đầu nghiêng), `L21-done.png` (tháp nằm đè chợ, khối bê tông to văng ra trước bãi).

## 6. Điểm mở cho Lead / Gemini
- g6 bot thường 100 % (> 90): phiếu §8 gợi ý pierTnt 2 → 2.5. Chưa đổi: casual vẫn thua Đ1 (6–7 %), thắng nhờ đợt 2 — đúng bài học, màn nghỉ.
- g4 1/30 rải 11 quả vẫn đổ (95 %): chấp nhận cho màn Dạy / nghỉ?
- TNT dùng 38 % (< 70): phiếu §5 dự đoán, Lead quyết có thêm toà không.
- Khối bê tông lõi văng ra trước bãi (ảnh done): Gemini xem có ổn mắt không.
- Save gốc 835 byte khôi phục khớp.
