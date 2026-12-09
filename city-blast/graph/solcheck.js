// Kiểm lời giải lưu (L.sol) từng màn: node solcheck.js <game.html> <slots csv>; env BLAST_LIBS, NODE_PATH
const {chromium}=require('playwright'),fs=require('fs');const LIB=process.env.BLAST_LIBS+'/';
(async()=>{const b=await chromium.launch({args:['--use-gl=swiftshader','--enable-unsafe-swiftshader']});
for(const lv of process.argv[3].split(',').map(Number)){const p=await (await b.newContext({viewport:{width:393,height:852}})).newPage();
await p.route(/fonts\.(googleapis|gstatic)/,r=>r.fulfill({status:200,body:'',contentType:'text/css'}));
await p.route(/three\.min\.js/,r=>r.fulfill({body:fs.readFileSync(LIB+'three.min.js'),contentType:'application/javascript'}));
await p.route(/rapier\.mjs/,r=>r.fulfill({body:fs.readFileSync(LIB+'rapier3d-compat-0.19.3/rapier.mjs'),contentType:'application/javascript',headers:{'Access-Control-Allow-Origin':'*'}}));
await p.route('http://game.local/**',r=>r.fulfill({body:fs.readFileSync(process.argv[2]),contentType:'text/html'}));
await p.goto('http://game.local/');for(let i=0;i<80;i++){await p.waitForTimeout(500);if(await p.evaluate('!!(window.__blast&&__blast.test&&__blast.lv7)'))break;}
const r=await p.evaluate((i)=>{const T=__blast.test,L=__blast.lv7.L()[i];T.play(i,1);T.run(4);const s=L.sol;if(!s)return {name:L.name,sol:null};
T.setStock({tnt:40});const v=T.solve(s);T.fire();T.run(30);const st=__blast.state();return {name:L.name,n:s.length,res:v.join(' '),pct:st.pct,result:st.result&&st.result.win,phase:st.phase};},lv-1);
console.log(lv,JSON.stringify(r).slice(0,300));await p.close();}
await b.close();})();
