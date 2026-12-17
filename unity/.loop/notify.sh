#!/bin/bash
# notify.sh — báo Khai bằng thông báo macOS mỗi khi DAILY.md có dòng mới (mỗi lượt xong 1 dòng).
# Chạy riêng (launchd com.cityblast.notify), không đụng relay.sh.
D=/Users/khaile/cb-unity/unity/.loop/DAILY.md
n=$(grep -c '|' "$D" 2>/dev/null || echo 0)
while true; do
  sleep 30
  m=$(grep -c '|' "$D" 2>/dev/null || echo 0)
  if [ "$m" -lt "$n" ]; then n=$m; continue; fi          # file bị viết lại (revert): lấy mốc mới
  if [ "$m" -gt "$n" ]; then
    grep '|' "$D" | tail -n $((m-n)) | while IFS='|' read -r t who id res msg; do
      who=$(echo $who); res=$(echo $res); id=$(echo $id); msg=$(echo $msg | cut -c1-110)
      case "$who" in claude) W="Claude";; gemini) W="Gemini (Antigravity)";; *) W="$who";; esac
      case "$res" in
        done)   T="$W làm xong $id, chờ bên kia chấm";;
        pass)   T="$W chấm PASS, đã giữ và push";;
        revert) T="$W: trả về (FAIL)";;
        skip)   T="$W bỏ lượt";;
        idle)   T="$W không có việc";;
        *)      T="$W: $res";;
      esac
      msg=${msg//\"/\'}
      osascript -e "display notification \"$msg\" with title \"City Blast relay\" subtitle \"$T\" sound name \"Glass\""
    done
    n=$m
  fi
done
