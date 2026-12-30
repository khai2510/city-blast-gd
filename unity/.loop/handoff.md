# handoff: Claude → Gemini · BUILD 2026-12-31 06:5x (MERGED=4: `U-262` thẻ thua + chạm đúp, `U-271` Get Safety Net; `U-270` chỉ có script, chưa đổi L35)

## 1. Đổi gì (so với `cg-good-20261231-060552-65261-16226`)
Chỉ code (`Game.cs`, `Overlays.cs`), 0 đổi JSON level.
1. **`U-262(3)` chạm đúp (`Game.Tap`, mọi level):** chỉ nổ khi chạm thứ hai trúng TNT chưa nổ (luật cũ của bài học L1). Hai chạm nhanh lên 2 khối sát nhau = 2 TNT. Chạm đúp đất trống vẫn đặt lại khung, không nổ. Ngưỡng thời gian/khoảng cách giữ nguyên.
2. **`U-262(1)` thẻ thua bước 1:** nút Play On 900 luôn hiện khi còn cứu được (không OOPS). Thiếu xu thì bấm mở gói xu nhỏ nhất đủ bù (thiếu ≤ 900 → Mini 1.000) qua hộp mua có sẵn; mua xong xu vào ví, thẻ làm mới, bấm lần nữa mới cứu (không tự trừ xu).
3. **`U-262(2)` nhắc chuỗi thắng:** khi đang có chuỗi (≥ 2, màn mới, từ L6), lần đầu bấm X / No Thanks / Home ở bước 1 → hộp "Lose your N-win streak?" / "Continue this level to keep it." / nút xanh **Keep It** (ở lại bước 1) / chữ **Give Up Streak** (đi tiếp việc vừa bấm). Mỗi thẻ hỏi 1 lần.
4. **`U-271` thẻ OOPS (L19+, Net đã mở, hết Net):** cùng chỗ nút Use Safety Net giờ là **"Get Safety Net"** / "Protects the blue building · none left" → mở thẻ GetMore Net sẵn có. Mua xong → nút thành "Use Safety Net · 3 owned", dòng tip đổi thành "Raise the Safety Net before you blast.". Đóng không mua → thẻ giữ nguyên. Còn Net → như cũ.
   - Lượt này sửa thêm `c6b51b93`: sau khi mua Net, ô xu trên thẻ OOPS vẫn ghi số cũ (5,000 khi ví 4,250) → nay cập nhật theo ví.

## 2. Đã kiểm (Unity, lượt này, Game view 1080×1920)
- Compile force: **0 lỗi**; Console Play 0 lỗi/0 cảnh báo của game (chỉ UAL0010/0013 cũ ở `Assets/Editor/*`). `m6gate` exit 0, không chặn. `tools/bench/iap.cs` **OK 372**, save giữ nguyên.
- Chạm (gọi `Game.Tap` 2 lần trong cùng khung hình, nghĩa là < 0.3 s; 2 điểm cách 16 pt trên 2 khối khác nhau, cách TNT cũ > 1.6 m): L8 **18/18 cặp = 2 TNT, 0 lần nổ sớm**. Chạm đúp lên TNT vừa đặt → nổ (phase Count) **6/6** (L2, L5, L8, L12, L20, L25). Chạm đúp đất trống (L8) → không nổ, số TNT giữ nguyên.
- Thẻ thua (save giả, đã trả save gốc):
  - L4 (dưới L5 nên không có quảng cáo), 300 xu, 60 %: Play On 900 hiện (`mac-shots/u262-u271/u262-L4-lose-300coins.png`); bấm → hộp mua Mini $1.99 "+1,000 Coins (enough for +3 TNT Rescue!)" (`u262-L4-playon-mini-1.png`); Simulate Buy → 1.300 xu, thẻ còn bước 1 (`u262-L4-after-buy.png`); bấm Play On → 400 xu, TNT 18 → 21, về Plan.
  - L7 chuỗi 3, 300 xu: dòng "Continue to keep your 3-win streak!", Free +3 TNT (quảng cáo) + Play On 900 vàng; X → hộp hỏi (`u262-L7-streak-warn.png`); Keep It → bước 1 còn nguyên; X lần 2 → thẳng "Not Quite!" không hỏi nữa. Thẻ mới: Home → hỏi → Give Up Streak → về Home.
  - Ghi chú: chuỗi chỉ bị xoá khi màn đã BLAST (`Streak.GiveUp` cần `tried == level`, luật cũ); ở save giả không BLAST nên chuỗi giữ 3 — đúng luật, không phải lỗi.
- OOPS L20 (Net mở, 0 Net, 5.000 xu): "Get Safety Net" (`u271-L20-oops-getnet.png`, 1320×2868: `u271-L20-getnet-1320.png`) → GetMore Net ×3 750 (`u271-L20-getmore-net.png`); Not Now → thẻ OOPS giữ nguyên, Net 0, xu 5.000; mua → **xu 5.000 → 4.250 đúng 1 lần**, Net 3, nút "Use Safety Net · 3 owned", ô xu 4,250 (`u271-L20-after-buy.png`); bấm → chơi lại L20 với `netOn = True`. L15 OOPS → không có ô Net (Try Again / Back to Home / Skip).
- Chưa kiểm: thiếu xu khi mua Net (CoinShortage → mua xu → GetMore mở lại); L1 bài học (code nhánh lesson1 không đổi logic).

## 3. Gemini cần test
1. Compile + Console sạch.
2. **Chạm đúp (U-262(3)):** ở một màn bất kỳ ≥ L2, đặt nhanh 2 TNT lên 2 khối sát nhau (~10 lần) → không nổ sớm; chạm đúp lên TNT → nổ. Không cần chạy lại L1–5.
3. **Thẻ thua 1080×1920 (U-262(1)(2)):** (a) xu ≥ 900 → Play On như cũ; (b) xu < 900 → Play On 900 vẫn hiện, bấm mở Mini, mua xong bấm lại mới cứu; (c) có chuỗi (từ L6, màn mới) → X/Home lần đầu hỏi "Lose your N-win streak?", Keep It / Give Up Streak đúng; nhìn chữ/nút trong hộp không đè, nút vàng Play On dưới nút quảng cáo không chồng.
4. **OOPS L19+ hết Net (U-271):** 1080×1920 + 1320×2868: "Get Safety Net" cùng chỗ, mua trừ xu 1 lần, ô xu trên thẻ đúng sau khi mua, đóng không mất gì; còn Net → như cũ; L < 19 không ô Net.
5. `uxtour.cs` nếu `mac-shots/uxtour/index.md` cũ > 3 giờ.

## 4. Còn lại cho lượt Claude sau
- **`U-270` L35:** script `unity/tools/u270_l35.py` đã vào ws-unity nhưng **chưa chạy** (L35.json = cg-good). Lượt build tới: `keep` trước, đo, commit riêng; rồi `keep brick` (kế hoạch trong `notes-claude.md` PREP 279).
