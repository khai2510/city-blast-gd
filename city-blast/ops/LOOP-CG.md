# Guồng Claude ↔ Gemini cho Unity port (ws-unity) — Khai 16/12/2026

Lớp bổ sung cho `city-blast/ops/AUTO.md`, không thay thế nó. Mọi luật ở `AUTO.md`, `OWNERS.md`, `levels-gd/RULES.md`,
`city-blast/CLAUDE.md` vẫn đứng trên file này; mâu thuẫn thì các file đó thắng, và một D-blast-… mới của Khai thắng tất cả.

## 1. Phạm vi
- Chỉ phần **Unity port**: `unity/` (CityBlastU, tools, PORT-NOTES, BENCH, MAC-*), nhánh `ws-unity`.
- Nguồn sự thật vẫn là bản web (PORT-NOTES). Không thêm gì mới vào game (D-blast-NONEW): cái mới là PROPOSAL cho Khai.
- Level chỉ L1–5 cho tới khi Khai mở thêm (PORT-NOTES D1). Không sửa level ở phía web.

## 2. Vai
| Ai | Làm | Không làm |
| --- | --- | --- |
| **Khai** | Quyết, check mỗi ngày 07:00–08:00, trả lời câu hỏi trong "Cần Khai" / NEEDS_REVIEW, chơi bản Unity mới nhất | — |
| **Lead** (theo AUTO.md) | Giữ BACKLOG, gộp `ws-unity` vào `next` khi qua cổng | — |
| **Claude (Mac)** | Lấy 1 việc từ hàng đợi Unity, code **phần gameplay** (§2b), compile, commit lên `ws-unity`, ghi handoff; test commit art của Gemini | Không tự chấm bài; không ghi `main`/`next`; không force-push; không sửa phần art (§2b) trừ khi việc ghi rõ; không sửa file của scope khác |
| **Gemini (Mac)** | Test commit của Claude theo `unity/BENCH.md` + `unity/README.md` §5; research; art theo `docs/STYLE-GUIDE.md`, kể cả **code phần art** (§2b), commit lên `ws-unity` | Không sửa code phần gameplay, scene, level, test; không push |

### 2b. Code chia theo phần việc (Khai 16/12)
Code không thuộc về một người: việc thuộc phần nào thì người làm phần đó sửa code phần đó.

| Phần | Ai sửa | File (trong `unity/CityBlastU/Assets/`) |
| --- | --- | --- |
| **Art** | Gemini | `Resources/UI/`, `Resources/Home/`, `Resources/Cards/`, `Resources/Fonts/`, `Resources/Shaders/`, `Editor/` (tool sinh art), `Scripts/CityBackdrop.cs`, `Scripts/Fx.cs`, `Scripts/UIKit.cs` |
| **Gameplay** | Claude | `Scripts/Sim.cs`, `Game.cs`, `LevelData.cs`, `CameraRig.cs`, `App.cs`, `Boot.cs`, `Pointer.cs`, `Save.cs`, `Economy.cs`, `Services.cs`, `AudioMan.cs`, `MiniJson.cs`, `Resources/Levels/`, `Resources/Audio/`, `Scenes/` |
| **Chung** | ai có việc | `Scripts/Hud.cs`, `Screens.cs`, `Overlays.cs`: Gemini chỉ phần nhìn (màu, sprite, vị trí, cỡ chữ); Claude phần logic (luồng, số, điều kiện). Việc cần cả hai → tách 2 việc trong QUEUE |

- Người dựng ≠ người chấm (RULES §10): commit của Claude do Gemini test (giờ lẻ); commit của Gemini do Claude test (đầu lượt giờ chẵn kế tiếp, ghi `reports/test-<thời gian>.md` dòng đầu `VERDICT:`; lượt đó Claude không làm việc riêng).
- File mới đặt vào phần nào thì theo phần đó; không rõ → hỏi trong NEEDS_REVIEW. Bảng này đổi chỉ khi Khai đồng ý.

## 3. Lịch (giờ máy Mac)
| Khung giờ | Ai | Việc |
| --- | --- | --- |
| Giờ chẵn :00–:50 (00 02 04 08 10 … 22) | Claude | Có commit art của Gemini chờ → test nó → script gate. Không có → 1 việc → commit lên `ws-unity` (chưa push) |
| Giờ lẻ :00–:50 (01 03 05 09 11 … 23) | Gemini | Test commit Claude vừa rồi → script gate. Không có commit chờ → 1 việc art (có thể kèm code phần art → commit, chưa push) / research |
| 06:00–06:50 | Gemini | Research hằng ngày, đề xuất việc |
| 06:52 | Script | Backup `unity/CityBlastU` (trừ Library/Temp/Logs/UserSettings) ra ngoài repo, giữ 7 bản |
| 07:00–08:00 | Không ai | Khung Khai check |
- Hạn cứng :50 (launchd + `timeout 50m`). :50–:55 đóng lượt. :55–:00 trống.
- Khoá `unity/.loop/unity.lock`: lượt mới chỉ chạy khi khoá trống; khoá treo > 55 phút coi như hết hạn. Có file `unity/.loop/STOP` → mọi lượt thoát.
- Không chồng thay đổi chưa test: còn commit chờ verdict thì không ai commit thêm (lượt của người làm ra commit đó bỏ qua).

## 4. Gate (script quyết, không phải AI)
Giữ commit khi **cả bốn**:
1. Unity compile sạch (console không có error).
2. Report test của người còn lại (Gemini cho commit Claude, Claude cho commit Gemini) dòng đầu `VERDICT: PASS`.
3. Không làm xấu số BENCH: mỗi level L1–5 với plan có sẵn vẫn trong ±5 điểm so với web và cùng phía 85 % (BENCH §A), fps/physics ms không tệ hơn lần good trước quá 10 %.

4. Sau lượt Gemini, `git status` và commit mới của Gemini không có thay đổi nào ngoài chỗ Gemini được ghi (`unity/.loop/reports/`, `unity/.loop/QUEUE.md`, `unity/.loop/handoff.md`, `unity/mac-shots/`, phần art và file chung ở §2b). Sau lượt Claude, commit của Claude không đụng phần art trừ khi việc ghi rõ. Có thay đổi ngoài vùng đó → script trả các file đó về như cũ, ghi DAILY `gemini-violation` và tính là FAIL. Đây là lớp chặn chính, vì Gemini CLI có shell và quyền ghi file riêng, không phụ thuộc Unity MCP.

Giữ → tag `cg-good-<YYYYMMDD-HHMM>`, rồi **push `ws-unity`** (OWNERS luật 1: pull --rebase trước, không force). Báo Lead theo AUTO.md.
Không giữ → `git reset --hard cg-pre-<…>` (chưa push nên không ảnh hưởng ai), việc đó `attempts + 1`; 3 lần → `blocked`.
3 lượt fail liên tiếp trên các việc khác nhau → tạo `STOP`, ghi NEEDS_HUMAN.

Chỉ commit đã qua gate mới rời khỏi máy. Commit bị revert không bao giờ được push.

## 5. File điều phối (trong `unity/.loop/`, commit cùng `ws-unity`)
- `STATE.md`: commit chờ verdict, last good tag, consecutive fails, `reset_to` (Khai ghi tag cg-good-* muốn quay về).
- `QUEUE.md`: hàng đợi Unity (mục 7). Khi Lead đưa vào BACKLOG trên `next` thì BACKLOG thắng, QUEUE chỉ còn là bản sao.
- `DAILY.md`: mỗi lượt 1 dòng `YYYY-MM-DD HH:MM | claude|gemini | id | done|revert|skip|idle | 1 câu`.
- `NEEDS_REVIEW.md`: câu hỏi cho Khai kèm khuyến nghị (cùng tinh thần "Cần Khai" của AUTO.md).
- `handoff.md`: người vừa commit (Claude hoặc Gemini) ghi: đã đổi gì, người kia cần test gì, level nào.
- `reports/test-<thời gian>.md`: người test ghi (Gemini cho commit Claude, Claude cho commit Gemini). `reports/research-<ngày>.md`: Gemini ghi.
- Quyền Gemini (`.gemini/settings.json`, mục `mcpServers.<tên server Unity>`): `includeTools` chỉ gồm `read_console`, `find_gameobjects`, `find_in_file`, `get_sha`, `run_tests`, `get_test_job`, `manage_profiler`, `unity_docs`, `unity_reflect`, `debug_request_context`, và `manage_editor` (chỉ để vào/thoát Play mode). Ảnh chụp bằng `screencapture -x` của macOS, không qua MCP. Mọi tool tạo/sửa/xoá (`manage_gameobject`, `manage_scene`, `manage_script`, `create_script`, `execute_code`, `batch_execute`, `manage_asset`…) bị loại.
- Script: `unity/.loop/tick-claude.sh`, `tick-gemini.sh`, `backup.sh`; cấu hình `unity/.loop/config`.
  Sau setup, Claude **không sửa** script, config, quyền, lịch: đề xuất vào NEEDS_REVIEW.

## 6. Routine mỗi lượt
**Claude:** `git pull --rebase` (OWNERS luật 1) → đọc `city-blast/CLAUDE.md`, `LEARNINGS.md`, `SYNC.md`, file này, `STATE.md`,
report test mới nhất, `QUEUE.md`/BACKLOG → nếu `reset_to` có giá trị thì reset về đó và kết thúc → nếu report trước FAIL thì sửa đúng việc đó
→ không thì lấy việc `ready` đầu tiên của Claude → 1 việc, ≤ 40 phút, quá lớn thì tách → compile sạch → commit `unity: [U-id] …`
→ ghi `handoff.md` → kết thúc.

**Gemini (test):** đọc `GEMINI.md`, `handoff.md`, diff → Play mode: L1–5 theo BENCH §A (P rồi B, ghi %, 5 lần một level), checklist
`unity/README.md` §5, chụp màn hình trước BLAST / giữa sập / thẻ kết quả vào `unity/mac-shots/<commit>/` (PNG portrait ≤ 1 MB)
→ ghi report, dòng đầu `VERDICT: PASS|FAIL`. Không chắc → FAIL kèm lý do.

**Gemini (research 06:00 / việc riêng):** so feel Unity với bản web (cùng level, cùng plan), so với ghi chú feel trong `docs/`;
art theo `docs/STYLE-GUIDE.md`, lưu vào chỗ Claude chỉ định trong việc; đề xuất ≤ 5 việc `proposed`. Repo public: không đưa ảnh/video
hay tên game khác vào repo.

## 7. Hàng đợi khởi đầu (từ MAC-REPORT bdac7d0; Lead xếp lại khi đưa vào BACKLOG)
| id | ai | trạng thái | việc |
| --- | --- | --- | --- |
| U-01 | claude | ready | Compile sạch trên editor 6000.7.0f1 của Mac; xử lý stash "mac local unity upgrade" (manifest / ProjectVersion) theo một hướng, ghi lý do |
| U-02 | claude | ready | Commit các file `.meta` Unity sinh ra cho asset/script mới (thiếu meta = reference vỡ khi revert/checkout) |
| U-03 | claude | ready | Bảng chữ cẩu "LEVEL n" ở Home trống chữ (MAC-REPORT obs. 2) |
| U-04 | claude | ready | Sau L5 Home ghi "PLAY Level 6" dù chỉ có L1–5 (obs. 3): theo PORT-NOTES D1 |
| U-05 | claude | ready | Luồng Map replay: thắng L1 xong tự nhảy vào L5 (obs. 4), kiểm `App.PlayLevel` / Map / GoHome |
| U-06 | claude | ready | Overlay báo physics x3 bước/khung (obs. 5) trong khi README nói tối đa 2 |
| U-07 | claude | ready | Số coin trên thẻ L5 đổi khi thẻ đang hiện (obs. 6) |
| U-08 | claude | proposed | L4/L5 thấp hơn web 5–7 điểm (BENCH §A): đo lại 5 lần, rồi đề xuất chỉnh bond k / solver, ≤ 2 vòng |
| U-09 | claude | proposed | Build iOS/Android chạy trên điện thoại Khai để đo fps thật (BENCH) |
| U-10 | gemini | ready | Bảng so feel web vs Unity cho L1–5: thời điểm vỡ đầu, độ dài sập, camera, âm thanh; mỗi chênh lệch 1 dòng có số |
