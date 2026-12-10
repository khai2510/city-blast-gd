// Level bots (casual / expert) for lv.js check (RULES §9 gates 6–7, §8 big collapse): node bots.js <game.html> <levels csv> <out.jsonl> [n] [casual,expert]; env BLAST_LIBS, NODE_PATH.
// node run3.js <game.html> <levels csv|all> <out.jsonl> [maxAttempts]
const {chromium}=require('playwright'),fs=require('fs');const LIB=(process.env.BLAST_LIBS||'')+'/';
const [G,LVS,OUT,Na,PROFa]=process.argv.slice(2);const N=+(Na||10);const PROFS=(PROFa||'casual').split(',');
(async()=>{const b=await chromium.launch({args:['--use-gl=swiftshader','--enable-unsafe-swiftshader']});
async function page(){const ctx=await b.newContext({viewport:{width:393,height:852},hasTouch:true,isMobile:true});const p=await ctx.newPage();
await p.route(/fonts\.(googleapis|gstatic)/,r=>r.fulfill({status:200,body:'',contentType:'text/css'}));
await p.route(/three\.min\.js/,r=>r.fulfill({body:fs.readFileSync(LIB+'three.min.js'),contentType:'application/javascript'}));
await p.route(/rapier\.mjs/,r=>r.fulfill({body:fs.readFileSync(LIB+'rapier3d-compat-0.19.3/rapier.mjs'),contentType:'application/javascript',headers:{'Access-Control-Allow-Origin':'*'}}));
await p.route('http://game.local/**',r=>r.fulfill({body:fs.readFileSync(G),contentType:'text/html'}));
await p.goto('http://game.local/'+(process.env.QS?'?'+process.env.QS.replace(/^[?&]/,''):''));
for(let i=0;i<80;i++){await p.waitForTimeout(500);if(await p.evaluate('!!(window.__blast&&__blast.lv7&&__blast.lv7.info&&__blast.test)'))break;}
await p.waitForTimeout(2000);
await p.evaluate(fs.readFileSync(__dirname+'/../pipeline7/tester.js','utf8'));
await p.evaluate(fs.readFileSync(__dirname+'/../levels-gd/WS-BOT3/testers3.js','utf8'));
if(process.env.JIT)await p.evaluate(`window.__JIT=${+process.env.JIT}`);   // GD-46: tap finger error, px
if(process.env.TUNE)await p.evaluate(`(()=>{const T=${process.env.TUNE};for(const k in T){const L=__blast.lv7.L()[k-1];for(const path in T[k]){const ks=path.split('.');let o=L;while(ks.length>1)o=o[ks.shift()];o[ks[0]]=T[k][path];}}})()`);
return {p,ctx};}
let pg=await page();const n=await pg.p.evaluate('__blast.lv7.L().length');let fresh=true;
const lvs=LVS==='all'?Array.from({length:n},(_,i)=>i+1):LVS.split(',').map(Number);
for(const lv of lvs){const name=await pg.p.evaluate(`__blast.lv7.L()[${lv-1}].name`);
 for(const prof of PROFS){const res=[];
  for(let sd=1;sd<=N;sd++){let r;if(!fresh){await pg.ctx.close().catch(()=>{});pg=await page();}fresh=false;
   try{r=JSON.parse(await pg.p.evaluate(`P3.play(${lv-1},'${prof}',1,${sd}).then(JSON.stringify)`));}catch(e){r={err:String(e).slice(0,120)};}
   if(process.env.FLOAT&&!r.err){try{r.left=JSON.parse(await pg.p.evaluate(`(()=>{const I=__blast.lv7.info().filter(b=>b.bid&&!b.an&&!b.kp&&!b.dead);const up=I.filter(b=>b.y>2);let s=null;try{const q=__blast.test.support();s=q&&q.bad?q.bad.length:null}catch(e){}return JSON.stringify({alive:I.length,up:up.length,upStand:up.filter(b=>b.st).length,upLoose:up.filter(b=>!b.st).length,bad:s})})()`));}catch(e){r.left={err:String(e).slice(0,80)};}}   // FLOAT=1 (Level 10/12, U-1/U-2): what is still up after the run
   if(process.env.SHOT&&!r.err){try{await pg.p.waitForTimeout(800);if(!process.env.SHOT_CARD)await pg.p.evaluate(()=>{document.querySelectorAll('body *').forEach(e=>{if(e.tagName!=='CANVAS'&&!e.querySelector('canvas')){const c=getComputedStyle(e);if(c.position==='fixed'||c.position==='absolute')e.style.visibility='hidden';}});});await pg.p.screenshot({path:process.env.SHOT+'/L'+lv+'-'+prof+'-'+sd+'-'+(r.win?'win':'lose')+'-'+r.pct+'.png'});}catch(e){}}   // SHOT=<dir>: end-of-run screenshot
   r.seed=sd;res.push(r);}
  fs.appendFileSync(OUT,JSON.stringify({lv,name,prof,res})+"\n");console.log(await pg.p.evaluate(`(()=>{const I=__blast.lv7.info();const o={};I.filter(b=>b.bid&&!b.an).forEach(b=>{o[b.bid]=o[b.bid]||[0,0,0];o[b.bid][1]++;if(b.dead||b.sy<1.5&&!b.st)o[b.bid][0]++;if(!b.dead&&b.st)o[b.bid][2]=Math.max(o[b.bid][2],+(b.sy+b.h/2).toFixed(1))});return JSON.stringify(o)})()`));
  const ok=res.filter(x=>'pct' in x),w=ok.filter(x=>x.win);
  console.log(lv,name,prof,'first-try win',w.length+'/'+ok.length,'used%',w.map(x=>Math.round(100*x.used/x.B)).join(','),'pct',ok.map(x=>x.pct).join(','));}}
await b.close();})();
