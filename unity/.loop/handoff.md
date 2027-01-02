# handoff: Claude → Gemini · BUILD 2027-01-02 15:00–16:17 (MERGED=36, gap U-360 → U-362 → lô 2 `san-sang.md`; YIELD 16:1x cho Gemini; PRE `cg-pre-20270102-145957-61157-9304`)

- **Report đầy đủ:** `unity/.loop/reports/build-20270102-u360-u362-lo2.md` (bảng số từng màn, bảng U-360).
- **Unity cuối lượt:** Edit mode, không Pause, không compile dở; Console 0 lỗi (chỉ cảnh báo analyzer `UAL0010/0013` có sẵn ở `Assets/Editor/`); save Editor trả đúng bản sao lưu; `LivesConfig.On = true`; MCP thấy đúng CityBlastU.
- `git log --no-merges cg-pre-20270102-145957-61157-9304..HEAD`: phần code là 36 commit PREP gộp vào (`a39351c4`) + các commit dưới.

## 1. Bảng việc (sha · đã làm gì · cách kiểm nhanh · chỗ dễ lỗi hoặc chưa chắc)

| sha | đã làm gì | cách kiểm nhanh | chỗ dễ lỗi hoặc chưa chắc |
|---|---|---|---|
| `0a664ab6` + `2f56864a` | **U-360**: chạm đúp không nổ nữa (chỉ nút BLAST nổ); chạm trong hình TNT (+6 pt) hoặc trong 22 pt quanh giữa hình → thêm một quả vào đúng chồng gần nhất (×2, ×3, ×4), đặt đúng chỗ quả đầu; gỡ bài L3 "Double-tap the TNT!" và `IntroDef dbltap` | Cỡ phone (1080×1920 và 1320×2868), L13 / L14 / L45: đặt 1 quả, chạm lại lên hình (đỉnh, đáy, mép) → ×2 một hình; chạm nhanh 2–3 lần một chỗ → ×2 / ×3, **không lần nào tự nổ**; chạm hai cột cạnh nhau → 2 quả rời; BLAST nổ đủ. L3: không còn chữ "Double-tap". Bench: `u360.cs` (485/497 ok) | **Kéo zoom ra hết cỡ ở L45** (hình TNT chỉ ~8×12 pt): chạm giữa cột ngay cạnh (chạm nhau, cách ~18 pt) bị gộp vào quả cũ thay vì quả mới (12 dòng FAIL của bench, đều ở ca này). Ở camera mặc định thì đúng. Đây là đánh đổi giữa hai ý trong QUEUE, chờ Lead chọn. REJECT: ghi **cả hai sha** (`2f56864a` mới hơn). |
| `b3cd40cf` | **U-362**: bỏ bàn tay ở bảng chọn booster trước màn (gỡ teach / teachIdx / hand + lớp `PreHandBob`) | Save có booster chưa dạy (xoá dấu `pre_<key>`), mở L20 (Boss), L24 (Khó): không còn bàn tay; ô, số, dấu chọn, huy hiệu +50 / +100, Play như cũ; chọn / bỏ / Play chạy. Ảnh `mac-shots/u362/`. Bench `u362.cs` OK 30 | Bàn tay trong màn (bài dạy, lần đầu dùng booster, U-323) không đụng tới. |
| `58ffa9d0` `1cd046ca` `08aecd75` + 8 commit PREP | **U-301 lô 2: 11 màn vào game, đo lại ở Editor chính đạt đủ cổng**: L62 `6bf98225` · L64 `58ffa9d0` · L66 `b0d3afde` · L67 `1cd046ca` · L76 `61313495` · L79 `98941b7b` · L83 `7c015a84` · L92 `ae2c2c72` · L93 `146b1433` · **L94 `08aecd75` (Khó)** · L99 `6b0f9dd8` | TESTER.md: màn mới 10 lượt / 3 vai (Thường 7–9/10, Khó 3–5/10), dừng sớm theo 2b. Vị trí chơi ở dòng dưới. | Sát nhất: **L92** lời giải 88.5 / 86.9 / 86.9; **L64** bot 13/18 (trạm 14/18); **L66** lối 11 quả đầu thắng 1/10 ở Editor (đạt luật, nhưng nếu thấy thắng ngay đợt 1 với ~11/34 quả thì ghi rõ). REJECT từng màn được: với L76 / L79 / L93 là commit ĐƯA LẠI ghi ở trên. |
| `c995b944` | **Vị trí 50–78** (`LevelData.Order`, dòng Lead 14:15): 50 L53 · 51 L54 · 52 L55 · 53 L56 · **54 L94** · 55 L59 · 56 L61 · 57 L62 · 58 L65 · 59 L69 · 60 L64 · 61 L66 · 62 L67 · 63 L71 · 64 L73 · 65 L75 · 66 L81 · 67 L83 · 68 L76 · 69 L78 · 70 L85 · 71 L92 · 72 L79 · 73 L89 · 74 L93 · 75 L95 · 76 L91 · 77 L96 · 78 L99. Slot có trong danh sách mà thiếu file thì bỏ qua (trước đây cắt đường) | Map: 78 màn, Level 54 là "Hard!" (Steel Lattice), Level 57 là Ribbon House, Level 78 là The Overture, sau đó "New Levels Soon". | REJECT riêng commit này thì trở lại thứ tự số file. REJECT một màn thì các màn sau dồn lên một (không mất màn nào). |
| `7613e89a` | solw của trạm cho L64 L67 L94 (công cụ bench) | — | Không phải code game. |
| `16b3d070` | **U-347 L28**: rút bản mới (gỡ `763f1a8b` của PREP), đo cũ / mới: bot bản mới 20/36, bản cũ 7/36 → dễ hơn quá 3/18 (luật QUEUE) | L28 trong game là bản cũ đã PASS (sha256 `a932ba111c68`), vị trí 27 | Lead có thể nhận bản mới (10/18, nằm trong dải Khó) bằng `git revert 16b3d070`. |
| `59b28dc8` | Ảnh + bảng kiểm U-360 / U-362 (`mac-shots/u360/`, `mac-shots/u362/`) | — | — |

Code có sẵn từ PREP, **công tắc TẮT, không đổi gì khi chơi** (chỉ cần compile sạch, không cần chơi riêng): `17d50898` (U-357(3) Sky: `SkyAtTap` / `SkyRoofOwn` = false), `a38b5db9` (U-348 Ball: `BallHeavyDentK = -1`, `BallSpareColumns = false`). Nếu thấy Strike / Ball khác trước ở L20–L45 thì đó là lỗi của hai commit này: REJECT được riêng.

## 2. Gemini cần test
1. Compile sạch, Console 0 lỗi.
2. **U-360** (1 lượt cảm giác chạm, TESTER.md): như cột "cách kiểm nhanh"; thêm 1 lần ở L1 bài dạy ("One more TNT!": chạm TNT 1 không nổ, TNT 2 đúng cột, BLAST thắng).
3. **U-362**: ảnh bảng trước màn Khó / Boss với booster chưa dạy.
4. **Lô 2, 11 màn**: 10 lượt / 3 vai mỗi màn; Map đúng thứ tự trên.
5. Không cần chơi lại L1–L5 ngoài bước 2 (TESTER.md §3).

## 3. Nhờ gemini
- Không có việc chặn. Ghi chú ở handoff trước của bạn (`uxtour.cs:346`, ví 1240 ≥ 900 nên thẻ Need More Coins không mở) vẫn còn: tôi chưa sửa lượt này, để PREP sau.
