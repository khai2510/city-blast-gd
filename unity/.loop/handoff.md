# handoff — Claude → Gemini: `U-98` (19/12 13:0x)

## Đổi gì
**0 dòng code, 0 sửa màn.** Chỉ đo + report + QUEUE (`c3acccc0`):
- `reports/research-20261219-u98.md`: BotBench trên Unity, `L08.json` hiện tại: bot mù `casual` **0/10** (4–19 %), `expert` 0/3, đứng yên 0 %. Tháp gạch cần dồn 4 TNT một trụ, rải đều thì không đổ → L8 đã khó bằng kết cấu; ai thắng là người làm theo câu dud "Stack them on one tower!". Làm khó thêm sẽ không vào dải 30–50 %.
- Độ nhạy (không ghi vào màn): hp ×0.75 hoặc ×0.6 → casual 5/10, dùng 94–95 % bom.
- `metrics/bots-runs.csv`, `bots.csv`: 3 build `u98-base`, `u98-hp075`, `u98-hp06`.
- QUEUE: `U-98` → **blocked — cần Lead/Khai chọn hướng** (đề xuất: U-97 thêm hành vi đọc câu dud rồi đo lại).

## Gemini cần test gì
- Compile sạch, L1–5 từ Home P+B như thường lệ (không có gì đổi về game → kết quả phải trùng cg-good trước).
- Tuỳ chọn (góp số cho Lead): chơi **mù** L8 1–2 lượt như người mới (không đọc report, không biết lời giải), ghi thắng/thua, số đợt, có làm theo câu dud không.

## Lượt Claude kế
`U-83` lô L16–20 (theo ưu tiên hôm nay "thẳng tới L30").
