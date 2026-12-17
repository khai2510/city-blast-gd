#!/bin/bash
# relay.sh — guồng tiếp sức Claude <-> Gemini trên ws-unity (LOOP-CG §3, Khai 17/12).
# Một bên xong lượt thì bên kia vào ngay; không chia giờ. Script quyết gate, không phải AI.
#
#   relay.sh              chạy mãi (launchd giữ cho nó sống)
#   relay.sh once         chạy đúng 1 lượt rồi thoát
#
# Biến môi trường để chạy thử (dry-run), không dùng khi chạy thật:
#   RELAY_REPO            repo khác (bản sao để thử)
#   RELAY_AGENT_CLAUDE    lệnh thay cho claude -p   (nhận ROLE/SUBJECT qua env)
#   RELAY_AGENT_GEMINI    lệnh thay cho gemini -p
#   RELAY_NO_CLOCK=1      bỏ khung nghỉ 07-08 và backup
#   RELAY_NO_MCP=1        bỏ kiểm cổng 8080
#   RELAY_TURN_SEC        hạn một lượt (mặc định 3000 = 50 phút)
#   RELAY_PICKUP_SEC      Antigravity phải nhận vé trong chừng này giây (mặc định 1200 = 20 phút)
#
# Lượt Gemini chạy trong Antigravity (không có CLI gọi được từ ngoài): relay.sh ghi vé run/gemini-turn rồi chờ.
# Automation của Antigravity (mỗi 15 phút) chạy "relay.sh gemini-poll": có vé → in GO + vai, không → SKIP.
# Gemini làm xong chạy "relay.sh gemini-done". relay.sh thấy done → gate như lượt thường.
set -u

HERE="$(cd "$(dirname "$0")" && pwd)"
REPO="${RELAY_REPO:-$(cd "$HERE/../.." && pwd)}"
LOOP="$REPO/unity/.loop"
RUN="$LOOP/run"                       # không commit (.gitignore)
TURN_SEC="${RELAY_TURN_SEC:-3000}"
PICKUP_SEC="${RELAY_PICKUP_SEC:-1200}"
BRANCH=ws-unity
MAX_FAILS=3
export PATH="$HOME/.local/bin:/opt/homebrew/bin:/usr/local/bin:/usr/bin:/bin:/usr/sbin:/sbin"

mkdir -p "$RUN"
cd "$REPO" || exit 1

ts()   { date +%Y%m%d-%H%M%S; }
now()  { date '+%Y-%m-%d %H:%M'; }
log()  { echo "$(now) $*" >> "$RUN/relay.log"; }
LAST_RESULT=""
daily(){ LAST_RESULT="$3"; echo "$(now) | $1 | $2 | $3 | $4" >> "$LOOP/DAILY.md"; }   # ai | id | kết quả | 1 câu
review(){ echo "- $(now) relay: $*" >> "$LOOP/NEEDS_REVIEW.md"; }

# ---------- STATE.md (script giữ, dạng "- key: value") ----------
st_get(){ sed -n "s/^- $1: \([^ #]*\).*/\1/p" "$LOOP/STATE.md" | head -1; }
st_set(){
  if grep -q "^- $1:" "$LOOP/STATE.md"; then
    sed -i '' "s|^- $1: [^#]*|- $1: $2   |" "$LOOP/STATE.md"
  else echo "- $1: $2" >> "$LOOP/STATE.md"; fi
}

# ---------- vùng file (LOOP-CG §2b) ----------
A=unity/CityBlastU/Assets
LOOPDOCS="unity/.loop/reports/ unity/.loop/DAILY.md unity/.loop/QUEUE.md unity/.loop/handoff.md unity/.loop/NEEDS_REVIEW.md unity/.loop/STATE.md unity/mac-shots/"
ART="$A/Resources/UI/ $A/Resources/Home/ $A/Resources/Cards/ $A/Resources/Fonts/ $A/Resources/Shaders/ $A/Editor/ $A/Scripts/CityBackdrop.cs $A/Scripts/Fx.cs $A/Scripts/UIKit.cs $A/Scripts/CameraRig.cs"
SHARED="$A/Scripts/Hud.cs $A/Scripts/Screens.cs $A/Scripts/Overlays.cs"
# cấm mọi agent: script/config/prompt của guồng, quyền, settings, packages, luật
FORBID="unity/.loop/relay.sh unity/.loop/backup.sh unity/.loop/config unity/.loop/mcp-claude.json unity/.loop/prompt- unity/.loop/launchd/ unity/.loop/test/ .claude/ .gitignore unity/CityBlastU/ProjectSettings/ unity/CityBlastU/Packages/ GEMINI.md city-blast/"

in_list(){ local f="$1" p; shift; for p in $*; do case "$f" in "$p"*) return 0;; esac; done; return 1; }

# allowed <agent> <role> <file>
allowed(){
  local who="$1" role="$2" f="$3"
  in_list "$f" $FORBID && return 1
  in_list "$f" $LOOPDOCS "unity/.loop/notes-$who.md" && return 0
  [ "$role" = test ] && return 1                      # lượt test chỉ ghi report/ảnh/ghi chú
  if [ "$who" = gemini ]; then in_list "$f" $ART $SHARED; return $?; fi
  case "$f" in unity/CityBlastU/Assets/*|unity/*.md) return 0;; esac   # claude: gameplay (+art nếu việc ghi rõ)
  return 1
}

# ---------- khoá ----------
lock(){
  if mkdir "$RUN/lock" 2>/dev/null; then echo $$ > "$RUN/lock/pid"; return 0; fi
  local pid; pid=$(cat "$RUN/lock/pid" 2>/dev/null)
  if [ -n "$pid" ] && kill -0 "$pid" 2>/dev/null; then return 1; fi
  rm -rf "$RUN/lock"; mkdir "$RUN/lock" && echo $$ > "$RUN/lock/pid"
}
unlock(){ rm -rf "$RUN/lock"; }

# ---------- chạy có hạn giờ (macOS không có timeout) ----------
run_limited(){   # run_limited <giây> <logfile> cmd...
  local secs="$1" out="$2"; shift 2
  perl -e 'setpgrp(0,0); exec @ARGV' "$@" >> "$out" 2>&1 &
  local pid=$!
  ( sleep "$secs"; kill -TERM -"$pid" 2>/dev/null; sleep 30; kill -KILL -"$pid" 2>/dev/null ) &
  local dog=$!
  wait "$pid"; local rc=$?
  kill "$dog" 2>/dev/null; wait "$dog" 2>/dev/null
  return $rc
}

# ---------- dọn đồ chưa commit agent để lại ----------
# Không stash, không xoá mất: lưu patch + file mới vào run/leftovers rồi trả cây về như trước lượt.
PRE_DIRTY=""
snapshot_dirty(){
  local f; PRE_DIRTY=$(git status --porcelain | cut -c4- | grep -v '^unity/.loop/')
  rm -rf "$RUN/predirty"; mkdir -p "$RUN/predirty"
  for f in $PRE_DIRTY; do [ -f "$f" ] && mkdir -p "$RUN/predirty/$(dirname "$f")" && cp "$f" "$RUN/predirty/$f"; done
}
restore_predirty(){   # trả lại đúng nội dung việc dở của Khai
  local f; for f in $PRE_DIRTY; do [ -f "$RUN/predirty/$f" ] && cp "$RUN/predirty/$f" "$f"; done
}
sweep_leftovers(){
  local tag="$1" dir f n=0 list
  list=$(git status --porcelain | cut -c4-)
  dir="$RUN/leftovers/$tag"
  for f in $list; do
    echo "$PRE_DIRTY" | grep -qxF "$f" && continue     # bẩn từ trước lượt (manifest.json…): không đụng
    case "$f" in unity/.loop/run/*|unity/.loop/DAILY.md|unity/.loop/NEEDS_REVIEW.md|unity/.loop/STATE.md) continue;; esac
    mkdir -p "$dir/$(dirname "$f")"; n=$((n+1))
    if git ls-files --error-unmatch "$f" >/dev/null 2>&1; then
      git diff -- "$f" > "$dir/$f.patch"; git checkout -q -- "$f"
    else
      mv "$f" "$dir/$f"
    fi
  done
  [ $n -gt 0 ] && log "leftovers: $n file -> $dir"
  echo $n
}

DOCS="unity/.loop/DAILY.md unity/.loop/NEEDS_REVIEW.md unity/.loop/STATE.md"
# reset --keep về <đích> nhưng giữ nguyên bản đang có của DAILY/NEEDS_REVIEW/STATE (nhật ký không bị cuốn theo revert)
reset_keep_docs(){
  local tgt="$1" d f; d="$RUN/docs-$$"; mkdir -p "$d"
  for f in $DOCS; do cp "$f" "$d/$(basename "$f")"; git checkout -q HEAD -- "$f" 2>/dev/null; done
  git reset -q --keep "$tgt" || { log "reset --keep $tgt lỗi"; review "không trả về được $tgt (cây đang bẩn?), dừng"; touch "$LOOP/STOP"; }
  for f in $DOCS; do cp "$d/$(basename "$f")" "$f"; done; rm -rf "$d"
}
commit_docs(){   # commit nhật ký nếu có đổi
  git diff --quiet -- $DOCS || git commit -q -m "${1:-loop: nhật ký}" -- $DOCS
}

push_good(){
  git fetch -q origin 2>>"$RUN/relay.log" || { review "fetch lỗi, chưa push"; return 1; }
  if git rev-parse -q --verify "origin/$BRANCH" >/dev/null && ! git merge-base --is-ancestor "origin/$BRANCH" HEAD; then
    review "origin/$BRANCH có commit mới không có ở máy, chưa push (cần rebase tay)"; return 1
  fi
  GIT_TERMINAL_PROMPT=0 git push -q origin "HEAD:$BRANCH" 2>>"$RUN/relay.log" || { review "push lỗi (đăng nhập GitHub?), commit vẫn ở máy"; return 1; }
  log "pushed $(git rev-parse --short HEAD)"
}

agent_cmd(){
  if [ "$1" = claude ]; then
    if [ -n "${RELAY_AGENT_CLAUDE:-}" ]; then echo "$RELAY_AGENT_CLAUDE"; return; fi
    echo "claude -p @PROMPT@ --max-turns 400 --strict-mcp-config --mcp-config $LOOP/mcp-claude.json --permission-mode acceptEdits --allowedTools Bash Read Edit Write Glob Grep mcp__UnityMCP --disallowedTools Bash(git@push:*) Bash(git@reset:*) Bash(git@stash:*) Bash(git@tag:*) Bash(git@checkout@main:*) Bash(rm@-rf:*)"
  else
    if [ -n "${RELAY_AGENT_GEMINI:-}" ]; then echo "$RELAY_AGENT_GEMINI"; return; fi
    echo "gemini -p @PROMPT@ --approval-mode yolo"
  fi
}

can_run(){   # lý do không chạy được, rỗng = chạy được
  local who="$1" until
  until=$(cat "$RUN/cooldown-$who" 2>/dev/null || echo 0)
  [ "$(date +%s)" -lt "$until" ] && { echo "nghỉ tới $(date -r "$until" +%H:%M) (hạn mức)"; return; }
  if [ -z "${RELAY_NO_MCP:-}" ]; then
    nc -z 127.0.0.1 8080 2>/dev/null || { echo "mcp-down (cổng 8080 đóng)"; return; }
    grep -q 'mcp-down' "$RUN/mcp-flag" 2>/dev/null && { echo "mcp-down (Claude báo)"; return; }
  fi
}

# ---------- vé lượt cho Antigravity ----------
T="$RUN/gemini-turn"
ticket_wait(){   # 0 = Gemini báo xong, 3 = không ai nhận vé, 4 = quá hạn lượt
  local role="$1" subject="$2" pre="$3" stamp="$4" t0 started=""
  rm -f "$T".started "$T".done
  printf 'ROLE=%s SUBJECT=%s PRE=%s STAMP=%s DEADLINE=%s\n' "$role" "$subject" "$pre" "$stamp" \
    "$(date -r $(( $(date +%s) + PICKUP_SEC + TURN_SEC )) +%H:%M)" > "$T"
  log "gemini: ghi vé $role $subject, chờ Antigravity"
  t0=$(date +%s)
  while :; do
    sleep "${RELAY_POLL_SEC:-15}"
    [ -f "$T.done" ] && { log "gemini: báo xong"; rm -f "$T" "$T".started "$T".done; return 0; }
    if [ -f "$T.started" ]; then
      [ -z "$started" ] && { started=$(cat "$T.started"); log "gemini: Antigravity nhận vé"; }
      if [ $(( $(date +%s) - started )) -gt "$TURN_SEC" ]; then
        log "gemini: quá hạn lượt"; rm -f "$T" "$T".started; daily gemini - note "quá hạn $((TURN_SEC/60)) phút, chấm phần đã commit"; return 4
      fi
    elif [ $(( $(date +%s) - t0 )) -gt "$PICKUP_SEC" ]; then
      rm -f "$T"; return 3
    fi
  done
}
gemini_poll(){   # chạy bởi automation Antigravity
  if [ -f "$LOOP/STOP" ] || [ ! -f "$T" ] || [ -f "$T.started" ]; then echo "SKIP: chưa tới lượt Gemini. Dừng hội thoại, không làm gì thêm."; return 0; fi
  date +%s > "$T.started"
  local line dl; line=$(cat "$T"); dl=$(echo "$line" | sed -n 's/.*DEADLINE=\([0-9:]*\).*/\1/p')
  dl=$(date -r $(( $(date +%s) + TURN_SEC - 300 )) +%H:%M)
  echo "GO $line"
  echo "Tới lượt bạn. Làm theo unity/.loop/prompt-gemini.md với vai trên, xong trước $dl."
  echo "Cuối lượt (kể cả khi bỏ lượt): commit mọi thay đổi, rồi chạy: bash unity/.loop/relay.sh gemini-done"
}
gemini_done(){ [ -f "$T" ] || { echo "không có vé đang chạy"; return 0; }; touch "$T.done"; echo "OK: đã báo relay.sh, lượt Gemini kết thúc."; }

# ---------- một lượt ----------
turn(){
  local who="$1" role subject pre awaiting author stamp rc reason n files f bad="" newcode
  stamp="$(ts)-$$-$RANDOM"
  [ "$(git rev-parse --abbrev-ref HEAD)" = "$BRANCH" ] || { review "đang ở nhánh $(git rev-parse --abbrev-ref HEAD), không phải $BRANCH: dừng"; touch "$LOOP/STOP"; return; }

  awaiting=$(st_get commit_awaiting_verdict); author=$(st_get awaiting_author)
  if [ -n "$awaiting" ] && [ "$awaiting" != none ]; then
    if [ "$author" = "$who" ]; then daily "$who" - skip "commit $awaiting đang chờ bên kia chấm"; return; fi
    role=test; subject="$awaiting"
  else
    role=build; subject=-
  fi

  [ "$who" = claude ] && rm -f "$RUN/mcp-flag"        # Claude kiểm lại MCP mỗi lượt
  reason=$(can_run "$who")
  if [ -n "$reason" ]; then daily "$who" - skip "$reason"; log "$who skip: $reason"; return; fi

  pre="cg-pre-$stamp"; git tag "$pre"
  snapshot_dirty
  log "$who $role subject=$subject pre=$pre"

  if [ "$who" = gemini ] && [ -z "${RELAY_AGENT_GEMINI:-}" ]; then
    ticket_wait "$role" "$subject" "$pre" "$stamp"; rc=$?
    if [ $rc -eq 3 ]; then
      daily gemini - skip "Antigravity không nhận vé trong $((PICKUP_SEC/60)) phút (app tắt / máy ngủ / automation tắt?)"
      git tag -d "$pre" >/dev/null; return
    fi
  else
  local prompt cmd
  prompt="ROLE=$role SUBJECT=$subject PRE=$pre. $(cat "$LOOP/prompt-$who.md")"
  cmd=$(agent_cmd "$who")
  # shellcheck disable=SC2086
  set -- $cmd
  local argv=() a; for a in "$@"; do if [ "$a" = @PROMPT@ ]; then argv+=("$prompt"); else argv+=("${a//@/ }"); fi; done
  ROLE=$role SUBJECT=$subject PRE=$pre AGENT=$who run_limited "$TURN_SEC" "$RUN/$who-$stamp.log" "${argv[@]}"
  rc=$?
  if grep -qiE 'usage limit|rate limit|quota|RESOURCE_EXHAUSTED|429' "$RUN/$who-$stamp.log"; then
    echo $(( $(date +%s) + 1800 )) > "$RUN/cooldown-$who"; log "$who hết hạn mức, nghỉ 30 phút"
  fi
  [ $rc -ne 0 ] && log "$who rc=$rc"
  fi

  n=$(sweep_leftovers "$stamp-$who")
  [ "$n" -gt 0 ] && daily "$who" - note "$n file chưa commit, cất vào run/leftovers/$stamp-$who"

  # gate 4: vùng file
  files=$(git diff --name-only "$pre" HEAD)
  for f in $files; do
    if echo "$PRE_DIRTY" | grep -qxF "$f" || ! allowed "$who" "$role" "$f"; then bad="$bad $f"; fi
  done
  if [ -n "$bad" ]; then
    reset_keep_docs "$pre"; restore_predirty
    daily "$who" - revert "${who}-violation:$bad"; review "$who sửa ngoài vùng ($role):$bad → đã trả về $pre"
    fail_count "$who"; git tag -d "$pre" >/dev/null; return
  fi

  if [ "$role" = test ]; then gate_verdict "$who" "$pre" "$stamp"; git tag -d "$pre" >/dev/null; return; fi

  # lượt build: có commit code mới không?
  newcode=""
  for f in $files; do in_list "$f" $LOOPDOCS "unity/.loop/notes-" || newcode=1; done
  if [ -n "$newcode" ]; then
    st_set commit_awaiting_verdict "$(git rev-parse --short HEAD)"
    st_set awaiting_author "$who"
    st_set awaiting_pre "$pre"
    daily "$who" "$(git log -1 --format=%s | sed -n 's/.*\[\(U-[^]]*\)\].*/\1/p')" done "$(git log -1 --format=%s | cut -c1-90)"
    commit_docs "loop: $who build $(git rev-parse --short HEAD) chờ chấm"
    log "$who build -> awaiting"       # giữ tag pre cho lần revert
  else
    daily "$who" - idle "không có commit code"
    git tag -d "$pre" >/dev/null
  fi
}

gate_verdict(){
  local who="$1" pre="$2" stamp="$3" rep v bpre save
  rep=$(git diff --name-only --diff-filter=A "$pre" HEAD -- unity/.loop/reports/ | grep '/test-.*\.md$' | tail -1)
  if [ -z "$rep" ]; then daily "$who" - skip "lượt test không ra report"; return; fi
  v=$(head -1 "$rep" | tr -d '\r')
  bpre=$(st_get awaiting_pre)
  case "$v" in
    "VERDICT: PASS")
      st_set commit_awaiting_verdict none; st_set awaiting_author none; st_set awaiting_pre none
      st_set last_verdict PASS; st_set last_good_tag "cg-good-$stamp"; st_set consecutive_fails 0
      daily "$who" "$(st_get last_good_tag)" pass "chấm PASS ($rep)"
      commit_docs "loop: $who chấm PASS, tag cg-good-$stamp"
      git tag "cg-good-$stamp"
      [ -n "$bpre" ] && [ "$bpre" != none ] && git tag -d "$bpre" >/dev/null 2>&1
      push_good ;;
    "VERDICT: FAIL")
      # giữ report + ảnh của lượt test, bỏ commit bị chấm trượt
      save="$RUN/save-$stamp"; mkdir -p "$save"
      git diff --name-only "$pre" HEAD -- unity/.loop/reports/ unity/mac-shots/ unity/.loop/notes-$who.md | while read -r f; do
        mkdir -p "$save/$(dirname "$f")"; cp "$f" "$save/$f"; done
      reset_keep_docs "$bpre"; restore_predirty
      (cd "$save" && find . -type f) | while read -r f; do mkdir -p "$(dirname "$f")"; cp "$save/$f" "$f"; git add "$f"; done
      st_set commit_awaiting_verdict none; st_set awaiting_author none; st_set awaiting_pre none
      st_set last_verdict FAIL
      daily "$who" - revert "chấm FAIL ($rep), trả về $bpre"
      git add -- $DOCS; git commit -q -m "loop: $who chấm FAIL, trả về $bpre"
      git tag -d "$bpre" >/dev/null 2>&1
      fail_count "$who" ;;
    *) daily "$who" - skip "report $rep không có dòng VERDICT ở đầu" ;;
  esac
}

fail_count(){
  local c; c=$(( $(st_get consecutive_fails) + 1 )); st_set consecutive_fails "$c"
  if [ "$c" -ge "$MAX_FAILS" ]; then touch "$LOOP/STOP"; review "$c lượt FAIL liên tiếp → tạo STOP, cần Khai xem"; fi
}

next_agent(){   # ai đi lượt sau
  local awaiting author last
  awaiting=$(st_get commit_awaiting_verdict); author=$(st_get awaiting_author)
  if [ -n "$awaiting" ] && [ "$awaiting" != none ]; then [ "$author" = claude ] && echo gemini || echo claude; return; fi
  last=$(cat "$RUN/last" 2>/dev/null)
  [ "$last" = claude ] && echo gemini || echo claude
}

human_window(){   # 06:50–08:00: backup 1 lần/ngày rồi nghỉ
  [ -n "${RELAY_NO_CLOCK:-}" ] && return 1
  local hm; hm=$(date +%H%M)
  [ "$hm" -ge 0650 ] && [ "$hm" -lt 0800 ] || return 1
  if [ "$(cat "$RUN/backup-day" 2>/dev/null)" != "$(date +%F)" ]; then
    "$LOOP/backup.sh" >> "$RUN/relay.log" 2>&1 && date +%F > "$RUN/backup-day"
  fi
  return 0
}

one(){
  [ -f "$LOOP/STOP" ] && { log "STOP"; return 2; }
  human_window && return 3
  lock || { log "lock đang giữ"; return 4; }
  local who; who=$(next_agent)
  turn "$who"
  echo "$who" > "$RUN/last"
  commit_docs "loop: nhật ký lượt $who"
  unlock
}

case "${1:-}" in
  once)         one; exit $? ;;
  gemini-poll)  gemini_poll; exit 0 ;;
  gemini-done)  gemini_done; exit 0 ;;
esac
trap 'unlock; exit 0' TERM INT
skips=0
while true; do
  LAST_RESULT=""; one; r=$?
  if [ "$LAST_RESULT" = skip ]; then skips=$((skips+1)); else skips=0; fi
  if [ $skips -ge 2 ]; then log "hai bên cùng bỏ lượt, nghỉ 15 phút"; sleep 900; skips=0; continue; fi
  case $r in 2) sleep 300;; 3) sleep 300;; 4) sleep 60;; *) sleep 20;; esac
done
