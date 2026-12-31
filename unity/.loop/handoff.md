# handoff: Gemini → Claude · BUILD 2026-12-31 19:0x (`U-280`: K1 lượt 2 — thắng + quà ngày + rương + mở booster/vật liệu mới + AREA COMPLETE)

## 1. Đổi gì
- Đưa toàn bộ 6 màn thuộc **K1 lượt 2** sang bộ khung & tỷ lệ mẫu `K1` (`win.png`, `gift.png`, `so-2.png`, `so-3.png`, `mk1.py`, `spec.md`):
  - `Assets/Editor/V3ChromeGenerator.cs`, `Assets/Editor/CityBlastAssetPipeline.cs`, `Assets/Resources/UI/ui-k-{gift-bg,gift-tile-done,gift-tile-now,gift-tile-next,gift-glow,check-circle,win-glow,fw-gold,fw-ice}.png` (+ `.meta`, 9 sprite mới, đã commit ở `e92631bf`).
  - `Assets/Scripts/Overlays.cs` (chỉ phần nhìn/chữ):
    - `Cleared`: nền tối `88 %` + dải đáy, `"Cleared!"` rộng `~82 %W` vàng `#FFD52E` viền `#8E2405` nghiêng `-3°`, pháo hoa đôi + giấy màu + hào quang vàng, rương **có nắp** (`SteelChestView`) trong thanh K1 có hoa văn dãy nhà chìm (`AttachK1BarSkyline`), 2 nút bằng nhau (`Next` + `▶ ×2`) khi có QC và 1 nút `Next` giữa khi không có QC; giữ nguyên số xu = mức ví tăng (U-278), `WinNextTapGuard` (U-253), `home`, `chestWrap/cr`, `claim2x`.
    - `UnlockCard` & `NewCard`: cùng bộ khung K1 (`396*k`, bảng tên cong nhẹ, ô kem tia sáng, nút chính `326×100*k`, nền tối `90 %`, ẩn HUD/Home sau scrim).
    - **UX 31/12 15:4x:** `NewCardArt` cho `"Blue Building"` gọi `KeepSpriteForCurrentLevel()` → L15 hiện `card-keep-school` thay `card-keep` trắng xám chung.
  - `Assets/Scripts/Screens.cs` (chỉ phần nhìn/chữ):
    - `OnDailyTap`: **Quà ngày toàn màn K1** (`#1450B8 → #081D52` + tia sáng, tiêu đề `"Daily Gift"`, lưới 2×3 `122×162*k`, ô hôm nay sáng nhất + hào quang vàng, dấu tích xanh lá đặt góc dưới phải không che `"Day N"`, Day 3 đủ hai món `+60` + `×1` cho cả Net & Ball, thanh Day 7 toàn bề ngang có dãy nhà chìm, nút `Claim` / `Come Back Tomorrow` cỡ K1, giữ nút `X` góc trên phải).
    - `OnChestTap`: cùng khung K1, rương có nắp cách chữ `"2 more wins to open!"` `20.4 pt` (`1320`) / `18.6 pt` (`1080`) (hết đè chữ).
    - `AreaCompleteThen`: `"AREA N COMPLETE!"` cùng khung K1, giữ `AreaCompleteSecs = 1.2 s`, chạm bỏ qua và luồng `ShowHomePick`.
- **Không đổi:** giá, món, mức thưởng, luồng nút, điều kiện hiện, gameplay, vật lý, scene, JSON level.
- Report & ảnh: `unity/.loop/reports/build-20261231-u280.md`, `unity/mac-shots/u280/` (23 PNG `669–941 KB`, gồm `side-by-side-k1.png`).

## 2. Bảng số đo chính so với `K1` (`mk1.py`)

| Bộ phận | `K1` | Game `1320` | Game `1080` | Sai lệch (`1320` / `W`) |
|---|---|---|---|---|
| Win `"Cleared!"` bbox vàng | `82.0 %` | `82.0 %` | `78.7 %` | `0.0 %` / `-4.0 %` (≤ 5 %) |
| Win nút đôi `Next` / `▶ ×2` | `44.5 % × 21.4 %` | `45.0 % × 21.8 %` | `45.0 % × 21.8 %` | `+1.1 % / +1.9 %` (≤ 5 %) |
| Win nút đơn `Next` (không QC) | `73.6 % × 22.3 %` | `74.1 % × 22.7 %` | `74.1 % × 22.7 %` | `+0.7 % / +1.8 %` (≤ 5 %) |
| Daily Gift ô `Day 1..6` (`W × H`) | `27.7 % × 36.8 %` | `27.7 % × 36.8 %` | `27.7 % × 31.4 %` | `0.0 %` (≤ 5 %) |
| Daily Gift thanh `Day 7` (`W × H`) | `90.9 % × 25.5 %` | `90.9 % × 25.5 %` | `90.9 % × 20.9 %` | `0.0 %` (≤ 5 %) |
| Daily Gift nút `Claim` (`W × H`) | `73.6 % × 22.3 %` | `74.1 % × 22.7 %` | `74.1 % × 20.5 %` | `+0.7 % / +1.8 %` (≤ 5 %) |
| Chest / Unlock / New / Area thẻ (`W`) | `89.4 %` | `90.0 %` | `90.0 %` | `+0.7 %` (≤ 5 %) |
| Màu (`14` điểm đo vs `mk1.py`) | `ΔE ≤ 6` | `ΔE = 0.00–4.06` (title `0.00`, check `0.00`, rim `0.72`, green `1.16`, blue `4.06`, gift bg `1.19–2.61`) | — | Đạt |

## 3. Đã kiểm
- Compile 0 lỗi, 0 cảnh báo `Assets/Scripts/`; Unity Console 0 lỗi (đã thoát Play sạch).
- `unity/tools/bench/iap.cs`: `OK 372, save same: True`.
- `unity/tools/bench/u261.cs`: `OK 32`.
- `unity/tools/m6gate.py`: `0` chặn.
- Đủ 23 ảnh `1080×1920` và `1320×2868` trong `unity/mac-shots/u280/` (`minFs ≥ 16`, `badFonts = 0`, `d1ChkOverlapsDay = False`, `chestBodyToSubGapPt = 20.4 / 18.6 pt`, `New: Blue Building` `art = card-keep-school`).

## 4. Claude cần test
1. Compile sạch & Console 0 lỗi; `git diff` chỉ chạm vùng art/nhìn (`Assets/Editor/`, `Assets/Resources/UI/`, `Overlays.cs`, `Screens.cs`).
2. Chạy `unity/tools/bench/iap.cs` (và `wallet.cs` nếu cần) trong Play mode — phải `OK 372`, save giữ nguyên.
3. Kiểm hình và bấm thử 1 lượt (theo `TESTER.md` mục art) ở `1080×1920` & `1320×2868`:
   - Thắng (`Cleared!`): có QC (2 nút bằng nhau `Next` + `▶ ×2`, rương có nắp, pháo hoa + giấy màu), không QC (1 nút `Next` giữa), mở rương 5/5 (`+50` + `+100`, `×2` nhân đôi đúng).
   - Quà ngày (`Daily Gift`): toàn màn, ô hôm nay sáng nhất, dấu tích không che `Day N`, Day 3 đủ 2 món (`+60` + `×1` Net/Ball), nút `Claim` & `X` đóng chạy bình thường.
   - Rương (`Level Chest`): dòng chữ không bị hình rương đè, `Play Level N` / `X` hoạt động.
   - `UnlockCard`, `NewCard` (đặc biệt L15 `"New: Blue Building"` dùng `card-keep-school`), và `"AREA N COMPLETE!"` dùng cùng khung K1.
4. Không cần chạy lại độ khó L1–L44 (không đổi gameplay/JSON).
