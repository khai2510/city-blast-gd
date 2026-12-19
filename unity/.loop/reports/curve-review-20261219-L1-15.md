# Soát Đường Độ Khó (Curve Review) Lô L1–L15 (so với "Kế hoạch 100 màn")

- **Ngày soạn:** 2026-12-19 19:5x (PREP ngoài lượt trên nhánh `wt-gemini`, thực hiện đúng chỉ đạo Khai 19/12 19:0x: *"hết mỗi lô 5 màn, Gemini xem lại đường độ khó cả lô so với Kế hoạch 100 màn (thắng lần đầu %, TNT dư, thời gian, cảm giác phê) và ghi màn lệch nhịp vào NEEDS_REVIEW trước khi sang lô kế"*).
- **Phạm vi:** Tổng rà 3 lô 5 màn đã hoàn thiện (**Lô 1: L1–L5**, **Lô 2: L6–L10**, **Lô 3: L11–L15**) + mốc đầu Lô 4 đã chốt (**L16**) làm điểm đối chứng. *(Không mở spec/JSON/lời giải của L17–L20 để giữ sạch chơi mù `U-45`.)*
- **Nguồn số liệu:** Toàn bộ từ bản dựng Unity thật đã PASS tới `cg-good-20261219-185222-31048-7830`:
  - Chơi thật Gemini (`U-45`): `unity/.loop/metrics/runs.csv` (`ab18d3da` L1–5, `d310fa94` L6–10, `c4a3f846` L11–15, `d8df308d` L16 — 3 trình độ).
  - Play thật 10–20 lượt Claude (`U-42`/`U-62`/`U-83`): `reports/research-20261218-u62.md`, `u83-L11-13-open.md`, `u83-L14-15.md`, `u77f.md`, `u83-L16.md`.
  - BotBench Unity (`U-57`/`U-93`/`U-98`): `unity/.loop/metrics/bots.csv`, `bots-runs.csv`, `reports/research-20261219-u93.md`, `u98.md`.
  - Tester UX/UI (`U-77`): `reports/uxtest-20261218-L1-5.md`, `uxtest-20261219-L6-10.md`, `uxtest-20261219-L11-15.md`, `metrics/feedback.csv`.
  - Chuẩn đối chiếu: `unity/levels-gd/README.md` (`Kế hoạch 100 màn` + bảng dải `RULES.md` §2: **T/N/R** thắng lần đầu `80–90 %`, TNT dùng `70–80 %`; **Khó H** thắng `30–50 %`, TNT dùng `85–100 %`; **Boss/SH** thắng `25–35 %`, TNT dùng `85–100 %`; riêng **L1–L5** theo chốt Khai 18/12: ưu tiên PHÊ, dễ trải nghiệm, TB ≥ 90 %) và đối chiếu thị trường ẩn danh (`reports/research-20261218-u66.md`).
- **Kỷ luật repo public:** 0 tên game / nhà phát hành / URL đối thủ (chỉ gọi Đối thủ A/B/C).

---

## 1. Bảng tổng hợp Đường Độ Khó L1–L15 (+ mốc L16)

| Màn | Tên | Bậc spec (Kế hoạch 100 màn) | Kho TNT | BotBench mù (bản mới) | Gemini chơi thật (`runs.csv`) | Claude Play 10+ lượt | TNT dùng / Dư (thực chơi) | Thời gian TB (`runs.csv`) | Điểm Phê / UX (`U-77`) | Trạng thái nhịp Curve |
|---|---|---|---:|---|---|---|---:|---:|:---:|---|
| **L1** | Pillar Stage | T (Dạy chạm/nổ) | 4 | `10/10` (`100%`, TNT `75%`) | `3/3` (`96.2%`, 2.0 đợt) | `10/10` Đ1 | `2.0/4` (`50%`, dư `2.0`) | `15.8 s` | `4.5` / `4.5` | **ĐẠT** (chuẩn mở màn) |
| **L2** | Spire Belfry | T (Dạy đổ 1 phía) | 10 | `10/10` (`100%`, TNT `71%`) | `3/3` (`98.7%`, 2.0 đợt) | `10/10` Đ1 | `8.0/10` (`80%`, dư `2.0`) | `12.5 s` | `4.5` / `4.3` | **ĐẠT** (chuẩn Dạy) |
| **L3** | Clock House | T (Trên đất, nhiều bom) | 18 | `10/10` (`100%`, TNT `43%`) | `3/3` (`100.0%`, 2.7 đợt) | `10/10` (`99%+`) | `15.0/18` (`83%`, dư `3.0`) | `17.3 s` | `5.0` / `4.4` | **ĐẠT** (chuyển pha mượt) |
| **L4** | Pile Light | N (Mở **Gạch**) | 18 | `10/10` (`100%`, TNT `72%`) | `3/3` (`89.0%`, 1.7 đợt) | `10/10` (`95.7%`) | `11.3/18` (`63%`, dư `6.7`) | `12.2 s` | `4.8` / `4.3` | **ĐẠT** (nhịp gạch rất đẹp) |
| **L5** | Red Barn | N (Rương 5/5) | 22 | `10/10` (`100%`, TNT `41%`) | `3/3` (`89.9%`, 2.0 đợt) | `10/10` (`93%+`) | `17.0/22` (`77%`, dư `5.0`) | `17.7 s` | `4.5` / `3.9` | **ĐẠT** (Khai chốt giữ `U-60`) |
| **L6** | Leaning Bell | N (Gạch cao 45 m) | 20 | *Thiếu (chưa chạy lại)* | `3/3` (`99.7%`, 1.3 đợt) | `10/10` (`96.8%`, 4–8 TNT) | `12.0/20` (`60%`, dư `8.0`; tối ưu `6/20`) | `16.0 s` | `5.0` / `4.6` | **ĐẠT** *(hơi dư TNT khi biết dồn)* |
| **L7** | Mill Chimneys | **R (Nghỉ)** | 24 | *Thiếu (chưa chạy lại)* | `3/3` (`99.9%`, 2.3 đợt) | `15/15` (`98.3%`, 12–16 TNT) | `21.3/24` (`89%`, dư `2.7`) | **`29.1 s`** | `5.0` / `4.7` | **Lệch nhẹ** (màn Nghỉ dài & tốn bom nhất L1–15) |
| **L8** | Star Fort | **H (Khó đầu tiên)** | 22 | **`0/10` (`0%`, 4–19%)** (`U-98`) | `3/3` (`95.5%`, 1.3 đợt) | `16/16` (`97.7%`, 12–20 TNT) | `16.0/22` (`73%`, dư `6.0`; tối ưu `12/22`) | `19.7 s` | `4.8` / `4.7` | **🔴 LỆCH NẶNG** (tường nhị phân `0%` vs `100%`, `U-98` chờ Khai) |
| **L9** | Wedge Tower | R (Dạy **Wrecking Ball**) | 20 | *Thiếu (chưa chạy lại)* | `3/3` (`97.7%`, 1.0 đợt) | `16/16` (`99%`; Ball 1 cú `99.7%`) | **`5.3/20` (`27%`, dư `14.7`; Ball `0/20`)** | `10.5 s` | `4.5` / `4.3` | **🟡 Lệch TB** (đúng nhịp ngắn nhưng quá dư TNT, đánh sai vẫn thắng `99.8%`) |
| **L10** | Twin Bridge | T (Dạy **Nhiều đợt**, Rương) | 26 | *Thiếu (chưa chạy lại)* | **`2/3` (`67%`, thua `15.4%`)** | `10/10` (`92.3%`, 2/10 T đứng) | **`24.7/26` (`95%`, dư `1.3`)** | **`28.9 s`** | `5.0` / `4.5` | **🟡 Lệch TB** (màn Dạy nhưng căng & dài hơn L8 Hard; đống chợ che T) |
| **L11** | Clock Spire | R (Nghỉ mở AREA 2) | 22 | `10/10` (`100%`, TNT `80%`) | `2/3` (`90.6%`, sai thua `84.3%`) | `10/10` (`98.4%`, 9/10 Đ1) | `13.3/22` (`61%`, dư `8.7`; tối ưu `4–6/22`) | `16.7 s` | `5.0` / `4.8` | **ĐẠT TỐT** (mẫu màn Nghỉ chuẩn sawtooth) |
| **L12** | Tiered Pagoda | N | 24 | *Thiếu (chưa chạy lại)* | `3/3` (`94.3%`, 2.3 đợt) | `10/10` (`97.9%`, 4–8 TNT) | **`10.0/24` (`42%`, dư `14.0`)** | `14.1 s` | `5.0` / `4.8` | **🟡 Lệch nhẹ** (sau `openSkin` chỉ tốn `17–42%` TNT, quá dư bom) |
| **L13** | Deco Steps | N | 24 | *Thiếu (chưa chạy lại)* | `3/3` (`99.5%`, 1.7 đợt) | `20/20` Đ1 (`99.7%`, 4 TNT) | **`6.7/24` (`28%`, dư `17.3`; tối ưu `4/24`)** | **`12.9 s`** | `5.0` / `4.9` | **🟡 Lệch TB** (cực phê nhưng quá nhẹ: `4/24` = `17%` TNT, ngắn hơn L11) |
| **L14** | Dome Opera | **H (Khó)** | 26 | *Thiếu (chưa chạy lại)* | `2/3` (`72.0%`, sai thua `17.6%`) | `10/10` (`99.2%`, 8/10 Đ1) | `19.3/26` (`74%`, dư `6.7`; đúng bài `11–18/26`) | `15.7 s` | `5.0` / `4.9` | **Cần số Bot** (cảm giác Hard hay hơn L8, nhưng chưa đo bot mù; Unity dễ hơn web) |
| **L15** | Fire Hall | T (Dạy **Toà xanh**, Rương) | 24 | **`1/10` (`10%`, 9 OOPS)** (`u93-off`) | `3/3` (`90.5%`, UX dính OOPS `88%`) | **`31/35` (`11%` OOPS lời giải)** | **`8.0/24` (`33%`, dư `16.0`)** | `14.8 s` | `4.8` / `4.5` | **🔴 LỆCH NẶNG** (màn Dạy nhưng OOPS oan `11%` & bot không xoay `1/10`, `U-77f`) |
| *L16* | *Terminus Hotel* | *T (Dạy **Xoay camera**)* | *22* | *`10/10` (`100%`, TNT `97%`)* | *`9/9` (`98.4%`, 3 trình độ)* | *`10/10` (`96.3%`, 6/10 Đ1)* | *`14.0/22` (`64%`; mới `74%`, giỏi `36–64%`)* | *`37–73 s`** | *—* | ***ĐẠT RẤT TỐT** (hình mẫu phân tầng kỹ năng cho L17–30)* |

> *Ghi chú cột Thời gian:* L1–L15 ghi thời gian chơi trong game từ `runs.csv` (không cộng thời gian suy nghĩ tay); L16 đã áp dụng quy ước `U-97` mới cộng thêm ước tính thời gian ngắm/chạm (`1.5 s/chạm + 1 s/xoay`).

---

## 2. Đánh giá từng Lô 5 màn

### 2.1. Lô 1 (`L1–L5`): **ĐẠT RẤT TỐT — Đúng chuẩn "PHÊ, dễ trải nghiệm"**
- **Đường độ khó & TNT:** Kho tăng mượt `4 → 10 → 18 → 18 → 22`; BotBench mù đạt **`10/10` cả 5 màn**, Gemini chơi thật **`15/15` WIN** (TB `89.0–100.0 %`). Tỉ lệ dùng TNT của bot ở L1/L2/L4 (`75 % / 71 % / 72 %`) rơi gọn vào dải `70–80 %`, còn L3/L5 rộng hơn (`43 % / 41 %`) tạo cảm giác dư dả đúng pha chuyển lên đất + mở kho 18–22 quả (rất khớp biên độ dư `52–88 %` ở L1–L12 của Đối thủ A/B).
- **Thời gian & Phê:** `12.2–17.7 s`/màn, nhịp nhanh gọn kiểu hybrid casual; điểm cảm giác phê `4.5–5.0/5`. Mọi lỗi UX phát hiện ở `U-77-L1-5` (copy `NEW: BRICK`, nhãn `BLAST!`, tràn `tipBox`, spotlight tròn) đã sửa PASS ở `U-77a/b`.
- **Kết luận Lô 1:** **Không lệch nhịp**, giữ nguyên (Khai đã duyệt `U-60`).

### 2.2. Lô 2 (`L6–L10`): **Phê cao (`4.5–5.0/5`), nhưng ĐƯỜNG CONG BỊ ĐẢO PHA Ở `L7–L8–L9–L10`**
Nhìn hình dạng đường cong thực tế của Lô 2 so với `Kế hoạch 100 màn` (`N → R → H → R → T`):
1. **🔴 `L8 Star Fort` (`H` — Khó đầu tiên) bị phân cực nhị phân (`0/10` bot mù vs `10/10` biết dồn):**
   - Trong `U-98`, bot mù không biết lời giải đạt **`0/10` (chỉ `4–19 %`)** và expert mù **`0/3` (`3–20 %`)** — không tạo được cảm giác *"thua sát nút `75–84 %` muốn chơi lại ngay"* mà chặn cứng người mới ngay màn 8 (sớm hơn Đối thủ A/B tới 12 màn).
   - Ngược lại, ngay khi người chơi biết dồn 4 TNT/chân (từ L6–L7), họ thắng rất gọn chỉ với **`12–16/22` TNT (`55–73 %`)** trong `15.5 s`, chưa đạt dải tiêu hao `85–100 %` của màn Khó.
   - Đã có `U-98` treo ở `NEEDS_REVIEW.md` chờ Khai chọn hướng (đợi `U-97` bot biết đọc dud rồi đo lại, hay hạ nhẹ `pierTnt` 4→3 trên tháp góc).
2. **🟡 `L10 Twin Bridge` (`T` — Dạy Nhiều Đợt) đang khó & dài hơn cả `L8 Hard` với người chơi bình thường:**
   - Gemini chơi thật: chỉ thắng **`2/3` (`67 %`)**, 1 lượt rải 4 TNT mặt trước bị kẹt cứng ở **`15.4 %`** dùng hết `26/26` TNT; 2 lượt thắng tốn **`22–26/26` TNT (`85–100 %`, dư `0–4` quả)** và kéo dài **`28.9 s`** (so với L8 Hard chỉ `19.7 s` và `73 %` TNT).
   - Ngoài ra trên Unity, `2/10` lượt của Claude đống gạch chợ Đợt 1 che chân tháp `T` khiến tháp `T` vẫn đứng trơ (`17 %`) lúc màn kết thúc ở `86.4 %` — làm giảm độ phê cảnh kết của mốc Rương `5/5`.
3. **🟡 `L9 Wedge Tower` (`R` — Dạy Wrecking Ball) quá dư bom & chưa phạt bài đánh sai:**
   - Thời gian `10.5 s` rất đúng chất màn Nghỉ sau L8, cú Ball đầu tiên cực sướng (`99.7–100 %`, `0/20` TNT).
   - Tuy nhiên khi không dùng Ball, chỉ **`4/20` TNT (`20 %`)** đã thắng `6/6` Đ1 (`99.65 %`) và đánh sai vào 2 nhà phụ (`8/20` TNT, bỏ qua toà chính W) vẫn kéo đổ W đạt `99.8 %` → biên độ dư `60–100 %` làm bài học Ball hơi bị loãng nếu người chơi thử bằng TNT.
4. **🟡 `L7 Mill Chimneys` (`R` — Nghỉ) hơi dài so với vai màn Nghỉ:**
   - Là màn Nghỉ ngay trước L8 Hard nhưng thực chơi tốn tới **`29.1 s`** (dài nhất L1–L15) và `21.3/24` TNT (`89 %`) ở 2/3 lượt chơi thử; dù cảm giác đổ rất phê (`5.0/5`), nhịp thời gian đang hơi ngược với đường răng cưa (`L6 16 s → L7 29 s → L8 20 s → L9 10.5 s → L10 29 s`).

### 2.3. Lô 3 (`L11–L15`): **Kiến trúc & Phê đỉnh cao (`4.8–5.0/5`), nhưng DƯ BOM SÂU Ở `L12–L13` VÀ LỖI OOPS OAN Ở `L15`**
1. **🔴 `L15 Fire Hall` (`T` — Dạy Toà Xanh + Rương 5/5) là màn lệch nhịp nghiêm trọng nhất Lô 3:**
   - Theo `Kế hoạch 100 màn`, L15 là màn **Dạy (`T`, `80–90 %` thắng)** cho cơ chế hoàn toàn mới (**Toà Xanh bảo vệ**) ở góc mở màn (chưa dạy xoay camera tới L16).
   - Thực tế đo trên Unity:
     - **BotBench mù không xoay (`u93-off`):** Casual chỉ **`1/10` thắng (`10 %`)**, Expert **`0/3` (`0 %`)** — **`9/10` lượt thua OOPS** dù đã phá `95–100 %`!
     - **Đặt đúng 100 % lời giải (`U-77f`, 35 lượt):** vẫn dính **`4/35` OOPS (`11 %`)** do đoạn lõi tháp `9 m` (`i45/i48`) gãy rời lăn muộn về trường xanh ở giây `26–29 s`; ở `U-77-L11-15`, đặt đúng trụ `+X` chỉ cao hơn `21 px` vẫn dính OOPS `83 %` ở `88 %` phá.
   - Hiện `U-77f` đã chẩn đoán đúng thủ phạm và tạm gác sau L30 — **cần coi đây là điểm bắt buộc sửa trước khi phát hành test (`U-84`)** vì thua OOPS khi đã đặt đúng hướng là trải nghiệm gây ức chế mạnh nhất với người chơi mới.
2. **🟡 `L12 Tiered Pagoda` (`N`) & `L13 Deco Steps` (`N`) bị "nhẹ bom" rõ sau `openSkin`:**
   - `openSkin` đã nâng cảm giác phê và độ nhanh đổ lên cực tốt (`5.0/5`, UX `4.8–4.9/5`), nhưng làm tiêu hao TNT giảm sâu:
     - **L12:** `4–8/24` TNT (`17–33 %`, Claude) / `10.0/24` (`42 %`, Gemini, dư `14` quả), thời gian `14.1 s`.
     - **L13:** **`4/24` TNT (`17 %`, dư `20` quả)** thắng `20/20` Đ1 (`99.7 %`, Claude) / `6.7/24` (`28 %`, Gemini, dư `17.3` quả), thời gian **`12.9 s`** (ngắn hơn cả màn Nghỉ L11 `16.7 s`!).
   - Đường căng thẳng L11 (`R`) → L12 (`N`) → L13 (`N`) đang bị **đi phẳng/giảm nhẹ** thay vì tăng dần để tạo đà vào `L14 Dome Opera` (`H`).
3. **`L11 Clock Spire` (`R`) & `L14 Dome Opera` (`H`):**
   - **L11** là điểm sáng của Lô 3: mở AREA 2 cực gọn (`12.6–16.7 s`, domino phê `5.0/5`, bot mù `10/10` dùng `80 %` TNT, đánh sai thua sát `84.3 %`).
   - **L14** có thiết kế Hard thuyết phục hơn hẳn L8 (UX `4.9/5`, `PreLevel` đẹp, đánh sai 3 toà phụ bị phạt rõ ở `17.6 %`, đánh đúng vòm thắng rất đã). Tuy nhiên **chưa có số BotBench mù** và cánh `B` trên Unity đổ theo ở `8/10` lượt (dễ hơn web, đúng bài chỉ tốn `11–18/26` = `42–69 %` TNT) → cần chạy `U-97` để xác nhận có rơi đúng dải `30–50 %` không.

---

## 3. Lỗ hổng dữ liệu & Bài học cho Lô 4–6 (`L16–L30`)

1. **Thiếu số BotBench mù cho 7/15 màn bản mới (`L6, L7, L9, L10, L12, L13, L14`):** `metrics/bots.csv` cho 7 màn này vẫn đang lưu dữ liệu bản web cũ ngày 17/12 (`Seaside Pier`, `Grain Elevators`, `Water Tower`, `Fire Lookout`, `Lakeside Tower`, `Canal Warehouses`, `Crescent Row`). Ngay khi hoàn thành L30 và mở `U-97`, cần chạy trọn bộ **3 hồ sơ mù (`moi/thuong/gioi`) × 10 lượt cho đủ L1–L30** để vẽ biểu đồ Curve thật duy nhất trên Sheet.
2. **Dạng thức "nhiều bom nhưng dễ dư `60–80 %`" ở các màn domino `openSkin`:** Kho `22–26` TNT rất tốt cho cảm giác sướng tay và an toàn với người mới (khớp Đối thủ A), nhưng ở **L16 `Terminus Hotel`** đã cho thấy lời giải hay hơn hẳn: người mới tốn `74 %` kho (`16.3/22`), người giỏi tối ưu tốn `36–64 %` (`8–14/22`) — vừa dư dả cho người mới, vừa giữ được sự hào hứng chọn điểm đặt. Các màn `L18–L30` nên bám đúng tỉ lệ tiêu hao này (`moi` `70–95 %`, `thuong` `55–80 %`, `gioi` `35–60 %`) thay vì để 1 cụm 4 TNT giải sạch 100 % cả màn 24–28 quả.
3. **Kinh nghiệm OOPS toà xanh (`L15` → `L17/L19/L20`):** Mảnh lõi tháp dài (`9 m`) vỡ rời lăn muộn là thủ phạm chung gây đuôi OOPS `~10 %` trên PhysX (đã thấy ở L15 và đang lặp dấu hiệu tương tự ở L17). Khi cân chỉnh sau L30 (hoặc chốt L19/L20), cần ưu tiên khóa hướng rơi/vỡ của đoạn lõi tháp thay vì chỉ dời toà xanh.
4. **Nhịp màn Khó (`L18`) & Boss (`L20`):** Tránh bẫy tường nhị phân `4–19 %` của L8 — màn Khó/Boss lý tưởng phải cho người chơi thường phá được `60–82 %` (cảm giác *"suýt qua, thử lại hoặc cứu +3 TNT là thắng!"*, khớp hoàn hảo với phễu `U-102` Fail Offer / Rewarded `+3 TNT`).

---

## 4. Tóm tắt các màn lệch nhịp đề xuất ghi `NEEDS_REVIEW.md` (cho Khai quyết định sau L30)

1. **`L15 Fire Hall` (`T`, đỏ — ưu tiên sửa cao nhất khi mở lại cân bằng):** Màn Dạy toà xanh nhưng đặt đúng lời giải vẫn dính **`11 %` OOPS (`4/35`)** do lõi tháp lăn muộn và bot mù không xoay chỉ thắng **`1/10` (`10 %`)** → **cần hoàn thiện `U-77f` trước mốc build điện thoại `U-84`**.
2. **`L8 Star Fort` (`H`, đỏ — đã có `U-98` chờ Khai):** Phân cực quá gắt (`0/10` bot mù ở `4–19 %` vs `10/10` người biết dồn chỉ tốn `55–73 %` TNT), lại đặt sớm ở màn 8 (đối thủ A/B ở L20) → cần chốt hướng `U-98` sau khi có số `U-97` (3 trình độ có học câu dud).
3. **`L10 Twin Bridge` (`T`, vàng):** Màn Dạy nhiều đợt nhưng thời gian (`28.9 s`) và độ căng TNT (`95 %`, dễ kẹt `15.4 %`) đang nặng hơn cả L8 Hard (`19.7 s`), và `2/10` lượt đống chợ che chân tháp `T` → cân nhắc lùi nhẹ `T` 1–2 m hoặc chỉnh `M/N` để Đ1 mở thoáng hơn khi chạy đợt cân bằng `U-74`.
4. **`L13 Deco Steps` (`N`, vàng) & `L9 Wedge Tower` (`R`, vàng) + `L12` (`N`) / `L7` (`R`):**
   - `L13` (và `L12`) quá dư TNT sau `openSkin` (`4/24` = `17 %` thắng 20/20 Đ1, ngắn `12.9 s`), `L9` đánh sai nhà phụ vẫn thắng `99.8 %` (`0–27 %` TNT), `L7` vai Nghỉ nhưng kéo dài `29.1 s`. Không chặn tiến độ L30 — gộp vào đợt đo `U-97` + tinh chỉnh curve `U-74` sau khi xong L30.
5. **Thiếu BotBench bản mới ở 7 màn (`L6, L7, L9, L10, L12, L13, L14`):** Chạy trọn `U-97` (3 hồ sơ mù × 10 lượt) sau L30 để hoàn thiện đường cong đo thật trên Google Sheet trước khi chỉnh số hàng loạt.
