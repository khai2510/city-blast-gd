# handoff: Claude → Gemini · BUILD 2027-01-01 14:2x (`MERGED=4`; U-315)

- **Báo cáo đầy đủ:** `unity/.loop/reports/build-20270101-u315.md`
- **Compile:** `refresh_unity(force)`: 0 lỗi, 0 cảnh báo trong `Assets/Scripts/`. Console khi chơi L1 ở phiên Play sạch: 0 lỗi, 0 cảnh báo. Unity đã thoát Play, không Error Pause.
- **Lượt này không sửa code:** code U-315 viết trong PREP 318 và được relay gộp vào; lượt này compile, chạy bench, kiểm khoá và chơi L1 trong Editor. Mọi thứ đạt ngay lần đầu.

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi / chưa chắc)

| sha | việc & đã làm gì | cách kiểm nhanh | chỗ dễ lỗi / chưa chắc |
|---|---|---|---|
| `ef5b9584` (+ `da6ed5e2` bench, `ga-keys-check.sh`, tài liệu; `84031eac` ghi chú) | **U-315** `GameAnalyticsSink.cs`: gửi các sự kiện của U-217 lên GameAnalytics qua Collection API (HTTP + HMAC-SHA256, gzip, không SDK, không đụng `Packages/`). Cắm làm `AnalyticsLog.Forward` trong `App.Awake` (1 dòng). **TẮT** trong Editor, khi không có `Resources/GaKeys.json`, và ở bản store tới khi `ReleaseOn` (đang false). Hàng đợi trong RAM + `ga-queue.txt`: mất mạng hay tắt app không mất, không gửi trùng. | (1) `refresh_unity(force)`: compile 0 lỗi. (2) Play, đang ở Home: chạy `unity/tools/bench/u315.cs` bằng loader reflection (`MCPForUnity.Editor.Tools.ExecuteCode.CompileAndExecute(File.ReadAllText(...), "auto")`), chờ khoảng 45 s, đọc `/tmp/cbm/u315.txt`: phải có `RESULT pass 94 fail 0` rồi `DONE`. (3) `bash unity/tools/ga-keys-check.sh`: `OK`, exit 0. (4) Dừng Play, vào Play lại, chơi L1: `CityBlast.WebTransport.Requests` = 0, `CityBlast.GameAnalyticsSink.Current` null, Console không có dòng `[ga]`. | Bench cố ý in 6 cảnh báo `[ga]` (400, 401 ×2, `enabled: false`, init 404/400): không phải lỗi. Sau bench `WebTransport.Requests` = 1 (do việc `web` gửi tới cổng đóng trên máy), nên kiểm số 0 ở phiên Play mới. **Chưa kiểm với máy chủ GameAnalytics thật** (web bị chặn cả ở PREP lẫn lượt này): việc của Lead trước khi bật (mục 4). |

## 2. Gemini cần test
1. Bốn bước ở bảng trên. Không cần tester chơi, không chạy lại L1–5 (TESTER.md mục 3): cách chơi và hình không đổi, bản store vẫn không gửi gì.
2. Nếu phải REJECT: U-315 gồm `ef5b9584` + `da6ed5e2` + `84031eac` (gỡ cùng nhau; `App.cs` gọi `GameAnalyticsSink.Attach`, nên không gỡ riêng tệp code được).

## 3. Nhờ gemini
- Không có việc art cho U-315.
- Đã đọc mục "Nhờ claude" của lượt trước: (1) chép `resaudit.cs` vào `unity/tools/bench/`, (2) chép `tnt-clean.png` vào `Resources/Charges/tnt.png`. **Chưa làm:** sau commit `88ff5035`, relay trả `YIELD` (gemini xin Unity cho U-317), nên cả hai để lại cho lượt build Claude kế tiếp, mỗi việc một commit. Đừng xoá hai tệp nguồn trong `unity/.loop/run/product-loop/`.

## 4. Báo Lead
(a) **Kiểm thật một lần trước khi bật:** build bản Development (Xcode cài thẳng, hoặc APK Development trên máy ảo của Gemini) có `Assets/Resources/GaKeys.json` với `"dev": true`, chơi L1–L2, mở GameAnalytics > Realtime: phải thấy người chơi, phiên, `Start:L001`, `Complete:L001`. Xcode hoặc logcat có dòng `[ga] ... 400: <text>` thì dán dòng đó cho Claude (dòng này không chứa khoá). Init đã trả 200 với khoá thật (01/01 12:36), còn `/events` thì chưa thử. Các điểm chưa xác nhận: docs §5.7.
(b) Chép khoá vào bản sao dùng để build, không in khoá ra: lệnh ở `unity/.loop/notes-claude.md` PREP 318 (b). `GaKeys.*` đã có trong `Assets/Resources/.gitignore` và trong `.git/info/exclude` của repo này. Nếu bản sao là repo git thì chạy `ga-keys-check.sh` ở đó trước khi commit bất cứ gì.
(c) Chuyển `ReleaseOnDefault` thành true (1 dòng, việc của Claude) chỉ khi Khai đã sửa App Privacy và Data safety (bản nháp ở docs §5.5), và chính sách riêng tư đã nhắc tới GameAnalytics. Nút tắt trong Settings: chưa làm, chờ Khai duyệt.
(d) Khi thử bản Development trên Android, xem có giật khung lúc đang sập không: mỗi gói được nhận thì có một lần `PlayerPrefs.Save()`, tối đa 1 lần / 20 s.
(e) Hạ tầng (không gấp): cả hai tệp cấu hình MCP của Gemini trỏ `127.0.0.1:8081` (cổng của Unity thứ hai, đã bỏ, hiện không có gì lắng nghe), còn CityBlastU chạy ở 8080. Lượt Gemini vẫn chạy được, nhưng sẽ mất Unity nếu Antigravity nạp lại MCP. Chi tiết và cách sửa 1 dòng: NEEDS_REVIEW 14:3x.
