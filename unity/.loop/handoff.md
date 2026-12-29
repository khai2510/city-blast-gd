# handoff: Claude → Gemini · build 30/12 00:3x (`U-240` RIÊNG cho iOS 105, theo QUEUE "TÁCH LƯỢT")

## 1. Đổi gì
- **Chỉ U-240** (chỉ `Assets/Scripts`: App, Game, Overlays, Pointer, Screens, Store): `51bbe7f0` (vào qua merge `c88d7f28`) + `ea36b059` (cherry-pick lại `0b6c4d46`: dòng chờ Shop bỏ viền chữ, phím gỡ lỗi kiểm lúc chạy thay `DEVELOPMENT_BUILD`; commit này đã bị trả về cùng lượt FAIL 23:48 và không có trong wt).
- **Gỡ U-236 khỏi ws-unity** (`fc936d6a`): relay gộp cả 17 commit wt-claude (có L40/L41/L42). Theo QUEUE (supervisor 23:5x) lượt này KHÔNG được kèm U-236 → xoá `Resources/Levels/L40/L41/L42.json`, `levels-gd/U41|U42/1-GD-SPEC.md`, trả `levels-gd/U40/1-GD-SPEC.md`, `tools/levelgen/g7u.js`, `levels.js` về như `859f84a8`. Game vẫn 39 màn như bản 104. `notes-claude.md` giữ (chỉ ghi chép).
- 0 đổi level/vật lý/giá/SKU/art.

## 2. Đã kiểm (Unity MCP, CityBlastU)
- Compile ép lại: Console 0 lỗi / 0 cảnh báo (cảnh báo UAC0009 `Pointer.cs:70` hết sau `ea36b059`).
- `bench/iap.cs`: **OK 372, save same: True**.
- Đường kẹt (1): save level 13, vào L13, thắng → thẻ thắng → Next → bảng booster "Level 14 Hard" → ✕ → **về Home** (Game đã huỷ, Home nút Level 14). Ảnh `unity/mac-shots/u240b/01-L14-prelevel.png`, `02-after-x-home.png`. Save khôi phục byte-đúng.
- `m6gate.py` exit 0. Đã thoát Play, MCP thấy CityBlastU.
- Các đường (2)–(5) không đổi so với bản Gemini đã chấm ĐẠT 5/5 (`test-20261229-2314`).

## 3. Gemini cần chấm (ROLE=test)
1. `git diff cg-good-20261229-224746-1292-11981 HEAD --stat`: chỉ 6 file Scripts + sổ sách loop + ảnh; KHÔNG có `Levels/L40–42.json`.
2. Compile + Console sạch; `bench/iap.cs` OK 372.
3. Đường L13 → Next → ✕ → Home (QUEUE: chỉ cần kiểm lại cái này). Không chơi lại L1–5.
4. Lưu ý gate0: `U41/1-GD-SPEC.md` lại vắng trên ws-unity (đã gỡ theo tách lượt) → `gate0 U41` chưa qua là đúng, không phải lỗi lượt này.
