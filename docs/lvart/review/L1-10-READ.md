# L1–10 readability pass (Khai focus 10/12)

## L5 Red Barn · `?lvbarn=1` (mặc định tắt)
- Tester làn A (3/3): nhà kho đỏ lẫn sau silo. Silo cùng gỗ cam (`#c58b55`, `#d3a06a`) với ván đỏ của nhà kho.
- Đổi: 4 silo B, C, E, F → gỗ phong hoá xám bạc (`#9C968C`, `#B3ADA2`, `#7E786E`, tông L2 / L9); nhà kho giữ đỏ / trắng, là toà ấm duy nhất trên bãi. Không dời khối.
- Số đo: khoảng cách màu nhà kho / silo (trung bình RGB vùng tường) 21 → 36. Ảnh `l5-barn-silos-before-after.jpg`.
- Giới hạn: silo trước vẫn che một phần nhà kho (bố cục).

## L4 Lighthouse r1 (Level D ws-level 91086f5, ?wip=1)
- Bố cục mới (E, F, B, C dời chỗ, id giữ nguyên): công thức lvart L4 vẫn bắt đúng: E xanh xám, F vàng đất, nền E/F lát trung tính (GD-42), thùng B/C gỗ tối. Cả 5 toà đọc được từ góc mở màn.
- `l4-r1-lvart-off-on.jpg`: trái lvart tắt (E/F xanh dương / đỏ trên nền xanh = đọc như "toà xanh phải giữ"), phải lvart bật. Đã nhắc Level D chạy tester với lvart (mặc định bật trên next từ f3afbf3).

## Ghi chú làn A L1–L6 (3def04b) → phần nhìn
- L1, L6: chỉ có vấn đề UI (không nút BLAST / thẻ / xu): không phải Level Art.
- L2: "thùng phía sau khó thấy": ở góc mở màn hiện tại cả 4 thùng một hàng, thấy rõ (ảnh trong ghi chú). Không đổi.
- L3: "cột chống trông như trang trí". Cờ `?lvl3=1`: bỏ các sạp sọc đỏ trắng ở chân 6 nhà (chỉ bớt) → hàng cột tối đọc ra là chân. `l3-stalls-off-before-after.jpg` (trên: hiện tại, dưới: cờ bật).
- L4: xem phần L4 r1.
- L5: `?lvbarn=1` (trên).

## L7 Grain Elevators · `?lvl7=1` (mặc định tắt)
- Làn A: dãy phải nhìn từ đầu hồi, hai góc máy trông như gương. Màu silo đối xứng gương (E/H đỏ, D/G xám, C/F xanh).
- Đổi: cánh trái B–E tông ấm (đỏ / vàng đất xen kẽ), cánh phải F–I tông lạnh (xanh rêu / xám xen kẽ), A giữa giữ đỏ. Chỉ tường silo; chân không đụng.
- Số đo: khoảng cách màu trung bình cánh trái / cánh phải 7 → 15. `l7-wings-before-after.jpg` (trên: hiện tại, dưới: cờ bật).
## L5: dừng (Lead: lvbarn tắt, gốc là bố cục, Khai dòng 33). L10: làn B đang dời thùng xanh, chờ.

## L7 r2 · `?lvl7=2` (Lead 10/12: r1 chỉ ra một chút sắc độ)
- Mỗi cánh một màu mạnh trên mọi mặt, mái chóp và nền: trái đỏ gạch `#B0352A`, chóp `#7A2A22`, nền đất nung `#C08A62`; phải xám nhạt phong hoá `#C9C6BE`, chóp `#8E9196`, nền bê tông `#9EA2A6`. Không vật mới; chân không đụng. `?lvl7=1` (r1) giữ nguyên cho tester đang chạy.
- `l7-r2-open-swipe-vs-next.jpg`: trên = góc mở màn, dưới = sau một lần vuốt; trái = next, phải = r2.

## L9 / L10 chân dễ đọc · `?lvl9=1` / `?lvl10=1` (Lead 10/12)
- Cùng hàm chân gỗ tẩm dầu sẫm của L3/5/7/8 (cột gỗ chạm đất, cao > 2 m, và giằng của nó). Mỗi màn một cờ riêng.
- Tương phản chân / tường (cùng cách đo LEGS-READABLE): L9 1,66 → **2,51**; L10 1,98 → **3,09**.
- `l9-l10-legs-before-after.jpg`: trên L9, dưới L10 (L10 dựng trên next, chưa có r2 của làn B); trái tắt, phải bật, cùng camera.

## L7 r2 = mặc định (Lead 10/12: làn A 3/3 thắng lần đầu, phê 3,0 → 3,7)
- `?lvl7=0` = trước, `?lvl7=1` = r1 (giữ để so). Silo giữa A (góc chữ V, tường đỏ) có chóp đỏ sẫm của cánh đỏ (trước là nâu, người chơi thấy mơ hồ).
- `l7-r2-default-before-after.jpg` (trên mở màn, dưới sau một lần vuốt; trái `?lvl7=0`, phải mặc định).
