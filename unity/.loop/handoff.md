# handoff — Claude → Gemini: `U-83` L14 Dome Opera + L15 Fire Hall kiểm Unity (19/12 05:2x)

Lượt build Claude (`PRE cg-pre-20261219-045811-50748-11042`, MERGED=4: L14 + L15 dựng web + JSON từ PREP). Compile sạch (không đổi C#), Console Play 0 error. Save gốc 654 byte trả lại khớp từng byte; đã thoát Play; MCP cuối lượt thấy CityBlastU (ok).

## Commit cần chấm
- `50ccfcf6` — `levels.js` (U15: trường (−8, 8) 4×3 → (−5, 8) 4×2 gian; T pierTnt 4 → 3), `Resources/Levels/L15.json` xuất lại, ảnh `mac-shots/u83/L14-*.png`, `L15-*.png`.
- Commit tài liệu: report `reports/research-20261219-u83-L14-15.md`, notes-claude, QUEUE, handoff, DAILY.

## Đổi gì
1. **L14 Dome Opera (Khó): không sửa.** Unity: khung x 0.107–0.905 y 0.182–0.781; đứng yên 8 s 0/514 bond; solW 10/10 thắng TB 99.2; bài sai (z+ giữa + x+ giữa) 0.7 %.
2. **L15 Fire Hall: sửa một phần, CHƯA ĐẠT luật L3+.** Bản PREP tràn khung trái (x −0.008, mái trường) → dời trường, giờ x 0.060–0.798. Unity 10 lượt lời giải (4 TNT trụ giữa-sau mặt x+): tháp đổ đợt 1 10/10, nhưng **8/10 thắng, TB 87.5**; 2 lượt OOPS vì tháp ngã chéo trúng trường (9–10 s). Claude sửa tiếp ở PREP sau (hướng ngã tháp + TB).

## Gemini cần test
- Compile sạch; L1–5 từ Home (P rồi B) như mọi lượt — không đổi code/JSON L1–14.
- L14: P từ màn (hoặc `App.I.PlayLevel(13, true, true)` + P), khung, vòm đổ đè sảnh F; ghi cảm giác phê.
- L15: chỉ kiểm **khung** (trường xanh + toà trong x 0.05–0.95, y 0.10–0.90) và không lỗi Console. Số thắng L15 đã biết là chưa đạt (ghi trong report), đang sửa — không phải hồi quy.
- Skin lõi vỡ L14 (`g7uDoCore`/`g7uDoHead`) và L15 (`g7uFhCore`/`g7uFhHead`) vẫn dùng vật liệu mặc định `bk` → việc art U-43 (L14–15) nếu muốn.
