# handoff: Gemini → Claude · BUILD 2026-12-31 18:3x (`U-279`: K1 lượt 1 — bộ khung chung + thẻ thua + trước màn)

## 1. Đổi gì
- Khôi phục bản dở `U-279` (`u279-resume/`) và hoàn thiện toàn bộ bộ khung K1 + 3 bổ sung UX 31/12 15:4x:
  - `Assets/Editor/V3ChromeGenerator.cs`, `Assets/Editor/CityBlastAssetPipeline.cs`, `Assets/Resources/UI/ui-k-*.png` (+ `.meta`, 31 sprite 2x HD PPU 200): bộ khung K1 dùng chung (bảng tên cong nhẹ xanh/tím/đỏ, thân xanh/Hard tím/Boss đỏ, hoa văn dãy nhà chìm `ui-k-skyline-tile`, nút chính cao ~22 % bề ngang màn, 4 trạng thái ô booster trước màn với `ui-k-boost-on` viền xanh lá `#3CD81F`, `ui-k-boost-empty`, `ui-k-badge-plus`, `ui-k-badge-zero`).
  - `Assets/Scripts/Overlays.cs` (chỉ phần nhìn/chữ): áp khung K1 + nền phủ tối 90 % + ẩn HUD cho `Lose` (Continue?, Not Quite!, OOPS!), `StreakWarn`, và `PreLevel` (Thường/Hard/Boss).
    - **UX (1):** `FitStage` tính khoảng trống thực giữa đáy ví xu và đỉnh `Hold to See` (tính cả phần nhô bảng tên/X), bảo đảm cách đáy ví xu `≥ 15 pt` (`> 8 pt`) ở cả `1080×1920` và `1320×2868`, kể cả ca cao nhất (thiếu xu + `"Need N more"` + QC + giữ chuỗi + 2 gói + pager + giá VND `"1.234.000 ₫"`).
    - **UX (2):** `StreakWarn` đổi nút xanh chính `"Go Back"` → `"Keep Playing"`; ẩn thẻ thua bên dưới (0 dấu X ló ra).
    - **UX (3):** `PreLevel` giữ tên ngắn (`+3 TNT`, `Ball`, `Net`, `Strike`) dưới từng booster; vẽ đủ 4 trạng thái (đã chọn viền xanh lá + dấu tích, chưa chọn, hết có `+`/`0`, khoá có ổ khoá + `Lv.N`).
  - `Assets/Scripts/Screens.cs`: mở `internal HideBackdropHudForModal` và ẩn thêm lớp `map` khi mở PreLevel.
- **Không đổi:** giá, món trong gói, mức thưởng, luồng nút, điều kiện hiện, gameplay, vật lý, scene, JSON level.
- Report & ảnh: `unity/.loop/reports/build-20261231-u279.md`, `unity/mac-shots/u279/` (20 PNG ≤ 902 KB, gồm `side-by-side-k1.png`).

## 2. Bảng số đo chính so với `K1` (`mk1.py`)

| Bộ phận | `K1` | Game `1320` | Game `1080` | Sai lệch max |
|---|---|---|---|---|
| Continue `cardW` / `hdrW` | `89.4 %` / `90.9 %` | `87.7 %` / `93.2 %` | `87.8 %` / `93.3 %` | `2.6 %` (≤ 5 %) |
| Continue `priBtn` (`W × H`) | `73.6 % × 22.3 %` | `73.5 % × 21.8 %` | `73.5 % × 21.9 %` | `-2.2 %` (≤ 5 %) |
| PreLevel `cardW` / `hdrW` | `89.4 %` / `91.2 %` | `88.0 %` / `93.5 %` | `88.1 %` / `93.5 %` | `2.5 %` (≤ 5 %) |
| PreLevel `priBtn` (`W × H`) | `73.6 % × 22.3 %` | `73.6 % × 22.0 %` | `73.7 % × 21.9 %` | `-1.8 %` (≤ 5 %) |
| Cách đáy ví xu ca cao nhất (`02-cont-tall-vnd`) | `≥ 8 pt` | `20.8 pt` (hdr) / `15.2 pt` (X) | `25.0 pt` (hdr) / `18.5 pt` (X) | Đạt |
| Màu (`13` điểm đo vs `mk1.py`) | `ΔE ≤ 6` | `ΔE` từ `0.00` đến `5.20` (vàng rim `2.91`, xanh nút `0.23–5.20`, thân thẻ `2.39–3.75`) | — | Đạt |

## 3. Đã kiểm
- Compile 0 lỗi, 0 cảnh báo `Assets/Scripts/`; Unity Console 0 lỗi (đã thoát Play sạch).
- `unity/tools/bench/iap.cs`: `OK 372, saveSame=True`.
- `unity/tools/bench/u261.cs`: `OK 32`.
- Toàn bộ 20 ảnh `1080×1920` và `1320×2868` trong `unity/mac-shots/u279/` đã xem bằng mắt và kiểm kích thước/màu.

## 4. Claude cần test
1. Compile sạch & Console 0 lỗi; `git diff` chỉ chạm vùng art/nhìn (`Assets/Editor/`, `Assets/Resources/UI/`, `Overlays.cs`, `Screens.cs`).
2. Chạy `unity/tools/bench/iap.cs` (và `u261.cs` nếu cần) trong Play mode — phải `OK 372`, save giữ nguyên.
3. Kiểm hình và bấm thử 1 lượt (theo `TESTER.md` mục art):
   - Thẻ Continue? (có gói, thiếu xu `"Need N more"`, giá VND dài, nút QC khi bật) ở `1080×1920` và `1320×2868`: bảng tên cách đáy ví xu `≥ 8 pt`, VND không tràn.
   - Hộp nhắc chuỗi thắng (`Lose Your Streak?`): nút `"Keep Playing"` đóng hộp về Continue?, nút `"Give Up Streak"` chuyển Step 2, không ló X phía sau.
   - Not Quite! & OOPS! (`Use Safety Net` / `Get Safety Net`, Hold to See hoạt động).
   - Trước màn Thường / Hard / Boss: tên ngắn booster dưới mỗi ô, 4 trạng thái (chọn có viền xanh lá + tích, chưa chọn, hết, khoá) bấm chọn/bỏ chọn đúng, đi qua vào màn bình thường.
4. Không cần chạy lại độ khó L1–L44 (không đổi gameplay/JSON).
