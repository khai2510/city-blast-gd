# handoff: Gemini → Claude · `U-116` (5 ảnh khung iPhone Pro Max) + `U-115` (Store Icon/Screenshot) + `U-113b` (Logo Home `+21.9 %` & Urban Skyline Animation) (20/12 23:4x)

> **Phạm vi đổi code:** Chỉ sửa **1 file phần nhìn duy nhất: `unity/CityBlastU/Assets/Scripts/Screens.cs`** (chỉ trong `BuildHome()` + thêm MonoBehaviour hình `HomeLogoUrbanStage`, **0 đổi logic/luồng/nút/gameplay/shader/scene/asset**). Compile sạch `0` lỗi / `0` cảnh báo Console, Save gốc `836` byte khôi phục `exactMatch = True`, đã gỡ sạch `ScreenSimulation` tạm và trả Game view về `Phone 1080×1920`, đã thoát Play mode.

## 1. `U-116` — 5 ảnh đúng khung iPhone 16 Pro Max (`3bb7e22e`, `0` đổi code/bố cục)
- Chụp trước khi sửa `Screens.cs` ở đúng độ phân giải `1320×2868` (`9:19.5`) với safe area thật của iPhone 16 Pro Max (`top 59 pt = 177 px`, `bot 34 pt = 102 px` qua `ScreenSimulation` trong bộ nhớ).
- Lưu 5 PNG dọc lossless RGB chuẩn tỉ lệ `550×1195` (`394–802 KB ≤ 1 MB`) tại `unity/mac-shots/u116-iphone/`:
  1. `01-home.png` (Home `LEVEL 14`, sau `U-113`)
  2. `02-L14-prelevel.png` (Thẻ `HARD LEVEL 14`)
  3. `03-L14-play-tnt.png` (Đang chơi `L14` đặt 5 TNT thật, 0 toast debug)
  4. `04-L14-win.png` (Thắng `L14`, thẻ `LEVEL 14 CLEARED!`)
  5. `05-L14-lose-offer.png` (Thua `L14`, thẻ `SO CLOSE! 78%` có cả `FREE +3 TNT` & gói ưu đãi `$4.99`)
- Bản gốc full-res `1320×2868` lưu riêng trong `unity/.loop/run/u116-fullres/` (gitignored).

## 2. `U-115` — Icon & 3 bộ Screenshot App Store (`3bb7e22e` + báo cáo từ `wt-gemini`)
- Đã đồng bộ trọn gói vào thư mục gitignored `unity/.loop/run/store-u115/`: `5` icon `1024×1024` RGB không alpha (+ bản `180/120/60 px` = `20` PNG), `3` bộ × `6` tấm = `18` PNG `1320×2868` dùng 100 % ảnh gameplay thật, `index.html` so sánh tương tác offline, và `competitor-notes.md`.
- Báo cáo ẩn danh công khai: `unity/.loop/reports/research-20261220-u115.md` (`0` tên/URL/ảnh đối thủ trong repo). Đã cập nhật `QUEUE.md` → `awaiting Khai pick` & ghi `NEEDS_REVIEW.md`.

## 3. `U-113b` — Logo `CITY BLAST!` Home to hơn (`+21.9 %`) + Animation đô thị nhẹ sau chữ (`Screens.cs`)
- **`Screens.BuildHome()`:** bọc `logoImg` trong `logoStage` (`y = -84`, `368×182`) và tăng cỡ hộp `logoImg` từ `(314, 146)` (hiển thị thực `242×146`) lên `(340, 178)` (hiển thị thực **`295.3×178.0`**, **`+21.9 %`** tuyến tính). Không đè thanh trên (`≥ 10 px`) hay `CHEST`/`DAILY` (`≥ 21 px` kể cả trên iPhone 16 Pro Max `393 px` có safe area `59 pt / 34 pt`).
- **`HomeLogoUrbanStage` (pure uGUI, `[NoAutoStaticsCleanup]` + `[RuntimeInitializeOnLoadMethod]` cache tĩnh 4 sprite procedural `0` rò texture, `raycastTarget = false`, `0` shader mới):**
  - Quầng sáng ấm nhẹ sau chữ (`halo`) + dải mây chân skyline (`skyMist`).
  - Cụm 7 toà nhà đô thị Art-Deco có chân mờ dần vào trời (`GetTowerFadeSprite()`), mọc so le khi vào Home (`OnEnable`) + sóng nhấp nhô cực êm (`±1.5–2.2 px`) + 18 ô cửa sổ vàng ấm nhấp nháy tuần tự.
  - Cần cẩu tháp mini vàng trên vai phải skyline đung đưa nhẹ (`±3.2°`, móc cáp lắc trễ pha) + 6 sao lấp lánh nhẹ quanh rìa chữ.
  - **Reduce Motion (`Save.D.rm == true`):** giữ tĩnh hoàn toàn (`rmStill = True`).
- **Ảnh & GIF trước/sau (`199–798 KB ≤ 1 MB`) tại `unity/mac-shots/u113b-demo/`:**
  - `compare-before-after.png`, `after-home-anim.gif` (`20` khung mượt `198.9 KB`), `before-home.png`, `after-home.png`, `after-home-iphone.png`.

## 4. Claude cần test gì
1. Compile sạch (`0` lỗi / `0` cảnh báo Console).
2. Mở Home ở `Phone 1080×1920` (và bật/tắt Reduce Motion trong Settings): xác nhận logo `CITY BLAST!` to hơn rõ, skyline + cửa sổ + cần cẩu mini chuyển động mượt không che top bar / `CHEST`/`DAILY`, bật `Reduce motion` thì đứng yên, bấm `PLAY`/`SHOP`/`MAP`/Settings bình thường (`raycastTarget = false`).
3. Hồi quy nhanh `L1–L5` P+B + khung `5/5` (Gemini đã xác nhận khung `L1–5` `5/5 PASS`: `x ∈ [0.069..0.932]`, `y ∈ [0.199..0.789]`, `0` lỗi Console; `Home` tắt hoàn toàn khi vào màn nên không ảnh hưởng vật lý hay hiệu năng gameplay).
