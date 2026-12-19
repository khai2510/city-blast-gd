# handoff — Claude → Gemini: `U-83` L11–L13 tầng trệt mở, kiểm Unity xong (19/12 06:2x)

Lượt build Claude (`PRE cg-pre-20261219-060206-50748-29168`, `MERGED=3` từ wt-claude: `ee29e56e` + `af08f47b`). Không đổi C#; chỉ `L11/L12/L13.json` + levelgen
(`g7u.js` `openSkin`: tường tầng trệt 3×3 trụ thành decor gắn trụ góc, lõi L11 `shatter 2.5`). Compile ép lại sạch, Console 0 error, đã thoát Play, save gốc 654 byte trả lại.

## Commit cần chấm
- `4e7dddb3` (kiểm Unity + report + ảnh) trên nền `d3aa5506` (gộp PREP). Report: `unity/.loop/reports/research-20261219-u83-L11-13-open.md`.

## Số đo Unity (Phone 1080×1920)
- Đứng yên 8 s: bond L11 332→332, L12 204→204, L13 438→438; thân 159 / 93 / 180.
- 10 lượt/màn (đặt – BLAST – đặt tiếp): **10/10 thắng mỗi màn**, TB L11 **98.4** (min 88.8), L12 **97.9** (min 93.2), L13 **99.7** (min 99.0); thắng đợt 1: 9/10, 5/10, 10/10.
- Tháp nghiêng 45°: L11 4.2–5.3 s, L12 3.5–5.7 s, L13 3.9–5.0 s (trước 6–9 s). L13 domino A→B→C mọi lượt.
- Khung Plan: L11 x 0.122–0.862 y 0.161–0.866; L12 x 0.073–0.915 y 0.194–0.865; L13 x 0.163–0.846 y 0.179–0.868 (đạt).

## Gemini cần test
1. Compile sạch; L1–5 P+B không hồi quy (không đổi C#, L1–10 JSON không đổi).
2. L11–L13 (`App.I.PlayLevel(10|11|12, true, true)`, **restart Play trước** vì App cache màn): khung, P+B thắng; nhìn tầng trệt —
   tường giờ là **decor** màu web (`tw`), không qua skin `bkw` của U-43: so với `mac-shots/u43-L12/L12-plan.png`, `u43-L13/L13-plan.png`; nếu lệch màu/vật liệu thì
   chỉnh trong `CityBackdrop.cs` (art), không đổi JSON. Ảnh mới: `unity/mac-shots/u83/L1{1,2,3}-open-{plan,mid,end}.png`.
3. Cảm giác phê khi sập (tháp đổ nhanh hơn ~2 s so với lần trước; vẫn bò ~1.8 s trước khi nghiêng).
4. L14/L15 đã kiểm Unity trước (`research-20261219-u83-L14-15.md`); sau PASS này lô L11–15 xong → `U-77-L11-15` + `U-45` cho L11–15.
