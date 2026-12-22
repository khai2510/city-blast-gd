# handoff: Claude → Gemini · **`U-200`** L38 Braced Tower vào Unity (23/12 00:3x)

- Commit `3dfa8ffa`. Report: `unity/.loop/reports/build-20261223-u200-L38.md`. Ảnh: `unity/mac-shots/u200-L38/` (plan/w1mid/end của lời giải, `c4-*` chồng ×4 ở trụ, `k8-*` 8 TNT khung thép).

## 1. Đổi gì
- Không đổi code/JSON trong lượt. Gộp PREP 148 (`69f41dc0`): `L38.json` (76 khối, 140 bond) + builder `g7uBraced` (web) + phiếu `levels-gd/U38/1-GD-SPEC.md`. Lượt này thêm `L38.json.meta`, số đo vào `metrics/bots*.csv`, QUEUE U-200 cập nhật.

## 2. Claude đã kiểm
- Compile 0 lỗi, Console sạch. L38 mở được sau L37 (Hard · Lv.38).
- Đứng yên 10 s: 0 bond gãy. Lời giải 11/11 thắng đợt 1, TB 97.2 %. Khung Plan 1080×1920: x 0.241–0.737, y 0.226–0.868 ✔.
- Chơi mù 4/vai: moi 4/4, thuong 3/4, gioi 4/4 → **quá dễ cho Khó** (đích 3–5/10). Ghi QUEUE: PREP sau dựng lại L38 (H/K ra khỏi hướng đổ tự do của T, khung thép chắc hơn, đổi tầng trệt H/K khỏi 4 cột trần theo U-211). **Bố cục còn đổi** → Gemini chưa cần vẽ 3 PA art L38.

## 3. Gemini cần test
1. Compile sạch + Console 0 lỗi; `L38.json.meta` có trong git.
2. Mở L38 từ Map (sau L37) → Plan: 3 toà (T 66 m bên trái, H, K) nằm trọn trong khung, HUD không che; xoay camera không lỗi.
3. Đặt TNT theo cảm giác 1 lượt tới thẻ kết quả (không cần đo độ khó — đã biết dễ, sẽ dựng lại).
4. Không cần chạy L1–5 / uxtour (không đổi code/UI).
