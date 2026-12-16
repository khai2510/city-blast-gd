---
name: city-blast-hard-level
description: Thiết kế, dựng và kiểm một màn khó (hard / super hard) cho game City Blast theo cách Mac đã làm H1–H5 (Five Eaves, Watch Keep, Grand Stage, Canal Row, Glass Spine). Dùng khi được nhờ làm màn khó mới, sửa hoặc đánh giá một màn khó, nghĩ ý tưởng công trình cho màn, chọn cơ chế độ khó (drop7, layer7, hit7, dom7, keep6, tip), hoặc chấm một màn có đạt chuẩn không. Use when designing, building, testing or reviewing a City Blast hard level, or developing a building concept for one.
---

# City Blast: làm một màn khó

Skill này là cách Mac đã làm 6 màn khó H1–H6 (20/11–13/12/2026): **cách nghĩ ý tưởng, cách dựng, và tiêu chí chấm.**
- Repo: `khai2510/city-blast-gd`, thư mục `city-blast/`.
- Mac chỉ **làm** màn khó, gọi bằng mã H1, H2…
- Vị trí màn trong game do Agents-Game quyết định. Bản chính W6863 chỉ Agents-Game đăng, và chỉ khi Khai OK.

## Tư tưởng cốt lõi

Một màn khó **dạy người chơi một kỹ năng**. Khó vì phải nghĩ, không phải vì tốn nhiều bom. Câu chuyện chung của cả gói: **nổ từ từ, mỗi lần nổ có mục đích.** Mỗi màn thêm một lý do vì sao phải từ từ.

Không bao giờ được thắng bằng:
- **1 quả bom**;
- **dồn hết bom vào chân**;
- **đặt hết bom rồi bấm BLAST một lần**.

Phải có:
- **khoảnh khắc nhận ra**: người chơi tự thấy, không có mũi tên hay câu nhắc;
- **khoảnh khắc wow**: một chuỗi phản ứng, đầu vào nhỏ ra kết quả lớn;
- toà vẫn phải **đổ** được (cảm giác đổ toà là cái hay của game);
- hình ảnh ngang L32 "Sky Saucer".

## Quy trình (mỗi màn một lượt, xong màn nào gửi Khai màn đó)

0. **Chuẩn bị:** `git pull --rebase`. Đọc `city-blast/CLAUDE.md`, `LEARNINGS.md` (hết), `levels-gd/LEVEL-PROCESS.md`, `levels-gd/HERO-PROCESS.md`, `levels-gd/STANDARD-1204.md`. Tra nhanh hàm hay cơ chế: `node city-blast/graph/q.js <từ khoá>`.
1. **Ý tưởng và spec** (`levels-gd/Hxx/1-GD-SPEC.md`). Bắt đầu từ **bài học một câu**, rồi mới chọn công trình, kết cấu và vai từng toà. **Đọc danh sách công trình đã có trong game trước khi đề xuất**, đưa Khai chọn 3 phương án không trùng loại công trình. Chi tiết: [references/ideation.md](references/ideation.md).
2. **Bản vẽ Figma**: mặt đứng đúng tỷ lệ, bảng vai trò, bảng "vì sao không thắng một lượt", mặt bằng có hướng đổ. Chụp ảnh lưu `Hxx/<tên>-fig.png`.
3. **Dựng trong game**: builder riêng `g7…` trong `pipeline7/engine.js`, rồi `make-level.mjs` → `level.json`. Chi tiết và các bẫy: [references/build-and-test.md](references/build-and-test.md).
4. **Kiểm bằng tester** (`pipeline7/run.mjs`, cộng bài riêng của màn) và bằng mắt (ảnh mở màn, cận cảnh). Tiêu chí chấm: [references/criteria.md](references/criteria.md).
5. **Gửi Khai**: link test `CDNLd5gsjLaTaPGT7W4pes` (Mac đăng), kèm ảnh mở màn, ảnh sau đợt nổ đầu, bản vẽ Figma, bảng số đo. Viết `Hxx-SUMMARY.md`, ghi bài học mới vào cuối mục liên quan trong `LEARNINGS.md`. Cảm nhận của Khai khi chơi là vòng cuối; ngân sách TNT chỉnh sau vòng này.

Sáu màn đã làm, mỗi màn: bài học, cơ chế, chuỗi wow, số đo, lỗi gặp. Xem [references/cases.md](references/cases.md). Đọc trước khi bắt đầu màn mới, để không lặp bài học và không lặp lỗi.

## Luật cứng (không được vi phạm)

- **Không gợi ý**: không mũi tên, không câu nhắc lúc mở màn, không toast chỉ chỗ. Chỉ có câu báo khi thua: ≤ 9 chữ, nói nguyên tắc.
- **Lấy cảm hứng, không sao chép** công trình thật: không tên thật, logo, chi tiết nhận diện, tỷ lệ chính xác. Không trùng landmark đã có trong game.
- **Mỗi toà phụ một vai**; không có toà nào chỉ để lấp chỗ. Toà phụ cùng chuẩn với toà chính.
- **Bố cục có trật tự**: một trục, đối xứng, mép thẳng hàng, nhịp đều. Không đặt "cho vừa chỗ trống".
- Một gate trượt thì **dựng lại**, không ghi chú cho qua (Khai 04/12: "đợt này rất hời hợt").
- Khai đã quyết điều gì về một màn thì **không tự sửa lại** khi chưa được yêu cầu (21/11: H4, H5 giữ bản 20/11).
- Không chạy 2 Chrome headless cùng lúc. Không force-push. Không sửa file thuộc phần Agents-Game (`OWNERS.md`); cần họ làm gì thì ghi `SYNC.md`.
