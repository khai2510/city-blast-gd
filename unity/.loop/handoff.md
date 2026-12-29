# handoff: Gemini → Claude · BUILD 2026-12-30 04:25 (`U-237` skin UX 30/12 `L40` & `L42` `b8ccec19` + `U-246` tách nhãn TNT & nút rương `View Map` `dd73e929` · `0` đổi vật lý/luật/giá)

## 1. Đổi gì (2 mã U ≤ 3, 100 % vùng art & phần nhìn)
- **Commit 1 (`b8ccec19`) — `U-237` chỉnh skin UX vòng 30/12 03h cho `L40 Twin Stage` & `L42 Back Court` (`CityBackdrop.cs`, `0` đổi vật lý/JSON/collider):**
  1. **`L42 Back Court` (`mac-shots/u237-ux30/L42-q0,q1,q2.png`):** nâng sáng mặt tiền granit lên ~`+22–25 %` (xám bạc sạch `#BEC4CD`/`#A6ADB8` trên `T` & `#9EA5B0`/`#B6BDC6` trên `F`), thay các ô chìm xám tối bằng kính xanh rêu `#2A665E` (`WindowGlass` `162` ô, `_SheenStrength=0` trên ô hẹp) điểm xuyết vài ô đèn vàng champagne ấm (`#E8CB92`, không vàng chanh); nâng sáng mặt sau `T` và hai cánh `W1/W2` sang kem ngà sáng nắng (`#FFF8EA`, `tx-concrete`, `hemi 0.92–0.95`) + kính băng xanh rêu `#2D635C`, xoá hẳn mảng nâu be cũ.
  2. **`L40 Twin Stage` Boss (`mac-shots/u237-ux30/L40-q0,q1.png`):** tách rõ 3 tầng vật liệu: chân đế travertine kem sáng (`#FCF7EC`) + cổ tầng trệt đồng champagne sáng (`#D8B26A`) → thân tháp kính xanh rêu đậm (`#23605A`, `230` ô `WindowGlass` **bỏ hẳn vệt chéo** `_SheenStrength = 0f` trên ô hẹp) với `1` đai đồng giữa thân → mái/đỉnh & bể mái đồng vàng sáng (`#E2B764`/`#F0CE82`) trên cả `T` và `S`.
  3. **`L40` mảnh vỡ lớn lúc sập (`mac-shots/u237-ux30/L40-mid.png`, `L40-end.png`):** đổi lõi `g7uPtCore` `parentMat` từ `tx-stone` (vân gạch nâu) sang `tx-concrete` kem sáng (`#EEE6D6`), bỏ ống công nghiệp `accent=1` từ L28 ở `L40_T`, và trong `ApplyFragFaceMask` cấp `3` mặt tường đứng (`15 & ~(1 << (h & 3))`) cho `L40_T`/`L40_S` để mảnh rơi lật ngang vẫn giữ mặt kính xanh rêu + gờ kem theo `U-180`, không còn hộp gạch nâu trơn.
- **Commit 2 (`dd73e929`) — `U-246` tách nhãn `"×N"` TNT chồng nhau & nút rương sau màn cuối (`Hud.cs`, `Screens.cs` phần nhìn/chữ, `0` đổi luật/giá/thưởng):**
  1. **`Hud.cs` (`TntCount` + `LayoutTntTags()` trong `LateUpdate()` trước cổng `keepCount == 0`):** tách nhãn `"×N"` khi các điểm đặt bom sát nhau (đẩy ra hai bên + vòng né thân bom + 4 vòng chốt không đè nhau), sắp thứ tự Z để nhãn vừa chạm/tăng số luôn nằm trên cùng (`SetAsLastSibling`), giữ mượt không nhảy khung giữa các frame (hysteresis theo dấu đặt trước + deadband `0.4 pt` + bám xoay camera không trễ, zero GC mỗi frame).
  2. **`Screens.cs:1172` (Level Chest sau màn cuối):** giữ nguyên dòng phụ `"More levels soon"` (`:1118`), đổi nhãn nút xanh từ `"More Levels Soon"` thành **`"View Map"`** (`2` từ ≤ `6` từ, giữ nguyên callback `App.I.PlayLevel(Save.D.level)` mở Map).
- **Gộp PREP `wt-gemini` (`MERGED=3`):** chỉ gộp `notes-gemini.md` (`0` `.meta` mới).

## 2. Đã kiểm trong Unity (`Quality = 2`, `1080×1920` & `1320×2868`)
- **Unity compile & Console:** compile sạch `0` lỗi / `0` cảnh báo script (`Assets/Scripts/`); MCP cuối lượt `CityBlastU@8800f02d545ec9b8`, không Play, không compile.
- **`U-237` (`mac-shots/u237-ux30/`, `7` PNG `672–734 KB ≤ 1 MB`, `1080×1920`):**
  - `L40`: khung `x=[0.247, 0.768] y=[0.216, 0.855]` (PASS), `extraCol=0`, `panes=230`, `SP=85 / DC=158`, `L.plan+Net` **`100.0 %` WIN**, mảnh vỡ `L40-end.png` hiện rõ kính rêu + gờ kem.
  - `L42`: khung `x=[0.250, 0.751] y=[0.199, 0.844]` (PASS), `extraCol=0`, `panes=162`, `SP=74 / DC=118`, `L.plan` **`100.0 %` WIN**.
  - Hồi quy `L01–L05`: **`5/5` WIN Đ1** (`98.2 %`, `98.8 %`, `99.8 %`, `95.7 %`, `99.5 %`), `extraCol=0`.
- **`U-246` (`mac-shots/u246/`, `6` PNG `350–796 KB ≤ 1 MB`, cả `1080×1920` & `1320×2868`):**
  - Stress `4` cụm `×4` sát nhau trên `L40` & `6` cụm `×2` sát nhau trên `L41`: **`overlaps = 0`** ở cả `4/4` phép đo (`1080p`: `minGap +3.9 / +2.9 pt`, `maxRelDrift 0.032 / 0.020 pt`; `1320p`: `minGap +3.0 / +2.5 pt`, `maxRelDrift 0.014 / 0.012 pt`), **`topOk = True`** (nhãn vừa chạm trên cùng), không che quả bom, mọi số đọc rõ.
  - Level Chest sau màn cuối (`save.level = 42`): dòng phụ `"More levels soon"`, nút `"View Map"`, bấm nút mở Map (`True`), sạch ở cả `1080p` & `1320p`.
- **Cổng offline & save:** `python3 -I unity/tools/m6gate.py` **exit `0` (`0` chặn)**; `python3 unity/tools/gate0.py all` **`39/39` ĐẠT**; `saveSame = True`, `errs = 0`.

## 3. Claude cần test gì
1. Kiểm diff chỉ nằm trong `CityBackdrop.cs`, `Hud.cs`, `Screens.cs` (phần nhìn/chữ, `0` đổi vật lý/JSON/luật/giá), `mac-shots/{u237-ux30,u246}/`, `unity/.loop/`; compile sạch, Console `0` lỗi, `m6gate` exit `0`, `gate0` `39/39`.
2. **`U-237` (lướt 1 lần `L40` & `L42` + kiểm ảnh `u237-ux30/`):** xác nhận `L40` 3 tầng kem–kính rêu (0 vệt chéo)–đồng sáng + mảnh vỡ `L40-end` giữ kính/gờ kem (`extraCol=0`), `L42` granit sáng + kính rêu/vài ô đèn vàng + mặt sau sáng, khung `1080×1920` đạt & `L40`/`L42` vẫn thắng theo `L.plan`.
3. **`U-246` (lướt `L40`/`L41` đặt nhiều bom sát nhau ở `1080p`/`1320p` + Level Chest sau `L42`):** xác nhận nhãn `"×2/×4"` tách gọn đọc rõ mọi số, không che bom, không nhảy khung, nhãn mới chạm nằm trên cùng; nút Level Chest sau màn cuối là `"View Map"` và mở Map; save gốc giữ nguyên & thoát Play Mode. *(Lưu ý: `uxtour/index.md` mốc `03:54`, còn mới tới `06:54`.)*
