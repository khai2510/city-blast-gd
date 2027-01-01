# Màn 63 · Quiet School · phiếu (U-301)

**Bậc:** Thường. **Bài:** L7 "tránh nhà xanh": tháp cao đổ được về bốn phía, một phía có trường học.
**Chữ:** `tip` trống · `dud` "Which way will it fall?" · `ftip` **"Make it fall away from blue."** (6 từ).

## Người chơi thấy gì
Một tháp hành chính gạch đỏ có đồng hồ bốn mặt, mái đồng xanh rêu, hai dãy nhà phụ thấp đứng phía trước. Trường học xanh nằm yên bên trái, lùi sau tháp. Hai mặt khuất (trái và sau) là tường đá đặc có gân, hai mặt gần camera đứng trên ba trụ gạch to. Thử đầu tiên: rải bom mỗi chân một quả. Nhà phụ đổ, tháp chỉ nứt. Tháp cần mất hai trụ gạch liền nhau mới ngả và ngả về phía mất trụ. Dồn bom vào hai trụ gần camera thì tháp nằm đè một nhà phụ. Cố đánh mặt trái thì 12 quả chưa thủng bức tường đá, mà thủng thì tháp ngả về phía trường. Khoảnh khắc đẹp: tháp 56 m ngả chậm, mặt đồng hồ quay nghiêng rồi đập xuống sân.
Khác màn kề: L62 dãy chung cư cong, L64 ba tháp bê tông lõi lộ.

## Bố cục (toạ độ web)
Bãi (−2, 0) r 22, góc xa nhất của nhà mục tiêu 17.6 m.
| Id | Nhà | Vị trí (x, z) | Đáy | Cao |
|---|---|---|---|---|
| T | tháp gạch | (0, −1.5) | 9.4 × 9.4 | 56 (mái tới 65) |
| E | nhà phụ 4 tầng | (12, −6.4) | 5.2 × 6.8 | 16.8 |
| S | nhà phụ 4 tầng | (0.2, 10.2) | 6.8 × 5.2 | 16.8 |
| trường | nhà xanh 3 tầng | (−16.5, 2) | 2 × 3 gian | 11.6 |

## Kết cấu và màu
Kiểu mới `g7uCivic63` (`lv/K63-tower.js`, kèm bộ dựng tháp `A1.h.t63` dùng chung cho L64, L66, L67, L68, L70): tầng trệt cao 7.5 m: 3 trụ gạch 2.1 m ở góc gần camera (4 TNT một trụ), hai bức tường đá 3.0 × 1.45 m và một khối đá góc 2 × 2 m ở hai mặt khuất (8 TNT mỗi cái), 6 đoạn lõi rỗng phía trên, mỗi khối thân chịu 12 TNT (`sk 12`, để bắn vào thân không rẻ hơn bắn đúng chân). Nhà phụ: `g7uBrickHouse`.
Luật chân: T `stiff-tip` (mất 2 trụ liền nhau), `reach 1.25`, `pierTnt 4.4`, `shove 2.5`, tường đá giữ máu riêng bằng `hpK`; nhà phụ `weak-tip`, `pierTnt 1.8`.
Màu: gạch `#B9583E` / `#96432F`, viền kem `#F3E8D0`, mái `#5E8C74`, nhà phụ `#E2B277` và `#E8C08A`. Xanh dương chỉ ở trường học.

## Lời giải
10 quả ở đợt 1 (42 % số TNT): trụ góc và trụ giữa mặt x+ của tháp mỗi trụ 4 quả, 2 quả cho nhà phụ trái; nhà phụ phải bị tháp đè. Web: 99.6 %, nhà xanh 0 %. Bớt còn 3 quả mỗi trụ thì tháp vẫn đứng (0 %).

## Số đo (web)
| Khối | Mối nối | TNT | Lời giải | Mù 6 lượt `moi` | `thuong` | `gioi` |
|---|---|---|---|---|---|---|
| 157 | 319 | 24 | 99.6 % | 5/6 (TB 94.5) | 4/6 (TB 70.1) | 6/6 (TB 99.0) |
Đo với `KEEPHP=1` (vết nứt giữ giữa các đợt như Unity). Tổng 15/18 = 83 %, không ai thắng ở đợt 1, không lượt nào OOPS, TNT trung bình khi chơi 20.8/24 = 87 %.
Đứng yên 8 s: 0 gãy, lệch 0.006.
Tự phá: 12 quả dồn một trụ gạch: 1.2 %. Mỗi trụ 3 quả: 0 %. 4 + 3 quả: 82 %, 4 + 4 quả: 79.9 %, chưa đủ 85 %, phải đánh thêm nhà phụ (đợt 2 thêm 2 quả: 97.5 %). Hai trụ mặt z+ (8 quả): 82.2 %. Riêng nhà phụ trái: 5.5 %. 24 quả vào một bức tường đá: 1.5 %. 12 + 12 quả vào tường đá và khối góc phía sau: tháp ngả về trường, nhà xanh vỡ 35 %, tính thua. Bắn vào thân tháp: 4 + 4 quả ở tầng trên mặt x+: 80 %, 24 quả một chỗ: 82 %. Quét 36 cách bắn 10 quả quanh chân và thân: không cách nào thắng (cao nhất 82 %), vì nhà phụ phía kia vẫn còn. Không có cách thắng dưới 9 quả trong các cách đã thử.

## Rủi ro khi sang Unity
- Mảnh văng ngược về trường khi tháp đổ đúng hướng: trên web 0 %. Nếu Unity > 2 % thì lùi trường thêm 2 m về x−, vẫn hỏng thì bỏ nhà xanh.
- Nổ chồng có thể cắt đứt mối nối đất của trụ gạch dù trụ còn: đo riêng hướng đổ khi bắn 1 trụ.
- Tháp dùng lõi rỗng `g7uPtCore`; giữ nguyên bảng `defs` trong JSON.

## Gợi ý art
1. Tháp gạch đỏ, góc xây đá kem so le, mặt đồng hồ kem viền nâu sáng rõ từ xa.
2. Trường xanh yên tĩnh, có cây và sân nhỏ, đặt giữa khoảng cỏ trống để thấy rõ là vật cần tránh.
3. Hai nhà phụ gạch vàng nhạt, mái hiên xanh rêu cùng tông mái tháp.
