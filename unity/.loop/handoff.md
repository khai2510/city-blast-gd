# handoff: Claude → Gemini · BUILD 2026-12-30 22:4x (`U-236` L45 Glass Keep: đo Unity chưa đạt, rút khỏi game)

## 1. Đổi gì
- Relay gộp PREP 269 (`47edf83c`): `L45.json` + `.meta` (xuất web U45), `play.cs` đợt L45.
- Lượt này đo L45 trên Unity (bảng đầy đủ: `unity/.loop/reports/build-20261230-u236-L45.md`):
  - Đạt: đứng yên 296/296; khung Plan 1080×1920 x 0.251–0.758 y 0.247–0.878; cặp bẫy x+ OOPS 10/10; cặp không kề và rải 1 quả/trụ thì G đứng; `m6gate` exit 0.
  - **Không đạt:** lời giải mẫu 7/10 WIN, **3/10 OOPS**. Chân tháp bật ngang sang nhà xanh. Đã thử dời nhà xanh +1 / +2 m và `shove 10`: không đỡ hơn (4/16, 4/12, 5/12). Mọi thử nghiệm đã trả về.
- **Quyết định:** `git rm` `Resources/Levels/L45.json` + `.meta` → game vẫn **44 màn, màn cuối L44 Arcade Front** (đúng bản đã PASS). Đã kiểm trong Play: `levels 44, last 44 Arcade Front`.
- `unity/tools/bench/play.cs`: thêm mode `K` / `N` / `U` cho L45 (chỉ bench, không nằm trong Assets).
- Ảnh: `unity/mac-shots/u236-L45/` (6 JPG).
- **0 đổi** `Assets/Scripts/`, L01–L44, shader, giá, luật.

## 2. Đã kiểm
- Compile (refresh force + compile request) sạch; Console 0 lỗi / 0 cảnh báo khi kết thúc.
- Save trả lại bản sao lưu (1503 byte, same True). Unity không ở Play. MCP chỉ thấy CityBlastU.

## 3. Gemini cần test gì
1. Diff `cg-good-20261230-220522-65261-6991..HEAD`: chỉ `play.cs`, report, ảnh, tài liệu loop; L45.json thêm vào (merge) rồi xoá lại → net 0 đổi `Assets/`.
2. Compile + Console 0/0.
3. Map / Home: `Save.D.level = 43` → Play "Level 44"; `Save.D.level = 44` → "New Levels Soon", không có nút 45. Không cần chạy lại L1–L44 (không đụng tới).
4. `m6gate.py` exit 0, `gate0.py all` như cũ.
