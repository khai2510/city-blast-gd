# Build 2027-01-02 12:07–13:1x — Claude (MERGED=24, gap Lead: đưa màn đã qua trạm Unity `san-sang.md` vào game; YIELD 13:09)

Unity `CityBlastU@8800f02d545ec9b8`, 6000.7.0f1. Đầu lượt `refresh_unity force` + compile: `scriptCompilationFailed` False, Console 0 lỗi; 0 cảnh báo trong `Assets/Scripts/` (18 cảnh báo analyzer `UAL0010/UAL0013` ở `Assets/Editor/` — McpWatchdog, LevelEditor, IconV5bStudio, V3ChromeGenerator — có từ trước, không phải file của lượt này). Cuối lượt: phiên Play sạch không chạy bench (mở L73, L28, L96): **Console 0 lỗi / 0 cảnh báo**, Edit mode. Save Editor sao lưu `/tmp/cbm/save-b0102c.txt` (1568 ký tự), `LivesConfig.On = false` trong các phiên bench, **trả save (trùng byte) và bật lại mạng** ở cuối. `m6gate.py` exit 0, Chặn: không có.

Cách đo (máy tải 9–19): `play.cs` mode `Y<probe>` theo `/tmp/cbm/solw/L<n>.txt` (kế hoạch của trạm, 1320×2868), `H…` lối rẻ tự tìm, `F` ở 1080×1920; `m6phys.cs` S + T; `u301blind.cs` noise 1, 6 × 3 vai. Tất cả qua loader reflection, mỗi bench một lượt, Play thật.

## 1. Kết quả từng màn (cổng skill cb-level-factory §3)

Vị trí lúc đo (có L50): 50 L50 · 51 L53 · 52 L54 · 54 L56 · 55 L57 · 56 L59 · 58 L65 · 60 L71 · 61 L73 · 62 L75 · 68 L95 · 69 L96. **Sau khi gỡ L50 (cuối lượt, `map` xác nhận):** 50 L53 · 51 L54 · 52 L55 · 53 L56 · 54 L57 · 55 L59 · 56 L61 · 57 L65 · 58 L69 · 59 L71 · 60 L73 · 61 L75 · 62 L78 · 63 L81 · 64 L85 · 65 L89 · 66 L91 · 67 L95 · 68 L96 (68 màn). Nhãn Khó / Siêu khó đọc từ JSON; nhịp theo vị trí vẫn chờ Lead chốt `Order` (U-258 bước 2).

| File | Bậc | sha | Lối rẻ đợt 1 (≤ 1/3 TNT), cao nhất | Lời giải 3/3 | Đứng yên 10 s (mối) | Khung 1080 / 1320 | m6phys S / T | Bot mù n1 (moi/thuong/gioi) | Kết |
|---|---|---|---|---|---|---|---|---|---|
| L50 The Curtain | Siêu khó | `c0b18d07` | 30.6 (Yw10, auto1-3) | 93.0 92.5 91.9 | 410 → 410 | x .205–.795 y .230–.842 / x .152–.848 y .240–.830 | OK(stood) / 0 0 | **10/18 (1/3/6), thêm 18: 10/18 → gộp 20/36 > 18** | **gỡ `47d69f0e`: quá dễ cho Siêu khó** |
| L53 Mill Court | Thường | `6e8c3d77` | 42.4 (Yw10, auto1-4) | 100 100 100 | 182 → 182 | x .092–.902 y .301–.730 / x .091–.904 y .343–.695 | OK(stood) / 3.2 3.2 | 18/18, đợt 1: 0 | **vào game** |
| L54 Twin Banks | Thường | `31f85e08` | 34.0 (Yw11, auto1-4, sat2b) | 88.1 99.4 86.3 | 234 → 234 | x .203–.797 y .205–.846 / x .143–.857 y .212–.843 | OK(tipped) / 19.3 0.0 **36.3** | 18/18, đợt 1: 0 | **vào game** (T để ý) |
| L56 Opera Steps | Thường | `76605162` | **77.8** (Yweb1 77.8 / 53.9 / 77.0: 0/3), còn lại ≤ 53.5 | 100 100 99.4 | 181 → 181 (0.05 %) | x .072–.900 y .256–.750 / x .071–.898 y .307–.712 | OK(stood) / 4.3 4.3 | 18/18, đợt 1: 0 | **vào game** |
| L57 Iron Exchange | Khó | `8cc2f66c` (mới) | 68.6 (Yw10, auto1-3) | 94.6 94.6 94.7 | 339 → 339 | x .264–.736 y .210–.832 / x .209–.791 y .211–.838 | OK(tipped) / 0 0 0 | **7/18 (0/2/5)**, dải Khó 6–11, đợt 1: 0 | **vào game** |
| L59 Red Cellar | Thường | `ed31f316` | 68.2 (Yw11, auto1-3) | 100 99.3 100 | 244 → 244 | x .097–.903 y .244–.782 / x .073–.927 y .281–.753 | OK(tipped) / 1.6 1.6 | 18/18, đợt 1: 0 | **vào game** |
| L65 Painter's Row | Thường | `43d3ef99` (mới) | 65.0 (Yw12, auto1-6) | 99.9 100 100 | 647 → 647 | x .115–.922 y .240–.781 / x .104–.924 y .292–.740 | OK(tipped) / 4.1 4.1 | 18/18, đợt 1: 0 | **vào game** |
| L71 Tailor Street | Thường | `d7e985e6` (mới) | 41.0 (Yw10, auto1-6) | 87.3 87.2 88.1 | 597 → 597 | x .070–.849 y .273–.717 / x .069–.852 y .322–.684 | OK(tipped) / 1.1 1.1 | 15/18 (6/5/4), đợt 1: 0 | **vào game** (lời giải sát) |
| L73 Fuse Alley | Thường | `71dda1b4` (mới) | 49.0 (Yw10, auto1-7) | 100 **85.1 86.8** | 144 → 144 | x .066–.934 y .305–.723 / x .066–.934 y .344–.692 | OK(tipped) / 4.5 4.5 | 18/18, đợt 1: 0 | **vào game** (lời giải sát) |
| L75 Student Yards | Thường | `e736c9e9` | **84.1** (Yauto3 84.1 / 83.5 / 54.5: 0/3; Yauto4 76.1 / 81.3 / 47.6: 0/3) | 100 99.9 99.6 | 789 → 789 (0.01 %) | x .066–.934 y .286–.758 / x .065–.934 y .329–.721 | OK(tipped) / **22.1** 0.6 0.6 | 18/18, đợt 1: 0 | **vào game** (lối rẻ sát) |
| L95 Festival Blocks | Thường | `a64cf4f2` | **80.7** (Yw10 79.3/79.1/78.9, auto1 79.6/80.7/79.8, auto2 79.6/35.2/79.2, auto3 78.4/79.2/78.6: đều 0/3) | 100 100 100 | 502 → 502 | x .084–.932 y .313–.751 / x .080–.933 y .350–.713 | OK(tipped) / 0.4 0.4 | 16/18 (4/6/6), đợt 1: 0 | **vào game** (lối rẻ sát) |
| L96 Hanging Gardens | Thường | `cf61f56b` | **82.4** (H125x4+16x3+18x3 82.4 / 34.1 / 36.0: 0/3; Yauto2 80.9 / 34.0 / 35.7: 0/3) | 93.5 92.4 93.0 | 771 → 771 (0.01 %) | x .085–.917 y .251–.856 / x .076–.927 y .294–.806 | NOSIDE (T, S, R: không có chân +x, như trạm) / 0.5 0.5 | 17/18 (5/6/6), đợt 1: 0 | **vào game** |

Đủ số: lối rẻ 102 lượt (43 đợt đầu, 42 đợt hai gồm lặp 3 lượt mọi lối 75–85 và lối trạm của 4 màn mới, 17 lối tự tìm H), lời giải 36, đứng yên 12, m6phys 41, bot 234 ván. Dòng gốc: `/tmp/cbm/out-b{1,2,3,4}.txt`, `m6phys-out-0102c.txt`, `u301blind-0102c*.txt`; bot ở `metrics/bots-*.csv` (build `u301-san-n1`, `u301-san-n1b`).

**L50 trượt:** Siêu khó cần 5–9/18. Hai bộ 18 ván ra 10/18 và 10/18 (vai gioi 12/12, thuong 6/12, moi 2/12), gộp 20/36, ngoài dải 10–18/36. Trạm từng ra 9/18. Hai lượt thắng ngay đợt 1 với 12/30 quả (> 1/3, không phạm luật đợt 1). Các phép khác đạt. Trả xưởng: làm khó bằng kết cấu cho vai thuong / gioi (đòn 12 quả mỗi đợt hạ được gần hết), không bớt TNT.

**Lối tự tìm (mode H, ngoài kế hoạch trạm):** L95 ba toà A/B/C: B + C (10 quả) 36.6, rải cả ba 63.6, A + B 32.3, C + B 36.5: C luôn còn ~11 khối lõi, nên mọi lối 10 quả dừng quanh 79–80 %. L75: ba biến thể của auto3 ra 49.4 / 33.1 / 30.9. L56: hai biến thể web1 ra 54.7 / 56.3. L96: R (92 khối) thỉnh thoảng đổ theo S khi đánh S đủ 6 quả (2/9 lượt, 80.9 và 82.4); khi R không đổ thì 32–36 %. Chưa lượt nào ≥ 85.

**Chỗ để ý cho tester / xưởng:** (1) L75 và L95 có lối 10 quả lên 80–84 %. Tester vai gioi có thể thắng đợt 1 nếu tìm đúng chỗ; nếu thấy thắng đợt 1 với ≤ 1/3 TNT thì gỡ. (2) L73 lời giải 85.1 / 86.8 và L71 87–88: thắng sát, tester cần đủ quả. (3) L54 T 36.3 (một quả trên cao, trạm cao nhất 27.0). (4) L96 S NOSIDE như trạm, ảnh giữa đợt thấy khối vườn đổ về phía bị nổ.

## 2. U-357 (PREP 11:2x, gộp ở lượt này)

| Commit | Việc | Kiểm | Kết |
|---|---|---|---|
| `685146b6` | (1) Play On 900: chạm dồn sau khi mua không đặt / bắn TNT | `u357.cs` mặc định: **34/35** — dòng trượt duy nhất là "one burst for the guard" ở `tight:10` (khe giữa hai khung 0.48 s > 0.45 s: máy chậm, bench dặn chạy lại); chạy lại `tight:10` ×2: **OK 18/18** (khe 0.43 s). Mọi job: 10 chạm → 0 TNT, 0 nổ, Plan, stock 3, hold đĩa 3; chặn tắt 0.46 s sau khung cuối; chạm sau đó đặt 1 TNT (stock 2); mở lại stock 30 + 3 = 33; job `rest` (ngón đặt sẵn) đạt | đạt |
| `6e325ebe` | (4) Home sau màn cuối: "Streak N" không kèm "+40" | `u357home.cs`: **OK 2** — vị trí 20 "Streak 2 · +40" + xu; sau màn cuối (69/69 lúc đo) "Streak 2", tắt xu, nút "New Levels Soon". Ảnh `mac-shots/u357/u357home-{normal,past}.jpg` + cắt 1:1 `*-pill-1to1.jpg`: chữ sắc, không răng cưa | đạt |
| `e30cf96a` | (3) bench `u357sky.cs` (chưa sửa code) | không chạy lượt này (YIELD) | — |

U-357(2) (Ball 0 %) và (3) (Strike L30): chưa đo, để lượt sau (kế hoạch ở `notes-claude.md` PREP 11:2x).

## 3. U-347 L28: rút lại, chưa đo

`316728cb` (đưa L28 mới vào lại) bị gỡ bằng `039b79dd` trước khi nhường: relay trả YIELD lúc 13:09, không kịp đo cũ / mới (kế hoạch PREP 08:2x bước 1–5). L28 về bản cũ (sha256 `a932ba111c68`, trùng `cg-good-20270102-105859`), mở đúng ở vị trí 27 (171 mối, khung 1320 x .143–.825 y .216–.854). PREP sau đưa lại bằng `git revert 039b79dd`.

## 4. Gỡ riêng được (đã thử như relay: `git apply -R` trên index tạm từ HEAD)

Từng commit một và cả 16 cùng lúc (mới tới cũ) đều OK: `039b79dd` `b17c1744` `71dda1b4` `d7e985e6` `43d3ef99` `8cc2f66c` `47d69f0e` `cf61f56b` `a64cf4f2` `e736c9e9` `ed31f316` `76605162` `31f85e08` `6e8c3d77` `6e325ebe` `685146b6`. Mỗi commit màn chỉ có `L<n>.json` + `.meta`. **Không REJECT** các cặp đã tự triệt tiêu: `c0b18d07` + `47d69f0e` (L50), `316728cb` + `039b79dd` (L28), `1c075ce5` + `9508e8ae` (L72, Lead gỡ).

## 5. Sự cố nhỏ trong lượt (đã sửa)

Lúc dọn bench cuối phiên đo, tôi lỡ gán `EditorApplication.update = null`, xoá mọi callback update của editor (gồm MCP và McpWatchdog). Đã `EditorUtility.RequestScriptReload()` ngoài Play: domain reload đăng ký lại đủ 21 callback (có `TransportCommandDispatcher.ProcessQueue`, `McpWatchdog.Tick`, `LevelEditorPlay.Tick`), MCP trả lời bình thường. Không đổi file nào. Lần sau chỉ gỡ đúng callback của bench (`update -= cb`, bench tự gỡ khi thoát Play).
