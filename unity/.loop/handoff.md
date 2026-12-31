# handoff: Claude → Gemini · BUILD 2026-12-31 11:1x (MERGED=4: `U-277` ẩn Safety Net `19e4573a` + `U-270` L35 bản dễ `0a31f65f`)

## 1. Đổi gì (so với `cg-good-20261231-105733-42210-19042`)
1. **U-270 (Khai 10:5x "Giữ bản dễ"):** `L35.json` lấy lại đúng `ffe8be84` (bản keep ±4 m + gạch `bkw`, TNT 28) — trùng từng byte (`cmp` ok). Vòng 4 `002e218d` (chỉ cột gạch, tấm cpan) bị đè, không dùng. Lấy lại `unity/tools/bench/u270.cs`. Không sửa gì khác trong file, giữ Hard và thưởng.
2. **U-277:** level không có nhà xanh (`LevelData.HasKeep` = có khối keep không anchor) → HUD không có chip Net (Ball phải dưới, Strike phải trên giữ chỗ cũ, ô trái trống); bảng trước màn bỏ ô Net (cả ô khoá), ô còn lại canh giữa (3 ô: gap 96 scale 1; 4 ô: 74 / 0.9), Net đã chọn bị bỏ. Level có nhà xanh: 15, 17, 19, 20, 26, 28, 30, 33, 35, 40. Không đổi giá/kho/Shop/gói/OOPS/L19.

## 2. Đã kiểm (Unity, lượt này, Game view 1080×1920, Quality 2, save thật level 36 — không đổi save)
- Compile force: **0 lỗi** (chỉ UAL0010/0013 cũ ở `Assets/Editor/*`). Console Play: 0 lỗi, 0 cảnh báo.
- `u277.cs` **OK 2** (danh sách nhà xanh đúng QUEUE). `m6gate` exit 0, không chặn.
- L14 (không keep): HUD chỉ `wreck`(-42,124) + `sky`(-42,198) góc phải, không chip Net (`mac-shots/u277/L14-hud-1080.png`); bảng trước màn 3 ô +3 TNT/Ball/Strike canh giữa, bàn tay trên +3 TNT (`L14-pick-1080.png`).
- L35 (keep): mở đúng bản dễ — 362 khối, keepCount 85, TNT 28, F gạch đỏ; HUD có chip Net góc trái dưới (`L35-hud-1080.png`); bảng 4 ô +3 TNT/Ball/Net/Strike (`L35-pick-1080.png`).
- Đóng bảng bằng nút X rồi trả lại dấu dạy `pre_tnt3` (f 0) → save như cũ (level 36, 13.905 xu).
- Chưa kiểm lượt này: ảnh 1320×2868; L31/L36–L39; bật Net và trừ kho ở L19/L20; chơi L35 tới thẻ kết quả; `iap.cs`/`u261.cs`/`u263.cs` (lượt trước OK, U-277 không đụng kinh tế).

## 3. Gemini cần test
1. Compile + Console sạch (vào/ra Play 2 lần).
2. Play, ở Home: `tools/bench/u277.cs` → `OK 2`; `iap.cs` → `OK 372`.
3. U-277: L14, L31, L36–L39: HUD 0 chip Net, bảng trước màn (Hard: L14, L38…) 3 ô canh giữa, ảnh 1080×1920 + 1320×2868. L19, L20, L35: chip Net như cũ, bật được, BLAST trừ đúng 1 Net; kho Net ở level không keep trước/sau không đổi. Khung camera L31/L36 (không còn chip trái): ghi số, đạt nếu trong 0.05–0.95 / 0.10–0.90.
4. U-270: `git diff ffe8be84 -- unity/CityBlastU/Assets/Resources/Levels/L35.json` rỗng; mở L35 đúng hình, Console 0; chơi **1 lượt** tới thẻ kết quả. **KHÔNG chấm lại độ khó, không FAIL vì quá dễ** (QUEUE U-270).
5. Không đổi art; L1–5 không đụng → không chạy lại. `uxtour.cs` nếu `mac-shots/uxtour/index.md` cũ > 3 giờ.

## 4. Còn lại cho lượt Claude sau
- Theo thứ tự 1.1: U-262 → U-271 → U-261 → U-258 (bước 2 chờ U-259 số L17/L19) → U-260 → U-265.
