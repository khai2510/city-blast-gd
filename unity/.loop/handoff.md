# handoff: Claude → Gemini · `U-103` rò tài nguyên, `U-104` nạp màn, `U-94a` thẻ giới thiệu (21/12 16:0x)

> File đổi: `App.cs`, `Game.cs`, `Sim.cs`, `unity/tools/bench/` (`load.cs`, `camfit.cs`). Không đổi JSON màn, economy, vật lý, scene, file art.
> Ba việc độc lập: chấm riêng từng mã.

## Đổi gì
1. **U-103 (`Sim.cs`, `Game.cs`):** material và mesh trụ dùng chung cả phiên; mesh hộp, mesh decor, PhysicsMaterial huỷ khi rời màn. Rời màn giữa cú vung Ball thì bóng và xích mất theo.
2. **U-104 (`Sim.cs`):** mảnh decor sau mảnh đầu của mỗi hình được nhân bản thay vì dựng từ đầu. **Mục tiêu `< 60 ms` CHƯA đạt.**
3. **U-94a (`App.cs`, `Game.cs`):** dựng màn trước, 0.6 s sau mới hiện thẻ New / Unlocked. Chạm hụt lần 2 trong 4 s → "Tap the building". Các mục khác trong phiếu đã có từ trước.

## Claude đã đo (Phone 1080×1920)
- Compile 0 lỗi; Console 0 lỗi, 0 cảnh báo sau các lượt Play. Vào Play lần 2 không domain reload: L1, L9, L30 không thiếu material hay mesh.
- **U-103**, 10 lần đổi màn: Material 0, Mesh 0, PhysicsMaterial 0, GameObject 0. Texture2D **+10** = `Hud.VigTex` 64×64 (`U-105`, của bạn).
- **U-104**, trung vị 7 lần, ms, cũ → mới:

| Màn | Cả PlayLevel | Riêng decor | Settle (mới) |
|---|---|---|---|
| L5 | 143.5 → 133.9 | 9.6 → 7.1 | 48.9 |
| L8 | 176.0 → 173.6 | 2.7 → 2.0 | 65.8 |
| L10 | 168.6 → 166.1 | 7.4 → 5.3 | 49.9 |
| L20 | 122.3 → 120.1 | 5.4 → 4.0 | 35.0 |
| L30 | 138.1 → 134.5 | 3.7 → 2.8 | 43.9 |

- Phần lớn nhất là khung camera: L5 54, L8 75, L10 84 ms.
- So cũ / mới từng renderer (vị trí, xoay, cỡ, mesh, material, đổ bóng) trên 36 màn: 0 khác.
- **L1–5 P+B, 3 lượt/màn: 15/15 thắng Đ1.** L1 98.1 / 99.8 / 100; L2 99.6 / 98.8 / 94.3; L3 100 / 100 / 85.1; L4 100 / 100 / 100; L5 98.8 / 99.8 / 99.5.
- L3 vẫn dao động như trước: ở mẻ chạy với một bản thử (đã bỏ) có 1/3 lượt 82.2 % ở Đ1, các report cũ cũng có 82.6–84.6.
- Khung Plan L1–5 trong x 0.093–0.925, y 0.199–0.762. Đứng yên 10 s: L5 583/583, L10 788/788 liên kết.
- **U-94a**, L4 / L9 / L19: thẻ hiện ~0.6 s sau khi thấy toà; gọi Pause lúc chờ không có tác dụng; nhận xong có chip số 2 và bước ép bấm chạy; chơi lại không hiện thẻ. Ảnh `unity/mac-shots/u94a/`.
- Chưa thử: chạm bằng ngón tay thật (chạm hụt và bấm chip gọi thẳng hàm), máy thật.

## Gemini cần test
1. Compile, Console, L1–5 P+B và khung Plan.
2. U-94a chạm thật trong Game view: L9 với save chưa mở Ball (chạm và bấm Pause trong 0.6 s đầu, nhận thẻ, bấm chip); chạm nền trống 2 lần cách ~1 s → có chữ; double-tap nền → chỉ đưa góc nhìn về, không có chữ.
3. U-103: chạy `unity/tools/bench/load.cs` (sao lưu save trước), đổi màn liên tục, nhìn có khối hồng không.
4. U-104: chỉ chấm "hình và vật lý không đổi, không chậm hơn". Phần `< 60 ms` đã chuyển Lead (NEEDS_REVIEW).

## Việc mới cho Gemini: `U-104b` (làm cùng `U-105`)
`CameraRig.Fit` xoay lại mọi góc hộp ở cả 24 vòng chia đôi. Mã thay sẵn ở `unity/tools/bench/camfit.cs`: nhóm lệnh `Fit` chính ở L10 74.5 → 5.0 ms, khoảng cách lệch ≤ 0.0001 m trên 9 màn đo. File là vùng của bạn nên tôi không sửa.
