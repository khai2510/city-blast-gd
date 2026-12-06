// node run3.js <game.html> <levels csv|all> <out.jsonl> [maxAttempts]
const {chromium}=require('playwright'),fs=require('fs');const LIB=(process.env.BLAST_LIBS||'/dev/shm/cb-rel-libs')+'/';
const [G,LVS,OUT,MAXa]=process.argv.slice(2);const MAX=+(MAXa||5);
(async()=>{const b=await chromium.launch({args:['--use-gl=swiftshader','--enable-unsafe-swiftshader']});
async function page(){const ctx=await b.newContext({viewport:{width:393,height:852},hasTouch:true,isMobile:true});const p=await ctx.newPage();
await p.route(/fonts\.(googleapis|gstatic)/,r=>r.fulfill({status:200,body:'',contentType:'text/css'}));
await p.route(/three\.min\.js/,r=>r.fulfill({body:fs.readFileSync(LIB+'three.min.js'),contentType:'application/javascript'}));
await p.route(/rapier\.mjs/,r=>r.fulfill({body:fs.readFileSync(LIB+'rapier3d-compat-0.19.3/rapier.mjs'),contentType:'application/javascript',headers:{'Access-Control-Allow-Origin':'*'}}));
await p.route('http://game.local/**',r=>r.fulfill({body:fs.readFileSync(G),contentType:'text/html'}));
await p.goto('http://game.local/');
for(let i=0;i<80;i++){await p.waitForTimeout(500);if(await p.evaluate('!!(window.__blast&&__blast.lv7&&__blast.lv7.info&&__blast.test)'))break;}
await p.waitForTimeout(2000);
await p.evaluate(fs.readFileSync(require('path').join(__dirname,'../../pipeline7/tester.js'),'utf8'));
await p.evaluate(fs.readFileSync(__dirname+'/testers3.js','utf8'));
if(process.env.TUNE)await p.evaluate(`(()=>{const T=${process.env.TUNE};for(const k in T){const L=__blast.lv7.L()[k-1];for(const path in T[k]){const ks=path.split('.');let o=L;while(ks.length>1)o=o[ks.shift()];o[ks[0]]=T[k][path];}}})()`);
return {p,ctx};}
let pg=await page();const n=await pg.p.evaluate('__blast.lv7.L().length');let fresh=true;
const lvs=LVS==='all'?Array.from({length:n},(_,i)=>i+1):LVS.split(',').map(Number);
for(const lv of lvs){const name=await pg.p.evaluate(`__blast.lv7.L()[${lv-1}].name`);
 for(const prof of ['casual','medium','expert']){const atts=[];
  for(let a=1;a<=MAX;a++){let r;const t=Date.now();if(!fresh){await pg.ctx.close().catch(()=>{});pg=await page();}fresh=false;
   try{r=JSON.parse(await pg.p.evaluate(`P3.play(${lv-1},'${prof}',${a}).then(JSON.stringify)`));}catch(e){r={err:String(e).slice(0,120)};await pg.ctx.close().catch(()=>{});pg=await page();}
   r.sec=+((Date.now()-t)/1000).toFixed(1);atts.push(r);if(r.win)break;}
  const line={lv,name,prof,atts};fs.appendFileSync(OUT,JSON.stringify(line)+'\n');
  console.log(lv,name,prof,atts.map(x=>(x.win?'W':'L')+x.pct+'/'+x.used+'of'+x.B+(x.win?'':'('+(x.res||x.err||'').replace('LOSE ','')+')')).join(' '));}}
await b.close();})();
