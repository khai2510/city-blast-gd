#!/usr/bin/env node
/* U-42 (18/12): spread of the sample plan on the web build (Unity varies run to run, the web is deterministic). Run k > 0 adds a small
 * random horizontal velocity (+-AMP/2 m/s, default 0.1, seeded by k) to every body one frame after BLAST; run 0 = the plain plan.
 *   NODE_PATH=<playwright> node unity/tools/levelgen/spread.js /tmp/game-u.html 1,2 20      (ONE=1: sol[0] only = the one-TNT test)
 * L.solW (multi-wave levels, U-62 L10): wave 1 = solW[0] (jittered), then solW[1..] one BLAST each; the % is the last wave's.
 * Prints per slot: avg, min and every wave-1 %. Bar for L1-5 (Khai 18/12): Unity >= 10 runs, avg >= 90, none < 85; Unity ran L1 ~5 points
 * under the web plan, so aim the web spread at avg >= 94, min >= 90. */
'use strict';

const path=require('path'),fs=require('fs');const {chromium}=require('playwright');
const FILE=path.resolve(process.argv[2]),SL=(process.argv[3]||'1').split(',').map(Number),N=+(process.argv[4]||10),LIBS=process.env.BLAST_LIBS || '/tmp/cb-libs/lib';
(async()=>{const br=await chromium.launch({args:['--use-gl=swiftshader','--enable-unsafe-swiftshader']});
for(const s of SL){const p=await (await br.newContext({viewport:{width:393,height:852}})).newPage();
await p.route(/fonts\.(googleapis|gstatic)\.com/,r=>r.fulfill({status:200,body:'',contentType:'text/css'}));
await p.route(/cdnjs\.cloudflare\.com/,r=>r.fulfill({body:fs.readFileSync(path.join(LIBS,'three.min.js')),contentType:'application/javascript'}));
await p.route(/rapier\.mjs/,r=>r.fulfill({body:fs.readFileSync(path.join(LIBS,'rapier3d-compat-0.19.3/rapier.mjs')),contentType:'application/javascript',headers:{'Access-Control-Allow-Origin':'*'}}));
await p.goto('file://'+FILE+'?debug=1&x=1');
await p.waitForFunction(()=>window.__blast&&window.__blast.test&&window.__blastI,null,{timeout:120000});
const out=[];for(let k=0;k<N;k++){out.push(await p.evaluate(`(function(){var T=window.__blast.test;T.play(${s-1},1);T.solve(${process.env.ONE?"[T.level().sol[0]]":"T.level().solW?T.level().solW[0]:undefined"});T.fire();T.step(1);var sd=${k*9973+17};function rnd(){sd=(sd*16807)%2147483647;return sd/2147483647-0.5;}if(${k}>0)window.__blastI.blocks().forEach(function(b){if(b.anchor||b.dead||!b.rb)return;var v=b.rb.linvel();b.rb.setLinvel({x:v.x+rnd()*${process.env.AMP||0.1},y:v.y,z:v.z+rnd()*${process.env.AMP||0.1}},true);});var x=T.run(14);var W=T.level().solW;if(W&&!${process.env.ONE?1:0}){for(var w=1;w<W.length&&x.phase!=='done';w++){T.solve(W[w]);if(!T.fire())break;x=T.run(14);}}return Math.round(x.pct*1000)/10;})()`));}
const avg=out.reduce((a,b)=>a+b,0)/out.length;console.log('L'+s,'avg',avg.toFixed(1),'min',Math.min(...out),JSON.stringify(out));await p.close();}
await br.close();})();
