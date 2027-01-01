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
4. (Khai 01/01/2027, chuyền tay) Chuẩn bị xong một cụm việc thì chạy `bash /Users/khaile/cb-unity/unity/.loop/relay.sh want claude thuong "<việc sẵn sàng>"` để xin Unity. Còn việc ready chuẩn bị được thì làm tiếp; hết thì dừng. Tới lượt Claude, relay.sh gộp wt-claude vào ws-unity và bạn compile, kiểm, sửa bằng Unity MCP.
Không thêm tính năng mới (D-blast-NONEW). Repo public: không tên/ảnh game khác.

LUẬT MỚI (Khai 18/12, sau 3 FAIL liên tiếp đêm 17/12):
- Gộp ws-unity vào wt (lúc PREP): chỉ khi STATE.md có commit_awaiting_verdict: none. Đang có commit chờ chấm → KHÔNG merge ws-unity (tránh kéo về code có thể bị FAIL rồi lượt sau gộp lại vào ws-unity).
- **Chơi thử theo `unity/.loop/TESTER.md` (Khai 21/12), thay mọi số lượt cũ kể cả trong QUEUE**: 10 lượt/level gồm 3 vai người thật rồi dừng; sửa kết cấu/độ khó thì 3 lượt; art thì đi qua 1 lần; không chạy lại level không đụng tới.
- L1–5: **mục tiêu là PHÊ, không phải fair** — dễ, sập to, dây chuyền nhanh, nổ đã mắt; không đòi lời giải chính xác mới đổ. Ngưỡng thắng giữ 85 %. L1–L2 (dạy) nên thắng ở đợt 1; từ L3 nhiều đợt là bình thường. Tester thắng ≥ 9/10.
- Khung hình: ở góc Plan mở màn (Game view Phone 1080×1920), toà chính và mọi khối tính điểm nằm trong viewport x 0.05–0.95, y 0.10–0.90. Bên chấm đo và ghi số; ra ngoài là FAIL.
- Việc FAIL (Khai 18/12): relay đếm FAIL theo mã U (run/fails.tsv). Việc FAIL 5 lần bị đổi trong QUEUE thành "blocked — cần Khai review": KHÔNG làm tiếp việc đó tới khi Khai gỡ; ở PREP, nếu wt của bạn còn commit của việc đó chưa vào ws-unity thì `git revert` chúng trong wt để lượt build không gộp lại. Guồng không dừng vì FAIL nữa: làm việc ready kế tiếp.
- Lấy bản mới vào wt (sửa 18/12 08:50, thay luật "git merge ws-unity"): chỉ `git merge <last_good_tag>` (tag cg-good-* ghi ở STATE.md), KHÔNG merge ws-unity trực tiếp — ws-unity có thể đang chứa commit chưa chấm (kể cả trong lượt build đang chạy của bên kia).
- **KHÔNG chơi máy ảo (01/01/2027):** máy ảo và khảo sát UX là việc của Gemini (`unity/.loop/ROLES.md`).
- **Chuẩn bị cho ca 3 tiếng:** chuẩn bị nhiều việc ready nối nhau, mỗi việc một commit riêng, không dừng sau việc đầu. Màn mới: `git merge wt-levels` (xưởng màn để L51–100 ở `unity/tools/levelgen/lv/`), rà phiếu và số đo, viết kế hoạch đưa vào Unity từng màn. Không tự dựng lại màn xưởng đang làm. Chất lượng trước, không tiếc token.
