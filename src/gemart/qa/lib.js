// Shared Playwright helpers for the UI QA harness (from the 07/12 tester rounds). Env: QA_ROOT, QA_BUILD (rel), QA_PORT.
'use strict';
const fs=require('fs');const {chromium}=require('playwright');
const DEVS={i15:{w:393,h:852,sa:'sa=59,0,34,0'},se:{w:375,h:667,sa:'sa=20,0,0,0'}};
const ROOT=process.env.QA_ROOT||'/tmp/cbqa';const BUILD=process.env.QA_BUILD||'rel';const OUTD=ROOT+'/shots/lint/';
const HTML=fs.readFileSync(ROOT+'/site/'+BUILD+'.html','utf8');
const K='blastRush.save.v2';
const SIG=(()=>{const m=HTML.match(/SLOTS = (\[[-0-9,]+\])/);return m?'s:'+m[1].slice(1,-1):null})();
const ALL=['tnt','timber','dbltap','t2l1','t2l2','t2ref','blast','brick','concrete','keep','rotate','steel','wreck','steps','rc','net','glass','sky','barrels','trap'];
const done=(but)=>{const o={};ALL.filter(k=>!(but||[]).includes(k)).forEach(k=>{o[k]={c:1,f:1}});return o};
const seed=(o)=>`(()=>{try{if(!sessionStorage.getItem('fxSeed')){sessionStorage.setItem('fxSeed','1');${SIG?`localStorage.setItem('${K}.lv7o','${SIG}');`:''}localStorage.setItem('${K}',${JSON.stringify(JSON.stringify(Object.assign({cv:6,level:0,coins:0,upg:{power:0,charge:0,magnet:0,slowmo:0},best:{},mute:true,music:false,tutv:2,intro:done(),zh:1,bseen:{wreck:2,net:2,sky:2},bst:{},pre:{t:{wreck:1,net:1,sky:1}}},o)))});}}catch(e){}})()`;
let browser;
async function launch(){browser=await chromium.launch();return browser}
async function open(devn,save,extra){const DEV=DEVS[devn];const ctx=await browser.newContext({viewport:{width:DEV.w,height:DEV.h},hasTouch:true,isMobile:true,deviceScaleFactor:2});const p=await ctx.newPage();p.DEV=DEV;p.devn=devn;
 await p.route(/fonts\.(googleapis|gstatic)\.com/,r=>r.continue().catch(()=>r.abort()));
 if(save)await p.addInitScript(save);await p.goto('http://localhost:'+(process.env.QA_PORT||8098)+'/'+BUILD+'.html?'+DEV.sa+(extra?'&'+extra:''));await p.waitForFunction(()=>window.__blast,null,{timeout:120000});await p.waitForTimeout(1500);
 await p.waitForFunction(()=>!document.getElementById('hmStudio'),null,{timeout:15000}).catch(()=>{});await p.waitForTimeout(1500);return p}
const rect=(p,s)=>p.evaluate((s)=>{const e=document.querySelector(s);if(!e)return null;const r=e.getBoundingClientRect(),cs=getComputedStyle(e);return r.width>0&&cs.display!=='none'&&cs.visibility!=='hidden'?{x:r.left,y:r.top,w:r.width,h:r.height}:null},s);
const tap=async(p,s,w)=>{const b=await rect(p,s);if(!b)throw new Error('no '+s);await p.touchscreen.tap(b.x+b.w/2,b.y+b.h/2);await p.waitForTimeout(w==null?800:w)};
const sheetUp=(p)=>p.evaluate(()=>{const e=document.getElementById('bPick');return !!(e&&!e.classList.contains('hidden')&&e.getBoundingClientRect().height>0)});
const plan=(p,t)=>p.waitForFunction(()=>window.__blast.state().phase==='plan'&&window.__blast.state().screen==='game',null,{timeout:t||120000,polling:200});
const st=(p)=>p.evaluate(()=>{const s=window.__blast.state();return {ph:s.phase,sc:s.screen,left:s.left,lv:s.level,boss:s.boss,placed:s.placed,total:s.total,res:s.result?{ok:s.result.ok}:null}});
const members=(p)=>p.evaluate(([W,H])=>window.__blast.members().filter(m=>m.pickable&&!m.keep&&!m.hitKeep&&!m.prop&&m.onScreen&&m.standing&&m.sx>40&&m.sx<W-40&&m.sy>140&&m.sy<H-160).map(m=>({f:m.floor,sx:Math.round(m.sx),sy:Math.round(m.sy)})),[p.DEV.w,p.DEV.h]);
const shot=(p,n)=>p.screenshot({path:OUTD+p.devn+'-'+n+'.png'});
const resUp=(p)=>p.evaluate(()=>{const r=document.getElementById('result');return !!(r&&!r.classList.contains('hidden')&&window.__blast.state().result)});
const vis=(p)=>p.evaluate(()=>[...document.querySelectorAll('body *')].filter(e=>{if(e.children.length>3&&!e.id)return false;const r=e.getBoundingClientRect();const cs=getComputedStyle(e);return e.id&&r.width>0&&r.height>0&&cs.visibility!=='hidden'&&cs.display!=='none'&&e.checkVisibility({opacityProperty:true})&&r.bottom>0&&r.top<innerHeight}).map(e=>{const r=e.getBoundingClientRect();return e.id+' '+[r.x,r.y,r.width,r.height].map(v=>Math.round(v*2)).join(',')}));
module.exports={launch,open,rect,tap,sheetUp,plan,st,members,shot,resUp,seed,done,vis,DEVS,get browser(){return browser}};
