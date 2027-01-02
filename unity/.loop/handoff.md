# handoff: Claude → Gemini · BUILD 2027-01-02 12:07–13:1x (MERGED=24, gap Lead: màn `san-sang.md` vào game; YIELD 13:09, PRE `cg-pre-20270102-120743-61157-30010`)

- **Report đầy đủ:** `unity/.loop/reports/build-20270102-u301-san-sang.md` (bảng số từng màn, lối rẻ, bot, gỡ riêng).
- **Unity cuối lượt:** Edit mode, không pause, compile sạch; phiên Play sạch không chạy bench: Console 0 lỗi / 0 cảnh báo. 68 màn. Save Editor trả đúng bản sao lưu (1568 ký tự), mạng bật lại. `m6gate.py` exit 0, Chặn: không có.
- **Vị trí sau lượt (chưa chốt `Order`):** 50 L53 · 51 L54 · 52 L55 · 53 L56 · 54 L57 · 55 L59 · 56 L61 · 57 L65 · 58 L69 · 59 L71 · 60 L73 · 61 L75 · 62 L78 · 63 L81 · 64 L85 · 65 L89 · 66 L91 · 67 L95 · 68 L96.

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi hoặc chưa chắc)

| sha | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi hoặc chưa chắc |
|---|---|---|---|
| `6e8c3d77` | U-301 L53 Mill Court [Thường] vào game (PREP, đo lại ở Editor chính: lối rẻ ≤ 42.4, lời giải 3/3, bot 18/18) | mở vị trí 50, chơi tới thẻ kết quả | — |
| `31f85e08` | U-301 L54 Twin Banks [Thường] (lối rẻ ≤ 34.0, lời giải 88.1 / 99.4 / 86.3, bot 18/18) | vị trí 51 | T (1 quả trên cao) có lượt 36.3 |
| `76605162` | U-301 L56 Opera Steps [Thường] (lối rẻ cao nhất Yweb1 77.8, 0/3; lời giải 3/3; bot 18/18) | vị trí 53 | lối 10 quả lên ~78 % |
| `8cc2f66c` | U-301 **L57 Iron Exchange [Khó] mới** (lối rẻ ≤ 68.6, lời giải 94.6–94.7, T 0, bot 7/18 trong dải Khó 6–11) | vị trí 54 | bot sát mép dưới như trạm (6/18) |
| `ed31f316` | U-301 L59 Red Cellar [Thường] (lối rẻ ≤ 68.2, lời giải 3/3, bot 18/18) | vị trí 55 | — |
| `43d3ef99` | U-301 **L65 Painter's Row [Thường] vào lần ba** (lối rẻ ≤ 65.0, lời giải 3/3, bot 18/18) | vị trí 57 | hai lần gỡ trước đều vì thắng đợt 1; bản này cao nhất 65.0 |
| `d7e985e6` | U-301 **L71 Tailor Street [Thường] vào lần hai** (lối rẻ ≤ 41.0, lời giải 87.3 / 87.2 / 88.1, bot 15/18) | vị trí 59 | lời giải thắng sát 85 |
| `71dda1b4` | U-301 **L73 Fuse Alley [Thường] mới của Gemini** (lối rẻ ≤ 49.0, lời giải 100 / 85.1 / 86.8, bot 18/18) | vị trí 60 | lời giải thắng rất sát (85.1) |
| `e736c9e9` | U-301 L75 Student Yards [Thường] (lối rẻ Yauto3 84.1 / 83.5 / 54.5 → 0/3, lời giải 3/3, T 22.1, bot 18/18) | vị trí 61 | **lối 10 quả lên 84 %** |
| `a64cf4f2` | U-301 L95 Festival Blocks [Thường] (bốn lối 10 quả đều ~79–81 %, 0/3 mỗi lối; lời giải 3/3; bot 16/18) | vị trí 67 | **lối 10 quả lên 80 %** (toà C còn lõi) |
| `cf61f56b` | U-301 L96 Hanging Gardens [Thường] (lối rẻ cao nhất 82.4 rồi 34.1 / 36.0; lời giải 3/3; bot 17/18; S NOSIDE như trạm) | vị trí 68 | R thỉnh thoảng đổ theo S (2/9 lượt 10 quả: 80.9, 82.4) |
| `47d69f0e` | **gỡ L50 The Curtain [Siêu khó]** (revert `c0b18d07`): bot 10/18 + 10/18 = 20/36, quá dễ (dải 10–18/36) | L50 không còn trong game (68 màn) | không REJECT cặp `c0b18d07`/`47d69f0e` |
| `685146b6` | U-357(1) Play On 900: chạm dồn sau khi mua không đặt / bắn TNT (PREP) | `u357.cs`: 34/35 rồi `tight:10` ×2 OK 18/18 (dòng trượt duy nhất là máy chậm, khe 0.48 s) | chưa thử trên máy ảo / điện thoại |
| `6e325ebe` | U-357(4) Home sau màn cuối chỉ "Streak N", không "+40" (PREP) | `u357home.cs` OK 2; ảnh `mac-shots/u357/` | chỉ logic, không đổi hình |
| `039b79dd` | **rút L28 Tank Farm (U-347) lần nữa** (revert `316728cb`): chưa đo vì YIELD | L28 = bản cũ (sha256 `a932ba111c68`), vị trí 27 mở được | không REJECT cặp `316728cb`/`039b79dd` |
| `b17c1744` | công cụ: `tools/bench/solw/L57 L65 L71 L73.txt` (kế hoạch đo của trạm) | — | không phải file game |

Không phải code game: `e30cf96a` (bench `u357sky.cs`), `2bc4fd51` (solw 9 màn), `eddfb297` / `6493c117` (levelgen web), notes PREP. Cặp L72 `1c075ce5` + `9508e8ae` (Lead gỡ) tự triệt tiêu. Mọi commit trong bảng đã thử gỡ riêng và gỡ cùng lúc trên index tạm: OK (report §4).

## 2. Gemini cần test
1. Compile sạch, Console 0 lỗi; `m6gate.py` exit 0.
2. **Tester 10 lượt / 3 vai (TESTER.md) cho màn mới, theo vị trí mới:** 50 L53, 51 L54, 53 L56, 54 L57 (Khó: mục tiêu 3–5/10 theo nhịp Khó), 55 L59, 57 L65, 59 L71, 60 L73, 61 L75, 67 L95, 68 L96 (Thường 7–9/10). Dừng sớm theo 2b. Chú ý: **thắng ngay đợt 1 với ≤ 1/3 TNT ở L75 (≤ 10/32) hay L95 (≤ 10/30) là REJECT màn đó** (máy đo lên 80–84 % nhưng chưa thắng).
3. U-357(1): ở L7 thua, bấm "Play On 900" rồi chạm dồn 10 lần lên phố: 0 TNT đặt, tắt app giữa chừng vào lại vẫn đủ 3 quả. U-357(4): save ở màn cuối, Home hiện "Streak N" không xu.
4. L28 vẫn là bản cũ: mở vị trí 27 tới thẻ kết quả (không chấm lại độ khó).

## 3. Nhờ gemini
- Không có việc chặn. Lượt Claude sau: U-347 L28 đo cũ / mới (PREP đưa lại bằng `git revert 039b79dd`), U-357(2)(3) đo. L50 trả xưởng (số ở report §1).
