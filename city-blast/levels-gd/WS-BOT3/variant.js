// node variant.js <in.html> <out.html> "<js run on D = the Watch Keep level data at load>"
const fs=require('fs');const [I,O,JS]=process.argv.slice(2);let h=fs.readFileSync(I,'utf8');
const m=h.match(/var TUNE = \{ "Watch Keep":[^\n]*\/\/@TUNE/);if(!m)throw new Error('no TUNE');
h=h.replace(m[0],m[0]+'\n      LEVELS.forEach(function(D){ if(D && D.name === "Watch Keep" && !D.ws7){ D.ws7 = 1; '+JS+' } });');
fs.writeFileSync(O,h);console.log('ok',O);
