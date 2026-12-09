# L44 Glass Spine: lõi đọc qua kính (Level Art, 09/12 21:30)
Bản: next ed59bea (Level, SH, 24 TNT). Vấn đề (AI tester): khó TÌM lõi; TNT rải lên bệ / kính trước, thua 23–28 %.

| | Trước | Sau (lvart, chỉ nhìn) |
|---|---|---|
| Lõi | 4 cột bê tông 1,5 m ở (±1,7; ±1,7), từ đất lên mái, nằm sau kính và trong bệ → không thấy | mặt phố có một "xương sống" bê tông xám `#5A6068` rộng bằng lõi (4,6 m) + 2 viền kem, từ mái xuống tới đất qua mặt bệ |
| Cách gắn | — | mỗi tầng lõi một đoạn, gắn vào chính cột lõi tầng đó → đoạn nào cũng đổ cùng lõi |

Đây là thể hiện kết cấu thật (lõi bê tông lộ ra mặt tiền, đúng tên "Glass Spine"), không phải gợi ý giao diện, giống dải sọc chân trụ L50 và đổi tông chân L49.
`lv44-before-after.png` (trái trước / phải sau). Vật lý: lvart bật / tắt: spawn 2a9dc6eab342, rest 32d8c6cd500b; 58/58 màn bật = tắt.
Đo lại AI tester (tỉ lệ thắng lần đầu, chỗ đặt TNT đầu tiên) là việc của Level.

## Vòng 2 (23:40, Lead: AI tester @25: 0/3, ném vào dải ở tầng 2–6 → +0 %; dải suốt chiều cao DẠY SAI)
- Dải lõi giờ **chỉ ở mặt bệ** (các tầng lõi nằm trong bệ, chỗ duy nhất tính); phía trên trở về kính như cũ. `lv44-spine-podium-only.png` (trái trước / phải sau).
- Vết nứt / thép của Level (`wslv-lane-d.js` strip(): rcDecor trên mảnh màu `#5A6068`) vẫn gắn lên 2 đoạn dải ở bệ (`__blast.rcStripN` = 2).
- **Phóng cỡ mark: không làm được trong lvart.** Cỡ mark nằm trong `src/levels6/patch/v14-monument.js` `M14.api.rcDecor` (vết nứt dài cố định 1,0–2,2 m, mảng bong 0,84 w × 1,7 m); bề ngang w do `wslv-lane-d.js` truyền (= bề ngang dải × 0,8, tối đa 3,7 m). Đề xuất cho Level: thêm hệ số cỡ (vd `o.k = 1.8`) nhân su / sv / v trong rcDecor chỉ khi gọi từ lane D, hoặc truyền w = bề ngang dải × 1,0 (+25 %, chỉ bề ngang).
- Vật lý: bật = tắt (2a9dc6eab342 / 32d8c6cd500b); 58/58 màn bật = tắt.
