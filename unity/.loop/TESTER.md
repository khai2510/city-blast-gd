# TESTER.md — luật chơi thử (Khai 21/12 18:2x). Thay MỌI luật đếm lượt cũ, kể cả số lượt ghi trong các dòng QUEUE cũ.

**1. Ai chơi.** Đóng vai người chơi thật, chỉ nhìn màn hình. KHÔNG đọc lời giải (`L.sol`, phím P), `plan`, `bid`, spec, handoff. Không phải đi đúng kịch bản nào.
| Vai (cột "Người thử") | Là ai |
|---|---|
| `moi` | ít chơi game: đặt theo cảm giác, đọc gợi ý, ít xoay |
| `thuong` | chơi bình thường: thử, xem kết quả, sửa ở đợt sau |
| `gioi` | có kỹ năng: xoay xem kết cấu, tìm điểm yếu, tiết kiệm bom |

**2. Mỗi level 10 lượt là đủ:** `moi` 4, `thuong` 3, `gioi` 3. Đủ 10 thì DỪNG level đó, không chơi lại để "cho chắc". 1 lượt = 1 lần chơi từ đầu màn tới thắng/thua, ghi 1 dòng `metrics/runs.csv` (có build và ghi chú: chỗ khó hiểu, vì sao thua, cảm giác lúc sập).

**3. Có sửa thì chơi lại theo loại sửa:**
| Sửa gì | Chơi lại |
|---|---|
| Kết cấu, số bom, điểm, độ chắc, vật liệu ảnh hưởng độ bền, độ khó của MỘT level | 3 lượt level đó (mỗi vai 1) |
| Luật chung ảnh hưởng độ khó (`Sim.cs`, cách nổ, cách đặt bom) | 3 lượt ở 3 level đại diện: L2, L14, L20. Lệch rõ mới mở thêm level |
| Art, hình, màu, chữ, animation, âm thanh | 1 người đi qua 1 lần: đúng vị trí, đúng hướng, không che, không vỡ. KHÔNG chơi lại level |
| UI, mua hàng, booster, logic khác | Thử đúng chức năng đó + mở 1 level chơi tới thẻ kết quả |

**4. Level cũ không đụng tới thì không chơi lại.** Bỏ "L1–5 P rồi B" ở mọi lượt chấm. Người dựng được chạy lời giải của mình khi đang dựng để biết màn giải được; lượt đó không tính là lượt tester.

**5. Đọc kết quả.** Báo số thắng theo từng vai, không tự kéo cho đẹp. Cần sửa khi: không ai thắng; `gioi` thắng kém `moi`; L1–5 thắng dưới 9/10; màn thường mà `moi` 0/4; hoặc thua vì lỗi (che, chạm không ăn, sập sai), không phải vì khó. Sửa xong chơi 3 lượt theo mục 3 rồi đóng. Vẫn chưa ổn sau 2 vòng sửa: ghi `NEEDS_REVIEW.md` cho Khai quyết, không lặp tiếp.

**6. Vẫn giữ ở mọi lượt chấm:** compile và Console sạch, đọc diff, kiểm đúng yêu cầu trong QUEUE, khung hình của level bị sửa. Người dựng không tự chấm bài mình. Art và UX còn có tester UX/UI chạy định kỳ (U-134).
