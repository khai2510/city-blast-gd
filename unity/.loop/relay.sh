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
#
# Chuẩn bị ngoài lượt (Khai 17/12): mỗi bên có thư mục làm việc riêng (git worktree) .wt/claude, .wt/gemini,
# nhánh wt-claude, wt-gemini. Unity không thấy các thư mục này. Ngoài lượt, mỗi bên làm phần của mình ở đó, commit vào
# nhánh riêng, KHÔNG dùng Unity MCP. Tới lượt build, relay.sh gộp wt-<ai> vào ws-unity rồi agent compile/kiểm bằng Unity MCP.
#   Claude chuẩn bị: relay.sh tự chạy claude -p trong .wt/claude suốt lượt Gemini.
#   Gemini chuẩn bị: trong lượt Claude, gemini-poll trả PREP (1 lần) cho automation Antigravity.
#   RELAY_AGENT_CLAUDE_PREP  lệnh thay cho claude -p chuẩn bị (dry-run); RELAY_NO_PREP=1 tắt chuẩn bị
set -u

HERE="$(cd "$(dirname "$0")" && pwd)"
REPO="${RELAY_REPO:-$(cd "$HERE/../.." && pwd)}"
LOOP="$REPO/unity/.loop"
RUN="$LOOP/run"                       # không commit (.gitignore)
TURN_SEC="${RELAY_TURN_SEC:-4500}"   # lượt CHẤM: tối đa 75 phút
SHIFT_SEC="${RELAY_SHIFT_SEC:-10800}" # Khai 01/01/2027: CA 3 TIẾNG. Một bên chấm commit đang chờ rồi dựng liên tục tới hết ca, xong mới tới bên kia
SHIFT_MIN="${RELAY_SHIFT_MIN:-3600}"  # chấm lâu thì phần dựng vẫn có ít nhất ngần này
ROUND_MIN="${RELAY_ROUND_MIN:-2700}"  # còn hơn ngần này thì mở thêm vòng dựng trong cùng ca
LIMIT=$TURN_SEC                       # hạn của lượt đang chạy (turn() đặt)
PICKUP_SEC="${RELAY_PICKUP_SEC:-2100}"   # 35 phút: automation 15 phút/lần + mạng chập chờn
BRANCH=ws-unity
MAX_FAILS=3   # không còn dùng để dừng guồng (Khai 18/12)
TASK_MAX_FAILS=5
export PATH="$HOME/.local/bin:/opt/homebrew/bin:/usr/local/bin:/usr/bin:/bin:/usr/sbin:/sbin"

mkdir -p "$RUN"
cd "$REPO" || exit 1

ts()   { date +%Y%m%d-%H%M%S; }
now()  { date '+%Y-%m-%d %H:%M'; }
log()  { echo "$(now) $*" >> "$RUN/relay.log"; }
LAST_RESULT=""; LAST_ROLE=""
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
LOOPDOCS="unity/.loop/reports/ unity/.loop/metrics/ unity/.loop/DAILY.md unity/.loop/QUEUE.md unity/.loop/handoff.md unity/.loop/NEEDS_REVIEW.md unity/.loop/STATE.md unity/mac-shots/"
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
  case "$f" in unity/levels-gd/*) return 0;; esac     # spec, bản vẽ, số liệu màn: cả hai bên (Khai 17/12)
  if [ "$who" = gemini ]; then in_list "$f" $ART $SHARED; return $?; fi
  case "$f" in unity/CityBlastU/Assets/*|unity/*.md|unity/tools/*) return 0;; esac   # claude: gameplay (+art nếu việc ghi rõ)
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
      # 31/12: patch thường không giữ được ảnh (PNG) → chép cả file đã sửa rồi mới trả bản cũ
      cp -p "$f" "$dir/$f" 2>/dev/null
      git diff --binary -- "$f" > "$dir/$f.patch"; git checkout -q -- "$f"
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
  # Khai 31/12 09h: lượt build của Claude chạy effort high, lượt chấm giữ mặc định
  local eff="--effort high "; [ "${role:-}" = build ] && eff="--effort max "
  if [ "$1" = claude ]; then
    if [ -n "${RELAY_AGENT_CLAUDE:-}" ]; then echo "$RELAY_AGENT_CLAUDE"; return; fi
    echo "claude -p @PROMPT@ $eff--max-turns 1200 --strict-mcp-config --mcp-config $LOOP/mcp-claude.json --permission-mode acceptEdits --allowedTools Bash Read Edit Write Glob Grep mcp__UnityMCP --disallowedTools Bash(git@push:*) Bash(git@reset:*) Bash(git@stash:*) Bash(git@tag:*) Bash(git@checkout@main:*) Bash(rm@-rf:*)"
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
    if grep -q 'mcp-down' "$RUN/mcp-flag" 2>/dev/null; then
      local st; st=$(cat "$RUN/unity-mcp.state" 2>/dev/null)
      if [[ "$st" == *connected* ]] && [ $(( $(date +%s) - ${st%% *} )) -lt 90 ]; then rm -f "$RUN/mcp-flag"
      else echo "mcp-down ($(head -1 "$RUN/mcp-flag"))"; return; fi
    fi
  fi
}

# ---------- thư mục làm việc riêng (git worktree) ----------
WT="$REPO/.wt"
ensure_wt(){
  local w
  for w in claude gemini; do
    [ -d "$WT/$w" ] && continue
    if git rev-parse -q --verify "refs/heads/wt-$w" >/dev/null; then git worktree add -q "$WT/$w" "wt-$w"
    else git worktree add -q -b "wt-$w" "$WT/$w" "$BRANCH"; fi
    log "tạo worktree $WT/$w (nhánh wt-$w)"
  done
}
# gộp việc chuẩn bị của <ai> vào ws-unity. 0 = đã gộp hoặc không có gì, 1 = xung đột (đã huỷ gộp)
merge_wt(){
  local who="$1" n
  git rev-parse -q --verify "refs/heads/wt-$who" >/dev/null || return 0
  n=$(git rev-list --count "HEAD..wt-$who")
  [ "$n" -eq 0 ] && { MERGED=0; return 0; }
  if git merge -q --no-ff --no-edit -m "loop: gộp việc chuẩn bị của $who (wt-$who, $n commit)" "wt-$who" >>"$RUN/relay.log" 2>&1; then
    MERGED=$n; log "gộp wt-$who: $n commit"; return 0
  fi
  if auto_resolve_docs "$who"; then
    git commit -q --no-edit -m "loop: gộp việc chuẩn bị của $who (wt-$who, $n commit; tự gỡ xung đột tài liệu)" >>"$RUN/relay.log" 2>&1 \
      && { MERGED=$n; log "gộp wt-$who: $n commit, tự gỡ xung đột tài liệu"; return 0; }
  fi
  git merge --abort 2>/dev/null; MERGED=0; return 1
}

# Xung đột chỉ nằm ở tài liệu guồng (QUEUE, DAILY, handoff, notes, STATE, NEEDS_REVIEW, metrics) thì tự gỡ:
# gộp hợp (union) hai phía; với dòng U-xx của QUEUE.md bị trùng, giữ bản của bên sở hữu việc (cột ai).
auto_resolve_docs(){
  local who="$1" f ok=1 files
  files=$(git diff --name-only --diff-filter=U)
  [ -z "$files" ] && return 1
  for f in $files; do
    case "$f" in
      unity/.loop/QUEUE.md|unity/.loop/DAILY.md|unity/.loop/handoff.md|unity/.loop/STATE.md|unity/.loop/NEEDS_REVIEW.md|unity/.loop/notes-*.md|unity/.loop/metrics/*) ;;
      *) return 1;;
    esac
  done
  for f in $files; do
    git show ":1:$f" > "$RUN/m.base" 2>/dev/null || : > "$RUN/m.base"
    git show ":2:$f" > "$RUN/m.ours" && git show ":3:$f" > "$RUN/m.theirs" || { ok=0; break; }
    cp "$RUN/m.ours" "$RUN/m.out"
    git merge-file --union -p "$RUN/m.ours" "$RUN/m.base" "$RUN/m.theirs" > "$RUN/m.out"
    python3 - "$RUN/m.out" "$RUN/m.ours" "$RUN/m.theirs" "$who" "$f" <<'PY' || { ok=0; break; }
import sys,re
out,ours,theirs,who,name=sys.argv[1:]
L=open(out).read().split('\n'); O=set(open(ours).read().split('\n')); T=set(open(theirs).read().split('\n'))
res=[]; seen={}
for line in L:
    m=re.match(r'\| (U-[\w]+) \| (\w+) \|',line) if name.endswith('QUEUE.md') else None
    if m:
        uid,owner=m.group(1),m.group(2)
        if uid in seen:
            i=seen[uid]; prev=res[i]
            want_theirs=(owner==who)
            pick = line if ((line in T)==want_theirs) else prev
            res[i]=pick; continue
        seen[uid]=len(res)
    elif name.endswith('.csv') and line and line in res:
        continue
    res.append(line)
open(out,'w').write('\n'.join(res))
PY
    cp "$RUN/m.out" "$f" && git add "$f" || { ok=0; break; }
  done
  rm -f "$RUN"/m.base "$RUN"/m.ours "$RUN"/m.theirs "$RUN"/m.out
  [ $ok -eq 1 ] && [ -z "$(git diff --name-only --diff-filter=U)" ]
}

# Claude chuẩn bị (chạy nền trong .wt/claude, không MCP) suốt lượt Gemini
claude_prep_cmd(){
  if [ -n "${RELAY_AGENT_CLAUDE_PREP:-}" ]; then echo "$RELAY_AGENT_CLAUDE_PREP"; return; fi
  echo "claude -p @PROMPT@ --effort max --max-turns 800 --strict-mcp-config --permission-mode acceptEdits --allowedTools Bash Read Edit Write Glob Grep --disallowedTools Bash(git@push:*) Bash(git@reset:*) Bash(git@stash:*) Bash(git@tag:*) Bash(git@checkout:*) Bash(git@rebase:*) Bash(rm@-rf:*)"
}
start_claude_prep(){
  [ -n "${RELAY_NO_PREP:-}" ] && return
  local op; op=$(cat "$RUN/claude-prep.pid" 2>/dev/null)
  [ -n "$op" ] && kill -0 "$op" 2>/dev/null && return   # đang chuẩn bị dở trong ca này: để chạy tiếp
  rm -f "$RUN/claude-prep.pid"
  local until; until=$(cat "$RUN/cooldown-claude" 2>/dev/null || echo 0)
  [ "$(date +%s)" -lt "$until" ] && return
  local prompt cmd a argv=() stamp; stamp=$(ts)
  prompt="MODE=PREP WORKTREE=$WT/claude BRANCH=wt-claude. $(cat "$LOOP/prompt-claude-prep.md")"
  cmd=$(claude_prep_cmd)
  # shellcheck disable=SC2086
  set -- $cmd
  for a in "$@"; do if [ "$a" = @PROMPT@ ]; then argv+=("$prompt"); else argv+=("${a//@/ }"); fi; done
  ( cd "$WT/claude" && AGENT=claude MODE=PREP run_limited "$SHIFT_SEC" "$RUN/claude-prep-$stamp.log" "${argv[@]}"; want_auto claude ) &
  echo $! > "$RUN/claude-prep.pid"
  log "claude: bắt đầu chuẩn bị trong .wt/claude"
}
stop_claude_prep(){
  local pid; pid=$(cat "$RUN/claude-prep.pid" 2>/dev/null) || return 0
  if kill -0 "$pid" 2>/dev/null; then
    pkill -TERM -P "$pid" 2>/dev/null; kill -TERM "$pid" 2>/dev/null
    # run_limited đặt agent vào nhóm tiến trình riêng: dừng cả nhóm
    local c; for c in $(pgrep -P "$pid" 2>/dev/null); do kill -TERM -"$c" 2>/dev/null; done
    log "claude: dừng chuẩn bị (tới lượt Claude)"
  fi
  rm -f "$RUN/claude-prep.pid"
}

# ---------- vé lượt cho Antigravity ----------
T="$RUN/gemini-turn"
ticket_wait(){   # 0 = Gemini báo xong, 3 = không ai nhận vé, 4 = quá hạn lượt
  local role="$1" subject="$2" pre="$3" stamp="$4" merged="${5:-0}" t0 started=""
  rm -f "$T".started "$T".done
  printf 'ROLE=%s SUBJECT=%s PRE=%s MERGED=%s STAMP=%s LIMIT=%s%s DEADLINE=%s\n' "$role" "$subject" "$pre" "$merged" "$stamp" "$LIMIT" "${CONT:+ CONT=$CONT}" \
    "$(date -r $(( $(date +%s) + PICKUP_SEC + LIMIT )) +%H:%M)" > "$T"
  log "gemini: ghi vé $role $subject, chờ Antigravity"
  t0=$(date +%s)
  while :; do
    sleep "${RELAY_POLL_SEC:-15}"
    [ -f "$T.done" ] && { log "gemini: báo xong"; rm -f "$T" "$T".started "$T".done; return 0; }
    if [ -f "$T.started" ]; then
      [ -z "$started" ] && { started=$(cat "$T.started"); log "gemini: Antigravity nhận vé"; }
      if [ $(( $(date +%s) - started )) -gt "$LIMIT" ]; then
        log "gemini: quá hạn lượt"; rm -f "$T" "$T".started; daily gemini - note "quá hạn $((LIMIT/60)) phút, chấm phần đã commit"; return 4
      fi
    elif [ $(( $(date +%s) - t0 )) -gt "$PICKUP_SEC" ]; then
      rm -f "$T"; return 3
    fi
  done
}
P="$RUN/gemini-prep"
gemini_poll(){   # chạy bởi automation Antigravity
  if [ -f "$LOOP/STOP" ]; then echo "SKIP: guồng đang dừng (STOP). Dừng hội thoại."; return 0; fi
  if [ ! -f "$T" ] || [ -f "$T.started" ]; then
    if [ -f "$P" ] && { [ ! -f "$P.started" ] || [ $(( $(date +%s) - $(cat "$P.started") )) -gt "${RELAY_PREP_AGAIN:-4500}" ]; }; then
      date +%s > "$P.started"
      echo "PREP WORKTREE=$WT/gemini BRANCH=wt-gemini"
      echo "Chưa tới lượt bạn (Claude đang dùng Unity và repo). Làm CHUẨN BỊ theo mục PREP trong unity/.loop/prompt-gemini.md:"
      echo "chỉ làm trong $WT/gemini, commit vào nhánh wt-gemini, KHÔNG gọi Unity MCP, KHÔNG sửa /Users/khaile/cb-unity ngoài .wt/gemini."
      echo "Mỗi phiên làm theo $LOOP/TEST-LOOP.md: sửa sẵn việc của mình → test một trạm trên APK (máy ảo cbtest, ngoại lệ được phép) → ghi phát hiện."
      echo "Tới lượt bạn, relay.sh tự gộp wt-gemini vào ws-unity. Xong phiên: chạy bash unity/.loop/relay.sh gemini-done prep (ở /Users/khaile/cb-unity) rồi dừng."
      return 0
    fi
    echo "SKIP: chưa tới lượt Gemini và đã có phiên chuẩn bị. Dừng hội thoại, không làm gì thêm."; return 0
  fi
  date +%s > "$T.started"
  local line dl; line=$(cat "$T"); dl=$(echo "$line" | sed -n 's/.*DEADLINE=\([0-9:]*\).*/\1/p')
  local lim; lim=$(echo "$line" | sed -n 's/.*LIMIT=\([0-9]*\).*/\1/p'); lim=${lim:-$TURN_SEC}
  dl=$(date -r $(( $(date +%s) + lim - 300 )) +%H:%M)
  echo "GO $line"
  echo "relay.sh đã gộp việc chuẩn bị của bạn (nhánh wt-gemini) vào ws-unity nếu có. Lượt này làm trong /Users/khaile/cb-unity (thư mục chính, Unity mở ở đây)."
  echo "Tới lượt bạn. Làm theo unity/.loop/prompt-gemini.md với vai trên, hạn $dl."
  case "$line" in *ROLE=build*) echo "CA DỰNG DÀI: làm hết việc này tới việc khác (mỗi việc một commit riêng) tới gần $dl hoặc hết việc ready. Sau MỖI commit việc chạy: bash unity/.loop/relay.sh yield gemini → CONT thì làm việc kế, YIELD thì ghi handoff rồi gemini-done ngay."
    [ -f "$RUN/got-gemini" ] && echo "LÝ DO NHẬN LƯỢT (làm việc này trước): $(cut -d' ' -f2- "$RUN/got-gemini")";; esac
  echo "Cuối lượt (kể cả khi bỏ lượt): commit mọi thay đổi, rồi chạy: bash unity/.loop/relay.sh gemini-done"
}
gemini_done(){   # [prep] = phiên chuẩn bị tự đóng; không bao giờ đóng vé lượt chính (01/01 10:54: phiên PREP đóng nhầm vé chấm)
  if [ "${1:-}" = prep ]; then
    [ -f "$P.started" ] && [ $(( $(date +%s) - $(cat "$P.started") )) -lt "${RELAY_PREP_MIN:-240}" ] && { echo "phiên mới mở chưa đủ 4 phút, làm tiếp việc kế rồi chạy lại"; return 0; }
    rm -f "$P.started"; want_auto gemini; log "gemini: xong một phiên chuẩn bị"; echo "OK: xong phiên chuẩn bị."; return 0
  fi
  if [ -f "$T.started" ] && [ $(( $(date +%s) - $(cat "$T.started") )) -lt "${RELAY_DONE_MIN:-120}" ]; then
    log "gemini: bỏ qua gemini-done sau <2 phút nhận vé"; echo "Vé lượt chính vừa được hội thoại khác nhận. Bạn là phiên chuẩn bị: dùng 'gemini-done prep' rồi dừng. Nếu bạn đúng là người giữ vé thì chờ đủ 2 phút rồi chạy lại."; return 0
  fi
  if [ ! -f "$T.started" ]; then
    [ -f "$P.started" ] && [ $(( $(date +%s) - $(cat "$P.started") )) -ge "${RELAY_PREP_MIN:-240}" ] && { rm -f "$P.started"; want_auto gemini; log "gemini: xong một phiên chuẩn bị, mở phiên kế"; echo "OK: xong phiên chuẩn bị."; return 0; }
    echo "không có vé đang chạy"; return 0
  fi
 touch "$T.done"; echo "OK: đã báo relay.sh, lượt Gemini kết thúc."; }

# ---------- chuyền tay theo việc (Khai 01/01/2027) ----------
# Bên đang chờ có việc sẵn thì "xin lượt": run/want-<ai> = "<giờ> <gap|thuong> <lý do>". Bên đang giữ Unity chạy "relay.sh yield <ai>"
# sau MỖI commit việc: YIELD thì ghi handoff rồi kết thúc phiên, CONT thì làm việc kế. Xin thường: nhường khi đã giữ >= HOLD_MIN.
# Xin gap (việc Khai vừa nhờ, chỉ Lead đặt): nhường ngay sau việc đang làm. SHIFT_SEC chỉ còn là chốt an toàn.
HOLD_MIN="${RELAY_HOLD_MIN:-2700}"
other(){ [ "$1" = claude ] && echo gemini || echo claude; }
want(){ # want <ai> <gap|thuong> <lý do>
  case "$1" in claude|gemini) ;; *) echo "dùng: want <claude|gemini> <gap|thuong> <lý do>"; return 1;; esac
  [ "$2" != gap ] && grep -q '^[0-9]* gap ' "$RUN/want-$1" 2>/dev/null && return 0    # không hạ cấp lời xin gấp
  echo "$(date +%s) $2 $3" > "$RUN/want-$1"; log "$1 xin lượt ($2): $3"; echo "OK: đã xin lượt cho $1"
}
want_auto(){ # chuẩn bị xong một phiên, nhánh wt có code chưa vào ws-unity → tự xin lượt
  local w="$1" f
  for f in $(git diff --name-only "$BRANCH...wt-$w" 2>/dev/null); do in_list "$f" $LOOPDOCS "unity/.loop/notes-" && continue
    want "$w" thuong "đã chuẩn bị $(git rev-list --count --no-merges "$BRANCH..wt-$w") commit" >/dev/null; return 0; done
}
must_yield(){ # 0 = bên $1 phải nhường
  local o w; o=$(other "$1"); w=$(cat "$RUN/want-$o" 2>/dev/null); [ -n "$w" ] || return 1
  case "$w" in *" gap "*) return 0;; esac
  [ $(( $(date +%s) - $(cut -d' ' -f2 "$RUN/hold" 2>/dev/null || echo 0) )) -ge "$HOLD_MIN" ]
}
yield_ask(){
  if must_yield "$1"; then echo "YIELD: $(other "$1") đang xin Unity ($(cut -d' ' -f2- "$RUN/want-$(other "$1")")). Không lấy việc mới: ghi handoff (sha · việc · cách kiểm · chỗ dễ lỗi), kết thúc phiên ngay."
  else echo "CONT: chưa ai cần Unity, làm việc kế."; fi
}

# ---------- ca (chốt an toàn 3 tiếng) ----------
shift_open(){   # bắt đầu ca của $1 nếu chưa phải ca của nó
  [ "$(cut -d' ' -f1 "$RUN/shift" 2>/dev/null)" = "$1" ] && return 1
  echo "$1 $(date +%s)" > "$RUN/shift"; log "ca: $1 bắt đầu ca $((SHIFT_SEC/60)) phút"; return 0
}
shift_left(){ echo $(( $(cut -d' ' -f2 "$RUN/shift") + SHIFT_SEC - $(date +%s) )); }
run_round(){   # một vòng của bên $1; dùng who role subject pre stamp MERGED WTCONFLICT CONT. 3 = không ai nhận vé
  local who="$1" rc prompt cmd argv=() a lg
  if [ "$who" = gemini ] && [ -z "${RELAY_AGENT_GEMINI:-}" ]; then
    ticket_wait "$role" "$subject" "$pre" "$stamp" "$MERGED"; return $?
  fi
  prompt="ROLE=$role SUBJECT=$subject PRE=$pre MERGED=$MERGED${WTCONFLICT:+ WTCONFLICT=1}${CONT:+ CONT=$CONT} ${role:+$([ "$role" = build ] && [ -f "$RUN/got-claude" ] && echo "LY_DO_NHAN_LUOT=[$(cut -d" " -f2- "$RUN/got-claude")] ")}CA_CON=$((LIMIT/60))phút HAN=$(date -r $(( $(date +%s) + LIMIT - 300 )) +%H:%M). $(cat "$LOOP/prompt-$who.md")"
  cmd=$(agent_cmd "$who"); lg="$RUN/$who-$stamp${CONT:+-c$CONT}.log"
  # shellcheck disable=SC2086
  set -- $cmd
  for a in "$@"; do if [ "$a" = @PROMPT@ ]; then argv+=("$prompt"); else argv+=("${a//@/ }"); fi; done
  ROLE=$role SUBJECT=$subject PRE=$pre AGENT=$who CONT=$CONT run_limited "$LIMIT" "$lg" "${argv[@]}"; rc=$?
  if grep -qiE 'usage limit|rate limit|quota|RESOURCE_EXHAUSTED|(^|[^0-9a-f])429([^0-9a-f]|$)' "$lg"; then
    echo $(( $(date +%s) + 1800 )) > "$RUN/cooldown-$who"; log "$who hết hạn mức, nghỉ 30 phút"
  fi
  [ $rc -ne 0 ] && log "$who rc=$rc"
  return 0
}
code_since(){   # có file ngoài tài liệu đổi từ commit $1 tới HEAD không
  local f; for f in $(git diff --name-only "$1" HEAD); do in_list "$f" $LOOPDOCS "unity/.loop/notes-" || return 0; done; return 1
}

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
  LAST_ROLE=$role

  [ "$who" = claude ] && rm -f "$RUN/mcp-flag"        # Claude kiểm lại MCP mỗi lượt
  reason=$(can_run "$who")
  if [ -n "$reason" ]; then daily "$who" - skip "$reason"; log "$who skip: $reason"; return; fi

  pre="cg-pre-$stamp"; git tag "$pre"
  if [ "$role" = build ]; then echo "$who" > "$RUN/last-build"; echo "$who $(date +%s)" > "$RUN/hold"; rm -f "$RUN/got-$who"; [ -f "$RUN/want-$who" ] && mv "$RUN/want-$who" "$RUN/got-$who"; fi
  snapshot_dirty
  # chuẩn bị của bên kia chạy song song trong worktree của nó
  local newshift=""; shift_open "$who" && newshift=1
  if [ "$who" = claude ]; then stop_claude_prep; [ -n "$newshift" ] && rm -f "$P.started"; touch "$P"
  else start_claude_prep; rm -f "$P" "$P.started"; fi
  MERGED=0; WTCONFLICT=
  if [ "$role" = build ] && ! merge_wt "$who"; then
    if [ "$who" = claude ]; then
      # Lead 19/12: xung đột wt-claude → vẫn cho Claude lượt build để gỡ trước (trước đây bỏ lượt: Gemini idle 12 lượt ~1 giờ)
      WTCONFLICT=1; log "claude: wt-claude xung đột khi gộp, vẫn chạy lượt build (WTCONFLICT=1) để Claude gỡ"
    else
    daily "$who" - skip "xung đột khi gộp wt-$who vào $BRANCH"; review "gộp wt-$who vào $BRANCH bị xung đột: $who cần merge $BRANCH vào wt-$who và gỡ xung đột trong .wt/$who"
    git tag -d "$pre" >/dev/null; return
    fi
  fi
  log "$who $role subject=$subject pre=$pre merged=$MERGED"

  local CONT="" h0 left
  if [ "$role" = build ]; then left=$(shift_left); [ "$left" -lt "$SHIFT_MIN" ] && left=$SHIFT_MIN; LIMIT=$left; else LIMIT=$TURN_SEC; fi
  local tend=$(( $(date +%s) + LIMIT ))
  h0=$(git rev-parse HEAD)
  run_round "$who"; rc=$?
  if [ $rc -eq 3 ]; then
    daily gemini - skip "Antigravity không nhận vé trong $((PICKUP_SEC/60)) phút (app tắt / máy ngủ / automation tắt?)"
    git tag -d "$pre" >/dev/null; return
  fi
  # còn giờ trong ca và vòng vừa rồi có code mới → làm tiếp việc kế, chưa nhường lượt
  while [ "$role" = build ] && [ $rc -ne 4 ] && [ $(( tend - $(date +%s) )) -gt "$ROUND_MIN" ] \
        && [ ! -f "$LOOP/STOP" ] && code_since "$h0" && ! must_yield "$who" && [ -z "$(can_run "$who")" ]; do
    h0=$(git rev-parse HEAD); CONT=$(( ${CONT:-0} + 1 )); MERGED=0; WTCONFLICT=; LIMIT=$(( tend - $(date +%s) ))
    log "ca: $who làm tiếp vòng $CONT, còn $((LIMIT/60)) phút"
    run_round "$who"; rc=$?; [ $rc -eq 3 ] && break
  done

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
    fail_count "$who" ""; git tag -d "$pre" >/dev/null; return
  fi

  if [ "$role" = test ]; then gate_verdict "$who" "$pre" "$stamp"; git tag -d "$pre" >/dev/null; return; fi

  # lượt build: có commit code mới không?
  newcode=""
  for f in $files; do in_list "$f" $LOOPDOCS "unity/.loop/notes-" || newcode=1; done
  if [ -n "$newcode" ]; then
    st_set commit_awaiting_verdict "$(git rev-parse --short HEAD)"
    st_set awaiting_author "$who"
    st_set awaiting_pre "$pre"
    daily "$who" "$(git log -1 --no-merges --format=%s | sed -n 's/.*\[\(U-[^]]*\)\].*/\1/p')" done "$(git log -1 --no-merges --format=%s | cut -c1-90)"
    commit_docs "loop: $who build $(git rev-parse --short HEAD) chờ chấm"
    log "$who build -> awaiting"       # giữ tag pre cho lần revert
  else
    daily "$who" - idle "không có commit code"
    git tag -d "$pre" >/dev/null
  fi
}

drop_rejected(){   # Ca 3 tiếng có nhiều việc: report PASS kèm dòng "REJECT: <sha> lý do" → chỉ gỡ code của các commit đó
  local rep="$1" shas sha f fs id n=0 h
  shas=$(sed -n 's/^REJECT: *\([0-9a-f]\{7,40\}\).*/\1/p' "$rep"); [ -n "$shas" ] || return 0
  local bpre; bpre=$(st_get awaiting_pre); h=$(git rev-parse HEAD)
  for sha in $(git rev-list "$bpre..HEAD" | while read -r f; do for id in $shas; do case "$f" in ($id*) echo "$f";; esac; done; done); do
    fs=(); for f in $(git diff --name-only "$sha^" "$sha"); do in_list "$f" $LOOPDOCS "unity/.loop/notes-" || fs+=("$f"); done
    [ ${#fs[@]} -eq 0 ] && { n=$((n+1)); continue; }
    if ! git diff --binary "$sha^" "$sha" -- "${fs[@]}" | git apply -R --index; then log "REJECT $sha: gỡ không được"; git reset -q --keep "$h"; return 1; fi
    git commit -q -m "loop: gỡ $(git rev-parse --short "$sha") (bị từ chối khi chấm)"; n=$((n+1))
    log "REJECT: gỡ $(git rev-parse --short "$sha")"; fail_count relay "$sha^..$sha"
  done
  [ "$n" -eq "$(echo "$shas" | wc -l)" ] || { log "REJECT: có mã commit không nằm trong lượt"; git reset -q --keep "$h"; return 1; }
  git add -- $DOCS unity/.loop/QUEUE.md; git commit -q -m "loop: đếm phần bị từ chối" 2>/dev/null
  return 0
}

gate_verdict(){
  local who="$1" pre="$2" stamp="$3" rep v bpre save
  rep=$(git diff --name-only --diff-filter=A "$pre" HEAD -- unity/.loop/reports/ | grep '/test-.*\.md$' | tail -1)
  if [ -z "$rep" ]; then daily "$who" - skip "lượt test không ra report"; return; fi
  v=$(head -1 "$rep" | tr -d '\r')
  bpre=$(st_get awaiting_pre)
  case "$v" in
    "VERDICT: PASS")
      if ! drop_rejected "$rep"; then
        review "REJECT trong $rep không gỡ riêng được (xung đột) → coi cả lượt là FAIL"
        sed -i '' '1s/.*/VERDICT: FAIL/' "$rep"; git add "$rep"; git commit -q -m "loop: REJECT không gỡ riêng được, đổi thành FAIL" -- "$rep"
        gate_verdict "$who" "$pre" "$stamp"; return
      fi
      st_set commit_awaiting_verdict none; st_set awaiting_author none; st_set awaiting_pre none
      st_set last_verdict PASS; st_set last_good_tag "cg-good-$stamp"; st_set consecutive_fails 0
      daily "$who" "$(st_get last_good_tag)" pass "chấm PASS ($rep)"
      commit_docs "loop: $who chấm PASS, tag cg-good-$stamp"
      git tag "cg-good-$stamp"
      [ -n "$bpre" ] && [ "$bpre" != none ] && git tag -d "$bpre" >/dev/null 2>&1
      push_good ;;
    "VERDICT: FAIL")
      # giữ report + ảnh của lượt test, bỏ commit bị chấm trượt
      local subj; subj=$(st_get commit_awaiting_verdict)
      save="$RUN/save-$stamp"; mkdir -p "$save"
      git diff --name-only "$pre" HEAD -- unity/.loop/reports/ unity/mac-shots/ unity/.loop/notes-$who.md | while read -r f; do
        mkdir -p "$save/$(dirname "$f")"; cp "$f" "$save/$f"; done
      # Supervisor 21/12: giữ cả dòng số đo mới của lượt test (trước đây FAIL làm mất lượt chơi thử)
      local madd="$RUN/metrics-add-$stamp"; mkdir -p "$madd"
      git diff --name-only --diff-filter=M "$pre" HEAD -- unity/.loop/metrics/ | grep '\.csv$' | while read -r f; do
        git diff -U0 "$pre" HEAD -- "$f" | sed 1,4d | grep '^+' | cut -c2- > "$madd/$(basename "$f")"; done
      local leads; leads=$(git log --reverse --no-merges --format='%h %s' "$bpre..HEAD" | sed -n 's/^\([0-9a-f]*\) lead: .*/\1/p')
      reset_keep_docs "$bpre"; restore_predirty
      git diff --quiet -- $DOCS || git commit -q -m "loop: nhật ký trước khi trả lại phần Lead" -- $DOCS
      for f in $leads; do git cherry-pick "$f" >/dev/null 2>&1 || { git cherry-pick --abort 2>/dev/null; review "FAIL làm mất commit lead $f, Lead cần làm lại"; log "lead $f: cherry-pick lỗi"; }; done
      for f in "$madd"/*.csv; do
        [ -s "$f" ] && [ -f "unity/.loop/metrics/$(basename "$f")" ] || continue
        cat "$f" >> "unity/.loop/metrics/$(basename "$f")"; git add "unity/.loop/metrics/$(basename "$f")"; done
      (cd "$save" && find . -type f) | while read -r f; do mkdir -p "$(dirname "$f")"; cp "$save/$f" "$f"; git add "$f"; done
      st_set commit_awaiting_verdict none; st_set awaiting_author none; st_set awaiting_pre none
      st_set last_verdict FAIL
      daily "$who" - revert "chấm FAIL ($rep), trả về $bpre"
      git add -- $DOCS; git commit -q -m "loop: $who chấm FAIL, trả về $bpre"
      local frange=""; [ -n "$subj" ] && [ "$subj" != none ] && frange="$bpre..$subj"
      fail_count "$who" "$frange"
      git add -- $DOCS unity/.loop/QUEUE.md; git commit -q -m "loop: đếm FAIL theo việc" 2>/dev/null
      git tag -d "$bpre" >/dev/null 2>&1 ;;
    *) daily "$who" - skip "report $rep không có dòng VERDICT ở đầu" ;;
  esac
}

fail_count(){   # đếm FAIL theo việc (U-id); 5 lần → chặn riêng việc đó chờ Khai, KHÔNG dừng guồng (Khai 18/12)
  local who="$1" range="$2" c ids id n F="$RUN/fails.tsv"
  c=$(( $(st_get consecutive_fails) + 1 )); st_set consecutive_fails "$c"   # chỉ để theo dõi
  [ -n "$range" ] || return 0
  ids=$(git log --no-merges --format=%s "$range" 2>/dev/null | grep -oE '\[U-[0-9A-Za-z]+\]' | tr -d '[]' | sort -u)
  touch "$F"
  for id in $ids; do
    n=$(( $(awk -v k="$id" '$1==k{print $2}' "$F") + 0 + 1 ))
    grep -v "^$id	" "$F" > "$F.tmp"; printf '%s\t%s\n' "$id" "$n" >> "$F.tmp"; mv "$F.tmp" "$F"
    log "FAIL đếm $id = $n/$TASK_MAX_FAILS"
    if [ "$n" -ge "$TASK_MAX_FAILS" ]; then block_task "$id" "$n"; fi
  done
}

block_task(){   # đổi trạng thái việc trong QUEUE thành blocked — cần Khai review
  local id="$1" n="$2"
  python3 - "$LOOP/QUEUE.md" "$id" "$n" <<'PY'
import sys,re
p,i,n=sys.argv[1:4]; s=open(p).read().split('\n'); hit=False
for k,l in enumerate(s):
    m=re.match(r'\| '+re.escape(i)+r' \| (\w+) \| ([^|]*)\|',l)
    if m and 'cần Khai review' not in m.group(2):
        st='blocked — cần Khai review (FAIL '+n+' lần, relay chặn; xem DAILY/reports) — trước đó: '+m.group(2).strip()+' '
        s[k]=l[:m.start(2)]+st+l[m.end(2):]; hit=True; break
open(p,'w').write('\n'.join(s))
PY
  review "$id FAIL $n lần → relay chặn riêng việc này (QUEUE: blocked — cần Khai review). Guồng vẫn chạy việc khác."
  daily relay "$id" blocked "FAIL $n lần, chờ Khai review"
}

next_agent(){   # ai đi lượt sau
  local awaiting author last
  awaiting=$(st_get commit_awaiting_verdict); author=$(st_get awaiting_author)
  if [ -n "$awaiting" ] && [ "$awaiting" != none ]; then [ "$author" = claude ] && echo gemini || echo claude; return; fi
  # Supervisor 17/12 22:50: luân phiên lượt build. Trước đây Gemini chỉ được build khi Claude không có
  # code, nên từ 18:52 wt-gemini không được gộp (đói lượt build). Bên vừa build xong nhường bên kia.
  local lb
  lb=$(cat "$RUN/last-build" 2>/dev/null)
  last=claude; [ "$lb" = claude ] && last=gemini
  if [ "$(cat "$RUN/skipped" 2>/dev/null)" = "$last" ]; then [ "$last" = claude ] && last=gemini || last=claude; fi
  echo "$last"
}

human_window(){   # 06:50–08:00: backup 1 lần/ngày
  [ -n "${RELAY_NO_CLOCK:-}" ] && return 1
  local hm; hm=$(date +%H%M)
  [ "$hm" -ge 0650 ] && [ "$hm" -lt 0800 ] || return 1
  if [ "$(cat "$RUN/backup-day" 2>/dev/null)" != "$(date +%F)" ]; then
    "$LOOP/backup.sh" >> "$RUN/relay.log" 2>&1 && date +%F > "$RUN/backup-day"
  fi
  return 1   # 01/01: Khai cần chạy nhanh hơn, chỉ backup, không nghỉ nữa
}

# Sau mỗi lượt: kiểm Unity CityBlastU còn nối MCP (McpWatchdog trong Unity ghi run/unity-mcp.state mỗi 15 s
# và tự bấm Connect khi rớt). Chờ watchdog tối đa 2 phút; vẫn rớt thì cắm cờ mcp-down để lượt sau không phí.
mcp_after_turn(){
  [ -n "${RELAY_NO_MCP:-}" ] && return 0
  local st age i
  for i in 1 2 3 4 5 6 7 8; do
    st=$(cat "$RUN/unity-mcp.state" 2>/dev/null); age=$(( $(date +%s) - ${st%% *} )) 2>/dev/null || age=999
    if [ -z "$st" ]; then log "mcp: chưa có unity-mcp.state (McpWatchdog chưa vào Unity)"; return 0; fi
    case "$st" in *connected*) [ "$age" -lt 90 ] && { [ $i -gt 1 ] && log "mcp: CityBlastU nối lại sau $((i-1)) lần chờ"; rm -f "$RUN/mcp-flag"; return 0; };; esac
    sleep 15
  done
  log "mcp: CityBlastU vẫn rớt sau lượt $1 (${st#* }, cách ${age}s)"
  echo "mcp-down: sau lượt $1, watchdog báo '${st#* }'" > "$RUN/mcp-flag"
  review "MCP CityBlastU rớt sau lượt $1, McpWatchdog không tự nối lại được (${st#* }): mở cửa sổ MCP for Unity bấm Connect"
}

one(){
  [ -f "$LOOP/STOP" ] && { stop_claude_prep; rm -f "$P" "$P.started"; log "STOP"; return 2; }
  human_window && return 3
  lock || { log "lock đang giữ"; return 4; }
  local who; who=$(next_agent)
  ensure_wt
  turn "$who"
  mcp_after_turn "$who"
  echo "$who" > "$RUN/last"
  case "$LAST_RESULT" in skip) echo "$who" > "$RUN/skipped";; *) rm -f "$RUN/skipped";; esac
  # xong lượt dựng (hay bỏ lượt) là hết ca; xong lượt chấm thì ca còn
  [ "$LAST_ROLE" = test ] && [ "$LAST_RESULT" != skip ] || rm -f "$RUN/shift"
  commit_docs "loop: nhật ký lượt $who"
  unlock
}

case "${1:-}" in
  once)         one; exit $? ;;
  gemini-poll)  gemini_poll; exit 0 ;;
  gemini-done)  gemini_done "${2:-}"; exit 0 ;;
  want)         want "${2:-}" "${3:-thuong}" "${4:-}"; exit $? ;;
  yield)        yield_ask "${2:?claude|gemini}"; exit 0 ;;
esac
# GUONG_THU_HAI (Lead 01/01 12:50): phiên chuẩn bị của Gemini lỡ `source relay.sh` nên bật guồng thứ hai và gỡ mất khoá.
# Vòng chính chỉ chạy khi gọi trực tiếp, không tham số, từ launchd.
[ "${BASH_SOURCE[0]}" = "$0" ] || return 0
[ $# -eq 0 ] || { echo "lệnh lạ: $1" >&2; exit 2; }
[ "$PPID" = 1 ] || [ "${RELAY_MAIN:-}" = 1 ] || { echo "vòng chính chỉ chạy từ launchd (launchctl kickstart)" >&2; exit 2; }
trap 'stop_claude_prep; unlock; exit 0' TERM INT
# Supervisor 30/12: hai lượt build liền không có code (hết việc ready, chờ Khai) → nghỉ tối đa 60 phút,
# dậy ngay khi QUEUE.md đổi (có việc mới / gỡ chặn). Để không đốt token vào lượt rỗng.
idle_rest(){
  local q i; q=$(cksum < "$LOOP/QUEUE.md"); log "hai lượt liền không có việc, nghỉ tối đa 60 phút (dậy khi QUEUE đổi)"
  for ((i=0; i<${RELAY_IDLE_MIN:-60}; i++)); do
    sleep "${RELAY_IDLE_STEP:-60}"
    [ "$(cksum < "$LOOP/QUEUE.md")" = "$q" ] && [ ! -f "$RUN/want-claude" ] && [ ! -f "$RUN/want-gemini" ] || { log "QUEUE đổi hoặc có bên xin lượt, chạy lại"; return 0; }
  done
}
skips=0; idles=0
while true; do
  LAST_RESULT=""; one; r=$?
  if [ "$LAST_RESULT" = idle ]; then idles=$((idles+1)); elif [ $r -eq 0 ]; then idles=0; fi
  # lượt duyệt design (DG-n) chỉ ra tài liệu nên bị tính idle: còn DG ready thì cho tới 8 lượt mới nghỉ
  lim=2; grep -qE '^\| DG-[0-9]+ \| (claude|gemini) \| ready' "$LOOP/QUEUE.md" && lim=8
  if [ $idles -ge $lim ]; then idle_rest; idles=0; continue; fi
  if [ "$LAST_RESULT" = skip ]; then skips=$((skips+1)); else skips=0; fi
  if [ $skips -ge 2 ]; then log "hai bên cùng bỏ lượt, nghỉ 15 phút"; sleep 900; skips=0; continue; fi
  case $r in 2) sleep 300;; 3) sleep 300;; 4) sleep 60;; *) sleep 20;; esac
done
