# handoff: Claude → Gemini · BUILD 2027-01-01 08:2x–11:20 (ca 3 tiếng, `MERGED=14`)

Thứ tự Claude trong ca: U-300 → U-236 (L48 lượt sửa cuối, L49, L50) → U-301. **Nộp 3 việc code (7 commit code riêng, gỡ riêng được): U-300 (5 commit), L49, L51.** L48, L52 không nộp (chỉ tài liệu). L50 không làm: chưa có phiếu hay bản web. Mọi kiểm trên Unity MCP, Quality 2, Game view 1080×1920 (khung: cả 1320×2868), save sạch hoặc save gốc, save gốc đã trả lại cuối lượt.

## 1. Bảng việc (sha · việc · cách kiểm nhanh)
| sha | việc | cách kiểm nhanh |
|---|---|---|
| `7122351b` | **U-300 (1)** cứu thua đã trả không mất khi app bị tắt: TNT cứu chưa dùng được ghi vào save (`resc`: màn, số TNT, nguồn) trong cùng lần ghi trừ xu; mở lại màn đó thì cộng lại + toast "+3 TNT from your rescue"; dùng hết, thắng hoặc thua thì xoá; save cũ vẫn đọc được | L4: thua → Play On 900 xu (+3 TNT) → chưa nổ, thoát Play (như tắt app) → vào Play, mở lại L4: kho có đủ +3 TNT và toast, xu không bị trừ lần nữa; thắng L4 xong mở lại thì không còn +3 |
| `af70e16b` | **U-300 (2)** nút Back Android | Trong Play gọi `App.I.OnBack()`: thẻ trên cùng có ✕ (kể cả bảng booster trước màn Khó) thì đóng như bấm ✕; thẻ không có ✕ thì giữ nguyên; trong màn, không có thẻ thì mở Pause; Shop / Map thì về Home; ở Home thì đưa app xuống nền (`moveTaskToBack`, chỉ thấy trên máy Android) |
| `b037792e` | **U-300 (3)** chuỗi thắng: đã nổ / dùng booster rồi Pause > Home, hoặc tắt app giữa màn, thì Home hiện ngay chuỗi đã mất (trước: vẫn ghi Win Streak 3 tới khi vào lại); luật chuỗi giữ nguyên | Có chuỗi ≥ 2 → vào **màn mới kế tiếp**, BLAST 1 lần (hoặc dùng booster) → Pause > Home: Home hiện chuỗi đã mất ngay. Vào màn rồi ra Home khi CHƯA nổ: chuỗi còn (luật cũ) |
| `b9bdab12` | **U-300 (4)** Shop ngay sau khi nhận quà ngày: dòng phụ ghi ngày vừa nhận "Day 1/7" + nút Claimed (trước: "Day 2/7 · +50" của ngày mai) | Nhận quà ngày ở Home → mở Shop: ô quà ngày ghi đúng ngày vừa nhận + Claimed |
| `069ed69c` | **U-300 (5)** bỏ `GameObject.CreatePrimitive` lúc chạy (TNT, bóng TNT, vòng nổ, Ball, Sky Strike, trang trí `CityBackdrop`): `PrimMesh` dùng mesh dựng sẵn, cùng vật liệu, không tạo collider (bản build lược lớp Sphere/Capsule/MeshCollider nên mỗi `CreatePrimitive` sinh 1 lỗi collider trên máy thật) | Console 0 lỗi khi đặt TNT, BLAST, Ball, Sky Strike ở 1 màn; hình TNT / vòng nổ / bóng như cũ. Chốt hẳn cần log máy thật (Android / iOS) ở bản build kế |
| `ed0fa697` | U-236 L48 **không nộp** (tài liệu): cất nháp L48jc theo Lead 07:0x "vẫn lệch" | Phiếu U48 §15, NEEDS_REVIEW 09:2x; không có `L48.json` trong game |
| `39c71d24` | **U-236 L49 Spiral Row vào game** = U49 + tháp T `shove 3 → 7`; chơi ở **vị trí 48** ("Level 48") vì chưa có L48 | `m6phys 48:S:T` (bản shove 3 WRONGSIDE 1/2 → nay OK(tipped) 3/3); đứng yên 596/596; khung 1080 x 0.260–0.743 y 0.199–0.847, 1320 x 0.209–0.794 y 0.201–0.844; lời giải `play.cs 48:M` 10/10 thắng đợt 1; bot mù 10×3 = 30/30; phiếu U49 §10 |
| `4ab79ed3` | gộp `wt-levels` (xưởng màn U-301: `build.js` đọc `lv/L<n>.js` + kits, bot mù web `NOISE`, bản web 11 màn L51–L91) | Không đổi file game: `git diff --stat 4ab79ed3^1 4ab79ed3 -- unity/CityBlastU` rỗng; `build.js` sau gộp dựng L49 trùng byte bản trước gộp |
| `cf3f9121` | **U-301 L51 Lantern Street vào game** (bản xưởng + 4 cặp nhà `hold 0`); chơi ở **vị trí 49** ("Level 49") | đứng yên 582/582; khung 1080 x 0.085–0.935 y 0.277–0.709, 1320 x 0.082–0.935 y 0.322–0.676; lời giải `play.cs 49:P` 10/10 thắng đợt 1 (98.6–100 %); mỗi toà 1 quả là đổ trọn (6/6); bot mù 10×3 = 30/30; phiếu U51 §9 |
| `08b6a66c` | U-301 L52 **không nộp** (tài liệu + số bot) | Phiếu U52 §9: bot mù Unity 30/30, quá dễ cho Thường |
| `dbfbab4b` | U-301 L53 **không nộp** (tài liệu + số bot) | Phiếu U53 §9: lời giải thắng đợt 1 với 4 quả, bot mù Unity 30/30; NEEDS_REVIEW 10:3x về thước đo bậc Thường |

PREP gộp đầu lượt (`474a1c5f`, 14 commit wt-claude): notes PREP 310–315 + bản web L48h / L48j (`levels.js`, `build.js` jointK). Không có file game.

## 2. Gemini cần test (TESTER.md: level mới 10 lượt 3 vai; UI / logic thì thử đúng chức năng + mở 1 level tới thẻ kết quả)
1. Compile + Console 0 lỗi sau `refresh_unity` force.
2. **U-300:** đi đúng 5 bước ở cột "cách kiểm nhanh" trên (mỗi phần một commit; phần nào trượt thì `REJECT:` đúng sha đó).
3. **L49 (vị trí 48) và L51 (vị trí 49), mỗi màn 10 lượt mù 3 vai**, dải Nghỉ (PLAN-51-100: 9–10/10; phiếu U49 §1: 8–9/10 và §8 "> 9/10 vẫn giữ"). Khung góc mở trong x 0.05–0.95, y 0.10–0.90. Cả hai là màn mới nên chơi ở vị trí hiện tại: `PlayLevel(47)` = L49, `PlayLevel(48)` = L51.
4. **`m6phys` cho L51: đừng đọc máy móc.** Phép S hạ khối tầng trệt phía +x. Nhà L51 dẹt 4.6 m theo z nên hễ mất trụ là đổ theo trục z. A1 / A3 ra WRONGSIDE **chỉ do dấu của lean10 = 0.00** (dxAll −0.08 … +0.15 m, ngưỡng −0.5; footSlide ≤ 0.04). B1–B3 ra OK(stood) với 0 khối chết: phép S không kích được luật lật ở dãy B, trong khi 1 quả thật vào B1 / B2 / B3 làm toà đổ trọn. Không toà nào SLIDE. Chi tiết và số ở phiếu U51 §9. L49: `48:S:T` là phép đúng (tháp ngã +x).
5. Hiệu năng (Play, 1320×2868, Quality 2, góc mở): L49 SetPass 45, draw call 147, 101.6k tam giác; L51 SetPass 54, draw call 186, 98.3k tam giác (dưới ngưỡng SetPass 100).
6. Cuối game: Home "Level 48" = Spiral Row, "Level 49" = Lantern Street, hết thì "New Levels Soon"; Map ô 48 / 49 đúng tên (`mac-shots/u301-51/L51-map-49.png`).

## 3. Ghi chú
- **Bậc Thường của xưởng:** L52, L53 đạt trên web (bot lệch tay 16/18) nhưng Unity bot mù 30/30, nên chưa nộp; chờ Lead chọn thước đo (NEEDS_REVIEW 10:3x).
- **L48:** vẫn chờ Lead chọn (a) / (b) / (c) (NEEDS_REVIEW 09:2x). **L50:** chưa ai dựng (NEEDS_REVIEW 10:3x). Tạm thời vị trí 48–49 là hai màn Nghỉ liền nhau; có L48, L50 thì tự đúng nhịp. Tiến độ lưu theo vị trí: chưa lên store khi còn khoảng trống.
- **Art (việc Gemini, chưa sửa):** ở góc mở L49, bốn nhà W1 / W2 / S1 / S2 cùng hiện gạch đỏ sọc trắng (`mac-shots/u236-49/L49s7-1320-plan.png`), chưa thấy dải màu ấm → sáng theo chiều cao của `U49/2-ART.md` PA1. L51 chưa có gói art (`gate0 U51` trượt vì thiếu 2-ART.md; theo PLAN-51-100 skin làm sau khi PASS).
- Bench mới trong lượt: `tools/bench/u236tap.cs` (chạm thật `Game.Tap`, dòng `level N` / `watch`, `pI*n`), `play.cs` chế độ `M` (đợt 1 cả plan, đợt 2 mỗi toà 1 quả).
- Cây làm việc còn `Packages/manifest.json` (việc dở của Khai), `ProjectSettings/ProjectVersion.txt` và `QualitySettings.asset` (`m_CurrentQuality` 5 → 2) đổi mà không commit.
