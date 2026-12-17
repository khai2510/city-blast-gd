#!/bin/bash
# dry-run.sh <bản sao repo> — chạy thử relay.sh với tác tử giả: PASS, FAIL, lấn vùng, đồ dở dang, STOP.
set -u
R="$1"; SRC="$(cd "$(dirname "$0")/.." && pwd)"
cd "$R" || exit 1
git config user.name dry; git config user.email dry@local
# đưa script đang viết vào bản sao (chưa commit ở repo thật)
cp "$SRC"/relay.sh "$SRC"/backup.sh "$SRC"/prompt-*.md "$SRC"/mcp-claude.json unity/.loop/
mkdir -p unity/.loop/test; cp "$SRC"/test/dry-agent.sh unity/.loop/test/
grep -q 'unity/.loop/run/' .gitignore || echo 'unity/.loop/run/' >> .gitignore
git add -A; git commit -qm "dry: setup"
echo "// việc dở của Khai" >> unity/CityBlastU/Packages/manifest.json     # giả lập manifest.json chưa commit
export RELAY_REPO="$R" RELAY_NO_CLOCK=1 RELAY_NO_MCP=1 RELAY_TURN_SEC=60 DRY_PLAN="$R/unity/.loop/run/plan"
export RELAY_AGENT_CLAUDE="$R/unity/.loop/test/dry-agent.sh" RELAY_AGENT_GEMINI="$R/unity/.loop/test/dry-agent.sh"
mkdir -p unity/.loop/run; rm -f unity/.loop/run/last
ok=0; bad=0
chk(){ if eval "$2"; then echo "  ✔ $1"; ok=$((ok+1)); else echo "  ✘ $1"; bad=$((bad+1)); fi; }
st(){ sed -n "s/^- $1: \([^ #]*\).*/\1/p" unity/.loop/STATE.md | head -1; }
turn(){ echo "$1" > "$DRY_PLAN"; bash unity/.loop/relay.sh once; }

echo "== 1. PASS: Claude làm, Gemini chấm PASS"
turn build-claude
B=$(st commit_awaiting_verdict)
chk "sau lượt Claude: commit $B chờ Gemini chấm" '[ "$B" != none ] && [ "$(st awaiting_author)" = claude ]'
turn pass
chk "STATE hết chờ, last_verdict=PASS" '[ "$(st commit_awaiting_verdict)" = none ] && [ "$(st last_verdict)" = PASS ]'
chk "có tag cg-good" 'git tag -l "cg-good-*" | grep -q .'
chk "commit $B đã lên remote ws-unity" 'git --git-dir=../remote.git merge-base --is-ancestor $B ws-unity'
chk "manifest.json vẫn dở, không bị đụng" 'git diff --quiet -- unity/CityBlastU/Packages/manifest.json; [ $? -eq 1 ]'

echo "== 2. FAIL: Gemini làm art, Claude chấm FAIL"
before=$(git rev-parse HEAD); remote_before=$(git --git-dir=../remote.git rev-parse ws-unity)
echo claude > unity/.loop/run/last
turn build-gemini
B=$(st commit_awaiting_verdict)
chk "sau lượt Gemini: commit $B chờ Claude chấm" '[ "$(st awaiting_author)" = gemini ]'
turn fail
chk "commit $B đã bị bỏ khỏi ws-unity" '! git merge-base --is-ancestor $B HEAD'
chk "Fx.cs về như trước lượt" 'git diff --quiet $before HEAD -- unity/CityBlastU/Assets/Scripts/Fx.cs'
chk "report FAIL vẫn được giữ" 'grep -rl "VERDICT: FAIL" unity/.loop/reports/ | grep -q .'
chk "DAILY ghi revert" 'grep -q "revert" unity/.loop/DAILY.md'
chk "không push gì" '[ "$(git --git-dir=../remote.git rev-parse ws-unity)" = "$remote_before" ]'
chk "consecutive_fails=1" '[ "$(st consecutive_fails)" = 1 ]'
chk "manifest.json vẫn dở" 'git diff --quiet -- unity/CityBlastU/Packages/manifest.json; [ $? -eq 1 ]'

echo "== 3. Lấn vùng: Gemini sửa Sim.cs (gameplay)"
before=$(git rev-parse HEAD)
echo claude > unity/.loop/run/last
turn violate
chk "Sim.cs được trả về" 'git diff --quiet $before HEAD -- unity/CityBlastU/Assets/Scripts/Sim.cs'
chk "DAILY ghi gemini-violation" 'grep -q "gemini-violation" unity/.loop/DAILY.md'
chk "consecutive_fails=2" '[ "$(st consecutive_fails)" = 2 ]'

echo "== 4. Đồ dở dang: Gemini sửa Fx.cs mà không commit"
echo claude > unity/.loop/run/last
turn leftover
chk "Fx.cs sạch lại trong cây" 'git diff --quiet -- unity/CityBlastU/Assets/Scripts/Fx.cs'
chk "bản vá được cất vào run/leftovers" 'find unity/.loop/run/leftovers -name "Fx.cs.patch" | grep -q .'

echo "== 4b. Claude dùng git commit -a, vơ cả manifest.json đang dở"
echo gemini > unity/.loop/run/last; before=$(git rev-parse HEAD)
turn commit-all
chk "commit bị trả về (manifest.json không được commit)" '[ "$(st commit_awaiting_verdict)" = none ] && git diff --quiet $before HEAD -- unity/CityBlastU/Packages/manifest.json'
chk "manifest.json vẫn còn đúng phần dở của Khai" 'grep -q "việc dở của Khai" unity/CityBlastU/Packages/manifest.json'

echo "== 5. STOP: có file STOP thì bỏ lượt"
touch unity/.loop/STOP; before=$(git rev-parse HEAD)
echo build-claude > "$DRY_PLAN"; bash unity/.loop/relay.sh once; rc=$?
chk "relay thoát mã 2 (STOP), không gọi agent" '[ $rc -eq 2 ] && [ "$(cat $DRY_PLAN)" = build-claude ]'
chk "không có commit mới" '[ "$(git rev-parse HEAD)" = "$before" ]'
rm -f unity/.loop/STOP

echo "== 6. 3 lần FAIL liên tiếp → tự tạo STOP"
echo claude > unity/.loop/run/last
turn violate
chk "consecutive_fails≥3 và có STOP" '[ "$(st consecutive_fails)" -ge 3 ] && [ -f unity/.loop/STOP ]'

echo "== 7. Vé Antigravity: chưa tới lượt thì automation chỉ thấy SKIP"
rm -f unity/.loop/STOP
out=$(bash unity/.loop/relay.sh gemini-poll)
chk "gemini-poll khi không có vé → SKIP" '[ "${out%%:*}" = SKIP ]'

echo "== 8. Vé Antigravity: nhận vé, làm art, báo xong"
st_set_none(){ sed -i '' "s|^- $1: [^#]*|- $1: none   |" unity/.loop/STATE.md; }
st_set_none commit_awaiting_verdict; st_set_none awaiting_author; sed -i '' "s|^- consecutive_fails: [^#]*|- consecutive_fails: 0   |" unity/.loop/STATE.md
git commit -qm "dry: reset state" -- unity/.loop/STATE.md
echo claude > unity/.loop/run/last
( unset RELAY_AGENT_GEMINI; RELAY_POLL_SEC=1 RELAY_PICKUP_SEC=30 bash unity/.loop/relay.sh once ) & rp=$!
go=""; for i in $(seq 1 20); do sleep 1; o=$(bash unity/.loop/relay.sh gemini-poll); case "$o" in GO*) go="$o"; break;; esac; done
chk "automation nhận được GO kèm vai build" 'echo "$go" | grep -q "^GO ROLE=build"'
o2=$(bash unity/.loop/relay.sh gemini-poll)
chk "lần kiểm thứ hai trong lúc đang làm → SKIP (không chạy 2 hội thoại)" '[ "${o2%%:*}" = SKIP ]'
echo build-gemini > "$DRY_PLAN"; AGENT=gemini ROLE=build SUBJECT=- bash unity/.loop/test/dry-agent.sh >/dev/null
bash unity/.loop/relay.sh gemini-done >/dev/null
wait $rp
chk "relay thấy báo xong và đưa commit art vào hàng chờ chấm" '[ "$(st awaiting_author)" = gemini ]'
chk "vé đã được dọn" '[ ! -f unity/.loop/run/gemini-turn ]'

echo "== 9. Vé Antigravity: không ai nhận vé (app tắt)"
st_set_none commit_awaiting_verdict; st_set_none awaiting_author; git commit -qm "dry: reset state" -- unity/.loop/STATE.md
echo claude > unity/.loop/run/last; before=$(git rev-parse HEAD)
( unset RELAY_AGENT_GEMINI; RELAY_POLL_SEC=1 RELAY_PICKUP_SEC=3 bash unity/.loop/relay.sh once )
chk "DAILY ghi skip vì không nhận vé" 'tail -2 unity/.loop/DAILY.md | grep -q "không nhận vé"'
chk "không còn vé treo, không có commit code" '[ ! -f unity/.loop/run/gemini-turn ] && git diff --quiet $before HEAD -- unity/CityBlastU'

echo; echo "Kết quả: $ok đạt, $bad trượt"
echo "--- DAILY (cuối) ---"; tail -12 unity/.loop/DAILY.md
echo "--- git log ---"; git log --oneline -14
[ $bad -eq 0 ]
