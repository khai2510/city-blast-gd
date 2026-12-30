#!/bin/zsh
# emu.sh — chơi City Blast trên máy ảo Android sạch (AVD cbtest, cổng 5556), không cần Unity.
#   take <ai>       giữ máy ảo (claude|gemini); bên kia đang giữ và còn hoạt động trong 10 phút thì báo BUSY (exit 3)
#   free <ai>       trả máy ảo
#   status          ai đang giữ, máy có sống không
#   open            mở game     | shot <tên>      chụp vào $OUT (ảnh 540x1200; toạ độ chạm = toạ độ ảnh)
#   tap x y | dtap x y | swipe x1 y1 x2 y2 [ms] | back | wait s
# Chỉ đụng emulator-5556 và chỉ khi City Blast đứng trước. Không bao giờ đụng emulator-5554.
export ANDROID_SERIAL=emulator-5556
ADB=~/Library/Android/sdk/platform-tools/adb; PKG=hitmaker.puzzlecity.cityblast
RUN=/Users/khaile/cb-unity/unity/.loop/run/emu; OUT=${EMU_OUT:-$RUN/shots}; L=$RUN/holder; mkdir -p $OUT
c=$1; shift 2>/dev/null
age(){ echo $(( $(date +%s) - $(stat -f %m $L 2>/dev/null || echo 0) )); }
alive(){ [ "$($ADB shell getprop sys.boot_completed 2>/dev/null | tr -d '\r')" = 1 ]; }
front(){ $ADB shell dumpsys activity activities | /usr/bin/grep -m1 topResumed | /usr/bin/grep -q "$PKG/"; }
case $c in
 take) alive || { echo "DOWN: máy ảo cbtest không chạy, làm việc khác"; exit 4; }
       if [ -f $L ] && [ "$(cat $L)" != "$1" ] && [ $(age) -lt 600 ]; then echo "BUSY: $(cat $L) đang giữ"; exit 3; fi
       echo $1 > $L; echo "OK: $1 giữ máy ảo"; exit;;
 free) [ "$(cat $L 2>/dev/null)" = "$1" ] && rm -f $L; echo "đã trả"; exit;;
 status) alive && echo "máy ảo: sống" || echo "máy ảo: tắt"; [ -f $L ] && echo "giữ: $(cat $L), $(age)s trước" || echo "giữ: không ai"; exit;;
 wait) sleep $1; exit;;
 open) $ADB shell am start -n "$PKG/$($ADB shell cmd package resolve-activity --brief $PKG | tail -1 | tr -d '\r' | cut -d/ -f2)" --es unity "-force-gles" >/dev/null; exit;;
esac
front || { echo "City Blast không đứng trước: chạy 'emu.sh open'"; exit 3; }
[ -f $L ] && touch $L
case $c in
 shot) $ADB exec-out screencap -p > $OUT/$1.png; sips -Z 1200 -s format jpeg -s formatOptions 60 $OUT/$1.png --out $OUT/$1.jpg >/dev/null; rm -f $OUT/$1.png; echo $OUT/$1.jpg;;
 tap) $ADB shell input tap $(($1*2)) $(($2*2));;
 dtap) $ADB shell "input tap $(($1*2)) $(($2*2)); input tap $(($1*2)) $(($2*2))";;
 swipe) $ADB shell input swipe $(($1*2)) $(($2*2)) $(($3*2)) $(($4*2)) ${5:-300};;
 back) $ADB shell input keyevent 4;;
 *) sed -n 2,9p $0;;
esac
