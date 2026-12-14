#!/usr/bin/env bash
# AG02 single-file test page (opens straight into AG02, level 37 in the picker). Run from the repo root.
#   BLAST_LIBS=<dir with three.min.js + rapier3d-compat-0.19.3/rapier.mjs> NODE_PATH=$(npm root -g) bash city-blast/levels-gd/AG02/build-test.sh out.html
set -e
OUT=${1:-AG02-test.html}; W=$(mktemp -d); K=$W/keep; mkdir -p $K
(cd src && KEEP=$K node tools/build-main.js $W/main.html >/dev/null)        # base = the main build up to the step before g7-hard
cp -r city-blast/pipeline7 $W/p7 && cp $K/31-polish.html $W/p7/base-main.html
cat city-blast/levels-gd/AG02/ag02.js >> $W/p7/engine.js                   # the AG02 builders (not in engine.js until Mac/Agents-Game merge them)
cat city-blast/levels-gd/AG02/ag02-tester.js >> $W/p7/tester.js            # the AG02 bot (P7.ringT), only for the gate runs
(cd city-blast/levels-gd/AG02 && node make-level.mjs >/dev/null)
node -e "const fs=require('fs');const L=JSON.parse(fs.readFileSync('city-blast/levels-gd/AG02/level.json'));L[0].charges={tnt:L[0].tntStart+1};fs.writeFileSync('$W/ag.json',JSON.stringify(L))"
(cd $W/p7 && CB_BASE=base-main.html node --input-type=module -e "import {buildHtml} from './build.mjs';import fs from 'fs';fs.writeFileSync('$W/out.html',buildHtml(JSON.parse(fs.readFileSync('$W/ag.json','utf8')),true))")
cp $W/out.html "$OUT"; echo "wrote $OUT"
