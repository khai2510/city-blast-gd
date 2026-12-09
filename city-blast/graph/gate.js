// Level WS gates (Khai 04/12 evening): rest 0 down, best 3-TNT plan < 50 %, best half-TNT plan < 85 % (one blast each).
// node gate.js <game.html> <level 1-based> [nRandom3=40] [nHalf=40]
const {chromium}=require('playwright'),fs=require('fs');const LIB=(process.env.BLAST_LIBS||'')+'/';
(async()=>{const [F,LV,NR,NH]=process.argv.slice(2);const nR=+(NR||40),nH=+(NH||40);
const b=await chromium.launch({args:['--use-gl=swiftshader','--enable-unsafe-swiftshader']});const p=await b.newPage();
await p.route(/three\.min\.js/,r=>r.fulfill({body:fs.readFileSync(LIB+'three.min.js'),contentType:'application/javascript'}));
await p.route(/rapier\.mjs/,r=>r.fulfill({body:fs.readFileSync(LIB+'rapier3d-compat-0.19.3/rapier.mjs'),contentType:'application/javascript',headers:{'Access-Control-Allow-Origin':'*'}}));
await p.route('http://game.local/**',r=>r.fulfill({body:fs.readFileSync(F),contentType:'text/html'}));
await p.goto('http://game.local/');for(let i=0;i<80;i++){await p.waitForTimeout(500);if(await p.evaluate('!!(window.__blast&&__blast.test)'))break;}await p.waitForTimeout(1500);
if(process.env.TUNE)await p.evaluate(`(()=>{const T=${process.env.TUNE};for(const k in T){const L=__blast.lv7.L()[k-1];for(const path in T[k]){const ks=path.split('.');let o=L;while(ks.length>1)o=o[ks.shift()];o[ks[0]]=T[k][path];}}})()`);   // TUNE env as bots.js (Level 09/12)

const idx=+LV-1;
const G=JSON.parse(await p.evaluate(`(()=>{__blast.test.play(${idx},1);__blast.test.run(6);const I=__blast.lv7.info();const L=__blast.lv7.L()[${idx}];
 const bs={};I.filter(b=>b.bid&&!b.an&&!b.kp).forEach(b=>{bs[b.bid]=Math.min(bs[b.bid]??1e9,b.sy)});
 const g=I.filter(b=>b.bid&&!b.an&&!b.kp&&b.sy<bs[b.bid]+2.5&&b.h>0.5).map(b=>({i:b.i,bid:b.bid,x:b.sx,z:b.sz,key:b.key}));
 const r=__blast.test.run(20);return JSON.stringify({g,B:(L.charges&&L.charges.tnt)||0,rest:Math.round(r.pct*1000)/10,n:I.filter(b=>b.bid&&!b.an).length,name:L.name})})()`));
const run=async(ids)=>JSON.parse(await p.evaluate(`(()=>{const T=__blast.test;T.play(${idx},1);T.run(6);[${ids.join(',')}].forEach(i=>T.charge('tnt',i,0,1,0));T.fire();const r=T.run(25);let mt=0,md=0;__blast.lv7.info().filter(b=>b.bid&&!b.an&&!b.kp).forEach(b=>{const m=b.m||1;mt+=m;if(b.dead||(b.sy-b.y)>1.5)md+=m});return JSON.stringify([Math.round(r.pct*100),Math.round(100*md/Math.max(1,mt))])})()`));   // [score %, mass-only % (Khai 08/12 (ii): gate 3/4 by mass on tall-hero levels)]
let s=11;const rnd=()=>{s=(s*16807)%2147483647;return s/2147483647};const g=G.g,pick=a=>a[Math.floor(rnd()*a.length)];
const hero=g.filter(m=>m.bid==='A'&&/post|bk|concrete|g7/.test(m.key));const dmin=Math.min(...hero.map(m=>Math.min(...hero.filter(n=>n!==m).map(n=>Math.hypot(m.x-n.x,m.z-n.z)))));const pairs=[];hero.forEach((m,i)=>hero.forEach((n,j)=>{if(j>i&&Math.hypot(m.x-n.x,m.z-n.z)<Math.max(5.5,dmin*1.5))pairs.push([m,n])}));
const r3=[];
for(const pr of pairs) for(let k=0;k<4;k++){const t=pick(g.filter(m=>m!==pr[0]&&m!==pr[1]));r3.push([...(await run([pr[0].i,pr[1].i,t.i])),'AA'+t.bid+':'+[pr[0],pr[1],t].map(m=>m.x+','+m.z).join(';')]);}
for(let k=0;k<nR;k++){const pk=[];while(pk.length<3){const m=pick(g);if(!pk.includes(m))pk.push(m)}r3.push([...(await run(pk.map(m=>m.i))),pk.map(m=>m.bid).join('')+':'+pk.map(m=>m.x.toFixed(1)+','+m.z.toFixed(1)).join(';')]);}
r3.sort((a,c)=>c[0]-a[0]);const best3mass=Math.max(...r3.map(x=>x[1]));
const H=Math.floor(G.B/2),rh=[];const bids=[...new Set(g.map(m=>m.bid))];
for(let k=0;k<nH;k++){const pk=[];
 if(k%2===0&&pairs.length){const pr=pick(pairs);pk.push(pr[0],pr[1]);}   // half the plans start with the lesson pair
 let guard=0;while(pk.length<H&&guard++<200){const bd=bids[(k+pk.length)%bids.length];const c=g.filter(m=>m.bid===bd&&!pk.includes(m));const m=c.length?pick(c):pick(g);if(!pk.includes(m))pk.push(m)}
 rh.push([...(await run(pk.map(m=>m.i))),pk.map(m=>m.bid).join('')+':'+pk.map(m=>m.x.toFixed(1)+','+m.z.toFixed(1)).join(';')]);}
rh.sort((a,c)=>c[0]-a[0]);const bestHalfMass=Math.max(...rh.map(x=>x[1]));
console.log(JSON.stringify({lv:+LV,name:G.name,B:G.B,members:G.n,ground:g.length,pairs:pairs.length,rest:G.rest,best3:r3[0][0],best3mass,top3:r3.slice(0,4).map(x=>x.join('@')),n3:r3.length,half:H,bestHalf:rh[0][0],bestHalfMass,topHalf:rh.slice(0,3).map(x=>x.join('@')),halfWins:rh.filter(x=>x[0]>=85).length+'/'+rh.length,
 gate3:r3[0][0]<50?'PASS':'FAIL',gateHalf:rh[0][0]<85?'PASS':'FAIL'}));await b.close()})();
