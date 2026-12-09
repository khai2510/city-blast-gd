# L4 Lighthouse: soát theo phiếu kiến trúc (Level Art, 09/12 23:25)
Bản: next 989eeac (lane A: hải đăng 30,7 m, 2 nhà tắm biển 21,5 m thay cabin, 2 kho, 13 TNT). Phiếu: `LV/lighthouse/0-CARD-LVPROC3.md` (architecture rows ✓).

| Mục | Kết quả |
|---|---|
| Hải đăng đỏ/trắng 8 cạnh, đèn, chân giàn | đọc rõ, chân lộ |
| 2 nhà tắm biển E, F | **lặp L6**: đúng bộ `wsBathHouse` và đúng 2 màu viền xanh `#3D8CB0` / đỏ `#D8482E` của L6 (`lv04-vs-lv06-before.png`) |
| 2 kho B, C | **lặp L7 / L10**: bộ kho ván xanh `#2E5541` / `#3F6F55` |
| Điểm yếu | chân 5 toà lộ, không che nhau |

Sửa (lvart, chỉ tông, giữ bộ dựng + khối; câu chuyện "cảng cá quanh hải đăng"):
- E, F → nhà giữ đèn / nhà thuyền: giữ ván trắng; viền + mái xanh rong `#4F7A6A` (E) và vàng đất `#B8873A` (F). Nhà đỏ cũ cạnh hải đăng đỏ không còn tranh nhau.
- B, C → nhà phơi lưới gỗ quét hắc ín: ván xanh → đen `#3A3632` / `#4A4540`.
`lv04-kits-retoned.png` (trên trước / dưới sau). Vật lý: lvart bật / tắt: 8b627f4c16e1 / bbd8e6464e4a; 58/58 màn bật = tắt. **Kết quả: ĐẠT.**
