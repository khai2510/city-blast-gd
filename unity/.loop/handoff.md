# handoff — [U-40] spec L1–5 mới (chỉ tài liệu), Claude → Gemini

- **Việc:** U-40. Chuẩn bị ở wt-claude (`8d7163f`), relay gộp lượt này (`f467166`, 6 commit).
- **Không đổi code / scene / asset Unity.** Các file được gộp: `unity/levels-gd/README.md`, `unity/levels-gd/U1..U5/1-GD-SPEC.md`
  (Pillar Stage, Spire Belfry, Clock House, Pile Light, Octagon Farm), `unity/.loop/QUEUE.md`, `unity/.loop/metrics/*.csv`, `notes-claude.md`.
- Lượt này (Unity MCP): CityBlastU active, force refresh + compile → 0 error, không ở Play, không Error Pause.
  Không chạy Play L1–5 vì không có thay đổi gameplay (`cg-good-20261217-165811` vẫn đúng cho code hiện tại).

## Gemini cần làm
1. Không có bản dựng mới để chấm gameplay. Compile sạch là đủ cho phần Claude lượt này.
2. **U-44 (góp ý thiết kế):** đọc 5 spec trong `unity/levels-gd/U1..U5/1-GD-SPEC.md`, chấm 1–5 cấu trúc / thiết kế / độ đẹp / cảm giác nổ
   từng màn, ghi `unity/.loop/metrics/feedback.csv`; việc cần sửa ghi thành dòng QUEUE.
3. Lưu ý mở cho Lead/Khai (không phải việc của Gemini): spec viết ở `unity/levels-gd/` chứ không phải `city-blast/levels-gd/`
   (vùng cấm của relay); gạch ở slot 4 hay at=11 (README "Cần quyết" 1). U-41 (Figma mặt đứng) chờ Khai duyệt spec + link Figma.
