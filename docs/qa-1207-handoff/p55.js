const L=require('./lib');const [ex,tg]=process.argv.slice(2);const OUT='/tmp/cbqa/t-1207b/raw/';
(async()=>{await L.launch();const p=await L.open('se',L.seed({level:54,coins:400,bseen:{wreck:2,net:2,sky:2},bst:{wreck:1,net:1,sky:2},pre:{t:{}}}),ex);
await L.tap(p,'#play',1500);for(let i=0;i<30;i++){if(await L.sheetUp(p))await L.tap(p,'#bpPlay',600);const s=await L.st(p);if(s.ph==='plan'&&s.sc==='game')break;await p.waitForTimeout(700)}
await p.waitForTimeout(1500);const ms=await L.members(p);const m=ms.sort((a,b)=>a.f-b.f||b.sy-a.sy)[0];await p.touchscreen.tap(m.sx,m.sy);await p.waitForTimeout(800);
await p.evaluate(()=>window.__blast.test.setStock({tnt:1}));await L.tap(p,'#blast',1000);
await p.waitForFunction(()=>window.__blast.state().phase==='plan'||window.__blast.state().screen!=='game',null,{timeout:300000,polling:300});await p.waitForTimeout(2500);
await p.screenshot({path:OUT+'se-L55-back'+tg+'.png'});
console.log(JSON.stringify(await p.evaluate(()=>[...document.querySelectorAll('body *')].filter(e=>e.checkVisibility({opacityProperty:true})&&/^\s*\d+%\s*$/.test(e.textContent)&&e.children.length===0).map(e=>{const r=e.getBoundingClientRect();let a=e,path=[];while(a&&a!==document.body){path.push(a.id?'#'+a.id:a.tagName+'.'+(typeof a.className==='string'?a.className.split(' ').join('.'):''));a=a.parentElement}return e.textContent+' '+path.join('<')+' @'+[r.x,r.y,r.width,r.height].map(Math.round)}))));
await L.browser.close()})();
