# Màn 71 · Tailor Street · phiếu (U-301, lô L71–L80)

Bậc **Thường (N)** từ 01/01 trưa (trước đó Nghỉ), ngay sau Siêu khó L70. Bài **L2**: đổ chùm. Slot file 71. Kiểu nhà mới `g7uTailor71` (file `lv/K71-tailor.js`), không cơ chế mới, không toà xanh, không thùng đỏ.
**Vị trí trong game: 71** (nhịp khó 01/01 trưa: 71 là Thường). Nhà và bố cục giữ nguyên, không bớt bom; chỉ dày trụ tầng trệt từ 0.9 m gạch trơn lên 1.2 m ốp đá, một quả làm nứt, hai quả mới vỡ.
Trạng thái: **ĐẠT trên web** (01/01 chiều, vết nứt giữ nguyên giữa các đợt như Unity). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một con phố thợ may: mười nhà gạch ba tầng hẹp và cao, mái đồng, mái dốc có đầu hồi bậc, mái chóp cụt; tầng trệt là cửa hàng mái che sọc, biển hình nút áo, cuộn chỉ, cây kéo |
| Thử đầu tiên | Đặt mỗi nhà một quả ở chân: trụ đá nứt, chưa nhà nào ngã |
| Vì sao chưa được | Trụ góc dày 1.2 m ốp đá, cần hai quả vào đúng một trụ |
| Khoảnh khắc đã mắt | Cả dãy bốn nhà ngã dọc phố, nhà sau đè nhà trước; hai nhà cuối phố ngã vào nhau |
| Vì sao có thể chưa xong lượt đầu | Mười nhà, một lượt thường chỉ đủ 3–4 nhà; còn một nhà đứng là điểm dừng dưới 60 % (phần chiều cao) |
| `ftip` (thua) | **Two bombs on one pier.** (5 từ) |
| `dud` | "One bomb only cracks a pier!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Chữ U kéo dài theo trục z, miệng mở về +z. Lòng phố rộng 9.4 m, khe giữa hai nhà cùng dãy 2.5 m, đủ gần để nhà ngã chạm nhà bên.
| Toà | x, z | Mặt bằng (x × z) | Cao |
|---|---|---|---|
| L1, R1 | ∓6.8, −6.2 | 4.2 × 3.7 m | 20.8 m (mái chóp đồng) |
| L2, R2 | ∓6.8, 0 | 4.2 × 3.7 m | 19.2–19.4 m |
| L3, R3 | ∓6.8, +6.2 | 4.2 × 3.7 m | 18.9–19.1 m |
| L4, R4 | ∓6.8, +12.4 | 4.2 × 3.7 m | 18.2 m |
| B1, B2 | ∓3.3, −12.4 | 3.7 × 4.2 m | 19.4 m |
Góc xa nhất 17.1 m (bãi bán kính 19 m). Khác màn bên: L70 là tháp giữa sân, L72 là sảnh vòm cao trên khối bát giác.

## 3. Vật liệu và bảng màu
Tường gạch `#C9583A` / `#D9714A`, bốn nhà phủ vữa màu (`#F0D9A8`, `#E7B7A0`, `#BFD3B4`), nẹp đá kem. Mái đồng `#3E7B73`, mái tím than `#5E5A58`, mái nâu `#6B4A3E`, ngói xám. Mặt tiền cửa hàng xanh rêu `#2F5D57`, mận `#7A2F3E`, ô liu `#4A5D3A`, tím `#5A3A6B`; mái che sọc vàng, cam, ngọc, hồng đậm.
Chịu lực: bốn trụ góc 1.2 m, chân và đầu ốp đá kem, thân chia lớp đá; `pierTnt 1.5` (một quả chỉ làm nứt, hai quả vỡ), luật nền `weak-tip` (mất một trụ góc là nhà ngã về phía đó), `shove 1.5`.

## 4. Lời giải mẫu (18 TNT, hai lượt)
1. Dãy trái L1–L4 mặt z+, trụ bên phải, mỗi nhà 2 quả; B1 mặt x+ trụ gần phố 2 quả. Dãy trái ngã dọc phố, nhà sau đè nhà trước; B1 kéo B2: 34.8 %.
2. Dãy phải R1–R4 mặt z+, trụ bên phải, mỗi nhà 2 quả: 97.6 %.
Điểm chỉ nhảy khi nhà cao cuối cùng xuống (phần chiều cao), nên sau lượt một mới 34.8 % dù đã hạ năm nhà.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 297 | 597 | 32 | 0 gãy, trôi 0.002 m | 34.8 → 97.6 % (10 + 8 = 18 TNT) | 5/6 (TB 26.3 TNT) | 5/6 (TB 32.0 TNT) | 6/6 (TB 31.5 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **16/18 = 89 %** (dải Thường 70–90 %). Không ai thắng trong đợt đầu. Các lượt thua dừng ở 54–56 %: còn đúng một nhà đứng (R2 hoặc B2) khi hết bom.
Bản trụ cần đúng hai quả nặng tay hơn (`pierTnt 2.0`) chỉ được 6/12, thuộc dải Khó, nên không dùng.

## 6. Tự phá
- Một quả vào nhà cao nhất: 0.3 %, chỉ nứt trụ. Dồn cả lượt 12–13 TNT vào hai, ba nhà: 20–34 %. Không có lối thắng rẻ một điểm.
- Không có phần sót ngoài tầm: nhà nào cũng thấy chân ở góc mở hoặc sau một lần xoay. Không có toà xanh.

## 7. Rủi ro khi sang Unity
- Các nhà cao gần bằng nhau: còn một nhà đứng thì điểm kẹt dưới 60 %. Nếu Unity làm trụ gạch khó vỡ hơn, vai dồn bom sẽ thiếu TNT; khi đó hạ `pierTnt` 1.5 xuống 1.3 trước khi sửa kết cấu.
- Mái đầu hồi là vài tấm gạch xếp bậc, ngói vẽ nghiêng phủ ngoài: kiểm không lộ bậc ở góc nhìn thấp.
- Nhà hẹp (3.7 m) và cao 19 m nên dễ ngã; kiểm đứng yên 10 giây trên PhysX.

## 8. Gợi ý art
1. Phố thợ may ban ngày, nắng ấm: gạch đỏ xen vữa màu kem, hồng đất, xanh lá nhạt; viền đá sáng quanh cửa sổ.
2. Mỗi nhà một mặt tiền sơn màu đậm, mái che sọc, biển hình dụng cụ may (không chữ); dây cờ vải nhỏ treo ngang phố chỉ là hình vẽ nền.
3. Ba kiểu mái xen kẽ (chóp đồng, đầu hồi bậc, chóp cụt) để bóng nhà lên xuống, không thành một hàng hộp.

## 9. Số Unity (build 02/01 04:5x–05:5x, JSON xưởng trùng byte, `play.cs` / `m6phys.cs`; KHÔNG nộp, gỡ trong lượt, số đủ ở `unity/.loop/reports/build-20270102-u301-L71-L99.md`)
- Vị trí 53, commit màn `2f51f519`. Đứng yên 10 s: 597 / 597 mối, điểm 0.00. Khung 1080×1920 x 0.070–0.849, y 0.273–0.717; 1320×2868 x 0.069–0.852, y 0.322–0.684 (đạt).
- Luật đợt 1: `Yw10` (10/32) LOSE 27.0 % (đạt). `m6phys 53:S` L1 OK(stood); `53:T` lowKeep 64.6, điểm 2.4.
- **Lời giải `V10,8` 0/2: LOSE 41.4 % và 45.7 %** (web 34.8 → 97.6). Đợt 1: 23.7 / 27.4 % (web 34.8): dãy L2–L4 đổ, L1 8/29 rồi 29/29, nhưng **B1 chỉ 8/29 và B2 1/29 ở cả hai lượt** (web: B1 kéo B2). Đợt 2: R2–R4 đổ, **R1 chỉ 8/29** ở cả hai lượt.
- Gợi ý: trên Unity 2 quả vào trụ x+ của B1 không làm B1 ngã và không kéo B2; R1 với 2 quả cũng không ngã. Cần đường ngã chắc hơn cho B1 → B2 và R1 (hoặc lời giải thêm quả đúng chỗ), đo lại `L71:V10,8` trên Unity trước khi giao.
