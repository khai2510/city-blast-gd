# City Blast! — ai làm phần nào (scope), 15/12/2026

Repo game duy nhất: `khai2510/city-blast-gd` (public).
- Repo `floormen` (riêng của Khai) chỉ giữ việc điều phối. Tài liệu riêng agent cần (quyết định, research, spec) nằm trong gói Drive "City Blast – AG shared (private)" (xem `README.md`).
- Chủ dự án: **Khai**. Khai quyết định làm cái gì.
- **Lead** (Claude, phiên cloud) viết việc, chia việc, gộp nhánh, kiểm tra và giữ quyết định.
- Mỗi scope có một nhánh riêng. Chỉ Lead gộp vào `next` / `main`.

## 1. Bảng scope

| Scope | Ai làm | Nhánh | Được sửa | Đang làm / trạng thái |
|---|---|---|---|---|
| **Lead** | Claude (cloud) | `next`, gộp vào `main` khi Khai duyệt | `docs/`, `city-blast/AG/`, `SYNC*.md`, merge commit | Điều phối; giữ `DECISIONS.md`, `SCOPES.md`; dựng link test |
| **Level** (màn 37–58, công cụ chung, màn khó mới AG01/AG02) | Claude | `ws-level` | `city-blast/levels-gd/`, `src/main/wslv-*.js`, `src/g7hard/` | AG02 "Oval Arena" vòng 3; RULES.md là luật màn |
| **Làn A / B / C** (màn 1–12 / 13–24 / 25–36) | Claude, 3 phiên | `ws-lv-a`, `ws-lv-b`, `ws-lv-c` | `src/main/wslv-lane-<x>.js` | Tạm dừng từ 12/12 (đã chỉnh 1–10) |
| **Màn khó trên Mac** (H1–H7, E16–E18…) | Claude trên Mac của Khai | `main` (theo `OWNERS.md` 20/11) | `city-blast/levels-gd/H*`, `E*`, `pipeline7/`, `release/` | Đang chạy: H7 Split Ring, gói dễ 4 |
| **Feel** (camera, cảm giác nổ, âm thanh, rung) | Claude | `ws-feel` | `src/main/fx*.js`, `check-fix*.js` | FIX-1290 (giới hạn zoom-out) đã lên `next` |
| **Art** (UI, icon, skin, hình Gemini) | Claude | `ws-art` (`ws-art2` là nhánh cũ) | `src/gemart/`, `docs/art-*` | Skin RSMON + playful v6; chờ 17 hình Gemini |
| **Level-Art** (nhìn và kiến trúc màn) | Claude | `ws-lvart` | `docs/lvart/` | Soát nhìn màn 1–10 |
| **Level Editor** | Claude | `ws-editor` | `src/editor/` | Editor đồng bộ với game, đã xong |
| **Monetization** (shop, quảng cáo, IAP, Android) | Claude | `ws-mon` | `src/main/rsmon*.js`, `src/main/shop.js`; bản Android + CI ở floormen | RSMON + RSMON-T1 xong (`?rsmon=1`); chờ Khai làm Play/AdMob/RevenueCat |
| **R&D** (đối thủ, Royal Smash) | Claude | — | tài liệu trong gói Drive riêng (research-royal-smash/) | Research màn 1–50 Royal Smash đã có |
| **Antigravity (Gemini)** | Google Antigravity trên Mac của Khai | **`ws-ag`** | `src/gemart/assets-ag/`, `docs/ag/`, `city-blast/AG/OUT/` | Mới vào. Xem mục 2 |

Luật chung (mọi scope):
1. Đầu phiên chạy `git pull --rebase`. Push ngay khi xong một việc. Không force-push, không viết lại lịch sử.
2. Không sửa file thuộc scope khác. Cần bên kia làm gì thì ghi vào hộp thư (`SYNC.md`, hoặc `SYNC-AG.md` với Antigravity).
3. `src/tools/build-main.js` là file chung. Mỗi bên chỉ **thêm bước** của mình, không sửa bước của bên kia. Đây là file hay xung đột nhất.
4. Không thêm thứ mới vào game (luật, vật phẩm, nút, màn hình, bài học) khi chưa có quyết định của Khai (D-blast-NONEW). Hãy viết thành đề xuất.
5. Repo public: không secret, key, mật khẩu, dữ liệu cá nhân; không ảnh/video/tên/bố cục của Royal Smash hay Smash Fest; không công trình thật có tên/logo.

## 2. Scope của Antigravity (Gemini): làm phần nó mạnh nhất

| Việc | Vì sao giao Antigravity | Đầu ra |
|---|---|---|
| **A. Vẽ hình bằng Gemini**: 17 hình v6 (M-CHEST, M-CRATE, M-RESCUE, M-RALLY, M-COINPILE, S-COIN1..5, S-BUNDLE-L, S-NOADS, S-STARTER, T-LOT, T-GRASS, T-BRICK, T-SKY), sau đó icon, ảnh store, creative quảng cáo | Gemini tạo hình trực tiếp; Art (Claude) đang phải chờ hình này | PNG/WebP nền trong suốt trong `src/gemart/assets-ag/`, kèm `docs/ag/ASSETS.md` (tên, kích thước, prompt đã dùng) |
| **B. Soi bằng mắt**: chụp màn hình bản test, so với Figma và với ảnh đối thủ (chỉ xem, không lưu ảnh đối thủ vào repo), liệt kê chỗ lệch | Gemini đọc ảnh/video tốt | `docs/ag/REVIEW-<ngày>.md`, ảnh chụp game của mình |
| **C. Xem video đối thủ**: xem gameplay Royal Smash màn 1–50, bổ sung vào research (vị trí quảng cáo, nhịp khó, cách dạy) | Gemini đọc video dài | Ghi bằng chữ vào `docs/ag/RS-VIDEO-NOTES.md` (không chép ảnh/video) |
| **D. Việc cần máy thật (Mac)**: build iOS/TestFlight theo `native/IOS-TESTFLIGHT.md` trong gói Drive riêng, chạy máy ảo Android, chơi thử trên Chrome/iPhone thật, đo fps | Antigravity chạy trên Mac; Claude cloud không có Xcode, máy ảo hay điện thoại | Báo cáo + log trong `docs/ag/`. Upload/nộp chỉ khi Khai ra lệnh |

Antigravity **không** làm (để Claude giữ, tránh trùng):
- vật lý, dựng màn, bot đo độ khó, luật màn;
- logic monetization;
- `build-main.js`;
- gộp nhánh.

Nếu cần đổi code: ghi yêu cầu vào `SYNC-AG.md`, Lead giao cho scope sở hữu.

## 3. Ai gộp, ai duyệt

- **Antigravity → Lead:** push lên `ws-ag` rồi ghi một dòng vào `SYNC-AG.md` ("AG → Lead"). Lead kiểm (build, các bộ check, uilint), rồi gộp hoặc trả lại.
- **Lead → Antigravity:** Lead ghi việc vào `SYNC-AG.md` ("Lead → AG"), mỗi việc một mã AG-n.
- **Khai:** giao việc cho Antigravity bằng câu "đọc city-blast/SYNC-AG.md, làm AG-n". Duyệt các thứ mới và mọi việc liên quan đến tiền, đăng store, tài khoản.
