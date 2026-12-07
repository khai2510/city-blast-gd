#!/usr/bin/env bash
# UI QA harness setup: build the release candidate, put it (with local three.js / Rapier) in $QA_ROOT/site, start the server.
#   bash src/gemart/qa/setup.sh [build-name]      (from the repo root; build-name default "rel")
set -euo pipefail
ROOT=${QA_ROOT:-/tmp/cbqa}; B=${1:-rel}; mkdir -p "$ROOT/site/rapier" "$ROOT/shots" "$ROOT/libs"
if [ ! -f "$ROOT/site/three.min.js" ]; then
  (cd "$ROOT" && npm pack -s three@0.128.0 >/dev/null && tar -xzf three-0.128.0.tgz package/build/three.min.js && cp package/build/three.min.js site/ && rm -rf package three-0.128.0.tgz)   # r128 (the CDN host may be blocked here)
  (cd "$ROOT" && npm pack -s @dimforge/rapier3d-compat@0.19.3 >/dev/null && tar -xzf dimforge-rapier3d-compat-0.19.3.tgz && cp -r package/* site/rapier/ && rm -rf package dimforge-rapier3d-compat-0.19.3.tgz)
  cp "$ROOT/site/three.min.js" "$ROOT/libs/three.min.js"; mkdir -p "$ROOT/libs/rapier3d-compat-0.19.3"; cp -r "$ROOT/site/rapier/"* "$ROOT/libs/rapier3d-compat-0.19.3/"
fi
[ -d "$ROOT/node_modules/pngjs" ] || npm install --silent --no-save --prefix "$ROOT" pngjs@7.0.0   # uilint.js contrast sampling
(cd src && node tools/build-main.js "$ROOT/$B.html" | tail -1)
sed 's#https://cdnjs.cloudflare.com/ajax/libs/three.js/r128/three.min.js#three.min.js#;s#https://cdn.jsdelivr.net/npm/@dimforge/rapier3d-compat@0.19.3/rapier.mjs#./rapier/rapier.mjs#' "$ROOT/$B.html" > "$ROOT/site/$B.html"
curl -s -o /dev/null "http://localhost:${QA_PORT:-8098}/$B.html" || (setsid nohup node src/gemart/qa/serve.js >/dev/null 2>&1 < /dev/null &)
sleep 1; echo "ready: http://localhost:${QA_PORT:-8098}/$B.html  (check-fix1203e: BLAST_LIBS=$ROOT/libs)"
