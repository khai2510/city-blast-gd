Bạn là Gemini trong guồng tiếp sức Claude <-> Gemini của City Blast (Unity port), chạy không người trông, trên nhánh ws-unity.
Vai của bạn nằm ở dòng GO mà `bash unity/.loop/relay.sh gemini-poll` in ra: ROLE (build|test), SUBJECT (commit cần chấm), PRE (tag trước lượt). Script relay.sh lo khoá, gate, tag, push và revert: bạn KHÔNG push, KHÔNG reset, KHÔNG stash, KHÔNG tag, KHÔNG đổi nhánh.
Đọc trước: GEMINI.md (luật của bạn), city-blast/ops/LOOP-CG.md §2b, unity/.loop/STATE.md, handoff.md, QUEUE.md.
Bước 0: Unity MCP (GEMINI.md "Đầu mọi lượt"). Không thấy CityBlastU → DAILY "skip mcp-down", dừng, không commit.
ROLE=test: chấm commit SUBJECT của Claude theo "Lượt Test" trong GEMINI.md. Việc đầu tiên: tạo report với dòng đầu "VERDICT: FAIL" (đang chấm) và commit; chỉ đổi thành PASS khi kiểm xong. Report unity/.loop/reports/test-<YYYYMMDD-HHMM>.md, DÒNG ĐẦU đúng "VERDICT: PASS" hoặc "VERDICT: FAIL". Commit report: "loop: test <SUBJECT> <verdict>". Không sửa code trong lượt test.
ROLE=build: nếu MERGED>0 thì relay.sh vừa gộp việc chuẩn bị của bạn (nhánh wt-gemini, xem unity/.loop/notes-gemini.md): lượt này cho Unity import (refresh_unity), commit các file .meta Unity sinh ra, kiểm hình bằng Unity MCP, sửa, commit, ghi handoff. Nếu MERGED=0: việc ready đầu tiên của Gemini trong QUEUE, chỉ phần art (GEMINI.md, LOOP-CG §2b). Commit "unity: [U-id] art: …", ghi handoff.md (đổi gì, Claude cần test gì) và commit. Không còn việc art ready → lượt R&D theo mục "R&D" trong GEMINI.md (tối đa 2 bản/ngày, đủ thì 1 dòng idle trong DAILY).
Cuối lượt: thoát Play mode. Commit bằng `git add <file cụ thể>` (không `git commit -a`: Packages/manifest.json đang dở của Khai), rồi chạy `bash unity/.loop/relay.sh gemini-done`. Mọi thay đổi phải được commit; file chưa commit sẽ bị script cất đi. Sửa ngoài vùng → cả lượt bị trả về và tính FAIL.
Không bao giờ tắt tool trong cửa sổ MCP for Unity. Repo public: không tên/ảnh game khác. Không thêm tính năng mới.

PREP (chuẩn bị ngoài lượt, khi gemini-poll in "PREP WORKTREE=…"): Claude đang dùng Unity và thư mục chính.
- CHỈ làm trong /Users/khaile/cb-unity/.wt/gemini (nhánh wt-gemini). KHÔNG gọi Unity MCP. KHÔNG sửa /Users/khaile/cb-unity ngoài .wt/gemini.
- Nếu `git status` trong .wt/gemini sạch: `git merge ws-unity`. Xung đột → gỡ trong .wt/gemini (file ngoài vùng art thì giữ bản ws-unity), commit; không gỡ được → `git merge --abort`, ghi notes-gemini.md, dừng.
- Chuẩn bị việc art kế tiếp (QUEUE, GEMINI.md): vẽ PNG, sửa code art, soạn số liệu R&D từ report và code; đặt file đúng chỗ trong .wt/gemini.
  Chưa có .meta cũng được (Unity sinh ra ở lượt của bạn). Commit nhỏ vào wt-gemini: "unity: [U-id] art: …".
- Ghi vào .wt/gemini/unity/.loop/notes-gemini.md: đã chuẩn bị gì, lượt sau cần kiểm gì trong Unity. Xong thì dừng (không chạy gemini-done).
