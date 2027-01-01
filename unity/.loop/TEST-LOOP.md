# TEST-LOOP — vòng tester và planning chạy liên tục (Khai 01/01/2027)
Người làm: Gemini, trong PREP. Mục đích: luôn biết sản phẩm đang dở ở đâu, và có đề xuất rõ cho Khai.
Nơi ghi (không commit): `/Users/khaile/cb-unity/unity/.loop/run/product-loop/`. Máy ảo: `unity/tools/emu.sh take gemini`, xong LUÔN `free gemini`. Chỉ đụng City Blast trên cbtest. Không mua, không bấm ra ngoài app.

## Thứ tự trong một phiên PREP (≤ 70 phút)
1. **Sửa sẵn trước (≈ 35 phút):** việc art `ready` đầu tiên của Gemini trong QUEUE, làm trong `.wt/gemini`, commit nhỏ. Mục tiêu: tới ca là chỉ còn mở Unity kiểm.
2. **Test một trạm (≈ 25 phút):** lấy trạm kế trong bảng dưới theo dòng cuối của `sessions.csv`. Máy ảo BUSY/DOWN thì dùng ảnh có sẵn ở `run/product-loop/shots-lead/` và `mac-shots/uxtour/`.
3. **Ghi (≈ 10 phút)**, rồi `bash unity/.loop/relay.sh gemini-done prep` để hệ thống mở phiên chuẩn bị kế. Hết cả ba thì dừng.

## 9 trạm, xoay vòng
| # | Trạm | Đóng vai | Xem gì |
|---|---|---|---|
| 1 | L1–5 từ save trống | người chưa chơi bao giờ | có hiểu phải làm gì không, chán hay vướng chỗ nào |
| 2 | L6–15 | người ít chơi game | thua có hiểu vì sao không, booster đầu |
| 3 | L16–30 | người chơi bình thường | nhịp khó dễ, OOPS, Boss |
| 4 | L31–hết | người giỏi | còn thấy mới không, màn nào giống nhau |
| 5 | Shop, gói, ví, thiếu xu, heo đất | người định mua lần đầu | có hiểu mua được gì, tin không, có bị làm phiền không |
| 6 | Home, Map, quà ngày, cài đặt | người quay lại sau 3 ngày | có việc gì để làm, tìm nút có nhanh không |
| 7 | Thẻ thắng, thua, OOPS, chơi tiếp, chuỗi thắng | người vừa thua sát | thẻ nói đúng không, nút chính rõ không |
| 8 | **Đo vị trí so với mẫu** (U-302) | thợ kiểm thiết kế | từng thành phần lệch bao nhiêu |
| 9 | Planning (không chơi) | trưởng sản phẩm | gom 8 trạm trước thành đề xuất |

## Ghi thế nào
- `sessions.csv`: `time,station,role,build,minutes,levels,result,best_moment,worst_moment,quit_point`
- `findings.csv`, mỗi phát hiện một dòng, thêm cuối, không sửa dòng cũ: `id,time,station,screen,problem,why_it_matters,fix,severity(1-5),owner(gemini|claude|khai),shot,dup_of`
  - Trước khi ghi: tìm trong QUEUE.md và `findings.csv`. Đã có thì ghi `dup_of`, không mở việc mới. Chỉ ghi điều thấy trên ảnh, kèm ảnh. Không chắc thì ghi "chưa chắc".
  - `gemini` = hình, vị trí, chữ, chuyển động: **được tự sửa sẵn trong PREP** nếu nặng ≥ 3 và không đổi luồng. `claude` = lỗi chạy, luật, màn. `khai` = giá, quà, luồng bán, độ khó chung.
- Trạm 9 ghi `proposals-<ngày giờ>.md`: tối đa 5 đề xuất cho Khai, mỗi đề xuất 4 dòng: thấy gì (bao nhiêu lần, ảnh nào) · đề xuất · được gì và mất gì · cách đo sau khi làm. Xếp theo ảnh hưởng tới giữ người chơi và doanh thu. Đề xuất cũ Khai đã bỏ qua thì không nêu lại.
- Không tự thêm tính năng mới vào game. Đối thủ chỉ gọi "Đối thủ A/B"; không đưa ảnh đối thủ vào repo.

## Trạm 8: đo vị trí (U-302)
Mẫu: `run/design-gate/DG-2/K1/` (play, trước màn, thẻ), `DG-2/K2/`, `DG-1/K1-home/`. Ảnh game: chụp APK cùng màn, cùng cỡ mẫu. Với TỪNG thành phần (nút, ví, thanh, tiêu đề, icon, giá, chữ, thẻ): ghi x, y, rộng, cao theo % màn hình ở mẫu và ở game, độ lệch. Lệch vị trí > 1.5 % bề ngang màn, lệch cỡ > 5 %, không thẳng hàng / không cân giữa > 2 px ở 1080, chữ không giữa nút, icon lệch tâm: đều là lỗi. Ghi bảng vào `layout-<màn>.md`, xếp từ lệch nặng nhất, kèm dòng code cần sửa (`Hud.cs`, `Screens.cs`, `Overlays.cs`, `UIKit.cs`), rồi sửa sẵn.
