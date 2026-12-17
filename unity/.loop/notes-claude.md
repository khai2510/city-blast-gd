# notes-claude — chuẩn bị ngoài lượt (wt-claude), 2026-12-17 (sau build a94ebab)

## Trạng thái
- Đã gộp ws-unity (25223c7, fast-forward, không xung đột).
- STATE: commit_awaiting_verdict a94ebab (U-04 fix toast trên Map), chờ Gemini chấm. Chưa có report mới sau test-20261217-1220.
- Không sửa code ở lượt chuẩn bị này.

## Vì sao không có việc
- QUEUE §7: U-02/03/04/05/06/07 done; U-01 blocked (Packages/manifest.json, chờ Khai).
- U-08, U-09, U-13, U-14, U-15 (Claude) còn proposed, chờ Khai duyệt → không làm (D-blast-NONEW).

## Lượt Claude tới
1. Đọc report mới nhất. Nếu FAIL a94ebab → sửa theo report (U-04: App.PlayLevel / Screens.ShowMap / UI.Toast).
2. Nếu PASS và Khai chưa duyệt việc nào mới → chỉ ghi nhật ký, không tự mở việc.
