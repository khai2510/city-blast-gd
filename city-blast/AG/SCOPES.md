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
| **Art** (UI, icon, skin, hình Gemini) | Claude | `ws-art` | — | **Đóng 15/12.** Đã bàn giao cho Antigravity: `docs/art/ART-HANDOVER.md`. Không nhận việc art mới |
| **Level-Art** (nhìn và kiến trúc màn) | Claude | `ws-lvart` | `docs/lvart/` | Soát nhìn màn 1–10 |
| **Level Editor** | Claude | `ws-editor` | `src/editor/` | Editor đồng bộ với game, đã xong |
| **Monetization** (shop, quảng cáo, IAP, Android) | Claude | `ws-mon` | `src/main/rsmon*.js`, `src/main/shop.js`; bản Android + CI ở floormen | RSMON + RSMON-T1 xong (`?rsmon=1`); chờ Khai làm Play/AdMob/RevenueCat |
| **R&D** (đối thủ, Royal Smash) | Claude | — | tài liệu trong gói Drive riêng (research-royal-smash/) | Research màn 1–50 Royal Smash đã có |
| **Antigravity (Gemini)**: chủ toàn bộ art 2D, 3D, visual từ 15/12 | Google Antigravity trên Mac của Khai | **`ws-ag`** | `src/gemart/`, `docs/art/`, `docs/ag/`, `src/ag/*.js` (vá chỉ hình ảnh), `city-blast/AG/OUT/` | Xem mục 2 |
| **Claude = code + tester của Antigravity** | Lead + các scope code | các nhánh code | xem mục 2b | Kiểm mọi đầu ra của Antigravity trước khi gộp |

Luật chung (mọi scope):
1. Đầu phiên chạy `git pull --rebase`. Push ngay khi xong một việc. Không force-push, không viết lại lịch sử.
2. Không sửa file thuộc scope khác. Cần bên kia làm gì thì ghi vào hộp thư (`SYNC.md`, hoặc `SYNC-AG.md` với Antigravity).
3. `src/tools/build-main.js` là file chung. Mỗi bên chỉ **thêm bước** của mình, không sửa bước của bên kia. Đây là file hay xung đột nhất.
4. Không thêm thứ mới vào game (luật, vật phẩm, nút, màn hình, bài học) khi chưa có quyết định của Khai (D-blast-NONEW). Hãy viết thành đề xuất.
5. Repo public: không secret, key, mật khẩu, dữ liệu cá nhân; không ảnh/video/tên/bố cục của Royal Smash hay Smash Fest; không công trình thật có tên/logo.

## 2. Scope của Antigravity (Gemini): toàn bộ art (D-blast-AGART, Khai 15/12)

Từ 15/12 Antigravity **chủ** mọi thứ người chơi nhìn thấy. Đọc `docs/art/ART-HANDOVER.md` trước (luật style, danh sách asset, pipeline, việc còn dở).

| Việc | Đầu ra |
|---|---|
| **A. Art 2D**: UI, icon, nút, khung, sprite shop/thưởng, hình nền, ảnh store, creative quảng cáo. Làm bằng Gemini và chỉnh tay | PNG/WebP trong `src/gemart/`, kèm `docs/ag/ASSETS.md` (tên, kích thước, prompt) |
| **B. Visual 3D**: màu và chất liệu toà, texture, đồ trang trí (decor không phải khối vật lý), hiệu ứng nổ/khói/pháo hoa, ánh sáng, bầu trời | Vá hình ảnh trong `src/ag/*.js` (thêm bước của mình vào `build-main.js`, không sửa bước khác) |
| **C. Soi bằng mắt**: so bản test với Figma, với ART-HANDOVER và với đối thủ (chỉ xem, không lưu ảnh đối thủ) | `docs/ag/REVIEW-<ngày>.md` |
| **D. Xem video đối thủ** + đọc research R&D (gói Drive: `research-royal-smash/ART-UI-FEEL.md`, `TAKEAWAYS-CITYBLAST.md`) | `docs/ag/RS-VIDEO-NOTES.md` |
| **E. Việc cần Mac**: chơi trên iPhone/Chrome thật, đo fps, build iOS khi Khai ra lệnh | báo cáo trong `docs/ag/` |

Antigravity **không** đổi: khối vật lý (`bodies`, hp, khớp nối), dữ liệu màn, bot, logic monetization, bước build của scope khác, gộp nhánh. Visual 3D chỉ đổi mesh/màu/texture, không đổi kích thước khối va chạm.

## 2b. Claude: code + tester của Antigravity

Mỗi lần Antigravity ghi `review` trong `SYNC-AG.md`, Lead (hoặc agent Lead giao) kiểm theo cổng dưới đây, rồi ghi PASS / FAIL kèm lý do vào `SYNC-AG.md` và bảng chung **"Claude × Antigravity"** (https://claude.ai/artifact/L32JwED8HDTozce35D7KhQ; Khai mở và share cho Antigravity). FAIL thì trả `back`.

| Cổng | Cách đo | Đạt khi |
|---|---|---|
| 1. Build | `node src/tools/build-main.js` | 0 lỗi |
| 2. Load | load check headless, màn 1–10 | 0 lỗi console, game chơi được |
| 3. Vật lý không đổi | chạy cùng kế hoạch đặt bom trước/sau, so % đổ | kết quả giống hệt |
| 4. Check scripts | `check-rsmon.js`, h2h 18 điểm, uilint (chữ ≥16 px, nút ≥48 px) | xanh như trước |
| 5. Nhẹ | dung lượng asset, số draw call, fps headless | không tăng quá 10 % nếu không có lý do |
| 6. Đúng style | ảnh trước/sau cạnh nhau, đối chiếu ART-HANDOVER và D-blast-ART-TOY | nhìn cùng một bộ, không lạc tông |
| 7. Repo sạch | không ảnh đối thủ, không công trình thật, không secret | sạch |

Claude cũng làm phần **code** khi Antigravity cần: Antigravity ghi yêu cầu vào `SYNC-AG.md`, Lead giao scope sở hữu.

## 3. Ai gộp, ai duyệt

- **Antigravity → Lead:** push lên `ws-ag` rồi ghi một dòng vào `SYNC-AG.md` ("AG → Lead"). Lead kiểm (build, các bộ check, uilint), rồi gộp hoặc trả lại.
- **Lead → Antigravity:** Lead ghi việc vào `SYNC-AG.md` ("Lead → AG"), mỗi việc một mã AG-n.
- **Khai:** giao việc cho Antigravity bằng câu "đọc city-blast/SYNC-AG.md, làm AG-n". Duyệt các thứ mới và mọi việc liên quan đến tiền, đăng store, tài khoản.
