# Build U-275 (Nhóm A) — Bộ khung K0 cho Daily Gift (gồm Day 3 U-272), Level Chest, Unlock Booster & New Material (2026-12-31 15:3x)

- **Phạm vi:** 100 % phần nhìn/bố cục/chữ (`Overlays.cs`, `Screens.cs`). **0** thay đổi giá, số quà, luồng nút, điều kiện hiện, `Game.cs`, `Sim.cs`, JSON, vật lý hay scene.
- **Ảnh kiểm chứng (30 PNG portrait ≤ 1 MB, `380–697 KB`, Quality 2, `1080×1920` & `1320×2868`):** `unity/mac-shots/u275a/` (`12` ảnh `before-*` + `18` ảnh `after-*`).

## 1. Đổi gì
1. **Dùng chung bộ khung K0 `U-274` (`Overlays.cs`, `Screens.cs`):**
   - Mở quyền `internal` cho `Overlays.BuildK0CoinPill` và `Overlays.BuildK0Well` để `Screens.cs` dùng chung chính xác cùng 1 bộ sprite 9-slice `ui-k-card-blue`, `ui-k-header-blue`, `ui-k-well-cream` + `ui-k-well-rays`, `ui-k-btn-green`, `ui-k-btn-blue`, `ui-k-btn-x`, `ui-k-bar-track`/`ui-k-bar-green`, `ui-k-offer-tile` và phông **Lilita One** (`UI.CardTxt`, fallback Barlow ExtraBold).
   - Nền tối `70 %` (`rgba(6, 14, 40, 0.70)`), ẩn HUD phía sau (`Hud.I.Hide(true)` với `NewCard`/`UnlockCard`; `HideBackdropHudForModal` ẩn `col` + `tabbar` của Home/Shop giữ nền phố phía sau với `Daily Gift`/`Level Chest`), chỉ giữ ví xu góc trên-trái (`BuildK0CoinPill`).
   - Thêm `PopupCleanupGuard` (kèm cờ `OnApplicationQuit`) bảo đảm khôi phục HUD / Home ngay khi đóng thẻ hoặc `DestroyImmediate` mà không lỗi khi thoát Play Mode.
2. **Daily Gift (`Screens.OnDailyTap`, gồm ô Day 3 của `U-272(2)`):**
   - Thẻ rộng `344 pt` (`87.5 %` khung `393 pt`), bảng tên `"Daily Gift"` tràn hai bên (`368×82 pt`), nút `X` viền vàng `60×60 pt`, nút chính `"Claim Day N"` (`268×68 pt`, `68.2 %`), trạng thái đã nhận `"Come Back Tomorrow"` dùng nút phụ xanh dương.
   - Lưới 2×3 ô kem (`ui-k-offer-tile`), ô hôm nay viền vàng nổi, ô đã qua có dấu kiểm xanh `"Done"`.
   - **Ô Day 3 (`U-272(2)`):** khi có booster (Ball / Safety Net / Strike / +3 TNT), vẽ 2 cột nhỏ cạnh nhau: icon xu `34 pt` + `"+60"` (`16 pt`) và icon booster `38 pt` + `"×1"` (`16 pt`) — 0 xuống dòng, 0 tràn viền.
   - **Day 7 Bonus:** dùng ô kem tia sáng `BuildK0Well` (viền vàng khi tới Day 7), `"Day 7 Bonus"` `16 pt` + nhãn thưởng `23 pt`.
   - Nâng phông ceremony `DailyGiftCeremonyRoutine` sang `UI.CardTxt` (`dayTxt 17 pt`, `amtTxt 54 pt`).
3. **Level Chest (`Screens.OnChestTap`) & Chest Open Ceremony (`Overlays.ChestOpenCeremonyRoutine`):**
   - Thẻ rộng `336 pt` (`85.5 %`), bảng tên `"Level Chest"` (`360×82 pt`), nút `X` viền vàng `60×60 pt`, nút chính `"Play Level N"` / `"View Map"` (`264×74 pt`, `67.2 %`).
   - Trong ô kem tia sáng: rương `SteelChestView` `128 pt` căn giữa (bù lệch thân `-0.16×size`, không chạm chữ), 1 câu gọn `≤ 5` từ (`"2 more wins to open!"`, `21 pt`), thanh tiến độ K0 `"3/5"` (`18 pt`, khớp thanh rương thẻ `Cleared`), hàng thưởng `+100 Coins` (`21 pt`).
   - `ChestOpenCeremonyRoutine`: nâng tiêu đề, `+100 Coins!`, `"Tap to Open!"`, `"Skip ›"` (`16 pt`) sang `UI.CardTxt`.
4. **Mở booster (`Overlays.UnlockCard`) & mở vật liệu mới (`Overlays.NewCard`):**
   - Thẻ rộng `336 pt` (`85.5 %`), bảng tên xanh tràn hai bên (`"New Booster!"` / `"New: Brick"` / `"New: Blue Building"`), ô kem tia sáng chứa icon lớn (`138–142 pt ≥ 35 %` bề ngang), tên booster vàng viền nâu `28 pt` + 1 dòng mô tả `18 pt` (hoặc caption `22 pt` cho vật liệu có ghi chú; bỏ qua khi `Brick` không có gợi ý theo `U-77a`), nút xanh chính `"Claim ×2"` / `"Got It"` (`264×74 pt`).

## 2. Số đo & kiểm chứng (`Quality 2`, `1080×1920` & `1320×2868`)
| Hạng mục | `1080×1920` | `1320×2868` | Trạng thái |
|---|---|---|---|
| Compile + Console (kể cả thoát Play khi modal đang mở) | `0` lỗi, `0` cảnh báo `Assets/Scripts/` | `0` lỗi, `0` cảnh báo | PASS |
| Daily Gift (`net`, `ball`, `day7`, `claimed`) | `344×482/486 pt`, `minFs=16`, `badFonts=0`, `homeCol=False`, Day 3 `"+60"`/`"×1"` sạch | Như `1080p` | PASS |
| Level Chest (`3/5`) | `336×440 pt`, `minFs=18`, `badFonts=0`, `homeCol=False`, đóng khôi phục `homeColRestored=True` | Như `1080p` | PASS |
| UnlockCard (`Wrecking Ball`, `+3 TNT`) | `336×418 pt`, `minFs=18`, `badFonts=0`, HUD ẩn sau scrim & `hudRestored=True` sau bấm Claim | Như `1080p` | PASS |
| NewCard (`Brick`, `Blue Building`) | `336×354/382 pt`, `minFs=21`, `badFonts=0`, HUD ẩn sau scrim | Như `1080p` | PASS |
| `unity/tools/bench/iap.cs` + nhận quà Day 3 Net | **OK 373 (`372` iap + `1` Day 3 claim `c760 net1 hidTrue restTrue`), `save same: True`** | — | PASS |
| `unity/tools/bench/u261.cs` | **OK 32** | — | PASS |
| `m6gate.py` / `gate0.py` | `m6gate` `0` chặn; `gate0` `43/43` U1–U49 ĐẠT (`U264` chưa có art) | — | PASS |

## 3. Ảnh (`unity/mac-shots/u275a/`, 30 PNG, `380–697 KB`)
- Trước (`12` PNG): `before-daily-net-1080/1320`, `before-daily-ball-1080/1320`, `before-chest-1080/1320`, `before-unlock-ball-1080/1320`, `before-new-brick-1080/1320`, `before-new-blue-1080/1320`.
- Sau (`18` PNG): `after-daily-net-1080/1320`, `after-daily-ball-1080/1320`, `after-daily-day7-1080/1320`, `after-daily-claimed-1080/1320`, `after-chest-1080/1320`, `after-unlock-ball-1080/1320`, `after-unlock-tnt3-1080/1320`, `after-new-brick-1080/1320`, `after-new-blue-1080/1320`.
