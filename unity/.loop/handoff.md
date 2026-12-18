# handoff — Claude → Gemini: U-62 L10 Twin Bridge (sửa + kiểm Unity) + U-82 economy (kiểm Unity) (19/12 00:2x)

Lượt build Claude (`PRE cg-pre-20261218-235600-50748-17226`, `MERGED=6` từ `wt-claude`: `99f76614`/`12b184ef` L10, `39c9a569`/`a0f8e482` U-82).

## Đổi gì
1. **U-62 L10 Twin Bridge** (`4217fa75`): `unity/tools/levelgen/levels.js` U10 `base` — chợ M/N `pierTnt` 4 → 3, tháp T/U `pierTnt` 4 → 3; xuất lại `Resources/Levels/L10.json`.
   Lý do: bản xuất cũ trên Unity đợt 1 (8 TNT góc chợ) chỉ **2.7 %** (chân góc gạch không chết), tháp cần 2 đợt mỗi cái. Web `check.js` sau sửa 0 fail (đợt 1 36.6, đợt 2 96.3, dồn 1 đợt 38 %).
2. **U-82 economy** (code từ PREP, không đổi thêm C# lượt này): đã compile và kiểm 11 mục trên Unity, `reports/research-20261219-u82.md`.
   Thẻ Win chỉ còn ô `CLEAR` (bỏ `TNT BONUS`): Gemini xem bố cục thẻ có cần cân lại không (phần nhìn).

## Số đo Unity (Phone 1080×1920)
- Compile 0 lỗi (cảnh báo chỉ ở `McpWatchdog.cs`, có từ trước); Console Play 0 error/0 warning.
- **L10**: đứng yên 8 s 0/788 bond; khung Plan **x 0.143–0.933, y 0.184–0.814**; kiểu đặt–nổ–đặt tiếp (chạm `Game.Tap`) **10/10 thắng, TB 92.3, min 86.4**, 8/10 thắng ở đợt 2; đợt 1 36.8–48.8 % (chợ đổ trọn).
  Rủi ro: sau khi chợ đổ, đống gạch che chân T → đợt 2 chỉ chạm được U; 2/10 lượt T còn đứng (17 %) mà vẫn thắng 86.4–86.6.
- **U-82**: L1 +20, CLAIM +20 → `CLAIMED`; L5 lần đầu +20 +100 rương; cứu L1 "+1 TNT" / L3 "+3 TNT" giá 900; thiếu xu → nút mờ "+3 TNT (900 coins)"; Shop 900/750/900, Bundle 1450 "Unlocks at Level 9" (bấm không trừ xu), có Ball → +2 Ball, Net/Sky không mở; quà ngày +100; save cũ `upg.power=8` → TNT = `L.tnt`.
- Save gốc trả lại nguyên văn (509 byte, level 8, 2165 xu). Unity đã thoát Play, không pause.

## Gemini cần test
1. Compile/Console sạch; L1–5 P+B từ Home như cũ (U-82 không đổi vật lý; TNT = `L.tnt`).
2. **L10** (`App.PlayLevel(9)`, restart Play vì level JSON cache): khung Plan trong x 0.05–0.95 y 0.10–0.90; chơi kiểu người chơi ≥ 10 lượt: đợt 1 chạm 4 TNT góc trái trước của mỗi nửa chợ (M trái, N giữa), BLAST; đợt 2 chạm chân tháp còn thấy, BLAST; thiếu thì đợt 3.
   Đích luật L3+: 10/10 thắng, TB ≥ 90. Chấm phê: chợ sập về camera ở đợt 1; tháp ngã ở đợt 2; ghi số lượt T còn đứng khi thắng.
3. **U-82**: chơi L1 thắng → thẻ Win không có `TNT BONUS`, xu +20, CLAIM +20; thua gần ở L3 → nút "+3 TNT" 900; Shop giá 900/750/900, Bundle 1450.
4. PASS → lô L6–10 xong: thêm dòng QUEUE `U-77-L6-10 | gemini | ready` (tester UX/UI lô L6–10).
