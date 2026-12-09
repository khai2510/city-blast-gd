# Đường cong độ khó · hiện trạng và danh sách màn cần làm lại (08/12)

Luật: `RULES.md` §2 (dải theo bậc). Cách đo và định nghĩa "khó dần lên": skill `blast-level-standard` mục 4.1b.
Số: trang performance https://claude.ai/artifact/AisBAq7pvehDKVrjob3zbz (bot thường 10 lượt 08/12 cho 32 màn đã đổi; các màn còn lại là số 04/12).
Thứ tự và bậc theo bản hiện tại (58 màn, ORDER-1207). Không tự đổi thứ tự.

## 1. Tham khảo bên ngoài

| Nguồn | Nhịp độ khó |
|---|---|
| Royal Match / Royal Kingdom | Nhãn Hard và Super Hard từ màn 45 và 59. Sau đó khoảng mỗi 10 màn có 1 Hard + 1 Super Hard. Hard TB ~1,6 lần chơi, Super Hard tới ~2,5 lần (blog bên thứ ba, không phải số chính thức). |
| SayGames (hybrid puzzle) | Răng cưa. Theo dõi tỉ lệ thua, bỏ game, số lần chơi, booster, quảng cáo thưởng. 50% thua ≈ 2 lần chơi. |
| Smash Fest (nghiên cứu 12/11) | Màn đầu cho dư đạn. Từ màn 3, bot ngây thơ thua ~90%. |
| Chuẩn repo `docs/GAME-DESIGN-CHECKLIST.md` §3 | Chu kỳ ~10 màn: Khó ở màn thứ 5–8, Boss ở màn 10, màn nghỉ ngay sau. Không 2 màn Khó liền nhau. |

Không team nào công bố tỉ lệ thắng chính thức; số trên chỉ để định hướng.

Nguồn: [SayGames](https://blog.say.games/posts/how-to-work-with-difficulty-in-hybrid-puzzles-so-players-dont-leave--but-stay-and-pay) · [PocketGamer.biz](https://www.pocketgamer.biz/how-saygames-uses-game-analytics-to-balance-difficulty-in-hybrid-puzzle-games/) · [Deconstructor of Fun](https://www.deconstructoroffun.com/blog/2025/2/3/hybridcasual-puzzles-expanding-the-puzzle-market) · [Royal Match analysis](https://medium.com/@ekinmelissezer/game-analysis-for-royal-match-and-toon-blast-9c4bff8ef48b) · [Royal Kingdom analysis](https://medium.com/@chrisjameswallace/royal-kingdom-the-next-puzzle-hit-from-dream-games-c7395e26b185)

## 2. Hiện trạng (08/12)

- **9/58 màn đạt dải:** 1, 8, 10, 11, 16, 35, 37, 57, 58.
- **38 màn dễ hơn chuẩn:** gần như toàn bộ màn Thường thắng 100% ngay lần đầu, cộng 2 màn Siêu khó/Khó ở mức 0 (44, 56) và 39 (Siêu khó, 50%).
- **11 màn khó hơn chuẩn:**
  - vách 0%: 18, 28, 30, 48, 54, 55;
  - quá chặt: 7, 33, 49, 50, 52.
- **Hình dạng:** nền phẳng sát D = 0, xen các vách D = 100. Không có đoạn khó dần lên.

## 3. Danh sách làm lại (ưu tiên)

Mỗi màn làm lại theo quy trình đầy đủ (phiếu Khai duyệt → dựng → cổng → tester), một màn một lúc.

| Ưu tiên | Màn | Vấn đề (số 08/12) | Hướng sửa |
|---|---|---|---|
| 1 · đang làm | 12 Lakeside Tower | Thường, 100% (tester 3/3), TNT dùng 53% | vòng 4 chờ Khai: móng stiff, trang trí theo Art |
| 2 · vách | 54 Canal Row (SK) | 0/10, chỉ 7–9% | đo lời giải người thiết kế; mở lời giải, đưa toà xanh vào bãi |
| 2 · vách | 48 Five Eaves (SK) | 0/10, thua sát 84–85% | chỉnh nhỏ (TNT hoặc ngưỡng) để có 25–35% thắng; đã có thua sát tốt |
| 2 · vách | 18 Watch Keep (Khó) | 0% (cũ) | đang chờ Khai chọn A/B/C (từ 04/12) |
| 2 · vách | 28 Dome Works (Khó), 30 Lift Bridge (SK) | 0% (cũ), thua xa | đo lại; 28 thêm TNT (đã thấy thua sát 70–84%) |
| 2 · vách | 55 Sky Saucer | 0% (cũ), đang ở ô Thường | chờ Khai chọn về 32 hay giữ ở 55 rồi đặt bậc Khó |
| 3 · lệch bậc | 52 Twin Hoppers (Thường) | 5/10 | dễ hơn: chân to hơn hoặc thêm TNT; hoặc đổi bậc (Khai) |
| 3 · lệch bậc | 7 Grain Elevators (Nghỉ) | tester 1/3 do camera | chờ Game Feel sửa camera, đo lại |
| 3 · lệch bậc | 33 Shell Hall, 49 Long Legs, 50 Big Bow | 50%, 70%, 20% (cũ) | đo lại trên bản hiện tại trước khi sửa |
| 4 · Khó/SK quá dễ | 44 Glass Spine (SK), 56 Deco Needle (Khó), 39 Sky Steps (SK) | 100%, 100%, 50% (cũ) | thêm thử thách bằng yếu tố đã có; không cho dư bom |
| 5 · nền phẳng | Thường/Nghỉ 100%: 2–6, 9, 13–15, 17, 19–27, 29, 31–32, 34, 36, 38, 40–43, 45–47, 51, 53 | thắng 100%, nhiều màn dư bom | theo chặng: chặng gạch 13–20 (tờ CH12-20, sau khi 12 qua cổng); 2–11 chỉnh nhẹ theo chiều lên của đoạn; 21–50 làm to hơn để lên > 20 TNT và có lời giải phải tìm |

Ghi chú: 2–3 là "Dạy" (≥ 80–90%); thắng 100% ở màn dạy ít hại hơn, nên để sau.
