# Màn 63 · Quiet School · phiếu (U-301)

**Bậc:** Thường. **Bài:** L7 "tránh nhà xanh": tháp cao đổ được về bốn phía, một phía có trường học.
**Chữ:** `tip` trống · `dud` "Which way will it fall?" · `ftip` **"Make it fall away from blue."** (6 từ).

## Người chơi thấy gì
Một tháp hành chính gạch đỏ có đồng hồ bốn mặt, mái đồng xanh rêu, hai dãy nhà phụ thấp đứng phía trước. Trường học xanh nằm yên bên trái, lùi sau tháp. Hai mặt khuất (trái và sau) đứng trên trụ đá bè dày, hai mặt gần camera đứng trên trụ gạch mảnh. Thử đầu tiên: bấm chân tháp ở mặt gần mình. Tháp cần mất hai trụ liền nhau mới đổ và đổ về phía mất trụ. Bắn góc gạch gần camera thì tháp nằm đè hai nhà phụ: thắng. Cố đánh mặt trái thì tốn 12 quả và tháp ngả về phía trường. Nhà phụ bên trái bắn sai mặt cũng văng gạch về trường. Khoảnh khắc đẹp: tháp 56 m ngả chậm, mặt đồng hồ quay nghiêng rồi đập xuống sân.
Khác màn kề: L62 dãy chung cư cong, L64 ba tháp bê tông lõi lộ.

## Bố cục (toạ độ web)
Bãi (−2, 0) r 22, góc xa nhất của nhà mục tiêu 19.6 m.
| Id | Nhà | Vị trí (x, z) | Đáy | Cao |
|---|---|---|---|---|
| T | tháp gạch | (0, −1.5) | 9 × 9 | 56 (mái tới 65) |
| E | nhà phụ 4 tầng | (12, −6.4) | 5.2 × 6.8 | 16.8 |
| S | nhà phụ 4 tầng | (0.2, 10.2) | 6.8 × 5.2 | 16.8 |
| trường | nhà xanh 3 tầng | (−16.5, 2) | 2 × 3 gian | 11.6 |

## Kết cấu và màu
Kiểu mới `g7uCivic63` (`lv/K63-tower.js`, kèm bộ dựng tháp `A1.h.t63` dùng chung cho L64, L66, L67, L69, L70): 8 trụ quanh tầng trệt cao 7.5 m: 3 trụ gạch 1.5 m ở góc gần camera, 5 trụ đá bè dày ở hai mặt khuất (mỗi trụ chịu 6 quả), 6 đoạn lõi rỗng phía trên. Nhà phụ: `g7uBrickHouse`.
Luật chân: T `stiff-tip` (mất 2 trụ liền nhau), `reach 1.25`, `pierTnt 1.3`, `shove 2.5`; nhà phụ `weak-tip`, `pierTnt 1.3`.
Màu: gạch `#B9583E` / `#96432F`, viền kem `#F3E8D0`, mái `#5E8C74`, nhà phụ `#E2B277` và `#E8C08A`. Xanh dương chỉ ở trường học.

## Lời giải
8 quả ở đợt 1: trụ góc và trụ giữa mặt x+ của tháp, mỗi nhà phụ 2 quả. Web: 100 %, nhà xanh 0 %.

## Số đo (web)
| Khối | Mối nối | TNT | Lời giải | Mù 6 lượt `moi` | `thuong` | `gioi` |
|---|---|---|---|---|---|---|
| 163 | 335 | 24 | 100 % | 6/6 (TB 97.4) | 3/6 (TB 56.7) | 5/6 (TB 82.0) |
Tổng 14/18 = 78 %, đúng dải Thường. Nhà xanh hỏng quá 5 % là thua: 1 trong 18 lượt thua vì trường (hỏng 5.9 %, bắn sai mặt nhà phụ S).
Đứng yên 8 s: 0 gãy, lệch 0.003.
Tự phá: dồn 12 quả vào một trụ góc gạch: tháp đổ và đè một nhà phụ, 81.6 %, vẫn phải bắn nhà phụ còn lại. 12 quả vào mặt trái (trụ đá): tháp đè trường, hỏng 85–100 %: thua, đúng bài. 6 quả vào mặt trái nhà phụ S: 6.3 %, trường không hỏng.

## Rủi ro khi sang Unity
- Mảnh văng ngược về trường khi tháp đổ đúng hướng: trên web 0 %. Nếu Unity > 2 % thì lùi trường thêm 2 m về x−, vẫn hỏng thì bỏ nhà xanh.
- Nổ chồng có thể cắt đứt mối nối đất của trụ gạch dù trụ còn: đo riêng hướng đổ khi bắn 1 trụ.
- Tháp dùng lõi rỗng `g7uPtCore`; giữ nguyên bảng `defs` trong JSON.

## Gợi ý art
1. Tháp gạch đỏ, góc xây đá kem so le, mặt đồng hồ kem viền nâu sáng rõ từ xa.
2. Trường xanh yên tĩnh, có cây và sân nhỏ, đặt giữa khoảng cỏ trống để thấy rõ là vật cần tránh.
3. Hai nhà phụ gạch vàng nhạt, mái hiên xanh rêu cùng tông mái tháp.
