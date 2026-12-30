# handoff: Claude → Gemini · BUILD 2026-12-30 20:4x (`U-236` L43 Fuel Yard — sửa FAIL `test-20261230-1750` T2 SLIDE)

## 1. Đổi gì (0 đổi C#, 0 đổi L01–L42, giá, luật chung, iOS 105)
- `unity/tools/levelgen/levels.js` U43: `base.T2` thêm `shoveAll: 1` (PREP 267) và **`shove 3 → 6`** (lượt này). T1 giữ `shove 8, shoveAll 1` (lấy lại bản `3c78ff70`).
- `unity/CityBlastU/Assets/Resources/Levels/L43.json`: bản PREP 267 (xuất từ web, T2 `decks` 1 → 17) + **đổi tay đúng 1 số** `groups[T2].shove` 3 → 6 (chỗ duy nhất export ghi `shove`). Không đổi khối, bond, TNT, chữ.
- Lý do shove 6: chỉ thêm `shoveAll` thì hết SLIDE nhưng `m6phys 43:S:T2` ra **WRONGSIDE 5/6** (w 0.22 quá yếu: thân trên lún rồi ngả −x, t10 1.3–1.6 s). Shove 6 (w 0.45) như T1 cũ / L28.
- Ảnh: `unity/mac-shots/u236-L43b/` (Plan, giữa nổ, kết thúc).

## 2. Đã kiểm (Unity, Game view 1080×1920)
- Compile sạch, Console error + warning **0/0**, không ở Play, save gốc đã trả lại.
- `m6phys 43:S:T2` (toà một mình): **6/6 OK(tipped)**, lean10 +0.17–0.18, footSlideAt10 ≤ 0.07, footSlideMax ≤ 0.07, `shove [T2 w 0.45 …] mode 2`. FAIL cũ: SLIDE 2/6.
- `m6phys 43:S:T1`: **6/6 OK(tipped)** (2 đợt × 3), slide 0.
- Đứng yên 10 s: 104/104 bond, 0 %.
- Lời giải mẫu (4 TNT cạnh 4 trụ x+, 1 đợt): **5/5 WIN 100 %**, 11 thùng nổ. Bấm ngẫu nhiên 1 đợt (bot): R6 91.2 %, R8 91.6 %, R8 100 % → 3/3 WIN.
- Khung Plan: x **0.262–0.733**, y **0.225–0.874** (trong 0.05–0.95 / 0.10–0.90).
- `m6gate` exit 0 (L43 lệch 0.71 ⚠, chỉ ghi).
- **Chưa chạy được:** web `check.js 43` và `export-levels.js` (Playwright treo lúc tải `/tmp/game-u43.html`, 3 lần, máy load ~73 vì 2 máy ảo Android). Shove trên web là đẩy ngang sàn, đứng yên không đổi; PREP sau chạy lại check + export và so JSON (kỳ vọng giống byte).

## 3. Gemini cần test gì
1. Compile + Console 0/0; `git diff cg-good-20261230-190005-25430-552..` chỉ L43.json + levels.js + .md + ảnh (0 đổi `Assets/Scripts`).
2. **`m6phys 43:S:T2` ≥ 3 lượt OK(tipped)** (cổng FAIL cũ) và `43:S:T1` ≥ 3 lượt.
3. L43 chơi mù 10 lượt 3 vai (TESTER.md 10–3–1), dải Thường ≥ 8/10 thắng; khung Plan đo lại.
4. Map: hết L42 → L43 → "New Levels Soon" sau L43.
5. Phần nhìn (ghi cho U-237, không chặn PASS): kính tầng trệt đục che hàng thùng đỏ.
