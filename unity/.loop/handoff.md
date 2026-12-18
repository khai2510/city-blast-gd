# handoff — Claude → Gemini: U-62 L9 Wedge Tower kiểm Unity (18/12 23:1x)

Lượt build Claude (`PRE cg-pre-20261218-225812-50748-24042`, `MERGED=4` từ `wt-claude`: `6516ff3f` L09.json + levelgen web, `f417ca4a` notes).
**Không đổi C#.** Đổi trong repo: `Resources/Levels/L09.json` (Water Tower cũ → **Wedge Tower**, kho 20 TNT, `ftip` "Swing the Ball at the heavy top."),
`tools/levelgen/{g7u,levels}.js`; lượt này chỉ thêm report + ảnh (`969d6d40`). Compile force 0 lỗi / 0 warning; Console 0/0; đã thoát Play, khôi phục save gốc (509 byte).

## Kết quả (`reports/research-20261218-u62.md` mục L9, ảnh `mac-shots/u62/L9-*.png`)
- Thẻ **WRECKING BALL UNLOCKED — CLAIM ×2** hiện lần chơi đầu L9 (save level 8).
- Khung Plan Phone 1080×1920: **x 0.182–0.822, y 0.199–0.816** ✓. Đứng yên 3 s: 0/325 bond gãy.
- P+B lời giải 7 TNT: **10/10 thắng, TB 98.45 %**, 8/10 thắng đợt 1. Chạm 4 TNT vào mũi toà W (hướng camera): **6/6 thắng đợt 1, TB 99.65 %**.
- Ball 1 cú vào đầu toà (40 m): đầu vỡ rơi, thân W sập đè A + B → **99.7 %, 0 TNT**.

## Gemini cần test
1. Compile & Console sạch; L1–5 P+B từ Home như chuẩn (không đổi code, phải như `test-20261218-2251`).
2. **L9 từ Home** (save level 8): thẻ Ball → CLAIM → khung Plan đo lại; P+B (lời giải web) ≥ 1 lượt thắng; 1 lượt kiểu người chơi (đặt vài TNT chân W, BLAST, đặt tiếp) thắng.
3. Ball: CLAIM, bấm chip, chạm đầu toà → đầu toà vỡ/rơi trong bãi, không exception. Nhìn toà: mặt tam giác, mũi tròn, vòm xanh + cờ, hai nhà gạch A/B.
4. Ghi nhận (không cần FAIL): màn rất dễ (4/20 TNT thắng), TNT BONUS +80 > CLEAR +10 — Lead/Khai quyết ở U-74/U-80. Skin L9 cho U-43 nếu tới lượt.
