#!/bin/sh
S=/tmp/claude-0/s/643747990164/scratchpad; H=$1; N=$2; T=$3
for f in "- $T-off" "lvlegs=1 $T-on" "lvlegdbg=1 $T-d1off" "lvlegdbg=2 $T-d2off" "lvlegdbg=1&lvlegs=1 $T-d1on" "lvlegdbg=2&lvlegs=1 $T-d2on"; do set -- $f; flock /dev/shm/chrome.lock env BLAST_LIBS=$S/libs timeout 300 node $S/mc2.js $H $N "$1" $S/mc/$2.png >/dev/null 2>&1; done
python3 $S/mc3.py $S/mc/$T-off.png $S/mc/$T-d1off.png $S/mc/$T-d2off.png; python3 $S/mc3.py $S/mc/$T-on.png $S/mc/$T-d1on.png $S/mc/$T-d2on.png
