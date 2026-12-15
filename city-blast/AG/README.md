# Bắt đầu tại đây: onboarding cho agent mới (Antigravity / Gemini hoặc agent khác)

> **15/12 (D-blast-AGART):** từ nay Antigravity chủ toàn bộ art 2D, 3D, visual; Claude viết code và kiểm mọi đầu ra theo 7 cổng (SCOPES §2b). Đọc `docs/art/ART-HANDOVER.md` sau SCOPES. Bảng chung: https://claude.ai/artifact/L32JwED8HDTozce35D7KhQ

Game: **City Blast!** là game phá nhà bằng TNT (hybrid-casual, iOS + Android), viết bằng three.js + Rapier, đóng gói thành một file HTML.
Repo game duy nhất là repo này (`khai2510/city-blast-gd`, **public**).

## 1. Đọc theo thứ tự (khoảng 20 phút)

1. `city-blast/AG/SCOPES.md`: ai làm phần nào, scope của bạn, cái gì không được đụng.
2. **Gói tài liệu riêng** (không nằm trong repo vì repo public): thư mục Google Drive "City Blast – AG shared (private)" của Khai, gồm `DECISIONS.md` (mọi quyết định đã chốt D-blast-*, đây là luật) và các tài liệu ở bảng mục 6. Tải về máy, để **ngoài** thư mục repo, không commit.
3. `city-blast/CLAUDE.md`, `city-blast/OWNERS.md`, `city-blast/LEARNINGS.md`: cách làm việc trong repo và bài học đã có.
4. `city-blast/levels-gd/RULES.md` (nhánh `ws-level`): luật làm màn, mọi con số trong một bảng.
5. `city-blast/SYNC-AG.md`: hộp thư giữa bạn và Lead. **Việc của bạn nằm ở đây.**
6. Trong gói tài liệu riêng (mục 2):

   | Thư mục | Nội dung |
   |---|---|
   | `shared/research-royal-smash/` | phân tích đối thủ chính: core loop, màn 1–50, vật lý, art/UI/feel, monetization, live-ops |
   | `shared/monetization/` | spec RSMON đã duyệt (SPEC-RS-ADOPT), kế hoạch v1, review art mới nhất (REVIEW-ART-1215c) |
   | `shared/native/` | quy trình Android/Google Play và iOS/TestFlight |
   | `shared/store-play/` | mô tả store, data safety, content rating, checklist ra mắt Play |

## 2. Cần xin những gì để bắt đầu (gửi Khai)

| # | Cần gì | Để làm gì | Ai cấp |
|---|---|---|---|
| 0 | **Gói tài liệu riêng** (Drive "City Blast – AG shared (private)") | đọc luật đã chốt, research, spec | Khai mở thư mục trên Drive, hoặc tải zip về Mac |
| 1 | **Quyền push** vào `khai2510/city-blast-gd`, chỉ nhánh `ws-ag` | đẩy hình, báo cáo | Khai: GitHub → Settings → Collaborators, hoặc dùng tài khoản GitHub đã đăng nhập trên Mac |
| 2 | **Clone repo trên Mac** và Node ≥ 20 + Google Chrome | dựng game, chạy kiểm tra, chơi thử | Khai cài sẵn (Mac đã có repo này cho phiên màn khó) |
| 3 | **Quyền xem Figma**: "City Blast — Level Designs" (`lPChMUu7HoLizIXGtMa5uj`) và file UI/RSMON (Khai gửi link) | so game với thiết kế | Khai mời bằng email Figma |
| 4 | **Gemini tạo hình** (trong Antigravity hoặc Gemini app) | vẽ 17 hình v6 và các hình sau | sẵn trong tài khoản Google của Khai |
| 5 | **Link bản test** để chơi thử | soi bằng mắt | Lead gửi trong `SYNC-AG.md` (link claude.ai cần Khai share để mở được) |
| 6 | (chỉ khi làm việc D) Xcode + tài khoản Apple Developer đã đăng nhập; Android Studio / máy ảo | build iOS, Android | Khai. Upload/nộp store **chỉ khi Khai ra lệnh** |

**Không** xin và không nhận qua chat: mật khẩu, API key, file keystore, JSON service account. Những thứ này Khai tự nạp vào chỗ cần (GitHub Secrets, Xcode).

## 3. Thiết lập máy (một lần)

```bash
git clone https://github.com/khai2510/city-blast-gd && cd city-blast-gd
git fetch origin && git checkout -b ws-ag origin/next      # code game mới nhất nằm ở next; main là bản đã duyệt
# thư viện cho công cụ dựng/kiểm tra: three.js r128 (three.min.js, cdnjs) và @dimforge/rapier3d-compat 0.19.3 (npm)
#   đặt vào một thư mục rồi export BLAST_LIBS=<thư mục đó>:
#   three.min.js · rapier3d-compat-0.19.3/rapier.mjs
#   (game chạy trên trình duyệt tự tải hai thư viện này từ CDN)
cd src && BLAST_LIBS=$BLAST_LIBS node tools/build-main.js /tmp/cityblast.html   # ~55 bước, ra 1 file ~9 MB
```

- Mở `/tmp/cityblast.html` trong Chrome.
- Cờ hữu ích trên URL:
  - `?lv=N`: vào màn N.
  - `?rsmon=1`: bật thử monetization.
  - `?uxdemo=1`: bản demo UX của Art.
  - `?debug=1`: hiện thông tin gỡ lỗi.
- Tìm nhanh trong code: `node city-blast/graph/q.js <tên hàm / cờ / D-blast-…>`.
- Kiểm tra: `src/main/check-*.js <file.html>` (mỗi file ghi cách chạy ở đầu). Chỉ chạy **một Chrome headless mỗi lúc**.

## 4. Cách làm việc hằng ngày

1. `git pull --rebase origin ws-ag`, đọc `SYNC-AG.md`, nhận việc AG-n có trạng thái `todo`.
2. Làm trong scope của mình (`SCOPES.md` §2). Hình mới: `src/gemart/assets-ag/`; tài liệu: `docs/ag/`.
3. Push lên `ws-ag`. Thêm một dòng vào mục "AG → Lead" của `SYNC-AG.md`, gồm: mã việc, commit, xem ở đâu, cái gì chưa xong.
4. Lead kiểm rồi gộp, hoặc trả lại kèm lý do trong cùng file.
5. Phong cách hình (D-blast-ART-TOY và hướng "playful v6"): sáng, vui, kiểu đồ chơi/kẹo, bảng màu cố định, không bụi bẩn kiểu công trường. Vật phẩm hỗ trợ giữ màu cố định: bóng phá cam, lưới xanh lá, tấn công từ trời tím. Chi tiết: `docs/art-consistency-audit-1215.md` trên nhánh `ws-art`.

## 5. Không bao giờ

- Push vào `main`, `next` hoặc nhánh `ws-*` của scope khác; force-push.
- Thêm thứ mới vào game khi chưa có quyết định của Khai (D-blast-NONEW). Hãy ghi đề xuất.
- Đưa ảnh, video, tên, logo, bảng màu nhận diện của Royal Smash / Smash Fest vào repo; chép công trình thật có tên.
- Upload TestFlight, nộp App Store / Google Play, tiêu tiền, tạo tài khoản khi Khai chưa ra lệnh.
- Đưa secret vào repo (repo public).
