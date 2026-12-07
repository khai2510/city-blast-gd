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
 await step('icons',async()=>{const p=await open(seed({level:4,coins:2000,pre:{t:{}},bst:{wreck:0,net:0,sky:0}}));await tap(p,'#play',1500);if(await sheetUp(p))await tap(p,'#bpPlay');await plan(p);await p.waitForTimeout(1500);
  const chips=await p.evaluate(()=>[...document.querySelectorAll('#bbar [data-k]')].map(b=>{const r=b.getBoundingClientRect();return {k:b.dataset.k,x:r.x+r.width/2,y:r.y+r.height/2}}));console.log('chips',JSON.stringify(chips));
  for(const c of chips){await p.touchscreen.tap(c.x,c.y);await p.waitForTimeout(1000);const up=await p.evaluate(()=>{const e=document.getElementById('bBuy');return e&&!e.classList.contains('hidden')});if(up){await shot(p,'buyrich-'+c.k);
     console.log(c.k,await p.evaluate(()=>['#bBuy .bhead','#bbName','#bbClose','#bbIcon','#bbBuy'].map(s=>{const e=document.querySelector(s);if(!e)return s+' -';const r=e.getBoundingClientRect(),cs=getComputedStyle(e);return s+' '+[r.x,r.y,r.width,r.height].map(v=>Math.round(v*2))+' fil:'+cs.filter+' '+(s==='#bbIcon'?e.innerHTML.slice(0,60):'')}).join(' | ')));await tap(p,'#bbClose',800)}}
  for(const k of ['wreck','net','sky']){const ok=await p.evaluate((k)=>{const s=window.__blast.b2;try{const e=document.getElementById('bNew');document.getElementById('bnIcon');}catch(e){}return 1},k);}
  await p.context().close()});
 await step('poor',async()=>{const p=await open(seed({level:4,coins:5,pre:{t:{}},bst:{wreck:0,net:0,sky:0}}));await tap(p,'#play',1500);if(await sheetUp(p))await tap(p,'#bpPlay');await plan(p);await p.waitForTimeout(1500);
  const chips=await p.evaluate(()=>[...document.querySelectorAll('#bbar [data-k]')].map(b=>{const r=b.getBoundingClientRect();return {k:b.dataset.k,x:r.x+r.width/2,y:r.y+r.height/2}}));
  for(const c of chips){await p.touchscreen.tap(c.x,c.y);await p.waitForTimeout(1000);const up=await p.evaluate(()=>{const e=document.getElementById('bBuy');return e&&!e.classList.contains('hidden')});if(up){await shot(p,'buypoor-'+c.k);console.log('poor',c.k,await p.evaluate(()=>{const e=document.getElementById('bbBuy');return e.disabled+' '+getComputedStyle(e).filter+' '+e.innerHTML.slice(0,140)}));await tap(p,'#bbClose',800)}}
  await p.context().close()});
 await step('bnew',async()=>{const p=await open(seed({level:4,coins:50,bseen:{},bst:{}}));await tap(p,'#play',1500);if(await sheetUp(p))await tap(p,'#bpPlay');await p.waitForTimeout(3000);
  for(let i=0;i<3;i++){const st=await p.evaluate(()=>{const b=window.__blast.b2;let q=b.queue();if(!q.length){b.grant('qa');q=b.queue()}const up=!document.getElementById('bNew').classList.contains('hidden');return {q,up}});console.log('bnew',JSON.stringify(st));
   if(!st.up){await p.evaluate(()=>window.__blast.b2.card())}await p.waitForTimeout(1500);const up=await p.evaluate(()=>!document.getElementById('bNew').classList.contains('hidden')&&document.getElementById('bNew').dataset.k);if(up){await shot(p,'bnew-'+up);await p.evaluate(()=>{const b=document.querySelector('#bNew button');b&&b.click()});await p.waitForTimeout(1200)}}
  await p.context().close()});
 await step('pickn',async()=>{const p=await open(seed({level:4,coins:300}));await tap(p,'#play',2200);await shot(p,'pickn');console.log('pickn',await p.evaluate(()=>['#bpLv','#bpClose','#bPick .bhead'].map(s=>{const e=document.querySelector(s);if(!e)return s+' -';const r=e.getBoundingClientRect();return s+' '+[r.x,r.y,r.width,r.height].map(v=>Math.round(v*2))}).join(' | ')));await p.context().close()});
 await browser.close()})().catch(e=>{console.error(e);process.exit(1)});
