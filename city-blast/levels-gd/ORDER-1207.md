> **ARCHIVED 08/12/2026 — history only, NOT a rule source.** Rules: `city-blast/levels-gd/RULES.md` (D-blast-RULES1). Process: skill `blast-level-standard`.

# ORDER-1207: 56 màn theo Lịch mở khoá v2 (Khai 07/12)

Khai 07/12: "sắp xếp lại cho đúng với kế hoạch launch các obstacle, boosters" + "tester chạy qua các level, có level nào độ khó không hợp lý? Chỉnh lại".
Thứ tự: `src/g7hard/patch.js` PLACE / INTRO_AT. Kiểm: `node src/g7hard/check-order.js` = PASS (glass = trang trí, không thẻ; WALL làm mới từ bot 07/12).
Bot: 5 lượt casual, lần chơi đầu, trên bản dựng ws-level. TNT dùng = % số TNT màn cho.

| # | Màn | Bậc | Thẻ mới | TNT (cũ→mới) | Vật liệu | Bot thắng | TNT dùng | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| 1 | Twin Mills | T |  | 4 | gỗ | 5/5 | 75% |  |
| 2 | Pit Head | T |  | 11 | gỗ | 5/5 | 100% |  |
| 3 | Market Hall | T |  | 11 | gỗ | 5/5 | 93% |  |
| 4 | Lighthouse | N |  | 12 | gỗ | 5/5 | 70% |  |
| 5 | Red Barn | N |  | 13 | gỗ | 5/5 | 97% |  |
| 6 | Seaside Pier | N |  | 10 | gỗ | 5/5 | 96% |  |
| 7 | Grain Elevators | R |  | 13 | gỗ | 5/5 | 94% |  |
| 8 | Coaling Tower | H |  | 11 | gỗ | 3/5 | 100% |  |
| 9 | Water Tower | R | Wrecking Ball | 10 | gỗ | 5/5 | 82% |  |
| 10 | Fire Lookout | N |  | 12 | gỗ | 5/5 | 100% |  |
| 11 | Hop Kiln | R | Gạch | 12 | gỗ+gạch | 4/5 | 100% |  |
| 12 | Shot Tower | N |  | 12 | gỗ+gạch | 4/5 | 97% |  |
| 13 | Market House | N |  | 12 | gỗ+gạch | 5/5 | 100% |  |
| 14 | Old Tock Row | N |  | 19→14 | gỗ+gạch | 5/5 | 64% | từ màn 32 |
| 15 | Fire Station | R | Toà xanh | 11 | gỗ+gạch | 5/5 | 73% |  |
| 16 | Doorstop Corner | N | Xoay camera | 12→11 | gỗ+gạch+kính | 5/5 | 55% | từ màn 22 |
| 17 | Bathhouse | N |  | 14→11 | gỗ+gạch+kính | 5/5 | 69% | từ màn 21 |
| 18 | Watch Keep | H |  | 25 | gạch+bê tông | 0/5 | 100% | từ màn 14 |
| 19 | Valley Station | N | Safety Net | 13→10 | gỗ+gạch | 5/5 | 56% | từ màn 16; bê tông → gạch (07/12); cổng 3 & nửa TNT vẫn trượt như bản bê tông (3 TNT 71 %, nửa TNT 99 %) |
| 20 | Needle Court | R |  | 12 | gỗ+gạch+kính | 5/5 | 69% | bê tông → gạch (07/12); cổng 3 & nửa TNT vẫn trượt như bản cũ (98/100 %) |
| 21 | Floodlit Stand | N | Bê tông | 11→10 | bê tông | 5/5 | 66% | từ màn 17 |
| 22 | Roadside Motel | N |  | 15→10 | gỗ+gạch+bê tông | 5/5 | 58% | từ màn 18 |
| 23 | Glass Point | N |  | 14→12 | gỗ+gạch+bê tông+kính | 5/5 | 72% |  |
| 24 | Library | N |  | 15 | gỗ+gạch+bê tông | 5/5 | 75% | từ màn 31 |
| 25 | Tram Depot | N | Thùng đỏ | 11 | gỗ+gạch+kính | 5/5 | 71% |  |
| 26 | Rail Terminus | N |  | 8 | gỗ+gạch | 5/5 | 55% |  |
| 27 | Tock Yard | N |  | 20→11 | gỗ+gạch | 5/5 | 58% |  |
| 28 | Dome Works | H |  | 8 | bê tông | 1/5 | 100% | từ màn 29 |
| 29 | Car Park | R |  | 14→10 | gạch+bê tông | 5/5 | 58% | từ màn 30 |
| 30 | Lift Bridge | SH |  | 6 | gạch+bê tông | 2/5 | 80% | từ màn 24 |
| 31 | Star Dome | N | Sky Strike | 19 | gỗ+gạch+bê tông+kính | 5/5 | 77% | từ màn 36 |
| 32 | The Bullet | N |  | 16→13 | gỗ+gạch+bê tông+kính | 5/5 | 71% | từ màn 33 |
| 33 | Shell Hall | R | Nổ nhiều đợt | 6 | gỗ+bê tông | 4/5 | 100% | từ màn 35 |
| 34 | Rivet Depot | N |  | 14→13 | gỗ+gạch+bê tông | 5/5 | 63% | từ màn 28 |
| 35 | Grand Stage | H |  | 24 | bê tông | 4/5 | 100% | từ màn 19 |
| 36 | Harbour Crane | R | Thép | 13 | gỗ+gạch+bê tông+thép | 5/5 | 68% | từ màn 40 |
| 37 | Radio Mast | N |  | 15→11 | gỗ+bê tông+thép | 4/5 | 87% | từ màn 46 |
| 38 | Parachute Tower | N |  | 11 | gỗ+gạch+bê tông+thép | 5/5 | 82% | từ màn 48 |
| 39 | Sky Steps | SH |  | 8 | gỗ+bê tông+thép+kính | 0/5 | 90% | từ màn 51 |
| 40 | Ice Rink | N |  | 9 | gỗ+gạch+bê tông+kính | 5/5 | 84% | từ màn 37 |
| 41 | The Pencil | N |  | 12→11 | gỗ+gạch+bê tông | 5/5 | 75% |  |
| 42 | Tube Bundle | N |  | 12→11 | gỗ+gạch+bê tông | 5/5 | 78% |  |
| 43 | The Splinter | N |  | 14→11 | gỗ+gạch+bê tông+kính | 5/5 | 78% |  |
| 44 | Glass Spine | SH |  | 26 | bê tông+kính | 5/5 | 91% | từ màn 34 |
| 45 | Stack Tower | R |  | 14→12 | gỗ+gạch+bê tông | 5/5 | 70% |  |
| 46 | Palm House | N |  | 12 | gỗ+bê tông+thép+kính | 5/5 | 90% | từ màn 47 |
| 47 | Telephone Exchange | N |  | 10 | gỗ+bê tông | 5/5 | 82% | từ màn 38 |
| 48 | Five Eaves | SH |  | 37 | gỗ+gạch+bê tông | 5/5 | 100% | từ màn 44 |
| 49 | Long Legs | N |  | 18 | gỗ+bê tông+kính | 4/5 | 100% | từ màn 50 |
| 50 | Big Bow | SH |  | 6 | bê tông | 0/5 | 50% | từ màn 49 |
| 51 | High Cistern | N |  | 20 | gỗ+gạch+thép | 5/5 | 100% | từ màn 56 |
| 52 | Canal Row | SH |  | 21 | gỗ+bê tông | 0/5 | 100% | từ màn 39; bot 0/5, chỉ phá 8%: cần Mac xem |
| 53 | Sky Saucer | N |  | 9 | gỗ+bê tông+thép+kính | 0/5 | 100% | giữ 53, chờ Khai A/B; bot 0/5 |
| 54 | Deco Needle | H |  | 7 | gỗ+bê tông | 5/5 | 83% | từ màn 52 |
| 55 | Grain Elevator | N |  | 26 | gỗ+gạch+bê tông+kính | 4/5 | 100% | từ màn 54 |
| 56 | Sister Spires | H |  | 8 | gỗ+bê tông+kính | 2/5 | 82% | từ màn 55 |
