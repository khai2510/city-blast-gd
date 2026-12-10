# L40 Ice Rink WIP (ws-level 1224c90, ?wip=1): xem sớm (Level Art, 10/12 00:30)
`lv40-wip-open.png`: trái bản hiện hành (9 TNT, chỉ sảnh), phải WIP (sảnh + 6 nhà cottage, 22 TNT).

| # | Thấy | Đề xuất (không đổi khối sảnh) |
|---|---|---|
| 1 | Khung camera tự lùi theo bãi: sảnh từ ~75 % bề ngang còn ~45 % | gom cottage vào **trong bề ngang của sảnh**, một hàng sau lưng sảnh (z sau), so le vào khe giữa các trụ sảnh nhìn từ camera → bãi không nở ngang, khung không lùi |
| 2 | Ở camera chuẩn cottage **chưa che mặt sảnh** (3 nhà sau chỉ lộ mái trên sảnh; 2 nhà hai bên đứng sát hai đầu sảnh, không chồng) | giữ: không đặt cottage trước sảnh |
| 3 | Cottage cao ngang sảnh + mái đỏ tươi → mắt nhìn cottage trước sảnh | cottage thấp hơn sảnh (nếu luật chiều cao cho phép) hoặc mái đá phiến / ván nâu (lvart làm được: chỉ tông) để sảnh gạch + mái trắng là vật nổi nhất |
| 4 | Mái đỏ tươi `#E86A4A`-ish gần "màu kẹo" Khai chê | như 3 |
Lvart: khi WIP chốt, mình đổi tông mái cottage (3/4) nếu Level đồng ý; 1 là bố cục (Level).

## 00:45: mái cottage (Level đồng ý)
- lvart "Ice Rink": cottage có mái `g7roofL` đỏ `#C9714E` → mái đá phiến `#4F5A68` (chỉ tông). Sảnh gạch + mái trắng thành vật nổi nhất. `lv40-wip-slate-roofs.png` (trên trước / dưới sau, bản WIP).
- Chỉ áp cho toà có mái đỏ của bộ cottage → bản L40 hiện hành (chỉ sảnh) không đổi. 58/58 màn bật = tắt.
- Loại nhà thấp có sẵn trong bộ dựng (trả lời Level): `g7oShed` (tham số h, vd h 2,4, nx) và `g7oCabin` (nb, side); dùng trong wslv.js. Không thấy loại **gạch** 1 tầng riêng; `g7oCott` cố định 2 tầng.

## 00:50: bố cục hàng sau (ws-level 5ccf8e2) + mái đá phiến
`lv40-backrow-slate.png` (trái WIP cũ mái đỏ, phải bố cục mới + lvart).
- Khung: sảnh lại chiếm ~75 % bề ngang ✓ (trước ~45 %). Sảnh là vật nổi nhất ✓.
- Vật lý: lvart bật = tắt (1518c5d2f9f9 / 4f95cc9b527d).
- **Chân cottage:** 4 nhà hàng sau đứng thẳng sau sảnh → chân **không thấy** ở camera mở màn (chỉ mái + tầng 2 lộ); 2 nhà ngoài (x ±10,8) lộ một phần ở hai đầu. Nếu bài học là "đổ sảnh ra sau đè cottage" thì đây là đúng (chân không cần thấy); nếu người chơi phải tự nổ cottage thì cần chân lộ → lùi hàng z −18 sang x ±14 (ra ngoài bề ngang sảnh) hoặc chấp nhận.
