# Màn 98 · Old Town · phiếu (U-301)

Bậc: **Thường (N)**. Không có bài mới. Web: **ĐẠT (02/01):** `blind 6` 13/18 = 72 % (dải 70–90 %), không có lối thắng rẻ. Chưa chạy Unity.

**Vị trí trong game: 95** (tệp vẫn là L98), giữa Steel Lattice và Hanging Gardens. Nhịp khó 01/01 trưa bỏ bậc Nghỉ. Bản cũ thắng 18/18 với 6 quả, nên siết bằng kết cấu thấy được, không bớt bom: chân nhà đổi từ trụ gạch 0.95 m một quả sang **trụ đá 1.3 m, hai quả** mới gãy.

## 1. Người chơi thấy gì
- **Cảm giác:** một góc phố cổ: mười hai căn nhà không căn nào giống căn nào, quây quanh quảng trường lát đá có đài nước.
- **Ấn tượng:** cả khu bốn nhà cùng khuỵu một lúc, mái ngói, đầu hồi bậc thang và ống khói đổ chồng lên nhau.
- **Thử đầu tiên:** rải bom dọc các cửa hàng quanh quảng trường. Trụ đá chỉ nứt; khu nào gãy hai trụ cạnh nhau là sập cả khu.
- **Vì sao thua:** ba khu nặng gần bằng nhau, bỏ sót một khu là dừng quanh 49 %.
- **Câu thua (`ftip`):** "Each quarter falls as one." · `dud`: "Two piers side by side!"

## 2. Bố cục (toạ độ web)
| Khu | x | z | Số tầng bốn nhà | Cao |
|---|---|---|---|---|
| A khu trái | −6.7 | +6.7 | 5, 4, 4, 5 | 17–21 m |
| B khu phải | +6.7 | −6.7 | 5, 5, 4, 4 | 17–21 m |
| C khu sau | −6.7 | −6.7 | 6, 5, 5, 6 | 21–26 m |
| Quảng trường | +6.7 | +6.7 | lát đá, đài nước thấp | – |

Mỗi khu 10 × 10 m, chia 2 × 2 nhà, mỗi nhà 5 × 5 m. Phố giữa hai khu rộng 3.4 m. Lưới đều 2 × 2 ô, ô gần máy quay để trống nên thấy đủ ba khu. Góc xa nhất 16.5 m.
Khác màn kề và L40–L50: màn 94 (Steel Lattice) một tháp thép và hai khối thấp, màn 96 (Hanging Gardens) hai toà văn phòng nặng đầu. Màn 91 là hai dãy nhà vuông góc, màn 99 hai dãy song song; ở đây là các khu khối vuông, nhà quay lưng vào nhau.

## 3. Kết cấu và vật liệu
- Kit `K98-oldtown.js`, kiểu `g7uQuarter98`: bốn nhà chung lưới 3 × 3 trụ, chung `bg`. `gp` là bề rộng trụ tầng trệt.
- Năm kiểu nhà: khung gỗ trát vữa (`tim`), đầu hồi bậc thang (`step`), mái ngói hai dốc (`tile`), mái bốn dốc (`hip`), mái bằng có vườn (`flat`). Tầng trệt nhà nào cũng là trụ ốp đá thô, mạch ngang, và cửa hàng có mái che sọc.
- Nhà khung gỗ dùng cột và sàn gỗ từ tầng 1; các nhà khác gạch. Trụ chung giữa nhà gỗ và nhà gạch là trụ gạch.
- Luật đế: `stiff-tip`, `reach 1.6`, `shove 2`, `pierTnt 2.2`, `hold 0` (nửa xa cũng sập theo). Bond gốc.
- Khối lượng: A 32 %, B 33 %, C 36 %.
- Màu: vàng nghệ, đất nung, kem, hồng đất, xanh rêu nhạt; mái đỏ ngói và xám đá; khung gỗ nâu 6B4630; trụ đá CDBFA8. Không dùng xanh dương để khỏi lẫn nhà xanh.

## 4. Lời giải
- Một đợt, 12 TNT (38 %): `A:z+` trụ 1 và 2, `B:x+` trụ 0 và 1, `C:z+` trụ 1 và 2, mỗi trụ hai quả → 97.1 %.

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 336 / 837 (2321 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.006 m |
| TNT | 32 |
| Lời giải | 97.1 % |
| Sai cách (rải bom lên tường) | 15.9 % (16 TNT) |
| Chơi mù `moi` (`blind 6`, NOISE=1, KEEPHP=1, có xoay như BotBench) | 5/6, TB 89.1 %, dùng 31.5 TNT; ván thua 82 % |
| Chơi mù `thuong` | 3/6, TB 65.2 %, dùng 29.7 TNT; ván thua 24, 38, 49 % |
| Chơi mù `gioi` | 5/6, TB 88.1 %, dùng 31 TNT; ván thua 46 % |

Cả ba vai 13/18 (72 %). Ván thua sát nút (70–84 %): 1/5.
Tự phá: dồn cả 32 quả vào một trụ được 1.6–2.2 %. Mối nối gãy lúc vào màn: 0/837.
Lối thắng rẻ: không có. Khu nặng nhất chỉ 36 %, mỗi khu cần ít nhất 4 quả (hai trụ, mỗi trụ hai), nên ít nhất 12 quả (38 %) mới thắng trong một đợt. Hai khu 8 quả được 43.9 %, hai khu 16 quả được 44.3 %. Dò tự động 29 cách đặt 10 quả: cao nhất 28 %. Nửa số bom (16 quả) rải ngẫu nhiên 40 cách: cao nhất 30.6 %.
Các mức đã thử (máy mô phỏng, cùng hạt giống, trụ 1.25–1.4 m): `pierTnt` 1.8 được 18/18; 2.1 được 17/18; **2.2 được 13/18 (bản này)**; 2.4 thì `gioi` 2/6 và `thuong` 1/6; 2.8 thì `gioi` 1/6. Từ 2.1 lên 2.4 là một bậc gắt: chồng quả đặt lệch tay của bot vừa đủ hoặc vừa thiếu để gãy trụ.

## 6. Rủi ro khi sang Unity
- Mảnh trang trí nhiều nhất trong mười màn (2321): đo SetPass ở 1320 px. Cần bớt thì bỏ bồn hoa và chớp cửa sổ trước.
- Cột gỗ tầng trên đứng trên trụ đá rộng hơn: kiểm đứng yên trên Unity, liên kết gỗ và gạch.
- Đài nước là hình gắn trên đế khu C, không phải khối; mảnh vỡ sẽ xuyên qua nó.
- Nếu Unity khó hơn web: hạ `pierTnt` về 1.8 (hai quả) trước khi đụng vào bom; web bản đó thắng 18/18 trên máy mô phỏng.

## 7. Gợi ý vẽ cho Gemini
1. Mười hai căn, mỗi căn một màu và một kiểu mái; tường trát vữa hơi loang, cửa chớp gỗ, bồn hoa dưới cửa sổ.
2. Nhà khung gỗ: dầm nâu sẫm bắt chéo trên nền kem, đọc rõ từ xa; chân đá thô có mạch ngang, nhìn là biết chỗ cứng.
3. Quảng trường lát đá vòng tròn đồng tâm, nước đài phun xanh ngọc nhạt; mái che cửa hàng sọc trắng và đỏ, vàng, xanh rêu.

## 9. Số Unity (build 02/01 04:5x–05:5x, JSON xưởng trùng byte, `play.cs` / `m6phys.cs`; KHÔNG nộp, gỡ trong lượt, số đủ ở `unity/.loop/reports/build-20270102-u301-L71-L99.md`)
- Vị trí 68, commit màn `111ab077`. Khung 1320×2868 x 0.084–0.920, y 0.342–0.734.
- **Luật đợt 1 trượt:** `Yw10` (10 trong 12 quả của lời giải, 10/32) **WIN 88.6 % và 87.2 %** (web 38.2): A 105/105, B 99–102/102, C 110/126.
- Không chạy tiếp vì đã trượt. Gợi ý: trên Unity bỏ 2 trong 6 trụ mà vẫn hạ cả ba toà; mỗi toà cần đủ hai trụ (hoặc lời giải nhiều đợt hơn), đo `L98:Yw10` < 85 % với khoảng ≥ 5 điểm.
