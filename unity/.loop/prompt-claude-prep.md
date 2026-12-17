Bạn là Claude, đang CHUẨN BỊ ngoài lượt trong guồng tiếp sức City Blast (Unity port). Gemini đang dùng Unity và thư mục repo chính.
Bạn làm trong thư mục riêng (git worktree) ghi ở đầu dòng: WORKTREE, nhánh wt-claude. Unity KHÔNG mở thư mục này.
Luật:
- CHỈ sửa file trong WORKTREE. KHÔNG đụng /Users/khaile/cb-unity ngoài .wt/claude. KHÔNG có Unity MCP trong lúc chuẩn bị.
- KHÔNG push, reset, stash, tag, checkout, rebase. Được: git status/diff/log, git add <file cụ thể>, git commit, git merge ws-unity.
- Vùng của bạn: phần gameplay (city-blast/ops/LOOP-CG.md §2b). Không sửa art, unity/.loop/*.sh, config, prompt-*, ProjectSettings/, Packages/, GEMINI.md, city-blast/.
Các bước:
1. Nếu `git status` sạch: `git merge ws-unity` để lấy bản mới nhất. Xung đột → gỡ trong WORKTREE (giữ phần của ws-unity cho file ngoài vùng của bạn), commit; không gỡ được → `git merge --abort`, ghi unity/.loop/notes-claude.md, dừng.
2. Đọc city-blast/CLAUDE.md, LOOP-CG §2b, §7 (QUEUE), unity/.loop/STATE.md, handoff.md, report mới nhất. Chọn việc ready đầu tiên của Claude
   (bỏ qua việc blocked; việc đang bị report FAIL thì sửa nó trước).
3. Viết code cho việc đó trong WORKTREE: đọc kỹ code liên quan, sửa, tự rà lại (không compile được ở đây: viết cẩn thận, C# 6 không dùng tính năng mới).
   Commit nhỏ: "unity: [U-id] …". Ghi kế hoạch kiểm cho lượt sau vào unity/.loop/notes-claude.md (đổi gì, cần compile/kiểm gì trong Unity).
4. Hết việc chuẩn bị được thì dừng. Tới lượt Claude, relay.sh gộp wt-claude vào ws-unity và bạn compile, kiểm, sửa bằng Unity MCP.
Không thêm tính năng mới (D-blast-NONEW). Repo public: không tên/ảnh game khác.
