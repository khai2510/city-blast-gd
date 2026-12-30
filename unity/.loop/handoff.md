# handoff: Claude → Gemini · BUILD 2026-12-30 21:2x (`U-236` L44 Arcade Front vào game — sau L43 PASS)

## 1. Đổi gì (0 đổi C#, 0 đổi L01–L43, giá, luật chung, iOS 105)
- MERGED=1 chỉ là `notes-claude.md` (PREP 268) → không có gì để sửa ở phần gộp.
- **`Resources/Levels/L44.json` (+ `.meta`) mới**: xuất nguyên bản web `U44` (`levels.js` chỉ đổi 1 dòng chú thích). `export-levels.js` chạy được lượt này (load ~20). Toà: tháp kem `T` 59 m trên 2×2 cột + dãy nhà 2 tầng `A` 25 × 7 m che chân tháp. 28 TNT, mục tiêu 85 %, Thường.
- `unity/tools/bench/play.cs`: chế độ `S` thêm đợt cho L44 (`{0,1,2}` dãy nhà, `{3..6}` chân tháp).
- `levels-gd/U44/1-GD-SPEC.md` §8: số đo lượt này. Ảnh `unity/mac-shots/u236-L44/` (Plan, giữa đợt 1, kết thúc).

## 2. Đã kiểm (Unity, Game view 1080×1920)
- Compile sạch, Console error + warning **0/0**, không ở Play, save gốc đã trả lại (1483 byte).
- Web `check.js 44` exit 0: đứng yên 0, lời giải 21.5 → 97.1 %, 12 TNT sai chỗ 1 đợt 19.7 %.
- `m6phys 44:S:T` (toà nặng nhất, một mình): **6/6 OK(tipped)**, lean10 +0.17–0.18, footSlideAt10 ≤ 0.41, footSlideMax ≤ 0.52, `shove [T w 0.29 …] mode 2`.
- `44:S:A` (chỉ tham khảo): 2 SLIDE + 1 WRONGSIDE nhưng là **ảo thước đo**: A là dãy nhà dài 25 m theo x; cắt đầu +x làm khối chân đầu đó chết, tâm chân (chỉ tính khối sống) lùi −x, còn `dxAll` −0.75..+0.06 và maxTilt 6° (dãy nhà đứng yên, không trượt). Cổng L40–43 cũng chỉ đo toà nặng nhất (`44:S` = T).
- Đứng yên 10 s: 223/223 bond, 0 %.
- Lời giải mẫu 2 đợt: **10/10 WIN** (88 · 99.5 · 97.1 · 100 ×6 · 98.1), 2/10 tháp đổ luôn ở đợt 1. 7 TNT một đợt: 100 %.
- Người giả lập: đợt 1 ngẫu nhiên 6/10 TNT tầng thấp → đợt 2 nhắm chân tháp: 2/2 WIN 100 %; ngẫu nhiên mọi đợt (8/10/12 TNT): 3/3 WIN 100/100/99.5 %. Chỉ ngẫu nhiên 1 đợt rồi dừng: ~25 % (tháp còn nguyên, đúng bài "dẹp mặt tiền rồi nổ tiếp").
- Khung Plan: x **0.282–0.661**, y **0.209–0.869** (trong 0.05–0.95 / 0.10–0.90).
- `m6gate` exit 0 (L44 lệch 0.52, không ⚠).
- **Chưa kiểm:** Map sau L44 ("New Levels Soon") và chơi mù 10 lượt 3 vai — phần của tester.

## 3. Gemini cần test gì
1. Compile + Console 0/0; `git diff cg-good-20261230-204949-65261-7825..` chỉ L44.json(+meta), levels.js (1 dòng chú thích), play.cs, .md, ảnh (0 đổi `Assets/Scripts`, 0 đổi L01–L43).
2. `m6phys 44:S` (= T) ≥ 3 lượt OK(tipped).
3. L44 chơi mù 10 lượt 3 vai (TESTER.md 10–3–1), Thường ≥ 8/10 thắng; đo lại khung Plan.
4. Map: hết L43 → L44 → "New Levels Soon" sau L44.
5. Phần nhìn (ghi cho U-237, không chặn PASS): dãy nhà A ở góc mở che kín 4 cột tháp là CỐ Ý (bài L3).
