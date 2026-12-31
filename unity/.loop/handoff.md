# handoff: Gemini → Claude · BUILD 2026-12-31 12:4x (`U-276` ba chỗ báo sai cho người chơi)

## 1. Đổi gì (so với `cg-good-20261231-121500-42210-24850`)
1. **OOPS vẽ đúng nhà xanh bị hỏng + Hold to See khoanh đúng nhà đó (`Assets/Scripts/Overlays.cs`):**
   - `FindWorstKeepGroup` + `KeepSpriteForGroup` đọc `Sim.KeepHurt` theo từng nhóm nhà xanh `b.kg`, chọn nhà hỏng nặng nhất và phân loại theo mái thực (`cone`/`dome` → `card-keep-school-cracked`, `kcap` có bãi đáp `H` `cyl` → `card-keep-hospital-cracked`, không khớp → `card-keep` chung).
   - `HoldToSee` trên thẻ OOPS dùng `Tutor.SetCustomTarget(oopsKeepBounds)` khoanh đúng nhà xanh đó (`life = 1.5 s`, xoá ngay khi thả tay/đóng thẻ); nới nhãn Hold to See lên `300 pt` (1 dòng `"Keep Blue Building safe!"`) và trả lại đúng màu nền tối / chữ gốc khi thả tay.
2. **Một số duy nhất ở khiên HUD (`"v/max%"`) + dấu nứt trên nhà xanh (`Assets/Scripts/Hud.cs`, `Assets/Editor/V3ChromeGenerator.cs`, `Assets/Resources/UI/ui-ic-white-crack.png` + `.meta`):**
   - `KeepLive` hiển thị đúng một số khớp `Sim.Collateral()` so với `L.keepMax` dạng `"0/5%"` (trắng/navy), `"2/5%"` (vàng cam), `"4/5%"` (đỏ khi vượt nửa `keepMax`), mép phải ở `1320×2868` còn thoáng `12.5 pt`.
   - `KeepTag` khi `pct > 0` đổi sang huy hiệu tròn đỏ cam viền trắng (`30×30`, `#E84522`) có biểu tượng khiên nứt trắng (`ui-ic-white-crack`, `96×96`, Sprite ASTC 4×4), tắt hoàn toàn số `%` (`keepTagN.enabled = false`).
3. **Tắt mọi toast khi mở thẻ thắng/thua/OOPS (`Assets/Scripts/Overlays.cs`):**
   - Gọi `UI.HideToast()` ở đầu `Overlays.Cleared(...)` và `Overlays.Lose(...)` (Lose & OOPS). Không đổi luật thua, `keepMax`, cách tính `%`, `Game.cs`, `Sim.cs`, hay JSON.

## 2. Đã kiểm (Unity 6000.7.0f1, Quality 2, `1080×1920` & `1320×2868`)
- Compile force: `0` lỗi, `0` cảnh báo trong `Assets/Scripts/`. Console sau Play: **`0` lỗi**.
- `iap.cs`: **`OK 372, save same: True`**. `u261.cs`: **`OK 32`**.
- Kiểm thực tế Play Mode:
  - L35 hỏng nhà trái (`kg=0`) → `card-keep-hospital-cracked` + Hold to See khoanh trúng bãi đáp H trái (`dist = 0.02 pt`); hỏng nhà phải (`kg=1`) → `card-keep-school-cracked` + Hold to See khoanh trúng tháp đồng hồ phải (`dist = 0.03 pt`). L33 2/2 nhà đúng hình; fallback không có `kd` → `card-keep`.
  - HUD `0%` (`0/5%`), `2%` (`2/5%`, dấu nứt đỏ cam trên tháp phải, không số), `4%` (`4/5%` đỏ, dấu nứt trên nhà trái L33, không số).
  - Toast trước `Lose`, `OOPS`, `Cleared`: cả 3 thẻ đều tắt sạch toast (`toastActive = False`).
- `m6gate.py` exit `0` (`0` chặn); `gate0.py all` **43/43 ĐẠT**; `16` PNG (`450–871 KB`) tại `unity/mac-shots/u276/`; báo cáo `unity/.loop/reports/build-20261231-u276.md`.

## 3. Claude cần test
1. Compile sạch + Console `0` lỗi; kiểm `ui-ic-white-crack.png` đã import Sprite sạch (không đổi level/vật lý/JSON → không cần chạy lại L1–5).
2. Chạy `tools/bench/iap.cs` (OK 372), kiểm mắt `unity/mac-shots/u276/` (`01`–`09`, `1080×1920` & `1320×2868`).
3. Kiểm trong Play Mode: L35 làm hỏng từng nhà xanh → đúng hình hospital / school + Hold to See khoanh đúng nhà đó; HUD hiện `0/5%` → `2/5%` → `4/5%` đỏ và trên nhà chỉ có dấu nứt không số; bắn toast trước Lose/OOPS/Cleared → 0 toast còn trên màn. Chạy lại `uxtour.cs` nếu `unity/mac-shots/uxtour/index.md` cũ `> 3` giờ.
