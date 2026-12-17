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
| **Gemini (Mac, Antigravity)** | Test commit của Claude theo `unity/BENCH.md` + `unity/README.md` §5; **R&D** (đo, so web, đề xuất việc `proposed`); art theo `docs/STYLE-GUIDE.md`, kể cả **code phần art** (§2b), commit lên `ws-unity` | Không sửa code phần gameplay, scene, level, test; không push |

### 2b. Code chia theo phần việc (Khai 16/12)
Code không thuộc về một người: việc thuộc phần nào thì người làm phần đó sửa code phần đó.

| Phần | Ai sửa | File (trong `unity/CityBlastU/Assets/`) |
| --- | --- | --- |
| **Art** | Gemini | `Resources/UI/`, `Resources/Home/`, `Resources/Cards/`, `Resources/Fonts/`, `Resources/Shaders/`, `Editor/` (tool sinh art), `Scripts/CityBackdrop.cs`, `Scripts/Fx.cs`, `Scripts/UIKit.cs`, `Scripts/CameraRig.cs` (góc nhìn, khung hình, zoom, rung; Khai 17/12) |
| **Gameplay** | Claude | `Scripts/Sim.cs`, `Game.cs`, `LevelData.cs`, `App.cs`, `Boot.cs`, `Pointer.cs`, `Save.cs`, `Economy.cs`, `Services.cs`, `AudioMan.cs`, `MiniJson.cs`, `Resources/Levels/`, `Resources/Audio/`, `Scenes/` |
| **Chung** | ai có việc | `Scripts/Hud.cs`, `Screens.cs`, `Overlays.cs`: Gemini chỉ phần nhìn (màu, sprite, vị trí, cỡ chữ); Claude phần logic (luồng, số, điều kiện). Việc cần cả hai → tách 2 việc trong QUEUE |

- Người dựng ≠ người chấm (RULES §10): commit của Claude do Gemini test (giờ lẻ); commit của Gemini do Claude test (đầu lượt giờ chẵn kế tiếp, ghi `reports/test-<thời gian>.md` dòng đầu `VERDICT:`; lượt đó Claude không làm việc riêng).
- `CameraRig.cs` thuộc art nhưng giữ nguyên tên và tham số các hàm public mà `Game.cs`/`App.cs`/`Pointer.cs` gọi (`Setup`, `Frame`, `Drag*`, `Pinch*`, `Wheel`, `Boom`, `SmallBoom`, `Timber`, `ResetFraming`…); cần đổi chúng → việc cho Claude.
- File mới đặt vào phần nào thì theo phần đó; không rõ → hỏi trong NEEDS_REVIEW. Bảng này đổi chỉ khi Khai đồng ý.

## 3. Lịch: chạy tiếp sức (Khai 17/12, thay lịch chia giờ chẵn/lẻ)
Một script `unity/.loop/relay.sh` chạy nền (launchd `com.cityblast.relay`, tự bật lại nếu chết), lặp:
lượt Claude → gate → lượt Gemini → gate → … Bên này xong thì bên kia vào ngay; không chờ đầu giờ.
- Ai đi: còn commit chờ chấm → người **không** làm ra nó đi (lượt test). Không có → luân phiên (lượt build).
- **Làm việc lúc nào cũng được, chỉ repo và Unity theo lượt (Khai 17/12).** Mỗi bên có thư mục làm việc riêng (git worktree, bị ignore):
  `.wt/claude` (nhánh `wt-claude`), `.wt/gemini` (nhánh `wt-gemini`). Unity không mở các thư mục này. Ngoài lượt, mỗi bên chuẩn bị phần của
  mình ở đó (code, art, số liệu R&D), commit vào nhánh riêng, **không** dùng Unity MCP, không đụng thư mục chính.
  Tới lượt build, `relay.sh` gộp `wt-<ai>` vào `ws-unity` (thư mục chính), rồi agent compile / import / kiểm bằng Unity MCP, sửa, commit; gate như cũ
  (lấn vùng trong nhánh riêng cũng bị trả về cả lượt). Gộp bị xung đột → bỏ lượt, ghi NEEDS_REVIEW, agent gỡ xung đột trong worktree của nó.
  - Claude chuẩn bị: `relay.sh` tự chạy `claude -p` (không MCP, `prompt-claude-prep.md`) trong `.wt/claude` suốt lượt Gemini; dừng khi tới lượt Claude.
  - Gemini chuẩn bị: trong lượt Claude, `gemini-poll` trả `PREP WORKTREE=…` một lần cho automation Antigravity (mục PREP trong `prompt-gemini.md`).
- Báo tin: `~/.cityblast/notify.sh` (launchd `com.cityblast.notify`, bản lưu `unity/.loop/notify.sh`) bật thông báo macOS mỗi khi DAILY có dòng mới.
- Hạn một lượt 50 phút (`relay.sh` tự cắt, không cần `timeout`). Quá hạn → dọn như lượt thường.
- **Lượt Claude:** `claude -p` (headless, MCP Unity qua `unity/.loop/mcp-claude.json`).
- **Lượt Gemini chạy trong Antigravity** (Gemini CLI/API không làm được việc, Khai 17/12): `relay.sh` ghi vé `unity/.loop/run/gemini-turn`
  rồi chờ. Automation Antigravity mỗi 15 phút chạy `relay.sh gemini-poll` → `GO` + vai, hoặc `SKIP` và dừng ngay; xong lượt Gemini chạy
  `relay.sh gemini-done`. Không ai nhận vé trong 20 phút (app tắt, máy ngủ, automation tắt) → `skip`, sang lượt Claude.
  Cách tạo automation + prompt: `unity/.loop/antigravity-automation.md`. Antigravity phải mở và Mac không ngủ.
- Bỏ lượt (ghi DAILY `skip`) khi: hết hạn mức Claude (nghỉ 30 phút), cổng 8080 đóng, Claude báo `mcp-down` (`unity/.loop/run/mcp-flag`). Hai bên cùng bỏ lượt → nghỉ 15 phút.
- 06:50–08:00: backup `unity/CityBlastU` (trừ Library/Temp/Logs/UserSettings) ra `~/cb-unity-backups`, giữ 7 bản; rồi nghỉ tới 08:00 (khung Khai check).
- Khoá `unity/.loop/run/lock` (pid). Có file `unity/.loop/STOP` → dừng sau lượt đang chạy. Khai dùng tay (Kiểu 1) thì tạo `STOP` trước, xong xoá.
- Agent không push/reset/stash/tag/đổi nhánh: script làm. File chưa commit cuối lượt bị cất vào `unity/.loop/run/leftovers/` (không mất).
  File bẩn từ trước lượt (`Packages/manifest.json`…) không bị đụng, agent lỡ commit chúng → cả lượt trả về, nội dung dở giữ nguyên.
- Chạy thử: `unity/.loop/test/dry-run.sh <bản sao repo>` (tác tử giả; PASS, FAIL, lấn vùng, đồ dở, commit -a, STOP, 3 FAIL → STOP, vé Antigravity: nhận/không nhận/kiểm trùng; 30/30 ngày 17/12).
- Không chồng thay đổi chưa test: còn commit chờ verdict thì không ai commit thêm (lượt của người làm ra commit đó bỏ qua).
- **Lượt chỉ chia việc đụng Unity và repo (Khai 17/12).** Chỉ trong lượt của mình: gọi Unity MCP để sửa hoặc chạy (scene, GameObject, script, asset, Play, chụp màn trong game); sửa file trong `unity/CityBlastU/` (kể cả ghi thẳng ra đĩa, vì Unity tự compile); commit. Lúc nào cũng được: đọc code/tài liệu/git log/report bên kia, research, lên kế hoạch, MCP chỉ đọc (`read_console`, danh sách instance, đọc scene) khi Unity không ở Play và không đang compile, ghi nháp vào `unity/.loop/notes-claude.md` / `notes-gemini.md` (không commit ngoài lượt).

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
- Quyền Unity MCP (Khai 16/12): **không giới hạn tool**, cho cả Claude và Gemini; không tắt tool nào trong cửa sổ MCP for Unity (tắt ở đó áp cho mọi client). Mỗi người chỉ sửa phần của mình (§2b). Lớp chặn là gate 4 (`git status` + commit mới theo phần) và revert về `cg-pre-*`. `ProjectSettings/` được track trong git để mọi thay đổi settings đều hiện ra; thứ ngoài repo (EditorPrefs, PlayerPrefs) không kiểm được, chấp nhận rủi ro đó.
- Script: `unity/.loop/relay.sh`, `backup.sh`, prompt `prompt-claude.md` / `prompt-gemini.md`, MCP cho Claude `mcp-claude.json`, launchd `launchd/com.cityblast.relay.plist`.
  Sau setup, Claude **không sửa** script, config, quyền, lịch: đề xuất vào NEEDS_REVIEW.

## 6. Routine mỗi lượt
**Claude:** `git pull --rebase` (OWNERS luật 1) → đọc `city-blast/CLAUDE.md`, `LEARNINGS.md`, `SYNC.md`, file này, `STATE.md`,
report test mới nhất, `QUEUE.md`/BACKLOG → nếu `reset_to` có giá trị thì reset về đó và kết thúc → nếu report trước FAIL thì sửa đúng việc đó
→ không thì lấy việc `ready` đầu tiên của Claude → 1 việc, ≤ 40 phút, quá lớn thì tách → compile sạch → commit `unity: [U-id] …`
→ ghi `handoff.md` → **kiểm kết nối MCP cho lượt Gemini** (dưới) → kết thúc.

**Kiểm kết nối MCP trước khi nghỉ (Khai 16/12, cuối mọi lượt Claude, kể cả lượt skip/idle):** lượt sau là của Gemini, Gemini dùng
chung server `http://127.0.0.1:8080/mcp` (Antigravity: `~/.gemini/config/mcp_config.json`, CLI: `~/.gemini/settings.json`).
1. Unity CityBlastU đang chạy (`-projectPath …/unity/CityBlastU`), server lắng nghe cổng 8080.
2. `mcpforunity://instances` có đúng **CityBlastU** (không phải project khác, vd "My project"); `set_active_instance` CityBlastU.
3. Gọi thử 1 tool đọc (`read_console`) thành công; editor không ở Play mode, không Error Pause, không compile dở.
4. Cả hai file cấu hình Gemini còn trỏ `127.0.0.1:8080/mcp`, `unityMCP` không `disabled`.
Hỏng thì tự sửa (Start Server, Connect trong cửa sổ MCP for Unity của CityBlastU, Unity lên trước khi Play). Không sửa được thì ghi
NEEDS_REVIEW `mcp-down` + 1 dòng `mcp-down: <lỗi>` vào `unity/.loop/run/mcp-flag` + DAILY `skip`; `relay.sh` thấy cờ đó thì bỏ lượt Gemini thay vì để nó chạy mù.
Gemini làm điều tương tự ở bước 0 lượt của mình: MCP không trả lời → ghi DAILY `skip mcp-down`, không commit.

**Gemini (test):** đọc `GEMINI.md`, `handoff.md`, diff → Play mode: L1–5 theo BENCH §A (P rồi B, ghi %, 5 lần một level), checklist
`unity/README.md` §5, chụp màn hình trước BLAST / giữa sập / thẻ kết quả vào `unity/mac-shots/<commit>/` (PNG portrait ≤ 1 MB)
→ ghi report, dòng đầu `VERDICT: PASS|FAIL`. Không chắc → FAIL kèm lý do.

**Gemini (việc riêng, R&D khi hết việc art: GEMINI.md mục R&D, Khai 17/12):** so feel Unity với bản web (cùng level, cùng plan), so với ghi chú feel trong `docs/`;
art theo `docs/STYLE-GUIDE.md`, lưu vào chỗ Claude chỉ định trong việc; đề xuất ≤ 5 việc `proposed`. Repo public: không đưa ảnh/video
hay tên game khác vào repo.

## 7. Hàng đợi khởi đầu (đã cũ — hàng đợi sống và LỘ TRÌNH ở `unity/.loop/QUEUE.md`) (từ MAC-REPORT bdac7d0; Lead xếp lại khi đưa vào BACKLOG)
| id | ai | trạng thái | việc |
| --- | --- | --- | --- |
| U-01 | claude | blocked (chờ Khai 17/12: đụng `Packages/manifest.json`, Khai giữ file này không commit; gate cấm agent sửa `Packages/`) | Compile sạch trên editor 6000.7.0f1 của Mac; xử lý stash "mac local unity upgrade" (manifest / ProjectVersion) theo một hướng, ghi lý do |
| U-02 | claude | ready | Commit các file `.meta` Unity sinh ra cho asset/script mới (thiếu meta = reference vỡ khi revert/checkout) |
| U-03 | claude | ready | Bảng chữ cẩu "LEVEL n" ở Home trống chữ (MAC-REPORT obs. 2) |
| U-04 | claude | ready | Sau L5 Home ghi "PLAY Level 6" dù chỉ có L1–5 (obs. 3): theo PORT-NOTES D1 |
| U-05 | claude | ready | Luồng Map replay: thắng L1 xong tự nhảy vào L5 (obs. 4), kiểm `App.PlayLevel` / Map / GoHome |
| U-06 | claude | ready | Overlay báo physics x3 bước/khung (obs. 5) trong khi README nói tối đa 2 |
| U-07 | claude | ready | Số coin trên thẻ L5 đổi khi thẻ đang hiện (obs. 6) |
| U-08 | claude | proposed | L4/L5 thấp hơn web 5–7 điểm (BENCH §A): đo lại 5 lần, rồi đề xuất chỉnh bond k / solver, ≤ 2 vòng |
| U-09 | claude | proposed | Build iOS/Android chạy trên điện thoại Khai để đo fps thật (BENCH) |
| U-11 | gemini | ready | Thiếu 4 sprite UI (log Unity khi test 16/12): `ui-badge-check-green`, `ui-notch-green`, `ui-dock-gameplay`, `ui-badge-stock-navy`. Vẽ theo `docs/STYLE-GUIDE.md`, đặt vào `Assets/Resources/UI/` đúng tên code đang gọi; xong thì log không còn cảnh báo thiếu sprite |
| U-10 | gemini | ready | Bảng so feel web vs Unity cho L1–5: thời điểm vỡ đầu, độ dài sập, camera, âm thanh; mỗi chênh lệch 1 dòng có số |
