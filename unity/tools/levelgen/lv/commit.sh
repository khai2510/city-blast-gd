#!/bin/bash
# commit.sh "<lời nhắn>" <file…> : nhiều tay cùng commit ở một worktree, chờ nhau qua khoá. Không push.
m=$1; shift; cd "$(dirname "$0")/../../../.." || exit 1; [ "$(git rev-parse --abbrev-ref HEAD)" = wt-levels ] || { echo "sai nhánh"; exit 1; }
until mkdir /tmp/u301/git 2>/dev/null; do sleep 0.3; done; trap 'rmdir /tmp/u301/git' EXIT
git add -- "$@" && git commit -q -m "$m" -m "Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>" -- "$@"; git log -1 --format='%h %s'
