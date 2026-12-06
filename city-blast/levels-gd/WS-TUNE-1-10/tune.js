// node tune.js <in.html> <out.html> <tune.json>: load-time level tuning by level name {name:{tnt, parts:{id:{...fields}}}}
const fs=require('fs');const [I,O,T]=process.argv.slice(2);let h=fs.readFileSync(I,'utf8');
const m=h.match(/var TUNE = \{ "Watch Keep":[^\n]*\/\/@TUNE/);if(!m)throw new Error('no TUNE');
const WS=fs.readFileSync(T,'utf8');
h=h.replace(m[0],m[0]+'\n      var WS7 = '+WS+'; LEVELS.forEach(function(D){ var t = D && WS7[D.name]; if(!t || D.ws7t) return; D.ws7t = 1; if(t.tnt && D.charges) D.charges.tnt = t.tnt; if(t.parts && D.parts) D.parts.forEach(function(p){ var q = t.parts[p.id]; if(q) for(var k in q) p[k] = q[k]; }); });');
fs.writeFileSync(O,h);console.log('ok',O);
