# City Blast Level Editor

Công cụ sửa màn ngay trong Unity, không cần biết code. Mở bằng menu **City Blast > Level Editor**.
Cửa sổ **Scene** (bên trái) để nhìn và kéo, cửa sổ **Level Editor** (bên phải) để chọn và bấm.

![Tab Toà nhà](img/ed-1-toa-nha.jpg)

## Làm nhanh trong 5 bước

1. Bấm một màn ở cột trái (L1 tới L36). Màn hiện trong cửa sổ **Scene**.
2. Sửa ở tab **Toà nhà**, **Khối** hoặc **Màn**. Mỗi thay đổi tự lưu vào bản nháp.
3. Nhìn chỗ **tô đỏ**: khối lơ lửng, khối chồng nhau, khối mất liên kết. Danh sách ở cuối cửa sổ, bấm vào để tới chỗ đó.
4. Tab **Chơi thử & Lưu**: bấm **Chơi thử**, rồi **Kiểm nhanh**.
5. Ưng thì bấm **Dùng bản này**. Trước lúc đó game vẫn dùng màn cũ.

Dấu trong danh sách: `●` là có bản đang sửa dở, `✎` là màn đang dùng đã được sửa tay, `(mới)` là chưa vào game.

## Chuột và phím trong Scene

| Muốn | Làm |
|---|---|
| Chọn | Bấm vào khối (tab Toà nhà thì chọn cả toà) |
| Chọn nhiều | Shift + bấm, hoặc kéo khung từ chỗ trống |
| Dời | Kéo thẳng, hoặc kéo mũi tên. Tự hít lưới và mặt khối bên cạnh |
| Xoay 90° | Phím R |
| Nhân bản | Cmd + D |
| Xoá | Delete |
| Hoàn tác / làm lại | Cmd + Z / Cmd + Shift + Z |
| Thôi đặt khối, bỏ chọn | Esc |

Bước lưới và **Hít mặt khối** chỉnh ở thanh trên cùng.

## Tab Toà nhà

- Xoay, nhân bản, xoá cả toà. **Thêm 1 tầng** / **Bớt 1 tầng**.
- **Khi mất trụ tầng trệt**: mất bao nhiêu trụ thì toà đổ.
- **Nhà cần bảo vệ**: nhà xanh, làm hỏng là thua.
- **Lưu mẫu**: cất toà đang chọn để dùng lại. Sau đó **Thả vào màn này** hoặc **Màn mới từ mẫu**.

Có sẵn 11 mẫu lấy từ các màn hiện có. Kéo toà ra ngoài thì bãi cát tự nới theo.

## Tab Khối

![Tab Khối](img/ed-2-khoi.jpg)

- Bấm một loại khối rồi bấm vào chỗ đặt trong Scene, hoặc kéo thả. Giữ Shift để đặt liên tiếp.
- Đặt lên một toà thì khối thuộc toà đó. Đặt xuống đất trống thì thành toà mới; cần đặt **Nền móng** trước, không thì khối bị báo lơ lửng.
- Chọn một khối để sửa vị trí, cỡ, vật liệu, màu, trang trí. Khối lượng và liên kết tự tính lại.

## Tab Màn

![Tab Màn](img/ed-3-man.jpg)

- Số TNT, điểm để thắng, số đợt nổ, bậc khó (chỉ là nhãn), góc nhìn mở màn.
- **Dễ hơn / Khó hơn**: mỗi lần bấm đổi một thứ nhìn thấy được và ghi rõ đã đổi gì. Không tăng độ bền ngầm.
- **Vừa bãi cát**: bấm khi công trình tràn ra ngoài.
- Đổi tên màn L6 tới L29 có thể làm mất màu riêng của màn, vì game chọn màu theo tên.

## Tab Chơi thử & Lưu

![Tab Chơi thử & Lưu](img/ed-4-choi-thu.jpg)

- **Chơi thử**: chơi bản nháp trong game thật. Bấm nút Play lần nữa để về. Tiền và tiến độ được trả lại như cũ.
- **Kiểm nhanh** (dưới 1 phút): để yên 8 giây xem có tự đổ không, xem có nằm trong bãi cát không, rồi cho 3 kiểu bot chơi mỗi kiểu 3 lượt và báo % thắng. Chỉ có 9 lượt nên con số này để tham khảo.
- **Xem khung điện thoại**: hình lúc mở màn trên iPhone.
- **Dùng bản này**: đưa vào game. Bản cũ được sao lưu.
- **Bản cũ của màn này**: bấm **Quay lại bản này** để lấy lại.

## File nằm ở đâu

| Thứ | Chỗ |
|---|---|
| Màn game đang dùng | `unity/CityBlastU/Assets/Resources/Levels/Lxx.json` |
| Nháp, mẫu, sao lưu | `unity/level-editor/drafts`, `templates`, `backups` |

Màn đã sửa tay có dấu `handEdited`. `unity/tools/export-levels.js` từ chối ghi đè những màn này (thoát mã 3). Cố ý ghi đè thì thêm `FORCE_HAND=1`.
