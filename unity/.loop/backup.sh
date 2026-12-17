#!/bin/bash
# backup.sh — sao lưu unity/CityBlastU (trừ Library/Temp/Logs/UserSettings) ra ngoài repo, giữ 7 bản (LOOP-CG §3).
set -u
HERE="$(cd "$(dirname "$0")" && pwd)"
SRC="$(cd "$HERE/../CityBlastU" && pwd)"
DST="${RELAY_BACKUP_DIR:-$HOME/cb-unity-backups}"
KEEP=7
mkdir -p "$DST"
out="$DST/CityBlastU-$(date +%Y%m%d-%H%M).tgz"
tar -czf "$out" -C "$(dirname "$SRC")" --exclude 'CityBlastU/Library' --exclude 'CityBlastU/Temp' \
    --exclude 'CityBlastU/Logs' --exclude 'CityBlastU/UserSettings' --exclude 'CityBlastU/obj' "$(basename "$SRC")" || exit 1
ls -1t "$DST"/CityBlastU-*.tgz | tail -n +$((KEEP+1)) | while read -r f; do mv "$f" "$HOME/.Trash/" 2>/dev/null; done
echo "backup $out $(du -h "$out" | cut -f1)"
