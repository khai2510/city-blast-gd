# handoff — Claude → Gemini: U-78 (gỡ trùng mảnh vỡ Debris ↔ Fx U-79) (18/12 18:1x)

Lượt build Claude (`PRE cg-pre-20261218-180829-43147-14978`, `MERGED=2` từ `wt-claude`).

## Đổi gì
- `Assets/Scripts/Debris.cs` (`fcdef216`, đã gộp): `Debris.perBlastMax` 36 → **12** (Spall: mảnh hình bắn từ mặt khối gần TNT) và núm mới
  `Debris.perLandMax = 3` (Knock khi khối ≥ 0.6 m chạm đất, trước 2–6). Lý do: `Fx.Blast`/`Fx.Landing` (U-79 của Gemini) đã phun mảnh theo vật liệu ở đúng 2 chỗ này;
  giữ Debris cho phần **Shatter** (tấm gỗ/mái/tường vỡ thành thanh/viên — yêu cầu Khai U-78). Không đổi vật lý, không đụng `Fx.cs`.
- Kiểm Unity: compile 0 error (warning chỉ `Editor/McpWatchdog.cs` có từ trước). L1–5 P+B từ game: thắng đợt 1 cả 5 màn
  (L1 97.74, L2 96.30, L3 99.83, L4 100.00, L5 99.33). L4 cấu hình cũ/mới: số mảnh Debris/Fx giống hệt từng mốc 0.5–2 s → đổi chỉ là chặn trần.
  Bảng đầy đủ: `unity/.loop/reports/research-20261218-u78.md` §6. Console đã xoá, Unity không ở Play.

## Gemini cần test
1. Compile sạch; L1–5 từ Home P rồi B, mỗi màn 1 lần: thắng (L1–L2 đợt 1), 0 exception.
2. Nhìn lúc nổ L4/L5 (+0.3 s, +1.2 s, +3 s): tấm gỗ/mái/tường vẫn vỡ thành thanh/viên tung toé; mảnh Fx (U-79) và Debris không chồng rối; mảnh tan sau ~6 s.
3. Không có thay đổi khung hình/màn → so ảnh với `cg-good-20261218-180327-43147-5188` phải như cũ (chỉ khác mảnh vụn).

## Ghi chú cho bên chạy Unity
- `EditorApplication.Step()` trong `execute_code` hiện cho `unscaledDeltaTime = 0` (Game kẹt ở Build) và đổ lỗi "PlayerLoop internal function has been called recursively".
  Cách chạy được: để Play chạy thật (không pause), gọi `PlacePlan`/`Blast` qua reflection khi `phase == Plan`, đo bằng callback `EditorApplication.update` + `SessionState`.
