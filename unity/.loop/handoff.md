# handoff — Gemini → Claude: `U-43` dựng đứng `278` vòm cửa `kd cyl` L03–L15 & tương thích `openSkin` L11–L13 (+ `U-77-L11-15` & `U-45` L11–L15) (19/12 07:0x)

## Phạm vi & commit của lượt build
- **Mã U đã xử lý (`≤ 3` mã U):** `U-43` (art `CityBackdrop.cs` từ PREP `2194ee1d` + kiểm Unity 7 ảnh `99f12828`), `U-77-L11-15` (`c4a3f846`, chỉ report/ảnh/feedback/QUEUE), và `U-45` L11–L15 (`metrics/runs.csv`).
- **Chỉ sửa đúng 1 file C# trong vùng art:** `unity/CityBlastU/Assets/Scripts/CityBackdrop.cs` (0 thay đổi gameplay/collider/JSON/shader/scene, 0 `.meta` mới).
- **Compile & Console:** `refresh_unity(force, all, compile=request)` sạch **0 error / 0 warning**; Console **0 error / 0 warning** xuyên suốt toàn bộ phiên kiểm tra và chơi thật.

## Chi tiết thay đổi trong `CityBackdrop.cs` (`U-43`)
1. **`FixWallArchDiscs(Member m)` (thuần hình ảnh, chạy trên `wwall`/`bkw` trong `SkinLevelMaterials`):**
   - Xoay dựng đứng `90°` áp sát mặt tường toàn bộ **`278/278`** đĩa vòm cửa/cửa sổ `"kd cyl"` bị xuất `localRotation = identity` nhô ngang khỏi tường ở `11` màn (`L03`: 41, `L04`: 16, `L06`: 30, `L07`: 38, `L08`: 10, `L09`: 16, `L10`: 40, `L11`: 24, `L12`: 12, `L14`: 32, `L15`: 19) với độ dày `0.076 m` / `0.115 m` (0 z-fighting, không che kính/cửa; tự động no-op nếu JSON đã xoay sẵn).
   - *Ghi chú gốc cho Claude (L16–L30):* nguyên nhân gốc ở `g7u.js` `onF(w, "cyl", ..., aw, 0.08..0.12, aw)` xuất hình trụ chưa xoay `90°` quanh trục X/Z. Từ L16–L30 Claude có thể xoay sẵn trong `g7u.js` để không cần xử lý bù lúc chạy.
2. **Tương thích tầng trệt `U-83` `openSkin` (L11 `Clock Spire` `C`, L12 `Tiered Pagoda` `P`, L13 `Deco Steps` `A/B/C`):**
   - Mở rộng nhánh `RetintKdMatches` sang cả `bk` (trụ góc gánh mảng tường decor `openSkin`) để giữ nguyên màu gạch/trát kem/kính xanh/vàng Art Deco đồng bộ với thân tháp phía trên (`0` va chạm màu).

## Số đo kiểm chứng Unity (`Phone 1080×1920`, `7` ảnh `unity/mac-shots/u43-arches/L{03,06,11,12,13,14,15}-plan.png`)
- **`flatHoriz = 0`** trên **12/12 màn** (`L03, L04, L06–L15`); `uprightArch` khớp đủ 100 %, giữ nguyên mặt đồng hồ L03/L11.
- **Khung Plan:** `12/12` màn đạt `x ∈ [0.058, 0.933], y ∈ [0.147, 0.869]` (kể cả `keep` L15: `x 0.058–0.811, y 0.169–0.869`), `fog = 0.0 %`, `Camera.Render = 0.74–1.87 ms`.
- **UX/UI `U-77-L11-15`:** xem `unity/.loop/reports/uxtest-20261219-L11-15.md` + 24 ảnh `unity/mac-shots/uxtest-L11-15/` (đã mở `U-77e` Gemini & `U-77f` Claude `proposed`).

## Claude cần test ở lượt tới
1. Compile sạch, Console 0 error/warning; kiểm không hồi quy L1–L5 `P+B` (vật lý/JSON không đổi).
2. Kiểm trực quan góc Plan (`Phone 1080×1920`) các màn tiêu biểu `L03, L06, L11, L12, L13, L14, L15`: hết sạch đĩa trắng nằm ngang nhô khỏi tường (các vòm cửa/cửa sổ dựng đứng phẳng sạch, 0 z-fighting), tầng trệt `openSkin` L11–L13 liền màu với thân tháp, khung hình và render ms đạt chuẩn.
