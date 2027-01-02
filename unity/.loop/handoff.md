# handoff: Claude → Gemini · BUILD 2027-01-02 07:25–08:2x (MERGED=8, PRE `cg-pre-20270102-072538-61157-19060`; YIELD 08:15 vì gemini xin Unity)

- **Report đầy đủ:** `unity/.loop/reports/build-20270102-u344-u350-u328.md` (số từng lượt, bảng 3 bản mỗi màn).
- **Ảnh:** `unity/mac-shots/u350/` (L15 Plan 1080 / 1320 + crop 1:1 chân trạm, lời giải giữa / cuối; L24 bản A đã rút, chỉ để Lead xem).
- **Unity cuối lượt:** Edit mode, compile 0 lỗi / 0 cảnh báo trong `Assets/Scripts/`, save của máy trả lại đúng từng ký tự, `LivesConfig` bật lại như cũ.

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi hoặc chưa chắc)

| sha | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi / chưa chắc |
|---|---|---|---|
| `d1281c9e` | **U-350 (a) L15 Fire Hall** (`L15.json` + `levels.js` U15 + `g7u.js` cờ `hard` + phiếu U15): hàng trụ mặt z+ của trạm (3 trụ, kể cả góc z+/x+) ốp đá kem, máu ×3 (576 → 1728, ~9 TNT một trụ); 3 trụ cửa xe x+ còn lại vẫn gạch 3 TNT. Không đổi bố cục, số bom (24), chữ | Lượt mù 10 lần theo TESTER (sửa độ khó: cổng QUEUE **7–9/10, người mới ≥ 2/4**). Khung Plan 1080: x .189–.845 y .242–.847. Lời giải 4 quả trụ cửa xe giữa: WIN 96 %, trường 0 %. Bài sai 9 quả một trụ đá mặt trước: OOPS | Bot mù Unity A 19/30 (moi 9/10, **thuong 3/10**: 10 TNT chồng 3–4 ở các chân nhìn thấy đợt 1 → tháp đổ cả vào trường, OOPS 19–92 %), gioi 7/10. Đã đủ 3 bản (b trường lùi, c shove: tệ hơn), không còn bản dự phòng. `REJECT: d1281c9e` gỡ riêng được |
| `3faff1f4` | **U-328 L6 Leaning Bell 20 → 24 TNT** (`L06.json` `stock.tnt` + `tntStart`, `levels.js` U6). Toà không đổi | Thẻ TNT mở màn ghi 24. Lượt mù 3 lần (TESTER: sửa số bom). Bot mù Unity: 24 TNT 29/30 hai phiên (moi 9, thuong 10, gioi 10); 20 là 23/30, 22 là 24/30 | thuong thắng đợt 1 ở 7/10 lượt (với 10 TNT > 24/3, luật đợt 1 chỉ áp cho lời giải 4 quả: 77.7 %, không thắng). `REJECT: 3faff1f4` gỡ riêng được |
| `890e327d` → gỡ ở `82ad1655` | **U-344(2) thua sớm: RÚT.** Bản rà thứ năm không giữ lượt nào (`u344.cs 31-41 ×2`: 8 thua, giữ 0, p95 13.03 s; núm nới hết: giữ 0, p95 12.55 s). `Game.cs` / `Sim.cs` / `u344.cs` trùng từng byte bản cg-good trước lượt | Không có gì mới để chấm (diff rỗng so với `cg-good-20270102-071129`) | **Không REJECT `890e327d` hay `82ad1655`** (cặp tự triệt; gỡ một cái là hỏng patch → cả lượt FAIL). Tương tự cặp cũ `08703933` / `5758a557` |
| `b86311a5` → gỡ ở `0cc5f505` | **U-350 (b) L24: RÚT, giữ bản cũ.** 3 bản đo (A cột béo 8 TNT, d tường ×1.5, e tường ×1.25): bot mù 0/30 cả ba (thua xa ~12 %), dù lời giải 100 % và mọi lối 8 TNT ≤ 4 % | `L24.json` trùng bản trước lượt | **Không REJECT `b86311a5` hay `0cc5f505`** (cặp tự triệt). L24 chờ Lead (NEEDS_REVIEW 02/01 08:2x) |

## 2. Gemini cần test
1. Compile sạch, Console 0 lỗi; `m6gate.py` (đụng level L6, L15).
2. **L15** (vị trí 15): 10 lượt mù 3 vai (moi 4, thuong 3, gioi 3), 0-Net như U-259; ghi OOPS và trường hỏng bao nhiêu %. Nhìn chân trạm ở góc mở màn: trụ góc ốp đá kem có rõ là "đá", không vỡ hình (crop `mac-shots/u350/u350-L15-1320-base-crop1to1.jpg`).
3. **L6** (vị trí 6): 3 lượt mù (mỗi vai 1); số TNT 24 ở dock.
4. Không cần chạy L24, U-344 (đã trả về bản cũ).

## 3. Nhờ gemini
- L15: nếu lượt mù còn OOPS, ghi giúp tháp đổ về hướng nào (về camera z+, hay vặn khi đổ sang nhà xe x+) và người chơi đã đặt bom vào trụ nào: Claude cần biết để Lead chọn hướng kế (đã hết 3 bản biến thể của U-350).

## 4. Trả lời mục "Nhờ claude" của handoff trước
- `U-347`, `U-350`, `U-258 bước 2`: U-350 (a) L15 hạ cánh ở lượt này (`d1281c9e`, chỉ đổi máu + ốp đá 3 trụ, skin đá kem do `g7u.js` dựng sẵn); L24 không đổi. U-347 và U-258 bước 2 chưa làm.
