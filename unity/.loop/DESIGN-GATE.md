# DESIGN-GATE.md — vòng duyệt design trước khi trình Khai (Khai 30/12 19h)

Khai yêu cầu: mọi thay đổi về nhìn (UI, art, màu, chữ, hiệu ứng) phải được tester Claude VÀ tester Gemini xem 3–4 lượt, chỉn chu và nhất quán, rồi mới đưa Khai. Chỉ làm bản mẫu; **chưa sửa game cho tới khi Khai duyệt gói**.

## Nơi để file
`/Users/khaile/cb-unity/unity/.loop/run/design-gate/<DG-n>/` (bị git ignore, dùng đường dẫn tuyệt đối): `V1/ V2/ V3/` (ảnh trước | sau, 1320×2868, tên theo màn hình), `spec.md` (đổi gì, lý do, giá trị màu/cỡ/font, file sẽ sửa), `R1.md … R4.md`. Không ảnh/tên đối thủ trong repo: chỉ "Đối thủ A/B".

## Lượt (trạng thái ghi ở hàng DG trong QUEUE, đổi cột `ai` sau mỗi lượt)
| Bước | Ai | Làm gì |
|---|---|---|
| V1 | gemini | bản mẫu đầu + spec |
| R1 | claude | chấm, mở file ảnh thật; không sửa bản mẫu |
| V2 | gemini | sửa mọi lỗi nặng ≥ 2 của R1 |
| R2 | gemini, lượt KHÁC lượt làm V2 | chấm như người mới: ghi điểm và lỗi của mình TRƯỚC khi đọc R1 |
| V3 | gemini | sửa R2 |
| R3 | claude | chấm lại toàn bộ + kiểm từng lỗi cũ đã hết |
| R4 | gemini rồi claude | chỉ khi R3 còn lỗi nặng ≥ 3 hoặc dưới ngưỡng; tối đa một vòng, vẫn chưa đạt thì ghi rõ chỗ còn tranh cãi |
| Trình | supervisor | trang trước/sau + điểm + chỗ chưa thống nhất → Khai chọn |

Mỗi lượt relay chỉ làm MỘT bước của MỘT gói. Người chấm không sửa; người làm không tự ghi "đạt". Không được chấm chung chung: mỗi lỗi có tên ảnh, vị trí, vì sao hại người chơi, cách sửa đo được, mức 1–5.

## Chấm 10 điểm mỗi mục
1. Đọc trong 1 giây: biết nhìn đâu, bấm đâu. 2. Nhất quán: một loại nút/thẻ/màu/font/bo góc/viền/bóng cho một ý nghĩa ở mọi màn. 3. Gọn: không có thứ thừa (chữ lặp, khung lồng khung, huy hiệu không giúp quyết định). 4. Chất lượng hình: nét ở 1320×2868, ánh sáng và phong cách cùng một bộ. 5. Chữ: ≤ 6 từ, đúng hành vi, không lỗi. 6. Dùng một tay, vùng an toàn, nút ≥ 44 pt, tương phản đủ. 7. Bán hàng trung thực: thấy rõ nhận gì, giá bao nhiêu; không giục giả, không giấu nút đóng. 8. Hợp tinh thần game: phá toà nhà đã tay, toà nhà là nhân vật chính.

**Đạt:** mọi mục ≥ 8, không lỗi nặng ≥ 3, ở lượt chấm cuối của CẢ hai bên. Giá, luật, độ khó, luồng bán không đổi trong vòng này: đề xuất thì ghi riêng "cần Khai".
