# City Blast game map (tra cứu nhanh)

Bản đồ của game, dựng từ chính repo: các bước build, hàm, flag `?x=`, API test, phần tử DOM, quyết định và tài liệu, cùng quan hệ giữa chúng.
- Nguồn: `src/tools/build-main.js` và các file trung gian của nó, `docs/`, `city-blast/`.
- Không sửa file game nào.

## Tra cứu

```bash
node city-blast/graph/q.js startLevel          # hàm: bước nào thêm, những bước nào bọc lại (wrap)
node city-blast/graph/q.js -k flag frame       # các flag ?frame..., file nào đọc
node city-blast/graph/q.js D-blast-TAP2        # quyết định: tài liệu nào, dòng nào
node city-blast/graph/q.js step:g7-hard        # một bước build: file nguồn, thêm gì, bọc hàm nào
node city-blast/graph/q.js "#blast"            # phần tử DOM
node city-blast/graph/q.js -g T_MAX            # tìm chữ trong src/, docs/, city-blast/ (git grep), khi bản đồ không có
```

- Mỗi hàm hiện luôn **file nguồn:dòng** (ví dụ `src/main/frame.js:116`), mở thẳng file đó để sửa.
- Không thấy trong bản đồ thì q.js tự tìm chữ (git grep) trong src/, docs/, city-blast/.
- Nguồn đã đổi sau lần dựng bản đồ thì q.js in dòng `! map built at …` ở đầu: chạy `build-graph.js` rồi tra lại.

Tổng quan dạng bảng: `GAME-MAP.md` (48 bước build, danh sách flag, API `window.__blast.*`).

## Dựng lại (sau khi repo đổi)

```bash
node city-blast/graph/build-graph.js
```

Lệnh này chạy `build-main` với `KEEP`, mất khoảng 1 phút trên Mac, 4–5 phút trên máy ảo Linux. Nếu đã có thư mục KEEP thì dùng `KEEP=<dir>` để khỏi build lại.

## Giới hạn

- Hàm được nhận theo tên ở cấp trên cùng (`function x(` hoặc `var x = function`).
- Một bước được tính là "bọc" một hàm khi số lần gán lại tên đó (`x = function`) tăng so với bước trước. Cách này đếm theo mẫu chữ nên có thể sót hoặc thừa.
- Số dòng của hàm là dòng trong file nguồn mà bước đó đọc; nếu không tìm được (vài hàm sinh ra lúc build) thì là dòng trong file trung gian của bước.

Graphify (app.graphify.com): repo này chưa được bật. Khai bật ở mục Repositories thì agent dùng được `graphify_*` trên code nguồn; bản đồ này vẫn cần cho phần nằm trong file HTML build.
