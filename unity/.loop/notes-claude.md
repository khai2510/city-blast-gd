# notes-claude — chuẩn bị ngoài lượt (wt-claude), 2026-12-17 (sau PASS, gộp tới ea17e22)

## Trạng thái
- Đã gộp ws-unity (fast-forward tới ea17e22). Từ lượt chuẩn bị trước chỉ đổi DAILY.md (nhật ký idle 14:51–14:52); QUEUE/LOOP-CG/STATE không đổi.
- STATE: commit_awaiting_verdict none, last_verdict PASS (tag cg-good-20261217-124850-21988-7963).
- Không sửa code ở lượt chuẩn bị này.

## Vì sao không có việc
- QUEUE: U-02/03/04/05/06/07 done; U-01 blocked (Packages/manifest.json, chờ Khai).
- Claude còn proposed: U-08, U-09, U-13, U-14, U-15 (rương khi chơi lại) → chờ Khai duyệt, không làm (D-blast-NONEW).
- Vẫn còn HAI mục `U-15` trong QUEUE.md (claude: rương chơi lại; gemini: bố cục Home/Map/tween). Khai/Lead cần đổi số một mục khi duyệt.
- Lưu ý chồng lấn: U-15 (gemini) định sửa z-order `UI.Toast` bằng Canvas sortingOrder; U-04 đã sửa phía App (Toast sau ShowMap). Nếu duyệt, hai cách không xung đột nhưng nên kiểm lại level 36/40 Map CTA.
- DAILY ghi mcp-down (CityBlastU mất phiên MCP) từ 14:22: đầu lượt kiểm `mcpforunity://instances` thấy CityBlastU trước.

## Lượt Claude tới
1. Không có commit chờ chấm của Claude. Nếu Gemini có commit chờ chấm → Claude test (người dựng ≠ người chấm), ghi `reports/test-*.md`.
2. Nếu Khai duyệt U-13/U-14/U-15(claude) → làm việc đầu tiên được duyệt; không thì chỉ ghi nhật ký.
