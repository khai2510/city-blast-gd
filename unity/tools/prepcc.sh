#!/bin/bash
# prepcc.sh (PREP 02/01/2027, U-352): a compile check WITHOUT Unity or MCP, for the PREP worktrees (.wt/claude, .wt/gemini).
# With the Roslyn compiler and the UnityEngine / UnityEditor assemblies that ship inside the Unity editor app, it builds under
# /tmp/prepcc/<editor version> (kept between runs): UGUI (UnityEngine.UI, a player and an editor flavour) and the Input System
# from the editor's built-in packages; then, from the worktree: Assets/Scripts/*.cs as the player (ENABLE_INPUT_SYSTEM and
# ENABLE_LEGACY_INPUT_MANAGER, like the project's "Both"), as UNITY_IOS, as UNITY_ANDROID, with UNITY_EDITOR, then
# Assets/Scripts/Editor + Assets/Editor (less McpWatchdog.cs: the MCP package is not here), and each bench body given
# (tools/bench/*.cs, wrapped in a method the way MCP execute_code runs it). UNITY_PURCHASING only with PREPCC_SA (below).
# Not Unity's own build: no project asmdef / package versions, no Burst / IL2CPP. Assets at C# 9 as Unity 6 (the loop's rule is
# C# 6: read the diff for that, the older files already use C# 7); the bench bodies at C# 6 (the loop's rule; execute_code's
# CodeDom path refuses newer, e.g. a lambda parameter named like a local of the body, CS0136). Without PREPCC_SA it reads nothing outside the worktree but the editor app. ~95 s the first time
# (the package libraries), ~60-90 s after. Exit 1 on any error.
# Usage: [PREPCC_SA=<a Library/ScriptAssemblies>] unity/tools/prepcc.sh [--wt <worktree root>] [<bench.cs> ...]
set -u
WTR=$(cd "$(dirname "$0")/../.." && pwd)
if [ "${1:-}" = "--wt" ]; then WTR=$(cd "$2" && pwd); shift 2; fi
PROJ="$WTR/unity/CityBlastU"
V=$(sed -n 's/^m_EditorVersion: *//p' "$PROJ/ProjectSettings/ProjectVersion.txt" | tr -d '\r')
APP="/Applications/Unity/Hub/Editor/$V/Unity.app/Contents"
S="$APP/Resources/Scripting"; PKG="$APP/Resources/PackageManager/BuiltInPackages"
DN="$S/DotNetSdk/dotnet"; CSC=$(ls "$S"/DotNetSdk/sdk/*/Roslyn/bincore/csc.dll 2>/dev/null | tail -1)
[ -x "$DN" ] && [ -n "$CSC" ] || { echo "prepcc: no dotnet / csc.dll in $S (editor $V)"; exit 2; }
O="/tmp/prepcc/$V"; mkdir -p "$O/ed" "$O/run"
VER="UNITY_6000_0_OR_NEWER;UNITY_2023_2_OR_NEWER;UNITY_2023_1_OR_NEWER;UNITY_2022_3_OR_NEWER;UNITY_2022_2_OR_NEWER;UNITY_2022_1_OR_NEWER;UNITY_2021_3_OR_NEWER;UNITY_2021_2_OR_NEWER;UNITY_2021_1_OR_NEWER;UNITY_2020_3_OR_NEWER;UNITY_2020_2_OR_NEWER;UNITY_2020_1_OR_NEWER;UNITY_2019_4_OR_NEWER;UNITY_2019_3_OR_NEWER;UNITY_2019_2_OR_NEWER;UNITY_2019_1_OR_NEWER"
ED="UNITY_EDITOR;UNITY_EDITOR_OSX"
# references: netstandard + every UnityEngine module (+ UnityEditor for the editor flavour)
if [ ! -s "$O/refs.rsp" ] || [ ! -s "$O/refsE.rsp" ]; then
  { echo "-r:\"$S/NetStandard/ref/2.1.0/netstandard.dll\""; echo "-r:\"$S/Managed/UnityEngine/Unity.Scripting.dll\""
    for f in "$S"/Managed/UnityEngine/UnityEngine*.dll; do echo "-r:\"$f\""; done; } > "$O/refs.rsp"
  { cat "$O/refs.rsp"; echo "-r:\"$S/Managed/UnityEditor.dll\""; for f in "$S"/Managed/UnityEngine/UnityEditor*.dll; do echo "-r:\"$f\""; done; } > "$O/refsE.rsp"
fi
# srcs <rsp> <find args...>: one quoted source path per line
srcs(){ local r="$1"; shift; find "$@" -name "*.cs" | sort | sed 's/.*/"&"/' > "$r"; }
# cc <name> <out dll> <log> <csc args...>: compile, print the errors / warnings (paths shortened), 0 = no error
cc(){
  local name="$1" out="$2" log="$3"; shift 3
  "$DN" exec "$CSC" -nologo -noconfig -nostdlib -t:library -langversion:"${CCLV:-9}" -nowarn:1701,1702 -out:"$out" "$@" > "$log" 2>&1
  local rc=$? ne nw; ne=$(grep -c ": error " "$log"); nw=$(grep -c ": warning " "$log")
  echo "$name: $([ $rc -eq 0 ] && echo ok || echo FAIL), $ne error(s), $nw warning(s)"
  grep -E ": (error|warning) " "$log" | sed -e "s#$WTR/##" -e "s#$PKG/##" -e "s#$O/run/##" | cut -c1-260 | sort -u | head -40
  return $rc
}
LIBQ=1
if [ ! -s "$O/UnityEngine.UI.dll" ] || [ ! -s "$O/ed/UnityEngine.UI.dll" ] || [ ! -s "$O/Unity.InputSystem.dll" ]; then
  echo "prepcc: building UGUI + Input System of editor $V into $O (once)"
  U="PACKAGE_PHYSICS;PACKAGE_PHYSICS2D;PACKAGE_ANIMATION;PACKAGE_UITOOLKIT;PACKAGE_INPUTSYSTEM;ENABLE_LEGACY_INPUT_MANAGER;ENABLE_INPUT_SYSTEM"
  srcs "$O/ugui.rsp" "$PKG/com.unity.ugui/Runtime/UGUI"
  cc "UGUI (player)" "$O/UnityEngine.UI.dll" "$O/ugui.log" -nowarn:0618,0649,0169,0414 @"$O/refs.rsp" -define:"$VER;$U" @"$O/ugui.rsp" || LIBQ=0
  cc "UGUI (editor)" "$O/ed/UnityEngine.UI.dll" "$O/uguiE.log" -nowarn:0618,0649,0169,0414 @"$O/refsE.rsp" -define:"$ED;$VER;$U" @"$O/ugui.rsp" || LIBQ=0
  find "$PKG/com.unity.inputsystem/InputSystem" -name "*.cs" -not -path "*/Plugins/InputForUI/*" -not -name "InputSystemUIInputModuleEditor.cs" | sort | sed 's/.*/"&"/' > "$O/is.rsp"
  cc "Input System (player)" "$O/Unity.InputSystem.dll" "$O/is.log" -unsafe -nowarn:0618,0649,0169,0414,0067 @"$O/refs.rsp" -r:"$O/UnityEngine.UI.dll" \
    -define:"UNITY_STANDALONE_OSX;$VER;UNITY_INPUT_SYSTEM_ENABLE_PHYSICS;UNITY_INPUT_SYSTEM_ENABLE_PHYSICS2D;UNITY_INPUT_SYSTEM_ENABLE_UI;ENABLE_INPUT_SYSTEM;ENABLE_LEGACY_INPUT_MANAGER" @"$O/is.rsp" || LIBQ=0
  [ $LIBQ -eq 1 ] || { echo "prepcc: the package libraries did not build (see $O/*.log); nothing checked"; rm -f "$O/UnityEngine.UI.dll" "$O/ed/UnityEngine.UI.dll" "$O/Unity.InputSystem.dll"; exit 2; }
fi
bad=0
G="ENABLE_LEGACY_INPUT_MANAGER;ENABLE_INPUT_SYSTEM"
# UNITY_PURCHASING (Services.cs, App.cs): the IAP package is not in the editor app. Only with PREPCC_SA=<a Library/ScriptAssemblies
# that holds UnityEngine.Purchasing*.dll> (opt-in: that folder is outside the worktree); else those branches are not checked.
IAP=(); SA="${PREPCC_SA:-}"
if [ -n "$SA" ] && [ -f "$SA/UnityEngine.Purchasing.dll" ]; then
  G="$G;UNITY_PURCHASING"
  for f in "$SA"/Purchasing.Common.dll "$SA"/UnityEngine.Purchasing*.dll "$SA"/Unity.Services.Core*.dll; do [ -f "$f" ] && IAP+=(-r:"$f"); done
  echo "prepcc: UNITY_PURCHASING on (${#IAP[@]} IAP assemblies from $SA)"
else echo "prepcc: UNITY_PURCHASING off (set PREPCC_SA to check those branches)"; fi
srcs "$O/run/game.rsp" "$PROJ/Assets/Scripts" -maxdepth 1
cc "Assets/Scripts (player)" "$O/run/GameP.dll" "$O/run/gameP.log" @"$O/refs.rsp" -r:"$O/UnityEngine.UI.dll" -r:"$O/Unity.InputSystem.dll" ${IAP[@]+"${IAP[@]}"} -define:"$VER;$G" @"$O/run/game.rsp" || bad=1
cc "Assets/Scripts (UNITY_IOS)" "$O/run/GameI.dll" "$O/run/gameI.log" @"$O/refs.rsp" -r:"$O/UnityEngine.UI.dll" -r:"$O/Unity.InputSystem.dll" ${IAP[@]+"${IAP[@]}"} -define:"UNITY_IOS;$VER;$G" @"$O/run/game.rsp" || bad=1
cc "Assets/Scripts (UNITY_ANDROID)" "$O/run/GameA.dll" "$O/run/gameA.log" @"$O/refs.rsp" -r:"$O/UnityEngine.UI.dll" -r:"$O/Unity.InputSystem.dll" ${IAP[@]+"${IAP[@]}"} -define:"UNITY_ANDROID;$VER;$G" @"$O/run/game.rsp" || bad=1
cc "Assets/Scripts (UNITY_EDITOR)" "$O/run/GameE.dll" "$O/run/gameE.log" @"$O/refsE.rsp" -r:"$O/ed/UnityEngine.UI.dll" -r:"$O/Unity.InputSystem.dll" ${IAP[@]+"${IAP[@]}"} -define:"$ED;$VER;$G" @"$O/run/game.rsp" || bad=1
if [ $bad -eq 0 ]; then
  { find "$PROJ/Assets/Scripts/Editor" "$PROJ/Assets/Editor" -name "*.cs" 2>/dev/null | grep -v "/McpWatchdog.cs$" | sort | sed 's/.*/"&"/'; } > "$O/run/ed.rsp"
  if [ -s "$O/run/ed.rsp" ]; then
    cc "Editor scripts (less McpWatchdog.cs)" "$O/run/GameEd.dll" "$O/run/ed.log" @"$O/refsE.rsp" -r:"$O/ed/UnityEngine.UI.dll" -r:"$O/Unity.InputSystem.dll" ${IAP[@]+"${IAP[@]}"} -r:"$O/run/GameE.dll" -define:"$ED;$VER;$G" @"$O/run/ed.rsp" || bad=1
  fi
  for b in "$@"; do
    n=$(basename "$b" .cs); w="$O/run/bench-$n.cs"
    { echo "using System; using System.Collections.Generic; using System.Reflection; using UnityEngine; using UnityEditor;"
      echo "public static class PrepccBench { public static object Run() {"; cat "$b"; echo; echo "} }"; } > "$w"
    refs=(-r:"$O/run/GameE.dll"); [ -s "$O/run/GameEd.dll" ] && refs+=(-r:"$O/run/GameEd.dll")
    CCLV=6 cc "bench $n (C# 6)" "$O/run/bench-$n.dll" "$O/run/bench-$n.log" @"$O/refsE.rsp" -r:"$O/ed/UnityEngine.UI.dll" -r:"$O/Unity.InputSystem.dll" ${IAP[@]+"${IAP[@]}"} "${refs[@]}" -define:"$ED;$VER;$G" "$w" || bad=1
  done
fi
[ $bad -eq 0 ] && echo "prepcc: OK" || echo "prepcc: ERRORS"
exit $bad
