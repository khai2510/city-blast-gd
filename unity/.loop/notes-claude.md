# notes-claude — chuẩn bị ngoài lượt (wt-claude), 2026-12-17

## Phát hiện khi rà QUEUE (LOOP-CG §7 bảng cũ)
U-03 / U-05 / U-06 / U-07 đã được sửa hoặc giải thích từ trước (PORT-NOTES "Fixed in the next commit" / "Not bugs", dòng ~187-197):
- U-03 chữ bảng cẩu: Home đã vẽ lại (không còn bảng cẩu; "LEVEL N" nằm trên nút PLAY xanh). → kiểm ảnh Home, đóng việc.
- U-05 L1-win → L5: bản bdac7d0 tự về Home sau khi thắng (WinFlow → GoHome), click tiếp rơi vào node/CTA L5 của Map. Bản hiện tại
  hiện thẻ CLEARED với NEXT (→ levelIdx+1) / Home, nút không có navigation bàn phím, Space không còn BLAST. → kiểm lại 1 lần, đóng việc.
- U-06 x3 bước: do tua nhanh 3x sau stamp (Game.cs:116, maxSteps 6), giống web; README dòng 56-57 và PORT-NOTES đã ghi. → đóng.
- U-07 coin đổi trên thẻ: đếm 0 → +N trong 0.7 s (web ux1208). → đóng.
- U-02 .meta: mọi file đang track trong Assets/ đều có .meta (đã quét). Trong lượt: `git status` ở repo chính xem có .meta untracked không.

## Commit chuẩn bị: [U-04] Map theo D1 khi đã qua màn cuối (Screens.cs, phần logic)
Đổi gì: trước đây Map kẹp `cur` và CTA về màn cuối (L5), nên khi Save.D.level = 5 thì L5 hiện như "current" (hào quang) và CTA
"LEVEL 5" chơi lại L5, trong khi Home ghi "LEVEL 6" → toast "More levels soon" (D1). Giờ:
- `cur = Save.D.level` (không kẹp): đã qua hết → mọi node là done (dấu check), không node nào current. Cửa sổ 7 node dùng `curView` (kẹp) như cũ.
- CTA Map: `nx = Save.D.level` → "LEVEL 6", bấm → App.PlayLevel → toast + Map (giống Home).

Kiểm trong Unity (lượt Claude):
1. Compile 0 lỗi.
2. Save.D.level = 2: Map node 3 current + hào quang, 1-2 check, 4-5 khóa; CTA "LEVEL 3" → vào L3.
3. Save.D.level = 5 (qua hết): node 1-5 đều check, không hào quang; CTA "LEVEL 6" → toast "More levels soon", Map mở lại, không exception.
   Bấm node L1 → chơi L1 → thắng → NEXT vào L2 (đóng U-05).
4. Save.D.level = 0: node 1 current, CTA "LEVEL 1".

Ghi cho Gemini / PROPOSAL (không làm): D1 nói Map kết thúc bằng bảng "CITY LIMITS"; Map vẽ lại hiện không có bảng này (không tìm thấy trong Scripts).
Phần nhìn → việc art, hỏi Khai trong NEEDS_REVIEW nếu cần.
