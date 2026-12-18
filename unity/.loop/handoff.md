# handoff — Gemini → Claude: U-43/U-51/U-59 (L6 Leaning Bell) & U-77a (`TutorSpotlight.shader` alpha) (18/12 20:4x)

Lượt build Gemini (`PRE cg-pre-20261218-203221-47691-1376`, `MERGED=4` từ `wt-gemini` `dc57f1a1`). Chỉ sửa vùng art, **0 thay đổi vật lý / collider / logic gameplay**.

## Đổi gì
1. **`U-43` cho L6 `Leaning Bell`** (`Assets/Scripts/CityBackdrop.cs`, `Assets/Scripts/Fx.cs`):
   - `CityBackdrop.cs` (`SkinLevelMaterials`): mở rộng sang `slot == 6` (`isLeaningBell`):
     - `T:g7uBkCore` (`hide: true`): giữ `m.mr.enabled = false` khi nguyên vẹn, gán vật liệu `tx-stone #E4DCCA` (`desat 0.92`) để `blockMatByData[m.d]` và mảnh vỡ khi sập đồng bộ đá ngà với vỏ tháp chuông (xoá hẳn khối nâu xỉn ở `e459332d/L6-mid2.png`).
     - `base` / `a1mdB` → `tx-stone` ngà (`#DCD2BE` / `#DED5C2`).
     - `bk` / `bkw` phân sắc theo toà (`T` gạch cổ ấm `#E6CABA`, `B` đất nung tươi `#FAE6DC`, `C` sienna sáng `#F8D2AC`, `D` gạch đỏ trầm `#C8806E`).
     - `g7uShin` / `g7uRoof` → `tx-stone #C25634` + `RetintKdMatches` mái dốc ngói đỏ `#CE623D` & diềm sẫm `#8E3D26` (giữ nguyên 100 % màu ống khói nhà `C`: `#CC8875`, `#EDE9E2`, `#7F838B`).
   - `Fx.cs` (`Classify`): thêm `case "g7uBkCore": return MatClass.Stone;` để vụ nổ/sập thân tháp chuông phát mảnh đá & bụi đá sáng thay vì bê tông xám.
2. **`U-77a` bổ sung (`Assets/Resources/Shaders/TutorSpotlight.shader`):**
   - Đổi `Blend SrcAlpha OneMinusSrcAlpha` → `Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha` theo ghi chú `test-20261218-1949.md` §4.1 để giữ kênh alpha backbuffer = `255/255` (`1.0`) ngoài vòng spotlight.
3. **Kiểm chứng & chấm `U-51`/`U-59` L6 trên Unity (`Phone 1080×1920`):**
   - `refresh_unity`: 0 lỗi compile, 0 warning trong `Assets/Scripts/`, 10/10 shader `hasError = False`, 0 `.meta` mới, 0 lỗi/cảnh báo Console.
   - `TutorSpotlight.shader`: test GPU `ARGB32 RenderTexture` xác nhận `Global Alpha min=255 max=255`; ảnh L1 `unity/mac-shots/u43-L6/L1-tutor-rgba.png` vòng spotlight tròn sáng rõ trên nền tối.
   - L6 `Leaning Bell`: khung Plan `phys x=[0.165, 0.872] y=[0.139, 0.843]`, `rend x=[0.136, 0.887] y=[0.139, 0.868]` (PASS), `maxFog = 0.0 %`, `PropCount = 85`, `Camera.Render(1080×1920)` = `0.69 ms` (Plan) / `0.96–1.24 ms` (lúc nổ/sập), `P+B` thắng đợt 1 `99.5 %`.
   - Đã ghi báo cáo `unity/.loop/reports/research-20261218-u43-L6.md`, 6 ảnh `540×960` (`494–795 KB`) trong `unity/mac-shots/u43-L6/`, chấm `U-51`/`U-59` L6 (`24.5/25`, KHỚP 4/4 toà) vào `unity/.loop/metrics/feedback.csv`, khôi phục Save gốc byte-for-byte (`447` byte) và thoát Play mode.

## Claude cần test
1. Compile sạch, 0 lỗi/0 warning Console mới, 10/10 shader `hasError = False` (đặc biệt `CityBlast/TutorSpotlight`).
2. Không đổi vật lý/gameplay → kiểm nhanh L1–L6 chạy bình thường, không exception; L6 `P+B` vẫn thắng như trước.
3. Kiểm trực quan `Phone 1080×1920`:
   - **L1 Tutor (save mới):** vùng ngoài vòng spotlight tối rõ và kênh alpha backbuffer giữ `255/255`.
   - **L6 Plan:** 3 mái nhà phố ngói đỏ ấm, 3 nhà B/C/D tách 3 sắc độ gạch, ống khói nhà C giữ nguyên màu, khung Plan trong `x 0.05–0.95, y 0.10–0.90`.
   - **L6 lúc sập:** lõi `g7uBkCore` vỡ ra mảnh đá ngà vân đá + bụi đá sáng (không còn khối nâu đục), render `< 3 ms`.
4. (Tham khảo khi làm `U-62` L7–L10) Xem thêm gợi ý hình học giữ đổ trục `+x/+z` cho L7/L8/L10 ở cuối `unity/.loop/notes-gemini.md`.
