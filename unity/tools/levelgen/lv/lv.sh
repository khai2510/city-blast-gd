#!/bin/bash
# U-301. lv.sh <slot> build|check|blind [n]|export|all [n] : dựng web rồi kiểm một màn L51–L100 (không cần Unity).
# blind: 3 vai chạy song song, n lượt mỗi vai (mặc định 4). Cả máy tối đa 2 trình duyệt cùng lúc (/tmp/u301/sem).
S=$1; W=${2:-check}; N=${3:-4}; R=$(cd "$(dirname "$0")/../../../.." && pwd); O=/tmp/u301/L$S; mkdir -p $O/exp /tmp/u301/sem
export NOISE=${NOISE:-1} NODE_PATH=/tmp/cbu-node/node_modules BLAST_LIBS=/tmp/cb-libs/lib; cd "$R" || exit 1
slot(){ # chạy "$@" khi có chỗ
  local k= i d p rc; while [ -z "$k" ]; do for i in ${SLOTS:-1 2}; do d=/tmp/u301/sem/$i
    if mkdir $d 2>/dev/null; then echo $BASHPID$$ > $d/who; echo $$ > $d/pid; k=$d; break; fi
    p=$(cat $d/pid 2>/dev/null); if [ -n "$p" ] && ! kill -0 $p 2>/dev/null; then rm -f $d/pid $d/who; rmdir $d 2>/dev/null; fi; done; [ -z "$k" ] && sleep 1; done
  "$@"; rc=$?; rm -f $k/pid $k/who; rmdir $k 2>/dev/null; return $rc; }
node unity/tools/levelgen/build.js /tmp/game.html $O/game.html $S > $O/build.txt 2>&1 || { cat $O/build.txt; exit 2; }
# KEEPHP=1 (mặc định, Lead 01/01 11:35): như Unity, vết nứt giữ nguyên giữa các đợt (web gốc hồi đầy độ bền mỗi lần BLAST nên khó hơn Unity)
[ "${KEEPHP:-1}" = 1 ] && { perl -pi -e 's/if\(!b\.dead && b\.hp0 != null\) b\.hp = b\.hp0;/if(false) b.hp = b.hp0;/' $O/game.html; grep -q 'if(false) b.hp = b.hp0' $O/game.html || { echo "KEEPHP: không thấy dòng hồi độ bền"; exit 3; }; }
rc=0
case $W in check|all) slot node unity/tools/levelgen/check.js $O/game.html $S; rc=$?;; esac
case $W in blind|all) for v in moi thuong gioi; do (slot node unity/tools/levelgen/blind.js $O/game.html $S $N $v > $O/blind-$v.txt 2>&1) & done; wait; cat $O/blind-*.txt;; esac
case $W in export|all) slot env EXPORT_OUT=$O/exp node unity/tools/export-levels.js $O/game.html $S; ls -la $O/exp | tail -n +4;; esac
exit $rc
