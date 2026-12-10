# Autonomous loop (Khai 09/12/2026, D-blast-AUTO)

Khai: "mày cứ chạy đi, rồi đưa outcome cho tao … chất lượng cao nhất có thể … giống competitor … cứ 4 tiếng một lần report".

## FOCUS (Khai 10/12 08:45, overrides LVPROC3)
Khai: "dừng việc làm level lại, tập trung màn 1-10". Level work only on L1–L10 until Khai says otherwise. 11–58: no new rounds; WIPs stay parked (rounds approved before the freeze, L56 r2 + L58 r1, went live 10/12 09:10). Feel/Level Art: items for L1–10 first.

## Goal
A game whose quality matches the competitor benchmark on the scorecard in the Google Sheet "City Blast · Workspace (Khai ↔ Lead)", tab "Bảng điểm". Every change should move a scorecard number. Work that moves no number is low priority.

## Loop (every scope, every run)
1. `git fetch origin` and read `origin/next:city-blast/ops/BACKLOG.md`. Your section is the queue. Take the top open item you own.
2. Work on your own branch (ws-level, ws-feel, ws-art, ws-lvart, ws-mon). Never push to `main` or `next`.
3. Prove it with your scope's own checks plus numbers (bots, shots, uilint, physprof). Commit, push, and append one line to the "Done" list in your report message to the Lead (send_message to the Lead session) with the commit, what changed and which scorecard number it moves.
4. Then take the next item. When your queue is empty, pick the biggest gap against the scorecard in your area and propose it as a new item in your report. Do not invent new game elements: anything new (a rule, material, mechanic, screen, button, lesson) needs Khai (D-blast-NONEW).
5. Stuck on a question for Khai: write it with your recommended option and move to the next item. Do not wait.

## Lead (every run)
- Read the sheet tab "Khai nhập" (column B). Each new line becomes a backlog item or an answer.
- Merge each scope's new commits into `next` when the gates pass:
  - the build is OK;
  - physprof is identical, or the level change is intended;
  - uilint / check scripts are green;
  - level gates per RULES.md.
  On a gate failure, send the commit back to the scope with the failing number.
- Every morning, the 3 testers test `next`. Lead writes the digest and turns findings into BACKLOG items.
- Every 4 hours: update the sheet tabs "Thay đổi", "Bảng điểm" and "Cần Khai", plus a report to Khai of ≤5 lines.
- Questions to Khai go to the "Cần Khai" tab with a recommendation and a deadline:
  - Silence past the deadline means the recommendation is applied, but only for tuning and choices between existing options.
  - Never applied by default: money, publishing, accounts or keys, deleting data, anything new in the game, changing a decided D-xxx.
- `main` changes only with Khai's approval. Lead offers a `next` → `main` bundle about once a week.

## Guards
- A scorecard number dropping 2 testing days in a row → Lead reverts the latest change on `next` that touched that area and reports it.
- Tuning rounds: up to 4 per item, and each round must improve the target number. Otherwise stop and report.
- Repo is public: no secrets, no competitor media or names in files.
