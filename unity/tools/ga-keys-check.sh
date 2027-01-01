#!/bin/bash
# U-315: is a GameAnalytics key anywhere in this repo? The repo is public: a key in a file or a commit must never happen.
# Prints counts and file names only, never a key. Exit 0 = clean, 1 = a key was found, 2 = could not check.
# Usage (from any worktree of the repo): bash unity/tools/ga-keys-check.sh [key file]   (default ~/cb-keys/gameanalytics.json)
set -u
keys="${1:-$HOME/cb-keys/gameanalytics.json}"
case "$keys" in /*) ;; *) keys="$PWD/$keys";; esac
top=$(git rev-parse --show-toplevel 2>/dev/null) || { echo "ga-keys-check: not inside a git repo"; exit 2; }
[ -r "$keys" ] || { echo "ga-keys-check: no key file at $keys"; exit 2; }
tmp=$(mktemp -d "${TMPDIR:-/tmp}/gakeys.XXXXXX") || exit 2
chmod 700 "$tmp"
trap 'rm -rf "$tmp"' EXIT
# the values of the GameAnalytics form only ("<32 hex>" game keys, "<40 hex>" secret keys), one per line, never shown
grep -oE '"[0-9a-fA-F]{40}"|"[0-9a-fA-F]{32}"' "$keys" | tr -d '"' | sort -u > "$tmp/pat"
chmod 600 "$tmp/pat"
n=$(grep -c . "$tmp/pat")
[ "$n" -gt 0 ] || { echo "ga-keys-check: no value of the GameAnalytics form in $keys"; exit 2; }
cd "$top" || exit 2
found=0
echo "ga-keys-check: $n key values from $keys (not shown), repo $top"

# 1. tracked files (the working tree)
t=$(git grep -I -F -i -l -f "$tmp/pat" 2>/dev/null || true)
if [ -n "$t" ]; then found=1; echo "  FOUND in tracked files:"; echo "$t" | sed 's/^/    /'; else echo "  tracked files: 0"; fi

# 2. untracked files git would offer to add (not ignored)
u=$(git ls-files -o --exclude-standard -z | xargs -0 grep -I -F -i -l -f "$tmp/pat" 2>/dev/null || true)
if [ -n "$u" ]; then found=1; echo "  FOUND in untracked files (not ignored: one git add away):"; echo "$u" | sed 's/^/    /'; else echo "  untracked, not ignored files: 0"; fi

# 3. staged changes
s=$(git diff --cached -U0 2>/dev/null | grep -c -F -i -f "$tmp/pat" || true)
if [ "${s:-0}" -gt 0 ]; then found=1; echo "  FOUND in staged changes: $s lines"; else echo "  staged changes: 0"; fi

# 4. commits of every branch since a day before the key file existed (a key cannot be older than its file)
mt=$(stat -f %m "$keys" 2>/dev/null || stat -c %Y "$keys" 2>/dev/null || echo 0)
since=$(( mt > 86400 ? mt - 86400 : 0 ))
sinceTxt=$(date -r "$since" '+%Y-%m-%d %H:%M' 2>/dev/null || date -d "@$since" '+%Y-%m-%d %H:%M' 2>/dev/null || echo "1970-01-01 00:00")
c=$(git log --all --since="$sinceTxt" -p --no-textconv --no-color 2>/dev/null | grep -c -F -i -f "$tmp/pat" || true)
nc=$(git rev-list --all --since="$sinceTxt" 2>/dev/null | wc -l | tr -d ' ')
if [ "${c:-0}" -gt 0 ]; then found=1; echo "  FOUND in commits since $sinceTxt: $c lines (git log --all -p); do not push, tell the Lead"; else echo "  commits since $sinceTxt (all branches, $nc commits): 0"; fi

# 5. the build copy's key file stays out of git (Assets/Resources/.gitignore: GaKeys.*; .git/info/exclude as a second line)
kf=unity/CityBlastU/Assets/Resources/GaKeys.json
for p in "$kf" "$kf.meta"; do
  r=$(git check-ignore -v "$p" 2>/dev/null | cut -f1)
  if [ -n "$r" ]; then echo "  $p ignored by git: yes ($r)"; else found=1; echo "  $p ignored by git: NO (Assets/Resources/.gitignore must say GaKeys.*)"; fi
done
ex="$(git rev-parse --git-common-dir)/info/exclude"
if grep -q 'GaKeys' "$ex" 2>/dev/null; then echo "  $ex: has GaKeys"; else echo "  $ex: no GaKeys line (not needed while the .gitignore line is there)"; fi
if [ -n "$(git ls-files -- 'unity/CityBlastU/Assets/Resources/GaKeys*')" ]; then found=1; echo "  FOUND: a GaKeys file is tracked by git"; fi
[ -e "$kf" ] && echo "  note: this copy has $kf (only the build copies ~/cb-tf, ~/cb-apk should)"

if [ "$found" -eq 0 ]; then echo "OK: no GameAnalytics key in this repo"; exit 0; fi
echo "KEY FOUND: remove it before any push (and ask Khai to make new keys if it was ever pushed)"
exit 1
