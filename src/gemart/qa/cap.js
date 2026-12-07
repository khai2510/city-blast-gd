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
const st=(p)=>p.evaluate(()=>{const s=window.__blast.state();return {ph:s.phase,sc:s.screen,left:s.left,res:s.result?{ok:s.result.ok}:null}});
const members=(p)=>p.evaluate(([W,H])=>window.__blast.members().filter(m=>m.pickable&&!m.keep&&!m.hitKeep&&!m.prop&&m.onScreen&&m.standing&&m.sx>40&&m.sx<W-40&&m.sy>140&&m.sy<H-160).map(m=>({f:m.floor,sx:Math.round(m.sx),sy:Math.round(m.sy)})),[DEV.w,DEV.h]);
const shot=(p,n)=>p.screenshot({path:OUT+n+'.png'});
const resUp=(p)=>p.evaluate(()=>{const r=document.getElementById('result');return !!(r&&!r.classList.contains('hidden')&&window.__blast.state().result)});
const waitCard=async p=>{for(let k=0;k<20;k++){await p.waitForTimeout(500);const up=await p.evaluate(()=>{const e=document.querySelector('#result .card');return !!(e&&e.checkVisibility({opacityProperty:true})&&getComputedStyle(e).opacity>0.95)});if(up&&k>3)break}};
const run=(n)=>!ONLY||ONLY.split(',').includes(n);
(async()=>{browser=await chromium.launch();
 const step=async(n,f)=>{if(!run(n))return;try{await f();console.log('ok',n)}catch(e){console.log('ERR',n,e.message.slice(0,200))}};
 await step('home1',async()=>{const p=await open(seed({level:0,coins:0}));await shot(p,'home1');await p.context().close()});
 await step('home20',async()=>{const p=await open(seed({level:19,coins:300}));await shot(p,'home20');
  await tap(p,'#uicMapB',2500);await shot(p,'mapcur');await p.evaluate(()=>{const s=document.getElementById('cmScroll');s.scrollTop=0});await p.waitForTimeout(1200);await shot(p,'maptop');await tap(p,'#cmBack',1500);
  await tap(p,'#gearBtn',1200);await shot(p,'settings');await tap(p,'#setClose',1000);
  await tap(p,'#toShop',1500);await shot(p,'shop');await p.context().close()});
 await step('picker',async()=>{const p=await open(seed({level:33,coins:300}));await tap(p,'#play',2200);await shot(p,'picker');await p.context().close()});
 await step('tut',async()=>{const p=await open(seed({level:0,coins:0,intro:done(['dbltap','t2l1','t2l2'])}));await tap(p,'#play',1500);if(await sheetUp(p))await tap(p,'#bpPlay');
  await p.waitForFunction(()=>{const h=document.getElementById('hand'),m=document.getElementById('inMom');return h&&!h.classList.contains('hidden')&&m&&!m.classList.contains('hidden')},null,{timeout:60000,polling:250}).catch(()=>{});
  await p.waitForTimeout(1200);await shot(p,'tut');await p.context().close()});
 await step('l2',async()=>{const p=await open(seed({level:1,coins:100}));await tap(p,'#play',1500);if(await sheetUp(p))await tap(p,'#bpPlay');await plan(p);await p.waitForTimeout(1500);
  await shot(p,'l2plan');const ms=await members(p);if(ms.length){await p.touchscreen.tap(ms[0].sx,ms[0].sy);await p.waitForTimeout(900)}await shot(p,'l2placed');
  await tap(p,'#pauseBtn',1200);await shot(p,'pause');await tap(p,'#pmResume',1000);
  const t0=Date.now();while(!(await resUp(p))&&Date.now()-t0<400000){const s=await st(p);if(s.ph==='plan'&&s.sc==='game'){for(let k=0;k<3;k++){const z=await st(p);if(!z.left||z.ph!=='plan')break;const mm=await members(p);if(!mm.length)break;const m=mm.sort((a,b)=>b.f-a.f)[0];await p.touchscreen.tap(m.sx,m.sy);await p.waitForTimeout(600)}if((await st(p)).ph==='plan')await tap(p,'#blast',300).catch(()=>{})}await p.waitForTimeout(1000)}
  await waitCard(p);console.log('lose res',JSON.stringify((await st(p)).res));await shot(p,'lose');await p.context().close()});
 await step('win',async()=>{const p=await open(seed({level:0,coins:0}));await tap(p,'#play',1500);if(await sheetUp(p))await tap(p,'#bpPlay');
  const t0=Date.now();while(!(await resUp(p))&&Date.now()-t0<150000){const s=await st(p);if(s.ph==='plan'&&s.sc==='game'){for(let k=0;k<4;k++){const z=await st(p);if(!z.left||z.ph!=='plan')break;const mm=await members(p);if(!mm.length)break;const m=mm.sort((a,b)=>a.f-b.f||b.sy-a.sy)[0];await p.touchscreen.tap(m.sx,m.sy);await p.waitForTimeout(600)}if((await st(p)).ph==='plan')await tap(p,'#blast',300).catch(()=>{})}else{await p.mouse.click(DEV.w/2,DEV.h/2).catch(()=>{})}await p.waitForTimeout(1000)}
  await waitCard(p);console.log('win res',JSON.stringify((await st(p)).res));await shot(p,'win');await p.context().close()});
 await step('win2',async()=>{const p=await open(seed({level:2,coins:50}));await tap(p,'#play',1500);if(await sheetUp(p))await tap(p,'#bpPlay');await plan(p);await p.waitForTimeout(1500);
  const ms=await members(p);const keepI=await p.evaluate(([x,y])=>window.__blast.test.pickAt(x,y),[ms[0].sx,ms[0].sy]);
  await p.evaluate((k)=>{const bl=window.__blast.test.blocks();bl.forEach((b,i)=>{if(i!==k&&!b.keep&&!b.anchor)try{window.__blast.test.remove(i)}catch(e){}})},keepI);
  await p.waitForTimeout(500);await p.touchscreen.tap(ms[0].sx,ms[0].sy);await p.waitForTimeout(800);await tap(p,'#blast',500).catch(async e=>{console.log('fire',await p.evaluate(()=>window.__blast.test.fire()))});
  for(let k=0;k<30;k++){await p.waitForTimeout(700);if(k>8&&k%3)continue;const v=await p.evaluate(()=>{const r=document.getElementById('result');return [window.__blast.state().phase,window.__blast.state().screen,r&&!r.classList.contains('hidden'),r&&getComputedStyle(r).opacity].join(',')});console.log(k,v);await shot(p,'wf'+k)}
  console.log('win2 res',JSON.stringify((await st(p)).res));await shot(p,'win2');await p.waitForTimeout(2500);await shot(p,'win2b');await p.context().close()});
 await browser.close()})().catch(e=>{console.error(e);process.exit(1)});
