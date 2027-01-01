# Màn 96 · Hanging Gardens · phiếu (U-301)

Bậc: **Thường (N)**. Bài: **L4 phá trên, gỡ dưới**. Web: **đạt dải Thường** trên máy chấm chính thức (01/01 tối): 16/18 = 89 %, sát mép trên; nhưng **CHƯA ĐẠT luật lối thắng rẻ**: hai chỗ đặt 8–9 quả ở chân bệ lớn (29–32 %) thắng ngay đợt 1, xem mục 5. Chưa chạy Unity.

**Vị trí trong game: 96** (nhịp khó 01/01 trưa: 96 là Thường). Làm lại 01/01 tối, không bớt bom. Bản cũ dễ quá (12/12 thắng) vì một cột vườn gãy là cả toà đổ: ba quả đặt cạnh cột làm vỡ luôn tấm sàn mái bệ ngay dưới chân nó. Sửa bằng kết cấu nhìn thấy được:
- Bệ hạ từ ba tầng xuống **một tầng**, sàn mái bệ dày gấp rưỡi (1 m), trụ bệ cần bốn quả.
- Sàn vườn là **một tấm liền**: mất một cột vẫn đứng, mất hai cột cạnh nhau mới sập.
- Hai toà đứng xa nhau hơn, toà lớn đổ ít kéo theo toà nhỏ.

## 1. Người chơi thấy gì
- **Cảm giác:** hai toà văn phòng trắng quấn ban công cây xanh, mỗi toà đứng trên một tầng vườn hở cột mảnh, dưới cùng là bệ đá đặc.
- **Ấn tượng:** tầng vườn khuỵu xuống, cả chồng ban công 50 m mất chân, nghiêng rồi đổ ập xuống bãi.
- **Thử đầu tiên:** đặt bom vào chân bệ vì nó gần đất nhất. Bệ chỉ nứt (dồn cả 28 quả vào một trụ bệ lớn được 1.1 %).
- **Vì sao thua:** bắn một cột vườn rồi chuyển chỗ thì toà vẫn đứng (0.8 %); đổ được cả hai phần trên mà hết bom cho bệ thì dừng ở 79–84 %.
- **Câu thua (`ftip`):** "Drop the heavy top first." · `dud`: "The garden columns are thinner!"

## 2. Bố cục (toạ độ web)
| Toà | x | z | Mặt bằng (x × z) | Cao |
|---|---|---|---|---|
| P bệ lớn | −6.0 | +4.8 | 10.4 × 8.4 m, 1 tầng | 5.2 m |
| T vườn treo trên P | −6.0 | +4.8 | 9.2 × 7.2 m, ban công đua 1.5 m, tầng vườn + 10 tầng | tới 61.4 m |
| Q bệ nhỏ | +8.4 | −7.0 | 8.0 × 7.2 m, 1 tầng | 5.2 m |
| S vườn treo trên Q | +8.4 | −7.0 | 6.8 × 6.0 m, ban công đua 1.3 m, tầng vườn + 5 tầng | tới 36.4 m |

Hai toà trên đường chéo ngang khung, mép ban công cách nhau khoảng 3.6 m theo x và 2.5 m theo z, không toà nào che toà nào. Bãi (0, 0) r 18, góc xa nhất 17.3 m.
Khác màn kề và L40–L50: màn 95 (Old Town) ba khu phố quanh quảng trường, màn 97 (Triple Gate) ba toà xếp hàng dọc. L47 cũng nặng đầu nhưng là một tháp và ba nhà thấp; ở đây phần nặng nằm trên tầng vườn hở, đặt bom ở độ cao 7–8 m.

## 3. Kết cấu và vật liệu
- Kit `K96-gardens.js`: `g7uPlinth96` (bệ đá một tầng, 6 trụ bê tông 1.5 m, tường đặc, sàn mái dày 1 m) và `g7uGardens96` (tầng vườn hở 6 cột 0.9 m, trên là các tầng văn phòng có bồn cây bê tông nặng).
- P và T là hai `bid`, chung `bg` 9601; Q và S chung `bg` 9602: luật đế của T và S tác động ngay ở tầng vườn.
- Luật đế T, S: `crush` (mất hai cột cạnh nhau là cả tầng vườn khuỵu), `pierTnt 1.95` (hai quả trúng một cột). P: `stiff`, `reach 2.2`, `shove 1.5`, `pierTnt 4.3` (bốn quả trúng một trụ, hai trụ). Q: `stiff-tip`, `reach 2.2`, `shove 1.5`, `pierTnt 3.3` (ba quả một trụ). `u70.bond 1`.
- Độ bền sàn so với sàn thường: mái bệ gấp 7 (`dkh 7`), sàn vườn gấp 4 (`gk 4`). Hai sàn này nhìn là thấy dày hơn: mái bệ 1 m ốp đá, sàn vườn mang bồn cây.
- Khối lượng: P 11 %, T 56 %, Q 8 %, S 25 %.
- Màu: bê tông trắng ngà, mép ban công gỗ sồi, cây xanh tươi, bệ đá be, kính xám than.

## 4. Lời giải
- Đợt 1 (8 TNT): `T:z+` tầng 1 cột 0 và 1, `S:z+` tầng 1 cột 0 và 1, mỗi cột hai quả → 81.7 %. Hai phần trên đổ hết, hai bệ còn.
- Đợt 2 (14 TNT): `P:z+` trụ 0 và 1 mỗi trụ bốn quả, `Q:z+` trụ 0 và 1 mỗi trụ ba quả → 91.5 %. Chỉ bắn P (tổng 16 quả) đã được 88.0 % trên máy mô phỏng.

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 256 / 619 (1157 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.019 m |
| TNT | 28 |
| Lời giải đợt 1 / đợt 2 | 81.7 % / 91.5 % |
| Sai cách (rải bom lên tường bệ) | 2.2 % (6 TNT) |
| Chơi mù `moi` (`blind 6`, NOISE=1, KEEPHP=1) | 5/6, TB 86.8 %, dùng 26.3 TNT; ván thua 82 % |
| Chơi mù `thuong` | 5/6, TB 91.3 %, dùng 26.3 TNT; ván thua 83 % |
| Chơi mù `gioi` | 6/6, TB 89.5 %, dùng 22.0 TNT |

Cả ba vai 16/18 (89 %). Ván thua sát nút (70–84 %): 2/2.
Tự phá, dồn cả 28 quả vào một chỗ: cột vườn T 52 %, cột vườn S 19.4 %, trụ bệ P 1.1 %, trụ bệ Q 19.4 %. Bốn quả vào một cột vườn: 0.5–0.8 %, toà vẫn đứng. Mối nối gãy lúc vào màn: 0/619.
Chỉ bắn hai phần trên (8–9 quả, chín cách đặt): 79.2–84.4 %, luôn dừng dưới ngưỡng thắng.

**Lối thắng rẻ còn lại:** quét 82 chỗ đặt 8–9 quả, hai chỗ thắng ngay đợt 1, đều ở chân bệ lớn: 4 + 4 vào hai trụ mặt bên `x+` (8 quả) được 87.8 %, 9 quả vào ô tường mặt sau được 86.1 %. Bệ ngã, toà trên ngã trúng toà nhỏ, đổ cả. Luật màn Thường muốn đợt 1 không thắng được với 1/3 số bom (9.3 quả) trở xuống.
Đã hết năm lượt chỉnh nên chưa đưa cách sửa vào tệp. **Đề xuất:** `pierTnt` của P từ 4.3 lên 5.3 (năm quả trúng một trụ). Máy mô phỏng: quét lại 25 chỗ quanh bệ lớn, không chỗ nào thắng (cao nhất 82.8 %); lời giải đợt 2 phải đặt năm quả một trụ thay vì bốn. Chưa đo bot mù cho bản này. Lead quyết.

## 6. Rủi ro khi sang Unity
- Bài học cần đặt bom trên tầng vườn (cao 7–8 m). Kiểm trên điện thoại: bấm trúng cột vườn được không, có bị ban công phía trên che không.
- **Một cột gãy thì toà phải còn đứng.** Nếu Unity vẫn đổ khi mất một cột: kiểm sàn mái bệ (`dkh`) và sàn vườn (`gk`) có giữ đúng máu sau khi nhập không, rồi mới tăng `u70.bond`.
- Hai phần trên đổ hết chỉ được 79–84 %. Unity tính mảnh vụn nằm trên bệ cao hơn web thì nhiều ván dừng ngay dưới 85 %: hạ `pierTnt` của Q xuống 2.3 (hai quả) trước.
- Hai toà có thể kéo nhau đổ. Web: chín quả dồn vào một cột góc sau của T thì T ngã trúng S, được 82.1 %; bắn S 4 + 4 thì S ngã trúng T, được 82.9 %. Cả hai dưới ngưỡng nhưng sát; nếu Unity vượt 85 % thì dời hai toà xa nhau thêm.

## 7. Gợi ý vẽ cho Gemini
1. Ban công bê tông trắng dày, mép gỗ, cây tràn qua mép thành từng cụm tròn; cây phải nhìn nặng.
2. Tầng vườn: cột tròn mảnh, sáng, khoảng hở có bụi cây; đây là chỗ mắt phải nhìn vào đầu tiên.
3. Bệ đá be khối lớn, mạch đá ngang to, mái đá dày, cửa kính tối; nhìn là biết chắc hơn phần trên.
