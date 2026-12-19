# U-83 L19/L20 trên Unity: build 20/12 01:1x–03:3x (MERGED=3, PREP 37)

## 0. Compile
`refresh_unity` force + compile: Console **0 lỗi** (chỉ cảnh báo `MCP-FOR-UNITY WebSocket` lúc nối lại). 0 đổi C#.
Đổi: `unity/tools/export-levels.js` (tuỳ chọn `shoveAll`), `levels.js` L20, `L20.json` xuất lại. L19: thử 2 bản, **trả lại hết** (bản PREP 37 giữ nguyên).

## 1. Driver
P+B Play thật, Phone 1080×1920, Unity ở trước: `App.PlayLevel(idx, true, true)` → chờ `Plan` 1.5 s → `Game.PlacePlan()` (reflection) → (`netOn = true` nếu đo có Net) → `Game.Blast()` → chờ `Done` / sang đợt 2 → `Sim.Score/Collateral`.
Driver viết lại (history `execute_code` trống). ⚠ `SessionState drv_*` còn giá trị cũ của lượt trước (L17, 20 lượt): đặt lại trước khi chạy.
Bài sai L20: `Game.Place` 4 TNT vào trụ giữa mặt trước (Unity z −5.65, phía trường) mỗi tháp.
Save gốc 835 byte chép `/tmp/cb-save-bak-0110.json`, đã khôi phục khớp 100 %.

## 2. L20 Twin Spire Minster
| Bản | Lượt | Thắng | OOPS | Ghi chú |
|---|---|---|---|---|
| PREP 37 (W shove 4, chỉ deck) | 10 | **2/10** | 7 + 1 | K 9–100 % |
| hack JSON: shove 4 cho cả tháp | 6 | 4/6 | 2 | |
| hack JSON: shove 6 cả tháp | 10 | 8/10 | 2 (62 / 76 %) | |
| **Chốt: shove 6 + `shoveAll` + trường z 14.5 → 16, pad r 19** | 10 | **10/10** | 0 | **TB 99.4 %** (98.0–100), K 0 % ×8, 2.2 % ×2, thắng ngay Đ1 |
| ↳ bài sai: 4 TNT mặt trước mỗi tháp | 5 | 0/5 | **5/5 OOPS** | K 87–98 %, 47.7–47.9 % |

- **Chẩn đoán:** tháp 46 m không ngã cả khối mà sụp tại chỗ (đo tâm các khối y 12/20/28 theo `gameT`: rơi gần thẳng, ngả +z nhẹ). Phần đầu tháp (y 29–35, tầng chuông) và mấy khối cột sau đổ ngược về z− Unity, rơi lên trường (z −13…−16). `shove` chỉ đẩy **1 deck ở y 5.7 m** (nhóm web lấy deck tầng 0), nên gần như không tác dụng lên thân tháp.
- **Sửa (`export-levels.js`):** spec base `shoveAll: 1` thì nhóm xuất cho Unity thêm mọi khối của toà nằm cao hơn deck vào `decks` (W1/W2: 1 → 46). Web không đọc danh sách này, sim web giữ nguyên. Tác dụng phụ trên Unity: luật "no stubs" xem `decks` còn đứng thì giữ trụ, vô hại ở đây.
  Lệch web↔Unity có chủ đích, chỉ cho màn bật `shoveAll` (đang có L20). Cần Lead xem có chấp nhận không (M0 "physics như web").
- Web bản chốt: `check.js` 0 fail (far 18.7, pad 19), plan 97.1 %, `spread.js` 10: **TB 96.4 min 95.1**.
- Khung Plan mở màn (Phone 1080×1920, bounds renderer): mọi khối x **0.108–0.874**, y **0.143–0.857**; trường x 0.108–0.327 y 0.143–0.375. Đạt. Ảnh `mac-shots/u83-L20/L20-k16-plan.png`.

## 3. L19 Granary Wharf: chưa đạt, đã trả lại bản PREP 37
| Bản | Net | Lượt | Thắng | OOPS (K) |
|---|---|---|---|---|
| PREP 37 (T shove 4, T z −4.5) | không | 8 (dừng) | 2/8 | 5 (39–97 %), 1 timeout 61.5 % |
| + T shove 6 + `shoveAll` | không | 10 (4 + 6) | 1/10 | 9 (42–94 %) |
| + T shove 6 + `shoveAll` | **có** | 9 | **3/9** | 6 (39–87 %) |
| + kho W1/W2 ns 3 → 2 (15 m), `shoveAll` | **có** | 10 | **3/10** | 7 (6.5 ×3, 26, 42, 58, 74 %) |

- Đo vị trí cuối: **không khối nào của T/W nằm trên nền trường** khi OOPS, nhưng K hỏng 40–90 % (hỏng = chết hoặc dời > 0.9 m). Vậy trường bị **đẩy/xô** (kho ngã sát cạnh, khe chỉ ~3 m) hoặc trúng mảnh vỡ (`frags`, driver chưa đếm). Net (rào 2.4 m) không cứu → không phải mảnh bay thấp.
- Hạ kho xuống 15 m làm OOPS nhẹ hơn (3/7 lượt OOPS chỉ sượt 6.5 %) nhưng chưa đủ.
- Hướng lượt sau (mỗi bản ≥ 10 lượt có Net): (a) **trường ra xa kho**: K z 6 → 8.5 cùng ns 2 (lượt 19/12 thử z 8.5 với kho 19 m: 1/5); (b) đếm `frags` trong vùng K + đo K dời theo hướng nào để biết bị xô hay bị đập; (c) nếu kho tự đổ về K: `shove` kho (`'*'`) theo hướng x+ hoặc đổi kho `brittle` → không giòn. Không đạt sau 2 lượt → NEEDS_REVIEW concept L19 (bài Net cần mảnh bay, không phải toà đổ).

## 4. Còn lại
- L17: chưa đo bài sai T:z+ và đường −z (việc lượt trước). L18: đợt dự phòng driver. Không làm lượt này.
