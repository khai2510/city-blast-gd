#!/bin/bash
# Claude chuẩn bị giả: nếu có $DRY_PREP_PLAN = commit thì sửa Game.cs trong worktree hiện tại và commit vào wt-claude.
act=$(cat "$DRY_PREP_PLAN" 2>/dev/null); rm -f "$DRY_PREP_PLAN"
echo "dry-prep pwd=$(pwd) branch=$(git rev-parse --abbrev-ref HEAD) act=$act"
git merge -q ws-unity >/dev/null 2>&1 || git merge --abort
if [ "$act" = commit ]; then
  echo "// prep claude $RANDOM" >> unity/CityBlastU/Assets/Scripts/Game.cs
  git add unity/CityBlastU/Assets/Scripts/Game.cs && git commit -qm "unity: [U-02] chuẩn bị ngoài lượt"
fi
