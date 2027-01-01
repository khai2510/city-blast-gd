# Màn 61 · Morning Market · phiếu (U-301)

**Bậc:** Thường (nhịp khó 01/01 13:55; trước đó là màn Nghỉ, cùng bố cục nhưng hai nhà gạch và chân yếu). **Bài:** L2 "đổ dây chuyền" + L6 "dồn bom chỗ cứng": gỗ gãy theo nhau, gạch chặn chuỗi.
**Chữ:** `tip` trống · `dud` "Wood snaps. Brick holds!" · `ftip` **"Pile them on the brick houses."** (6 từ).

## Người chơi thấy gì
Một khu chợ nhỏ 10 nhà chen nhau, mái dốc hai tầng đủ màu: sáu nhà gỗ vách kem, bốn nhà gạch đỏ viền trắng chân cột to, hai trong số đó có tháp chuông. Thử đầu tiên: rải mỗi nhà một quả. Nhà gỗ đổ, nhà bên cạnh gỗ thì gãy theo, nhưng bốn nhà gạch chỉ nứt và đứng chắn giữa các cặp nhà gỗ. Người chơi dừng quanh 30–60 %. Nhận ra: nhà gạch cần dồn bốn quả một cột góc, và khi đổ nó đè luôn nhà gỗ bên cạnh. Khoảnh khắc đẹp: nhà tháp chuông nghiêng, chuông vàng rơi, kéo cả góc chợ xuống ngõ.
Khác màn kề: L60 một toà to, L62 một dãy chung cư cao. Khác L39 (lưới 3 × 3 thưa, mỗi nhà tự đổ) và L46/L91 (chuỗi domino một chiều): đây là khối nhà khít, chuỗi bị nhà gạch cắt thành ba cụm.

## Bố cục (toạ độ web)
Lưới 2 × 5, ngõ giữa 1.8 m chạy theo x, khe giữa hai nhà 0.6 m. Nhà 4.0 × 4.6 m. Bãi (0, 0) r 19, góc xa nhất 12.5 m.
| Hàng | z | x (1 → 5) | Cao |
|---|---|---|---|
| A (xa camera) | −3.2 | −9.2 · **−4.6 gạch** · 0 · **4.6 gạch** · 9.2 | 15.6 · **A2 19.5** · 14.7 · 15.6 · 14.7 |
| B (gần camera) | +3.2 | như trên, B2 và B4 gạch | 15 · 15 · 15 · **B4 19.8** · 15 |
Hai cột nhà gạch (x = −4.6 và 4.6) chia chợ thành ba cặp nhà gỗ. Hai nhà tháp chuông chéo góc nhau (A2, B4). Cả khu đều thấp nên không có toà ≥ 60 m: ngoại lệ của luật chung, giữ vì lệnh là đổi bậc mà không dựng lại toà.

## Kết cấu và màu
Kiểu `g7uMarket61` (`lv/K61-market.js`): tầng trệt 6 cột + 3 tường + sàn, mỗi tầng trên 4 cột + 4 tường + sàn, mái 3 phiến nhẹ. Mỗi cột đứng trên một tấm đá kê nhỏ (chịu kéo yếu) nên nhà bị xô thì đổ cả khối.
- Nhà gỗ: cột 0.85 m, 2 TNT một cột (`pierTnt 1.5`); cột và vách gỗ gãy khi bị gạch vụn đập từ 3 m/s.
- Nhà gạch: cột 1.25 m, 4 TNT một cột (`pierTnt 3.6`); không gãy khi nhà gỗ đổ vào.
Luật chân: `weak-tip`, `shove 7`: mất một cột là nhà ngả về phía đó.
Màu: vữa kem `#FBEFD2`, vàng nhạt `#F6DFA6`, cam đất nhạt `#F2C9A4`; gỗ `#9A6236`; gạch `#D9805C`; mái `#C4553B`, `#6F8C62`, `#D0743F`, `#5F7F6A`; mái che `#4FA37A`, `#F29A3C`, `#E0533D`, `#F5B83D`. Không xanh dương.

## Lời giải
20 quả ở đợt 1 (59 % số TNT): bốn nhà gạch mỗi nhà 4 quả vào cột góc phía ngoài (A2 và B2 góc trái, A4 và B4 góc phải) để chúng ngả ra hai đầu dãy, đè nhà gỗ; hai nhà gỗ giữa A3, B3 mỗi nhà 2 quả. Web: 96.9 %. Chia hai đợt (16 rồi 4) cũng được: 60 → 97 %.
Cách gọn hơn cho người chơi giỏi: 16 quả, bắn cột góc quay ra ngõ, hàng A ngả về giữa chợ, hàng B ngả ra hai đầu: 96.8 %. Hai nhà gạch đối diện mà ngả vào cùng một chỗ trong ngõ thì tựa nhau và kẹt: 30–37 %.

## Số đo (web)
| Khối | Mối nối | TNT | Lời giải | Dồn vào 1 cột | Mù 6 lượt `moi` | `thuong` | `gioi` |
|---|---|---|---|---|---|---|---|
| 328 | 490 | 34 | 96.9 % | 3 % | 6/6 (TB 93.1) | 2/6 (TB 68.8) | 5/6 (TB 91.0) |
Đo với `KEEPHP=1`. Tổng 13/18 = 72 %, không ai thắng ở đợt 1. TNT dùng trung bình 30.3/34 = 89 %. `moi` rải từng quả nhưng vết nứt được giữ nên lượt nào cũng xong; `thuong` dồn 3–4 quả vào nhiều chân của cùng một nhà gạch nên phí bom, thua ở 45–64 %. Vai `gioi` kém `moi` 1 lượt.
Đứng yên 8 s: 0 gãy, lệch 0.002.
Tự phá: ba quả mỗi cột gạch: 17 %. Chỉ bắn sáu nhà gỗ, mỗi nhà 2 quả, kể cả nhắm cho ngả vào nhà gạch: 21–22 %. 34 quả dồn một cột gạch: 12 %. Hai nhà tháp chuông 6 + 5 quả: 37 %. Quét 72 chỗ tầng trệt của sáu nhà, mỗi chỗ 11 quả (một phần ba số TNT): cao nhất 29 %. Cách thắng rẻ nhất tìm được là 16 quả (47 %) ở trên. Không nhà xanh nên không OOPS.

## Rủi ro khi sang Unity
- `shove 7` chỉ đẩy sàn tầng trệt. Nếu Unity ít đổ dồn hơn thì thử `shoveAll 1`; nếu nhà bay quá xa thì hạ về 4.
- Tấm đá kê nhỏ 0.3–0.4 m: kiểm đứng yên trước. Nếu rung gãy, tăng `pad` thêm 0.06.
- Cần giữ `shatter 3` của `wpost` / `wwall` trong JSON (bảng `defs`): mất số này thì chuỗi gỗ đứt và màn thành Khó.
- Nhà gạch phải chịu được nhà gỗ đổ vào: nếu Unity làm cột gạch gãy theo thì màn quá dễ, tăng cột lên 1.35 m.

## Gợi ý art
1. Chợ sớm: nắng thấp, mái che sọc, sạp trái cây cam vàng, đèn lồng giấy nhỏ dưới mái hiên.
2. Nhà gạch phải khác hẳn nhà gỗ ngay từ xa: tường đỏ, viền trắng, cột chân to gấp rưỡi có đế đá.
3. Hai tháp chuông mái nhọn xanh rêu, chuông vàng, cao hơn hẳn để dẫn mắt.
