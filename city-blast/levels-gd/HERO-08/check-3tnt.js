// HERO-08 gate "3 TNT like Khai" (04/12): every pair of neighbouring tower foot columns + 1 TNT on any wing ground column, one blast.
// Fails the level if any plan reaches 85 %.  NODE_PATH=$(npm root -g) BLAST_LIBS=<libs> node check-3tnt.js <game.html> <0..3 = quarter of the ring pairs>
const {chromium}=require('playwright'),fs=require('fs');const LIB=(process.env.BLAST_LIBS||'/dev/shm/cb-rel-libs')+'/';
(async()=>{const b=await chromium.launch({args:['--use-gl=swiftshader','--enable-unsafe-swiftshader']});const p=await b.newPage();
await p.route(/three\.min\.js/,r=>r.fulfill({body:fs.readFileSync(LIB+'three.min.js'),contentType:'application/javascript'}));
await p.route(/rapier\.mjs/,r=>r.fulfill({body:fs.readFileSync(LIB+'rapier3d-compat-0.19.3/rapier.mjs'),contentType:'application/javascript',headers:{'Access-Control-Allow-Origin':'*'}}));
await p.route('http://game.local/**',r=>r.fulfill({body:fs.readFileSync(require('path').resolve(process.argv[2])),contentType:'text/html'}));
await p.goto('http://game.local/');for(let i=0;i<80;i++){await p.waitForTimeout(500);if(await p.evaluate('!!(window.__blast&&__blast.test)'))break;}await p.waitForTimeout(1500);
const cols=JSON.parse(await p.evaluate(`(()=>{__blast.test.play(7,1);__blast.test.run(6);return JSON.stringify(__blast.lv7.info().filter(b=>b.bid==='A'&&b.key==='concrete'&&b.sy<4).map(b=>[b.i,+b.sx.toFixed(1),+b.sz.toFixed(1)]))})()`));
const ring=[[-4.5,-10.6],[-4.6,-6],[-4.5,-1.4],[0,-1.4],[4.5,-1.4],[4.6,-6],[4.5,-10.6],[0,-10.6]];const idx=xy=>cols.findIndex(c=>Math.abs(c[1]-xy[0])<0.3&&Math.abs(c[2]-xy[1])<0.3);
const pairs=ring.map((r,i)=>[idx(r),idx(ring[(i+1)%8])]).filter((_,i)=>i%4==+process.argv[3]||i%4==+process.argv[3]+4);
const wing=JSON.parse(await p.evaluate(`JSON.stringify(__blast.lv7.info().filter(b=>(b.bid==='B'||b.bid==='C')&&b.key==='concrete'&&b.sy<3).map(b=>[b.i,b.bid+':'+b.sx.toFixed(1)+','+b.sz.toFixed(1)]))`));
const combos=[];pairs.forEach(pr=>wing.forEach(w=>combos.push([pr[0],pr[1],w])));
const res=[];
for(const cb of combos){const r=JSON.parse(await p.evaluate(`(()=>{const T=__blast.test;T.play(7,1);T.run(6);[${cols[cb[0]][0]},${cols[cb[1]][0]},${cb[2][0]}].forEach(i=>T.charge('tnt',i,0,1,0));T.fire();const r=T.run(25);const I=__blast.lv7.info();const pp=x=>{const W=I.filter(b=>b.bid===x&&!b.an);return Math.round(100*W.filter(b=>b.st).length/W.length)};return JSON.stringify({pct:Math.round(r.pct*100),A:pp('A'),B:pp('B'),C:pp('C'),S:pp('S')})})()`));
 res.push([cols[cb[0]].slice(1)+' '+cols[cb[1]].slice(1)+' + '+cb[2][1],r]);}
res.sort((a,b)=>b[1].pct-a[1].pct);console.log('cols',JSON.stringify(cols.map(c=>c.slice(1))));res.slice(0,8).forEach(x=>console.log(x[1].pct,JSON.stringify(x[1]),x[0]));
console.log('>=85:',res.filter(x=>x[1].pct>=85).length,'of',res.length);await b.close()})();
