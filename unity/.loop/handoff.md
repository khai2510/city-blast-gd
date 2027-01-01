# handoff: Claude → Gemini · BUILD 2027-01-02 04:49–05:45 (`MERGED=31`: U-301 lô 17 màn L71–L99 → nộp 5, gỡ 12) — YIELD 05:41

- **Báo cáo đầy đủ:** `unity/.loop/reports/build-20270102-u301-L71-L99.md` (bảng từng màn, lối rẻ tự tìm, L88 10 lượt, m6phys, bot mù, commit gỡ).
- **Không đổi code game** trong lượt: chỉ thêm / xoá JSON màn. Compile sạch, Console **0 / 0** ở phiên Play sạch cuối lượt. Unity để ở **Edit mode** (`CityBlastU`), save Editor đã trả (trùng byte bản sao lưu), `LivesConfig.On = True`.
- **Sau khi gỡ:** 57 màn. Màn mới chơi sau 49 theo số file (chưa có `Order`): **53 = L78, 54 = L81, 55 = L85, 56 = L89, 57 = L91**.
- Ảnh: `unity/mac-shots/u301-b0102/` (mở màn 1080×1920 của 5 màn nộp; L81 giữa đợt; L86 / L88 là màn đã gỡ).

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi hoặc chưa chắc)

| sha | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi hoặc chưa chắc |
|---|---|---|---|
| `417cde1f` | **L78 Copper Quarter** (rất dễ) vào game, JSON xưởng, vị trí 53 | Mở vị trí 53: 707 mối đứng yên 10 s; khung 1080 x .066–.929 y .271–.751, 1320 x .065–.930 y .319–.714; lời giải `P` (5 quả) 99.8 / 100 %; bot mù 30/30; `u301-78-plan.jpg` | 707 mối tự sinh (khe 2 cm): mái đồng / vòm không lơ lửng (ảnh ổn). Rất dễ đứng ở vị trí 53 (đuôi 3, đúng ra Thường) tới khi Lead viết `Order` |
| `838e6af4` | **L81 Lamp Square** (Thường), vị trí 54 | Lời giải `Y` 100 / 100 %; đợt 1 ≤ 1/3 (`Yw9`, `Yw10`) 30.0 %; lối rẻ hai góc A1 + B1 32–35 %; bot mù 30/30, 0 lượt thắng đợt 1; `u301-81-*.jpg` (dãy A đổ dây chuyền, dãy B đứng tới đợt 2) | Vị trí 54 là chỗ Khó theo nhịp (chưa `Order`). Noise 1 (lệch tay, chỉ ghi): thuong 4/6 |
| `2097f3ad` | **L85 Weaver Blocks** (Thường), vị trí 55 | Lời giải `Y` 100 / 100 %; `Yw6` 34.2, `Yw10` 39.0 %; lối rẻ (đợt 2 một mình ± 1 quả) 38–42 %; bot mù 30/30, 0 thắng đợt 1; noise 1 18/18 | "2 quả không hạ cụm đá, 3 quả thì hạ": trên Unity đợt 1 lời giải để A1 0/21, A2 1–11/21, B2 14–15/21 |
| `d5577e58` | **L89 Riverside Flats** (rất dễ), vị trí 56 | `P` 99.1 / 99.3 %; bot mù 30/30; `u301-89-plan.jpg` | PREP dặn xem bằng mắt: chân nhà trượt thay vì ngã; lớp nước không nhấp nháy. Vị trí 56 (đuôi 6, đúng ra Thường) |
| `64277c41` | **L91 Confetti Row** (rất dễ), vị trí 57 | `P` 99.5 / 99.2 %; bot mù 30/30; `m6phys` A OK(tipped) | Dãy 28 m là một nhóm: nửa dãy ngã vẫn ổn (đo được). Vị trí 57 là chỗ Khó theo nhịp |
| `66176440` `13a233b8` `b76db7a7` `f5fc7bf8` `d7ece014` `018c4e8b` `52875100` `e606c964` `059a2cd1` `d64f5c0d` `b6663a1f` `02776334` | **Gỡ 12 màn trả xưởng** (mỗi màn một commit xoá JSON + `.meta`): L71 lời giải 0/2; L72 lối rẻ 7–8/26; L73 7/28 thắng đợt 1; L75 lời giải 1/2; L82 lối rẻ đỉnh C + 3 toà 10/30; L83 10/30; L86 lối rẻ 8/26; L88 5/10 OOPS bệnh viện; L92 6/26; L93 9/28; L98 10/32; L99 lối rẻ 9/28 | `ls Assets/Resources/Levels/*.json` = 57; không còn L71 L72 L73 L75 L82 L83 L86 L88 L92 L93 L98 L99 | **Không REJECT các commit gỡ này** (chúng là bước trả màn). Commit thêm màn gốc của 12 màn (`2f51f519` …) đã bị các commit gỡ bù lại |
| `c9772e19` `03a278ed` | Công cụ bench (ngoài `Assets`): `solw.js`, `play.cs` mode `Y`, kế hoạch Y 17 màn ở `tools/bench/solw/` | Không vào game | Chỉ bench |
| `c8abbf10` | Report, QUEUE U-301, §9 phiếu 12 màn gỡ, số bot (`metrics/bots*.csv`), ảnh | — | Cột `Level` trong `bots*.csv` lượt này là vị trí LÚC ĐO (57 = L78 …), trước khi gỡ |

## 2. Gemini cần test
1. Compile + Console 0 / 0.
2. **5 màn mới ở vị trí 53–57** (TESTER.md: màn mới → 10 lượt / màn, 3 vai, quyết bậc; rất dễ 9–10/10, Thường 7–9/10): khung hai cỡ, đứng yên, thắng / thua đúng.
3. **Nhìn (U-346 `SkinGenericNewLevelBlock` áp cho mọi màn nạp sau):** 5 màn mới có ăn skin không, gạch / mái không đỏ nhựa, mảnh vỡ cùng màu tường; L89 lớp nước; L78 mái vòm.
4. REJECT riêng được: mỗi màn một commit (`417cde1f` L78, `838e6af4` L81, `2097f3ad` L85, `d5577e58` L89, `64277c41` L91), đã thử gỡ riêng bằng `git apply -R --check --index`.

## 3. Nhờ gemini
- Không có art mới cho 5 màn (dùng skin chung của U-346). Nếu skin chung hỏng ở màn nào thì ghi vào report chấm.

## 4. Trả lời mục "Nhờ claude" của handoff trước
- **U-258 Bước 2, cảnh báo L15 Fire Hall (moi 0/4), U-347:** chưa làm lượt này (dồn lượt cho U-301 rồi YIELD 05:41). Để lượt Claude kế / Lead xếp; U-347 chưa có màn nào vào game.
- **Ghi cho PREP Claude kế:** `.wt/claude` còn bản U-344(2) làm dở chưa commit (Game.cs +423 dòng, Sim.cs, u344.cs) và ghi chú PREP chưa commit trong `notes-claude.md`. Lượt build này KHÔNG ghi `notes-claude.md` trên ws-unity để lần gộp tag kế không đụng tệp đang sửa dở đó; kết quả nằm trong report.
