# Màn 61 · Morning Market · phiếu (U-301)

**Bậc:** Nghỉ (sau Boss L60). **Bài:** không dạy gì mới. Cảm giác: "một quả ở chỗ các nhà giáp nhau, cả góc chợ sập vào nhau".
**Chữ:** `tip` trống · `dud` "Try the spot where houses meet!" · `ftip` **"Blast where the houses meet."** (5 từ).

## Người chơi thấy gì
Một khu chợ nhỏ 10 nhà chen nhau, mái dốc hai tầng đủ màu, hai nhà gạch có tháp chuông nhô cao. Thử đầu tiên: bấm vào nhà tháp chuông. Nhà đó đổ, kéo theo 1–2 nhà cạnh, còn lại nửa chợ. Sau đó thấy khe giữa các nhà chỉ 0.6 m: đặt ở góc khe thì 3–4 nhà mất cột cùng lúc và đổ dồn vào nhau. Khoảnh khắc đẹp: bốn góc chợ nghiêng vào giữa, mái ngói trượt xuống ngõ.
Khác màn kề: L60 một toà to, L62 một dãy chung cư cao. Khác L39 (lưới 3 × 3 thưa, mỗi nhà tự đổ) và L46/L91 (chuỗi domino một chiều): đây là khối nhà khít, đổ theo cụm.

## Bố cục (toạ độ web)
Lưới 2 × 5, ngõ giữa 1.8 m chạy theo x, khe giữa hai nhà 0.6 m. Nhà 4.0 × 4.6 m. Bãi (0, 0) r 19, góc xa nhất 12.5 m.
| Hàng | z | x (1 → 5) | Cao |
|---|---|---|---|
| A (xa camera) | −3.2 | −9.2 · −4.6 · 0 · 4.6 · 9.2 | 15.6 · **A2 19.5** · 14.7 · 15.6 · 14.7 |
| B (gần camera) | +3.2 | như trên | 15 · 15 · 15 · **B4 19.8** · 15 |
Hai nhà tháp chuông chéo góc nhau (A2, B4). Quầy hàng, mái che sọc của hàng B quay ra camera, của hàng A quay ra sau.

## Kết cấu và màu
Kiểu mới `g7uMarket61` (`lv/K61-market.js`): tầng trệt 6 cột + 3 tường + sàn, mỗi tầng trên 4 cột + 4 tường + sàn, mái 3 phiến nhẹ. 8 nhà gỗ, 2 nhà gạch. Mỗi cột đứng trên một tấm đá kê nhỏ (chịu kéo yếu) nên nhà bị xô thì đổ cả khối. Cột và vách gỗ gãy khi bị gạch vụn đập từ 3 m/s.
Luật chân: `weak-tip`, `pierTnt 1`, `shove 7`.
Màu: vữa kem `#FBEFD2`, vàng nhạt `#F6DFA6`, cam đất nhạt `#F2C9A4`; gỗ `#9A6236`; gạch `#D9805C`; mái `#C4553B`, `#6F8C62`, `#D0743F`, `#5F7F6A`; mái che `#4FA37A`, `#F29A3C`, `#E0533D`, `#F5B83D`. Không xanh dương.

## Lời giải
4 quả ở đợt 1, mỗi quả một cột quay ra ngõ: A2, A4, B2, B4 (cột ở góc khe). Web: 97.3 %.

## Số đo (web)
| Khối | Mối nối | TNT | Lời giải | 24 quả vào 1 cột | Mù 6 lượt `moi` | `thuong` | `gioi` |
|---|---|---|---|---|---|---|---|
| 328 | 490 | 34 | 97.3 % (4 quả) | 24.7 % | 6/6 (TB 97.2) | 6/6 (TB 96.5) | 6/6 (TB 97.9) |
Đứng yên 8 s: 0 gãy, lệch 0.003. Tổng mù 18/18. TNT dùng khi thắng: `moi` 12, `gioi` 26, `thuong` 28.
Bốn vòng chỉnh: 24 quả `thuong` 1/6 → `shove` 5 rồi 7 → 28 và 30 quả 4/6 (sót hai nhà ở đầu dãy) → 34 quả 6/6.
Tự phá: dồn hết vào một cột chỉ hạ 2 nhà (24.7 %). Bắn bừa vẫn thắng, đúng ý màn Nghỉ. Không nhà xanh nên không OOPS. Không có phần sót ngoài tầm với.

## Rủi ro khi sang Unity
- `shove 7` chỉ đẩy sàn tầng trệt. Nếu Unity ít đổ dồn hơn thì thử `shoveAll 1`; nếu nhà bay quá xa thì hạ về 4.
- Hai khối kê đá nhỏ 0.3 m: kiểm đứng yên trước. Nếu rung gãy, tăng `pad` lên 0.36.
- Cần giữ `shatter 3` của `wpost` / `wwall` trong JSON (bảng `defs`); mất số này thì chuỗi đứt, `thuong` rớt còn khoảng 1/6.

## Gợi ý art
1. Chợ sớm: nắng thấp, mái che sọc, sạp trái cây cam vàng, đèn lồng giấy nhỏ dưới mái hiên.
2. Mái ngói hai tầng là nét chính, giữ 4 màu mái khác nhau để đọc ra 10 nhà.
3. Hai tháp chuông mái nhọn xanh rêu, chuông vàng, cao hơn hẳn để dẫn mắt.
