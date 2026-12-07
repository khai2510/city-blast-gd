// City Blast! Art WS UI QA capture. Env: QA_ROOT (default /tmp/cbqa; site/ = served builds), QA_SET (shots/<set>/), QA_PORT. See README.md.
'use strict';
const fs=require('fs');const {chromium}=require('playwright');
const [DEVN,BUILD,ONLY]=process.argv.slice(2);
const DEVS={i15:{w:393,h:852,sa:'sa=59,0,34,0'},se:{w:375,h:667,sa:'sa=20,0,0,0'}};const DEV=DEVS[DEVN];
const ROOT=process.env.QA_ROOT||'/tmp/cbqa';const OUT=ROOT+'/shots/'+(process.env.QA_SET||'raw')+'/'+DEVN+'-'+BUILD+'-';
const URL='http://localhost:'+(process.env.QA_PORT||8098)+'/'+BUILD+'.html';
const HTML=fs.readFileSync(ROOT+'/site/'+BUILD+'.html','utf8');
const K='blastRush.save.v2';
const SIG=(()=>{const m=HTML.match(/SLOTS = (\[[-0-9,]+\])/);return m?'s:'+m[1].slice(1,-1):null})();
const ALL=['tnt','timber','dbltap','t2l1','t2l2','t2ref','blast','brick','concrete','keep','rotate','steel','wreck','steps','rc','net','glass','sky','barrels','trap'];
const done=(but)=>{const o={};ALL.filter(k=>!(but||[]).includes(k)).forEach(k=>{o[k]={c:1,f:1}});return o};
const seed=(o)=>`(()=>{try{if(!sessionStorage.getItem('fxSeed')){sessionStorage.setItem('fxSeed','1');${SIG?`localStorage.setItem('${K}.lv7o','${SIG}');`:''}localStorage.setItem('${K}',${JSON.stringify(JSON.stringify(Object.assign({cv:6,level:0,coins:0,upg:{power:0,charge:0,magnet:0,slowmo:0},best:{},mute:true,music:false,tutv:2,intro:done(),zh:1,bseen:{wreck:2,net:2,sky:2},bst:{},pre:{t:{wreck:1,net:1,sky:1}}},o)))});}}catch(e){}})()`;
let browser;
async function open(save){const ctx=await browser.newContext({viewport:{width:DEV.w,height:DEV.h},hasTouch:true,isMobile:true,deviceScaleFactor:2});const p=await ctx.newPage();
 await p.route(/fonts\.(googleapis|gstatic)\.com/,r=>r.continue().catch(()=>r.abort()));
 if(save)await p.addInitScript(save);await p.goto(URL+'?'+DEV.sa);await p.waitForFunction(()=>window.__blast,null,{timeout:120000});await p.waitForTimeout(1500);
 await p.waitForFunction(()=>!document.getElementById('hmStudio'),null,{timeout:15000}).catch(()=>{});await p.waitForTimeout(1500);return p}
const rect=(p,s)=>p.evaluate((s)=>{const e=document.querySelector(s);if(!e)return null;const r=e.getBoundingClientRect(),cs=getComputedStyle(e);return r.width>0&&cs.display!=='none'&&cs.visibility!=='hidden'?{x:r.left,y:r.top,w:r.width,h:r.height}:null},s);
const tap=async(p,s,w)=>{const b=await rect(p,s);if(!b)throw new Error('no '+s);await p.touchscreen.tap(b.x+b.w/2,b.y+b.h/2);await p.waitForTimeout(w==null?800:w)};
const sheetUp=(p)=>p.evaluate(()=>{const e=document.getElementById('bPick');return !!(e&&!e.classList.contains('hidden')&&e.getBoundingClientRect().height>0)});
const plan=(p)=>p.waitForFunction(()=>window.__blast.state().phase==='plan'&&window.__blast.state().screen==='game',null,{timeout:120000,polling:200});
const shot=(p,n)=>p.screenshot({path:OUT+n+'.png'});
const run=(n)=>!ONLY||ONLY.split(',').includes(n);
(async()=>{browser=await chromium.launch();
 const step=async(n,f)=>{if(!run(n))return;try{await f();console.log('ok',n)}catch(e){console.log('ERR',n,e.message.slice(0,200))}};
 await step('buy',async()=>{const p=await open(seed({level:4,coins:300,pre:{t:{}},bst:{wreck:0,net:0,sky:0}}));await tap(p,'#play',1500);if(await sheetUp(p)){await shot(p,'pick0');await tap(p,'#bpPlay')}await plan(p);await p.waitForTimeout(1500);
  await shot(p,'hud0');
  const chips=await p.evaluate(()=>[...document.querySelectorAll('button')].filter(b=>{const r=b.getBoundingClientRect();return r.width>40&&r.width<90&&r.top>innerHeight-200&&getComputedStyle(b).display!=='none'}).map(b=>{const r=b.getBoundingClientRect();return {id:b.id,c:b.className,x:r.x+r.width/2,y:r.y+r.height/2}}));console.log('chips',JSON.stringify(chips));
  for(const c of chips){await p.touchscreen.tap(c.x,c.y);await p.waitForTimeout(1000);const up=await p.evaluate(()=>{const e=document.getElementById('bBuy');return e&&!e.classList.contains('hidden')});if(up){await shot(p,'buy-'+(c.id||c.c).replace(/\W+/g,'_'));await tap(p,'#bbClose',800).catch(e=>console.log(e.message))}else{await shot(p,'chiptap-'+(c.id||c.c).replace(/\W+/g,'_'))}}
  await p.evaluate(()=>{try{toast('Tap the building')}catch(e){console.log(e)}});await p.waitForTimeout(300);await shot(p,'toast');
  await p.evaluate(()=>{try{toast('Not enough coins for this booster pack right now')}catch(e){}});await p.waitForTimeout(300);await shot(p,'toast2');
  await p.context().close()});
 await step('buypoor',async()=>{const p=await open(seed({level:4,coins:5,bst:{wreck:0,net:0,sky:0}}));await tap(p,'#play',1500);if(await sheetUp(p)){await shot(p,'pickpoor');
   const t=await p.evaluate(()=>[...document.querySelectorAll('#bpTiles > *')].map(e=>{const r=e.getBoundingClientRect();return {x:r.x+r.width/2,y:r.y+r.height/2}}));if(t[0]){await p.touchscreen.tap(t[0].x,t[0].y);await p.waitForTimeout(1000);await shot(p,'pickbuy')}}
  await p.context().close()});
 await step('mapbot',async()=>{const p=await open(seed({level:19,coins:300}));await tap(p,'#uicMapB',2500);await p.evaluate(()=>{const s=document.getElementById('cmScroll');s.scrollTop=s.scrollHeight});await p.waitForTimeout(1200);await shot(p,'mapbot');
  await p.evaluate(()=>{const s=document.getElementById('cmScroll');s.scrollTop=0});await p.waitForTimeout(1200);await shot(p,'maptop');await p.context().close()});
 for(const L of [1,2,3,5,7,9,12]){await step('tut'+L,async()=>{const p=await open(seed({level:L,coins:50,intro:{},tutv:0,bseen:{}}));await tap(p,'#play',1500);if(await sheetUp(p))await tap(p,'#bpPlay');
   for(let k=0;k<4;k++){await p.waitForTimeout(2500);await shot(p,'tut'+L+'-'+k)}await p.context().close()})}
 await browser.close()})().catch(e=>{console.error(e);process.exit(1)});
