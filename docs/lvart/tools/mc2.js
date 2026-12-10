// node mc2.js game.html slot flags out.png : one page, screenshot at the same moment after load (deterministic camera)
const fs=require('fs'),path=require('path');const [F,SL,FLAGS,OUT]=process.argv.slice(2);const LIB=process.env.BLAST_LIBS;const {chromium}=require('playwright');
(async()=>{const b=await chromium.launch({args:['--use-gl=swiftshader','--enable-unsafe-swiftshader']});const p=await b.newPage({viewport:{width:393,height:852},deviceScaleFactor:1});
await p.route(/fonts\.(googleapis|gstatic)/,r=>r.fulfill({status:200,body:'',contentType:'text/css'}));
await p.route(/three\.min\.js/,r=>r.fulfill({body:fs.readFileSync(path.join(LIB,'three.min.js')),contentType:'application/javascript'}));
await p.route(/rapier\.mjs/,r=>r.fulfill({body:fs.readFileSync(path.join(LIB,'rapier3d-compat-0.19.3.mjs')),contentType:'application/javascript'}));
await p.route('http://game.local/**',r=>r.fulfill({body:fs.readFileSync(F),contentType:'text/html'}));
await p.goto('http://game.local/?dev=1'+(FLAGS&&FLAGS!=='-'?'&'+FLAGS:''));for(let i=0;i<80;i++){await p.waitForTimeout(500);if(await p.evaluate('!!(window.__blast&&__blast.test&&__blast.lv7)'))break;}
await p.evaluate(`__blast.test.play(${+SL-1},1)`);await p.waitForTimeout(12000);await p.screenshot({path:OUT});
console.log(await p.evaluate('JSON.stringify(__blast.lvart.legs)+" "+__blast.lvart.err'));await b.close();})();
