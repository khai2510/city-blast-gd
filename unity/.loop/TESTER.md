# TESTER.md — luật chơi thử (Khai 21/12 18:2x). Thay MỌI luật đếm lượt cũ, kể cả số lượt ghi trong các dòng QUEUE cũ.

**1. Ai chơi.** Đóng vai người chơi thật, chỉ nhìn màn hình. KHÔNG đọc lời giải (`L.sol`, phím P), `plan`, `bid`, spec, handoff. Không phải đi đúng kịch bản nào.
| Vai (cột "Người thử") | Là ai |
|---|---|
| `moi` | ít chơi game: đặt theo cảm giác, đọc gợi ý, ít xoay |
| `thuong` | chơi bình thường: thử, xem kết quả, sửa ở đợt sau |
| `gioi` | có kỹ năng: xoay xem kết cấu, tìm điểm yếu, tiết kiệm bom |

**2. Mỗi level 10 lượt là đủ:** `moi` 4, `thuong` 3, `gioi` 3. Đủ 10 thì DỪNG level đó, không chơi lại để "cho chắc". 1 lượt = 1 lần chơi từ đầu màn tới thắng/thua, ghi 1 dòng `metrics/runs.csv` (có build và ghi chú: chỗ khó hiểu, vì sao thua, cảm giác lúc sập).

**2b. Dừng sớm khi chắc chắn trượt (Khai 31/12 09h).** Đếm số lượt không thắng (LOSE + OOPS). Khi số đó đã đủ để không thể đạt mục tiêu của level thì DỪNG, chấm FAIL ngay, không chơi cho đủ 10. Mục tiêu ≥ 9/10: dừng ở lượt không thắng thứ 2; ≥ 8/10 (hoặc 85 %, 8–9/10): thứ 3; ≥ 7/10: thứ 4. Để dừng được sớm, chơi xen vai: `moi`, `thuong`, `gioi`, rồi lặp lại. Vẫn ghi mọi lượt đã chơi vào `runs.csv`, report ghi "dừng sớm n lượt" và không quy ra phần trăm. Trước khi dừng, ghi vì sao thua (nhà nào còn đứng, nhà xanh nào vỡ) để bên dựng sửa được ngay. Chưa đủ số thua thì vẫn chơi đủ số lượt.

**2b-2. Dừng sớm khi chắc chắn QUÁ DỄ.** Mục tiêu ghi trong QUEUE có mức trần (vd 3–5/10) thì dừng ngay khi số lượt thắng vượt trần (lượt thắng thứ 6), không chơi nốt và không chơi bộ thứ hai. Vẫn ghi mọi lượt đã chơi. Không có mức trần thì không áp dụng.

**2c. Bên dựng chơi mù 3 lượt trước khi nộp (Khai 31/12 09h).** Level mới hoặc sửa kết cấu/bom/độ khó: 3 lượt, mỗi vai 1, không dùng lời giải. Không thắng từ 2/3 lượt trở lên thì sửa tiếp, KHÔNG nộp. 10 lượt đầy đủ là việc của bên chấm, bên dựng không chơi thay. Màn cố ý khó (Hard/Boss) theo mục tiêu ghi trong QUEUE.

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

**7. Cổng M6 (U-216, Khai 22/12 23h) — chạy và đọc ở mọi lượt chấm có đụng level hoặc chữ.**
- `python3 -I unity/tools/m6gate.py --md /tmp/m6gate.md` (không cần Unity): dán phần "Chặn" + dòng của level bị sửa vào report. **Exit 1 = FAIL** (từ L37: toà chính trên cột trần làm cửa sổ 5 màn có > 1 màn như vậy — luật U-211; hoặc khối rời không đỡ). L1–36 chỉ là bảng hiện trạng (Khai khoá), không FAIL vì nó.
- Chữ: toast/hint/ftip **mới thêm hoặc sửa trong lượt** mà > 6 từ → FAIL (chữ cũ chỉ là cảnh báo tới khi U-213 xong).
- Vật lý (Unity MCP, khi lượt đổi `Sim.cs`/cách nổ hoặc dựng toà mới): `unity/tools/bench/m6phys.cs`, job `"<lv>:S"` (mất một bên tầng trệt) và `"<lv>:T"` (1 TNT ở 1/3 trên). `S SLIDE` hoặc `S WRONGSIDE` ở toà mới/sửa → FAIL. `T lowKeep` chỉ ghi số (U-210 đang hoãn). SLIDE đọc theo **chân** thân trên (`footSlideAt10` > 1.5 m = chân dịch ngang quá mức mà phép xoay giải thích), không theo tâm cả thân: toà cao đổ cứng 10° thì tâm đã dịch h·sin10° (`rigidAt10`, vd L38 5.1 m) — `comAt10` chỉ để tham khảo (sửa 23/12 sau FAIL `test-20261223-0125`). **S v3 (23/12 sau FAIL `test-20261223-0236`):** `S` chạy toà **một mình** (mọi toà khác bị gỡ khỏi thế giới trước, dòng in `othersRemoved`) — toà đổ tựa vào hàng xóm thì chân văng ngược −x như cái thang dựa tường (L39 A1/B1/A2/B2), đó là va chạm, không phải vật lý tự thân. `WRONGSIDE` = `dx` cuối < −0.5 **hoặc** `lean10` < 0 (thân trên đang ngả −x lúc tới 10°). Job `Sn` = giữ hàng xóm, chỉ ghi số (`ref-…`, không FAIL); dấu hiệu cái thang: `topDx` > 0, `footDx` < 0. **S v4 (build 23/12 03:3x):** `dx` cuối chỉ tính khối còn sống, nên khi nửa trên vỡ hết thành vụn (`topDx 0.00`, `dead` gần N/N) nó chỉ còn đo cái chân bật ngược; khi chết hết thì `dx` = −tâm ban đầu (số rác kiểu 9.50/−9.00). Phán `WRONGSIDE` nay dùng `dxAll` (tâm MỌI khối thân trên, khối đã vỡ tính ở vị trí cuối lúc còn sống) < −0.5 **hoặc** `lean10` < 0; `dx`, `dead n/N` chỉ để tham khảo.

## Chấm việc có mẫu đã duyệt (31/12)
Thẻ U-274 qua chấm dù nút trong game nhỏ hơn mẫu Khai duyệt. Từ nay việc nào có mẫu đã duyệt (K1…): bên chấm tự ĐO trên ảnh game, không dùng số của bên dựng: bề ngang thẻ, chiều cao nút chính, cỡ chữ tiêu đề, độ sáng nền sau thẻ, màu thân thẻ, màu nút. Đặt ảnh game cạnh ảnh mẫu. Một số lệch cỡ quá 5 % hoặc màu ΔE quá 6 mà handoff không nêu lý do → FAIL.
