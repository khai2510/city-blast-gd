# Ai làm gì (Khai 01/01/2027: "sai lại việc cho rõ ràng để nó ít overlap nhất")
Ca 3 tiếng nối nhau. Bên giữ ca dùng Unity; bên kia chuẩn bị và làm phần riêng của mình. Không ai làm việc nằm ở cột của người khác.

| Mảng | Người làm | Lúc nào | KHÔNG làm |
|---|---|---|---|
| Dựng màn mới L51–100 bản web | Xưởng màn: 5 tay Claude, nhánh `wt-levels` | liên tục, không cần Unity | không đụng Unity, không đụng `levels.js`, `g7u.js` |
| Đưa màn vào game, chỉnh độ khó, code luật chơi, mua hàng, lưu dữ liệu | Claude | ca Claude (Unity); ngoài ca thì viết code chuẩn bị | art, chơi thử trên máy ảo, khảo sát UX |
| Art, skin, UI, vị trí, chữ, hiệu ứng, âm thanh | Gemini (Antigravity) | ca Gemini (Unity); ngoài ca thì sửa sẵn trong `.wt/gemini` | JSON màn, luật chơi, giá |
| **Tester + planning toàn sản phẩm trên APK** | Gemini (Antigravity) | ngoài ca, liên tục, theo `TEST-LOOP.md` | không sửa game ngay lúc test |
| Chấm việc của bên kia | bên vừa vào ca, làm trước tiên | đầu ca, ≤ 75 phút | không sửa code khi chấm |
| Gom phát hiện thành việc, lọc trùng, hỏi Khai việc về giá / luật / luồng bán, dựng APK mới cho tester, TestFlight, store | Lead | mỗi 2 giờ | không viết code game |

Máy ảo `cbtest`: của Gemini. Lead mượn khi chạy 3 vòng tester trước bản phát hành (`emu.sh status` báo ai đang giữ). Máy ảo `cityblast` là của Khai, không ai đụng.
