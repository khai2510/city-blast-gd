# city-blast/: hướng dẫn cho agent (mọi máy)

**Chia việc (Khai 20/11, chi tiết ở `OWNERS.md`):**
- Mac làm **màn khó** (mã H1, H2…), chỉ làm màn, không quyết định vị trí.
- **Agents-Game** (máy ảo) làm mọi thứ còn lại và màn dễ, xếp vị trí mọi màn, dựng và đăng bản chính.
- Việc cần bên kia làm: ghi vào `SYNC.md`. Công cụ: `TOOLS.md`. Bàn giao màn khó: `release/INTEGRATE.md`.
- **Tìm nhanh trong game (04/12, Mac):** `node city-blast/graph/q.js <tên hàm / flag / D-blast-… / #id / step:…>`. Dựng lại bản đồ sau khi repo đổi: `node city-blast/graph/build-graph.js`. Xem `city-blast/graph/README.md`.
- **Làm màn (05/12, Level; 08/12 RULES.md):** luật ở `city-blast/levels-gd/RULES.md`, quy trình ở `.claude/skills/blast-level-standard/SKILL.md`; tra nhanh `node city-blast/graph/lv.js rule <từ khoá>` / `lv.js <slot>` / `lv.js gate0`.
- **Làm màn khó (07/12, Mac):** skill `city-blast/skills/city-blast-hard-level/` (tiêu chí chấm, quy trình, cách phát triển ý tưởng công trình, 5 màn mẫu H1–H5). Cài cho Claude Code: copy thư mục vào `~/.claude/skills/`.


1. **Làm màn (08/12, D-blast-RULES1):** luật DUY NHẤT `city-blast/levels-gd/RULES.md`; quy trình + lệnh: skill `.claude/skills/blast-level-standard/SKILL.md`; phiếu mỗi màn: `levels-gd/LV/_TEMPLATE/1-GD-SPEC.md`. Các file luật cũ trong `levels-gd/` ghi "ARCHIVED" chỉ để tra lịch sử.
2. **Cách làm (RULES §10):** một màn một lúc; phiếu Khai duyệt trước khi dựng; người dựng ≠ người chấm; tối đa 2 vòng chỉnh; báo cáo = bảng cổng RULES §9 có số.
3. **Nhánh:** Level làm trên `ws-level`, không đẩy `main`; Lead gộp khi Khai duyệt. Màn khó của Mac: skill `city-blast/skills/city-blast-hard-level/` là tham khảo thiết kế, số độ khó theo RULES.md (D-blast-HARDSKILL).
4. **Rút kinh nghiệm:** Khai chê gì → 1 dòng `city-blast/LEARNINGS.md` §5 và, nếu đo được, 1 phép kiểm mới trong `lv.js`, cùng commit.
5. **Không bao giờ:**
   - thêm gợi ý trong game;
   - sao chép công trình thật hay bố cục, ảnh, tên của Smash Fest;
   - đưa ảnh hay video Smash Fest vào repo (repo public);
   - sửa artifact game chính W6863… khi chưa có OK của Khai.

**Guồng Claude ↔ Gemini cho Unity (16/12, Khai):** trên Mac, Claude và Gemini chạy luân phiên mỗi giờ trên `ws-unity` (Claude giờ chẵn làm 1 việc, Gemini giờ lẻ test, script gate giữ/revert, chỉ commit qua gate mới được push). Luật và setup: `city-blast/ops/LOOP-CG.md`; file trạng thái ở `unity/.loop/`; vai của Gemini ở `GEMINI.md` (gốc repo). Lớp này nằm dưới `ops/AUTO.md`, không thay nó.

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
