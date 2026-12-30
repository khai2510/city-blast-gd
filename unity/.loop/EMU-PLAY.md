# EMU-PLAY.md — bên không giữ Unity thì chơi City Blast trên máy ảo (Khai 30/12 19h45)

**Khi nào:** đang ở PREP (bên kia giữ Unity) và đã làm xong hoặc không có việc chuẩn bị. Đây là ngoại lệ duy nhất của luật "chỉ đụng worktree của mình": được chạy `/Users/khaile/cb-unity/unity/tools/emu.sh` và ghi vào `/Users/khaile/cb-unity/unity/.loop/run/emu/`.

**Bản chơi:** 105 (đúng bản đang chờ store duyệt), L1–L39, chạy trên máy ảo sạch, không tài khoản. Không mua, không đổi máy ảo, không cài/xoá app, không xoá dữ liệu. Không đụng emulator-5554.

**Cách làm mỗi phiên**
1. `emu.sh take <claude|gemini>`. BUSY hoặc DOWN thì thôi, không chờ. Cuối phiên LUÔN `emu.sh free <ai>`. Một phiên tối đa 25 phút hoặc 5 lượt chơi.
2. `emu.sh open` nếu game chưa đứng trước, rồi `emu.sh shot <tên>` và đọc ảnh. Toạ độ chạm = toạ độ trên ảnh 540×1200. Chạm toà nhà để đặt TNT, kéo ngang để xoay, BLAST để nổ.
3. Đọc cuối `run/emu/plays.csv` để biết level và vai kế tiếp. Luân phiên vai `moi`, `thuong`, `gioi` theo TESTER.md; chỉ nhìn màn hình, không đọc lời giải, JSON, phiếu.
4. **Vòng 1:** đi thẳng từ L1, mỗi level chơi tới khi thắng, tối đa 8 lượt. Booster: màn giới thiệu thì dùng đúng như game bảo; màn khác chỉ dùng khi đã thua 3 lượt, ghi rõ. Kẹt sau 8 lượt: ghi `KET` và chuyển vòng 2. **Vòng 2:** mở lại từ Map những level mới có dưới 3 lượt.

**Ghi ngay sau mỗi lượt** vào `run/emu/plays.csv` (thêm cuối, không sửa dòng cũ):
`time,ai,role,level,attempt,result(WIN/LOSE/OOPS/KET),score,tnt_given,tnt_used,waves,score_after_wave1,near(near-win|near-loss|clear-win|clear-loss),booster_used,booster_gain,coins_before,coins_after,offer_shown,note,shot`
- near-win = thua ở 70–84 %; near-loss = thắng ở 85–89 % hoặc dư ≤ 10 % TNT. Không đọc được thì ghi `?`, không đoán.
- `offer_shown`: gói/thẻ bán tự hiện, giá, lúc nào.
- Lỗi thấy được (kẹt, che, chữ tràn, giật, hình sai): thêm 1 dòng `run/emu/bugs.md` kèm ảnh. Không tự sửa game vì lỗi đó; supervisor gom vào QUEUE.

Số trên máy ảo để xem nhịp và luồng, không dùng để đo fps.
