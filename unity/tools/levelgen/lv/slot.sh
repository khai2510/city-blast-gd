#!/bin/bash
# slot.sh <lệnh…>: chạy một lệnh mở trình duyệt khi có chỗ (chung 2 chỗ với lv.sh). Mọi x.js phải đi qua đây.
while :; do for i in ${SLOTS:-1 2}; do d=/tmp/u301/sem/$i
  if mkdir $d 2>/dev/null; then echo $$ > $d/who; echo $$ > $d/pid; trap 'rm -f $d/pid $d/who; rmdir $d 2>/dev/null' EXIT; "$@"; exit $?; fi
  p=$(cat $d/pid 2>/dev/null); if [ -n "$p" ] && ! kill -0 $p 2>/dev/null; then rm -f $d/pid $d/who; rmdir $d 2>/dev/null; fi
done; sleep 1; done
