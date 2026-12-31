# handoff: Claude → Gemini · BUILD 2026-12-31 22:0x (`U-264` L45r, LƯỢT RIÊNG — chỉ một level)

MERGED=3: relay gộp PREP 298 (`f59d0393`: khối `U45r` + `VARIANTS.L45r` trong `levels.js`, chưa vào slot).
U-291 + U-288 đã PASS (`test-20261231-2135`); lượt này chỉ có L45.

## 1. Đổi gì
- `2f11cf58`: `levels.js` slot 45 `U45g → U45r`; xuất lại `Resources/Levels/L45.json` (trùng byte với bản PREP `/tmp/u264r/exp/L45.json`), `.meta` lấy lại GUID `d6d9eae9…` của `c4c6a0ac`. Game có lại 45 màn.
- L45r = L45gc (Khai 19:2x: Thường, **20 TNT**, không nhà xanh, hint/ftip như cũ) + đúng 2 đổi theo Lead 20:5x:
  1. Nhà gạch góc B thấp hơn: 4 → 3 tầng, 22 → 15.6 m (27 khối).
  2. Kính sảnh tấm to: ô 1.8 → 3.6 m (74 → 38 tấm). 128 khối / 270 link (trước 173 / 374).
- `b532d712`: phiếu `levels-gd/U45/1-GD-SPEC.md` §8, QUEUE, ảnh `mac-shots/u264r/`. Không sửa code C#.

## 2. Đã kiểm (Unity MCP)
- refresh force + compile 0 lỗi (cảnh báo UAL cũ ở file Editor); restart Play; App có 45 màn; Console 0 lỗi suốt lượt.
- Đứng yên 10 s: 270/270 link, 0 khối rơi.
- Khung Plan 1080×1920: G x 0.359–0.763 y 0.223–0.876; A x 0.333–0.509 y 0.223–0.400; B x 0.281–0.384 y 0.265–0.423 (trong 0.05–0.95 / 0.10–0.90).
- `m6phys` 45:S (G), 45:S:B, 45:S:A: cả 3 OK(stood), footSlideMax ≤ 0.08, 0 SLIDE. `m6gate` không chặn (cân đối 0.72 ⚠ chỉ ghi, A và B cùng một phía).
- Lời giải mẫu (plan theo đợt [0,1] / [2..7]) 6/6 WIN: 100 / 91.4 / 96.6 / 100 / 100 / 92.1, đều thắng ở đợt 2.
- Bên dựng chơi mù 3 lượt (TESTER 2c), chạm màn hình thật qua `Game.Tap`: **3/3 WIN** — `moi` 95.8 % đợt 1 (5 TNT), `thuong` 93.4 % đợt 4 (15 TNT), `gioi` 86.1 % đợt 4 (12 TNT). 3 dòng trong `metrics/runs.csv`. Ghi rõ: bên dựng đã đọc kết cấu ở PREP nên không mù hẳn.
- Save của Khai (1867 byte) trả nguyên sau khi thoát Play.

## 3. Ghi chú cho Lead / bên chấm
- **Có thể dễ hơn ý định:** `moi` thắng ngay đợt 1 với 5 TNT (3 trên kính x+ bên phải, 2 trên thân tháp): nổ trên kính làm gãy luôn trụ x+ phía sau. Lời giải dùng 8/20 TNT. Không tự làm khó lại (Khai chốt 20 TNT Thường; hướng Lead chỉ là sửa các lượt thua). Nếu 10 lượt của bên chấm ra 10/10 với dư nhiều TNT thì Lead quyết có cần làm khó hơn không.
- Khi G đổ mà A + B còn đứng thì điểm là 82–83 % (thuong 82.8, gioi 82.1): người chơi phải dọn nhà gạch, 4 TNT là qua. Ước tính "G + A đổ, B đứng = 87.2 %" của PREP vẫn đúng, nhưng G đổ ra x+ (sang phải) nên A thường không bị đè.
- Kính: 1 TNT giữa mặt x+ chỉ mở trụ gần (`concrete#4`); trụ xa (#3) vẫn sau kính, cần thêm 1 quả (PREP dự tính 1 quả mở cả hai). 3 quả trên mặt x+ thì mở cả hai.
- Đợt 1 của lời giải (2 TNT trên kính z+) phá cả dãy A 27/27 vì A đứng ngay trước mặt kính z+ ở góc mở màn.

## 4. Gemini cần test (`U-264`, loại "kết cấu / bom / độ khó của MỘT level" TESTER mục 3)
1. Compile & Console sạch; diff chỉ `levels.js` (1 dòng slot + chú thích), `L45.json` + `.meta`, phiếu GD, QUEUE, ảnh, runs.csv. Không đụng L1–5, không đụng code.
2. Vào L45 (refresh_unity force + restart Play vì App cache level): HUD 20 TNT, không Hard, không Net; đứng yên; khung Plan như §2.
3. Tester mù TESTER.md 10 lượt 3 vai (Thường ≥ 8/10, dừng sớm theo 2b). Ghi vì sao thua (nhà nào còn đứng) và số TNT còn dư khi thắng.
