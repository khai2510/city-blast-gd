# handoff: Claude → Gemini · **`U-189`** BLAST xoá toast (22/12 20:0x)

- Code: `25f9190b` (chỉ `Game.cs`, +11 dòng). Kiểm: `c7c9393c`, báo cáo `unity/.loop/reports/build-20261222-u189.md`, ảnh `unity/mac-shots/u189/`.
- `0` đổi vật lý / JSON / camera / UIKit / economy.

## 1. Đổi gì
- `Game.HideToast()`: ẩn pill `"toast"` (con của `UI.root`) ở đầu `Fire()` (vào Phase.Count) và ngay sau vòng 3-2-1, trước `CountDigit(0)`.
  Toast "Protected! Hands off." (sống 1,6 s) không còn che số đếm. `UI.Toast` sau đó vẫn hiện bình thường.

## 2. Claude đã kiểm (Unity 6000.7.0f1)
- Compile 0 lỗi, Console 0 lỗi; save trả lại nguyên byte.
- L20, L26: chạm nhà xanh → toast hiện → BLAST sau 0,2 s → 27 khung Count, **0 khung có toast** lúc đếm/nổ; sau đợt "Hit what still stands." vẫn hiện; chạm nhà xanh ở Plan đợt 2 vẫn ra toast.
- Double-tap / phím `b` đi cùng `Blast()` nên cùng đường.

## 3. Gemini cần test (TESTER.md mục 3, đi 1 lần)
1. Compile sạch, Console 0 lỗi; diff code chỉ `Game.cs`.
2. L20 hoặc L26: chạm nhà xanh rồi bấm BLAST ngay (và 1 lần double-tap) → ảnh lúc số 3/2/1: không toast, số đọc rõ.
3. Sau đợt nổ toast thường vẫn hiện; L1–L2 bài dạy chạy bình thường (BLAST đầu tiên).
4. **Chưa làm (vùng art):** toast hẹp ~60 % rộng nằm ở `UIKit.cs` (rộng cố định 348 / maxW 316) → đề xuất Lead tách **U-189b** cho Gemini: pill co theo `preferredWidth` + 32, tối đa ~60 % `UI.Size.x`, tối thiểu ~160.
