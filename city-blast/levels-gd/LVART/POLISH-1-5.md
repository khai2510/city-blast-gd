# Polish kiến trúc · Level Art Design

## Trạng thái 09/12
- Khai 09/12: "không phải level nào cũng phải chỉnh; level nào design quá đơn sơ thì chỉnh". Vòng 1 (màu kẹo) và vòng 2 (hắc ín) không đúng ý, nên **đã bỏ hết**.
- **Màn 1–5 (đã chốt trên main) giữ nguyên:** soát cả 58 màn (`survey-sheet1..3.jpg`), 1–5 đã đủ chi tiết, không màn nào đơn sơ.
- Bước build `lvart` (`src/main/lvart.js`) giữ lại làm khung, hiện **không có công thức nào**, nên game không đổi gì. Chỉ đổi màu hiển thị và mảnh trang trí, không đụng khối; `?lvart=0` tắt.
- Kiểm cấu trúc cho các vòng trước: 58/58 màn không đổi (`fingerprint-58.json`).

## Màn trông đơn sơ (soát bằng mắt ảnh mở màn, chờ Khai chọn)
| Màn | Vì sao đơn sơ |
|---|---|
| 29 Car Park | 3 khối hộp, mặt tiền lặp, không mái, không lối vào rõ |
| 21 Floodlit Stand | khán đài xám một khối, hai cột đèn |
| 23 Glass Point | hai toà hộp nhỏ 3 tầng hai bên, giống nhau |
| 47 Telephone Exchange | khối xám trơn, cửa sổ lưới đều |
| ~~54 Canal Row~~ | soát lại 09/12 16:10 (`lv54-check-0912.jpg`): 8 nhà kênh đã có mái hồi, 6 màu gạch khác nhau, cửa hàng tầng trệt, chóp tháp giữa → **không còn đơn sơ, không chỉnh** (đúng ý Khai: chỉ chỉnh màn đơn sơ). Nhà nhỏ ở 393 px là chuyện camera/bố cục của Level (màn đang là "tường" CURVE ưu tiên 2), không phải trang trí. |
| 22 Roadside Motel, 32 The Bullet, 41 The Pencil, 42 Tube Bundle, 43 The Splinter | nhà gạch mái đỏ phụ cùng một mẫu, dùng lại ở nhiều màn |

Lưu ý: màn 12–20 Level đang dựng lại theo chặng CH12-20, nên không đụng.

## Đã làm
| Màn | Trước | Sau (chỉ bề ngoài) | Kiểm |
|---|---|---|---|
| 29 Car Park | bãi xe = 4 sàn xám trơn không có mặt; 2 toà gạch hộp mái bằng | bãi xe: dải lan can bê tông đúc sẵn quanh mép mỗi sàn (chỉ lõm + chỉ màu đất), thanh chắn ở lối vào; toà gạch: gờ mái đá có chỉ răng cưa và viền, chỉ đá ở mỗi sàn, chân tường đá, trụ góc màu đá | 58/58 màn cấu trúc không đổi · `lv29-before-after.jpg` |
| 21 Floodlit Stand | khán đài xám một khối; ghế sọc đỏ/trắng xen nhau (đồ chơi); mái không có mép; cửa xanh dương (màu toà được bảo vệ) | dãy ghế đỏ liền mỗi bậc có lưng ghế; viền mái sẫm + chỉ kem; tường đầu khán đài; cửa soát vé xám đậm | 58/58 cấu trúc không đổi · `lv21-before-after.jpg` |
| 23 Glass Point | tháp kính = các hộp kính giống nhau xếp chồng; mái hiên quán sọc cam/trắng; 2 toà gạch trơn | tháp: chỉ sàn xám thép ở mỗi tầng, vành đỉnh kem dưới mái chóp; quán: mái hiên xanh rêu/kem; toà gạch như L29 (hàm `wing` dùng chung) | 58/58 cấu trúc không đổi · `lv23-before-after.jpg` |
| 47 Telephone Exchange | khối panel xám, cửa sổ vuông nhỏ, không đọc ra thời kỳ | trật tự đứng Art Deco: mỗi cửa thành một ô đứng (kính + ô tường sẫm từ sàn tới sàn) giữa 2 trụ đá kem; gờ đỉnh đá giật cấp; gờ khối đế; chân đá granite sẫm | 58/58 cấu trúc không đổi · `lv47-before-after.jpg` |
| 22 · 32 · 41 · 42 (nhà gạch phụ `g7oCott`) | cùng một mẫu nhà gạch đỏ mái ngói đỏ, cửa chớp xanh ở 4 màn (và 14 · 27) | mỗi màn một kiểu: 22 gạch vàng da bò + mái đá phiến + cửa chớp xanh rêu · 32 gạch đỏ nâu + trụ góc đá kem + cửa chớp đen (giữ mái ngói) · 41 gạch xám vàng + chỉ gạch đỏ + mái đá phiến + cửa chớp kem · 42 tầng trệt trát vữa kem + gạch đỏ + mái đá phiến + cửa chớp đỏ sẫm; mọi nhà có chỉ đá ở sàn tầng và mái. 14 · 27 chưa đụng (14 thuộc chặng 12–20 đang dựng lại) | 58/58 · `cott-22-32-41-42-before-after.jpg` |
| 43 The Splinter | 2 toà gạch trơn (cùng mẫu L29) | gờ mái + chỉ đá như L29 | 58/58 · `lv43-before-after.jpg` |
| 27 Tock Yard (nhà gạch phụ) | cùng mẫu nhà gạch đỏ của 22/32/41/42 | gạch nâu, trụ góc đá, cửa chớp xanh rêu, giữ mái ngói; chỉ đá ở sàn tầng | 58/58 · `lv27-before-after.jpg` |

Soát thêm, không cần chỉnh: 37 Radio Mast (nhà ga gỗ phía trước đã chi tiết), 45 Stack Tower (kho gạch có hồi, khối hộp chồng là ý tưởng của toà chính).
| 12 Lakeside Tower (theo ART-REVIEW, backlog "L12 decor") | chân tháp granite nhạt trông rỗng; mái đua mỏng; 4 toà phụ cùng mẫu, cùng đỏ | chân granite đậm + cửa vòm chính đá kem + bậc; dải đá 4 tầng dày hơn; mái đua nhô 1,1 m + hàng răng cưa; cửa sổ lồi sâu hơn; 4 toà phụ 4 mặt: nâu sẫm (B), gạch cát (C), đỏ cam + mái hiên xanh rêu (F), mặt đá vôi (G), mỗi toà có gờ mái đá | 58/58 · `LV/lakeside-tower/art/decor-before-after.jpg`; cổng 10 cần người chấm khác (mình vừa làm trang trí) |

## Soát 6–10 ở 393 px (09/12)
- 6 Seaside Pier, 7 Grain Elevators, 9 Water Tower, 10 Fire Lookout: đủ chi tiết, không chỉnh.
- 8 Coaling Tower: toà chính là một hộp ván lớn, đọc như cái thùng, nhưng chỉ sửa bề ngoài thì không cứu được. Đã thử ba cách:
  - máng xả than: bị mái kho trước che hết;
  - băng chuyền chéo: thấy rõ nhưng cắt ngang chân tháp gỗ bên trái ở góc mở màn;
  - đai sắt + lá sách: ở 393 px gần như không khác.
  Không commit. Cần đổi hình khối, là việc của Level: ví dụ bin hẹp lại và cao lên có mái dốc, hoặc thêm gian máy trên đỉnh.
