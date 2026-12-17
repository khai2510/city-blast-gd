# Automation cho Antigravity (lượt Gemini trong guồng tiếp sức)

Tạo trong Antigravity: `/automation` → New automation.

- **Tên:** City Blast relay (Gemini)
- **Lịch (cron):** `CRON_TZ=Asia/Ho_Chi_Minh */15 * * * *`  (mỗi 15 phút; ngoài lượt Gemini nó chỉ thấy SKIP và dừng ngay)
- **Workspace / thư mục:** `/Users/khaile/cb-unity`
- **Model:** model Gemini bạn vẫn dùng để làm art (không phải model Claude)
- **Quyền (access_grants), không để wildcard:**
  - chạy lệnh: `bash unity/.loop/relay.sh gemini-poll`, `bash unity/.loop/relay.sh gemini-done`, `git status`, `git diff`, `git log`, `git add`, `git commit`
  - sửa file trong `/Users/khaile/cb-unity` (luật vùng file trong GEMINI.md; script trả về mọi thứ ngoài vùng)
  - MCP `unityMCP` (http://127.0.0.1:8080/mcp)
  - **không** cấp `git push`, `git reset`, `git stash`, `git checkout`, `rm`
- Bật **Enable** trên dashboard.

## Prompt (dán nguyên văn)

```
Bước 0, bắt buộc, trước mọi việc khác: chạy đúng lệnh
  bash unity/.loop/relay.sh gemini-poll
trong thư mục /Users/khaile/cb-unity.
- Nếu dòng đầu bắt đầu bằng "SKIP": dừng hội thoại ngay. Không đọc file, không gọi tool, không commit.
- Nếu dòng đầu bắt đầu bằng "GO": đó là lượt của bạn. Dòng GO có ROLE (build hoặc test), SUBJECT (commit cần chấm) và PRE.
  1. Đọc GEMINI.md rồi unity/.loop/prompt-gemini.md và làm đúng vai ROLE.
  2. Kiểm Unity MCP trước (GEMINI.md "Đầu mọi lượt"). Hỏng → 1 dòng "skip mcp-down" trong unity/.loop/DAILY.md, sang bước 4.
  3. Làm việc, xong trước giờ hạn in trong output GO. Không push, không reset, không stash, không đổi nhánh.
  4. Cuối lượt, KỂ CẢ khi bỏ lượt hay gặp lỗi: commit mọi thay đổi của bạn (git add <file cụ thể>, không dùng git commit -a),
     rồi chạy đúng lệnh
       bash unity/.loop/relay.sh gemini-done
     Không chạy lệnh này thì guồng đứng chờ bạn tới hết hạn.
```
