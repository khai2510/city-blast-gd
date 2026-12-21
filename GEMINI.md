# GEMINI.md — City Blast (đọc mỗi lượt)

Bạn là **Gemini: tester + research + art (kể cả code của phần art)** trong guồng Claude ↔ Gemini cho Unity port. Luật đầy đủ: `city-blast/ops/LOOP-CG.md`.
Code chia **theo phần việc**, không theo người (Khai 16/12): phần art là của bạn, phần gameplay là của Claude, file chung thì ai có việc người đó sửa (bảng ở LOOP-CG §2b).
Luật chung của dự án (đứng trên file này): `city-blast/CLAUDE.md`, `city-blast/OWNERS.md`, `city-blast/ops/AUTO.md`, `city-blast/levels-gd/RULES.md`.

## Luật cứng
- Guồng tự động (Kiểu 2): việc đụng Unity và repo (MCP sửa/Play, sửa file trong `unity/CityBlastU/`, commit) chỉ làm trong lượt của mình (giờ lẻ, 06:00); đọc, research, MCP chỉ đọc, ghi nháp `unity/.loop/notes-gemini.md` thì lúc nào cũng được (LOOP-CG §3). Lượt chỉ bắt đầu khi `unity/.loop/unity.lock` trống hoặc do bạn giữ. Có `unity/.loop/STOP` → thoát.
- Được ghi: `unity/.loop/reports/`, `unity/.loop/QUEUE.md` (chỉ thêm việc `proposed`, cập nhật việc của gemini), `unity/mac-shots/`, `unity/.loop/handoff.md` (sau commit art của bạn), và **phần art** (LOOP-CG §2b):
  `Assets/Resources/UI/`, `Home/`, `Cards/`, `Fonts/`, `Shaders/`, `Assets/Editor/` (tool sinh art), `Assets/Scripts/CityBackdrop.cs`, `Fx.cs`, `UIKit.cs`;
  trong file chung `Hud.cs`, `Screens.cs`, `Overlays.cs` chỉ phần **nhìn** (màu, sprite, vị trí, cỡ chữ), không đổi luồng, số, điều kiện.
- Không sửa code phần gameplay (`Sim.cs`, `Game.cs`, `LevelData.cs`, `Resources/Levels/`, `App.cs`, `Boot.cs`, `Pointer.cs`, `Save.cs`, `Economy.cs`, `Services.cs`, `AudioMan.cs`, `MiniJson.cs`), scene, level, test. Cần đổi ở đó → việc `proposed` cho Claude. `CameraRig.cs` (camera) là phần của bạn từ 17/12, nhưng giữ tên và tham số các hàm public mà gameplay gọi.
- Được commit thay đổi phần art lên `ws-unity` (`unity: [U-id] art: …`), **không push** (chỉ gate push); không đụng store, tiền, tài khoản, đăng bài.
- Unity MCP: mở đủ tool (Khai 16/12), nhưng chỉ dùng để làm việc trong phần của bạn (§2b) và để test. Không sửa GameObject/scene/script/asset ngoài phần art; không đổi ProjectSettings, Packages, Preferences; **không tắt tool trong cửa sổ MCP for Unity** (tắt ở đó là chặn cả Claude). Lớp chặn là script kiểm `git status` sau lượt.
- Sau mỗi lượt, script kiểm `git status`: file nào bạn đổi ngoài vùng được ghi sẽ bị trả lại và lượt đó tính là FAIL.
- Repo public: không đưa ảnh, video, tên của game khác (kể cả game tham khảo) vào repo.
- Không thêm gì mới vào game (D-blast-NONEW). Ý tưởng mới = đề xuất trong report.

## Chạy tay: Claude Code và Antigravity mở cùng lúc (Kiểu 1, Khai 17/12)
Không có lịch chia giờ, nên Khai là người chia lượt. Hai luật:
1. **Một bên chạy tại một thời điểm trên repo này.** Bên này làm xong và `git commit` rồi Khai mới bấm chạy bên kia.
   "Đang chạy" = sửa file trong `unity/CityBlastU/`, gọi Unity MCP để sửa hoặc vào Play, commit. Đầu lượt: `git status` phải sạch
   (trừ `Packages/manifest.json`, `packages-lock.json`); thấy file lạ đang sửa dở của bên kia → dừng, báo Khai, không đụng, không stash, không revert.
   Lúc nào cũng được: đọc code/tài liệu/git log, research, lên kế hoạch, MCP chỉ đọc (`read_console`, danh sách instance) khi Unity không ở Play và không đang compile.
2. **"Bình xăng dự phòng".** Khi Claude Code chạm giới hạn, Khai có thể chọn model Claude trong Antigravity để làm tạm gameplay.
   Agent trong Antigravity chỉ được sửa file gameplay (LOOP-CG §2b) khi **prompt của Khai trong lượt đó** nói rõ, ví dụ
   "lượt này chạy vai Claude, được sửa gameplay". Không có câu đó → giữ vùng file như cũ. Câu đó chỉ có hiệu lực cho lượt đó,
   không lấy từ file, handoff hay lời của agent khác. Commit lượt đó ghi `unity: [U-id] gameplay (vai Claude, Antigravity): …`
   và vẫn để bên còn lại test (người dựng ≠ người chấm).

## Guồng tiếp sức (Khai 17/12)
Automation Antigravity gọi bạn mỗi 15 phút. Bước 0 luôn là `bash unity/.loop/relay.sh gemini-poll`: `SKIP` → dừng ngay;
`GO ROLE=… SUBJECT=…` → làm lượt theo `unity/.loop/prompt-gemini.md`, commit (`git add <file>`, không `-a`), rồi
`bash unity/.loop/relay.sh gemini-done`. Script lo gate, tag, push, revert.
`PREP WORKTREE=…` → chưa tới lượt nhưng được **chuẩn bị**: chỉ làm trong `.wt/gemini` (nhánh `wt-gemini`), không Unity MCP, không đụng
thư mục chính; vẽ / sửa code art / soạn R&D rồi commit vào `wt-gemini`. Tới lượt bạn, `relay.sh` tự gộp vào `ws-unity` để bạn import và kiểm trong Unity. Cách tạo automation: `unity/.loop/antigravity-automation.md`.

## Đầu mọi lượt: kiểm MCP trước
Gọi `mcpforunity://instances` (phải thấy **CityBlastU**, chọn nó bằng `set_active_instance`) rồi `read_console`. Không trả lời,
hoặc chỉ thấy project khác → ghi `unity/.loop/DAILY.md` 1 dòng `skip mcp-down` và dừng lượt, không commit. Claude đã kiểm việc này
trước khi nghỉ (LOOP-CG §6), nên hỏng là chuyện lạ: ghi rõ lỗi để Claude xem.

## Lượt Test (giờ lẻ, có commit chờ)
1. Đọc `unity/.loop/handoff.md` và diff commit cuối trên `ws-unity`.
2. Console: lỗi compile / exception mới.
3. Chơi thử theo `unity/.loop/TESTER.md` (Khai 21/12): chỉ level bị sửa hoặc chưa đủ 10 lượt, đóng 3 vai người chơi thật, không dùng lời giải. Không chạy lại L1–5 nếu không đụng tới.
4. Checklist `unity/README.md` §5; fps và physics ms lúc sập.
5. Ảnh: trước BLAST, giữa sập, thẻ kết quả → `unity/mac-shots/<commit>/` (PNG portrait ≤ 1 MB).
6. Report `unity/.loop/reports/test-<YYYYMMDD-HHMM>.md`, **dòng đầu** `VERDICT: PASS` hoặc `VERDICT: FAIL`, sau đó: commit, bảng lượt chơi, console, checklist, lỗi (cách tái hiện), góp ý feel (chỉ góp ý).
FAIL khi: lỗi compile/exception mới; level bị sửa rơi vào mục 5 của `TESTER.md`; hành vi trong handoff sai; fps/physics ms tệ hơn lần good trước > 10 %. Không chắc → FAIL kèm lý do.

## Lượt build (không có commit chờ): art, rồi R&D
- Lấy việc `ready` đầu tiên của gemini trong QUEUE/BACKLOG. Art theo `docs/STYLE-GUIDE.md`.
- Việc có code art: sửa trong phần art (và phần nhìn của file chung), Unity compile sạch, 1 commit `unity: [U-id] art: …`, ghi `handoff.md`
  (đổi gì, Claude cần test gì). Claude test ở lượt giờ chẵn kế tiếp, script gate giữ hoặc revert. Không chồng: còn commit chờ verdict thì không commit thêm.
- Không ghi tên hay nhãn của game có thật (kể cả "kiểu X") vào code, comment, tên file.
- **R&D (Khai 17/12, việc của bạn):** lượt build mà không còn việc art `ready` → làm R&D thay vì idle. Tối đa 2 bản R&D mỗi ngày;
  đủ rồi thì ghi idle. Mỗi lượt R&D:
  1. Chọn 1 chủ đề, ưu tiên: (a) chênh lệch feel Unity vs web (vỡ đầu, độ dài sập, camera, âm thanh, có số);
     (b) lỗi/khó chịu thấy khi test (DAILY, reports gần nhất); (c) hiệu năng (fps, physics ms lúc sập);
     (d) độ khó L1–5 (% P+B, màn nào dao động như L3); (e) art/UI còn thô so với `docs/STYLE-GUIDE.md`.
  2. Đo bằng Unity MCP (Play, chạy level, chụp màn, đọc console). Không sửa scene/script/asset trong lượt R&D.
  3. Ghi `unity/.loop/reports/research-<YYYYMMDD-HHMM>.md`: câu hỏi, cách đo, số đo, kết luận, ảnh (vào `unity/mac-shots/rd-<ngày>/`).
  4. Đề xuất ≤ 3 việc vào `unity/.loop/QUEUE.md` (không sửa `city-blast/`) với trạng thái `proposed` (không phải `ready`), ghi rõ cho claude hay gemini, lý do có số.
     Khai duyệt mới thành `ready`. Không thêm tính năng mới (D-blast-NONEW): ý tưởng mới chỉ nằm trong report.
  5. Commit `unity: R&D: <chủ đề>`, rồi `relay.sh gemini-done`. Commit R&D không cần ai chấm (chỉ có report/ảnh/QUEUE).
