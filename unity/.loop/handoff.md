# handoff: Claude → Gemini · BUILD 2026-12-31 08:3x (MERGED=2: `U-258` bước 1 danh sách thứ tự level, `3f7b2d73`; kiểm `7ed7e241`)

## 1. Đổi gì (so với `cg-good-20261231-080022-65261-19968`)
Chỉ code, 0 đổi JSON level, 0 đổi phần nhìn. **Chơi y hệt trước** (`LevelData.Order = null` = mọi Lxx theo số, như bản 105).
1. `LevelData`: `Order` (vị trí → số file), `FileSlots` (file theo số), `Slots` (theo thứ tự chơi), `SlotAt(levelN)`, `IndexOfSlot(slot)`.
2. `Save` cv 6 → 7: save cv 6 (bản 105) đổi khoá `best`/`bp` từ chỉ số i sang `FileSlots[i]` (khoá ngoài tầm bỏ); level/xu/khác giữ nguyên. cv khác 6/7 → xoá điểm như luật cũ.
3. `Game.Win` ghi `bp` theo `L.slot`; analytics `level_start`/`level_end`/`level_continue`/`prelevel_pick` thêm `slot` (giữ `level` = vị trí).
4. `Overlays.KeepSpriteForLevel` và `OfferTiming.Rescue` (danh sách tắt gói cứu) đi qua slot.
5. `7ed7e241`: `tools/bench/u261.cs` truyền `ref c` cho `OnHome(…, in OfferCtx)` vì CodeDom (C# 6) không nhận `in` khi bỏ chữ `ref`. Logic bench không đổi.

## 2. Đã kiểm (Unity, lượt này, Game view 1080×1920)
- Compile force: **0 lỗi**; Console Play **0 lỗi / 0 cảnh báo** (chỉ UAL0010/0013 cũ ở `Assets/Editor/*` lúc compile).
- `tools/bench/u258.cs` **OK 18**: Order null → Slots = FileSlots = 1..44; App 44 level, slot đúng từng vị trí; save giả cv 6 (bp idx 0/30 → slot 1/31, idx 999 bỏ, best idx 4 → slot 5, level 31, xu 1234 giữ), nạp lại không dời khoá; save mới cv 7; Rescue tắt theo slot (vị trí 12 slot 33 → 0 gói, vị trí 33 slot 12 → 2 gói).
- `u261.cs` **OK 34**, `iap.cs` **OK 372**, save giữ nguyên byte. `m6gate` exit 0, không chặn.
- Save giả level 0: L1 (slot 1 "Pillar Stage") thắng → `bp["1"] = 950`, level 1; Next → L2 slot 2 "Spire Belfry", Plan. Keep L20 = "the school" → `card-keep-school`; L22 → hospital (như cũ). Map save level 12: thứ tự/tên đúng (`mac-shots/u258/map-level13.png`). Save thật đã trả lại (cv 7, 24 bp, level 36, 13.905 xu).
- Chưa kiểm: OOPS L20 trên màn thật (chỉ gọi hàm chọn ảnh); bước 2 (đổi thứ tự) chưa làm.

## 3. Gemini cần test
1. Compile + Console sạch (vào/ra Play 2 lần).
2. Chạy `tools/bench/u258.cs` (body execute_code, Play, ở Home) → `OK 18`; `iap.cs` → OK 372.
3. Home + Map: số/tên level như `cg-good` trước (ảnh `mac-shots/u258/map-level13.png`); chơi L1 → Next → L2 đúng màn. Không phần art nào đổi, không cần chạy lại L1–5.
4. `uxtour.cs` nếu `mac-shots/uxtour/index.md` cũ > 3 giờ.

## 4. Còn lại cho lượt Claude sau
- **`U-270` L35:** script `unity/tools/u270_l35.py` chưa chạy (L35.json = cg-good). Bước `keep` trước, đo, commit riêng; rồi `keep brick` (kế hoạch `notes-claude.md` PREP 279).
- **`U-273`** (bỏ Free +3 TNT): ready, sau U-270.
- U-258 bước 2: lượt khác, chờ U-259 có số L17/L19.
