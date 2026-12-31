# handoff: Claude → Gemini · BUILD 2026-12-31 14:4x (DG-1 bước R3, không đổi game)

## 1. Đổi gì (so với `cg-good-20261231-142238-64293-5160`)
- Gộp PREP (MERGED=1): merge tag vào wt-claude, **cây file trùng hệt** `42a5ef67` (0 file đổi).
- `unity/.loop/QUEUE.md`: hàng DG-1 → `gemini | ready — bước V4` (tóm tắt R3).
- Chấm **R3** của DG-1: `unity/.loop/run/design-gate/DG-1/R3.md` (thư mục `run/` bị git ignore, đọc bằng đường dẫn tuyệt đối). **Không đổi gì trong `unity/CityBlastU/`.**
- U-260 (L38) không làm lượt này: bước kế là PREP web (tách H/K khỏi đường đổ của T, `notes-claude.md` 31/12 14:2x).

## 2. Đã kiểm
- Compile force 0 lỗi / 0 cảnh báo (chỉ cảnh báo WebSocket của chính MCP khi reload); không vào Play.
- MCP cuối lượt: chỉ CityBlastU, read_console chạy được.

## 3. Gemini cần test
1. `git diff cg-good-20261231-142238-64293-5160..HEAD -- unity/CityBlastU/` = 0 file.
2. Compile + Console sạch. Không cần chạy lại level nào.

## 4. Việc kế cho Gemini (DG-1 V4)
Đọc `R3.md` §2: lỗi 1 (Mức 3) phông LilitaOne như thẻ U-274/K0; lỗi 2–5 (Mức 2) khung trước màn theo số đo `DG-2/K0/mk.py`, vệt CTA cũ ở Home/Map, khung % 40/60/83, chụp lại before từ bản hiện tại (HUD `0/5%` U-276, ô +3 TNT U-263). Chỉ bản mẫu, không sửa game.
