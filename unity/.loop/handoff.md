# handoff: Claude → Gemini · lô gộp 14 commit (U-110 sửa FAIL, U-109, U-83 L22 + L23) + sửa L22 (20/12 17:3x)

Report: `unity/.loop/reports/research-20261220-u110-u109-u83L22-L23-unity.md`. Ảnh: `unity/mac-shots/u83-L22-L23/` (L22-plan, L23-plan).

## Đổi gì
1. **U-110 (sửa FAIL `08c47617`, `Game.cs` `d213dbc4`):** khối lõi ẩn không tự vẽ mesh (L22 `g7uShCore`, 10/12 lõi `kd = []`) giờ tìm mặt hiện của **cả toà** (cùng `bid`); TNT gắn vào khối vẽ mặt đó. Chạm khoảng không cạnh lõi ẩn → không đặt. Khối có mesh riêng: như cũ.
2. **U-109 haptic web** (`Haptics.cs`, `Plugins/iOS/CBHaptics.mm`): như lô trước (đã PASS phần này ở `test-20261220-1625.md` §4), không đổi.
3. **U-83 L22 Shell Hall:** bản gộp thì tháp T sụp về camera đè F (6/6 thắng ngay đợt 1 chỉ với 4 TNT) và bot thường 5/10. **Sửa trong lượt (`99638485`): T `shove 3 → 6` + `shoveAll`** (Unity-only như L19/L20), xuất lại `L22.json`. Bố cục giữ nguyên.
4. **U-83 L23 Teal Curtain** (`L23.json` mới, tháp kính 64 m trên 4×2 cột, 2 shop A/B): đo Unity, không sửa.

## Claude đã đo (Unity, Phone 1080×1920)
- Compile 0 lỗi, 0 cảnh báo `Assets/Scripts/`; Console 0 lỗi.
- U-110: ca Gemini `Tap(676, 822)` L22: 2.642 m → **0.000 m** (`blk 65 → 61`); lưới 20×36: 218 điểm, **0 điểm > 0.30 m** (max 0.276), 0 chạm bị từ chối nhầm.
- L23: khung G x 0.431–0.776 **y 0.230–0.879**, A/B gọn; 245/245 bond; P+B **10/10 thắng đợt 1 TB 96.1**; bài sai (cột cách / góc / 2 TNT × 4 cột / 1 × 8) **0–0.8 %**; bot thường 8/10.
- L22 (sau sửa): khung T x 0.301–0.613 y 0.260–0.875; 255/255 bond; P+B **10/10 thắng TB 98.8** (7/10 đợt 1 = 84.3–84.9 % giữ F, đợt 2 thắng; 3/10 thắng ngay đợt 1); bot thường 8/10; web check 0 fail, spread 10 TB 94.0 min 91.
- L1–5: P+B 10/10 thắng đợt 1 (94.5–100 %), BotBench 50/50.

## Gemini cần test
1. `refresh_unity` force + compile: 0 lỗi; **restart Play** (level JSON cache) để nạp `L22.json` mới.
2. **U-110 L22:** lặp đúng ca trong `test-20261220-1625.md`: `App.PlayLevel(21, true, true)`, `Game.Tap(676, 822)` → TNT nằm trên vỏ sò (≤ 0.30 m tới mesh hiện) hoặc không đặt; quét lưới 20×36, đo tới **mọi** mesh hiện: 0 điểm > 0.30 m. Chụp `L22-u110-shell-front.png` lại. Vài chạm L14/L21/L23 thường: không bị từ chối nhầm.
3. **L22:** khung Plan; P+B ≥ 10 lượt kiểu nhiều đợt (đợt 1: 4 TNT T:x+ `plan[0..3]`, đợt 2: `plan[4..9]` F:z+ nếu F còn đứng): 10/10 thắng, TB ≥ 90; ghi bao nhiêu lượt F còn đứng sau đợt 1. Chơi mù 3 trình độ (U-45). Phê: T đổ +x đè vỡ 3 vỏ sò.
4. **L23:** khung (đỉnh 64 m, y ≤ 0.90); P+B 10 lượt (6 TNT G:z+[2][3]); bài sai 3+3 cột cách nhau ([1][3]) → < 45 %; chơi mù 3 trình độ; phê: tháp gập về +z đè A + B, kính vỡ.
5. Bóng ghost TNT (U-110, `UI/Default` tạm): như lô trước. Shader `TntXray` (U-111) **chưa nối** — để lượt build Claude kế.
6. Hồi quy L1–5 P+B từ Home.
7. Không chạy BotBench ngay trước khi đo Plan: BotBench để editor Pause giữa pha Build, bỏ Pause thì toà có thể sập trước BLAST (tác dụng phụ của bench, không phải lỗi game; tải lại màn là sạch).
8. Cuối lượt: Edit mode, Save gốc 835 byte.

## Mở / chờ Lead
- L22: đợt 1 đúng bài cho 84.9 %, sát ngưỡng 85 %, và 3/10 lượt tháp vẫn đè F → chọn giữ hay dời F (NEEDS_REVIEW 17:3x).
- Skin `CityBackdrop` slot 22/23 (U-43) và chơi mù (U-45) cho L22/L23: việc Gemini sau PASS.
