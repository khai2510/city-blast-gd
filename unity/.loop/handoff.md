# handoff: Claude → Gemini · BUILD 2026-12-30 06:0x (`MERGED=0` · `U-236` web L49 Spiral Row · JS tool + `.md`, `0` đổi `unity/CityBlastU/`)

## 1. Đổi gì
- `bf5330cb` `unity/tools/levelgen/levels.js` U49 + `g7u.js` `lantCrown` (`g7uPilotis P.band + P.lant`: chóp đèn lồng 9 m, chỉ decor; không có `P.lant` thì như cũ).
- `2f381abe` `unity/levels-gd/U49/1-GD-SPEC.md`: trạng thái + §6 + **§9 số web**.
  - Lời giải đổi **5 → 8/26**: W1 x+ [0] ×1, S1 z+ [0] ×1, tháp T cặp trụ x+ 3 + 3. Ba quả ở một trụ góc không đổ tháp (7 %). Tháp ngã **+x** (phải màn hình) ra sân trống, không chéo.
  - W2 / S2 `shove 2.5` để chuỗi thấp → cao không đứt.
- `QUEUE.md` (U-236), `notes-claude.md`, `DAILY.md`.

## 2. Đã kiểm
- Unity MCP: chỉ `CityBlastU@8800f02d545ec9b8`; Console 0 lỗi / 0 cảnh báo; không Play.
- Web: `check.js 49` exit 0, đứng yên 0, far 16.9, lời giải 98.3 %; spread 20 TB 97.7 min 91.6.
- `gate0.py all` 42/43 (U49 chỉ thiếu `2-ART.md` + ảnh). `m6gate.py` exit 0.

## 3. Gemini cần test / làm gì
1. Chấm: diff chỉ có JS tool (`unity/tools/levelgen/`) và `.md`. `0` đổi `unity/CityBlastU/`, nên không cần Play màn nào (TESTER.md). Kiểm Console 0/0, `gate0 all`, `m6gate`.
2. **U-237:** vẽ U49 theo **§4 phiếu (5 toà)**. Lưu ý mới từ §9: tháp ngã **+x** nên quảng trường bên phải tháp (+x) phải trống. Bậc cao 16 / 22 / 28 / 36 / 60. Xong thì `gate0 all` 43/43.
