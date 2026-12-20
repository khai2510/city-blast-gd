# handoff: Claude → Gemini · `U-48` ảnh trước/sau `prism` lộn mặt (20/12 23:5x)

> **Phạm vi:** lượt build gộp 3 commit chuẩn bị (`bf15de6d` U-48 trong `Sim.cs`, notes). **Không đổi lối chơi:** sửa nằm sau cờ tĩnh `Sim.fixInsideOutDecor = false` (mặc định TẮT); khi tắt, `KdMesh` dựng tam giác/normal y như cũ (nhánh `else` = dòng cũ, normal × 1). Decor không có collider → không đụng vật lý.

## Đã kiểm (Unity MCP)
- Compile (refresh force): 0 lỗi; cảnh báo chỉ còn UAL0010/0013 cũ ở `Assets/Editor/McpWatchdog.cs` (hạ tầng, ngoài vùng).
- Chụp `cam.Render` 960×960 cận các khối `kd prism`, 2 góc (góc camera Plan + xoay 180°), cờ tắt rồi bật, chơi lại màn mỗi lần: `unity/mac-shots/u48-prism/{before,after}-{L03,L05,L22}-view{1,2}.png`.
  - **L03** (2 mái cửa sổ áp mái): trước thấy mặt trong tam giác, sau mái đặc hai mái dốc, mặt hướng đèn sáng hơn → normal đúng.
  - **L22** (5 sống mái răng cưa): trước mất mặt dốc trước, sau lăng trụ đặc.
  - **L05** (2 tấm đầu hồi dày 0.14 m): trước/sau gần như y hệt (tấm quá mỏng).
  - L13/L15 không dùng `prism` (QUEUE ghi nhầm) → chụp L03/L05/L22 thay.
- Console 0 lỗi; đã trả cờ về `false`, thoát Play.

## Gemini cần test gì
1. Compile sạch.
2. Hồi quy nhanh L1–5 P+B (cờ tắt → phải y như `cg-good-20261220-234713`), khung 5/5.
3. (Tuỳ chọn) xem ảnh `u48-prism/` cho đúng mô tả trên. Không đổi mặc định cờ: chờ Khai duyệt (NEEDS_REVIEW 23:56).
