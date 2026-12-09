// Tự tìm lời giải lưu (Level 09/12): node mksol.js <game.html> <slots csv> -> one JSON line per slot: {lv,name,sol,pct}
const {chromium}=require('playwright'),fs=require('fs');const LIB=process.env.BLAST_LIBS+'/';
(async()=>{const b=await chromium.launch({args:['--use-gl=swiftshader','--enable-unsafe-swiftshader']});
const p=await (await b.newContext({viewport:{width:393,height:852}})).newPage();
await p.route(/fonts\.(googleapis|gstatic)/,r=>r.fulfill({status:200,body:'',contentType:'text/css'}));
await p.route(/three\.min\.js/,r=>r.fulfill({body:fs.readFileSync(LIB+'three.min.js'),contentType:'application/javascript'}));
await p.route(/rapier\.mjs/,r=>r.fulfill({body:fs.readFileSync(LIB+'rapier3d-compat-0.19.3/rapier.mjs'),contentType:'application/javascript',headers:{'Access-Control-Allow-Origin':'*'}}));
await p.route('http://game.local/**',r=>r.fulfill({body:fs.readFileSync(process.argv[2]),contentType:'text/html'}));
await p.goto('http://game.local/');for(let i=0;i<80;i++){await p.waitForTimeout(500);if(await p.evaluate('!!(window.__blast&&__blast.test&&__blast.lv7)'))break;}
await p.evaluate(()=>{window.EV=(i,sol)=>{const T=__blast.test;T.play(i,1);T.run(4);T.setStock({tnt:60});T.solve(sol);T.fire();T.run(30);return __blast.state().pct;};
 window.CAND=(i,face)=>{const T=__blast.test;T.play(i,1);T.run(4);const bids=[...new Set(__blast.lv7.info().filter(b=>b.bid&&!b.an&&!b.kp).map(b=>b.bid))];const out=[];
  bids.forEach(id=>{const ms=T.select(id+':'+face,0);ms.forEach((m,k)=>out.push(['tnt',id+':'+face,0,k]));});return out;};});
for(const lv of process.argv[3].split(',').map(Number)){const i=lv-1;
 const info=await p.evaluate(i=>({name:__blast.lv7.L()[i].name,tnt:__blast.lv7.L()[i].charges.tnt}),i);
 let S=[],pct=0;for(const f of ['z+','x+','x-','z-']){S=S.concat(await p.evaluate(([i,f])=>CAND(i,f),[i,f]));pct=await p.evaluate(([i,S])=>EV(i,S),[i,S]);if(pct>=0.9)break;}
 if(pct>=0.9){for(let k=S.length-1;k>=0;k--){const T2=S.slice(0,k).concat(S.slice(k+1));const q=await p.evaluate(([i,S])=>EV(i,S),[i,T2]);if(q>=0.88){S=T2;pct=q;}}}
 console.log(JSON.stringify({lv,name:info.name,tnt:info.tnt,n:S.length,pct:Math.round(pct*100),ok:pct>=0.85&&S.length<=info.tnt,sol:S}));}
await b.close();})();
