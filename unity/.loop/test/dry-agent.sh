#!/bin/bash
# Tác tử giả cho dry-run: làm đúng 1 hành động lấy từ đầu file $DRY_PLAN rồi thoát.
# build-claude | build-gemini | pass | fail | violate | noop
set -u
act=$(head -1 "$DRY_PLAN"); sed -i '' 1d "$DRY_PLAN"
A=unity/CityBlastU/Assets
stamp=$(date +%Y%m%d-%H%M%S)-$RANDOM
echo "dry-agent $AGENT role=$ROLE subject=$SUBJECT act=$act"
case "$act" in
  build-claude) echo "// dry $stamp" >> $A/Scripts/Game.cs; echo "đổi Game.cs" > unity/.loop/handoff.md
                git add $A/Scripts/Game.cs unity/.loop/handoff.md; git commit -qm "unity: [U-DRY] gameplay thử $stamp" ;;
  build-gemini) echo "// dry $stamp" >> $A/Scripts/Fx.cs; git add $A/Scripts/Fx.cs; git commit -qm "unity: [U-DRY] art: thử $stamp" ;;
  commit-all)   echo "// dry $stamp" >> $A/Scripts/Game.cs; git commit -qam "unity: [U-DRY] commit -a vơ cả manifest" ;;
  pass|fail)    v=$(echo "$act" | tr a-z A-Z); r=unity/.loop/reports/test-$stamp.md
                printf 'VERDICT: %s\ncommit %s, dry-run\n' "$v" "$SUBJECT" > "$r"; git add "$r"
                git commit -qm "loop: test $SUBJECT $v" ;;
  violate)      echo "// lấn vùng $stamp" >> $A/Scripts/Sim.cs; git add $A/Scripts/Sim.cs; git commit -qm "unity: [U-DRY] art: lấn vùng" ;;
  leftover)     echo "// dở dang" >> $A/Scripts/Fx.cs ;;
  noop) ;;
esac
